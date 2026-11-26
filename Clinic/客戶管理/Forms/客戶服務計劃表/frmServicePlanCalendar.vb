Imports Infragistics.Win.UltraWinSchedule

Public Class frmServicePlanCalendar
    Public Property MinCustomerCount As Integer = 8
    Public Property WksAfterToday As Integer = 1
    Public Property MonsBeforeToday As Integer = 1
    Public Property EmpObj As empp010

    Private Sub frmServicePlanCalendar_Load(sender As Object, e As EventArgs) Handles Me.Load
        initiload()
    End Sub

    Sub initiload()
        'For Each item In UltraCalendarLook1.DaysOfMonthLook
        '    item.Appearance.BackColor = Drawing.Color.Yellow

        'Next

        SetAppointmentBindings()
    End Sub

    Public Property ServicePlanList As List(Of CustomerServicePlan)

    Private Sub SetAppointmentBindings()
        ' DataSource & DataMember
        Me.UltraCalendarInfo1.Owners.Add(EmpObj.emp_id, EmpObj.emp_name)
        Dim cloneList As New List(Of CustomerServicePlan)
        For Each item In ServicePlanList
            Dim cloneObj = Factory.CopyClass(Of CustomerServicePlan)(item)
            cloneList.Add(cloneObj)
        Next

        Dim dateAfterToday As Date = DateTime.Today.AddDays(WksAfterToday * 7)
        Dim dateBeforeToday As Date = DateTime.Today.AddMonths(-MonsBeforeToday)
        Dim tDate As Date = dateBeforeToday
        While tDate <= dateAfterToday
            If tDate.DayOfWeek = System.DayOfWeek.Sunday Then
                tDate = tDate.AddDays(1)
                Continue While
            End If

            If Not ServicePlanList.Where(Function(p) p.ServiceDate = tDate).Any Then
                Dim inst As New CustomerServicePlan
                With inst
                    .pkey = Guid.NewGuid
                    .ServiceDate = tDate
                    .ServiceDateTime = tDate
                    .ServicePurpose = "未預約"
                    .CustName = ""
                    .CustID = ""
                    .EmpID = EmpObj.emp_id
                    .EmpName = EmpObj.emp_name
                End With
                cloneList.Add(inst)
            End If

            tDate = tDate.AddDays(1)
        End While

        Me.UltraCalendarInfo1.DataBindingsForAppointments.SetDataBinding(cloneList, Nothing)
        Me.UltraCalendarInfo1.DataBindingsForAppointments.BindingContextControl = Me
        Me.UltraCalendarInfo1.DataBindingsForAppointments.SubjectMember = "ServicePurpose"
        Me.UltraCalendarInfo1.DataBindingsForAppointments.StartDateTimeMember = "ServiceDateTime"
        Me.UltraCalendarInfo1.DataBindingsForAppointments.EndDateTimeMember = "ServiceDateTimeEnd"
        Me.UltraCalendarInfo1.DataBindingsForAppointments.OwnerKeyMember = "EmpID"
        Me.UltraCalendarInfo1.DataBindingsForAppointments.DataKeyMember = "pkey"

        For Each app In UltraCalendarInfo1.Appointments
            Dim d = app.Day.Date
            Dim customerCount = ServicePlanList.Where(Function(p) p.ServiceDate = d).Select(Function(p) p.CustID).Distinct().Count
            If customerCount < MinCustomerCount OrElse app.Subject = "未預約" Then
                app.Appearance.BackColor = Drawing.Color.Yellow
                app.Day.Selected = True
            End If

            If app.Owner.IsUnassigned Then
                app.Owner.Key = app.OwnerKey
            End If
        Next

        For Each item As Owner In UltraCalendarInfo1.Owners
            item.Visible = True
            If (Not Me.UltraMonthViewSingle1.IsOwnerInView(item)) Then
                Me.UltraMonthViewSingle1.EnsureOwnerInView(item, True)
            End If
        Next

        UltraMonthViewSingle1.Refresh()
        UltraMonthViewSingle1.Update()
    End Sub

    Private Sub UltraMonthViewMulti1_BindingContextChanged(sender As Object, e As EventArgs) Handles UltraMonthViewMulti1.BindingContextChanged

    End Sub

    Private Sub UltraMonthViewMulti1_DoubleClick(sender As Object, e As EventArgs) Handles UltraMonthViewMulti1.DoubleClick
        Dim d As Day = UltraMonthViewMulti1.GetDayFromPoint(CType(e, MouseEventArgs).Location)
        If d IsNot Nothing Then
            SelectedDate = d.Date
            DialogResult = DialogResult.OK
            Me.Close()
        End If
    End Sub

    Public Property SelectedDate As Date?
    Private Sub UltraMonthViewSingle1_DoubleClick(sender As Object, e As EventArgs) Handles UltraMonthViewSingle1.DoubleClick
        Dim d As Day = UltraMonthViewSingle1.GetDayFromPoint(CType(e, MouseEventArgs).Location)
        If d IsNot Nothing Then
            SelectedDate = d.Date
            DialogResult = DialogResult.OK
            Me.Close()
        End If
    End Sub

    Private Sub frmServicePlanCalendar_KeyUp(sender As Object, e As KeyEventArgs) Handles MyBase.KeyUp
        Select Case e.KeyCode
            Case Keys.Escape
                Me.DialogResult = DialogResult.Cancel
                Me.Close()
        End Select
    End Sub

    Private Sub UltraMonthViewSingle1_Paint(sender As Object, e As PaintEventArgs) Handles UltraMonthViewSingle1.Paint

    End Sub

    Private Sub UltraMonthViewSingle1_AfterPerformAction(sender As Object, e As AfterMonthViewSinglePerformActionEventArgs) Handles UltraMonthViewSingle1.AfterPerformAction

    End Sub

    Private Sub UltraMonthViewSingle1_BindingContextChanged(sender As Object, e As EventArgs) Handles UltraMonthViewSingle1.BindingContextChanged

    End Sub

    Private Sub UltraMonthViewSingle1_RegionChanged(sender As Object, e As EventArgs) Handles UltraMonthViewSingle1.RegionChanged

    End Sub
End Class