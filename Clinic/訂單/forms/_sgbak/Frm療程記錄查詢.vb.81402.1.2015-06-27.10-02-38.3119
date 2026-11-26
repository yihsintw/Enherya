Imports Infragistics.Win.UltraWinToolbars
Imports Infragistics.Win
Imports BeautyDAL
Imports BeautyBase
Imports Infragistics.Win.UltraWinGrid
Imports Infragistics.Win.UltraWinDataSource

Public Class Frm療程記錄查詢
    Const app_code As String = "CureHist"

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuLaserTreatRecords"
                'If grdResult.ActiveRow IsNot Nothing Then
                '    Dim cust_id As String = grdResult.ActiveRow.GetCellValue("cust_id")
                '    If Not String.IsNullOrEmpty(cust_id) Then
                '        Dim frm As New frmTherapyLaser(, cust_id)
                '        frm.ShowDialog(Me)
                '    End If
                'End If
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
            Case "mnuOrder"
                If grdResult.ActiveRow.Band.ParentBand Is Nothing Then
                    Dim ord As sp_GetTreatHistoryResult = grdResult.ActiveRow.Tag
                    Dim ord_no As String = ord.order_num
                    If Not ord.is_approved.HasValue Then
                        ord.is_approved = False
                    End If
                    If ord.is_closed.HasValue Then
                        ord.is_closed = False
                    End If
                    If ord.is_approved OrElse ord.is_closed Then
                        Dim frm As New frmOrderViewer
                        frm.currentTreatMode = frmOrderSheet.enuTreatMode.Confirm
                        frm.ShowOrderInfo(ord_no)
                        frm.ShowDialog(Me)
                    Else
                        If Not Emp.Permission("CustTran", Emp.enuPermissionType.enable_modify, True) Then
                            Exit Sub
                        End If

                        Dim frm As New frmOrderSheet()
                        AddHandler frm.OnUpdateCompleted, AddressOf OnOrderUpdateCompleted

                        frm.currentTreatMode = frmOrderSheet.enuTreatMode.Confirm
                        frm.ShowOrderInfo(ord_no)
                        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                            SearchOrders()
                        End If
                    End If
                End If
            Case "mnuCustInfo"
                If Not Emp.Permission("Cust", Emp.enuPermissionType.enable_modify, True) Then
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
        For x As Integer = 0 To UltraDataSource1.Rows.Count - 1
            Dim dr = UltraDataSource1.Rows(x)
            If dr.GetCellValue("pkey") = orderHeader.pkey Then
                With orderHeader
                    dr.SetCellValue("pkey", .pkey)
                    dr.SetCellValue("order_num", .order_num)
                    dr.SetCellValue("cust_id", .cust_id)
                    dr.SetCellValue("cust_name", .cust_name)
                    dr.SetCellValue("phone_afterservice", .phone_afterservice)
                    dr.SetCellValue("photoshot_compare", .photoshot_compare)
                    dr.SetCellValue("item_count", .item_count)

                    dr.SetCellValue("payable_amount", .payable_amount)
                    dr.SetCellValue("is_paidoff", .is_paidoff)
                    dr.SetCellValue("is_closed", .is_closed)
                    dr.SetCellValue("create_name", .create_name)
                    dr.SetCellValue("create_date", .create_date)
                    Dim intBalance As Integer = BeautyBase.OrderFactory.GetOrderBalance(.order_num)
                    dr.SetCellValue("balance", intBalance)

                    Dim pkey As Guid = .pkey
                    Dim crows = BeautyBase.OrderFactory.GetOrderItemsByOrderPkey(pkey)
                    dr.GetChildRows("ord010_items").SetCount(crows.Count)
                    For i As Integer = 0 To crows.Count - 1
                        dr.GetChildRows("ord010_items")(i).SetCellValue("pkey", crows(i).pkey)
                        dr.GetChildRows("ord010_items")(i).SetCellValue("heal_detail_no", crows(i).heal_detail_no)
                        dr.GetChildRows("ord010_items")(i).SetCellValue("master_name", crows(i).master_name)
                        dr.GetChildRows("ord010_items")(i).SetCellValue("item_name", crows(i).item_name)
                        dr.GetChildRows("ord010_items")(i).SetCellValue("detail_name", crows(i).detail_name)
                        dr.GetChildRows("ord010_items")(i).SetCellValue("sale_method", crows(i).sale_method)
                        dr.GetChildRows("ord010_items")(i).SetCellValue("qty", crows(i).qty)
                        dr.GetChildRows("ord010_items")(i).SetCellValue("sale_count", crows(i).sale_count)
                        dr.GetChildRows("ord010_items")(i).SetCellValue("sale_price", crows(i).sale_price)
                        dr.GetChildRows("ord010_items")(i).SetCellValue("discount", crows(i).discount)
                        dr.GetChildRows("ord010_items")(i).SetCellValue("additional_items", crows(i).additional_items)

                        dr.GetChildRows("ord010_items")(i).SetCellValue("laser_count", crows(i).laser_count)
                        dr.GetChildRows("ord010_items")(i).SetCellValue("niddle_count", crows(i).niddle_count)
                        dr.GetChildRows("ord010_items")(i).SetCellValue("nursing_count", crows(i).nursing_count)
                    Next
                End With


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

    Private Sub Frm療程記錄查詢_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        loadingbar.Hide()
        bwSearch = Nothing
        bwLoadingSubItems = Nothing
        bwLoadMenu = Nothing
    End Sub

    Private Sub FrmAppointmentSearch_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If Not bwLoadMenu.IsBusy Then
            bwLoadMenu.RunWorkerAsync()
        End If
        LoadInit()
    End Sub

    Sub LoadInit()
        'Dim svrDate As Date = Factory.ServerDateTime
        dtpOrderDateFrom.Value = Nothing '  svrDate.AddMonths(-1)
        dtpOrderDateEnd.Value = Nothing 'svrDate
        dtpTreatDateFrom.Value = Nothing
        dtpTreatDateEnd.Value = Nothing

        Dim temMaster As New List(Of heal_master)
        temMaster.Insert(0, New heal_master With {.heal_no = "", .item_name = "全部"})
        cboMaster.DataSource = temMaster
        cboMaster.DisplayMember = "item_name"
        cboMaster.ValueMember = "heal_no"
        cboMaster.SelectedIndex = 0

        Dim tempItem As New List(Of heal_item)
        tempItem.Insert(0, New heal_item With {.heal_item_no = "", .item_name = "全部"})
        cboItem.DataSource = tempItem
        cboItem.DisplayMember = "item_name"
        cboItem.ValueMember = "heal_item_no"
        cboItem.SelectedIndex = 0

        Dim tempDetail As New List(Of heal_detail)
        tempDetail.Insert(0, New heal_detail With {.heal_detail_no = "", .detail_name = "全部"})
        cboDetail.DataSource = tempDetail
        cboDetail.DisplayMember = "detail_name"
        cboDetail.ValueMember = "heal_detail_no"
        cboDetail.SelectedIndex = 0

        UltraToolbarsManager1.Toolbars(0).Tools.AddTool("懇談記錄表")



    End Sub

    Private _ordList As List(Of sp_GetTreatHistoryResult)
    Public Property ordList() As List(Of sp_GetTreatHistoryResult)
        Get
            Return _ordList
        End Get
        Set(ByVal value As List(Of sp_GetTreatHistoryResult))
            _ordList = value
        End Set
    End Property
    Dim loadingbar As frmLoadingData = My.Forms.frmLoadingData
    Public Sub SearchOrders(Optional ByVal cust_id As String = "")
        If Not bwSearch.IsBusy Then
            'LoadInit()

            cust_id = txtCustID.Tag
            Dim order_num As String = txtOrdNo.Value
            Dim order_date_from As Date? = dtpOrderDateFrom.Value
            Dim order_date_end As Date? = dtpOrderDateEnd.Value
            Dim strOperator As String = txtOperator.Tag
            Dim treat_date_from As Date? = dtpTreatDateFrom.Value
            Dim treat_date_end As Date? = dtpTreatDateEnd.Value
            Dim heal_no As String = cboMaster.Value
            Dim heal_item_no As String = cboItem.Value
            Dim heal_detail_no As String = cboDetail.Value
            If String.IsNullOrEmpty(cust_id) _
                AndAlso String.IsNullOrEmpty(order_num) _
                AndAlso Not order_date_from.HasValue _
                AndAlso Not order_date_end.HasValue _
                AndAlso String.IsNullOrEmpty(strOperator) _
                AndAlso Not treat_date_from.HasValue _
                AndAlso Not treat_date_end.HasValue _
                AndAlso String.IsNullOrEmpty(heal_no) _
                AndAlso String.IsNullOrEmpty(heal_item_no) _
                AndAlso String.IsNullOrEmpty(heal_detail_no) Then

                MessageBox.Show("至少要設定一個查詢條件", "系統提示", MessageBoxButtons.OK)
                Exit Sub
            End If
            loadingbar.ShowLoadingBar()
            bwSearch.RunWorkerAsync(New Object() {order_num, order_date_from, order_date_end, cust_id, strOperator, treat_date_from, treat_date_end, heal_no, heal_item_no, heal_detail_no})
        End If
    End Sub

    Sub SearchBackToMain()
        Try
            UltraDataSource1.Rows.Clear()
            UltraDataSource1.Rows.SetCount(ordList.Count)
            For i As Integer = 0 To ordList.Count - 1
                Dim item = ordList(i)
                Dim gr = grdResult.Rows(i)
                Dim dr As UltraDataRow = gr.ListObject
                With item
                    gr.Tag = item
                    dr.Tag = item

                    gr.Cells("pkey").Value = .pkey
                    gr.Cells("order_num").Value = .order_num
                    gr.Cells("cust_id").Value = .cust_id
                    gr.Cells("cust_name").Value = .cust_name
                    gr.Cells("create_name").Value = .create_name
                    If .order_date.HasValue Then
                        gr.Cells("create_date").Value = .order_date.Value.ToString("yyyy年MM月dd日")
                    End If
                    gr.Cells("log_types").Value = .log_type
                    gr.Update()

                End With
            Next
            grdResult.DisplayLayout.Bands(0).Columns("create_date").SortIndicator = SortIndicator.Ascending
        Catch ex As Exception
        Finally
            loadingbar.Hide()
        End Try



    End Sub

    Sub LoadSubItems(ByVal dr As UltraGridRow)
        Dim pkey As Guid = dr.Cells("pkey").Value
        Dim orderno As String = dr.Cells("order_num").Value

        orderItems = BeautyBase.OrderFactory.GetOrderItemsByOrderPkeyBrief(pkey)
        'prodItems = BeautyBase.OrderFactory.GetProdOrderItems(orderno)
    End Sub

    Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        SearchOrders()
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub grdResult_BeforeRowExpanded(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CancelableRowEventArgs) Handles grdResult.BeforeRowExpanded
        'LoadSubItems(e.Row)
        Select Case e.Row.Band.Key
            Case "ord010"
                If Not bwLoadingSubItems.IsBusy Then
                    loadingbar.ShowLoadingBar()
                    'pb.ShowProgressBar()
                    bwLoadingSubItems.RunWorkerAsync(e.Row)
                Else
                    e.Cancel = True
                End If
        End Select

    End Sub

    Private Sub grdResult_AfterRowActivate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles grdResult.AfterRowActivate

    End Sub

    Private Sub cbxCustID_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'If cbxCustID.Text.Length > 0 Then
        '    cbxCustName.SelectedIndex = -1
        'End If
    End Sub

    Private Sub cbxCustName_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'If cbxCustName.Text.Length > 0 Then
        '    cbxCustID.SelectedIndex = -1
        'End If
    End Sub

    Private Sub cbxCustID_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub cbxCustName_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub txtCustID_Leave(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtCustID.Leave
        'If Not String.IsNullOrEmpty(txtCustID.Text) Then
        '    Dim cust As customer = CustFactory.instance.GetCustomer(txtCustID.Text)
        '    If cust IsNot Nothing Then
        '        txtCustName.Text = cust.cust_name
        '    End If
        'End If
    End Sub

    Private Sub txtCustName_Leave(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'If Not String.IsNullOrEmpty(txtCustName.Text) Then
        '    Dim cust As List(Of customer) = CustFactory.instance.GetCustomerByCustName(txtCustName.Text)
        '    If cust.Count > 0 Then
        '        If cust.Count = 1 Then
        '            txtCustName.Text = cust(0).cust_name
        '        Else
        '            Dim frm As New Selectors.frmSelectCustomer
        '            frm.txtCustName.Text = txtCustName.Text
        '            frm.run_first = True
        '            If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
        '                txtCustName.Text = frm.returnCustomer.cust_name
        '                txtCustID.Text = frm.returnCustomer.cust_id
        '            End If
        '        End If
        '    End If
        'End If
    End Sub

    Private Sub grdResult_ClickCellButton(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdResult.ClickCellButton
        If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_modify, True) Then
            Exit Sub
        End If

        If e.Cell.Row.Band.ParentBand Is Nothing Then
            Select Case e.Cell.Column.Key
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
                        For Each item In e.Cell.Row.ChildBands("ord010_items").Rows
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
            Try
                Dim statuses() As String = {"TU", "TA"}
                Select Case e.Cell.Band.Key
                    Case "citems"
                        Dim therapy_status As String = e.Cell.Row.Cells("therapy_status").Value & ""
                        order_num = e.Cell.Row.ParentRow.ParentRow.Cells("order_num").Value
                        Select Case e.Cell.Column.Key
                            Case "laser_count"
                                'If Not CheckTherapryStatus(e.Cell.Row) Then
                                '    Exit Sub
                                'End If
                                Dim frm As New frmTherapyLaser
                                frm.pkey = pkey
                                frm.order_num = order_num
                                frm.heal_detail_no = heal_detail_no
                                frm.therapy_status = therapy_status
                                If frm.ShowDialog = Windows.Forms.DialogResult.OK Then

                                    If frm.laserHeader.is_closed Then
                                        e.Cell.Row.Cells("therapy_status").Value = "TC"
                                        e.Cell.Row.Cells("therapy_status_descr").Value = OrderFactory.GetTherapyStatusDescription("TC")
                                    Else
                                        If frm.laserItems.Count > 0 Then
                                            e.Cell.Row.Cells("therapy_status").Value = "TP"
                                            e.Cell.Row.Cells("therapy_status_descr").Value = OrderFactory.GetTherapyStatusDescription("TP")
                                        Else
                                            e.Cell.Row.Cells("therapy_status").Value = "AC"
                                            e.Cell.Row.Cells("therapy_status_descr").Value = OrderFactory.GetTherapyStatusDescription("AC")
                                        End If
                                    End If
                                End If
                                'Dim dic As Dictionary(Of String, Integer) = BeautyBase.Treatment.instance.GetTherapyCount(pkey)

                                e.Cell.Value = frm.grdResult.Rows.Where(Function(p) p.Cells("is_complete").Value IsNot DBNull.Value AndAlso p.Cells("is_complete").Value = True).ToList.Count
                                e.Cell.Row.Cells("is_closed").Value = frm.laserHeader.is_closed
                            Case "niddle_count"
                                'If Not CheckTherapryStatus(e.Cell.Row) Then
                                '    Exit Sub
                                'End If

                                Dim frm As New frmTherapyNiddle
                                frm.pkey = pkey
                                frm.order_num = order_num
                                frm.heal_detail_no = heal_detail_no
                                frm.therapy_status = therapy_status
                                If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
                                    If frm.niddleHeader.is_closed Then
                                        e.Cell.Row.Cells("therapy_status").Value = "TC"
                                        e.Cell.Row.Cells("therapy_status_descr").Value = OrderFactory.GetTherapyStatusDescription("TC")
                                    Else
                                        If frm.niddleItems.Count > 0 Then
                                            e.Cell.Row.Cells("therapy_status").Value = "TP"
                                            e.Cell.Row.Cells("therapy_status_descr").Value = OrderFactory.GetTherapyStatusDescription("TP")
                                        Else
                                            e.Cell.Row.Cells("therapy_status").Value = "AC"
                                            e.Cell.Row.Cells("therapy_status_descr").Value = OrderFactory.GetTherapyStatusDescription("AC")
                                        End If
                                    End If
                                End If
                                e.Cell.Value = frm.grdResult.Rows.Where(Function(p) p.Cells("is_complete").Value IsNot DBNull.Value AndAlso p.Cells("is_complete").Value = True).ToList.Count
                                e.Cell.Row.Cells("is_closed").Value = frm.niddleHeader.is_closed

                            Case "micro_count"
                                'If Not CheckTherapryStatus(e.Cell.Row) Then
                                '    Exit Sub
                                'End If
                                Dim dc As ord010_item = e.Cell.Row.Tag

                                Dim cust_id = e.Cell.Row.ParentRow.ParentRow.Cells("cust_id").Value
                                Dim frm As frmTherapyMicroNew
                                frm = New frmTherapyMicroNew
                                frm.pkey = pkey
                                frm.order_num = order_num
                                frm.heal_detail_no = heal_detail_no
                                frm.therapy_status = therapy_status
                                If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
                                    If frm.microHeader.is_closed Then
                                        e.Cell.Row.Cells("therapy_status").Value = "TC"
                                        e.Cell.Row.Cells("therapy_status_descr").Value = OrderFactory.GetTherapyStatusDescription("TC")
                                    Else
                                        If frm.microItems.Count > 0 Then
                                            e.Cell.Row.Cells("therapy_status").Value = "TP"
                                            e.Cell.Row.Cells("therapy_status_descr").Value = OrderFactory.GetTherapyStatusDescription("TP")
                                        Else
                                            e.Cell.Row.Cells("therapy_status").Value = "AC"
                                            e.Cell.Row.Cells("therapy_status_descr").Value = OrderFactory.GetTherapyStatusDescription("AC")
                                        End If
                                    End If
                                End If
                                If frm.microHeader.total_volume.HasValue Then
                                    e.Cell.Value = frm.UsedVol
                                Else
                                    e.Cell.Value = frm.grdResult.Rows.Where(Function(p) p.Cells("is_complete").Value IsNot DBNull.Value AndAlso p.Cells("is_complete").Value = True).ToList.Count
                                End If

                                e.Cell.Row.Cells("is_closed").Value = frm.microHeader.is_closed
                            Case "operate_count", "disfat_count"
                                If Not CheckTherapryStatus(e.Cell.Row) Then
                                    Exit Sub
                                End If

                                Dim cust_id = e.Cell.Row.ParentRow.Cells("cust_id").Value
                                Dim frm As frmTherapyDisfat
                                If Not String.IsNullOrEmpty(cust_id) Then
                                    frm = New frmTherapyDisfat(pkey, cust_id)
                                Else
                                    frm = New frmTherapyDisfat
                                End If
                                frm.pkey = pkey
                                frm.order_num = order_num
                                frm.heal_detail_no = heal_detail_no
                                frm.log_type = e.Cell.Tag
                                frm.therapy_status = therapy_status

                                If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
                                    Dim dic As Dictionary(Of String, Integer) = BeautyBase.Treatment.instance.GetTherapyCount(pkey)
                                    Dim cnt As Integer = 0
                                    Select Case e.Cell.Column.Key
                                        Case "operate_count"
                                            e.Cell.Value = dic("disfat")
                                            cnt = dic("disfat")
                                        Case "disfat_count"
                                            e.Cell.Value = dic("operate")
                                            cnt = dic("operate")
                                    End Select
                                    e.Cell.Row.Cells("is_closed").Value = IIf(cnt > 0, True, False)

                                    OrderFactory.GetTherapyStatus(e.Cell.Row.Tag)

                                    If cnt > 0 Then
                                        e.Cell.Row.Cells("therapy_status").Value = "TC"
                                        e.Cell.Row.Cells("therapy_status_descr").Value = OrderFactory.GetTherapyStatusDescription("TC")
                                    Else
                                        e.Cell.Row.Cells("therapy_status").Value = "TP"
                                        e.Cell.Row.Cells("therapy_status_descr").Value = OrderFactory.GetTherapyStatusDescription("TP")
                                    End If
                                End If
                            Case "btnPhoto"
                                Dim frm As New frmCustPhotoLibrary
                                Dim ordHeader = CType(e.Cell.Row.ParentRow.Tag, ord010)
                                Dim ordItem = CType(e.Cell.Row.Tag, ord010_item)
                                Dim cust_id As String = ordHeader.cust_id
                                Dim custInfo = CustFactory.instance.GetCustomer(cust_id)
                                frm.custObj = custInfo
                                frm.orderHeader = ordHeader
                                frm.detailItem = ordItem
                                If frm.ShowDialog() = DialogResult.OK Then
                                    e.Cell.Value = String.Format("[{0}]", frm.GetPhotoTrackCount)
                                End If
                                frm.Dispose()
                        End Select
                    Case "ord010_items"
                        Dim therapy_status As String = e.Cell.Row.Cells("therapy_status").Value & ""

                        order_num = e.Cell.Row.ParentRow.Cells("order_num").Value
                        Select Case e.Cell.Column.Key
                            Case "laser_count"
                                'If Not CheckTherapryStatus(e.Cell.Row) Then
                                '    Exit Sub
                                'End If
                                Dim frm As New frmTherapyLaser
                                frm.pkey = pkey
                                frm.order_num = order_num
                                frm.heal_detail_no = heal_detail_no
                                frm.therapy_status = therapy_status
                                If frm.ShowDialog = Windows.Forms.DialogResult.OK Then

                                    If frm.laserHeader.is_closed Then
                                        e.Cell.Row.Cells("therapy_status").Value = "TC"
                                        e.Cell.Row.Cells("therapy_status_descr").Value = OrderFactory.GetTherapyStatusDescription("TC")
                                    Else
                                        If frm.laserItems.Count > 0 Then
                                            e.Cell.Row.Cells("therapy_status").Value = "TP"
                                            e.Cell.Row.Cells("therapy_status_descr").Value = OrderFactory.GetTherapyStatusDescription("TP")
                                        Else
                                            e.Cell.Row.Cells("therapy_status").Value = "AC"
                                            e.Cell.Row.Cells("therapy_status_descr").Value = OrderFactory.GetTherapyStatusDescription("AC")
                                        End If
                                    End If
                                End If
                                'Dim dic As Dictionary(Of String, Integer) = BeautyBase.Treatment.instance.GetTherapyCount(pkey)

                                e.Cell.Value = frm.grdResult.Rows.Where(Function(p) p.Cells("is_complete").Value IsNot DBNull.Value AndAlso p.Cells("is_complete").Value = True).ToList.Count
                                e.Cell.Row.Cells("is_closed").Value = frm.laserHeader.is_closed
                            Case "niddle_count"
                                'If Not CheckTherapryStatus(e.Cell.Row) Then
                                '    Exit Sub
                                'End If

                                Dim frm As New frmTherapyNiddle
                                frm.pkey = pkey
                                frm.order_num = order_num
                                frm.heal_detail_no = heal_detail_no
                                frm.therapy_status = therapy_status
                                If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
                                    If frm.niddleHeader.is_closed Then
                                        e.Cell.Row.Cells("therapy_status").Value = "TC"
                                        e.Cell.Row.Cells("therapy_status_descr").Value = OrderFactory.GetTherapyStatusDescription("TC")
                                    Else
                                        If frm.niddleItems.Count > 0 Then
                                            e.Cell.Row.Cells("therapy_status").Value = "TP"
                                            e.Cell.Row.Cells("therapy_status_descr").Value = OrderFactory.GetTherapyStatusDescription("TP")
                                        Else
                                            e.Cell.Row.Cells("therapy_status").Value = "AC"
                                            e.Cell.Row.Cells("therapy_status_descr").Value = OrderFactory.GetTherapyStatusDescription("AC")
                                        End If
                                    End If
                                End If
                                e.Cell.Value = frm.grdResult.Rows.Where(Function(p) p.Cells("is_complete").Value IsNot DBNull.Value AndAlso p.Cells("is_complete").Value = True).ToList.Count
                                e.Cell.Row.Cells("is_closed").Value = frm.niddleHeader.is_closed

                            Case "micro_count"
                                'If Not CheckTherapryStatus(e.Cell.Row) Then
                                '    Exit Sub
                                'End If
                                Dim dc As ord010_item = e.Cell.Row.Tag
                                If dc.ckey.HasValue Then
                                    e.Cell.Row.Expanded = Not e.Cell.Row.Expanded
                                    Exit Sub
                                End If
                                Dim cust_id = e.Cell.Row.ParentRow.Cells("cust_id").Value
                                Dim frm As frmTherapyMicroNew
                                frm = New frmTherapyMicroNew
                                frm.pkey = pkey
                                frm.order_num = order_num
                                frm.heal_detail_no = heal_detail_no
                                frm.therapy_status = therapy_status
                                If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
                                    If frm.microHeader.is_closed Then
                                        e.Cell.Row.Cells("therapy_status").Value = "TC"
                                        e.Cell.Row.Cells("therapy_status_descr").Value = OrderFactory.GetTherapyStatusDescription("TC")
                                    Else
                                        If frm.microItems.Count > 0 Then
                                            e.Cell.Row.Cells("therapy_status").Value = "TP"
                                            e.Cell.Row.Cells("therapy_status_descr").Value = OrderFactory.GetTherapyStatusDescription("TP")
                                        Else
                                            e.Cell.Row.Cells("therapy_status").Value = "AC"
                                            e.Cell.Row.Cells("therapy_status_descr").Value = OrderFactory.GetTherapyStatusDescription("AC")
                                        End If
                                    End If
                                End If
                                If frm.microHeader.total_volume.HasValue Then
                                    e.Cell.Value = frm.UsedVol
                                Else
                                    e.Cell.Value = frm.grdResult.Rows.Where(Function(p) p.Cells("is_complete").Value IsNot DBNull.Value AndAlso p.Cells("is_complete").Value = True).ToList.Count
                                End If

                                e.Cell.Row.Cells("is_closed").Value = frm.microHeader.is_closed
                            Case "operate_count", "disfat_count"
                                If Not CheckTherapryStatus(e.Cell.Row) Then
                                    Exit Sub
                                End If

                                Dim cust_id = e.Cell.Row.ParentRow.Cells("cust_id").Value
                                Dim frm As frmTherapyDisfat
                                If Not String.IsNullOrEmpty(cust_id) Then
                                    frm = New frmTherapyDisfat(pkey, cust_id)
                                Else
                                    frm = New frmTherapyDisfat
                                End If
                                frm.pkey = pkey
                                frm.order_num = order_num
                                frm.heal_detail_no = heal_detail_no
                                frm.log_type = e.Cell.Tag
                                frm.therapy_status = therapy_status

                                If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
                                    Dim dic As Dictionary(Of String, Integer) = BeautyBase.Treatment.instance.GetTherapyCount(pkey)
                                    Dim cnt As Integer = 0
                                    Select Case e.Cell.Column.Key
                                        Case "operate_count"
                                            e.Cell.Value = dic("disfat")
                                            cnt = dic("disfat")
                                        Case "disfat_count"
                                            e.Cell.Value = dic("operate")
                                            cnt = dic("operate")
                                    End Select
                                    e.Cell.Row.Cells("is_closed").Value = IIf(cnt > 0, True, False)

                                    OrderFactory.GetTherapyStatus(e.Cell.Row.Tag)

                                    If cnt > 0 Then
                                        e.Cell.Row.Cells("therapy_status").Value = "TC"
                                        e.Cell.Row.Cells("therapy_status_descr").Value = OrderFactory.GetTherapyStatusDescription("TC")
                                    Else
                                        e.Cell.Row.Cells("therapy_status").Value = "TP"
                                        e.Cell.Row.Cells("therapy_status_descr").Value = OrderFactory.GetTherapyStatusDescription("TP")
                                    End If
                                End If
                            Case "btnPhoto"
                                Dim frm As New frmCustPhotoLibrary
                                Dim ordHeader = CType(e.Cell.Row.ParentRow.Tag, ord010)
                                Dim ordItem = CType(e.Cell.Row.Tag, ord010_item)
                                Dim cust_id As String = ordHeader.cust_id
                                Dim custInfo = CustFactory.instance.GetCustomer(cust_id)
                                frm.custObj = custInfo
                                frm.orderHeader = ordHeader
                                frm.detailItem = ordItem
                                If frm.ShowDialog() = DialogResult.OK Then
                                    e.Cell.Value = String.Format("[{0}]", frm.GetPhotoTrackCount)
                                End If
                                frm.Dispose()
                        End Select

                End Select
                If e.Cell.Row.ParentRow IsNot Nothing Then
                    order_num = e.Cell.Row.ParentRow.Cells("order_num").Value
                End If
            Catch ex As Exception

            End Try
        End If

    End Sub

    Function CheckTherapryStatus(ByVal dr As UltraGridRow) As Boolean
        If dr.Cells("therapy_status").Value = "TU" Then
            Factory.ShowBalloonTip("療程未預約" & vbCrLf & "不可作修改")
            Return False
        ElseIf dr.Cells("therapy_status").Value = "TA" Then
            Factory.ShowBalloonTip("預約未確認" & vbCrLf & "不可作修改")
            Return False
        End If
        Return True
    End Function

    Public Sub ShowTherapyHistory(ByVal cust_id As String)
        SearchOrders(cust_id)
        Me.Show(My.Forms.main)
    End Sub

    Private Sub grdResult_DoubleClickRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles grdResult.DoubleClickRow
        Select Case e.Row.Band.Key
            Case "ord010", "ord010_items"
                e.Row.Expanded = Not e.Row.Expanded
        End Select
    End Sub

    Private Sub grdResult_InitializeRow(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.InitializeRowEventArgs) Handles grdResult.InitializeRow
        If e.Row.ParentRow Is Nothing Then
            If e.Row.GetCellValue("is_closed") IsNot DBNull.Value AndAlso e.Row.GetCellValue("is_closed") Then
                e.Row.Cells("btnStatus").ButtonAppearance.ForeColor = Color.FromArgb(255, 128, 128, 128)
            Else
                e.Row.Cells("btnStatus").ButtonAppearance.ForeColor = Color.Black
            End If
        ElseIf e.Row.ParentRow IsNot Nothing Then
            Select Case e.Row.Band.Key
                Case "ord010_items"
                    If e.Row.Cells("heal_detail_no").Value Is DBNull.Value Then
                        Exit Sub
                    End If
                    'Dim heal_detail_no As String = e.Row.Cells("heal_detail_no").Value
                    'Dim log_type As String = CType(e.Row.Tag, ord010_item).log_type
                    'Dim laser = e.Row.Cells("laser_count")
                    'Dim niddle = e.Row.Cells("niddle_count")
                    'Dim micro = e.Row.Cells("micro_count")
                    'Dim disfat = e.Row.Cells("disfat_count")
                    'Dim operate = e.Row.Cells("operate_count")

                    'laser.Hidden = True
                    'niddle.Hidden = True
                    'micro.Hidden = True
                    'operate.Hidden = True
                    'disfat.Hidden = True
                    'Select Case log_type
                    '    Case "L"
                    '        laser.Hidden = False
                    '    Case "N"
                    '        niddle.Hidden = False
                    '    Case "M"
                    '        micro.Hidden = False
                    '    Case "D", "O"
                    '        operate.Hidden = False
                    'End Select

            End Select

        End If
    End Sub

    Private Sub bwLoadingSubItems_DoWork(ByVal sender As Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadingSubItems.DoWork
        LoadSubItems(e.Argument)
        e.Result = e.Argument
    End Sub

    Delegate Sub deleReturnToMain(ByVal dr As UltraGridRow)
    Private Sub BackgroundWorker1_RunWorkerCompleted(ByVal sender As Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadingSubItems.RunWorkerCompleted
        Dim dr As UltraGridRow = e.Result
        BeginInvoke(Sub()
                        LoadingSubItemsBackToMain(dr)
                    End Sub)
    End Sub

    Sub LoadingSubItemsBackToMain(ByVal gr As UltraGridRow)
        Try
            Dim dr As UltraDataRow = Nothing
            dr = gr.ListObject
            dr.GetChildRows("ord010_items").Clear()
            Dim lst = orderItems.Where(Function(p) Not p.parent_ckey.HasValue).ToList
            dr.GetChildRows("ord010_items").SetCount(lst.Count)
            Dim heal_detail_no As String = ""
            For i As Integer = 0 To lst.Count - 1
                Dim grr = gr.ChildBands("ord010_items").Rows(i)
                Dim drr As UltraDataRow = grr.ListObject
                With grr
                    .Tag = lst(i)
                    drr.Tag = lst(i)

                    .Cells("pkey").Value = lst(i).pkey
                    .Cells("heal_detail_no").Value = lst(i).heal_detail_no
                    heal_detail_no = lst(i).heal_detail_no
                    .Cells("master_name").Value = lst(i).master_name
                    .Cells("item_name").Value = lst(i).item_name
                    .Cells("detail_name").Value = lst(i).full_name
                    .Cells("sale_method").Value = lst(i).sale_method
                    .Cells("qty").Value = lst(i).qty
                    .Cells("sale_count").Value = lst(i).therapy_count
                    .Cells("operator").Value = lst(i).operator_name
                    If lst(i).operate_date.HasValue Then
                        .Cells("treat_date").Value = lst(i).operate_date.Value.ToString("yyyy年MM月dd日")
                    End If

                    If lst(i).sale_price.HasValue Then
                        .Cells("sale_price").Value = lst(i).sale_price
                    End If
                    If lst(i).discount.HasValue Then
                        .Cells("discount").Value = lst(i).discount
                    End If
                    .Cells("additional_items").Value = lst(i).additional_items
                    .Cells("additional_items").Value = lst(i).additional_items

                    .Cells("btnPhoto").Value = lst(i).photo_track

                    If lst(i).app_datetime <> Nothing Then
                        .Cells("app_datetime").Value = Convert.ToDateTime(lst(i).app_datetime).ToString("yyyy/MM/dd HH:mm")
                    End If


                    .Cells("laser_count").Value = lst(i).laser_count
                    .Cells("niddle_count").Value = lst(i).niddle_count
                    .Cells("nursing_count").Value = lst(i).nursing_count
                    .Cells("micro_count").Value = lst(i).micro_count

                    Dim log_type As String = lst(i).log_type
                    Select Case log_type
                        Case "O"
                            .Cells("operate_count").Value = lst(i).operate_count
                            .Cells("operate_count").Tag = "O"
                        Case "D"
                            .Cells("operate_count").Value = lst(i).disfat_count
                            .Cells("operate_count").Tag = "D"
                    End Select
                    .Cells("log_type").Value = lst(i).log_type

                    .Cells("laser_count").Hidden = True
                    .Cells("niddle_count").Hidden = True
                    .Cells("micro_count").Hidden = True
                    .Cells("operate_count").Hidden = True
                    Select Case log_type
                        Case "L"
                            .Cells("laser_count").Hidden = False
                        Case "N"
                            .Cells("niddle_count").Hidden = False
                        Case "M"
                            .Cells("micro_count").Hidden = False
                            If lst(i).ckey.HasValue Then
                                .Cells("micro_count").Value = "更多"
                            End If
                        Case "O"
                            .Cells("operate_count").Hidden = False

                    End Select
                    .Cells("therapy_status").Value = lst(i).therapy_status
                    .Cells("therapy_status_descr").Value = lst(i).therapy_status_descr
                    .Cells("lblBalance").Value = lst(i).therapy_balance

                    .ExpansionIndicator = ShowExpansionIndicator.CheckOnDisplay
                    .Update()
                    If lst(i).ckey.HasValue Then
                        Dim ckey As Guid = lst(i).ckey
                        .Appearance.BackColor = GetCombinedTherapyColor()
                        Dim citemList = orderItems.Where(Function(p) p.parent_ckey.HasValue AndAlso p.parent_ckey = ckey).ToList

                        CType(.ListObject, UltraDataRow).GetChildRows("citems").Clear()
                        CType(.ListObject, UltraDataRow).GetChildRows("citems").SetCount(citemList.Count)
                        For j As Integer = 0 To citemList.Count - 1
                            'Dim grr = .ChildBands("citems").Rows(j)
                            Dim cgr = .ChildBands("citems").Rows(j)
                            cgr.Tag = citemList(j)
                            Dim cdr As UltraDataRow = cgr.ListObject
                            cdr.Tag = citemList(j)
                            cgr.Cells("pkey").Value = citemList(j).pkey
                            cgr.Cells("parent_ckey").Value = citemList(j).parent_ckey
                            cgr.Cells("ord_pkey").Value = citemList(j).ord_pkey
                            cgr.Cells("heal_detail_no").Value = citemList(j).heal_detail_no
                            cgr.Cells("detail_name").Value = citemList(j).detail_full_name
                            cgr.Cells("sale_count").Value = citemList(j).therapy_count
                            cgr.Cells("log_type").Value = Treatment.instance.GetLogTypeDescr(citemList(j).log_type)
                            Dim balance As Double
                            log_type = citemList(j).log_type

                            cgr.Cells("laser_count").Hidden = True
                            cgr.Cells("niddle_count").Hidden = True
                            cgr.Cells("micro_count").Hidden = True
                            cgr.Cells("operate_count").Hidden = True

                            Select Case log_type
                                Case "L"
                                    cgr.Cells("laser_count").Value = citemList(j).laser_count
                                    balance = citemList(j).sale_count - citemList(j).laser_count
                                Case "N"
                                    cgr.Cells("niddle_count").Value = citemList(j).niddle_count
                                    balance = citemList(j).sale_count - citemList(j).niddle_count
                                Case "M"
                                    Dim dc As ord010_item = citemList(j)
                                    cgr.Cells("micro_count").Value = dc.micro_count
                                    balance = dc.therapy_balance ' dc.therapy_volume - citemList(j).micro_count
                                    cgr.Cells("micro_count").Hidden = False
                                Case "D"
                                    cgr.Cells("operate_count").Value = citemList(j).disfat_count
                                    balance = citemList(j).sale_count - citemList(j).disfat_count
                                Case "O"
                                    cgr.Cells("operate_count").Value = citemList(j).operate_count
                                    balance = citemList(j).sale_count - citemList(j).operate_count
                            End Select
                            cgr.Cells("count_balance").Value = balance
                            cgr.Cells("therapy_status").Value = citemList(j).therapy_status_descr

                            cgr.Update()
                        Next
                    Else
                        .Appearance.BackColor = Color.Transparent
                    End If
                End With
            Next
        Catch ex As Exception
        Finally
            loadingbar.Hide()
            'pb.HideProgressBar()
        End Try

    End Sub

    Private Sub bwSearch_DoWork(ByVal sender As Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles bwSearch.DoWork
        Dim arr As Object() = e.Argument
        ordList = BeautyBase.OrderFactory.Get療程記錄查詢清單(arr(0), arr(1), arr(2), arr(3), arr(4), arr(5), arr(6), arr(7), arr(8), arr(9))
    End Sub

    Private Sub bwSearch_RunWorkerCompleted(ByVal sender As System.Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwSearch.RunWorkerCompleted
        BeginInvoke(Sub()
                        SearchBackToMain()
                    End Sub)
    End Sub

    Private Sub grdResult_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdResult.AfterSelectChange
        If grdResult.ActiveRow IsNot Nothing Then
            Select Case grdResult.ActiveRow.Band.Key
                Case "ord010"
                    Dim ord As sp_GetTreatHistoryResult = grdResult.ActiveRow.Tag
                    UltraToolbarsManager1.Tools("mnuOrder").SharedProps.Enabled = True
                    UltraToolbarsManager1.Tools("mnuOrder").Tag = ord
                    UltraToolbarsManager1.Tools("mnuCustInfo").SharedProps.Enabled = True
                    UltraToolbarsManager1.Tools("mnuCustInfo").Tag = ord
                Case Else
                    UltraToolbarsManager1.Tools("mnuOrder").SharedProps.Enabled = False
                    UltraToolbarsManager1.Tools("mnuCustInfo").SharedProps.Enabled = False
            End Select
        End If
    End Sub

    Private Sub grdResult_InitializeLayout(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.InitializeLayoutEventArgs) Handles grdResult.InitializeLayout

    End Sub

    Private Sub btnCustSelect_Click(sender As Object, e As EventArgs) Handles btnCustSelect.Click
        Dim frm As New Selectors.frmSelectCustomer
        Dim cust_id As String = ""
        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            If frm.returnCustomer IsNot Nothing Then
                cust_id = frm.returnCustomer.cust_id
                Dim cust_name = frm.returnCustomer.cust_name
                txtCustID.Text = cust_name
                txtCustID.Tag = cust_id
            Else
                txtCustID.Text = String.Empty
                txtCustID.Tag = Nothing
            End If
        Else
            txtCustID.Text = String.Empty
            txtCustID.Tag = Nothing
        End If
        frm.Dispose()
    End Sub

    Private Sub UltraButton1_Click(sender As Object, e As EventArgs) Handles UltraButton1.Click
        Dim frm As New Selectors.frmSelectEmp
        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            If frm.returnEMP IsNot Nothing Then
                Dim emp_id = frm.returnEMP.emp_id
                Dim emp_name = frm.returnEMP.emp_name
                txtOperator.Text = emp_name
                txtOperator.Tag = emp_id
            Else
                txtOperator.Text = String.Empty
                txtOperator.Tag = Nothing
            End If
        Else
            txtOperator.Text = String.Empty
            txtOperator.Tag = Nothing
        End If
        frm.Dispose()
    End Sub

    Private Sub cboMaster_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cboMaster.SelectionChangeCommitted
        Dim heal_no As String = cboMaster.Value
        If Not String.IsNullOrEmpty(heal_no) Then
            Dim tempItem As New List(Of heal_item)
            tempItem = ItemList.Where(Function(p) p.heal_no = heal_no).ToList
            tempItem.Insert(0, New heal_item With {.heal_item_no = "", .item_name = "全部"})
            cboItem.DataSource = tempItem
            cboItem.DisplayMember = "item_name"
            cboItem.ValueMember = "heal_item_no"
            cboItem.SelectedIndex = 0

            Dim tempDetail As New List(Of heal_detail)
            tempDetail.Insert(0, New heal_detail With {.heal_detail_no = "", .detail_name = "全部"})
            cboDetail.DataSource = tempDetail
            cboDetail.DisplayMember = "detail_name"
            cboDetail.ValueMember = "heal_detail_no"
            cboDetail.SelectedIndex = 0
        Else
            Dim tempItem As New List(Of heal_item)
            tempItem.Insert(0, New heal_item With {.heal_item_no = "", .item_name = "全部"})
            cboItem.DataSource = tempItem
            cboItem.DisplayMember = "item_name"
            cboItem.ValueMember = "heal_item_no"
            cboItem.SelectedIndex = 0

            Dim tempDetail As New List(Of heal_detail)
            tempDetail.Insert(0, New heal_detail With {.heal_detail_no = "", .detail_name = "全部"})
            cboDetail.DataSource = tempDetail
            cboDetail.DisplayMember = "detail_name"
            cboDetail.ValueMember = "heal_detail_no"
            cboDetail.SelectedIndex = 0
        End If
    End Sub

    Dim MasterList As List(Of heal_master)
    Dim ItemList As List(Of heal_item)
    Dim DetailList As List(Of heal_detail)
    Private Sub bwLoadMenu_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadMenu.DoWork
        MasterList = Treatment.instance.GetHealMasters
        'MasterList.Insert(0, New heal_master With {.heal_no = "", .item_name = "全部"})
        ItemList = Treatment.instance.GetHealItems
        'ItemList.Insert(0, New heal_item With {.heal_item_no = "", .item_name = "全部"})
        DetailList = Treatment.instance.GetHealDetails
        'DetailList.Insert(0, New heal_detail With {.heal_detail_no = "", .detail_name = "全部"})
    End Sub

    Private Sub cboItem_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cboItem.SelectionChangeCommitted
        Dim heal_item_no As String = cboItem.Value
        If Not String.IsNullOrEmpty(heal_item_no) Then
            Dim tempDetail As New List(Of heal_detail)
            tempDetail = DetailList.Where(Function(p) p.heal_item_no = heal_item_no).ToList
            tempDetail.Insert(0, New heal_detail With {.heal_detail_no = "", .detail_name = "全部"})
            cboDetail.DataSource = tempDetail
            cboDetail.DisplayMember = "detail_name"
            cboDetail.ValueMember = "heal_detail_no"
            cboDetail.SelectedIndex = 0
        Else
            Dim tempDetail As New List(Of heal_detail)
            tempDetail.Insert(0, New heal_detail With {.heal_detail_no = "", .detail_name = "全部"})
            cboDetail.DataSource = tempDetail
            cboDetail.DisplayMember = "detail_name"
            cboDetail.ValueMember = "heal_detail_no"
            cboDetail.SelectedIndex = 0
        End If
    End Sub

    Private Sub bwLoadMenu_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadMenu.RunWorkerCompleted
        BeginInvoke(Sub()
                        MasterList.Insert(0, New heal_master With {.heal_no = "", .item_name = "全部"})
                        cboMaster.DataSource = MasterList
                        cboMaster.DisplayMember = "item_name"
                        cboMaster.ValueMember = "heal_no"
                        cboMaster.SelectedIndex = 0
                    End Sub)
    End Sub
End Class