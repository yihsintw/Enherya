<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class login
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(login))
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.login_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.UltraButton1 = New Infragistics.Win.Misc.UltraButton()
        Me.lblUserPass = New Infragistics.Win.Misc.UltraLabel()
        Me.txtPass = New System.Windows.Forms.TextBox()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.UltraButton2 = New Infragistics.Win.Misc.UltraButton()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtUserName = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnExit = New Infragistics.Win.Misc.UltraButton()
        Me.btnLogin = New Infragistics.Win.Misc.UltraButton()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.UltraFormManager1 = New Infragistics.Win.UltraWinForm.UltraFormManager(Me.components)
        Me._login_UltraFormManager_Dock_Area_Left = New Infragistics.Win.UltraWinForm.UltraFormDockArea()
        Me._login_UltraFormManager_Dock_Area_Right = New Infragistics.Win.UltraWinForm.UltraFormDockArea()
        Me._login_UltraFormManager_Dock_Area_Top = New Infragistics.Win.UltraWinForm.UltraFormDockArea()
        Me._login_UltraFormManager_Dock_Area_Bottom = New Infragistics.Win.UltraWinForm.UltraFormDockArea()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.lblConnStr = New Infragistics.Win.Misc.UltraLabel()
        Me.lblVer = New Infragistics.Win.Misc.UltraLabel()
        Me.btnChangeServer = New Infragistics.Win.Misc.UltraButton()
        Me.bwLogin = New System.ComponentModel.BackgroundWorker()
        Me.login_Fill_Panel.ClientArea.SuspendLayout
        Me.login_Fill_Panel.SuspendLayout
        Me.Panel3.SuspendLayout
        Me.Panel2.SuspendLayout
        CType(Me.txtUserName,System.ComponentModel.ISupportInitialize).BeginInit
        Me.Panel1.SuspendLayout
        CType(Me.PictureBox1,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.UltraFormManager1,System.ComponentModel.ISupportInitialize).BeginInit
        Me.Panel4.SuspendLayout
        Me.SuspendLayout
        '
        'login_Fill_Panel
        '
        '
        'login_Fill_Panel.ClientArea
        '
        Me.login_Fill_Panel.ClientArea.Controls.Add(Me.Panel3)
        Me.login_Fill_Panel.ClientArea.Controls.Add(Me.Panel2)
        Me.login_Fill_Panel.ClientArea.Controls.Add(Me.Panel1)
        Me.login_Fill_Panel.ClientArea.Controls.Add(Me.PictureBox1)
        Me.login_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        resources.ApplyResources(Me.login_Fill_Panel, "login_Fill_Panel")
        Me.login_Fill_Panel.Name = "login_Fill_Panel"
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.UltraButton1)
        Me.Panel3.Controls.Add(Me.lblUserPass)
        Me.Panel3.Controls.Add(Me.txtPass)
        resources.ApplyResources(Me.Panel3, "Panel3")
        Me.Panel3.Name = "Panel3"
        '
        'UltraButton1
        '
        resources.ApplyResources(Me.UltraButton1, "UltraButton1")
        Me.UltraButton1.Name = "UltraButton1"
        '
        'lblUserPass
        '
        resources.ApplyResources(Appearance1, "Appearance1")
        resources.ApplyResources(Appearance1.FontData, "Appearance1.FontData")
        Appearance1.ForceApplyResources = "FontData|"
        Me.lblUserPass.Appearance = Appearance1
        resources.ApplyResources(Me.lblUserPass, "lblUserPass")
        Me.lblUserPass.Name = "lblUserPass"
        '
        'txtPass
        '
        resources.ApplyResources(Me.txtPass, "txtPass")
        Me.txtPass.Name = "txtPass"
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.UltraButton2)
        Me.Panel2.Controls.Add(Me.UltraLabel1)
        Me.Panel2.Controls.Add(Me.txtUserName)
        resources.ApplyResources(Me.Panel2, "Panel2")
        Me.Panel2.Name = "Panel2"
        '
        'UltraButton2
        '
        resources.ApplyResources(Me.UltraButton2, "UltraButton2")
        Me.UltraButton2.Name = "UltraButton2"
        '
        'UltraLabel1
        '
        resources.ApplyResources(Appearance2, "Appearance2")
        resources.ApplyResources(Appearance2.FontData, "Appearance2.FontData")
        Appearance2.ForceApplyResources = "FontData|"
        Me.UltraLabel1.Appearance = Appearance2
        resources.ApplyResources(Me.UltraLabel1, "UltraLabel1")
        Me.UltraLabel1.Name = "UltraLabel1"
        '
        'txtUserName
        '
        resources.ApplyResources(Me.txtUserName, "txtUserName")
        Me.txtUserName.Name = "txtUserName"
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.btnExit)
        Me.Panel1.Controls.Add(Me.btnLogin)
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Name = "Panel1"
        '
        'btnExit
        '
        resources.ApplyResources(Appearance3, "Appearance3")
        Appearance3.TextTrimming = Infragistics.Win.TextTrimming.None
        resources.ApplyResources(Appearance3.FontData, "Appearance3.FontData")
        Appearance3.ForceApplyResources = "FontData|"
        Me.btnExit.Appearance = Appearance3
        Me.btnExit.DialogResult = System.Windows.Forms.DialogResult.Cancel
        resources.ApplyResources(Me.btnExit, "btnExit")
        Me.btnExit.Name = "btnExit"
        Me.btnExit.StyleLibraryName = "MenuButton"
        '
        'btnLogin
        '
        resources.ApplyResources(Appearance4, "Appearance4")
        resources.ApplyResources(Appearance4.FontData, "Appearance4.FontData")
        Appearance4.ForceApplyResources = "FontData|"
        Me.btnLogin.Appearance = Appearance4
        resources.ApplyResources(Me.btnLogin, "btnLogin")
        Me.btnLogin.Name = "btnLogin"
        Me.btnLogin.StyleLibraryName = "MenuButton"
        '
        'PictureBox1
        '
        resources.ApplyResources(Me.PictureBox1, "PictureBox1")
        Me.PictureBox1.Image = Global.Clinic13.My.Resources.Resources.logo
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.TabStop = false
        '
        'UltraFormManager1
        '
        Me.UltraFormManager1.Form = Me
        '
        '_login_UltraFormManager_Dock_Area_Left
        '
        Me._login_UltraFormManager_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._login_UltraFormManager_Dock_Area_Left.BackColor = System.Drawing.Color.FromArgb(CType(CType(191,Byte),Integer), CType(CType(219,Byte),Integer), CType(CType(255,Byte),Integer))
        Me._login_UltraFormManager_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinForm.DockedPosition.Left
        Me._login_UltraFormManager_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        Me._login_UltraFormManager_Dock_Area_Left.FormManager = Me.UltraFormManager1
        Me._login_UltraFormManager_Dock_Area_Left.InitialResizeAreaExtent = 4
        resources.ApplyResources(Me._login_UltraFormManager_Dock_Area_Left, "_login_UltraFormManager_Dock_Area_Left")
        Me._login_UltraFormManager_Dock_Area_Left.Name = "_login_UltraFormManager_Dock_Area_Left"
        '
        '_login_UltraFormManager_Dock_Area_Right
        '
        Me._login_UltraFormManager_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._login_UltraFormManager_Dock_Area_Right.BackColor = System.Drawing.Color.FromArgb(CType(CType(191,Byte),Integer), CType(CType(219,Byte),Integer), CType(CType(255,Byte),Integer))
        Me._login_UltraFormManager_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinForm.DockedPosition.Right
        Me._login_UltraFormManager_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        Me._login_UltraFormManager_Dock_Area_Right.FormManager = Me.UltraFormManager1
        Me._login_UltraFormManager_Dock_Area_Right.InitialResizeAreaExtent = 4
        resources.ApplyResources(Me._login_UltraFormManager_Dock_Area_Right, "_login_UltraFormManager_Dock_Area_Right")
        Me._login_UltraFormManager_Dock_Area_Right.Name = "_login_UltraFormManager_Dock_Area_Right"
        '
        '_login_UltraFormManager_Dock_Area_Top
        '
        Me._login_UltraFormManager_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._login_UltraFormManager_Dock_Area_Top.BackColor = System.Drawing.Color.FromArgb(CType(CType(191,Byte),Integer), CType(CType(219,Byte),Integer), CType(CType(255,Byte),Integer))
        Me._login_UltraFormManager_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinForm.DockedPosition.Top
        Me._login_UltraFormManager_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        Me._login_UltraFormManager_Dock_Area_Top.FormManager = Me.UltraFormManager1
        resources.ApplyResources(Me._login_UltraFormManager_Dock_Area_Top, "_login_UltraFormManager_Dock_Area_Top")
        Me._login_UltraFormManager_Dock_Area_Top.Name = "_login_UltraFormManager_Dock_Area_Top"
        '
        '_login_UltraFormManager_Dock_Area_Bottom
        '
        Me._login_UltraFormManager_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._login_UltraFormManager_Dock_Area_Bottom.BackColor = System.Drawing.Color.FromArgb(CType(CType(191,Byte),Integer), CType(CType(219,Byte),Integer), CType(CType(255,Byte),Integer))
        Me._login_UltraFormManager_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinForm.DockedPosition.Bottom
        Me._login_UltraFormManager_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        Me._login_UltraFormManager_Dock_Area_Bottom.FormManager = Me.UltraFormManager1
        Me._login_UltraFormManager_Dock_Area_Bottom.InitialResizeAreaExtent = 4
        resources.ApplyResources(Me._login_UltraFormManager_Dock_Area_Bottom, "_login_UltraFormManager_Dock_Area_Bottom")
        Me._login_UltraFormManager_Dock_Area_Bottom.Name = "_login_UltraFormManager_Dock_Area_Bottom"
        '
        'Panel4
        '
        Me.Panel4.Controls.Add(Me.lblConnStr)
        Me.Panel4.Controls.Add(Me.lblVer)
        Me.Panel4.Controls.Add(Me.btnChangeServer)
        resources.ApplyResources(Me.Panel4, "Panel4")
        Me.Panel4.Name = "Panel4"
        '
        'lblConnStr
        '
        resources.ApplyResources(Appearance5, "Appearance5")
        resources.ApplyResources(Appearance5.FontData, "Appearance5.FontData")
        Appearance5.ForceApplyResources = "FontData|"
        Me.lblConnStr.Appearance = Appearance5
        resources.ApplyResources(Me.lblConnStr, "lblConnStr")
        Me.lblConnStr.Name = "lblConnStr"
        '
        'lblVer
        '
        Appearance7.BackColor = System.Drawing.Color.Yellow
        resources.ApplyResources(Appearance7, "Appearance7")
        resources.ApplyResources(Appearance7.FontData, "Appearance7.FontData")
        Appearance7.ForceApplyResources = "FontData|"
        Me.lblVer.Appearance = Appearance7
        resources.ApplyResources(Me.lblVer, "lblVer")
        Me.lblVer.Name = "lblVer"
        '
        'btnChangeServer
        '
        resources.ApplyResources(Appearance9, "Appearance9")
        resources.ApplyResources(Appearance9.FontData, "Appearance9.FontData")
        Appearance9.ForceApplyResources = "FontData|"
        Me.btnChangeServer.Appearance = Appearance9
        resources.ApplyResources(Me.btnChangeServer, "btnChangeServer")
        Me.btnChangeServer.Name = "btnChangeServer"
        '
        'bwLogin
        '
        '
        'login
        '
        Me.AcceptButton = Me.btnLogin
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ControlLightLight
        Me.CancelButton = Me.btnExit
        Me.ControlBox = false
        Me.Controls.Add(Me.login_Fill_Panel)
        Me.Controls.Add(Me.Panel4)
        Me.Controls.Add(Me._login_UltraFormManager_Dock_Area_Left)
        Me.Controls.Add(Me._login_UltraFormManager_Dock_Area_Right)
        Me.Controls.Add(Me._login_UltraFormManager_Dock_Area_Top)
        Me.Controls.Add(Me._login_UltraFormManager_Dock_Area_Bottom)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.Name = "login"
        Me.TopMost = true
        Me.login_Fill_Panel.ClientArea.ResumeLayout(false)
        Me.login_Fill_Panel.ResumeLayout(false)
        Me.Panel3.ResumeLayout(false)
        Me.Panel3.PerformLayout
        Me.Panel2.ResumeLayout(false)
        CType(Me.txtUserName,System.ComponentModel.ISupportInitialize).EndInit
        Me.Panel1.ResumeLayout(false)
        CType(Me.PictureBox1,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.UltraFormManager1,System.ComponentModel.ISupportInitialize).EndInit
        Me.Panel4.ResumeLayout(false)
        Me.ResumeLayout(false)

