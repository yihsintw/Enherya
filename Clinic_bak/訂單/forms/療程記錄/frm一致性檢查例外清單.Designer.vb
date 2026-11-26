<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm一致性檢查例外清單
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
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("關閉")
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("儲存變更")
        Dim ButtonTool3 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("關閉")
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool4 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("儲存變更")
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance22 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
        Dim UltraGridColumn1 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("except_descr")
        Dim UltraGridColumn2 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("heal_detail_no")
        Dim UltraGridColumn3 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("item_name")
        Dim Appearance24 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance29 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance25 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance26 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance27 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance28 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("except_descr")
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("heal_detail_no")
        Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("item_name")
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm一致性檢查例外清單))
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance19 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance20 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance21 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me.frm一致性檢查例外清單_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        Me.grdResult = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsItems = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.btnRemove = New Infragistics.Win.Misc.UltraButton()
        Me.btnAdd = New Infragistics.Win.Misc.UltraButton()
        Me.cbxHealDetail = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel6 = New Infragistics.Win.Misc.UltraLabel()
        Me.cbxHealPart = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel4 = New Infragistics.Win.Misc.UltraLabel()
        Me.cbxHealItem = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel()
        Me.cbxHealMaster = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel5 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.lblTotalCount = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.cbxExceptionName = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me._frm一致性檢查例外清單_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frm一致性檢查例外清單_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frm一致性檢查例外清單_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frm一致性檢查例外清單_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.bwLoad = New System.ComponentModel.BackgroundWorker()
        Me.bwUpdate = New System.ComponentModel.BackgroundWorker()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.frm一致性檢查例外清單_Fill_Panel.ClientArea.SuspendLayout()
        Me.frm一致性檢查例外清單_Fill_Panel.SuspendLayout()
        CType(Me.grdResult, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsItems, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        CType(Me.cbxHealDetail, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cbxHealPart, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cbxHealItem, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cbxHealMaster, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.cbxExceptionName, System.ComponentModel.ISupportInitialize).BeginInit()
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
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1, ButtonTool2})
        UltraToolbar1.Text = "UltraToolbar1"
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
        Appearance12.Image = Global.Clinic13.My.Resources.Resources.PurpleSquare
        ButtonTool3.SharedPropsInternal.AppearancesSmall.Appearance = Appearance12
        ButtonTool3.SharedPropsInternal.Caption = "關閉閉"
        ButtonTool3.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        Appearance13.Image = CType(resources.GetObject("Appearance13.Image"), Object)
        ButtonTool4.SharedPropsInternal.AppearancesSmall.Appearance = Appearance13
        ButtonTool4.SharedPropsInternal.Caption = "儲存變更"
        ButtonTool4.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool4.SharedPropsInternal.Enabled = False
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool3, ButtonTool4})
        '
        'frm一致性檢查例外清單_Fill_Panel
        '
        '
        'frm一致性檢查例外清單_Fill_Panel.ClientArea
        '
        Me.frm一致性檢查例外清單_Fill_Panel.ClientArea.Controls.Add(Me.grdResult)
        Me.frm一致性檢查例外清單_Fill_Panel.ClientArea.Controls.Add(Me.Panel2)
        Me.frm一致性檢查例外清單_Fill_Panel.ClientArea.Controls.Add(Me.Panel1)
        Me.frm一致性檢查例外清單_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        Me.frm一致性檢查例外清單_Fill_Panel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.frm一致性檢查例外清單_Fill_Panel.Location = New System.Drawing.Point(0, 29)
        Me.frm一致性檢查例外清單_Fill_Panel.Name = "frm一致性檢查例外清單_Fill_Panel"
        Me.frm一致性檢查例外清單_Fill_Panel.Size = New System.Drawing.Size(1183, 472)
        Me.frm一致性檢查例外清單_Fill_Panel.TabIndex = 0
        '
        'grdResult
        '
        Me.grdResult.DataSource = Me.dsItems
        Appearance22.BackColor = System.Drawing.Color.White
        Me.grdResult.DisplayLayout.Appearance = Appearance22
        UltraGridColumn1.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn1.Header.Caption = "例外排除清單項目"
        UltraGridColumn1.Header.VisiblePosition = 0
        UltraGridColumn1.Width = 217
        UltraGridColumn2.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn2.Header.Caption = "療程代碼"
        UltraGridColumn2.Header.VisiblePosition = 1
        UltraGridColumn2.Width = 178
        UltraGridColumn3.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn3.Header.Caption = "療程項目"
        UltraGridColumn3.Header.VisiblePosition = 2
        UltraGridColumn3.Width = 509
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn1, UltraGridColumn2, UltraGridColumn3})
        Appearance24.FontData.SizeInPoints = 11.0!
        Appearance24.TextHAlignAsString = "Left"
        UltraGridBand1.Override.CellAppearance = Appearance24
        UltraGridBand1.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        Appearance29.FontData.SizeInPoints = 11.0!
        Appearance29.TextHAlignAsString = "Left"
        UltraGridBand1.Override.HeaderAppearance = Appearance29
        UltraGridBand1.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Me.grdResult.DisplayLayout.Override.AllowAddNew = Infragistics.Win.UltraWinGrid.AllowAddNew.TemplateOnBottom
        Me.grdResult.DisplayLayout.Override.AllowDelete = Infragistics.Win.DefaultableBoolean.[True]
        Me.grdResult.DisplayLayout.Override.AllowUpdate = Infragistics.Win.DefaultableBoolean.[True]
        Appearance25.BackColor = System.Drawing.Color.Transparent
        Me.grdResult.DisplayLayout.Override.CardAreaAppearance = Appearance25
        Appearance26.BackColor = System.Drawing.Color.FromArgb(CType(CType(89, Byte), Integer), CType(CType(135, Byte), Integer), CType(CType(214, Byte), Integer))
        Appearance26.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(7, Byte), Integer), CType(CType(59, Byte), Integer), CType(CType(150, Byte), Integer))
        Appearance26.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance26.FontData.BoldAsString = "True"
        Appearance26.FontData.Name = "Arial"
        Appearance26.FontData.SizeInPoints = 10.0!
        Appearance26.ForeColor = System.Drawing.Color.White
        Appearance26.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        Me.grdResult.DisplayLayout.Override.HeaderAppearance = Appearance26
        Appearance27.BackColor = System.Drawing.Color.FromArgb(CType(CType(89, Byte), Integer), CType(CType(135, Byte), Integer), CType(CType(214, Byte), Integer))
        Appearance27.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(7, Byte), Integer), CType(CType(59, Byte), Integer), CType(CType(150, Byte), Integer))
        Appearance27.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Me.grdResult.DisplayLayout.Override.RowSelectorAppearance = Appearance27
        Appearance28.BackColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(148, Byte), Integer))
        Appearance28.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(149, Byte), Integer), CType(CType(21, Byte), Integer))
        Appearance28.BackGradientStyle = Infragistics.Win.GradientStyle.None
        Appearance28.ForeColor = System.Drawing.Color.Black
        Me.grdResult.DisplayLayout.Override.SelectedRowAppearance = Appearance28
        Me.grdResult.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdResult.Location = New System.Drawing.Point(0, 52)
        Me.grdResult.Name = "grdResult"
        Me.grdResult.Size = New System.Drawing.Size(1183, 420)
        Me.grdResult.TabIndex = 2
        '
        'dsItems
        '
        Me.dsItems.Band.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3})
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.btnRemove)
        Me.Panel2.Controls.Add(Me.btnAdd)
        Me.Panel2.Controls.Add(Me.cbxHealDetail)
        Me.Panel2.Controls.Add(Me.UltraLabel6)
        Me.Panel2.Controls.Add(Me.cbxHealPart)
        Me.Panel2.Controls.Add(Me.UltraLabel4)
        Me.Panel2.Controls.Add(Me.cbxHealItem)
        Me.Panel2.Controls.Add(Me.UltraLabel3)
        Me.Panel2.Controls.Add(Me.cbxHealMaster)
        Me.Panel2.Controls.Add(Me.UltraLabel5)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel2.Location = New System.Drawing.Point(0, 26)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(1183, 26)
        Me.Panel2.TabIndex = 1
        '
        'btnRemove
        '
        Appearance6.Image = CType(resources.GetObject("Appearance6.Image"), Object)
        Me.btnRemove.Appearance = Appearance6
        Me.btnRemove.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnRemove.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.btnRemove.Location = New System.Drawing.Point(1053, 0)
        Me.btnRemove.Name = "btnRemove"
        Me.btnRemove.Size = New System.Drawing.Size(70, 26)
        Me.btnRemove.TabIndex = 9
        Me.btnRemove.Text = "移除"
        '
        'btnAdd
        '
        Appearance5.Image = Global.Clinic13.My.Resources.Resources.add
        Me.btnAdd.Appearance = Appearance5
        Me.btnAdd.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnAdd.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.btnAdd.Location = New System.Drawing.Point(983, 0)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(70, 26)
        Me.btnAdd.TabIndex = 8
        Me.btnAdd.Text = "新增"
        '
        'cbxHealDetail
        '
        Me.cbxHealDetail.AutoSize = False
        Me.cbxHealDetail.Dock = System.Windows.Forms.DockStyle.Left
        Me.cbxHealDetail.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cbxHealDetail.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.cbxHealDetail.Location = New System.Drawing.Point(753, 0)
        Me.cbxHealDetail.Name = "cbxHealDetail"
        Me.cbxHealDetail.Size = New System.Drawing.Size(230, 26)
        Me.cbxHealDetail.TabIndex = 7
        '
        'UltraLabel6
        '
        Appearance1.TextHAlignAsString = "Right"
        Appearance1.TextVAlignAsString = "Middle"
        Me.UltraLabel6.Appearance = Appearance1
        Me.UltraLabel6.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel6.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel6.Location = New System.Drawing.Point(700, 0)
        Me.UltraLabel6.Name = "UltraLabel6"
        Me.UltraLabel6.Size = New System.Drawing.Size(53, 26)
        Me.UltraLabel6.TabIndex = 6
        Me.UltraLabel6.Text = "方式:"
        '
        'cbxHealPart
        '
        Me.cbxHealPart.AutoSize = False
        Me.cbxHealPart.Dock = System.Windows.Forms.DockStyle.Left
        Me.cbxHealPart.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cbxHealPart.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.cbxHealPart.Location = New System.Drawing.Point(570, 0)
        Me.cbxHealPart.Name = "cbxHealPart"
        Me.cbxHealPart.Size = New System.Drawing.Size(130, 26)
        Me.cbxHealPart.TabIndex = 5
        '
        'UltraLabel4
        '
        Appearance4.TextHAlignAsString = "Right"
        Appearance4.TextVAlignAsString = "Middle"
        Me.UltraLabel4.Appearance = Appearance4
        Me.UltraLabel4.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel4.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel4.Location = New System.Drawing.Point(514, 0)
        Me.UltraLabel4.Name = "UltraLabel4"
        Me.UltraLabel4.Size = New System.Drawing.Size(56, 26)
        Me.UltraLabel4.TabIndex = 4
        Me.UltraLabel4.Text = "部位:"
        '
        'cbxHealItem
        '
        Me.cbxHealItem.AutoSize = False
        Me.cbxHealItem.Dock = System.Windows.Forms.DockStyle.Left
        Me.cbxHealItem.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cbxHealItem.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.cbxHealItem.Location = New System.Drawing.Point(289, 0)
        Me.cbxHealItem.Name = "cbxHealItem"
        Me.cbxHealItem.Size = New System.Drawing.Size(225, 26)
        Me.cbxHealItem.TabIndex = 3
        '
        'UltraLabel3
        '
        Appearance2.TextHAlignAsString = "Right"
        Appearance2.TextVAlignAsString = "Middle"
        Me.UltraLabel3.Appearance = Appearance2
        Me.UltraLabel3.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel3.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel3.Location = New System.Drawing.Point(232, 0)
        Me.UltraLabel3.Name = "UltraLabel3"
        Me.UltraLabel3.Size = New System.Drawing.Size(57, 26)
        Me.UltraLabel3.TabIndex = 2
        Me.UltraLabel3.Text = "項目:"
        '
        'cbxHealMaster
        '
        Me.cbxHealMaster.AutoSize = False
        Me.cbxHealMaster.Dock = System.Windows.Forms.DockStyle.Left
        Me.cbxHealMaster.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cbxHealMaster.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.cbxHealMaster.Location = New System.Drawing.Point(87, 0)
        Me.cbxHealMaster.Name = "cbxHealMaster"
        Me.cbxHealMaster.Size = New System.Drawing.Size(145, 26)
        Me.cbxHealMaster.TabIndex = 1
        '
        'UltraLabel5
        '
        Appearance3.TextHAlignAsString = "Right"
        Appearance3.TextVAlignAsString = "Middle"
        Me.UltraLabel5.Appearance = Appearance3
        Me.UltraLabel5.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel5.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel5.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel5.Name = "UltraLabel5"
        Me.UltraLabel5.Size = New System.Drawing.Size(87, 26)
        Me.UltraLabel5.TabIndex = 0
        Me.UltraLabel5.Text = "療程類別:"
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.lblTotalCount)
        Me.Panel1.Controls.Add(Me.UltraLabel2)
        Me.Panel1.Controls.Add(Me.cbxExceptionName)
        Me.Panel1.Controls.Add(Me.UltraLabel1)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1183, 26)
        Me.Panel1.TabIndex = 0
        '
        'lblTotalCount
        '
        Appearance19.TextHAlignAsString = "Right"
        Appearance19.TextVAlignAsString = "Middle"
        Me.lblTotalCount.Appearance = Appearance19
        Me.lblTotalCount.Dock = System.Windows.Forms.DockStyle.Left
        Me.lblTotalCount.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lblTotalCount.Location = New System.Drawing.Point(412, 0)
        Me.lblTotalCount.Name = "lblTotalCount"
        Me.lblTotalCount.Size = New System.Drawing.Size(80, 26)
        Me.lblTotalCount.TabIndex = 3
        '
        'UltraLabel2
        '
        Appearance20.TextVAlignAsString = "Middle"
        Me.UltraLabel2.Appearance = Appearance20
        Me.UltraLabel2.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel2.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel2.Location = New System.Drawing.Point(329, 0)
        Me.UltraLabel2.Name = "UltraLabel2"
        Me.UltraLabel2.Size = New System.Drawing.Size(83, 26)
        Me.UltraLabel2.TabIndex = 2
        Me.UltraLabel2.Text = "項目筆數:"
        '
        'cbxExceptionName
        '
        Me.cbxExceptionName.AutoSize = False
        Me.cbxExceptionName.Dock = System.Windows.Forms.DockStyle.Left
        Me.cbxExceptionName.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cbxExceptionName.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.cbxExceptionName.Location = New System.Drawing.Point(143, 0)
        Me.cbxExceptionName.Name = "cbxExceptionName"
        Me.cbxExceptionName.Size = New System.Drawing.Size(186, 26)
        Me.cbxExceptionName.TabIndex = 1
        '
        'UltraLabel1
        '
        Appearance21.TextVAlignAsString = "Middle"
        Me.UltraLabel1.Appearance = Appearance21
        Me.UltraLabel1.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel1.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel1.Name = "UltraLabel1"
        Me.UltraLabel1.Size = New System.Drawing.Size(143, 26)
        Me.UltraLabel1.TabIndex = 0
        Me.UltraLabel1.Text = "例外排除清單項目"
        '
        '_frm一致性檢查例外清單_Toolbars_Dock_Area_Left
        '
        Me._frm一致性檢查例外清單_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm一致性檢查例外清單_Toolbars_Dock_Area_Left.BackColor = System.Drawing.SystemColors.Control
        Me._frm一致性檢查例外清單_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._frm一致性檢查例外清單_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frm一致性檢查例外清單_Toolbars_Dock_Area_Left.Location = New System.Drawing.Point(0, 29)
        Me._frm一致性檢查例外清單_Toolbars_Dock_Area_Left.Name = "_frm一致性檢查例外清單_Toolbars_Dock_Area_Left"
        Me._frm一致性檢查例外清單_Toolbars_Dock_Area_Left.Size = New System.Drawing.Size(0, 472)
        Me._frm一致性檢查例外清單_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frm一致性檢查例外清單_Toolbars_Dock_Area_Right
        '
        Me._frm一致性檢查例外清單_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm一致性檢查例外清單_Toolbars_Dock_Area_Right.BackColor = System.Drawing.SystemColors.Control
        Me._frm一致性檢查例外清單_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._frm一致性檢查例外清單_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frm一致性檢查例外清單_Toolbars_Dock_Area_Right.Location = New System.Drawing.Point(1183, 29)
        Me._frm一致性檢查例外清單_Toolbars_Dock_Area_Right.Name = "_frm一致性檢查例外清單_Toolbars_Dock_Area_Right"
        Me._frm一致性檢查例外清單_Toolbars_Dock_Area_Right.Size = New System.Drawing.Size(0, 472)
        Me._frm一致性檢查例外清單_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frm一致性檢查例外清單_Toolbars_Dock_Area_Top
        '
        Me._frm一致性檢查例外清單_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm一致性檢查例外清單_Toolbars_Dock_Area_Top.BackColor = System.Drawing.SystemColors.Control
        Me._frm一致性檢查例外清單_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._frm一致性檢查例外清單_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frm一致性檢查例外清單_Toolbars_Dock_Area_Top.Location = New System.Drawing.Point(0, 0)
        Me._frm一致性檢查例外清單_Toolbars_Dock_Area_Top.Name = "_frm一致性檢查例外清單_Toolbars_Dock_Area_Top"
        Me._frm一致性檢查例外清單_Toolbars_Dock_Area_Top.Size = New System.Drawing.Size(1183, 29)
        Me._frm一致性檢查例外清單_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frm一致性檢查例外清單_Toolbars_Dock_Area_Bottom
        '
        Me._frm一致性檢查例外清單_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm一致性檢查例外清單_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.SystemColors.Control
        Me._frm一致性檢查例外清單_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._frm一致性檢查例外清單_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frm一致性檢查例外清單_Toolbars_Dock_Area_Bottom.Location = New System.Drawing.Point(0, 501)
        Me._frm一致性檢查例外清單_Toolbars_Dock_Area_Bottom.Name = "_frm一致性檢查例外清單_Toolbars_Dock_Area_Bottom"
        Me._frm一致性檢查例外清單_Toolbars_Dock_Area_Bottom.Size = New System.Drawing.Size(1183, 0)
        Me._frm一致性檢查例外清單_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'bwLoad
        '
        '
        'bwUpdate
        '
        '
        'frm一致性檢查例外清單
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1183, 501)
        Me.Controls.Add(Me.frm一致性檢查例外清單_Fill_Panel)
        Me.Controls.Add(Me._frm一致性檢查例外清單_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._frm一致性檢查例外清單_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._frm一致性檢查例外清單_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me._frm一致性檢查例外清單_Toolbars_Dock_Area_Top)
        Me.KeyPreview = True
        Me.Name = "frm一致性檢查例外清單"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "一致性檢查例外清單"
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.frm一致性檢查例外清單_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.frm一致性檢查例外清單_Fill_Panel.ResumeLayout(False)
        CType(Me.grdResult, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsItems, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        CType(Me.cbxHealDetail, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cbxHealPart, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cbxHealItem, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cbxHealMaster, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        CType(Me.cbxExceptionName, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents frm一致性檢查例外清單_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents _frm一致性檢查例外清單_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frm一致性檢查例外清單_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frm一致性檢查例外清單_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frm一致性檢查例外清單_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents Panel1 As Panel
    Friend WithEvents cbxExceptionName As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents bwLoad As System.ComponentModel.BackgroundWorker
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents lblTotalCount As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents grdResult As UltraGrid
    Friend WithEvents Panel2 As Panel
    Friend WithEvents cbxHealMaster As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel5 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents dsItems As UltraDataSource
    Friend WithEvents cbxHealDetail As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel6 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents cbxHealPart As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel4 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents cbxHealItem As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel3 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents btnRemove As Infragistics.Win.Misc.UltraButton
    Friend WithEvents btnAdd As Infragistics.Win.Misc.UltraButton
    Friend WithEvents bwUpdate As System.ComponentModel.BackgroundWorker
End Class
