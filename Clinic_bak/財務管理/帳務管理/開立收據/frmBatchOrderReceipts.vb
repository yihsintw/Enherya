Imports System.ComponentModel

Public Class frmBatchOrderReceipts
    Private Sub frmBatchOrderReceipts_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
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
        Dim fileD As New OpenFileDialog
        'fileD.FileName = "*.file|Excel File(*.xlsx)"
        fileD.SupportMultiDottedExtensions = False
        'fileD.DefaultExt = ".*"
        fileD.Filter = "All Excel Files|*.xls*|1997-2003 Excel File|*.xls|2007 Excel File|*.xlsx"
        If fileD.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            Dim fileName As String = fileD.FileName
            Dim wb = Infragistics.Documents.Excel.Workbook.Load(fileName)
            Dim ws As Infragistics.Documents.Excel.Worksheet = Nothing
            For Each item In wb.Worksheets
                If item.Name = "訂單(收據)" Then
                    ws = item
                    Exit For
                End If
            Next
            If ws Is Nothing Then
                MessageBox.Show(LangTo("找不到工作表[訂單(收據)]"), LangTo("系統警告"), MessageBoxButtons.OK)
                Exit Sub
            End If
            Dim dt As New DataTable
            dt.Columns.Add("order_num", GetType(String))
            dt.Columns.Add("rpt_year", GetType(Integer))
            dt.Columns.Add("rpt_month", GetType(Integer))
            dt.Columns.Add("ex_cash", GetType(Boolean))

            For i As Integer = 0 To ws.Rows.Count - 1
                If i = 0 Then
                    If ws.Rows(i).Cells(0).Value <> "訂單編號" Then
                        MessageBox.Show(LangTo("工作表第一行必須為欄位名稱" & vbCrLf & "[A]欄位名稱必須為[訂單編號]"), LangTo("系統警告"), MessageBoxButtons.OK)
                        Exit Sub
                    ElseIf ws.Rows(i).Cells(1).Value <> "年份" Then
                        MessageBox.Show(LangTo("工作表第一行必須為欄位名稱" & vbCrLf & "[B]欄位名稱必須為[年份]"), LangTo("系統警告"), MessageBoxButtons.OK)
                        Exit Sub
                    ElseIf ws.Rows(i).Cells(2).Value <> "月份" Then
                        MessageBox.Show(LangTo("工作表第一行必須為欄位名稱" & vbCrLf & "[C]欄位名稱必須為[月份]"), LangTo("系統警告"), MessageBoxButtons.OK)
                        Exit Sub
                    End If
                Else
                    Dim order_num As String = ws.Rows(i).Cells(0).Value & ""
                    If String.IsNullOrEmpty(order_num) Then
                        Exit For
                    End If
                    Dim intVal As Integer
                    Dim rpt_year As Integer, rpt_month As Integer
                    If Integer.TryParse(ws.Rows(i).Cells(1).Value & "", intVal) Then
                        rpt_year = intVal
                    Else
                        MessageBox.Show(LangTo(String.Format("[{0}:B]儲存格 必須為[年份]", i + 1)), LangTo("系統警告"), MessageBoxButtons.OK)
                        Exit Sub
                    End If
                    If Integer.TryParse(ws.Rows(i).Cells(2).Value & "", intVal) Then
                        rpt_month = intVal
                    Else
                        MessageBox.Show(LangTo(String.Format("[{0}:C]儲存格 必須為[月份]", i + 1)), LangTo("系統警告"), MessageBoxButtons.OK)
                        Exit Sub
                    End If

                    Dim ex_cash As Boolean = False
                    If Integer.TryParse(ws.Rows(i).Cells(3).Value & "", intVal) Then
                        If intVal = 1 Then
                            ex_cash = True
                        End If
                    End If
                    Dim dr = dt.Rows.Add
                    dr("order_num") = order_num
                    dr("rpt_year") = rpt_year
                    dr("rpt_month") = rpt_month
                    dr("ex_cash") = ex_cash
                End If
            Next
            If Not bwLoadPayments.IsBusy Then
                pb.ShowLoadingBar(LangTo("載入收款內容"))
                bwLoadPayments.RunWorkerAsync(dt)
            End If
            lblOrderCount.Text = String.Format("載入訂單筆數 共{0}筆", dt.Rows.Count)
        End If
        'If Not bwFind.IsBusy Then
        '    Dim orderNum = Trim(txtOrderNumFind.Text)
        '    If String.IsNullOrEmpty(orderNum) Then
        '        MessageBox.Show(LanguageTo("訂單編號必須填寫"), LanguageTo("系統提示"), MessageBoxButtons.OK)
        '        Exit Sub
        '    End If
        '    order_num = orderNum
        '    pb.ShowLoadingBar(LanguageTo("載入訂單中"))
        '    bwFind.RunWorkerAsync()
        'End If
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
                            'txtOrderNumber.Text = order.order_num
                            'dteOrderDate.Value = order.create_date
                            'txtCustName.Text = order.cust_name
                            If Not order.payable_amount.HasValue Then
                                order.payable_amount = 0
                            End If
                            'txtOrderSalePrice.Text = order.payable_amount.Value.ToString("#,##0")
                            'txtOrderPayment.Text = order.payment.ToString("#,##0")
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
        'txtOrderNumFind.Focus()
    End Sub
    Dim ucReport As ucReceipt = Nothing
    Sub InitLoad()
        'dteOrderDate.Value = Nothing

        ucReport = New ucReceipt
        ucReport.Dock = DockStyle.Fill
        pnlReport.Controls.Clear()
        pnlReport.Controls.Add(ucReport)
    End Sub

    Private Sub bwLoadPayments_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadPayments.DoWork
        Dim dt As DataTable = e.Argument
        paymentList = New List(Of ord010_payment)
        For Each dr As DataRow In dt.Rows
            Dim order_num As String = dr("order_num")
            Dim rpt_year = dr("rpt_year")
            Dim rpt_month = dr("rpt_month")
            Dim ex_cash = dr("ex_cash")
            Dim lst = OrderFactory.GetPaymentByOrderNum(order_num, rpt_year, rpt_month, ex_cash)
            paymentList.AddRange(lst)
        Next

        For Each item In paymentList
            item.create_receipt = True
        Next
        paymentList = paymentList.OrderBy(Function(p) p.create_date).OrderBy(Function(p) p.order_num).ToList
    End Sub

    Dim paymentList As List(Of ord010_payment) = Nothing
    Private Sub bwLoadPayments_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadPayments.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        LoadPaymentGrid()
                    End Sub)
    End Sub

    Sub LoadPaymentGrid()
        dsPayment.Rows.Clear()
        dsPayment.Rows.SetCount(paymentList.Count)
        For i As Integer = 0 To paymentList.Count - 1
            Dim gr = grdPayment.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = paymentList(i)
            dr.Tag = paymentList(i)
            Dim pay = paymentList(i)
            dr.SetCellValue("order_num", pay.order_num)
            dr.SetCellValue("rpt_year", pay.rpt_year)
            dr.SetCellValue("rpt_month", pay.rpt_month)
            dr.SetCellValue("cust_name", pay.cust_name)
            dr.SetCellValue("payment_type", pay.payment_descr)
            dr.SetCellValue("amount", pay.amount)
            dr.SetCellValue("payment_date", pay.create_date.Value.ToString("yyyy年MM月dd日"))
            dr.SetCellValue("create_user", pay.create_name)
            dr.SetCellValue("receipt_number", pay.receipt_number)
            dr.SetCellValue("item_count", pay.item_count)
            dr.SetCellValue("ex_cash", pay.ex_cash)
            gr.Cells("btnCreateReceipt").Value = "開立單一收據"
            gr.Update()
        Next
        lblPaymentCount.Text = paymentList.Count
        Dim createReceiptCount = paymentList.Where(Function(p) p.create_receipt = True).ToList().Count
        If createReceiptCount > 0 Then
            btnCreateReceipt.Enabled = True
        Else
            btnCreateReceipt.Enabled = False
        End If
        btnCreateReceipt.Text = String.Format("開立收據 ({0})", createReceiptCount)

        If paymentList.Count = 0 Then
            MessageBox.Show(LangTo("尚無收款記錄"), LangTo("系統提示"), MessageBoxButtons.OK)
        Else
            btnCreateReceipt.PerformClick()
        End If
    End Sub
    Private Sub grdPayment_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdPayment.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "create_receipt"
                Dim pay As ord010_payment = e.Cell.Row.Tag
                Dim rs As ReturnStatus = UpdateCreateReceiptStatus(pay, e.Cell.Value)
                If rs.IsSuccess Then
                    pay.create_receipt = e.Cell.Value
                    pay.receipt_number = rs.message
                    e.Cell.Row.Cells("receipt_number").Value = pay.receipt_number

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

    Private Sub txtOrderNumFind_KeyDown(sender As Object, e As KeyEventArgs)
        Select Case e.KeyCode
            Case Keys.Enter
                btnFind.PerformClick()
        End Select
    End Sub

    Private Sub grdPayment_ClickCellButton(sender As Object, e As CellEventArgs) Handles grdPayment.ClickCellButton
        Select Case e.Cell.Column.Key
            Case "btnCreateReceipt"
                Dim pay As ord010_payment = e.Cell.Row.Tag

                If ucReport Is Nothing Then
                    If pnlReport.Controls.Count > 0 Then
                        ucReport = pnlReport.Controls(0)
                    Else
                        ucReport = New ucReceipt
                        pnlReport.Controls.Add(ucReport)
                    End If
                End If

                Dim lst As New List(Of ord010_payment)
                If (pay.payment_type = "CASH" OrElse pay.refund_type = "CASH") AndAlso pay.ex_cash Then
                    If MessageBox.Show("此筆為現金收款, 但帳務篩選條件為[剔除現金]" & vbCrLf & vbCrLf & "是否繼續?", "系統提示", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.No Then
                        Exit Sub
                    End If
                End If
                lst.Add(e.Cell.Row.Tag)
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
        'Dim lst As New List(Of ord010_payment)
        'For Each item In paymentList.Where(Function(p) p.create_receipt = True).ToList()
        '    Dim create_date As Date = item.create_date.Value.Date
        '    Dim qry = lst.Where(Function(p) p.create_date = create_date).FirstOrDefault
        '    If qry Is Nothing Then
        '        lst.Add(item)
        '    Else
        '        qry.amount += item.amount
        '    End If
        '    lst.Add(item)
        'Next
        ucReport.PaymentList = paymentList
        ucReport.LoadData()
    End Sub

    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuClose"
                Me.Close()
        End Select
    End Sub

    Private Sub btnImportExCash_Click(sender As Object, e As EventArgs) Handles btnImportExCash.Click
        Dim fileD As New OpenFileDialog
        'fileD.FileName = "*.file|Excel File(*.xlsx)"
        fileD.SupportMultiDottedExtensions = False
        'fileD.DefaultExt = ".xls*"
        fileD.Filter = "All Excel Files|*.xls*|1997-2003 Excel File|*.xls|2007 Excel File|*.xlsx"
        If fileD.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            Dim fileName As String = fileD.FileName
            Dim wb = Infragistics.Documents.Excel.Workbook.Load(fileName)
            Dim ws As Infragistics.Documents.Excel.Worksheet = Nothing
            For Each item In wb.Worksheets
                If item.Name = "剔除現金" Then
                    ws = item
                    Exit For
                End If
            Next
            If ws Is Nothing Then
                MessageBox.Show(LangTo("找不到工作表[剔除現金]" & vbCrLf & "或 無[剔除現金]資料匯出"), LangTo("系統警告"), MessageBoxButtons.OK)
                Exit Sub
            End If
            Dim dt As New DataTable
            dt.Columns.Add("order_num", GetType(String))
            dt.Columns.Add("rpt_year", GetType(Integer))
            dt.Columns.Add("rpt_month", GetType(Integer))
            dt.Columns.Add("ex_cash", GetType(Boolean))

            For i As Integer = 0 To ws.Rows.Count - 1
                If i = 0 Then
                    If ws.Rows(i).Cells(0).Value <> "訂單編號" Then
                        MessageBox.Show(LangTo("工作表第一行必須為欄位名稱" & vbCrLf & "[A]欄位名稱必須為[訂單編號]"), LangTo("系統警告"), MessageBoxButtons.OK)
                        Exit Sub
                    ElseIf ws.Rows(i).Cells(1).Value <> "年份" Then
                        MessageBox.Show(LangTo("工作表第一行必須為欄位名稱" & vbCrLf & "[B]欄位名稱必須為[年份]"), LangTo("系統警告"), MessageBoxButtons.OK)
                        Exit Sub
                    ElseIf ws.Rows(i).Cells(2).Value <> "月份" Then
                        MessageBox.Show(LangTo("工作表第一行必須為欄位名稱" & vbCrLf & "[C]欄位名稱必須為[月份]"), LangTo("系統警告"), MessageBoxButtons.OK)
                        Exit Sub
                    End If
                Else
                    Dim order_num As String = ws.Rows(i).Cells(0).Value & ""
                    If String.IsNullOrEmpty(order_num) Then
                        Exit For
                    End If
                    Dim intVal As Integer
                    Dim rpt_year As Integer, rpt_month As Integer
                    If Integer.TryParse(ws.Rows(i).Cells(1).Value & "", intVal) Then
                        rpt_year = intVal
                    Else
                        MessageBox.Show(LangTo(String.Format("[{0}:B]儲存格 必須為[年份]", i + 1)), LangTo("系統警告"), MessageBoxButtons.OK)
                        Exit Sub
                    End If
                    If Integer.TryParse(ws.Rows(i).Cells(2).Value & "", intVal) Then
                        rpt_month = intVal
                    Else
                        MessageBox.Show(LangTo(String.Format("[{0}:C]儲存格 必須為[月份]", i + 1)), LangTo("系統警告"), MessageBoxButtons.OK)
                        Exit Sub
                    End If

                    Dim ex_cash As Boolean = False
                    If Integer.TryParse(ws.Rows(i).Cells(3).Value & "", intVal) Then
                        If intVal = 1 Then
                            ex_cash = True
                        End If
                    End If
                    Dim dr = dt.Rows.Add
                    dr("order_num") = order_num
                    dr("rpt_year") = rpt_year
                    dr("rpt_month") = rpt_month
                    dr("ex_cash") = ex_cash
                End If
            Next
            If Not bwLoadPaymentsExCash.IsBusy Then
                pb.ShowLoadingBar(LangTo("載入收款內容"))
                bwLoadPaymentsExCash.RunWorkerAsync(dt)
            End If
            lblOrderCount.Text = String.Format("載入訂單筆數 共{0}筆", dt.Rows.Count)
        End If
    End Sub

    Private Sub bwLoadPaymentsExCash_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoadPaymentsExCash.DoWork
        Dim dt As DataTable = e.Argument
        paymentList = New List(Of ord010_payment)
        For Each dr As DataRow In dt.Rows
            Dim order_num As String = dr("order_num")
            Dim rpt_year = dr("rpt_year")
            Dim rpt_month = dr("rpt_month")
            Dim ex_cash = dr("ex_cash")
            Dim lst = OrderFactory.GetCashPaymentsByOrderNum(order_num, rpt_year, rpt_month)
            paymentList.AddRange(lst)
        Next

        For Each item In paymentList
            item.create_receipt = True
        Next
        paymentList = paymentList.OrderBy(Function(p) p.create_date).OrderBy(Function(p) p.order_num).ToList
    End Sub

    Private Sub bwLoadPaymentsExCash_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadPaymentsExCash.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        LoadPaymentGrid()
                    End Sub)
    End Sub
End Class