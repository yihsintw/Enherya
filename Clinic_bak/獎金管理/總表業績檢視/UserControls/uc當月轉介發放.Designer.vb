<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class uc當月轉介發放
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
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(uc當月轉介發放))
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataBand1 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("Detail")
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ItemNo")
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ItemName")
        Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ItemPrice")
        Dim UltraDataColumn4 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("InitReferral")
        Dim UltraDataColumn5 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ReferralRate")
        Dim UltraDataColumn6 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ReferralAmount")
        Dim UltraDataColumn7 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("IssueDate")
        Dim UltraDataColumn8 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ReferralUserName")
        Dim UltraDataColumn9 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("CustName")
        Dim UltraDataColumn10 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("OrderNum")
        Dim UltraDataColumn11 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("SalePrice")
        Dim UltraDataColumn12 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ReferralRate")
        Dim UltraDataColumn13 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ReferralAmount")
        Dim UltraDataColumn14 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ReferralCondition")
        Dim UltraDataColumn15 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("InitReferral")
        Dim Appearance124 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Referral", -1)
        Dim UltraGridColumn17 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("IssueDate", -1, Nothing, 0, Infragistics.Win.UltraWinGrid.SortIndicator.Ascending, False)
        Dim Appearance38 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance39 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn18 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ReferralUserName")
        Dim Appearance40 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance41 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn19 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("CustName")
        Dim Appearance42 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance43 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn20 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("OrderNum")
        Dim Appearance44 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance45 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn21 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("SalePrice")
        Dim Appearance46 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance47 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn22 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ReferralRate")
        Dim Appearance48 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance49 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn23 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ReferralAmount")
        Dim Appearance50 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance51 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn24 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ReferralCondition")
        Dim Appearance52 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance53 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn25 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("InitReferral")
        Dim Appearance54 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance55 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn26 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Detail")
        Dim SummarySettings1 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "SalePrice", 4, True, "Referral", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "SalePrice", 4, True)
        Dim Appearance56 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance57 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings2 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "ReferralAmount", 6, True, "Referral", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "ReferralAmount", 6, True)
        Dim Appearance58 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance59 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand2 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Detail", 0)
        Dim UltraGridColumn27 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ItemNo")
        Dim UltraGridColumn28 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ItemName")
        Dim UltraGridColumn29 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ItemPrice")
        Dim Appearance60 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance61 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn30 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("InitReferral")
        Dim Appearance62 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance63 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn31 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ReferralRate")
        Dim Appearance64 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance65 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn32 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ReferralAmount")
        Dim Appearance66 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance67 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings3 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "ItemPrice", 2, True, "Detail", 1, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "ItemPrice", 2, True)
        Dim Appearance68 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance69 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings4 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "ReferralAmount", 5, True, "Detail", 1, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "ReferralAmount", 5, True)
        Dim Appearance70 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance71 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance143 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance144 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance145 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance146 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance147 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.chkMonthEnabled = New Infragistics.Win.UltraWinEditors.UltraCheckEditor()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.dsResult = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.grdResult = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.bwUpdateGroupBonus = New System.ComponentModel.BackgroundWorker()
        Me.Panel1.SuspendLayout()
        CType(Me.chkMonthEnabled, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsResult, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.grdResult, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.chkMonthEnabled)
        Me.Panel1.Controls.Add(Me.UltraLabel2)
        Me.Panel1.Controls.Add(Me.UltraLabel1)
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Name = "Panel1"
        '
        'chkMonthEnabled
        '
        resources.ApplyResources(Appearance2.FontData, "Appearance2.FontData")
        resources.ApplyResources(Appearance2, "Appearance2")
        Appearance2.ForceApplyResources = "FontData|"
        Me.chkMonthEnabled.Appearance = Appearance2
        Me.chkMonthEnabled.CheckAlign = System.Drawing.ContentAlignment.MiddleCenter
        resources.ApplyResources(Me.chkMonthEnabled, "chkMonthEnabled")
        Me.chkMonthEnabled.Name = "chkMonthEnabled"
        '
        'UltraLabel2
        '
        Appearance1.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(187, Byte), Integer), CType(CType(187, Byte), Integer))
        resources.ApplyResources(Appearance1, "Appearance1")
        resources.ApplyResources(Appearance1.FontData, "Appearance1.FontData")
        Appearance1.ForceApplyResources = "FontData|"
        Me.UltraLabel2.Appearance = Appearance1
        resources.ApplyResources(Me.UltraLabel2, "UltraLabel2")
        Me.UltraLabel2.Name = "UltraLabel2"
        '
        'UltraLabel1
        '
        resources.ApplyResources(Appearance3, "Appearance3")
        resources.ApplyResources(Appearance3.FontData, "Appearance3.FontData")
        Appearance3.ForceApplyResources = "FontData|"
        Me.UltraLabel1.Appearance = Appearance3
        resources.ApplyResources(Me.UltraLabel1, "UltraLabel1")
        Me.UltraLabel1.Name = "UltraLabel1"
        '
        'dsResult
        '
        UltraDataColumn3.DataType = GetType(Integer)
        UltraDataColumn4.DataType = GetType(Boolean)
        UltraDataColumn5.DataType = GetType(Double)
        UltraDataColumn6.DataType = GetType(Integer)
        UltraDataBand1.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3, UltraDataColumn4, UltraDataColumn5, UltraDataColumn6})
        Me.dsResult.Band.ChildBands.AddRange(New Object() {UltraDataBand1})
        UltraDataColumn7.DataType = GetType(Date)
        UltraDataColumn11.DataType = GetType(Integer)
        UltraDataColumn12.DataType = GetType(Double)
        UltraDataColumn13.DataType = GetType(Integer)
        UltraDataColumn14.DataType = GetType(Integer)
        UltraDataColumn15.DataType = GetType(Boolean)
        Me.dsResult.Band.Columns.AddRange(New Object() {UltraDataColumn7, UltraDataColumn8, UltraDataColumn9, UltraDataColumn10, UltraDataColumn11, UltraDataColumn12, UltraDataColumn13, UltraDataColumn14, UltraDataColumn15})
        Me.dsResult.Band.Key = "Referral"
        '
        'grdResult
        '
        Me.grdResult.DataSource = Me.dsResult
        Appearance124.BackColor = System.Drawing.Color.White
        Appearance124.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance124.BackGradientStyle = Infragistics.Win.GradientStyle.ForwardDiagonal
        resources.ApplyResources(Appearance124, "Appearance124")
        resources.ApplyResources(Appearance124.FontData, "Appearance124.FontData")
        Appearance124.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Appearance = Appearance124
        UltraGridColumn17.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance38, "Appearance38")
        resources.ApplyResources(Appearance38.FontData, "Appearance38.FontData")
        Appearance38.ForceApplyResources = "FontData|"
        UltraGridColumn17.CellAppearance = Appearance38
        resources.ApplyResources(Appearance39, "Appearance39")
        resources.ApplyResources(Appearance39.FontData, "Appearance39.FontData")
        Appearance39.ForceApplyResources = "FontData|"
        UltraGridColumn17.Header.Appearance = Appearance39
        resources.ApplyResources(UltraGridColumn17.Header, "UltraGridColumn17.Header")
        UltraGridColumn17.Header.VisiblePosition = 7
        UltraGridColumn17.RowLayoutColumnInfo.OriginX = 0
        UltraGridColumn17.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn17.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(148, 0)
        UltraGridColumn17.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn17.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn17.ForceApplyResources = "Header"
        UltraGridColumn18.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance40, "Appearance40")
        resources.ApplyResources(Appearance40.FontData, "Appearance40.FontData")
        Appearance40.ForceApplyResources = "FontData|"
        UltraGridColumn18.CellAppearance = Appearance40
        resources.ApplyResources(Appearance41, "Appearance41")
        resources.ApplyResources(Appearance41.FontData, "Appearance41.FontData")
        Appearance41.ForceApplyResources = "FontData|"
        UltraGridColumn18.Header.Appearance = Appearance41
        resources.ApplyResources(UltraGridColumn18.Header, "UltraGridColumn18.Header")
        UltraGridColumn18.Header.VisiblePosition = 0
        UltraGridColumn18.RowLayoutColumnInfo.OriginX = 2
        UltraGridColumn18.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn18.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(192, 0)
        UltraGridColumn18.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn18.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn18.ForceApplyResources = "Header"
        UltraGridColumn19.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance42, "Appearance42")
        resources.ApplyResources(Appearance42.FontData, "Appearance42.FontData")
        Appearance42.ForceApplyResources = "FontData|"
        UltraGridColumn19.CellAppearance = Appearance42
        resources.ApplyResources(Appearance43, "Appearance43")
        resources.ApplyResources(Appearance43.FontData, "Appearance43.FontData")
        Appearance43.ForceApplyResources = "FontData|"
        UltraGridColumn19.Header.Appearance = Appearance43
        resources.ApplyResources(UltraGridColumn19.Header, "UltraGridColumn19.Header")
        UltraGridColumn19.Header.VisiblePosition = 1
        UltraGridColumn19.RowLayoutColumnInfo.OriginX = 4
        UltraGridColumn19.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn19.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn19.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn19.ForceApplyResources = "Header"
        UltraGridColumn20.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance44, "Appearance44")
        resources.ApplyResources(Appearance44.FontData, "Appearance44.FontData")
        Appearance44.ForceApplyResources = "FontData|"
        UltraGridColumn20.CellAppearance = Appearance44
        resources.ApplyResources(Appearance45, "Appearance45")
        resources.ApplyResources(Appearance45.FontData, "Appearance45.FontData")
        Appearance45.ForceApplyResources = "FontData|"
        UltraGridColumn20.Header.Appearance = Appearance45
        resources.ApplyResources(UltraGridColumn20.Header, "UltraGridColumn20.Header")
        UltraGridColumn20.Header.VisiblePosition = 2
        UltraGridColumn20.RowLayoutColumnInfo.OriginX = 6
        UltraGridColumn20.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn20.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn20.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn20.ForceApplyResources = "Header"
        UltraGridColumn21.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance46, "Appearance46")
        resources.ApplyResources(Appearance46.FontData, "Appearance46.FontData")
        Appearance46.ForceApplyResources = "FontData|"
        UltraGridColumn21.CellAppearance = Appearance46
        resources.ApplyResources(UltraGridColumn21, "UltraGridColumn21")
        resources.ApplyResources(Appearance47, "Appearance47")
        resources.ApplyResources(Appearance47.FontData, "Appearance47.FontData")
        Appearance47.ForceApplyResources = "FontData|"
        UltraGridColumn21.Header.Appearance = Appearance47
        resources.ApplyResources(UltraGridColumn21.Header, "UltraGridColumn21.Header")
        UltraGridColumn21.Header.VisiblePosition = 3
        UltraGridColumn21.RowLayoutColumnInfo.OriginX = 8
        UltraGridColumn21.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn21.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(171, 0)
        UltraGridColumn21.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn21.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn21.ForceApplyResources = "|Header"
        UltraGridColumn22.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance48, "Appearance48")
        resources.ApplyResources(Appearance48.FontData, "Appearance48.FontData")
        Appearance48.ForceApplyResources = "FontData|"
        UltraGridColumn22.CellAppearance = Appearance48
        resources.ApplyResources(UltraGridColumn22, "UltraGridColumn22")
        resources.ApplyResources(Appearance49, "Appearance49")
        resources.ApplyResources(Appearance49.FontData, "Appearance49.FontData")
        Appearance49.ForceApplyResources = "FontData|"
        UltraGridColumn22.Header.Appearance = Appearance49
        resources.ApplyResources(UltraGridColumn22.Header, "UltraGridColumn22.Header")
        UltraGridColumn22.Header.VisiblePosition = 4
        UltraGridColumn22.RowLayoutColumnInfo.OriginX = 12
        UltraGridColumn22.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn22.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn22.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn22.ForceApplyResources = "|Header"
        UltraGridColumn23.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance50, "Appearance50")
        resources.ApplyResources(Appearance50.FontData, "Appearance50.FontData")
        Appearance50.ForceApplyResources = "FontData|"
        UltraGridColumn23.CellAppearance = Appearance50
        resources.ApplyResources(UltraGridColumn23, "UltraGridColumn23")
        resources.ApplyResources(Appearance51, "Appearance51")
        resources.ApplyResources(Appearance51.FontData, "Appearance51.FontData")
        Appearance51.ForceApplyResources = "FontData|"
        UltraGridColumn23.Header.Appearance = Appearance51
        resources.ApplyResources(UltraGridColumn23.Header, "UltraGridColumn23.Header")
        UltraGridColumn23.Header.VisiblePosition = 5
        UltraGridColumn23.RowLayoutColumnInfo.OriginX = 14
        UltraGridColumn23.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn23.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(100, 0)
        UltraGridColumn23.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn23.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn23.ForceApplyResources = "|Header"
        UltraGridColumn24.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance52, "Appearance52")
        resources.ApplyResources(Appearance52.FontData, "Appearance52.FontData")
        Appearance52.ForceApplyResources = "FontData|"
        UltraGridColumn24.CellAppearance = Appearance52
        resources.ApplyResources(Appearance53, "Appearance53")
        resources.ApplyResources(Appearance53.FontData, "Appearance53.FontData")
        Appearance53.ForceApplyResources = "FontData|"
        UltraGridColumn24.Header.Appearance = Appearance53
        resources.ApplyResources(UltraGridColumn24.Header, "UltraGridColumn24.Header")
        UltraGridColumn24.Header.VisiblePosition = 6
        UltraGridColumn24.RowLayoutColumnInfo.OriginX = 16
        UltraGridColumn24.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn24.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(75, 0)
        UltraGridColumn24.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn24.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn24.ForceApplyResources = "Header"
        UltraGridColumn25.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance54, "Appearance54")
        resources.ApplyResources(Appearance54.FontData, "Appearance54.FontData")
        Appearance54.ForceApplyResources = "FontData|"
        UltraGridColumn25.CellAppearance = Appearance54
        resources.ApplyResources(Appearance55, "Appearance55")
        resources.ApplyResources(Appearance55.FontData, "Appearance55.FontData")
        Appearance55.ForceApplyResources = "FontData|"
        UltraGridColumn25.Header.Appearance = Appearance55
        resources.ApplyResources(UltraGridColumn25.Header, "UltraGridColumn25.Header")
        UltraGridColumn25.Header.VisiblePosition = 8
        UltraGridColumn25.RowLayoutColumnInfo.OriginX = 10
        UltraGridColumn25.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn25.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(69, 0)
        UltraGridColumn25.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn25.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn25.ForceApplyResources = "Header"
        UltraGridColumn26.Header.VisiblePosition = 9
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn17, UltraGridColumn18, UltraGridColumn19, UltraGridColumn20, UltraGridColumn21, UltraGridColumn22, UltraGridColumn23, UltraGridColumn24, UltraGridColumn25, UltraGridColumn26})
        UltraGridBand1.Header.Caption = resources.GetString("resource.Caption")
        UltraGridBand1.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[True]
        UltraGridBand1.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
        UltraGridBand1.Override.SummaryDisplayArea = Infragistics.Win.UltraWinGrid.SummaryDisplayAreas.Bottom
        UltraGridBand1.RowLayoutStyle = Infragistics.Win.UltraWinGrid.RowLayoutStyle.ColumnLayout
        resources.ApplyResources(Appearance56, "Appearance56")
        resources.ApplyResources(Appearance56.FontData, "Appearance56.FontData")
        Appearance56.ForceApplyResources = "FontData|"
        SummarySettings1.Appearance = Appearance56
        SummarySettings1.DisplayFormat = "{0:#,##0}"
        resources.ApplyResources(Appearance57.FontData, "Appearance57.FontData")
        resources.ApplyResources(Appearance57, "Appearance57")
        Appearance57.ForceApplyResources = "FontData|"
        SummarySettings1.GroupBySummaryValueAppearance = Appearance57
        resources.ApplyResources(Appearance58, "Appearance58")
        resources.ApplyResources(Appearance58.FontData, "Appearance58.FontData")
        Appearance58.ForceApplyResources = "FontData|"
        SummarySettings2.Appearance = Appearance58
        SummarySettings2.DisplayFormat = "{0:#,##0}"
        resources.ApplyResources(Appearance59.FontData, "Appearance59.FontData")
        resources.ApplyResources(Appearance59, "Appearance59")
        Appearance59.ForceApplyResources = "FontData|"
        SummarySettings2.GroupBySummaryValueAppearance = Appearance59
        UltraGridBand1.Summaries.AddRange(New Infragistics.Win.UltraWinGrid.SummarySettings() {SummarySettings1, SummarySettings2})
        resources.ApplyResources(UltraGridBand1, "UltraGridBand1")
        UltraGridColumn27.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn27.Header, "UltraGridColumn27.Header")
        UltraGridColumn27.Header.VisiblePosition = 0
        UltraGridColumn27.ForceApplyResources = "Header"
        UltraGridColumn28.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn28.Header, "UltraGridColumn28.Header")
        UltraGridColumn28.Header.VisiblePosition = 1
        UltraGridColumn28.Width = 271
        UltraGridColumn28.ForceApplyResources = "Header"
        UltraGridColumn29.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance60, "Appearance60")
        resources.ApplyResources(Appearance60.FontData, "Appearance60.FontData")
        Appearance60.ForceApplyResources = "FontData|"
        UltraGridColumn29.CellAppearance = Appearance60
        resources.ApplyResources(UltraGridColumn29, "UltraGridColumn29")
        resources.ApplyResources(Appearance61, "Appearance61")
        resources.ApplyResources(Appearance61.FontData, "Appearance61.FontData")
        Appearance61.ForceApplyResources = "FontData|"
        UltraGridColumn29.Header.Appearance = Appearance61
        resources.ApplyResources(UltraGridColumn29.Header, "UltraGridColumn29.Header")
        UltraGridColumn29.Header.VisiblePosition = 2
        UltraGridColumn29.Width = 92
        UltraGridColumn29.ForceApplyResources = "|Header"
        UltraGridColumn30.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance62, "Appearance62")
        resources.ApplyResources(Appearance62.FontData, "Appearance62.FontData")
        Appearance62.ForceApplyResources = "FontData|"
        UltraGridColumn30.CellAppearance = Appearance62
        resources.ApplyResources(Appearance63, "Appearance63")
        resources.ApplyResources(Appearance63.FontData, "Appearance63.FontData")
        Appearance63.ForceApplyResources = "FontData|"
        UltraGridColumn30.Header.Appearance = Appearance63
        resources.ApplyResources(UltraGridColumn30.Header, "UltraGridColumn30.Header")
        UltraGridColumn30.Header.VisiblePosition = 3
        UltraGridColumn30.Width = 57
        UltraGridColumn30.ForceApplyResources = "Header"
        UltraGridColumn31.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance64, "Appearance64")
        resources.ApplyResources(Appearance64.FontData, "Appearance64.FontData")
        Appearance64.ForceApplyResources = "FontData|"
        UltraGridColumn31.CellAppearance = Appearance64
        resources.ApplyResources(UltraGridColumn31, "UltraGridColumn31")
        resources.ApplyResources(Appearance65, "Appearance65")
        resources.ApplyResources(Appearance65.FontData, "Appearance65.FontData")
        Appearance65.ForceApplyResources = "FontData|"
        UltraGridColumn31.Header.Appearance = Appearance65
        resources.ApplyResources(UltraGridColumn31.Header, "UltraGridColumn31.Header")
        UltraGridColumn31.Header.VisiblePosition = 4
        UltraGridColumn31.Width = 73
        UltraGridColumn31.ForceApplyResources = "|Header"
        UltraGridColumn32.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance66, "Appearance66")
        resources.ApplyResources(Appearance66.FontData, "Appearance66.FontData")
        Appearance66.ForceApplyResources = "FontData|"
        UltraGridColumn32.CellAppearance = Appearance66
        resources.ApplyResources(UltraGridColumn32, "UltraGridColumn32")
        resources.ApplyResources(Appearance67, "Appearance67")
        resources.ApplyResources(Appearance67.FontData, "Appearance67.FontData")
        Appearance67.ForceApplyResources = "FontData|"
        UltraGridColumn32.Header.Appearance = Appearance67
        resources.ApplyResources(UltraGridColumn32.Header, "UltraGridColumn32.Header")
        UltraGridColumn32.Header.VisiblePosition = 5
        UltraGridColumn32.Width = 89
        UltraGridColumn32.ForceApplyResources = "|Header"
        UltraGridBand2.Columns.AddRange(New Object() {UltraGridColumn27, UltraGridColumn28, UltraGridColumn29, UltraGridColumn30, UltraGridColumn31, UltraGridColumn32})
        resources.ApplyResources(Appearance68, "Appearance68")
        resources.ApplyResources(Appearance68.FontData, "Appearance68.FontData")
        Appearance68.ForceApplyResources = "FontData|"
        SummarySettings3.Appearance = Appearance68
        SummarySettings3.DisplayFormat = "{0:#,##0}"
        resources.ApplyResources(Appearance69.FontData, "Appearance69.FontData")
        resources.ApplyResources(Appearance69, "Appearance69")
        Appearance69.ForceApplyResources = "FontData|"
        SummarySettings3.GroupBySummaryValueAppearance = Appearance69
        resources.ApplyResources(Appearance70, "Appearance70")
        resources.ApplyResources(Appearance70.FontData, "Appearance70.FontData")
        Appearance70.ForceApplyResources = "FontData|"
        SummarySettings4.Appearance = Appearance70
        SummarySettings4.DisplayFormat = "{0:#,##0}"
        resources.ApplyResources(Appearance71.FontData, "Appearance71.FontData")
        resources.ApplyResources(Appearance71, "Appearance71")
        Appearance71.ForceApplyResources = "FontData|"
        SummarySettings4.GroupBySummaryValueAppearance = Appearance71
        UltraGridBand2.Summaries.AddRange(New Infragistics.Win.UltraWinGrid.SummarySettings() {SummarySettings3, SummarySettings4})
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand2)
        Me.grdResult.DisplayLayout.InterBandSpacing = 10
        Appearance143.BackColor = System.Drawing.Color.Transparent
        resources.ApplyResources(Appearance143.FontData, "Appearance143.FontData")
        resources.ApplyResources(Appearance143, "Appearance143")
        Appearance143.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.CardAreaAppearance = Appearance143
        Appearance144.BackColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance144.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Appearance144.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance144.ForeColor = System.Drawing.Color.Black
        resources.ApplyResources(Appearance144, "Appearance144")
        Appearance144.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        resources.ApplyResources(Appearance144.FontData, "Appearance144.FontData")
        Appearance144.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.HeaderAppearance = Appearance144
        Appearance145.BorderColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        resources.ApplyResources(Appearance145.FontData, "Appearance145.FontData")
        resources.ApplyResources(Appearance145, "Appearance145")
        Appearance145.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.RowAppearance = Appearance145
        Appearance146.BackColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance146.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Appearance146.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance146.FontData, "Appearance146.FontData")
        resources.ApplyResources(Appearance146, "Appearance146")
        Appearance146.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.RowSelectorAppearance = Appearance146
        Me.grdResult.DisplayLayout.Override.RowSelectorWidth = 12
        Me.grdResult.DisplayLayout.Override.RowSpacingBefore = 2
        Appearance147.BackColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Appearance147.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance147.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance147.ForeColor = System.Drawing.Color.Black
        resources.ApplyResources(Appearance147.FontData, "Appearance147.FontData")
        resources.ApplyResources(Appearance147, "Appearance147")
        Appearance147.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.SelectedRowAppearance = Appearance147
        Me.grdResult.DisplayLayout.RowConnectorColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Me.grdResult.DisplayLayout.RowConnectorStyle = Infragistics.Win.UltraWinGrid.RowConnectorStyle.Solid
        resources.ApplyResources(Me.grdResult, "grdResult")
        Me.grdResult.Name = "grdResult"
        '
        'bwUpdateGroupBonus
        '
        '
        'uc當月轉介發放
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.grdResult)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "uc當月轉介發放"
        Me.Panel1.ResumeLayout(False)
        CType(Me.chkMonthEnabled, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsResult, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.grdResult, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents dsResult As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents grdResult As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents chkMonthEnabled As Infragistics.Win.UltraWinEditors.UltraCheckEditor
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents bwUpdateGroupBonus As System.ComponentModel.BackgroundWorker
End Class
