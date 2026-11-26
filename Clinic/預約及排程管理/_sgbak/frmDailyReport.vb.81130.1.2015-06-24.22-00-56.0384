Imports BeautyBase
Imports BeautyDAL
Imports Infragistics.Win.UltraWinSchedule.MonthViewSingle
Imports Infragistics.Win.UltraWinToolTip
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinSchedule
Imports Infragistics.Win.UltraWinListView
Imports Infragistics.Win.UltraWinGrid

Public Class frmDailyReport
    Private _empList As List(Of empp010)
    Public Property empList() As List(Of empp010)
        Get
            Return _empList
        End Get
        Set(ByVal value As List(Of empp010))
            _empList = value
        End Set
    End Property

    Private appointmentLst As List(Of appointmentB)
    Public Property NewProperty() As List(Of appointmentB)
        Get
            Return appointmentLst
        End Get
        Set(ByVal value As List(Of appointmentB))
            appointmentLst = value
        End Set
    End Property

    Private Sub UltraTimelineView1_AppointmentEnteringEditMode(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinSchedule.AppointmentEnteringEditModeEventArgs) Handles UltraTimelineView1.AppointmentEnteringEditMode
        e.Cancel = True
    End Sub

    Private Sub UltraTimelineView1_SelectedDateTimeRangeChanging(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinSchedule.SelectedDateTimeRangeChangingEventArgs) Handles UltraTimelineView1.SelectedDateTimeRangeChanging

    End Sub

    Private Sub frmDailyReport_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        InitLoad()
    End Sub

    Sub InitLoad()
        UltraCalendarInfo1.Owners.UnassignedOwner.Visible = False
        Dim dayInterval As DateTimeInterval = New Infragistics.Win.UltraWinSchedule.DateInterval()
        dayInterval.DateNavigationButtonVisibility = TimelineViewDateNavigationButtonVisibility.ShowOnFirstAndLastHeader
        Me.UltraTimelineView1.AdditionalIntervals.Add(dayInterval)

        LoadEmp()
        LoadAppointments()
        LoadAppointmentColor()
        SelectActiveDay()

    End Sub

    Sub LoadAppointmentColor()
        For Each app In UltraCalendarInfo1.Appointments
            Dim obj = appointmentLst.Where(Function(p) p.pkey = app.DataKey).FirstOrDefault
            If obj IsNot Nothing Then
                Dim eventName As String = obj.event_name
                app.Appearance.BackColor = GetEventColor(eventName)
            End If
        Next
    End Sub

    Sub LoadEmp()
        empList = Emp.GetAllEmployees().Where(Function(p) p.emp_name <> "SysAdmin").OrderBy(Function(p) p.positionList).ToList()
        For Each item In empList
            item.Tag = item.AccountFullName
        Next
        ddlEmp.DisplayMember = "Tag"
        ddlEmp.ValueMember = "emp_id"
        ddlEmp.DataSource = empList

        Me.UltraCalendarInfo1.DataBindingsForOwners.SetDataBinding(empList, Nothing)
        Me.UltraCalendarInfo1.DataBindingsForOwners.BindingContextControl = Me
        Me.UltraCalendarInfo1.DataBindingsForOwners.KeyMember = "emp_id"
        Me.UltraCalendarInfo1.DataBindingsForOwners.NameMember = "emp_name"
        Me.UltraCalendarInfo1.DataBindingsForOwners.EmailAddressMember = "email"
        Me.UltraCalendarInfo1.DataBindingsForOwners.VisibleMember = "Visible"

        UltraDataSource1.Rows.SetCount(empList.Count)
        For i As Integer = 0 To empList.Count - 1
            Dim dr = UltraGrid1.Rows(i)
            dr.Tag = empList(i)
            dr.Cells("emp_id").Value = empList(i).emp_id
            dr.Cells("emp_name").Value = empList(i).emp_name
            dr.Cells("position").Value = empList(i).positionList
            dr.Cells("item_count").Value = 0
            dr.Update()
        Next
    End Sub

    Sub LoadAppointments()
        appointmentLst = ScheduleFactory.GetAppointments(180)

        For Each app In appointmentLst '.Where(Function(p) drLst.Contains(p.emp_id)).ToList()
            app.Subject = String.Format("{0}({1})", app.emp_name, app.cust_name)
        Next
        ' DataSource & DataMember
        Me.UltraCalendarInfo1.DataBindingsForAppointments.SetDataBinding(appointmentLst, Nothing)
        Me.UltraCalendarInfo1.DataBindingsForAppointments.BindingContextControl = Me
        Me.UltraCalendarInfo1.DataBindingsForAppointments.SubjectMember = "Subject"
        Me.UltraCalendarInfo1.DataBindingsForAppointments.StartDateTimeMember = "StartDateTime"
        Me.UltraCalendarInfo1.DataBindingsForAppointments.EndDateTimeMember = "EndDateTime"
        Me.UltraCalendarInfo1.DataBindingsForAppointments.OwnerKeyMember = "emp_id"
        Me.UltraCalendarInfo1.DataBindingsForAppointments.DataKeyMember = "pkey"
    End Sub

    Private Sub UltraTimelineView1_MouseEnterElement(ByVal sender As Object, ByVal e As Infragistics.Win.UIElementEventArgs) Handles UltraTimelineView1.MouseEnterElement
        If e.Element.GetType() Is GetType(TimelineView.AppointmentUIElement) Then
            Dim p As New Point(e.Element.Rect.X, e.Element.Rect.Y)
            Dim app = UltraTimelineView1.AppointmentFromPoint(p)
            If app IsNot Nothing Then
                Dim appBindObj As appointmentB = app.BindingListObject

                Dim ToolTipInfo As UltraToolTipInfo = New UltraToolTipInfo(String.Empty, ToolTipImage.Info, "預約排程詳細資訊", DefaultableBoolean.True)
                ToolTipInfo.ToolTipTextStyle = ToolTipTextStyle.Raw
                'ToolTipInfo.Appearance.FontData.Name = "Lucida Console"
                ToolTipInfo.Appearance.FontData.SizeInPoints = 10

                ToolTipInfo.ToolTipText = GetAppointmentToolTip(appBindObj)


                UltraToolTipManager1.SetUltraToolTip(UltraTimelineView1, ToolTipInfo)

                UltraToolTipManager1.ShowToolTip(UltraTimelineView1)

            End If
        End If
    End Sub

    Private Sub UltraTimelineView1_MouseLeaveElement(ByVal sender As Object, ByVal e As Infragistics.Win.UIElementEventArgs) Handles UltraTimelineView1.MouseLeaveElement
        If e.Element.GetType() Is GetType(TimelineView.AppointmentUIElement) Then
            If UltraToolTipManager1.IsToolTipVisible(UltraTimelineView1) Then
                UltraToolTipManager1.HideToolTip()
                UltraToolTipManager1.SetUltraToolTip(UltraTimelineView1, Nothing)
            End If
        End If
    End Sub

    Private Sub UltraTimelineView1_AppointmentResizing(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinSchedule.AppointmentResizingEventArgs) Handles UltraTimelineView1.AppointmentResizing
        e.Cancel = True
    End Sub

    Private Sub UltraTimelineView1_SelectedAppointmentsDeleting(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinSchedule.SelectedAppointmentsDeletingEventArgs) Handles UltraTimelineView1.SelectedAppointmentsDeleting
        e.Cancel = True
    End Sub

    Private Sub UltraTimelineView1_AppointmentToolTipDisplaying(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinSchedule.AppointmentToolTipDisplayingEventArgs) Handles UltraTimelineView1.AppointmentToolTipDisplaying
        e.Cancel = True
    End Sub

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuClose"
                Me.Close()
        End Select
    End Sub

    Private Sub ddlEmp_SelectionChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlEmp.SelectionChanged
        If ddlEmp.SelectedIndex > -1 Then
            Dim emp_id As String = ddlEmp.Value
            Dim ownerIndex As Integer = Me.UltraCalendarInfo1.Owners.IndexOf(emp_id)
            If ownerIndex >= 0 Then
                Me.UltraTimelineView1.EnsureOwnerVisible(Me.UltraCalendarInfo1.Owners(ownerIndex), False, True)
            End If
            Dim dte = UltraCalendarInfo1.ActiveDay.Date
            ' Populate the Appointment ListView
            Dim lst = Me.UltraCalendarInfo1.Appointments.Cast(Of Appointment).Where(Function(p) p.Day.Date = dte AndAlso p.Owner.Key = emp_id).ToList()
            Me.lvAppointmentsPerOwner.Items.Clear()
            For Each appointment As Appointment In lst
                Dim item As New ListViewItem()
                item.Tag = appointment
                Dim pkey As Guid = appointment.DataKey
                Dim appObj = appointmentLst.Where(Function(p) p.pkey = pkey).FirstOrDefault
                If appObj IsNot Nothing Then
                    item.Text = String.Format("{0}-{1} 事件:{2}", appObj.StartDateTime.Value.ToString("HH:mm"), appObj.EndDateTime.Value.ToString("HH:mm"), appObj.event_name)
                Else
                    item.Text = appointment.Subject
                End If

                item.ToolTipText = String.Format("{0} - {1}", appointment.Start, appointment.[End])

                Me.lvAppointmentsPerOwner.Items.Add(item)
            Next


            For Each item In UltraCalendarInfo1.Owners
                If item.Key = emp_id Then
                    UltraTimelineView1.EnsureOwnerVisible(item)
                    Exit Sub
                End If
            Next
        Else
            lvAppointmentsPerOwner.Items.Clear()
        End If
    End Sub

    Private Sub lvAppointmentsPerOwner_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles lvAppointmentsPerOwner.SelectedIndexChanged
        Dim listView As ListView = DirectCast(sender, ListView)
        If listView.SelectedItems.Count = 0 Then
            Exit Sub
        End If

        Me.UltraTimelineView1.EnsureAppointmentVisible(DirectCast(listView.SelectedItems(0).Tag, Appointment))
    End Sub

    Sub SetDailyOwners()
        RefactDDLemp()
        Dim dteSelect = UltraCalendarInfo1.SelectedDateRanges
        Dim dtes = dteSelect(0).Days
        Dim lst = Me.UltraCalendarInfo1.Appointments.Cast(Of Appointment).Where(Function(p) dtes.Contains(p.Day)).ToList()
        Dim emp_id As String = ""
        Dim idx As Integer = -1
        Dim currentPos As Integer = 0
        UltraGrid1.Selected.Rows.Clear()
        For Each dr As UltraGridRow In UltraGrid1.Rows
            emp_id = dr.Cells("emp_id").Value
            Dim qry = lst.Where(Function(p) p.OwnerKey = emp_id).ToList()
            dr.Cells("item_count").Value = qry.Count
            If qry.Count > 0 Then
                dr.Selected = True
            End If
            If idx = -1 AndAlso qry.Count > 0 Then
                idx = currentPos
            End If
            currentPos += 1
        Next

        If idx > -1 Then
            UltraGrid1.Rows(idx).Activated = True
            UltraGrid1.ActiveRowScrollRegion.ScrollRowIntoView(UltraGrid1.Rows(idx))
        End If
    End Sub

    Sub RefactDDLemp()
        Dim dte As Date = UltraCalendarInfo1.ActiveDay.Date
        Dim lst = Me.UltraCalendarInfo1.Appointments.Cast(Of Appointment).Where(Function(p) p.Day.Date = dte).ToList()
        For Each item In ddlEmp.Items
            Dim emp As empp010 = item.ListObject
            Dim appList = lst.Where(Function(p) p.OwnerKey = emp.emp_id).ToList()
            emp.Tag = String.Format("{0}[{1}]", emp.AccountFullName, appList.Count)
        Next
    End Sub

    Private Sub UltraTimelineView1_DateNavigationButtonClicked(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinSchedule.DateNavigationButtonClickedEventArgs) Handles UltraTimelineView1.DateNavigationButtonClicked
        Select Case e.NavigationDirection
            Case DateNavigationDirection.Backward
                Dim dte As Date = e.DateTimeRange.StartDateTime.Date.AddDays(-1)
                UltraCalendarInfo1.ActiveDay = UltraCalendarInfo1.GetDay(dte, True)
            Case DateNavigationDirection.Forward
                Dim dte As Date = e.DateTimeRange.StartDateTime.Date.AddDays(1)
                UltraCalendarInfo1.ActiveDay = UltraCalendarInfo1.GetDay(dte, True)
        End Select
        SelectActiveDay()
    End Sub

    Private Sub SelectActiveDay()
        Me.UltraCalendarInfo1.SelectedDateRanges.Clear()
        Dim _date As DateTime = IIf(Not Me.UltraCalendarInfo1.ActiveDay Is Nothing, Me.UltraCalendarInfo1.ActiveDay.Date, DateTime.Today)
        Me.UltraCalendarInfo1.SelectedDateRanges.Add(_date, 0)
    End Sub

    Private Sub UltraGrid1_AfterSelectChange(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles UltraGrid1.AfterSelectChange
        If UltraGrid1.Selected.Rows.Count > 0 Then
            'Dim emp_id As String = ""
            'For Each item In UltraCalendarInfo1.Owners
            '    emp_id = item.Key
            '    item.Visible = UltraGrid1.Selected.Rows.Cast(Of UltraGridRow).Where(Function(p) p.Cells("emp_id").Value = emp_id).Any
            'Next

            Dim emp_ids = UltraGrid1.Selected.Rows.Cast(Of UltraGridRow).Select(Function(p) Trim(p.Cells("emp_id").Value & "")).ToList()

            Dim ownerIndex As Integer = Me.UltraCalendarInfo1.Owners.IndexOf(emp_ids(0))
            If ownerIndex >= 0 Then
                Me.UltraTimelineView1.EnsureOwnerVisible(Me.UltraCalendarInfo1.Owners(ownerIndex), False, True)
            End If
            Dim dtes = UltraCalendarInfo1.SelectedDateRanges

            Dim lst = Me.UltraCalendarInfo1.Appointments.Cast(Of Appointment).Where(Function(p) dtes(0).Days.Contains(p.Day) AndAlso emp_ids.Contains(p.Owner.Key)).ToList().OrderBy(Function(p) p.StartDateTime).OrderBy(Function(p) p.OwnerKey).ToList()


            Me.lvAppointmentsPerOwner.Items.Clear()
            dsAppointments.Rows.Clear()
            dsAppointments.Rows.SetCount(lst.Count)
            For i As Integer = 0 To lst.Count - 1
                Dim dr = grdAppointments.Rows(i)
                dr.Tag = lst(i)
                Dim pkey As Guid = lst(i).DataKey
                Dim appObj = appointmentLst.Where(Function(p) p.pkey = pkey).FirstOrDefault
                If appObj IsNot Nothing Then
                    dr.Cells("emp_id").Value = appObj.emp_id
                    dr.Cells("emp_name").Value = appObj.emp_name
                    dr.Cells("event_date").Value = appObj.StartDateTime.Value.ToString("yyyy/MM/dd")
                    dr.Cells("startdatetime").Value = appObj.StartDateTime.Value.ToString("HH:mm")
                    dr.Cells("enddatetime").Value = appObj.EndDateTime.Value.ToString("HH:mm")
                    dr.Cells("cust_name").Value = appobj.cust_name 
                    dr.Cells("event_name").Value = appObj.event_name
                    dr.Cells("facility_occupied").Value = IIf(appObj.facility_id.HasValue, "是", "否")
                    dr.Update()
                End If
            Next
        Else
            dsAppointments.Rows.Clear()
            
        End If
    End Sub

    Private Sub UltraCalendarInfo1_AfterSelectedDateRangeChange(ByVal sender As Object, ByVal e As System.EventArgs) Handles UltraCalendarInfo1.AfterSelectedDateRangeChange
        SetDailyOwners()
    End Sub

    Private Sub UltraSplitter2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub grdAppointments_AfterSelectChange(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdAppointments.AfterSelectChange
        If grdAppointments.Selected.Rows.Count > 0 Then
            Me.UltraTimelineView1.EnsureAppointmentVisible(DirectCast(grdAppointments.Selected.Rows(0).Tag, Appointment))
        End If
    End Sub
End Class