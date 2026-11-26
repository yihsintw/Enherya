<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmOrderSearch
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
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("ord010", -1)
        Dim UltraGridColumn101 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pkey")
        Dim UltraGridColumn102 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
        Dim Appearance147 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance148 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn103 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_id")
        Dim UltraGridColumn104 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("photoshot_compare")
        Dim UltraGridColumn105 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("phone_afterservice")
        Dim UltraGridColumn106 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payable_amount")
        Dim Appearance149 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance150 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn107 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_paidoff")
        Dim UltraGridColumn108 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_closed")
        Dim UltraGridColumn109 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name")
        Dim Appearance151 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance152 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn110 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_name")
        Dim Appearance153 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance154 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn111 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_date")
        Dim Appearance155 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance156 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn112 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("balance")
        Dim Appearance157 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance158 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn113 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_force_closed")
        Dim UltraGridColumn114 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payment")
        Dim Appearance159 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance160 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn115 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_approved")
        Dim UltraGridColumn116 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ord010_items")
        Dim UltraGridColumn117 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ord020_items")
        Dim UltraGridColumn118 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ord010_balance")
        Dim UltraGridColumn119 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ord010_payment")
        Dim UltraGridColumn120 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("btnStatus", 0)
        Dim Appearance161 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance162 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance163 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance164 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand2 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("ord010_items", 0)
        Dim UltraGridColumn121 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pkey")
        Dim UltraGridColumn122 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ord_pkey")
        Dim UltraGridColumn123 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("heal_detail_no")
        Dim Appearance165 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance166 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn124 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("method_code")
        Dim UltraGridColumn125 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("qty")
        Dim Appearance167 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance168 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn126 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_count")
        Dim Appearance169 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance170 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn127 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_price")
        Dim Appearance171 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance172 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn128 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("discount")
        Dim Appearance173 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance174 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn129 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_id")
        Dim UltraGridColumn130 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_date")
        Dim UltraGridColumn131 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("additional_items")
        Dim UltraGridColumn132 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("master_name")
        Dim UltraGridColumn133 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("item_name")
        Dim UltraGridColumn134 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_method")
        Dim UltraGridColumn135 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("detail_name")
        Dim Appearance175 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance176 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn136 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_type")
        Dim Appearance177 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance178 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn137 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("defined_price")
        Dim Appearance179 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance180 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn138 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("base_price")
        Dim Appearance181 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance182 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn139 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("shared_payment")
        Dim Appearance183 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance184 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn140 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("citems")
        Dim UltraGridColumn141 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("event")
        Dim Appearance185 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance186 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand3 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("citems", 1)
        Dim UltraGridColumn142 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ckey")
        Dim UltraGridColumn143 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("parent_ckey")
        Dim UltraGridColumn144 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pkey")
        Dim UltraGridColumn145 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ord_pkey")
        Dim UltraGridColumn146 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("heal_detail_no")
        Dim UltraGridColumn147 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("detail_name")
        Dim UltraGridColumn148 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("method_code")
        Dim UltraGridColumn149 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("qty")
        Dim Appearance187 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance188 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn150 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_count")
        Dim Appearance189 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance190 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn151 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("original_sale_price")
        Dim Appearance191 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance192 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn152 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("original_discount")
        Dim Appearance193 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance194 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn153 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_method")
        Dim UltraGridColumn154 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("defined_price")
        Dim Appearance195 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance196 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn155 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("base_price")
        Dim Appearance197 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance198 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn156 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("shared_payment")
        Dim Appearance199 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance200 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance201 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand4 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("event", 1)
        Dim UltraGridColumn157 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_type")
        Dim Appearance202 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance203 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn158 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("item_no")
        Dim Appearance204 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance205 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn159 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("item_name")
        Dim Appearance206 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance207 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn160 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("qty")
        Dim Appearance208 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance209 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn161 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("unit")
        Dim Appearance210 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance211 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn162 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("event_sale_price")
        Dim Appearance212 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance213 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn163 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("shared_payment")
        Dim Appearance214 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance215 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance216 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance217 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand5 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("ord020_items", 0)
        Dim UltraGridColumn164 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pkey")
        Dim UltraGridColumn165 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("orderP_num")
        Dim UltraGridColumn166 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod_no")
        Dim Appearance218 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance219 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn167 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod_name")
        Dim Appearance220 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance221 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn168 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod_spec")
        Dim Appearance222 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance223 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn169 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod_unit")
        Dim Appearance224 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance225 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn170 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("qty")
        Dim Appearance226 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance227 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn171 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("unit_price")
        Dim Appearance228 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance229 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn172 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_type")
        Dim Appearance230 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance231 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn173 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("defined_price")
        Dim UltraGridColumn174 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_price")
        Dim Appearance232 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance233 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn175 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("base_price")
        Dim Appearance234 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance235 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn176 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("shared_payment")
        Dim Appearance236 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance237 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance238 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance239 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand6 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("ord010_balance", 0)
        Dim UltraGridColumn177 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pkey")
        Dim UltraGridColumn178 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ord_pkey")
        Dim UltraGridColumn179 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("heal_detail_no")
        Dim UltraGridColumn180 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_count")
        Dim Appearance240 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance241 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn181 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("master_name")
        Dim UltraGridColumn182 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("item_name")
        Dim UltraGridColumn183 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("detail_name")
        Dim UltraGridColumn184 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("laser_count")
        Dim Appearance242 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance243 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn185 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("niddle_count")
        Dim Appearance244 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance245 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn186 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("nursing_count")
        Dim Appearance246 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance247 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn187 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("balance")
        Dim Appearance248 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance249 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance250 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn188 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("micro_count")
        Dim Appearance251 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance252 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn189 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("operate_count")
        Dim Appearance253 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance254 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance255 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance256 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand7 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("ord010_payment", 0)
        Dim UltraGridColumn190 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pkey")
        Dim UltraGridColumn191 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
        Dim UltraGridColumn192 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payment_type")
        Dim UltraGridColumn193 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payment_descr")
        Dim Appearance257 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance258 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn194 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("amount")
        Dim Appearance259 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance260 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn195 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_id")
        Dim UltraGridColumn196 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_date")
        Dim Appearance261 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance262 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn197 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_name")
        Dim Appearance263 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance264 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn198 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("bank_name")
        Dim Appearance265 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance266 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn199 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("accounted")
        Dim UltraGridColumn200 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_reviewed")
        Dim Appearance267 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance268 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance121 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance122 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance123 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance125 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance126 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataBand1 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("ord010_items")
        Dim UltraDataBand2 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("citems")
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ckey")
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("parent_ckey")
        Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn4 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ord_pkey")
        Dim UltraDataColumn5 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("heal_detail_no")
        Dim UltraDataColumn6 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("detail_name")
        Dim UltraDataColumn7 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("method_code")
        Dim UltraDataColumn8 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("qty")
        Dim UltraDataColumn9 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_count")
        Dim UltraDataColumn10 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("original_sale_price")
        Dim UltraDataColumn11 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("original_discount")
        Dim UltraDataColumn12 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_method")
        Dim UltraDataColumn13 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("defined_price")
        Dim UltraDataColumn14 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("base_price")
        Dim UltraDataColumn15 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("shared_payment")
        Dim UltraDataBand3 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("event")
        Dim UltraDataColumn16 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_type")
        Dim UltraDataColumn17 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("item_no")
        Dim UltraDataColumn18 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("item_name")
        Dim UltraDataColumn19 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("qty")
        Dim UltraDataColumn20 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("unit")
        Dim UltraDataColumn21 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("event_sale_price")
        Dim UltraDataColumn22 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("shared_payment")
        Dim UltraDataColumn23 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn24 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ord_pkey")
        Dim UltraDataColumn25 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("heal_detail_no")
        Dim UltraDataColumn26 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("method_code")
        Dim UltraDataColumn27 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("qty")
        Dim UltraDataColumn28 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_count")
        Dim UltraDataColumn29 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_price")
        Dim UltraDataColumn30 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("discount")
        Dim UltraDataColumn31 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_id")
        Dim UltraDataColumn32 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_date")
        Dim UltraDataColumn33 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("additional_items")
        Dim UltraDataColumn34 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("master_name")
        Dim UltraDataColumn35 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("item_name")
        Dim UltraDataColumn36 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_method")
        Dim UltraDataColumn37 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("detail_name")
        Dim UltraDataColumn38 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_type")
        Dim UltraDataColumn39 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("defined_price")
        Dim UltraDataColumn40 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("base_price")
        Dim UltraDataColumn41 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("shared_payment")
        Dim UltraDataBand4 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("ord020_items")
        Dim UltraDataColumn42 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn43 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("orderP_num")
        Dim UltraDataColumn44 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_no")
        Dim UltraDataColumn45 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_name")
        Dim UltraDataColumn46 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_spec")
        Dim UltraDataColumn47 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_unit")
        Dim UltraDataColumn48 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("qty")
        Dim UltraDataColumn49 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("unit_price")
        Dim UltraDataColumn50 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_type")
        Dim UltraDataColumn51 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("defined_price")
        Dim UltraDataColumn52 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_price")
        Dim UltraDataColumn53 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("base_price")
        Dim UltraDataColumn54 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("shared_payment")
        Dim UltraDataBand5 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("ord010_balance")
        Dim UltraDataColumn55 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn56 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ord_pkey")
        Dim UltraDataColumn57 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("heal_detail_no")
        Dim UltraDataColumn58 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_count")
        Dim UltraDataColumn59 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("master_name")
        Dim UltraDataColumn60 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("item_name")
        Dim UltraDataColumn61 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("detail_name")
        Dim UltraDataColumn62 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("laser_count")
        Dim UltraDataColumn63 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("niddle_count")
        Dim UltraDataColumn64 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("nursing_count")
        Dim UltraDataColumn65 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("balance")
        Dim UltraDataColumn66 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("micro_count")
        Dim UltraDataColumn67 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("operate_count")
        Dim UltraDataBand6 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("ord010_payment")
        Dim UltraDataColumn68 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn69 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn70 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payment_type")
        Dim UltraDataColumn71 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payment_descr")
        Dim UltraDataColumn72 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("amount")
        Dim UltraDataColumn73 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_id")
        Dim UltraDataColumn74 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_date")
        Dim UltraDataColumn75 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_name")
        Dim UltraDataColumn76 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("bank_name")
        Dim UltraDataColumn77 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("accounted")
        Dim UltraDataColumn78 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_reviewed")
        Dim UltraDataColumn79 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn80 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn81 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_id")
        Dim UltraDataColumn82 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("photoshot_compare")
        Dim UltraDataColumn83 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("phone_afterservice")
        Dim UltraDataColumn84 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payable_amount")
        Dim UltraDataColumn85 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_paidoff")
        Dim UltraDataColumn86 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_closed")
        Dim UltraDataColumn87 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn88 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_name")
        Dim UltraDataColumn89 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_date")
        Dim UltraDataColumn90 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("balance")
        Dim UltraDataColumn91 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_force_closed")
        Dim UltraDataColumn92 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payment")
        Dim UltraDataColumn93 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_approved")
        Dim Appearance52 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmOrderSearch))
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance70 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance95 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance124 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance119 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance54 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance130 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance289 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance96 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance53 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance56 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance57 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance58 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("MainMenu")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuExit")
        Dim ButtonTool3 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuModifyOrder")
        Dim ButtonTool10 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuPrint")
        Dim ButtonTool13 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuOrdPRec")
        Dim ButtonTool11 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuCustInfo")
        Dim ButtonTool5 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuConsult")
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuExit")
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool8 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuConsult")
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool4 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuModifyOrder")
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool9 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuPrint")
        Dim ButtonTool12 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuCustInfo")
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool14 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuOrdPRec")
        Dim Appearance104 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.FrmAppointmentSearch_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        Me.grdResult = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.UltraCalcManager1 = New Infragistics.Win.UltraWinCalcManager.UltraCalcManager(Me.components)
        Me.dsOrd010 = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.UltraPanel1 = New Infragistics.Win.Misc.UltraPanel()
        Me.pb = New Clinic13.ucProgressBar()
        Me.btnSearch = New Infragistics.Win.Misc.UltraButton()
        Me.ImageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.btnEmpSelect = New Infragistics.Win.Misc.UltraButton()
        Me.txtCreateName = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel5 = New Infragistics.Win.Misc.UltraLabel()
        Me.dtpPaymentDate2 = New Infragistics.Win.UltraWinEditors.UltraDateTimeEditor()
        Me.UltraLabel7 = New Infragistics.Win.Misc.UltraLabel()
        Me.dtpPaymentDate = New Infragistics.Win.UltraWinEditors.UltraDateTimeEditor()
        Me.UltraLabel6 = New Infragistics.Win.Misc.UltraLabel()
        Me.cbxOrderStatus = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel4 = New Infragistics.Win.Misc.UltraLabel()
        Me.cbxBalanceStatus = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.btnCustSearch = New Infragistics.Win.Misc.UltraButton()
        Me.txtCustName = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel()
        Me.dtpOrderDate = New Infragistics.Win.UltraWinEditors.UltraDateTimeEditor()
        Me.UltraLabel9 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtOrdNo = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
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
        Me.Qqq = New System.Windows.Forms.ToolStripMenuItem()
        Me.bwSearch = New System.ComponentModel.BackgroundWorker()
        Me.bwLoadSubItems = New System.ComponentModel.BackgroundWorker()
        Me.FrmAppointmentSearch_Fill_Panel.ClientArea.SuspendLayout()
        Me.FrmAppointmentSearch_Fill_Panel.SuspendLayout()
        CType(Me.grdResult, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraCalcManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsOrd010, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.UltraPanel1.ClientArea.SuspendLayout()
        Me.UltraPanel1.SuspendLayout()
        CType(Me.txtCreateName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtpPaymentDate2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtpPaymentDate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cbxOrderStatus, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cbxBalanceStatus, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCustName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtpOrderDate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtOrdNo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.UltraPanel2.ClientArea.SuspendLayout()
        Me.UltraPanel2.SuspendLayout()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ContextMenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'FrmAppointmentSearch_Fill_Panel
        '
        '
        'FrmAppointmentSearch_Fill_Panel.ClientArea
        '
        Me.FrmAppointmentSearch_Fill_Panel.ClientArea.Controls.Add(Me.grdResult)
        Me.FrmAppointmentSearch_Fill_Panel.ClientArea.Controls.Add(Me.UltraPanel1)
        Me.FrmAppointmentSearch_Fill_Panel.ClientArea.Controls.Add(Me.btnClose)
        Me.FrmAppointmentSearch_Fill_Panel.ClientArea.Controls.Add(Me.UltraPanel2)
        Me.FrmAppointmentSearch_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        resources.ApplyResources(Me.FrmAppointmentSearch_Fill_Panel, "FrmAppointmentSearch_Fill_Panel")
        Me.FrmAppointmentSearch_Fill_Panel.Name = "FrmAppointmentSearch_Fill_Panel"
        '
        'grdResult
        '
        Me.grdResult.CalcManager = Me.UltraCalcManager1
        Me.grdResult.DataSource = Me.dsOrd010
        Appearance6.BackColor = System.Drawing.Color.White
        Appearance6.BackGradientStyle = Infragistics.Win.GradientStyle.None
        resources.ApplyResources(Appearance6.FontData, "Appearance6.FontData")
        resources.ApplyResources(Appearance6, "Appearance6")
        Appearance6.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Appearance = Appearance6
        UltraGridColumn101.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn101.Header.VisiblePosition = 0
        UltraGridColumn101.Hidden = True
        UltraGridColumn101.Width = 73
        UltraGridColumn102.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance147, "Appearance147")
        Appearance147.ForceApplyResources = ""
        UltraGridColumn102.CellAppearance = Appearance147
        resources.ApplyResources(Appearance148, "Appearance148")
        Appearance148.ForceApplyResources = ""
        UltraGridColumn102.Header.Appearance = Appearance148
        resources.ApplyResources(UltraGridColumn102.Header, "UltraGridColumn102.Header")
        UltraGridColumn102.Header.VisiblePosition = 2
        UltraGridColumn102.Width = 122
        UltraGridColumn102.ForceApplyResources = "Header"
        UltraGridColumn103.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn103.Header.VisiblePosition = 3
        UltraGridColumn103.Hidden = True
        UltraGridColumn103.Width = 58
        UltraGridColumn104.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn104.Header, "UltraGridColumn104.Header")
        UltraGridColumn104.Header.VisiblePosition = 5
        UltraGridColumn104.Hidden = True
        UltraGridColumn104.Width = 125
        UltraGridColumn104.ForceApplyResources = "Header"
        UltraGridColumn105.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn105.Header, "UltraGridColumn105.Header")
        UltraGridColumn105.Header.VisiblePosition = 6
        UltraGridColumn105.Hidden = True
        UltraGridColumn105.Width = 125
        UltraGridColumn105.ForceApplyResources = "Header"
        UltraGridColumn106.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance149, "Appearance149")
        Appearance149.ForceApplyResources = ""
        UltraGridColumn106.CellAppearance = Appearance149
        resources.ApplyResources(UltraGridColumn106, "UltraGridColumn106")
        resources.ApplyResources(Appearance150, "Appearance150")
        Appearance150.ForceApplyResources = ""
        UltraGridColumn106.Header.Appearance = Appearance150
        resources.ApplyResources(UltraGridColumn106.Header, "UltraGridColumn106.Header")
        UltraGridColumn106.Header.VisiblePosition = 7
        UltraGridColumn106.Width = 85
        UltraGridColumn106.ForceApplyResources = "|Header"
        UltraGridColumn107.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn107.Header, "UltraGridColumn107.Header")
        UltraGridColumn107.Header.VisiblePosition = 10
        UltraGridColumn107.Hidden = True
        UltraGridColumn107.Width = 133
        UltraGridColumn107.ForceApplyResources = "Header"
        UltraGridColumn108.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn108.Header, "UltraGridColumn108.Header")
        UltraGridColumn108.Header.VisiblePosition = 11
        UltraGridColumn108.Hidden = True
        UltraGridColumn108.Width = 98
        UltraGridColumn108.ForceApplyResources = "Header"
        UltraGridColumn109.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance151, "Appearance151")
        Appearance151.ForceApplyResources = ""
        UltraGridColumn109.CellAppearance = Appearance151
        resources.ApplyResources(Appearance152, "Appearance152")
        Appearance152.ForceApplyResources = ""
        UltraGridColumn109.Header.Appearance = Appearance152
        resources.ApplyResources(UltraGridColumn109.Header, "UltraGridColumn109.Header")
        UltraGridColumn109.Header.VisiblePosition = 4
        UltraGridColumn109.Width = 286
        UltraGridColumn109.ForceApplyResources = "Header"
        UltraGridColumn110.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance153, "Appearance153")
        Appearance153.ForceApplyResources = ""
        UltraGridColumn110.CellAppearance = Appearance153
        resources.ApplyResources(Appearance154, "Appearance154")
        Appearance154.ForceApplyResources = ""
        UltraGridColumn110.Header.Appearance = Appearance154
        resources.ApplyResources(UltraGridColumn110.Header, "UltraGridColumn110.Header")
        UltraGridColumn110.Header.VisiblePosition = 12
        UltraGridColumn110.Width = 97
        UltraGridColumn110.ForceApplyResources = "Header"
        UltraGridColumn111.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance155, "Appearance155")
        Appearance155.ForceApplyResources = ""
        UltraGridColumn111.CellAppearance = Appearance155
        resources.ApplyResources(Appearance156, "Appearance156")
        Appearance156.ForceApplyResources = ""
        UltraGridColumn111.Header.Appearance = Appearance156
        resources.ApplyResources(UltraGridColumn111.Header, "UltraGridColumn111.Header")
        UltraGridColumn111.Header.VisiblePosition = 1
        UltraGridColumn111.MaskDisplayMode = Infragistics.Win.UltraWinMaskedEdit.MaskMode.IncludeLiterals
        UltraGridColumn111.Width = 140
        UltraGridColumn111.ForceApplyResources = "Header"
        UltraGridColumn112.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance157, "Appearance157")
        Appearance157.ForceApplyResources = ""
        UltraGridColumn112.CellAppearance = Appearance157
        resources.ApplyResources(UltraGridColumn112, "UltraGridColumn112")
        resources.ApplyResources(Appearance158, "Appearance158")
        Appearance158.ForceApplyResources = ""
        UltraGridColumn112.Header.Appearance = Appearance158
        resources.ApplyResources(UltraGridColumn112.Header, "UltraGridColumn112.Header")
        UltraGridColumn112.Header.VisiblePosition = 9
        UltraGridColumn112.Width = 97
        UltraGridColumn112.ForceApplyResources = "|Header"
        UltraGridColumn113.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn113.Header.VisiblePosition = 13
        UltraGridColumn113.Hidden = True
        UltraGridColumn114.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance159, "Appearance159")
        Appearance159.ForceApplyResources = ""
        UltraGridColumn114.CellAppearance = Appearance159
        resources.ApplyResources(UltraGridColumn114, "UltraGridColumn114")
        resources.ApplyResources(Appearance160, "Appearance160")
        Appearance160.ForceApplyResources = ""
        UltraGridColumn114.Header.Appearance = Appearance160
        resources.ApplyResources(UltraGridColumn114.Header, "UltraGridColumn114.Header")
        UltraGridColumn114.Header.VisiblePosition = 8
        UltraGridColumn114.ForceApplyResources = "|Header"
        UltraGridColumn115.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn115.Header, "UltraGridColumn115.Header")
        UltraGridColumn115.Header.VisiblePosition = 14
        UltraGridColumn115.ForceApplyResources = "Header"
        UltraGridColumn116.Header.VisiblePosition = 16
        UltraGridColumn117.Header.VisiblePosition = 19
        UltraGridColumn118.Header.VisiblePosition = 18
        UltraGridColumn119.Header.VisiblePosition = 17
        UltraGridColumn120.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        UltraGridColumn120.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance161, "Appearance161")
        Appearance161.ForceApplyResources = ""
        UltraGridColumn120.CellAppearance = Appearance161
        resources.ApplyResources(Appearance162, "Appearance162")
        Appearance162.ForceApplyResources = ""
        UltraGridColumn120.CellButtonAppearance = Appearance162
        UltraGridColumn120.Formula = "if( [is_force_closed] , ""強制結案"" , if( [is_closed] , ""已結案"" , ""未結案"" ))"
        resources.ApplyResources(Appearance163, "Appearance163")
        Appearance163.ForceApplyResources = ""
        UltraGridColumn120.Header.Appearance = Appearance163
        resources.ApplyResources(UltraGridColumn120.Header, "UltraGridColumn120.Header")
        UltraGridColumn120.Header.VisiblePosition = 15
        UltraGridColumn120.Width = 101
        UltraGridColumn120.ForceApplyResources = "Header"
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn101, UltraGridColumn102, UltraGridColumn103, UltraGridColumn104, UltraGridColumn105, UltraGridColumn106, UltraGridColumn107, UltraGridColumn108, UltraGridColumn109, UltraGridColumn110, UltraGridColumn111, UltraGridColumn112, UltraGridColumn113, UltraGridColumn114, UltraGridColumn115, UltraGridColumn116, UltraGridColumn117, UltraGridColumn118, UltraGridColumn119, UltraGridColumn120})
        UltraGridBand1.Header.Caption = resources.GetString("resource.Caption")
        Appearance164.BackGradientStyle = Infragistics.Win.GradientStyle.None
        resources.ApplyResources(Appearance164.FontData, "Appearance164.FontData")
        Appearance164.ForceApplyResources = "FontData"
        UltraGridBand1.Override.CellAppearance = Appearance164
        UltraGridColumn121.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn121.Header.VisiblePosition = 0
        UltraGridColumn121.Hidden = True
        UltraGridColumn121.Width = 54
        UltraGridColumn122.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn122.Header.VisiblePosition = 1
        UltraGridColumn122.Hidden = True
        UltraGridColumn122.Width = 130
        UltraGridColumn123.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance165, "Appearance165")
        Appearance165.ForceApplyResources = ""
        UltraGridColumn123.CellAppearance = Appearance165
        resources.ApplyResources(Appearance166, "Appearance166")
        Appearance166.ForceApplyResources = ""
        UltraGridColumn123.Header.Appearance = Appearance166
        resources.ApplyResources(UltraGridColumn123.Header, "UltraGridColumn123.Header")
        UltraGridColumn123.Header.VisiblePosition = 4
        UltraGridColumn123.Width = 98
        UltraGridColumn123.ForceApplyResources = "Header"
        UltraGridColumn124.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn124.Header.VisiblePosition = 5
        UltraGridColumn124.Hidden = True
        UltraGridColumn125.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance167, "Appearance167")
        Appearance167.ForceApplyResources = ""
        UltraGridColumn125.CellAppearance = Appearance167
        resources.ApplyResources(Appearance168, "Appearance168")
        Appearance168.ForceApplyResources = ""
        UltraGridColumn125.Header.Appearance = Appearance168
        resources.ApplyResources(UltraGridColumn125.Header, "UltraGridColumn125.Header")
        UltraGridColumn125.Header.VisiblePosition = 9
        UltraGridColumn125.Width = 85
        UltraGridColumn125.ForceApplyResources = "Header"
        UltraGridColumn126.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance169, "Appearance169")
        Appearance169.ForceApplyResources = ""
        UltraGridColumn126.CellAppearance = Appearance169
        resources.ApplyResources(Appearance170, "Appearance170")
        Appearance170.ForceApplyResources = ""
        UltraGridColumn126.Header.Appearance = Appearance170
        resources.ApplyResources(UltraGridColumn126.Header, "UltraGridColumn126.Header")
        UltraGridColumn126.Header.VisiblePosition = 10
        UltraGridColumn126.Width = 79
        UltraGridColumn126.ForceApplyResources = "Header"
        UltraGridColumn127.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance171, "Appearance171")
        Appearance171.ForceApplyResources = ""
        UltraGridColumn127.CellAppearance = Appearance171
        resources.ApplyResources(UltraGridColumn127, "UltraGridColumn127")
        resources.ApplyResources(Appearance172, "Appearance172")
        Appearance172.ForceApplyResources = ""
        UltraGridColumn127.Header.Appearance = Appearance172
        resources.ApplyResources(UltraGridColumn127.Header, "UltraGridColumn127.Header")
        UltraGridColumn127.Header.VisiblePosition = 15
        UltraGridColumn127.Width = 91
        UltraGridColumn127.ForceApplyResources = "|Header"
        UltraGridColumn128.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance173, "Appearance173")
        Appearance173.ForceApplyResources = ""
        UltraGridColumn128.CellAppearance = Appearance173
        resources.ApplyResources(UltraGridColumn128, "UltraGridColumn128")
        resources.ApplyResources(Appearance174, "Appearance174")
        Appearance174.ForceApplyResources = ""
        UltraGridColumn128.Header.Appearance = Appearance174
        resources.ApplyResources(UltraGridColumn128.Header, "UltraGridColumn128.Header")
        UltraGridColumn128.Header.VisiblePosition = 12
        UltraGridColumn128.Width = 89
        UltraGridColumn128.ForceApplyResources = "|Header"
        UltraGridColumn129.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn129.Header.VisiblePosition = 13
        UltraGridColumn129.Hidden = True
        UltraGridColumn130.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn130.Header.VisiblePosition = 14
        UltraGridColumn130.Hidden = True
        UltraGridColumn131.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn131.Header, "UltraGridColumn131.Header")
        UltraGridColumn131.Header.VisiblePosition = 16
        UltraGridColumn131.Hidden = True
        UltraGridColumn131.Width = 165
        UltraGridColumn131.ForceApplyResources = "Header"
        UltraGridColumn132.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn132.Header, "UltraGridColumn132.Header")
        UltraGridColumn132.Header.VisiblePosition = 6
        UltraGridColumn132.Hidden = True
        UltraGridColumn132.Width = 133
        UltraGridColumn132.ForceApplyResources = "Header"
        UltraGridColumn133.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn133.Header, "UltraGridColumn133.Header")
        UltraGridColumn133.Header.VisiblePosition = 7
        UltraGridColumn133.Hidden = True
        UltraGridColumn133.Width = 123
        UltraGridColumn133.ForceApplyResources = "Header"
        UltraGridColumn134.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn134.Header, "UltraGridColumn134.Header")
        UltraGridColumn134.Header.VisiblePosition = 3
        UltraGridColumn134.Hidden = True
        UltraGridColumn134.Width = 81
        UltraGridColumn134.ForceApplyResources = "Header"
        UltraGridColumn135.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance175, "Appearance175")
        Appearance175.ForceApplyResources = ""
        UltraGridColumn135.CellAppearance = Appearance175
        resources.ApplyResources(Appearance176, "Appearance176")
        Appearance176.ForceApplyResources = ""
        UltraGridColumn135.Header.Appearance = Appearance176
        resources.ApplyResources(UltraGridColumn135.Header, "UltraGridColumn135.Header")
        UltraGridColumn135.Header.VisiblePosition = 8
        UltraGridColumn135.Width = 257
        UltraGridColumn135.ForceApplyResources = "Header"
        UltraGridColumn136.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance177, "Appearance177")
        Appearance177.ForceApplyResources = ""
        UltraGridColumn136.CellAppearance = Appearance177
        resources.ApplyResources(Appearance178, "Appearance178")
        Appearance178.ForceApplyResources = ""
        UltraGridColumn136.Header.Appearance = Appearance178
        resources.ApplyResources(UltraGridColumn136.Header, "UltraGridColumn136.Header")
        UltraGridColumn136.Header.VisiblePosition = 2
        UltraGridColumn136.Width = 96
        UltraGridColumn136.ForceApplyResources = "Header"
        UltraGridColumn137.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance179, "Appearance179")
        Appearance179.ForceApplyResources = ""
        UltraGridColumn137.CellAppearance = Appearance179
        resources.ApplyResources(UltraGridColumn137, "UltraGridColumn137")
        resources.ApplyResources(Appearance180, "Appearance180")
        Appearance180.ForceApplyResources = ""
        UltraGridColumn137.Header.Appearance = Appearance180
        resources.ApplyResources(UltraGridColumn137.Header, "UltraGridColumn137.Header")
        UltraGridColumn137.Header.VisiblePosition = 11
        UltraGridColumn137.Width = 94
        UltraGridColumn137.ForceApplyResources = "|Header"
        UltraGridColumn138.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance181, "Appearance181")
        Appearance181.ForceApplyResources = ""
        UltraGridColumn138.CellAppearance = Appearance181
        resources.ApplyResources(UltraGridColumn138, "UltraGridColumn138")
        resources.ApplyResources(Appearance182, "Appearance182")
        Appearance182.ForceApplyResources = ""
        UltraGridColumn138.Header.Appearance = Appearance182
        resources.ApplyResources(UltraGridColumn138.Header, "UltraGridColumn138.Header")
        UltraGridColumn138.Header.VisiblePosition = 17
        UltraGridColumn138.ForceApplyResources = "|Header"
        UltraGridColumn139.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance183, "Appearance183")
        Appearance183.ForceApplyResources = ""
        UltraGridColumn139.CellAppearance = Appearance183
        resources.ApplyResources(UltraGridColumn139, "UltraGridColumn139")
        resources.ApplyResources(Appearance184, "Appearance184")
        Appearance184.ForceApplyResources = ""
        UltraGridColumn139.Header.Appearance = Appearance184
        resources.ApplyResources(UltraGridColumn139.Header, "UltraGridColumn139.Header")
        UltraGridColumn139.Header.VisiblePosition = 18
        UltraGridColumn139.Width = 84
        UltraGridColumn139.ForceApplyResources = "|Header"
        UltraGridColumn140.Header.VisiblePosition = 19
        UltraGridColumn141.Header.VisiblePosition = 20
        UltraGridBand2.Columns.AddRange(New Object() {UltraGridColumn121, UltraGridColumn122, UltraGridColumn123, UltraGridColumn124, UltraGridColumn125, UltraGridColumn126, UltraGridColumn127, UltraGridColumn128, UltraGridColumn129, UltraGridColumn130, UltraGridColumn131, UltraGridColumn132, UltraGridColumn133, UltraGridColumn134, UltraGridColumn135, UltraGridColumn136, UltraGridColumn137, UltraGridColumn138, UltraGridColumn139, UltraGridColumn140, UltraGridColumn141})
        Appearance185.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(255, Byte), Integer))
        UltraGridBand2.Header.Appearance = Appearance185
        UltraGridBand2.Header.Caption = resources.GetString("resource.Caption1")
        UltraGridBand2.HeaderVisible = True
        UltraGridBand2.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        resources.ApplyResources(Appearance186.FontData, "Appearance186.FontData")
        Appearance186.ForceApplyResources = "FontData"
        UltraGridBand2.Override.CellAppearance = Appearance186
        UltraGridColumn142.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn142.Header.VisiblePosition = 0
        UltraGridColumn142.Hidden = True
        UltraGridColumn143.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn143.Header.VisiblePosition = 1
        UltraGridColumn143.Hidden = True
        UltraGridColumn144.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn144.Header.VisiblePosition = 2
        UltraGridColumn144.Hidden = True
        UltraGridColumn145.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn145.Header.VisiblePosition = 3
        UltraGridColumn145.Hidden = True
        UltraGridColumn146.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn146.Header, "UltraGridColumn146.Header")
        UltraGridColumn146.Header.VisiblePosition = 6
        UltraGridColumn146.Width = 122
        UltraGridColumn146.ForceApplyResources = "Header"
        UltraGridColumn147.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn147.Header, "UltraGridColumn147.Header")
        UltraGridColumn147.Header.VisiblePosition = 7
        UltraGridColumn147.Width = 336
        UltraGridColumn147.ForceApplyResources = "Header"
        UltraGridColumn148.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn148.Header, "UltraGridColumn148.Header")
        UltraGridColumn148.Header.VisiblePosition = 4
        UltraGridColumn148.Hidden = True
        UltraGridColumn148.Width = 100
        UltraGridColumn148.ForceApplyResources = "Header"
        UltraGridColumn149.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance187, "Appearance187")
        Appearance187.ForceApplyResources = ""
        UltraGridColumn149.CellAppearance = Appearance187
        resources.ApplyResources(UltraGridColumn149, "UltraGridColumn149")
        resources.ApplyResources(Appearance188, "Appearance188")
        Appearance188.ForceApplyResources = ""
        UltraGridColumn149.Header.Appearance = Appearance188
        resources.ApplyResources(UltraGridColumn149.Header, "UltraGridColumn149.Header")
        UltraGridColumn149.Header.VisiblePosition = 8
        UltraGridColumn149.Width = 85
        UltraGridColumn149.ForceApplyResources = "|Header"
        UltraGridColumn150.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance189, "Appearance189")
        Appearance189.ForceApplyResources = ""
        UltraGridColumn150.CellAppearance = Appearance189
        resources.ApplyResources(UltraGridColumn150, "UltraGridColumn150")
        resources.ApplyResources(Appearance190, "Appearance190")
        Appearance190.ForceApplyResources = ""
        UltraGridColumn150.Header.Appearance = Appearance190
        resources.ApplyResources(UltraGridColumn150.Header, "UltraGridColumn150.Header")
        UltraGridColumn150.Header.VisiblePosition = 9
        UltraGridColumn150.Width = 81
        UltraGridColumn150.ForceApplyResources = "|Header"
        UltraGridColumn151.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance191, "Appearance191")
        Appearance191.ForceApplyResources = ""
        UltraGridColumn151.CellAppearance = Appearance191
        resources.ApplyResources(UltraGridColumn151, "UltraGridColumn151")
        resources.ApplyResources(Appearance192, "Appearance192")
        Appearance192.ForceApplyResources = ""
        UltraGridColumn151.Header.Appearance = Appearance192
        resources.ApplyResources(UltraGridColumn151.Header, "UltraGridColumn151.Header")
        UltraGridColumn151.Header.VisiblePosition = 12
        UltraGridColumn151.Width = 101
        UltraGridColumn151.ForceApplyResources = "|Header"
        UltraGridColumn152.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance193, "Appearance193")
        Appearance193.ForceApplyResources = ""
        UltraGridColumn152.CellAppearance = Appearance193
        resources.ApplyResources(UltraGridColumn152, "UltraGridColumn152")
        resources.ApplyResources(Appearance194, "Appearance194")
        Appearance194.ForceApplyResources = ""
        UltraGridColumn152.Header.Appearance = Appearance194
        resources.ApplyResources(UltraGridColumn152.Header, "UltraGridColumn152.Header")
        UltraGridColumn152.Header.VisiblePosition = 11
        UltraGridColumn152.Width = 97
        UltraGridColumn152.ForceApplyResources = "|Header"
        UltraGridColumn153.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn153.Header, "UltraGridColumn153.Header")
        UltraGridColumn153.Header.VisiblePosition = 5
        UltraGridColumn153.Width = 102
        UltraGridColumn153.ForceApplyResources = "Header"
        UltraGridColumn154.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance195, "Appearance195")
        Appearance195.ForceApplyResources = ""
        UltraGridColumn154.CellAppearance = Appearance195
        resources.ApplyResources(UltraGridColumn154, "UltraGridColumn154")
        resources.ApplyResources(Appearance196, "Appearance196")
        Appearance196.ForceApplyResources = ""
        UltraGridColumn154.Header.Appearance = Appearance196
        resources.ApplyResources(UltraGridColumn154.Header, "UltraGridColumn154.Header")
        UltraGridColumn154.Header.VisiblePosition = 10
        UltraGridColumn154.ForceApplyResources = "|Header"
        UltraGridColumn155.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance197, "Appearance197")
        Appearance197.ForceApplyResources = ""
        UltraGridColumn155.CellAppearance = Appearance197
        resources.ApplyResources(UltraGridColumn155, "UltraGridColumn155")
        resources.ApplyResources(Appearance198, "Appearance198")
        Appearance198.ForceApplyResources = ""
        UltraGridColumn155.Header.Appearance = Appearance198
        resources.ApplyResources(UltraGridColumn155.Header, "UltraGridColumn155.Header")
        UltraGridColumn155.Header.VisiblePosition = 13
        UltraGridColumn155.ForceApplyResources = "|Header"
        UltraGridColumn156.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance199, "Appearance199")
        Appearance199.ForceApplyResources = ""
        UltraGridColumn156.CellAppearance = Appearance199
        resources.ApplyResources(UltraGridColumn156, "UltraGridColumn156")
        resources.ApplyResources(Appearance200, "Appearance200")
        Appearance200.ForceApplyResources = ""
        UltraGridColumn156.Header.Appearance = Appearance200
        resources.ApplyResources(UltraGridColumn156.Header, "UltraGridColumn156.Header")
        UltraGridColumn156.Header.VisiblePosition = 14
        UltraGridColumn156.ForceApplyResources = "|Header"
        UltraGridBand3.Columns.AddRange(New Object() {UltraGridColumn142, UltraGridColumn143, UltraGridColumn144, UltraGridColumn145, UltraGridColumn146, UltraGridColumn147, UltraGridColumn148, UltraGridColumn149, UltraGridColumn150, UltraGridColumn151, UltraGridColumn152, UltraGridColumn153, UltraGridColumn154, UltraGridColumn155, UltraGridColumn156})
        UltraGridBand3.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        resources.ApplyResources(Appearance201.FontData, "Appearance201.FontData")
        Appearance201.ForceApplyResources = "FontData"
        UltraGridBand3.Override.CellAppearance = Appearance201
        UltraGridColumn157.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance202, "Appearance202")
        Appearance202.ForceApplyResources = ""
        UltraGridColumn157.CellAppearance = Appearance202
        resources.ApplyResources(Appearance203, "Appearance203")
        Appearance203.ForceApplyResources = ""
        UltraGridColumn157.Header.Appearance = Appearance203
        resources.ApplyResources(UltraGridColumn157.Header, "UltraGridColumn157.Header")
        UltraGridColumn157.Header.VisiblePosition = 0
        UltraGridColumn157.Width = 99
        UltraGridColumn157.ForceApplyResources = "Header"
        UltraGridColumn158.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance204, "Appearance204")
        Appearance204.ForceApplyResources = ""
        UltraGridColumn158.CellAppearance = Appearance204
        resources.ApplyResources(Appearance205, "Appearance205")
        Appearance205.ForceApplyResources = ""
        UltraGridColumn158.Header.Appearance = Appearance205
        resources.ApplyResources(UltraGridColumn158.Header, "UltraGridColumn158.Header")
        UltraGridColumn158.Header.VisiblePosition = 1
        UltraGridColumn158.ForceApplyResources = "Header"
        UltraGridColumn159.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance206, "Appearance206")
        Appearance206.ForceApplyResources = ""
        UltraGridColumn159.CellAppearance = Appearance206
        resources.ApplyResources(Appearance207, "Appearance207")
        Appearance207.ForceApplyResources = ""
        UltraGridColumn159.Header.Appearance = Appearance207
        resources.ApplyResources(UltraGridColumn159.Header, "UltraGridColumn159.Header")
        UltraGridColumn159.Header.VisiblePosition = 2
        UltraGridColumn159.Width = 287
        UltraGridColumn159.ForceApplyResources = "Header"
        UltraGridColumn160.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance208, "Appearance208")
        Appearance208.ForceApplyResources = ""
        UltraGridColumn160.CellAppearance = Appearance208
        resources.ApplyResources(UltraGridColumn160, "UltraGridColumn160")
        resources.ApplyResources(Appearance209, "Appearance209")
        Appearance209.ForceApplyResources = ""
        UltraGridColumn160.Header.Appearance = Appearance209
        resources.ApplyResources(UltraGridColumn160.Header, "UltraGridColumn160.Header")
        UltraGridColumn160.Header.VisiblePosition = 3
        UltraGridColumn160.Width = 63
        UltraGridColumn160.ForceApplyResources = "|Header"
        UltraGridColumn161.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance210, "Appearance210")
        Appearance210.ForceApplyResources = ""
        UltraGridColumn161.CellAppearance = Appearance210
        resources.ApplyResources(Appearance211, "Appearance211")
        Appearance211.ForceApplyResources = ""
        UltraGridColumn161.Header.Appearance = Appearance211
        resources.ApplyResources(UltraGridColumn161.Header, "UltraGridColumn161.Header")
        UltraGridColumn161.Header.VisiblePosition = 4
        UltraGridColumn161.Width = 235
        UltraGridColumn161.ForceApplyResources = "Header"
        UltraGridColumn162.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance212, "Appearance212")
        Appearance212.ForceApplyResources = ""
        UltraGridColumn162.CellAppearance = Appearance212
        resources.ApplyResources(UltraGridColumn162, "UltraGridColumn162")
        resources.ApplyResources(Appearance213, "Appearance213")
        Appearance213.ForceApplyResources = ""
        UltraGridColumn162.Header.Appearance = Appearance213
        resources.ApplyResources(UltraGridColumn162.Header, "UltraGridColumn162.Header")
        UltraGridColumn162.Header.VisiblePosition = 5
        UltraGridColumn162.Width = 97
        UltraGridColumn162.ForceApplyResources = "|Header"
        UltraGridColumn163.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance214, "Appearance214")
        Appearance214.ForceApplyResources = ""
        UltraGridColumn163.CellAppearance = Appearance214
        resources.ApplyResources(UltraGridColumn163, "UltraGridColumn163")
        resources.ApplyResources(Appearance215, "Appearance215")
        Appearance215.ForceApplyResources = ""
        UltraGridColumn163.Header.Appearance = Appearance215
        resources.ApplyResources(UltraGridColumn163.Header, "UltraGridColumn163.Header")
        UltraGridColumn163.Header.VisiblePosition = 6
        UltraGridColumn163.Width = 97
        UltraGridColumn163.ForceApplyResources = "|Header"
        UltraGridBand4.Columns.AddRange(New Object() {UltraGridColumn157, UltraGridColumn158, UltraGridColumn159, UltraGridColumn160, UltraGridColumn161, UltraGridColumn162, UltraGridColumn163})
        UltraGridBand4.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        resources.ApplyResources(Appearance216.FontData, "Appearance216.FontData")
        Appearance216.ForceApplyResources = "FontData"
        UltraGridBand4.Override.CellAppearance = Appearance216
        resources.ApplyResources(Appearance217.FontData, "Appearance217.FontData")
        Appearance217.ForceApplyResources = "FontData"
        UltraGridBand4.Override.HeaderAppearance = Appearance217
        UltraGridColumn164.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn164.Header.VisiblePosition = 0
        UltraGridColumn164.Hidden = True
        UltraGridColumn165.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn165.Header.VisiblePosition = 1
        UltraGridColumn165.Hidden = True
        UltraGridColumn166.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance218, "Appearance218")
        Appearance218.ForceApplyResources = ""
        UltraGridColumn166.CellAppearance = Appearance218
        resources.ApplyResources(Appearance219, "Appearance219")
        Appearance219.ForceApplyResources = ""
        UltraGridColumn166.Header.Appearance = Appearance219
        resources.ApplyResources(UltraGridColumn166.Header, "UltraGridColumn166.Header")
        UltraGridColumn166.Header.VisiblePosition = 3
        UltraGridColumn166.Width = 98
        UltraGridColumn166.ForceApplyResources = "Header"
        UltraGridColumn167.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance220, "Appearance220")
        Appearance220.ForceApplyResources = ""
        UltraGridColumn167.CellAppearance = Appearance220
        resources.ApplyResources(Appearance221, "Appearance221")
        Appearance221.ForceApplyResources = ""
        UltraGridColumn167.Header.Appearance = Appearance221
        resources.ApplyResources(UltraGridColumn167.Header, "UltraGridColumn167.Header")
        UltraGridColumn167.Header.VisiblePosition = 4
        UltraGridColumn167.Width = 194
        UltraGridColumn167.ForceApplyResources = "Header"
        UltraGridColumn168.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance222, "Appearance222")
        Appearance222.ForceApplyResources = ""
        UltraGridColumn168.CellAppearance = Appearance222
        resources.ApplyResources(Appearance223, "Appearance223")
        Appearance223.ForceApplyResources = ""
        UltraGridColumn168.Header.Appearance = Appearance223
        resources.ApplyResources(UltraGridColumn168.Header, "UltraGridColumn168.Header")
        UltraGridColumn168.Header.VisiblePosition = 5
        UltraGridColumn168.Width = 99
        UltraGridColumn168.ForceApplyResources = "Header"
        UltraGridColumn169.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance224, "Appearance224")
        Appearance224.ForceApplyResources = ""
        UltraGridColumn169.CellAppearance = Appearance224
        resources.ApplyResources(Appearance225, "Appearance225")
        Appearance225.ForceApplyResources = ""
        UltraGridColumn169.Header.Appearance = Appearance225
        resources.ApplyResources(UltraGridColumn169.Header, "UltraGridColumn169.Header")
        UltraGridColumn169.Header.VisiblePosition = 6
        UltraGridColumn169.Width = 85
        UltraGridColumn169.ForceApplyResources = "Header"
        UltraGridColumn170.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance226, "Appearance226")
        Appearance226.ForceApplyResources = ""
        UltraGridColumn170.CellAppearance = Appearance226
        resources.ApplyResources(Appearance227, "Appearance227")
        Appearance227.ForceApplyResources = ""
        UltraGridColumn170.Header.Appearance = Appearance227
        resources.ApplyResources(UltraGridColumn170.Header, "UltraGridColumn170.Header")
        UltraGridColumn170.Header.VisiblePosition = 9
        UltraGridColumn170.Width = 81
        UltraGridColumn170.ForceApplyResources = "Header"
        UltraGridColumn171.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance228, "Appearance228")
        Appearance228.ForceApplyResources = ""
        UltraGridColumn171.CellAppearance = Appearance228
        resources.ApplyResources(Appearance229, "Appearance229")
        Appearance229.ForceApplyResources = ""
        UltraGridColumn171.Header.Appearance = Appearance229
        resources.ApplyResources(UltraGridColumn171.Header, "UltraGridColumn171.Header")
        UltraGridColumn171.Header.VisiblePosition = 8
        UltraGridColumn171.Width = 73
        UltraGridColumn171.ForceApplyResources = "Header"
        UltraGridColumn172.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance230, "Appearance230")
        Appearance230.ForceApplyResources = ""
        UltraGridColumn172.CellAppearance = Appearance230
        resources.ApplyResources(Appearance231, "Appearance231")
        Appearance231.ForceApplyResources = ""
        UltraGridColumn172.Header.Appearance = Appearance231
        resources.ApplyResources(UltraGridColumn172.Header, "UltraGridColumn172.Header")
        UltraGridColumn172.Header.VisiblePosition = 2
        UltraGridColumn172.ForceApplyResources = "Header"
        UltraGridColumn173.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn173.Header, "UltraGridColumn173.Header")
        UltraGridColumn173.Header.VisiblePosition = 7
        UltraGridColumn173.ForceApplyResources = "Header"
        UltraGridColumn174.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance232, "Appearance232")
        Appearance232.ForceApplyResources = ""
        UltraGridColumn174.CellAppearance = Appearance232
        resources.ApplyResources(UltraGridColumn174, "UltraGridColumn174")
        resources.ApplyResources(Appearance233, "Appearance233")
        Appearance233.ForceApplyResources = ""
        UltraGridColumn174.Header.Appearance = Appearance233
        resources.ApplyResources(UltraGridColumn174.Header, "UltraGridColumn174.Header")
        UltraGridColumn174.Header.VisiblePosition = 10
        UltraGridColumn174.ForceApplyResources = "|Header"
        UltraGridColumn175.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance234, "Appearance234")
        Appearance234.ForceApplyResources = ""
        UltraGridColumn175.CellAppearance = Appearance234
        resources.ApplyResources(UltraGridColumn175, "UltraGridColumn175")
        resources.ApplyResources(Appearance235, "Appearance235")
        Appearance235.ForceApplyResources = ""
        UltraGridColumn175.Header.Appearance = Appearance235
        resources.ApplyResources(UltraGridColumn175.Header, "UltraGridColumn175.Header")
        UltraGridColumn175.Header.VisiblePosition = 11
        UltraGridColumn175.ForceApplyResources = "|Header"
        UltraGridColumn176.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance236, "Appearance236")
        Appearance236.ForceApplyResources = ""
        UltraGridColumn176.CellAppearance = Appearance236
        resources.ApplyResources(UltraGridColumn176, "UltraGridColumn176")
        resources.ApplyResources(Appearance237, "Appearance237")
        Appearance237.ForceApplyResources = ""
        UltraGridColumn176.Header.Appearance = Appearance237
        resources.ApplyResources(UltraGridColumn176.Header, "UltraGridColumn176.Header")
        UltraGridColumn176.Header.VisiblePosition = 12
        UltraGridColumn176.ForceApplyResources = "|Header"
        UltraGridBand5.Columns.AddRange(New Object() {UltraGridColumn164, UltraGridColumn165, UltraGridColumn166, UltraGridColumn167, UltraGridColumn168, UltraGridColumn169, UltraGridColumn170, UltraGridColumn171, UltraGridColumn172, UltraGridColumn173, UltraGridColumn174, UltraGridColumn175, UltraGridColumn176})
        Appearance238.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
        UltraGridBand5.Header.Appearance = Appearance238
        UltraGridBand5.Header.Caption = resources.GetString("resource.Caption2")
        UltraGridBand5.HeaderVisible = True
        UltraGridBand5.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        resources.ApplyResources(Appearance239.FontData, "Appearance239.FontData")
        Appearance239.ForceApplyResources = "FontData"
        UltraGridBand5.Override.CellAppearance = Appearance239
        UltraGridColumn177.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn177.Header.VisiblePosition = 0
        UltraGridColumn177.Hidden = True
        UltraGridColumn178.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn178.Header.VisiblePosition = 1
        UltraGridColumn178.Hidden = True
        UltraGridColumn179.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn179.Header, "UltraGridColumn179.Header")
        UltraGridColumn179.Header.VisiblePosition = 2
        UltraGridColumn179.Width = 126
        UltraGridColumn179.ForceApplyResources = "Header"
        UltraGridColumn180.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance240, "Appearance240")
        Appearance240.ForceApplyResources = ""
        UltraGridColumn180.CellAppearance = Appearance240
        resources.ApplyResources(Appearance241, "Appearance241")
        Appearance241.ForceApplyResources = ""
        UltraGridColumn180.Header.Appearance = Appearance241
        resources.ApplyResources(UltraGridColumn180.Header, "UltraGridColumn180.Header")
        UltraGridColumn180.Header.VisiblePosition = 6
        UltraGridColumn180.Width = 87
        UltraGridColumn180.ForceApplyResources = "Header"
        UltraGridColumn181.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn181.Header, "UltraGridColumn181.Header")
        UltraGridColumn181.Header.VisiblePosition = 3
        UltraGridColumn181.Width = 262
        UltraGridColumn181.ForceApplyResources = "Header"
        UltraGridColumn182.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn182.Header, "UltraGridColumn182.Header")
        UltraGridColumn182.Header.VisiblePosition = 4
        UltraGridColumn182.Width = 122
        UltraGridColumn182.ForceApplyResources = "Header"
        UltraGridColumn183.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn183.Header, "UltraGridColumn183.Header")
        UltraGridColumn183.Header.VisiblePosition = 5
        UltraGridColumn183.Width = 91
        UltraGridColumn183.ForceApplyResources = "Header"
        UltraGridColumn184.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        UltraGridColumn184.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance242.BackColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(168, Byte), Integer))
        resources.ApplyResources(Appearance242, "Appearance242")
        Appearance242.ForceApplyResources = ""
        UltraGridColumn184.CellButtonAppearance = Appearance242
        resources.ApplyResources(Appearance243, "Appearance243")
        Appearance243.ForceApplyResources = ""
        UltraGridColumn184.Header.Appearance = Appearance243
        resources.ApplyResources(UltraGridColumn184.Header, "UltraGridColumn184.Header")
        UltraGridColumn184.Header.VisiblePosition = 7
        UltraGridColumn184.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.Button
        UltraGridColumn184.Width = 98
        UltraGridColumn184.ForceApplyResources = "Header"
        UltraGridColumn185.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        UltraGridColumn185.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance244.BackColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(168, Byte), Integer))
        resources.ApplyResources(Appearance244, "Appearance244")
        Appearance244.ForceApplyResources = ""
        UltraGridColumn185.CellButtonAppearance = Appearance244
        resources.ApplyResources(Appearance245, "Appearance245")
        Appearance245.ForceApplyResources = ""
        UltraGridColumn185.Header.Appearance = Appearance245
        resources.ApplyResources(UltraGridColumn185.Header, "UltraGridColumn185.Header")
        UltraGridColumn185.Header.VisiblePosition = 8
        UltraGridColumn185.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.Button
        UltraGridColumn185.Width = 133
        UltraGridColumn185.ForceApplyResources = "Header"
        UltraGridColumn186.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        UltraGridColumn186.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance246.BackColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(168, Byte), Integer))
        resources.ApplyResources(Appearance246, "Appearance246")
        Appearance246.ForceApplyResources = ""
        UltraGridColumn186.CellButtonAppearance = Appearance246
        resources.ApplyResources(Appearance247, "Appearance247")
        Appearance247.ForceApplyResources = ""
        UltraGridColumn186.Header.Appearance = Appearance247
        resources.ApplyResources(UltraGridColumn186.Header, "UltraGridColumn186.Header")
        UltraGridColumn186.Header.VisiblePosition = 9
        UltraGridColumn186.Hidden = True
        UltraGridColumn186.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.Button
        UltraGridColumn186.Width = 133
        UltraGridColumn186.ForceApplyResources = "Header"
        UltraGridColumn187.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance248.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        resources.ApplyResources(Appearance248, "Appearance248")
        Appearance248.ForceApplyResources = ""
        UltraGridColumn187.CellAppearance = Appearance248
        resources.ApplyResources(Appearance249, "Appearance249")
        Appearance249.ForceApplyResources = ""
        UltraGridColumn187.CellButtonAppearance = Appearance249
        UltraGridColumn187.Formula = "[sale_count]-([laser_count] + [niddle_count] + [nursing_count])"
        resources.ApplyResources(Appearance250, "Appearance250")
        Appearance250.ForceApplyResources = ""
        UltraGridColumn187.Header.Appearance = Appearance250
        resources.ApplyResources(UltraGridColumn187.Header, "UltraGridColumn187.Header")
        UltraGridColumn187.Header.VisiblePosition = 10
        UltraGridColumn187.Width = 143
        UltraGridColumn187.ForceApplyResources = "Header"
        UltraGridColumn188.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        UltraGridColumn188.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance251.BackColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(168, Byte), Integer))
        resources.ApplyResources(Appearance251, "Appearance251")
        Appearance251.ForceApplyResources = ""
        UltraGridColumn188.CellButtonAppearance = Appearance251
        resources.ApplyResources(Appearance252, "Appearance252")
        Appearance252.ForceApplyResources = ""
        UltraGridColumn188.Header.Appearance = Appearance252
        resources.ApplyResources(UltraGridColumn188.Header, "UltraGridColumn188.Header")
        UltraGridColumn188.Header.VisiblePosition = 11
        UltraGridColumn188.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.Button
        UltraGridColumn188.ForceApplyResources = "Header"
        UltraGridColumn189.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        UltraGridColumn189.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance253.BackColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(168, Byte), Integer))
        resources.ApplyResources(Appearance253, "Appearance253")
        Appearance253.ForceApplyResources = ""
        UltraGridColumn189.CellButtonAppearance = Appearance253
        resources.ApplyResources(Appearance254, "Appearance254")
        Appearance254.ForceApplyResources = ""
        UltraGridColumn189.Header.Appearance = Appearance254
        resources.ApplyResources(UltraGridColumn189.Header, "UltraGridColumn189.Header")
        UltraGridColumn189.Header.VisiblePosition = 12
        UltraGridColumn189.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.Button
        UltraGridColumn189.ForceApplyResources = "Header"
        UltraGridBand6.Columns.AddRange(New Object() {UltraGridColumn177, UltraGridColumn178, UltraGridColumn179, UltraGridColumn180, UltraGridColumn181, UltraGridColumn182, UltraGridColumn183, UltraGridColumn184, UltraGridColumn185, UltraGridColumn186, UltraGridColumn187, UltraGridColumn188, UltraGridColumn189})
        Appearance255.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
        UltraGridBand6.Header.Appearance = Appearance255
        UltraGridBand6.Header.Caption = resources.GetString("resource.Caption3")
        UltraGridBand6.HeaderVisible = True
        UltraGridBand6.Hidden = True
        resources.ApplyResources(Appearance256.FontData, "Appearance256.FontData")
        Appearance256.ForceApplyResources = "FontData"
        UltraGridBand6.Override.CellAppearance = Appearance256
        UltraGridColumn190.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn190.Header.VisiblePosition = 0
        UltraGridColumn190.Hidden = True
        UltraGridColumn191.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn191.Header.VisiblePosition = 1
        UltraGridColumn191.Hidden = True
        UltraGridColumn192.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn192.Header.VisiblePosition = 2
        UltraGridColumn192.Hidden = True
        UltraGridColumn193.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance257, "Appearance257")
        Appearance257.ForceApplyResources = ""
        UltraGridColumn193.CellAppearance = Appearance257
        resources.ApplyResources(Appearance258, "Appearance258")
        Appearance258.ForceApplyResources = ""
        UltraGridColumn193.Header.Appearance = Appearance258
        resources.ApplyResources(UltraGridColumn193.Header, "UltraGridColumn193.Header")
        UltraGridColumn193.Header.VisiblePosition = 3
        UltraGridColumn193.Width = 88
        UltraGridColumn193.ForceApplyResources = "Header"
        UltraGridColumn194.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance259, "Appearance259")
        Appearance259.ForceApplyResources = ""
        UltraGridColumn194.CellAppearance = Appearance259
        resources.ApplyResources(UltraGridColumn194, "UltraGridColumn194")
        resources.ApplyResources(Appearance260, "Appearance260")
        Appearance260.ForceApplyResources = ""
        UltraGridColumn194.Header.Appearance = Appearance260
        resources.ApplyResources(UltraGridColumn194.Header, "UltraGridColumn194.Header")
        UltraGridColumn194.Header.VisiblePosition = 4
        UltraGridColumn194.Width = 113
        UltraGridColumn194.ForceApplyResources = "|Header"
        UltraGridColumn195.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn195.Header.VisiblePosition = 5
        UltraGridColumn195.Hidden = True
        UltraGridColumn196.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance261, "Appearance261")
        Appearance261.ForceApplyResources = ""
        UltraGridColumn196.CellAppearance = Appearance261
        resources.ApplyResources(Appearance262, "Appearance262")
        Appearance262.ForceApplyResources = ""
        UltraGridColumn196.Header.Appearance = Appearance262
        resources.ApplyResources(UltraGridColumn196.Header, "UltraGridColumn196.Header")
        UltraGridColumn196.Header.VisiblePosition = 6
        UltraGridColumn196.MaskDisplayMode = Infragistics.Win.UltraWinMaskedEdit.MaskMode.IncludeLiterals
        resources.ApplyResources(UltraGridColumn196, "UltraGridColumn196")
        UltraGridColumn196.Width = 155
        UltraGridColumn196.ForceApplyResources = "Header|"
        UltraGridColumn197.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance263, "Appearance263")
        Appearance263.ForceApplyResources = ""
        UltraGridColumn197.CellAppearance = Appearance263
        resources.ApplyResources(Appearance264, "Appearance264")
        Appearance264.ForceApplyResources = ""
        UltraGridColumn197.Header.Appearance = Appearance264
        resources.ApplyResources(UltraGridColumn197.Header, "UltraGridColumn197.Header")
        UltraGridColumn197.Header.VisiblePosition = 10
        UltraGridColumn197.Width = 123
        UltraGridColumn197.ForceApplyResources = "Header"
        UltraGridColumn198.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance265, "Appearance265")
        Appearance265.ForceApplyResources = ""
        UltraGridColumn198.CellAppearance = Appearance265
        resources.ApplyResources(Appearance266, "Appearance266")
        Appearance266.ForceApplyResources = ""
        UltraGridColumn198.Header.Appearance = Appearance266
        resources.ApplyResources(UltraGridColumn198.Header, "UltraGridColumn198.Header")
        UltraGridColumn198.Header.VisiblePosition = 7
        UltraGridColumn198.Width = 199
        UltraGridColumn198.ForceApplyResources = "Header"
        UltraGridColumn199.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn199.Header, "UltraGridColumn199.Header")
        UltraGridColumn199.Header.VisiblePosition = 9
        UltraGridColumn199.ForceApplyResources = "Header"
        UltraGridColumn200.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn200.Header, "UltraGridColumn200.Header")
        UltraGridColumn200.Header.VisiblePosition = 8
        UltraGridColumn200.ForceApplyResources = "Header"
        UltraGridBand7.Columns.AddRange(New Object() {UltraGridColumn190, UltraGridColumn191, UltraGridColumn192, UltraGridColumn193, UltraGridColumn194, UltraGridColumn195, UltraGridColumn196, UltraGridColumn197, UltraGridColumn198, UltraGridColumn199, UltraGridColumn200})
        Appearance267.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(255, Byte), Integer))
        UltraGridBand7.Header.Appearance = Appearance267
        UltraGridBand7.Header.Caption = resources.GetString("resource.Caption4")
        UltraGridBand7.HeaderVisible = True
        UltraGridBand7.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        resources.ApplyResources(Appearance268.FontData, "Appearance268.FontData")
        Appearance268.ForceApplyResources = "FontData"
        UltraGridBand7.Override.CellAppearance = Appearance268
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand2)
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand3)
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand4)
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand5)
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand6)
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand7)
        Appearance121.BackColor = System.Drawing.Color.Transparent
        resources.ApplyResources(Appearance121.FontData, "Appearance121.FontData")
        resources.ApplyResources(Appearance121, "Appearance121")
        Appearance121.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.CardAreaAppearance = Appearance121
        Appearance122.BackColor = System.Drawing.Color.FromArgb(CType(CType(175, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(130, Byte), Integer))
        Appearance122.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer), CType(CType(68, Byte), Integer))
        Appearance122.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance122.FontData, "Appearance122.FontData")
        Appearance122.ForeColor = System.Drawing.Color.White
        Appearance122.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        resources.ApplyResources(Appearance122, "Appearance122")
        Appearance122.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.HeaderAppearance = Appearance122
        Appearance123.BackColor = System.Drawing.Color.FromArgb(CType(CType(175, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(130, Byte), Integer))
        Appearance123.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer), CType(CType(68, Byte), Integer))
        Appearance123.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance123.FontData, "Appearance123.FontData")
        resources.ApplyResources(Appearance123, "Appearance123")
        Appearance123.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.RowSelectorAppearance = Appearance123
        Appearance125.BackGradientStyle = Infragistics.Win.GradientStyle.None
        Appearance125.ForeColor = System.Drawing.Color.Black
        resources.ApplyResources(Appearance125.FontData, "Appearance125.FontData")
        resources.ApplyResources(Appearance125, "Appearance125")
        Appearance125.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.SelectedCellAppearance = Appearance125
        Appearance126.BackColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(148, Byte), Integer))
        Appearance126.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(149, Byte), Integer), CType(CType(21, Byte), Integer))
        Appearance126.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance126.FontData, "Appearance126.FontData")
        resources.ApplyResources(Appearance126, "Appearance126")
        Appearance126.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.SelectedRowAppearance = Appearance126
        resources.ApplyResources(Me.grdResult, "grdResult")
        Me.grdResult.Name = "grdResult"
        '
        'UltraCalcManager1
        '
        Me.UltraCalcManager1.ContainingControl = Me
        '
        'dsOrd010
        '
        UltraDataColumn1.DataType = GetType(System.Guid)
        UltraDataColumn2.DataType = GetType(System.Guid)
        UltraDataColumn3.DataType = GetType(System.Guid)
        UltraDataColumn4.DataType = GetType(System.Guid)
        UltraDataColumn8.DataType = GetType(Integer)
        UltraDataColumn9.DataType = GetType(Integer)
        UltraDataColumn10.DataType = GetType(Integer)
        UltraDataColumn11.DataType = GetType(Integer)
        UltraDataColumn13.DataType = GetType(Integer)
        UltraDataColumn14.DataType = GetType(Integer)
        UltraDataColumn15.DataType = GetType(Integer)
        UltraDataBand2.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3, UltraDataColumn4, UltraDataColumn5, UltraDataColumn6, UltraDataColumn7, UltraDataColumn8, UltraDataColumn9, UltraDataColumn10, UltraDataColumn11, UltraDataColumn12, UltraDataColumn13, UltraDataColumn14, UltraDataColumn15})
        UltraDataColumn19.DataType = GetType(Integer)
        UltraDataColumn21.DataType = GetType(Integer)
        UltraDataColumn22.DataType = GetType(Integer)
        UltraDataBand3.Columns.AddRange(New Object() {UltraDataColumn16, UltraDataColumn17, UltraDataColumn18, UltraDataColumn19, UltraDataColumn20, UltraDataColumn21, UltraDataColumn22})
        UltraDataBand1.ChildBands.AddRange(New Object() {UltraDataBand2, UltraDataBand3})
        UltraDataColumn23.DataType = GetType(System.Guid)
        UltraDataColumn24.DataType = GetType(System.Guid)
        UltraDataColumn27.DataType = GetType(Integer)
        UltraDataColumn28.DataType = GetType(Integer)
        UltraDataColumn29.DataType = GetType(Integer)
        UltraDataColumn30.DataType = GetType(Integer)
        UltraDataColumn32.DataType = GetType(Date)
        UltraDataColumn39.DataType = GetType(Integer)
        UltraDataColumn40.DataType = GetType(Integer)
        UltraDataColumn41.DataType = GetType(Integer)
        UltraDataBand1.Columns.AddRange(New Object() {UltraDataColumn23, UltraDataColumn24, UltraDataColumn25, UltraDataColumn26, UltraDataColumn27, UltraDataColumn28, UltraDataColumn29, UltraDataColumn30, UltraDataColumn31, UltraDataColumn32, UltraDataColumn33, UltraDataColumn34, UltraDataColumn35, UltraDataColumn36, UltraDataColumn37, UltraDataColumn38, UltraDataColumn39, UltraDataColumn40, UltraDataColumn41})
        UltraDataColumn42.DataType = GetType(System.Guid)
        UltraDataColumn51.DataType = GetType(Integer)
        UltraDataColumn52.DataType = GetType(Integer)
        UltraDataColumn53.DataType = GetType(Integer)
        UltraDataColumn54.DataType = GetType(Integer)
        UltraDataBand4.Columns.AddRange(New Object() {UltraDataColumn42, UltraDataColumn43, UltraDataColumn44, UltraDataColumn45, UltraDataColumn46, UltraDataColumn47, UltraDataColumn48, UltraDataColumn49, UltraDataColumn50, UltraDataColumn51, UltraDataColumn52, UltraDataColumn53, UltraDataColumn54})
        UltraDataColumn55.DataType = GetType(System.Guid)
        UltraDataColumn56.DataType = GetType(System.Guid)
        UltraDataColumn58.DataType = GetType(Integer)
        UltraDataColumn62.DataType = GetType(Integer)
        UltraDataColumn63.DataType = GetType(Integer)
        UltraDataColumn64.DataType = GetType(Integer)
        UltraDataColumn65.DataType = GetType(Integer)
        UltraDataColumn66.DataType = GetType(Integer)
        UltraDataColumn67.DataType = GetType(Integer)
        UltraDataBand5.Columns.AddRange(New Object() {UltraDataColumn55, UltraDataColumn56, UltraDataColumn57, UltraDataColumn58, UltraDataColumn59, UltraDataColumn60, UltraDataColumn61, UltraDataColumn62, UltraDataColumn63, UltraDataColumn64, UltraDataColumn65, UltraDataColumn66, UltraDataColumn67})
        UltraDataColumn68.DataType = GetType(System.Guid)
        UltraDataColumn72.DataType = GetType(Integer)
        UltraDataColumn74.DataType = GetType(Date)
        UltraDataColumn77.DataType = GetType(Boolean)
        UltraDataColumn78.DataType = GetType(Boolean)
        UltraDataBand6.Columns.AddRange(New Object() {UltraDataColumn68, UltraDataColumn69, UltraDataColumn70, UltraDataColumn71, UltraDataColumn72, UltraDataColumn73, UltraDataColumn74, UltraDataColumn75, UltraDataColumn76, UltraDataColumn77, UltraDataColumn78})
        Me.dsOrd010.Band.ChildBands.AddRange(New Object() {UltraDataBand1, UltraDataBand4, UltraDataBand5, UltraDataBand6})
        UltraDataColumn79.DataType = GetType(System.Guid)
        UltraDataColumn82.DataType = GetType(Boolean)
        UltraDataColumn83.DataType = GetType(Boolean)
        UltraDataColumn84.DataType = GetType(Integer)
        UltraDataColumn85.DataType = GetType(Boolean)
        UltraDataColumn85.DefaultValue = False
        UltraDataColumn86.DataType = GetType(Boolean)
        UltraDataColumn86.DefaultValue = False
        UltraDataColumn89.DataType = GetType(Date)
        UltraDataColumn90.DataType = GetType(Integer)
        UltraDataColumn91.DataType = GetType(Boolean)
        UltraDataColumn91.DefaultValue = False
        UltraDataColumn92.DataType = GetType(Integer)
        UltraDataColumn93.DataType = GetType(Boolean)
        Me.dsOrd010.Band.Columns.AddRange(New Object() {UltraDataColumn79, UltraDataColumn80, UltraDataColumn81, UltraDataColumn82, UltraDataColumn83, UltraDataColumn84, UltraDataColumn85, UltraDataColumn86, UltraDataColumn87, UltraDataColumn88, UltraDataColumn89, UltraDataColumn90, UltraDataColumn91, UltraDataColumn92, UltraDataColumn93})
        Me.dsOrd010.Band.Key = "ord010"
        '
        'UltraPanel1
        '
        Appearance52.BackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(255, Byte), Integer))
        resources.ApplyResources(Appearance52.FontData, "Appearance52.FontData")
        resources.ApplyResources(Appearance52, "Appearance52")
        Appearance52.ForceApplyResources = "FontData|"
        Me.UltraPanel1.Appearance = Appearance52
        '
        'UltraPanel1.ClientArea
        '
        Me.UltraPanel1.ClientArea.Controls.Add(Me.pb)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.btnSearch)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.btnEmpSelect)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.txtCreateName)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.UltraLabel5)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.dtpPaymentDate2)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.UltraLabel7)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.dtpPaymentDate)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.UltraLabel6)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.cbxOrderStatus)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.UltraLabel4)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.cbxBalanceStatus)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.UltraLabel2)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.btnCustSearch)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.txtCustName)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.UltraLabel3)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.dtpOrderDate)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.UltraLabel9)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.txtOrdNo)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.UltraLabel1)
        resources.ApplyResources(Me.UltraPanel1, "UltraPanel1")
        Me.UltraPanel1.Name = "UltraPanel1"
        '
        'pb
        '
        resources.ApplyResources(Me.pb, "pb")
        Me.pb.Name = "pb"
        '
        'btnSearch
        '
        Appearance1.Image = "Refresh.png"
        resources.ApplyResources(Appearance1.FontData, "Appearance1.FontData")
        resources.ApplyResources(Appearance1, "Appearance1")
        Appearance1.ForceApplyResources = "FontData|"
        Me.btnSearch.Appearance = Appearance1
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
        'btnEmpSelect
        '
        resources.ApplyResources(Me.btnEmpSelect, "btnEmpSelect")
        Me.btnEmpSelect.Name = "btnEmpSelect"
        '
        'txtCreateName
        '
        resources.ApplyResources(Me.txtCreateName, "txtCreateName")
        Me.txtCreateName.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCreateName.Name = "txtCreateName"
        '
        'UltraLabel5
        '
        resources.ApplyResources(Appearance70, "Appearance70")
        resources.ApplyResources(Appearance70.FontData, "Appearance70.FontData")
        Appearance70.ForceApplyResources = "FontData|"
        Me.UltraLabel5.Appearance = Appearance70
        resources.ApplyResources(Me.UltraLabel5, "UltraLabel5")
        Me.UltraLabel5.Name = "UltraLabel5"
        '
        'dtpPaymentDate2
        '
        resources.ApplyResources(Me.dtpPaymentDate2, "dtpPaymentDate2")
        Me.dtpPaymentDate2.DateTime = New Date(1753, 1, 1, 0, 0, 0, 0)
        Me.dtpPaymentDate2.FormatProvider = New System.Globalization.CultureInfo("en-US")
        Me.dtpPaymentDate2.MaskInput = "{LOC}yyyy/mm/dd"
        Me.dtpPaymentDate2.Name = "dtpPaymentDate2"
        Me.dtpPaymentDate2.Value = Nothing
        '
        'UltraLabel7
        '
        resources.ApplyResources(Appearance95, "Appearance95")
        resources.ApplyResources(Appearance95.FontData, "Appearance95.FontData")
        Appearance95.ForceApplyResources = "FontData|"
        Me.UltraLabel7.Appearance = Appearance95
        resources.ApplyResources(Me.UltraLabel7, "UltraLabel7")
        Me.UltraLabel7.Name = "UltraLabel7"
        '
        'dtpPaymentDate
        '
        resources.ApplyResources(Me.dtpPaymentDate, "dtpPaymentDate")
        Me.dtpPaymentDate.DateTime = New Date(1753, 1, 1, 0, 0, 0, 0)
        Me.dtpPaymentDate.FormatProvider = New System.Globalization.CultureInfo("en-US")
        Me.dtpPaymentDate.MaskInput = "{LOC}yyyy/mm/dd"
        Me.dtpPaymentDate.Name = "dtpPaymentDate"
        Me.dtpPaymentDate.Value = Nothing
        '
        'UltraLabel6
        '
        resources.ApplyResources(Appearance124, "Appearance124")
        resources.ApplyResources(Appearance124.FontData, "Appearance124.FontData")
        Appearance124.ForceApplyResources = "FontData|"
        Me.UltraLabel6.Appearance = Appearance124
        resources.ApplyResources(Me.UltraLabel6, "UltraLabel6")
        Me.UltraLabel6.Name = "UltraLabel6"
        '
        'cbxOrderStatus
        '
        Me.cbxOrderStatus.AutoCompleteMode = Infragistics.Win.AutoCompleteMode.SuggestAppend
        resources.ApplyResources(Me.cbxOrderStatus, "cbxOrderStatus")
        Me.cbxOrderStatus.AutoSuggestFilterMode = Infragistics.Win.AutoSuggestFilterMode.Contains
        Me.cbxOrderStatus.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cbxOrderStatus.Name = "cbxOrderStatus"
        '
        'UltraLabel4
        '
        resources.ApplyResources(Appearance119, "Appearance119")
        resources.ApplyResources(Appearance119.FontData, "Appearance119.FontData")
        Appearance119.ForceApplyResources = "FontData|"
        Me.UltraLabel4.Appearance = Appearance119
        resources.ApplyResources(Me.UltraLabel4, "UltraLabel4")
        Me.UltraLabel4.Name = "UltraLabel4"
        '
        'cbxBalanceStatus
        '
        Me.cbxBalanceStatus.AutoCompleteMode = Infragistics.Win.AutoCompleteMode.SuggestAppend
        resources.ApplyResources(Me.cbxBalanceStatus, "cbxBalanceStatus")
        Me.cbxBalanceStatus.AutoSuggestFilterMode = Infragistics.Win.AutoSuggestFilterMode.Contains
        Me.cbxBalanceStatus.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cbxBalanceStatus.Name = "cbxBalanceStatus"
        '
        'UltraLabel2
        '
        resources.ApplyResources(Appearance54, "Appearance54")
        resources.ApplyResources(Appearance54.FontData, "Appearance54.FontData")
        Appearance54.ForceApplyResources = "FontData|"
        Me.UltraLabel2.Appearance = Appearance54
        resources.ApplyResources(Me.UltraLabel2, "UltraLabel2")
        Me.UltraLabel2.Name = "UltraLabel2"
        '
        'btnCustSearch
        '
        Appearance130.Image = CType(resources.GetObject("Appearance130.Image"), Object)
        resources.ApplyResources(Appearance130.FontData, "Appearance130.FontData")
        resources.ApplyResources(Appearance130, "Appearance130")
        Appearance130.ForceApplyResources = "FontData|"
        Me.btnCustSearch.Appearance = Appearance130
        resources.ApplyResources(Me.btnCustSearch, "btnCustSearch")
        Me.btnCustSearch.Name = "btnCustSearch"
        '
        'txtCustName
        '
        resources.ApplyResources(Appearance289.FontData, "Appearance289.FontData")
        resources.ApplyResources(Appearance289, "Appearance289")
        Appearance289.ForceApplyResources = "FontData|"
        Me.txtCustName.Appearance = Appearance289
        resources.ApplyResources(Me.txtCustName, "txtCustName")
        Me.txtCustName.Name = "txtCustName"
        '
        'UltraLabel3
        '
        resources.ApplyResources(Appearance96, "Appearance96")
        resources.ApplyResources(Appearance96.FontData, "Appearance96.FontData")
        Appearance96.ForceApplyResources = "FontData|"
        Me.UltraLabel3.Appearance = Appearance96
        resources.ApplyResources(Me.UltraLabel3, "UltraLabel3")
        Me.UltraLabel3.Name = "UltraLabel3"
        '
        'dtpOrderDate
        '
        resources.ApplyResources(Me.dtpOrderDate, "dtpOrderDate")
        Me.dtpOrderDate.DateTime = New Date(1753, 1, 1, 0, 0, 0, 0)
        Me.dtpOrderDate.FormatProvider = New System.Globalization.CultureInfo("en-US")
        Me.dtpOrderDate.MaskInput = "{LOC}yyyy/mm/dd"
        Me.dtpOrderDate.Name = "dtpOrderDate"
        Me.dtpOrderDate.Value = Nothing
        '
        'UltraLabel9
        '
        resources.ApplyResources(Appearance53, "Appearance53")
        resources.ApplyResources(Appearance53.FontData, "Appearance53.FontData")
        Appearance53.ForceApplyResources = "FontData|"
        Me.UltraLabel9.Appearance = Appearance53
        resources.ApplyResources(Me.UltraLabel9, "UltraLabel9")
        Me.UltraLabel9.Name = "UltraLabel9"
        '
        'txtOrdNo
        '
        resources.ApplyResources(Me.txtOrdNo, "txtOrdNo")
        Me.txtOrdNo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtOrdNo.Name = "txtOrdNo"
        '
        'UltraLabel1
        '
        resources.ApplyResources(Appearance56, "Appearance56")
        resources.ApplyResources(Appearance56.FontData, "Appearance56.FontData")
        Appearance56.ForceApplyResources = "FontData|"
        Me.UltraLabel1.Appearance = Appearance56
        resources.ApplyResources(Me.UltraLabel1, "UltraLabel1")
        Me.UltraLabel1.Name = "UltraLabel1"
        '
        'btnClose
        '
        Me.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel
        resources.ApplyResources(Me.btnClose, "btnClose")
        Me.btnClose.Name = "btnClose"
        Me.btnClose.UseVisualStyleBackColor = true
        '
        'UltraPanel2
        '
        Appearance57.BackColor = System.Drawing.Color.FromArgb(CType(CType(225,Byte),Integer), CType(CType(225,Byte),Integer), CType(CType(255,Byte),Integer))
        resources.ApplyResources(Appearance57.FontData, "Appearance57.FontData")
        resources.ApplyResources(Appearance57, "Appearance57")
        Appearance57.ForceApplyResources = "FontData|"
        Me.UltraPanel2.Appearance = Appearance57
        '
        'UltraPanel2.ClientArea
        '
        Me.UltraPanel2.ClientArea.Controls.Add(Me.UltraLabel8)
        resources.ApplyResources(Me.UltraPanel2, "UltraPanel2")
        Me.UltraPanel2.Name = "UltraPanel2"
        '
        'UltraLabel8
        '
        resources.ApplyResources(Appearance58, "Appearance58")
        resources.ApplyResources(Appearance58.FontData, "Appearance58.FontData")
        Appearance58.ForceApplyResources = "FontData|"
        Me.UltraLabel8.Appearance = Appearance58
        resources.ApplyResources(Me.UltraLabel8, "UltraLabel8")
        Me.UltraLabel8.Name = "UltraLabel8"
        '
        '_FrmAppointmentSearch_Toolbars_Dock_Area_Left
        '
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Left.BackColor = System.Drawing.Color.FromArgb(CType(CType(191,Byte),Integer), CType(CType(219,Byte),Integer), CType(CType(255,Byte),Integer))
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
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1, ButtonTool3, ButtonTool10, ButtonTool13, ButtonTool11, ButtonTool5})
        resources.ApplyResources(UltraToolbar1, "UltraToolbar1")
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
        resources.ApplyResources(Appearance2.FontData, "Appearance2.FontData")
        Appearance2.Image = CType(resources.GetObject("Appearance2.Image"),Object)
        resources.ApplyResources(Appearance2, "Appearance2")
        Appearance2.ForceApplyResources = "FontData|"
        ButtonTool2.SharedPropsInternal.AppearancesSmall.Appearance = Appearance2
        resources.ApplyResources(ButtonTool2.SharedPropsInternal, "ButtonTool2.SharedPropsInternal")
        ButtonTool2.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool2.ForceApplyResources = "SharedPropsInternal"
        Appearance3.Image = CType(resources.GetObject("Appearance3.Image"),Object)
        resources.ApplyResources(Appearance3.FontData, "Appearance3.FontData")
        resources.ApplyResources(Appearance3, "Appearance3")
        Appearance3.ForceApplyResources = "FontData|"
        ButtonTool8.SharedPropsInternal.AppearancesSmall.Appearance = Appearance3
        resources.ApplyResources(ButtonTool8.SharedPropsInternal, "ButtonTool8.SharedPropsInternal")
        ButtonTool8.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool8.SharedPropsInternal.Enabled = false
        ButtonTool8.ForceApplyResources = "SharedPropsInternal"
        Appearance4.Image = CType(resources.GetObject("Appearance4.Image"),Object)
        resources.ApplyResources(Appearance4.FontData, "Appearance4.FontData")
        resources.ApplyResources(Appearance4, "Appearance4")
        Appearance4.ForceApplyResources = "FontData|"
        ButtonTool4.SharedPropsInternal.AppearancesSmall.Appearance = Appearance4
        resources.ApplyResources(ButtonTool4.SharedPropsInternal, "ButtonTool4.SharedPropsInternal")
        ButtonTool4.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool4.SharedPropsInternal.Enabled = false
        ButtonTool4.ForceApplyResources = "SharedPropsInternal"
        resources.ApplyResources(ButtonTool9.SharedPropsInternal, "ButtonTool9.SharedPropsInternal")
        ButtonTool9.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool9.SharedPropsInternal.Enabled = false
        ButtonTool9.ForceApplyResources = "SharedPropsInternal"
        Appearance5.Image = CType(resources.GetObject("Appearance5.Image"),Object)
        resources.ApplyResources(Appearance5.FontData, "Appearance5.FontData")
        resources.ApplyResources(Appearance5, "Appearance5")
        Appearance5.ForceApplyResources = "FontData|"
        ButtonTool12.SharedPropsInternal.AppearancesSmall.Appearance = Appearance5
        resources.ApplyResources(ButtonTool12.SharedPropsInternal, "ButtonTool12.SharedPropsInternal")
        ButtonTool12.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool12.SharedPropsInternal.Enabled = false
        ButtonTool12.ForceApplyResources = "SharedPropsInternal"
        Appearance104.Image = CType(resources.GetObject("Appearance104.Image"),Object)
        resources.ApplyResources(Appearance104.FontData, "Appearance104.FontData")
        resources.ApplyResources(Appearance104, "Appearance104")
        Appearance104.ForceApplyResources = "FontData|"
        ButtonTool14.SharedPropsInternal.AppearancesSmall.Appearance = Appearance104
        resources.ApplyResources(ButtonTool14.SharedPropsInternal, "ButtonTool14.SharedPropsInternal")
        ButtonTool14.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool14.SharedPropsInternal.Enabled = false
        ButtonTool14.ForceApplyResources = "SharedPropsInternal"
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool2, ButtonTool8, ButtonTool4, ButtonTool9, ButtonTool12, ButtonTool14})
        '
        '_FrmAppointmentSearch_Toolbars_Dock_Area_Right
        '
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Right.BackColor = System.Drawing.Color.FromArgb(CType(CType(191,Byte),Integer), CType(CType(219,Byte),Integer), CType(CType(255,Byte),Integer))
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._FrmAppointmentSearch_Toolbars_Dock_Area_Right, "_FrmAppointmentSearch_Toolbars_Dock_Area_Right")
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Right.Name = "_FrmAppointmentSearch_Toolbars_Dock_Area_Right"
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_FrmAppointmentSearch_Toolbars_Dock_Area_Top
        '
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Top.BackColor = System.Drawing.Color.FromArgb(CType(CType(191,Byte),Integer), CType(CType(219,Byte),Integer), CType(CType(255,Byte),Integer))
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._FrmAppointmentSearch_Toolbars_Dock_Area_Top, "_FrmAppointmentSearch_Toolbars_Dock_Area_Top")
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Top.Name = "_FrmAppointmentSearch_Toolbars_Dock_Area_Top"
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_FrmAppointmentSearch_Toolbars_Dock_Area_Bottom
        '
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.Color.FromArgb(CType(CType(191,Byte),Integer), CType(CType(219,Byte),Integer), CType(CType(255,Byte),Integer))
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._FrmAppointmentSearch_Toolbars_Dock_Area_Bottom, "_FrmAppointmentSearch_Toolbars_Dock_Area_Bottom")
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Bottom.Name = "_FrmAppointmentSearch_Toolbars_Dock_Area_Bottom"
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.ContextMenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.Qqq})
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        resources.ApplyResources(Me.ContextMenuStrip1, "ContextMenuStrip1")
        '
        'Qqq
        '
        Me.Qqq.Name = "Qqq"
        resources.ApplyResources(Me.Qqq, "Qqq")
        '
        'bwSearch
        '
        '
        'bwLoadSubItems
        '
        '
        'FrmOrderSearch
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
        Me.KeyPreview = true
        Me.Name = "FrmOrderSearch"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.FrmAppointmentSearch_Fill_Panel.ClientArea.ResumeLayout(false)
        Me.FrmAppointmentSearch_Fill_Panel.ResumeLayout(false)
        CType(Me.grdResult,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.UltraCalcManager1,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.dsOrd010,System.ComponentModel.ISupportInitialize).EndInit
        Me.UltraPanel1.ClientArea.ResumeLayout(false)
        Me.UltraPanel1.ResumeLayout(false)
        CType(Me.txtCreateName,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.dtpPaymentDate2,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.dtpPaymentDate,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.cbxOrderStatus,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.cbxBalanceStatus,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.txtCustName,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.dtpOrderDate,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.txtOrdNo,System.ComponentModel.ISupportInitialize).EndInit
        Me.UltraPanel2.ClientArea.ResumeLayout(false)
        Me.UltraPanel2.ResumeLayout(false)
        CType(Me.UltraToolbarsManager1,System.ComponentModel.ISupportInitialize).EndInit
        Me.ContextMenuStrip1.ResumeLayout(false)
        Me.ResumeLayout(false)

