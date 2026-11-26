Imports BeautyBase
Imports Infragistics.Win.AppStyling

Public Class frm生日提醒選項

    Private _SelectedForm As String
    Public Property SelectedForm() As String
        Get
            Return _SelectedForm
        End Get
        Set(ByVal value As String)
            _SelectedForm = value
        End Set
    End Property

    Private Sub home_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim svrDate = Factory.ServerDateTime
        btnCustRemindD.Text = String.Format("當天 - {0}", svrDate.ToString("MM月dd日"))
        Dim d7 = svrDate.AddDays(7)
        btnCustRemindD7.Text = String.Format("7 天後 - {0}", d7.ToString("MM月dd日"))

    End Sub

    Private Sub btnEmpAccMaintain_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim EmpAccount As New EmpAccountMaintain
        EmpAccount.MdiParent = Me.MdiParent
        EmpAccount.Show()
        Me.Close()
    End Sub

    Private Sub btnLogOut_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        My.Forms.main.mnuLogout.PerformClick()
    End Sub

    Private Sub btnAdvanceTools_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        For Each item In My.Forms.main.MdiChildren
            item.Close()
        Next
        My.Forms.frmAdvanceSetting.MdiParent = My.Forms.main
        My.Forms.frmAdvanceSetting.Show()
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub btnExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Application.Exit()
    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim frm As New SystemSetting
        frm.ShowDialog()
    End Sub

    Private Sub btnCustomerService_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        For Each item In My.Forms.main.MdiChildren
            item.Close()
        Next
        My.Forms.CustomerService.MdiParent = My.Forms.main
        My.Forms.CustomerService.Show()
    End Sub

    Private Sub btnStart_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'Dim frm As FeatureBrowser.UI.MainForm = FeatureBrowser.UI.MainForm.ShowMain()
        'AddHandler frm.OpenAppCode, AddressOf My.Forms.main.OnOpenAppCode
        'AddHandler frm.FormClosed, AddressOf My.Forms.main.OnFeatureBrowserFormClosed
        'NavigateToForm(frm)
    End Sub

    'Sub OnOpenAppCode(ByVal sender As FeatureBrowser.UI.MainForm, ByVal e As FeatureBrowser.UI.OpenAppCodeEventArgs)
    '    If e.OpenSampleAs = UI.OpenSampleAs.AppCode Then
    '        Dim appCode As String = e.Sample.AppCode & ""
    '        If Not String.IsNullOrEmpty(appCode) Then
    '            StyleManager.Reset()

    '            Select Case appCode
    '                Case "PrePage"
    '                    My.Forms.main.BackToMain()
    '                Case "LogOut"
    '                    My.Forms.main.mnuLogout.PerformClick()
    '                Case "Exit"
    '                    Application.Exit()
    '                Case Else
    '                    main.OpenApp(appCode)
    '            End Select
    '        End If
    '    End If
    'End Sub

    Private Sub btnManagement_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        NavigateToForm(My.Forms.home)
    End Sub

    Private Sub UltraButton2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim appCode As String = "sysmenu"
        If Not Emp.Permission(appCode, Emp.enuPermissionType.enable_access, True) Then
            Exit Sub 
        End If
        NavigateToForm(My.Forms.SysMenu)
    End Sub

    'Private Sub UltraButton5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
    '    MenuType = enuMenuType.Type2
    '    Dim frm As FeatureBrowser.UI.MainForm = FeatureBrowser.UI.MainForm.ShowMain()
    '    AddHandler frm.OpenAppCode, AddressOf My.Forms.main.OnOpenAppCode
    '    AddHandler frm.FormClosed, AddressOf My.Forms.main.OnFeatureBrowserFormClosed
    '    NavigateToForm(frm)
    'End Sub

    Private Sub UltraButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        MenuType = enuMenuType.Type1
        'My.Forms.MainMenu.Tag = "MainMenu"
        NavigateToForm(My.Forms.MainMenu)

        'Dim frm As FeatureBrowser.UI.MainForm = FeatureBrowser.UI.MainForm.ShowMain()
        'AddHandler frm.OpenAppCode, AddressOf My.Forms.main.OnOpenAppCode
        'AddHandler frm.FormClosed, AddressOf My.Forms.main.OnFeatureBrowserFormClosed
        'NavigateToForm(frm)
    End Sub


    Private Sub UltraButton2_Click_1(sender As Object, e As EventArgs)
        DialogResult = Windows.Forms.DialogResult.Cancel
    End Sub

    Private Sub UltraButton1_Click_1(sender As Object, e As EventArgs) Handles btnCustRemindCancel.Click
        SelectedForm = ""
        DialogResult = Windows.Forms.DialogResult.Cancel
    End Sub

    Private Sub UltraButton3_Click(sender As Object, e As EventArgs)
        SelectedForm = "REC"
        DialogResult = Windows.Forms.DialogResult.OK
    End Sub

    Private Sub btnCustRemindD_Click(sender As Object, e As EventArgs) Handles btnCustRemindD.Click
        SelectedForm = "D"
        DialogResult = Windows.Forms.DialogResult.OK
    End Sub

    Private Sub btnCustRemindD7_Click(sender As Object, e As EventArgs) Handles btnCustRemindD7.Click
        SelectedForm = "D7"
        DialogResult = Windows.Forms.DialogResult.OK
    End Sub
End Class