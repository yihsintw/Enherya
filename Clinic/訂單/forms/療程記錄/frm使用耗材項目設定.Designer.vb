<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm使用耗材項目設定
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
        Dim Appearance164 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("UltraToolbar1")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("關閉")
        Dim ButtonTool3 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("儲存變更")
        Dim ButtonTool5 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("新增服務項目")
        Dim ButtonTool6 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("移除服務項目")
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("關閉")
        Dim ButtonTool4 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("儲存變更")
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm使用耗材項目設定))
        Dim ButtonTool7 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("新增服務項目")
        Dim Appearance18 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool8 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("移除服務項目")
        Dim Appearance19 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("ord010_items", -1)
        Dim UltraGridColumn1 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod_name", -1, Nothing, 0, Infragistics.Win.UltraWinGrid.SortIndicator.Ascending, False)
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn2 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod_spec")
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn3 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod_unit")
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn4 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod_no")
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn5 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("unit_price")
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_name")
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_spec")
        Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_unit")
        Dim UltraDataColumn4 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_no")
        Dim UltraDataColumn5 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("unit_price")
        Me.lblTitle = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me.frm新增療程組合_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        Me.grdItems = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsItems = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me._frm新增療程組合_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frm新增療程組合_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frm新增療程組合_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frm新增療程組合_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.bwUpdate = New System.ComponentModel.BackgroundWorker()
        Me.bwLoad = New System.ComponentModel.BackgroundWorker()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.frm新增療程組合_Fill_Panel.ClientArea.SuspendLayout()
        Me.frm新增療程組合_Fill_Panel.SuspendLayout()
        CType(Me.grdItems, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsItems, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblTitle
        '
        Appearance164.BackColor = System.Drawing.Color.FromArgb(CType(CType(160, Byte), Integer), CType(CType(180, Byte), Integer), CType(CType(160, Byte), Integer))
        Appearance164.TextHAlignAsString = "Center"
        Appearance164.TextVAlignAsString = "Middle"
        Me.lblTitle.Appearance = Appearance164
        Me.lblTitle.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblTitle.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.lblTitle.Location = New System.Drawing.Point(0, 0)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(845, 40)
        Me.lblTitle.TabIndex = 8
        Me.lblTitle.Text = "手術使用耗材表設定"
        '
        'UltraToolbarsManager1
        '
        Appearance11.FontData.SizeInPoints = 11.0!
        Me.UltraToolbarsManager1.Appearance = Appearance11
        Me.UltraToolbarsManager1.DesignerFlags = 1
        Me.UltraToolbarsManager1.DockWithinContainer = Me
        Me.UltraToolbarsManager1.DockWithinContainerBaseType = GetType(System.Windows.Forms.Form)
        Me.UltraToolbarsManager1.ShowFullMenusDelay = 500
        UltraToolbar1.DockedColumn = 0
        UltraToolbar1.DockedRow = 0
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1, ButtonTool3, ButtonTool5, ButtonTool6})
        UltraToolbar1.Text = "UltraToolbar1"
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
        ButtonTool2.SharedPropsInternal.Caption = "關閉"
        ButtonTool2.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        Appearance17.Image = CType(resources.GetObject("Appearance17.Image"), Object)
        ButtonTool4.SharedPropsInternal.AppearancesSmall.Appearance = Appearance17
        ButtonTool4.SharedPropsInternal.Caption = "儲存變更"
        ButtonTool4.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool4.SharedPropsInternal.Enabled = False
        Appearance18.Image = CType(resources.GetObject("Appearance18.Image"), Object)
        ButtonTool7.SharedPropsInternal.AppearancesSmall.Appearance = Appearance18
        ButtonTool7.SharedPropsInternal.Caption = "新增耗材項目"
        ButtonTool7.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        Appearance19.Image = CType(resources.GetObject("Appearance19.Image"), Object)
        ButtonTool8.SharedPropsInternal.AppearancesSmall.Appearance = Appearance19
        ButtonTool8.SharedPropsInternal.Caption = "移除耗材項目"
        ButtonTool8.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool2, ButtonTool4, ButtonTool7, ButtonTool8})
        '
        'frm新增療程組合_Fill_Panel
        '
        '
        'frm新增療程組合_Fill_Panel.ClientArea
        '
        Me.frm新增療程組合_Fill_Panel.ClientArea.Controls.Add(Me.grdItems)
        Me.frm新增療程組合_Fill_Panel.ClientArea.Controls.Add(Me.lblTitle)
        Me.frm新增療程組合_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        Me.frm新增療程組合_Fill_Panel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.frm新增療程組合_Fill_Panel.Location = New System.Drawing.Point(0, 29)
        Me.frm新增療程組合_Fill_Panel.Name = "frm新增療程組合_Fill_Panel"
        Me.frm新增療程組合_Fill_Panel.Size = New System.Drawing.Size(845, 325)
        Me.frm新增療程組合_Fill_Panel.TabIndex = 0
        '
        'grdItems
        '
        Me.grdItems.DataSource = Me.dsItems
        Appearance16.BackColor = System.Drawing.Color.White
        Me.grdItems.DisplayLayout.Appearance = Appearance16
        Appearance1.BackColor = System.Drawing.Color.White
        UltraGridColumn1.CellAppearance = Appearance1
        UltraGridColumn1.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.EditAndSelectText
        UltraGridColumn1.Header.Caption = "耗材項目(*)"
        UltraGridColumn1.Header.VisiblePosition = 0
        UltraGridColumn1.Width = 340
        Appearance2.BackColor = System.Drawing.Color.White
        UltraGridColumn2.CellAppearance = Appearance2
        UltraGridColumn2.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.EditAndSelectText
        UltraGridColumn2.Header.Caption = "型號"
        UltraGridColumn2.Header.VisiblePosition = 1
        Appearance3.BackColor = System.Drawing.Color.White
        UltraGridColumn3.CellAppearance = Appearance3
        UltraGridColumn3.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.EditAndSelectText
        UltraGridColumn3.Header.Caption = "單位(*)"
        UltraGridColumn3.Header.VisiblePosition = 2
        UltraGridColumn3.Width = 103
        Appearance4.BackColor = System.Drawing.Color.White
        UltraGridColumn4.CellAppearance = Appearance4
        UltraGridColumn4.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.EditAndSelectText
        UltraGridColumn4.Header.Caption = "耗材代碼"
        UltraGridColumn4.Header.VisiblePosition = 3
        UltraGridColumn4.Width = 137
        Appearance5.BackColor = System.Drawing.Color.White
        Appearance5.TextHAlignAsString = "Right"
        UltraGridColumn5.CellAppearance = Appearance5
        UltraGridColumn5.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.EditAndSelectText
        UltraGridColumn5.Format = "#,##0"
        Appearance6.TextHAlignAsString = "Right"
        UltraGridColumn5.Header.Appearance = Appearance6
        UltraGridColumn5.Header.Caption = "單位成本(*)"
        UltraGridColumn5.Header.VisiblePosition = 4
        UltraGridColumn5.Width = 111
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn1, UltraGridColumn2, UltraGridColumn3, UltraGridColumn4, UltraGridColumn5})
        Me.grdItems.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Me.grdItems.DisplayLayout.Override.BorderStyleCell = Infragistics.Win.UIElementBorderStyle.None
        Appearance15.BackColor = System.Drawing.Color.Transparent
        Me.grdItems.DisplayLayout.Override.CardAreaAppearance = Appearance15
        Me.grdItems.DisplayLayout.Override.CellPadding = 3
        Appearance13.TextHAlignAsString = "Left"
        Me.grdItems.DisplayLayout.Override.HeaderAppearance = Appearance13
        Appearance14.BorderColor = System.Drawing.Color.LightGray
        Appearance14.TextVAlignAsString = "Middle"
        Me.grdItems.DisplayLayout.Override.RowAppearance = Appearance14
        Me.grdItems.DisplayLayout.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[False]
        Appearance12.BackColor = System.Drawing.Color.LightSteelBlue
        Appearance12.BorderColor = System.Drawing.Color.Black
        Appearance12.ForeColor = System.Drawing.Color.Black
        Me.grdItems.DisplayLayout.Override.SelectedRowAppearance = Appearance12
        Me.grdItems.DisplayLayout.RowConnectorStyle = Infragistics.Win.UltraWinGrid.RowConnectorStyle.None
        Me.grdItems.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdItems.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.grdItems.Location = New System.Drawing.Point(0, 40)
        Me.grdItems.Name = "grdItems"
        Me.grdItems.Size = New System.Drawing.Size(845, 285)
        Me.grdItems.TabIndex = 5
        '
        'dsItems
        '
        UltraDataColumn5.DataType = GetType(Integer)
        Me.dsItems.Band.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3, UltraDataColumn4, UltraDataColumn5})
        Me.dsItems.Band.Key = "ord010_items"
        '
        '_frm新增療程組合_Toolbars_Dock_Area_Left
        '
        Me._frm新增療程組合_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm新增療程組合_Toolbars_Dock_Area_Left.BackColor = System.Drawing.SystemColors.Control
        Me._frm新增療程組合_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._frm新增療程組合_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frm新增療程組合_Toolbars_Dock_Area_Left.Location = New System.Drawing.Point(0, 29)
        Me._frm新增療程組合_Toolbars_Dock_Area_Left.Name = "_frm新增療程組合_Toolbars_Dock_Area_Left"
        Me._frm新增療程組合_Toolbars_Dock_Area_Left.Size = New System.Drawing.Size(0, 325)
        Me._frm新增療程組合_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frm新增療程組合_Toolbars_Dock_Area_Right
        '
        Me._frm新增療程組合_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm新增療程組合_Toolbars_Dock_Area_Right.BackColor = System.Drawing.SystemColors.Control
        Me._frm新增療程組合_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._frm新增療程組合_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frm新增療程組合_Toolbars_Dock_Area_Right.Location = New System.Drawing.Point(845, 29)
        Me._frm新增療程組合_Toolbars_Dock_Area_Right.Name = "_frm新增療程組合_Toolbars_Dock_Area_Right"
        Me._frm新增療程組合_Toolbars_Dock_Area_Right.Size = New System.Drawing.Size(0, 325)
        Me._frm新增療程組合_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frm新增療程組合_Toolbars_Dock_Area_Top
        '
        Me._frm新增療程組合_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm新增療程組合_Toolbars_Dock_Area_Top.BackColor = System.Drawing.SystemColors.Control
        Me._frm新增療程組合_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._frm新增療程組合_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frm新增療程組合_Toolbars_Dock_Area_Top.Location = New System.Drawing.Point(0, 0)
        Me._frm新增療程組合_Toolbars_Dock_Area_Top.Name = "_frm新增療程組合_Toolbars_Dock_Area_Top"
        Me._frm新增療程組合_Toolbars_Dock_Area_Top.Size = New System.Drawing.Size(845, 29)
        Me._frm新增療程組合_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frm新增療程組合_Toolbars_Dock_Area_Bottom
        '
        Me._frm新增療程組合_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm新增療程組合_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.SystemColors.Control
        Me._frm新增療程組合_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._frm新增療程組合_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frm新增療程組合_Toolbars_Dock_Area_Bottom.Location = New System.Drawing.Point(0, 354)
        Me._frm新增療程組合_Toolbars_Dock_Area_Bottom.Name = "_frm新增療程組合_Toolbars_Dock_Area_Bottom"
        Me._frm新增療程組合_Toolbars_Dock_Area_Bottom.Size = New System.Drawing.Size(845, 0)
        Me._frm新增療程組合_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'bwUpdate
        '
        '
        'bwLoad
        '
        '
        'frm使用耗材項目設定
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(845, 354)
        Me.Controls.Add(Me.frm新增療程組合_Fill_Panel)
        Me.Controls.Add(Me._frm新增療程組合_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._frm新增療程組合_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._frm新增療程組合_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me._frm新增療程組合_Toolbars_Dock_Area_Top)
        Me.KeyPreview = True
        Me.Name = "frm使用耗材項目設定"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "手術使用耗材表設定"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.frm新增療程組合_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.frm新增療程組合_Fill_Panel.ResumeLayout(False)
        CType(Me.grdItems, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsItems, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents lblTitle As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents frm新增療程組合_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents _frm新增療程組合_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frm新增療程組合_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frm新增療程組合_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frm新增療程組合_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents grdItems As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents dsItems As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents bwUpdate As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwLoad As System.ComponentModel.BackgroundWorker
End Class
