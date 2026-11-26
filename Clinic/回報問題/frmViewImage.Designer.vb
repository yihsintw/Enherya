<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmViewImage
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
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmViewImage))
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("UltraToolbar1")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("關閉")
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("關閉")
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me.frmViewImage_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        Me.pbxData = New Infragistics.Win.UltraWinEditors.UltraPictureBox()
        Me.btnClose = New Infragistics.Win.Misc.UltraButton()
        Me._frmViewImage_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmViewImage_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmViewImage_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmViewImage_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.frmViewImage_Fill_Panel.ClientArea.SuspendLayout()
        Me.frmViewImage_Fill_Panel.SuspendLayout()
        Me.SuspendLayout()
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
        UltraToolbar1.DockedColumn = 0
        UltraToolbar1.DockedRow = 0
        resources.ApplyResources(UltraToolbar1, "UltraToolbar1")
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1})
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
        resources.ApplyResources(ButtonTool2.SharedPropsInternal, "ButtonTool2.SharedPropsInternal")
        ButtonTool2.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.TextOnlyAlways
        ButtonTool2.ForceApplyResources = "SharedPropsInternal"
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool2})
        '
        'frmViewImage_Fill_Panel
        '
        resources.ApplyResources(Me.frmViewImage_Fill_Panel, "frmViewImage_Fill_Panel")
        '
        'frmViewImage_Fill_Panel.ClientArea
        '
        resources.ApplyResources(Me.frmViewImage_Fill_Panel.ClientArea, "frmViewImage_Fill_Panel.ClientArea")
        Me.frmViewImage_Fill_Panel.ClientArea.Controls.Add(Me.pbxData)
        Me.frmViewImage_Fill_Panel.ClientArea.Controls.Add(Me.btnClose)
        Me.frmViewImage_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        Me.frmViewImage_Fill_Panel.Name = "frmViewImage_Fill_Panel"
        '
        'pbxData
        '
        resources.ApplyResources(Me.pbxData, "pbxData")
        Me.pbxData.BorderShadowColor = System.Drawing.Color.Empty
        Me.pbxData.Name = "pbxData"
        '
        'btnClose
        '
        resources.ApplyResources(Me.btnClose, "btnClose")
        Me.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btnClose.Name = "btnClose"
        '
        '_frmViewImage_Toolbars_Dock_Area_Left
        '
        resources.ApplyResources(Me._frmViewImage_Toolbars_Dock_Area_Left, "_frmViewImage_Toolbars_Dock_Area_Left")
        Me._frmViewImage_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmViewImage_Toolbars_Dock_Area_Left.BackColor = System.Drawing.SystemColors.Control
        Me._frmViewImage_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._frmViewImage_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmViewImage_Toolbars_Dock_Area_Left.Name = "_frmViewImage_Toolbars_Dock_Area_Left"
        Me._frmViewImage_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmViewImage_Toolbars_Dock_Area_Right
        '
        resources.ApplyResources(Me._frmViewImage_Toolbars_Dock_Area_Right, "_frmViewImage_Toolbars_Dock_Area_Right")
        Me._frmViewImage_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmViewImage_Toolbars_Dock_Area_Right.BackColor = System.Drawing.SystemColors.Control
        Me._frmViewImage_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._frmViewImage_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmViewImage_Toolbars_Dock_Area_Right.Name = "_frmViewImage_Toolbars_Dock_Area_Right"
        Me._frmViewImage_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmViewImage_Toolbars_Dock_Area_Top
        '
        resources.ApplyResources(Me._frmViewImage_Toolbars_Dock_Area_Top, "_frmViewImage_Toolbars_Dock_Area_Top")
        Me._frmViewImage_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmViewImage_Toolbars_Dock_Area_Top.BackColor = System.Drawing.SystemColors.Control
        Me._frmViewImage_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._frmViewImage_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmViewImage_Toolbars_Dock_Area_Top.Name = "_frmViewImage_Toolbars_Dock_Area_Top"
        Me._frmViewImage_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmViewImage_Toolbars_Dock_Area_Bottom
        '
        resources.ApplyResources(Me._frmViewImage_Toolbars_Dock_Area_Bottom, "_frmViewImage_Toolbars_Dock_Area_Bottom")
        Me._frmViewImage_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmViewImage_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.SystemColors.Control
        Me._frmViewImage_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._frmViewImage_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmViewImage_Toolbars_Dock_Area_Bottom.Name = "_frmViewImage_Toolbars_Dock_Area_Bottom"
        Me._frmViewImage_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'frmViewImage
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.btnClose
        Me.Controls.Add(Me.frmViewImage_Fill_Panel)
        Me.Controls.Add(Me._frmViewImage_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._frmViewImage_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._frmViewImage_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me._frmViewImage_Toolbars_Dock_Area_Top)
        Me.Name = "frmViewImage"
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.frmViewImage_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.frmViewImage_Fill_Panel.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents frmViewImage_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents _frmViewImage_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmViewImage_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmViewImage_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmViewImage_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents pbxData As Infragistics.Win.UltraWinEditors.UltraPictureBox
    Friend WithEvents btnClose As Infragistics.Win.Misc.UltraButton
End Class
