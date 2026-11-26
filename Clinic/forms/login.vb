Imports BeautyBase.Factory
Imports BeautyBase
Imports Infragistics.Win.AppStyling
Imports System.Deployment.Application
Imports System.ComponentModel

Public Class login

    Sub Localizattion()
        'UltraLabel1.Text = RM.GetString("LoginName")

    End Sub
    Private Sub login_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Localizattion()
        txtUserName.Focus()
        Try
            lblConnStr.Text = String.Format("連線主機: {0}", Factory.GetCurrentConnectionServerName())
            Dim ver As String = ""
            If Deployment.Application.ApplicationDeployment.IsNetworkDeployed Then
                ver = String.Format(" [ver.{0}]", Deployment.Application.ApplicationDeployment.CurrentDeployment.CurrentVersion.ToString())
                SysInfo.ApplicationVersion = Deployment.Application.ApplicationDeployment.CurrentDeployment.CurrentVersion.ToString()
            Else
                ver = String.Format(" [ver.{0}]", My.Application.Info.Version.ToString())
                SysInfo.ApplicationVersion = My.Application.Info.Version.ToString()
            End If

            Me.Text = String.Format("{0} 登入系統", SysInfo.ProductName)
            lblVer.Text = ver

            If Not Deployment.Application.ApplicationDeployment.IsNetworkDeployed Then
                txtUserName.Text = "liny"
                txtPass.Text = "Pass12345"
                'btnLogin.PerformClick()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "系統訊息")
        End Try

        'MessageBox.Show(Threading.Thread.CurrentThread.CurrentCulture.Name)
        'UNCTest()
    End Sub

    Sub UNCTest()
        Dim impersonate As New AliasAccount("liny", "Yh09121101")
        impersonate.BeginImpersonation()
        Dim path As String = "\\YL2012\External Drive\Tools\wrar380.exe"
        If My.Computer.FileSystem.FileExists(path) Then
            Dim aa As String = ""
        Else
            Dim aa As String = ""
        End If
        impersonate.EndImpersonation()
    End Sub
    Private Sub btnExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExit.Click
        'MessageBox.Show(My.Resources.Language.ExitMessage)
        DialogResult = Windows.Forms.DialogResult.Cancel
        'Application.Exit()
    End Sub

    Dim pb As New frmLoadingData
    Private Sub btnLogin_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLogin.Click
        Dim strUserName As String = txtUserName.Text
        Dim strPass As String = txtPass.Text
        If String.IsNullOrEmpty(strUserName) Then
            MessageBox.Show("登入帳號不可空白", MessageInfo.SysWarning)
            Exit Sub
        ElseIf String.IsNullOrEmpty(strPass) Then
            MessageBox.Show("密碼不可空白", MessageInfo.SysWarning)
            Exit Sub
        ElseIf Not Factory.ConnStr.Contains("localhost") AndAlso Not My.Computer.Network.IsAvailable Then
            MessageBox.Show("無可用網路連線", "系統警告", MessageBoxButtons.OK)
            Exit Sub
        End If

        pb.ShowLoadingBar("驗證登入帳號中 ...")
        Dim dic As New Dictionary(Of String, Object)
        dic.Add("user", strUserName)
        dic.Add("pass", strPass)
        If Not bwLogin.IsBusy Then
            bwLogin.RunWorkerAsync(dic)
        End If

    End Sub

    Private Sub btnChangeServer_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnChangeServer.Click
        Dim frm As New frmChangeServer
        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            lblConnStr.Text = String.Format("連線主機: {0}", Factory.GetCurrentConnectionServerName())
        End If
        'Factory.UpdateConfig("192.168.1.77\sqlexpress")
    End Sub

    Private Sub UltraButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim frm As New frmCommViewer()
        frm.Show()
    End Sub

    Private Sub bwLogin_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLogin.DoWork
        Dim dic As Dictionary(Of String, Object) = e.Argument
        Dim strUserName As String = dic("user")
        Dim strPass As String = dic("pass")

        Dim rs  = CurrentUser.instance.Login(strUserName, strPass)
        If rs.IsSuccess Then
            BeautyBase.Factory.LoadIdleTimeoutSettings()
        End If
        e.Result = rs 
    End Sub

    Private Sub bwLogin_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLogin.RunWorkerCompleted
        Dim rs As ReturnStatus = e.Result
        pb.Hide()
        If Not rs.IsSuccess Then
            MessageBox.Show(rs.message, MessageInfo.SysWarning)
            Exit Sub
        Else
            DialogResult = Windows.Forms.DialogResult.OK
        End If
    End Sub

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub

    Private Sub UltraButton2_Click(sender As Object, e As EventArgs) Handles UltraButton2.Click
        CI = New Globalization.CultureInfo("zh-tw")
        Threading.Thread.CurrentThread.CurrentUICulture = CI
    End Sub

    Private Sub btnLocalized_Click(sender As Object, e As EventArgs)
        Dim msg As String = My.Resources.Language.ConfirmLocalized.Replace("vbcrlf", vbCrLf)
        'Dim lang As String = cboLanguage.Value
        'If MessageBox.Show(msg, My.Resources.Language.SystemInfo, MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.OK Then
        '    My.Settings.Language = lang
        '    My.Settings.Save()
        '    Application.Restart()

        'End If
    End Sub

    Private Sub UltraButton1_Click_1(sender As Object, e As EventArgs) Handles UltraButton1.Click
        Me.TopMost = False
        Dim frm As New PhotoMain
        frm.ShowDialog()
    End Sub

    Private Sub UltraLabel2_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub cboLanguage_ValueChanged(sender As Object, e As EventArgs)

    End Sub
End Class