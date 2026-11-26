<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frm資料庫工具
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm資料庫工具))
        Dim Appearance80 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("NewCust", -1)
        Dim UltraGridColumn1 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("PaymentDate")
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn2 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("CustName")
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn3 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Amount")
        Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn4 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("OrderNum")
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn5 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("NotMatched")
        Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn6 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Action")
        Dim Appearance21 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance22 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn7 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Comment")
        Dim Appearance23 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance24 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn8 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("IsChecked")
        Dim UltraGridColumn9 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("RowNum")
        Dim Appearance25 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance26 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance30 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings1 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "Amount", 2, True, "NewCust", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "Amount", 2, True)
        Dim Appearance31 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance33 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance112 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance113 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance114 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance115 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("PaymentDate")
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("CustName")
        Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("Amount")
        Dim UltraDataColumn4 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("OrderNum")
        Dim UltraDataColumn5 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("NotMatched")
        Dim UltraDataColumn6 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("Action")
        Dim UltraDataColumn7 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("Comment")
        Dim UltraDataColumn8 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("IsChecked")
        Dim UltraDataColumn9 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("RowNum")
        Dim Appearance87 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance125 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance110 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance58 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance88 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance89 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance90 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance91 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance92 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance93 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance36 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand2 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("NewCust", -1)
        Dim UltraGridColumn10 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("OrderDate")
        Dim Appearance37 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance38 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn11 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("OrderNum")
        Dim Appearance39 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance40 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn12 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("CustName")
        Dim Appearance42 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance43 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn13 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("PaymentType")
        Dim Appearance44 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance45 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn14 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Amount")
        Dim Appearance48 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance49 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn15 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("PayEmpName")
        Dim Appearance50 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn16 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("CreateDate")
        Dim Appearance51 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn17 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("IsChecked")
        Dim UltraGridColumn18 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("RowNum")
        Dim Appearance52 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance53 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn19 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("OrderEmpName")
        Dim Appearance54 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance55 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings2 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "Amount", 4, True, "NewCust", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "Amount", 4, True)
        Dim Appearance57 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance61 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance10 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn10 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("OrderDate")
        Dim UltraDataColumn11 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("OrderNum")
        Dim UltraDataColumn12 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("CustName")
        Dim UltraDataColumn13 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("PaymentType")
        Dim UltraDataColumn14 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("Amount")
        Dim UltraDataColumn15 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("PayEmpName")
        Dim UltraDataColumn16 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("CreateDate")
        Dim UltraDataColumn17 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("IsChecked")
        Dim UltraDataColumn18 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("RowNum")
        Dim UltraDataColumn19 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("OrderEmpName")
        Dim Appearance116 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance56 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance121 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance117 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance118 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance119 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance63 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand3 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("NewCust", -1)
        Dim UltraGridColumn20 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("PaymentDate")
        Dim Appearance62 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance64 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn21 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("CustName")
        Dim Appearance65 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance66 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn22 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Amount")
        Dim Appearance67 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance68 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn23 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("OrderNum")
        Dim Appearance69 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance70 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn24 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("NotMatched")
        Dim Appearance71 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance72 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn25 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Action")
        Dim Appearance73 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance74 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn26 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Comment")
        Dim Appearance75 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance76 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn27 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("IsChecked")
        Dim UltraGridColumn28 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("RowNum")
        Dim Appearance77 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance78 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance79 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings3 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "Amount", 2, True, "NewCust", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "Amount", 2, True)
        Dim Appearance81 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance94 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance83 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance84 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance85 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance86 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn20 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("PaymentDate")
        Dim UltraDataColumn21 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("CustName")
        Dim UltraDataColumn22 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("Amount")
        Dim UltraDataColumn23 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("OrderNum")
        Dim UltraDataColumn24 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("NotMatched")
        Dim UltraDataColumn25 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("Action")
        Dim UltraDataColumn26 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("Comment")
        Dim UltraDataColumn27 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("IsChecked")
        Dim UltraDataColumn28 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("RowNum")
        Dim Appearance59 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance122 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance82 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance139 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance120 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance60 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance35 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand4 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
        Dim UltraGridColumn29 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("AppName")
        Dim Appearance95 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance96 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn30 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("EmpId")
        Dim Appearance97 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance98 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn31 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("EmpName")
        Dim Appearance99 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance100 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn32 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("MachineName")
        Dim Appearance101 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance102 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn33 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("MachineIp")
        Dim Appearance103 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance104 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn34 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("PermissionType")
        Dim Appearance105 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance106 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn35 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("AccessStatus")
        Dim Appearance107 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance108 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn36 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("AccessDateTime")
        Dim Appearance109 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance111 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn37 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Comment")
        Dim Appearance123 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance124 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance34 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance18 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance19 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance20 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn29 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("AppName")
        Dim UltraDataColumn30 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("EmpId")
        Dim UltraDataColumn31 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("EmpName")
        Dim UltraDataColumn32 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("MachineName")
        Dim UltraDataColumn33 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("MachineIp")
        Dim UltraDataColumn34 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("PermissionType")
        Dim UltraDataColumn35 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("AccessStatus")
        Dim UltraDataColumn36 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("AccessDateTime")
        Dim UltraDataColumn37 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("Comment")
        Dim Appearance32 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance28 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance29 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ValueListItem1 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem2 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem3 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem4 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem5 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance27 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance41 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraTab2 As Infragistics.Win.UltraWinTabControl.UltraTab = New Infragistics.Win.UltraWinTabControl.UltraTab()
        Dim UltraTab3 As Infragistics.Win.UltraWinTabControl.UltraTab = New Infragistics.Win.UltraWinTabControl.UltraTab()
        Dim UltraTab4 As Infragistics.Win.UltraWinTabControl.UltraTab = New Infragistics.Win.UltraWinTabControl.UltraTab()
        Dim UltraTab1 As Infragistics.Win.UltraWinTabControl.UltraTab = New Infragistics.Win.UltraWinTabControl.UltraTab()
        Dim Appearance46 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("UltraToolbar1")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("關閉")
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("關閉")
        Dim Appearance47 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool4 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("稽查工具")
        Me.UltraTabPageControl2 = New Infragistics.Win.UltraWinTabControl.UltraTabPageControl()
        Me.grdReviewFilter = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsReviewFilter = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.btnRBSpec = New Infragistics.Win.Misc.UltraButton()
        Me.btnRB = New Infragistics.Win.Misc.UltraButton()
        Me.btnExecDelPay = New Infragistics.Win.Misc.UltraButton()
        Me.btnDelete = New Infragistics.Win.Misc.UltraButton()
        Me.UltraLabel8 = New Infragistics.Win.Misc.UltraLabel()
        Me.btnSearch = New Infragistics.Win.Misc.UltraButton()
        Me.pnlOrder = New System.Windows.Forms.Panel()
        Me.txtOrderNum = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel5 = New Infragistics.Win.Misc.UltraLabel()
        Me.pnlDate = New System.Windows.Forms.Panel()
        Me.ucYM = New Clinic13.ucYearMonth()
        Me.UltraLabel6 = New Infragistics.Win.Misc.UltraLabel()
        Me.rbnSpecificDate = New System.Windows.Forms.RadioButton()
        Me.rbnDate = New System.Windows.Forms.RadioButton()
        Me.UltraLabel7 = New Infragistics.Win.Misc.UltraLabel()
        Me.btnSave = New Infragistics.Win.Misc.UltraButton()
        Me.btnPreview = New Infragistics.Win.Misc.UltraButton()
        Me.btnRestoreAll = New Infragistics.Win.Misc.UltraButton()
        Me.UltraTabPageControl3 = New Infragistics.Win.UltraWinTabControl.UltraTabPageControl()
        Me.grdDelPay = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsDelPay = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.btnRestore = New Infragistics.Win.Misc.UltraButton()
        Me.chkMoveToException = New Infragistics.Win.UltraWinEditors.UltraCheckEditor()
        Me.UltraLabel15 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel9 = New Infragistics.Win.Misc.UltraLabel()
        Me.btnLoadDelPay = New Infragistics.Win.Misc.UltraButton()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.txtOrderNumDelPay = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel10 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.dtpYrMnDelPay = New Clinic13.ucYearMonth()
        Me.rbnOrderDate = New System.Windows.Forms.RadioButton()
        Me.rbnPayDate = New System.Windows.Forms.RadioButton()
        Me.rbnNoDate = New System.Windows.Forms.RadioButton()
        Me.UltraLabel12 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraTabPageControl4 = New Infragistics.Win.UltraWinTabControl.UltraTabPageControl()
        Me.grdException = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsException = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.Panel6 = New System.Windows.Forms.Panel()
        Me.btnDelException = New Infragistics.Win.Misc.UltraButton()
        Me.UltraLabel13 = New Infragistics.Win.Misc.UltraLabel()
        Me.btnReApply = New Infragistics.Win.Misc.UltraButton()
        Me.UltraLabel11 = New Infragistics.Win.Misc.UltraLabel()
        Me.chkMoveBackList = New Infragistics.Win.UltraWinEditors.UltraCheckEditor()
        Me.UltraLabel14 = New Infragistics.Win.Misc.UltraLabel()
        Me.btnRefreshException = New Infragistics.Win.Misc.UltraButton()
        Me.UltraTabPageControl1 = New Infragistics.Win.UltraWinTabControl.UltraTabPageControl()
        Me.grdResult = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsLog = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnLoad = New Infragistics.Win.Misc.UltraButton()
        Me.txtApplicationName = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel4 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtUserName = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.cboAction = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel()
        Me.dteDateEnd = New Infragistics.Win.UltraWinEditors.UltraDateTimeEditor()
        Me.dteDateFrom = New Infragistics.Win.UltraWinEditors.UltraDateTimeEditor()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.frm使用者登入查詢_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        Me.UltraTabControl1 = New Infragistics.Win.UltraWinTabControl.UltraTabControl()
        Me.UltraTabSharedControlsPage1 = New Infragistics.Win.UltraWinTabControl.UltraTabSharedControlsPage()
        Me.bwLoad = New System.ComponentModel.BackgroundWorker()
        Me.bwImport = New System.ComponentModel.BackgroundWorker()
        Me.bwParsing = New System.ComponentModel.BackgroundWorker()
        Me.bwUpdateImport = New System.ComponentModel.BackgroundWorker()
        Me.bwSearch = New System.ComponentModel.BackgroundWorker()
        Me.bwLoadDelPay = New System.ComponentModel.BackgroundWorker()
        Me.bwRestoreDelPay = New System.ComponentModel.BackgroundWorker()
        Me.bwExecDelPay = New System.ComponentModel.BackgroundWorker()
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me._frm使用者登入查詢_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frm使用者登入查詢_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frm使用者登入查詢_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frm使用者登入查詢_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.bwRestoreAll = New System.ComponentModel.BackgroundWorker()
        Me.bwLoadException = New System.ComponentModel.BackgroundWorker()
        Me.bwDelException = New System.ComponentModel.BackgroundWorker()
        Me.bwApplyException = New System.ComponentModel.BackgroundWorker()
        Me.bwParsingSpec = New System.ComponentModel.BackgroundWorker()
        Me.UltraTabPageControl2.SuspendLayout()
        CType(Me.grdReviewFilter, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsReviewFilter, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        Me.pnlOrder.SuspendLayout()
        CType(Me.txtOrderNum, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlDate.SuspendLayout()
        Me.UltraTabPageControl3.SuspendLayout()
        CType(Me.grdDelPay, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsDelPay, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel3.SuspendLayout()
        CType(Me.chkMoveToException, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel4.SuspendLayout()
        CType(Me.txtOrderNumDelPay, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel5.SuspendLayout()
        Me.UltraTabPageControl4.SuspendLayout()
        CType(Me.grdException, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsException, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel6.SuspendLayout()
        CType(Me.chkMoveBackList, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.UltraTabPageControl1.SuspendLayout()
        CType(Me.grdResult, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsLog, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.txtApplicationName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtUserName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cboAction, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dteDateEnd, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dteDateFrom, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.frm使用者登入查詢_Fill_Panel.ClientArea.SuspendLayout()
        Me.frm使用者登入查詢_Fill_Panel.SuspendLayout()
        CType(Me.UltraTabControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.UltraTabControl1.SuspendLayout()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'UltraTabPageControl2
        '
        Me.UltraTabPageControl2.Controls.Add(Me.grdReviewFilter)
        Me.UltraTabPageControl2.Controls.Add(Me.Panel2)
        resources.ApplyResources(Me.UltraTabPageControl2, "UltraTabPageControl2")
        Me.UltraTabPageControl2.Name = "UltraTabPageControl2"
        '
        'grdReviewFilter
        '
        Me.grdReviewFilter.DataSource = Me.dsReviewFilter
        Appearance80.BackColor = System.Drawing.Color.White
        resources.ApplyResources(Appearance80.FontData, "Appearance80.FontData")
        resources.ApplyResources(Appearance80, "Appearance80")
        Appearance80.ForceApplyResources = "FontData|"
        Me.grdReviewFilter.DisplayLayout.Appearance = Appearance80
        UltraGridColumn1.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance2, "Appearance2")
        Appearance2.ForceApplyResources = ""
        UltraGridColumn1.CellAppearance = Appearance2
        resources.ApplyResources(Appearance4, "Appearance4")
        Appearance4.ForceApplyResources = ""
        UltraGridColumn1.Header.Appearance = Appearance4
        resources.ApplyResources(UltraGridColumn1.Header, "UltraGridColumn1.Header")
        UltraGridColumn1.Header.VisiblePosition = 2
        UltraGridColumn1.Width = 151
        UltraGridColumn1.ForceApplyResources = "Header"
        UltraGridColumn2.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance5, "Appearance5")
        Appearance5.ForceApplyResources = ""
        UltraGridColumn2.CellAppearance = Appearance5
        resources.ApplyResources(Appearance6, "Appearance6")
        Appearance6.ForceApplyResources = ""
        UltraGridColumn2.Header.Appearance = Appearance6
        resources.ApplyResources(UltraGridColumn2.Header, "UltraGridColumn2.Header")
        UltraGridColumn2.Header.VisiblePosition = 5
        UltraGridColumn2.Hidden = True
        UltraGridColumn2.Width = 134
        UltraGridColumn2.ForceApplyResources = "Header"
        UltraGridColumn3.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance7, "Appearance7")
        Appearance7.ForceApplyResources = ""
        UltraGridColumn3.CellAppearance = Appearance7
        resources.ApplyResources(Appearance8, "Appearance8")
        Appearance8.ForceApplyResources = ""
        UltraGridColumn3.Header.Appearance = Appearance8
        resources.ApplyResources(UltraGridColumn3.Header, "UltraGridColumn3.Header")
        UltraGridColumn3.Header.VisiblePosition = 4
        UltraGridColumn3.Width = 152
        UltraGridColumn3.ForceApplyResources = "Header"
        UltraGridColumn4.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance11, "Appearance11")
        Appearance11.ForceApplyResources = ""
        UltraGridColumn4.CellAppearance = Appearance11
        resources.ApplyResources(Appearance12, "Appearance12")
        Appearance12.ForceApplyResources = ""
        UltraGridColumn4.Header.Appearance = Appearance12
        resources.ApplyResources(UltraGridColumn4.Header, "UltraGridColumn4.Header")
        UltraGridColumn4.Header.VisiblePosition = 3
        UltraGridColumn4.Width = 138
        UltraGridColumn4.ForceApplyResources = "Header"
        UltraGridColumn5.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance16, "Appearance16")
        Appearance16.ForceApplyResources = ""
        UltraGridColumn5.CellAppearance = Appearance16
        resources.ApplyResources(Appearance17, "Appearance17")
        Appearance17.ForceApplyResources = ""
        UltraGridColumn5.Header.Appearance = Appearance17
        resources.ApplyResources(UltraGridColumn5.Header, "UltraGridColumn5.Header")
        UltraGridColumn5.Header.VisiblePosition = 6
        UltraGridColumn5.Width = 78
        UltraGridColumn5.ForceApplyResources = "Header"
        UltraGridColumn6.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance21, "Appearance21")
        Appearance21.ForceApplyResources = ""
        UltraGridColumn6.CellAppearance = Appearance21
        resources.ApplyResources(Appearance22, "Appearance22")
        Appearance22.ForceApplyResources = ""
        UltraGridColumn6.Header.Appearance = Appearance22
        resources.ApplyResources(UltraGridColumn6.Header, "UltraGridColumn6.Header")
        UltraGridColumn6.Header.VisiblePosition = 7
        UltraGridColumn6.Hidden = True
        UltraGridColumn6.Width = 229
        UltraGridColumn6.ForceApplyResources = "Header"
        UltraGridColumn7.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance23, "Appearance23")
        Appearance23.ForceApplyResources = ""
        UltraGridColumn7.CellAppearance = Appearance23
        resources.ApplyResources(Appearance24, "Appearance24")
        Appearance24.ForceApplyResources = ""
        UltraGridColumn7.Header.Appearance = Appearance24
        resources.ApplyResources(UltraGridColumn7.Header, "UltraGridColumn7.Header")
        UltraGridColumn7.Header.VisiblePosition = 8
        UltraGridColumn7.Width = 368
        UltraGridColumn7.ForceApplyResources = "Header"
        resources.ApplyResources(UltraGridColumn8.Header, "UltraGridColumn8.Header")
        UltraGridColumn8.Header.VisiblePosition = 0
        UltraGridColumn8.Width = 30
        UltraGridColumn8.ForceApplyResources = "Header"
        UltraGridColumn9.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance25, "Appearance25")
        Appearance25.ForceApplyResources = ""
        UltraGridColumn9.CellAppearance = Appearance25
        resources.ApplyResources(Appearance26, "Appearance26")
        Appearance26.ForceApplyResources = ""
        UltraGridColumn9.Header.Appearance = Appearance26
        resources.ApplyResources(UltraGridColumn9.Header, "UltraGridColumn9.Header")
        UltraGridColumn9.Header.VisiblePosition = 1
        UltraGridColumn9.Width = 57
        UltraGridColumn9.ForceApplyResources = "Header"
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn1, UltraGridColumn2, UltraGridColumn3, UltraGridColumn4, UltraGridColumn5, UltraGridColumn6, UltraGridColumn7, UltraGridColumn8, UltraGridColumn9})
        resources.ApplyResources(Appearance30.FontData, "Appearance30.FontData")
        Appearance30.ForceApplyResources = "FontData"
        UltraGridBand1.Override.CellAppearance = Appearance30
        resources.ApplyResources(Appearance31.FontData, "Appearance31.FontData")
        resources.ApplyResources(Appearance31, "Appearance31")
        Appearance31.ForceApplyResources = "FontData|"
        SummarySettings1.Appearance = Appearance31
        SummarySettings1.DisplayFormat = "{0:#,##0}"
        SummarySettings1.GroupBySummaryValueAppearance = Appearance33
        UltraGridBand1.Summaries.AddRange(New Infragistics.Win.UltraWinGrid.SummarySettings() {SummarySettings1})
        Me.grdReviewFilter.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Appearance112.BackColor = System.Drawing.Color.Transparent
        resources.ApplyResources(Appearance112.FontData, "Appearance112.FontData")
        resources.ApplyResources(Appearance112, "Appearance112")
        Appearance112.ForceApplyResources = "FontData|"
        Me.grdReviewFilter.DisplayLayout.Override.CardAreaAppearance = Appearance112
        Appearance113.BackColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Appearance113.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(112, Byte), Integer), CType(CType(111, Byte), Integer), CType(CType(145, Byte), Integer))
        Appearance113.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance113.FontData, "Appearance113.FontData")
        Appearance113.ForeColor = System.Drawing.Color.White
        Appearance113.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        resources.ApplyResources(Appearance113, "Appearance113")
        Appearance113.ForceApplyResources = "FontData|"
        Me.grdReviewFilter.DisplayLayout.Override.HeaderAppearance = Appearance113
        Appearance114.BackColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Appearance114.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(112, Byte), Integer), CType(CType(111, Byte), Integer), CType(CType(145, Byte), Integer))
        Appearance114.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance114.FontData, "Appearance114.FontData")
        resources.ApplyResources(Appearance114, "Appearance114")
        Appearance114.ForceApplyResources = "FontData|"
        Me.grdReviewFilter.DisplayLayout.Override.RowSelectorAppearance = Appearance114
        Appearance115.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Appearance115.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance115.ForeColor = System.Drawing.Color.Black
        resources.ApplyResources(Appearance115.FontData, "Appearance115.FontData")
        resources.ApplyResources(Appearance115, "Appearance115")
        Appearance115.ForceApplyResources = "FontData|"
        Me.grdReviewFilter.DisplayLayout.Override.SelectedRowAppearance = Appearance115
        resources.ApplyResources(Me.grdReviewFilter, "grdReviewFilter")
        Me.grdReviewFilter.Name = "grdReviewFilter"
        '
        'dsReviewFilter
        '
        UltraDataColumn5.DataType = GetType(Boolean)
        UltraDataColumn8.DataType = GetType(Boolean)
        UltraDataColumn9.DataType = GetType(Integer)
        Me.dsReviewFilter.Band.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3, UltraDataColumn4, UltraDataColumn5, UltraDataColumn6, UltraDataColumn7, UltraDataColumn8, UltraDataColumn9})
        Me.dsReviewFilter.Band.Key = "NewCust"
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.btnRBSpec)
        Me.Panel2.Controls.Add(Me.btnRB)
        Me.Panel2.Controls.Add(Me.btnExecDelPay)
        Me.Panel2.Controls.Add(Me.btnDelete)
        Me.Panel2.Controls.Add(Me.UltraLabel8)
        Me.Panel2.Controls.Add(Me.btnSearch)
        Me.Panel2.Controls.Add(Me.pnlOrder)
        Me.Panel2.Controls.Add(Me.pnlDate)
        Me.Panel2.Controls.Add(Me.UltraLabel7)
        Me.Panel2.Controls.Add(Me.btnSave)
        Me.Panel2.Controls.Add(Me.btnPreview)
        Me.Panel2.Controls.Add(Me.btnRestoreAll)
        resources.ApplyResources(Me.Panel2, "Panel2")
        Me.Panel2.Name = "Panel2"
        '
        'btnRBSpec
        '
        Appearance87.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(204, Byte), Integer))
        resources.ApplyResources(Appearance87.FontData, "Appearance87.FontData")
        resources.ApplyResources(Appearance87, "Appearance87")
        Appearance87.ForceApplyResources = "FontData|"
        Me.btnRBSpec.Appearance = Appearance87
        resources.ApplyResources(Me.btnRBSpec, "btnRBSpec")
        Me.btnRBSpec.Name = "btnRBSpec"
        Me.btnRBSpec.UseOsThemes = Infragistics.Win.DefaultableBoolean.[False]
        '
        'btnRB
        '
        Appearance125.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(204, Byte), Integer))
        resources.ApplyResources(Appearance125.FontData, "Appearance125.FontData")
        resources.ApplyResources(Appearance125, "Appearance125")
        Appearance125.ForceApplyResources = "FontData|"
        Me.btnRB.Appearance = Appearance125
        resources.ApplyResources(Me.btnRB, "btnRB")
        Me.btnRB.Name = "btnRB"
        Me.btnRB.UseOsThemes = Infragistics.Win.DefaultableBoolean.[False]
        '
        'btnExecDelPay
        '
        Appearance110.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(204, Byte), Integer))
        resources.ApplyResources(Appearance110.FontData, "Appearance110.FontData")
        resources.ApplyResources(Appearance110, "Appearance110")
        Appearance110.ForceApplyResources = "FontData|"
        Me.btnExecDelPay.Appearance = Appearance110
        resources.ApplyResources(Me.btnExecDelPay, "btnExecDelPay")
        Me.btnExecDelPay.Name = "btnExecDelPay"
        Me.btnExecDelPay.UseOsThemes = Infragistics.Win.DefaultableBoolean.[False]
        '
        'btnDelete
        '
        Appearance58.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(204, Byte), Integer))
        resources.ApplyResources(Appearance58.FontData, "Appearance58.FontData")
        resources.ApplyResources(Appearance58, "Appearance58")
        Appearance58.ForceApplyResources = "FontData|"
        Me.btnDelete.Appearance = Appearance58
        resources.ApplyResources(Me.btnDelete, "btnDelete")
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.UseOsThemes = Infragistics.Win.DefaultableBoolean.[False]
        '
        'UltraLabel8
        '
        resources.ApplyResources(Appearance88, "Appearance88")
        resources.ApplyResources(Appearance88.FontData, "Appearance88.FontData")
        Appearance88.ForceApplyResources = "FontData|"
        Me.UltraLabel8.Appearance = Appearance88
        resources.ApplyResources(Me.UltraLabel8, "UltraLabel8")
        Me.UltraLabel8.Name = "UltraLabel8"
        '
        'btnSearch
        '
        resources.ApplyResources(Me.btnSearch, "btnSearch")
        Me.btnSearch.Name = "btnSearch"
        '
        'pnlOrder
        '
        Me.pnlOrder.Controls.Add(Me.txtOrderNum)
        Me.pnlOrder.Controls.Add(Me.UltraLabel5)
        resources.ApplyResources(Me.pnlOrder, "pnlOrder")
        Me.pnlOrder.Name = "pnlOrder"
        '
        'txtOrderNum
        '
        resources.ApplyResources(Me.txtOrderNum, "txtOrderNum")
        Me.txtOrderNum.Name = "txtOrderNum"
        '
        'UltraLabel5
        '
        resources.ApplyResources(Appearance89, "Appearance89")
        resources.ApplyResources(Appearance89.FontData, "Appearance89.FontData")
        Appearance89.ForceApplyResources = "FontData|"
        Me.UltraLabel5.Appearance = Appearance89
        resources.ApplyResources(Me.UltraLabel5, "UltraLabel5")
        Me.UltraLabel5.Name = "UltraLabel5"
        '
        'pnlDate
        '
        Me.pnlDate.Controls.Add(Me.ucYM)
        Me.pnlDate.Controls.Add(Me.UltraLabel6)
        Me.pnlDate.Controls.Add(Me.rbnSpecificDate)
        Me.pnlDate.Controls.Add(Me.rbnDate)
        resources.ApplyResources(Me.pnlDate, "pnlDate")
        Me.pnlDate.Name = "pnlDate"
        '
        'ucYM
        '
        Me.ucYM.AllowNull = False
        Me.ucYM.DataValue = Nothing
        resources.ApplyResources(Me.ucYM, "ucYM")
        Me.ucYM.Month = Nothing
        Me.ucYM.Name = "ucYM"
        Me.ucYM.OpenFullPermission = False
        Me.ucYM.PermissionType = BeautyDAL.BaseUserControl.enuPermissionType.Limited
        Me.ucYM.SizeInPoints = 0!
        Me.ucYM.Year = 2024
        '
        'UltraLabel6
        '
        resources.ApplyResources(Appearance90, "Appearance90")
        resources.ApplyResources(Appearance90.FontData, "Appearance90.FontData")
        Appearance90.ForceApplyResources = "FontData|"
        Me.UltraLabel6.Appearance = Appearance90
        resources.ApplyResources(Me.UltraLabel6, "UltraLabel6")
        Me.UltraLabel6.Name = "UltraLabel6"
        '
        'rbnSpecificDate
        '
        resources.ApplyResources(Me.rbnSpecificDate, "rbnSpecificDate")
        Me.rbnSpecificDate.Name = "rbnSpecificDate"
        Me.rbnSpecificDate.UseVisualStyleBackColor = True
        '
        'rbnDate
        '
        resources.ApplyResources(Me.rbnDate, "rbnDate")
        Me.rbnDate.Checked = True
        Me.rbnDate.Name = "rbnDate"
        Me.rbnDate.TabStop = True
        Me.rbnDate.UseVisualStyleBackColor = True
        '
        'UltraLabel7
        '
        resources.ApplyResources(Appearance91, "Appearance91")
        resources.ApplyResources(Appearance91.FontData, "Appearance91.FontData")
        Appearance91.ForceApplyResources = "FontData|"
        Me.UltraLabel7.Appearance = Appearance91
        resources.ApplyResources(Me.UltraLabel7, "UltraLabel7")
        Me.UltraLabel7.Name = "UltraLabel7"
        '
        'btnSave
        '
        Appearance92.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer))
        Appearance92.Image = CType(resources.GetObject("Appearance92.Image"), Object)
        resources.ApplyResources(Appearance92.FontData, "Appearance92.FontData")
        resources.ApplyResources(Appearance92, "Appearance92")
        Appearance92.ForceApplyResources = "FontData|"
        Me.btnSave.Appearance = Appearance92
        resources.ApplyResources(Me.btnSave, "btnSave")
        Me.btnSave.Name = "btnSave"
        Me.btnSave.UseOsThemes = Infragistics.Win.DefaultableBoolean.[False]
        '
        'btnPreview
        '
        Appearance93.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(204, Byte), Integer))
        Appearance93.Image = Global.Clinic13.My.Resources.Resources.search1
        resources.ApplyResources(Appearance93.FontData, "Appearance93.FontData")
        resources.ApplyResources(Appearance93, "Appearance93")
        Appearance93.ForceApplyResources = "FontData|"
        Me.btnPreview.Appearance = Appearance93
        resources.ApplyResources(Me.btnPreview, "btnPreview")
        Me.btnPreview.Name = "btnPreview"
        Me.btnPreview.UseOsThemes = Infragistics.Win.DefaultableBoolean.[False]
        '
        'btnRestoreAll
        '
        Appearance36.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(204, Byte), Integer))
        resources.ApplyResources(Appearance36.FontData, "Appearance36.FontData")
        resources.ApplyResources(Appearance36, "Appearance36")
        Appearance36.ForceApplyResources = "FontData|"
        Me.btnRestoreAll.Appearance = Appearance36
        resources.ApplyResources(Me.btnRestoreAll, "btnRestoreAll")
        Me.btnRestoreAll.Name = "btnRestoreAll"
        Me.btnRestoreAll.UseOsThemes = Infragistics.Win.DefaultableBoolean.[False]
        '
        'UltraTabPageControl3
        '
        Me.UltraTabPageControl3.Controls.Add(Me.grdDelPay)
        Me.UltraTabPageControl3.Controls.Add(Me.Panel3)
        resources.ApplyResources(Me.UltraTabPageControl3, "UltraTabPageControl3")
        Me.UltraTabPageControl3.Name = "UltraTabPageControl3"
        '
        'grdDelPay
        '
        Me.grdDelPay.DataSource = Me.dsDelPay
        Appearance3.BackColor = System.Drawing.Color.White
        resources.ApplyResources(Appearance3.FontData, "Appearance3.FontData")
        resources.ApplyResources(Appearance3, "Appearance3")
        Appearance3.ForceApplyResources = "FontData|"
        Me.grdDelPay.DisplayLayout.Appearance = Appearance3
        UltraGridColumn10.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance37, "Appearance37")
        Appearance37.ForceApplyResources = ""
        UltraGridColumn10.CellAppearance = Appearance37
        resources.ApplyResources(Appearance38, "Appearance38")
        Appearance38.ForceApplyResources = ""
        UltraGridColumn10.Header.Appearance = Appearance38
        resources.ApplyResources(UltraGridColumn10.Header, "UltraGridColumn10.Header")
        UltraGridColumn10.Header.VisiblePosition = 2
        UltraGridColumn10.Width = 151
        UltraGridColumn10.ForceApplyResources = "Header"
        UltraGridColumn11.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance39, "Appearance39")
        Appearance39.ForceApplyResources = ""
        UltraGridColumn11.CellAppearance = Appearance39
        resources.ApplyResources(Appearance40, "Appearance40")
        Appearance40.ForceApplyResources = ""
        UltraGridColumn11.Header.Appearance = Appearance40
        resources.ApplyResources(UltraGridColumn11.Header, "UltraGridColumn11.Header")
        UltraGridColumn11.Header.VisiblePosition = 3
        UltraGridColumn11.Width = 138
        UltraGridColumn11.ForceApplyResources = "Header"
        UltraGridColumn12.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance42, "Appearance42")
        Appearance42.ForceApplyResources = ""
        UltraGridColumn12.CellAppearance = Appearance42
        resources.ApplyResources(Appearance43, "Appearance43")
        Appearance43.ForceApplyResources = ""
        UltraGridColumn12.Header.Appearance = Appearance43
        resources.ApplyResources(UltraGridColumn12.Header, "UltraGridColumn12.Header")
        UltraGridColumn12.Header.VisiblePosition = 4
        UltraGridColumn12.Width = 100
        UltraGridColumn12.ForceApplyResources = "Header"
        UltraGridColumn13.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance44, "Appearance44")
        Appearance44.ForceApplyResources = ""
        UltraGridColumn13.CellAppearance = Appearance44
        resources.ApplyResources(Appearance45, "Appearance45")
        Appearance45.ForceApplyResources = ""
        UltraGridColumn13.Header.Appearance = Appearance45
        resources.ApplyResources(UltraGridColumn13.Header, "UltraGridColumn13.Header")
        UltraGridColumn13.Header.VisiblePosition = 6
        UltraGridColumn13.Hidden = True
        UltraGridColumn13.Width = 134
        UltraGridColumn13.ForceApplyResources = "Header"
        UltraGridColumn14.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance48, "Appearance48")
        Appearance48.ForceApplyResources = ""
        UltraGridColumn14.CellAppearance = Appearance48
        resources.ApplyResources(Appearance49, "Appearance49")
        Appearance49.ForceApplyResources = ""
        UltraGridColumn14.Header.Appearance = Appearance49
        resources.ApplyResources(UltraGridColumn14.Header, "UltraGridColumn14.Header")
        UltraGridColumn14.Header.VisiblePosition = 7
        UltraGridColumn14.Width = 152
        UltraGridColumn14.ForceApplyResources = "Header"
        UltraGridColumn15.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance50, "Appearance50")
        Appearance50.ForceApplyResources = ""
        UltraGridColumn15.Header.Appearance = Appearance50
        resources.ApplyResources(UltraGridColumn15.Header, "UltraGridColumn15.Header")
        UltraGridColumn15.Header.VisiblePosition = 8
        UltraGridColumn15.ForceApplyResources = "Header"
        UltraGridColumn16.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance51, "Appearance51")
        Appearance51.ForceApplyResources = ""
        UltraGridColumn16.Header.Appearance = Appearance51
        resources.ApplyResources(UltraGridColumn16.Header, "UltraGridColumn16.Header")
        UltraGridColumn16.Header.VisiblePosition = 9
        UltraGridColumn16.Width = 137
        UltraGridColumn16.ForceApplyResources = "Header"
        resources.ApplyResources(UltraGridColumn17.Header, "UltraGridColumn17.Header")
        UltraGridColumn17.Header.VisiblePosition = 0
        UltraGridColumn17.Width = 30
        UltraGridColumn17.ForceApplyResources = "Header"
        UltraGridColumn18.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance52, "Appearance52")
        Appearance52.ForceApplyResources = ""
        UltraGridColumn18.CellAppearance = Appearance52
        resources.ApplyResources(Appearance53, "Appearance53")
        Appearance53.ForceApplyResources = ""
        UltraGridColumn18.Header.Appearance = Appearance53
        resources.ApplyResources(UltraGridColumn18.Header, "UltraGridColumn18.Header")
        UltraGridColumn18.Header.VisiblePosition = 1
        UltraGridColumn18.Hidden = True
        UltraGridColumn18.Width = 57
        UltraGridColumn18.ForceApplyResources = "Header"
        UltraGridColumn19.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance54, "Appearance54")
        Appearance54.ForceApplyResources = ""
        UltraGridColumn19.Header.Appearance = Appearance54
        resources.ApplyResources(UltraGridColumn19.Header, "UltraGridColumn19.Header")
        UltraGridColumn19.Header.VisiblePosition = 5
        UltraGridColumn19.ForceApplyResources = "Header"
        UltraGridBand2.Columns.AddRange(New Object() {UltraGridColumn10, UltraGridColumn11, UltraGridColumn12, UltraGridColumn13, UltraGridColumn14, UltraGridColumn15, UltraGridColumn16, UltraGridColumn17, UltraGridColumn18, UltraGridColumn19})
        resources.ApplyResources(Appearance55.FontData, "Appearance55.FontData")
        Appearance55.ForceApplyResources = "FontData"
        UltraGridBand2.Override.CellAppearance = Appearance55
        resources.ApplyResources(Appearance57.FontData, "Appearance57.FontData")
        resources.ApplyResources(Appearance57, "Appearance57")
        Appearance57.ForceApplyResources = "FontData|"
        SummarySettings2.Appearance = Appearance57
        SummarySettings2.DisplayFormat = "{0:#,##0}"
        SummarySettings2.GroupBySummaryValueAppearance = Appearance61
        UltraGridBand2.Summaries.AddRange(New Infragistics.Win.UltraWinGrid.SummarySettings() {SummarySettings2})
        Me.grdDelPay.DisplayLayout.BandsSerializer.Add(UltraGridBand2)
        Appearance9.BackColor = System.Drawing.Color.Transparent
        resources.ApplyResources(Appearance9.FontData, "Appearance9.FontData")
        resources.ApplyResources(Appearance9, "Appearance9")
        Appearance9.ForceApplyResources = "FontData|"
        Me.grdDelPay.DisplayLayout.Override.CardAreaAppearance = Appearance9
        Appearance10.BackColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Appearance10.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(112, Byte), Integer), CType(CType(111, Byte), Integer), CType(CType(145, Byte), Integer))
        Appearance10.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance10.FontData, "Appearance10.FontData")
        Appearance10.ForeColor = System.Drawing.Color.White
        Appearance10.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        resources.ApplyResources(Appearance10, "Appearance10")
        Appearance10.ForceApplyResources = "FontData|"
        Me.grdDelPay.DisplayLayout.Override.HeaderAppearance = Appearance10
        Appearance14.BackColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Appearance14.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(112, Byte), Integer), CType(CType(111, Byte), Integer), CType(CType(145, Byte), Integer))
        Appearance14.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance14.FontData, "Appearance14.FontData")
        resources.ApplyResources(Appearance14, "Appearance14")
        Appearance14.ForceApplyResources = "FontData|"
        Me.grdDelPay.DisplayLayout.Override.RowSelectorAppearance = Appearance14
        Appearance15.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Appearance15.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance15.ForeColor = System.Drawing.Color.Black
        resources.ApplyResources(Appearance15.FontData, "Appearance15.FontData")
        resources.ApplyResources(Appearance15, "Appearance15")
        Appearance15.ForceApplyResources = "FontData|"
        Me.grdDelPay.DisplayLayout.Override.SelectedRowAppearance = Appearance15
        resources.ApplyResources(Me.grdDelPay, "grdDelPay")
        Me.grdDelPay.Name = "grdDelPay"
        '
        'dsDelPay
        '
        UltraDataColumn10.DataType = GetType(Date)
        UltraDataColumn14.DataType = GetType(Integer)
        UltraDataColumn16.DataType = GetType(Date)
        UltraDataColumn17.DataType = GetType(Boolean)
        UltraDataColumn18.DataType = GetType(Integer)
        Me.dsDelPay.Band.Columns.AddRange(New Object() {UltraDataColumn10, UltraDataColumn11, UltraDataColumn12, UltraDataColumn13, UltraDataColumn14, UltraDataColumn15, UltraDataColumn16, UltraDataColumn17, UltraDataColumn18, UltraDataColumn19})
        Me.dsDelPay.Band.Key = "NewCust"
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.btnRestore)
        Me.Panel3.Controls.Add(Me.chkMoveToException)
        Me.Panel3.Controls.Add(Me.UltraLabel15)
        Me.Panel3.Controls.Add(Me.UltraLabel9)
        Me.Panel3.Controls.Add(Me.btnLoadDelPay)
        Me.Panel3.Controls.Add(Me.Panel4)
        Me.Panel3.Controls.Add(Me.Panel5)
        Me.Panel3.Controls.Add(Me.UltraLabel12)
        resources.ApplyResources(Me.Panel3, "Panel3")
        Me.Panel3.Name = "Panel3"
        '
        'btnRestore
        '
        Appearance116.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(204, Byte), Integer))
        resources.ApplyResources(Appearance116.FontData, "Appearance116.FontData")
        resources.ApplyResources(Appearance116, "Appearance116")
        Appearance116.ForceApplyResources = "FontData|"
        Me.btnRestore.Appearance = Appearance116
        resources.ApplyResources(Me.btnRestore, "btnRestore")
        Me.btnRestore.Name = "btnRestore"
        Me.btnRestore.UseOsThemes = Infragistics.Win.DefaultableBoolean.[False]
        '
        'chkMoveToException
        '
        resources.ApplyResources(Appearance56.FontData, "Appearance56.FontData")
        resources.ApplyResources(Appearance56, "Appearance56")
        Appearance56.ForceApplyResources = "FontData|"
        Me.chkMoveToException.Appearance = Appearance56
        Me.chkMoveToException.Checked = True
        Me.chkMoveToException.CheckState = System.Windows.Forms.CheckState.Checked
        resources.ApplyResources(Me.chkMoveToException, "chkMoveToException")
        Me.chkMoveToException.Name = "chkMoveToException"
        '
        'UltraLabel15
        '
        resources.ApplyResources(Appearance121, "Appearance121")
        resources.ApplyResources(Appearance121.FontData, "Appearance121.FontData")
        Appearance121.ForceApplyResources = "FontData|"
        Me.UltraLabel15.Appearance = Appearance121
        resources.ApplyResources(Me.UltraLabel15, "UltraLabel15")
        Me.UltraLabel15.Name = "UltraLabel15"
        '
        'UltraLabel9
        '
        resources.ApplyResources(Appearance117, "Appearance117")
        resources.ApplyResources(Appearance117.FontData, "Appearance117.FontData")
        Appearance117.ForceApplyResources = "FontData|"
        Me.UltraLabel9.Appearance = Appearance117
        resources.ApplyResources(Me.UltraLabel9, "UltraLabel9")
        Me.UltraLabel9.Name = "UltraLabel9"
        '
        'btnLoadDelPay
        '
        resources.ApplyResources(Me.btnLoadDelPay, "btnLoadDelPay")
        Me.btnLoadDelPay.Name = "btnLoadDelPay"
        '
        'Panel4
        '
        Me.Panel4.Controls.Add(Me.txtOrderNumDelPay)
        Me.Panel4.Controls.Add(Me.UltraLabel10)
        resources.ApplyResources(Me.Panel4, "Panel4")
        Me.Panel4.Name = "Panel4"
        '
        'txtOrderNumDelPay
        '
        resources.ApplyResources(Me.txtOrderNumDelPay, "txtOrderNumDelPay")
        Me.txtOrderNumDelPay.Name = "txtOrderNumDelPay"
        '
        'UltraLabel10
        '
        resources.ApplyResources(Appearance118, "Appearance118")
        resources.ApplyResources(Appearance118.FontData, "Appearance118.FontData")
        Appearance118.ForceApplyResources = "FontData|"
        Me.UltraLabel10.Appearance = Appearance118
        resources.ApplyResources(Me.UltraLabel10, "UltraLabel10")
        Me.UltraLabel10.Name = "UltraLabel10"
        '
        'Panel5
        '
        Me.Panel5.Controls.Add(Me.dtpYrMnDelPay)
        Me.Panel5.Controls.Add(Me.rbnOrderDate)
        Me.Panel5.Controls.Add(Me.rbnPayDate)
        Me.Panel5.Controls.Add(Me.rbnNoDate)
        resources.ApplyResources(Me.Panel5, "Panel5")
        Me.Panel5.Name = "Panel5"
        '
        'dtpYrMnDelPay
        '
        Me.dtpYrMnDelPay.AllowNull = False
        Me.dtpYrMnDelPay.DataValue = Nothing
        resources.ApplyResources(Me.dtpYrMnDelPay, "dtpYrMnDelPay")
        Me.dtpYrMnDelPay.Month = Nothing
        Me.dtpYrMnDelPay.Name = "dtpYrMnDelPay"
        Me.dtpYrMnDelPay.OpenFullPermission = False
        Me.dtpYrMnDelPay.PermissionType = BeautyDAL.BaseUserControl.enuPermissionType.Limited
        Me.dtpYrMnDelPay.SizeInPoints = 0!
        Me.dtpYrMnDelPay.Year = 2024
        '
        'rbnOrderDate
        '
        resources.ApplyResources(Me.rbnOrderDate, "rbnOrderDate")
        Me.rbnOrderDate.Name = "rbnOrderDate"
        Me.rbnOrderDate.UseVisualStyleBackColor = True
        '
        'rbnPayDate
        '
        resources.ApplyResources(Me.rbnPayDate, "rbnPayDate")
        Me.rbnPayDate.Name = "rbnPayDate"
        Me.rbnPayDate.UseVisualStyleBackColor = True
        '
        'rbnNoDate
        '
        resources.ApplyResources(Me.rbnNoDate, "rbnNoDate")
        Me.rbnNoDate.Checked = True
        Me.rbnNoDate.Name = "rbnNoDate"
        Me.rbnNoDate.TabStop = True
        Me.rbnNoDate.UseVisualStyleBackColor = True
        '
        'UltraLabel12
        '
        resources.ApplyResources(Appearance119, "Appearance119")
        resources.ApplyResources(Appearance119.FontData, "Appearance119.FontData")
        Appearance119.ForceApplyResources = "FontData|"
        Me.UltraLabel12.Appearance = Appearance119
        resources.ApplyResources(Me.UltraLabel12, "UltraLabel12")
        Me.UltraLabel12.Name = "UltraLabel12"
        '
        'UltraTabPageControl4
        '
        Me.UltraTabPageControl4.Controls.Add(Me.grdException)
        Me.UltraTabPageControl4.Controls.Add(Me.Panel6)
        resources.ApplyResources(Me.UltraTabPageControl4, "UltraTabPageControl4")
        Me.UltraTabPageControl4.Name = "UltraTabPageControl4"
        '
        'grdException
        '
        Me.grdException.DataSource = Me.dsException
        Appearance63.BackColor = System.Drawing.Color.White
        resources.ApplyResources(Appearance63.FontData, "Appearance63.FontData")
        resources.ApplyResources(Appearance63, "Appearance63")
        Appearance63.ForceApplyResources = "FontData|"
        Me.grdException.DisplayLayout.Appearance = Appearance63
        UltraGridColumn20.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance62, "Appearance62")
        Appearance62.ForceApplyResources = ""
        UltraGridColumn20.CellAppearance = Appearance62
        resources.ApplyResources(Appearance64, "Appearance64")
        Appearance64.ForceApplyResources = ""
        UltraGridColumn20.Header.Appearance = Appearance64
        resources.ApplyResources(UltraGridColumn20.Header, "UltraGridColumn20.Header")
        UltraGridColumn20.Header.VisiblePosition = 2
        UltraGridColumn20.Width = 151
        UltraGridColumn20.ForceApplyResources = "Header"
        UltraGridColumn21.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance65, "Appearance65")
        Appearance65.ForceApplyResources = ""
        UltraGridColumn21.CellAppearance = Appearance65
        resources.ApplyResources(Appearance66, "Appearance66")
        Appearance66.ForceApplyResources = ""
        UltraGridColumn21.Header.Appearance = Appearance66
        resources.ApplyResources(UltraGridColumn21.Header, "UltraGridColumn21.Header")
        UltraGridColumn21.Header.VisiblePosition = 5
        UltraGridColumn21.Hidden = True
        UltraGridColumn21.Width = 134
        UltraGridColumn21.ForceApplyResources = "Header"
        UltraGridColumn22.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance67, "Appearance67")
        Appearance67.ForceApplyResources = ""
        UltraGridColumn22.CellAppearance = Appearance67
        resources.ApplyResources(Appearance68, "Appearance68")
        Appearance68.ForceApplyResources = ""
        UltraGridColumn22.Header.Appearance = Appearance68
        resources.ApplyResources(UltraGridColumn22.Header, "UltraGridColumn22.Header")
        UltraGridColumn22.Header.VisiblePosition = 4
        UltraGridColumn22.Width = 152
        UltraGridColumn22.ForceApplyResources = "Header"
        UltraGridColumn23.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance69, "Appearance69")
        Appearance69.ForceApplyResources = ""
        UltraGridColumn23.CellAppearance = Appearance69
        resources.ApplyResources(Appearance70, "Appearance70")
        Appearance70.ForceApplyResources = ""
        UltraGridColumn23.Header.Appearance = Appearance70
        resources.ApplyResources(UltraGridColumn23.Header, "UltraGridColumn23.Header")
        UltraGridColumn23.Header.VisiblePosition = 3
        UltraGridColumn23.Width = 138
        UltraGridColumn23.ForceApplyResources = "Header"
        UltraGridColumn24.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance71, "Appearance71")
        Appearance71.ForceApplyResources = ""
        UltraGridColumn24.CellAppearance = Appearance71
        resources.ApplyResources(Appearance72, "Appearance72")
        Appearance72.ForceApplyResources = ""
        UltraGridColumn24.Header.Appearance = Appearance72
        resources.ApplyResources(UltraGridColumn24.Header, "UltraGridColumn24.Header")
        UltraGridColumn24.Header.VisiblePosition = 6
        UltraGridColumn24.Hidden = True
        UltraGridColumn24.Width = 78
        UltraGridColumn24.ForceApplyResources = "Header"
        UltraGridColumn25.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance73, "Appearance73")
        Appearance73.ForceApplyResources = ""
        UltraGridColumn25.CellAppearance = Appearance73
        resources.ApplyResources(Appearance74, "Appearance74")
        Appearance74.ForceApplyResources = ""
        UltraGridColumn25.Header.Appearance = Appearance74
        resources.ApplyResources(UltraGridColumn25.Header, "UltraGridColumn25.Header")
        UltraGridColumn25.Header.VisiblePosition = 7
        UltraGridColumn25.Hidden = True
        UltraGridColumn25.Width = 229
        UltraGridColumn25.ForceApplyResources = "Header"
        UltraGridColumn26.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance75, "Appearance75")
        Appearance75.ForceApplyResources = ""
        UltraGridColumn26.CellAppearance = Appearance75
        resources.ApplyResources(Appearance76, "Appearance76")
        Appearance76.ForceApplyResources = ""
        UltraGridColumn26.Header.Appearance = Appearance76
        resources.ApplyResources(UltraGridColumn26.Header, "UltraGridColumn26.Header")
        UltraGridColumn26.Header.VisiblePosition = 8
        UltraGridColumn26.Hidden = True
        UltraGridColumn26.Width = 368
        UltraGridColumn26.ForceApplyResources = "Header"
        resources.ApplyResources(UltraGridColumn27.Header, "UltraGridColumn27.Header")
        UltraGridColumn27.Header.VisiblePosition = 0
        UltraGridColumn27.Width = 30
        UltraGridColumn27.ForceApplyResources = "Header"
        UltraGridColumn28.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance77, "Appearance77")
        Appearance77.ForceApplyResources = ""
        UltraGridColumn28.CellAppearance = Appearance77
        resources.ApplyResources(Appearance78, "Appearance78")
        Appearance78.ForceApplyResources = ""
        UltraGridColumn28.Header.Appearance = Appearance78
        resources.ApplyResources(UltraGridColumn28.Header, "UltraGridColumn28.Header")
        UltraGridColumn28.Header.VisiblePosition = 1
        UltraGridColumn28.Hidden = True
        UltraGridColumn28.Width = 57
        UltraGridColumn28.ForceApplyResources = "Header"
        UltraGridBand3.Columns.AddRange(New Object() {UltraGridColumn20, UltraGridColumn21, UltraGridColumn22, UltraGridColumn23, UltraGridColumn24, UltraGridColumn25, UltraGridColumn26, UltraGridColumn27, UltraGridColumn28})
        resources.ApplyResources(Appearance79.FontData, "Appearance79.FontData")
        Appearance79.ForceApplyResources = "FontData"
        UltraGridBand3.Override.CellAppearance = Appearance79
        resources.ApplyResources(Appearance81.FontData, "Appearance81.FontData")
        resources.ApplyResources(Appearance81, "Appearance81")
        Appearance81.ForceApplyResources = "FontData|"
        SummarySettings3.Appearance = Appearance81
        SummarySettings3.DisplayFormat = "{0:#,##0}"
        SummarySettings3.GroupBySummaryValueAppearance = Appearance94
        UltraGridBand3.Summaries.AddRange(New Infragistics.Win.UltraWinGrid.SummarySettings() {SummarySettings3})
        Me.grdException.DisplayLayout.BandsSerializer.Add(UltraGridBand3)
        Appearance83.BackColor = System.Drawing.Color.Transparent
        resources.ApplyResources(Appearance83.FontData, "Appearance83.FontData")
        resources.ApplyResources(Appearance83, "Appearance83")
        Appearance83.ForceApplyResources = "FontData|"
        Me.grdException.DisplayLayout.Override.CardAreaAppearance = Appearance83
        Appearance84.BackColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Appearance84.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(112, Byte), Integer), CType(CType(111, Byte), Integer), CType(CType(145, Byte), Integer))
        Appearance84.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance84.FontData, "Appearance84.FontData")
        Appearance84.ForeColor = System.Drawing.Color.White
        Appearance84.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        resources.ApplyResources(Appearance84, "Appearance84")
        Appearance84.ForceApplyResources = "FontData|"
        Me.grdException.DisplayLayout.Override.HeaderAppearance = Appearance84
        Appearance85.BackColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Appearance85.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(112, Byte), Integer), CType(CType(111, Byte), Integer), CType(CType(145, Byte), Integer))
        Appearance85.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance85.FontData, "Appearance85.FontData")
        resources.ApplyResources(Appearance85, "Appearance85")
        Appearance85.ForceApplyResources = "FontData|"
        Me.grdException.DisplayLayout.Override.RowSelectorAppearance = Appearance85
        Appearance86.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Appearance86.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance86.ForeColor = System.Drawing.Color.Black
        resources.ApplyResources(Appearance86.FontData, "Appearance86.FontData")
        resources.ApplyResources(Appearance86, "Appearance86")
        Appearance86.ForceApplyResources = "FontData|"
        Me.grdException.DisplayLayout.Override.SelectedRowAppearance = Appearance86
        resources.ApplyResources(Me.grdException, "grdException")
        Me.grdException.Name = "grdException"
        '
        'dsException
        '
        UltraDataColumn24.DataType = GetType(Boolean)
        UltraDataColumn27.DataType = GetType(Boolean)
        UltraDataColumn28.DataType = GetType(Integer)
        Me.dsException.Band.Columns.AddRange(New Object() {UltraDataColumn20, UltraDataColumn21, UltraDataColumn22, UltraDataColumn23, UltraDataColumn24, UltraDataColumn25, UltraDataColumn26, UltraDataColumn27, UltraDataColumn28})
        Me.dsException.Band.Key = "NewCust"
        '
        'Panel6
        '
        Me.Panel6.Controls.Add(Me.btnDelException)
        Me.Panel6.Controls.Add(Me.UltraLabel13)
        Me.Panel6.Controls.Add(Me.btnReApply)
        Me.Panel6.Controls.Add(Me.UltraLabel11)
        Me.Panel6.Controls.Add(Me.chkMoveBackList)
        Me.Panel6.Controls.Add(Me.UltraLabel14)
        Me.Panel6.Controls.Add(Me.btnRefreshException)
        resources.ApplyResources(Me.Panel6, "Panel6")
        Me.Panel6.Name = "Panel6"
        '
        'btnDelException
        '
        Appearance59.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(204, Byte), Integer))
        resources.ApplyResources(Appearance59.FontData, "Appearance59.FontData")
        resources.ApplyResources(Appearance59, "Appearance59")
        Appearance59.ForceApplyResources = "FontData|"
        Me.btnDelException.Appearance = Appearance59
        resources.ApplyResources(Me.btnDelException, "btnDelException")
        Me.btnDelException.Name = "btnDelException"
        Me.btnDelException.UseOsThemes = Infragistics.Win.DefaultableBoolean.[False]
        '
        'UltraLabel13
        '
        resources.ApplyResources(Appearance122, "Appearance122")
        resources.ApplyResources(Appearance122.FontData, "Appearance122.FontData")
        Appearance122.ForceApplyResources = "FontData|"
        Me.UltraLabel13.Appearance = Appearance122
        resources.ApplyResources(Me.UltraLabel13, "UltraLabel13")
        Me.UltraLabel13.Name = "UltraLabel13"
        '
        'btnReApply
        '
        Appearance82.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        resources.ApplyResources(Appearance82.FontData, "Appearance82.FontData")
        resources.ApplyResources(Appearance82, "Appearance82")
        Appearance82.ForceApplyResources = "FontData|"
        Me.btnReApply.Appearance = Appearance82
        resources.ApplyResources(Me.btnReApply, "btnReApply")
        Me.btnReApply.Name = "btnReApply"
        Me.btnReApply.UseOsThemes = Infragistics.Win.DefaultableBoolean.[False]
        '
        'UltraLabel11
        '
        resources.ApplyResources(Appearance1, "Appearance1")
        resources.ApplyResources(Appearance1.FontData, "Appearance1.FontData")
        Appearance1.ForceApplyResources = "FontData|"
        Me.UltraLabel11.Appearance = Appearance1
        resources.ApplyResources(Me.UltraLabel11, "UltraLabel11")
        Me.UltraLabel11.Name = "UltraLabel11"
        '
        'chkMoveBackList
        '
        resources.ApplyResources(Appearance139.FontData, "Appearance139.FontData")
        resources.ApplyResources(Appearance139, "Appearance139")
        Appearance139.ForceApplyResources = "FontData|"
        Me.chkMoveBackList.Appearance = Appearance139
        Me.chkMoveBackList.Checked = True
        Me.chkMoveBackList.CheckState = System.Windows.Forms.CheckState.Checked
        resources.ApplyResources(Me.chkMoveBackList, "chkMoveBackList")
        Me.chkMoveBackList.Name = "chkMoveBackList"
        '
        'UltraLabel14
        '
        resources.ApplyResources(Appearance120, "Appearance120")
        resources.ApplyResources(Appearance120.FontData, "Appearance120.FontData")
        Appearance120.ForceApplyResources = "FontData|"
        Me.UltraLabel14.Appearance = Appearance120
        resources.ApplyResources(Me.UltraLabel14, "UltraLabel14")
        Me.UltraLabel14.Name = "UltraLabel14"
        '
        'btnRefreshException
        '
        Appearance60.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        resources.ApplyResources(Appearance60.FontData, "Appearance60.FontData")
        resources.ApplyResources(Appearance60, "Appearance60")
        Appearance60.ForceApplyResources = "FontData|"
        Me.btnRefreshException.Appearance = Appearance60
        resources.ApplyResources(Me.btnRefreshException, "btnRefreshException")
        Me.btnRefreshException.Name = "btnRefreshException"
        Me.btnRefreshException.UseOsThemes = Infragistics.Win.DefaultableBoolean.[False]
        '
        'UltraTabPageControl1
        '
        Me.UltraTabPageControl1.Controls.Add(Me.grdResult)
        Me.UltraTabPageControl1.Controls.Add(Me.Panel1)
        resources.ApplyResources(Me.UltraTabPageControl1, "UltraTabPageControl1")
        Me.UltraTabPageControl1.Name = "UltraTabPageControl1"
        '
        'grdResult
        '
        Me.grdResult.DataSource = Me.dsLog
        Appearance35.BackColor = System.Drawing.Color.White
        resources.ApplyResources(Appearance35, "Appearance35")
        resources.ApplyResources(Appearance35.FontData, "Appearance35.FontData")
        Appearance35.ForceApplyResources = "|FontData"
        Me.grdResult.DisplayLayout.Appearance = Appearance35
        resources.ApplyResources(Appearance95.FontData, "Appearance95.FontData")
        resources.ApplyResources(Appearance95, "Appearance95")
        Appearance95.ForceApplyResources = "FontData|"
        UltraGridColumn29.CellAppearance = Appearance95
        resources.ApplyResources(Appearance96.FontData, "Appearance96.FontData")
        resources.ApplyResources(Appearance96, "Appearance96")
        Appearance96.ForceApplyResources = "FontData|"
        UltraGridColumn29.Header.Appearance = Appearance96
        resources.ApplyResources(UltraGridColumn29.Header, "UltraGridColumn29.Header")
        UltraGridColumn29.Header.VisiblePosition = 1
        UltraGridColumn29.Width = 182
        UltraGridColumn29.ForceApplyResources = "Header"
        resources.ApplyResources(Appearance97.FontData, "Appearance97.FontData")
        resources.ApplyResources(Appearance97, "Appearance97")
        Appearance97.ForceApplyResources = "FontData|"
        UltraGridColumn30.CellAppearance = Appearance97
        resources.ApplyResources(Appearance98.FontData, "Appearance98.FontData")
        resources.ApplyResources(Appearance98, "Appearance98")
        Appearance98.ForceApplyResources = "FontData|"
        UltraGridColumn30.Header.Appearance = Appearance98
        resources.ApplyResources(UltraGridColumn30.Header, "UltraGridColumn30.Header")
        UltraGridColumn30.Header.VisiblePosition = 2
        UltraGridColumn30.Width = 94
        UltraGridColumn30.ForceApplyResources = "Header"
        resources.ApplyResources(Appearance99.FontData, "Appearance99.FontData")
        resources.ApplyResources(Appearance99, "Appearance99")
        Appearance99.ForceApplyResources = "FontData|"
        UltraGridColumn31.CellAppearance = Appearance99
        resources.ApplyResources(Appearance100.FontData, "Appearance100.FontData")
        resources.ApplyResources(Appearance100, "Appearance100")
        Appearance100.ForceApplyResources = "FontData|"
        UltraGridColumn31.Header.Appearance = Appearance100
        resources.ApplyResources(UltraGridColumn31.Header, "UltraGridColumn31.Header")
        UltraGridColumn31.Header.VisiblePosition = 3
        UltraGridColumn31.Width = 91
        UltraGridColumn31.ForceApplyResources = "Header"
        UltraGridColumn32.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance101.FontData, "Appearance101.FontData")
        resources.ApplyResources(Appearance101, "Appearance101")
        Appearance101.ForceApplyResources = "FontData|"
        UltraGridColumn32.CellAppearance = Appearance101
        resources.ApplyResources(Appearance102.FontData, "Appearance102.FontData")
        resources.ApplyResources(Appearance102, "Appearance102")
        Appearance102.ForceApplyResources = "FontData|"
        UltraGridColumn32.Header.Appearance = Appearance102
        resources.ApplyResources(UltraGridColumn32.Header, "UltraGridColumn32.Header")
        UltraGridColumn32.Header.VisiblePosition = 5
        UltraGridColumn32.Width = 142
        UltraGridColumn32.ForceApplyResources = "Header"
        UltraGridColumn33.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance103.FontData, "Appearance103.FontData")
        resources.ApplyResources(Appearance103, "Appearance103")
        Appearance103.ForceApplyResources = "FontData|"
        UltraGridColumn33.CellAppearance = Appearance103
        resources.ApplyResources(Appearance104.FontData, "Appearance104.FontData")
        resources.ApplyResources(Appearance104, "Appearance104")
        Appearance104.ForceApplyResources = "FontData|"
        UltraGridColumn33.Header.Appearance = Appearance104
        resources.ApplyResources(UltraGridColumn33.Header, "UltraGridColumn33.Header")
        UltraGridColumn33.Header.VisiblePosition = 6
        UltraGridColumn33.Width = 203
        UltraGridColumn33.ForceApplyResources = "Header"
        UltraGridColumn34.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance105.FontData, "Appearance105.FontData")
        resources.ApplyResources(Appearance105, "Appearance105")
        Appearance105.ForceApplyResources = "FontData|"
        UltraGridColumn34.CellAppearance = Appearance105
        resources.ApplyResources(Appearance106.FontData, "Appearance106.FontData")
        resources.ApplyResources(Appearance106, "Appearance106")
        Appearance106.ForceApplyResources = "FontData|"
        UltraGridColumn34.Header.Appearance = Appearance106
        resources.ApplyResources(UltraGridColumn34.Header, "UltraGridColumn34.Header")
        UltraGridColumn34.Header.VisiblePosition = 4
        UltraGridColumn34.Width = 89
        UltraGridColumn34.ForceApplyResources = "Header"
        resources.ApplyResources(Appearance107.FontData, "Appearance107.FontData")
        resources.ApplyResources(Appearance107, "Appearance107")
        Appearance107.ForceApplyResources = "FontData|"
        UltraGridColumn35.CellAppearance = Appearance107
        resources.ApplyResources(Appearance108.FontData, "Appearance108.FontData")
        resources.ApplyResources(Appearance108, "Appearance108")
        Appearance108.ForceApplyResources = "FontData|"
        UltraGridColumn35.Header.Appearance = Appearance108
        resources.ApplyResources(UltraGridColumn35.Header, "UltraGridColumn35.Header")
        UltraGridColumn35.Header.VisiblePosition = 7
        UltraGridColumn35.Width = 142
        UltraGridColumn35.ForceApplyResources = "Header"
        UltraGridColumn36.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance109.FontData, "Appearance109.FontData")
        resources.ApplyResources(Appearance109, "Appearance109")
        Appearance109.ForceApplyResources = "FontData|"
        UltraGridColumn36.CellAppearance = Appearance109
        resources.ApplyResources(Appearance111.FontData, "Appearance111.FontData")
        resources.ApplyResources(Appearance111, "Appearance111")
        Appearance111.ForceApplyResources = "FontData|"
        UltraGridColumn36.Header.Appearance = Appearance111
        resources.ApplyResources(UltraGridColumn36.Header, "UltraGridColumn36.Header")
        UltraGridColumn36.Header.VisiblePosition = 0
        resources.ApplyResources(UltraGridColumn36, "UltraGridColumn36")
        UltraGridColumn36.Width = 230
        UltraGridColumn36.ForceApplyResources = "Header|"
        resources.ApplyResources(Appearance123.FontData, "Appearance123.FontData")
        resources.ApplyResources(Appearance123, "Appearance123")
        Appearance123.ForceApplyResources = "FontData|"
        UltraGridColumn37.CellAppearance = Appearance123
        resources.ApplyResources(Appearance124.FontData, "Appearance124.FontData")
        resources.ApplyResources(Appearance124, "Appearance124")
        Appearance124.ForceApplyResources = "FontData|"
        UltraGridColumn37.Header.Appearance = Appearance124
        resources.ApplyResources(UltraGridColumn37.Header, "UltraGridColumn37.Header")
        UltraGridColumn37.Header.VisiblePosition = 8
        UltraGridColumn37.Width = 271
        UltraGridColumn37.ForceApplyResources = "Header"
        UltraGridBand4.Columns.AddRange(New Object() {UltraGridColumn29, UltraGridColumn30, UltraGridColumn31, UltraGridColumn32, UltraGridColumn33, UltraGridColumn34, UltraGridColumn35, UltraGridColumn36, UltraGridColumn37})
        UltraGridBand4.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        UltraGridBand4.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand4)
        Appearance34.BackColor = System.Drawing.Color.Transparent
        resources.ApplyResources(Appearance34, "Appearance34")
        resources.ApplyResources(Appearance34.FontData, "Appearance34.FontData")
        Appearance34.ForceApplyResources = "|FontData"
        Me.grdResult.DisplayLayout.Override.CardAreaAppearance = Appearance34
        Appearance18.BackColor = System.Drawing.Color.FromArgb(CType(CType(175, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(130, Byte), Integer))
        Appearance18.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer), CType(CType(68, Byte), Integer))
        Appearance18.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance18.FontData, "Appearance18.FontData")
        Appearance18.ForeColor = System.Drawing.Color.White
        Appearance18.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        resources.ApplyResources(Appearance18, "Appearance18")
        Appearance18.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.HeaderAppearance = Appearance18
        Appearance19.BackColor = System.Drawing.Color.FromArgb(CType(CType(175, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(130, Byte), Integer))
        Appearance19.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer), CType(CType(68, Byte), Integer))
        Appearance19.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance19, "Appearance19")
        resources.ApplyResources(Appearance19.FontData, "Appearance19.FontData")
        Appearance19.ForceApplyResources = "|FontData"
        Me.grdResult.DisplayLayout.Override.RowSelectorAppearance = Appearance19
        Appearance20.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Appearance20.ForeColor = System.Drawing.Color.Black
        resources.ApplyResources(Appearance20, "Appearance20")
        resources.ApplyResources(Appearance20.FontData, "Appearance20.FontData")
        Appearance20.ForceApplyResources = "|FontData"
        Me.grdResult.DisplayLayout.Override.SelectedRowAppearance = Appearance20
        resources.ApplyResources(Me.grdResult, "grdResult")
        Me.grdResult.Name = "grdResult"
        '
        'dsLog
        '
        UltraDataColumn36.DataType = GetType(Date)
        Me.dsLog.Band.Columns.AddRange(New Object() {UltraDataColumn29, UltraDataColumn30, UltraDataColumn31, UltraDataColumn32, UltraDataColumn33, UltraDataColumn34, UltraDataColumn35, UltraDataColumn36, UltraDataColumn37})
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.btnLoad)
        Me.Panel1.Controls.Add(Me.txtApplicationName)
        Me.Panel1.Controls.Add(Me.UltraLabel4)
        Me.Panel1.Controls.Add(Me.txtUserName)
        Me.Panel1.Controls.Add(Me.UltraLabel2)
        Me.Panel1.Controls.Add(Me.cboAction)
        Me.Panel1.Controls.Add(Me.UltraLabel3)
        Me.Panel1.Controls.Add(Me.dteDateEnd)
        Me.Panel1.Controls.Add(Me.dteDateFrom)
        Me.Panel1.Controls.Add(Me.UltraLabel1)
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Name = "Panel1"
        '
        'btnLoad
        '
        resources.ApplyResources(Appearance32.FontData, "Appearance32.FontData")
        resources.ApplyResources(Appearance32, "Appearance32")
        Appearance32.ForceApplyResources = "FontData|"
        Me.btnLoad.Appearance = Appearance32
        resources.ApplyResources(Me.btnLoad, "btnLoad")
        Me.btnLoad.Name = "btnLoad"
        '
        'txtApplicationName
        '
        resources.ApplyResources(Me.txtApplicationName, "txtApplicationName")
        Me.txtApplicationName.Name = "txtApplicationName"
        '
        'UltraLabel4
        '
        resources.ApplyResources(Appearance28, "Appearance28")
        resources.ApplyResources(Appearance28.FontData, "Appearance28.FontData")
        Appearance28.ForceApplyResources = "|FontData"
        Me.UltraLabel4.Appearance = Appearance28
        resources.ApplyResources(Me.UltraLabel4, "UltraLabel4")
        Me.UltraLabel4.Name = "UltraLabel4"
        '
        'txtUserName
        '
        resources.ApplyResources(Me.txtUserName, "txtUserName")
        Me.txtUserName.Name = "txtUserName"
        '
        'UltraLabel2
        '
        resources.ApplyResources(Appearance29, "Appearance29")
        resources.ApplyResources(Appearance29.FontData, "Appearance29.FontData")
        Appearance29.ForceApplyResources = "|FontData"
        Me.UltraLabel2.Appearance = Appearance29
        resources.ApplyResources(Me.UltraLabel2, "UltraLabel2")
        Me.UltraLabel2.Name = "UltraLabel2"
        '
        'cboAction
        '
        resources.ApplyResources(Me.cboAction, "cboAction")
        Me.cboAction.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        ValueListItem1.CheckState = System.Windows.Forms.CheckState.Checked
        ValueListItem1.DataValue = ""
        resources.ApplyResources(ValueListItem1, "ValueListItem1")
        ValueListItem1.ForceApplyResources = ""
        ValueListItem2.DataValue = "使用"
        resources.ApplyResources(ValueListItem2, "ValueListItem2")
        ValueListItem2.ForceApplyResources = ""
        ValueListItem3.DataValue = "檢視"
        resources.ApplyResources(ValueListItem3, "ValueListItem3")
        ValueListItem3.ForceApplyResources = ""
        ValueListItem4.DataValue = "列印"
        resources.ApplyResources(ValueListItem4, "ValueListItem4")
        ValueListItem4.ForceApplyResources = ""
        ValueListItem5.DataValue = "匯出"
        resources.ApplyResources(ValueListItem5, "ValueListItem5")
        ValueListItem5.ForceApplyResources = ""
        Me.cboAction.Items.AddRange(New Infragistics.Win.ValueListItem() {ValueListItem1, ValueListItem2, ValueListItem3, ValueListItem4, ValueListItem5})
        Me.cboAction.Name = "cboAction"
        '
        'UltraLabel3
        '
        resources.ApplyResources(Appearance13, "Appearance13")
        resources.ApplyResources(Appearance13.FontData, "Appearance13.FontData")
        Appearance13.ForceApplyResources = "|FontData"
        Me.UltraLabel3.Appearance = Appearance13
        resources.ApplyResources(Me.UltraLabel3, "UltraLabel3")
        Me.UltraLabel3.Name = "UltraLabel3"
        '
        'dteDateEnd
        '
        Me.dteDateEnd.DateTime = New Date(2018, 4, 29, 0, 0, 0, 0)
        resources.ApplyResources(Me.dteDateEnd, "dteDateEnd")
        Me.dteDateEnd.Name = "dteDateEnd"
        Me.dteDateEnd.Value = New Date(2018, 4, 29, 0, 0, 0, 0)
        '
        'dteDateFrom
        '
        Me.dteDateFrom.DateTime = New Date(2018, 4, 29, 0, 0, 0, 0)
        resources.ApplyResources(Me.dteDateFrom, "dteDateFrom")
        Me.dteDateFrom.Name = "dteDateFrom"
        Me.dteDateFrom.Value = New Date(2018, 4, 29, 0, 0, 0, 0)
        '
        'UltraLabel1
        '
        resources.ApplyResources(Appearance27, "Appearance27")
        resources.ApplyResources(Appearance27.FontData, "Appearance27.FontData")
        Appearance27.ForceApplyResources = "|FontData"
        Me.UltraLabel1.Appearance = Appearance27
        resources.ApplyResources(Me.UltraLabel1, "UltraLabel1")
        Me.UltraLabel1.Name = "UltraLabel1"
        '
        'frm使用者登入查詢_Fill_Panel
        '
        '
        'frm使用者登入查詢_Fill_Panel.ClientArea
        '
        Me.frm使用者登入查詢_Fill_Panel.ClientArea.Controls.Add(Me.UltraTabControl1)
        Me.frm使用者登入查詢_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        resources.ApplyResources(Me.frm使用者登入查詢_Fill_Panel, "frm使用者登入查詢_Fill_Panel")
        Me.frm使用者登入查詢_Fill_Panel.Name = "frm使用者登入查詢_Fill_Panel"
        '
        'UltraTabControl1
        '
        resources.ApplyResources(Appearance41.FontData, "Appearance41.FontData")
        resources.ApplyResources(Appearance41, "Appearance41")
        Appearance41.ForceApplyResources = "FontData|"
        Me.UltraTabControl1.Appearance = Appearance41
        Me.UltraTabControl1.Controls.Add(Me.UltraTabSharedControlsPage1)
        Me.UltraTabControl1.Controls.Add(Me.UltraTabPageControl1)
        Me.UltraTabControl1.Controls.Add(Me.UltraTabPageControl2)
        Me.UltraTabControl1.Controls.Add(Me.UltraTabPageControl3)
        Me.UltraTabControl1.Controls.Add(Me.UltraTabPageControl4)
        resources.ApplyResources(Me.UltraTabControl1, "UltraTabControl1")
        Me.UltraTabControl1.Name = "UltraTabControl1"
        Me.UltraTabControl1.SharedControlsPage = Me.UltraTabSharedControlsPage1
        UltraTab2.Key = "auditTool"
        UltraTab2.TabPage = Me.UltraTabPageControl2
        resources.ApplyResources(UltraTab2, "UltraTab2")
        UltraTab2.ForceApplyResources = ""
        UltraTab3.Key = "delPay"
        UltraTab3.TabPage = Me.UltraTabPageControl3
        resources.ApplyResources(UltraTab3, "UltraTab3")
        UltraTab3.ForceApplyResources = ""
        UltraTab4.Key = "Exception"
        UltraTab4.TabPage = Me.UltraTabPageControl4
        resources.ApplyResources(UltraTab4, "UltraTab4")
        UltraTab4.ForceApplyResources = ""
        UltraTab1.Key = "programAudit"
        UltraTab1.TabPage = Me.UltraTabPageControl1
        resources.ApplyResources(UltraTab1, "UltraTab1")
        UltraTab1.Visible = False
        UltraTab1.ForceApplyResources = ""
        Me.UltraTabControl1.Tabs.AddRange(New Infragistics.Win.UltraWinTabControl.UltraTab() {UltraTab2, UltraTab3, UltraTab4, UltraTab1})
        '
        'UltraTabSharedControlsPage1
        '
        resources.ApplyResources(Me.UltraTabSharedControlsPage1, "UltraTabSharedControlsPage1")
        Me.UltraTabSharedControlsPage1.Name = "UltraTabSharedControlsPage1"
        '
        'bwLoad
        '
        '
        'bwImport
        '
        '
        'bwParsing
        '
        '
        'bwUpdateImport
        '
        '
        'bwSearch
        '
        '
        'bwLoadDelPay
        '
        '
        'bwRestoreDelPay
        '
        '
        'bwExecDelPay
        '
        '
        'UltraToolbarsManager1
        '
        resources.ApplyResources(Appearance46.FontData, "Appearance46.FontData")
        resources.ApplyResources(Appearance46, "Appearance46")
        Appearance46.ForceApplyResources = "FontData|"
        Me.UltraToolbarsManager1.Appearance = Appearance46
        Me.UltraToolbarsManager1.DesignerFlags = 1
        Me.UltraToolbarsManager1.DockWithinContainer = Me
        Me.UltraToolbarsManager1.DockWithinContainerBaseType = GetType(System.Windows.Forms.Form)
        Me.UltraToolbarsManager1.ShowFullMenusDelay = 500
        UltraToolbar1.DockedColumn = 0
        UltraToolbar1.DockedRow = 0
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1})
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
        Appearance47.Image = Global.Clinic13.My.Resources.Resources.ExitForm
        resources.ApplyResources(Appearance47, "Appearance47")
        resources.ApplyResources(Appearance47.FontData, "Appearance47.FontData")
        Appearance47.ForceApplyResources = "|FontData"
        ButtonTool2.SharedPropsInternal.AppearancesSmall.Appearance = Appearance47
        resources.ApplyResources(ButtonTool2.SharedPropsInternal, "ButtonTool2.SharedPropsInternal")
        ButtonTool2.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool2.ForceApplyResources = "SharedPropsInternal"
        resources.ApplyResources(ButtonTool4.SharedPropsInternal, "ButtonTool4.SharedPropsInternal")
        ButtonTool4.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool4.ForceApplyResources = "SharedPropsInternal"
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool2, ButtonTool4})
        '
        '_frm使用者登入查詢_Toolbars_Dock_Area_Right
        '
        Me._frm使用者登入查詢_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm使用者登入查詢_Toolbars_Dock_Area_Right.BackColor = System.Drawing.SystemColors.Control
        Me._frm使用者登入查詢_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._frm使用者登入查詢_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frm使用者登入查詢_Toolbars_Dock_Area_Right, "_frm使用者登入查詢_Toolbars_Dock_Area_Right")
        Me._frm使用者登入查詢_Toolbars_Dock_Area_Right.Name = "_frm使用者登入查詢_Toolbars_Dock_Area_Right"
        Me._frm使用者登入查詢_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frm使用者登入查詢_Toolbars_Dock_Area_Left
        '
        Me._frm使用者登入查詢_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm使用者登入查詢_Toolbars_Dock_Area_Left.BackColor = System.Drawing.SystemColors.Control
        Me._frm使用者登入查詢_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._frm使用者登入查詢_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frm使用者登入查詢_Toolbars_Dock_Area_Left, "_frm使用者登入查詢_Toolbars_Dock_Area_Left")
        Me._frm使用者登入查詢_Toolbars_Dock_Area_Left.Name = "_frm使用者登入查詢_Toolbars_Dock_Area_Left"
        Me._frm使用者登入查詢_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frm使用者登入查詢_Toolbars_Dock_Area_Bottom
        '
        Me._frm使用者登入查詢_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm使用者登入查詢_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.SystemColors.Control
        Me._frm使用者登入查詢_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._frm使用者登入查詢_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frm使用者登入查詢_Toolbars_Dock_Area_Bottom, "_frm使用者登入查詢_Toolbars_Dock_Area_Bottom")
        Me._frm使用者登入查詢_Toolbars_Dock_Area_Bottom.Name = "_frm使用者登入查詢_Toolbars_Dock_Area_Bottom"
        Me._frm使用者登入查詢_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frm使用者登入查詢_Toolbars_Dock_Area_Top
        '
        Me._frm使用者登入查詢_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm使用者登入查詢_Toolbars_Dock_Area_Top.BackColor = System.Drawing.SystemColors.Control
        Me._frm使用者登入查詢_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._frm使用者登入查詢_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frm使用者登入查詢_Toolbars_Dock_Area_Top, "_frm使用者登入查詢_Toolbars_Dock_Area_Top")
        Me._frm使用者登入查詢_Toolbars_Dock_Area_Top.Name = "_frm使用者登入查詢_Toolbars_Dock_Area_Top"
        Me._frm使用者登入查詢_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'bwRestoreAll
        '
        '
        'bwLoadException
        '
        '
        'bwDelException
        '
        '
        'bwApplyException
        '
        '
        'bwParsingSpec
        '
        '
        'frm資料庫工具
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.frm使用者登入查詢_Fill_Panel)
        Me.Controls.Add(Me._frm使用者登入查詢_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._frm使用者登入查詢_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._frm使用者登入查詢_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me._frm使用者登入查詢_Toolbars_Dock_Area_Top)
        Me.KeyPreview = True
        Me.Name = "frm資料庫工具"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.UltraTabPageControl2.ResumeLayout(False)
        CType(Me.grdReviewFilter, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsReviewFilter, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        Me.pnlOrder.ResumeLayout(False)
        CType(Me.txtOrderNum, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlDate.ResumeLayout(False)
        Me.pnlDate.PerformLayout()
        Me.UltraTabPageControl3.ResumeLayout(False)
        CType(Me.grdDelPay, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsDelPay, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel3.ResumeLayout(False)
        CType(Me.chkMoveToException, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel4.ResumeLayout(False)
        CType(Me.txtOrderNumDelPay, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel5.ResumeLayout(False)
        Me.Panel5.PerformLayout()
        Me.UltraTabPageControl4.ResumeLayout(False)
        CType(Me.grdException, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsException, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel6.ResumeLayout(False)
        CType(Me.chkMoveBackList, System.ComponentModel.ISupportInitialize).EndInit()
        Me.UltraTabPageControl1.ResumeLayout(False)
        CType(Me.grdResult, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsLog, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.txtApplicationName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtUserName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cboAction, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dteDateEnd, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dteDateFrom, System.ComponentModel.ISupportInitialize).EndInit()
        Me.frm使用者登入查詢_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.frm使用者登入查詢_Fill_Panel.ResumeLayout(False)
        CType(Me.UltraTabControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.UltraTabControl1.ResumeLayout(False)
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents frm使用者登入查詢_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents dteDateEnd As Infragistics.Win.UltraWinEditors.UltraDateTimeEditor
    Friend WithEvents dteDateFrom As Infragistics.Win.UltraWinEditors.UltraDateTimeEditor
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents grdResult As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents dsLog As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents bwLoad As System.ComponentModel.BackgroundWorker
    Friend WithEvents btnLoad As Infragistics.Win.Misc.UltraButton
    Friend WithEvents txtUserName As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents cboAction As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel3 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtApplicationName As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel4 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraTabControl1 As Infragistics.Win.UltraWinTabControl.UltraTabControl
    Friend WithEvents UltraTabSharedControlsPage1 As Infragistics.Win.UltraWinTabControl.UltraTabSharedControlsPage
    Friend WithEvents UltraTabPageControl1 As Infragistics.Win.UltraWinTabControl.UltraTabPageControl
    Friend WithEvents UltraTabPageControl2 As Infragistics.Win.UltraWinTabControl.UltraTabPageControl
    Friend WithEvents Panel2 As Panel
    Friend WithEvents btnSave As Infragistics.Win.Misc.UltraButton
    Friend WithEvents UltraLabel5 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel6 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents btnPreview As Infragistics.Win.Misc.UltraButton
    Friend WithEvents grdReviewFilter As UltraGrid
    Friend WithEvents btnSearch As Infragistics.Win.Misc.UltraButton
    Friend WithEvents txtOrderNum As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents pnlDate As Panel
    Friend WithEvents rbnSpecificDate As RadioButton
    Friend WithEvents rbnDate As RadioButton
    Friend WithEvents pnlOrder As Panel
    Friend WithEvents dsReviewFilter As UltraDataSource
    Friend WithEvents bwImport As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwParsing As System.ComponentModel.BackgroundWorker
    Friend WithEvents UltraLabel7 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents bwUpdateImport As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwSearch As System.ComponentModel.BackgroundWorker
    Friend WithEvents btnDelete As Infragistics.Win.Misc.UltraButton
    Friend WithEvents UltraLabel8 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraTabPageControl3 As Infragistics.Win.UltraWinTabControl.UltraTabPageControl
    Friend WithEvents grdDelPay As UltraGrid
    Friend WithEvents Panel3 As Panel
    Friend WithEvents btnRestore As Infragistics.Win.Misc.UltraButton
    Friend WithEvents UltraLabel9 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents btnLoadDelPay As Infragistics.Win.Misc.UltraButton
    Friend WithEvents Panel4 As Panel
    Friend WithEvents txtOrderNumDelPay As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel10 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel5 As Panel
    Friend WithEvents rbnNoDate As RadioButton
    Friend WithEvents dtpYrMnDelPay As ucYearMonth
    Friend WithEvents rbnPayDate As RadioButton
    Friend WithEvents UltraLabel12 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents rbnOrderDate As RadioButton
    Friend WithEvents dsDelPay As UltraDataSource
    Friend WithEvents bwLoadDelPay As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwRestoreDelPay As System.ComponentModel.BackgroundWorker
    Friend WithEvents btnExecDelPay As Infragistics.Win.Misc.UltraButton
    Friend WithEvents bwExecDelPay As System.ComponentModel.BackgroundWorker
    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents _frm使用者登入查詢_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frm使用者登入查詢_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frm使用者登入查詢_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frm使用者登入查詢_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents btnRestoreAll As Infragistics.Win.Misc.UltraButton
    Friend WithEvents bwRestoreAll As System.ComponentModel.BackgroundWorker
    Friend WithEvents UltraTabPageControl4 As Infragistics.Win.UltraWinTabControl.UltraTabPageControl
    Friend WithEvents grdException As UltraGrid
    Friend WithEvents Panel6 As Panel
    Friend WithEvents btnReApply As Infragistics.Win.Misc.UltraButton
    Friend WithEvents UltraLabel11 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents dsException As UltraDataSource
    Friend WithEvents chkMoveToException As Infragistics.Win.UltraWinEditors.UltraCheckEditor
    Friend WithEvents bwLoadException As System.ComponentModel.BackgroundWorker
    Friend WithEvents UltraLabel15 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents chkMoveBackList As Infragistics.Win.UltraWinEditors.UltraCheckEditor
    Friend WithEvents btnDelException As Infragistics.Win.Misc.UltraButton
    Friend WithEvents UltraLabel13 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents bwDelException As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwApplyException As System.ComponentModel.BackgroundWorker
    Friend WithEvents btnRefreshException As Infragistics.Win.Misc.UltraButton
    Friend WithEvents UltraLabel14 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents ucYM As ucYearMonth
    Friend WithEvents btnRB As Infragistics.Win.Misc.UltraButton
    Friend WithEvents btnRBSpec As Infragistics.Win.Misc.UltraButton
    Friend WithEvents bwParsingSpec As System.ComponentModel.BackgroundWorker
End Class