End Sub
    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents FrmAppointmentSearch_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents _FrmAppointmentSearch_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _FrmAppointmentSearch_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _FrmAppointmentSearch_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _FrmAppointmentSearch_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents UltraPanel1 As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents btnCustSearch As Infragistics.Win.Misc.UltraButton
    Friend WithEvents UltraLabel3 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents btnSearch As Infragistics.Win.Misc.UltraButton
    Friend WithEvents ImageList1 As System.Windows.Forms.ImageList
    Friend WithEvents grdResult As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents dsOrd010 As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents txtOrdNo As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents cbxOrderStatus As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel4 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents cbxBalanceStatus As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraCalcManager1 As Infragistics.Win.UltraWinCalcManager.UltraCalcManager
    Friend WithEvents UltraPanel2 As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents UltraLabel8 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents ContextMenuStrip1 As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents pb As ucProgressBar
    Friend WithEvents bwSearch As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwLoadSubItems As System.ComponentModel.BackgroundWorker
    Friend WithEvents btnEmpSelect As Infragistics.Win.Misc.UltraButton
    Friend WithEvents txtCreateName As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel5 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Qqq As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents txtCustName As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel6 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents dtpPaymentDate As Infragistics.Win.UltraWinEditors.UltraDateTimeEditor
    Friend WithEvents UltraLabel7 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents dtpPaymentDate2 As Infragistics.Win.UltraWinEditors.UltraDateTimeEditor
    Friend WithEvents dtpOrderDate As Infragistics.Win.UltraWinEditors.UltraDateTimeEditor
    Friend WithEvents UltraLabel9 As Infragistics.Win.Misc.UltraLabel
End Class
