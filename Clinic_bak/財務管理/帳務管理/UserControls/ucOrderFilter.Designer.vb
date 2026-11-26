<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ucOrderFilter
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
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
        Dim Appearance51 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
        Dim UltraGridColumn4 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
        Dim UltraGridColumn5 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_date", -1, Nothing, 0, Infragistics.Win.UltraWinGrid.SortIndicator.Ascending, False)
        Dim UltraGridColumn6 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name")
        Dim UltraGridColumn7 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_price")
        Dim Appearance54 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance55 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn8 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payment")
        Dim Appearance56 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance57 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn9 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_user")
        Dim UltraGridColumn10 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("comment")
        Dim Appearance75 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance76 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings1 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "payment", 4, True, "Band 0", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "payment", 4, True)
        Dim Appearance77 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance79 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance58 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance60 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance63 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance67 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance68 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance69 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance70 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance71 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance72 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance73 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance74 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_date")
        Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn4 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_price")
        Dim UltraDataColumn5 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payment")
        Dim UltraDataColumn6 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_user")
        Dim UltraDataColumn7 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("comment")
        Dim Appearance133 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand2 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
        Dim UltraGridColumn11 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("IsChecked")
        Dim Appearance80 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn12 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("PaymentType")
        Dim Appearance81 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance83 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance137 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance138 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance150 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance151 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance152 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance153 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance154 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance155 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance156 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance157 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance158 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn8 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("IsChecked")
        Dim UltraDataColumn9 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("PaymentType")
        Dim Appearance20 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance23 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance42 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn10 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn11 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_date")
        Dim UltraDataColumn12 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn13 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_price")
        Dim UltraDataColumn14 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payment")
        Dim UltraDataColumn15 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_user")
        Dim Appearance82 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand3 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
        Dim UltraGridColumn13 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
        Dim UltraGridColumn14 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_date", -1, Nothing, 0, Infragistics.Win.UltraWinGrid.SortIndicator.Ascending, False)
        Dim UltraGridColumn15 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name")
        Dim UltraGridColumn16 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_price")
        Dim Appearance84 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance85 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn17 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payment")
        Dim Appearance87 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance89 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn18 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_user")
        Dim Appearance94 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance95 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings2 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "payment", 4, True, "Band 0", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "payment", 4, True)
        Dim Appearance96 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance97 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance90 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance91 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance92 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance93 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance119 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance120 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance121 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance122 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance123 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance124 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance125 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn16 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn17 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_date")
        Dim UltraDataColumn18 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn19 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_price")
        Dim UltraDataColumn20 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payment")
        Dim UltraDataColumn21 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_user")
        Dim Appearance224 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand4 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
        Dim UltraGridColumn19 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_id")
        Dim UltraGridColumn20 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name")
        Dim Appearance98 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance99 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance227 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance228 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance229 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance230 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance231 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance232 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance233 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance234 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance235 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance236 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance237 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn22 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_id")
        Dim UltraDataColumn23 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim Appearance169 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand5 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
        Dim UltraGridColumn21 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("heal_item_no")
        Dim UltraGridColumn22 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("full_name")
        Dim Appearance100 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance101 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance184 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance196 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance197 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance198 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance199 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance200 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance201 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance202 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance203 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance204 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance205 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn24 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("heal_item_no")
        Dim UltraDataColumn25 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("full_name")
        Dim Appearance45 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ucOrderFilter))
        Dim Appearance46 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance43 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance26 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand6 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
        Dim UltraGridColumn23 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("IsChecked")
        Dim Appearance102 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn24 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ReceiptType")
        Dim Appearance103 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance104 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance30 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance31 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance32 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance33 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance34 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance35 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance36 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance37 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance38 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance39 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance40 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn26 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("IsChecked")
        Dim UltraDataColumn27 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ReceiptType")
        Dim Appearance64 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand7 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
        Dim UltraGridColumn25 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("IsChecked")
        Dim Appearance105 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn26 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("PaymentType")
        Dim Appearance106 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance107 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance18 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance19 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance21 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance22 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance24 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance27 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance29 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance65 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance66 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance78 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn28 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("IsChecked")
        Dim UltraDataColumn29 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("PaymentType")
        Dim Appearance47 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance208 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand8 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
        Dim UltraGridColumn27 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_id")
        Dim UltraGridColumn28 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name")
        Dim Appearance108 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance109 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance211 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance212 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance213 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance214 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance215 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance216 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance217 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance218 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance219 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance220 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance221 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn30 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_id")
        Dim UltraDataColumn31 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim Appearance166 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance168 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance28 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance126 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance127 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance128 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn32 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("heal_item_no")
        Dim UltraDataColumn33 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("full_name")
        Dim UltraDataColumn34 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("HasRecordLog")
        Dim UltraDataColumn35 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("IsChecked")
        Dim UltraDataColumn36 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ReceiptType")
        Dim Appearance132 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand9 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
        Dim UltraGridColumn29 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
        Dim UltraGridColumn30 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_date", -1, Nothing, 0, Infragistics.Win.UltraWinGrid.SortIndicator.Ascending, False)
        Dim UltraGridColumn31 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name")
        Dim UltraGridColumn32 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_price")
        Dim Appearance110 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance111 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn33 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payment")
        Dim Appearance112 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance113 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn34 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_user")
        Dim UltraGridColumn35 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("comment")
        Dim Appearance114 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance115 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings3 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, "", "payment", 4, True, "Band 0", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "payment", 4, True)
        Dim Appearance116 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance117 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance139 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance140 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance141 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance142 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance143 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance144 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance145 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance146 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance147 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance148 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance149 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn37 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn38 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_date")
        Dim UltraDataColumn39 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn40 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_price")
        Dim UltraDataColumn41 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payment")
        Dim UltraDataColumn42 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_user")
        Dim UltraDataColumn43 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("comment")
        Dim Appearance167 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand10 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
        Dim UltraGridColumn1 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("heal_item_no")
        Dim UltraGridColumn2 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("full_name")
        Dim UltraGridColumn3 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("HasRecordLog")
        Dim Appearance49 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance50 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance52 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance53 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance170 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance171 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance172 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance173 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance174 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance175 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance176 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance177 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance178 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance179 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance180 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance25 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance61 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance86 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance88 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance44 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance135 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand11 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
        Dim UltraGridColumn36 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
        Dim UltraGridColumn37 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_date", -1, Nothing, 0, Infragistics.Win.UltraWinGrid.SortIndicator.Ascending, False)
        Dim UltraGridColumn38 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name")
        Dim UltraGridColumn39 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_price")
        Dim Appearance118 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance129 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn40 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payment")
        Dim Appearance130 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance131 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn41 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_user")
        Dim Appearance134 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance136 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance207 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance209 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance210 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance222 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance223 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance225 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance226 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance238 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance239 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance240 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance241 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance59 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand12 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
        Dim UltraGridColumn42 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
        Dim UltraGridColumn43 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_date", -1, Nothing, 0, Infragistics.Win.UltraWinGrid.SortIndicator.Ascending, False)
        Dim UltraGridColumn44 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name")
        Dim UltraGridColumn45 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_price")
        Dim Appearance159 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance160 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn46 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payment")
        Dim Appearance161 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance162 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn47 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_user")
        Dim UltraGridColumn48 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("HasSpecialItem")
        Dim Appearance163 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn49 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("HasSheetClaim")
        Dim Appearance164 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn50 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("HasReceiptClaim")
        Dim Appearance165 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn51 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("HasSecretGarden")
        Dim Appearance182 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance183 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance206 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings4 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "payment", 4, True, "Band 0", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "payment", 4, True)
        Dim Appearance242 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance243 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance10 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn44 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn45 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_date")
        Dim UltraDataColumn46 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn47 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_price")
        Dim UltraDataColumn48 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payment")
        Dim UltraDataColumn49 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_user")
        Dim UltraDataColumn50 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("HasSpecialItem")
        Dim UltraDataColumn51 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("HasSheetClaim")
        Dim UltraDataColumn52 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("HasReceiptClaim")
        Dim UltraDataColumn53 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("HasSecretGarden")
        Dim Appearance181 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand13 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
        Dim UltraGridColumn52 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("IsChecked")
        Dim Appearance244 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn53 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ReceiptType")
        Dim Appearance245 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance246 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance185 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance186 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance187 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance188 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance189 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance190 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance191 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance192 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance193 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance194 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance195 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance62 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance41 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance48 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.pnlPayment = New System.Windows.Forms.Panel()
        Me.pnlPaymentTypeContent = New System.Windows.Forms.Panel()
        Me.pnlPreView_PaymentType = New System.Windows.Forms.Panel()
        Me.grdPreview_PaymentType = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsPreview_PaymentType = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.UltraSplitter1 = New Infragistics.Win.Misc.UltraSplitter()
        Me.grpPaymentType = New System.Windows.Forms.Panel()
        Me.grdPaymentType = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsPaymentType = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.lblPaymentTypeInfo = New Infragistics.Win.Misc.UltraLabel()
        Me.btnPreviewPaymentType = New Infragistics.Win.Misc.UltraButton()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.dsOrderNumber = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.pnlCustomer = New System.Windows.Forms.Panel()
        Me.pnlPreview_Customer = New System.Windows.Forms.Panel()
        Me.pnlPreview_CustOrders = New System.Windows.Forms.Panel()
        Me.grdPreviewCustOrders = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsPreviewCustDisplayOrders = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.UltraSplitter12 = New Infragistics.Win.Misc.UltraSplitter()
        Me.pnlPreview_CustList = New System.Windows.Forms.Panel()
        Me.grdPreview_CustList = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsPreview_CustList = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.UltraSplitter11 = New Infragistics.Win.Misc.UltraSplitter()
        Me.pnlCust_LeftPane = New System.Windows.Forms.Panel()
        Me.pnlCust_HealItem = New System.Windows.Forms.Panel()
        Me.grdCust_HealItem = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsCust_HealItem = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.Panel13 = New System.Windows.Forms.Panel()
        Me.btnRemoveCust_HealItem = New Infragistics.Win.Misc.UltraButton()
        Me.btnAddCust_HealItem = New Infragistics.Win.Misc.UltraButton()
        Me.UltraLabel9 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraSplitter10 = New Infragistics.Win.Misc.UltraSplitter()
        Me.pnlCust_Receipt = New System.Windows.Forms.Panel()
        Me.grdCust_Receipt = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsCust_Receipt = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.Panel11 = New System.Windows.Forms.Panel()
        Me.UltraLabel8 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraSplitter9 = New Infragistics.Win.Misc.UltraSplitter()
        Me.pnlCust_PaymentType = New System.Windows.Forms.Panel()
        Me.grdCust_PaymentType = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsCust_PaymentType = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.Panel8 = New System.Windows.Forms.Panel()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraSplitter8 = New Infragistics.Win.Misc.UltraSplitter()
        Me.pnlCust_CustID = New System.Windows.Forms.Panel()
        Me.grdCust_CustID = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsCust_CustID = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.pnlHeader_CustID = New System.Windows.Forms.Panel()
        Me.btnRemoveCust_CustID = New Infragistics.Win.Misc.UltraButton()
        Me.btnAddCust_CustID = New Infragistics.Win.Misc.UltraButton()
        Me.UltraLabel7 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.lblCustomerInfo = New Infragistics.Win.Misc.UltraLabel()
        Me.btnPreviewCustomer = New Infragistics.Win.Misc.UltraButton()
        Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel()
        Me.dsHealItem = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.dsReceipts = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.pnlHealItem = New System.Windows.Forms.Panel()
        Me.pnlHealItemContent = New System.Windows.Forms.Panel()
        Me.pnlPreview_HealItem = New System.Windows.Forms.Panel()
        Me.grdPreview_HealItem = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsPreview_HealItem = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.UltraSplitter3 = New Infragistics.Win.Misc.UltraSplitter()
        Me.Panel10 = New System.Windows.Forms.Panel()
        Me.grdHealItem = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.lblHealItemInfo = New Infragistics.Win.Misc.UltraLabel()
        Me.btnPreviewHealItem = New Infragistics.Win.Misc.UltraButton()
        Me.btnRemoveHealItem = New Infragistics.Win.Misc.UltraButton()
        Me.btnAddHealItem = New Infragistics.Win.Misc.UltraButton()
        Me.UltraLabel4 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.grdOrderNumber = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.pnlOrderNumber = New System.Windows.Forms.Panel()
        Me.lblOrderNumberInfo = New Infragistics.Win.Misc.UltraLabel()
        Me.btnRemoveOrderNum = New Infragistics.Win.Misc.UltraButton()
        Me.btnAddOrderNum = New Infragistics.Win.Misc.UltraButton()
        Me.UltraLabel5 = New Infragistics.Win.Misc.UltraLabel()
        Me.pnlOrderReceipts = New System.Windows.Forms.Panel()
        Me.pnlReceiptContent = New System.Windows.Forms.Panel()
        Me.pnlPreview_Receipt = New System.Windows.Forms.Panel()
        Me.grdPreview_Receipt = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsPreview_Receipt = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.UltraSplitter2 = New Infragistics.Win.Misc.UltraSplitter()
        Me.grdReceipt = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.Panel7 = New System.Windows.Forms.Panel()
        Me.lblOrderRecepitsInfo = New Infragistics.Win.Misc.UltraLabel()
        Me.btnPreviewReceipt = New Infragistics.Win.Misc.UltraButton()
        Me.UltraLabel6 = New Infragistics.Win.Misc.UltraLabel()
        Me.bwInitLoad = New System.ComponentModel.BackgroundWorker()
        Me.bwUpdate = New System.ComponentModel.BackgroundWorker()
        Me.bwPreviewReceipt = New System.ComponentModel.BackgroundWorker()
        Me.UltraSplitter4 = New Infragistics.Win.Misc.UltraSplitter()
        Me.UltraSplitter5 = New Infragistics.Win.Misc.UltraSplitter()
        Me.UltraSplitter6 = New Infragistics.Win.Misc.UltraSplitter()
        Me.UltraSplitter7 = New Infragistics.Win.Misc.UltraSplitter()
        Me.bwPreviewHealItem = New System.ComponentModel.BackgroundWorker()
        Me.bwPreviewPaymentType = New System.ComponentModel.BackgroundWorker()
        Me.bwPreviewAllData = New System.ComponentModel.BackgroundWorker()
        Me.bwPreviewCustomer = New System.ComponentModel.BackgroundWorker()
        Me.bwPreview_Cust_LoadOrder = New System.ComponentModel.BackgroundWorker()
        Me.bwLoadOrderNumber = New System.ComponentModel.BackgroundWorker()
        Me.pnlPayment.SuspendLayout()
        Me.pnlPaymentTypeContent.SuspendLayout()
        Me.pnlPreView_PaymentType.SuspendLayout()
        CType(Me.grdPreview_PaymentType, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsPreview_PaymentType, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grpPaymentType.SuspendLayout()
        CType(Me.grdPaymentType, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsPaymentType, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        CType(Me.dsOrderNumber, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlCustomer.SuspendLayout()
        Me.pnlPreview_Customer.SuspendLayout()
        Me.pnlPreview_CustOrders.SuspendLayout()
        CType(Me.grdPreviewCustOrders, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsPreviewCustDisplayOrders, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlPreview_CustList.SuspendLayout()
        CType(Me.grdPreview_CustList, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsPreview_CustList, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlCust_LeftPane.SuspendLayout()
        Me.pnlCust_HealItem.SuspendLayout()
        CType(Me.grdCust_HealItem, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsCust_HealItem, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel13.SuspendLayout()
        Me.pnlCust_Receipt.SuspendLayout()
        CType(Me.grdCust_Receipt, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsCust_Receipt, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel11.SuspendLayout()
        Me.pnlCust_PaymentType.SuspendLayout()
        CType(Me.grdCust_PaymentType, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsCust_PaymentType, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel8.SuspendLayout()
        Me.pnlCust_CustID.SuspendLayout()
        CType(Me.grdCust_CustID, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsCust_CustID, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlHeader_CustID.SuspendLayout()
        Me.Panel4.SuspendLayout()
        CType(Me.dsHealItem, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsReceipts, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlHealItem.SuspendLayout()
        Me.pnlHealItemContent.SuspendLayout()
        Me.pnlPreview_HealItem.SuspendLayout()
        CType(Me.grdPreview_HealItem, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsPreview_HealItem, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel10.SuspendLayout()
        CType(Me.grdHealItem, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel5.SuspendLayout()
        Me.Panel3.SuspendLayout()
        CType(Me.grdOrderNumber, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlOrderNumber.SuspendLayout()
        Me.pnlOrderReceipts.SuspendLayout()
        Me.pnlReceiptContent.SuspendLayout()
        Me.pnlPreview_Receipt.SuspendLayout()
        CType(Me.grdPreview_Receipt, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsPreview_Receipt, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.grdReceipt, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel7.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlPayment
        '
        Me.pnlPayment.Controls.Add(Me.pnlPaymentTypeContent)
        Me.pnlPayment.Controls.Add(Me.Panel2)
        Me.pnlPayment.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlPayment.Location = New System.Drawing.Point(0, 506)
        Me.pnlPayment.Name = "pnlPayment"
        Me.pnlPayment.Size = New System.Drawing.Size(1396, 225)
        Me.pnlPayment.TabIndex = 2
        '
        'pnlPaymentTypeContent
        '
        Me.pnlPaymentTypeContent.Controls.Add(Me.pnlPreView_PaymentType)
        Me.pnlPaymentTypeContent.Controls.Add(Me.UltraSplitter1)
        Me.pnlPaymentTypeContent.Controls.Add(Me.grpPaymentType)
        Me.pnlPaymentTypeContent.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlPaymentTypeContent.Location = New System.Drawing.Point(0, 30)
        Me.pnlPaymentTypeContent.Name = "pnlPaymentTypeContent"
        Me.pnlPaymentTypeContent.Size = New System.Drawing.Size(1396, 195)
        Me.pnlPaymentTypeContent.TabIndex = 9
        '
        'pnlPreView_PaymentType
        '
        Me.pnlPreView_PaymentType.Controls.Add(Me.grdPreview_PaymentType)
        Me.pnlPreView_PaymentType.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlPreView_PaymentType.Location = New System.Drawing.Point(215, 0)
        Me.pnlPreView_PaymentType.Name = "pnlPreView_PaymentType"
        Me.pnlPreView_PaymentType.Size = New System.Drawing.Size(1181, 195)
        Me.pnlPreView_PaymentType.TabIndex = 9
        '
        'grdPreview_PaymentType
        '
        Me.grdPreview_PaymentType.DataSource = Me.dsPreview_PaymentType
        Appearance51.BackColor = System.Drawing.SystemColors.Window
        Appearance51.BorderColor = System.Drawing.SystemColors.InactiveCaption
        Me.grdPreview_PaymentType.DisplayLayout.Appearance = Appearance51
        UltraGridColumn4.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn4.Header.Caption = "訂單編號"
        UltraGridColumn4.Header.VisiblePosition = 1
        UltraGridColumn4.Width = 157
        UltraGridColumn5.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn5.Header.Caption = "訂單日期"
        UltraGridColumn5.Header.VisiblePosition = 0
        UltraGridColumn5.Width = 164
        UltraGridColumn6.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn6.Header.Caption = "客戶名稱"
        UltraGridColumn6.Header.VisiblePosition = 2
        UltraGridColumn7.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance54.TextHAlignAsString = "Right"
        UltraGridColumn7.CellAppearance = Appearance54
        UltraGridColumn7.Format = "#,##0"
        Appearance55.TextHAlignAsString = "Right"
        UltraGridColumn7.Header.Appearance = Appearance55
        UltraGridColumn7.Header.Caption = "訂單金額"
        UltraGridColumn7.Header.VisiblePosition = 3
        UltraGridColumn8.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance56.TextHAlignAsString = "Right"
        UltraGridColumn8.CellAppearance = Appearance56
        UltraGridColumn8.Format = "#,##0"
        Appearance57.TextHAlignAsString = "Right"
        UltraGridColumn8.Header.Appearance = Appearance57
        UltraGridColumn8.Header.Caption = "實收金額"
        UltraGridColumn8.Header.VisiblePosition = 4
        UltraGridColumn9.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn9.Header.Caption = "建單人員"
        UltraGridColumn9.Header.VisiblePosition = 5
        UltraGridColumn10.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn10.Header.Caption = "備註"
        UltraGridColumn10.Header.VisiblePosition = 6
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn4, UltraGridColumn5, UltraGridColumn6, UltraGridColumn7, UltraGridColumn8, UltraGridColumn9, UltraGridColumn10})
        Appearance75.FontData.SizeInPoints = 11.0!
        UltraGridBand1.Override.CellAppearance = Appearance75
        Appearance76.FontData.SizeInPoints = 11.0!
        UltraGridBand1.Override.HeaderAppearance = Appearance76
        Appearance77.TextHAlignAsString = "Right"
        SummarySettings1.Appearance = Appearance77
        SummarySettings1.DisplayFormat = "{0:#,##0}"
        SummarySettings1.GroupBySummaryValueAppearance = Appearance79
        UltraGridBand1.Summaries.AddRange(New Infragistics.Win.UltraWinGrid.SummarySettings() {SummarySettings1})
        Me.grdPreview_PaymentType.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Me.grdPreview_PaymentType.DisplayLayout.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Me.grdPreview_PaymentType.DisplayLayout.CaptionVisible = Infragistics.Win.DefaultableBoolean.[False]
        Appearance58.BackColor = System.Drawing.SystemColors.ActiveBorder
        Appearance58.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance58.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance58.BorderColor = System.Drawing.SystemColors.Window
        Me.grdPreview_PaymentType.DisplayLayout.GroupByBox.Appearance = Appearance58
        Appearance60.ForeColor = System.Drawing.SystemColors.GrayText
        Me.grdPreview_PaymentType.DisplayLayout.GroupByBox.BandLabelAppearance = Appearance60
        Me.grdPreview_PaymentType.DisplayLayout.GroupByBox.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Appearance63.BackColor = System.Drawing.SystemColors.ControlLightLight
        Appearance63.BackColor2 = System.Drawing.SystemColors.Control
        Appearance63.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance63.ForeColor = System.Drawing.SystemColors.GrayText
        Me.grdPreview_PaymentType.DisplayLayout.GroupByBox.PromptAppearance = Appearance63
        Appearance67.BackColor = System.Drawing.SystemColors.Window
        Appearance67.ForeColor = System.Drawing.SystemColors.ControlText
        Me.grdPreview_PaymentType.DisplayLayout.Override.ActiveCellAppearance = Appearance67
        Appearance68.BackColor = System.Drawing.SystemColors.Highlight
        Appearance68.ForeColor = System.Drawing.SystemColors.HighlightText
        Me.grdPreview_PaymentType.DisplayLayout.Override.ActiveRowAppearance = Appearance68
        Me.grdPreview_PaymentType.DisplayLayout.Override.BorderStyleCell = Infragistics.Win.UIElementBorderStyle.Dotted
        Me.grdPreview_PaymentType.DisplayLayout.Override.BorderStyleRow = Infragistics.Win.UIElementBorderStyle.Dotted
        Appearance69.BackColor = System.Drawing.SystemColors.Window
        Me.grdPreview_PaymentType.DisplayLayout.Override.CardAreaAppearance = Appearance69
        Appearance70.BorderColor = System.Drawing.Color.Silver
        Appearance70.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter
        Me.grdPreview_PaymentType.DisplayLayout.Override.CellAppearance = Appearance70
        Me.grdPreview_PaymentType.DisplayLayout.Override.CellPadding = 0
        Appearance71.BackColor = System.Drawing.SystemColors.Control
        Appearance71.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance71.BackGradientAlignment = Infragistics.Win.GradientAlignment.Element
        Appearance71.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance71.BorderColor = System.Drawing.SystemColors.Window
        Me.grdPreview_PaymentType.DisplayLayout.Override.GroupByRowAppearance = Appearance71
        Appearance72.TextHAlignAsString = "Left"
        Me.grdPreview_PaymentType.DisplayLayout.Override.HeaderAppearance = Appearance72
        Me.grdPreview_PaymentType.DisplayLayout.Override.HeaderStyle = Infragistics.Win.HeaderStyle.WindowsXPCommand
        Appearance73.BackColor = System.Drawing.SystemColors.Window
        Appearance73.BorderColor = System.Drawing.Color.Silver
        Me.grdPreview_PaymentType.DisplayLayout.Override.RowAppearance = Appearance73
        Appearance74.BackColor = System.Drawing.SystemColors.ControlLight
        Me.grdPreview_PaymentType.DisplayLayout.Override.TemplateAddRowAppearance = Appearance74
        Me.grdPreview_PaymentType.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdPreview_PaymentType.Location = New System.Drawing.Point(0, 0)
        Me.grdPreview_PaymentType.Name = "grdPreview_PaymentType"
        Me.grdPreview_PaymentType.Size = New System.Drawing.Size(1181, 195)
        Me.grdPreview_PaymentType.TabIndex = 8
        Me.grdPreview_PaymentType.Text = "UltraGrid1"
        '
        'dsPreview_PaymentType
        '
        UltraDataColumn4.DataType = GetType(Integer)
        UltraDataColumn5.DataType = GetType(Integer)
        Me.dsPreview_PaymentType.Band.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3, UltraDataColumn4, UltraDataColumn5, UltraDataColumn6, UltraDataColumn7})
        '
        'UltraSplitter1
        '
        Me.UltraSplitter1.Location = New System.Drawing.Point(205, 0)
        Me.UltraSplitter1.Name = "UltraSplitter1"
        Me.UltraSplitter1.RestoreExtent = 0
        Me.UltraSplitter1.Size = New System.Drawing.Size(10, 195)
        Me.UltraSplitter1.TabIndex = 5
        '
        'grpPaymentType
        '
        Me.grpPaymentType.Controls.Add(Me.grdPaymentType)
        Me.grpPaymentType.Dock = System.Windows.Forms.DockStyle.Left
        Me.grpPaymentType.Location = New System.Drawing.Point(0, 0)
        Me.grpPaymentType.Name = "grpPaymentType"
        Me.grpPaymentType.Size = New System.Drawing.Size(205, 195)
        Me.grpPaymentType.TabIndex = 3
        '
        'grdPaymentType
        '
        Me.grdPaymentType.DataSource = Me.dsPaymentType
        Appearance133.BackColor = System.Drawing.SystemColors.Window
        Appearance133.BorderColor = System.Drawing.SystemColors.InactiveCaption
        Me.grdPaymentType.DisplayLayout.Appearance = Appearance133
        Appearance80.TextHAlignAsString = "Center"
        UltraGridColumn11.CellAppearance = Appearance80
        UltraGridColumn11.Header.Caption = ""
        UltraGridColumn11.Header.VisiblePosition = 0
        UltraGridColumn12.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn12.Header.Caption = "收款方式"
        UltraGridColumn12.Header.VisiblePosition = 1
        UltraGridBand2.Columns.AddRange(New Object() {UltraGridColumn11, UltraGridColumn12})
        Appearance81.FontData.SizeInPoints = 11.0!
        UltraGridBand2.Override.CellAppearance = Appearance81
        Appearance83.FontData.SizeInPoints = 11.0!
        UltraGridBand2.Override.HeaderAppearance = Appearance83
        Me.grdPaymentType.DisplayLayout.BandsSerializer.Add(UltraGridBand2)
        Me.grdPaymentType.DisplayLayout.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Me.grdPaymentType.DisplayLayout.CaptionVisible = Infragistics.Win.DefaultableBoolean.[False]
        Appearance137.BackColor = System.Drawing.SystemColors.ActiveBorder
        Appearance137.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance137.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance137.BorderColor = System.Drawing.SystemColors.Window
        Me.grdPaymentType.DisplayLayout.GroupByBox.Appearance = Appearance137
        Appearance138.ForeColor = System.Drawing.SystemColors.GrayText
        Me.grdPaymentType.DisplayLayout.GroupByBox.BandLabelAppearance = Appearance138
        Me.grdPaymentType.DisplayLayout.GroupByBox.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Appearance150.BackColor = System.Drawing.SystemColors.ControlLightLight
        Appearance150.BackColor2 = System.Drawing.SystemColors.Control
        Appearance150.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance150.ForeColor = System.Drawing.SystemColors.GrayText
        Me.grdPaymentType.DisplayLayout.GroupByBox.PromptAppearance = Appearance150
        Appearance151.BackColor = System.Drawing.SystemColors.Window
        Appearance151.ForeColor = System.Drawing.SystemColors.ControlText
        Me.grdPaymentType.DisplayLayout.Override.ActiveCellAppearance = Appearance151
        Appearance152.BackColor = System.Drawing.SystemColors.Highlight
        Appearance152.ForeColor = System.Drawing.SystemColors.HighlightText
        Me.grdPaymentType.DisplayLayout.Override.ActiveRowAppearance = Appearance152
        Me.grdPaymentType.DisplayLayout.Override.BorderStyleCell = Infragistics.Win.UIElementBorderStyle.Dotted
        Me.grdPaymentType.DisplayLayout.Override.BorderStyleRow = Infragistics.Win.UIElementBorderStyle.Dotted
        Appearance153.BackColor = System.Drawing.SystemColors.Window
        Me.grdPaymentType.DisplayLayout.Override.CardAreaAppearance = Appearance153
        Appearance154.BorderColor = System.Drawing.Color.Silver
        Appearance154.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter
        Me.grdPaymentType.DisplayLayout.Override.CellAppearance = Appearance154
        Me.grdPaymentType.DisplayLayout.Override.CellPadding = 0
        Appearance155.BackColor = System.Drawing.SystemColors.Control
        Appearance155.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance155.BackGradientAlignment = Infragistics.Win.GradientAlignment.Element
        Appearance155.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance155.BorderColor = System.Drawing.SystemColors.Window
        Me.grdPaymentType.DisplayLayout.Override.GroupByRowAppearance = Appearance155
        Appearance156.TextHAlignAsString = "Left"
        Me.grdPaymentType.DisplayLayout.Override.HeaderAppearance = Appearance156
        Me.grdPaymentType.DisplayLayout.Override.HeaderStyle = Infragistics.Win.HeaderStyle.WindowsXPCommand
        Appearance157.BackColor = System.Drawing.SystemColors.Window
        Appearance157.BorderColor = System.Drawing.Color.Silver
        Me.grdPaymentType.DisplayLayout.Override.RowAppearance = Appearance157
        Appearance158.BackColor = System.Drawing.SystemColors.ControlLight
        Me.grdPaymentType.DisplayLayout.Override.TemplateAddRowAppearance = Appearance158
        Me.grdPaymentType.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdPaymentType.Location = New System.Drawing.Point(0, 0)
        Me.grdPaymentType.Name = "grdPaymentType"
        Me.grdPaymentType.Size = New System.Drawing.Size(205, 195)
        Me.grdPaymentType.TabIndex = 5
        Me.grdPaymentType.Text = "UltraGrid1"
        '
        'dsPaymentType
        '
        UltraDataColumn8.DataType = GetType(Boolean)
        Me.dsPaymentType.Band.Columns.AddRange(New Object() {UltraDataColumn8, UltraDataColumn9})
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(170, Byte), Integer))
        Me.Panel2.Controls.Add(Me.lblPaymentTypeInfo)
        Me.Panel2.Controls.Add(Me.btnPreviewPaymentType)
        Me.Panel2.Controls.Add(Me.UltraLabel1)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(1396, 30)
        Me.Panel2.TabIndex = 2
        '
        'lblPaymentTypeInfo
        '
        Appearance20.FontData.BoldAsString = "False"
        Appearance20.TextHAlignAsString = "Left"
        Appearance20.TextVAlignAsString = "Middle"
        Me.lblPaymentTypeInfo.Appearance = Appearance20
        Me.lblPaymentTypeInfo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblPaymentTypeInfo.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lblPaymentTypeInfo.Location = New System.Drawing.Point(323, 0)
        Me.lblPaymentTypeInfo.Name = "lblPaymentTypeInfo"
        Me.lblPaymentTypeInfo.Size = New System.Drawing.Size(1073, 30)
        Me.lblPaymentTypeInfo.TabIndex = 9
        '
        'btnPreviewPaymentType
        '
        Appearance23.Image = Global.Clinic13.My.Resources.Resources.search1
        Me.btnPreviewPaymentType.Appearance = Appearance23
        Me.btnPreviewPaymentType.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnPreviewPaymentType.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.btnPreviewPaymentType.Location = New System.Drawing.Point(215, 0)
        Me.btnPreviewPaymentType.Name = "btnPreviewPaymentType"
        Me.btnPreviewPaymentType.Size = New System.Drawing.Size(108, 30)
        Me.btnPreviewPaymentType.TabIndex = 4
        Me.btnPreviewPaymentType.Text = "預覽訂單"
        '
        'UltraLabel1
        '
        Appearance42.FontData.BoldAsString = "True"
        Appearance42.TextHAlignAsString = "Left"
        Appearance42.TextVAlignAsString = "Middle"
        Me.UltraLabel1.Appearance = Appearance42
        Me.UltraLabel1.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel1.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel1.Name = "UltraLabel1"
        Me.UltraLabel1.Size = New System.Drawing.Size(215, 30)
        Me.UltraLabel1.TabIndex = 0
        Me.UltraLabel1.Text = "以 [收款方式] 為條件:"
        '
        'dsOrderNumber
        '
        UltraDataColumn13.DataType = GetType(Integer)
        UltraDataColumn14.DataType = GetType(Integer)
        Me.dsOrderNumber.Band.Columns.AddRange(New Object() {UltraDataColumn10, UltraDataColumn11, UltraDataColumn12, UltraDataColumn13, UltraDataColumn14, UltraDataColumn15})
        '
        'pnlCustomer
        '
        Me.pnlCustomer.Controls.Add(Me.pnlPreview_Customer)
        Me.pnlCustomer.Controls.Add(Me.UltraSplitter11)
        Me.pnlCustomer.Controls.Add(Me.pnlCust_LeftPane)
        Me.pnlCustomer.Controls.Add(Me.Panel4)
        Me.pnlCustomer.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlCustomer.Location = New System.Drawing.Point(0, 741)
        Me.pnlCustomer.Name = "pnlCustomer"
        Me.pnlCustomer.Size = New System.Drawing.Size(1396, 826)
        Me.pnlCustomer.TabIndex = 3
        '
        'pnlPreview_Customer
        '
        Me.pnlPreview_Customer.Controls.Add(Me.pnlPreview_CustOrders)
        Me.pnlPreview_Customer.Controls.Add(Me.UltraSplitter12)
        Me.pnlPreview_Customer.Controls.Add(Me.pnlPreview_CustList)
        Me.pnlPreview_Customer.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlPreview_Customer.Location = New System.Drawing.Point(328, 30)
        Me.pnlPreview_Customer.Name = "pnlPreview_Customer"
        Me.pnlPreview_Customer.Size = New System.Drawing.Size(1068, 796)
        Me.pnlPreview_Customer.TabIndex = 7
        '
        'pnlPreview_CustOrders
        '
        Me.pnlPreview_CustOrders.Controls.Add(Me.grdPreviewCustOrders)
        Me.pnlPreview_CustOrders.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlPreview_CustOrders.Location = New System.Drawing.Point(229, 0)
        Me.pnlPreview_CustOrders.Name = "pnlPreview_CustOrders"
        Me.pnlPreview_CustOrders.Size = New System.Drawing.Size(839, 796)
        Me.pnlPreview_CustOrders.TabIndex = 1
        '
        'grdPreviewCustOrders
        '
        Me.grdPreviewCustOrders.DataSource = Me.dsPreviewCustDisplayOrders
        Appearance82.BackColor = System.Drawing.SystemColors.Window
        Appearance82.BorderColor = System.Drawing.SystemColors.InactiveCaption
        Me.grdPreviewCustOrders.DisplayLayout.Appearance = Appearance82
        UltraGridColumn13.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn13.Header.Caption = "訂單編號"
        UltraGridColumn13.Header.VisiblePosition = 1
        UltraGridColumn13.Width = 157
        UltraGridColumn14.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn14.Header.Caption = "訂單日期"
        UltraGridColumn14.Header.VisiblePosition = 0
        UltraGridColumn14.Width = 164
        UltraGridColumn15.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn15.Header.Caption = "客戶名稱"
        UltraGridColumn15.Header.VisiblePosition = 2
        UltraGridColumn16.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance84.TextHAlignAsString = "Right"
        UltraGridColumn16.CellAppearance = Appearance84
        UltraGridColumn16.Format = "#,##0"
        Appearance85.TextHAlignAsString = "Right"
        UltraGridColumn16.Header.Appearance = Appearance85
        UltraGridColumn16.Header.Caption = "訂單金額"
        UltraGridColumn16.Header.VisiblePosition = 3
        UltraGridColumn17.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance87.TextHAlignAsString = "Right"
        UltraGridColumn17.CellAppearance = Appearance87
        UltraGridColumn17.Format = "#,##0"
        Appearance89.TextHAlignAsString = "Right"
        UltraGridColumn17.Header.Appearance = Appearance89
        UltraGridColumn17.Header.Caption = "實收金額"
        UltraGridColumn17.Header.VisiblePosition = 4
        UltraGridColumn18.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn18.Header.Caption = "建單人員"
        UltraGridColumn18.Header.VisiblePosition = 5
        UltraGridBand3.Columns.AddRange(New Object() {UltraGridColumn13, UltraGridColumn14, UltraGridColumn15, UltraGridColumn16, UltraGridColumn17, UltraGridColumn18})
        Appearance94.FontData.SizeInPoints = 11.0!
        UltraGridBand3.Override.CellAppearance = Appearance94
        Appearance95.FontData.SizeInPoints = 11.0!
        UltraGridBand3.Override.HeaderAppearance = Appearance95
        Appearance96.TextHAlignAsString = "Right"
        SummarySettings2.Appearance = Appearance96
        SummarySettings2.DisplayFormat = "{0:#,##0}"
        SummarySettings2.GroupBySummaryValueAppearance = Appearance97
        UltraGridBand3.Summaries.AddRange(New Infragistics.Win.UltraWinGrid.SummarySettings() {SummarySettings2})
        Me.grdPreviewCustOrders.DisplayLayout.BandsSerializer.Add(UltraGridBand3)
        Me.grdPreviewCustOrders.DisplayLayout.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Me.grdPreviewCustOrders.DisplayLayout.CaptionVisible = Infragistics.Win.DefaultableBoolean.[False]
        Appearance90.BackColor = System.Drawing.SystemColors.ActiveBorder
        Appearance90.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance90.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance90.BorderColor = System.Drawing.SystemColors.Window
        Me.grdPreviewCustOrders.DisplayLayout.GroupByBox.Appearance = Appearance90
        Appearance91.ForeColor = System.Drawing.SystemColors.GrayText
        Me.grdPreviewCustOrders.DisplayLayout.GroupByBox.BandLabelAppearance = Appearance91
        Me.grdPreviewCustOrders.DisplayLayout.GroupByBox.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Appearance92.BackColor = System.Drawing.SystemColors.ControlLightLight
        Appearance92.BackColor2 = System.Drawing.SystemColors.Control
        Appearance92.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance92.ForeColor = System.Drawing.SystemColors.GrayText
        Me.grdPreviewCustOrders.DisplayLayout.GroupByBox.PromptAppearance = Appearance92
        Appearance93.BackColor = System.Drawing.SystemColors.Window
        Appearance93.ForeColor = System.Drawing.SystemColors.ControlText
        Me.grdPreviewCustOrders.DisplayLayout.Override.ActiveCellAppearance = Appearance93
        Appearance119.BackColor = System.Drawing.SystemColors.Highlight
        Appearance119.ForeColor = System.Drawing.SystemColors.HighlightText
        Me.grdPreviewCustOrders.DisplayLayout.Override.ActiveRowAppearance = Appearance119
        Me.grdPreviewCustOrders.DisplayLayout.Override.BorderStyleCell = Infragistics.Win.UIElementBorderStyle.Dotted
        Me.grdPreviewCustOrders.DisplayLayout.Override.BorderStyleRow = Infragistics.Win.UIElementBorderStyle.Dotted
        Appearance120.BackColor = System.Drawing.SystemColors.Window
        Me.grdPreviewCustOrders.DisplayLayout.Override.CardAreaAppearance = Appearance120
        Appearance121.BorderColor = System.Drawing.Color.Silver
        Appearance121.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter
        Me.grdPreviewCustOrders.DisplayLayout.Override.CellAppearance = Appearance121
        Me.grdPreviewCustOrders.DisplayLayout.Override.CellPadding = 0
        Appearance122.BackColor = System.Drawing.SystemColors.Control
        Appearance122.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance122.BackGradientAlignment = Infragistics.Win.GradientAlignment.Element
        Appearance122.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance122.BorderColor = System.Drawing.SystemColors.Window
        Me.grdPreviewCustOrders.DisplayLayout.Override.GroupByRowAppearance = Appearance122
        Appearance123.TextHAlignAsString = "Left"
        Me.grdPreviewCustOrders.DisplayLayout.Override.HeaderAppearance = Appearance123
        Me.grdPreviewCustOrders.DisplayLayout.Override.HeaderStyle = Infragistics.Win.HeaderStyle.WindowsXPCommand
        Appearance124.BackColor = System.Drawing.SystemColors.Window
        Appearance124.BorderColor = System.Drawing.Color.Silver
        Me.grdPreviewCustOrders.DisplayLayout.Override.RowAppearance = Appearance124
        Appearance125.BackColor = System.Drawing.SystemColors.ControlLight
        Me.grdPreviewCustOrders.DisplayLayout.Override.TemplateAddRowAppearance = Appearance125
        Me.grdPreviewCustOrders.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdPreviewCustOrders.Location = New System.Drawing.Point(0, 0)
        Me.grdPreviewCustOrders.Name = "grdPreviewCustOrders"
        Me.grdPreviewCustOrders.Size = New System.Drawing.Size(839, 796)
        Me.grdPreviewCustOrders.TabIndex = 7
        Me.grdPreviewCustOrders.Text = "UltraGrid1"
        '
        'dsPreviewCustDisplayOrders
        '
        UltraDataColumn19.DataType = GetType(Integer)
        UltraDataColumn20.DataType = GetType(Integer)
        Me.dsPreviewCustDisplayOrders.Band.Columns.AddRange(New Object() {UltraDataColumn16, UltraDataColumn17, UltraDataColumn18, UltraDataColumn19, UltraDataColumn20, UltraDataColumn21})
        '
        'UltraSplitter12
        '
        Me.UltraSplitter12.Location = New System.Drawing.Point(219, 0)
        Me.UltraSplitter12.Name = "UltraSplitter12"
        Me.UltraSplitter12.RestoreExtent = 0
        Me.UltraSplitter12.Size = New System.Drawing.Size(10, 796)
        Me.UltraSplitter12.TabIndex = 7
        '
        'pnlPreview_CustList
        '
        Me.pnlPreview_CustList.Controls.Add(Me.grdPreview_CustList)
        Me.pnlPreview_CustList.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlPreview_CustList.Location = New System.Drawing.Point(0, 0)
        Me.pnlPreview_CustList.Name = "pnlPreview_CustList"
        Me.pnlPreview_CustList.Size = New System.Drawing.Size(219, 796)
        Me.pnlPreview_CustList.TabIndex = 0
        '
        'grdPreview_CustList
        '
        Me.grdPreview_CustList.DataSource = Me.dsPreview_CustList
        Appearance224.BackColor = System.Drawing.SystemColors.Window
        Appearance224.BorderColor = System.Drawing.SystemColors.InactiveCaption
        Me.grdPreview_CustList.DisplayLayout.Appearance = Appearance224
        UltraGridColumn19.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn19.Header.Caption = "客戶編碼"
        UltraGridColumn19.Header.VisiblePosition = 0
        UltraGridColumn19.Width = 84
        UltraGridColumn20.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn20.Header.Caption = "客戶姓名"
        UltraGridColumn20.Header.VisiblePosition = 1
        UltraGridColumn20.Width = 99
        UltraGridBand4.Columns.AddRange(New Object() {UltraGridColumn19, UltraGridColumn20})
        Appearance98.FontData.SizeInPoints = 11.0!
        UltraGridBand4.Override.CellAppearance = Appearance98
        Appearance99.FontData.SizeInPoints = 11.0!
        UltraGridBand4.Override.HeaderAppearance = Appearance99
        Me.grdPreview_CustList.DisplayLayout.BandsSerializer.Add(UltraGridBand4)
        Me.grdPreview_CustList.DisplayLayout.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Me.grdPreview_CustList.DisplayLayout.CaptionVisible = Infragistics.Win.DefaultableBoolean.[False]
        Appearance227.BackColor = System.Drawing.SystemColors.ActiveBorder
        Appearance227.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance227.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance227.BorderColor = System.Drawing.SystemColors.Window
        Me.grdPreview_CustList.DisplayLayout.GroupByBox.Appearance = Appearance227
        Appearance228.ForeColor = System.Drawing.SystemColors.GrayText
        Me.grdPreview_CustList.DisplayLayout.GroupByBox.BandLabelAppearance = Appearance228
        Me.grdPreview_CustList.DisplayLayout.GroupByBox.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Appearance229.BackColor = System.Drawing.SystemColors.ControlLightLight
        Appearance229.BackColor2 = System.Drawing.SystemColors.Control
        Appearance229.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance229.ForeColor = System.Drawing.SystemColors.GrayText
        Me.grdPreview_CustList.DisplayLayout.GroupByBox.PromptAppearance = Appearance229
        Appearance230.BackColor = System.Drawing.SystemColors.Window
        Appearance230.ForeColor = System.Drawing.SystemColors.ControlText
        Me.grdPreview_CustList.DisplayLayout.Override.ActiveCellAppearance = Appearance230
        Appearance231.BackColor = System.Drawing.SystemColors.Highlight
        Appearance231.ForeColor = System.Drawing.SystemColors.HighlightText
        Me.grdPreview_CustList.DisplayLayout.Override.ActiveRowAppearance = Appearance231
        Me.grdPreview_CustList.DisplayLayout.Override.BorderStyleCell = Infragistics.Win.UIElementBorderStyle.Dotted
        Me.grdPreview_CustList.DisplayLayout.Override.BorderStyleRow = Infragistics.Win.UIElementBorderStyle.Dotted
        Appearance232.BackColor = System.Drawing.SystemColors.Window
        Me.grdPreview_CustList.DisplayLayout.Override.CardAreaAppearance = Appearance232
        Appearance233.BorderColor = System.Drawing.Color.Silver
        Appearance233.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter
        Me.grdPreview_CustList.DisplayLayout.Override.CellAppearance = Appearance233
        Me.grdPreview_CustList.DisplayLayout.Override.CellPadding = 0
        Appearance234.BackColor = System.Drawing.SystemColors.Control
        Appearance234.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance234.BackGradientAlignment = Infragistics.Win.GradientAlignment.Element
        Appearance234.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance234.BorderColor = System.Drawing.SystemColors.Window
        Me.grdPreview_CustList.DisplayLayout.Override.GroupByRowAppearance = Appearance234
        Appearance235.TextHAlignAsString = "Left"
        Me.grdPreview_CustList.DisplayLayout.Override.HeaderAppearance = Appearance235
        Me.grdPreview_CustList.DisplayLayout.Override.HeaderStyle = Infragistics.Win.HeaderStyle.WindowsXPCommand
        Appearance236.BackColor = System.Drawing.SystemColors.Window
        Appearance236.BorderColor = System.Drawing.Color.Silver
        Me.grdPreview_CustList.DisplayLayout.Override.RowAppearance = Appearance236
        Appearance237.BackColor = System.Drawing.SystemColors.ControlLight
        Me.grdPreview_CustList.DisplayLayout.Override.TemplateAddRowAppearance = Appearance237
        Me.grdPreview_CustList.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdPreview_CustList.Location = New System.Drawing.Point(0, 0)
        Me.grdPreview_CustList.Name = "grdPreview_CustList"
        Me.grdPreview_CustList.Size = New System.Drawing.Size(219, 796)
        Me.grdPreview_CustList.TabIndex = 8
        Me.grdPreview_CustList.Text = "UltraGrid1"
        '
        'dsPreview_CustList
        '
        Me.dsPreview_CustList.Band.Columns.AddRange(New Object() {UltraDataColumn22, UltraDataColumn23})
        '
        'UltraSplitter11
        '
        Me.UltraSplitter11.Location = New System.Drawing.Point(318, 30)
        Me.UltraSplitter11.Name = "UltraSplitter11"
        Me.UltraSplitter11.RestoreExtent = 0
        Me.UltraSplitter11.Size = New System.Drawing.Size(10, 796)
        Me.UltraSplitter11.TabIndex = 6
        '
        'pnlCust_LeftPane
        '
        Me.pnlCust_LeftPane.Controls.Add(Me.pnlCust_HealItem)
        Me.pnlCust_LeftPane.Controls.Add(Me.UltraSplitter10)
        Me.pnlCust_LeftPane.Controls.Add(Me.pnlCust_Receipt)
        Me.pnlCust_LeftPane.Controls.Add(Me.UltraSplitter9)
        Me.pnlCust_LeftPane.Controls.Add(Me.pnlCust_PaymentType)
        Me.pnlCust_LeftPane.Controls.Add(Me.UltraSplitter8)
        Me.pnlCust_LeftPane.Controls.Add(Me.pnlCust_CustID)
        Me.pnlCust_LeftPane.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlCust_LeftPane.Location = New System.Drawing.Point(0, 30)
        Me.pnlCust_LeftPane.Name = "pnlCust_LeftPane"
        Me.pnlCust_LeftPane.Size = New System.Drawing.Size(318, 796)
        Me.pnlCust_LeftPane.TabIndex = 3
        '
        'pnlCust_HealItem
        '
        Me.pnlCust_HealItem.Controls.Add(Me.grdCust_HealItem)
        Me.pnlCust_HealItem.Controls.Add(Me.Panel13)
        Me.pnlCust_HealItem.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlCust_HealItem.Location = New System.Drawing.Point(0, 559)
        Me.pnlCust_HealItem.MinimumSize = New System.Drawing.Size(0, 230)
        Me.pnlCust_HealItem.Name = "pnlCust_HealItem"
        Me.pnlCust_HealItem.Size = New System.Drawing.Size(318, 237)
        Me.pnlCust_HealItem.TabIndex = 3
        '
        'grdCust_HealItem
        '
        Me.grdCust_HealItem.DataSource = Me.dsCust_HealItem
        Appearance169.BackColor = System.Drawing.SystemColors.Window
        Appearance169.BorderColor = System.Drawing.SystemColors.InactiveCaption
        Me.grdCust_HealItem.DisplayLayout.Appearance = Appearance169
        UltraGridColumn21.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn21.Header.Caption = "療程代碼"
        UltraGridColumn21.Header.VisiblePosition = 0
        UltraGridColumn21.Width = 80
        UltraGridColumn22.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn22.Header.Caption = "療程項目"
        UltraGridColumn22.Header.VisiblePosition = 1
        UltraGridColumn22.Width = 200
        UltraGridBand5.Columns.AddRange(New Object() {UltraGridColumn21, UltraGridColumn22})
        Appearance100.FontData.SizeInPoints = 11.0!
        UltraGridBand5.Override.CellAppearance = Appearance100
        Appearance101.FontData.SizeInPoints = 11.0!
        UltraGridBand5.Override.HeaderAppearance = Appearance101
        Me.grdCust_HealItem.DisplayLayout.BandsSerializer.Add(UltraGridBand5)
        Me.grdCust_HealItem.DisplayLayout.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Me.grdCust_HealItem.DisplayLayout.CaptionVisible = Infragistics.Win.DefaultableBoolean.[False]
        Appearance184.BackColor = System.Drawing.SystemColors.ActiveBorder
        Appearance184.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance184.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance184.BorderColor = System.Drawing.SystemColors.Window
        Me.grdCust_HealItem.DisplayLayout.GroupByBox.Appearance = Appearance184
        Appearance196.ForeColor = System.Drawing.SystemColors.GrayText
        Me.grdCust_HealItem.DisplayLayout.GroupByBox.BandLabelAppearance = Appearance196
        Me.grdCust_HealItem.DisplayLayout.GroupByBox.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Appearance197.BackColor = System.Drawing.SystemColors.ControlLightLight
        Appearance197.BackColor2 = System.Drawing.SystemColors.Control
        Appearance197.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance197.ForeColor = System.Drawing.SystemColors.GrayText
        Me.grdCust_HealItem.DisplayLayout.GroupByBox.PromptAppearance = Appearance197
        Appearance198.BackColor = System.Drawing.SystemColors.Window
        Appearance198.ForeColor = System.Drawing.SystemColors.ControlText
        Me.grdCust_HealItem.DisplayLayout.Override.ActiveCellAppearance = Appearance198
        Appearance199.BackColor = System.Drawing.SystemColors.Highlight
        Appearance199.ForeColor = System.Drawing.SystemColors.HighlightText
        Me.grdCust_HealItem.DisplayLayout.Override.ActiveRowAppearance = Appearance199
        Me.grdCust_HealItem.DisplayLayout.Override.BorderStyleCell = Infragistics.Win.UIElementBorderStyle.Dotted
        Me.grdCust_HealItem.DisplayLayout.Override.BorderStyleRow = Infragistics.Win.UIElementBorderStyle.Dotted
        Appearance200.BackColor = System.Drawing.SystemColors.Window
        Me.grdCust_HealItem.DisplayLayout.Override.CardAreaAppearance = Appearance200
        Appearance201.BorderColor = System.Drawing.Color.Silver
        Appearance201.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter
        Me.grdCust_HealItem.DisplayLayout.Override.CellAppearance = Appearance201
        Me.grdCust_HealItem.DisplayLayout.Override.CellPadding = 0
        Appearance202.BackColor = System.Drawing.SystemColors.Control
        Appearance202.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance202.BackGradientAlignment = Infragistics.Win.GradientAlignment.Element
        Appearance202.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance202.BorderColor = System.Drawing.SystemColors.Window
        Me.grdCust_HealItem.DisplayLayout.Override.GroupByRowAppearance = Appearance202
        Appearance203.TextHAlignAsString = "Left"
        Me.grdCust_HealItem.DisplayLayout.Override.HeaderAppearance = Appearance203
        Me.grdCust_HealItem.DisplayLayout.Override.HeaderStyle = Infragistics.Win.HeaderStyle.WindowsXPCommand
        Appearance204.BackColor = System.Drawing.SystemColors.Window
        Appearance204.BorderColor = System.Drawing.Color.Silver
        Me.grdCust_HealItem.DisplayLayout.Override.RowAppearance = Appearance204
        Appearance205.BackColor = System.Drawing.SystemColors.ControlLight
        Me.grdCust_HealItem.DisplayLayout.Override.TemplateAddRowAppearance = Appearance205
        Me.grdCust_HealItem.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdCust_HealItem.Location = New System.Drawing.Point(0, 30)
        Me.grdCust_HealItem.Name = "grdCust_HealItem"
        Me.grdCust_HealItem.Size = New System.Drawing.Size(318, 207)
        Me.grdCust_HealItem.TabIndex = 6
        Me.grdCust_HealItem.Text = "UltraGrid1"
        '
        'dsCust_HealItem
        '
        Me.dsCust_HealItem.Band.Columns.AddRange(New Object() {UltraDataColumn24, UltraDataColumn25})
        '
        'Panel13
        '
        Me.Panel13.BackColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(170, Byte), Integer))
        Me.Panel13.Controls.Add(Me.btnRemoveCust_HealItem)
        Me.Panel13.Controls.Add(Me.btnAddCust_HealItem)
        Me.Panel13.Controls.Add(Me.UltraLabel9)
        Me.Panel13.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel13.Location = New System.Drawing.Point(0, 0)
        Me.Panel13.Name = "Panel13"
        Me.Panel13.Size = New System.Drawing.Size(318, 30)
        Me.Panel13.TabIndex = 3
        '
        'btnRemoveCust_HealItem
        '
        Appearance45.Image = CType(resources.GetObject("Appearance45.Image"), Object)
        Me.btnRemoveCust_HealItem.Appearance = Appearance45
        Me.btnRemoveCust_HealItem.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnRemoveCust_HealItem.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.btnRemoveCust_HealItem.Location = New System.Drawing.Point(178, 0)
        Me.btnRemoveCust_HealItem.Name = "btnRemoveCust_HealItem"
        Me.btnRemoveCust_HealItem.Size = New System.Drawing.Size(68, 30)
        Me.btnRemoveCust_HealItem.TabIndex = 13
        Me.btnRemoveCust_HealItem.Text = "移除"
        '
        'btnAddCust_HealItem
        '
        Appearance46.Image = Global.Clinic13.My.Resources.Resources.add
        Me.btnAddCust_HealItem.Appearance = Appearance46
        Me.btnAddCust_HealItem.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnAddCust_HealItem.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.btnAddCust_HealItem.Location = New System.Drawing.Point(105, 0)
        Me.btnAddCust_HealItem.Name = "btnAddCust_HealItem"
        Me.btnAddCust_HealItem.Size = New System.Drawing.Size(73, 30)
        Me.btnAddCust_HealItem.TabIndex = 12
        Me.btnAddCust_HealItem.Text = "新增"
        '
        'UltraLabel9
        '
        Appearance43.FontData.BoldAsString = "True"
        Appearance43.TextHAlignAsString = "Left"
        Appearance43.TextVAlignAsString = "Middle"
        Me.UltraLabel9.Appearance = Appearance43
        Me.UltraLabel9.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel9.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel9.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel9.Name = "UltraLabel9"
        Me.UltraLabel9.Size = New System.Drawing.Size(105, 30)
        Me.UltraLabel9.TabIndex = 0
        Me.UltraLabel9.Text = "依[療程項目]"
        '
        'UltraSplitter10
        '
        Me.UltraSplitter10.BackColor = System.Drawing.SystemColors.Control
        Me.UltraSplitter10.Dock = System.Windows.Forms.DockStyle.Top
        Me.UltraSplitter10.Location = New System.Drawing.Point(0, 549)
        Me.UltraSplitter10.Name = "UltraSplitter10"
        Me.UltraSplitter10.RestoreExtent = 184
        Me.UltraSplitter10.Size = New System.Drawing.Size(318, 10)
        Me.UltraSplitter10.TabIndex = 12
        '
        'pnlCust_Receipt
        '
        Me.pnlCust_Receipt.Controls.Add(Me.grdCust_Receipt)
        Me.pnlCust_Receipt.Controls.Add(Me.Panel11)
        Me.pnlCust_Receipt.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlCust_Receipt.Location = New System.Drawing.Point(0, 400)
        Me.pnlCust_Receipt.MinimumSize = New System.Drawing.Size(0, 140)
        Me.pnlCust_Receipt.Name = "pnlCust_Receipt"
        Me.pnlCust_Receipt.Size = New System.Drawing.Size(318, 149)
        Me.pnlCust_Receipt.TabIndex = 2
        '
        'grdCust_Receipt
        '
        Me.grdCust_Receipt.DataSource = Me.dsCust_Receipt
        Appearance26.BackColor = System.Drawing.SystemColors.Window
        Appearance26.BorderColor = System.Drawing.SystemColors.InactiveCaption
        Me.grdCust_Receipt.DisplayLayout.Appearance = Appearance26
        Appearance102.TextHAlignAsString = "Center"
        UltraGridColumn23.CellAppearance = Appearance102
        UltraGridColumn23.Header.Caption = ""
        UltraGridColumn23.Header.VisiblePosition = 0
        UltraGridColumn24.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn24.Header.Caption = "特殊記錄"
        UltraGridColumn24.Header.VisiblePosition = 1
        UltraGridBand6.Columns.AddRange(New Object() {UltraGridColumn23, UltraGridColumn24})
        Appearance103.FontData.SizeInPoints = 11.0!
        UltraGridBand6.Override.CellAppearance = Appearance103
        Appearance104.FontData.SizeInPoints = 11.0!
        UltraGridBand6.Override.HeaderAppearance = Appearance104
        Me.grdCust_Receipt.DisplayLayout.BandsSerializer.Add(UltraGridBand6)
        Me.grdCust_Receipt.DisplayLayout.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Me.grdCust_Receipt.DisplayLayout.CaptionVisible = Infragistics.Win.DefaultableBoolean.[False]
        Appearance30.BackColor = System.Drawing.SystemColors.ActiveBorder
        Appearance30.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance30.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance30.BorderColor = System.Drawing.SystemColors.Window
        Me.grdCust_Receipt.DisplayLayout.GroupByBox.Appearance = Appearance30
        Appearance31.ForeColor = System.Drawing.SystemColors.GrayText
        Me.grdCust_Receipt.DisplayLayout.GroupByBox.BandLabelAppearance = Appearance31
        Me.grdCust_Receipt.DisplayLayout.GroupByBox.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Appearance32.BackColor = System.Drawing.SystemColors.ControlLightLight
        Appearance32.BackColor2 = System.Drawing.SystemColors.Control
        Appearance32.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance32.ForeColor = System.Drawing.SystemColors.GrayText
        Me.grdCust_Receipt.DisplayLayout.GroupByBox.PromptAppearance = Appearance32
        Appearance33.BackColor = System.Drawing.SystemColors.Window
        Appearance33.ForeColor = System.Drawing.SystemColors.ControlText
        Me.grdCust_Receipt.DisplayLayout.Override.ActiveCellAppearance = Appearance33
        Appearance34.BackColor = System.Drawing.SystemColors.Highlight
        Appearance34.ForeColor = System.Drawing.SystemColors.HighlightText
        Me.grdCust_Receipt.DisplayLayout.Override.ActiveRowAppearance = Appearance34
        Me.grdCust_Receipt.DisplayLayout.Override.BorderStyleCell = Infragistics.Win.UIElementBorderStyle.Dotted
        Me.grdCust_Receipt.DisplayLayout.Override.BorderStyleRow = Infragistics.Win.UIElementBorderStyle.Dotted
        Appearance35.BackColor = System.Drawing.SystemColors.Window
        Me.grdCust_Receipt.DisplayLayout.Override.CardAreaAppearance = Appearance35
        Appearance36.BorderColor = System.Drawing.Color.Silver
        Appearance36.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter
        Me.grdCust_Receipt.DisplayLayout.Override.CellAppearance = Appearance36
        Me.grdCust_Receipt.DisplayLayout.Override.CellPadding = 0
        Appearance37.BackColor = System.Drawing.SystemColors.Control
        Appearance37.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance37.BackGradientAlignment = Infragistics.Win.GradientAlignment.Element
        Appearance37.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance37.BorderColor = System.Drawing.SystemColors.Window
        Me.grdCust_Receipt.DisplayLayout.Override.GroupByRowAppearance = Appearance37
        Appearance38.TextHAlignAsString = "Left"
        Me.grdCust_Receipt.DisplayLayout.Override.HeaderAppearance = Appearance38
        Me.grdCust_Receipt.DisplayLayout.Override.HeaderStyle = Infragistics.Win.HeaderStyle.WindowsXPCommand
        Appearance39.BackColor = System.Drawing.SystemColors.Window
        Appearance39.BorderColor = System.Drawing.Color.Silver
        Me.grdCust_Receipt.DisplayLayout.Override.RowAppearance = Appearance39
        Appearance40.BackColor = System.Drawing.SystemColors.ControlLight
        Me.grdCust_Receipt.DisplayLayout.Override.TemplateAddRowAppearance = Appearance40
        Me.grdCust_Receipt.Dock = System.Windows.Forms.DockStyle.Left
        Me.grdCust_Receipt.Location = New System.Drawing.Point(0, 30)
        Me.grdCust_Receipt.Name = "grdCust_Receipt"
        Me.grdCust_Receipt.Size = New System.Drawing.Size(207, 119)
        Me.grdCust_Receipt.TabIndex = 7
        Me.grdCust_Receipt.Text = "UltraGrid1"
        '
        'dsCust_Receipt
        '
        UltraDataColumn26.DataType = GetType(Boolean)
        Me.dsCust_Receipt.Band.Columns.AddRange(New Object() {UltraDataColumn26, UltraDataColumn27})
        '
        'Panel11
        '
        Me.Panel11.BackColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(170, Byte), Integer))
        Me.Panel11.Controls.Add(Me.UltraLabel8)
        Me.Panel11.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel11.Location = New System.Drawing.Point(0, 0)
        Me.Panel11.Name = "Panel11"
        Me.Panel11.Size = New System.Drawing.Size(318, 30)
        Me.Panel11.TabIndex = 3
        '
        'UltraLabel8
        '
        Appearance64.FontData.BoldAsString = "True"
        Appearance64.TextHAlignAsString = "Left"
        Appearance64.TextVAlignAsString = "Middle"
        Me.UltraLabel8.Appearance = Appearance64
        Me.UltraLabel8.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel8.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel8.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel8.Name = "UltraLabel8"
        Me.UltraLabel8.Size = New System.Drawing.Size(105, 30)
        Me.UltraLabel8.TabIndex = 0
        Me.UltraLabel8.Text = "依[特殊記錄]"
        '
        'UltraSplitter9
        '
        Me.UltraSplitter9.BackColor = System.Drawing.SystemColors.Control
        Me.UltraSplitter9.Dock = System.Windows.Forms.DockStyle.Top
        Me.UltraSplitter9.Location = New System.Drawing.Point(0, 390)
        Me.UltraSplitter9.Name = "UltraSplitter9"
        Me.UltraSplitter9.RestoreExtent = 184
        Me.UltraSplitter9.Size = New System.Drawing.Size(318, 10)
        Me.UltraSplitter9.TabIndex = 11
        '
        'pnlCust_PaymentType
        '
        Me.pnlCust_PaymentType.Controls.Add(Me.grdCust_PaymentType)
        Me.pnlCust_PaymentType.Controls.Add(Me.Panel8)
        Me.pnlCust_PaymentType.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlCust_PaymentType.Location = New System.Drawing.Point(0, 160)
        Me.pnlCust_PaymentType.MinimumSize = New System.Drawing.Size(0, 230)
        Me.pnlCust_PaymentType.Name = "pnlCust_PaymentType"
        Me.pnlCust_PaymentType.Size = New System.Drawing.Size(318, 230)
        Me.pnlCust_PaymentType.TabIndex = 1
        '
        'grdCust_PaymentType
        '
        Me.grdCust_PaymentType.DataSource = Me.dsCust_PaymentType
        Appearance2.BackColor = System.Drawing.SystemColors.Window
        Appearance2.BorderColor = System.Drawing.SystemColors.InactiveCaption
        Me.grdCust_PaymentType.DisplayLayout.Appearance = Appearance2
        Appearance105.TextHAlignAsString = "Center"
        UltraGridColumn25.CellAppearance = Appearance105
        UltraGridColumn25.Header.Caption = ""
        UltraGridColumn25.Header.VisiblePosition = 0
        UltraGridColumn26.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn26.Header.Caption = "收款方式"
        UltraGridColumn26.Header.VisiblePosition = 1
        UltraGridBand7.Columns.AddRange(New Object() {UltraGridColumn25, UltraGridColumn26})
        Appearance106.FontData.SizeInPoints = 11.0!
        UltraGridBand7.Override.CellAppearance = Appearance106
        Appearance107.FontData.SizeInPoints = 11.0!
        UltraGridBand7.Override.HeaderAppearance = Appearance107
        Me.grdCust_PaymentType.DisplayLayout.BandsSerializer.Add(UltraGridBand7)
        Me.grdCust_PaymentType.DisplayLayout.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Me.grdCust_PaymentType.DisplayLayout.CaptionVisible = Infragistics.Win.DefaultableBoolean.[False]
        Appearance17.BackColor = System.Drawing.SystemColors.ActiveBorder
        Appearance17.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance17.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance17.BorderColor = System.Drawing.SystemColors.Window
        Me.grdCust_PaymentType.DisplayLayout.GroupByBox.Appearance = Appearance17
        Appearance18.ForeColor = System.Drawing.SystemColors.GrayText
        Me.grdCust_PaymentType.DisplayLayout.GroupByBox.BandLabelAppearance = Appearance18
        Me.grdCust_PaymentType.DisplayLayout.GroupByBox.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Appearance19.BackColor = System.Drawing.SystemColors.ControlLightLight
        Appearance19.BackColor2 = System.Drawing.SystemColors.Control
        Appearance19.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance19.ForeColor = System.Drawing.SystemColors.GrayText
        Me.grdCust_PaymentType.DisplayLayout.GroupByBox.PromptAppearance = Appearance19
        Appearance21.BackColor = System.Drawing.SystemColors.Window
        Appearance21.ForeColor = System.Drawing.SystemColors.ControlText
        Me.grdCust_PaymentType.DisplayLayout.Override.ActiveCellAppearance = Appearance21
        Appearance22.BackColor = System.Drawing.SystemColors.Highlight
        Appearance22.ForeColor = System.Drawing.SystemColors.HighlightText
        Me.grdCust_PaymentType.DisplayLayout.Override.ActiveRowAppearance = Appearance22
        Me.grdCust_PaymentType.DisplayLayout.Override.BorderStyleCell = Infragistics.Win.UIElementBorderStyle.Dotted
        Me.grdCust_PaymentType.DisplayLayout.Override.BorderStyleRow = Infragistics.Win.UIElementBorderStyle.Dotted
        Appearance24.BackColor = System.Drawing.SystemColors.Window
        Me.grdCust_PaymentType.DisplayLayout.Override.CardAreaAppearance = Appearance24
        Appearance27.BorderColor = System.Drawing.Color.Silver
        Appearance27.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter
        Me.grdCust_PaymentType.DisplayLayout.Override.CellAppearance = Appearance27
        Me.grdCust_PaymentType.DisplayLayout.Override.CellPadding = 0
        Appearance29.BackColor = System.Drawing.SystemColors.Control
        Appearance29.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance29.BackGradientAlignment = Infragistics.Win.GradientAlignment.Element
        Appearance29.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance29.BorderColor = System.Drawing.SystemColors.Window
        Me.grdCust_PaymentType.DisplayLayout.Override.GroupByRowAppearance = Appearance29
        Appearance65.TextHAlignAsString = "Left"
        Me.grdCust_PaymentType.DisplayLayout.Override.HeaderAppearance = Appearance65
        Me.grdCust_PaymentType.DisplayLayout.Override.HeaderStyle = Infragistics.Win.HeaderStyle.WindowsXPCommand
        Appearance66.BackColor = System.Drawing.SystemColors.Window
        Appearance66.BorderColor = System.Drawing.Color.Silver
        Me.grdCust_PaymentType.DisplayLayout.Override.RowAppearance = Appearance66
        Appearance78.BackColor = System.Drawing.SystemColors.ControlLight
        Me.grdCust_PaymentType.DisplayLayout.Override.TemplateAddRowAppearance = Appearance78
        Me.grdCust_PaymentType.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdCust_PaymentType.Location = New System.Drawing.Point(0, 30)
        Me.grdCust_PaymentType.Name = "grdCust_PaymentType"
        Me.grdCust_PaymentType.Size = New System.Drawing.Size(318, 200)
        Me.grdCust_PaymentType.TabIndex = 6
        Me.grdCust_PaymentType.Text = "UltraGrid1"
        '
        'dsCust_PaymentType
        '
        UltraDataColumn28.DataType = GetType(Boolean)
        Me.dsCust_PaymentType.Band.Columns.AddRange(New Object() {UltraDataColumn28, UltraDataColumn29})
        '
        'Panel8
        '
        Me.Panel8.BackColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(170, Byte), Integer))
        Me.Panel8.Controls.Add(Me.UltraLabel2)
        Me.Panel8.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel8.Location = New System.Drawing.Point(0, 0)
        Me.Panel8.Name = "Panel8"
        Me.Panel8.Size = New System.Drawing.Size(318, 30)
        Me.Panel8.TabIndex = 3
        '
        'UltraLabel2
        '
        Appearance47.FontData.BoldAsString = "True"
        Appearance47.TextHAlignAsString = "Left"
        Appearance47.TextVAlignAsString = "Middle"
        Me.UltraLabel2.Appearance = Appearance47
        Me.UltraLabel2.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel2.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel2.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel2.Name = "UltraLabel2"
        Me.UltraLabel2.Size = New System.Drawing.Size(138, 30)
        Me.UltraLabel2.TabIndex = 0
        Me.UltraLabel2.Text = "依[收款方式]"
        '
        'UltraSplitter8
        '
        Me.UltraSplitter8.BackColor = System.Drawing.SystemColors.Control
        Me.UltraSplitter8.Dock = System.Windows.Forms.DockStyle.Top
        Me.UltraSplitter8.Location = New System.Drawing.Point(0, 150)
        Me.UltraSplitter8.Name = "UltraSplitter8"
        Me.UltraSplitter8.RestoreExtent = 184
        Me.UltraSplitter8.Size = New System.Drawing.Size(318, 10)
        Me.UltraSplitter8.TabIndex = 10
        '
        'pnlCust_CustID
        '
        Me.pnlCust_CustID.Controls.Add(Me.grdCust_CustID)
        Me.pnlCust_CustID.Controls.Add(Me.pnlHeader_CustID)
        Me.pnlCust_CustID.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlCust_CustID.Location = New System.Drawing.Point(0, 0)
        Me.pnlCust_CustID.MinimumSize = New System.Drawing.Size(0, 150)
        Me.pnlCust_CustID.Name = "pnlCust_CustID"
        Me.pnlCust_CustID.Size = New System.Drawing.Size(318, 150)
        Me.pnlCust_CustID.TabIndex = 0
        '
        'grdCust_CustID
        '
        Me.grdCust_CustID.DataSource = Me.dsCust_CustID
        Appearance208.BackColor = System.Drawing.SystemColors.Window
        Appearance208.BorderColor = System.Drawing.SystemColors.InactiveCaption
        Me.grdCust_CustID.DisplayLayout.Appearance = Appearance208
        UltraGridColumn27.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn27.Header.Caption = "客戶編碼"
        UltraGridColumn27.Header.VisiblePosition = 0
        UltraGridColumn27.Width = 97
        UltraGridColumn28.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn28.Header.Caption = "客戶姓名"
        UltraGridColumn28.Header.VisiblePosition = 1
        UltraGridBand8.Columns.AddRange(New Object() {UltraGridColumn27, UltraGridColumn28})
        Appearance108.FontData.SizeInPoints = 11.0!
        UltraGridBand8.Override.CellAppearance = Appearance108
        Appearance109.FontData.SizeInPoints = 11.0!
        UltraGridBand8.Override.HeaderAppearance = Appearance109
        Me.grdCust_CustID.DisplayLayout.BandsSerializer.Add(UltraGridBand8)
        Me.grdCust_CustID.DisplayLayout.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Me.grdCust_CustID.DisplayLayout.CaptionVisible = Infragistics.Win.DefaultableBoolean.[False]
        Appearance211.BackColor = System.Drawing.SystemColors.ActiveBorder
        Appearance211.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance211.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance211.BorderColor = System.Drawing.SystemColors.Window
        Me.grdCust_CustID.DisplayLayout.GroupByBox.Appearance = Appearance211
        Appearance212.ForeColor = System.Drawing.SystemColors.GrayText
        Me.grdCust_CustID.DisplayLayout.GroupByBox.BandLabelAppearance = Appearance212
        Me.grdCust_CustID.DisplayLayout.GroupByBox.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Appearance213.BackColor = System.Drawing.SystemColors.ControlLightLight
        Appearance213.BackColor2 = System.Drawing.SystemColors.Control
        Appearance213.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance213.ForeColor = System.Drawing.SystemColors.GrayText
        Me.grdCust_CustID.DisplayLayout.GroupByBox.PromptAppearance = Appearance213
        Appearance214.BackColor = System.Drawing.SystemColors.Window
        Appearance214.ForeColor = System.Drawing.SystemColors.ControlText
        Me.grdCust_CustID.DisplayLayout.Override.ActiveCellAppearance = Appearance214
        Appearance215.BackColor = System.Drawing.SystemColors.Highlight
        Appearance215.ForeColor = System.Drawing.SystemColors.HighlightText
        Me.grdCust_CustID.DisplayLayout.Override.ActiveRowAppearance = Appearance215
        Me.grdCust_CustID.DisplayLayout.Override.BorderStyleCell = Infragistics.Win.UIElementBorderStyle.Dotted
        Me.grdCust_CustID.DisplayLayout.Override.BorderStyleRow = Infragistics.Win.UIElementBorderStyle.Dotted
        Appearance216.BackColor = System.Drawing.SystemColors.Window
        Me.grdCust_CustID.DisplayLayout.Override.CardAreaAppearance = Appearance216
        Appearance217.BorderColor = System.Drawing.Color.Silver
        Appearance217.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter
        Me.grdCust_CustID.DisplayLayout.Override.CellAppearance = Appearance217
        Me.grdCust_CustID.DisplayLayout.Override.CellPadding = 0
        Appearance218.BackColor = System.Drawing.SystemColors.Control
        Appearance218.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance218.BackGradientAlignment = Infragistics.Win.GradientAlignment.Element
        Appearance218.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance218.BorderColor = System.Drawing.SystemColors.Window
        Me.grdCust_CustID.DisplayLayout.Override.GroupByRowAppearance = Appearance218
        Appearance219.TextHAlignAsString = "Left"
        Me.grdCust_CustID.DisplayLayout.Override.HeaderAppearance = Appearance219
        Me.grdCust_CustID.DisplayLayout.Override.HeaderStyle = Infragistics.Win.HeaderStyle.WindowsXPCommand
        Appearance220.BackColor = System.Drawing.SystemColors.Window
        Appearance220.BorderColor = System.Drawing.Color.Silver
        Me.grdCust_CustID.DisplayLayout.Override.RowAppearance = Appearance220
        Appearance221.BackColor = System.Drawing.SystemColors.ControlLight
        Me.grdCust_CustID.DisplayLayout.Override.TemplateAddRowAppearance = Appearance221
        Me.grdCust_CustID.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdCust_CustID.Location = New System.Drawing.Point(0, 30)
        Me.grdCust_CustID.Name = "grdCust_CustID"
        Me.grdCust_CustID.Size = New System.Drawing.Size(318, 120)
        Me.grdCust_CustID.TabIndex = 7
        Me.grdCust_CustID.Text = "UltraGrid1"
        '
        'dsCust_CustID
        '
        Me.dsCust_CustID.Band.Columns.AddRange(New Object() {UltraDataColumn30, UltraDataColumn31})
        '
        'pnlHeader_CustID
        '
        Me.pnlHeader_CustID.BackColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(170, Byte), Integer))
        Me.pnlHeader_CustID.Controls.Add(Me.btnRemoveCust_CustID)
        Me.pnlHeader_CustID.Controls.Add(Me.btnAddCust_CustID)
        Me.pnlHeader_CustID.Controls.Add(Me.UltraLabel7)
        Me.pnlHeader_CustID.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader_CustID.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader_CustID.Name = "pnlHeader_CustID"
        Me.pnlHeader_CustID.Size = New System.Drawing.Size(318, 30)
        Me.pnlHeader_CustID.TabIndex = 3
        '
        'btnRemoveCust_CustID
        '
        Appearance166.Image = CType(resources.GetObject("Appearance166.Image"), Object)
        Me.btnRemoveCust_CustID.Appearance = Appearance166
        Me.btnRemoveCust_CustID.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnRemoveCust_CustID.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.btnRemoveCust_CustID.Location = New System.Drawing.Point(178, 0)
        Me.btnRemoveCust_CustID.Name = "btnRemoveCust_CustID"
        Me.btnRemoveCust_CustID.Size = New System.Drawing.Size(68, 30)
        Me.btnRemoveCust_CustID.TabIndex = 11
        Me.btnRemoveCust_CustID.Text = "移除"
        '
        'btnAddCust_CustID
        '
        Appearance168.Image = Global.Clinic13.My.Resources.Resources.add
        Me.btnAddCust_CustID.Appearance = Appearance168
        Me.btnAddCust_CustID.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnAddCust_CustID.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.btnAddCust_CustID.Location = New System.Drawing.Point(105, 0)
        Me.btnAddCust_CustID.Name = "btnAddCust_CustID"
        Me.btnAddCust_CustID.Size = New System.Drawing.Size(73, 30)
        Me.btnAddCust_CustID.TabIndex = 10
        Me.btnAddCust_CustID.Text = "新增"
        '
        'UltraLabel7
        '
        Appearance28.FontData.BoldAsString = "True"
        Appearance28.TextHAlignAsString = "Left"
        Appearance28.TextVAlignAsString = "Middle"
        Me.UltraLabel7.Appearance = Appearance28
        Me.UltraLabel7.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel7.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel7.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel7.Name = "UltraLabel7"
        Me.UltraLabel7.Size = New System.Drawing.Size(105, 30)
        Me.UltraLabel7.TabIndex = 0
        Me.UltraLabel7.Text = "依[特定客戶]"
        '
        'Panel4
        '
        Me.Panel4.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(170, Byte), Integer))
        Me.Panel4.Controls.Add(Me.lblCustomerInfo)
        Me.Panel4.Controls.Add(Me.btnPreviewCustomer)
        Me.Panel4.Controls.Add(Me.UltraLabel3)
        Me.Panel4.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel4.Location = New System.Drawing.Point(0, 0)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(1396, 30)
        Me.Panel4.TabIndex = 2
        '
        'lblCustomerInfo
        '
        Appearance126.FontData.BoldAsString = "False"
        Appearance126.TextHAlignAsString = "Left"
        Appearance126.TextVAlignAsString = "Middle"
        Me.lblCustomerInfo.Appearance = Appearance126
        Me.lblCustomerInfo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblCustomerInfo.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lblCustomerInfo.Location = New System.Drawing.Point(436, 0)
        Me.lblCustomerInfo.Name = "lblCustomerInfo"
        Me.lblCustomerInfo.Size = New System.Drawing.Size(960, 30)
        Me.lblCustomerInfo.TabIndex = 13
        '
        'btnPreviewCustomer
        '
        Appearance127.Image = Global.Clinic13.My.Resources.Resources.search1
        Me.btnPreviewCustomer.Appearance = Appearance127
        Me.btnPreviewCustomer.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnPreviewCustomer.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.btnPreviewCustomer.Location = New System.Drawing.Point(328, 0)
        Me.btnPreviewCustomer.Name = "btnPreviewCustomer"
        Me.btnPreviewCustomer.Size = New System.Drawing.Size(108, 30)
        Me.btnPreviewCustomer.TabIndex = 12
        Me.btnPreviewCustomer.Text = "預覽訂單"
        '
        'UltraLabel3
        '
        Appearance128.FontData.BoldAsString = "True"
        Appearance128.TextHAlignAsString = "Left"
        Appearance128.TextVAlignAsString = "Middle"
        Me.UltraLabel3.Appearance = Appearance128
        Me.UltraLabel3.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel3.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel3.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel3.Name = "UltraLabel3"
        Me.UltraLabel3.Size = New System.Drawing.Size(328, 30)
        Me.UltraLabel3.TabIndex = 0
        Me.UltraLabel3.Text = "以 [客戶] 為條件:"
        '
        'dsHealItem
        '
        Me.dsHealItem.Band.Columns.AddRange(New Object() {UltraDataColumn32, UltraDataColumn33, UltraDataColumn34})
        '
        'dsReceipts
        '
        UltraDataColumn35.DataType = GetType(Boolean)
        Me.dsReceipts.Band.Columns.AddRange(New Object() {UltraDataColumn35, UltraDataColumn36})
        '
        'pnlHealItem
        '
        Me.pnlHealItem.Controls.Add(Me.pnlHealItemContent)
        Me.pnlHealItem.Controls.Add(Me.Panel5)
        Me.pnlHealItem.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHealItem.Location = New System.Drawing.Point(0, 328)
        Me.pnlHealItem.Name = "pnlHealItem"
        Me.pnlHealItem.Size = New System.Drawing.Size(1396, 168)
        Me.pnlHealItem.TabIndex = 4
        '
        'pnlHealItemContent
        '
        Me.pnlHealItemContent.Controls.Add(Me.pnlPreview_HealItem)
        Me.pnlHealItemContent.Controls.Add(Me.UltraSplitter3)
        Me.pnlHealItemContent.Controls.Add(Me.Panel10)
        Me.pnlHealItemContent.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlHealItemContent.Location = New System.Drawing.Point(0, 30)
        Me.pnlHealItemContent.Name = "pnlHealItemContent"
        Me.pnlHealItemContent.Size = New System.Drawing.Size(1396, 138)
        Me.pnlHealItemContent.TabIndex = 10
        '
        'pnlPreview_HealItem
        '
        Me.pnlPreview_HealItem.Controls.Add(Me.grdPreview_HealItem)
        Me.pnlPreview_HealItem.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlPreview_HealItem.Location = New System.Drawing.Point(428, 0)
        Me.pnlPreview_HealItem.Name = "pnlPreview_HealItem"
        Me.pnlPreview_HealItem.Size = New System.Drawing.Size(968, 138)
        Me.pnlPreview_HealItem.TabIndex = 9
        '
        'grdPreview_HealItem
        '
        Me.grdPreview_HealItem.DataSource = Me.dsPreview_HealItem
        Appearance132.BackColor = System.Drawing.SystemColors.Window
        Appearance132.BorderColor = System.Drawing.SystemColors.InactiveCaption
        Me.grdPreview_HealItem.DisplayLayout.Appearance = Appearance132
        UltraGridColumn29.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn29.Header.Caption = "訂單編號"
        UltraGridColumn29.Header.VisiblePosition = 1
        UltraGridColumn29.Width = 157
        UltraGridColumn30.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn30.Header.Caption = "訂單日期"
        UltraGridColumn30.Header.VisiblePosition = 0
        UltraGridColumn30.Width = 164
        UltraGridColumn31.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn31.Header.Caption = "客戶名稱"
        UltraGridColumn31.Header.VisiblePosition = 2
        UltraGridColumn32.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance110.TextHAlignAsString = "Right"
        UltraGridColumn32.CellAppearance = Appearance110
        UltraGridColumn32.Format = "#,##0"
        Appearance111.TextHAlignAsString = "Right"
        UltraGridColumn32.Header.Appearance = Appearance111
        UltraGridColumn32.Header.Caption = "訂單金額"
        UltraGridColumn32.Header.VisiblePosition = 3
        UltraGridColumn33.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance112.TextHAlignAsString = "Right"
        UltraGridColumn33.CellAppearance = Appearance112
        UltraGridColumn33.Format = "#,##0"
        Appearance113.TextHAlignAsString = "Right"
        UltraGridColumn33.Header.Appearance = Appearance113
        UltraGridColumn33.Header.Caption = "實收金額"
        UltraGridColumn33.Header.VisiblePosition = 4
        UltraGridColumn34.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn34.Header.Caption = "建單人員"
        UltraGridColumn34.Header.VisiblePosition = 5
        UltraGridColumn35.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn35.Header.Caption = "備註"
        UltraGridColumn35.Header.VisiblePosition = 6
        UltraGridColumn35.Width = 275
        UltraGridBand9.Columns.AddRange(New Object() {UltraGridColumn29, UltraGridColumn30, UltraGridColumn31, UltraGridColumn32, UltraGridColumn33, UltraGridColumn34, UltraGridColumn35})
        Appearance114.FontData.SizeInPoints = 11.0!
        UltraGridBand9.Override.CellAppearance = Appearance114
        Appearance115.FontData.SizeInPoints = 11.0!
        UltraGridBand9.Override.HeaderAppearance = Appearance115
        Appearance116.TextHAlignAsString = "Right"
        SummarySettings3.Appearance = Appearance116
        SummarySettings3.DisplayFormat = "{0:#,##0}"
        SummarySettings3.GroupBySummaryValueAppearance = Appearance117
        UltraGridBand9.Summaries.AddRange(New Infragistics.Win.UltraWinGrid.SummarySettings() {SummarySettings3})
        Me.grdPreview_HealItem.DisplayLayout.BandsSerializer.Add(UltraGridBand9)
        Me.grdPreview_HealItem.DisplayLayout.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Me.grdPreview_HealItem.DisplayLayout.CaptionVisible = Infragistics.Win.DefaultableBoolean.[False]
        Appearance139.BackColor = System.Drawing.SystemColors.ActiveBorder
        Appearance139.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance139.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance139.BorderColor = System.Drawing.SystemColors.Window
        Me.grdPreview_HealItem.DisplayLayout.GroupByBox.Appearance = Appearance139
        Appearance140.ForeColor = System.Drawing.SystemColors.GrayText
        Me.grdPreview_HealItem.DisplayLayout.GroupByBox.BandLabelAppearance = Appearance140
        Me.grdPreview_HealItem.DisplayLayout.GroupByBox.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Appearance141.BackColor = System.Drawing.SystemColors.ControlLightLight
        Appearance141.BackColor2 = System.Drawing.SystemColors.Control
        Appearance141.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance141.ForeColor = System.Drawing.SystemColors.GrayText
        Me.grdPreview_HealItem.DisplayLayout.GroupByBox.PromptAppearance = Appearance141
        Appearance142.BackColor = System.Drawing.SystemColors.Window
        Appearance142.ForeColor = System.Drawing.SystemColors.ControlText
        Me.grdPreview_HealItem.DisplayLayout.Override.ActiveCellAppearance = Appearance142
        Appearance143.BackColor = System.Drawing.SystemColors.Highlight
        Appearance143.ForeColor = System.Drawing.SystemColors.HighlightText
        Me.grdPreview_HealItem.DisplayLayout.Override.ActiveRowAppearance = Appearance143
        Me.grdPreview_HealItem.DisplayLayout.Override.BorderStyleCell = Infragistics.Win.UIElementBorderStyle.Dotted
        Me.grdPreview_HealItem.DisplayLayout.Override.BorderStyleRow = Infragistics.Win.UIElementBorderStyle.Dotted
        Appearance144.BackColor = System.Drawing.SystemColors.Window
        Me.grdPreview_HealItem.DisplayLayout.Override.CardAreaAppearance = Appearance144
        Appearance145.BorderColor = System.Drawing.Color.Silver
        Appearance145.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter
        Me.grdPreview_HealItem.DisplayLayout.Override.CellAppearance = Appearance145
        Me.grdPreview_HealItem.DisplayLayout.Override.CellPadding = 0
        Appearance146.BackColor = System.Drawing.SystemColors.Control
        Appearance146.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance146.BackGradientAlignment = Infragistics.Win.GradientAlignment.Element
        Appearance146.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance146.BorderColor = System.Drawing.SystemColors.Window
        Me.grdPreview_HealItem.DisplayLayout.Override.GroupByRowAppearance = Appearance146
        Appearance147.TextHAlignAsString = "Left"
        Me.grdPreview_HealItem.DisplayLayout.Override.HeaderAppearance = Appearance147
        Me.grdPreview_HealItem.DisplayLayout.Override.HeaderStyle = Infragistics.Win.HeaderStyle.WindowsXPCommand
        Appearance148.BackColor = System.Drawing.SystemColors.Window
        Appearance148.BorderColor = System.Drawing.Color.Silver
        Me.grdPreview_HealItem.DisplayLayout.Override.RowAppearance = Appearance148
        Appearance149.BackColor = System.Drawing.SystemColors.ControlLight
        Me.grdPreview_HealItem.DisplayLayout.Override.TemplateAddRowAppearance = Appearance149
        Me.grdPreview_HealItem.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdPreview_HealItem.Location = New System.Drawing.Point(0, 0)
        Me.grdPreview_HealItem.Name = "grdPreview_HealItem"
        Me.grdPreview_HealItem.Size = New System.Drawing.Size(968, 138)
        Me.grdPreview_HealItem.TabIndex = 7
        Me.grdPreview_HealItem.Text = "UltraGrid1"
        '
        'dsPreview_HealItem
        '
        UltraDataColumn40.DataType = GetType(Integer)
        UltraDataColumn41.DataType = GetType(Integer)
        Me.dsPreview_HealItem.Band.Columns.AddRange(New Object() {UltraDataColumn37, UltraDataColumn38, UltraDataColumn39, UltraDataColumn40, UltraDataColumn41, UltraDataColumn42, UltraDataColumn43})
        '
        'UltraSplitter3
        '
        Me.UltraSplitter3.Location = New System.Drawing.Point(418, 0)
        Me.UltraSplitter3.Name = "UltraSplitter3"
        Me.UltraSplitter3.RestoreExtent = 0
        Me.UltraSplitter3.Size = New System.Drawing.Size(10, 138)
        Me.UltraSplitter3.TabIndex = 5
        '
        'Panel10
        '
        Me.Panel10.Controls.Add(Me.grdHealItem)
        Me.Panel10.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel10.Location = New System.Drawing.Point(0, 0)
        Me.Panel10.Name = "Panel10"
        Me.Panel10.Size = New System.Drawing.Size(418, 138)
        Me.Panel10.TabIndex = 3
        '
        'grdHealItem
        '
        Me.grdHealItem.DataSource = Me.dsHealItem
        Appearance167.BackColor = System.Drawing.SystemColors.Window
        Appearance167.BorderColor = System.Drawing.SystemColors.InactiveCaption
        Me.grdHealItem.DisplayLayout.Appearance = Appearance167
        UltraGridColumn1.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn1.Header.Caption = "療程代碼"
        UltraGridColumn1.Header.VisiblePosition = 0
        UltraGridColumn1.Width = 80
        UltraGridColumn2.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn2.Header.Caption = "療程項目"
        UltraGridColumn2.Header.VisiblePosition = 1
        UltraGridColumn2.Width = 207
        UltraGridColumn3.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance49.TextHAlignAsString = "Center"
        UltraGridColumn3.CellAppearance = Appearance49
        Appearance50.TextHAlignAsString = "Center"
        UltraGridColumn3.Header.Appearance = Appearance50
        UltraGridColumn3.Header.Caption = "療程記錄"
        UltraGridColumn3.Header.VisiblePosition = 2
        UltraGridColumn3.Width = 90
        UltraGridBand10.Columns.AddRange(New Object() {UltraGridColumn1, UltraGridColumn2, UltraGridColumn3})
        Appearance52.FontData.SizeInPoints = 11.0!
        UltraGridBand10.Override.CellAppearance = Appearance52
        Appearance53.FontData.SizeInPoints = 11.0!
        UltraGridBand10.Override.HeaderAppearance = Appearance53
        Me.grdHealItem.DisplayLayout.BandsSerializer.Add(UltraGridBand10)
        Me.grdHealItem.DisplayLayout.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Me.grdHealItem.DisplayLayout.CaptionVisible = Infragistics.Win.DefaultableBoolean.[False]
        Appearance170.BackColor = System.Drawing.SystemColors.ActiveBorder
        Appearance170.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance170.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance170.BorderColor = System.Drawing.SystemColors.Window
        Me.grdHealItem.DisplayLayout.GroupByBox.Appearance = Appearance170
        Appearance171.ForeColor = System.Drawing.SystemColors.GrayText
        Me.grdHealItem.DisplayLayout.GroupByBox.BandLabelAppearance = Appearance171
        Me.grdHealItem.DisplayLayout.GroupByBox.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Appearance172.BackColor = System.Drawing.SystemColors.ControlLightLight
        Appearance172.BackColor2 = System.Drawing.SystemColors.Control
        Appearance172.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance172.ForeColor = System.Drawing.SystemColors.GrayText
        Me.grdHealItem.DisplayLayout.GroupByBox.PromptAppearance = Appearance172
        Appearance173.BackColor = System.Drawing.SystemColors.Window
        Appearance173.ForeColor = System.Drawing.SystemColors.ControlText
        Me.grdHealItem.DisplayLayout.Override.ActiveCellAppearance = Appearance173
        Appearance174.BackColor = System.Drawing.SystemColors.Highlight
        Appearance174.ForeColor = System.Drawing.SystemColors.HighlightText
        Me.grdHealItem.DisplayLayout.Override.ActiveRowAppearance = Appearance174
        Me.grdHealItem.DisplayLayout.Override.BorderStyleCell = Infragistics.Win.UIElementBorderStyle.Dotted
        Me.grdHealItem.DisplayLayout.Override.BorderStyleRow = Infragistics.Win.UIElementBorderStyle.Dotted
        Appearance175.BackColor = System.Drawing.SystemColors.Window
        Me.grdHealItem.DisplayLayout.Override.CardAreaAppearance = Appearance175
        Appearance176.BorderColor = System.Drawing.Color.Silver
        Appearance176.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter
        Me.grdHealItem.DisplayLayout.Override.CellAppearance = Appearance176
        Me.grdHealItem.DisplayLayout.Override.CellPadding = 0
        Appearance177.BackColor = System.Drawing.SystemColors.Control
        Appearance177.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance177.BackGradientAlignment = Infragistics.Win.GradientAlignment.Element
        Appearance177.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance177.BorderColor = System.Drawing.SystemColors.Window
        Me.grdHealItem.DisplayLayout.Override.GroupByRowAppearance = Appearance177
        Appearance178.TextHAlignAsString = "Left"
        Me.grdHealItem.DisplayLayout.Override.HeaderAppearance = Appearance178
        Me.grdHealItem.DisplayLayout.Override.HeaderStyle = Infragistics.Win.HeaderStyle.WindowsXPCommand
        Appearance179.BackColor = System.Drawing.SystemColors.Window
        Appearance179.BorderColor = System.Drawing.Color.Silver
        Me.grdHealItem.DisplayLayout.Override.RowAppearance = Appearance179
        Appearance180.BackColor = System.Drawing.SystemColors.ControlLight
        Me.grdHealItem.DisplayLayout.Override.TemplateAddRowAppearance = Appearance180
        Me.grdHealItem.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdHealItem.Location = New System.Drawing.Point(0, 0)
        Me.grdHealItem.Name = "grdHealItem"
        Me.grdHealItem.Size = New System.Drawing.Size(418, 138)
        Me.grdHealItem.TabIndex = 5
        Me.grdHealItem.Text = "UltraGrid1"
        '
        'Panel5
        '
        Me.Panel5.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(170, Byte), Integer))
        Me.Panel5.Controls.Add(Me.lblHealItemInfo)
        Me.Panel5.Controls.Add(Me.btnPreviewHealItem)
        Me.Panel5.Controls.Add(Me.btnRemoveHealItem)
        Me.Panel5.Controls.Add(Me.btnAddHealItem)
        Me.Panel5.Controls.Add(Me.UltraLabel4)
        Me.Panel5.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel5.Location = New System.Drawing.Point(0, 0)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Size = New System.Drawing.Size(1396, 30)
        Me.Panel5.TabIndex = 2
        '
        'lblHealItemInfo
        '
        Appearance25.FontData.BoldAsString = "False"
        Appearance25.TextHAlignAsString = "Left"
        Appearance25.TextVAlignAsString = "Middle"
        Me.lblHealItemInfo.Appearance = Appearance25
        Me.lblHealItemInfo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblHealItemInfo.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lblHealItemInfo.Location = New System.Drawing.Point(436, 0)
        Me.lblHealItemInfo.Name = "lblHealItemInfo"
        Me.lblHealItemInfo.Size = New System.Drawing.Size(960, 30)
        Me.lblHealItemInfo.TabIndex = 11
        '
        'btnPreviewHealItem
        '
        Appearance61.Image = Global.Clinic13.My.Resources.Resources.search1
        Me.btnPreviewHealItem.Appearance = Appearance61
        Me.btnPreviewHealItem.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnPreviewHealItem.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.btnPreviewHealItem.Location = New System.Drawing.Point(328, 0)
        Me.btnPreviewHealItem.Name = "btnPreviewHealItem"
        Me.btnPreviewHealItem.Size = New System.Drawing.Size(108, 30)
        Me.btnPreviewHealItem.TabIndex = 10
        Me.btnPreviewHealItem.Text = "預覽訂單"
        '
        'btnRemoveHealItem
        '
        Appearance86.Image = CType(resources.GetObject("Appearance86.Image"), Object)
        Me.btnRemoveHealItem.Appearance = Appearance86
        Me.btnRemoveHealItem.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnRemoveHealItem.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.btnRemoveHealItem.Location = New System.Drawing.Point(246, 0)
        Me.btnRemoveHealItem.Name = "btnRemoveHealItem"
        Me.btnRemoveHealItem.Size = New System.Drawing.Size(82, 30)
        Me.btnRemoveHealItem.TabIndex = 9
        Me.btnRemoveHealItem.Text = "移除"
        '
        'btnAddHealItem
        '
        Appearance88.Image = Global.Clinic13.My.Resources.Resources.add
        Me.btnAddHealItem.Appearance = Appearance88
        Me.btnAddHealItem.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnAddHealItem.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.btnAddHealItem.Location = New System.Drawing.Point(165, 0)
        Me.btnAddHealItem.Name = "btnAddHealItem"
        Me.btnAddHealItem.Size = New System.Drawing.Size(81, 30)
        Me.btnAddHealItem.TabIndex = 8
        Me.btnAddHealItem.Text = "新增"
        '
        'UltraLabel4
        '
        Appearance44.FontData.BoldAsString = "True"
        Appearance44.TextHAlignAsString = "Left"
        Appearance44.TextVAlignAsString = "Middle"
        Me.UltraLabel4.Appearance = Appearance44
        Me.UltraLabel4.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel4.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel4.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel4.Name = "UltraLabel4"
        Me.UltraLabel4.Size = New System.Drawing.Size(165, 30)
        Me.UltraLabel4.TabIndex = 0
        Me.UltraLabel4.Text = "以 [療程項目] 為條件:"
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.grdOrderNumber)
        Me.Panel3.Controls.Add(Me.pnlOrderNumber)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel3.Location = New System.Drawing.Point(0, 150)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(1396, 168)
        Me.Panel3.TabIndex = 5
        '
        'grdOrderNumber
        '
        Me.grdOrderNumber.DataSource = Me.dsOrderNumber
        Appearance135.BackColor = System.Drawing.SystemColors.Window
        Appearance135.BorderColor = System.Drawing.SystemColors.InactiveCaption
        Me.grdOrderNumber.DisplayLayout.Appearance = Appearance135
        UltraGridColumn36.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn36.Header.Caption = "訂單編號"
        UltraGridColumn36.Header.VisiblePosition = 1
        UltraGridColumn36.Width = 157
        UltraGridColumn37.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn37.Header.Caption = "訂單日期"
        UltraGridColumn37.Header.VisiblePosition = 0
        UltraGridColumn37.Width = 164
        UltraGridColumn38.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn38.Header.Caption = "客戶名稱"
        UltraGridColumn38.Header.VisiblePosition = 2
        UltraGridColumn39.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance118.TextHAlignAsString = "Right"
        UltraGridColumn39.CellAppearance = Appearance118
        UltraGridColumn39.Format = "#,##0"
        Appearance129.TextHAlignAsString = "Right"
        UltraGridColumn39.Header.Appearance = Appearance129
        UltraGridColumn39.Header.Caption = "訂單金額"
        UltraGridColumn39.Header.VisiblePosition = 3
        UltraGridColumn39.Width = 117
        UltraGridColumn40.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance130.TextHAlignAsString = "Right"
        UltraGridColumn40.CellAppearance = Appearance130
        UltraGridColumn40.Format = "#,##0"
        Appearance131.TextHAlignAsString = "Right"
        UltraGridColumn40.Header.Appearance = Appearance131
        UltraGridColumn40.Header.Caption = "實收金額"
        UltraGridColumn40.Header.VisiblePosition = 4
        UltraGridColumn40.Hidden = True
        UltraGridColumn41.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn41.Header.Caption = "建單人員"
        UltraGridColumn41.Header.VisiblePosition = 5
        UltraGridBand11.Columns.AddRange(New Object() {UltraGridColumn36, UltraGridColumn37, UltraGridColumn38, UltraGridColumn39, UltraGridColumn40, UltraGridColumn41})
        Appearance134.FontData.SizeInPoints = 11.0!
        UltraGridBand11.Override.CellAppearance = Appearance134
        Appearance136.FontData.SizeInPoints = 11.0!
        UltraGridBand11.Override.HeaderAppearance = Appearance136
        Me.grdOrderNumber.DisplayLayout.BandsSerializer.Add(UltraGridBand11)
        Me.grdOrderNumber.DisplayLayout.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Me.grdOrderNumber.DisplayLayout.CaptionVisible = Infragistics.Win.DefaultableBoolean.[False]
        Appearance207.BackColor = System.Drawing.SystemColors.ActiveBorder
        Appearance207.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance207.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance207.BorderColor = System.Drawing.SystemColors.Window
        Me.grdOrderNumber.DisplayLayout.GroupByBox.Appearance = Appearance207
        Appearance209.ForeColor = System.Drawing.SystemColors.GrayText
        Me.grdOrderNumber.DisplayLayout.GroupByBox.BandLabelAppearance = Appearance209
        Me.grdOrderNumber.DisplayLayout.GroupByBox.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Appearance210.BackColor = System.Drawing.SystemColors.ControlLightLight
        Appearance210.BackColor2 = System.Drawing.SystemColors.Control
        Appearance210.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance210.ForeColor = System.Drawing.SystemColors.GrayText
        Me.grdOrderNumber.DisplayLayout.GroupByBox.PromptAppearance = Appearance210
        Appearance222.BackColor = System.Drawing.SystemColors.Window
        Appearance222.ForeColor = System.Drawing.SystemColors.ControlText
        Me.grdOrderNumber.DisplayLayout.Override.ActiveCellAppearance = Appearance222
        Appearance223.BackColor = System.Drawing.SystemColors.Highlight
        Appearance223.ForeColor = System.Drawing.SystemColors.HighlightText
        Me.grdOrderNumber.DisplayLayout.Override.ActiveRowAppearance = Appearance223
        Me.grdOrderNumber.DisplayLayout.Override.BorderStyleCell = Infragistics.Win.UIElementBorderStyle.Dotted
        Me.grdOrderNumber.DisplayLayout.Override.BorderStyleRow = Infragistics.Win.UIElementBorderStyle.Dotted
        Appearance225.BackColor = System.Drawing.SystemColors.Window
        Me.grdOrderNumber.DisplayLayout.Override.CardAreaAppearance = Appearance225
        Appearance226.BorderColor = System.Drawing.Color.Silver
        Appearance226.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter
        Me.grdOrderNumber.DisplayLayout.Override.CellAppearance = Appearance226
        Me.grdOrderNumber.DisplayLayout.Override.CellPadding = 0
        Appearance238.BackColor = System.Drawing.SystemColors.Control
        Appearance238.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance238.BackGradientAlignment = Infragistics.Win.GradientAlignment.Element
        Appearance238.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance238.BorderColor = System.Drawing.SystemColors.Window
        Me.grdOrderNumber.DisplayLayout.Override.GroupByRowAppearance = Appearance238
        Appearance239.TextHAlignAsString = "Left"
        Me.grdOrderNumber.DisplayLayout.Override.HeaderAppearance = Appearance239
        Me.grdOrderNumber.DisplayLayout.Override.HeaderStyle = Infragistics.Win.HeaderStyle.WindowsXPCommand
        Appearance240.BackColor = System.Drawing.SystemColors.Window
        Appearance240.BorderColor = System.Drawing.Color.Silver
        Me.grdOrderNumber.DisplayLayout.Override.RowAppearance = Appearance240
        Appearance241.BackColor = System.Drawing.SystemColors.ControlLight
        Me.grdOrderNumber.DisplayLayout.Override.TemplateAddRowAppearance = Appearance241
        Me.grdOrderNumber.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdOrderNumber.Location = New System.Drawing.Point(0, 30)
        Me.grdOrderNumber.Name = "grdOrderNumber"
        Me.grdOrderNumber.Size = New System.Drawing.Size(1396, 138)
        Me.grdOrderNumber.TabIndex = 6
        Me.grdOrderNumber.Text = "UltraGrid1"
        '
        'pnlOrderNumber
        '
        Me.pnlOrderNumber.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(170, Byte), Integer))
        Me.pnlOrderNumber.Controls.Add(Me.lblOrderNumberInfo)
        Me.pnlOrderNumber.Controls.Add(Me.btnRemoveOrderNum)
        Me.pnlOrderNumber.Controls.Add(Me.btnAddOrderNum)
        Me.pnlOrderNumber.Controls.Add(Me.UltraLabel5)
        Me.pnlOrderNumber.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlOrderNumber.Location = New System.Drawing.Point(0, 0)
        Me.pnlOrderNumber.Name = "pnlOrderNumber"
        Me.pnlOrderNumber.Size = New System.Drawing.Size(1396, 30)
        Me.pnlOrderNumber.TabIndex = 2
        '
        'lblOrderNumberInfo
        '
        Appearance3.FontData.BoldAsString = "False"
        Appearance3.TextHAlignAsString = "Left"
        Appearance3.TextVAlignAsString = "Middle"
        Me.lblOrderNumberInfo.Appearance = Appearance3
        Me.lblOrderNumberInfo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblOrderNumberInfo.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lblOrderNumberInfo.Location = New System.Drawing.Point(418, 0)
        Me.lblOrderNumberInfo.Name = "lblOrderNumberInfo"
        Me.lblOrderNumberInfo.Size = New System.Drawing.Size(978, 30)
        Me.lblOrderNumberInfo.TabIndex = 7
        '
        'btnRemoveOrderNum
        '
        Appearance4.Image = CType(resources.GetObject("Appearance4.Image"), Object)
        Me.btnRemoveOrderNum.Appearance = Appearance4
        Me.btnRemoveOrderNum.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnRemoveOrderNum.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.btnRemoveOrderNum.Location = New System.Drawing.Point(310, 0)
        Me.btnRemoveOrderNum.Name = "btnRemoveOrderNum"
        Me.btnRemoveOrderNum.Size = New System.Drawing.Size(108, 30)
        Me.btnRemoveOrderNum.TabIndex = 6
        Me.btnRemoveOrderNum.Text = "移除訂單"
        '
        'btnAddOrderNum
        '
        Appearance7.Image = Global.Clinic13.My.Resources.Resources.add
        Me.btnAddOrderNum.Appearance = Appearance7
        Me.btnAddOrderNum.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnAddOrderNum.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.btnAddOrderNum.Location = New System.Drawing.Point(202, 0)
        Me.btnAddOrderNum.Name = "btnAddOrderNum"
        Me.btnAddOrderNum.Size = New System.Drawing.Size(108, 30)
        Me.btnAddOrderNum.TabIndex = 5
        Me.btnAddOrderNum.Text = "新增訂單"
        '
        'UltraLabel5
        '
        Appearance59.FontData.BoldAsString = "True"
        Appearance59.TextHAlignAsString = "Left"
        Appearance59.TextVAlignAsString = "Middle"
        Me.UltraLabel5.Appearance = Appearance59
        Me.UltraLabel5.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel5.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel5.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel5.Name = "UltraLabel5"
        Me.UltraLabel5.Size = New System.Drawing.Size(202, 30)
        Me.UltraLabel5.TabIndex = 0
        Me.UltraLabel5.Text = "以 [訂單編號] 為條件:"
        '
        'pnlOrderReceipts
        '
        Me.pnlOrderReceipts.Controls.Add(Me.pnlReceiptContent)
        Me.pnlOrderReceipts.Controls.Add(Me.Panel7)
        Me.pnlOrderReceipts.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlOrderReceipts.Location = New System.Drawing.Point(0, 0)
        Me.pnlOrderReceipts.Name = "pnlOrderReceipts"
        Me.pnlOrderReceipts.Size = New System.Drawing.Size(1396, 140)
        Me.pnlOrderReceipts.TabIndex = 6
        '
        'pnlReceiptContent
        '
        Me.pnlReceiptContent.Controls.Add(Me.pnlPreview_Receipt)
        Me.pnlReceiptContent.Controls.Add(Me.UltraSplitter2)
        Me.pnlReceiptContent.Controls.Add(Me.grdReceipt)
        Me.pnlReceiptContent.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlReceiptContent.Location = New System.Drawing.Point(0, 30)
        Me.pnlReceiptContent.Name = "pnlReceiptContent"
        Me.pnlReceiptContent.Size = New System.Drawing.Size(1396, 110)
        Me.pnlReceiptContent.TabIndex = 8
        '
        'pnlPreview_Receipt
        '
        Me.pnlPreview_Receipt.Controls.Add(Me.grdPreview_Receipt)
        Me.pnlPreview_Receipt.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlPreview_Receipt.Location = New System.Drawing.Point(217, 0)
        Me.pnlPreview_Receipt.Name = "pnlPreview_Receipt"
        Me.pnlPreview_Receipt.Size = New System.Drawing.Size(1179, 110)
        Me.pnlPreview_Receipt.TabIndex = 9
        '
        'grdPreview_Receipt
        '
        Me.grdPreview_Receipt.DataSource = Me.dsPreview_Receipt
        Appearance1.BackColor = System.Drawing.SystemColors.Window
        Appearance1.BorderColor = System.Drawing.SystemColors.InactiveCaption
        Me.grdPreview_Receipt.DisplayLayout.Appearance = Appearance1
        UltraGridColumn42.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn42.Header.Caption = "訂單編號"
        UltraGridColumn42.Header.VisiblePosition = 1
        UltraGridColumn42.Width = 157
        UltraGridColumn43.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn43.Header.Caption = "訂單日期"
        UltraGridColumn43.Header.VisiblePosition = 0
        UltraGridColumn43.Width = 164
        UltraGridColumn44.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn44.Header.Caption = "客戶名稱"
        UltraGridColumn44.Header.VisiblePosition = 2
        UltraGridColumn45.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance159.TextHAlignAsString = "Right"
        UltraGridColumn45.CellAppearance = Appearance159
        UltraGridColumn45.Format = "#,##0"
        Appearance160.TextHAlignAsString = "Right"
        UltraGridColumn45.Header.Appearance = Appearance160
        UltraGridColumn45.Header.Caption = "訂單金額"
        UltraGridColumn45.Header.VisiblePosition = 3
        UltraGridColumn46.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance161.TextHAlignAsString = "Right"
        UltraGridColumn46.CellAppearance = Appearance161
        UltraGridColumn46.Format = "#,##0"
        Appearance162.TextHAlignAsString = "Right"
        UltraGridColumn46.Header.Appearance = Appearance162
        UltraGridColumn46.Header.Caption = "實收金額"
        UltraGridColumn46.Header.VisiblePosition = 4
        UltraGridColumn47.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn47.Header.Caption = "建單人員"
        UltraGridColumn47.Header.VisiblePosition = 5
        UltraGridColumn47.Width = 90
        UltraGridColumn48.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance163.TextHAlignAsString = "Center"
        UltraGridColumn48.Header.Appearance = Appearance163
        UltraGridColumn48.Header.Caption = "特殊耗材"
        UltraGridColumn48.Header.VisiblePosition = 6
        UltraGridColumn49.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance164.TextHAlignAsString = "Center"
        UltraGridColumn49.Header.Appearance = Appearance164
        UltraGridColumn49.Header.Caption = "領取白單"
        UltraGridColumn49.Header.VisiblePosition = 7
        UltraGridColumn50.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance165.TextHAlignAsString = "Center"
        UltraGridColumn50.Header.Appearance = Appearance165
        UltraGridColumn50.Header.Caption = "領取收據"
        UltraGridColumn50.Header.VisiblePosition = 8
        UltraGridColumn51.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance182.TextHAlignAsString = "Center"
        UltraGridColumn51.Header.Appearance = Appearance182
        UltraGridColumn51.Header.Caption = "私密花園診所"
        UltraGridColumn51.Header.VisiblePosition = 9
        UltraGridBand12.Columns.AddRange(New Object() {UltraGridColumn42, UltraGridColumn43, UltraGridColumn44, UltraGridColumn45, UltraGridColumn46, UltraGridColumn47, UltraGridColumn48, UltraGridColumn49, UltraGridColumn50, UltraGridColumn51})
        Appearance183.FontData.SizeInPoints = 11.0!
        UltraGridBand12.Override.CellAppearance = Appearance183
        Appearance206.FontData.SizeInPoints = 11.0!
        UltraGridBand12.Override.HeaderAppearance = Appearance206
        Appearance242.TextHAlignAsString = "Right"
        SummarySettings4.Appearance = Appearance242
        SummarySettings4.DisplayFormat = "{0:#,##0}"
        SummarySettings4.GroupBySummaryValueAppearance = Appearance243
        UltraGridBand12.Summaries.AddRange(New Infragistics.Win.UltraWinGrid.SummarySettings() {SummarySettings4})
        Me.grdPreview_Receipt.DisplayLayout.BandsSerializer.Add(UltraGridBand12)
        Me.grdPreview_Receipt.DisplayLayout.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Me.grdPreview_Receipt.DisplayLayout.CaptionVisible = Infragistics.Win.DefaultableBoolean.[False]
        Appearance5.BackColor = System.Drawing.SystemColors.ActiveBorder
        Appearance5.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance5.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance5.BorderColor = System.Drawing.SystemColors.Window
        Me.grdPreview_Receipt.DisplayLayout.GroupByBox.Appearance = Appearance5
        Appearance6.ForeColor = System.Drawing.SystemColors.GrayText
        Me.grdPreview_Receipt.DisplayLayout.GroupByBox.BandLabelAppearance = Appearance6
        Me.grdPreview_Receipt.DisplayLayout.GroupByBox.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Appearance8.BackColor = System.Drawing.SystemColors.ControlLightLight
        Appearance8.BackColor2 = System.Drawing.SystemColors.Control
        Appearance8.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance8.ForeColor = System.Drawing.SystemColors.GrayText
        Me.grdPreview_Receipt.DisplayLayout.GroupByBox.PromptAppearance = Appearance8
        Appearance9.BackColor = System.Drawing.SystemColors.Window
        Appearance9.ForeColor = System.Drawing.SystemColors.ControlText
        Me.grdPreview_Receipt.DisplayLayout.Override.ActiveCellAppearance = Appearance9
        Appearance10.BackColor = System.Drawing.SystemColors.Highlight
        Appearance10.ForeColor = System.Drawing.SystemColors.HighlightText
        Me.grdPreview_Receipt.DisplayLayout.Override.ActiveRowAppearance = Appearance10
        Me.grdPreview_Receipt.DisplayLayout.Override.BorderStyleCell = Infragistics.Win.UIElementBorderStyle.Dotted
        Me.grdPreview_Receipt.DisplayLayout.Override.BorderStyleRow = Infragistics.Win.UIElementBorderStyle.Dotted
        Appearance11.BackColor = System.Drawing.SystemColors.Window
        Me.grdPreview_Receipt.DisplayLayout.Override.CardAreaAppearance = Appearance11
        Appearance12.BorderColor = System.Drawing.Color.Silver
        Appearance12.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter
        Me.grdPreview_Receipt.DisplayLayout.Override.CellAppearance = Appearance12
        Me.grdPreview_Receipt.DisplayLayout.Override.CellPadding = 0
        Appearance13.BackColor = System.Drawing.SystemColors.Control
        Appearance13.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance13.BackGradientAlignment = Infragistics.Win.GradientAlignment.Element
        Appearance13.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance13.BorderColor = System.Drawing.SystemColors.Window
        Me.grdPreview_Receipt.DisplayLayout.Override.GroupByRowAppearance = Appearance13
        Appearance14.TextHAlignAsString = "Left"
        Me.grdPreview_Receipt.DisplayLayout.Override.HeaderAppearance = Appearance14
        Me.grdPreview_Receipt.DisplayLayout.Override.HeaderStyle = Infragistics.Win.HeaderStyle.WindowsXPCommand
        Appearance15.BackColor = System.Drawing.SystemColors.Window
        Appearance15.BorderColor = System.Drawing.Color.Silver
        Me.grdPreview_Receipt.DisplayLayout.Override.RowAppearance = Appearance15
        Appearance16.BackColor = System.Drawing.SystemColors.ControlLight
        Me.grdPreview_Receipt.DisplayLayout.Override.TemplateAddRowAppearance = Appearance16
        Me.grdPreview_Receipt.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdPreview_Receipt.Location = New System.Drawing.Point(0, 0)
        Me.grdPreview_Receipt.Name = "grdPreview_Receipt"
        Me.grdPreview_Receipt.Size = New System.Drawing.Size(1179, 110)
        Me.grdPreview_Receipt.TabIndex = 7
        Me.grdPreview_Receipt.Text = "UltraGrid1"
        '
        'dsPreview_Receipt
        '
        UltraDataColumn47.DataType = GetType(Integer)
        UltraDataColumn48.DataType = GetType(Integer)
        UltraDataColumn50.DataType = GetType(Boolean)
        UltraDataColumn51.DataType = GetType(Boolean)
        UltraDataColumn52.DataType = GetType(Boolean)
        UltraDataColumn53.DataType = GetType(Boolean)
        Me.dsPreview_Receipt.Band.Columns.AddRange(New Object() {UltraDataColumn44, UltraDataColumn45, UltraDataColumn46, UltraDataColumn47, UltraDataColumn48, UltraDataColumn49, UltraDataColumn50, UltraDataColumn51, UltraDataColumn52, UltraDataColumn53})
        '
        'UltraSplitter2
        '
        Me.UltraSplitter2.Location = New System.Drawing.Point(207, 0)
        Me.UltraSplitter2.Name = "UltraSplitter2"
        Me.UltraSplitter2.RestoreExtent = 0
        Me.UltraSplitter2.Size = New System.Drawing.Size(10, 110)
        Me.UltraSplitter2.TabIndex = 8
        '
        'grdReceipt
        '
        Me.grdReceipt.DataSource = Me.dsReceipts
        Appearance181.BackColor = System.Drawing.SystemColors.Window
        Appearance181.BorderColor = System.Drawing.SystemColors.InactiveCaption
        Me.grdReceipt.DisplayLayout.Appearance = Appearance181
        Appearance244.TextHAlignAsString = "Center"
        UltraGridColumn52.CellAppearance = Appearance244
        UltraGridColumn52.Header.Caption = ""
        UltraGridColumn52.Header.VisiblePosition = 0
        UltraGridColumn53.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn53.Header.Caption = "特殊記錄"
        UltraGridColumn53.Header.VisiblePosition = 1
        UltraGridBand13.Columns.AddRange(New Object() {UltraGridColumn52, UltraGridColumn53})
        Appearance245.FontData.SizeInPoints = 11.0!
        UltraGridBand13.Override.CellAppearance = Appearance245
        Appearance246.FontData.SizeInPoints = 11.0!
        UltraGridBand13.Override.HeaderAppearance = Appearance246
        Me.grdReceipt.DisplayLayout.BandsSerializer.Add(UltraGridBand13)
        Me.grdReceipt.DisplayLayout.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Me.grdReceipt.DisplayLayout.CaptionVisible = Infragistics.Win.DefaultableBoolean.[False]
        Appearance185.BackColor = System.Drawing.SystemColors.ActiveBorder
        Appearance185.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance185.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance185.BorderColor = System.Drawing.SystemColors.Window
        Me.grdReceipt.DisplayLayout.GroupByBox.Appearance = Appearance185
        Appearance186.ForeColor = System.Drawing.SystemColors.GrayText
        Me.grdReceipt.DisplayLayout.GroupByBox.BandLabelAppearance = Appearance186
        Me.grdReceipt.DisplayLayout.GroupByBox.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Appearance187.BackColor = System.Drawing.SystemColors.ControlLightLight
        Appearance187.BackColor2 = System.Drawing.SystemColors.Control
        Appearance187.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance187.ForeColor = System.Drawing.SystemColors.GrayText
        Me.grdReceipt.DisplayLayout.GroupByBox.PromptAppearance = Appearance187
        Appearance188.BackColor = System.Drawing.SystemColors.Window
        Appearance188.ForeColor = System.Drawing.SystemColors.ControlText
        Me.grdReceipt.DisplayLayout.Override.ActiveCellAppearance = Appearance188
        Appearance189.BackColor = System.Drawing.SystemColors.Highlight
        Appearance189.ForeColor = System.Drawing.SystemColors.HighlightText
        Me.grdReceipt.DisplayLayout.Override.ActiveRowAppearance = Appearance189
        Me.grdReceipt.DisplayLayout.Override.BorderStyleCell = Infragistics.Win.UIElementBorderStyle.Dotted
        Me.grdReceipt.DisplayLayout.Override.BorderStyleRow = Infragistics.Win.UIElementBorderStyle.Dotted
        Appearance190.BackColor = System.Drawing.SystemColors.Window
        Me.grdReceipt.DisplayLayout.Override.CardAreaAppearance = Appearance190
        Appearance191.BorderColor = System.Drawing.Color.Silver
        Appearance191.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter
        Me.grdReceipt.DisplayLayout.Override.CellAppearance = Appearance191
        Me.grdReceipt.DisplayLayout.Override.CellPadding = 0
        Appearance192.BackColor = System.Drawing.SystemColors.Control
        Appearance192.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance192.BackGradientAlignment = Infragistics.Win.GradientAlignment.Element
        Appearance192.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance192.BorderColor = System.Drawing.SystemColors.Window
        Me.grdReceipt.DisplayLayout.Override.GroupByRowAppearance = Appearance192
        Appearance193.TextHAlignAsString = "Left"
        Me.grdReceipt.DisplayLayout.Override.HeaderAppearance = Appearance193
        Me.grdReceipt.DisplayLayout.Override.HeaderStyle = Infragistics.Win.HeaderStyle.WindowsXPCommand
        Appearance194.BackColor = System.Drawing.SystemColors.Window
        Appearance194.BorderColor = System.Drawing.Color.Silver
        Me.grdReceipt.DisplayLayout.Override.RowAppearance = Appearance194
        Appearance195.BackColor = System.Drawing.SystemColors.ControlLight
        Me.grdReceipt.DisplayLayout.Override.TemplateAddRowAppearance = Appearance195
        Me.grdReceipt.Dock = System.Windows.Forms.DockStyle.Left
        Me.grdReceipt.Location = New System.Drawing.Point(0, 0)
        Me.grdReceipt.Name = "grdReceipt"
        Me.grdReceipt.Size = New System.Drawing.Size(207, 110)
        Me.grdReceipt.TabIndex = 6
        Me.grdReceipt.Text = "UltraGrid1"
        '
        'Panel7
        '
        Me.Panel7.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(170, Byte), Integer))
        Me.Panel7.Controls.Add(Me.lblOrderRecepitsInfo)
        Me.Panel7.Controls.Add(Me.btnPreviewReceipt)
        Me.Panel7.Controls.Add(Me.UltraLabel6)
        Me.Panel7.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel7.Location = New System.Drawing.Point(0, 0)
        Me.Panel7.Name = "Panel7"
        Me.Panel7.Size = New System.Drawing.Size(1396, 30)
        Me.Panel7.TabIndex = 2
        '
        'lblOrderRecepitsInfo
        '
        Appearance62.FontData.BoldAsString = "False"
        Appearance62.TextHAlignAsString = "Left"
        Appearance62.TextVAlignAsString = "Middle"
        Me.lblOrderRecepitsInfo.Appearance = Appearance62
        Me.lblOrderRecepitsInfo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblOrderRecepitsInfo.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lblOrderRecepitsInfo.Location = New System.Drawing.Point(323, 0)
        Me.lblOrderRecepitsInfo.Name = "lblOrderRecepitsInfo"
        Me.lblOrderRecepitsInfo.Size = New System.Drawing.Size(1073, 30)
        Me.lblOrderRecepitsInfo.TabIndex = 8
        '
        'btnPreviewReceipt
        '
        Appearance41.Image = Global.Clinic13.My.Resources.Resources.search1
        Me.btnPreviewReceipt.Appearance = Appearance41
        Me.btnPreviewReceipt.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnPreviewReceipt.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.btnPreviewReceipt.Location = New System.Drawing.Point(215, 0)
        Me.btnPreviewReceipt.Name = "btnPreviewReceipt"
        Me.btnPreviewReceipt.Size = New System.Drawing.Size(108, 30)
        Me.btnPreviewReceipt.TabIndex = 5
        Me.btnPreviewReceipt.Text = "預覽訂單"
        '
        'UltraLabel6
        '
        Appearance48.FontData.BoldAsString = "True"
        Appearance48.TextHAlignAsString = "Left"
        Appearance48.TextVAlignAsString = "Middle"
        Me.UltraLabel6.Appearance = Appearance48
        Me.UltraLabel6.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel6.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel6.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel6.Name = "UltraLabel6"
        Me.UltraLabel6.Size = New System.Drawing.Size(215, 30)
        Me.UltraLabel6.TabIndex = 0
        Me.UltraLabel6.Text = "以 [特殊記錄] 為條件:"
        '
        'bwInitLoad
        '
        '
        'bwUpdate
        '
        '
        'bwPreviewReceipt
        '
        '
        'UltraSplitter4
        '
        Me.UltraSplitter4.BackColor = System.Drawing.SystemColors.Control
        Me.UltraSplitter4.Dock = System.Windows.Forms.DockStyle.Top
        Me.UltraSplitter4.Location = New System.Drawing.Point(0, 140)
        Me.UltraSplitter4.Name = "UltraSplitter4"
        Me.UltraSplitter4.RestoreExtent = 184
        Me.UltraSplitter4.Size = New System.Drawing.Size(1396, 10)
        Me.UltraSplitter4.TabIndex = 7
        '
        'UltraSplitter5
        '
        Me.UltraSplitter5.BackColor = System.Drawing.SystemColors.Control
        Me.UltraSplitter5.Dock = System.Windows.Forms.DockStyle.Top
        Me.UltraSplitter5.Location = New System.Drawing.Point(0, 318)
        Me.UltraSplitter5.Name = "UltraSplitter5"
        Me.UltraSplitter5.RestoreExtent = 184
        Me.UltraSplitter5.Size = New System.Drawing.Size(1396, 10)
        Me.UltraSplitter5.TabIndex = 8
        '
        'UltraSplitter6
        '
        Me.UltraSplitter6.BackColor = System.Drawing.SystemColors.Control
        Me.UltraSplitter6.Dock = System.Windows.Forms.DockStyle.Top
        Me.UltraSplitter6.Location = New System.Drawing.Point(0, 496)
        Me.UltraSplitter6.Name = "UltraSplitter6"
        Me.UltraSplitter6.RestoreExtent = 184
        Me.UltraSplitter6.Size = New System.Drawing.Size(1396, 10)
        Me.UltraSplitter6.TabIndex = 9
        '
        'UltraSplitter7
        '
        Me.UltraSplitter7.BackColor = System.Drawing.SystemColors.Control
        Me.UltraSplitter7.Dock = System.Windows.Forms.DockStyle.Top
        Me.UltraSplitter7.Location = New System.Drawing.Point(0, 731)
        Me.UltraSplitter7.Name = "UltraSplitter7"
        Me.UltraSplitter7.RestoreExtent = 184
        Me.UltraSplitter7.Size = New System.Drawing.Size(1396, 10)
        Me.UltraSplitter7.TabIndex = 10
        '
        'bwPreviewHealItem
        '
        '
        'bwPreviewPaymentType
        '
        '
        'bwPreviewAllData
        '
        '
        'bwPreviewCustomer
        '
        '
        'bwPreview_Cust_LoadOrder
        '
        '
        'ucOrderFilter
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.pnlCustomer)
        Me.Controls.Add(Me.UltraSplitter7)
        Me.Controls.Add(Me.pnlPayment)
        Me.Controls.Add(Me.UltraSplitter6)
        Me.Controls.Add(Me.pnlHealItem)
        Me.Controls.Add(Me.UltraSplitter5)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.UltraSplitter4)
        Me.Controls.Add(Me.pnlOrderReceipts)
        Me.Name = "ucOrderFilter"
        Me.Size = New System.Drawing.Size(1396, 1570)
        Me.pnlPayment.ResumeLayout(False)
        Me.pnlPaymentTypeContent.ResumeLayout(False)
        Me.pnlPreView_PaymentType.ResumeLayout(False)
        CType(Me.grdPreview_PaymentType, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsPreview_PaymentType, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grpPaymentType.ResumeLayout(False)
        CType(Me.grdPaymentType, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsPaymentType, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        CType(Me.dsOrderNumber, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlCustomer.ResumeLayout(False)
        Me.pnlPreview_Customer.ResumeLayout(False)
        Me.pnlPreview_CustOrders.ResumeLayout(False)
        CType(Me.grdPreviewCustOrders, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsPreviewCustDisplayOrders, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlPreview_CustList.ResumeLayout(False)
        CType(Me.grdPreview_CustList, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsPreview_CustList, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlCust_LeftPane.ResumeLayout(False)
        Me.pnlCust_HealItem.ResumeLayout(False)
        CType(Me.grdCust_HealItem, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsCust_HealItem, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel13.ResumeLayout(False)
        Me.pnlCust_Receipt.ResumeLayout(False)
        CType(Me.grdCust_Receipt, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsCust_Receipt, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel11.ResumeLayout(False)
        Me.pnlCust_PaymentType.ResumeLayout(False)
        CType(Me.grdCust_PaymentType, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsCust_PaymentType, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel8.ResumeLayout(False)
        Me.pnlCust_CustID.ResumeLayout(False)
        CType(Me.grdCust_CustID, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsCust_CustID, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlHeader_CustID.ResumeLayout(False)
        Me.Panel4.ResumeLayout(False)
        CType(Me.dsHealItem, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsReceipts, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlHealItem.ResumeLayout(False)
        Me.pnlHealItemContent.ResumeLayout(False)
        Me.pnlPreview_HealItem.ResumeLayout(False)
        CType(Me.grdPreview_HealItem, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsPreview_HealItem, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel10.ResumeLayout(False)
        CType(Me.grdHealItem, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel5.ResumeLayout(False)
        Me.Panel3.ResumeLayout(False)
        CType(Me.grdOrderNumber, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlOrderNumber.ResumeLayout(False)
        Me.pnlOrderReceipts.ResumeLayout(False)
        Me.pnlReceiptContent.ResumeLayout(False)
        Me.pnlPreview_Receipt.ResumeLayout(False)
        CType(Me.grdPreview_Receipt, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsPreview_Receipt, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.grdReceipt, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel7.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents pnlPayment As System.Windows.Forms.Panel
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents pnlCustomer As System.Windows.Forms.Panel
    Friend WithEvents Panel4 As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel3 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents pnlHealItem As System.Windows.Forms.Panel
    Friend WithEvents Panel5 As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel4 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents pnlOrderNumber As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel5 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents pnlOrderReceipts As System.Windows.Forms.Panel
    Friend WithEvents Panel7 As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel6 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents grpPaymentType As System.Windows.Forms.Panel
    Friend WithEvents grdPaymentType As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents dsPaymentType As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents bwInitLoad As System.ComponentModel.BackgroundWorker
    Friend WithEvents btnPreviewPaymentType As Infragistics.Win.Misc.UltraButton
    Friend WithEvents bwUpdate As System.ComponentModel.BackgroundWorker
    Friend WithEvents grdOrderNumber As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents btnRemoveOrderNum As Infragistics.Win.Misc.UltraButton
    Friend WithEvents btnAddOrderNum As Infragistics.Win.Misc.UltraButton
    Friend WithEvents dsOrderNumber As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents lblOrderNumberInfo As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents btnPreviewReceipt As Infragistics.Win.Misc.UltraButton
    Friend WithEvents lblOrderRecepitsInfo As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents lblPaymentTypeInfo As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents grdReceipt As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents dsReceipts As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents pnlReceiptContent As System.Windows.Forms.Panel
    Friend WithEvents pnlPaymentTypeContent As System.Windows.Forms.Panel
    Friend WithEvents UltraSplitter1 As Infragistics.Win.Misc.UltraSplitter
    Friend WithEvents pnlPreView_PaymentType As System.Windows.Forms.Panel
    Friend WithEvents pnlPreview_Receipt As System.Windows.Forms.Panel
    Friend WithEvents UltraSplitter2 As Infragistics.Win.Misc.UltraSplitter
    Friend WithEvents pnlHealItemContent As System.Windows.Forms.Panel
    Friend WithEvents pnlPreview_HealItem As System.Windows.Forms.Panel
    Friend WithEvents UltraSplitter3 As Infragistics.Win.Misc.UltraSplitter
    Friend WithEvents Panel10 As System.Windows.Forms.Panel
    Friend WithEvents grdHealItem As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents dsHealItem As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents btnRemoveHealItem As Infragistics.Win.Misc.UltraButton
    Friend WithEvents btnAddHealItem As Infragistics.Win.Misc.UltraButton
    Friend WithEvents lblHealItemInfo As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents btnPreviewHealItem As Infragistics.Win.Misc.UltraButton
    Friend WithEvents lblCustomerInfo As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents btnPreviewCustomer As Infragistics.Win.Misc.UltraButton
    Friend WithEvents grdPreview_Receipt As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents dsPreview_Receipt As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents bwPreviewReceipt As System.ComponentModel.BackgroundWorker
    Friend WithEvents UltraSplitter4 As Infragistics.Win.Misc.UltraSplitter
    Friend WithEvents UltraSplitter5 As Infragistics.Win.Misc.UltraSplitter
    Friend WithEvents UltraSplitter6 As Infragistics.Win.Misc.UltraSplitter
    Friend WithEvents UltraSplitter7 As Infragistics.Win.Misc.UltraSplitter
    Friend WithEvents grdPreview_HealItem As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents grdPreview_PaymentType As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents bwPreviewHealItem As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwPreviewPaymentType As System.ComponentModel.BackgroundWorker
    Friend WithEvents dsPreview_PaymentType As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents dsPreview_HealItem As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents bwPreviewAllData As System.ComponentModel.BackgroundWorker
    Friend WithEvents pnlCust_LeftPane As System.Windows.Forms.Panel
    Friend WithEvents pnlCust_CustID As System.Windows.Forms.Panel
    Friend WithEvents pnlHeader_CustID As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel7 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents pnlCust_PaymentType As System.Windows.Forms.Panel
    Friend WithEvents Panel8 As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents pnlCust_Receipt As System.Windows.Forms.Panel
    Friend WithEvents Panel11 As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel8 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents pnlCust_HealItem As System.Windows.Forms.Panel
    Friend WithEvents Panel13 As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel9 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraSplitter10 As Infragistics.Win.Misc.UltraSplitter
    Friend WithEvents UltraSplitter9 As Infragistics.Win.Misc.UltraSplitter
    Friend WithEvents UltraSplitter8 As Infragistics.Win.Misc.UltraSplitter
    Friend WithEvents btnRemoveCust_CustID As Infragistics.Win.Misc.UltraButton
    Friend WithEvents btnAddCust_CustID As Infragistics.Win.Misc.UltraButton
    Friend WithEvents grdCust_HealItem As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents grdCust_Receipt As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents grdCust_PaymentType As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents UltraSplitter11 As Infragistics.Win.Misc.UltraSplitter
    Friend WithEvents pnlPreview_Customer As System.Windows.Forms.Panel
    Friend WithEvents btnRemoveCust_HealItem As Infragistics.Win.Misc.UltraButton
    Friend WithEvents btnAddCust_HealItem As Infragistics.Win.Misc.UltraButton
    Friend WithEvents grdCust_CustID As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents dsCust_CustID As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents dsCust_PaymentType As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents dsCust_Receipt As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents dsCust_HealItem As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents pnlPreview_CustList As System.Windows.Forms.Panel
    Friend WithEvents grdPreview_CustList As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents pnlPreview_CustOrders As System.Windows.Forms.Panel
    Friend WithEvents UltraSplitter12 As Infragistics.Win.Misc.UltraSplitter
    Friend WithEvents dsPreview_CustList As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents bwPreviewCustomer As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwPreview_Cust_LoadOrder As System.ComponentModel.BackgroundWorker
    Friend WithEvents grdPreviewCustOrders As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents dsPreviewCustDisplayOrders As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents bwLoadOrderNumber As System.ComponentModel.BackgroundWorker

End Class
