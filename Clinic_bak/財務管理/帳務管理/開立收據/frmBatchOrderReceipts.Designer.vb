<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmBatchOrderReceipts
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmBatchOrderReceipts))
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
        Dim UltraGridColumn1 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
        Dim UltraGridColumn2 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("rpt_year")
        Dim UltraGridColumn3 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("rpt_month")
        Dim UltraGridColumn4 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name")
        Dim UltraGridColumn5 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payment_type")
        Dim UltraGridColumn6 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("amount")
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn7 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payment_date")
        Dim UltraGridColumn8 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_user")
        Dim UltraGridColumn9 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("receipt_number")
        Dim UltraGridColumn10 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("item_count")
        Dim UltraGridColumn11 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ex_cash")
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn12 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("btnCreateReceipt", 0)
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("rpt_year")
        Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("rpt_month")
        Dim UltraDataColumn4 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn5 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payment_type")
        Dim UltraDataColumn6 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("amount")
        Dim UltraDataColumn7 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payment_date")
        Dim UltraDataColumn8 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_user")
        Dim UltraDataColumn9 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("receipt_number")
        Dim UltraDataColumn10 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("item_count")
        Dim UltraDataColumn11 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ex_cash")
        Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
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
        Me.btnCreateReceipt = New Infragistics.Win.Misc.UltraButton()
        Me.lblPaymentCount = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel7 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.lblOrderCount = New Infragistics.Win.Misc.UltraLabel()
        Me.btnImportExCash = New Infragistics.Win.Misc.UltraButton()
        Me.btnFind = New Infragistics.Win.Misc.UltraButton()
        Me.bwFind = New System.ComponentModel.BackgroundWorker()
        Me.bwLoadPayments = New System.ComponentModel.BackgroundWorker()
        Me.bwLoadPaymentsExCash = New System.ComponentModel.BackgroundWorker()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.frmSingleOrderReceipts_Fill_Panel.ClientArea.SuspendLayout()
        Me.frmSingleOrderReceipts_Fill_Panel.SuspendLayout()
        CType(Me.grdPayment, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsPayment, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel3.SuspendLayout()
        Me.Panel1.SuspendLayout()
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
        Me.pnlReport.Location = New System.Drawing.Point(0, 268)
        Me.pnlReport.Name = "pnlReport"
        Me.pnlReport.Size = New System.Drawing.Size(1045, 186)
        Me.pnlReport.TabIndex = 4
        '
        'UltraSplitter1
        '
        Me.UltraSplitter1.BackColor = System.Drawing.SystemColors.Control
        Me.UltraSplitter1.Dock = System.Windows.Forms.DockStyle.Top
        Me.UltraSplitter1.Location = New System.Drawing.Point(0, 258)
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
        UltraGridColumn1.Header.Caption = "訂單編號"
        UltraGridColumn1.Header.VisiblePosition = 0
        UltraGridColumn1.Width = 106
        UltraGridColumn2.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn2.Header.Caption = "年份"
        UltraGridColumn2.Header.VisiblePosition = 1
        UltraGridColumn2.Width = 68
        UltraGridColumn3.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn3.Header.Caption = "月份"
        UltraGridColumn3.Header.VisiblePosition = 2
        UltraGridColumn3.Width = 45
        UltraGridColumn4.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn4.Header.Caption = "病患姓名"
        UltraGridColumn4.Header.VisiblePosition = 4
        UltraGridColumn4.Width = 100
        UltraGridColumn5.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn5.Header.Caption = "收款類型"
        UltraGridColumn5.Header.VisiblePosition = 5
        UltraGridColumn5.Hidden = True
        UltraGridColumn5.Width = 97
        UltraGridColumn6.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance2.TextHAlignAsString = "Right"
        UltraGridColumn6.CellAppearance = Appearance2
        UltraGridColumn6.Format = "#,##0"
        Appearance3.TextHAlignAsString = "Right"
        UltraGridColumn6.Header.Appearance = Appearance3
        UltraGridColumn6.Header.Caption = "實收金額"
        UltraGridColumn6.Header.VisiblePosition = 6
        UltraGridColumn6.Width = 92
        UltraGridColumn7.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn7.Header.Caption = "實收日期"
        UltraGridColumn7.Header.VisiblePosition = 9
        UltraGridColumn7.Width = 149
        UltraGridColumn8.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn8.Header.Caption = "處理人員"
        UltraGridColumn8.Header.VisiblePosition = 7
        UltraGridColumn9.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn9.Header.Caption = "收據編號"
        UltraGridColumn9.Header.VisiblePosition = 10
        UltraGridColumn9.Width = 117
        UltraGridColumn10.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn10.Header.Caption = "筆數"
        UltraGridColumn10.Header.VisiblePosition = 8
        UltraGridColumn10.Width = 55
        UltraGridColumn11.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance4.TextHAlignAsString = "Center"
        UltraGridColumn11.Header.Appearance = Appearance4
        UltraGridColumn11.Header.Caption = "剔除現金"
        UltraGridColumn11.Header.VisiblePosition = 3
        UltraGridColumn12.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        UltraGridColumn12.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance5.TextHAlignAsString = "Center"
        UltraGridColumn12.CellButtonAppearance = Appearance5
        UltraGridColumn12.Header.Caption = ""
        UltraGridColumn12.Header.VisiblePosition = 11
        UltraGridColumn12.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.Button
        UltraGridColumn12.Width = 124
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn1, UltraGridColumn2, UltraGridColumn3, UltraGridColumn4, UltraGridColumn5, UltraGridColumn6, UltraGridColumn7, UltraGridColumn8, UltraGridColumn9, UltraGridColumn10, UltraGridColumn11, UltraGridColumn12})
        Appearance7.FontData.SizeInPoints = 11.0!
        UltraGridBand1.Override.CellAppearance = Appearance7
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
        Me.grdPayment.Location = New System.Drawing.Point(0, 58)
        Me.grdPayment.Name = "grdPayment"
        Me.grdPayment.Size = New System.Drawing.Size(1045, 200)
        Me.grdPayment.TabIndex = 0
        '
        'dsPayment
        '
        UltraDataColumn6.DataType = GetType(Integer)
        UltraDataColumn7.DataType = GetType(Date)
        UltraDataColumn10.DataType = GetType(Integer)
        UltraDataColumn11.DataType = GetType(Boolean)
        Me.dsPayment.Band.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3, UltraDataColumn4, UltraDataColumn5, UltraDataColumn6, UltraDataColumn7, UltraDataColumn8, UltraDataColumn9, UltraDataColumn10, UltraDataColumn11})
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.btnCreateReceipt)
        Me.Panel3.Controls.Add(Me.lblPaymentCount)
        Me.Panel3.Controls.Add(Me.UltraLabel7)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel3.Location = New System.Drawing.Point(0, 28)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(1045, 30)
        Me.Panel3.TabIndex = 2
        '
        'btnCreateReceipt
        '
        Me.btnCreateReceipt.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnCreateReceipt.Enabled = False
        Me.btnCreateReceipt.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.btnCreateReceipt.Location = New System.Drawing.Point(120, 0)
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
        Me.lblPaymentCount.Location = New System.Drawing.Point(78, 0)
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
        Me.UltraLabel7.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel7.Name = "UltraLabel7"
        Me.UltraLabel7.Size = New System.Drawing.Size(78, 30)
        Me.UltraLabel7.TabIndex = 16
        Me.UltraLabel7.Text = "收款筆數:"
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.lblOrderCount)
        Me.Panel1.Controls.Add(Me.btnImportExCash)
        Me.Panel1.Controls.Add(Me.btnFind)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1045, 28)
        Me.Panel1.TabIndex = 0
        '
        'lblOrderCount
        '
        Appearance37.TextVAlignAsString = "Middle"
        Me.lblOrderCount.Appearance = Appearance37
        Me.lblOrderCount.Dock = System.Windows.Forms.DockStyle.Left
        Me.lblOrderCount.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lblOrderCount.Location = New System.Drawing.Point(347, 0)
        Me.lblOrderCount.Name = "lblOrderCount"
        Me.lblOrderCount.Size = New System.Drawing.Size(325, 28)
        Me.lblOrderCount.TabIndex = 0
        Me.lblOrderCount.Text = "載入訂單筆數"
        '
        'btnImportExCash
        '
        Me.btnImportExCash.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnImportExCash.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.btnImportExCash.Location = New System.Drawing.Point(175, 0)
        Me.btnImportExCash.Name = "btnImportExCash"
        Me.btnImportExCash.Size = New System.Drawing.Size(172, 28)
        Me.btnImportExCash.TabIndex = 3
        Me.btnImportExCash.Text = "載入[剔除現金]工作表"
        '
        'btnFind
        '
        Me.btnFind.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnFind.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.btnFind.Location = New System.Drawing.Point(0, 0)
        Me.btnFind.Name = "btnFind"
        Me.btnFind.Size = New System.Drawing.Size(175, 28)
        Me.btnFind.TabIndex = 2
        Me.btnFind.Text = "載入[訂單(收據)]工作表"
        '
        'bwFind
        '
        '
        'bwLoadPayments
        '
        '
        'bwLoadPaymentsExCash
        '
        '
        'frmBatchOrderReceipts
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
        Me.Name = "frmBatchOrderReceipts"
        Me.Text = "開立收據(整批訂單)"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.frmSingleOrderReceipts_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.frmSingleOrderReceipts_Fill_Panel.ResumeLayout(False)
        CType(Me.grdPayment, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsPayment, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel3.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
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
    Friend WithEvents lblOrderCount As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents bwFind As System.ComponentModel.BackgroundWorker
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents grdPayment As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents lblPaymentCount As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel7 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents btnCreateReceipt As Infragistics.Win.Misc.UltraButton
    Friend WithEvents UltraSplitter1 As Infragistics.Win.Misc.UltraSplitter
    Friend WithEvents dsPayment As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents bwLoadPayments As System.ComponentModel.BackgroundWorker
    Friend WithEvents pnlReport As System.Windows.Forms.Panel
    Friend WithEvents btnImportExCash As Infragistics.Win.Misc.UltraButton
    Friend WithEvents bwLoadPaymentsExCash As System.ComponentModel.BackgroundWorker
End Class
