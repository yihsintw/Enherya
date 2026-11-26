<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPhotoSettings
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmPhotoSettings))
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("UltraToolbar1")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("關閉")
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("儲存並關閉")
        Dim ButtonTool3 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("關閉")
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool4 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("儲存並關閉")
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.frmPhotoSettings_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.btnVerifyIndex = New Infragistics.Win.Misc.UltraButton()
        Me.txtIndexPass = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel4 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtIndexUser = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel6 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtIndexDomain = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel8 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.UltraButton1 = New Infragistics.Win.Misc.UltraButton()
        Me.txtIndexedPath = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.btnVerifyUnindex = New Infragistics.Win.Misc.UltraButton()
        Me.txtUnindexPass = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel5 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtUnindexUser = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtUnindexDomain = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel7 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnCustSelect = New Infragistics.Win.Misc.UltraButton()
        Me.txtUnindexPath = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me._frmPhotoSettings_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me._frmPhotoSettings_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmPhotoSettings_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmPhotoSettings_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.bwLoad = New System.ComponentModel.BackgroundWorker()
        Me.DirectorySearcher1 = New System.DirectoryServices.DirectorySearcher()
        Me.bwUpdate = New System.ComponentModel.BackgroundWorker()
        Me.ErrorProvider1 = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.frmPhotoSettings_Fill_Panel.ClientArea.SuspendLayout()
        Me.frmPhotoSettings_Fill_Panel.SuspendLayout()
        Me.Panel4.SuspendLayout()
        CType(Me.txtIndexPass, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtIndexUser, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtIndexDomain, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        CType(Me.txtIndexedPath, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel3.SuspendLayout()
        CType(Me.txtUnindexPass, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtUnindexUser, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtUnindexDomain, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.txtUnindexPath, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ErrorProvider1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'frmPhotoSettings_Fill_Panel
        '
        '
        'frmPhotoSettings_Fill_Panel.ClientArea
        '
        Me.frmPhotoSettings_Fill_Panel.ClientArea.Controls.Add(Me.Panel4)
        Me.frmPhotoSettings_Fill_Panel.ClientArea.Controls.Add(Me.Panel2)
        Me.frmPhotoSettings_Fill_Panel.ClientArea.Controls.Add(Me.Panel3)
        Me.frmPhotoSettings_Fill_Panel.ClientArea.Controls.Add(Me.Panel1)
        Me.frmPhotoSettings_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        resources.ApplyResources(Me.frmPhotoSettings_Fill_Panel, "frmPhotoSettings_Fill_Panel")
        Me.frmPhotoSettings_Fill_Panel.Name = "frmPhotoSettings_Fill_Panel"
        '
        'Panel4
        '
        Me.Panel4.Controls.Add(Me.btnVerifyIndex)
        Me.Panel4.Controls.Add(Me.txtIndexPass)
        Me.Panel4.Controls.Add(Me.UltraLabel4)
        Me.Panel4.Controls.Add(Me.txtIndexUser)
        Me.Panel4.Controls.Add(Me.UltraLabel6)
        Me.Panel4.Controls.Add(Me.txtIndexDomain)
        Me.Panel4.Controls.Add(Me.UltraLabel8)
        resources.ApplyResources(Me.Panel4, "Panel4")
        Me.Panel4.Name = "Panel4"
        '
        'btnVerifyIndex
        '
        resources.ApplyResources(Me.btnVerifyIndex, "btnVerifyIndex")
        Me.btnVerifyIndex.Name = "btnVerifyIndex"
        '
        'txtIndexPass
        '
        resources.ApplyResources(Me.txtIndexPass, "txtIndexPass")
        Me.txtIndexPass.CausesValidation = False
        Me.txtIndexPass.Name = "txtIndexPass"
        Me.txtIndexPass.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        '
        'UltraLabel4
        '
        resources.ApplyResources(Appearance15, "Appearance15")
        resources.ApplyResources(Appearance15.FontData, "Appearance15.FontData")
        Appearance15.ForceApplyResources = "FontData|"
        Me.UltraLabel4.Appearance = Appearance15
        resources.ApplyResources(Me.UltraLabel4, "UltraLabel4")
        Me.UltraLabel4.Name = "UltraLabel4"
        '
        'txtIndexUser
        '
        resources.ApplyResources(Me.txtIndexUser, "txtIndexUser")
        Me.txtIndexUser.CausesValidation = False
        Me.txtIndexUser.Name = "txtIndexUser"
        '
        'UltraLabel6
        '
        resources.ApplyResources(Appearance1, "Appearance1")
        resources.ApplyResources(Appearance1.FontData, "Appearance1.FontData")
        Appearance1.ForceApplyResources = "FontData|"
        Me.UltraLabel6.Appearance = Appearance1
        resources.ApplyResources(Me.UltraLabel6, "UltraLabel6")
        Me.UltraLabel6.Name = "UltraLabel6"
        '
        'txtIndexDomain
        '
        resources.ApplyResources(Me.txtIndexDomain, "txtIndexDomain")
        Me.txtIndexDomain.CausesValidation = False
        Me.txtIndexDomain.Name = "txtIndexDomain"
        '
        'UltraLabel8
        '
        resources.ApplyResources(Appearance7, "Appearance7")
        resources.ApplyResources(Appearance7.FontData, "Appearance7.FontData")
        Appearance7.ForceApplyResources = "FontData|"
        Me.UltraLabel8.Appearance = Appearance7
        resources.ApplyResources(Me.UltraLabel8, "UltraLabel8")
        Me.UltraLabel8.Name = "UltraLabel8"
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.UltraButton1)
        Me.Panel2.Controls.Add(Me.txtIndexedPath)
        Me.Panel2.Controls.Add(Me.UltraLabel2)
        resources.ApplyResources(Me.Panel2, "Panel2")
        Me.Panel2.Name = "Panel2"
        '
        'UltraButton1
        '
        Appearance3.Image = CType(resources.GetObject("Appearance3.Image"), Object)
        Appearance3.ImageHAlign = Infragistics.Win.HAlign.Center
        resources.ApplyResources(Appearance3.FontData, "Appearance3.FontData")
        resources.ApplyResources(Appearance3, "Appearance3")
        Appearance3.ForceApplyResources = "FontData|"
        Me.UltraButton1.Appearance = Appearance3
        resources.ApplyResources(Me.UltraButton1, "UltraButton1")
        Me.UltraButton1.Name = "UltraButton1"
        '
        'txtIndexedPath
        '
        resources.ApplyResources(Me.txtIndexedPath, "txtIndexedPath")
        Me.txtIndexedPath.CausesValidation = False
        Me.txtIndexedPath.Name = "txtIndexedPath"
        '
        'UltraLabel2
        '
        resources.ApplyResources(Appearance4, "Appearance4")
        resources.ApplyResources(Appearance4.FontData, "Appearance4.FontData")
        Appearance4.ForceApplyResources = "FontData|"
        Me.UltraLabel2.Appearance = Appearance4
        resources.ApplyResources(Me.UltraLabel2, "UltraLabel2")
        Me.UltraLabel2.Name = "UltraLabel2"
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.btnVerifyUnindex)
        Me.Panel3.Controls.Add(Me.txtUnindexPass)
        Me.Panel3.Controls.Add(Me.UltraLabel5)
        Me.Panel3.Controls.Add(Me.txtUnindexUser)
        Me.Panel3.Controls.Add(Me.UltraLabel3)
        Me.Panel3.Controls.Add(Me.txtUnindexDomain)
        Me.Panel3.Controls.Add(Me.UltraLabel7)
        resources.ApplyResources(Me.Panel3, "Panel3")
        Me.Panel3.Name = "Panel3"
        '
        'btnVerifyUnindex
        '
        resources.ApplyResources(Me.btnVerifyUnindex, "btnVerifyUnindex")
        Me.btnVerifyUnindex.Name = "btnVerifyUnindex"
        '
        'txtUnindexPass
        '
        resources.ApplyResources(Me.txtUnindexPass, "txtUnindexPass")
        Me.txtUnindexPass.CausesValidation = False
        Me.txtUnindexPass.Name = "txtUnindexPass"
        Me.txtUnindexPass.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        '
        'UltraLabel5
        '
        resources.ApplyResources(Appearance2, "Appearance2")
        resources.ApplyResources(Appearance2.FontData, "Appearance2.FontData")
        Appearance2.ForceApplyResources = "FontData|"
        Me.UltraLabel5.Appearance = Appearance2
        resources.ApplyResources(Me.UltraLabel5, "UltraLabel5")
        Me.UltraLabel5.Name = "UltraLabel5"
        '
        'txtUnindexUser
        '
        resources.ApplyResources(Me.txtUnindexUser, "txtUnindexUser")
        Me.txtUnindexUser.CausesValidation = False
        Me.txtUnindexUser.Name = "txtUnindexUser"
        '
        'UltraLabel3
        '
        resources.ApplyResources(Appearance6, "Appearance6")
        resources.ApplyResources(Appearance6.FontData, "Appearance6.FontData")
        Appearance6.ForceApplyResources = "FontData|"
        Me.UltraLabel3.Appearance = Appearance6
        resources.ApplyResources(Me.UltraLabel3, "UltraLabel3")
        Me.UltraLabel3.Name = "UltraLabel3"
        '
        'txtUnindexDomain
        '
        resources.ApplyResources(Me.txtUnindexDomain, "txtUnindexDomain")
        Me.txtUnindexDomain.CausesValidation = False
        Me.txtUnindexDomain.Name = "txtUnindexDomain"
        '
        'UltraLabel7
        '
        resources.ApplyResources(Appearance8, "Appearance8")
        resources.ApplyResources(Appearance8.FontData, "Appearance8.FontData")
        Appearance8.ForceApplyResources = "FontData|"
        Me.UltraLabel7.Appearance = Appearance8
        resources.ApplyResources(Me.UltraLabel7, "UltraLabel7")
        Me.UltraLabel7.Name = "UltraLabel7"
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.btnCustSelect)
        Me.Panel1.Controls.Add(Me.txtUnindexPath)
        Me.Panel1.Controls.Add(Me.UltraLabel1)
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Name = "Panel1"
        '
        'btnCustSelect
        '
        Appearance16.Image = CType(resources.GetObject("Appearance16.Image"), Object)
        Appearance16.ImageHAlign = Infragistics.Win.HAlign.Center
        resources.ApplyResources(Appearance16.FontData, "Appearance16.FontData")
        resources.ApplyResources(Appearance16, "Appearance16")
        Appearance16.ForceApplyResources = "FontData|"
        Me.btnCustSelect.Appearance = Appearance16
        resources.ApplyResources(Me.btnCustSelect, "btnCustSelect")
        Me.btnCustSelect.Name = "btnCustSelect"
        '
        'txtUnindexPath
        '
        resources.ApplyResources(Me.txtUnindexPath, "txtUnindexPath")
        Me.txtUnindexPath.CausesValidation = False
        Me.txtUnindexPath.Name = "txtUnindexPath"
        '
        'UltraLabel1
        '
        resources.ApplyResources(Appearance17, "Appearance17")
        resources.ApplyResources(Appearance17.FontData, "Appearance17.FontData")
        Appearance17.ForceApplyResources = "FontData|"
        Me.UltraLabel1.Appearance = Appearance17
        resources.ApplyResources(Me.UltraLabel1, "UltraLabel1")
        Me.UltraLabel1.Name = "UltraLabel1"
        '
        '_frmPhotoSettings_Toolbars_Dock_Area_Left
        '
        Me._frmPhotoSettings_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmPhotoSettings_Toolbars_Dock_Area_Left.BackColor = System.Drawing.SystemColors.Control
        Me._frmPhotoSettings_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._frmPhotoSettings_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmPhotoSettings_Toolbars_Dock_Area_Left, "_frmPhotoSettings_Toolbars_Dock_Area_Left")
        Me._frmPhotoSettings_Toolbars_Dock_Area_Left.Name = "_frmPhotoSettings_Toolbars_Dock_Area_Left"
        Me._frmPhotoSettings_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'UltraToolbarsManager1
        '
        resources.ApplyResources(Appearance11.FontData, "Appearance11.FontData")
        resources.ApplyResources(Appearance11, "Appearance11")
        Appearance11.ForceApplyResources = "FontData|"
        Me.UltraToolbarsManager1.Appearance = Appearance11
        Me.UltraToolbarsManager1.DesignerFlags = 1
        Me.UltraToolbarsManager1.DockWithinContainer = Me
        Me.UltraToolbarsManager1.DockWithinContainerBaseType = GetType(System.Windows.Forms.Form)
        Me.UltraToolbarsManager1.MenuAnimationStyle = Infragistics.Win.UltraWinToolbars.MenuAnimationStyle.Slide
        resources.ApplyResources(Appearance12.FontData, "Appearance12.FontData")
        resources.ApplyResources(Appearance12, "Appearance12")
        Appearance12.ForceApplyResources = "FontData|"
        Me.UltraToolbarsManager1.MenuSettings.Appearance = Appearance12
        UltraToolbar1.DockedColumn = 0
        UltraToolbar1.DockedRow = 0
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1, ButtonTool2})
        resources.ApplyResources(UltraToolbar1, "UltraToolbar1")
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
        Appearance13.Image = Global.Clinic13.My.Resources.Resources.ExitForm
        resources.ApplyResources(Appearance13.FontData, "Appearance13.FontData")
        resources.ApplyResources(Appearance13, "Appearance13")
        Appearance13.ForceApplyResources = "FontData|"
        ButtonTool3.SharedPropsInternal.AppearancesSmall.Appearance = Appearance13
        resources.ApplyResources(ButtonTool3.SharedPropsInternal, "ButtonTool3.SharedPropsInternal")
        ButtonTool3.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool3.ForceApplyResources = "SharedPropsInternal"
        Appearance14.Image = CType(resources.GetObject("Appearance14.Image"), Object)
        resources.ApplyResources(Appearance14.FontData, "Appearance14.FontData")
        resources.ApplyResources(Appearance14, "Appearance14")
        Appearance14.ForceApplyResources = "FontData|"
        ButtonTool4.SharedPropsInternal.AppearancesSmall.Appearance = Appearance14
        resources.ApplyResources(ButtonTool4.SharedPropsInternal, "ButtonTool4.SharedPropsInternal")
        ButtonTool4.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool4.ForceApplyResources = "SharedPropsInternal"
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool3, ButtonTool4})
        '
        '_frmPhotoSettings_Toolbars_Dock_Area_Right
        '
        Me._frmPhotoSettings_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmPhotoSettings_Toolbars_Dock_Area_Right.BackColor = System.Drawing.SystemColors.Control
        Me._frmPhotoSettings_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._frmPhotoSettings_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmPhotoSettings_Toolbars_Dock_Area_Right, "_frmPhotoSettings_Toolbars_Dock_Area_Right")
        Me._frmPhotoSettings_Toolbars_Dock_Area_Right.Name = "_frmPhotoSettings_Toolbars_Dock_Area_Right"
        Me._frmPhotoSettings_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmPhotoSettings_Toolbars_Dock_Area_Top
        '
        Me._frmPhotoSettings_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmPhotoSettings_Toolbars_Dock_Area_Top.BackColor = System.Drawing.SystemColors.Control
        Me._frmPhotoSettings_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._frmPhotoSettings_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmPhotoSettings_Toolbars_Dock_Area_Top, "_frmPhotoSettings_Toolbars_Dock_Area_Top")
        Me._frmPhotoSettings_Toolbars_Dock_Area_Top.Name = "_frmPhotoSettings_Toolbars_Dock_Area_Top"
        Me._frmPhotoSettings_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmPhotoSettings_Toolbars_Dock_Area_Bottom
        '
        Me._frmPhotoSettings_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmPhotoSettings_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.SystemColors.Control
        Me._frmPhotoSettings_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._frmPhotoSettings_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmPhotoSettings_Toolbars_Dock_Area_Bottom, "_frmPhotoSettings_Toolbars_Dock_Area_Bottom")
        Me._frmPhotoSettings_Toolbars_Dock_Area_Bottom.Name = "_frmPhotoSettings_Toolbars_Dock_Area_Bottom"
        Me._frmPhotoSettings_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'bwLoad
        '
        '
        'DirectorySearcher1
        '
        Me.DirectorySearcher1.ClientTimeout = System.TimeSpan.Parse("-00:00:01")
        Me.DirectorySearcher1.ServerPageTimeLimit = System.TimeSpan.Parse("-00:00:01")
        Me.DirectorySearcher1.ServerTimeLimit = System.TimeSpan.Parse("-00:00:01")
        '
        'bwUpdate
        '
        '
        'ErrorProvider1
        '
        Me.ErrorProvider1.ContainerControl = Me
        '
        'frmPhotoSettings
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.frmPhotoSettings_Fill_Panel)
        Me.Controls.Add(Me._frmPhotoSettings_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._frmPhotoSettings_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._frmPhotoSettings_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me._frmPhotoSettings_Toolbars_Dock_Area_Top)
        Me.Name = "frmPhotoSettings"
        Me.frmPhotoSettings_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.frmPhotoSettings_Fill_Panel.ResumeLayout(False)
        Me.Panel4.ResumeLayout(False)
        CType(Me.txtIndexPass, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtIndexUser, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtIndexDomain, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        CType(Me.txtIndexedPath, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel3.ResumeLayout(False)
        CType(Me.txtUnindexPass, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtUnindexUser, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtUnindexDomain, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        CType(Me.txtUnindexPath, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ErrorProvider1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents frmPhotoSettings_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents _frmPhotoSettings_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmPhotoSettings_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmPhotoSettings_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmPhotoSettings_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents txtUnindexPath As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents UltraButton1 As Infragistics.Win.Misc.UltraButton
    Friend WithEvents txtIndexedPath As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents btnCustSelect As Infragistics.Win.Misc.UltraButton
    Friend WithEvents bwLoad As System.ComponentModel.BackgroundWorker
    Friend WithEvents DirectorySearcher1 As System.DirectoryServices.DirectorySearcher
    Friend WithEvents bwUpdate As System.ComponentModel.BackgroundWorker
    Friend WithEvents ErrorProvider1 As System.Windows.Forms.ErrorProvider
    Friend WithEvents Panel4 As Panel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents txtUnindexPass As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel5 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtUnindexUser As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel3 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtIndexPass As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel4 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtIndexUser As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel6 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtUnindexDomain As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel7 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents btnVerifyIndex As Infragistics.Win.Misc.UltraButton
    Friend WithEvents txtIndexDomain As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel8 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents btnVerifyUnindex As Infragistics.Win.Misc.UltraButton
End Class
