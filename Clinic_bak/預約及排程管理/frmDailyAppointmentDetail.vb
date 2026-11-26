Imports BeautyBase
Imports Infragistics.Win
Imports BeautyDAL
Imports Infragistics.Win.UltraWinToolbars
Imports Infragistics.Win.UltraWinSchedule
Imports Infragistics.Win.UltraWinToolTip

Public Class frmDailyAppointmentDetail

    Const app_code As String = "App"

    Private _scheduleDay As UltraWinSchedule.Day
    Public Property scheduleDay() As UltraWinSchedule.Day
        Get
            Return _scheduleDay
        End Get
        Set(ByVal value As UltraWinSchedule.Day)
            _scheduleDay = value
        End Set
    End Property

    Private _AppointmentLst As List(Of appointmentB)
    Public Property appointmentLst() As List(Of appointmentB)
        Get
            Return _AppointmentLst
        End Get
        Set(ByVal value As List(Of appointmentB))
            _AppointmentLst = value
        End Set
    End Property


    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuClose"
                Me.DialogResult = Windows.Forms.DialogResult.OK
            Case "mnuDay"
                UltraDayView1.Dock = DockStyle.Fill
                UltraDayView1.Visible = True
                UltraGrid1.Visible = False
                'CType(UltraToolbarsManager1.Tools("mnuDay"), StateButtonTool)..Checked = True
                'CType(UltraToolbarsManager1.Tools("mnuGrid"), StateButtonTool).Checked = False
            Case "mnuGrid"
                UltraGrid1.Visible = True
                UltraGrid1.Dock = DockStyle.Fill
                UltraDayView1.Visible = False
                'CType(UltraToolbarsManager1.Tools("mnuGrid"), StateButtonTool).Checked = True
                'CType(UltraToolbarsManager1.Tools("mnuDay"), StateButtonTool).Checked = False
        End Select
    End Sub

    Sub LoadData()
        dteEventDate.Value = scheduleDay.Date
        Dim str As String = ""
        Dim idx As Integer = 0
        Dim pkey As Guid
        UltraDataSource1.Rows.SetCount(scheduleDay.Appointments.Count)
        For i As Integer = 0 To scheduleDay.Appointments.Count - 1
            idx = i + 1
            Dim app = scheduleDay.Appointments(i)
            pkey = app.DataKey
            Dim appBindObj As appointmentB = appointmentLst.Where(Function(p) p.pkey = pkey).FirstOrDefault

            Dim dr = UltraGrid1.Rows(i)
            dr.Cells("idx").Value = idx
            dr.Cells("start_time").Value = appBindObj.StartDateTime
            dr.Cells("end_time").Value = appBindObj.EndDateTime
            dr.Cells("event_name").Value = appBindObj.event_name
            dr.Cells("emp_name").Value = appBindObj.emp_name
            dr.Cells("cust_name").Value = appBindObj.cust_name
            dr.Cells("create_name").Value = appBindObj.create_name
            dr.Cells("create_date").Value = appBindObj.CreateDate
            dr.Update()
        Next

    End Sub

    Private Sub frmDailyAppointmentDetail_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        LoadData()
        LoadSchedule()

        For Each item In UltraCalendarInfo1.Owners
            If item.IsUnassigned Then
                item.Visible = False
            End If
        Next
        UltraCalendarInfo1.ActiveDay = scheduleDay
    End Sub

    Sub LoadSchedule()
        SetOwners()
        SetAppointments()
    End Sub

    Sub SetOwners()
        Dim currentDate As Date = scheduleDay.Date
        Dim lst = appointmentLst.Where(Function(p) p.StartDateTime.Value.Year = currentDate.Year AndAlso p.StartDateTime.Value.Month = currentDate.Month AndAlso p.StartDateTime.Value.Day = currentDate.Day).ToList()
        Dim ownersList = (From emp In lst Select emp.emp_id, emp.emp_name).ToList().Distinct
        Dim empList As New List(Of empp010)
        For Each item In ownersList
            empList.Add(New empp010 With {.emp_id = item.emp_id, .emp_name = item.emp_name, .Visible = True})
        Next
        Me.UltraCalendarInfo1.DataBindingsForOwners.SetDataBinding(empList, Nothing)
        Me.UltraCalendarInfo1.DataBindingsForOwners.BindingContextControl = Me
        Me.UltraCalendarInfo1.DataBindingsForOwners.KeyMember = "emp_id"
        Me.UltraCalendarInfo1.DataBindingsForOwners.NameMember = "emp_name"
        Me.UltraCalendarInfo1.DataBindingsForOwners.VisibleMember = "Visible"
    End Sub


    Private _dailyAppointments As List(Of appointmentB)
    Public Property dailyAppointments() As List(Of appointmentB)
        Get
            Return _dailyAppointments
        End Get
        Set(ByVal value As List(Of appointmentB))
            _dailyAppointments = value
        End Set
    End Property

    Sub SetAppointments()
        Dim currentDate As Date = scheduleDay.Date
        dailyAppointments = appointmentLst.Where(Function(p) p.StartDateTime.Value.Year = currentDate.Year AndAlso p.StartDateTime.Value.Month = currentDate.Month AndAlso p.StartDateTime.Value.Day = currentDate.Day).ToList()
        Me.UltraCalendarInfo1.DataBindingsForAppointments.SetDataBinding(dailyAppointments, Nothing)
        Me.UltraCalendarInfo1.DataBindingsForAppointments.BindingContextControl = Me
        Me.UltraCalendarInfo1.DataBindingsForAppointments.SubjectMember = "Subject"
        Me.UltraCalendarInfo1.DataBindingsForAppointments.StartDateTimeMember = "StartDateTime"
        Me.UltraCalendarInfo1.DataBindingsForAppointments.EndDateTimeMember = "EndDateTime"
        Me.UltraCalendarInfo1.DataBindingsForAppointments.OwnerKeyMember = "emp_id"
        Me.UltraCalendarInfo1.DataBindingsForAppointments.DataKeyMember = "pkey"
    End Sub

    Private Sub UltraDayView1_BeforeAppointmentEdited(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinSchedule.CancelableAppointmentEventArgs) Handles UltraDayView1.BeforeAppointmentEdited
        e.Cancel = True
    End Sub

    Private Sub UltraDayView1_AfterAppointmentEdited(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinSchedule.AppointmentEventArgs) Handles UltraDayView1.AfterAppointmentEdited
        If e.Appointment.DataKey Is Nothing Then
            e.Appointment.DataKey = Guid.NewGuid
        End If
        UpdateAppointment(e.Appointment)
    End Sub

    Private Sub UltraDayView1_AfterAppointmentResized(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinSchedule.AppointmentEventArgs) Handles UltraDayView1.AfterAppointmentResized
        UpdateAppointment(e.Appointment)
    End Sub

    Sub UpdateAppointment(ByVal app As Appointment)
        Dim pkey As Guid = app.DataKey
        Dim appObj = appointmentLst.Where(Function(p) p.pkey = pkey).FirstOrDefault
        If appObj IsNot Nothing Then
            With appObj
                .emp_id = app.OwnerKey
                'Dim cust = AppointmentLst.Where(Function(p) p.pkey = app.DataKey).FirstOrDefault
                'If cust IsNot Nothing Then
                '    .cust_id = cust.cust_id
                '    .cust_name = cust.cust_name
                'End If

                'Dim origApp = BeautyBase.ScheduleFactory.GetAppointmentByPkey(appObj.pkey)
                '.Description = app.Description
                '.Subject = app.Subject
                .StartDateTime = app.StartDateTime
                .EndDateTime = app.EndDateTime
                .UpdateId = CurrentUser.instance.LoginInfo.emp_id
                .UpdateDate = DateTime.Now()
            End With
            ScheduleFactory.UpdateAppointment(appObj)
        End If

        'Dim pkey As Guid = app.DataKey
        'Dim appObj = appointmentLst.Where(Function(p) p.pkey = pkey).FirstOrDefault
        'If appObj IsNot Nothing Then
        '    With appObj
        '        .emp_id = app.OwnerKey

        '        Dim cust = appointmentLst.Where(Function(p) p.pkey = app.DataKey).FirstOrDefault
        '        If cust IsNot Nothing Then
        '            .cust_id = cust.cust_id
        '            .cust_name = cust.cust_name
        '        End If

        '        'Dim origApp = BeautyBase.ScheduleFactory.GetAppointmentByPkey(appObj.pkey)

        '        .Description = app.Description
        '        .Subject = app.Subject
        '        .StartDateTime = app.StartDateTime
        '        .EndDateTime = app.EndDateTime
        '        .UpdateId = CurrentUser.instance.LoginInfo.emp_id
        '        .UpdateDate = DateTime.Now()
        '    End With
        '    ScheduleFactory.UpdateAppointment(appObj)
        'End If
    End Sub

    Private Sub UltraDayView1_AfterAppointmentsMoved(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinSchedule.AfterAppointmentsMovedEventArgs) Handles UltraDayView1.AfterAppointmentsMoved
        UpdateAppointment(e.Appointments(0))
    End Sub

    Private Sub UltraDayView1_BeforeAppointmentResized(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinSchedule.BeforeAppointmentResizedEventArgs) Handles UltraDayView1.BeforeAppointmentResized
        Dim emp_id As String = e.Appointment.Owner.Key
        Dim obj = appointmentLst.Where(Function(p) p.pkey = e.Appointment.DataKey).FirstOrDefault
        If obj IsNot Nothing Then
            If obj.SignIn.HasValue AndAlso obj.SignIn = True Then
                e.Cancel = True
                MessageBox.Show("預約排程已確認" & vbCrLf & "無法作修改", "排程編輯提示")
                Exit Sub
            ElseIf obj.cust_id = "HOLIDAY" Then
                e.Cancel = True
                MessageBox.Show("無法在預約排程變動[休假排程時區]大小", "時區變動提示")
                Exit Sub
            End If
        End If
    End Sub

    Private Sub UltraDayView1_BeforeAppointmentsDeleted(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinSchedule.BeforeAppointmentsDeletedEventArgs) Handles UltraDayView1.BeforeAppointmentsDeleted
        e.DisplayPromptMsg = False

        If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_delete, True) Then
            e.Cancel = True
            Exit Sub
        End If

        If MessageBox.Show("你確定要刪除這個排程?", "刪除排程警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
            e.Cancel = True
        End If
    End Sub

    Private Sub UltraDayView1_BeforeAppointmentsMoved(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinSchedule.CancelableAppointmentsEventArgs) Handles UltraDayView1.BeforeAppointmentsMoved
        If e.Appointments.Count > 0 Then
            Dim obj = appointmentLst.Where(Function(p) p.pkey = e.Appointments(0).DataKey).FirstOrDefault
            If obj IsNot Nothing Then
                If obj.SignIn.HasValue AndAlso obj.SignIn = True Then
                    e.Cancel = True
                    MessageBox.Show("預約排程已確認" & vbCrLf & "無法作修改", "排程編輯提示")
                    Exit Sub
                ElseIf obj.cust_id = "HOLIDAY" Then
                    e.Cancel = True
                    MessageBox.Show("無法在預約排程移動[休假排程時區]", "時區移動提示")
                    Exit Sub
                End If
            End If
        End If
    End Sub

    Private Sub UltraDayView1_BeforeAppointmentToolTipDisplayed(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinSchedule.BeforeAppointmentToolTipDisplayedEventArgs) Handles UltraDayView1.BeforeAppointmentToolTipDisplayed
        e.Cancel = True
    End Sub


    Private Sub UltraDayView1_MouseClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles UltraDayView1.MouseClick
        Dim app = UltraDayView1.GetAppointmentFromPoint(e.X, e.Y)
        If app IsNot Nothing Then
            Dim pkey As Guid = app.DataKey
            Dim appObj As appointmentB = ScheduleFactory.GetAppointmentByPkey(pkey)
            If appObj Is Nothing Then
                Exit Sub
            End If
            Dim strRemarks As String = appObj.remarks
        End If

        If e.Button = Windows.Forms.MouseButtons.Right AndAlso app IsNot Nothing Then
            Dim app_pkey As Guid = app.DataKey
            Dim appB As appointmentB = appointmentLst.Where(Function(p) p.pkey = app_pkey).FirstOrDefault
            Dim order_num As String = ""
            Dim cust_name As String = ""
            Dim cust_id As String = ""
            Dim event_name As String = ""
            If appB IsNot Nothing Then
                order_num = appB.order_num
                cust_name = appB.cust_name & ""
                If Not String.IsNullOrEmpty(appB.cust_id & "") Then
                    cust_id = appB.cust_id
                End If
                event_name = appB.event_name
            End If
            If Not String.IsNullOrEmpty(cust_id) Then
                AppContextMenu.Items("cust").Text = String.Format("客戶[{0}]", cust_name)
                AppContextMenu.Items("cust").Tag = cust_id
                AppContextMenu.Items("cust").Enabled = True
            Else
                AppContextMenu.Items("cust").Text = "客戶"
                AppContextMenu.Items("cust").Enabled = False
            End If

            If Not String.IsNullOrEmpty(order_num) Then
                AppContextMenu.Items("order").Enabled = True
                AppContextMenu.Items("order").Text = String.Format("訂單[{0}]", order_num)
                AppContextMenu.Items("order").Tag = order_num
            Else
                AppContextMenu.Items("order").Text = "訂單"
                AppContextMenu.Items("order").Enabled = False
            End If
            AppContextMenu.Show(UltraDayView1, e.X, e.Y)
        Else
            AppContextMenu.Hide()
        End If
    End Sub


    Private Sub UltraDayView1_MouseLeaveElement(ByVal sender As System.Object, ByVal e As Infragistics.Win.UIElementEventArgs) Handles UltraDayView1.MouseLeaveElement
        If e.Element.GetType() Is GetType(DayView.AppointmentUIElement) Then
            If UltraToolTipManager1.IsToolTipVisible(UltraDayView1) Then
                UltraToolTipManager1.HideToolTip()
                UltraToolTipManager1.SetUltraToolTip(UltraDayView1, Nothing)
            End If
        End If
    End Sub

    Private Sub UltraDayView1_MouseEnterElement(ByVal sender As System.Object, ByVal e As Infragistics.Win.UIElementEventArgs) Handles UltraDayView1.MouseEnterElement
        If e.Element.GetType() Is GetType(Infragistics.Win.UltraWinSchedule.DayView.AppointmentUIElement) Then
            Dim app = UltraDayView1.GetAppointmentFromPoint(e.Element.Rect.X, e.Element.Rect.Y)
            If app IsNot Nothing Then
                Dim appBindObj As appointmentB = appointmentLst.Where(Function(p) p.pkey = app.DataKey).FirstOrDefault

                Dim ToolTipInfo As UltraToolTipInfo = New UltraToolTipInfo(String.Empty, ToolTipImage.Info, "預約排程詳細資訊", DefaultableBoolean.True)
                ToolTipInfo.ToolTipTextStyle = ToolTipTextStyle.Raw
                'ToolTipInfo.Appearance.FontData.Name = "Lucida Console"
                ToolTipInfo.Appearance.FontData.SizeInPoints = 10

                ToolTipInfo.ToolTipText = GetAppointmentToolTip(appBindObj)

                UltraToolTipManager1.SetUltraToolTip(UltraDayView1, ToolTipInfo)

                UltraToolTipManager1.ShowToolTip(UltraDayView1)

            End If
        End If
    End Sub

    Private Sub AppContextMenu_ItemClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.ToolStripItemClickedEventArgs) Handles AppContextMenu.ItemClicked
        Select Case e.ClickedItem.Name
            Case "cust"
                Dim cust_id As String = e.ClickedItem.Tag
                Dim frm As New frmCustProfile(cust_id)
                frm.Show()
            Case "order"
                Dim order_num As String = e.ClickedItem.Tag
                Dim frm As New frmOrderViewer
                frm.currentTreatMode = frmOrderSheet.enuTreatMode.Confirm
                frm.ShowOrderInfo(order_num)
                frm.ShowDialog(Me)
        End Select
    End Sub

    Private Sub UltraCalendarInfo1_AfterSelectedDateRangeChange(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UltraCalendarInfo1.AfterSelectedDateRangeChange
        Dim stateButton As StateButtonTool = DirectCast(Me.UltraToolbarsManager1.Tools("WorkWeek"), StateButtonTool)
        If Not stateButton Is Nothing AndAlso stateButton.Checked AndAlso Me.UltraCalendarInfo1.SelectedDateRanges.SelectedDaysCount = 1 Then
            Dim _date As DateTime = Me.UltraCalendarInfo1.SelectedDateRanges(0).StartDate
            Me.SelectWorkWeek(_date)
        End If
    End Sub

    Private Sub SelectWorkWeek(ByVal _date As DateTime)
        Dim i As Integer
        For i = 0 To 5
            _date = _date.AddDays(-1.0)
            If (_date.DayOfWeek <> System.DayOfWeek.Monday) Then Exit For
        Next

        Me.ultraCalendarInfo1.SelectedDateRanges.Clear()
        Me.ultraCalendarInfo1.SelectedDateRanges.Add(_date, _date.AddDays(4.0))

    End Sub

    Private Sub UltraCalendarInfo1_BeforeAppointmentRemoved(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinSchedule.CancelableAppointmentEventArgs) Handles UltraCalendarInfo1.BeforeAppointmentRemoved
        Dim obj = appointmentLst.Where(Function(p) p.pkey = e.Appointment.DataKey).FirstOrDefault
        If obj IsNot Nothing Then
            If obj.SignIn.HasValue AndAlso obj.SignIn = True Then
                e.Cancel = True
                MessageBox.Show("預約已確認" & vbCrLf & "不可刪除", "系統警告")
                Exit Sub
            ElseIf obj.cust_id = "HOLIDaY" Then
                e.Cancel = True
                BeautyBase.Factory.ShowBalloonTip("無法在預約排程刪除休假排程", "排程刪除提示")
                Exit Sub
            End If
        End If
        Dim emp_id As String = e.Appointment.Owner.Key
        If MessageBox.Show("你確定要刪除這個排程?", "刪除排程警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
            e.Cancel = True
            Exit Sub
        End If

        ScheduleFactory.DeleteAppoint(e.Appointment.DataKey)
        appointmentLst.Remove(appointmentLst.Where(Function(p) p.pkey = e.Appointment.DataKey).FirstOrDefault)
    End Sub

    Private Sub UltraCalendarInfo1_BeforeDisplayAppointmentDialog(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinSchedule.DisplayAppointmentDialogEventArgs) Handles UltraCalendarInfo1.BeforeDisplayAppointmentDialog
        e.Cancel = True
        If e.Appointment IsNot Nothing AndAlso Not e.Appointment.IsSelected Then
            Exit Sub
        End If

        Dim frmEditor As FrmAppointmentEditor
        If e.IsExistingAppointment Then
            Dim obj = appointmentLst.Where(Function(p) p.pkey = e.Appointment.DataKey).FirstOrDefault
            If obj IsNot Nothing Then
                If obj.SignIn.HasValue AndAlso obj.SignIn = True Then
                    MessageBox.Show("預約排程已確認" & vbCrLf & "無法作修改", "排程編輯提示")
                    Exit Sub
                ElseIf obj.cust_id = "HOLIDAY" Then
                    MessageBox.Show("無法在預約排程編輯[休假排程]", "排程編輯提示")
                    Exit Sub
                End If
            End If
            If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_modify, True) Then
                Exit Sub
            End If
            
            Dim pkey As Guid = e.Appointment.DataKey
            Dim lst = appointmentLst.Where(Function(p) p.pkey = pkey).FirstOrDefault
            If lst IsNot Nothing Then
                If String.IsNullOrEmpty(lst.cust_name & "") Then
                    For Each item In lst.Subject.Split(vbCrLf)
                        If item.Contains("姓名") Then
                            lst.cust_name = item.Replace("姓名", "").Replace(":", "").Replace(Chr(10), "").Trim()
                            If Not item.Contains("姓名:") Then
                                lst.Subject = lst.Subject.Replace("姓名", "姓名:")
                                e.Appointment.Subject = lst.Subject
                            End If
                            Exit For
                        End If
                    Next
                Else
                    If lst.Subject.Contains("姓名") AndAlso Not lst.Subject.Contains("姓名:") Then
                        lst.Subject = lst.Subject.Replace("姓名", "姓名:")
                        e.Appointment.Subject = lst.Subject
                    End If
                End If
                Dim cst As customer = CustFactory.instance.GetCustomer(lst.cust_id)
                If lst.emp_id Is Nothing Then
                    lst.emp_id = e.Appointment.Owner.Key
                End If
                e.Appointment.Tag = lst
            End If

            'e.Appointment.Tag
            frmEditor = OpenAppointmentEditor(Factory.enuFormMode.Edit, e.Appointment)
        Else
            frmEditor = OpenAppointmentEditor(Factory.enuFormMode.Create)
        End If
        If frmEditor IsNot Nothing AndAlso frmEditor.ShowDialog() = Windows.Forms.DialogResult.OK Then
            If frmEditor.currentFormMode = Factory.enuFormMode.Delete Then

                Dim strMsg As String = ""
                strMsg = vbCrLf & "排程事件: " & frmEditor.appObj.event_name
                strMsg &= vbCrLf & "單號: " & frmEditor.appointmentObj.Location
                strMsg &= vbCrLf & "客戶姓名: " & frmEditor.appointmentObj.Subject
                strMsg &= vbCrLf & "開始時間: " & frmEditor.appointmentObj.StartDateTime
                strMsg &= vbCrLf & "結束時間: " & frmEditor.appointmentObj.EndDateTime

                If MessageBox.Show("你確定要刪除此項預約排程嗎?" & vbCrLf & vbCrLf & strMsg, "預約排程刪除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.OK Then
                    UltraCalendarInfo1.Appointments.Remove(frmEditor.appointmentObj)
                End If
            End If
        End If
    End Sub

    Function OpenAppointmentEditor(ByVal formMode As BeautyBase.Factory.enuFormMode, Optional ByVal existingAppointment As Appointment = Nothing) As FrmAppointmentEditor
        Dim assignedDoctor As Owner = Nothing
        Dim appointmentObj As Appointment = Nothing

        '取得Appointment物件
        Select Case formMode
            Case Factory.enuFormMode.Create

            Case Factory.enuFormMode.Edit
                appointmentObj = existingAppointment
                assignedDoctor = existingAppointment.Owner
        End Select


        '取得客戶訂單
        Dim strOrder_Num As String = ""
        Dim ord_Item As ord010_item = Nothing
        Dim ord_header As ord010 = Nothing
        Dim is_new_cust As Boolean = False
        Dim cst As customer = Nothing
        'If String.IsNullOrEmpty(CType(ultraToolbarsManager1.Tools("mnuCustName"), TextBoxTool).Text & "") Then
        '    Using frmSelect As New Selectors.frmSelectCustomer
        '        frmSelect.targetValue = Selectors.frmSelectCustomer.enuTargetValue.Order_Num
        '        If frmSelect.ShowDialog = Windows.Forms.DialogResult.OK Then
        '            ord_header = frmSelect.orderHeader
        '            cst = frmSelect.returnCustomer
        '            If frmSelect.targetValue = Selectors.frmSelectCustomer.enuTargetValue.NewCustomer Then
        '                appointmentObj.Subject = "姓名: " & frmSelect.cust_name
        '                is_new_cust = True
        '            Else
        '                ord_Item = frmSelect.orderItem
        '                CType(ultraToolbarsManager1.Tools("mnuCustID"), TextBoxTool).Text = cst.cust_id
        '                CType(ultraToolbarsManager1.Tools("mnuCustID"), TextBoxTool).Tag = cst
        '                CType(ultraToolbarsManager1.Tools("mnuCustName"), TextBoxTool).Text = cst.cust_name

        '                If ord_header IsNot Nothing Then
        '                    strOrder_Num = ord_header.order_num
        '                    appointmentObj.Location = strOrder_Num
        '                ElseIf ord_Item IsNot Nothing Then
        '                    strOrder_Num = ord_Item.order_num
        '                    appointmentObj.Location = strOrder_Num
        '                End If

        '                Dim strOrderItem As String = ""
        '                If frmSelect.orderItem IsNot Nothing Then
        '                    strOrderItem = String.Format("{0}/{1}/{2}", frmSelect.orderItem.master_name, frmSelect.orderItem.item_name, frmSelect.orderItem.detail_name)
        '                End If
        '                appointmentObj.Subject = String.Format("姓名:{0}{4}{1}" & vbCrLf & "聯絡電話: {2}" & vbCrLf & "生日: {3}", cst.cust_name, IIf(Not String.IsNullOrEmpty(strOrderItem), vbCrLf & "療程項目: " & strOrderItem, ""), cst.phone_mobile, Factory.ConvertDateToTwnDate(cst.birthday), IIf(Not String.IsNullOrEmpty(strOrder_Num), vbCrLf & "訂單編號: " & strOrder_Num, ""))
        '            End If

        '        Else
        '            CType(ultraToolbarsManager1.Tools("mnuCustID"), TextBoxTool).Text = String.Empty
        '            CType(ultraToolbarsManager1.Tools("mnuCustID"), TextBoxTool).Tag = Nothing
        '            CType(ultraToolbarsManager1.Tools("mnuCustName"), TextBoxTool).Text = String.Empty
        '            'MessageBox.Show("在指定預約排程前, 請先指定客戶", "新增預約排程提示", MessageBoxButtons.OK)
        '            'ultraCalendarInfo1.Appointments.Remove(appointmentObj)
        '            Return Nothing
        '        End If
        '    End Using
        'Else
        Dim appKey As Guid = CType(appointmentObj.DataKey, Guid)
        Dim appObj = appointmentLst.Where(Function(p) p.pkey = appKey).FirstOrDefault
        If appObj IsNot Nothing Then
            Dim cust_id As String = appObj.cust_id
            If Not String.IsNullOrEmpty(cust_id) Then
                cst = CustFactory.instance.GetCustomer(cust_id)
            End If
        End If
        Dim pkey As Guid = existingAppointment.DataKey
        Dim lst = appointmentLst.Where(Function(p) p.pkey = pkey).FirstOrDefault
        If lst IsNot Nothing AndAlso lst.orditem_pkey.HasValue Then
            ord_Item = OrderFactory.GetOrderItemByItemPkey(lst.orditem_pkey)
        End If

        'End If

        Dim AppEditor As New FrmAppointmentEditor
        AppEditor.ordItem = ord_Item
        AppEditor.ordHeader = ord_header
        AppEditor.currentFormMode = formMode
        AppEditor.currentCalendarInfo = UltraCalendarInfo1
        AppEditor.appointmentObj = appointmentObj
        AppEditor.assignedDoctor = assignedDoctor
        If Not is_new_cust Then
            AppEditor.currentCustomer = cst
        End If

        Return AppEditor
    End Function
End Class