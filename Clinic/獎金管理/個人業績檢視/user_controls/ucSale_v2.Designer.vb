<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ucSale_v2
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ucSale_v2))
        Dim ValueListItem1 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem2 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem3 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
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
        Dim UltraDataColumn42 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payment_adj")
        Dim UltraDataColumn43 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("reviewed")
        Dim UltraDataColumn44 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("booked")
        Dim UltraDataColumn45 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("shared_payment")
        Dim UltraDataColumn46 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("perc_ord")
        Dim UltraDataColumn47 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("amt_aft_ord")
        Dim UltraDataColumn48 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("amt_aft_item")
        Dim UltraDataColumn49 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("amt_aft_adj")
        Dim UltraDataColumn50 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("divided_count")
        Dim UltraDataColumn51 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("total_bonus")
        Dim UltraDataColumn52 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("referral_name")
        Dim UltraDataColumn53 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("amt_aft_tsf")
        Dim UltraDataColumn54 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("op_adj")
        Dim UltraDataColumn55 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("NewCustOrder")
        Dim UltraDataColumn56 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("FromEditor")
        Dim UltraDataColumn57 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("AdjustAnesthesiaCost")
        Dim Appearance297 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("transferList", -1)
        Dim UltraGridColumn78 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payment_date")
        Dim UltraGridColumn79 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name")
        Dim UltraGridColumn80 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
        Dim UltraGridColumn81 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ord_sale")
        Dim Appearance136 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance137 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn82 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payment")
        Dim Appearance138 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance139 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn83 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payment_adj")
        Dim Appearance140 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance141 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn84 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("reviewed")
        Dim Appearance148 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance149 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn85 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("booked")
        Dim Appearance150 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn86 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("shared_payment")
        Dim Appearance151 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance152 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn87 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("perc_ord")
        Dim Appearance153 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance154 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn88 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("amt_aft_ord")
        Dim Appearance155 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance156 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn89 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("amt_aft_item")
        Dim Appearance157 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance158 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn90 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("amt_aft_adj")
        Dim Appearance159 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance160 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn91 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("divided_count")
        Dim Appearance161 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance162 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn92 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("total_bonus")
        Dim Appearance170 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance171 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn93 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("referral_name")
        Dim UltraGridColumn94 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("amt_aft_tsf")
        Dim Appearance172 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance173 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn95 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("op_adj")
        Dim Appearance174 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance175 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn96 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("NewCustOrder")
        Dim UltraGridColumn97 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("FromEditor")
        Dim Appearance176 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance177 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn98 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("AdjustAnesthesiaCost")
        Dim Appearance178 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance179 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn99 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payments")
        Dim UltraGridColumn100 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("detail")
        Dim SummarySettings1 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "amt_aft_item", 11, True, "transferList", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "amt_aft_item", 11, True)
        Dim Appearance180 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance181 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings2 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "amt_aft_ord", 10, True, "transferList", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "amt_aft_ord", 10, True)
        Dim Appearance182 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance183 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings3 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "ord_sale", 3, True, "transferList", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "ord_sale", 3, True)
        Dim Appearance184 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance185 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings4 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "shared_payment", 8, True, "transferList", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, Nothing, -1, False)
        Dim Appearance186 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance187 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings5 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "payment", 4, True, "transferList", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, Nothing, -1, False)
        Dim Appearance188 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance189 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings6 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "amt_aft_tsf", 16, True, "transferList", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "amt_aft_tsf", 16, True)
        Dim Appearance190 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance191 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings7 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "amt_aft_adj", 12, True, "transferList", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "amt_aft_adj", 12, True)
        Dim Appearance192 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance193 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings8 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "op_adj", 17, True, "transferList", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "op_adj", 17, True)
        Dim Appearance194 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance195 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings9 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "payment_adj", 5, True, "transferList", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "payment_adj", 5, True)
        Dim Appearance196 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance197 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings10 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "AdjustAnesthesiaCost", 20, True, "transferList", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "AdjustAnesthesiaCost", 20, True)
        Dim Appearance198 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance199 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand2 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("payments", 0)
        Dim UltraGridColumn101 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payment_type")
        Dim UltraGridColumn102 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payment")
        Dim Appearance200 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance201 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn103 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_date")
        Dim UltraGridColumn104 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_name")
        Dim UltraGridColumn105 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("booked_date")
        Dim UltraGridColumn106 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_shared_payment")
        Dim Appearance202 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn107 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_reviewed")
        Dim Appearance203 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance204 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings11 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "payment", 1, True, "payments", 1, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, Nothing, -1, False)
        Dim Appearance205 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance206 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand3 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("detail", 0)
        Dim UltraGridColumn108 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod_no")
        Dim UltraGridColumn109 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod_name")
        Dim UltraGridColumn110 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("shared_payment")
        Dim Appearance207 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance208 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn111 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("perc_ord")
        Dim Appearance209 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance210 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn112 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("amt_aft_ord")
        Dim Appearance211 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance212 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn113 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("perc_item")
        Dim Appearance213 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance214 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn114 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("amt_aft_item")
        Dim Appearance215 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance216 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn115 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("perc_adj")
        Dim Appearance217 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance218 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn116 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("amt_aft_adj")
        Dim Appearance219 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance220 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn117 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("has_tsf")
        Dim Appearance221 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn118 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("perc_tsf")
        Dim Appearance222 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance223 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn119 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("amt_aft_tsf")
        Dim Appearance224 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance225 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn120 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("op_adj")
        Dim Appearance226 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance227 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn121 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("perc_op_adj")
        Dim Appearance228 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance229 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings12 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "shared_payment", 2, True, "detail", 2, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, Nothing, -1, False)
        Dim Appearance230 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance231 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings13 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "amt_aft_ord", 4, True, "detail", 2, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, Nothing, -1, False)
        Dim Appearance232 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance233 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings14 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "amt_aft_item", 6, True, "detail", 2, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, Nothing, -1, False)
        Dim Appearance234 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance235 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings15 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "amt_aft_tsf", 11, True, "detail", 2, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "amt_aft_tsf", 11, True)
        Dim Appearance236 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance237 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings16 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "amt_aft_adj", 8, True, "detail", 2, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "amt_aft_adj", 8, True)
        Dim Appearance238 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance239 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance385 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance386 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance387 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance388 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance389 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance55 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand4 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("transferList", -1)
        Dim UltraGridColumn122 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payment_date")
        Dim UltraGridColumn123 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name")
        Dim UltraGridColumn124 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
        Dim UltraGridColumn125 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("real_receiving")
        Dim UltraGridColumn126 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("perc")
        Dim UltraGridColumn127 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("bonus")
        Dim UltraGridColumn128 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("btypeName")
        Dim UltraGridColumn129 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ord_real_receiving")
        Dim UltraGridColumn130 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("divided_count")
        Dim UltraGridColumn131 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("total_bonus")
        Dim UltraGridColumn132 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("position")
        Dim UltraGridColumn133 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("btype")
        Dim UltraGridColumn134 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("emp_name")
        Dim UltraGridColumn135 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("detail")
        Dim SummarySettings17 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "bonus", 5, True, "transferList", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, Nothing, -1, False)
        Dim Appearance240 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings18 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "total_bonus", 9, True, "transferList", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, Nothing, -1, False)
        Dim Appearance241 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand5 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("detail", 0)
        Dim UltraGridColumn136 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payment_date", -1, Nothing, 0, Infragistics.Win.UltraWinGrid.SortIndicator.Ascending, False)
        Dim UltraGridColumn137 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name")
        Dim UltraGridColumn138 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
        Dim UltraGridColumn139 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_price")
        Dim UltraGridColumn140 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ord_real_receiving")
        Dim UltraGridColumn141 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("item_real_receiving")
        Dim UltraGridColumn142 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("perc")
        Dim UltraGridColumn143 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("calc_real_receiving")
        Dim SummarySettings19 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "calc_real_receiving", 7, True, "detail", 1, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "calc_real_receiving", 7, True)
        Dim Appearance242 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings20 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "item_real_receiving", 5, True, "detail", 1, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "item_real_receiving", 5, True)
        Dim Appearance243 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings21 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "ord_real_receiving", 4, True, "detail", 1, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "ord_real_receiving", 4, True)
        Dim Appearance244 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings22 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "sale_price", 3, True, "detail", 1, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "sale_price", 3, True)
        Dim Appearance245 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance56 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance57 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance58 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance59 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance60 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataBand4 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("detail")
        Dim UltraDataColumn58 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payment_date")
        Dim UltraDataColumn59 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn60 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn61 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_price")
        Dim UltraDataColumn62 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ord_real_receiving")
        Dim UltraDataColumn63 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("item_real_receiving")
        Dim UltraDataColumn64 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("perc")
        Dim UltraDataColumn65 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("calc_real_receiving")
        Dim UltraDataColumn66 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payment_date")
        Dim UltraDataColumn67 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn68 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn69 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("real_receiving")
        Dim UltraDataColumn70 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("perc")
        Dim UltraDataColumn71 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("bonus")
        Dim UltraDataColumn72 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("btypeName")
        Dim UltraDataColumn73 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ord_real_receiving")
        Dim UltraDataColumn74 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("divided_count")
        Dim UltraDataColumn75 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("total_bonus")
        Dim UltraDataColumn76 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("position")
        Dim UltraDataColumn77 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("btype")
        Dim UltraDataColumn78 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("emp_name")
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
        Dim UltraGridColumn144 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
        Dim UltraGridColumn145 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name")
        Dim UltraGridColumn146 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("anesthesia_cost")
        Dim Appearance246 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance247 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn147 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("adj_anesthesia_cost")
        Dim Appearance248 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance249 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn148 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("OrdAnes")
        Dim SummarySettings23 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "anesthesia_cost", 2, True, "Anesthesia", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "anesthesia_cost", 2, True)
        Dim Appearance250 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance251 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings24 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "adj_anesthesia_cost", 5, True, "OrdAnes", 1, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "adj_anesthesia_cost", 3, True)
        Dim Appearance252 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance253 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand7 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("OrdAnes", 0)
        Dim UltraGridColumn149 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("heal_detail_no")
        Dim UltraGridColumn150 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("full_name")
        Dim UltraGridColumn151 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("anesthesia_cost")
        Dim Appearance254 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance255 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn152 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("perc_ord")
        Dim Appearance256 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance257 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn153 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("perc_item")
        Dim Appearance258 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance259 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn154 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("adj_anesthesia_cost")
        Dim Appearance260 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance261 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings25 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "anesthesia_cost", 2, True, "OrdAnes", 1, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "anesthesia_cost", 2, True)
        Dim Appearance262 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance263 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings26 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "adj_anesthesia_cost", 5, True, "OrdAnes", 1, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "adj_anesthesia_cost", 5, True)
        Dim Appearance264 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance265 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance143 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance144 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance145 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance146 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance147 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataBand5 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("OrdAnes")
        Dim UltraDataColumn79 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("heal_detail_no")
        Dim UltraDataColumn80 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("full_name")
        Dim UltraDataColumn81 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("anesthesia_cost")
        Dim UltraDataColumn82 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("perc_ord")
        Dim UltraDataColumn83 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("perc_item")
        Dim UltraDataColumn84 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("adj_anesthesia_cost")
        Dim UltraDataColumn85 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn86 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn87 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("anesthesia_cost")
        Dim UltraDataColumn88 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("adj_anesthesia_cost")
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.Panel1 = New System.Windows.Forms.Panel()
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
        Me.Panel1.Controls.Add(Me.cboOrdCustType)
        Me.Panel1.Controls.Add(Me.UltraLabel1)
        Me.Panel1.Controls.Add(Me.lblSaleCaption)
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Name = "Panel1"
        '
        'cboOrdCustType
        '
        resources.ApplyResources(Me.cboOrdCustType, "cboOrdCustType")
        Me.cboOrdCustType.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        ValueListItem1.CheckState = System.Windows.Forms.CheckState.Checked
        ValueListItem1.DataValue = ""
        resources.ApplyResources(ValueListItem1, "ValueListItem1")
        ValueListItem1.ForceApplyResources = ""
        ValueListItem2.DataValue = "N"
        resources.ApplyResources(ValueListItem2, "ValueListItem2")
        ValueListItem2.ForceApplyResources = ""
        ValueListItem3.DataValue = "O"
        resources.ApplyResources(ValueListItem3, "ValueListItem3")
        ValueListItem3.ForceApplyResources = ""
        Me.cboOrdCustType.Items.AddRange(New Infragistics.Win.ValueListItem() {ValueListItem1, ValueListItem2, ValueListItem3})
        Me.cboOrdCustType.Name = "cboOrdCustType"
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
        UltraDataColumn42.DataType = GetType(Integer)
        UltraDataColumn43.DataType = GetType(Boolean)
        UltraDataColumn44.DataType = GetType(Boolean)
        UltraDataColumn45.DataType = GetType(Integer)
        UltraDataColumn46.DataType = GetType(Double)
        UltraDataColumn47.DataType = GetType(Integer)
        UltraDataColumn48.DataType = GetType(Integer)
        UltraDataColumn48.DefaultValue = 0
        UltraDataColumn49.DataType = GetType(Integer)
        UltraDataColumn50.DataType = GetType(Integer)
        UltraDataColumn51.DataType = GetType(Integer)
        UltraDataColumn53.DataType = GetType(Integer)
        UltraDataColumn54.DataType = GetType(Integer)
        UltraDataColumn55.DataType = GetType(Boolean)
        UltraDataColumn56.DataType = GetType(Boolean)
        UltraDataColumn57.DataType = GetType(Integer)
        Me.dsConsultant.Band.Columns.AddRange(New Object() {UltraDataColumn37, UltraDataColumn38, UltraDataColumn39, UltraDataColumn40, UltraDataColumn41, UltraDataColumn42, UltraDataColumn43, UltraDataColumn44, UltraDataColumn45, UltraDataColumn46, UltraDataColumn47, UltraDataColumn48, UltraDataColumn49, UltraDataColumn50, UltraDataColumn51, UltraDataColumn52, UltraDataColumn53, UltraDataColumn54, UltraDataColumn55, UltraDataColumn56, UltraDataColumn57})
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
        UltraGridColumn78.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn78.Header, "UltraGridColumn78.Header")
        UltraGridColumn78.Header.VisiblePosition = 0
        UltraGridColumn78.RowLayoutColumnInfo.OriginX = 0
        UltraGridColumn78.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn78.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn78.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn78.TabStop = False
        UltraGridColumn78.Width = 124
        UltraGridColumn78.ForceApplyResources = "Header"
        UltraGridColumn79.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn79.Header, "UltraGridColumn79.Header")
        UltraGridColumn79.Header.VisiblePosition = 1
        UltraGridColumn79.RowLayoutColumnInfo.OriginX = 2
        UltraGridColumn79.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn79.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn79.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn79.TabStop = False
        UltraGridColumn79.Width = 87
        UltraGridColumn79.ForceApplyResources = "Header"
        UltraGridColumn80.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn80.Header, "UltraGridColumn80.Header")
        UltraGridColumn80.Header.VisiblePosition = 2
        UltraGridColumn80.RowLayoutColumnInfo.OriginX = 4
        UltraGridColumn80.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn80.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn80.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn80.TabStop = False
        UltraGridColumn80.Width = 125
        UltraGridColumn80.ForceApplyResources = "Header"
        UltraGridColumn81.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance136, "Appearance136")
        Appearance136.ForceApplyResources = ""
        UltraGridColumn81.CellAppearance = Appearance136
        resources.ApplyResources(UltraGridColumn81, "UltraGridColumn81")
        resources.ApplyResources(Appearance137, "Appearance137")
        Appearance137.ForceApplyResources = ""
        UltraGridColumn81.Header.Appearance = Appearance137
        resources.ApplyResources(UltraGridColumn81.Header, "UltraGridColumn81.Header")
        UltraGridColumn81.Header.VisiblePosition = 11
        UltraGridColumn81.RowLayoutColumnInfo.OriginX = 6
        UltraGridColumn81.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn81.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(104, 0)
        UltraGridColumn81.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn81.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn81.TabStop = False
        UltraGridColumn81.ForceApplyResources = "|Header"
        UltraGridColumn82.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance138, "Appearance138")
        Appearance138.ForceApplyResources = ""
        UltraGridColumn82.CellAppearance = Appearance138
        resources.ApplyResources(UltraGridColumn82, "UltraGridColumn82")
        resources.ApplyResources(Appearance139, "Appearance139")
        Appearance139.ForceApplyResources = ""
        UltraGridColumn82.Header.Appearance = Appearance139
        resources.ApplyResources(UltraGridColumn82.Header, "UltraGridColumn82.Header")
        UltraGridColumn82.Header.VisiblePosition = 3
        UltraGridColumn82.RowLayoutColumnInfo.OriginX = 16
        UltraGridColumn82.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn82.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(108, 0)
        UltraGridColumn82.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn82.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn82.TabStop = False
        UltraGridColumn82.ForceApplyResources = "|Header"
        UltraGridColumn83.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance140, "Appearance140")
        Appearance140.ForceApplyResources = ""
        UltraGridColumn83.CellAppearance = Appearance140
        resources.ApplyResources(UltraGridColumn83, "UltraGridColumn83")
        resources.ApplyResources(Appearance141, "Appearance141")
        Appearance141.ForceApplyResources = ""
        UltraGridColumn83.Header.Appearance = Appearance141
        resources.ApplyResources(UltraGridColumn83.Header, "UltraGridColumn83.Header")
        UltraGridColumn83.Header.VisiblePosition = 17
        UltraGridColumn83.RowLayoutColumnInfo.OriginX = 18
        UltraGridColumn83.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn83.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(84, 0)
        UltraGridColumn83.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn83.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn83.ForceApplyResources = "|Header"
        UltraGridColumn84.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance148, "Appearance148")
        Appearance148.ForceApplyResources = ""
        UltraGridColumn84.CellAppearance = Appearance148
        resources.ApplyResources(Appearance149, "Appearance149")
        Appearance149.ForceApplyResources = ""
        UltraGridColumn84.Header.Appearance = Appearance149
        resources.ApplyResources(UltraGridColumn84.Header, "UltraGridColumn84.Header")
        UltraGridColumn84.Header.VisiblePosition = 12
        UltraGridColumn84.RowLayoutColumnInfo.OriginX = 8
        UltraGridColumn84.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn84.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(45, 0)
        UltraGridColumn84.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn84.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn84.TabStop = False
        UltraGridColumn84.ForceApplyResources = "Header"
        UltraGridColumn85.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance150, "Appearance150")
        Appearance150.ForceApplyResources = ""
        UltraGridColumn85.Header.Appearance = Appearance150
        resources.ApplyResources(UltraGridColumn85.Header, "UltraGridColumn85.Header")
        UltraGridColumn85.Header.VisiblePosition = 9
        UltraGridColumn85.RowLayoutColumnInfo.OriginX = 10
        UltraGridColumn85.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn85.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(45, 0)
        UltraGridColumn85.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn85.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn85.TabStop = False
        UltraGridColumn85.ForceApplyResources = "Header"
        UltraGridColumn86.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance151, "Appearance151")
        Appearance151.ForceApplyResources = ""
        UltraGridColumn86.CellAppearance = Appearance151
        resources.ApplyResources(UltraGridColumn86, "UltraGridColumn86")
        resources.ApplyResources(Appearance152, "Appearance152")
        Appearance152.ForceApplyResources = ""
        UltraGridColumn86.Header.Appearance = Appearance152
        resources.ApplyResources(UltraGridColumn86.Header, "UltraGridColumn86.Header")
        UltraGridColumn86.Header.VisiblePosition = 10
        UltraGridColumn86.RowLayoutColumnInfo.OriginX = 20
        UltraGridColumn86.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn86.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(101, 0)
        UltraGridColumn86.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn86.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn86.TabStop = False
        UltraGridColumn86.ForceApplyResources = "|Header"
        UltraGridColumn87.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance153, "Appearance153")
        Appearance153.ForceApplyResources = ""
        UltraGridColumn87.CellAppearance = Appearance153
        resources.ApplyResources(UltraGridColumn87, "UltraGridColumn87")
        resources.ApplyResources(Appearance154, "Appearance154")
        Appearance154.ForceApplyResources = ""
        UltraGridColumn87.Header.Appearance = Appearance154
        resources.ApplyResources(UltraGridColumn87.Header, "UltraGridColumn87.Header")
        UltraGridColumn87.Header.VisiblePosition = 7
        UltraGridColumn87.RowLayoutColumnInfo.OriginX = 14
        UltraGridColumn87.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn87.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(90, 0)
        UltraGridColumn87.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn87.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn87.TabStop = False
        UltraGridColumn87.Width = 54
        UltraGridColumn87.ForceApplyResources = "|Header"
        UltraGridColumn88.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance155, "Appearance155")
        Appearance155.ForceApplyResources = ""
        UltraGridColumn88.CellAppearance = Appearance155
        resources.ApplyResources(UltraGridColumn88, "UltraGridColumn88")
        resources.ApplyResources(Appearance156, "Appearance156")
        Appearance156.ForceApplyResources = ""
        UltraGridColumn88.Header.Appearance = Appearance156
        resources.ApplyResources(UltraGridColumn88.Header, "UltraGridColumn88.Header")
        UltraGridColumn88.Header.VisiblePosition = 5
        UltraGridColumn88.RowLayoutColumnInfo.OriginX = 22
        UltraGridColumn88.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn88.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(118, 0)
        UltraGridColumn88.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn88.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn88.TabStop = False
        UltraGridColumn88.Width = 100
        UltraGridColumn88.ForceApplyResources = "|Header"
        UltraGridColumn89.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance157, "Appearance157")
        Appearance157.ForceApplyResources = ""
        UltraGridColumn89.CellAppearance = Appearance157
        resources.ApplyResources(UltraGridColumn89, "UltraGridColumn89")
        resources.ApplyResources(Appearance158, "Appearance158")
        Appearance158.ForceApplyResources = ""
        UltraGridColumn89.Header.Appearance = Appearance158
        resources.ApplyResources(UltraGridColumn89.Header, "UltraGridColumn89.Header")
        UltraGridColumn89.Header.VisiblePosition = 8
        UltraGridColumn89.RowLayoutColumnInfo.OriginX = 24
        UltraGridColumn89.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn89.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(113, 0)
        UltraGridColumn89.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn89.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn89.TabStop = False
        UltraGridColumn89.Width = 91
        UltraGridColumn89.ForceApplyResources = "|Header"
        UltraGridColumn90.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance159, "Appearance159")
        Appearance159.ForceApplyResources = ""
        UltraGridColumn90.CellAppearance = Appearance159
        UltraGridColumn90.Formula = "#,##0"
        resources.ApplyResources(Appearance160, "Appearance160")
        Appearance160.ForceApplyResources = ""
        UltraGridColumn90.Header.Appearance = Appearance160
        resources.ApplyResources(UltraGridColumn90.Header, "UltraGridColumn90.Header")
        UltraGridColumn90.Header.VisiblePosition = 15
        UltraGridColumn90.RowLayoutColumnInfo.OriginX = 26
        UltraGridColumn90.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn90.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(97, 0)
        UltraGridColumn90.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn90.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn90.TabStop = False
        UltraGridColumn90.ForceApplyResources = "Header"
        UltraGridColumn91.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance161, "Appearance161")
        Appearance161.ForceApplyResources = ""
        UltraGridColumn91.CellAppearance = Appearance161
        resources.ApplyResources(UltraGridColumn91, "UltraGridColumn91")
        resources.ApplyResources(Appearance162, "Appearance162")
        Appearance162.ForceApplyResources = ""
        UltraGridColumn91.Header.Appearance = Appearance162
        resources.ApplyResources(UltraGridColumn91.Header, "UltraGridColumn91.Header")
        UltraGridColumn91.Header.VisiblePosition = 4
        UltraGridColumn91.Hidden = True
        UltraGridColumn91.TabStop = False
        UltraGridColumn91.Width = 69
        UltraGridColumn91.ForceApplyResources = "|Header"
        UltraGridColumn92.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance170, "Appearance170")
        Appearance170.ForceApplyResources = ""
        UltraGridColumn92.CellAppearance = Appearance170
        resources.ApplyResources(UltraGridColumn92, "UltraGridColumn92")
        resources.ApplyResources(Appearance171, "Appearance171")
        Appearance171.ForceApplyResources = ""
        UltraGridColumn92.Header.Appearance = Appearance171
        resources.ApplyResources(UltraGridColumn92.Header, "UltraGridColumn92.Header")
        UltraGridColumn92.Header.VisiblePosition = 6
        UltraGridColumn92.Hidden = True
        UltraGridColumn92.RowLayoutColumnInfo.OriginX = 12
        UltraGridColumn92.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn92.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn92.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn92.TabStop = False
        UltraGridColumn92.ForceApplyResources = "|Header"
        UltraGridColumn93.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn93.Header, "UltraGridColumn93.Header")
        UltraGridColumn93.Header.VisiblePosition = 13
        UltraGridColumn93.RowLayoutColumnInfo.OriginX = 30
        UltraGridColumn93.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn93.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(73, 0)
        UltraGridColumn93.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn93.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn93.TabStop = False
        UltraGridColumn93.ForceApplyResources = "Header"
        UltraGridColumn94.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance172, "Appearance172")
        Appearance172.ForceApplyResources = ""
        UltraGridColumn94.CellAppearance = Appearance172
        resources.ApplyResources(UltraGridColumn94, "UltraGridColumn94")
        resources.ApplyResources(Appearance173, "Appearance173")
        Appearance173.ForceApplyResources = ""
        UltraGridColumn94.Header.Appearance = Appearance173
        resources.ApplyResources(UltraGridColumn94.Header, "UltraGridColumn94.Header")
        UltraGridColumn94.Header.VisiblePosition = 14
        UltraGridColumn94.RowLayoutColumnInfo.OriginX = 32
        UltraGridColumn94.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn94.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn94.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn94.TabStop = False
        UltraGridColumn94.ForceApplyResources = "|Header"
        Appearance174.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
        resources.ApplyResources(Appearance174, "Appearance174")
        Appearance174.ForceApplyResources = ""
        UltraGridColumn95.CellAppearance = Appearance174
        UltraGridColumn95.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.EditAndSelectText
        resources.ApplyResources(UltraGridColumn95, "UltraGridColumn95")
        resources.ApplyResources(Appearance175, "Appearance175")
        Appearance175.ForceApplyResources = ""
        UltraGridColumn95.Header.Appearance = Appearance175
        resources.ApplyResources(UltraGridColumn95.Header, "UltraGridColumn95.Header")
        UltraGridColumn95.Header.VisiblePosition = 16
        UltraGridColumn95.RowLayoutColumnInfo.OriginX = 28
        UltraGridColumn95.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn95.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(76, 0)
        UltraGridColumn95.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn95.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn95.ForceApplyResources = "|Header"
        UltraGridColumn96.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn96.Header, "UltraGridColumn96.Header")
        UltraGridColumn96.Header.VisiblePosition = 18
        UltraGridColumn96.RowLayoutColumnInfo.OriginX = 34
        UltraGridColumn96.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn96.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(66, 0)
        UltraGridColumn96.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn96.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn96.ForceApplyResources = "Header"
        UltraGridColumn97.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance176, "Appearance176")
        Appearance176.ForceApplyResources = ""
        UltraGridColumn97.CellAppearance = Appearance176
        resources.ApplyResources(Appearance177, "Appearance177")
        Appearance177.ForceApplyResources = ""
        UltraGridColumn97.Header.Appearance = Appearance177
        resources.ApplyResources(UltraGridColumn97.Header, "UltraGridColumn97.Header")
        UltraGridColumn97.Header.VisiblePosition = 19
        UltraGridColumn97.RowLayoutColumnInfo.OriginX = 12
        UltraGridColumn97.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn97.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(63, 0)
        UltraGridColumn97.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn97.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn97.ForceApplyResources = "Header"
        UltraGridColumn98.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance178, "Appearance178")
        Appearance178.ForceApplyResources = ""
        UltraGridColumn98.CellAppearance = Appearance178
        resources.ApplyResources(UltraGridColumn98, "UltraGridColumn98")
        resources.ApplyResources(Appearance179, "Appearance179")
        Appearance179.ForceApplyResources = ""
        UltraGridColumn98.Header.Appearance = Appearance179
        resources.ApplyResources(UltraGridColumn98.Header, "UltraGridColumn98.Header")
        UltraGridColumn98.Header.VisiblePosition = 20
        UltraGridColumn98.Hidden = True
        UltraGridColumn98.RowLayoutColumnInfo.OriginX = 36
        UltraGridColumn98.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn98.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(74, 0)
        UltraGridColumn98.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn98.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn98.ForceApplyResources = "|Header"
        UltraGridColumn99.Header.VisiblePosition = 22
        UltraGridColumn100.Header.VisiblePosition = 21
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn78, UltraGridColumn79, UltraGridColumn80, UltraGridColumn81, UltraGridColumn82, UltraGridColumn83, UltraGridColumn84, UltraGridColumn85, UltraGridColumn86, UltraGridColumn87, UltraGridColumn88, UltraGridColumn89, UltraGridColumn90, UltraGridColumn91, UltraGridColumn92, UltraGridColumn93, UltraGridColumn94, UltraGridColumn95, UltraGridColumn96, UltraGridColumn97, UltraGridColumn98, UltraGridColumn99, UltraGridColumn100})
        UltraGridBand1.Header.Caption = resources.GetString("resource.Caption")
        UltraGridBand1.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        UltraGridBand1.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[True]
        UltraGridBand1.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
        UltraGridBand1.Override.SummaryDisplayArea = Infragistics.Win.UltraWinGrid.SummaryDisplayAreas.Bottom
        UltraGridBand1.RowLayoutStyle = Infragistics.Win.UltraWinGrid.RowLayoutStyle.ColumnLayout
        resources.ApplyResources(Appearance180, "Appearance180")
        Appearance180.ForceApplyResources = ""
        SummarySettings1.Appearance = Appearance180
        SummarySettings1.DisplayFormat = "{0:#,##0}"
        resources.ApplyResources(Appearance181, "Appearance181")
        Appearance181.ForceApplyResources = ""
        SummarySettings1.GroupBySummaryValueAppearance = Appearance181
        resources.ApplyResources(Appearance182, "Appearance182")
        Appearance182.ForceApplyResources = ""
        SummarySettings2.Appearance = Appearance182
        SummarySettings2.DisplayFormat = "{0:#,##0}"
        resources.ApplyResources(Appearance183, "Appearance183")
        Appearance183.ForceApplyResources = ""
        SummarySettings2.GroupBySummaryValueAppearance = Appearance183
        resources.ApplyResources(Appearance184, "Appearance184")
        Appearance184.ForceApplyResources = ""
        SummarySettings3.Appearance = Appearance184
        SummarySettings3.DisplayFormat = "{0:#,##0}"
        resources.ApplyResources(Appearance185, "Appearance185")
        Appearance185.ForceApplyResources = ""
        SummarySettings3.GroupBySummaryValueAppearance = Appearance185
        resources.ApplyResources(Appearance186, "Appearance186")
        Appearance186.ForceApplyResources = ""
        SummarySettings4.Appearance = Appearance186
        SummarySettings4.DisplayFormat = "{0:#,##0}"
        resources.ApplyResources(Appearance187, "Appearance187")
        Appearance187.ForceApplyResources = ""
        SummarySettings4.GroupBySummaryValueAppearance = Appearance187
        resources.ApplyResources(Appearance188, "Appearance188")
        Appearance188.ForceApplyResources = ""
        SummarySettings5.Appearance = Appearance188
        SummarySettings5.DisplayFormat = "{0:#,##0}"
        resources.ApplyResources(Appearance189, "Appearance189")
        Appearance189.ForceApplyResources = ""
        SummarySettings5.GroupBySummaryValueAppearance = Appearance189
        resources.ApplyResources(Appearance190, "Appearance190")
        Appearance190.ForceApplyResources = ""
        SummarySettings6.Appearance = Appearance190
        SummarySettings6.DisplayFormat = "{0:#,##0}"
        resources.ApplyResources(Appearance191, "Appearance191")
        Appearance191.ForceApplyResources = ""
        SummarySettings6.GroupBySummaryValueAppearance = Appearance191
        resources.ApplyResources(Appearance192, "Appearance192")
        Appearance192.ForceApplyResources = ""
        SummarySettings7.Appearance = Appearance192
        SummarySettings7.DisplayFormat = "{0:#,##0}"
        resources.ApplyResources(Appearance193, "Appearance193")
        Appearance193.ForceApplyResources = ""
        SummarySettings7.GroupBySummaryValueAppearance = Appearance193
        resources.ApplyResources(Appearance194, "Appearance194")
        Appearance194.ForceApplyResources = ""
        SummarySettings8.Appearance = Appearance194
        SummarySettings8.DisplayFormat = "{0:#,##0}"
        resources.ApplyResources(Appearance195, "Appearance195")
        Appearance195.ForceApplyResources = ""
        SummarySettings8.GroupBySummaryValueAppearance = Appearance195
        resources.ApplyResources(Appearance196, "Appearance196")
        Appearance196.ForceApplyResources = ""
        SummarySettings9.Appearance = Appearance196
        SummarySettings9.DisplayFormat = "{0:#,##0}"
        SummarySettings9.GroupBySummaryValueAppearance = Appearance197
        resources.ApplyResources(Appearance198, "Appearance198")
        Appearance198.ForceApplyResources = ""
        SummarySettings10.Appearance = Appearance198
        SummarySettings10.DisplayFormat = "{0:#,##0}"
        SummarySettings10.GroupBySummaryValueAppearance = Appearance199
        UltraGridBand1.Summaries.AddRange(New Infragistics.Win.UltraWinGrid.SummarySettings() {SummarySettings1, SummarySettings2, SummarySettings3, SummarySettings4, SummarySettings5, SummarySettings6, SummarySettings7, SummarySettings8, SummarySettings9, SummarySettings10})
        resources.ApplyResources(UltraGridBand1, "UltraGridBand1")
        UltraGridColumn101.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn101.Header, "UltraGridColumn101.Header")
        UltraGridColumn101.Header.VisiblePosition = 1
        UltraGridColumn101.ForceApplyResources = "Header"
        UltraGridColumn102.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance200, "Appearance200")
        Appearance200.ForceApplyResources = ""
        UltraGridColumn102.CellAppearance = Appearance200
        resources.ApplyResources(UltraGridColumn102, "UltraGridColumn102")
        resources.ApplyResources(Appearance201, "Appearance201")
        Appearance201.ForceApplyResources = ""
        UltraGridColumn102.Header.Appearance = Appearance201
        resources.ApplyResources(UltraGridColumn102.Header, "UltraGridColumn102.Header")
        UltraGridColumn102.Header.VisiblePosition = 2
        UltraGridColumn102.Width = 100
        UltraGridColumn102.ForceApplyResources = "|Header"
        UltraGridColumn103.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn103.Header, "UltraGridColumn103.Header")
        UltraGridColumn103.Header.VisiblePosition = 0
        UltraGridColumn103.ForceApplyResources = "Header"
        UltraGridColumn104.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn104.Header, "UltraGridColumn104.Header")
        UltraGridColumn104.Header.VisiblePosition = 3
        UltraGridColumn104.ForceApplyResources = "Header"
        UltraGridColumn105.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn105.Header, "UltraGridColumn105.Header")
        UltraGridColumn105.Header.VisiblePosition = 4
        UltraGridColumn105.ForceApplyResources = "Header"
        UltraGridColumn106.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance202, "Appearance202")
        Appearance202.ForceApplyResources = ""
        UltraGridColumn106.Header.Appearance = Appearance202
        resources.ApplyResources(UltraGridColumn106.Header, "UltraGridColumn106.Header")
        UltraGridColumn106.Header.VisiblePosition = 5
        UltraGridColumn106.ForceApplyResources = "Header"
        UltraGridColumn107.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance203, "Appearance203")
        Appearance203.ForceApplyResources = ""
        UltraGridColumn107.CellAppearance = Appearance203
        resources.ApplyResources(Appearance204, "Appearance204")
        Appearance204.ForceApplyResources = ""
        UltraGridColumn107.Header.Appearance = Appearance204
        resources.ApplyResources(UltraGridColumn107.Header, "UltraGridColumn107.Header")
        UltraGridColumn107.Header.VisiblePosition = 6
        UltraGridColumn107.ForceApplyResources = "Header"
        UltraGridBand2.Columns.AddRange(New Object() {UltraGridColumn101, UltraGridColumn102, UltraGridColumn103, UltraGridColumn104, UltraGridColumn105, UltraGridColumn106, UltraGridColumn107})
        resources.ApplyResources(Appearance205, "Appearance205")
        Appearance205.ForceApplyResources = ""
        SummarySettings11.Appearance = Appearance205
        SummarySettings11.DisplayFormat = "{0:#,##0}"
        SummarySettings11.GroupBySummaryValueAppearance = Appearance206
        UltraGridBand2.Summaries.AddRange(New Infragistics.Win.UltraWinGrid.SummarySettings() {SummarySettings11})
        resources.ApplyResources(UltraGridBand2, "UltraGridBand2")
        UltraGridColumn108.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn108.Header, "UltraGridColumn108.Header")
        UltraGridColumn108.Header.VisiblePosition = 0
        UltraGridColumn108.Width = 105
        UltraGridColumn108.ForceApplyResources = "Header"
        UltraGridColumn109.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn109.Header, "UltraGridColumn109.Header")
        UltraGridColumn109.Header.VisiblePosition = 1
        UltraGridColumn109.Width = 202
        UltraGridColumn109.ForceApplyResources = "Header"
        UltraGridColumn110.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance207, "Appearance207")
        Appearance207.ForceApplyResources = ""
        UltraGridColumn110.CellAppearance = Appearance207
        resources.ApplyResources(UltraGridColumn110, "UltraGridColumn110")
        resources.ApplyResources(Appearance208, "Appearance208")
        Appearance208.ForceApplyResources = ""
        UltraGridColumn110.Header.Appearance = Appearance208
        resources.ApplyResources(UltraGridColumn110.Header, "UltraGridColumn110.Header")
        UltraGridColumn110.Header.VisiblePosition = 2
        UltraGridColumn110.Width = 113
        UltraGridColumn110.ForceApplyResources = "|Header"
        UltraGridColumn111.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance209, "Appearance209")
        Appearance209.ForceApplyResources = ""
        UltraGridColumn111.CellAppearance = Appearance209
        resources.ApplyResources(UltraGridColumn111, "UltraGridColumn111")
        resources.ApplyResources(Appearance210, "Appearance210")
        Appearance210.ForceApplyResources = ""
        UltraGridColumn111.Header.Appearance = Appearance210
        resources.ApplyResources(UltraGridColumn111.Header, "UltraGridColumn111.Header")
        UltraGridColumn111.Header.VisiblePosition = 3
        UltraGridColumn111.ForceApplyResources = "|Header"
        UltraGridColumn112.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance211, "Appearance211")
        Appearance211.ForceApplyResources = ""
        UltraGridColumn112.CellAppearance = Appearance211
        resources.ApplyResources(UltraGridColumn112, "UltraGridColumn112")
        resources.ApplyResources(Appearance212, "Appearance212")
        Appearance212.ForceApplyResources = ""
        UltraGridColumn112.Header.Appearance = Appearance212
        resources.ApplyResources(UltraGridColumn112.Header, "UltraGridColumn112.Header")
        UltraGridColumn112.Header.VisiblePosition = 4
        UltraGridColumn112.ForceApplyResources = "|Header"
        UltraGridColumn113.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance213, "Appearance213")
        Appearance213.ForceApplyResources = ""
        UltraGridColumn113.CellAppearance = Appearance213
        resources.ApplyResources(UltraGridColumn113, "UltraGridColumn113")
        resources.ApplyResources(Appearance214, "Appearance214")
        Appearance214.ForceApplyResources = ""
        UltraGridColumn113.Header.Appearance = Appearance214
        resources.ApplyResources(UltraGridColumn113.Header, "UltraGridColumn113.Header")
        UltraGridColumn113.Header.VisiblePosition = 5
        UltraGridColumn113.Width = 63
        UltraGridColumn113.ForceApplyResources = "|Header"
        UltraGridColumn114.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance215, "Appearance215")
        Appearance215.ForceApplyResources = ""
        UltraGridColumn114.CellAppearance = Appearance215
        resources.ApplyResources(UltraGridColumn114, "UltraGridColumn114")
        resources.ApplyResources(Appearance216, "Appearance216")
        Appearance216.ForceApplyResources = ""
        UltraGridColumn114.Header.Appearance = Appearance216
        resources.ApplyResources(UltraGridColumn114.Header, "UltraGridColumn114.Header")
        UltraGridColumn114.Header.VisiblePosition = 6
        UltraGridColumn114.Width = 118
        UltraGridColumn114.ForceApplyResources = "|Header"
        UltraGridColumn115.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance217, "Appearance217")
        Appearance217.ForceApplyResources = ""
        UltraGridColumn115.CellAppearance = Appearance217
        resources.ApplyResources(UltraGridColumn115, "UltraGridColumn115")
        resources.ApplyResources(Appearance218, "Appearance218")
        Appearance218.ForceApplyResources = ""
        UltraGridColumn115.Header.Appearance = Appearance218
        resources.ApplyResources(UltraGridColumn115.Header, "UltraGridColumn115.Header")
        UltraGridColumn115.Header.VisiblePosition = 7
        UltraGridColumn115.Width = 71
        UltraGridColumn115.ForceApplyResources = "|Header"
        UltraGridColumn116.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance219, "Appearance219")
        Appearance219.ForceApplyResources = ""
        UltraGridColumn116.CellAppearance = Appearance219
        resources.ApplyResources(Appearance220, "Appearance220")
        Appearance220.ForceApplyResources = ""
        UltraGridColumn116.Header.Appearance = Appearance220
        resources.ApplyResources(UltraGridColumn116.Header, "UltraGridColumn116.Header")
        UltraGridColumn116.Header.VisiblePosition = 8
        UltraGridColumn116.Width = 95
        UltraGridColumn116.ForceApplyResources = "Header"
        UltraGridColumn117.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance221, "Appearance221")
        Appearance221.ForceApplyResources = ""
        UltraGridColumn117.Header.Appearance = Appearance221
        resources.ApplyResources(UltraGridColumn117.Header, "UltraGridColumn117.Header")
        UltraGridColumn117.Header.VisiblePosition = 11
        UltraGridColumn117.ForceApplyResources = "Header"
        UltraGridColumn118.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance222, "Appearance222")
        Appearance222.ForceApplyResources = ""
        UltraGridColumn118.CellAppearance = Appearance222
        resources.ApplyResources(UltraGridColumn118, "UltraGridColumn118")
        resources.ApplyResources(Appearance223, "Appearance223")
        Appearance223.ForceApplyResources = ""
        UltraGridColumn118.Header.Appearance = Appearance223
        resources.ApplyResources(UltraGridColumn118.Header, "UltraGridColumn118.Header")
        UltraGridColumn118.Header.VisiblePosition = 12
        UltraGridColumn118.ForceApplyResources = "|Header"
        UltraGridColumn119.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance224, "Appearance224")
        Appearance224.ForceApplyResources = ""
        UltraGridColumn119.CellAppearance = Appearance224
        resources.ApplyResources(UltraGridColumn119, "UltraGridColumn119")
        resources.ApplyResources(Appearance225, "Appearance225")
        Appearance225.ForceApplyResources = ""
        UltraGridColumn119.Header.Appearance = Appearance225
        resources.ApplyResources(UltraGridColumn119.Header, "UltraGridColumn119.Header")
        UltraGridColumn119.Header.VisiblePosition = 13
        UltraGridColumn119.ForceApplyResources = "|Header"
        UltraGridColumn120.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance226, "Appearance226")
        Appearance226.ForceApplyResources = ""
        UltraGridColumn120.CellAppearance = Appearance226
        resources.ApplyResources(UltraGridColumn120, "UltraGridColumn120")
        resources.ApplyResources(Appearance227, "Appearance227")
        Appearance227.ForceApplyResources = ""
        UltraGridColumn120.Header.Appearance = Appearance227
        resources.ApplyResources(UltraGridColumn120.Header, "UltraGridColumn120.Header")
        UltraGridColumn120.Header.VisiblePosition = 10
        UltraGridColumn120.ForceApplyResources = "|Header"
        UltraGridColumn121.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance228, "Appearance228")
        Appearance228.ForceApplyResources = ""
        UltraGridColumn121.CellAppearance = Appearance228
        resources.ApplyResources(UltraGridColumn121, "UltraGridColumn121")
        resources.ApplyResources(Appearance229, "Appearance229")
        Appearance229.ForceApplyResources = ""
        UltraGridColumn121.Header.Appearance = Appearance229
        resources.ApplyResources(UltraGridColumn121.Header, "UltraGridColumn121.Header")
        UltraGridColumn121.Header.VisiblePosition = 9
        UltraGridColumn121.Width = 81
        UltraGridColumn121.ForceApplyResources = "|Header"
        UltraGridBand3.Columns.AddRange(New Object() {UltraGridColumn108, UltraGridColumn109, UltraGridColumn110, UltraGridColumn111, UltraGridColumn112, UltraGridColumn113, UltraGridColumn114, UltraGridColumn115, UltraGridColumn116, UltraGridColumn117, UltraGridColumn118, UltraGridColumn119, UltraGridColumn120, UltraGridColumn121})
        UltraGridBand3.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        resources.ApplyResources(Appearance230, "Appearance230")
        Appearance230.ForceApplyResources = ""
        SummarySettings12.Appearance = Appearance230
        SummarySettings12.DisplayFormat = "{0:#,##0}"
        SummarySettings12.GroupBySummaryValueAppearance = Appearance231
        resources.ApplyResources(Appearance232, "Appearance232")
        Appearance232.ForceApplyResources = ""
        SummarySettings13.Appearance = Appearance232
        SummarySettings13.DisplayFormat = "{0:#,##0}"
        SummarySettings13.GroupBySummaryValueAppearance = Appearance233
        resources.ApplyResources(Appearance234, "Appearance234")
        Appearance234.ForceApplyResources = ""
        SummarySettings14.Appearance = Appearance234
        SummarySettings14.DisplayFormat = "{0:#,##0}"
        SummarySettings14.GroupBySummaryValueAppearance = Appearance235
        resources.ApplyResources(Appearance236, "Appearance236")
        Appearance236.ForceApplyResources = ""
        SummarySettings15.Appearance = Appearance236
        SummarySettings15.DisplayFormat = "{0:#,##0}"
        SummarySettings15.GroupBySummaryValueAppearance = Appearance237
        resources.ApplyResources(Appearance238, "Appearance238")
        Appearance238.ForceApplyResources = ""
        SummarySettings16.Appearance = Appearance238
        SummarySettings16.DisplayFormat = "{0:#,##0}"
        SummarySettings16.GroupBySummaryValueAppearance = Appearance239
        UltraGridBand3.Summaries.AddRange(New Infragistics.Win.UltraWinGrid.SummarySettings() {SummarySettings12, SummarySettings13, SummarySettings14, SummarySettings15, SummarySettings16})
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
        UltraGridColumn122.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn122.Header.VisiblePosition = 0
        UltraGridColumn122.RowLayoutColumnInfo.OriginX = 2
        UltraGridColumn122.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn122.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn122.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn122.Width = 124
        UltraGridColumn123.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn123.Header.VisiblePosition = 1
        UltraGridColumn123.Hidden = True
        UltraGridColumn123.RowLayoutColumnInfo.OriginX = 4
        UltraGridColumn123.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn123.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn123.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn123.Width = 87
        UltraGridColumn124.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn124.Header.VisiblePosition = 2
        UltraGridColumn124.Hidden = True
        UltraGridColumn124.RowLayoutColumnInfo.OriginX = 6
        UltraGridColumn124.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn124.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn124.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn124.Width = 125
        UltraGridColumn125.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn125.Header.VisiblePosition = 6
        UltraGridColumn125.Hidden = True
        UltraGridColumn125.RowLayoutColumnInfo.OriginX = 14
        UltraGridColumn125.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn125.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn125.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn125.Width = 100
        UltraGridColumn126.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn126.Header.VisiblePosition = 8
        UltraGridColumn126.Hidden = True
        UltraGridColumn126.RowLayoutColumnInfo.OriginX = 18
        UltraGridColumn126.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn126.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn126.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn126.Width = 54
        UltraGridColumn127.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn127.Header.VisiblePosition = 9
        UltraGridColumn127.RowLayoutColumnInfo.OriginX = 20
        UltraGridColumn127.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn127.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(93, 0)
        UltraGridColumn127.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn127.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn127.Width = 91
        UltraGridColumn128.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn128.Header.VisiblePosition = 5
        UltraGridColumn128.Hidden = True
        UltraGridColumn128.RowLayoutColumnInfo.OriginX = 12
        UltraGridColumn128.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn128.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn128.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn128.Width = 61
        UltraGridColumn129.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn129.Header.VisiblePosition = 3
        UltraGridColumn129.Hidden = True
        UltraGridColumn129.RowLayoutColumnInfo.OriginX = 8
        UltraGridColumn129.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn129.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn129.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn130.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn130.Header.VisiblePosition = 4
        UltraGridColumn130.Hidden = True
        UltraGridColumn130.RowLayoutColumnInfo.OriginX = 10
        UltraGridColumn130.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn130.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn130.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn130.Width = 69
        UltraGridColumn131.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn131.Header.VisiblePosition = 7
        UltraGridColumn131.RowLayoutColumnInfo.OriginX = 16
        UltraGridColumn131.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn131.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn131.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn132.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn132.Header.VisiblePosition = 10
        UltraGridColumn132.RowLayoutColumnInfo.OriginX = 0
        UltraGridColumn132.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn132.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(85, 0)
        UltraGridColumn132.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn132.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn133.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn133.Header.VisiblePosition = 11
        UltraGridColumn133.Hidden = True
        UltraGridColumn134.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn134.Header.VisiblePosition = 12
        UltraGridColumn135.Header.VisiblePosition = 13
        UltraGridBand4.Columns.AddRange(New Object() {UltraGridColumn122, UltraGridColumn123, UltraGridColumn124, UltraGridColumn125, UltraGridColumn126, UltraGridColumn127, UltraGridColumn128, UltraGridColumn129, UltraGridColumn130, UltraGridColumn131, UltraGridColumn132, UltraGridColumn133, UltraGridColumn134, UltraGridColumn135})
        UltraGridBand4.Header.Caption = resources.GetString("resource.Caption1")
        UltraGridBand4.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        UltraGridBand4.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[True]
        UltraGridBand4.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
        UltraGridBand4.Override.SummaryDisplayArea = Infragistics.Win.UltraWinGrid.SummaryDisplayAreas.Bottom
        UltraGridBand4.RowLayoutStyle = Infragistics.Win.UltraWinGrid.RowLayoutStyle.ColumnLayout
        SummarySettings17.DisplayFormat = "{0:#,##0}"
        SummarySettings17.GroupBySummaryValueAppearance = Appearance240
        SummarySettings18.DisplayFormat = "{0:#,##0}"
        SummarySettings18.GroupBySummaryValueAppearance = Appearance241
        UltraGridBand4.Summaries.AddRange(New Infragistics.Win.UltraWinGrid.SummarySettings() {SummarySettings17, SummarySettings18})
        resources.ApplyResources(UltraGridBand4, "UltraGridBand4")
        UltraGridColumn136.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn136.Header.VisiblePosition = 0
        UltraGridColumn137.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn137.Header.VisiblePosition = 1
        UltraGridColumn138.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn138.Header.VisiblePosition = 2
        UltraGridColumn139.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn139.Header.VisiblePosition = 4
        UltraGridColumn140.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn140.Header.VisiblePosition = 3
        UltraGridColumn141.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn141.Header.VisiblePosition = 5
        UltraGridColumn142.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn142.Header.VisiblePosition = 6
        UltraGridColumn143.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn143.Header.VisiblePosition = 7
        UltraGridBand5.Columns.AddRange(New Object() {UltraGridColumn136, UltraGridColumn137, UltraGridColumn138, UltraGridColumn139, UltraGridColumn140, UltraGridColumn141, UltraGridColumn142, UltraGridColumn143})
        UltraGridBand5.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        SummarySettings19.DisplayFormat = "{0:#,##0}"
        SummarySettings19.GroupBySummaryValueAppearance = Appearance242
        SummarySettings20.DisplayFormat = "{0:#,##0}"
        SummarySettings20.GroupBySummaryValueAppearance = Appearance243
        SummarySettings21.DisplayFormat = "{0:#,##0}"
        SummarySettings21.GroupBySummaryValueAppearance = Appearance244
        SummarySettings22.DisplayFormat = "{0:#,##0}"
        SummarySettings22.GroupBySummaryValueAppearance = Appearance245
        UltraGridBand5.Summaries.AddRange(New Infragistics.Win.UltraWinGrid.SummarySettings() {SummarySettings19, SummarySettings20, SummarySettings21, SummarySettings22})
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
        UltraDataColumn61.DataType = GetType(Integer)
        UltraDataColumn62.DataType = GetType(Integer)
        UltraDataColumn63.DataType = GetType(Integer)
        UltraDataColumn64.DefaultValue = "0"
        UltraDataColumn65.DataType = GetType(Integer)
        UltraDataBand4.Columns.AddRange(New Object() {UltraDataColumn58, UltraDataColumn59, UltraDataColumn60, UltraDataColumn61, UltraDataColumn62, UltraDataColumn63, UltraDataColumn64, UltraDataColumn65})
        Me.dsManager.Band.ChildBands.AddRange(New Object() {UltraDataBand4})
        UltraDataColumn66.DataType = GetType(Date)
        UltraDataColumn69.DataType = GetType(Integer)
        UltraDataColumn70.DataType = GetType(Double)
        UltraDataColumn71.DataType = GetType(Integer)
        UltraDataColumn71.DefaultValue = 0
        UltraDataColumn73.DataType = GetType(Integer)
        UltraDataColumn74.DataType = GetType(Integer)
        UltraDataColumn75.DataType = GetType(Integer)
        Me.dsManager.Band.Columns.AddRange(New Object() {UltraDataColumn66, UltraDataColumn67, UltraDataColumn68, UltraDataColumn69, UltraDataColumn70, UltraDataColumn71, UltraDataColumn72, UltraDataColumn73, UltraDataColumn74, UltraDataColumn75, UltraDataColumn76, UltraDataColumn77, UltraDataColumn78})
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
        UltraGridColumn144.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn144.Header, "UltraGridColumn144.Header")
        UltraGridColumn144.Header.VisiblePosition = 0
        UltraGridColumn144.RowLayoutColumnInfo.OriginX = 0
        UltraGridColumn144.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn144.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(143, 0)
        UltraGridColumn144.RowLayoutColumnInfo.PreferredLabelSize = New System.Drawing.Size(0, 38)
        UltraGridColumn144.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn144.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn144.ForceApplyResources = "Header"
        UltraGridColumn145.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn145.Header, "UltraGridColumn145.Header")
        UltraGridColumn145.Header.VisiblePosition = 3
        UltraGridColumn145.RowLayoutColumnInfo.OriginX = 2
        UltraGridColumn145.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn145.RowLayoutColumnInfo.PreferredLabelSize = New System.Drawing.Size(0, 38)
        UltraGridColumn145.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn145.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn145.ForceApplyResources = "Header"
        UltraGridColumn146.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance246, "Appearance246")
        Appearance246.ForceApplyResources = ""
        UltraGridColumn146.CellAppearance = Appearance246
        resources.ApplyResources(UltraGridColumn146, "UltraGridColumn146")
        resources.ApplyResources(Appearance247, "Appearance247")
        Appearance247.ForceApplyResources = ""
        UltraGridColumn146.Header.Appearance = Appearance247
        resources.ApplyResources(UltraGridColumn146.Header, "UltraGridColumn146.Header")
        UltraGridColumn146.Header.VisiblePosition = 1
        UltraGridColumn146.RowLayoutColumnInfo.OriginX = 4
        UltraGridColumn146.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn146.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(98, 0)
        UltraGridColumn146.RowLayoutColumnInfo.PreferredLabelSize = New System.Drawing.Size(0, 38)
        UltraGridColumn146.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn146.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn146.ForceApplyResources = "|Header"
        UltraGridColumn147.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance248, "Appearance248")
        Appearance248.ForceApplyResources = ""
        UltraGridColumn147.CellAppearance = Appearance248
        resources.ApplyResources(UltraGridColumn147, "UltraGridColumn147")
        resources.ApplyResources(Appearance249, "Appearance249")
        Appearance249.ForceApplyResources = ""
        UltraGridColumn147.Header.Appearance = Appearance249
        resources.ApplyResources(UltraGridColumn147.Header, "UltraGridColumn147.Header")
        UltraGridColumn147.Header.VisiblePosition = 2
        UltraGridColumn147.RowLayoutColumnInfo.OriginX = 6
        UltraGridColumn147.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn147.RowLayoutColumnInfo.PreferredLabelSize = New System.Drawing.Size(0, 38)
        UltraGridColumn147.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn147.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn147.ForceApplyResources = "|Header"
        UltraGridColumn148.Header.VisiblePosition = 4
        UltraGridBand6.Columns.AddRange(New Object() {UltraGridColumn144, UltraGridColumn145, UltraGridColumn146, UltraGridColumn147, UltraGridColumn148})
        UltraGridBand6.Header.Caption = resources.GetString("resource.Caption2")
        UltraGridBand6.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        UltraGridBand6.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[True]
        UltraGridBand6.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
        UltraGridBand6.Override.SummaryDisplayArea = Infragistics.Win.UltraWinGrid.SummaryDisplayAreas.Bottom
        UltraGridBand6.RowLayoutStyle = Infragistics.Win.UltraWinGrid.RowLayoutStyle.ColumnLayout
        resources.ApplyResources(Appearance250, "Appearance250")
        Appearance250.ForceApplyResources = ""
        SummarySettings23.Appearance = Appearance250
        SummarySettings23.DisplayFormat = "{0:#,##0}"
        resources.ApplyResources(Appearance251, "Appearance251")
        Appearance251.ForceApplyResources = ""
        SummarySettings23.GroupBySummaryValueAppearance = Appearance251
        resources.ApplyResources(Appearance252, "Appearance252")
        Appearance252.ForceApplyResources = ""
        SummarySettings24.Appearance = Appearance252
        SummarySettings24.DisplayFormat = "{0:#,##0}"
        resources.ApplyResources(Appearance253, "Appearance253")
        Appearance253.ForceApplyResources = ""
        SummarySettings24.GroupBySummaryValueAppearance = Appearance253
        UltraGridBand6.Summaries.AddRange(New Infragistics.Win.UltraWinGrid.SummarySettings() {SummarySettings23, SummarySettings24})
        resources.ApplyResources(UltraGridBand6, "UltraGridBand6")
        UltraGridColumn149.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn149.Header, "UltraGridColumn149.Header")
        UltraGridColumn149.Header.VisiblePosition = 0
        UltraGridColumn149.ForceApplyResources = "Header"
        UltraGridColumn150.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn150.Header, "UltraGridColumn150.Header")
        UltraGridColumn150.Header.VisiblePosition = 1
        UltraGridColumn150.Width = 264
        UltraGridColumn150.ForceApplyResources = "Header"
        UltraGridColumn151.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance254, "Appearance254")
        Appearance254.ForceApplyResources = ""
        UltraGridColumn151.CellAppearance = Appearance254
        resources.ApplyResources(UltraGridColumn151, "UltraGridColumn151")
        resources.ApplyResources(Appearance255, "Appearance255")
        Appearance255.ForceApplyResources = ""
        UltraGridColumn151.Header.Appearance = Appearance255
        resources.ApplyResources(UltraGridColumn151.Header, "UltraGridColumn151.Header")
        UltraGridColumn151.Header.VisiblePosition = 2
        UltraGridColumn151.ForceApplyResources = "|Header"
        UltraGridColumn152.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance256, "Appearance256")
        Appearance256.ForceApplyResources = ""
        UltraGridColumn152.CellAppearance = Appearance256
        resources.ApplyResources(UltraGridColumn152, "UltraGridColumn152")
        resources.ApplyResources(Appearance257, "Appearance257")
        Appearance257.ForceApplyResources = ""
        UltraGridColumn152.Header.Appearance = Appearance257
        resources.ApplyResources(UltraGridColumn152.Header, "UltraGridColumn152.Header")
        UltraGridColumn152.Header.VisiblePosition = 3
        UltraGridColumn152.ForceApplyResources = "|Header"
        UltraGridColumn153.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance258, "Appearance258")
        Appearance258.ForceApplyResources = ""
        UltraGridColumn153.CellAppearance = Appearance258
        resources.ApplyResources(UltraGridColumn153, "UltraGridColumn153")
        resources.ApplyResources(Appearance259, "Appearance259")
        Appearance259.ForceApplyResources = ""
        UltraGridColumn153.Header.Appearance = Appearance259
        resources.ApplyResources(UltraGridColumn153.Header, "UltraGridColumn153.Header")
        UltraGridColumn153.Header.VisiblePosition = 4
        UltraGridColumn153.ForceApplyResources = "|Header"
        UltraGridColumn154.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance260, "Appearance260")
        Appearance260.ForceApplyResources = ""
        UltraGridColumn154.CellAppearance = Appearance260
        resources.ApplyResources(UltraGridColumn154, "UltraGridColumn154")
        resources.ApplyResources(Appearance261, "Appearance261")
        Appearance261.ForceApplyResources = ""
        UltraGridColumn154.Header.Appearance = Appearance261
        resources.ApplyResources(UltraGridColumn154.Header, "UltraGridColumn154.Header")
        UltraGridColumn154.Header.VisiblePosition = 5
        UltraGridColumn154.ForceApplyResources = "|Header"
        UltraGridBand7.Columns.AddRange(New Object() {UltraGridColumn149, UltraGridColumn150, UltraGridColumn151, UltraGridColumn152, UltraGridColumn153, UltraGridColumn154})
        resources.ApplyResources(Appearance262, "Appearance262")
        Appearance262.ForceApplyResources = ""
        SummarySettings25.Appearance = Appearance262
        SummarySettings25.DisplayFormat = "{0:#,##0}"
        SummarySettings25.GroupBySummaryValueAppearance = Appearance263
        resources.ApplyResources(Appearance264, "Appearance264")
        Appearance264.ForceApplyResources = ""
        SummarySettings26.Appearance = Appearance264
        SummarySettings26.DisplayFormat = "{0:#,##0}"
        SummarySettings26.GroupBySummaryValueAppearance = Appearance265
        UltraGridBand7.Summaries.AddRange(New Infragistics.Win.UltraWinGrid.SummarySettings() {SummarySettings25, SummarySettings26})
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
        UltraDataColumn81.DataType = GetType(Integer)
        UltraDataColumn82.DataType = GetType(Decimal)
        UltraDataColumn83.DataType = GetType(Decimal)
        UltraDataColumn84.DataType = GetType(Integer)
        UltraDataBand5.Columns.AddRange(New Object() {UltraDataColumn79, UltraDataColumn80, UltraDataColumn81, UltraDataColumn82, UltraDataColumn83, UltraDataColumn84})
        Me.dsAnesthesia.Band.ChildBands.AddRange(New Object() {UltraDataBand5})
        UltraDataColumn87.DataType = GetType(Integer)
        UltraDataColumn88.DataType = GetType(Integer)
        Me.dsAnesthesia.Band.Columns.AddRange(New Object() {UltraDataColumn85, UltraDataColumn86, UltraDataColumn87, UltraDataColumn88})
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
        'ucSale_v2
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.pnlTop)
        Me.Controls.Add(Me.UltraSplitter1)
        Me.Controls.Add(Me.pnlManager)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.pnlBottom)
        Me.Name = "ucSale_v2"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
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
End Class
