<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frm配客業績統計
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
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ScheduleDate")
        Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("CustName")
        Dim UltraDataColumn4 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("OrderNum")
        Dim UltraDataColumn5 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("OrderAmount")
        Dim UltraDataColumn6 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ReceiveAmount")
        Dim UltraDataColumn7 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("EditorName")
        Dim UltraDataColumn8 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("EmpName")
        Dim UltraDataColumn9 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ItemName")
        Dim UltraDataColumn10 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("OrderDate")
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm配客業績統計))
        Dim Appearance95 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Stat", -1)
        Dim UltraGridColumn1 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("InqueryDate")
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn2 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ScheduleDate")
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn3 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("CustName")
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn4 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("OrderNum")
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn5 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("OrderAmount")
        Dim Appearance10 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn6 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ReceiveAmount")
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn7 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("EditorName")
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance18 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn8 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("EmpName")
        Dim Appearance19 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance20 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn9 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ItemName")
        Dim Appearance21 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance23 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn10 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("OrderDate")
        Dim Appearance24 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance26 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance27 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance28 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings1 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "ReceiveAmount", 5, True, "Stat", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "ReceiveAmount", 5, True)
        Dim Appearance30 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance31 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings2 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "OrderAmount", 4, True, "Stat", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "OrderAmount", 4, True)
        Dim Appearance32 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance33 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings3 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Count, Nothing, "CustName", 2, True, "Stat", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "CustName", 2, True)
        Dim Appearance34 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance35 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance132 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance133 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance134 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance135 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance87 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance48 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ValueListItem1 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn11 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ItemName")
        Dim UltraDataColumn12 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("InqueryNumber")
        Dim UltraDataColumn13 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("DistributeNumber")
        Dim UltraDataColumn14 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("DistributePerc")
        Dim UltraDataColumn15 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("RegisterNumber")
        Dim UltraDataColumn16 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("RegisterPerc")
        Dim UltraDataColumn17 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("SuccessNumber")
        Dim UltraDataColumn18 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("SuccessPerc")
        Dim UltraDataColumn19 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("SaleAmount")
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
        Dim Appearance29 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.dsStat = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.frm匯入客戶來源_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        Me.Panel7 = New System.Windows.Forms.Panel()
        Me.Panel6 = New System.Windows.Forms.Panel()
        Me.UltraSplitter1 = New Infragistics.Win.Misc.UltraSplitter()
        Me.pnlByEditor = New System.Windows.Forms.Panel()
        Me.grdStat = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.UltraCalcManager1 = New Infragistics.Win.UltraWinCalcManager.UltraCalcManager(Me.components)
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.lblDate = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnAnalysis = New Infragistics.Win.Misc.UltraButton()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.cboEditor = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.pnlDaily = New System.Windows.Forms.Panel()
        Me.ucYM = New Clinic13.ucYearMonth()
        Me.lblMonth = New Infragistics.Win.Misc.UltraLabel()
        Me.rbnOrderMonth = New System.Windows.Forms.RadioButton()
        Me.rbnScheduleMonth = New System.Windows.Forms.RadioButton()
        Me.rbnInqueryMonth = New System.Windows.Forms.RadioButton()
        Me.dsItemStat = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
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
        CType(Me.dsStat, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.frm匯入客戶來源_Fill_Panel.ClientArea.SuspendLayout()
        Me.frm匯入客戶來源_Fill_Panel.SuspendLayout()
        Me.Panel7.SuspendLayout()
        Me.Panel6.SuspendLayout()
        Me.pnlByEditor.SuspendLayout()
        CType(Me.grdStat, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraCalcManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel3.SuspendLayout()
        Me.Panel5.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.Panel4.SuspendLayout()
        CType(Me.cboEditor, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlDaily.SuspendLayout()
        CType(Me.dsItemStat, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dsStat
        '
        UltraDataColumn1.DataType = GetType(Date)
        UltraDataColumn2.DataType = GetType(Date)
        UltraDataColumn5.DataType = GetType(Integer)
        UltraDataColumn6.DataType = GetType(Integer)
        Me.dsStat.Band.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3, UltraDataColumn4, UltraDataColumn5, UltraDataColumn6, UltraDataColumn7, UltraDataColumn8, UltraDataColumn9, UltraDataColumn10})
        Me.dsStat.Band.Key = "Stat"
        '
        'frm匯入客戶來源_Fill_Panel
        '
        '
        'frm匯入客戶來源_Fill_Panel.ClientArea
        '
        Me.frm匯入客戶來源_Fill_Panel.ClientArea.Controls.Add(Me.Panel7)
        Me.frm匯入客戶來源_Fill_Panel.ClientArea.Controls.Add(Me.Panel1)
        Me.frm匯入客戶來源_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        resources.ApplyResources(Me.frm匯入客戶來源_Fill_Panel, "frm匯入客戶來源_Fill_Panel")
        Me.frm匯入客戶來源_Fill_Panel.Name = "frm匯入客戶來源_Fill_Panel"
        '
        'Panel7
        '
        Me.Panel7.Controls.Add(Me.Panel6)
        Me.Panel7.Controls.Add(Me.Panel3)
        resources.ApplyResources(Me.Panel7, "Panel7")
        Me.Panel7.Name = "Panel7"
        '
        'Panel6
        '
        Me.Panel6.Controls.Add(Me.UltraSplitter1)
        Me.Panel6.Controls.Add(Me.pnlByEditor)
        resources.ApplyResources(Me.Panel6, "Panel6")
        Me.Panel6.Name = "Panel6"
        '
        'UltraSplitter1
        '
        Me.UltraSplitter1.BackColor = System.Drawing.SystemColors.Control
        resources.ApplyResources(Me.UltraSplitter1, "UltraSplitter1")
        Me.UltraSplitter1.Name = "UltraSplitter1"
        Me.UltraSplitter1.RestoreExtent = 188
        '
        'pnlByEditor
        '
        Me.pnlByEditor.Controls.Add(Me.grdStat)
        resources.ApplyResources(Me.pnlByEditor, "pnlByEditor")
        Me.pnlByEditor.Name = "pnlByEditor"
        '
        'grdStat
        '
        Me.grdStat.CalcManager = Me.UltraCalcManager1
        Me.grdStat.DataSource = Me.dsStat
        Appearance95.BackColor = System.Drawing.Color.White
        resources.ApplyResources(Appearance95, "Appearance95")
        resources.ApplyResources(Appearance95.FontData, "Appearance95.FontData")
        Appearance95.ForceApplyResources = "|FontData"
        Me.grdStat.DisplayLayout.Appearance = Appearance95
        UltraGridColumn1.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance1, "Appearance1")
        Appearance1.ForceApplyResources = ""
        UltraGridColumn1.CellAppearance = Appearance1
        resources.ApplyResources(Appearance2, "Appearance2")
        Appearance2.ForceApplyResources = ""
        UltraGridColumn1.Header.Appearance = Appearance2
        resources.ApplyResources(UltraGridColumn1.Header, "UltraGridColumn1.Header")
        UltraGridColumn1.Header.VisiblePosition = 0
        UltraGridColumn1.Width = 154
        UltraGridColumn1.ForceApplyResources = "Header"
        UltraGridColumn2.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance3, "Appearance3")
        Appearance3.ForceApplyResources = ""
        UltraGridColumn2.CellAppearance = Appearance3
        resources.ApplyResources(Appearance4, "Appearance4")
        Appearance4.ForceApplyResources = ""
        UltraGridColumn2.Header.Appearance = Appearance4
        resources.ApplyResources(UltraGridColumn2.Header, "UltraGridColumn2.Header")
        UltraGridColumn2.Header.VisiblePosition = 1
        UltraGridColumn2.Width = 157
        UltraGridColumn2.ForceApplyResources = "Header"
        UltraGridColumn3.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance5.Cursor = System.Windows.Forms.Cursors.Hand
        resources.ApplyResources(Appearance5.FontData, "Appearance5.FontData")
        Appearance5.ForeColor = System.Drawing.Color.Blue
        resources.ApplyResources(Appearance5, "Appearance5")
        Appearance5.ForceApplyResources = "FontData|"
        UltraGridColumn3.CellAppearance = Appearance5
        resources.ApplyResources(Appearance7, "Appearance7")
        Appearance7.ForceApplyResources = ""
        UltraGridColumn3.Header.Appearance = Appearance7
        resources.ApplyResources(UltraGridColumn3.Header, "UltraGridColumn3.Header")
        UltraGridColumn3.Header.VisiblePosition = 2
        UltraGridColumn3.Width = 98
        UltraGridColumn3.ForceApplyResources = "Header"
        UltraGridColumn4.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance8, "Appearance8")
        Appearance8.ForceApplyResources = ""
        UltraGridColumn4.CellAppearance = Appearance8
        resources.ApplyResources(Appearance9, "Appearance9")
        Appearance9.ForceApplyResources = ""
        UltraGridColumn4.Header.Appearance = Appearance9
        resources.ApplyResources(UltraGridColumn4.Header, "UltraGridColumn4.Header")
        UltraGridColumn4.Header.VisiblePosition = 3
        UltraGridColumn4.Width = 217
        UltraGridColumn4.ForceApplyResources = "Header"
        UltraGridColumn5.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance10, "Appearance10")
        Appearance10.ForceApplyResources = ""
        UltraGridColumn5.CellAppearance = Appearance10
        resources.ApplyResources(UltraGridColumn5, "UltraGridColumn5")
        resources.ApplyResources(Appearance13, "Appearance13")
        Appearance13.ForceApplyResources = ""
        UltraGridColumn5.Header.Appearance = Appearance13
        resources.ApplyResources(UltraGridColumn5.Header, "UltraGridColumn5.Header")
        UltraGridColumn5.Header.VisiblePosition = 5
        UltraGridColumn5.Width = 126
        UltraGridColumn5.ForceApplyResources = "|Header"
        UltraGridColumn6.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance14, "Appearance14")
        Appearance14.ForceApplyResources = ""
        UltraGridColumn6.CellAppearance = Appearance14
        resources.ApplyResources(UltraGridColumn6, "UltraGridColumn6")
        resources.ApplyResources(Appearance15, "Appearance15")
        Appearance15.ForceApplyResources = ""
        UltraGridColumn6.Header.Appearance = Appearance15
        resources.ApplyResources(UltraGridColumn6.Header, "UltraGridColumn6.Header")
        UltraGridColumn6.Header.VisiblePosition = 6
        UltraGridColumn6.Width = 113
        UltraGridColumn6.ForceApplyResources = "|Header"
        UltraGridColumn7.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance17, "Appearance17")
        Appearance17.ForceApplyResources = ""
        UltraGridColumn7.CellAppearance = Appearance17
        resources.ApplyResources(Appearance18, "Appearance18")
        Appearance18.ForceApplyResources = ""
        UltraGridColumn7.Header.Appearance = Appearance18
        resources.ApplyResources(UltraGridColumn7.Header, "UltraGridColumn7.Header")
        UltraGridColumn7.Header.VisiblePosition = 7
        UltraGridColumn7.Width = 112
        UltraGridColumn7.ForceApplyResources = "Header"
        UltraGridColumn8.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance19, "Appearance19")
        Appearance19.ForceApplyResources = ""
        UltraGridColumn8.CellAppearance = Appearance19
        resources.ApplyResources(Appearance20, "Appearance20")
        Appearance20.ForceApplyResources = ""
        UltraGridColumn8.Header.Appearance = Appearance20
        resources.ApplyResources(UltraGridColumn8.Header, "UltraGridColumn8.Header")
        UltraGridColumn8.Header.VisiblePosition = 8
        UltraGridColumn8.Width = 124
        UltraGridColumn8.ForceApplyResources = "Header"
        UltraGridColumn9.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance21, "Appearance21")
        Appearance21.ForceApplyResources = ""
        UltraGridColumn9.CellAppearance = Appearance21
        resources.ApplyResources(Appearance23, "Appearance23")
        Appearance23.ForceApplyResources = ""
        UltraGridColumn9.Header.Appearance = Appearance23
        resources.ApplyResources(UltraGridColumn9.Header, "UltraGridColumn9.Header")
        UltraGridColumn9.Header.VisiblePosition = 9
        UltraGridColumn9.Width = 218
        UltraGridColumn9.ForceApplyResources = "Header"
        UltraGridColumn10.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance24, "Appearance24")
        Appearance24.ForceApplyResources = ""
        UltraGridColumn10.CellAppearance = Appearance24
        resources.ApplyResources(Appearance26, "Appearance26")
        Appearance26.ForceApplyResources = ""
        UltraGridColumn10.Header.Appearance = Appearance26
        resources.ApplyResources(UltraGridColumn10.Header, "UltraGridColumn10.Header")
        UltraGridColumn10.Header.VisiblePosition = 4
        UltraGridColumn10.Width = 188
        UltraGridColumn10.ForceApplyResources = "Header"
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn1, UltraGridColumn2, UltraGridColumn3, UltraGridColumn4, UltraGridColumn5, UltraGridColumn6, UltraGridColumn7, UltraGridColumn8, UltraGridColumn9, UltraGridColumn10})
        resources.ApplyResources(Appearance27.FontData, "Appearance27.FontData")
        Appearance27.ForceApplyResources = "FontData"
        UltraGridBand1.Override.CellAppearance = Appearance27
        UltraGridBand1.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.EditAndSelectText
        resources.ApplyResources(Appearance28.FontData, "Appearance28.FontData")
        Appearance28.ForceApplyResources = "FontData"
        UltraGridBand1.Override.HeaderAppearance = Appearance28
        UltraGridBand1.Override.HeaderPlacement = Infragistics.Win.UltraWinGrid.HeaderPlacement.RepeatOnBreak
        resources.ApplyResources(Appearance30, "Appearance30")
        Appearance30.ForceApplyResources = ""
        SummarySettings1.Appearance = Appearance30
        SummarySettings1.DisplayFormat = "{0:#,##0}"
        SummarySettings1.GroupBySummaryValueAppearance = Appearance31
        resources.ApplyResources(Appearance32, "Appearance32")
        Appearance32.ForceApplyResources = ""
        SummarySettings2.Appearance = Appearance32
        SummarySettings2.DisplayFormat = "{0:#,##0}"
        SummarySettings2.GroupBySummaryValueAppearance = Appearance33
        resources.ApplyResources(Appearance34, "Appearance34")
        Appearance34.ForceApplyResources = ""
        SummarySettings3.Appearance = Appearance34
        SummarySettings3.DisplayFormat = "{0:#,##0}"
        SummarySettings3.GroupBySummaryValueAppearance = Appearance35
        UltraGridBand1.Summaries.AddRange(New Infragistics.Win.UltraWinGrid.SummarySettings() {SummarySettings1, SummarySettings2, SummarySettings3})
        resources.ApplyResources(UltraGridBand1, "UltraGridBand1")
        Me.grdStat.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Appearance132.BackColor = System.Drawing.Color.Transparent
        resources.ApplyResources(Appearance132, "Appearance132")
        resources.ApplyResources(Appearance132.FontData, "Appearance132.FontData")
        Appearance132.ForceApplyResources = "|FontData"
        Me.grdStat.DisplayLayout.Override.CardAreaAppearance = Appearance132
        Appearance133.BackColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Appearance133.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(112, Byte), Integer), CType(CType(111, Byte), Integer), CType(CType(145, Byte), Integer))
        Appearance133.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance133.FontData, "Appearance133.FontData")
        Appearance133.ForeColor = System.Drawing.Color.White
        Appearance133.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        resources.ApplyResources(Appearance133, "Appearance133")
        Appearance133.ForceApplyResources = "FontData|"
        Me.grdStat.DisplayLayout.Override.HeaderAppearance = Appearance133
        Appearance134.BackColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Appearance134.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(112, Byte), Integer), CType(CType(111, Byte), Integer), CType(CType(145, Byte), Integer))
        Appearance134.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance134, "Appearance134")
        resources.ApplyResources(Appearance134.FontData, "Appearance134.FontData")
        Appearance134.ForceApplyResources = "|FontData"
        Me.grdStat.DisplayLayout.Override.RowSelectorAppearance = Appearance134
        Appearance135.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Appearance135.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance135.ForeColor = System.Drawing.Color.Black
        resources.ApplyResources(Appearance135, "Appearance135")
        resources.ApplyResources(Appearance135.FontData, "Appearance135.FontData")
        Appearance135.ForceApplyResources = "|FontData"
        Me.grdStat.DisplayLayout.Override.SelectedRowAppearance = Appearance135
        resources.ApplyResources(Me.grdStat, "grdStat")
        Me.grdStat.Name = "grdStat"
        '
        'UltraCalcManager1
        '
        Me.UltraCalcManager1.ContainingControl = Me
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
        resources.ApplyResources(Appearance87, "Appearance87")
        resources.ApplyResources(Appearance87.FontData, "Appearance87.FontData")
        Appearance87.ForceApplyResources = "|FontData"
        Me.lblDate.Appearance = Appearance87
        resources.ApplyResources(Me.lblDate, "lblDate")
        Me.lblDate.Name = "lblDate"
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.btnAnalysis)
        Me.Panel1.Controls.Add(Me.Panel4)
        Me.Panel1.Controls.Add(Me.Panel2)
        Me.Panel1.Controls.Add(Me.pnlDaily)
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Name = "Panel1"
        '
        'btnAnalysis
        '
        Appearance48.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(255, Byte), Integer))
        Appearance48.Image = CType(resources.GetObject("Appearance48.Image"), Object)
        resources.ApplyResources(Appearance48, "Appearance48")
        resources.ApplyResources(Appearance48.FontData, "Appearance48.FontData")
        Appearance48.ForceApplyResources = "|FontData"
        Me.btnAnalysis.Appearance = Appearance48
        resources.ApplyResources(Me.btnAnalysis, "btnAnalysis")
        Me.btnAnalysis.Name = "btnAnalysis"
        Me.btnAnalysis.UseOsThemes = Infragistics.Win.DefaultableBoolean.[False]
        '
        'Panel4
        '
        Me.Panel4.Controls.Add(Me.cboEditor)
        Me.Panel4.Controls.Add(Me.UltraLabel2)
        resources.ApplyResources(Me.Panel4, "Panel4")
        Me.Panel4.Name = "Panel4"
        '
        'cboEditor
        '
        resources.ApplyResources(Me.cboEditor, "cboEditor")
        Me.cboEditor.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        ValueListItem1.CheckState = System.Windows.Forms.CheckState.Checked
        ValueListItem1.DataValue = 0
        resources.ApplyResources(ValueListItem1, "ValueListItem1")
        ValueListItem1.ForceApplyResources = ""
        Me.cboEditor.Items.AddRange(New Infragistics.Win.ValueListItem() {ValueListItem1})
        Me.cboEditor.Name = "cboEditor"
        '
        'UltraLabel2
        '
        resources.ApplyResources(Appearance16, "Appearance16")
        resources.ApplyResources(Appearance16.FontData, "Appearance16.FontData")
        Appearance16.ForceApplyResources = "|FontData"
        Me.UltraLabel2.Appearance = Appearance16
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
        Me.pnlDaily.Controls.Add(Me.lblMonth)
        Me.pnlDaily.Controls.Add(Me.rbnOrderMonth)
        Me.pnlDaily.Controls.Add(Me.rbnScheduleMonth)
        Me.pnlDaily.Controls.Add(Me.rbnInqueryMonth)
        resources.ApplyResources(Me.pnlDaily, "pnlDaily")
        Me.pnlDaily.Name = "pnlDaily"
        '
        'ucYM
        '
        Me.ucYM.AllowNull = False
        Me.ucYM.DataValue = New Date(2021, 12, 1, 0, 0, 0, 0)
        resources.ApplyResources(Me.ucYM, "ucYM")
        Me.ucYM.Month = 12
        Me.ucYM.Name = "ucYM"
        Me.ucYM.OpenFullPermission = False
        Me.ucYM.PermissionType = BeautyDAL.BaseUserControl.enuPermissionType.Limited
        Me.ucYM.SizeInPoints = 0!
        Me.ucYM.Year = 2021
        '
        'lblMonth
        '
        resources.ApplyResources(Appearance6, "Appearance6")
        resources.ApplyResources(Appearance6.FontData, "Appearance6.FontData")
        Appearance6.ForceApplyResources = "|FontData"
        Me.lblMonth.Appearance = Appearance6
        resources.ApplyResources(Me.lblMonth, "lblMonth")
        Me.lblMonth.Name = "lblMonth"
        '
        'rbnOrderMonth
        '
        resources.ApplyResources(Me.rbnOrderMonth, "rbnOrderMonth")
        Me.rbnOrderMonth.Name = "rbnOrderMonth"
        Me.rbnOrderMonth.UseVisualStyleBackColor = True
        '
        'rbnScheduleMonth
        '
        resources.ApplyResources(Me.rbnScheduleMonth, "rbnScheduleMonth")
        Me.rbnScheduleMonth.Name = "rbnScheduleMonth"
        Me.rbnScheduleMonth.UseVisualStyleBackColor = True
        '
        'rbnInqueryMonth
        '
        resources.ApplyResources(Me.rbnInqueryMonth, "rbnInqueryMonth")
        Me.rbnInqueryMonth.Checked = True
        Me.rbnInqueryMonth.Name = "rbnInqueryMonth"
        Me.rbnInqueryMonth.TabStop = True
        Me.rbnInqueryMonth.UseVisualStyleBackColor = True
        '
        'dsItemStat
        '
        UltraDataColumn12.DataType = GetType(Integer)
        UltraDataColumn13.DataType = GetType(Integer)
        UltraDataColumn14.DataType = GetType(Double)
        UltraDataColumn15.DataType = GetType(Integer)
        UltraDataColumn16.DataType = GetType(Double)
        UltraDataColumn17.DataType = GetType(Integer)
        UltraDataColumn18.DataType = GetType(Double)
        UltraDataColumn19.DataType = GetType(Integer)
        Me.dsItemStat.Band.Columns.AddRange(New Object() {UltraDataColumn11, UltraDataColumn12, UltraDataColumn13, UltraDataColumn14, UltraDataColumn15, UltraDataColumn16, UltraDataColumn17, UltraDataColumn18, UltraDataColumn19})
        Me.dsItemStat.Band.Key = "Stat"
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
        'frm配客業績統計
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.frm匯入客戶來源_Fill_Panel)
        Me.Controls.Add(Me._frm匯入客戶來源_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._frm匯入客戶來源_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._frm匯入客戶來源_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me._frm匯入客戶來源_Toolbars_Dock_Area_Top)
        Me.KeyPreview = True
        Me.Name = "frm配客業績統計"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.dsStat, System.ComponentModel.ISupportInitialize).EndInit()
        Me.frm匯入客戶來源_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.frm匯入客戶來源_Fill_Panel.ResumeLayout(False)
        Me.Panel7.ResumeLayout(False)
        Me.Panel6.ResumeLayout(False)
        Me.pnlByEditor.ResumeLayout(False)
        CType(Me.grdStat, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraCalcManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel3.ResumeLayout(False)
        Me.Panel5.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.Panel4.ResumeLayout(False)
        CType(Me.cboEditor, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlDaily.ResumeLayout(False)
        Me.pnlDaily.PerformLayout()
        CType(Me.dsItemStat, System.ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents dsStat As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents lblTotalCount As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents bwUpdate As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwDeleteDailyInquery As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwInitialInquery As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwLoadDist As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwUpdateDist As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwLoad_1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents Panel7 As Panel
    Friend WithEvents Panel6 As Panel
    Friend WithEvents grdStat As UltraGrid
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Panel5 As Panel
    Friend WithEvents lblDate As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel1 As Panel
    Friend WithEvents btnAnalysis As Infragistics.Win.Misc.UltraButton
    Friend WithEvents Panel4 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents pnlDaily As Panel
    Friend WithEvents cboEditor As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraSplitter1 As Infragistics.Win.Misc.UltraSplitter
    Friend WithEvents pnlByEditor As Panel
    Friend WithEvents dsItemStat As UltraDataSource
    Friend WithEvents UltraCalcManager1 As Infragistics.Win.UltraWinCalcManager.UltraCalcManager
    Friend WithEvents ucYM As ucYearMonth
    Friend WithEvents lblMonth As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents rbnScheduleMonth As RadioButton
    Friend WithEvents rbnInqueryMonth As RadioButton
    Friend WithEvents rbnOrderMonth As RadioButton
End Class
