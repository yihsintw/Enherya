<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm白單收據維護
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
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("UltraToolbar1")
        Dim ButtonTool5 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("關閉")
        Dim ButtonTool6 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("SaveAndClose")
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("關閉")
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool4 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("SaveAndClose")
        Dim Appearance28 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm白單收據維護))
        Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
        Dim UltraGridColumn1 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
        Dim UltraGridColumn2 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name")
        Dim UltraGridColumn3 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_date")
        Dim UltraGridColumn4 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_date")
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance19 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance18 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance22 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance25 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance27 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance23 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance21 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance20 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance26 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance24 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_date")
        Dim UltraDataColumn4 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_date")
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me.frm白單收據維護_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.grdReceipts = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsOrders = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.UltraSplitter1 = New Infragistics.Win.Misc.UltraSplitter()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.btnRemove = New Infragistics.Win.Misc.UltraButton()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.btnAddOrderNum = New Infragistics.Win.Misc.UltraButton()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.txtOrderNum = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me._frm白單收據維護_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frm白單收據維護_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frm白單收據維護_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frm白單收據維護_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.bwLoading = New System.ComponentModel.BackgroundWorker()
        Me.bwUpdate = New System.ComponentModel.BackgroundWorker()
        Me.Panel6 = New System.Windows.Forms.Panel()
        Me.lblTitle = New Infragistics.Win.Misc.UltraLabel()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.frm白單收據維護_Fill_Panel.ClientArea.SuspendLayout()
        Me.frm白單收據維護_Fill_Panel.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.grdReceipts, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsOrders, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.Panel5.SuspendLayout()
        Me.Panel4.SuspendLayout()
        Me.Panel3.SuspendLayout()
        CType(Me.txtOrderNum, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel6.SuspendLayout()
        Me.SuspendLayout()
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
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool5, ButtonTool6})
        UltraToolbar1.Text = "UltraToolbar1"
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
        Appearance12.Image = Global.Clinic13.My.Resources.Resources.ExitForm
        ButtonTool2.SharedPropsInternal.AppearancesSmall.Appearance = Appearance12
        ButtonTool2.SharedPropsInternal.Caption = "關閉"
        ButtonTool2.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        Appearance28.Image = CType(resources.GetObject("Appearance28.Image"), Object)
        ButtonTool4.SharedPropsInternal.AppearancesSmall.Appearance = Appearance28
        ButtonTool4.SharedPropsInternal.Caption = "儲存並關閉"
        ButtonTool4.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool2, ButtonTool4})
        '
        'frm白單收據維護_Fill_Panel
        '
        '
        'frm白單收據維護_Fill_Panel.ClientArea
        '
        Me.frm白單收據維護_Fill_Panel.ClientArea.Controls.Add(Me.Panel2)
        Me.frm白單收據維護_Fill_Panel.ClientArea.Controls.Add(Me.UltraSplitter1)
        Me.frm白單收據維護_Fill_Panel.ClientArea.Controls.Add(Me.Panel1)
        Me.frm白單收據維護_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        Me.frm白單收據維護_Fill_Panel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.frm白單收據維護_Fill_Panel.Location = New System.Drawing.Point(0, 29)
        Me.frm白單收據維護_Fill_Panel.Name = "frm白單收據維護_Fill_Panel"
        Me.frm白單收據維護_Fill_Panel.Size = New System.Drawing.Size(779, 434)
        Me.frm白單收據維護_Fill_Panel.TabIndex = 0
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.grdReceipts)
        Me.Panel2.Controls.Add(Me.Panel6)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel2.Location = New System.Drawing.Point(203, 0)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(576, 434)
        Me.Panel2.TabIndex = 2
        '
        'grdReceipts
        '
        Me.grdReceipts.DataSource = Me.dsOrders
        Appearance16.BackColor = System.Drawing.SystemColors.Window
        Appearance16.BorderColor = System.Drawing.SystemColors.InactiveCaption
        Me.grdReceipts.DisplayLayout.Appearance = Appearance16
        UltraGridColumn1.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn1.Header.Caption = "訂單編號"
        UltraGridColumn1.Header.VisiblePosition = 0
        UltraGridColumn1.Width = 90
        UltraGridColumn2.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn2.Header.Caption = "客戶姓名"
        UltraGridColumn2.Header.VisiblePosition = 1
        UltraGridColumn2.Width = 88
        UltraGridColumn3.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn3.Header.Caption = "訂單日期"
        UltraGridColumn3.Header.VisiblePosition = 2
        UltraGridColumn4.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn4.Header.Caption = "建立日期"
        UltraGridColumn4.Header.VisiblePosition = 3
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn1, UltraGridColumn2, UltraGridColumn3, UltraGridColumn4})
        UltraGridBand1.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        Me.grdReceipts.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Me.grdReceipts.DisplayLayout.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Me.grdReceipts.DisplayLayout.CaptionVisible = Infragistics.Win.DefaultableBoolean.[False]
        Appearance17.BackColor = System.Drawing.SystemColors.ActiveBorder
        Appearance17.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance17.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance17.BorderColor = System.Drawing.SystemColors.Window
        Me.grdReceipts.DisplayLayout.GroupByBox.Appearance = Appearance17
        Appearance19.ForeColor = System.Drawing.SystemColors.GrayText
        Me.grdReceipts.DisplayLayout.GroupByBox.BandLabelAppearance = Appearance19
        Me.grdReceipts.DisplayLayout.GroupByBox.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Appearance18.BackColor = System.Drawing.SystemColors.ControlLightLight
        Appearance18.BackColor2 = System.Drawing.SystemColors.Control
        Appearance18.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance18.ForeColor = System.Drawing.SystemColors.GrayText
        Me.grdReceipts.DisplayLayout.GroupByBox.PromptAppearance = Appearance18
        Appearance22.BackColor = System.Drawing.SystemColors.Window
        Appearance22.ForeColor = System.Drawing.SystemColors.ControlText
        Me.grdReceipts.DisplayLayout.Override.ActiveCellAppearance = Appearance22
        Appearance25.BackColor = System.Drawing.SystemColors.Highlight
        Appearance25.ForeColor = System.Drawing.SystemColors.HighlightText
        Me.grdReceipts.DisplayLayout.Override.ActiveRowAppearance = Appearance25
        Me.grdReceipts.DisplayLayout.Override.BorderStyleCell = Infragistics.Win.UIElementBorderStyle.Dotted
        Me.grdReceipts.DisplayLayout.Override.BorderStyleRow = Infragistics.Win.UIElementBorderStyle.Dotted
        Appearance27.BackColor = System.Drawing.SystemColors.Window
        Me.grdReceipts.DisplayLayout.Override.CardAreaAppearance = Appearance27
        Appearance23.BorderColor = System.Drawing.Color.Silver
        Appearance23.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter
        Me.grdReceipts.DisplayLayout.Override.CellAppearance = Appearance23
        Me.grdReceipts.DisplayLayout.Override.CellPadding = 0
        Appearance21.BackColor = System.Drawing.SystemColors.Control
        Appearance21.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance21.BackGradientAlignment = Infragistics.Win.GradientAlignment.Element
        Appearance21.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance21.BorderColor = System.Drawing.SystemColors.Window
        Me.grdReceipts.DisplayLayout.Override.GroupByRowAppearance = Appearance21
        Appearance20.TextHAlignAsString = "Left"
        Me.grdReceipts.DisplayLayout.Override.HeaderAppearance = Appearance20
        Me.grdReceipts.DisplayLayout.Override.HeaderStyle = Infragistics.Win.HeaderStyle.WindowsXPCommand
        Appearance26.BackColor = System.Drawing.SystemColors.Window
        Appearance26.BorderColor = System.Drawing.Color.Silver
        Me.grdReceipts.DisplayLayout.Override.RowAppearance = Appearance26
        Appearance24.BackColor = System.Drawing.SystemColors.ControlLight
        Me.grdReceipts.DisplayLayout.Override.TemplateAddRowAppearance = Appearance24
        Me.grdReceipts.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdReceipts.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.grdReceipts.Location = New System.Drawing.Point(0, 29)
        Me.grdReceipts.Name = "grdReceipts"
        Me.grdReceipts.Size = New System.Drawing.Size(576, 405)
        Me.grdReceipts.TabIndex = 0
        Me.grdReceipts.Text = "UltraGrid1"
        '
        'dsOrders
        '
        Me.dsOrders.Band.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3, UltraDataColumn4})
        '
        'UltraSplitter1
        '
        Me.UltraSplitter1.Location = New System.Drawing.Point(197, 0)
        Me.UltraSplitter1.Name = "UltraSplitter1"
        Me.UltraSplitter1.RestoreExtent = 0
        Me.UltraSplitter1.Size = New System.Drawing.Size(6, 434)
        Me.UltraSplitter1.TabIndex = 1
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.Panel5)
        Me.Panel1.Controls.Add(Me.Panel4)
        Me.Panel1.Controls.Add(Me.Panel3)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(197, 434)
        Me.Panel1.TabIndex = 0
        '
        'Panel5
        '
        Me.Panel5.Controls.Add(Me.btnRemove)
        Me.Panel5.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel5.Location = New System.Drawing.Point(0, 58)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Size = New System.Drawing.Size(197, 29)
        Me.Panel5.TabIndex = 2
        '
        'btnRemove
        '
        Appearance15.FontData.SizeInPoints = 11.0!
        Me.btnRemove.Appearance = Appearance15
        Me.btnRemove.Dock = System.Windows.Forms.DockStyle.Right
        Me.btnRemove.Location = New System.Drawing.Point(108, 0)
        Me.btnRemove.Name = "btnRemove"
        Me.btnRemove.Size = New System.Drawing.Size(89, 29)
        Me.btnRemove.TabIndex = 0
        Me.btnRemove.Text = "移除"
        '
        'Panel4
        '
        Me.Panel4.Controls.Add(Me.btnAddOrderNum)
        Me.Panel4.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel4.Location = New System.Drawing.Point(0, 29)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(197, 29)
        Me.Panel4.TabIndex = 1
        '
        'btnAddOrderNum
        '
        Appearance1.FontData.SizeInPoints = 11.0!
        Me.btnAddOrderNum.Appearance = Appearance1
        Me.btnAddOrderNum.Dock = System.Windows.Forms.DockStyle.Right
        Me.btnAddOrderNum.Location = New System.Drawing.Point(108, 0)
        Me.btnAddOrderNum.Name = "btnAddOrderNum"
        Me.btnAddOrderNum.Size = New System.Drawing.Size(89, 29)
        Me.btnAddOrderNum.TabIndex = 0
        Me.btnAddOrderNum.Text = "新增"
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.txtOrderNum)
        Me.Panel3.Controls.Add(Me.UltraLabel1)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel3.Location = New System.Drawing.Point(0, 0)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(197, 29)
        Me.Panel3.TabIndex = 0
        '
        'txtOrderNum
        '
        Appearance14.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
        Appearance14.FontData.SizeInPoints = 11.0!
        Me.txtOrderNum.Appearance = Appearance14
        Me.txtOrderNum.AutoSize = False
        Me.txtOrderNum.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
        Me.txtOrderNum.Dock = System.Windows.Forms.DockStyle.Left
        Me.txtOrderNum.Location = New System.Drawing.Point(108, 0)
        Me.txtOrderNum.Name = "txtOrderNum"
        Me.txtOrderNum.Size = New System.Drawing.Size(89, 29)
        Me.txtOrderNum.TabIndex = 0
        '
        'UltraLabel1
        '
        Appearance2.FontData.SizeInPoints = 11.0!
        Appearance2.TextHAlignAsString = "Left"
        Appearance2.TextVAlignAsString = "Middle"
        Me.UltraLabel1.Appearance = Appearance2
        Me.UltraLabel1.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel1.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel1.Name = "UltraLabel1"
        Me.UltraLabel1.Size = New System.Drawing.Size(108, 29)
        Me.UltraLabel1.TabIndex = 0
        Me.UltraLabel1.Text = "新增訂單編號"
        '
        '_frm白單收據維護_Toolbars_Dock_Area_Left
        '
        Me._frm白單收據維護_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm白單收據維護_Toolbars_Dock_Area_Left.BackColor = System.Drawing.SystemColors.Control
        Me._frm白單收據維護_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._frm白單收據維護_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frm白單收據維護_Toolbars_Dock_Area_Left.Location = New System.Drawing.Point(0, 29)
        Me._frm白單收據維護_Toolbars_Dock_Area_Left.Name = "_frm白單收據維護_Toolbars_Dock_Area_Left"
        Me._frm白單收據維護_Toolbars_Dock_Area_Left.Size = New System.Drawing.Size(0, 434)
        Me._frm白單收據維護_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frm白單收據維護_Toolbars_Dock_Area_Right
        '
        Me._frm白單收據維護_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm白單收據維護_Toolbars_Dock_Area_Right.BackColor = System.Drawing.SystemColors.Control
        Me._frm白單收據維護_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._frm白單收據維護_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frm白單收據維護_Toolbars_Dock_Area_Right.Location = New System.Drawing.Point(779, 29)
        Me._frm白單收據維護_Toolbars_Dock_Area_Right.Name = "_frm白單收據維護_Toolbars_Dock_Area_Right"
        Me._frm白單收據維護_Toolbars_Dock_Area_Right.Size = New System.Drawing.Size(0, 434)
        Me._frm白單收據維護_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frm白單收據維護_Toolbars_Dock_Area_Top
        '
        Me._frm白單收據維護_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm白單收據維護_Toolbars_Dock_Area_Top.BackColor = System.Drawing.SystemColors.Control
        Me._frm白單收據維護_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._frm白單收據維護_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frm白單收據維護_Toolbars_Dock_Area_Top.Location = New System.Drawing.Point(0, 0)
        Me._frm白單收據維護_Toolbars_Dock_Area_Top.Name = "_frm白單收據維護_Toolbars_Dock_Area_Top"
        Me._frm白單收據維護_Toolbars_Dock_Area_Top.Size = New System.Drawing.Size(779, 29)
        Me._frm白單收據維護_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frm白單收據維護_Toolbars_Dock_Area_Bottom
        '
        Me._frm白單收據維護_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm白單收據維護_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.SystemColors.Control
        Me._frm白單收據維護_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._frm白單收據維護_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frm白單收據維護_Toolbars_Dock_Area_Bottom.Location = New System.Drawing.Point(0, 463)
        Me._frm白單收據維護_Toolbars_Dock_Area_Bottom.Name = "_frm白單收據維護_Toolbars_Dock_Area_Bottom"
        Me._frm白單收據維護_Toolbars_Dock_Area_Bottom.Size = New System.Drawing.Size(779, 0)
        Me._frm白單收據維護_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'bwLoading
        '
        '
        'bwUpdate
        '
        '
        'Panel6
        '
        Me.Panel6.Controls.Add(Me.lblTitle)
        Me.Panel6.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel6.Location = New System.Drawing.Point(0, 0)
        Me.Panel6.Name = "Panel6"
        Me.Panel6.Size = New System.Drawing.Size(576, 29)
        Me.Panel6.TabIndex = 1
        '
        'lblTitle
        '
        Appearance13.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Appearance13.FontData.SizeInPoints = 11.0!
        Appearance13.ForeColor = System.Drawing.Color.Yellow
        Appearance13.TextHAlignAsString = "Left"
        Appearance13.TextVAlignAsString = "Middle"
        Me.lblTitle.Appearance = Appearance13
        Me.lblTitle.Dock = System.Windows.Forms.DockStyle.Left
        Me.lblTitle.Location = New System.Drawing.Point(0, 0)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(458, 29)
        Me.lblTitle.TabIndex = 1
        '
        'frm白單收據維護
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(779, 463)
        Me.Controls.Add(Me.frm白單收據維護_Fill_Panel)
        Me.Controls.Add(Me._frm白單收據維護_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._frm白單收據維護_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._frm白單收據維護_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me._frm白單收據維護_Toolbars_Dock_Area_Top)
        Me.KeyPreview = True
        Me.Name = "frm白單收據維護"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "白單/收據 記錄維護"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.frm白單收據維護_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.frm白單收據維護_Fill_Panel.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        CType(Me.grdReceipts, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsOrders, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel5.ResumeLayout(False)
        Me.Panel4.ResumeLayout(False)
        Me.Panel3.ResumeLayout(False)
        CType(Me.txtOrderNum, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel6.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents frm白單收據維護_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents _frm白單收據維護_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frm白單收據維護_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frm白單收據維護_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frm白單收據維護_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents Panel2 As Panel
    Friend WithEvents UltraSplitter1 As Infragistics.Win.Misc.UltraSplitter
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel4 As Panel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents btnAddOrderNum As Infragistics.Win.Misc.UltraButton
    Friend WithEvents txtOrderNum As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents grdReceipts As UltraGrid
    Friend WithEvents dsOrders As UltraDataSource
    Friend WithEvents bwLoading As System.ComponentModel.BackgroundWorker
    Friend WithEvents Panel5 As System.Windows.Forms.Panel
    Friend WithEvents btnRemove As Infragistics.Win.Misc.UltraButton
    Friend WithEvents bwUpdate As System.ComponentModel.BackgroundWorker
    Friend WithEvents Panel6 As System.Windows.Forms.Panel
    Friend WithEvents lblTitle As Infragistics.Win.Misc.UltraLabel
End Class
