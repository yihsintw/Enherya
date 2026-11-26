<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ucImageDemo
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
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
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance10 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance25 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
        Dim UltraGridColumn1 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_id")
        Dim UltraGridColumn2 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name")
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance18 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance28 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance29 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance30 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance31 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance32 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_id")
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim UltraGridBand2 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
        Dim UltraGridColumn3 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
        Dim Appearance19 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance20 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Me.pnlHeader = New System.Windows.Forms.Panel
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel
        Me.pnlHealItemsSelector = New System.Windows.Forms.Panel
        Me.lblDetailNo = New Infragistics.Win.Misc.UltraLabel
        Me.cboDetail = New Infragistics.Win.UltraWinEditors.UltraComboEditor
        Me.UltraLabel4 = New Infragistics.Win.Misc.UltraLabel
        Me.lblItemNo = New Infragistics.Win.Misc.UltraLabel
        Me.cboItem = New Infragistics.Win.UltraWinEditors.UltraComboEditor
        Me.lblItemCaption = New Infragistics.Win.Misc.UltraLabel
        Me.lblMasterNo = New Infragistics.Win.Misc.UltraLabel
        Me.cboMaster = New Infragistics.Win.UltraWinEditors.UltraComboEditor
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.grdCust = New Infragistics.Win.UltraWinGrid.UltraGrid
        Me.dsCustomer = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.UltraSplitter1 = New Infragistics.Win.Misc.UltraSplitter
        Me.grdOrders = New Infragistics.Win.UltraWinGrid.UltraGrid
        Me.dsOrderNums = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.pnlPhoto = New System.Windows.Forms.Panel
        Me.pnlHeader.SuspendLayout()
        Me.pnlHealItemsSelector.SuspendLayout()
        CType(Me.cboDetail, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cboItem, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cboMaster, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.grdCust, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsCustomer, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.grdOrders, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsOrderNums, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlHeader
        '
        Me.pnlHeader.BackColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.pnlHeader.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlHeader.Controls.Add(Me.UltraLabel1)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(1055, 34)
        Me.pnlHeader.TabIndex = 1
        '
        'UltraLabel1
        '
        Appearance1.TextHAlignAsString = "Center"
        Appearance1.TextVAlignAsString = "Middle"
        Me.UltraLabel1.Appearance = Appearance1
        Me.UltraLabel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.UltraLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle))
        Me.UltraLabel1.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel1.Name = "UltraLabel1"
        Me.UltraLabel1.Size = New System.Drawing.Size(1053, 32)
        Me.UltraLabel1.TabIndex = 0
        Me.UltraLabel1.Text = "療程成果展示"
        '
        'pnlHealItemsSelector
        '
        Me.pnlHealItemsSelector.BackColor = System.Drawing.SystemColors.Window
        Me.pnlHealItemsSelector.Controls.Add(Me.lblDetailNo)
        Me.pnlHealItemsSelector.Controls.Add(Me.cboDetail)
        Me.pnlHealItemsSelector.Controls.Add(Me.UltraLabel4)
        Me.pnlHealItemsSelector.Controls.Add(Me.lblItemNo)
        Me.pnlHealItemsSelector.Controls.Add(Me.cboItem)
        Me.pnlHealItemsSelector.Controls.Add(Me.lblItemCaption)
        Me.pnlHealItemsSelector.Controls.Add(Me.lblMasterNo)
        Me.pnlHealItemsSelector.Controls.Add(Me.cboMaster)
        Me.pnlHealItemsSelector.Controls.Add(Me.UltraLabel2)
        Me.pnlHealItemsSelector.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHealItemsSelector.Location = New System.Drawing.Point(0, 34)
        Me.pnlHealItemsSelector.Name = "pnlHealItemsSelector"
        Me.pnlHealItemsSelector.Size = New System.Drawing.Size(1055, 28)
        Me.pnlHealItemsSelector.TabIndex = 2
        '
        'lblDetailNo
        '
        Appearance2.TextHAlignAsString = "Left"
        Appearance2.TextVAlignAsString = "Middle"
        Me.lblDetailNo.Appearance = Appearance2
        Me.lblDetailNo.Dock = System.Windows.Forms.DockStyle.Left
        Me.lblDetailNo.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDetailNo.Location = New System.Drawing.Point(888, 0)
        Me.lblDetailNo.Name = "lblDetailNo"
        Me.lblDetailNo.Size = New System.Drawing.Size(129, 28)
        Me.lblDetailNo.TabIndex = 8
        '
        'cboDetail
        '
        Appearance3.BackColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(254, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cboDetail.Appearance = Appearance3
        Me.cboDetail.AutoSize = False
        Me.cboDetail.BackColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(254, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cboDetail.Dock = System.Windows.Forms.DockStyle.Left
        Me.cboDetail.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cboDetail.Enabled = False
        Me.cboDetail.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboDetail.Location = New System.Drawing.Point(772, 0)
        Me.cboDetail.Name = "cboDetail"
        Me.cboDetail.Size = New System.Drawing.Size(116, 28)
        Me.cboDetail.TabIndex = 7
        '
        'UltraLabel4
        '
        Appearance4.TextHAlignAsString = "Right"
        Appearance4.TextVAlignAsString = "Middle"
        Me.UltraLabel4.Appearance = Appearance4
        Me.UltraLabel4.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UltraLabel4.Location = New System.Drawing.Point(705, 0)
        Me.UltraLabel4.Name = "UltraLabel4"
        Me.UltraLabel4.Size = New System.Drawing.Size(67, 28)
        Me.UltraLabel4.TabIndex = 6
        Me.UltraLabel4.Text = "療程部位"
        '
        'lblItemNo
        '
        Appearance5.TextHAlignAsString = "Left"
        Appearance5.TextVAlignAsString = "Middle"
        Me.lblItemNo.Appearance = Appearance5
        Me.lblItemNo.Dock = System.Windows.Forms.DockStyle.Left
        Me.lblItemNo.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblItemNo.Location = New System.Drawing.Point(576, 0)
        Me.lblItemNo.Name = "lblItemNo"
        Me.lblItemNo.Size = New System.Drawing.Size(129, 28)
        Me.lblItemNo.TabIndex = 5
        '
        'cboItem
        '
        Appearance6.BackColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(254, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cboItem.Appearance = Appearance6
        Me.cboItem.AutoSize = False
        Me.cboItem.BackColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(254, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cboItem.Dock = System.Windows.Forms.DockStyle.Left
        Me.cboItem.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cboItem.Enabled = False
        Me.cboItem.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboItem.Location = New System.Drawing.Point(432, 0)
        Me.cboItem.Name = "cboItem"
        Me.cboItem.Size = New System.Drawing.Size(144, 28)
        Me.cboItem.TabIndex = 4
        '
        'lblItemCaption
        '
        Appearance7.TextHAlignAsString = "Right"
        Appearance7.TextVAlignAsString = "Middle"
        Me.lblItemCaption.Appearance = Appearance7
        Me.lblItemCaption.Dock = System.Windows.Forms.DockStyle.Left
        Me.lblItemCaption.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblItemCaption.Location = New System.Drawing.Point(365, 0)
        Me.lblItemCaption.Name = "lblItemCaption"
        Me.lblItemCaption.Size = New System.Drawing.Size(67, 28)
        Me.lblItemCaption.TabIndex = 3
        Me.lblItemCaption.Text = "療程細項"
        '
        'lblMasterNo
        '
        Appearance8.TextHAlignAsString = "Left"
        Appearance8.TextVAlignAsString = "Middle"
        Me.lblMasterNo.Appearance = Appearance8
        Me.lblMasterNo.Dock = System.Windows.Forms.DockStyle.Left
        Me.lblMasterNo.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMasterNo.Location = New System.Drawing.Point(242, 0)
        Me.lblMasterNo.Name = "lblMasterNo"
        Me.lblMasterNo.Size = New System.Drawing.Size(123, 28)
        Me.lblMasterNo.TabIndex = 2
        '
        'cboMaster
        '
        Appearance9.BackColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(254, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cboMaster.Appearance = Appearance9
        Me.cboMaster.AutoSize = False
        Me.cboMaster.BackColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(254, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cboMaster.Dock = System.Windows.Forms.DockStyle.Left
        Me.cboMaster.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cboMaster.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboMaster.Location = New System.Drawing.Point(67, 0)
        Me.cboMaster.Name = "cboMaster"
        Me.cboMaster.Size = New System.Drawing.Size(175, 28)
        Me.cboMaster.TabIndex = 1
        '
        'UltraLabel2
        '
        Appearance10.TextHAlignAsString = "Right"
        Appearance10.TextVAlignAsString = "Middle"
        Me.UltraLabel2.Appearance = Appearance10
        Me.UltraLabel2.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UltraLabel2.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel2.Name = "UltraLabel2"
        Me.UltraLabel2.Size = New System.Drawing.Size(67, 28)
        Me.UltraLabel2.TabIndex = 0
        Me.UltraLabel2.Text = "療程分類"
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.grdCust)
        Me.Panel1.Controls.Add(Me.UltraSplitter1)
        Me.Panel1.Controls.Add(Me.grdOrders)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel1.Location = New System.Drawing.Point(0, 62)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(138, 443)
        Me.Panel1.TabIndex = 3
        '
        'grdCust
        '
        Me.grdCust.DataMember = Nothing
        Me.grdCust.DataSource = Me.dsCustomer
        Appearance25.BackColor = System.Drawing.Color.White
        Appearance25.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance25.BackGradientStyle = Infragistics.Win.GradientStyle.ForwardDiagonal
        Me.grdCust.DisplayLayout.Appearance = Appearance25
        UltraGridColumn1.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn1.Header.VisiblePosition = 0
        UltraGridColumn1.Hidden = True
        UltraGridColumn2.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn2.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        Appearance11.TextHAlignAsString = "Center"
        UltraGridColumn2.Header.Appearance = Appearance11
        UltraGridColumn2.Header.Caption = "療程客戶"
        UltraGridColumn2.Header.VisiblePosition = 1
        UltraGridColumn2.Width = 104
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn1, UltraGridColumn2})
        Appearance18.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        UltraGridBand1.Header.Appearance = Appearance18
        Me.grdCust.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Me.grdCust.DisplayLayout.InterBandSpacing = 10
        Appearance28.BackColor = System.Drawing.Color.Transparent
        Me.grdCust.DisplayLayout.Override.CardAreaAppearance = Appearance28
        Appearance29.BackColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance29.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Appearance29.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance29.ForeColor = System.Drawing.Color.Black
        Appearance29.TextHAlignAsString = "Left"
        Appearance29.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        Me.grdCust.DisplayLayout.Override.HeaderAppearance = Appearance29
        Appearance30.BorderColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Me.grdCust.DisplayLayout.Override.RowAppearance = Appearance30
        Appearance31.BackColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance31.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Appearance31.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Me.grdCust.DisplayLayout.Override.RowSelectorAppearance = Appearance31
        Me.grdCust.DisplayLayout.Override.RowSelectorWidth = 12
        Me.grdCust.DisplayLayout.Override.RowSpacingBefore = 2
        Appearance32.BackColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Appearance32.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance32.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance32.ForeColor = System.Drawing.Color.Black
        Me.grdCust.DisplayLayout.Override.SelectedRowAppearance = Appearance32
        Me.grdCust.DisplayLayout.RowConnectorColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Me.grdCust.DisplayLayout.RowConnectorStyle = Infragistics.Win.UltraWinGrid.RowConnectorStyle.Solid
        Me.grdCust.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdCust.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grdCust.Location = New System.Drawing.Point(0, 0)
        Me.grdCust.Name = "grdCust"
        Me.grdCust.Size = New System.Drawing.Size(138, 190)
        Me.grdCust.TabIndex = 4
        '
        'dsCustomer
        '
        Me.dsCustomer.Band.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2})
        '
        'UltraSplitter1
        '
        Me.UltraSplitter1.BackColor = System.Drawing.SystemColors.Control
        Me.UltraSplitter1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.UltraSplitter1.Location = New System.Drawing.Point(0, 190)
        Me.UltraSplitter1.Name = "UltraSplitter1"
        Me.UltraSplitter1.RestoreExtent = 247
        Me.UltraSplitter1.Size = New System.Drawing.Size(138, 6)
        Me.UltraSplitter1.TabIndex = 6
        '
        'grdOrders
        '
        Me.grdOrders.DataMember = Nothing
        Me.grdOrders.DataSource = Me.dsOrderNums
        Appearance12.BackColor = System.Drawing.Color.White
        Appearance12.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance12.BackGradientStyle = Infragistics.Win.GradientStyle.ForwardDiagonal
        Me.grdOrders.DisplayLayout.Appearance = Appearance12
        UltraGridColumn3.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn3.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        Appearance19.TextHAlignAsString = "Center"
        UltraGridColumn3.Header.Appearance = Appearance19
        UltraGridColumn3.Header.Caption = "訂單編號"
        UltraGridColumn3.Header.VisiblePosition = 0
        UltraGridColumn3.Width = 104
        UltraGridBand2.Columns.AddRange(New Object() {UltraGridColumn3})
        Appearance20.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        UltraGridBand2.Header.Appearance = Appearance20
        Me.grdOrders.DisplayLayout.BandsSerializer.Add(UltraGridBand2)
        Me.grdOrders.DisplayLayout.InterBandSpacing = 10
        Appearance13.BackColor = System.Drawing.Color.Transparent
        Me.grdOrders.DisplayLayout.Override.CardAreaAppearance = Appearance13
        Appearance14.BackColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance14.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Appearance14.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance14.ForeColor = System.Drawing.Color.Black
        Appearance14.TextHAlignAsString = "Left"
        Appearance14.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        Me.grdOrders.DisplayLayout.Override.HeaderAppearance = Appearance14
        Appearance15.BorderColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Me.grdOrders.DisplayLayout.Override.RowAppearance = Appearance15
        Appearance16.BackColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance16.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Appearance16.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Me.grdOrders.DisplayLayout.Override.RowSelectorAppearance = Appearance16
        Me.grdOrders.DisplayLayout.Override.RowSelectorWidth = 12
        Me.grdOrders.DisplayLayout.Override.RowSpacingBefore = 2
        Appearance17.BackColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Appearance17.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance17.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance17.ForeColor = System.Drawing.Color.Black
        Me.grdOrders.DisplayLayout.Override.SelectedRowAppearance = Appearance17
        Me.grdOrders.DisplayLayout.RowConnectorColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Me.grdOrders.DisplayLayout.RowConnectorStyle = Infragistics.Win.UltraWinGrid.RowConnectorStyle.Solid
        Me.grdOrders.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.grdOrders.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grdOrders.Location = New System.Drawing.Point(0, 196)
        Me.grdOrders.Name = "grdOrders"
        Me.grdOrders.Size = New System.Drawing.Size(138, 247)
        Me.grdOrders.TabIndex = 5
        '
        'dsOrderNums
        '
        Me.dsOrderNums.Band.Columns.AddRange(New Object() {UltraDataColumn3})
        '
        'pnlPhoto
        '
        Me.pnlPhoto.AutoScroll = True
        Me.pnlPhoto.BackColor = System.Drawing.Color.White
        Me.pnlPhoto.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlPhoto.Location = New System.Drawing.Point(138, 62)
        Me.pnlPhoto.Name = "pnlPhoto"
        Me.pnlPhoto.Size = New System.Drawing.Size(917, 443)
        Me.pnlPhoto.TabIndex = 4
        '
        'ucImageDemo
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.pnlPhoto)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.pnlHealItemsSelector)
        Me.Controls.Add(Me.pnlHeader)
        Me.Name = "ucImageDemo"
        Me.Size = New System.Drawing.Size(1055, 505)
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHealItemsSelector.ResumeLayout(False)
        CType(Me.cboDetail, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cboItem, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cboMaster, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        CType(Me.grdCust, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsCustomer, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.grdOrders, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsOrderNums, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents pnlHeader As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents pnlHealItemsSelector As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents cboMaster As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents lblDetailNo As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents cboDetail As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel4 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents lblItemNo As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents cboItem As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents lblItemCaption As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents lblMasterNo As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents grdCust As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents dsCustomer As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents pnlPhoto As System.Windows.Forms.Panel
    Friend WithEvents UltraSplitter1 As Infragistics.Win.Misc.UltraSplitter
    Friend WithEvents grdOrders As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents dsOrderNums As Infragistics.Win.UltraWinDataSource.UltraDataSource

End Class
