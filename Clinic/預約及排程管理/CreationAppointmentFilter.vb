Imports Infragistics.Win
Imports Infragistics.Win.UltraWinSchedule
Imports System.Globalization
Imports System.Text

<Flags()> _
Public Enum AppointmentTextDisplayStyle
    Auto
    Subject
    Description
    Location
    Time
End Enum

Public Enum enuViewType
    MonthView
    DayView
End Enum
Public Class CreationAppointmentFilter
    Implements IUIElementCreationFilter

    Public ultraDayView As UltraDayView = Nothing
    Public ultraMonthView As UltraMonthViewSingle = Nothing
    Dim viewType As enuViewType = enuViewType.MonthView
    Dim _displayStyle As AppointmentTextDisplayStyle = AppointmentTextDisplayStyle.Time

#Region "Properties"
    Public Property DisplayStyle() As AppointmentTextDisplayStyle
        Get
            Return _displayStyle
        End Get
        Set(ByVal value As AppointmentTextDisplayStyle)
            'If value <> _displayStyle Then
            _displayStyle = value
            Select Case viewType
                Case enuViewType.DayView
                    If ultraDayView.UIElement IsNot Nothing Then
                        ultraDayView.UIElement.DirtyChildElements(True)
                    End If
                Case enuViewType.MonthView
                    If ultraMonthView.UIElement IsNot Nothing Then
                        ultraMonthView.UIElement.DirtyChildElements(True)
                    End If
            End Select
            'End If
        End Set
    End Property


    Public Shared ReadOnly Property TimeFormatString() As String
        Get

            Dim timeFormat As String = CultureInfo.CurrentCulture.DateTimeFormat.LongTimePattern
            timeFormat = timeFormat.Replace(":s", String.Empty)
            timeFormat = timeFormat.Replace("s", String.Empty)
            Return timeFormat
        End Get
    End Property
#End Region

    Sub New(ByVal ultraDayView As UltraDayView, ByVal displayStyle As AppointmentTextDisplayStyle)
        Me.ultraDayView = ultraDayView
        Me.DisplayStyle = displayStyle
        viewType = enuViewType.DayView
    End Sub

    Sub New(ByVal ultraMonthView As UltraMonthViewSingle, ByVal displayStyle As AppointmentTextDisplayStyle)
        Me.ultraMonthView = ultraMonthView
        Me.DisplayStyle = displayStyle
        viewType = enuViewType.MonthView
    End Sub

    Public Sub AfterCreateChildElements(ByVal parent As Infragistics.Win.UIElement) Implements Infragistics.Win.IUIElementCreationFilter.AfterCreateChildElements
        Dim appointment As Appointment = Nothing
        Dim textElement As TextUIElement = Nothing
        If DisplayStyle <> AppointmentTextDisplayStyle.Auto _
     AndAlso TypeOf (parent) Is TextUIElement _
     AndAlso parent.GetAncestor(GetType(DayView.AppointmentUIElement)) IsNot Nothing Then

            Dim appointmentElement As MonthViewSingle.AppointmentUIElement = parent.GetAncestor(GetType(MonthViewSingle.AppointmentUIElement))
            appointment = IIf(appointmentElement IsNot Nothing, appointmentElement.GetContext(GetType(Appointment)), Nothing)
            textElement = appointmentElement.GetDescendant(GetType(TextUIElement))
        ElseIf DisplayStyle <> AppointmentTextDisplayStyle.Auto _
 AndAlso TypeOf (parent) Is TextUIElement _
 AndAlso parent.GetAncestor(GetType(MonthViewSingle.AppointmentUIElement)) IsNot Nothing Then

            Dim appointmentElement As MonthViewSingle.AppointmentUIElement = parent.GetAncestor(GetType(MonthViewSingle.AppointmentUIElement))
            appointment = IIf(appointmentElement IsNot Nothing, appointmentElement.GetContext(GetType(Appointment)), Nothing)
            textElement = appointmentElement.GetDescendant(GetType(TextUIElement))

        End If


        If appointment IsNot Nothing Then
            'Dim displayStyle As AppointmentTextDisplayStyle = displayStyle
            Dim displaySubject As Boolean = (displayStyle And AppointmentTextDisplayStyle.Subject) = AppointmentTextDisplayStyle.Subject
            Dim displayDescription As Boolean = (displayStyle And AppointmentTextDisplayStyle.Description) = AppointmentTextDisplayStyle.Description
            Dim displayLocation As Boolean = (displayStyle & AppointmentTextDisplayStyle.Location) = AppointmentTextDisplayStyle.Location
            Dim displayTime As Boolean = (displayStyle And AppointmentTextDisplayStyle.Time) = AppointmentTextDisplayStyle.Time

            Dim sb As New StringBuilder()

            'Select Case displayStyle
            '    Case AppointmentTextDisplayStyle.Description
            '    Case Else
            '        sb.Append(appointment.Subject)
            'End Select
            If displayTime Then
                Dim startTime As DateTime = appointment.StartDateTime
                Dim endTime As DateTime = appointment.EndDateTime
                Dim timeFormat As String = CreationAppointmentFilter.TimeFormatString
                sb.Append(startTime.ToString(timeFormat))
                sb.Append(" - ")
                sb.Append(endTime.ToString(timeFormat))
            End If

            If displaySubject Then
                If sb.ToString().Length > 0 Then sb.Append(" ")
                sb.Append(appointment.Subject)
            End If

            If displayLocation Then
                If (sb.ToString().Length > 0) Then sb.Append(" ")
                sb.Append("(")
                sb.Append(appointment.Location)
                sb.Append(")")
            End If

            If displayDescription Then
                If sb.ToString().Length > 0 Then sb.Append(Environment.NewLine)
                sb.Append(appointment.Description)
            End If

            textElement.Text = sb.ToString()

        End If
    End Sub

    Public Function BeforeCreateChildElements(ByVal parent As Infragistics.Win.UIElement) As Boolean Implements Infragistics.Win.IUIElementCreationFilter.BeforeCreateChildElements
        Return False
    End Function
End Class
