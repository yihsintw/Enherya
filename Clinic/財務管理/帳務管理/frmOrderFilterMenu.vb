Imports BeautyBase
Imports Infragistics.Win.AppStyling

Public Class frmOrderFilterMenu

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
        WindowState = FormWindowState.Normal
        SetControlsStatus()
    End Sub

    Sub SetControlsStatus()
        '系統管理者以上等級
        '預約系統
        'btnStart.Enabled = AppPermissions.instance.HasPermission("REG")
        '療程管理系統
        'btnManagement.Enabled = AppPermissions.instance.HasPermission("PRE")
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


    Private Sub UltraButton2_Click_1(sender As Object, e As EventArgs) Handles btnCancel.Click
        DialogResult = Windows.Forms.DialogResult.Cancel
    End Sub

    Private Sub UltraButton1_Click_1(sender As Object, e As EventArgs) Handles UltraButton1.Click
        SelectedForm = "Setting"
        'DialogResult = Windows.Forms.DialogResult.OK

        Dim frmFilter As Form = Nothing
        frmFilter = New frmOrderFilter()
        If frmFilter IsNot Nothing Then
            'frmFilter.Tag = app_code
            frmFilter.Show(Me)
        End If
    End Sub

    Private Sub UltraButton3_Click(sender As Object, e As EventArgs) Handles UltraButton3.Click
        SelectedForm = "Display"
        'DialogResult = Windows.Forms.DialogResult.OK

        Dim frmFilter As Form = Nothing
        frmFilter = New FrmOrderFilterDisplay()
        If frmFilter IsNot Nothing Then
            'frmFilter.Tag = app_code
            frmFilter.Show(Me)
        End If
    End Sub

    Private Sub btnSingleOrderReceipts_Click(sender As Object, e As EventArgs) Handles btnSingleOrderReceipts.Click
        Dim SingleOrderRecepit As Form = Nothing
        SingleOrderRecepit = New frmSingleOrderReceipts
        If SingleOrderRecepit IsNot Nothing Then
            'frmFilter.Tag = app_code
            SingleOrderRecepit.Show(Me)
        End If
    End Sub

    Private Sub btnBatchOrdersReceipts_Click(sender As Object, e As EventArgs) Handles btnBatchOrdersReceipts.Click
        Dim BatchOrderRecepit As Form = Nothing
        BatchOrderRecepit = New frmBatchOrderReceipts
        If BatchOrderRecepit IsNot Nothing Then
            'frmFilter.Tag = app_code
            BatchOrderRecepit.Show(Me)
        End If
    End Sub
End Class