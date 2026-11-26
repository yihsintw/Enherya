<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmSingleOrderReceipts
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
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("UltraToolbar1")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuClose")
        Dim ButtonTool3 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuClose")
        Dim Appearance38 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool4 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuSave")
        Dim Appearance39 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSingleOrderReceipts))
        Dim ButtonTool6 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuAdd")
        Dim Appearance40 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool8 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuDelete")
        Dim Appearance41 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance42 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool10 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("編號最佳化")
        Dim ButtonTool9 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("Select")
        Dim Appearance43 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
        Dim UltraGridColumn1 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payment_type")
        Dim UltraGridColumn2 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("amount")
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn3 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payment_date")
        Dim UltraGridColumn4 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_user")
        Dim UltraGridColumn5 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_receipt")
        Dim UltraGridColumn6 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("receipt_number")
        Dim UltraGridColumn7 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("btnCreateReceipt", 0)
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payment_type")
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("amount")
        Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payment_date")
        Dim UltraDataColumn4 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_user")
        Dim UltraDataColumn5 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_receipt")
        Dim UltraDataColumn6 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("receipt_number")
        Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance23 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance18 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance19 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance20 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance21 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance26 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance27 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance37 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me._frmProdCategory_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me._frmProdCategory_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmProdCategory_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmProdCategory_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.frmSingleOrderReceipts_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        Me.pnlReport = New System.Windows.Forms.Panel()
        Me.UltraSplitter1 = New Infragistics.Win.Misc.UltraSplitter()
        Me.grdPayment = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsPayment = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.chkInvPrint = New Infragistics.Win.UltraWinEditors.UltraCheckEditor()
        Me.UltraLabel8 = New Infragistics.Win.Misc.UltraLabel()
        Me.btnCreateReceipt = New Infragistics.Win.Misc.UltraButton()
        Me.lblPaymentCount = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel7 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtOrderPayment = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel4 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.txtOrderSalePrice = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel5 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtCustName = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtOrderNumber = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.dteOrderDate = New Infragistics.Win.UltraWinEditors.UltraDateTimeEditor()
        Me.UltraLabel6 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnFind = New Infragistics.Win.Misc.UltraButton()
        Me.txtOrderNumFind = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.bwFind = New System.ComponentModel.BackgroundWorker()
        Me.bwLoadPayments = New System.ComponentModel.BackgroundWorker()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.frmSingleOrderReceipts_Fill_Panel.ClientArea.SuspendLayout()
        Me.frmSingleOrderReceipts_Fill_Panel.SuspendLayout()
        CType(Me.grdPayment, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsPayment, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel3.SuspendLayout()
        CType(Me.chkInvPrint, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtOrderPayment, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        CType(Me.txtOrderSalePrice, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCustName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtOrderNumber, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dteOrderDate, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.txtOrderNumFind, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        '_frmProdCategory_Toolbars_Dock_Area_Top
        '
        Me._frmProdCategory_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmProdCategory_Toolbars_Dock_Area_Top.BackColor = System.Drawing.SystemColors.Control
        Me._frmProdCategory_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._frmProdCategory_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmProdCategory_Toolbars_Dock_Area_Top.Location = New System.Drawing.Point(0, 0)
        Me._frmProdCategory_Toolbars_Dock_Area_Top.Name = "_frmProdCategory_Toolbars_Dock_Area_Top"
        Me._frmProdCategory_Toolbars_Dock_Area_Top.Size = New System.Drawing.Size(1045, 29)
        Me._frmProdCategory_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'UltraToolbarsManager1
        '
        Appearance15.FontData.SizeInPoints = 11.0!
        Me.UltraToolbarsManager1.Appearance = Appearance15
        Me.UltraToolbarsManager1.DesignerFlags = 1
        Me.UltraToolbarsManager1.DockWithinContainer = Me
        Me.UltraToolbarsManager1.DockWithinContainerBaseType = GetType(System.Windows.Forms.Form)
        Me.UltraToolbarsManager1.ShowFullMenusDelay = 500
        UltraToolbar1.DockedColumn = 0
        UltraToolbar1.DockedRow = 0
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1})
        UltraToolbar1.Text = "UltraToolbar1"
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
        Appearance38.Image = Global.Clinic13.My.Resources.Resources.ExitForm
        ButtonTool3.SharedPropsInternal.AppearancesSmall.Appearance = Appearance38
        ButtonTool3.SharedPropsInternal.Caption = "關閉"
        ButtonTool3.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool3.SharedPropsInternal.ToolTipText = "關閉"
        Appearance39.Image = CType(resources.GetObject("Appearance39.Image"), Object)
        ButtonTool4.SharedPropsInternal.AppearancesSmall.Appearance = Appearance39
        ButtonTool4.SharedPropsInternal.Caption = "儲存及關閉"
        ButtonTool4.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.DefaultForToolType
        ButtonTool4.SharedPropsInternal.ToolTipText = "儲存及關閉"
        Appearance40.Image = CType(resources.GetObject("Appearance40.Image"), Object)
        ButtonTool6.SharedPropsInternal.AppearancesSmall.Appearance = Appearance40
        ButtonTool6.SharedPropsInternal.Caption = "新增"
        ButtonTool6.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool6.SharedPropsInternal.ToolTipText = "新增分類"
        Appearance41.Image = CType(resources.GetObject("Appearance41.Image"), Object)
        ButtonTool8.SharedPropsInternal.AppearancesLarge.Appearance = Appearance41
        Appearance42.Image = CType(resources.GetObject("Appearance42.Image"), Object)
        ButtonTool8.SharedPropsInternal.AppearancesSmall.Appearance = Appearance42
        ButtonTool8.SharedPropsInternal.Caption = "刪除"
        ButtonTool8.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.DefaultForToolType
        ButtonTool8.SharedPropsInternal.Enabled = False
        ButtonTool8.SharedPropsInternal.ToolTipText = "刪除分類"
        ButtonTool10.SharedPropsInternal.Caption = "編號最佳化"
        ButtonTool10.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.TextOnlyAlways
        Appearance43.Image = Global.Clinic13.My.Resources.Resources.handpoint
        ButtonTool9.SharedPropsInternal.AppearancesSmall.Appearance = Appearance43
        ButtonTool9.SharedPropsInternal.Caption = "選取"
        ButtonTool9.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool3, ButtonTool4, ButtonTool6, ButtonTool8, ButtonTool10, ButtonTool9})
        '
        '_frmProdCategory_Toolbars_Dock_Area_Bottom
        '
        Me._frmProdCategory_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmProdCategory_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.SystemColors.Control
        Me._frmProdCategory_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._frmProdCategory_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmProdCategory_Toolbars_Dock_Area_Bottom.Location = New System.Drawing.Point(0, 483)
        Me._frmProdCategory_Toolbars_Dock_Area_Bottom.Name = "_frmProdCategory_Toolbars_Dock_Area_Bottom"
        Me._frmProdCategory_Toolbars_Dock_Area_Bottom.Size = New System.Drawing.Size(1045, 0)
        Me._frmProdCategory_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmProdCategory_Toolbars_Dock_Area_Left
        '
        Me._frmProdCategory_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmProdCategory_Toolbars_Dock_Area_Left.BackColor = System.Drawing.SystemColors.Control
        Me._frmProdCategory_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._frmProdCategory_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmProdCategory_Toolbars_Dock_Area_Left.Location = New System.Drawing.Point(0, 29)
        Me._frmProdCategory_Toolbars_Dock_Area_Left.Name = "_frmProdCategory_Toolbars_Dock_Area_Left"
        Me._frmProdCategory_Toolbars_Dock_Area_Left.Size = New System.Drawing.Size(0, 454)
        Me._frmProdCategory_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmProdCategory_Toolbars_Dock_Area_Right
        '
        Me._frmProdCategory_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmProdCategory_Toolbars_Dock_Area_Right.BackColor = System.Drawing.SystemColors.Control
        Me._frmProdCategory_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._frmProdCategory_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmProdCategory_Toolbars_Dock_Area_Right.Location = New System.Drawing.Point(1045, 29)
        Me._frmProdCategory_Toolbars_Dock_Area_Right.Name = "_frmProdCategory_Toolbars_Dock_Area_Right"
        Me._frmProdCategory_Toolbars_Dock_Area_Right.Size = New System.Drawing.Size(0, 454)
        Me._frmProdCategory_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'frmSingleOrderReceipts_Fill_Panel
        '
        '
        'frmSingleOrderReceipts_Fill_Panel.ClientArea
        '
        Me.frmSingleOrderReceipts_Fill_Panel.ClientArea.Controls.Add(Me.pnlReport)
        Me.frmSingleOrderReceipts_Fill_Panel.ClientArea.Controls.Add(Me.UltraSplitter1)
        Me.frmSingleOrderReceipts_Fill_Panel.ClientArea.Controls.Add(Me.grdPayment)
        Me.frmSingleOrderReceipts_Fill_Panel.ClientArea.Controls.Add(Me.Panel3)
        Me.frmSingleOrderReceipts_Fill_Panel.ClientArea.Controls.Add(Me.Panel2)
        Me.frmSingleOrderReceipts_Fill_Panel.ClientArea.Controls.Add(Me.Panel1)
        Me.frmSingleOrderReceipts_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        Me.frmSingleOrderReceipts_Fill_Panel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.frmSingleOrderReceipts_Fill_Panel.Location = New System.Drawing.Point(0, 29)
        Me.frmSingleOrderReceipts_Fill_Panel.Name = "frmSingleOrderReceipts_Fill_Panel"
        Me.frmSingleOrderReceipts_Fill_Panel.Size = New System.Drawing.Size(1045, 454)
        Me.frmSingleOrderReceipts_Fill_Panel.TabIndex = 8
        '
        'pnlReport
        '
        Me.pnlReport.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlReport.Location = New System.Drawing.Point(0, 296)
        Me.pnlReport.Name = "pnlReport"
        Me.pnlReport.Size = New System.Drawing.Size(1045, 158)
        Me.pnlReport.TabIndex = 4
        '
        'UltraSplitter1
        '
        Me.UltraSplitter1.BackColor = System.Drawing.SystemColors.Control
        Me.UltraSplitter1.Dock = System.Windows.Forms.DockStyle.Top
        Me.UltraSplitter1.Location = New System.Drawing.Point(0, 286)
        Me.UltraSplitter1.Name = "UltraSplitter1"
        Me.UltraSplitter1.RestoreExtent = 200
        Me.UltraSplitter1.Size = New System.Drawing.Size(1045, 10)
        Me.UltraSplitter1.TabIndex = 3
        '
        'grdPayment
        '
        Me.grdPayment.DataSource = Me.dsPayment
        Appearance1.BackColor = System.Drawing.Color.White
        Me.grdPayment.DisplayLayout.Appearance = Appearance1
        UltraGridColumn1.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn1.Header.Caption = "收款類型"
        UltraGridColumn1.Header.VisiblePosition = 0
        UltraGridColumn2.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance2.TextHAlignAsString = "Right"
        UltraGridColumn2.CellAppearance = Appearance2
        UltraGridColumn2.Format = "#,##0"
        Appearance3.TextHAlignAsString = "Right"
        UltraGridColumn2.Header.Appearance = Appearance3
        UltraGridColumn2.Header.Caption = "實收金額"
        UltraGridColumn2.Header.VisiblePosition = 1
        UltraGridColumn2.Width = 92
        UltraGridColumn3.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn3.Header.Caption = "實收日期"
        UltraGridColumn3.Header.VisiblePosition = 3
        UltraGridColumn3.Width = 149
        UltraGridColumn4.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn4.Header.Caption = "處理人員"
        UltraGridColumn4.Header.VisiblePosition = 2
        UltraGridColumn5.Header.Caption = "產生收據"
        UltraGridColumn5.Header.VisiblePosition = 4
        UltraGridColumn5.Width = 85
        UltraGridColumn6.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn6.Header.Caption = "收據編號"
        UltraGridColumn6.Header.VisiblePosition = 5
        UltraGridColumn7.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        Appearance4.TextHAlignAsString = "Center"
        UltraGridColumn7.CellButtonAppearance = Appearance4
        UltraGridColumn7.Header.Caption = ""
        UltraGridColumn7.Header.VisiblePosition = 6
        UltraGridColumn7.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.Button
        UltraGridColumn7.Width = 116
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn1, UltraGridColumn2, UltraGridColumn3, UltraGridColumn4, UltraGridColumn5, UltraGridColumn6, UltraGridColumn7})
        Appearance5.FontData.SizeInPoints = 11.0!
        UltraGridBand1.Override.CellAppearance = Appearance5
        Me.grdPayment.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Me.grdPayment.DisplayLayout.Override.BorderStyleCell = Infragistics.Win.UIElementBorderStyle.None
        Appearance6.BackColor = System.Drawing.Color.Transparent
        Me.grdPayment.DisplayLayout.Override.CardAreaAppearance = Appearance6
        Me.grdPayment.DisplayLayout.Override.CellPadding = 3
        Appearance8.TextHAlignAsString = "Left"
        Me.grdPayment.DisplayLayout.Override.HeaderAppearance = Appearance8
        Appearance13.BorderColor = System.Drawing.Color.LightGray
        Appearance13.TextVAlignAsString = "Middle"
        Me.grdPayment.DisplayLayout.Override.RowAppearance = Appearance13
        Me.grdPayment.DisplayLayout.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[False]
        Appearance14.BackColor = System.Drawing.Color.LightSteelBlue
        Appearance14.BorderColor = System.Drawing.Color.Black
        Appearance14.ForeColor = System.Drawing.Color.Black
        Me.grdPayment.DisplayLayout.Override.SelectedRowAppearance = Appearance14
        Me.grdPayment.DisplayLayout.RowConnectorStyle = Infragistics.Win.UltraWinGrid.RowConnectorStyle.None
        Me.grdPayment.Dock = System.Windows.Forms.DockStyle.Top
        Me.grdPayment.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.grdPayment.Location = New System.Drawing.Point(0, 86)
        Me.grdPayment.Name = "grdPayment"
        Me.grdPayment.Size = New System.Drawing.Size(1045, 200)
        Me.grdPayment.TabIndex = 0
        '
        'dsPayment
        '
        UltraDataColumn2.DataType = GetType(Integer)
        UltraDataColumn3.DataType = GetType(Date)
        UltraDataColumn5.DataType = GetType(Boolean)
        Me.dsPayment.Band.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3, UltraDataColumn4, UltraDataColumn5, UltraDataColumn6})
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.chkInvPrint)
        Me.Panel3.Controls.Add(Me.UltraLabel8)
        Me.Panel3.Controls.Add(Me.btnCreateReceipt)
        Me.Panel3.Controls.Add(Me.lblPaymentCount)
        Me.Panel3.Controls.Add(Me.UltraLabel7)
        Me.Panel3.Controls.Add(Me.txtOrderPayment)
        Me.Panel3.Controls.Add(Me.UltraLabel4)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel3.Location = New System.Drawing.Point(0, 56)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(1045, 30)
        Me.Panel3.TabIndex = 2
        '
        'chkInvPrint
        '
        Appearance7.FontData.SizeInPoints = 11.0!
        Me.chkInvPrint.Appearance = Appearance7
        Me.chkInvPrint.Dock = System.Windows.Forms.DockStyle.Left
        Me.chkInvPrint.Location = New System.Drawing.Point(468, 0)
        Me.chkInvPrint.Name = "chkInvPrint"
        Me.chkInvPrint.Size = New System.Drawing.Size(141, 30)
        Me.chkInvPrint.TabIndex = 19
        Me.chkInvPrint.Text = "個別收款列印"
        '
        'UltraLabel8
        '
        Appearance23.TextHAlignAsString = "Right"
        Appearance23.TextVAlignAsString = "Middle"
        Me.UltraLabel8.Appearance = Appearance23
        Me.UltraLabel8.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel8.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel8.Location = New System.Drawing.Point(439, 0)
        Me.UltraLabel8.Name = "UltraLabel8"
        Me.UltraLabel8.Size = New System.Drawing.Size(29, 30)
        Me.UltraLabel8.TabIndex = 20
        '
        'btnCreateReceipt
        '
        Me.btnCreateReceipt.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnCreateReceipt.Enabled = False
        Me.btnCreateReceipt.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.btnCreateReceipt.Location = New System.Drawing.Point(305, 0)
        Me.btnCreateReceipt.Name = "btnCreateReceipt"
        Me.btnCreateReceipt.Size = New System.Drawing.Size(134, 30)
        Me.btnCreateReceipt.TabIndex = 18
        Me.btnCreateReceipt.Text = "開立收據"
        '
        'lblPaymentCount
        '
        Appearance16.TextHAlignAsString = "Center"
        Appearance16.TextVAlignAsString = "Middle"
        Me.lblPaymentCount.Appearance = Appearance16
        Me.lblPaymentCount.Dock = System.Windows.Forms.DockStyle.Left
        Me.lblPaymentCount.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lblPaymentCount.Location = New System.Drawing.Point(263, 0)
        Me.lblPaymentCount.Name = "lblPaymentCount"
        Me.lblPaymentCount.Size = New System.Drawing.Size(42, 30)
        Me.lblPaymentCount.TabIndex = 17
        Me.lblPaymentCount.Text = "0"
        '
        'UltraLabel7
        '
        Appearance17.TextHAlignAsString = "Right"
        Appearance17.TextVAlignAsString = "Middle"
        Me.UltraLabel7.Appearance = Appearance17
        Me.UltraLabel7.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel7.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel7.Location = New System.Drawing.Point(185, 0)
        Me.UltraLabel7.Name = "UltraLabel7"
        Me.UltraLabel7.Size = New System.Drawing.Size(78, 30)
        Me.UltraLabel7.TabIndex = 16
        Me.UltraLabel7.Text = "收款筆數:"
        '
        'txtOrderPayment
        '
        Appearance18.TextHAlignAsString = "Right"
        Me.txtOrderPayment.Appearance = Appearance18
        Me.txtOrderPayment.Dock = System.Windows.Forms.DockStyle.Left
        Me.txtOrderPayment.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.txtOrderPayment.Location = New System.Drawing.Point(78, 0)
        Me.txtOrderPayment.Name = "txtOrderPayment"
        Me.txtOrderPayment.ReadOnly = True
        Me.txtOrderPayment.Size = New System.Drawing.Size(107, 26)
        Me.txtOrderPayment.TabIndex = 15
        '
        'UltraLabel4
        '
        Appearance19.TextHAlignAsString = "Right"
        Appearance19.TextVAlignAsString = "Middle"
        Me.UltraLabel4.Appearance = Appearance19
        Me.UltraLabel4.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel4.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel4.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel4.Name = "UltraLabel4"
        Me.UltraLabel4.Size = New System.Drawing.Size(78, 30)
        Me.UltraLabel4.TabIndex = 14
        Me.UltraLabel4.Text = "實收金額"
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.txtOrderSalePrice)
        Me.Panel2.Controls.Add(Me.UltraLabel5)
        Me.Panel2.Controls.Add(Me.txtCustName)
        Me.Panel2.Controls.Add(Me.UltraLabel3)
        Me.Panel2.Controls.Add(Me.txtOrderNumber)
        Me.Panel2.Controls.Add(Me.UltraLabel2)
        Me.Panel2.Controls.Add(Me.dteOrderDate)
        Me.Panel2.Controls.Add(Me.UltraLabel6)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel2.Location = New System.Drawing.Point(0, 28)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(1045, 28)
        Me.Panel2.TabIndex = 1
        '
        'txtOrderSalePrice
        '
        Appearance20.TextHAlignAsString = "Right"
        Me.txtOrderSalePrice.Appearance = Appearance20
        Me.txtOrderSalePrice.Dock = System.Windows.Forms.DockStyle.Left
        Me.txtOrderSalePrice.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.txtOrderSalePrice.Location = New System.Drawing.Point(675, 0)
        Me.txtOrderSalePrice.Name = "txtOrderSalePrice"
        Me.txtOrderSalePrice.ReadOnly = True
        Me.txtOrderSalePrice.Size = New System.Drawing.Size(107, 26)
        Me.txtOrderSalePrice.TabIndex = 11
        '
        'UltraLabel5
        '
        Appearance21.TextHAlignAsString = "Right"
        Appearance21.TextVAlignAsString = "Middle"
        Me.UltraLabel5.Appearance = Appearance21
        Me.UltraLabel5.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel5.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel5.Location = New System.Drawing.Point(597, 0)
        Me.UltraLabel5.Name = "UltraLabel5"
        Me.UltraLabel5.Size = New System.Drawing.Size(78, 28)
        Me.UltraLabel5.TabIndex = 10
        Me.UltraLabel5.Text = "訂單金額"
        '
        'txtCustName
        '
        Me.txtCustName.Dock = System.Windows.Forms.DockStyle.Left
        Me.txtCustName.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.txtCustName.Location = New System.Drawing.Point(490, 0)
        Me.txtCustName.Name = "txtCustName"
        Me.txtCustName.ReadOnly = True
        Me.txtCustName.Size = New System.Drawing.Size(107, 26)
        Me.txtCustName.TabIndex = 3
        '
        'UltraLabel3
        '
        Appearance9.TextHAlignAsString = "Right"
        Appearance9.TextVAlignAsString = "Middle"
        Me.UltraLabel3.Appearance = Appearance9
        Me.UltraLabel3.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel3.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel3.Location = New System.Drawing.Point(412, 0)
        Me.UltraLabel3.Name = "UltraLabel3"
        Me.UltraLabel3.Size = New System.Drawing.Size(78, 28)
        Me.UltraLabel3.TabIndex = 2
        Me.UltraLabel3.Text = "病患姓名"
        '
        'txtOrderNumber
        '
        Me.txtOrderNumber.Dock = System.Windows.Forms.DockStyle.Left
        Me.txtOrderNumber.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.txtOrderNumber.Location = New System.Drawing.Point(305, 0)
        Me.txtOrderNumber.Name = "txtOrderNumber"
        Me.txtOrderNumber.ReadOnly = True
        Me.txtOrderNumber.Size = New System.Drawing.Size(107, 26)
        Me.txtOrderNumber.TabIndex = 1
        '
        'UltraLabel2
        '
        Appearance26.TextHAlignAsString = "Right"
        Appearance26.TextVAlignAsString = "Middle"
        Me.UltraLabel2.Appearance = Appearance26
        Me.UltraLabel2.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel2.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel2.Location = New System.Drawing.Point(227, 0)
        Me.UltraLabel2.Name = "UltraLabel2"
        Me.UltraLabel2.Size = New System.Drawing.Size(78, 28)
        Me.UltraLabel2.TabIndex = 0
        Me.UltraLabel2.Text = "訂單編號"
        '
        'dteOrderDate
        '
        Me.dteOrderDate.DateTime = New Date(2016, 2, 15, 0, 0, 0, 0)
        Me.dteOrderDate.Dock = System.Windows.Forms.DockStyle.Left
        Me.dteOrderDate.Enabled = False
        Me.dteOrderDate.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.dteOrderDate.FormatProvider = New System.Globalization.CultureInfo("zh-TW")
        Me.dteOrderDate.Location = New System.Drawing.Point(78, 0)
        Me.dteOrderDate.Name = "dteOrderDate"
        Me.dteOrderDate.Size = New System.Drawing.Size(149, 26)
        Me.dteOrderDate.TabIndex = 9
        Me.dteOrderDate.Value = New Date(2016, 2, 15, 0, 0, 0, 0)
        '
        'UltraLabel6
        '
        Appearance27.TextHAlignAsString = "Right"
        Appearance27.TextVAlignAsString = "Middle"
        Me.UltraLabel6.Appearance = Appearance27
        Me.UltraLabel6.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel6.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel6.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel6.Name = "UltraLabel6"
        Me.UltraLabel6.Size = New System.Drawing.Size(78, 28)
        Me.UltraLabel6.TabIndex = 8
        Me.UltraLabel6.Text = "訂單日期"
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.btnFind)
        Me.Panel1.Controls.Add(Me.txtOrderNumFind)
        Me.Panel1.Controls.Add(Me.UltraLabel1)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1045, 28)
        Me.Panel1.TabIndex = 0
        '
        'btnFind
        '
        Me.btnFind.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnFind.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.btnFind.Location = New System.Drawing.Point(220, 0)
        Me.btnFind.Name = "btnFind"
        Me.btnFind.Size = New System.Drawing.Size(70, 28)
        Me.btnFind.TabIndex = 2
        Me.btnFind.Text = "查詢"
        '
        'txtOrderNumFind
        '
        Me.txtOrderNumFind.Dock = System.Windows.Forms.DockStyle.Left
        Me.txtOrderNumFind.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.txtOrderNumFind.Location = New System.Drawing.Point(113, 0)
        Me.txtOrderNumFind.Name = "txtOrderNumFind"
        Me.txtOrderNumFind.Size = New System.Drawing.Size(107, 26)
        Me.txtOrderNumFind.TabIndex = 1
        '
        'UltraLabel1
        '
        Appearance37.TextVAlignAsString = "Middle"
        Me.UltraLabel1.Appearance = Appearance37
        Me.UltraLabel1.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel1.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel1.Name = "UltraLabel1"
        Me.UltraLabel1.Size = New System.Drawing.Size(113, 28)
        Me.UltraLabel1.TabIndex = 0
        Me.UltraLabel1.Text = "輸入訂單編號"
        '
        'bwFind
        '
        '
        'bwLoadPayments
        '
        '
        'frmSingleOrderReceipts
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1045, 483)
        Me.Controls.Add(Me.frmSingleOrderReceipts_Fill_Panel)
        Me.Controls.Add(Me._frmProdCategory_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._frmProdCategory_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._frmProdCategory_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me._frmProdCategory_Toolbars_Dock_Area_Top)
        Me.KeyPreview = True
        Me.Name = "frmSingleOrderReceipts"
        Me.Text = "開立收據(單一訂單)"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.frmSingleOrderReceipts_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.frmSingleOrderReceipts_Fill_Panel.ResumeLayout(False)
        CType(Me.grdPayment, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsPayment, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        CType(Me.chkInvPrint, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtOrderPayment, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        CType(Me.txtOrderSalePrice, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCustName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtOrderNumber, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dteOrderDate, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.txtOrderNumFind, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents frmSingleOrderReceipts_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents _frmProdCategory_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmProdCategory_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmProdCategory_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmProdCategory_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents btnFind As Infragistics.Win.Misc.UltraButton
    Friend WithEvents txtOrderNumFind As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents bwFind As System.ComponentModel.BackgroundWorker
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents txtOrderNumber As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtCustName As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel3 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents txtOrderSalePrice As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel5 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents dteOrderDate As Infragistics.Win.UltraWinEditors.UltraDateTimeEditor
    Friend WithEvents UltraLabel6 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents grdPayment As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents lblPaymentCount As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel7 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtOrderPayment As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel4 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents btnCreateReceipt As Infragistics.Win.Misc.UltraButton
    Friend WithEvents UltraSplitter1 As Infragistics.Win.Misc.UltraSplitter
    Friend WithEvents dsPayment As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents bwLoadPayments As System.ComponentModel.BackgroundWorker
    Friend WithEvents pnlReport As System.Windows.Forms.Panel
    Friend WithEvents chkInvPrint As Infragistics.Win.UltraWinEditors.UltraCheckEditor
    Friend WithEvents UltraLabel8 As Infragistics.Win.Misc.UltraLabel
End Class
