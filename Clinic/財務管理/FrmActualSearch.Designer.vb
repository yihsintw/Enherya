<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmActualSearch
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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
        Dim Appearance58 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("ord010", -1)
        Dim UltraGridColumn1 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("acc_date")
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn2 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cash")
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn3 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("credit")
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn4 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("checks")
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn5 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("remit")
        Dim Appearance10 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn6 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("third")
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn7 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("refund")
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn8 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("handsheet")
        Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn9 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("agency")
        Dim Appearance18 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance19 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn10 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ord010_payment")
        Dim UltraGridColumn11 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("subTotal", 0)
        Dim Appearance20 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance21 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings1 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, "", "cash", 1, True, "ord010", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, Nothing, -1, False)
        Dim Appearance22 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance23 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings2 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "credit", 2, True, "ord010", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, Nothing, -1, False)
        Dim Appearance24 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance25 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings3 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "checks", 3, True, "ord010", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, Nothing, -1, False)
        Dim Appearance26 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance27 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings4 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "remit", 4, True, "ord010", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, Nothing, -1, False)
        Dim Appearance28 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance29 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings5 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "subTotal", 0, False, "ord010", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, Nothing, -1, False)
        Dim Appearance30 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance31 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings6 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "refund", 6, True, "ord010", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, Nothing, -1, False)
        Dim Appearance32 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance33 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings7 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "handsheet", 7, True, "ord010", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "handsheet", 7, True)
        Dim Appearance34 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance35 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings8 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "third", 5, True, "ord010", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "third", 5, True)
        Dim Appearance36 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance37 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings9 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "agency", 8, True, "ord010", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "agency", 8, True)
        Dim Appearance38 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance39 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand2 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("ord010_payment", 0)
        Dim UltraGridColumn12 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
        Dim UltraGridColumn13 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name")
        Dim UltraGridColumn14 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payment_type")
        Dim UltraGridColumn15 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("amount")
        Dim Appearance40 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance41 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn16 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("refund_type")
        Dim UltraGridColumn17 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_name")
        Dim UltraGridColumn18 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_create_name")
        Dim SummarySettings10 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "amount", 3, True, "ord010_payment", 1, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "amount", 3, True)
        Dim Appearance42 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance43 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance98 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance99 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance100 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance101 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance102 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance103 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance104 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance105 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance106 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance107 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance121 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataBand1 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("ord010_payment")
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payment_type")
        Dim UltraDataColumn4 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("amount")
        Dim UltraDataColumn5 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("refund_type")
        Dim UltraDataColumn6 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_name")
        Dim UltraDataColumn7 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_create_name")
        Dim UltraDataColumn8 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("acc_date")
        Dim UltraDataColumn9 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cash")
        Dim UltraDataColumn10 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("credit")
        Dim UltraDataColumn11 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("checks")
        Dim UltraDataColumn12 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("remit")
        Dim UltraDataColumn13 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("third")
        Dim UltraDataColumn14 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("refund")
        Dim UltraDataColumn15 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("handsheet")
        Dim UltraDataColumn16 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("agency")
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand3 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("ord010", -1)
        Dim UltraGridColumn19 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("acc_date")
        Dim UltraGridColumn20 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cash")
        Dim Appearance44 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance45 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn21 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("credit")
        Dim Appearance46 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance47 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn22 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("checks")
        Dim Appearance48 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance49 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn23 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("remit")
        Dim Appearance50 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance51 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn24 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("third")
        Dim Appearance52 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance53 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn25 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("refund")
        Dim Appearance54 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance55 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn26 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("handsheet")
        Dim Appearance56 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance57 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn27 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("agency")
        Dim Appearance59 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance60 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn28 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ord010_payment")
        Dim UltraGridColumn29 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("subTotal", 0)
        Dim Appearance61 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance62 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings11 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, "", "cash", 1, True, "ord010", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, Nothing, -1, False)
        Dim Appearance63 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance64 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings12 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "credit", 2, True, "ord010", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, Nothing, -1, False)
        Dim Appearance65 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance66 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings13 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "checks", 3, True, "ord010", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, Nothing, -1, False)
        Dim Appearance67 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance68 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings14 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "remit", 4, True, "ord010", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, Nothing, -1, False)
        Dim Appearance69 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance70 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings15 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "subTotal", 0, False, "ord010", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, Nothing, -1, False)
        Dim Appearance71 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance72 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings16 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "refund", 6, True, "ord010", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, Nothing, -1, False)
        Dim Appearance73 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance74 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings17 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "handsheet", 7, True, "ord010", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "handsheet", 7, True)
        Dim Appearance75 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance87 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings18 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "third", 5, True, "ord010", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "third", 5, True)
        Dim Appearance88 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance89 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings19 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, "", "agency", 8, True, "ord010", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "agency", 8, True)
        Dim Appearance90 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance91 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings20 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "agency", 8, True, "ord010", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "agency", 8, True)
        Dim Appearance92 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance93 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand4 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("ord010_payment", 0)
        Dim UltraGridColumn30 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
        Dim UltraGridColumn31 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name")
        Dim UltraGridColumn32 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payment_type")
        Dim UltraGridColumn33 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("amount")
        Dim UltraGridColumn34 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("refund_type")
        Dim UltraGridColumn35 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_name")
        Dim UltraGridColumn36 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_create_name")
        Dim SummarySettings21 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "amount", 3, True, "ord010_payment", 1, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "amount", 3, True)
        Dim Appearance94 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance76 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance77 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance78 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance79 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance80 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance81 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance82 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance83 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance84 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance85 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance86 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataBand2 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("ord010_payment")
        Dim UltraDataColumn17 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn18 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn19 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payment_type")
        Dim UltraDataColumn20 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("amount")
        Dim UltraDataColumn21 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("refund_type")
        Dim UltraDataColumn22 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_name")
        Dim UltraDataColumn23 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_create_name")
        Dim UltraDataColumn24 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("acc_date")
        Dim UltraDataColumn25 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cash")
        Dim UltraDataColumn26 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("credit")
        Dim UltraDataColumn27 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("checks")
        Dim UltraDataColumn28 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("remit")
        Dim UltraDataColumn29 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("third")
        Dim UltraDataColumn30 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("refund")
        Dim UltraDataColumn31 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("handsheet")
        Dim UltraDataColumn32 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("agency")
        Dim Appearance113 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmActualSearch))
        Dim Appearance108 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance118 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance119 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance120 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("MainMenu")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuExit")
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuExit")
        Dim Appearance109 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool8 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuConsult")
        Dim Appearance110 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim PopupMenuTool1 As Infragistics.Win.UltraWinToolbars.PopupMenuTool = New Infragistics.Win.UltraWinToolbars.PopupMenuTool("PopupMenuTool1")
        Dim ButtonTool6 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuModifyOrder")
        Dim ButtonTool7 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuExit")
        Dim ButtonTool4 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuModifyOrder")
        Dim Appearance111 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool9 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuPrint")
        Dim ButtonTool12 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuCustInfo")
        Dim Appearance112 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.FrmAppointmentSearch_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        Me.grdNonTransferred = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.UltraCalcManager1 = New Infragistics.Win.UltraWinCalcManager.UltraCalcManager(Me.components)
        Me.dsNonTransferred = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.UltraSplitter1 = New Infragistics.Win.Misc.UltraSplitter()
        Me.grdTransferred = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsTransferred = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.UltraPanel1 = New Infragistics.Win.Misc.UltraPanel()
        Me.btnSearch = New Infragistics.Win.Misc.UltraButton()
        Me.ImageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.ucYM = New Clinic13.ucYearMonth()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.btnClose = New System.Windows.Forms.Button()
        Me.UltraPanel2 = New Infragistics.Win.Misc.UltraPanel()
        Me.UltraLabel8 = New Infragistics.Win.Misc.UltraLabel()
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.bwLoad = New System.ComponentModel.BackgroundWorker()
        Me.bwLoadItems = New System.ComponentModel.BackgroundWorker()
        Me.FrmAppointmentSearch_Fill_Panel.ClientArea.SuspendLayout()
        Me.FrmAppointmentSearch_Fill_Panel.SuspendLayout()
        CType(Me.grdNonTransferred, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraCalcManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsNonTransferred, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.grdTransferred, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsTransferred, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.UltraPanel1.ClientArea.SuspendLayout()
        Me.UltraPanel1.SuspendLayout()
        Me.UltraPanel2.ClientArea.SuspendLayout()
        Me.UltraPanel2.SuspendLayout()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'FrmAppointmentSearch_Fill_Panel
        '
        '
        'FrmAppointmentSearch_Fill_Panel.ClientArea
        '
        Me.FrmAppointmentSearch_Fill_Panel.ClientArea.Controls.Add(Me.grdNonTransferred)
        Me.FrmAppointmentSearch_Fill_Panel.ClientArea.Controls.Add(Me.UltraSplitter1)
        Me.FrmAppointmentSearch_Fill_Panel.ClientArea.Controls.Add(Me.grdTransferred)
        Me.FrmAppointmentSearch_Fill_Panel.ClientArea.Controls.Add(Me.UltraPanel1)
        Me.FrmAppointmentSearch_Fill_Panel.ClientArea.Controls.Add(Me.btnClose)
        Me.FrmAppointmentSearch_Fill_Panel.ClientArea.Controls.Add(Me.UltraPanel2)
        Me.FrmAppointmentSearch_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        resources.ApplyResources(Me.FrmAppointmentSearch_Fill_Panel, "FrmAppointmentSearch_Fill_Panel")
        Me.FrmAppointmentSearch_Fill_Panel.Name = "FrmAppointmentSearch_Fill_Panel"
        '
        'grdNonTransferred
        '
        Me.grdNonTransferred.CalcManager = Me.UltraCalcManager1
        Me.grdNonTransferred.DataSource = Me.dsNonTransferred
        Appearance58.BackColor = System.Drawing.SystemColors.Window
        Appearance58.BorderColor = System.Drawing.SystemColors.InactiveCaption
        resources.ApplyResources(Appearance58.FontData, "Appearance58.FontData")
        resources.ApplyResources(Appearance58, "Appearance58")
        Appearance58.ForceApplyResources = "FontData|"
        Me.grdNonTransferred.DisplayLayout.Appearance = Appearance58
        UltraGridColumn1.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance1, "Appearance1")
        Appearance1.ForceApplyResources = ""
        UltraGridColumn1.CellAppearance = Appearance1
        resources.ApplyResources(Appearance3, "Appearance3")
        Appearance3.ForceApplyResources = ""
        UltraGridColumn1.Header.Appearance = Appearance3
        resources.ApplyResources(UltraGridColumn1.Header, "UltraGridColumn1.Header")
        UltraGridColumn1.Header.VisiblePosition = 0
        UltraGridColumn1.Width = 69
        UltraGridColumn1.ForceApplyResources = "Header"
        UltraGridColumn2.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance4, "Appearance4")
        Appearance4.ForceApplyResources = ""
        UltraGridColumn2.CellAppearance = Appearance4
        resources.ApplyResources(UltraGridColumn2, "UltraGridColumn2")
        resources.ApplyResources(Appearance5, "Appearance5")
        Appearance5.ForceApplyResources = ""
        UltraGridColumn2.Header.Appearance = Appearance5
        resources.ApplyResources(UltraGridColumn2.Header, "UltraGridColumn2.Header")
        UltraGridColumn2.Header.VisiblePosition = 1
        UltraGridColumn2.Width = 93
        UltraGridColumn2.ForceApplyResources = "|Header"
        UltraGridColumn3.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance6, "Appearance6")
        Appearance6.ForceApplyResources = ""
        UltraGridColumn3.CellAppearance = Appearance6
        resources.ApplyResources(UltraGridColumn3, "UltraGridColumn3")
        resources.ApplyResources(Appearance7, "Appearance7")
        Appearance7.ForceApplyResources = ""
        UltraGridColumn3.Header.Appearance = Appearance7
        resources.ApplyResources(UltraGridColumn3.Header, "UltraGridColumn3.Header")
        UltraGridColumn3.Header.VisiblePosition = 2
        UltraGridColumn3.Width = 89
        UltraGridColumn3.ForceApplyResources = "|Header"
        UltraGridColumn4.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance8, "Appearance8")
        Appearance8.ForceApplyResources = ""
        UltraGridColumn4.CellAppearance = Appearance8
        resources.ApplyResources(UltraGridColumn4, "UltraGridColumn4")
        resources.ApplyResources(Appearance9, "Appearance9")
        Appearance9.ForceApplyResources = ""
        UltraGridColumn4.Header.Appearance = Appearance9
        resources.ApplyResources(UltraGridColumn4.Header, "UltraGridColumn4.Header")
        UltraGridColumn4.Header.VisiblePosition = 3
        UltraGridColumn4.Width = 90
        UltraGridColumn4.ForceApplyResources = "|Header"
        UltraGridColumn5.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance10, "Appearance10")
        Appearance10.ForceApplyResources = ""
        UltraGridColumn5.CellAppearance = Appearance10
        resources.ApplyResources(UltraGridColumn5, "UltraGridColumn5")
        resources.ApplyResources(Appearance11, "Appearance11")
        Appearance11.ForceApplyResources = ""
        UltraGridColumn5.Header.Appearance = Appearance11
        resources.ApplyResources(UltraGridColumn5.Header, "UltraGridColumn5.Header")
        UltraGridColumn5.Header.VisiblePosition = 4
        UltraGridColumn5.Width = 93
        UltraGridColumn5.ForceApplyResources = "|Header"
        UltraGridColumn6.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance12, "Appearance12")
        Appearance12.ForceApplyResources = ""
        UltraGridColumn6.CellAppearance = Appearance12
        resources.ApplyResources(UltraGridColumn6, "UltraGridColumn6")
        resources.ApplyResources(Appearance13, "Appearance13")
        Appearance13.ForceApplyResources = ""
        UltraGridColumn6.Header.Appearance = Appearance13
        resources.ApplyResources(UltraGridColumn6.Header, "UltraGridColumn6.Header")
        UltraGridColumn6.Header.VisiblePosition = 6
        UltraGridColumn6.ForceApplyResources = "|Header"
        UltraGridColumn7.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance14.ForeColor = System.Drawing.Color.Red
        resources.ApplyResources(Appearance14, "Appearance14")
        Appearance14.ForceApplyResources = ""
        UltraGridColumn7.CellAppearance = Appearance14
        resources.ApplyResources(UltraGridColumn7, "UltraGridColumn7")
        resources.ApplyResources(Appearance15, "Appearance15")
        Appearance15.ForceApplyResources = ""
        UltraGridColumn7.Header.Appearance = Appearance15
        resources.ApplyResources(UltraGridColumn7.Header, "UltraGridColumn7.Header")
        UltraGridColumn7.Header.VisiblePosition = 8
        UltraGridColumn7.Width = 119
        UltraGridColumn7.ForceApplyResources = "|Header"
        UltraGridColumn8.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance16, "Appearance16")
        Appearance16.ForceApplyResources = ""
        UltraGridColumn8.CellAppearance = Appearance16
        resources.ApplyResources(UltraGridColumn8, "UltraGridColumn8")
        resources.ApplyResources(Appearance17, "Appearance17")
        Appearance17.ForceApplyResources = ""
        UltraGridColumn8.Header.Appearance = Appearance17
        resources.ApplyResources(UltraGridColumn8.Header, "UltraGridColumn8.Header")
        UltraGridColumn8.Header.VisiblePosition = 5
        UltraGridColumn8.Width = 95
        UltraGridColumn8.ForceApplyResources = "|Header"
        UltraGridColumn9.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance18, "Appearance18")
        Appearance18.ForceApplyResources = ""
        UltraGridColumn9.CellAppearance = Appearance18
        resources.ApplyResources(UltraGridColumn9, "UltraGridColumn9")
        resources.ApplyResources(Appearance19, "Appearance19")
        Appearance19.ForceApplyResources = ""
        UltraGridColumn9.Header.Appearance = Appearance19
        resources.ApplyResources(UltraGridColumn9.Header, "UltraGridColumn9.Header")
        UltraGridColumn9.Header.VisiblePosition = 7
        UltraGridColumn9.Width = 93
        UltraGridColumn9.ForceApplyResources = "|Header"
        UltraGridColumn10.Header.VisiblePosition = 10
        UltraGridColumn11.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance20, "Appearance20")
        Appearance20.ForceApplyResources = ""
        UltraGridColumn11.CellAppearance = Appearance20
        UltraGridColumn11.DataType = GetType(Integer)
        resources.ApplyResources(UltraGridColumn11, "UltraGridColumn11")
        UltraGridColumn11.Formula = "[cash] + [credit] + [checks] + [remit] + [refund] +  [handsheet] + [third] + [age" &
    "ncy]"
        resources.ApplyResources(Appearance21, "Appearance21")
        Appearance21.ForceApplyResources = ""
        UltraGridColumn11.Header.Appearance = Appearance21
        resources.ApplyResources(UltraGridColumn11.Header, "UltraGridColumn11.Header")
        UltraGridColumn11.Header.VisiblePosition = 9
        UltraGridColumn11.Width = 110
        UltraGridColumn11.ForceApplyResources = "|Header"
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn1, UltraGridColumn2, UltraGridColumn3, UltraGridColumn4, UltraGridColumn5, UltraGridColumn6, UltraGridColumn7, UltraGridColumn8, UltraGridColumn9, UltraGridColumn10, UltraGridColumn11})
        UltraGridBand1.Header.Caption = resources.GetString("resource.Caption")
        UltraGridBand1.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        UltraGridBand1.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[True]
        UltraGridBand1.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
        resources.ApplyResources(Appearance22, "Appearance22")
        Appearance22.ForceApplyResources = ""
        SummarySettings1.Appearance = Appearance22
        SummarySettings1.DisplayFormat = "{0:#,##0}"
        SummarySettings1.GroupBySummaryValueAppearance = Appearance23
        resources.ApplyResources(Appearance24, "Appearance24")
        Appearance24.ForceApplyResources = ""
        SummarySettings2.Appearance = Appearance24
        SummarySettings2.DisplayFormat = "{0:#,##0}"
        SummarySettings2.GroupBySummaryValueAppearance = Appearance25
        resources.ApplyResources(Appearance26, "Appearance26")
        Appearance26.ForceApplyResources = ""
        SummarySettings3.Appearance = Appearance26
        SummarySettings3.DisplayFormat = "{0:#,##0}"
        SummarySettings3.GroupBySummaryValueAppearance = Appearance27
        resources.ApplyResources(Appearance28, "Appearance28")
        Appearance28.ForceApplyResources = ""
        SummarySettings4.Appearance = Appearance28
        SummarySettings4.DisplayFormat = "{0:#,##0}"
        SummarySettings4.GroupBySummaryValueAppearance = Appearance29
        resources.ApplyResources(Appearance30, "Appearance30")
        Appearance30.ForceApplyResources = ""
        SummarySettings5.Appearance = Appearance30
        SummarySettings5.DisplayFormat = "{0:#,##0}"
        SummarySettings5.GroupBySummaryValueAppearance = Appearance31
        Appearance32.ForeColor = System.Drawing.Color.Red
        resources.ApplyResources(Appearance32, "Appearance32")
        Appearance32.ForceApplyResources = ""
        SummarySettings6.Appearance = Appearance32
        SummarySettings6.DisplayFormat = "{0:(#,##0)}"
        SummarySettings6.GroupBySummaryValueAppearance = Appearance33
        resources.ApplyResources(Appearance34, "Appearance34")
        Appearance34.ForceApplyResources = ""
        SummarySettings7.Appearance = Appearance34
        SummarySettings7.DisplayFormat = "{0:#,##0}"
        SummarySettings7.GroupBySummaryValueAppearance = Appearance35
        resources.ApplyResources(Appearance36, "Appearance36")
        Appearance36.ForceApplyResources = ""
        SummarySettings8.Appearance = Appearance36
        SummarySettings8.DisplayFormat = "{0:#,##0}"
        SummarySettings8.GroupBySummaryValueAppearance = Appearance37
        resources.ApplyResources(Appearance38, "Appearance38")
        Appearance38.ForceApplyResources = ""
        SummarySettings9.Appearance = Appearance38
        SummarySettings9.DisplayFormat = "{0:#,##0}"
        SummarySettings9.GroupBySummaryValueAppearance = Appearance39
        UltraGridBand1.Summaries.AddRange(New Infragistics.Win.UltraWinGrid.SummarySettings() {SummarySettings1, SummarySettings2, SummarySettings3, SummarySettings4, SummarySettings5, SummarySettings6, SummarySettings7, SummarySettings8, SummarySettings9})
        resources.ApplyResources(UltraGridBand1, "UltraGridBand1")
        UltraGridColumn12.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn12.Header, "UltraGridColumn12.Header")
        UltraGridColumn12.Header.VisiblePosition = 0
        UltraGridColumn12.ForceApplyResources = "Header"
        UltraGridColumn13.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn13.Header, "UltraGridColumn13.Header")
        UltraGridColumn13.Header.VisiblePosition = 1
        UltraGridColumn13.Width = 113
        UltraGridColumn13.ForceApplyResources = "Header"
        UltraGridColumn14.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn14.Header, "UltraGridColumn14.Header")
        UltraGridColumn14.Header.VisiblePosition = 3
        UltraGridColumn14.ForceApplyResources = "Header"
        UltraGridColumn15.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance40, "Appearance40")
        Appearance40.ForceApplyResources = ""
        UltraGridColumn15.CellAppearance = Appearance40
        resources.ApplyResources(UltraGridColumn15, "UltraGridColumn15")
        resources.ApplyResources(Appearance41, "Appearance41")
        Appearance41.ForceApplyResources = ""
        UltraGridColumn15.Header.Appearance = Appearance41
        resources.ApplyResources(UltraGridColumn15.Header, "UltraGridColumn15.Header")
        UltraGridColumn15.Header.VisiblePosition = 4
        UltraGridColumn15.ForceApplyResources = "|Header"
        UltraGridColumn16.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn16.Header, "UltraGridColumn16.Header")
        UltraGridColumn16.Header.VisiblePosition = 6
        UltraGridColumn16.ForceApplyResources = "Header"
        UltraGridColumn17.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn17.Header, "UltraGridColumn17.Header")
        UltraGridColumn17.Header.VisiblePosition = 5
        UltraGridColumn17.Width = 120
        UltraGridColumn17.ForceApplyResources = "Header"
        UltraGridColumn18.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn18.Header, "UltraGridColumn18.Header")
        UltraGridColumn18.Header.VisiblePosition = 2
        UltraGridColumn18.Width = 118
        UltraGridColumn18.ForceApplyResources = "Header"
        UltraGridBand2.Columns.AddRange(New Object() {UltraGridColumn12, UltraGridColumn13, UltraGridColumn14, UltraGridColumn15, UltraGridColumn16, UltraGridColumn17, UltraGridColumn18})
        UltraGridBand2.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        resources.ApplyResources(Appearance42, "Appearance42")
        Appearance42.ForceApplyResources = ""
        SummarySettings10.Appearance = Appearance42
        SummarySettings10.DisplayFormat = "{0:#,##0}"
        SummarySettings10.GroupBySummaryValueAppearance = Appearance43
        UltraGridBand2.Summaries.AddRange(New Infragistics.Win.UltraWinGrid.SummarySettings() {SummarySettings10})
        Me.grdNonTransferred.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Me.grdNonTransferred.DisplayLayout.BandsSerializer.Add(UltraGridBand2)
        Me.grdNonTransferred.DisplayLayout.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Me.grdNonTransferred.DisplayLayout.CaptionVisible = Infragistics.Win.DefaultableBoolean.[False]
        Appearance98.BackColor = System.Drawing.SystemColors.ActiveBorder
        Appearance98.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance98.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance98.BorderColor = System.Drawing.SystemColors.Window
        resources.ApplyResources(Appearance98.FontData, "Appearance98.FontData")
        resources.ApplyResources(Appearance98, "Appearance98")
        Appearance98.ForceApplyResources = "FontData|"
        Me.grdNonTransferred.DisplayLayout.GroupByBox.Appearance = Appearance98
        Appearance99.ForeColor = System.Drawing.SystemColors.GrayText
        resources.ApplyResources(Appearance99.FontData, "Appearance99.FontData")
        resources.ApplyResources(Appearance99, "Appearance99")
        Appearance99.ForceApplyResources = "FontData|"
        Me.grdNonTransferred.DisplayLayout.GroupByBox.BandLabelAppearance = Appearance99
        Me.grdNonTransferred.DisplayLayout.GroupByBox.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Appearance100.BackColor = System.Drawing.SystemColors.ControlLightLight
        Appearance100.BackColor2 = System.Drawing.SystemColors.Control
        Appearance100.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance100.ForeColor = System.Drawing.SystemColors.GrayText
        resources.ApplyResources(Appearance100.FontData, "Appearance100.FontData")
        resources.ApplyResources(Appearance100, "Appearance100")
        Appearance100.ForceApplyResources = "FontData|"
        Me.grdNonTransferred.DisplayLayout.GroupByBox.PromptAppearance = Appearance100
        Appearance101.BackColor = System.Drawing.SystemColors.Window
        Appearance101.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Appearance101.FontData, "Appearance101.FontData")
        resources.ApplyResources(Appearance101, "Appearance101")
        Appearance101.ForceApplyResources = "FontData|"
        Me.grdNonTransferred.DisplayLayout.Override.ActiveCellAppearance = Appearance101
        Appearance102.BackColor = System.Drawing.SystemColors.Highlight
        Appearance102.ForeColor = System.Drawing.SystemColors.HighlightText
        resources.ApplyResources(Appearance102.FontData, "Appearance102.FontData")
        resources.ApplyResources(Appearance102, "Appearance102")
        Appearance102.ForceApplyResources = "FontData|"
        Me.grdNonTransferred.DisplayLayout.Override.ActiveRowAppearance = Appearance102
        Me.grdNonTransferred.DisplayLayout.Override.BorderStyleCell = Infragistics.Win.UIElementBorderStyle.Dotted
        Me.grdNonTransferred.DisplayLayout.Override.BorderStyleRow = Infragistics.Win.UIElementBorderStyle.Dotted
        Appearance103.BackColor = System.Drawing.SystemColors.Window
        resources.ApplyResources(Appearance103.FontData, "Appearance103.FontData")
        resources.ApplyResources(Appearance103, "Appearance103")
        Appearance103.ForceApplyResources = "FontData|"
        Me.grdNonTransferred.DisplayLayout.Override.CardAreaAppearance = Appearance103
        Appearance104.BorderColor = System.Drawing.Color.Silver
        Appearance104.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter
        resources.ApplyResources(Appearance104.FontData, "Appearance104.FontData")
        resources.ApplyResources(Appearance104, "Appearance104")
        Appearance104.ForceApplyResources = "FontData|"
        Me.grdNonTransferred.DisplayLayout.Override.CellAppearance = Appearance104
        Me.grdNonTransferred.DisplayLayout.Override.CellPadding = 0
        Appearance105.BackColor = System.Drawing.SystemColors.Control
        Appearance105.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance105.BackGradientAlignment = Infragistics.Win.GradientAlignment.Element
        Appearance105.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance105.BorderColor = System.Drawing.SystemColors.Window
        resources.ApplyResources(Appearance105.FontData, "Appearance105.FontData")
        resources.ApplyResources(Appearance105, "Appearance105")
        Appearance105.ForceApplyResources = "FontData|"
        Me.grdNonTransferred.DisplayLayout.Override.GroupByRowAppearance = Appearance105
        resources.ApplyResources(Appearance106, "Appearance106")
        resources.ApplyResources(Appearance106.FontData, "Appearance106.FontData")
        Appearance106.ForceApplyResources = "FontData|"
        Me.grdNonTransferred.DisplayLayout.Override.HeaderAppearance = Appearance106
        Me.grdNonTransferred.DisplayLayout.Override.HeaderStyle = Infragistics.Win.HeaderStyle.WindowsXPCommand
        Appearance107.BackColor = System.Drawing.SystemColors.Window
        Appearance107.BorderColor = System.Drawing.Color.Silver
        resources.ApplyResources(Appearance107.FontData, "Appearance107.FontData")
        resources.ApplyResources(Appearance107, "Appearance107")
        Appearance107.ForceApplyResources = "FontData|"
        Me.grdNonTransferred.DisplayLayout.Override.RowAppearance = Appearance107
        Appearance121.BackColor = System.Drawing.SystemColors.ControlLight
        resources.ApplyResources(Appearance121.FontData, "Appearance121.FontData")
        resources.ApplyResources(Appearance121, "Appearance121")
        Appearance121.ForceApplyResources = "FontData|"
        Me.grdNonTransferred.DisplayLayout.Override.TemplateAddRowAppearance = Appearance121
        resources.ApplyResources(Me.grdNonTransferred, "grdNonTransferred")
        Me.grdNonTransferred.Name = "grdNonTransferred"
        Me.grdNonTransferred.UpdateMode = Infragistics.Win.UltraWinGrid.UpdateMode.OnCellChangeOrLostFocus
        '
        'UltraCalcManager1
        '
        Me.UltraCalcManager1.ContainingControl = Me
        '
        'dsNonTransferred
        '
        UltraDataColumn4.DataType = GetType(Integer)
        UltraDataBand1.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3, UltraDataColumn4, UltraDataColumn5, UltraDataColumn6, UltraDataColumn7})
        Me.dsNonTransferred.Band.ChildBands.AddRange(New Object() {UltraDataBand1})
        UltraDataColumn9.DataType = GetType(Integer)
        UltraDataColumn9.DefaultValue = 0
        UltraDataColumn10.DataType = GetType(Integer)
        UltraDataColumn10.DefaultValue = 0
        UltraDataColumn11.DataType = GetType(Integer)
        UltraDataColumn11.DefaultValue = 0
        UltraDataColumn12.DataType = GetType(Integer)
        UltraDataColumn12.DefaultValue = 0
        UltraDataColumn13.DataType = GetType(Integer)
        UltraDataColumn14.DataType = GetType(Integer)
        UltraDataColumn15.DataType = GetType(Integer)
        UltraDataColumn16.DataType = GetType(Integer)
        Me.dsNonTransferred.Band.Columns.AddRange(New Object() {UltraDataColumn8, UltraDataColumn9, UltraDataColumn10, UltraDataColumn11, UltraDataColumn12, UltraDataColumn13, UltraDataColumn14, UltraDataColumn15, UltraDataColumn16})
        Me.dsNonTransferred.Band.Key = "ord010"
        '
        'UltraSplitter1
        '
        Me.UltraSplitter1.BackColor = System.Drawing.SystemColors.Control
        resources.ApplyResources(Me.UltraSplitter1, "UltraSplitter1")
        Me.UltraSplitter1.Name = "UltraSplitter1"
        Me.UltraSplitter1.RestoreExtent = 121
        '
        'grdTransferred
        '
        Me.grdTransferred.CalcManager = Me.UltraCalcManager1
        Me.grdTransferred.DataSource = Me.dsTransferred
        Appearance2.BackColor = System.Drawing.SystemColors.Window
        Appearance2.BorderColor = System.Drawing.SystemColors.InactiveCaption
        resources.ApplyResources(Appearance2.FontData, "Appearance2.FontData")
        resources.ApplyResources(Appearance2, "Appearance2")
        Appearance2.ForceApplyResources = "FontData|"
        Me.grdTransferred.DisplayLayout.Appearance = Appearance2
        UltraGridColumn19.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn19.Header, "UltraGridColumn19.Header")
        UltraGridColumn19.Header.VisiblePosition = 0
        UltraGridColumn19.Width = 163
        UltraGridColumn19.ForceApplyResources = "Header"
        UltraGridColumn20.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance44, "Appearance44")
        Appearance44.ForceApplyResources = ""
        UltraGridColumn20.CellAppearance = Appearance44
        resources.ApplyResources(UltraGridColumn20, "UltraGridColumn20")
        resources.ApplyResources(Appearance45, "Appearance45")
        Appearance45.ForceApplyResources = ""
        UltraGridColumn20.Header.Appearance = Appearance45
        resources.ApplyResources(UltraGridColumn20.Header, "UltraGridColumn20.Header")
        UltraGridColumn20.Header.VisiblePosition = 1
        UltraGridColumn20.Width = 93
        UltraGridColumn20.ForceApplyResources = "|Header"
        UltraGridColumn21.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance46, "Appearance46")
        Appearance46.ForceApplyResources = ""
        UltraGridColumn21.CellAppearance = Appearance46
        resources.ApplyResources(UltraGridColumn21, "UltraGridColumn21")
        resources.ApplyResources(Appearance47, "Appearance47")
        Appearance47.ForceApplyResources = ""
        UltraGridColumn21.Header.Appearance = Appearance47
        resources.ApplyResources(UltraGridColumn21.Header, "UltraGridColumn21.Header")
        UltraGridColumn21.Header.VisiblePosition = 2
        UltraGridColumn21.Width = 89
        UltraGridColumn21.ForceApplyResources = "|Header"
        UltraGridColumn22.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance48, "Appearance48")
        Appearance48.ForceApplyResources = ""
        UltraGridColumn22.CellAppearance = Appearance48
        resources.ApplyResources(UltraGridColumn22, "UltraGridColumn22")
        resources.ApplyResources(Appearance49, "Appearance49")
        Appearance49.ForceApplyResources = ""
        UltraGridColumn22.Header.Appearance = Appearance49
        resources.ApplyResources(UltraGridColumn22.Header, "UltraGridColumn22.Header")
        UltraGridColumn22.Header.VisiblePosition = 3
        UltraGridColumn22.Width = 90
        UltraGridColumn22.ForceApplyResources = "|Header"
        UltraGridColumn23.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance50, "Appearance50")
        Appearance50.ForceApplyResources = ""
        UltraGridColumn23.CellAppearance = Appearance50
        resources.ApplyResources(UltraGridColumn23, "UltraGridColumn23")
        resources.ApplyResources(Appearance51, "Appearance51")
        Appearance51.ForceApplyResources = ""
        UltraGridColumn23.Header.Appearance = Appearance51
        resources.ApplyResources(UltraGridColumn23.Header, "UltraGridColumn23.Header")
        UltraGridColumn23.Header.VisiblePosition = 4
        UltraGridColumn23.Width = 93
        UltraGridColumn23.ForceApplyResources = "|Header"
        UltraGridColumn24.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance52, "Appearance52")
        Appearance52.ForceApplyResources = ""
        UltraGridColumn24.CellAppearance = Appearance52
        resources.ApplyResources(UltraGridColumn24, "UltraGridColumn24")
        resources.ApplyResources(Appearance53, "Appearance53")
        Appearance53.ForceApplyResources = ""
        UltraGridColumn24.Header.Appearance = Appearance53
        resources.ApplyResources(UltraGridColumn24.Header, "UltraGridColumn24.Header")
        UltraGridColumn24.Header.VisiblePosition = 6
        UltraGridColumn24.ForceApplyResources = "|Header"
        UltraGridColumn25.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance54.ForeColor = System.Drawing.Color.Red
        resources.ApplyResources(Appearance54, "Appearance54")
        Appearance54.ForceApplyResources = ""
        UltraGridColumn25.CellAppearance = Appearance54
        resources.ApplyResources(UltraGridColumn25, "UltraGridColumn25")
        resources.ApplyResources(Appearance55, "Appearance55")
        Appearance55.ForceApplyResources = ""
        UltraGridColumn25.Header.Appearance = Appearance55
        resources.ApplyResources(UltraGridColumn25.Header, "UltraGridColumn25.Header")
        UltraGridColumn25.Header.VisiblePosition = 8
        UltraGridColumn25.Width = 119
        UltraGridColumn25.ForceApplyResources = "|Header"
        UltraGridColumn26.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance56, "Appearance56")
        Appearance56.ForceApplyResources = ""
        UltraGridColumn26.CellAppearance = Appearance56
        resources.ApplyResources(UltraGridColumn26, "UltraGridColumn26")
        resources.ApplyResources(Appearance57, "Appearance57")
        Appearance57.ForceApplyResources = ""
        UltraGridColumn26.Header.Appearance = Appearance57
        resources.ApplyResources(UltraGridColumn26.Header, "UltraGridColumn26.Header")
        UltraGridColumn26.Header.VisiblePosition = 5
        UltraGridColumn26.Width = 95
        UltraGridColumn26.ForceApplyResources = "|Header"
        UltraGridColumn27.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance59, "Appearance59")
        Appearance59.ForceApplyResources = ""
        UltraGridColumn27.CellAppearance = Appearance59
        resources.ApplyResources(UltraGridColumn27, "UltraGridColumn27")
        resources.ApplyResources(Appearance60, "Appearance60")
        Appearance60.ForceApplyResources = ""
        UltraGridColumn27.Header.Appearance = Appearance60
        resources.ApplyResources(UltraGridColumn27.Header, "UltraGridColumn27.Header")
        UltraGridColumn27.Header.VisiblePosition = 7
        UltraGridColumn27.Width = 90
        UltraGridColumn27.ForceApplyResources = "|Header"
        UltraGridColumn28.Header.VisiblePosition = 10
        UltraGridColumn29.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance61, "Appearance61")
        Appearance61.ForceApplyResources = ""
        UltraGridColumn29.CellAppearance = Appearance61
        UltraGridColumn29.DataType = GetType(Integer)
        resources.ApplyResources(UltraGridColumn29, "UltraGridColumn29")
        UltraGridColumn29.Formula = "[cash] + [credit] + [checks] + [remit] + [refund] +  [handsheet] + [third] + [age" &
    "ncy]"
        resources.ApplyResources(Appearance62, "Appearance62")
        Appearance62.ForceApplyResources = ""
        UltraGridColumn29.Header.Appearance = Appearance62
        resources.ApplyResources(UltraGridColumn29.Header, "UltraGridColumn29.Header")
        UltraGridColumn29.Header.VisiblePosition = 9
        UltraGridColumn29.Width = 110
        UltraGridColumn29.ForceApplyResources = "|Header"
        UltraGridBand3.Columns.AddRange(New Object() {UltraGridColumn19, UltraGridColumn20, UltraGridColumn21, UltraGridColumn22, UltraGridColumn23, UltraGridColumn24, UltraGridColumn25, UltraGridColumn26, UltraGridColumn27, UltraGridColumn28, UltraGridColumn29})
        UltraGridBand3.Header.Caption = resources.GetString("resource.Caption1")
        UltraGridBand3.HeaderVisible = True
        UltraGridBand3.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        UltraGridBand3.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[True]
        UltraGridBand3.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
        resources.ApplyResources(Appearance63, "Appearance63")
        Appearance63.ForceApplyResources = ""
        SummarySettings11.Appearance = Appearance63
        SummarySettings11.DisplayFormat = "{0:#,##0}"
        SummarySettings11.GroupBySummaryValueAppearance = Appearance64
        resources.ApplyResources(Appearance65, "Appearance65")
        Appearance65.ForceApplyResources = ""
        SummarySettings12.Appearance = Appearance65
        SummarySettings12.DisplayFormat = "{0:#,##0}"
        SummarySettings12.GroupBySummaryValueAppearance = Appearance66
        resources.ApplyResources(Appearance67, "Appearance67")
        Appearance67.ForceApplyResources = ""
        SummarySettings13.Appearance = Appearance67
        SummarySettings13.DisplayFormat = "{0:#,##0}"
        SummarySettings13.GroupBySummaryValueAppearance = Appearance68
        resources.ApplyResources(Appearance69, "Appearance69")
        Appearance69.ForceApplyResources = ""
        SummarySettings14.Appearance = Appearance69
        SummarySettings14.DisplayFormat = "{0:#,##0}"
        SummarySettings14.GroupBySummaryValueAppearance = Appearance70
        resources.ApplyResources(Appearance71, "Appearance71")
        Appearance71.ForceApplyResources = ""
        SummarySettings15.Appearance = Appearance71
        SummarySettings15.DisplayFormat = "{0:#,##0}"
        SummarySettings15.GroupBySummaryValueAppearance = Appearance72
        Appearance73.ForeColor = System.Drawing.Color.Red
        resources.ApplyResources(Appearance73, "Appearance73")
        Appearance73.ForceApplyResources = ""
        SummarySettings16.Appearance = Appearance73
        SummarySettings16.DisplayFormat = "{0:($#,##0)}"
        SummarySettings16.GroupBySummaryValueAppearance = Appearance74
        resources.ApplyResources(Appearance75, "Appearance75")
        Appearance75.ForceApplyResources = ""
        SummarySettings17.Appearance = Appearance75
        SummarySettings17.DisplayFormat = "{0:#,##0}"
        SummarySettings17.GroupBySummaryValueAppearance = Appearance87
        resources.ApplyResources(Appearance88, "Appearance88")
        Appearance88.ForceApplyResources = ""
        SummarySettings18.Appearance = Appearance88
        SummarySettings18.DisplayFormat = "{0:#,##0}"
        SummarySettings18.GroupBySummaryValueAppearance = Appearance89
        resources.ApplyResources(Appearance90, "Appearance90")
        Appearance90.ForceApplyResources = ""
        SummarySettings19.Appearance = Appearance90
        SummarySettings19.DisplayFormat = "{0:#,##0}"
        SummarySettings19.GroupBySummaryValueAppearance = Appearance91
        resources.ApplyResources(Appearance92, "Appearance92")
        Appearance92.ForceApplyResources = ""
        SummarySettings20.Appearance = Appearance92
        SummarySettings20.DisplayFormat = "{0:#,##0}"
        SummarySettings20.GroupBySummaryValueAppearance = Appearance93
        UltraGridBand3.Summaries.AddRange(New Infragistics.Win.UltraWinGrid.SummarySettings() {SummarySettings11, SummarySettings12, SummarySettings13, SummarySettings14, SummarySettings15, SummarySettings16, SummarySettings17, SummarySettings18, SummarySettings19, SummarySettings20})
        resources.ApplyResources(UltraGridBand3, "UltraGridBand3")
        UltraGridColumn30.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn30.Header, "UltraGridColumn30.Header")
        UltraGridColumn30.Header.VisiblePosition = 0
        UltraGridColumn30.ForceApplyResources = "Header"
        UltraGridColumn31.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn31.Header, "UltraGridColumn31.Header")
        UltraGridColumn31.Header.VisiblePosition = 1
        UltraGridColumn31.Width = 110
        UltraGridColumn31.ForceApplyResources = "Header"
        UltraGridColumn32.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn32.Header, "UltraGridColumn32.Header")
        UltraGridColumn32.Header.VisiblePosition = 3
        UltraGridColumn32.ForceApplyResources = "Header"
        UltraGridColumn33.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn33, "UltraGridColumn33")
        resources.ApplyResources(UltraGridColumn33.Header, "UltraGridColumn33.Header")
        UltraGridColumn33.Header.VisiblePosition = 4
        UltraGridColumn33.ForceApplyResources = "|Header"
        UltraGridColumn34.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn34.Header, "UltraGridColumn34.Header")
        UltraGridColumn34.Header.VisiblePosition = 6
        UltraGridColumn34.ForceApplyResources = "Header"
        UltraGridColumn35.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn35.Header, "UltraGridColumn35.Header")
        UltraGridColumn35.Header.VisiblePosition = 5
        UltraGridColumn35.Width = 119
        UltraGridColumn35.ForceApplyResources = "Header"
        UltraGridColumn36.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn36.Header, "UltraGridColumn36.Header")
        UltraGridColumn36.Header.VisiblePosition = 2
        UltraGridColumn36.Width = 122
        UltraGridColumn36.ForceApplyResources = "Header"
        UltraGridBand4.Columns.AddRange(New Object() {UltraGridColumn30, UltraGridColumn31, UltraGridColumn32, UltraGridColumn33, UltraGridColumn34, UltraGridColumn35, UltraGridColumn36})
        UltraGridBand4.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        SummarySettings21.DisplayFormat = "{0:#,##0}"
        SummarySettings21.GroupBySummaryValueAppearance = Appearance94
        UltraGridBand4.Summaries.AddRange(New Infragistics.Win.UltraWinGrid.SummarySettings() {SummarySettings21})
        Me.grdTransferred.DisplayLayout.BandsSerializer.Add(UltraGridBand3)
        Me.grdTransferred.DisplayLayout.BandsSerializer.Add(UltraGridBand4)
        Me.grdTransferred.DisplayLayout.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Me.grdTransferred.DisplayLayout.CaptionVisible = Infragistics.Win.DefaultableBoolean.[False]
        Appearance76.BackColor = System.Drawing.SystemColors.ActiveBorder
        Appearance76.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance76.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance76.BorderColor = System.Drawing.SystemColors.Window
        resources.ApplyResources(Appearance76.FontData, "Appearance76.FontData")
        resources.ApplyResources(Appearance76, "Appearance76")
        Appearance76.ForceApplyResources = "FontData|"
        Me.grdTransferred.DisplayLayout.GroupByBox.Appearance = Appearance76
        Appearance77.ForeColor = System.Drawing.SystemColors.GrayText
        resources.ApplyResources(Appearance77.FontData, "Appearance77.FontData")
        resources.ApplyResources(Appearance77, "Appearance77")
        Appearance77.ForceApplyResources = "FontData|"
        Me.grdTransferred.DisplayLayout.GroupByBox.BandLabelAppearance = Appearance77
        Me.grdTransferred.DisplayLayout.GroupByBox.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Appearance78.BackColor = System.Drawing.SystemColors.ControlLightLight
        Appearance78.BackColor2 = System.Drawing.SystemColors.Control
        Appearance78.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance78.ForeColor = System.Drawing.SystemColors.GrayText
        resources.ApplyResources(Appearance78.FontData, "Appearance78.FontData")
        resources.ApplyResources(Appearance78, "Appearance78")
        Appearance78.ForceApplyResources = "FontData|"
        Me.grdTransferred.DisplayLayout.GroupByBox.PromptAppearance = Appearance78
        Appearance79.BackColor = System.Drawing.SystemColors.Window
        Appearance79.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Appearance79.FontData, "Appearance79.FontData")
        resources.ApplyResources(Appearance79, "Appearance79")
        Appearance79.ForceApplyResources = "FontData|"
        Me.grdTransferred.DisplayLayout.Override.ActiveCellAppearance = Appearance79
        Appearance80.BackColor = System.Drawing.SystemColors.Highlight
        Appearance80.ForeColor = System.Drawing.SystemColors.HighlightText
        resources.ApplyResources(Appearance80.FontData, "Appearance80.FontData")
        resources.ApplyResources(Appearance80, "Appearance80")
        Appearance80.ForceApplyResources = "FontData|"
        Me.grdTransferred.DisplayLayout.Override.ActiveRowAppearance = Appearance80
        Me.grdTransferred.DisplayLayout.Override.BorderStyleCell = Infragistics.Win.UIElementBorderStyle.Dotted
        Me.grdTransferred.DisplayLayout.Override.BorderStyleRow = Infragistics.Win.UIElementBorderStyle.Dotted
        Appearance81.BackColor = System.Drawing.SystemColors.Window
        resources.ApplyResources(Appearance81.FontData, "Appearance81.FontData")
        resources.ApplyResources(Appearance81, "Appearance81")
        Appearance81.ForceApplyResources = "FontData|"
        Me.grdTransferred.DisplayLayout.Override.CardAreaAppearance = Appearance81
        Appearance82.BorderColor = System.Drawing.Color.Silver
        Appearance82.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter
        resources.ApplyResources(Appearance82.FontData, "Appearance82.FontData")
        resources.ApplyResources(Appearance82, "Appearance82")
        Appearance82.ForceApplyResources = "FontData|"
        Me.grdTransferred.DisplayLayout.Override.CellAppearance = Appearance82
        Me.grdTransferred.DisplayLayout.Override.CellPadding = 0
        Appearance83.BackColor = System.Drawing.SystemColors.Control
        Appearance83.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance83.BackGradientAlignment = Infragistics.Win.GradientAlignment.Element
        Appearance83.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance83.BorderColor = System.Drawing.SystemColors.Window
        resources.ApplyResources(Appearance83.FontData, "Appearance83.FontData")
        resources.ApplyResources(Appearance83, "Appearance83")
        Appearance83.ForceApplyResources = "FontData|"
        Me.grdTransferred.DisplayLayout.Override.GroupByRowAppearance = Appearance83
        resources.ApplyResources(Appearance84, "Appearance84")
        resources.ApplyResources(Appearance84.FontData, "Appearance84.FontData")
        Appearance84.ForceApplyResources = "FontData|"
        Me.grdTransferred.DisplayLayout.Override.HeaderAppearance = Appearance84
        Me.grdTransferred.DisplayLayout.Override.HeaderStyle = Infragistics.Win.HeaderStyle.WindowsXPCommand
        Appearance85.BackColor = System.Drawing.SystemColors.Window
        Appearance85.BorderColor = System.Drawing.Color.Silver
        resources.ApplyResources(Appearance85.FontData, "Appearance85.FontData")
        resources.ApplyResources(Appearance85, "Appearance85")
        Appearance85.ForceApplyResources = "FontData|"
        Me.grdTransferred.DisplayLayout.Override.RowAppearance = Appearance85
        Appearance86.BackColor = System.Drawing.SystemColors.ControlLight
        resources.ApplyResources(Appearance86.FontData, "Appearance86.FontData")
        resources.ApplyResources(Appearance86, "Appearance86")
        Appearance86.ForceApplyResources = "FontData|"
        Me.grdTransferred.DisplayLayout.Override.TemplateAddRowAppearance = Appearance86
        resources.ApplyResources(Me.grdTransferred, "grdTransferred")
        Me.grdTransferred.Name = "grdTransferred"
        Me.grdTransferred.UpdateMode = Infragistics.Win.UltraWinGrid.UpdateMode.OnCellChangeOrLostFocus
        '
        'dsTransferred
        '
        UltraDataColumn20.DataType = GetType(Integer)
        UltraDataBand2.Columns.AddRange(New Object() {UltraDataColumn17, UltraDataColumn18, UltraDataColumn19, UltraDataColumn20, UltraDataColumn21, UltraDataColumn22, UltraDataColumn23})
        Me.dsTransferred.Band.ChildBands.AddRange(New Object() {UltraDataBand2})
        UltraDataColumn24.DataType = GetType(Date)
        UltraDataColumn25.DataType = GetType(Integer)
        UltraDataColumn25.DefaultValue = 0
        UltraDataColumn26.DataType = GetType(Integer)
        UltraDataColumn26.DefaultValue = 0
        UltraDataColumn27.DataType = GetType(Integer)
        UltraDataColumn27.DefaultValue = 0
        UltraDataColumn28.DataType = GetType(Integer)
        UltraDataColumn28.DefaultValue = 0
        UltraDataColumn29.DataType = GetType(Integer)
        UltraDataColumn30.DataType = GetType(Integer)
        UltraDataColumn31.DataType = GetType(Integer)
        UltraDataColumn32.DataType = GetType(Integer)
        Me.dsTransferred.Band.Columns.AddRange(New Object() {UltraDataColumn24, UltraDataColumn25, UltraDataColumn26, UltraDataColumn27, UltraDataColumn28, UltraDataColumn29, UltraDataColumn30, UltraDataColumn31, UltraDataColumn32})
        Me.dsTransferred.Band.Key = "ord010"
        '
        'UltraPanel1
        '
        Appearance113.BackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(255, Byte), Integer))
        resources.ApplyResources(Appearance113.FontData, "Appearance113.FontData")
        resources.ApplyResources(Appearance113, "Appearance113")
        Appearance113.ForceApplyResources = "FontData|"
        Me.UltraPanel1.Appearance = Appearance113
        '
        'UltraPanel1.ClientArea
        '
        Me.UltraPanel1.ClientArea.Controls.Add(Me.btnSearch)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.ucYM)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.UltraLabel1)
        resources.ApplyResources(Me.UltraPanel1, "UltraPanel1")
        Me.UltraPanel1.Name = "UltraPanel1"
        '
        'btnSearch
        '
        Appearance108.Image = "Refresh.png"
        resources.ApplyResources(Appearance108.FontData, "Appearance108.FontData")
        resources.ApplyResources(Appearance108, "Appearance108")
        Appearance108.ForceApplyResources = "FontData|"
        Me.btnSearch.Appearance = Appearance108
        Me.btnSearch.ButtonStyle = Infragistics.Win.UIElementButtonStyle.ButtonSoft
        resources.ApplyResources(Me.btnSearch, "btnSearch")
        Me.btnSearch.ImageList = Me.ImageList1
        Me.btnSearch.Name = "btnSearch"
        '
        'ImageList1
        '
        Me.ImageList1.ImageStream = CType(resources.GetObject("ImageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.ImageList1.TransparentColor = System.Drawing.Color.Transparent
        Me.ImageList1.Images.SetKeyName(0, "Refresh.png")
        '
        'ucYM
        '
        Me.ucYM.AllowNull = False
        'Me.ucYM.DataValue = New Date(2024, 11, 1, 0, 0, 0, 0)
        resources.ApplyResources(Me.ucYM, "ucYM")
        'Me.ucYM.Month = 11
        Me.ucYM.Name = "ucYM"
        Me.ucYM.OpenFullPermission = False
        Me.ucYM.PermissionType = BeautyDAL.BaseUserControl.enuPermissionType.Limited
        Me.ucYM.SizeInPoints = 0!
        'Me.ucYM.Year = 2024
        '
        'UltraLabel1
        '
        resources.ApplyResources(Appearance118, "Appearance118")
        resources.ApplyResources(Appearance118.FontData, "Appearance118.FontData")
        Appearance118.ForceApplyResources = "FontData|"
        Me.UltraLabel1.Appearance = Appearance118
        resources.ApplyResources(Me.UltraLabel1, "UltraLabel1")
        Me.UltraLabel1.Name = "UltraLabel1"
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
        Appearance119.BackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(255, Byte), Integer))
        resources.ApplyResources(Appearance119.FontData, "Appearance119.FontData")
        resources.ApplyResources(Appearance119, "Appearance119")
        Appearance119.ForceApplyResources = "FontData|"
        Me.UltraPanel2.Appearance = Appearance119
        '
        'UltraPanel2.ClientArea
        '
        Me.UltraPanel2.ClientArea.Controls.Add(Me.UltraLabel8)
        resources.ApplyResources(Me.UltraPanel2, "UltraPanel2")
        Me.UltraPanel2.Name = "UltraPanel2"
        '
        'UltraLabel8
        '
        resources.ApplyResources(Appearance120, "Appearance120")
        resources.ApplyResources(Appearance120.FontData, "Appearance120.FontData")
        Appearance120.ForceApplyResources = "FontData|"
        Me.UltraLabel8.Appearance = Appearance120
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
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1})
        resources.ApplyResources(UltraToolbar1, "UltraToolbar1")
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
        resources.ApplyResources(Appearance109.FontData, "Appearance109.FontData")
        Appearance109.Image = Global.Clinic13.My.Resources.Resources.PurpleSquare
        resources.ApplyResources(Appearance109, "Appearance109")
        Appearance109.ForceApplyResources = "FontData|"
        ButtonTool2.SharedPropsInternal.AppearancesSmall.Appearance = Appearance109
        resources.ApplyResources(ButtonTool2.SharedPropsInternal, "ButtonTool2.SharedPropsInternal")
        ButtonTool2.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool2.ForceApplyResources = "SharedPropsInternal"
        Appearance110.Image = Global.Clinic13.My.Resources.Resources.one_cell_left
        resources.ApplyResources(Appearance110.FontData, "Appearance110.FontData")
        resources.ApplyResources(Appearance110, "Appearance110")
        Appearance110.ForceApplyResources = "FontData|"
        ButtonTool8.SharedPropsInternal.AppearancesSmall.Appearance = Appearance110
        resources.ApplyResources(ButtonTool8.SharedPropsInternal, "ButtonTool8.SharedPropsInternal")
        ButtonTool8.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool8.SharedPropsInternal.Enabled = False
        ButtonTool8.ForceApplyResources = "SharedPropsInternal"
        resources.ApplyResources(PopupMenuTool1.SharedPropsInternal, "PopupMenuTool1.SharedPropsInternal")
        PopupMenuTool1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool6, ButtonTool7})
        PopupMenuTool1.ForceApplyResources = "SharedPropsInternal"
        Appearance111.Image = Global.Clinic13.My.Resources.Resources.TaskDialog
        resources.ApplyResources(Appearance111.FontData, "Appearance111.FontData")
        resources.ApplyResources(Appearance111, "Appearance111")
        Appearance111.ForceApplyResources = "FontData|"
        ButtonTool4.SharedPropsInternal.AppearancesSmall.Appearance = Appearance111
        resources.ApplyResources(ButtonTool4.SharedPropsInternal, "ButtonTool4.SharedPropsInternal")
        ButtonTool4.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool4.SharedPropsInternal.Enabled = False
        ButtonTool4.ForceApplyResources = "SharedPropsInternal"
        resources.ApplyResources(ButtonTool9.SharedPropsInternal, "ButtonTool9.SharedPropsInternal")
        ButtonTool9.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool9.SharedPropsInternal.Enabled = False
        ButtonTool9.ForceApplyResources = "SharedPropsInternal"
        Appearance112.Image = Global.Clinic13.My.Resources.Resources.Accountant_Edit
        resources.ApplyResources(Appearance112.FontData, "Appearance112.FontData")
        resources.ApplyResources(Appearance112, "Appearance112")
        Appearance112.ForceApplyResources = "FontData|"
        ButtonTool12.SharedPropsInternal.AppearancesSmall.Appearance = Appearance112
        resources.ApplyResources(ButtonTool12.SharedPropsInternal, "ButtonTool12.SharedPropsInternal")
        ButtonTool12.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool12.SharedPropsInternal.Enabled = False
        ButtonTool12.ForceApplyResources = "SharedPropsInternal"
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool2, ButtonTool8, PopupMenuTool1, ButtonTool4, ButtonTool9, ButtonTool12})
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
        'bwLoad
        '
        '
        'bwLoadItems
        '
        '
        'FrmActualSearch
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
        Me.Name = "FrmActualSearch"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.FrmAppointmentSearch_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.FrmAppointmentSearch_Fill_Panel.ResumeLayout(False)
        CType(Me.grdNonTransferred, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraCalcManager1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsNonTransferred, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.grdTransferred, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsTransferred, System.ComponentModel.ISupportInitialize).EndInit()
        Me.UltraPanel1.ClientArea.ResumeLayout(False)
        Me.UltraPanel1.ResumeLayout(False)
        Me.UltraPanel2.ClientArea.ResumeLayout(False)
        Me.UltraPanel2.ResumeLayout(False)
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents FrmAppointmentSearch_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents _FrmAppointmentSearch_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _FrmAppointmentSearch_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _FrmAppointmentSearch_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _FrmAppointmentSearch_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents UltraPanel1 As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents btnSearch As Infragistics.Win.Misc.UltraButton
    Friend WithEvents ImageList1 As System.Windows.Forms.ImageList
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents UltraCalcManager1 As Infragistics.Win.UltraWinCalcManager.UltraCalcManager
    Friend WithEvents UltraPanel2 As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents UltraLabel8 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents ContextMenuStrip1 As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents dsNonTransferred As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents grdNonTransferred As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents dsTransferred As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents UltraSplitter1 As Infragistics.Win.Misc.UltraSplitter
    Friend WithEvents grdTransferred As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents bwLoad As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwLoadItems As System.ComponentModel.BackgroundWorker
    Friend WithEvents ucYM As ucYearMonth
End Class
