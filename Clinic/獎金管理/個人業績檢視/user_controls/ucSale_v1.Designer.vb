<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ucSale_v1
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
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ucSale_v1))
        Dim UltraDataBand1 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("detail")
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_no")
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_name")
        Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("real_receiving")
        Dim UltraDataColumn4 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("perc")
        Dim UltraDataColumn5 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("bonus")
        Dim UltraDataColumn6 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payment_date")
        Dim UltraDataColumn7 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn8 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn9 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("real_receiving")
        Dim UltraDataColumn10 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("perc")
        Dim UltraDataColumn11 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("bonus")
        Dim UltraDataColumn12 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("btypeName")
        Dim UltraDataColumn13 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ord_real_receiving")
        Dim UltraDataColumn14 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("divided_count")
        Dim UltraDataColumn15 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("total_bonus")
        Dim UltraDataBand2 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("payments")
        Dim UltraDataColumn16 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payment_type")
        Dim UltraDataColumn17 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payment")
        Dim UltraDataColumn18 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_date")
        Dim UltraDataColumn19 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_name")
        Dim UltraDataColumn20 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("booked_date")
        Dim UltraDataColumn21 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_shared_payment")
        Dim UltraDataColumn22 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_reviewed")
        Dim UltraDataBand3 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("detail")
        Dim UltraDataColumn23 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_no")
        Dim UltraDataColumn24 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_name")
        Dim UltraDataColumn25 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("shared_payment")
        Dim UltraDataColumn26 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("perc_ord")
        Dim UltraDataColumn27 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("amt_aft_ord")
        Dim UltraDataColumn28 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("perc_item")
        Dim UltraDataColumn29 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("amt_aft_item")
        Dim UltraDataColumn30 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("perc_adj")
        Dim UltraDataColumn31 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("amt_aft_adj")
        Dim UltraDataColumn32 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("has_tsf")
        Dim UltraDataColumn33 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("perc_tsf")
        Dim UltraDataColumn34 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("amt_aft_tsf")
        Dim UltraDataColumn35 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("op_adj")
        Dim UltraDataColumn36 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("perc_op_adj")
        Dim UltraDataColumn37 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payment_date")
        Dim UltraDataColumn38 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn39 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn40 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ord_sale")
        Dim UltraDataColumn41 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payment")
        Dim UltraDataColumn42 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("reviewed")
        Dim UltraDataColumn43 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("booked")
        Dim UltraDataColumn44 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("shared_payment")
        Dim UltraDataColumn45 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("perc_ord")
        Dim UltraDataColumn46 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("amt_aft_ord")
        Dim UltraDataColumn47 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("amt_aft_item")
        Dim UltraDataColumn48 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("amt_aft_adj")
        Dim UltraDataColumn49 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("divided_count")
        Dim UltraDataColumn50 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("total_bonus")
        Dim UltraDataColumn51 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("referral_name")
        Dim UltraDataColumn52 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("amt_aft_tsf")
        Dim UltraDataColumn53 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("op_adj")
        Dim Appearance124 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("transferList", -1)
        Dim UltraGridColumn1 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payment_date")
        Dim UltraGridColumn2 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name")
        Dim UltraGridColumn3 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
        Dim UltraGridColumn4 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ord_sale")
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn5 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payment")
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn6 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("reviewed")
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn7 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("booked")
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn8 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("shared_payment")
        Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance10 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn9 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("perc_ord")
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn10 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("amt_aft_ord")
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn11 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("amt_aft_item")
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn12 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("amt_aft_adj")
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance18 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn13 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("divided_count")
        Dim Appearance19 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance20 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn14 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("total_bonus")
        Dim Appearance21 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance30 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn15 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("referral_name")
        Dim UltraGridColumn16 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("amt_aft_tsf")
        Dim Appearance31 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance32 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn17 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("op_adj")
        Dim Appearance33 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance34 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn18 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payments")
        Dim UltraGridColumn19 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("detail")
        Dim SummarySettings1 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "amt_aft_item", 10, True, "transferList", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "amt_aft_item", 10, True)
        Dim Appearance35 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance36 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings2 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "amt_aft_ord", 9, True, "transferList", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "amt_aft_ord", 9, True)
        Dim Appearance37 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance38 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings3 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "ord_sale", 3, True, "transferList", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "ord_sale", 3, True)
        Dim Appearance39 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance40 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings4 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "shared_payment", 7, True, "transferList", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, Nothing, -1, False)
        Dim Appearance41 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance42 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings5 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "payment", 4, True, "transferList", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, Nothing, -1, False)
        Dim Appearance43 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance44 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings6 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "amt_aft_tsf", 15, True, "transferList", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "amt_aft_tsf", 15, True)
        Dim Appearance45 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance46 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings7 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "amt_aft_adj", 11, True, "transferList", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "amt_aft_adj", 11, True)
        Dim Appearance47 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance48 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings8 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "op_adj", 16, True, "transferList", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "op_adj", 16, True)
        Dim Appearance227 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance228 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand2 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("payments", 0)
        Dim UltraGridColumn20 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payment_type")
        Dim UltraGridColumn21 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payment")
        Dim Appearance49 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance50 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn22 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_date")
        Dim UltraGridColumn23 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_name")
        Dim UltraGridColumn24 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("booked_date")
        Dim UltraGridColumn25 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_shared_payment")
        Dim Appearance51 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn26 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_reviewed")
        Dim Appearance52 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance53 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings9 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "payment", 1, True, "payments", 1, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, Nothing, -1, False)
        Dim Appearance54 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance61 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand3 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("detail", 0)
        Dim UltraGridColumn27 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod_no")
        Dim UltraGridColumn28 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod_name")
        Dim UltraGridColumn29 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("shared_payment")
        Dim Appearance62 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance63 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn30 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("perc_ord")
        Dim Appearance64 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance65 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn31 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("amt_aft_ord")
        Dim Appearance66 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance67 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn32 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("perc_item")
        Dim Appearance68 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance69 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn33 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("amt_aft_item")
        Dim Appearance70 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance71 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn34 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("perc_adj")
        Dim Appearance72 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance73 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn35 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("amt_aft_adj")
        Dim Appearance74 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance75 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn36 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("has_tsf")
        Dim Appearance76 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn37 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("perc_tsf")
        Dim Appearance77 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance78 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn38 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("amt_aft_tsf")
        Dim Appearance79 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance80 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn61 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("op_adj")
        Dim Appearance81 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance82 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn62 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("perc_op_adj")
        Dim Appearance83 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance84 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings10 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "shared_payment", 2, True, "detail", 2, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, Nothing, -1, False)
        Dim Appearance85 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance86 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings11 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "amt_aft_ord", 4, True, "detail", 2, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, Nothing, -1, False)
        Dim Appearance87 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance88 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings12 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "amt_aft_item", 6, True, "detail", 2, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, Nothing, -1, False)
        Dim Appearance89 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance90 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings13 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "amt_aft_tsf", 11, True, "detail", 2, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "amt_aft_tsf", 11, True)
        Dim Appearance132 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance133 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings14 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "amt_aft_adj", 8, True, "detail", 2, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "amt_aft_adj", 8, True)
        Dim Appearance134 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance135 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance143 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance144 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance145 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance146 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance147 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance55 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand4 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("transferList", -1)
        Dim UltraGridColumn103 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payment_date")
        Dim UltraGridColumn104 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name")
        Dim UltraGridColumn105 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
        Dim UltraGridColumn106 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("real_receiving")
        Dim Appearance229 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance230 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn107 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("perc")
        Dim Appearance231 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance232 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn108 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("bonus")
        Dim Appearance233 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance234 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn109 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("btypeName")
        Dim UltraGridColumn110 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ord_real_receiving")
        Dim Appearance235 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance236 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn111 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("divided_count")
        Dim Appearance237 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance238 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn112 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("total_bonus")
        Dim Appearance239 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance240 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn113 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("position")
        Dim Appearance241 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance242 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn114 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("btype")
        Dim UltraGridColumn115 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("emp_name")
        Dim Appearance243 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance244 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn116 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("detail")
        Dim Appearance245 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance246 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings15 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "bonus", 5, True, "transferList", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, Nothing, -1, False)
        Dim Appearance247 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance248 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings16 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "total_bonus", 9, True, "transferList", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, Nothing, -1, False)
        Dim Appearance249 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance250 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand5 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("detail", 0)
        Dim UltraGridColumn117 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payment_date", -1, Nothing, 0, Infragistics.Win.UltraWinGrid.SortIndicator.Ascending, False)
        Dim UltraGridColumn118 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name")
        Dim UltraGridColumn119 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
        Dim UltraGridColumn120 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_price")
        Dim Appearance251 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance252 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn121 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ord_real_receiving")
        Dim Appearance253 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance254 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn122 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("item_real_receiving")
        Dim Appearance255 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance256 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn123 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("perc")
        Dim Appearance257 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance258 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn124 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("calc_real_receiving")
        Dim Appearance259 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance260 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings17 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "calc_real_receiving", 7, True, "detail", 1, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "calc_real_receiving", 7, True)
        Dim Appearance261 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance262 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings18 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "item_real_receiving", 5, True, "detail", 1, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "item_real_receiving", 5, True)
        Dim Appearance263 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance264 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings19 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "ord_real_receiving", 4, True, "detail", 1, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "ord_real_receiving", 4, True)
        Dim Appearance265 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance266 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings20 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "sale_price", 3, True, "detail", 1, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "sale_price", 3, True)
        Dim Appearance267 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance268 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance56 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance57 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance58 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance59 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance60 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataBand4 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("detail")
        Dim UltraDataColumn54 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payment_date")
        Dim UltraDataColumn55 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn56 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn57 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_price")
        Dim UltraDataColumn58 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ord_real_receiving")
        Dim UltraDataColumn59 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("item_real_receiving")
        Dim UltraDataColumn60 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("perc")
        Dim UltraDataColumn61 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("calc_real_receiving")
        Dim UltraDataColumn62 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payment_date")
        Dim UltraDataColumn63 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn64 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn65 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("real_receiving")
        Dim UltraDataColumn66 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("perc")
        Dim UltraDataColumn67 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("bonus")
        Dim UltraDataColumn68 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("btypeName")
        Dim UltraDataColumn69 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ord_real_receiving")
        Dim UltraDataColumn70 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("divided_count")
        Dim UltraDataColumn71 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("total_bonus")
        Dim UltraDataColumn72 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("position")
        Dim UltraDataColumn73 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("btype")
        Dim UltraDataColumn74 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("emp_name")
        Dim Appearance24 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance22 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance163 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance28 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance25 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance164 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance29 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance27 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance166 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance167 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance168 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance169 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance165 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance26 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance23 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.dsBeauty = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.dsConsultant = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.grdConsultant = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.pnlManager = New System.Windows.Forms.Panel()
        Me.grdManager = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsManager = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.pnlSaleManager = New System.Windows.Forms.Panel()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.txtManagerBonus = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel6 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtSB = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel8 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtSB_Perc = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel9 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtBeautyBonus = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel4 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtSC = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel7 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtSC_Perc = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel5 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtConsultantBonus = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.bwLoadItem = New System.ComponentModel.BackgroundWorker()
        Me.Panel1.SuspendLayout()
        CType(Me.dsBeauty, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsConsultant, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.grdConsultant, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlManager.SuspendLayout()
        CType(Me.grdManager, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsManager, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlSaleManager.SuspendLayout()
        Me.Panel3.SuspendLayout()
        CType(Me.txtManagerBonus, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtSB, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtSB_Perc, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtBeautyBonus, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtSC, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtSC_Perc, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtConsultantBonus, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.UltraLabel1)
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Name = "Panel1"
        '
        'UltraLabel1
        '
        resources.ApplyResources(Appearance1, "Appearance1")
        resources.ApplyResources(Appearance1.FontData, "Appearance1.FontData")
        Appearance1.ForceApplyResources = "FontData|"
        Me.UltraLabel1.Appearance = Appearance1
        resources.ApplyResources(Me.UltraLabel1, "UltraLabel1")
        Me.UltraLabel1.Name = "UltraLabel1"
        '
        'dsBeauty
        '
        UltraDataColumn3.DataType = GetType(Integer)
        UltraDataColumn4.DataType = GetType(Double)
        UltraDataColumn5.DataType = GetType(Integer)
        UltraDataBand1.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3, UltraDataColumn4, UltraDataColumn5})
        Me.dsBeauty.Band.ChildBands.AddRange(New Object() {UltraDataBand1})
        UltraDataColumn6.DataType = GetType(Date)
        UltraDataColumn9.DataType = GetType(Integer)
        UltraDataColumn10.DataType = GetType(Double)
        UltraDataColumn11.DataType = GetType(Integer)
        UltraDataColumn11.DefaultValue = 0
        UltraDataColumn13.DataType = GetType(Integer)
        UltraDataColumn14.DataType = GetType(Integer)
        UltraDataColumn15.DataType = GetType(Integer)
        Me.dsBeauty.Band.Columns.AddRange(New Object() {UltraDataColumn6, UltraDataColumn7, UltraDataColumn8, UltraDataColumn9, UltraDataColumn10, UltraDataColumn11, UltraDataColumn12, UltraDataColumn13, UltraDataColumn14, UltraDataColumn15})
        Me.dsBeauty.Band.Key = "transferList"
        '
        'dsConsultant
        '
        UltraDataColumn17.DataType = GetType(Integer)
        UltraDataColumn21.DataType = GetType(Boolean)
        UltraDataColumn22.DataType = GetType(Boolean)
        UltraDataBand2.Columns.AddRange(New Object() {UltraDataColumn16, UltraDataColumn17, UltraDataColumn18, UltraDataColumn19, UltraDataColumn20, UltraDataColumn21, UltraDataColumn22})
        UltraDataColumn25.DataType = GetType(Integer)
        UltraDataColumn26.DataType = GetType(Double)
        UltraDataColumn27.DataType = GetType(Integer)
        UltraDataColumn28.DataType = GetType(Double)
        UltraDataColumn29.DataType = GetType(Integer)
        UltraDataColumn30.DataType = GetType(Double)
        UltraDataColumn31.DataType = GetType(Integer)
        UltraDataColumn32.DataType = GetType(Boolean)
        UltraDataColumn33.DataType = GetType(Double)
        UltraDataColumn34.DataType = GetType(Integer)
        UltraDataColumn35.DataType = GetType(Integer)
        UltraDataColumn36.DataType = GetType(Double)
        UltraDataBand3.Columns.AddRange(New Object() {UltraDataColumn23, UltraDataColumn24, UltraDataColumn25, UltraDataColumn26, UltraDataColumn27, UltraDataColumn28, UltraDataColumn29, UltraDataColumn30, UltraDataColumn31, UltraDataColumn32, UltraDataColumn33, UltraDataColumn34, UltraDataColumn35, UltraDataColumn36})
        Me.dsConsultant.Band.ChildBands.AddRange(New Object() {UltraDataBand2, UltraDataBand3})
        UltraDataColumn37.DataType = GetType(Date)
        UltraDataColumn40.DataType = GetType(Integer)
        UltraDataColumn41.DataType = GetType(Integer)
        UltraDataColumn42.DataType = GetType(Boolean)
        UltraDataColumn43.DataType = GetType(Boolean)
        UltraDataColumn44.DataType = GetType(Integer)
        UltraDataColumn45.DataType = GetType(Double)
        UltraDataColumn46.DataType = GetType(Integer)
        UltraDataColumn47.DataType = GetType(Integer)
        UltraDataColumn47.DefaultValue = 0
        UltraDataColumn48.DataType = GetType(Integer)
        UltraDataColumn49.DataType = GetType(Integer)
        UltraDataColumn50.DataType = GetType(Integer)
        UltraDataColumn52.DataType = GetType(Integer)
        UltraDataColumn53.DataType = GetType(Integer)
        Me.dsConsultant.Band.Columns.AddRange(New Object() {UltraDataColumn37, UltraDataColumn38, UltraDataColumn39, UltraDataColumn40, UltraDataColumn41, UltraDataColumn42, UltraDataColumn43, UltraDataColumn44, UltraDataColumn45, UltraDataColumn46, UltraDataColumn47, UltraDataColumn48, UltraDataColumn49, UltraDataColumn50, UltraDataColumn51, UltraDataColumn52, UltraDataColumn53})
        Me.dsConsultant.Band.Key = "transferList"
        '
        'grdConsultant
        '
        Me.grdConsultant.DataSource = Me.dsConsultant
        Appearance124.BackColor = System.Drawing.Color.White
        Appearance124.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance124.BackGradientStyle = Infragistics.Win.GradientStyle.ForwardDiagonal
        resources.ApplyResources(Appearance124, "Appearance124")
        resources.ApplyResources(Appearance124.FontData, "Appearance124.FontData")
        Appearance124.ForceApplyResources = "FontData|"
        Me.grdConsultant.DisplayLayout.Appearance = Appearance124
        UltraGridColumn1.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn1.Header, "UltraGridColumn1.Header")
        UltraGridColumn1.Header.VisiblePosition = 0
        UltraGridColumn1.RowLayoutColumnInfo.OriginX = 0
        UltraGridColumn1.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn1.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn1.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn1.Width = 124
        UltraGridColumn1.ForceApplyResources = "Header"
        UltraGridColumn2.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn2.Header, "UltraGridColumn2.Header")
        UltraGridColumn2.Header.VisiblePosition = 1
        UltraGridColumn2.RowLayoutColumnInfo.OriginX = 2
        UltraGridColumn2.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn2.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn2.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn2.Width = 87
        UltraGridColumn2.ForceApplyResources = "Header"
        UltraGridColumn3.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn3.Header, "UltraGridColumn3.Header")
        UltraGridColumn3.Header.VisiblePosition = 2
        UltraGridColumn3.RowLayoutColumnInfo.OriginX = 4
        UltraGridColumn3.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn3.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn3.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn3.Width = 125
        UltraGridColumn3.ForceApplyResources = "Header"
        UltraGridColumn4.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance2, "Appearance2")
        resources.ApplyResources(Appearance2.FontData, "Appearance2.FontData")
        Appearance2.ForceApplyResources = "FontData|"
        UltraGridColumn4.CellAppearance = Appearance2
        resources.ApplyResources(UltraGridColumn4, "UltraGridColumn4")
        resources.ApplyResources(Appearance3, "Appearance3")
        resources.ApplyResources(Appearance3.FontData, "Appearance3.FontData")
        Appearance3.ForceApplyResources = "FontData|"
        UltraGridColumn4.Header.Appearance = Appearance3
        resources.ApplyResources(UltraGridColumn4.Header, "UltraGridColumn4.Header")
        UltraGridColumn4.Header.VisiblePosition = 11
        UltraGridColumn4.RowLayoutColumnInfo.OriginX = 6
        UltraGridColumn4.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn4.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(104, 0)
        UltraGridColumn4.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn4.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn4.ForceApplyResources = "|Header"
        UltraGridColumn5.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance4, "Appearance4")
        resources.ApplyResources(Appearance4.FontData, "Appearance4.FontData")
        Appearance4.ForceApplyResources = "FontData|"
        UltraGridColumn5.CellAppearance = Appearance4
        resources.ApplyResources(UltraGridColumn5, "UltraGridColumn5")
        resources.ApplyResources(Appearance5, "Appearance5")
        resources.ApplyResources(Appearance5.FontData, "Appearance5.FontData")
        Appearance5.ForceApplyResources = "FontData|"
        UltraGridColumn5.Header.Appearance = Appearance5
        resources.ApplyResources(UltraGridColumn5.Header, "UltraGridColumn5.Header")
        UltraGridColumn5.Header.VisiblePosition = 3
        UltraGridColumn5.RowLayoutColumnInfo.OriginX = 12
        UltraGridColumn5.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn5.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(108, 0)
        UltraGridColumn5.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn5.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn5.ForceApplyResources = "|Header"
        UltraGridColumn6.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance6, "Appearance6")
        resources.ApplyResources(Appearance6.FontData, "Appearance6.FontData")
        Appearance6.ForceApplyResources = "FontData|"
        UltraGridColumn6.CellAppearance = Appearance6
        resources.ApplyResources(Appearance7, "Appearance7")
        resources.ApplyResources(Appearance7.FontData, "Appearance7.FontData")
        Appearance7.ForceApplyResources = "FontData|"
        UltraGridColumn6.Header.Appearance = Appearance7
        resources.ApplyResources(UltraGridColumn6.Header, "UltraGridColumn6.Header")
        UltraGridColumn6.Header.VisiblePosition = 12
        UltraGridColumn6.RowLayoutColumnInfo.OriginX = 8
        UltraGridColumn6.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn6.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(45, 0)
        UltraGridColumn6.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn6.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn6.ForceApplyResources = "Header"
        UltraGridColumn7.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance8, "Appearance8")
        resources.ApplyResources(Appearance8.FontData, "Appearance8.FontData")
        Appearance8.ForceApplyResources = "FontData|"
        UltraGridColumn7.Header.Appearance = Appearance8
        resources.ApplyResources(UltraGridColumn7.Header, "UltraGridColumn7.Header")
        UltraGridColumn7.Header.VisiblePosition = 9
        UltraGridColumn7.RowLayoutColumnInfo.OriginX = 10
        UltraGridColumn7.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn7.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(45, 0)
        UltraGridColumn7.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn7.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn7.ForceApplyResources = "Header"
        UltraGridColumn8.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance9, "Appearance9")
        resources.ApplyResources(Appearance9.FontData, "Appearance9.FontData")
        Appearance9.ForceApplyResources = "FontData|"
        UltraGridColumn8.CellAppearance = Appearance9
        resources.ApplyResources(UltraGridColumn8, "UltraGridColumn8")
        resources.ApplyResources(Appearance10, "Appearance10")
        resources.ApplyResources(Appearance10.FontData, "Appearance10.FontData")
        Appearance10.ForceApplyResources = "FontData|"
        UltraGridColumn8.Header.Appearance = Appearance10
        resources.ApplyResources(UltraGridColumn8.Header, "UltraGridColumn8.Header")
        UltraGridColumn8.Header.VisiblePosition = 10
        UltraGridColumn8.RowLayoutColumnInfo.OriginX = 14
        UltraGridColumn8.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn8.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(101, 0)
        UltraGridColumn8.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn8.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn8.ForceApplyResources = "|Header"
        UltraGridColumn9.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance11, "Appearance11")
        resources.ApplyResources(Appearance11.FontData, "Appearance11.FontData")
        Appearance11.ForceApplyResources = "FontData|"
        UltraGridColumn9.CellAppearance = Appearance11
        resources.ApplyResources(UltraGridColumn9, "UltraGridColumn9")
        resources.ApplyResources(Appearance12, "Appearance12")
        resources.ApplyResources(Appearance12.FontData, "Appearance12.FontData")
        Appearance12.ForceApplyResources = "FontData|"
        UltraGridColumn9.Header.Appearance = Appearance12
        resources.ApplyResources(UltraGridColumn9.Header, "UltraGridColumn9.Header")
        UltraGridColumn9.Header.VisiblePosition = 7
        UltraGridColumn9.RowLayoutColumnInfo.OriginX = 16
        UltraGridColumn9.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn9.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(90, 0)
        UltraGridColumn9.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn9.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn9.Width = 54
        UltraGridColumn9.ForceApplyResources = "|Header"
        UltraGridColumn10.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance13, "Appearance13")
        resources.ApplyResources(Appearance13.FontData, "Appearance13.FontData")
        Appearance13.ForceApplyResources = "FontData|"
        UltraGridColumn10.CellAppearance = Appearance13
        resources.ApplyResources(UltraGridColumn10, "UltraGridColumn10")
        resources.ApplyResources(Appearance14, "Appearance14")
        resources.ApplyResources(Appearance14.FontData, "Appearance14.FontData")
        Appearance14.ForceApplyResources = "FontData|"
        UltraGridColumn10.Header.Appearance = Appearance14
        resources.ApplyResources(UltraGridColumn10.Header, "UltraGridColumn10.Header")
        UltraGridColumn10.Header.VisiblePosition = 5
        UltraGridColumn10.RowLayoutColumnInfo.OriginX = 18
        UltraGridColumn10.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn10.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(118, 0)
        UltraGridColumn10.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn10.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn10.Width = 100
        UltraGridColumn10.ForceApplyResources = "|Header"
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
        UltraGridColumn11.Header.VisiblePosition = 8
        UltraGridColumn11.RowLayoutColumnInfo.OriginX = 20
        UltraGridColumn11.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn11.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(113, 0)
        UltraGridColumn11.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn11.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn11.Width = 91
        UltraGridColumn11.ForceApplyResources = "|Header"
        UltraGridColumn12.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance17, "Appearance17")
        resources.ApplyResources(Appearance17.FontData, "Appearance17.FontData")
        Appearance17.ForceApplyResources = "FontData|"
        UltraGridColumn12.CellAppearance = Appearance17
        UltraGridColumn12.Formula = "#,##0"
        resources.ApplyResources(Appearance18, "Appearance18")
        resources.ApplyResources(Appearance18.FontData, "Appearance18.FontData")
        Appearance18.ForceApplyResources = "FontData|"
        UltraGridColumn12.Header.Appearance = Appearance18
        resources.ApplyResources(UltraGridColumn12.Header, "UltraGridColumn12.Header")
        UltraGridColumn12.Header.VisiblePosition = 15
        UltraGridColumn12.RowLayoutColumnInfo.OriginX = 22
        UltraGridColumn12.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn12.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(97, 0)
        UltraGridColumn12.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn12.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn12.ForceApplyResources = "Header"
        UltraGridColumn13.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance19, "Appearance19")
        resources.ApplyResources(Appearance19.FontData, "Appearance19.FontData")
        Appearance19.ForceApplyResources = "FontData|"
        UltraGridColumn13.CellAppearance = Appearance19
        resources.ApplyResources(UltraGridColumn13, "UltraGridColumn13")
        resources.ApplyResources(Appearance20, "Appearance20")
        resources.ApplyResources(Appearance20.FontData, "Appearance20.FontData")
        Appearance20.ForceApplyResources = "FontData|"
        UltraGridColumn13.Header.Appearance = Appearance20
        resources.ApplyResources(UltraGridColumn13.Header, "UltraGridColumn13.Header")
        UltraGridColumn13.Header.VisiblePosition = 4
        UltraGridColumn13.Hidden = True
        UltraGridColumn13.Width = 69
        UltraGridColumn13.ForceApplyResources = "|Header"
        UltraGridColumn14.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance21, "Appearance21")
        resources.ApplyResources(Appearance21.FontData, "Appearance21.FontData")
        Appearance21.ForceApplyResources = "FontData|"
        UltraGridColumn14.CellAppearance = Appearance21
        resources.ApplyResources(UltraGridColumn14, "UltraGridColumn14")
        resources.ApplyResources(Appearance30, "Appearance30")
        resources.ApplyResources(Appearance30.FontData, "Appearance30.FontData")
        Appearance30.ForceApplyResources = "FontData|"
        UltraGridColumn14.Header.Appearance = Appearance30
        resources.ApplyResources(UltraGridColumn14.Header, "UltraGridColumn14.Header")
        UltraGridColumn14.Header.VisiblePosition = 6
        UltraGridColumn14.Hidden = True
        UltraGridColumn14.RowLayoutColumnInfo.OriginX = 12
        UltraGridColumn14.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn14.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn14.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn14.ForceApplyResources = "|Header"
        UltraGridColumn15.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn15.Header, "UltraGridColumn15.Header")
        UltraGridColumn15.Header.VisiblePosition = 13
        UltraGridColumn15.RowLayoutColumnInfo.OriginX = 24
        UltraGridColumn15.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn15.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(73, 0)
        UltraGridColumn15.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn15.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn15.ForceApplyResources = "Header"
        UltraGridColumn16.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance31, "Appearance31")
        resources.ApplyResources(Appearance31.FontData, "Appearance31.FontData")
        Appearance31.ForceApplyResources = "FontData|"
        UltraGridColumn16.CellAppearance = Appearance31
        resources.ApplyResources(UltraGridColumn16, "UltraGridColumn16")
        resources.ApplyResources(Appearance32, "Appearance32")
        resources.ApplyResources(Appearance32.FontData, "Appearance32.FontData")
        Appearance32.ForceApplyResources = "FontData|"
        UltraGridColumn16.Header.Appearance = Appearance32
        resources.ApplyResources(UltraGridColumn16.Header, "UltraGridColumn16.Header")
        UltraGridColumn16.Header.VisiblePosition = 14
        UltraGridColumn16.RowLayoutColumnInfo.OriginX = 26
        UltraGridColumn16.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn16.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn16.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn16.ForceApplyResources = "|Header"
        UltraGridColumn17.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance33, "Appearance33")
        resources.ApplyResources(Appearance33.FontData, "Appearance33.FontData")
        Appearance33.ForceApplyResources = "FontData|"
        UltraGridColumn17.CellAppearance = Appearance33
        resources.ApplyResources(UltraGridColumn17, "UltraGridColumn17")
        resources.ApplyResources(Appearance34, "Appearance34")
        resources.ApplyResources(Appearance34.FontData, "Appearance34.FontData")
        Appearance34.ForceApplyResources = "FontData|"
        UltraGridColumn17.Header.Appearance = Appearance34
        resources.ApplyResources(UltraGridColumn17.Header, "UltraGridColumn17.Header")
        UltraGridColumn17.Header.VisiblePosition = 16
        UltraGridColumn17.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(76, 0)
        UltraGridColumn17.ForceApplyResources = "|Header"
        UltraGridColumn18.Header.VisiblePosition = 18
        UltraGridColumn19.Header.VisiblePosition = 17
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn1, UltraGridColumn2, UltraGridColumn3, UltraGridColumn4, UltraGridColumn5, UltraGridColumn6, UltraGridColumn7, UltraGridColumn8, UltraGridColumn9, UltraGridColumn10, UltraGridColumn11, UltraGridColumn12, UltraGridColumn13, UltraGridColumn14, UltraGridColumn15, UltraGridColumn16, UltraGridColumn17, UltraGridColumn18, UltraGridColumn19})
        UltraGridBand1.Header.Caption = resources.GetString("resource.Caption")
        UltraGridBand1.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        UltraGridBand1.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[True]
        UltraGridBand1.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
        UltraGridBand1.Override.SummaryDisplayArea = Infragistics.Win.UltraWinGrid.SummaryDisplayAreas.Bottom
        UltraGridBand1.RowLayoutStyle = Infragistics.Win.UltraWinGrid.RowLayoutStyle.ColumnLayout
        resources.ApplyResources(Appearance35, "Appearance35")
        resources.ApplyResources(Appearance35.FontData, "Appearance35.FontData")
        Appearance35.ForceApplyResources = "FontData|"
        SummarySettings1.Appearance = Appearance35
        SummarySettings1.DisplayFormat = "{0:#,##0}"
        resources.ApplyResources(Appearance36, "Appearance36")
        resources.ApplyResources(Appearance36.FontData, "Appearance36.FontData")
        Appearance36.ForceApplyResources = "FontData|"
        SummarySettings1.GroupBySummaryValueAppearance = Appearance36
        resources.ApplyResources(Appearance37, "Appearance37")
        resources.ApplyResources(Appearance37.FontData, "Appearance37.FontData")
        Appearance37.ForceApplyResources = "FontData|"
        SummarySettings2.Appearance = Appearance37
        SummarySettings2.DisplayFormat = "{0:#,##0}"
        resources.ApplyResources(Appearance38, "Appearance38")
        resources.ApplyResources(Appearance38.FontData, "Appearance38.FontData")
        Appearance38.ForceApplyResources = "FontData|"
        SummarySettings2.GroupBySummaryValueAppearance = Appearance38
        resources.ApplyResources(Appearance39, "Appearance39")
        resources.ApplyResources(Appearance39.FontData, "Appearance39.FontData")
        Appearance39.ForceApplyResources = "FontData|"
        SummarySettings3.Appearance = Appearance39
        SummarySettings3.DisplayFormat = "{0:#,##0}"
        resources.ApplyResources(Appearance40, "Appearance40")
        resources.ApplyResources(Appearance40.FontData, "Appearance40.FontData")
        Appearance40.ForceApplyResources = "FontData|"
        SummarySettings3.GroupBySummaryValueAppearance = Appearance40
        resources.ApplyResources(Appearance41, "Appearance41")
        resources.ApplyResources(Appearance41.FontData, "Appearance41.FontData")
        Appearance41.ForceApplyResources = "FontData|"
        SummarySettings4.Appearance = Appearance41
        SummarySettings4.DisplayFormat = "{0:#,##0}"
        resources.ApplyResources(Appearance42, "Appearance42")
        resources.ApplyResources(Appearance42.FontData, "Appearance42.FontData")
        Appearance42.ForceApplyResources = "FontData|"
        SummarySettings4.GroupBySummaryValueAppearance = Appearance42
        resources.ApplyResources(Appearance43, "Appearance43")
        resources.ApplyResources(Appearance43.FontData, "Appearance43.FontData")
        Appearance43.ForceApplyResources = "FontData|"
        SummarySettings5.Appearance = Appearance43
        SummarySettings5.DisplayFormat = "{0:#,##0}"
        resources.ApplyResources(Appearance44, "Appearance44")
        resources.ApplyResources(Appearance44.FontData, "Appearance44.FontData")
        Appearance44.ForceApplyResources = "FontData|"
        SummarySettings5.GroupBySummaryValueAppearance = Appearance44
        resources.ApplyResources(Appearance45, "Appearance45")
        resources.ApplyResources(Appearance45.FontData, "Appearance45.FontData")
        Appearance45.ForceApplyResources = "FontData|"
        SummarySettings6.Appearance = Appearance45
        SummarySettings6.DisplayFormat = "{0:#,##0}"
        resources.ApplyResources(Appearance46, "Appearance46")
        resources.ApplyResources(Appearance46.FontData, "Appearance46.FontData")
        Appearance46.ForceApplyResources = "FontData|"
        SummarySettings6.GroupBySummaryValueAppearance = Appearance46
        resources.ApplyResources(Appearance47, "Appearance47")
        resources.ApplyResources(Appearance47.FontData, "Appearance47.FontData")
        Appearance47.ForceApplyResources = "FontData|"
        SummarySettings7.Appearance = Appearance47
        SummarySettings7.DisplayFormat = "{0:#,##0}"
        resources.ApplyResources(Appearance48, "Appearance48")
        resources.ApplyResources(Appearance48.FontData, "Appearance48.FontData")
        Appearance48.ForceApplyResources = "FontData|"
        SummarySettings7.GroupBySummaryValueAppearance = Appearance48
        resources.ApplyResources(Appearance227, "Appearance227")
        Appearance227.ForceApplyResources = ""
        SummarySettings8.Appearance = Appearance227
        SummarySettings8.DisplayFormat = "{0:#,##0}"
        resources.ApplyResources(Appearance228, "Appearance228")
        Appearance228.ForceApplyResources = ""
        SummarySettings8.GroupBySummaryValueAppearance = Appearance228
        UltraGridBand1.Summaries.AddRange(New Infragistics.Win.UltraWinGrid.SummarySettings() {SummarySettings1, SummarySettings2, SummarySettings3, SummarySettings4, SummarySettings5, SummarySettings6, SummarySettings7, SummarySettings8})
        resources.ApplyResources(UltraGridBand1, "UltraGridBand1")
        UltraGridColumn20.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn20.Header, "UltraGridColumn20.Header")
        UltraGridColumn20.Header.VisiblePosition = 1
        UltraGridColumn20.ForceApplyResources = "Header"
        UltraGridColumn21.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance49, "Appearance49")
        resources.ApplyResources(Appearance49.FontData, "Appearance49.FontData")
        Appearance49.ForceApplyResources = "FontData|"
        UltraGridColumn21.CellAppearance = Appearance49
        resources.ApplyResources(UltraGridColumn21, "UltraGridColumn21")
        resources.ApplyResources(Appearance50, "Appearance50")
        resources.ApplyResources(Appearance50.FontData, "Appearance50.FontData")
        Appearance50.ForceApplyResources = "FontData|"
        UltraGridColumn21.Header.Appearance = Appearance50
        resources.ApplyResources(UltraGridColumn21.Header, "UltraGridColumn21.Header")
        UltraGridColumn21.Header.VisiblePosition = 2
        UltraGridColumn21.Width = 100
        UltraGridColumn21.ForceApplyResources = "|Header"
        UltraGridColumn22.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn22.Header, "UltraGridColumn22.Header")
        UltraGridColumn22.Header.VisiblePosition = 0
        UltraGridColumn22.ForceApplyResources = "Header"
        UltraGridColumn23.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn23.Header, "UltraGridColumn23.Header")
        UltraGridColumn23.Header.VisiblePosition = 3
        UltraGridColumn23.ForceApplyResources = "Header"
        UltraGridColumn24.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn24.Header, "UltraGridColumn24.Header")
        UltraGridColumn24.Header.VisiblePosition = 4
        UltraGridColumn24.ForceApplyResources = "Header"
        UltraGridColumn25.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance51, "Appearance51")
        resources.ApplyResources(Appearance51.FontData, "Appearance51.FontData")
        Appearance51.ForceApplyResources = "FontData|"
        UltraGridColumn25.Header.Appearance = Appearance51
        resources.ApplyResources(UltraGridColumn25.Header, "UltraGridColumn25.Header")
        UltraGridColumn25.Header.VisiblePosition = 5
        UltraGridColumn25.ForceApplyResources = "Header"
        UltraGridColumn26.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance52, "Appearance52")
        resources.ApplyResources(Appearance52.FontData, "Appearance52.FontData")
        Appearance52.ForceApplyResources = "FontData|"
        UltraGridColumn26.CellAppearance = Appearance52
        resources.ApplyResources(Appearance53, "Appearance53")
        resources.ApplyResources(Appearance53.FontData, "Appearance53.FontData")
        Appearance53.ForceApplyResources = "FontData|"
        UltraGridColumn26.Header.Appearance = Appearance53
        resources.ApplyResources(UltraGridColumn26.Header, "UltraGridColumn26.Header")
        UltraGridColumn26.Header.VisiblePosition = 6
        UltraGridColumn26.ForceApplyResources = "Header"
        UltraGridBand2.Columns.AddRange(New Object() {UltraGridColumn20, UltraGridColumn21, UltraGridColumn22, UltraGridColumn23, UltraGridColumn24, UltraGridColumn25, UltraGridColumn26})
        resources.ApplyResources(Appearance54, "Appearance54")
        resources.ApplyResources(Appearance54.FontData, "Appearance54.FontData")
        Appearance54.ForceApplyResources = "FontData|"
        SummarySettings9.Appearance = Appearance54
        SummarySettings9.DisplayFormat = "{0:#,##0}"
        resources.ApplyResources(Appearance61.FontData, "Appearance61.FontData")
        resources.ApplyResources(Appearance61, "Appearance61")
        Appearance61.ForceApplyResources = "FontData|"
        SummarySettings9.GroupBySummaryValueAppearance = Appearance61
        UltraGridBand2.Summaries.AddRange(New Infragistics.Win.UltraWinGrid.SummarySettings() {SummarySettings9})
        resources.ApplyResources(UltraGridBand2, "UltraGridBand2")
        UltraGridColumn27.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn27.Header, "UltraGridColumn27.Header")
        UltraGridColumn27.Header.VisiblePosition = 0
        UltraGridColumn27.Width = 105
        UltraGridColumn27.ForceApplyResources = "Header"
        UltraGridColumn28.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn28.Header, "UltraGridColumn28.Header")
        UltraGridColumn28.Header.VisiblePosition = 1
        UltraGridColumn28.Width = 202
        UltraGridColumn28.ForceApplyResources = "Header"
        UltraGridColumn29.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance62, "Appearance62")
        resources.ApplyResources(Appearance62.FontData, "Appearance62.FontData")
        Appearance62.ForceApplyResources = "FontData|"
        UltraGridColumn29.CellAppearance = Appearance62
        resources.ApplyResources(UltraGridColumn29, "UltraGridColumn29")
        resources.ApplyResources(Appearance63, "Appearance63")
        resources.ApplyResources(Appearance63.FontData, "Appearance63.FontData")
        Appearance63.ForceApplyResources = "FontData|"
        UltraGridColumn29.Header.Appearance = Appearance63
        resources.ApplyResources(UltraGridColumn29.Header, "UltraGridColumn29.Header")
        UltraGridColumn29.Header.VisiblePosition = 2
        UltraGridColumn29.Width = 113
        UltraGridColumn29.ForceApplyResources = "|Header"
        UltraGridColumn30.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance64, "Appearance64")
        resources.ApplyResources(Appearance64.FontData, "Appearance64.FontData")
        Appearance64.ForceApplyResources = "FontData|"
        UltraGridColumn30.CellAppearance = Appearance64
        resources.ApplyResources(UltraGridColumn30, "UltraGridColumn30")
        resources.ApplyResources(Appearance65, "Appearance65")
        resources.ApplyResources(Appearance65.FontData, "Appearance65.FontData")
        Appearance65.ForceApplyResources = "FontData|"
        UltraGridColumn30.Header.Appearance = Appearance65
        resources.ApplyResources(UltraGridColumn30.Header, "UltraGridColumn30.Header")
        UltraGridColumn30.Header.VisiblePosition = 3
        UltraGridColumn30.ForceApplyResources = "|Header"
        UltraGridColumn31.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance66, "Appearance66")
        resources.ApplyResources(Appearance66.FontData, "Appearance66.FontData")
        Appearance66.ForceApplyResources = "FontData|"
        UltraGridColumn31.CellAppearance = Appearance66
        resources.ApplyResources(UltraGridColumn31, "UltraGridColumn31")
        resources.ApplyResources(Appearance67, "Appearance67")
        resources.ApplyResources(Appearance67.FontData, "Appearance67.FontData")
        Appearance67.ForceApplyResources = "FontData|"
        UltraGridColumn31.Header.Appearance = Appearance67
        resources.ApplyResources(UltraGridColumn31.Header, "UltraGridColumn31.Header")
        UltraGridColumn31.Header.VisiblePosition = 4
        UltraGridColumn31.ForceApplyResources = "|Header"
        UltraGridColumn32.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance68, "Appearance68")
        resources.ApplyResources(Appearance68.FontData, "Appearance68.FontData")
        Appearance68.ForceApplyResources = "FontData|"
        UltraGridColumn32.CellAppearance = Appearance68
        resources.ApplyResources(UltraGridColumn32, "UltraGridColumn32")
        resources.ApplyResources(Appearance69, "Appearance69")
        resources.ApplyResources(Appearance69.FontData, "Appearance69.FontData")
        Appearance69.ForceApplyResources = "FontData|"
        UltraGridColumn32.Header.Appearance = Appearance69
        resources.ApplyResources(UltraGridColumn32.Header, "UltraGridColumn32.Header")
        UltraGridColumn32.Header.VisiblePosition = 5
        UltraGridColumn32.Width = 63
        UltraGridColumn32.ForceApplyResources = "|Header"
        UltraGridColumn33.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance70, "Appearance70")
        resources.ApplyResources(Appearance70.FontData, "Appearance70.FontData")
        Appearance70.ForceApplyResources = "FontData|"
        UltraGridColumn33.CellAppearance = Appearance70
        resources.ApplyResources(UltraGridColumn33, "UltraGridColumn33")
        resources.ApplyResources(Appearance71, "Appearance71")
        resources.ApplyResources(Appearance71.FontData, "Appearance71.FontData")
        Appearance71.ForceApplyResources = "FontData|"
        UltraGridColumn33.Header.Appearance = Appearance71
        resources.ApplyResources(UltraGridColumn33.Header, "UltraGridColumn33.Header")
        UltraGridColumn33.Header.VisiblePosition = 6
        UltraGridColumn33.Width = 118
        UltraGridColumn33.ForceApplyResources = "|Header"
        UltraGridColumn34.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance72, "Appearance72")
        resources.ApplyResources(Appearance72.FontData, "Appearance72.FontData")
        Appearance72.ForceApplyResources = "FontData|"
        UltraGridColumn34.CellAppearance = Appearance72
        resources.ApplyResources(UltraGridColumn34, "UltraGridColumn34")
        resources.ApplyResources(Appearance73, "Appearance73")
        resources.ApplyResources(Appearance73.FontData, "Appearance73.FontData")
        Appearance73.ForceApplyResources = "FontData|"
        UltraGridColumn34.Header.Appearance = Appearance73
        resources.ApplyResources(UltraGridColumn34.Header, "UltraGridColumn34.Header")
        UltraGridColumn34.Header.VisiblePosition = 7
        UltraGridColumn34.Width = 71
        UltraGridColumn34.ForceApplyResources = "|Header"
        UltraGridColumn35.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance74, "Appearance74")
        resources.ApplyResources(Appearance74.FontData, "Appearance74.FontData")
        Appearance74.ForceApplyResources = "FontData|"
        UltraGridColumn35.CellAppearance = Appearance74
        resources.ApplyResources(Appearance75, "Appearance75")
        resources.ApplyResources(Appearance75.FontData, "Appearance75.FontData")
        Appearance75.ForceApplyResources = "FontData|"
        UltraGridColumn35.Header.Appearance = Appearance75
        resources.ApplyResources(UltraGridColumn35.Header, "UltraGridColumn35.Header")
        UltraGridColumn35.Header.VisiblePosition = 8
        UltraGridColumn35.Width = 95
        UltraGridColumn35.ForceApplyResources = "Header"
        UltraGridColumn36.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance76, "Appearance76")
        resources.ApplyResources(Appearance76.FontData, "Appearance76.FontData")
        Appearance76.ForceApplyResources = "FontData|"
        UltraGridColumn36.Header.Appearance = Appearance76
        resources.ApplyResources(UltraGridColumn36.Header, "UltraGridColumn36.Header")
        UltraGridColumn36.Header.VisiblePosition = 11
        UltraGridColumn36.ForceApplyResources = "Header"
        UltraGridColumn37.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance77, "Appearance77")
        resources.ApplyResources(Appearance77.FontData, "Appearance77.FontData")
        Appearance77.ForceApplyResources = "FontData|"
        UltraGridColumn37.CellAppearance = Appearance77
        resources.ApplyResources(UltraGridColumn37, "UltraGridColumn37")
        resources.ApplyResources(Appearance78, "Appearance78")
        resources.ApplyResources(Appearance78.FontData, "Appearance78.FontData")
        Appearance78.ForceApplyResources = "FontData|"
        UltraGridColumn37.Header.Appearance = Appearance78
        resources.ApplyResources(UltraGridColumn37.Header, "UltraGridColumn37.Header")
        UltraGridColumn37.Header.VisiblePosition = 12
        UltraGridColumn37.ForceApplyResources = "|Header"
        UltraGridColumn38.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance79, "Appearance79")
        resources.ApplyResources(Appearance79.FontData, "Appearance79.FontData")
        Appearance79.ForceApplyResources = "FontData|"
        UltraGridColumn38.CellAppearance = Appearance79
        resources.ApplyResources(UltraGridColumn38, "UltraGridColumn38")
        resources.ApplyResources(Appearance80, "Appearance80")
        resources.ApplyResources(Appearance80.FontData, "Appearance80.FontData")
        Appearance80.ForceApplyResources = "FontData|"
        UltraGridColumn38.Header.Appearance = Appearance80
        resources.ApplyResources(UltraGridColumn38.Header, "UltraGridColumn38.Header")
        UltraGridColumn38.Header.VisiblePosition = 13
        UltraGridColumn38.ForceApplyResources = "|Header"
        UltraGridColumn61.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance81, "Appearance81")
        resources.ApplyResources(Appearance81.FontData, "Appearance81.FontData")
        Appearance81.ForceApplyResources = "FontData|"
        UltraGridColumn61.CellAppearance = Appearance81
        resources.ApplyResources(UltraGridColumn61, "UltraGridColumn61")
        resources.ApplyResources(Appearance82, "Appearance82")
        resources.ApplyResources(Appearance82.FontData, "Appearance82.FontData")
        Appearance82.ForceApplyResources = "FontData|"
        UltraGridColumn61.Header.Appearance = Appearance82
        resources.ApplyResources(UltraGridColumn61.Header, "UltraGridColumn61.Header")
        UltraGridColumn61.Header.VisiblePosition = 10
        UltraGridColumn61.ForceApplyResources = "|Header"
        UltraGridColumn62.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance83, "Appearance83")
        resources.ApplyResources(Appearance83.FontData, "Appearance83.FontData")
        Appearance83.ForceApplyResources = "FontData|"
        UltraGridColumn62.CellAppearance = Appearance83
        resources.ApplyResources(UltraGridColumn62, "UltraGridColumn62")
        resources.ApplyResources(Appearance84, "Appearance84")
        resources.ApplyResources(Appearance84.FontData, "Appearance84.FontData")
        Appearance84.ForceApplyResources = "FontData|"
        UltraGridColumn62.Header.Appearance = Appearance84
        resources.ApplyResources(UltraGridColumn62.Header, "UltraGridColumn62.Header")
        UltraGridColumn62.Header.VisiblePosition = 9
        UltraGridColumn62.Width = 81
        UltraGridColumn62.ForceApplyResources = "|Header"
        UltraGridBand3.Columns.AddRange(New Object() {UltraGridColumn27, UltraGridColumn28, UltraGridColumn29, UltraGridColumn30, UltraGridColumn31, UltraGridColumn32, UltraGridColumn33, UltraGridColumn34, UltraGridColumn35, UltraGridColumn36, UltraGridColumn37, UltraGridColumn38, UltraGridColumn61, UltraGridColumn62})
        UltraGridBand3.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        resources.ApplyResources(Appearance85, "Appearance85")
        resources.ApplyResources(Appearance85.FontData, "Appearance85.FontData")
        Appearance85.ForceApplyResources = "FontData|"
        SummarySettings10.Appearance = Appearance85
        SummarySettings10.DisplayFormat = "{0:#,##0}"
        resources.ApplyResources(Appearance86.FontData, "Appearance86.FontData")
        resources.ApplyResources(Appearance86, "Appearance86")
        Appearance86.ForceApplyResources = "FontData|"
        SummarySettings10.GroupBySummaryValueAppearance = Appearance86
        resources.ApplyResources(Appearance87, "Appearance87")
        resources.ApplyResources(Appearance87.FontData, "Appearance87.FontData")
        Appearance87.ForceApplyResources = "FontData|"
        SummarySettings11.Appearance = Appearance87
        SummarySettings11.DisplayFormat = "{0:#,##0}"
        resources.ApplyResources(Appearance88.FontData, "Appearance88.FontData")
        resources.ApplyResources(Appearance88, "Appearance88")
        Appearance88.ForceApplyResources = "FontData|"
        SummarySettings11.GroupBySummaryValueAppearance = Appearance88
        resources.ApplyResources(Appearance89, "Appearance89")
        resources.ApplyResources(Appearance89.FontData, "Appearance89.FontData")
        Appearance89.ForceApplyResources = "FontData|"
        SummarySettings12.Appearance = Appearance89
        SummarySettings12.DisplayFormat = "{0:#,##0}"
        resources.ApplyResources(Appearance90.FontData, "Appearance90.FontData")
        resources.ApplyResources(Appearance90, "Appearance90")
        Appearance90.ForceApplyResources = "FontData|"
        SummarySettings12.GroupBySummaryValueAppearance = Appearance90
        resources.ApplyResources(Appearance132, "Appearance132")
        resources.ApplyResources(Appearance132.FontData, "Appearance132.FontData")
        Appearance132.ForceApplyResources = "FontData|"
        SummarySettings13.Appearance = Appearance132
        SummarySettings13.DisplayFormat = "{0:#,##0}"
        resources.ApplyResources(Appearance133.FontData, "Appearance133.FontData")
        resources.ApplyResources(Appearance133, "Appearance133")
        Appearance133.ForceApplyResources = "FontData|"
        SummarySettings13.GroupBySummaryValueAppearance = Appearance133
        resources.ApplyResources(Appearance134, "Appearance134")
        resources.ApplyResources(Appearance134.FontData, "Appearance134.FontData")
        Appearance134.ForceApplyResources = "FontData|"
        SummarySettings14.Appearance = Appearance134
        SummarySettings14.DisplayFormat = "{0:#,##0}"
        resources.ApplyResources(Appearance135.FontData, "Appearance135.FontData")
        resources.ApplyResources(Appearance135, "Appearance135")
        Appearance135.ForceApplyResources = "FontData|"
        SummarySettings14.GroupBySummaryValueAppearance = Appearance135
        UltraGridBand3.Summaries.AddRange(New Infragistics.Win.UltraWinGrid.SummarySettings() {SummarySettings10, SummarySettings11, SummarySettings12, SummarySettings13, SummarySettings14})
        resources.ApplyResources(UltraGridBand3, "UltraGridBand3")
        Me.grdConsultant.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Me.grdConsultant.DisplayLayout.BandsSerializer.Add(UltraGridBand2)
        Me.grdConsultant.DisplayLayout.BandsSerializer.Add(UltraGridBand3)
        Me.grdConsultant.DisplayLayout.InterBandSpacing = 10
        Appearance143.BackColor = System.Drawing.Color.Transparent
        resources.ApplyResources(Appearance143.FontData, "Appearance143.FontData")
        resources.ApplyResources(Appearance143, "Appearance143")
        Appearance143.ForceApplyResources = "FontData|"
        Me.grdConsultant.DisplayLayout.Override.CardAreaAppearance = Appearance143
        Appearance144.BackColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance144.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Appearance144.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance144.ForeColor = System.Drawing.Color.Black
        resources.ApplyResources(Appearance144, "Appearance144")
        Appearance144.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        resources.ApplyResources(Appearance144.FontData, "Appearance144.FontData")
        Appearance144.ForceApplyResources = "FontData|"
        Me.grdConsultant.DisplayLayout.Override.HeaderAppearance = Appearance144
        Appearance145.BorderColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        resources.ApplyResources(Appearance145.FontData, "Appearance145.FontData")
        resources.ApplyResources(Appearance145, "Appearance145")
        Appearance145.ForceApplyResources = "FontData|"
        Me.grdConsultant.DisplayLayout.Override.RowAppearance = Appearance145
        Appearance146.BackColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance146.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Appearance146.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance146.FontData, "Appearance146.FontData")
        resources.ApplyResources(Appearance146, "Appearance146")
        Appearance146.ForceApplyResources = "FontData|"
        Me.grdConsultant.DisplayLayout.Override.RowSelectorAppearance = Appearance146
        Me.grdConsultant.DisplayLayout.Override.RowSelectorWidth = 12
        Me.grdConsultant.DisplayLayout.Override.RowSpacingBefore = 2
        Appearance147.BackColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Appearance147.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance147.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance147.ForeColor = System.Drawing.Color.Black
        resources.ApplyResources(Appearance147.FontData, "Appearance147.FontData")
        resources.ApplyResources(Appearance147, "Appearance147")
        Appearance147.ForceApplyResources = "FontData|"
        Me.grdConsultant.DisplayLayout.Override.SelectedRowAppearance = Appearance147
        Me.grdConsultant.DisplayLayout.RowConnectorColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Me.grdConsultant.DisplayLayout.RowConnectorStyle = Infragistics.Win.UltraWinGrid.RowConnectorStyle.Solid
        resources.ApplyResources(Me.grdConsultant, "grdConsultant")
        Me.grdConsultant.Name = "grdConsultant"
        '
        'pnlManager
        '
        Me.pnlManager.Controls.Add(Me.grdManager)
        Me.pnlManager.Controls.Add(Me.pnlSaleManager)
        resources.ApplyResources(Me.pnlManager, "pnlManager")
        Me.pnlManager.Name = "pnlManager"
        '
        'grdManager
        '
        Me.grdManager.DataSource = Me.dsManager
        Appearance55.BackColor = System.Drawing.Color.White
        Appearance55.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance55.BackGradientStyle = Infragistics.Win.GradientStyle.ForwardDiagonal
        resources.ApplyResources(Appearance55.FontData, "Appearance55.FontData")
        resources.ApplyResources(Appearance55, "Appearance55")
        Appearance55.ForceApplyResources = "FontData|"
        Me.grdManager.DisplayLayout.Appearance = Appearance55
        UltraGridColumn103.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn103.Header, "UltraGridColumn103.Header")
        UltraGridColumn103.Header.VisiblePosition = 0
        UltraGridColumn103.RowLayoutColumnInfo.OriginX = 2
        UltraGridColumn103.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn103.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn103.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn103.Width = 124
        UltraGridColumn103.ForceApplyResources = "Header"
        UltraGridColumn104.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn104.Header, "UltraGridColumn104.Header")
        UltraGridColumn104.Header.VisiblePosition = 1
        UltraGridColumn104.Hidden = True
        UltraGridColumn104.RowLayoutColumnInfo.OriginX = 4
        UltraGridColumn104.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn104.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn104.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn104.Width = 87
        UltraGridColumn104.ForceApplyResources = "Header"
        UltraGridColumn105.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn105.Header, "UltraGridColumn105.Header")
        UltraGridColumn105.Header.VisiblePosition = 2
        UltraGridColumn105.Hidden = True
        UltraGridColumn105.RowLayoutColumnInfo.OriginX = 6
        UltraGridColumn105.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn105.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn105.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn105.Width = 125
        UltraGridColumn105.ForceApplyResources = "Header"
        UltraGridColumn106.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance229, "Appearance229")
        Appearance229.ForceApplyResources = ""
        UltraGridColumn106.CellAppearance = Appearance229
        resources.ApplyResources(UltraGridColumn106, "UltraGridColumn106")
        resources.ApplyResources(Appearance230, "Appearance230")
        Appearance230.ForceApplyResources = ""
        UltraGridColumn106.Header.Appearance = Appearance230
        resources.ApplyResources(UltraGridColumn106.Header, "UltraGridColumn106.Header")
        UltraGridColumn106.Header.VisiblePosition = 6
        UltraGridColumn106.Hidden = True
        UltraGridColumn106.RowLayoutColumnInfo.OriginX = 14
        UltraGridColumn106.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn106.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn106.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn106.Width = 100
        UltraGridColumn106.ForceApplyResources = "|Header"
        UltraGridColumn107.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance231, "Appearance231")
        Appearance231.ForceApplyResources = ""
        UltraGridColumn107.CellAppearance = Appearance231
        resources.ApplyResources(UltraGridColumn107, "UltraGridColumn107")
        resources.ApplyResources(Appearance232, "Appearance232")
        Appearance232.ForceApplyResources = ""
        UltraGridColumn107.Header.Appearance = Appearance232
        resources.ApplyResources(UltraGridColumn107.Header, "UltraGridColumn107.Header")
        UltraGridColumn107.Header.VisiblePosition = 8
        UltraGridColumn107.Hidden = True
        UltraGridColumn107.RowLayoutColumnInfo.OriginX = 18
        UltraGridColumn107.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn107.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn107.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn107.Width = 54
        UltraGridColumn107.ForceApplyResources = "|Header"
        UltraGridColumn108.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance233, "Appearance233")
        Appearance233.ForceApplyResources = ""
        UltraGridColumn108.CellAppearance = Appearance233
        resources.ApplyResources(UltraGridColumn108, "UltraGridColumn108")
        resources.ApplyResources(Appearance234, "Appearance234")
        Appearance234.ForceApplyResources = ""
        UltraGridColumn108.Header.Appearance = Appearance234
        resources.ApplyResources(UltraGridColumn108.Header, "UltraGridColumn108.Header")
        UltraGridColumn108.Header.VisiblePosition = 9
        UltraGridColumn108.RowLayoutColumnInfo.OriginX = 20
        UltraGridColumn108.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn108.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(93, 0)
        UltraGridColumn108.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn108.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn108.Width = 91
        UltraGridColumn108.ForceApplyResources = "|Header"
        UltraGridColumn109.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn109.Header, "UltraGridColumn109.Header")
        UltraGridColumn109.Header.VisiblePosition = 5
        UltraGridColumn109.Hidden = True
        UltraGridColumn109.RowLayoutColumnInfo.OriginX = 12
        UltraGridColumn109.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn109.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn109.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn109.Width = 61
        UltraGridColumn109.ForceApplyResources = "Header"
        UltraGridColumn110.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance235, "Appearance235")
        Appearance235.ForceApplyResources = ""
        UltraGridColumn110.CellAppearance = Appearance235
        resources.ApplyResources(UltraGridColumn110, "UltraGridColumn110")
        resources.ApplyResources(Appearance236, "Appearance236")
        Appearance236.ForceApplyResources = ""
        UltraGridColumn110.Header.Appearance = Appearance236
        resources.ApplyResources(UltraGridColumn110.Header, "UltraGridColumn110.Header")
        UltraGridColumn110.Header.VisiblePosition = 3
        UltraGridColumn110.Hidden = True
        UltraGridColumn110.RowLayoutColumnInfo.OriginX = 8
        UltraGridColumn110.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn110.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn110.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn110.ForceApplyResources = "|Header"
        UltraGridColumn111.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance237, "Appearance237")
        Appearance237.ForceApplyResources = ""
        UltraGridColumn111.CellAppearance = Appearance237
        resources.ApplyResources(Appearance238, "Appearance238")
        Appearance238.ForceApplyResources = ""
        UltraGridColumn111.Header.Appearance = Appearance238
        resources.ApplyResources(UltraGridColumn111.Header, "UltraGridColumn111.Header")
        UltraGridColumn111.Header.VisiblePosition = 4
        UltraGridColumn111.Hidden = True
        UltraGridColumn111.RowLayoutColumnInfo.OriginX = 10
        UltraGridColumn111.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn111.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn111.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn111.Width = 69
        UltraGridColumn111.ForceApplyResources = "Header"
        UltraGridColumn112.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance239, "Appearance239")
        Appearance239.ForceApplyResources = ""
        UltraGridColumn112.CellAppearance = Appearance239
        resources.ApplyResources(UltraGridColumn112, "UltraGridColumn112")
        resources.ApplyResources(Appearance240, "Appearance240")
        Appearance240.ForceApplyResources = ""
        UltraGridColumn112.Header.Appearance = Appearance240
        resources.ApplyResources(UltraGridColumn112.Header, "UltraGridColumn112.Header")
        UltraGridColumn112.Header.VisiblePosition = 7
        UltraGridColumn112.RowLayoutColumnInfo.OriginX = 16
        UltraGridColumn112.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn112.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn112.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn112.ForceApplyResources = "|Header"
        UltraGridColumn113.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance241, "Appearance241")
        Appearance241.ForceApplyResources = ""
        UltraGridColumn113.CellAppearance = Appearance241
        resources.ApplyResources(Appearance242, "Appearance242")
        Appearance242.ForceApplyResources = ""
        UltraGridColumn113.Header.Appearance = Appearance242
        resources.ApplyResources(UltraGridColumn113.Header, "UltraGridColumn113.Header")
        UltraGridColumn113.Header.VisiblePosition = 10
        UltraGridColumn113.RowLayoutColumnInfo.OriginX = 0
        UltraGridColumn113.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn113.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(85, 0)
        UltraGridColumn113.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn113.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn113.ForceApplyResources = "Header"
        UltraGridColumn114.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn114.Header.VisiblePosition = 11
        UltraGridColumn114.Hidden = True
        UltraGridColumn115.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance243, "Appearance243")
        Appearance243.ForceApplyResources = ""
        UltraGridColumn115.CellAppearance = Appearance243
        resources.ApplyResources(Appearance244, "Appearance244")
        Appearance244.ForceApplyResources = ""
        UltraGridColumn115.Header.Appearance = Appearance244
        resources.ApplyResources(UltraGridColumn115.Header, "UltraGridColumn115.Header")
        UltraGridColumn115.Header.VisiblePosition = 12
        UltraGridColumn115.ForceApplyResources = "Header"
        UltraGridColumn116.Header.VisiblePosition = 13
        UltraGridBand4.Columns.AddRange(New Object() {UltraGridColumn103, UltraGridColumn104, UltraGridColumn105, UltraGridColumn106, UltraGridColumn107, UltraGridColumn108, UltraGridColumn109, UltraGridColumn110, UltraGridColumn111, UltraGridColumn112, UltraGridColumn113, UltraGridColumn114, UltraGridColumn115, UltraGridColumn116})
        UltraGridBand4.Header.Caption = resources.GetString("resource.Caption1")
        resources.ApplyResources(Appearance245.FontData, "Appearance245.FontData")
        Appearance245.ForceApplyResources = "FontData"
        UltraGridBand4.Override.CellAppearance = Appearance245
        UltraGridBand4.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        resources.ApplyResources(Appearance246.FontData, "Appearance246.FontData")
        Appearance246.ForceApplyResources = "FontData"
        UltraGridBand4.Override.HeaderAppearance = Appearance246
        UltraGridBand4.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[True]
        UltraGridBand4.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
        UltraGridBand4.Override.SummaryDisplayArea = Infragistics.Win.UltraWinGrid.SummaryDisplayAreas.Bottom
        UltraGridBand4.RowLayoutStyle = Infragistics.Win.UltraWinGrid.RowLayoutStyle.ColumnLayout
        resources.ApplyResources(Appearance247, "Appearance247")
        Appearance247.ForceApplyResources = ""
        SummarySettings15.Appearance = Appearance247
        SummarySettings15.DisplayFormat = "{0:#,##0}"
        SummarySettings15.GroupBySummaryValueAppearance = Appearance248
        resources.ApplyResources(Appearance249, "Appearance249")
        Appearance249.ForceApplyResources = ""
        SummarySettings16.Appearance = Appearance249
        SummarySettings16.DisplayFormat = "{0:#,##0}"
        SummarySettings16.GroupBySummaryValueAppearance = Appearance250
        UltraGridBand4.Summaries.AddRange(New Infragistics.Win.UltraWinGrid.SummarySettings() {SummarySettings15, SummarySettings16})
        resources.ApplyResources(UltraGridBand4, "UltraGridBand4")
        UltraGridColumn117.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn117.Header, "UltraGridColumn117.Header")
        UltraGridColumn117.Header.VisiblePosition = 0
        UltraGridColumn117.ForceApplyResources = "Header"
        UltraGridColumn118.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn118.Header, "UltraGridColumn118.Header")
        UltraGridColumn118.Header.VisiblePosition = 1
        UltraGridColumn118.ForceApplyResources = "Header"
        UltraGridColumn119.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn119.Header, "UltraGridColumn119.Header")
        UltraGridColumn119.Header.VisiblePosition = 2
        UltraGridColumn119.ForceApplyResources = "Header"
        UltraGridColumn120.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance251, "Appearance251")
        Appearance251.ForceApplyResources = ""
        UltraGridColumn120.CellAppearance = Appearance251
        resources.ApplyResources(UltraGridColumn120, "UltraGridColumn120")
        resources.ApplyResources(Appearance252, "Appearance252")
        Appearance252.ForceApplyResources = ""
        UltraGridColumn120.Header.Appearance = Appearance252
        resources.ApplyResources(UltraGridColumn120.Header, "UltraGridColumn120.Header")
        UltraGridColumn120.Header.VisiblePosition = 4
        UltraGridColumn120.ForceApplyResources = "|Header"
        UltraGridColumn121.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance253, "Appearance253")
        Appearance253.ForceApplyResources = ""
        UltraGridColumn121.CellAppearance = Appearance253
        resources.ApplyResources(UltraGridColumn121, "UltraGridColumn121")
        resources.ApplyResources(Appearance254, "Appearance254")
        Appearance254.ForceApplyResources = ""
        UltraGridColumn121.Header.Appearance = Appearance254
        resources.ApplyResources(UltraGridColumn121.Header, "UltraGridColumn121.Header")
        UltraGridColumn121.Header.VisiblePosition = 3
        UltraGridColumn121.ForceApplyResources = "|Header"
        UltraGridColumn122.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance255, "Appearance255")
        Appearance255.ForceApplyResources = ""
        UltraGridColumn122.CellAppearance = Appearance255
        resources.ApplyResources(UltraGridColumn122, "UltraGridColumn122")
        resources.ApplyResources(Appearance256, "Appearance256")
        Appearance256.ForceApplyResources = ""
        UltraGridColumn122.Header.Appearance = Appearance256
        resources.ApplyResources(UltraGridColumn122.Header, "UltraGridColumn122.Header")
        UltraGridColumn122.Header.VisiblePosition = 5
        UltraGridColumn122.ForceApplyResources = "|Header"
        UltraGridColumn123.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance257, "Appearance257")
        Appearance257.ForceApplyResources = ""
        UltraGridColumn123.CellAppearance = Appearance257
        resources.ApplyResources(UltraGridColumn123, "UltraGridColumn123")
        resources.ApplyResources(Appearance258, "Appearance258")
        Appearance258.ForceApplyResources = ""
        UltraGridColumn123.Header.Appearance = Appearance258
        resources.ApplyResources(UltraGridColumn123.Header, "UltraGridColumn123.Header")
        UltraGridColumn123.Header.VisiblePosition = 6
        UltraGridColumn123.ForceApplyResources = "|Header"
        UltraGridColumn124.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance259, "Appearance259")
        Appearance259.ForceApplyResources = ""
        UltraGridColumn124.CellAppearance = Appearance259
        resources.ApplyResources(UltraGridColumn124, "UltraGridColumn124")
        resources.ApplyResources(Appearance260, "Appearance260")
        Appearance260.ForceApplyResources = ""
        UltraGridColumn124.Header.Appearance = Appearance260
        resources.ApplyResources(UltraGridColumn124.Header, "UltraGridColumn124.Header")
        UltraGridColumn124.Header.VisiblePosition = 7
        UltraGridColumn124.ForceApplyResources = "|Header"
        UltraGridBand5.Columns.AddRange(New Object() {UltraGridColumn117, UltraGridColumn118, UltraGridColumn119, UltraGridColumn120, UltraGridColumn121, UltraGridColumn122, UltraGridColumn123, UltraGridColumn124})
        UltraGridBand5.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        resources.ApplyResources(Appearance261, "Appearance261")
        Appearance261.ForceApplyResources = ""
        SummarySettings17.Appearance = Appearance261
        SummarySettings17.DisplayFormat = "{0:#,##0}"
        SummarySettings17.GroupBySummaryValueAppearance = Appearance262
        resources.ApplyResources(Appearance263, "Appearance263")
        Appearance263.ForceApplyResources = ""
        SummarySettings18.Appearance = Appearance263
        SummarySettings18.DisplayFormat = "{0:#,##0}"
        SummarySettings18.GroupBySummaryValueAppearance = Appearance264
        resources.ApplyResources(Appearance265, "Appearance265")
        Appearance265.ForceApplyResources = ""
        SummarySettings19.Appearance = Appearance265
        SummarySettings19.DisplayFormat = "{0:#,##0}"
        SummarySettings19.GroupBySummaryValueAppearance = Appearance266
        resources.ApplyResources(Appearance267, "Appearance267")
        Appearance267.ForceApplyResources = ""
        SummarySettings20.Appearance = Appearance267
        SummarySettings20.DisplayFormat = "{0:#,##0}"
        SummarySettings20.GroupBySummaryValueAppearance = Appearance268
        UltraGridBand5.Summaries.AddRange(New Infragistics.Win.UltraWinGrid.SummarySettings() {SummarySettings17, SummarySettings18, SummarySettings19, SummarySettings20})
        resources.ApplyResources(UltraGridBand5, "UltraGridBand5")
        Me.grdManager.DisplayLayout.BandsSerializer.Add(UltraGridBand4)
        Me.grdManager.DisplayLayout.BandsSerializer.Add(UltraGridBand5)
        Me.grdManager.DisplayLayout.InterBandSpacing = 10
        Me.grdManager.DisplayLayout.MaxColScrollRegions = 1
        Me.grdManager.DisplayLayout.MaxRowScrollRegions = 1
        Appearance56.BackColor = System.Drawing.Color.Transparent
        resources.ApplyResources(Appearance56.FontData, "Appearance56.FontData")
        resources.ApplyResources(Appearance56, "Appearance56")
        Appearance56.ForceApplyResources = "FontData|"
        Me.grdManager.DisplayLayout.Override.CardAreaAppearance = Appearance56
        Me.grdManager.DisplayLayout.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.EditAndSelectText
        Appearance57.BackColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance57.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Appearance57.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance57.ForeColor = System.Drawing.Color.Black
        resources.ApplyResources(Appearance57, "Appearance57")
        Appearance57.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        resources.ApplyResources(Appearance57.FontData, "Appearance57.FontData")
        Appearance57.ForceApplyResources = "FontData|"
        Me.grdManager.DisplayLayout.Override.HeaderAppearance = Appearance57
        Me.grdManager.DisplayLayout.Override.HeaderClickAction = Infragistics.Win.UltraWinGrid.HeaderClickAction.SortMulti
        Appearance58.BorderColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        resources.ApplyResources(Appearance58.FontData, "Appearance58.FontData")
        resources.ApplyResources(Appearance58, "Appearance58")
        Appearance58.ForceApplyResources = "FontData|"
        Me.grdManager.DisplayLayout.Override.RowAppearance = Appearance58
        Appearance59.BackColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance59.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Appearance59.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance59.FontData, "Appearance59.FontData")
        resources.ApplyResources(Appearance59, "Appearance59")
        Appearance59.ForceApplyResources = "FontData|"
        Me.grdManager.DisplayLayout.Override.RowSelectorAppearance = Appearance59
        Me.grdManager.DisplayLayout.Override.RowSelectorWidth = 12
        Me.grdManager.DisplayLayout.Override.RowSpacingBefore = 2
        Appearance60.BackColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Appearance60.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance60.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance60.ForeColor = System.Drawing.Color.Black
        resources.ApplyResources(Appearance60.FontData, "Appearance60.FontData")
        resources.ApplyResources(Appearance60, "Appearance60")
        Appearance60.ForceApplyResources = "FontData|"
        Me.grdManager.DisplayLayout.Override.SelectedRowAppearance = Appearance60
        Me.grdManager.DisplayLayout.RowConnectorColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Me.grdManager.DisplayLayout.RowConnectorStyle = Infragistics.Win.UltraWinGrid.RowConnectorStyle.Solid
        Me.grdManager.DisplayLayout.ScrollBounds = Infragistics.Win.UltraWinGrid.ScrollBounds.ScrollToFill
        Me.grdManager.DisplayLayout.ScrollStyle = Infragistics.Win.UltraWinGrid.ScrollStyle.Immediate
        Me.grdManager.DisplayLayout.ViewStyleBand = Infragistics.Win.UltraWinGrid.ViewStyleBand.OutlookGroupBy
        resources.ApplyResources(Me.grdManager, "grdManager")
        Me.grdManager.Name = "grdManager"
        '
        'dsManager
        '
        UltraDataColumn57.DataType = GetType(Integer)
        UltraDataColumn58.DataType = GetType(Integer)
        UltraDataColumn59.DataType = GetType(Integer)
        UltraDataColumn60.DefaultValue = "0"
        UltraDataColumn61.DataType = GetType(Integer)
        UltraDataBand4.Columns.AddRange(New Object() {UltraDataColumn54, UltraDataColumn55, UltraDataColumn56, UltraDataColumn57, UltraDataColumn58, UltraDataColumn59, UltraDataColumn60, UltraDataColumn61})
        Me.dsManager.Band.ChildBands.AddRange(New Object() {UltraDataBand4})
        UltraDataColumn62.DataType = GetType(Date)
        UltraDataColumn65.DataType = GetType(Integer)
        UltraDataColumn66.DataType = GetType(Double)
        UltraDataColumn67.DataType = GetType(Integer)
        UltraDataColumn67.DefaultValue = 0
        UltraDataColumn69.DataType = GetType(Integer)
        UltraDataColumn70.DataType = GetType(Integer)
        UltraDataColumn71.DataType = GetType(Integer)
        Me.dsManager.Band.Columns.AddRange(New Object() {UltraDataColumn62, UltraDataColumn63, UltraDataColumn64, UltraDataColumn65, UltraDataColumn66, UltraDataColumn67, UltraDataColumn68, UltraDataColumn69, UltraDataColumn70, UltraDataColumn71, UltraDataColumn72, UltraDataColumn73, UltraDataColumn74})
        Me.dsManager.Band.Key = "transferList"
        '
        'pnlSaleManager
        '
        Me.pnlSaleManager.Controls.Add(Me.Panel3)
        Me.pnlSaleManager.Controls.Add(Me.UltraLabel2)
        resources.ApplyResources(Me.pnlSaleManager, "pnlSaleManager")
        Me.pnlSaleManager.Name = "pnlSaleManager"
        '
        'Panel3
        '
        Me.Panel3.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
        Me.Panel3.Controls.Add(Me.txtManagerBonus)
        Me.Panel3.Controls.Add(Me.UltraLabel6)
        Me.Panel3.Controls.Add(Me.txtSB)
        Me.Panel3.Controls.Add(Me.UltraLabel8)
        Me.Panel3.Controls.Add(Me.txtSB_Perc)
        Me.Panel3.Controls.Add(Me.UltraLabel9)
        Me.Panel3.Controls.Add(Me.txtBeautyBonus)
        Me.Panel3.Controls.Add(Me.UltraLabel4)
        Me.Panel3.Controls.Add(Me.txtSC)
        Me.Panel3.Controls.Add(Me.UltraLabel7)
        Me.Panel3.Controls.Add(Me.txtSC_Perc)
        Me.Panel3.Controls.Add(Me.UltraLabel5)
        Me.Panel3.Controls.Add(Me.txtConsultantBonus)
        Me.Panel3.Controls.Add(Me.UltraLabel3)
        resources.ApplyResources(Me.Panel3, "Panel3")
        Me.Panel3.Name = "Panel3"
        '
        'txtManagerBonus
        '
        resources.ApplyResources(Appearance24, "Appearance24")
        resources.ApplyResources(Appearance24.FontData, "Appearance24.FontData")
        Appearance24.ForceApplyResources = "FontData|"
        Me.txtManagerBonus.Appearance = Appearance24
        resources.ApplyResources(Me.txtManagerBonus, "txtManagerBonus")
        Me.txtManagerBonus.Name = "txtManagerBonus"
        Me.txtManagerBonus.ReadOnly = True
        '
        'UltraLabel6
        '
        resources.ApplyResources(Appearance22, "Appearance22")
        resources.ApplyResources(Appearance22.FontData, "Appearance22.FontData")
        Appearance22.ForceApplyResources = "FontData|"
        Me.UltraLabel6.Appearance = Appearance22
        resources.ApplyResources(Me.UltraLabel6, "UltraLabel6")
        Me.UltraLabel6.Name = "UltraLabel6"
        '
        'txtSB
        '
        resources.ApplyResources(Appearance163, "Appearance163")
        resources.ApplyResources(Appearance163.FontData, "Appearance163.FontData")
        Appearance163.ForceApplyResources = "FontData|"
        Me.txtSB.Appearance = Appearance163
        resources.ApplyResources(Me.txtSB, "txtSB")
        Me.txtSB.Name = "txtSB"
        Me.txtSB.ReadOnly = True
        '
        'UltraLabel8
        '
        resources.ApplyResources(Appearance28, "Appearance28")
        resources.ApplyResources(Appearance28.FontData, "Appearance28.FontData")
        Appearance28.ForceApplyResources = "FontData|"
        Me.UltraLabel8.Appearance = Appearance28
        resources.ApplyResources(Me.UltraLabel8, "UltraLabel8")
        Me.UltraLabel8.Name = "UltraLabel8"
        '
        'txtSB_Perc
        '
        resources.ApplyResources(Appearance25, "Appearance25")
        resources.ApplyResources(Appearance25.FontData, "Appearance25.FontData")
        Appearance25.ForceApplyResources = "FontData|"
        Me.txtSB_Perc.Appearance = Appearance25
        resources.ApplyResources(Me.txtSB_Perc, "txtSB_Perc")
        Me.txtSB_Perc.Name = "txtSB_Perc"
        Me.txtSB_Perc.ReadOnly = True
        '
        'UltraLabel9
        '
        resources.ApplyResources(Appearance164, "Appearance164")
        resources.ApplyResources(Appearance164.FontData, "Appearance164.FontData")
        Appearance164.ForceApplyResources = "FontData|"
        Me.UltraLabel9.Appearance = Appearance164
        resources.ApplyResources(Me.UltraLabel9, "UltraLabel9")
        Me.UltraLabel9.Name = "UltraLabel9"
        '
        'txtBeautyBonus
        '
        resources.ApplyResources(Appearance29, "Appearance29")
        resources.ApplyResources(Appearance29.FontData, "Appearance29.FontData")
        Appearance29.ForceApplyResources = "FontData|"
        Me.txtBeautyBonus.Appearance = Appearance29
        resources.ApplyResources(Me.txtBeautyBonus, "txtBeautyBonus")
        Me.txtBeautyBonus.Name = "txtBeautyBonus"
        Me.txtBeautyBonus.ReadOnly = True
        '
        'UltraLabel4
        '
        resources.ApplyResources(Appearance27, "Appearance27")
        resources.ApplyResources(Appearance27.FontData, "Appearance27.FontData")
        Appearance27.ForceApplyResources = "FontData|"
        Me.UltraLabel4.Appearance = Appearance27
        resources.ApplyResources(Me.UltraLabel4, "UltraLabel4")
        Me.UltraLabel4.Name = "UltraLabel4"
        '
        'txtSC
        '
        resources.ApplyResources(Appearance166, "Appearance166")
        resources.ApplyResources(Appearance166.FontData, "Appearance166.FontData")
        Appearance166.ForceApplyResources = "FontData|"
        Me.txtSC.Appearance = Appearance166
        resources.ApplyResources(Me.txtSC, "txtSC")
        Me.txtSC.Name = "txtSC"
        Me.txtSC.ReadOnly = True
        '
        'UltraLabel7
        '
        resources.ApplyResources(Appearance167, "Appearance167")
        resources.ApplyResources(Appearance167.FontData, "Appearance167.FontData")
        Appearance167.ForceApplyResources = "FontData|"
        Me.UltraLabel7.Appearance = Appearance167
        resources.ApplyResources(Me.UltraLabel7, "UltraLabel7")
        Me.UltraLabel7.Name = "UltraLabel7"
        '
        'txtSC_Perc
        '
        resources.ApplyResources(Appearance168, "Appearance168")
        resources.ApplyResources(Appearance168.FontData, "Appearance168.FontData")
        Appearance168.ForceApplyResources = "FontData|"
        Me.txtSC_Perc.Appearance = Appearance168
        resources.ApplyResources(Me.txtSC_Perc, "txtSC_Perc")
        Me.txtSC_Perc.Name = "txtSC_Perc"
        Me.txtSC_Perc.ReadOnly = True
        '
        'UltraLabel5
        '
        resources.ApplyResources(Appearance169, "Appearance169")
        resources.ApplyResources(Appearance169.FontData, "Appearance169.FontData")
        Appearance169.ForceApplyResources = "FontData|"
        Me.UltraLabel5.Appearance = Appearance169
        resources.ApplyResources(Me.UltraLabel5, "UltraLabel5")
        Me.UltraLabel5.Name = "UltraLabel5"
        '
        'txtConsultantBonus
        '
        resources.ApplyResources(Appearance165, "Appearance165")
        resources.ApplyResources(Appearance165.FontData, "Appearance165.FontData")
        Appearance165.ForceApplyResources = "FontData|"
        Me.txtConsultantBonus.Appearance = Appearance165
        resources.ApplyResources(Me.txtConsultantBonus, "txtConsultantBonus")
        Me.txtConsultantBonus.Name = "txtConsultantBonus"
        Me.txtConsultantBonus.ReadOnly = True
        '
        'UltraLabel3
        '
        resources.ApplyResources(Appearance26, "Appearance26")
        resources.ApplyResources(Appearance26.FontData, "Appearance26.FontData")
        Appearance26.ForceApplyResources = "FontData|"
        Me.UltraLabel3.Appearance = Appearance26
        resources.ApplyResources(Me.UltraLabel3, "UltraLabel3")
        Me.UltraLabel3.Name = "UltraLabel3"
        '
        'UltraLabel2
        '
        resources.ApplyResources(Appearance23, "Appearance23")
        resources.ApplyResources(Appearance23.FontData, "Appearance23.FontData")
        Appearance23.ForceApplyResources = "FontData|"
        Me.UltraLabel2.Appearance = Appearance23
        resources.ApplyResources(Me.UltraLabel2, "UltraLabel2")
        Me.UltraLabel2.Name = "UltraLabel2"
        '
        'bwLoadItem
        '
        '
        'ucSale_v1
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.grdConsultant)
        Me.Controls.Add(Me.pnlManager)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "ucSale_v1"
        Me.Panel1.ResumeLayout(False)
        CType(Me.dsBeauty, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsConsultant, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.grdConsultant, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlManager.ResumeLayout(False)
        CType(Me.grdManager, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsManager, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlSaleManager.ResumeLayout(False)
        Me.Panel3.ResumeLayout(False)
        CType(Me.txtManagerBonus, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtSB, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtSB_Perc, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtBeautyBonus, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtSC, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtSC_Perc, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtConsultantBonus, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents dsBeauty As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents dsConsultant As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents grdConsultant As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents pnlManager As System.Windows.Forms.Panel
    Friend WithEvents pnlSaleManager As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel3 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtConsultantBonus As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents txtBeautyBonus As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel4 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel5 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel6 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtManagerBonus As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents dsManager As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents txtSC As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel7 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtSC_Perc As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents txtSB As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel8 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtSB_Perc As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel9 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents grdManager As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents bwLoadItem As System.ComponentModel.BackgroundWorker

End Class
