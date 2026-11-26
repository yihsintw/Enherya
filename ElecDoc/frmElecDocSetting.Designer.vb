<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmElecDocSetting
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("UltraToolbar1")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("close")
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("close")
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me.frmElecDocSetting_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        Me._frmElecDocSetting_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmElecDocSetting_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmElecDocSetting_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmElecDocSetting_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.frmElecDocSetting_Fill_Panel.SuspendLayout()
        Me.SuspendLayout()
        '
        'UltraToolbarsManager1
        '
        Appearance11.FontData.SizeInPoints = 11.0!
        Me.UltraToolbarsManager1.Appearance = Appearance11
        Me.UltraToolbarsManager1.DesignerFlags = 1
        Me.UltraToolbarsManager1.DockWithinContainer = Me
        Me.UltraToolbarsManager1.DockWithinContainerBaseType = GetType(System.Windows.Forms.Form)
        UltraToolbar1.DockedColumn = 0
        UltraToolbar1.DockedRow = 0
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1})
        UltraToolbar1.Text = "UltraToolbar1"
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
        ButtonTool2.SharedPropsInternal.Caption = "關閉"
        ButtonTool2.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool2})
        '
        'frmElecDocSetting_Fill_Panel
        '
        Me.frmElecDocSetting_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        Me.frmElecDocSetting_Fill_Panel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.frmElecDocSetting_Fill_Panel.Location = New System.Drawing.Point(0, 29)
        Me.frmElecDocSetting_Fill_Panel.Name = "frmElecDocSetting_Fill_Panel"
        Me.frmElecDocSetting_Fill_Panel.Size = New System.Drawing.Size(800, 421)
        Me.frmElecDocSetting_Fill_Panel.TabIndex = 0
        '
        '_frmElecDocSetting_Toolbars_Dock_Area_Left
        '
        Me._frmElecDocSetting_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmElecDocSetting_Toolbars_Dock_Area_Left.BackColor = System.Drawing.SystemColors.Control
        Me._frmElecDocSetting_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._frmElecDocSetting_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmElecDocSetting_Toolbars_Dock_Area_Left.Location = New System.Drawing.Point(0, 29)
        Me._frmElecDocSetting_Toolbars_Dock_Area_Left.Name = "_frmElecDocSetting_Toolbars_Dock_Area_Left"
        Me._frmElecDocSetting_Toolbars_Dock_Area_Left.Size = New System.Drawing.Size(0, 421)
        Me._frmElecDocSetting_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmElecDocSetting_Toolbars_Dock_Area_Right
        '
        Me._frmElecDocSetting_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmElecDocSetting_Toolbars_Dock_Area_Right.BackColor = System.Drawing.SystemColors.Control
        Me._frmElecDocSetting_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._frmElecDocSetting_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmElecDocSetting_Toolbars_Dock_Area_Right.Location = New System.Drawing.Point(800, 29)
        Me._frmElecDocSetting_Toolbars_Dock_Area_Right.Name = "_frmElecDocSetting_Toolbars_Dock_Area_Right"
        Me._frmElecDocSetting_Toolbars_Dock_Area_Right.Size = New System.Drawing.Size(0, 421)
        Me._frmElecDocSetting_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmElecDocSetting_Toolbars_Dock_Area_Top
        '
        Me._frmElecDocSetting_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmElecDocSetting_Toolbars_Dock_Area_Top.BackColor = System.Drawing.SystemColors.Control
        Me._frmElecDocSetting_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._frmElecDocSetting_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmElecDocSetting_Toolbars_Dock_Area_Top.Location = New System.Drawing.Point(0, 0)
        Me._frmElecDocSetting_Toolbars_Dock_Area_Top.Name = "_frmElecDocSetting_Toolbars_Dock_Area_Top"
        Me._frmElecDocSetting_Toolbars_Dock_Area_Top.Size = New System.Drawing.Size(800, 29)
        Me._frmElecDocSetting_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmElecDocSetting_Toolbars_Dock_Area_Bottom
        '
        Me._frmElecDocSetting_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmElecDocSetting_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.SystemColors.Control
        Me._frmElecDocSetting_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._frmElecDocSetting_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmElecDocSetting_Toolbars_Dock_Area_Bottom.Location = New System.Drawing.Point(0, 450)
        Me._frmElecDocSetting_Toolbars_Dock_Area_Bottom.Name = "_frmElecDocSetting_Toolbars_Dock_Area_Bottom"
        Me._frmElecDocSetting_Toolbars_Dock_Area_Bottom.Size = New System.Drawing.Size(800, 0)
        Me._frmElecDocSetting_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'frmElecDocSetting
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.frmElecDocSetting_Fill_Panel)
        Me.Controls.Add(Me._frmElecDocSetting_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._frmElecDocSetting_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._frmElecDocSetting_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me._frmElecDocSetting_Toolbars_Dock_Area_Top)
        Me.Name = "frmElecDocSetting"
        Me.Text = "電子病歷設定"
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.frmElecDocSetting_Fill_Panel.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents frmElecDocSetting_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents _frmElecDocSetting_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmElecDocSetting_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmElecDocSetting_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmElecDocSetting_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
End Class
