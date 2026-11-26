Imports Infragistics.Win.UltraWinSchedule
Imports BeautyBase
Imports BeautyDAL
Imports Infragistics.Win.UltraWinGrid
Imports System.ComponentModel

Public Class ucOrdTreatment

    Private _event_name As String
    Public Property event_name() As String
        Get
            Return _event_name
        End Get
        Set(ByVal value As String)
            _event_name = value
        End Set
    End Property


    Private Sub ucDoorTreatment_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        InitLoad()
    End Sub

    Sub InitLoad()
        'lblTitle.Text = String.Format("{0}排程", event_name)
    End Sub

    Private Sub cbxEvent_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub btnCreateID_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCreateID.Click
        Dim frm As New Selectors.EmployeeSelectWithPosition()
        'frm.positionList = (New String() {"醫師", "醫生"}).ToList()
        If frm.ShowDialog() = DialogResult.OK Then
            'pnlContent.Controls.Clear()
            Dim empObj = frm.returnRows(0)
            txtEmpID.Text = empObj.emp_name
            txtEmpID.Tag = empObj
            If empObj.positionList.Contains("醫師") _
               OrElse empObj.positionList.Contains("醫生") Then
                pnlPractitioner.Visible = True
            Else
                pnlPractitioner.Visible = False
            End If

            Dim uc As ucCalendar = Nothing
            If pnlContent.Controls.Count > 0 Then
                uc = pnlContent.Controls.Find("ucCalendar", False)(0)
            Else
                uc = New ucCalendar
                AddHandler uc.OnSelectedDateRangeChange, AddressOf OnSelectedDateRangeChanged
                AddHandler uc.OnSelectedTimeSlotSelectionChanged, AddressOf OnSelectedTimeSlotSelectionChanged
                uc.Name = "ucCalendar"
                uc.Dock = DockStyle.Fill
                pnlContent.Controls.Add(uc)
                uc.ParentControl = me
            End If
            pnlContent.Visible = true
            uc.empObj = empObj
            'If txtPractitionerId.Tag IsNot Nothing
            '    uc.PractitionerObj = txtPractitionerId.Tag
            'End If
            uc.RefreshForm()

            pnlTimeSlot.Visible = True

            lblTimeSlot.Text = String.Empty
            lblTimeSlot.Tag = Nothing

            pnlPractitioner.BringToFront()
            pnlTimeSlot.BringToFront()
            btnAssignSchedule.BringToFront()
        End If


        'Dim frm As New Selectors.EmployeeSelectWithPosition( Selectors.EmployeeSelectWithPosition.enuSelectMode.SingleSelect)
        'frm.positionList = (New String(){"醫師","醫生"}).ToList()
        'If frm.ShowDialog() = DialogResult.OK Then
        '    pnlContent.Controls.Clear()
        '    Dim empObj = frm.returnRows(0)
        '    txtEmpID.Text = empObj.emp_name
        '    txtEmpID.Tag = empObj.emp_id
        '    Dim uc As New ucCalendar
        '    AddHandler uc.OnSelectedDateRangeChange, AddressOf OnSelectedDateRangeChanged
        '    AddHandler uc.OnSelectedTimeSlotSelectionChanged, AddressOf OnSelectedTimeSlotSelectionChanged
        '    uc.Name = "ucCalendar"
        '    uc.empObj = empObj
        '    uc.ParentControl = me
        '    If txtPractitionerId.Tag IsNot Nothing 
        '        uc.PractitionerObj = txtPractitionerId.Tag 
        '    End If
        '    uc.Dock = DockStyle.Fill

        '    pnlContent.Controls.Add(uc)
        '    pnlTimeSlot.Visible = True
        '    pnlTimeSlot.BringToFront() 

        '    lblTimeSlot.Text = String.Empty
        '    lblTimeSlot.Tag = Nothing
        '    pnlContent.Visible = True
        '    btnAssignSchedule.BringToFront()
        'End If
    End Sub
    Sub OnSelectedTimeSlotSelectionChanged(sender As UltraDayView, ByVal e As ucCalendar.TimeSlotRange)
        If e IsNot Nothing Then
            btnAssignSchedule.Enabled = True
            lblTimeSlot.Text = String.Format("{0} ~ {1}", e.startDateTime.ToString(), e.endDateTime.ToString())
            lblTimeSlot.Tag = e

            btnAssignSchedule.Tag = sender
            'Select Case sender.ActiveOwner.Tag
            '    Case "P"
            '        btnAssignSchedule.Text = String.Format("建立[{0}]排程", "美容師")
            '    Case "D"
            '        btnAssignSchedule.Text = String.Format("建立[{0}]排程", "醫師")
            '    Case Else
            '        btnAssignSchedule.Text = "建立排程"
            'End Select
        Else
            btnAssignSchedule.Enabled = False
        End If
    End Sub

    Sub OnSelectedDateRangeChanged(ByVal e As SelectedDateRanges)
    End Sub

    Dim pb As frmLoadingData = My.Forms.frmLoadingData
    Dim order_num As String = ""
    Dim order_pkey As Guid = Nothing
    Dim cust_id As String = ""
    Dim qryCust As customer
    Dim qryItems As List(Of ord010_item)
    Sub LoadOrderItems(ByVal ord As ord010)
        order_num = ord.order_num
        order_pkey = ord.pkey
        cust_id = ord.cust_id
        If Not bwLoadOrder.IsBusy
            pb.ShowLoadingBar
            bwLoadOrder.RunWorkerAsync(ord)
        End If

    End Sub

    Private Sub btnCustSelect_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnOrder.Click
        Dim frm As New Selectors.frmSelectOrders
        If frm.ShowDialog() = DialogResult.OK Then
            Dim ord = frm.returnOrder
            LoadOrderItems(ord)
        End If
    End Sub

    Private Sub txtCustName_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtCustName.Enter, txtOrderNo.Enter
        txtCustName.SelectAll()
    End Sub

    Private Sub btnAssignSchedule_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAssignSchedule.Click
        Dim custName As String = txtCustName.Text
        Dim startTime As DateTime, endTime As DateTime
        If String.IsNullOrEmpty(custName) Then
            MessageBox.Show("客戶姓名必須填寫!!", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        ElseIf lblTimeSlot.Tag Is Nothing Then
            MessageBox.Show("必須指定預約區間!!", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        End If

        'If txtHealDetailNo.Tag IsNot Nothing Then
        '    Dim itm As ord010_item = txtHealDetailNo.Tag
        '    Dim orditem_pkey As Guid = itm.pkey
        '    Dim intCount As Integer = 0
        '    Dim intSaleCount As Integer = itm.sale_count
        '    Select Case itm.log_type
        '        Case "L"
        '            intCount = Treatment.instance.GetLaserItems(orditem_pkey).Count
        '        Case "N"
        '            intCount = Treatment.instance.GetNiddleItems(orditem_pkey).Count
        '        Case "M"
        '            intCount = Treatment.instance.GetMicroItems(orditem_pkey).Count
        '        Case "O", "D"
        '            intSaleCount = 1
        '    End Select

        '    If intCount >= intSaleCount Then
        '        Factory.ShowBalloonTip(String.Format("目前預約數已經超過療程購買數量[{0}]" & vbCrLf & "不可再預約!", intSaleCount))
        '        Exit Sub
        '    End If
        'End If

        Dim timeSlotRange As ucCalendar.TimeSlotRange = lblTimeSlot.Tag
        startTime = timeSlotRange.startDateTime
        endTime = timeSlotRange.endDateTime

        If pnlContent.Controls.Count = 0 Then
            Exit Sub
        End If

        Dim uc As ucCalendar = pnlContent.Controls.Find("ucCalendar", False)(0)
        If uc IsNot Nothing Then
            Dim appB As New appointmentB
            Dim appointmentObj As Appointment = uc.GetCalendarInfo().Appointments.Add(startTime, endTime, "")
            appointmentObj.Tag = appB
            appB.StartDateTime = appointmentObj.StartDateTime
            appB.EndDateTime = appointmentObj.EndDateTime

            Dim assignedDoctor As Owner = Nothing
            appointmentObj.DataKey = Guid.NewGuid
            appB.pkey = appointmentObj.DataKey
            'appB.DataKey = appointmentObj.DataKey
            Dim dv As UltraDayView = btnAssignSchedule.Tag
            For Each item In uc.GetCalendarInfo.Owners
                If item is dv.ActiveOwner Then
                    assignedDoctor = item
                    appointmentObj.Owner = assignedDoctor
                    Exit For
                End If
            Next
            appB.emp_id = appointmentObj.Owner.Key
            appB.emp_name = appointmentObj.Owner.Name
            If txtPractitionerId.Tag IsNot Nothing
                Dim empP As empp010 = txtPractitionerId.Tag
                appB.practitioner_id = empP.emp_id
                appB.practitioner_name = empP.emp_name
            End If
            Dim appEditor As New FrmAppointmentEditor
            Dim ordItem As ord010_item = Nothing
            If txtHealDetailNo.Tag IsNot Nothing Then
                ordItem = txtHealDetailNo.Tag
                appEditor.ordItem = ordItem
            End If


            Dim ordHeader As ord010 = Nothing
            If txtOrderNo.Tag IsNot Nothing Then
                ordHeader = txtOrderNo.Tag
                appEditor.ordHeader = ordHeader
            End If

            appEditor.currentFormMode = Factory.enuFormMode.Create
            appEditor.currentCalendarInfo = uc.GetCalendarInfo
            appEditor.appointmentObj = appointmentObj
            appEditor.assignedDoctor = assignedDoctor

            If String.IsNullOrEmpty(txtCustID.Text) Then
                appointmentObj.Subject = "事件:" & event_name & vbCrLf & "姓名: " & txtCustName.Text
            Else
                Dim cst As customer = txtCustID.Tag
                appointmentObj.Subject = String.Format("事件:{3}" & IIf(ordHeader IsNot Nothing, vbCrLf & "訂單編號: " & ordHeader.order_num, "") & IIf(ordItem IsNot Nothing, vbCrLf & "療程項目: " & ordItem.heal_detail_no, "") & vbCrLf & "姓名:{0}" & vbCrLf & "聯絡電話: {1}" & vbCrLf & "生日: {2}", cst.cust_name, cst.phone_mobile, Factory.ConvertDateToTwnDate(cst.birthday), event_name)
                appEditor.currentCustomer = cst
            End If
            appB.Subject = appointmentObj.Subject
            appB.Location = appointmentObj.Location
            appB.Description = appointmentObj.Description
            appB.cust_id = txtCustID.Text
            appB.cust_name = txtCustName.Text
            If appEditor.currentCustomer Is Nothing Then
                appB.is_new_cust = True
            Else
                If appEditor.currentCustomer.init_treatment_date.HasValue Then
                    appB.is_new_cust = False
                Else
                    appB.is_new_cust = True
                End If
                appB.cust_birthday = appEditor.currentCustomer.birthday
                appB.cust_phone_home = appEditor.currentCustomer.phone_home
                appB.cust_phone_mobile = appEditor.currentCustomer.phone_mobile
                appB.cust_phone_work = appEditor.currentCustomer.phone_work
            End If
            appB.CreateId = CurrentUser.instance.LoginInfo.emp_id
            appB.create_name = CurrentUser.instance.LoginInfo.emp_name
            appB.CreateDate = DateTime.Now
            appB.event_name = event_name
            appB.order_num = ordHeader.order_num
            appB.heal_detail_no = ordItem.heal_detail_no
            appB.orditem_pkey = ordItem.pkey

            If appEditor.ShowDialog = Windows.Forms.DialogResult.OK Then
                Dim pkey = appEditor.appObj.pkey
                If uc.AppointmentLst.Where(Function(p) p.pkey = pkey).Count = 0 Then
                    uc.AppointmentLst.Add(appEditor.appObj)
                End If

                BeautyBase.ScheduleFactory.UpdateTherapyLog("A", appEditor.appObj)
            Else
                uc.GetCalendarInfo.Appointments.Remove(appEditor.appointmentObj)
            End If
        End If
    End Sub

    Private Sub txtCustNo_Leave(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtCustID.Leave
        Dim cust_id As String = txtCustID.Text
        If Not String.IsNullOrEmpty(cust_id) Then
            Dim qry = CustFactory.instance.GetCustomer(cust_id)
            If qry IsNot Nothing Then
                txtCustName.Text = qry.cust_name
                txtCustID.Tag = qry
            Else
                MessageBox.Show("無效的客戶病歷號碼")
                txtCustID.Focus()
                txtCustID.SelectAll()
            End If
        End If
    End Sub

    Private Sub txtOrderNo_Leave(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtOrderNo.Leave
        Dim order_num As String = txtOrderNo.Text
        If Not String.IsNullOrEmpty(order_num) Then
            Dim ord = OrderFactory.GetOrderByOrderNum(order_num)
            If ord IsNot Nothing Then
                LoadOrderItems(ord)
                'Dim order_pkey As Guid = ord.pkey
                'txtOrderNo.Tag = ord
                'txtCustName.Text = ord.cust_name
                'Dim cust_id As String = ord.cust_id
                'txtCustID.Text = cust_id
                'Dim custObj = CustFactory.instance.GetCustomer(cust_id)
                'If custObj IsNot Nothing Then
                '    txtCustID.Tag = custObj
                'End If

                'Dim qryItems = OrderFactory.GetOrderItemsByOrderPkey(order_pkey)
                'dsOrdItems.Rows.Clear()
                'dsOrdItems.Rows.SetCount(qryItems.Count)
                'For i As Integer = 0 To qryItems.Count - 1
                '    Dim dr = grdOrdItems.Rows(i)
                '    dr.Tag = qryItems(i)
                '    dr.Cells("pkey").Value = qryItems(i).pkey
                '    dr.Cells("heal_detail_no").Value = qryItems(i).heal_detail_no
                '    dr.Cells("full_name").Value = qryItems(i).detail_full_name
                '    dr.Cells("qty").Value = qryItems(i).qty
                '    dr.Cells("sale_count").Value = qryItems(i).sale_count
                '    dr.Cells("sale_price").Value = qryItems(i).sale_price
                '    dr.Cells("sale_type").Value = qryItems(i).sale_type
                '    dr.Cells("is_closed").Value = qryItems(i).is_closed

                '    Select Case qryItems(i).log_type
                '        Case "L"
                '            dr.Cells("used_classes").Value = qryItems(i).laser_count
                '        Case "N"
                '            dr.Cells("used_classes").Value = qryItems(i).niddle_count
                '        Case "M"
                '            dr.Cells("used_classes").Value = qryItems(i).micro_count
                '        Case "D"
                '            dr.Cells("used_classes").Value = qryItems(i).disfat_count
                '        Case "O"
                '            dr.Cells("used_classes").Value = qryItems(i).operate_count
                '    End Select

                '    dr.Cells("therapy_status").Value = qryItems(i).therapy_status
                '    dr.Cells("therapy_status_descr").Value = qryItems(i).therapy_status_descr
                '    dr.Update()
                'Next

                'txtHealDetailNo.Text = String.Empty
                'txtHealDetailNo.Tag = Nothing
                'pnlEmpSelect.Visible = False
                'txtEmpID.Text = String.Empty
                'txtEmpID.Tag = Nothing
                'pnlTimeSlot.Visible = False
                'lblTimeSlot.Text = String.Empty
                'pnlContent.Visible = False
                'btnAssignSchedule.Enabled = False
            Else
                MessageBox.Show("無此訂單編號!!", "系統提示", MessageBoxButtons.OK)
                txtOrderNo.Focus()
                txtOrderNo.Tag = Nothing
                txtOrderNo.SelectAll()
                Exit Sub
            End If
        End If
    End Sub

    Private Sub txtOrderNo_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtCustName.TextChanged, txtOrderNo.TextChanged
        If String.IsNullOrEmpty(txtCustName.Text) Then
            txtCustName.Text = String.Empty
            txtCustID.Text = String.Empty
            txtCustID.Tag = Nothing
        End If
    End Sub

    Private Sub grdOrdItems_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdOrdItems.AfterSelectChange
        If grdOrdItems.Selected.Rows.Count > 0 Then
            Dim dr As UltraGridRow = grdOrdItems.Selected.Rows(0)
            Dim sale_count As Integer = dr.Cells("sale_count").Value
            If dr.Cells("used_classes").Value Is DBNull.Value Then
                dr.Cells("used_classes").Value = 0
            End If
            Dim used_classes As Integer = dr.Cells("used_classes").Value
            Dim is_closed As Boolean = dr.Cells("is_closed").Value
            Dim therapy_status As String = dr.Cells("therapy_status").Value

            'If is_closed Then
            '    txtHealDetailNo.Text = String.Empty
            '    txtHealDetailNo.Tag = Nothing
            '    pnlEmpSelect.Visible = False

            '    Factory.ShowBalloonTip("此療程已結案")
            '    Exit Sub
            'ElseIf therapy_status = "AC" Then
            '    txtHealDetailNo.Text = String.Empty
            '    txtHealDetailNo.Tag = Nothing
            '    pnlEmpSelect.Visible = False

            '    Factory.ShowBalloonTip("預約已確認" & vbCrLf & "不可再預約")
            '    Exit Sub
            'ElseIf sale_count <= used_classes Then
            '    txtHealDetailNo.Text = String.Empty
            '    txtHealDetailNo.Tag = Nothing
            '    pnlEmpSelect.Visible = False

            '    Factory.ShowBalloonTip("使用次數已等於購買次數")
            '    Exit Sub
            'Else
            '    Dim ordItem As ord010_item = grdOrdItems.Selected.Rows(0).Tag
            '    txtHealDetailNo.Text = ordItem.heal_detail_no
            '    txtHealDetailNo.Tag = ordItem
            '    pnlEmpSelect.Visible = True
            'End If
            Dim ordItem As ord010_item = grdOrdItems.Selected.Rows(0).Tag
            txtHealDetailNo.Text = ordItem.heal_detail_no
            txtHealDetailNo.Tag = ordItem
            pnlEmpSelect.Visible = True

            'ctype(dr.Tag , ord010_item)
        Else
            txtHealDetailNo.Text = String.Empty
            txtHealDetailNo.Tag = Nothing
            pnlEmpSelect.Visible = False
        End If
    End Sub

    Private Sub UltraButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCombine.Click
        Dim frmCItem As New frmCombinedHealItems()
        Dim lst As New List(Of ord010_item)
        Dim ord = CType(grdOrdItems.Tag, ord010)
        If ord Is Nothing Then
            Exit Sub
        End If
        Dim qrylst = OrderFactory.GetOrderItemsByOrderPkey(ord.pkey)
        Dim dcs = Factory.GetDataColumns(Factory.ConnStr, "ord010_items")
        For Each item In qrylst.Where(Function(p) Not p.ckey.HasValue AndAlso Not p.parent_ckey.HasValue AndAlso p.is_closed <> True).ToList()
            Dim newItem = Factory.CloneProperties(Of ord010_item)(dcs, item)
            lst.Add(newItem)
        Next

        frmCItem.ordItems = lst
        If frmCItem.ShowDialog() = DialogResult.OK Then
            Dim ckey As Guid = frmCItem.combinedItem.ckey
            Dim oldItems As List(Of ord010_item) = OrderFactory.GetOrderItemsByOrderPkey(ord.pkey)
            oldItems.Add(frmCItem.combinedItem)

            Dim citemList = frmCItem.ordItems.Where(Function(p) p.parent_ckey.HasValue AndAlso p.parent_ckey = ckey).ToList()
            Dim item_pkey As Guid
            For Each item In citemList
                item_pkey = item.pkey
                Dim itemObj = oldItems.Where(Function(p) p.pkey = item_pkey).FirstOrDefault
                If itemObj IsNot Nothing Then
                    itemObj.parent_ckey = item.parent_ckey
                End If
            Next
            For Each item In oldItems
                item.RecordState = BaseBeauty.enuRecordState.Inserted
            Next
            Dim rs = OrderFactory.UpdateOrderItems(oldItems)
            If rs.IsSuccess Then
                Factory.ShowBalloonTip("新的組合療程建立完成")
                LoadOrderItems(ord)
            End If
        End If
    End Sub

    Private Sub grdOrdItems_DoubleClickRow(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles grdOrdItems.DoubleClickRow
        Select Case e.Row.Band.Key
            Case "healItems"
                Dim ord = CType(grdOrdItems.Tag, ord010)
                Dim healItem = CType(e.Row.Tag, ord010_item)
                If healItem.ckey.HasValue Then
                    Dim ckey As Guid = healItem.ckey
                    Dim frmCItem As New frmCombinedHealItems()
                    Dim lst As New List(Of ord010_item)
                    Dim ordItemList As List(Of ord010_item) = OrderFactory.GetOrderItemsByOrderPkey(ord.pkey)
                    Dim dcs = Factory.GetDataColumns(Factory.ConnStr, "ord010_items")
                    For Each item In ordItemList.Where(Function(p) Not p.ckey.HasValue AndAlso Not p.parent_ckey.HasValue).ToList
                        Dim newItem = Factory.CloneProperties(Of ord010_item)(dcs, item)
                        lst.Add(newItem)
                    Next

                    For Each item In ordItemList.Where(Function(p) (p.ckey.HasValue AndAlso p.ckey = ckey) OrElse (p.parent_ckey.HasValue AndAlso p.parent_ckey = ckey)).ToList()
                        Dim newItem = Factory.CloneProperties(Of ord010_item)(dcs, item)
                        lst.Add(newItem)
                        If item.ckey.HasValue Then
                            frmCItem.combinedItem = newItem
                        End If
                    Next

                    frmCItem.ordItems = lst
                    If frmCItem.ShowDialog() = DialogResult.OK Then
                        Dim citem = ordItemList.Where(Function(p) p.ckey.HasValue AndAlso p.ckey = frmCItem.combinedItem.ckey).FirstOrDefault
                        If citem IsNot Nothing Then
                            With frmCItem.combinedItem
                                citem.heal_detail_no = .heal_detail_no
                                citem.sale_price = .sale_price
                                citem.sale_count = .sale_count
                                citem.combined_name = .combined_name
                                citem.closed_date = .closed_date
                                citem.closed_emp_id = .closed_emp_id
                                citem.detail_full_name = .combined_name
                                citem.detail_name = .combined_name
                                citem.qty = .qty
                                citem.method_code = .method_code
                                citem.sale_method = .sale_method
                                citem.sale_type = .sale_type
                                citem.defined_price = .defined_price
                            End With
                        End If

                        Dim item_pkey As Guid
                        For Each item In frmCItem.ordItems.Where(Function(p) Not p.ckey.HasValue).ToList
                            item_pkey = item.pkey
                            Dim itemObj = ordItemList.Where(Function(p) p.pkey = item_pkey).FirstOrDefault

                            If itemObj IsNot Nothing Then
                                If Not item.sale_price.HasValue Then
                                    item.sale_price = 0
                                End If
                                If Not item.original_sale_price.HasValue Then
                                    item.original_sale_price = 0
                                End If
                                If Not item.discount.HasValue Then
                                    item.discount = 0
                                End If
                                If Not item.original_discount.HasValue Then
                                    item.original_discount = 0
                                End If
                                itemObj.sale_price = item.sale_price
                                'itemObj.defined_price = item.defined_price
                                itemObj.original_sale_price = item.original_sale_price
                                itemObj.discount = item.discount
                                itemObj.original_discount = item.original_discount

                                If item.parent_ckey.HasValue Then
                                    itemObj.parent_ckey = item.parent_ckey
                                Else
                                    itemObj.parent_ckey = Nothing
                                End If
                            End If
                        Next

                        Dim rs = OrderFactory.UpdateOrderItems(ordItemList)
                        If rs.IsSuccess Then
                            Factory.ShowBalloonTip("新的組合療程建立完成")
                            LoadOrderItems(ord)
                        End If
                    End If
                End If
        End Select
    End Sub

    Private Sub grdOrdItems_BeforeRowsDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs) Handles grdOrdItems.BeforeRowsDeleted
        Select Case e.Rows(0).Band.Key
            Case "healItems"
                Dim itm As ord010_item = grdOrdItems.ActiveRow.Tag
                If itm IsNot Nothing AndAlso itm.ckey.HasValue Then
                    If MessageBox.Show("確定移除此組合療程嗎?", "組合療程移除警告", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1) = DialogResult.Cancel Then
                        Exit Sub
                    End If

                    Dim ckey As Guid = itm.ckey
                    Dim rs = OrderFactory.RemoveCombinedItems(ckey)
                    If rs.IsSuccess Then
                        Factory.ShowBalloonTip("組合折解成功")

                        Dim ord As ord010 = grdOrdItems.Tag
                        LoadOrderItems(ord)
                    Else
                        Factory.ShowBalloonTip("組合折解失敗" & vbCrLf & "原因:" & rs.message)
                    End If

                    'DeleteCurrentRow()
                End If
            Case Else

        End Select
        e.DisplayPromptMsg = False
        e.Cancel = True
    End Sub

    Private Sub grdOrdItems_Paint(sender As Object, e As PaintEventArgs) Handles grdOrdItems.Paint
        If grdOrdItems.ActiveRow IsNot Nothing Then
            If CType(grdOrdItems.ActiveRow.Tag, ord010_item).ckey.HasValue Then
                btnDisassemble.Enabled = True
            Else
                btnDisassemble.Enabled = False
            End If
        Else
            btnDisassemble.Enabled = False
        End If
    End Sub

    Private Sub btnDisassemble_Click(sender As Object, e As EventArgs) Handles btnDisassemble.Click
        If grdOrdItems.ActiveRow IsNot Nothing Then
            If MessageBox.Show("確定折解此組合療程嗎?", "系統警告", MessageBoxButtons.OKCancel) = DialogResult.Cancel Then
                Exit Sub
            End If

            Dim itm As ord010_item = grdOrdItems.ActiveRow.Tag
            Dim ckey As Guid = itm.ckey
            Dim rs = OrderFactory.RemoveCombinedItems(ckey)
            If rs.IsSuccess Then
                Factory.ShowBalloonTip("組合折解成功")

                Dim ord As ord010 = grdOrdItems.Tag
                LoadOrderItems(ord)
            Else
                Factory.ShowBalloonTip("組合折解失敗" & vbCrLf & "原因:" & rs.message)
            End If
        End If
    End Sub

    Private Sub btnPractitionerID_Click(sender As Object, e As EventArgs) Handles btnPractitionerID.Click
        Dim frm As New Selectors.EmployeeSelectWithPosition()
        frm.positionList = (New String() {"美容師"}).ToList()
        frm.DisplayClearValueButton = True
        AddHandler frm.OnClearValue, Sub(s As Object)
                                         txtPractitionerId.Text = String.Empty
                                         txtPractitionerId.Tag = Nothing
                                     End Sub
        If frm.ShowDialog() = DialogResult.OK Then

            Dim practitionerObj = frm.returnRows(0)

            txtPractitionerId.Text = practitionerObj.emp_name
            txtPractitionerId.Tag = practitionerObj
            'Dim uc As ucCalendar = Nothing
            'If pnlContent.Controls.Count > 0 Then
            '    uc = pnlContent.Controls.Find("ucCalendar", False)(0)
            'Else
            '    uc = New ucCalendar
            '    AddHandler uc.OnSelectedDateRangeChange, AddressOf OnSelectedDateRangeChanged
            '    AddHandler uc.OnSelectedTimeSlotSelectionChanged, AddressOf OnSelectedTimeSlotSelectionChanged
            '    uc.Name = "ucCalendar"
            '    uc.PractitionerObj = practitionerObj
            '    uc.Dock = DockStyle.Fill
            '    uc.ParentControl = me
            '    pnlContent.Controls.Add(uc)
            'End If
            'pnlContent.Visible = True

            ''uc.PractitionerObj = practitionerObj

            'If txtEmpID.Tag IsNot Nothing
            '    uc.empObj = txtEmpID.Tag
            'End If
            'uc.Refresh()

            'pnlTimeSlot.Visible = True
            'pnlTimeSlot.BringToFront()
            'lblTimeSlot.Text = String.Empty
            'lblTimeSlot.Tag = Nothing

            'btnAssignSchedule.BringToFront()
        End If

        'Dim frm As New Selectors.EmployeeSelectWithPosition( Selectors.EmployeeSelectWithPosition.enuSelectMode.SingleSelect)
        'frm.positionList = (New String(){"醫美師","美容師"}).ToList()
        'If frm.ShowDialog() = DialogResult.OK Then
        '    pnlContent.Controls.Clear()
        '    Dim empObj = frm.returnRows(0)
        '    txtPractitionerID.Text = empObj.emp_name
        '    txtPractitionerID.Tag = empObj
        '    If pnlContent.Controls.Count > 0
        '        Dim uc As ucCalendar = pnlContent.Controls(0)
        '        uc.PractitionerObj = empObj 
        '    End If
        'End If
    End Sub

    Private Sub bwLoadOrder_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoadOrder.DoWork
        Dim ord As ord010 = e.Argument
        qryItems = OrderFactory.GetOrderItemsByOrderPkey(order_pkey)
        qryCust = CustFactory.instance.GetCustomer(ord.cust_id)
        e.Result = ord 
    End Sub

    Private Sub bwLoadOrder_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadOrder.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim ord As ord010 = e.Result

                        txtOrderNo.Text = order_num
                        txtOrderNo.Tag = ord
                        txtCustID.Text = cust_id
                        txtCustName.Value = ord.cust_name

                        If qryCust IsNot Nothing Then
                            txtCustID.Tag = qryCust
                        End If
                        grdOrdItems.Tag = ord

                        dsOrdItems.Rows.Clear()
                        Dim lst = qryItems.Where(Function(p) Not p.parent_ckey.HasValue).ToList
                        dsOrdItems.Rows.SetCount(lst.Count)
                        For i As Integer = 0 To lst.Count - 1
                            Dim dr = grdOrdItems.Rows(i)
                            dr.Tag = lst(i)
                            dr.Cells("pkey").Value = qryItems(i).pkey
                            dr.Cells("sale_method").Value = lst(i).sale_method
                            dr.Cells("heal_detail_no").Value = lst(i).heal_detail_no
                            dr.Cells("full_name").Value = lst(i).detail_full_name
                            dr.Cells("qty").Value = lst(i).qty
                            dr.Cells("sale_count").Value = lst(i).sale_count

                            If lst(i).ckey.HasValue Then
                                dr.Cells("sale_price").Value = lst(i).original_sale_price
                                'dr.Cells("discount").Value = lst(i).original_discount
                            Else
                                dr.Cells("sale_price").Value = lst(i).sale_price
                                'dr.Cells("discount").Value = lst(i).discount
                            End If


                            dr.Cells("sale_type").Value = lst(i).sale_type
                            dr.Cells("is_closed").Value = lst(i).is_closed
                            Select Case qryItems(i).log_type
                                Case "L"
                                    dr.Cells("used_classes").Value = lst(i).laser_count
                                Case "N"
                                    dr.Cells("used_classes").Value = lst(i).niddle_count
                                Case "M"
                                    dr.Cells("used_classes").Value = lst(i).micro_count
                                Case "D"
                                    dr.Cells("used_classes").Value = lst(i).disfat_count
                                Case "O"
                                    dr.Cells("used_classes").Value = lst(i).operate_count
                            End Select

                            dr.Cells("therapy_status").Value = lst(i).therapy_status
                            dr.Cells("therapy_status_descr").Value = lst(i).therapy_status_descr
                            dr.Update()
                            If lst(i).ckey.HasValue Then
                                dr.Appearance.BackColor = GetCombinedTherapyColor()
                                Dim ckey As Guid = lst(i).ckey
                                Dim citemList = qryItems.Where(Function(p) p.parent_ckey.HasValue AndAlso p.parent_ckey = ckey).ToList
                            Else
                                dr.Appearance.BackColor = Color.Transparent
                            End If
                        Next

                        txtHealDetailNo.Text = String.Empty
                        txtHealDetailNo.Tag = Nothing
                        pnlEmpSelect.Visible = False
                        txtEmpID.Text = String.Empty
                        txtEmpID.Tag = Nothing
                        pnlTimeSlot.Visible = False
                        lblTimeSlot.Text = String.Empty
                        pnlContent.Visible = False
                        btnAssignSchedule.Enabled = False

                        If qryItems.Where(Function(p) Not p.ckey.HasValue AndAlso Not p.parent_ckey.HasValue AndAlso p.is_closed <> True).Any Then
                            btnCombine.Enabled = True
                        Else
                            btnCombine.Enabled = False
                        End If
                    End Sub)
    End Sub
End Class
