<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm版本說明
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm版本說明))
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("UltraToolbar1")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("關閉")
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("關閉")
        Me.frm版本說明_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        Me.txtContent = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.btnClose = New System.Windows.Forms.Button()
        Me._frm版本說明_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me._frm版本說明_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frm版本說明_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frm版本說明_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.bwLoad = New System.ComponentModel.BackgroundWorker()
        Me.frm版本說明_Fill_Panel.ClientArea.SuspendLayout()
        Me.frm版本說明_Fill_Panel.SuspendLayout()
        CType(Me.txtContent, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'frm版本說明_Fill_Panel
        '
        '
        'frm版本說明_Fill_Panel.ClientArea
        '
        Me.frm版本說明_Fill_Panel.ClientArea.Controls.Add(Me.txtContent)
        Me.frm版本說明_Fill_Panel.ClientArea.Controls.Add(Me.btnClose)
        Me.frm版本說明_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        resources.ApplyResources(Me.frm版本說明_Fill_Panel, "frm版本說明_Fill_Panel")
        Me.frm版本說明_Fill_Panel.Name = "frm版本說明_Fill_Panel"
        '
        'txtContent
        '
        Appearance13.BackColor = System.Drawing.SystemColors.ControlLightLight
        Appearance13.BorderColor = System.Drawing.Color.Black
        resources.ApplyResources(Appearance13.FontData, "Appearance13.FontData")
        resources.ApplyResources(Appearance13, "Appearance13")
        Appearance13.ForceApplyResources = "FontData|"
        Me.txtContent.Appearance = Appearance13
        resources.ApplyResources(Me.txtContent, "txtContent")
        Me.txtContent.BackColor = System.Drawing.SystemColors.ControlLightLight
        Me.txtContent.BorderStyle = Infragistics.Win.UIElementBorderStyle.Inset
        Me.txtContent.Name = "txtContent"
        Me.txtContent.ReadOnly = True
        Me.txtContent.Scrollbars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtContent.ShowOverflowIndicator = True
        Me.txtContent.TabStop = False
        '
        'btnClose
        '
        Me.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel
        resources.ApplyResources(Me.btnClose, "btnClose")
        Me.btnClose.Name = "btnClose"
        Me.btnClose.UseVisualStyleBackColor = True
        '
        '_frm版本說明_Toolbars_Dock_Area_Left
        '
        Me._frm版本說明_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm版本說明_Toolbars_Dock_Area_Left.BackColor = System.Drawing.SystemColors.Control
        Me._frm版本說明_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._frm版本說明_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frm版本說明_Toolbars_Dock_Area_Left, "_frm版本說明_Toolbars_Dock_Area_Left")
        Me._frm版本說明_Toolbars_Dock_Area_Left.Name = "_frm版本說明_Toolbars_Dock_Area_Left"
        Me._frm版本說明_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'UltraToolbarsManager1
        '
        resources.ApplyResources(Appearance12.FontData, "Appearance12.FontData")
        resources.ApplyResources(Appearance12, "Appearance12")
        Appearance12.ForceApplyResources = "FontData|"
        Me.UltraToolbarsManager1.Appearance = Appearance12
        Me.UltraToolbarsManager1.DesignerFlags = 1
        Me.UltraToolbarsManager1.DockWithinContainer = Me
        Me.UltraToolbarsManager1.DockWithinContainerBaseType = GetType(System.Windows.Forms.Form)
        Me.UltraToolbarsManager1.ShowFullMenusDelay = 500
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
        '_frm版本說明_Toolbars_Dock_Area_Right
        '
        Me._frm版本說明_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm版本說明_Toolbars_Dock_Area_Right.BackColor = System.Drawing.SystemColors.Control
        Me._frm版本說明_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._frm版本說明_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frm版本說明_Toolbars_Dock_Area_Right, "_frm版本說明_Toolbars_Dock_Area_Right")
        Me._frm版本說明_Toolbars_Dock_Area_Right.Name = "_frm版本說明_Toolbars_Dock_Area_Right"
        Me._frm版本說明_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frm版本說明_Toolbars_Dock_Area_Top
        '
        Me._frm版本說明_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm版本說明_Toolbars_Dock_Area_Top.BackColor = System.Drawing.SystemColors.Control
        Me._frm版本說明_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._frm版本說明_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frm版本說明_Toolbars_Dock_Area_Top, "_frm版本說明_Toolbars_Dock_Area_Top")
        Me._frm版本說明_Toolbars_Dock_Area_Top.Name = "_frm版本說明_Toolbars_Dock_Area_Top"
        Me._frm版本說明_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frm版本說明_Toolbars_Dock_Area_Bottom
        '
        Me._frm版本說明_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm版本說明_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.SystemColors.Control
        Me._frm版本說明_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._frm版本說明_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frm版本說明_Toolbars_Dock_Area_Bottom, "_frm版本說明_Toolbars_Dock_Area_Bottom")
        Me._frm版本說明_Toolbars_Dock_Area_Bottom.Name = "_frm版本說明_Toolbars_Dock_Area_Bottom"
        Me._frm版本說明_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'bwLoad
        '
        '
        'frm版本說明
        '
        Me.AcceptButton = Me.btnClose
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.btnClose
        Me.Controls.Add(Me.frm版本說明_Fill_Panel)
        Me.Controls.Add(Me._frm版本說明_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._frm版本說明_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._frm版本說明_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me._frm版本說明_Toolbars_Dock_Area_Top)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.Name = "frm版本說明"
        Me.frm版本說明_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.frm版本說明_Fill_Panel.ResumeLayout(False)
        CType(Me.txtContent, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents frm版本說明_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents _frm版本說明_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frm版本說明_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frm版本說明_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frm版本說明_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents txtContent As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents bwLoad As System.ComponentModel.BackgroundWorker
    Friend WithEvents btnClose As System.Windows.Forms.Button
End Class
