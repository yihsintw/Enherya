<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm採購單價維護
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
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm採購單價維護))
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("UltraToolbar1")
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("關閉")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("儲存變更")
        Dim ButtonTool3 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("ButtonTool1")
        Dim ButtonTool4 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("關閉")
        Dim Appearance44 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool5 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("儲存變更")
        Dim Appearance45 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("pos", -1)
        Dim UltraGridColumn1 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pos_no")
        Dim UltraGridColumn2 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sup_no")
        Dim UltraGridColumn3 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sup_name")
        Dim UltraGridColumn4 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sup_order_no")
        Dim UltraGridColumn5 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("req_date")
        Dim UltraGridColumn6 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_closed")
        Dim UltraGridColumn7 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("closed_date")
        Dim UltraGridColumn8 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_name")
        Dim UltraGridColumn9 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("update_date")
        Dim UltraGridColumn10 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("from_timei")
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn11 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("purchase_price")
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn12 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("priced")
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn13 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("item_count")
        Dim Appearance18 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance19 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn14 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pos_items")
        Dim UltraGridColumn15 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("btnClosed", 0)
        Dim Appearance20 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance21 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance27 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand2 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("pos_items", 0)
        Dim UltraGridColumn16 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pkey")
        Dim Appearance28 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn17 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pos_no")
        Dim Appearance29 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn18 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod_no")
        Dim Appearance30 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn19 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sup_prod_no")
        Dim Appearance31 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn20 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod_name")
        Dim Appearance32 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn21 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod_spec")
        Dim Appearance33 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn22 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod_unit")
        Dim Appearance34 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn23 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("unit_price")
        Dim Appearance35 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance36 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn24 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_free")
        Dim Appearance37 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance38 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn25 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("qty")
        Dim Appearance39 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance40 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn26 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pos_price")
        Dim Appearance41 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance42 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance43 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance22 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance23 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance24 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance25 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance26 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataBand1 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("pos_items")
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pos_no")
        Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_no")
        Dim UltraDataColumn4 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sup_prod_no")
        Dim UltraDataColumn5 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_name")
        Dim UltraDataColumn6 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_spec")
        Dim UltraDataColumn7 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_unit")
        Dim UltraDataColumn8 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("unit_price")
        Dim UltraDataColumn9 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_free")
        Dim UltraDataColumn10 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("qty")
        Dim UltraDataColumn11 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pos_price")
        Dim UltraDataColumn12 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pos_no")
        Dim UltraDataColumn13 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sup_no")
        Dim UltraDataColumn14 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sup_name")
        Dim UltraDataColumn15 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sup_order_no")
        Dim UltraDataColumn16 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("req_date")
        Dim UltraDataColumn17 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_closed")
        Dim UltraDataColumn18 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("closed_date")
        Dim UltraDataColumn19 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_name")
        Dim UltraDataColumn20 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("update_date")
        Dim UltraDataColumn21 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("from_timei")
        Dim UltraDataColumn22 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("purchase_price")
        Dim UltraDataColumn23 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("priced")
        Dim UltraDataColumn24 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("item_count")
        Dim ValueListItem1 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem2 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem3 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim Appearance66 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance60 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me.frm採購單價維護_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        Me.grdResult = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsPos = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnLoad = New Infragistics.Win.Misc.UltraButton()
        Me.cbxStatus = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.ucYrMon = New Clinic13.ucYearMonth()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me._frm採購單價維護_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frm採購單價維護_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frm採購單價維護_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frm採購單價維護_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.bwLoad = New System.ComponentModel.BackgroundWorker()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.frm採購單價維護_Fill_Panel.ClientArea.SuspendLayout()
        Me.frm採購單價維護_Fill_Panel.SuspendLayout()
        CType(Me.grdResult, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsPos, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.cbxStatus, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'UltraToolbarsManager1
        '
        resources.ApplyResources(Appearance2.FontData, "Appearance2.FontData")
        resources.ApplyResources(Appearance2, "Appearance2")
        Appearance2.ForceApplyResources = "FontData|"
        Me.UltraToolbarsManager1.Appearance = Appearance2
        Me.UltraToolbarsManager1.DesignerFlags = 1
        Me.UltraToolbarsManager1.DockWithinContainer = Me
        Me.UltraToolbarsManager1.DockWithinContainerBaseType = GetType(System.Windows.Forms.Form)
        UltraToolbar1.DockedColumn = 0
        UltraToolbar1.DockedRow = 0
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool2, ButtonTool1})
        resources.ApplyResources(UltraToolbar1, "UltraToolbar1")
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
        resources.ApplyResources(ButtonTool3.SharedPropsInternal, "ButtonTool3.SharedPropsInternal")
        ButtonTool3.ForceApplyResources = "SharedPropsInternal"
        Appearance44.Image = Global.Clinic13.My.Resources.Resources.ExitForm
        resources.ApplyResources(Appearance44.FontData, "Appearance44.FontData")
        resources.ApplyResources(Appearance44, "Appearance44")
        Appearance44.ForceApplyResources = "FontData|"
        ButtonTool4.SharedPropsInternal.AppearancesSmall.Appearance = Appearance44
        resources.ApplyResources(ButtonTool4.SharedPropsInternal, "ButtonTool4.SharedPropsInternal")
        ButtonTool4.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool4.ForceApplyResources = "SharedPropsInternal"
        Appearance45.Image = CType(resources.GetObject("Appearance45.Image"), Object)
        resources.ApplyResources(Appearance45.FontData, "Appearance45.FontData")
        resources.ApplyResources(Appearance45, "Appearance45")
        Appearance45.ForceApplyResources = "FontData|"
        ButtonTool5.SharedPropsInternal.AppearancesSmall.Appearance = Appearance45
        resources.ApplyResources(ButtonTool5.SharedPropsInternal, "ButtonTool5.SharedPropsInternal")
        ButtonTool5.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool5.ForceApplyResources = "SharedPropsInternal"
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool3, ButtonTool4, ButtonTool5})
        '
        'frm採購單價維護_Fill_Panel
        '
        '
        'frm採購單價維護_Fill_Panel.ClientArea
        '
        Me.frm採購單價維護_Fill_Panel.ClientArea.Controls.Add(Me.grdResult)
        Me.frm採購單價維護_Fill_Panel.ClientArea.Controls.Add(Me.Panel1)
        Me.frm採購單價維護_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        resources.ApplyResources(Me.frm採購單價維護_Fill_Panel, "frm採購單價維護_Fill_Panel")
        Me.frm採購單價維護_Fill_Panel.Name = "frm採購單價維護_Fill_Panel"
        '
        'grdResult
        '
        Me.grdResult.DataSource = Me.dsPos
        Appearance1.BackColor = System.Drawing.Color.White
        Appearance1.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance1.BackGradientStyle = Infragistics.Win.GradientStyle.ForwardDiagonal
        resources.ApplyResources(Appearance1.FontData, "Appearance1.FontData")
        resources.ApplyResources(Appearance1, "Appearance1")
        Appearance1.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Appearance = Appearance1
        UltraGridColumn1.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn1.Header, "UltraGridColumn1.Header")
        UltraGridColumn1.Header.VisiblePosition = 0
        UltraGridColumn1.TabStop = False
        UltraGridColumn1.Width = 94
        UltraGridColumn1.ForceApplyResources = "Header"
        UltraGridColumn2.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn2.Header, "UltraGridColumn2.Header")
        UltraGridColumn2.Header.VisiblePosition = 2
        UltraGridColumn2.TabStop = False
        UltraGridColumn2.Width = 83
        UltraGridColumn2.ForceApplyResources = "Header"
        UltraGridColumn3.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn3.Header, "UltraGridColumn3.Header")
        UltraGridColumn3.Header.VisiblePosition = 3
        UltraGridColumn3.TabStop = False
        UltraGridColumn3.Width = 305
        UltraGridColumn3.ForceApplyResources = "Header"
        UltraGridColumn4.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn4.Header, "UltraGridColumn4.Header")
        UltraGridColumn4.Header.VisiblePosition = 4
        UltraGridColumn4.Hidden = True
        UltraGridColumn4.TabStop = False
        UltraGridColumn4.ForceApplyResources = "Header"
        UltraGridColumn5.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn5.Header, "UltraGridColumn5.Header")
        UltraGridColumn5.Header.VisiblePosition = 1
        UltraGridColumn5.TabStop = False
        UltraGridColumn5.Width = 90
        UltraGridColumn5.ForceApplyResources = "Header"
        UltraGridColumn6.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.Edit
        resources.ApplyResources(UltraGridColumn6.Header, "UltraGridColumn6.Header")
        UltraGridColumn6.Header.VisiblePosition = 5
        UltraGridColumn6.Hidden = True
        UltraGridColumn6.TabStop = False
        UltraGridColumn6.Width = 51
        UltraGridColumn6.ForceApplyResources = "Header"
        UltraGridColumn7.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn7, "UltraGridColumn7")
        resources.ApplyResources(UltraGridColumn7.Header, "UltraGridColumn7.Header")
        UltraGridColumn7.Header.VisiblePosition = 6
        UltraGridColumn7.Hidden = True
        UltraGridColumn7.TabStop = False
        UltraGridColumn7.Width = 141
        UltraGridColumn7.ForceApplyResources = "|Header"
        UltraGridColumn8.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn8.Header, "UltraGridColumn8.Header")
        UltraGridColumn8.Header.VisiblePosition = 8
        UltraGridColumn8.TabStop = False
        UltraGridColumn8.Width = 80
        UltraGridColumn8.ForceApplyResources = "Header"
        UltraGridColumn9.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn9.Header, "UltraGridColumn9.Header")
        UltraGridColumn9.Header.VisiblePosition = 9
        UltraGridColumn9.TabStop = False
        UltraGridColumn9.Width = 145
        UltraGridColumn9.ForceApplyResources = "Header"
        UltraGridColumn10.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance13, "Appearance13")
        resources.ApplyResources(Appearance13.FontData, "Appearance13.FontData")
        Appearance13.ForceApplyResources = "FontData|"
        UltraGridColumn10.CellAppearance = Appearance13
        resources.ApplyResources(Appearance14, "Appearance14")
        resources.ApplyResources(Appearance14.FontData, "Appearance14.FontData")
        Appearance14.ForceApplyResources = "FontData|"
        UltraGridColumn10.Header.Appearance = Appearance14
        resources.ApplyResources(UltraGridColumn10.Header, "UltraGridColumn10.Header")
        UltraGridColumn10.Header.VisiblePosition = 10
        UltraGridColumn10.TabStop = False
        UltraGridColumn10.ForceApplyResources = "Header"
        UltraGridColumn11.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance15, "Appearance15")
        resources.ApplyResources(Appearance15.FontData, "Appearance15.FontData")
        Appearance15.ForceApplyResources = "FontData|"
        UltraGridColumn11.CellAppearance = Appearance15
        resources.ApplyResources(UltraGridColumn11, "UltraGridColumn11")
        resources.ApplyResources(Appearance16, "Appearance16")
        resources.ApplyResources(Appearance16.FontData, "Appearance16.FontData")
        Appearance16.ForceApplyResources = "FontData|"
        UltraGridColumn11.Header.Appearance = Appearance16
        resources.ApplyResources(UltraGridColumn11.Header, "UltraGridColumn11.Header")
        UltraGridColumn11.Header.VisiblePosition = 11
        UltraGridColumn11.TabStop = False
        UltraGridColumn11.Width = 99
        UltraGridColumn11.ForceApplyResources = "|Header"
        UltraGridColumn12.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance17, "Appearance17")
        resources.ApplyResources(Appearance17.FontData, "Appearance17.FontData")
        Appearance17.ForceApplyResources = "FontData|"
        UltraGridColumn12.Header.Appearance = Appearance17
        resources.ApplyResources(UltraGridColumn12.Header, "UltraGridColumn12.Header")
        UltraGridColumn12.Header.VisiblePosition = 12
        UltraGridColumn12.TabStop = False
        UltraGridColumn12.Width = 47
        UltraGridColumn12.ForceApplyResources = "Header"
        UltraGridColumn13.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance18, "Appearance18")
        resources.ApplyResources(Appearance18.FontData, "Appearance18.FontData")
        Appearance18.ForceApplyResources = "FontData|"
        UltraGridColumn13.CellAppearance = Appearance18
        resources.ApplyResources(Appearance19, "Appearance19")
        resources.ApplyResources(Appearance19.FontData, "Appearance19.FontData")
        Appearance19.ForceApplyResources = "FontData|"
        UltraGridColumn13.Header.Appearance = Appearance19
        resources.ApplyResources(UltraGridColumn13.Header, "UltraGridColumn13.Header")
        UltraGridColumn13.Header.VisiblePosition = 7
        UltraGridColumn13.TabStop = False
        UltraGridColumn13.Width = 44
        UltraGridColumn13.ForceApplyResources = "Header"
        UltraGridColumn14.Header.VisiblePosition = 14
        UltraGridColumn15.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        resources.ApplyResources(Appearance20, "Appearance20")
        resources.ApplyResources(Appearance20.FontData, "Appearance20.FontData")
        Appearance20.ForceApplyResources = "FontData|"
        UltraGridColumn15.CellAppearance = Appearance20
        resources.ApplyResources(Appearance21, "Appearance21")
        resources.ApplyResources(Appearance21.FontData, "Appearance21.FontData")
        Appearance21.ForceApplyResources = "FontData|"
        UltraGridColumn15.CellButtonAppearance = Appearance21
        resources.ApplyResources(Appearance27, "Appearance27")
        resources.ApplyResources(Appearance27.FontData, "Appearance27.FontData")
        Appearance27.ForceApplyResources = "FontData|"
        UltraGridColumn15.Header.Appearance = Appearance27
        resources.ApplyResources(UltraGridColumn15.Header, "UltraGridColumn15.Header")
        UltraGridColumn15.Header.VisiblePosition = 13
        UltraGridColumn15.Hidden = True
        UltraGridColumn15.TabStop = False
        UltraGridColumn15.Width = 112
        UltraGridColumn15.ForceApplyResources = "Header"
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn1, UltraGridColumn2, UltraGridColumn3, UltraGridColumn4, UltraGridColumn5, UltraGridColumn6, UltraGridColumn7, UltraGridColumn8, UltraGridColumn9, UltraGridColumn10, UltraGridColumn11, UltraGridColumn12, UltraGridColumn13, UltraGridColumn14, UltraGridColumn15})
        UltraGridBand1.Override.AllowDelete = Infragistics.Win.DefaultableBoolean.[False]
        UltraGridBand1.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        UltraGridColumn16.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance28.BackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(255, Byte), Integer))
        resources.ApplyResources(Appearance28.FontData, "Appearance28.FontData")
        resources.ApplyResources(Appearance28, "Appearance28")
        Appearance28.ForceApplyResources = "FontData|"
        UltraGridColumn16.Header.Appearance = Appearance28
        UltraGridColumn16.Header.VisiblePosition = 0
        UltraGridColumn16.Hidden = True
        UltraGridColumn16.TabStop = False
        UltraGridColumn16.Width = 42
        UltraGridColumn17.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance29.BackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(255, Byte), Integer))
        resources.ApplyResources(Appearance29.FontData, "Appearance29.FontData")
        resources.ApplyResources(Appearance29, "Appearance29")
        Appearance29.ForceApplyResources = "FontData|"
        UltraGridColumn17.Header.Appearance = Appearance29
        resources.ApplyResources(UltraGridColumn17.Header, "UltraGridColumn17.Header")
        UltraGridColumn17.Header.VisiblePosition = 1
        UltraGridColumn17.Hidden = True
        UltraGridColumn17.TabStop = False
        UltraGridColumn17.Width = 129
        UltraGridColumn17.ForceApplyResources = "Header"
        UltraGridColumn18.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance30.BackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(255, Byte), Integer))
        resources.ApplyResources(Appearance30.FontData, "Appearance30.FontData")
        resources.ApplyResources(Appearance30, "Appearance30")
        Appearance30.ForceApplyResources = "FontData|"
        UltraGridColumn18.Header.Appearance = Appearance30
        resources.ApplyResources(UltraGridColumn18.Header, "UltraGridColumn18.Header")
        UltraGridColumn18.Header.VisiblePosition = 2
        UltraGridColumn18.TabStop = False
        UltraGridColumn18.Width = 95
        UltraGridColumn18.ForceApplyResources = "Header"
        UltraGridColumn19.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance31.BackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(255, Byte), Integer))
        resources.ApplyResources(Appearance31.FontData, "Appearance31.FontData")
        resources.ApplyResources(Appearance31, "Appearance31")
        Appearance31.ForceApplyResources = "FontData|"
        UltraGridColumn19.Header.Appearance = Appearance31
        resources.ApplyResources(UltraGridColumn19.Header, "UltraGridColumn19.Header")
        UltraGridColumn19.Header.VisiblePosition = 3
        UltraGridColumn19.Hidden = True
        UltraGridColumn19.TabStop = False
        UltraGridColumn19.ForceApplyResources = "Header"
        UltraGridColumn20.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance32.BackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(255, Byte), Integer))
        resources.ApplyResources(Appearance32.FontData, "Appearance32.FontData")
        resources.ApplyResources(Appearance32, "Appearance32")
        Appearance32.ForceApplyResources = "FontData|"
        UltraGridColumn20.Header.Appearance = Appearance32
        resources.ApplyResources(UltraGridColumn20.Header, "UltraGridColumn20.Header")
        UltraGridColumn20.Header.VisiblePosition = 4
        UltraGridColumn20.TabStop = False
        UltraGridColumn20.Width = 281
        UltraGridColumn20.ForceApplyResources = "Header"
        UltraGridColumn21.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance33.BackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(255, Byte), Integer))
        resources.ApplyResources(Appearance33.FontData, "Appearance33.FontData")
        resources.ApplyResources(Appearance33, "Appearance33")
        Appearance33.ForceApplyResources = "FontData|"
        UltraGridColumn21.Header.Appearance = Appearance33
        resources.ApplyResources(UltraGridColumn21.Header, "UltraGridColumn21.Header")
        UltraGridColumn21.Header.VisiblePosition = 5
        UltraGridColumn21.TabStop = False
        UltraGridColumn21.Width = 149
        UltraGridColumn21.ForceApplyResources = "Header"
        UltraGridColumn22.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance34.BackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(255, Byte), Integer))
        resources.ApplyResources(Appearance34.FontData, "Appearance34.FontData")
        resources.ApplyResources(Appearance34, "Appearance34")
        Appearance34.ForceApplyResources = "FontData|"
        UltraGridColumn22.Header.Appearance = Appearance34
        resources.ApplyResources(UltraGridColumn22.Header, "UltraGridColumn22.Header")
        UltraGridColumn22.Header.VisiblePosition = 6
        UltraGridColumn22.TabStop = False
        UltraGridColumn22.Width = 88
        UltraGridColumn22.ForceApplyResources = "Header"
        Appearance35.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
        resources.ApplyResources(Appearance35, "Appearance35")
        resources.ApplyResources(Appearance35.FontData, "Appearance35.FontData")
        Appearance35.ForceApplyResources = "FontData|"
        UltraGridColumn23.CellAppearance = Appearance35
        resources.ApplyResources(UltraGridColumn23, "UltraGridColumn23")
        Appearance36.BackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(255, Byte), Integer))
        resources.ApplyResources(Appearance36, "Appearance36")
        resources.ApplyResources(Appearance36.FontData, "Appearance36.FontData")
        Appearance36.ForceApplyResources = "FontData|"
        UltraGridColumn23.Header.Appearance = Appearance36
        resources.ApplyResources(UltraGridColumn23.Header, "UltraGridColumn23.Header")
        UltraGridColumn23.Header.VisiblePosition = 9
        UltraGridColumn23.ForceApplyResources = "|Header"
        Appearance37.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
        resources.ApplyResources(Appearance37, "Appearance37")
        resources.ApplyResources(Appearance37.FontData, "Appearance37.FontData")
        Appearance37.ForceApplyResources = "FontData|"
        UltraGridColumn24.CellAppearance = Appearance37
        resources.ApplyResources(Appearance38, "Appearance38")
        resources.ApplyResources(Appearance38.FontData, "Appearance38.FontData")
        Appearance38.ForceApplyResources = "FontData|"
        UltraGridColumn24.Header.Appearance = Appearance38
        resources.ApplyResources(UltraGridColumn24.Header, "UltraGridColumn24.Header")
        UltraGridColumn24.Header.VisiblePosition = 8
        UltraGridColumn24.TabStop = False
        UltraGridColumn24.ForceApplyResources = "Header"
        UltraGridColumn25.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance39, "Appearance39")
        resources.ApplyResources(Appearance39.FontData, "Appearance39.FontData")
        Appearance39.ForceApplyResources = "FontData|"
        UltraGridColumn25.CellAppearance = Appearance39
        resources.ApplyResources(UltraGridColumn25, "UltraGridColumn25")
        Appearance40.BackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(255, Byte), Integer))
        resources.ApplyResources(Appearance40, "Appearance40")
        resources.ApplyResources(Appearance40.FontData, "Appearance40.FontData")
        Appearance40.ForceApplyResources = "FontData|"
        UltraGridColumn25.Header.Appearance = Appearance40
        resources.ApplyResources(UltraGridColumn25.Header, "UltraGridColumn25.Header")
        UltraGridColumn25.Header.VisiblePosition = 7
        UltraGridColumn25.TabStop = False
        UltraGridColumn25.ForceApplyResources = "|Header"
        Appearance41.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
        resources.ApplyResources(Appearance41, "Appearance41")
        resources.ApplyResources(Appearance41.FontData, "Appearance41.FontData")
        Appearance41.ForceApplyResources = "FontData|"
        UltraGridColumn26.CellAppearance = Appearance41
        resources.ApplyResources(UltraGridColumn26, "UltraGridColumn26")
        resources.ApplyResources(Appearance42, "Appearance42")
        resources.ApplyResources(Appearance42.FontData, "Appearance42.FontData")
        Appearance42.ForceApplyResources = "FontData|"
        UltraGridColumn26.Header.Appearance = Appearance42
        resources.ApplyResources(UltraGridColumn26.Header, "UltraGridColumn26.Header")
        UltraGridColumn26.Header.VisiblePosition = 10
        UltraGridColumn26.Width = 103
        UltraGridColumn26.ForceApplyResources = "|Header"
        UltraGridBand2.Columns.AddRange(New Object() {UltraGridColumn16, UltraGridColumn17, UltraGridColumn18, UltraGridColumn19, UltraGridColumn20, UltraGridColumn21, UltraGridColumn22, UltraGridColumn23, UltraGridColumn24, UltraGridColumn25, UltraGridColumn26})
        Appearance43.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        resources.ApplyResources(Appearance43, "Appearance43")
        resources.ApplyResources(Appearance43.FontData, "Appearance43.FontData")
        Appearance43.ForceApplyResources = "FontData|"
        UltraGridBand2.Header.Appearance = Appearance43
        UltraGridBand2.Header.Caption = resources.GetString("resource.Caption")
        UltraGridBand2.Header.Enabled = False
        UltraGridBand2.HeaderVisible = True
        UltraGridBand2.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand2)
        Me.grdResult.DisplayLayout.InterBandSpacing = 10
        Appearance22.BackColor = System.Drawing.Color.Transparent
        resources.ApplyResources(Appearance22.FontData, "Appearance22.FontData")
        resources.ApplyResources(Appearance22, "Appearance22")
        Appearance22.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.CardAreaAppearance = Appearance22
        Appearance23.BackColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance23.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Appearance23.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance23.ForeColor = System.Drawing.Color.Black
        resources.ApplyResources(Appearance23, "Appearance23")
        Appearance23.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        resources.ApplyResources(Appearance23.FontData, "Appearance23.FontData")
        Appearance23.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.HeaderAppearance = Appearance23
        Appearance24.BorderColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        resources.ApplyResources(Appearance24.FontData, "Appearance24.FontData")
        resources.ApplyResources(Appearance24, "Appearance24")
        Appearance24.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.RowAppearance = Appearance24
        Appearance25.BackColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance25.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Appearance25.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance25.FontData, "Appearance25.FontData")
        resources.ApplyResources(Appearance25, "Appearance25")
        Appearance25.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.RowSelectorAppearance = Appearance25
        Me.grdResult.DisplayLayout.Override.RowSelectorWidth = 12
        Me.grdResult.DisplayLayout.Override.RowSpacingBefore = 2
        Appearance26.BackColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Appearance26.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance26.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance26.ForeColor = System.Drawing.Color.Black
        resources.ApplyResources(Appearance26.FontData, "Appearance26.FontData")
        resources.ApplyResources(Appearance26, "Appearance26")
        Appearance26.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.SelectedRowAppearance = Appearance26
        Me.grdResult.DisplayLayout.RowConnectorColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Me.grdResult.DisplayLayout.RowConnectorStyle = Infragistics.Win.UltraWinGrid.RowConnectorStyle.Solid
        resources.ApplyResources(Me.grdResult, "grdResult")
        Me.grdResult.Name = "grdResult"
        '
        'dsPos
        '
        UltraDataColumn1.DataType = GetType(System.Guid)
        UltraDataColumn8.DataType = GetType(Double)
        UltraDataColumn9.DataType = GetType(Boolean)
        UltraDataColumn10.DataType = GetType(Integer)
        UltraDataColumn11.DataType = GetType(Integer)
        UltraDataBand1.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3, UltraDataColumn4, UltraDataColumn5, UltraDataColumn6, UltraDataColumn7, UltraDataColumn8, UltraDataColumn9, UltraDataColumn10, UltraDataColumn11})
        Me.dsPos.Band.ChildBands.AddRange(New Object() {UltraDataBand1})
        UltraDataColumn17.DataType = GetType(Boolean)
        UltraDataColumn21.DataType = GetType(Boolean)
        UltraDataColumn22.DataType = GetType(Double)
        UltraDataColumn23.DataType = GetType(Boolean)
        UltraDataColumn24.DataType = GetType(Integer)
        Me.dsPos.Band.Columns.AddRange(New Object() {UltraDataColumn12, UltraDataColumn13, UltraDataColumn14, UltraDataColumn15, UltraDataColumn16, UltraDataColumn17, UltraDataColumn18, UltraDataColumn19, UltraDataColumn20, UltraDataColumn21, UltraDataColumn22, UltraDataColumn23, UltraDataColumn24})
        Me.dsPos.Band.Key = "pos"
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.btnLoad)
        Me.Panel1.Controls.Add(Me.cbxStatus)
        Me.Panel1.Controls.Add(Me.UltraLabel2)
        Me.Panel1.Controls.Add(Me.ucYrMon)
        Me.Panel1.Controls.Add(Me.UltraLabel1)
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Name = "Panel1"
        '
        'btnLoad
        '
        resources.ApplyResources(Me.btnLoad, "btnLoad")
        Me.btnLoad.Name = "btnLoad"
        '
        'cbxStatus
        '
        resources.ApplyResources(Me.cbxStatus, "cbxStatus")
        Me.cbxStatus.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        ValueListItem1.DataValue = ""
        resources.ApplyResources(ValueListItem1, "ValueListItem1")
        ValueListItem1.ForceApplyResources = ""
        ValueListItem2.DataValue = "U"
        resources.ApplyResources(ValueListItem2, "ValueListItem2")
        ValueListItem2.ForceApplyResources = ""
        ValueListItem3.DataValue = "F"
        resources.ApplyResources(ValueListItem3, "ValueListItem3")
        ValueListItem3.ForceApplyResources = ""
        Me.cbxStatus.Items.AddRange(New Infragistics.Win.ValueListItem() {ValueListItem1, ValueListItem2, ValueListItem3})
        Me.cbxStatus.Name = "cbxStatus"
        '
        'UltraLabel2
        '
        resources.ApplyResources(Appearance66, "Appearance66")
        resources.ApplyResources(Appearance66.FontData, "Appearance66.FontData")
        Appearance66.ForceApplyResources = "FontData|"
        Me.UltraLabel2.Appearance = Appearance66
        resources.ApplyResources(Me.UltraLabel2, "UltraLabel2")
        Me.UltraLabel2.Name = "UltraLabel2"
        '
        'ucYrMon
        '
        Me.ucYrMon.DataValue = New Date(2014, 1, 1, 0, 0, 0, 0)
        resources.ApplyResources(Me.ucYrMon, "ucYrMon")
        Me.ucYrMon.Month = 1
        Me.ucYrMon.Name = "ucYrMon"
        Me.ucYrMon.Year = 2014
        '
        'UltraLabel1
        '
        resources.ApplyResources(Appearance60, "Appearance60")
        resources.ApplyResources(Appearance60.FontData, "Appearance60.FontData")
        Appearance60.ForceApplyResources = "FontData|"
        Me.UltraLabel1.Appearance = Appearance60
        resources.ApplyResources(Me.UltraLabel1, "UltraLabel1")
        Me.UltraLabel1.Name = "UltraLabel1"
        '
        '_frm採購單價維護_Toolbars_Dock_Area_Left
        '
        Me._frm採購單價維護_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm採購單價維護_Toolbars_Dock_Area_Left.BackColor = System.Drawing.SystemColors.Control
        Me._frm採購單價維護_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._frm採購單價維護_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frm採購單價維護_Toolbars_Dock_Area_Left, "_frm採購單價維護_Toolbars_Dock_Area_Left")
        Me._frm採購單價維護_Toolbars_Dock_Area_Left.Name = "_frm採購單價維護_Toolbars_Dock_Area_Left"
        Me._frm採購單價維護_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frm採購單價維護_Toolbars_Dock_Area_Right
        '
        Me._frm採購單價維護_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm採購單價維護_Toolbars_Dock_Area_Right.BackColor = System.Drawing.SystemColors.Control
        Me._frm採購單價維護_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._frm採購單價維護_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frm採購單價維護_Toolbars_Dock_Area_Right, "_frm採購單價維護_Toolbars_Dock_Area_Right")
        Me._frm採購單價維護_Toolbars_Dock_Area_Right.Name = "_frm採購單價維護_Toolbars_Dock_Area_Right"
        Me._frm採購單價維護_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frm採購單價維護_Toolbars_Dock_Area_Top
        '
        Me._frm採購單價維護_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm採購單價維護_Toolbars_Dock_Area_Top.BackColor = System.Drawing.SystemColors.Control
        Me._frm採購單價維護_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._frm採購單價維護_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frm採購單價維護_Toolbars_Dock_Area_Top, "_frm採購單價維護_Toolbars_Dock_Area_Top")
        Me._frm採購單價維護_Toolbars_Dock_Area_Top.Name = "_frm採購單價維護_Toolbars_Dock_Area_Top"
        Me._frm採購單價維護_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frm採購單價維護_Toolbars_Dock_Area_Bottom
        '
        Me._frm採購單價維護_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm採購單價維護_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.SystemColors.Control
        Me._frm採購單價維護_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._frm採購單價維護_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frm採購單價維護_Toolbars_Dock_Area_Bottom, "_frm採購單價維護_Toolbars_Dock_Area_Bottom")
        Me._frm採購單價維護_Toolbars_Dock_Area_Bottom.Name = "_frm採購單價維護_Toolbars_Dock_Area_Bottom"
        Me._frm採購單價維護_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'bwLoad
        '
        '
        'frm採購單價維護
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.frm採購單價維護_Fill_Panel)
        Me.Controls.Add(Me._frm採購單價維護_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._frm採購單價維護_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._frm採購單價維護_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me._frm採購單價維護_Toolbars_Dock_Area_Top)
        Me.Name = "frm採購單價維護"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.frm採購單價維護_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.frm採購單價維護_Fill_Panel.ResumeLayout(False)
        CType(Me.grdResult, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsPos, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.cbxStatus, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents frm採購單價維護_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents _frm採購單價維護_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frm採購單價維護_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frm採購單價維護_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frm採購單價維護_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents ucYrMon As Clinic13.ucYearMonth
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents btnLoad As Infragistics.Win.Misc.UltraButton
    Friend WithEvents bwLoad As System.ComponentModel.BackgroundWorker
    Friend WithEvents dsPos As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents grdResult As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents cbxStatus As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
End Class
