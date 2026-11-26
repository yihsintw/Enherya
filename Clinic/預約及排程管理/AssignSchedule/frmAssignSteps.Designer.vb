<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAssignSteps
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmAssignSteps))
        Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("UltraToolbar1")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuClose")
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuClose")
        Me.frmAssignSteps_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        Me.pnlContent = New System.Windows.Forms.Panel()
        Me.pnlStep1 = New System.Windows.Forms.Panel()
        Me.pnlNewCustEventType = New System.Windows.Forms.Panel()
        Me.pnlOnlineEditor = New System.Windows.Forms.Panel()
        Me.cboOnlineEditor = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel()
        Me.cboEventType = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.cbxEvent = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me._frmAssignSteps_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me._frmAssignSteps_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmAssignSteps_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmAssignSteps_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.bwInitLoad = New System.ComponentModel.BackgroundWorker()
        Me.frmAssignSteps_Fill_Panel.ClientArea.SuspendLayout()
        Me.frmAssignSteps_Fill_Panel.SuspendLayout()
        Me.pnlStep1.SuspendLayout()
        Me.pnlNewCustEventType.SuspendLayout()
        Me.pnlOnlineEditor.SuspendLayout()
        CType(Me.cboOnlineEditor, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cboEventType, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cbxEvent, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'frmAssignSteps_Fill_Panel
        '
        '
        'frmAssignSteps_Fill_Panel.ClientArea
        '
        Me.frmAssignSteps_Fill_Panel.ClientArea.Controls.Add(Me.pnlContent)
        Me.frmAssignSteps_Fill_Panel.ClientArea.Controls.Add(Me.pnlStep1)
        Me.frmAssignSteps_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        resources.ApplyResources(Me.frmAssignSteps_Fill_Panel, "frmAssignSteps_Fill_Panel")
        Me.frmAssignSteps_Fill_Panel.Name = "frmAssignSteps_Fill_Panel"
        '
        'pnlContent
        '
        Me.pnlContent.BackColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(255, Byte), Integer))
        resources.ApplyResources(Me.pnlContent, "pnlContent")
        Me.pnlContent.Name = "pnlContent"
        '
        'pnlStep1
        '
        Me.pnlStep1.Controls.Add(Me.pnlNewCustEventType)
        Me.pnlStep1.Controls.Add(Me.cbxEvent)
        Me.pnlStep1.Controls.Add(Me.UltraLabel2)
        resources.ApplyResources(Me.pnlStep1, "pnlStep1")
        Me.pnlStep1.Name = "pnlStep1"
        '
        'pnlNewCustEventType
        '
        Me.pnlNewCustEventType.Controls.Add(Me.pnlOnlineEditor)
        Me.pnlNewCustEventType.Controls.Add(Me.cboEventType)
        Me.pnlNewCustEventType.Controls.Add(Me.UltraLabel1)
        resources.ApplyResources(Me.pnlNewCustEventType, "pnlNewCustEventType")
        Me.pnlNewCustEventType.Name = "pnlNewCustEventType"
        '
        'pnlOnlineEditor
        '
        Me.pnlOnlineEditor.Controls.Add(Me.cboOnlineEditor)
        Me.pnlOnlineEditor.Controls.Add(Me.UltraLabel3)
        resources.ApplyResources(Me.pnlOnlineEditor, "pnlOnlineEditor")
        Me.pnlOnlineEditor.Name = "pnlOnlineEditor"
        '
        'cboOnlineEditor
        '
        resources.ApplyResources(Appearance16, "Appearance16")
        resources.ApplyResources(Appearance16.FontData, "Appearance16.FontData")
        Appearance16.ForceApplyResources = "FontData|"
        Me.cboOnlineEditor.Appearance = Appearance16
        resources.ApplyResources(Me.cboOnlineEditor, "cboOnlineEditor")
        Me.cboOnlineEditor.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cboOnlineEditor.Name = "cboOnlineEditor"
        '
        'UltraLabel3
        '
        Appearance17.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer))
        Appearance17.ForeColor = System.Drawing.Color.White
        resources.ApplyResources(Appearance17, "Appearance17")
        resources.ApplyResources(Appearance17.FontData, "Appearance17.FontData")
        Appearance17.ForceApplyResources = "FontData|"
        Me.UltraLabel3.Appearance = Appearance17
        resources.ApplyResources(Me.UltraLabel3, "UltraLabel3")
        Me.UltraLabel3.Name = "UltraLabel3"
        '
        'cboEventType
        '
        resources.ApplyResources(Appearance3, "Appearance3")
        resources.ApplyResources(Appearance3.FontData, "Appearance3.FontData")
        Appearance3.ForceApplyResources = "FontData|"
        Me.cboEventType.Appearance = Appearance3
        resources.ApplyResources(Me.cboEventType, "cboEventType")
        Me.cboEventType.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cboEventType.Name = "cboEventType"
        '
        'UltraLabel1
        '
        Appearance4.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Appearance4.ForeColor = System.Drawing.Color.White
        resources.ApplyResources(Appearance4, "Appearance4")
        resources.ApplyResources(Appearance4.FontData, "Appearance4.FontData")
        Appearance4.ForceApplyResources = "FontData|"
        Me.UltraLabel1.Appearance = Appearance4
        resources.ApplyResources(Me.UltraLabel1, "UltraLabel1")
        Me.UltraLabel1.Name = "UltraLabel1"
        '
        'cbxEvent
        '
        resources.ApplyResources(Appearance1, "Appearance1")
        resources.ApplyResources(Appearance1.FontData, "Appearance1.FontData")
        Appearance1.ForceApplyResources = "FontData|"
        Me.cbxEvent.Appearance = Appearance1
        resources.ApplyResources(Me.cbxEvent, "cbxEvent")
        Me.cbxEvent.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cbxEvent.Name = "cbxEvent"
        '
        'UltraLabel2
        '
        Appearance2.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Appearance2.ForeColor = System.Drawing.Color.White
        resources.ApplyResources(Appearance2, "Appearance2")
        resources.ApplyResources(Appearance2.FontData, "Appearance2.FontData")
        Appearance2.ForceApplyResources = "FontData|"
        Me.UltraLabel2.Appearance = Appearance2
        resources.ApplyResources(Me.UltraLabel2, "UltraLabel2")
        Me.UltraLabel2.Name = "UltraLabel2"
        '
        '_frmAssignSteps_Toolbars_Dock_Area_Left
        '
        Me._frmAssignSteps_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmAssignSteps_Toolbars_Dock_Area_Left.BackColor = System.Drawing.Color.FromArgb(CType(CType(223, Byte), Integer), CType(CType(233, Byte), Integer), CType(CType(245, Byte), Integer))
        Me._frmAssignSteps_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._frmAssignSteps_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmAssignSteps_Toolbars_Dock_Area_Left, "_frmAssignSteps_Toolbars_Dock_Area_Left")
        Me._frmAssignSteps_Toolbars_Dock_Area_Left.Name = "_frmAssignSteps_Toolbars_Dock_Area_Left"
        Me._frmAssignSteps_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'UltraToolbarsManager1
        '
        Me.UltraToolbarsManager1.DesignerFlags = 1
        Me.UltraToolbarsManager1.DockWithinContainer = Me
        Me.UltraToolbarsManager1.DockWithinContainerBaseType = GetType(System.Windows.Forms.Form)
        Me.UltraToolbarsManager1.MenuAnimationStyle = Infragistics.Win.UltraWinToolbars.MenuAnimationStyle.Random
        Me.UltraToolbarsManager1.Style = Infragistics.Win.UltraWinToolbars.ToolbarStyle.ScenicRibbon
        UltraToolbar1.DockedColumn = 0
        UltraToolbar1.DockedRow = 0
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1})
        resources.ApplyResources(UltraToolbar1, "UltraToolbar1")
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
        resources.ApplyResources(ButtonTool2.SharedPropsInternal, "ButtonTool2.SharedPropsInternal")
        ButtonTool2.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.TextOnlyAlways
        ButtonTool2.ForceApplyResources = "SharedPropsInternal"
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool2})
        '
        '_frmAssignSteps_Toolbars_Dock_Area_Right
        '
        Me._frmAssignSteps_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmAssignSteps_Toolbars_Dock_Area_Right.BackColor = System.Drawing.Color.FromArgb(CType(CType(223, Byte), Integer), CType(CType(233, Byte), Integer), CType(CType(245, Byte), Integer))
        Me._frmAssignSteps_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._frmAssignSteps_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmAssignSteps_Toolbars_Dock_Area_Right, "_frmAssignSteps_Toolbars_Dock_Area_Right")
        Me._frmAssignSteps_Toolbars_Dock_Area_Right.Name = "_frmAssignSteps_Toolbars_Dock_Area_Right"
        Me._frmAssignSteps_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmAssignSteps_Toolbars_Dock_Area_Top
        '
        Me._frmAssignSteps_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmAssignSteps_Toolbars_Dock_Area_Top.BackColor = System.Drawing.Color.FromArgb(CType(CType(223, Byte), Integer), CType(CType(233, Byte), Integer), CType(CType(245, Byte), Integer))
        Me._frmAssignSteps_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._frmAssignSteps_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmAssignSteps_Toolbars_Dock_Area_Top, "_frmAssignSteps_Toolbars_Dock_Area_Top")
        Me._frmAssignSteps_Toolbars_Dock_Area_Top.Name = "_frmAssignSteps_Toolbars_Dock_Area_Top"
        Me._frmAssignSteps_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmAssignSteps_Toolbars_Dock_Area_Bottom
        '
        Me._frmAssignSteps_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmAssignSteps_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.Color.FromArgb(CType(CType(223, Byte), Integer), CType(CType(233, Byte), Integer), CType(CType(245, Byte), Integer))
        Me._frmAssignSteps_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._frmAssignSteps_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmAssignSteps_Toolbars_Dock_Area_Bottom, "_frmAssignSteps_Toolbars_Dock_Area_Bottom")
        Me._frmAssignSteps_Toolbars_Dock_Area_Bottom.Name = "_frmAssignSteps_Toolbars_Dock_Area_Bottom"
        Me._frmAssignSteps_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'bwInitLoad
        '
        '
        'frmAssignSteps
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.frmAssignSteps_Fill_Panel)
        Me.Controls.Add(Me._frmAssignSteps_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._frmAssignSteps_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._frmAssignSteps_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me._frmAssignSteps_Toolbars_Dock_Area_Top)
        Me.Name = "frmAssignSteps"
        Me.frmAssignSteps_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.frmAssignSteps_Fill_Panel.ResumeLayout(False)
        Me.pnlStep1.ResumeLayout(False)
        Me.pnlNewCustEventType.ResumeLayout(False)
        Me.pnlOnlineEditor.ResumeLayout(False)
        CType(Me.cboOnlineEditor, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cboEventType, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cbxEvent, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents frmAssignSteps_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents _frmAssignSteps_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmAssignSteps_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmAssignSteps_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmAssignSteps_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents pnlStep1 As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents cbxEvent As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents pnlContent As System.Windows.Forms.Panel
    Friend WithEvents pnlNewCustEventType As Panel
    Friend WithEvents cboEventType As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents bwInitLoad As System.ComponentModel.BackgroundWorker
    Friend WithEvents pnlOnlineEditor As Panel
    Friend WithEvents cboOnlineEditor As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel3 As Infragistics.Win.Misc.UltraLabel
End Class
