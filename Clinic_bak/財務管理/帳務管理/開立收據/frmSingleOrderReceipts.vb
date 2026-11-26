Public Class frmSingleOrderReceipts

    Private Sub frmSingleOrderReceipts_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If pb IsNot Nothing Then
            pb.Hide()
            pb.Dispose()
            pb = Nothing
        End If
        If bwFind IsNot Nothing Then
            bwFind.Dispose()
            bwFind = Nothing
        End If
        If bwLoadPayments IsNot Nothing Then
            bwLoadPayments.Dispose()
            bwLoadPayments = Nothing
        End If
    End Sub

    Private Sub frmSingleOrderReceipts_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyCode
            Case Keys.Escape
                Me.Close()
        End Select
    End Sub
    Dim order_num As String = ""
    Dim pb As frmLoadingData = My.Forms.frmLoadingData
    Private Sub btnFind_Click(sender As Object, e As EventArgs) Handles btnFind.Click
        If Not bwFind.IsBusy Then
            Dim orderNum = Trim(txtOrderNumFind.Text)
            If String.IsNullOrEmpty(orderNum) Then
                MessageBox.Show(LangTo("訂單編號必須填寫"), LangTo("系統提示"), MessageBoxButtons.OK)
                Exit Sub
            End If
            order_num = orderNum
            pb.ShowLoadingBar(LangTo("載入訂單中"))
            bwFind.RunWorkerAsync()
        End If
    End Sub

    Private Sub bwFind_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwFind.DoWork
        e.Result = OrderFactory.GetOrdersByOrderNum(order_num)
    End Sub

    Dim order As ord010 = Nothing
    Private Sub bwFind_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwFind.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim lst As List(Of ord010) = e.Result
                        If lst.Count > 0 Then
                            If lst.Count = 1 Then
                                order = lst(0)
                                order_num = order.order_num
                            Else
                                Dim frm As New Selectors.frmOrderListSelectors()
                                frm.OrderList = lst
                                If frm.ShowDialog(Me) <> Windows.Forms.DialogResult.OK Then
                                    Exit Sub
                                End If
                                order = frm.ReturnOrder
                                order_num = order.order_num
                            End If
                            txtOrderNumber.Text = order.order_num
                            dteOrderDate.Value = order.create_date
                            txtCustName.Text = order.cust_name
                            If Not order.payable_amount.HasValue Then
                                order.payable_amount = 0
                            End If
                            txtOrderSalePrice.Text = order.payable_amount.Value.ToString("#,##0")
                            txtOrderPayment.Text = order.payment.ToString("#,##0")
                            If Not bwLoadPayments.IsBusy Then
                                pb.ShowLoadingBar(LangTo("載入收款明細"))
                                bwLoadPayments.RunWorkerAsync()
                            End If
                        Else
                            MessageBox.Show(LangTo("查無此訂單編號"), My.Resources.Language.SystemWarning, MessageBoxButtons.OK)
                            Exit Sub
                        End If

                    End Sub)
    End Sub

    Private Sub frmSingleOrderReceipts_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitLoad()
        txtOrderNumFind.Focus()
    End Sub
    Dim ucReport As ucReceipt = Nothing
    Sub InitLoad()
        dteOrderDate.Value = Nothing

        ucReport = New ucReceipt
        ucReport.Dock = DockStyle.Fill
        pnlReport.Controls.Clear()
        pnlReport.Controls.Add(ucReport)
    End Sub

    Private Sub bwLoadPayments_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadPayments.DoWork
        paymentList = OrderFactory.GetPaymentByOrderNum(order_num)
    End Sub

    Dim paymentList As List(Of ord010_payment) = Nothing
    Private Sub bwLoadPayments_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadPayments.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        dsPayment.Rows.Clear()
                        dsPayment.Rows.SetCount(paymentList.Count)
                        For i As Integer = 0 To paymentList.Count - 1
                            Dim gr = grdPayment.Rows(i)
                            Dim dr As UltraDataRow = gr.ListObject
                            gr.Tag = paymentList(i)
                            dr.Tag = paymentList(i)
                            Dim pay = paymentList(i)
                            dr.SetCellValue("payment_type", pay.payment_descr)
                            dr.SetCellValue("amount", pay.amount)
                            dr.SetCellValue("payment_date", pay.create_date.Value.ToString("yyyy年MM月dd日"))
                            dr.SetCellValue("create_user", pay.create_name)
                            dr.SetCellValue("create_receipt", pay.create_receipt)
                            dr.SetCellValue("receipt_number", pay.receipt_number)
                            gr.Cells("btnCreateReceipt").Value = "開立單一收據"
                            gr.Update()
                        Next
                        lblPaymentCount.Text = paymentList.Count
                        Dim createReceiptCount = paymentList.Where(Function(p) p.create_receipt = True).Select(Function(p) p.create_date.Value.Date).Distinct().ToList().Count
                        If createReceiptCount > 0 Then
                            btnCreateReceipt.Enabled = True
                        Else
                            btnCreateReceipt.Enabled = False
                        End If
                        btnCreateReceipt.Text = String.Format("開立收據 ({0})", createReceiptCount)

                        If paymentList.Count = 0 Then
                            MessageBox.Show(LangTo("尚無收款記錄"), LangTo("系統提示"), MessageBoxButtons.OK)
                        End If

                    End Sub)
    End Sub

    Private Sub grdPayment_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdPayment.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "create_receipt"
                Dim pay As ord010_payment = e.Cell.Row.Tag
                Dim rs As ReturnStatus = UpdateCreateReceiptStatus(pay, e.Cell.Value)
                Dim create_date = pay.create_date.Value.Date
                If rs.IsSuccess Then
                    For Each item In paymentList.Where(Function(p) p.create_date.Value.Date = create_date).ToList
                        pay.create_receipt = e.Cell.Value
                        pay.receipt_number = rs.message
                    Next
                    For Each item In grdPayment.Rows
                        If CType(item.Tag, ord010_payment).create_date.Value.Date = create_date Then
                            item.Cells("receipt_number").Value = rs.message
                            If item.Cells("create_receipt") IsNot e.Cell Then
                                item.Cells("create_receipt").Value = e.Cell.Value
                            End If
                        End If
                    Next

                    Dim createReceiptCount = paymentList.Where(Function(p) p.create_receipt = True).Select(Function(p) p.create_date.Value.Date).Distinct().ToList().Count
                    If createReceiptCount > 0 Then
                        btnCreateReceipt.Enabled = True
                    Else
                        btnCreateReceipt.Enabled = False
                    End If
                    btnCreateReceipt.Text = String.Format("開立收據 ({0})", createReceiptCount)
                Else
                    Factory.ShowBalloonTip(rs.message, LangTo("變更開立收據狀態失敗"))
                End If

        End Select
    End Sub

    Function UpdateCreateReceiptStatus(sender As ord010_payment, val As Boolean) As ReturnStatus
        Dim rs As New ReturnStatus
        rs = OrderFactory.UpdateOrderCreateReceiptStatus(sender.pkey, val)
        Return rs
    End Function

    Private Sub grdPayment_AfterRowEditTemplateClosed(sender As Object, e As AfterRowEditTemplateClosedEventArgs) Handles grdPayment.AfterRowEditTemplateClosed

    End Sub

    Private Sub grdPayment_CellChange(sender As Object, e As CellEventArgs) Handles grdPayment.CellChange
        Select Case e.Cell.Column.Key
            Case "create_receipt"
                grdPayment.PerformAction(UltraGridAction.ExitEditMode)
        End Select
    End Sub

    Private Sub txtOrderNumFind_KeyDown(sender As Object, e As KeyEventArgs) Handles txtOrderNumFind.KeyDown
        Select Case e.KeyCode
            Case Keys.Enter
                btnFind.PerformClick()
        End Select
    End Sub

    Private Sub grdPayment_ClickCellButton(sender As Object, e As CellEventArgs) Handles grdPayment.ClickCellButton
        Select Case e.Cell.Column.Key
            Case "btnCreateReceipt"
                Dim pay As ord010_payment = e.Cell.Row.Tag
                pay.create_receipt = True
                e.Cell.Row.Cells("create_receipt").Value = pay.create_receipt
                If String.IsNullOrEmpty(pay.receipt_number) Then
                    Dim rs As ReturnStatus = UpdateCreateReceiptStatus(pay, pay.create_receipt)
                    If rs.IsSuccess Then
                        pay.receipt_number = rs.message
                        e.Cell.Row.Cells("receipt_number").Value = pay.receipt_number

                        Dim createReceiptCount = paymentList.Where(Function(p) p.create_receipt = True).ToList().Select(Function(p) p.create_date.Value.Date).Distinct().ToList().Count
                        If createReceiptCount > 0 Then
                            btnCreateReceipt.Enabled = True
                        Else
                            btnCreateReceipt.Enabled = False
                        End If
                        btnCreateReceipt.Text = String.Format("開立收據 ({0})", createReceiptCount)
                    Else
                        Factory.ShowBalloonTip(rs.message, LangTo("變更開立收據狀態失敗"))
                    End If
                End If

                If ucReport Is Nothing Then
                    If pnlReport.Controls.Count > 0 Then
                        ucReport = pnlReport.Controls(0)
                    Else
                        ucReport = New ucReceipt
                        pnlReport.Controls.Add(ucReport)
                    End If
                End If

                Dim dc As ord010_payment = e.Cell.Row.Tag
                Dim create_date = dc.create_date.Value.Date
                Dim lst As New List(Of ord010_payment)
                If chkInvPrint.Checked Then
                    lst.Add(dc)
                Else
                    For Each item In paymentList.Where(Function(p) p.create_date.Value.Date = create_date).ToList()
                        Dim qryPay = lst.Where(Function(p) p.create_date.Value = create_date).FirstOrDefault
                        If qryPay Is Nothing Then
                            Dim newP As New ord010_payment
                            newP.pkey = item.pkey
                            newP.order_num = item.order_num
                            newP.amount = item.amount
                            newP.create_date = item.create_date
                            newP.create_id = item.create_id
                            newP.receipt_number = item.receipt_number
                            newP.create_receipt = item.create_receipt
                            newP.create_name = item.create_name
                            lst.Add(newP)
                        Else
                            qryPay.amount += item.amount
                        End If
                    Next
                End If

                ucReport.PaymentList = lst
                ucReport.LoadData()
        End Select
    End Sub

    Private Sub btnCreateReceipt_Click(sender As Object, e As EventArgs) Handles btnCreateReceipt.Click
        If ucReport Is Nothing Then
            If pnlReport.Controls.Count > 0 Then
                ucReport = pnlReport.Controls(0)
            Else
                ucReport = New ucReceipt
                pnlReport.Controls.Add(ucReport)
            End If
        End If
        Dim lst As New List(Of ord010_payment)
        If chkInvPrint.Checked Then
            For Each item In paymentList.Where(Function(p) p.create_receipt = True).ToList()
                lst.Add(item)
            Next
        Else
            For Each item In paymentList.Where(Function(p) p.create_receipt = True).ToList()
                Dim create_date As Date = item.create_date.Value.Date
                Dim qry = lst.Where(Function(p) p.create_date = create_date).FirstOrDefault
                If qry Is Nothing Then
                    lst.Add(item)
                Else
                    qry.amount += item.amount
                End If
            Next
        End If

        ucReport.PaymentList = lst
        ucReport.LoadData()
    End Sub

    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuClose"
                Me.Close()
        End Select
    End Sub
End Class