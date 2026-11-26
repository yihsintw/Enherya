<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm新增療程組合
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
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("關閉")
        Dim ButtonTool4 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("儲存變更")
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm新增療程組合))
        Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("ord010_items", -1)
        Dim UltraGridColumn12 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("line_item")
        Dim Appearance20 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance21 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn13 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("parent_line_item")
        Dim Appearance22 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance23 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn14 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("heal_detail_no")
        Dim UltraGridColumn15 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("detail_name")
        Dim UltraGridColumn16 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("qty")
        Dim Appearance24 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance25 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn17 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("unit")
        Dim UltraGridColumn18 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("record_item_id")
        Dim Appearance26 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance27 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn19 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_checked")
        Dim Appearance28 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn20 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("use_unit")
        Dim UltraGridColumn21 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("use_qty")
        Dim Appearance29 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn22 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("balance")
        Dim Appearance30 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance31 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("line_item")
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("parent_line_item")
        Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("heal_detail_no")
        Dim UltraDataColumn4 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("detail_name")
        Dim UltraDataColumn5 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("qty")
        Dim UltraDataColumn6 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("unit")
        Dim UltraDataColumn7 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("record_item_id")
        Dim UltraDataColumn8 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_checked")
        Dim UltraDataColumn9 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("use_unit")
        Dim UltraDataColumn10 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("use_qty")
        Dim UltraDataColumn11 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("balance")
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me.frm新增療程組合_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        Me.grdItems = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsItems = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me._frm新增療程組合_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frm新增療程組合_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frm新增療程組合_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frm新增療程組合_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.bwUpdate = New System.ComponentModel.BackgroundWorker()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.frm新增療程組合_Fill_Panel.ClientArea.SuspendLayout()
        Me.frm新增療程組合_Fill_Panel.SuspendLayout()
        CType(Me.grdItems, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsItems, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'UltraLabel2
        '
        Appearance164.BackColor = System.Drawing.Color.FromArgb(CType(CType(160, Byte), Integer), CType(CType(180, Byte), Integer), CType(CType(160, Byte), Integer))
        Appearance164.TextHAlignAsString = "Center"
        Appearance164.TextVAlignAsString = "Middle"
        Me.UltraLabel2.Appearance = Appearance164
        Me.UltraLabel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.UltraLabel2.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold)
        Me.UltraLabel2.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.UltraLabel2.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel2.Name = "UltraLabel2"
        Me.UltraLabel2.Size = New System.Drawing.Size(1131, 40)
        Me.UltraLabel2.TabIndex = 8
        Me.UltraLabel2.Text = "新增療程組合"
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
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1, ButtonTool3})
        UltraToolbar1.Text = "UltraToolbar1"
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
        ButtonTool2.SharedPropsInternal.Caption = "關閉"
        ButtonTool2.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        Appearance17.Image = CType(resources.GetObject("Appearance17.Image"), Object)
        ButtonTool4.SharedPropsInternal.AppearancesSmall.Appearance = Appearance17
        ButtonTool4.SharedPropsInternal.Caption = "儲存變更"
        ButtonTool4.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool4.SharedPropsInternal.Enabled = False
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool2, ButtonTool4})
        '
        'frm新增療程組合_Fill_Panel
        '
        '
        'frm新增療程組合_Fill_Panel.ClientArea
        '
        Me.frm新增療程組合_Fill_Panel.ClientArea.Controls.Add(Me.grdItems)
        Me.frm新增療程組合_Fill_Panel.ClientArea.Controls.Add(Me.UltraLabel2)
        Me.frm新增療程組合_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        Me.frm新增療程組合_Fill_Panel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.frm新增療程組合_Fill_Panel.Location = New System.Drawing.Point(0, 29)
        Me.frm新增療程組合_Fill_Panel.Name = "frm新增療程組合_Fill_Panel"
        Me.frm新增療程組合_Fill_Panel.Size = New System.Drawing.Size(1131, 325)
        Me.frm新增療程組合_Fill_Panel.TabIndex = 0
        '
        'grdItems
        '
        Me.grdItems.DataSource = Me.dsItems
        Appearance16.BackColor = System.Drawing.Color.White
        Me.grdItems.DisplayLayout.Appearance = Appearance16
        UltraGridColumn12.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance20.TextHAlignAsString = "Center"
        UltraGridColumn12.CellAppearance = Appearance20
        Appearance21.TextHAlignAsString = "Center"
        UltraGridColumn12.Header.Appearance = Appearance21
        UltraGridColumn12.Header.Caption = "項目"
        UltraGridColumn12.Header.VisiblePosition = 0
        UltraGridColumn12.Width = 45
        UltraGridColumn13.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance22.TextHAlignAsString = "Center"
        UltraGridColumn13.CellAppearance = Appearance22
        Appearance23.TextHAlignAsString = "Center"
        UltraGridColumn13.Header.Appearance = Appearance23
        UltraGridColumn13.Header.Caption = "父項"
        UltraGridColumn13.Header.VisiblePosition = 1
        UltraGridColumn13.Width = 47
        UltraGridColumn14.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn14.Header.Caption = "療程代碼"
        UltraGridColumn14.Header.VisiblePosition = 2
        UltraGridColumn14.Width = 102
        UltraGridColumn15.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn15.Header.Caption = "療桯名稱"
        UltraGridColumn15.Header.VisiblePosition = 3
        UltraGridColumn15.Width = 275
        UltraGridColumn16.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance24.TextHAlignAsString = "Right"
        UltraGridColumn16.CellAppearance = Appearance24
        Appearance25.TextHAlignAsString = "Right"
        UltraGridColumn16.Header.Appearance = Appearance25
        UltraGridColumn16.Header.Caption = "購買數量"
        UltraGridColumn16.Header.VisiblePosition = 5
        UltraGridColumn16.Width = 79
        UltraGridColumn17.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn17.Header.Caption = "購買單位"
        UltraGridColumn17.Header.VisiblePosition = 4
        UltraGridColumn17.Width = 75
        UltraGridColumn18.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance26.TextHAlignAsString = "Right"
        UltraGridColumn18.CellAppearance = Appearance26
        Appearance27.TextHAlignAsString = "Right"
        UltraGridColumn18.Header.Appearance = Appearance27
        UltraGridColumn18.Header.Caption = "記錄單號"
        UltraGridColumn18.Header.VisiblePosition = 9
        UltraGridColumn18.Width = 78
        Appearance28.TextHAlignAsString = "Center"
        UltraGridColumn19.Header.Appearance = Appearance28
        UltraGridColumn19.Header.Caption = "選取"
        UltraGridColumn19.Header.VisiblePosition = 10
        UltraGridColumn20.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn20.Header.Caption = "消耗單位"
        UltraGridColumn20.Header.VisiblePosition = 6
        UltraGridColumn20.Width = 78
        UltraGridColumn21.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn21.Format = "#,##0.##"
        Appearance29.TextHAlignAsString = "Right"
        UltraGridColumn21.Header.Appearance = Appearance29
        UltraGridColumn21.Header.Caption = "可消耗數量"
        UltraGridColumn21.Header.VisiblePosition = 7
        UltraGridColumn21.Width = 87
        UltraGridColumn22.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance30.TextHAlignAsString = "Right"
        UltraGridColumn22.CellAppearance = Appearance30
        UltraGridColumn22.Format = "#,##0.##"
        Appearance31.TextHAlignAsString = "Right"
        UltraGridColumn22.Header.Appearance = Appearance31
        UltraGridColumn22.Header.Caption = "剩餘數量"
        UltraGridColumn22.Header.VisiblePosition = 8
        UltraGridColumn22.Width = 71
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn12, UltraGridColumn13, UltraGridColumn14, UltraGridColumn15, UltraGridColumn16, UltraGridColumn17, UltraGridColumn18, UltraGridColumn19, UltraGridColumn20, UltraGridColumn21, UltraGridColumn22})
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
        Me.grdItems.Size = New System.Drawing.Size(1131, 285)
        Me.grdItems.TabIndex = 5
        '
        'dsItems
        '
        UltraDataColumn1.DataType = GetType(Integer)
        UltraDataColumn2.DataType = GetType(Integer)
        UltraDataColumn5.DataType = GetType(Integer)
        UltraDataColumn7.DataType = GetType(Integer)
        UltraDataColumn8.DataType = GetType(Boolean)
        UltraDataColumn10.DataType = GetType(Double)
        UltraDataColumn11.DataType = GetType(Double)
        Me.dsItems.Band.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3, UltraDataColumn4, UltraDataColumn5, UltraDataColumn6, UltraDataColumn7, UltraDataColumn8, UltraDataColumn9, UltraDataColumn10, UltraDataColumn11})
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
        Me._frm新增療程組合_Toolbars_Dock_Area_Right.Location = New System.Drawing.Point(1131, 29)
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
        Me._frm新增療程組合_Toolbars_Dock_Area_Top.Size = New System.Drawing.Size(1131, 29)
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
        Me._frm新增療程組合_Toolbars_Dock_Area_Bottom.Size = New System.Drawing.Size(1131, 0)
        Me._frm新增療程組合_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'bwUpdate
        '
        '
        'frm新增療程組合
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1131, 354)
        Me.Controls.Add(Me.frm新增療程組合_Fill_Panel)
        Me.Controls.Add(Me._frm新增療程組合_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._frm新增療程組合_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._frm新增療程組合_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me._frm新增療程組合_Toolbars_Dock_Area_Top)
        Me.Name = "frm新增療程組合"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "新增療程組合"
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.frm新增療程組合_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.frm新增療程組合_Fill_Panel.ResumeLayout(False)
        CType(Me.grdItems, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsItems, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents frm新增療程組合_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents _frm新增療程組合_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frm新增療程組合_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frm新增療程組合_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frm新增療程組合_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents grdItems As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents dsItems As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents bwUpdate As System.ComponentModel.BackgroundWorker
End Class
