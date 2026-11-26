<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ucSaleWeights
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ucSaleWeights))
        Dim ValueListItem1 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem2 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem3 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ValueListItem4 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem5 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem6 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim Appearance348 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance142 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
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
        Dim UltraDataColumn30 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("amt_aft_item_weights")
        Dim UltraDataColumn31 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("perc_adj")
        Dim UltraDataColumn32 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("amt_aft_adj")
        Dim UltraDataColumn33 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("has_tsf")
        Dim UltraDataColumn34 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("perc_tsf")
        Dim UltraDataColumn35 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("amt_aft_tsf")
        Dim UltraDataColumn36 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("op_adj")
        Dim UltraDataColumn37 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("perc_op_adj")
        Dim UltraDataColumn38 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("shared_payment_weights")
        Dim UltraDataColumn39 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ratio_weights")
        Dim UltraDataColumn40 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("execute_date")
        Dim UltraDataColumn41 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payment_date")
        Dim UltraDataColumn42 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("execute_date")
        Dim UltraDataColumn43 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn44 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn45 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ord_sale")
        Dim UltraDataColumn46 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payment")
        Dim UltraDataColumn47 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payment_adj")
        Dim UltraDataColumn48 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("reviewed")
        Dim UltraDataColumn49 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("booked")
        Dim UltraDataColumn50 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("shared_payment")
        Dim UltraDataColumn51 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ratio_weights")
        Dim UltraDataColumn52 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("shared_payment_weights")
        Dim UltraDataColumn53 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("perc_ord")
        Dim UltraDataColumn54 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("amt_aft_ord")
        Dim UltraDataColumn55 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("amt_aft_item")
        Dim UltraDataColumn56 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("amt_aft_item_weights")
        Dim UltraDataColumn57 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("amt_aft_adj")
        Dim UltraDataColumn58 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("divided_count")
        Dim UltraDataColumn59 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("total_bonus")
        Dim UltraDataColumn60 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("referral_name")
        Dim UltraDataColumn61 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("amt_aft_tsf")
        Dim UltraDataColumn62 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("amt_aft_tsf_weights")
        Dim UltraDataColumn63 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("op_adj")
        Dim UltraDataColumn64 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("NewCustOrder")
        Dim UltraDataColumn65 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("FromEditor")
        Dim UltraDataColumn66 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("AdjustAnesthesiaCost")
        Dim UltraDataColumn67 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("perform_type")
        Dim Appearance297 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("transferList", -1)
        Dim UltraGridColumn1 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payment_date")
        Dim UltraGridColumn2 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("execute_date")
        Dim UltraGridColumn3 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name")
        Dim UltraGridColumn4 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
        Dim UltraGridColumn5 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ord_sale")
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn6 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payment")
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn7 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payment_adj")
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn8 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("reviewed")
        Dim Appearance10 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn9 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("booked")
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn10 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("shared_payment")
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn11 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ratio_weights")
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn12 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("shared_payment_weights")
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance18 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn13 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("perc_ord")
        Dim Appearance19 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance20 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn14 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("amt_aft_ord")
        Dim Appearance21 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance30 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn15 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("amt_aft_item")
        Dim Appearance31 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance32 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn16 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("amt_aft_item_weights")
        Dim Appearance33 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance34 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn17 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("amt_aft_adj")
        Dim Appearance35 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance36 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn18 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("divided_count")
        Dim Appearance37 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance38 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn19 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("total_bonus")
        Dim Appearance39 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance40 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn20 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("referral_name")
        Dim UltraGridColumn21 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("amt_aft_tsf")
        Dim Appearance41 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance42 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn22 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("amt_aft_tsf_weights")
        Dim Appearance43 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance44 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn23 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("op_adj")
        Dim Appearance45 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance46 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn24 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("NewCustOrder")
        Dim UltraGridColumn25 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("FromEditor")
        Dim Appearance47 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance48 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn26 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("AdjustAnesthesiaCost")
        Dim Appearance49 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance50 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn27 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("perform_type")
        Dim UltraGridColumn28 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payments")
        Dim UltraGridColumn29 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("detail")
        Dim SummarySettings1 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "amt_aft_tsf", 20, True, "transferList", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "amt_aft_tsf", 20, True)
        Dim Appearance51 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance52 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings2 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "amt_aft_adj", 16, True, "transferList", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "amt_aft_adj", 16, True)
        Dim Appearance53 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance54 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings3 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "op_adj", 22, True, "transferList", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "op_adj", 22, True)
        Dim Appearance61 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance62 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings4 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "AdjustAnesthesiaCost", 25, True, "transferList", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "AdjustAnesthesiaCost", 25, True)
        Dim Appearance63 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance64 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings5 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "amt_aft_item_weights", 7, True, "detail", 2, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "amt_aft_item_weights", 15, True)
        Dim Appearance65 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance66 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings6 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "amt_aft_tsf_weights", 21, True, "transferList", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "amt_aft_tsf_weights", 21, True)
        Dim Appearance67 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance68 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand2 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("payments", 0)
        Dim UltraGridColumn30 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payment_type")
        Dim UltraGridColumn31 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payment")
        Dim Appearance69 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance70 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn32 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_date")
        Dim UltraGridColumn33 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_name")
        Dim UltraGridColumn34 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("booked_date")
        Dim UltraGridColumn35 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_shared_payment")
        Dim Appearance71 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn36 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_reviewed")
        Dim Appearance72 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance73 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings7 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "payment", 1, True, "payments", 1, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, Nothing, -1, False)
        Dim Appearance74 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance75 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand3 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("detail", 0)
        Dim UltraGridColumn37 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod_no")
        Dim UltraGridColumn38 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod_name")
        Dim UltraGridColumn39 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("shared_payment")
        Dim Appearance76 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance77 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn40 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("perc_ord")
        Dim Appearance78 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance79 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn41 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("amt_aft_ord")
        Dim Appearance80 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance81 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn42 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("perc_item")
        Dim Appearance82 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance83 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn43 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("amt_aft_item")
        Dim Appearance84 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance85 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn44 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("amt_aft_item_weights")
        Dim Appearance86 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance87 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn45 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("perc_adj")
        Dim Appearance88 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance89 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn46 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("amt_aft_adj")
        Dim Appearance90 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance91 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn47 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("has_tsf")
        Dim Appearance92 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn48 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("perc_tsf")
        Dim Appearance93 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance94 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn49 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("amt_aft_tsf")
        Dim Appearance95 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance96 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn50 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("op_adj")
        Dim Appearance97 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance98 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn51 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("perc_op_adj")
        Dim Appearance99 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance100 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn52 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("shared_payment_weights")
        Dim UltraGridColumn53 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ratio_weights")
        Dim UltraGridColumn54 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("execute_date")
        Dim SummarySettings8 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "shared_payment", 2, True, "detail", 2, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, Nothing, -1, False)
        Dim Appearance101 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance102 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings9 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "amt_aft_ord", 4, True, "detail", 2, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, Nothing, -1, False)
        Dim Appearance103 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance104 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings10 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "amt_aft_item", 6, True, "detail", 2, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, Nothing, -1, False)
        Dim Appearance105 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance106 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings11 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "amt_aft_tsf", 12, True, "detail", 2, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "amt_aft_tsf", 12, True)
        Dim Appearance107 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance108 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings12 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "amt_aft_adj", 9, True, "detail", 2, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "amt_aft_adj", 9, True)
        Dim Appearance109 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance110 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings13 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "shared_payment_weights", 15, True, "detail", 2, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "shared_payment_weights", 15, True)
        Dim Appearance111 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance112 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance385 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance386 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance387 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance388 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance389 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance55 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand4 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("transferList", -1)
        Dim UltraGridColumn55 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payment_date")
        Dim UltraGridColumn56 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name")
        Dim UltraGridColumn57 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
        Dim UltraGridColumn58 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("real_receiving")
        Dim UltraGridColumn59 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("perc")
        Dim UltraGridColumn60 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("bonus")
        Dim UltraGridColumn61 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("btypeName")
        Dim UltraGridColumn62 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ord_real_receiving")
        Dim UltraGridColumn63 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("divided_count")
        Dim UltraGridColumn64 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("total_bonus")
        Dim UltraGridColumn65 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("position")
        Dim UltraGridColumn66 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("btype")
        Dim UltraGridColumn67 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("emp_name")
        Dim UltraGridColumn68 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("detail")
        Dim SummarySettings14 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "bonus", 5, True, "transferList", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, Nothing, -1, False)
        Dim Appearance113 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings15 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "total_bonus", 9, True, "transferList", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, Nothing, -1, False)
        Dim Appearance114 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand5 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("detail", 0)
        Dim UltraGridColumn69 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payment_date", -1, Nothing, 0, Infragistics.Win.UltraWinGrid.SortIndicator.Ascending, False)
        Dim UltraGridColumn70 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name")
        Dim UltraGridColumn71 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
        Dim UltraGridColumn72 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_price")
        Dim UltraGridColumn73 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ord_real_receiving")
        Dim UltraGridColumn74 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("item_real_receiving")
        Dim UltraGridColumn75 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("perc")
        Dim UltraGridColumn76 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("calc_real_receiving")
        Dim SummarySettings16 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "calc_real_receiving", 7, True, "detail", 1, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "calc_real_receiving", 7, True)
        Dim Appearance115 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings17 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "item_real_receiving", 5, True, "detail", 1, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "item_real_receiving", 5, True)
        Dim Appearance116 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings18 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "ord_real_receiving", 4, True, "detail", 1, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "ord_real_receiving", 4, True)
        Dim Appearance117 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings19 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "sale_price", 3, True, "detail", 1, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "sale_price", 3, True)
        Dim Appearance118 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance56 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance57 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance58 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance59 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance60 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataBand4 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("detail")
        Dim UltraDataColumn68 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payment_date")
        Dim UltraDataColumn69 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn70 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn71 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_price")
        Dim UltraDataColumn72 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ord_real_receiving")
        Dim UltraDataColumn73 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("item_real_receiving")
        Dim UltraDataColumn74 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("perc")
        Dim UltraDataColumn75 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("calc_real_receiving")
        Dim UltraDataColumn76 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payment_date")
        Dim UltraDataColumn77 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn78 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn79 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("real_receiving")
        Dim UltraDataColumn80 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("perc")
        Dim UltraDataColumn81 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("bonus")
        Dim UltraDataColumn82 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("btypeName")
        Dim UltraDataColumn83 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ord_real_receiving")
        Dim UltraDataColumn84 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("divided_count")
        Dim UltraDataColumn85 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("total_bonus")
        Dim UltraDataColumn86 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("position")
        Dim UltraDataColumn87 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("btype")
        Dim UltraDataColumn88 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("emp_name")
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
        Dim Appearance124 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand6 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Anesthesia", -1)
        Dim UltraGridColumn77 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
        Dim UltraGridColumn78 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name")
        Dim UltraGridColumn79 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("anesthesia_cost")
        Dim Appearance119 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance120 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn80 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("adj_anesthesia_cost")
        Dim Appearance121 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance122 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn81 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("OrdAnes")
        Dim SummarySettings20 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "anesthesia_cost", 2, True, "Anesthesia", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "anesthesia_cost", 2, True)
        Dim Appearance123 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance125 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings21 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "adj_anesthesia_cost", 5, True, "OrdAnes", 1, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "adj_anesthesia_cost", 3, True)
        Dim Appearance126 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance127 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand7 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("OrdAnes", 0)
        Dim UltraGridColumn82 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("heal_detail_no")
        Dim UltraGridColumn83 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("full_name")
        Dim UltraGridColumn84 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("anesthesia_cost")
        Dim Appearance128 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance129 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn85 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("perc_ord")
        Dim Appearance130 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance131 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn86 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("perc_item")
        Dim Appearance132 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance133 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn87 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("adj_anesthesia_cost")
        Dim Appearance134 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance135 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings22 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "anesthesia_cost", 2, True, "OrdAnes", 1, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "anesthesia_cost", 2, True)
        Dim Appearance136 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance137 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings23 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "adj_anesthesia_cost", 5, True, "OrdAnes", 1, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "adj_anesthesia_cost", 5, True)
        Dim Appearance138 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance139 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance143 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance144 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance145 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance146 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance147 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataBand5 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("OrdAnes")
        Dim UltraDataColumn89 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("heal_detail_no")
        Dim UltraDataColumn90 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("full_name")
        Dim UltraDataColumn91 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("anesthesia_cost")
        Dim UltraDataColumn92 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("perc_ord")
        Dim UltraDataColumn93 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("perc_item")
        Dim UltraDataColumn94 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("adj_anesthesia_cost")
        Dim UltraDataColumn95 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn96 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn97 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("anesthesia_cost")
        Dim UltraDataColumn98 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("adj_anesthesia_cost")
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.cboPerformType = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel11 = New Infragistics.Win.Misc.UltraLabel()
        Me.cboOrdCustType = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.lblSaleCaption = New Infragistics.Win.Misc.UltraLabel()
        Me.dsBeauty = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.dsConsultant = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.grdConsultant = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.pnlManager = New System.Windows.Forms.Panel()
        Me.grdManager = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsManager = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.Panel2 = New System.Windows.Forms.Panel()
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
        Me.UltraSplitter1 = New Infragistics.Win.Misc.UltraSplitter()
        Me.grdAnesthesia = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsAnesthesia = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.pnlTop = New System.Windows.Forms.Panel()
        Me.pnlBottom = New System.Windows.Forms.Panel()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.lblIndNet = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel10 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel1.SuspendLayout()
        CType(Me.cboPerformType, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cboOrdCustType, System.ComponentModel.ISupportInitialize).BeginInit()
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
        CType(Me.grdAnesthesia, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsAnesthesia, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlTop.SuspendLayout()
        Me.pnlBottom.SuspendLayout()
        Me.Panel5.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.cboPerformType)
        Me.Panel1.Controls.Add(Me.UltraLabel11)
        Me.Panel1.Controls.Add(Me.cboOrdCustType)
        Me.Panel1.Controls.Add(Me.UltraLabel1)
        Me.Panel1.Controls.Add(Me.lblSaleCaption)
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Name = "Panel1"
        '
        'cboPerformType
        '
        resources.ApplyResources(Me.cboPerformType, "cboPerformType")
        Me.cboPerformType.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        ValueListItem1.CheckState = System.Windows.Forms.CheckState.Checked
        ValueListItem1.DataValue = ""
        resources.ApplyResources(ValueListItem1, "ValueListItem1")
        ValueListItem1.ForceApplyResources = ""
        ValueListItem2.DataValue = "S"
        resources.ApplyResources(ValueListItem2, "ValueListItem2")
        ValueListItem2.ForceApplyResources = ""
        ValueListItem3.DataValue = "E"
        resources.ApplyResources(ValueListItem3, "ValueListItem3")
        ValueListItem3.ForceApplyResources = ""
        Me.cboPerformType.Items.AddRange(New Infragistics.Win.ValueListItem() {ValueListItem1, ValueListItem2, ValueListItem3})
        Me.cboPerformType.Name = "cboPerformType"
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
        'cboOrdCustType
        '
        resources.ApplyResources(Me.cboOrdCustType, "cboOrdCustType")
        Me.cboOrdCustType.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        ValueListItem4.CheckState = System.Windows.Forms.CheckState.Checked
        ValueListItem4.DataValue = ""
        resources.ApplyResources(ValueListItem4, "ValueListItem4")
        ValueListItem4.ForceApplyResources = ""
        ValueListItem5.DataValue = "N"
        resources.ApplyResources(ValueListItem5, "ValueListItem5")
        ValueListItem5.ForceApplyResources = ""
        ValueListItem6.DataValue = "O"
        resources.ApplyResources(ValueListItem6, "ValueListItem6")
        ValueListItem6.ForceApplyResources = ""
        Me.cboOrdCustType.Items.AddRange(New Infragistics.Win.ValueListItem() {ValueListItem4, ValueListItem5, ValueListItem6})
        Me.cboOrdCustType.Name = "cboOrdCustType"
        '
        'UltraLabel1
        '
        resources.ApplyResources(Appearance348, "Appearance348")
        resources.ApplyResources(Appearance348.FontData, "Appearance348.FontData")
        Appearance348.ForceApplyResources = "FontData|"
        Me.UltraLabel1.Appearance = Appearance348
        resources.ApplyResources(Me.UltraLabel1, "UltraLabel1")
        Me.UltraLabel1.Name = "UltraLabel1"
        '
        'lblSaleCaption
        '
        resources.ApplyResources(Appearance142, "Appearance142")
        resources.ApplyResources(Appearance142.FontData, "Appearance142.FontData")
        Appearance142.ForceApplyResources = "FontData|"
        Me.lblSaleCaption.Appearance = Appearance142
        resources.ApplyResources(Me.lblSaleCaption, "lblSaleCaption")
        Me.lblSaleCaption.Name = "lblSaleCaption"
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
        UltraDataColumn30.DataType = GetType(Integer)
        UltraDataColumn31.DataType = GetType(Double)
        UltraDataColumn32.DataType = GetType(Integer)
        UltraDataColumn33.DataType = GetType(Boolean)
        UltraDataColumn34.DataType = GetType(Double)
        UltraDataColumn35.DataType = GetType(Integer)
        UltraDataColumn36.DataType = GetType(Integer)
        UltraDataColumn37.DataType = GetType(Double)
        UltraDataColumn38.DataType = GetType(Integer)
        UltraDataColumn39.DataType = GetType(Double)
        UltraDataColumn40.DataType = GetType(Date)
        UltraDataBand3.Columns.AddRange(New Object() {UltraDataColumn23, UltraDataColumn24, UltraDataColumn25, UltraDataColumn26, UltraDataColumn27, UltraDataColumn28, UltraDataColumn29, UltraDataColumn30, UltraDataColumn31, UltraDataColumn32, UltraDataColumn33, UltraDataColumn34, UltraDataColumn35, UltraDataColumn36, UltraDataColumn37, UltraDataColumn38, UltraDataColumn39, UltraDataColumn40})
        Me.dsConsultant.Band.ChildBands.AddRange(New Object() {UltraDataBand2, UltraDataBand3})
        UltraDataColumn41.DataType = GetType(Date)
        UltraDataColumn42.DataType = GetType(Date)
        UltraDataColumn45.DataType = GetType(Integer)
        UltraDataColumn46.DataType = GetType(Integer)
        UltraDataColumn47.DataType = GetType(Integer)
        UltraDataColumn48.DataType = GetType(Boolean)
        UltraDataColumn49.DataType = GetType(Boolean)
        UltraDataColumn50.DataType = GetType(Integer)
        UltraDataColumn51.DataType = GetType(Double)
        UltraDataColumn52.DataType = GetType(Integer)
        UltraDataColumn53.DataType = GetType(Double)
        UltraDataColumn54.DataType = GetType(Integer)
        UltraDataColumn55.DataType = GetType(Integer)
        UltraDataColumn55.DefaultValue = 0
        UltraDataColumn56.DataType = GetType(Integer)
        UltraDataColumn57.DataType = GetType(Integer)
        UltraDataColumn58.DataType = GetType(Integer)
        UltraDataColumn59.DataType = GetType(Integer)
        UltraDataColumn61.DataType = GetType(Integer)
        UltraDataColumn62.DataType = GetType(Integer)
        UltraDataColumn63.DataType = GetType(Integer)
        UltraDataColumn64.DataType = GetType(Boolean)
        UltraDataColumn65.DataType = GetType(Boolean)
        UltraDataColumn66.DataType = GetType(Integer)
        Me.dsConsultant.Band.Columns.AddRange(New Object() {UltraDataColumn41, UltraDataColumn42, UltraDataColumn43, UltraDataColumn44, UltraDataColumn45, UltraDataColumn46, UltraDataColumn47, UltraDataColumn48, UltraDataColumn49, UltraDataColumn50, UltraDataColumn51, UltraDataColumn52, UltraDataColumn53, UltraDataColumn54, UltraDataColumn55, UltraDataColumn56, UltraDataColumn57, UltraDataColumn58, UltraDataColumn59, UltraDataColumn60, UltraDataColumn61, UltraDataColumn62, UltraDataColumn63, UltraDataColumn64, UltraDataColumn65, UltraDataColumn66, UltraDataColumn67})
        Me.dsConsultant.Band.Key = "transferList"
        '
        'grdConsultant
        '
        Me.grdConsultant.DataSource = Me.dsConsultant
        Appearance297.BackColor = System.Drawing.Color.White
        Appearance297.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance297.BackGradientStyle = Infragistics.Win.GradientStyle.ForwardDiagonal
        resources.ApplyResources(Appearance297, "Appearance297")
        resources.ApplyResources(Appearance297.FontData, "Appearance297.FontData")
        Appearance297.ForceApplyResources = "FontData|"
        Me.grdConsultant.DisplayLayout.Appearance = Appearance297
        UltraGridColumn1.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn1.Header, "UltraGridColumn1.Header")
        UltraGridColumn1.Header.VisiblePosition = 0
        UltraGridColumn1.RowLayoutColumnInfo.OriginX = 0
        UltraGridColumn1.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn1.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn1.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn1.TabStop = False
        UltraGridColumn1.Width = 124
        UltraGridColumn1.ForceApplyResources = "Header"
        UltraGridColumn2.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn2.Header, "UltraGridColumn2.Header")
        UltraGridColumn2.Header.VisiblePosition = 24
        UltraGridColumn2.Hidden = True
        UltraGridColumn2.RowLayoutColumnInfo.OriginX = 4
        UltraGridColumn2.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn2.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(129, 0)
        UltraGridColumn2.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn2.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn2.ForceApplyResources = "Header"
        UltraGridColumn3.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn3.Header, "UltraGridColumn3.Header")
        UltraGridColumn3.Header.VisiblePosition = 1
        UltraGridColumn3.RowLayoutColumnInfo.OriginX = 2
        UltraGridColumn3.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn3.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn3.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn3.TabStop = False
        UltraGridColumn3.Width = 87
        UltraGridColumn3.ForceApplyResources = "Header"
        UltraGridColumn4.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn4.Header, "UltraGridColumn4.Header")
        UltraGridColumn4.Header.VisiblePosition = 2
        UltraGridColumn4.RowLayoutColumnInfo.OriginX = 4
        UltraGridColumn4.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn4.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn4.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn4.TabStop = False
        UltraGridColumn4.Width = 125
        UltraGridColumn4.ForceApplyResources = "Header"
        UltraGridColumn5.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance2, "Appearance2")
        Appearance2.ForceApplyResources = ""
        UltraGridColumn5.CellAppearance = Appearance2
        resources.ApplyResources(UltraGridColumn5, "UltraGridColumn5")
        resources.ApplyResources(Appearance3, "Appearance3")
        Appearance3.ForceApplyResources = ""
        UltraGridColumn5.Header.Appearance = Appearance3
        resources.ApplyResources(UltraGridColumn5.Header, "UltraGridColumn5.Header")
        UltraGridColumn5.Header.VisiblePosition = 11
        UltraGridColumn5.RowLayoutColumnInfo.OriginX = 6
        UltraGridColumn5.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn5.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(104, 0)
        UltraGridColumn5.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn5.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn5.TabStop = False
        UltraGridColumn5.ForceApplyResources = "|Header"
        UltraGridColumn6.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance4, "Appearance4")
        Appearance4.ForceApplyResources = ""
        UltraGridColumn6.CellAppearance = Appearance4
        resources.ApplyResources(UltraGridColumn6, "UltraGridColumn6")
        resources.ApplyResources(Appearance5, "Appearance5")
        Appearance5.ForceApplyResources = ""
        UltraGridColumn6.Header.Appearance = Appearance5
        resources.ApplyResources(UltraGridColumn6.Header, "UltraGridColumn6.Header")
        UltraGridColumn6.Header.VisiblePosition = 3
        UltraGridColumn6.RowLayoutColumnInfo.OriginX = 16
        UltraGridColumn6.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn6.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(67, 0)
        UltraGridColumn6.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn6.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn6.TabStop = False
        UltraGridColumn6.ForceApplyResources = "|Header"
        UltraGridColumn7.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance6, "Appearance6")
        Appearance6.ForceApplyResources = ""
        UltraGridColumn7.CellAppearance = Appearance6
        resources.ApplyResources(UltraGridColumn7, "UltraGridColumn7")
        resources.ApplyResources(Appearance7, "Appearance7")
        Appearance7.ForceApplyResources = ""
        UltraGridColumn7.Header.Appearance = Appearance7
        resources.ApplyResources(UltraGridColumn7.Header, "UltraGridColumn7.Header")
        UltraGridColumn7.Header.VisiblePosition = 17
        UltraGridColumn7.RowLayoutColumnInfo.OriginX = 18
        UltraGridColumn7.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn7.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(84, 0)
        UltraGridColumn7.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn7.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn7.ForceApplyResources = "|Header"
        UltraGridColumn8.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance10, "Appearance10")
        Appearance10.ForceApplyResources = ""
        UltraGridColumn8.CellAppearance = Appearance10
        resources.ApplyResources(Appearance11, "Appearance11")
        Appearance11.ForceApplyResources = ""
        UltraGridColumn8.Header.Appearance = Appearance11
        resources.ApplyResources(UltraGridColumn8.Header, "UltraGridColumn8.Header")
        UltraGridColumn8.Header.VisiblePosition = 12
        UltraGridColumn8.RowLayoutColumnInfo.OriginX = 8
        UltraGridColumn8.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn8.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(45, 0)
        UltraGridColumn8.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn8.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn8.TabStop = False
        UltraGridColumn8.ForceApplyResources = "Header"
        UltraGridColumn9.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance12, "Appearance12")
        Appearance12.ForceApplyResources = ""
        UltraGridColumn9.Header.Appearance = Appearance12
        resources.ApplyResources(UltraGridColumn9.Header, "UltraGridColumn9.Header")
        UltraGridColumn9.Header.VisiblePosition = 9
        UltraGridColumn9.RowLayoutColumnInfo.OriginX = 10
        UltraGridColumn9.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn9.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(45, 0)
        UltraGridColumn9.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn9.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn9.TabStop = False
        UltraGridColumn9.ForceApplyResources = "Header"
        UltraGridColumn10.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance13, "Appearance13")
        Appearance13.ForceApplyResources = ""
        UltraGridColumn10.CellAppearance = Appearance13
        resources.ApplyResources(UltraGridColumn10, "UltraGridColumn10")
        resources.ApplyResources(Appearance14, "Appearance14")
        Appearance14.ForceApplyResources = ""
        UltraGridColumn10.Header.Appearance = Appearance14
        resources.ApplyResources(UltraGridColumn10.Header, "UltraGridColumn10.Header")
        UltraGridColumn10.Header.VisiblePosition = 10
        UltraGridColumn10.RowLayoutColumnInfo.OriginX = 20
        UltraGridColumn10.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn10.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(101, 0)
        UltraGridColumn10.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn10.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn10.TabStop = False
        UltraGridColumn10.ForceApplyResources = "|Header"
        UltraGridColumn11.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance15, "Appearance15")
        Appearance15.ForceApplyResources = ""
        UltraGridColumn11.CellAppearance = Appearance15
        resources.ApplyResources(UltraGridColumn11, "UltraGridColumn11")
        resources.ApplyResources(Appearance16, "Appearance16")
        Appearance16.ForceApplyResources = ""
        UltraGridColumn11.Header.Appearance = Appearance16
        resources.ApplyResources(UltraGridColumn11.Header, "UltraGridColumn11.Header")
        UltraGridColumn11.Header.VisiblePosition = 22
        UltraGridColumn11.RowLayoutColumnInfo.OriginX = 32
        UltraGridColumn11.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn11.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(63, 0)
        UltraGridColumn11.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn11.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn11.ForceApplyResources = "|Header"
        UltraGridColumn12.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance17, "Appearance17")
        Appearance17.ForceApplyResources = ""
        UltraGridColumn12.CellAppearance = Appearance17
        resources.ApplyResources(UltraGridColumn12, "UltraGridColumn12")
        resources.ApplyResources(Appearance18, "Appearance18")
        Appearance18.ForceApplyResources = ""
        UltraGridColumn12.Header.Appearance = Appearance18
        resources.ApplyResources(UltraGridColumn12.Header, "UltraGridColumn12.Header")
        UltraGridColumn12.Header.VisiblePosition = 21
        UltraGridColumn12.Hidden = True
        UltraGridColumn12.RowLayoutColumnInfo.OriginX = 26
        UltraGridColumn12.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn12.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(55, 0)
        UltraGridColumn12.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn12.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn12.ForceApplyResources = "|Header"
        UltraGridColumn13.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance19, "Appearance19")
        Appearance19.ForceApplyResources = ""
        UltraGridColumn13.CellAppearance = Appearance19
        resources.ApplyResources(UltraGridColumn13, "UltraGridColumn13")
        resources.ApplyResources(Appearance20, "Appearance20")
        Appearance20.ForceApplyResources = ""
        UltraGridColumn13.Header.Appearance = Appearance20
        resources.ApplyResources(UltraGridColumn13.Header, "UltraGridColumn13.Header")
        UltraGridColumn13.Header.VisiblePosition = 7
        UltraGridColumn13.RowLayoutColumnInfo.OriginX = 14
        UltraGridColumn13.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn13.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(90, 0)
        UltraGridColumn13.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn13.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn13.TabStop = False
        UltraGridColumn13.Width = 54
        UltraGridColumn13.ForceApplyResources = "|Header"
        UltraGridColumn14.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance21, "Appearance21")
        Appearance21.ForceApplyResources = ""
        UltraGridColumn14.CellAppearance = Appearance21
        resources.ApplyResources(UltraGridColumn14, "UltraGridColumn14")
        resources.ApplyResources(Appearance30, "Appearance30")
        Appearance30.ForceApplyResources = ""
        UltraGridColumn14.Header.Appearance = Appearance30
        resources.ApplyResources(UltraGridColumn14.Header, "UltraGridColumn14.Header")
        UltraGridColumn14.Header.VisiblePosition = 5
        UltraGridColumn14.RowLayoutColumnInfo.OriginX = 22
        UltraGridColumn14.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn14.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(118, 0)
        UltraGridColumn14.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn14.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn14.TabStop = False
        UltraGridColumn14.Width = 100
        UltraGridColumn14.ForceApplyResources = "|Header"
        UltraGridColumn15.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance31, "Appearance31")
        Appearance31.ForceApplyResources = ""
        UltraGridColumn15.CellAppearance = Appearance31
        resources.ApplyResources(UltraGridColumn15, "UltraGridColumn15")
        resources.ApplyResources(Appearance32, "Appearance32")
        Appearance32.ForceApplyResources = ""
        UltraGridColumn15.Header.Appearance = Appearance32
        resources.ApplyResources(UltraGridColumn15.Header, "UltraGridColumn15.Header")
        UltraGridColumn15.Header.VisiblePosition = 8
        UltraGridColumn15.RowLayoutColumnInfo.OriginX = 24
        UltraGridColumn15.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn15.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(113, 0)
        UltraGridColumn15.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn15.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn15.TabStop = False
        UltraGridColumn15.Width = 91
        UltraGridColumn15.ForceApplyResources = "|Header"
        UltraGridColumn16.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance33, "Appearance33")
        Appearance33.ForceApplyResources = ""
        UltraGridColumn16.CellAppearance = Appearance33
        resources.ApplyResources(UltraGridColumn16, "UltraGridColumn16")
        resources.ApplyResources(Appearance34, "Appearance34")
        Appearance34.ForceApplyResources = ""
        UltraGridColumn16.Header.Appearance = Appearance34
        resources.ApplyResources(UltraGridColumn16.Header, "UltraGridColumn16.Header")
        UltraGridColumn16.Header.VisiblePosition = 25
        UltraGridColumn16.RowLayoutColumnInfo.OriginX = 34
        UltraGridColumn16.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn16.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(100, 0)
        UltraGridColumn16.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn16.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn16.ForceApplyResources = "|Header"
        UltraGridColumn17.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance35, "Appearance35")
        Appearance35.ForceApplyResources = ""
        UltraGridColumn17.CellAppearance = Appearance35
        UltraGridColumn17.Formula = "#,##0"
        resources.ApplyResources(Appearance36, "Appearance36")
        Appearance36.ForceApplyResources = ""
        UltraGridColumn17.Header.Appearance = Appearance36
        resources.ApplyResources(UltraGridColumn17.Header, "UltraGridColumn17.Header")
        UltraGridColumn17.Header.VisiblePosition = 15
        UltraGridColumn17.RowLayoutColumnInfo.OriginX = 38
        UltraGridColumn17.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn17.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(97, 0)
        UltraGridColumn17.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn17.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn17.TabStop = False
        UltraGridColumn17.ForceApplyResources = "Header"
        UltraGridColumn18.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance37, "Appearance37")
        Appearance37.ForceApplyResources = ""
        UltraGridColumn18.CellAppearance = Appearance37
        resources.ApplyResources(UltraGridColumn18, "UltraGridColumn18")
        resources.ApplyResources(Appearance38, "Appearance38")
        Appearance38.ForceApplyResources = ""
        UltraGridColumn18.Header.Appearance = Appearance38
        resources.ApplyResources(UltraGridColumn18.Header, "UltraGridColumn18.Header")
        UltraGridColumn18.Header.VisiblePosition = 4
        UltraGridColumn18.Hidden = True
        UltraGridColumn18.TabStop = False
        UltraGridColumn18.Width = 69
        UltraGridColumn18.ForceApplyResources = "|Header"
        UltraGridColumn19.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance39, "Appearance39")
        Appearance39.ForceApplyResources = ""
        UltraGridColumn19.CellAppearance = Appearance39
        resources.ApplyResources(UltraGridColumn19, "UltraGridColumn19")
        resources.ApplyResources(Appearance40, "Appearance40")
        Appearance40.ForceApplyResources = ""
        UltraGridColumn19.Header.Appearance = Appearance40
        resources.ApplyResources(UltraGridColumn19.Header, "UltraGridColumn19.Header")
        UltraGridColumn19.Header.VisiblePosition = 6
        UltraGridColumn19.Hidden = True
        UltraGridColumn19.RowLayoutColumnInfo.OriginX = 12
        UltraGridColumn19.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn19.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn19.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn19.TabStop = False
        UltraGridColumn19.ForceApplyResources = "|Header"
        UltraGridColumn20.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn20.Header, "UltraGridColumn20.Header")
        UltraGridColumn20.Header.VisiblePosition = 13
        UltraGridColumn20.RowLayoutColumnInfo.OriginX = 26
        UltraGridColumn20.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn20.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(73, 0)
        UltraGridColumn20.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn20.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn20.TabStop = False
        UltraGridColumn20.ForceApplyResources = "Header"
        UltraGridColumn21.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance41, "Appearance41")
        Appearance41.ForceApplyResources = ""
        UltraGridColumn21.CellAppearance = Appearance41
        resources.ApplyResources(UltraGridColumn21, "UltraGridColumn21")
        resources.ApplyResources(Appearance42, "Appearance42")
        Appearance42.ForceApplyResources = ""
        UltraGridColumn21.Header.Appearance = Appearance42
        resources.ApplyResources(UltraGridColumn21.Header, "UltraGridColumn21.Header")
        UltraGridColumn21.Header.VisiblePosition = 14
        UltraGridColumn21.RowLayoutColumnInfo.OriginX = 28
        UltraGridColumn21.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn21.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn21.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn21.TabStop = False
        UltraGridColumn21.ForceApplyResources = "|Header"
        UltraGridColumn22.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance43, "Appearance43")
        Appearance43.ForceApplyResources = ""
        UltraGridColumn22.CellAppearance = Appearance43
        resources.ApplyResources(UltraGridColumn22, "UltraGridColumn22")
        resources.ApplyResources(Appearance44, "Appearance44")
        Appearance44.ForceApplyResources = ""
        UltraGridColumn22.Header.Appearance = Appearance44
        resources.ApplyResources(UltraGridColumn22.Header, "UltraGridColumn22.Header")
        UltraGridColumn22.Header.VisiblePosition = 26
        UltraGridColumn22.RowLayoutColumnInfo.OriginX = 36
        UltraGridColumn22.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn22.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(96, 0)
        UltraGridColumn22.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn22.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn22.ForceApplyResources = "|Header"
        Appearance45.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
        resources.ApplyResources(Appearance45, "Appearance45")
        Appearance45.ForceApplyResources = ""
        UltraGridColumn23.CellAppearance = Appearance45
        UltraGridColumn23.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.EditAndSelectText
        resources.ApplyResources(UltraGridColumn23, "UltraGridColumn23")
        resources.ApplyResources(Appearance46, "Appearance46")
        Appearance46.ForceApplyResources = ""
        UltraGridColumn23.Header.Appearance = Appearance46
        resources.ApplyResources(UltraGridColumn23.Header, "UltraGridColumn23.Header")
        UltraGridColumn23.Header.VisiblePosition = 16
        UltraGridColumn23.RowLayoutColumnInfo.OriginX = 40
        UltraGridColumn23.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn23.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(76, 0)
        UltraGridColumn23.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn23.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn23.ForceApplyResources = "|Header"
        UltraGridColumn24.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn24.Header, "UltraGridColumn24.Header")
        UltraGridColumn24.Header.VisiblePosition = 18
        UltraGridColumn24.RowLayoutColumnInfo.OriginX = 42
        UltraGridColumn24.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn24.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(66, 0)
        UltraGridColumn24.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn24.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn24.ForceApplyResources = "Header"
        UltraGridColumn25.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance47, "Appearance47")
        Appearance47.ForceApplyResources = ""
        UltraGridColumn25.CellAppearance = Appearance47
        resources.ApplyResources(Appearance48, "Appearance48")
        Appearance48.ForceApplyResources = ""
        UltraGridColumn25.Header.Appearance = Appearance48
        resources.ApplyResources(UltraGridColumn25.Header, "UltraGridColumn25.Header")
        UltraGridColumn25.Header.VisiblePosition = 19
        UltraGridColumn25.RowLayoutColumnInfo.OriginX = 12
        UltraGridColumn25.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn25.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(63, 0)
        UltraGridColumn25.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn25.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn25.ForceApplyResources = "Header"
        UltraGridColumn26.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance49, "Appearance49")
        Appearance49.ForceApplyResources = ""
        UltraGridColumn26.CellAppearance = Appearance49
        resources.ApplyResources(UltraGridColumn26, "UltraGridColumn26")
        resources.ApplyResources(Appearance50, "Appearance50")
        Appearance50.ForceApplyResources = ""
        UltraGridColumn26.Header.Appearance = Appearance50
        resources.ApplyResources(UltraGridColumn26.Header, "UltraGridColumn26.Header")
        UltraGridColumn26.Header.VisiblePosition = 20
        UltraGridColumn26.Hidden = True
        UltraGridColumn26.RowLayoutColumnInfo.OriginX = 36
        UltraGridColumn26.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn26.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(74, 0)
        UltraGridColumn26.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn26.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn26.ForceApplyResources = "|Header"
        UltraGridColumn27.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn27.Header, "UltraGridColumn27.Header")
        UltraGridColumn27.Header.VisiblePosition = 23
        UltraGridColumn27.RowLayoutColumnInfo.OriginX = 30
        UltraGridColumn27.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn27.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(68, 0)
        UltraGridColumn27.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn27.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn27.ForceApplyResources = "Header"
        UltraGridColumn28.Header.VisiblePosition = 28
        UltraGridColumn29.Header.VisiblePosition = 27
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn1, UltraGridColumn2, UltraGridColumn3, UltraGridColumn4, UltraGridColumn5, UltraGridColumn6, UltraGridColumn7, UltraGridColumn8, UltraGridColumn9, UltraGridColumn10, UltraGridColumn11, UltraGridColumn12, UltraGridColumn13, UltraGridColumn14, UltraGridColumn15, UltraGridColumn16, UltraGridColumn17, UltraGridColumn18, UltraGridColumn19, UltraGridColumn20, UltraGridColumn21, UltraGridColumn22, UltraGridColumn23, UltraGridColumn24, UltraGridColumn25, UltraGridColumn26, UltraGridColumn27, UltraGridColumn28, UltraGridColumn29})
        UltraGridBand1.Header.Caption = resources.GetString("resource.Caption")
        UltraGridBand1.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        UltraGridBand1.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[True]
        UltraGridBand1.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
        UltraGridBand1.Override.SummaryDisplayArea = Infragistics.Win.UltraWinGrid.SummaryDisplayAreas.Bottom
        UltraGridBand1.RowLayoutStyle = Infragistics.Win.UltraWinGrid.RowLayoutStyle.ColumnLayout
        resources.ApplyResources(Appearance51, "Appearance51")
        Appearance51.ForceApplyResources = ""
        SummarySettings1.Appearance = Appearance51
        SummarySettings1.DisplayFormat = "{0:#,##0}"
        resources.ApplyResources(Appearance52, "Appearance52")
        Appearance52.ForceApplyResources = ""
        SummarySettings1.GroupBySummaryValueAppearance = Appearance52
        resources.ApplyResources(Appearance53, "Appearance53")
        Appearance53.ForceApplyResources = ""
        SummarySettings2.Appearance = Appearance53
        SummarySettings2.DisplayFormat = "{0:#,##0}"
        resources.ApplyResources(Appearance54, "Appearance54")
        Appearance54.ForceApplyResources = ""
        SummarySettings2.GroupBySummaryValueAppearance = Appearance54
        resources.ApplyResources(Appearance61, "Appearance61")
        Appearance61.ForceApplyResources = ""
        SummarySettings3.Appearance = Appearance61
        SummarySettings3.DisplayFormat = "{0:#,##0}"
        resources.ApplyResources(Appearance62, "Appearance62")
        Appearance62.ForceApplyResources = ""
        SummarySettings3.GroupBySummaryValueAppearance = Appearance62
        resources.ApplyResources(Appearance63, "Appearance63")
        Appearance63.ForceApplyResources = ""
        SummarySettings4.Appearance = Appearance63
        SummarySettings4.DisplayFormat = "{0:#,##0}"
        SummarySettings4.GroupBySummaryValueAppearance = Appearance64
        resources.ApplyResources(Appearance65, "Appearance65")
        Appearance65.ForceApplyResources = ""
        SummarySettings5.Appearance = Appearance65
        SummarySettings5.DisplayFormat = "{0:#,##0}"
        SummarySettings5.GroupBySummaryValueAppearance = Appearance66
        resources.ApplyResources(Appearance67, "Appearance67")
        Appearance67.ForceApplyResources = ""
        SummarySettings6.Appearance = Appearance67
        SummarySettings6.DisplayFormat = "{0:#,##0}"
        SummarySettings6.GroupBySummaryValueAppearance = Appearance68
        UltraGridBand1.Summaries.AddRange(New Infragistics.Win.UltraWinGrid.SummarySettings() {SummarySettings1, SummarySettings2, SummarySettings3, SummarySettings4, SummarySettings5, SummarySettings6})
        resources.ApplyResources(UltraGridBand1, "UltraGridBand1")
        UltraGridColumn30.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn30.Header, "UltraGridColumn30.Header")
        UltraGridColumn30.Header.VisiblePosition = 1
        UltraGridColumn30.ForceApplyResources = "Header"
        UltraGridColumn31.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance69, "Appearance69")
        Appearance69.ForceApplyResources = ""
        UltraGridColumn31.CellAppearance = Appearance69
        resources.ApplyResources(UltraGridColumn31, "UltraGridColumn31")
        resources.ApplyResources(Appearance70, "Appearance70")
        Appearance70.ForceApplyResources = ""
        UltraGridColumn31.Header.Appearance = Appearance70
        resources.ApplyResources(UltraGridColumn31.Header, "UltraGridColumn31.Header")
        UltraGridColumn31.Header.VisiblePosition = 2
        UltraGridColumn31.Width = 100
        UltraGridColumn31.ForceApplyResources = "|Header"
        UltraGridColumn32.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn32.Header, "UltraGridColumn32.Header")
        UltraGridColumn32.Header.VisiblePosition = 0
        UltraGridColumn32.ForceApplyResources = "Header"
        UltraGridColumn33.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn33.Header, "UltraGridColumn33.Header")
        UltraGridColumn33.Header.VisiblePosition = 3
        UltraGridColumn33.ForceApplyResources = "Header"
        UltraGridColumn34.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn34.Header, "UltraGridColumn34.Header")
        UltraGridColumn34.Header.VisiblePosition = 4
        UltraGridColumn34.ForceApplyResources = "Header"
        UltraGridColumn35.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance71, "Appearance71")
        Appearance71.ForceApplyResources = ""
        UltraGridColumn35.Header.Appearance = Appearance71
        resources.ApplyResources(UltraGridColumn35.Header, "UltraGridColumn35.Header")
        UltraGridColumn35.Header.VisiblePosition = 5
        UltraGridColumn35.ForceApplyResources = "Header"
        UltraGridColumn36.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance72, "Appearance72")
        Appearance72.ForceApplyResources = ""
        UltraGridColumn36.CellAppearance = Appearance72
        resources.ApplyResources(Appearance73, "Appearance73")
        Appearance73.ForceApplyResources = ""
        UltraGridColumn36.Header.Appearance = Appearance73
        resources.ApplyResources(UltraGridColumn36.Header, "UltraGridColumn36.Header")
        UltraGridColumn36.Header.VisiblePosition = 6
        UltraGridColumn36.ForceApplyResources = "Header"
        UltraGridBand2.Columns.AddRange(New Object() {UltraGridColumn30, UltraGridColumn31, UltraGridColumn32, UltraGridColumn33, UltraGridColumn34, UltraGridColumn35, UltraGridColumn36})
        resources.ApplyResources(Appearance74, "Appearance74")
        Appearance74.ForceApplyResources = ""
        SummarySettings7.Appearance = Appearance74
        SummarySettings7.DisplayFormat = "{0:#,##0}"
        SummarySettings7.GroupBySummaryValueAppearance = Appearance75
        UltraGridBand2.Summaries.AddRange(New Infragistics.Win.UltraWinGrid.SummarySettings() {SummarySettings7})
        resources.ApplyResources(UltraGridBand2, "UltraGridBand2")
        UltraGridColumn37.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn37.Header, "UltraGridColumn37.Header")
        UltraGridColumn37.Header.VisiblePosition = 0
        UltraGridColumn37.Width = 105
        UltraGridColumn37.ForceApplyResources = "Header"
        UltraGridColumn38.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn38.Header, "UltraGridColumn38.Header")
        UltraGridColumn38.Header.VisiblePosition = 1
        UltraGridColumn38.Width = 202
        UltraGridColumn38.ForceApplyResources = "Header"
        UltraGridColumn39.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance76, "Appearance76")
        Appearance76.ForceApplyResources = ""
        UltraGridColumn39.CellAppearance = Appearance76
        resources.ApplyResources(UltraGridColumn39, "UltraGridColumn39")
        resources.ApplyResources(Appearance77, "Appearance77")
        Appearance77.ForceApplyResources = ""
        UltraGridColumn39.Header.Appearance = Appearance77
        resources.ApplyResources(UltraGridColumn39.Header, "UltraGridColumn39.Header")
        UltraGridColumn39.Header.VisiblePosition = 2
        UltraGridColumn39.Width = 113
        UltraGridColumn39.ForceApplyResources = "|Header"
        UltraGridColumn40.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance78, "Appearance78")
        Appearance78.ForceApplyResources = ""
        UltraGridColumn40.CellAppearance = Appearance78
        resources.ApplyResources(UltraGridColumn40, "UltraGridColumn40")
        resources.ApplyResources(Appearance79, "Appearance79")
        Appearance79.ForceApplyResources = ""
        UltraGridColumn40.Header.Appearance = Appearance79
        resources.ApplyResources(UltraGridColumn40.Header, "UltraGridColumn40.Header")
        UltraGridColumn40.Header.VisiblePosition = 4
        UltraGridColumn40.ForceApplyResources = "|Header"
        UltraGridColumn41.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance80, "Appearance80")
        Appearance80.ForceApplyResources = ""
        UltraGridColumn41.CellAppearance = Appearance80
        resources.ApplyResources(UltraGridColumn41, "UltraGridColumn41")
        resources.ApplyResources(Appearance81, "Appearance81")
        Appearance81.ForceApplyResources = ""
        UltraGridColumn41.Header.Appearance = Appearance81
        resources.ApplyResources(UltraGridColumn41.Header, "UltraGridColumn41.Header")
        UltraGridColumn41.Header.VisiblePosition = 5
        UltraGridColumn41.ForceApplyResources = "|Header"
        UltraGridColumn42.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance82, "Appearance82")
        Appearance82.ForceApplyResources = ""
        UltraGridColumn42.CellAppearance = Appearance82
        resources.ApplyResources(UltraGridColumn42, "UltraGridColumn42")
        resources.ApplyResources(Appearance83, "Appearance83")
        Appearance83.ForceApplyResources = ""
        UltraGridColumn42.Header.Appearance = Appearance83
        resources.ApplyResources(UltraGridColumn42.Header, "UltraGridColumn42.Header")
        UltraGridColumn42.Header.VisiblePosition = 6
        UltraGridColumn42.Width = 63
        UltraGridColumn42.ForceApplyResources = "|Header"
        UltraGridColumn43.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance84, "Appearance84")
        Appearance84.ForceApplyResources = ""
        UltraGridColumn43.CellAppearance = Appearance84
        resources.ApplyResources(UltraGridColumn43, "UltraGridColumn43")
        resources.ApplyResources(Appearance85, "Appearance85")
        Appearance85.ForceApplyResources = ""
        UltraGridColumn43.Header.Appearance = Appearance85
        resources.ApplyResources(UltraGridColumn43.Header, "UltraGridColumn43.Header")
        UltraGridColumn43.Header.VisiblePosition = 7
        UltraGridColumn43.Width = 118
        UltraGridColumn43.ForceApplyResources = "|Header"
        UltraGridColumn44.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance86, "Appearance86")
        Appearance86.ForceApplyResources = ""
        UltraGridColumn44.CellAppearance = Appearance86
        resources.ApplyResources(UltraGridColumn44, "UltraGridColumn44")
        resources.ApplyResources(Appearance87, "Appearance87")
        Appearance87.ForceApplyResources = ""
        UltraGridColumn44.Header.Appearance = Appearance87
        resources.ApplyResources(UltraGridColumn44.Header, "UltraGridColumn44.Header")
        UltraGridColumn44.Header.VisiblePosition = 9
        UltraGridColumn44.Width = 122
        UltraGridColumn44.ForceApplyResources = "|Header"
        UltraGridColumn45.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance88, "Appearance88")
        Appearance88.ForceApplyResources = ""
        UltraGridColumn45.CellAppearance = Appearance88
        resources.ApplyResources(UltraGridColumn45, "UltraGridColumn45")
        resources.ApplyResources(Appearance89, "Appearance89")
        Appearance89.ForceApplyResources = ""
        UltraGridColumn45.Header.Appearance = Appearance89
        resources.ApplyResources(UltraGridColumn45.Header, "UltraGridColumn45.Header")
        UltraGridColumn45.Header.VisiblePosition = 11
        UltraGridColumn45.Width = 71
        UltraGridColumn45.ForceApplyResources = "|Header"
        UltraGridColumn46.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance90, "Appearance90")
        Appearance90.ForceApplyResources = ""
        UltraGridColumn46.CellAppearance = Appearance90
        resources.ApplyResources(Appearance91, "Appearance91")
        Appearance91.ForceApplyResources = ""
        UltraGridColumn46.Header.Appearance = Appearance91
        resources.ApplyResources(UltraGridColumn46.Header, "UltraGridColumn46.Header")
        UltraGridColumn46.Header.VisiblePosition = 10
        UltraGridColumn46.Width = 95
        UltraGridColumn46.ForceApplyResources = "Header"
        UltraGridColumn47.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance92, "Appearance92")
        Appearance92.ForceApplyResources = ""
        UltraGridColumn47.Header.Appearance = Appearance92
        resources.ApplyResources(UltraGridColumn47.Header, "UltraGridColumn47.Header")
        UltraGridColumn47.Header.VisiblePosition = 14
        UltraGridColumn47.ForceApplyResources = "Header"
        UltraGridColumn48.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance93, "Appearance93")
        Appearance93.ForceApplyResources = ""
        UltraGridColumn48.CellAppearance = Appearance93
        resources.ApplyResources(UltraGridColumn48, "UltraGridColumn48")
        resources.ApplyResources(Appearance94, "Appearance94")
        Appearance94.ForceApplyResources = ""
        UltraGridColumn48.Header.Appearance = Appearance94
        resources.ApplyResources(UltraGridColumn48.Header, "UltraGridColumn48.Header")
        UltraGridColumn48.Header.VisiblePosition = 15
        UltraGridColumn48.ForceApplyResources = "|Header"
        UltraGridColumn49.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance95, "Appearance95")
        Appearance95.ForceApplyResources = ""
        UltraGridColumn49.CellAppearance = Appearance95
        resources.ApplyResources(UltraGridColumn49, "UltraGridColumn49")
        resources.ApplyResources(Appearance96, "Appearance96")
        Appearance96.ForceApplyResources = ""
        UltraGridColumn49.Header.Appearance = Appearance96
        resources.ApplyResources(UltraGridColumn49.Header, "UltraGridColumn49.Header")
        UltraGridColumn49.Header.VisiblePosition = 16
        UltraGridColumn49.ForceApplyResources = "|Header"
        UltraGridColumn50.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance97, "Appearance97")
        Appearance97.ForceApplyResources = ""
        UltraGridColumn50.CellAppearance = Appearance97
        resources.ApplyResources(UltraGridColumn50, "UltraGridColumn50")
        resources.ApplyResources(Appearance98, "Appearance98")
        Appearance98.ForceApplyResources = ""
        UltraGridColumn50.Header.Appearance = Appearance98
        resources.ApplyResources(UltraGridColumn50.Header, "UltraGridColumn50.Header")
        UltraGridColumn50.Header.VisiblePosition = 13
        UltraGridColumn50.ForceApplyResources = "|Header"
        UltraGridColumn51.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance99, "Appearance99")
        Appearance99.ForceApplyResources = ""
        UltraGridColumn51.CellAppearance = Appearance99
        resources.ApplyResources(UltraGridColumn51, "UltraGridColumn51")
        resources.ApplyResources(Appearance100, "Appearance100")
        Appearance100.ForceApplyResources = ""
        UltraGridColumn51.Header.Appearance = Appearance100
        resources.ApplyResources(UltraGridColumn51.Header, "UltraGridColumn51.Header")
        UltraGridColumn51.Header.VisiblePosition = 12
        UltraGridColumn51.Width = 81
        UltraGridColumn51.ForceApplyResources = "|Header"
        UltraGridColumn52.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn52, "UltraGridColumn52")
        resources.ApplyResources(UltraGridColumn52.Header, "UltraGridColumn52.Header")
        UltraGridColumn52.Header.VisiblePosition = 3
        UltraGridColumn52.Hidden = True
        UltraGridColumn52.ForceApplyResources = "|Header"
        UltraGridColumn53.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn53, "UltraGridColumn53")
        resources.ApplyResources(UltraGridColumn53.Header, "UltraGridColumn53.Header")
        UltraGridColumn53.Header.VisiblePosition = 8
        UltraGridColumn53.Width = 64
        UltraGridColumn53.ForceApplyResources = "|Header"
        UltraGridColumn54.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn54.Header, "UltraGridColumn54.Header")
        UltraGridColumn54.Header.VisiblePosition = 17
        UltraGridColumn54.Width = 114
        UltraGridColumn54.ForceApplyResources = "Header"
        UltraGridBand3.Columns.AddRange(New Object() {UltraGridColumn37, UltraGridColumn38, UltraGridColumn39, UltraGridColumn40, UltraGridColumn41, UltraGridColumn42, UltraGridColumn43, UltraGridColumn44, UltraGridColumn45, UltraGridColumn46, UltraGridColumn47, UltraGridColumn48, UltraGridColumn49, UltraGridColumn50, UltraGridColumn51, UltraGridColumn52, UltraGridColumn53, UltraGridColumn54})
        UltraGridBand3.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        resources.ApplyResources(Appearance101, "Appearance101")
        Appearance101.ForceApplyResources = ""
        SummarySettings8.Appearance = Appearance101
        SummarySettings8.DisplayFormat = "{0:#,##0}"
        SummarySettings8.GroupBySummaryValueAppearance = Appearance102
        resources.ApplyResources(Appearance103, "Appearance103")
        Appearance103.ForceApplyResources = ""
        SummarySettings9.Appearance = Appearance103
        SummarySettings9.DisplayFormat = "{0:#,##0}"
        SummarySettings9.GroupBySummaryValueAppearance = Appearance104
        resources.ApplyResources(Appearance105, "Appearance105")
        Appearance105.ForceApplyResources = ""
        SummarySettings10.Appearance = Appearance105
        SummarySettings10.DisplayFormat = "{0:#,##0}"
        SummarySettings10.GroupBySummaryValueAppearance = Appearance106
        resources.ApplyResources(Appearance107, "Appearance107")
        Appearance107.ForceApplyResources = ""
        SummarySettings11.Appearance = Appearance107
        SummarySettings11.DisplayFormat = "{0:#,##0}"
        SummarySettings11.GroupBySummaryValueAppearance = Appearance108
        resources.ApplyResources(Appearance109, "Appearance109")
        Appearance109.ForceApplyResources = ""
        SummarySettings12.Appearance = Appearance109
        SummarySettings12.DisplayFormat = "{0:#,##0}"
        SummarySettings12.GroupBySummaryValueAppearance = Appearance110
        resources.ApplyResources(Appearance111, "Appearance111")
        Appearance111.ForceApplyResources = ""
        SummarySettings13.Appearance = Appearance111
        SummarySettings13.DisplayFormat = "{0:#,##0}"
        SummarySettings13.GroupBySummaryValueAppearance = Appearance112
        UltraGridBand3.Summaries.AddRange(New Infragistics.Win.UltraWinGrid.SummarySettings() {SummarySettings8, SummarySettings9, SummarySettings10, SummarySettings11, SummarySettings12, SummarySettings13})
        resources.ApplyResources(UltraGridBand3, "UltraGridBand3")
        Me.grdConsultant.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Me.grdConsultant.DisplayLayout.BandsSerializer.Add(UltraGridBand2)
        Me.grdConsultant.DisplayLayout.BandsSerializer.Add(UltraGridBand3)
        Me.grdConsultant.DisplayLayout.InterBandSpacing = 10
        Appearance385.BackColor = System.Drawing.Color.Transparent
        resources.ApplyResources(Appearance385.FontData, "Appearance385.FontData")
        resources.ApplyResources(Appearance385, "Appearance385")
        Appearance385.ForceApplyResources = "FontData|"
        Me.grdConsultant.DisplayLayout.Override.CardAreaAppearance = Appearance385
        Appearance386.BackColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance386.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Appearance386.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance386.ForeColor = System.Drawing.Color.Black
        resources.ApplyResources(Appearance386, "Appearance386")
        Appearance386.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        resources.ApplyResources(Appearance386.FontData, "Appearance386.FontData")
        Appearance386.ForceApplyResources = "FontData|"
        Me.grdConsultant.DisplayLayout.Override.HeaderAppearance = Appearance386
        Appearance387.BorderColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        resources.ApplyResources(Appearance387.FontData, "Appearance387.FontData")
        resources.ApplyResources(Appearance387, "Appearance387")
        Appearance387.ForceApplyResources = "FontData|"
        Me.grdConsultant.DisplayLayout.Override.RowAppearance = Appearance387
        Appearance388.BackColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance388.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Appearance388.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance388.FontData, "Appearance388.FontData")
        resources.ApplyResources(Appearance388, "Appearance388")
        Appearance388.ForceApplyResources = "FontData|"
        Me.grdConsultant.DisplayLayout.Override.RowSelectorAppearance = Appearance388
        Me.grdConsultant.DisplayLayout.Override.RowSelectorWidth = 12
        Me.grdConsultant.DisplayLayout.Override.RowSpacingBefore = 2
        Appearance389.BackColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Appearance389.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance389.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance389.ForeColor = System.Drawing.Color.Black
        resources.ApplyResources(Appearance389.FontData, "Appearance389.FontData")
        resources.ApplyResources(Appearance389, "Appearance389")
        Appearance389.ForceApplyResources = "FontData|"
        Me.grdConsultant.DisplayLayout.Override.SelectedRowAppearance = Appearance389
        Me.grdConsultant.DisplayLayout.RowConnectorColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Me.grdConsultant.DisplayLayout.RowConnectorStyle = Infragistics.Win.UltraWinGrid.RowConnectorStyle.Solid
        resources.ApplyResources(Me.grdConsultant, "grdConsultant")
        Me.grdConsultant.Name = "grdConsultant"
        '
        'pnlManager
        '
        Me.pnlManager.Controls.Add(Me.grdManager)
        Me.pnlManager.Controls.Add(Me.Panel2)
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
        UltraGridColumn55.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn55.Header.VisiblePosition = 0
        UltraGridColumn55.RowLayoutColumnInfo.OriginX = 2
        UltraGridColumn55.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn55.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn55.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn55.Width = 124
        UltraGridColumn56.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn56.Header.VisiblePosition = 1
        UltraGridColumn56.Hidden = True
        UltraGridColumn56.RowLayoutColumnInfo.OriginX = 4
        UltraGridColumn56.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn56.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn56.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn56.Width = 87
        UltraGridColumn57.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn57.Header.VisiblePosition = 2
        UltraGridColumn57.Hidden = True
        UltraGridColumn57.RowLayoutColumnInfo.OriginX = 6
        UltraGridColumn57.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn57.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn57.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn57.Width = 125
        UltraGridColumn58.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn58.Header.VisiblePosition = 6
        UltraGridColumn58.Hidden = True
        UltraGridColumn58.RowLayoutColumnInfo.OriginX = 14
        UltraGridColumn58.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn58.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn58.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn58.Width = 100
        UltraGridColumn59.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn59.Header.VisiblePosition = 8
        UltraGridColumn59.Hidden = True
        UltraGridColumn59.RowLayoutColumnInfo.OriginX = 18
        UltraGridColumn59.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn59.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn59.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn59.Width = 54
        UltraGridColumn60.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn60.Header.VisiblePosition = 9
        UltraGridColumn60.RowLayoutColumnInfo.OriginX = 20
        UltraGridColumn60.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn60.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(93, 0)
        UltraGridColumn60.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn60.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn60.Width = 91
        UltraGridColumn61.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn61.Header.VisiblePosition = 5
        UltraGridColumn61.Hidden = True
        UltraGridColumn61.RowLayoutColumnInfo.OriginX = 12
        UltraGridColumn61.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn61.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn61.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn61.Width = 61
        UltraGridColumn62.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn62.Header.VisiblePosition = 3
        UltraGridColumn62.Hidden = True
        UltraGridColumn62.RowLayoutColumnInfo.OriginX = 8
        UltraGridColumn62.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn62.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn62.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn63.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn63.Header.VisiblePosition = 4
        UltraGridColumn63.Hidden = True
        UltraGridColumn63.RowLayoutColumnInfo.OriginX = 10
        UltraGridColumn63.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn63.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn63.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn63.Width = 69
        UltraGridColumn64.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn64.Header.VisiblePosition = 7
        UltraGridColumn64.RowLayoutColumnInfo.OriginX = 16
        UltraGridColumn64.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn64.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn64.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn65.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn65.Header.VisiblePosition = 10
        UltraGridColumn65.RowLayoutColumnInfo.OriginX = 0
        UltraGridColumn65.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn65.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(85, 0)
        UltraGridColumn65.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn65.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn66.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn66.Header.VisiblePosition = 11
        UltraGridColumn66.Hidden = True
        UltraGridColumn67.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn67.Header.VisiblePosition = 12
        UltraGridColumn68.Header.VisiblePosition = 13
        UltraGridBand4.Columns.AddRange(New Object() {UltraGridColumn55, UltraGridColumn56, UltraGridColumn57, UltraGridColumn58, UltraGridColumn59, UltraGridColumn60, UltraGridColumn61, UltraGridColumn62, UltraGridColumn63, UltraGridColumn64, UltraGridColumn65, UltraGridColumn66, UltraGridColumn67, UltraGridColumn68})
        UltraGridBand4.Header.Caption = resources.GetString("resource.Caption1")
        UltraGridBand4.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        UltraGridBand4.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[True]
        UltraGridBand4.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
        UltraGridBand4.Override.SummaryDisplayArea = Infragistics.Win.UltraWinGrid.SummaryDisplayAreas.Bottom
        UltraGridBand4.RowLayoutStyle = Infragistics.Win.UltraWinGrid.RowLayoutStyle.ColumnLayout
        SummarySettings14.DisplayFormat = "{0:#,##0}"
        SummarySettings14.GroupBySummaryValueAppearance = Appearance113
        SummarySettings15.DisplayFormat = "{0:#,##0}"
        SummarySettings15.GroupBySummaryValueAppearance = Appearance114
        UltraGridBand4.Summaries.AddRange(New Infragistics.Win.UltraWinGrid.SummarySettings() {SummarySettings14, SummarySettings15})
        resources.ApplyResources(UltraGridBand4, "UltraGridBand4")
        UltraGridColumn69.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn69.Header.VisiblePosition = 0
        UltraGridColumn70.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn70.Header.VisiblePosition = 1
        UltraGridColumn71.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn71.Header.VisiblePosition = 2
        UltraGridColumn72.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn72.Header.VisiblePosition = 4
        UltraGridColumn73.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn73.Header.VisiblePosition = 3
        UltraGridColumn74.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn74.Header.VisiblePosition = 5
        UltraGridColumn75.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn75.Header.VisiblePosition = 6
        UltraGridColumn76.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn76.Header.VisiblePosition = 7
        UltraGridBand5.Columns.AddRange(New Object() {UltraGridColumn69, UltraGridColumn70, UltraGridColumn71, UltraGridColumn72, UltraGridColumn73, UltraGridColumn74, UltraGridColumn75, UltraGridColumn76})
        UltraGridBand5.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        SummarySettings16.DisplayFormat = "{0:#,##0}"
        SummarySettings16.GroupBySummaryValueAppearance = Appearance115
        SummarySettings17.DisplayFormat = "{0:#,##0}"
        SummarySettings17.GroupBySummaryValueAppearance = Appearance116
        SummarySettings18.DisplayFormat = "{0:#,##0}"
        SummarySettings18.GroupBySummaryValueAppearance = Appearance117
        SummarySettings19.DisplayFormat = "{0:#,##0}"
        SummarySettings19.GroupBySummaryValueAppearance = Appearance118
        UltraGridBand5.Summaries.AddRange(New Infragistics.Win.UltraWinGrid.SummarySettings() {SummarySettings16, SummarySettings17, SummarySettings18, SummarySettings19})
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
        UltraDataColumn71.DataType = GetType(Integer)
        UltraDataColumn72.DataType = GetType(Integer)
        UltraDataColumn73.DataType = GetType(Integer)
        UltraDataColumn74.DefaultValue = "0"
        UltraDataColumn75.DataType = GetType(Integer)
        UltraDataBand4.Columns.AddRange(New Object() {UltraDataColumn68, UltraDataColumn69, UltraDataColumn70, UltraDataColumn71, UltraDataColumn72, UltraDataColumn73, UltraDataColumn74, UltraDataColumn75})
        Me.dsManager.Band.ChildBands.AddRange(New Object() {UltraDataBand4})
        UltraDataColumn76.DataType = GetType(Date)
        UltraDataColumn79.DataType = GetType(Integer)
        UltraDataColumn80.DataType = GetType(Double)
        UltraDataColumn81.DataType = GetType(Integer)
        UltraDataColumn81.DefaultValue = 0
        UltraDataColumn83.DataType = GetType(Integer)
        UltraDataColumn84.DataType = GetType(Integer)
        UltraDataColumn85.DataType = GetType(Integer)
        Me.dsManager.Band.Columns.AddRange(New Object() {UltraDataColumn76, UltraDataColumn77, UltraDataColumn78, UltraDataColumn79, UltraDataColumn80, UltraDataColumn81, UltraDataColumn82, UltraDataColumn83, UltraDataColumn84, UltraDataColumn85, UltraDataColumn86, UltraDataColumn87, UltraDataColumn88})
        Me.dsManager.Band.Key = "transferList"
        '
        'Panel2
        '
        resources.ApplyResources(Me.Panel2, "Panel2")
        Me.Panel2.Name = "Panel2"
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
        'UltraSplitter1
        '
        Me.UltraSplitter1.BackColor = System.Drawing.SystemColors.Control
        resources.ApplyResources(Me.UltraSplitter1, "UltraSplitter1")
        Me.UltraSplitter1.Name = "UltraSplitter1"
        Me.UltraSplitter1.RestoreExtent = 0
        '
        'grdAnesthesia
        '
        Me.grdAnesthesia.DataSource = Me.dsAnesthesia
        Appearance124.BackColor = System.Drawing.Color.White
        Appearance124.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance124.BackGradientStyle = Infragistics.Win.GradientStyle.ForwardDiagonal
        resources.ApplyResources(Appearance124, "Appearance124")
        resources.ApplyResources(Appearance124.FontData, "Appearance124.FontData")
        Appearance124.ForceApplyResources = "FontData|"
        Me.grdAnesthesia.DisplayLayout.Appearance = Appearance124
        UltraGridColumn77.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn77.Header, "UltraGridColumn77.Header")
        UltraGridColumn77.Header.VisiblePosition = 0
        UltraGridColumn77.RowLayoutColumnInfo.OriginX = 0
        UltraGridColumn77.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn77.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(143, 0)
        UltraGridColumn77.RowLayoutColumnInfo.PreferredLabelSize = New System.Drawing.Size(0, 38)
        UltraGridColumn77.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn77.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn77.ForceApplyResources = "Header"
        UltraGridColumn78.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn78.Header, "UltraGridColumn78.Header")
        UltraGridColumn78.Header.VisiblePosition = 3
        UltraGridColumn78.RowLayoutColumnInfo.OriginX = 2
        UltraGridColumn78.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn78.RowLayoutColumnInfo.PreferredLabelSize = New System.Drawing.Size(0, 38)
        UltraGridColumn78.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn78.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn78.ForceApplyResources = "Header"
        UltraGridColumn79.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance119, "Appearance119")
        Appearance119.ForceApplyResources = ""
        UltraGridColumn79.CellAppearance = Appearance119
        resources.ApplyResources(UltraGridColumn79, "UltraGridColumn79")
        resources.ApplyResources(Appearance120, "Appearance120")
        Appearance120.ForceApplyResources = ""
        UltraGridColumn79.Header.Appearance = Appearance120
        resources.ApplyResources(UltraGridColumn79.Header, "UltraGridColumn79.Header")
        UltraGridColumn79.Header.VisiblePosition = 1
        UltraGridColumn79.RowLayoutColumnInfo.OriginX = 4
        UltraGridColumn79.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn79.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(98, 0)
        UltraGridColumn79.RowLayoutColumnInfo.PreferredLabelSize = New System.Drawing.Size(0, 38)
        UltraGridColumn79.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn79.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn79.ForceApplyResources = "|Header"
        UltraGridColumn80.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance121, "Appearance121")
        Appearance121.ForceApplyResources = ""
        UltraGridColumn80.CellAppearance = Appearance121
        resources.ApplyResources(UltraGridColumn80, "UltraGridColumn80")
        resources.ApplyResources(Appearance122, "Appearance122")
        Appearance122.ForceApplyResources = ""
        UltraGridColumn80.Header.Appearance = Appearance122
        resources.ApplyResources(UltraGridColumn80.Header, "UltraGridColumn80.Header")
        UltraGridColumn80.Header.VisiblePosition = 2
        UltraGridColumn80.RowLayoutColumnInfo.OriginX = 6
        UltraGridColumn80.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn80.RowLayoutColumnInfo.PreferredLabelSize = New System.Drawing.Size(0, 38)
        UltraGridColumn80.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn80.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn80.ForceApplyResources = "|Header"
        UltraGridColumn81.Header.VisiblePosition = 4
        UltraGridBand6.Columns.AddRange(New Object() {UltraGridColumn77, UltraGridColumn78, UltraGridColumn79, UltraGridColumn80, UltraGridColumn81})
        UltraGridBand6.Header.Caption = resources.GetString("resource.Caption2")
        UltraGridBand6.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        UltraGridBand6.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[True]
        UltraGridBand6.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
        UltraGridBand6.Override.SummaryDisplayArea = Infragistics.Win.UltraWinGrid.SummaryDisplayAreas.Bottom
        UltraGridBand6.RowLayoutStyle = Infragistics.Win.UltraWinGrid.RowLayoutStyle.ColumnLayout
        resources.ApplyResources(Appearance123, "Appearance123")
        Appearance123.ForceApplyResources = ""
        SummarySettings20.Appearance = Appearance123
        SummarySettings20.DisplayFormat = "{0:#,##0}"
        resources.ApplyResources(Appearance125, "Appearance125")
        Appearance125.ForceApplyResources = ""
        SummarySettings20.GroupBySummaryValueAppearance = Appearance125
        resources.ApplyResources(Appearance126, "Appearance126")
        Appearance126.ForceApplyResources = ""
        SummarySettings21.Appearance = Appearance126
        SummarySettings21.DisplayFormat = "{0:#,##0}"
        resources.ApplyResources(Appearance127, "Appearance127")
        Appearance127.ForceApplyResources = ""
        SummarySettings21.GroupBySummaryValueAppearance = Appearance127
        UltraGridBand6.Summaries.AddRange(New Infragistics.Win.UltraWinGrid.SummarySettings() {SummarySettings20, SummarySettings21})
        resources.ApplyResources(UltraGridBand6, "UltraGridBand6")
        UltraGridColumn82.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn82.Header, "UltraGridColumn82.Header")
        UltraGridColumn82.Header.VisiblePosition = 0
        UltraGridColumn82.ForceApplyResources = "Header"
        UltraGridColumn83.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn83.Header, "UltraGridColumn83.Header")
        UltraGridColumn83.Header.VisiblePosition = 1
        UltraGridColumn83.Width = 264
        UltraGridColumn83.ForceApplyResources = "Header"
        UltraGridColumn84.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance128, "Appearance128")
        Appearance128.ForceApplyResources = ""
        UltraGridColumn84.CellAppearance = Appearance128
        resources.ApplyResources(UltraGridColumn84, "UltraGridColumn84")
        resources.ApplyResources(Appearance129, "Appearance129")
        Appearance129.ForceApplyResources = ""
        UltraGridColumn84.Header.Appearance = Appearance129
        resources.ApplyResources(UltraGridColumn84.Header, "UltraGridColumn84.Header")
        UltraGridColumn84.Header.VisiblePosition = 2
        UltraGridColumn84.ForceApplyResources = "|Header"
        UltraGridColumn85.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance130, "Appearance130")
        Appearance130.ForceApplyResources = ""
        UltraGridColumn85.CellAppearance = Appearance130
        resources.ApplyResources(UltraGridColumn85, "UltraGridColumn85")
        resources.ApplyResources(Appearance131, "Appearance131")
        Appearance131.ForceApplyResources = ""
        UltraGridColumn85.Header.Appearance = Appearance131
        resources.ApplyResources(UltraGridColumn85.Header, "UltraGridColumn85.Header")
        UltraGridColumn85.Header.VisiblePosition = 3
        UltraGridColumn85.ForceApplyResources = "|Header"
        UltraGridColumn86.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance132, "Appearance132")
        Appearance132.ForceApplyResources = ""
        UltraGridColumn86.CellAppearance = Appearance132
        resources.ApplyResources(UltraGridColumn86, "UltraGridColumn86")
        resources.ApplyResources(Appearance133, "Appearance133")
        Appearance133.ForceApplyResources = ""
        UltraGridColumn86.Header.Appearance = Appearance133
        resources.ApplyResources(UltraGridColumn86.Header, "UltraGridColumn86.Header")
        UltraGridColumn86.Header.VisiblePosition = 4
        UltraGridColumn86.ForceApplyResources = "|Header"
        UltraGridColumn87.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance134, "Appearance134")
        Appearance134.ForceApplyResources = ""
        UltraGridColumn87.CellAppearance = Appearance134
        resources.ApplyResources(UltraGridColumn87, "UltraGridColumn87")
        resources.ApplyResources(Appearance135, "Appearance135")
        Appearance135.ForceApplyResources = ""
        UltraGridColumn87.Header.Appearance = Appearance135
        resources.ApplyResources(UltraGridColumn87.Header, "UltraGridColumn87.Header")
        UltraGridColumn87.Header.VisiblePosition = 5
        UltraGridColumn87.ForceApplyResources = "|Header"
        UltraGridBand7.Columns.AddRange(New Object() {UltraGridColumn82, UltraGridColumn83, UltraGridColumn84, UltraGridColumn85, UltraGridColumn86, UltraGridColumn87})
        resources.ApplyResources(Appearance136, "Appearance136")
        Appearance136.ForceApplyResources = ""
        SummarySettings22.Appearance = Appearance136
        SummarySettings22.DisplayFormat = "{0:#,##0}"
        SummarySettings22.GroupBySummaryValueAppearance = Appearance137
        resources.ApplyResources(Appearance138, "Appearance138")
        Appearance138.ForceApplyResources = ""
        SummarySettings23.Appearance = Appearance138
        SummarySettings23.DisplayFormat = "{0:#,##0}"
        SummarySettings23.GroupBySummaryValueAppearance = Appearance139
        UltraGridBand7.Summaries.AddRange(New Infragistics.Win.UltraWinGrid.SummarySettings() {SummarySettings22, SummarySettings23})
        resources.ApplyResources(UltraGridBand7, "UltraGridBand7")
        Me.grdAnesthesia.DisplayLayout.BandsSerializer.Add(UltraGridBand6)
        Me.grdAnesthesia.DisplayLayout.BandsSerializer.Add(UltraGridBand7)
        Me.grdAnesthesia.DisplayLayout.InterBandSpacing = 10
        Appearance143.BackColor = System.Drawing.Color.Transparent
        resources.ApplyResources(Appearance143.FontData, "Appearance143.FontData")
        resources.ApplyResources(Appearance143, "Appearance143")
        Appearance143.ForceApplyResources = "FontData|"
        Me.grdAnesthesia.DisplayLayout.Override.CardAreaAppearance = Appearance143
        Appearance144.BackColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance144.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Appearance144.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance144.ForeColor = System.Drawing.Color.Black
        resources.ApplyResources(Appearance144, "Appearance144")
        Appearance144.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        resources.ApplyResources(Appearance144.FontData, "Appearance144.FontData")
        Appearance144.ForceApplyResources = "FontData|"
        Me.grdAnesthesia.DisplayLayout.Override.HeaderAppearance = Appearance144
        Appearance145.BorderColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        resources.ApplyResources(Appearance145.FontData, "Appearance145.FontData")
        resources.ApplyResources(Appearance145, "Appearance145")
        Appearance145.ForceApplyResources = "FontData|"
        Me.grdAnesthesia.DisplayLayout.Override.RowAppearance = Appearance145
        Appearance146.BackColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance146.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Appearance146.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance146.FontData, "Appearance146.FontData")
        resources.ApplyResources(Appearance146, "Appearance146")
        Appearance146.ForceApplyResources = "FontData|"
        Me.grdAnesthesia.DisplayLayout.Override.RowSelectorAppearance = Appearance146
        Me.grdAnesthesia.DisplayLayout.Override.RowSelectorWidth = 12
        Me.grdAnesthesia.DisplayLayout.Override.RowSpacingBefore = 2
        Appearance147.BackColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Appearance147.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance147.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance147.ForeColor = System.Drawing.Color.Black
        resources.ApplyResources(Appearance147.FontData, "Appearance147.FontData")
        resources.ApplyResources(Appearance147, "Appearance147")
        Appearance147.ForceApplyResources = "FontData|"
        Me.grdAnesthesia.DisplayLayout.Override.SelectedRowAppearance = Appearance147
        Me.grdAnesthesia.DisplayLayout.RowConnectorColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Me.grdAnesthesia.DisplayLayout.RowConnectorStyle = Infragistics.Win.UltraWinGrid.RowConnectorStyle.Solid
        resources.ApplyResources(Me.grdAnesthesia, "grdAnesthesia")
        Me.grdAnesthesia.Name = "grdAnesthesia"
        '
        'dsAnesthesia
        '
        UltraDataColumn91.DataType = GetType(Integer)
        UltraDataColumn92.DataType = GetType(Decimal)
        UltraDataColumn93.DataType = GetType(Decimal)
        UltraDataColumn94.DataType = GetType(Integer)
        UltraDataBand5.Columns.AddRange(New Object() {UltraDataColumn89, UltraDataColumn90, UltraDataColumn91, UltraDataColumn92, UltraDataColumn93, UltraDataColumn94})
        Me.dsAnesthesia.Band.ChildBands.AddRange(New Object() {UltraDataBand5})
        UltraDataColumn97.DataType = GetType(Integer)
        UltraDataColumn98.DataType = GetType(Integer)
        Me.dsAnesthesia.Band.Columns.AddRange(New Object() {UltraDataColumn95, UltraDataColumn96, UltraDataColumn97, UltraDataColumn98})
        Me.dsAnesthesia.Band.Key = "Anesthesia"
        '
        'pnlTop
        '
        Me.pnlTop.Controls.Add(Me.grdConsultant)
        resources.ApplyResources(Me.pnlTop, "pnlTop")
        Me.pnlTop.Name = "pnlTop"
        '
        'pnlBottom
        '
        Me.pnlBottom.Controls.Add(Me.grdAnesthesia)
        Me.pnlBottom.Controls.Add(Me.Panel5)
        resources.ApplyResources(Me.pnlBottom, "pnlBottom")
        Me.pnlBottom.Name = "pnlBottom"
        '
        'Panel5
        '
        Me.Panel5.Controls.Add(Me.lblIndNet)
        Me.Panel5.Controls.Add(Me.UltraLabel10)
        resources.ApplyResources(Me.Panel5, "Panel5")
        Me.Panel5.Name = "Panel5"
        '
        'lblIndNet
        '
        resources.ApplyResources(Appearance8, "Appearance8")
        resources.ApplyResources(Appearance8.FontData, "Appearance8.FontData")
        Appearance8.ForceApplyResources = "FontData|"
        Me.lblIndNet.Appearance = Appearance8
        resources.ApplyResources(Me.lblIndNet, "lblIndNet")
        Me.lblIndNet.Name = "lblIndNet"
        '
        'UltraLabel10
        '
        resources.ApplyResources(Appearance9, "Appearance9")
        resources.ApplyResources(Appearance9.FontData, "Appearance9.FontData")
        Appearance9.ForceApplyResources = "FontData|"
        Me.UltraLabel10.Appearance = Appearance9
        resources.ApplyResources(Me.UltraLabel10, "UltraLabel10")
        Me.UltraLabel10.Name = "UltraLabel10"
        '
        'ucSaleWeights
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.pnlTop)
        Me.Controls.Add(Me.UltraSplitter1)
        Me.Controls.Add(Me.pnlManager)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.pnlBottom)
        Me.Name = "ucSaleWeights"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.cboPerformType, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cboOrdCustType, System.ComponentModel.ISupportInitialize).EndInit()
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
        CType(Me.grdAnesthesia, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsAnesthesia, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlTop.ResumeLayout(False)
        Me.pnlBottom.ResumeLayout(False)
        Me.Panel5.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents lblSaleCaption As Infragistics.Win.Misc.UltraLabel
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
    Friend WithEvents cboOrdCustType As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraSplitter1 As Infragistics.Win.Misc.UltraSplitter
    Friend WithEvents grdAnesthesia As UltraGrid
    Friend WithEvents dsAnesthesia As UltraDataSource
    Friend WithEvents Panel2 As Panel
    Friend WithEvents pnlTop As Panel
    Friend WithEvents pnlBottom As Panel
    Friend WithEvents Panel5 As Panel
    Friend WithEvents lblIndNet As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel10 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents cboPerformType As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel11 As Infragistics.Win.Misc.UltraLabel
End Class
