Imports BeautyBase.Factory
Imports BeautyBase
Imports Infragistics.Win.AppStyling
Imports Infragistics.Win.AppStyling.Runtime
Imports System.IO
Imports Infragistics.Win.UltraWinToolbars
Imports System.Deployment.Application
Imports System.Net
'Recall the framework dll 
Imports System.Runtime.InteropServices
'Imports System.Windows.Threading
Imports Infragistics.Win



Imports OpenTelemetry
Imports OpenTelemetry.Metrics
Imports OpenTelemetry.Resources
Imports OpenTelemetry.Trace

'Imports FeatureBrowser

Public Class main
    Dim is_exit As Boolean = False
    Public Shared IsPowerUp As Boolean = False

    Dim totaltime As Integer = 0
    Public Property IsDebugMode As Boolean = My.Settings.DebugMode
    Public Property TestAppCode As String = My.Settings.TestAppCode

    Private Sub InstallUpdateSyncWithInfo()
        Dim info As UpdateCheckInfo = Nothing

        If (ApplicationDeployment.IsNetworkDeployed) Then
            Dim AD As ApplicationDeployment = ApplicationDeployment.CurrentDeployment

            Try
                info = AD.CheckForDetailedUpdate()
            Catch dde As DeploymentDownloadException
                MessageBox.Show("The new version of the application cannot be downloaded at this time. " + ControlChars.Lf & ControlChars.Lf & "Please check your network connection, or try again later. Error: " + dde.Message)
                Return
            Catch ioe As InvalidOperationException
                MessageBox.Show("This application cannot be updated. It is likely not a ClickOnce application. Error: " & ioe.Message)
                Return
            End Try

            If (info.UpdateAvailable) Then
                'Dim doUpdate As Boolean = True

                'If (Not info.IsUpdateRequired) Then
                '    Dim dr As DialogResult = MessageBox.Show("An update is available. Would you like to update the application now?", "Update Available", MessageBoxButtons.OKCancel)
                '    If (Not System.Windows.Forms.DialogResult.OK = dr) Then
                '        doUpdate = False
                '    End If
                'Else
                '    ' Display a message that the app MUST reboot. Display the minimum required version.
                '    MessageBox.Show("This application has detected a mandatory update from your current " & _
                '        "version to version " & info.MinimumRequiredVersion.ToString() & _
                '        ". The application will now install the update and restart.", _
                '        "Update Available", MessageBoxButtons.OK, _
                '        MessageBoxIcon.Information)
                'End If

                MessageBox.Show(String.Format("偵測到有更新版本[{0}], 系統會自動更新後重新開啟", info.AvailableVersion.ToString()), "版本更新提示", MessageBoxButtons.OK)
                Dim frm As New frm更新版本
                If frm.ShowDialog() = Windows.Forms.DialogResult.OK Then
                    Application.Restart()
                End If

                'Try
                '    AD.Update()
                '    MessageBox.Show("The application has been upgraded, and will now restart.")
                '    Application.Restart()
                'Catch dde As DeploymentDownloadException
                '    MessageBox.Show("Cannot install the latest version of the application. " & ControlChars.Lf & ControlChars.Lf & "Please check your network connection, or try again later.")
                '    Return
                'End Try

                'If (doUpdate) Then
                '    Try
                '        AD.Update()
                '        MessageBox.Show("The application has been upgraded, and will now restart.")
                '        Application.Restart()
                '    Catch dde As DeploymentDownloadException
                '        MessageBox.Show("Cannot install the latest version of the application. " & ControlChars.Lf & ControlChars.Lf & "Please check your network connection, or try again later.")
                '        Return
                '    End Try
                'End If
            End If
        End If
    End Sub

    Sub Localized()
        Dim cultureName As String = Threading.Thread.CurrentThread.CurrentCulture.Name.ToLower
        If String.IsNullOrEmpty(My.Settings.Language) Then
            Select Case Threading.Thread.CurrentThread.CurrentCulture.Name.ToLower.ToLower
                Case "zh-tw", "zh-cn"
                    cultureName = Threading.Thread.CurrentThread.CurrentCulture.Name
                Case Else
                    cultureName = "zh-TW"
            End Select
            My.Settings.Language = cultureName
            My.Settings.Save()
            'CI = New Globalization.CultureInfo(cultureName)
        Else
            cultureName = My.Settings.Language
        End If
        CI = New Globalization.CultureInfo(cultureName)
        'MessageBox.Show(cultureName)

        Threading.Thread.CurrentThread.CurrentCulture = CI
        Threading.Thread.CurrentThread.CurrentUICulture = CI

    End Sub
    Public Sub New()
        Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("Ngo9BigBOggjHTQxAR8/V1NCaF5cXmZCf1FpRmJGdld5fUVHYVZUTXxaS00DNHVRdkdnWXhfcHRWQ2NeU0ZxXUY=")



        Localized()

        InitializeComponent()
        RbdmsConfig.Config.MyConfig = My.MySettings.Default

        My.Settings.AppConn = RbdmsConfig.Config.GetItems(My.Settings.StoreLoc)
        My.Settings.Save()


        Dim dic As New Dictionary(Of String, String)
        Dim foldPath As String = "Styles\"
        Dim fileName As String = ""


        dic.Add("TheBlues", "TheBlues")
        dic.Add("FlatNature", "FlatNature")
        dic.Add("Red_No_pill", "Red_No_pill")
        dic.Add("BlackStyleSet", "BlackStyleSet")
        dic.Add("MenuButton", "MenuButton")

        For Each item In dic
            fileName = item.Key & ".isl"
            StyleManager.Load(String.Format("{0}{1}", foldPath, fileName), True, item.Value)
        Next

        ' Add any initialization after the InitializeComponent() call.
        'Dim loginObj As New login
        'loginObj.ShowDialog(Me)
        'is_exit = True

        'UpdateMainTitle()
        Me.WindowState = FormWindowState.Minimized


    End Sub

    Sub UpdateAppTitle()
        'Dim svrDate = Factory.ServerDateTime
        Dim lastActiveTime = BeautyBase.Factory.LastActiveTime
        Dim localTime = DateTime.Now
        Dim currentStamp = localTime
        Dim totalSeconds As Integer = currentStamp.Subtract(lastActiveTime).TotalSeconds
        Dim defaultIdleTimeout As Integer = BeautyBase.Factory.IdleTimeoutInterval
        Dim idleTimeoutEnabled = BeautyBase.Factory.IdleTimeoutEnabled
        Dim autoLogoutStatus As String = ""
        If idleTimeoutEnabled Then
            Dim appliedStatus As String = ""
            If Factory.ExcludeAutoLogout Then
                appliedStatus = "未套用"
            Else
                appliedStatus = "己套用"
            End If
            autoLogoutStatus = String.Format("自動登出[啟動-{0}]", appliedStatus)
        Else
            autoLogoutStatus = "自動登出[關閉]"
        End If

        Dim autoLogoutTitleMessage As String
        If idleTimeoutEnabled And Not Factory.ExcludeAutoLogout Then
            autoLogoutTitleMessage = String.Format("{0}-預設閒置時間: {1}秒,目前閒置時間: {2}秒", autoLogoutStatus, defaultIdleTimeout, totalSeconds)
        Else
            autoLogoutTitleMessage = String.Format("{0}", autoLogoutStatus)
        End If

        If BeautyBase.CurrentUser.instance.LoginInfo IsNot Nothing Then
            If System.Deployment.Application.ApplicationDeployment.IsNetworkDeployed Then
                Dim strVer As String = String.Format("-目前版本[{0}]", Deployment.Application.ApplicationDeployment.CurrentDeployment.UpdatedVersion)
                Me.Text = String.Format("{0} - " & SysInfo.CompanyInfo.store_name & " - 使用者 [{1}]{2}=={3}", BeautyBase.SysInfo.ProductName, BeautyBase.CurrentUser.instance.LoginInfo.emp_name, strVer, autoLogoutTitleMessage)
            Else
                Me.Text = String.Format("{0} - " & SysInfo.CompanyInfo.store_name & " - 使用者 [{1}]-目前版本[{2}]=={3}", BeautyBase.SysInfo.ProductName, BeautyBase.CurrentUser.instance.LoginInfo.emp_name, "開發版", autoLogoutTitleMessage)
            End If
        End If
    End Sub

    Sub UpdateMainTitle()
        Dim svrDate = Factory.ServerDateTime
        Dim comp = Factory.GetCompanyProfile()
        If comp IsNot Nothing AndAlso comp.store_id.HasValue Then
            Dim company_id As Integer = comp.store_id
            If company_id <> SysInfo.CompanyInfo.store_id Then
                SysInfo.CompanyInfo = comp
            End If

            Dim lastActiveTime = BeautyBase.Factory.LastActiveTime
            Dim localTime = DateTime.Now
            Dim currentStamp = localTime
            Dim totalSeconds As Integer = currentStamp.Subtract(lastActiveTime).TotalSeconds
            Dim defaultIdleTimeout As Integer = BeautyBase.Factory.IdleTimeoutInterval
            Dim idleTimeoutEnabled = BeautyBase.Factory.IdleTimeoutEnabled
            Dim autoLogoutStatus As String = ""

            If idleTimeoutEnabled Then
                Dim appliedStatus As String = ""
                If Factory.ExcludeAutoLogout Then
                    appliedStatus = "未套用"
                Else
                    appliedStatus = "己套用"
                End If
                autoLogoutStatus = String.Format("自動登出[啟動-{0}]", appliedStatus)
            Else
                autoLogoutStatus = "自動登出[關閉]"
            End If

            Dim autoLogoutTitleMessage As String
            If idleTimeoutEnabled And Not Factory.ExcludeAutoLogout Then
                autoLogoutTitleMessage = String.Format("{0}-預設閒置時間: {1}秒,目前閒置時間: {2}秒", autoLogoutStatus, defaultIdleTimeout, totalSeconds)
            Else
                autoLogoutTitleMessage = String.Format("{0}", autoLogoutStatus)
            End If

            'If BeautyBase.CurrentUser.instance.LoginInfo IsNot Nothing Then
            '    If System.Deployment.Application.ApplicationDeployment.IsNetworkDeployed Then
            '        Dim strVer As String = String.Format("-目前版本[{0}]", Deployment.Application.ApplicationDeployment.CurrentDeployment.UpdatedVersion)
            '        Me.Text = String.Format("{0} - " & SysInfo.CompanyInfo.store_name & " - 使用者 [{1}]{2}=={3}-預設閒置時間:{4},目前閒置時間:{5}", BeautyBase.SysInfo.ProductName, BeautyBase.CurrentUser.instance.LoginInfo.emp_name, strVer, autoLogoutStatus, defaultIdleTimeout, totalSeconds)
            '    Else
            '        Me.Text = String.Format("{0} - " & SysInfo.CompanyInfo.store_name & " - 使用者 [{1}]-目前版本[{2}]=={3}-預設閒置時間:{4},目前閒置時間:{5}", BeautyBase.SysInfo.ProductName, BeautyBase.CurrentUser.instance.LoginInfo.emp_name, "開發版", autoLogoutStatus, defaultIdleTimeout, totalSeconds)
            '    End If
            'End If

            If BeautyBase.CurrentUser.instance.LoginInfo IsNot Nothing Then
                If System.Deployment.Application.ApplicationDeployment.IsNetworkDeployed Then
                    Dim strVer As String = String.Format("-目前版本[{0}]", Deployment.Application.ApplicationDeployment.CurrentDeployment.UpdatedVersion)
                    Me.Text = String.Format("{0} - " & SysInfo.CompanyInfo.store_name & " - 使用者 [{1}]{2}=={3}", BeautyBase.SysInfo.ProductName, BeautyBase.CurrentUser.instance.LoginInfo.emp_name, strVer, autoLogoutTitleMessage)
                Else
                    Me.Text = String.Format("{0} - " & SysInfo.CompanyInfo.store_name & " - 使用者 [{1}]-目前版本[{2}]=={3}", BeautyBase.SysInfo.ProductName, BeautyBase.CurrentUser.instance.LoginInfo.emp_name, "開發版", autoLogoutTitleMessage)
                End If
            End If
        End If
    End Sub

    Private Sub 離開系統xToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuExit.Click
        Application.Exit()
    End Sub

    Sub LoadMenu()


    End Sub

    Sub GetMenuItem(ByRef menuItem As Object, ByVal appObj As BeautyDAL.software, ByVal sLst As List(Of BeautyDAL.software), ByVal lLst As List(Of BeautyDAL.menu_layout))
        Dim menuName As String = ""
        If menuItem.GetType() Is GetType(PopupMenuTool) Then
            Dim popMenuObj As PopupMenuTool = menuItem
            If appObj.lvl = 1 Then
                menuName = appObj.app_group
            Else
                menuName = appObj.app_name
            End If
            If CI.Name.ToLower = "zh-cn" Then
                menuName = LangTo(menuName, enuLocalized.zh_CN)
            End If
            popMenuObj.CustomizedCaption = menuName

            Dim subItems = From l In lLst
                           Join s In sLst On s.app_code Equals l.child_code
                           Where l.parent_code = appObj.app_code
                           Order By s.sub_sort
                           Select s

            For Each app In subItems
                If app.is_menu Then
                    Dim Obj = New PopupMenuTool("mnu" & app.app_code)
                    UltraToolbarsManager1.Tools.Add(Obj)
                    GetMenuItem(Obj, app, sLst, lLst)
                    popMenuObj.Tools.AddTool(Obj.Key)
                Else
                    Dim toolObj = New ButtonTool(app.app_code)
                    If Not UltraToolbarsManager1.Tools.Exists(toolObj.Key) Then
                        UltraToolbarsManager1.Tools.Add(toolObj)
                    End If
                    GetMenuItem(toolObj, app, sLst, lLst)
                    popMenuObj.Tools.AddTool(toolObj.Key)
                End If
            Next
        Else
            Dim toolObj As ButtonTool = menuItem
            menuName = appObj.app_name
            If CI.Name.ToLower = "zh-cn" Then
                menuName = LangTo(menuName, enuLocalized.zh_CN)
            End If
            toolObj.CustomizedCaption = menuName
        End If
    End Sub

    Sub InitLoad()
        If CurrentUser.instance.LoginInfo.emp_id = "liny" Then
            UltraToolbarsManager1.Tools("除錯").SharedProps.Visible = True
        Else
            UltraToolbarsManager1.Tools("除錯").SharedProps.Visible = False
        End If

        If Deployment.Application.ApplicationDeployment.IsNetworkDeployed Then
            UltraToolbarsManager1.Tools("安裝最新版程式").SharedProps.Visible = True
        Else
            UltraToolbarsManager1.Tools("安裝最新版程式").SharedProps.Visible = False
        End If
    End Sub

    Private Sub main_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.Hide()
        If Not bwCheckNewVersion.IsBusy Then
            CheckVersionFromMenu = False
            bwCheckNewVersion.RunWorkerAsync()
        End If
    End Sub

    Private Sub mnuHome_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuHome.Click
        BackToMain()
    End Sub

    Sub BackToMain()
        For Each item In Me.MdiChildren
            item.Close()
        Next
        My.Forms.Root.MdiParent = Me
        My.Forms.Root.Show()
    End Sub

    Private Sub mnuEncode_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim frmEncrypt As New Encrypt
        'frmEncrypt.MdiParent = Me
        frmEncrypt.ShowDialog()
    End Sub

    Private Sub mnuTop_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuTop.Click
        Me.TopMost = CType(sender, ToolStripMenuItem).Checked
    End Sub

    Private Sub 登出OToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuLogout.Click
        LogApplicationAccess("SYSTEM", "LOGOUT", "登出")
        ClearInstances()
        StyleManager.Reset()
        For Each item In Me.MdiChildren
            item.Close()
        Next

        BeautyBase.CurrentUser.instance.LogOut()
        Me.Hide()

        Dim loginObj As New login
        BeautyBase.Factory.IdleTimer.Stop()
        If loginObj.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            UpdateMainTitle()
            'Me.Text = String.Format("{0} - " & SysInfo.CompanyInfo.store_name & " - 使用者 [{1}]", BeautyBase.SysInfo.company_name, BeautyBase.CurrentUser.instance.LoginInfo.emp_name)
            mnuHome.PerformClick()
            Me.Show()
            If BeautyBase.Factory.IdleTimeoutEnabled _
                AndAlso Not Factory.ExcludeAutoLogout Then
                BeautyBase.Factory.IdleTimer.Start()
            Else
                BeautyBase.Factory.IdleTimer.Stop()
            End If
        Else
            Application.Exit()
        End If
    End Sub

    Private Sub mnuAccountMaintain_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        For Each item In Me.MdiChildren
            item.Close()
        Next
        Dim frm As New EmpAccountMaintain
        AddHandler frm.FormClosed, AddressOf OnAccountMaintain_FormClosed
        AddHandler frm.onSendMessage, AddressOf onSendMessage
        frm.MdiParent = Me
        frm.Show()
    End Sub

    Sub onSendMessage(ByVal msg As String, ByVal title As String)
        If Not String.IsNullOrEmpty(title) Then
            BeautyBase.Factory.ShowBalloonTip(msg, title)
        Else
            BeautyBase.Factory.ShowBalloonTip(msg)
        End If

    End Sub

    Sub OnAccountMaintain_FormClosed(ByVal sender As Object, ByVal e As EventArgs)
        My.Forms.SysMenu.MdiParent = Me
        My.Forms.SysMenu.Show()
    End Sub

    Sub OnSystemMaintain_FormClosed(ByVal sender As Object, ByVal e As EventArgs)
        Dim frm As New SysMenu
        frm.MdiParent = Me
        frm.Show()
    End Sub

    Private Sub mnuImageRepository_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        For Each item In Me.MdiChildren
            item.Close()
        Next
        Dim frm As New ImageViewer
        AddHandler frm.FormClosed, AddressOf OnImageBrowser_FormClosed

        frm.MdiParent = Me
        frm.Show()
    End Sub

    Sub OnImageBrowser_FormClosed(ByVal sender As Object, ByVal e As EventArgs)
        My.Forms.SysMenu.MdiParent = Me
        My.Forms.SysMenu.Show()
    End Sub

    Public Sub ShowBalloonTip(ByVal msg As String, Optional ByVal strBalloonTipTitle As String = "COGCC-Data Sync", Optional ByVal tipIcon As ToolTipIcon = ToolTipIcon.Info, Optional ByVal showtime As Integer = 2000)
        EnheryaNotifier.BalloonTipTitle = strBalloonTipTitle
        EnheryaNotifier.BalloonTipText = msg
        EnheryaNotifier.BalloonTipIcon = tipIcon
        EnheryaNotifier.ShowBalloonTip(showtime)
    End Sub

    Private Sub 離開ToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles xmnuExit.Click
        mnuExit.PerformClick()
    End Sub

    Private Sub 離開ToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmnuLogout.Click
        mnuLogout.PerformClick()
    End Sub

    Private Sub NotifyIconContextMenuStrip_Opening(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles NotifyIconContextMenuStrip.Opening
        If BeautyBase.CurrentUser.instance.LoginInfo Is Nothing Then
            cmnuLogout.Enabled = False
        Else
            cmnuLogout.Enabled = True
        End If
    End Sub

    Private Sub ToolStripMenuItem1_DropDownOpening(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem1.DropDownOpening
        mnuTop.Checked = Me.TopMost
    End Sub

    Private Sub mnuSystemMaintain_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub mnuAppPermissions_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim frmAppPerm As New AppPermissionSetting
        AddHandler frmAppPerm.onSendMessage, AddressOf onSendMessage
        frmAppPerm.ShowDialog()
    End Sub

    Private Sub mnuNumGen_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim frmNumGen As New NumGenSys
        AddHandler frmNumGen.onSendMessage, AddressOf onSendMessage
        frmNumGen.ShowDialog()
    End Sub

    Private Sub mnuTreatmentID_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        For Each item In Me.MdiChildren
            item.Close()
        Next
        Dim frm As New HealItemSetting
        AddHandler frm.FormClosed, AddressOf OnSystemMaintain_FormClosed
        AddHandler frm.OnSendMessage, AddressOf onSendMessage
        frm.MdiParent = Me
        frm.Show()
    End Sub

    Private Sub mnuCustQry_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'For Each item In Me.MdiChildren
        '    item.Close()
        'Next
        'Dim frm As New CustManagement.fmCustQuery
        'AddHandler frm.FormClosed, AddressOf OnAccountMaintain_FormClosed
        'AddHandler frm.onSendMessage, AddressOf onSendMessage
        'frm.MdiParent = Me
        'frm.Show()
    End Sub

    Private Sub mnuChangePassword_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuChangePassword.Click
        Dim frm As New frmChangePassword
        frm.ShowDialog(Me)
    End Sub

    Private Sub mnuTools_DropDownOpening(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuTools.DropDownOpening
        If CurrentUser.instance.LoginInfo.Positions.Where(Function(p) p.position = "系統管理員").FirstOrDefault IsNot Nothing Then
            mnuDatabaseUpdate.Visible = True
        Else
            mnuDatabaseUpdate.Visible = False
        End If
    End Sub

    Private Sub mnuDatabaseUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuDatabaseUpdate.Click
        Try
            'Dim scriptName = "update.sql"
            'Dim s As Stream = Me.GetType.Assembly.GetManifestResourceStream(String.Format("Clinic.{0}", scriptName))
            'Dim sr = New StreamReader(s)
            'Dim strSQL As String = sr.ReadToEnd
            Using db As New BeautyDAL.BeautyDCDataContext(Factory.ConnStr)
                'db.ExecuteCommand(strSQL)
                Dim currentServerName As String = Factory.GetCurrentConnectionServerName(True)
                Dim sql As String = "" 'String.Format("sqlcmd  -S {0} -U clinic_user -P clinic$user -i scripts\update.sql  -d clinic", currentServerName)
                Dim sqlFile As String = "update.sql"
                sql = String.Format("sqlcmd  -S {0} -U clinic_user -P clinic$user -i scripts\{1}  -d clinic", currentServerName, sqlFile)

                Dim arrCmd() As String = sql.Split(New Char() {" "})
                Dim proc = New Process
                Dim start As New ProcessStartInfo
                start.FileName = arrCmd(0)
                start.Arguments = sql.Replace(arrCmd(0).Trim(), "")
                'start.WindowStyle = ProcessWindowStyle.Hidden
                proc.StartInfo = start
                Dim retVal = proc.Start()
                proc.WaitForExit()

                sqlFile = "rssp_reports.sql"
                sql = String.Format("sqlcmd  -S {0} -U clinic_user -P clinic$user -i scripts\{1}  -d clinic", currentServerName, sqlFile)
                arrCmd = sql.Split(New Char() {" "})
                'proc = New Process
                start.FileName = arrCmd(0)
                start.Arguments = sql.Replace(arrCmd(0).Trim(), "")
                'start.WindowStyle = ProcessWindowStyle.Hidden
                proc.StartInfo = start
                retVal = proc.Start()
                proc.WaitForExit()
                'rssp_reports.sql
                If retVal Then
                    Factory.ShowBalloonTip("資料庫更新成功")
                Else
                    Factory.ShowBalloonTip("更新失敗", "更新失敗")
                End If
            End Using

            'sr.Close()
            'sr.Dispose()

        Catch ex As Exception
            Factory.ShowBalloonTip(ex.Message, "更新失敗")
        End Try

    End Sub

    Private Sub mnuBonusCalc_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuBonusCalc.Click
        Dim frm As New frmBonusMaintain
        frm.ShowDialog()
    End Sub


    Public Shared Sub DeleteAllNetworkSharedFolders()
        Dim p As Process = New Process()
        Dim pi As ProcessStartInfo = New ProcessStartInfo()
        pi.Arguments = "use /delete * /y" '" " + If(permanent = True, "/K", "/C") + " " + Command() + " " + arguments
        pi.FileName = "net"
        p.StartInfo = pi
        pi.WindowStyle = ProcessWindowStyle.Hidden
        p.Start()

    End Sub


    Private CheckVersionFromMenu As Boolean = False
    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "基本樣式"
                main.ApplyAppStyle(0)
            Case "樣式1"
                main.ApplyAppStyle(1)
            Case "樣式2"
                main.ApplyAppStyle(2)
            Case "樣式3"
                main.ApplyAppStyle(3)
            Case "樣式4"
                main.ApplyAppStyle(4)
            Case "樣式5"
                main.ApplyAppStyle(5)
            Case "樣式6"
                main.ApplyAppStyle(6)
            Case "清除該電腦所有分享路徑"
                If MessageBox.Show("所有已建立的[網路分享路徑]將被移除" & vbCrLf &
                                   "確定繼續執行?", "系統警告", MessageBoxButtons.YesNo) = DialogResult.No Then
                    Exit Sub
                End If

                DeleteAllNetworkSharedFolders()

                Factory.ShowBalloonTip("所有[網路分享路徑]已清除")
            Case "收款分配"
                Dim order_num As String

                order_num = "E00015190"

                Dim frm = New frm收款分配_v1(order_num)
                frm.Tag = ""
                If IsMdiChild Then
                    frm.MdiParent = Me
                End If
                AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted
                frm.WindowState = FormWindowState.Maximized
                frm.Show()
            Case "生日提醒"
                Dim frm As New frm生日提醒選項
                If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                    Select Case frm.SelectedForm
                        Case "D"
                        Case "D7"
                    End Select
                End If
            Case "安裝最新版程式"
                If ApplicationDeployment.IsNetworkDeployed Then
                    Dim UpdateLocation = ApplicationDeployment.CurrentDeployment.UpdateLocation.AbsoluteUri
                    Dim UpdatePath As New Uri(UpdateLocation.Substring(0, UpdateLocation.LastIndexOf("/")))
                    Dim wb As New frmBrowser(UpdatePath)
                    wb.Show()
                End If

                'Dim test As New Uri("http://114.34.167.70/Enherya13A/Clinic13.application")
                'Dim testPath As New Uri(test.AbsoluteUri.Substring(0, test.AbsoluteUri.LastIndexOf("/")))
                'Dim wb1 As New frmBrowser(testPath)
                'wb1.Show()
            Case "採購收貨單"
                Dim frm As New frm採購收貨單
                frm.MdiParent = Me
                frm.Show()
            Case "檢查是否有更新版本"
                If Not bwCheckNewVersion.IsBusy Then
                    CheckVersionFromMenu = True
                    bwCheckNewVersion.RunWorkerAsync()
                End If
            Case "回報問題"
                'Dim frm As New frmHelpdesk
                'frm.Show()
            Case "使用者手冊"
                'Dim keywordIndex As String = "最新版本"
                Dim FilePath As String = ""
                Dim DirPath As String = My.Application.Info.DirectoryPath
                FilePath = String.Format("{0}\forms\{1}", DirPath, "Help.chm")
                If My.Computer.FileSystem.FileExists(FilePath) Then
                    Help.ShowHelp(Me, FilePath)
                End If
            Case "版本更新說明"
                Dim keywordIndex As String = "版本更新"
                Dim FilePath As String = ""
                Dim DirPath As String = My.Application.Info.DirectoryPath
                FilePath = String.Format("{0}\forms\{1}", DirPath, "Help.chm")
                If My.Computer.FileSystem.FileExists(FilePath) Then
                    Help.ShowHelp(Me, FilePath, HelpNavigator.KeywordIndex, keywordIndex)
                End If



                'Dim frm As New frm版本說明
                ''Help.ShowHelp(frm, "Help.chm")
                'frm.ShowDialog()
            Case "mnuLogout"
                ClearInstances()

                For Each item In Me.MdiChildren
                    item.Close()
                Next
                BeautyBase.CurrentUser.instance.LogOut()
                Me.Hide()
                Dim loginObj As New login
                If loginObj.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                    Me.Text = String.Format("{0} - " & SysInfo.CompanyInfo.store_name & " - 使用者 [{1}]", BeautyBase.SysInfo.company_name, BeautyBase.CurrentUser.instance.LoginInfo.emp_name)
                    mnuHome.PerformClick()
                    Me.Show()
                Else
                    Application.Exit()
                End If
            Case "mnuExit"
                Application.Exit()
            Case "mnuMostTop"
                Me.TopMost = Not Me.TopMost
            Case "mnuMain"
                For Each item In Me.MdiChildren
                    item.Close()
                Next
                My.Forms.Root.MdiParent = Me
                My.Forms.Root.Show()
            Case "mnuChangePassword"
                Dim frm As New frmChangePassword
                frm.ShowDialog(Me)
            Case "mnuUpdateDatabase"
                Try
                    'Dim scriptName = "update.sql"
                    'Dim s As Stream = Me.GetType.Assembly.GetManifestResourceStream(String.Format("Clinic.{0}", scriptName))
                    'Dim sr = New StreamReader(s)
                    'Dim strSQL As String = sr.ReadToEnd
                    Using db As New BeautyDAL.BeautyDCDataContext(Factory.ConnStr)
                        'db.ExecuteCommand(strSQL)
                        Dim currentServerName As String = Factory.GetCurrentConnectionServerName(True)
                        Dim sql As String = "" 'String.Format("sqlcmd  -S {0} -U clinic_user -P clinic$user -i scripts\update.sql  -d clinic", currentServerName)
                        Dim sqlFile As String = "update.sql"
                        sql = String.Format("sqlcmd  -S {0} -U clinic_user -P clinic$user -i scripts\{1}  -d clinic", currentServerName, sqlFile)

                        Dim arrCmd() As String = sql.Split(New Char() {" "})
                        Dim proc = New Process
                        Dim start As New ProcessStartInfo
                        start.FileName = arrCmd(0)
                        start.Arguments = sql.Replace(arrCmd(0).Trim(), "")
                        'start.WindowStyle = ProcessWindowStyle.Hidden
                        proc.StartInfo = start
                        Dim retVal = proc.Start()
                        proc.WaitForExit()

                        sqlFile = "rssp_reports.sql"
                        sql = String.Format("sqlcmd  -S {0} -U clinic_user -P clinic$user -i scripts\{1}  -d clinic", currentServerName, sqlFile)
                        arrCmd = sql.Split(New Char() {" "})
                        'proc = New Process
                        start.FileName = arrCmd(0)
                        start.Arguments = sql.Replace(arrCmd(0).Trim(), "")
                        'start.WindowStyle = ProcessWindowStyle.Hidden
                        proc.StartInfo = start
                        retVal = proc.Start()
                        proc.WaitForExit()
                        'rssp_reports.sql
                        If retVal Then
                            Factory.ShowBalloonTip("資料庫更新成功")
                        Else
                            Factory.ShowBalloonTip("更新失敗", "更新失敗")
                        End If
                    End Using

                    'sr.Close()
                    'sr.Dispose()

                Catch ex As Exception
                    Factory.ShowBalloonTip(ex.Message, "更新失敗")
                End Try
                'Case "mnuBonusCalc"
                '    Dim frm As New frmBonusMaintain
                '    frm.ShowDialog()
            Case "TestForm"
                DebugTestForm()
            Case Else
                OpenApp(e.Tool.Key)
        End Select
    End Sub

    Private Sub DebugTestForm()
        If Not Deployment.Application.ApplicationDeployment.IsNetworkDeployed Then
            If IsDebugMode Then
                Select Case TestAppCode
                    Case "PortraitRightProcedureType"
                        'Dim orderNum As String = "E00034958"
                        'Dim attachhments = eDocFactory.instance.GetPortraitRightAttachmentsByOrderNum(orderNum)
                        'Dim frm As New frmPortraitRightAttachment(attachhments, frmPortraitRightAttachment.enuFormMode.Edit)

                        'If frm.ShowDialog(Me) = DialogResult.OK Then

                        'End If

                        Dim frm As New frmPortraitRightBrowser
                        frm.Show(Me)
                    Case "BonusReleaseSetting"
                        Dim app_code As String = TestAppCode
                        If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_access) Then
                            Exit Sub
                        End If
                        Dim frm1 As New frm獎金發放設定
                        frm1.ShowDialog(Me)
                    Case "ElecDoc"
                        Dim frm As New frmElecDocSetting()
                        frm.Show(Me)
                    Case "TestDatabase"
                        Dim frm As New frm資料庫工具
                        frm.Show(Me)
                    Case "TestPortraitRight"
                        Dim frm As New frmPortraitRightBrowser
                        frm.Show(Me)
                    Case Else
                        OpenApp(TestAppCode)
                End Select
            End If
        End If
    End Sub

    Private Sub SelectedChildMenu_OnClick(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim itm As ButtonTool = sender
        If Not Emp.Permission(itm.Tag, Emp.enuPermissionType.enable_access, True) Then
            Exit Sub
        End If

        For Each item In Me.MdiChildren
            If item IsNot Nothing Then
                item.Close()
                'item.Dispose()
                'item = Nothing
            End If
        Next
        Select Case itm.Tag
            Case "Cust"
                Dim frm As F11_ExistingCustomer = Nothing
                If frm Is Nothing Then
                    frm = New F11_ExistingCustomer
                    frm.MdiParent = Me
                End If
                frm.Show()
            Case "CustOrder"
                Dim frm As FrmOrderSearch = Nothing
                If frm Is Nothing Then
                    frm = New FrmOrderSearch
                    frm.MdiParent = Me
                End If
                frm.Show()
            Case "CustTran"
                Dim frm As New FrmProdOrderList
                frm.Show(Me)
            Case "App"
                Dim frm As New frmAppointment
                frm.Show(Me)
            Case "ModApp"
                Dim frm As New FrmAppointmentSearch
                frm.Show(Me)
            Case "Hol"
                Dim frm As New frmDutyOff
                frm.Show(Me)
            Case "InvAudit"
                Dim frm As New frmInvAudit
                frm.Show(Me)
            Case "InvClaim"
                Dim frm As New frmInvRetrieving
                frm.Show(Me)
            Case "Register"
                Dim frm As New FrmSignInList
                frm.Show(Me)
            Case "CureHist"
                Dim frm As New FrmTreatSearch
                frm.Show(Me)
            Case "Sup"
                Dim frm As New frmSupplier
                frm.Show(Me)
            Case "Prod"
                Dim frm As New frmProductList
                frm.Show(Me)
            Case "Pos"
                Dim frm As New frmPOSList
                frm.Show(Me)
            Case "Rec"
                Dim frm As New frmReceiving
                frm.Show(Me)
            Case "RPT"
                Dim frm As New frmReportList
                frm.MdiParent = Me
                frm.Show()
        End Select
    End Sub

    Sub OnFormClosedCompleted(ByVal sender As Object, ByVal e As FormClosedEventArgs)
        Dim hasActiveMdiForm As Boolean = False
        Dim mainMnu As MainMenu = Nothing
        'Dim featureB As FeatureBrowser.UI.MainForm = Nothing
        Dim sysMenu As SysMenu = Nothing
        For Each item In Me.MdiChildren.Where(Function(p) p.GetType() IsNot sender.GetType())
            If Me.ActiveMdiChild Is item Then
                hasActiveMdiForm = True
            End If
        Next

        For Each item In Me.MdiChildren
            If item.GetType() Is GetType(MainMenu) Then
                mainMnu = item
                mainMnu.WindowState = FormWindowState.Minimized
            ElseIf item.GetType() Is GetType(SysMenu) Then
                sysMenu = item
                sysMenu.WindowState = FormWindowState.Minimized
            End If
        Next
        If Not hasActiveMdiForm Then
            CType(sender, Form).WindowState = FormWindowState.Normal
            If sender.GetType() Is GetType(HealItemSetting) _
            OrElse sender.GetType() Is GetType(frmBonusConfig) _
            OrElse sender.GetType() Is GetType(frmCommConfig) _
            OrElse sender.GetType() Is GetType(frm療程項目設定) _
            OrElse sender.GetType() Is GetType(frmOrderFilter) _
            OrElse sender.GetType() Is GetType(FrmOrderFilterDisplay) Then
                If sysMenu Is Nothing Then
                    sysMenu = New SysMenu
                    sysMenu.MdiParent = Me
                End If
                sysMenu.WindowState = FormWindowState.Normal
                sysMenu.Show()
            Else
                Select Case MenuType
                    Case enuMenuType.Type1
                        If mainMnu Is Nothing Then
                            mainMnu = New MainMenu
                            mainMnu.MdiParent = Me
                        End If
                        mainMnu.WindowState = FormWindowState.Normal
                        mainMnu.Show()
                    Case enuMenuType.Type2
                        Dim islFile As String = "Styles\IG.isl"
                        Infragistics.Win.AppStyling.StyleManager.Load(islFile, True)
                End Select
            End If
        Else
            Select Case MenuType
                Case enuMenuType.Type1
                    If Me.ActiveMdiChild.GetType() Is GetType(MainMenu) Then
                        Me.ActiveMdiChild.WindowState = FormWindowState.Normal
                    ElseIf Me.ActiveMdiChild Is GetType(SysMenu) Then
                        Me.ActiveMdiChild.WindowState = FormWindowState.Normal
                    End If
                Case enuMenuType.Type2
                    Me.ActiveMdiChild.WindowState = FormWindowState.Normal
                    'End If
            End Select
        End If
        CType(sender, Form).Dispose()
    End Sub

    'Public Sub OnOpenAppCode(ByVal sender As FeatureBrowser.UI.MainForm, ByVal e As FeatureBrowser.UI.OpenAppCodeEventArgs)
    '    If e.OpenSampleAs = UI.OpenSampleAs.AppCode Then
    '        Dim appCode As String = e.Sample.AppCode & ""
    '        If Not String.IsNullOrEmpty(appCode) Then
    '            StyleManager.Reset()

    '            Select Case appCode
    '                Case "PrePage"
    '                    sender.Close()
    '                    'BackToMain()
    '                Case "LogOut"
    '                    mnuLogout.PerformClick()
    '                Case "Exit"
    '                    Application.Exit()
    '                Case Else
    '                    OpenApp(appCode, False)
    '            End Select
    '        End If
    '    End If
    'End Sub


    Private Sub UltraToolbarsManager1_BeforeToolDropdown(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.BeforeToolDropdownEventArgs) Handles UltraToolbarsManager1.BeforeToolDropdown
        Select Case e.Tool.Key
            Case "mnuWindows"
                Dim mnuObj As PopupMenuTool = CType(e.Tool, PopupMenuTool)
                mnuObj.Tools.Clear()
                For Each item In Me.MdiChildren
                    If item.Tag Is Nothing Then
                        Continue For
                    End If
                    Dim t As New ButtonTool(item.Tag)
                    t.CustomizedCaption = item.Text
                    If Not UltraToolbarsManager1.Tools.Exists(t.Key) Then
                        UltraToolbarsManager1.Tools.Add(t)
                    End If
                    mnuObj.Tools.AddTool(item.Tag)

                Next
        End Select

    End Sub

    Sub OpenApp(ByVal app_code As String, Optional ByVal isMdiChild As Boolean = True, Optional CheckPermission As Boolean = True)
        BeautyBase.Factory.ResetIdleTime()

        Dim accessStatus As String = ""
        If CheckPermission Then
            If app_code <> "MainMenu" AndAlso Not Emp.Permission(app_code, Emp.enuPermissionType.enable_access, True) Then
                accessStatus = "DENIED"
                LogApplicationAccess(app_code, accessStatus, "使用")
                Exit Sub
            End If
            accessStatus = "ALLOWED"
        Else
            accessStatus = "ALL USERS"
        End If
        LogApplicationAccess(app_code, accessStatus, "使用")

        Dim frm As Form = Nothing
        Select Case app_code
            Case "GenOpConfirm"
                '手術確認單
                For Each item In Me.MdiChildren
                    If item.GetType() Is GetType(frmPortraitRightBrowser) Then
                        frm = item
                        frm.Activate()
                    End If
                Next

                If frm IsNot Nothing Then
                    frm.Dispose()
                    frm = Nothing
                End If

                frm = New frm手術確認單建立()
                frm.Tag = app_code
                If isMdiChild Then
                    frm.MdiParent = Me
                End If
                AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted

                frm.WindowState = FormWindowState.Maximized
                frm.Show()
            Case "PortraitRightBrowse"
                '肖像權查詢
                For Each item In Me.MdiChildren
                    If item.GetType() Is GetType(frmPortraitRightBrowser) Then
                        frm = item
                        frm.Activate()
                    End If
                Next

                If frm IsNot Nothing Then
                    frm.Dispose()
                    frm = Nothing
                End If

                frm = New frmPortraitRightBrowser()
                frm.Tag = app_code
                If isMdiChild Then
                    frm.MdiParent = Me
                End If
                AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted

                frm.WindowState = FormWindowState.Maximized
                frm.Show()

            Case "AnesthCostAdj"
                '麻醉成本處理
                For Each item In Me.MdiChildren
                    If item.GetType() Is GetType(frm麻醉成本處理) Then
                        frm = item
                        frm.Activate()
                    End If
                Next

                If frm IsNot Nothing Then
                    frm.Dispose()
                    frm = Nothing
                End If

                frm = New frm麻醉成本處理()
                frm.Tag = app_code
                If isMdiChild Then
                    frm.MdiParent = Me
                End If
                AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted

                frm.WindowState = FormWindowState.Maximized
                frm.Show()

            Case "MedEduTrain"
                '執行衛教訓練
                For Each item In Me.MdiChildren
                    If item.GetType() Is GetType(frmMedEducation) Then
                        frm = item
                        frm.Activate()
                    End If
                Next

                If frm IsNot Nothing Then
                    frm.Dispose()
                    frm = Nothing
                End If

                frm = New frmMedEducation()
                frm.Tag = app_code
                If isMdiChild Then
                    frm.MdiParent = Me
                End If
                AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted

                frm.WindowState = FormWindowState.Maximized
                frm.Show()
            Case "OrderTransfer"
                '訂單委託操作管理
                'OrderTransfer
                frm = New frmOrderTransferMenu
                frm.Tag = app_code
                If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                    Dim FrmName = CType(frm, frmOrderTransferMenu).SelectedForm
                    frm.Dispose()
                    frm = Nothing

                    Select Case FrmName
                        Case "ORDEROUT"
                            '委託手術
                            frm = New Frm委託手術訂單A()
                        Case "ORDERIN"
                            '受託手術
                            frm = New Frm委託手術訂單B()
                    End Select
                    If frm IsNot Nothing Then
                        frm.Tag = app_code
                        frm.MdiParent = Me
                        AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted
                        frm.Show()
                    End If
                End If
            Case "OpRoomBonus"
                '開刀房季獎金
                'frm開刀房季獎金
                For Each item In Me.MdiChildren
                    If item.GetType() Is GetType(frm開刀房季獎金) Then
                        frm = item
                        frm.Activate()
                    End If
                Next

                If frm IsNot Nothing Then
                    frm.Dispose()
                    frm = Nothing
                End If

                frm = New frm開刀房季獎金()
                frm.Tag = app_code
                If isMdiChild Then
                    frm.MdiParent = Me
                End If
                AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted

                frm.WindowState = FormWindowState.Maximized
                frm.Show()

            Case "CompanySummaryBonus"
                '獎金總表
                For Each item In Me.MdiChildren
                    If item.GetType() Is GetType(frm獎金總表) Then
                        frm = item
                        frm.Activate()
                    End If
                Next

                If frm IsNot Nothing Then
                    frm.Dispose()
                    frm = Nothing
                End If

                frm = New frm獎金總表()
                frm.Tag = app_code
                If isMdiChild Then
                    frm.MdiParent = Me
                End If
                AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted

                frm.WindowState = FormWindowState.Maximized
                frm.Show()
            Case "OpNotStart"
                '未手術訂單檢視
                For Each item In Me.MdiChildren
                    If item.GetType() Is GetType(Frm未手術訂單檢視) Then
                        frm = item
                        frm.Activate()
                    End If
                Next
                If frm Is Nothing Then
                    frm = New Frm未手術訂單檢視 With {.app_code = app_code}
                    frm.Tag = app_code
                    If isMdiChild Then
                        frm.MdiParent = Me
                    End If
                    AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted
                End If
                frm.WindowState = FormWindowState.Maximized
                frm.Show()
            Case "OrdStat"
                '訂單分析
                For Each item In Me.MdiChildren
                    If item.GetType() Is GetType(Frm訂單分析) Then
                        frm = item
                        frm.Activate()
                    End If
                Next
                If frm Is Nothing Then
                    frm = New Frm訂單分析
                    frm.Tag = app_code
                    If isMdiChild Then
                        frm.MdiParent = Me
                    End If
                    AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted
                End If
                frm.WindowState = FormWindowState.Maximized
                frm.Show()
            Case "CustDist"
                frm = New frm行銷配客子目錄
                frm.Tag = app_code
                If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                    Dim FrmName = CType(frm, frm行銷配客子目錄).SelectedForm
                    frm.Dispose()
                    frm = Nothing

                    Select Case FrmName
                        Case "RegCustStat"
                            '到店客戶統計
                            frm = New frm到店客戶統計()
                            CType(frm, frm到店客戶統計).AppCode = FrmName
                        Case "DistSaleStat"
                            '配客業績統計
                            frm = New frm配客業績統計()
                        Case "DistPerfStat"
                            '效益分析
                            frm = New frm配客效益分析()
                        Case "DistMatch"
                            '配客資料比對
                            frm = New frm配客資料比對()
                        Case "DistStat"
                            frm = New frm配客資料統計()
                        Case "ReserveCheck"
                            frm = New frm新客預約檢查()
                        Case "InqInput"
                            frm = New frm每日詢問量統計()
                    End Select
                    If frm IsNot Nothing Then
                        frm.Tag = app_code
                        frm.MdiParent = Me
                        AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted
                        frm.Show()
                    End If
                End If

            Case "InvExp"
                For Each item In Me.MdiChildren
                    If item.GetType() Is GetType(FrmInvBatchItem) Then
                        frm = item
                        frm.Activate()
                    End If
                Next
                If frm Is Nothing Then
                    frm = New FrmInvBatchItem
                    frm.Tag = app_code
                    If isMdiChild Then
                        frm.MdiParent = Me
                    End If
                    AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted
                End If
                frm.WindowState = FormWindowState.Maximized
                frm.Show()
            Case "TreatBalance"
                For Each item In Me.MdiChildren
                    If item.GetType() Is GetType(frm療程餘額查詢統計) Then
                        frm = item
                        frm.Activate()
                    End If
                Next
                If frm Is Nothing Then
                    frm = New frm療程餘額查詢統計
                    frm.Tag = app_code
                    If isMdiChild Then
                        frm.MdiParent = Me
                    End If
                    AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted
                End If
                frm.WindowState = FormWindowState.Maximized
                frm.Show()
            Case "PHOTOTOOL"
                For Each item In Me.MdiChildren
                    If item.GetType() Is GetType(PhotoMain) Then
                        frm = item
                        frm.Activate()
                    Else
                        item.WindowState = FormWindowState.Minimized
                    End If
                Next
                If frm Is Nothing Then
                    frm = New PhotoMain
                    frm.Tag = app_code
                    If isMdiChild Then
                        frm.MdiParent = Me
                    End If
                    AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted
                End If
                frm.Show()
            Case "NewCustImp"
                '匯入新客來源
                For Each item In Me.MdiChildren
                    If item.GetType() Is GetType(frm匯入客戶來源) Then
                        frm = item
                        frm.Activate()
                    End If
                Next
                If frm Is Nothing Then
                    frm = New frm匯入客戶來源
                    frm.Tag = app_code
                    If isMdiChild Then
                        frm.MdiParent = Me
                    End If
                    AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted
                End If
                frm.WindowState = FormWindowState.Maximized
                frm.Show()
            Case "MainMenu"
                If Me.ActiveMdiChild() IsNot Nothing Then
                    Me.ActiveMdiChild().WindowState = FormWindowState.Normal
                End If

                For Each item In Me.MdiChildren
                    If item.GetType() Is GetType(MainMenu) Then
                        frm = item
                        frm.Activate()
                    Else
                        item.WindowState = FormWindowState.Minimized
                    End If
                Next
                If frm Is Nothing Then
                    frm = New MainMenu
                    frm.Tag = app_code
                    If isMdiChild Then
                        frm.MdiParent = Me
                    End If
                    AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted
                End If
                frm.Show()
            Case "OrdPRec"
                For Each item In Me.MdiChildren
                    If item.GetType() Is GetType(HealItemSetting) Then
                        frm = item
                        frm.Activate()
                    End If
                Next
                If frm Is Nothing Then
                    frm = New HealItemSetting
                    frm.Tag = app_code
                    If isMdiChild Then
                        frm.MdiParent = Me
                    End If
                    AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted
                    AddHandler CType(frm, HealItemSetting).OnSendMessage, AddressOf onSendMessage
                End If
                frm.WindowState = FormWindowState.Maximized
                frm.Show()

                'Dim frm As New HealItemSetting
                'AddHandler frm.OnSendMessage, AddressOf onSendMessage
                'frm.ShowDialog(Me)
            Case "SharedPay"
                Dim frmRMenu As New frm收款分配選單
                If frmRMenu.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                    Dim order_num As String = ""
                    Select Case frmRMenu.SelectedForm
                        Case "FS"
                            Dim frmS As New frm未分配收款
                            frmS.ShowDialog(Me)
                        Case "ORD"
                            Dim frmS As New Selectors.frmSelectOrders
                            frmS.FormMode = Selectors.frmSelectOrders.enuFormMode.SelectMode
                            If frmS.ShowDialog() = Windows.Forms.DialogResult.OK Then
                                OrderHeader = frmS.returnOrder
                                order_num = OrderHeader.order_num
                            End If
                        Case "UNS"
                            Dim frmS As New frm未分配收款清單
                            frmS.chkCurrentUser.Checked = True
                            If frmS.ShowDialog() = Windows.Forms.DialogResult.OK Then
                                order_num = frmS.order_num
                            End If
                    End Select
                    If Not String.IsNullOrEmpty(order_num) Then
                        For Each item In Me.MdiChildren
                            If item.GetType() Is GetType(frm收款分配) Then
                                frm = item
                                frm.Activate()
                            End If
                        Next

                        If frm Is Nothing Then
                            frm = New frm收款分配(order_num)
                            frm.Tag = app_code
                            If isMdiChild Then
                                frm.MdiParent = Me
                            End If
                            AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted
                        End If
                        frm.WindowState = FormWindowState.Maximized
                        frm.Show()
                    End If
                End If



            Case "CurePrice"
                For Each item In Me.MdiChildren
                    If item.GetType() Is GetType(frm療程項目設定) Then
                        frm = item
                        frm.Activate()
                    End If
                Next
                If frm Is Nothing Then
                    frm = New frm療程項目設定
                    frm.Tag = app_code
                    If isMdiChild Then
                        frm.MdiParent = Me
                    End If
                    AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted
                    AddHandler CType(frm, frm療程項目設定).OnSendMessage, AddressOf onSendMessage
                End If
                frm.WindowState = FormWindowState.Maximized
                frm.Show()

                'For Each item In Me.MdiChildren
                '    If item.GetType() Is GetType(HealItemSetting) Then
                '        frm = item
                '        frm.Activate()
                '    End If
                'Next
                'If frm Is Nothing Then
                '    frm = New HealItemSetting
                '    frm.Tag = app_code
                '    If isMdiChild Then
                '        frm.MdiParent = Me
                '    End If
                '    AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted
                '    AddHandler CType(frm, HealItemSetting).OnSendMessage, AddressOf onSendMessage
                'End If
                'frm.WindowState = FormWindowState.Maximized
                'frm.Show()

                'Dim frm As New HealItemSetting
                'AddHandler frm.OnSendMessage, AddressOf onSendMessage
                'frm.ShowDialog(Me)
            Case "OrderFilter"

                frm = New frmOrderFilterMenu()
                frm.Tag = app_code
                If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                    Dim FrmName = CType(frm, frmOrderFilterMenu).SelectedForm
                    'frm.Dispose()
                    'frm = Nothing
                    'Dim frmFilter As Form = Nothing
                    'Select Case FrmName
                    '    Case "Setting"
                    '        frmFilter = New frmOrderFilter()
                    '    Case "Display"
                    '        frmFilter = New FrmOrderFilterDisplay()
                    'End Select

                    ''For Each item In Me.MdiChildren
                    ''    If item.GetType() Is GetType(frmOrderFilter) Then
                    ''        frm = item
                    ''        frm.Activate()
                    ''    End If
                    ''Next

                    'If frmFilter IsNot Nothing Then
                    '    frmFilter.Tag = app_code
                    '    'frmFilter.MdiParent = Me
                    '    'AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted
                    '    frmFilter.Show()
                    'End If
                End If

                'If frm Is Nothing Then
                '    frm = New frmOrderFilter
                '    frm.Tag = app_code
                '    If isMdiChild Then
                '        frm.MdiParent = Me
                '    End If
                '    AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted
                'End If
                'frm.WindowState = FormWindowState.Maximized
                'frm.Show()
            Case "Cust"
                For Each item In Me.MdiChildren
                    If item.GetType() Is GetType(F11_ExistingCustomer) Then
                        frm = item
                        frm.Activate()
                    End If
                Next
                If frm Is Nothing Then
                    frm = New F11_ExistingCustomer
                    frm.Tag = app_code
                    If isMdiChild Then
                        frm.MdiParent = Me
                    End If

                    AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted
                End If
                frm.WindowState = FormWindowState.Maximized
                frm.Show()
            Case "CustOrder"
                For Each item In Me.MdiChildren
                    If item.GetType() Is GetType(FrmProdOrderList) Then
                        frm = item
                        frm.Activate()
                    End If
                Next
                If frm Is Nothing Then
                    frm = New FrmProdOrderList
                    frm.Tag = app_code
                    If isMdiChild Then
                        frm.MdiParent = Me
                    End If
                    AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted
                End If
                frm.WindowState = FormWindowState.Maximized
                frm.Show()
            Case "CustSvc"
                For Each item In Me.MdiChildren
                    If item.GetType() Is GetType(FrmCustSvc) Then
                        frm = item
                        frm.Activate()
                    End If
                Next
                If frm Is Nothing Then
                    frm = New FrmCustSvc
                    frm.Tag = app_code
                    If isMdiChild Then
                        frm.MdiParent = Me
                    End If
                    AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted
                End If
                frm.WindowState = FormWindowState.Maximized
                frm.Show()
            Case "CustTran"
                For Each item In Me.MdiChildren
                    If item.GetType() Is GetType(FrmOrderSearch) Then
                        frm = item
                        frm.Activate()
                    End If
                Next
                If frm Is Nothing Then
                    frm = New FrmOrderSearch
                    frm.Tag = app_code
                    If isMdiChild Then
                        frm.MdiParent = Me
                    End If
                    AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted
                End If
                frm.WindowState = FormWindowState.Maximized
                frm.Show()
            Case "CustOrder"
                For Each item In Me.MdiChildren
                    If item.GetType() Is GetType(FrmProdOrderList) Then
                        frm = item
                        frm.Activate()
                    End If
                Next
                If frm Is Nothing Then
                    frm = New FrmProdOrderList
                    frm.Tag = app_code
                    If isMdiChild Then
                        frm.MdiParent = Me
                    End If
                    AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted
                End If
                frm.WindowState = FormWindowState.Maximized
                frm.Show()
            Case "CUSTSRCH"
                '客戶資料搜尋
                For Each item In Me.MdiChildren
                    If item.GetType() Is GetType(FrmCustSrch) Then
                        frm = item
                        item.Activate()
                    End If
                Next
                If frm Is Nothing Then
                    frm = New FrmCustSrch
                    frm.Tag = app_code

                    If isMdiChild Then
                        frm.MdiParent = Me
                    End If
                    AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted
                End If
                frm.WindowState = FormWindowState.Maximized
                frm.Show()
            Case "COrdFind"
                '客戶訂單搜尋
                For Each item In Me.MdiChildren
                    If item.GetType() Is GetType(FrmCustOrdSearch) Then
                        frm = item
                        frm.Activate()
                    End If
                Next
                If frm Is Nothing Then
                    frm = New FrmCustOrdSearch
                    frm.Tag = app_code
                    If isMdiChild Then
                        frm.MdiParent = Me
                    End If
                    AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted
                End If
                frm.WindowState = FormWindowState.Maximized
                frm.Show()
            Case "CSrvTrace"
                '客戶服務追蹤
                For Each item In Me.MdiChildren
                    If item.GetType() Is GetType(frmCustServiceTrace) Then
                        frm = item
                        frm.Activate()
                    End If
                Next
                If frm Is Nothing Then
                    frm = New frmCustServiceTrace
                    frm.Tag = app_code
                    If isMdiChild Then
                        frm.MdiParent = Me
                    End If
                    AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted
                End If
                frm.WindowState = FormWindowState.Maximized
                frm.Show()
            Case "App"
                For Each item In Me.MdiChildren
                    If item.GetType() Is GetType(frmAppointment) Then
                        frm = item
                        frm.Activate()
                    End If
                Next
                If frm Is Nothing Then
                    frm = New frmAppointment
                    frm.Tag = app_code
                    If isMdiChild Then
                        frm.MdiParent = Me
                    End If
                    AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted
                End If
                frm.WindowState = FormWindowState.Maximized
                frm.Show(Me)
            Case "ModApp"
                For Each item In Me.MdiChildren
                    If item.GetType() Is GetType(FrmAppointmentSearch) Then
                        frm = item
                        frm.Activate()
                    End If
                Next
                If frm Is Nothing Then
                    frm = New FrmAppointmentSearch
                    frm.Tag = app_code
                    If isMdiChild Then
                        frm.MdiParent = Me
                    End If
                    AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted
                End If
                frm.WindowState = FormWindowState.Maximized
                frm.Show()
            Case "AppConfirm"
                For Each item In Me.MdiChildren
                    If item.GetType() Is GetType(FrmAppointmentConfirm) Then
                        frm = item
                        frm.Activate()
                    End If
                Next
                If frm Is Nothing Then
                    frm = New FrmAppointmentConfirm
                    frm.Tag = app_code
                    If isMdiChild Then
                        frm.MdiParent = Me
                    End If
                    AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted
                End If
                frm.WindowState = FormWindowState.Maximized
                frm.Show()
            Case "Hol"
                For Each item In Me.MdiChildren
                    If item.GetType() Is GetType(frmDutyOff) Then
                        frm = item
                        frm.Activate()
                    End If
                Next
                If frm Is Nothing Then
                    frm = New frmDutyOff
                    frm.Tag = app_code
                    If isMdiChild Then
                        frm.MdiParent = Me
                    End If
                    AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted
                End If
                frm.WindowState = FormWindowState.Maximized
                frm.Show()
            Case "InvAudit"
                For Each item In Me.MdiChildren
                    If item.GetType() Is GetType(frm庫存盤點更新) Then
                        frm = item
                        frm.Activate()
                        Exit For
                    End If
                Next
                If frm Is Nothing Then
                    frm = New frm庫存盤點更新
                    frm.Tag = app_code
                    If isMdiChild Then
                        frm.MdiParent = Me
                    End If
                    AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted
                End If
                frm.WindowState = FormWindowState.Maximized
                frm.Show()
            Case "InvQuery"
                For Each item In Me.MdiChildren
                    If item.GetType() Is GetType(frm庫存查詢) Then
                        frm = item
                        frm.Activate()
                        Exit For
                    End If
                Next
                If frm Is Nothing Then
                    frm = New frm庫存查詢
                    frm.Tag = app_code
                    If isMdiChild Then
                        frm.MdiParent = Me
                    End If
                    AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted
                End If
                frm.WindowState = FormWindowState.Maximized
                frm.Show()

            Case "InvCrdCfm"
                frm = New frmInvCoordMenu
                frm.Tag = app_code
                If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                    Dim FrmName = CType(frm, frmInvCoordMenu).SelectedForm
                    frm.Dispose()
                    frm = Nothing

                    Select Case FrmName
                        Case "SHIP"
                            frm = New frm調貨確認單(frm調貨確認單.enuFormMode.SHIP)
                        Case "REC"
                            frm = New frm調貨確認單(frm調貨確認單.enuFormMode.REC)
                    End Select
                    If frm IsNot Nothing Then
                        frm.Tag = app_code
                        frm.MdiParent = Me
                        AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted
                        frm.Show()
                    End If
                End If
            Case "OrdRpt"
                frm = New frmOrdRptMenu()
                frm.Tag = app_code
                If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                    Dim FrmName = CType(frm, frmOrdRptMenu).SelectedForm
                    frm.Dispose()
                    frm = Nothing

                    Select Case FrmName
                        Case "白單"
                            frm = New frm白單收據維護(frm白單收據維護.enuFormType.SHEET)
                        Case "收據"
                            frm = New frm白單收據維護(frm白單收據維護.enuFormType.RECEIPT)
                    End Select
                    If frm IsNot Nothing Then
                        frm.Tag = app_code
                        frm.MdiParent = Me
                        AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted
                        frm.Show()
                    End If
                End If
            Case "InvClaim"
                frm = New frmClaimOperation
                frm.Tag = app_code
                If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                    Dim FrmName = CType(frm, frmClaimOperation).SelectedForm
                    frm.Dispose()
                    frm = Nothing

                    Select Case FrmName
                        Case "ORD"
                            frm = New frmOrdClaimOperation With {.Dock = .WindowState = FormWindowState.Maximized}
                        Case "PROD"
                            frm = New frmInvRetrieving With {.Dock = .WindowState = FormWindowState.Maximized}
                        Case "QRY"
                            frm = New frmOrdClaimSearch
                    End Select
                    If frm IsNot Nothing Then
                        frm.Tag = app_code
                        frm.MdiParent = Me
                        AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted
                        frm.WindowState = FormWindowState.Maximized
                        frm.Show()
                    End If
                End If
            Case "OrdCreate"
                '訂單建立
                For Each item In Me.MdiChildren
                    If item.GetType() Is GetType(frmTreatSuggest) Then
                        frm = item
                        frm.Activate()
                    End If
                Next
                If frm Is Nothing Then
                    frm = New frmTreatSuggest
                    frm.Tag = app_code
                    If isMdiChild Then
                        frm.MdiParent = Me
                    End If
                    AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted
                End If
                OrderFactory.CurrentFormMode = Factory.enuFormMode.Create
                CurrentCustomer.instance.ClearCustomerInfo()
                frm.WindowState = FormWindowState.Maximized
                CType(frm, frmTreatSuggest).ShowUserControl(frmTreatSuggest.enuTreatMode.Agreement)

                OrderHeader = Nothing
                OrderItems = Nothing
                ProdItems = Nothing
                orderPayments = Nothing
                frm.Show()
            Case "Register"
                For Each item In Me.MdiChildren
                    If item.GetType() Is GetType(FrmSignInList) Then
                        frm = item
                        frm.Activate()
                    End If
                Next
                If frm Is Nothing Then
                    frm = New FrmSignInList
                    frm.Tag = app_code
                    If isMdiChild Then
                        frm.MdiParent = Me
                    End If
                    AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted
                End If
                frm.WindowState = FormWindowState.Maximized
                frm.Show()
            Case "DrOpView"
                'MessageBox.Show(LanguageTo("此功能尚未完成"), LanguageTo("系統提示"), MessageBoxButtons.OK)
                'Exit Sub
                For Each item In Me.MdiChildren
                    If item.GetType() Is GetType(frm醫師操作記錄檢視) Then
                        frm = item
                        frm.Activate()
                        Exit For
                    End If
                Next
                If frm Is Nothing Then
                    frm = New frm醫師操作記錄檢視
                    frm.Tag = app_code
                    If isMdiChild Then
                        frm.MdiParent = Me
                    End If
                    AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted
                End If
                frm.WindowState = FormWindowState.Maximized
                frm.Show()
            Case "CureHist"
                For Each item In Me.MdiChildren
                    If item.GetType() Is GetType(Frm療程記錄) Then
                        frm = item
                        frm.Activate()
                        Exit For
                    End If
                Next
                If frm Is Nothing Then
                    frm = New Frm療程記錄
                    frm.Tag = app_code
                    If isMdiChild Then
                        frm.MdiParent = Me
                    End If
                    AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted
                End If
                frm.WindowState = FormWindowState.Maximized
                frm.Show()

                'For Each item In Me.MdiChildren
                '    If item.GetType() Is GetType(FrmTreatSearch) Then
                '        frm = item
                '        frm.Activate()
                '    End If
                'Next
                'If frm Is Nothing Then
                '    frm = New FrmTreatSearch
                '    frm.Tag = app_code
                '    If isMdiChild Then
                '        frm.MdiParent = Me
                '    End If
                '    AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted
                'End If
                'frm.WindowState = FormWindowState.Maximized
                'frm.Show()
            Case "LogStat"
                '療程記錄統計
                For Each item In Me.MdiChildren
                    If item.GetType() Is GetType(frm療程記錄統計) Then
                        frm = item
                        frm.Activate()
                        Exit For
                    End If
                Next
                If frm Is Nothing Then
                    frm = New frm療程記錄統計
                    frm.Tag = app_code
                    If isMdiChild Then
                        frm.MdiParent = Me
                    End If
                    AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted
                End If
                frm.WindowState = FormWindowState.Maximized
                frm.Show()
            Case "logsrch"
                For Each item In Me.MdiChildren
                    If item.GetType() Is GetType(Frm療程記錄查詢) Then
                        frm = item
                        frm.Activate()
                    End If
                Next
                If frm Is Nothing Then
                    frm = New Frm療程記錄查詢
                    frm.Tag = app_code
                    If isMdiChild Then
                        frm.MdiParent = Me
                    End If
                    AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted
                End If
                frm.WindowState = FormWindowState.Maximized
                frm.Show()
            Case "Sup"
                For Each item In Me.MdiChildren
                    If item.GetType() Is GetType(frmSupplier) Then
                        frm = item
                        frm.Activate()
                    End If
                Next
                If frm Is Nothing Then
                    frm = New frmSupplier
                    frm.Tag = app_code
                    If isMdiChild Then
                        frm.MdiParent = Me
                    End If
                    AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted
                End If
                frm.WindowState = FormWindowState.Maximized
                frm.Show()
            Case "Prod"
                For Each item In Me.MdiChildren
                    If item.GetType() Is GetType(frmProductList) Then
                        frm = item
                        frm.Activate()
                    End If
                Next
                If frm Is Nothing Then
                    frm = New frmProductList
                    frm.Tag = app_code
                    If isMdiChild Then
                        frm.MdiParent = Me
                    End If
                    AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted
                End If
                frm.WindowState = FormWindowState.Maximized
                frm.Show()
            Case "Pos"
                For Each item In Me.MdiChildren
                    If item.GetType() Is GetType(frmPOSList) Then
                        frm = item
                        frm.Activate()
                    End If
                Next
                If frm Is Nothing Then
                    frm = New frmPOSList
                    frm.Tag = app_code
                    If isMdiChild Then
                        frm.MdiParent = Me
                    End If
                    AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted
                End If
                frm.WindowState = FormWindowState.Maximized
                frm.Show()
            Case "Rec"
                For Each item In Me.MdiChildren
                    If item.GetType() Is GetType(frmReceiving) Then
                        frm = item
                        frm.Activate()
                    End If
                Next
                If frm Is Nothing Then
                    frm = New frmReceiving
                    frm.Tag = app_code
                    If isMdiChild Then
                        frm.MdiParent = Me
                    End If
                    AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted
                End If
                frm.WindowState = FormWindowState.Maximized
                frm.Show()
            Case "RPT"
                For Each item In Me.MdiChildren
                    If item.GetType() Is GetType(frmReportList) Then
                        frm = item
                        frm.Activate()
                    End If
                Next
                If frm Is Nothing Then
                    frm = New frmReportList
                    frm.Tag = app_code
                    If isMdiChild Then
                        frm.MdiParent = Me
                    End If
                    AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted
                End If
                frm.WindowState = FormWindowState.Maximized
                frm.Show()
            Case "BonusCalc"
                My.Forms.frmBonusMaintain.ShowDialog()
            Case "CommConfig"
                For Each item In Me.MdiChildren
                    If item.GetType() Is GetType(frmCommConfig) Then
                        frm = item
                        frm.Activate()
                    End If
                Next
                If frm Is Nothing Then
                    frm = New frmCommConfig
                    frm.Tag = app_code
                    If isMdiChild Then
                        frm.MdiParent = Me
                    End If
                    AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted
                End If
                frm.WindowState = FormWindowState.Maximized
                frm.Show()
            Case "CustSrch1", "CustSrch2", "CustSrch3", "CustSrch4", "CustSrch5", "CustSrch6"
                For Each item In Me.MdiChildren
                    If item.GetType() Is GetType(FrmCustSrch) Then
                        frm = item
                        frm.Activate()
                    End If
                Next
                If frm Is Nothing Then
                    frm = New FrmCustSrch
                    frm.Tag = app_code
                    If isMdiChild Then
                        frm.MdiParent = Me
                    End If
                    AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted
                End If
                'Select Case app_code.Substring(app_code.Length - 1, 1)
                '    Case "1"
                '    Case "2"
                '    Case "3"
                '    Case "4"
                '    Case "5"
                'End Select

                If frm.GetType() Is GetType(FrmCustSrch) Then
                    CType(frm, FrmCustSrch).SwitchTab(app_code.Substring(app_code.Length - 1, 1))
                End If

                frm.WindowState = FormWindowState.Maximized
                frm.Show()
            Case "OrdConf"
                '訂單核審
                For Each item In Me.MdiChildren
                    If item.GetType() Is GetType(FrmOrderConfirm) Then
                        frm = item
                        frm.Activate()
                    End If
                Next
                If frm Is Nothing Then
                    frm = New FrmOrderConfirm
                    frm.Tag = app_code
                    If isMdiChild Then
                        frm.MdiParent = Me
                    End If
                    AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted
                End If
                frm.WindowState = FormWindowState.Maximized
                frm.Show()
            Case "FinRec"
                '收款作業
                For Each item In Me.MdiChildren
                    If item.GetType() Is GetType(FrmReceivableConfirm) Then
                        frm = item
                        frm.Activate()
                    End If
                Next
                If frm Is Nothing Then
                    frm = New FrmReceivableConfirm
                    frm.Tag = app_code
                    If isMdiChild Then
                        frm.MdiParent = Me
                    End If
                    AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted
                End If
                frm.WindowState = FormWindowState.Maximized
                frm.Show()
            Case "SafeStock"
                '安全庫存量
                For Each item In Me.MdiChildren
                    If item.GetType() Is GetType(frmInvSafeStock) Then
                        frm = item
                        frm.Activate()
                    End If
                Next
                If frm Is Nothing Then
                    frm = New frmInvSafeStock
                    frm.Tag = app_code
                    If isMdiChild Then
                        frm.MdiParent = Me
                    End If
                    AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted
                End If
                frm.WindowState = FormWindowState.Maximized
                frm.Show()
            Case "ProdSale"
                '保養品銷售查詢
                For Each item In Me.MdiChildren
                    If item.GetType() Is GetType(frmProdSaleStat) Then
                        frm = item
                        frm.Activate()
                    End If
                Next
                If frm Is Nothing Then
                    frm = New frmProdSaleStat
                    frm.Tag = app_code
                    If isMdiChild Then
                        frm.MdiParent = Me
                    End If
                    AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted
                End If
                frm.WindowState = FormWindowState.Maximized
                frm.Show()
            Case "CommStat"
                '獎金資訊
                For Each item In Me.MdiChildren
                    If item.GetType() Is GetType(frmCommViewer) Then
                        frm = item
                        frm.Activate()
                    End If
                Next
                If frm Is Nothing Then
                    frm = New frmCommViewer
                    frm.Tag = app_code
                    If isMdiChild Then
                        frm.MdiParent = Me
                    End If
                    AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted
                End If
                frm.WindowState = FormWindowState.Maximized
                frm.Show()
            Case "SummBonus"
                '獎金檢視(總表)
                For Each item In Me.MdiChildren
                    If item.GetType() Is GetType(frm總表業績檢視) Then
                        frm = item
                        frm.Activate()
                    End If
                Next

                If frm IsNot Nothing Then
                    frm.Dispose()
                    frm = Nothing
                End If

                frm = New frm總表業績檢視()
                frm.Tag = app_code
                If isMdiChild Then
                    frm.MdiParent = Me
                End If
                AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted

                frm.WindowState = FormWindowState.Maximized
                frm.Show()
            Case "OpSummBonus"
                '工獎檢視(總表)
                For Each item In Me.MdiChildren
                    If item.GetType() Is GetType(frm工獎檢視總表) Then
                        frm = item
                        frm.Activate()
                    End If
                Next

                If frm IsNot Nothing Then
                    frm.Dispose()
                    frm = Nothing
                End If

                frm = New frm工獎檢視總表()
                frm.Tag = app_code
                If isMdiChild Then
                    frm.MdiParent = Me
                End If
                AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted

                frm.WindowState = FormWindowState.Maximized
                frm.Show()
            Case "OpSummBonusP"
                '工獎檢視(個人)
                For Each item In Me.MdiChildren
                    If item.GetType() Is GetType(frm工獎檢視個人) Then
                        frm = item
                        frm.Activate()
                    End If
                Next

                If frm IsNot Nothing Then
                    frm.Dispose()
                    frm = Nothing
                End If

                frm = New frm工獎檢視個人()
                frm.Tag = app_code
                If isMdiChild Then
                    frm.MdiParent = Me
                End If
                AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted

                frm.WindowState = FormWindowState.Maximized
                frm.Show()
            Case "OrdClose"
                '結案作業
                For Each item In Me.MdiChildren
                    If item.GetType() Is GetType(FrmOrderClosing) Then
                        frm = item
                        frm.Activate()
                    End If
                Next
                If frm Is Nothing Then
                    frm = New FrmOrderClosing
                    frm.Tag = app_code
                    If isMdiChild Then
                        frm.MdiParent = Me
                    End If
                    AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted
                End If
                frm.WindowState = FormWindowState.Maximized
                frm.Show()
            Case "ImgDemo"
                '療程成果展示系統
                For Each item In Me.MdiChildren
                    If item.GetType() Is GetType(frmImagDemoViewer) Then
                        frm = item
                        frm.Activate()
                    End If
                Next
                If frm Is Nothing Then
                    frm = New frmImagDemoViewer
                    frm.Tag = app_code
                    If isMdiChild Then
                        frm.MdiParent = Me
                    End If
                    AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted
                End If
                frm.WindowState = FormWindowState.Maximized
                frm.Show()
            Case "CustAnal"
                '客戶分析
                For Each item In Me.MdiChildren
                    If item.GetType() Is GetType(FrmCustAnalysis) Then
                        frm = item
                        frm.Activate()
                    End If
                Next
                If frm Is Nothing Then
                    frm = New FrmCustAnalysis
                    frm.Tag = app_code
                    If isMdiChild Then
                        frm.MdiParent = Me
                    End If
                    AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted
                End If
                frm.WindowState = FormWindowState.Maximized
                frm.Show()
            Case "FinAccSrch"
                '入帳查詢
                For Each item In Me.MdiChildren
                    If item.GetType() Is GetType(FrmConfirmSearch) Then
                        frm = item
                        frm.Activate()
                    End If
                Next
                If frm Is Nothing Then
                    frm = New FrmConfirmSearch
                    frm.Tag = app_code
                    If isMdiChild Then
                        frm.MdiParent = Me
                    End If
                    AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted
                End If
                frm.WindowState = FormWindowState.Maximized
                frm.Show()
            Case "FinActSrch"
                '實收查詢
                For Each item In Me.MdiChildren
                    If item.GetType() Is GetType(FrmActualSearch) Then
                        frm = item
                        frm.Activate()
                    End If
                Next
                If frm Is Nothing Then
                    frm = New FrmActualSearch
                    frm.Tag = app_code
                    If isMdiChild Then
                        frm.MdiParent = Me
                    End If
                    AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted
                End If
                frm.WindowState = FormWindowState.Maximized
                frm.Show()
            Case "FinActSrchAcc"
                '實收查詢(會計)
                For Each item In Me.MdiChildren
                    If item.GetType() Is GetType(FrmActualSearchAcc) Then
                        frm = item
                        frm.Activate()
                    End If
                Next
                If frm Is Nothing Then
                    frm = New FrmActualSearchAcc
                    frm.Tag = app_code
                    If isMdiChild Then
                        frm.MdiParent = Me
                    End If
                    AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted
                End If
                frm.WindowState = FormWindowState.Maximized
                frm.Show()
            Case "FinActSrchDaily"
                '實收查詢(當日)
                For Each item In Me.MdiChildren
                    If item.GetType() Is GetType(FrmActualSearchDaily) Then
                        frm = item
                        frm.Activate()
                    End If
                Next
                If frm Is Nothing Then
                    frm = New FrmActualSearchDaily
                    frm.Tag = app_code
                    If isMdiChild Then
                        frm.MdiParent = Me
                    End If
                    AddHandler frm.FormClosed, AddressOf OnFormClosedCompleted
                End If
                frm.WindowState = FormWindowState.Maximized
                frm.Show()
            Case "OrdUpd"
                Dim frmS As New Selectors.frmSelectOrders
                frmS.FormMode = Selectors.frmSelectOrders.enuFormMode.ModifyMode
                AddHandler frmS.FormClosed, AddressOf OnFormClosedCompleted
                If frmS.ShowDialog() = Windows.Forms.DialogResult.OK Then
                    OrderHeader = Nothing
                    OrderItems = Nothing
                    ProdItems = Nothing
                    orderPayments = Nothing

                    OrderHeader = frmS.returnOrder
                    Dim order_num As String = OrderHeader.order_num
                    Dim frmO = New frmOrderSheet()
                    AddHandler frmO.FormClosed, AddressOf OnFormClosedCompleted

                    frmO.ShowOrderInfo(order_num)
                    frmO.Show(Me)
                End If
        End Select
    End Sub

    Public Sub OnFeatureBrowserFormClosed(ByVal sender As Object, ByVal e As FormClosedEventArgs)
        BackToMain()
    End Sub

    Private Sub bwLoadMenu_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadMenu.DoWork
        Dim lst = BeautyBase.AppPermissions.instance.GetAppList
        Dim layoutLst = BeautyBase.AppPermissions.instance.GetLayoutList


        Dim dic As New Dictionary(Of String, Object)
        dic.Add("app", lst)
        dic.Add("layout", layoutLst)
        e.Result = dic

        'Dim subItem As ToolStripMenuItem


    End Sub

    Dim pb As New frmLoadingData
    Private Sub bwLoadMenu_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadMenu.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim dic As Dictionary(Of String, Object) = e.Result
                        Dim lst As List(Of software) = dic("app")
                        Dim layoutLst As List(Of menu_layout) = dic("layout")
                        Dim strGroup As String
                        For Each itm In lst.Where(Function(p) p.lvl = 0).OrderBy(Function(p) p.subItem).Distinct()
                            strGroup = itm.app_group

                            If itm.is_menu Then
                                Dim obj As PopupMenuTool = New PopupMenuTool("mnu" & itm.app_code)
                                If UltraToolbarsManager1.Tools.Exists(obj.Key) Then
                                    Continue For
                                End If
                                UltraToolbarsManager1.Tools.Add(obj)
                                GetMenuItem(obj, itm, lst, layoutLst)
                                CType(UltraToolbarsManager1.Toolbars(0).Tools("mnuApps"), PopupMenuTool).Tools.AddTool(obj.Key)
                            Else
                                Dim toolObj As ButtonTool = New ButtonTool(itm.app_code)
                                UltraToolbarsManager1.Tools.Add(toolObj)
                                GetMenuItem(toolObj, itm, lst, layoutLst)
                                CType(UltraToolbarsManager1.Toolbars(0).Tools("mnuApps"), PopupMenuTool).Tools.AddTool(toolObj.Key)
                            End If
                        Next

                    End Sub)
    End Sub

    Private Sub bwInitLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwInitLoad.DoWork
        LookupFactory.LoadSysColors()
    End Sub

    Private Sub bwCheckNewVersion_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwCheckNewVersion.DoWork
        Dim info As UpdateCheckInfo = Nothing
        If (ApplicationDeployment.IsNetworkDeployed) Then
            Dim AD As ApplicationDeployment = ApplicationDeployment.CurrentDeployment

            Try
                info = AD.CheckForDetailedUpdate()
            Catch dde As DeploymentDownloadException
                MessageBox.Show("The new version of the application cannot be downloaded at this time. " + ControlChars.Lf & ControlChars.Lf & "Please check your network connection, or try again later. Error: " + dde.Message)
                Return
            Catch ioe As InvalidOperationException
                MessageBox.Show("This application cannot be updated. It is likely not a ClickOnce application. Error: " & ioe.Message)
                Return
            End Try
            e.Result = info
        End If
    End Sub

    Private Sub bwCheckNewVersion_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwCheckNewVersion.RunWorkerCompleted
        BeginInvoke(New MethodInvoker(Sub()

                                          Dim info As UpdateCheckInfo = e.Result
                                          If info IsNot Nothing Then
                                              If (info.UpdateAvailable) Then
                                                  MessageBox.Show(String.Format("偵測到有更新版本[{0}], 系統會自動更新後重新開啟", info.AvailableVersion.ToString()), "版本更新提示", MessageBoxButtons.OK)
                                                  Dim frm As New frm更新版本
                                                  If frm.ShowDialog() = Windows.Forms.DialogResult.OK Then
                                                      Application.Restart()
                                                  End If
                                              Else
                                                  If CheckVersionFromMenu = True Then
                                                      MessageBox.Show("目前無可更新的版本", "版本檢查", MessageBoxButtons.OK)
                                                  Else
                                                      InitialLoad()
                                                  End If
                                              End If
                                          Else
                                              InitialLoad()
                                          End If

                                      End Sub))
    End Sub

    Sub InitialLoad()
        Dim loginObj As New login
        loginObj.ShowDialog(Me)
        is_exit = True

        If BeautyBase.CurrentUser.instance.LoginInfo IsNot Nothing Then
            InitLoad()
            My.Forms.Root.Tag = "Root"
            My.Forms.Root.MdiParent = Me
            My.Forms.Root.Show()
            bwInitLoad.RunWorkerAsync()
            bwLoadMenu.RunWorkerAsync()
            Me.WindowState = FormWindowState.Maximized
            Me.Show()
        Else
            Application.Exit()
        End If

        UpdateMainTitle()

        If BeautyBase.Factory.IdleTimeoutEnabled _
            AndAlso Not Factory.ExcludeAutoLogout Then
            BeautyBase.Factory.IdleTimer.Start()
        Else
            BeautyBase.Factory.IdleTimer.Stop()
        End If

        DebugTestForm()

        'NormalRun()
    End Sub


    Private Sub UltraToolbarsManager1_MouseEnterElement(sender As Object, e As UIElementEventArgs) Handles UltraToolbarsManager1.MouseEnterElement

    End Sub

    Private Sub main_MouseEnter(sender As Object, e As EventArgs) Handles Me.MouseEnter

    End Sub

    Private Sub main_MouseHover(sender As Object, e As EventArgs) Handles Me.MouseHover

    End Sub

    Private Sub main_MouseMove(sender As Object, e As MouseEventArgs) Handles Me.MouseMove

    End Sub

    Private Sub main_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        ResetIdleTime()


        If e.Modifiers = (Keys.Control Or Keys.Shift) Then
            If e.KeyCode = Keys.P Then
                IsPowerUp = Not IsPowerUp
                UpdateFormTitle()
            End If
        End If
    End Sub

    Sub UpdateFormTitle()
        If IsPowerUp Then
            UltraToolbarsManager1.Tools("回報問題").SharedProps.AppearancesSmall.Appearance.BackColor = Drawing.Color.FromArgb(255, 204, 204, 255)
        Else
            UltraToolbarsManager1.Tools("回報問題").SharedProps.AppearancesSmall.Appearance.BackColor = Drawing.Color.FromArgb(255, 255, 204, 204)
        End If
    End Sub

    'Function NormalRun() As Boolean
    '    Dim retVal As Boolean = True
    '    retVal = Not isDebug

    '    Return retVal
    'End Function

    Public Shared Sub ApplyAppStyle(typeNum As Integer)
        StyleManager.Reset()
        If typeNum <> 0 Then
            Dim islFile As String = "Styles\"
            Select Case typeNum
                Case 1
                    islFile &= "IG.isl"
                Case 2
                    islFile &= "TheBlues.isl"
                Case 3
                    islFile &= "FlatNature.isl"
                Case 4
                    islFile &= "Red_No_pill.isl"
                Case 5
                    islFile &= "BlackStyleSet.isl"
                Case 6
                    islFile &= "MenuButton.isl"
            End Select
            Infragistics.Win.AppStyling.StyleManager.Load(islFile, True)
        End If

    End Sub
End Class
