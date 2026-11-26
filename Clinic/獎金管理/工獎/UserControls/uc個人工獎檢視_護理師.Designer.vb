<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class uc個人工獎檢視_護理師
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
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(uc個人工獎檢視_護理師))
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("summ", -1)
        Dim UltraGridColumn130 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("comm_yr")
        Dim Appearance211 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance212 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn131 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("comm_month")
        Dim Appearance213 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance214 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn132 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("title")
        Dim Appearance215 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance216 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn133 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("醫師")
        Dim UltraGridColumn134 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("護理師")
        Dim UltraGridColumn135 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("護理師1")
        Dim UltraGridColumn136 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("美容師")
        Dim UltraGridColumn137 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("開刀房分紅")
        Dim Appearance217 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance218 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance219 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand2 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("醫師", 0)
        Dim UltraGridColumn138 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("emp_name")
        Dim UltraGridColumn139 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("comm")
        Dim Appearance220 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance221 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn140 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_reviewed")
        Dim Appearance222 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance223 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn141 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("record")
        Dim Appearance224 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance225 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance226 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand3 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("record", 1)
        Dim UltraGridColumn142 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("last_execute_date")
        Dim UltraGridColumn143 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num", -1, Nothing, 0, Infragistics.Win.UltraWinGrid.SortIndicator.Descending, False)
        Dim UltraGridColumn144 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name")
        Dim UltraGridColumn145 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_type")
        Dim UltraGridColumn146 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("shared_payment")
        Dim Appearance227 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance228 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn147 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("record_id")
        Dim UltraGridColumn148 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("merged")
        Dim Appearance229 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance230 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn149 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("log_count")
        Dim Appearance231 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance232 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn150 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_reviewed")
        Dim Appearance233 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn151 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("comm")
        Dim Appearance234 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance235 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn152 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("adj_shared_payment")
        Dim Appearance236 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance237 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn153 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("referral")
        Dim Appearance238 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance239 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn154 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("perc_referral")
        Dim Appearance240 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance241 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn155 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_item")
        Dim UltraGridColumn156 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("record_item")
        Dim UltraGridColumn157 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("credit")
        Dim Appearance242 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance243 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance244 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings1 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "shared_credit_cost", 9, True, "order_item", 3, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, Nothing, -1, False)
        Dim Appearance245 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance246 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings2 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "shared_free_cost", 8, True, "order_item", 3, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, Nothing, -1, False)
        Dim Appearance247 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance248 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings3 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "shared_prod_cost", 10, True, "order_item", 3, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, Nothing, -1, False)
        Dim Appearance249 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance250 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings4 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "shared_anethesia_cost", 11, True, "order_item", 3, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, Nothing, -1, False)
        Dim Appearance251 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance252 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings5 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "comm", 9, True, "record", 2, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "comm", 9, True)
        Dim Appearance253 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance254 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand4 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("order_item", 2)
        Dim UltraGridColumn158 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_type_name")
        Dim UltraGridColumn159 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("heal_detail_no")
        Dim UltraGridColumn160 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("full_name")
        Dim UltraGridColumn161 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_price")
        Dim Appearance255 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance256 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn162 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("total_use_qty")
        Dim Appearance257 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance258 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn163 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("use_qty")
        Dim Appearance259 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance260 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn164 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("shared_payment")
        Dim Appearance261 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance262 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn165 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("adj_sharedpayment")
        Dim Appearance263 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance264 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn166 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("shared_free_cost")
        Dim Appearance265 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance266 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn167 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("shared_credit_cost")
        Dim Appearance267 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance268 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn168 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("shared_prod_cost")
        Dim Appearance269 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance270 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn169 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("shared_anethesia_cost")
        Dim Appearance271 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance272 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn170 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("shared_referral")
        Dim Appearance273 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance274 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn171 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("comm_type")
        Dim UltraGridColumn172 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("comm_type_name")
        Dim UltraGridColumn173 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("adj_shared_payment")
        Dim Appearance275 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance276 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn174 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("perc_comm")
        Dim Appearance277 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance278 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn175 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("comm")
        Dim Appearance279 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance280 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn176 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("volume")
        Dim Appearance281 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance282 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn177 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("volume_comm")
        Dim Appearance283 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance284 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn178 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("part_count")
        Dim Appearance285 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance286 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn179 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("part_comm")
        Dim Appearance287 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance288 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn180 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("single_count")
        Dim Appearance289 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance290 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn181 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("single_comm")
        Dim Appearance291 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance292 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance293 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance294 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance295 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings6 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "shared_credit_cost", 9, True, "order_item", 3, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "shared_credit_cost", 9, True)
        Dim Appearance296 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance297 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings7 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "shared_free_cost", 8, True, "order_item", 3, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "shared_free_cost", 8, True)
        Dim Appearance298 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance299 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings8 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "shared_prod_cost", 10, True, "order_item", 3, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "shared_prod_cost", 10, True)
        Dim Appearance300 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance301 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings9 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "shared_anethesia_cost", 11, True, "order_item", 3, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "shared_anethesia_cost", 11, True)
        Dim Appearance302 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance303 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings10 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "shared_payment", 6, True, "order_item", 3, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "shared_payment", 6, True)
        Dim Appearance304 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance305 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings11 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "comm", 17, True, "order_item", 3, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "comm", 17, True)
        Dim Appearance306 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance307 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings12 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "adj_shared_payment", 15, True, "order_item", 3, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "adj_shared_payment", 15, True)
        Dim Appearance308 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance309 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand5 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("record_item", 2)
        Dim UltraGridColumn182 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("execute_date")
        Dim UltraGridColumn183 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("doctor_execute_time_from")
        Dim UltraGridColumn184 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("doctor_execute_time_end")
        Dim UltraGridColumn185 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("total_hours")
        Dim Appearance310 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance311 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn186 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("use_qty")
        Dim Appearance312 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance313 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn187 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("doctor_actual_unit")
        Dim UltraGridColumn188 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("doctor_actual_qty")
        Dim Appearance314 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance315 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn189 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("doctor_count_part")
        Dim Appearance316 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance317 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn190 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("anesthesia_cost")
        Dim Appearance318 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance319 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn191 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod_cost")
        Dim Appearance320 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance321 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn192 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_reviewed")
        Dim Appearance322 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn193 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("doctor_count")
        Dim Appearance323 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance324 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance325 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance326 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance327 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand6 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("credit", 2)
        Dim UltraGridColumn194 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_type_name")
        Dim UltraGridColumn195 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("heal_detail_no")
        Dim UltraGridColumn196 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("full_name")
        Dim UltraGridColumn197 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_price")
        Dim Appearance328 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance329 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn198 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("base_price")
        Dim Appearance330 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance331 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn199 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("qty")
        Dim Appearance332 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance333 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn200 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("shared_payment")
        Dim Appearance334 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance335 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn201 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("amount_credit")
        Dim Appearance336 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance337 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn202 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("shared_credit")
        Dim Appearance338 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance339 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn203 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("perc_credit")
        Dim Appearance340 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance341 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn204 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("shared_cost")
        Dim Appearance342 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance343 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn205 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("total_free_cost")
        Dim Appearance344 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance345 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn206 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("shared_free_cost")
        Dim Appearance346 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance347 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance348 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance349 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance350 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand7 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("護理師", 0)
        Dim UltraGridColumn207 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("emp_name")
        Dim UltraGridColumn208 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("service_hours")
        Dim Appearance351 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance352 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn209 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pay_per_hour")
        Dim Appearance353 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance354 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn210 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_reviewed")
        Dim Appearance355 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn211 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("service_pay")
        Dim Appearance356 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance357 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn212 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("detail2")
        Dim UltraGridColumn213 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("service2")
        Dim Appearance358 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance359 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance360 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand8 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("detail2", 6)
        Dim UltraGridColumn214 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("execute_date", -1, Nothing, 0, Infragistics.Win.UltraWinGrid.SortIndicator.Ascending, False)
        Dim UltraGridColumn215 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name")
        Dim UltraGridColumn216 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("doctor_name")
        Dim UltraGridColumn217 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
        Dim UltraGridColumn218 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("detail_name")
        Dim UltraGridColumn219 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("service_period")
        Dim UltraGridColumn220 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("service_hours")
        Dim Appearance361 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance362 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn221 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("service_pay")
        Dim Appearance363 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance364 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn222 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_reviewed")
        Dim Appearance365 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn223 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pay_per_hour")
        Dim Appearance366 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance367 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn224 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("service_hours_reviewed")
        Dim Appearance368 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance369 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance370 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance371 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance372 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings13 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "service_pay", 7, True, "detail2", 7, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "service_pay", 7, True)
        Dim Appearance373 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance374 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings14 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "service_hours", 6, True, "detail2", 7, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "service_hours", 6, True)
        Dim Appearance375 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance376 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings15 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "service_hours_reviewed", 10, True, "detail2", 7, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "service_hours_reviewed", 10, True)
        Dim Appearance377 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance378 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand9 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("service2", 6)
        Dim UltraGridColumn225 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("execute_date")
        Dim UltraGridColumn226 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("service_name")
        Dim UltraGridColumn227 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name")
        Dim UltraGridColumn228 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
        Dim UltraGridColumn229 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("unit")
        Dim UltraGridColumn230 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("unit_price")
        Dim Appearance379 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance380 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn231 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("qty")
        Dim Appearance381 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance382 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn232 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_reviewed")
        Dim UltraGridColumn233 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("bonus")
        Dim Appearance383 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance384 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance385 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance386 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand10 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("護理師1", 0)
        Dim UltraGridColumn234 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("emp_name")
        Dim UltraGridColumn235 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_reviewed")
        Dim UltraGridColumn236 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("bonus")
        Dim Appearance387 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance388 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn237 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("service1")
        Dim Appearance389 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance390 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance391 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand11 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("service1", 9)
        Dim UltraGridColumn238 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("execute_date", -1, Nothing, 0, Infragistics.Win.UltraWinGrid.SortIndicator.Ascending, False)
        Dim UltraGridColumn239 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("service_name")
        Dim UltraGridColumn240 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name")
        Dim UltraGridColumn241 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
        Dim UltraGridColumn242 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("unit")
        Dim UltraGridColumn243 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("unit_price")
        Dim Appearance392 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance393 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn244 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("qty")
        Dim Appearance394 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance395 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn245 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_reviewed")
        Dim Appearance396 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn246 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("bonus")
        Dim Appearance397 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance398 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance399 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance400 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand12 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("美容師", 0)
        Dim UltraGridColumn247 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("emp_name")
        Dim UltraGridColumn248 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("detail3")
        Dim Appearance401 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance402 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance403 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand13 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("detail3", 11)
        Dim UltraGridColumn249 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("execute_date", -1, Nothing, 1, Infragistics.Win.UltraWinGrid.SortIndicator.Ascending, False)
        Dim UltraGridColumn250 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("service_name")
        Dim UltraGridColumn251 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name", -1, Nothing, 0, Infragistics.Win.UltraWinGrid.SortIndicator.Ascending, False)
        Dim UltraGridColumn252 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
        Dim UltraGridColumn253 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("unit")
        Dim UltraGridColumn254 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("unit_price")
        Dim Appearance404 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance405 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn255 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("qty")
        Dim Appearance406 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance407 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn256 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_reviewed")
        Dim Appearance408 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn257 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("bonus")
        Dim Appearance409 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance410 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance411 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance412 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance413 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand14 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("開刀房分紅", 0)
        Dim UltraGridColumn258 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("emp_name")
        Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance10 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataBand1 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("醫師")
        Dim UltraDataBand2 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("record")
        Dim UltraDataBand3 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("order_item")
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_type_name")
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("heal_detail_no")
        Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("full_name")
        Dim UltraDataColumn4 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_price")
        Dim UltraDataColumn5 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("total_use_qty")
        Dim UltraDataColumn6 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("use_qty")
        Dim UltraDataColumn7 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("shared_payment")
        Dim UltraDataColumn8 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("adj_sharedpayment")
        Dim UltraDataColumn9 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("shared_free_cost")
        Dim UltraDataColumn10 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("shared_credit_cost")
        Dim UltraDataColumn11 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("shared_prod_cost")
        Dim UltraDataColumn12 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("shared_anethesia_cost")
        Dim UltraDataColumn13 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("shared_referral")
        Dim UltraDataColumn14 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("comm_type")
        Dim UltraDataColumn15 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("comm_type_name")
        Dim UltraDataColumn16 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("adj_shared_payment")
        Dim UltraDataColumn17 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("perc_comm")
        Dim UltraDataColumn18 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("comm")
        Dim UltraDataColumn19 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("volume")
        Dim UltraDataColumn20 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("volume_comm")
        Dim UltraDataColumn21 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("part_count")
        Dim UltraDataColumn22 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("part_comm")
        Dim UltraDataColumn23 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("single_count")
        Dim UltraDataColumn24 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("single_comm")
        Dim UltraDataBand4 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("record_item")
        Dim UltraDataColumn25 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("execute_date")
        Dim UltraDataColumn26 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("doctor_execute_time_from")
        Dim UltraDataColumn27 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("doctor_execute_time_end")
        Dim UltraDataColumn28 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("total_hours")
        Dim UltraDataColumn29 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("use_qty")
        Dim UltraDataColumn30 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("doctor_actual_unit")
        Dim UltraDataColumn31 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("doctor_actual_qty")
        Dim UltraDataColumn32 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("doctor_count_part")
        Dim UltraDataColumn33 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("anesthesia_cost")
        Dim UltraDataColumn34 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_cost")
        Dim UltraDataColumn35 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_reviewed")
        Dim UltraDataColumn36 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("doctor_count")
        Dim UltraDataBand5 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("credit")
        Dim UltraDataColumn37 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_type_name")
        Dim UltraDataColumn38 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("heal_detail_no")
        Dim UltraDataColumn39 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("full_name")
        Dim UltraDataColumn40 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_price")
        Dim UltraDataColumn41 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("base_price")
        Dim UltraDataColumn42 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("qty")
        Dim UltraDataColumn43 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("shared_payment")
        Dim UltraDataColumn44 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("amount_credit")
        Dim UltraDataColumn45 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("shared_credit")
        Dim UltraDataColumn46 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("perc_credit")
        Dim UltraDataColumn47 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("shared_cost")
        Dim UltraDataColumn48 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("total_free_cost")
        Dim UltraDataColumn49 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("shared_free_cost")
        Dim UltraDataColumn50 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("last_execute_date")
        Dim UltraDataColumn51 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn52 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn53 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_type")
        Dim UltraDataColumn54 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("shared_payment")
        Dim UltraDataColumn55 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("record_id")
        Dim UltraDataColumn56 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("merged")
        Dim UltraDataColumn57 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("log_count")
        Dim UltraDataColumn58 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_reviewed")
        Dim UltraDataColumn59 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("comm")
        Dim UltraDataColumn60 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("adj_shared_payment")
        Dim UltraDataColumn61 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("referral")
        Dim UltraDataColumn62 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("perc_referral")
        Dim UltraDataColumn63 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("emp_name")
        Dim UltraDataColumn64 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("comm")
        Dim UltraDataColumn65 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_reviewed")
        Dim UltraDataBand6 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("護理師")
        Dim UltraDataBand7 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("detail2")
        Dim UltraDataColumn66 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("execute_date")
        Dim UltraDataColumn67 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn68 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("doctor_name")
        Dim UltraDataColumn69 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn70 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("detail_name")
        Dim UltraDataColumn71 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("service_period")
        Dim UltraDataColumn72 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("service_hours")
        Dim UltraDataColumn73 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("service_pay")
        Dim UltraDataColumn74 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_reviewed")
        Dim UltraDataColumn75 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pay_per_hour")
        Dim UltraDataColumn76 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("service_hours_reviewed")
        Dim UltraDataBand8 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("service2")
        Dim UltraDataColumn77 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("execute_date")
        Dim UltraDataColumn78 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("service_name")
        Dim UltraDataColumn79 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn80 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn81 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("unit")
        Dim UltraDataColumn82 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("unit_price")
        Dim UltraDataColumn83 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("qty")
        Dim UltraDataColumn84 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_reviewed")
        Dim UltraDataColumn85 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("bonus")
        Dim UltraDataColumn86 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("emp_name")
        Dim UltraDataColumn87 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("service_hours")
        Dim UltraDataColumn88 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pay_per_hour")
        Dim UltraDataColumn89 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_reviewed")
        Dim UltraDataColumn90 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("service_pay")
        Dim UltraDataBand9 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("護理師1")
        Dim UltraDataBand10 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("service1")
        Dim UltraDataColumn91 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("execute_date")
        Dim UltraDataColumn92 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("service_name")
        Dim UltraDataColumn93 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn94 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn95 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("unit")
        Dim UltraDataColumn96 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("unit_price")
        Dim UltraDataColumn97 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("qty")
        Dim UltraDataColumn98 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_reviewed")
        Dim UltraDataColumn99 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("bonus")
        Dim UltraDataColumn100 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("emp_name")
        Dim UltraDataColumn101 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_reviewed")
        Dim UltraDataColumn102 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("bonus")
        Dim UltraDataBand11 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("美容師")
        Dim UltraDataBand12 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("detail3")
        Dim UltraDataColumn103 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("execute_date")
        Dim UltraDataColumn104 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("service_name")
        Dim UltraDataColumn105 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn106 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn107 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("unit")
        Dim UltraDataColumn108 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("unit_price")
        Dim UltraDataColumn109 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("qty")
        Dim UltraDataColumn110 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_reviewed")
        Dim UltraDataColumn111 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("bonus")
        Dim UltraDataColumn112 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("emp_name")
        Dim UltraDataBand13 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("開刀房分紅")
        Dim UltraDataColumn113 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("emp_name")
        Dim UltraDataColumn114 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("comm_yr")
        Dim UltraDataColumn115 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("comm_month")
        Dim UltraDataColumn116 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("title")
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.lblSummHeader = New Infragistics.Win.Misc.UltraLabel()
        Me.grdResult = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsItems = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.bwLoadSubItems = New System.ComponentModel.BackgroundWorker()
        Me.bwUpdateDoctorReferral = New System.ComponentModel.BackgroundWorker()
        Me.Panel1.SuspendLayout()
        CType(Me.grdResult, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsItems, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.lblSummHeader)
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Name = "Panel1"
        '
        'lblSummHeader
        '
        resources.ApplyResources(Appearance1, "Appearance1")
        resources.ApplyResources(Appearance1.FontData, "Appearance1.FontData")
        Appearance1.ForceApplyResources = "FontData|"
        Me.lblSummHeader.Appearance = Appearance1
        resources.ApplyResources(Me.lblSummHeader, "lblSummHeader")
        Me.lblSummHeader.Name = "lblSummHeader"
        '
        'grdResult
        '
        Me.grdResult.DataSource = Me.dsItems
        Appearance8.BackColor = System.Drawing.Color.White
        Appearance8.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance8.BackGradientStyle = Infragistics.Win.GradientStyle.ForwardDiagonal
        resources.ApplyResources(Appearance8.FontData, "Appearance8.FontData")
        resources.ApplyResources(Appearance8, "Appearance8")
        Appearance8.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Appearance = Appearance8
        UltraGridColumn130.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance211, "Appearance211")
        Appearance211.ForceApplyResources = ""
        UltraGridColumn130.CellAppearance = Appearance211
        resources.ApplyResources(Appearance212, "Appearance212")
        Appearance212.ForceApplyResources = ""
        UltraGridColumn130.Header.Appearance = Appearance212
        resources.ApplyResources(UltraGridColumn130.Header, "UltraGridColumn130.Header")
        UltraGridColumn130.Header.VisiblePosition = 0
        UltraGridColumn130.ForceApplyResources = "Header"
        UltraGridColumn131.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance213, "Appearance213")
        Appearance213.ForceApplyResources = ""
        UltraGridColumn131.CellAppearance = Appearance213
        resources.ApplyResources(Appearance214, "Appearance214")
        Appearance214.ForceApplyResources = ""
        UltraGridColumn131.Header.Appearance = Appearance214
        resources.ApplyResources(UltraGridColumn131.Header, "UltraGridColumn131.Header")
        UltraGridColumn131.Header.VisiblePosition = 1
        UltraGridColumn131.ForceApplyResources = "Header"
        UltraGridColumn132.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance215, "Appearance215")
        Appearance215.ForceApplyResources = ""
        UltraGridColumn132.CellAppearance = Appearance215
        resources.ApplyResources(Appearance216, "Appearance216")
        Appearance216.ForceApplyResources = ""
        UltraGridColumn132.Header.Appearance = Appearance216
        resources.ApplyResources(UltraGridColumn132.Header, "UltraGridColumn132.Header")
        UltraGridColumn132.Header.VisiblePosition = 2
        UltraGridColumn132.Width = 310
        UltraGridColumn132.ForceApplyResources = "Header"
        UltraGridColumn133.Header.VisiblePosition = 3
        UltraGridColumn134.Header.VisiblePosition = 4
        UltraGridColumn135.Header.VisiblePosition = 7
        UltraGridColumn136.Header.VisiblePosition = 5
        UltraGridColumn137.Header.VisiblePosition = 6
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn130, UltraGridColumn131, UltraGridColumn132, UltraGridColumn133, UltraGridColumn134, UltraGridColumn135, UltraGridColumn136, UltraGridColumn137})
        UltraGridBand1.Header.Caption = resources.GetString("resource.Caption")
        UltraGridBand1.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        resources.ApplyResources(Appearance217.FontData, "Appearance217.FontData")
        Appearance217.ForceApplyResources = "FontData"
        UltraGridBand1.Override.CardAreaAppearance = Appearance217
        resources.ApplyResources(Appearance218.FontData, "Appearance218.FontData")
        Appearance218.ForceApplyResources = "FontData"
        UltraGridBand1.Override.CellAppearance = Appearance218
        UltraGridBand1.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        resources.ApplyResources(Appearance219.FontData, "Appearance219.FontData")
        Appearance219.ForceApplyResources = "FontData"
        UltraGridBand1.Override.HeaderAppearance = Appearance219
        UltraGridBand1.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[True]
        UltraGridBand1.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
        UltraGridBand1.Override.SummaryDisplayArea = Infragistics.Win.UltraWinGrid.SummaryDisplayAreas.Bottom
        resources.ApplyResources(UltraGridBand1, "UltraGridBand1")
        UltraGridColumn138.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn138.Header, "UltraGridColumn138.Header")
        UltraGridColumn138.Header.VisiblePosition = 0
        UltraGridColumn138.Width = 136
        UltraGridColumn138.ForceApplyResources = "Header"
        UltraGridColumn139.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance220, "Appearance220")
        Appearance220.ForceApplyResources = ""
        UltraGridColumn139.CellAppearance = Appearance220
        resources.ApplyResources(UltraGridColumn139, "UltraGridColumn139")
        resources.ApplyResources(Appearance221, "Appearance221")
        Appearance221.ForceApplyResources = ""
        UltraGridColumn139.Header.Appearance = Appearance221
        resources.ApplyResources(UltraGridColumn139.Header, "UltraGridColumn139.Header")
        UltraGridColumn139.Header.VisiblePosition = 2
        UltraGridColumn139.Width = 121
        UltraGridColumn139.ForceApplyResources = "|Header"
        UltraGridColumn140.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance222, "Appearance222")
        Appearance222.ForceApplyResources = ""
        UltraGridColumn140.CellAppearance = Appearance222
        resources.ApplyResources(UltraGridColumn140, "UltraGridColumn140")
        resources.ApplyResources(Appearance223, "Appearance223")
        Appearance223.ForceApplyResources = ""
        UltraGridColumn140.Header.Appearance = Appearance223
        resources.ApplyResources(UltraGridColumn140.Header, "UltraGridColumn140.Header")
        UltraGridColumn140.Header.VisiblePosition = 1
        UltraGridColumn140.Width = 64
        UltraGridColumn140.ForceApplyResources = "|Header"
        UltraGridColumn141.Header.VisiblePosition = 3
        UltraGridBand2.Columns.AddRange(New Object() {UltraGridColumn138, UltraGridColumn139, UltraGridColumn140, UltraGridColumn141})
        resources.ApplyResources(Appearance224, "Appearance224")
        Appearance224.ForceApplyResources = ""
        UltraGridBand2.Header.Appearance = Appearance224
        UltraGridBand2.Header.Caption = resources.GetString("resource.Caption1")
        UltraGridBand2.HeaderVisible = True
        UltraGridBand2.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        resources.ApplyResources(Appearance225.FontData, "Appearance225.FontData")
        Appearance225.ForceApplyResources = "FontData"
        UltraGridBand2.Override.CellAppearance = Appearance225
        resources.ApplyResources(Appearance226.FontData, "Appearance226.FontData")
        Appearance226.ForceApplyResources = "FontData"
        UltraGridBand2.Override.HeaderAppearance = Appearance226
        UltraGridColumn142.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn142.Header, "UltraGridColumn142.Header")
        UltraGridColumn142.Header.VisiblePosition = 0
        UltraGridColumn142.Width = 162
        UltraGridColumn142.ForceApplyResources = "Header"
        UltraGridColumn143.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn143.Header, "UltraGridColumn143.Header")
        UltraGridColumn143.Header.VisiblePosition = 4
        UltraGridColumn143.ForceApplyResources = "Header"
        UltraGridColumn144.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn144.Header, "UltraGridColumn144.Header")
        UltraGridColumn144.Header.VisiblePosition = 5
        UltraGridColumn144.Width = 110
        UltraGridColumn144.ForceApplyResources = "Header"
        UltraGridColumn145.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn145.Header, "UltraGridColumn145.Header")
        UltraGridColumn145.Header.VisiblePosition = 6
        UltraGridColumn145.Width = 84
        UltraGridColumn145.ForceApplyResources = "Header"
        UltraGridColumn146.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance227, "Appearance227")
        Appearance227.ForceApplyResources = ""
        UltraGridColumn146.CellAppearance = Appearance227
        resources.ApplyResources(UltraGridColumn146, "UltraGridColumn146")
        resources.ApplyResources(Appearance228, "Appearance228")
        Appearance228.ForceApplyResources = ""
        UltraGridColumn146.Header.Appearance = Appearance228
        resources.ApplyResources(UltraGridColumn146.Header, "UltraGridColumn146.Header")
        UltraGridColumn146.Header.VisiblePosition = 7
        UltraGridColumn146.Width = 123
        UltraGridColumn146.ForceApplyResources = "|Header"
        UltraGridColumn147.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn147.Header, "UltraGridColumn147.Header")
        UltraGridColumn147.Header.VisiblePosition = 1
        UltraGridColumn147.Width = 93
        UltraGridColumn147.ForceApplyResources = "Header"
        UltraGridColumn148.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance229, "Appearance229")
        Appearance229.ForceApplyResources = ""
        UltraGridColumn148.CellAppearance = Appearance229
        resources.ApplyResources(Appearance230, "Appearance230")
        Appearance230.ForceApplyResources = ""
        UltraGridColumn148.Header.Appearance = Appearance230
        resources.ApplyResources(UltraGridColumn148.Header, "UltraGridColumn148.Header")
        UltraGridColumn148.Header.VisiblePosition = 2
        UltraGridColumn148.ForceApplyResources = "Header"
        UltraGridColumn149.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance231, "Appearance231")
        Appearance231.ForceApplyResources = ""
        UltraGridColumn149.CellAppearance = Appearance231
        resources.ApplyResources(Appearance232, "Appearance232")
        Appearance232.ForceApplyResources = ""
        UltraGridColumn149.Header.Appearance = Appearance232
        resources.ApplyResources(UltraGridColumn149.Header, "UltraGridColumn149.Header")
        UltraGridColumn149.Header.VisiblePosition = 3
        UltraGridColumn149.ForceApplyResources = "Header"
        UltraGridColumn150.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance233, "Appearance233")
        Appearance233.ForceApplyResources = ""
        UltraGridColumn150.Header.Appearance = Appearance233
        resources.ApplyResources(UltraGridColumn150.Header, "UltraGridColumn150.Header")
        UltraGridColumn150.Header.VisiblePosition = 9
        UltraGridColumn150.ForceApplyResources = "Header"
        UltraGridColumn151.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance234, "Appearance234")
        Appearance234.ForceApplyResources = ""
        UltraGridColumn151.CellAppearance = Appearance234
        resources.ApplyResources(UltraGridColumn151, "UltraGridColumn151")
        resources.ApplyResources(Appearance235, "Appearance235")
        Appearance235.ForceApplyResources = ""
        UltraGridColumn151.Header.Appearance = Appearance235
        resources.ApplyResources(UltraGridColumn151.Header, "UltraGridColumn151.Header")
        UltraGridColumn151.Header.VisiblePosition = 10
        UltraGridColumn151.Width = 120
        UltraGridColumn151.ForceApplyResources = "|Header"
        UltraGridColumn152.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance236, "Appearance236")
        Appearance236.ForceApplyResources = ""
        UltraGridColumn152.CellAppearance = Appearance236
        resources.ApplyResources(UltraGridColumn152, "UltraGridColumn152")
        resources.ApplyResources(Appearance237, "Appearance237")
        Appearance237.ForceApplyResources = ""
        UltraGridColumn152.Header.Appearance = Appearance237
        resources.ApplyResources(UltraGridColumn152.Header, "UltraGridColumn152.Header")
        UltraGridColumn152.Header.VisiblePosition = 8
        UltraGridColumn152.Width = 136
        UltraGridColumn152.ForceApplyResources = "|Header"
        UltraGridColumn153.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance238, "Appearance238")
        Appearance238.ForceApplyResources = ""
        UltraGridColumn153.CellAppearance = Appearance238
        resources.ApplyResources(Appearance239, "Appearance239")
        Appearance239.ForceApplyResources = ""
        UltraGridColumn153.Header.Appearance = Appearance239
        resources.ApplyResources(UltraGridColumn153.Header, "UltraGridColumn153.Header")
        UltraGridColumn153.Header.VisiblePosition = 11
        UltraGridColumn153.ForceApplyResources = "Header"
        UltraGridColumn154.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance240, "Appearance240")
        Appearance240.ForceApplyResources = ""
        UltraGridColumn154.CellAppearance = Appearance240
        resources.ApplyResources(UltraGridColumn154, "UltraGridColumn154")
        resources.ApplyResources(Appearance241, "Appearance241")
        Appearance241.ForceApplyResources = ""
        UltraGridColumn154.Header.Appearance = Appearance241
        resources.ApplyResources(UltraGridColumn154.Header, "UltraGridColumn154.Header")
        UltraGridColumn154.Header.VisiblePosition = 12
        UltraGridColumn154.Width = 93
        UltraGridColumn154.ForceApplyResources = "|Header"
        UltraGridColumn155.Header.VisiblePosition = 13
        UltraGridColumn156.Header.VisiblePosition = 14
        UltraGridColumn157.Header.VisiblePosition = 15
        UltraGridBand3.Columns.AddRange(New Object() {UltraGridColumn142, UltraGridColumn143, UltraGridColumn144, UltraGridColumn145, UltraGridColumn146, UltraGridColumn147, UltraGridColumn148, UltraGridColumn149, UltraGridColumn150, UltraGridColumn151, UltraGridColumn152, UltraGridColumn153, UltraGridColumn154, UltraGridColumn155, UltraGridColumn156, UltraGridColumn157})
        Appearance242.BackColor = System.Drawing.Color.LightBlue
        resources.ApplyResources(Appearance242, "Appearance242")
        Appearance242.ForceApplyResources = ""
        UltraGridBand3.Header.Appearance = Appearance242
        UltraGridBand3.Header.Caption = resources.GetString("resource.Caption2")
        UltraGridBand3.HeaderVisible = True
        UltraGridBand3.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        resources.ApplyResources(Appearance243.FontData, "Appearance243.FontData")
        Appearance243.ForceApplyResources = "FontData"
        UltraGridBand3.Override.CellAppearance = Appearance243
        resources.ApplyResources(Appearance244.FontData, "Appearance244.FontData")
        Appearance244.ForceApplyResources = "FontData"
        UltraGridBand3.Override.HeaderAppearance = Appearance244
        resources.ApplyResources(Appearance245.FontData, "Appearance245.FontData")
        resources.ApplyResources(Appearance245, "Appearance245")
        Appearance245.ForceApplyResources = "FontData|"
        SummarySettings1.Appearance = Appearance245
        SummarySettings1.DisplayFormat = "{0:#,##0}"
        SummarySettings1.GroupBySummaryValueAppearance = Appearance246
        resources.ApplyResources(Appearance247.FontData, "Appearance247.FontData")
        resources.ApplyResources(Appearance247, "Appearance247")
        Appearance247.ForceApplyResources = "FontData|"
        SummarySettings2.Appearance = Appearance247
        SummarySettings2.DisplayFormat = "{0:#,##0}"
        SummarySettings2.GroupBySummaryValueAppearance = Appearance248
        resources.ApplyResources(Appearance249.FontData, "Appearance249.FontData")
        resources.ApplyResources(Appearance249, "Appearance249")
        Appearance249.ForceApplyResources = "FontData|"
        SummarySettings3.Appearance = Appearance249
        SummarySettings3.DisplayFormat = "{0:#,##0}"
        SummarySettings3.GroupBySummaryValueAppearance = Appearance250
        resources.ApplyResources(Appearance251.FontData, "Appearance251.FontData")
        resources.ApplyResources(Appearance251, "Appearance251")
        Appearance251.ForceApplyResources = "FontData|"
        SummarySettings4.Appearance = Appearance251
        SummarySettings4.DisplayFormat = "{0:#,##0}"
        SummarySettings4.GroupBySummaryValueAppearance = Appearance252
        resources.ApplyResources(Appearance253.FontData, "Appearance253.FontData")
        resources.ApplyResources(Appearance253, "Appearance253")
        Appearance253.ForceApplyResources = "FontData|"
        SummarySettings5.Appearance = Appearance253
        SummarySettings5.DisplayFormat = "{0:#,##0}"
        SummarySettings5.GroupBySummaryValueAppearance = Appearance254
        UltraGridBand3.Summaries.AddRange(New Infragistics.Win.UltraWinGrid.SummarySettings() {SummarySettings1, SummarySettings2, SummarySettings3, SummarySettings4, SummarySettings5})
        UltraGridColumn158.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn158.Header, "UltraGridColumn158.Header")
        UltraGridColumn158.Header.VisiblePosition = 0
        UltraGridColumn158.Width = 62
        UltraGridColumn158.ForceApplyResources = "Header"
        UltraGridColumn159.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn159.Header, "UltraGridColumn159.Header")
        UltraGridColumn159.Header.VisiblePosition = 1
        UltraGridColumn159.Width = 96
        UltraGridColumn159.ForceApplyResources = "Header"
        UltraGridColumn160.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn160.Header, "UltraGridColumn160.Header")
        UltraGridColumn160.Header.VisiblePosition = 2
        UltraGridColumn160.Width = 192
        UltraGridColumn160.ForceApplyResources = "Header"
        UltraGridColumn161.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance255, "Appearance255")
        Appearance255.ForceApplyResources = ""
        UltraGridColumn161.CellAppearance = Appearance255
        resources.ApplyResources(UltraGridColumn161, "UltraGridColumn161")
        resources.ApplyResources(Appearance256, "Appearance256")
        Appearance256.ForceApplyResources = ""
        UltraGridColumn161.Header.Appearance = Appearance256
        resources.ApplyResources(UltraGridColumn161.Header, "UltraGridColumn161.Header")
        UltraGridColumn161.Header.VisiblePosition = 3
        UltraGridColumn161.Width = 85
        UltraGridColumn161.ForceApplyResources = "|Header"
        UltraGridColumn162.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance257, "Appearance257")
        Appearance257.ForceApplyResources = ""
        UltraGridColumn162.CellAppearance = Appearance257
        resources.ApplyResources(UltraGridColumn162, "UltraGridColumn162")
        resources.ApplyResources(Appearance258, "Appearance258")
        Appearance258.ForceApplyResources = ""
        UltraGridColumn162.Header.Appearance = Appearance258
        resources.ApplyResources(UltraGridColumn162.Header, "UltraGridColumn162.Header")
        UltraGridColumn162.Header.VisiblePosition = 4
        UltraGridColumn162.Width = 99
        UltraGridColumn162.ForceApplyResources = "|Header"
        UltraGridColumn163.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance259, "Appearance259")
        Appearance259.ForceApplyResources = ""
        UltraGridColumn163.CellAppearance = Appearance259
        resources.ApplyResources(UltraGridColumn163, "UltraGridColumn163")
        resources.ApplyResources(Appearance260, "Appearance260")
        Appearance260.ForceApplyResources = ""
        UltraGridColumn163.Header.Appearance = Appearance260
        resources.ApplyResources(UltraGridColumn163.Header, "UltraGridColumn163.Header")
        UltraGridColumn163.Header.VisiblePosition = 6
        UltraGridColumn163.Width = 82
        UltraGridColumn163.ForceApplyResources = "|Header"
        UltraGridColumn164.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance261, "Appearance261")
        Appearance261.ForceApplyResources = ""
        UltraGridColumn164.CellAppearance = Appearance261
        resources.ApplyResources(UltraGridColumn164, "UltraGridColumn164")
        resources.ApplyResources(Appearance262, "Appearance262")
        Appearance262.ForceApplyResources = ""
        UltraGridColumn164.Header.Appearance = Appearance262
        resources.ApplyResources(UltraGridColumn164.Header, "UltraGridColumn164.Header")
        UltraGridColumn164.Header.VisiblePosition = 7
        UltraGridColumn164.ForceApplyResources = "|Header"
        UltraGridColumn165.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance263, "Appearance263")
        Appearance263.ForceApplyResources = ""
        UltraGridColumn165.CellAppearance = Appearance263
        resources.ApplyResources(UltraGridColumn165, "UltraGridColumn165")
        resources.ApplyResources(Appearance264, "Appearance264")
        Appearance264.ForceApplyResources = ""
        UltraGridColumn165.Header.Appearance = Appearance264
        resources.ApplyResources(UltraGridColumn165.Header, "UltraGridColumn165.Header")
        UltraGridColumn165.Header.VisiblePosition = 8
        UltraGridColumn165.Width = 126
        UltraGridColumn165.ForceApplyResources = "|Header"
        UltraGridColumn166.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance265, "Appearance265")
        Appearance265.ForceApplyResources = ""
        UltraGridColumn166.CellAppearance = Appearance265
        resources.ApplyResources(UltraGridColumn166, "UltraGridColumn166")
        resources.ApplyResources(Appearance266, "Appearance266")
        Appearance266.ForceApplyResources = ""
        UltraGridColumn166.Header.Appearance = Appearance266
        resources.ApplyResources(UltraGridColumn166.Header, "UltraGridColumn166.Header")
        UltraGridColumn166.Header.VisiblePosition = 10
        UltraGridColumn166.Width = 75
        UltraGridColumn166.ForceApplyResources = "|Header"
        UltraGridColumn167.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance267, "Appearance267")
        Appearance267.ForceApplyResources = ""
        UltraGridColumn167.CellAppearance = Appearance267
        resources.ApplyResources(UltraGridColumn167, "UltraGridColumn167")
        resources.ApplyResources(Appearance268, "Appearance268")
        Appearance268.ForceApplyResources = ""
        UltraGridColumn167.Header.Appearance = Appearance268
        resources.ApplyResources(UltraGridColumn167.Header, "UltraGridColumn167.Header")
        UltraGridColumn167.Header.VisiblePosition = 9
        UltraGridColumn167.Width = 82
        UltraGridColumn167.ForceApplyResources = "|Header"
        UltraGridColumn168.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance269, "Appearance269")
        Appearance269.ForceApplyResources = ""
        UltraGridColumn168.CellAppearance = Appearance269
        resources.ApplyResources(UltraGridColumn168, "UltraGridColumn168")
        resources.ApplyResources(Appearance270, "Appearance270")
        Appearance270.ForceApplyResources = ""
        UltraGridColumn168.Header.Appearance = Appearance270
        resources.ApplyResources(UltraGridColumn168.Header, "UltraGridColumn168.Header")
        UltraGridColumn168.Header.VisiblePosition = 11
        UltraGridColumn168.Width = 102
        UltraGridColumn168.ForceApplyResources = "|Header"
        UltraGridColumn169.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance271, "Appearance271")
        Appearance271.ForceApplyResources = ""
        UltraGridColumn169.CellAppearance = Appearance271
        resources.ApplyResources(UltraGridColumn169, "UltraGridColumn169")
        resources.ApplyResources(Appearance272, "Appearance272")
        Appearance272.ForceApplyResources = ""
        UltraGridColumn169.Header.Appearance = Appearance272
        resources.ApplyResources(UltraGridColumn169.Header, "UltraGridColumn169.Header")
        UltraGridColumn169.Header.VisiblePosition = 12
        UltraGridColumn169.Width = 72
        UltraGridColumn169.ForceApplyResources = "|Header"
        resources.ApplyResources(Appearance273, "Appearance273")
        Appearance273.ForceApplyResources = ""
        UltraGridColumn170.CellAppearance = Appearance273
        UltraGridColumn170.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.EditAndSelectText
        resources.ApplyResources(UltraGridColumn170, "UltraGridColumn170")
        resources.ApplyResources(Appearance274, "Appearance274")
        Appearance274.ForceApplyResources = ""
        UltraGridColumn170.Header.Appearance = Appearance274
        resources.ApplyResources(UltraGridColumn170.Header, "UltraGridColumn170.Header")
        UltraGridColumn170.Header.VisiblePosition = 13
        UltraGridColumn170.Width = 74
        UltraGridColumn170.ForceApplyResources = "|Header"
        UltraGridColumn171.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn171.Header, "UltraGridColumn171.Header")
        UltraGridColumn171.Header.VisiblePosition = 5
        UltraGridColumn171.Hidden = True
        UltraGridColumn171.Width = 117
        UltraGridColumn171.ForceApplyResources = "Header"
        UltraGridColumn172.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn172.Header, "UltraGridColumn172.Header")
        UltraGridColumn172.Header.VisiblePosition = 22
        UltraGridColumn172.Width = 83
        UltraGridColumn172.ForceApplyResources = "Header"
        UltraGridColumn173.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance275.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(170, Byte), Integer))
        resources.ApplyResources(Appearance275, "Appearance275")
        Appearance275.ForceApplyResources = ""
        UltraGridColumn173.CellAppearance = Appearance275
        resources.ApplyResources(UltraGridColumn173, "UltraGridColumn173")
        resources.ApplyResources(Appearance276, "Appearance276")
        Appearance276.ForceApplyResources = ""
        UltraGridColumn173.Header.Appearance = Appearance276
        resources.ApplyResources(UltraGridColumn173.Header, "UltraGridColumn173.Header")
        UltraGridColumn173.Header.VisiblePosition = 14
        UltraGridColumn173.Width = 93
        UltraGridColumn173.ForceApplyResources = "|Header"
        UltraGridColumn174.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance277.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(170, Byte), Integer))
        resources.ApplyResources(Appearance277, "Appearance277")
        Appearance277.ForceApplyResources = ""
        UltraGridColumn174.CellAppearance = Appearance277
        resources.ApplyResources(UltraGridColumn174, "UltraGridColumn174")
        resources.ApplyResources(Appearance278, "Appearance278")
        Appearance278.ForceApplyResources = ""
        UltraGridColumn174.Header.Appearance = Appearance278
        resources.ApplyResources(UltraGridColumn174.Header, "UltraGridColumn174.Header")
        UltraGridColumn174.Header.VisiblePosition = 15
        UltraGridColumn174.Width = 74
        UltraGridColumn174.ForceApplyResources = "|Header"
        UltraGridColumn175.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance279, "Appearance279")
        Appearance279.ForceApplyResources = ""
        UltraGridColumn175.CellAppearance = Appearance279
        resources.ApplyResources(UltraGridColumn175, "UltraGridColumn175")
        resources.ApplyResources(Appearance280, "Appearance280")
        Appearance280.ForceApplyResources = ""
        UltraGridColumn175.Header.Appearance = Appearance280
        resources.ApplyResources(UltraGridColumn175.Header, "UltraGridColumn175.Header")
        UltraGridColumn175.Header.VisiblePosition = 23
        UltraGridColumn175.Width = 94
        UltraGridColumn175.ForceApplyResources = "|Header"
        UltraGridColumn176.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance281.BackColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        resources.ApplyResources(Appearance281, "Appearance281")
        Appearance281.ForceApplyResources = ""
        UltraGridColumn176.CellAppearance = Appearance281
        resources.ApplyResources(Appearance282, "Appearance282")
        Appearance282.ForceApplyResources = ""
        UltraGridColumn176.Header.Appearance = Appearance282
        resources.ApplyResources(UltraGridColumn176.Header, "UltraGridColumn176.Header")
        UltraGridColumn176.Header.VisiblePosition = 16
        UltraGridColumn176.Width = 66
        UltraGridColumn176.ForceApplyResources = "Header"
        UltraGridColumn177.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance283.BackColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        resources.ApplyResources(Appearance283, "Appearance283")
        Appearance283.ForceApplyResources = ""
        UltraGridColumn177.CellAppearance = Appearance283
        resources.ApplyResources(Appearance284, "Appearance284")
        Appearance284.ForceApplyResources = ""
        UltraGridColumn177.Header.Appearance = Appearance284
        resources.ApplyResources(UltraGridColumn177.Header, "UltraGridColumn177.Header")
        UltraGridColumn177.Header.VisiblePosition = 17
        UltraGridColumn177.Width = 85
        UltraGridColumn177.ForceApplyResources = "Header"
        UltraGridColumn178.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance285.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(255, Byte), Integer))
        resources.ApplyResources(Appearance285, "Appearance285")
        Appearance285.ForceApplyResources = ""
        UltraGridColumn178.CellAppearance = Appearance285
        resources.ApplyResources(Appearance286, "Appearance286")
        Appearance286.ForceApplyResources = ""
        UltraGridColumn178.Header.Appearance = Appearance286
        resources.ApplyResources(UltraGridColumn178.Header, "UltraGridColumn178.Header")
        UltraGridColumn178.Header.VisiblePosition = 18
        UltraGridColumn178.Width = 91
        UltraGridColumn178.ForceApplyResources = "Header"
        UltraGridColumn179.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance287.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(255, Byte), Integer))
        resources.ApplyResources(Appearance287, "Appearance287")
        Appearance287.ForceApplyResources = ""
        UltraGridColumn179.CellAppearance = Appearance287
        resources.ApplyResources(Appearance288, "Appearance288")
        Appearance288.ForceApplyResources = ""
        UltraGridColumn179.Header.Appearance = Appearance288
        resources.ApplyResources(UltraGridColumn179.Header, "UltraGridColumn179.Header")
        UltraGridColumn179.Header.VisiblePosition = 19
        UltraGridColumn179.Width = 93
        UltraGridColumn179.ForceApplyResources = "Header"
        UltraGridColumn180.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance289.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        resources.ApplyResources(Appearance289, "Appearance289")
        Appearance289.ForceApplyResources = ""
        UltraGridColumn180.CellAppearance = Appearance289
        resources.ApplyResources(Appearance290, "Appearance290")
        Appearance290.ForceApplyResources = ""
        UltraGridColumn180.Header.Appearance = Appearance290
        resources.ApplyResources(UltraGridColumn180.Header, "UltraGridColumn180.Header")
        UltraGridColumn180.Header.VisiblePosition = 20
        UltraGridColumn180.Width = 54
        UltraGridColumn180.ForceApplyResources = "Header"
        UltraGridColumn181.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance291.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        resources.ApplyResources(Appearance291, "Appearance291")
        Appearance291.ForceApplyResources = ""
        UltraGridColumn181.CellAppearance = Appearance291
        resources.ApplyResources(Appearance292, "Appearance292")
        Appearance292.ForceApplyResources = ""
        UltraGridColumn181.Header.Appearance = Appearance292
        resources.ApplyResources(UltraGridColumn181.Header, "UltraGridColumn181.Header")
        UltraGridColumn181.Header.VisiblePosition = 21
        UltraGridColumn181.Width = 76
        UltraGridColumn181.ForceApplyResources = "Header"
        UltraGridBand4.Columns.AddRange(New Object() {UltraGridColumn158, UltraGridColumn159, UltraGridColumn160, UltraGridColumn161, UltraGridColumn162, UltraGridColumn163, UltraGridColumn164, UltraGridColumn165, UltraGridColumn166, UltraGridColumn167, UltraGridColumn168, UltraGridColumn169, UltraGridColumn170, UltraGridColumn171, UltraGridColumn172, UltraGridColumn173, UltraGridColumn174, UltraGridColumn175, UltraGridColumn176, UltraGridColumn177, UltraGridColumn178, UltraGridColumn179, UltraGridColumn180, UltraGridColumn181})
        Appearance293.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(170, Byte), Integer))
        resources.ApplyResources(Appearance293, "Appearance293")
        Appearance293.ForceApplyResources = ""
        UltraGridBand4.Header.Appearance = Appearance293
        UltraGridBand4.Header.Caption = resources.GetString("resource.Caption3")
        UltraGridBand4.HeaderVisible = True
        UltraGridBand4.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        resources.ApplyResources(Appearance294.FontData, "Appearance294.FontData")
        Appearance294.ForceApplyResources = "FontData"
        UltraGridBand4.Override.CellAppearance = Appearance294
        resources.ApplyResources(Appearance295.FontData, "Appearance295.FontData")
        Appearance295.ForceApplyResources = "FontData"
        UltraGridBand4.Override.HeaderAppearance = Appearance295
        resources.ApplyResources(Appearance296.FontData, "Appearance296.FontData")
        resources.ApplyResources(Appearance296, "Appearance296")
        Appearance296.ForceApplyResources = "FontData|"
        SummarySettings6.Appearance = Appearance296
        SummarySettings6.DisplayFormat = "{0:#,##0}"
        SummarySettings6.GroupBySummaryValueAppearance = Appearance297
        resources.ApplyResources(Appearance298.FontData, "Appearance298.FontData")
        resources.ApplyResources(Appearance298, "Appearance298")
        Appearance298.ForceApplyResources = "FontData|"
        SummarySettings7.Appearance = Appearance298
        SummarySettings7.DisplayFormat = "{0:#,##0}"
        SummarySettings7.GroupBySummaryValueAppearance = Appearance299
        resources.ApplyResources(Appearance300.FontData, "Appearance300.FontData")
        resources.ApplyResources(Appearance300, "Appearance300")
        Appearance300.ForceApplyResources = "FontData|"
        SummarySettings8.Appearance = Appearance300
        SummarySettings8.DisplayFormat = "{0:#,##0}"
        SummarySettings8.GroupBySummaryValueAppearance = Appearance301
        resources.ApplyResources(Appearance302.FontData, "Appearance302.FontData")
        resources.ApplyResources(Appearance302, "Appearance302")
        Appearance302.ForceApplyResources = "FontData|"
        SummarySettings9.Appearance = Appearance302
        SummarySettings9.DisplayFormat = "{0:#,##0}"
        SummarySettings9.GroupBySummaryValueAppearance = Appearance303
        resources.ApplyResources(Appearance304.FontData, "Appearance304.FontData")
        resources.ApplyResources(Appearance304, "Appearance304")
        Appearance304.ForceApplyResources = "FontData|"
        SummarySettings10.Appearance = Appearance304
        SummarySettings10.DisplayFormat = "{0:#,##0}"
        SummarySettings10.GroupBySummaryValueAppearance = Appearance305
        resources.ApplyResources(Appearance306.FontData, "Appearance306.FontData")
        resources.ApplyResources(Appearance306, "Appearance306")
        Appearance306.ForceApplyResources = "FontData|"
        SummarySettings11.Appearance = Appearance306
        SummarySettings11.DisplayFormat = "{0:#,##0}"
        SummarySettings11.GroupBySummaryValueAppearance = Appearance307
        resources.ApplyResources(Appearance308.FontData, "Appearance308.FontData")
        resources.ApplyResources(Appearance308, "Appearance308")
        Appearance308.ForceApplyResources = "FontData|"
        SummarySettings12.Appearance = Appearance308
        SummarySettings12.DisplayFormat = "{0:#,##0}"
        SummarySettings12.GroupBySummaryValueAppearance = Appearance309
        UltraGridBand4.Summaries.AddRange(New Infragistics.Win.UltraWinGrid.SummarySettings() {SummarySettings6, SummarySettings7, SummarySettings8, SummarySettings9, SummarySettings10, SummarySettings11, SummarySettings12})
        UltraGridColumn182.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn182.Header, "UltraGridColumn182.Header")
        UltraGridColumn182.Header.VisiblePosition = 0
        UltraGridColumn182.Width = 136
        UltraGridColumn182.ForceApplyResources = "Header"
        UltraGridColumn183.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn183.Header, "UltraGridColumn183.Header")
        UltraGridColumn183.Header.VisiblePosition = 1
        UltraGridColumn183.Width = 117
        UltraGridColumn183.ForceApplyResources = "Header"
        UltraGridColumn184.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn184.Header, "UltraGridColumn184.Header")
        UltraGridColumn184.Header.VisiblePosition = 2
        UltraGridColumn184.Width = 117
        UltraGridColumn184.ForceApplyResources = "Header"
        UltraGridColumn185.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance310, "Appearance310")
        Appearance310.ForceApplyResources = ""
        UltraGridColumn185.CellAppearance = Appearance310
        resources.ApplyResources(Appearance311, "Appearance311")
        Appearance311.ForceApplyResources = ""
        UltraGridColumn185.Header.Appearance = Appearance311
        resources.ApplyResources(UltraGridColumn185.Header, "UltraGridColumn185.Header")
        UltraGridColumn185.Header.VisiblePosition = 3
        UltraGridColumn185.Width = 117
        UltraGridColumn185.ForceApplyResources = "Header"
        UltraGridColumn186.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance312, "Appearance312")
        Appearance312.ForceApplyResources = ""
        UltraGridColumn186.CellAppearance = Appearance312
        resources.ApplyResources(UltraGridColumn186, "UltraGridColumn186")
        resources.ApplyResources(Appearance313, "Appearance313")
        Appearance313.ForceApplyResources = ""
        UltraGridColumn186.Header.Appearance = Appearance313
        resources.ApplyResources(UltraGridColumn186.Header, "UltraGridColumn186.Header")
        UltraGridColumn186.Header.VisiblePosition = 4
        UltraGridColumn186.Width = 117
        UltraGridColumn186.ForceApplyResources = "|Header"
        UltraGridColumn187.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn187.Header, "UltraGridColumn187.Header")
        UltraGridColumn187.Header.VisiblePosition = 5
        UltraGridColumn187.Width = 118
        UltraGridColumn187.ForceApplyResources = "Header"
        UltraGridColumn188.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance314, "Appearance314")
        Appearance314.ForceApplyResources = ""
        UltraGridColumn188.CellAppearance = Appearance314
        resources.ApplyResources(Appearance315, "Appearance315")
        Appearance315.ForceApplyResources = ""
        UltraGridColumn188.Header.Appearance = Appearance315
        resources.ApplyResources(UltraGridColumn188.Header, "UltraGridColumn188.Header")
        UltraGridColumn188.Header.VisiblePosition = 6
        UltraGridColumn188.ForceApplyResources = "Header"
        UltraGridColumn189.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance316, "Appearance316")
        Appearance316.ForceApplyResources = ""
        UltraGridColumn189.CellAppearance = Appearance316
        resources.ApplyResources(Appearance317, "Appearance317")
        Appearance317.ForceApplyResources = ""
        UltraGridColumn189.Header.Appearance = Appearance317
        resources.ApplyResources(UltraGridColumn189.Header, "UltraGridColumn189.Header")
        UltraGridColumn189.Header.VisiblePosition = 9
        UltraGridColumn189.Width = 102
        UltraGridColumn189.ForceApplyResources = "Header"
        UltraGridColumn190.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance318, "Appearance318")
        Appearance318.ForceApplyResources = ""
        UltraGridColumn190.CellAppearance = Appearance318
        resources.ApplyResources(UltraGridColumn190, "UltraGridColumn190")
        resources.ApplyResources(Appearance319, "Appearance319")
        Appearance319.ForceApplyResources = ""
        UltraGridColumn190.Header.Appearance = Appearance319
        resources.ApplyResources(UltraGridColumn190.Header, "UltraGridColumn190.Header")
        UltraGridColumn190.Header.VisiblePosition = 7
        UltraGridColumn190.Width = 91
        UltraGridColumn190.ForceApplyResources = "|Header"
        UltraGridColumn191.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance320, "Appearance320")
        Appearance320.ForceApplyResources = ""
        UltraGridColumn191.CellAppearance = Appearance320
        resources.ApplyResources(UltraGridColumn191, "UltraGridColumn191")
        resources.ApplyResources(Appearance321, "Appearance321")
        Appearance321.ForceApplyResources = ""
        UltraGridColumn191.Header.Appearance = Appearance321
        resources.ApplyResources(UltraGridColumn191.Header, "UltraGridColumn191.Header")
        UltraGridColumn191.Header.VisiblePosition = 8
        UltraGridColumn191.Width = 96
        UltraGridColumn191.ForceApplyResources = "|Header"
        UltraGridColumn192.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance322, "Appearance322")
        Appearance322.ForceApplyResources = ""
        UltraGridColumn192.Header.Appearance = Appearance322
        resources.ApplyResources(UltraGridColumn192.Header, "UltraGridColumn192.Header")
        UltraGridColumn192.Header.VisiblePosition = 11
        UltraGridColumn192.ForceApplyResources = "Header"
        UltraGridColumn193.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance323, "Appearance323")
        Appearance323.ForceApplyResources = ""
        UltraGridColumn193.CellAppearance = Appearance323
        resources.ApplyResources(Appearance324, "Appearance324")
        Appearance324.ForceApplyResources = ""
        UltraGridColumn193.Header.Appearance = Appearance324
        resources.ApplyResources(UltraGridColumn193.Header, "UltraGridColumn193.Header")
        UltraGridColumn193.Header.VisiblePosition = 10
        UltraGridColumn193.ForceApplyResources = "Header"
        UltraGridBand5.Columns.AddRange(New Object() {UltraGridColumn182, UltraGridColumn183, UltraGridColumn184, UltraGridColumn185, UltraGridColumn186, UltraGridColumn187, UltraGridColumn188, UltraGridColumn189, UltraGridColumn190, UltraGridColumn191, UltraGridColumn192, UltraGridColumn193})
        Appearance325.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(170, Byte), Integer))
        resources.ApplyResources(Appearance325, "Appearance325")
        Appearance325.ForceApplyResources = ""
        UltraGridBand5.Header.Appearance = Appearance325
        UltraGridBand5.Header.Caption = resources.GetString("resource.Caption4")
        UltraGridBand5.HeaderVisible = True
        resources.ApplyResources(Appearance326.FontData, "Appearance326.FontData")
        Appearance326.ForceApplyResources = "FontData"
        UltraGridBand5.Override.CellAppearance = Appearance326
        resources.ApplyResources(Appearance327.FontData, "Appearance327.FontData")
        Appearance327.ForceApplyResources = "FontData"
        UltraGridBand5.Override.HeaderAppearance = Appearance327
        UltraGridColumn194.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn194.Header, "UltraGridColumn194.Header")
        UltraGridColumn194.Header.VisiblePosition = 0
        UltraGridColumn194.Width = 71
        UltraGridColumn194.ForceApplyResources = "Header"
        UltraGridColumn195.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn195.Header, "UltraGridColumn195.Header")
        UltraGridColumn195.Header.VisiblePosition = 1
        UltraGridColumn195.Width = 105
        UltraGridColumn195.ForceApplyResources = "Header"
        UltraGridColumn196.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn196.Header, "UltraGridColumn196.Header")
        UltraGridColumn196.Header.VisiblePosition = 2
        UltraGridColumn196.Width = 236
        UltraGridColumn196.ForceApplyResources = "Header"
        UltraGridColumn197.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance328, "Appearance328")
        Appearance328.ForceApplyResources = ""
        UltraGridColumn197.CellAppearance = Appearance328
        resources.ApplyResources(UltraGridColumn197, "UltraGridColumn197")
        resources.ApplyResources(Appearance329, "Appearance329")
        Appearance329.ForceApplyResources = ""
        UltraGridColumn197.Header.Appearance = Appearance329
        resources.ApplyResources(UltraGridColumn197.Header, "UltraGridColumn197.Header")
        UltraGridColumn197.Header.VisiblePosition = 3
        UltraGridColumn197.ForceApplyResources = "|Header"
        UltraGridColumn198.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance330, "Appearance330")
        Appearance330.ForceApplyResources = ""
        UltraGridColumn198.CellAppearance = Appearance330
        resources.ApplyResources(UltraGridColumn198, "UltraGridColumn198")
        resources.ApplyResources(Appearance331, "Appearance331")
        Appearance331.ForceApplyResources = ""
        UltraGridColumn198.Header.Appearance = Appearance331
        resources.ApplyResources(UltraGridColumn198.Header, "UltraGridColumn198.Header")
        UltraGridColumn198.Header.VisiblePosition = 4
        UltraGridColumn198.ForceApplyResources = "|Header"
        UltraGridColumn199.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance332, "Appearance332")
        Appearance332.ForceApplyResources = ""
        UltraGridColumn199.CellAppearance = Appearance332
        resources.ApplyResources(UltraGridColumn199, "UltraGridColumn199")
        resources.ApplyResources(Appearance333, "Appearance333")
        Appearance333.ForceApplyResources = ""
        UltraGridColumn199.Header.Appearance = Appearance333
        resources.ApplyResources(UltraGridColumn199.Header, "UltraGridColumn199.Header")
        UltraGridColumn199.Header.VisiblePosition = 5
        UltraGridColumn199.Width = 57
        UltraGridColumn199.ForceApplyResources = "|Header"
        UltraGridColumn200.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance334, "Appearance334")
        Appearance334.ForceApplyResources = ""
        UltraGridColumn200.CellAppearance = Appearance334
        resources.ApplyResources(UltraGridColumn200, "UltraGridColumn200")
        resources.ApplyResources(Appearance335, "Appearance335")
        Appearance335.ForceApplyResources = ""
        UltraGridColumn200.Header.Appearance = Appearance335
        resources.ApplyResources(UltraGridColumn200.Header, "UltraGridColumn200.Header")
        UltraGridColumn200.Header.VisiblePosition = 6
        UltraGridColumn200.Width = 91
        UltraGridColumn200.ForceApplyResources = "|Header"
        UltraGridColumn201.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance336, "Appearance336")
        Appearance336.ForceApplyResources = ""
        UltraGridColumn201.CellAppearance = Appearance336
        resources.ApplyResources(UltraGridColumn201, "UltraGridColumn201")
        resources.ApplyResources(Appearance337, "Appearance337")
        Appearance337.ForceApplyResources = ""
        UltraGridColumn201.Header.Appearance = Appearance337
        resources.ApplyResources(UltraGridColumn201.Header, "UltraGridColumn201.Header")
        UltraGridColumn201.Header.VisiblePosition = 7
        UltraGridColumn201.ForceApplyResources = "|Header"
        UltraGridColumn202.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance338, "Appearance338")
        Appearance338.ForceApplyResources = ""
        UltraGridColumn202.CellAppearance = Appearance338
        resources.ApplyResources(UltraGridColumn202, "UltraGridColumn202")
        resources.ApplyResources(Appearance339, "Appearance339")
        Appearance339.ForceApplyResources = ""
        UltraGridColumn202.Header.Appearance = Appearance339
        resources.ApplyResources(UltraGridColumn202.Header, "UltraGridColumn202.Header")
        UltraGridColumn202.Header.VisiblePosition = 8
        UltraGridColumn202.ForceApplyResources = "|Header"
        UltraGridColumn203.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance340, "Appearance340")
        Appearance340.ForceApplyResources = ""
        UltraGridColumn203.CellAppearance = Appearance340
        resources.ApplyResources(UltraGridColumn203, "UltraGridColumn203")
        resources.ApplyResources(Appearance341, "Appearance341")
        Appearance341.ForceApplyResources = ""
        UltraGridColumn203.Header.Appearance = Appearance341
        resources.ApplyResources(UltraGridColumn203.Header, "UltraGridColumn203.Header")
        UltraGridColumn203.Header.VisiblePosition = 9
        UltraGridColumn203.ForceApplyResources = "|Header"
        UltraGridColumn204.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance342, "Appearance342")
        Appearance342.ForceApplyResources = ""
        UltraGridColumn204.CellAppearance = Appearance342
        resources.ApplyResources(UltraGridColumn204, "UltraGridColumn204")
        resources.ApplyResources(Appearance343, "Appearance343")
        Appearance343.ForceApplyResources = ""
        UltraGridColumn204.Header.Appearance = Appearance343
        resources.ApplyResources(UltraGridColumn204.Header, "UltraGridColumn204.Header")
        UltraGridColumn204.Header.VisiblePosition = 10
        UltraGridColumn204.ForceApplyResources = "|Header"
        UltraGridColumn205.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance344, "Appearance344")
        Appearance344.ForceApplyResources = ""
        UltraGridColumn205.CellAppearance = Appearance344
        resources.ApplyResources(UltraGridColumn205, "UltraGridColumn205")
        resources.ApplyResources(Appearance345, "Appearance345")
        Appearance345.ForceApplyResources = ""
        UltraGridColumn205.Header.Appearance = Appearance345
        resources.ApplyResources(UltraGridColumn205.Header, "UltraGridColumn205.Header")
        UltraGridColumn205.Header.VisiblePosition = 11
        UltraGridColumn205.Width = 86
        UltraGridColumn205.ForceApplyResources = "|Header"
        UltraGridColumn206.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance346, "Appearance346")
        Appearance346.ForceApplyResources = ""
        UltraGridColumn206.CellAppearance = Appearance346
        resources.ApplyResources(UltraGridColumn206, "UltraGridColumn206")
        resources.ApplyResources(Appearance347, "Appearance347")
        Appearance347.ForceApplyResources = ""
        UltraGridColumn206.Header.Appearance = Appearance347
        resources.ApplyResources(UltraGridColumn206.Header, "UltraGridColumn206.Header")
        UltraGridColumn206.Header.VisiblePosition = 12
        UltraGridColumn206.ForceApplyResources = "|Header"
        UltraGridBand6.Columns.AddRange(New Object() {UltraGridColumn194, UltraGridColumn195, UltraGridColumn196, UltraGridColumn197, UltraGridColumn198, UltraGridColumn199, UltraGridColumn200, UltraGridColumn201, UltraGridColumn202, UltraGridColumn203, UltraGridColumn204, UltraGridColumn205, UltraGridColumn206})
        Appearance348.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(170, Byte), Integer))
        resources.ApplyResources(Appearance348, "Appearance348")
        Appearance348.ForceApplyResources = ""
        UltraGridBand6.Header.Appearance = Appearance348
        UltraGridBand6.Header.Caption = resources.GetString("resource.Caption5")
        UltraGridBand6.HeaderVisible = True
        UltraGridBand6.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        resources.ApplyResources(Appearance349.FontData, "Appearance349.FontData")
        Appearance349.ForceApplyResources = "FontData"
        UltraGridBand6.Override.CellAppearance = Appearance349
        resources.ApplyResources(Appearance350.FontData, "Appearance350.FontData")
        Appearance350.ForceApplyResources = "FontData"
        UltraGridBand6.Override.HeaderAppearance = Appearance350
        UltraGridColumn207.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn207.Header, "UltraGridColumn207.Header")
        UltraGridColumn207.Header.VisiblePosition = 0
        UltraGridColumn207.RowLayoutColumnInfo.OriginX = 0
        UltraGridColumn207.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn207.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(131, 0)
        UltraGridColumn207.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn207.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn207.ForceApplyResources = "Header"
        UltraGridColumn208.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance351, "Appearance351")
        Appearance351.ForceApplyResources = ""
        UltraGridColumn208.CellAppearance = Appearance351
        resources.ApplyResources(UltraGridColumn208, "UltraGridColumn208")
        resources.ApplyResources(Appearance352, "Appearance352")
        Appearance352.ForceApplyResources = ""
        UltraGridColumn208.Header.Appearance = Appearance352
        resources.ApplyResources(UltraGridColumn208.Header, "UltraGridColumn208.Header")
        UltraGridColumn208.Header.VisiblePosition = 1
        UltraGridColumn208.RowLayoutColumnInfo.OriginX = 2
        UltraGridColumn208.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn208.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(118, 0)
        UltraGridColumn208.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn208.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn208.ForceApplyResources = "|Header"
        UltraGridColumn209.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance353, "Appearance353")
        Appearance353.ForceApplyResources = ""
        UltraGridColumn209.CellAppearance = Appearance353
        resources.ApplyResources(UltraGridColumn209, "UltraGridColumn209")
        resources.ApplyResources(Appearance354, "Appearance354")
        Appearance354.ForceApplyResources = ""
        UltraGridColumn209.Header.Appearance = Appearance354
        resources.ApplyResources(UltraGridColumn209.Header, "UltraGridColumn209.Header")
        UltraGridColumn209.Header.VisiblePosition = 2
        UltraGridColumn209.RowLayoutColumnInfo.OriginX = 4
        UltraGridColumn209.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn209.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(81, 0)
        UltraGridColumn209.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn209.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn209.ForceApplyResources = "|Header"
        UltraGridColumn210.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance355, "Appearance355")
        Appearance355.ForceApplyResources = ""
        UltraGridColumn210.Header.Appearance = Appearance355
        resources.ApplyResources(UltraGridColumn210.Header, "UltraGridColumn210.Header")
        UltraGridColumn210.Header.VisiblePosition = 3
        UltraGridColumn210.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(67, 0)
        UltraGridColumn210.ForceApplyResources = "Header"
        UltraGridColumn211.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance356, "Appearance356")
        Appearance356.ForceApplyResources = ""
        UltraGridColumn211.CellAppearance = Appearance356
        resources.ApplyResources(UltraGridColumn211, "UltraGridColumn211")
        resources.ApplyResources(Appearance357, "Appearance357")
        Appearance357.ForceApplyResources = ""
        UltraGridColumn211.Header.Appearance = Appearance357
        resources.ApplyResources(UltraGridColumn211.Header, "UltraGridColumn211.Header")
        UltraGridColumn211.Header.VisiblePosition = 4
        UltraGridColumn211.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(109, 0)
        UltraGridColumn211.ForceApplyResources = "|Header"
        UltraGridColumn212.Header.VisiblePosition = 5
        UltraGridColumn213.Header.VisiblePosition = 6
        UltraGridBand7.Columns.AddRange(New Object() {UltraGridColumn207, UltraGridColumn208, UltraGridColumn209, UltraGridColumn210, UltraGridColumn211, UltraGridColumn212, UltraGridColumn213})
        resources.ApplyResources(Appearance358, "Appearance358")
        Appearance358.ForceApplyResources = ""
        UltraGridBand7.Header.Appearance = Appearance358
        UltraGridBand7.Header.Caption = resources.GetString("resource.Caption6")
        UltraGridBand7.HeaderVisible = True
        UltraGridBand7.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        resources.ApplyResources(Appearance359.FontData, "Appearance359.FontData")
        Appearance359.ForceApplyResources = "FontData"
        UltraGridBand7.Override.CellAppearance = Appearance359
        resources.ApplyResources(Appearance360.FontData, "Appearance360.FontData")
        Appearance360.ForceApplyResources = "FontData"
        UltraGridBand7.Override.HeaderAppearance = Appearance360
        UltraGridBand7.RowLayoutStyle = Infragistics.Win.UltraWinGrid.RowLayoutStyle.ColumnLayout
        resources.ApplyResources(UltraGridBand7, "UltraGridBand7")
        UltraGridColumn214.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn214.Header, "UltraGridColumn214.Header")
        UltraGridColumn214.Header.VisiblePosition = 0
        UltraGridColumn214.Width = 142
        UltraGridColumn214.ForceApplyResources = "Header"
        UltraGridColumn215.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn215.Header, "UltraGridColumn215.Header")
        UltraGridColumn215.Header.VisiblePosition = 1
        UltraGridColumn215.Width = 118
        UltraGridColumn215.ForceApplyResources = "Header"
        UltraGridColumn216.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn216.Header, "UltraGridColumn216.Header")
        UltraGridColumn216.Header.VisiblePosition = 2
        UltraGridColumn216.Width = 114
        UltraGridColumn216.ForceApplyResources = "Header"
        UltraGridColumn217.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn217.Header, "UltraGridColumn217.Header")
        UltraGridColumn217.Header.VisiblePosition = 3
        UltraGridColumn217.ForceApplyResources = "Header"
        UltraGridColumn218.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn218.Header, "UltraGridColumn218.Header")
        UltraGridColumn218.Header.VisiblePosition = 4
        UltraGridColumn218.Width = 295
        UltraGridColumn218.ForceApplyResources = "Header"
        UltraGridColumn219.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn219.Header, "UltraGridColumn219.Header")
        UltraGridColumn219.Header.VisiblePosition = 5
        UltraGridColumn219.Width = 105
        UltraGridColumn219.ForceApplyResources = "Header"
        UltraGridColumn220.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance361, "Appearance361")
        Appearance361.ForceApplyResources = ""
        UltraGridColumn220.CellAppearance = Appearance361
        resources.ApplyResources(Appearance362, "Appearance362")
        Appearance362.ForceApplyResources = ""
        UltraGridColumn220.Header.Appearance = Appearance362
        resources.ApplyResources(UltraGridColumn220.Header, "UltraGridColumn220.Header")
        UltraGridColumn220.Header.VisiblePosition = 6
        UltraGridColumn220.Width = 86
        UltraGridColumn220.ForceApplyResources = "Header"
        UltraGridColumn221.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance363, "Appearance363")
        Appearance363.ForceApplyResources = ""
        UltraGridColumn221.CellAppearance = Appearance363
        resources.ApplyResources(Appearance364, "Appearance364")
        Appearance364.ForceApplyResources = ""
        UltraGridColumn221.Header.Appearance = Appearance364
        resources.ApplyResources(UltraGridColumn221.Header, "UltraGridColumn221.Header")
        UltraGridColumn221.Header.VisiblePosition = 10
        UltraGridColumn221.Width = 108
        UltraGridColumn221.ForceApplyResources = "Header"
        UltraGridColumn222.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance365, "Appearance365")
        Appearance365.ForceApplyResources = ""
        UltraGridColumn222.Header.Appearance = Appearance365
        resources.ApplyResources(UltraGridColumn222.Header, "UltraGridColumn222.Header")
        UltraGridColumn222.Header.VisiblePosition = 8
        UltraGridColumn222.ForceApplyResources = "Header"
        UltraGridColumn223.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance366, "Appearance366")
        Appearance366.ForceApplyResources = ""
        UltraGridColumn223.CellAppearance = Appearance366
        resources.ApplyResources(UltraGridColumn223, "UltraGridColumn223")
        resources.ApplyResources(Appearance367, "Appearance367")
        Appearance367.ForceApplyResources = ""
        UltraGridColumn223.Header.Appearance = Appearance367
        resources.ApplyResources(UltraGridColumn223.Header, "UltraGridColumn223.Header")
        UltraGridColumn223.Header.VisiblePosition = 7
        UltraGridColumn223.Width = 89
        UltraGridColumn223.ForceApplyResources = "|Header"
        UltraGridColumn224.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance368, "Appearance368")
        Appearance368.ForceApplyResources = ""
        UltraGridColumn224.CellAppearance = Appearance368
        resources.ApplyResources(UltraGridColumn224, "UltraGridColumn224")
        resources.ApplyResources(Appearance369, "Appearance369")
        Appearance369.ForceApplyResources = ""
        UltraGridColumn224.Header.Appearance = Appearance369
        resources.ApplyResources(UltraGridColumn224.Header, "UltraGridColumn224.Header")
        UltraGridColumn224.Header.VisiblePosition = 9
        UltraGridColumn224.Width = 95
        UltraGridColumn224.ForceApplyResources = "|Header"
        UltraGridBand8.Columns.AddRange(New Object() {UltraGridColumn214, UltraGridColumn215, UltraGridColumn216, UltraGridColumn217, UltraGridColumn218, UltraGridColumn219, UltraGridColumn220, UltraGridColumn221, UltraGridColumn222, UltraGridColumn223, UltraGridColumn224})
        Appearance370.BackColor = System.Drawing.Color.LightBlue
        UltraGridBand8.Header.Appearance = Appearance370
        UltraGridBand8.Header.Caption = resources.GetString("resource.Caption7")
        UltraGridBand8.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        resources.ApplyResources(Appearance371.FontData, "Appearance371.FontData")
        Appearance371.ForceApplyResources = "FontData"
        UltraGridBand8.Override.CellAppearance = Appearance371
        resources.ApplyResources(Appearance372.FontData, "Appearance372.FontData")
        Appearance372.ForceApplyResources = "FontData"
        UltraGridBand8.Override.HeaderAppearance = Appearance372
        resources.ApplyResources(Appearance373, "Appearance373")
        Appearance373.ForceApplyResources = ""
        SummarySettings13.Appearance = Appearance373
        SummarySettings13.DisplayFormat = "{0:#,##0}"
        SummarySettings13.GroupBySummaryValueAppearance = Appearance374
        resources.ApplyResources(Appearance375, "Appearance375")
        Appearance375.ForceApplyResources = ""
        SummarySettings14.Appearance = Appearance375
        SummarySettings14.DisplayFormat = "{0:#,##0.#}"
        SummarySettings14.GroupBySummaryValueAppearance = Appearance376
        resources.ApplyResources(Appearance377, "Appearance377")
        Appearance377.ForceApplyResources = ""
        SummarySettings15.Appearance = Appearance377
        SummarySettings15.DisplayFormat = "{0:#,##0.#}"
        SummarySettings15.GroupBySummaryValueAppearance = Appearance378
        UltraGridBand8.Summaries.AddRange(New Infragistics.Win.UltraWinGrid.SummarySettings() {SummarySettings13, SummarySettings14, SummarySettings15})
        UltraGridColumn225.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn225.Header, "UltraGridColumn225.Header")
        UltraGridColumn225.Header.VisiblePosition = 2
        UltraGridColumn225.Width = 148
        UltraGridColumn225.ForceApplyResources = "Header"
        UltraGridColumn226.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn226.Header, "UltraGridColumn226.Header")
        UltraGridColumn226.Header.VisiblePosition = 3
        UltraGridColumn226.Width = 121
        UltraGridColumn226.ForceApplyResources = "Header"
        UltraGridColumn227.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn227.Header, "UltraGridColumn227.Header")
        UltraGridColumn227.Header.VisiblePosition = 0
        UltraGridColumn227.Width = 90
        UltraGridColumn227.ForceApplyResources = "Header"
        UltraGridColumn228.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn228.Header, "UltraGridColumn228.Header")
        UltraGridColumn228.Header.VisiblePosition = 1
        UltraGridColumn228.Width = 108
        UltraGridColumn228.ForceApplyResources = "Header"
        UltraGridColumn229.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn229.Header, "UltraGridColumn229.Header")
        UltraGridColumn229.Header.VisiblePosition = 4
        UltraGridColumn229.Width = 85
        UltraGridColumn229.ForceApplyResources = "Header"
        UltraGridColumn230.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance379, "Appearance379")
        Appearance379.ForceApplyResources = ""
        UltraGridColumn230.CellAppearance = Appearance379
        resources.ApplyResources(Appearance380, "Appearance380")
        Appearance380.ForceApplyResources = ""
        UltraGridColumn230.Header.Appearance = Appearance380
        resources.ApplyResources(UltraGridColumn230.Header, "UltraGridColumn230.Header")
        UltraGridColumn230.Header.VisiblePosition = 5
        UltraGridColumn230.Width = 87
        UltraGridColumn230.ForceApplyResources = "Header"
        UltraGridColumn231.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance381, "Appearance381")
        Appearance381.ForceApplyResources = ""
        UltraGridColumn231.CellAppearance = Appearance381
        resources.ApplyResources(Appearance382, "Appearance382")
        Appearance382.ForceApplyResources = ""
        UltraGridColumn231.Header.Appearance = Appearance382
        resources.ApplyResources(UltraGridColumn231.Header, "UltraGridColumn231.Header")
        UltraGridColumn231.Header.VisiblePosition = 6
        UltraGridColumn231.Width = 105
        UltraGridColumn231.ForceApplyResources = "Header"
        UltraGridColumn232.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn232.Header, "UltraGridColumn232.Header")
        UltraGridColumn232.Header.VisiblePosition = 7
        UltraGridColumn232.Width = 68
        UltraGridColumn232.ForceApplyResources = "Header"
        UltraGridColumn233.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance383, "Appearance383")
        Appearance383.ForceApplyResources = ""
        UltraGridColumn233.CellAppearance = Appearance383
        resources.ApplyResources(Appearance384, "Appearance384")
        Appearance384.ForceApplyResources = ""
        UltraGridColumn233.Header.Appearance = Appearance384
        resources.ApplyResources(UltraGridColumn233.Header, "UltraGridColumn233.Header")
        UltraGridColumn233.Header.VisiblePosition = 8
        UltraGridColumn233.Width = 100
        UltraGridColumn233.ForceApplyResources = "Header"
        UltraGridBand9.Columns.AddRange(New Object() {UltraGridColumn225, UltraGridColumn226, UltraGridColumn227, UltraGridColumn228, UltraGridColumn229, UltraGridColumn230, UltraGridColumn231, UltraGridColumn232, UltraGridColumn233})
        UltraGridBand9.Header.Caption = resources.GetString("resource.Caption8")
        UltraGridBand9.Hidden = True
        UltraGridBand9.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        resources.ApplyResources(Appearance385.FontData, "Appearance385.FontData")
        Appearance385.ForceApplyResources = "FontData"
        UltraGridBand9.Override.CellAppearance = Appearance385
        resources.ApplyResources(Appearance386.FontData, "Appearance386.FontData")
        Appearance386.ForceApplyResources = "FontData"
        UltraGridBand9.Override.HeaderAppearance = Appearance386
        UltraGridColumn234.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn234.Header, "UltraGridColumn234.Header")
        UltraGridColumn234.Header.VisiblePosition = 0
        UltraGridColumn234.ForceApplyResources = "Header"
        UltraGridColumn235.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn235.Header, "UltraGridColumn235.Header")
        UltraGridColumn235.Header.VisiblePosition = 1
        UltraGridColumn235.ForceApplyResources = "Header"
        UltraGridColumn236.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance387, "Appearance387")
        Appearance387.ForceApplyResources = ""
        UltraGridColumn236.CellAppearance = Appearance387
        resources.ApplyResources(UltraGridColumn236, "UltraGridColumn236")
        resources.ApplyResources(Appearance388, "Appearance388")
        Appearance388.ForceApplyResources = ""
        UltraGridColumn236.Header.Appearance = Appearance388
        resources.ApplyResources(UltraGridColumn236.Header, "UltraGridColumn236.Header")
        UltraGridColumn236.Header.VisiblePosition = 2
        UltraGridColumn236.ForceApplyResources = "|Header"
        UltraGridColumn237.Header.VisiblePosition = 3
        UltraGridBand10.Columns.AddRange(New Object() {UltraGridColumn234, UltraGridColumn235, UltraGridColumn236, UltraGridColumn237})
        resources.ApplyResources(Appearance389, "Appearance389")
        Appearance389.ForceApplyResources = ""
        UltraGridBand10.Header.Appearance = Appearance389
        UltraGridBand10.Header.Caption = resources.GetString("resource.Caption9")
        UltraGridBand10.HeaderVisible = True
        UltraGridBand10.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        resources.ApplyResources(Appearance390.FontData, "Appearance390.FontData")
        Appearance390.ForceApplyResources = "FontData"
        UltraGridBand10.Override.CellAppearance = Appearance390
        resources.ApplyResources(Appearance391.FontData, "Appearance391.FontData")
        Appearance391.ForceApplyResources = "FontData"
        UltraGridBand10.Override.HeaderAppearance = Appearance391
        UltraGridColumn238.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn238.Header, "UltraGridColumn238.Header")
        UltraGridColumn238.Header.VisiblePosition = 2
        UltraGridColumn238.Width = 149
        UltraGridColumn238.ForceApplyResources = "Header"
        UltraGridColumn239.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn239.Header, "UltraGridColumn239.Header")
        UltraGridColumn239.Header.VisiblePosition = 3
        UltraGridColumn239.Width = 120
        UltraGridColumn239.ForceApplyResources = "Header"
        UltraGridColumn240.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn240.Header, "UltraGridColumn240.Header")
        UltraGridColumn240.Header.VisiblePosition = 0
        UltraGridColumn240.Width = 89
        UltraGridColumn240.ForceApplyResources = "Header"
        UltraGridColumn241.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn241.Header, "UltraGridColumn241.Header")
        UltraGridColumn241.Header.VisiblePosition = 1
        UltraGridColumn241.Width = 107
        UltraGridColumn241.ForceApplyResources = "Header"
        UltraGridColumn242.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn242.Header, "UltraGridColumn242.Header")
        UltraGridColumn242.Header.VisiblePosition = 4
        UltraGridColumn242.Width = 84
        UltraGridColumn242.ForceApplyResources = "Header"
        UltraGridColumn243.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance392, "Appearance392")
        Appearance392.ForceApplyResources = ""
        UltraGridColumn243.CellAppearance = Appearance392
        resources.ApplyResources(UltraGridColumn243, "UltraGridColumn243")
        resources.ApplyResources(Appearance393, "Appearance393")
        Appearance393.ForceApplyResources = ""
        UltraGridColumn243.Header.Appearance = Appearance393
        resources.ApplyResources(UltraGridColumn243.Header, "UltraGridColumn243.Header")
        UltraGridColumn243.Header.VisiblePosition = 5
        UltraGridColumn243.Width = 91
        UltraGridColumn243.ForceApplyResources = "|Header"
        UltraGridColumn244.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance394, "Appearance394")
        Appearance394.ForceApplyResources = ""
        UltraGridColumn244.CellAppearance = Appearance394
        resources.ApplyResources(UltraGridColumn244, "UltraGridColumn244")
        resources.ApplyResources(Appearance395, "Appearance395")
        Appearance395.ForceApplyResources = ""
        UltraGridColumn244.Header.Appearance = Appearance395
        resources.ApplyResources(UltraGridColumn244.Header, "UltraGridColumn244.Header")
        UltraGridColumn244.Header.VisiblePosition = 6
        UltraGridColumn244.Width = 99
        UltraGridColumn244.ForceApplyResources = "|Header"
        UltraGridColumn245.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance396, "Appearance396")
        Appearance396.ForceApplyResources = ""
        UltraGridColumn245.Header.Appearance = Appearance396
        resources.ApplyResources(UltraGridColumn245.Header, "UltraGridColumn245.Header")
        UltraGridColumn245.Header.VisiblePosition = 7
        UltraGridColumn245.Width = 74
        UltraGridColumn245.ForceApplyResources = "Header"
        UltraGridColumn246.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance397, "Appearance397")
        Appearance397.ForceApplyResources = ""
        UltraGridColumn246.CellAppearance = Appearance397
        resources.ApplyResources(UltraGridColumn246, "UltraGridColumn246")
        resources.ApplyResources(Appearance398, "Appearance398")
        Appearance398.ForceApplyResources = ""
        UltraGridColumn246.Header.Appearance = Appearance398
        resources.ApplyResources(UltraGridColumn246.Header, "UltraGridColumn246.Header")
        UltraGridColumn246.Header.VisiblePosition = 8
        UltraGridColumn246.Width = 101
        UltraGridColumn246.ForceApplyResources = "|Header"
        UltraGridBand11.Columns.AddRange(New Object() {UltraGridColumn238, UltraGridColumn239, UltraGridColumn240, UltraGridColumn241, UltraGridColumn242, UltraGridColumn243, UltraGridColumn244, UltraGridColumn245, UltraGridColumn246})
        UltraGridBand11.Header.Caption = resources.GetString("resource.Caption10")
        UltraGridBand11.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        resources.ApplyResources(Appearance399.FontData, "Appearance399.FontData")
        Appearance399.ForceApplyResources = "FontData"
        UltraGridBand11.Override.CellAppearance = Appearance399
        resources.ApplyResources(Appearance400.FontData, "Appearance400.FontData")
        Appearance400.ForceApplyResources = "FontData"
        UltraGridBand11.Override.HeaderAppearance = Appearance400
        UltraGridColumn247.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn247.Header, "UltraGridColumn247.Header")
        UltraGridColumn247.Header.VisiblePosition = 0
        UltraGridColumn247.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(131, 0)
        UltraGridColumn247.ForceApplyResources = "Header"
        UltraGridColumn248.Header.VisiblePosition = 1
        UltraGridBand12.Columns.AddRange(New Object() {UltraGridColumn247, UltraGridColumn248})
        resources.ApplyResources(Appearance401, "Appearance401")
        Appearance401.ForceApplyResources = ""
        UltraGridBand12.Header.Appearance = Appearance401
        UltraGridBand12.Header.Caption = resources.GetString("resource.Caption11")
        UltraGridBand12.HeaderVisible = True
        UltraGridBand12.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        resources.ApplyResources(Appearance402.FontData, "Appearance402.FontData")
        Appearance402.ForceApplyResources = "FontData"
        UltraGridBand12.Override.CellAppearance = Appearance402
        resources.ApplyResources(Appearance403.FontData, "Appearance403.FontData")
        Appearance403.ForceApplyResources = "FontData"
        UltraGridBand12.Override.HeaderAppearance = Appearance403
        UltraGridBand12.RowLayoutStyle = Infragistics.Win.UltraWinGrid.RowLayoutStyle.ColumnLayout
        resources.ApplyResources(UltraGridBand12, "UltraGridBand12")
        UltraGridColumn249.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn249.Header, "UltraGridColumn249.Header")
        UltraGridColumn249.Header.VisiblePosition = 2
        UltraGridColumn249.Width = 148
        UltraGridColumn249.ForceApplyResources = "Header"
        UltraGridColumn250.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn250.Header, "UltraGridColumn250.Header")
        UltraGridColumn250.Header.VisiblePosition = 3
        UltraGridColumn250.Width = 123
        UltraGridColumn250.ForceApplyResources = "Header"
        UltraGridColumn251.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn251.Header, "UltraGridColumn251.Header")
        UltraGridColumn251.Header.VisiblePosition = 0
        UltraGridColumn251.Width = 91
        UltraGridColumn251.ForceApplyResources = "Header"
        UltraGridColumn252.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn252.Header, "UltraGridColumn252.Header")
        UltraGridColumn252.Header.VisiblePosition = 1
        UltraGridColumn252.Width = 106
        UltraGridColumn252.ForceApplyResources = "Header"
        UltraGridColumn253.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn253.Header, "UltraGridColumn253.Header")
        UltraGridColumn253.Header.VisiblePosition = 4
        UltraGridColumn253.Width = 81
        UltraGridColumn253.ForceApplyResources = "Header"
        UltraGridColumn254.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance404, "Appearance404")
        Appearance404.ForceApplyResources = ""
        UltraGridColumn254.CellAppearance = Appearance404
        resources.ApplyResources(UltraGridColumn254, "UltraGridColumn254")
        resources.ApplyResources(Appearance405, "Appearance405")
        Appearance405.ForceApplyResources = ""
        UltraGridColumn254.Header.Appearance = Appearance405
        resources.ApplyResources(UltraGridColumn254.Header, "UltraGridColumn254.Header")
        UltraGridColumn254.Header.VisiblePosition = 5
        UltraGridColumn254.Width = 89
        UltraGridColumn254.ForceApplyResources = "|Header"
        UltraGridColumn255.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance406, "Appearance406")
        Appearance406.ForceApplyResources = ""
        UltraGridColumn255.CellAppearance = Appearance406
        resources.ApplyResources(UltraGridColumn255, "UltraGridColumn255")
        resources.ApplyResources(Appearance407, "Appearance407")
        Appearance407.ForceApplyResources = ""
        UltraGridColumn255.Header.Appearance = Appearance407
        resources.ApplyResources(UltraGridColumn255.Header, "UltraGridColumn255.Header")
        UltraGridColumn255.Header.VisiblePosition = 6
        UltraGridColumn255.Width = 106
        UltraGridColumn255.ForceApplyResources = "|Header"
        UltraGridColumn256.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance408, "Appearance408")
        Appearance408.ForceApplyResources = ""
        UltraGridColumn256.Header.Appearance = Appearance408
        resources.ApplyResources(UltraGridColumn256.Header, "UltraGridColumn256.Header")
        UltraGridColumn256.Header.VisiblePosition = 7
        UltraGridColumn256.ForceApplyResources = "Header"
        UltraGridColumn257.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance409, "Appearance409")
        Appearance409.ForceApplyResources = ""
        UltraGridColumn257.CellAppearance = Appearance409
        resources.ApplyResources(UltraGridColumn257, "UltraGridColumn257")
        resources.ApplyResources(Appearance410, "Appearance410")
        Appearance410.ForceApplyResources = ""
        UltraGridColumn257.Header.Appearance = Appearance410
        resources.ApplyResources(UltraGridColumn257.Header, "UltraGridColumn257.Header")
        UltraGridColumn257.Header.VisiblePosition = 8
        UltraGridColumn257.Width = 97
        UltraGridColumn257.ForceApplyResources = "|Header"
        UltraGridBand13.Columns.AddRange(New Object() {UltraGridColumn249, UltraGridColumn250, UltraGridColumn251, UltraGridColumn252, UltraGridColumn253, UltraGridColumn254, UltraGridColumn255, UltraGridColumn256, UltraGridColumn257})
        Appearance411.BackColor = System.Drawing.Color.LightBlue
        UltraGridBand13.Header.Appearance = Appearance411
        UltraGridBand13.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        resources.ApplyResources(Appearance412.FontData, "Appearance412.FontData")
        Appearance412.ForceApplyResources = "FontData"
        UltraGridBand13.Override.CellAppearance = Appearance412
        resources.ApplyResources(Appearance413.FontData, "Appearance413.FontData")
        Appearance413.ForceApplyResources = "FontData"
        UltraGridBand13.Override.HeaderAppearance = Appearance413
        UltraGridColumn258.Header.VisiblePosition = 0
        UltraGridBand14.Columns.AddRange(New Object() {UltraGridColumn258})
        UltraGridBand14.Header.Caption = resources.GetString("resource.Caption12")
        UltraGridBand14.HeaderVisible = True
        UltraGridBand14.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand2)
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand3)
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand4)
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand5)
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand6)
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand7)
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand8)
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand9)
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand10)
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand11)
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand12)
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand13)
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand14)
        Me.grdResult.DisplayLayout.InterBandSpacing = 10
        Appearance9.BackColor = System.Drawing.Color.Transparent
        resources.ApplyResources(Appearance9.FontData, "Appearance9.FontData")
        resources.ApplyResources(Appearance9, "Appearance9")
        Appearance9.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.CardAreaAppearance = Appearance9
        Appearance10.BackColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance10.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Appearance10.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance10.ForeColor = System.Drawing.Color.Black
        resources.ApplyResources(Appearance10, "Appearance10")
        Appearance10.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        resources.ApplyResources(Appearance10.FontData, "Appearance10.FontData")
        Appearance10.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.HeaderAppearance = Appearance10
        Appearance11.BorderColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        resources.ApplyResources(Appearance11.FontData, "Appearance11.FontData")
        resources.ApplyResources(Appearance11, "Appearance11")
        Appearance11.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.RowAppearance = Appearance11
        Appearance12.BackColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance12.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Appearance12.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance12.FontData, "Appearance12.FontData")
        resources.ApplyResources(Appearance12, "Appearance12")
        Appearance12.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.RowSelectorAppearance = Appearance12
        Me.grdResult.DisplayLayout.Override.RowSelectorWidth = 12
        Me.grdResult.DisplayLayout.Override.RowSpacingBefore = 2
        Appearance13.BackColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Appearance13.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance13.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance13.ForeColor = System.Drawing.Color.Black
        resources.ApplyResources(Appearance13.FontData, "Appearance13.FontData")
        resources.ApplyResources(Appearance13, "Appearance13")
        Appearance13.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.SelectedRowAppearance = Appearance13
        Me.grdResult.DisplayLayout.RowConnectorColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Me.grdResult.DisplayLayout.RowConnectorStyle = Infragistics.Win.UltraWinGrid.RowConnectorStyle.Solid
        resources.ApplyResources(Me.grdResult, "grdResult")
        Me.grdResult.Name = "grdResult"
        '
        'dsItems
        '
        UltraDataColumn4.DataType = GetType(Integer)
        UltraDataColumn5.DataType = GetType(Double)
        UltraDataColumn6.DataType = GetType(Double)
        UltraDataColumn7.DataType = GetType(Integer)
        UltraDataColumn8.DataType = GetType(Integer)
        UltraDataColumn9.DataType = GetType(Integer)
        UltraDataColumn10.DataType = GetType(Integer)
        UltraDataColumn11.DataType = GetType(Integer)
        UltraDataColumn12.DataType = GetType(Integer)
        UltraDataColumn13.DataType = GetType(Integer)
        UltraDataColumn16.DataType = GetType(Integer)
        UltraDataColumn17.DataType = GetType(Double)
        UltraDataColumn18.DataType = GetType(Integer)
        UltraDataColumn19.DataType = GetType(Double)
        UltraDataColumn20.DataType = GetType(Integer)
        UltraDataColumn21.DataType = GetType(Integer)
        UltraDataColumn22.DataType = GetType(Integer)
        UltraDataColumn23.DataType = GetType(Integer)
        UltraDataColumn24.DataType = GetType(Integer)
        UltraDataBand3.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3, UltraDataColumn4, UltraDataColumn5, UltraDataColumn6, UltraDataColumn7, UltraDataColumn8, UltraDataColumn9, UltraDataColumn10, UltraDataColumn11, UltraDataColumn12, UltraDataColumn13, UltraDataColumn14, UltraDataColumn15, UltraDataColumn16, UltraDataColumn17, UltraDataColumn18, UltraDataColumn19, UltraDataColumn20, UltraDataColumn21, UltraDataColumn22, UltraDataColumn23, UltraDataColumn24})
        UltraDataColumn25.DataType = GetType(Date)
        UltraDataColumn28.DataType = GetType(Double)
        UltraDataColumn29.DataType = GetType(Double)
        UltraDataColumn31.DataType = GetType(Double)
        UltraDataColumn32.DataType = GetType(Integer)
        UltraDataColumn33.DataType = GetType(Integer)
        UltraDataColumn34.DataType = GetType(Integer)
        UltraDataColumn35.DataType = GetType(Boolean)
        UltraDataColumn36.DataType = GetType(Integer)
        UltraDataBand4.Columns.AddRange(New Object() {UltraDataColumn25, UltraDataColumn26, UltraDataColumn27, UltraDataColumn28, UltraDataColumn29, UltraDataColumn30, UltraDataColumn31, UltraDataColumn32, UltraDataColumn33, UltraDataColumn34, UltraDataColumn35, UltraDataColumn36})
        UltraDataColumn40.DataType = GetType(Integer)
        UltraDataColumn41.DataType = GetType(Integer)
        UltraDataColumn42.DataType = GetType(Double)
        UltraDataColumn43.DataType = GetType(Integer)
        UltraDataColumn44.DataType = GetType(Integer)
        UltraDataColumn45.DataType = GetType(Integer)
        UltraDataColumn46.DataType = GetType(Double)
        UltraDataColumn47.DataType = GetType(Integer)
        UltraDataColumn48.DataType = GetType(Integer)
        UltraDataColumn49.DataType = GetType(Integer)
        UltraDataBand5.Columns.AddRange(New Object() {UltraDataColumn37, UltraDataColumn38, UltraDataColumn39, UltraDataColumn40, UltraDataColumn41, UltraDataColumn42, UltraDataColumn43, UltraDataColumn44, UltraDataColumn45, UltraDataColumn46, UltraDataColumn47, UltraDataColumn48, UltraDataColumn49})
        UltraDataBand2.ChildBands.AddRange(New Object() {UltraDataBand3, UltraDataBand4, UltraDataBand5})
        UltraDataColumn50.DataType = GetType(Date)
        UltraDataColumn54.DataType = GetType(Integer)
        UltraDataColumn55.DataType = GetType(Integer)
        UltraDataColumn56.DataType = GetType(Boolean)
        UltraDataColumn57.DataType = GetType(Integer)
        UltraDataColumn58.DataType = GetType(Boolean)
        UltraDataColumn59.DataType = GetType(Integer)
        UltraDataColumn60.DataType = GetType(Integer)
        UltraDataColumn61.DataType = GetType(Boolean)
        UltraDataColumn62.DataType = GetType(Double)
        UltraDataBand2.Columns.AddRange(New Object() {UltraDataColumn50, UltraDataColumn51, UltraDataColumn52, UltraDataColumn53, UltraDataColumn54, UltraDataColumn55, UltraDataColumn56, UltraDataColumn57, UltraDataColumn58, UltraDataColumn59, UltraDataColumn60, UltraDataColumn61, UltraDataColumn62})
        UltraDataBand1.ChildBands.AddRange(New Object() {UltraDataBand2})
        UltraDataColumn64.DataType = GetType(Integer)
        UltraDataColumn65.DataType = GetType(Boolean)
        UltraDataBand1.Columns.AddRange(New Object() {UltraDataColumn63, UltraDataColumn64, UltraDataColumn65})
        UltraDataColumn66.DataType = GetType(Date)
        UltraDataColumn72.DataType = GetType(Double)
        UltraDataColumn73.DataType = GetType(Integer)
        UltraDataColumn74.DataType = GetType(Boolean)
        UltraDataColumn75.DataType = GetType(Integer)
        UltraDataColumn76.DataType = GetType(Double)
        UltraDataBand7.Columns.AddRange(New Object() {UltraDataColumn66, UltraDataColumn67, UltraDataColumn68, UltraDataColumn69, UltraDataColumn70, UltraDataColumn71, UltraDataColumn72, UltraDataColumn73, UltraDataColumn74, UltraDataColumn75, UltraDataColumn76})
        UltraDataColumn77.DataType = GetType(Date)
        UltraDataColumn82.DataType = GetType(Integer)
        UltraDataColumn83.DataType = GetType(Integer)
        UltraDataColumn84.DataType = GetType(Boolean)
        UltraDataColumn85.DataType = GetType(Integer)
        UltraDataBand8.Columns.AddRange(New Object() {UltraDataColumn77, UltraDataColumn78, UltraDataColumn79, UltraDataColumn80, UltraDataColumn81, UltraDataColumn82, UltraDataColumn83, UltraDataColumn84, UltraDataColumn85})
        UltraDataBand6.ChildBands.AddRange(New Object() {UltraDataBand7, UltraDataBand8})
        UltraDataColumn87.DataType = GetType(Double)
        UltraDataColumn88.DataType = GetType(Integer)
        UltraDataColumn89.DataType = GetType(Boolean)
        UltraDataColumn90.DataType = GetType(Integer)
        UltraDataBand6.Columns.AddRange(New Object() {UltraDataColumn86, UltraDataColumn87, UltraDataColumn88, UltraDataColumn89, UltraDataColumn90})
        UltraDataColumn91.DataType = GetType(Date)
        UltraDataColumn96.DataType = GetType(Integer)
        UltraDataColumn98.DataType = GetType(Boolean)
        UltraDataColumn99.DataType = GetType(Integer)
        UltraDataBand10.Columns.AddRange(New Object() {UltraDataColumn91, UltraDataColumn92, UltraDataColumn93, UltraDataColumn94, UltraDataColumn95, UltraDataColumn96, UltraDataColumn97, UltraDataColumn98, UltraDataColumn99})
        UltraDataBand9.ChildBands.AddRange(New Object() {UltraDataBand10})
        UltraDataColumn101.DataType = GetType(Boolean)
        UltraDataColumn102.DataType = GetType(Integer)
        UltraDataBand9.Columns.AddRange(New Object() {UltraDataColumn100, UltraDataColumn101, UltraDataColumn102})
        UltraDataColumn103.DataType = GetType(Date)
        UltraDataColumn108.DataType = GetType(Integer)
        UltraDataColumn110.DataType = GetType(Boolean)
        UltraDataColumn111.DataType = GetType(Integer)
        UltraDataBand12.Columns.AddRange(New Object() {UltraDataColumn103, UltraDataColumn104, UltraDataColumn105, UltraDataColumn106, UltraDataColumn107, UltraDataColumn108, UltraDataColumn109, UltraDataColumn110, UltraDataColumn111})
        UltraDataBand11.ChildBands.AddRange(New Object() {UltraDataBand12})
        UltraDataBand11.Columns.AddRange(New Object() {UltraDataColumn112})
        UltraDataBand13.Columns.AddRange(New Object() {UltraDataColumn113})
        Me.dsItems.Band.ChildBands.AddRange(New Object() {UltraDataBand1, UltraDataBand6, UltraDataBand9, UltraDataBand11, UltraDataBand13})
        Me.dsItems.Band.Columns.AddRange(New Object() {UltraDataColumn114, UltraDataColumn115, UltraDataColumn116})
        Me.dsItems.Band.Key = "summ"
        '
        'bwLoadSubItems
        '
        '
        'bwUpdateDoctorReferral
        '
        '
        'uc個人工獎檢視_護理師
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.grdResult)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "uc個人工獎檢視_護理師"
        Me.Panel1.ResumeLayout(False)
        CType(Me.grdResult, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsItems, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents lblSummHeader As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents grdResult As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents dsItems As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents bwLoadSubItems As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwUpdateDoctorReferral As System.ComponentModel.BackgroundWorker
    Friend WithEvents chkIgnore As Infragistics.Win.UltraWinEditors.UltraCheckEditor
End Class
