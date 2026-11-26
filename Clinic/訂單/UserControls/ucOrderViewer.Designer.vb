<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ucOrderViewer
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ucOrderViewer))
        Dim UltraDataBand1 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("citems")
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
        Dim UltraDataColumn17 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn18 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ord_pkey")
        Dim UltraDataColumn19 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("heal_detail_no")
        Dim UltraDataColumn20 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("method_code")
        Dim UltraDataColumn21 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("qty")
        Dim UltraDataColumn22 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_count")
        Dim UltraDataColumn23 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_price")
        Dim UltraDataColumn24 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("discount")
        Dim UltraDataColumn25 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_id")
        Dim UltraDataColumn26 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_date")
        Dim UltraDataColumn27 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("detail_name")
        Dim UltraDataColumn28 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_method")
        Dim UltraDataColumn29 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("master_name")
        Dim UltraDataColumn30 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("item_name")
        Dim UltraDataColumn31 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sys_sale_method")
        Dim UltraDataColumn32 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ord010")
        Dim UltraDataColumn33 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("RecordState")
        Dim UltraDataColumn34 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("additional_items")
        Dim UltraDataColumn35 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("TotalPrice")
        Dim UltraDataColumn36 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_type")
        Dim UltraDataColumn37 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("photo_track")
        Dim UltraDataColumn38 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ckey")
        Dim UltraDataColumn39 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("parent_ckey")
        Dim UltraDataColumn40 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("defined_price")
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance10 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
        Dim UltraGridColumn77 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pkey")
        Dim UltraGridColumn78 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
        Dim UltraGridColumn79 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payment_type")
        Dim UltraGridColumn80 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("amount")
        Dim UltraGridColumn81 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_id")
        Dim UltraGridColumn82 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_date")
        Dim UltraGridColumn83 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sys_payment_type")
        Dim UltraGridColumn84 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payment_descr")
        Dim UltraGridColumn85 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_name")
        Dim UltraGridColumn86 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("invoice_type")
        Dim UltraGridColumn87 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("invoice_no")
        Dim UltraGridColumn88 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("route_num")
        Dim UltraGridColumn89 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("bank_name")
        Dim UltraGridColumn90 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("InvoiceTypeName", 0)
        Dim Appearance121 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance19 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance20 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance21 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance22 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance23 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn41 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn42 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn43 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payment_type")
        Dim UltraDataColumn44 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("amount")
        Dim UltraDataColumn45 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_id")
        Dim UltraDataColumn46 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_date")
        Dim UltraDataColumn47 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sys_payment_type")
        Dim UltraDataColumn48 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payment_descr")
        Dim UltraDataColumn49 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_name")
        Dim UltraDataColumn50 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("invoice_type")
        Dim UltraDataColumn51 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("invoice_no")
        Dim UltraDataColumn52 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("route_num")
        Dim UltraDataColumn53 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("bank_name")
        Dim Appearance31 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance32 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance33 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance34 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance35 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance36 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance37 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance38 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand2 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("ord020_items", -1)
        Dim UltraGridColumn91 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pkey")
        Dim Appearance122 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn92 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("orderP_num")
        Dim UltraGridColumn93 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod_no")
        Dim UltraGridColumn94 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod_name")
        Dim Appearance123 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn95 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod_spec")
        Dim Appearance124 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn96 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod_unit")
        Dim Appearance125 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn97 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("qty")
        Dim Appearance126 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance127 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn98 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("unit_price")
        Dim Appearance128 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance129 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn99 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("balance")
        Dim Appearance130 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance131 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn100 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("img_id")
        Dim UltraGridColumn101 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_claimed")
        Dim UltraGridColumn102 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("price_type")
        Dim Appearance132 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance133 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn103 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_type")
        Dim Appearance134 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance135 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn104 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("defined_price")
        Dim Appearance136 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance137 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn105 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("btnImage", 0)
        Dim Appearance138 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance139 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn106 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_claimed1", 1)
        Dim Appearance140 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn107 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("bPriceType", 2)
        Dim Appearance141 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance142 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn108 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ssale_type", 3)
        Dim Appearance143 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance144 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance145 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance146 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance62 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance63 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance64 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance65 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance66 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn54 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn55 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("orderP_num")
        Dim UltraDataColumn56 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_no")
        Dim UltraDataColumn57 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_name")
        Dim UltraDataColumn58 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_spec")
        Dim UltraDataColumn59 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_unit")
        Dim UltraDataColumn60 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("qty")
        Dim UltraDataColumn61 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("unit_price")
        Dim UltraDataColumn62 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("balance")
        Dim UltraDataColumn63 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("img_id")
        Dim UltraDataColumn64 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_claimed")
        Dim UltraDataColumn65 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("price_type")
        Dim UltraDataColumn66 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_type")
        Dim UltraDataColumn67 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("defined_price")
        Dim Appearance67 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance70 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand3 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
        Dim UltraGridColumn109 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pkey")
        Dim UltraGridColumn110 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ord_pkey")
        Dim UltraGridColumn111 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("heal_detail_no")
        Dim Appearance147 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance148 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn112 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("method_code")
        Dim UltraGridColumn113 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("qty")
        Dim Appearance149 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance150 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn114 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_count")
        Dim Appearance151 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance152 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn115 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_price")
        Dim Appearance153 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance154 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn116 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("discount")
        Dim Appearance155 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance156 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn117 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_id")
        Dim UltraGridColumn118 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_date")
        Dim UltraGridColumn119 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("detail_name")
        Dim Appearance157 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance158 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn120 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_method")
        Dim UltraGridColumn121 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("master_name")
        Dim Appearance159 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance160 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn122 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("item_name")
        Dim Appearance161 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance162 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn123 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sys_sale_method")
        Dim UltraGridColumn124 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ord010")
        Dim UltraGridColumn125 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("RecordState")
        Dim UltraGridColumn126 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("additional_items")
        Dim UltraGridColumn127 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("TotalPrice")
        Dim Appearance163 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance164 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn128 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_type")
        Dim UltraGridColumn129 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("photo_track")
        Dim Appearance165 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance166 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn130 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ckey")
        Dim UltraGridColumn131 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("parent_ckey")
        Dim UltraGridColumn132 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("defined_price")
        Dim Appearance167 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance168 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn133 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("citems")
        Dim UltraGridColumn134 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ssale_type", 0)
        Dim Appearance169 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance170 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand4 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("citems", 0)
        Dim UltraGridColumn135 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ckey")
        Dim UltraGridColumn136 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("parent_ckey")
        Dim UltraGridColumn137 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pkey")
        Dim UltraGridColumn138 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ord_pkey")
        Dim UltraGridColumn139 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("heal_detail_no")
        Dim Appearance171 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance172 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn140 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("detail_name")
        Dim Appearance173 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance174 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn141 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("method_code")
        Dim Appearance175 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance176 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn142 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("qty")
        Dim Appearance177 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance178 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn143 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_count")
        Dim Appearance179 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance180 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn144 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("original_sale_price")
        Dim Appearance181 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance182 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn145 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("original_discount")
        Dim Appearance183 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance184 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn146 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_id")
        Dim UltraGridColumn147 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_name")
        Dim Appearance185 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance186 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn148 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_date")
        Dim Appearance187 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance188 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn149 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_closed")
        Dim UltraGridColumn150 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("therapy_status")
        Dim Appearance189 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance190 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn151 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_method", 0)
        Dim Appearance191 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance192 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn152 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("total_price", 1)
        Dim Appearance193 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance194 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance83 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance84 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance85 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance86 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance87 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance88 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance90 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance91 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance92 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance94 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.UltraPanel1 = New Infragistics.Win.Misc.UltraPanel()
        Me.lblTitle = New Infragistics.Win.Misc.UltraLabel()
        Me.dsHealItems = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.UltraFormManager1 = New Infragistics.Win.UltraWinForm.UltraFormManager(Me.components)
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.lblOrdNo = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel13 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel12 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.txtCommentNoService = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel10 = New Infragistics.Win.Misc.UltraLabel()
        Me.rbnNoService = New System.Windows.Forms.RadioButton()
        Me.rbnYesService = New System.Windows.Forms.RadioButton()
        Me.UltraLabel11 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.rbnNoPhoto = New System.Windows.Forms.RadioButton()
        Me.rbnPhoto = New System.Windows.Forms.RadioButton()
        Me.UltraLabel9 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel8 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel6 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel7 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel4 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel5 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel7 = New System.Windows.Forms.Panel()
        Me.Panel11 = New System.Windows.Forms.Panel()
        Me.pnlPayment = New System.Windows.Forms.Panel()
        Me.txtMemo = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel18 = New Infragistics.Win.Misc.UltraLabel()
        Me.grdPayments = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.UltraCalcManager1 = New Infragistics.Win.UltraWinCalcManager.UltraCalcManager(Me.components)
        Me.bsPayment = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.Panel10 = New System.Windows.Forms.Panel()
        Me.cbxIsPaidOff = New Infragistics.Win.UltraWinEditors.UltraCheckEditor()
        Me.Panel9 = New System.Windows.Forms.Panel()
        Me.UltraLabel16 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtBalance = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel8 = New System.Windows.Forms.Panel()
        Me.UltraLabel15 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtPaidAmount = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel6 = New System.Windows.Forms.Panel()
        Me.UltraLabel14 = New Infragistics.Win.Misc.UltraLabel()
        Me.lblTotalPrice = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel14 = New System.Windows.Forms.Panel()
        Me.grdProdList = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsBodyItems = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.Panel15 = New System.Windows.Forms.Panel()
        Me.UltraLabel24 = New Infragistics.Win.Misc.UltraLabel()
        Me.grdItems = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.lblCustName = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel23 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtCreateID = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel22 = New Infragistics.Win.Misc.UltraLabel()
        Me.dtpOrderDate = New Infragistics.Win.UltraWinEditors.UltraDateTimeEditor()
        Me.UltraPanel1.ClientArea.SuspendLayout()
        Me.UltraPanel1.SuspendLayout()
        CType(Me.dsHealItems, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraFormManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.Panel5.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.Panel4.SuspendLayout()
        CType(Me.txtCommentNoService, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        Me.Panel7.SuspendLayout()
        Me.Panel11.SuspendLayout()
        Me.pnlPayment.SuspendLayout()
        CType(Me.txtMemo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.grdPayments, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraCalcManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.bsPayment, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel10.SuspendLayout()
        CType(Me.cbxIsPaidOff, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel9.SuspendLayout()
        Me.Panel8.SuspendLayout()
        Me.Panel6.SuspendLayout()
        Me.Panel14.SuspendLayout()
        CType(Me.grdProdList, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsBodyItems, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel15.SuspendLayout()
        CType(Me.grdItems, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.txtCreateID, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtpOrderDate, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'UltraPanel1
        '
        '
        'UltraPanel1.ClientArea
        '
        Me.UltraPanel1.ClientArea.Controls.Add(Me.lblTitle)
        resources.ApplyResources(Me.UltraPanel1, "UltraPanel1")
        Me.UltraPanel1.Name = "UltraPanel1"
        '
        'lblTitle
        '
        Appearance1.BackColor = System.Drawing.Color.Silver
        Appearance1.ForeColor = System.Drawing.Color.White
        resources.ApplyResources(Appearance1, "Appearance1")
        resources.ApplyResources(Appearance1.FontData, "Appearance1.FontData")
        Appearance1.ForceApplyResources = "FontData|"
        Me.lblTitle.Appearance = Appearance1
        resources.ApplyResources(Me.lblTitle, "lblTitle")
        Me.lblTitle.Name = "lblTitle"
        '
        'dsHealItems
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
        UltraDataBand1.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3, UltraDataColumn4, UltraDataColumn5, UltraDataColumn6, UltraDataColumn7, UltraDataColumn8, UltraDataColumn9, UltraDataColumn10, UltraDataColumn11, UltraDataColumn12, UltraDataColumn13, UltraDataColumn14, UltraDataColumn15, UltraDataColumn16})
        Me.dsHealItems.Band.ChildBands.AddRange(New Object() {UltraDataBand1})
        UltraDataColumn17.DataType = GetType(System.Guid)
        UltraDataColumn18.DataType = GetType(System.Guid)
        UltraDataColumn21.DataType = GetType(Integer)
        UltraDataColumn22.DataType = GetType(Integer)
        UltraDataColumn23.DataType = GetType(Integer)
        UltraDataColumn24.DataType = GetType(Integer)
        UltraDataColumn26.DataType = GetType(Date)
        UltraDataColumn35.DataType = GetType(Integer)
        UltraDataColumn38.DataType = GetType(System.Guid)
        UltraDataColumn39.DataType = GetType(System.Guid)
        UltraDataColumn40.DataType = GetType(Integer)
        Me.dsHealItems.Band.Columns.AddRange(New Object() {UltraDataColumn17, UltraDataColumn18, UltraDataColumn19, UltraDataColumn20, UltraDataColumn21, UltraDataColumn22, UltraDataColumn23, UltraDataColumn24, UltraDataColumn25, UltraDataColumn26, UltraDataColumn27, UltraDataColumn28, UltraDataColumn29, UltraDataColumn30, UltraDataColumn31, UltraDataColumn32, UltraDataColumn33, UltraDataColumn34, UltraDataColumn35, UltraDataColumn36, UltraDataColumn37, UltraDataColumn38, UltraDataColumn39, UltraDataColumn40})
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.Panel5)
        Me.GroupBox1.Controls.Add(Me.UltraLabel12)
        Me.GroupBox1.Controls.Add(Me.Panel3)
        Me.GroupBox1.Controls.Add(Me.Panel2)
        Me.GroupBox1.Controls.Add(Me.UltraLabel8)
        Me.GroupBox1.Controls.Add(Me.UltraLabel6)
        Me.GroupBox1.Controls.Add(Me.UltraLabel7)
        Me.GroupBox1.Controls.Add(Me.UltraLabel4)
        Me.GroupBox1.Controls.Add(Me.UltraLabel3)
        Me.GroupBox1.Controls.Add(Me.UltraLabel5)
        Me.GroupBox1.Controls.Add(Me.Panel7)
        Me.GroupBox1.Controls.Add(Me.Panel14)
        Me.GroupBox1.Controls.Add(Me.grdItems)
        Me.GroupBox1.Controls.Add(Me.Panel1)
        resources.ApplyResources(Me.GroupBox1, "GroupBox1")
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.TabStop = False
        '
        'Panel5
        '
        Me.Panel5.Controls.Add(Me.lblOrdNo)
        Me.Panel5.Controls.Add(Me.UltraLabel13)
        resources.ApplyResources(Me.Panel5, "Panel5")
        Me.Panel5.Name = "Panel5"
        '
        'lblOrdNo
        '
        resources.ApplyResources(Appearance2, "Appearance2")
        resources.ApplyResources(Appearance2.FontData, "Appearance2.FontData")
        Appearance2.ForceApplyResources = "FontData|"
        Me.lblOrdNo.Appearance = Appearance2
        resources.ApplyResources(Me.lblOrdNo, "lblOrdNo")
        Me.lblOrdNo.Name = "lblOrdNo"
        '
        'UltraLabel13
        '
        resources.ApplyResources(Appearance3, "Appearance3")
        resources.ApplyResources(Appearance3.FontData, "Appearance3.FontData")
        Appearance3.ForceApplyResources = "FontData|"
        Me.UltraLabel13.Appearance = Appearance3
        resources.ApplyResources(Me.UltraLabel13, "UltraLabel13")
        Me.UltraLabel13.Name = "UltraLabel13"
        '
        'UltraLabel12
        '
        resources.ApplyResources(Appearance4, "Appearance4")
        resources.ApplyResources(Appearance4.FontData, "Appearance4.FontData")
        Appearance4.ForceApplyResources = "FontData|"
        Me.UltraLabel12.Appearance = Appearance4
        resources.ApplyResources(Me.UltraLabel12, "UltraLabel12")
        Me.UltraLabel12.Name = "UltraLabel12"
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.Panel4)
        resources.ApplyResources(Me.Panel3, "Panel3")
        Me.Panel3.Name = "Panel3"
        '
        'Panel4
        '
        Me.Panel4.Controls.Add(Me.txtCommentNoService)
        Me.Panel4.Controls.Add(Me.UltraLabel10)
        Me.Panel4.Controls.Add(Me.rbnNoService)
        Me.Panel4.Controls.Add(Me.rbnYesService)
        Me.Panel4.Controls.Add(Me.UltraLabel11)
        resources.ApplyResources(Me.Panel4, "Panel4")
        Me.Panel4.Name = "Panel4"
        '
        'txtCommentNoService
        '
        Appearance5.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(245, Byte), Integer))
        resources.ApplyResources(Appearance5.FontData, "Appearance5.FontData")
        resources.ApplyResources(Appearance5, "Appearance5")
        Appearance5.ForceApplyResources = "FontData|"
        Me.txtCommentNoService.Appearance = Appearance5
        Me.txtCommentNoService.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(245, Byte), Integer))
        resources.ApplyResources(Me.txtCommentNoService, "txtCommentNoService")
        Me.txtCommentNoService.Name = "txtCommentNoService"
        '
        'UltraLabel10
        '
        resources.ApplyResources(Appearance6, "Appearance6")
        resources.ApplyResources(Appearance6.FontData, "Appearance6.FontData")
        Appearance6.ForceApplyResources = "FontData|"
        Me.UltraLabel10.Appearance = Appearance6
        resources.ApplyResources(Me.UltraLabel10, "UltraLabel10")
        Me.UltraLabel10.Name = "UltraLabel10"
        '
        'rbnNoService
        '
        resources.ApplyResources(Me.rbnNoService, "rbnNoService")
        Me.rbnNoService.Name = "rbnNoService"
        Me.rbnNoService.TabStop = True
        Me.rbnNoService.UseVisualStyleBackColor = True
        '
        'rbnYesService
        '
        resources.ApplyResources(Me.rbnYesService, "rbnYesService")
        Me.rbnYesService.Name = "rbnYesService"
        Me.rbnYesService.TabStop = True
        Me.rbnYesService.UseVisualStyleBackColor = True
        '
        'UltraLabel11
        '
        resources.ApplyResources(Appearance7, "Appearance7")
        resources.ApplyResources(Appearance7.FontData, "Appearance7.FontData")
        Appearance7.ForceApplyResources = "FontData|"
        Me.UltraLabel11.Appearance = Appearance7
        resources.ApplyResources(Me.UltraLabel11, "UltraLabel11")
        Me.UltraLabel11.Name = "UltraLabel11"
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.rbnNoPhoto)
        Me.Panel2.Controls.Add(Me.rbnPhoto)
        Me.Panel2.Controls.Add(Me.UltraLabel9)
        resources.ApplyResources(Me.Panel2, "Panel2")
        Me.Panel2.Name = "Panel2"
        '
        'rbnNoPhoto
        '
        resources.ApplyResources(Me.rbnNoPhoto, "rbnNoPhoto")
        Me.rbnNoPhoto.Name = "rbnNoPhoto"
        Me.rbnNoPhoto.TabStop = True
        Me.rbnNoPhoto.UseVisualStyleBackColor = True
        '
        'rbnPhoto
        '
        resources.ApplyResources(Me.rbnPhoto, "rbnPhoto")
        Me.rbnPhoto.Name = "rbnPhoto"
        Me.rbnPhoto.TabStop = True
        Me.rbnPhoto.UseVisualStyleBackColor = True
        '
        'UltraLabel9
        '
        resources.ApplyResources(Appearance9, "Appearance9")
        resources.ApplyResources(Appearance9.FontData, "Appearance9.FontData")
        Appearance9.ForceApplyResources = "FontData|"
        Me.UltraLabel9.Appearance = Appearance9
        resources.ApplyResources(Me.UltraLabel9, "UltraLabel9")
        Me.UltraLabel9.Name = "UltraLabel9"
        '
        'UltraLabel8
        '
        resources.ApplyResources(Appearance10, "Appearance10")
        resources.ApplyResources(Appearance10.FontData, "Appearance10.FontData")
        Appearance10.ForceApplyResources = "FontData|"
        Me.UltraLabel8.Appearance = Appearance10
        resources.ApplyResources(Me.UltraLabel8, "UltraLabel8")
        Me.UltraLabel8.Name = "UltraLabel8"
        '
        'UltraLabel6
        '
        resources.ApplyResources(Appearance11, "Appearance11")
        resources.ApplyResources(Appearance11.FontData, "Appearance11.FontData")
        Appearance11.ForceApplyResources = "FontData|"
        Me.UltraLabel6.Appearance = Appearance11
        resources.ApplyResources(Me.UltraLabel6, "UltraLabel6")
        Me.UltraLabel6.Name = "UltraLabel6"
        '
        'UltraLabel7
        '
        resources.ApplyResources(Appearance12, "Appearance12")
        resources.ApplyResources(Appearance12.FontData, "Appearance12.FontData")
        Appearance12.ForceApplyResources = "FontData|"
        Me.UltraLabel7.Appearance = Appearance12
        resources.ApplyResources(Me.UltraLabel7, "UltraLabel7")
        Me.UltraLabel7.Name = "UltraLabel7"
        '
        'UltraLabel4
        '
        resources.ApplyResources(Appearance13, "Appearance13")
        resources.ApplyResources(Appearance13.FontData, "Appearance13.FontData")
        Appearance13.ForceApplyResources = "FontData|"
        Me.UltraLabel4.Appearance = Appearance13
        resources.ApplyResources(Me.UltraLabel4, "UltraLabel4")
        Me.UltraLabel4.Name = "UltraLabel4"
        '
        'UltraLabel3
        '
        resources.ApplyResources(Appearance14, "Appearance14")
        resources.ApplyResources(Appearance14.FontData, "Appearance14.FontData")
        Appearance14.ForceApplyResources = "FontData|"
        Me.UltraLabel3.Appearance = Appearance14
        resources.ApplyResources(Me.UltraLabel3, "UltraLabel3")
        Me.UltraLabel3.Name = "UltraLabel3"
        '
        'UltraLabel5
        '
        resources.ApplyResources(Appearance15, "Appearance15")
        resources.ApplyResources(Appearance15.FontData, "Appearance15.FontData")
        Appearance15.ForceApplyResources = "FontData|"
        Me.UltraLabel5.Appearance = Appearance15
        resources.ApplyResources(Me.UltraLabel5, "UltraLabel5")
        Me.UltraLabel5.Name = "UltraLabel5"
        '
        'Panel7
        '
        Me.Panel7.Controls.Add(Me.Panel11)
        Me.Panel7.Controls.Add(Me.Panel10)
        resources.ApplyResources(Me.Panel7, "Panel7")
        Me.Panel7.Name = "Panel7"
        '
        'Panel11
        '
        Me.Panel11.Controls.Add(Me.pnlPayment)
        resources.ApplyResources(Me.Panel11, "Panel11")
        Me.Panel11.Name = "Panel11"
        '
        'pnlPayment
        '
        Me.pnlPayment.Controls.Add(Me.txtMemo)
        Me.pnlPayment.Controls.Add(Me.UltraLabel18)
        Me.pnlPayment.Controls.Add(Me.grdPayments)
        resources.ApplyResources(Me.pnlPayment, "pnlPayment")
        Me.pnlPayment.Name = "pnlPayment"
        '
        'txtMemo
        '
        resources.ApplyResources(Me.txtMemo, "txtMemo")
        Me.txtMemo.Name = "txtMemo"
        Me.txtMemo.Scrollbars = System.Windows.Forms.ScrollBars.Vertical
        '
        'UltraLabel18
        '
        resources.ApplyResources(Appearance16, "Appearance16")
        resources.ApplyResources(Appearance16.FontData, "Appearance16.FontData")
        Appearance16.ForceApplyResources = "FontData|"
        Me.UltraLabel18.Appearance = Appearance16
        resources.ApplyResources(Me.UltraLabel18, "UltraLabel18")
        Me.UltraLabel18.Name = "UltraLabel18"
        '
        'grdPayments
        '
        Me.grdPayments.CalcManager = Me.UltraCalcManager1
        Me.grdPayments.DataSource = Me.bsPayment
        Appearance17.BackColor = System.Drawing.Color.WhiteSmoke
        Appearance17.BackColor2 = System.Drawing.Color.White
        Appearance17.BackHatchStyle = Infragistics.Win.BackHatchStyle.LightHorizontal
        resources.ApplyResources(Appearance17.FontData, "Appearance17.FontData")
        resources.ApplyResources(Appearance17, "Appearance17")
        Appearance17.ForceApplyResources = "FontData|"
        Me.grdPayments.DisplayLayout.Appearance = Appearance17
        UltraGridColumn77.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn77.Header.VisiblePosition = 0
        UltraGridColumn77.Hidden = True
        UltraGridColumn78.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn78.Header.VisiblePosition = 1
        UltraGridColumn78.Hidden = True
        UltraGridColumn79.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn79.Header, "UltraGridColumn79.Header")
        UltraGridColumn79.Header.VisiblePosition = 2
        UltraGridColumn79.Hidden = True
        UltraGridColumn79.ForceApplyResources = "Header"
        UltraGridColumn80.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn80.Header, "UltraGridColumn80.Header")
        UltraGridColumn80.Header.VisiblePosition = 7
        UltraGridColumn80.Width = 91
        UltraGridColumn80.ForceApplyResources = "Header"
        UltraGridColumn81.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn81.Header.VisiblePosition = 8
        UltraGridColumn81.Hidden = True
        UltraGridColumn82.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn82.Header, "UltraGridColumn82.Header")
        UltraGridColumn82.Header.VisiblePosition = 9
        UltraGridColumn82.Width = 102
        UltraGridColumn82.ForceApplyResources = "Header"
        UltraGridColumn83.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn83.Header.VisiblePosition = 11
        UltraGridColumn83.Hidden = True
        UltraGridColumn84.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn84.Header, "UltraGridColumn84.Header")
        UltraGridColumn84.Header.VisiblePosition = 6
        UltraGridColumn84.Width = 75
        UltraGridColumn84.ForceApplyResources = "Header"
        UltraGridColumn85.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn85.Header, "UltraGridColumn85.Header")
        UltraGridColumn85.Header.VisiblePosition = 12
        UltraGridColumn85.ForceApplyResources = "Header"
        resources.ApplyResources(UltraGridColumn86.Header, "UltraGridColumn86.Header")
        UltraGridColumn86.Header.VisiblePosition = 3
        UltraGridColumn86.Hidden = True
        UltraGridColumn86.Width = 71
        UltraGridColumn86.ForceApplyResources = "Header"
        resources.ApplyResources(UltraGridColumn87.Header, "UltraGridColumn87.Header")
        UltraGridColumn87.Header.VisiblePosition = 5
        UltraGridColumn87.Width = 81
        UltraGridColumn87.ForceApplyResources = "Header"
        UltraGridColumn88.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn88.Header.VisiblePosition = 13
        UltraGridColumn88.Hidden = True
        UltraGridColumn89.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn89.Header, "UltraGridColumn89.Header")
        UltraGridColumn89.Header.VisiblePosition = 10
        UltraGridColumn89.Width = 72
        UltraGridColumn89.ForceApplyResources = "Header"
        UltraGridColumn90.Formula = "if( [invoice_type]=""2"" , ""二聯式"" , if( [invoice_type]=""3"" , ""三聯式"" , """" ) )"
        resources.ApplyResources(UltraGridColumn90.Header, "UltraGridColumn90.Header")
        UltraGridColumn90.Header.VisiblePosition = 4
        UltraGridColumn90.Width = 64
        UltraGridColumn90.ForceApplyResources = "Header"
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn77, UltraGridColumn78, UltraGridColumn79, UltraGridColumn80, UltraGridColumn81, UltraGridColumn82, UltraGridColumn83, UltraGridColumn84, UltraGridColumn85, UltraGridColumn86, UltraGridColumn87, UltraGridColumn88, UltraGridColumn89, UltraGridColumn90})
        UltraGridBand1.Override.AllowAddNew = Infragistics.Win.UltraWinGrid.AllowAddNew.Yes
        UltraGridBand1.Override.AllowDelete = Infragistics.Win.DefaultableBoolean.[False]
        UltraGridBand1.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        resources.ApplyResources(Appearance121.FontData, "Appearance121.FontData")
        Appearance121.ForceApplyResources = "FontData"
        UltraGridBand1.Override.HeaderAppearance = Appearance121
        UltraGridBand1.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[True]
        UltraGridBand1.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
        Me.grdPayments.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Me.grdPayments.DisplayLayout.InterBandSpacing = 10
        Me.grdPayments.DisplayLayout.Override.BorderStyleHeader = Infragistics.Win.UIElementBorderStyle.Etched
        Me.grdPayments.DisplayLayout.Override.BorderStyleRowSelector = Infragistics.Win.UIElementBorderStyle.Solid
        Appearance19.BackColor = System.Drawing.Color.Transparent
        resources.ApplyResources(Appearance19.FontData, "Appearance19.FontData")
        resources.ApplyResources(Appearance19, "Appearance19")
        Appearance19.ForceApplyResources = "FontData|"
        Me.grdPayments.DisplayLayout.Override.CardAreaAppearance = Appearance19
        Appearance20.BackColor = System.Drawing.Color.LightYellow
        Appearance20.BackColor2 = System.Drawing.Color.PaleGoldenrod
        Appearance20.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance20.FontData, "Appearance20.FontData")
        resources.ApplyResources(Appearance20, "Appearance20")
        Appearance20.ForceApplyResources = "FontData|"
        Me.grdPayments.DisplayLayout.Override.CellAppearance = Appearance20
        Me.grdPayments.DisplayLayout.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        Appearance21.BackColor = System.Drawing.Color.MediumOrchid
        Appearance21.BackColor2 = System.Drawing.Color.Indigo
        Appearance21.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance21.FontData, "Appearance21.FontData")
        Appearance21.ForeColor = System.Drawing.Color.WhiteSmoke
        Appearance21.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        resources.ApplyResources(Appearance21, "Appearance21")
        Appearance21.ForceApplyResources = "FontData|"
        Me.grdPayments.DisplayLayout.Override.HeaderAppearance = Appearance21
        Appearance22.BackColor = System.Drawing.Color.Transparent
        Appearance22.ForeColor = System.Drawing.Color.Indigo
        resources.ApplyResources(Appearance22.FontData, "Appearance22.FontData")
        resources.ApplyResources(Appearance22, "Appearance22")
        Appearance22.ForceApplyResources = "FontData|"
        Me.grdPayments.DisplayLayout.Override.RowSelectorAppearance = Appearance22
        Me.grdPayments.DisplayLayout.Override.RowSelectorWidth = 10
        Me.grdPayments.DisplayLayout.Override.RowSpacingAfter = 3
        Me.grdPayments.DisplayLayout.Override.RowSpacingBefore = 3
        Appearance23.BackColor = System.Drawing.Color.Indigo
        Appearance23.BackGradientStyle = Infragistics.Win.GradientStyle.None
        Appearance23.BackHatchStyle = Infragistics.Win.BackHatchStyle.None
        Appearance23.ForeColor = System.Drawing.Color.WhiteSmoke
        resources.ApplyResources(Appearance23.FontData, "Appearance23.FontData")
        resources.ApplyResources(Appearance23, "Appearance23")
        Appearance23.ForceApplyResources = "FontData|"
        Me.grdPayments.DisplayLayout.Override.SelectedRowAppearance = Appearance23
        Me.grdPayments.DisplayLayout.RowConnectorColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.grdPayments.DisplayLayout.RowConnectorStyle = Infragistics.Win.UltraWinGrid.RowConnectorStyle.Solid
        Me.grdPayments.DisplayLayout.ViewStyle = Infragistics.Win.UltraWinGrid.ViewStyle.SingleBand
        resources.ApplyResources(Me.grdPayments, "grdPayments")
        Me.grdPayments.Name = "grdPayments"
        '
        'UltraCalcManager1
        '
        Me.UltraCalcManager1.ContainingControl = Me
        '
        'bsPayment
        '
        UltraDataColumn41.DataType = GetType(System.Guid)
        UltraDataColumn44.DataType = GetType(Integer)
        UltraDataColumn46.DataType = GetType(Date)
        Me.bsPayment.Band.Columns.AddRange(New Object() {UltraDataColumn41, UltraDataColumn42, UltraDataColumn43, UltraDataColumn44, UltraDataColumn45, UltraDataColumn46, UltraDataColumn47, UltraDataColumn48, UltraDataColumn49, UltraDataColumn50, UltraDataColumn51, UltraDataColumn52, UltraDataColumn53})
        '
        'Panel10
        '
        Me.Panel10.Controls.Add(Me.cbxIsPaidOff)
        Me.Panel10.Controls.Add(Me.Panel9)
        Me.Panel10.Controls.Add(Me.Panel8)
        Me.Panel10.Controls.Add(Me.Panel6)
        resources.ApplyResources(Me.Panel10, "Panel10")
        Me.Panel10.Name = "Panel10"
        '
        'cbxIsPaidOff
        '
        resources.ApplyResources(Appearance31.FontData, "Appearance31.FontData")
        resources.ApplyResources(Appearance31, "Appearance31")
        Appearance31.ForceApplyResources = "FontData|"
        Me.cbxIsPaidOff.Appearance = Appearance31
        resources.ApplyResources(Me.cbxIsPaidOff, "cbxIsPaidOff")
        Me.cbxIsPaidOff.Name = "cbxIsPaidOff"
        '
        'Panel9
        '
        Me.Panel9.Controls.Add(Me.UltraLabel16)
        Me.Panel9.Controls.Add(Me.txtBalance)
        resources.ApplyResources(Me.Panel9, "Panel9")
        Me.Panel9.Name = "Panel9"
        '
        'UltraLabel16
        '
        resources.ApplyResources(Appearance32, "Appearance32")
        resources.ApplyResources(Appearance32.FontData, "Appearance32.FontData")
        Appearance32.ForceApplyResources = "FontData|"
        Me.UltraLabel16.Appearance = Appearance32
        resources.ApplyResources(Me.UltraLabel16, "UltraLabel16")
        Me.UltraLabel16.Name = "UltraLabel16"
        '
        'txtBalance
        '
        resources.ApplyResources(Appearance33, "Appearance33")
        resources.ApplyResources(Appearance33.FontData, "Appearance33.FontData")
        Appearance33.ForceApplyResources = "FontData|"
        Me.txtBalance.Appearance = Appearance33
        resources.ApplyResources(Me.txtBalance, "txtBalance")
        Me.txtBalance.Name = "txtBalance"
        '
        'Panel8
        '
        Me.Panel8.Controls.Add(Me.UltraLabel15)
        Me.Panel8.Controls.Add(Me.txtPaidAmount)
        resources.ApplyResources(Me.Panel8, "Panel8")
        Me.Panel8.Name = "Panel8"
        '
        'UltraLabel15
        '
        resources.ApplyResources(Appearance34, "Appearance34")
        resources.ApplyResources(Appearance34.FontData, "Appearance34.FontData")
        Appearance34.ForceApplyResources = "FontData|"
        Me.UltraLabel15.Appearance = Appearance34
        resources.ApplyResources(Me.UltraLabel15, "UltraLabel15")
        Me.UltraLabel15.Name = "UltraLabel15"
        '
        'txtPaidAmount
        '
        resources.ApplyResources(Appearance35, "Appearance35")
        resources.ApplyResources(Appearance35.FontData, "Appearance35.FontData")
        Appearance35.ForceApplyResources = "FontData|"
        Me.txtPaidAmount.Appearance = Appearance35
        resources.ApplyResources(Me.txtPaidAmount, "txtPaidAmount")
        Me.txtPaidAmount.Name = "txtPaidAmount"
        Me.txtPaidAmount.Tag = "0"
        '
        'Panel6
        '
        Me.Panel6.Controls.Add(Me.UltraLabel14)
        Me.Panel6.Controls.Add(Me.lblTotalPrice)
        resources.ApplyResources(Me.Panel6, "Panel6")
        Me.Panel6.Name = "Panel6"
        '
        'UltraLabel14
        '
        resources.ApplyResources(Appearance36, "Appearance36")
        resources.ApplyResources(Appearance36.FontData, "Appearance36.FontData")
        Appearance36.ForceApplyResources = "FontData|"
        Me.UltraLabel14.Appearance = Appearance36
        resources.ApplyResources(Me.UltraLabel14, "UltraLabel14")
        Me.UltraLabel14.Name = "UltraLabel14"
        '
        'lblTotalPrice
        '
        resources.ApplyResources(Appearance37, "Appearance37")
        resources.ApplyResources(Appearance37.FontData, "Appearance37.FontData")
        Appearance37.ForceApplyResources = "FontData|"
        Me.lblTotalPrice.Appearance = Appearance37
        resources.ApplyResources(Me.lblTotalPrice, "lblTotalPrice")
        Me.lblTotalPrice.Name = "lblTotalPrice"
        '
        'Panel14
        '
        Me.Panel14.Controls.Add(Me.grdProdList)
        Me.Panel14.Controls.Add(Me.Panel15)
        resources.ApplyResources(Me.Panel14, "Panel14")
        Me.Panel14.Name = "Panel14"
        '
        'grdProdList
        '
        Me.grdProdList.CalcManager = Me.UltraCalcManager1
        Me.grdProdList.DataSource = Me.dsBodyItems
        Appearance38.BackColor = System.Drawing.SystemColors.ControlLight
        Appearance38.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance38.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance38.FontData, "Appearance38.FontData")
        resources.ApplyResources(Appearance38, "Appearance38")
        Appearance38.ForceApplyResources = "FontData|"
        Me.grdProdList.DisplayLayout.Appearance = Appearance38
        UltraGridColumn91.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance122.FontData, "Appearance122.FontData")
        Appearance122.ForceApplyResources = "FontData"
        UltraGridColumn91.CellAppearance = Appearance122
        UltraGridColumn91.Header.VisiblePosition = 0
        UltraGridColumn91.Hidden = True
        UltraGridColumn92.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn92.Header, "UltraGridColumn92.Header")
        UltraGridColumn92.Header.VisiblePosition = 1
        UltraGridColumn92.Hidden = True
        UltraGridColumn92.ForceApplyResources = "Header"
        UltraGridColumn93.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn93.Header, "UltraGridColumn93.Header")
        UltraGridColumn93.Header.VisiblePosition = 2
        UltraGridColumn93.Width = 93
        UltraGridColumn93.ForceApplyResources = "Header"
        UltraGridColumn94.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance123, "Appearance123")
        Appearance123.ForceApplyResources = ""
        UltraGridColumn94.Header.Appearance = Appearance123
        resources.ApplyResources(UltraGridColumn94.Header, "UltraGridColumn94.Header")
        UltraGridColumn94.Header.VisiblePosition = 3
        UltraGridColumn94.Width = 209
        UltraGridColumn94.ForceApplyResources = "Header"
        UltraGridColumn95.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance124, "Appearance124")
        Appearance124.ForceApplyResources = ""
        UltraGridColumn95.Header.Appearance = Appearance124
        resources.ApplyResources(UltraGridColumn95.Header, "UltraGridColumn95.Header")
        UltraGridColumn95.Header.VisiblePosition = 4
        UltraGridColumn95.Width = 108
        UltraGridColumn95.ForceApplyResources = "Header"
        UltraGridColumn96.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance125, "Appearance125")
        Appearance125.ForceApplyResources = ""
        UltraGridColumn96.Header.Appearance = Appearance125
        resources.ApplyResources(UltraGridColumn96.Header, "UltraGridColumn96.Header")
        UltraGridColumn96.Header.VisiblePosition = 5
        UltraGridColumn96.Width = 68
        UltraGridColumn96.ForceApplyResources = "Header"
        UltraGridColumn97.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance126, "Appearance126")
        Appearance126.ForceApplyResources = ""
        UltraGridColumn97.CellAppearance = Appearance126
        resources.ApplyResources(Appearance127, "Appearance127")
        Appearance127.ForceApplyResources = ""
        UltraGridColumn97.Header.Appearance = Appearance127
        resources.ApplyResources(UltraGridColumn97.Header, "UltraGridColumn97.Header")
        UltraGridColumn97.Header.VisiblePosition = 12
        UltraGridColumn97.Width = 57
        UltraGridColumn97.ForceApplyResources = "Header"
        UltraGridColumn98.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance128, "Appearance128")
        Appearance128.ForceApplyResources = ""
        UltraGridColumn98.CellAppearance = Appearance128
        resources.ApplyResources(UltraGridColumn98, "UltraGridColumn98")
        resources.ApplyResources(Appearance129, "Appearance129")
        Appearance129.ForceApplyResources = ""
        UltraGridColumn98.Header.Appearance = Appearance129
        resources.ApplyResources(UltraGridColumn98.Header, "UltraGridColumn98.Header")
        UltraGridColumn98.Header.VisiblePosition = 9
        UltraGridColumn98.Hidden = True
        UltraGridColumn98.Width = 88
        UltraGridColumn98.ForceApplyResources = "|Header"
        UltraGridColumn99.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance130, "Appearance130")
        Appearance130.ForceApplyResources = ""
        UltraGridColumn99.CellAppearance = Appearance130
        resources.ApplyResources(UltraGridColumn99, "UltraGridColumn99")
        UltraGridColumn99.Formula = "[qty] * [unit_price" & Global.Microsoft.VisualBasic.ChrW(9) & "]"
        resources.ApplyResources(Appearance131, "Appearance131")
        Appearance131.ForceApplyResources = ""
        UltraGridColumn99.Header.Appearance = Appearance131
        resources.ApplyResources(UltraGridColumn99.Header, "UltraGridColumn99.Header")
        UltraGridColumn99.Header.VisiblePosition = 13
        UltraGridColumn99.Width = 88
        UltraGridColumn99.ForceApplyResources = "|Header"
        UltraGridColumn100.Header.VisiblePosition = 14
        UltraGridColumn100.Hidden = True
        resources.ApplyResources(UltraGridColumn101.Header, "UltraGridColumn101.Header")
        UltraGridColumn101.Header.VisiblePosition = 15
        UltraGridColumn101.Hidden = True
        UltraGridColumn101.ForceApplyResources = "Header"
        resources.ApplyResources(Appearance132, "Appearance132")
        Appearance132.ForceApplyResources = ""
        UltraGridColumn102.CellAppearance = Appearance132
        resources.ApplyResources(Appearance133, "Appearance133")
        Appearance133.ForceApplyResources = ""
        UltraGridColumn102.Header.Appearance = Appearance133
        resources.ApplyResources(UltraGridColumn102.Header, "UltraGridColumn102.Header")
        UltraGridColumn102.Header.VisiblePosition = 11
        UltraGridColumn102.Hidden = True
        UltraGridColumn102.Width = 102
        UltraGridColumn102.ForceApplyResources = "Header"
        UltraGridColumn103.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance134, "Appearance134")
        Appearance134.ForceApplyResources = ""
        UltraGridColumn103.CellAppearance = Appearance134
        resources.ApplyResources(Appearance135, "Appearance135")
        Appearance135.ForceApplyResources = ""
        UltraGridColumn103.Header.Appearance = Appearance135
        resources.ApplyResources(UltraGridColumn103.Header, "UltraGridColumn103.Header")
        UltraGridColumn103.Header.VisiblePosition = 6
        UltraGridColumn103.Hidden = True
        UltraGridColumn103.ForceApplyResources = "Header"
        UltraGridColumn104.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance136, "Appearance136")
        Appearance136.ForceApplyResources = ""
        UltraGridColumn104.CellAppearance = Appearance136
        resources.ApplyResources(UltraGridColumn104, "UltraGridColumn104")
        resources.ApplyResources(Appearance137, "Appearance137")
        Appearance137.ForceApplyResources = ""
        UltraGridColumn104.Header.Appearance = Appearance137
        resources.ApplyResources(UltraGridColumn104.Header, "UltraGridColumn104.Header")
        UltraGridColumn104.Header.VisiblePosition = 10
        UltraGridColumn104.Width = 84
        UltraGridColumn104.ForceApplyResources = "|Header"
        UltraGridColumn105.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        Appearance138.Image = Global.Clinic13.My.Resources.Resources.zoom_32x32
        Appearance138.ImageHAlign = Infragistics.Win.HAlign.Center
        Appearance138.ImageVAlign = Infragistics.Win.VAlign.Middle
        UltraGridColumn105.CellButtonAppearance = Appearance138
        resources.ApplyResources(Appearance139, "Appearance139")
        Appearance139.ForceApplyResources = ""
        UltraGridColumn105.Header.Appearance = Appearance139
        resources.ApplyResources(UltraGridColumn105.Header, "UltraGridColumn105.Header")
        UltraGridColumn105.Header.VisiblePosition = 16
        UltraGridColumn105.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.Button
        UltraGridColumn105.Width = 59
        UltraGridColumn105.ForceApplyResources = "Header"
        UltraGridColumn106.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        UltraGridColumn106.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance140.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(204, Byte), Integer))
        resources.ApplyResources(Appearance140, "Appearance140")
        Appearance140.ForceApplyResources = ""
        UltraGridColumn106.CellButtonAppearance = Appearance140
        UltraGridColumn106.Formula = "if( [is_claimed] , ""已領取"" , ""未領取"" )"
        resources.ApplyResources(UltraGridColumn106.Header, "UltraGridColumn106.Header")
        UltraGridColumn106.Header.VisiblePosition = 17
        UltraGridColumn106.Hidden = True
        UltraGridColumn106.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.Button
        UltraGridColumn106.ForceApplyResources = "Header"
        resources.ApplyResources(Appearance141, "Appearance141")
        Appearance141.ForceApplyResources = ""
        UltraGridColumn107.CellAppearance = Appearance141
        UltraGridColumn107.Formula = "if( [price_type]=""M"" , ""會員價"" ,if( [price_type]=""N"" , ""非會員價"" ,if( [price_type]=""S""" &
    " , ""員工價"" ,if( [price_type]=""P"" , ""公關價"" ,""""))))"
        resources.ApplyResources(Appearance142, "Appearance142")
        Appearance142.ForceApplyResources = ""
        UltraGridColumn107.Header.Appearance = Appearance142
        resources.ApplyResources(UltraGridColumn107.Header, "UltraGridColumn107.Header")
        UltraGridColumn107.Header.VisiblePosition = 8
        UltraGridColumn107.Width = 72
        UltraGridColumn107.ForceApplyResources = "Header"
        UltraGridColumn108.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance143, "Appearance143")
        Appearance143.ForceApplyResources = ""
        UltraGridColumn108.CellAppearance = Appearance143
        UltraGridColumn108.Formula = "if([sale_type]=""S"",""銷售"",if([sale_type]=""P"",""公關"",if([sale_type]=""F"",""贈送"",if([sale_" &
    "type]=""E"",""自費"",""""))))"
        resources.ApplyResources(Appearance144, "Appearance144")
        Appearance144.ForceApplyResources = ""
        UltraGridColumn108.Header.Appearance = Appearance144
        resources.ApplyResources(UltraGridColumn108.Header, "UltraGridColumn108.Header")
        UltraGridColumn108.Header.VisiblePosition = 7
        UltraGridColumn108.Width = 78
        UltraGridColumn108.ForceApplyResources = "Header"
        UltraGridBand2.Columns.AddRange(New Object() {UltraGridColumn91, UltraGridColumn92, UltraGridColumn93, UltraGridColumn94, UltraGridColumn95, UltraGridColumn96, UltraGridColumn97, UltraGridColumn98, UltraGridColumn99, UltraGridColumn100, UltraGridColumn101, UltraGridColumn102, UltraGridColumn103, UltraGridColumn104, UltraGridColumn105, UltraGridColumn106, UltraGridColumn107, UltraGridColumn108})
        UltraGridBand2.Override.AllowDelete = Infragistics.Win.DefaultableBoolean.[False]
        resources.ApplyResources(Appearance145.FontData, "Appearance145.FontData")
        Appearance145.ForceApplyResources = "FontData"
        UltraGridBand2.Override.CellAppearance = Appearance145
        UltraGridBand2.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        resources.ApplyResources(Appearance146.FontData, "Appearance146.FontData")
        Appearance146.ForceApplyResources = "FontData"
        UltraGridBand2.Override.HeaderAppearance = Appearance146
        UltraGridBand2.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[True]
        UltraGridBand2.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
        Me.grdProdList.DisplayLayout.BandsSerializer.Add(UltraGridBand2)
        Me.grdProdList.DisplayLayout.InterBandSpacing = 10
        Appearance62.BackColor = System.Drawing.Color.Transparent
        resources.ApplyResources(Appearance62.FontData, "Appearance62.FontData")
        resources.ApplyResources(Appearance62, "Appearance62")
        Appearance62.ForceApplyResources = "FontData|"
        Me.grdProdList.DisplayLayout.Override.CardAreaAppearance = Appearance62
        Appearance63.BackColor = System.Drawing.SystemColors.Control
        Appearance63.BackColor2 = System.Drawing.SystemColors.ControlLightLight
        Appearance63.BackGradientStyle = Infragistics.Win.GradientStyle.VerticalBump
        resources.ApplyResources(Appearance63.FontData, "Appearance63.FontData")
        resources.ApplyResources(Appearance63, "Appearance63")
        Appearance63.ForceApplyResources = "FontData|"
        Me.grdProdList.DisplayLayout.Override.CellAppearance = Appearance63
        Appearance64.BackColor = System.Drawing.SystemColors.Control
        Appearance64.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance64.BackGradientStyle = Infragistics.Win.GradientStyle.VerticalBump
        Appearance64.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        resources.ApplyResources(Appearance64.FontData, "Appearance64.FontData")
        resources.ApplyResources(Appearance64, "Appearance64")
        Appearance64.ForceApplyResources = "FontData|"
        Me.grdProdList.DisplayLayout.Override.HeaderAppearance = Appearance64
        Appearance65.ForeColor = System.Drawing.SystemColors.ActiveCaption
        resources.ApplyResources(Appearance65.FontData, "Appearance65.FontData")
        resources.ApplyResources(Appearance65, "Appearance65")
        Appearance65.ForceApplyResources = "FontData|"
        Me.grdProdList.DisplayLayout.Override.RowSelectorAppearance = Appearance65
        Appearance66.BackColor = System.Drawing.SystemColors.InactiveCaption
        Appearance66.BackColor2 = System.Drawing.SystemColors.ActiveCaption
        Appearance66.BackGradientStyle = Infragistics.Win.GradientStyle.VerticalBump
        resources.ApplyResources(Appearance66.FontData, "Appearance66.FontData")
        resources.ApplyResources(Appearance66, "Appearance66")
        Appearance66.ForceApplyResources = "FontData|"
        Me.grdProdList.DisplayLayout.Override.SelectedRowAppearance = Appearance66
        Me.grdProdList.DisplayLayout.RowConnectorColor = System.Drawing.SystemColors.ControlDarkDark
        Me.grdProdList.DisplayLayout.RowConnectorStyle = Infragistics.Win.UltraWinGrid.RowConnectorStyle.Dashed
        resources.ApplyResources(Me.grdProdList, "grdProdList")
        Me.grdProdList.Name = "grdProdList"
        '
        'dsBodyItems
        '
        UltraDataColumn54.DataType = GetType(System.Guid)
        UltraDataColumn60.DataType = GetType(Integer)
        UltraDataColumn61.DataType = GetType(Double)
        UltraDataColumn62.DataType = GetType(Double)
        UltraDataColumn64.DataType = GetType(Boolean)
        UltraDataColumn67.DataType = GetType(Integer)
        Me.dsBodyItems.Band.Columns.AddRange(New Object() {UltraDataColumn54, UltraDataColumn55, UltraDataColumn56, UltraDataColumn57, UltraDataColumn58, UltraDataColumn59, UltraDataColumn60, UltraDataColumn61, UltraDataColumn62, UltraDataColumn63, UltraDataColumn64, UltraDataColumn65, UltraDataColumn66, UltraDataColumn67})
        Me.dsBodyItems.Band.Key = "ord020_items"
        '
        'Panel15
        '
        Me.Panel15.Controls.Add(Me.UltraLabel24)
        resources.ApplyResources(Me.Panel15, "Panel15")
        Me.Panel15.Name = "Panel15"
        '
        'UltraLabel24
        '
        resources.ApplyResources(Appearance67, "Appearance67")
        resources.ApplyResources(Appearance67.FontData, "Appearance67.FontData")
        Appearance67.ForceApplyResources = "FontData|"
        Me.UltraLabel24.Appearance = Appearance67
        resources.ApplyResources(Me.UltraLabel24, "UltraLabel24")
        Me.UltraLabel24.Name = "UltraLabel24"
        '
        'grdItems
        '
        Me.grdItems.CalcManager = Me.UltraCalcManager1
        Me.grdItems.DataSource = Me.dsHealItems
        Appearance70.BackColor = System.Drawing.SystemColors.ControlLight
        Appearance70.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance70.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance70.FontData, "Appearance70.FontData")
        resources.ApplyResources(Appearance70, "Appearance70")
        Appearance70.ForceApplyResources = "FontData|"
        Me.grdItems.DisplayLayout.Appearance = Appearance70
        UltraGridColumn109.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn109.Header.VisiblePosition = 0
        UltraGridColumn109.Hidden = True
        UltraGridColumn110.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn110.Header.VisiblePosition = 1
        UltraGridColumn110.Hidden = True
        UltraGridColumn111.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance147, "Appearance147")
        Appearance147.ForceApplyResources = ""
        UltraGridColumn111.CellAppearance = Appearance147
        resources.ApplyResources(Appearance148, "Appearance148")
        Appearance148.ForceApplyResources = ""
        UltraGridColumn111.Header.Appearance = Appearance148
        resources.ApplyResources(UltraGridColumn111.Header, "UltraGridColumn111.Header")
        UltraGridColumn111.Header.VisiblePosition = 3
        UltraGridColumn111.Width = 85
        UltraGridColumn111.ForceApplyResources = "Header"
        UltraGridColumn112.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn112.Header.VisiblePosition = 5
        UltraGridColumn112.Hidden = True
        UltraGridColumn113.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance149, "Appearance149")
        Appearance149.ForceApplyResources = ""
        UltraGridColumn113.CellAppearance = Appearance149
        resources.ApplyResources(Appearance150, "Appearance150")
        Appearance150.ForceApplyResources = ""
        UltraGridColumn113.Header.Appearance = Appearance150
        resources.ApplyResources(UltraGridColumn113.Header, "UltraGridColumn113.Header")
        UltraGridColumn113.Header.VisiblePosition = 8
        UltraGridColumn113.Width = 47
        UltraGridColumn113.ForceApplyResources = "Header"
        UltraGridColumn114.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance151, "Appearance151")
        Appearance151.ForceApplyResources = ""
        UltraGridColumn114.CellAppearance = Appearance151
        resources.ApplyResources(Appearance152, "Appearance152")
        Appearance152.ForceApplyResources = ""
        UltraGridColumn114.Header.Appearance = Appearance152
        resources.ApplyResources(UltraGridColumn114.Header, "UltraGridColumn114.Header")
        UltraGridColumn114.Header.VisiblePosition = 9
        UltraGridColumn114.Width = 72
        UltraGridColumn114.ForceApplyResources = "Header"
        UltraGridColumn115.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance153, "Appearance153")
        Appearance153.ForceApplyResources = ""
        UltraGridColumn115.CellAppearance = Appearance153
        resources.ApplyResources(UltraGridColumn115, "UltraGridColumn115")
        resources.ApplyResources(Appearance154, "Appearance154")
        Appearance154.ForceApplyResources = ""
        UltraGridColumn115.Header.Appearance = Appearance154
        resources.ApplyResources(UltraGridColumn115.Header, "UltraGridColumn115.Header")
        UltraGridColumn115.Header.VisiblePosition = 12
        UltraGridColumn115.Hidden = True
        UltraGridColumn115.Width = 68
        UltraGridColumn115.ForceApplyResources = "|Header"
        UltraGridColumn116.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance155, "Appearance155")
        Appearance155.ForceApplyResources = ""
        UltraGridColumn116.CellAppearance = Appearance155
        resources.ApplyResources(UltraGridColumn116, "UltraGridColumn116")
        resources.ApplyResources(Appearance156, "Appearance156")
        Appearance156.ForceApplyResources = ""
        UltraGridColumn116.Header.Appearance = Appearance156
        resources.ApplyResources(UltraGridColumn116.Header, "UltraGridColumn116.Header")
        UltraGridColumn116.Header.VisiblePosition = 13
        UltraGridColumn116.Width = 70
        UltraGridColumn116.ForceApplyResources = "|Header"
        UltraGridColumn117.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn117.Header.VisiblePosition = 14
        UltraGridColumn117.Hidden = True
        UltraGridColumn118.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn118.Header.VisiblePosition = 15
        UltraGridColumn118.Hidden = True
        UltraGridColumn119.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance157, "Appearance157")
        Appearance157.ForceApplyResources = ""
        UltraGridColumn119.CellAppearance = Appearance157
        resources.ApplyResources(Appearance158, "Appearance158")
        Appearance158.ForceApplyResources = ""
        UltraGridColumn119.Header.Appearance = Appearance158
        resources.ApplyResources(UltraGridColumn119.Header, "UltraGridColumn119.Header")
        UltraGridColumn119.Header.VisiblePosition = 7
        UltraGridColumn119.Width = 205
        UltraGridColumn119.ForceApplyResources = "Header"
        UltraGridColumn120.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn120.Header, "UltraGridColumn120.Header")
        UltraGridColumn120.Header.VisiblePosition = 2
        UltraGridColumn120.Width = 72
        UltraGridColumn120.ForceApplyResources = "Header"
        UltraGridColumn121.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance159, "Appearance159")
        Appearance159.ForceApplyResources = ""
        UltraGridColumn121.CellAppearance = Appearance159
        resources.ApplyResources(Appearance160, "Appearance160")
        Appearance160.ForceApplyResources = ""
        UltraGridColumn121.Header.Appearance = Appearance160
        resources.ApplyResources(UltraGridColumn121.Header, "UltraGridColumn121.Header")
        UltraGridColumn121.Header.VisiblePosition = 4
        UltraGridColumn121.Hidden = True
        UltraGridColumn121.Width = 98
        UltraGridColumn121.ForceApplyResources = "Header"
        UltraGridColumn122.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance161, "Appearance161")
        Appearance161.ForceApplyResources = ""
        UltraGridColumn122.CellAppearance = Appearance161
        resources.ApplyResources(Appearance162, "Appearance162")
        Appearance162.ForceApplyResources = ""
        UltraGridColumn122.Header.Appearance = Appearance162
        resources.ApplyResources(UltraGridColumn122.Header, "UltraGridColumn122.Header")
        UltraGridColumn122.Header.VisiblePosition = 6
        UltraGridColumn122.Hidden = True
        UltraGridColumn122.Width = 109
        UltraGridColumn122.ForceApplyResources = "Header"
        UltraGridColumn123.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn123.Header.VisiblePosition = 16
        UltraGridColumn123.Hidden = True
        UltraGridColumn124.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn124.Header.VisiblePosition = 17
        UltraGridColumn124.Hidden = True
        UltraGridColumn125.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn125.Header.VisiblePosition = 18
        UltraGridColumn125.Hidden = True
        resources.ApplyResources(UltraGridColumn126.Header, "UltraGridColumn126.Header")
        UltraGridColumn126.Header.VisiblePosition = 20
        UltraGridColumn126.Hidden = True
        UltraGridColumn126.Width = 88
        UltraGridColumn126.ForceApplyResources = "Header"
        UltraGridColumn127.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance163, "Appearance163")
        Appearance163.ForceApplyResources = ""
        UltraGridColumn127.CellAppearance = Appearance163
        resources.ApplyResources(UltraGridColumn127, "UltraGridColumn127")
        UltraGridColumn127.Formula = "[sale_price] - [discount]"
        resources.ApplyResources(Appearance164, "Appearance164")
        Appearance164.ForceApplyResources = ""
        UltraGridColumn127.Header.Appearance = Appearance164
        resources.ApplyResources(UltraGridColumn127.Header, "UltraGridColumn127.Header")
        UltraGridColumn127.Header.VisiblePosition = 19
        UltraGridColumn127.Width = 73
        UltraGridColumn127.ForceApplyResources = "|Header"
        UltraGridColumn128.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn128.Header, "UltraGridColumn128.Header")
        UltraGridColumn128.Header.VisiblePosition = 21
        UltraGridColumn128.Hidden = True
        UltraGridColumn128.ForceApplyResources = "Header"
        UltraGridColumn129.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        UltraGridColumn129.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance165.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(221, Byte), Integer), CType(CType(221, Byte), Integer))
        Appearance165.Image = Global.Clinic13.My.Resources.Resources.camera2
        resources.ApplyResources(Appearance165, "Appearance165")
        Appearance165.ForceApplyResources = ""
        UltraGridColumn129.CellButtonAppearance = Appearance165
        resources.ApplyResources(Appearance166, "Appearance166")
        Appearance166.ForceApplyResources = ""
        UltraGridColumn129.Header.Appearance = Appearance166
        resources.ApplyResources(UltraGridColumn129.Header, "UltraGridColumn129.Header")
        UltraGridColumn129.Header.VisiblePosition = 22
        UltraGridColumn129.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.Button
        UltraGridColumn129.Width = 76
        UltraGridColumn129.ForceApplyResources = "Header"
        UltraGridColumn130.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn130.Header.VisiblePosition = 23
        UltraGridColumn130.Hidden = True
        UltraGridColumn131.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn131.Header.VisiblePosition = 24
        UltraGridColumn131.Hidden = True
        UltraGridColumn132.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance167, "Appearance167")
        Appearance167.ForceApplyResources = ""
        UltraGridColumn132.CellAppearance = Appearance167
        resources.ApplyResources(Appearance168, "Appearance168")
        Appearance168.ForceApplyResources = ""
        UltraGridColumn132.Header.Appearance = Appearance168
        resources.ApplyResources(UltraGridColumn132.Header, "UltraGridColumn132.Header")
        UltraGridColumn132.Header.VisiblePosition = 11
        UltraGridColumn132.Width = 74
        UltraGridColumn132.ForceApplyResources = "Header"
        UltraGridColumn133.Header.VisiblePosition = 25
        UltraGridColumn134.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn134.Formula = "if([sale_type]=""S"",""銷售"",if([sale_type]=""P"",""公關"",if([sale_type]=""F"",""贈送"",if([sale_" &
    "type]=""E"",""自費"",""""))))"
        resources.ApplyResources(UltraGridColumn134.Header, "UltraGridColumn134.Header")
        UltraGridColumn134.Header.VisiblePosition = 10
        UltraGridColumn134.Width = 72
        UltraGridColumn134.ForceApplyResources = "Header"
        UltraGridBand3.Columns.AddRange(New Object() {UltraGridColumn109, UltraGridColumn110, UltraGridColumn111, UltraGridColumn112, UltraGridColumn113, UltraGridColumn114, UltraGridColumn115, UltraGridColumn116, UltraGridColumn117, UltraGridColumn118, UltraGridColumn119, UltraGridColumn120, UltraGridColumn121, UltraGridColumn122, UltraGridColumn123, UltraGridColumn124, UltraGridColumn125, UltraGridColumn126, UltraGridColumn127, UltraGridColumn128, UltraGridColumn129, UltraGridColumn130, UltraGridColumn131, UltraGridColumn132, UltraGridColumn133, UltraGridColumn134})
        resources.ApplyResources(Appearance169.FontData, "Appearance169.FontData")
        Appearance169.ForceApplyResources = "FontData"
        UltraGridBand3.Override.CellAppearance = Appearance169
        resources.ApplyResources(Appearance170.FontData, "Appearance170.FontData")
        Appearance170.ForceApplyResources = "FontData"
        UltraGridBand3.Override.HeaderAppearance = Appearance170
        UltraGridColumn135.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn135.Header.VisiblePosition = 0
        UltraGridColumn135.Hidden = True
        UltraGridColumn136.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn136.Header.VisiblePosition = 1
        UltraGridColumn136.Hidden = True
        UltraGridColumn137.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn137.Header.VisiblePosition = 2
        UltraGridColumn137.Hidden = True
        UltraGridColumn138.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn138.Header.VisiblePosition = 3
        UltraGridColumn138.Hidden = True
        UltraGridColumn139.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance171, "Appearance171")
        Appearance171.ForceApplyResources = ""
        UltraGridColumn139.CellAppearance = Appearance171
        resources.ApplyResources(Appearance172, "Appearance172")
        Appearance172.ForceApplyResources = ""
        UltraGridColumn139.Header.Appearance = Appearance172
        resources.ApplyResources(UltraGridColumn139.Header, "UltraGridColumn139.Header")
        UltraGridColumn139.Header.VisiblePosition = 5
        UltraGridColumn139.Width = 78
        UltraGridColumn139.ForceApplyResources = "Header"
        UltraGridColumn140.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance173, "Appearance173")
        Appearance173.ForceApplyResources = ""
        UltraGridColumn140.CellAppearance = Appearance173
        resources.ApplyResources(Appearance174, "Appearance174")
        Appearance174.ForceApplyResources = ""
        UltraGridColumn140.Header.Appearance = Appearance174
        resources.ApplyResources(UltraGridColumn140.Header, "UltraGridColumn140.Header")
        UltraGridColumn140.Header.VisiblePosition = 6
        UltraGridColumn140.Width = 198
        UltraGridColumn140.ForceApplyResources = "Header"
        UltraGridColumn141.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance175, "Appearance175")
        Appearance175.ForceApplyResources = ""
        UltraGridColumn141.CellAppearance = Appearance175
        resources.ApplyResources(Appearance176, "Appearance176")
        Appearance176.ForceApplyResources = ""
        UltraGridColumn141.Header.Appearance = Appearance176
        resources.ApplyResources(UltraGridColumn141.Header, "UltraGridColumn141.Header")
        UltraGridColumn141.Header.VisiblePosition = 7
        UltraGridColumn141.Hidden = True
        UltraGridColumn141.Width = 78
        UltraGridColumn141.ForceApplyResources = "Header"
        UltraGridColumn142.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance177, "Appearance177")
        Appearance177.ForceApplyResources = ""
        UltraGridColumn142.CellAppearance = Appearance177
        resources.ApplyResources(Appearance178, "Appearance178")
        Appearance178.ForceApplyResources = ""
        UltraGridColumn142.Header.Appearance = Appearance178
        resources.ApplyResources(UltraGridColumn142.Header, "UltraGridColumn142.Header")
        UltraGridColumn142.Header.VisiblePosition = 8
        UltraGridColumn142.Width = 54
        UltraGridColumn142.ForceApplyResources = "Header"
        UltraGridColumn143.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance179, "Appearance179")
        Appearance179.ForceApplyResources = ""
        UltraGridColumn143.CellAppearance = Appearance179
        resources.ApplyResources(Appearance180, "Appearance180")
        Appearance180.ForceApplyResources = ""
        UltraGridColumn143.Header.Appearance = Appearance180
        resources.ApplyResources(UltraGridColumn143.Header, "UltraGridColumn143.Header")
        UltraGridColumn143.Header.VisiblePosition = 9
        UltraGridColumn143.Width = 60
        UltraGridColumn143.ForceApplyResources = "Header"
        UltraGridColumn144.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance181, "Appearance181")
        Appearance181.ForceApplyResources = ""
        UltraGridColumn144.CellAppearance = Appearance181
        resources.ApplyResources(UltraGridColumn144, "UltraGridColumn144")
        resources.ApplyResources(Appearance182, "Appearance182")
        Appearance182.ForceApplyResources = ""
        UltraGridColumn144.Header.Appearance = Appearance182
        resources.ApplyResources(UltraGridColumn144.Header, "UltraGridColumn144.Header")
        UltraGridColumn144.Header.VisiblePosition = 10
        UltraGridColumn144.Width = 80
        UltraGridColumn144.ForceApplyResources = "|Header"
        UltraGridColumn145.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance183, "Appearance183")
        Appearance183.ForceApplyResources = ""
        UltraGridColumn145.CellAppearance = Appearance183
        resources.ApplyResources(UltraGridColumn145, "UltraGridColumn145")
        resources.ApplyResources(Appearance184, "Appearance184")
        Appearance184.ForceApplyResources = ""
        UltraGridColumn145.Header.Appearance = Appearance184
        resources.ApplyResources(UltraGridColumn145.Header, "UltraGridColumn145.Header")
        UltraGridColumn145.Header.VisiblePosition = 11
        UltraGridColumn145.Width = 73
        UltraGridColumn145.ForceApplyResources = "|Header"
        UltraGridColumn146.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn146.Header.VisiblePosition = 12
        UltraGridColumn146.Hidden = True
        UltraGridColumn147.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance185, "Appearance185")
        Appearance185.ForceApplyResources = ""
        UltraGridColumn147.CellAppearance = Appearance185
        resources.ApplyResources(Appearance186, "Appearance186")
        Appearance186.ForceApplyResources = ""
        UltraGridColumn147.Header.Appearance = Appearance186
        resources.ApplyResources(UltraGridColumn147.Header, "UltraGridColumn147.Header")
        UltraGridColumn147.Header.VisiblePosition = 13
        UltraGridColumn147.Hidden = True
        UltraGridColumn147.Width = 57
        UltraGridColumn147.ForceApplyResources = "Header"
        UltraGridColumn148.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance187, "Appearance187")
        Appearance187.ForceApplyResources = ""
        UltraGridColumn148.CellAppearance = Appearance187
        resources.ApplyResources(Appearance188, "Appearance188")
        Appearance188.ForceApplyResources = ""
        UltraGridColumn148.Header.Appearance = Appearance188
        resources.ApplyResources(UltraGridColumn148.Header, "UltraGridColumn148.Header")
        UltraGridColumn148.Header.VisiblePosition = 14
        UltraGridColumn148.Hidden = True
        UltraGridColumn148.Width = 91
        UltraGridColumn148.ForceApplyResources = "Header"
        UltraGridColumn149.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn149.Header.VisiblePosition = 15
        UltraGridColumn149.Hidden = True
        UltraGridColumn150.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance189, "Appearance189")
        Appearance189.ForceApplyResources = ""
        UltraGridColumn150.CellAppearance = Appearance189
        resources.ApplyResources(Appearance190, "Appearance190")
        Appearance190.ForceApplyResources = ""
        UltraGridColumn150.Header.Appearance = Appearance190
        resources.ApplyResources(UltraGridColumn150.Header, "UltraGridColumn150.Header")
        UltraGridColumn150.Header.VisiblePosition = 16
        UltraGridColumn150.Hidden = True
        UltraGridColumn150.Width = 84
        UltraGridColumn150.ForceApplyResources = "Header"
        resources.ApplyResources(Appearance191, "Appearance191")
        Appearance191.ForceApplyResources = ""
        UltraGridColumn151.CellAppearance = Appearance191
        resources.ApplyResources(Appearance192, "Appearance192")
        Appearance192.ForceApplyResources = ""
        UltraGridColumn151.Header.Appearance = Appearance192
        resources.ApplyResources(UltraGridColumn151.Header, "UltraGridColumn151.Header")
        UltraGridColumn151.Header.VisiblePosition = 4
        UltraGridColumn151.Width = 50
        UltraGridColumn151.ForceApplyResources = "Header"
        resources.ApplyResources(Appearance193, "Appearance193")
        Appearance193.ForceApplyResources = ""
        UltraGridColumn152.CellAppearance = Appearance193
        UltraGridColumn152.DataType = GetType(Integer)
        resources.ApplyResources(UltraGridColumn152, "UltraGridColumn152")
        resources.ApplyResources(Appearance194, "Appearance194")
        Appearance194.ForceApplyResources = ""
        UltraGridColumn152.Header.Appearance = Appearance194
        resources.ApplyResources(UltraGridColumn152.Header, "UltraGridColumn152.Header")
        UltraGridColumn152.Header.VisiblePosition = 17
        UltraGridColumn152.Width = 75
        UltraGridColumn152.ForceApplyResources = "|Header"
        UltraGridBand4.Columns.AddRange(New Object() {UltraGridColumn135, UltraGridColumn136, UltraGridColumn137, UltraGridColumn138, UltraGridColumn139, UltraGridColumn140, UltraGridColumn141, UltraGridColumn142, UltraGridColumn143, UltraGridColumn144, UltraGridColumn145, UltraGridColumn146, UltraGridColumn147, UltraGridColumn148, UltraGridColumn149, UltraGridColumn150, UltraGridColumn151, UltraGridColumn152})
        UltraGridBand4.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        Me.grdItems.DisplayLayout.BandsSerializer.Add(UltraGridBand3)
        Me.grdItems.DisplayLayout.BandsSerializer.Add(UltraGridBand4)
        Me.grdItems.DisplayLayout.InterBandSpacing = 10
        Me.grdItems.DisplayLayout.Override.AllowDelete = Infragistics.Win.DefaultableBoolean.[True]
        Appearance83.BackColor = System.Drawing.Color.Transparent
        resources.ApplyResources(Appearance83.FontData, "Appearance83.FontData")
        resources.ApplyResources(Appearance83, "Appearance83")
        Appearance83.ForceApplyResources = "FontData|"
        Me.grdItems.DisplayLayout.Override.CardAreaAppearance = Appearance83
        Appearance84.BackColor = System.Drawing.SystemColors.Control
        Appearance84.BackColor2 = System.Drawing.SystemColors.ControlLightLight
        Appearance84.BackGradientStyle = Infragistics.Win.GradientStyle.VerticalBump
        resources.ApplyResources(Appearance84.FontData, "Appearance84.FontData")
        resources.ApplyResources(Appearance84, "Appearance84")
        Appearance84.ForceApplyResources = "FontData|"
        Me.grdItems.DisplayLayout.Override.CellAppearance = Appearance84
        Me.grdItems.DisplayLayout.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        Appearance85.BackColor = System.Drawing.SystemColors.Control
        Appearance85.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance85.BackGradientStyle = Infragistics.Win.GradientStyle.VerticalBump
        Appearance85.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        resources.ApplyResources(Appearance85.FontData, "Appearance85.FontData")
        resources.ApplyResources(Appearance85, "Appearance85")
        Appearance85.ForceApplyResources = "FontData|"
        Me.grdItems.DisplayLayout.Override.HeaderAppearance = Appearance85
        Appearance86.ForeColor = System.Drawing.SystemColors.ActiveCaption
        resources.ApplyResources(Appearance86.FontData, "Appearance86.FontData")
        resources.ApplyResources(Appearance86, "Appearance86")
        Appearance86.ForceApplyResources = "FontData|"
        Me.grdItems.DisplayLayout.Override.RowSelectorAppearance = Appearance86
        Appearance87.BackColor = System.Drawing.SystemColors.InactiveCaption
        Appearance87.BackColor2 = System.Drawing.SystemColors.ActiveCaption
        Appearance87.BackGradientStyle = Infragistics.Win.GradientStyle.VerticalBump
        resources.ApplyResources(Appearance87.FontData, "Appearance87.FontData")
        resources.ApplyResources(Appearance87, "Appearance87")
        Appearance87.ForceApplyResources = "FontData|"
        Me.grdItems.DisplayLayout.Override.SelectedRowAppearance = Appearance87
        Me.grdItems.DisplayLayout.RowConnectorColor = System.Drawing.SystemColors.ControlDarkDark
        Me.grdItems.DisplayLayout.RowConnectorStyle = Infragistics.Win.UltraWinGrid.RowConnectorStyle.Dashed
        resources.ApplyResources(Me.grdItems, "grdItems")
        Me.grdItems.Name = "grdItems"
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.UltraLabel2)
        Me.Panel1.Controls.Add(Me.lblCustName)
        Me.Panel1.Controls.Add(Me.UltraLabel1)
        Me.Panel1.Controls.Add(Me.UltraLabel23)
        Me.Panel1.Controls.Add(Me.txtCreateID)
        Me.Panel1.Controls.Add(Me.UltraLabel22)
        Me.Panel1.Controls.Add(Me.dtpOrderDate)
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Name = "Panel1"
        '
        'UltraLabel2
        '
        resources.ApplyResources(Appearance88, "Appearance88")
        resources.ApplyResources(Appearance88.FontData, "Appearance88.FontData")
        Appearance88.ForceApplyResources = "FontData|"
        Me.UltraLabel2.Appearance = Appearance88
        resources.ApplyResources(Me.UltraLabel2, "UltraLabel2")
        Me.UltraLabel2.Name = "UltraLabel2"
        '
        'lblCustName
        '
        resources.ApplyResources(Appearance90, "Appearance90")
        resources.ApplyResources(Appearance90.FontData, "Appearance90.FontData")
        Appearance90.ForceApplyResources = "FontData|"
        Me.lblCustName.Appearance = Appearance90
        resources.ApplyResources(Me.lblCustName, "lblCustName")
        Me.lblCustName.Name = "lblCustName"
        '
        'UltraLabel1
        '
        resources.ApplyResources(Appearance91, "Appearance91")
        resources.ApplyResources(Appearance91.FontData, "Appearance91.FontData")
        Appearance91.ForceApplyResources = "FontData|"
        Me.UltraLabel1.Appearance = Appearance91
        resources.ApplyResources(Me.UltraLabel1, "UltraLabel1")
        Me.UltraLabel1.Name = "UltraLabel1"
        '
        'UltraLabel23
        '
        resources.ApplyResources(Appearance92, "Appearance92")
        resources.ApplyResources(Appearance92.FontData, "Appearance92.FontData")
        Appearance92.ForceApplyResources = "FontData|"
        Me.UltraLabel23.Appearance = Appearance92
        resources.ApplyResources(Me.UltraLabel23, "UltraLabel23")
        Me.UltraLabel23.Name = "UltraLabel23"
        '
        'txtCreateID
        '
        resources.ApplyResources(Me.txtCreateID, "txtCreateID")
        Me.txtCreateID.Name = "txtCreateID"
        Me.txtCreateID.ReadOnly = True
        Me.txtCreateID.TabStop = False
        '
        'UltraLabel22
        '
        resources.ApplyResources(Appearance94, "Appearance94")
        resources.ApplyResources(Appearance94.FontData, "Appearance94.FontData")
        Appearance94.ForceApplyResources = "FontData|"
        Me.UltraLabel22.Appearance = Appearance94
        resources.ApplyResources(Me.UltraLabel22, "UltraLabel22")
        Me.UltraLabel22.Name = "UltraLabel22"
        '
        'dtpOrderDate
        '
        resources.ApplyResources(Me.dtpOrderDate, "dtpOrderDate")
        Me.dtpOrderDate.DateTime = New Date(1753, 1, 1, 0, 0, 0, 0)
        Me.dtpOrderDate.Name = "dtpOrderDate"
        Me.dtpOrderDate.ReadOnly = True
        Me.dtpOrderDate.Value = Nothing
        '
        'ucOrderViewer
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.UltraPanel1)
        Me.Name = "ucOrderViewer"
        Me.Tag = "治療同意書"
        Me.UltraPanel1.ClientArea.ResumeLayout(False)
        Me.UltraPanel1.ResumeLayout(False)
        CType(Me.dsHealItems, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraFormManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.Panel5.ResumeLayout(False)
        Me.Panel3.ResumeLayout(False)
        Me.Panel4.ResumeLayout(False)
        Me.Panel4.PerformLayout()
        CType(Me.txtCommentNoService, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.Panel7.ResumeLayout(False)
        Me.Panel11.ResumeLayout(False)
        Me.pnlPayment.ResumeLayout(False)
        Me.pnlPayment.PerformLayout()
        CType(Me.txtMemo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.grdPayments, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraCalcManager1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.bsPayment, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel10.ResumeLayout(False)
        CType(Me.cbxIsPaidOff, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel9.ResumeLayout(False)
        Me.Panel8.ResumeLayout(False)
        Me.Panel6.ResumeLayout(False)
        Me.Panel14.ResumeLayout(False)
        CType(Me.grdProdList, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsBodyItems, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel15.ResumeLayout(False)
        CType(Me.grdItems, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        CType(Me.txtCreateID, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtpOrderDate, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents UltraPanel1 As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents lblTitle As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraFormManager1 As Infragistics.Win.UltraWinForm.UltraFormManager
    Friend WithEvents dsHealItems As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents lblCustName As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents grdItems As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents UltraLabel3 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel5 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel4 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel9 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel8 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel6 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel7 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents rbnNoPhoto As System.Windows.Forms.RadioButton
    Friend WithEvents rbnPhoto As System.Windows.Forms.RadioButton
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents Panel4 As System.Windows.Forms.Panel
    Friend WithEvents rbnYesService As System.Windows.Forms.RadioButton
    Friend WithEvents UltraLabel11 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents rbnNoService As System.Windows.Forms.RadioButton
    Friend WithEvents UltraLabel10 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtCommentNoService As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel12 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel5 As System.Windows.Forms.Panel
    Friend WithEvents lblOrdNo As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel13 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel7 As System.Windows.Forms.Panel
    Friend WithEvents Panel11 As System.Windows.Forms.Panel
    Friend WithEvents Panel10 As System.Windows.Forms.Panel
    Friend WithEvents UltraCalcManager1 As Infragistics.Win.UltraWinCalcManager.UltraCalcManager
    Friend WithEvents Panel9 As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel16 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtBalance As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel8 As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel15 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtPaidAmount As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel6 As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel14 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents lblTotalPrice As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents bsPayment As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents pnlPayment As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel18 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtMemo As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents cbxIsPaidOff As Infragistics.Win.UltraWinEditors.UltraCheckEditor
    Friend WithEvents grdPayments As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents UltraLabel22 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents dtpOrderDate As Infragistics.Win.UltraWinEditors.UltraDateTimeEditor
    Friend WithEvents Panel14 As System.Windows.Forms.Panel
    Friend WithEvents Panel15 As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel24 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents dsBodyItems As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents grdProdList As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents UltraLabel23 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtCreateID As Infragistics.Win.UltraWinEditors.UltraTextEditor

End Class
