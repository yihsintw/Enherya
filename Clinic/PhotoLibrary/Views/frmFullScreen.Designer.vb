<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmFullScreen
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
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("UltraToolbar1")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("關閉")
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("關閉")
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.tblContent = New Infragistics.Win.Misc.UltraPanel()
        Me.pnlContent = New System.Windows.Forms.Panel()
        Me._frmFullScreen_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me._frmFullScreen_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmFullScreen_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmFullScreen_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.tblContent.ClientArea.SuspendLayout()
        Me.tblContent.SuspendLayout()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'tblContent
        '
        '
        'tblContent.ClientArea
        '
        Me.tblContent.ClientArea.Controls.Add(Me.pnlContent)
        Me.tblContent.Cursor = System.Windows.Forms.Cursors.Default
        Me.tblContent.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tblContent.Location = New System.Drawing.Point(0, 29)
        Me.tblContent.Name = "tblContent"
        Me.tblContent.Size = New System.Drawing.Size(854, 409)
        Me.tblContent.TabIndex = 0
        '
        'pnlContent
        '
        Me.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlContent.Location = New System.Drawing.Point(0, 0)
        Me.pnlContent.Name = "pnlContent"
        Me.pnlContent.Size = New System.Drawing.Size(854, 409)
        Me.pnlContent.TabIndex = 0
        '
        '_frmFullScreen_Toolbars_Dock_Area_Left
        '
        Me._frmFullScreen_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmFullScreen_Toolbars_Dock_Area_Left.BackColor = System.Drawing.SystemColors.Control
        Me._frmFullScreen_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._frmFullScreen_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmFullScreen_Toolbars_Dock_Area_Left.Location = New System.Drawing.Point(0, 29)
        Me._frmFullScreen_Toolbars_Dock_Area_Left.Name = "_frmFullScreen_Toolbars_Dock_Area_Left"
        Me._frmFullScreen_Toolbars_Dock_Area_Left.Size = New System.Drawing.Size(0, 409)
        Me._frmFullScreen_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'UltraToolbarsManager1
        '
        Appearance12.FontData.SizeInPoints = 11.0!
        Me.UltraToolbarsManager1.Appearance = Appearance12
        Me.UltraToolbarsManager1.DesignerFlags = 1
        Me.UltraToolbarsManager1.DockWithinContainer = Me
        Me.UltraToolbarsManager1.DockWithinContainerBaseType = GetType(System.Windows.Forms.Form)
        UltraToolbar1.DockedColumn = 0
        UltraToolbar1.DockedRow = 0
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1})
        UltraToolbar1.Text = "UltraToolbar1"
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
        Appearance11.Image = Global.Clinic13.My.Resources.Resources.ExitForm
        ButtonTool2.SharedPropsInternal.AppearancesSmall.Appearance = Appearance11
        ButtonTool2.SharedPropsInternal.Caption = "關閉"
        ButtonTool2.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool2})
        '
        '_frmFullScreen_Toolbars_Dock_Area_Right
        '
        Me._frmFullScreen_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmFullScreen_Toolbars_Dock_Area_Right.BackColor = System.Drawing.SystemColors.Control
        Me._frmFullScreen_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._frmFullScreen_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmFullScreen_Toolbars_Dock_Area_Right.Location = New System.Drawing.Point(854, 29)
        Me._frmFullScreen_Toolbars_Dock_Area_Right.Name = "_frmFullScreen_Toolbars_Dock_Area_Right"
        Me._frmFullScreen_Toolbars_Dock_Area_Right.Size = New System.Drawing.Size(0, 409)
        Me._frmFullScreen_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmFullScreen_Toolbars_Dock_Area_Top
        '
        Me._frmFullScreen_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmFullScreen_Toolbars_Dock_Area_Top.BackColor = System.Drawing.SystemColors.Control
        Me._frmFullScreen_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._frmFullScreen_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmFullScreen_Toolbars_Dock_Area_Top.Location = New System.Drawing.Point(0, 0)
        Me._frmFullScreen_Toolbars_Dock_Area_Top.Name = "_frmFullScreen_Toolbars_Dock_Area_Top"
        Me._frmFullScreen_Toolbars_Dock_Area_Top.Size = New System.Drawing.Size(854, 29)
        Me._frmFullScreen_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmFullScreen_Toolbars_Dock_Area_Bottom
        '
        Me._frmFullScreen_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmFullScreen_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.SystemColors.Control
        Me._frmFullScreen_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._frmFullScreen_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmFullScreen_Toolbars_Dock_Area_Bottom.Location = New System.Drawing.Point(0, 438)
        Me._frmFullScreen_Toolbars_Dock_Area_Bottom.Name = "_frmFullScreen_Toolbars_Dock_Area_Bottom"
        Me._frmFullScreen_Toolbars_Dock_Area_Bottom.Size = New System.Drawing.Size(854, 0)
        Me._frmFullScreen_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'frmFullScreen
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(854, 438)
        Me.Controls.Add(Me.tblContent)
        Me.Controls.Add(Me._frmFullScreen_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._frmFullScreen_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._frmFullScreen_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me._frmFullScreen_Toolbars_Dock_Area_Top)
        Me.KeyPreview = True
        Me.Name = "frmFullScreen"
        Me.Text = "全螢幕"
        Me.TopMost = True
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.tblContent.ClientArea.ResumeLayout(False)
        Me.tblContent.ResumeLayout(False)
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents tblContent As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents _frmFullScreen_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmFullScreen_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmFullScreen_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmFullScreen_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents pnlContent As System.Windows.Forms.Panel
End Class
