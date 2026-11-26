<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class uc麻醉費用調整
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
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
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("anesthetist")
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cost")
        Dim UltraDataBand1 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("detail")
        Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("space")
        Dim UltraDataColumn4 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("detail_name")
        Dim UltraDataBand2 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("anesthesia")
        Dim UltraDataColumn5 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("anesthetist")
        Dim UltraDataColumn6 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cost")
        Dim UltraDataColumn7 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("adj_cost")
        Dim UltraDataColumn8 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_adjusted")
        Dim UltraDataColumn9 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("execute_date")
        Dim UltraDataColumn10 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn11 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn12 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("detail_name")
        Dim UltraDataColumn13 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cost")
        Dim UltraDataColumn14 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("anesthetist")
        Dim UltraDataColumn15 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("record_item_id")
        Dim UltraDataColumn16 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("execute_time_from")
        Dim UltraDataColumn17 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("execute_time_end")
        Dim UltraDataColumn18 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("execute_totals")
        Dim UltraDataColumn19 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_adjusted")
        Dim UltraDataColumn20 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("filter_type")
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("opeation", -1)
        Dim UltraGridColumn1 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("execute_date")
        Dim UltraGridColumn2 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name")
        Dim UltraGridColumn3 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
        Dim UltraGridColumn4 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("detail_name")
        Dim UltraGridColumn5 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cost")
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn6 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("anesthetist")
        Dim UltraGridColumn7 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("record_item_id")
        Dim UltraGridColumn8 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("execute_time_from")
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn9 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("execute_time_end")
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn10 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("execute_totals")
        Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn11 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_adjusted")
        Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance10 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn12 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("filter_type", -1, Nothing, 0, Infragistics.Win.UltraWinGrid.SortIndicator.Ascending, False)
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn13 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("detail")
        Dim UltraGridColumn14 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("anesthesia")
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings1 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "cost", 4, True, "opeation", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "cost", 4, True)
        Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance18 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand2 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("detail", 0)
        Dim UltraGridColumn15 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("space")
        Dim UltraGridColumn16 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("detail_name")
        Dim Appearance19 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance20 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand3 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("anesthesia", 0)
        Dim UltraGridColumn17 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("anesthetist")
        Dim UltraGridColumn18 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cost")
        Dim UltraGridColumn19 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("adj_cost")
        Dim Appearance21 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance22 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn20 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_adjusted")
        Dim Appearance23 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance24 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance30 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance31 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance25 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance26 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance27 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance28 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance29 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.bwUpdateAnesthCost = New System.ComponentModel.BackgroundWorker()
        Me.bwLoad = New System.ComponentModel.BackgroundWorker()
        Me.pBar = New Clinic13.ucProgressBar()
        Me.pnlYrMn = New System.Windows.Forms.Panel()
        Me.dsAnesthetists = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.pnlCriteria = New System.Windows.Forms.Panel()
        Me.UltraSplitter1 = New Infragistics.Win.Misc.UltraSplitter()
        Me.dsAnesthesia = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.UltraCalcManager1 = New Infragistics.Win.UltraWinCalcManager.UltraCalcManager(Me.components)
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.grdResult = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.frmBonusSummary_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.lblTitle = New Infragistics.Win.Misc.UltraLabel()
        CType(Me.dsAnesthetists, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlCriteria.SuspendLayout()
        CType(Me.dsAnesthesia, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraCalcManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.grdResult, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.frmBonusSummary_Fill_Panel.ClientArea.SuspendLayout()
        Me.frmBonusSummary_Fill_Panel.SuspendLayout()
        Me.pnlHeader.SuspendLayout()
        Me.SuspendLayout()
        '
        'bwUpdateAnesthCost
        '
        '
        'bwLoad
        '
        '
        'pBar
        '
        Me.pBar.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pBar.Location = New System.Drawing.Point(260, 0)
        Me.pBar.Margin = New System.Windows.Forms.Padding(4)
        Me.pBar.Name = "pBar"
        Me.pBar.Size = New System.Drawing.Size(683, 27)
        Me.pBar.TabIndex = 6
        '
        'pnlYrMn
        '
        Me.pnlYrMn.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlYrMn.Location = New System.Drawing.Point(0, 0)
        Me.pnlYrMn.Name = "pnlYrMn"
        Me.pnlYrMn.Size = New System.Drawing.Size(260, 27)
        Me.pnlYrMn.TabIndex = 10
        '
        'dsAnesthetists
        '
        UltraDataColumn2.DataType = GetType(Integer)
        Me.dsAnesthetists.Band.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2})
        Me.dsAnesthetists.Band.Key = "opeation"
        '
        'pnlCriteria
        '
        Me.pnlCriteria.Controls.Add(Me.lblTitle)
        Me.pnlCriteria.Controls.Add(Me.pBar)
        Me.pnlCriteria.Controls.Add(Me.pnlYrMn)
        Me.pnlCriteria.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlCriteria.Location = New System.Drawing.Point(0, 0)
        Me.pnlCriteria.Name = "pnlCriteria"
        Me.pnlCriteria.Size = New System.Drawing.Size(943, 27)
        Me.pnlCriteria.TabIndex = 0
        '
        'UltraSplitter1
        '
        Me.UltraSplitter1.BackColor = System.Drawing.SystemColors.Control
        Me.UltraSplitter1.Dock = System.Windows.Forms.DockStyle.Top
        Me.UltraSplitter1.Location = New System.Drawing.Point(0, 27)
        Me.UltraSplitter1.Name = "UltraSplitter1"
        Me.UltraSplitter1.RestoreExtent = 130
        Me.UltraSplitter1.Size = New System.Drawing.Size(1308, 6)
        Me.UltraSplitter1.TabIndex = 1
        '
        'dsAnesthesia
        '
        UltraDataBand1.Columns.AddRange(New Object() {UltraDataColumn3, UltraDataColumn4})
        UltraDataColumn6.DataType = GetType(Integer)
        UltraDataColumn7.DataType = GetType(Integer)
        UltraDataColumn8.DataType = GetType(Boolean)
        UltraDataBand2.Columns.AddRange(New Object() {UltraDataColumn5, UltraDataColumn6, UltraDataColumn7, UltraDataColumn8})
        Me.dsAnesthesia.Band.ChildBands.AddRange(New Object() {UltraDataBand1, UltraDataBand2})
        UltraDataColumn9.DataType = GetType(Date)
        UltraDataColumn13.DataType = GetType(Integer)
        UltraDataColumn18.DataType = GetType(Double)
        UltraDataColumn19.DataType = GetType(Boolean)
        Me.dsAnesthesia.Band.Columns.AddRange(New Object() {UltraDataColumn9, UltraDataColumn10, UltraDataColumn11, UltraDataColumn12, UltraDataColumn13, UltraDataColumn14, UltraDataColumn15, UltraDataColumn16, UltraDataColumn17, UltraDataColumn18, UltraDataColumn19, UltraDataColumn20})
        Me.dsAnesthesia.Band.Key = "opeation"
        '
        'UltraCalcManager1
        '
        Me.UltraCalcManager1.ContainingControl = Me
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.grdResult)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(0, 33)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1308, 176)
        Me.Panel1.TabIndex = 2
        '
        'grdResult
        '
        Me.grdResult.CalcManager = Me.UltraCalcManager1
        Me.grdResult.DataSource = Me.dsAnesthesia
        Appearance15.BackColor = System.Drawing.Color.White
        Appearance15.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance15.BackGradientStyle = Infragistics.Win.GradientStyle.ForwardDiagonal
        Me.grdResult.DisplayLayout.Appearance = Appearance15
        UltraGridColumn1.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn1.Header.Caption = "日期"
        UltraGridColumn1.Header.VisiblePosition = 1
        UltraGridColumn1.Width = 133
        UltraGridColumn2.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn2.Header.Caption = "客戶姓名"
        UltraGridColumn2.Header.VisiblePosition = 2
        UltraGridColumn2.Width = 88
        UltraGridColumn3.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn3.Header.Caption = "訂單號碼"
        UltraGridColumn3.Header.VisiblePosition = 3
        UltraGridColumn3.Width = 92
        UltraGridColumn4.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn4.Header.Caption = "療程名稱"
        UltraGridColumn4.Header.VisiblePosition = 5
        UltraGridColumn4.Width = 335
        UltraGridColumn5.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance1.TextHAlignAsString = "Right"
        UltraGridColumn5.CellAppearance = Appearance1
        UltraGridColumn5.Format = "#,##0.#"
        Appearance2.TextHAlignAsString = "Right"
        UltraGridColumn5.Header.Appearance = Appearance2
        UltraGridColumn5.Header.Caption = "麻醉成本"
        UltraGridColumn5.Header.VisiblePosition = 6
        UltraGridColumn5.Width = 108
        UltraGridColumn6.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn6.Header.Caption = "麻醉師"
        UltraGridColumn6.Header.VisiblePosition = 7
        UltraGridColumn6.Width = 126
        UltraGridColumn7.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn7.Header.Caption = "記錄單號"
        UltraGridColumn7.Header.VisiblePosition = 4
        UltraGridColumn7.Width = 143
        UltraGridColumn8.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance3.TextHAlignAsString = "Right"
        UltraGridColumn8.CellAppearance = Appearance3
        Appearance4.TextHAlignAsString = "Right"
        UltraGridColumn8.Header.Appearance = Appearance4
        UltraGridColumn8.Header.Caption = "作業時間(起)"
        UltraGridColumn8.Header.VisiblePosition = 8
        UltraGridColumn8.Width = 104
        UltraGridColumn9.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance5.TextHAlignAsString = "Right"
        UltraGridColumn9.CellAppearance = Appearance5
        Appearance6.TextHAlignAsString = "Right"
        UltraGridColumn9.Header.Appearance = Appearance6
        UltraGridColumn9.Header.Caption = "作業時間(迄)"
        UltraGridColumn9.Header.VisiblePosition = 9
        UltraGridColumn9.Width = 104
        UltraGridColumn10.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance7.TextHAlignAsString = "Right"
        UltraGridColumn10.CellAppearance = Appearance7
        Appearance8.TextHAlignAsString = "Right"
        UltraGridColumn10.Header.Appearance = Appearance8
        UltraGridColumn10.Header.Caption = "作業時數"
        UltraGridColumn10.Header.VisiblePosition = 10
        UltraGridColumn10.Width = 80
        UltraGridColumn11.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance9.TextHAlignAsString = "Center"
        UltraGridColumn11.CellAppearance = Appearance9
        Appearance10.TextHAlignAsString = "Center"
        UltraGridColumn11.Header.Appearance = Appearance10
        UltraGridColumn11.Header.Caption = "調整"
        UltraGridColumn11.Header.VisiblePosition = 11
        UltraGridColumn11.Width = 64
        UltraGridColumn12.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance11.TextHAlignAsString = "Left"
        UltraGridColumn12.CellAppearance = Appearance11
        Appearance12.TextHAlignAsString = "Left"
        UltraGridColumn12.Header.Appearance = Appearance12
        UltraGridColumn12.Header.Caption = "搜尋條件"
        UltraGridColumn12.Header.VisiblePosition = 0
        UltraGridColumn12.Width = 90
        UltraGridColumn13.Header.VisiblePosition = 12
        UltraGridColumn14.Header.VisiblePosition = 13
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn1, UltraGridColumn2, UltraGridColumn3, UltraGridColumn4, UltraGridColumn5, UltraGridColumn6, UltraGridColumn7, UltraGridColumn8, UltraGridColumn9, UltraGridColumn10, UltraGridColumn11, UltraGridColumn12, UltraGridColumn13, UltraGridColumn14})
        Appearance13.FontData.SizeInPoints = 11.0!
        UltraGridBand1.Override.CellAppearance = Appearance13
        UltraGridBand1.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        Appearance14.FontData.SizeInPoints = 11.0!
        UltraGridBand1.Override.HeaderAppearance = Appearance14
        UltraGridBand1.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[True]
        UltraGridBand1.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
        UltraGridBand1.Override.SummaryDisplayArea = Infragistics.Win.UltraWinGrid.SummaryDisplayAreas.Bottom
        Appearance16.TextHAlignAsString = "Right"
        SummarySettings1.Appearance = Appearance16
        SummarySettings1.DisplayFormat = "{0:#,##0}"
        SummarySettings1.GroupBySummaryValueAppearance = Appearance18
        UltraGridBand1.Summaries.AddRange(New Infragistics.Win.UltraWinGrid.SummarySettings() {SummarySettings1})
        UltraGridBand1.SummaryFooterCaption = "小計"
        UltraGridColumn15.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn15.Header.Caption = ""
        UltraGridColumn15.Header.VisiblePosition = 0
        UltraGridColumn15.Width = 321
        UltraGridColumn16.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn16.Header.Caption = "療程名稱"
        UltraGridColumn16.Header.VisiblePosition = 1
        UltraGridColumn16.Width = 336
        UltraGridBand2.Columns.AddRange(New Object() {UltraGridColumn15, UltraGridColumn16})
        UltraGridBand2.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        Appearance19.FontData.SizeInPoints = 11.0!
        UltraGridBand2.Override.CellAppearance = Appearance19
        Appearance20.FontData.SizeInPoints = 11.0!
        UltraGridBand2.Override.HeaderAppearance = Appearance20
        UltraGridColumn17.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn17.Header.Caption = "麻醉師"
        UltraGridColumn17.Header.VisiblePosition = 0
        UltraGridColumn18.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn18.Format = "#,##0"
        UltraGridColumn18.Header.Caption = "麻醉成本"
        UltraGridColumn18.Header.VisiblePosition = 1
        Appearance21.BackColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(170, Byte), Integer))
        Appearance21.TextHAlignAsString = "Right"
        UltraGridColumn19.CellAppearance = Appearance21
        UltraGridColumn19.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.EditAndSelectText
        Appearance22.TextHAlignAsString = "Right"
        UltraGridColumn19.Header.Appearance = Appearance22
        UltraGridColumn19.Header.Caption = "麻醉成本調整"
        UltraGridColumn19.Header.VisiblePosition = 2
        UltraGridColumn20.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance23.TextHAlignAsString = "Center"
        UltraGridColumn20.CellAppearance = Appearance23
        Appearance24.TextHAlignAsString = "Center"
        UltraGridColumn20.Header.Appearance = Appearance24
        UltraGridColumn20.Header.Caption = "變動"
        UltraGridColumn20.Header.VisiblePosition = 3
        UltraGridBand3.Columns.AddRange(New Object() {UltraGridColumn17, UltraGridColumn18, UltraGridColumn19, UltraGridColumn20})
        UltraGridBand3.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        Appearance30.FontData.SizeInPoints = 11.0!
        UltraGridBand3.Override.CellAppearance = Appearance30
        Appearance31.FontData.SizeInPoints = 11.0!
        UltraGridBand3.Override.HeaderAppearance = Appearance31
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand2)
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand3)
        Me.grdResult.DisplayLayout.InterBandSpacing = 10
        Appearance25.BackColor = System.Drawing.Color.Transparent
        Me.grdResult.DisplayLayout.Override.CardAreaAppearance = Appearance25
        Appearance26.BackColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance26.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Appearance26.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance26.ForeColor = System.Drawing.Color.Black
        Appearance26.TextHAlignAsString = "Left"
        Appearance26.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        Me.grdResult.DisplayLayout.Override.HeaderAppearance = Appearance26
        Appearance27.BorderColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Me.grdResult.DisplayLayout.Override.RowAppearance = Appearance27
        Appearance28.BackColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance28.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Appearance28.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Me.grdResult.DisplayLayout.Override.RowSelectorAppearance = Appearance28
        Me.grdResult.DisplayLayout.Override.RowSelectorWidth = 12
        Me.grdResult.DisplayLayout.Override.RowSpacingBefore = 2
        Appearance29.BackColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Appearance29.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance29.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance29.ForeColor = System.Drawing.Color.Black
        Me.grdResult.DisplayLayout.Override.SelectedRowAppearance = Appearance29
        Me.grdResult.DisplayLayout.RowConnectorColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Me.grdResult.DisplayLayout.RowConnectorStyle = Infragistics.Win.UltraWinGrid.RowConnectorStyle.Solid
        Me.grdResult.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdResult.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!)
        Me.grdResult.Location = New System.Drawing.Point(0, 0)
        Me.grdResult.Name = "grdResult"
        Me.grdResult.Size = New System.Drawing.Size(1308, 176)
        Me.grdResult.TabIndex = 18
        '
        'frmBonusSummary_Fill_Panel
        '
        '
        'frmBonusSummary_Fill_Panel.ClientArea
        '
        Me.frmBonusSummary_Fill_Panel.ClientArea.Controls.Add(Me.Panel1)
        Me.frmBonusSummary_Fill_Panel.ClientArea.Controls.Add(Me.UltraSplitter1)
        Me.frmBonusSummary_Fill_Panel.ClientArea.Controls.Add(Me.pnlHeader)
        Me.frmBonusSummary_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        Me.frmBonusSummary_Fill_Panel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.frmBonusSummary_Fill_Panel.Location = New System.Drawing.Point(0, 0)
        Me.frmBonusSummary_Fill_Panel.Name = "frmBonusSummary_Fill_Panel"
        Me.frmBonusSummary_Fill_Panel.Size = New System.Drawing.Size(1308, 209)
        Me.frmBonusSummary_Fill_Panel.TabIndex = 13
        '
        'pnlHeader
        '
        Me.pnlHeader.Controls.Add(Me.pnlCriteria)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(1308, 27)
        Me.pnlHeader.TabIndex = 0
        '
        'lblTitle
        '
        Appearance17.TextHAlignAsString = "Center"
        Appearance17.TextVAlignAsString = "Middle"
        Me.lblTitle.Appearance = Appearance17
        Me.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblTitle.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.Location = New System.Drawing.Point(260, 0)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(683, 27)
        Me.lblTitle.TabIndex = 20
        Me.lblTitle.Text = "麻醉費用調整(特殊情形)"
        '
        'uc麻醉費用調整
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.frmBonusSummary_Fill_Panel)
        Me.Name = "uc麻醉費用調整"
        Me.Size = New System.Drawing.Size(1308, 209)
        CType(Me.dsAnesthetists, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlCriteria.ResumeLayout(False)
        CType(Me.dsAnesthesia, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraCalcManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        CType(Me.grdResult, System.ComponentModel.ISupportInitialize).EndInit()
        Me.frmBonusSummary_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.frmBonusSummary_Fill_Panel.ResumeLayout(False)
        Me.pnlHeader.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents bwUpdateAnesthCost As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwLoad As System.ComponentModel.BackgroundWorker
    Friend WithEvents pBar As ucProgressBar
    Friend WithEvents pnlYrMn As Panel
    Friend WithEvents dsAnesthetists As UltraDataSource
    Friend WithEvents pnlCriteria As Panel
    Friend WithEvents UltraSplitter1 As Infragistics.Win.Misc.UltraSplitter
    Friend WithEvents dsAnesthesia As UltraDataSource
    Friend WithEvents UltraCalcManager1 As Infragistics.Win.UltraWinCalcManager.UltraCalcManager
    Friend WithEvents frmBonusSummary_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents Panel1 As Panel
    Friend WithEvents grdResult As UltraGrid
    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblTitle As Infragistics.Win.Misc.UltraLabel
End Class
