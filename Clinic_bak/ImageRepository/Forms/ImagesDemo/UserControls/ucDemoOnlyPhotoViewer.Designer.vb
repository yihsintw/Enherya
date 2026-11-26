<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ucDemoOnlyPhotoViewer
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
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("cust_images", -1)
        Dim UltraGridColumn1 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pkey")
        Dim UltraGridColumn2 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("img_id")
        Dim UltraGridColumn3 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_id")
        Dim UltraGridColumn4 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
        Dim UltraGridColumn5 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("time_stamp")
        Dim UltraGridColumn6 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("img")
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("img_id")
        Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_id")
        Dim UltraDataColumn4 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn5 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("time_stamp")
        Dim UltraDataColumn6 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("img")
        Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim UltraGridBand2 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("cust_images", -1)
        Dim UltraGridColumn7 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pkey")
        Dim UltraGridColumn8 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("img_id")
        Dim UltraGridColumn9 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_id")
        Dim UltraGridColumn10 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
        Dim UltraGridColumn11 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("time_stamp")
        Dim UltraGridColumn12 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("img")
        Dim UltraDataColumn7 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn8 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("img_id")
        Dim UltraDataColumn9 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_id")
        Dim UltraDataColumn10 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn11 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("time_stamp")
        Dim UltraDataColumn12 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("img")
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Me.tpnlImages = New System.Windows.Forms.TableLayoutPanel
        Me.pnlBeforeOperate = New System.Windows.Forms.Panel
        Me.grdBeforeOperate = New Infragistics.Win.UltraWinGrid.UltraGrid
        Me.UltraCalcManager1 = New Infragistics.Win.UltraWinCalcManager.UltraCalcManager(Me.components)
        Me.dsBeforeOperate = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.lblBeforeOperateHeader = New Infragistics.Win.Misc.UltraLabel
        Me.pnlAfterOperate = New System.Windows.Forms.Panel
        Me.grdAfterOperate = New Infragistics.Win.UltraWinGrid.UltraGrid
        Me.dsAfterOperate = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.Panel2 = New System.Windows.Forms.Panel
        Me.lblAfterOperateHeader = New Infragistics.Win.Misc.UltraLabel
        Me.bwLoadImages = New System.ComponentModel.BackgroundWorker
        Me.Panel3 = New System.Windows.Forms.Panel
        Me.lblItemName = New Infragistics.Win.Misc.UltraLabel
        Me.pb = New Infragistics.Win.UltraWinProgressBar.UltraProgressBar
        Me.UltraLabel4 = New Infragistics.Win.Misc.UltraLabel
        Me.lblOrderNum = New Infragistics.Win.Misc.UltraLabel
        Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel
        Me.lblCustName = New Infragistics.Win.Misc.UltraLabel
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.tpnlImages.SuspendLayout()
        Me.pnlBeforeOperate.SuspendLayout()
        CType(Me.grdBeforeOperate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraCalcManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsBeforeOperate, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.pnlAfterOperate.SuspendLayout()
        CType(Me.grdAfterOperate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsAfterOperate, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.SuspendLayout()
        '
        'tpnlImages
        '
        Me.tpnlImages.ColumnCount = 2
        Me.tpnlImages.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.tpnlImages.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.tpnlImages.Controls.Add(Me.pnlBeforeOperate, 0, 0)
        Me.tpnlImages.Controls.Add(Me.pnlAfterOperate, 1, 0)
        Me.tpnlImages.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tpnlImages.Location = New System.Drawing.Point(0, 28)
        Me.tpnlImages.Name = "tpnlImages"
        Me.tpnlImages.RowCount = 1
        Me.tpnlImages.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tpnlImages.Size = New System.Drawing.Size(903, 280)
        Me.tpnlImages.TabIndex = 2
        '
        'pnlBeforeOperate
        '
        Me.pnlBeforeOperate.AllowDrop = True
        Me.pnlBeforeOperate.Controls.Add(Me.grdBeforeOperate)
        Me.pnlBeforeOperate.Controls.Add(Me.Panel1)
        Me.pnlBeforeOperate.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlBeforeOperate.Location = New System.Drawing.Point(3, 3)
        Me.pnlBeforeOperate.Name = "pnlBeforeOperate"
        Me.pnlBeforeOperate.Size = New System.Drawing.Size(445, 274)
        Me.pnlBeforeOperate.TabIndex = 0
        '
        'grdBeforeOperate
        '
        Me.grdBeforeOperate.CalcManager = Me.UltraCalcManager1
        Me.grdBeforeOperate.DataMember = Nothing
        Me.grdBeforeOperate.DataSource = Me.dsBeforeOperate
        UltraGridColumn1.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn1.Header.VisiblePosition = 5
        UltraGridColumn1.Hidden = True
        UltraGridColumn2.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn2.Header.VisiblePosition = 1
        UltraGridColumn2.Hidden = True
        UltraGridColumn2.Width = 150
        UltraGridColumn3.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn3.Header.VisiblePosition = 2
        UltraGridColumn3.Hidden = True
        UltraGridColumn4.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn4.Header.VisiblePosition = 3
        UltraGridColumn4.Hidden = True
        UltraGridColumn5.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn5.Header.VisiblePosition = 4
        UltraGridColumn5.Hidden = True
        UltraGridColumn6.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn6.Header.Caption = "照片"
        UltraGridColumn6.Header.VisiblePosition = 0
        UltraGridColumn6.Width = 520
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn1, UltraGridColumn2, UltraGridColumn3, UltraGridColumn4, UltraGridColumn5, UltraGridColumn6})
        UltraGridBand1.Override.AllowRowLayoutCellSizing = Infragistics.Win.UltraWinGrid.RowLayoutSizing.Both
        UltraGridBand1.Override.AllowRowLayoutCellSpanSizing = Infragistics.Win.Layout.GridBagLayoutAllowSpanSizing.AllowAll
        UltraGridBand1.Override.AllowRowLayoutColMoving = Infragistics.Win.Layout.GridBagLayoutAllowMoving.AllowAll
        UltraGridBand1.Override.AllowRowLayoutLabelSizing = Infragistics.Win.UltraWinGrid.RowLayoutSizing.Both
        UltraGridBand1.Override.CellMultiLine = Infragistics.Win.DefaultableBoolean.[True]
        UltraGridBand1.Override.DefaultRowHeight = 390
        UltraGridBand1.Override.RowSizing = Infragistics.Win.UltraWinGrid.RowSizing.Free
        Me.grdBeforeOperate.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Me.grdBeforeOperate.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdBeforeOperate.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grdBeforeOperate.Location = New System.Drawing.Point(0, 25)
        Me.grdBeforeOperate.Name = "grdBeforeOperate"
        Me.grdBeforeOperate.Size = New System.Drawing.Size(445, 249)
        Me.grdBeforeOperate.TabIndex = 2
        '
        'UltraCalcManager1
        '
        Me.UltraCalcManager1.ContainingControl = Me
        '
        'dsBeforeOperate
        '
        UltraDataColumn1.DataType = GetType(System.Guid)
        UltraDataColumn6.DataType = GetType(System.Drawing.Bitmap)
        Me.dsBeforeOperate.Band.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3, UltraDataColumn4, UltraDataColumn5, UltraDataColumn6})
        Me.dsBeforeOperate.Band.Key = "cust_images"
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.lblBeforeOperateHeader)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(445, 25)
        Me.Panel1.TabIndex = 3
        '
        'lblBeforeOperateHeader
        '
        Appearance9.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Appearance9.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(153, Byte), Integer))
        Appearance9.TextHAlignAsString = "Center"
        Appearance9.TextVAlignAsString = "Middle"
        Me.lblBeforeOperateHeader.Appearance = Appearance9
        Me.lblBeforeOperateHeader.Dock = System.Windows.Forms.DockStyle.Left
        Me.lblBeforeOperateHeader.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!)
        Me.lblBeforeOperateHeader.Location = New System.Drawing.Point(0, 0)
        Me.lblBeforeOperateHeader.Name = "lblBeforeOperateHeader"
        Me.lblBeforeOperateHeader.Size = New System.Drawing.Size(150, 25)
        Me.lblBeforeOperateHeader.TabIndex = 1
        Me.lblBeforeOperateHeader.Text = "手術前"
        '
        'pnlAfterOperate
        '
        Me.pnlAfterOperate.AllowDrop = True
        Me.pnlAfterOperate.AutoScroll = True
        Me.pnlAfterOperate.Controls.Add(Me.grdAfterOperate)
        Me.pnlAfterOperate.Controls.Add(Me.Panel2)
        Me.pnlAfterOperate.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlAfterOperate.Location = New System.Drawing.Point(454, 3)
        Me.pnlAfterOperate.Name = "pnlAfterOperate"
        Me.pnlAfterOperate.Size = New System.Drawing.Size(446, 274)
        Me.pnlAfterOperate.TabIndex = 0
        '
        'grdAfterOperate
        '
        Me.grdAfterOperate.CalcManager = Me.UltraCalcManager1
        Me.grdAfterOperate.DataMember = Nothing
        Me.grdAfterOperate.DataSource = Me.dsAfterOperate
        UltraGridColumn7.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn7.Header.VisiblePosition = 5
        UltraGridColumn7.Hidden = True
        UltraGridColumn8.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn8.Header.VisiblePosition = 1
        UltraGridColumn8.Hidden = True
        UltraGridColumn9.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn9.Header.VisiblePosition = 2
        UltraGridColumn9.Hidden = True
        UltraGridColumn10.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn10.Header.VisiblePosition = 3
        UltraGridColumn10.Hidden = True
        UltraGridColumn11.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn11.Header.VisiblePosition = 4
        UltraGridColumn11.Hidden = True
        UltraGridColumn12.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn12.Header.Caption = "照片"
        UltraGridColumn12.Header.VisiblePosition = 0
        UltraGridColumn12.Width = 520
        UltraGridBand2.Columns.AddRange(New Object() {UltraGridColumn7, UltraGridColumn8, UltraGridColumn9, UltraGridColumn10, UltraGridColumn11, UltraGridColumn12})
        UltraGridBand2.Override.AllowRowLayoutCellSizing = Infragistics.Win.UltraWinGrid.RowLayoutSizing.Both
        UltraGridBand2.Override.AllowRowLayoutCellSpanSizing = Infragistics.Win.Layout.GridBagLayoutAllowSpanSizing.AllowAll
        UltraGridBand2.Override.AllowRowLayoutColMoving = Infragistics.Win.Layout.GridBagLayoutAllowMoving.AllowAll
        UltraGridBand2.Override.AllowRowLayoutLabelSizing = Infragistics.Win.UltraWinGrid.RowLayoutSizing.Both
        UltraGridBand2.Override.CellMultiLine = Infragistics.Win.DefaultableBoolean.[True]
        UltraGridBand2.Override.DefaultRowHeight = 390
        UltraGridBand2.Override.RowSizing = Infragistics.Win.UltraWinGrid.RowSizing.Free
        Me.grdAfterOperate.DisplayLayout.BandsSerializer.Add(UltraGridBand2)
        Me.grdAfterOperate.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdAfterOperate.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grdAfterOperate.Location = New System.Drawing.Point(0, 25)
        Me.grdAfterOperate.Name = "grdAfterOperate"
        Me.grdAfterOperate.Size = New System.Drawing.Size(446, 249)
        Me.grdAfterOperate.TabIndex = 3
        '
        'dsAfterOperate
        '
        UltraDataColumn7.DataType = GetType(System.Guid)
        UltraDataColumn12.DataType = GetType(System.Drawing.Bitmap)
        Me.dsAfterOperate.Band.Columns.AddRange(New Object() {UltraDataColumn7, UltraDataColumn8, UltraDataColumn9, UltraDataColumn10, UltraDataColumn11, UltraDataColumn12})
        Me.dsAfterOperate.Band.Key = "cust_images"
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.lblAfterOperateHeader)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(446, 25)
        Me.Panel2.TabIndex = 4
        '
        'lblAfterOperateHeader
        '
        Appearance13.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Appearance13.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(153, Byte), Integer))
        Appearance13.TextHAlignAsString = "Center"
        Appearance13.TextVAlignAsString = "Middle"
        Me.lblAfterOperateHeader.Appearance = Appearance13
        Me.lblAfterOperateHeader.Dock = System.Windows.Forms.DockStyle.Left
        Me.lblAfterOperateHeader.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!)
        Me.lblAfterOperateHeader.Location = New System.Drawing.Point(0, 0)
        Me.lblAfterOperateHeader.Name = "lblAfterOperateHeader"
        Me.lblAfterOperateHeader.Size = New System.Drawing.Size(150, 25)
        Me.lblAfterOperateHeader.TabIndex = 2
        Me.lblAfterOperateHeader.Text = "手術後"
        '
        'bwLoadImages
        '
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.lblItemName)
        Me.Panel3.Controls.Add(Me.pb)
        Me.Panel3.Controls.Add(Me.UltraLabel4)
        Me.Panel3.Controls.Add(Me.lblOrderNum)
        Me.Panel3.Controls.Add(Me.UltraLabel3)
        Me.Panel3.Controls.Add(Me.lblCustName)
        Me.Panel3.Controls.Add(Me.UltraLabel1)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel3.Location = New System.Drawing.Point(0, 0)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(903, 28)
        Me.Panel3.TabIndex = 3
        '
        'lblItemName
        '
        Appearance1.BackColor = System.Drawing.Color.White
        Appearance1.ForeColor = System.Drawing.Color.Black
        Appearance1.TextHAlignAsString = "Left"
        Appearance1.TextVAlignAsString = "Middle"
        Me.lblItemName.Appearance = Appearance1
        Me.lblItemName.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblItemName.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Underline)
        Me.lblItemName.Location = New System.Drawing.Point(398, 0)
        Me.lblItemName.Name = "lblItemName"
        Me.lblItemName.Size = New System.Drawing.Size(325, 28)
        Me.lblItemName.TabIndex = 7
        '
        'pb
        '
        Me.pb.Dock = System.Windows.Forms.DockStyle.Right
        Me.pb.Location = New System.Drawing.Point(723, 0)
        Me.pb.Name = "pb"
        Me.pb.Size = New System.Drawing.Size(180, 28)
        Me.pb.Style = Infragistics.Win.UltraWinProgressBar.ProgressBarStyle.Continuous
        Me.pb.TabIndex = 8
        Me.pb.Text = "[Formatted]"
        Me.pb.TextVisible = False
        Me.pb.Value = 100
        '
        'UltraLabel4
        '
        Appearance2.BackColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(159, Byte), Integer), CType(CType(255, Byte), Integer))
        Appearance2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(153, Byte), Integer))
        Appearance2.TextHAlignAsString = "Right"
        Appearance2.TextVAlignAsString = "Middle"
        Me.UltraLabel4.Appearance = Appearance2
        Me.UltraLabel4.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!)
        Me.UltraLabel4.Location = New System.Drawing.Point(321, 0)
        Me.UltraLabel4.Name = "UltraLabel4"
        Me.UltraLabel4.Size = New System.Drawing.Size(77, 28)
        Me.UltraLabel4.TabIndex = 6
        Me.UltraLabel4.Text = "療程項目"
        '
        'lblOrderNum
        '
        Appearance3.BackColor = System.Drawing.Color.White
        Appearance3.ForeColor = System.Drawing.Color.Black
        Appearance3.TextHAlignAsString = "Center"
        Appearance3.TextVAlignAsString = "Middle"
        Me.lblOrderNum.Appearance = Appearance3
        Me.lblOrderNum.Dock = System.Windows.Forms.DockStyle.Left
        Me.lblOrderNum.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Underline)
        Me.lblOrderNum.Location = New System.Drawing.Point(231, 0)
        Me.lblOrderNum.Name = "lblOrderNum"
        Me.lblOrderNum.Size = New System.Drawing.Size(90, 28)
        Me.lblOrderNum.TabIndex = 5
        '
        'UltraLabel3
        '
        Appearance4.BackColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(159, Byte), Integer), CType(CType(255, Byte), Integer))
        Appearance4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(153, Byte), Integer))
        Appearance4.TextHAlignAsString = "Right"
        Appearance4.TextVAlignAsString = "Middle"
        Me.UltraLabel3.Appearance = Appearance4
        Me.UltraLabel3.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!)
        Me.UltraLabel3.Location = New System.Drawing.Point(154, 0)
        Me.UltraLabel3.Name = "UltraLabel3"
        Me.UltraLabel3.Size = New System.Drawing.Size(77, 28)
        Me.UltraLabel3.TabIndex = 4
        Me.UltraLabel3.Text = "訂單編號:"
        '
        'lblCustName
        '
        Appearance5.BackColor = System.Drawing.Color.White
        Appearance5.ForeColor = System.Drawing.Color.Black
        Appearance5.TextHAlignAsString = "Center"
        Appearance5.TextVAlignAsString = "Middle"
        Me.lblCustName.Appearance = Appearance5
        Me.lblCustName.Dock = System.Windows.Forms.DockStyle.Left
        Me.lblCustName.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Underline)
        Me.lblCustName.Location = New System.Drawing.Point(77, 0)
        Me.lblCustName.Name = "lblCustName"
        Me.lblCustName.Size = New System.Drawing.Size(77, 28)
        Me.lblCustName.TabIndex = 3
        '
        'UltraLabel1
        '
        Appearance6.BackColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(159, Byte), Integer), CType(CType(255, Byte), Integer))
        Appearance6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(153, Byte), Integer))
        Appearance6.TextHAlignAsString = "Right"
        Appearance6.TextVAlignAsString = "Middle"
        Me.UltraLabel1.Appearance = Appearance6
        Me.UltraLabel1.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!)
        Me.UltraLabel1.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel1.Name = "UltraLabel1"
        Me.UltraLabel1.Size = New System.Drawing.Size(77, 28)
        Me.UltraLabel1.TabIndex = 2
        Me.UltraLabel1.Text = "客戶姓名:"
        '
        'Timer1
        '
        Me.Timer1.Interval = 20
        '
        'ucDemoOnlyPhotoViewer
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.tpnlImages)
        Me.Controls.Add(Me.Panel3)
        Me.Name = "ucDemoOnlyPhotoViewer"
        Me.Size = New System.Drawing.Size(903, 308)
        Me.tpnlImages.ResumeLayout(False)
        Me.pnlBeforeOperate.ResumeLayout(False)
        CType(Me.grdBeforeOperate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraCalcManager1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsBeforeOperate, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.pnlAfterOperate.ResumeLayout(False)
        CType(Me.grdAfterOperate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsAfterOperate, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        Me.Panel3.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents tpnlImages As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents pnlBeforeOperate As System.Windows.Forms.Panel
    Friend WithEvents grdBeforeOperate As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents pnlAfterOperate As System.Windows.Forms.Panel
    Friend WithEvents grdAfterOperate As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents lblAfterOperateHeader As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraCalcManager1 As Infragistics.Win.UltraWinCalcManager.UltraCalcManager
    Friend WithEvents dsBeforeOperate As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents dsAfterOperate As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents bwLoadImages As System.ComponentModel.BackgroundWorker
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents lblCustName As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents lblOrderNum As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel3 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents lblItemName As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel4 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents pb As Infragistics.Win.UltraWinProgressBar.UltraProgressBar
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents lblBeforeOperateHeader As Infragistics.Win.Misc.UltraLabel

End Class
