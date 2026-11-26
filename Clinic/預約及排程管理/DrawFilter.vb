Imports Infragistics.Win
Imports BeautyDAL

Public Class DrawFilter
    Implements IUIElementDrawFilter

    Public Function DrawElement(ByVal drawPhase As Infragistics.Win.DrawPhase, ByRef drawParams As Infragistics.Win.UIElementDrawParams) As Boolean Implements Infragistics.Win.IUIElementDrawFilter.DrawElement

        If drawParams.Element.GetType() Is GetType(Infragistics.Win.UltraWinSchedule.MonthViewSingle.AppointmentUIElement) Then
            Dim appointment As Infragistics.Win.UltraWinSchedule.Appointment = drawParams.Element.GetContext(GetType(Infragistics.Win.UltraWinSchedule.Appointment))
            Dim app As appointmentB = appointment.BindingListObject
            If app IsNot Nothing Then
                Dim eventName As String = app.event_name
                Select Case eventName
                    Case "療程"
                        drawParams.AppearanceData.BackColor = Color.FromArgb(255, 255, 0, 0)
                    Case "回診"
                        drawParams.AppearanceData.BackColor = Color.FromArgb(255, 0, 255, 0)
                    Case "諮詢"
                        drawParams.AppearanceData.BackColor = Color.FromArgb(255, 255, 0, 255)
                    Case "客訴"
                        drawParams.AppearanceData.BackColor = Color.FromArgb(255, 0, 255, 255)
                    Case Else
                        drawParams.AppearanceData.BackColor = Color.FromArgb(255, 255, 0, 0)
                End Select
                drawParams.AppearanceData.BackColor2 = Color.Gray
                drawParams.AppearanceData.BackGradientStyle = GradientStyle.BackwardDiagonal

            End If
            Return True
        Else
            Return False
        End If
    End Function

    Public Function GetPhasesToFilter(ByRef drawParams As Infragistics.Win.UIElementDrawParams) As Infragistics.Win.DrawPhase Implements Infragistics.Win.IUIElementDrawFilter.GetPhasesToFilter
        If drawParams.Element.GetType() Is GetType(Infragistics.Win.UltraWinSchedule.MonthViewSingle.AppointmentUIElement) Then
            Return DrawPhase.BeforeDrawBackColor
        Else
            Return DrawPhase.None
        End If
    End Function
End Class
