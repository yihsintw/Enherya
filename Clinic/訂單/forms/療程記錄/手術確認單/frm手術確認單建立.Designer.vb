<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frm手術確認單建立
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm手術確認單建立))
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_checked")
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_name")
        Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_spec")
        Dim UltraDataColumn4 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_unit")
        Dim UltraDataColumn5 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_no")
        Dim UltraDataColumn6 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("qty")
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("UltraToolbar1")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("關閉")
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("關閉")
        Dim Appearance195 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool4 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("確認選取項目")
        Dim Appearance196 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance192 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance193 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance194 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance234 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance127 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance128 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance91 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance236 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataBand5 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("citems")
        Dim UltraDataColumn96 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn97 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("parent_ckey")
        Dim UltraDataColumn98 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ord_pkey")
        Dim UltraDataColumn99 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("heal_detail_no")
        Dim UltraDataColumn100 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("detail_name")
        Dim UltraDataColumn101 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("qty")
        Dim UltraDataColumn102 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_count")
        Dim UltraDataColumn103 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_name")
        Dim UltraDataColumn104 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_date")
        Dim UltraDataColumn105 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("therapy_status")
        Dim UltraDataColumn106 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_method")
        Dim UltraDataColumn107 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("defined_price")
        Dim UltraDataColumn108 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_price")
        Dim UltraDataColumn109 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("discount")
        Dim UltraDataColumn110 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("base_price")
        Dim UltraDataColumn111 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("shared_payment")
        Dim UltraDataBand6 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("event")
        Dim UltraDataColumn112 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_type")
        Dim UltraDataColumn113 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("item_no")
        Dim UltraDataColumn114 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("item_name")
        Dim UltraDataColumn115 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("qty")
        Dim UltraDataColumn116 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("unit")
        Dim UltraDataColumn117 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("event_sale_price")
        Dim UltraDataColumn118 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("shared_payment")
        Dim UltraDataColumn119 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn120 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ord_pkey")
        Dim UltraDataColumn121 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("heal_detail_no")
        Dim UltraDataColumn122 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("method_code")
        Dim UltraDataColumn123 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("qty")
        Dim UltraDataColumn124 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_count")
        Dim UltraDataColumn125 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_price")
        Dim UltraDataColumn126 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("discount")
        Dim UltraDataColumn127 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_id")
        Dim UltraDataColumn128 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_date")
        Dim UltraDataColumn129 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("detail_name")
        Dim UltraDataColumn130 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_method")
        Dim UltraDataColumn131 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("master_name")
        Dim UltraDataColumn132 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("item_name")
        Dim UltraDataColumn133 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sys_sale_method")
        Dim UltraDataColumn134 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ord010")
        Dim UltraDataColumn135 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("RecordState")
        Dim UltraDataColumn136 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("additional_items")
        Dim UltraDataColumn137 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_type")
        Dim UltraDataColumn138 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("photo_track")
        Dim UltraDataColumn139 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("defined_price")
        Dim UltraDataColumn140 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("base_price")
        Dim UltraDataColumn141 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("shared_payment")
        Dim UltraDataColumn142 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("unit")
        Dim UltraDataBand1 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("ord010_items")
        Dim UltraDataBand2 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("citems")
        Dim UltraDataColumn9 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn10 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("parent_ckey")
        Dim UltraDataColumn11 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ord_pkey")
        Dim UltraDataColumn12 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("heal_detail_no")
        Dim UltraDataColumn13 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("detail_name")
        Dim UltraDataColumn14 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("method_code")
        Dim UltraDataColumn15 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("total_use_qty")
        Dim UltraDataColumn16 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_count")
        Dim UltraDataColumn17 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("original_sale_price")
        Dim UltraDataColumn18 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("original_discount")
        Dim UltraDataColumn19 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_method")
        Dim UltraDataColumn20 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("therapy_count")
        Dim UltraDataColumn21 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("log_type")
        Dim UltraDataColumn22 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("laser_count")
        Dim UltraDataColumn23 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("niddle_count")
        Dim UltraDataColumn24 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("micro_count")
        Dim UltraDataColumn25 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("operate_count")
        Dim UltraDataColumn26 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("count_balance")
        Dim UltraDataColumn27 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("therapy_status")
        Dim UltraDataColumn28 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("line_item")
        Dim UltraDataColumn29 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("parent_line_item")
        Dim UltraDataColumn30 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn31 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ord_pkey")
        Dim UltraDataColumn32 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("heal_detail_no")
        Dim UltraDataColumn33 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("method_code")
        Dim UltraDataColumn34 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("total_use_qty")
        Dim UltraDataColumn35 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("unit")
        Dim UltraDataColumn36 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_price")
        Dim UltraDataColumn37 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("discount")
        Dim UltraDataColumn38 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_id")
        Dim UltraDataColumn39 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_date")
        Dim UltraDataColumn40 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("additional_items")
        Dim UltraDataColumn41 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("master_name")
        Dim UltraDataColumn42 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("item_name")
        Dim UltraDataColumn43 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_method")
        Dim UltraDataColumn44 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("detail_name")
        Dim UltraDataColumn45 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("laser_count")
        Dim UltraDataColumn46 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("niddle_count")
        Dim UltraDataColumn47 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("nursing_count")
        Dim UltraDataColumn48 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("micro_count")
        Dim UltraDataColumn49 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("disfat_count")
        Dim UltraDataColumn50 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("operate_count")
        Dim UltraDataColumn51 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_closed")
        Dim UltraDataColumn52 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("log_type")
        Dim UltraDataColumn53 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("therapy_status")
        Dim UltraDataColumn54 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("therapy_status_descr")
        Dim UltraDataColumn55 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("update_date")
        Dim UltraDataColumn56 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("record_id")
        Dim UltraDataColumn57 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("use_unit")
        Dim UltraDataColumn58 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("used_qty")
        Dim UltraDataColumn59 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("record_status")
        Dim UltraDataColumn60 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("shared_payment")
        Dim UltraDataColumn61 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_type")
        Dim UltraDataColumn62 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("available_use_qty")
        Dim UltraDataBand3 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("ord020_items")
        Dim UltraDataColumn63 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn64 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("orderP_num")
        Dim UltraDataColumn65 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_no")
        Dim UltraDataColumn66 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_name")
        Dim UltraDataColumn67 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_spec")
        Dim UltraDataColumn68 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_unit")
        Dim UltraDataColumn69 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("qty")
        Dim UltraDataColumn70 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("unit_price")
        Dim UltraDataColumn71 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("shared_payment")
        Dim UltraDataBand4 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("payments")
        Dim UltraDataColumn72 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payment_type")
        Dim UltraDataColumn73 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("amount")
        Dim UltraDataColumn74 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_user")
        Dim UltraDataColumn75 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payment_date")
        Dim UltraDataColumn76 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn77 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn78 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_id")
        Dim UltraDataColumn79 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("photoshot_compare")
        Dim UltraDataColumn80 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("phone_afterservice")
        Dim UltraDataColumn81 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_price")
        Dim UltraDataColumn82 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_paidoff")
        Dim UltraDataColumn83 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_closed")
        Dim UltraDataColumn84 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn85 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_name")
        Dim UltraDataColumn86 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_date")
        Dim UltraDataColumn87 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("balance")
        Dim UltraDataColumn88 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("item_count")
        Dim UltraDataColumn89 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_force_closed")
        Dim UltraDataColumn90 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("log_types")
        Dim UltraDataColumn91 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payment")
        Dim UltraDataColumn92 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pay_date")
        Dim UltraDataColumn93 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("record_status")
        Dim UltraDataColumn94 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("therapy_status")
        Dim UltraDataColumn95 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("shared_payment")
        Dim Appearance99 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand3 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("ord010", -1)
        Dim UltraGridColumn3 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pkey")
        Dim UltraGridColumn4 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
        Dim UltraGridColumn5 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_id")
        Dim UltraGridColumn6 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("photoshot_compare")
        Dim UltraGridColumn7 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("phone_afterservice")
        Dim UltraGridColumn8 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_price")
        Dim Appearance18 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance19 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn9 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_paidoff")
        Dim UltraGridColumn10 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_closed")
        Dim Appearance20 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance21 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn11 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name")
        Dim UltraGridColumn12 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_name")
        Dim UltraGridColumn13 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_date")
        Dim UltraGridColumn14 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("balance")
        Dim Appearance22 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance23 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn15 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("item_count")
        Dim Appearance24 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance25 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn16 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_force_closed")
        Dim UltraGridColumn17 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("log_types")
        Dim UltraGridColumn18 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payment")
        Dim Appearance26 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance27 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn19 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pay_date")
        Dim UltraGridColumn20 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("record_status")
        Dim UltraGridColumn21 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("therapy_status")
        Dim UltraGridColumn22 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("shared_payment")
        Dim Appearance28 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance29 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn23 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ord010_items")
        Dim UltraGridColumn24 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ord020_items")
        Dim UltraGridColumn25 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payments")
        Dim UltraGridColumn26 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("btnStatus", 0)
        Dim Appearance30 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance31 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance32 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance33 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand4 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("ord010_items", 0)
        Dim UltraGridColumn27 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("line_item")
        Dim Appearance34 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance35 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn28 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("parent_line_item")
        Dim Appearance36 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance37 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn29 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pkey")
        Dim UltraGridColumn30 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ord_pkey")
        Dim UltraGridColumn31 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("heal_detail_no")
        Dim UltraGridColumn32 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("method_code")
        Dim UltraGridColumn33 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("total_use_qty")
        Dim Appearance38 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance39 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn34 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("unit")
        Dim Appearance41 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance42 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn35 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_price")
        Dim Appearance43 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance52 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn36 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("discount")
        Dim Appearance53 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn37 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_id")
        Dim UltraGridColumn38 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_date")
        Dim UltraGridColumn39 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("additional_items")
        Dim UltraGridColumn40 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("master_name")
        Dim UltraGridColumn41 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("item_name")
        Dim UltraGridColumn42 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_method")
        Dim UltraGridColumn43 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("detail_name")
        Dim UltraGridColumn44 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("laser_count")
        Dim Appearance54 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance55 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance56 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn45 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("niddle_count")
        Dim Appearance57 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance58 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance59 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn46 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("nursing_count")
        Dim Appearance60 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance61 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance62 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn47 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("micro_count")
        Dim Appearance63 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance64 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance65 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn48 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("disfat_count")
        Dim Appearance66 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance67 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance68 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn49 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("operate_count")
        Dim Appearance69 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance70 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance71 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn50 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_closed")
        Dim UltraGridColumn51 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("log_type")
        Dim UltraGridColumn52 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("therapy_status")
        Dim UltraGridColumn53 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("therapy_status_descr")
        Dim UltraGridColumn54 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("update_date")
        Dim UltraGridColumn55 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("record_id")
        Dim UltraGridColumn56 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("use_unit")
        Dim UltraGridColumn57 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("used_qty")
        Dim Appearance72 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance73 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn58 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("record_status")
        Dim Appearance75 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn59 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("shared_payment")
        Dim Appearance76 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance77 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn60 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_type")
        Dim UltraGridColumn61 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("available_use_qty")
        Dim Appearance78 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance79 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn62 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("citems")
        Dim UltraGridColumn63 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("lblBalance", 0)
        Dim Appearance80 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance81 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn64 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("btnPhoto", 1)
        Dim Appearance82 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance83 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn65 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("record", 2)
        Dim Appearance84 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance85 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn66 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("EditCombo", 3)
        Dim Appearance86 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn67 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("chk_select", 4)
        Dim Appearance87 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance88 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand5 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("citems", 1)
        Dim UltraGridColumn68 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pkey")
        Dim UltraGridColumn69 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("parent_ckey")
        Dim UltraGridColumn70 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ord_pkey")
        Dim UltraGridColumn71 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("heal_detail_no")
        Dim UltraGridColumn72 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("detail_name")
        Dim UltraGridColumn73 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("method_code")
        Dim UltraGridColumn74 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("total_use_qty")
        Dim UltraGridColumn75 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_count")
        Dim Appearance89 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance90 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn76 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("original_sale_price")
        Dim UltraGridColumn77 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("original_discount")
        Dim UltraGridColumn78 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_method")
        Dim UltraGridColumn79 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("therapy_count")
        Dim UltraGridColumn80 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("log_type")
        Dim UltraGridColumn81 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("laser_count")
        Dim Appearance92 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance93 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn82 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("niddle_count")
        Dim Appearance94 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance95 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn83 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("micro_count")
        Dim Appearance96 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance97 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn84 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("operate_count")
        Dim Appearance98 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance202 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn85 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("count_balance")
        Dim Appearance203 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance204 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance205 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn86 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("therapy_status")
        Dim Appearance206 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand6 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("ord020_items", 0)
        Dim UltraGridColumn87 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pkey")
        Dim UltraGridColumn88 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("orderP_num")
        Dim UltraGridColumn89 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod_no")
        Dim UltraGridColumn90 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod_name")
        Dim UltraGridColumn91 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod_spec")
        Dim UltraGridColumn92 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod_unit")
        Dim UltraGridColumn93 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("qty")
        Dim UltraGridColumn94 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("unit_price")
        Dim UltraGridColumn95 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("shared_payment")
        Dim Appearance207 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance208 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand7 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("payments", 0)
        Dim UltraGridColumn96 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payment_type")
        Dim UltraGridColumn97 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("amount")
        Dim Appearance209 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance210 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn98 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_user")
        Dim UltraGridColumn99 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payment_date")
        Dim Appearance146 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance147 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance148 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance149 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance150 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance151 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance152 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance153 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance154 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance155 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance156 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn8 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("doctor_name")
        Dim UltraDataColumn7 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("emp_name")
        Dim UltraDataColumn143 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("emp_name")
        Dim UltraDataColumn144 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("emp_name")
        Dim UltraDataColumn145 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cost")
        Dim Appearance74 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
        Dim UltraGridColumn1 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("emp_name")
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance48 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance49 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance50 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance51 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance40 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand2 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
        Dim UltraGridColumn2 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("doctor_name")
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance44 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance45 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance46 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance47 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance10 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance100 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.lblPositionList = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.dsProdRecord = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.bwLoad = New System.ComponentModel.BackgroundWorker()
        Me._frm新增療程組合_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me._frm新增療程組合_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frm新增療程組合_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frm新增療程組合_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.btnFind = New Infragistics.Win.Misc.UltraButton()
        Me.txtOrderNum = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.UltraLabel23 = New Infragistics.Win.Misc.UltraLabel()
        Me.lblEmpName = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel()
        Me.lblCustName = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel4 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel22 = New Infragistics.Win.Misc.UltraLabel()
        Me.lblOrderDate = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.dsHealItems = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.bwLoadOrder = New System.ComponentModel.BackgroundWorker()
        Me.dsRecords = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.grdResult = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.bwLoadingSubItems = New System.ComponentModel.BackgroundWorker()
        Me.dsDoctor = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.dsNurse = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.dsPractitioner = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.dsAnesthetist = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.pnlExecuteStaff = New System.Windows.Forms.Panel()
        Me.pnlNurse = New System.Windows.Forms.Panel()
        Me.grdNurse = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.Panel11 = New System.Windows.Forms.Panel()
        Me.TableLayoutPanel3 = New System.Windows.Forms.TableLayoutPanel()
        Me.btnRemoveNurse = New Infragistics.Win.Misc.UltraButton()
        Me.btnAddNurse = New Infragistics.Win.Misc.UltraButton()
        Me.pnlDoctor = New System.Windows.Forms.Panel()
        Me.grdDoctor = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.Panel10 = New System.Windows.Forms.Panel()
        Me.TableLayoutPanel2 = New System.Windows.Forms.TableLayoutPanel()
        Me.btnRemoveDoctor = New Infragistics.Win.Misc.UltraButton()
        Me.btnAddDoctor = New Infragistics.Win.Misc.UltraButton()
        Me.btnGenOpConfirm = New Infragistics.Win.Misc.UltraButton()
        Me.bwGenOpConfirmSheet = New System.ComponentModel.BackgroundWorker()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.dtpSurgicalDate = New Infragistics.Win.UltraWinEditors.UltraDateTimeEditor()
        Me.UltraLabel5 = New Infragistics.Win.Misc.UltraLabel()
        Me.lblApplicant = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel6 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel1.SuspendLayout()
        CType(Me.dsProdRecord, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        CType(Me.txtOrderNum, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel3.SuspendLayout()
        CType(Me.lblOrderDate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsHealItems, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsRecords, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.grdResult, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsDoctor, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsNurse, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsPractitioner, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsAnesthetist, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlExecuteStaff.SuspendLayout()
        Me.pnlNurse.SuspendLayout()
        CType(Me.grdNurse, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel11.SuspendLayout()
        Me.TableLayoutPanel3.SuspendLayout()
        Me.pnlDoctor.SuspendLayout()
        CType(Me.grdDoctor, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel10.SuspendLayout()
        Me.TableLayoutPanel2.SuspendLayout()
        Me.Panel4.SuspendLayout()
        CType(Me.dtpSurgicalDate, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.Black
        Me.Panel1.Controls.Add(Me.lblPositionList)
        Me.Panel1.Controls.Add(Me.UltraLabel1)
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Name = "Panel1"
        '
        'lblPositionList
        '
        resources.ApplyResources(Appearance1, "Appearance1")
        resources.ApplyResources(Appearance1.FontData, "Appearance1.FontData")
        Appearance1.ForceApplyResources = "FontData|"
        Me.lblPositionList.Appearance = Appearance1
        resources.ApplyResources(Me.lblPositionList, "lblPositionList")
        Me.lblPositionList.Name = "lblPositionList"
        '
        'UltraLabel1
        '
        resources.ApplyResources(Appearance2.FontData, "Appearance2.FontData")
        Appearance2.ForeColor = System.Drawing.Color.White
        resources.ApplyResources(Appearance2, "Appearance2")
        Appearance2.ForceApplyResources = "FontData|"
        Me.UltraLabel1.Appearance = Appearance2
        resources.ApplyResources(Me.UltraLabel1, "UltraLabel1")
        Me.UltraLabel1.Name = "UltraLabel1"
        '
        'dsProdRecord
        '
        UltraDataColumn1.DataType = GetType(Boolean)
        UltraDataColumn6.DataType = GetType(Integer)
        Me.dsProdRecord.Band.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3, UltraDataColumn4, UltraDataColumn5, UltraDataColumn6})
        '
        'bwLoad
        '
        '
        '_frm新增療程組合_Toolbars_Dock_Area_Top
        '
        Me._frm新增療程組合_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm新增療程組合_Toolbars_Dock_Area_Top.BackColor = System.Drawing.SystemColors.Control
        Me._frm新增療程組合_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._frm新增療程組合_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frm新增療程組合_Toolbars_Dock_Area_Top, "_frm新增療程組合_Toolbars_Dock_Area_Top")
        Me._frm新增療程組合_Toolbars_Dock_Area_Top.Name = "_frm新增療程組合_Toolbars_Dock_Area_Top"
        Me._frm新增療程組合_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'UltraToolbarsManager1
        '
        resources.ApplyResources(Appearance11.FontData, "Appearance11.FontData")
        resources.ApplyResources(Appearance11, "Appearance11")
        Appearance11.ForceApplyResources = "FontData|"
        Me.UltraToolbarsManager1.Appearance = Appearance11
        Me.UltraToolbarsManager1.DesignerFlags = 1
        Me.UltraToolbarsManager1.DockWithinContainer = Me
        Me.UltraToolbarsManager1.DockWithinContainerBaseType = GetType(System.Windows.Forms.Form)
        Me.UltraToolbarsManager1.ShowFullMenusDelay = 500
        UltraToolbar1.DockedColumn = 0
        UltraToolbar1.DockedRow = 0
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1})
        resources.ApplyResources(UltraToolbar1, "UltraToolbar1")
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
        Appearance195.Image = Global.Clinic13.My.Resources.Resources.ExitForm
        resources.ApplyResources(Appearance195.FontData, "Appearance195.FontData")
        resources.ApplyResources(Appearance195, "Appearance195")
        Appearance195.ForceApplyResources = "FontData|"
        ButtonTool2.SharedPropsInternal.AppearancesSmall.Appearance = Appearance195
        resources.ApplyResources(ButtonTool2.SharedPropsInternal, "ButtonTool2.SharedPropsInternal")
        ButtonTool2.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool2.ForceApplyResources = "SharedPropsInternal"
        Appearance196.Image = Global.Clinic13.My.Resources.Resources.handpoint
        resources.ApplyResources(Appearance196.FontData, "Appearance196.FontData")
        resources.ApplyResources(Appearance196, "Appearance196")
        Appearance196.ForceApplyResources = "FontData|"
        ButtonTool4.SharedPropsInternal.AppearancesSmall.Appearance = Appearance196
        resources.ApplyResources(ButtonTool4.SharedPropsInternal, "ButtonTool4.SharedPropsInternal")
        ButtonTool4.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool4.ForceApplyResources = "SharedPropsInternal"
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool2, ButtonTool4})
        '
        '_frm新增療程組合_Toolbars_Dock_Area_Bottom
        '
        Me._frm新增療程組合_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm新增療程組合_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.SystemColors.Control
        Me._frm新增療程組合_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._frm新增療程組合_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frm新增療程組合_Toolbars_Dock_Area_Bottom, "_frm新增療程組合_Toolbars_Dock_Area_Bottom")
        Me._frm新增療程組合_Toolbars_Dock_Area_Bottom.Name = "_frm新增療程組合_Toolbars_Dock_Area_Bottom"
        Me._frm新增療程組合_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frm新增療程組合_Toolbars_Dock_Area_Left
        '
        Me._frm新增療程組合_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm新增療程組合_Toolbars_Dock_Area_Left.BackColor = System.Drawing.SystemColors.Control
        Me._frm新增療程組合_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._frm新增療程組合_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frm新增療程組合_Toolbars_Dock_Area_Left, "_frm新增療程組合_Toolbars_Dock_Area_Left")
        Me._frm新增療程組合_Toolbars_Dock_Area_Left.Name = "_frm新增療程組合_Toolbars_Dock_Area_Left"
        Me._frm新增療程組合_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frm新增療程組合_Toolbars_Dock_Area_Right
        '
        Me._frm新增療程組合_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm新增療程組合_Toolbars_Dock_Area_Right.BackColor = System.Drawing.SystemColors.Control
        Me._frm新增療程組合_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._frm新增療程組合_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frm新增療程組合_Toolbars_Dock_Area_Right, "_frm新增療程組合_Toolbars_Dock_Area_Right")
        Me._frm新增療程組合_Toolbars_Dock_Area_Right.Name = "_frm新增療程組合_Toolbars_Dock_Area_Right"
        Me._frm新增療程組合_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.btnFind)
        Me.Panel2.Controls.Add(Me.txtOrderNum)
        Me.Panel2.Controls.Add(Me.UltraLabel2)
        resources.ApplyResources(Me.Panel2, "Panel2")
        Me.Panel2.Name = "Panel2"
        '
        'btnFind
        '
        Appearance192.BackColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(255, Byte), Integer))
        resources.ApplyResources(Appearance192, "Appearance192")
        resources.ApplyResources(Appearance192.FontData, "Appearance192.FontData")
        Appearance192.ForceApplyResources = "FontData|"
        Me.btnFind.Appearance = Appearance192
        Me.btnFind.ButtonStyle = Infragistics.Win.UIElementButtonStyle.Button
        resources.ApplyResources(Me.btnFind, "btnFind")
        Me.btnFind.Name = "btnFind"
        Me.btnFind.UseOsThemes = Infragistics.Win.DefaultableBoolean.[False]
        '
        'txtOrderNum
        '
        Appearance193.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
        resources.ApplyResources(Appearance193.FontData, "Appearance193.FontData")
        resources.ApplyResources(Appearance193, "Appearance193")
        Appearance193.ForceApplyResources = "FontData|"
        Me.txtOrderNum.Appearance = Appearance193
        Me.txtOrderNum.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
        resources.ApplyResources(Me.txtOrderNum, "txtOrderNum")
        Me.txtOrderNum.Name = "txtOrderNum"
        '
        'UltraLabel2
        '
        resources.ApplyResources(Appearance194, "Appearance194")
        resources.ApplyResources(Appearance194.FontData, "Appearance194.FontData")
        Appearance194.ForceApplyResources = "FontData|"
        Me.UltraLabel2.Appearance = Appearance194
        resources.ApplyResources(Me.UltraLabel2, "UltraLabel2")
        Me.UltraLabel2.Name = "UltraLabel2"
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.UltraLabel23)
        Me.Panel3.Controls.Add(Me.lblEmpName)
        Me.Panel3.Controls.Add(Me.UltraLabel3)
        Me.Panel3.Controls.Add(Me.lblCustName)
        Me.Panel3.Controls.Add(Me.UltraLabel4)
        Me.Panel3.Controls.Add(Me.UltraLabel22)
        Me.Panel3.Controls.Add(Me.lblOrderDate)
        resources.ApplyResources(Me.Panel3, "Panel3")
        Me.Panel3.Name = "Panel3"
        '
        'UltraLabel23
        '
        resources.ApplyResources(Appearance234, "Appearance234")
        resources.ApplyResources(Appearance234.FontData, "Appearance234.FontData")
        Appearance234.ForceApplyResources = "FontData|"
        Me.UltraLabel23.Appearance = Appearance234
        resources.ApplyResources(Me.UltraLabel23, "UltraLabel23")
        Me.UltraLabel23.Name = "UltraLabel23"
        '
        'lblEmpName
        '
        resources.ApplyResources(Appearance127, "Appearance127")
        resources.ApplyResources(Appearance127.FontData, "Appearance127.FontData")
        Appearance127.ForceApplyResources = "FontData|"
        Me.lblEmpName.Appearance = Appearance127
        resources.ApplyResources(Me.lblEmpName, "lblEmpName")
        Me.lblEmpName.Name = "lblEmpName"
        '
        'UltraLabel3
        '
        resources.ApplyResources(Appearance128, "Appearance128")
        resources.ApplyResources(Appearance128.FontData, "Appearance128.FontData")
        Appearance128.ForceApplyResources = "FontData|"
        Me.UltraLabel3.Appearance = Appearance128
        resources.ApplyResources(Me.UltraLabel3, "UltraLabel3")
        Me.UltraLabel3.Name = "UltraLabel3"
        '
        'lblCustName
        '
        resources.ApplyResources(Appearance3, "Appearance3")
        resources.ApplyResources(Appearance3.FontData, "Appearance3.FontData")
        Appearance3.ForceApplyResources = "FontData|"
        Me.lblCustName.Appearance = Appearance3
        resources.ApplyResources(Me.lblCustName, "lblCustName")
        Me.lblCustName.Name = "lblCustName"
        '
        'UltraLabel4
        '
        resources.ApplyResources(Appearance91, "Appearance91")
        resources.ApplyResources(Appearance91.FontData, "Appearance91.FontData")
        Appearance91.ForceApplyResources = "FontData|"
        Me.UltraLabel4.Appearance = Appearance91
        resources.ApplyResources(Me.UltraLabel4, "UltraLabel4")
        Me.UltraLabel4.Name = "UltraLabel4"
        '
        'UltraLabel22
        '
        resources.ApplyResources(Appearance236, "Appearance236")
        resources.ApplyResources(Appearance236.FontData, "Appearance236.FontData")
        Appearance236.ForceApplyResources = "FontData|"
        Me.UltraLabel22.Appearance = Appearance236
        resources.ApplyResources(Me.UltraLabel22, "UltraLabel22")
        Me.UltraLabel22.Name = "UltraLabel22"
        '
        'lblOrderDate
        '
        resources.ApplyResources(Me.lblOrderDate, "lblOrderDate")
        Me.lblOrderDate.Name = "lblOrderDate"
        Me.lblOrderDate.ReadOnly = True
        Me.lblOrderDate.TabStop = False
        '
        'dsHealItems
        '
        UltraDataColumn96.DataType = GetType(System.Guid)
        UltraDataColumn97.DataType = GetType(System.Guid)
        UltraDataColumn98.DataType = GetType(System.Guid)
        UltraDataColumn101.DataType = GetType(Integer)
        UltraDataColumn102.DataType = GetType(Integer)
        UltraDataColumn104.DataType = GetType(Date)
        UltraDataColumn107.DataType = GetType(Integer)
        UltraDataColumn108.DataType = GetType(Integer)
        UltraDataColumn109.DataType = GetType(Integer)
        UltraDataColumn110.DataType = GetType(Integer)
        UltraDataColumn111.DataType = GetType(Integer)
        UltraDataBand5.Columns.AddRange(New Object() {UltraDataColumn96, UltraDataColumn97, UltraDataColumn98, UltraDataColumn99, UltraDataColumn100, UltraDataColumn101, UltraDataColumn102, UltraDataColumn103, UltraDataColumn104, UltraDataColumn105, UltraDataColumn106, UltraDataColumn107, UltraDataColumn108, UltraDataColumn109, UltraDataColumn110, UltraDataColumn111})
        UltraDataColumn115.DataType = GetType(Integer)
        UltraDataColumn117.DataType = GetType(Integer)
        UltraDataColumn118.DataType = GetType(Integer)
        UltraDataBand6.Columns.AddRange(New Object() {UltraDataColumn112, UltraDataColumn113, UltraDataColumn114, UltraDataColumn115, UltraDataColumn116, UltraDataColumn117, UltraDataColumn118})
        Me.dsHealItems.Band.ChildBands.AddRange(New Object() {UltraDataBand5, UltraDataBand6})
        UltraDataColumn119.DataType = GetType(System.Guid)
        UltraDataColumn120.DataType = GetType(System.Guid)
        UltraDataColumn123.DataType = GetType(Integer)
        UltraDataColumn124.DataType = GetType(Integer)
        UltraDataColumn125.DataType = GetType(Double)
        UltraDataColumn126.DataType = GetType(Double)
        UltraDataColumn128.DataType = GetType(Date)
        UltraDataColumn139.DataType = GetType(Integer)
        UltraDataColumn140.DataType = GetType(Integer)
        UltraDataColumn141.DataType = GetType(Integer)
        Me.dsHealItems.Band.Columns.AddRange(New Object() {UltraDataColumn119, UltraDataColumn120, UltraDataColumn121, UltraDataColumn122, UltraDataColumn123, UltraDataColumn124, UltraDataColumn125, UltraDataColumn126, UltraDataColumn127, UltraDataColumn128, UltraDataColumn129, UltraDataColumn130, UltraDataColumn131, UltraDataColumn132, UltraDataColumn133, UltraDataColumn134, UltraDataColumn135, UltraDataColumn136, UltraDataColumn137, UltraDataColumn138, UltraDataColumn139, UltraDataColumn140, UltraDataColumn141, UltraDataColumn142})
        Me.dsHealItems.Band.Key = "healItems"
        '
        'bwLoadOrder
        '
        '
        'dsRecords
        '
        UltraDataColumn9.DataType = GetType(System.Guid)
        UltraDataColumn10.DataType = GetType(System.Guid)
        UltraDataColumn11.DataType = GetType(System.Guid)
        UltraDataColumn15.DataType = GetType(Integer)
        UltraDataColumn16.DataType = GetType(Integer)
        UltraDataColumn17.DataType = GetType(Integer)
        UltraDataColumn18.DataType = GetType(Integer)
        UltraDataColumn20.DataType = GetType(Integer)
        UltraDataBand2.Columns.AddRange(New Object() {UltraDataColumn9, UltraDataColumn10, UltraDataColumn11, UltraDataColumn12, UltraDataColumn13, UltraDataColumn14, UltraDataColumn15, UltraDataColumn16, UltraDataColumn17, UltraDataColumn18, UltraDataColumn19, UltraDataColumn20, UltraDataColumn21, UltraDataColumn22, UltraDataColumn23, UltraDataColumn24, UltraDataColumn25, UltraDataColumn26, UltraDataColumn27})
        UltraDataBand1.ChildBands.AddRange(New Object() {UltraDataBand2})
        UltraDataColumn28.AllowDBNull = Infragistics.Win.DefaultableBoolean.[True]
        UltraDataColumn28.DataType = GetType(Integer)
        UltraDataColumn29.AllowDBNull = Infragistics.Win.DefaultableBoolean.[True]
        UltraDataColumn29.DataType = GetType(Integer)
        UltraDataColumn30.DataType = GetType(System.Guid)
        UltraDataColumn31.DataType = GetType(System.Guid)
        UltraDataColumn36.DataType = GetType(Integer)
        UltraDataColumn37.DataType = GetType(Integer)
        UltraDataColumn51.DataType = GetType(Boolean)
        UltraDataColumn55.DataType = GetType(Date)
        UltraDataColumn56.DataType = GetType(Integer)
        UltraDataColumn60.DataType = GetType(Integer)
        UltraDataBand1.Columns.AddRange(New Object() {UltraDataColumn28, UltraDataColumn29, UltraDataColumn30, UltraDataColumn31, UltraDataColumn32, UltraDataColumn33, UltraDataColumn34, UltraDataColumn35, UltraDataColumn36, UltraDataColumn37, UltraDataColumn38, UltraDataColumn39, UltraDataColumn40, UltraDataColumn41, UltraDataColumn42, UltraDataColumn43, UltraDataColumn44, UltraDataColumn45, UltraDataColumn46, UltraDataColumn47, UltraDataColumn48, UltraDataColumn49, UltraDataColumn50, UltraDataColumn51, UltraDataColumn52, UltraDataColumn53, UltraDataColumn54, UltraDataColumn55, UltraDataColumn56, UltraDataColumn57, UltraDataColumn58, UltraDataColumn59, UltraDataColumn60, UltraDataColumn61, UltraDataColumn62})
        UltraDataColumn63.DataType = GetType(System.Guid)
        UltraDataColumn69.DataType = GetType(Integer)
        UltraDataColumn70.DataType = GetType(Integer)
        UltraDataColumn71.DataType = GetType(Integer)
        UltraDataBand3.Columns.AddRange(New Object() {UltraDataColumn63, UltraDataColumn64, UltraDataColumn65, UltraDataColumn66, UltraDataColumn67, UltraDataColumn68, UltraDataColumn69, UltraDataColumn70, UltraDataColumn71})
        UltraDataColumn73.DataType = GetType(Integer)
        UltraDataColumn75.DataType = GetType(Date)
        UltraDataBand4.Columns.AddRange(New Object() {UltraDataColumn72, UltraDataColumn73, UltraDataColumn74, UltraDataColumn75})
        Me.dsRecords.Band.ChildBands.AddRange(New Object() {UltraDataBand1, UltraDataBand3, UltraDataBand4})
        UltraDataColumn76.DataType = GetType(System.Guid)
        UltraDataColumn79.DataType = GetType(Boolean)
        UltraDataColumn80.DataType = GetType(Boolean)
        UltraDataColumn81.DataType = GetType(Integer)
        UltraDataColumn82.DataType = GetType(Boolean)
        UltraDataColumn83.DataType = GetType(Boolean)
        UltraDataColumn87.DataType = GetType(Integer)
        UltraDataColumn88.DataType = GetType(Integer)
        UltraDataColumn89.DataType = GetType(Boolean)
        UltraDataColumn91.DataType = GetType(Integer)
        UltraDataColumn95.DataType = GetType(Integer)
        Me.dsRecords.Band.Columns.AddRange(New Object() {UltraDataColumn76, UltraDataColumn77, UltraDataColumn78, UltraDataColumn79, UltraDataColumn80, UltraDataColumn81, UltraDataColumn82, UltraDataColumn83, UltraDataColumn84, UltraDataColumn85, UltraDataColumn86, UltraDataColumn87, UltraDataColumn88, UltraDataColumn89, UltraDataColumn90, UltraDataColumn91, UltraDataColumn92, UltraDataColumn93, UltraDataColumn94, UltraDataColumn95})
        Me.dsRecords.Band.Key = "ord010"
        '
        'grdResult
        '
        Me.grdResult.DataSource = Me.dsRecords
        Appearance99.BackColor = System.Drawing.Color.FromArgb(CType(CType(215, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(215, Byte), Integer))
        Appearance99.BorderColor = System.Drawing.SystemColors.InactiveCaption
        resources.ApplyResources(Appearance99.FontData, "Appearance99.FontData")
        resources.ApplyResources(Appearance99, "Appearance99")
        Appearance99.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Appearance = Appearance99
        UltraGridColumn3.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn3.Header.VisiblePosition = 0
        UltraGridColumn3.Hidden = True
        UltraGridColumn3.Width = 73
        UltraGridColumn4.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn4.Header, "UltraGridColumn4.Header")
        UltraGridColumn4.Header.VisiblePosition = 1
        UltraGridColumn4.SortComparisonType = Infragistics.Win.UltraWinGrid.SortComparisonType.CaseInsensitive
        UltraGridColumn4.Width = 97
        UltraGridColumn4.ForceApplyResources = "Header"
        UltraGridColumn5.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn5.Header.VisiblePosition = 3
        UltraGridColumn5.Hidden = True
        UltraGridColumn5.Width = 58
        UltraGridColumn6.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn6.Header, "UltraGridColumn6.Header")
        UltraGridColumn6.Header.VisiblePosition = 7
        UltraGridColumn6.Hidden = True
        UltraGridColumn6.Width = 92
        UltraGridColumn6.ForceApplyResources = "Header"
        UltraGridColumn7.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn7.Header, "UltraGridColumn7.Header")
        UltraGridColumn7.Header.VisiblePosition = 8
        UltraGridColumn7.Hidden = True
        UltraGridColumn7.Width = 126
        UltraGridColumn7.ForceApplyResources = "Header"
        UltraGridColumn8.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance18, "Appearance18")
        Appearance18.ForceApplyResources = ""
        UltraGridColumn8.CellAppearance = Appearance18
        resources.ApplyResources(UltraGridColumn8, "UltraGridColumn8")
        resources.ApplyResources(Appearance19, "Appearance19")
        Appearance19.ForceApplyResources = ""
        UltraGridColumn8.Header.Appearance = Appearance19
        resources.ApplyResources(UltraGridColumn8.Header, "UltraGridColumn8.Header")
        UltraGridColumn8.Header.VisiblePosition = 9
        UltraGridColumn8.ForceApplyResources = "|Header"
        UltraGridColumn9.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn9.Header, "UltraGridColumn9.Header")
        UltraGridColumn9.Header.VisiblePosition = 12
        UltraGridColumn9.Hidden = True
        UltraGridColumn9.Width = 83
        UltraGridColumn9.ForceApplyResources = "Header"
        UltraGridColumn10.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        UltraGridColumn10.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance20, "Appearance20")
        Appearance20.ForceApplyResources = ""
        UltraGridColumn10.CellAppearance = Appearance20
        resources.ApplyResources(Appearance21, "Appearance21")
        Appearance21.ForceApplyResources = ""
        UltraGridColumn10.Header.Appearance = Appearance21
        resources.ApplyResources(UltraGridColumn10.Header, "UltraGridColumn10.Header")
        UltraGridColumn10.Header.VisiblePosition = 15
        UltraGridColumn10.Hidden = True
        UltraGridColumn10.Width = 86
        UltraGridColumn10.ForceApplyResources = "Header"
        UltraGridColumn11.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn11.Header, "UltraGridColumn11.Header")
        UltraGridColumn11.Header.VisiblePosition = 2
        UltraGridColumn11.Width = 87
        UltraGridColumn11.ForceApplyResources = "Header"
        UltraGridColumn12.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn12.Header, "UltraGridColumn12.Header")
        UltraGridColumn12.Header.VisiblePosition = 17
        UltraGridColumn12.Width = 116
        UltraGridColumn12.ForceApplyResources = "Header"
        UltraGridColumn13.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn13.ColSpan = CType(2, Short)
        resources.ApplyResources(UltraGridColumn13, "UltraGridColumn13")
        resources.ApplyResources(UltraGridColumn13.Header, "UltraGridColumn13.Header")
        UltraGridColumn13.Header.VisiblePosition = 4
        UltraGridColumn13.Width = 94
        UltraGridColumn13.ForceApplyResources = "|Header"
        UltraGridColumn14.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance22, "Appearance22")
        Appearance22.ForceApplyResources = ""
        UltraGridColumn14.CellAppearance = Appearance22
        resources.ApplyResources(UltraGridColumn14, "UltraGridColumn14")
        resources.ApplyResources(Appearance23, "Appearance23")
        Appearance23.ForceApplyResources = ""
        UltraGridColumn14.Header.Appearance = Appearance23
        resources.ApplyResources(UltraGridColumn14.Header, "UltraGridColumn14.Header")
        UltraGridColumn14.Header.VisiblePosition = 11
        UltraGridColumn14.Width = 97
        UltraGridColumn14.ForceApplyResources = "|Header"
        UltraGridColumn15.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance24, "Appearance24")
        Appearance24.ForceApplyResources = ""
        UltraGridColumn15.CellAppearance = Appearance24
        resources.ApplyResources(Appearance25, "Appearance25")
        Appearance25.ForceApplyResources = ""
        UltraGridColumn15.Header.Appearance = Appearance25
        resources.ApplyResources(UltraGridColumn15.Header, "UltraGridColumn15.Header")
        UltraGridColumn15.Header.VisiblePosition = 6
        UltraGridColumn15.Hidden = True
        UltraGridColumn15.Width = 85
        UltraGridColumn15.ForceApplyResources = "Header"
        UltraGridColumn16.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn16.Header.VisiblePosition = 16
        UltraGridColumn16.Hidden = True
        UltraGridColumn17.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn17.Header, "UltraGridColumn17.Header")
        UltraGridColumn17.Header.VisiblePosition = 13
        UltraGridColumn17.Hidden = True
        UltraGridColumn17.Width = 164
        UltraGridColumn17.ForceApplyResources = "Header"
        UltraGridColumn18.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance26, "Appearance26")
        Appearance26.ForceApplyResources = ""
        UltraGridColumn18.CellAppearance = Appearance26
        resources.ApplyResources(UltraGridColumn18, "UltraGridColumn18")
        resources.ApplyResources(Appearance27, "Appearance27")
        Appearance27.ForceApplyResources = ""
        UltraGridColumn18.Header.Appearance = Appearance27
        resources.ApplyResources(UltraGridColumn18.Header, "UltraGridColumn18.Header")
        UltraGridColumn18.Header.VisiblePosition = 10
        UltraGridColumn18.Width = 98
        UltraGridColumn18.ForceApplyResources = "|Header"
        UltraGridColumn19.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn19.Header, "UltraGridColumn19.Header")
        UltraGridColumn19.Header.VisiblePosition = 5
        UltraGridColumn19.Width = 173
        UltraGridColumn19.ForceApplyResources = "Header"
        UltraGridColumn20.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn20.Header, "UltraGridColumn20.Header")
        UltraGridColumn20.Header.VisiblePosition = 19
        UltraGridColumn20.Hidden = True
        UltraGridColumn20.Width = 177
        UltraGridColumn20.ForceApplyResources = "Header"
        UltraGridColumn21.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn21.Header, "UltraGridColumn21.Header")
        UltraGridColumn21.Header.VisiblePosition = 18
        UltraGridColumn21.Width = 154
        UltraGridColumn21.ForceApplyResources = "Header"
        UltraGridColumn22.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance28, "Appearance28")
        Appearance28.ForceApplyResources = ""
        UltraGridColumn22.CellAppearance = Appearance28
        resources.ApplyResources(UltraGridColumn22, "UltraGridColumn22")
        resources.ApplyResources(Appearance29, "Appearance29")
        Appearance29.ForceApplyResources = ""
        UltraGridColumn22.Header.Appearance = Appearance29
        resources.ApplyResources(UltraGridColumn22.Header, "UltraGridColumn22.Header")
        UltraGridColumn22.Header.VisiblePosition = 14
        UltraGridColumn22.ForceApplyResources = "|Header"
        UltraGridColumn23.Header.VisiblePosition = 21
        UltraGridColumn24.Header.VisiblePosition = 22
        UltraGridColumn25.Header.VisiblePosition = 23
        resources.ApplyResources(Appearance30, "Appearance30")
        Appearance30.ForceApplyResources = ""
        UltraGridColumn26.CellAppearance = Appearance30
        resources.ApplyResources(Appearance31, "Appearance31")
        Appearance31.ForceApplyResources = ""
        UltraGridColumn26.CellButtonAppearance = Appearance31
        UltraGridColumn26.Formula = "if( [is_force_closed] , ""強制結案"" , if( [is_closed] , ""已結案"" , ""未結案"" ))"
        resources.ApplyResources(Appearance32, "Appearance32")
        Appearance32.ForceApplyResources = ""
        UltraGridColumn26.Header.Appearance = Appearance32
        resources.ApplyResources(UltraGridColumn26.Header, "UltraGridColumn26.Header")
        UltraGridColumn26.Header.VisiblePosition = 20
        UltraGridColumn26.Hidden = True
        UltraGridColumn26.Width = 107
        UltraGridColumn26.ForceApplyResources = "Header"
        UltraGridBand3.Columns.AddRange(New Object() {UltraGridColumn3, UltraGridColumn4, UltraGridColumn5, UltraGridColumn6, UltraGridColumn7, UltraGridColumn8, UltraGridColumn9, UltraGridColumn10, UltraGridColumn11, UltraGridColumn12, UltraGridColumn13, UltraGridColumn14, UltraGridColumn15, UltraGridColumn16, UltraGridColumn17, UltraGridColumn18, UltraGridColumn19, UltraGridColumn20, UltraGridColumn21, UltraGridColumn22, UltraGridColumn23, UltraGridColumn24, UltraGridColumn25, UltraGridColumn26})
        Appearance33.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        resources.ApplyResources(Appearance33, "Appearance33")
        Appearance33.ForceApplyResources = ""
        UltraGridBand3.Header.Appearance = Appearance33
        UltraGridBand3.Header.Caption = resources.GetString("resource.Caption")
        UltraGridBand3.HeaderVisible = True
        UltraGridBand3.Override.BorderStyleCell = Infragistics.Win.UIElementBorderStyle.Solid
        UltraGridColumn27.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance34, "Appearance34")
        Appearance34.ForceApplyResources = ""
        UltraGridColumn27.CellAppearance = Appearance34
        resources.ApplyResources(Appearance35, "Appearance35")
        Appearance35.ForceApplyResources = ""
        UltraGridColumn27.Header.Appearance = Appearance35
        resources.ApplyResources(UltraGridColumn27.Header, "UltraGridColumn27.Header")
        UltraGridColumn27.Header.VisiblePosition = 2
        UltraGridColumn27.Hidden = True
        UltraGridColumn27.Width = 32
        UltraGridColumn27.ForceApplyResources = "Header"
        UltraGridColumn28.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance36, "Appearance36")
        Appearance36.ForceApplyResources = ""
        UltraGridColumn28.CellAppearance = Appearance36
        resources.ApplyResources(Appearance37, "Appearance37")
        Appearance37.ForceApplyResources = ""
        UltraGridColumn28.Header.Appearance = Appearance37
        resources.ApplyResources(UltraGridColumn28.Header, "UltraGridColumn28.Header")
        UltraGridColumn28.Header.VisiblePosition = 6
        UltraGridColumn28.Width = 48
        UltraGridColumn28.ForceApplyResources = "Header"
        UltraGridColumn29.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn29.Header.VisiblePosition = 0
        UltraGridColumn29.Hidden = True
        UltraGridColumn29.Width = 54
        UltraGridColumn30.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn30.Header.VisiblePosition = 1
        UltraGridColumn30.Hidden = True
        UltraGridColumn30.Width = 130
        UltraGridColumn31.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn31.Header, "UltraGridColumn31.Header")
        UltraGridColumn31.Header.VisiblePosition = 7
        UltraGridColumn31.Width = 100
        UltraGridColumn31.ForceApplyResources = "Header"
        UltraGridColumn32.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn32.Header.VisiblePosition = 8
        UltraGridColumn32.Hidden = True
        UltraGridColumn33.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance38, "Appearance38")
        Appearance38.ForceApplyResources = ""
        UltraGridColumn33.CellAppearance = Appearance38
        resources.ApplyResources(Appearance39, "Appearance39")
        Appearance39.ForceApplyResources = ""
        UltraGridColumn33.Header.Appearance = Appearance39
        resources.ApplyResources(UltraGridColumn33.Header, "UltraGridColumn33.Header")
        UltraGridColumn33.Header.VisiblePosition = 15
        UltraGridColumn33.Width = 96
        UltraGridColumn33.ForceApplyResources = "Header"
        UltraGridColumn34.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance41, "Appearance41")
        Appearance41.ForceApplyResources = ""
        UltraGridColumn34.CellAppearance = Appearance41
        resources.ApplyResources(Appearance42, "Appearance42")
        Appearance42.ForceApplyResources = ""
        UltraGridColumn34.Header.Appearance = Appearance42
        resources.ApplyResources(UltraGridColumn34.Header, "UltraGridColumn34.Header")
        UltraGridColumn34.Header.VisiblePosition = 14
        UltraGridColumn34.Width = 83
        UltraGridColumn34.ForceApplyResources = "Header"
        UltraGridColumn35.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance43, "Appearance43")
        Appearance43.ForceApplyResources = ""
        UltraGridColumn35.CellAppearance = Appearance43
        resources.ApplyResources(UltraGridColumn35, "UltraGridColumn35")
        resources.ApplyResources(Appearance52, "Appearance52")
        Appearance52.ForceApplyResources = ""
        UltraGridColumn35.Header.Appearance = Appearance52
        resources.ApplyResources(UltraGridColumn35.Header, "UltraGridColumn35.Header")
        UltraGridColumn35.Header.VisiblePosition = 12
        UltraGridColumn35.Width = 81
        UltraGridColumn35.ForceApplyResources = "|Header"
        UltraGridColumn36.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance53, "Appearance53")
        Appearance53.ForceApplyResources = ""
        UltraGridColumn36.CellAppearance = Appearance53
        resources.ApplyResources(UltraGridColumn36, "UltraGridColumn36")
        resources.ApplyResources(UltraGridColumn36.Header, "UltraGridColumn36.Header")
        UltraGridColumn36.Header.VisiblePosition = 16
        UltraGridColumn36.Hidden = True
        UltraGridColumn36.Width = 100
        UltraGridColumn36.ForceApplyResources = "|Header"
        UltraGridColumn37.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn37.Header.VisiblePosition = 17
        UltraGridColumn37.Hidden = True
        UltraGridColumn38.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn38.Header.VisiblePosition = 18
        UltraGridColumn38.Hidden = True
        UltraGridColumn39.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn39.Header, "UltraGridColumn39.Header")
        UltraGridColumn39.Header.VisiblePosition = 19
        UltraGridColumn39.Hidden = True
        UltraGridColumn39.Width = 165
        UltraGridColumn39.ForceApplyResources = "Header"
        UltraGridColumn40.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn40.Header, "UltraGridColumn40.Header")
        UltraGridColumn40.Header.VisiblePosition = 9
        UltraGridColumn40.Hidden = True
        UltraGridColumn40.Width = 120
        UltraGridColumn40.ForceApplyResources = "Header"
        UltraGridColumn41.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn41.ColSpan = CType(2, Short)
        resources.ApplyResources(UltraGridColumn41.Header, "UltraGridColumn41.Header")
        UltraGridColumn41.Header.VisiblePosition = 10
        UltraGridColumn41.Hidden = True
        UltraGridColumn41.Width = 141
        UltraGridColumn41.ForceApplyResources = "Header"
        UltraGridColumn42.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn42.Header, "UltraGridColumn42.Header")
        UltraGridColumn42.Header.VisiblePosition = 4
        UltraGridColumn42.Width = 90
        UltraGridColumn42.ForceApplyResources = "Header"
        UltraGridColumn43.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn43.Header, "UltraGridColumn43.Header")
        UltraGridColumn43.Header.VisiblePosition = 11
        UltraGridColumn43.Width = 249
        UltraGridColumn43.ForceApplyResources = "Header"
        UltraGridColumn44.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        resources.ApplyResources(Appearance54, "Appearance54")
        Appearance54.ForceApplyResources = ""
        UltraGridColumn44.CellAppearance = Appearance54
        Appearance55.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(200, Byte), Integer))
        UltraGridColumn44.CellButtonAppearance = Appearance55
        resources.ApplyResources(Appearance56, "Appearance56")
        Appearance56.ForceApplyResources = ""
        UltraGridColumn44.Header.Appearance = Appearance56
        resources.ApplyResources(UltraGridColumn44.Header, "UltraGridColumn44.Header")
        UltraGridColumn44.Header.VisiblePosition = 20
        UltraGridColumn44.Hidden = True
        UltraGridColumn44.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.Button
        UltraGridColumn44.Tag = "laser"
        UltraGridColumn44.Width = 66
        UltraGridColumn44.ForceApplyResources = "Header"
        UltraGridColumn45.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        resources.ApplyResources(Appearance57, "Appearance57")
        Appearance57.ForceApplyResources = ""
        UltraGridColumn45.CellAppearance = Appearance57
        Appearance58.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(200, Byte), Integer))
        UltraGridColumn45.CellButtonAppearance = Appearance58
        resources.ApplyResources(Appearance59, "Appearance59")
        Appearance59.ForceApplyResources = ""
        UltraGridColumn45.Header.Appearance = Appearance59
        resources.ApplyResources(UltraGridColumn45.Header, "UltraGridColumn45.Header")
        UltraGridColumn45.Header.VisiblePosition = 21
        UltraGridColumn45.Hidden = True
        UltraGridColumn45.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.Button
        UltraGridColumn45.Tag = "niddle"
        UltraGridColumn45.Width = 73
        UltraGridColumn45.ForceApplyResources = "Header"
        UltraGridColumn46.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        resources.ApplyResources(Appearance60, "Appearance60")
        Appearance60.ForceApplyResources = ""
        UltraGridColumn46.CellAppearance = Appearance60
        Appearance61.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(200, Byte), Integer))
        UltraGridColumn46.CellButtonAppearance = Appearance61
        resources.ApplyResources(Appearance62, "Appearance62")
        Appearance62.ForceApplyResources = ""
        UltraGridColumn46.Header.Appearance = Appearance62
        resources.ApplyResources(UltraGridColumn46.Header, "UltraGridColumn46.Header")
        UltraGridColumn46.Header.VisiblePosition = 22
        UltraGridColumn46.Hidden = True
        UltraGridColumn46.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.Button
        UltraGridColumn46.Tag = "nursing"
        UltraGridColumn46.Width = 107
        UltraGridColumn46.ForceApplyResources = "Header"
        UltraGridColumn47.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        resources.ApplyResources(Appearance63, "Appearance63")
        Appearance63.ForceApplyResources = ""
        UltraGridColumn47.CellAppearance = Appearance63
        Appearance64.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(200, Byte), Integer))
        UltraGridColumn47.CellButtonAppearance = Appearance64
        resources.ApplyResources(Appearance65, "Appearance65")
        Appearance65.ForceApplyResources = ""
        UltraGridColumn47.Header.Appearance = Appearance65
        resources.ApplyResources(UltraGridColumn47.Header, "UltraGridColumn47.Header")
        UltraGridColumn47.Header.VisiblePosition = 23
        UltraGridColumn47.Hidden = True
        UltraGridColumn47.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.Button
        UltraGridColumn47.Tag = "micro"
        UltraGridColumn47.Width = 74
        UltraGridColumn47.ForceApplyResources = "Header"
        UltraGridColumn48.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        resources.ApplyResources(Appearance66, "Appearance66")
        Appearance66.ForceApplyResources = ""
        UltraGridColumn48.CellAppearance = Appearance66
        Appearance67.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(200, Byte), Integer))
        UltraGridColumn48.CellButtonAppearance = Appearance67
        resources.ApplyResources(Appearance68, "Appearance68")
        Appearance68.ForceApplyResources = ""
        UltraGridColumn48.Header.Appearance = Appearance68
        resources.ApplyResources(UltraGridColumn48.Header, "UltraGridColumn48.Header")
        UltraGridColumn48.Header.VisiblePosition = 24
        UltraGridColumn48.Hidden = True
        UltraGridColumn48.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.Button
        UltraGridColumn48.Width = 88
        UltraGridColumn48.ForceApplyResources = "Header"
        UltraGridColumn49.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        resources.ApplyResources(Appearance69, "Appearance69")
        Appearance69.ForceApplyResources = ""
        UltraGridColumn49.CellAppearance = Appearance69
        Appearance70.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(200, Byte), Integer))
        UltraGridColumn49.CellButtonAppearance = Appearance70
        resources.ApplyResources(Appearance71, "Appearance71")
        Appearance71.ForceApplyResources = ""
        UltraGridColumn49.Header.Appearance = Appearance71
        resources.ApplyResources(UltraGridColumn49.Header, "UltraGridColumn49.Header")
        UltraGridColumn49.Header.VisiblePosition = 25
        UltraGridColumn49.Hidden = True
        UltraGridColumn49.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.Button
        UltraGridColumn49.Tag = "operate"
        UltraGridColumn49.Width = 85
        UltraGridColumn49.ForceApplyResources = "Header"
        UltraGridColumn50.Header.VisiblePosition = 30
        UltraGridColumn50.Hidden = True
        UltraGridColumn50.Width = 77
        UltraGridColumn51.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn51.Header.VisiblePosition = 31
        UltraGridColumn51.Hidden = True
        UltraGridColumn52.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn52.Header, "UltraGridColumn52.Header")
        UltraGridColumn52.Header.VisiblePosition = 32
        UltraGridColumn52.Hidden = True
        UltraGridColumn52.Width = 118
        UltraGridColumn52.ForceApplyResources = "Header"
        UltraGridColumn53.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn53.Header, "UltraGridColumn53.Header")
        UltraGridColumn53.Header.VisiblePosition = 38
        UltraGridColumn53.Hidden = True
        UltraGridColumn53.Width = 85
        UltraGridColumn53.ForceApplyResources = "Header"
        UltraGridColumn54.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn54.Header, "UltraGridColumn54.Header")
        UltraGridColumn54.Header.VisiblePosition = 34
        UltraGridColumn54.Hidden = True
        resources.ApplyResources(UltraGridColumn54, "UltraGridColumn54")
        UltraGridColumn54.Width = 169
        UltraGridColumn54.ForceApplyResources = "Header|"
        UltraGridColumn55.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn55.Header, "UltraGridColumn55.Header")
        UltraGridColumn55.Header.VisiblePosition = 35
        UltraGridColumn55.Hidden = True
        UltraGridColumn55.Width = 86
        UltraGridColumn55.ForceApplyResources = "Header"
        UltraGridColumn56.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn56.Header, "UltraGridColumn56.Header")
        UltraGridColumn56.Header.VisiblePosition = 26
        UltraGridColumn56.Hidden = True
        UltraGridColumn56.Width = 83
        UltraGridColumn56.ForceApplyResources = "Header"
        UltraGridColumn57.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance72, "Appearance72")
        Appearance72.ForceApplyResources = ""
        UltraGridColumn57.CellAppearance = Appearance72
        resources.ApplyResources(UltraGridColumn57, "UltraGridColumn57")
        resources.ApplyResources(Appearance73, "Appearance73")
        Appearance73.ForceApplyResources = ""
        UltraGridColumn57.Header.Appearance = Appearance73
        resources.ApplyResources(UltraGridColumn57.Header, "UltraGridColumn57.Header")
        UltraGridColumn57.Header.VisiblePosition = 28
        UltraGridColumn57.Width = 100
        UltraGridColumn57.ForceApplyResources = "|Header"
        UltraGridColumn58.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        UltraGridColumn58.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance75.BackColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(255, Byte), Integer))
        UltraGridColumn58.CellButtonAppearance = Appearance75
        resources.ApplyResources(UltraGridColumn58.Header, "UltraGridColumn58.Header")
        UltraGridColumn58.Header.VisiblePosition = 39
        UltraGridColumn58.Hidden = True
        UltraGridColumn58.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.Button
        UltraGridColumn58.Width = 89
        UltraGridColumn58.ForceApplyResources = "Header"
        UltraGridColumn59.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance76, "Appearance76")
        Appearance76.ForceApplyResources = ""
        UltraGridColumn59.CellAppearance = Appearance76
        resources.ApplyResources(UltraGridColumn59, "UltraGridColumn59")
        resources.ApplyResources(Appearance77, "Appearance77")
        Appearance77.ForceApplyResources = ""
        UltraGridColumn59.Header.Appearance = Appearance77
        resources.ApplyResources(UltraGridColumn59.Header, "UltraGridColumn59.Header")
        UltraGridColumn59.Header.VisiblePosition = 13
        UltraGridColumn59.Width = 83
        UltraGridColumn59.ForceApplyResources = "|Header"
        UltraGridColumn60.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn60.Header, "UltraGridColumn60.Header")
        UltraGridColumn60.Header.VisiblePosition = 5
        UltraGridColumn60.Hidden = True
        UltraGridColumn60.Width = 77
        UltraGridColumn60.ForceApplyResources = "Header"
        UltraGridColumn61.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance78, "Appearance78")
        Appearance78.ForceApplyResources = ""
        UltraGridColumn61.CellAppearance = Appearance78
        resources.ApplyResources(Appearance79, "Appearance79")
        Appearance79.ForceApplyResources = ""
        UltraGridColumn61.Header.Appearance = Appearance79
        resources.ApplyResources(UltraGridColumn61.Header, "UltraGridColumn61.Header")
        UltraGridColumn61.Header.VisiblePosition = 27
        UltraGridColumn61.Width = 114
        UltraGridColumn61.ForceApplyResources = "Header"
        UltraGridColumn62.Header.VisiblePosition = 40
        UltraGridColumn63.CellActivation = Infragistics.Win.UltraWinGrid.Activation.ActivateOnly
        resources.ApplyResources(Appearance80, "Appearance80")
        Appearance80.ForceApplyResources = ""
        UltraGridColumn63.CellAppearance = Appearance80
        resources.ApplyResources(UltraGridColumn63, "UltraGridColumn63")
        resources.ApplyResources(Appearance81, "Appearance81")
        Appearance81.ForceApplyResources = ""
        UltraGridColumn63.Header.Appearance = Appearance81
        resources.ApplyResources(UltraGridColumn63.Header, "UltraGridColumn63.Header")
        UltraGridColumn63.Header.VisiblePosition = 29
        UltraGridColumn63.Width = 86
        UltraGridColumn63.ForceApplyResources = "|Header"
        UltraGridColumn64.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        UltraGridColumn64.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance82.Image = Global.Clinic13.My.Resources.Resources.Accountant_Edit
        resources.ApplyResources(Appearance82, "Appearance82")
        Appearance82.ForceApplyResources = ""
        UltraGridColumn64.CellButtonAppearance = Appearance82
        resources.ApplyResources(Appearance83, "Appearance83")
        Appearance83.ForceApplyResources = ""
        UltraGridColumn64.Header.Appearance = Appearance83
        resources.ApplyResources(UltraGridColumn64.Header, "UltraGridColumn64.Header")
        UltraGridColumn64.Header.VisiblePosition = 33
        UltraGridColumn64.Hidden = True
        UltraGridColumn64.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.Button
        UltraGridColumn64.Width = 105
        UltraGridColumn64.ForceApplyResources = "Header"
        UltraGridColumn65.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        UltraGridColumn65.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance84.BackColor = System.Drawing.Color.FromArgb(CType(CType(187, Byte), Integer), CType(CType(187, Byte), Integer), CType(CType(255, Byte), Integer))
        resources.ApplyResources(Appearance84, "Appearance84")
        Appearance84.ForceApplyResources = ""
        UltraGridColumn65.CellButtonAppearance = Appearance84
        resources.ApplyResources(Appearance85, "Appearance85")
        Appearance85.ForceApplyResources = ""
        UltraGridColumn65.Header.Appearance = Appearance85
        resources.ApplyResources(UltraGridColumn65.Header, "UltraGridColumn65.Header")
        UltraGridColumn65.Header.VisiblePosition = 37
        UltraGridColumn65.Hidden = True
        UltraGridColumn65.Width = 82
        UltraGridColumn65.ForceApplyResources = "Header"
        UltraGridColumn66.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        Appearance86.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(187, Byte), Integer), CType(CType(187, Byte), Integer))
        UltraGridColumn66.CellButtonAppearance = Appearance86
        resources.ApplyResources(UltraGridColumn66.Header, "UltraGridColumn66.Header")
        UltraGridColumn66.Header.VisiblePosition = 36
        UltraGridColumn66.Hidden = True
        UltraGridColumn66.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.Button
        UltraGridColumn66.Width = 80
        UltraGridColumn66.ForceApplyResources = "Header"
        Appearance87.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
        UltraGridColumn67.CellAppearance = Appearance87
        resources.ApplyResources(UltraGridColumn67.Header, "UltraGridColumn67.Header")
        UltraGridColumn67.Header.CheckBoxAlignment = Infragistics.Win.UltraWinGrid.HeaderCheckBoxAlignment.Center
        UltraGridColumn67.Header.VisiblePosition = 3
        UltraGridColumn67.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.CheckBox
        UltraGridColumn67.Width = 32
        UltraGridColumn67.ForceApplyResources = "Header"
        UltraGridBand4.Columns.AddRange(New Object() {UltraGridColumn27, UltraGridColumn28, UltraGridColumn29, UltraGridColumn30, UltraGridColumn31, UltraGridColumn32, UltraGridColumn33, UltraGridColumn34, UltraGridColumn35, UltraGridColumn36, UltraGridColumn37, UltraGridColumn38, UltraGridColumn39, UltraGridColumn40, UltraGridColumn41, UltraGridColumn42, UltraGridColumn43, UltraGridColumn44, UltraGridColumn45, UltraGridColumn46, UltraGridColumn47, UltraGridColumn48, UltraGridColumn49, UltraGridColumn50, UltraGridColumn51, UltraGridColumn52, UltraGridColumn53, UltraGridColumn54, UltraGridColumn55, UltraGridColumn56, UltraGridColumn57, UltraGridColumn58, UltraGridColumn59, UltraGridColumn60, UltraGridColumn61, UltraGridColumn62, UltraGridColumn63, UltraGridColumn64, UltraGridColumn65, UltraGridColumn66, UltraGridColumn67})
        Appearance88.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(255, Byte), Integer))
        UltraGridBand4.Header.Appearance = Appearance88
        UltraGridBand4.Header.Caption = resources.GetString("resource.Caption1")
        UltraGridBand4.HeaderVisible = True
        UltraGridBand4.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        UltraGridColumn68.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn68.Header.VisiblePosition = 1
        UltraGridColumn68.Hidden = True
        UltraGridColumn69.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn69.Header.VisiblePosition = 0
        UltraGridColumn69.Hidden = True
        UltraGridColumn70.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn70.Header.VisiblePosition = 2
        UltraGridColumn70.Hidden = True
        UltraGridColumn71.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn71.Header, "UltraGridColumn71.Header")
        UltraGridColumn71.Header.VisiblePosition = 5
        UltraGridColumn71.Width = 106
        UltraGridColumn71.ForceApplyResources = "Header"
        UltraGridColumn72.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn72.Header, "UltraGridColumn72.Header")
        UltraGridColumn72.Header.VisiblePosition = 6
        UltraGridColumn72.Width = 319
        UltraGridColumn72.ForceApplyResources = "Header"
        UltraGridColumn73.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn73.Header.VisiblePosition = 7
        UltraGridColumn73.Hidden = True
        UltraGridColumn74.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn74.Header.VisiblePosition = 8
        UltraGridColumn74.Hidden = True
        UltraGridColumn75.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance89, "Appearance89")
        Appearance89.ForceApplyResources = ""
        UltraGridColumn75.CellAppearance = Appearance89
        resources.ApplyResources(Appearance90, "Appearance90")
        Appearance90.ForceApplyResources = ""
        UltraGridColumn75.Header.Appearance = Appearance90
        resources.ApplyResources(UltraGridColumn75.Header, "UltraGridColumn75.Header")
        UltraGridColumn75.Header.VisiblePosition = 9
        UltraGridColumn75.Width = 121
        UltraGridColumn75.ForceApplyResources = "Header"
        UltraGridColumn76.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn76.Header.VisiblePosition = 10
        UltraGridColumn76.Hidden = True
        UltraGridColumn77.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn77.Header.VisiblePosition = 11
        UltraGridColumn77.Hidden = True
        UltraGridColumn78.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn78.Header, "UltraGridColumn78.Header")
        UltraGridColumn78.Header.VisiblePosition = 3
        UltraGridColumn78.Hidden = True
        UltraGridColumn78.Width = 63
        UltraGridColumn78.ForceApplyResources = "Header"
        UltraGridColumn79.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn79.Header, "UltraGridColumn79.Header")
        UltraGridColumn79.Header.VisiblePosition = 12
        UltraGridColumn79.Hidden = True
        UltraGridColumn79.Width = 81
        UltraGridColumn79.ForceApplyResources = "Header"
        UltraGridColumn80.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn80.Header, "UltraGridColumn80.Header")
        UltraGridColumn80.Header.VisiblePosition = 4
        UltraGridColumn80.Width = 69
        UltraGridColumn80.ForceApplyResources = "Header"
        UltraGridColumn81.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        UltraGridColumn81.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance92.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(204, Byte), Integer))
        resources.ApplyResources(Appearance92, "Appearance92")
        Appearance92.ForceApplyResources = ""
        UltraGridColumn81.CellButtonAppearance = Appearance92
        resources.ApplyResources(Appearance93, "Appearance93")
        Appearance93.ForceApplyResources = ""
        UltraGridColumn81.Header.Appearance = Appearance93
        resources.ApplyResources(UltraGridColumn81.Header, "UltraGridColumn81.Header")
        UltraGridColumn81.Header.VisiblePosition = 13
        UltraGridColumn81.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.Button
        UltraGridColumn81.Width = 79
        UltraGridColumn81.ForceApplyResources = "Header"
        UltraGridColumn82.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        UltraGridColumn82.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance94.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(204, Byte), Integer))
        resources.ApplyResources(Appearance94, "Appearance94")
        Appearance94.ForceApplyResources = ""
        UltraGridColumn82.CellButtonAppearance = Appearance94
        resources.ApplyResources(Appearance95, "Appearance95")
        Appearance95.ForceApplyResources = ""
        UltraGridColumn82.Header.Appearance = Appearance95
        resources.ApplyResources(UltraGridColumn82.Header, "UltraGridColumn82.Header")
        UltraGridColumn82.Header.VisiblePosition = 14
        UltraGridColumn82.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.Button
        UltraGridColumn82.Width = 90
        UltraGridColumn82.ForceApplyResources = "Header"
        UltraGridColumn83.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        UltraGridColumn83.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance96.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(204, Byte), Integer))
        resources.ApplyResources(Appearance96, "Appearance96")
        Appearance96.ForceApplyResources = ""
        UltraGridColumn83.CellButtonAppearance = Appearance96
        resources.ApplyResources(Appearance97, "Appearance97")
        Appearance97.ForceApplyResources = ""
        UltraGridColumn83.Header.Appearance = Appearance97
        resources.ApplyResources(UltraGridColumn83.Header, "UltraGridColumn83.Header")
        UltraGridColumn83.Header.VisiblePosition = 15
        UltraGridColumn83.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.Button
        UltraGridColumn83.Width = 88
        UltraGridColumn83.ForceApplyResources = "Header"
        UltraGridColumn84.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        UltraGridColumn84.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance98.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(204, Byte), Integer))
        resources.ApplyResources(Appearance98, "Appearance98")
        Appearance98.ForceApplyResources = ""
        UltraGridColumn84.CellButtonAppearance = Appearance98
        resources.ApplyResources(Appearance202, "Appearance202")
        Appearance202.ForceApplyResources = ""
        UltraGridColumn84.Header.Appearance = Appearance202
        resources.ApplyResources(UltraGridColumn84.Header, "UltraGridColumn84.Header")
        UltraGridColumn84.Header.VisiblePosition = 16
        UltraGridColumn84.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.Button
        UltraGridColumn84.Width = 89
        UltraGridColumn84.ForceApplyResources = "Header"
        UltraGridColumn85.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance203, "Appearance203")
        Appearance203.ForceApplyResources = ""
        UltraGridColumn85.CellAppearance = Appearance203
        resources.ApplyResources(Appearance204, "Appearance204")
        Appearance204.ForceApplyResources = ""
        UltraGridColumn85.CellButtonAppearance = Appearance204
        resources.ApplyResources(Appearance205, "Appearance205")
        Appearance205.ForceApplyResources = ""
        UltraGridColumn85.Header.Appearance = Appearance205
        resources.ApplyResources(UltraGridColumn85.Header, "UltraGridColumn85.Header")
        UltraGridColumn85.Header.VisiblePosition = 17
        UltraGridColumn85.Width = 121
        UltraGridColumn85.ForceApplyResources = "Header"
        UltraGridColumn86.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance206, "Appearance206")
        Appearance206.ForceApplyResources = ""
        UltraGridColumn86.Header.Appearance = Appearance206
        resources.ApplyResources(UltraGridColumn86.Header, "UltraGridColumn86.Header")
        UltraGridColumn86.Header.VisiblePosition = 18
        UltraGridColumn86.Width = 107
        UltraGridColumn86.ForceApplyResources = "Header"
        UltraGridBand5.Columns.AddRange(New Object() {UltraGridColumn68, UltraGridColumn69, UltraGridColumn70, UltraGridColumn71, UltraGridColumn72, UltraGridColumn73, UltraGridColumn74, UltraGridColumn75, UltraGridColumn76, UltraGridColumn77, UltraGridColumn78, UltraGridColumn79, UltraGridColumn80, UltraGridColumn81, UltraGridColumn82, UltraGridColumn83, UltraGridColumn84, UltraGridColumn85, UltraGridColumn86})
        UltraGridBand5.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        UltraGridColumn87.Header.VisiblePosition = 0
        UltraGridColumn87.Hidden = True
        UltraGridColumn88.Header.VisiblePosition = 1
        UltraGridColumn88.Hidden = True
        resources.ApplyResources(UltraGridColumn89.Header, "UltraGridColumn89.Header")
        UltraGridColumn89.Header.VisiblePosition = 2
        UltraGridColumn89.Width = 78
        UltraGridColumn89.ForceApplyResources = "Header"
        resources.ApplyResources(UltraGridColumn90.Header, "UltraGridColumn90.Header")
        UltraGridColumn90.Header.VisiblePosition = 3
        UltraGridColumn90.Width = 236
        UltraGridColumn90.ForceApplyResources = "Header"
        resources.ApplyResources(UltraGridColumn91.Header, "UltraGridColumn91.Header")
        UltraGridColumn91.Header.VisiblePosition = 4
        UltraGridColumn91.Width = 112
        UltraGridColumn91.ForceApplyResources = "Header"
        resources.ApplyResources(UltraGridColumn92.Header, "UltraGridColumn92.Header")
        UltraGridColumn92.Header.VisiblePosition = 5
        UltraGridColumn92.Width = 80
        UltraGridColumn92.ForceApplyResources = "Header"
        resources.ApplyResources(UltraGridColumn93.Header, "UltraGridColumn93.Header")
        UltraGridColumn93.Header.VisiblePosition = 7
        UltraGridColumn93.Width = 92
        UltraGridColumn93.ForceApplyResources = "Header"
        resources.ApplyResources(UltraGridColumn94.Header, "UltraGridColumn94.Header")
        UltraGridColumn94.Header.VisiblePosition = 6
        UltraGridColumn94.Width = 105
        UltraGridColumn94.ForceApplyResources = "Header"
        UltraGridColumn95.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance207, "Appearance207")
        Appearance207.ForceApplyResources = ""
        UltraGridColumn95.CellAppearance = Appearance207
        resources.ApplyResources(UltraGridColumn95, "UltraGridColumn95")
        resources.ApplyResources(Appearance208, "Appearance208")
        Appearance208.ForceApplyResources = ""
        UltraGridColumn95.Header.Appearance = Appearance208
        resources.ApplyResources(UltraGridColumn95.Header, "UltraGridColumn95.Header")
        UltraGridColumn95.Header.VisiblePosition = 8
        UltraGridColumn95.Width = 113
        UltraGridColumn95.ForceApplyResources = "|Header"
        UltraGridBand6.Columns.AddRange(New Object() {UltraGridColumn87, UltraGridColumn88, UltraGridColumn89, UltraGridColumn90, UltraGridColumn91, UltraGridColumn92, UltraGridColumn93, UltraGridColumn94, UltraGridColumn95})
        UltraGridBand6.Header.Caption = resources.GetString("resource.Caption2")
        UltraGridBand6.HeaderVisible = True
        UltraGridBand6.Hidden = True
        UltraGridBand6.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        UltraGridColumn96.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn96.Header, "UltraGridColumn96.Header")
        UltraGridColumn96.Header.VisiblePosition = 0
        UltraGridColumn96.Width = 96
        UltraGridColumn96.ForceApplyResources = "Header"
        UltraGridColumn97.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance209, "Appearance209")
        Appearance209.ForceApplyResources = ""
        UltraGridColumn97.CellAppearance = Appearance209
        resources.ApplyResources(UltraGridColumn97, "UltraGridColumn97")
        resources.ApplyResources(Appearance210, "Appearance210")
        Appearance210.ForceApplyResources = ""
        UltraGridColumn97.Header.Appearance = Appearance210
        resources.ApplyResources(UltraGridColumn97.Header, "UltraGridColumn97.Header")
        UltraGridColumn97.Header.VisiblePosition = 1
        UltraGridColumn97.Width = 118
        UltraGridColumn97.ForceApplyResources = "|Header"
        UltraGridColumn98.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn98.Header, "UltraGridColumn98.Header")
        UltraGridColumn98.Header.VisiblePosition = 2
        UltraGridColumn98.Width = 101
        UltraGridColumn98.ForceApplyResources = "Header"
        UltraGridColumn99.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn99, "UltraGridColumn99")
        resources.ApplyResources(UltraGridColumn99.Header, "UltraGridColumn99.Header")
        UltraGridColumn99.Header.VisiblePosition = 3
        UltraGridColumn99.Width = 156
        UltraGridColumn99.ForceApplyResources = "|Header"
        UltraGridBand7.Columns.AddRange(New Object() {UltraGridColumn96, UltraGridColumn97, UltraGridColumn98, UltraGridColumn99})
        UltraGridBand7.Header.Caption = resources.GetString("resource.Caption3")
        UltraGridBand7.HeaderVisible = True
        UltraGridBand7.Hidden = True
        UltraGridBand7.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand3)
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand4)
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand5)
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand6)
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand7)
        Me.grdResult.DisplayLayout.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Me.grdResult.DisplayLayout.CaptionVisible = Infragistics.Win.DefaultableBoolean.[False]
        Appearance146.BackColor = System.Drawing.SystemColors.ActiveBorder
        Appearance146.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance146.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance146.BorderColor = System.Drawing.SystemColors.Window
        resources.ApplyResources(Appearance146.FontData, "Appearance146.FontData")
        resources.ApplyResources(Appearance146, "Appearance146")
        Appearance146.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.GroupByBox.Appearance = Appearance146
        Appearance147.ForeColor = System.Drawing.SystemColors.GrayText
        resources.ApplyResources(Appearance147.FontData, "Appearance147.FontData")
        resources.ApplyResources(Appearance147, "Appearance147")
        Appearance147.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.GroupByBox.BandLabelAppearance = Appearance147
        Me.grdResult.DisplayLayout.GroupByBox.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Appearance148.BackColor = System.Drawing.SystemColors.ControlLightLight
        Appearance148.BackColor2 = System.Drawing.SystemColors.Control
        Appearance148.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance148.ForeColor = System.Drawing.SystemColors.GrayText
        resources.ApplyResources(Appearance148.FontData, "Appearance148.FontData")
        resources.ApplyResources(Appearance148, "Appearance148")
        Appearance148.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.GroupByBox.PromptAppearance = Appearance148
        Appearance149.BackColor = System.Drawing.SystemColors.Window
        Appearance149.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Appearance149.FontData, "Appearance149.FontData")
        resources.ApplyResources(Appearance149, "Appearance149")
        Appearance149.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.ActiveCellAppearance = Appearance149
        Appearance150.BackColor = System.Drawing.SystemColors.Highlight
        Appearance150.ForeColor = System.Drawing.SystemColors.HighlightText
        resources.ApplyResources(Appearance150.FontData, "Appearance150.FontData")
        resources.ApplyResources(Appearance150, "Appearance150")
        Appearance150.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.ActiveRowAppearance = Appearance150
        Me.grdResult.DisplayLayout.Override.BorderStyleCell = Infragistics.Win.UIElementBorderStyle.Dotted
        Me.grdResult.DisplayLayout.Override.BorderStyleRow = Infragistics.Win.UIElementBorderStyle.Dotted
        Appearance151.BackColor = System.Drawing.SystemColors.Window
        resources.ApplyResources(Appearance151.FontData, "Appearance151.FontData")
        resources.ApplyResources(Appearance151, "Appearance151")
        Appearance151.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.CardAreaAppearance = Appearance151
        Appearance152.BorderColor = System.Drawing.Color.Silver
        Appearance152.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter
        resources.ApplyResources(Appearance152.FontData, "Appearance152.FontData")
        resources.ApplyResources(Appearance152, "Appearance152")
        Appearance152.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.CellAppearance = Appearance152
        Me.grdResult.DisplayLayout.Override.CellPadding = 0
        Appearance153.BackColor = System.Drawing.SystemColors.Control
        Appearance153.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance153.BackGradientAlignment = Infragistics.Win.GradientAlignment.Element
        Appearance153.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance153.BorderColor = System.Drawing.SystemColors.Window
        resources.ApplyResources(Appearance153.FontData, "Appearance153.FontData")
        resources.ApplyResources(Appearance153, "Appearance153")
        Appearance153.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.GroupByRowAppearance = Appearance153
        resources.ApplyResources(Appearance154, "Appearance154")
        resources.ApplyResources(Appearance154.FontData, "Appearance154.FontData")
        Appearance154.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.HeaderAppearance = Appearance154
        Me.grdResult.DisplayLayout.Override.HeaderStyle = Infragistics.Win.HeaderStyle.WindowsXPCommand
        Appearance155.BackColor = System.Drawing.SystemColors.Window
        Appearance155.BorderColor = System.Drawing.Color.Silver
        resources.ApplyResources(Appearance155.FontData, "Appearance155.FontData")
        resources.ApplyResources(Appearance155, "Appearance155")
        Appearance155.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.RowAppearance = Appearance155
        Appearance156.BackColor = System.Drawing.SystemColors.ControlLight
        resources.ApplyResources(Appearance156.FontData, "Appearance156.FontData")
        resources.ApplyResources(Appearance156, "Appearance156")
        Appearance156.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.TemplateAddRowAppearance = Appearance156
        resources.ApplyResources(Me.grdResult, "grdResult")
        Me.grdResult.Name = "grdResult"
        Me.grdResult.TabStop = False
        '
        'bwLoadingSubItems
        '
        '
        'dsDoctor
        '
        Me.dsDoctor.Band.Columns.AddRange(New Object() {UltraDataColumn8})
        '
        'dsNurse
        '
        Me.dsNurse.Band.Columns.AddRange(New Object() {UltraDataColumn7})
        '
        'dsPractitioner
        '
        Me.dsPractitioner.Band.Columns.AddRange(New Object() {UltraDataColumn143})
        '
        'dsAnesthetist
        '
        UltraDataColumn145.DataType = GetType(Integer)
        Me.dsAnesthetist.Band.Columns.AddRange(New Object() {UltraDataColumn144, UltraDataColumn145})
        '
        'pnlExecuteStaff
        '
        Me.pnlExecuteStaff.BackColor = System.Drawing.Color.White
        Me.pnlExecuteStaff.Controls.Add(Me.pnlNurse)
        Me.pnlExecuteStaff.Controls.Add(Me.pnlDoctor)
        resources.ApplyResources(Me.pnlExecuteStaff, "pnlExecuteStaff")
        Me.pnlExecuteStaff.Name = "pnlExecuteStaff"
        '
        'pnlNurse
        '
        Me.pnlNurse.Controls.Add(Me.grdNurse)
        Me.pnlNurse.Controls.Add(Me.Panel11)
        resources.ApplyResources(Me.pnlNurse, "pnlNurse")
        Me.pnlNurse.Name = "pnlNurse"
        '
        'grdNurse
        '
        Me.grdNurse.DataSource = Me.dsNurse
        Appearance74.BackColor = System.Drawing.Color.White
        resources.ApplyResources(Appearance74.FontData, "Appearance74.FontData")
        resources.ApplyResources(Appearance74, "Appearance74")
        Appearance74.ForceApplyResources = "FontData|"
        Me.grdNurse.DisplayLayout.Appearance = Appearance74
        UltraGridColumn1.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn1.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        resources.ApplyResources(UltraGridColumn1.Header, "UltraGridColumn1.Header")
        UltraGridColumn1.Header.VisiblePosition = 0
        UltraGridColumn1.ForceApplyResources = "Header"
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn1})
        UltraGridBand1.Override.AllowDelete = Infragistics.Win.DefaultableBoolean.[False]
        resources.ApplyResources(Appearance13.FontData, "Appearance13.FontData")
        Appearance13.ForceApplyResources = "FontData"
        UltraGridBand1.Override.CellAppearance = Appearance13
        resources.ApplyResources(Appearance14.FontData, "Appearance14.FontData")
        Appearance14.ForceApplyResources = "FontData"
        UltraGridBand1.Override.HeaderAppearance = Appearance14
        Me.grdNurse.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Appearance48.BackColor = System.Drawing.Color.Transparent
        Me.grdNurse.DisplayLayout.Override.CardAreaAppearance = Appearance48
        Appearance49.BackColor = System.Drawing.Color.FromArgb(CType(CType(175, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(130, Byte), Integer))
        Appearance49.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer), CType(CType(68, Byte), Integer))
        Appearance49.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance49.FontData, "Appearance49.FontData")
        Appearance49.ForeColor = System.Drawing.Color.White
        Appearance49.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        Appearance49.ForceApplyResources = "FontData"
        Me.grdNurse.DisplayLayout.Override.HeaderAppearance = Appearance49
        Appearance50.BackColor = System.Drawing.Color.FromArgb(CType(CType(175, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(130, Byte), Integer))
        Appearance50.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer), CType(CType(68, Byte), Integer))
        Appearance50.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Me.grdNurse.DisplayLayout.Override.RowSelectorAppearance = Appearance50
        Appearance51.BackColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(148, Byte), Integer))
        Appearance51.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(149, Byte), Integer), CType(CType(21, Byte), Integer))
        Appearance51.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance51.ForeColor = System.Drawing.Color.Black
        Me.grdNurse.DisplayLayout.Override.SelectedRowAppearance = Appearance51
        resources.ApplyResources(Me.grdNurse, "grdNurse")
        Me.grdNurse.Name = "grdNurse"
        '
        'Panel11
        '
        Me.Panel11.Controls.Add(Me.TableLayoutPanel3)
        resources.ApplyResources(Me.Panel11, "Panel11")
        Me.Panel11.Name = "Panel11"
        '
        'TableLayoutPanel3
        '
        resources.ApplyResources(Me.TableLayoutPanel3, "TableLayoutPanel3")
        Me.TableLayoutPanel3.Controls.Add(Me.btnRemoveNurse, 1, 0)
        Me.TableLayoutPanel3.Controls.Add(Me.btnAddNurse, 0, 0)
        Me.TableLayoutPanel3.Name = "TableLayoutPanel3"
        '
        'btnRemoveNurse
        '
        Appearance12.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(170, Byte), Integer))
        resources.ApplyResources(Appearance12.FontData, "Appearance12.FontData")
        resources.ApplyResources(Appearance12, "Appearance12")
        Appearance12.ForceApplyResources = "FontData|"
        Me.btnRemoveNurse.Appearance = Appearance12
        resources.ApplyResources(Me.btnRemoveNurse, "btnRemoveNurse")
        Me.btnRemoveNurse.Name = "btnRemoveNurse"
        Me.btnRemoveNurse.UseOsThemes = Infragistics.Win.DefaultableBoolean.[False]
        '
        'btnAddNurse
        '
        Appearance9.BackColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(255, Byte), Integer))
        resources.ApplyResources(Appearance9.FontData, "Appearance9.FontData")
        resources.ApplyResources(Appearance9, "Appearance9")
        Appearance9.ForceApplyResources = "FontData|"
        Me.btnAddNurse.Appearance = Appearance9
        resources.ApplyResources(Me.btnAddNurse, "btnAddNurse")
        Me.btnAddNurse.Name = "btnAddNurse"
        Me.btnAddNurse.UseOsThemes = Infragistics.Win.DefaultableBoolean.[False]
        '
        'pnlDoctor
        '
        Me.pnlDoctor.Controls.Add(Me.grdDoctor)
        Me.pnlDoctor.Controls.Add(Me.Panel10)
        resources.ApplyResources(Me.pnlDoctor, "pnlDoctor")
        Me.pnlDoctor.Name = "pnlDoctor"
        '
        'grdDoctor
        '
        Me.grdDoctor.DataSource = Me.dsDoctor
        Appearance40.BackColor = System.Drawing.Color.White
        resources.ApplyResources(Appearance40.FontData, "Appearance40.FontData")
        resources.ApplyResources(Appearance40, "Appearance40")
        Appearance40.ForceApplyResources = "FontData|"
        Me.grdDoctor.DisplayLayout.Appearance = Appearance40
        UltraGridColumn2.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn2.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        resources.ApplyResources(Appearance15, "Appearance15")
        Appearance15.ForceApplyResources = ""
        UltraGridColumn2.Header.Appearance = Appearance15
        resources.ApplyResources(UltraGridColumn2.Header, "UltraGridColumn2.Header")
        UltraGridColumn2.Header.VisiblePosition = 0
        UltraGridColumn2.ForceApplyResources = "Header"
        UltraGridBand2.Columns.AddRange(New Object() {UltraGridColumn2})
        UltraGridBand2.Override.AllowDelete = Infragistics.Win.DefaultableBoolean.[False]
        resources.ApplyResources(Appearance16.FontData, "Appearance16.FontData")
        Appearance16.ForceApplyResources = "FontData"
        UltraGridBand2.Override.CellAppearance = Appearance16
        resources.ApplyResources(Appearance17.FontData, "Appearance17.FontData")
        Appearance17.ForceApplyResources = "FontData"
        UltraGridBand2.Override.HeaderAppearance = Appearance17
        Me.grdDoctor.DisplayLayout.BandsSerializer.Add(UltraGridBand2)
        Appearance44.BackColor = System.Drawing.Color.Transparent
        Me.grdDoctor.DisplayLayout.Override.CardAreaAppearance = Appearance44
        Appearance45.BackColor = System.Drawing.Color.FromArgb(CType(CType(175, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(130, Byte), Integer))
        Appearance45.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer), CType(CType(68, Byte), Integer))
        Appearance45.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance45.FontData, "Appearance45.FontData")
        Appearance45.ForeColor = System.Drawing.Color.White
        Appearance45.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        Appearance45.ForceApplyResources = "FontData"
        Me.grdDoctor.DisplayLayout.Override.HeaderAppearance = Appearance45
        Appearance46.BackColor = System.Drawing.Color.FromArgb(CType(CType(175, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(130, Byte), Integer))
        Appearance46.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer), CType(CType(68, Byte), Integer))
        Appearance46.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Me.grdDoctor.DisplayLayout.Override.RowSelectorAppearance = Appearance46
        Appearance47.BackColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(148, Byte), Integer))
        Appearance47.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(149, Byte), Integer), CType(CType(21, Byte), Integer))
        Appearance47.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance47.ForeColor = System.Drawing.Color.Black
        Me.grdDoctor.DisplayLayout.Override.SelectedRowAppearance = Appearance47
        resources.ApplyResources(Me.grdDoctor, "grdDoctor")
        Me.grdDoctor.Name = "grdDoctor"
        '
        'Panel10
        '
        Me.Panel10.Controls.Add(Me.TableLayoutPanel2)
        resources.ApplyResources(Me.Panel10, "Panel10")
        Me.Panel10.Name = "Panel10"
        '
        'TableLayoutPanel2
        '
        resources.ApplyResources(Me.TableLayoutPanel2, "TableLayoutPanel2")
        Me.TableLayoutPanel2.Controls.Add(Me.btnRemoveDoctor, 1, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.btnAddDoctor, 0, 0)
        Me.TableLayoutPanel2.Name = "TableLayoutPanel2"
        '
        'btnRemoveDoctor
        '
        Appearance10.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(170, Byte), Integer))
        resources.ApplyResources(Appearance10.FontData, "Appearance10.FontData")
        resources.ApplyResources(Appearance10, "Appearance10")
        Appearance10.ForceApplyResources = "FontData|"
        Me.btnRemoveDoctor.Appearance = Appearance10
        resources.ApplyResources(Me.btnRemoveDoctor, "btnRemoveDoctor")
        Me.btnRemoveDoctor.Name = "btnRemoveDoctor"
        Me.btnRemoveDoctor.UseOsThemes = Infragistics.Win.DefaultableBoolean.[False]
        '
        'btnAddDoctor
        '
        Appearance8.BackColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(255, Byte), Integer))
        resources.ApplyResources(Appearance8.FontData, "Appearance8.FontData")
        resources.ApplyResources(Appearance8, "Appearance8")
        Appearance8.ForceApplyResources = "FontData|"
        Me.btnAddDoctor.Appearance = Appearance8
        resources.ApplyResources(Me.btnAddDoctor, "btnAddDoctor")
        Me.btnAddDoctor.Name = "btnAddDoctor"
        Me.btnAddDoctor.UseOsThemes = Infragistics.Win.DefaultableBoolean.[False]
        '
        'btnGenOpConfirm
        '
        Appearance100.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        resources.ApplyResources(Appearance100.FontData, "Appearance100.FontData")
        resources.ApplyResources(Appearance100, "Appearance100")
        Appearance100.ForceApplyResources = "FontData|"
        Me.btnGenOpConfirm.Appearance = Appearance100
        resources.ApplyResources(Me.btnGenOpConfirm, "btnGenOpConfirm")
        Me.btnGenOpConfirm.Name = "btnGenOpConfirm"
        Me.btnGenOpConfirm.UseOsThemes = Infragistics.Win.DefaultableBoolean.[False]
        '
        'bwGenOpConfirmSheet
        '
        '
        'Panel4
        '
        Me.Panel4.Controls.Add(Me.dtpSurgicalDate)
        Me.Panel4.Controls.Add(Me.UltraLabel5)
        Me.Panel4.Controls.Add(Me.lblApplicant)
        Me.Panel4.Controls.Add(Me.UltraLabel6)
        resources.ApplyResources(Me.Panel4, "Panel4")
        Me.Panel4.Name = "Panel4"
        '
        'dtpSurgicalDate
        '
        resources.ApplyResources(Me.dtpSurgicalDate, "dtpSurgicalDate")
        Me.dtpSurgicalDate.Name = "dtpSurgicalDate"
        '
        'UltraLabel5
        '
        resources.ApplyResources(Appearance5, "Appearance5")
        resources.ApplyResources(Appearance5.FontData, "Appearance5.FontData")
        Appearance5.ForceApplyResources = "FontData|"
        Me.UltraLabel5.Appearance = Appearance5
        resources.ApplyResources(Me.UltraLabel5, "UltraLabel5")
        Me.UltraLabel5.Name = "UltraLabel5"
        '
        'lblApplicant
        '
        resources.ApplyResources(Appearance4.FontData, "Appearance4.FontData")
        resources.ApplyResources(Appearance4, "Appearance4")
        Appearance4.ForceApplyResources = "FontData|"
        Me.lblApplicant.Appearance = Appearance4
        resources.ApplyResources(Me.lblApplicant, "lblApplicant")
        Me.lblApplicant.Name = "lblApplicant"
        '
        'UltraLabel6
        '
        resources.ApplyResources(Appearance6, "Appearance6")
        resources.ApplyResources(Appearance6.FontData, "Appearance6.FontData")
        Appearance6.ForceApplyResources = "FontData|"
        Me.UltraLabel6.Appearance = Appearance6
        resources.ApplyResources(Me.UltraLabel6, "UltraLabel6")
        Me.UltraLabel6.Name = "UltraLabel6"
        '
        'frm手術確認單建立
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.btnGenOpConfirm)
        Me.Controls.Add(Me.pnlExecuteStaff)
        Me.Controls.Add(Me.Panel4)
        Me.Controls.Add(Me.grdResult)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me._frm新增療程組合_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._frm新增療程組合_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._frm新增療程組合_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me._frm新增療程組合_Toolbars_Dock_Area_Top)
        Me.KeyPreview = True
        Me.Name = "frm手術確認單建立"
        Me.Panel1.ResumeLayout(False)
        CType(Me.dsProdRecord, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        CType(Me.txtOrderNum, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel3.ResumeLayout(False)
        CType(Me.lblOrderDate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsHealItems, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsRecords, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.grdResult, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsDoctor, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsNurse, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsPractitioner, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsAnesthetist, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlExecuteStaff.ResumeLayout(False)
        Me.pnlNurse.ResumeLayout(False)
        CType(Me.grdNurse, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel11.ResumeLayout(False)
        Me.TableLayoutPanel3.ResumeLayout(False)
        Me.pnlDoctor.ResumeLayout(False)
        CType(Me.grdDoctor, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel10.ResumeLayout(False)
        Me.TableLayoutPanel2.ResumeLayout(False)
        Me.Panel4.ResumeLayout(False)
        CType(Me.dtpSurgicalDate, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents lblPositionList As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents dsProdRecord As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents bwLoad As System.ComponentModel.BackgroundWorker
    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents _frm新增療程組合_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frm新增療程組合_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frm新增療程組合_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frm新增療程組合_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents Panel2 As Panel
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtOrderNum As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents btnFind As Infragistics.Win.Misc.UltraButton
    Friend WithEvents Panel3 As Panel
    Friend WithEvents UltraLabel3 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents lblCustName As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel4 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel23 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents lblOrderDate As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel22 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents dsHealItems As UltraDataSource
    Friend WithEvents bwLoadOrder As System.ComponentModel.BackgroundWorker
    Friend WithEvents lblEmpName As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents dsRecords As UltraDataSource
    Friend WithEvents grdResult As UltraGrid
    Friend WithEvents bwLoadingSubItems As System.ComponentModel.BackgroundWorker
    Friend WithEvents dsDoctor As UltraDataSource
    Friend WithEvents dsNurse As UltraDataSource
    Friend WithEvents dsPractitioner As UltraDataSource
    Friend WithEvents dsAnesthetist As UltraDataSource
    Friend WithEvents pnlExecuteStaff As Panel
    Friend WithEvents pnlNurse As Panel
    Friend WithEvents grdNurse As UltraGrid
    Friend WithEvents Panel11 As Panel
    Friend WithEvents TableLayoutPanel3 As TableLayoutPanel
    Friend WithEvents btnRemoveNurse As Infragistics.Win.Misc.UltraButton
    Friend WithEvents btnAddNurse As Infragistics.Win.Misc.UltraButton
    Friend WithEvents pnlDoctor As Panel
    Friend WithEvents grdDoctor As UltraGrid
    Friend WithEvents Panel10 As Panel
    Friend WithEvents TableLayoutPanel2 As TableLayoutPanel
    Friend WithEvents btnRemoveDoctor As Infragistics.Win.Misc.UltraButton
    Friend WithEvents btnAddDoctor As Infragistics.Win.Misc.UltraButton
    Friend WithEvents btnGenOpConfirm As Infragistics.Win.Misc.UltraButton
    Friend WithEvents bwGenOpConfirmSheet As System.ComponentModel.BackgroundWorker
    Friend WithEvents Panel4 As Panel
    Friend WithEvents UltraLabel5 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents dtpSurgicalDate As Infragistics.Win.UltraWinEditors.UltraDateTimeEditor
    Friend WithEvents UltraLabel6 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents lblApplicant As Infragistics.Win.Misc.UltraLabel
End Class
