Imports Infragistics.Win.UltraWinSchedule
Imports BeautyBase
Imports BeautyDAL


Public Class frmCheckOut

    Private _appb As appointmentB
    Public Property appB() As appointmentB
        Get
            Return _appb
        End Get
        Set(ByVal value As appointmentB)
            _appb = value
        End Set
    End Property

    Private _app As Appointment
    Public Property app() As Appointment
        Get
            Return _app
        End Get
        Set(ByVal value As Appointment)
            _app = value
        End Set
    End Property

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuCancel"
                lblCheckOut.Tag = Nothing
                lblCheckOut.Text = ""
                CancelCheckOut()
                Me.DialogResult = Windows.Forms.DialogResult.OK
            Case "mnuClose"
                Me.DialogResult = Windows.Forms.DialogResult.Cancel
            Case "mnuCheckOut"
                Dim svrDateTime = Factory.ServerDateTime
                lblCheckOut.Text = svrDateTime.ToString("yyyy/MM/dd tt hh:mm")
                lblCheckOut.Tag = svrDateTime
                UpdateCheckOut()
                Me.DialogResult = Windows.Forms.DialogResult.OK
        End Select
    End Sub

    Private Sub frmCheckOut_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        InitLoad()
    End Sub

    Sub InitLoad()
        If app IsNot Nothing Then
            If app.Tag IsNot Nothing Then
                Dim appB As appointmentB = app.Tag
                If appB.CheckOutDateTime.HasValue Then
                    lblCheckOut.Text = appB.CheckOutDateTime.Value.ToString("yyyy/MM/dd tt hh:mm")
                Else
                    lblCheckOut.Text = ""
                End If
            End If
        End If
    End Sub
    Sub CancelCheckOut()
        appB.CheckOut = False
        appB.CheckOutDateTime = Nothing
        app.Appearance.FontData.Bold = Infragistics.Win.DefaultableBoolean.False
        ScheduleFactory.UpdateCheckStatus(appB)
        Me.DialogResult = Windows.Forms.DialogResult.OK
    End Sub

    Sub UpdateCheckOut()
        appB.CheckOut = True
        appB.CheckOutDateTime = lblCheckOut.Tag
        app.Appearance.FontData.Bold = Infragistics.Win.DefaultableBoolean.True
        ScheduleFactory.UpdateCheckStatus(appB)
        Me.DialogResult = Windows.Forms.DialogResult.OK
    End Sub

    Private Sub btnOK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnOK.Click
        UpdateCheckOut()
    End Sub

    Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        CancelCheckOut()
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.DialogResult = Windows.Forms.DialogResult.Cancel
    End Sub
End Class