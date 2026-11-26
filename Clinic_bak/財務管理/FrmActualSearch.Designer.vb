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
        Dim UltraGridColumn37 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("acc_date")
        Dim Appearance95 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance96 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn38 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cash")
        Dim Appearance97 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance114 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn39 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("credit")
        Dim Appearance116 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance117 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn40 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("checks")
        Dim Appearance122 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance123 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn41 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("remit")
        Dim Appearance124 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance125 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn42 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("third")
        Dim Appearance126 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance127 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn43 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("refund")
        Dim Appearance128 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance129 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn44 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("handsheet")
        Dim Appearance130 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance131 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn45 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("agency")
        Dim Appearance132 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance133 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn46 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ord010_payment")
        Dim UltraGridColumn47 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("subTotal", 0)
        Dim Appearance134 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance135 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings1 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, "", "cash", 1, True, "ord010", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, Nothing, -1, False)
        Dim Appearance136 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance137 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings2 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "credit", 2, True, "ord010", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, Nothing, -1, False)
        Dim Appearance138 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance139 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings3 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "checks", 3, True, "ord010", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, Nothing, -1, False)
        Dim Appearance140 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance141 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings4 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "remit", 4, True, "ord010", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, Nothing, -1, False)
        Dim Appearance142 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance143 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings5 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "subTotal", 0, False, "ord010", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, Nothing, -1, False)
        Dim Appearance144 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance145 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings6 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "refund", 6, True, "ord010", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, Nothing, -1, False)
        Dim Appearance146 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance147 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings7 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "handsheet", 7, True, "ord010", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "handsheet", 7, True)
        Dim Appearance148 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance149 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings8 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "third", 5, True, "ord010", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "third", 5, True)
        Dim Appearance150 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance151 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings9 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "agency", 8, True, "ord010", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "agency", 8, True)
        Dim Appearance152 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance153 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand2 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("ord010_payment", 0)
        Dim UltraGridColumn48 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
        Dim UltraGridColumn49 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name")
        Dim UltraGridColumn50 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payment_type")
        Dim UltraGridColumn51 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("amount")
        Dim Appearance154 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance155 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn52 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("refund_type")
        Dim UltraGridColumn53 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_name")
        Dim UltraGridColumn54 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_create_name")
        Dim SummarySettings10 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "amount", 3, True, "ord010_payment", 1, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "amount", 3, True)
        Dim Appearance156 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance157 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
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
        Dim UltraGridColumn55 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("acc_date")
        Dim UltraGridColumn56 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cash")
        Dim Appearance158 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance159 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn57 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("credit")
        Dim Appearance160 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance161 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn58 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("checks")
        Dim Appearance162 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance163 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn59 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("remit")
        Dim Appearance164 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance165 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn60 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("third")
        Dim Appearance166 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance167 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn61 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("refund")
        Dim Appearance168 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance169 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn62 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("handsheet")
        Dim Appearance170 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance171 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn63 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("agency")
        Dim Appearance172 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance173 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn64 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ord010_payment")
        Dim UltraGridColumn65 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("subTotal", 0)
        Dim Appearance174 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance175 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings11 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, "", "cash", 1, True, "ord010", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, Nothing, -1, False)
        Dim Appearance176 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance177 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings12 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "credit", 2, True, "ord010", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, Nothing, -1, False)
        Dim Appearance178 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance179 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings13 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "checks", 3, True, "ord010", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, Nothing, -1, False)
        Dim Appearance180 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance181 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings14 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "remit", 4, True, "ord010", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, Nothing, -1, False)
        Dim Appearance182 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance183 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings15 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "subTotal", 0, False, "ord010", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, Nothing, -1, False)
        Dim Appearance184 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance185 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings16 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "refund", 6, True, "ord010", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, Nothing, -1, False)
        Dim Appearance186 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance187 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings17 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "handsheet", 7, True, "ord010", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "handsheet", 7, True)
        Dim Appearance188 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance189 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings18 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "third", 5, True, "ord010", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "third", 5, True)
        Dim Appearance190 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance191 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings19 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, "", "agency", 8, True, "ord010", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "agency", 8, True)
        Dim Appearance192 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance193 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings20 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "agency", 8, True, "ord010", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "agency", 8, True)
        Dim Appearance194 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance195 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand4 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("ord010_payment", 0)
        Dim UltraGridColumn66 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
        Dim UltraGridColumn67 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name")
        Dim UltraGridColumn68 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payment_type")
        Dim UltraGridColumn69 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("amount")
        Dim UltraGridColumn70 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("refund_type")
        Dim UltraGridColumn71 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_name")
        Dim UltraGridColumn72 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_create_name")
        Dim SummarySettings21 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "amount", 3, True, "ord010_payment", 1, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "amount", 3, True)
        Dim Appearance196 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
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
        Me.ucYM = New Clinic13.ucYearMonth()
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
        UltraGridColumn37.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance95, "Appearance95")
        Appearance95.ForceApplyResources = ""
        UltraGridColumn37.CellAppearance = Appearance95
        resources.ApplyResources(Appearance96, "Appearance96")
        Appearance96.ForceApplyResources = ""
        UltraGridColumn37.Header.Appearance = Appearance96
        resources.ApplyResources(UltraGridColumn37.Header, "UltraGridColumn37.Header")
        UltraGridColumn37.Header.VisiblePosition = 0
        UltraGridColumn37.Width = 69
        UltraGridColumn37.ForceApplyResources = "Header"
        UltraGridColumn38.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance97, "Appearance97")
        Appearance97.ForceApplyResources = ""
        UltraGridColumn38.CellAppearance = Appearance97
        resources.ApplyResources(UltraGridColumn38, "UltraGridColumn38")
        resources.ApplyResources(Appearance114, "Appearance114")
        Appearance114.ForceApplyResources = ""
        UltraGridColumn38.Header.Appearance = Appearance114
        resources.ApplyResources(UltraGridColumn38.Header, "UltraGridColumn38.Header")
        UltraGridColumn38.Header.VisiblePosition = 1
        UltraGridColumn38.Width = 93
        UltraGridColumn38.ForceApplyResources = "|Header"
        UltraGridColumn39.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance116, "Appearance116")
        Appearance116.ForceApplyResources = ""
        UltraGridColumn39.CellAppearance = Appearance116
        resources.ApplyResources(UltraGridColumn39, "UltraGridColumn39")
        resources.ApplyResources(Appearance117, "Appearance117")
        Appearance117.ForceApplyResources = ""
        UltraGridColumn39.Header.Appearance = Appearance117
        resources.ApplyResources(UltraGridColumn39.Header, "UltraGridColumn39.Header")
        UltraGridColumn39.Header.VisiblePosition = 2
        UltraGridColumn39.Width = 89
        UltraGridColumn39.ForceApplyResources = "|Header"
        UltraGridColumn40.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance122, "Appearance122")
        Appearance122.ForceApplyResources = ""
        UltraGridColumn40.CellAppearance = Appearance122
        resources.ApplyResources(UltraGridColumn40, "UltraGridColumn40")
        resources.ApplyResources(Appearance123, "Appearance123")
        Appearance123.ForceApplyResources = ""
        UltraGridColumn40.Header.Appearance = Appearance123
        resources.ApplyResources(UltraGridColumn40.Header, "UltraGridColumn40.Header")
        UltraGridColumn40.Header.VisiblePosition = 3
        UltraGridColumn40.Width = 90
        UltraGridColumn40.ForceApplyResources = "|Header"
        UltraGridColumn41.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance124, "Appearance124")
        Appearance124.ForceApplyResources = ""
        UltraGridColumn41.CellAppearance = Appearance124
        resources.ApplyResources(UltraGridColumn41, "UltraGridColumn41")
        resources.ApplyResources(Appearance125, "Appearance125")
        Appearance125.ForceApplyResources = ""
        UltraGridColumn41.Header.Appearance = Appearance125
        resources.ApplyResources(UltraGridColumn41.Header, "UltraGridColumn41.Header")
        UltraGridColumn41.Header.VisiblePosition = 4
        UltraGridColumn41.Width = 93
        UltraGridColumn41.ForceApplyResources = "|Header"
        UltraGridColumn42.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance126, "Appearance126")
        Appearance126.ForceApplyResources = ""
        UltraGridColumn42.CellAppearance = Appearance126
        resources.ApplyResources(UltraGridColumn42, "UltraGridColumn42")
        resources.ApplyResources(Appearance127, "Appearance127")
        Appearance127.ForceApplyResources = ""
        UltraGridColumn42.Header.Appearance = Appearance127
        resources.ApplyResources(UltraGridColumn42.Header, "UltraGridColumn42.Header")
        UltraGridColumn42.Header.VisiblePosition = 6
        UltraGridColumn42.ForceApplyResources = "|Header"
        UltraGridColumn43.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance128.ForeColor = System.Drawing.Color.Red
        resources.ApplyResources(Appearance128, "Appearance128")
        Appearance128.ForceApplyResources = ""
        UltraGridColumn43.CellAppearance = Appearance128
        resources.ApplyResources(UltraGridColumn43, "UltraGridColumn43")
        resources.ApplyResources(Appearance129, "Appearance129")
        Appearance129.ForceApplyResources = ""
        UltraGridColumn43.Header.Appearance = Appearance129
        resources.ApplyResources(UltraGridColumn43.Header, "UltraGridColumn43.Header")
        UltraGridColumn43.Header.VisiblePosition = 8
        UltraGridColumn43.Width = 119
        UltraGridColumn43.ForceApplyResources = "|Header"
        UltraGridColumn44.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance130, "Appearance130")
        Appearance130.ForceApplyResources = ""
        UltraGridColumn44.CellAppearance = Appearance130
        resources.ApplyResources(UltraGridColumn44, "UltraGridColumn44")
        resources.ApplyResources(Appearance131, "Appearance131")
        Appearance131.ForceApplyResources = ""
        UltraGridColumn44.Header.Appearance = Appearance131
        resources.ApplyResources(UltraGridColumn44.Header, "UltraGridColumn44.Header")
        UltraGridColumn44.Header.VisiblePosition = 5
        UltraGridColumn44.Width = 95
        UltraGridColumn44.ForceApplyResources = "|Header"
        UltraGridColumn45.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance132, "Appearance132")
        Appearance132.ForceApplyResources = ""
        UltraGridColumn45.CellAppearance = Appearance132
        resources.ApplyResources(UltraGridColumn45, "UltraGridColumn45")
        resources.ApplyResources(Appearance133, "Appearance133")
        Appearance133.ForceApplyResources = ""
        UltraGridColumn45.Header.Appearance = Appearance133
        resources.ApplyResources(UltraGridColumn45.Header, "UltraGridColumn45.Header")
        UltraGridColumn45.Header.VisiblePosition = 7
        UltraGridColumn45.Width = 93
        UltraGridColumn45.ForceApplyResources = "|Header"
        UltraGridColumn46.Header.VisiblePosition = 10
        UltraGridColumn47.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance134, "Appearance134")
        Appearance134.ForceApplyResources = ""
        UltraGridColumn47.CellAppearance = Appearance134
        UltraGridColumn47.DataType = GetType(Integer)
        resources.ApplyResources(UltraGridColumn47, "UltraGridColumn47")
        UltraGridColumn47.Formula = "[cash] + [credit] + [checks] + [remit] + [refund] +  [handsheet] + [third] + [age" &
    "ncy]"
        resources.ApplyResources(Appearance135, "Appearance135")
        Appearance135.ForceApplyResources = ""
        UltraGridColumn47.Header.Appearance = Appearance135
        resources.ApplyResources(UltraGridColumn47.Header, "UltraGridColumn47.Header")
        UltraGridColumn47.Header.VisiblePosition = 9
        UltraGridColumn47.Width = 110
        UltraGridColumn47.ForceApplyResources = "|Header"
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn37, UltraGridColumn38, UltraGridColumn39, UltraGridColumn40, UltraGridColumn41, UltraGridColumn42, UltraGridColumn43, UltraGridColumn44, UltraGridColumn45, UltraGridColumn46, UltraGridColumn47})
        UltraGridBand1.Header.Caption = resources.GetString("resource.Caption")
        UltraGridBand1.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        UltraGridBand1.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[True]
        UltraGridBand1.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
        resources.ApplyResources(Appearance136, "Appearance136")
        Appearance136.ForceApplyResources = ""
        SummarySettings1.Appearance = Appearance136
        SummarySettings1.DisplayFormat = "{0:#,##0}"
        SummarySettings1.GroupBySummaryValueAppearance = Appearance137
        resources.ApplyResources(Appearance138, "Appearance138")
        Appearance138.ForceApplyResources = ""
        SummarySettings2.Appearance = Appearance138
        SummarySettings2.DisplayFormat = "{0:#,##0}"
        SummarySettings2.GroupBySummaryValueAppearance = Appearance139
        resources.ApplyResources(Appearance140, "Appearance140")
        Appearance140.ForceApplyResources = ""
        SummarySettings3.Appearance = Appearance140
        SummarySettings3.DisplayFormat = "{0:#,##0}"
        SummarySettings3.GroupBySummaryValueAppearance = Appearance141
        resources.ApplyResources(Appearance142, "Appearance142")
        Appearance142.ForceApplyResources = ""
        SummarySettings4.Appearance = Appearance142
        SummarySettings4.DisplayFormat = "{0:#,##0}"
        SummarySettings4.GroupBySummaryValueAppearance = Appearance143
        resources.ApplyResources(Appearance144, "Appearance144")
        Appearance144.ForceApplyResources = ""
        SummarySettings5.Appearance = Appearance144
        SummarySettings5.DisplayFormat = "{0:#,##0}"
        SummarySettings5.GroupBySummaryValueAppearance = Appearance145
        Appearance146.ForeColor = System.Drawing.Color.Red
        resources.ApplyResources(Appearance146, "Appearance146")
        Appearance146.ForceApplyResources = ""
        SummarySettings6.Appearance = Appearance146
        SummarySettings6.DisplayFormat = "{0:(#,##0)}"
        SummarySettings6.GroupBySummaryValueAppearance = Appearance147
        resources.ApplyResources(Appearance148, "Appearance148")
        Appearance148.ForceApplyResources = ""
        SummarySettings7.Appearance = Appearance148
        SummarySettings7.DisplayFormat = "{0:#,##0}"
        SummarySettings7.GroupBySummaryValueAppearance = Appearance149
        resources.ApplyResources(Appearance150, "Appearance150")
        Appearance150.ForceApplyResources = ""
        SummarySettings8.Appearance = Appearance150
        SummarySettings8.DisplayFormat = "{0:#,##0}"
        SummarySettings8.GroupBySummaryValueAppearance = Appearance151
        resources.ApplyResources(Appearance152, "Appearance152")
        Appearance152.ForceApplyResources = ""
        SummarySettings9.Appearance = Appearance152
        SummarySettings9.DisplayFormat = "{0:#,##0}"
        SummarySettings9.GroupBySummaryValueAppearance = Appearance153
        UltraGridBand1.Summaries.AddRange(New Infragistics.Win.UltraWinGrid.SummarySettings() {SummarySettings1, SummarySettings2, SummarySettings3, SummarySettings4, SummarySettings5, SummarySettings6, SummarySettings7, SummarySettings8, SummarySettings9})
        resources.ApplyResources(UltraGridBand1, "UltraGridBand1")
        UltraGridColumn48.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn48.Header, "UltraGridColumn48.Header")
        UltraGridColumn48.Header.VisiblePosition = 0
        UltraGridColumn48.ForceApplyResources = "Header"
        UltraGridColumn49.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn49.Header, "UltraGridColumn49.Header")
        UltraGridColumn49.Header.VisiblePosition = 1
        UltraGridColumn49.Width = 113
        UltraGridColumn49.ForceApplyResources = "Header"
        UltraGridColumn50.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn50.Header, "UltraGridColumn50.Header")
        UltraGridColumn50.Header.VisiblePosition = 3
        UltraGridColumn50.ForceApplyResources = "Header"
        UltraGridColumn51.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance154, "Appearance154")
        Appearance154.ForceApplyResources = ""
        UltraGridColumn51.CellAppearance = Appearance154
        resources.ApplyResources(UltraGridColumn51, "UltraGridColumn51")
        resources.ApplyResources(Appearance155, "Appearance155")
        Appearance155.ForceApplyResources = ""
        UltraGridColumn51.Header.Appearance = Appearance155
        resources.ApplyResources(UltraGridColumn51.Header, "UltraGridColumn51.Header")
        UltraGridColumn51.Header.VisiblePosition = 4
        UltraGridColumn51.ForceApplyResources = "|Header"
        UltraGridColumn52.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn52.Header, "UltraGridColumn52.Header")
        UltraGridColumn52.Header.VisiblePosition = 6
        UltraGridColumn52.ForceApplyResources = "Header"
        UltraGridColumn53.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn53.Header, "UltraGridColumn53.Header")
        UltraGridColumn53.Header.VisiblePosition = 5
        UltraGridColumn53.Width = 120
        UltraGridColumn53.ForceApplyResources = "Header"
        UltraGridColumn54.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn54.Header, "UltraGridColumn54.Header")
        UltraGridColumn54.Header.VisiblePosition = 2
        UltraGridColumn54.Width = 118
        UltraGridColumn54.ForceApplyResources = "Header"
        UltraGridBand2.Columns.AddRange(New Object() {UltraGridColumn48, UltraGridColumn49, UltraGridColumn50, UltraGridColumn51, UltraGridColumn52, UltraGridColumn53, UltraGridColumn54})
        UltraGridBand2.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        resources.ApplyResources(Appearance156, "Appearance156")
        Appearance156.ForceApplyResources = ""
        SummarySettings10.Appearance = Appearance156
        SummarySettings10.DisplayFormat = "{0:#,##0}"
        SummarySettings10.GroupBySummaryValueAppearance = Appearance157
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
        UltraGridColumn55.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn55.Header, "UltraGridColumn55.Header")
        UltraGridColumn55.Header.VisiblePosition = 0
        UltraGridColumn55.Width = 163
        UltraGridColumn55.ForceApplyResources = "Header"
        UltraGridColumn56.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance158, "Appearance158")
        Appearance158.ForceApplyResources = ""
        UltraGridColumn56.CellAppearance = Appearance158
        resources.ApplyResources(UltraGridColumn56, "UltraGridColumn56")
        resources.ApplyResources(Appearance159, "Appearance159")
        Appearance159.ForceApplyResources = ""
        UltraGridColumn56.Header.Appearance = Appearance159
        resources.ApplyResources(UltraGridColumn56.Header, "UltraGridColumn56.Header")
        UltraGridColumn56.Header.VisiblePosition = 1
        UltraGridColumn56.Width = 93
        UltraGridColumn56.ForceApplyResources = "|Header"
        UltraGridColumn57.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance160, "Appearance160")
        Appearance160.ForceApplyResources = ""
        UltraGridColumn57.CellAppearance = Appearance160
        resources.ApplyResources(UltraGridColumn57, "UltraGridColumn57")
        resources.ApplyResources(Appearance161, "Appearance161")
        Appearance161.ForceApplyResources = ""
        UltraGridColumn57.Header.Appearance = Appearance161
        resources.ApplyResources(UltraGridColumn57.Header, "UltraGridColumn57.Header")
        UltraGridColumn57.Header.VisiblePosition = 2
        UltraGridColumn57.Width = 89
        UltraGridColumn57.ForceApplyResources = "|Header"
        UltraGridColumn58.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance162, "Appearance162")
        Appearance162.ForceApplyResources = ""
        UltraGridColumn58.CellAppearance = Appearance162
        resources.ApplyResources(UltraGridColumn58, "UltraGridColumn58")
        resources.ApplyResources(Appearance163, "Appearance163")
        Appearance163.ForceApplyResources = ""
        UltraGridColumn58.Header.Appearance = Appearance163
        resources.ApplyResources(UltraGridColumn58.Header, "UltraGridColumn58.Header")
        UltraGridColumn58.Header.VisiblePosition = 3
        UltraGridColumn58.Width = 90
        UltraGridColumn58.ForceApplyResources = "|Header"
        UltraGridColumn59.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance164, "Appearance164")
        Appearance164.ForceApplyResources = ""
        UltraGridColumn59.CellAppearance = Appearance164
        resources.ApplyResources(UltraGridColumn59, "UltraGridColumn59")
        resources.ApplyResources(Appearance165, "Appearance165")
        Appearance165.ForceApplyResources = ""
        UltraGridColumn59.Header.Appearance = Appearance165
        resources.ApplyResources(UltraGridColumn59.Header, "UltraGridColumn59.Header")
        UltraGridColumn59.Header.VisiblePosition = 4
        UltraGridColumn59.Width = 93
        UltraGridColumn59.ForceApplyResources = "|Header"
        UltraGridColumn60.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance166, "Appearance166")
        Appearance166.ForceApplyResources = ""
        UltraGridColumn60.CellAppearance = Appearance166
        resources.ApplyResources(UltraGridColumn60, "UltraGridColumn60")
        resources.ApplyResources(Appearance167, "Appearance167")
        Appearance167.ForceApplyResources = ""
        UltraGridColumn60.Header.Appearance = Appearance167
        resources.ApplyResources(UltraGridColumn60.Header, "UltraGridColumn60.Header")
        UltraGridColumn60.Header.VisiblePosition = 6
        UltraGridColumn60.ForceApplyResources = "|Header"
        UltraGridColumn61.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance168.ForeColor = System.Drawing.Color.Red
        resources.ApplyResources(Appearance168, "Appearance168")
        Appearance168.ForceApplyResources = ""
        UltraGridColumn61.CellAppearance = Appearance168
        resources.ApplyResources(UltraGridColumn61, "UltraGridColumn61")
        resources.ApplyResources(Appearance169, "Appearance169")
        Appearance169.ForceApplyResources = ""
        UltraGridColumn61.Header.Appearance = Appearance169
        resources.ApplyResources(UltraGridColumn61.Header, "UltraGridColumn61.Header")
        UltraGridColumn61.Header.VisiblePosition = 8
        UltraGridColumn61.Width = 119
        UltraGridColumn61.ForceApplyResources = "|Header"
        UltraGridColumn62.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance170, "Appearance170")
        Appearance170.ForceApplyResources = ""
        UltraGridColumn62.CellAppearance = Appearance170
        resources.ApplyResources(UltraGridColumn62, "UltraGridColumn62")
        resources.ApplyResources(Appearance171, "Appearance171")
        Appearance171.ForceApplyResources = ""
        UltraGridColumn62.Header.Appearance = Appearance171
        resources.ApplyResources(UltraGridColumn62.Header, "UltraGridColumn62.Header")
        UltraGridColumn62.Header.VisiblePosition = 5
        UltraGridColumn62.Width = 95
        UltraGridColumn62.ForceApplyResources = "|Header"
        UltraGridColumn63.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance172, "Appearance172")
        Appearance172.ForceApplyResources = ""
        UltraGridColumn63.CellAppearance = Appearance172
        resources.ApplyResources(UltraGridColumn63, "UltraGridColumn63")
        resources.ApplyResources(Appearance173, "Appearance173")
        Appearance173.ForceApplyResources = ""
        UltraGridColumn63.Header.Appearance = Appearance173
        resources.ApplyResources(UltraGridColumn63.Header, "UltraGridColumn63.Header")
        UltraGridColumn63.Header.VisiblePosition = 7
        UltraGridColumn63.Width = 90
        UltraGridColumn63.ForceApplyResources = "|Header"
        UltraGridColumn64.Header.VisiblePosition = 10
        UltraGridColumn65.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance174, "Appearance174")
        Appearance174.ForceApplyResources = ""
        UltraGridColumn65.CellAppearance = Appearance174
        UltraGridColumn65.DataType = GetType(Integer)
        resources.ApplyResources(UltraGridColumn65, "UltraGridColumn65")
        UltraGridColumn65.Formula = "[cash] + [credit] + [checks] + [remit] + [refund] +  [handsheet] + [third] + [age" &
    "ncy]"
        resources.ApplyResources(Appearance175, "Appearance175")
        Appearance175.ForceApplyResources = ""
        UltraGridColumn65.Header.Appearance = Appearance175
        resources.ApplyResources(UltraGridColumn65.Header, "UltraGridColumn65.Header")
        UltraGridColumn65.Header.VisiblePosition = 9
        UltraGridColumn65.Width = 110
        UltraGridColumn65.ForceApplyResources = "|Header"
        UltraGridBand3.Columns.AddRange(New Object() {UltraGridColumn55, UltraGridColumn56, UltraGridColumn57, UltraGridColumn58, UltraGridColumn59, UltraGridColumn60, UltraGridColumn61, UltraGridColumn62, UltraGridColumn63, UltraGridColumn64, UltraGridColumn65})
        UltraGridBand3.Header.Caption = resources.GetString("resource.Caption1")
        UltraGridBand3.HeaderVisible = True
        UltraGridBand3.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        UltraGridBand3.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[True]
        UltraGridBand3.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
        resources.ApplyResources(Appearance176, "Appearance176")
        Appearance176.ForceApplyResources = ""
        SummarySettings11.Appearance = Appearance176
        SummarySettings11.DisplayFormat = "{0:#,##0}"
        SummarySettings11.GroupBySummaryValueAppearance = Appearance177
        resources.ApplyResources(Appearance178, "Appearance178")
        Appearance178.ForceApplyResources = ""
        SummarySettings12.Appearance = Appearance178
        SummarySettings12.DisplayFormat = "{0:#,##0}"
        SummarySettings12.GroupBySummaryValueAppearance = Appearance179
        resources.ApplyResources(Appearance180, "Appearance180")
        Appearance180.ForceApplyResources = ""
        SummarySettings13.Appearance = Appearance180
        SummarySettings13.DisplayFormat = "{0:#,##0}"
        SummarySettings13.GroupBySummaryValueAppearance = Appearance181
        resources.ApplyResources(Appearance182, "Appearance182")
        Appearance182.ForceApplyResources = ""
        SummarySettings14.Appearance = Appearance182
        SummarySettings14.DisplayFormat = "{0:#,##0}"
        SummarySettings14.GroupBySummaryValueAppearance = Appearance183
        resources.ApplyResources(Appearance184, "Appearance184")
        Appearance184.ForceApplyResources = ""
        SummarySettings15.Appearance = Appearance184
        SummarySettings15.DisplayFormat = "{0:#,##0}"
        SummarySettings15.GroupBySummaryValueAppearance = Appearance185
        Appearance186.ForeColor = System.Drawing.Color.Red
        resources.ApplyResources(Appearance186, "Appearance186")
        Appearance186.ForceApplyResources = ""
        SummarySettings16.Appearance = Appearance186
        SummarySettings16.DisplayFormat = "{0:($#,##0)}"
        SummarySettings16.GroupBySummaryValueAppearance = Appearance187
        resources.ApplyResources(Appearance188, "Appearance188")
        Appearance188.ForceApplyResources = ""
        SummarySettings17.Appearance = Appearance188
        SummarySettings17.DisplayFormat = "{0:#,##0}"
        SummarySettings17.GroupBySummaryValueAppearance = Appearance189
        resources.ApplyResources(Appearance190, "Appearance190")
        Appearance190.ForceApplyResources = ""
        SummarySettings18.Appearance = Appearance190
        SummarySettings18.DisplayFormat = "{0:#,##0}"
        SummarySettings18.GroupBySummaryValueAppearance = Appearance191
        resources.ApplyResources(Appearance192, "Appearance192")
        Appearance192.ForceApplyResources = ""
        SummarySettings19.Appearance = Appearance192
        SummarySettings19.DisplayFormat = "{0:#,##0}"
        SummarySettings19.GroupBySummaryValueAppearance = Appearance193
        resources.ApplyResources(Appearance194, "Appearance194")
        Appearance194.ForceApplyResources = ""
        SummarySettings20.Appearance = Appearance194
        SummarySettings20.DisplayFormat = "{0:#,##0}"
        SummarySettings20.GroupBySummaryValueAppearance = Appearance195
        UltraGridBand3.Summaries.AddRange(New Infragistics.Win.UltraWinGrid.SummarySettings() {SummarySettings11, SummarySettings12, SummarySettings13, SummarySettings14, SummarySettings15, SummarySettings16, SummarySettings17, SummarySettings18, SummarySettings19, SummarySettings20})
        resources.ApplyResources(UltraGridBand3, "UltraGridBand3")
        UltraGridColumn66.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn66.Header, "UltraGridColumn66.Header")
        UltraGridColumn66.Header.VisiblePosition = 0
        UltraGridColumn66.ForceApplyResources = "Header"
        UltraGridColumn67.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn67.Header, "UltraGridColumn67.Header")
        UltraGridColumn67.Header.VisiblePosition = 1
        UltraGridColumn67.Width = 110
        UltraGridColumn67.ForceApplyResources = "Header"
        UltraGridColumn68.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn68.Header, "UltraGridColumn68.Header")
        UltraGridColumn68.Header.VisiblePosition = 3
        UltraGridColumn68.ForceApplyResources = "Header"
        UltraGridColumn69.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn69, "UltraGridColumn69")
        resources.ApplyResources(UltraGridColumn69.Header, "UltraGridColumn69.Header")
        UltraGridColumn69.Header.VisiblePosition = 4
        UltraGridColumn69.ForceApplyResources = "|Header"
        UltraGridColumn70.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn70.Header, "UltraGridColumn70.Header")
        UltraGridColumn70.Header.VisiblePosition = 6
        UltraGridColumn70.ForceApplyResources = "Header"
        UltraGridColumn71.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn71.Header, "UltraGridColumn71.Header")
        UltraGridColumn71.Header.VisiblePosition = 5
        UltraGridColumn71.Width = 119
        UltraGridColumn71.ForceApplyResources = "Header"
        UltraGridColumn72.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn72.Header, "UltraGridColumn72.Header")
        UltraGridColumn72.Header.VisiblePosition = 2
        UltraGridColumn72.Width = 122
        UltraGridColumn72.ForceApplyResources = "Header"
        UltraGridBand4.Columns.AddRange(New Object() {UltraGridColumn66, UltraGridColumn67, UltraGridColumn68, UltraGridColumn69, UltraGridColumn70, UltraGridColumn71, UltraGridColumn72})
        UltraGridBand4.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        SummarySettings21.DisplayFormat = "{0:#,##0}"
        SummarySettings21.GroupBySummaryValueAppearance = Appearance196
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
        'ucYM
        '
        Me.ucYM.AllowNull = False
        'Me.ucYM.DataValue = New Date(2021, 9, 1, 0, 0, 0, 0)
        resources.ApplyResources(Me.ucYM, "ucYM")
        'Me.ucYM.Month = 9
        Me.ucYM.Name = "ucYM"
        Me.ucYM.OpenFullPermission = False
        Me.ucYM.PermissionType = Clinic13.ucYearMonth.enuPermissionType.Limited
        Me.ucYM.SizeInPoints = 0!
        'Me.ucYM.Year = 2021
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
