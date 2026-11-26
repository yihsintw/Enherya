Imports Infragistics.Win.UltraWinToolbars
Imports Infragistics.Win
Imports BeautyDAL
Imports Infragistics.Win.UltraWinGrid
Imports BeautyBase

Public Class FrmReceivableConfirm

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuExit"
                Me.Close()
            Case "mnuConsult"
                If Not Emp.Permission("CustCst", Emp.enuPermissionType.enable_access, True) Then
                    Exit Sub
                End If

                If grdReceivable.ActiveRow.Band.ParentBand Is Nothing Then
                    Dim cust_id As String = grdReceivable.ActiveRow.Cells("cust_id").Value
                    Dim frm As New FrmCustomerConsult
                    frm.cust_id = cust_id
                    frm.ShowDialog(Me)
                End If
            Case "mnuModifyOrder"
                If Not Emp.Permission("CustTran", Emp.enuPermissionType.enable_modify) Then
                    Factory.ModifyDeny()
                    Exit Sub
                End If

                If grdReceivable.ActiveRow.Band.ParentBand Is Nothing Then
                    Dim ord_no As String = grdReceivable.ActiveRow.Cells("order_num").Value
                    Dim frm As New frmOrderSheet()
                    AddHandler frm.OnUpdateCompleted, AddressOf OnOrderUpdateCompleted

                    frm.currentTreatMode = frmOrderSheet.enuTreatMode.Confirm
                    frm.ShowOrderInfo(ord_no)
                    If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                        SearchOrders()
                    End If
                End If
            Case "mnuPrint"
                If grdReceivable.ActiveRow.Band.ParentBand Is Nothing Then
                    Dim ord_no As String = grdReceivable.ActiveRow.Cells("order_num").Value
                    Dim frm As New ReportViewer(ord_no, ReportViewer.enuFormName.OrderAgreement)
                    frm.ShowDialog(My.Forms.main)
                End If
            Case "mnuCustInfo"
                If Not Emp.Permission("Cust", Emp.enuPermissionType.enable_access) Then
                    Factory.AccessDeny()
                    Exit Sub
                End If

                If grdReceivable.ActiveRow.Band.ParentBand Is Nothing Then
                    Dim cust_id As String = grdReceivable.ActiveRow.Cells("cust_id").Value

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

    Private Sub FrmAppointmentSearch_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        LoadInit()
    End Sub

    Dim pb As frmLoadingData = My.Forms.frmLoadingData
    Sub LoadInit()
        UcYM.SetPermissionType(ucYearMonth.enuPermissionType.Limited, True)
        If Not bwInitLoad.IsBusy Then
            pb.ShowLoadingBar()
            bwInitLoad.RunWorkerAsync()
        End If
        'SearchOrders()
    End Sub

    Sub LoadOrderStatus()
        If cbxPaidType.DataSource Is Nothing Then
            Dim retval = BeautyBase.LookupFactory.GetOrderStatus
            cbxPaidType.DataSource = retval
            cbxPaidType.DisplayMember = "descr"
            cbxPaidType.ValueMember = "code"
            cbxPaidType.Value = "A"
        End If
    End Sub
    Sub LoadBalanceStatus()
        If cbxConfirmStatus.DataSource Is Nothing Then
            Dim retval = BeautyBase.LookupFactory.GetOrderBalanceStatus
            cbxConfirmStatus.DataSource = retval
            cbxConfirmStatus.DisplayMember = "descr"
            cbxConfirmStatus.ValueMember = "code"
            cbxConfirmStatus.Value = "U"
        End If
    End Sub

    Sub LoadCustList()
        'If cbxCustName.DataSource Is Nothing Then
        '    cbxCustName.DataSource = BeautyBase.CustFactory.instance.GetCustomers
        '    cbxCustName.DisplayMember = "cust_name"
        '    cbxCustName.ValueMember = "cust_id"
        'End If
    End Sub

    Private Sub btnCustSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'Dim frm As New Selectors.frmSelectCustomer
        'If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
        '    cbxCustName.Text = frm.returnCustomer.cust_id
        'End If
    End Sub

    'Dim pb As New frmLoadingData
    Public Sub SearchOrders()
        Dim order_num As String = txtOrdNo.Text
        Dim confirmStatus As String = cbxConfirmStatus.Value
        Dim paidType As String = cbxPaidType.Value
        Dim dateFrom As Date? = Nothing
        Dim dateEnd As Date? = Nothing

        dateFrom = UcYM.GetFirstDayOfTheMonth
        dateEnd = UcYM.GetLastDayOfTheMonth

        Dim dic As New Dictionary(Of String, Object)
        dic.Add("order_num", order_num)
        dic.Add("cust_id", txtCustName.Tag)
        dic.Add("confirm_status", confirmStatus)
        dic.Add("paid_type", paidType)
        dic.Add("date_from", dateFrom)
        dic.Add("date_end", dateEnd)

        pb.ShowLoadingBar()
        bwLoad.RunWorkerAsync(dic)





        'LoadInit()
        'If Not String.IsNullOrEmpty(cust_id) Then
        '    cbxCustName.Value = cust_id
        'Else
        '    cust_id = cbxCustName.Value
        'End If
        'Dim order_no As String = txtOrdNo.Value
        'Dim orderStatus As String = cbxPaidType.Value
        'Dim balanceStatus As String = cbxConfirmStatus.Value

        ''If String.IsNullOrEmpty(order_no) AndAlso String.IsNullOrEmpty(cust_id) Then
        ''    BeautyBase.Factory.ShowBalloonTip("至少輸入一個查詢條件", "查詢提醒")
        ''    Exit Sub
        ''End If
        'Dim qry = BeautyBase.OrderFactory.SearchOrders(order_no, cust_id, orderStatus, balanceStatus)
        'dsReceivable.Rows.SetCount(qry.Count)
        'For i As Integer = 0 To qry.Count - 1
        '    Dim item = qry(i)
        '    Dim dr = grdReceivable.Rows(i) ' UltraDataSource1.Rows(i)
        '    dr.Tag = item
        '    With item
        '        dr.Cells("pkey").Value = .pkey
        '        dr.Cells("order_num").Value = .order_num
        '        dr.Cells("cust_id").Value = .cust_id
        '        dr.Cells("cust_name").Value = .cust_name
        '        dr.Cells("phone_afterservice").Value = .phone_afterservice
        '        dr.Cells("photoshot_compare").Value = .photoshot_compare
        '        dr.Cells("payable_amount").Value = .payable_amount
        '        dr.Cells("is_paidoff").Value = .is_paidoff
        '        dr.Cells("is_closed").Value = IIf(.is_closed.HasValue, .is_closed, False)
        '        dr.Cells("create_name").Value = .create_name
        '        dr.Cells("create_date").Value = .create_date
        '        Dim intBalance As Integer = BeautyBase.OrderFactory.GetOrderBalance(.order_num)
        '        dr.Cells("balance").Value = intBalance
        '        dr.Update()
        '    End With

        '    LoadChildBands(dr)
        'Next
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
    Private Sub grdResult_BeforeRowExpanded(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CancelableRowEventArgs) Handles grdReceivable.BeforeRowExpanded

    End Sub

    Private Sub grdResult_AfterRowActivate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles grdReceivable.AfterRowActivate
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

    Private Sub grdResult_DoubleClickRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles grdReceivable.DoubleClickRow
        If Not Emp.Permission("CustTran", Emp.enuPermissionType.enable_modify, True) Then
            Exit Sub
        End If
        If grdReceivable.ActiveCell IsNot Nothing Then
            Select Case grdReceivable.ActiveCell.Column.Key
                Case "accounting_date", "btnConfirm"
                    Exit Sub
            End Select
        End If
        If grdReceivable.ActiveRow.Band.ParentBand Is Nothing Then
            Dim ord_no As String = grdReceivable.ActiveRow.Cells("order_num").Value
            Dim frm As New frmOrderSheet()
            AddHandler frm.OnUpdateCompleted, AddressOf OnOrderUpdateCompleted

            frm.currentTreatMode = frmOrderSheet.enuTreatMode.Confirm
            frm.ShowOrderInfo(ord_no)
            If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                'SearchOrders()
            End If
        End If
    End Sub

    Private Sub grdResult_ClickCellButton(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdReceivable.ClickCellButton
        If e.Cell.Row.Band.ParentBand Is Nothing Then
            Select Case e.Cell.Column.Key
                Case "btnConfirm"
                    Dim is_approved As Boolean = e.Cell.Row.GetCellValue("is_approved")
                    Dim isConfirmed As Boolean = Not is_approved

                    Dim pkey = e.Cell.Row.Cells("pkey").Value
                    Dim obj = CType(e.Cell.Row.Tag, sp_get_receivableResult)
                    obj.is_approved = isConfirmed
                    e.Cell.Row.Cells("is_approved").Value = isConfirmed

                    If isConfirmed Then
                        obj.approved_emp_id = CurrentUser.instance.LoginInfo.emp_id
                        obj.approved_date = Date.Today
                        'e.Cell.Row.Cells("handle_date").Value = obj.approved_date
                        'e.Cell.Row.Cells("handle_emp").Value = obj.approved_emp_id

                        'obj.accounting_date = obj.approved_date
                        'e.Cell.Row.Cells("accounting_date").Value = obj.accounting_date
                    Else
                        obj.unapproved_emp_id = CurrentUser.instance.LoginInfo.emp_id
                        obj.unapproved_date = Date.Today

                        obj.accounting_date = Nothing
                        e.Cell.Row.Cells("accounting_date").Value = DBNull.Value
                    End If
                    'If e.Cell.Row.Cells("accounting_date").Value IsNot DBNull.Value Then
                    '    obj.accounting_date = e.Cell.Row.Cells("accounting_date").Value
                    'End If

                    Dim rs = OrderFactory.UpdatePaymentConfirm(obj)
                    If Not rs.IsSuccess Then
                        Factory.ShowBalloonTip(rs.message, "變更失敗")
                        Exit Sub
                    End If
                    e.Cell.Row.Cells("is_approved").Value = isConfirmed

                    If obj.accounting_date.HasValue Then
                        e.Cell.Row.Cells("accounting_date").Activation = Activation.NoEdit
                    Else
                        e.Cell.Row.Cells("accounting_date").Activation = Activation.AllowEdit
                    End If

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

    Private Sub grdResult_InitializeRow(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.InitializeRowEventArgs) Handles grdReceivable.InitializeRow
        If e.Row.ParentRow Is Nothing Then
            If e.Row.GetCellValue("is_approved") IsNot DBNull.Value AndAlso e.Row.GetCellValue("is_approved") Then
                e.Row.Cells("btnConfirm").ButtonAppearance.ForeColor = Color.FromArgb(255, 64, 64, 64)
                e.Row.Cells("btnConfirm").ButtonAppearance.BackColor = Color.FromArgb(255, 192, 192, 192)
            Else
                e.Row.Cells("btnConfirm").ButtonAppearance.ForeColor = Color.Black
                e.Row.Cells("btnConfirm").ButtonAppearance.BackColor = Color.FromArgb(255, 255, 225, 225)
            End If
        End If
    End Sub

    Private Sub grdReceivable_AfterCellUpdate(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdReceivable.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "accounting_date"
                If e.Cell.Value IsNot DBNull.Value Then
                    CType(e.Cell.Row.Tag, sp_get_receivableResult).accounting_date = e.Cell.Value
                    e.Cell.Row.Cells("btnConfirm").Activation = Activation.AllowEdit
                Else
                    e.Cell.Row.Cells("btnConfirm").Activation = Activation.Disabled
                    CType(e.Cell.Row.Tag, sp_get_receivableResult).accounting_date = Nothing
                End If
        End Select
    End Sub

    Private Sub grdReceivable_CellChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdReceivable.CellChange
        Select Case e.Cell.Column.Key
            Case "accounting_date"
                e.Cell.Row.Cells("btnConfirm").Activation = Activation.AllowEdit
        End Select
    End Sub

    Private _nontransferredList As List(Of sp_get_receivableResult)
    Public Property NonTransferredList() As List(Of sp_get_receivableResult)
        Get
            Return _nontransferredList
        End Get
        Set(ByVal value As List(Of sp_get_receivableResult))
            _nontransferredList = value
        End Set
    End Property
    Private _transferredList As List(Of sp_get_receivableResult)
    Public Property TransferredList() As List(Of sp_get_receivableResult)
        Get
            Return _transferredList
        End Get
        Set(ByVal value As List(Of sp_get_receivableResult))
            _transferredList = value
        End Set
    End Property


    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        Dim dic As Dictionary(Of String, Object) = e.Argument
        Dim order_num As String = dic("order_num")
        Dim cust_id As String = dic("cust_id")
        Dim confirmStatus As String = dic("confirm_status")
        Dim paidType As String = dic("paid_type")
        Dim dateFrom As Nullable(Of Date) = dic("date_from")
        Dim dateEnd As Nullable(Of Date) = dic("date_end")
        Dim lst = OrderFactory.GetReceivableByCriteria(order_num, cust_id, confirmStatus, paidType, dateFrom, dateEnd, Nothing)
        NonTransferredList = lst.Where(Function(p) p.is_transferred = False).ToList
        TransferredList = lst.Where(Function(p) p.is_transferred = True).ToList
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim lst As List(Of sp_get_receivableResult) = NonTransferredList
                        dsNonTransferred.Rows.Clear()
                        dsNonTransferred.Rows.SetCount(lst.Count)
                        For i As Integer = 0 To lst.Count - 1
                            Dim gr = grdReceivable.Rows(i)
                            Dim dr As UltraDataRow = gr.ListObject
                            With gr
                                dr.Tag = lst(i)
                                .Tag = lst(i)
                                .Cells("pkey").Value = lst(i).pkey
                                .Cells("order_num").Value = lst(i).order_num
                                .Cells("cust_id").Value = lst(i).cust_id
                                .Cells("cust_name").Value = lst(i).cust_name
                                .Cells("payable_amount").Value = lst(i).payable_amount
                                .Cells("payment_type").Value = lst(i).payment_type
                                .Cells("payment_amount").Value = lst(i).payment_amount
                                .Cells("handle_emp").Value = lst(i).handle_emp
                                .Cells("handle_date").Value = lst(i).handle_date
                                .Cells("invoice_type").Value = lst(i).invoice_type
                                .Cells("invoice_no").Value = lst(i).invoice_no
                                .Cells("is_approved").Value = lst(i).is_approved
                                .Cells("order_date").Value = lst(i).order_date
                                If lst(i).accounting_date.HasValue Then
                                    .Cells("accounting_date").Value = lst(i).accounting_date.Value
                                    .Cells("btnConfirm").Activation = Activation.NoEdit
                                Else
                                    .Cells("btnConfirm").Activation = Activation.Disabled
                                End If
                                If lst(i).is_approved AndAlso lst(i).accounting_date.HasValue Then
                                    .Cells("accounting_date").Activation = Activation.NoEdit
                                Else
                                    .Cells("accounting_date").Activation = Activation.AllowEdit
                                End If

                                If lst(i).secret_garden Then
                                    .Cells("comment").Value = "私密花園診所"
                                End If
                                .Update()
                            End With
                        Next
                        grdReceivable.DisplayLayout.Bands("ord010").Columns("order_num").SortIndicator = SortIndicator.Ascending

                        lst = TransferredList
                        dsTransferred.Rows.Clear()
                        dsTransferred.Rows.SetCount(lst.Count)
                        For i As Integer = 0 To lst.Count - 1
                            Dim gr = grdTransferred.Rows(i)
                            Dim dr As UltraDataRow = gr.ListObject
                            With gr
                                dr.Tag = lst(i)
                                .Tag = lst(i)
                                .Cells("pkey").Value = lst(i).pkey
                                .Cells("order_num").Value = lst(i).order_num
                                .Cells("cust_id").Value = lst(i).cust_id
                                .Cells("cust_name").Value = lst(i).cust_name
                                .Cells("payable_amount").Value = lst(i).payable_amount
                                .Cells("payment_type").Value = lst(i).payment_type
                                .Cells("payment_amount").Value = lst(i).payment_amount
                                .Cells("handle_emp").Value = lst(i).handle_emp
                                .Cells("handle_date").Value = lst(i).handle_date
                                .Cells("invoice_type").Value = lst(i).invoice_type
                                .Cells("invoice_no").Value = lst(i).invoice_no
                                .Cells("is_approved").Value = lst(i).is_approved
                                .Cells("order_date").Value = lst(i).order_date
                                If lst(i).accounting_date.HasValue Then
                                    .Cells("accounting_date").Value = lst(i).accounting_date.Value
                                    .Cells("btnConfirm").Activation = Activation.NoEdit
                                Else
                                    .Cells("btnConfirm").Activation = Activation.Disabled
                                End If

                                If lst(i).secret_garden Then
                                    .Cells("comment").Value = "私密花園診所"
                                End If
                                .Update()
                            End With
                        Next

                        pb.Hide()
                    End Sub)
    End Sub

    Private Sub txtCustName_EditorButtonClick(sender As Object, e As UltraWinEditors.EditorButtonEventArgs) Handles txtCustName.EditorButtonClick
        Dim frm As New Selectors.frmSelectCustomer
        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            txtCustName.Text = frm.returnCustomer.cust_name
            txtCustName.Tag = frm.returnCustomer.cust_id
        Else
            txtCustName.Text = ""
            txtCustName.Tag = Nothing
        End If
    End Sub

    Private Sub grdTransferred_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdTransferred.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "accounting_date"
                If e.Cell.Value IsNot DBNull.Value Then
                    CType(e.Cell.Row.Tag, sp_get_receivableResult).accounting_date = e.Cell.Value
                    e.Cell.Row.Cells("btnConfirm").Activation = Activation.AllowEdit
                Else
                    e.Cell.Row.Cells("btnConfirm").Activation = Activation.Disabled
                    CType(e.Cell.Row.Tag, sp_get_receivableResult).accounting_date = Nothing
                End If
        End Select
    End Sub

    Private Sub grdTransferred_CellChange(sender As Object, e As CellEventArgs) Handles grdTransferred.CellChange
        Select Case e.Cell.Column.Key
            Case "accounting_date"
                e.Cell.Row.Cells("btnConfirm").Activation = Activation.AllowEdit
        End Select
    End Sub

    Private Sub grdTransferred_ClickCellButton(sender As Object, e As CellEventArgs) Handles grdTransferred.ClickCellButton
        If e.Cell.Row.Band.ParentBand Is Nothing Then
            Select Case e.Cell.Column.Key
                Case "btnConfirm"
                    Dim is_approved As Boolean = e.Cell.Row.GetCellValue("is_approved")
                    Dim isConfirmed As Boolean = Not is_approved

                    Dim pkey = e.Cell.Row.Cells("pkey").Value
                    Dim obj = CType(e.Cell.Row.Tag, sp_get_receivableResult)
                    obj.is_approved = isConfirmed
                    e.Cell.Row.Cells("is_approved").Value = isConfirmed

                    If isConfirmed Then
                        obj.approved_emp_id = CurrentUser.instance.LoginInfo.emp_id
                        obj.approved_date = Date.Today
                        'e.Cell.Row.Cells("handle_date").Value = obj.approved_date
                        'e.Cell.Row.Cells("handle_emp").Value = obj.approved_emp_id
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

    Private Sub bwInitLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwInitLoad.DoWork
        Dim lst = LookupFactory.GetPaymentType()
        e.Result = lst
    End Sub

    Private Sub bwInitLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwInitLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim lst As List(Of sys_payment_type) = e.Result
                        lst.Insert(0, New sys_payment_type() With {.description = "全部", .payment_type = "ALL"})
                        cbxPaidType.DataSource = lst
                        cbxPaidType.DisplayMember = "description"
                        cbxPaidType.ValueMember = "payment_type"

                        'LoadCustList()
                        cbxConfirmStatus.Value = "U"
                        cbxPaidType.Value = "ALL"
                    End Sub)
    End Sub

    Private Sub FrmReceivableConfirm_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.Control Then
            Select Case e.KeyCode
                Case Keys.T
                    Factory.SetUcYearMonthPermission(UcYM)
            End Select
        End If
    End Sub
End Class