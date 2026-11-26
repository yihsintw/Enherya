<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmOrderUpdate
    Inherits BaseForm ' System.Windows.Forms.Form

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
        Dim Appearance89 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmOrderUpdate))
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("UltraToolbar1")
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuClose")
        Dim ButtonTool4 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuUpdate")
        Dim ButtonTool9 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuDelete")
        Dim ButtonTool6 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuModify")
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuClose")
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool7 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuModify")
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool8 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuDelete")
        Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool3 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuUpdate")
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.frmTreatAgreement_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnCustSelect = New Infragistics.Win.Misc.UltraButton()
        Me.txtOrderNum = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.pnlBody = New Infragistics.Win.Misc.UltraPanel()
        Me.tpnlBody = New System.Windows.Forms.TableLayoutPanel()
        Me.pnlContent = New System.Windows.Forms.Panel()
        Me._frmTreatAgreement_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me._frmTreatAgreement_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmTreatAgreement_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmTreatAgreement_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.frmTreatAgreement_Fill_Panel.ClientArea.SuspendLayout()
        Me.frmTreatAgreement_Fill_Panel.SuspendLayout()
        Me.Panel1.SuspendLayout()
        CType(Me.txtOrderNum, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlBody.ClientArea.SuspendLayout()
        Me.pnlBody.SuspendLayout()
        Me.tpnlBody.SuspendLayout()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'frmTreatAgreement_Fill_Panel
        '
        '
        'frmTreatAgreement_Fill_Panel.ClientArea
        '
        Me.frmTreatAgreement_Fill_Panel.ClientArea.Controls.Add(Me.Panel1)
        Me.frmTreatAgreement_Fill_Panel.ClientArea.Controls.Add(Me.pnlBody)
        Me.frmTreatAgreement_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        resources.ApplyResources(Me.frmTreatAgreement_Fill_Panel, "frmTreatAgreement_Fill_Panel")
        Me.frmTreatAgreement_Fill_Panel.Name = "frmTreatAgreement_Fill_Panel"
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.btnCustSelect)
        Me.Panel1.Controls.Add(Me.txtOrderNum)
        Me.Panel1.Controls.Add(Me.UltraLabel1)
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Name = "Panel1"
        '
        'btnCustSelect
        '
        Appearance89.Image = CType(resources.GetObject("Appearance89.Image"), Object)
        resources.ApplyResources(Appearance89.FontData, "Appearance89.FontData")
        resources.ApplyResources(Appearance89, "Appearance89")
        Appearance89.ForceApplyResources = "FontData|"
        Me.btnCustSelect.Appearance = Appearance89
        resources.ApplyResources(Me.btnCustSelect, "btnCustSelect")
        Me.btnCustSelect.Name = "btnCustSelect"
        '
        'txtOrderNum
        '
        resources.ApplyResources(Appearance17, "Appearance17")
        resources.ApplyResources(Appearance17.FontData, "Appearance17.FontData")
        Appearance17.ForceApplyResources = "FontData|"
        Me.txtOrderNum.Appearance = Appearance17
        resources.ApplyResources(Me.txtOrderNum, "txtOrderNum")
        Me.txtOrderNum.Name = "txtOrderNum"
        '
        'UltraLabel1
        '
        resources.ApplyResources(Appearance14, "Appearance14")
        resources.ApplyResources(Appearance14.FontData, "Appearance14.FontData")
        Appearance14.ForceApplyResources = "FontData|"
        Me.UltraLabel1.Appearance = Appearance14
        resources.ApplyResources(Me.UltraLabel1, "UltraLabel1")
        Me.UltraLabel1.Name = "UltraLabel1"
        '
        'pnlBody
        '
        '
        'pnlBody.ClientArea
        '
        Me.pnlBody.ClientArea.Controls.Add(Me.tpnlBody)
        resources.ApplyResources(Me.pnlBody, "pnlBody")
        Me.pnlBody.Name = "pnlBody"
        '
        'tpnlBody
        '
        Me.tpnlBody.BackColor = System.Drawing.SystemColors.ControlDark
        Me.tpnlBody.BackgroundImage = Global.Clinic13.My.Resources.Resources._1940394
        resources.ApplyResources(Me.tpnlBody, "tpnlBody")
        Me.tpnlBody.Controls.Add(Me.pnlContent, 1, 0)
        Me.tpnlBody.Name = "tpnlBody"
        '
        'pnlContent
        '
        resources.ApplyResources(Me.pnlContent, "pnlContent")
        Me.pnlContent.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.pnlContent.Name = "pnlContent"
        '
        '_frmTreatAgreement_Toolbars_Dock_Area_Left
        '
        Me._frmTreatAgreement_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmTreatAgreement_Toolbars_Dock_Area_Left.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._frmTreatAgreement_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._frmTreatAgreement_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmTreatAgreement_Toolbars_Dock_Area_Left, "_frmTreatAgreement_Toolbars_Dock_Area_Left")
        Me._frmTreatAgreement_Toolbars_Dock_Area_Left.Name = "_frmTreatAgreement_Toolbars_Dock_Area_Left"
        Me._frmTreatAgreement_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'UltraToolbarsManager1
        '
        Me.UltraToolbarsManager1.DesignerFlags = 0
        Me.UltraToolbarsManager1.DockWithinContainer = Me
        Me.UltraToolbarsManager1.DockWithinContainerBaseType = GetType(System.Windows.Forms.Form)
        Me.UltraToolbarsManager1.MenuAnimationStyle = Infragistics.Win.UltraWinToolbars.MenuAnimationStyle.Fade
        Me.UltraToolbarsManager1.ShowFullMenusDelay = 500
        Me.UltraToolbarsManager1.Style = Infragistics.Win.UltraWinToolbars.ToolbarStyle.Office2007
        UltraToolbar1.DockedColumn = 0
        UltraToolbar1.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Floating
        UltraToolbar1.DockedRow = 0
        UltraToolbar1.FloatingLocation = New System.Drawing.Point(260, 301)
        UltraToolbar1.FloatingSize = New System.Drawing.Size(94, 84)
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool2, ButtonTool4, ButtonTool9, ButtonTool6})
        resources.ApplyResources(Appearance13.FontData, "Appearance13.FontData")
        resources.ApplyResources(Appearance13, "Appearance13")
        Appearance13.ForceApplyResources = "FontData|"
        UltraToolbar1.Settings.Appearance = Appearance13
        resources.ApplyResources(UltraToolbar1, "UltraToolbar1")
        UltraToolbar1.Visible = False
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
        Appearance12.Image = Global.Clinic13.My.Resources.Resources.PurpleSquare
        resources.ApplyResources(Appearance12.FontData, "Appearance12.FontData")
        resources.ApplyResources(Appearance12, "Appearance12")
        Appearance12.ForceApplyResources = "FontData|"
        ButtonTool1.SharedPropsInternal.AppearancesSmall.Appearance = Appearance12
        resources.ApplyResources(ButtonTool1.SharedPropsInternal, "ButtonTool1.SharedPropsInternal")
        ButtonTool1.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool1.ForceApplyResources = "SharedPropsInternal"
        Appearance15.Image = Global.Clinic13.My.Resources.Resources.TaskDialog
        resources.ApplyResources(Appearance15.FontData, "Appearance15.FontData")
        resources.ApplyResources(Appearance15, "Appearance15")
        Appearance15.ForceApplyResources = "FontData|"
        ButtonTool7.SharedPropsInternal.AppearancesSmall.Appearance = Appearance15
        resources.ApplyResources(ButtonTool7.SharedPropsInternal, "ButtonTool7.SharedPropsInternal")
        ButtonTool7.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool7.ForceApplyResources = "SharedPropsInternal"
        Appearance16.Image = CType(resources.GetObject("Appearance16.Image"), Object)
        resources.ApplyResources(Appearance16.FontData, "Appearance16.FontData")
        resources.ApplyResources(Appearance16, "Appearance16")
        Appearance16.ForceApplyResources = "FontData|"
        ButtonTool8.SharedPropsInternal.AppearancesSmall.Appearance = Appearance16
        resources.ApplyResources(ButtonTool8.SharedPropsInternal, "ButtonTool8.SharedPropsInternal")
        ButtonTool8.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool8.ForceApplyResources = "SharedPropsInternal"
        Appearance11.Image = CType(resources.GetObject("Appearance11.Image"), Object)
        resources.ApplyResources(Appearance11.FontData, "Appearance11.FontData")
        resources.ApplyResources(Appearance11, "Appearance11")
        Appearance11.ForceApplyResources = "FontData|"
        ButtonTool3.SharedPropsInternal.AppearancesSmall.Appearance = Appearance11
        resources.ApplyResources(ButtonTool3.SharedPropsInternal, "ButtonTool3.SharedPropsInternal")
        ButtonTool3.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool3.SharedPropsInternal.Visible = False
        ButtonTool3.ForceApplyResources = "SharedPropsInternal"
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1, ButtonTool7, ButtonTool8, ButtonTool3})
        '
        '_frmTreatAgreement_Toolbars_Dock_Area_Right
        '
        Me._frmTreatAgreement_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmTreatAgreement_Toolbars_Dock_Area_Right.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._frmTreatAgreement_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._frmTreatAgreement_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmTreatAgreement_Toolbars_Dock_Area_Right, "_frmTreatAgreement_Toolbars_Dock_Area_Right")
        Me._frmTreatAgreement_Toolbars_Dock_Area_Right.Name = "_frmTreatAgreement_Toolbars_Dock_Area_Right"
        Me._frmTreatAgreement_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmTreatAgreement_Toolbars_Dock_Area_Top
        '
        Me._frmTreatAgreement_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmTreatAgreement_Toolbars_Dock_Area_Top.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._frmTreatAgreement_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._frmTreatAgreement_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmTreatAgreement_Toolbars_Dock_Area_Top, "_frmTreatAgreement_Toolbars_Dock_Area_Top")
        Me._frmTreatAgreement_Toolbars_Dock_Area_Top.Name = "_frmTreatAgreement_Toolbars_Dock_Area_Top"
        Me._frmTreatAgreement_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmTreatAgreement_Toolbars_Dock_Area_Bottom
        '
        Me._frmTreatAgreement_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmTreatAgreement_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._frmTreatAgreement_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._frmTreatAgreement_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmTreatAgreement_Toolbars_Dock_Area_Bottom, "_frmTreatAgreement_Toolbars_Dock_Area_Bottom")
        Me._frmTreatAgreement_Toolbars_Dock_Area_Bottom.Name = "_frmTreatAgreement_Toolbars_Dock_Area_Bottom"
        Me._frmTreatAgreement_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'frmOrderUpdate
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.frmTreatAgreement_Fill_Panel)
        Me.Controls.Add(Me._frmTreatAgreement_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._frmTreatAgreement_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._frmTreatAgreement_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me._frmTreatAgreement_Toolbars_Dock_Area_Top)
        Me.Name = "frmOrderUpdate"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.frmTreatAgreement_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.frmTreatAgreement_Fill_Panel.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        CType(Me.txtOrderNum, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlBody.ClientArea.ResumeLayout(False)
        Me.pnlBody.ResumeLayout(False)
        Me.tpnlBody.ResumeLayout(False)
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents frmTreatAgreement_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents _frmTreatAgreement_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmTreatAgreement_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmTreatAgreement_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmTreatAgreement_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents pnlBody As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents tpnlBody As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents pnlContent As System.Windows.Forms.Panel
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtOrderNum As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents btnCustSelect As Infragistics.Win.Misc.UltraButton
End Class
