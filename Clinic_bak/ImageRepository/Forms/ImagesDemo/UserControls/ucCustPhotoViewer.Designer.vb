<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ucCustPhotoViewer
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
        Dim UltraGridColumn7 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("remarks")
        Dim UltraGridColumn8 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_model")
        Dim UltraGridColumn9 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("btnModel", 0)
        Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim UltraDataColumn73 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn74 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("img_id")
        Dim UltraDataColumn75 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_id")
        Dim UltraDataColumn76 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn77 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("time_stamp")
        Dim UltraDataColumn78 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("img")
        Dim UltraDataColumn79 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("remarks")
        Dim UltraDataColumn80 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_model")
        Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim UltraGridBand2 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("cust_images", -1)
        Dim UltraGridColumn10 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pkey")
        Dim UltraGridColumn11 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("img_id")
        Dim UltraGridColumn12 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_id")
        Dim UltraGridColumn13 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
        Dim UltraGridColumn14 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("time_stamp")
        Dim UltraGridColumn15 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("img")
        Dim UltraGridColumn16 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("remarks")
        Dim UltraGridColumn17 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_model")
        Dim UltraGridColumn18 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("btnModel", 0)
        Dim Appearance10 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim UltraDataColumn65 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn66 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("img_id")
        Dim UltraDataColumn67 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_id")
        Dim UltraDataColumn68 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn69 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("time_stamp")
        Dim UltraDataColumn70 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("img")
        Dim UltraDataColumn71 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("remarks")
        Dim UltraDataColumn72 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_model")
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
        Me.btnBeforeOperateCAM = New System.Windows.Forms.Button
        Me.btnBeforeOperateBrowse = New System.Windows.Forms.Button
        Me.lblBeforeOperateHeader = New Infragistics.Win.Misc.UltraLabel
        Me.pnlAfterOperate = New System.Windows.Forms.Panel
        Me.grdAfterOperate = New Infragistics.Win.UltraWinGrid.UltraGrid
        Me.dsAfterOperate = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.Panel2 = New System.Windows.Forms.Panel
        Me.btnAfterOperateCAM = New System.Windows.Forms.Button
        Me.btnAfterOperateFile = New System.Windows.Forms.Button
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
        UltraGridColumn1.Header.VisiblePosition = 7
        UltraGridColumn1.Hidden = True
        UltraGridColumn2.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn2.Header.VisiblePosition = 3
        UltraGridColumn2.Hidden = True
        UltraGridColumn3.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn3.Header.VisiblePosition = 4
        UltraGridColumn3.Hidden = True
        UltraGridColumn4.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn4.Header.VisiblePosition = 5
        UltraGridColumn4.Hidden = True
        UltraGridColumn5.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn5.Header.VisiblePosition = 6
        UltraGridColumn5.Hidden = True
        UltraGridColumn6.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn6.Header.Caption = "照片"
        UltraGridColumn6.Header.VisiblePosition = 1
        UltraGridColumn6.Width = 240
        UltraGridColumn7.Header.Caption = "說明"
        UltraGridColumn7.Header.VisiblePosition = 2
        UltraGridColumn7.Width = 350
        UltraGridColumn8.Header.VisiblePosition = 8
        UltraGridColumn8.Hidden = True
        UltraGridColumn9.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        UltraGridColumn9.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance7.TextHAlignAsString = "Center"
        Appearance7.TextVAlignAsString = "Middle"
        UltraGridColumn9.CellButtonAppearance = Appearance7
        UltraGridColumn9.Formula = "if([is_model],""X"","""")"
        Appearance8.TextHAlignAsString = "Right"
        UltraGridColumn9.Header.Appearance = Appearance8
        UltraGridColumn9.Header.Caption = "範本"
        UltraGridColumn9.Header.VisiblePosition = 0
        UltraGridColumn9.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.Button
        UltraGridColumn9.Width = 32
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn1, UltraGridColumn2, UltraGridColumn3, UltraGridColumn4, UltraGridColumn5, UltraGridColumn6, UltraGridColumn7, UltraGridColumn8, UltraGridColumn9})
        UltraGridBand1.Override.AllowRowLayoutCellSizing = Infragistics.Win.UltraWinGrid.RowLayoutSizing.Both
        UltraGridBand1.Override.AllowRowLayoutCellSpanSizing = Infragistics.Win.Layout.GridBagLayoutAllowSpanSizing.AllowAll
        UltraGridBand1.Override.AllowRowLayoutColMoving = Infragistics.Win.Layout.GridBagLayoutAllowMoving.AllowAll
        UltraGridBand1.Override.AllowRowLayoutLabelSizing = Infragistics.Win.UltraWinGrid.RowLayoutSizing.Both
        UltraGridBand1.Override.CellMultiLine = Infragistics.Win.DefaultableBoolean.[True]
        UltraGridBand1.Override.DefaultRowHeight = 180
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
        UltraDataColumn73.DataType = GetType(System.Guid)
        UltraDataColumn78.DataType = GetType(System.Drawing.Bitmap)
        UltraDataColumn80.DataType = GetType(Boolean)
        Me.dsBeforeOperate.Band.Columns.AddRange(New Object() {UltraDataColumn73, UltraDataColumn74, UltraDataColumn75, UltraDataColumn76, UltraDataColumn77, UltraDataColumn78, UltraDataColumn79, UltraDataColumn80})
        Me.dsBeforeOperate.Band.Key = "cust_images"
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.btnBeforeOperateCAM)
        Me.Panel1.Controls.Add(Me.btnBeforeOperateBrowse)
        Me.Panel1.Controls.Add(Me.lblBeforeOperateHeader)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(445, 25)
        Me.Panel1.TabIndex = 3
        '
        'btnBeforeOperateCAM
        '
        Me.btnBeforeOperateCAM.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnBeforeOperateCAM.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBeforeOperateCAM.Image = Global.Clinic13.My.Resources.Resources.camera3
        Me.btnBeforeOperateCAM.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnBeforeOperateCAM.Location = New System.Drawing.Point(255, 0)
        Me.btnBeforeOperateCAM.Name = "btnBeforeOperateCAM"
        Me.btnBeforeOperateCAM.Size = New System.Drawing.Size(115, 25)
        Me.btnBeforeOperateCAM.TabIndex = 3
        Me.btnBeforeOperateCAM.Text = "新增 (從CAM)"
        Me.btnBeforeOperateCAM.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnBeforeOperateCAM.UseVisualStyleBackColor = True
        '
        'btnBeforeOperateBrowse
        '
        Me.btnBeforeOperateBrowse.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnBeforeOperateBrowse.Image = Global.Clinic13.My.Resources.Resources.folder
        Me.btnBeforeOperateBrowse.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnBeforeOperateBrowse.Location = New System.Drawing.Point(150, 0)
        Me.btnBeforeOperateBrowse.Name = "btnBeforeOperateBrowse"
        Me.btnBeforeOperateBrowse.Size = New System.Drawing.Size(105, 25)
        Me.btnBeforeOperateBrowse.TabIndex = 2
        Me.btnBeforeOperateBrowse.Text = "新增 (從檔案)"
        Me.btnBeforeOperateBrowse.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnBeforeOperateBrowse.UseVisualStyleBackColor = True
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
        UltraGridColumn10.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn10.Header.VisiblePosition = 7
        UltraGridColumn10.Hidden = True
        UltraGridColumn11.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn11.Header.VisiblePosition = 3
        UltraGridColumn11.Hidden = True
        UltraGridColumn12.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn12.Header.VisiblePosition = 4
        UltraGridColumn12.Hidden = True
        UltraGridColumn13.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn13.Header.VisiblePosition = 5
        UltraGridColumn13.Hidden = True
        UltraGridColumn14.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn14.Header.VisiblePosition = 6
        UltraGridColumn14.Hidden = True
        UltraGridColumn15.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn15.Header.Caption = "照片"
        UltraGridColumn15.Header.VisiblePosition = 1
        UltraGridColumn15.Width = 240
        UltraGridColumn16.Header.Caption = "說明"
        UltraGridColumn16.Header.VisiblePosition = 2
        UltraGridColumn16.Width = 350
        UltraGridColumn17.Header.VisiblePosition = 8
        UltraGridColumn17.Hidden = True
        UltraGridColumn18.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        UltraGridColumn18.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance10.TextHAlignAsString = "Center"
        UltraGridColumn18.CellAppearance = Appearance10
        Appearance11.TextHAlignAsString = "Center"
        Appearance11.TextVAlignAsString = "Middle"
        UltraGridColumn18.CellButtonAppearance = Appearance11
        UltraGridColumn18.Formula = "if([is_model],""X"","""")"
        Appearance12.TextHAlignAsString = "Right"
        UltraGridColumn18.Header.Appearance = Appearance12
        UltraGridColumn18.Header.Caption = "範本"
        UltraGridColumn18.Header.VisiblePosition = 0
        UltraGridColumn18.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.Button
        UltraGridColumn18.Width = 32
        UltraGridBand2.Columns.AddRange(New Object() {UltraGridColumn10, UltraGridColumn11, UltraGridColumn12, UltraGridColumn13, UltraGridColumn14, UltraGridColumn15, UltraGridColumn16, UltraGridColumn17, UltraGridColumn18})
        UltraGridBand2.Override.AllowRowLayoutCellSizing = Infragistics.Win.UltraWinGrid.RowLayoutSizing.Both
        UltraGridBand2.Override.AllowRowLayoutCellSpanSizing = Infragistics.Win.Layout.GridBagLayoutAllowSpanSizing.AllowAll
        UltraGridBand2.Override.AllowRowLayoutColMoving = Infragistics.Win.Layout.GridBagLayoutAllowMoving.AllowAll
        UltraGridBand2.Override.AllowRowLayoutLabelSizing = Infragistics.Win.UltraWinGrid.RowLayoutSizing.Both
        UltraGridBand2.Override.CellMultiLine = Infragistics.Win.DefaultableBoolean.[True]
        UltraGridBand2.Override.DefaultRowHeight = 180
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
        UltraDataColumn65.DataType = GetType(System.Guid)
        UltraDataColumn70.DataType = GetType(System.Drawing.Bitmap)
        UltraDataColumn72.DataType = GetType(Boolean)
        Me.dsAfterOperate.Band.Columns.AddRange(New Object() {UltraDataColumn65, UltraDataColumn66, UltraDataColumn67, UltraDataColumn68, UltraDataColumn69, UltraDataColumn70, UltraDataColumn71, UltraDataColumn72})
        Me.dsAfterOperate.Band.Key = "cust_images"
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.btnAfterOperateCAM)
        Me.Panel2.Controls.Add(Me.btnAfterOperateFile)
        Me.Panel2.Controls.Add(Me.lblAfterOperateHeader)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(446, 25)
        Me.Panel2.TabIndex = 4
        '
        'btnAfterOperateCAM
        '
        Me.btnAfterOperateCAM.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnAfterOperateCAM.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAfterOperateCAM.Image = Global.Clinic13.My.Resources.Resources.camera3
        Me.btnAfterOperateCAM.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnAfterOperateCAM.Location = New System.Drawing.Point(255, 0)
        Me.btnAfterOperateCAM.Name = "btnAfterOperateCAM"
        Me.btnAfterOperateCAM.Size = New System.Drawing.Size(115, 25)
        Me.btnAfterOperateCAM.TabIndex = 5
        Me.btnAfterOperateCAM.Text = "新增 (從CAM)"
        Me.btnAfterOperateCAM.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnAfterOperateCAM.UseVisualStyleBackColor = True
        '
        'btnAfterOperateFile
        '
        Me.btnAfterOperateFile.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnAfterOperateFile.Image = Global.Clinic13.My.Resources.Resources.folder
        Me.btnAfterOperateFile.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnAfterOperateFile.Location = New System.Drawing.Point(150, 0)
        Me.btnAfterOperateFile.Name = "btnAfterOperateFile"
        Me.btnAfterOperateFile.Size = New System.Drawing.Size(105, 25)
        Me.btnAfterOperateFile.TabIndex = 4
        Me.btnAfterOperateFile.Text = "新增 (從檔案)"
        Me.btnAfterOperateFile.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnAfterOperateFile.UseVisualStyleBackColor = True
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
        'ucCustPhotoViewer
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.tpnlImages)
        Me.Controls.Add(Me.Panel3)
        Me.Name = "ucCustPhotoViewer"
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
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents btnBeforeOperateCAM As System.Windows.Forms.Button
    Friend WithEvents btnBeforeOperateBrowse As System.Windows.Forms.Button
    Friend WithEvents lblBeforeOperateHeader As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents pnlAfterOperate As System.Windows.Forms.Panel
    Friend WithEvents grdAfterOperate As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents btnAfterOperateCAM As System.Windows.Forms.Button
    Friend WithEvents btnAfterOperateFile As System.Windows.Forms.Button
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

End Class
