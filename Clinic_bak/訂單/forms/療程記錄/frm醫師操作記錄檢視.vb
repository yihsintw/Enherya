Imports Infragistics.Win.UltraWinToolbars
Imports Infragistics.Win
Imports BeautyDAL
Imports BeautyBase
Imports Infragistics.Win.UltraWinGrid
Imports Infragistics.Win.UltraWinDataSource

Public Class frm醫師操作記錄檢視
    Const app_code As String = "CureHist"

    Public preload_emp_id As String = ""

    Dim IsDataDirty As Boolean = False
    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "列印"
                Dim emp_id As String = ""
                Dim empInst As empp010 = txtDoctorName.Tag
                If empInst IsNot Nothing Then
                    emp_id = empInst.emp_id
                Else
                    emp_id = Nothing
                End If

                If String.IsNullOrEmpty(emp_id) Then
                    MessageBox.Show(LangTo("必須指定醫師"), LangTo("系統提示"), MessageBoxButtons.OK)
                    btnCustSearch.PerformClick()
                    Exit Sub
                End If

                Dim Yr = ucYM.Year
                Dim Mon = ucYM.Month
                Dim dateFrom As New Date(Yr, Mon, 1)
                Dim dateEnd As Date = dateFrom.AddMonths(1).AddDays(-1)

                Dim dic As New Dictionary(Of String, Object)
                dic.Add("emp_id", emp_id)
                dic.Add("yr", Yr)
                dic.Add("mon", Mon)
                Dim frm As New ReportViewer(dic, ReportViewer.enuFormName.DoctorOperation)
                frm.ShowDialog(Me)
            Case "儲存資料變更"
                grdResult.PerformAction(UltraGridAction.ExitEditMode)
                If Not bwUpdate.IsBusy Then
                    pb.ShowLoadingBar("儲存變更中...")
                    bwUpdate.RunWorkerAsync()
                End If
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
                    Dim ord As ord010 = grdResult.ActiveRow.Tag
                    Dim ord_no As String = ord.order_num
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
        For x As Integer = 0 To dsRecords.Rows.Count - 1
            Dim dr = dsRecords.Rows(x)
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
                        dr.GetChildRows("ord010_items")(i).SetCellValue("unit", crows(i).unit)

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

    Private Sub Frm療程記錄_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        pb.Hide()
        grdResult.PerformAction(UltraGridAction.ExitEditMode)
        If IsDataDirty Then
            If MessageBox.Show(LangTo("變更的資料尚未儲存" & vbCrLf & "確定捨業變更的資料?"), LangTo("系統警告"), MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.No Then
                e.Cancel = True
                Exit Sub
            End If
        End If
        bwInitLoad = Nothing
        bwLoadingSubItems = Nothing
        bwSearch = Nothing
        bwUpdate = Nothing

    End Sub

    Private Sub FrmAppointmentSearch_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        LoadInit()
    End Sub
    Dim svrDate As DateTime = DateTime.Now
    Sub LoadInit()
        'Dim svrdate = Factory.ServerDateTime
        If Not bwInitLoad.IsBusy Then
            pb.ShowLoadingBar("資料載入中...")
            bwInitLoad.RunWorkerAsync()
        End If
    End Sub

    Sub LoadCustList()
        'If cbxCustName.DataSource Is Nothing Then
        '    cbxCustName.DataSource = BeautyBase.CustFactory.instance.GetCustomers
        '    cbxCustName.DisplayMember = "cust_name"
        '    cbxCustName.ValueMember = "cust_id"

        '    cbxCustID.DataSource = BeautyBase.CustFactory.instance.GetCustomers
        '    cbxCustID.DisplayMember = "cust_id"
        '    cbxCustID.ValueMember = "cust_id"
        'End If
    End Sub

    Private Sub btnCustSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCustSearch.Click
        Dim frm As New Selectors.EmployeeSelectWithPosition()
        Dim posList As New List(Of String)
        posList.Add("醫生")
        frm.positionList = posList
        'frm.existItems = doctorList.Select(Function(p) p.doctor_id).ToList
        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            If frm.returnRows IsNot Nothing Then
                Dim empIns = frm.returnRows(0)
                Dim emp_id = empIns.emp_id

                txtDoctorName.Text = empIns.emp_name
                txtDoctorName.Tag = empIns
            End If
        End If
    End Sub


    Private _ordList As List(Of sp_doctor_operationResult)
    Public Property DoctorOperationList() As List(Of sp_doctor_operationResult)
        Get
            Return _ordList
        End Get
        Set(ByVal value As List(Of sp_doctor_operationResult))
            _ordList = value
        End Set
    End Property
    Dim pb As frmLoadingData = My.Forms.frmLoadingData

    Sub SearchBackToMain()
        Try
            grdResult.DisplayLayout.Bands(0).Header.Caption _
                = String.Format("{0} {1}年{2}月", emp_name, yr, mon.ToString("00"))

            Dim HasUpdatePermission = Emp.Permission("DrOpView", Emp.enuPermissionType.enable_modify, False)
            Dim lst = DoctorOperationList
            dsRecords.Rows.Clear()
            dsRecords.Rows.SetCount(lst.Count)
            For i As Integer = 0 To lst.Count - 1
                Dim item = lst(i)
                Dim gr = grdResult.Rows(i)
                Dim dr As UltraDataRow = gr.ListObject
                With item
                    gr.Tag = item
                    dr.Tag = item

                    gr.Cells("order_num").Value = .order_num
                    If .execute_date.HasValue Then
                        gr.Cells("execute_date").Value = .execute_date.Value.ToString("yyyy年MM月dd日")
                    End If
                    gr.Cells("execute_time").Value = String.Format("{0}{1}-{2}{3}", .doctor_execute_time_from, .doctor_time_period_from, .doctor_execute_time_end, .doctor_time_period_end)
                    gr.Cells("cust_name").Value = .cust_name
                    gr.Cells("doctor_name").Value = .doctor_name
                    gr.Cells("detail_name").Value = .detail_name
                    gr.Cells("bonus_type").Value = .bonus_types

                    If .balance.HasValue Then
                        gr.Cells("balance").Value = .balance
                        gr.Cells("balance_unit").Value = .balance_unit
                    End If
                    If .total_hours.HasValue Then
                        gr.Cells("total_hours").Value = .total_hours
                    End If
                    gr.Cells("doctor_actual_unit").Value = .doctor_actual_unit
                    gr.Cells("use_qty").Value = .use_qty

                    If .doctor_actual_qty.HasValue Then
                        gr.Cells("doctor_actual_qty").Value = .doctor_actual_qty
                    End If
                    If .has_part.Value Then
                        If HasUpdatePermission Then
                            If Not .doctor_count_part.HasValue Then
                                .doctor_count_part = 0
                            End If
                            dr.SetCellValue("doctor_count_part", .doctor_count_part)
                            gr.Cells("doctor_count_part").Activation = Activation.AllowEdit
                            gr.Cells("doctor_count_part").Appearance.BackColor = Drawing.Color.FromArgb(255, 204, 255, 204)
                        Else
                            gr.Cells("doctor_count_part").Activation = Activation.NoEdit
                            gr.Cells("doctor_count_part").Appearance.BackColor = Drawing.Color.FromArgb(255, 225, 225, 225)
                        End If
                    Else
                        'gr.Cells("doctor_count_part").Value = .doctor_count_part
                        gr.Cells("doctor_count_part").Activation = Activation.NoEdit
                        gr.Cells("doctor_count_part").Appearance.BackColor = Drawing.Color.FromArgb(255, 225, 225, 225)
                    End If
                    gr.Update()
                End With
            Next
            grdResult.DisplayLayout.Bands(0).Columns("execute_date").SortIndicator = SortIndicator.Ascending
            IsDataDirty = False
            'Catch ex As Exception
        Finally
            'pb.HideProgressBar()
            pb.Hide()
        End Try



    End Sub



    Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        If IsDataDirty Then
            If MessageBox.Show(LangTo("目前資料已有變更" & vbCrLf & "如重新查詢, 先前變更的資料將遺失" & vbCrLf & vbCrLf & "確定重新查詢?"), LangTo("系統警告"), MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
                Exit Sub
            End If
        End If
        SearchOrders()
    End Sub

    Public Sub SearchOrders(Optional ByVal cust_id As String = "")
        If Not bwSearch.IsBusy Then
            'LoadInit()
            Dim empInst As empp010 = txtDoctorName.Tag
            If Not String.IsNullOrEmpty(preload_emp_id) Then
                emp_id = preload_emp_id
            Else
                If empInst IsNot Nothing Then
                    emp_id = empInst.emp_id
                    emp_name = empInst.emp_name
                Else
                    emp_id = Nothing
                    emp_name = Nothing
                End If

                If String.IsNullOrEmpty(emp_id) Then
                    MessageBox.Show(LangTo("必須指定醫師"), LangTo("系統提示"), MessageBoxButtons.OK)
                    btnCustSearch.PerformClick()
                    Exit Sub
                End If
            End If

            yr = ucYM.Year
            mon = ucYM.Month
            Dim dateFrom As New Date(yr, mon, 1)
            Dim dateEnd As Date = dateFrom.AddMonths(1).AddDays(-1)

            If Not bwSearch.IsBusy Then
                pb.ShowLoadingBar("查詢中...")
                bwSearch.RunWorkerAsync()
            End If
        End If
    End Sub
    Dim yr As Integer
    Dim mon As Integer
    Dim emp_id As String = ""
    Dim emp_name As String = ""
    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub grdResult_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdResult.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "doctor_count_part"
                Dim dc As sp_doctor_operationResult = e.Cell.Row.Tag
                Dim intVal As Integer
                If Integer.TryParse(e.Cell.Value, intVal) Then
                    dc.doctor_count_part = intVal
                Else
                    dc.doctor_count_part = Nothing
                End If
                dc.IsModified = True
                IsDataDirty = True
        End Select
    End Sub

    Private Sub grdResult_BeforeRowExpanded(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CancelableRowEventArgs) Handles grdResult.BeforeRowExpanded
        'LoadSubItems(e.Row)
        Select Case e.Row.Band.Key
            Case "ord010"

        End Select

    End Sub

    Private Sub grdResult_AfterRowActivate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles grdResult.AfterRowActivate
        If grdResult.ActiveRow.Band.ParentBand Is Nothing Then
            UltraToolbarsManager1.Tools("mnuOrder").SharedProps.Enabled = True
            UltraToolbarsManager1.Tools("mnuCustInfo").SharedProps.Enabled = True
        Else
            UltraToolbarsManager1.Tools("mnuOrder").SharedProps.Enabled = False
            UltraToolbarsManager1.Tools("mnuCustInfo").SharedProps.Enabled = False
        End If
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

    Private Sub txtCustID_Leave(ByVal sender As System.Object, ByVal e As System.EventArgs)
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
        Select Case e.Cell.Band.Key
            Case "ord010"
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
                            'For Each item In e.Cell.Row.ChildBands("ord010_items").Rows
                            '    If (item.GetCellValue("sale_count") - (item.GetCellValue("laser_count") + item.GetCellValue("niddle_count") + item.GetCellValue("nursing_count"))) > 0 Then
                            '        intBalance += (item.GetCellValue("sale_count") - (item.GetCellValue("laser_count") + item.GetCellValue("niddle_count") + item.GetCellValue("nursing_count")))
                            '    End If
                            'Next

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
                Dim statuses() As String = {"TU", "TA"}
                Dim therapy_status As String = e.Cell.Row.Cells("therapy_status").Value & ""
                order_num = e.Cell.Row.ParentRow.Cells("order_num").Value
                Select Case e.Cell.Column.Key
                    Case "EditCombo"
                        Dim dc As ord010_item = grdResult.ActiveRow.Tag
                        Dim record_id As Integer = dc.record_id
                        Dim frm As New frm修改療程組合
                        frm.record_id = record_id
                        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                            If grdResult.ActiveRow IsNot Nothing Then
                                grdResult.ActiveRow.ParentRow.Expanded = False
                                grdResult.ActiveRow.ParentRow.Expanded = True
                            End If
                        End If
                    Case "record_status"
                        Dim dc As ord010_item = grdResult.ActiveRow.Tag
                        Dim record_id As Integer? = dc.record_id
                        Dim item_id As Guid = dc.pkey

                        If dc.record_status = "Null" Then
                            MessageBox.Show(LangTo("收款尚未分配" & vbCrLf & "無法進行療程記錄"), LangTo("系統提示"), MessageBoxButtons.OK)
                            Exit Sub
                        End If
                        Dim frm As frm療程記錄表 = Nothing
                        If record_id.HasValue Then
                            frm = New frm療程記錄表(record_id.Value)
                        Else
                            frm = New frm療程記錄表(item_id)
                        End If
                        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                            grdResult.ActiveRow.ParentRow.Expanded = False
                            grdResult.ActiveRow.ParentRow.Expanded = True
                        End If
                    Case "record"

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

            Case "ord020_items"
        End Select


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
                'e.Row.Expanded = Not e.Row.Expanded
        End Select
    End Sub

    Private Sub grdResult_InitializeRow(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.InitializeRowEventArgs) Handles grdResult.InitializeRow
        'If e.Row.ParentRow Is Nothing Then
        '    If e.Row.GetCellValue("is_closed") IsNot DBNull.Value AndAlso e.Row.GetCellValue("is_closed") Then
        '        e.Row.Cells("btnStatus").ButtonAppearance.ForeColor = Color.FromArgb(255, 128, 128, 128)
        '    Else
        '        e.Row.Cells("btnStatus").ButtonAppearance.ForeColor = Color.Black
        '    End If
        'ElseIf e.Row.ParentRow IsNot Nothing Then
        '    Select Case e.Row.Band.Key
        '        Case "ord010_items"
        '            If e.Row.Cells("heal_detail_no").Value Is DBNull.Value Then
        '                Exit Sub
        '            End If
        '            'Dim heal_detail_no As String = e.Row.Cells("heal_detail_no").Value
        '            'Dim log_type As String = CType(e.Row.Tag, ord010_item).log_type
        '            'Dim laser = e.Row.Cells("laser_count")
        '            'Dim niddle = e.Row.Cells("niddle_count")
        '            'Dim micro = e.Row.Cells("micro_count")
        '            'Dim disfat = e.Row.Cells("disfat_count")
        '            'Dim operate = e.Row.Cells("operate_count")

        '            'laser.Hidden = True
        '            'niddle.Hidden = True
        '            'micro.Hidden = True
        '            'operate.Hidden = True
        '            'disfat.Hidden = True
        '            'Select Case log_type
        '            '    Case "L"
        '            '        laser.Hidden = False
        '            '    Case "N"
        '            '        niddle.Hidden = False
        '            '    Case "M"
        '            '        micro.Hidden = False
        '            '    Case "D", "O"
        '            '        operate.Hidden = False
        '            'End Select

        '    End Select

        'End If
    End Sub

    Private Sub bwLoadingSubItems_DoWork(ByVal sender As Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadingSubItems.DoWork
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
                    .Cells("unit").Value = lst(i).unit
                    .Cells("use_unit").Value = lst(i).use_unit
                    .Cells("used_qty").Value = String.Format("{0} {1}", lst(i).therapy_used_qty, lst(i).use_unit)

                    .Cells("record").Value = String.Format("{0} 筆", lst(i).record_count)
                    If lst(i).record_id.HasValue Then
                        .Cells("record_id").Value = lst(i).record_id
                        .Cells("EditCombo").Hidden = False
                        .Cells("EditCombo").Value = "變更組合"
                    Else
                        .Cells("EditCombo").Hidden = True
                        .Cells("EditCombo").Value = ""
                    End If
                    If lst(i).update_date.HasValue Then
                        .Cells("update_date").Value = lst(i).update_date.Value.ToString("yyyy年MM月dd日")
                        .Cells("update_date").ToolTipText = lst(i).update_date.Value.ToString("yyyy年MM月dd日HH:mm:ss")
                    End If


                    If lst(i).sale_price.HasValue Then
                        .Cells("sale_price").Value = lst(i).sale_price
                    End If
                    If lst(i).discount.HasValue Then
                        .Cells("discount").Value = lst(i).discount
                    End If

                    .Cells("btnPhoto").Value = lst(i).photo_track

                    .Cells("lblBalance").Value = String.Format("{0} {1}", lst(i).therapy_balance, lst(i).use_unit)

                    .Cells("therapy_status").Value = lst(i).therapy_status
                    .Cells("therapy_status_descr").Value = lst(i).therapy_status
                    .Cells("record_status").Value = lst(i).record_status

                    If Not lst(i).shared_payment.HasValue Then
                        lst(i).shared_payment = 0
                    End If
                    .Cells("shared_payment").Value = lst(i).shared_payment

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
                            cgr.Cells("unit").Value = citemList(j).unit
                            cgr.Cells("record").Value = String.Format("{0} 筆", 0)

                            'cgr.Cells("log_type").Value = Treatment.instance.GetLogTypeDescr(citemList(j).log_type)
                            Dim balance As Double
                            'log_type = citemList(j).log_type

                            cgr.Cells("laser_count").Hidden = True
                            cgr.Cells("niddle_count").Hidden = True
                            cgr.Cells("micro_count").Hidden = True
                            cgr.Cells("operate_count").Hidden = True


                            cgr.Cells("count_balance").Value = balance
                            cgr.Cells("therapy_status").Value = citemList(j).therapy_status_descr

                            cgr.Update()
                        Next
                    Else
                        .Appearance.BackColor = Color.Transparent
                    End If
                End With
            Next

            dr.GetChildRows("ord020_items").Clear()
            dr.GetChildRows("ord020_items").SetCount(prodItems.Count)
            For i As Integer = 0 To prodItems.Count - 1
                Dim drC = gr.ChildBands("ord020_items").Rows(i)
                drC.Tag = prodItems(i)
                With prodItems(i)
                    drC.Cells("pkey").Value = .pkey
                    drC.Cells("orderP_num").Value = .orderP_num
                    drC.Cells("prod_name").Value = .prod_name
                    drC.Cells("prod_no").Value = .prod_no
                    drC.Cells("prod_spec").Value = .prod_spec
                    drC.Cells("prod_unit").Value = .prod_unit
                    drC.Cells("qty").Value = .qty
                    drC.Cells("unit_price").Value = .unit_price

                    If Not .shared_payment.HasValue Then
                        .shared_payment = 0
                    End If
                    drC.Cells("shared_payment").Value = .shared_payment

                    drC.Update()
                End With
            Next

            dr.GetChildRows("payments").Clear()
            dr.GetChildRows("payments").SetCount(orderPayments.Count)
            For i As Integer = 0 To orderPayments.Count - 1
                Dim grC = gr.ChildBands("payments").Rows(i)
                Dim drC As UltraDataRow = grC.ListObject
                grC.Tag = orderPayments(i)
                drC.Tag = orderPayments(i)
                With orderPayments(i)
                    grC.Cells("payment_type").Value = .payment_descr
                    grC.Cells("payment_date").Value = .create_date.Value.ToString("yyyy年MM月dd日")
                    grC.Cells("create_user").Value = .create_name
                    grC.Cells("amount").Value = .amount
                    grC.Update()
                End With
            Next
        Catch ex As Exception
        Finally
            pb.Hide()
            'pb.HideProgressBar()
        End Try

    End Sub

    Private Sub bwSearch_DoWork(ByVal sender As Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles bwSearch.DoWork
        DoctorOperationList = BeautyBase.Treatment.instance.GetDoctorOperations(emp_id, yr, mon)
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
                    Dim ord As sp_doctor_operationResult = grdResult.ActiveRow.Tag
                    UltraToolbarsManager1.Tools("mnuOrder").SharedProps.Caption = "檢視訂單"
            End Select
        End If
    End Sub

    Private Sub btnAddCombo_Click(sender As Object, e As EventArgs)
        If grdResult.ActiveRow IsNot Nothing Then
            Dim order_num As String = ""
            If grdResult.ActiveRow.Band.Key = "ord010" Then
                Dim dc As ord010 = grdResult.ActiveRow.Tag
                order_num = dc.order_num
            ElseIf grdResult.ActiveRow.Band.Key = "ord010_items" Then
                Dim dc As ord010_item = grdResult.ActiveRow.Tag
                order_num = dc.orderH_num
            End If

            If Not bwInitLoad.IsBusy Then
                pb.ShowLoadingBar()
                bwInitLoad.RunWorkerAsync(order_num)
            End If
        End If
    End Sub
    Dim HasUpdatePermission As Boolean = False
    Dim HasPrintPermission As Boolean = False
    Private Sub bwAddCombo_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwInitLoad.DoWork
        svrDate = Factory.ServerDateTime
        HasUpdatePermission = Emp.Permission("DrOpView", Emp.enuPermissionType.enable_modify, False)
        HasPrintPermission = Emp.Permission("DrOpView", Emp.enuPermissionType.enable_print, False)
    End Sub

    Private Sub bwAddCombo_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwInitLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        ucYM.Year = svrDate.Year
                        ucYM.Month = svrDate.Month
                        'LoadCustList()
                        If Not HasUpdatePermission Then
                            UltraToolbarsManager1.Tools("儲存資料變更").SharedProps.Visible = False
                        End If
                        If Not HasPrintPermission Then
                            UltraToolbarsManager1.Tools("列印").SharedProps.Visible = False
                        End If
                        If CurrentUser.instance.LoginInfo.HasPosition("醫生") Then
                            txtDoctorName.Text = CurrentUser.instance.LoginInfo.emp_name
                            txtDoctorName.Tag = CurrentUser.instance.LoginInfo.ListObject
                            btnCustSearch.Visible = False
                            btnClearCust.Visible = False
                            btnSearch.PerformClick()
                        End If
                    End Sub)
    End Sub

    Private Sub btnClearCust_Click(sender As Object, e As EventArgs) Handles btnClearCust.Click
        txtDoctorName.Text = String.Empty
        txtDoctorName.Tag = Nothing
    End Sub



    Private Sub Frm療程記錄_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If e.Control Then
            Select Case e.KeyCode
                Case Keys.T
                    Factory.SetUcYearMonthPermission(ucYM)
            End Select
        End If

        Select Case e.KeyCode
            Case Keys.Escape
                Me.Close()
        End Select
    End Sub

    Private Sub grdResult_KeyDown(sender As Object, e As KeyEventArgs) Handles grdResult.KeyDown
        Select Case e.KeyCode
            Case Keys.Enter
                If grdResult.ActiveCell IsNot Nothing Then
                    Dim key = grdResult.ActiveCell.Column.Key
                    Select Case key
                        Case "doctor_count_part"
                            grdResult.PerformAction(UltraGridAction.ExitEditMode)
                    End Select
                End If
            Case Keys.Tab
                If grdResult.ActiveCell IsNot Nothing AndAlso grdResult.ActiveCell.Row.Index = grdResult.Rows.Count - 1 Then
                    grdResult.PerformAction(UltraGridAction.ExitEditMode)
                End If
        End Select
    End Sub

    Private Sub grdResult_Paint(sender As Object, e As PaintEventArgs) Handles grdResult.Paint
        If IsDataDirty Then
            UltraToolbarsManager1.Tools("儲存資料變更").SharedProps.Enabled = True
            UltraToolbarsManager1.Tools("列印").SharedProps.Enabled = False
        Else
            UltraToolbarsManager1.Tools("儲存資料變更").SharedProps.Enabled = False
            If grdResult.Rows.Count > 0 Then
                UltraToolbarsManager1.Tools("列印").SharedProps.Enabled = True
            Else
                UltraToolbarsManager1.Tools("列印").SharedProps.Enabled = False
            End If
        End If


    End Sub

    Private Sub bwUpdate_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwUpdate.DoWork
        Dim rs = Treatment.instance.UpdateDoctorOperations(DoctorOperationList)
        e.Result = rs
    End Sub

    Private Sub bwUpdate_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwUpdate.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()

                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            IsDataDirty = False
                            Factory.ShowBalloonTip(LangTo("儲存變更完成"))
                        Else
                            MessageBox.Show(LangTo(rs.message), LangTo("儲存失敗"), MessageBoxButtons.OK)
                        End If

                    End Sub)
    End Sub
End Class