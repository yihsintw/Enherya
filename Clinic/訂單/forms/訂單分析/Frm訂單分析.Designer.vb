<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Frm訂單分析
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
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand4 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("cust_info", -1)
        Dim UltraGridColumn24 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num", -1, Nothing, 0, Infragistics.Win.UltraWinGrid.SortIndicator.Ascending, False)
        Dim UltraGridColumn25 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_date")
        Dim UltraGridColumn26 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("CustName")
        Dim UltraGridColumn27 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payable_amount")
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance18 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn28 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payment")
        Dim Appearance19 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance20 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn29 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("EmpName")
        Dim UltraGridColumn30 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("memo")
        Dim UltraGridColumn31 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("base_price")
        Dim Appearance21 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance22 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn32 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("REDO")
        Dim Appearance24 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance25 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn33 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("PR")
        Dim Appearance26 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance27 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn34 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("PC")
        Dim Appearance28 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance29 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn35 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("heal")
        Dim UltraGridColumn36 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod")
        Dim SummarySettings1 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "payable_amount", 3, True, "cust_info", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "payable_amount", 3, True)
        Dim Appearance30 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance31 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings2 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "base_price", 7, True, "cust_info", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "base_price", 7, True)
        Dim Appearance32 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance33 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings3 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "payment", 4, True, "cust_info", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "payment", 4, True)
        Dim Appearance34 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance55 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand5 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("heal", 0)
        Dim UltraGridColumn37 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("heal_detail_no")
        Dim UltraGridColumn38 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("item_name")
        Dim UltraGridColumn39 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_price")
        Dim Appearance56 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance57 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn40 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("base_price")
        Dim Appearance58 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance60 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn41 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_type")
        Dim UltraGridBand6 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("prod", 0)
        Dim UltraGridColumn42 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod_no")
        Dim UltraGridColumn43 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod_name")
        Dim UltraGridColumn44 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_price")
        Dim Appearance61 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance62 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn45 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("base_price")
        Dim Appearance63 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance64 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn46 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_type")
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance10 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataBand1 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("heal")
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("heal_detail_no")
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("item_name")
        Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_price")
        Dim UltraDataColumn4 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("base_price")
        Dim UltraDataColumn5 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_type")
        Dim UltraDataBand2 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("prod")
        Dim UltraDataColumn6 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_no")
        Dim UltraDataColumn7 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_name")
        Dim UltraDataColumn8 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_price")
        Dim UltraDataColumn9 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("base_price")
        Dim UltraDataColumn10 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_type")
        Dim UltraDataColumn11 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn12 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_date")
        Dim UltraDataColumn13 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("CustName")
        Dim UltraDataColumn14 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payable_amount")
        Dim UltraDataColumn15 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payment")
        Dim UltraDataColumn16 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("EmpName")
        Dim UltraDataColumn17 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("memo")
        Dim UltraDataColumn18 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("base_price")
        Dim UltraDataColumn19 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("REDO")
        Dim UltraDataColumn20 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("PR")
        Dim UltraDataColumn21 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("PC")
        Dim Appearance37 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("cust_info", -1)
        Dim UltraGridColumn1 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
        Dim UltraGridColumn2 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_date")
        Dim UltraGridColumn3 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("CustName")
        Dim UltraGridColumn4 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payable_amount")
        Dim UltraGridColumn5 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payment")
        Dim UltraGridColumn6 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("EmpName")
        Dim UltraGridColumn7 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("memo")
        Dim UltraGridColumn8 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("base_price")
        Dim UltraGridColumn9 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("REDO")
        Dim UltraGridColumn10 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("PR")
        Dim UltraGridColumn11 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("PC")
        Dim UltraGridColumn12 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("heal")
        Dim UltraGridColumn13 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod")
        Dim UltraGridBand2 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("heal", 0)
        Dim UltraGridColumn14 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("heal_detail_no")
        Dim UltraGridColumn15 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("item_name")
        Dim UltraGridColumn16 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_price")
        Dim UltraGridColumn17 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("base_price")
        Dim UltraGridColumn18 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_type")
        Dim UltraGridBand3 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("prod", 0)
        Dim UltraGridColumn19 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod_no")
        Dim UltraGridColumn20 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod_name")
        Dim UltraGridColumn21 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_price")
        Dim UltraGridColumn22 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("base_price")
        Dim UltraGridColumn23 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_type")
        Dim Appearance38 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance39 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance40 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance41 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance42 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance43 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance44 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance45 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance46 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance47 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance48 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance49 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance50 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Frm訂單分析))
        Dim Appearance35 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance51 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn22 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_id")
        Dim UltraDataColumn23 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn24 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("source_from")
        Dim UltraDataColumn25 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("source_from_other")
        Dim UltraDataColumn26 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("reason_absent")
        Dim UltraDataColumn27 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn28 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn29 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_id")
        Dim UltraDataColumn30 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payable_amount")
        Dim UltraDataColumn31 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_closed")
        Dim UltraDataColumn32 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn33 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_name")
        Dim UltraDataColumn34 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_date")
        Dim UltraDataColumn35 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("balance")
        Dim UltraDataColumn36 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn37 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn38 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_id")
        Dim UltraDataColumn39 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payable_amount")
        Dim UltraDataColumn40 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_closed")
        Dim UltraDataColumn41 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn42 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_name")
        Dim UltraDataColumn43 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_date")
        Dim UltraDataColumn44 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("balance")
        Dim UltraDataColumn45 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_id")
        Dim UltraDataColumn46 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn47 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cat_name")
        Dim UltraDataColumn48 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("item_id")
        Dim UltraDataColumn49 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("item_name")
        Dim UltraDataColumn50 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("item_count")
        Dim UltraDataColumn51 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("item_qty")
        Dim UltraDataColumn52 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_count")
        Dim UltraDataColumn53 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_price")
        Dim UltraDataBand3 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("cust")
        Dim UltraDataBand4 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("items")
        Dim UltraDataColumn54 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_id")
        Dim UltraDataColumn55 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("heal_detail_no")
        Dim UltraDataColumn56 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_name")
        Dim UltraDataColumn57 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("qty")
        Dim UltraDataColumn58 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_price")
        Dim UltraDataColumn59 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("discount")
        Dim UltraDataColumn60 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_id")
        Dim UltraDataColumn61 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn62 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_date")
        Dim UltraDataColumn63 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_cat_name")
        Dim UltraDataColumn64 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_price")
        Dim UltraDataColumn65 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("new_count")
        Dim UltraDataColumn66 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("total_sale")
        Dim UltraDataColumn67 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("perc")
        Dim UltraDataColumn68 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ord_total")
        Dim UltraDataBand5 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("ord010_items")
        Dim UltraDataColumn69 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn70 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ord_pkey")
        Dim UltraDataColumn71 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("heal_detail_no")
        Dim UltraDataColumn72 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("method_code")
        Dim UltraDataColumn73 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("qty")
        Dim UltraDataColumn74 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_count")
        Dim UltraDataColumn75 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_price")
        Dim UltraDataColumn76 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("discount")
        Dim UltraDataColumn77 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_id")
        Dim UltraDataColumn78 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_date")
        Dim UltraDataColumn79 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("additional_items")
        Dim UltraDataColumn80 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("master_name")
        Dim UltraDataColumn81 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("item_name")
        Dim UltraDataColumn82 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_method")
        Dim UltraDataColumn83 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("detail_name")
        Dim UltraDataBand6 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("ord010_balance")
        Dim UltraDataColumn84 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn85 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ord_pkey")
        Dim UltraDataColumn86 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("heal_detail_no")
        Dim UltraDataColumn87 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_count")
        Dim UltraDataColumn88 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("master_name")
        Dim UltraDataColumn89 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("item_name")
        Dim UltraDataColumn90 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("detail_name")
        Dim UltraDataColumn91 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("laser_count")
        Dim UltraDataColumn92 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("niddle_count")
        Dim UltraDataColumn93 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("nursing_count")
        Dim UltraDataColumn94 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("balance")
        Dim UltraDataBand7 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("ord010_payment")
        Dim UltraDataColumn95 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn96 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn97 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payment_type")
        Dim UltraDataColumn98 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payment_descr")
        Dim UltraDataColumn99 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("amount")
        Dim UltraDataColumn100 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_id")
        Dim UltraDataColumn101 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_date")
        Dim UltraDataColumn102 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_name")
        Dim UltraDataColumn103 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn104 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn105 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_id")
        Dim UltraDataColumn106 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("photoshot_compare")
        Dim UltraDataColumn107 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("phone_afterservice")
        Dim UltraDataColumn108 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payable_amount")
        Dim UltraDataColumn109 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_paidoff")
        Dim UltraDataColumn110 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_closed")
        Dim UltraDataColumn111 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn112 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_name")
        Dim UltraDataColumn113 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_date")
        Dim UltraDataColumn114 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("balance")
        Dim Appearance36 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraTab1 As Infragistics.Win.UltraWinTabControl.UltraTab = New Infragistics.Win.UltraWinTabControl.UltraTab()
        Dim UltraTab2 As Infragistics.Win.UltraWinTabControl.UltraTab = New Infragistics.Win.UltraWinTabControl.UltraTab()
        Dim Appearance162 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance163 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("MainMenu")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuExit")
        Dim ButtonTool3 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("列印")
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuExit")
        Dim Appearance172 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool8 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuConsult")
        Dim Appearance173 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim PopupMenuTool1 As Infragistics.Win.UltraWinToolbars.PopupMenuTool = New Infragistics.Win.UltraWinToolbars.PopupMenuTool("PopupMenuTool1")
        Dim ButtonTool6 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuModifyOrder")
        Dim ButtonTool7 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuExit")
        Dim ButtonTool4 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuModifyOrder")
        Dim Appearance174 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool9 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuPrint")
        Dim ButtonTool12 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuCustInfo")
        Dim Appearance175 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool5 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("列印")
        Dim Appearance23 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance53 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance54 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ValueListItem1 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim Appearance59 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance188 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance178 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance181 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance52 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.UltraTabPageControl6 = New Infragistics.Win.UltraWinTabControl.UltraTabPageControl()
        Me.grdLowerBaseOrderList = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.UltraCalcManager1 = New Infragistics.Win.UltraWinCalcManager.UltraCalcManager(Me.components)
        Me.dsLowerBase = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.ImageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.UltraTabPageControl1 = New Infragistics.Win.UltraWinTabControl.UltraTabPageControl()
        Me.grdCat = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.UltraPanel3 = New Infragistics.Win.Misc.UltraPanel()
        Me.lblCatCount = New Infragistics.Win.Misc.UltraLabel()
        Me.btnSearch = New Infragistics.Win.Misc.UltraButton()
        Me.cbxCustCat = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel6 = New Infragistics.Win.Misc.UltraLabel()
        Me.dsSource = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.dsTranDate = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.dsTranAmount = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.dsOrdItem = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.dsNewCust = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.dsClassify = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.FrmAppointmentSearch_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        Me.tabCtrl = New Infragistics.Win.UltraWinTabControl.UltraTabControl()
        Me.UltraTabSharedControlsPage1 = New Infragistics.Win.UltraWinTabControl.UltraTabSharedControlsPage()
        Me.btnClose = New System.Windows.Forms.Button()
        Me.UltraPanel2 = New Infragistics.Win.Misc.UltraPanel()
        Me.UltraLabel8 = New Infragistics.Win.Misc.UltraLabel()
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.bwLoading = New System.ComponentModel.BackgroundWorker()
        Me.bwInitLoad = New System.ComponentModel.BackgroundWorker()
        Me.bwLoadBaseLIst = New System.ComponentModel.BackgroundWorker()
        Me.bwLoadOrderItems = New System.ComponentModel.BackgroundWorker()
        Me.dtpBasePrice = New Clinic13.ucYearMonth()
        Me.UltraLabel17 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.cboCreateUser = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtPerc = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel()
        Me.btnFind1 = New Infragistics.Win.Misc.UltraButton()
        Me.UltraPanel6 = New Infragistics.Win.Misc.UltraPanel()
        Me.UltraLabel4 = New Infragistics.Win.Misc.UltraLabel()
        Me.chkRedo = New Infragistics.Win.UltraWinEditors.UltraCheckEditor()
        Me.chkPublicRelation = New Infragistics.Win.UltraWinEditors.UltraCheckEditor()
        Me.chkPortrait = New Infragistics.Win.UltraWinEditors.UltraCheckEditor()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.ucYM = New Clinic13.ucYearMonth()
        Me.UltraTabPageControl6.SuspendLayout()
        CType(Me.grdLowerBaseOrderList, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraCalcManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsLowerBase, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.UltraTabPageControl1.SuspendLayout()
        CType(Me.grdCat, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.UltraPanel3.ClientArea.SuspendLayout()
        Me.UltraPanel3.SuspendLayout()
        CType(Me.cbxCustCat, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsTranDate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsTranAmount, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsOrdItem, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsNewCust, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsClassify, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.FrmAppointmentSearch_Fill_Panel.ClientArea.SuspendLayout()
        Me.FrmAppointmentSearch_Fill_Panel.SuspendLayout()
        CType(Me.tabCtrl, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tabCtrl.SuspendLayout()
        Me.UltraPanel2.ClientArea.SuspendLayout()
        Me.UltraPanel2.SuspendLayout()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.cboCreateUser, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtPerc, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.UltraPanel6.ClientArea.SuspendLayout()
        Me.UltraPanel6.SuspendLayout()
        CType(Me.chkRedo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.chkPublicRelation, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.chkPortrait, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        Me.SuspendLayout()
        '
        'UltraTabPageControl6
        '
        Me.UltraTabPageControl6.Controls.Add(Me.grdLowerBaseOrderList)
        Me.UltraTabPageControl6.Controls.Add(Me.UltraPanel6)
        resources.ApplyResources(Me.UltraTabPageControl6, "UltraTabPageControl6")
        Me.UltraTabPageControl6.Name = "UltraTabPageControl6"
        '
        'grdLowerBaseOrderList
        '
        Me.grdLowerBaseOrderList.CalcManager = Me.UltraCalcManager1
        Me.grdLowerBaseOrderList.DataSource = Me.dsLowerBase
        Appearance1.BackColor = System.Drawing.SystemColors.Window
        Appearance1.BorderColor = System.Drawing.SystemColors.InactiveCaption
        resources.ApplyResources(Appearance1.FontData, "Appearance1.FontData")
        resources.ApplyResources(Appearance1, "Appearance1")
        Appearance1.ForceApplyResources = "FontData|"
        Me.grdLowerBaseOrderList.DisplayLayout.Appearance = Appearance1
        UltraGridColumn24.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn24.Header, "UltraGridColumn24.Header")
        UltraGridColumn24.Header.VisiblePosition = 0
        UltraGridColumn24.Width = 105
        UltraGridColumn24.ForceApplyResources = "Header"
        UltraGridColumn25.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn25.Header, "UltraGridColumn25.Header")
        UltraGridColumn25.Header.VisiblePosition = 1
        UltraGridColumn25.Width = 131
        UltraGridColumn25.ForceApplyResources = "Header"
        UltraGridColumn26.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn26.Header, "UltraGridColumn26.Header")
        UltraGridColumn26.Header.VisiblePosition = 2
        UltraGridColumn26.Width = 122
        UltraGridColumn26.ForceApplyResources = "Header"
        UltraGridColumn27.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance14, "Appearance14")
        resources.ApplyResources(Appearance14.FontData, "Appearance14.FontData")
        Appearance14.ForceApplyResources = "|FontData"
        UltraGridColumn27.CellAppearance = Appearance14
        resources.ApplyResources(UltraGridColumn27, "UltraGridColumn27")
        resources.ApplyResources(Appearance18, "Appearance18")
        resources.ApplyResources(Appearance18.FontData, "Appearance18.FontData")
        Appearance18.ForceApplyResources = "|FontData"
        UltraGridColumn27.Header.Appearance = Appearance18
        resources.ApplyResources(UltraGridColumn27.Header, "UltraGridColumn27.Header")
        UltraGridColumn27.Header.VisiblePosition = 3
        UltraGridColumn27.Width = 137
        UltraGridColumn27.ForceApplyResources = "|Header"
        UltraGridColumn28.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance19, "Appearance19")
        resources.ApplyResources(Appearance19.FontData, "Appearance19.FontData")
        Appearance19.ForceApplyResources = "|FontData"
        UltraGridColumn28.CellAppearance = Appearance19
        resources.ApplyResources(UltraGridColumn28, "UltraGridColumn28")
        resources.ApplyResources(Appearance20, "Appearance20")
        resources.ApplyResources(Appearance20.FontData, "Appearance20.FontData")
        Appearance20.ForceApplyResources = "|FontData"
        UltraGridColumn28.Header.Appearance = Appearance20
        resources.ApplyResources(UltraGridColumn28.Header, "UltraGridColumn28.Header")
        UltraGridColumn28.Header.VisiblePosition = 5
        UltraGridColumn28.Width = 102
        UltraGridColumn28.ForceApplyResources = "|Header"
        UltraGridColumn29.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn29.Header, "UltraGridColumn29.Header")
        UltraGridColumn29.Header.VisiblePosition = 6
        UltraGridColumn29.Width = 87
        UltraGridColumn29.ForceApplyResources = "Header"
        UltraGridColumn30.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn30.Header, "UltraGridColumn30.Header")
        UltraGridColumn30.Header.VisiblePosition = 10
        UltraGridColumn30.Width = 282
        UltraGridColumn30.ForceApplyResources = "Header"
        UltraGridColumn31.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance21, "Appearance21")
        resources.ApplyResources(Appearance21.FontData, "Appearance21.FontData")
        Appearance21.ForceApplyResources = "|FontData"
        UltraGridColumn31.CellAppearance = Appearance21
        resources.ApplyResources(UltraGridColumn31, "UltraGridColumn31")
        resources.ApplyResources(Appearance22, "Appearance22")
        resources.ApplyResources(Appearance22.FontData, "Appearance22.FontData")
        Appearance22.ForceApplyResources = "|FontData"
        UltraGridColumn31.Header.Appearance = Appearance22
        resources.ApplyResources(UltraGridColumn31.Header, "UltraGridColumn31.Header")
        UltraGridColumn31.Header.VisiblePosition = 4
        UltraGridColumn31.Width = 120
        UltraGridColumn31.ForceApplyResources = "|Header"
        UltraGridColumn32.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance24, "Appearance24")
        resources.ApplyResources(Appearance24.FontData, "Appearance24.FontData")
        Appearance24.ForceApplyResources = "|FontData"
        UltraGridColumn32.CellAppearance = Appearance24
        resources.ApplyResources(Appearance25, "Appearance25")
        resources.ApplyResources(Appearance25.FontData, "Appearance25.FontData")
        Appearance25.ForceApplyResources = "|FontData"
        UltraGridColumn32.Header.Appearance = Appearance25
        UltraGridColumn32.Header.VisiblePosition = 7
        UltraGridColumn33.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance26, "Appearance26")
        resources.ApplyResources(Appearance26.FontData, "Appearance26.FontData")
        Appearance26.ForceApplyResources = "|FontData"
        UltraGridColumn33.CellAppearance = Appearance26
        resources.ApplyResources(Appearance27, "Appearance27")
        resources.ApplyResources(Appearance27.FontData, "Appearance27.FontData")
        Appearance27.ForceApplyResources = "|FontData"
        UltraGridColumn33.Header.Appearance = Appearance27
        resources.ApplyResources(UltraGridColumn33.Header, "UltraGridColumn33.Header")
        UltraGridColumn33.Header.VisiblePosition = 8
        UltraGridColumn33.ForceApplyResources = "Header"
        UltraGridColumn34.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance28, "Appearance28")
        resources.ApplyResources(Appearance28.FontData, "Appearance28.FontData")
        Appearance28.ForceApplyResources = "|FontData"
        UltraGridColumn34.CellAppearance = Appearance28
        resources.ApplyResources(Appearance29, "Appearance29")
        resources.ApplyResources(Appearance29.FontData, "Appearance29.FontData")
        Appearance29.ForceApplyResources = "|FontData"
        UltraGridColumn34.Header.Appearance = Appearance29
        resources.ApplyResources(UltraGridColumn34.Header, "UltraGridColumn34.Header")
        UltraGridColumn34.Header.VisiblePosition = 9
        UltraGridColumn34.ForceApplyResources = "Header"
        UltraGridColumn35.Header.VisiblePosition = 11
        UltraGridColumn36.Header.VisiblePosition = 12
        UltraGridBand4.Columns.AddRange(New Object() {UltraGridColumn24, UltraGridColumn25, UltraGridColumn26, UltraGridColumn27, UltraGridColumn28, UltraGridColumn29, UltraGridColumn30, UltraGridColumn31, UltraGridColumn32, UltraGridColumn33, UltraGridColumn34, UltraGridColumn35, UltraGridColumn36})
        UltraGridBand4.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        resources.ApplyResources(Appearance30, "Appearance30")
        resources.ApplyResources(Appearance30.FontData, "Appearance30.FontData")
        Appearance30.ForceApplyResources = "|FontData"
        SummarySettings1.Appearance = Appearance30
        SummarySettings1.DisplayFormat = "{0:#,##0}"
        resources.ApplyResources(Appearance31.FontData, "Appearance31.FontData")
        resources.ApplyResources(Appearance31, "Appearance31")
        Appearance31.ForceApplyResources = "FontData|"
        SummarySettings1.GroupBySummaryValueAppearance = Appearance31
        resources.ApplyResources(Appearance32, "Appearance32")
        resources.ApplyResources(Appearance32.FontData, "Appearance32.FontData")
        Appearance32.ForceApplyResources = "|FontData"
        SummarySettings2.Appearance = Appearance32
        SummarySettings2.DisplayFormat = "{0:#,##0}"
        resources.ApplyResources(Appearance33.FontData, "Appearance33.FontData")
        resources.ApplyResources(Appearance33, "Appearance33")
        Appearance33.ForceApplyResources = "FontData|"
        SummarySettings2.GroupBySummaryValueAppearance = Appearance33
        resources.ApplyResources(Appearance34, "Appearance34")
        resources.ApplyResources(Appearance34.FontData, "Appearance34.FontData")
        Appearance34.ForceApplyResources = "|FontData"
        SummarySettings3.Appearance = Appearance34
        SummarySettings3.DisplayFormat = "{0:#,##0}"
        resources.ApplyResources(Appearance55.FontData, "Appearance55.FontData")
        resources.ApplyResources(Appearance55, "Appearance55")
        Appearance55.ForceApplyResources = "FontData|"
        SummarySettings3.GroupBySummaryValueAppearance = Appearance55
        UltraGridBand4.Summaries.AddRange(New Infragistics.Win.UltraWinGrid.SummarySettings() {SummarySettings1, SummarySettings2, SummarySettings3})
        UltraGridColumn37.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn37.Header, "UltraGridColumn37.Header")
        UltraGridColumn37.Header.VisiblePosition = 0
        UltraGridColumn37.ForceApplyResources = "Header"
        UltraGridColumn38.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn38.Header, "UltraGridColumn38.Header")
        UltraGridColumn38.Header.VisiblePosition = 1
        UltraGridColumn38.Width = 293
        UltraGridColumn38.ForceApplyResources = "Header"
        UltraGridColumn39.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance56, "Appearance56")
        resources.ApplyResources(Appearance56.FontData, "Appearance56.FontData")
        Appearance56.ForceApplyResources = "|FontData"
        UltraGridColumn39.CellAppearance = Appearance56
        resources.ApplyResources(UltraGridColumn39, "UltraGridColumn39")
        resources.ApplyResources(Appearance57, "Appearance57")
        resources.ApplyResources(Appearance57.FontData, "Appearance57.FontData")
        Appearance57.ForceApplyResources = "|FontData"
        UltraGridColumn39.Header.Appearance = Appearance57
        resources.ApplyResources(UltraGridColumn39.Header, "UltraGridColumn39.Header")
        UltraGridColumn39.Header.VisiblePosition = 3
        UltraGridColumn39.ForceApplyResources = "|Header"
        UltraGridColumn40.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance58, "Appearance58")
        resources.ApplyResources(Appearance58.FontData, "Appearance58.FontData")
        Appearance58.ForceApplyResources = "|FontData"
        UltraGridColumn40.CellAppearance = Appearance58
        resources.ApplyResources(UltraGridColumn40, "UltraGridColumn40")
        resources.ApplyResources(Appearance60, "Appearance60")
        resources.ApplyResources(Appearance60.FontData, "Appearance60.FontData")
        Appearance60.ForceApplyResources = "|FontData"
        UltraGridColumn40.Header.Appearance = Appearance60
        resources.ApplyResources(UltraGridColumn40.Header, "UltraGridColumn40.Header")
        UltraGridColumn40.Header.VisiblePosition = 4
        UltraGridColumn40.ForceApplyResources = "|Header"
        UltraGridColumn41.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn41.Header, "UltraGridColumn41.Header")
        UltraGridColumn41.Header.VisiblePosition = 2
        UltraGridColumn41.ForceApplyResources = "Header"
        UltraGridBand5.Columns.AddRange(New Object() {UltraGridColumn37, UltraGridColumn38, UltraGridColumn39, UltraGridColumn40, UltraGridColumn41})
        UltraGridBand5.Header.Caption = resources.GetString("resource.Caption")
        UltraGridBand5.HeaderVisible = True
        UltraGridBand5.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        UltraGridColumn42.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn42.Header, "UltraGridColumn42.Header")
        UltraGridColumn42.Header.VisiblePosition = 0
        UltraGridColumn42.ForceApplyResources = "Header"
        UltraGridColumn43.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn43.Header, "UltraGridColumn43.Header")
        UltraGridColumn43.Header.VisiblePosition = 1
        UltraGridColumn43.Width = 293
        UltraGridColumn43.ForceApplyResources = "Header"
        UltraGridColumn44.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance61, "Appearance61")
        resources.ApplyResources(Appearance61.FontData, "Appearance61.FontData")
        Appearance61.ForceApplyResources = "|FontData"
        UltraGridColumn44.CellAppearance = Appearance61
        resources.ApplyResources(UltraGridColumn44, "UltraGridColumn44")
        resources.ApplyResources(Appearance62, "Appearance62")
        resources.ApplyResources(Appearance62.FontData, "Appearance62.FontData")
        Appearance62.ForceApplyResources = "|FontData"
        UltraGridColumn44.Header.Appearance = Appearance62
        resources.ApplyResources(UltraGridColumn44.Header, "UltraGridColumn44.Header")
        UltraGridColumn44.Header.VisiblePosition = 3
        UltraGridColumn44.ForceApplyResources = "|Header"
        UltraGridColumn45.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance63, "Appearance63")
        resources.ApplyResources(Appearance63.FontData, "Appearance63.FontData")
        Appearance63.ForceApplyResources = "|FontData"
        UltraGridColumn45.CellAppearance = Appearance63
        resources.ApplyResources(UltraGridColumn45, "UltraGridColumn45")
        resources.ApplyResources(Appearance64, "Appearance64")
        resources.ApplyResources(Appearance64.FontData, "Appearance64.FontData")
        Appearance64.ForceApplyResources = "|FontData"
        UltraGridColumn45.Header.Appearance = Appearance64
        resources.ApplyResources(UltraGridColumn45.Header, "UltraGridColumn45.Header")
        UltraGridColumn45.Header.VisiblePosition = 4
        UltraGridColumn45.ForceApplyResources = "|Header"
        UltraGridColumn46.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn46.Header, "UltraGridColumn46.Header")
        UltraGridColumn46.Header.VisiblePosition = 2
        UltraGridColumn46.ForceApplyResources = "Header"
        UltraGridBand6.Columns.AddRange(New Object() {UltraGridColumn42, UltraGridColumn43, UltraGridColumn44, UltraGridColumn45, UltraGridColumn46})
        UltraGridBand6.Header.Caption = resources.GetString("resource.Caption1")
        UltraGridBand6.HeaderVisible = True
        UltraGridBand6.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        Me.grdLowerBaseOrderList.DisplayLayout.BandsSerializer.Add(UltraGridBand4)
        Me.grdLowerBaseOrderList.DisplayLayout.BandsSerializer.Add(UltraGridBand5)
        Me.grdLowerBaseOrderList.DisplayLayout.BandsSerializer.Add(UltraGridBand6)
        Me.grdLowerBaseOrderList.DisplayLayout.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Me.grdLowerBaseOrderList.DisplayLayout.CaptionVisible = Infragistics.Win.DefaultableBoolean.[False]
        Appearance2.BackColor = System.Drawing.SystemColors.ActiveBorder
        Appearance2.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance2.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance2.BorderColor = System.Drawing.SystemColors.Window
        resources.ApplyResources(Appearance2.FontData, "Appearance2.FontData")
        resources.ApplyResources(Appearance2, "Appearance2")
        Appearance2.ForceApplyResources = "FontData|"
        Me.grdLowerBaseOrderList.DisplayLayout.GroupByBox.Appearance = Appearance2
        Appearance3.ForeColor = System.Drawing.SystemColors.GrayText
        resources.ApplyResources(Appearance3.FontData, "Appearance3.FontData")
        resources.ApplyResources(Appearance3, "Appearance3")
        Appearance3.ForceApplyResources = "FontData|"
        Me.grdLowerBaseOrderList.DisplayLayout.GroupByBox.BandLabelAppearance = Appearance3
        Me.grdLowerBaseOrderList.DisplayLayout.GroupByBox.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Appearance4.BackColor = System.Drawing.SystemColors.ControlLightLight
        Appearance4.BackColor2 = System.Drawing.SystemColors.Control
        Appearance4.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance4.ForeColor = System.Drawing.SystemColors.GrayText
        resources.ApplyResources(Appearance4.FontData, "Appearance4.FontData")
        resources.ApplyResources(Appearance4, "Appearance4")
        Appearance4.ForceApplyResources = "FontData|"
        Me.grdLowerBaseOrderList.DisplayLayout.GroupByBox.PromptAppearance = Appearance4
        Appearance5.BackColor = System.Drawing.SystemColors.Window
        Appearance5.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Appearance5.FontData, "Appearance5.FontData")
        resources.ApplyResources(Appearance5, "Appearance5")
        Appearance5.ForceApplyResources = "FontData|"
        Me.grdLowerBaseOrderList.DisplayLayout.Override.ActiveCellAppearance = Appearance5
        Appearance6.BackColor = System.Drawing.SystemColors.Highlight
        Appearance6.ForeColor = System.Drawing.SystemColors.HighlightText
        resources.ApplyResources(Appearance6.FontData, "Appearance6.FontData")
        resources.ApplyResources(Appearance6, "Appearance6")
        Appearance6.ForceApplyResources = "FontData|"
        Me.grdLowerBaseOrderList.DisplayLayout.Override.ActiveRowAppearance = Appearance6
        Me.grdLowerBaseOrderList.DisplayLayout.Override.BorderStyleCell = Infragistics.Win.UIElementBorderStyle.Dotted
        Me.grdLowerBaseOrderList.DisplayLayout.Override.BorderStyleRow = Infragistics.Win.UIElementBorderStyle.Dotted
        Appearance7.BackColor = System.Drawing.SystemColors.Window
        resources.ApplyResources(Appearance7.FontData, "Appearance7.FontData")
        resources.ApplyResources(Appearance7, "Appearance7")
        Appearance7.ForceApplyResources = "FontData|"
        Me.grdLowerBaseOrderList.DisplayLayout.Override.CardAreaAppearance = Appearance7
        Appearance8.BorderColor = System.Drawing.Color.Silver
        Appearance8.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter
        resources.ApplyResources(Appearance8.FontData, "Appearance8.FontData")
        resources.ApplyResources(Appearance8, "Appearance8")
        Appearance8.ForceApplyResources = "FontData|"
        Me.grdLowerBaseOrderList.DisplayLayout.Override.CellAppearance = Appearance8
        Me.grdLowerBaseOrderList.DisplayLayout.Override.CellPadding = 0
        Appearance9.BackColor = System.Drawing.SystemColors.Control
        Appearance9.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance9.BackGradientAlignment = Infragistics.Win.GradientAlignment.Element
        Appearance9.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance9.BorderColor = System.Drawing.SystemColors.Window
        resources.ApplyResources(Appearance9.FontData, "Appearance9.FontData")
        resources.ApplyResources(Appearance9, "Appearance9")
        Appearance9.ForceApplyResources = "FontData|"
        Me.grdLowerBaseOrderList.DisplayLayout.Override.GroupByRowAppearance = Appearance9
        resources.ApplyResources(Appearance10, "Appearance10")
        resources.ApplyResources(Appearance10.FontData, "Appearance10.FontData")
        Appearance10.ForceApplyResources = "FontData|"
        Me.grdLowerBaseOrderList.DisplayLayout.Override.HeaderAppearance = Appearance10
        Me.grdLowerBaseOrderList.DisplayLayout.Override.HeaderStyle = Infragistics.Win.HeaderStyle.WindowsXPCommand
        Appearance11.BackColor = System.Drawing.SystemColors.Window
        Appearance11.BorderColor = System.Drawing.Color.Silver
        resources.ApplyResources(Appearance11.FontData, "Appearance11.FontData")
        resources.ApplyResources(Appearance11, "Appearance11")
        Appearance11.ForceApplyResources = "FontData|"
        Me.grdLowerBaseOrderList.DisplayLayout.Override.RowAppearance = Appearance11
        Appearance12.BackColor = System.Drawing.SystemColors.ControlLight
        resources.ApplyResources(Appearance12.FontData, "Appearance12.FontData")
        resources.ApplyResources(Appearance12, "Appearance12")
        Appearance12.ForceApplyResources = "FontData|"
        Me.grdLowerBaseOrderList.DisplayLayout.Override.TemplateAddRowAppearance = Appearance12
        resources.ApplyResources(Me.grdLowerBaseOrderList, "grdLowerBaseOrderList")
        Me.grdLowerBaseOrderList.Name = "grdLowerBaseOrderList"
        '
        'UltraCalcManager1
        '
        Me.UltraCalcManager1.ContainingControl = Me
        '
        'dsLowerBase
        '
        UltraDataColumn3.DataType = GetType(Integer)
        UltraDataColumn4.DataType = GetType(Integer)
        UltraDataBand1.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3, UltraDataColumn4, UltraDataColumn5})
        UltraDataColumn8.DataType = GetType(Integer)
        UltraDataColumn9.DataType = GetType(Integer)
        UltraDataBand2.Columns.AddRange(New Object() {UltraDataColumn6, UltraDataColumn7, UltraDataColumn8, UltraDataColumn9, UltraDataColumn10})
        Me.dsLowerBase.Band.ChildBands.AddRange(New Object() {UltraDataBand1, UltraDataBand2})
        UltraDataColumn12.DataType = GetType(Date)
        UltraDataColumn14.DataType = GetType(Integer)
        UltraDataColumn15.DataType = GetType(Integer)
        UltraDataColumn18.DataType = GetType(Integer)
        UltraDataColumn19.DataType = GetType(Boolean)
        UltraDataColumn20.DataType = GetType(Boolean)
        UltraDataColumn21.DataType = GetType(Boolean)
        Me.dsLowerBase.Band.Columns.AddRange(New Object() {UltraDataColumn11, UltraDataColumn12, UltraDataColumn13, UltraDataColumn14, UltraDataColumn15, UltraDataColumn16, UltraDataColumn17, UltraDataColumn18, UltraDataColumn19, UltraDataColumn20, UltraDataColumn21})
        Me.dsLowerBase.Band.Key = "cust_info"
        '
        'ImageList1
        '
        Me.ImageList1.ImageStream = CType(resources.GetObject("ImageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.ImageList1.TransparentColor = System.Drawing.Color.Transparent
        Me.ImageList1.Images.SetKeyName(0, "Refresh.png")
        '
        'UltraTabPageControl1
        '
        Me.UltraTabPageControl1.Controls.Add(Me.grdCat)
        Me.UltraTabPageControl1.Controls.Add(Me.UltraPanel3)
        resources.ApplyResources(Me.UltraTabPageControl1, "UltraTabPageControl1")
        Me.UltraTabPageControl1.Name = "UltraTabPageControl1"
        '
        'grdCat
        '
        Me.grdCat.CalcManager = Me.UltraCalcManager1
        Me.grdCat.DataSource = Me.dsLowerBase
        Appearance37.BackColor = System.Drawing.SystemColors.Window
        Appearance37.BorderColor = System.Drawing.SystemColors.InactiveCaption
        resources.ApplyResources(Appearance37.FontData, "Appearance37.FontData")
        resources.ApplyResources(Appearance37, "Appearance37")
        Appearance37.ForceApplyResources = "FontData|"
        Me.grdCat.DisplayLayout.Appearance = Appearance37
        UltraGridColumn1.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn1.Header, "UltraGridColumn1.Header")
        UltraGridColumn1.Header.VisiblePosition = 0
        UltraGridColumn1.Width = 184
        UltraGridColumn1.ForceApplyResources = "Header"
        UltraGridColumn2.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn2.Header, "UltraGridColumn2.Header")
        UltraGridColumn2.Header.VisiblePosition = 4
        UltraGridColumn2.Width = 133
        UltraGridColumn2.ForceApplyResources = "Header"
        UltraGridColumn3.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn3.Header, "UltraGridColumn3.Header")
        UltraGridColumn3.Header.VisiblePosition = 1
        UltraGridColumn3.Width = 165
        UltraGridColumn3.ForceApplyResources = "Header"
        UltraGridColumn4.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn4.Header, "UltraGridColumn4.Header")
        UltraGridColumn4.Header.VisiblePosition = 2
        UltraGridColumn4.Width = 114
        UltraGridColumn4.ForceApplyResources = "Header"
        UltraGridColumn5.Header.VisiblePosition = 6
        UltraGridColumn6.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn6.Header, "UltraGridColumn6.Header")
        UltraGridColumn6.Header.VisiblePosition = 3
        UltraGridColumn6.Width = 218
        UltraGridColumn6.ForceApplyResources = "Header"
        UltraGridColumn7.Header.VisiblePosition = 5
        UltraGridColumn8.Header.VisiblePosition = 7
        UltraGridColumn9.Header.VisiblePosition = 8
        UltraGridColumn10.Header.VisiblePosition = 9
        UltraGridColumn11.Header.VisiblePosition = 10
        UltraGridColumn12.Header.VisiblePosition = 11
        UltraGridColumn13.Header.VisiblePosition = 12
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn1, UltraGridColumn2, UltraGridColumn3, UltraGridColumn4, UltraGridColumn5, UltraGridColumn6, UltraGridColumn7, UltraGridColumn8, UltraGridColumn9, UltraGridColumn10, UltraGridColumn11, UltraGridColumn12, UltraGridColumn13})
        UltraGridColumn14.Header.VisiblePosition = 0
        UltraGridColumn15.Header.VisiblePosition = 1
        UltraGridColumn16.Header.VisiblePosition = 2
        UltraGridColumn17.Header.VisiblePosition = 3
        UltraGridColumn18.Header.VisiblePosition = 4
        UltraGridBand2.Columns.AddRange(New Object() {UltraGridColumn14, UltraGridColumn15, UltraGridColumn16, UltraGridColumn17, UltraGridColumn18})
        UltraGridColumn19.Header.VisiblePosition = 0
        UltraGridColumn20.Header.VisiblePosition = 1
        UltraGridColumn21.Header.VisiblePosition = 2
        UltraGridColumn22.Header.VisiblePosition = 3
        UltraGridColumn23.Header.VisiblePosition = 4
        UltraGridBand3.Columns.AddRange(New Object() {UltraGridColumn19, UltraGridColumn20, UltraGridColumn21, UltraGridColumn22, UltraGridColumn23})
        Me.grdCat.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Me.grdCat.DisplayLayout.BandsSerializer.Add(UltraGridBand2)
        Me.grdCat.DisplayLayout.BandsSerializer.Add(UltraGridBand3)
        Me.grdCat.DisplayLayout.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Me.grdCat.DisplayLayout.CaptionVisible = Infragistics.Win.DefaultableBoolean.[False]
        Appearance38.BackColor = System.Drawing.SystemColors.ActiveBorder
        Appearance38.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance38.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance38.BorderColor = System.Drawing.SystemColors.Window
        resources.ApplyResources(Appearance38.FontData, "Appearance38.FontData")
        resources.ApplyResources(Appearance38, "Appearance38")
        Appearance38.ForceApplyResources = "FontData|"
        Me.grdCat.DisplayLayout.GroupByBox.Appearance = Appearance38
        Appearance39.ForeColor = System.Drawing.SystemColors.GrayText
        resources.ApplyResources(Appearance39.FontData, "Appearance39.FontData")
        resources.ApplyResources(Appearance39, "Appearance39")
        Appearance39.ForceApplyResources = "FontData|"
        Me.grdCat.DisplayLayout.GroupByBox.BandLabelAppearance = Appearance39
        Me.grdCat.DisplayLayout.GroupByBox.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Appearance40.BackColor = System.Drawing.SystemColors.ControlLightLight
        Appearance40.BackColor2 = System.Drawing.SystemColors.Control
        Appearance40.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance40.ForeColor = System.Drawing.SystemColors.GrayText
        resources.ApplyResources(Appearance40.FontData, "Appearance40.FontData")
        resources.ApplyResources(Appearance40, "Appearance40")
        Appearance40.ForceApplyResources = "FontData|"
        Me.grdCat.DisplayLayout.GroupByBox.PromptAppearance = Appearance40
        Appearance41.BackColor = System.Drawing.SystemColors.Window
        Appearance41.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Appearance41.FontData, "Appearance41.FontData")
        resources.ApplyResources(Appearance41, "Appearance41")
        Appearance41.ForceApplyResources = "FontData|"
        Me.grdCat.DisplayLayout.Override.ActiveCellAppearance = Appearance41
        Appearance42.BackColor = System.Drawing.SystemColors.Highlight
        Appearance42.ForeColor = System.Drawing.SystemColors.HighlightText
        resources.ApplyResources(Appearance42.FontData, "Appearance42.FontData")
        resources.ApplyResources(Appearance42, "Appearance42")
        Appearance42.ForceApplyResources = "FontData|"
        Me.grdCat.DisplayLayout.Override.ActiveRowAppearance = Appearance42
        Me.grdCat.DisplayLayout.Override.BorderStyleCell = Infragistics.Win.UIElementBorderStyle.Dotted
        Me.grdCat.DisplayLayout.Override.BorderStyleRow = Infragistics.Win.UIElementBorderStyle.Dotted
        Appearance43.BackColor = System.Drawing.SystemColors.Window
        resources.ApplyResources(Appearance43.FontData, "Appearance43.FontData")
        resources.ApplyResources(Appearance43, "Appearance43")
        Appearance43.ForceApplyResources = "FontData|"
        Me.grdCat.DisplayLayout.Override.CardAreaAppearance = Appearance43
        Appearance44.BorderColor = System.Drawing.Color.Silver
        Appearance44.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter
        resources.ApplyResources(Appearance44.FontData, "Appearance44.FontData")
        resources.ApplyResources(Appearance44, "Appearance44")
        Appearance44.ForceApplyResources = "FontData|"
        Me.grdCat.DisplayLayout.Override.CellAppearance = Appearance44
        Me.grdCat.DisplayLayout.Override.CellPadding = 0
        Appearance45.BackColor = System.Drawing.SystemColors.Control
        Appearance45.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance45.BackGradientAlignment = Infragistics.Win.GradientAlignment.Element
        Appearance45.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance45.BorderColor = System.Drawing.SystemColors.Window
        resources.ApplyResources(Appearance45.FontData, "Appearance45.FontData")
        resources.ApplyResources(Appearance45, "Appearance45")
        Appearance45.ForceApplyResources = "FontData|"
        Me.grdCat.DisplayLayout.Override.GroupByRowAppearance = Appearance45
        resources.ApplyResources(Appearance46, "Appearance46")
        resources.ApplyResources(Appearance46.FontData, "Appearance46.FontData")
        Appearance46.ForceApplyResources = "FontData|"
        Me.grdCat.DisplayLayout.Override.HeaderAppearance = Appearance46
        Me.grdCat.DisplayLayout.Override.HeaderStyle = Infragistics.Win.HeaderStyle.WindowsXPCommand
        Appearance47.BackColor = System.Drawing.SystemColors.Window
        Appearance47.BorderColor = System.Drawing.Color.Silver
        resources.ApplyResources(Appearance47.FontData, "Appearance47.FontData")
        resources.ApplyResources(Appearance47, "Appearance47")
        Appearance47.ForceApplyResources = "FontData|"
        Me.grdCat.DisplayLayout.Override.RowAppearance = Appearance47
        Appearance48.BackColor = System.Drawing.SystemColors.ControlLight
        resources.ApplyResources(Appearance48.FontData, "Appearance48.FontData")
        resources.ApplyResources(Appearance48, "Appearance48")
        Appearance48.ForceApplyResources = "FontData|"
        Me.grdCat.DisplayLayout.Override.TemplateAddRowAppearance = Appearance48
        resources.ApplyResources(Me.grdCat, "grdCat")
        Me.grdCat.Name = "grdCat"
        '
        'UltraPanel3
        '
        Appearance49.BackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(255, Byte), Integer))
        resources.ApplyResources(Appearance49.FontData, "Appearance49.FontData")
        resources.ApplyResources(Appearance49, "Appearance49")
        Appearance49.ForceApplyResources = "FontData|"
        Me.UltraPanel3.Appearance = Appearance49
        '
        'UltraPanel3.ClientArea
        '
        Me.UltraPanel3.ClientArea.Controls.Add(Me.lblCatCount)
        Me.UltraPanel3.ClientArea.Controls.Add(Me.btnSearch)
        Me.UltraPanel3.ClientArea.Controls.Add(Me.cbxCustCat)
        Me.UltraPanel3.ClientArea.Controls.Add(Me.UltraLabel6)
        resources.ApplyResources(Me.UltraPanel3, "UltraPanel3")
        Me.UltraPanel3.Name = "UltraPanel3"
        '
        'lblCatCount
        '
        resources.ApplyResources(Appearance50, "Appearance50")
        resources.ApplyResources(Appearance50.FontData, "Appearance50.FontData")
        Appearance50.ForceApplyResources = "FontData|"
        Me.lblCatCount.Appearance = Appearance50
        resources.ApplyResources(Me.lblCatCount, "lblCatCount")
        Me.lblCatCount.Name = "lblCatCount"
        '
        'btnSearch
        '
        Appearance35.Image = "Refresh.png"
        resources.ApplyResources(Appearance35.FontData, "Appearance35.FontData")
        resources.ApplyResources(Appearance35, "Appearance35")
        Appearance35.ForceApplyResources = "FontData|"
        Me.btnSearch.Appearance = Appearance35
        Me.btnSearch.ButtonStyle = Infragistics.Win.UIElementButtonStyle.ButtonSoft
        resources.ApplyResources(Me.btnSearch, "btnSearch")
        Me.btnSearch.ImageList = Me.ImageList1
        Me.btnSearch.Name = "btnSearch"
        '
        'cbxCustCat
        '
        resources.ApplyResources(Me.cbxCustCat, "cbxCustCat")
        Me.cbxCustCat.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cbxCustCat.Name = "cbxCustCat"
        '
        'UltraLabel6
        '
        resources.ApplyResources(Appearance51, "Appearance51")
        resources.ApplyResources(Appearance51.FontData, "Appearance51.FontData")
        Appearance51.ForceApplyResources = "FontData|"
        Me.UltraLabel6.Appearance = Appearance51
        resources.ApplyResources(Me.UltraLabel6, "UltraLabel6")
        Me.UltraLabel6.Name = "UltraLabel6"
        '
        'dsSource
        '
        Me.dsSource.Band.Columns.AddRange(New Object() {UltraDataColumn22, UltraDataColumn23, UltraDataColumn24, UltraDataColumn25, UltraDataColumn26})
        Me.dsSource.Band.Key = "customer"
        '
        'dsTranDate
        '
        UltraDataColumn27.DataType = GetType(System.Guid)
        UltraDataColumn30.DataType = GetType(Integer)
        UltraDataColumn31.DataType = GetType(Boolean)
        UltraDataColumn34.DataType = GetType(Date)
        UltraDataColumn35.DataType = GetType(Integer)
        Me.dsTranDate.Band.Columns.AddRange(New Object() {UltraDataColumn27, UltraDataColumn28, UltraDataColumn29, UltraDataColumn30, UltraDataColumn31, UltraDataColumn32, UltraDataColumn33, UltraDataColumn34, UltraDataColumn35})
        Me.dsTranDate.Band.Key = "ord010"
        '
        'dsTranAmount
        '
        UltraDataColumn36.DataType = GetType(System.Guid)
        UltraDataColumn39.DataType = GetType(Integer)
        UltraDataColumn40.DataType = GetType(Boolean)
        UltraDataColumn43.DataType = GetType(Date)
        UltraDataColumn44.DataType = GetType(Integer)
        Me.dsTranAmount.Band.Columns.AddRange(New Object() {UltraDataColumn36, UltraDataColumn37, UltraDataColumn38, UltraDataColumn39, UltraDataColumn40, UltraDataColumn41, UltraDataColumn42, UltraDataColumn43, UltraDataColumn44})
        Me.dsTranAmount.Band.Key = "ord010"
        '
        'dsOrdItem
        '
        UltraDataColumn50.DataType = GetType(Integer)
        UltraDataColumn51.DataType = GetType(Integer)
        UltraDataColumn52.DataType = GetType(Integer)
        UltraDataColumn53.DataType = GetType(Integer)
        Me.dsOrdItem.Band.Columns.AddRange(New Object() {UltraDataColumn45, UltraDataColumn46, UltraDataColumn47, UltraDataColumn48, UltraDataColumn49, UltraDataColumn50, UltraDataColumn51, UltraDataColumn52, UltraDataColumn53})
        Me.dsOrdItem.Band.Key = "ord010"
        '
        'dsNewCust
        '
        UltraDataColumn57.DataType = GetType(Integer)
        UltraDataColumn58.DataType = GetType(Integer)
        UltraDataColumn59.DataType = GetType(Integer)
        UltraDataBand4.Columns.AddRange(New Object() {UltraDataColumn54, UltraDataColumn55, UltraDataColumn56, UltraDataColumn57, UltraDataColumn58, UltraDataColumn59})
        UltraDataBand3.ChildBands.AddRange(New Object() {UltraDataBand4})
        UltraDataColumn62.DataType = GetType(Date)
        UltraDataColumn64.DataType = GetType(Integer)
        UltraDataBand3.Columns.AddRange(New Object() {UltraDataColumn60, UltraDataColumn61, UltraDataColumn62, UltraDataColumn63, UltraDataColumn64})
        Me.dsNewCust.Band.ChildBands.AddRange(New Object() {UltraDataBand3})
        UltraDataColumn65.DataType = GetType(Integer)
        UltraDataColumn66.DataType = GetType(Double)
        UltraDataColumn67.DataType = GetType(Double)
        UltraDataColumn68.DataType = GetType(Integer)
        Me.dsNewCust.Band.Columns.AddRange(New Object() {UltraDataColumn65, UltraDataColumn66, UltraDataColumn67, UltraDataColumn68})
        Me.dsNewCust.Band.Key = "cust_info"
        '
        'dsClassify
        '
        UltraDataColumn69.DataType = GetType(System.Guid)
        UltraDataColumn70.DataType = GetType(System.Guid)
        UltraDataColumn73.DataType = GetType(Integer)
        UltraDataColumn74.DataType = GetType(Integer)
        UltraDataColumn75.DataType = GetType(Integer)
        UltraDataColumn76.DataType = GetType(Integer)
        UltraDataColumn78.DataType = GetType(Date)
        UltraDataBand5.Columns.AddRange(New Object() {UltraDataColumn69, UltraDataColumn70, UltraDataColumn71, UltraDataColumn72, UltraDataColumn73, UltraDataColumn74, UltraDataColumn75, UltraDataColumn76, UltraDataColumn77, UltraDataColumn78, UltraDataColumn79, UltraDataColumn80, UltraDataColumn81, UltraDataColumn82, UltraDataColumn83})
        UltraDataColumn84.DataType = GetType(System.Guid)
        UltraDataColumn85.DataType = GetType(System.Guid)
        UltraDataColumn87.DataType = GetType(Integer)
        UltraDataColumn91.DataType = GetType(Integer)
        UltraDataColumn92.DataType = GetType(Integer)
        UltraDataColumn93.DataType = GetType(Integer)
        UltraDataColumn94.DataType = GetType(Integer)
        UltraDataBand6.Columns.AddRange(New Object() {UltraDataColumn84, UltraDataColumn85, UltraDataColumn86, UltraDataColumn87, UltraDataColumn88, UltraDataColumn89, UltraDataColumn90, UltraDataColumn91, UltraDataColumn92, UltraDataColumn93, UltraDataColumn94})
        UltraDataColumn95.DataType = GetType(System.Guid)
        UltraDataColumn99.DataType = GetType(Integer)
        UltraDataColumn101.DataType = GetType(Date)
        UltraDataBand7.Columns.AddRange(New Object() {UltraDataColumn95, UltraDataColumn96, UltraDataColumn97, UltraDataColumn98, UltraDataColumn99, UltraDataColumn100, UltraDataColumn101, UltraDataColumn102})
        Me.dsClassify.Band.ChildBands.AddRange(New Object() {UltraDataBand5, UltraDataBand6, UltraDataBand7})
        UltraDataColumn103.DataType = GetType(System.Guid)
        UltraDataColumn106.DataType = GetType(Boolean)
        UltraDataColumn107.DataType = GetType(Boolean)
        UltraDataColumn108.DataType = GetType(Integer)
        UltraDataColumn109.DataType = GetType(Boolean)
        UltraDataColumn110.DataType = GetType(Boolean)
        UltraDataColumn113.DataType = GetType(Date)
        UltraDataColumn114.DataType = GetType(Integer)
        Me.dsClassify.Band.Columns.AddRange(New Object() {UltraDataColumn103, UltraDataColumn104, UltraDataColumn105, UltraDataColumn106, UltraDataColumn107, UltraDataColumn108, UltraDataColumn109, UltraDataColumn110, UltraDataColumn111, UltraDataColumn112, UltraDataColumn113, UltraDataColumn114})
        Me.dsClassify.Band.Key = "ord010"
        '
        'FrmAppointmentSearch_Fill_Panel
        '
        '
        'FrmAppointmentSearch_Fill_Panel.ClientArea
        '
        Me.FrmAppointmentSearch_Fill_Panel.ClientArea.Controls.Add(Me.tabCtrl)
        Me.FrmAppointmentSearch_Fill_Panel.ClientArea.Controls.Add(Me.btnClose)
        Me.FrmAppointmentSearch_Fill_Panel.ClientArea.Controls.Add(Me.UltraPanel2)
        Me.FrmAppointmentSearch_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        resources.ApplyResources(Me.FrmAppointmentSearch_Fill_Panel, "FrmAppointmentSearch_Fill_Panel")
        Me.FrmAppointmentSearch_Fill_Panel.Name = "FrmAppointmentSearch_Fill_Panel"
        '
        'tabCtrl
        '
        resources.ApplyResources(Appearance36.FontData, "Appearance36.FontData")
        resources.ApplyResources(Appearance36, "Appearance36")
        Appearance36.ForceApplyResources = "FontData|"
        Me.tabCtrl.Appearance = Appearance36
        Me.tabCtrl.Controls.Add(Me.UltraTabSharedControlsPage1)
        Me.tabCtrl.Controls.Add(Me.UltraTabPageControl1)
        Me.tabCtrl.Controls.Add(Me.UltraTabPageControl6)
        resources.ApplyResources(Me.tabCtrl, "tabCtrl")
        Me.tabCtrl.Name = "tabCtrl"
        Me.tabCtrl.SharedControlsPage = Me.UltraTabSharedControlsPage1
        UltraTab1.Key = "LowerBaseOrder"
        UltraTab1.TabPage = Me.UltraTabPageControl6
        resources.ApplyResources(UltraTab1, "UltraTab1")
        UltraTab1.ForceApplyResources = ""
        UltraTab2.Key = "NonOpRate"
        UltraTab2.TabPage = Me.UltraTabPageControl1
        resources.ApplyResources(UltraTab2, "UltraTab2")
        UltraTab2.Visible = False
        UltraTab2.ForceApplyResources = ""
        Me.tabCtrl.Tabs.AddRange(New Infragistics.Win.UltraWinTabControl.UltraTab() {UltraTab1, UltraTab2})
        '
        'UltraTabSharedControlsPage1
        '
        resources.ApplyResources(Me.UltraTabSharedControlsPage1, "UltraTabSharedControlsPage1")
        Me.UltraTabSharedControlsPage1.Name = "UltraTabSharedControlsPage1"
        '
        'btnClose
        '
        Me.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel
        resources.ApplyResources(Me.btnClose, "btnClose")
        Me.btnClose.Name = "btnClose"
        Me.btnClose.UseVisualStyleBackColor = True
        '
        'UltraPanel2
        '
        Appearance162.BackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(255, Byte), Integer))
        resources.ApplyResources(Appearance162.FontData, "Appearance162.FontData")
        resources.ApplyResources(Appearance162, "Appearance162")
        Appearance162.ForceApplyResources = "FontData|"
        Me.UltraPanel2.Appearance = Appearance162
        '
        'UltraPanel2.ClientArea
        '
        Me.UltraPanel2.ClientArea.Controls.Add(Me.UltraLabel8)
        resources.ApplyResources(Me.UltraPanel2, "UltraPanel2")
        Me.UltraPanel2.Name = "UltraPanel2"
        '
        'UltraLabel8
        '
        resources.ApplyResources(Appearance163, "Appearance163")
        resources.ApplyResources(Appearance163.FontData, "Appearance163.FontData")
        Appearance163.ForceApplyResources = "FontData|"
        Me.UltraLabel8.Appearance = Appearance163
        resources.ApplyResources(Me.UltraLabel8, "UltraLabel8")
        Me.UltraLabel8.Name = "UltraLabel8"
        '
        '_FrmAppointmentSearch_Toolbars_Dock_Area_Left
        '
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Left.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._FrmAppointmentSearch_Toolbars_Dock_Area_Left, "_FrmAppointmentSearch_Toolbars_Dock_Area_Left")
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Left.Name = "_FrmAppointmentSearch_Toolbars_Dock_Area_Left"
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'UltraToolbarsManager1
        '
        Me.UltraToolbarsManager1.DesignerFlags = 1
        Me.UltraToolbarsManager1.DockWithinContainer = Me
        Me.UltraToolbarsManager1.DockWithinContainerBaseType = GetType(System.Windows.Forms.Form)
        Me.UltraToolbarsManager1.ShowFullMenusDelay = 500
        Me.UltraToolbarsManager1.Style = Infragistics.Win.UltraWinToolbars.ToolbarStyle.Office2007
        UltraToolbar1.DockedColumn = 0
        UltraToolbar1.DockedRow = 0
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1, ButtonTool3})
        resources.ApplyResources(UltraToolbar1, "UltraToolbar1")
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
        resources.ApplyResources(Appearance172.FontData, "Appearance172.FontData")
        Appearance172.Image = CType(resources.GetObject("Appearance172.Image"), Object)
        resources.ApplyResources(Appearance172, "Appearance172")
        Appearance172.ForceApplyResources = "FontData|"
        ButtonTool2.SharedPropsInternal.AppearancesSmall.Appearance = Appearance172
        resources.ApplyResources(ButtonTool2.SharedPropsInternal, "ButtonTool2.SharedPropsInternal")
        ButtonTool2.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool2.ForceApplyResources = "SharedPropsInternal"
        Appearance173.Image = CType(resources.GetObject("Appearance173.Image"), Object)
        resources.ApplyResources(Appearance173.FontData, "Appearance173.FontData")
        resources.ApplyResources(Appearance173, "Appearance173")
        Appearance173.ForceApplyResources = "FontData|"
        ButtonTool8.SharedPropsInternal.AppearancesSmall.Appearance = Appearance173
        resources.ApplyResources(ButtonTool8.SharedPropsInternal, "ButtonTool8.SharedPropsInternal")
        ButtonTool8.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool8.SharedPropsInternal.Enabled = False
        ButtonTool8.ForceApplyResources = "SharedPropsInternal"
        resources.ApplyResources(PopupMenuTool1.SharedPropsInternal, "PopupMenuTool1.SharedPropsInternal")
        PopupMenuTool1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool6, ButtonTool7})
        PopupMenuTool1.ForceApplyResources = "SharedPropsInternal"
        Appearance174.Image = CType(resources.GetObject("Appearance174.Image"), Object)
        resources.ApplyResources(Appearance174.FontData, "Appearance174.FontData")
        resources.ApplyResources(Appearance174, "Appearance174")
        Appearance174.ForceApplyResources = "FontData|"
        ButtonTool4.SharedPropsInternal.AppearancesSmall.Appearance = Appearance174
        resources.ApplyResources(ButtonTool4.SharedPropsInternal, "ButtonTool4.SharedPropsInternal")
        ButtonTool4.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool4.SharedPropsInternal.Enabled = False
        ButtonTool4.ForceApplyResources = "SharedPropsInternal"
        resources.ApplyResources(ButtonTool9.SharedPropsInternal, "ButtonTool9.SharedPropsInternal")
        ButtonTool9.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool9.SharedPropsInternal.Enabled = False
        ButtonTool9.ForceApplyResources = "SharedPropsInternal"
        Appearance175.Image = CType(resources.GetObject("Appearance175.Image"), Object)
        resources.ApplyResources(Appearance175.FontData, "Appearance175.FontData")
        resources.ApplyResources(Appearance175, "Appearance175")
        Appearance175.ForceApplyResources = "FontData|"
        ButtonTool12.SharedPropsInternal.AppearancesSmall.Appearance = Appearance175
        resources.ApplyResources(ButtonTool12.SharedPropsInternal, "ButtonTool12.SharedPropsInternal")
        ButtonTool12.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool12.SharedPropsInternal.Enabled = False
        ButtonTool12.ForceApplyResources = "SharedPropsInternal"
        Appearance23.Image = CType(resources.GetObject("Appearance23.Image"), Object)
        resources.ApplyResources(Appearance23.FontData, "Appearance23.FontData")
        resources.ApplyResources(Appearance23, "Appearance23")
        Appearance23.ForceApplyResources = "FontData|"
        ButtonTool5.SharedPropsInternal.AppearancesSmall.Appearance = Appearance23
        resources.ApplyResources(ButtonTool5.SharedPropsInternal, "ButtonTool5.SharedPropsInternal")
        ButtonTool5.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool5.ForceApplyResources = "SharedPropsInternal"
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool2, ButtonTool8, PopupMenuTool1, ButtonTool4, ButtonTool9, ButtonTool12, ButtonTool5})
        '
        '_FrmAppointmentSearch_Toolbars_Dock_Area_Right
        '
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Right.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._FrmAppointmentSearch_Toolbars_Dock_Area_Right, "_FrmAppointmentSearch_Toolbars_Dock_Area_Right")
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Right.Name = "_FrmAppointmentSearch_Toolbars_Dock_Area_Right"
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_FrmAppointmentSearch_Toolbars_Dock_Area_Top
        '
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Top.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._FrmAppointmentSearch_Toolbars_Dock_Area_Top, "_FrmAppointmentSearch_Toolbars_Dock_Area_Top")
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Top.Name = "_FrmAppointmentSearch_Toolbars_Dock_Area_Top"
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_FrmAppointmentSearch_Toolbars_Dock_Area_Bottom
        '
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._FrmAppointmentSearch_Toolbars_Dock_Area_Bottom, "_FrmAppointmentSearch_Toolbars_Dock_Area_Bottom")
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Bottom.Name = "_FrmAppointmentSearch_Toolbars_Dock_Area_Bottom"
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        resources.ApplyResources(Me.ContextMenuStrip1, "ContextMenuStrip1")
        '
        'bwLoading
        '
        '
        'bwInitLoad
        '
        '
        'bwLoadBaseLIst
        '
        '
        'bwLoadOrderItems
        '
        '
        'dtpBasePrice
        '
        Me.dtpBasePrice.AllowNull = False
        Me.dtpBasePrice.DataValue = New Date(2021, 9, 1, 0, 0, 0, 0)
        resources.ApplyResources(Me.dtpBasePrice, "dtpBasePrice")
        Me.dtpBasePrice.Month = 9
        Me.dtpBasePrice.Name = "dtpBasePrice"
        Me.dtpBasePrice.OpenFullPermission = False
        Me.dtpBasePrice.PermissionType = Clinic13.ucYearMonth.enuPermissionType.Limited
        Me.dtpBasePrice.SizeInPoints = 0!
        Me.dtpBasePrice.Year = 2021
        '
        'UltraLabel17
        '
        resources.ApplyResources(Appearance53, "Appearance53")
        resources.ApplyResources(Appearance53.FontData, "Appearance53.FontData")
        Appearance53.ForceApplyResources = "FontData|"
        Me.UltraLabel17.Appearance = Appearance53
        resources.ApplyResources(Me.UltraLabel17, "UltraLabel17")
        Me.UltraLabel17.Name = "UltraLabel17"
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.cboCreateUser)
        Me.Panel1.Controls.Add(Me.UltraLabel1)
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Name = "Panel1"
        '
        'UltraLabel1
        '
        resources.ApplyResources(Appearance54, "Appearance54")
        resources.ApplyResources(Appearance54.FontData, "Appearance54.FontData")
        Appearance54.ForceApplyResources = "FontData|"
        Me.UltraLabel1.Appearance = Appearance54
        resources.ApplyResources(Me.UltraLabel1, "UltraLabel1")
        Me.UltraLabel1.Name = "UltraLabel1"
        '
        'cboCreateUser
        '
        resources.ApplyResources(Me.cboCreateUser, "cboCreateUser")
        Me.cboCreateUser.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        ValueListItem1.CheckState = System.Windows.Forms.CheckState.Checked
        ValueListItem1.DataValue = ""
        resources.ApplyResources(ValueListItem1, "ValueListItem1")
        ValueListItem1.ForceApplyResources = ""
        Me.cboCreateUser.Items.AddRange(New Infragistics.Win.ValueListItem() {ValueListItem1})
        Me.cboCreateUser.Name = "cboCreateUser"
        '
        'UltraLabel2
        '
        resources.ApplyResources(Appearance59, "Appearance59")
        resources.ApplyResources(Appearance59.FontData, "Appearance59.FontData")
        Appearance59.ForceApplyResources = "FontData|"
        Me.UltraLabel2.Appearance = Appearance59
        resources.ApplyResources(Me.UltraLabel2, "UltraLabel2")
        Me.UltraLabel2.Name = "UltraLabel2"
        '
        'txtPerc
        '
        resources.ApplyResources(Appearance13.FontData, "Appearance13.FontData")
        resources.ApplyResources(Appearance13, "Appearance13")
        Appearance13.ForceApplyResources = "FontData|"
        Me.txtPerc.Appearance = Appearance13
        resources.ApplyResources(Me.txtPerc, "txtPerc")
        Me.txtPerc.Name = "txtPerc"
        '
        'UltraLabel3
        '
        resources.ApplyResources(Appearance188, "Appearance188")
        resources.ApplyResources(Appearance188.FontData, "Appearance188.FontData")
        Appearance188.ForceApplyResources = "FontData|"
        Me.UltraLabel3.Appearance = Appearance188
        resources.ApplyResources(Me.UltraLabel3, "UltraLabel3")
        Me.UltraLabel3.Name = "UltraLabel3"
        '
        'btnFind1
        '
        Appearance178.Image = "Refresh.png"
        resources.ApplyResources(Appearance178.FontData, "Appearance178.FontData")
        resources.ApplyResources(Appearance178, "Appearance178")
        Appearance178.ForceApplyResources = "FontData|"
        Me.btnFind1.Appearance = Appearance178
        Me.btnFind1.ButtonStyle = Infragistics.Win.UIElementButtonStyle.ButtonSoft
        resources.ApplyResources(Me.btnFind1, "btnFind1")
        Me.btnFind1.ImageList = Me.ImageList1
        Me.btnFind1.Name = "btnFind1"
        '
        'UltraPanel6
        '
        Appearance181.BackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(255, Byte), Integer))
        resources.ApplyResources(Appearance181.FontData, "Appearance181.FontData")
        resources.ApplyResources(Appearance181, "Appearance181")
        Appearance181.ForceApplyResources = "FontData|"
        Me.UltraPanel6.Appearance = Appearance181
        '
        'UltraPanel6.ClientArea
        '
        Me.UltraPanel6.ClientArea.Controls.Add(Me.btnFind1)
        Me.UltraPanel6.ClientArea.Controls.Add(Me.Panel2)
        Me.UltraPanel6.ClientArea.Controls.Add(Me.UltraLabel3)
        Me.UltraPanel6.ClientArea.Controls.Add(Me.txtPerc)
        Me.UltraPanel6.ClientArea.Controls.Add(Me.UltraLabel2)
        Me.UltraPanel6.ClientArea.Controls.Add(Me.Panel1)
        Me.UltraPanel6.ClientArea.Controls.Add(Me.ucYM)
        Me.UltraPanel6.ClientArea.Controls.Add(Me.UltraLabel17)
        resources.ApplyResources(Me.UltraPanel6, "UltraPanel6")
        Me.UltraPanel6.Name = "UltraPanel6"
        '
        'UltraLabel4
        '
        resources.ApplyResources(Appearance52, "Appearance52")
        resources.ApplyResources(Appearance52.FontData, "Appearance52.FontData")
        Appearance52.ForceApplyResources = "FontData|"
        Me.UltraLabel4.Appearance = Appearance52
        resources.ApplyResources(Me.UltraLabel4, "UltraLabel4")
        Me.UltraLabel4.Name = "UltraLabel4"
        '
        'chkRedo
        '
        resources.ApplyResources(Appearance16.FontData, "Appearance16.FontData")
        resources.ApplyResources(Appearance16, "Appearance16")
        Appearance16.ForceApplyResources = "FontData|"
        Me.chkRedo.Appearance = Appearance16
        resources.ApplyResources(Me.chkRedo, "chkRedo")
        Me.chkRedo.Name = "chkRedo"
        '
        'chkPublicRelation
        '
        resources.ApplyResources(Appearance17.FontData, "Appearance17.FontData")
        resources.ApplyResources(Appearance17, "Appearance17")
        Appearance17.ForceApplyResources = "FontData|"
        Me.chkPublicRelation.Appearance = Appearance17
        resources.ApplyResources(Me.chkPublicRelation, "chkPublicRelation")
        Me.chkPublicRelation.Name = "chkPublicRelation"
        '
        'chkPortrait
        '
        resources.ApplyResources(Appearance15.FontData, "Appearance15.FontData")
        resources.ApplyResources(Appearance15, "Appearance15")
        Appearance15.ForceApplyResources = "FontData|"
        Me.chkPortrait.Appearance = Appearance15
        resources.ApplyResources(Me.chkPortrait, "chkPortrait")
        Me.chkPortrait.Name = "chkPortrait"
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.chkPortrait)
        Me.Panel2.Controls.Add(Me.chkPublicRelation)
        Me.Panel2.Controls.Add(Me.chkRedo)
        Me.Panel2.Controls.Add(Me.UltraLabel4)
        resources.ApplyResources(Me.Panel2, "Panel2")
        Me.Panel2.Name = "Panel2"
        '
        'ucYM
        '
        Me.ucYM.AllowNull = False
        Me.ucYM.DataValue = New Date(2021, 9, 1, 0, 0, 0, 0)
        resources.ApplyResources(Me.ucYM, "ucYM")
        Me.ucYM.Month = 9
        Me.ucYM.Name = "ucYM"
        Me.ucYM.OpenFullPermission = False
        Me.ucYM.PermissionType = Clinic13.ucYearMonth.enuPermissionType.Limited
        Me.ucYM.SizeInPoints = 0!
        Me.ucYM.Year = 2021
        '
        'Frm訂單分析
        '
        Me.AcceptButton = Me.btnSearch
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.btnClose
        Me.Controls.Add(Me.FrmAppointmentSearch_Fill_Panel)
        Me.Controls.Add(Me._FrmAppointmentSearch_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._FrmAppointmentSearch_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._FrmAppointmentSearch_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me._FrmAppointmentSearch_Toolbars_Dock_Area_Top)
        Me.KeyPreview = True
        Me.Name = "Frm訂單分析"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.UltraTabPageControl6.ResumeLayout(False)
        CType(Me.grdLowerBaseOrderList, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraCalcManager1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsLowerBase, System.ComponentModel.ISupportInitialize).EndInit()
        Me.UltraTabPageControl1.ResumeLayout(False)
        CType(Me.grdCat, System.ComponentModel.ISupportInitialize).EndInit()
        Me.UltraPanel3.ClientArea.ResumeLayout(False)
        Me.UltraPanel3.ResumeLayout(False)
        CType(Me.cbxCustCat, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsTranDate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsTranAmount, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsOrdItem, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsNewCust, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsClassify, System.ComponentModel.ISupportInitialize).EndInit()
        Me.FrmAppointmentSearch_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.FrmAppointmentSearch_Fill_Panel.ResumeLayout(False)
        CType(Me.tabCtrl, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tabCtrl.ResumeLayout(False)
        Me.UltraPanel2.ClientArea.ResumeLayout(False)
        Me.UltraPanel2.ResumeLayout(False)
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        CType(Me.cboCreateUser, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtPerc, System.ComponentModel.ISupportInitialize).EndInit()
        Me.UltraPanel6.ClientArea.ResumeLayout(False)
        Me.UltraPanel6.ResumeLayout(False)
        CType(Me.chkRedo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.chkPublicRelation, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.chkPortrait, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents FrmAppointmentSearch_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents _FrmAppointmentSearch_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _FrmAppointmentSearch_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _FrmAppointmentSearch_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _FrmAppointmentSearch_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents btnSearch As Infragistics.Win.Misc.UltraButton
    Friend WithEvents ImageList1 As System.Windows.Forms.ImageList
    Friend WithEvents grdLowerBaseOrderList As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents dsLowerBase As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents UltraCalcManager1 As Infragistics.Win.UltraWinCalcManager.UltraCalcManager
    Friend WithEvents UltraPanel2 As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents UltraLabel8 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents ContextMenuStrip1 As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents UltraPanel3 As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents UltraLabel6 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents tabCtrl As Infragistics.Win.UltraWinTabControl.UltraTabControl
    Friend WithEvents UltraTabSharedControlsPage1 As Infragistics.Win.UltraWinTabControl.UltraTabSharedControlsPage
    Friend WithEvents UltraTabPageControl1 As Infragistics.Win.UltraWinTabControl.UltraTabPageControl
    Friend WithEvents UltraTabPageControl6 As Infragistics.Win.UltraWinTabControl.UltraTabPageControl
    Friend WithEvents dsClassify As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents dsSource As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents dsTranDate As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents grdCat As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents cbxCustCat As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents dsTranAmount As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents dsOrdItem As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents lblCatCount As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents dsNewCust As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents bwLoading As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwInitLoad As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwLoadBaseLIst As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwLoadOrderItems As System.ComponentModel.BackgroundWorker
    Friend WithEvents dtpBasePrice As ucYearMonth
    Friend WithEvents UltraPanel6 As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents btnFind1 As Infragistics.Win.Misc.UltraButton
    Friend WithEvents Panel2 As Panel
    Friend WithEvents chkPortrait As Infragistics.Win.UltraWinEditors.UltraCheckEditor
    Friend WithEvents chkPublicRelation As Infragistics.Win.UltraWinEditors.UltraCheckEditor
    Friend WithEvents chkRedo As Infragistics.Win.UltraWinEditors.UltraCheckEditor
    Friend WithEvents UltraLabel4 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel3 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtPerc As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel1 As Panel
    Friend WithEvents cboCreateUser As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents ucYM As ucYearMonth
    Friend WithEvents UltraLabel17 As Infragistics.Win.Misc.UltraLabel
End Class
