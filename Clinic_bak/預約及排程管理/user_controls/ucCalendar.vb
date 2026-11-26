Imports BeautyBase
Imports BeautyDAL
Imports Infragistics.Win.UltraWinSchedule
Imports Infragistics.Win.UltraWinSchedule.MonthViewSingle
Imports Infragistics.Win.UltraWinToolTip
Imports Infragistics.Win
Imports System.Text

Public Class ucCalendar
    Dim app_code As String = "App"
    Delegate Sub deleSelectedDateRangeChange(ByVal e As SelectedDateRanges)
    Event OnSelectedDateRangeChange As deleSelectedDateRangeChange

    Delegate Sub deleTimeSlotSelectionChanged(ByVal e As TimeSlotRange)
    public Event OnSelectedTimeSlotSelectionChanged(sender as UltraDayView, timeSlotRangeObj As TimeSlotRange)

    Private _parentForm As UserControl
    Public Property ParentControl() As UserControl
        Get
            Return _parentForm
        End Get
        Set(ByVal value As UserControl)
            _parentForm = value
        End Set
    End Property

    Private _empObj As empp010
    Public Property empObj() As empp010
        Get
            Return _empObj
        End Get
        Set(ByVal value As empp010)
            _empObj = value
        End Set
    End Property

    Private _practitionerObj As empp010
    Public Property PractitionerObj() As empp010
        Get
            Return _practitionerObj
        End Get
        Set(ByVal value As empp010)
            _practitionerObj = value
        End Set
    End Property

    Private _AppointmentLst As List(Of appointmentB)
    Public Property AppointmentLst() As List(Of appointmentB)
        Get
            Return _AppointmentLst
        End Get
        Set(ByVal value As List(Of appointmentB))
            _AppointmentLst = value
        End Set
    End Property

    Private Sub ucCalendar_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        AppointmentWorkingSetting(ultraCalendarInfo1)
        InitLoad()
    End Sub

    Public Sub RefreshForm()
        'AppointmentWorkingSetting(ultraCalendarInfo1)
        InitLoad()
    End Sub

    Sub InitLoad()
        'Me.ultraDayView1.GroupingStyle = DayViewGroupingStyle.DateWithinOwner
        If ParentControl IsNot Nothing Then
            If TypeOf(ParentControl) Is ucOrdTreatment _
               OrElse TypeOf(ParentControl) Is ucDoorTreatment THen
                Me.ultraDayView1.GroupingStyle = DayViewGroupingStyle.DateWithinOwner
            Else
                Me.ultraDayView1.GroupingStyle = DayViewGroupingStyle.DateWithinOwner
            End If
        Else
            Me.ultraDayView1.GroupingStyle = DayViewGroupingStyle.DateWithinOwner
        End If
        
        
        If ParentControl IsNot Nothing Then
            If TypeOf(ParentControl) Is ucOrdTreatment _
                OrElse TypeOf(ParentControl) Is ucDoorTreatment THen
                Me.ultraDayView1.MinimumColumnWidth = 80
            Else
                Me.ultraDayView1.MinimumColumnWidth = 120
            End If
            
        Else
            Me.ultraDayView1.MinimumColumnWidth = 120
        End If
        
        
        Me.ultraCalendarInfo1.Owners.UnassignedOwner.Visible = False

        If empObj IsNot Nothing Then
            Dim emp_id As String = empObj.emp_id
            lblEmpName.Text = String.Format("員工姓名: {0}", empObj.emp_name)
            lblEmpName.Tag = empObj.emp_id
        End If
        If PractitionerObj IsNot Nothing 
            Dim emp_id As String = PractitionerObj.emp_id
            lblEmpName1.Text = String.Format("員工姓名: {0}", PractitionerObj.emp_name)
            lblEmpName1.Tag = PractitionerObj.emp_id
        End If

        SetOwnersBindings()
        SetAppointmentBindings()

        SelectWorkWeek(Date.Today)

        LoadAppointmentColor()
    End Sub

    Sub LoadAppointmentColor()
        For Each app In ultraCalendarInfo1.Appointments
            Dim obj = AppointmentLst.Where(Function(p) p.pkey = app.DataKey).FirstOrDefault
            If obj IsNot Nothing Then
                Dim eventName As String = obj.event_name
                app.Appearance.BackColor = GetEventColor(eventName)
            End If
        Next
    End Sub

    Private Sub SetOwnersBindings()
        ' DataSource & DataMember
        Dim empList As New List(Of empp010)
        If PractitionerObj IsNot Nothing 
            PractitionerObj.Visible = True 
            empList.Add(PractitionerObj)
        End If
        If empObj IsNot Nothing 
            empObj.Visible = True
            empList.Add(empObj)
        End If
        
        
        Me.ultraCalendarInfo1.DataBindingsForOwners.SetDataBinding(empList, Nothing)

        ' Set the BindingContextControl so the component will use the same context
        ' that the grid and any other controls on the form are using. 
        Me.ultraCalendarInfo1.DataBindingsForOwners.BindingContextControl = Me

        ' Basic Owner properties
        Me.ultraCalendarInfo1.DataBindingsForOwners.KeyMember = "emp_id"
        Me.ultraCalendarInfo1.DataBindingsForOwners.NameMember = "emp_name"
        Me.ultraCalendarInfo1.DataBindingsForOwners.EmailAddressMember = "email"
        Me.ultraCalendarInfo1.DataBindingsForOwners.VisibleMember = "Visible"
    End Sub

    Private Sub SetAppointmentBindings()
        Dim empId As String
        AppointmentLst = New List(Of appointmentB)
        Dim IsPractitioner As String = ""
        Dim IsEmp As String = ""
        If PractitionerObj IsNot Nothing Then
            empId = PractitionerObj.emp_id
            IsPractitioner = empid
            AppointmentLst.AddRange(ScheduleFactory.GetAppointments(empId))
        End If

        If empObj IsNot Nothing Then 
            empId = empObj.emp_id
            IsEmp = empId
            AppointmentLst.AddRange(ScheduleFactory.GetAppointments(empId))
        End If
        
        Dim appObj As Appointment
        ultraCalendarInfo1.Appointments.Clear()
        Dim idx As Integer = 1
        For Each item In ultraCalendarInfo1.Owners
            If item.IsUnassigned
                Continue For
            End If
            If item.Key = IsPractitioner Then
                item.Tag = "P"
            ElseIf item.Key = IsEmp Then
                item.Tag = "D"
            Else
                item.Tag = ""
            End If
            
            If item.Tag = "P" Then
                item.HeaderAppearance.BackColor = Drawing.Color.FromArgb(255,255,168,168)
            End If
            idx += 1
        Next
        For Each app In AppointmentLst
            appObj = ultraCalendarInfo1.Appointments.Add(app.StartDateTime, app.EndDateTime, app.Subject)
            appObj.Location = app.order_num & ""
            appObj.Description = app.Description
            appObj.DataKey = app.pkey
            appObj.Tag = app
            For Each item In ultraCalendarInfo1.Owners
                If item.Key = app.emp_id Then
                    appObj.Owner = item
                    appObj.OwnerKey = item.Key
                    Exit For
                End If
            Next
        Next
    End Sub

    Private Sub SelectWorkWeek(ByVal _date As DateTime)
        Dim i As Integer
        For i = 0 To 5
            _date = _date.AddDays(-1.0)
            If (_date.DayOfWeek <> System.DayOfWeek.Monday) Then Exit For
        Next

        Me.ultraCalendarInfo1.SelectedDateRanges.Clear()
        Dim colNumber As Double = 4.0
        If ParentControl IsNot Nothing Then
            If TypeOf(ParentControl) Is ucOrdTreatment _
               OrElse TypeOf(ParentControl) Is ucDoorTreatment THen
                colNumber = 5.0
            Else
                colNumber = 5.0
            End If
            
        Else
            colNumber = 5.0
        End If

        Me.ultraCalendarInfo1.SelectedDateRanges.Add(_date, _date.AddDays(colNumber))

    End Sub

    Private Sub ultraMonthViewMulti1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ultraMonthViewMulti1.Click
        'ultraMonthViewMulti1.days
    End Sub

    Private Sub ultraCalendarInfo1_AfterSelectedDateRangeChange(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ultraCalendarInfo1.AfterSelectedDateRangeChange
        If Me.ultraCalendarInfo1.SelectedDateRanges.Count > 0 AndAlso Me.ultraCalendarInfo1.SelectedDateRanges.SelectedDaysCount = 1 Then
            Dim _date As DateTime = Me.ultraCalendarInfo1.SelectedDateRanges(0).StartDate
            Me.SelectWorkWeek(_date)
        End If
        RaiseEvent OnSelectedDateRangeChange(Me.ultraCalendarInfo1.SelectedDateRanges)
    End Sub

    Private Sub ultraDayView1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles ultraDayView1.Click
        Dim timeSlotRangeObj As TimeSlotRange = Nothing
        If ultraDayView1.SelectedTimeSlotRange IsNot Nothing Then
            Dim EndDateTime As DateTime = ultraDayView1.SelectedTimeSlotRange.EndDateTime
            If EndDateTime.Minute Mod 15 <> 0 Then
                EndDateTime = EndDateTime.AddMinutes(15 - (EndDateTime.Minute Mod 15))
                EndDateTime = New DateTime(EndDateTime.Year, EndDateTime.Month, EndDateTime.Day, EndDateTime.Hour, EndDateTime.Minute, 0)
            End If
            timeSlotRangeObj = New TimeSlotRange With {.startDateTime = ultraDayView1.SelectedTimeSlotRange.StartDateTime, .endDateTime = EndDateTime}
        End If
        
        If timeSlotRangeObj.startDateTime.Year = 1 Then
            Exit Sub
        End If
        RaiseEvent OnSelectedTimeSlotSelectionChanged(sender, timeSlotRangeObj)
    End Sub

    Public Function GetCalendarInfo() As UltraCalendarInfo
        Return ultraCalendarInfo1
    End Function

    Public Function GetCalendarLook() As UltraCalendarLook
        Return ultraCalendarLook1
    End Function

    Public Class TimeSlotRange

        Private _startDateTime As DateTime
        Public Property startDateTime() As DateTime
            Get
                Return _startDateTime
            End Get
            Set(ByVal value As DateTime)
                _startDateTime = value
            End Set
        End Property

        Private _endDateTime As DateTime
        Public Property endDateTime() As DateTime
            Get
                Return _endDateTime
            End Get
            Set(ByVal value As DateTime)
                _endDateTime = value
            End Set
        End Property
    End Class

    Private Sub ultraDayView1_AfterAppointmentEdited(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinSchedule.AppointmentEventArgs) Handles ultraDayView1.AfterAppointmentEdited
        If e.Appointment.DataKey Is Nothing Then
            e.Appointment.DataKey = Guid.NewGuid
        End If
        UpdateAppointment(e.Appointment)
    End Sub

    Sub UpdateAppointment(ByVal app As Appointment)
        Dim pkey As Guid = app.DataKey
        Dim appObj As appointmentB = Nothing
        appObj = AppointmentLst.Where(Function(p) p.pkey = pkey).FirstOrDefault
        If appObj Is Nothing Then
            appObj = New appointmentB
            appObj.pkey = app.DataKey

            If app.DataKey Is Nothing Then
                app.DataKey = Guid.NewGuid
            End If
            appObj.emp_id = app.OwnerKey
            Dim cust = AppointmentLst.Where(Function(p) p.pkey = app.DataKey).FirstOrDefault
            If cust IsNot Nothing Then
                appObj.cust_id = cust.cust_id
                appObj.cust_name = cust.cust_name
            End If

            appObj.Description = app.Description
            appObj.Subject = app.Subject
        End If
        With appObj
            .StartDateTime = app.StartDateTime
            .EndDateTime = app.EndDateTime
            .UpdateId = CurrentUser.instance.LoginInfo.emp_id
            .UpdateDate = DateTime.Now()

            If PractitionerObj IsNot Nothing 
                .practitioner_id = PractitionerObj.emp_id
                .practitioner_name = PractitionerObj.emp_name
            End If
        End With
        ScheduleFactory.UpdateAppointment(appObj)
    End Sub

    Private Sub ultraDayView1_AfterAppointmentResized(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinSchedule.AppointmentEventArgs) Handles ultraDayView1.AfterAppointmentResized
        UpdateAppointment(e.Appointment)
    End Sub

    Private Sub ultraDayView1_AfterAppointmentsMoved(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinSchedule.AfterAppointmentsMovedEventArgs) Handles ultraDayView1.AfterAppointmentsMoved
        UpdateAppointment(e.Appointments(0))
    End Sub

    Private Sub ultraDayView1_BeforeAppointmentResized(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinSchedule.BeforeAppointmentResizedEventArgs) Handles ultraDayView1.BeforeAppointmentResized
        Dim emp_id As String = e.Appointment.Owner.Key
        If e.Appointment.Subject = "休假" Then
            MessageBox.Show("無法在預約排程變動[休假排程時區]大小", "時區變動提示")
            e.Cancel = True
            Exit Sub
            'ElseIf CurrentUser.instance.LoginInfo.priority_id > 1 AndAlso CurrentUser.instance.LoginInfo.emp_id <> emp_id Then
            '    MessageBox.Show("非此排程的擁有者或系統管理員" & vbCrLf & "無法變動[排程時區]大小", "時區變動提示")
            '    e.Cancel = True
            '    Exit Sub
        End If
    End Sub

    Private Sub ultraDayView1_BeforeAppointmentsDeleted(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinSchedule.BeforeAppointmentsDeletedEventArgs) Handles ultraDayView1.BeforeAppointmentsDeleted
        e.DisplayPromptMsg = False

        If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_delete, True) Then
            e.Cancel = True
            Exit Sub
        End If

        If e.Appointments(0).Subject = "休假" Then
            MessageBox.Show("無法在預約排程刪除[休假排程]" & vbCrLf & "請至休假排程移除此排程", "提示")
            e.Cancel = True
            Exit Sub
        End If


        If MessageBox.Show("你確定要刪除這個排程?", "刪除排程警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
            e.Cancel = True
        End If
    End Sub

    Private Sub ultraDayView1_BeforeAppointmentsMoved(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinSchedule.CancelableAppointmentsEventArgs) Handles ultraDayView1.BeforeAppointmentsMoved
        If e.Appointments.Count > 0 Then
            Dim emp_id As String = e.Appointments(0).Owner.Key
            If e.Appointments(0).Subject = "休假" Then
                MessageBox.Show("無法在預約排程移動[休假排程時區]", "時區移動提示")
                e.Cancel = True
                Exit Sub
            End If
        End If
    End Sub

    Private Sub ultraCalendarInfo1_BeforeAppointmentRemoved(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinSchedule.CancelableAppointmentEventArgs) Handles ultraCalendarInfo1.BeforeAppointmentRemoved
        Dim obj = AppointmentLst.Where(Function(p) p.pkey = e.Appointment.DataKey).FirstOrDefault
        If obj IsNot Nothing Then
            If obj.SignIn.HasValue AndAlso obj.SignIn = True Then
                e.Cancel = True
                MessageBox.Show("預約已確認" & vbCrLf & "不可刪除", "系統警告")
                Exit Sub
            ElseIf obj.cust_id = "HOLIDAY" Then
                e.Cancel = True
                BeautyBase.Factory.ShowBalloonTip("無法在預約排程刪除休假排程", "排程刪除提示")
                Exit Sub
            End If

            Dim emp_id As String = e.Appointment.Owner.Key

            If MessageBox.Show("你確定要刪除這個排程?", "刪除排程警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
                e.Cancel = True
                Exit Sub
            End If
            If obj.event_name = "療程" Then
                BeautyBase.ScheduleFactory.UpdateTherapyLog("R", obj)
            End If

            ScheduleFactory.DeleteAppoint(e.Appointment.DataKey)
            AppointmentLst.Remove(obj)
        End If
       
    End Sub

    Private Sub ultraCalendarInfo1_BeforeDisplayAppointmentDialog(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinSchedule.DisplayAppointmentDialogEventArgs) Handles ultraCalendarInfo1.BeforeDisplayAppointmentDialog
        e.Cancel = True
        Dim frmEditor As FrmAppointmentEditor

        If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_modify, True) Then
            Exit Sub
        End If

        If Not e.IsExistingAppointment Then
            Exit Sub
        End If

        Dim pkey As Guid = e.Appointment.DataKey
        Dim lst As appointmentB = Nothing
        lst = e.Appointment.Tag
        If lst Is Nothing Then
            lst = AppointmentLst.Where(Function(p) p.pkey = pkey).FirstOrDefault()
            e.Appointment.Tag = lst
        End If

        Dim ord_header As ord010 = Nothing
        Dim ord_item As ord010_item = Nothing
        If lst IsNot Nothing Then
            If lst.cust_id = "HOLIDAY" Then
                MessageBox.Show("無法在預約排程編輯[休假排程]", "排程編輯提示")
                Exit Sub
            End If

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
            If Not String.IsNullOrEmpty(lst.order_num) Then
                ord_header = OrderFactory.GetOrderByOrderNum(lst.order_num)

                If lst.orditem_pkey <> Guid.Empty Then
                    ord_item = OrderFactory.GetOrderItemByItemPkey(lst.orditem_pkey)
                End If
            End If
        End If

        frmEditor = New FrmAppointmentEditor
        frmEditor.ordItem = ord_item
        frmEditor.ordHeader = ord_header

        frmEditor.currentFormMode = Factory.enuFormMode.Edit
        frmEditor.currentCalendarInfo = ultraCalendarInfo1
        frmEditor.appointmentObj = e.Appointment
        For Each item In ultraCalendarInfo1.Owners
            If item.Key = empObj.emp_id Then
                frmEditor.assignedDoctor = item
                Exit For
            End If
        Next

        If frmEditor IsNot Nothing AndAlso frmEditor.ShowDialog() = Windows.Forms.DialogResult.OK Then
            If frmEditor.currentFormMode = Factory.enuFormMode.Delete Then

                Dim strMsg As String = ""
                strMsg = vbCrLf & "排程事件: " & frmEditor.appObj.event_name
                strMsg &= vbCrLf & "單號: " & frmEditor.appointmentObj.Location
                strMsg &= vbCrLf & "客戶姓名: " & frmEditor.appointmentObj.Subject
                strMsg &= vbCrLf & "開始時間: " & frmEditor.appointmentObj.StartDateTime
                strMsg &= vbCrLf & "結束時間: " & frmEditor.appointmentObj.EndDateTime

                If MessageBox.Show("你確定要刪除此項預約排程嗎?" & vbCrLf & vbCrLf & strMsg, "預約排程刪除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.OK Then
                    ultraCalendarInfo1.Appointments.Remove(frmEditor.appointmentObj)
                End If
            End If
        End If

    End Sub

    Private Sub ultraDayView1_BeforeAppointmentToolTipDisplayed(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinSchedule.BeforeAppointmentToolTipDisplayedEventArgs) Handles ultraDayView1.BeforeAppointmentToolTipDisplayed
        e.Cancel = False
        'Dim app = e.Appointment
    End Sub

    Private Sub ultraDayView1_MouseEnterElement(ByVal sender As System.Object, ByVal e As Infragistics.Win.UIElementEventArgs) Handles ultraDayView1.MouseEnterElement
        If e.Element.GetType() Is GetType(Infragistics.Win.UltraWinSchedule.DayView.AppointmentUIElement) Then
            Dim app = ultraDayView1.GetAppointmentFromPoint(e.Element.Rect.X, e.Element.Rect.Y)
            If app IsNot Nothing Then
                Dim appBindObj As appointmentB = AppointmentLst.Where(Function(p) p.pkey = app.DataKey).FirstOrDefault

                Dim ToolTipInfo As UltraToolTipInfo = New UltraToolTipInfo(String.Empty, ToolTipImage.Info, "預約排程詳細資訊", DefaultableBoolean.True)
                ToolTipInfo.ToolTipTextStyle = ToolTipTextStyle.Raw
                'ToolTipInfo.Appearance.FontData.Name = "Lucida Console"
                ToolTipInfo.Appearance.FontData.SizeInPoints = 10

                ToolTipInfo.ToolTipText = GetAppointmentToolTip(appBindObj)

                UltraToolTipManager1.SetUltraToolTip(ultraDayView1, ToolTipInfo)

                UltraToolTipManager1.ShowToolTip(ultraDayView1)

            End If
        End If
    End Sub

    Private Sub ultraDayView1_MouseLeaveElement(ByVal sender As Object, ByVal e As Infragistics.Win.UIElementEventArgs) Handles ultraDayView1.MouseLeaveElement
        If e.Element.GetType() Is GetType(DayView.AppointmentUIElement) Then
            If UltraToolTipManager1.IsToolTipVisible(ultraDayView1) Then
                UltraToolTipManager1.HideToolTip()
                UltraToolTipManager1.SetUltraToolTip(ultraDayView1, Nothing)
            End If
        End If
    End Sub

    Private Sub ultraDayView1_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles ultraDayView1.MouseClick
        Dim app = ultraDayView1.GetAppointmentFromPoint(e.X, e.Y)
        If e.Button = Windows.Forms.MouseButtons.Right AndAlso app IsNot Nothing Then
            Dim app_pkey As Guid = app.DataKey
            Dim appB As appointmentB = AppointmentLst.Where(Function(p) p.pkey = app_pkey).FirstOrDefault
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
            AppContextMenu.Show(ultraDayView1, e.X, e.Y)
        Else
            AppContextMenu.Hide()
        End If
    End Sub

    Private Sub AppContextMenu_ItemClicked(ByVal sender As Object, ByVal e As System.Windows.Forms.ToolStripItemClickedEventArgs) Handles AppContextMenu.ItemClicked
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

    Private Sub ultraDayView1_BeforeAppointmentEdited(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinSchedule.CancelableAppointmentEventArgs) Handles ultraDayView1.BeforeAppointmentEdited
        e.Cancel = True
    End Sub
End Class

