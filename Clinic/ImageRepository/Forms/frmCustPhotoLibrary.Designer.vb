<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCustPhotoLibrary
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
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("img_id")
        Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_id")
        Dim UltraDataColumn4 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn5 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("time_stamp")
        Dim UltraDataColumn6 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("img")
        Dim UltraDataColumn7 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("remarks")
        Dim UltraDataColumn8 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_model")
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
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
        Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim UltraDataColumn9 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn10 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("img_id")
        Dim UltraDataColumn11 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_id")
        Dim UltraDataColumn12 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn13 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("time_stamp")
        Dim UltraDataColumn14 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("img")
        Dim UltraDataColumn15 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("remarks")
        Dim UltraDataColumn16 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_model")
        Dim Appearance10 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim ValueListItem1 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem
        Dim ValueListItem2 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem
        Dim ValueListItem3 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("UltraToolbar1")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuClose")
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuClose")
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim ButtonTool5 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuAdd")
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmCustPhotoLibrary))
        Dim ButtonTool6 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuRemove")
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Me.frmOperateLibrary_Fill_Panel = New Infragistics.Win.Misc.UltraPanel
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
        Me.UltraSplitter1 = New Infragistics.Win.Misc.UltraSplitter
        Me.pnlHeader = New System.Windows.Forms.Panel
        Me.pb = New Infragistics.Win.UltraWinProgressBar.UltraProgressBar
        Me.cboViewType = New Infragistics.Win.UltraWinEditors.UltraComboEditor
        Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel
        Me.pnlOrderHeader = New System.Windows.Forms.Panel
        Me.cboDetailName = New Infragistics.Win.UltraWinEditors.UltraComboEditor
        Me.UltraLabel5 = New Infragistics.Win.Misc.UltraLabel
        Me.txtOrderNum = New Infragistics.Win.UltraWinEditors.UltraTextEditor
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel
        Me.lblCustName = New Infragistics.Win.Misc.UltraLabel
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel
        Me._frmOperateLibrary_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me._frmOperateLibrary_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
        Me._frmOperateLibrary_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
        Me._frmOperateLibrary_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
        Me.UltraFlowLayoutManager1 = New Infragistics.Win.Misc.UltraFlowLayoutManager(Me.components)
        Me.bwLoadImages = New System.ComponentModel.BackgroundWorker
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.frmOperateLibrary_Fill_Panel.ClientArea.SuspendLayout()
        Me.frmOperateLibrary_Fill_Panel.SuspendLayout()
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
        Me.pnlHeader.SuspendLayout()
        CType(Me.cboViewType, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlOrderHeader.SuspendLayout()
        CType(Me.cboDetailName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtOrderNum, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraFlowLayoutManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'frmOperateLibrary_Fill_Panel
        '
        '
        'frmOperateLibrary_Fill_Panel.ClientArea
        '
        Me.frmOperateLibrary_Fill_Panel.ClientArea.Controls.Add(Me.tpnlImages)
        Me.frmOperateLibrary_Fill_Panel.ClientArea.Controls.Add(Me.UltraSplitter1)
        Me.frmOperateLibrary_Fill_Panel.ClientArea.Controls.Add(Me.pnlHeader)
        Me.frmOperateLibrary_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        Me.frmOperateLibrary_Fill_Panel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.frmOperateLibrary_Fill_Panel.Location = New System.Drawing.Point(0, 25)
        Me.frmOperateLibrary_Fill_Panel.Name = "frmOperateLibrary_Fill_Panel"
        Me.frmOperateLibrary_Fill_Panel.Size = New System.Drawing.Size(1276, 407)
        Me.frmOperateLibrary_Fill_Panel.TabIndex = 0
        '
        'tpnlImages
        '
        Me.tpnlImages.ColumnCount = 2
        Me.tpnlImages.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.tpnlImages.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.tpnlImages.Controls.Add(Me.pnlBeforeOperate, 0, 0)
        Me.tpnlImages.Controls.Add(Me.pnlAfterOperate, 1, 0)
        Me.tpnlImages.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tpnlImages.Location = New System.Drawing.Point(0, 35)
        Me.tpnlImages.Name = "tpnlImages"
        Me.tpnlImages.RowCount = 1
        Me.tpnlImages.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tpnlImages.Size = New System.Drawing.Size(1276, 372)
        Me.tpnlImages.TabIndex = 1
        '
        'pnlBeforeOperate
        '
        Me.pnlBeforeOperate.AllowDrop = True
        Me.pnlBeforeOperate.Controls.Add(Me.grdBeforeOperate)
        Me.pnlBeforeOperate.Controls.Add(Me.Panel1)
        Me.pnlBeforeOperate.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlBeforeOperate.Location = New System.Drawing.Point(3, 3)
        Me.pnlBeforeOperate.Name = "pnlBeforeOperate"
        Me.pnlBeforeOperate.Size = New System.Drawing.Size(632, 366)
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
        Appearance4.TextHAlignAsString = "Center"
        Appearance4.TextVAlignAsString = "Middle"
        UltraGridColumn9.CellButtonAppearance = Appearance4
        UltraGridColumn9.Formula = "if([is_model],""X"","""")"
        Appearance5.TextHAlignAsString = "Right"
        UltraGridColumn9.Header.Appearance = Appearance5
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
        Me.grdBeforeOperate.Size = New System.Drawing.Size(632, 341)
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
        UltraDataColumn8.DataType = GetType(Boolean)
        Me.dsBeforeOperate.Band.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3, UltraDataColumn4, UltraDataColumn5, UltraDataColumn6, UltraDataColumn7, UltraDataColumn8})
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
        Me.Panel1.Size = New System.Drawing.Size(632, 25)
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
        Appearance6.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Appearance6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(153, Byte), Integer))
        Appearance6.TextHAlignAsString = "Center"
        Appearance6.TextVAlignAsString = "Middle"
        Me.lblBeforeOperateHeader.Appearance = Appearance6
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
        Me.pnlAfterOperate.Location = New System.Drawing.Point(641, 3)
        Me.pnlAfterOperate.Name = "pnlAfterOperate"
        Me.pnlAfterOperate.Size = New System.Drawing.Size(632, 366)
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
        Appearance7.TextHAlignAsString = "Center"
        UltraGridColumn18.CellAppearance = Appearance7
        Appearance8.TextHAlignAsString = "Center"
        Appearance8.TextVAlignAsString = "Middle"
        UltraGridColumn18.CellButtonAppearance = Appearance8
        UltraGridColumn18.Formula = "if([is_model],""X"","""")"
        Appearance9.TextHAlignAsString = "Right"
        UltraGridColumn18.Header.Appearance = Appearance9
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
        Me.grdAfterOperate.Size = New System.Drawing.Size(632, 341)
        Me.grdAfterOperate.TabIndex = 3
        '
        'dsAfterOperate
        '
        UltraDataColumn9.DataType = GetType(System.Guid)
        UltraDataColumn14.DataType = GetType(System.Drawing.Bitmap)
        UltraDataColumn16.DataType = GetType(Boolean)
        Me.dsAfterOperate.Band.Columns.AddRange(New Object() {UltraDataColumn9, UltraDataColumn10, UltraDataColumn11, UltraDataColumn12, UltraDataColumn13, UltraDataColumn14, UltraDataColumn15, UltraDataColumn16})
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
        Me.Panel2.Size = New System.Drawing.Size(632, 25)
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
        Appearance10.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Appearance10.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(153, Byte), Integer))
        Appearance10.TextHAlignAsString = "Center"
        Appearance10.TextVAlignAsString = "Middle"
        Me.lblAfterOperateHeader.Appearance = Appearance10
        Me.lblAfterOperateHeader.Dock = System.Windows.Forms.DockStyle.Left
        Me.lblAfterOperateHeader.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!)
        Me.lblAfterOperateHeader.Location = New System.Drawing.Point(0, 0)
        Me.lblAfterOperateHeader.Name = "lblAfterOperateHeader"
        Me.lblAfterOperateHeader.Size = New System.Drawing.Size(150, 25)
        Me.lblAfterOperateHeader.TabIndex = 2
        Me.lblAfterOperateHeader.Text = "手術後"
        '
        'UltraSplitter1
        '
        Me.UltraSplitter1.BackColor = System.Drawing.SystemColors.Control
        Me.UltraSplitter1.Dock = System.Windows.Forms.DockStyle.Top
        Me.UltraSplitter1.Location = New System.Drawing.Point(0, 29)
        Me.UltraSplitter1.Name = "UltraSplitter1"
        Me.UltraSplitter1.RestoreExtent = 29
        Me.UltraSplitter1.Size = New System.Drawing.Size(1276, 6)
        Me.UltraSplitter1.TabIndex = 2
        '
        'pnlHeader
        '
        Me.pnlHeader.Controls.Add(Me.pb)
        Me.pnlHeader.Controls.Add(Me.cboViewType)
        Me.pnlHeader.Controls.Add(Me.UltraLabel3)
        Me.pnlHeader.Controls.Add(Me.pnlOrderHeader)
        Me.pnlHeader.Controls.Add(Me.lblCustName)
        Me.pnlHeader.Controls.Add(Me.UltraLabel1)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(1276, 29)
        Me.pnlHeader.TabIndex = 0
        '
        'pb
        '
        Me.pb.Dock = System.Windows.Forms.DockStyle.Left
        Me.pb.Location = New System.Drawing.Point(935, 0)
        Me.pb.Name = "pb"
        Me.pb.Size = New System.Drawing.Size(180, 29)
        Me.pb.Style = Infragistics.Win.UltraWinProgressBar.ProgressBarStyle.Continuous
        Me.pb.TabIndex = 5
        Me.pb.Text = "[Formatted]"
        Me.pb.TextVisible = False
        Me.pb.Value = 100
        '
        'cboViewType
        '
        Me.cboViewType.AutoSize = False
        Me.cboViewType.Dock = System.Windows.Forms.DockStyle.Left
        Me.cboViewType.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        ValueListItem1.DataValue = "ALL"
        ValueListItem1.DisplayText = "手術前/後"
        ValueListItem2.DataValue = "BEFORE"
        ValueListItem2.DisplayText = "手術前"
        ValueListItem3.DataValue = "AFTER"
        ValueListItem3.DisplayText = "手術後"
        Me.cboViewType.Items.AddRange(New Infragistics.Win.ValueListItem() {ValueListItem1, ValueListItem2, ValueListItem3})
        Me.cboViewType.Location = New System.Drawing.Point(836, 0)
        Me.cboViewType.Name = "cboViewType"
        Me.cboViewType.Size = New System.Drawing.Size(99, 29)
        Me.cboViewType.TabIndex = 4
        '
        'UltraLabel3
        '
        Appearance11.TextHAlignAsString = "Center"
        Appearance11.TextVAlignAsString = "Middle"
        Me.UltraLabel3.Appearance = Appearance11
        Me.UltraLabel3.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UltraLabel3.Location = New System.Drawing.Point(762, 0)
        Me.UltraLabel3.Name = "UltraLabel3"
        Me.UltraLabel3.Size = New System.Drawing.Size(74, 29)
        Me.UltraLabel3.TabIndex = 3
        Me.UltraLabel3.Text = "檢視方式:"
        '
        'pnlOrderHeader
        '
        Me.pnlOrderHeader.Controls.Add(Me.cboDetailName)
        Me.pnlOrderHeader.Controls.Add(Me.UltraLabel5)
        Me.pnlOrderHeader.Controls.Add(Me.txtOrderNum)
        Me.pnlOrderHeader.Controls.Add(Me.UltraLabel2)
        Me.pnlOrderHeader.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlOrderHeader.Location = New System.Drawing.Point(127, 0)
        Me.pnlOrderHeader.Name = "pnlOrderHeader"
        Me.pnlOrderHeader.Size = New System.Drawing.Size(635, 29)
        Me.pnlOrderHeader.TabIndex = 2
        '
        'cboDetailName
        '
        Me.cboDetailName.AutoSize = False
        Me.cboDetailName.Dock = System.Windows.Forms.DockStyle.Fill
        Me.cboDetailName.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cboDetailName.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboDetailName.Location = New System.Drawing.Point(256, 0)
        Me.cboDetailName.Name = "cboDetailName"
        Me.cboDetailName.Size = New System.Drawing.Size(379, 29)
        Me.cboDetailName.TabIndex = 7
        '
        'UltraLabel5
        '
        Appearance12.TextHAlignAsString = "Center"
        Appearance12.TextVAlignAsString = "Middle"
        Me.UltraLabel5.Appearance = Appearance12
        Me.UltraLabel5.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel5.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UltraLabel5.Location = New System.Drawing.Point(182, 0)
        Me.UltraLabel5.Name = "UltraLabel5"
        Me.UltraLabel5.Size = New System.Drawing.Size(74, 29)
        Me.UltraLabel5.TabIndex = 6
        Me.UltraLabel5.Text = "療程名稱:"
        '
        'txtOrderNum
        '
        Me.txtOrderNum.AutoSize = False
        Me.txtOrderNum.Dock = System.Windows.Forms.DockStyle.Left
        Me.txtOrderNum.Enabled = False
        Me.txtOrderNum.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.txtOrderNum.Location = New System.Drawing.Point(74, 0)
        Me.txtOrderNum.Name = "txtOrderNum"
        Me.txtOrderNum.Size = New System.Drawing.Size(108, 29)
        Me.txtOrderNum.TabIndex = 2
        '
        'UltraLabel2
        '
        Appearance13.TextHAlignAsString = "Center"
        Appearance13.TextVAlignAsString = "Middle"
        Me.UltraLabel2.Appearance = Appearance13
        Me.UltraLabel2.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UltraLabel2.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel2.Name = "UltraLabel2"
        Me.UltraLabel2.Size = New System.Drawing.Size(74, 29)
        Me.UltraLabel2.TabIndex = 1
        Me.UltraLabel2.Text = "訂單編號:"
        '
        'lblCustName
        '
        Appearance14.TextHAlignAsString = "Left"
        Appearance14.TextVAlignAsString = "Middle"
        Me.lblCustName.Appearance = Appearance14
        Me.lblCustName.Dock = System.Windows.Forms.DockStyle.Left
        Me.lblCustName.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCustName.Location = New System.Drawing.Point(59, 0)
        Me.lblCustName.Name = "lblCustName"
        Me.lblCustName.Size = New System.Drawing.Size(68, 29)
        Me.lblCustName.TabIndex = 1
        '
        'UltraLabel1
        '
        Appearance15.TextHAlignAsString = "Center"
        Appearance15.TextVAlignAsString = "Middle"
        Me.UltraLabel1.Appearance = Appearance15
        Me.UltraLabel1.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UltraLabel1.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel1.Name = "UltraLabel1"
        Me.UltraLabel1.Size = New System.Drawing.Size(59, 29)
        Me.UltraLabel1.TabIndex = 0
        Me.UltraLabel1.Text = "客戶:"
        '
        '_frmOperateLibrary_Toolbars_Dock_Area_Left
        '
        Me._frmOperateLibrary_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmOperateLibrary_Toolbars_Dock_Area_Left.BackColor = System.Drawing.SystemColors.Control
        Me._frmOperateLibrary_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._frmOperateLibrary_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmOperateLibrary_Toolbars_Dock_Area_Left.Location = New System.Drawing.Point(0, 25)
        Me._frmOperateLibrary_Toolbars_Dock_Area_Left.Name = "_frmOperateLibrary_Toolbars_Dock_Area_Left"
        Me._frmOperateLibrary_Toolbars_Dock_Area_Left.Size = New System.Drawing.Size(0, 407)
        Me._frmOperateLibrary_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'UltraToolbarsManager1
        '
        Me.UltraToolbarsManager1.DesignerFlags = 1
        Me.UltraToolbarsManager1.DockWithinContainer = Me
        Me.UltraToolbarsManager1.DockWithinContainerBaseType = GetType(System.Windows.Forms.Form)
        Me.UltraToolbarsManager1.ShowFullMenusDelay = 500
        UltraToolbar1.DockedColumn = 0
        UltraToolbar1.DockedRow = 0
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1})
        UltraToolbar1.Text = "UltraToolbar1"
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
        Appearance1.Image = Global.Clinic13.My.Resources.Resources.PurpleSquare
        ButtonTool2.SharedPropsInternal.AppearancesSmall.Appearance = Appearance1
        ButtonTool2.SharedPropsInternal.Caption = "關閉"
        ButtonTool2.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        Appearance2.Image = CType(resources.GetObject("Appearance2.Image"), Object)
        ButtonTool5.SharedPropsInternal.AppearancesSmall.Appearance = Appearance2
        ButtonTool5.SharedPropsInternal.Caption = "新增照片"
        ButtonTool5.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        Appearance3.Image = CType(resources.GetObject("Appearance3.Image"), Object)
        ButtonTool6.SharedPropsInternal.AppearancesSmall.Appearance = Appearance3
        ButtonTool6.SharedPropsInternal.Caption = "刪除照片"
        ButtonTool6.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool2, ButtonTool5, ButtonTool6})
        '
        '_frmOperateLibrary_Toolbars_Dock_Area_Right
        '
        Me._frmOperateLibrary_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmOperateLibrary_Toolbars_Dock_Area_Right.BackColor = System.Drawing.SystemColors.Control
        Me._frmOperateLibrary_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._frmOperateLibrary_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmOperateLibrary_Toolbars_Dock_Area_Right.Location = New System.Drawing.Point(1276, 25)
        Me._frmOperateLibrary_Toolbars_Dock_Area_Right.Name = "_frmOperateLibrary_Toolbars_Dock_Area_Right"
        Me._frmOperateLibrary_Toolbars_Dock_Area_Right.Size = New System.Drawing.Size(0, 407)
        Me._frmOperateLibrary_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmOperateLibrary_Toolbars_Dock_Area_Top
        '
        Me._frmOperateLibrary_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmOperateLibrary_Toolbars_Dock_Area_Top.BackColor = System.Drawing.SystemColors.Control
        Me._frmOperateLibrary_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._frmOperateLibrary_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmOperateLibrary_Toolbars_Dock_Area_Top.Location = New System.Drawing.Point(0, 0)
        Me._frmOperateLibrary_Toolbars_Dock_Area_Top.Name = "_frmOperateLibrary_Toolbars_Dock_Area_Top"
        Me._frmOperateLibrary_Toolbars_Dock_Area_Top.Size = New System.Drawing.Size(1276, 25)
        Me._frmOperateLibrary_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmOperateLibrary_Toolbars_Dock_Area_Bottom
        '
        Me._frmOperateLibrary_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmOperateLibrary_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.SystemColors.Control
        Me._frmOperateLibrary_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._frmOperateLibrary_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmOperateLibrary_Toolbars_Dock_Area_Bottom.Location = New System.Drawing.Point(0, 432)
        Me._frmOperateLibrary_Toolbars_Dock_Area_Bottom.Name = "_frmOperateLibrary_Toolbars_Dock_Area_Bottom"
        Me._frmOperateLibrary_Toolbars_Dock_Area_Bottom.Size = New System.Drawing.Size(1276, 0)
        Me._frmOperateLibrary_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'UltraFlowLayoutManager1
        '
        Me.UltraFlowLayoutManager1.ContainerControl = Me
        '
        'bwLoadImages
        '
        '
        'Timer1
        '
        Me.Timer1.Interval = 20
        '
        'frmCustPhotoLibrary
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1276, 432)
        Me.Controls.Add(Me.frmOperateLibrary_Fill_Panel)
        Me.Controls.Add(Me._frmOperateLibrary_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._frmOperateLibrary_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._frmOperateLibrary_Toolbars_Dock_Area_Top)
        Me.Controls.Add(Me._frmOperateLibrary_Toolbars_Dock_Area_Bottom)
        Me.Name = "frmCustPhotoLibrary"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "照片圖庫"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.frmOperateLibrary_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.frmOperateLibrary_Fill_Panel.ResumeLayout(False)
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
        Me.pnlHeader.ResumeLayout(False)
        CType(Me.cboViewType, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlOrderHeader.ResumeLayout(False)
        CType(Me.cboDetailName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtOrderNum, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraFlowLayoutManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents frmOperateLibrary_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents _frmOperateLibrary_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmOperateLibrary_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmOperateLibrary_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmOperateLibrary_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents pnlHeader As System.Windows.Forms.Panel
    Friend WithEvents tpnlImages As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents UltraSplitter1 As Infragistics.Win.Misc.UltraSplitter
    Friend WithEvents pnlBeforeOperate As System.Windows.Forms.Panel
    Friend WithEvents pnlAfterOperate As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents lblCustName As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents pnlOrderHeader As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtOrderNum As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel3 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents cboViewType As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents grdBeforeOperate As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents dsBeforeOperate As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents UltraFlowLayoutManager1 As Infragistics.Win.Misc.UltraFlowLayoutManager
    Friend WithEvents grdAfterOperate As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents dsAfterOperate As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents lblBeforeOperateHeader As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents lblAfterOperateHeader As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents btnBeforeOperateBrowse As System.Windows.Forms.Button
    Friend WithEvents btnBeforeOperateCAM As System.Windows.Forms.Button
    Friend WithEvents btnAfterOperateCAM As System.Windows.Forms.Button
    Friend WithEvents btnAfterOperateFile As System.Windows.Forms.Button
    Friend WithEvents UltraLabel5 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents cboDetailName As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraCalcManager1 As Infragistics.Win.UltraWinCalcManager.UltraCalcManager
    Friend WithEvents bwLoadImages As System.ComponentModel.BackgroundWorker
    Friend WithEvents pb As Infragistics.Win.UltraWinProgressBar.UltraProgressBar
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
End Class
