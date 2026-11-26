<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class uc麻醉統計表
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
        Dim UltraDataBand1 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("detail")
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("space")
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("detail_name")
        Dim UltraDataBand2 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("anesthesia")
        Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("anesthetist")
        Dim UltraDataColumn4 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cost")
        Dim UltraDataColumn5 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("execute_date")
        Dim UltraDataColumn6 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn7 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn8 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("detail_name")
        Dim UltraDataColumn9 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cost")
        Dim UltraDataColumn10 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("anesthetist")
        Dim UltraDataColumn11 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("record_item_id")
        Dim UltraDataColumn12 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("execute_time_from")
        Dim UltraDataColumn13 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("execute_time_end")
        Dim UltraDataColumn14 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("execute_totals")
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("opeation", -1)
        Dim UltraGridColumn1 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("execute_date", -1, Nothing, 0, Infragistics.Win.UltraWinGrid.SortIndicator.Descending, False)
        Dim UltraGridColumn2 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name")
        Dim UltraGridColumn3 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
        Dim UltraGridColumn4 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("detail_name")
        Dim UltraGridColumn5 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cost")
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn6 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("anesthetist")
        Dim UltraGridColumn7 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("record_item_id")
        Dim UltraGridColumn8 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("execute_time_from")
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn9 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("execute_time_end")
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn10 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("execute_totals")
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn11 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("detail")
        Dim UltraGridColumn12 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("anesthesia")
        Dim Appearance18 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance19 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings1 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "cost", 4, True, "opeation", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "cost", 4, True)
        Dim Appearance20 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance21 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings2 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "execute_totals", 9, True, "opeation", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "execute_totals", 9, True)
        Dim Appearance22 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance23 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand2 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("detail", 0)
        Dim UltraGridColumn13 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("space")
        Dim UltraGridColumn14 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("detail_name")
        Dim Appearance24 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance30 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand3 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("anesthesia", 0)
        Dim UltraGridColumn15 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("anesthetist")
        Dim UltraGridColumn16 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cost")
        Dim Appearance31 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance32 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance25 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance26 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance27 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance28 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance29 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand4 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("opeation", -1)
        Dim UltraGridColumn17 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("anesthetist")
        Dim UltraGridColumn18 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cost")
        Dim Appearance33 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance34 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance35 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance36 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings3 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "cost", 1, True, "opeation", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "cost", 1, True)
        Dim Appearance37 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance38 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance10 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn15 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("anesthetist")
        Dim UltraDataColumn16 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cost")
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance40 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.dsAnesthesia = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.bwLoad = New System.ComponentModel.BackgroundWorker()
        Me.grdResult = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.grdAnesthetist = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsAnesthetists = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.pnlContent = New System.Windows.Forms.Panel()
        Me.UltraSplitter1 = New Infragistics.Win.Misc.UltraSplitter()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.lblTitle = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.cboAnesthetist = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        CType(Me.dsAnesthesia, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.grdResult, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.grdAnesthetist, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsAnesthetists, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlContent.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.cboAnesthetist, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dsAnesthesia
        '
        UltraDataBand1.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2})
        UltraDataColumn4.DataType = GetType(Integer)
        UltraDataBand2.Columns.AddRange(New Object() {UltraDataColumn3, UltraDataColumn4})
        Me.dsAnesthesia.Band.ChildBands.AddRange(New Object() {UltraDataBand1, UltraDataBand2})
        UltraDataColumn5.DataType = GetType(Date)
        UltraDataColumn9.DataType = GetType(Integer)
        UltraDataColumn14.DataType = GetType(Double)
        Me.dsAnesthesia.Band.Columns.AddRange(New Object() {UltraDataColumn5, UltraDataColumn6, UltraDataColumn7, UltraDataColumn8, UltraDataColumn9, UltraDataColumn10, UltraDataColumn11, UltraDataColumn12, UltraDataColumn13, UltraDataColumn14})
        Me.dsAnesthesia.Band.Key = "opeation"
        '
        'bwLoad
        '
        '
        'grdResult
        '
        Me.grdResult.DataSource = Me.dsAnesthesia
        Appearance15.BackColor = System.Drawing.Color.White
        Appearance15.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance15.BackGradientStyle = Infragistics.Win.GradientStyle.ForwardDiagonal
        Me.grdResult.DisplayLayout.Appearance = Appearance15
        UltraGridColumn1.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn1.Header.Caption = "日期"
        UltraGridColumn1.Header.VisiblePosition = 0
        UltraGridColumn1.Width = 142
        UltraGridColumn2.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn2.Header.Caption = "客戶姓名"
        UltraGridColumn2.Header.VisiblePosition = 1
        UltraGridColumn2.Width = 102
        UltraGridColumn3.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn3.Header.Caption = "訂單號碼"
        UltraGridColumn3.Header.VisiblePosition = 2
        UltraGridColumn3.Width = 92
        UltraGridColumn4.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn4.Header.Caption = "療程名稱"
        UltraGridColumn4.Header.VisiblePosition = 4
        UltraGridColumn4.Width = 335
        UltraGridColumn5.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance2.TextHAlignAsString = "Right"
        UltraGridColumn5.CellAppearance = Appearance2
        UltraGridColumn5.Format = "#,##0.#"
        Appearance3.TextHAlignAsString = "Right"
        UltraGridColumn5.Header.Appearance = Appearance3
        UltraGridColumn5.Header.Caption = "麻醉成本"
        UltraGridColumn5.Header.VisiblePosition = 5
        UltraGridColumn5.Width = 108
        UltraGridColumn6.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn6.Header.Caption = "麻醉師"
        UltraGridColumn6.Header.VisiblePosition = 6
        UltraGridColumn6.Width = 126
        UltraGridColumn7.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn7.Header.Caption = "記錄單號"
        UltraGridColumn7.Header.VisiblePosition = 3
        UltraGridColumn7.Width = 143
        UltraGridColumn8.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance4.TextHAlignAsString = "Right"
        UltraGridColumn8.CellAppearance = Appearance4
        Appearance5.TextHAlignAsString = "Right"
        UltraGridColumn8.Header.Appearance = Appearance5
        UltraGridColumn8.Header.Caption = "作業時間(起)"
        UltraGridColumn8.Header.VisiblePosition = 7
        UltraGridColumn8.Width = 104
        UltraGridColumn9.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance6.TextHAlignAsString = "Right"
        UltraGridColumn9.CellAppearance = Appearance6
        Appearance7.TextHAlignAsString = "Right"
        UltraGridColumn9.Header.Appearance = Appearance7
        UltraGridColumn9.Header.Caption = "作業時間(迄)"
        UltraGridColumn9.Header.VisiblePosition = 8
        UltraGridColumn9.Width = 104
        UltraGridColumn10.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance14.TextHAlignAsString = "Right"
        UltraGridColumn10.CellAppearance = Appearance14
        Appearance16.TextHAlignAsString = "Right"
        UltraGridColumn10.Header.Appearance = Appearance16
        UltraGridColumn10.Header.Caption = "作業時數"
        UltraGridColumn10.Header.VisiblePosition = 9
        UltraGridColumn10.Width = 80
        UltraGridColumn11.Header.VisiblePosition = 10
        UltraGridColumn12.Header.VisiblePosition = 11
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn1, UltraGridColumn2, UltraGridColumn3, UltraGridColumn4, UltraGridColumn5, UltraGridColumn6, UltraGridColumn7, UltraGridColumn8, UltraGridColumn9, UltraGridColumn10, UltraGridColumn11, UltraGridColumn12})
        Appearance18.FontData.SizeInPoints = 11.0!
        UltraGridBand1.Override.CellAppearance = Appearance18
        UltraGridBand1.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        Appearance19.FontData.SizeInPoints = 11.0!
        UltraGridBand1.Override.HeaderAppearance = Appearance19
        UltraGridBand1.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[True]
        UltraGridBand1.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
        UltraGridBand1.Override.SummaryDisplayArea = Infragistics.Win.UltraWinGrid.SummaryDisplayAreas.Bottom
        Appearance20.FontData.SizeInPoints = 11.0!
        Appearance20.TextHAlignAsString = "Right"
        SummarySettings1.Appearance = Appearance20
        SummarySettings1.DisplayFormat = "{0:#,##0}"
        SummarySettings1.GroupBySummaryValueAppearance = Appearance21
        Appearance22.FontData.SizeInPoints = 11.0!
        Appearance22.TextHAlignAsString = "Right"
        SummarySettings2.Appearance = Appearance22
        SummarySettings2.DisplayFormat = "{0:#,##0.0}"
        SummarySettings2.GroupBySummaryValueAppearance = Appearance23
        UltraGridBand1.Summaries.AddRange(New Infragistics.Win.UltraWinGrid.SummarySettings() {SummarySettings1, SummarySettings2})
        UltraGridBand1.SummaryFooterCaption = "小計"
        UltraGridColumn13.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn13.Header.Caption = ""
        UltraGridColumn13.Header.VisiblePosition = 0
        UltraGridColumn13.Width = 321
        UltraGridColumn14.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn14.Header.Caption = "療程名稱"
        UltraGridColumn14.Header.VisiblePosition = 1
        UltraGridColumn14.Width = 336
        UltraGridBand2.Columns.AddRange(New Object() {UltraGridColumn13, UltraGridColumn14})
        UltraGridBand2.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        Appearance24.FontData.SizeInPoints = 11.0!
        UltraGridBand2.Override.CellAppearance = Appearance24
        Appearance30.FontData.SizeInPoints = 11.0!
        UltraGridBand2.Override.HeaderAppearance = Appearance30
        UltraGridColumn15.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn15.Header.Caption = "麻醉師"
        UltraGridColumn15.Header.VisiblePosition = 0
        UltraGridColumn16.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn16.Format = "#,##0"
        UltraGridColumn16.Header.Caption = "麻醉成本"
        UltraGridColumn16.Header.VisiblePosition = 1
        UltraGridBand3.Columns.AddRange(New Object() {UltraGridColumn15, UltraGridColumn16})
        UltraGridBand3.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        Appearance31.FontData.SizeInPoints = 11.0!
        UltraGridBand3.Override.CellAppearance = Appearance31
        Appearance32.FontData.SizeInPoints = 11.0!
        UltraGridBand3.Override.HeaderAppearance = Appearance32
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
        Me.grdResult.Size = New System.Drawing.Size(1090, 443)
        Me.grdResult.TabIndex = 17
        '
        'grdAnesthetist
        '
        Me.grdAnesthetist.DataSource = Me.dsAnesthetists
        Appearance8.BackColor = System.Drawing.Color.White
        Appearance8.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance8.BackGradientStyle = Infragistics.Win.GradientStyle.ForwardDiagonal
        Me.grdAnesthetist.DisplayLayout.Appearance = Appearance8
        UltraGridColumn17.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn17.Header.Caption = "麻醉師"
        UltraGridColumn17.Header.VisiblePosition = 0
        UltraGridColumn17.Width = 76
        UltraGridColumn18.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance33.TextHAlignAsString = "Right"
        UltraGridColumn18.CellAppearance = Appearance33
        UltraGridColumn18.Format = "#,##0.#"
        Appearance34.TextHAlignAsString = "Right"
        UltraGridColumn18.Header.Appearance = Appearance34
        UltraGridColumn18.Header.Caption = "麻醉成本"
        UltraGridColumn18.Header.VisiblePosition = 1
        UltraGridColumn18.Width = 102
        UltraGridBand4.Columns.AddRange(New Object() {UltraGridColumn17, UltraGridColumn18})
        Appearance35.FontData.SizeInPoints = 11.0!
        UltraGridBand4.Override.CellAppearance = Appearance35
        UltraGridBand4.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        Appearance36.FontData.SizeInPoints = 11.0!
        UltraGridBand4.Override.HeaderAppearance = Appearance36
        UltraGridBand4.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[True]
        UltraGridBand4.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
        UltraGridBand4.Override.SummaryDisplayArea = Infragistics.Win.UltraWinGrid.SummaryDisplayAreas.Bottom
        Appearance37.FontData.SizeInPoints = 11.0!
        Appearance37.TextHAlignAsString = "Right"
        SummarySettings3.Appearance = Appearance37
        SummarySettings3.DisplayFormat = "{0:#,##0}"
        SummarySettings3.GroupBySummaryValueAppearance = Appearance38
        UltraGridBand4.Summaries.AddRange(New Infragistics.Win.UltraWinGrid.SummarySettings() {SummarySettings3})
        UltraGridBand4.SummaryFooterCaption = "小計"
        Me.grdAnesthetist.DisplayLayout.BandsSerializer.Add(UltraGridBand4)
        Me.grdAnesthetist.DisplayLayout.InterBandSpacing = 10
        Appearance9.BackColor = System.Drawing.Color.Transparent
        Me.grdAnesthetist.DisplayLayout.Override.CardAreaAppearance = Appearance9
        Appearance10.BackColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance10.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Appearance10.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance10.ForeColor = System.Drawing.Color.Black
        Appearance10.TextHAlignAsString = "Left"
        Appearance10.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        Me.grdAnesthetist.DisplayLayout.Override.HeaderAppearance = Appearance10
        Appearance11.BorderColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Me.grdAnesthetist.DisplayLayout.Override.RowAppearance = Appearance11
        Appearance12.BackColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance12.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Appearance12.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Me.grdAnesthetist.DisplayLayout.Override.RowSelectorAppearance = Appearance12
        Me.grdAnesthetist.DisplayLayout.Override.RowSelectorWidth = 12
        Me.grdAnesthetist.DisplayLayout.Override.RowSpacingBefore = 2
        Appearance13.BackColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Appearance13.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance13.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance13.ForeColor = System.Drawing.Color.Black
        Me.grdAnesthetist.DisplayLayout.Override.SelectedRowAppearance = Appearance13
        Me.grdAnesthetist.DisplayLayout.RowConnectorColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Me.grdAnesthetist.DisplayLayout.RowConnectorStyle = Infragistics.Win.UltraWinGrid.RowConnectorStyle.Solid
        Me.grdAnesthetist.Dock = System.Windows.Forms.DockStyle.Right
        Me.grdAnesthetist.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!)
        Me.grdAnesthetist.Location = New System.Drawing.Point(1100, 0)
        Me.grdAnesthetist.Name = "grdAnesthetist"
        Me.grdAnesthetist.Size = New System.Drawing.Size(208, 443)
        Me.grdAnesthetist.TabIndex = 20
        '
        'dsAnesthetists
        '
        UltraDataColumn16.DataType = GetType(Integer)
        Me.dsAnesthetists.Band.Columns.AddRange(New Object() {UltraDataColumn15, UltraDataColumn16})
        Me.dsAnesthetists.Band.Key = "opeation"
        '
        'pnlContent
        '
        Me.pnlContent.Controls.Add(Me.grdResult)
        Me.pnlContent.Controls.Add(Me.UltraSplitter1)
        Me.pnlContent.Controls.Add(Me.grdAnesthetist)
        Me.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlContent.Location = New System.Drawing.Point(0, 34)
        Me.pnlContent.Name = "pnlContent"
        Me.pnlContent.Size = New System.Drawing.Size(1308, 443)
        Me.pnlContent.TabIndex = 21
        '
        'UltraSplitter1
        '
        Me.UltraSplitter1.BackColor = System.Drawing.SystemColors.Control
        Me.UltraSplitter1.Dock = System.Windows.Forms.DockStyle.Right
        Me.UltraSplitter1.Location = New System.Drawing.Point(1090, 0)
        Me.UltraSplitter1.Name = "UltraSplitter1"
        Me.UltraSplitter1.RestoreExtent = 229
        Me.UltraSplitter1.Size = New System.Drawing.Size(10, 443)
        Me.UltraSplitter1.TabIndex = 21
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.lblTitle)
        Me.Panel1.Controls.Add(Me.Panel2)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1308, 34)
        Me.Panel1.TabIndex = 22
        '
        'lblTitle
        '
        Appearance17.TextHAlignAsString = "Center"
        Appearance17.TextVAlignAsString = "Middle"
        Me.lblTitle.Appearance = Appearance17
        Me.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblTitle.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.Location = New System.Drawing.Point(193, 0)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(1115, 34)
        Me.lblTitle.TabIndex = 19
        Me.lblTitle.Text = "麻醉統計表"
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.cboAnesthetist)
        Me.Panel2.Controls.Add(Me.UltraLabel1)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(193, 34)
        Me.Panel2.TabIndex = 20
        '
        'cboAnesthetist
        '
        Appearance1.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.cboAnesthetist.Appearance = Appearance1
        Me.cboAnesthetist.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.cboAnesthetist.Dock = System.Windows.Forms.DockStyle.Fill
        Me.cboAnesthetist.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cboAnesthetist.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.cboAnesthetist.Location = New System.Drawing.Point(86, 0)
        Me.cboAnesthetist.Name = "cboAnesthetist"
        Me.cboAnesthetist.Size = New System.Drawing.Size(107, 26)
        Me.cboAnesthetist.TabIndex = 23
        '
        'UltraLabel1
        '
        Appearance40.TextHAlignAsString = "Center"
        Appearance40.TextVAlignAsString = "Middle"
        Me.UltraLabel1.Appearance = Appearance40
        Me.UltraLabel1.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel1.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel1.Name = "UltraLabel1"
        Me.UltraLabel1.Size = New System.Drawing.Size(86, 34)
        Me.UltraLabel1.TabIndex = 21
        Me.UltraLabel1.Text = "麻醉師"
        '
        'uc麻醉統計表
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.pnlContent)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "uc麻醉統計表"
        Me.Size = New System.Drawing.Size(1308, 477)
        CType(Me.dsAnesthesia, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.grdResult, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.grdAnesthetist, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsAnesthetists, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlContent.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        CType(Me.cboAnesthetist, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents dsAnesthesia As UltraDataSource
    Friend WithEvents bwLoad As System.ComponentModel.BackgroundWorker
    Friend WithEvents grdResult As UltraGrid
    Friend WithEvents grdAnesthetist As UltraGrid
    Friend WithEvents dsAnesthetists As UltraDataSource
    Friend WithEvents pnlContent As Panel
    Friend WithEvents UltraSplitter1 As Infragistics.Win.Misc.UltraSplitter
    Friend WithEvents Panel1 As Panel
    Friend WithEvents lblTitle As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents cboAnesthetist As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
End Class
