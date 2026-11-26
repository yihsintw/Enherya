<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class uc工獎檢視總表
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(uc工獎檢視總表))
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("summ", -1)
        Dim UltraGridColumn132 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("comm_yr")
        Dim Appearance215 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance216 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn133 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("comm_month")
        Dim Appearance217 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance218 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn134 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("title")
        Dim Appearance219 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance220 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn135 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("醫師")
        Dim UltraGridColumn136 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("護理師")
        Dim UltraGridColumn137 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("護理師1")
        Dim UltraGridColumn138 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("美容師")
        Dim UltraGridColumn139 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("開刀房分紅")
        Dim Appearance221 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance222 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance223 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand2 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("醫師", 0)
        Dim UltraGridColumn140 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("emp_name")
        Dim UltraGridColumn141 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("comm")
        Dim Appearance224 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance225 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn142 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_reviewed")
        Dim Appearance226 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance227 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn143 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("record")
        Dim Appearance228 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance229 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance230 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand3 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("record", 1)
        Dim UltraGridColumn144 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("last_execute_date")
        Dim UltraGridColumn145 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
        Dim UltraGridColumn146 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name", -1, Nothing, 0, Infragistics.Win.UltraWinGrid.SortIndicator.Ascending, False)
        Dim UltraGridColumn147 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_type")
        Dim UltraGridColumn148 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("shared_payment")
        Dim Appearance231 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance232 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn149 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("record_id")
        Dim UltraGridColumn150 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("merged")
        Dim Appearance233 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance234 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn151 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("log_count")
        Dim Appearance235 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance236 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn152 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_reviewed")
        Dim Appearance237 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn153 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("comm")
        Dim Appearance238 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance239 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn154 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("adj_shared_payment")
        Dim Appearance240 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance241 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn155 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("referral")
        Dim Appearance242 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance243 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn156 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("perc_referral")
        Dim Appearance244 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance245 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn157 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_item")
        Dim UltraGridColumn158 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("record_item")
        Dim UltraGridColumn159 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("credit")
        Dim Appearance246 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance247 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance248 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings1 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "shared_credit_cost", 9, True, "order_item", 3, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, Nothing, -1, False)
        Dim Appearance249 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance250 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings2 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "shared_free_cost", 8, True, "order_item", 3, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, Nothing, -1, False)
        Dim Appearance251 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance252 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings3 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "shared_prod_cost", 10, True, "order_item", 3, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, Nothing, -1, False)
        Dim Appearance253 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance254 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings4 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "shared_anethesia_cost", 11, True, "order_item", 3, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, Nothing, -1, False)
        Dim Appearance255 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance256 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings5 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "comm", 9, True, "record", 2, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "comm", 9, True)
        Dim Appearance257 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance258 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings6 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "adj_shared_payment", 10, True, "record", 2, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "adj_shared_payment", 10, True)
        Dim Appearance422 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance423 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand4 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("order_item", 2)
        Dim UltraGridColumn160 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_type_name")
        Dim UltraGridColumn161 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("heal_detail_no")
        Dim UltraGridColumn162 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("full_name")
        Dim UltraGridColumn163 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_price")
        Dim Appearance259 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance260 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn164 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("total_use_qty")
        Dim Appearance261 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance262 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn165 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("use_qty")
        Dim Appearance263 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance264 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn166 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("shared_payment")
        Dim Appearance265 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance266 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn167 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("adj_sharedpayment")
        Dim Appearance267 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance268 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn168 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("shared_free_cost")
        Dim Appearance269 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance270 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn169 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("shared_credit_cost")
        Dim Appearance271 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance272 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn170 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("shared_prod_cost")
        Dim Appearance273 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance274 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn171 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("shared_anethesia_cost")
        Dim Appearance275 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance276 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn172 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("shared_referral")
        Dim Appearance277 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance278 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn173 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("comm_type")
        Dim UltraGridColumn174 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("comm_type_name")
        Dim UltraGridColumn175 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("adj_shared_payment")
        Dim Appearance279 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance280 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn176 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("perc_comm")
        Dim Appearance281 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance282 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn177 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("comm")
        Dim Appearance283 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance284 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn178 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("volume")
        Dim Appearance285 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance286 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn179 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("volume_comm")
        Dim Appearance287 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance288 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn180 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("part_count")
        Dim Appearance289 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance290 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn181 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("part_comm")
        Dim Appearance291 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance292 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn182 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("single_count")
        Dim Appearance293 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance294 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn183 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("single_comm")
        Dim Appearance295 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance296 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn184 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("shared_exam_fee")
        Dim Appearance297 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance298 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance299 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance300 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance301 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings7 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "shared_credit_cost", 9, True, "order_item", 3, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "shared_credit_cost", 9, True)
        Dim Appearance302 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance303 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings8 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "shared_free_cost", 8, True, "order_item", 3, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "shared_free_cost", 8, True)
        Dim Appearance304 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance305 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings9 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "shared_prod_cost", 10, True, "order_item", 3, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "shared_prod_cost", 10, True)
        Dim Appearance306 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance307 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings10 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "shared_anethesia_cost", 11, True, "order_item", 3, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "shared_anethesia_cost", 11, True)
        Dim Appearance308 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance309 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings11 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "shared_payment", 6, True, "order_item", 3, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "shared_payment", 6, True)
        Dim Appearance310 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance311 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings12 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "comm", 17, True, "order_item", 3, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "comm", 17, True)
        Dim Appearance312 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance313 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings13 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "adj_shared_payment", 15, True, "order_item", 3, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "adj_shared_payment", 15, True)
        Dim Appearance314 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance315 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand5 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("record_item", 2)
        Dim UltraGridColumn185 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("execute_date")
        Dim UltraGridColumn186 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("doctor_execute_time_from")
        Dim UltraGridColumn187 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("doctor_execute_time_end")
        Dim UltraGridColumn188 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("total_hours")
        Dim Appearance316 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance317 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn189 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("use_qty")
        Dim Appearance318 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance319 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn190 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("doctor_actual_unit")
        Dim UltraGridColumn191 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("doctor_actual_qty")
        Dim Appearance320 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance321 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn192 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("doctor_count_part")
        Dim Appearance322 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance323 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn193 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("anesthesia_cost")
        Dim Appearance324 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance325 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn194 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod_cost")
        Dim Appearance326 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance327 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn195 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_reviewed")
        Dim Appearance328 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn196 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("doctor_count")
        Dim Appearance329 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance330 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn197 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("exam_fee")
        Dim Appearance331 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance332 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance333 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance334 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance335 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand6 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("credit", 2)
        Dim UltraGridColumn198 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_type_name")
        Dim UltraGridColumn199 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("heal_detail_no")
        Dim UltraGridColumn200 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("full_name")
        Dim UltraGridColumn201 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_price")
        Dim Appearance336 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance337 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn202 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("base_price")
        Dim Appearance338 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance339 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn203 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("qty")
        Dim Appearance340 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance341 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn204 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("shared_payment")
        Dim Appearance342 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance343 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn205 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("amount_credit")
        Dim Appearance344 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance345 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn206 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("shared_credit")
        Dim Appearance346 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance347 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn207 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("perc_credit")
        Dim Appearance348 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance349 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn208 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("shared_cost")
        Dim Appearance350 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance351 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn209 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("total_free_cost")
        Dim Appearance352 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance353 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn210 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("shared_free_cost")
        Dim Appearance354 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance355 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance356 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance357 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance358 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand7 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("護理師", 0)
        Dim UltraGridColumn211 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("emp_name")
        Dim UltraGridColumn212 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("service_hours")
        Dim Appearance359 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance360 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn213 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pay_per_hour")
        Dim Appearance361 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance362 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn214 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_reviewed")
        Dim Appearance363 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn215 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("service_pay")
        Dim Appearance364 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance365 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn216 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("detail2")
        Dim UltraGridColumn217 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("service2")
        Dim Appearance366 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance367 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance368 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand8 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("detail2", 6)
        Dim UltraGridColumn218 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("execute_date", -1, Nothing, 0, Infragistics.Win.UltraWinGrid.SortIndicator.Ascending, False)
        Dim UltraGridColumn219 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name")
        Dim UltraGridColumn220 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("doctor_name")
        Dim UltraGridColumn221 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
        Dim UltraGridColumn222 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("detail_name")
        Dim UltraGridColumn223 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("service_period")
        Dim UltraGridColumn224 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("service_hours")
        Dim Appearance369 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance370 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn225 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("service_pay")
        Dim Appearance371 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance372 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn226 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_reviewed")
        Dim Appearance373 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn227 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pay_per_hour")
        Dim Appearance374 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance375 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn228 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("service_hours_reviewed")
        Dim Appearance376 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance377 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance378 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance379 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance380 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings14 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "service_pay", 7, True, "detail2", 7, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "service_pay", 7, True)
        Dim Appearance381 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance382 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings15 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "service_hours", 6, True, "detail2", 7, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "service_hours", 6, True)
        Dim Appearance383 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance384 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings16 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "service_hours_reviewed", 10, True, "detail2", 7, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "service_hours_reviewed", 10, True)
        Dim Appearance385 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance386 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand9 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("service2", 6)
        Dim UltraGridColumn229 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("execute_date")
        Dim UltraGridColumn230 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("service_name")
        Dim UltraGridColumn231 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name")
        Dim UltraGridColumn232 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
        Dim UltraGridColumn233 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("unit")
        Dim UltraGridColumn234 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("unit_price")
        Dim Appearance387 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance388 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn235 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("qty")
        Dim Appearance389 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance390 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn236 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_reviewed")
        Dim UltraGridColumn237 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("bonus")
        Dim Appearance391 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance392 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance393 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance394 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand10 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("護理師1", 0)
        Dim UltraGridColumn238 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("emp_name")
        Dim UltraGridColumn239 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_reviewed")
        Dim UltraGridColumn240 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("bonus")
        Dim Appearance395 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance396 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn241 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("service1")
        Dim Appearance397 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance398 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance399 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand11 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("service1", 9)
        Dim UltraGridColumn242 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("execute_date")
        Dim UltraGridColumn243 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("service_name")
        Dim UltraGridColumn244 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name")
        Dim UltraGridColumn245 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
        Dim UltraGridColumn246 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("unit")
        Dim UltraGridColumn247 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("unit_price")
        Dim Appearance400 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance401 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn248 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("qty")
        Dim Appearance402 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance403 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn249 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_reviewed")
        Dim Appearance404 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn250 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("bonus")
        Dim Appearance405 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance406 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance407 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance408 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand12 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("美容師", 0)
        Dim UltraGridColumn251 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("emp_name")
        Dim UltraGridColumn252 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("detail3")
        Dim Appearance409 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance410 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance411 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand13 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("detail3", 11)
        Dim UltraGridColumn253 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("execute_date")
        Dim UltraGridColumn254 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("service_name")
        Dim UltraGridColumn255 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name", -1, Nothing, 0, Infragistics.Win.UltraWinGrid.SortIndicator.Ascending, False)
        Dim UltraGridColumn256 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
        Dim UltraGridColumn257 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("unit")
        Dim UltraGridColumn258 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("unit_price")
        Dim Appearance412 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance413 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn259 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("qty")
        Dim Appearance414 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance415 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn260 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_reviewed")
        Dim Appearance416 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn261 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("bonus")
        Dim Appearance417 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance418 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance419 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance420 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance421 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand14 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("開刀房分紅", 0)
        Dim UltraGridColumn262 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("emp_name")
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
        Dim UltraDataColumn25 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("shared_exam_fee")
        Dim UltraDataBand4 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("record_item")
        Dim UltraDataColumn26 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("execute_date")
        Dim UltraDataColumn27 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("doctor_execute_time_from")
        Dim UltraDataColumn28 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("doctor_execute_time_end")
        Dim UltraDataColumn29 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("total_hours")
        Dim UltraDataColumn30 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("use_qty")
        Dim UltraDataColumn31 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("doctor_actual_unit")
        Dim UltraDataColumn32 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("doctor_actual_qty")
        Dim UltraDataColumn33 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("doctor_count_part")
        Dim UltraDataColumn34 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("anesthesia_cost")
        Dim UltraDataColumn35 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_cost")
        Dim UltraDataColumn36 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_reviewed")
        Dim UltraDataColumn37 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("doctor_count")
        Dim UltraDataColumn38 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("exam_fee")
        Dim UltraDataBand5 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("credit")
        Dim UltraDataColumn39 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_type_name")
        Dim UltraDataColumn40 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("heal_detail_no")
        Dim UltraDataColumn41 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("full_name")
        Dim UltraDataColumn42 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_price")
        Dim UltraDataColumn43 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("base_price")
        Dim UltraDataColumn44 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("qty")
        Dim UltraDataColumn45 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("shared_payment")
        Dim UltraDataColumn46 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("amount_credit")
        Dim UltraDataColumn47 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("shared_credit")
        Dim UltraDataColumn48 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("perc_credit")
        Dim UltraDataColumn49 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("shared_cost")
        Dim UltraDataColumn50 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("total_free_cost")
        Dim UltraDataColumn51 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("shared_free_cost")
        Dim UltraDataColumn52 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("last_execute_date")
        Dim UltraDataColumn53 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn54 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn55 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_type")
        Dim UltraDataColumn56 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("shared_payment")
        Dim UltraDataColumn57 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("record_id")
        Dim UltraDataColumn58 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("merged")
        Dim UltraDataColumn59 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("log_count")
        Dim UltraDataColumn60 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_reviewed")
        Dim UltraDataColumn61 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("comm")
        Dim UltraDataColumn62 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("adj_shared_payment")
        Dim UltraDataColumn63 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("referral")
        Dim UltraDataColumn64 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("perc_referral")
        Dim UltraDataColumn65 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("emp_name")
        Dim UltraDataColumn66 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("comm")
        Dim UltraDataColumn67 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_reviewed")
        Dim UltraDataBand6 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("護理師")
        Dim UltraDataBand7 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("detail2")
        Dim UltraDataColumn68 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("execute_date")
        Dim UltraDataColumn69 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn70 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("doctor_name")
        Dim UltraDataColumn71 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn72 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("detail_name")
        Dim UltraDataColumn73 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("service_period")
        Dim UltraDataColumn74 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("service_hours")
        Dim UltraDataColumn75 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("service_pay")
        Dim UltraDataColumn76 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_reviewed")
        Dim UltraDataColumn77 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pay_per_hour")
        Dim UltraDataColumn78 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("service_hours_reviewed")
        Dim UltraDataBand8 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("service2")
        Dim UltraDataColumn79 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("execute_date")
        Dim UltraDataColumn80 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("service_name")
        Dim UltraDataColumn81 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn82 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn83 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("unit")
        Dim UltraDataColumn84 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("unit_price")
        Dim UltraDataColumn85 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("qty")
        Dim UltraDataColumn86 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_reviewed")
        Dim UltraDataColumn87 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("bonus")
        Dim UltraDataColumn88 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("emp_name")
        Dim UltraDataColumn89 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("service_hours")
        Dim UltraDataColumn90 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pay_per_hour")
        Dim UltraDataColumn91 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_reviewed")
        Dim UltraDataColumn92 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("service_pay")
        Dim UltraDataBand9 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("護理師1")
        Dim UltraDataBand10 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("service1")
        Dim UltraDataColumn93 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("execute_date")
        Dim UltraDataColumn94 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("service_name")
        Dim UltraDataColumn95 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn96 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn97 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("unit")
        Dim UltraDataColumn98 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("unit_price")
        Dim UltraDataColumn99 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("qty")
        Dim UltraDataColumn100 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_reviewed")
        Dim UltraDataColumn101 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("bonus")
        Dim UltraDataColumn102 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("emp_name")
        Dim UltraDataColumn103 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_reviewed")
        Dim UltraDataColumn104 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("bonus")
        Dim UltraDataBand11 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("美容師")
        Dim UltraDataBand12 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("detail3")
        Dim UltraDataColumn105 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("execute_date")
        Dim UltraDataColumn106 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("service_name")
        Dim UltraDataColumn107 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn108 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn109 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("unit")
        Dim UltraDataColumn110 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("unit_price")
        Dim UltraDataColumn111 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("qty")
        Dim UltraDataColumn112 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_reviewed")
        Dim UltraDataColumn113 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("bonus")
        Dim UltraDataColumn114 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("emp_name")
        Dim UltraDataBand13 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("開刀房分紅")
        Dim UltraDataColumn115 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("emp_name")
        Dim UltraDataColumn116 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("comm_yr")
        Dim UltraDataColumn117 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("comm_month")
        Dim UltraDataColumn118 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("title")
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.lblSummHeader = New Infragistics.Win.Misc.UltraLabel()
        Me.grdResult = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsItems = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.bwLoadSubItems = New System.ComponentModel.BackgroundWorker()
        Me.bwUpdateDoctorReferral = New System.ComponentModel.BackgroundWorker()
        Me.bwUpdateGroupBonus = New System.ComponentModel.BackgroundWorker()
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
        UltraGridColumn132.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance215, "Appearance215")
        resources.ApplyResources(Appearance215.FontData, "Appearance215.FontData")
        Appearance215.ForceApplyResources = "|FontData"
        UltraGridColumn132.CellAppearance = Appearance215
        resources.ApplyResources(Appearance216, "Appearance216")
        resources.ApplyResources(Appearance216.FontData, "Appearance216.FontData")
        Appearance216.ForceApplyResources = "|FontData"
        UltraGridColumn132.Header.Appearance = Appearance216
        resources.ApplyResources(UltraGridColumn132.Header, "UltraGridColumn132.Header")
        UltraGridColumn132.Header.VisiblePosition = 0
        UltraGridColumn132.ForceApplyResources = "Header"
        UltraGridColumn133.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance217, "Appearance217")
        resources.ApplyResources(Appearance217.FontData, "Appearance217.FontData")
        Appearance217.ForceApplyResources = "|FontData"
        UltraGridColumn133.CellAppearance = Appearance217
        resources.ApplyResources(Appearance218, "Appearance218")
        resources.ApplyResources(Appearance218.FontData, "Appearance218.FontData")
        Appearance218.ForceApplyResources = "|FontData"
        UltraGridColumn133.Header.Appearance = Appearance218
        resources.ApplyResources(UltraGridColumn133.Header, "UltraGridColumn133.Header")
        UltraGridColumn133.Header.VisiblePosition = 1
        UltraGridColumn133.ForceApplyResources = "Header"
        UltraGridColumn134.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance219, "Appearance219")
        resources.ApplyResources(Appearance219.FontData, "Appearance219.FontData")
        Appearance219.ForceApplyResources = "|FontData"
        UltraGridColumn134.CellAppearance = Appearance219
        resources.ApplyResources(Appearance220, "Appearance220")
        resources.ApplyResources(Appearance220.FontData, "Appearance220.FontData")
        Appearance220.ForceApplyResources = "|FontData"
        UltraGridColumn134.Header.Appearance = Appearance220
        resources.ApplyResources(UltraGridColumn134.Header, "UltraGridColumn134.Header")
        UltraGridColumn134.Header.VisiblePosition = 2
        UltraGridColumn134.Width = 310
        UltraGridColumn134.ForceApplyResources = "Header"
        UltraGridColumn135.Header.VisiblePosition = 3
        UltraGridColumn136.Header.VisiblePosition = 4
        UltraGridColumn137.Header.VisiblePosition = 7
        UltraGridColumn138.Header.VisiblePosition = 5
        UltraGridColumn139.Header.VisiblePosition = 6
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn132, UltraGridColumn133, UltraGridColumn134, UltraGridColumn135, UltraGridColumn136, UltraGridColumn137, UltraGridColumn138, UltraGridColumn139})
        UltraGridBand1.Header.Caption = resources.GetString("resource.Caption")
        UltraGridBand1.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        resources.ApplyResources(Appearance221.FontData, "Appearance221.FontData")
        resources.ApplyResources(Appearance221, "Appearance221")
        Appearance221.ForceApplyResources = "FontData|"
        UltraGridBand1.Override.CardAreaAppearance = Appearance221
        resources.ApplyResources(Appearance222.FontData, "Appearance222.FontData")
        resources.ApplyResources(Appearance222, "Appearance222")
        Appearance222.ForceApplyResources = "FontData|"
        UltraGridBand1.Override.CellAppearance = Appearance222
        UltraGridBand1.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        resources.ApplyResources(Appearance223.FontData, "Appearance223.FontData")
        resources.ApplyResources(Appearance223, "Appearance223")
        Appearance223.ForceApplyResources = "FontData|"
        UltraGridBand1.Override.HeaderAppearance = Appearance223
        UltraGridBand1.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[True]
        UltraGridBand1.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
        UltraGridBand1.Override.SummaryDisplayArea = Infragistics.Win.UltraWinGrid.SummaryDisplayAreas.Bottom
        resources.ApplyResources(UltraGridBand1, "UltraGridBand1")
        UltraGridColumn140.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn140.Header, "UltraGridColumn140.Header")
        UltraGridColumn140.Header.VisiblePosition = 0
        UltraGridColumn140.Width = 136
        UltraGridColumn140.ForceApplyResources = "Header"
        UltraGridColumn141.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance224, "Appearance224")
        resources.ApplyResources(Appearance224.FontData, "Appearance224.FontData")
        Appearance224.ForceApplyResources = "|FontData"
        UltraGridColumn141.CellAppearance = Appearance224
        resources.ApplyResources(UltraGridColumn141, "UltraGridColumn141")
        resources.ApplyResources(Appearance225, "Appearance225")
        resources.ApplyResources(Appearance225.FontData, "Appearance225.FontData")
        Appearance225.ForceApplyResources = "|FontData"
        UltraGridColumn141.Header.Appearance = Appearance225
        resources.ApplyResources(UltraGridColumn141.Header, "UltraGridColumn141.Header")
        UltraGridColumn141.Header.VisiblePosition = 2
        UltraGridColumn141.Width = 121
        UltraGridColumn141.ForceApplyResources = "|Header"
        UltraGridColumn142.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance226, "Appearance226")
        resources.ApplyResources(Appearance226.FontData, "Appearance226.FontData")
        Appearance226.ForceApplyResources = "|FontData"
        UltraGridColumn142.CellAppearance = Appearance226
        resources.ApplyResources(UltraGridColumn142, "UltraGridColumn142")
        resources.ApplyResources(Appearance227, "Appearance227")
        resources.ApplyResources(Appearance227.FontData, "Appearance227.FontData")
        Appearance227.ForceApplyResources = "|FontData"
        UltraGridColumn142.Header.Appearance = Appearance227
        resources.ApplyResources(UltraGridColumn142.Header, "UltraGridColumn142.Header")
        UltraGridColumn142.Header.VisiblePosition = 1
        UltraGridColumn142.Width = 64
        UltraGridColumn142.ForceApplyResources = "|Header"
        UltraGridColumn143.Header.VisiblePosition = 3
        UltraGridBand2.Columns.AddRange(New Object() {UltraGridColumn140, UltraGridColumn141, UltraGridColumn142, UltraGridColumn143})
        resources.ApplyResources(Appearance228, "Appearance228")
        resources.ApplyResources(Appearance228.FontData, "Appearance228.FontData")
        Appearance228.ForceApplyResources = "|FontData"
        UltraGridBand2.Header.Appearance = Appearance228
        UltraGridBand2.Header.Caption = resources.GetString("resource.Caption1")
        UltraGridBand2.HeaderVisible = True
        UltraGridBand2.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        resources.ApplyResources(Appearance229.FontData, "Appearance229.FontData")
        resources.ApplyResources(Appearance229, "Appearance229")
        Appearance229.ForceApplyResources = "FontData|"
        UltraGridBand2.Override.CellAppearance = Appearance229
        resources.ApplyResources(Appearance230.FontData, "Appearance230.FontData")
        resources.ApplyResources(Appearance230, "Appearance230")
        Appearance230.ForceApplyResources = "FontData|"
        UltraGridBand2.Override.HeaderAppearance = Appearance230
        UltraGridColumn144.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn144.Header, "UltraGridColumn144.Header")
        UltraGridColumn144.Header.VisiblePosition = 0
        UltraGridColumn144.Width = 162
        UltraGridColumn144.ForceApplyResources = "Header"
        UltraGridColumn145.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn145.Header, "UltraGridColumn145.Header")
        UltraGridColumn145.Header.VisiblePosition = 4
        UltraGridColumn145.ForceApplyResources = "Header"
        UltraGridColumn146.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn146.Header, "UltraGridColumn146.Header")
        UltraGridColumn146.Header.VisiblePosition = 5
        UltraGridColumn146.Width = 110
        UltraGridColumn146.ForceApplyResources = "Header"
        UltraGridColumn147.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn147.Header, "UltraGridColumn147.Header")
        UltraGridColumn147.Header.VisiblePosition = 6
        UltraGridColumn147.Width = 84
        UltraGridColumn147.ForceApplyResources = "Header"
        UltraGridColumn148.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance231, "Appearance231")
        resources.ApplyResources(Appearance231.FontData, "Appearance231.FontData")
        Appearance231.ForceApplyResources = "|FontData"
        UltraGridColumn148.CellAppearance = Appearance231
        resources.ApplyResources(UltraGridColumn148, "UltraGridColumn148")
        resources.ApplyResources(Appearance232, "Appearance232")
        resources.ApplyResources(Appearance232.FontData, "Appearance232.FontData")
        Appearance232.ForceApplyResources = "|FontData"
        UltraGridColumn148.Header.Appearance = Appearance232
        resources.ApplyResources(UltraGridColumn148.Header, "UltraGridColumn148.Header")
        UltraGridColumn148.Header.VisiblePosition = 7
        UltraGridColumn148.Width = 123
        UltraGridColumn148.ForceApplyResources = "|Header"
        UltraGridColumn149.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn149.Header, "UltraGridColumn149.Header")
        UltraGridColumn149.Header.VisiblePosition = 1
        UltraGridColumn149.Width = 93
        UltraGridColumn149.ForceApplyResources = "Header"
        UltraGridColumn150.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance233, "Appearance233")
        resources.ApplyResources(Appearance233.FontData, "Appearance233.FontData")
        Appearance233.ForceApplyResources = "|FontData"
        UltraGridColumn150.CellAppearance = Appearance233
        resources.ApplyResources(Appearance234, "Appearance234")
        resources.ApplyResources(Appearance234.FontData, "Appearance234.FontData")
        Appearance234.ForceApplyResources = "|FontData"
        UltraGridColumn150.Header.Appearance = Appearance234
        resources.ApplyResources(UltraGridColumn150.Header, "UltraGridColumn150.Header")
        UltraGridColumn150.Header.VisiblePosition = 2
        UltraGridColumn150.ForceApplyResources = "Header"
        UltraGridColumn151.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance235, "Appearance235")
        resources.ApplyResources(Appearance235.FontData, "Appearance235.FontData")
        Appearance235.ForceApplyResources = "|FontData"
        UltraGridColumn151.CellAppearance = Appearance235
        resources.ApplyResources(Appearance236, "Appearance236")
        resources.ApplyResources(Appearance236.FontData, "Appearance236.FontData")
        Appearance236.ForceApplyResources = "|FontData"
        UltraGridColumn151.Header.Appearance = Appearance236
        resources.ApplyResources(UltraGridColumn151.Header, "UltraGridColumn151.Header")
        UltraGridColumn151.Header.VisiblePosition = 3
        UltraGridColumn151.ForceApplyResources = "Header"
        UltraGridColumn152.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance237, "Appearance237")
        resources.ApplyResources(Appearance237.FontData, "Appearance237.FontData")
        Appearance237.ForceApplyResources = "|FontData"
        UltraGridColumn152.Header.Appearance = Appearance237
        resources.ApplyResources(UltraGridColumn152.Header, "UltraGridColumn152.Header")
        UltraGridColumn152.Header.VisiblePosition = 9
        UltraGridColumn152.ForceApplyResources = "Header"
        UltraGridColumn153.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance238, "Appearance238")
        resources.ApplyResources(Appearance238.FontData, "Appearance238.FontData")
        Appearance238.ForceApplyResources = "|FontData"
        UltraGridColumn153.CellAppearance = Appearance238
        resources.ApplyResources(UltraGridColumn153, "UltraGridColumn153")
        resources.ApplyResources(Appearance239, "Appearance239")
        resources.ApplyResources(Appearance239.FontData, "Appearance239.FontData")
        Appearance239.ForceApplyResources = "|FontData"
        UltraGridColumn153.Header.Appearance = Appearance239
        resources.ApplyResources(UltraGridColumn153.Header, "UltraGridColumn153.Header")
        UltraGridColumn153.Header.VisiblePosition = 10
        UltraGridColumn153.Width = 120
        UltraGridColumn153.ForceApplyResources = "|Header"
        UltraGridColumn154.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance240, "Appearance240")
        resources.ApplyResources(Appearance240.FontData, "Appearance240.FontData")
        Appearance240.ForceApplyResources = "|FontData"
        UltraGridColumn154.CellAppearance = Appearance240
        resources.ApplyResources(UltraGridColumn154, "UltraGridColumn154")
        resources.ApplyResources(Appearance241, "Appearance241")
        resources.ApplyResources(Appearance241.FontData, "Appearance241.FontData")
        Appearance241.ForceApplyResources = "|FontData"
        UltraGridColumn154.Header.Appearance = Appearance241
        resources.ApplyResources(UltraGridColumn154.Header, "UltraGridColumn154.Header")
        UltraGridColumn154.Header.VisiblePosition = 8
        UltraGridColumn154.Width = 136
        UltraGridColumn154.ForceApplyResources = "|Header"
        UltraGridColumn155.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance242, "Appearance242")
        resources.ApplyResources(Appearance242.FontData, "Appearance242.FontData")
        Appearance242.ForceApplyResources = "|FontData"
        UltraGridColumn155.CellAppearance = Appearance242
        resources.ApplyResources(Appearance243, "Appearance243")
        resources.ApplyResources(Appearance243.FontData, "Appearance243.FontData")
        Appearance243.ForceApplyResources = "|FontData"
        UltraGridColumn155.Header.Appearance = Appearance243
        resources.ApplyResources(UltraGridColumn155.Header, "UltraGridColumn155.Header")
        UltraGridColumn155.Header.VisiblePosition = 11
        UltraGridColumn155.ForceApplyResources = "Header"
        UltraGridColumn156.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance244, "Appearance244")
        resources.ApplyResources(Appearance244.FontData, "Appearance244.FontData")
        Appearance244.ForceApplyResources = "|FontData"
        UltraGridColumn156.CellAppearance = Appearance244
        resources.ApplyResources(UltraGridColumn156, "UltraGridColumn156")
        resources.ApplyResources(Appearance245, "Appearance245")
        resources.ApplyResources(Appearance245.FontData, "Appearance245.FontData")
        Appearance245.ForceApplyResources = "|FontData"
        UltraGridColumn156.Header.Appearance = Appearance245
        resources.ApplyResources(UltraGridColumn156.Header, "UltraGridColumn156.Header")
        UltraGridColumn156.Header.VisiblePosition = 12
        UltraGridColumn156.Width = 93
        UltraGridColumn156.ForceApplyResources = "|Header"
        UltraGridColumn157.Header.VisiblePosition = 13
        UltraGridColumn158.Header.VisiblePosition = 14
        UltraGridColumn159.Header.VisiblePosition = 15
        UltraGridBand3.Columns.AddRange(New Object() {UltraGridColumn144, UltraGridColumn145, UltraGridColumn146, UltraGridColumn147, UltraGridColumn148, UltraGridColumn149, UltraGridColumn150, UltraGridColumn151, UltraGridColumn152, UltraGridColumn153, UltraGridColumn154, UltraGridColumn155, UltraGridColumn156, UltraGridColumn157, UltraGridColumn158, UltraGridColumn159})
        Appearance246.BackColor = System.Drawing.Color.LightBlue
        resources.ApplyResources(Appearance246, "Appearance246")
        resources.ApplyResources(Appearance246.FontData, "Appearance246.FontData")
        Appearance246.ForceApplyResources = "|FontData"
        UltraGridBand3.Header.Appearance = Appearance246
        UltraGridBand3.Header.Caption = resources.GetString("resource.Caption2")
        UltraGridBand3.HeaderVisible = True
        UltraGridBand3.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        resources.ApplyResources(Appearance247.FontData, "Appearance247.FontData")
        resources.ApplyResources(Appearance247, "Appearance247")
        Appearance247.ForceApplyResources = "FontData|"
        UltraGridBand3.Override.CellAppearance = Appearance247
        resources.ApplyResources(Appearance248.FontData, "Appearance248.FontData")
        resources.ApplyResources(Appearance248, "Appearance248")
        Appearance248.ForceApplyResources = "FontData|"
        UltraGridBand3.Override.HeaderAppearance = Appearance248
        resources.ApplyResources(Appearance249.FontData, "Appearance249.FontData")
        resources.ApplyResources(Appearance249, "Appearance249")
        Appearance249.ForceApplyResources = "FontData|"
        SummarySettings1.Appearance = Appearance249
        SummarySettings1.DisplayFormat = "{0:#,##0}"
        resources.ApplyResources(Appearance250.FontData, "Appearance250.FontData")
        resources.ApplyResources(Appearance250, "Appearance250")
        Appearance250.ForceApplyResources = "FontData|"
        SummarySettings1.GroupBySummaryValueAppearance = Appearance250
        resources.ApplyResources(Appearance251.FontData, "Appearance251.FontData")
        resources.ApplyResources(Appearance251, "Appearance251")
        Appearance251.ForceApplyResources = "FontData|"
        SummarySettings2.Appearance = Appearance251
        SummarySettings2.DisplayFormat = "{0:#,##0}"
        resources.ApplyResources(Appearance252.FontData, "Appearance252.FontData")
        resources.ApplyResources(Appearance252, "Appearance252")
        Appearance252.ForceApplyResources = "FontData|"
        SummarySettings2.GroupBySummaryValueAppearance = Appearance252
        resources.ApplyResources(Appearance253.FontData, "Appearance253.FontData")
        resources.ApplyResources(Appearance253, "Appearance253")
        Appearance253.ForceApplyResources = "FontData|"
        SummarySettings3.Appearance = Appearance253
        SummarySettings3.DisplayFormat = "{0:#,##0}"
        resources.ApplyResources(Appearance254.FontData, "Appearance254.FontData")
        resources.ApplyResources(Appearance254, "Appearance254")
        Appearance254.ForceApplyResources = "FontData|"
        SummarySettings3.GroupBySummaryValueAppearance = Appearance254
        resources.ApplyResources(Appearance255.FontData, "Appearance255.FontData")
        resources.ApplyResources(Appearance255, "Appearance255")
        Appearance255.ForceApplyResources = "FontData|"
        SummarySettings4.Appearance = Appearance255
        SummarySettings4.DisplayFormat = "{0:#,##0}"
        resources.ApplyResources(Appearance256.FontData, "Appearance256.FontData")
        resources.ApplyResources(Appearance256, "Appearance256")
        Appearance256.ForceApplyResources = "FontData|"
        SummarySettings4.GroupBySummaryValueAppearance = Appearance256
        resources.ApplyResources(Appearance257.FontData, "Appearance257.FontData")
        resources.ApplyResources(Appearance257, "Appearance257")
        Appearance257.ForceApplyResources = "FontData|"
        SummarySettings5.Appearance = Appearance257
        SummarySettings5.DisplayFormat = "{0:#,##0}"
        resources.ApplyResources(Appearance258.FontData, "Appearance258.FontData")
        resources.ApplyResources(Appearance258, "Appearance258")
        Appearance258.ForceApplyResources = "FontData|"
        SummarySettings5.GroupBySummaryValueAppearance = Appearance258
        resources.ApplyResources(Appearance422.FontData, "Appearance422.FontData")
        resources.ApplyResources(Appearance422, "Appearance422")
        Appearance422.ForceApplyResources = "FontData|"
        SummarySettings6.Appearance = Appearance422
        SummarySettings6.DisplayFormat = "{0:#,##0}"
        resources.ApplyResources(Appearance423.FontData, "Appearance423.FontData")
        resources.ApplyResources(Appearance423, "Appearance423")
        Appearance423.ForceApplyResources = "FontData|"
        SummarySettings6.GroupBySummaryValueAppearance = Appearance423
        UltraGridBand3.Summaries.AddRange(New Infragistics.Win.UltraWinGrid.SummarySettings() {SummarySettings1, SummarySettings2, SummarySettings3, SummarySettings4, SummarySettings5, SummarySettings6})
        UltraGridColumn160.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn160.Header, "UltraGridColumn160.Header")
        UltraGridColumn160.Header.VisiblePosition = 0
        UltraGridColumn160.Width = 62
        UltraGridColumn160.ForceApplyResources = "Header"
        UltraGridColumn161.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn161.Header, "UltraGridColumn161.Header")
        UltraGridColumn161.Header.VisiblePosition = 1
        UltraGridColumn161.Width = 96
        UltraGridColumn161.ForceApplyResources = "Header"
        UltraGridColumn162.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn162.Header, "UltraGridColumn162.Header")
        UltraGridColumn162.Header.VisiblePosition = 2
        UltraGridColumn162.Width = 192
        UltraGridColumn162.ForceApplyResources = "Header"
        UltraGridColumn163.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance259, "Appearance259")
        resources.ApplyResources(Appearance259.FontData, "Appearance259.FontData")
        Appearance259.ForceApplyResources = "|FontData"
        UltraGridColumn163.CellAppearance = Appearance259
        resources.ApplyResources(UltraGridColumn163, "UltraGridColumn163")
        resources.ApplyResources(Appearance260, "Appearance260")
        resources.ApplyResources(Appearance260.FontData, "Appearance260.FontData")
        Appearance260.ForceApplyResources = "|FontData"
        UltraGridColumn163.Header.Appearance = Appearance260
        resources.ApplyResources(UltraGridColumn163.Header, "UltraGridColumn163.Header")
        UltraGridColumn163.Header.VisiblePosition = 3
        UltraGridColumn163.Width = 85
        UltraGridColumn163.ForceApplyResources = "|Header"
        UltraGridColumn164.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance261, "Appearance261")
        resources.ApplyResources(Appearance261.FontData, "Appearance261.FontData")
        Appearance261.ForceApplyResources = "|FontData"
        UltraGridColumn164.CellAppearance = Appearance261
        resources.ApplyResources(UltraGridColumn164, "UltraGridColumn164")
        resources.ApplyResources(Appearance262, "Appearance262")
        resources.ApplyResources(Appearance262.FontData, "Appearance262.FontData")
        Appearance262.ForceApplyResources = "|FontData"
        UltraGridColumn164.Header.Appearance = Appearance262
        resources.ApplyResources(UltraGridColumn164.Header, "UltraGridColumn164.Header")
        UltraGridColumn164.Header.VisiblePosition = 4
        UltraGridColumn164.Width = 99
        UltraGridColumn164.ForceApplyResources = "|Header"
        UltraGridColumn165.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance263, "Appearance263")
        resources.ApplyResources(Appearance263.FontData, "Appearance263.FontData")
        Appearance263.ForceApplyResources = "|FontData"
        UltraGridColumn165.CellAppearance = Appearance263
        resources.ApplyResources(UltraGridColumn165, "UltraGridColumn165")
        resources.ApplyResources(Appearance264, "Appearance264")
        resources.ApplyResources(Appearance264.FontData, "Appearance264.FontData")
        Appearance264.ForceApplyResources = "|FontData"
        UltraGridColumn165.Header.Appearance = Appearance264
        resources.ApplyResources(UltraGridColumn165.Header, "UltraGridColumn165.Header")
        UltraGridColumn165.Header.VisiblePosition = 6
        UltraGridColumn165.Width = 82
        UltraGridColumn165.ForceApplyResources = "|Header"
        UltraGridColumn166.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance265, "Appearance265")
        resources.ApplyResources(Appearance265.FontData, "Appearance265.FontData")
        Appearance265.ForceApplyResources = "|FontData"
        UltraGridColumn166.CellAppearance = Appearance265
        resources.ApplyResources(UltraGridColumn166, "UltraGridColumn166")
        resources.ApplyResources(Appearance266, "Appearance266")
        resources.ApplyResources(Appearance266.FontData, "Appearance266.FontData")
        Appearance266.ForceApplyResources = "|FontData"
        UltraGridColumn166.Header.Appearance = Appearance266
        resources.ApplyResources(UltraGridColumn166.Header, "UltraGridColumn166.Header")
        UltraGridColumn166.Header.VisiblePosition = 7
        UltraGridColumn166.ForceApplyResources = "|Header"
        UltraGridColumn167.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance267, "Appearance267")
        resources.ApplyResources(Appearance267.FontData, "Appearance267.FontData")
        Appearance267.ForceApplyResources = "|FontData"
        UltraGridColumn167.CellAppearance = Appearance267
        resources.ApplyResources(UltraGridColumn167, "UltraGridColumn167")
        resources.ApplyResources(Appearance268, "Appearance268")
        resources.ApplyResources(Appearance268.FontData, "Appearance268.FontData")
        Appearance268.ForceApplyResources = "|FontData"
        UltraGridColumn167.Header.Appearance = Appearance268
        resources.ApplyResources(UltraGridColumn167.Header, "UltraGridColumn167.Header")
        UltraGridColumn167.Header.VisiblePosition = 8
        UltraGridColumn167.Width = 126
        UltraGridColumn167.ForceApplyResources = "|Header"
        UltraGridColumn168.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance269, "Appearance269")
        resources.ApplyResources(Appearance269.FontData, "Appearance269.FontData")
        Appearance269.ForceApplyResources = "|FontData"
        UltraGridColumn168.CellAppearance = Appearance269
        resources.ApplyResources(UltraGridColumn168, "UltraGridColumn168")
        resources.ApplyResources(Appearance270, "Appearance270")
        resources.ApplyResources(Appearance270.FontData, "Appearance270.FontData")
        Appearance270.ForceApplyResources = "|FontData"
        UltraGridColumn168.Header.Appearance = Appearance270
        resources.ApplyResources(UltraGridColumn168.Header, "UltraGridColumn168.Header")
        UltraGridColumn168.Header.VisiblePosition = 10
        UltraGridColumn168.Width = 75
        UltraGridColumn168.ForceApplyResources = "|Header"
        UltraGridColumn169.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance271, "Appearance271")
        resources.ApplyResources(Appearance271.FontData, "Appearance271.FontData")
        Appearance271.ForceApplyResources = "|FontData"
        UltraGridColumn169.CellAppearance = Appearance271
        resources.ApplyResources(UltraGridColumn169, "UltraGridColumn169")
        resources.ApplyResources(Appearance272, "Appearance272")
        resources.ApplyResources(Appearance272.FontData, "Appearance272.FontData")
        Appearance272.ForceApplyResources = "|FontData"
        UltraGridColumn169.Header.Appearance = Appearance272
        resources.ApplyResources(UltraGridColumn169.Header, "UltraGridColumn169.Header")
        UltraGridColumn169.Header.VisiblePosition = 9
        UltraGridColumn169.Width = 82
        UltraGridColumn169.ForceApplyResources = "|Header"
        UltraGridColumn170.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance273, "Appearance273")
        resources.ApplyResources(Appearance273.FontData, "Appearance273.FontData")
        Appearance273.ForceApplyResources = "|FontData"
        UltraGridColumn170.CellAppearance = Appearance273
        resources.ApplyResources(UltraGridColumn170, "UltraGridColumn170")
        resources.ApplyResources(Appearance274, "Appearance274")
        resources.ApplyResources(Appearance274.FontData, "Appearance274.FontData")
        Appearance274.ForceApplyResources = "|FontData"
        UltraGridColumn170.Header.Appearance = Appearance274
        resources.ApplyResources(UltraGridColumn170.Header, "UltraGridColumn170.Header")
        UltraGridColumn170.Header.VisiblePosition = 11
        UltraGridColumn170.Width = 102
        UltraGridColumn170.ForceApplyResources = "|Header"
        UltraGridColumn171.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance275, "Appearance275")
        resources.ApplyResources(Appearance275.FontData, "Appearance275.FontData")
        Appearance275.ForceApplyResources = "|FontData"
        UltraGridColumn171.CellAppearance = Appearance275
        resources.ApplyResources(UltraGridColumn171, "UltraGridColumn171")
        resources.ApplyResources(Appearance276, "Appearance276")
        resources.ApplyResources(Appearance276.FontData, "Appearance276.FontData")
        Appearance276.ForceApplyResources = "|FontData"
        UltraGridColumn171.Header.Appearance = Appearance276
        resources.ApplyResources(UltraGridColumn171.Header, "UltraGridColumn171.Header")
        UltraGridColumn171.Header.VisiblePosition = 12
        UltraGridColumn171.Width = 72
        UltraGridColumn171.ForceApplyResources = "|Header"
        UltraGridColumn172.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance277, "Appearance277")
        resources.ApplyResources(Appearance277.FontData, "Appearance277.FontData")
        Appearance277.ForceApplyResources = "|FontData"
        UltraGridColumn172.CellAppearance = Appearance277
        UltraGridColumn172.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.EditAndSelectText
        resources.ApplyResources(UltraGridColumn172, "UltraGridColumn172")
        resources.ApplyResources(Appearance278, "Appearance278")
        resources.ApplyResources(Appearance278.FontData, "Appearance278.FontData")
        Appearance278.ForceApplyResources = "|FontData"
        UltraGridColumn172.Header.Appearance = Appearance278
        resources.ApplyResources(UltraGridColumn172.Header, "UltraGridColumn172.Header")
        UltraGridColumn172.Header.VisiblePosition = 14
        UltraGridColumn172.Width = 74
        UltraGridColumn172.ForceApplyResources = "|Header"
        UltraGridColumn173.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn173.Header, "UltraGridColumn173.Header")
        UltraGridColumn173.Header.VisiblePosition = 5
        UltraGridColumn173.Hidden = True
        UltraGridColumn173.Width = 117
        UltraGridColumn173.ForceApplyResources = "Header"
        UltraGridColumn174.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn174.Header, "UltraGridColumn174.Header")
        UltraGridColumn174.Header.VisiblePosition = 23
        UltraGridColumn174.Width = 83
        UltraGridColumn174.ForceApplyResources = "Header"
        UltraGridColumn175.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance279.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(170, Byte), Integer))
        resources.ApplyResources(Appearance279, "Appearance279")
        resources.ApplyResources(Appearance279.FontData, "Appearance279.FontData")
        Appearance279.ForceApplyResources = "|FontData"
        UltraGridColumn175.CellAppearance = Appearance279
        resources.ApplyResources(UltraGridColumn175, "UltraGridColumn175")
        resources.ApplyResources(Appearance280, "Appearance280")
        resources.ApplyResources(Appearance280.FontData, "Appearance280.FontData")
        Appearance280.ForceApplyResources = "|FontData"
        UltraGridColumn175.Header.Appearance = Appearance280
        resources.ApplyResources(UltraGridColumn175.Header, "UltraGridColumn175.Header")
        UltraGridColumn175.Header.VisiblePosition = 15
        UltraGridColumn175.Width = 93
        UltraGridColumn175.ForceApplyResources = "|Header"
        UltraGridColumn176.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance281.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(170, Byte), Integer))
        resources.ApplyResources(Appearance281, "Appearance281")
        resources.ApplyResources(Appearance281.FontData, "Appearance281.FontData")
        Appearance281.ForceApplyResources = "|FontData"
        UltraGridColumn176.CellAppearance = Appearance281
        resources.ApplyResources(UltraGridColumn176, "UltraGridColumn176")
        resources.ApplyResources(Appearance282, "Appearance282")
        resources.ApplyResources(Appearance282.FontData, "Appearance282.FontData")
        Appearance282.ForceApplyResources = "|FontData"
        UltraGridColumn176.Header.Appearance = Appearance282
        resources.ApplyResources(UltraGridColumn176.Header, "UltraGridColumn176.Header")
        UltraGridColumn176.Header.VisiblePosition = 16
        UltraGridColumn176.Width = 74
        UltraGridColumn176.ForceApplyResources = "|Header"
        UltraGridColumn177.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance283, "Appearance283")
        resources.ApplyResources(Appearance283.FontData, "Appearance283.FontData")
        Appearance283.ForceApplyResources = "|FontData"
        UltraGridColumn177.CellAppearance = Appearance283
        resources.ApplyResources(UltraGridColumn177, "UltraGridColumn177")
        resources.ApplyResources(Appearance284, "Appearance284")
        resources.ApplyResources(Appearance284.FontData, "Appearance284.FontData")
        Appearance284.ForceApplyResources = "|FontData"
        UltraGridColumn177.Header.Appearance = Appearance284
        resources.ApplyResources(UltraGridColumn177.Header, "UltraGridColumn177.Header")
        UltraGridColumn177.Header.VisiblePosition = 24
        UltraGridColumn177.Width = 94
        UltraGridColumn177.ForceApplyResources = "|Header"
        UltraGridColumn178.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance285.BackColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        resources.ApplyResources(Appearance285, "Appearance285")
        resources.ApplyResources(Appearance285.FontData, "Appearance285.FontData")
        Appearance285.ForceApplyResources = "|FontData"
        UltraGridColumn178.CellAppearance = Appearance285
        resources.ApplyResources(Appearance286, "Appearance286")
        resources.ApplyResources(Appearance286.FontData, "Appearance286.FontData")
        Appearance286.ForceApplyResources = "|FontData"
        UltraGridColumn178.Header.Appearance = Appearance286
        resources.ApplyResources(UltraGridColumn178.Header, "UltraGridColumn178.Header")
        UltraGridColumn178.Header.VisiblePosition = 17
        UltraGridColumn178.Width = 66
        UltraGridColumn178.ForceApplyResources = "Header"
        UltraGridColumn179.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance287.BackColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        resources.ApplyResources(Appearance287, "Appearance287")
        resources.ApplyResources(Appearance287.FontData, "Appearance287.FontData")
        Appearance287.ForceApplyResources = "|FontData"
        UltraGridColumn179.CellAppearance = Appearance287
        resources.ApplyResources(Appearance288, "Appearance288")
        resources.ApplyResources(Appearance288.FontData, "Appearance288.FontData")
        Appearance288.ForceApplyResources = "|FontData"
        UltraGridColumn179.Header.Appearance = Appearance288
        resources.ApplyResources(UltraGridColumn179.Header, "UltraGridColumn179.Header")
        UltraGridColumn179.Header.VisiblePosition = 18
        UltraGridColumn179.Width = 85
        UltraGridColumn179.ForceApplyResources = "Header"
        UltraGridColumn180.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance289.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(255, Byte), Integer))
        resources.ApplyResources(Appearance289, "Appearance289")
        resources.ApplyResources(Appearance289.FontData, "Appearance289.FontData")
        Appearance289.ForceApplyResources = "|FontData"
        UltraGridColumn180.CellAppearance = Appearance289
        resources.ApplyResources(Appearance290, "Appearance290")
        resources.ApplyResources(Appearance290.FontData, "Appearance290.FontData")
        Appearance290.ForceApplyResources = "|FontData"
        UltraGridColumn180.Header.Appearance = Appearance290
        resources.ApplyResources(UltraGridColumn180.Header, "UltraGridColumn180.Header")
        UltraGridColumn180.Header.VisiblePosition = 19
        UltraGridColumn180.Width = 91
        UltraGridColumn180.ForceApplyResources = "Header"
        UltraGridColumn181.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance291.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(255, Byte), Integer))
        resources.ApplyResources(Appearance291, "Appearance291")
        resources.ApplyResources(Appearance291.FontData, "Appearance291.FontData")
        Appearance291.ForceApplyResources = "|FontData"
        UltraGridColumn181.CellAppearance = Appearance291
        resources.ApplyResources(Appearance292, "Appearance292")
        resources.ApplyResources(Appearance292.FontData, "Appearance292.FontData")
        Appearance292.ForceApplyResources = "|FontData"
        UltraGridColumn181.Header.Appearance = Appearance292
        resources.ApplyResources(UltraGridColumn181.Header, "UltraGridColumn181.Header")
        UltraGridColumn181.Header.VisiblePosition = 20
        UltraGridColumn181.Width = 93
        UltraGridColumn181.ForceApplyResources = "Header"
        UltraGridColumn182.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance293.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        resources.ApplyResources(Appearance293, "Appearance293")
        resources.ApplyResources(Appearance293.FontData, "Appearance293.FontData")
        Appearance293.ForceApplyResources = "|FontData"
        UltraGridColumn182.CellAppearance = Appearance293
        resources.ApplyResources(Appearance294, "Appearance294")
        resources.ApplyResources(Appearance294.FontData, "Appearance294.FontData")
        Appearance294.ForceApplyResources = "|FontData"
        UltraGridColumn182.Header.Appearance = Appearance294
        resources.ApplyResources(UltraGridColumn182.Header, "UltraGridColumn182.Header")
        UltraGridColumn182.Header.VisiblePosition = 21
        UltraGridColumn182.Width = 54
        UltraGridColumn182.ForceApplyResources = "Header"
        UltraGridColumn183.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance295.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        resources.ApplyResources(Appearance295, "Appearance295")
        resources.ApplyResources(Appearance295.FontData, "Appearance295.FontData")
        Appearance295.ForceApplyResources = "|FontData"
        UltraGridColumn183.CellAppearance = Appearance295
        resources.ApplyResources(Appearance296, "Appearance296")
        resources.ApplyResources(Appearance296.FontData, "Appearance296.FontData")
        Appearance296.ForceApplyResources = "|FontData"
        UltraGridColumn183.Header.Appearance = Appearance296
        resources.ApplyResources(UltraGridColumn183.Header, "UltraGridColumn183.Header")
        UltraGridColumn183.Header.VisiblePosition = 22
        UltraGridColumn183.Width = 76
        UltraGridColumn183.ForceApplyResources = "Header"
        UltraGridColumn184.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance297, "Appearance297")
        resources.ApplyResources(Appearance297.FontData, "Appearance297.FontData")
        Appearance297.ForceApplyResources = "|FontData"
        UltraGridColumn184.CellAppearance = Appearance297
        resources.ApplyResources(UltraGridColumn184, "UltraGridColumn184")
        resources.ApplyResources(Appearance298, "Appearance298")
        resources.ApplyResources(Appearance298.FontData, "Appearance298.FontData")
        Appearance298.ForceApplyResources = "|FontData"
        UltraGridColumn184.Header.Appearance = Appearance298
        resources.ApplyResources(UltraGridColumn184.Header, "UltraGridColumn184.Header")
        UltraGridColumn184.Header.VisiblePosition = 13
        UltraGridColumn184.Width = 73
        UltraGridColumn184.ForceApplyResources = "|Header"
        UltraGridBand4.Columns.AddRange(New Object() {UltraGridColumn160, UltraGridColumn161, UltraGridColumn162, UltraGridColumn163, UltraGridColumn164, UltraGridColumn165, UltraGridColumn166, UltraGridColumn167, UltraGridColumn168, UltraGridColumn169, UltraGridColumn170, UltraGridColumn171, UltraGridColumn172, UltraGridColumn173, UltraGridColumn174, UltraGridColumn175, UltraGridColumn176, UltraGridColumn177, UltraGridColumn178, UltraGridColumn179, UltraGridColumn180, UltraGridColumn181, UltraGridColumn182, UltraGridColumn183, UltraGridColumn184})
        Appearance299.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(170, Byte), Integer))
        resources.ApplyResources(Appearance299, "Appearance299")
        resources.ApplyResources(Appearance299.FontData, "Appearance299.FontData")
        Appearance299.ForceApplyResources = "|FontData"
        UltraGridBand4.Header.Appearance = Appearance299
        UltraGridBand4.Header.Caption = resources.GetString("resource.Caption3")
        UltraGridBand4.HeaderVisible = True
        UltraGridBand4.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        resources.ApplyResources(Appearance300.FontData, "Appearance300.FontData")
        resources.ApplyResources(Appearance300, "Appearance300")
        Appearance300.ForceApplyResources = "FontData|"
        UltraGridBand4.Override.CellAppearance = Appearance300
        resources.ApplyResources(Appearance301.FontData, "Appearance301.FontData")
        resources.ApplyResources(Appearance301, "Appearance301")
        Appearance301.ForceApplyResources = "FontData|"
        UltraGridBand4.Override.HeaderAppearance = Appearance301
        resources.ApplyResources(Appearance302.FontData, "Appearance302.FontData")
        resources.ApplyResources(Appearance302, "Appearance302")
        Appearance302.ForceApplyResources = "FontData|"
        SummarySettings7.Appearance = Appearance302
        SummarySettings7.DisplayFormat = "{0:#,##0}"
        resources.ApplyResources(Appearance303.FontData, "Appearance303.FontData")
        resources.ApplyResources(Appearance303, "Appearance303")
        Appearance303.ForceApplyResources = "FontData|"
        SummarySettings7.GroupBySummaryValueAppearance = Appearance303
        resources.ApplyResources(Appearance304.FontData, "Appearance304.FontData")
        resources.ApplyResources(Appearance304, "Appearance304")
        Appearance304.ForceApplyResources = "FontData|"
        SummarySettings8.Appearance = Appearance304
        SummarySettings8.DisplayFormat = "{0:#,##0}"
        resources.ApplyResources(Appearance305.FontData, "Appearance305.FontData")
        resources.ApplyResources(Appearance305, "Appearance305")
        Appearance305.ForceApplyResources = "FontData|"
        SummarySettings8.GroupBySummaryValueAppearance = Appearance305
        resources.ApplyResources(Appearance306.FontData, "Appearance306.FontData")
        resources.ApplyResources(Appearance306, "Appearance306")
        Appearance306.ForceApplyResources = "FontData|"
        SummarySettings9.Appearance = Appearance306
        SummarySettings9.DisplayFormat = "{0:#,##0}"
        resources.ApplyResources(Appearance307.FontData, "Appearance307.FontData")
        resources.ApplyResources(Appearance307, "Appearance307")
        Appearance307.ForceApplyResources = "FontData|"
        SummarySettings9.GroupBySummaryValueAppearance = Appearance307
        resources.ApplyResources(Appearance308.FontData, "Appearance308.FontData")
        resources.ApplyResources(Appearance308, "Appearance308")
        Appearance308.ForceApplyResources = "FontData|"
        SummarySettings10.Appearance = Appearance308
        SummarySettings10.DisplayFormat = "{0:#,##0}"
        resources.ApplyResources(Appearance309.FontData, "Appearance309.FontData")
        resources.ApplyResources(Appearance309, "Appearance309")
        Appearance309.ForceApplyResources = "FontData|"
        SummarySettings10.GroupBySummaryValueAppearance = Appearance309
        resources.ApplyResources(Appearance310.FontData, "Appearance310.FontData")
        resources.ApplyResources(Appearance310, "Appearance310")
        Appearance310.ForceApplyResources = "FontData|"
        SummarySettings11.Appearance = Appearance310
        SummarySettings11.DisplayFormat = "{0:#,##0}"
        resources.ApplyResources(Appearance311.FontData, "Appearance311.FontData")
        resources.ApplyResources(Appearance311, "Appearance311")
        Appearance311.ForceApplyResources = "FontData|"
        SummarySettings11.GroupBySummaryValueAppearance = Appearance311
        resources.ApplyResources(Appearance312.FontData, "Appearance312.FontData")
        resources.ApplyResources(Appearance312, "Appearance312")
        Appearance312.ForceApplyResources = "FontData|"
        SummarySettings12.Appearance = Appearance312
        SummarySettings12.DisplayFormat = "{0:#,##0}"
        resources.ApplyResources(Appearance313.FontData, "Appearance313.FontData")
        resources.ApplyResources(Appearance313, "Appearance313")
        Appearance313.ForceApplyResources = "FontData|"
        SummarySettings12.GroupBySummaryValueAppearance = Appearance313
        resources.ApplyResources(Appearance314.FontData, "Appearance314.FontData")
        resources.ApplyResources(Appearance314, "Appearance314")
        Appearance314.ForceApplyResources = "FontData|"
        SummarySettings13.Appearance = Appearance314
        SummarySettings13.DisplayFormat = "{0:#,##0}"
        resources.ApplyResources(Appearance315.FontData, "Appearance315.FontData")
        resources.ApplyResources(Appearance315, "Appearance315")
        Appearance315.ForceApplyResources = "FontData|"
        SummarySettings13.GroupBySummaryValueAppearance = Appearance315
        UltraGridBand4.Summaries.AddRange(New Infragistics.Win.UltraWinGrid.SummarySettings() {SummarySettings7, SummarySettings8, SummarySettings9, SummarySettings10, SummarySettings11, SummarySettings12, SummarySettings13})
        UltraGridColumn185.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn185.Header, "UltraGridColumn185.Header")
        UltraGridColumn185.Header.VisiblePosition = 0
        UltraGridColumn185.Width = 136
        UltraGridColumn185.ForceApplyResources = "Header"
        UltraGridColumn186.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn186.Header, "UltraGridColumn186.Header")
        UltraGridColumn186.Header.VisiblePosition = 1
        UltraGridColumn186.Width = 117
        UltraGridColumn186.ForceApplyResources = "Header"
        UltraGridColumn187.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn187.Header, "UltraGridColumn187.Header")
        UltraGridColumn187.Header.VisiblePosition = 2
        UltraGridColumn187.Width = 117
        UltraGridColumn187.ForceApplyResources = "Header"
        UltraGridColumn188.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance316, "Appearance316")
        resources.ApplyResources(Appearance316.FontData, "Appearance316.FontData")
        Appearance316.ForceApplyResources = "|FontData"
        UltraGridColumn188.CellAppearance = Appearance316
        resources.ApplyResources(Appearance317, "Appearance317")
        resources.ApplyResources(Appearance317.FontData, "Appearance317.FontData")
        Appearance317.ForceApplyResources = "|FontData"
        UltraGridColumn188.Header.Appearance = Appearance317
        resources.ApplyResources(UltraGridColumn188.Header, "UltraGridColumn188.Header")
        UltraGridColumn188.Header.VisiblePosition = 3
        UltraGridColumn188.Width = 117
        UltraGridColumn188.ForceApplyResources = "Header"
        UltraGridColumn189.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance318, "Appearance318")
        resources.ApplyResources(Appearance318.FontData, "Appearance318.FontData")
        Appearance318.ForceApplyResources = "|FontData"
        UltraGridColumn189.CellAppearance = Appearance318
        resources.ApplyResources(UltraGridColumn189, "UltraGridColumn189")
        resources.ApplyResources(Appearance319, "Appearance319")
        resources.ApplyResources(Appearance319.FontData, "Appearance319.FontData")
        Appearance319.ForceApplyResources = "|FontData"
        UltraGridColumn189.Header.Appearance = Appearance319
        resources.ApplyResources(UltraGridColumn189.Header, "UltraGridColumn189.Header")
        UltraGridColumn189.Header.VisiblePosition = 4
        UltraGridColumn189.Width = 117
        UltraGridColumn189.ForceApplyResources = "|Header"
        UltraGridColumn190.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn190.Header, "UltraGridColumn190.Header")
        UltraGridColumn190.Header.VisiblePosition = 5
        UltraGridColumn190.Width = 118
        UltraGridColumn190.ForceApplyResources = "Header"
        UltraGridColumn191.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance320, "Appearance320")
        resources.ApplyResources(Appearance320.FontData, "Appearance320.FontData")
        Appearance320.ForceApplyResources = "|FontData"
        UltraGridColumn191.CellAppearance = Appearance320
        resources.ApplyResources(Appearance321, "Appearance321")
        resources.ApplyResources(Appearance321.FontData, "Appearance321.FontData")
        Appearance321.ForceApplyResources = "|FontData"
        UltraGridColumn191.Header.Appearance = Appearance321
        resources.ApplyResources(UltraGridColumn191.Header, "UltraGridColumn191.Header")
        UltraGridColumn191.Header.VisiblePosition = 6
        UltraGridColumn191.ForceApplyResources = "Header"
        UltraGridColumn192.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance322, "Appearance322")
        resources.ApplyResources(Appearance322.FontData, "Appearance322.FontData")
        Appearance322.ForceApplyResources = "|FontData"
        UltraGridColumn192.CellAppearance = Appearance322
        resources.ApplyResources(Appearance323, "Appearance323")
        resources.ApplyResources(Appearance323.FontData, "Appearance323.FontData")
        Appearance323.ForceApplyResources = "|FontData"
        UltraGridColumn192.Header.Appearance = Appearance323
        resources.ApplyResources(UltraGridColumn192.Header, "UltraGridColumn192.Header")
        UltraGridColumn192.Header.VisiblePosition = 10
        UltraGridColumn192.Width = 102
        UltraGridColumn192.ForceApplyResources = "Header"
        UltraGridColumn193.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance324, "Appearance324")
        resources.ApplyResources(Appearance324.FontData, "Appearance324.FontData")
        Appearance324.ForceApplyResources = "|FontData"
        UltraGridColumn193.CellAppearance = Appearance324
        resources.ApplyResources(UltraGridColumn193, "UltraGridColumn193")
        resources.ApplyResources(Appearance325, "Appearance325")
        resources.ApplyResources(Appearance325.FontData, "Appearance325.FontData")
        Appearance325.ForceApplyResources = "|FontData"
        UltraGridColumn193.Header.Appearance = Appearance325
        resources.ApplyResources(UltraGridColumn193.Header, "UltraGridColumn193.Header")
        UltraGridColumn193.Header.VisiblePosition = 7
        UltraGridColumn193.Width = 91
        UltraGridColumn193.ForceApplyResources = "|Header"
        UltraGridColumn194.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance326, "Appearance326")
        resources.ApplyResources(Appearance326.FontData, "Appearance326.FontData")
        Appearance326.ForceApplyResources = "|FontData"
        UltraGridColumn194.CellAppearance = Appearance326
        resources.ApplyResources(UltraGridColumn194, "UltraGridColumn194")
        resources.ApplyResources(Appearance327, "Appearance327")
        resources.ApplyResources(Appearance327.FontData, "Appearance327.FontData")
        Appearance327.ForceApplyResources = "|FontData"
        UltraGridColumn194.Header.Appearance = Appearance327
        resources.ApplyResources(UltraGridColumn194.Header, "UltraGridColumn194.Header")
        UltraGridColumn194.Header.VisiblePosition = 9
        UltraGridColumn194.Width = 96
        UltraGridColumn194.ForceApplyResources = "|Header"
        UltraGridColumn195.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance328, "Appearance328")
        resources.ApplyResources(Appearance328.FontData, "Appearance328.FontData")
        Appearance328.ForceApplyResources = "|FontData"
        UltraGridColumn195.Header.Appearance = Appearance328
        resources.ApplyResources(UltraGridColumn195.Header, "UltraGridColumn195.Header")
        UltraGridColumn195.Header.VisiblePosition = 12
        UltraGridColumn195.ForceApplyResources = "Header"
        UltraGridColumn196.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance329, "Appearance329")
        resources.ApplyResources(Appearance329.FontData, "Appearance329.FontData")
        Appearance329.ForceApplyResources = "|FontData"
        UltraGridColumn196.CellAppearance = Appearance329
        resources.ApplyResources(Appearance330, "Appearance330")
        resources.ApplyResources(Appearance330.FontData, "Appearance330.FontData")
        Appearance330.ForceApplyResources = "|FontData"
        UltraGridColumn196.Header.Appearance = Appearance330
        resources.ApplyResources(UltraGridColumn196.Header, "UltraGridColumn196.Header")
        UltraGridColumn196.Header.VisiblePosition = 11
        UltraGridColumn196.ForceApplyResources = "Header"
        UltraGridColumn197.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance331, "Appearance331")
        resources.ApplyResources(Appearance331.FontData, "Appearance331.FontData")
        Appearance331.ForceApplyResources = "|FontData"
        UltraGridColumn197.CellAppearance = Appearance331
        resources.ApplyResources(UltraGridColumn197, "UltraGridColumn197")
        resources.ApplyResources(Appearance332, "Appearance332")
        resources.ApplyResources(Appearance332.FontData, "Appearance332.FontData")
        Appearance332.ForceApplyResources = "|FontData"
        UltraGridColumn197.Header.Appearance = Appearance332
        resources.ApplyResources(UltraGridColumn197.Header, "UltraGridColumn197.Header")
        UltraGridColumn197.Header.VisiblePosition = 8
        UltraGridColumn197.Width = 90
        UltraGridColumn197.ForceApplyResources = "|Header"
        UltraGridBand5.Columns.AddRange(New Object() {UltraGridColumn185, UltraGridColumn186, UltraGridColumn187, UltraGridColumn188, UltraGridColumn189, UltraGridColumn190, UltraGridColumn191, UltraGridColumn192, UltraGridColumn193, UltraGridColumn194, UltraGridColumn195, UltraGridColumn196, UltraGridColumn197})
        Appearance333.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(170, Byte), Integer))
        resources.ApplyResources(Appearance333, "Appearance333")
        resources.ApplyResources(Appearance333.FontData, "Appearance333.FontData")
        Appearance333.ForceApplyResources = "|FontData"
        UltraGridBand5.Header.Appearance = Appearance333
        UltraGridBand5.Header.Caption = resources.GetString("resource.Caption4")
        UltraGridBand5.HeaderVisible = True
        resources.ApplyResources(Appearance334.FontData, "Appearance334.FontData")
        resources.ApplyResources(Appearance334, "Appearance334")
        Appearance334.ForceApplyResources = "FontData|"
        UltraGridBand5.Override.CellAppearance = Appearance334
        resources.ApplyResources(Appearance335.FontData, "Appearance335.FontData")
        resources.ApplyResources(Appearance335, "Appearance335")
        Appearance335.ForceApplyResources = "FontData|"
        UltraGridBand5.Override.HeaderAppearance = Appearance335
        UltraGridColumn198.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn198.Header, "UltraGridColumn198.Header")
        UltraGridColumn198.Header.VisiblePosition = 0
        UltraGridColumn198.Width = 71
        UltraGridColumn198.ForceApplyResources = "Header"
        UltraGridColumn199.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn199.Header, "UltraGridColumn199.Header")
        UltraGridColumn199.Header.VisiblePosition = 1
        UltraGridColumn199.Width = 105
        UltraGridColumn199.ForceApplyResources = "Header"
        UltraGridColumn200.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn200.Header, "UltraGridColumn200.Header")
        UltraGridColumn200.Header.VisiblePosition = 2
        UltraGridColumn200.Width = 236
        UltraGridColumn200.ForceApplyResources = "Header"
        UltraGridColumn201.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance336, "Appearance336")
        resources.ApplyResources(Appearance336.FontData, "Appearance336.FontData")
        Appearance336.ForceApplyResources = "|FontData"
        UltraGridColumn201.CellAppearance = Appearance336
        resources.ApplyResources(UltraGridColumn201, "UltraGridColumn201")
        resources.ApplyResources(Appearance337, "Appearance337")
        resources.ApplyResources(Appearance337.FontData, "Appearance337.FontData")
        Appearance337.ForceApplyResources = "|FontData"
        UltraGridColumn201.Header.Appearance = Appearance337
        resources.ApplyResources(UltraGridColumn201.Header, "UltraGridColumn201.Header")
        UltraGridColumn201.Header.VisiblePosition = 3
        UltraGridColumn201.ForceApplyResources = "|Header"
        UltraGridColumn202.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance338, "Appearance338")
        resources.ApplyResources(Appearance338.FontData, "Appearance338.FontData")
        Appearance338.ForceApplyResources = "|FontData"
        UltraGridColumn202.CellAppearance = Appearance338
        resources.ApplyResources(UltraGridColumn202, "UltraGridColumn202")
        resources.ApplyResources(Appearance339, "Appearance339")
        resources.ApplyResources(Appearance339.FontData, "Appearance339.FontData")
        Appearance339.ForceApplyResources = "|FontData"
        UltraGridColumn202.Header.Appearance = Appearance339
        resources.ApplyResources(UltraGridColumn202.Header, "UltraGridColumn202.Header")
        UltraGridColumn202.Header.VisiblePosition = 4
        UltraGridColumn202.ForceApplyResources = "|Header"
        UltraGridColumn203.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance340, "Appearance340")
        resources.ApplyResources(Appearance340.FontData, "Appearance340.FontData")
        Appearance340.ForceApplyResources = "|FontData"
        UltraGridColumn203.CellAppearance = Appearance340
        resources.ApplyResources(UltraGridColumn203, "UltraGridColumn203")
        resources.ApplyResources(Appearance341, "Appearance341")
        resources.ApplyResources(Appearance341.FontData, "Appearance341.FontData")
        Appearance341.ForceApplyResources = "|FontData"
        UltraGridColumn203.Header.Appearance = Appearance341
        resources.ApplyResources(UltraGridColumn203.Header, "UltraGridColumn203.Header")
        UltraGridColumn203.Header.VisiblePosition = 5
        UltraGridColumn203.Width = 57
        UltraGridColumn203.ForceApplyResources = "|Header"
        UltraGridColumn204.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance342, "Appearance342")
        resources.ApplyResources(Appearance342.FontData, "Appearance342.FontData")
        Appearance342.ForceApplyResources = "|FontData"
        UltraGridColumn204.CellAppearance = Appearance342
        resources.ApplyResources(UltraGridColumn204, "UltraGridColumn204")
        resources.ApplyResources(Appearance343, "Appearance343")
        resources.ApplyResources(Appearance343.FontData, "Appearance343.FontData")
        Appearance343.ForceApplyResources = "|FontData"
        UltraGridColumn204.Header.Appearance = Appearance343
        resources.ApplyResources(UltraGridColumn204.Header, "UltraGridColumn204.Header")
        UltraGridColumn204.Header.VisiblePosition = 6
        UltraGridColumn204.Width = 91
        UltraGridColumn204.ForceApplyResources = "|Header"
        UltraGridColumn205.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance344, "Appearance344")
        resources.ApplyResources(Appearance344.FontData, "Appearance344.FontData")
        Appearance344.ForceApplyResources = "|FontData"
        UltraGridColumn205.CellAppearance = Appearance344
        resources.ApplyResources(UltraGridColumn205, "UltraGridColumn205")
        resources.ApplyResources(Appearance345, "Appearance345")
        resources.ApplyResources(Appearance345.FontData, "Appearance345.FontData")
        Appearance345.ForceApplyResources = "|FontData"
        UltraGridColumn205.Header.Appearance = Appearance345
        resources.ApplyResources(UltraGridColumn205.Header, "UltraGridColumn205.Header")
        UltraGridColumn205.Header.VisiblePosition = 7
        UltraGridColumn205.ForceApplyResources = "|Header"
        UltraGridColumn206.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance346, "Appearance346")
        resources.ApplyResources(Appearance346.FontData, "Appearance346.FontData")
        Appearance346.ForceApplyResources = "|FontData"
        UltraGridColumn206.CellAppearance = Appearance346
        resources.ApplyResources(UltraGridColumn206, "UltraGridColumn206")
        resources.ApplyResources(Appearance347, "Appearance347")
        resources.ApplyResources(Appearance347.FontData, "Appearance347.FontData")
        Appearance347.ForceApplyResources = "|FontData"
        UltraGridColumn206.Header.Appearance = Appearance347
        resources.ApplyResources(UltraGridColumn206.Header, "UltraGridColumn206.Header")
        UltraGridColumn206.Header.VisiblePosition = 8
        UltraGridColumn206.ForceApplyResources = "|Header"
        UltraGridColumn207.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance348, "Appearance348")
        resources.ApplyResources(Appearance348.FontData, "Appearance348.FontData")
        Appearance348.ForceApplyResources = "|FontData"
        UltraGridColumn207.CellAppearance = Appearance348
        resources.ApplyResources(UltraGridColumn207, "UltraGridColumn207")
        resources.ApplyResources(Appearance349, "Appearance349")
        resources.ApplyResources(Appearance349.FontData, "Appearance349.FontData")
        Appearance349.ForceApplyResources = "|FontData"
        UltraGridColumn207.Header.Appearance = Appearance349
        resources.ApplyResources(UltraGridColumn207.Header, "UltraGridColumn207.Header")
        UltraGridColumn207.Header.VisiblePosition = 9
        UltraGridColumn207.ForceApplyResources = "|Header"
        UltraGridColumn208.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance350, "Appearance350")
        resources.ApplyResources(Appearance350.FontData, "Appearance350.FontData")
        Appearance350.ForceApplyResources = "|FontData"
        UltraGridColumn208.CellAppearance = Appearance350
        resources.ApplyResources(UltraGridColumn208, "UltraGridColumn208")
        resources.ApplyResources(Appearance351, "Appearance351")
        resources.ApplyResources(Appearance351.FontData, "Appearance351.FontData")
        Appearance351.ForceApplyResources = "|FontData"
        UltraGridColumn208.Header.Appearance = Appearance351
        resources.ApplyResources(UltraGridColumn208.Header, "UltraGridColumn208.Header")
        UltraGridColumn208.Header.VisiblePosition = 10
        UltraGridColumn208.ForceApplyResources = "|Header"
        UltraGridColumn209.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance352, "Appearance352")
        resources.ApplyResources(Appearance352.FontData, "Appearance352.FontData")
        Appearance352.ForceApplyResources = "|FontData"
        UltraGridColumn209.CellAppearance = Appearance352
        resources.ApplyResources(UltraGridColumn209, "UltraGridColumn209")
        resources.ApplyResources(Appearance353, "Appearance353")
        resources.ApplyResources(Appearance353.FontData, "Appearance353.FontData")
        Appearance353.ForceApplyResources = "|FontData"
        UltraGridColumn209.Header.Appearance = Appearance353
        resources.ApplyResources(UltraGridColumn209.Header, "UltraGridColumn209.Header")
        UltraGridColumn209.Header.VisiblePosition = 11
        UltraGridColumn209.Width = 86
        UltraGridColumn209.ForceApplyResources = "|Header"
        UltraGridColumn210.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance354, "Appearance354")
        resources.ApplyResources(Appearance354.FontData, "Appearance354.FontData")
        Appearance354.ForceApplyResources = "|FontData"
        UltraGridColumn210.CellAppearance = Appearance354
        resources.ApplyResources(UltraGridColumn210, "UltraGridColumn210")
        resources.ApplyResources(Appearance355, "Appearance355")
        resources.ApplyResources(Appearance355.FontData, "Appearance355.FontData")
        Appearance355.ForceApplyResources = "|FontData"
        UltraGridColumn210.Header.Appearance = Appearance355
        resources.ApplyResources(UltraGridColumn210.Header, "UltraGridColumn210.Header")
        UltraGridColumn210.Header.VisiblePosition = 12
        UltraGridColumn210.ForceApplyResources = "|Header"
        UltraGridBand6.Columns.AddRange(New Object() {UltraGridColumn198, UltraGridColumn199, UltraGridColumn200, UltraGridColumn201, UltraGridColumn202, UltraGridColumn203, UltraGridColumn204, UltraGridColumn205, UltraGridColumn206, UltraGridColumn207, UltraGridColumn208, UltraGridColumn209, UltraGridColumn210})
        Appearance356.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(170, Byte), Integer))
        resources.ApplyResources(Appearance356, "Appearance356")
        resources.ApplyResources(Appearance356.FontData, "Appearance356.FontData")
        Appearance356.ForceApplyResources = "|FontData"
        UltraGridBand6.Header.Appearance = Appearance356
        UltraGridBand6.Header.Caption = resources.GetString("resource.Caption5")
        UltraGridBand6.HeaderVisible = True
        UltraGridBand6.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        resources.ApplyResources(Appearance357.FontData, "Appearance357.FontData")
        resources.ApplyResources(Appearance357, "Appearance357")
        Appearance357.ForceApplyResources = "FontData|"
        UltraGridBand6.Override.CellAppearance = Appearance357
        resources.ApplyResources(Appearance358.FontData, "Appearance358.FontData")
        resources.ApplyResources(Appearance358, "Appearance358")
        Appearance358.ForceApplyResources = "FontData|"
        UltraGridBand6.Override.HeaderAppearance = Appearance358
        UltraGridColumn211.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn211.Header, "UltraGridColumn211.Header")
        UltraGridColumn211.Header.VisiblePosition = 0
        UltraGridColumn211.RowLayoutColumnInfo.OriginX = 0
        UltraGridColumn211.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn211.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(131, 0)
        UltraGridColumn211.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn211.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn211.ForceApplyResources = "Header"
        UltraGridColumn212.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance359, "Appearance359")
        resources.ApplyResources(Appearance359.FontData, "Appearance359.FontData")
        Appearance359.ForceApplyResources = "|FontData"
        UltraGridColumn212.CellAppearance = Appearance359
        resources.ApplyResources(UltraGridColumn212, "UltraGridColumn212")
        resources.ApplyResources(Appearance360, "Appearance360")
        resources.ApplyResources(Appearance360.FontData, "Appearance360.FontData")
        Appearance360.ForceApplyResources = "|FontData"
        UltraGridColumn212.Header.Appearance = Appearance360
        resources.ApplyResources(UltraGridColumn212.Header, "UltraGridColumn212.Header")
        UltraGridColumn212.Header.VisiblePosition = 1
        UltraGridColumn212.RowLayoutColumnInfo.OriginX = 2
        UltraGridColumn212.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn212.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(118, 0)
        UltraGridColumn212.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn212.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn212.ForceApplyResources = "|Header"
        UltraGridColumn213.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance361, "Appearance361")
        resources.ApplyResources(Appearance361.FontData, "Appearance361.FontData")
        Appearance361.ForceApplyResources = "|FontData"
        UltraGridColumn213.CellAppearance = Appearance361
        resources.ApplyResources(UltraGridColumn213, "UltraGridColumn213")
        resources.ApplyResources(Appearance362, "Appearance362")
        resources.ApplyResources(Appearance362.FontData, "Appearance362.FontData")
        Appearance362.ForceApplyResources = "|FontData"
        UltraGridColumn213.Header.Appearance = Appearance362
        resources.ApplyResources(UltraGridColumn213.Header, "UltraGridColumn213.Header")
        UltraGridColumn213.Header.VisiblePosition = 2
        UltraGridColumn213.RowLayoutColumnInfo.OriginX = 4
        UltraGridColumn213.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn213.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(81, 0)
        UltraGridColumn213.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn213.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn213.ForceApplyResources = "|Header"
        UltraGridColumn214.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance363, "Appearance363")
        resources.ApplyResources(Appearance363.FontData, "Appearance363.FontData")
        Appearance363.ForceApplyResources = "|FontData"
        UltraGridColumn214.Header.Appearance = Appearance363
        resources.ApplyResources(UltraGridColumn214.Header, "UltraGridColumn214.Header")
        UltraGridColumn214.Header.VisiblePosition = 3
        UltraGridColumn214.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(67, 0)
        UltraGridColumn214.ForceApplyResources = "Header"
        UltraGridColumn215.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance364, "Appearance364")
        resources.ApplyResources(Appearance364.FontData, "Appearance364.FontData")
        Appearance364.ForceApplyResources = "|FontData"
        UltraGridColumn215.CellAppearance = Appearance364
        resources.ApplyResources(UltraGridColumn215, "UltraGridColumn215")
        resources.ApplyResources(Appearance365, "Appearance365")
        resources.ApplyResources(Appearance365.FontData, "Appearance365.FontData")
        Appearance365.ForceApplyResources = "|FontData"
        UltraGridColumn215.Header.Appearance = Appearance365
        resources.ApplyResources(UltraGridColumn215.Header, "UltraGridColumn215.Header")
        UltraGridColumn215.Header.VisiblePosition = 4
        UltraGridColumn215.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(109, 0)
        UltraGridColumn215.ForceApplyResources = "|Header"
        UltraGridColumn216.Header.VisiblePosition = 5
        UltraGridColumn217.Header.VisiblePosition = 6
        UltraGridBand7.Columns.AddRange(New Object() {UltraGridColumn211, UltraGridColumn212, UltraGridColumn213, UltraGridColumn214, UltraGridColumn215, UltraGridColumn216, UltraGridColumn217})
        resources.ApplyResources(Appearance366, "Appearance366")
        resources.ApplyResources(Appearance366.FontData, "Appearance366.FontData")
        Appearance366.ForceApplyResources = "|FontData"
        UltraGridBand7.Header.Appearance = Appearance366
        UltraGridBand7.Header.Caption = resources.GetString("resource.Caption6")
        UltraGridBand7.HeaderVisible = True
        UltraGridBand7.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        resources.ApplyResources(Appearance367.FontData, "Appearance367.FontData")
        resources.ApplyResources(Appearance367, "Appearance367")
        Appearance367.ForceApplyResources = "FontData|"
        UltraGridBand7.Override.CellAppearance = Appearance367
        resources.ApplyResources(Appearance368.FontData, "Appearance368.FontData")
        resources.ApplyResources(Appearance368, "Appearance368")
        Appearance368.ForceApplyResources = "FontData|"
        UltraGridBand7.Override.HeaderAppearance = Appearance368
        UltraGridBand7.RowLayoutStyle = Infragistics.Win.UltraWinGrid.RowLayoutStyle.ColumnLayout
        resources.ApplyResources(UltraGridBand7, "UltraGridBand7")
        UltraGridColumn218.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn218.Header, "UltraGridColumn218.Header")
        UltraGridColumn218.Header.VisiblePosition = 0
        UltraGridColumn218.Width = 142
        UltraGridColumn218.ForceApplyResources = "Header"
        UltraGridColumn219.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn219.Header, "UltraGridColumn219.Header")
        UltraGridColumn219.Header.VisiblePosition = 1
        UltraGridColumn219.Width = 118
        UltraGridColumn219.ForceApplyResources = "Header"
        UltraGridColumn220.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn220.Header, "UltraGridColumn220.Header")
        UltraGridColumn220.Header.VisiblePosition = 2
        UltraGridColumn220.Width = 114
        UltraGridColumn220.ForceApplyResources = "Header"
        UltraGridColumn221.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn221.Header, "UltraGridColumn221.Header")
        UltraGridColumn221.Header.VisiblePosition = 3
        UltraGridColumn221.ForceApplyResources = "Header"
        UltraGridColumn222.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn222.Header, "UltraGridColumn222.Header")
        UltraGridColumn222.Header.VisiblePosition = 4
        UltraGridColumn222.Width = 295
        UltraGridColumn222.ForceApplyResources = "Header"
        UltraGridColumn223.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn223.Header, "UltraGridColumn223.Header")
        UltraGridColumn223.Header.VisiblePosition = 5
        UltraGridColumn223.Width = 105
        UltraGridColumn223.ForceApplyResources = "Header"
        UltraGridColumn224.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance369, "Appearance369")
        resources.ApplyResources(Appearance369.FontData, "Appearance369.FontData")
        Appearance369.ForceApplyResources = "|FontData"
        UltraGridColumn224.CellAppearance = Appearance369
        resources.ApplyResources(Appearance370, "Appearance370")
        resources.ApplyResources(Appearance370.FontData, "Appearance370.FontData")
        Appearance370.ForceApplyResources = "|FontData"
        UltraGridColumn224.Header.Appearance = Appearance370
        resources.ApplyResources(UltraGridColumn224.Header, "UltraGridColumn224.Header")
        UltraGridColumn224.Header.VisiblePosition = 6
        UltraGridColumn224.Width = 86
        UltraGridColumn224.ForceApplyResources = "Header"
        UltraGridColumn225.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance371, "Appearance371")
        resources.ApplyResources(Appearance371.FontData, "Appearance371.FontData")
        Appearance371.ForceApplyResources = "|FontData"
        UltraGridColumn225.CellAppearance = Appearance371
        resources.ApplyResources(Appearance372, "Appearance372")
        resources.ApplyResources(Appearance372.FontData, "Appearance372.FontData")
        Appearance372.ForceApplyResources = "|FontData"
        UltraGridColumn225.Header.Appearance = Appearance372
        resources.ApplyResources(UltraGridColumn225.Header, "UltraGridColumn225.Header")
        UltraGridColumn225.Header.VisiblePosition = 10
        UltraGridColumn225.Width = 108
        UltraGridColumn225.ForceApplyResources = "Header"
        UltraGridColumn226.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance373, "Appearance373")
        resources.ApplyResources(Appearance373.FontData, "Appearance373.FontData")
        Appearance373.ForceApplyResources = "|FontData"
        UltraGridColumn226.Header.Appearance = Appearance373
        resources.ApplyResources(UltraGridColumn226.Header, "UltraGridColumn226.Header")
        UltraGridColumn226.Header.VisiblePosition = 8
        UltraGridColumn226.ForceApplyResources = "Header"
        UltraGridColumn227.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance374, "Appearance374")
        resources.ApplyResources(Appearance374.FontData, "Appearance374.FontData")
        Appearance374.ForceApplyResources = "|FontData"
        UltraGridColumn227.CellAppearance = Appearance374
        resources.ApplyResources(UltraGridColumn227, "UltraGridColumn227")
        resources.ApplyResources(Appearance375, "Appearance375")
        resources.ApplyResources(Appearance375.FontData, "Appearance375.FontData")
        Appearance375.ForceApplyResources = "|FontData"
        UltraGridColumn227.Header.Appearance = Appearance375
        resources.ApplyResources(UltraGridColumn227.Header, "UltraGridColumn227.Header")
        UltraGridColumn227.Header.VisiblePosition = 7
        UltraGridColumn227.Width = 89
        UltraGridColumn227.ForceApplyResources = "|Header"
        UltraGridColumn228.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance376, "Appearance376")
        resources.ApplyResources(Appearance376.FontData, "Appearance376.FontData")
        Appearance376.ForceApplyResources = "|FontData"
        UltraGridColumn228.CellAppearance = Appearance376
        resources.ApplyResources(UltraGridColumn228, "UltraGridColumn228")
        resources.ApplyResources(Appearance377, "Appearance377")
        resources.ApplyResources(Appearance377.FontData, "Appearance377.FontData")
        Appearance377.ForceApplyResources = "|FontData"
        UltraGridColumn228.Header.Appearance = Appearance377
        resources.ApplyResources(UltraGridColumn228.Header, "UltraGridColumn228.Header")
        UltraGridColumn228.Header.VisiblePosition = 9
        UltraGridColumn228.Width = 95
        UltraGridColumn228.ForceApplyResources = "|Header"
        UltraGridBand8.Columns.AddRange(New Object() {UltraGridColumn218, UltraGridColumn219, UltraGridColumn220, UltraGridColumn221, UltraGridColumn222, UltraGridColumn223, UltraGridColumn224, UltraGridColumn225, UltraGridColumn226, UltraGridColumn227, UltraGridColumn228})
        Appearance378.BackColor = System.Drawing.Color.LightBlue
        resources.ApplyResources(Appearance378.FontData, "Appearance378.FontData")
        resources.ApplyResources(Appearance378, "Appearance378")
        Appearance378.ForceApplyResources = "FontData|"
        UltraGridBand8.Header.Appearance = Appearance378
        UltraGridBand8.Header.Caption = resources.GetString("resource.Caption7")
        UltraGridBand8.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        resources.ApplyResources(Appearance379.FontData, "Appearance379.FontData")
        resources.ApplyResources(Appearance379, "Appearance379")
        Appearance379.ForceApplyResources = "FontData|"
        UltraGridBand8.Override.CellAppearance = Appearance379
        resources.ApplyResources(Appearance380.FontData, "Appearance380.FontData")
        resources.ApplyResources(Appearance380, "Appearance380")
        Appearance380.ForceApplyResources = "FontData|"
        UltraGridBand8.Override.HeaderAppearance = Appearance380
        resources.ApplyResources(Appearance381, "Appearance381")
        resources.ApplyResources(Appearance381.FontData, "Appearance381.FontData")
        Appearance381.ForceApplyResources = "|FontData"
        SummarySettings14.Appearance = Appearance381
        SummarySettings14.DisplayFormat = "{0:#,##0}"
        resources.ApplyResources(Appearance382.FontData, "Appearance382.FontData")
        resources.ApplyResources(Appearance382, "Appearance382")
        Appearance382.ForceApplyResources = "FontData|"
        SummarySettings14.GroupBySummaryValueAppearance = Appearance382
        resources.ApplyResources(Appearance383, "Appearance383")
        resources.ApplyResources(Appearance383.FontData, "Appearance383.FontData")
        Appearance383.ForceApplyResources = "|FontData"
        SummarySettings15.Appearance = Appearance383
        SummarySettings15.DisplayFormat = "{0:#,##0.#}"
        resources.ApplyResources(Appearance384.FontData, "Appearance384.FontData")
        resources.ApplyResources(Appearance384, "Appearance384")
        Appearance384.ForceApplyResources = "FontData|"
        SummarySettings15.GroupBySummaryValueAppearance = Appearance384
        resources.ApplyResources(Appearance385, "Appearance385")
        resources.ApplyResources(Appearance385.FontData, "Appearance385.FontData")
        Appearance385.ForceApplyResources = "|FontData"
        SummarySettings16.Appearance = Appearance385
        SummarySettings16.DisplayFormat = "{0:#,##0.#}"
        resources.ApplyResources(Appearance386.FontData, "Appearance386.FontData")
        resources.ApplyResources(Appearance386, "Appearance386")
        Appearance386.ForceApplyResources = "FontData|"
        SummarySettings16.GroupBySummaryValueAppearance = Appearance386
        UltraGridBand8.Summaries.AddRange(New Infragistics.Win.UltraWinGrid.SummarySettings() {SummarySettings14, SummarySettings15, SummarySettings16})
        UltraGridColumn229.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn229.Header, "UltraGridColumn229.Header")
        UltraGridColumn229.Header.VisiblePosition = 2
        UltraGridColumn229.Width = 148
        UltraGridColumn229.ForceApplyResources = "Header"
        UltraGridColumn230.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn230.Header, "UltraGridColumn230.Header")
        UltraGridColumn230.Header.VisiblePosition = 3
        UltraGridColumn230.Width = 121
        UltraGridColumn230.ForceApplyResources = "Header"
        UltraGridColumn231.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn231.Header, "UltraGridColumn231.Header")
        UltraGridColumn231.Header.VisiblePosition = 0
        UltraGridColumn231.Width = 90
        UltraGridColumn231.ForceApplyResources = "Header"
        UltraGridColumn232.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn232.Header, "UltraGridColumn232.Header")
        UltraGridColumn232.Header.VisiblePosition = 1
        UltraGridColumn232.Width = 108
        UltraGridColumn232.ForceApplyResources = "Header"
        UltraGridColumn233.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn233.Header, "UltraGridColumn233.Header")
        UltraGridColumn233.Header.VisiblePosition = 4
        UltraGridColumn233.Width = 85
        UltraGridColumn233.ForceApplyResources = "Header"
        UltraGridColumn234.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance387, "Appearance387")
        resources.ApplyResources(Appearance387.FontData, "Appearance387.FontData")
        Appearance387.ForceApplyResources = "|FontData"
        UltraGridColumn234.CellAppearance = Appearance387
        resources.ApplyResources(Appearance388, "Appearance388")
        resources.ApplyResources(Appearance388.FontData, "Appearance388.FontData")
        Appearance388.ForceApplyResources = "|FontData"
        UltraGridColumn234.Header.Appearance = Appearance388
        resources.ApplyResources(UltraGridColumn234.Header, "UltraGridColumn234.Header")
        UltraGridColumn234.Header.VisiblePosition = 5
        UltraGridColumn234.Width = 87
        UltraGridColumn234.ForceApplyResources = "Header"
        UltraGridColumn235.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance389, "Appearance389")
        resources.ApplyResources(Appearance389.FontData, "Appearance389.FontData")
        Appearance389.ForceApplyResources = "|FontData"
        UltraGridColumn235.CellAppearance = Appearance389
        resources.ApplyResources(Appearance390, "Appearance390")
        resources.ApplyResources(Appearance390.FontData, "Appearance390.FontData")
        Appearance390.ForceApplyResources = "|FontData"
        UltraGridColumn235.Header.Appearance = Appearance390
        resources.ApplyResources(UltraGridColumn235.Header, "UltraGridColumn235.Header")
        UltraGridColumn235.Header.VisiblePosition = 6
        UltraGridColumn235.Width = 105
        UltraGridColumn235.ForceApplyResources = "Header"
        UltraGridColumn236.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn236.Header, "UltraGridColumn236.Header")
        UltraGridColumn236.Header.VisiblePosition = 7
        UltraGridColumn236.Width = 68
        UltraGridColumn236.ForceApplyResources = "Header"
        UltraGridColumn237.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance391, "Appearance391")
        resources.ApplyResources(Appearance391.FontData, "Appearance391.FontData")
        Appearance391.ForceApplyResources = "|FontData"
        UltraGridColumn237.CellAppearance = Appearance391
        resources.ApplyResources(Appearance392, "Appearance392")
        resources.ApplyResources(Appearance392.FontData, "Appearance392.FontData")
        Appearance392.ForceApplyResources = "|FontData"
        UltraGridColumn237.Header.Appearance = Appearance392
        resources.ApplyResources(UltraGridColumn237.Header, "UltraGridColumn237.Header")
        UltraGridColumn237.Header.VisiblePosition = 8
        UltraGridColumn237.Width = 100
        UltraGridColumn237.ForceApplyResources = "Header"
        UltraGridBand9.Columns.AddRange(New Object() {UltraGridColumn229, UltraGridColumn230, UltraGridColumn231, UltraGridColumn232, UltraGridColumn233, UltraGridColumn234, UltraGridColumn235, UltraGridColumn236, UltraGridColumn237})
        UltraGridBand9.Header.Caption = resources.GetString("resource.Caption8")
        UltraGridBand9.Hidden = True
        UltraGridBand9.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        resources.ApplyResources(Appearance393.FontData, "Appearance393.FontData")
        resources.ApplyResources(Appearance393, "Appearance393")
        Appearance393.ForceApplyResources = "FontData|"
        UltraGridBand9.Override.CellAppearance = Appearance393
        resources.ApplyResources(Appearance394.FontData, "Appearance394.FontData")
        resources.ApplyResources(Appearance394, "Appearance394")
        Appearance394.ForceApplyResources = "FontData|"
        UltraGridBand9.Override.HeaderAppearance = Appearance394
        UltraGridColumn238.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn238.Header, "UltraGridColumn238.Header")
        UltraGridColumn238.Header.VisiblePosition = 0
        UltraGridColumn238.ForceApplyResources = "Header"
        UltraGridColumn239.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn239.Header, "UltraGridColumn239.Header")
        UltraGridColumn239.Header.VisiblePosition = 1
        UltraGridColumn239.ForceApplyResources = "Header"
        UltraGridColumn240.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance395, "Appearance395")
        resources.ApplyResources(Appearance395.FontData, "Appearance395.FontData")
        Appearance395.ForceApplyResources = "|FontData"
        UltraGridColumn240.CellAppearance = Appearance395
        resources.ApplyResources(UltraGridColumn240, "UltraGridColumn240")
        resources.ApplyResources(Appearance396, "Appearance396")
        resources.ApplyResources(Appearance396.FontData, "Appearance396.FontData")
        Appearance396.ForceApplyResources = "|FontData"
        UltraGridColumn240.Header.Appearance = Appearance396
        resources.ApplyResources(UltraGridColumn240.Header, "UltraGridColumn240.Header")
        UltraGridColumn240.Header.VisiblePosition = 2
        UltraGridColumn240.ForceApplyResources = "|Header"
        UltraGridColumn241.Header.VisiblePosition = 3
        UltraGridBand10.Columns.AddRange(New Object() {UltraGridColumn238, UltraGridColumn239, UltraGridColumn240, UltraGridColumn241})
        resources.ApplyResources(Appearance397, "Appearance397")
        resources.ApplyResources(Appearance397.FontData, "Appearance397.FontData")
        Appearance397.ForceApplyResources = "|FontData"
        UltraGridBand10.Header.Appearance = Appearance397
        UltraGridBand10.Header.Caption = resources.GetString("resource.Caption9")
        UltraGridBand10.HeaderVisible = True
        UltraGridBand10.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        resources.ApplyResources(Appearance398.FontData, "Appearance398.FontData")
        resources.ApplyResources(Appearance398, "Appearance398")
        Appearance398.ForceApplyResources = "FontData|"
        UltraGridBand10.Override.CellAppearance = Appearance398
        resources.ApplyResources(Appearance399.FontData, "Appearance399.FontData")
        resources.ApplyResources(Appearance399, "Appearance399")
        Appearance399.ForceApplyResources = "FontData|"
        UltraGridBand10.Override.HeaderAppearance = Appearance399
        UltraGridColumn242.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn242.Header, "UltraGridColumn242.Header")
        UltraGridColumn242.Header.VisiblePosition = 2
        UltraGridColumn242.Width = 149
        UltraGridColumn242.ForceApplyResources = "Header"
        UltraGridColumn243.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn243.Header, "UltraGridColumn243.Header")
        UltraGridColumn243.Header.VisiblePosition = 3
        UltraGridColumn243.Width = 120
        UltraGridColumn243.ForceApplyResources = "Header"
        UltraGridColumn244.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn244.Header, "UltraGridColumn244.Header")
        UltraGridColumn244.Header.VisiblePosition = 0
        UltraGridColumn244.Width = 89
        UltraGridColumn244.ForceApplyResources = "Header"
        UltraGridColumn245.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn245.Header, "UltraGridColumn245.Header")
        UltraGridColumn245.Header.VisiblePosition = 1
        UltraGridColumn245.Width = 107
        UltraGridColumn245.ForceApplyResources = "Header"
        UltraGridColumn246.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn246.Header, "UltraGridColumn246.Header")
        UltraGridColumn246.Header.VisiblePosition = 4
        UltraGridColumn246.Width = 84
        UltraGridColumn246.ForceApplyResources = "Header"
        UltraGridColumn247.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance400, "Appearance400")
        resources.ApplyResources(Appearance400.FontData, "Appearance400.FontData")
        Appearance400.ForceApplyResources = "|FontData"
        UltraGridColumn247.CellAppearance = Appearance400
        resources.ApplyResources(UltraGridColumn247, "UltraGridColumn247")
        resources.ApplyResources(Appearance401, "Appearance401")
        resources.ApplyResources(Appearance401.FontData, "Appearance401.FontData")
        Appearance401.ForceApplyResources = "|FontData"
        UltraGridColumn247.Header.Appearance = Appearance401
        resources.ApplyResources(UltraGridColumn247.Header, "UltraGridColumn247.Header")
        UltraGridColumn247.Header.VisiblePosition = 5
        UltraGridColumn247.Width = 91
        UltraGridColumn247.ForceApplyResources = "|Header"
        UltraGridColumn248.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance402, "Appearance402")
        resources.ApplyResources(Appearance402.FontData, "Appearance402.FontData")
        Appearance402.ForceApplyResources = "|FontData"
        UltraGridColumn248.CellAppearance = Appearance402
        resources.ApplyResources(UltraGridColumn248, "UltraGridColumn248")
        resources.ApplyResources(Appearance403, "Appearance403")
        resources.ApplyResources(Appearance403.FontData, "Appearance403.FontData")
        Appearance403.ForceApplyResources = "|FontData"
        UltraGridColumn248.Header.Appearance = Appearance403
        resources.ApplyResources(UltraGridColumn248.Header, "UltraGridColumn248.Header")
        UltraGridColumn248.Header.VisiblePosition = 6
        UltraGridColumn248.Width = 99
        UltraGridColumn248.ForceApplyResources = "|Header"
        UltraGridColumn249.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance404, "Appearance404")
        resources.ApplyResources(Appearance404.FontData, "Appearance404.FontData")
        Appearance404.ForceApplyResources = "|FontData"
        UltraGridColumn249.Header.Appearance = Appearance404
        resources.ApplyResources(UltraGridColumn249.Header, "UltraGridColumn249.Header")
        UltraGridColumn249.Header.VisiblePosition = 7
        UltraGridColumn249.Width = 74
        UltraGridColumn249.ForceApplyResources = "Header"
        UltraGridColumn250.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance405, "Appearance405")
        resources.ApplyResources(Appearance405.FontData, "Appearance405.FontData")
        Appearance405.ForceApplyResources = "|FontData"
        UltraGridColumn250.CellAppearance = Appearance405
        resources.ApplyResources(UltraGridColumn250, "UltraGridColumn250")
        resources.ApplyResources(Appearance406, "Appearance406")
        resources.ApplyResources(Appearance406.FontData, "Appearance406.FontData")
        Appearance406.ForceApplyResources = "|FontData"
        UltraGridColumn250.Header.Appearance = Appearance406
        resources.ApplyResources(UltraGridColumn250.Header, "UltraGridColumn250.Header")
        UltraGridColumn250.Header.VisiblePosition = 8
        UltraGridColumn250.Width = 101
        UltraGridColumn250.ForceApplyResources = "|Header"
        UltraGridBand11.Columns.AddRange(New Object() {UltraGridColumn242, UltraGridColumn243, UltraGridColumn244, UltraGridColumn245, UltraGridColumn246, UltraGridColumn247, UltraGridColumn248, UltraGridColumn249, UltraGridColumn250})
        UltraGridBand11.Header.Caption = resources.GetString("resource.Caption10")
        UltraGridBand11.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        resources.ApplyResources(Appearance407.FontData, "Appearance407.FontData")
        resources.ApplyResources(Appearance407, "Appearance407")
        Appearance407.ForceApplyResources = "FontData|"
        UltraGridBand11.Override.CellAppearance = Appearance407
        resources.ApplyResources(Appearance408.FontData, "Appearance408.FontData")
        resources.ApplyResources(Appearance408, "Appearance408")
        Appearance408.ForceApplyResources = "FontData|"
        UltraGridBand11.Override.HeaderAppearance = Appearance408
        UltraGridColumn251.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn251.Header, "UltraGridColumn251.Header")
        UltraGridColumn251.Header.VisiblePosition = 0
        UltraGridColumn251.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(131, 0)
        UltraGridColumn251.ForceApplyResources = "Header"
        UltraGridColumn252.Header.VisiblePosition = 1
        UltraGridBand12.Columns.AddRange(New Object() {UltraGridColumn251, UltraGridColumn252})
        resources.ApplyResources(Appearance409, "Appearance409")
        resources.ApplyResources(Appearance409.FontData, "Appearance409.FontData")
        Appearance409.ForceApplyResources = "|FontData"
        UltraGridBand12.Header.Appearance = Appearance409
        UltraGridBand12.Header.Caption = resources.GetString("resource.Caption11")
        UltraGridBand12.HeaderVisible = True
        UltraGridBand12.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        resources.ApplyResources(Appearance410.FontData, "Appearance410.FontData")
        resources.ApplyResources(Appearance410, "Appearance410")
        Appearance410.ForceApplyResources = "FontData|"
        UltraGridBand12.Override.CellAppearance = Appearance410
        resources.ApplyResources(Appearance411.FontData, "Appearance411.FontData")
        resources.ApplyResources(Appearance411, "Appearance411")
        Appearance411.ForceApplyResources = "FontData|"
        UltraGridBand12.Override.HeaderAppearance = Appearance411
        UltraGridBand12.RowLayoutStyle = Infragistics.Win.UltraWinGrid.RowLayoutStyle.ColumnLayout
        resources.ApplyResources(UltraGridBand12, "UltraGridBand12")
        UltraGridColumn253.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn253.Header, "UltraGridColumn253.Header")
        UltraGridColumn253.Header.VisiblePosition = 2
        UltraGridColumn253.Width = 148
        UltraGridColumn253.ForceApplyResources = "Header"
        UltraGridColumn254.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn254.Header, "UltraGridColumn254.Header")
        UltraGridColumn254.Header.VisiblePosition = 3
        UltraGridColumn254.Width = 123
        UltraGridColumn254.ForceApplyResources = "Header"
        UltraGridColumn255.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn255.Header, "UltraGridColumn255.Header")
        UltraGridColumn255.Header.VisiblePosition = 0
        UltraGridColumn255.Width = 91
        UltraGridColumn255.ForceApplyResources = "Header"
        UltraGridColumn256.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn256.Header, "UltraGridColumn256.Header")
        UltraGridColumn256.Header.VisiblePosition = 1
        UltraGridColumn256.Width = 106
        UltraGridColumn256.ForceApplyResources = "Header"
        UltraGridColumn257.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn257.Header, "UltraGridColumn257.Header")
        UltraGridColumn257.Header.VisiblePosition = 4
        UltraGridColumn257.Width = 81
        UltraGridColumn257.ForceApplyResources = "Header"
        UltraGridColumn258.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance412, "Appearance412")
        resources.ApplyResources(Appearance412.FontData, "Appearance412.FontData")
        Appearance412.ForceApplyResources = "|FontData"
        UltraGridColumn258.CellAppearance = Appearance412
        resources.ApplyResources(UltraGridColumn258, "UltraGridColumn258")
        resources.ApplyResources(Appearance413, "Appearance413")
        resources.ApplyResources(Appearance413.FontData, "Appearance413.FontData")
        Appearance413.ForceApplyResources = "|FontData"
        UltraGridColumn258.Header.Appearance = Appearance413
        resources.ApplyResources(UltraGridColumn258.Header, "UltraGridColumn258.Header")
        UltraGridColumn258.Header.VisiblePosition = 5
        UltraGridColumn258.Width = 89
        UltraGridColumn258.ForceApplyResources = "|Header"
        UltraGridColumn259.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance414, "Appearance414")
        resources.ApplyResources(Appearance414.FontData, "Appearance414.FontData")
        Appearance414.ForceApplyResources = "|FontData"
        UltraGridColumn259.CellAppearance = Appearance414
        resources.ApplyResources(UltraGridColumn259, "UltraGridColumn259")
        resources.ApplyResources(Appearance415, "Appearance415")
        resources.ApplyResources(Appearance415.FontData, "Appearance415.FontData")
        Appearance415.ForceApplyResources = "|FontData"
        UltraGridColumn259.Header.Appearance = Appearance415
        resources.ApplyResources(UltraGridColumn259.Header, "UltraGridColumn259.Header")
        UltraGridColumn259.Header.VisiblePosition = 6
        UltraGridColumn259.Width = 106
        UltraGridColumn259.ForceApplyResources = "|Header"
        UltraGridColumn260.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance416, "Appearance416")
        resources.ApplyResources(Appearance416.FontData, "Appearance416.FontData")
        Appearance416.ForceApplyResources = "|FontData"
        UltraGridColumn260.Header.Appearance = Appearance416
        resources.ApplyResources(UltraGridColumn260.Header, "UltraGridColumn260.Header")
        UltraGridColumn260.Header.VisiblePosition = 7
        UltraGridColumn260.ForceApplyResources = "Header"
        UltraGridColumn261.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance417, "Appearance417")
        resources.ApplyResources(Appearance417.FontData, "Appearance417.FontData")
        Appearance417.ForceApplyResources = "|FontData"
        UltraGridColumn261.CellAppearance = Appearance417
        resources.ApplyResources(UltraGridColumn261, "UltraGridColumn261")
        resources.ApplyResources(Appearance418, "Appearance418")
        resources.ApplyResources(Appearance418.FontData, "Appearance418.FontData")
        Appearance418.ForceApplyResources = "|FontData"
        UltraGridColumn261.Header.Appearance = Appearance418
        resources.ApplyResources(UltraGridColumn261.Header, "UltraGridColumn261.Header")
        UltraGridColumn261.Header.VisiblePosition = 8
        UltraGridColumn261.Width = 97
        UltraGridColumn261.ForceApplyResources = "|Header"
        UltraGridBand13.Columns.AddRange(New Object() {UltraGridColumn253, UltraGridColumn254, UltraGridColumn255, UltraGridColumn256, UltraGridColumn257, UltraGridColumn258, UltraGridColumn259, UltraGridColumn260, UltraGridColumn261})
        Appearance419.BackColor = System.Drawing.Color.LightBlue
        resources.ApplyResources(Appearance419.FontData, "Appearance419.FontData")
        resources.ApplyResources(Appearance419, "Appearance419")
        Appearance419.ForceApplyResources = "FontData|"
        UltraGridBand13.Header.Appearance = Appearance419
        UltraGridBand13.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        resources.ApplyResources(Appearance420.FontData, "Appearance420.FontData")
        resources.ApplyResources(Appearance420, "Appearance420")
        Appearance420.ForceApplyResources = "FontData|"
        UltraGridBand13.Override.CellAppearance = Appearance420
        resources.ApplyResources(Appearance421.FontData, "Appearance421.FontData")
        resources.ApplyResources(Appearance421, "Appearance421")
        Appearance421.ForceApplyResources = "FontData|"
        UltraGridBand13.Override.HeaderAppearance = Appearance421
        UltraGridColumn262.Header.VisiblePosition = 0
        UltraGridBand14.Columns.AddRange(New Object() {UltraGridColumn262})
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
        UltraDataColumn25.DataType = GetType(Integer)
        UltraDataBand3.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3, UltraDataColumn4, UltraDataColumn5, UltraDataColumn6, UltraDataColumn7, UltraDataColumn8, UltraDataColumn9, UltraDataColumn10, UltraDataColumn11, UltraDataColumn12, UltraDataColumn13, UltraDataColumn14, UltraDataColumn15, UltraDataColumn16, UltraDataColumn17, UltraDataColumn18, UltraDataColumn19, UltraDataColumn20, UltraDataColumn21, UltraDataColumn22, UltraDataColumn23, UltraDataColumn24, UltraDataColumn25})
        UltraDataColumn26.DataType = GetType(Date)
        UltraDataColumn29.DataType = GetType(Double)
        UltraDataColumn30.DataType = GetType(Double)
        UltraDataColumn32.DataType = GetType(Double)
        UltraDataColumn33.DataType = GetType(Integer)
        UltraDataColumn34.DataType = GetType(Integer)
        UltraDataColumn35.DataType = GetType(Integer)
        UltraDataColumn36.DataType = GetType(Boolean)
        UltraDataColumn37.DataType = GetType(Integer)
        UltraDataColumn38.DataType = GetType(Integer)
        UltraDataBand4.Columns.AddRange(New Object() {UltraDataColumn26, UltraDataColumn27, UltraDataColumn28, UltraDataColumn29, UltraDataColumn30, UltraDataColumn31, UltraDataColumn32, UltraDataColumn33, UltraDataColumn34, UltraDataColumn35, UltraDataColumn36, UltraDataColumn37, UltraDataColumn38})
        UltraDataColumn42.DataType = GetType(Integer)
        UltraDataColumn43.DataType = GetType(Integer)
        UltraDataColumn44.DataType = GetType(Double)
        UltraDataColumn45.DataType = GetType(Integer)
        UltraDataColumn46.DataType = GetType(Integer)
        UltraDataColumn47.DataType = GetType(Integer)
        UltraDataColumn48.DataType = GetType(Double)
        UltraDataColumn49.DataType = GetType(Integer)
        UltraDataColumn50.DataType = GetType(Integer)
        UltraDataColumn51.DataType = GetType(Integer)
        UltraDataBand5.Columns.AddRange(New Object() {UltraDataColumn39, UltraDataColumn40, UltraDataColumn41, UltraDataColumn42, UltraDataColumn43, UltraDataColumn44, UltraDataColumn45, UltraDataColumn46, UltraDataColumn47, UltraDataColumn48, UltraDataColumn49, UltraDataColumn50, UltraDataColumn51})
        UltraDataBand2.ChildBands.AddRange(New Object() {UltraDataBand3, UltraDataBand4, UltraDataBand5})
        UltraDataColumn52.DataType = GetType(Date)
        UltraDataColumn56.DataType = GetType(Integer)
        UltraDataColumn57.DataType = GetType(Integer)
        UltraDataColumn58.DataType = GetType(Boolean)
        UltraDataColumn59.DataType = GetType(Integer)
        UltraDataColumn60.DataType = GetType(Boolean)
        UltraDataColumn61.DataType = GetType(Integer)
        UltraDataColumn62.DataType = GetType(Integer)
        UltraDataColumn63.DataType = GetType(Boolean)
        UltraDataColumn64.DataType = GetType(Double)
        UltraDataBand2.Columns.AddRange(New Object() {UltraDataColumn52, UltraDataColumn53, UltraDataColumn54, UltraDataColumn55, UltraDataColumn56, UltraDataColumn57, UltraDataColumn58, UltraDataColumn59, UltraDataColumn60, UltraDataColumn61, UltraDataColumn62, UltraDataColumn63, UltraDataColumn64})
        UltraDataBand1.ChildBands.AddRange(New Object() {UltraDataBand2})
        UltraDataColumn66.DataType = GetType(Integer)
        UltraDataColumn67.DataType = GetType(Boolean)
        UltraDataBand1.Columns.AddRange(New Object() {UltraDataColumn65, UltraDataColumn66, UltraDataColumn67})
        UltraDataColumn68.DataType = GetType(Date)
        UltraDataColumn74.DataType = GetType(Double)
        UltraDataColumn75.DataType = GetType(Integer)
        UltraDataColumn76.DataType = GetType(Boolean)
        UltraDataColumn77.DataType = GetType(Integer)
        UltraDataColumn78.DataType = GetType(Double)
        UltraDataBand7.Columns.AddRange(New Object() {UltraDataColumn68, UltraDataColumn69, UltraDataColumn70, UltraDataColumn71, UltraDataColumn72, UltraDataColumn73, UltraDataColumn74, UltraDataColumn75, UltraDataColumn76, UltraDataColumn77, UltraDataColumn78})
        UltraDataColumn79.DataType = GetType(Date)
        UltraDataColumn84.DataType = GetType(Integer)
        UltraDataColumn85.DataType = GetType(Integer)
        UltraDataColumn86.DataType = GetType(Boolean)
        UltraDataColumn87.DataType = GetType(Integer)
        UltraDataBand8.Columns.AddRange(New Object() {UltraDataColumn79, UltraDataColumn80, UltraDataColumn81, UltraDataColumn82, UltraDataColumn83, UltraDataColumn84, UltraDataColumn85, UltraDataColumn86, UltraDataColumn87})
        UltraDataBand6.ChildBands.AddRange(New Object() {UltraDataBand7, UltraDataBand8})
        UltraDataColumn89.DataType = GetType(Double)
        UltraDataColumn90.DataType = GetType(Integer)
        UltraDataColumn91.DataType = GetType(Boolean)
        UltraDataColumn92.DataType = GetType(Integer)
        UltraDataBand6.Columns.AddRange(New Object() {UltraDataColumn88, UltraDataColumn89, UltraDataColumn90, UltraDataColumn91, UltraDataColumn92})
        UltraDataColumn93.DataType = GetType(Date)
        UltraDataColumn98.DataType = GetType(Integer)
        UltraDataColumn100.DataType = GetType(Boolean)
        UltraDataColumn101.DataType = GetType(Integer)
        UltraDataBand10.Columns.AddRange(New Object() {UltraDataColumn93, UltraDataColumn94, UltraDataColumn95, UltraDataColumn96, UltraDataColumn97, UltraDataColumn98, UltraDataColumn99, UltraDataColumn100, UltraDataColumn101})
        UltraDataBand9.ChildBands.AddRange(New Object() {UltraDataBand10})
        UltraDataColumn103.DataType = GetType(Boolean)
        UltraDataColumn104.DataType = GetType(Integer)
        UltraDataBand9.Columns.AddRange(New Object() {UltraDataColumn102, UltraDataColumn103, UltraDataColumn104})
        UltraDataColumn105.DataType = GetType(Date)
        UltraDataColumn110.DataType = GetType(Integer)
        UltraDataColumn112.DataType = GetType(Boolean)
        UltraDataColumn113.DataType = GetType(Integer)
        UltraDataBand12.Columns.AddRange(New Object() {UltraDataColumn105, UltraDataColumn106, UltraDataColumn107, UltraDataColumn108, UltraDataColumn109, UltraDataColumn110, UltraDataColumn111, UltraDataColumn112, UltraDataColumn113})
        UltraDataBand11.ChildBands.AddRange(New Object() {UltraDataBand12})
        UltraDataBand11.Columns.AddRange(New Object() {UltraDataColumn114})
        UltraDataBand13.Columns.AddRange(New Object() {UltraDataColumn115})
        Me.dsItems.Band.ChildBands.AddRange(New Object() {UltraDataBand1, UltraDataBand6, UltraDataBand9, UltraDataBand11, UltraDataBand13})
        Me.dsItems.Band.Columns.AddRange(New Object() {UltraDataColumn116, UltraDataColumn117, UltraDataColumn118})
        Me.dsItems.Band.Key = "summ"
        '
        'bwLoadSubItems
        '
        '
        'bwUpdateDoctorReferral
        '
        '
        'bwUpdateGroupBonus
        '
        '
        'uc工獎檢視總表
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.grdResult)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "uc工獎檢視總表"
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
    Friend WithEvents bwUpdateGroupBonus As System.ComponentModel.BackgroundWorker
End Class
