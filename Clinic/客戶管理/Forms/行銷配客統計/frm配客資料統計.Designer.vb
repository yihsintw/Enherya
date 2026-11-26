<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frm配客資料統計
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm配客資料統計))
        Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("NewCust", -1)
        Dim UltraGridColumn12 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ItemName")
        Dim Appearance62 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance63 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn13 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("InqueryCount")
        Dim Appearance64 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance65 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn14 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Taipei")
        Dim Appearance66 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance67 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn15 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Kaohsiung")
        Dim Appearance68 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance69 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn16 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Tainan")
        Dim Appearance70 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance71 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn17 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("DistCount")
        Dim Appearance72 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance73 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings1 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "Taipei", 2, True, "NewCust", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "Taipei", 2, True)
        Dim Appearance74 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance75 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings2 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "Kaohsiung", 3, True, "NewCust", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "Kaohsiung", 3, True)
        Dim Appearance76 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance77 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings3 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "Tainan", 4, True, "NewCust", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "Tainan", 4, True)
        Dim Appearance78 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance79 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings4 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "InqueryCount", 1, True, "NewCust", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "InqueryCount", 1, True)
        Dim Appearance80 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance81 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings5 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "DistCount", 5, True, "NewCust", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "DistCount", 5, True)
        Dim Appearance82 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance83 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance43 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance44 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance45 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance46 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn20 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ItemName")
        Dim UltraDataColumn21 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("InqueryCount")
        Dim UltraDataColumn22 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("Taipei")
        Dim UltraDataColumn23 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("Kaohsiung")
        Dim UltraDataColumn24 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("Tainan")
        Dim UltraDataColumn25 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("DistCount")
        Dim Appearance47 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance48 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ValueListItem2 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim Appearance49 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance50 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance19 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand2 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("NewCust", -1)
        Dim UltraGridColumn18 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("InqueryDate")
        Dim Appearance84 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance85 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn19 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("CustName")
        Dim Appearance86 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance87 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn20 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ItemName")
        Dim Appearance88 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance89 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn21 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ScheduleDate")
        Dim Appearance90 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance91 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn22 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("EditorName")
        Dim Appearance92 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance93 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings6 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Count, Nothing, "InqueryDate", 0, True, "NewCust", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "InqueryDate", 0, True)
        Dim Appearance94 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance95 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance23 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance24 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance26 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance27 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn26 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("InqueryDate")
        Dim UltraDataColumn27 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("CustName")
        Dim UltraDataColumn28 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ItemName")
        Dim UltraDataColumn29 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ScheduleDate")
        Dim UltraDataColumn30 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("EditorName")
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ValueListItem1 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraTab1 As Infragistics.Win.UltraWinTabControl.UltraTab = New Infragistics.Win.UltraWinTabControl.UltraTab()
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraTab2 As Infragistics.Win.UltraWinTabControl.UltraTab = New Infragistics.Win.UltraWinTabControl.UltraTab()
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn31 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("InqueryDate")
        Dim UltraDataColumn32 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("TotalCustomer")
        Dim UltraDataColumn33 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("EmpName")
        Dim UltraDataColumn34 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("CustName")
        Dim UltraDataColumn35 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("CompanyName")
        Dim UltraDataColumn36 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ScheduleDate")
        Dim UltraDataColumn37 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ScheduleHour")
        Dim UltraDataColumn38 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ScheduleTime")
        Dim UltraToolbar2 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("匯入客戶來源")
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
        Dim Appearance29 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.tabDist = New Infragistics.Win.UltraWinTabControl.UltraTabPageControl()
        Me.Panel7 = New System.Windows.Forms.Panel()
        Me.Panel6 = New System.Windows.Forms.Panel()
        Me.grdNewCust = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsCustDist = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.lblDate = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnLoad = New Infragistics.Win.Misc.UltraButton()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.cboEmp = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.pnlDaily = New System.Windows.Forms.Panel()
        Me.ucYM = New Clinic13.ucYearMonth()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraTabPageControl2 = New Infragistics.Win.UltraWinTabControl.UltraTabPageControl()
        Me.Panel8 = New System.Windows.Forms.Panel()
        Me.Panel9 = New System.Windows.Forms.Panel()
        Me.grdDetail = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsDetail = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.Panel10 = New System.Windows.Forms.Panel()
        Me.Panel11 = New System.Windows.Forms.Panel()
        Me.lblClinicLabel = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel12 = New System.Windows.Forms.Panel()
        Me.btnSearch = New Infragistics.Win.Misc.UltraButton()
        Me.Panel13 = New System.Windows.Forms.Panel()
        Me.cboItemName = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel4 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel14 = New System.Windows.Forms.Panel()
        Me.Panel15 = New System.Windows.Forms.Panel()
        Me.ucYM1 = New Clinic13.ucYearMonth()
        Me.UltraLabel5 = New Infragistics.Win.Misc.UltraLabel()
        Me.frm匯入客戶來源_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        Me.tabCtrl = New Infragistics.Win.UltraWinTabControl.UltraTabControl()
        Me.UltraTabSharedControlsPage1 = New Infragistics.Win.UltraWinTabControl.UltraTabSharedControlsPage()
        Me.dsInqueryDetail = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.dsDistDetail = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.bwInitLoad = New System.ComponentModel.BackgroundWorker()
        Me.bwLoad = New System.ComponentModel.BackgroundWorker()
        Me.bwUpdate = New System.ComponentModel.BackgroundWorker()
        Me.bwDeleteDailyInquery = New System.ComponentModel.BackgroundWorker()
        Me.bwInitialInquery = New System.ComponentModel.BackgroundWorker()
        Me.bwLoadDist = New System.ComponentModel.BackgroundWorker()
        Me.bwUpdateDist = New System.ComponentModel.BackgroundWorker()
        Me.bwLoad_1 = New System.ComponentModel.BackgroundWorker()
        Me.tabDist.SuspendLayout()
        Me.Panel7.SuspendLayout()
        Me.Panel6.SuspendLayout()
        CType(Me.grdNewCust, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsCustDist, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel3.SuspendLayout()
        Me.Panel5.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.Panel4.SuspendLayout()
        CType(Me.cboEmp, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlDaily.SuspendLayout()
        Me.UltraTabPageControl2.SuspendLayout()
        Me.Panel8.SuspendLayout()
        Me.Panel9.SuspendLayout()
        CType(Me.grdDetail, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsDetail, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel10.SuspendLayout()
        Me.Panel11.SuspendLayout()
        Me.Panel12.SuspendLayout()
        Me.Panel13.SuspendLayout()
        CType(Me.cboItemName, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel15.SuspendLayout()
        Me.frm匯入客戶來源_Fill_Panel.ClientArea.SuspendLayout()
        Me.frm匯入客戶來源_Fill_Panel.SuspendLayout()
        CType(Me.tabCtrl, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tabCtrl.SuspendLayout()
        CType(Me.dsInqueryDetail, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsDistDetail, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'tabDist
        '
        Me.tabDist.Controls.Add(Me.Panel7)
        resources.ApplyResources(Me.tabDist, "tabDist")
        Me.tabDist.Name = "tabDist"
        '
        'Panel7
        '
        Me.Panel7.Controls.Add(Me.Panel6)
        Me.Panel7.Controls.Add(Me.Panel3)
        Me.Panel7.Controls.Add(Me.Panel1)
        resources.ApplyResources(Me.Panel7, "Panel7")
        Me.Panel7.Name = "Panel7"
        '
        'Panel6
        '
        Me.Panel6.Controls.Add(Me.grdNewCust)
        resources.ApplyResources(Me.Panel6, "Panel6")
        Me.Panel6.Name = "Panel6"
        '
        'grdNewCust
        '
        Me.grdNewCust.DataSource = Me.dsCustDist
        Appearance7.BackColor = System.Drawing.Color.White
        resources.ApplyResources(Appearance7, "Appearance7")
        resources.ApplyResources(Appearance7.FontData, "Appearance7.FontData")
        Appearance7.ForceApplyResources = "|FontData"
        Me.grdNewCust.DisplayLayout.Appearance = Appearance7
        UltraGridColumn12.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance62, "Appearance62")
        Appearance62.ForceApplyResources = ""
        UltraGridColumn12.CellAppearance = Appearance62
        resources.ApplyResources(Appearance63, "Appearance63")
        Appearance63.ForceApplyResources = ""
        UltraGridColumn12.Header.Appearance = Appearance63
        resources.ApplyResources(UltraGridColumn12.Header, "UltraGridColumn12.Header")
        UltraGridColumn12.Header.VisiblePosition = 0
        UltraGridColumn12.Width = 207
        UltraGridColumn12.ForceApplyResources = "Header"
        UltraGridColumn13.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance64, "Appearance64")
        Appearance64.ForceApplyResources = ""
        UltraGridColumn13.CellAppearance = Appearance64
        resources.ApplyResources(Appearance65, "Appearance65")
        Appearance65.ForceApplyResources = ""
        UltraGridColumn13.Header.Appearance = Appearance65
        resources.ApplyResources(UltraGridColumn13.Header, "UltraGridColumn13.Header")
        UltraGridColumn13.Header.VisiblePosition = 1
        UltraGridColumn13.Width = 87
        UltraGridColumn13.ForceApplyResources = "Header"
        UltraGridColumn14.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance66, "Appearance66")
        Appearance66.ForceApplyResources = ""
        UltraGridColumn14.CellAppearance = Appearance66
        resources.ApplyResources(Appearance67, "Appearance67")
        Appearance67.ForceApplyResources = ""
        UltraGridColumn14.Header.Appearance = Appearance67
        resources.ApplyResources(UltraGridColumn14.Header, "UltraGridColumn14.Header")
        UltraGridColumn14.Header.VisiblePosition = 2
        UltraGridColumn14.Width = 112
        UltraGridColumn14.ForceApplyResources = "Header"
        UltraGridColumn15.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance68, "Appearance68")
        Appearance68.ForceApplyResources = ""
        UltraGridColumn15.CellAppearance = Appearance68
        resources.ApplyResources(Appearance69, "Appearance69")
        Appearance69.ForceApplyResources = ""
        UltraGridColumn15.Header.Appearance = Appearance69
        resources.ApplyResources(UltraGridColumn15.Header, "UltraGridColumn15.Header")
        UltraGridColumn15.Header.VisiblePosition = 3
        UltraGridColumn15.Width = 105
        UltraGridColumn15.ForceApplyResources = "Header"
        UltraGridColumn16.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance70, "Appearance70")
        Appearance70.ForceApplyResources = ""
        UltraGridColumn16.CellAppearance = Appearance70
        resources.ApplyResources(Appearance71, "Appearance71")
        Appearance71.ForceApplyResources = ""
        UltraGridColumn16.Header.Appearance = Appearance71
        resources.ApplyResources(UltraGridColumn16.Header, "UltraGridColumn16.Header")
        UltraGridColumn16.Header.VisiblePosition = 4
        UltraGridColumn16.Width = 111
        UltraGridColumn16.ForceApplyResources = "Header"
        UltraGridColumn17.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance72, "Appearance72")
        Appearance72.ForceApplyResources = ""
        UltraGridColumn17.CellAppearance = Appearance72
        resources.ApplyResources(Appearance73, "Appearance73")
        Appearance73.ForceApplyResources = ""
        UltraGridColumn17.Header.Appearance = Appearance73
        resources.ApplyResources(UltraGridColumn17.Header, "UltraGridColumn17.Header")
        UltraGridColumn17.Header.VisiblePosition = 5
        UltraGridColumn17.Width = 108
        UltraGridColumn17.ForceApplyResources = "Header"
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn12, UltraGridColumn13, UltraGridColumn14, UltraGridColumn15, UltraGridColumn16, UltraGridColumn17})
        UltraGridBand1.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.EditAndSelectText
        resources.ApplyResources(Appearance74, "Appearance74")
        Appearance74.ForceApplyResources = ""
        SummarySettings1.Appearance = Appearance74
        SummarySettings1.DisplayFormat = "{0:#,##0}"
        SummarySettings1.GroupBySummaryValueAppearance = Appearance75
        resources.ApplyResources(Appearance76, "Appearance76")
        Appearance76.ForceApplyResources = ""
        SummarySettings2.Appearance = Appearance76
        SummarySettings2.DisplayFormat = "{0:#,##0}"
        SummarySettings2.GroupBySummaryValueAppearance = Appearance77
        resources.ApplyResources(Appearance78, "Appearance78")
        Appearance78.ForceApplyResources = ""
        SummarySettings3.Appearance = Appearance78
        SummarySettings3.DisplayFormat = "{0:#,##0}"
        SummarySettings3.GroupBySummaryValueAppearance = Appearance79
        resources.ApplyResources(Appearance80, "Appearance80")
        Appearance80.ForceApplyResources = ""
        SummarySettings4.Appearance = Appearance80
        SummarySettings4.DisplayFormat = "{0:#,##0}"
        SummarySettings4.GroupBySummaryValueAppearance = Appearance81
        resources.ApplyResources(Appearance82, "Appearance82")
        Appearance82.ForceApplyResources = ""
        SummarySettings5.Appearance = Appearance82
        SummarySettings5.DisplayFormat = "{0:#,##0}"
        SummarySettings5.GroupBySummaryValueAppearance = Appearance83
        UltraGridBand1.Summaries.AddRange(New Infragistics.Win.UltraWinGrid.SummarySettings() {SummarySettings1, SummarySettings2, SummarySettings3, SummarySettings4, SummarySettings5})
        resources.ApplyResources(UltraGridBand1, "UltraGridBand1")
        Me.grdNewCust.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Appearance43.BackColor = System.Drawing.Color.Transparent
        resources.ApplyResources(Appearance43, "Appearance43")
        resources.ApplyResources(Appearance43.FontData, "Appearance43.FontData")
        Appearance43.ForceApplyResources = "|FontData"
        Me.grdNewCust.DisplayLayout.Override.CardAreaAppearance = Appearance43
        Appearance44.BackColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Appearance44.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(112, Byte), Integer), CType(CType(111, Byte), Integer), CType(CType(145, Byte), Integer))
        Appearance44.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance44.FontData, "Appearance44.FontData")
        Appearance44.ForeColor = System.Drawing.Color.White
        Appearance44.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        resources.ApplyResources(Appearance44, "Appearance44")
        Appearance44.ForceApplyResources = "FontData|"
        Me.grdNewCust.DisplayLayout.Override.HeaderAppearance = Appearance44
        Appearance45.BackColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Appearance45.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(112, Byte), Integer), CType(CType(111, Byte), Integer), CType(CType(145, Byte), Integer))
        Appearance45.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance45, "Appearance45")
        resources.ApplyResources(Appearance45.FontData, "Appearance45.FontData")
        Appearance45.ForceApplyResources = "|FontData"
        Me.grdNewCust.DisplayLayout.Override.RowSelectorAppearance = Appearance45
        Appearance46.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Appearance46.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance46.ForeColor = System.Drawing.Color.Black
        resources.ApplyResources(Appearance46, "Appearance46")
        resources.ApplyResources(Appearance46.FontData, "Appearance46.FontData")
        Appearance46.ForceApplyResources = "|FontData"
        Me.grdNewCust.DisplayLayout.Override.SelectedRowAppearance = Appearance46
        resources.ApplyResources(Me.grdNewCust, "grdNewCust")
        Me.grdNewCust.Name = "grdNewCust"
        '
        'dsCustDist
        '
        UltraDataColumn21.DataType = GetType(Integer)
        UltraDataColumn22.DataType = GetType(Integer)
        UltraDataColumn23.DataType = GetType(Integer)
        UltraDataColumn24.DataType = GetType(Integer)
        UltraDataColumn25.DataType = GetType(Integer)
        Me.dsCustDist.Band.Columns.AddRange(New Object() {UltraDataColumn20, UltraDataColumn21, UltraDataColumn22, UltraDataColumn23, UltraDataColumn24, UltraDataColumn25})
        Me.dsCustDist.Band.Key = "NewCust"
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.Panel5)
        resources.ApplyResources(Me.Panel3, "Panel3")
        Me.Panel3.Name = "Panel3"
        '
        'Panel5
        '
        Me.Panel5.Controls.Add(Me.lblDate)
        resources.ApplyResources(Me.Panel5, "Panel5")
        Me.Panel5.Name = "Panel5"
        '
        'lblDate
        '
        resources.ApplyResources(Appearance47, "Appearance47")
        resources.ApplyResources(Appearance47.FontData, "Appearance47.FontData")
        Appearance47.ForceApplyResources = "|FontData"
        Me.lblDate.Appearance = Appearance47
        resources.ApplyResources(Me.lblDate, "lblDate")
        Me.lblDate.Name = "lblDate"
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.btnLoad)
        Me.Panel1.Controls.Add(Me.Panel4)
        Me.Panel1.Controls.Add(Me.Panel2)
        Me.Panel1.Controls.Add(Me.pnlDaily)
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Name = "Panel1"
        '
        'btnLoad
        '
        Appearance48.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(255, Byte), Integer))
        Appearance48.Image = CType(resources.GetObject("Appearance48.Image"), Object)
        resources.ApplyResources(Appearance48, "Appearance48")
        resources.ApplyResources(Appearance48.FontData, "Appearance48.FontData")
        Appearance48.ForceApplyResources = "|FontData"
        Me.btnLoad.Appearance = Appearance48
        resources.ApplyResources(Me.btnLoad, "btnLoad")
        Me.btnLoad.Name = "btnLoad"
        Me.btnLoad.UseOsThemes = Infragistics.Win.DefaultableBoolean.[False]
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
        ValueListItem2.CheckState = System.Windows.Forms.CheckState.Checked
        ValueListItem2.DataValue = ""
        resources.ApplyResources(ValueListItem2, "ValueListItem2")
        ValueListItem2.ForceApplyResources = ""
        Me.cboEmp.Items.AddRange(New Infragistics.Win.ValueListItem() {ValueListItem2})
        Me.cboEmp.Name = "cboEmp"
        '
        'UltraLabel2
        '
        resources.ApplyResources(Appearance49, "Appearance49")
        resources.ApplyResources(Appearance49.FontData, "Appearance49.FontData")
        Appearance49.ForceApplyResources = "|FontData"
        Me.UltraLabel2.Appearance = Appearance49
        resources.ApplyResources(Me.UltraLabel2, "UltraLabel2")
        Me.UltraLabel2.Name = "UltraLabel2"
        '
        'Panel2
        '
        resources.ApplyResources(Me.Panel2, "Panel2")
        Me.Panel2.Name = "Panel2"
        '
        'pnlDaily
        '
        Me.pnlDaily.Controls.Add(Me.ucYM)
        Me.pnlDaily.Controls.Add(Me.UltraLabel1)
        resources.ApplyResources(Me.pnlDaily, "pnlDaily")
        Me.pnlDaily.Name = "pnlDaily"
        '
        'ucYM
        '
        Me.ucYM.AllowNull = False
        resources.ApplyResources(Me.ucYM, "ucYM")

        Me.ucYM.Name = "ucYM"
        Me.ucYM.OpenFullPermission = False
        Me.ucYM.PermissionType = BeautyDAL.BaseUserControl.enuPermissionType.Limited
        Me.ucYM.SizeInPoints = 0!

        '
        'UltraLabel1
        '
        resources.ApplyResources(Appearance50, "Appearance50")
        Appearance50.ForceApplyResources = ""
        Me.UltraLabel1.Appearance = Appearance50
        resources.ApplyResources(Me.UltraLabel1, "UltraLabel1")
        Me.UltraLabel1.Name = "UltraLabel1"
        '
        'UltraTabPageControl2
        '
        Me.UltraTabPageControl2.Controls.Add(Me.Panel8)
        resources.ApplyResources(Me.UltraTabPageControl2, "UltraTabPageControl2")
        Me.UltraTabPageControl2.Name = "UltraTabPageControl2"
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
        Me.Panel9.Controls.Add(Me.grdDetail)
        resources.ApplyResources(Me.Panel9, "Panel9")
        Me.Panel9.Name = "Panel9"
        '
        'grdDetail
        '
        Me.grdDetail.DataSource = Me.dsDetail
        Appearance19.BackColor = System.Drawing.Color.White
        resources.ApplyResources(Appearance19, "Appearance19")
        resources.ApplyResources(Appearance19.FontData, "Appearance19.FontData")
        Appearance19.ForceApplyResources = "|FontData"
        Me.grdDetail.DisplayLayout.Appearance = Appearance19
        resources.ApplyResources(Appearance84, "Appearance84")
        Appearance84.ForceApplyResources = ""
        UltraGridColumn18.CellAppearance = Appearance84
        resources.ApplyResources(Appearance85, "Appearance85")
        Appearance85.ForceApplyResources = ""
        UltraGridColumn18.Header.Appearance = Appearance85
        resources.ApplyResources(UltraGridColumn18.Header, "UltraGridColumn18.Header")
        UltraGridColumn18.Header.VisiblePosition = 0
        UltraGridColumn18.Width = 153
        UltraGridColumn18.ForceApplyResources = "Header"
        resources.ApplyResources(Appearance86, "Appearance86")
        Appearance86.ForceApplyResources = ""
        UltraGridColumn19.CellAppearance = Appearance86
        resources.ApplyResources(Appearance87, "Appearance87")
        Appearance87.ForceApplyResources = ""
        UltraGridColumn19.Header.Appearance = Appearance87
        resources.ApplyResources(UltraGridColumn19.Header, "UltraGridColumn19.Header")
        UltraGridColumn19.Header.VisiblePosition = 1
        UltraGridColumn19.Width = 112
        UltraGridColumn19.ForceApplyResources = "Header"
        UltraGridColumn20.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance88, "Appearance88")
        Appearance88.ForceApplyResources = ""
        UltraGridColumn20.CellAppearance = Appearance88
        resources.ApplyResources(Appearance89, "Appearance89")
        Appearance89.ForceApplyResources = ""
        UltraGridColumn20.Header.Appearance = Appearance89
        resources.ApplyResources(UltraGridColumn20.Header, "UltraGridColumn20.Header")
        UltraGridColumn20.Header.VisiblePosition = 2
        UltraGridColumn20.Width = 280
        UltraGridColumn20.ForceApplyResources = "Header"
        UltraGridColumn21.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance90, "Appearance90")
        Appearance90.ForceApplyResources = ""
        UltraGridColumn21.CellAppearance = Appearance90
        resources.ApplyResources(Appearance91, "Appearance91")
        Appearance91.ForceApplyResources = ""
        UltraGridColumn21.Header.Appearance = Appearance91
        resources.ApplyResources(UltraGridColumn21.Header, "UltraGridColumn21.Header")
        UltraGridColumn21.Header.VisiblePosition = 3
        UltraGridColumn21.Width = 211
        UltraGridColumn21.ForceApplyResources = "Header"
        resources.ApplyResources(Appearance92, "Appearance92")
        Appearance92.ForceApplyResources = ""
        UltraGridColumn22.CellAppearance = Appearance92
        resources.ApplyResources(Appearance93, "Appearance93")
        Appearance93.ForceApplyResources = ""
        UltraGridColumn22.Header.Appearance = Appearance93
        resources.ApplyResources(UltraGridColumn22.Header, "UltraGridColumn22.Header")
        UltraGridColumn22.Header.VisiblePosition = 4
        UltraGridColumn22.ForceApplyResources = "Header"
        UltraGridBand2.Columns.AddRange(New Object() {UltraGridColumn18, UltraGridColumn19, UltraGridColumn20, UltraGridColumn21, UltraGridColumn22})
        UltraGridBand2.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.EditAndSelectText
        resources.ApplyResources(Appearance94, "Appearance94")
        Appearance94.ForceApplyResources = ""
        SummarySettings6.Appearance = Appearance94
        SummarySettings6.DisplayFormat = "{0:#,##0}"
        SummarySettings6.GroupBySummaryValueAppearance = Appearance95
        SummarySettings6.SummaryDisplayArea = Infragistics.Win.UltraWinGrid.SummaryDisplayAreas.Top
        UltraGridBand2.Summaries.AddRange(New Infragistics.Win.UltraWinGrid.SummarySettings() {SummarySettings6})
        resources.ApplyResources(UltraGridBand2, "UltraGridBand2")
        Me.grdDetail.DisplayLayout.BandsSerializer.Add(UltraGridBand2)
        Appearance23.BackColor = System.Drawing.Color.Transparent
        resources.ApplyResources(Appearance23, "Appearance23")
        resources.ApplyResources(Appearance23.FontData, "Appearance23.FontData")
        Appearance23.ForceApplyResources = "|FontData"
        Me.grdDetail.DisplayLayout.Override.CardAreaAppearance = Appearance23
        Appearance24.BackColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Appearance24.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(112, Byte), Integer), CType(CType(111, Byte), Integer), CType(CType(145, Byte), Integer))
        Appearance24.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance24.FontData, "Appearance24.FontData")
        Appearance24.ForeColor = System.Drawing.Color.White
        Appearance24.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        resources.ApplyResources(Appearance24, "Appearance24")
        Appearance24.ForceApplyResources = "FontData|"
        Me.grdDetail.DisplayLayout.Override.HeaderAppearance = Appearance24
        Appearance26.BackColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Appearance26.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(112, Byte), Integer), CType(CType(111, Byte), Integer), CType(CType(145, Byte), Integer))
        Appearance26.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance26, "Appearance26")
        resources.ApplyResources(Appearance26.FontData, "Appearance26.FontData")
        Appearance26.ForceApplyResources = "|FontData"
        Me.grdDetail.DisplayLayout.Override.RowSelectorAppearance = Appearance26
        Appearance27.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Appearance27.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance27.ForeColor = System.Drawing.Color.Black
        resources.ApplyResources(Appearance27, "Appearance27")
        resources.ApplyResources(Appearance27.FontData, "Appearance27.FontData")
        Appearance27.ForceApplyResources = "|FontData"
        Me.grdDetail.DisplayLayout.Override.SelectedRowAppearance = Appearance27
        resources.ApplyResources(Me.grdDetail, "grdDetail")
        Me.grdDetail.Name = "grdDetail"
        '
        'dsDetail
        '
        UltraDataColumn26.DataType = GetType(Date)
        UltraDataColumn29.DataType = GetType(Date)
        Me.dsDetail.Band.Columns.AddRange(New Object() {UltraDataColumn26, UltraDataColumn27, UltraDataColumn28, UltraDataColumn29, UltraDataColumn30})
        Me.dsDetail.Band.Key = "NewCust"
        '
        'Panel10
        '
        Me.Panel10.Controls.Add(Me.Panel11)
        resources.ApplyResources(Me.Panel10, "Panel10")
        Me.Panel10.Name = "Panel10"
        '
        'Panel11
        '
        Me.Panel11.Controls.Add(Me.lblClinicLabel)
        resources.ApplyResources(Me.Panel11, "Panel11")
        Me.Panel11.Name = "Panel11"
        '
        'lblClinicLabel
        '
        resources.ApplyResources(Appearance8, "Appearance8")
        resources.ApplyResources(Appearance8.FontData, "Appearance8.FontData")
        Appearance8.ForceApplyResources = "|FontData"
        Me.lblClinicLabel.Appearance = Appearance8
        resources.ApplyResources(Me.lblClinicLabel, "lblClinicLabel")
        Me.lblClinicLabel.Name = "lblClinicLabel"
        '
        'Panel12
        '
        Me.Panel12.Controls.Add(Me.btnSearch)
        Me.Panel12.Controls.Add(Me.Panel13)
        Me.Panel12.Controls.Add(Me.Panel14)
        Me.Panel12.Controls.Add(Me.Panel15)
        resources.ApplyResources(Me.Panel12, "Panel12")
        Me.Panel12.Name = "Panel12"
        '
        'btnSearch
        '
        Appearance1.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(255, Byte), Integer))
        Appearance1.Image = CType(resources.GetObject("Appearance1.Image"), Object)
        resources.ApplyResources(Appearance1, "Appearance1")
        resources.ApplyResources(Appearance1.FontData, "Appearance1.FontData")
        Appearance1.ForceApplyResources = "|FontData"
        Me.btnSearch.Appearance = Appearance1
        resources.ApplyResources(Me.btnSearch, "btnSearch")
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.UseOsThemes = Infragistics.Win.DefaultableBoolean.[False]
        '
        'Panel13
        '
        Me.Panel13.Controls.Add(Me.cboItemName)
        Me.Panel13.Controls.Add(Me.UltraLabel4)
        resources.ApplyResources(Me.Panel13, "Panel13")
        Me.Panel13.Name = "Panel13"
        '
        'cboItemName
        '
        resources.ApplyResources(Me.cboItemName, "cboItemName")
        Me.cboItemName.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        ValueListItem1.CheckState = System.Windows.Forms.CheckState.Checked
        ValueListItem1.DataValue = ""
        resources.ApplyResources(ValueListItem1, "ValueListItem1")
        ValueListItem1.ForceApplyResources = ""
        Me.cboItemName.Items.AddRange(New Infragistics.Win.ValueListItem() {ValueListItem1})
        Me.cboItemName.Name = "cboItemName"
        '
        'UltraLabel4
        '
        resources.ApplyResources(Appearance16, "Appearance16")
        resources.ApplyResources(Appearance16.FontData, "Appearance16.FontData")
        Appearance16.ForceApplyResources = "|FontData"
        Me.UltraLabel4.Appearance = Appearance16
        resources.ApplyResources(Me.UltraLabel4, "UltraLabel4")
        Me.UltraLabel4.Name = "UltraLabel4"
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
        Me.ucYM1.AllowNull = False
        resources.ApplyResources(Me.ucYM1, "ucYM1")

        Me.ucYM1.Name = "ucYM1"
        Me.ucYM1.OpenFullPermission = False
        Me.ucYM1.PermissionType = BeautyDAL.BaseUserControl.enuPermissionType.Limited
        Me.ucYM1.SizeInPoints = 0!

        '
        'UltraLabel5
        '
        resources.ApplyResources(Appearance6, "Appearance6")
        Appearance6.ForceApplyResources = ""
        Me.UltraLabel5.Appearance = Appearance6
        resources.ApplyResources(Me.UltraLabel5, "UltraLabel5")
        Me.UltraLabel5.Name = "UltraLabel5"
        '
        'frm匯入客戶來源_Fill_Panel
        '
        '
        'frm匯入客戶來源_Fill_Panel.ClientArea
        '
        Me.frm匯入客戶來源_Fill_Panel.ClientArea.Controls.Add(Me.tabCtrl)
        Me.frm匯入客戶來源_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        resources.ApplyResources(Me.frm匯入客戶來源_Fill_Panel, "frm匯入客戶來源_Fill_Panel")
        Me.frm匯入客戶來源_Fill_Panel.Name = "frm匯入客戶來源_Fill_Panel"
        '
        'tabCtrl
        '
        resources.ApplyResources(Appearance2.FontData, "Appearance2.FontData")
        resources.ApplyResources(Appearance2, "Appearance2")
        Appearance2.ForceApplyResources = "FontData|"
        Me.tabCtrl.Appearance = Appearance2
        Me.tabCtrl.Controls.Add(Me.UltraTabSharedControlsPage1)
        Me.tabCtrl.Controls.Add(Me.tabDist)
        Me.tabCtrl.Controls.Add(Me.UltraTabPageControl2)
        resources.ApplyResources(Me.tabCtrl, "tabCtrl")
        Me.tabCtrl.Name = "tabCtrl"
        Me.tabCtrl.SharedControlsPage = Me.UltraTabSharedControlsPage1
        Me.tabCtrl.TabButtonStyle = Infragistics.Win.UIElementButtonStyle.PopupSoft
        Appearance3.BackColor = System.Drawing.Color.DarkKhaki
        resources.ApplyResources(Appearance3.FontData, "Appearance3.FontData")
        resources.ApplyResources(Appearance3, "Appearance3")
        Appearance3.ForceApplyResources = "FontData|"
        Me.tabCtrl.TabHeaderAreaAppearance = Appearance3
        Appearance4.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        resources.ApplyResources(Appearance4.FontData, "Appearance4.FontData")
        resources.ApplyResources(Appearance4, "Appearance4")
        Appearance4.ForceApplyResources = "FontData|"
        UltraTab1.ActiveAppearance = Appearance4
        UltraTab1.Key = "EditorStat"
        UltraTab1.TabPage = Me.tabDist
        resources.ApplyResources(UltraTab1, "UltraTab1")
        UltraTab1.ForceApplyResources = ""
        Appearance5.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        resources.ApplyResources(Appearance5.FontData, "Appearance5.FontData")
        resources.ApplyResources(Appearance5, "Appearance5")
        Appearance5.ForceApplyResources = "FontData|"
        UltraTab2.ActiveAppearance = Appearance5
        UltraTab2.Key = "ClinicStat"
        UltraTab2.TabPage = Me.UltraTabPageControl2
        resources.ApplyResources(UltraTab2, "UltraTab2")
        UltraTab2.ForceApplyResources = ""
        Me.tabCtrl.Tabs.AddRange(New Infragistics.Win.UltraWinTabControl.UltraTab() {UltraTab1, UltraTab2})
        '
        'UltraTabSharedControlsPage1
        '
        resources.ApplyResources(Me.UltraTabSharedControlsPage1, "UltraTabSharedControlsPage1")
        Me.UltraTabSharedControlsPage1.Name = "UltraTabSharedControlsPage1"
        '
        'dsInqueryDetail
        '
        UltraDataColumn31.DataType = GetType(Date)
        UltraDataColumn32.DataType = GetType(Integer)
        Me.dsInqueryDetail.Band.Columns.AddRange(New Object() {UltraDataColumn31, UltraDataColumn32, UltraDataColumn33})
        Me.dsInqueryDetail.Band.Key = "Detail"
        '
        'dsDistDetail
        '
        UltraDataColumn36.DataType = GetType(Date)
        UltraDataColumn37.DataType = GetType(Integer)
        Me.dsDistDetail.Band.Columns.AddRange(New Object() {UltraDataColumn34, UltraDataColumn35, UltraDataColumn36, UltraDataColumn37, UltraDataColumn38})
        Me.dsDistDetail.Band.Key = "Dist"
        '
        'UltraToolbarsManager1
        '
        Me.UltraToolbarsManager1.DesignerFlags = 1
        Me.UltraToolbarsManager1.DockWithinContainer = Me
        Me.UltraToolbarsManager1.DockWithinContainerBaseType = GetType(System.Windows.Forms.Form)
        Me.UltraToolbarsManager1.ShowFullMenusDelay = 500
        UltraToolbar2.DockedColumn = 0
        UltraToolbar2.DockedRow = 0
        UltraToolbar2.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1, ButtonTool5, ButtonTool2})
        resources.ApplyResources(Appearance22.FontData, "Appearance22.FontData")
        resources.ApplyResources(Appearance22, "Appearance22")
        Appearance22.ForceApplyResources = "FontData|"
        UltraToolbar2.Settings.Appearance = Appearance22
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar2})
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
        Appearance29.Image = CType(resources.GetObject("Appearance29.Image"), Object)
        resources.ApplyResources(Appearance29.FontData, "Appearance29.FontData")
        resources.ApplyResources(Appearance29, "Appearance29")
        Appearance29.ForceApplyResources = "FontData|"
        ButtonTool7.SharedPropsInternal.AppearancesSmall.Appearance = Appearance29
        resources.ApplyResources(ButtonTool7.SharedPropsInternal, "ButtonTool7.SharedPropsInternal")
        ButtonTool7.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool7.ForceApplyResources = "SharedPropsInternal"
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool3, ButtonTool4, ButtonTool6, ButtonTool7})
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
        'bwUpdate
        '
        '
        'bwDeleteDailyInquery
        '
        '
        'bwInitialInquery
        '
        '
        'bwLoadDist
        '
        '
        'bwUpdateDist
        '
        '
        'bwLoad_1
        '
        '
        'frm配客資料統計
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.frm匯入客戶來源_Fill_Panel)
        Me.Controls.Add(Me._frm匯入客戶來源_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._frm匯入客戶來源_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._frm匯入客戶來源_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me._frm匯入客戶來源_Toolbars_Dock_Area_Top)
        Me.KeyPreview = True
        Me.Name = "frm配客資料統計"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.tabDist.ResumeLayout(False)
        Me.Panel7.ResumeLayout(False)
        Me.Panel6.ResumeLayout(False)
        CType(Me.grdNewCust, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsCustDist, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel3.ResumeLayout(False)
        Me.Panel5.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.Panel4.ResumeLayout(False)
        CType(Me.cboEmp, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlDaily.ResumeLayout(False)
        Me.UltraTabPageControl2.ResumeLayout(False)
        Me.Panel8.ResumeLayout(False)
        Me.Panel9.ResumeLayout(False)
        CType(Me.grdDetail, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsDetail, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel10.ResumeLayout(False)
        Me.Panel11.ResumeLayout(False)
        Me.Panel12.ResumeLayout(False)
        Me.Panel13.ResumeLayout(False)
        CType(Me.cboItemName, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel15.ResumeLayout(False)
        Me.frm匯入客戶來源_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.frm匯入客戶來源_Fill_Panel.ResumeLayout(False)
        CType(Me.tabCtrl, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tabCtrl.ResumeLayout(False)
        CType(Me.dsInqueryDetail, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsDistDetail, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents frm匯入客戶來源_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents _frm匯入客戶來源_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frm匯入客戶來源_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frm匯入客戶來源_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frm匯入客戶來源_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents bwInitLoad As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwLoad As System.ComponentModel.BackgroundWorker
    Friend WithEvents grdNewCust As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents dsCustDist As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents lblTotalCount As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents pnlDaily As Panel
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents btnLoad As Infragistics.Win.Misc.UltraButton
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Panel5 As Panel
    Friend WithEvents lblDate As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents bwUpdate As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwDeleteDailyInquery As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwInitialInquery As System.ComponentModel.BackgroundWorker
    Friend WithEvents Panel4 As Panel
    Friend WithEvents cboEmp As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel6 As Panel
    Friend WithEvents dsInqueryDetail As UltraDataSource
    Friend WithEvents dsDistDetail As UltraDataSource
    Friend WithEvents bwLoadDist As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwUpdateDist As System.ComponentModel.BackgroundWorker
    Friend WithEvents ucYM As ucYearMonth
    Friend WithEvents tabCtrl As Infragistics.Win.UltraWinTabControl.UltraTabControl
    Friend WithEvents UltraTabSharedControlsPage1 As Infragistics.Win.UltraWinTabControl.UltraTabSharedControlsPage
    Friend WithEvents tabDist As Infragistics.Win.UltraWinTabControl.UltraTabPageControl
    Friend WithEvents Panel7 As Panel
    Friend WithEvents UltraTabPageControl2 As Infragistics.Win.UltraWinTabControl.UltraTabPageControl
    Friend WithEvents Panel8 As Panel
    Friend WithEvents Panel9 As Panel
    Friend WithEvents grdDetail As UltraGrid
    Friend WithEvents Panel10 As Panel
    Friend WithEvents Panel11 As Panel
    Friend WithEvents lblClinicLabel As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel12 As Panel
    Friend WithEvents btnSearch As Infragistics.Win.Misc.UltraButton
    Friend WithEvents Panel13 As Panel
    Friend WithEvents cboItemName As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel4 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel14 As Panel
    Friend WithEvents Panel15 As Panel
    Friend WithEvents ucYM1 As ucYearMonth
    Friend WithEvents UltraLabel5 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents dsDetail As UltraDataSource
    Friend WithEvents bwLoad_1 As System.ComponentModel.BackgroundWorker
End Class
