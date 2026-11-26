<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmAppointmentConfirm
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
        Dim Appearance63 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("main", -1)
        Dim UltraGridColumn120 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("reg_id")
        Dim UltraGridColumn121 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_id")
        Dim UltraGridColumn122 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name")
        Dim Appearance134 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance135 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn123 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pkey")
        Dim UltraGridColumn124 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("emp_id")
        Dim UltraGridColumn125 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("emp_name")
        Dim Appearance136 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn126 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Subject")
        Dim UltraGridColumn127 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Location")
        Dim UltraGridColumn128 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Description")
        Dim Appearance137 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance138 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn129 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("StartDateTime")
        Dim Appearance139 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn130 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("EndDateTime")
        Dim Appearance140 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn131 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("AllDayEvent")
        Dim UltraGridColumn132 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ReminderEnabled")
        Dim UltraGridColumn133 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ReminderInterval")
        Dim UltraGridColumn134 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ReminderUnits")
        Dim UltraGridColumn135 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("RecurrenceId")
        Dim UltraGridColumn136 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Recurrence")
        Dim UltraGridColumn137 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("OriginalStartDateTime")
        Dim UltraGridColumn138 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("DataKey")
        Dim UltraGridColumn139 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("AllProperties")
        Dim UltraGridColumn140 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("CreateId")
        Dim UltraGridColumn141 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("CreateDate")
        Dim Appearance141 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn142 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("UpdateId")
        Dim UltraGridColumn143 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("UpdateDate")
        Dim UltraGridColumn144 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("SignIn")
        Dim UltraGridColumn145 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("SignInDateTime")
        Dim Appearance142 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn146 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("CheckOut")
        Dim UltraGridColumn147 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("customer")
        Dim UltraGridColumn148 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("empp010")
        Dim UltraGridColumn149 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("RecordState")
        Dim UltraGridColumn150 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("CheckOutDateTime")
        Dim Appearance143 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance144 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn151 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("CheckOutButton")
        Dim UltraGridColumn152 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("orditem_pkey")
        Dim UltraGridColumn153 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
        Dim UltraGridColumn154 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("heal_detail_no")
        Dim UltraGridColumn155 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("detail_name")
        Dim UltraGridColumn156 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ord010_item")
        Dim UltraGridColumn157 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("remarks")
        Dim UltraGridColumn158 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_new_cust")
        Dim Appearance145 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance146 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn159 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("event_name")
        Dim Appearance147 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance148 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn160 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("app_date")
        Dim Appearance149 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance150 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn161 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_header")
        Dim UltraGridColumn162 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("app_item")
        Dim UltraGridColumn163 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("app")
        Dim UltraGridColumn164 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("SignInButton", 0)
        Dim Appearance151 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance152 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance153 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn165 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("btnConfirm", 1)
        Dim Appearance154 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance155 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand2 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("order_header", 0)
        Dim UltraGridColumn166 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_date")
        Dim Appearance156 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance157 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn167 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
        Dim Appearance158 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance159 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn168 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name")
        Dim Appearance160 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance161 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn169 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_price")
        Dim Appearance162 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance163 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn170 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("real_receiving")
        Dim Appearance164 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance165 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn171 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("balance")
        Dim Appearance166 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance167 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn172 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_name")
        Dim Appearance168 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance169 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn173 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pkey")
        Dim UltraGridColumn174 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_item")
        Dim UltraGridColumn175 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_payment")
        Dim UltraGridBand3 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("order_item", 1)
        Dim UltraGridColumn176 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pkey")
        Dim UltraGridColumn177 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("heal_detail_no")
        Dim Appearance170 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance171 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn178 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("detail_name")
        Dim Appearance172 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance173 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn179 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_price")
        Dim UltraGridColumn180 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("discount")
        Dim UltraGridColumn181 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("balance")
        Dim Appearance174 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance175 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn182 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_count")
        Dim Appearance176 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance177 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn183 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_method")
        Dim Appearance178 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance179 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn184 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("laser_count")
        Dim Appearance180 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance181 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn185 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("niddle_count")
        Dim Appearance182 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance183 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn186 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("micro_count")
        Dim Appearance184 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance185 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn187 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("disfact_count")
        Dim Appearance186 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance187 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn188 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("operate_count")
        Dim Appearance188 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance189 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn189 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("log_type")
        Dim UltraGridColumn190 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("therapy_status")
        Dim UltraGridColumn191 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("therapy_status_descr")
        Dim Appearance190 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance191 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn192 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
        Dim UltraGridColumn193 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ckey")
        Dim UltraGridColumn194 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("citems")
        Dim UltraGridColumn195 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("lblBalance", 0)
        Dim Appearance192 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance193 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand4 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("citems", 2)
        Dim UltraGridColumn196 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ckey")
        Dim UltraGridColumn197 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("parent_ckey")
        Dim UltraGridColumn198 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pkey")
        Dim UltraGridColumn199 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ord_pkey")
        Dim UltraGridColumn200 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("heal_detail_no")
        Dim Appearance194 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance195 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn201 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("detail_name")
        Dim Appearance196 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance197 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn202 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("method_code")
        Dim Appearance198 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance199 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn203 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("qty")
        Dim Appearance200 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance201 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn204 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_count")
        Dim Appearance202 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance203 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn205 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("original_sale_price")
        Dim Appearance204 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance205 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn206 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("original_discount")
        Dim Appearance206 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance207 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn207 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_id")
        Dim UltraGridColumn208 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_name")
        Dim UltraGridColumn209 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_date")
        Dim UltraGridColumn210 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_closed")
        Dim UltraGridColumn211 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("therapy_status")
        Dim UltraGridColumn212 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_method")
        Dim Appearance208 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance209 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn213 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("intBalance", 0)
        Dim Appearance210 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance211 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand5 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("order_payment", 1)
        Dim UltraGridColumn214 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pkey")
        Dim UltraGridColumn215 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payment_type")
        Dim UltraGridColumn216 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payment_descr")
        Dim Appearance212 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance213 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn217 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("amount")
        Dim Appearance214 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance215 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn218 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_id")
        Dim UltraGridColumn219 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_date")
        Dim Appearance216 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance217 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn220 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_name")
        Dim Appearance218 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance219 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand6 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("app_item", 0)
        Dim UltraGridColumn221 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pkey")
        Dim UltraGridColumn222 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
        Dim Appearance220 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance221 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn223 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("heal_detail_no")
        Dim Appearance222 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance223 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn224 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("detail_name")
        Dim Appearance224 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance225 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn225 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_method")
        Dim Appearance226 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance227 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn226 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_count")
        Dim Appearance228 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance229 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn227 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("laser_count")
        Dim Appearance230 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance231 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn228 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("niddle_count")
        Dim Appearance232 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance233 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn229 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("micro_count")
        Dim Appearance234 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance235 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn230 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("disfat_count")
        Dim Appearance236 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance237 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn231 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("operate_count")
        Dim Appearance238 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance239 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn232 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_closed")
        Dim UltraGridColumn233 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("log_type")
        Dim UltraGridColumn234 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("therapy_status")
        Dim UltraGridColumn235 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("therapy_status_descr")
        Dim Appearance240 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance241 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn236 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("lblBalance", 0)
        Dim Appearance242 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance243 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance244 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand7 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("app", 0)
        Dim UltraGridColumn237 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("description")
        Dim Appearance245 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance246 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn238 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("remarks")
        Dim Appearance247 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance248 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance88 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance89 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance90 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance91 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataBand1 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("order_header")
        Dim UltraDataBand2 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("order_item")
        Dim UltraDataBand3 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("citems")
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
        Dim UltraDataColumn12 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_id")
        Dim UltraDataColumn13 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_name")
        Dim UltraDataColumn14 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_date")
        Dim UltraDataColumn15 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_closed")
        Dim UltraDataColumn16 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("therapy_status")
        Dim UltraDataColumn17 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_method")
        Dim UltraDataColumn18 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn19 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("heal_detail_no")
        Dim UltraDataColumn20 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("detail_name")
        Dim UltraDataColumn21 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_price")
        Dim UltraDataColumn22 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("discount")
        Dim UltraDataColumn23 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("balance")
        Dim UltraDataColumn24 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_count")
        Dim UltraDataColumn25 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_method")
        Dim UltraDataColumn26 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("laser_count")
        Dim UltraDataColumn27 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("niddle_count")
        Dim UltraDataColumn28 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("micro_count")
        Dim UltraDataColumn29 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("disfact_count")
        Dim UltraDataColumn30 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("operate_count")
        Dim UltraDataColumn31 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("log_type")
        Dim UltraDataColumn32 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("therapy_status")
        Dim UltraDataColumn33 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("therapy_status_descr")
        Dim UltraDataColumn34 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn35 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ckey")
        Dim UltraDataBand4 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("order_payment")
        Dim UltraDataColumn36 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn37 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payment_type")
        Dim UltraDataColumn38 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payment_descr")
        Dim UltraDataColumn39 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("amount")
        Dim UltraDataColumn40 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_id")
        Dim UltraDataColumn41 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_date")
        Dim UltraDataColumn42 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_name")
        Dim UltraDataColumn43 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_date")
        Dim UltraDataColumn44 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn45 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn46 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_price")
        Dim UltraDataColumn47 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("real_receiving")
        Dim UltraDataColumn48 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("balance")
        Dim UltraDataColumn49 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_name")
        Dim UltraDataColumn50 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataBand5 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("app_item")
        Dim UltraDataColumn51 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn52 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn53 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("heal_detail_no")
        Dim UltraDataColumn54 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("detail_name")
        Dim UltraDataColumn55 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_method")
        Dim UltraDataColumn56 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_count")
        Dim UltraDataColumn57 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("laser_count")
        Dim UltraDataColumn58 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("niddle_count")
        Dim UltraDataColumn59 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("micro_count")
        Dim UltraDataColumn60 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("disfat_count")
        Dim UltraDataColumn61 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("operate_count")
        Dim UltraDataColumn62 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_closed")
        Dim UltraDataColumn63 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("log_type")
        Dim UltraDataColumn64 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("therapy_status")
        Dim UltraDataColumn65 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("therapy_status_descr")
        Dim UltraDataBand6 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("app")
        Dim UltraDataColumn66 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("description")
        Dim UltraDataColumn67 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("remarks")
        Dim UltraDataColumn68 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("reg_id")
        Dim UltraDataColumn69 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_id")
        Dim UltraDataColumn70 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn71 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn72 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("emp_id")
        Dim UltraDataColumn73 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("emp_name")
        Dim UltraDataColumn74 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("Subject")
        Dim UltraDataColumn75 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("Location")
        Dim UltraDataColumn76 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("Description")
        Dim UltraDataColumn77 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("StartDateTime")
        Dim UltraDataColumn78 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("EndDateTime")
        Dim UltraDataColumn79 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("AllDayEvent")
        Dim UltraDataColumn80 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ReminderEnabled")
        Dim UltraDataColumn81 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ReminderInterval")
        Dim UltraDataColumn82 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ReminderUnits")
        Dim UltraDataColumn83 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("RecurrenceId")
        Dim UltraDataColumn84 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("Recurrence")
        Dim UltraDataColumn85 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("OriginalStartDateTime")
        Dim UltraDataColumn86 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("DataKey")
        Dim UltraDataColumn87 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("AllProperties")
        Dim UltraDataColumn88 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("CreateId")
        Dim UltraDataColumn89 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("CreateDate")
        Dim UltraDataColumn90 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("UpdateId")
        Dim UltraDataColumn91 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("UpdateDate")
        Dim UltraDataColumn92 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("SignIn")
        Dim UltraDataColumn93 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("SignInDateTime")
        Dim UltraDataColumn94 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("CheckOut")
        Dim UltraDataColumn95 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("customer")
        Dim UltraDataColumn96 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("empp010")
        Dim UltraDataColumn97 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("RecordState")
        Dim UltraDataColumn98 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("CheckOutDateTime")
        Dim UltraDataColumn99 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("CheckOutButton")
        Dim UltraDataColumn100 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("orditem_pkey")
        Dim UltraDataColumn101 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn102 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("heal_detail_no")
        Dim UltraDataColumn103 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("detail_name")
        Dim UltraDataColumn104 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ord010_item")
        Dim UltraDataColumn105 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("remarks")
        Dim UltraDataColumn106 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_new_cust")
        Dim UltraDataColumn107 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("event_name")
        Dim UltraDataColumn108 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("app_date")
        Dim Appearance26 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmAppointmentConfirm))
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance98 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ValueListItem1 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem2 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem3 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim Appearance65 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance827 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ValueListItem4 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem5 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem6 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim Appearance28 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance131 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance27 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("MainMenu")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuExit")
        Dim ButtonTool3 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuEdit")
        Dim ButtonTool4 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuDelete")
        Dim ButtonTool5 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuAppointment")
        Dim ButtonTool9 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuViewOrder")
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuExit")
        Dim Appearance42 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool6 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuEdit")
        Dim Appearance43 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool7 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuDelete")
        Dim Appearance44 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool8 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuAppointment")
        Dim Appearance45 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool10 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuSignIn")
        Dim ButtonTool11 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuUpdate")
        Dim Appearance80 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool12 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuViewOrder")
        Me.FrmAppointmentSearch_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        Me.grdResult = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.UltraCalcManager1 = New Infragistics.Win.UltraWinCalcManager.UltraCalcManager(Me.components)
        Me.dsGrid = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.UltraPanel1 = New Infragistics.Win.Misc.UltraPanel()
        Me.btnSearch = New Infragistics.Win.Misc.UltraButton()
        Me.ImageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.btnEmpSearch = New Infragistics.Win.Misc.UltraButton()
        Me.txtEmpName = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.pb = New Clinic13.ucProgressBar()
        Me.cbxCheckOut = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel8 = New Infragistics.Win.Misc.UltraLabel()
        Me.dtpDate2 = New Infragistics.Win.UltraWinEditors.UltraDateTimeEditor()
        Me.UltraLabel6 = New Infragistics.Win.Misc.UltraLabel()
        Me.dtpDate = New Infragistics.Win.UltraWinEditors.UltraDateTimeEditor()
        Me.UltraLabel7 = New Infragistics.Win.Misc.UltraLabel()
        Me.cbxStatus = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.btnCustSearch = New Infragistics.Win.Misc.UltraButton()
        Me.txtCustName = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtOrderNum = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel4 = New Infragistics.Win.Misc.UltraLabel()
        Me.btnClose = New System.Windows.Forms.Button()
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.bwLoad = New System.ComponentModel.BackgroundWorker()
        Me.FrmAppointmentSearch_Fill_Panel.ClientArea.SuspendLayout()
        Me.FrmAppointmentSearch_Fill_Panel.SuspendLayout()
        CType(Me.grdResult, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraCalcManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsGrid, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.UltraPanel1.ClientArea.SuspendLayout()
        Me.UltraPanel1.SuspendLayout()
        CType(Me.txtEmpName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cbxCheckOut, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtpDate2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtpDate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cbxStatus, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCustName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtOrderNum, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.FrmAppointmentSearch_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        resources.ApplyResources(Me.FrmAppointmentSearch_Fill_Panel, "FrmAppointmentSearch_Fill_Panel")
        Me.FrmAppointmentSearch_Fill_Panel.Name = "FrmAppointmentSearch_Fill_Panel"
        '
        'grdResult
        '
        Me.grdResult.CalcManager = Me.UltraCalcManager1
        Me.grdResult.DataSource = Me.dsGrid
        Appearance63.BackColor = System.Drawing.Color.White
        resources.ApplyResources(Appearance63.FontData, "Appearance63.FontData")
        resources.ApplyResources(Appearance63, "Appearance63")
        Appearance63.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Appearance = Appearance63
        UltraGridColumn120.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn120.Header.VisiblePosition = 0
        UltraGridColumn120.Hidden = True
        UltraGridColumn121.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn121.Header.VisiblePosition = 1
        UltraGridColumn121.Hidden = True
        UltraGridColumn122.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance134, "Appearance134")
        Appearance134.ForceApplyResources = ""
        UltraGridColumn122.CellAppearance = Appearance134
        resources.ApplyResources(Appearance135, "Appearance135")
        Appearance135.ForceApplyResources = ""
        UltraGridColumn122.Header.Appearance = Appearance135
        resources.ApplyResources(UltraGridColumn122.Header, "UltraGridColumn122.Header")
        UltraGridColumn122.Header.VisiblePosition = 6
        UltraGridColumn122.Width = 71
        UltraGridColumn122.ForceApplyResources = "Header"
        UltraGridColumn123.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn123.Header.VisiblePosition = 10
        UltraGridColumn123.Hidden = True
        UltraGridColumn124.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn124.Header.VisiblePosition = 11
        UltraGridColumn124.Hidden = True
        UltraGridColumn125.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance136, "Appearance136")
        Appearance136.ForceApplyResources = ""
        UltraGridColumn125.Header.Appearance = Appearance136
        resources.ApplyResources(UltraGridColumn125.Header, "UltraGridColumn125.Header")
        UltraGridColumn125.Header.VisiblePosition = 9
        UltraGridColumn125.Width = 73
        UltraGridColumn125.ForceApplyResources = "Header"
        UltraGridColumn126.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn126.Header.VisiblePosition = 12
        UltraGridColumn126.Hidden = True
        UltraGridColumn127.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn127.Header.VisiblePosition = 13
        UltraGridColumn127.Hidden = True
        UltraGridColumn128.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance137, "Appearance137")
        Appearance137.ForceApplyResources = ""
        UltraGridColumn128.CellAppearance = Appearance137
        resources.ApplyResources(Appearance138, "Appearance138")
        Appearance138.ForceApplyResources = ""
        UltraGridColumn128.Header.Appearance = Appearance138
        resources.ApplyResources(UltraGridColumn128.Header, "UltraGridColumn128.Header")
        UltraGridColumn128.Header.VisiblePosition = 8
        UltraGridColumn128.Hidden = True
        UltraGridColumn128.Width = 151
        UltraGridColumn128.ForceApplyResources = "Header"
        UltraGridColumn129.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance139, "Appearance139")
        Appearance139.ForceApplyResources = ""
        UltraGridColumn129.Header.Appearance = Appearance139
        resources.ApplyResources(UltraGridColumn129.Header, "UltraGridColumn129.Header")
        UltraGridColumn129.Header.VisiblePosition = 4
        resources.ApplyResources(UltraGridColumn129, "UltraGridColumn129")
        UltraGridColumn129.Width = 85
        UltraGridColumn129.ForceApplyResources = "Header|"
        UltraGridColumn130.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance140, "Appearance140")
        Appearance140.ForceApplyResources = ""
        UltraGridColumn130.Header.Appearance = Appearance140
        resources.ApplyResources(UltraGridColumn130.Header, "UltraGridColumn130.Header")
        UltraGridColumn130.Header.VisiblePosition = 5
        resources.ApplyResources(UltraGridColumn130, "UltraGridColumn130")
        UltraGridColumn130.Width = 82
        UltraGridColumn130.ForceApplyResources = "Header|"
        UltraGridColumn131.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn131.Header.VisiblePosition = 14
        UltraGridColumn131.Hidden = True
        UltraGridColumn132.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn132.Header.VisiblePosition = 15
        UltraGridColumn132.Hidden = True
        UltraGridColumn133.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn133.Header.VisiblePosition = 16
        UltraGridColumn133.Hidden = True
        UltraGridColumn134.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn134.Header.VisiblePosition = 17
        UltraGridColumn134.Hidden = True
        UltraGridColumn135.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn135.Header.VisiblePosition = 18
        UltraGridColumn135.Hidden = True
        UltraGridColumn136.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn136.Header.VisiblePosition = 19
        UltraGridColumn136.Hidden = True
        UltraGridColumn137.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn137.Header.VisiblePosition = 20
        UltraGridColumn137.Hidden = True
        UltraGridColumn138.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn138.Header.VisiblePosition = 21
        UltraGridColumn138.Hidden = True
        UltraGridColumn139.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn139.Header.VisiblePosition = 22
        UltraGridColumn139.Hidden = True
        UltraGridColumn140.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn140.Header.VisiblePosition = 23
        UltraGridColumn140.Hidden = True
        UltraGridColumn141.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance141, "Appearance141")
        Appearance141.ForceApplyResources = ""
        UltraGridColumn141.Header.Appearance = Appearance141
        resources.ApplyResources(UltraGridColumn141.Header, "UltraGridColumn141.Header")
        UltraGridColumn141.Header.VisiblePosition = 28
        resources.ApplyResources(UltraGridColumn141, "UltraGridColumn141")
        UltraGridColumn141.Width = 179
        UltraGridColumn141.ForceApplyResources = "Header|"
        UltraGridColumn142.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn142.Header.VisiblePosition = 24
        UltraGridColumn142.Hidden = True
        UltraGridColumn143.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn143.Header.VisiblePosition = 25
        UltraGridColumn143.Hidden = True
        UltraGridColumn144.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn144.Header.VisiblePosition = 26
        UltraGridColumn144.Hidden = True
        UltraGridColumn145.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance142, "Appearance142")
        Appearance142.ForceApplyResources = ""
        UltraGridColumn145.Header.Appearance = Appearance142
        resources.ApplyResources(UltraGridColumn145.Header, "UltraGridColumn145.Header")
        UltraGridColumn145.Header.VisiblePosition = 30
        resources.ApplyResources(UltraGridColumn145, "UltraGridColumn145")
        UltraGridColumn145.Width = 185
        UltraGridColumn145.ForceApplyResources = "Header|"
        UltraGridColumn146.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn146.Header.VisiblePosition = 31
        UltraGridColumn146.Hidden = True
        UltraGridColumn147.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn147.Header.VisiblePosition = 32
        UltraGridColumn147.Hidden = True
        UltraGridColumn148.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn148.Header.VisiblePosition = 33
        UltraGridColumn148.Hidden = True
        UltraGridColumn149.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn149.Header.VisiblePosition = 34
        UltraGridColumn149.Hidden = True
        UltraGridColumn150.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance143, "Appearance143")
        Appearance143.ForceApplyResources = ""
        UltraGridColumn150.CellAppearance = Appearance143
        resources.ApplyResources(Appearance144, "Appearance144")
        Appearance144.ForceApplyResources = ""
        UltraGridColumn150.Header.Appearance = Appearance144
        resources.ApplyResources(UltraGridColumn150.Header, "UltraGridColumn150.Header")
        UltraGridColumn150.Header.VisiblePosition = 27
        UltraGridColumn150.Width = 149
        UltraGridColumn150.ForceApplyResources = "Header"
        UltraGridColumn151.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn151.Header.VisiblePosition = 35
        UltraGridColumn151.Hidden = True
        UltraGridColumn152.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn152.Header.VisiblePosition = 36
        UltraGridColumn152.Hidden = True
        UltraGridColumn153.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn153.Header.VisiblePosition = 37
        UltraGridColumn153.Hidden = True
        UltraGridColumn154.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn154.Header.VisiblePosition = 38
        UltraGridColumn154.Hidden = True
        UltraGridColumn155.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn155.Header.VisiblePosition = 39
        UltraGridColumn155.Hidden = True
        UltraGridColumn156.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn156.Header.VisiblePosition = 40
        UltraGridColumn156.Hidden = True
        UltraGridColumn157.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn157.Header.VisiblePosition = 41
        UltraGridColumn157.Hidden = True
        UltraGridColumn158.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance145, "Appearance145")
        Appearance145.ForceApplyResources = ""
        UltraGridColumn158.CellAppearance = Appearance145
        resources.ApplyResources(Appearance146, "Appearance146")
        Appearance146.ForceApplyResources = ""
        UltraGridColumn158.Header.Appearance = Appearance146
        resources.ApplyResources(UltraGridColumn158.Header, "UltraGridColumn158.Header")
        UltraGridColumn158.Header.VisiblePosition = 7
        UltraGridColumn158.Hidden = True
        UltraGridColumn158.Width = 46
        UltraGridColumn158.ForceApplyResources = "Header"
        UltraGridColumn159.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance147, "Appearance147")
        Appearance147.ForceApplyResources = ""
        UltraGridColumn159.CellAppearance = Appearance147
        resources.ApplyResources(Appearance148, "Appearance148")
        Appearance148.ForceApplyResources = ""
        UltraGridColumn159.Header.Appearance = Appearance148
        resources.ApplyResources(UltraGridColumn159.Header, "UltraGridColumn159.Header")
        UltraGridColumn159.Header.VisiblePosition = 2
        UltraGridColumn159.Hidden = True
        UltraGridColumn159.Width = 68
        UltraGridColumn159.ForceApplyResources = "Header"
        UltraGridColumn160.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance149, "Appearance149")
        Appearance149.ForceApplyResources = ""
        UltraGridColumn160.CellAppearance = Appearance149
        resources.ApplyResources(Appearance150, "Appearance150")
        Appearance150.ForceApplyResources = ""
        UltraGridColumn160.Header.Appearance = Appearance150
        resources.ApplyResources(UltraGridColumn160.Header, "UltraGridColumn160.Header")
        UltraGridColumn160.Header.VisiblePosition = 3
        UltraGridColumn160.Width = 83
        UltraGridColumn160.ForceApplyResources = "Header"
        UltraGridColumn161.Header.VisiblePosition = 44
        UltraGridColumn162.Header.VisiblePosition = 45
        UltraGridColumn163.Header.VisiblePosition = 43
        UltraGridColumn164.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        UltraGridColumn164.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance151, "Appearance151")
        Appearance151.ForceApplyResources = ""
        UltraGridColumn164.CellAppearance = Appearance151
        Appearance152.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
        resources.ApplyResources(Appearance152, "Appearance152")
        Appearance152.ForceApplyResources = ""
        UltraGridColumn164.CellButtonAppearance = Appearance152
        UltraGridColumn164.Formula = "if( [SignIn] , ""已確認"" , ""未確認"" )"
        Appearance153.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
        resources.ApplyResources(Appearance153, "Appearance153")
        Appearance153.ForceApplyResources = ""
        UltraGridColumn164.Header.Appearance = Appearance153
        resources.ApplyResources(UltraGridColumn164.Header, "UltraGridColumn164.Header")
        UltraGridColumn164.Header.VisiblePosition = 29
        UltraGridColumn164.Width = 91
        UltraGridColumn164.ForceApplyResources = "Header"
        UltraGridColumn165.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        resources.ApplyResources(Appearance154, "Appearance154")
        Appearance154.ForceApplyResources = ""
        UltraGridColumn165.CellButtonAppearance = Appearance154
        UltraGridColumn165.Formula = "if( [SignIn] , ""取消預約確認"" , ""確認"" )"
        resources.ApplyResources(Appearance155, "Appearance155")
        Appearance155.ForceApplyResources = ""
        UltraGridColumn165.Header.Appearance = Appearance155
        resources.ApplyResources(UltraGridColumn165.Header, "UltraGridColumn165.Header")
        UltraGridColumn165.Header.VisiblePosition = 42
        UltraGridColumn165.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.Button
        UltraGridColumn165.Width = 106
        UltraGridColumn165.ForceApplyResources = "Header"
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn120, UltraGridColumn121, UltraGridColumn122, UltraGridColumn123, UltraGridColumn124, UltraGridColumn125, UltraGridColumn126, UltraGridColumn127, UltraGridColumn128, UltraGridColumn129, UltraGridColumn130, UltraGridColumn131, UltraGridColumn132, UltraGridColumn133, UltraGridColumn134, UltraGridColumn135, UltraGridColumn136, UltraGridColumn137, UltraGridColumn138, UltraGridColumn139, UltraGridColumn140, UltraGridColumn141, UltraGridColumn142, UltraGridColumn143, UltraGridColumn144, UltraGridColumn145, UltraGridColumn146, UltraGridColumn147, UltraGridColumn148, UltraGridColumn149, UltraGridColumn150, UltraGridColumn151, UltraGridColumn152, UltraGridColumn153, UltraGridColumn154, UltraGridColumn155, UltraGridColumn156, UltraGridColumn157, UltraGridColumn158, UltraGridColumn159, UltraGridColumn160, UltraGridColumn161, UltraGridColumn162, UltraGridColumn163, UltraGridColumn164, UltraGridColumn165})
        UltraGridBand1.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        UltraGridBand1.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        UltraGridBand1.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[True]
        UltraGridBand1.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
        UltraGridColumn166.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance156, "Appearance156")
        Appearance156.ForceApplyResources = ""
        UltraGridColumn166.CellAppearance = Appearance156
        resources.ApplyResources(Appearance157, "Appearance157")
        Appearance157.ForceApplyResources = ""
        UltraGridColumn166.Header.Appearance = Appearance157
        resources.ApplyResources(UltraGridColumn166.Header, "UltraGridColumn166.Header")
        UltraGridColumn166.Header.VisiblePosition = 2
        UltraGridColumn166.ForceApplyResources = "Header"
        UltraGridColumn167.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance158, "Appearance158")
        Appearance158.ForceApplyResources = ""
        UltraGridColumn167.CellAppearance = Appearance158
        resources.ApplyResources(Appearance159, "Appearance159")
        Appearance159.ForceApplyResources = ""
        UltraGridColumn167.Header.Appearance = Appearance159
        resources.ApplyResources(UltraGridColumn167.Header, "UltraGridColumn167.Header")
        UltraGridColumn167.Header.VisiblePosition = 0
        UltraGridColumn167.Width = 102
        UltraGridColumn167.ForceApplyResources = "Header"
        UltraGridColumn168.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance160, "Appearance160")
        Appearance160.ForceApplyResources = ""
        UltraGridColumn168.CellAppearance = Appearance160
        resources.ApplyResources(Appearance161, "Appearance161")
        Appearance161.ForceApplyResources = ""
        UltraGridColumn168.Header.Appearance = Appearance161
        resources.ApplyResources(UltraGridColumn168.Header, "UltraGridColumn168.Header")
        UltraGridColumn168.Header.VisiblePosition = 1
        UltraGridColumn168.Width = 94
        UltraGridColumn168.ForceApplyResources = "Header"
        UltraGridColumn169.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance162, "Appearance162")
        Appearance162.ForceApplyResources = ""
        UltraGridColumn169.CellAppearance = Appearance162
        resources.ApplyResources(UltraGridColumn169, "UltraGridColumn169")
        resources.ApplyResources(Appearance163, "Appearance163")
        Appearance163.ForceApplyResources = ""
        UltraGridColumn169.Header.Appearance = Appearance163
        resources.ApplyResources(UltraGridColumn169.Header, "UltraGridColumn169.Header")
        UltraGridColumn169.Header.VisiblePosition = 3
        UltraGridColumn169.Width = 97
        UltraGridColumn169.ForceApplyResources = "|Header"
        UltraGridColumn170.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance164, "Appearance164")
        Appearance164.ForceApplyResources = ""
        UltraGridColumn170.CellAppearance = Appearance164
        resources.ApplyResources(UltraGridColumn170, "UltraGridColumn170")
        resources.ApplyResources(Appearance165, "Appearance165")
        Appearance165.ForceApplyResources = ""
        UltraGridColumn170.Header.Appearance = Appearance165
        resources.ApplyResources(UltraGridColumn170.Header, "UltraGridColumn170.Header")
        UltraGridColumn170.Header.VisiblePosition = 4
        UltraGridColumn170.Width = 96
        UltraGridColumn170.ForceApplyResources = "|Header"
        UltraGridColumn171.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance166, "Appearance166")
        Appearance166.ForceApplyResources = ""
        UltraGridColumn171.CellAppearance = Appearance166
        resources.ApplyResources(UltraGridColumn171, "UltraGridColumn171")
        UltraGridColumn171.Formula = "[sale_price]-[real_receiving]"
        resources.ApplyResources(Appearance167, "Appearance167")
        Appearance167.ForceApplyResources = ""
        UltraGridColumn171.Header.Appearance = Appearance167
        resources.ApplyResources(UltraGridColumn171.Header, "UltraGridColumn171.Header")
        UltraGridColumn171.Header.VisiblePosition = 5
        UltraGridColumn171.Width = 97
        UltraGridColumn171.ForceApplyResources = "|Header"
        UltraGridColumn172.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance168, "Appearance168")
        Appearance168.ForceApplyResources = ""
        UltraGridColumn172.CellAppearance = Appearance168
        resources.ApplyResources(Appearance169, "Appearance169")
        Appearance169.ForceApplyResources = ""
        UltraGridColumn172.Header.Appearance = Appearance169
        resources.ApplyResources(UltraGridColumn172.Header, "UltraGridColumn172.Header")
        UltraGridColumn172.Header.VisiblePosition = 6
        UltraGridColumn172.Width = 87
        UltraGridColumn172.ForceApplyResources = "Header"
        UltraGridColumn173.Header.VisiblePosition = 7
        UltraGridColumn173.Hidden = True
        UltraGridColumn174.Header.VisiblePosition = 8
        UltraGridColumn175.Header.VisiblePosition = 9
        UltraGridBand2.Columns.AddRange(New Object() {UltraGridColumn166, UltraGridColumn167, UltraGridColumn168, UltraGridColumn169, UltraGridColumn170, UltraGridColumn171, UltraGridColumn172, UltraGridColumn173, UltraGridColumn174, UltraGridColumn175})
        UltraGridBand2.Header.Caption = resources.GetString("resource.Caption")
        UltraGridBand2.HeaderVisible = True
        UltraGridBand2.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        UltraGridBand2.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        UltraGridBand2.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
        UltraGridColumn176.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn176.Header.VisiblePosition = 4
        UltraGridColumn176.Hidden = True
        UltraGridColumn177.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance170, "Appearance170")
        Appearance170.ForceApplyResources = ""
        UltraGridColumn177.CellAppearance = Appearance170
        resources.ApplyResources(Appearance171, "Appearance171")
        Appearance171.ForceApplyResources = ""
        UltraGridColumn177.Header.Appearance = Appearance171
        resources.ApplyResources(UltraGridColumn177.Header, "UltraGridColumn177.Header")
        UltraGridColumn177.Header.VisiblePosition = 1
        UltraGridColumn177.Width = 88
        UltraGridColumn177.ForceApplyResources = "Header"
        UltraGridColumn178.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance172, "Appearance172")
        Appearance172.ForceApplyResources = ""
        UltraGridColumn178.CellAppearance = Appearance172
        resources.ApplyResources(Appearance173, "Appearance173")
        Appearance173.ForceApplyResources = ""
        UltraGridColumn178.Header.Appearance = Appearance173
        resources.ApplyResources(UltraGridColumn178.Header, "UltraGridColumn178.Header")
        UltraGridColumn178.Header.VisiblePosition = 2
        UltraGridColumn178.Width = 200
        UltraGridColumn178.ForceApplyResources = "Header"
        UltraGridColumn179.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn179.Header.VisiblePosition = 5
        UltraGridColumn179.Hidden = True
        UltraGridColumn179.Width = 92
        UltraGridColumn180.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn180.Header.VisiblePosition = 6
        UltraGridColumn180.Hidden = True
        UltraGridColumn180.Width = 96
        UltraGridColumn181.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance174, "Appearance174")
        Appearance174.ForceApplyResources = ""
        UltraGridColumn181.CellAppearance = Appearance174
        resources.ApplyResources(UltraGridColumn181, "UltraGridColumn181")
        UltraGridColumn181.Formula = "[sale_price] - [discount]"
        resources.ApplyResources(Appearance175, "Appearance175")
        Appearance175.ForceApplyResources = ""
        UltraGridColumn181.Header.Appearance = Appearance175
        resources.ApplyResources(UltraGridColumn181.Header, "UltraGridColumn181.Header")
        UltraGridColumn181.Header.VisiblePosition = 7
        UltraGridColumn181.Width = 97
        UltraGridColumn181.ForceApplyResources = "|Header"
        UltraGridColumn182.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance176, "Appearance176")
        Appearance176.ForceApplyResources = ""
        UltraGridColumn182.CellAppearance = Appearance176
        resources.ApplyResources(UltraGridColumn182, "UltraGridColumn182")
        resources.ApplyResources(Appearance177, "Appearance177")
        Appearance177.ForceApplyResources = ""
        UltraGridColumn182.Header.Appearance = Appearance177
        resources.ApplyResources(UltraGridColumn182.Header, "UltraGridColumn182.Header")
        UltraGridColumn182.Header.VisiblePosition = 3
        UltraGridColumn182.Width = 83
        UltraGridColumn182.ForceApplyResources = "|Header"
        UltraGridColumn183.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance178, "Appearance178")
        Appearance178.ForceApplyResources = ""
        UltraGridColumn183.CellAppearance = Appearance178
        resources.ApplyResources(Appearance179, "Appearance179")
        Appearance179.ForceApplyResources = ""
        UltraGridColumn183.Header.Appearance = Appearance179
        resources.ApplyResources(UltraGridColumn183.Header, "UltraGridColumn183.Header")
        UltraGridColumn183.Header.VisiblePosition = 0
        UltraGridColumn183.Width = 83
        UltraGridColumn183.ForceApplyResources = "Header"
        UltraGridColumn184.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        UltraGridColumn184.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance180, "Appearance180")
        Appearance180.ForceApplyResources = ""
        UltraGridColumn184.CellAppearance = Appearance180
        resources.ApplyResources(Appearance181, "Appearance181")
        Appearance181.ForceApplyResources = ""
        UltraGridColumn184.Header.Appearance = Appearance181
        resources.ApplyResources(UltraGridColumn184.Header, "UltraGridColumn184.Header")
        UltraGridColumn184.Header.VisiblePosition = 8
        UltraGridColumn184.Width = 60
        UltraGridColumn184.ForceApplyResources = "Header"
        UltraGridColumn185.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        UltraGridColumn185.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance182, "Appearance182")
        Appearance182.ForceApplyResources = ""
        UltraGridColumn185.CellAppearance = Appearance182
        resources.ApplyResources(Appearance183, "Appearance183")
        Appearance183.ForceApplyResources = ""
        UltraGridColumn185.Header.Appearance = Appearance183
        resources.ApplyResources(UltraGridColumn185.Header, "UltraGridColumn185.Header")
        UltraGridColumn185.Header.VisiblePosition = 9
        UltraGridColumn185.Width = 63
        UltraGridColumn185.ForceApplyResources = "Header"
        UltraGridColumn186.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        UltraGridColumn186.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance184, "Appearance184")
        Appearance184.ForceApplyResources = ""
        UltraGridColumn186.CellAppearance = Appearance184
        resources.ApplyResources(Appearance185, "Appearance185")
        Appearance185.ForceApplyResources = ""
        UltraGridColumn186.Header.Appearance = Appearance185
        resources.ApplyResources(UltraGridColumn186.Header, "UltraGridColumn186.Header")
        UltraGridColumn186.Header.VisiblePosition = 10
        UltraGridColumn186.Width = 63
        UltraGridColumn186.ForceApplyResources = "Header"
        UltraGridColumn187.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        UltraGridColumn187.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance186, "Appearance186")
        Appearance186.ForceApplyResources = ""
        UltraGridColumn187.CellAppearance = Appearance186
        resources.ApplyResources(Appearance187, "Appearance187")
        Appearance187.ForceApplyResources = ""
        UltraGridColumn187.Header.Appearance = Appearance187
        resources.ApplyResources(UltraGridColumn187.Header, "UltraGridColumn187.Header")
        UltraGridColumn187.Header.VisiblePosition = 11
        UltraGridColumn187.Hidden = True
        UltraGridColumn187.Width = 79
        UltraGridColumn187.ForceApplyResources = "Header"
        UltraGridColumn188.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        UltraGridColumn188.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance188, "Appearance188")
        Appearance188.ForceApplyResources = ""
        UltraGridColumn188.CellAppearance = Appearance188
        resources.ApplyResources(Appearance189, "Appearance189")
        Appearance189.ForceApplyResources = ""
        UltraGridColumn188.Header.Appearance = Appearance189
        resources.ApplyResources(UltraGridColumn188.Header, "UltraGridColumn188.Header")
        UltraGridColumn188.Header.VisiblePosition = 12
        UltraGridColumn188.Width = 72
        UltraGridColumn188.ForceApplyResources = "Header"
        UltraGridColumn189.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn189.Header.VisiblePosition = 13
        UltraGridColumn189.Hidden = True
        UltraGridColumn190.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn190.Header.VisiblePosition = 14
        UltraGridColumn190.Hidden = True
        resources.ApplyResources(Appearance190, "Appearance190")
        Appearance190.ForceApplyResources = ""
        UltraGridColumn191.CellAppearance = Appearance190
        resources.ApplyResources(Appearance191, "Appearance191")
        Appearance191.ForceApplyResources = ""
        UltraGridColumn191.Header.Appearance = Appearance191
        resources.ApplyResources(UltraGridColumn191.Header, "UltraGridColumn191.Header")
        UltraGridColumn191.Header.VisiblePosition = 16
        UltraGridColumn191.ForceApplyResources = "Header"
        UltraGridColumn192.Header.VisiblePosition = 17
        UltraGridColumn192.Hidden = True
        UltraGridColumn193.Header.VisiblePosition = 18
        UltraGridColumn193.Hidden = True
        UltraGridColumn194.Header.VisiblePosition = 19
        UltraGridColumn195.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance192, "Appearance192")
        Appearance192.ForceApplyResources = ""
        UltraGridColumn195.CellAppearance = Appearance192
        UltraGridColumn195.DataType = GetType(Integer)
        UltraGridColumn195.Formula = resources.GetString("UltraGridColumn195.Formula")
        resources.ApplyResources(Appearance193, "Appearance193")
        Appearance193.ForceApplyResources = ""
        UltraGridColumn195.Header.Appearance = Appearance193
        resources.ApplyResources(UltraGridColumn195.Header, "UltraGridColumn195.Header")
        UltraGridColumn195.Header.VisiblePosition = 15
        UltraGridColumn195.ForceApplyResources = "Header"
        UltraGridBand3.Columns.AddRange(New Object() {UltraGridColumn176, UltraGridColumn177, UltraGridColumn178, UltraGridColumn179, UltraGridColumn180, UltraGridColumn181, UltraGridColumn182, UltraGridColumn183, UltraGridColumn184, UltraGridColumn185, UltraGridColumn186, UltraGridColumn187, UltraGridColumn188, UltraGridColumn189, UltraGridColumn190, UltraGridColumn191, UltraGridColumn192, UltraGridColumn193, UltraGridColumn194, UltraGridColumn195})
        UltraGridBand3.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        UltraGridColumn196.Header.VisiblePosition = 0
        UltraGridColumn196.Hidden = True
        UltraGridColumn197.Header.VisiblePosition = 1
        UltraGridColumn197.Hidden = True
        UltraGridColumn198.Header.VisiblePosition = 2
        UltraGridColumn198.Hidden = True
        UltraGridColumn199.Header.VisiblePosition = 3
        UltraGridColumn199.Hidden = True
        UltraGridColumn200.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance194, "Appearance194")
        Appearance194.ForceApplyResources = ""
        UltraGridColumn200.CellAppearance = Appearance194
        resources.ApplyResources(Appearance195, "Appearance195")
        Appearance195.ForceApplyResources = ""
        UltraGridColumn200.Header.Appearance = Appearance195
        resources.ApplyResources(UltraGridColumn200.Header, "UltraGridColumn200.Header")
        UltraGridColumn200.Header.VisiblePosition = 6
        UltraGridColumn200.Width = 86
        UltraGridColumn200.ForceApplyResources = "Header"
        UltraGridColumn201.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance196, "Appearance196")
        Appearance196.ForceApplyResources = ""
        UltraGridColumn201.CellAppearance = Appearance196
        resources.ApplyResources(Appearance197, "Appearance197")
        Appearance197.ForceApplyResources = ""
        UltraGridColumn201.Header.Appearance = Appearance197
        resources.ApplyResources(UltraGridColumn201.Header, "UltraGridColumn201.Header")
        UltraGridColumn201.Header.VisiblePosition = 7
        UltraGridColumn201.Width = 200
        UltraGridColumn201.ForceApplyResources = "Header"
        UltraGridColumn202.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance198, "Appearance198")
        Appearance198.ForceApplyResources = ""
        UltraGridColumn202.CellAppearance = Appearance198
        resources.ApplyResources(Appearance199, "Appearance199")
        Appearance199.ForceApplyResources = ""
        UltraGridColumn202.Header.Appearance = Appearance199
        resources.ApplyResources(UltraGridColumn202.Header, "UltraGridColumn202.Header")
        UltraGridColumn202.Header.VisiblePosition = 4
        UltraGridColumn202.Hidden = True
        UltraGridColumn202.Width = 63
        UltraGridColumn202.ForceApplyResources = "Header"
        UltraGridColumn203.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance200, "Appearance200")
        Appearance200.ForceApplyResources = ""
        UltraGridColumn203.CellAppearance = Appearance200
        resources.ApplyResources(Appearance201, "Appearance201")
        Appearance201.ForceApplyResources = ""
        UltraGridColumn203.Header.Appearance = Appearance201
        resources.ApplyResources(UltraGridColumn203.Header, "UltraGridColumn203.Header")
        UltraGridColumn203.Header.VisiblePosition = 9
        UltraGridColumn203.ForceApplyResources = "Header"
        UltraGridColumn204.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance202, "Appearance202")
        Appearance202.ForceApplyResources = ""
        UltraGridColumn204.CellAppearance = Appearance202
        resources.ApplyResources(Appearance203, "Appearance203")
        Appearance203.ForceApplyResources = ""
        UltraGridColumn204.Header.Appearance = Appearance203
        resources.ApplyResources(UltraGridColumn204.Header, "UltraGridColumn204.Header")
        UltraGridColumn204.Header.VisiblePosition = 8
        UltraGridColumn204.ForceApplyResources = "Header"
        UltraGridColumn205.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance204, "Appearance204")
        Appearance204.ForceApplyResources = ""
        UltraGridColumn205.CellAppearance = Appearance204
        resources.ApplyResources(UltraGridColumn205, "UltraGridColumn205")
        resources.ApplyResources(Appearance205, "Appearance205")
        Appearance205.ForceApplyResources = ""
        UltraGridColumn205.Header.Appearance = Appearance205
        resources.ApplyResources(UltraGridColumn205.Header, "UltraGridColumn205.Header")
        UltraGridColumn205.Header.VisiblePosition = 10
        UltraGridColumn205.Width = 96
        UltraGridColumn205.ForceApplyResources = "|Header"
        UltraGridColumn206.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance206, "Appearance206")
        Appearance206.ForceApplyResources = ""
        UltraGridColumn206.CellAppearance = Appearance206
        resources.ApplyResources(UltraGridColumn206, "UltraGridColumn206")
        resources.ApplyResources(Appearance207, "Appearance207")
        Appearance207.ForceApplyResources = ""
        UltraGridColumn206.Header.Appearance = Appearance207
        resources.ApplyResources(UltraGridColumn206.Header, "UltraGridColumn206.Header")
        UltraGridColumn206.Header.VisiblePosition = 11
        UltraGridColumn206.Width = 88
        UltraGridColumn206.ForceApplyResources = "|Header"
        UltraGridColumn207.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn207.Header.VisiblePosition = 12
        UltraGridColumn207.Hidden = True
        UltraGridColumn208.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn208.Header.VisiblePosition = 13
        UltraGridColumn208.Hidden = True
        UltraGridColumn209.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn209.Header.VisiblePosition = 14
        UltraGridColumn209.Hidden = True
        UltraGridColumn210.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn210.Header.VisiblePosition = 15
        UltraGridColumn210.Hidden = True
        UltraGridColumn211.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn211.Header.VisiblePosition = 16
        UltraGridColumn211.Hidden = True
        UltraGridColumn212.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance208, "Appearance208")
        Appearance208.ForceApplyResources = ""
        UltraGridColumn212.CellAppearance = Appearance208
        resources.ApplyResources(Appearance209, "Appearance209")
        Appearance209.ForceApplyResources = ""
        UltraGridColumn212.Header.Appearance = Appearance209
        resources.ApplyResources(UltraGridColumn212.Header, "UltraGridColumn212.Header")
        UltraGridColumn212.Header.VisiblePosition = 5
        UltraGridColumn212.Width = 72
        UltraGridColumn212.ForceApplyResources = "Header"
        resources.ApplyResources(Appearance210, "Appearance210")
        Appearance210.ForceApplyResources = ""
        UltraGridColumn213.CellAppearance = Appearance210
        UltraGridColumn213.DataType = GetType(Integer)
        resources.ApplyResources(UltraGridColumn213, "UltraGridColumn213")
        UltraGridColumn213.Formula = "[original_sale_price] - [original_discount]"
        resources.ApplyResources(Appearance211, "Appearance211")
        Appearance211.ForceApplyResources = ""
        UltraGridColumn213.Header.Appearance = Appearance211
        resources.ApplyResources(UltraGridColumn213.Header, "UltraGridColumn213.Header")
        UltraGridColumn213.Header.VisiblePosition = 17
        UltraGridColumn213.Width = 83
        UltraGridColumn213.ForceApplyResources = "|Header"
        UltraGridBand4.Columns.AddRange(New Object() {UltraGridColumn196, UltraGridColumn197, UltraGridColumn198, UltraGridColumn199, UltraGridColumn200, UltraGridColumn201, UltraGridColumn202, UltraGridColumn203, UltraGridColumn204, UltraGridColumn205, UltraGridColumn206, UltraGridColumn207, UltraGridColumn208, UltraGridColumn209, UltraGridColumn210, UltraGridColumn211, UltraGridColumn212, UltraGridColumn213})
        UltraGridColumn214.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn214.Header.VisiblePosition = 0
        UltraGridColumn214.Hidden = True
        UltraGridColumn214.Width = 94
        UltraGridColumn215.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn215.Header.VisiblePosition = 1
        UltraGridColumn215.Hidden = True
        UltraGridColumn215.Width = 94
        UltraGridColumn216.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance212, "Appearance212")
        Appearance212.ForceApplyResources = ""
        UltraGridColumn216.CellButtonAppearance = Appearance212
        resources.ApplyResources(Appearance213, "Appearance213")
        Appearance213.ForceApplyResources = ""
        UltraGridColumn216.Header.Appearance = Appearance213
        resources.ApplyResources(UltraGridColumn216.Header, "UltraGridColumn216.Header")
        UltraGridColumn216.Header.VisiblePosition = 2
        UltraGridColumn216.Width = 94
        UltraGridColumn216.ForceApplyResources = "Header"
        UltraGridColumn217.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance214, "Appearance214")
        Appearance214.ForceApplyResources = ""
        UltraGridColumn217.CellAppearance = Appearance214
        resources.ApplyResources(UltraGridColumn217, "UltraGridColumn217")
        resources.ApplyResources(Appearance215, "Appearance215")
        Appearance215.ForceApplyResources = ""
        UltraGridColumn217.Header.Appearance = Appearance215
        resources.ApplyResources(UltraGridColumn217.Header, "UltraGridColumn217.Header")
        UltraGridColumn217.Header.VisiblePosition = 4
        UltraGridColumn217.Width = 92
        UltraGridColumn217.ForceApplyResources = "|Header"
        UltraGridColumn218.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn218.Header.VisiblePosition = 5
        UltraGridColumn218.Hidden = True
        UltraGridColumn218.Width = 97
        UltraGridColumn219.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance216, "Appearance216")
        Appearance216.ForceApplyResources = ""
        UltraGridColumn219.CellButtonAppearance = Appearance216
        resources.ApplyResources(Appearance217, "Appearance217")
        Appearance217.ForceApplyResources = ""
        UltraGridColumn219.Header.Appearance = Appearance217
        resources.ApplyResources(UltraGridColumn219.Header, "UltraGridColumn219.Header")
        UltraGridColumn219.Header.VisiblePosition = 3
        UltraGridColumn219.Width = 123
        UltraGridColumn219.ForceApplyResources = "Header"
        UltraGridColumn220.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance218, "Appearance218")
        Appearance218.ForceApplyResources = ""
        UltraGridColumn220.CellButtonAppearance = Appearance218
        resources.ApplyResources(Appearance219, "Appearance219")
        Appearance219.ForceApplyResources = ""
        UltraGridColumn220.Header.Appearance = Appearance219
        resources.ApplyResources(UltraGridColumn220.Header, "UltraGridColumn220.Header")
        UltraGridColumn220.Header.VisiblePosition = 6
        UltraGridColumn220.Width = 96
        UltraGridColumn220.ForceApplyResources = "Header"
        UltraGridBand5.Columns.AddRange(New Object() {UltraGridColumn214, UltraGridColumn215, UltraGridColumn216, UltraGridColumn217, UltraGridColumn218, UltraGridColumn219, UltraGridColumn220})
        UltraGridBand5.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        UltraGridColumn221.Header.VisiblePosition = 15
        UltraGridColumn221.Hidden = True
        UltraGridColumn222.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance220, "Appearance220")
        Appearance220.ForceApplyResources = ""
        UltraGridColumn222.CellAppearance = Appearance220
        resources.ApplyResources(Appearance221, "Appearance221")
        Appearance221.ForceApplyResources = ""
        UltraGridColumn222.Header.Appearance = Appearance221
        resources.ApplyResources(UltraGridColumn222.Header, "UltraGridColumn222.Header")
        UltraGridColumn222.Header.VisiblePosition = 1
        UltraGridColumn222.Width = 100
        UltraGridColumn222.ForceApplyResources = "Header"
        UltraGridColumn223.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance222, "Appearance222")
        Appearance222.ForceApplyResources = ""
        UltraGridColumn223.CellAppearance = Appearance222
        resources.ApplyResources(Appearance223, "Appearance223")
        Appearance223.ForceApplyResources = ""
        UltraGridColumn223.Header.Appearance = Appearance223
        resources.ApplyResources(UltraGridColumn223.Header, "UltraGridColumn223.Header")
        UltraGridColumn223.Header.VisiblePosition = 2
        UltraGridColumn223.Width = 121
        UltraGridColumn223.ForceApplyResources = "Header"
        UltraGridColumn224.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance224, "Appearance224")
        Appearance224.ForceApplyResources = ""
        UltraGridColumn224.CellAppearance = Appearance224
        resources.ApplyResources(Appearance225, "Appearance225")
        Appearance225.ForceApplyResources = ""
        UltraGridColumn224.Header.Appearance = Appearance225
        resources.ApplyResources(UltraGridColumn224.Header, "UltraGridColumn224.Header")
        UltraGridColumn224.Header.VisiblePosition = 3
        UltraGridColumn224.Width = 199
        UltraGridColumn224.ForceApplyResources = "Header"
        UltraGridColumn225.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance226, "Appearance226")
        Appearance226.ForceApplyResources = ""
        UltraGridColumn225.CellAppearance = Appearance226
        resources.ApplyResources(Appearance227, "Appearance227")
        Appearance227.ForceApplyResources = ""
        UltraGridColumn225.Header.Appearance = Appearance227
        resources.ApplyResources(UltraGridColumn225.Header, "UltraGridColumn225.Header")
        UltraGridColumn225.Header.VisiblePosition = 0
        UltraGridColumn225.Width = 81
        UltraGridColumn225.ForceApplyResources = "Header"
        UltraGridColumn226.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance228, "Appearance228")
        Appearance228.ForceApplyResources = ""
        UltraGridColumn226.CellAppearance = Appearance228
        resources.ApplyResources(Appearance229, "Appearance229")
        Appearance229.ForceApplyResources = ""
        UltraGridColumn226.Header.Appearance = Appearance229
        resources.ApplyResources(UltraGridColumn226.Header, "UltraGridColumn226.Header")
        UltraGridColumn226.Header.VisiblePosition = 4
        UltraGridColumn226.ForceApplyResources = "Header"
        UltraGridColumn227.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        UltraGridColumn227.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance230, "Appearance230")
        Appearance230.ForceApplyResources = ""
        UltraGridColumn227.CellAppearance = Appearance230
        resources.ApplyResources(Appearance231, "Appearance231")
        Appearance231.ForceApplyResources = ""
        UltraGridColumn227.Header.Appearance = Appearance231
        resources.ApplyResources(UltraGridColumn227.Header, "UltraGridColumn227.Header")
        UltraGridColumn227.Header.VisiblePosition = 5
        UltraGridColumn227.ForceApplyResources = "Header"
        UltraGridColumn228.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        UltraGridColumn228.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance232, "Appearance232")
        Appearance232.ForceApplyResources = ""
        UltraGridColumn228.CellAppearance = Appearance232
        resources.ApplyResources(Appearance233, "Appearance233")
        Appearance233.ForceApplyResources = ""
        UltraGridColumn228.Header.Appearance = Appearance233
        resources.ApplyResources(UltraGridColumn228.Header, "UltraGridColumn228.Header")
        UltraGridColumn228.Header.VisiblePosition = 6
        UltraGridColumn228.ForceApplyResources = "Header"
        UltraGridColumn229.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        UltraGridColumn229.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance234, "Appearance234")
        Appearance234.ForceApplyResources = ""
        UltraGridColumn229.CellAppearance = Appearance234
        resources.ApplyResources(Appearance235, "Appearance235")
        Appearance235.ForceApplyResources = ""
        UltraGridColumn229.Header.Appearance = Appearance235
        resources.ApplyResources(UltraGridColumn229.Header, "UltraGridColumn229.Header")
        UltraGridColumn229.Header.VisiblePosition = 7
        UltraGridColumn229.ForceApplyResources = "Header"
        UltraGridColumn230.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        UltraGridColumn230.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance236, "Appearance236")
        Appearance236.ForceApplyResources = ""
        UltraGridColumn230.CellAppearance = Appearance236
        resources.ApplyResources(Appearance237, "Appearance237")
        Appearance237.ForceApplyResources = ""
        UltraGridColumn230.Header.Appearance = Appearance237
        resources.ApplyResources(UltraGridColumn230.Header, "UltraGridColumn230.Header")
        UltraGridColumn230.Header.VisiblePosition = 8
        UltraGridColumn230.Hidden = True
        UltraGridColumn230.ForceApplyResources = "Header"
        UltraGridColumn231.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        UltraGridColumn231.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance238, "Appearance238")
        Appearance238.ForceApplyResources = ""
        UltraGridColumn231.CellAppearance = Appearance238
        resources.ApplyResources(Appearance239, "Appearance239")
        Appearance239.ForceApplyResources = ""
        UltraGridColumn231.Header.Appearance = Appearance239
        resources.ApplyResources(UltraGridColumn231.Header, "UltraGridColumn231.Header")
        UltraGridColumn231.Header.VisiblePosition = 9
        UltraGridColumn231.ForceApplyResources = "Header"
        UltraGridColumn232.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn232.Header.VisiblePosition = 10
        UltraGridColumn232.Hidden = True
        UltraGridColumn233.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn233.Header.VisiblePosition = 11
        UltraGridColumn233.Hidden = True
        UltraGridColumn234.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn234.Header.VisiblePosition = 12
        UltraGridColumn234.Hidden = True
        UltraGridColumn235.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance240, "Appearance240")
        Appearance240.ForceApplyResources = ""
        UltraGridColumn235.CellAppearance = Appearance240
        resources.ApplyResources(Appearance241, "Appearance241")
        Appearance241.ForceApplyResources = ""
        UltraGridColumn235.Header.Appearance = Appearance241
        resources.ApplyResources(UltraGridColumn235.Header, "UltraGridColumn235.Header")
        UltraGridColumn235.Header.VisiblePosition = 14
        UltraGridColumn235.Width = 117
        UltraGridColumn235.ForceApplyResources = "Header"
        UltraGridColumn236.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance242, "Appearance242")
        Appearance242.ForceApplyResources = ""
        UltraGridColumn236.CellAppearance = Appearance242
        UltraGridColumn236.Formula = resources.GetString("UltraGridColumn236.Formula")
        resources.ApplyResources(Appearance243, "Appearance243")
        Appearance243.ForceApplyResources = ""
        UltraGridColumn236.Header.Appearance = Appearance243
        resources.ApplyResources(UltraGridColumn236.Header, "UltraGridColumn236.Header")
        UltraGridColumn236.Header.VisiblePosition = 13
        UltraGridColumn236.Width = 84
        UltraGridColumn236.ForceApplyResources = "Header"
        UltraGridBand6.Columns.AddRange(New Object() {UltraGridColumn221, UltraGridColumn222, UltraGridColumn223, UltraGridColumn224, UltraGridColumn225, UltraGridColumn226, UltraGridColumn227, UltraGridColumn228, UltraGridColumn229, UltraGridColumn230, UltraGridColumn231, UltraGridColumn232, UltraGridColumn233, UltraGridColumn234, UltraGridColumn235, UltraGridColumn236})
        resources.ApplyResources(Appearance244, "Appearance244")
        Appearance244.ForceApplyResources = ""
        UltraGridBand6.Header.Appearance = Appearance244
        UltraGridBand6.Header.Caption = resources.GetString("resource.Caption1")
        UltraGridBand6.HeaderVisible = True
        UltraGridBand6.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        UltraGridColumn237.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance245, "Appearance245")
        Appearance245.ForceApplyResources = ""
        UltraGridColumn237.CellAppearance = Appearance245
        resources.ApplyResources(Appearance246, "Appearance246")
        Appearance246.ForceApplyResources = ""
        UltraGridColumn237.Header.Appearance = Appearance246
        resources.ApplyResources(UltraGridColumn237.Header, "UltraGridColumn237.Header")
        UltraGridColumn237.Header.VisiblePosition = 0
        UltraGridColumn237.Width = 110
        UltraGridColumn237.ForceApplyResources = "Header"
        UltraGridColumn238.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance247, "Appearance247")
        Appearance247.ForceApplyResources = ""
        UltraGridColumn238.CellAppearance = Appearance247
        resources.ApplyResources(Appearance248, "Appearance248")
        Appearance248.ForceApplyResources = ""
        UltraGridColumn238.Header.Appearance = Appearance248
        resources.ApplyResources(UltraGridColumn238.Header, "UltraGridColumn238.Header")
        UltraGridColumn238.Header.VisiblePosition = 1
        UltraGridColumn238.Width = 86
        UltraGridColumn238.ForceApplyResources = "Header"
        UltraGridBand7.Columns.AddRange(New Object() {UltraGridColumn237, UltraGridColumn238})
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand2)
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand3)
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand4)
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand5)
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand6)
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand7)
        Appearance88.BackColor = System.Drawing.Color.Transparent
        resources.ApplyResources(Appearance88.FontData, "Appearance88.FontData")
        resources.ApplyResources(Appearance88, "Appearance88")
        Appearance88.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.CardAreaAppearance = Appearance88
        Appearance89.BackColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Appearance89.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(112, Byte), Integer), CType(CType(111, Byte), Integer), CType(CType(145, Byte), Integer))
        Appearance89.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance89.FontData, "Appearance89.FontData")
        Appearance89.ForeColor = System.Drawing.Color.White
        Appearance89.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        resources.ApplyResources(Appearance89, "Appearance89")
        Appearance89.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.HeaderAppearance = Appearance89
        Appearance90.BackColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Appearance90.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(112, Byte), Integer), CType(CType(111, Byte), Integer), CType(CType(145, Byte), Integer))
        Appearance90.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance90.FontData, "Appearance90.FontData")
        resources.ApplyResources(Appearance90, "Appearance90")
        Appearance90.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.RowSelectorAppearance = Appearance90
        Appearance91.BackColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(148, Byte), Integer))
        Appearance91.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(149, Byte), Integer), CType(CType(21, Byte), Integer))
        Appearance91.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance91.FontData, "Appearance91.FontData")
        resources.ApplyResources(Appearance91, "Appearance91")
        Appearance91.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.SelectedRowAppearance = Appearance91
        resources.ApplyResources(Me.grdResult, "grdResult")
        Me.grdResult.Name = "grdResult"
        '
        'UltraCalcManager1
        '
        Me.UltraCalcManager1.ContainingControl = Me
        '
        'dsGrid
        '
        UltraDataColumn1.DataType = GetType(System.Guid)
        UltraDataColumn2.DataType = GetType(System.Guid)
        UltraDataColumn3.DataType = GetType(System.Guid)
        UltraDataColumn4.DataType = GetType(System.Guid)
        UltraDataColumn8.DataType = GetType(Integer)
        UltraDataColumn9.DataType = GetType(Integer)
        UltraDataColumn10.DataType = GetType(Integer)
        UltraDataColumn11.DataType = GetType(Integer)
        UltraDataColumn15.DataType = GetType(Boolean)
        UltraDataBand3.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3, UltraDataColumn4, UltraDataColumn5, UltraDataColumn6, UltraDataColumn7, UltraDataColumn8, UltraDataColumn9, UltraDataColumn10, UltraDataColumn11, UltraDataColumn12, UltraDataColumn13, UltraDataColumn14, UltraDataColumn15, UltraDataColumn16, UltraDataColumn17})
        UltraDataBand2.ChildBands.AddRange(New Object() {UltraDataBand3})
        UltraDataColumn18.DataType = GetType(System.Guid)
        UltraDataColumn21.DataType = GetType(Integer)
        UltraDataColumn22.DataType = GetType(Integer)
        UltraDataColumn23.DataType = GetType(Integer)
        UltraDataColumn24.DataType = GetType(Integer)
        UltraDataColumn26.DataType = GetType(Integer)
        UltraDataColumn27.DataType = GetType(Integer)
        UltraDataColumn28.DataType = GetType(Integer)
        UltraDataColumn29.DataType = GetType(Integer)
        UltraDataColumn30.DataType = GetType(Integer)
        UltraDataColumn35.DataType = GetType(System.Guid)
        UltraDataBand2.Columns.AddRange(New Object() {UltraDataColumn18, UltraDataColumn19, UltraDataColumn20, UltraDataColumn21, UltraDataColumn22, UltraDataColumn23, UltraDataColumn24, UltraDataColumn25, UltraDataColumn26, UltraDataColumn27, UltraDataColumn28, UltraDataColumn29, UltraDataColumn30, UltraDataColumn31, UltraDataColumn32, UltraDataColumn33, UltraDataColumn34, UltraDataColumn35})
        UltraDataColumn36.DataType = GetType(System.Guid)
        UltraDataColumn39.DataType = GetType(Integer)
        UltraDataColumn41.DataType = GetType(Date)
        UltraDataBand4.Columns.AddRange(New Object() {UltraDataColumn36, UltraDataColumn37, UltraDataColumn38, UltraDataColumn39, UltraDataColumn40, UltraDataColumn41, UltraDataColumn42})
        UltraDataBand1.ChildBands.AddRange(New Object() {UltraDataBand2, UltraDataBand4})
        UltraDataColumn43.DataType = GetType(Date)
        UltraDataColumn46.DataType = GetType(UInteger)
        UltraDataColumn47.DataType = GetType(UInteger)
        UltraDataColumn48.DataType = GetType(UInteger)
        UltraDataColumn50.DataType = GetType(System.Guid)
        UltraDataBand1.Columns.AddRange(New Object() {UltraDataColumn43, UltraDataColumn44, UltraDataColumn45, UltraDataColumn46, UltraDataColumn47, UltraDataColumn48, UltraDataColumn49, UltraDataColumn50})
        UltraDataColumn51.DataType = GetType(System.Guid)
        UltraDataColumn56.DataType = GetType(Integer)
        UltraDataColumn57.DataType = GetType(Integer)
        UltraDataColumn58.DataType = GetType(Integer)
        UltraDataColumn59.DataType = GetType(Integer)
        UltraDataColumn60.DataType = GetType(Integer)
        UltraDataColumn61.DataType = GetType(Integer)
        UltraDataColumn62.DataType = GetType(Boolean)
        UltraDataBand5.Columns.AddRange(New Object() {UltraDataColumn51, UltraDataColumn52, UltraDataColumn53, UltraDataColumn54, UltraDataColumn55, UltraDataColumn56, UltraDataColumn57, UltraDataColumn58, UltraDataColumn59, UltraDataColumn60, UltraDataColumn61, UltraDataColumn62, UltraDataColumn63, UltraDataColumn64, UltraDataColumn65})
        UltraDataBand6.Columns.AddRange(New Object() {UltraDataColumn66, UltraDataColumn67})
        Me.dsGrid.Band.ChildBands.AddRange(New Object() {UltraDataBand1, UltraDataBand5, UltraDataBand6})
        UltraDataColumn71.DataType = GetType(System.Guid)
        UltraDataColumn92.DataType = GetType(Boolean)
        UltraDataColumn94.DataType = GetType(Boolean)
        UltraDataColumn100.DataType = GetType(System.Guid)
        UltraDataColumn106.DataType = GetType(Boolean)
        Me.dsGrid.Band.Columns.AddRange(New Object() {UltraDataColumn68, UltraDataColumn69, UltraDataColumn70, UltraDataColumn71, UltraDataColumn72, UltraDataColumn73, UltraDataColumn74, UltraDataColumn75, UltraDataColumn76, UltraDataColumn77, UltraDataColumn78, UltraDataColumn79, UltraDataColumn80, UltraDataColumn81, UltraDataColumn82, UltraDataColumn83, UltraDataColumn84, UltraDataColumn85, UltraDataColumn86, UltraDataColumn87, UltraDataColumn88, UltraDataColumn89, UltraDataColumn90, UltraDataColumn91, UltraDataColumn92, UltraDataColumn93, UltraDataColumn94, UltraDataColumn95, UltraDataColumn96, UltraDataColumn97, UltraDataColumn98, UltraDataColumn99, UltraDataColumn100, UltraDataColumn101, UltraDataColumn102, UltraDataColumn103, UltraDataColumn104, UltraDataColumn105, UltraDataColumn106, UltraDataColumn107, UltraDataColumn108})
        Me.dsGrid.Band.Key = "main"
        '
        'UltraPanel1
        '
        Appearance26.BackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(255, Byte), Integer))
        resources.ApplyResources(Appearance26.FontData, "Appearance26.FontData")
        resources.ApplyResources(Appearance26, "Appearance26")
        Appearance26.ForceApplyResources = "FontData|"
        Me.UltraPanel1.Appearance = Appearance26
        '
        'UltraPanel1.ClientArea
        '
        Me.UltraPanel1.ClientArea.Controls.Add(Me.btnSearch)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.btnEmpSearch)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.txtEmpName)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.UltraLabel2)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.pb)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.cbxCheckOut)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.UltraLabel8)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.dtpDate2)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.UltraLabel6)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.dtpDate)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.UltraLabel7)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.cbxStatus)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.UltraLabel1)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.btnCustSearch)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.txtCustName)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.UltraLabel3)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.txtOrderNum)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.UltraLabel4)
        resources.ApplyResources(Me.UltraPanel1, "UltraPanel1")
        Me.UltraPanel1.Name = "UltraPanel1"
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
        'btnEmpSearch
        '
        resources.ApplyResources(Me.btnEmpSearch, "btnEmpSearch")
        Me.btnEmpSearch.Name = "btnEmpSearch"
        '
        'txtEmpName
        '
        resources.ApplyResources(Me.txtEmpName, "txtEmpName")
        Me.txtEmpName.Name = "txtEmpName"
        '
        'UltraLabel2
        '
        resources.ApplyResources(Appearance98, "Appearance98")
        resources.ApplyResources(Appearance98.FontData, "Appearance98.FontData")
        Appearance98.ForceApplyResources = "FontData|"
        Me.UltraLabel2.Appearance = Appearance98
        resources.ApplyResources(Me.UltraLabel2, "UltraLabel2")
        Me.UltraLabel2.Name = "UltraLabel2"
        '
        'pb
        '
        resources.ApplyResources(Me.pb, "pb")
        Me.pb.Name = "pb"
        '
        'cbxCheckOut
        '
        resources.ApplyResources(Me.cbxCheckOut, "cbxCheckOut")
        Me.cbxCheckOut.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        ValueListItem1.DataValue = "A"
        resources.ApplyResources(ValueListItem1, "ValueListItem1")
        ValueListItem1.ForceApplyResources = ""
        ValueListItem2.DataValue = "Y"
        resources.ApplyResources(ValueListItem2, "ValueListItem2")
        ValueListItem2.ForceApplyResources = ""
        ValueListItem3.DataValue = "N"
        resources.ApplyResources(ValueListItem3, "ValueListItem3")
        ValueListItem3.ForceApplyResources = ""
        Me.cbxCheckOut.Items.AddRange(New Infragistics.Win.ValueListItem() {ValueListItem1, ValueListItem2, ValueListItem3})
        Me.cbxCheckOut.Name = "cbxCheckOut"
        '
        'UltraLabel8
        '
        resources.ApplyResources(Appearance65, "Appearance65")
        resources.ApplyResources(Appearance65.FontData, "Appearance65.FontData")
        Appearance65.ForceApplyResources = "FontData|"
        Me.UltraLabel8.Appearance = Appearance65
        resources.ApplyResources(Me.UltraLabel8, "UltraLabel8")
        Me.UltraLabel8.Name = "UltraLabel8"
        '
        'dtpDate2
        '
        resources.ApplyResources(Me.dtpDate2, "dtpDate2")
        Me.dtpDate2.DateTime = New Date(2010, 11, 14, 11, 48, 19, 0)
        Me.dtpDate2.DisplayStyle = Infragistics.Win.EmbeddableElementDisplayStyle.Office2007
        Me.dtpDate2.FormatProvider = New System.Globalization.CultureInfo("en-US")
        Me.dtpDate2.FormatString = ""
        Me.dtpDate2.MaskInput = "{LOC}yyyy/mm/dd"
        Me.dtpDate2.Name = "dtpDate2"
        Me.dtpDate2.Value = New Date(2010, 11, 14, 11, 48, 19, 0)
        '
        'UltraLabel6
        '
        resources.ApplyResources(Appearance2, "Appearance2")
        resources.ApplyResources(Appearance2.FontData, "Appearance2.FontData")
        Appearance2.ForceApplyResources = "FontData|"
        Me.UltraLabel6.Appearance = Appearance2
        resources.ApplyResources(Me.UltraLabel6, "UltraLabel6")
        Me.UltraLabel6.Name = "UltraLabel6"
        '
        'dtpDate
        '
        resources.ApplyResources(Me.dtpDate, "dtpDate")
        Me.dtpDate.DateTime = New Date(2010, 11, 14, 11, 48, 19, 0)
        Me.dtpDate.DisplayStyle = Infragistics.Win.EmbeddableElementDisplayStyle.Office2007
        Me.dtpDate.FormatProvider = New System.Globalization.CultureInfo("en-US")
        Me.dtpDate.FormatString = ""
        Me.dtpDate.MaskInput = "{LOC}yyyy/mm/dd"
        Me.dtpDate.Name = "dtpDate"
        Me.dtpDate.Value = New Date(2010, 11, 14, 11, 48, 19, 0)
        '
        'UltraLabel7
        '
        resources.ApplyResources(Appearance827, "Appearance827")
        resources.ApplyResources(Appearance827.FontData, "Appearance827.FontData")
        Appearance827.ForceApplyResources = "FontData|"
        Me.UltraLabel7.Appearance = Appearance827
        resources.ApplyResources(Me.UltraLabel7, "UltraLabel7")
        Me.UltraLabel7.Name = "UltraLabel7"
        '
        'cbxStatus
        '
        resources.ApplyResources(Me.cbxStatus, "cbxStatus")
        Me.cbxStatus.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        ValueListItem4.DataValue = "A"
        resources.ApplyResources(ValueListItem4, "ValueListItem4")
        ValueListItem4.ForceApplyResources = ""
        ValueListItem5.DataValue = "U"
        resources.ApplyResources(ValueListItem5, "ValueListItem5")
        ValueListItem5.ForceApplyResources = ""
        ValueListItem6.DataValue = "C"
        resources.ApplyResources(ValueListItem6, "ValueListItem6")
        ValueListItem6.ForceApplyResources = ""
        Me.cbxStatus.Items.AddRange(New Infragistics.Win.ValueListItem() {ValueListItem4, ValueListItem5, ValueListItem6})
        Me.cbxStatus.Name = "cbxStatus"
        '
        'UltraLabel1
        '
        resources.ApplyResources(Appearance28, "Appearance28")
        resources.ApplyResources(Appearance28.FontData, "Appearance28.FontData")
        Appearance28.ForceApplyResources = "FontData|"
        Me.UltraLabel1.Appearance = Appearance28
        resources.ApplyResources(Me.UltraLabel1, "UltraLabel1")
        Me.UltraLabel1.Name = "UltraLabel1"
        '
        'btnCustSearch
        '
        resources.ApplyResources(Me.btnCustSearch, "btnCustSearch")
        Me.btnCustSearch.Name = "btnCustSearch"
        '
        'txtCustName
        '
        resources.ApplyResources(Me.txtCustName, "txtCustName")
        Me.txtCustName.Name = "txtCustName"
        '
        'UltraLabel3
        '
        resources.ApplyResources(Appearance131, "Appearance131")
        resources.ApplyResources(Appearance131.FontData, "Appearance131.FontData")
        Appearance131.ForceApplyResources = "FontData|"
        Me.UltraLabel3.Appearance = Appearance131
        resources.ApplyResources(Me.UltraLabel3, "UltraLabel3")
        Me.UltraLabel3.Name = "UltraLabel3"
        '
        'txtOrderNum
        '
        resources.ApplyResources(Me.txtOrderNum, "txtOrderNum")
        Me.txtOrderNum.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtOrderNum.Name = "txtOrderNum"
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
        'btnClose
        '
        Me.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel
        resources.ApplyResources(Me.btnClose, "btnClose")
        Me.btnClose.Name = "btnClose"
        Me.btnClose.UseVisualStyleBackColor = True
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
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1, ButtonTool3, ButtonTool4, ButtonTool5, ButtonTool9})
        resources.ApplyResources(UltraToolbar1, "UltraToolbar1")
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
        resources.ApplyResources(Appearance42.FontData, "Appearance42.FontData")
        Appearance42.Image = Global.Clinic13.My.Resources.Resources.PurpleSquare
        resources.ApplyResources(Appearance42, "Appearance42")
        Appearance42.ForceApplyResources = "FontData|"
        ButtonTool2.SharedPropsInternal.AppearancesSmall.Appearance = Appearance42
        resources.ApplyResources(ButtonTool2.SharedPropsInternal, "ButtonTool2.SharedPropsInternal")
        ButtonTool2.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool2.ForceApplyResources = "SharedPropsInternal"
        Appearance43.Image = CType(resources.GetObject("Appearance43.Image"), Object)
        resources.ApplyResources(Appearance43.FontData, "Appearance43.FontData")
        resources.ApplyResources(Appearance43, "Appearance43")
        Appearance43.ForceApplyResources = "FontData|"
        ButtonTool6.SharedPropsInternal.AppearancesSmall.Appearance = Appearance43
        resources.ApplyResources(ButtonTool6.SharedPropsInternal, "ButtonTool6.SharedPropsInternal")
        ButtonTool6.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool6.ForceApplyResources = "SharedPropsInternal"
        Appearance44.Image = CType(resources.GetObject("Appearance44.Image"), Object)
        resources.ApplyResources(Appearance44.FontData, "Appearance44.FontData")
        resources.ApplyResources(Appearance44, "Appearance44")
        Appearance44.ForceApplyResources = "FontData|"
        ButtonTool7.SharedPropsInternal.AppearancesSmall.Appearance = Appearance44
        resources.ApplyResources(ButtonTool7.SharedPropsInternal, "ButtonTool7.SharedPropsInternal")
        ButtonTool7.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool7.ForceApplyResources = "SharedPropsInternal"
        Appearance45.Image = Global.Clinic13.My.Resources.Resources.one_cell_left
        resources.ApplyResources(Appearance45.FontData, "Appearance45.FontData")
        resources.ApplyResources(Appearance45, "Appearance45")
        Appearance45.ForceApplyResources = "FontData|"
        ButtonTool8.SharedPropsInternal.AppearancesSmall.Appearance = Appearance45
        resources.ApplyResources(ButtonTool8.SharedPropsInternal, "ButtonTool8.SharedPropsInternal")
        ButtonTool8.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool8.ForceApplyResources = "SharedPropsInternal"
        resources.ApplyResources(ButtonTool10.SharedPropsInternal, "ButtonTool10.SharedPropsInternal")
        ButtonTool10.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.TextOnlyAlways
        ButtonTool10.ForceApplyResources = "SharedPropsInternal"
        Appearance80.Image = Global.Clinic13.My.Resources.Resources.Accountant_Edit
        resources.ApplyResources(Appearance80.FontData, "Appearance80.FontData")
        resources.ApplyResources(Appearance80, "Appearance80")
        Appearance80.ForceApplyResources = "FontData|"
        ButtonTool11.SharedPropsInternal.AppearancesSmall.Appearance = Appearance80
        resources.ApplyResources(ButtonTool11.SharedPropsInternal, "ButtonTool11.SharedPropsInternal")
        ButtonTool11.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool11.ForceApplyResources = "SharedPropsInternal"
        resources.ApplyResources(ButtonTool12.SharedPropsInternal, "ButtonTool12.SharedPropsInternal")
        ButtonTool12.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.TextOnlyAlways
        ButtonTool12.SharedPropsInternal.Enabled = False
        ButtonTool12.ForceApplyResources = "SharedPropsInternal"
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool2, ButtonTool6, ButtonTool7, ButtonTool8, ButtonTool10, ButtonTool11, ButtonTool12})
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
        'bwLoad
        '
        '
        'FrmAppointmentConfirm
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
        Me.Name = "FrmAppointmentConfirm"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.FrmAppointmentSearch_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.FrmAppointmentSearch_Fill_Panel.ResumeLayout(False)
        CType(Me.grdResult, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraCalcManager1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsGrid, System.ComponentModel.ISupportInitialize).EndInit()
        Me.UltraPanel1.ClientArea.ResumeLayout(False)
        Me.UltraPanel1.ResumeLayout(False)
        CType(Me.txtEmpName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cbxCheckOut, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtpDate2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtpDate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cbxStatus, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCustName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtOrderNum, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents FrmAppointmentSearch_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents _FrmAppointmentSearch_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _FrmAppointmentSearch_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _FrmAppointmentSearch_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _FrmAppointmentSearch_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents ImageList1 As System.Windows.Forms.ImageList
    Friend WithEvents grdResult As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents dsGrid As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents UltraCalcManager1 As Infragistics.Win.UltraWinCalcManager.UltraCalcManager
    Friend WithEvents btnSearch As Infragistics.Win.Misc.UltraButton
    Friend WithEvents UltraPanel1 As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents btnCustSearch As Infragistics.Win.Misc.UltraButton
    Friend WithEvents txtCustName As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel3 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents btnEmpSearch As Infragistics.Win.Misc.UltraButton
    Friend WithEvents txtEmpName As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents pb As ucProgressBar
    Friend WithEvents bwLoad As System.ComponentModel.BackgroundWorker
    Friend WithEvents cbxStatus As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtOrderNum As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel4 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents dtpDate2 As Infragistics.Win.UltraWinEditors.UltraDateTimeEditor
    Friend WithEvents UltraLabel6 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents dtpDate As Infragistics.Win.UltraWinEditors.UltraDateTimeEditor
    Friend WithEvents UltraLabel7 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel8 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents cbxCheckOut As Infragistics.Win.UltraWinEditors.UltraComboEditor
End Class
