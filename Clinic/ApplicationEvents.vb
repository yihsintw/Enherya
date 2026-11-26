Imports Microsoft.VisualBasic.ApplicationServices

Namespace My

    ' The following events are available for MyApplication:
    ' 
    ' Startup: Raised when the application starts, before the startup form is created.
    ' Shutdown: Raised after all application forms are closed.  This event is not raised if the application terminates abnormally.
    ' UnhandledException: Raised if the application encounters an unhandled exception.
    ' StartupNextInstance: Raised when launching a single-instance application and the application is already active. 
    ' NetworkAvailabilityChanged: Raised when the network connection is connected or disconnected.
    Partial Friend Class MyApplication

        Private Sub MyApplication_NetworkAvailabilityChanged(sender As Object, e As Devices.NetworkAvailableEventArgs) Handles Me.NetworkAvailabilityChanged
            If e.IsNetworkAvailable Then
                Factory.ShowBalloonTip("恢復網路連線")
            Else
                Factory.ShowBalloonTip("網路連線中斷", "警告:網路中斷")
            End If

        End Sub

        Private Sub MyApplication_Shutdown(sender As Object, e As EventArgs) Handles Me.Shutdown
            If CurrentUser.instance.LoginInfo IsNot Nothing Then
                CurrentUser.instance.LogOut()
            End If
        End Sub

        Private Sub MyApplication_Startup(ByVal sender As Object, ByVal e As Microsoft.VisualBasic.ApplicationServices.StartupEventArgs) Handles Me.Startup
            'BeautyBase.Factory.IdleTimer = New Timer
            'BeautyBase.Factory.IdleTimer.Interval = 5000
            InitializeIdleTimer()
        End Sub

        Sub InitializeIdleTimer()
            BeautyBase.Factory.IdleTimer = New Timer()
            AddHandler BeautyBase.Factory.IdleTimer.Tick, AddressOf On_IdleTimer_Tick

            BeautyBase.Factory.IdleTimer.Interval = 1000
        End Sub

        Sub On_IdleTimer_Tick(sender As Object, e As EventArgs)
            Dim lastActiveTime = BeautyBase.Factory.LastActiveTime
            Dim localTime = DateTime.Now
            Dim currentStamp = localTime
            Dim totalSeconds As Integer = currentStamp.Subtract(lastActiveTime).TotalSeconds
            Dim defaultIdleTimeout As Integer = BeautyBase.Factory.IdleTimeoutInterval
            Dim idleTimeoutEnabled = BeautyBase.Factory.IdleTimeoutEnabled
            If idleTimeoutEnabled AndAlso Not Factory.ExcludeAutoLogout Then
                If totalSeconds >= defaultIdleTimeout Then
                    BeautyBase.Factory.IdleTimer.Stop()
                    Dim frm As New frmIdleTimeoutWarning()
                    If frm.ShowDialog() = DialogResult.OK Then
                        BeautyBase.Factory.ResetIdleTime()
                        BeautyBase.Factory.IdleTimer.Start()
                    Else
                        My.Forms.main.mnuLogout.PerformClick()
                    End If
                End If
            End If
            My.Forms.main.UpdateAppTitle()
        End Sub

        Private Sub MyApplication_UnhandledException(sender As Object, e As ApplicationServices.UnhandledExceptionEventArgs) Handles Me.UnhandledException
            My.Forms.frmLoadingData.Hide()
            'MessageBox.Show("例外錯誤訊息:" & e.Exception.Message & vbCrLf & vbCrLf & "程式追蹤:" & e.Exception.StackTrace, "未處理例外", MessageBoxButtons.OK)
            e.ExitApplication = False
        End Sub


    End Class

End Namespace

