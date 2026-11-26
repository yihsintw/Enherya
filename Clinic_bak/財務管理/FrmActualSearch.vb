Imports Infragistics.Win.UltraWinToolbars
Imports Infragistics.Win
Imports BeautyDAL
Imports Infragistics.Win.UltraWinGrid
Imports BeautyBase

Public Class FrmActualSearch

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuExit"
                Me.Close()
            Case "mnuConsult"
                If Not Emp.Permission("CustCst", Emp.enuPermissionType.enable_access, True) Then
                    Exit Sub
                End If

                If grdNonTransferred.ActiveRow.Band.ParentBand Is Nothing Then
                    Dim cust_id As String = grdNonTransferred.ActiveRow.Cells("cust_id").Value
                    Dim frm As New FrmCustomerConsult
                    frm.cust_id = cust_id
                    frm.ShowDialog(Me)
                End If
            Case "mnuModifyOrder"
                If Not Emp.Permission("CustTran", Emp.enuPermissionType.enable_modify) Then
                    Factory.ModifyDeny()
                    Exit Sub
                End If

                If grdNonTransferred.ActiveRow.Band.ParentBand Is Nothing Then
                    Dim ord_no As String = grdNonTransferred.ActiveRow.Cells("order_num").Value
                    Dim frm As New frmOrderSheet()
                    AddHandler frm.OnUpdateCompleted, AddressOf OnOrderUpdateCompleted

                    frm.currentTreatMode = frmOrderSheet.enuTreatMode.Confirm
                    frm.ShowOrderInfo(ord_no)
                    If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                        SearchOrders()
                    End If
                End If
            Case "mnuPrint"
                If grdNonTransferred.ActiveRow.Band.ParentBand Is Nothing Then
                    Dim ord_no As String = grdNonTransferred.ActiveRow.Cells("order_num").Value
                    Dim frm As New ReportViewer(ord_no, ReportViewer.enuFormName.OrderAgreement)
                    frm.ShowDialog(My.Forms.main)
                End If
            Case "mnuCustInfo"
                If Not Emp.Permission("Cust", Emp.enuPermissionType.enable_access) Then
                    Factory.AccessDeny()
                    Exit Sub
                End If

                If grdNonTransferred.ActiveRow.Band.ParentBand Is Nothing Then
                    Dim cust_id As String = grdNonTransferred.ActiveRow.Cells("cust_id").Value

                    Dim frm As New frmCustProfile(cust_id)
                    frm.Show(My.Forms.MainMenu)
                    Me.Close()
                End If

        End Select
    End Sub

    Sub OnOrderUpdateCompleted(ByVal sender As Object, ByVal order_num As String)
        Dim ordObj = BeautyBase.OrderFactory.GetOrderByOrderNum(order_num)
        'Dim dr = grdResult.Rows.Where(Function(p) p.Cells("order_num").Value = order_num).FirstOrDefault
        For x As Integer = 0 To dsNonTransferred.Rows.Count - 1
            Dim dr = dsNonTransferred.Rows(x)
            If dr.GetCellValue("pkey") = orderHeader.pkey Then
                With orderHeader
                    dr.SetCellValue("pkey", .pkey)
                    dr.SetCellValue("order_num", .order_num)
                    dr.SetCellValue("cust_id", .cust_id)
                    dr.SetCellValue("cust_name", .cust_name)
                    dr.SetCellValue("phone_afterservice", .phone_afterservice)
                    dr.SetCellValue("photoshot_compare", .photoshot_compare)

                    dr.SetCellValue("payable_amount", .payable_amount)
                    dr.SetCellValue("is_paidoff", .is_paidoff)
                    dr.SetCellValue("is_closed", .is_closed)
                    dr.SetCellValue("create_name", .create_name)
                    dr.SetCellValue("create_date", .create_date)
                    Dim intBalance As Integer = BeautyBase.OrderFactory.GetOrderBalance(.order_num)
                    dr.SetCellValue("balance", intBalance)
                End With

                dr.GetChildRows(0).SetCount(orderItems.Count)
                Dim crows = orderItems
                dr.GetChildRows("ord010_items").SetCount(crows.Count)
                For i As Integer = 0 To crows.Count - 1
                    With dr.GetChildRows("ord010_items")(i)
                        .SetCellValue("heal_detail_no", crows(i).heal_detail_no)
                        .SetCellValue("master_name", crows(i).master_name)
                        .SetCellValue("item_name", crows(i).item_name)
                        .SetCellValue("detail_name", crows(i).detail_name)
                        .SetCellValue("sale_method", crows(i).sale_method)
                        .SetCellValue("qty", crows(i).qty)
                        .SetCellValue("sale_count", crows(i).sale_count)
                        .SetCellValue("sale_price", crows(i).sale_price)
                        .SetCellValue("discount", crows(i).discount)
                        .SetCellValue("additional_items", crows(i).additional_items)
                    End With
                Next

                dr.GetChildRows("ord010_balance").SetCount(crows.Count)
                For i As Integer = 0 To crows.Count - 1
                    With dr.GetChildRows("ord010_balance")(i)
                        .SetCellValue("pkey", crows(i).pkey)
                        .SetCellValue("ord_pkey", crows(i).ord_pkey)
                        .SetCellValue("heal_detail_no", crows(i).heal_detail_no)
                        .SetCellValue("master_name", crows(i).master_name)
                        .SetCellValue("item_name", crows(i).item_name)
                        .SetCellValue("detail_name", crows(i).detail_name)
                        .SetCellValue("sale_count", crows(i).sale_count)

                        .SetCellValue("laser_count", crows(i).laser_count)
                        .SetCellValue("niddle_count", crows(i).niddle_count)
                        .SetCellValue("nursing_count", crows(i).nursing_count)
                    End With
                Next

                dr.GetChildRows("ord010_payment").SetCount(orderPayments.Count)
                For i As Integer = 0 To orderPayments.Count - 1
                    With dr.GetChildRows("ord010_payment")(i)
                        .SetCellValue("pkey", orderPayments(i).pkey)
                        .SetCellValue("payment_descr", orderPayments(i).payment_descr)
                        .SetCellValue("payment_type", orderPayments(i).payment_type)
                        .SetCellValue("order_num", orderPayments(i).order_num)
                        .SetCellValue("create_name", orderPayments(i).create_name)
                        .SetCellValue("create_date", orderPayments(i).create_date)
                        .SetCellValue("create_id", orderPayments(i).create_id)
                        .SetCellValue("amount", orderPayments(i).amount)
                    End With
                Next
                Exit For
            End If
        Next
    End Sub


    Private _goToNextForm As String = Nothing
    Public Property GoToNextForm() As String
        Get
            Return _goToNextForm
        End Get
        Set(ByVal value As String)
            _goToNextForm = value
        End Set
    End Property

    Private Sub FrmActualSearch_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If pb IsNot Nothing Then
            pb.Hide()
            pb.Dispose()
        End If
    End Sub

    Private Sub FrmAppointmentSearch_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        LoadInit()
        SearchOrders()
    End Sub

    Sub LoadInit()
        Dim svrdate = Factory.ServerDateTime
        Dim lst As New List(Of LookupString)
        lst.Add(New LookupString() With {.descr = svrdate.ToString("yyyy年 MM月"), .code = svrdate.ToString("yyyyMM")})
        Dim prev_date = New Date(svrdate.Year, svrdate.Month, 1).AddMonths(-1)
        lst.Add(New LookupString() With {.descr = prev_date.ToString("yyyy年 MM月"), .code = prev_date.ToString("yyyyMM")})

        ucYM.SizeInPoints = 12
        'cbxSearchMonth.DataSource = lst
        'cbxSearchMonth.DisplayMember = "descr"
        'cbxSearchMonth.ValueMember = "code"
        'cbxSearchMonth.SelectedIndex = 0
        'cbxSearchMonth.Enabled = False
        btnSearch.PerformClick()
    End Sub

    'Sub LoadCustList()
    '    If cbxSearchMonth.DataSource Is Nothing Then
    '        cbxSearchMonth.DataSource = BeautyBase.CustFactory.instance.GetCustomers
    '        cbxSearchMonth.DisplayMember = "cust_name"
    '        cbxSearchMonth.ValueMember = "cust_id"
    '    End If
    'End Sub

    Private Sub btnCustSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim frm As New Selectors.frmSelectCustomer
        If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
            'cbxSearchMonth.Text = frm.returnCustomer.cust_id
        End If
    End Sub

    Dim intYear As Integer
    Dim intMonth As Integer

    Dim pb As New frmLoadingData
    Public Sub SearchOrders()
        intYear = ucYM.Year
        intMonth = ucYM.Month

        pb.ShowLoadingBar()
        bwLoad.RunWorkerAsync()



    End Sub
    Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        SearchOrders()
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Sub LoadChildBands(ByVal dr As UltraGridRow)
        Dim pkey As Guid = dr.Cells("pkey").Value
        Dim orderno As String = dr.Cells("order_num").Value

        Dim crows = BeautyBase.OrderFactory.GetOrderItemsByOrderPkey(pkey)
        dsNonTransferred.Rows(dr.Index).GetChildRows("ord010_items").SetCount(crows.Count)
        For i As Integer = 0 To crows.Count - 1
            With dr.ChildBands("ord010_items").Rows(i)
                .Tag = crows(i)
                .Cells("heal_detail_no").Value = crows(i).heal_detail_no
                .Cells("master_name").Value = crows(i).master_name
                .Cells("item_name").Value = crows(i).item_name
                .Cells("detail_name").Value = crows(i).detail_name
                .Cells("sale_method").Value = crows(i).sale_method
                .Cells("qty").Value = crows(i).qty
                .Cells("sale_count").Value = crows(i).sale_count
                .Cells("sale_price").Value = crows(i).sale_price
                .Cells("discount").Value = crows(i).discount
                .Cells("additional_items").Value = crows(i).additional_items
                .Update()
            End With
        Next

        dsNonTransferred.Rows(dr.Index).GetChildRows("ord010_balance").SetCount(crows.Count)
        For i As Integer = 0 To crows.Count - 1
            With dr.ChildBands("ord010_balance").Rows(i)
                .Tag = crows(i)
                .Cells("pkey").Value = crows(i).pkey
                .Cells("ord_pkey").Value = crows(i).ord_pkey
                .Cells("heal_detail_no").Value = crows(i).heal_detail_no
                .Cells("master_name").Value = crows(i).master_name
                .Cells("item_name").Value = crows(i).item_name
                .Cells("detail_name").Value = crows(i).detail_name
                .Cells("sale_count").Value = crows(i).sale_count

                .Cells("laser_count").Value = crows(i).laser_count
                .Cells("niddle_count").Value = crows(i).niddle_count
                .Cells("nursing_count").Value = crows(i).nursing_count

                .Cells("operate_count").Value = crows(i).operate_count
                .Cells("micro_count").Value = crows(i).micro_count

                .Update()
            End With
        Next

        Dim qryProdItems = BeautyBase.OrderFactory.GetProdOrderItems(orderno)
        dsNonTransferred.Rows(dr.Index).GetChildRows("ord020_items").SetCount(qryProdItems.Count)
        For i As Integer = 0 To qryProdItems.Count - 1
            Dim drC = dr.ChildBands("ord020_items").Rows(i)
            drC.Tag = qryProdItems(i)
            With qryProdItems(i)
                drC.Cells("pkey").Value = .pkey
                drC.Cells("orderP_num").Value = .orderP_num
                drC.Cells("prod_name").Value = .prod_name
                drC.Cells("prod_no").Value = .prod_no
                drC.Cells("prod_spec").Value = .prod_spec
                drC.Cells("prod_unit").Value = .prod_unit
                drC.Cells("qty").Value = .qty
                drC.Cells("unit_price").Value = .unit_price
                'drC.Cells("pkey_claimed").Value = item.pkey_claimed

                drC.Update()
            End With
        Next

        Dim qryPayments = BeautyBase.OrderFactory.GetOrderPaymentsByOrderNum(orderno)
        dsNonTransferred.Rows(dr.Index).GetChildRows("ord010_payment").SetCount(qryPayments.Count)
        For i As Integer = 0 To qryPayments.Count - 1
            With dr.ChildBands("ord010_payment").Rows(i)
                .Tag = qryPayments(i)
                .Cells("pkey").Value = qryPayments(i).pkey
                .Cells("payment_descr").Value = qryPayments(i).payment_descr
                .Cells("payment_type").Value = qryPayments(i).payment_type
                .Cells("order_num").Value = qryPayments(i).order_num
                .Cells("create_name").Value = qryPayments(i).create_name
                .Cells("create_date").Value = qryPayments(i).create_date
                .Cells("create_id").Value = qryPayments(i).create_id
                .Cells("amount").Value = qryPayments(i).amount
                .Update()
            End With
        Next
    End Sub
    Private Sub grdResult_BeforeRowExpanded(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CancelableRowEventArgs)

    End Sub

    Private Sub grdResult_AfterRowActivate(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'If grdReceivable.ActiveRow.Band.ParentBand Is Nothing Then
        '    UltraToolbarsManager1.Tools("mnuConsult").SharedProps.Enabled = True
        '    UltraToolbarsManager1.Tools("mnuModifyOrder").SharedProps.Enabled = True
        '    UltraToolbarsManager1.Tools("mnuPrint").SharedProps.Enabled = True
        '    UltraToolbarsManager1.Tools("mnuCustInfo").SharedProps.Enabled = True
        '    If grdReceivable.ActiveRow.GetCellValue("is_closed") IsNot DBNull.Value AndAlso grdReceivable.ActiveRow.GetCellValue("is_closed") Then
        '        UltraToolbarsManager1.Tools("mnuModifyOrder").SharedProps.Caption = "檢視訂單"
        '    Else
        '        UltraToolbarsManager1.Tools("mnuModifyOrder").SharedProps.Caption = "修改訂單"
        '    End If
        'Else
        '    UltraToolbarsManager1.Tools("mnuConsult").SharedProps.Enabled = False
        '    UltraToolbarsManager1.Tools("mnuModifyOrder").SharedProps.Enabled = False
        '    UltraToolbarsManager1.Tools("mnuPrint").SharedProps.Enabled = False
        '    UltraToolbarsManager1.Tools("mnuCustInfo").SharedProps.Enabled = False
        'End If
    End Sub

    Private Sub grdResult_DoubleClickRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs)
        If Not Emp.Permission("CustTran", Emp.enuPermissionType.enable_modify, True) Then
            Exit Sub
        End If

        If grdNonTransferred.ActiveRow.Band.ParentBand Is Nothing Then
            Dim ord_no As String = grdNonTransferred.ActiveRow.Cells("order_num").Value
            Dim frm As New frmOrderSheet()
            AddHandler frm.OnUpdateCompleted, AddressOf OnOrderUpdateCompleted

            frm.currentTreatMode = frmOrderSheet.enuTreatMode.Confirm
            frm.ShowOrderInfo(ord_no)
            If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                'SearchOrders()
            End If
        End If
    End Sub

    Private Sub grdResult_ClickCellButton(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs)
        If e.Cell.Row.Band.ParentBand Is Nothing Then
            Select Case e.Cell.Column.Key
                Case "btnConfirm"
                    Dim is_approved As Boolean = e.Cell.Row.GetCellValue("is_approved")
                    Dim isConfirmed As Boolean = Not is_approved

                    Dim pkey = e.Cell.Row.Cells("pkey").Value
                    Dim obj = CType(e.Cell.Row.Tag, sp_get_receivableResult)
                    obj.is_approved = isConfirmed

                    If isConfirmed Then
                        obj.approved_emp_id = CurrentUser.instance.LoginInfo.emp_id
                        obj.approved_date = Date.Today
                    Else
                        obj.unapproved_emp_id = CurrentUser.instance.LoginInfo.emp_id
                        obj.unapproved_date = Date.Today
                    End If
                    If e.Cell.Row.Cells("accounting_date").Value IsNot DBNull.Value Then
                        obj.accounting_date = e.Cell.Row.Cells("accounting_date").Value
                    End If

                    Dim rs = OrderFactory.UpdatePaymentConfirm(obj)
                    If Not rs.IsSuccess Then
                        Factory.ShowBalloonTip(rs.message, "變更失敗")
                        Exit Sub
                    End If
                    e.Cell.Row.Cells("is_approved").Value = isConfirmed

                    If isConfirmed Then
                        Factory.ShowBalloonTip("此款項已變更為 [已確認]")
                    Else
                        Factory.ShowBalloonTip("此款項已回復為 [待確認]")
                    End If
                    'SearchOrders()
                Case "btnStatus"
                    Dim is_closed As Boolean = e.Cell.Row.GetCellValue("is_closed")
                    Dim order_num As String = e.Cell.Row.GetCellValue("order_num")
                    Dim is_paid As Boolean = e.Cell.Row.GetCellValue("is_paidoff")
                    Dim intBalance As Integer = 0
                    Dim msg As String = ""
                    If Not is_closed Then
                        intBalance = IIf(e.Cell.Row.GetCellValue("balance") Is DBNull.Value, 0, e.Cell.Row.GetCellValue("balance"))
                        If Not is_paid Then
                            msg = String.Format("此訂單尚有" & vbCrLf & "未付清餘額 {0}", intBalance.ToString("$#,##0"))
                        End If
                        intBalance = 0
                        For Each item In e.Cell.Row.ChildBands("ord010_balance").Rows
                            If (item.GetCellValue("sale_count") - (item.GetCellValue("laser_count") + item.GetCellValue("niddle_count") + item.GetCellValue("nursing_count"))) > 0 Then
                                intBalance += (item.GetCellValue("sale_count") - (item.GetCellValue("laser_count") + item.GetCellValue("niddle_count") + item.GetCellValue("nursing_count")))
                            End If
                        Next

                        If intBalance > 0 Then
                            If String.IsNullOrEmpty(msg) Then
                                msg = String.Format("此訂單尚有" & vbCrLf & "剩餘診療次數 {0} 次", intBalance.ToString())
                            Else
                                msg &= vbCrLf & String.Format("剩餘診療次數 {0} 次", intBalance.ToString())
                            End If
                        End If

                        If String.IsNullOrEmpty(msg) Then
                            msg = String.Format("確定將此訂單 [{0}]" & vbCrLf & "變更為[已結案] ?", order_num)
                        Else
                            msg &= vbCrLf & vbCrLf & String.Format("確定將此訂單 [{0}]" & vbCrLf & "變更為[已結案] ?", order_num)
                        End If
                        If MessageBox.Show(msg, "狀態變更警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.OK Then

                            Dim rs = BeautyBase.OrderFactory.UpdateOrderStatus(order_num, True)
                            If rs.IsSuccess Then
                                e.Cell.Row.Cells("is_closed").Value = True
                                e.Cell.ButtonAppearance.ForeColor = Color.FromArgb(255, 128, 128, 128)
                            End If
                        End If
                    Else
                        If MessageBox.Show(String.Format("確定將此訂單 [{0}]" & vbCrLf & "變更為[未結案] ?", order_num), "狀態變更警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.OK Then

                            Dim rs = BeautyBase.OrderFactory.UpdateOrderStatus(order_num, False)
                            If rs.IsSuccess Then
                                e.Cell.Row.Cells("is_closed").Value = False
                                e.Cell.ButtonAppearance.ForeColor = Color.Black
                            End If
                        End If
                    End If
            End Select
        ElseIf e.Cell.Row.Band.ParentBand IsNot Nothing Then
            Dim pkey As Guid = e.Cell.Row.Cells("pkey").Value
            Dim heal_detail_no As String = e.Cell.Row.Cells("heal_detail_no").Value
            Dim order_num As String = ""
            If e.Cell.Row.ParentRow IsNot Nothing Then
                order_num = e.Cell.Row.ParentRow.Cells("order_num").Value
            End If

            Select Case e.Cell.Column.Key
                Case "laser_count"
                    Dim frm As New frmTherapyLaser
                    frm.pkey = pkey
                    frm.order_num = order_num
                    frm.heal_detail_no = heal_detail_no
                    If frm.ShowDialog = Windows.Forms.DialogResult.OK Then

                    End If
                    Dim dic As Dictionary(Of String, Integer) = BeautyBase.Treatment.instance.GetTherapyCount(pkey)
                    e.Cell.Value = dic("laser")
                Case "niddle_count"
                    Dim frm As New frmTherapyNiddle
                    frm.pkey = pkey
                    frm.order_num = order_num
                    frm.heal_detail_no = heal_detail_no
                    If frm.ShowDialog = Windows.Forms.DialogResult.OK Then

                    End If
                    Dim dic As Dictionary(Of String, Integer) = BeautyBase.Treatment.instance.GetTherapyCount(pkey)
                    e.Cell.Value = dic("niddle")
                Case "nursing_count"
                    Dim frm As New frmTherapyNursing
                    frm.pkey = pkey
                    frm.order_num = order_num
                    frm.heal_detail_no = heal_detail_no
                    If frm.ShowDialog = Windows.Forms.DialogResult.OK Then

                    End If
                    Dim dic As Dictionary(Of String, Integer) = BeautyBase.Treatment.instance.GetTherapyCount(pkey)
                    e.Cell.Value = dic("nursing")
            End Select
        End If

    End Sub

    Private Sub grdNonTransferred_BeforeRowExpanded(sender As Object, e As CancelableRowEventArgs) Handles grdNonTransferred.BeforeRowExpanded

        Dim gr = e.Row
        Select Case e.Row.Band.Key
            Case "ord010"
                If Not bwLoadItems.IsBusy Then
                    pb.ShowLoadingBar()
                    bwLoadItems.RunWorkerAsync(New Object() {gr, False})
                End If
        End Select

    End Sub

    Private Sub grdReceivable_DoubleClickRow(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles grdNonTransferred.DoubleClickRow
        Select Case e.Row.Band.Key
            Case "ord010"
                e.Row.Expanded = Not e.Row.Expanded
            Case "ord010_payment"
                Dim ord_no As String = e.Row.Cells("order_num").Value
                OrderFactory.CurrentFormMode = Factory.enuFormMode.Display
                Dim frm As New frmOrderViewer
                frm.currentTreatMode = frmOrderSheet.enuTreatMode.Confirm
                frm.ShowOrderInfo(ord_no)
                frm.ShowDialog(Me)
        End Select

    End Sub

    Private _NonTransferredList As List(Of sp_fin_GetActualSearchResult)
    Public Property NonTransferredList() As List(Of sp_fin_GetActualSearchResult)
        Get
            Return _NonTransferredList
        End Get
        Set(ByVal value As List(Of sp_fin_GetActualSearchResult))
            _NonTransferredList = value
        End Set
    End Property

    Private _TransferredList As List(Of sp_fin_GetActualSearchResult)
    Public Property TransferredList() As List(Of sp_fin_GetActualSearchResult)
        Get
            Return _TransferredList
        End Get
        Set(ByVal value As List(Of sp_fin_GetActualSearchResult))
            _TransferredList = value
        End Set
    End Property

    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        Dim lst = OrderFactory.GetFinActualSearch(intYear, intMonth, Nothing)
        NonTransferredList = lst.Where(Function(p) p.is_transferred = False).ToList ' OrderFactory.GetFinActualSearch(intYear, intMonth, False)
        TransferredList = lst.Where(Function(p) p.is_transferred = True).ToList ' OrderFactory.GetFinActualSearch(intYear, intMonth, True)
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim lst As List(Of sp_fin_GetActualSearchResult)
                        lst = NonTransferredList
                        dsNonTransferred.Rows.SetCount(lst.Count)
                        For i As Integer = 0 To lst.Count - 1
                            Dim gr = grdNonTransferred.Rows(i)
                            Dim dr As UltraDataRow = gr.ListObject
                            With gr
                                dr.Tag = lst(i)
                                .Tag = lst(i)
                                If lst(i).acc_date.HasValue Then
                                    .Cells("acc_date").Value = lst(i).acc_date.Value.ToString("dd日")
                                End If

                                .Cells("cash").Value = lst(i).cash
                                .Cells("checks").Value = lst(i).checks
                                .Cells("credit").Value = lst(i).credit
                                .Cells("remit").Value = lst(i).remit
                                .Cells("refund").Value = lst(i).refund
                                .Cells("handsheet").Value = lst(i).handsheet
                                .Cells("third").Value = lst(i).third
                                .Cells("agency").Value = lst(i).agency
                                .Update()


                            End With
                        Next


                        lst = TransferredList
                        dsTransferred.Rows.SetCount(lst.Count)
                        For i As Integer = 0 To lst.Count - 1
                            Dim gr = grdTransferred.Rows(i)
                            Dim dr As UltraDataRow = gr.ListObject
                            With gr
                                .Tag = lst(i)
                                dr.Tag = lst(i)
                                .Cells("acc_date").Value = lst(i).acc_date
                                .Cells("cash").Value = lst(i).cash
                                .Cells("checks").Value = lst(i).checks
                                .Cells("credit").Value = lst(i).credit
                                .Cells("remit").Value = lst(i).remit
                                .Cells("refund").Value = lst(i).refund
                                .Cells("handsheet").Value = lst(i).handsheet
                                .Cells("third").Value = lst(i).third
                                .Cells("agency").Value = lst(i).agency
                                .Update()
                            End With
                        Next

                        pb.Hide()
                    End Sub)
    End Sub

    Private Sub grdTransferred_BeforeRowExpanded(sender As Object, e As CancelableRowEventArgs) Handles grdTransferred.BeforeRowExpanded
        Dim gr = e.Row
        Select Case e.Row.Band.Key
            Case "ord010"
                If Not bwLoadItems.IsBusy Then
                    pb.ShowLoadingBar()
                    bwLoadItems.RunWorkerAsync(New Object() {gr, True})
                End If
        End Select
        
        
    End Sub

    Private Sub bwLoadItems_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadItems.DoWork
        Dim objs As Object() = e.Argument
        Dim gr As UltraGridRow = objs(0)
        Dim is_transferred As Boolean = objs(1)
        Dim dte As Date = CType(gr.Tag, sp_fin_GetActualSearchResult).acc_date
        Dim qry = OrderFactory.GetOrderPaymentsByCreateDate(dte, is_transferred)
        e.Result = New Object() {gr, qry}

        
    End Sub

    Private Sub bwLoadItems_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadItems.RunWorkerCompleted
        Try
            BeginInvoke(New MethodInvoker(Sub()
                                              pb.Hide()
                                              Dim objs As Object() = e.Result
                                              Dim gr As UltraGridRow = objs(0)
                                              Dim qry As List(Of ord010_payment) = objs(1)
                                              Dim dr As UltraDataRow = gr.ListObject
                                              dr.GetChildRows("ord010_payment").SetCount(qry.Count)
                                              For j As Integer = 0 To qry.Count - 1
                                                  Dim grr = gr.ChildBands("ord010_payment").Rows(j)
                                                  Dim drr As UltraDataRow = grr.ListObject
                                                  drr.Tag = qry(j)
                                                  grr.Tag = qry(j)
                                                  grr.Cells("order_num").Value = qry(j).order_num
                                                  grr.Cells("cust_name").Value = qry(j).cust_name
                                                  grr.Cells("payment_type").Value = qry(j).payment_descr
                                                  grr.Cells("amount").Value = qry(j).amount
                                                  grr.Cells("refund_type").Value = qry(j).refund_type_name
                                                  grr.Cells("create_name").Value = qry(j).create_name
                                                  grr.Cells("order_create_name").Value = qry(j).order_create_name

                                                  grr.Update()
                                              Next

                                          End Sub))
        Catch ex As Exception

        End Try

    End Sub

    Private Sub grdTransferred_DoubleClickRow(sender As Object, e As DoubleClickRowEventArgs) Handles grdTransferred.DoubleClickRow
        Select Case e.Row.Band.Key
            Case "ord010"
                e.Row.Expanded = Not e.Row.Expanded
            Case "ord010_payment"
                Dim ord_no As String = e.Row.Cells("order_num").Value
                OrderFactory.CurrentFormMode = Factory.enuFormMode.Display
                Dim frm As New frmOrderViewer
                frm.currentTreatMode = frmOrderSheet.enuTreatMode.Confirm
                frm.ShowOrderInfo(ord_no)
                frm.ShowDialog(Me)
        End Select
    End Sub

    Private Sub FrmActualSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If e.Control Then
            Select Case e.KeyCode
                Case Keys.T
                    Factory.SetUcYearMonthPermission(ucYM)
            End Select
        End If
    End Sub
End Class