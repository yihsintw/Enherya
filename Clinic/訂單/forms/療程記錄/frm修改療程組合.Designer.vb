<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm修改療程組合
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm修改療程組合))
        Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("ord010_items", -1)
        Dim UltraGridColumn1 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("line_item")
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn2 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("parent_line_item")
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn3 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("heal_detail_no")
        Dim UltraGridColumn4 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("detail_name")
        Dim UltraGridColumn5 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("qty")
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn6 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("unit")
        Dim UltraGridColumn7 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("record_item_id")
        Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn8 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_checked")
        Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn9 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("use_unit")
        Dim UltraGridColumn10 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("use_qty")
        Dim Appearance10 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn11 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("balance")
        Dim Appearance18 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance19 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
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
        Me.lblTitle.Size = New System.Drawing.Size(1033, 40)
        Me.lblTitle.TabIndex = 8
        Me.lblTitle.Text = "修改療程組合"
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
        Me.frm新增療程組合_Fill_Panel.ClientArea.Controls.Add(Me.lblTitle)
        Me.frm新增療程組合_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        Me.frm新增療程組合_Fill_Panel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.frm新增療程組合_Fill_Panel.Location = New System.Drawing.Point(0, 29)
        Me.frm新增療程組合_Fill_Panel.Name = "frm新增療程組合_Fill_Panel"
        Me.frm新增療程組合_Fill_Panel.Size = New System.Drawing.Size(1033, 325)
        Me.frm新增療程組合_Fill_Panel.TabIndex = 0
        '
        'grdItems
        '
        Me.grdItems.DataSource = Me.dsItems
        Appearance16.BackColor = System.Drawing.Color.White
        Me.grdItems.DisplayLayout.Appearance = Appearance16
        UltraGridColumn1.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance1.TextHAlignAsString = "Center"
        UltraGridColumn1.CellAppearance = Appearance1
        Appearance2.TextHAlignAsString = "Center"
        UltraGridColumn1.Header.Appearance = Appearance2
        UltraGridColumn1.Header.Caption = "項目"
        UltraGridColumn1.Header.VisiblePosition = 0
        UltraGridColumn1.Width = 47
        UltraGridColumn2.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance3.TextHAlignAsString = "Center"
        UltraGridColumn2.CellAppearance = Appearance3
        Appearance4.TextHAlignAsString = "Center"
        UltraGridColumn2.Header.Appearance = Appearance4
        UltraGridColumn2.Header.Caption = "父項"
        UltraGridColumn2.Header.VisiblePosition = 1
        UltraGridColumn2.Width = 45
        UltraGridColumn3.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn3.Header.Caption = "療程代碼"
        UltraGridColumn3.Header.VisiblePosition = 2
        UltraGridColumn3.Width = 102
        UltraGridColumn4.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn4.Header.Caption = "療桯名稱"
        UltraGridColumn4.Header.VisiblePosition = 3
        UltraGridColumn4.Width = 275
        UltraGridColumn5.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance5.TextHAlignAsString = "Right"
        UltraGridColumn5.CellAppearance = Appearance5
        Appearance6.TextHAlignAsString = "Right"
        UltraGridColumn5.Header.Appearance = Appearance6
        UltraGridColumn5.Header.Caption = "購買數量"
        UltraGridColumn5.Header.VisiblePosition = 5
        UltraGridColumn5.Width = 78
        UltraGridColumn6.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn6.Header.Caption = "購買單位"
        UltraGridColumn6.Header.VisiblePosition = 4
        UltraGridColumn6.Width = 77
        UltraGridColumn7.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance7.TextHAlignAsString = "Right"
        UltraGridColumn7.CellAppearance = Appearance7
        Appearance8.TextHAlignAsString = "Right"
        UltraGridColumn7.Header.Appearance = Appearance8
        UltraGridColumn7.Header.Caption = "記錄單號"
        UltraGridColumn7.Header.VisiblePosition = 9
        UltraGridColumn7.Width = 78
        Appearance9.TextHAlignAsString = "Center"
        UltraGridColumn8.Header.Appearance = Appearance9
        UltraGridColumn8.Header.Caption = "選取"
        UltraGridColumn8.Header.VisiblePosition = 10
        UltraGridColumn9.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn9.Header.Caption = "消耗單位"
        UltraGridColumn9.Header.VisiblePosition = 6
        UltraGridColumn9.Width = 81
        UltraGridColumn10.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn10.Format = "#,##0.##"
        Appearance10.TextHAlignAsString = "Right"
        UltraGridColumn10.Header.Appearance = Appearance10
        UltraGridColumn10.Header.Caption = "可消耗數量"
        UltraGridColumn10.Header.VisiblePosition = 7
        UltraGridColumn10.Width = 83
        UltraGridColumn11.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance18.TextHAlignAsString = "Right"
        UltraGridColumn11.CellAppearance = Appearance18
        UltraGridColumn11.Format = "#,##0.##"
        Appearance19.TextHAlignAsString = "Right"
        UltraGridColumn11.Header.Appearance = Appearance19
        UltraGridColumn11.Header.Caption = "消耗餘額"
        UltraGridColumn11.Header.VisiblePosition = 8
        UltraGridColumn11.Width = 94
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn1, UltraGridColumn2, UltraGridColumn3, UltraGridColumn4, UltraGridColumn5, UltraGridColumn6, UltraGridColumn7, UltraGridColumn8, UltraGridColumn9, UltraGridColumn10, UltraGridColumn11})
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
        Me.grdItems.Size = New System.Drawing.Size(1033, 285)
        Me.grdItems.TabIndex = 5
        '
        'dsItems
        '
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
        Me._frm新增療程組合_Toolbars_Dock_Area_Right.Location = New System.Drawing.Point(1033, 29)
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
        Me._frm新增療程組合_Toolbars_Dock_Area_Top.Size = New System.Drawing.Size(1033, 29)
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
        Me._frm新增療程組合_Toolbars_Dock_Area_Bottom.Size = New System.Drawing.Size(1033, 0)
        Me._frm新增療程組合_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'bwUpdate
        '
        '
        'frm修改療程組合
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1033, 354)
        Me.Controls.Add(Me.frm新增療程組合_Fill_Panel)
        Me.Controls.Add(Me._frm新增療程組合_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._frm新增療程組合_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._frm新增療程組合_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me._frm新增療程組合_Toolbars_Dock_Area_Top)
        Me.KeyPreview = True
        Me.Name = "frm修改療程組合"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "修改療程組合"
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
End Class
