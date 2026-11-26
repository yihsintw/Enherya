Imports BeautyBase
Imports Infragistics.Win.AppStyling

Public Class frm行銷配客子目錄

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
        If Not Emp.Permission("DISTCREATE", Emp.enuPermissionType.enable_access, True, "", True) Then
            Exit Sub
        End If

        SelectedForm = "InqInput"
        DialogResult = Windows.Forms.DialogResult.OK
    End Sub

    Private Sub UltraButton3_Click(sender As Object, e As EventArgs) Handles UltraButton3.Click
        SelectedForm = "ReserveCheck"
        DialogResult = Windows.Forms.DialogResult.OK
    End Sub

    Private Sub UltraButton2_Click_2(sender As Object, e As EventArgs) Handles UltraButton2.Click
        '配客資料統計
        If Not Emp.Permission("DISTDATASTAT", Emp.enuPermissionType.enable_access, True, "", True) Then
            Exit Sub
        End If
        SelectedForm = "DistStat"
        DialogResult = Windows.Forms.DialogResult.OK
    End Sub
    ''' <summary>
    ''' 客戶資料比對
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub UltraButton6_Click(sender As Object, e As EventArgs) Handles UltraButton6.Click
        '配客資料比對
        If Not Emp.Permission("DISTMATCH", Emp.enuPermissionType.enable_access, True, "", True) Then
            Exit Sub
        End If

        SelectedForm = "DistMatch"
        DialogResult = Windows.Forms.DialogResult.OK
    End Sub

    Private Sub UltraButton5_Click(sender As Object, e As EventArgs) Handles UltraButton5.Click
        '效益分析
        If Not Emp.Permission("DISTPERFDIAG", Emp.enuPermissionType.enable_access, True, "", True) Then
            Exit Sub
        End If

        SelectedForm = "DistPerfStat"
        DialogResult = Windows.Forms.DialogResult.OK
    End Sub

    Private Sub UltraButton4_Click(sender As Object, e As EventArgs) Handles UltraButton4.Click
        '配客業績統計
        If Not Emp.Permission("DISTSALESTAT", Emp.enuPermissionType.enable_access, True, "", True) Then
            Exit Sub
        End If

        SelectedForm = "DistSaleStat"
        DialogResult = Windows.Forms.DialogResult.OK
    End Sub

    Private Sub UltraButton7_Click(sender As Object, e As EventArgs) Handles UltraButton7.Click
        '到店客戶統計
        If Not Emp.Permission("REGCUSTSTAT", Emp.enuPermissionType.enable_access, True, "", True) Then
            Exit Sub
        End If

        SelectedForm = "RegCustStat"
        DialogResult = Windows.Forms.DialogResult.OK
    End Sub
End Class