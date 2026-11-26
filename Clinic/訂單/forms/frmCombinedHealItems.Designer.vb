<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCombinedHealItems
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
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmCombinedHealItems))
        Dim UltraGridColumn1 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pkey")
        Dim UltraGridColumn2 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ckey")
        Dim UltraGridColumn3 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("parent_ckey")
        Dim UltraGridColumn4 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("heal_detail_no")
        Dim UltraGridColumn5 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("detail_name")
        Dim UltraGridColumn6 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_count")
        Dim UltraGridColumn7 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("defined_price")
        Dim UltraGridColumn8 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("discount")
        Dim UltraGridColumn9 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_price")
        Dim UltraGridColumn10 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("log_type")
        Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ckey")
        Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("parent_ckey")
        Dim UltraDataColumn4 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("heal_detail_no")
        Dim UltraDataColumn5 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("detail_name")
        Dim UltraDataColumn6 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_count")
        Dim UltraDataColumn7 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("defined_price")
        Dim UltraDataColumn8 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("discount")
        Dim UltraDataColumn9 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_price")
        Dim UltraDataColumn10 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("log_type")
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand2 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
        Dim UltraGridColumn11 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pkey")
        Dim UltraGridColumn12 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ord_pkey")
        Dim UltraGridColumn13 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("heal_detail_no")
        Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance10 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn14 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("method_code")
        Dim UltraGridColumn15 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("qty")
        Dim UltraGridColumn16 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_count")
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn17 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_price")
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn18 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("discount")
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn19 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_id")
        Dim UltraGridColumn20 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_date")
        Dim UltraGridColumn21 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("detail_name")
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance18 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn22 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_method")
        Dim UltraGridColumn23 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("master_name")
        Dim Appearance19 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance20 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn24 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("item_name")
        Dim UltraGridColumn25 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sys_sale_method")
        Dim UltraGridColumn26 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ord010")
        Dim UltraGridColumn27 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("RecordState")
        Dim UltraGridColumn28 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("additional_items")
        Dim UltraGridColumn29 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_type")
        Dim UltraGridColumn30 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("photo_track")
        Dim UltraGridColumn31 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ckey")
        Dim Appearance21 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance22 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn32 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("parent_ckey")
        Dim Appearance23 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance24 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn33 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("log_type")
        Dim Appearance25 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance26 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn34 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("defined_price")
        Dim Appearance27 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance28 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn11 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn12 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ord_pkey")
        Dim UltraDataColumn13 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("heal_detail_no")
        Dim UltraDataColumn14 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("method_code")
        Dim UltraDataColumn15 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("qty")
        Dim UltraDataColumn16 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_count")
        Dim UltraDataColumn17 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_price")
        Dim UltraDataColumn18 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("discount")
        Dim UltraDataColumn19 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_id")
        Dim UltraDataColumn20 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_date")
        Dim UltraDataColumn21 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("detail_name")
        Dim UltraDataColumn22 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_method")
        Dim UltraDataColumn23 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("master_name")
        Dim UltraDataColumn24 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("item_name")
        Dim UltraDataColumn25 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sys_sale_method")
        Dim UltraDataColumn26 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ord010")
        Dim UltraDataColumn27 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("RecordState")
        Dim UltraDataColumn28 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("additional_items")
        Dim UltraDataColumn29 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_type")
        Dim UltraDataColumn30 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("photo_track")
        Dim UltraDataColumn31 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ckey")
        Dim UltraDataColumn32 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("parent_ckey")
        Dim UltraDataColumn33 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("log_type")
        Dim UltraDataColumn34 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("defined_price")
        Dim Appearance60 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance59 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.frmCombinedHealItems_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        Me.pnlAvailableItems = New System.Windows.Forms.Panel()
        Me.grdCItems = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsCombinedItems = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.btnRemove = New Infragistics.Win.Misc.UltraButton()
        Me.btnAdd = New Infragistics.Win.Misc.UltraButton()
        Me.UltraLabel4 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraSplitter1 = New Infragistics.Win.Misc.UltraSplitter()
        Me.grdAvailItems = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsHealItems = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.lblLogType = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel5 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtSaleCount = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.txtCombinedName = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtTotalPrice = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.btnSave = New Infragistics.Win.Misc.UltraButton()
        Me.btnCancel = New Infragistics.Win.Misc.UltraButton()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraFormManager1 = New Infragistics.Win.UltraWinForm.UltraFormManager(Me.components)
        Me._frmCombinedHealItems_UltraFormManager_Dock_Area_Left = New Infragistics.Win.UltraWinForm.UltraFormDockArea()
        Me._frmCombinedHealItems_UltraFormManager_Dock_Area_Right = New Infragistics.Win.UltraWinForm.UltraFormDockArea()
        Me._frmCombinedHealItems_UltraFormManager_Dock_Area_Top = New Infragistics.Win.UltraWinForm.UltraFormDockArea()
        Me._frmCombinedHealItems_UltraFormManager_Dock_Area_Bottom = New Infragistics.Win.UltraWinForm.UltraFormDockArea()
        Me.frmCombinedHealItems_Fill_Panel.ClientArea.SuspendLayout()
        Me.frmCombinedHealItems_Fill_Panel.SuspendLayout()
        Me.pnlAvailableItems.SuspendLayout()
        CType(Me.grdCItems, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsCombinedItems, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel3.SuspendLayout()
        CType(Me.grdAvailItems, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsHealItems, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.txtSaleCount, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCombinedName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtTotalPrice, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraFormManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'frmCombinedHealItems_Fill_Panel
        '
        '
        'frmCombinedHealItems_Fill_Panel.ClientArea
        '
        Me.frmCombinedHealItems_Fill_Panel.ClientArea.Controls.Add(Me.pnlAvailableItems)
        Me.frmCombinedHealItems_Fill_Panel.ClientArea.Controls.Add(Me.UltraSplitter1)
        Me.frmCombinedHealItems_Fill_Panel.ClientArea.Controls.Add(Me.grdAvailItems)
        Me.frmCombinedHealItems_Fill_Panel.ClientArea.Controls.Add(Me.Panel1)
        Me.frmCombinedHealItems_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        resources.ApplyResources(Me.frmCombinedHealItems_Fill_Panel, "frmCombinedHealItems_Fill_Panel")
        Me.frmCombinedHealItems_Fill_Panel.Name = "frmCombinedHealItems_Fill_Panel"
        '
        'pnlAvailableItems
        '
        Me.pnlAvailableItems.Controls.Add(Me.grdCItems)
        Me.pnlAvailableItems.Controls.Add(Me.Panel3)
        resources.ApplyResources(Me.pnlAvailableItems, "pnlAvailableItems")
        Me.pnlAvailableItems.Name = "pnlAvailableItems"
        '
        'grdCItems
        '
        Me.grdCItems.AllowDrop = True
        Me.grdCItems.DataSource = Me.dsCombinedItems
        UltraGridColumn1.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn1.Header.VisiblePosition = 0
        UltraGridColumn1.Hidden = True
        UltraGridColumn2.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn2.Header.VisiblePosition = 1
        UltraGridColumn2.Hidden = True
        UltraGridColumn3.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn3.Header.VisiblePosition = 2
        UltraGridColumn3.Hidden = True
        UltraGridColumn4.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn4.Header, "UltraGridColumn4.Header")
        UltraGridColumn4.Header.VisiblePosition = 3
        UltraGridColumn4.Width = 120
        UltraGridColumn4.ForceApplyResources = "Header"
        UltraGridColumn5.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn5.Header, "UltraGridColumn5.Header")
        UltraGridColumn5.Header.VisiblePosition = 4
        UltraGridColumn5.Width = 230
        UltraGridColumn5.ForceApplyResources = "Header"
        UltraGridColumn6.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn6.Header, "UltraGridColumn6.Header")
        UltraGridColumn6.Header.VisiblePosition = 6
        UltraGridColumn6.Width = 67
        UltraGridColumn6.ForceApplyResources = "Header"
        UltraGridColumn7.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn7.Header, "UltraGridColumn7.Header")
        UltraGridColumn7.Header.VisiblePosition = 7
        UltraGridColumn7.Width = 87
        UltraGridColumn7.ForceApplyResources = "Header"
        UltraGridColumn8.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn8.Header, "UltraGridColumn8.Header")
        UltraGridColumn8.Header.VisiblePosition = 8
        UltraGridColumn8.Width = 85
        UltraGridColumn8.ForceApplyResources = "Header"
        UltraGridColumn9.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn9.Header, "UltraGridColumn9.Header")
        UltraGridColumn9.Header.VisiblePosition = 9
        UltraGridColumn9.Width = 103
        UltraGridColumn9.ForceApplyResources = "Header"
        UltraGridColumn10.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance7, "Appearance7")
        Appearance7.ForceApplyResources = ""
        UltraGridColumn10.CellAppearance = Appearance7
        resources.ApplyResources(Appearance8, "Appearance8")
        Appearance8.ForceApplyResources = ""
        UltraGridColumn10.Header.Appearance = Appearance8
        resources.ApplyResources(UltraGridColumn10.Header, "UltraGridColumn10.Header")
        UltraGridColumn10.Header.VisiblePosition = 5
        UltraGridColumn10.ForceApplyResources = "Header"
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn1, UltraGridColumn2, UltraGridColumn3, UltraGridColumn4, UltraGridColumn5, UltraGridColumn6, UltraGridColumn7, UltraGridColumn8, UltraGridColumn9, UltraGridColumn10})
        UltraGridBand1.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        UltraGridBand1.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[True]
        UltraGridBand1.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.SingleAutoDrag
        Me.grdCItems.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        resources.ApplyResources(Me.grdCItems, "grdCItems")
        Me.grdCItems.Name = "grdCItems"
        '
        'dsCombinedItems
        '
        UltraDataColumn1.DataType = GetType(System.Guid)
        UltraDataColumn2.DataType = GetType(System.Guid)
        UltraDataColumn3.DataType = GetType(System.Guid)
        UltraDataColumn6.DataType = GetType(Integer)
        UltraDataColumn7.DataType = GetType(Integer)
        UltraDataColumn8.DataType = GetType(Integer)
        UltraDataColumn9.DataType = GetType(Integer)
        Me.dsCombinedItems.Band.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3, UltraDataColumn4, UltraDataColumn5, UltraDataColumn6, UltraDataColumn7, UltraDataColumn8, UltraDataColumn9, UltraDataColumn10})
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.btnRemove)
        Me.Panel3.Controls.Add(Me.btnAdd)
        Me.Panel3.Controls.Add(Me.UltraLabel4)
        resources.ApplyResources(Me.Panel3, "Panel3")
        Me.Panel3.Name = "Panel3"
        '
        'btnRemove
        '
        Appearance6.Image = CType(resources.GetObject("Appearance6.Image"), Object)
        resources.ApplyResources(Appearance6, "Appearance6")
        Appearance6.ForceApplyResources = ""
        Me.btnRemove.Appearance = Appearance6
        resources.ApplyResources(Me.btnRemove, "btnRemove")
        Me.btnRemove.Name = "btnRemove"
        '
        'btnAdd
        '
        Appearance5.Image = CType(resources.GetObject("Appearance5.Image"), Object)
        resources.ApplyResources(Appearance5, "Appearance5")
        Appearance5.ForceApplyResources = ""
        Me.btnAdd.Appearance = Appearance5
        resources.ApplyResources(Me.btnAdd, "btnAdd")
        Me.btnAdd.Name = "btnAdd"
        '
        'UltraLabel4
        '
        resources.ApplyResources(Appearance4, "Appearance4")
        Appearance4.ForceApplyResources = ""
        Me.UltraLabel4.Appearance = Appearance4
        resources.ApplyResources(Me.UltraLabel4, "UltraLabel4")
        Me.UltraLabel4.Name = "UltraLabel4"
        '
        'UltraSplitter1
        '
        Me.UltraSplitter1.BackColor = System.Drawing.SystemColors.Control
        resources.ApplyResources(Me.UltraSplitter1, "UltraSplitter1")
        Me.UltraSplitter1.Name = "UltraSplitter1"
        Me.UltraSplitter1.RestoreExtent = 165
        '
        'grdAvailItems
        '
        Me.grdAvailItems.AllowDrop = True
        Me.grdAvailItems.DataSource = Me.dsHealItems
        UltraGridColumn11.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn11.Header.VisiblePosition = 0
        UltraGridColumn11.Hidden = True
        UltraGridColumn12.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn12.Header.VisiblePosition = 1
        UltraGridColumn12.Hidden = True
        UltraGridColumn13.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance9, "Appearance9")
        Appearance9.ForceApplyResources = ""
        UltraGridColumn13.CellAppearance = Appearance9
        resources.ApplyResources(Appearance10, "Appearance10")
        Appearance10.ForceApplyResources = ""
        UltraGridColumn13.Header.Appearance = Appearance10
        resources.ApplyResources(UltraGridColumn13.Header, "UltraGridColumn13.Header")
        UltraGridColumn13.Header.VisiblePosition = 2
        UltraGridColumn13.Width = 120
        UltraGridColumn13.ForceApplyResources = "Header"
        UltraGridColumn14.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn14.Header.VisiblePosition = 3
        UltraGridColumn14.Hidden = True
        UltraGridColumn15.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn15.Header.VisiblePosition = 4
        UltraGridColumn15.Hidden = True
        UltraGridColumn16.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance11, "Appearance11")
        Appearance11.ForceApplyResources = ""
        UltraGridColumn16.CellAppearance = Appearance11
        resources.ApplyResources(UltraGridColumn16, "UltraGridColumn16")
        resources.ApplyResources(Appearance12, "Appearance12")
        Appearance12.ForceApplyResources = ""
        UltraGridColumn16.Header.Appearance = Appearance12
        resources.ApplyResources(UltraGridColumn16.Header, "UltraGridColumn16.Header")
        UltraGridColumn16.Header.VisiblePosition = 7
        UltraGridColumn16.Width = 64
        UltraGridColumn16.ForceApplyResources = "|Header"
        UltraGridColumn17.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance13, "Appearance13")
        Appearance13.ForceApplyResources = ""
        UltraGridColumn17.CellAppearance = Appearance13
        resources.ApplyResources(UltraGridColumn17, "UltraGridColumn17")
        resources.ApplyResources(Appearance14, "Appearance14")
        Appearance14.ForceApplyResources = ""
        UltraGridColumn17.Header.Appearance = Appearance14
        resources.ApplyResources(UltraGridColumn17.Header, "UltraGridColumn17.Header")
        UltraGridColumn17.Header.VisiblePosition = 10
        UltraGridColumn17.Width = 92
        UltraGridColumn17.ForceApplyResources = "|Header"
        UltraGridColumn18.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance15, "Appearance15")
        Appearance15.ForceApplyResources = ""
        UltraGridColumn18.CellAppearance = Appearance15
        resources.ApplyResources(UltraGridColumn18, "UltraGridColumn18")
        resources.ApplyResources(Appearance16, "Appearance16")
        Appearance16.ForceApplyResources = ""
        UltraGridColumn18.Header.Appearance = Appearance16
        resources.ApplyResources(UltraGridColumn18.Header, "UltraGridColumn18.Header")
        UltraGridColumn18.Header.VisiblePosition = 9
        UltraGridColumn18.Width = 88
        UltraGridColumn18.ForceApplyResources = "|Header"
        UltraGridColumn19.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn19.Header.VisiblePosition = 11
        UltraGridColumn19.Hidden = True
        UltraGridColumn20.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn20.Header.VisiblePosition = 12
        UltraGridColumn20.Hidden = True
        UltraGridColumn21.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance17, "Appearance17")
        Appearance17.ForceApplyResources = ""
        UltraGridColumn21.CellAppearance = Appearance17
        resources.ApplyResources(Appearance18, "Appearance18")
        Appearance18.ForceApplyResources = ""
        UltraGridColumn21.Header.Appearance = Appearance18
        resources.ApplyResources(UltraGridColumn21.Header, "UltraGridColumn21.Header")
        UltraGridColumn21.Header.VisiblePosition = 5
        UltraGridColumn21.Width = 228
        UltraGridColumn21.ForceApplyResources = "Header"
        UltraGridColumn22.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn22.Header.VisiblePosition = 13
        UltraGridColumn22.Hidden = True
        UltraGridColumn23.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance19, "Appearance19")
        Appearance19.ForceApplyResources = ""
        UltraGridColumn23.CellAppearance = Appearance19
        resources.ApplyResources(Appearance20, "Appearance20")
        Appearance20.ForceApplyResources = ""
        UltraGridColumn23.Header.Appearance = Appearance20
        UltraGridColumn23.Header.VisiblePosition = 14
        UltraGridColumn23.Hidden = True
        UltraGridColumn24.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn24.Header.VisiblePosition = 15
        UltraGridColumn24.Hidden = True
        UltraGridColumn25.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn25.Header.VisiblePosition = 16
        UltraGridColumn25.Hidden = True
        UltraGridColumn26.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn26.Header.VisiblePosition = 17
        UltraGridColumn26.Hidden = True
        UltraGridColumn27.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn27.Header.VisiblePosition = 18
        UltraGridColumn27.Hidden = True
        UltraGridColumn28.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn28.Header.VisiblePosition = 19
        UltraGridColumn28.Hidden = True
        UltraGridColumn29.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn29.Header.VisiblePosition = 20
        UltraGridColumn29.Hidden = True
        UltraGridColumn30.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn30.Header.VisiblePosition = 21
        UltraGridColumn30.Hidden = True
        UltraGridColumn31.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance21, "Appearance21")
        Appearance21.ForceApplyResources = ""
        UltraGridColumn31.CellAppearance = Appearance21
        resources.ApplyResources(Appearance22, "Appearance22")
        Appearance22.ForceApplyResources = ""
        UltraGridColumn31.Header.Appearance = Appearance22
        UltraGridColumn31.Header.VisiblePosition = 22
        UltraGridColumn31.Hidden = True
        UltraGridColumn32.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance23, "Appearance23")
        Appearance23.ForceApplyResources = ""
        UltraGridColumn32.CellAppearance = Appearance23
        resources.ApplyResources(Appearance24, "Appearance24")
        Appearance24.ForceApplyResources = ""
        UltraGridColumn32.Header.Appearance = Appearance24
        UltraGridColumn32.Header.VisiblePosition = 23
        UltraGridColumn32.Hidden = True
        UltraGridColumn33.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance25, "Appearance25")
        Appearance25.ForceApplyResources = ""
        UltraGridColumn33.CellAppearance = Appearance25
        resources.ApplyResources(UltraGridColumn33, "UltraGridColumn33")
        resources.ApplyResources(Appearance26, "Appearance26")
        Appearance26.ForceApplyResources = ""
        UltraGridColumn33.Header.Appearance = Appearance26
        resources.ApplyResources(UltraGridColumn33.Header, "UltraGridColumn33.Header")
        UltraGridColumn33.Header.VisiblePosition = 6
        UltraGridColumn33.Width = 115
        UltraGridColumn33.ForceApplyResources = "|Header"
        UltraGridColumn34.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance27, "Appearance27")
        Appearance27.ForceApplyResources = ""
        UltraGridColumn34.CellAppearance = Appearance27
        resources.ApplyResources(UltraGridColumn34, "UltraGridColumn34")
        resources.ApplyResources(Appearance28, "Appearance28")
        Appearance28.ForceApplyResources = ""
        UltraGridColumn34.Header.Appearance = Appearance28
        resources.ApplyResources(UltraGridColumn34.Header, "UltraGridColumn34.Header")
        UltraGridColumn34.Header.VisiblePosition = 8
        UltraGridColumn34.Width = 89
        UltraGridColumn34.ForceApplyResources = "|Header"
        UltraGridBand2.Columns.AddRange(New Object() {UltraGridColumn11, UltraGridColumn12, UltraGridColumn13, UltraGridColumn14, UltraGridColumn15, UltraGridColumn16, UltraGridColumn17, UltraGridColumn18, UltraGridColumn19, UltraGridColumn20, UltraGridColumn21, UltraGridColumn22, UltraGridColumn23, UltraGridColumn24, UltraGridColumn25, UltraGridColumn26, UltraGridColumn27, UltraGridColumn28, UltraGridColumn29, UltraGridColumn30, UltraGridColumn31, UltraGridColumn32, UltraGridColumn33, UltraGridColumn34})
        UltraGridBand2.Override.AllowDelete = Infragistics.Win.DefaultableBoolean.[False]
        UltraGridBand2.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        UltraGridBand2.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[True]
        UltraGridBand2.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.SingleAutoDrag
        Me.grdAvailItems.DisplayLayout.BandsSerializer.Add(UltraGridBand2)
        resources.ApplyResources(Me.grdAvailItems, "grdAvailItems")
        Me.grdAvailItems.Name = "grdAvailItems"
        '
        'dsHealItems
        '
        UltraDataColumn11.DataType = GetType(System.Guid)
        UltraDataColumn12.DataType = GetType(System.Guid)
        UltraDataColumn15.DataType = GetType(Integer)
        UltraDataColumn16.DataType = GetType(Integer)
        UltraDataColumn17.DataType = GetType(Integer)
        UltraDataColumn18.DataType = GetType(Integer)
        UltraDataColumn20.DataType = GetType(Date)
        UltraDataColumn31.DataType = GetType(System.Guid)
        UltraDataColumn32.DataType = GetType(System.Guid)
        UltraDataColumn34.DataType = GetType(Integer)
        Me.dsHealItems.Band.Columns.AddRange(New Object() {UltraDataColumn11, UltraDataColumn12, UltraDataColumn13, UltraDataColumn14, UltraDataColumn15, UltraDataColumn16, UltraDataColumn17, UltraDataColumn18, UltraDataColumn19, UltraDataColumn20, UltraDataColumn21, UltraDataColumn22, UltraDataColumn23, UltraDataColumn24, UltraDataColumn25, UltraDataColumn26, UltraDataColumn27, UltraDataColumn28, UltraDataColumn29, UltraDataColumn30, UltraDataColumn31, UltraDataColumn32, UltraDataColumn33, UltraDataColumn34})
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.lblLogType)
        Me.Panel1.Controls.Add(Me.UltraLabel5)
        Me.Panel1.Controls.Add(Me.UltraLabel3)
        Me.Panel1.Controls.Add(Me.txtSaleCount)
        Me.Panel1.Controls.Add(Me.txtCombinedName)
        Me.Panel1.Controls.Add(Me.UltraLabel2)
        Me.Panel1.Controls.Add(Me.txtTotalPrice)
        Me.Panel1.Controls.Add(Me.btnSave)
        Me.Panel1.Controls.Add(Me.btnCancel)
        Me.Panel1.Controls.Add(Me.UltraLabel1)
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Name = "Panel1"
        '
        'lblLogType
        '
        resources.ApplyResources(Appearance60.FontData, "Appearance60.FontData")
        resources.ApplyResources(Appearance60, "Appearance60")
        Appearance60.ForceApplyResources = "FontData|"
        Me.lblLogType.Appearance = Appearance60
        resources.ApplyResources(Me.lblLogType, "lblLogType")
        Me.lblLogType.Name = "lblLogType"
        '
        'UltraLabel5
        '
        resources.ApplyResources(Appearance1, "Appearance1")
        Appearance1.ForceApplyResources = ""
        Me.UltraLabel5.Appearance = Appearance1
        resources.ApplyResources(Me.UltraLabel5, "UltraLabel5")
        Me.UltraLabel5.Name = "UltraLabel5"
        '
        'UltraLabel3
        '
        resources.ApplyResources(Appearance59, "Appearance59")
        Appearance59.ForceApplyResources = ""
        Me.UltraLabel3.Appearance = Appearance59
        resources.ApplyResources(Me.UltraLabel3, "UltraLabel3")
        Me.UltraLabel3.Name = "UltraLabel3"
        '
        'txtSaleCount
        '
        resources.ApplyResources(Me.txtSaleCount, "txtSaleCount")
        Me.txtSaleCount.Name = "txtSaleCount"
        Me.txtSaleCount.ReadOnly = True
        '
        'txtCombinedName
        '
        resources.ApplyResources(Me.txtCombinedName, "txtCombinedName")
        Me.txtCombinedName.Name = "txtCombinedName"
        '
        'UltraLabel2
        '
        resources.ApplyResources(Appearance3, "Appearance3")
        Appearance3.ForceApplyResources = ""
        Me.UltraLabel2.Appearance = Appearance3
        resources.ApplyResources(Me.UltraLabel2, "UltraLabel2")
        Me.UltraLabel2.Name = "UltraLabel2"
        '
        'txtTotalPrice
        '
        resources.ApplyResources(Me.txtTotalPrice, "txtTotalPrice")
        Me.txtTotalPrice.Name = "txtTotalPrice"
        Me.txtTotalPrice.ReadOnly = True
        '
        'btnSave
        '
        resources.ApplyResources(Me.btnSave, "btnSave")
        Me.btnSave.Name = "btnSave"
        '
        'btnCancel
        '
        Me.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
        resources.ApplyResources(Me.btnCancel, "btnCancel")
        Me.btnCancel.Name = "btnCancel"
        '
        'UltraLabel1
        '
        resources.ApplyResources(Appearance2, "Appearance2")
        Appearance2.ForceApplyResources = ""
        Me.UltraLabel1.Appearance = Appearance2
        resources.ApplyResources(Me.UltraLabel1, "UltraLabel1")
        Me.UltraLabel1.Name = "UltraLabel1"
        '
        'UltraFormManager1
        '
        Me.UltraFormManager1.Form = Me
        '
        '_frmCombinedHealItems_UltraFormManager_Dock_Area_Left
        '
        Me._frmCombinedHealItems_UltraFormManager_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmCombinedHealItems_UltraFormManager_Dock_Area_Left.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._frmCombinedHealItems_UltraFormManager_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinForm.DockedPosition.Left
        Me._frmCombinedHealItems_UltraFormManager_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmCombinedHealItems_UltraFormManager_Dock_Area_Left.FormManager = Me.UltraFormManager1
        Me._frmCombinedHealItems_UltraFormManager_Dock_Area_Left.InitialResizeAreaExtent = 4
        resources.ApplyResources(Me._frmCombinedHealItems_UltraFormManager_Dock_Area_Left, "_frmCombinedHealItems_UltraFormManager_Dock_Area_Left")
        Me._frmCombinedHealItems_UltraFormManager_Dock_Area_Left.Name = "_frmCombinedHealItems_UltraFormManager_Dock_Area_Left"
        '
        '_frmCombinedHealItems_UltraFormManager_Dock_Area_Right
        '
        Me._frmCombinedHealItems_UltraFormManager_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmCombinedHealItems_UltraFormManager_Dock_Area_Right.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._frmCombinedHealItems_UltraFormManager_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinForm.DockedPosition.Right
        Me._frmCombinedHealItems_UltraFormManager_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmCombinedHealItems_UltraFormManager_Dock_Area_Right.FormManager = Me.UltraFormManager1
        Me._frmCombinedHealItems_UltraFormManager_Dock_Area_Right.InitialResizeAreaExtent = 4
        resources.ApplyResources(Me._frmCombinedHealItems_UltraFormManager_Dock_Area_Right, "_frmCombinedHealItems_UltraFormManager_Dock_Area_Right")
        Me._frmCombinedHealItems_UltraFormManager_Dock_Area_Right.Name = "_frmCombinedHealItems_UltraFormManager_Dock_Area_Right"
        '
        '_frmCombinedHealItems_UltraFormManager_Dock_Area_Top
        '
        Me._frmCombinedHealItems_UltraFormManager_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmCombinedHealItems_UltraFormManager_Dock_Area_Top.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._frmCombinedHealItems_UltraFormManager_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinForm.DockedPosition.Top
        Me._frmCombinedHealItems_UltraFormManager_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmCombinedHealItems_UltraFormManager_Dock_Area_Top.FormManager = Me.UltraFormManager1
        resources.ApplyResources(Me._frmCombinedHealItems_UltraFormManager_Dock_Area_Top, "_frmCombinedHealItems_UltraFormManager_Dock_Area_Top")
        Me._frmCombinedHealItems_UltraFormManager_Dock_Area_Top.Name = "_frmCombinedHealItems_UltraFormManager_Dock_Area_Top"
        '
        '_frmCombinedHealItems_UltraFormManager_Dock_Area_Bottom
        '
        Me._frmCombinedHealItems_UltraFormManager_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmCombinedHealItems_UltraFormManager_Dock_Area_Bottom.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._frmCombinedHealItems_UltraFormManager_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinForm.DockedPosition.Bottom
        Me._frmCombinedHealItems_UltraFormManager_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmCombinedHealItems_UltraFormManager_Dock_Area_Bottom.FormManager = Me.UltraFormManager1
        Me._frmCombinedHealItems_UltraFormManager_Dock_Area_Bottom.InitialResizeAreaExtent = 4
        resources.ApplyResources(Me._frmCombinedHealItems_UltraFormManager_Dock_Area_Bottom, "_frmCombinedHealItems_UltraFormManager_Dock_Area_Bottom")
        Me._frmCombinedHealItems_UltraFormManager_Dock_Area_Bottom.Name = "_frmCombinedHealItems_UltraFormManager_Dock_Area_Bottom"
        '
        'frmCombinedHealItems
        '
        Me.AcceptButton = Me.btnSave
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.btnCancel
        Me.Controls.Add(Me.frmCombinedHealItems_Fill_Panel)
        Me.Controls.Add(Me._frmCombinedHealItems_UltraFormManager_Dock_Area_Left)
        Me.Controls.Add(Me._frmCombinedHealItems_UltraFormManager_Dock_Area_Right)
        Me.Controls.Add(Me._frmCombinedHealItems_UltraFormManager_Dock_Area_Top)
        Me.Controls.Add(Me._frmCombinedHealItems_UltraFormManager_Dock_Area_Bottom)
        Me.Name = "frmCombinedHealItems"
        Me.ShowIcon = False
        Me.frmCombinedHealItems_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.frmCombinedHealItems_Fill_Panel.ResumeLayout(False)
        Me.pnlAvailableItems.ResumeLayout(False)
        CType(Me.grdCItems, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsCombinedItems, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel3.ResumeLayout(False)
        CType(Me.grdAvailItems, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsHealItems, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        CType(Me.txtSaleCount, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCombinedName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtTotalPrice, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraFormManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtCombinedName As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents btnSave As Infragistics.Win.Misc.UltraButton
    Friend WithEvents btnCancel As Infragistics.Win.Misc.UltraButton
    Friend WithEvents txtTotalPrice As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraFormManager1 As Infragistics.Win.UltraWinForm.UltraFormManager
    Friend WithEvents frmCombinedHealItems_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents grdAvailItems As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents _frmCombinedHealItems_UltraFormManager_Dock_Area_Left As Infragistics.Win.UltraWinForm.UltraFormDockArea
    Friend WithEvents _frmCombinedHealItems_UltraFormManager_Dock_Area_Right As Infragistics.Win.UltraWinForm.UltraFormDockArea
    Friend WithEvents _frmCombinedHealItems_UltraFormManager_Dock_Area_Top As Infragistics.Win.UltraWinForm.UltraFormDockArea
    Friend WithEvents _frmCombinedHealItems_UltraFormManager_Dock_Area_Bottom As Infragistics.Win.UltraWinForm.UltraFormDockArea
    Friend WithEvents pnlAvailableItems As System.Windows.Forms.Panel
    Friend WithEvents grdCItems As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents UltraSplitter1 As Infragistics.Win.Misc.UltraSplitter
    Friend WithEvents UltraLabel3 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtSaleCount As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents dsCombinedItems As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents UltraLabel4 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents btnAdd As Infragistics.Win.Misc.UltraButton
    Friend WithEvents btnRemove As Infragistics.Win.Misc.UltraButton
    Friend WithEvents dsHealItems As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents UltraLabel5 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents lblLogType As Infragistics.Win.Misc.UltraLabel
End Class