End Sub
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents login_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents UltraFormManager1 As Infragistics.Win.UltraWinForm.UltraFormManager
    Friend WithEvents _login_UltraFormManager_Dock_Area_Left As Infragistics.Win.UltraWinForm.UltraFormDockArea
    Friend WithEvents _login_UltraFormManager_Dock_Area_Right As Infragistics.Win.UltraWinForm.UltraFormDockArea
    Friend WithEvents _login_UltraFormManager_Dock_Area_Top As Infragistics.Win.UltraWinForm.UltraFormDockArea
    Friend WithEvents _login_UltraFormManager_Dock_Area_Bottom As Infragistics.Win.UltraWinForm.UltraFormDockArea
    Friend WithEvents btnLogin As Infragistics.Win.Misc.UltraButton
    Friend WithEvents btnExit As Infragistics.Win.Misc.UltraButton
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtUserName As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents lblUserPass As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtPass As System.Windows.Forms.TextBox
    Friend WithEvents Panel4 As System.Windows.Forms.Panel
    Friend WithEvents lblConnStr As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents btnChangeServer As Infragistics.Win.Misc.UltraButton
    Friend WithEvents lblVer As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents bwLogin As System.ComponentModel.BackgroundWorker
    Friend WithEvents UltraButton2 As Infragistics.Win.Misc.UltraButton
    Friend WithEvents UltraButton1 As Infragistics.Win.Misc.UltraButton
End Class
