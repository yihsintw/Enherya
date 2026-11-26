<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class main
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
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("設定")
        Dim ButtonTool3 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("關閉")
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool4 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("設定")
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
        Dim UltraGridColumn1 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Name")
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("Name")
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me.main_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        Me.UltraSplitter1 = New Infragistics.Win.Misc.UltraSplitter()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.grdMenu = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsMenu = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me._main_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._main_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._main_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._main_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.pnlContent = New System.Windows.Forms.Panel()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.main_Fill_Panel.ClientArea.SuspendLayout()
        Me.main_Fill_Panel.SuspendLayout()
        Me.Panel1.SuspendLayout()
        CType(Me.grdMenu, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsMenu, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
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
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1, ButtonTool2})
        UltraToolbar1.Text = "UltraToolbar1"
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
        Appearance13.Image = Global.PhotoLibrary.My.Resources.Resources.ExitForm
        ButtonTool3.SharedPropsInternal.AppearancesSmall.Appearance = Appearance13
        ButtonTool3.SharedPropsInternal.Caption = "關閉"
        ButtonTool3.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        Appearance14.Image = Global.PhotoLibrary.My.Resources.Resources.settings
        ButtonTool4.SharedPropsInternal.AppearancesSmall.Appearance = Appearance14
        ButtonTool4.SharedPropsInternal.Caption = "設定"
        ButtonTool4.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool3, ButtonTool4})
        '
        'main_Fill_Panel
        '
        '
        'main_Fill_Panel.ClientArea
        '
        Me.main_Fill_Panel.ClientArea.Controls.Add(Me.pnlContent)
        Me.main_Fill_Panel.ClientArea.Controls.Add(Me.UltraSplitter1)
        Me.main_Fill_Panel.ClientArea.Controls.Add(Me.Panel1)
        Me.main_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        Me.main_Fill_Panel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.main_Fill_Panel.Location = New System.Drawing.Point(0, 54)
        Me.main_Fill_Panel.Name = "main_Fill_Panel"
        Me.main_Fill_Panel.Size = New System.Drawing.Size(1151, 266)
        Me.main_Fill_Panel.TabIndex = 0
        '
        'UltraSplitter1
        '
        Me.UltraSplitter1.Location = New System.Drawing.Point(170, 0)
        Me.UltraSplitter1.Name = "UltraSplitter1"
        Me.UltraSplitter1.RestoreExtent = 0
        Me.UltraSplitter1.Size = New System.Drawing.Size(6, 266)
        Me.UltraSplitter1.TabIndex = 1
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.grdMenu)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(170, 266)
        Me.Panel1.TabIndex = 0
        '
        'grdMenu
        '
        Me.grdMenu.DataSource = Me.dsMenu
        UltraGridColumn1.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance1.TextHAlignAsString = "Center"
        UltraGridColumn1.Header.Appearance = Appearance1
        UltraGridColumn1.Header.Caption = "項目"
        UltraGridColumn1.Header.VisiblePosition = 0
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn1})
        UltraGridBand1.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        Me.grdMenu.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Me.grdMenu.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdMenu.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.grdMenu.Location = New System.Drawing.Point(0, 0)
        Me.grdMenu.Name = "grdMenu"
        Me.grdMenu.Size = New System.Drawing.Size(170, 266)
        Me.grdMenu.TabIndex = 0
        '
        'dsMenu
        '
        Me.dsMenu.Band.Columns.AddRange(New Object() {UltraDataColumn1})
        '
        '_main_Toolbars_Dock_Area_Left
        '
        Me._main_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._main_Toolbars_Dock_Area_Left.BackColor = System.Drawing.SystemColors.Control
        Me._main_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._main_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        Me._main_Toolbars_Dock_Area_Left.Location = New System.Drawing.Point(0, 54)
        Me._main_Toolbars_Dock_Area_Left.Name = "_main_Toolbars_Dock_Area_Left"
        Me._main_Toolbars_Dock_Area_Left.Size = New System.Drawing.Size(0, 266)
        Me._main_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_main_Toolbars_Dock_Area_Right
        '
        Me._main_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._main_Toolbars_Dock_Area_Right.BackColor = System.Drawing.SystemColors.Control
        Me._main_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._main_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        Me._main_Toolbars_Dock_Area_Right.Location = New System.Drawing.Point(1151, 54)
        Me._main_Toolbars_Dock_Area_Right.Name = "_main_Toolbars_Dock_Area_Right"
        Me._main_Toolbars_Dock_Area_Right.Size = New System.Drawing.Size(0, 266)
        Me._main_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_main_Toolbars_Dock_Area_Top
        '
        Me._main_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._main_Toolbars_Dock_Area_Top.BackColor = System.Drawing.SystemColors.Control
        Me._main_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._main_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        Me._main_Toolbars_Dock_Area_Top.Location = New System.Drawing.Point(0, 0)
        Me._main_Toolbars_Dock_Area_Top.Name = "_main_Toolbars_Dock_Area_Top"
        Me._main_Toolbars_Dock_Area_Top.Size = New System.Drawing.Size(1151, 54)
        Me._main_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_main_Toolbars_Dock_Area_Bottom
        '
        Me._main_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._main_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.SystemColors.Control
        Me._main_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._main_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        Me._main_Toolbars_Dock_Area_Bottom.Location = New System.Drawing.Point(0, 320)
        Me._main_Toolbars_Dock_Area_Bottom.Name = "_main_Toolbars_Dock_Area_Bottom"
        Me._main_Toolbars_Dock_Area_Bottom.Size = New System.Drawing.Size(1151, 0)
        Me._main_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'pnlContent
        '
        Me.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlContent.Location = New System.Drawing.Point(176, 0)
        Me.pnlContent.Name = "pnlContent"
        Me.pnlContent.Size = New System.Drawing.Size(975, 266)
        Me.pnlContent.TabIndex = 2
        '
        'main
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1151, 320)
        Me.Controls.Add(Me.main_Fill_Panel)
        Me.Controls.Add(Me._main_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._main_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._main_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me._main_Toolbars_Dock_Area_Top)
        Me.Name = "main"
        Me.Text = "照片管理系統"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.main_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.main_Fill_Panel.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        CType(Me.grdMenu, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsMenu, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents main_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents _main_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _main_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _main_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _main_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents UltraSplitter1 As Infragistics.Win.Misc.UltraSplitter
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents dsMenu As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents grdMenu As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents pnlContent As System.Windows.Forms.Panel

End Class
