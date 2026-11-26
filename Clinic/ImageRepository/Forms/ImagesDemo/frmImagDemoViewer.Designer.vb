<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmImagDemoViewer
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
        Me.components = New System.ComponentModel.Container
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("UltraToolbar1")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuClose")
        Dim ButtonTool3 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuDemo")
        Dim ButtonTool4 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuSetting")
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuClose")
        Dim Appearance21 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim ButtonTool5 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuDemo")
        Dim ButtonTool6 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuSetting")
        Me.frmImagDemoViewer_Fill_Panel = New Infragistics.Win.Misc.UltraPanel
        Me.pnlMain = New System.Windows.Forms.Panel
        Me._frmImagDemoViewer_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
        Me._frmImagDemoViewer_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
        Me._frmImagDemoViewer_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
        Me._frmImagDemoViewer_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me.frmImagDemoViewer_Fill_Panel.ClientArea.SuspendLayout()
        Me.frmImagDemoViewer_Fill_Panel.SuspendLayout()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'frmImagDemoViewer_Fill_Panel
        '
        '
        'frmImagDemoViewer_Fill_Panel.ClientArea
        '
        Me.frmImagDemoViewer_Fill_Panel.ClientArea.Controls.Add(Me.pnlMain)
        Me.frmImagDemoViewer_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        Me.frmImagDemoViewer_Fill_Panel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.frmImagDemoViewer_Fill_Panel.Location = New System.Drawing.Point(0, 25)
        Me.frmImagDemoViewer_Fill_Panel.Name = "frmImagDemoViewer_Fill_Panel"
        Me.frmImagDemoViewer_Fill_Panel.Size = New System.Drawing.Size(922, 276)
        Me.frmImagDemoViewer_Fill_Panel.TabIndex = 0
        '
        'pnlMain
        '
        Me.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlMain.Location = New System.Drawing.Point(0, 0)
        Me.pnlMain.Name = "pnlMain"
        Me.pnlMain.Size = New System.Drawing.Size(922, 276)
        Me.pnlMain.TabIndex = 0
        '
        '_frmImagDemoViewer_Toolbars_Dock_Area_Left
        '
        Me._frmImagDemoViewer_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmImagDemoViewer_Toolbars_Dock_Area_Left.BackColor = System.Drawing.SystemColors.Control
        Me._frmImagDemoViewer_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._frmImagDemoViewer_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmImagDemoViewer_Toolbars_Dock_Area_Left.Location = New System.Drawing.Point(0, 25)
        Me._frmImagDemoViewer_Toolbars_Dock_Area_Left.Name = "_frmImagDemoViewer_Toolbars_Dock_Area_Left"
        Me._frmImagDemoViewer_Toolbars_Dock_Area_Left.Size = New System.Drawing.Size(0, 276)
        Me._frmImagDemoViewer_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmImagDemoViewer_Toolbars_Dock_Area_Right
        '
        Me._frmImagDemoViewer_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmImagDemoViewer_Toolbars_Dock_Area_Right.BackColor = System.Drawing.SystemColors.Control
        Me._frmImagDemoViewer_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._frmImagDemoViewer_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmImagDemoViewer_Toolbars_Dock_Area_Right.Location = New System.Drawing.Point(922, 25)
        Me._frmImagDemoViewer_Toolbars_Dock_Area_Right.Name = "_frmImagDemoViewer_Toolbars_Dock_Area_Right"
        Me._frmImagDemoViewer_Toolbars_Dock_Area_Right.Size = New System.Drawing.Size(0, 276)
        Me._frmImagDemoViewer_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmImagDemoViewer_Toolbars_Dock_Area_Top
        '
        Me._frmImagDemoViewer_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmImagDemoViewer_Toolbars_Dock_Area_Top.BackColor = System.Drawing.SystemColors.Control
        Me._frmImagDemoViewer_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._frmImagDemoViewer_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmImagDemoViewer_Toolbars_Dock_Area_Top.Location = New System.Drawing.Point(0, 0)
        Me._frmImagDemoViewer_Toolbars_Dock_Area_Top.Name = "_frmImagDemoViewer_Toolbars_Dock_Area_Top"
        Me._frmImagDemoViewer_Toolbars_Dock_Area_Top.Size = New System.Drawing.Size(922, 25)
        Me._frmImagDemoViewer_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmImagDemoViewer_Toolbars_Dock_Area_Bottom
        '
        Me._frmImagDemoViewer_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmImagDemoViewer_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.SystemColors.Control
        Me._frmImagDemoViewer_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._frmImagDemoViewer_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmImagDemoViewer_Toolbars_Dock_Area_Bottom.Location = New System.Drawing.Point(0, 301)
        Me._frmImagDemoViewer_Toolbars_Dock_Area_Bottom.Name = "_frmImagDemoViewer_Toolbars_Dock_Area_Bottom"
        Me._frmImagDemoViewer_Toolbars_Dock_Area_Bottom.Size = New System.Drawing.Size(922, 0)
        Me._frmImagDemoViewer_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'UltraToolbarsManager1
        '
        Me.UltraToolbarsManager1.DesignerFlags = 1
        Me.UltraToolbarsManager1.DockWithinContainer = Me
        Me.UltraToolbarsManager1.DockWithinContainerBaseType = GetType(System.Windows.Forms.Form)
        Me.UltraToolbarsManager1.ShowFullMenusDelay = 500
        UltraToolbar1.DockedColumn = 0
        UltraToolbar1.DockedRow = 0
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1, ButtonTool3, ButtonTool4})
        UltraToolbar1.Text = "UltraToolbar1"
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
        Appearance21.Image = Global.Clinic13.My.Resources.Resources.PurpleSquare
        ButtonTool2.SharedPropsInternal.AppearancesSmall.Appearance = Appearance21
        ButtonTool2.SharedPropsInternal.Caption = "關閉"
        ButtonTool2.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool5.SharedPropsInternal.Caption = "成果展示"
        ButtonTool5.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.TextOnlyAlways
        ButtonTool6.SharedPropsInternal.Caption = "療程照片設定"
        ButtonTool6.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.TextOnlyAlways
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool2, ButtonTool5, ButtonTool6})
        '
        'frmImagDemoViewer
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(922, 301)
        Me.Controls.Add(Me.frmImagDemoViewer_Fill_Panel)
        Me.Controls.Add(Me._frmImagDemoViewer_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._frmImagDemoViewer_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._frmImagDemoViewer_Toolbars_Dock_Area_Top)
        Me.Controls.Add(Me._frmImagDemoViewer_Toolbars_Dock_Area_Bottom)
        Me.Name = "frmImagDemoViewer"
        Me.Text = "療程程困展示系統"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.frmImagDemoViewer_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.frmImagDemoViewer_Fill_Panel.ResumeLayout(False)
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents frmImagDemoViewer_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents _frmImagDemoViewer_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmImagDemoViewer_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmImagDemoViewer_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmImagDemoViewer_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents pnlMain As System.Windows.Forms.Panel
End Class
