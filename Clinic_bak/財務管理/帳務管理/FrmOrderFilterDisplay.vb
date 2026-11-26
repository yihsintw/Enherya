Imports Infragistics.Win.UltraWinToolbars
Imports Infragistics.Win
Imports BeautyDAL
Imports Infragistics.Win.UltraWinGrid
Imports BeautyBase

Public Class FrmOrderFilterDisplay

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "OrderExceptionList"
                Dim frm As frmOrderExceptionList = Nothing
                If DisplayList IsNot Nothing AndAlso DisplayList.Count > 0 Then
                    frm = New frmOrderExceptionList(FilterName, DisplayList)
                Else
                    frm = New frmOrderExceptionList(FilterName, Nothing)
                End If
                If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                    btnSearch.PerformClick()
                End If

            Case "ChangeOrderFilterSetting"
                If FilterName IsNot Nothing Then
                    Dim frm As New frmOrderFilter
                    frm.LoadFilterSetting(FilterName)
                    frm.ShowDialog(Me)
                    If Not OrderFilterFactory.instance.ExistsFilterName(FilterName.FilterNameID) Then
                        FilterName = Nothing
                        txtFilterName.Text = String.Empty
                        txtFilterName.Tag = Nothing
                        UltraToolbarsManager1.Tools("ChangeOrderFilterSetting").SharedProps.Visible = False
                        UltraToolbarsManager1.Tools("ViewOrder").SharedProps.Visible = False
                    End If
                End If
            Case "ViewOrder"
                For Each ctrl In pnlContent.Controls
                    If ctrl.GetType() Is GetType(ucOrderFilterDisplay) Then
                        Dim grd As UltraGrid = CType(ctrl, ucOrderFilterDisplay).grdDisplay
                        If grd.ActiveRow IsNot Nothing Then
                            Dim dc As sp_OrderFilter_DisplayResult = grd.ActiveRow.Tag
                            Dim ord_no = dc.order_num
                            Dim frm As New frmOrderViewer
                            frm.currentTreatMode = frmOrderSheet.enuTreatMode.Confirm
                            frm.ShowOrderInfo(ord_no)
                            frm.ShowDialog(Me)
                            Exit For
                        End If
                    ElseIf ctrl.GetType() Is GetType(ucOrderFilterDisplay_Payment) Then
                        Dim grd As UltraGrid = CType(ctrl, ucOrderFilterDisplay_Payment).grdDisplay
                        If grd.ActiveRow IsNot Nothing Then
                            Dim dc As sp_OrderFilter_Display_PaymentResult = grd.ActiveRow.Tag
                            Dim ord_no = dc.order_num
                            Dim frm As New frmOrderViewer
                            frm.currentTreatMode = frmOrderSheet.enuTreatMode.Confirm
                            frm.ShowOrderInfo(ord_no)
                            frm.ShowDialog(Me)
                            Exit For

                        End If

                    End If
                Next

            Case "mnuExit"
                Me.Close()
            Case "mnuConsult"
                If Not Emp.Permission("CustCst", Emp.enuPermissionType.enable_access, True) Then
                    Exit Sub
                End If

                If grdDisplay.ActiveRow.Band.ParentBand Is Nothing Then
                    Dim cust_id As String = grdDisplay.ActiveRow.Cells("cust_id").Value
                    Dim frm As New FrmCustomerConsult
                    frm.cust_id = cust_id
                    frm.ShowDialog(Me)
                End If
            Case "mnuModifyOrder"
                If Not Emp.Permission("CustTran", Emp.enuPermissionType.enable_modify) Then
                    Factory.ModifyDeny()
                    Exit Sub
                End If

                If grdDisplay.ActiveRow.Band.ParentBand Is Nothing Then
                    Dim ord_no As String = grdDisplay.ActiveRow.Cells("order_num").Value
                    Dim frm As New frmOrderSheet()
                    AddHandler frm.OnUpdateCompleted, AddressOf OnOrderUpdateCompleted

                    frm.currentTreatMode = frmOrderSheet.enuTreatMode.Confirm
                    frm.ShowOrderInfo(ord_no)
                    If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                        SearchOrders()
                    End If
                End If
            Case "mnuPrint"
                If grdDisplay.ActiveRow.Band.ParentBand Is Nothing Then
                    Dim ord_no As String = grdDisplay.ActiveRow.Cells("order_num").Value
                    Dim frm As New ReportViewer(ord_no, ReportViewer.enuFormName.OrderAgreement)
                    frm.ShowDialog(My.Forms.main)
                End If
            Case "mnuCustInfo"
                If Not Emp.Permission("Cust", Emp.enuPermissionType.enable_access) Then
                    Factory.AccessDeny()
                    Exit Sub
                End If

                If grdDisplay.ActiveRow.Band.ParentBand Is Nothing Then
                    Dim cust_id As String = grdDisplay.ActiveRow.Cells("cust_id").Value

                    Dim frm As New frmCustProfile(cust_id)
                    frm.Show(My.Forms.MainMenu)
                    Me.Close()
                End If

        End Select
    End Sub

    Sub OnOrderUpdateCompleted(ByVal sender As Object, ByVal order_num As String)
        Dim ordObj = BeautyBase.OrderFactory.GetOrderByOrderNum(order_num)
        'Dim dr = grdResult.Rows.Where(Function(p) p.Cells("order_num").Value = order_num).FirstOrDefault
        For x As Integer = 0 To dsDisplay.Rows.Count - 1
            Dim dr = dsDisplay.Rows(x)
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
        If pnlContent.Controls.Count > 0 Then
            Dim uc As ucOrderFilterDisplay = pnlContent.Controls(0)
            uc.FormClosing()
        End If
        If pb IsNot Nothing Then
            pb.Hide()
            pb.Dispose()
        End If
    End Sub

    Private Sub FrmAppointmentSearch_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        LoadInit()
    End Sub

    Sub LoadInit()
        UltraToolbarsManager1.Tools("ChangeOrderFilterSetting").SharedProps.Visible = False
        UltraToolbarsManager1.Tools("OrderExceptionList").SharedProps.Visible = False
        UltraToolbarsManager1.Tools("ViewOrder").SharedProps.Visible = False

        Dim svrDate = Factory.ServerDateTime
        SearchYrMon.Year = svrDate.Year
        SearchYrMon.Month = svrDate.Month

        Factory.SetUcYearMonthPermission(SearchYrMon, True)
    End Sub

    Dim preview_year As Integer, preview_month As Integer
    Dim pb As New frmLoadingData
    Public Sub SearchOrders()
        preview_year = SearchYrMon.Year
        preview_month = SearchYrMon.Month

        'pnlContent.Controls.Clear()

        Dim uc As ucOrderFilterDisplay = Nothing
        If pnlContent.Controls.Count > 0 Then
            uc = pnlContent.Controls(0)
        Else
            uc = New ucOrderFilterDisplay
            uc.Dock = DockStyle.Fill
            AddHandler uc.grdDisplay.Paint, Sub(sender1 As Object, e1 As PaintEventArgs)
                                                If CType(sender1, UltraGrid).ActiveRow IsNot Nothing Then
                                                    UltraToolbarsManager1.Tools("ViewOrder").SharedProps.Visible = True
                                                Else
                                                    UltraToolbarsManager1.Tools("ViewOrder").SharedProps.Visible = False
                                                End If
                                            End Sub

            pnlContent.Controls.Add(uc)
        End If
        uc.btnExport = btnExport
        uc.FilterName = FilterName
        uc.preview_year = SearchYrMon.Year
        uc.preview_month = SearchYrMon.Month
        If rbnOrderDate.Checked Then
            uc.DateType = OrderFilterFactory.enuDateType.OrderDate
        ElseIf rbnPaymentDate.Checked Then
            uc.DateType = OrderFilterFactory.enuDateType.PaymentDate
        End If
        uc.SearchOrders()


        'If rbnOrderDate.Checked Then
        '    uc.SearchOrders()
        'Else
        '    Dim uc As New ucOrderFilterDisplay_Payment
        '    uc.preview_year = SearchYrMon.Year
        '    uc.preview_month = SearchYrMon.Month
        '    uc.FilterName = FilterName
        '    uc.Dock = DockStyle.Fill
        '    AddHandler uc.grdDisplay.Paint, Sub(sender1 As Object, e1 As PaintEventArgs)
        '                                        If CType(sender1, UltraGrid).ActiveRow IsNot Nothing Then
        '                                            UltraToolbarsManager1.Tools("ViewOrder").SharedProps.Visible = True
        '                                        Else
        '                                            UltraToolbarsManager1.Tools("ViewOrder").SharedProps.Visible = False
        '                                        End If
        '                                    End Sub

        '    pnlContent.Controls.Add(uc)
        '    uc.SearchOrders()
        'End If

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
        dsDisplay.Rows(dr.Index).GetChildRows("ord010_items").SetCount(crows.Count)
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

        dsDisplay.Rows(dr.Index).GetChildRows("ord010_balance").SetCount(crows.Count)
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
        dsDisplay.Rows(dr.Index).GetChildRows("ord020_items").SetCount(qryProdItems.Count)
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
        dsDisplay.Rows(dr.Index).GetChildRows("ord010_payment").SetCount(qryPayments.Count)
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

        If grdDisplay.ActiveRow.Band.ParentBand Is Nothing Then
            Dim ord_no As String = grdDisplay.ActiveRow.Cells("order_num").Value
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

    Private Sub grdNonTransferred_BeforeRowExpanded(sender As Object, e As CancelableRowEventArgs)
        Dim dc As sp_OrderFilter_DisplayResult = e.Row.Tag
        Dim comment = dc.comment
        Dim arr = comment.Split(",")
        For Each item In arr
            Select Case item
                Case "白單/收據"
                Case "特殊耗材"
                Case "訂單號碼"
                Case "訂單號碼"
                Case "收款方式"
                Case "療程項目"
                Case "客戶"
            End Select
        Next
        'Dim gr = e.Row
        'Select Case e.Row.Band.Key
        '    Case "ord010"
        '        If Not bwLoadItems.IsBusy Then
        '            pb.ShowLoadingBar()
        '            bwLoadItems.RunWorkerAsync(New Object() {gr, False})
        '        End If
        'End Select

    End Sub

    Private Sub grdReceivable_DoubleClickRow(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs)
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

    Private _DisplayList As List(Of sp_OrderFilter_DisplayResult)
    Public Property DisplayList() As List(Of sp_OrderFilter_DisplayResult)
        Get
            Return _DisplayList
        End Get
        Set(ByVal value As List(Of sp_OrderFilter_DisplayResult))
            _DisplayList = value
        End Set
    End Property

    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        'DisplayList = OrderFilterFactory.instance.GetOrderFilterDisplayList(FilterName.FilterNameID, datetype, preview_year, preview_month)
        'NonTransferredList = lst.Where(Function(p) p.is_transferred = False).ToList ' OrderFactory.GetFinActualSearch(intYear, intMonth, False)
        'TransferredList = lst.Where(Function(p) p.is_transferred = True).ToList ' OrderFactory.GetFinActualSearch(intYear, intMonth, True)
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim lst As List(Of sp_OrderFilter_DisplayResult) = DisplayList
                        dsDisplay.Rows.Clear()
                        dsDisplay.Rows.SetCount(lst.Count)
                        For i As Integer = 0 To lst.Count - 1
                            Dim gr = grdDisplay.Rows(i)
                            Dim dr As UltraDataRow = gr.ListObject
                            Dim dc As sp_OrderFilter_DisplayResult = lst(i)
                            gr.Tag = dc
                            dr.Tag = dc
                            With dr
                                .SetCellValue("order_date", dc.order_date.Value.ToString("yyyy年MM月dd日"))
                                .SetCellValue("order_num", dc.order_num)
                                .SetCellValue("cust_name", dc.cust_name)
                                .SetCellValue("sale_price", dc.sale_price)
                                .SetCellValue("payment", dc.payment)
                                .SetCellValue("comment", dc.comment)

                                .SetCellValue("cash", dc.cash)
                                .SetCellValue("checks", dc.checks)
                                .SetCellValue("credit", dc.credit)
                                .SetCellValue("remit", dc.remit)
                                .SetCellValue("refund", dc.refund)
                                .SetCellValue("handsheet", dc.handsheet)
                                .SetCellValue("third", dc.third)

                            End With
                            gr.Update()
                        Next

                        pb.Hide()
                    End Sub)
    End Sub

    Private Sub grdTransferred_BeforeRowExpanded(sender As Object, e As CancelableRowEventArgs)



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

                                                  grr.Update()
                                              Next

                                          End Sub))
        Catch ex As Exception

        End Try

    End Sub

    Private Sub grdTransferred_DoubleClickRow(sender As Object, e As DoubleClickRowEventArgs)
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

    Dim FilterName As OrderFilter_Name = Nothing
    Private Sub btnCustSelect_Click(sender As Object, e As EventArgs) Handles btnCustSelect.Click
        Dim frm As New frmFilterNameList
        frm.FormMode = frmFilterNameList.enuFormMode.Display
        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            FilterName = frm.SelectedName
            txtFilterName.Text = FilterName.FilterName
            txtFilterName.Tag = FilterName

            pnlDisplayPane.Visible = True

            UltraToolbarsManager1.Tools("ChangeOrderFilterSetting").SharedProps.Visible = True
            UltraToolbarsManager1.Tools("OrderExceptionList").SharedProps.Visible = True
            'btnDisplayFilter.Enabled = True
        End If
    End Sub

    Private Sub grdDisplay_Paint1(sender As Object, e As PaintEventArgs) Handles grdDisplay.Paint
        If grdDisplay.ActiveRow IsNot Nothing Then
            UltraToolbarsManager1.Tools("ViewOrder").SharedProps.Visible = True
        Else
            UltraToolbarsManager1.Tools("ViewOrder").SharedProps.Visible = False
        End If
    End Sub

    Private Sub rbnOrderDate_CheckedChanged(sender As Object, e As EventArgs) Handles rbnOrderDate.CheckedChanged
        Dim uc As ucOrderFilterDisplay
        If rbnOrderDate.Checked Then
            If pnlContent.Controls.Count > 0 Then
                uc = pnlContent.Controls(0)
            Else
                uc = New ucOrderFilterDisplay
                uc.FilterName = FilterName
                uc.Dock = DockStyle.Fill
                AddHandler uc.grdDisplay.Paint, Sub(sender1 As Object, e1 As PaintEventArgs)
                                                    If CType(sender1, UltraGrid).ActiveRow IsNot Nothing Then
                                                        UltraToolbarsManager1.Tools("ViewOrder").SharedProps.Visible = True
                                                    Else
                                                        UltraToolbarsManager1.Tools("ViewOrder").SharedProps.Visible = False
                                                    End If
                                                End Sub

                pnlContent.Controls.Add(uc)
            End If
            uc.DateType = OrderFilterFactory.enuDateType.OrderDate
            uc.preview_year = SearchYrMon.Year
            uc.preview_month = SearchYrMon.Month

        End If
    End Sub

    Private Sub rbnPaymentDate_CheckedChanged(sender As Object, e As EventArgs) Handles rbnPaymentDate.CheckedChanged
        If rbnPaymentDate.Checked Then
            Dim uc As ucOrderFilterDisplay = Nothing
            If pnlContent.Controls.Count > 0 Then
                uc = pnlContent.Controls(0)
            Else
                uc = New ucOrderFilterDisplay
                uc.FilterName = FilterName
                uc.Dock = DockStyle.Fill
                AddHandler uc.grdDisplay.Paint, Sub(sender1 As Object, e1 As PaintEventArgs)
                                                    If CType(sender1, UltraGrid).ActiveRow IsNot Nothing Then
                                                        UltraToolbarsManager1.Tools("ViewOrder").SharedProps.Visible = True
                                                    Else
                                                        UltraToolbarsManager1.Tools("ViewOrder").SharedProps.Visible = False
                                                    End If
                                                End Sub

                pnlContent.Controls.Add(uc)
            End If
            uc.DateType = OrderFilterFactory.enuDateType.PaymentDate
            uc.preview_year = SearchYrMon.Year
            uc.preview_month = SearchYrMon.Month

        End If
    End Sub

    Private Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
        Dim uc As ucOrderFilterDisplay = Nothing
        If pnlContent.Controls.Count > 0 Then
            uc = pnlContent.Controls(0)
            Dim pre_year = uc.preview_year
            Dim pre_month = uc.preview_month

            Dim DisplayList = uc.DisplayList
            Dim orderList = DisplayList.Select(Function(p) New With {.order_num = p.order_num, .ex_cash = p.ex_cash}).Distinct().ToList()

            'Dim dt As New DataTable
            'dt.Columns.Add("訂單編號", GetType(String))
            'dt.Columns.Add("年份", GetType(Integer))
            'dt.Columns.Add("月份", GetType(Integer))
            'For Each item In orderList
            '    Dim dr = dt.Rows.Add()
            '    dr("訂單編號") = item
            '    dr("年份") = pre_year
            '    dr("月份") = pre_month

            'Next
            If orderList.Count = 0 Then
                MessageBox.Show(LangTo("無訂單資訊可供匯出"), LangTo("系統警告"), MessageBoxButtons.OK)
                Exit Sub
            End If

            Dim fd As New SaveFileDialog()

            fd.FileName = "收據匯入清單.xlsx"
            If fd.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                Dim filePath As String = fd.FileName
                Dim i As Integer = 0
                Dim wb As New Infragistics.Documents.Excel.Workbook(Infragistics.Documents.Excel.WorkbookFormat.Excel2007)
                Dim ws = wb.Worksheets.Add("訂單(收據)")
                ws.Columns(0).Width = 2560
                ws.Rows(0).Cells(0).Value = "訂單編號"
                ws.Rows(0).Cells(1).Value = "年份"
                ws.Rows(0).Cells(1).CellFormat.Alignment = Infragistics.Documents.Excel.HorizontalCellAlignment.Right
                ws.Rows(0).Cells(2).Value = "月份"
                ws.Rows(0).Cells(2).CellFormat.Alignment = Infragistics.Documents.Excel.HorizontalCellAlignment.Right
                ws.Rows(0).Cells(3).Value = "剔除現金"
                ws.Rows(0).Cells(3).CellFormat.Alignment = Infragistics.Documents.Excel.HorizontalCellAlignment.Center
                For Each item In orderList
                    Dim order_num = item.order_num
                    Dim ex_cash = item.ex_cash
                    i += 1
                    ws.Rows(i).Cells(0).Value = order_num
                    ws.Rows(i).Cells(1).Value = pre_year
                    ws.Rows(i).Cells(2).Value = pre_month
                    If Not ex_cash.HasValue Then
                        ex_cash = False
                    End If
                    If ex_cash Then
                        ws.Rows(i).Cells(3).Value = 1
                    Else
                        ws.Rows(i).Cells(3).Value = 0
                    End If
                    ws.Rows(i).Cells(3).CellFormat.Alignment = Infragistics.Documents.Excel.HorizontalCellAlignment.Center
                Next

                Dim ex_cashList = orderList.Where(Function(p) p.ex_cash.HasValue AndAlso p.ex_cash.Value).ToList
                If ex_cashList.Count > 0 Then
                    ws = wb.Worksheets.Add("剔除現金")
                    ws.Columns(0).Width = 2560
                    ws.Rows(0).Cells(0).Value = "訂單編號"
                    ws.Rows(0).Cells(1).Value = "年份"
                    ws.Rows(0).Cells(1).CellFormat.Alignment = Infragistics.Documents.Excel.HorizontalCellAlignment.Right
                    ws.Rows(0).Cells(2).Value = "月份"
                    ws.Rows(0).Cells(2).CellFormat.Alignment = Infragistics.Documents.Excel.HorizontalCellAlignment.Right
                    ws.Rows(0).Cells(3).Value = "剔除現金"
                    ws.Rows(0).Cells(3).CellFormat.Alignment = Infragistics.Documents.Excel.HorizontalCellAlignment.Center
                    i = 0
                    For Each item In ex_cashList
                        Dim order_num = item.order_num
                        Dim ex_cash = item.ex_cash
                        i += 1
                        ws.Rows(i).Cells(0).Value = order_num
                        ws.Rows(i).Cells(1).Value = pre_year
                        ws.Rows(i).Cells(2).Value = pre_month
                        If Not ex_cash.HasValue Then
                            ex_cash = False
                        End If
                        If ex_cash Then
                            ws.Rows(i).Cells(3).Value = 1
                        Else
                            ws.Rows(i).Cells(3).Value = 0
                        End If
                        ws.Rows(i).Cells(3).CellFormat.Alignment = Infragistics.Documents.Excel.HorizontalCellAlignment.Center
                    Next
                End If

                wb.Save(filePath)
                Factory.ShowBalloonTip(LangTo("訂單檔匯出成功"))
            Else
                Factory.ShowBalloonTip(LangTo("取消匯出!!"))
            End If

        End If

    End Sub

End Class