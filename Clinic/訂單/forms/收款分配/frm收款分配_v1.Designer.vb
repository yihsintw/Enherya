<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frm收款分配_v1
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
        Dim Appearance69 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm收款分配_v1))
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("UltraToolbar1")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("關閉")
        Dim ButtonTool3 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("儲存並關閉")
        Dim ButtonTool5 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("儲存並開啟另一筆訂單")
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("關閉")
        Dim Appearance93 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool4 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("儲存並關閉")
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool6 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("儲存並開啟另一筆訂單")
        Dim Appearance272 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("ord020_items", -1)
        Dim UltraGridColumn1 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pkey")
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn2 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("orderP_num")
        Dim UltraGridColumn3 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod_no")
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn4 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod_name")
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn5 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod_spec")
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn6 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod_unit")
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn7 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("qty")
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn8 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("unit_price")
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn9 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("balance")
        Dim Appearance10 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn10 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_type")
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn11 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("defined_price")
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn12 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_price")
        Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn13 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("base_price")
        Dim Appearance18 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance19 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn14 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("qty_acceptable")
        Dim Appearance20 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance21 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn15 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("qty_claimed")
        Dim Appearance22 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance23 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn16 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("qty_balance")
        Dim Appearance24 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance25 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn17 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("qty_stock")
        Dim Appearance26 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance27 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn18 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("shared_payment")
        Dim Appearance28 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance29 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn19 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("total_shared_payment")
        Dim Appearance30 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance31 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn20 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sharing_payment")
        Dim Appearance32 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance33 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance34 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance35 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance273 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance274 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance275 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance276 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance277 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("orderP_num")
        Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_no")
        Dim UltraDataColumn4 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_name")
        Dim UltraDataColumn5 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_spec")
        Dim UltraDataColumn6 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_unit")
        Dim UltraDataColumn7 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("qty")
        Dim UltraDataColumn8 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("unit_price")
        Dim UltraDataColumn9 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("balance")
        Dim UltraDataColumn10 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_type")
        Dim UltraDataColumn11 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("defined_price")
        Dim UltraDataColumn12 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_price")
        Dim UltraDataColumn13 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("base_price")
        Dim UltraDataColumn14 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("qty_acceptable")
        Dim UltraDataColumn15 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("qty_claimed")
        Dim UltraDataColumn16 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("qty_balance")
        Dim UltraDataColumn17 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("qty_stock")
        Dim UltraDataColumn18 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("shared_payment")
        Dim UltraDataColumn19 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("total_shared_payment")
        Dim UltraDataColumn20 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sharing_payment")
        Dim Appearance278 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand2 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("healItems", -1)
        Dim UltraGridColumn21 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pkey")
        Dim UltraGridColumn22 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ord_pkey")
        Dim UltraGridColumn23 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("heal_detail_no")
        Dim Appearance36 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance38 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn24 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("method_code")
        Dim UltraGridColumn25 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("qty")
        Dim Appearance39 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance40 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn26 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_count")
        Dim Appearance41 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance42 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn27 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_price")
        Dim Appearance43 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance44 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn28 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("discount")
        Dim Appearance45 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance46 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn29 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_id")
        Dim UltraGridColumn30 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_date")
        Dim UltraGridColumn31 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("detail_name")
        Dim Appearance47 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance48 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn32 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_method")
        Dim UltraGridColumn33 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("master_name")
        Dim Appearance49 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance50 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn34 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("item_name")
        Dim Appearance51 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance52 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn35 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sys_sale_method")
        Dim UltraGridColumn36 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ord010")
        Dim UltraGridColumn37 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("RecordState")
        Dim UltraGridColumn38 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("additional_items")
        Dim UltraGridColumn39 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_type")
        Dim Appearance53 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn40 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("photo_track")
        Dim Appearance54 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance55 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn41 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("defined_price")
        Dim Appearance56 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance57 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn42 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("base_price")
        Dim Appearance58 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance59 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn43 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("shared_payment")
        Dim Appearance60 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance61 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn44 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("total_shared_payment")
        Dim Appearance62 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance63 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn45 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sharing_payment")
        Dim Appearance64 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance65 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance66 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance67 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance279 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance280 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance281 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance282 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance283 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn21 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn22 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ord_pkey")
        Dim UltraDataColumn23 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("heal_detail_no")
        Dim UltraDataColumn24 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("method_code")
        Dim UltraDataColumn25 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("qty")
        Dim UltraDataColumn26 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_count")
        Dim UltraDataColumn27 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_price")
        Dim UltraDataColumn28 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("discount")
        Dim UltraDataColumn29 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_id")
        Dim UltraDataColumn30 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_date")
        Dim UltraDataColumn31 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("detail_name")
        Dim UltraDataColumn32 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_method")
        Dim UltraDataColumn33 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("master_name")
        Dim UltraDataColumn34 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("item_name")
        Dim UltraDataColumn35 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sys_sale_method")
        Dim UltraDataColumn36 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ord010")
        Dim UltraDataColumn37 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("RecordState")
        Dim UltraDataColumn38 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("additional_items")
        Dim UltraDataColumn39 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_type")
        Dim UltraDataColumn40 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("photo_track")
        Dim UltraDataColumn41 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("defined_price")
        Dim UltraDataColumn42 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("base_price")
        Dim UltraDataColumn43 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("shared_payment")
        Dim UltraDataColumn44 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("total_shared_payment")
        Dim UltraDataColumn45 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sharing_payment")
        Dim Appearance122 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand3 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
        Dim UltraGridColumn46 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Shared_payment")
        Dim Appearance68 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance70 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn47 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("update_date")
        Dim Appearance71 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance72 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn48 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payment_month")
        Dim Appearance73 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance74 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn49 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("btnRemove", 0)
        Dim Appearance75 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance76 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance77 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance78 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance79 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance123 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance124 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance125 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance126 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn46 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("Shared_payment")
        Dim UltraDataColumn47 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("update_date")
        Dim UltraDataColumn48 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payment_month")
        Dim Appearance147 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance148 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance149 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance150 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance151 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance152 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance153 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance154 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance137 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand4 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
        Dim UltraGridColumn50 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("completed")
        Dim UltraGridColumn51 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payment_year")
        Dim UltraGridColumn52 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payment_month")
        Dim Appearance80 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance81 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn53 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payment")
        Dim Appearance82 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance83 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn54 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("shared_payment")
        Dim Appearance84 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance85 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn55 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payment_ym")
        Dim Appearance86 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance87 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance88 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance138 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance139 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance140 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance141 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn49 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("completed")
        Dim UltraDataColumn50 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payment_year")
        Dim UltraDataColumn51 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payment_month")
        Dim UltraDataColumn52 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payment")
        Dim UltraDataColumn53 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("shared_payment")
        Dim UltraDataColumn54 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payment_ym")
        Dim Appearance155 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance156 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance157 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance159 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance160 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance161 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance162 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand5 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
        Dim UltraGridColumn56 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pkey")
        Dim Appearance89 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance90 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn57 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
        Dim Appearance94 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance95 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn58 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payment_type")
        Dim Appearance96 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance97 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn59 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("amount")
        Dim Appearance98 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance99 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn60 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_id")
        Dim Appearance100 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance101 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn61 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_date")
        Dim Appearance102 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance103 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn62 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payment_descr")
        Dim Appearance104 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance105 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn63 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_name")
        Dim Appearance106 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance107 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn64 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("invoice_type")
        Dim Appearance108 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance109 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn65 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("invoice_no")
        Dim Appearance110 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance111 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn66 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("route_num")
        Dim Appearance112 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance113 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn67 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("bank_name")
        Dim Appearance114 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance115 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn68 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("refund_type")
        Dim Appearance116 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance117 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn69 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_shared")
        Dim Appearance118 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn70 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("InvoiceTypeName", 0)
        Dim Appearance119 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance120 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance121 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance127 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance128 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance199 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance200 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance201 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance202 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance203 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn55 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn56 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn57 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payment_type")
        Dim UltraDataColumn58 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("amount")
        Dim UltraDataColumn59 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_id")
        Dim UltraDataColumn60 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_date")
        Dim UltraDataColumn61 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payment_descr")
        Dim UltraDataColumn62 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_name")
        Dim UltraDataColumn63 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("invoice_type")
        Dim UltraDataColumn64 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("invoice_no")
        Dim UltraDataColumn65 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("route_num")
        Dim UltraDataColumn66 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("bank_name")
        Dim UltraDataColumn67 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("refund_type")
        Dim UltraDataColumn68 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_shared")
        Dim Appearance37 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance91 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance92 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me.frm收款分配_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        Me.pnlBodyItems = New System.Windows.Forms.Panel()
        Me.grdProdList = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.UltraCalcManager1 = New Infragistics.Win.UltraWinCalcManager.UltraCalcManager(Me.components)
        Me.dsBodyItems = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.pnlHealItems = New System.Windows.Forms.Panel()
        Me.grdItems = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsHealItems = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Panel13 = New System.Windows.Forms.Panel()
        Me.grdPaymentHistory = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsSharedPaymentHistory = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.Panel8 = New System.Windows.Forms.Panel()
        Me.Panel10 = New System.Windows.Forms.Panel()
        Me.Panel11 = New System.Windows.Forms.Panel()
        Me.txtBalance = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel6 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel12 = New System.Windows.Forms.Panel()
        Me.txtSharedBody = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel7 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel14 = New System.Windows.Forms.Panel()
        Me.txtSharedHeal = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel8 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel15 = New System.Windows.Forms.Panel()
        Me.txtSharingPayment = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel9 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel9 = New System.Windows.Forms.Panel()
        Me.grdAvailablePayment = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsAvailablePayment = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.Panel7 = New System.Windows.Forms.Panel()
        Me.Panel6 = New System.Windows.Forms.Panel()
        Me.txtSharedPayment = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel4 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.txtPayment = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.txtSalePrice = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.grdPayments = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsPayment = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnCustSelect = New Infragistics.Win.Misc.UltraButton()
        Me.txtOrderNum = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me._frm收款分配_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frm收款分配_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frm收款分配_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frm收款分配_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.bwLoadOrderHeader = New System.ComponentModel.BackgroundWorker()
        Me.bwLoadOrder = New System.ComponentModel.BackgroundWorker()
        Me.bwUpdate = New System.ComponentModel.BackgroundWorker()
        Me.bwDeleteHistory = New System.ComponentModel.BackgroundWorker()
        CType(Me.UltraToolbarsManager1,System.ComponentModel.ISupportInitialize).BeginInit
        Me.frm收款分配_Fill_Panel.ClientArea.SuspendLayout
        Me.frm收款分配_Fill_Panel.SuspendLayout
        Me.pnlBodyItems.SuspendLayout
        CType(Me.grdProdList,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.UltraCalcManager1,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.dsBodyItems,System.ComponentModel.ISupportInitialize).BeginInit
        Me.pnlHealItems.SuspendLayout
        CType(Me.grdItems,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.dsHealItems,System.ComponentModel.ISupportInitialize).BeginInit
        Me.Panel2.SuspendLayout
        Me.Panel13.SuspendLayout
        CType(Me.grdPaymentHistory,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.dsSharedPaymentHistory,System.ComponentModel.ISupportInitialize).BeginInit
        Me.Panel8.SuspendLayout
        Me.Panel10.SuspendLayout
        Me.Panel11.SuspendLayout
        CType(Me.txtBalance,System.ComponentModel.ISupportInitialize).BeginInit
        Me.Panel12.SuspendLayout
        CType(Me.txtSharedBody,System.ComponentModel.ISupportInitialize).BeginInit
        Me.Panel14.SuspendLayout
        CType(Me.txtSharedHeal,System.ComponentModel.ISupportInitialize).BeginInit
        Me.Panel15.SuspendLayout
        CType(Me.txtSharingPayment,System.ComponentModel.ISupportInitialize).BeginInit
        Me.Panel9.SuspendLayout
        CType(Me.grdAvailablePayment,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.dsAvailablePayment,System.ComponentModel.ISupportInitialize).BeginInit
        Me.Panel3.SuspendLayout
        Me.Panel6.SuspendLayout
        CType(Me.txtSharedPayment,System.ComponentModel.ISupportInitialize).BeginInit
        Me.Panel5.SuspendLayout
        CType(Me.txtPayment,System.ComponentModel.ISupportInitialize).BeginInit
        Me.Panel4.SuspendLayout
        CType(Me.txtSalePrice,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.grdPayments,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.dsPayment,System.ComponentModel.ISupportInitialize).BeginInit
        Me.Panel1.SuspendLayout
        CType(Me.txtOrderNum,System.ComponentModel.ISupportInitialize).BeginInit
        Me.SuspendLayout
        '
        'UltraToolbarsManager1
        '
        resources.ApplyResources(Appearance69.FontData, "Appearance69.FontData")
        resources.ApplyResources(Appearance69, "Appearance69")
        Appearance69.ForceApplyResources = "FontData|"
        Me.UltraToolbarsManager1.Appearance = Appearance69
        Me.UltraToolbarsManager1.DesignerFlags = 1
        Me.UltraToolbarsManager1.DockWithinContainer = Me
        Me.UltraToolbarsManager1.DockWithinContainerBaseType = GetType(System.Windows.Forms.Form)
        UltraToolbar1.DockedColumn = 0
        UltraToolbar1.DockedRow = 0
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1, ButtonTool3, ButtonTool5})
        resources.ApplyResources(UltraToolbar1, "UltraToolbar1")
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
        Appearance93.Image = Global.Clinic13.My.Resources.Resources.ExitForm
        resources.ApplyResources(Appearance93.FontData, "Appearance93.FontData")
        resources.ApplyResources(Appearance93, "Appearance93")
        Appearance93.ForceApplyResources = "FontData|"
        ButtonTool2.SharedPropsInternal.AppearancesSmall.Appearance = Appearance93
        resources.ApplyResources(ButtonTool2.SharedPropsInternal, "ButtonTool2.SharedPropsInternal")
        ButtonTool2.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool2.ForceApplyResources = "SharedPropsInternal"
        Appearance11.Image = CType(resources.GetObject("Appearance11.Image"),Object)
        resources.ApplyResources(Appearance11.FontData, "Appearance11.FontData")
        resources.ApplyResources(Appearance11, "Appearance11")
        Appearance11.ForceApplyResources = "FontData|"
        ButtonTool4.SharedPropsInternal.AppearancesSmall.Appearance = Appearance11
        resources.ApplyResources(ButtonTool4.SharedPropsInternal, "ButtonTool4.SharedPropsInternal")
        ButtonTool4.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool4.ForceApplyResources = "SharedPropsInternal"
        resources.ApplyResources(ButtonTool6.SharedPropsInternal, "ButtonTool6.SharedPropsInternal")
        ButtonTool6.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool6.ForceApplyResources = "SharedPropsInternal"
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool2, ButtonTool4, ButtonTool6})
        '
        'frm收款分配_Fill_Panel
        '
        '
        'frm收款分配_Fill_Panel.ClientArea
        '
        Me.frm收款分配_Fill_Panel.ClientArea.Controls.Add(Me.pnlBodyItems)
        Me.frm收款分配_Fill_Panel.ClientArea.Controls.Add(Me.pnlHealItems)
        Me.frm收款分配_Fill_Panel.ClientArea.Controls.Add(Me.Panel2)
        Me.frm收款分配_Fill_Panel.ClientArea.Controls.Add(Me.Panel1)
        Me.frm收款分配_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        resources.ApplyResources(Me.frm收款分配_Fill_Panel, "frm收款分配_Fill_Panel")
        Me.frm收款分配_Fill_Panel.Name = "frm收款分配_Fill_Panel"
        '
        'pnlBodyItems
        '
        Me.pnlBodyItems.Controls.Add(Me.grdProdList)
        resources.ApplyResources(Me.pnlBodyItems, "pnlBodyItems")
        Me.pnlBodyItems.Name = "pnlBodyItems"
        '
        'grdProdList
        '
        Me.grdProdList.CalcManager = Me.UltraCalcManager1
        Me.grdProdList.DataSource = Me.dsBodyItems
        Appearance272.BackColor = System.Drawing.SystemColors.ControlLight
        Appearance272.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance272.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance272.FontData, "Appearance272.FontData")
        resources.ApplyResources(Appearance272, "Appearance272")
        Appearance272.ForceApplyResources = "FontData|"
        Me.grdProdList.DisplayLayout.Appearance = Appearance272
        UltraGridColumn1.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance1, "Appearance1")
        Appearance1.ForceApplyResources = ""
        UltraGridColumn1.CellAppearance = Appearance1
        resources.ApplyResources(UltraGridColumn1, "UltraGridColumn1")
        UltraGridColumn1.Header.VisiblePosition = 0
        UltraGridColumn1.Hidden = true
        UltraGridColumn1.TabStop = false
        UltraGridColumn1.ForceApplyResources = ""
        UltraGridColumn2.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn2.Header, "UltraGridColumn2.Header")
        UltraGridColumn2.Header.VisiblePosition = 1
        UltraGridColumn2.Hidden = true
        UltraGridColumn2.TabStop = false
        UltraGridColumn2.ForceApplyResources = "Header"
        UltraGridColumn3.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance2, "Appearance2")
        Appearance2.ForceApplyResources = ""
        UltraGridColumn3.Header.Appearance = Appearance2
        resources.ApplyResources(UltraGridColumn3.Header, "UltraGridColumn3.Header")
        UltraGridColumn3.Header.VisiblePosition = 3
        UltraGridColumn3.TabStop = false
        UltraGridColumn3.Width = 99
        UltraGridColumn3.ForceApplyResources = "Header"
        UltraGridColumn4.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance3, "Appearance3")
        Appearance3.ForceApplyResources = ""
        UltraGridColumn4.Header.Appearance = Appearance3
        resources.ApplyResources(UltraGridColumn4.Header, "UltraGridColumn4.Header")
        UltraGridColumn4.Header.VisiblePosition = 4
        UltraGridColumn4.TabStop = false
        UltraGridColumn4.Width = 197
        UltraGridColumn4.ForceApplyResources = "Header"
        UltraGridColumn5.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance4, "Appearance4")
        Appearance4.ForceApplyResources = ""
        UltraGridColumn5.Header.Appearance = Appearance4
        resources.ApplyResources(UltraGridColumn5.Header, "UltraGridColumn5.Header")
        UltraGridColumn5.Header.VisiblePosition = 5
        UltraGridColumn5.TabStop = false
        UltraGridColumn5.Width = 102
        UltraGridColumn5.ForceApplyResources = "Header"
        UltraGridColumn6.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance5, "Appearance5")
        Appearance5.ForceApplyResources = ""
        UltraGridColumn6.Header.Appearance = Appearance5
        resources.ApplyResources(UltraGridColumn6.Header, "UltraGridColumn6.Header")
        UltraGridColumn6.Header.VisiblePosition = 6
        UltraGridColumn6.TabStop = false
        UltraGridColumn6.Width = 60
        UltraGridColumn6.ForceApplyResources = "Header"
        UltraGridColumn7.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance6, "Appearance6")
        Appearance6.ForceApplyResources = ""
        UltraGridColumn7.CellAppearance = Appearance6
        resources.ApplyResources(Appearance7, "Appearance7")
        Appearance7.ForceApplyResources = ""
        UltraGridColumn7.Header.Appearance = Appearance7
        resources.ApplyResources(UltraGridColumn7.Header, "UltraGridColumn7.Header")
        UltraGridColumn7.Header.VisiblePosition = 9
        UltraGridColumn7.TabStop = false
        UltraGridColumn7.Width = 85
        UltraGridColumn7.ForceApplyResources = "Header"
        UltraGridColumn8.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance8, "Appearance8")
        Appearance8.ForceApplyResources = ""
        UltraGridColumn8.CellAppearance = Appearance8
        resources.ApplyResources(Appearance9, "Appearance9")
        Appearance9.ForceApplyResources = ""
        UltraGridColumn8.Header.Appearance = Appearance9
        resources.ApplyResources(UltraGridColumn8.Header, "UltraGridColumn8.Header")
        UltraGridColumn8.Header.VisiblePosition = 8
        UltraGridColumn8.TabStop = false
        UltraGridColumn8.Width = 89
        UltraGridColumn8.ForceApplyResources = "Header"
        UltraGridColumn9.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance10, "Appearance10")
        Appearance10.ForceApplyResources = ""
        UltraGridColumn9.CellAppearance = Appearance10
        UltraGridColumn9.Formula = "[qty] * [unit_price"&Global.Microsoft.VisualBasic.ChrW(9)&"]"
        resources.ApplyResources(Appearance12, "Appearance12")
        Appearance12.ForceApplyResources = ""
        UltraGridColumn9.Header.Appearance = Appearance12
        resources.ApplyResources(UltraGridColumn9.Header, "UltraGridColumn9.Header")
        UltraGridColumn9.Header.VisiblePosition = 10
        UltraGridColumn9.Hidden = true
        UltraGridColumn9.TabStop = false
        UltraGridColumn9.Width = 92
        UltraGridColumn9.ForceApplyResources = "Header"
        UltraGridColumn10.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance13, "Appearance13")
        Appearance13.ForceApplyResources = ""
        UltraGridColumn10.Header.Appearance = Appearance13
        resources.ApplyResources(UltraGridColumn10.Header, "UltraGridColumn10.Header")
        UltraGridColumn10.Header.VisiblePosition = 2
        UltraGridColumn10.TabStop = false
        UltraGridColumn10.Width = 78
        UltraGridColumn10.ForceApplyResources = "Header"
        UltraGridColumn11.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance14, "Appearance14")
        Appearance14.ForceApplyResources = ""
        UltraGridColumn11.CellAppearance = Appearance14
        resources.ApplyResources(UltraGridColumn11, "UltraGridColumn11")
        resources.ApplyResources(Appearance15, "Appearance15")
        Appearance15.ForceApplyResources = ""
        UltraGridColumn11.Header.Appearance = Appearance15
        resources.ApplyResources(UltraGridColumn11.Header, "UltraGridColumn11.Header")
        UltraGridColumn11.Header.VisiblePosition = 7
        UltraGridColumn11.TabStop = false
        UltraGridColumn11.Width = 84
        UltraGridColumn11.ForceApplyResources = "|Header"
        resources.ApplyResources(Appearance16, "Appearance16")
        Appearance16.ForceApplyResources = ""
        UltraGridColumn12.CellAppearance = Appearance16
        resources.ApplyResources(Appearance17, "Appearance17")
        Appearance17.ForceApplyResources = ""
        UltraGridColumn12.Header.Appearance = Appearance17
        resources.ApplyResources(UltraGridColumn12.Header, "UltraGridColumn12.Header")
        UltraGridColumn12.Header.VisiblePosition = 11
        UltraGridColumn12.TabStop = false
        UltraGridColumn12.Width = 89
        UltraGridColumn12.ForceApplyResources = "Header"
        resources.ApplyResources(Appearance18, "Appearance18")
        Appearance18.ForceApplyResources = ""
        UltraGridColumn13.CellAppearance = Appearance18
        resources.ApplyResources(Appearance19, "Appearance19")
        Appearance19.ForceApplyResources = ""
        UltraGridColumn13.Header.Appearance = Appearance19
        resources.ApplyResources(UltraGridColumn13.Header, "UltraGridColumn13.Header")
        UltraGridColumn13.Header.VisiblePosition = 12
        UltraGridColumn13.TabStop = false
        UltraGridColumn13.Width = 87
        UltraGridColumn13.ForceApplyResources = "Header"
        UltraGridColumn14.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance20, "Appearance20")
        Appearance20.ForceApplyResources = ""
        UltraGridColumn14.CellAppearance = Appearance20
        resources.ApplyResources(UltraGridColumn14, "UltraGridColumn14")
        resources.ApplyResources(Appearance21, "Appearance21")
        Appearance21.ForceApplyResources = ""
        UltraGridColumn14.Header.Appearance = Appearance21
        resources.ApplyResources(UltraGridColumn14.Header, "UltraGridColumn14.Header")
        UltraGridColumn14.Header.VisiblePosition = 17
        UltraGridColumn14.Hidden = true
        UltraGridColumn14.TabStop = false
        UltraGridColumn14.Width = 69
        UltraGridColumn14.ForceApplyResources = "|Header"
        UltraGridColumn15.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance22, "Appearance22")
        Appearance22.ForceApplyResources = ""
        UltraGridColumn15.CellAppearance = Appearance22
        resources.ApplyResources(UltraGridColumn15, "UltraGridColumn15")
        resources.ApplyResources(Appearance23, "Appearance23")
        Appearance23.ForceApplyResources = ""
        UltraGridColumn15.Header.Appearance = Appearance23
        resources.ApplyResources(UltraGridColumn15.Header, "UltraGridColumn15.Header")
        UltraGridColumn15.Header.VisiblePosition = 18
        UltraGridColumn15.Hidden = true
        UltraGridColumn15.TabStop = false
        UltraGridColumn15.Width = 72
        UltraGridColumn15.ForceApplyResources = "|Header"
        UltraGridColumn16.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance24, "Appearance24")
        Appearance24.ForceApplyResources = ""
        UltraGridColumn16.CellAppearance = Appearance24
        resources.ApplyResources(UltraGridColumn16, "UltraGridColumn16")
        resources.ApplyResources(Appearance25, "Appearance25")
        Appearance25.ForceApplyResources = ""
        UltraGridColumn16.Header.Appearance = Appearance25
        resources.ApplyResources(UltraGridColumn16.Header, "UltraGridColumn16.Header")
        UltraGridColumn16.Header.VisiblePosition = 19
        UltraGridColumn16.Hidden = true
        UltraGridColumn16.TabStop = false
        UltraGridColumn16.Width = 69
        UltraGridColumn16.ForceApplyResources = "|Header"
        UltraGridColumn17.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance26, "Appearance26")
        Appearance26.ForceApplyResources = ""
        UltraGridColumn17.CellAppearance = Appearance26
        resources.ApplyResources(UltraGridColumn17, "UltraGridColumn17")
        resources.ApplyResources(Appearance27, "Appearance27")
        Appearance27.ForceApplyResources = ""
        UltraGridColumn17.Header.Appearance = Appearance27
        resources.ApplyResources(UltraGridColumn17.Header, "UltraGridColumn17.Header")
        UltraGridColumn17.Header.VisiblePosition = 16
        UltraGridColumn17.Hidden = true
        UltraGridColumn17.TabStop = false
        UltraGridColumn17.Width = 67
        UltraGridColumn17.ForceApplyResources = "|Header"
        UltraGridColumn18.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance28, "Appearance28")
        Appearance28.ForceApplyResources = ""
        UltraGridColumn18.CellAppearance = Appearance28
        resources.ApplyResources(UltraGridColumn18, "UltraGridColumn18")
        resources.ApplyResources(Appearance29, "Appearance29")
        Appearance29.ForceApplyResources = ""
        UltraGridColumn18.Header.Appearance = Appearance29
        resources.ApplyResources(UltraGridColumn18.Header, "UltraGridColumn18.Header")
        UltraGridColumn18.Header.VisiblePosition = 14
        UltraGridColumn18.TabStop = false
        UltraGridColumn18.Width = 108
        UltraGridColumn18.ForceApplyResources = "|Header"
        UltraGridColumn19.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance30, "Appearance30")
        Appearance30.ForceApplyResources = ""
        UltraGridColumn19.CellAppearance = Appearance30
        resources.ApplyResources(UltraGridColumn19, "UltraGridColumn19")
        resources.ApplyResources(Appearance31, "Appearance31")
        Appearance31.ForceApplyResources = ""
        UltraGridColumn19.Header.Appearance = Appearance31
        resources.ApplyResources(UltraGridColumn19.Header, "UltraGridColumn19.Header")
        UltraGridColumn19.Header.VisiblePosition = 13
        UltraGridColumn19.TabStop = false
        UltraGridColumn19.Width = 118
        UltraGridColumn19.ForceApplyResources = "|Header"
        Appearance32.BackColor = System.Drawing.Color.FromArgb(CType(CType(204,Byte),Integer), CType(CType(255,Byte),Integer), CType(CType(204,Byte),Integer))
        resources.ApplyResources(Appearance32, "Appearance32")
        Appearance32.ForceApplyResources = ""
        UltraGridColumn20.CellAppearance = Appearance32
        resources.ApplyResources(Appearance33, "Appearance33")
        Appearance33.ForceApplyResources = ""
        UltraGridColumn20.Header.Appearance = Appearance33
        resources.ApplyResources(UltraGridColumn20.Header, "UltraGridColumn20.Header")
        UltraGridColumn20.Header.VisiblePosition = 15
        UltraGridColumn20.Width = 102
        UltraGridColumn20.ForceApplyResources = "Header"
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn1, UltraGridColumn2, UltraGridColumn3, UltraGridColumn4, UltraGridColumn5, UltraGridColumn6, UltraGridColumn7, UltraGridColumn8, UltraGridColumn9, UltraGridColumn10, UltraGridColumn11, UltraGridColumn12, UltraGridColumn13, UltraGridColumn14, UltraGridColumn15, UltraGridColumn16, UltraGridColumn17, UltraGridColumn18, UltraGridColumn19, UltraGridColumn20})
        UltraGridBand1.Override.AllowAddNew = Infragistics.Win.UltraWinGrid.AllowAddNew.No
        resources.ApplyResources(Appearance34.FontData, "Appearance34.FontData")
        Appearance34.ForceApplyResources = "FontData"
        UltraGridBand1.Override.CellAppearance = Appearance34
        resources.ApplyResources(Appearance35.FontData, "Appearance35.FontData")
        Appearance35.ForceApplyResources = "FontData"
        UltraGridBand1.Override.HeaderAppearance = Appearance35
        UltraGridBand1.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[True]
        UltraGridBand1.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
        Me.grdProdList.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Me.grdProdList.DisplayLayout.InterBandSpacing = 10
        Me.grdProdList.DisplayLayout.Override.AllowAddNew = Infragistics.Win.UltraWinGrid.AllowAddNew.TemplateOnBottom
        Me.grdProdList.DisplayLayout.Override.AllowDelete = Infragistics.Win.DefaultableBoolean.[True]
        Me.grdProdList.DisplayLayout.Override.AllowUpdate = Infragistics.Win.DefaultableBoolean.[True]
        Appearance273.BackColor = System.Drawing.Color.Transparent
        resources.ApplyResources(Appearance273.FontData, "Appearance273.FontData")
        resources.ApplyResources(Appearance273, "Appearance273")
        Appearance273.ForceApplyResources = "FontData|"
        Me.grdProdList.DisplayLayout.Override.CardAreaAppearance = Appearance273
        Appearance274.BackColor = System.Drawing.SystemColors.Control
        Appearance274.BackColor2 = System.Drawing.SystemColors.ControlLightLight
        Appearance274.BackGradientStyle = Infragistics.Win.GradientStyle.VerticalBump
        resources.ApplyResources(Appearance274.FontData, "Appearance274.FontData")
        resources.ApplyResources(Appearance274, "Appearance274")
        Appearance274.ForceApplyResources = "FontData|"
        Me.grdProdList.DisplayLayout.Override.CellAppearance = Appearance274
        Appearance275.BackColor = System.Drawing.SystemColors.Control
        Appearance275.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance275.BackGradientStyle = Infragistics.Win.GradientStyle.VerticalBump
        Appearance275.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        resources.ApplyResources(Appearance275.FontData, "Appearance275.FontData")
        resources.ApplyResources(Appearance275, "Appearance275")
        Appearance275.ForceApplyResources = "FontData|"
        Me.grdProdList.DisplayLayout.Override.HeaderAppearance = Appearance275
        Appearance276.ForeColor = System.Drawing.SystemColors.ActiveCaption
        resources.ApplyResources(Appearance276.FontData, "Appearance276.FontData")
        resources.ApplyResources(Appearance276, "Appearance276")
        Appearance276.ForceApplyResources = "FontData|"
        Me.grdProdList.DisplayLayout.Override.RowSelectorAppearance = Appearance276
        Appearance277.BackColor = System.Drawing.SystemColors.InactiveCaption
        Appearance277.BackColor2 = System.Drawing.SystemColors.ActiveCaption
        Appearance277.BackGradientStyle = Infragistics.Win.GradientStyle.VerticalBump
        resources.ApplyResources(Appearance277.FontData, "Appearance277.FontData")
        resources.ApplyResources(Appearance277, "Appearance277")
        Appearance277.ForceApplyResources = "FontData|"
        Me.grdProdList.DisplayLayout.Override.SelectedRowAppearance = Appearance277
        Me.grdProdList.DisplayLayout.RowConnectorColor = System.Drawing.SystemColors.ControlDarkDark
        Me.grdProdList.DisplayLayout.RowConnectorStyle = Infragistics.Win.UltraWinGrid.RowConnectorStyle.Dashed
        resources.ApplyResources(Me.grdProdList, "grdProdList")
        Me.grdProdList.Name = "grdProdList"
        '
        'UltraCalcManager1
        '
        Me.UltraCalcManager1.ContainingControl = Me
        '
        'dsBodyItems
        '
        UltraDataColumn1.DataType = GetType(System.Guid)
        UltraDataColumn7.DataType = GetType(Integer)
        UltraDataColumn8.DataType = GetType(Double)
        UltraDataColumn9.DataType = GetType(Double)
        UltraDataColumn11.DataType = GetType(Integer)
        UltraDataColumn12.DataType = GetType(Integer)
        UltraDataColumn13.DataType = GetType(Integer)
        UltraDataColumn14.DataType = GetType(Integer)
        UltraDataColumn15.DataType = GetType(Integer)
        UltraDataColumn16.DataType = GetType(Integer)
        UltraDataColumn17.DataType = GetType(Integer)
        UltraDataColumn18.DataType = GetType(Integer)
        UltraDataColumn19.DataType = GetType(Integer)
        UltraDataColumn20.DataType = GetType(Integer)
        Me.dsBodyItems.Band.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3, UltraDataColumn4, UltraDataColumn5, UltraDataColumn6, UltraDataColumn7, UltraDataColumn8, UltraDataColumn9, UltraDataColumn10, UltraDataColumn11, UltraDataColumn12, UltraDataColumn13, UltraDataColumn14, UltraDataColumn15, UltraDataColumn16, UltraDataColumn17, UltraDataColumn18, UltraDataColumn19, UltraDataColumn20})
        Me.dsBodyItems.Band.Key = "ord020_items"
        '
        'pnlHealItems
        '
        Me.pnlHealItems.Controls.Add(Me.grdItems)
        resources.ApplyResources(Me.pnlHealItems, "pnlHealItems")
        Me.pnlHealItems.Name = "pnlHealItems"
        '
        'grdItems
        '
        Me.grdItems.CalcManager = Me.UltraCalcManager1
        Me.grdItems.DataSource = Me.dsHealItems
        Appearance278.BackColor = System.Drawing.SystemColors.ControlLight
        Appearance278.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance278.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance278.FontData, "Appearance278.FontData")
        resources.ApplyResources(Appearance278, "Appearance278")
        Appearance278.ForceApplyResources = "FontData|"
        Me.grdItems.DisplayLayout.Appearance = Appearance278
        UltraGridColumn21.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn21.Header.VisiblePosition = 0
        UltraGridColumn21.Hidden = true
        UltraGridColumn21.TabStop = false
        UltraGridColumn22.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn22.Header.VisiblePosition = 1
        UltraGridColumn22.Hidden = true
        UltraGridColumn22.TabStop = false
        UltraGridColumn23.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance36, "Appearance36")
        Appearance36.ForceApplyResources = ""
        UltraGridColumn23.CellAppearance = Appearance36
        resources.ApplyResources(Appearance38, "Appearance38")
        Appearance38.ForceApplyResources = ""
        UltraGridColumn23.Header.Appearance = Appearance38
        resources.ApplyResources(UltraGridColumn23.Header, "UltraGridColumn23.Header")
        UltraGridColumn23.Header.VisiblePosition = 3
        UltraGridColumn23.TabStop = false
        UltraGridColumn23.Width = 100
        UltraGridColumn23.ForceApplyResources = "Header"
        UltraGridColumn24.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn24.Header.VisiblePosition = 5
        UltraGridColumn24.Hidden = true
        UltraGridColumn24.TabStop = false
        UltraGridColumn25.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance39, "Appearance39")
        Appearance39.ForceApplyResources = ""
        UltraGridColumn25.CellAppearance = Appearance39
        resources.ApplyResources(Appearance40, "Appearance40")
        Appearance40.ForceApplyResources = ""
        UltraGridColumn25.Header.Appearance = Appearance40
        resources.ApplyResources(UltraGridColumn25.Header, "UltraGridColumn25.Header")
        UltraGridColumn25.Header.VisiblePosition = 10
        UltraGridColumn25.TabStop = false
        UltraGridColumn25.Width = 84
        UltraGridColumn25.ForceApplyResources = "Header"
        UltraGridColumn26.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance41, "Appearance41")
        Appearance41.ForceApplyResources = ""
        UltraGridColumn26.CellAppearance = Appearance41
        resources.ApplyResources(Appearance42, "Appearance42")
        Appearance42.ForceApplyResources = ""
        UltraGridColumn26.Header.Appearance = Appearance42
        resources.ApplyResources(UltraGridColumn26.Header, "UltraGridColumn26.Header")
        UltraGridColumn26.Header.VisiblePosition = 9
        UltraGridColumn26.TabStop = false
        UltraGridColumn26.Width = 97
        UltraGridColumn26.ForceApplyResources = "Header"
        UltraGridColumn27.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance43, "Appearance43")
        Appearance43.ForceApplyResources = ""
        UltraGridColumn27.CellAppearance = Appearance43
        resources.ApplyResources(UltraGridColumn27, "UltraGridColumn27")
        resources.ApplyResources(Appearance44, "Appearance44")
        Appearance44.ForceApplyResources = ""
        UltraGridColumn27.Header.Appearance = Appearance44
        resources.ApplyResources(UltraGridColumn27.Header, "UltraGridColumn27.Header")
        UltraGridColumn27.Header.VisiblePosition = 13
        UltraGridColumn27.TabStop = false
        UltraGridColumn27.Width = 90
        UltraGridColumn27.ForceApplyResources = "|Header"
        UltraGridColumn28.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance45, "Appearance45")
        Appearance45.ForceApplyResources = ""
        UltraGridColumn28.CellAppearance = Appearance45
        resources.ApplyResources(UltraGridColumn28, "UltraGridColumn28")
        resources.ApplyResources(Appearance46, "Appearance46")
        Appearance46.ForceApplyResources = ""
        UltraGridColumn28.Header.Appearance = Appearance46
        resources.ApplyResources(UltraGridColumn28.Header, "UltraGridColumn28.Header")
        UltraGridColumn28.Header.VisiblePosition = 12
        UltraGridColumn28.TabStop = false
        UltraGridColumn28.Width = 87
        UltraGridColumn28.ForceApplyResources = "|Header"
        UltraGridColumn29.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn29.Header.VisiblePosition = 14
        UltraGridColumn29.Hidden = true
        UltraGridColumn29.TabStop = false
        UltraGridColumn30.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn30.Header.VisiblePosition = 15
        UltraGridColumn30.Hidden = true
        UltraGridColumn30.TabStop = false
        UltraGridColumn31.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance47, "Appearance47")
        Appearance47.ForceApplyResources = ""
        UltraGridColumn31.CellAppearance = Appearance47
        resources.ApplyResources(Appearance48, "Appearance48")
        Appearance48.ForceApplyResources = ""
        UltraGridColumn31.Header.Appearance = Appearance48
        resources.ApplyResources(UltraGridColumn31.Header, "UltraGridColumn31.Header")
        UltraGridColumn31.Header.VisiblePosition = 7
        UltraGridColumn31.TabStop = false
        UltraGridColumn31.Width = 238
        UltraGridColumn31.ForceApplyResources = "Header"
        UltraGridColumn32.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn32.Header, "UltraGridColumn32.Header")
        UltraGridColumn32.Header.VisiblePosition = 8
        UltraGridColumn32.Hidden = true
        UltraGridColumn32.TabStop = false
        UltraGridColumn32.Width = 74
        UltraGridColumn32.ForceApplyResources = "Header"
        UltraGridColumn33.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance49, "Appearance49")
        Appearance49.ForceApplyResources = ""
        UltraGridColumn33.CellAppearance = Appearance49
        resources.ApplyResources(Appearance50, "Appearance50")
        Appearance50.ForceApplyResources = ""
        UltraGridColumn33.Header.Appearance = Appearance50
        resources.ApplyResources(UltraGridColumn33.Header, "UltraGridColumn33.Header")
        UltraGridColumn33.Header.VisiblePosition = 4
        UltraGridColumn33.Hidden = true
        UltraGridColumn33.TabStop = false
        UltraGridColumn33.ForceApplyResources = "Header"
        UltraGridColumn34.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance51, "Appearance51")
        Appearance51.ForceApplyResources = ""
        UltraGridColumn34.CellAppearance = Appearance51
        resources.ApplyResources(Appearance52, "Appearance52")
        Appearance52.ForceApplyResources = ""
        UltraGridColumn34.Header.Appearance = Appearance52
        resources.ApplyResources(UltraGridColumn34.Header, "UltraGridColumn34.Header")
        UltraGridColumn34.Header.VisiblePosition = 6
        UltraGridColumn34.Hidden = true
        UltraGridColumn34.TabStop = false
        UltraGridColumn34.Width = 97
        UltraGridColumn34.ForceApplyResources = "Header"
        UltraGridColumn35.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn35.Header.VisiblePosition = 16
        UltraGridColumn35.Hidden = true
        UltraGridColumn35.TabStop = false
        UltraGridColumn36.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn36.Header.VisiblePosition = 17
        UltraGridColumn36.Hidden = true
        UltraGridColumn36.TabStop = false
        UltraGridColumn37.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn37.Header.VisiblePosition = 18
        UltraGridColumn37.Hidden = true
        UltraGridColumn37.TabStop = false
        resources.ApplyResources(UltraGridColumn38.Header, "UltraGridColumn38.Header")
        UltraGridColumn38.Header.VisiblePosition = 19
        UltraGridColumn38.Hidden = true
        UltraGridColumn38.TabStop = false
        UltraGridColumn38.Width = 94
        UltraGridColumn38.ForceApplyResources = "Header"
        UltraGridColumn39.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance53, "Appearance53")
        Appearance53.ForceApplyResources = ""
        UltraGridColumn39.Header.Appearance = Appearance53
        resources.ApplyResources(UltraGridColumn39.Header, "UltraGridColumn39.Header")
        UltraGridColumn39.Header.VisiblePosition = 2
        UltraGridColumn39.TabStop = false
        UltraGridColumn39.Width = 78
        UltraGridColumn39.ForceApplyResources = "Header"
        UltraGridColumn40.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        UltraGridColumn40.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance54.BackColor = System.Drawing.Color.FromArgb(CType(CType(255,Byte),Integer), CType(CType(221,Byte),Integer), CType(CType(221,Byte),Integer))
        Appearance54.Image = Global.Clinic13.My.Resources.Resources.camera2
        resources.ApplyResources(Appearance54, "Appearance54")
        Appearance54.ForceApplyResources = ""
        UltraGridColumn40.CellButtonAppearance = Appearance54
        resources.ApplyResources(Appearance55, "Appearance55")
        Appearance55.ForceApplyResources = ""
        UltraGridColumn40.Header.Appearance = Appearance55
        resources.ApplyResources(UltraGridColumn40.Header, "UltraGridColumn40.Header")
        UltraGridColumn40.Header.VisiblePosition = 20
        UltraGridColumn40.Hidden = true
        UltraGridColumn40.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.Button
        UltraGridColumn40.TabStop = false
        UltraGridColumn40.Width = 82
        UltraGridColumn40.ForceApplyResources = "Header"
        UltraGridColumn41.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance56, "Appearance56")
        Appearance56.ForceApplyResources = ""
        UltraGridColumn41.CellAppearance = Appearance56
        resources.ApplyResources(UltraGridColumn41, "UltraGridColumn41")
        resources.ApplyResources(Appearance57, "Appearance57")
        Appearance57.ForceApplyResources = ""
        UltraGridColumn41.Header.Appearance = Appearance57
        resources.ApplyResources(UltraGridColumn41.Header, "UltraGridColumn41.Header")
        UltraGridColumn41.Header.VisiblePosition = 11
        UltraGridColumn41.TabStop = false
        UltraGridColumn41.Width = 88
        UltraGridColumn41.ForceApplyResources = "|Header"
        UltraGridColumn42.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance58, "Appearance58")
        Appearance58.ForceApplyResources = ""
        UltraGridColumn42.CellAppearance = Appearance58
        resources.ApplyResources(UltraGridColumn42, "UltraGridColumn42")
        resources.ApplyResources(Appearance59, "Appearance59")
        Appearance59.ForceApplyResources = ""
        UltraGridColumn42.Header.Appearance = Appearance59
        resources.ApplyResources(UltraGridColumn42.Header, "UltraGridColumn42.Header")
        UltraGridColumn42.Header.VisiblePosition = 21
        UltraGridColumn42.TabStop = false
        UltraGridColumn42.ForceApplyResources = "|Header"
        UltraGridColumn43.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance60, "Appearance60")
        Appearance60.ForceApplyResources = ""
        UltraGridColumn43.CellAppearance = Appearance60
        resources.ApplyResources(UltraGridColumn43, "UltraGridColumn43")
        resources.ApplyResources(Appearance61, "Appearance61")
        Appearance61.ForceApplyResources = ""
        UltraGridColumn43.Header.Appearance = Appearance61
        resources.ApplyResources(UltraGridColumn43.Header, "UltraGridColumn43.Header")
        UltraGridColumn43.Header.VisiblePosition = 23
        UltraGridColumn43.TabStop = false
        UltraGridColumn43.Width = 109
        UltraGridColumn43.ForceApplyResources = "|Header"
        UltraGridColumn44.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance62, "Appearance62")
        Appearance62.ForceApplyResources = ""
        UltraGridColumn44.CellAppearance = Appearance62
        resources.ApplyResources(UltraGridColumn44, "UltraGridColumn44")
        resources.ApplyResources(Appearance63, "Appearance63")
        Appearance63.ForceApplyResources = ""
        UltraGridColumn44.Header.Appearance = Appearance63
        resources.ApplyResources(UltraGridColumn44.Header, "UltraGridColumn44.Header")
        UltraGridColumn44.Header.VisiblePosition = 22
        UltraGridColumn44.TabStop = false
        UltraGridColumn44.Width = 125
        UltraGridColumn44.ForceApplyResources = "|Header"
        Appearance64.BackColor = System.Drawing.Color.FromArgb(CType(CType(204,Byte),Integer), CType(CType(255,Byte),Integer), CType(CType(204,Byte),Integer))
        resources.ApplyResources(Appearance64, "Appearance64")
        Appearance64.ForceApplyResources = ""
        UltraGridColumn45.CellAppearance = Appearance64
        resources.ApplyResources(UltraGridColumn45, "UltraGridColumn45")
        resources.ApplyResources(Appearance65, "Appearance65")
        Appearance65.ForceApplyResources = ""
        UltraGridColumn45.Header.Appearance = Appearance65
        resources.ApplyResources(UltraGridColumn45.Header, "UltraGridColumn45.Header")
        UltraGridColumn45.Header.VisiblePosition = 24
        UltraGridColumn45.Width = 105
        UltraGridColumn45.ForceApplyResources = "|Header"
        UltraGridBand2.Columns.AddRange(New Object() {UltraGridColumn21, UltraGridColumn22, UltraGridColumn23, UltraGridColumn24, UltraGridColumn25, UltraGridColumn26, UltraGridColumn27, UltraGridColumn28, UltraGridColumn29, UltraGridColumn30, UltraGridColumn31, UltraGridColumn32, UltraGridColumn33, UltraGridColumn34, UltraGridColumn35, UltraGridColumn36, UltraGridColumn37, UltraGridColumn38, UltraGridColumn39, UltraGridColumn40, UltraGridColumn41, UltraGridColumn42, UltraGridColumn43, UltraGridColumn44, UltraGridColumn45})
        UltraGridBand2.Override.AllowAddNew = Infragistics.Win.UltraWinGrid.AllowAddNew.No
        resources.ApplyResources(Appearance66.FontData, "Appearance66.FontData")
        Appearance66.ForceApplyResources = "FontData"
        UltraGridBand2.Override.CellAppearance = Appearance66
        resources.ApplyResources(Appearance67.FontData, "Appearance67.FontData")
        Appearance67.ForceApplyResources = "FontData"
        UltraGridBand2.Override.HeaderAppearance = Appearance67
        Me.grdItems.DisplayLayout.BandsSerializer.Add(UltraGridBand2)
        Me.grdItems.DisplayLayout.InterBandSpacing = 10
        Me.grdItems.DisplayLayout.Override.AllowAddNew = Infragistics.Win.UltraWinGrid.AllowAddNew.TemplateOnBottom
        Me.grdItems.DisplayLayout.Override.AllowDelete = Infragistics.Win.DefaultableBoolean.[True]
        Me.grdItems.DisplayLayout.Override.AllowUpdate = Infragistics.Win.DefaultableBoolean.[True]
        Appearance279.BackColor = System.Drawing.Color.Transparent
        resources.ApplyResources(Appearance279.FontData, "Appearance279.FontData")
        resources.ApplyResources(Appearance279, "Appearance279")
        Appearance279.ForceApplyResources = "FontData|"
        Me.grdItems.DisplayLayout.Override.CardAreaAppearance = Appearance279
        Appearance280.BackColor = System.Drawing.SystemColors.Control
        Appearance280.BackColor2 = System.Drawing.SystemColors.ControlLightLight
        Appearance280.BackGradientStyle = Infragistics.Win.GradientStyle.VerticalBump
        resources.ApplyResources(Appearance280.FontData, "Appearance280.FontData")
        resources.ApplyResources(Appearance280, "Appearance280")
        Appearance280.ForceApplyResources = "FontData|"
        Me.grdItems.DisplayLayout.Override.CellAppearance = Appearance280
        Appearance281.BackColor = System.Drawing.SystemColors.Control
        Appearance281.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance281.BackGradientStyle = Infragistics.Win.GradientStyle.VerticalBump
        Appearance281.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        resources.ApplyResources(Appearance281.FontData, "Appearance281.FontData")
        resources.ApplyResources(Appearance281, "Appearance281")
        Appearance281.ForceApplyResources = "FontData|"
        Me.grdItems.DisplayLayout.Override.HeaderAppearance = Appearance281
        Appearance282.ForeColor = System.Drawing.SystemColors.ActiveCaption
        resources.ApplyResources(Appearance282.FontData, "Appearance282.FontData")
        resources.ApplyResources(Appearance282, "Appearance282")
        Appearance282.ForceApplyResources = "FontData|"
        Me.grdItems.DisplayLayout.Override.RowSelectorAppearance = Appearance282
        Appearance283.BackColor = System.Drawing.SystemColors.InactiveCaption
        Appearance283.BackColor2 = System.Drawing.SystemColors.ActiveCaption
        Appearance283.BackGradientStyle = Infragistics.Win.GradientStyle.VerticalBump
        resources.ApplyResources(Appearance283.FontData, "Appearance283.FontData")
        resources.ApplyResources(Appearance283, "Appearance283")
        Appearance283.ForceApplyResources = "FontData|"
        Me.grdItems.DisplayLayout.Override.SelectedRowAppearance = Appearance283
        Me.grdItems.DisplayLayout.RowConnectorColor = System.Drawing.SystemColors.ControlDarkDark
        Me.grdItems.DisplayLayout.RowConnectorStyle = Infragistics.Win.UltraWinGrid.RowConnectorStyle.Dashed
        resources.ApplyResources(Me.grdItems, "grdItems")
        Me.grdItems.Name = "grdItems"
        '
        'dsHealItems
        '
        UltraDataColumn21.DataType = GetType(System.Guid)
        UltraDataColumn22.DataType = GetType(System.Guid)
        UltraDataColumn25.DataType = GetType(Integer)
        UltraDataColumn26.DataType = GetType(Integer)
        UltraDataColumn27.DataType = GetType(Double)
        UltraDataColumn28.DataType = GetType(Double)
        UltraDataColumn30.DataType = GetType(Date)
        UltraDataColumn41.DataType = GetType(Integer)
        UltraDataColumn42.DataType = GetType(Integer)
        UltraDataColumn43.DataType = GetType(Integer)
        UltraDataColumn44.DataType = GetType(Integer)
        UltraDataColumn45.DataType = GetType(Integer)
        Me.dsHealItems.Band.Columns.AddRange(New Object() {UltraDataColumn21, UltraDataColumn22, UltraDataColumn23, UltraDataColumn24, UltraDataColumn25, UltraDataColumn26, UltraDataColumn27, UltraDataColumn28, UltraDataColumn29, UltraDataColumn30, UltraDataColumn31, UltraDataColumn32, UltraDataColumn33, UltraDataColumn34, UltraDataColumn35, UltraDataColumn36, UltraDataColumn37, UltraDataColumn38, UltraDataColumn39, UltraDataColumn40, UltraDataColumn41, UltraDataColumn42, UltraDataColumn43, UltraDataColumn44, UltraDataColumn45})
        Me.dsHealItems.Band.Key = "healItems"
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.White
        Me.Panel2.Controls.Add(Me.Panel13)
        Me.Panel2.Controls.Add(Me.Panel8)
        Me.Panel2.Controls.Add(Me.Panel3)
        Me.Panel2.Controls.Add(Me.grdPayments)
        resources.ApplyResources(Me.Panel2, "Panel2")
        Me.Panel2.Name = "Panel2"
        '
        'Panel13
        '
        Me.Panel13.Controls.Add(Me.grdPaymentHistory)
        resources.ApplyResources(Me.Panel13, "Panel13")
        Me.Panel13.Name = "Panel13"
        '
        'grdPaymentHistory
        '
        Me.grdPaymentHistory.CalcManager = Me.UltraCalcManager1
        Me.grdPaymentHistory.DataSource = Me.dsSharedPaymentHistory
        Appearance122.BackColor = System.Drawing.Color.White
        resources.ApplyResources(Appearance122.FontData, "Appearance122.FontData")
        resources.ApplyResources(Appearance122, "Appearance122")
        Appearance122.ForceApplyResources = "FontData|"
        Me.grdPaymentHistory.DisplayLayout.Appearance = Appearance122
        UltraGridColumn46.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        UltraGridColumn46.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance68, "Appearance68")
        Appearance68.ForceApplyResources = ""
        UltraGridColumn46.CellAppearance = Appearance68
        resources.ApplyResources(UltraGridColumn46, "UltraGridColumn46")
        resources.ApplyResources(Appearance70, "Appearance70")
        Appearance70.ForceApplyResources = ""
        UltraGridColumn46.Header.Appearance = Appearance70
        resources.ApplyResources(UltraGridColumn46.Header, "UltraGridColumn46.Header")
        UltraGridColumn46.Header.VisiblePosition = 2
        UltraGridColumn46.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.Button
        UltraGridColumn46.Width = 98
        UltraGridColumn46.ForceApplyResources = "|Header"
        UltraGridColumn47.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance71, "Appearance71")
        Appearance71.ForceApplyResources = ""
        UltraGridColumn47.CellAppearance = Appearance71
        resources.ApplyResources(Appearance72, "Appearance72")
        Appearance72.ForceApplyResources = ""
        UltraGridColumn47.Header.Appearance = Appearance72
        resources.ApplyResources(UltraGridColumn47.Header, "UltraGridColumn47.Header")
        UltraGridColumn47.Header.VisiblePosition = 3
        UltraGridColumn47.Width = 166
        UltraGridColumn47.ForceApplyResources = "Header"
        UltraGridColumn48.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance73, "Appearance73")
        Appearance73.ForceApplyResources = ""
        UltraGridColumn48.CellAppearance = Appearance73
        resources.ApplyResources(Appearance74, "Appearance74")
        Appearance74.ForceApplyResources = ""
        UltraGridColumn48.Header.Appearance = Appearance74
        resources.ApplyResources(UltraGridColumn48.Header, "UltraGridColumn48.Header")
        UltraGridColumn48.Header.VisiblePosition = 1
        UltraGridColumn48.Width = 76
        UltraGridColumn48.ForceApplyResources = "Header"
        UltraGridColumn49.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        resources.ApplyResources(Appearance75, "Appearance75")
        Appearance75.ForceApplyResources = ""
        UltraGridColumn49.CellAppearance = Appearance75
        UltraGridColumn49.Formula = """移除"""
        resources.ApplyResources(Appearance76, "Appearance76")
        Appearance76.ForceApplyResources = ""
        UltraGridColumn49.Header.Appearance = Appearance76
        resources.ApplyResources(UltraGridColumn49.Header, "UltraGridColumn49.Header")
        UltraGridColumn49.Header.VisiblePosition = 0
        UltraGridColumn49.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.Button
        UltraGridColumn49.Width = 50
        UltraGridColumn49.ForceApplyResources = "Header"
        UltraGridBand3.Columns.AddRange(New Object() {UltraGridColumn46, UltraGridColumn47, UltraGridColumn48, UltraGridColumn49})
        resources.ApplyResources(Appearance77, "Appearance77")
        Appearance77.ForceApplyResources = ""
        UltraGridBand3.Header.Appearance = Appearance77
        UltraGridBand3.Header.Caption = resources.GetString("resource.Caption")
        UltraGridBand3.HeaderVisible = true
        resources.ApplyResources(Appearance78.FontData, "Appearance78.FontData")
        Appearance78.ForceApplyResources = "FontData"
        UltraGridBand3.Override.CellAppearance = Appearance78
        resources.ApplyResources(Appearance79.FontData, "Appearance79.FontData")
        Appearance79.ForceApplyResources = "FontData"
        UltraGridBand3.Override.HeaderAppearance = Appearance79
        Me.grdPaymentHistory.DisplayLayout.BandsSerializer.Add(UltraGridBand3)
        Appearance123.BackColor = System.Drawing.Color.Transparent
        resources.ApplyResources(Appearance123.FontData, "Appearance123.FontData")
        resources.ApplyResources(Appearance123, "Appearance123")
        Appearance123.ForceApplyResources = "FontData|"
        Me.grdPaymentHistory.DisplayLayout.Override.CardAreaAppearance = Appearance123
        Appearance124.BackColor = System.Drawing.Color.FromArgb(CType(CType(168,Byte),Integer), CType(CType(167,Byte),Integer), CType(CType(191,Byte),Integer))
        Appearance124.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(112,Byte),Integer), CType(CType(111,Byte),Integer), CType(CType(145,Byte),Integer))
        Appearance124.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance124.FontData, "Appearance124.FontData")
        Appearance124.ForeColor = System.Drawing.Color.White
        Appearance124.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        resources.ApplyResources(Appearance124, "Appearance124")
        Appearance124.ForceApplyResources = "FontData|"
        Me.grdPaymentHistory.DisplayLayout.Override.HeaderAppearance = Appearance124
        Appearance125.BackColor = System.Drawing.Color.FromArgb(CType(CType(168,Byte),Integer), CType(CType(167,Byte),Integer), CType(CType(191,Byte),Integer))
        Appearance125.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(112,Byte),Integer), CType(CType(111,Byte),Integer), CType(CType(145,Byte),Integer))
        Appearance125.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance125.FontData, "Appearance125.FontData")
        resources.ApplyResources(Appearance125, "Appearance125")
        Appearance125.ForceApplyResources = "FontData|"
        Me.grdPaymentHistory.DisplayLayout.Override.RowSelectorAppearance = Appearance125
        Appearance126.BackColor = System.Drawing.Color.FromArgb(CType(CType(251,Byte),Integer), CType(CType(230,Byte),Integer), CType(CType(148,Byte),Integer))
        Appearance126.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(238,Byte),Integer), CType(CType(149,Byte),Integer), CType(CType(21,Byte),Integer))
        Appearance126.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance126.FontData, "Appearance126.FontData")
        resources.ApplyResources(Appearance126, "Appearance126")
        Appearance126.ForceApplyResources = "FontData|"
        Me.grdPaymentHistory.DisplayLayout.Override.SelectedRowAppearance = Appearance126
        resources.ApplyResources(Me.grdPaymentHistory, "grdPaymentHistory")
        Me.grdPaymentHistory.Name = "grdPaymentHistory"
        '
        'dsSharedPaymentHistory
        '
        UltraDataColumn46.DataType = GetType(Integer)
        Me.dsSharedPaymentHistory.Band.Columns.AddRange(New Object() {UltraDataColumn46, UltraDataColumn47, UltraDataColumn48})
        '
        'Panel8
        '
        Me.Panel8.BackColor = System.Drawing.Color.FromArgb(CType(CType(238,Byte),Integer), CType(CType(238,Byte),Integer), CType(CType(255,Byte),Integer))
        Me.Panel8.Controls.Add(Me.Panel10)
        Me.Panel8.Controls.Add(Me.Panel9)
        resources.ApplyResources(Me.Panel8, "Panel8")
        Me.Panel8.Name = "Panel8"
        '
        'Panel10
        '
        Me.Panel10.Controls.Add(Me.Panel11)
        Me.Panel10.Controls.Add(Me.Panel12)
        Me.Panel10.Controls.Add(Me.Panel14)
        Me.Panel10.Controls.Add(Me.Panel15)
        resources.ApplyResources(Me.Panel10, "Panel10")
        Me.Panel10.Name = "Panel10"
        '
        'Panel11
        '
        Me.Panel11.Controls.Add(Me.txtBalance)
        Me.Panel11.Controls.Add(Me.UltraLabel6)
        resources.ApplyResources(Me.Panel11, "Panel11")
        Me.Panel11.Name = "Panel11"
        '
        'txtBalance
        '
        resources.ApplyResources(Appearance147, "Appearance147")
        resources.ApplyResources(Appearance147.FontData, "Appearance147.FontData")
        Appearance147.ForceApplyResources = "FontData|"
        Me.txtBalance.Appearance = Appearance147
        resources.ApplyResources(Me.txtBalance, "txtBalance")
        Me.txtBalance.Name = "txtBalance"
        Me.txtBalance.ReadOnly = true
        Me.txtBalance.TabStop = false
        '
        'UltraLabel6
        '
        resources.ApplyResources(Appearance148, "Appearance148")
        resources.ApplyResources(Appearance148.FontData, "Appearance148.FontData")
        Appearance148.ForceApplyResources = "FontData|"
        Me.UltraLabel6.Appearance = Appearance148
        resources.ApplyResources(Me.UltraLabel6, "UltraLabel6")
        Me.UltraLabel6.Name = "UltraLabel6"
        '
        'Panel12
        '
        Me.Panel12.Controls.Add(Me.txtSharedBody)
        Me.Panel12.Controls.Add(Me.UltraLabel7)
        resources.ApplyResources(Me.Panel12, "Panel12")
        Me.Panel12.Name = "Panel12"
        '
        'txtSharedBody
        '
        resources.ApplyResources(Appearance149, "Appearance149")
        resources.ApplyResources(Appearance149.FontData, "Appearance149.FontData")
        Appearance149.ForceApplyResources = "FontData|"
        Me.txtSharedBody.Appearance = Appearance149
        resources.ApplyResources(Me.txtSharedBody, "txtSharedBody")
        Me.txtSharedBody.Name = "txtSharedBody"
        Me.txtSharedBody.ReadOnly = true
        Me.txtSharedBody.TabStop = false
        '
        'UltraLabel7
        '
        resources.ApplyResources(Appearance150, "Appearance150")
        resources.ApplyResources(Appearance150.FontData, "Appearance150.FontData")
        Appearance150.ForceApplyResources = "FontData|"
        Me.UltraLabel7.Appearance = Appearance150
        resources.ApplyResources(Me.UltraLabel7, "UltraLabel7")
        Me.UltraLabel7.Name = "UltraLabel7"
        '
        'Panel14
        '
        Me.Panel14.Controls.Add(Me.txtSharedHeal)
        Me.Panel14.Controls.Add(Me.UltraLabel8)
        resources.ApplyResources(Me.Panel14, "Panel14")
        Me.Panel14.Name = "Panel14"
        '
        'txtSharedHeal
        '
        resources.ApplyResources(Appearance151, "Appearance151")
        resources.ApplyResources(Appearance151.FontData, "Appearance151.FontData")
        Appearance151.ForceApplyResources = "FontData|"
        Me.txtSharedHeal.Appearance = Appearance151
        resources.ApplyResources(Me.txtSharedHeal, "txtSharedHeal")
        Me.txtSharedHeal.Name = "txtSharedHeal"
        Me.txtSharedHeal.ReadOnly = true
        Me.txtSharedHeal.TabStop = false
        '
        'UltraLabel8
        '
        resources.ApplyResources(Appearance152, "Appearance152")
        resources.ApplyResources(Appearance152.FontData, "Appearance152.FontData")
        Appearance152.ForceApplyResources = "FontData|"
        Me.UltraLabel8.Appearance = Appearance152
        resources.ApplyResources(Me.UltraLabel8, "UltraLabel8")
        Me.UltraLabel8.Name = "UltraLabel8"
        '
        'Panel15
        '
        Me.Panel15.Controls.Add(Me.txtSharingPayment)
        Me.Panel15.Controls.Add(Me.UltraLabel9)
        resources.ApplyResources(Me.Panel15, "Panel15")
        Me.Panel15.Name = "Panel15"
        '
        'txtSharingPayment
        '
        resources.ApplyResources(Appearance153, "Appearance153")
        resources.ApplyResources(Appearance153.FontData, "Appearance153.FontData")
        Appearance153.ForceApplyResources = "FontData|"
        Me.txtSharingPayment.Appearance = Appearance153
        resources.ApplyResources(Me.txtSharingPayment, "txtSharingPayment")
        Me.txtSharingPayment.Name = "txtSharingPayment"
        Me.txtSharingPayment.ReadOnly = true
        Me.txtSharingPayment.TabStop = false
        '
        'UltraLabel9
        '
        resources.ApplyResources(Appearance154, "Appearance154")
        resources.ApplyResources(Appearance154.FontData, "Appearance154.FontData")
        Appearance154.ForceApplyResources = "FontData|"
        Me.UltraLabel9.Appearance = Appearance154
        resources.ApplyResources(Me.UltraLabel9, "UltraLabel9")
        Me.UltraLabel9.Name = "UltraLabel9"
        '
        'Panel9
        '
        Me.Panel9.Controls.Add(Me.grdAvailablePayment)
        resources.ApplyResources(Me.Panel9, "Panel9")
        Me.Panel9.Name = "Panel9"
        '
        'grdAvailablePayment
        '
        Me.grdAvailablePayment.CalcManager = Me.UltraCalcManager1
        Me.grdAvailablePayment.DataSource = Me.dsAvailablePayment
        Appearance137.BackColor = System.Drawing.Color.White
        resources.ApplyResources(Appearance137.FontData, "Appearance137.FontData")
        resources.ApplyResources(Appearance137, "Appearance137")
        Appearance137.ForceApplyResources = "FontData|"
        Me.grdAvailablePayment.DisplayLayout.Appearance = Appearance137
        UltraGridColumn50.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn50.Header, "UltraGridColumn50.Header")
        UltraGridColumn50.Header.VisiblePosition = 0
        UltraGridColumn50.Width = 17
        UltraGridColumn50.ForceApplyResources = "Header"
        UltraGridColumn51.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn51.Header.VisiblePosition = 5
        UltraGridColumn51.Hidden = true
        UltraGridColumn52.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance80, "Appearance80")
        Appearance80.ForceApplyResources = ""
        UltraGridColumn52.CellAppearance = Appearance80
        resources.ApplyResources(Appearance81, "Appearance81")
        Appearance81.ForceApplyResources = ""
        UltraGridColumn52.Header.Appearance = Appearance81
        resources.ApplyResources(UltraGridColumn52.Header, "UltraGridColumn52.Header")
        UltraGridColumn52.Header.VisiblePosition = 2
        UltraGridColumn52.Hidden = true
        UltraGridColumn52.Width = 55
        UltraGridColumn52.ForceApplyResources = "Header"
        UltraGridColumn53.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance82, "Appearance82")
        Appearance82.ForceApplyResources = ""
        UltraGridColumn53.CellAppearance = Appearance82
        resources.ApplyResources(UltraGridColumn53, "UltraGridColumn53")
        resources.ApplyResources(Appearance83, "Appearance83")
        Appearance83.ForceApplyResources = ""
        UltraGridColumn53.Header.Appearance = Appearance83
        resources.ApplyResources(UltraGridColumn53.Header, "UltraGridColumn53.Header")
        UltraGridColumn53.Header.VisiblePosition = 3
        UltraGridColumn53.Width = 96
        UltraGridColumn53.ForceApplyResources = "|Header"
        UltraGridColumn54.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance84, "Appearance84")
        Appearance84.ForceApplyResources = ""
        UltraGridColumn54.CellAppearance = Appearance84
        resources.ApplyResources(UltraGridColumn54, "UltraGridColumn54")
        resources.ApplyResources(Appearance85, "Appearance85")
        Appearance85.ForceApplyResources = ""
        UltraGridColumn54.Header.Appearance = Appearance85
        resources.ApplyResources(UltraGridColumn54.Header, "UltraGridColumn54.Header")
        UltraGridColumn54.Header.VisiblePosition = 4
        UltraGridColumn54.Width = 109
        UltraGridColumn54.ForceApplyResources = "|Header"
        UltraGridColumn55.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn55.Header, "UltraGridColumn55.Header")
        UltraGridColumn55.Header.VisiblePosition = 1
        UltraGridColumn55.Width = 90
        UltraGridColumn55.ForceApplyResources = "Header"
        UltraGridBand4.Columns.AddRange(New Object() {UltraGridColumn50, UltraGridColumn51, UltraGridColumn52, UltraGridColumn53, UltraGridColumn54, UltraGridColumn55})
        resources.ApplyResources(Appearance86, "Appearance86")
        Appearance86.ForceApplyResources = ""
        UltraGridBand4.Header.Appearance = Appearance86
        UltraGridBand4.Header.Caption = resources.GetString("resource.Caption1")
        UltraGridBand4.HeaderVisible = true
        resources.ApplyResources(Appearance87.FontData, "Appearance87.FontData")
        Appearance87.ForceApplyResources = "FontData"
        UltraGridBand4.Override.CellAppearance = Appearance87
        UltraGridBand4.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        Appearance88.BackColor = System.Drawing.Color.Bisque
        Appearance88.ForeColor = System.Drawing.Color.Black
        UltraGridBand4.Override.SelectedRowAppearance = Appearance88
        Me.grdAvailablePayment.DisplayLayout.BandsSerializer.Add(UltraGridBand4)
        Appearance138.BackColor = System.Drawing.Color.Transparent
        resources.ApplyResources(Appearance138.FontData, "Appearance138.FontData")
        resources.ApplyResources(Appearance138, "Appearance138")
        Appearance138.ForceApplyResources = "FontData|"
        Me.grdAvailablePayment.DisplayLayout.Override.CardAreaAppearance = Appearance138
        Appearance139.BackColor = System.Drawing.Color.FromArgb(CType(CType(175,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(130,Byte),Integer))
        Appearance139.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(99,Byte),Integer), CType(CType(122,Byte),Integer), CType(CType(68,Byte),Integer))
        Appearance139.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance139.FontData, "Appearance139.FontData")
        Appearance139.ForeColor = System.Drawing.Color.White
        Appearance139.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        resources.ApplyResources(Appearance139, "Appearance139")
        Appearance139.ForceApplyResources = "FontData|"
        Me.grdAvailablePayment.DisplayLayout.Override.HeaderAppearance = Appearance139
        Appearance140.BackColor = System.Drawing.Color.FromArgb(CType(CType(175,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(130,Byte),Integer))
        Appearance140.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(99,Byte),Integer), CType(CType(122,Byte),Integer), CType(CType(68,Byte),Integer))
        Appearance140.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance140.FontData, "Appearance140.FontData")
        resources.ApplyResources(Appearance140, "Appearance140")
        Appearance140.ForceApplyResources = "FontData|"
        Me.grdAvailablePayment.DisplayLayout.Override.RowSelectorAppearance = Appearance140
        Appearance141.BackColor = System.Drawing.Color.FromArgb(CType(CType(251,Byte),Integer), CType(CType(230,Byte),Integer), CType(CType(148,Byte),Integer))
        Appearance141.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(238,Byte),Integer), CType(CType(149,Byte),Integer), CType(CType(21,Byte),Integer))
        Appearance141.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance141.FontData, "Appearance141.FontData")
        resources.ApplyResources(Appearance141, "Appearance141")
        Appearance141.ForceApplyResources = "FontData|"
        Me.grdAvailablePayment.DisplayLayout.Override.SelectedRowAppearance = Appearance141
        resources.ApplyResources(Me.grdAvailablePayment, "grdAvailablePayment")
        Me.grdAvailablePayment.Name = "grdAvailablePayment"
        '
        'dsAvailablePayment
        '
        UltraDataColumn49.DataType = GetType(Boolean)
        UltraDataColumn50.DataType = GetType(Integer)
        UltraDataColumn51.DataType = GetType(Integer)
        UltraDataColumn52.DataType = GetType(Integer)
        UltraDataColumn53.DataType = GetType(Integer)
        Me.dsAvailablePayment.Band.Columns.AddRange(New Object() {UltraDataColumn49, UltraDataColumn50, UltraDataColumn51, UltraDataColumn52, UltraDataColumn53, UltraDataColumn54})
        '
        'Panel3
        '
        Me.Panel3.BackColor = System.Drawing.Color.FromArgb(CType(CType(238,Byte),Integer), CType(CType(238,Byte),Integer), CType(CType(255,Byte),Integer))
        Me.Panel3.Controls.Add(Me.Panel7)
        Me.Panel3.Controls.Add(Me.Panel6)
        Me.Panel3.Controls.Add(Me.Panel5)
        Me.Panel3.Controls.Add(Me.Panel4)
        resources.ApplyResources(Me.Panel3, "Panel3")
        Me.Panel3.Name = "Panel3"
        '
        'Panel7
        '
        resources.ApplyResources(Me.Panel7, "Panel7")
        Me.Panel7.Name = "Panel7"
        '
        'Panel6
        '
        Me.Panel6.Controls.Add(Me.txtSharedPayment)
        Me.Panel6.Controls.Add(Me.UltraLabel4)
        resources.ApplyResources(Me.Panel6, "Panel6")
        Me.Panel6.Name = "Panel6"
        '
        'txtSharedPayment
        '
        resources.ApplyResources(Appearance155, "Appearance155")
        resources.ApplyResources(Appearance155.FontData, "Appearance155.FontData")
        Appearance155.ForceApplyResources = "FontData|"
        Me.txtSharedPayment.Appearance = Appearance155
        resources.ApplyResources(Me.txtSharedPayment, "txtSharedPayment")
        Me.txtSharedPayment.Name = "txtSharedPayment"
        Me.txtSharedPayment.ReadOnly = true
        Me.txtSharedPayment.TabStop = false
        '
        'UltraLabel4
        '
        resources.ApplyResources(Appearance156, "Appearance156")
        resources.ApplyResources(Appearance156.FontData, "Appearance156.FontData")
        Appearance156.ForceApplyResources = "FontData|"
        Me.UltraLabel4.Appearance = Appearance156
        resources.ApplyResources(Me.UltraLabel4, "UltraLabel4")
        Me.UltraLabel4.Name = "UltraLabel4"
        '
        'Panel5
        '
        Me.Panel5.Controls.Add(Me.txtPayment)
        Me.Panel5.Controls.Add(Me.UltraLabel3)
        resources.ApplyResources(Me.Panel5, "Panel5")
        Me.Panel5.Name = "Panel5"
        '
        'txtPayment
        '
        resources.ApplyResources(Appearance157, "Appearance157")
        resources.ApplyResources(Appearance157.FontData, "Appearance157.FontData")
        Appearance157.ForceApplyResources = "FontData|"
        Me.txtPayment.Appearance = Appearance157
        resources.ApplyResources(Me.txtPayment, "txtPayment")
        Me.txtPayment.Name = "txtPayment"
        Me.txtPayment.ReadOnly = true
        Me.txtPayment.TabStop = false
        '
        'UltraLabel3
        '
        resources.ApplyResources(Appearance159, "Appearance159")
        resources.ApplyResources(Appearance159.FontData, "Appearance159.FontData")
        Appearance159.ForceApplyResources = "FontData|"
        Me.UltraLabel3.Appearance = Appearance159
        resources.ApplyResources(Me.UltraLabel3, "UltraLabel3")
        Me.UltraLabel3.Name = "UltraLabel3"
        '
        'Panel4
        '
        Me.Panel4.Controls.Add(Me.txtSalePrice)
        Me.Panel4.Controls.Add(Me.UltraLabel2)
        resources.ApplyResources(Me.Panel4, "Panel4")
        Me.Panel4.Name = "Panel4"
        '
        'txtSalePrice
        '
        resources.ApplyResources(Appearance160, "Appearance160")
        resources.ApplyResources(Appearance160.FontData, "Appearance160.FontData")
        Appearance160.ForceApplyResources = "FontData|"
        Me.txtSalePrice.Appearance = Appearance160
        resources.ApplyResources(Me.txtSalePrice, "txtSalePrice")
        Me.txtSalePrice.Name = "txtSalePrice"
        Me.txtSalePrice.ReadOnly = true
        Me.txtSalePrice.TabStop = false
        '
        'UltraLabel2
        '
        resources.ApplyResources(Appearance161, "Appearance161")
        resources.ApplyResources(Appearance161.FontData, "Appearance161.FontData")
        Appearance161.ForceApplyResources = "FontData|"
        Me.UltraLabel2.Appearance = Appearance161
        resources.ApplyResources(Me.UltraLabel2, "UltraLabel2")
        Me.UltraLabel2.Name = "UltraLabel2"
        '
        'grdPayments
        '
        Me.grdPayments.CalcManager = Me.UltraCalcManager1
        Me.grdPayments.DataSource = Me.dsPayment
        Appearance162.BackColor = System.Drawing.Color.WhiteSmoke
        Appearance162.BackColor2 = System.Drawing.Color.White
        Appearance162.BackHatchStyle = Infragistics.Win.BackHatchStyle.LightHorizontal
        resources.ApplyResources(Appearance162.FontData, "Appearance162.FontData")
        resources.ApplyResources(Appearance162, "Appearance162")
        Appearance162.ForceApplyResources = "FontData|"
        Me.grdPayments.DisplayLayout.Appearance = Appearance162
        UltraGridColumn56.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance89, "Appearance89")
        Appearance89.ForceApplyResources = ""
        UltraGridColumn56.CellAppearance = Appearance89
        resources.ApplyResources(Appearance90, "Appearance90")
        Appearance90.ForceApplyResources = ""
        UltraGridColumn56.Header.Appearance = Appearance90
        UltraGridColumn56.Header.VisiblePosition = 0
        UltraGridColumn56.Hidden = true
        UltraGridColumn57.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance94, "Appearance94")
        Appearance94.ForceApplyResources = ""
        UltraGridColumn57.CellAppearance = Appearance94
        resources.ApplyResources(Appearance95, "Appearance95")
        Appearance95.ForceApplyResources = ""
        UltraGridColumn57.Header.Appearance = Appearance95
        UltraGridColumn57.Header.VisiblePosition = 1
        UltraGridColumn57.Hidden = true
        UltraGridColumn58.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance96, "Appearance96")
        Appearance96.ForceApplyResources = ""
        UltraGridColumn58.CellAppearance = Appearance96
        resources.ApplyResources(Appearance97, "Appearance97")
        Appearance97.ForceApplyResources = ""
        UltraGridColumn58.Header.Appearance = Appearance97
        resources.ApplyResources(UltraGridColumn58.Header, "UltraGridColumn58.Header")
        UltraGridColumn58.Header.VisiblePosition = 2
        UltraGridColumn58.Hidden = true
        UltraGridColumn58.ForceApplyResources = "Header"
        UltraGridColumn59.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance98, "Appearance98")
        Appearance98.ForceApplyResources = ""
        UltraGridColumn59.CellAppearance = Appearance98
        resources.ApplyResources(UltraGridColumn59, "UltraGridColumn59")
        resources.ApplyResources(Appearance99, "Appearance99")
        Appearance99.ForceApplyResources = ""
        UltraGridColumn59.Header.Appearance = Appearance99
        resources.ApplyResources(UltraGridColumn59.Header, "UltraGridColumn59.Header")
        UltraGridColumn59.Header.VisiblePosition = 6
        UltraGridColumn59.Width = 98
        UltraGridColumn59.ForceApplyResources = "|Header"
        UltraGridColumn60.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance100, "Appearance100")
        Appearance100.ForceApplyResources = ""
        UltraGridColumn60.CellAppearance = Appearance100
        resources.ApplyResources(Appearance101, "Appearance101")
        Appearance101.ForceApplyResources = ""
        UltraGridColumn60.Header.Appearance = Appearance101
        UltraGridColumn60.Header.VisiblePosition = 10
        UltraGridColumn60.Hidden = true
        UltraGridColumn61.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance102, "Appearance102")
        Appearance102.ForceApplyResources = ""
        UltraGridColumn61.CellAppearance = Appearance102
        resources.ApplyResources(Appearance103, "Appearance103")
        Appearance103.ForceApplyResources = ""
        UltraGridColumn61.Header.Appearance = Appearance103
        resources.ApplyResources(UltraGridColumn61.Header, "UltraGridColumn61.Header")
        UltraGridColumn61.Header.VisiblePosition = 7
        UltraGridColumn61.Width = 118
        UltraGridColumn61.ForceApplyResources = "Header"
        UltraGridColumn62.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance104, "Appearance104")
        Appearance104.ForceApplyResources = ""
        UltraGridColumn62.CellAppearance = Appearance104
        resources.ApplyResources(Appearance105, "Appearance105")
        Appearance105.ForceApplyResources = ""
        UltraGridColumn62.Header.Appearance = Appearance105
        resources.ApplyResources(UltraGridColumn62.Header, "UltraGridColumn62.Header")
        UltraGridColumn62.Header.VisiblePosition = 4
        UltraGridColumn62.Width = 68
        UltraGridColumn62.ForceApplyResources = "Header"
        UltraGridColumn63.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance106, "Appearance106")
        Appearance106.ForceApplyResources = ""
        UltraGridColumn63.CellAppearance = Appearance106
        resources.ApplyResources(Appearance107, "Appearance107")
        Appearance107.ForceApplyResources = ""
        UltraGridColumn63.Header.Appearance = Appearance107
        resources.ApplyResources(UltraGridColumn63.Header, "UltraGridColumn63.Header")
        UltraGridColumn63.Header.VisiblePosition = 12
        UltraGridColumn63.Width = 67
        UltraGridColumn63.ForceApplyResources = "Header"
        resources.ApplyResources(Appearance108, "Appearance108")
        Appearance108.ForceApplyResources = ""
        UltraGridColumn64.CellAppearance = Appearance108
        resources.ApplyResources(Appearance109, "Appearance109")
        Appearance109.ForceApplyResources = ""
        UltraGridColumn64.Header.Appearance = Appearance109
        resources.ApplyResources(UltraGridColumn64.Header, "UltraGridColumn64.Header")
        UltraGridColumn64.Header.VisiblePosition = 3
        UltraGridColumn64.Hidden = true
        UltraGridColumn64.Width = 71
        UltraGridColumn64.ForceApplyResources = "Header"
        resources.ApplyResources(Appearance110, "Appearance110")
        Appearance110.ForceApplyResources = ""
        UltraGridColumn65.CellAppearance = Appearance110
        resources.ApplyResources(Appearance111, "Appearance111")
        Appearance111.ForceApplyResources = ""
        UltraGridColumn65.Header.Appearance = Appearance111
        resources.ApplyResources(UltraGridColumn65.Header, "UltraGridColumn65.Header")
        UltraGridColumn65.Header.VisiblePosition = 9
        UltraGridColumn65.Hidden = true
        UltraGridColumn65.Width = 95
        UltraGridColumn65.ForceApplyResources = "Header"
        UltraGridColumn66.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance112, "Appearance112")
        Appearance112.ForceApplyResources = ""
        UltraGridColumn66.CellAppearance = Appearance112
        resources.ApplyResources(Appearance113, "Appearance113")
        Appearance113.ForceApplyResources = ""
        UltraGridColumn66.Header.Appearance = Appearance113
        UltraGridColumn66.Header.VisiblePosition = 13
        UltraGridColumn66.Hidden = true
        UltraGridColumn67.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance114, "Appearance114")
        Appearance114.ForceApplyResources = ""
        UltraGridColumn67.CellAppearance = Appearance114
        resources.ApplyResources(Appearance115, "Appearance115")
        Appearance115.ForceApplyResources = ""
        UltraGridColumn67.Header.Appearance = Appearance115
        resources.ApplyResources(UltraGridColumn67.Header, "UltraGridColumn67.Header")
        UltraGridColumn67.Header.VisiblePosition = 11
        UltraGridColumn67.Hidden = true
        UltraGridColumn67.Width = 116
        UltraGridColumn67.ForceApplyResources = "Header"
        UltraGridColumn68.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance116, "Appearance116")
        Appearance116.ForceApplyResources = ""
        UltraGridColumn68.CellAppearance = Appearance116
        resources.ApplyResources(Appearance117, "Appearance117")
        Appearance117.ForceApplyResources = ""
        UltraGridColumn68.Header.Appearance = Appearance117
        resources.ApplyResources(UltraGridColumn68.Header, "UltraGridColumn68.Header")
        UltraGridColumn68.Header.VisiblePosition = 5
        UltraGridColumn68.Width = 89
        UltraGridColumn68.ForceApplyResources = "Header"
        UltraGridColumn69.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance118, "Appearance118")
        Appearance118.ForceApplyResources = ""
        UltraGridColumn69.CellAppearance = Appearance118
        resources.ApplyResources(UltraGridColumn69.Header, "UltraGridColumn69.Header")
        UltraGridColumn69.Header.VisiblePosition = 14
        UltraGridColumn69.ForceApplyResources = "Header"
        resources.ApplyResources(Appearance119, "Appearance119")
        Appearance119.ForceApplyResources = ""
        UltraGridColumn70.CellAppearance = Appearance119
        UltraGridColumn70.Formula = "if( [invoice_type]=""2"" , ""二聯式"" , if( [invoice_type]=""3"" , ""三聯式"" , """" ) )"
        resources.ApplyResources(Appearance120, "Appearance120")
        Appearance120.ForceApplyResources = ""
        UltraGridColumn70.Header.Appearance = Appearance120
        resources.ApplyResources(UltraGridColumn70.Header, "UltraGridColumn70.Header")
        UltraGridColumn70.Header.VisiblePosition = 8
        UltraGridColumn70.Hidden = true
        UltraGridColumn70.Width = 77
        UltraGridColumn70.ForceApplyResources = "Header"
        UltraGridBand5.Columns.AddRange(New Object() {UltraGridColumn56, UltraGridColumn57, UltraGridColumn58, UltraGridColumn59, UltraGridColumn60, UltraGridColumn61, UltraGridColumn62, UltraGridColumn63, UltraGridColumn64, UltraGridColumn65, UltraGridColumn66, UltraGridColumn67, UltraGridColumn68, UltraGridColumn69, UltraGridColumn70})
        resources.ApplyResources(Appearance121.FontData, "Appearance121.FontData")
        Appearance121.ForceApplyResources = "FontData"
        UltraGridBand5.Header.Appearance = Appearance121
        UltraGridBand5.Override.AllowAddNew = Infragistics.Win.UltraWinGrid.AllowAddNew.Yes
        resources.ApplyResources(Appearance127.FontData, "Appearance127.FontData")
        Appearance127.ForceApplyResources = "FontData"
        UltraGridBand5.Override.CellAppearance = Appearance127
        UltraGridBand5.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        resources.ApplyResources(Appearance128.FontData, "Appearance128.FontData")
        Appearance128.ForceApplyResources = "FontData"
        UltraGridBand5.Override.HeaderAppearance = Appearance128
        UltraGridBand5.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[True]
        UltraGridBand5.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
        Me.grdPayments.DisplayLayout.BandsSerializer.Add(UltraGridBand5)
        Me.grdPayments.DisplayLayout.InterBandSpacing = 10
        Me.grdPayments.DisplayLayout.Override.BorderStyleHeader = Infragistics.Win.UIElementBorderStyle.Etched
        Me.grdPayments.DisplayLayout.Override.BorderStyleRowSelector = Infragistics.Win.UIElementBorderStyle.Solid
        Appearance199.BackColor = System.Drawing.Color.Transparent
        resources.ApplyResources(Appearance199.FontData, "Appearance199.FontData")
        resources.ApplyResources(Appearance199, "Appearance199")
        Appearance199.ForceApplyResources = "FontData|"
        Me.grdPayments.DisplayLayout.Override.CardAreaAppearance = Appearance199
        Appearance200.BackColor = System.Drawing.Color.LightYellow
        Appearance200.BackColor2 = System.Drawing.Color.PaleGoldenrod
        Appearance200.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance200.FontData, "Appearance200.FontData")
        resources.ApplyResources(Appearance200, "Appearance200")
        Appearance200.ForceApplyResources = "FontData|"
        Me.grdPayments.DisplayLayout.Override.CellAppearance = Appearance200
        Me.grdPayments.DisplayLayout.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        Appearance201.BackColor = System.Drawing.Color.MediumOrchid
        Appearance201.BackColor2 = System.Drawing.Color.Indigo
        Appearance201.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance201.FontData, "Appearance201.FontData")
        Appearance201.ForeColor = System.Drawing.Color.WhiteSmoke
        Appearance201.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        resources.ApplyResources(Appearance201, "Appearance201")
        Appearance201.ForceApplyResources = "FontData|"
        Me.grdPayments.DisplayLayout.Override.HeaderAppearance = Appearance201
        Appearance202.BackColor = System.Drawing.Color.Transparent
        Appearance202.ForeColor = System.Drawing.Color.Indigo
        resources.ApplyResources(Appearance202.FontData, "Appearance202.FontData")
        resources.ApplyResources(Appearance202, "Appearance202")
        Appearance202.ForceApplyResources = "FontData|"
        Me.grdPayments.DisplayLayout.Override.RowSelectorAppearance = Appearance202
        Me.grdPayments.DisplayLayout.Override.RowSelectorWidth = 10
        Me.grdPayments.DisplayLayout.Override.RowSpacingAfter = 3
        Me.grdPayments.DisplayLayout.Override.RowSpacingBefore = 3
        Appearance203.BackColor = System.Drawing.Color.Indigo
        Appearance203.BackGradientStyle = Infragistics.Win.GradientStyle.None
        Appearance203.BackHatchStyle = Infragistics.Win.BackHatchStyle.None
        Appearance203.ForeColor = System.Drawing.Color.WhiteSmoke
        resources.ApplyResources(Appearance203.FontData, "Appearance203.FontData")
        resources.ApplyResources(Appearance203, "Appearance203")
        Appearance203.ForceApplyResources = "FontData|"
        Me.grdPayments.DisplayLayout.Override.SelectedRowAppearance = Appearance203
        Me.grdPayments.DisplayLayout.RowConnectorColor = System.Drawing.Color.FromArgb(CType(CType(0,Byte),Integer), CType(CType(0,Byte),Integer), CType(CType(192,Byte),Integer))
        Me.grdPayments.DisplayLayout.RowConnectorStyle = Infragistics.Win.UltraWinGrid.RowConnectorStyle.Solid
        Me.grdPayments.DisplayLayout.ViewStyle = Infragistics.Win.UltraWinGrid.ViewStyle.SingleBand
        resources.ApplyResources(Me.grdPayments, "grdPayments")
        Me.grdPayments.Name = "grdPayments"
        '
        'dsPayment
        '
        UltraDataColumn55.DataType = GetType(System.Guid)
        UltraDataColumn58.DataType = GetType(Integer)
        UltraDataColumn68.DataType = GetType(Boolean)
        Me.dsPayment.Band.Columns.AddRange(New Object() {UltraDataColumn55, UltraDataColumn56, UltraDataColumn57, UltraDataColumn58, UltraDataColumn59, UltraDataColumn60, UltraDataColumn61, UltraDataColumn62, UltraDataColumn63, UltraDataColumn64, UltraDataColumn65, UltraDataColumn66, UltraDataColumn67, UltraDataColumn68})
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.btnCustSelect)
        Me.Panel1.Controls.Add(Me.txtOrderNum)
        Me.Panel1.Controls.Add(Me.UltraLabel1)
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Name = "Panel1"
        '
        'btnCustSelect
        '
        Appearance37.Image = CType(resources.GetObject("Appearance37.Image"),Object)
        resources.ApplyResources(Appearance37.FontData, "Appearance37.FontData")
        resources.ApplyResources(Appearance37, "Appearance37")
        Appearance37.ForceApplyResources = "FontData|"
        Me.btnCustSelect.Appearance = Appearance37
        resources.ApplyResources(Me.btnCustSelect, "btnCustSelect")
        Me.btnCustSelect.Name = "btnCustSelect"
        '
        'txtOrderNum
        '
        Appearance91.BackColor = System.Drawing.Color.FromArgb(CType(CType(255,Byte),Integer), CType(CType(238,Byte),Integer), CType(CType(238,Byte),Integer))
        resources.ApplyResources(Appearance91.FontData, "Appearance91.FontData")
        resources.ApplyResources(Appearance91, "Appearance91")
        Appearance91.ForceApplyResources = "FontData|"
        Me.txtOrderNum.Appearance = Appearance91
        Me.txtOrderNum.BackColor = System.Drawing.Color.FromArgb(CType(CType(255,Byte),Integer), CType(CType(238,Byte),Integer), CType(CType(238,Byte),Integer))
        resources.ApplyResources(Me.txtOrderNum, "txtOrderNum")
        Me.txtOrderNum.Name = "txtOrderNum"
        Me.txtOrderNum.ReadOnly = true
        Me.txtOrderNum.TabStop = false
        '
        'UltraLabel1
        '
        resources.ApplyResources(Appearance92, "Appearance92")
        resources.ApplyResources(Appearance92.FontData, "Appearance92.FontData")
        Appearance92.ForceApplyResources = "FontData|"
        Me.UltraLabel1.Appearance = Appearance92
        resources.ApplyResources(Me.UltraLabel1, "UltraLabel1")
        Me.UltraLabel1.Name = "UltraLabel1"
        '
        '_frm收款分配_Toolbars_Dock_Area_Left
        '
        Me._frm收款分配_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm收款分配_Toolbars_Dock_Area_Left.BackColor = System.Drawing.SystemColors.Control
        Me._frm收款分配_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._frm收款分配_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frm收款分配_Toolbars_Dock_Area_Left, "_frm收款分配_Toolbars_Dock_Area_Left")
        Me._frm收款分配_Toolbars_Dock_Area_Left.Name = "_frm收款分配_Toolbars_Dock_Area_Left"
        Me._frm收款分配_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frm收款分配_Toolbars_Dock_Area_Right
        '
        Me._frm收款分配_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm收款分配_Toolbars_Dock_Area_Right.BackColor = System.Drawing.SystemColors.Control
        Me._frm收款分配_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._frm收款分配_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frm收款分配_Toolbars_Dock_Area_Right, "_frm收款分配_Toolbars_Dock_Area_Right")
        Me._frm收款分配_Toolbars_Dock_Area_Right.Name = "_frm收款分配_Toolbars_Dock_Area_Right"
        Me._frm收款分配_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frm收款分配_Toolbars_Dock_Area_Top
        '
        Me._frm收款分配_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm收款分配_Toolbars_Dock_Area_Top.BackColor = System.Drawing.SystemColors.Control
        Me._frm收款分配_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._frm收款分配_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frm收款分配_Toolbars_Dock_Area_Top, "_frm收款分配_Toolbars_Dock_Area_Top")
        Me._frm收款分配_Toolbars_Dock_Area_Top.Name = "_frm收款分配_Toolbars_Dock_Area_Top"
        Me._frm收款分配_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frm收款分配_Toolbars_Dock_Area_Bottom
        '
        Me._frm收款分配_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm收款分配_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.SystemColors.Control
        Me._frm收款分配_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._frm收款分配_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frm收款分配_Toolbars_Dock_Area_Bottom, "_frm收款分配_Toolbars_Dock_Area_Bottom")
        Me._frm收款分配_Toolbars_Dock_Area_Bottom.Name = "_frm收款分配_Toolbars_Dock_Area_Bottom"
        Me._frm收款分配_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'bwLoadOrderHeader
        '
        '
        'bwLoadOrder
        '
        '
        'bwUpdate
        '
        '
        'bwDeleteHistory
        '
        '
        'frm收款分配_v1
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.frm收款分配_Fill_Panel)
        Me.Controls.Add(Me._frm收款分配_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._frm收款分配_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._frm收款分配_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me._frm收款分配_Toolbars_Dock_Area_Top)
        Me.Name = "frm收款分配_v1"
        CType(Me.UltraToolbarsManager1,System.ComponentModel.ISupportInitialize).EndInit
        Me.frm收款分配_Fill_Panel.ClientArea.ResumeLayout(false)
        Me.frm收款分配_Fill_Panel.ResumeLayout(false)
        Me.pnlBodyItems.ResumeLayout(false)
        CType(Me.grdProdList,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.UltraCalcManager1,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.dsBodyItems,System.ComponentModel.ISupportInitialize).EndInit
        Me.pnlHealItems.ResumeLayout(false)
        CType(Me.grdItems,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.dsHealItems,System.ComponentModel.ISupportInitialize).EndInit
        Me.Panel2.ResumeLayout(false)
        Me.Panel13.ResumeLayout(false)
        CType(Me.grdPaymentHistory,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.dsSharedPaymentHistory,System.ComponentModel.ISupportInitialize).EndInit
        Me.Panel8.ResumeLayout(false)
        Me.Panel10.ResumeLayout(false)
        Me.Panel11.ResumeLayout(false)
        CType(Me.txtBalance,System.ComponentModel.ISupportInitialize).EndInit
        Me.Panel12.ResumeLayout(false)
        CType(Me.txtSharedBody,System.ComponentModel.ISupportInitialize).EndInit
        Me.Panel14.ResumeLayout(false)
        CType(Me.txtSharedHeal,System.ComponentModel.ISupportInitialize).EndInit
        Me.Panel15.ResumeLayout(false)
        CType(Me.txtSharingPayment,System.ComponentModel.ISupportInitialize).EndInit
        Me.Panel9.ResumeLayout(false)
        CType(Me.grdAvailablePayment,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.dsAvailablePayment,System.ComponentModel.ISupportInitialize).EndInit
        Me.Panel3.ResumeLayout(false)
        Me.Panel6.ResumeLayout(false)
        CType(Me.txtSharedPayment,System.ComponentModel.ISupportInitialize).EndInit
        Me.Panel5.ResumeLayout(false)
        CType(Me.txtPayment,System.ComponentModel.ISupportInitialize).EndInit
        Me.Panel4.ResumeLayout(false)
        CType(Me.txtSalePrice,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.grdPayments,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.dsPayment,System.ComponentModel.ISupportInitialize).EndInit
        Me.Panel1.ResumeLayout(false)
        Me.Panel1.PerformLayout
        CType(Me.txtOrderNum,System.ComponentModel.ISupportInitialize).EndInit
        Me.ResumeLayout(false)

End Sub
    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents frm收款分配_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents _frm收款分配_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frm收款分配_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frm收款分配_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frm收款分配_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtOrderNum As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents dsPayment As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents grdPayments As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents Panel4 As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel7 As System.Windows.Forms.Panel
    Friend WithEvents Panel6 As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel4 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel5 As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel3 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtSalePrice As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents Panel8 As System.Windows.Forms.Panel
    Friend WithEvents txtSharedPayment As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents txtPayment As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents pnlBodyItems As System.Windows.Forms.Panel
    Friend WithEvents pnlHealItems As System.Windows.Forms.Panel
    Friend WithEvents dsHealItems As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents dsBodyItems As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents grdProdList As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents grdItems As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents bwLoadOrderHeader As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwLoadOrder As System.ComponentModel.BackgroundWorker
    Friend WithEvents UltraCalcManager1 As Infragistics.Win.UltraWinCalcManager.UltraCalcManager
    Friend WithEvents bwUpdate As System.ComponentModel.BackgroundWorker
    Friend WithEvents Panel13 As System.Windows.Forms.Panel
    Friend WithEvents grdPaymentHistory As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents dsSharedPaymentHistory As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents Panel10 As System.Windows.Forms.Panel
    Friend WithEvents Panel11 As System.Windows.Forms.Panel
    Friend WithEvents txtBalance As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel6 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel12 As System.Windows.Forms.Panel
    Friend WithEvents txtSharedBody As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel7 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel14 As System.Windows.Forms.Panel
    Friend WithEvents txtSharedHeal As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel8 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel15 As System.Windows.Forms.Panel
    Friend WithEvents txtSharingPayment As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel9 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel9 As System.Windows.Forms.Panel
    Friend WithEvents grdAvailablePayment As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents dsAvailablePayment As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents bwDeleteHistory As System.ComponentModel.BackgroundWorker
    Friend WithEvents btnCustSelect As Infragistics.Win.Misc.UltraButton
End Class
