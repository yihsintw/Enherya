Imports Infragistics.Win.UltraWinToolbars
Imports Infragistics.Win
Imports BeautyDAL
Imports Infragistics.Win.UltraWinGrid
Imports BeautyBase
Imports Infragistics.Win.UltraWinDataSource
Imports System.ComponentModel

Public Class FrmOrderClosing

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuExit"
                Me.Close()
            Case "mnuConsult"
                If Not Emp.Permission("CustCst", Emp.enuPermissionType.enable_access, True) Then
                    Exit Sub
                End If

                If grdResult.ActiveRow.Band.ParentBand Is Nothing Then
                    Dim cust_id As String = grdResult.ActiveRow.Cells("cust_id").Value
                    Dim frm As New FrmCustomerConsult
                    frm.cust_id = cust_id
                    frm.ShowDialog(Me)
                End If
            Case "mnuModifyOrder"
                If Not Emp.Permission("CustTran", Emp.enuPermissionType.enable_modify) Then
                    Factory.ModifyDeny()
                    Exit Sub
                End If

                If grdResult.ActiveRow.Band.ParentBand Is Nothing Then
                    Dim ord_no As String = grdResult.ActiveRow.Cells("order_num").Value
                    Dim frm As New frmOrderSheet()
                    AddHandler frm.OnUpdateCompleted, AddressOf OnOrderUpdateCompleted

                    frm.currentTreatMode = frmOrderSheet.enuTreatMode.Confirm
                    frm.ShowOrderInfo(ord_no)
                    If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                        SearchOrders()
                    End If
                End If
            Case "mnuPrint"
                If grdResult.ActiveRow.Band.ParentBand Is Nothing Then
                    Dim ord_no As String = grdResult.ActiveRow.Cells("order_num").Value
                    Dim frm As New ReportViewer(ord_no, ReportViewer.enuFormName.OrderAgreement)
                    frm.ShowDialog(My.Forms.main)
                End If
            Case "mnuCustInfo"
                If Not Emp.Permission("Cust", Emp.enuPermissionType.enable_access) Then
                    Factory.AccessDeny()
                    Exit Sub
                End If

                If grdResult.ActiveRow.Band.ParentBand Is Nothing Then
                    Dim cust_id As String = grdResult.ActiveRow.Cells("cust_id").Value

                    Dim frm As New frmCustProfile(cust_id)
                    frm.Show(My.Forms.MainMenu)
                    Me.Close()
                End If

        End Select
    End Sub

    Sub OnOrderUpdateCompleted(ByVal sender As Object, ByVal order_num As String)
        Dim ordObj = BeautyBase.OrderFactory.GetOrderByOrderNum(order_num)
        'Dim dr = grdResult.Rows.Where(Function(p) p.Cells("order_num").Value = order_num).FirstOrDefault
        For x As Integer = 0 To dsOrd010.Rows.Count - 1
            Dim dr = dsOrd010.Rows(x)
            If dr.GetCellValue("pkey") = OrderHeader.pkey Then
                With OrderHeader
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
                    Dim intPayment As Integer
                    Dim intBalance As Integer
                    BeautyBase.OrderFactory.GetOrderBalance(.order_num, intPayment, intBalance)
                    dr.SetCellValue("balance", intBalance)
                End With

                dr.GetChildRows(0).SetCount(OrderItems.Count)
                Dim crows = OrderItems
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

    Dim pb As New frmLoadingData
    Sub LoadInit()
        Dim svrDate = Factory.ServerDateTime
        ordMonth.Year = svrDate.Year
        ordMonth.Month = svrDate.Month
        If Not bwInitLoad.IsBusy Then
            pb.ShowLoadingBar()
            bwInitLoad.RunWorkerAsync()
        End If

    End Sub
    Dim OrderStatusList As List(Of LookupString)
    Sub LoadOrderStatus()
        OrderStatusList = BeautyBase.LookupFactory.GetOrderStatus
    End Sub
    Dim BalanceStatusList As List(Of LookupString)
    Sub LoadBalanceStatus()
        BalanceStatusList = BeautyBase.LookupFactory.GetOrderBalanceStatus
    End Sub

    Sub LoadCustList()
        'If cbxCustName.DataSource Is Nothing Then
        '    cbxCustName.DataSource = BeautyBase.CustFactory.instance.GetCustomers
        '    cbxCustName.DisplayMember = "cust_name"
        '    cbxCustName.ValueMember = "cust_id"
        'End If
    End Sub

    Private Sub btnCustSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCustSearch.Click
        Dim frm As New Selectors.frmSelectCustomer
        If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
            txtCustName.Value = frm.returnCustomer.cust_name
            txtCustName.Tag = frm.returnCustomer.cust_id
        End If
    End Sub

    Dim CustName As String = ""
    Dim OrderNum As String = ""
    Dim OrderStatus As String = ""
    Dim BalanceStatus As String = ""
    Dim dateFrom As Date, dateEnd As Date
    Public Sub SearchOrders(Optional ByVal cust_id As String = "")
        'LoadInit()
        If Not String.IsNullOrEmpty(cust_id) Then
            Dim custObj As customer = CustFactory.instance.GetCustomer(cust_id)
            If custObj IsNot Nothing Then
                CustName = custObj.cust_name
                txtCustName.Text = CustName
            End If
        Else
            CustName = txtCustName.Text
        End If
        orderNum = txtOrdNo.Value
        orderStatus = cbxOrderStatus.Value
        balanceStatus = cbxBalanceStatus.Value

        Dim searchYear = ordMonth.Year
        Dim searchMonth = ordMonth.Month
        dateFrom = New Date(searchYear, searchMonth, 1)
        dateEnd = dateFrom.AddMonths(1).AddDays(-1)
        If Not bwLoad.IsBusy Then
            pb.ShowLoadingBar()
            bwLoad.RunWorkerAsync()
        End If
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

        Dim ds_dr As UltraDataRow = Nothing
        For Each item As UltraDataRow In dsOrd010.Rows
            If item.GetCellValue("order_num") = dr.Cells("order_num").Value Then
                ds_dr = item
                Exit For
            End If
        Next

        Dim crows = BeautyBase.OrderFactory.GetOrderItemsByOrderPkey(pkey).Where(Function(p) Not p.parent_ckey.HasValue).ToList()
        ds_dr.GetChildRows("ord010_items").SetCount(crows.Count)
        For i As Integer = 0 To crows.Count - 1
            Dim drr = dr.ChildBands("ord010_items").Rows(i)
            With drr
                .Tag = crows(i)
                .Cells("heal_detail_no").Value = crows(i).heal_detail_no
                .Cells("master_name").Value = crows(i).master_name
                .Cells("item_name").Value = crows(i).item_name
                .Cells("detail_name").Value = crows(i).detail_full_name
                .Cells("sale_method").Value = crows(i).sale_method
                .Cells("qty").Value = crows(i).qty
                .Cells("sale_count").Value = crows(i).sale_count
                .Cells("sale_price").Value = crows(i).sale_price
                .Cells("discount").Value = crows(i).discount
                .Cells("additional_items").Value = crows(i).additional_items
                .Cells("is_closed").Value = crows(i).is_closed
                .Update()
            End With
            If crows(i).ckey.HasValue Then
                drr.Appearance.BackColor = GetCombinedTherapyColor()
            Else
                drr.Appearance.BackColor = Color.Transparent
            End If
        Next

        ds_dr.GetChildRows("ord010_balance").SetCount(crows.Count)
        For i As Integer = 0 To crows.Count - 1
            Dim drr = dr.ChildBands("ord010_balance").Rows(i)
            With drr 'dr.ChildBands("ord010_balance").Rows(i)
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
        ds_dr.GetChildRows("ord020_items").SetCount(qryProdItems.Count)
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
        ds_dr.GetChildRows("ord010_payment").SetCount(qryPayments.Count)
        For i As Integer = 0 To qryPayments.Count - 1
            Dim drr = dr.ChildBands("ord010_payment").Rows(i)
            With drr 'dr.ChildBands("ord010_payment").Rows(i)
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

        'Dim pkey As Guid = dr.Cells("pkey").Value
        'Dim orderno As String = dr.Cells("order_num").Value

        'Dim crows = BeautyBase.OrderFactory.GetOrderItemsByOrderPkey(pkey)
        'dsOrd010.Rows(dr.Index).GetChildRows("ord010_items").SetCount(crows.Count)
        'For i As Integer = 0 To crows.Count - 1
        '    With dr.ChildBands("ord010_items").Rows(i)
        '        .Tag = crows(i)
        '        .Cells("heal_detail_no").Value = crows(i).heal_detail_no
        '        .Cells("master_name").Value = crows(i).master_name
        '        .Cells("item_name").Value = crows(i).item_name
        '        .Cells("detail_name").Value = crows(i).detail_name
        '        .Cells("sale_method").Value = crows(i).sale_method
        '        .Cells("qty").Value = crows(i).qty
        '        .Cells("sale_count").Value = crows(i).sale_count
        '        .Cells("sale_price").Value = crows(i).sale_price
        '        .Cells("discount").Value = crows(i).discount
        '        .Cells("additional_items").Value = crows(i).additional_items
        '        .Update()
        '    End With
        'Next

        'dsOrd010.Rows(dr.Index).GetChildRows("ord010_balance").SetCount(crows.Count)
        'For i As Integer = 0 To crows.Count - 1
        '    With dr.ChildBands("ord010_balance").Rows(i)
        '        .Tag = crows(i)
        '        .Cells("pkey").Value = crows(i).pkey
        '        .Cells("ord_pkey").Value = crows(i).ord_pkey
        '        .Cells("heal_detail_no").Value = crows(i).heal_detail_no
        '        .Cells("master_name").Value = crows(i).master_name
        '        .Cells("item_name").Value = crows(i).item_name
        '        .Cells("detail_name").Value = crows(i).detail_name
        '        .Cells("sale_count").Value = crows(i).sale_count

        '        .Cells("laser_count").Value = crows(i).laser_count
        '        .Cells("niddle_count").Value = crows(i).niddle_count
        '        .Cells("nursing_count").Value = crows(i).nursing_count

        '        .Cells("operate_count").Value = crows(i).operate_count
        '        .Cells("micro_count").Value = crows(i).micro_count

        '        .Update()
        '    End With
        'Next

        'Dim qryProdItems = BeautyBase.OrderFactory.GetProdOrderItems(orderno)
        'dsOrd010.Rows(dr.Index).GetChildRows("ord020_items").SetCount(qryProdItems.Count)
        'For i As Integer = 0 To qryProdItems.Count - 1
        '    Dim drC = dr.ChildBands("ord020_items").Rows(i)
        '    drC.Tag = qryProdItems(i)
        '    With qryProdItems(i)
        '        drC.Cells("pkey").Value = .pkey
        '        drC.Cells("orderP_num").Value = .orderP_num
        '        drC.Cells("prod_name").Value = .prod_name
        '        drC.Cells("prod_no").Value = .prod_no
        '        drC.Cells("prod_spec").Value = .prod_spec
        '        drC.Cells("prod_unit").Value = .prod_unit
        '        drC.Cells("qty").Value = .qty
        '        drC.Cells("unit_price").Value = .unit_price
        '        'drC.Cells("pkey_claimed").Value = item.pkey_claimed

        '        drC.Update()
        '    End With
        'Next

        'Dim qryPayments = BeautyBase.OrderFactory.GetOrderPaymentsByOrderNum(orderno)
        'dsOrd010.Rows(dr.Index).GetChildRows("ord010_payment").SetCount(qryPayments.Count)
        'For i As Integer = 0 To qryPayments.Count - 1
        '    With dr.ChildBands("ord010_payment").Rows(i)
        '        .Tag = qryPayments(i)
        '        .Cells("pkey").Value = qryPayments(i).pkey
        '        .Cells("payment_descr").Value = qryPayments(i).payment_descr
        '        .Cells("payment_type").Value = qryPayments(i).payment_type
        '        .Cells("order_num").Value = qryPayments(i).order_num
        '        .Cells("create_name").Value = qryPayments(i).create_name
        '        .Cells("create_date").Value = qryPayments(i).create_date
        '        .Cells("create_id").Value = qryPayments(i).create_id
        '        .Cells("amount").Value = qryPayments(i).amount
        '        .Update()
        '    End With
        'Next
    End Sub
    Private Sub grdResult_BeforeRowExpanded(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CancelableRowEventArgs) Handles grdResult.BeforeRowExpanded
        LoadChildBands(e.Row)
    End Sub

    Private Sub grdResult_AfterRowActivate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles grdResult.AfterRowActivate
        If grdResult.ActiveRow.Band.ParentBand Is Nothing Then
            UltraToolbarsManager1.Tools("mnuConsult").SharedProps.Enabled = True
            UltraToolbarsManager1.Tools("mnuModifyOrder").SharedProps.Enabled = True
            UltraToolbarsManager1.Tools("mnuPrint").SharedProps.Enabled = True
            UltraToolbarsManager1.Tools("mnuCustInfo").SharedProps.Enabled = True
            If grdResult.ActiveRow.GetCellValue("is_closed") IsNot DBNull.Value AndAlso grdResult.ActiveRow.GetCellValue("is_closed") Then
                UltraToolbarsManager1.Tools("mnuModifyOrder").SharedProps.Caption = "檢視訂單"
            Else
                UltraToolbarsManager1.Tools("mnuModifyOrder").SharedProps.Caption = "修改訂單"
            End If
        Else
            UltraToolbarsManager1.Tools("mnuConsult").SharedProps.Enabled = False
            UltraToolbarsManager1.Tools("mnuModifyOrder").SharedProps.Enabled = False
            UltraToolbarsManager1.Tools("mnuPrint").SharedProps.Enabled = False
            UltraToolbarsManager1.Tools("mnuCustInfo").SharedProps.Enabled = False
        End If
    End Sub

    Private Sub grdResult_DoubleClickRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles grdResult.DoubleClickRow
        If e.Row.Band.ParentBand Is Nothing Then
            e.Row.Expanded = Not e.Row.Expanded
        End If
    End Sub

    Private Sub grdResult_ClickCellButton(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdResult.ClickCellButton
        Select Case e.Cell.Band.Key
            Case "ord010"
                Select Case e.Cell.Column.Key
                    Case "btnReview"
                        Dim frm As New FrmClosingSummary
                        Dim ordHeader = e.Cell.Row.Tag
                        Dim ordItems As New List(Of ord010_item)
                        Dim prodItems As New List(Of ord020_item)
                        For Each item In e.Cell.Row.ChildBands("ord010_items").Rows
                            ordItems.Add(item.Tag)
                        Next

                        For Each item In e.Cell.Row.ChildBands("ord020_items").Rows
                            prodItems.Add(item.Tag)
                        Next

                        frm.ordHeader = ordHeader

                        If frm.ShowDialog() = Windows.Forms.DialogResult.OK Then
                            If frm.ordHeader.is_closed.HasValue Then
                                e.Cell.Row.Cells("is_closed").Value = frm.ordHeader.is_closed
                            End If
                            If frm.ordHeader.is_force_closed.HasValue Then
                                e.Cell.Row.Cells("is_force_closed").Value = frm.ordHeader.is_force_closed
                            End If
                        End If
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
            Case "ord010_items"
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
        End Select
    End Sub

    Private Sub grdResult_InitializeRow(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.InitializeRowEventArgs) Handles grdResult.InitializeRow
        If e.Row.Band.Key = "ord010" Then
            If e.Row.GetCellValue("is_force_closed") IsNot DBNull.Value AndAlso e.Row.GetCellValue("is_force_closed") Then
                e.Row.Cells("btnStatus").Appearance.BackColor = Color.FromArgb(255, 255, 225, 225)
            Else
                If e.Row.GetCellValue("is_closed") IsNot DBNull.Value AndAlso e.Row.GetCellValue("is_closed") Then
                    e.Row.Cells("btnStatus").Appearance.BackColor = Color.FromArgb(255, 225, 225, 225)
                    'Else
                    '    e.Row.Cells("btnStatus").ButtonAppearance.BackColor = Color.Black
                End If
            End If
        End If
    End Sub

    Private Sub bwInitLoad_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwInitLoad.DoWork
        LoadOrderStatus()
        LoadBalanceStatus()
        LoadCustList()
    End Sub

    Private Sub bwInitLoad_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwInitLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        cbxOrderStatus.DataSource = OrderStatusList
                        cbxOrderStatus.DisplayMember = "descr"
                        cbxOrderStatus.ValueMember = "code"
                        cbxOrderStatus.Value = "U"

                        cbxBalanceStatus.DataSource = BalanceStatusList
                        cbxBalanceStatus.DisplayMember = "descr"
                        cbxBalanceStatus.ValueMember = "code"
                        cbxBalanceStatus.Value = "A"
                    End Sub)
    End Sub

    Private Sub bwLoad_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoad.DoWork
        e.Result = BeautyBase.OrderFactory.SearchOrders(OrderNum, CustName, OrderStatus, BalanceStatus, dateFrom, dateEnd)
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim lst As List(Of ord010) = e.Result
                        dsOrd010.Rows.Clear()
                        dsOrd010.Rows.SetCount(lst.Count)
                        For i As Integer = 0 To lst.Count - 1
                            Dim item As ord010 = lst(i)
                            Dim dr = grdResult.Rows(i) ' UltraDataSource1.Rows(i)
                            dr.Tag = item
                            With item
                                dr.Cells("pkey").Value = .pkey
                                dr.Cells("order_num").Value = .order_num
                                dr.Cells("cust_id").Value = .cust_id
                                dr.Cells("cust_name").Value = .cust_name
                                dr.Cells("phone_afterservice").Value = .phone_afterservice
                                dr.Cells("photoshot_compare").Value = .photoshot_compare
                                dr.Cells("payable_amount").Value = .payable_amount
                                dr.Cells("is_paidoff").Value = .is_paidoff
                                dr.Cells("is_closed").Value = IIf(.is_closed.HasValue, .is_closed, False)
                                dr.Cells("create_name").Value = .create_name
                                dr.Cells("create_date").Value = Convert.ToDateTime(item.create_date.ToShortDateString)
                                dr.Cells("balance").Value = .balance

                                dr.Cells("is_force_closed").Value = IIf(.is_force_closed.HasValue, .is_force_closed, False)

                                dr.Update()
                            End With
                        Next
                        grdResult.DisplayLayout.Bands(0).Columns("create_date").SortIndicator = SortIndicator.Descending
                        grdResult.DisplayLayout.Bands(0).Columns("order_num").SortIndicator = SortIndicator.Ascending
                        If lst.Count > 0 Then
                            grdResult.Rows(0).Activated = True
                        End If
                        pb.Hide()
                    End Sub
                    )
    End Sub

    Private Sub FrmOrderClosing_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        Select Case e.KeyCode
            Case Keys.T
                Factory.SetUcYearMonthPermission(ordMonth)
        End Select
    End Sub
End Class