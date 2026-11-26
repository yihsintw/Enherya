<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frm新客預約檢查
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("InqueryDate")
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("SourceName")
        Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ItemName")
        Dim UltraDataColumn4 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("EditorName")
        Dim UltraDataColumn5 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("CustName")
        Dim UltraDataColumn6 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ScheduleTime")
        Dim UltraDataColumn7 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("HasApt")
        Dim UltraDataColumn8 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("Checkout")
        Dim UltraDataColumn9 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("AppoitmentStartDateTime")
        Dim UltraDataColumn10 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("Assignee")
        Dim UltraDataColumn11 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("Comment")
        Dim UltraDataColumn12 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("CustID")
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm新客預約檢查))
        Dim Appearance30 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("CustDist", -1)
        Dim UltraGridColumn1 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("InqueryDate")
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn2 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("SourceName")
        Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance10 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn3 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ItemName")
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn4 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("EditorName")
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance18 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn5 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("CustName")
        Dim Appearance19 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance20 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn6 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ScheduleTime")
        Dim Appearance21 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance23 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn7 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("HasApt")
        Dim UltraGridColumn8 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Checkout")
        Dim UltraGridColumn9 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("AppoitmentStartDateTime")
        Dim Appearance24 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance26 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn10 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Assignee")
        Dim Appearance27 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance28 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn11 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Comment")
        Dim Appearance29 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance36 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn12 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("CustID", -1, Nothing, 0, Infragistics.Win.UltraWinGrid.SortIndicator.Descending, False)
        Dim Appearance37 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance38 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance39 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance40 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance41 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings1 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Count, Nothing, "CustName", 4, True, "CustDist", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "CustName", 4, True)
        Dim Appearance42 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance43 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance55 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance56 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance57 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance58 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance31 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand2 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("CustDist", -1)
        Dim UltraGridColumn13 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("InqueryDate")
        Dim UltraGridColumn14 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("SourceName")
        Dim UltraGridColumn15 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ItemName")
        Dim Appearance44 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance45 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn16 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("EditorName")
        Dim UltraGridColumn17 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("CustName")
        Dim UltraGridColumn18 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ScheduleTime")
        Dim UltraGridColumn19 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("HasApt")
        Dim UltraGridColumn20 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Checkout")
        Dim UltraGridColumn21 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("AppoitmentStartDateTime")
        Dim UltraGridColumn22 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Assignee")
        Dim UltraGridColumn23 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Comment")
        Dim UltraGridColumn24 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("CustID")
        Dim Appearance32 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance33 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance34 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance35 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ValueListItem1 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem8 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem9 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ValueListItem2 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem6 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem7 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ValueListItem3 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ValueListItem5 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ValueListItem4 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("匯入客戶來源")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("關閉")
        Dim ButtonTool5 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("刪除詢問統計表")
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("列印")
        Dim Appearance22 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool3 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("關閉")
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool4 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("新增詢問統計表")
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool6 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("刪除詢問統計表")
        Dim Appearance25 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool7 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("列印")
        Dim Appearance46 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.dsDist = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.frm匯入客戶來源_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        Me.Panel8 = New System.Windows.Forms.Panel()
        Me.Panel9 = New System.Windows.Forms.Panel()
        Me.grdInqueryDetail = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.grdDist = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.Panel10 = New System.Windows.Forms.Panel()
        Me.Panel11 = New System.Windows.Forms.Panel()
        Me.lblTitle = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel12 = New System.Windows.Forms.Panel()
        Me.btnLoad = New Infragistics.Win.Misc.UltraButton()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.cboCheckoutStatus = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.cboAptStatus = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.cboEmp = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel13 = New System.Windows.Forms.Panel()
        Me.cboItemName = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel4 = New Infragistics.Win.Misc.UltraLabel()
        Me.cboSource = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.lblSource = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel14 = New System.Windows.Forms.Panel()
        Me.Panel15 = New System.Windows.Forms.Panel()
        Me.ucYM1 = New Clinic13.ucYearMonth()
        Me.UltraLabel5 = New Infragistics.Win.Misc.UltraLabel()
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.bwInitLoad = New System.ComponentModel.BackgroundWorker()
        Me.bwLoad = New System.ComponentModel.BackgroundWorker()
        Me.bwInitialInquery = New System.ComponentModel.BackgroundWorker()
        Me.bwUpdateComment = New System.ComponentModel.BackgroundWorker()
        CType(Me.dsDist, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.frm匯入客戶來源_Fill_Panel.ClientArea.SuspendLayout()
        Me.frm匯入客戶來源_Fill_Panel.SuspendLayout()
        Me.Panel8.SuspendLayout()
        Me.Panel9.SuspendLayout()
        CType(Me.grdInqueryDetail, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.grdDist, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel10.SuspendLayout()
        Me.Panel11.SuspendLayout()
        Me.Panel12.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.cboCheckoutStatus, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.cboAptStatus, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel4.SuspendLayout()
        CType(Me.cboEmp, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel13.SuspendLayout()
        CType(Me.cboItemName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cboSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel15.SuspendLayout()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dsDist
        '
        UltraDataColumn1.DataType = GetType(Date)
        UltraDataColumn7.DataType = GetType(Boolean)
        UltraDataColumn8.DataType = GetType(Boolean)
        Me.dsDist.Band.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3, UltraDataColumn4, UltraDataColumn5, UltraDataColumn6, UltraDataColumn7, UltraDataColumn8, UltraDataColumn9, UltraDataColumn10, UltraDataColumn11, UltraDataColumn12})
        Me.dsDist.Band.Key = "CustDist"
        '
        'frm匯入客戶來源_Fill_Panel
        '
        '
        'frm匯入客戶來源_Fill_Panel.ClientArea
        '
        Me.frm匯入客戶來源_Fill_Panel.ClientArea.Controls.Add(Me.Panel8)
        Me.frm匯入客戶來源_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        resources.ApplyResources(Me.frm匯入客戶來源_Fill_Panel, "frm匯入客戶來源_Fill_Panel")
        Me.frm匯入客戶來源_Fill_Panel.Name = "frm匯入客戶來源_Fill_Panel"
        '
        'Panel8
        '
        Me.Panel8.Controls.Add(Me.Panel9)
        Me.Panel8.Controls.Add(Me.Panel10)
        Me.Panel8.Controls.Add(Me.Panel12)
        resources.ApplyResources(Me.Panel8, "Panel8")
        Me.Panel8.Name = "Panel8"
        '
        'Panel9
        '
        Me.Panel9.Controls.Add(Me.grdInqueryDetail)
        Me.Panel9.Controls.Add(Me.grdDist)
        resources.ApplyResources(Me.Panel9, "Panel9")
        Me.Panel9.Name = "Panel9"
        '
        'grdInqueryDetail
        '
        Me.grdInqueryDetail.DataSource = Me.dsDist
        Appearance30.BackColor = System.Drawing.Color.White
        resources.ApplyResources(Appearance30, "Appearance30")
        resources.ApplyResources(Appearance30.FontData, "Appearance30.FontData")
        Appearance30.ForceApplyResources = "|FontData"
        Me.grdInqueryDetail.DisplayLayout.Appearance = Appearance30
        UltraGridColumn1.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance5, "Appearance5")
        resources.ApplyResources(Appearance5.FontData, "Appearance5.FontData")
        Appearance5.ForceApplyResources = "FontData|"
        UltraGridColumn1.CellAppearance = Appearance5
        resources.ApplyResources(Appearance7, "Appearance7")
        resources.ApplyResources(Appearance7.FontData, "Appearance7.FontData")
        Appearance7.ForceApplyResources = "FontData|"
        UltraGridColumn1.Header.Appearance = Appearance7
        resources.ApplyResources(UltraGridColumn1.Header, "UltraGridColumn1.Header")
        UltraGridColumn1.Header.VisiblePosition = 0
        UltraGridColumn1.Width = 134
        UltraGridColumn1.ForceApplyResources = "Header"
        UltraGridColumn2.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance9, "Appearance9")
        resources.ApplyResources(Appearance9.FontData, "Appearance9.FontData")
        Appearance9.ForceApplyResources = "FontData|"
        UltraGridColumn2.CellAppearance = Appearance9
        resources.ApplyResources(Appearance10, "Appearance10")
        resources.ApplyResources(Appearance10.FontData, "Appearance10.FontData")
        Appearance10.ForceApplyResources = "FontData|"
        UltraGridColumn2.Header.Appearance = Appearance10
        resources.ApplyResources(UltraGridColumn2.Header, "UltraGridColumn2.Header")
        UltraGridColumn2.Header.VisiblePosition = 3
        UltraGridColumn2.Width = 136
        UltraGridColumn2.ForceApplyResources = "Header"
        UltraGridColumn3.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance14, "Appearance14")
        resources.ApplyResources(Appearance14.FontData, "Appearance14.FontData")
        Appearance14.ForceApplyResources = "FontData|"
        UltraGridColumn3.CellAppearance = Appearance14
        resources.ApplyResources(Appearance15, "Appearance15")
        resources.ApplyResources(Appearance15.FontData, "Appearance15.FontData")
        Appearance15.ForceApplyResources = "FontData|"
        UltraGridColumn3.Header.Appearance = Appearance15
        resources.ApplyResources(UltraGridColumn3.Header, "UltraGridColumn3.Header")
        UltraGridColumn3.Header.VisiblePosition = 4
        UltraGridColumn3.Width = 174
        UltraGridColumn3.ForceApplyResources = "Header"
        UltraGridColumn4.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance17, "Appearance17")
        resources.ApplyResources(Appearance17.FontData, "Appearance17.FontData")
        Appearance17.ForceApplyResources = "FontData|"
        UltraGridColumn4.CellAppearance = Appearance17
        resources.ApplyResources(Appearance18, "Appearance18")
        resources.ApplyResources(Appearance18.FontData, "Appearance18.FontData")
        Appearance18.ForceApplyResources = "FontData|"
        UltraGridColumn4.Header.Appearance = Appearance18
        resources.ApplyResources(UltraGridColumn4.Header, "UltraGridColumn4.Header")
        UltraGridColumn4.Header.VisiblePosition = 10
        UltraGridColumn4.Width = 122
        UltraGridColumn4.ForceApplyResources = "Header"
        UltraGridColumn5.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance19, "Appearance19")
        resources.ApplyResources(Appearance19.FontData, "Appearance19.FontData")
        Appearance19.ForceApplyResources = "FontData|"
        UltraGridColumn5.CellAppearance = Appearance19
        resources.ApplyResources(Appearance20, "Appearance20")
        resources.ApplyResources(Appearance20.FontData, "Appearance20.FontData")
        Appearance20.ForceApplyResources = "FontData|"
        UltraGridColumn5.Header.Appearance = Appearance20
        resources.ApplyResources(UltraGridColumn5.Header, "UltraGridColumn5.Header")
        UltraGridColumn5.Header.VisiblePosition = 1
        UltraGridColumn5.Width = 113
        UltraGridColumn5.ForceApplyResources = "Header"
        UltraGridColumn6.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance21, "Appearance21")
        resources.ApplyResources(Appearance21.FontData, "Appearance21.FontData")
        Appearance21.ForceApplyResources = "FontData|"
        UltraGridColumn6.CellAppearance = Appearance21
        resources.ApplyResources(Appearance23, "Appearance23")
        resources.ApplyResources(Appearance23.FontData, "Appearance23.FontData")
        Appearance23.ForceApplyResources = "FontData|"
        UltraGridColumn6.Header.Appearance = Appearance23
        resources.ApplyResources(UltraGridColumn6.Header, "UltraGridColumn6.Header")
        UltraGridColumn6.Header.VisiblePosition = 5
        UltraGridColumn6.Width = 194
        UltraGridColumn6.ForceApplyResources = "Header"
        UltraGridColumn7.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn7.Header, "UltraGridColumn7.Header")
        UltraGridColumn7.Header.VisiblePosition = 6
        UltraGridColumn7.ForceApplyResources = "Header"
        UltraGridColumn8.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn8.Header, "UltraGridColumn8.Header")
        UltraGridColumn8.Header.VisiblePosition = 9
        UltraGridColumn8.ForceApplyResources = "Header"
        UltraGridColumn9.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance24, "Appearance24")
        resources.ApplyResources(Appearance24.FontData, "Appearance24.FontData")
        Appearance24.ForceApplyResources = "FontData|"
        UltraGridColumn9.CellAppearance = Appearance24
        resources.ApplyResources(Appearance26, "Appearance26")
        resources.ApplyResources(Appearance26.FontData, "Appearance26.FontData")
        Appearance26.ForceApplyResources = "FontData|"
        UltraGridColumn9.Header.Appearance = Appearance26
        resources.ApplyResources(UltraGridColumn9.Header, "UltraGridColumn9.Header")
        UltraGridColumn9.Header.VisiblePosition = 7
        UltraGridColumn9.Width = 208
        UltraGridColumn9.ForceApplyResources = "Header"
        UltraGridColumn10.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance27, "Appearance27")
        resources.ApplyResources(Appearance27.FontData, "Appearance27.FontData")
        Appearance27.ForceApplyResources = "FontData|"
        UltraGridColumn10.CellAppearance = Appearance27
        resources.ApplyResources(Appearance28, "Appearance28")
        resources.ApplyResources(Appearance28.FontData, "Appearance28.FontData")
        Appearance28.ForceApplyResources = "FontData|"
        UltraGridColumn10.Header.Appearance = Appearance28
        resources.ApplyResources(UltraGridColumn10.Header, "UltraGridColumn10.Header")
        UltraGridColumn10.Header.VisiblePosition = 8
        UltraGridColumn10.Width = 72
        UltraGridColumn10.ForceApplyResources = "Header"
        Appearance29.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
        resources.ApplyResources(Appearance29, "Appearance29")
        resources.ApplyResources(Appearance29.FontData, "Appearance29.FontData")
        Appearance29.ForceApplyResources = "FontData|"
        UltraGridColumn11.CellAppearance = Appearance29
        UltraGridColumn11.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.Edit
        resources.ApplyResources(Appearance36, "Appearance36")
        resources.ApplyResources(Appearance36.FontData, "Appearance36.FontData")
        Appearance36.ForceApplyResources = "FontData|"
        UltraGridColumn11.Header.Appearance = Appearance36
        resources.ApplyResources(UltraGridColumn11.Header, "UltraGridColumn11.Header")
        UltraGridColumn11.Header.VisiblePosition = 11
        UltraGridColumn11.Width = 274
        UltraGridColumn11.ForceApplyResources = "Header"
        UltraGridColumn12.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance37, "Appearance37")
        resources.ApplyResources(Appearance37.FontData, "Appearance37.FontData")
        Appearance37.ForceApplyResources = "FontData|"
        UltraGridColumn12.CellAppearance = Appearance37
        resources.ApplyResources(Appearance38, "Appearance38")
        resources.ApplyResources(Appearance38.FontData, "Appearance38.FontData")
        Appearance38.ForceApplyResources = "FontData|"
        UltraGridColumn12.Header.Appearance = Appearance38
        resources.ApplyResources(UltraGridColumn12.Header, "UltraGridColumn12.Header")
        UltraGridColumn12.Header.VisiblePosition = 2
        UltraGridColumn12.Width = 96
        UltraGridColumn12.ForceApplyResources = "Header"
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn1, UltraGridColumn2, UltraGridColumn3, UltraGridColumn4, UltraGridColumn5, UltraGridColumn6, UltraGridColumn7, UltraGridColumn8, UltraGridColumn9, UltraGridColumn10, UltraGridColumn11, UltraGridColumn12})
        resources.ApplyResources(Appearance39.FontData, "Appearance39.FontData")
        resources.ApplyResources(Appearance39, "Appearance39")
        Appearance39.ForceApplyResources = "FontData|"
        UltraGridBand1.Override.CellAppearance = Appearance39
        UltraGridBand1.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        resources.ApplyResources(Appearance40.FontData, "Appearance40.FontData")
        resources.ApplyResources(Appearance40, "Appearance40")
        Appearance40.ForceApplyResources = "FontData|"
        UltraGridBand1.Override.HeaderAppearance = Appearance40
        UltraGridBand1.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
        resources.ApplyResources(Appearance41.FontData, "Appearance41.FontData")
        resources.ApplyResources(Appearance41, "Appearance41")
        Appearance41.ForceApplyResources = "FontData|"
        UltraGridBand1.Override.SummaryFooterCaptionAppearance = Appearance41
        resources.ApplyResources(Appearance42.FontData, "Appearance42.FontData")
        resources.ApplyResources(Appearance42, "Appearance42")
        Appearance42.ForceApplyResources = "FontData|"
        SummarySettings1.Appearance = Appearance42
        SummarySettings1.DisplayFormat = "{0:#,##0}"
        resources.ApplyResources(Appearance43.FontData, "Appearance43.FontData")
        resources.ApplyResources(Appearance43, "Appearance43")
        Appearance43.ForceApplyResources = "FontData|"
        SummarySettings1.GroupBySummaryValueAppearance = Appearance43
        UltraGridBand1.Summaries.AddRange(New Infragistics.Win.UltraWinGrid.SummarySettings() {SummarySettings1})
        resources.ApplyResources(UltraGridBand1, "UltraGridBand1")
        Me.grdInqueryDetail.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Appearance55.BackColor = System.Drawing.Color.Transparent
        resources.ApplyResources(Appearance55, "Appearance55")
        resources.ApplyResources(Appearance55.FontData, "Appearance55.FontData")
        Appearance55.ForceApplyResources = "|FontData"
        Me.grdInqueryDetail.DisplayLayout.Override.CardAreaAppearance = Appearance55
        Appearance56.BackColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Appearance56.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(112, Byte), Integer), CType(CType(111, Byte), Integer), CType(CType(145, Byte), Integer))
        Appearance56.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance56.FontData, "Appearance56.FontData")
        Appearance56.ForeColor = System.Drawing.Color.White
        Appearance56.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        resources.ApplyResources(Appearance56, "Appearance56")
        Appearance56.ForceApplyResources = "FontData|"
        Me.grdInqueryDetail.DisplayLayout.Override.HeaderAppearance = Appearance56
        Appearance57.BackColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Appearance57.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(112, Byte), Integer), CType(CType(111, Byte), Integer), CType(CType(145, Byte), Integer))
        Appearance57.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance57, "Appearance57")
        resources.ApplyResources(Appearance57.FontData, "Appearance57.FontData")
        Appearance57.ForceApplyResources = "|FontData"
        Me.grdInqueryDetail.DisplayLayout.Override.RowSelectorAppearance = Appearance57
        Appearance58.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Appearance58.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance58.ForeColor = System.Drawing.Color.Black
        resources.ApplyResources(Appearance58, "Appearance58")
        resources.ApplyResources(Appearance58.FontData, "Appearance58.FontData")
        Appearance58.ForceApplyResources = "|FontData"
        Me.grdInqueryDetail.DisplayLayout.Override.SelectedRowAppearance = Appearance58
        resources.ApplyResources(Me.grdInqueryDetail, "grdInqueryDetail")
        Me.grdInqueryDetail.Name = "grdInqueryDetail"
        '
        'grdDist
        '
        Me.grdDist.DataSource = Me.dsDist
        Appearance31.BackColor = System.Drawing.Color.White
        resources.ApplyResources(Appearance31, "Appearance31")
        resources.ApplyResources(Appearance31.FontData, "Appearance31.FontData")
        Appearance31.ForceApplyResources = "|FontData"
        Me.grdDist.DisplayLayout.Appearance = Appearance31
        UltraGridColumn13.Header.VisiblePosition = 0
        UltraGridColumn14.Header.VisiblePosition = 1
        UltraGridColumn15.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance44, "Appearance44")
        Appearance44.ForceApplyResources = ""
        UltraGridColumn15.CellAppearance = Appearance44
        resources.ApplyResources(Appearance45, "Appearance45")
        Appearance45.ForceApplyResources = ""
        UltraGridColumn15.Header.Appearance = Appearance45
        resources.ApplyResources(UltraGridColumn15.Header, "UltraGridColumn15.Header")
        UltraGridColumn15.Header.VisiblePosition = 2
        UltraGridColumn15.Width = 280
        UltraGridColumn15.ForceApplyResources = "Header"
        UltraGridColumn16.Header.VisiblePosition = 3
        UltraGridColumn17.Header.VisiblePosition = 4
        UltraGridColumn18.Header.VisiblePosition = 5
        UltraGridColumn19.Header.VisiblePosition = 6
        UltraGridColumn20.Header.VisiblePosition = 7
        UltraGridColumn21.Header.VisiblePosition = 8
        UltraGridColumn22.Header.VisiblePosition = 9
        UltraGridColumn23.Header.VisiblePosition = 10
        UltraGridColumn24.Header.VisiblePosition = 11
        UltraGridBand2.Columns.AddRange(New Object() {UltraGridColumn13, UltraGridColumn14, UltraGridColumn15, UltraGridColumn16, UltraGridColumn17, UltraGridColumn18, UltraGridColumn19, UltraGridColumn20, UltraGridColumn21, UltraGridColumn22, UltraGridColumn23, UltraGridColumn24})
        UltraGridBand2.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.EditAndSelectText
        resources.ApplyResources(UltraGridBand2, "UltraGridBand2")
        Me.grdDist.DisplayLayout.BandsSerializer.Add(UltraGridBand2)
        Appearance32.BackColor = System.Drawing.Color.Transparent
        resources.ApplyResources(Appearance32, "Appearance32")
        resources.ApplyResources(Appearance32.FontData, "Appearance32.FontData")
        Appearance32.ForceApplyResources = "|FontData"
        Me.grdDist.DisplayLayout.Override.CardAreaAppearance = Appearance32
        Appearance33.BackColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Appearance33.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(112, Byte), Integer), CType(CType(111, Byte), Integer), CType(CType(145, Byte), Integer))
        Appearance33.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance33.FontData, "Appearance33.FontData")
        Appearance33.ForeColor = System.Drawing.Color.White
        Appearance33.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        resources.ApplyResources(Appearance33, "Appearance33")
        Appearance33.ForceApplyResources = "FontData|"
        Me.grdDist.DisplayLayout.Override.HeaderAppearance = Appearance33
        Appearance34.BackColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Appearance34.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(112, Byte), Integer), CType(CType(111, Byte), Integer), CType(CType(145, Byte), Integer))
        Appearance34.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance34, "Appearance34")
        resources.ApplyResources(Appearance34.FontData, "Appearance34.FontData")
        Appearance34.ForceApplyResources = "|FontData"
        Me.grdDist.DisplayLayout.Override.RowSelectorAppearance = Appearance34
        Appearance35.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Appearance35.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance35.ForeColor = System.Drawing.Color.Black
        resources.ApplyResources(Appearance35, "Appearance35")
        resources.ApplyResources(Appearance35.FontData, "Appearance35.FontData")
        Appearance35.ForceApplyResources = "|FontData"
        Me.grdDist.DisplayLayout.Override.SelectedRowAppearance = Appearance35
        resources.ApplyResources(Me.grdDist, "grdDist")
        Me.grdDist.Name = "grdDist"
        '
        'Panel10
        '
        Me.Panel10.Controls.Add(Me.Panel11)
        resources.ApplyResources(Me.Panel10, "Panel10")
        Me.Panel10.Name = "Panel10"
        '
        'Panel11
        '
        Me.Panel11.Controls.Add(Me.lblTitle)
        resources.ApplyResources(Me.Panel11, "Panel11")
        Me.Panel11.Name = "Panel11"
        '
        'lblTitle
        '
        resources.ApplyResources(Appearance8, "Appearance8")
        resources.ApplyResources(Appearance8.FontData, "Appearance8.FontData")
        Appearance8.ForceApplyResources = "|FontData"
        Me.lblTitle.Appearance = Appearance8
        resources.ApplyResources(Me.lblTitle, "lblTitle")
        Me.lblTitle.Name = "lblTitle"
        '
        'Panel12
        '
        Me.Panel12.Controls.Add(Me.btnLoad)
        Me.Panel12.Controls.Add(Me.Panel2)
        Me.Panel12.Controls.Add(Me.Panel1)
        Me.Panel12.Controls.Add(Me.Panel4)
        Me.Panel12.Controls.Add(Me.Panel13)
        Me.Panel12.Controls.Add(Me.Panel14)
        Me.Panel12.Controls.Add(Me.Panel15)
        resources.ApplyResources(Me.Panel12, "Panel12")
        Me.Panel12.Name = "Panel12"
        '
        'btnLoad
        '
        Appearance1.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(255, Byte), Integer))
        Appearance1.Image = CType(resources.GetObject("Appearance1.Image"), Object)
        resources.ApplyResources(Appearance1, "Appearance1")
        resources.ApplyResources(Appearance1.FontData, "Appearance1.FontData")
        Appearance1.ForceApplyResources = "|FontData"
        Me.btnLoad.Appearance = Appearance1
        resources.ApplyResources(Me.btnLoad, "btnLoad")
        Me.btnLoad.Name = "btnLoad"
        Me.btnLoad.UseOsThemes = Infragistics.Win.DefaultableBoolean.[False]
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.cboCheckoutStatus)
        Me.Panel2.Controls.Add(Me.UltraLabel3)
        resources.ApplyResources(Me.Panel2, "Panel2")
        Me.Panel2.Name = "Panel2"
        '
        'cboCheckoutStatus
        '
        resources.ApplyResources(Me.cboCheckoutStatus, "cboCheckoutStatus")
        Me.cboCheckoutStatus.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        ValueListItem1.CheckState = System.Windows.Forms.CheckState.Checked
        ValueListItem1.DataValue = "A"
        resources.ApplyResources(ValueListItem1, "ValueListItem1")
        ValueListItem1.ForceApplyResources = ""
        ValueListItem8.DataValue = "Y"
        resources.ApplyResources(ValueListItem8, "ValueListItem8")
        ValueListItem8.ForceApplyResources = ""
        ValueListItem9.DataValue = "N"
        resources.ApplyResources(ValueListItem9, "ValueListItem9")
        ValueListItem9.ForceApplyResources = ""
        Me.cboCheckoutStatus.Items.AddRange(New Infragistics.Win.ValueListItem() {ValueListItem1, ValueListItem8, ValueListItem9})
        Me.cboCheckoutStatus.Name = "cboCheckoutStatus"
        '
        'UltraLabel3
        '
        resources.ApplyResources(Appearance16, "Appearance16")
        resources.ApplyResources(Appearance16.FontData, "Appearance16.FontData")
        Appearance16.ForceApplyResources = "|FontData"
        Me.UltraLabel3.Appearance = Appearance16
        resources.ApplyResources(Me.UltraLabel3, "UltraLabel3")
        Me.UltraLabel3.Name = "UltraLabel3"
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.cboAptStatus)
        Me.Panel1.Controls.Add(Me.UltraLabel1)
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Name = "Panel1"
        '
        'cboAptStatus
        '
        resources.ApplyResources(Me.cboAptStatus, "cboAptStatus")
        Me.cboAptStatus.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        ValueListItem2.CheckState = System.Windows.Forms.CheckState.Checked
        ValueListItem2.DataValue = "A"
        resources.ApplyResources(ValueListItem2, "ValueListItem2")
        ValueListItem2.ForceApplyResources = ""
        ValueListItem6.DataValue = "Y"
        resources.ApplyResources(ValueListItem6, "ValueListItem6")
        ValueListItem6.ForceApplyResources = ""
        ValueListItem7.DataValue = "N"
        resources.ApplyResources(ValueListItem7, "ValueListItem7")
        ValueListItem7.ForceApplyResources = ""
        Me.cboAptStatus.Items.AddRange(New Infragistics.Win.ValueListItem() {ValueListItem2, ValueListItem6, ValueListItem7})
        Me.cboAptStatus.Name = "cboAptStatus"
        '
        'UltraLabel1
        '
        resources.ApplyResources(Appearance2, "Appearance2")
        resources.ApplyResources(Appearance2.FontData, "Appearance2.FontData")
        Appearance2.ForceApplyResources = "|FontData"
        Me.UltraLabel1.Appearance = Appearance2
        resources.ApplyResources(Me.UltraLabel1, "UltraLabel1")
        Me.UltraLabel1.Name = "UltraLabel1"
        '
        'Panel4
        '
        Me.Panel4.Controls.Add(Me.cboEmp)
        Me.Panel4.Controls.Add(Me.UltraLabel2)
        resources.ApplyResources(Me.Panel4, "Panel4")
        Me.Panel4.Name = "Panel4"
        '
        'cboEmp
        '
        resources.ApplyResources(Me.cboEmp, "cboEmp")
        Me.cboEmp.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        ValueListItem3.CheckState = System.Windows.Forms.CheckState.Checked
        ValueListItem3.DataValue = ""
        resources.ApplyResources(ValueListItem3, "ValueListItem3")
        ValueListItem3.ForceApplyResources = ""
        Me.cboEmp.Items.AddRange(New Infragistics.Win.ValueListItem() {ValueListItem3})
        Me.cboEmp.Name = "cboEmp"
        '
        'UltraLabel2
        '
        resources.ApplyResources(Appearance3, "Appearance3")
        resources.ApplyResources(Appearance3.FontData, "Appearance3.FontData")
        Appearance3.ForceApplyResources = "|FontData"
        Me.UltraLabel2.Appearance = Appearance3
        resources.ApplyResources(Me.UltraLabel2, "UltraLabel2")
        Me.UltraLabel2.Name = "UltraLabel2"
        '
        'Panel13
        '
        Me.Panel13.Controls.Add(Me.cboItemName)
        Me.Panel13.Controls.Add(Me.UltraLabel4)
        Me.Panel13.Controls.Add(Me.cboSource)
        Me.Panel13.Controls.Add(Me.lblSource)
        resources.ApplyResources(Me.Panel13, "Panel13")
        Me.Panel13.Name = "Panel13"
        '
        'cboItemName
        '
        resources.ApplyResources(Me.cboItemName, "cboItemName")
        Me.cboItemName.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        ValueListItem5.CheckState = System.Windows.Forms.CheckState.Checked
        ValueListItem5.DataValue = ""
        resources.ApplyResources(ValueListItem5, "ValueListItem5")
        ValueListItem5.ForceApplyResources = ""
        Me.cboItemName.Items.AddRange(New Infragistics.Win.ValueListItem() {ValueListItem5})
        Me.cboItemName.Name = "cboItemName"
        '
        'UltraLabel4
        '
        resources.ApplyResources(Appearance13, "Appearance13")
        resources.ApplyResources(Appearance13.FontData, "Appearance13.FontData")
        Appearance13.ForceApplyResources = "|FontData"
        Me.UltraLabel4.Appearance = Appearance13
        resources.ApplyResources(Me.UltraLabel4, "UltraLabel4")
        Me.UltraLabel4.Name = "UltraLabel4"
        '
        'cboSource
        '
        resources.ApplyResources(Me.cboSource, "cboSource")
        Me.cboSource.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        ValueListItem4.CheckState = System.Windows.Forms.CheckState.Checked
        ValueListItem4.DataValue = ""
        resources.ApplyResources(ValueListItem4, "ValueListItem4")
        ValueListItem4.ForceApplyResources = ""
        Me.cboSource.Items.AddRange(New Infragistics.Win.ValueListItem() {ValueListItem4})
        Me.cboSource.Name = "cboSource"
        '
        'lblSource
        '
        resources.ApplyResources(Appearance4, "Appearance4")
        resources.ApplyResources(Appearance4.FontData, "Appearance4.FontData")
        Appearance4.ForceApplyResources = "|FontData"
        Me.lblSource.Appearance = Appearance4
        resources.ApplyResources(Me.lblSource, "lblSource")
        Me.lblSource.Name = "lblSource"
        '
        'Panel14
        '
        resources.ApplyResources(Me.Panel14, "Panel14")
        Me.Panel14.Name = "Panel14"
        '
        'Panel15
        '
        Me.Panel15.Controls.Add(Me.ucYM1)
        Me.Panel15.Controls.Add(Me.UltraLabel5)
        resources.ApplyResources(Me.Panel15, "Panel15")
        Me.Panel15.Name = "Panel15"
        '
        'ucYM1
        '
        Me.ucYM1.DataValue = New Date(2018, 12, 1, 0, 0, 0, 0)
        resources.ApplyResources(Me.ucYM1, "ucYM1")
        Me.ucYM1.Month = 12
        Me.ucYM1.Name = "ucYM1"
        Me.ucYM1.Year = 2018
        '
        'UltraLabel5
        '
        resources.ApplyResources(Appearance6, "Appearance6")
        resources.ApplyResources(Appearance6.FontData, "Appearance6.FontData")
        Appearance6.ForceApplyResources = "|FontData"
        Me.UltraLabel5.Appearance = Appearance6
        resources.ApplyResources(Me.UltraLabel5, "UltraLabel5")
        Me.UltraLabel5.Name = "UltraLabel5"
        '
        '_frm匯入客戶來源_Toolbars_Dock_Area_Left
        '
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Left.BackColor = System.Drawing.SystemColors.Control
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frm匯入客戶來源_Toolbars_Dock_Area_Left, "_frm匯入客戶來源_Toolbars_Dock_Area_Left")
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Left.Name = "_frm匯入客戶來源_Toolbars_Dock_Area_Left"
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'UltraToolbarsManager1
        '
        Me.UltraToolbarsManager1.DesignerFlags = 1
        Me.UltraToolbarsManager1.DockWithinContainer = Me
        Me.UltraToolbarsManager1.DockWithinContainerBaseType = GetType(System.Windows.Forms.Form)
        Me.UltraToolbarsManager1.ShowFullMenusDelay = 500
        UltraToolbar1.DockedColumn = 0
        UltraToolbar1.DockedRow = 0
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1, ButtonTool5, ButtonTool2})
        resources.ApplyResources(Appearance22.FontData, "Appearance22.FontData")
        resources.ApplyResources(Appearance22, "Appearance22")
        Appearance22.ForceApplyResources = "FontData|"
        UltraToolbar1.Settings.Appearance = Appearance22
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
        Appearance11.Image = CType(resources.GetObject("Appearance11.Image"), Object)
        resources.ApplyResources(Appearance11, "Appearance11")
        resources.ApplyResources(Appearance11.FontData, "Appearance11.FontData")
        Appearance11.ForceApplyResources = "|FontData"
        ButtonTool3.SharedPropsInternal.AppearancesSmall.Appearance = Appearance11
        resources.ApplyResources(ButtonTool3.SharedPropsInternal, "ButtonTool3.SharedPropsInternal")
        ButtonTool3.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool3.ForceApplyResources = "SharedPropsInternal"
        Appearance12.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Appearance12.Image = CType(resources.GetObject("Appearance12.Image"), Object)
        resources.ApplyResources(Appearance12, "Appearance12")
        resources.ApplyResources(Appearance12.FontData, "Appearance12.FontData")
        Appearance12.ForceApplyResources = "|FontData"
        ButtonTool4.SharedPropsInternal.AppearancesSmall.Appearance = Appearance12
        resources.ApplyResources(ButtonTool4.SharedPropsInternal, "ButtonTool4.SharedPropsInternal")
        ButtonTool4.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool4.ForceApplyResources = "SharedPropsInternal"
        Appearance25.Image = CType(resources.GetObject("Appearance25.Image"), Object)
        resources.ApplyResources(Appearance25.FontData, "Appearance25.FontData")
        resources.ApplyResources(Appearance25, "Appearance25")
        Appearance25.ForceApplyResources = "FontData|"
        ButtonTool6.SharedPropsInternal.AppearancesSmall.Appearance = Appearance25
        resources.ApplyResources(ButtonTool6.SharedPropsInternal, "ButtonTool6.SharedPropsInternal")
        ButtonTool6.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool6.SharedPropsInternal.Visible = False
        ButtonTool6.ForceApplyResources = "SharedPropsInternal"
        Appearance46.Image = CType(resources.GetObject("Appearance46.Image"), Object)
        resources.ApplyResources(Appearance46.FontData, "Appearance46.FontData")
        resources.ApplyResources(Appearance46, "Appearance46")
        Appearance46.ForceApplyResources = "FontData|"
        ButtonTool7.SharedPropsInternal.AppearancesSmall.Appearance = Appearance46
        resources.ApplyResources(ButtonTool7.SharedPropsInternal, "ButtonTool7.SharedPropsInternal")
        ButtonTool7.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool7.ForceApplyResources = "SharedPropsInternal"
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool3, ButtonTool4, ButtonTool6, ButtonTool7})
        '
        '_frm匯入客戶來源_Toolbars_Dock_Area_Right
        '
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Right.BackColor = System.Drawing.SystemColors.Control
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frm匯入客戶來源_Toolbars_Dock_Area_Right, "_frm匯入客戶來源_Toolbars_Dock_Area_Right")
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Right.Name = "_frm匯入客戶來源_Toolbars_Dock_Area_Right"
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frm匯入客戶來源_Toolbars_Dock_Area_Top
        '
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Top.BackColor = System.Drawing.SystemColors.Control
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frm匯入客戶來源_Toolbars_Dock_Area_Top, "_frm匯入客戶來源_Toolbars_Dock_Area_Top")
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Top.Name = "_frm匯入客戶來源_Toolbars_Dock_Area_Top"
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frm匯入客戶來源_Toolbars_Dock_Area_Bottom
        '
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.SystemColors.Control
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frm匯入客戶來源_Toolbars_Dock_Area_Bottom, "_frm匯入客戶來源_Toolbars_Dock_Area_Bottom")
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Bottom.Name = "_frm匯入客戶來源_Toolbars_Dock_Area_Bottom"
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'bwInitLoad
        '
        '
        'bwLoad
        '
        '
        'bwUpdateComment
        '
        '
        'frm新客預約檢查
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.frm匯入客戶來源_Fill_Panel)
        Me.Controls.Add(Me._frm匯入客戶來源_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._frm匯入客戶來源_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._frm匯入客戶來源_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me._frm匯入客戶來源_Toolbars_Dock_Area_Top)
        Me.KeyPreview = True
        Me.Name = "frm新客預約檢查"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.dsDist, System.ComponentModel.ISupportInitialize).EndInit()
        Me.frm匯入客戶來源_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.frm匯入客戶來源_Fill_Panel.ResumeLayout(False)
        Me.Panel8.ResumeLayout(False)
        Me.Panel9.ResumeLayout(False)
        CType(Me.grdInqueryDetail, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.grdDist, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel10.ResumeLayout(False)
        Me.Panel11.ResumeLayout(False)
        Me.Panel12.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        CType(Me.cboCheckoutStatus, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        CType(Me.cboAptStatus, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel4.ResumeLayout(False)
        CType(Me.cboEmp, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel13.ResumeLayout(False)
        CType(Me.cboItemName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cboSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel15.ResumeLayout(False)
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents frm匯入客戶來源_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents _frm匯入客戶來源_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frm匯入客戶來源_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frm匯入客戶來源_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frm匯入客戶來源_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents bwInitLoad As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwLoad As System.ComponentModel.BackgroundWorker
    Friend WithEvents dsDist As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents lblTotalCount As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents bwInitialInquery As System.ComponentModel.BackgroundWorker
    Friend WithEvents Panel8 As Panel
    Friend WithEvents Panel9 As Panel
    Friend WithEvents grdDist As UltraGrid
    Friend WithEvents Panel10 As Panel
    Friend WithEvents Panel11 As Panel
    Friend WithEvents lblTitle As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel12 As Panel
    Friend WithEvents btnLoad As Infragistics.Win.Misc.UltraButton
    Friend WithEvents Panel13 As Panel
    Friend WithEvents cboItemName As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel4 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel14 As Panel
    Friend WithEvents Panel15 As Panel
    Friend WithEvents ucYM1 As ucYearMonth
    Friend WithEvents UltraLabel5 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents cboCheckoutStatus As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel3 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel1 As Panel
    Friend WithEvents cboAptStatus As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel4 As Panel
    Friend WithEvents cboEmp As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents cboSource As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents lblSource As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents grdInqueryDetail As UltraGrid
    Friend WithEvents bwUpdateComment As System.ComponentModel.BackgroundWorker
End Class
