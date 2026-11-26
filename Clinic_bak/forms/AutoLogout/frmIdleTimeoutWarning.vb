Public Class frmIdleTimeoutWarning
    Dim WithEvents tm As New Timer
    Dim _logoutInterval As Integer = 30
    Dim EndTime As DateTime
    Private Sub frmIdleTimeoutWarning_Load(sender As Object, e As EventArgs) Handles Me.Load
        InitLoad()
    End Sub

    Sub InitLoad()
        Dim idleTimeoutInterval As Integer = Math.Floor(BeautyBase.Factory.IdleTimeoutInterval / 60)
        Dim svrDate = DateTime.Now ' Factory.ServerDateTime
        lblMessage.Text = String.Format("由於系統閒置未使用己超過 {0} 分鐘。系統將於 {1} 秒後自動登出。" & vbCrLf & "(按任一鍵繼續使用系統)", idleTimeoutInterval, _logoutInterval)
        EndTime = svrDate.AddSeconds(_logoutInterval)
        tm.Interval = 1000
        tm.Start()
    End Sub

    Private Sub tm_Tick(sender As Object, e As EventArgs) Handles tm.Tick
        Dim svrDate = DateTime.Now ' Factory.ServerDateTime
        Dim timeLeft = Math.Floor(EndTime.Subtract(svrDate).TotalSeconds)
        If EndTime < svrDate Then
            Me.DialogResult = DialogResult.No
            Exit Sub
        End If
        btnLogout.Text = String.Format("自動登出-{0}s", timeLeft)

        'lblMessage.Text = String.Format("由於使用者閒置未使用己超過指定時間。系統將於 {0} 秒後自動登出。" & vbcrlf & "按任一繼續使用系統。", timeLeft)
    End Sub

    Private Sub btnContinue_Click(sender As Object, e As EventArgs) Handles btnContinue.Click
        Me.DialogResult = DialogResult.OK
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        Me.DialogResult = DialogResult.No
    End Sub

    Private Sub frmIdleTimeoutWarning_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        Me.DialogResult = DialogResult.OK
    End Sub

    Private Sub frmIdleTimeoutWarning_MouseMove(sender As Object, e As MouseEventArgs) Handles Me.MouseMove
        Me.DialogResult = DialogResult.OK
    End Sub
End Class