<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class uc訂單明細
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(uc訂單明細))
        Dim Appearance98 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("healItems", -1)
        Dim UltraGridColumn1 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pkey")
        Dim UltraGridColumn2 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ord_pkey")
        Dim UltraGridColumn3 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("heal_detail_no")
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn4 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("method_code")
        Dim UltraGridColumn5 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("qty")
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn6 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_count")
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn7 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_price")
        Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn8 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("discount")
        Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance10 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn9 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_id")
        Dim UltraGridColumn10 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_date")
        Dim UltraGridColumn11 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("detail_name")
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn12 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_method")
        Dim UltraGridColumn13 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("master_name")
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn14 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("item_name")
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn15 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sys_sale_method")
        Dim UltraGridColumn16 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ord010")
        Dim UltraGridColumn17 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("RecordState")
        Dim UltraGridColumn18 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("additional_items")
        Dim UltraGridColumn19 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_type")
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn20 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("photo_track")
        Dim Appearance18 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance19 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn21 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("defined_price")
        Dim Appearance20 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance21 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn22 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("base_price")
        Dim Appearance22 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance23 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn23 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("shared_payment")
        Dim Appearance24 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance25 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn24 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("citems")
        Dim Appearance26 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance27 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand2 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("citems", 0)
        Dim UltraGridColumn25 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pkey")
        Dim UltraGridColumn26 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("parent_ckey")
        Dim UltraGridColumn27 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ord_pkey")
        Dim UltraGridColumn28 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("heal_detail_no")
        Dim Appearance28 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance29 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn29 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("detail_name")
        Dim Appearance30 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance31 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn30 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("qty")
        Dim Appearance32 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance33 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn31 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_count")
        Dim Appearance34 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance35 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn32 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_price")
        Dim Appearance36 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance37 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn33 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("discount")
        Dim Appearance38 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance39 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn34 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_name")
        Dim Appearance40 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance41 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn35 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_date")
        Dim Appearance42 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance43 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn36 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("therapy_status")
        Dim Appearance44 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance45 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn37 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_method")
        Dim Appearance46 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance47 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn38 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("defined_price")
        Dim Appearance48 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance49 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn39 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("shared_payment")
        Dim Appearance50 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance51 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance52 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance53 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance109 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance110 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance111 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance112 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance113 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataBand1 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("citems")
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("parent_ckey")
        Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ord_pkey")
        Dim UltraDataColumn4 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("heal_detail_no")
        Dim UltraDataColumn5 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("detail_name")
        Dim UltraDataColumn6 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("qty")
        Dim UltraDataColumn7 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_count")
        Dim UltraDataColumn8 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_price")
        Dim UltraDataColumn9 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("discount")
        Dim UltraDataColumn10 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_name")
        Dim UltraDataColumn11 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_date")
        Dim UltraDataColumn12 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("therapy_status")
        Dim UltraDataColumn13 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_method")
        Dim UltraDataColumn14 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("defined_price")
        Dim UltraDataColumn15 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("shared_payment")
        Dim UltraDataColumn16 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn17 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ord_pkey")
        Dim UltraDataColumn18 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("heal_detail_no")
        Dim UltraDataColumn19 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("method_code")
        Dim UltraDataColumn20 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("qty")
        Dim UltraDataColumn21 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_count")
        Dim UltraDataColumn22 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_price")
        Dim UltraDataColumn23 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("discount")
        Dim UltraDataColumn24 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_id")
        Dim UltraDataColumn25 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_date")
        Dim UltraDataColumn26 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("detail_name")
        Dim UltraDataColumn27 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_method")
        Dim UltraDataColumn28 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("master_name")
        Dim UltraDataColumn29 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("item_name")
        Dim UltraDataColumn30 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sys_sale_method")
        Dim UltraDataColumn31 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ord010")
        Dim UltraDataColumn32 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("RecordState")
        Dim UltraDataColumn33 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("additional_items")
        Dim UltraDataColumn34 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_type")
        Dim UltraDataColumn35 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("photo_track")
        Dim UltraDataColumn36 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("defined_price")
        Dim UltraDataColumn37 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("base_price")
        Dim UltraDataColumn38 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("shared_payment")
        Dim UltraDataColumn39 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn40 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("orderP_num")
        Dim UltraDataColumn41 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_no")
        Dim UltraDataColumn42 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_name")
        Dim UltraDataColumn43 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_spec")
        Dim UltraDataColumn44 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_unit")
        Dim UltraDataColumn45 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("qty")
        Dim UltraDataColumn46 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("unit_price")
        Dim UltraDataColumn47 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("balance")
        Dim UltraDataColumn48 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_type")
        Dim UltraDataColumn49 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("defined_price")
        Dim UltraDataColumn50 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_price")
        Dim UltraDataColumn51 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("base_price")
        Dim UltraDataColumn52 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("shared_payment")
        Dim UltraDataColumn53 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("qty_acceptable")
        Dim UltraDataColumn54 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("qty_claimed")
        Dim UltraDataColumn55 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("qty_balance")
        Dim UltraDataColumn56 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("qty_stock")
        Dim Appearance158 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand3 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("ord020_items", -1)
        Dim UltraGridColumn40 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pkey")
        Dim UltraGridColumn41 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("orderP_num")
        Dim UltraGridColumn42 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod_no")
        Dim Appearance54 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn43 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod_name")
        Dim Appearance55 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn44 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod_spec")
        Dim Appearance56 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn45 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod_unit")
        Dim Appearance57 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn46 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("qty")
        Dim Appearance58 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance59 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn47 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("unit_price")
        Dim Appearance60 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance61 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn48 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("balance")
        Dim Appearance62 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance63 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn49 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_type")
        Dim Appearance64 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn50 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("defined_price")
        Dim Appearance65 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance66 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn51 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_price")
        Dim Appearance67 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance68 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn52 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("base_price")
        Dim Appearance69 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance70 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn53 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("shared_payment")
        Dim Appearance71 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance72 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn54 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("qty_acceptable")
        Dim Appearance73 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance74 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn55 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("qty_claimed")
        Dim Appearance75 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance76 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn56 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("qty_balance")
        Dim Appearance77 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance78 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn57 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("qty_stock")
        Dim Appearance79 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance80 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance81 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance82 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance164 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance165 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance166 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance167 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance168 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.pnlHeal = New System.Windows.Forms.Panel()
        Me.grdItems = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsHealItems = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.dsBodyItems = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.pnlProd = New System.Windows.Forms.Panel()
        Me.grdProdList = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.UltraSplitter1 = New Infragistics.Win.Misc.UltraSplitter()
        Me.bwLoadOrder = New System.ComponentModel.BackgroundWorker()
        Me.bwLoadOrderHeader = New System.ComponentModel.BackgroundWorker()
        Me.pnlHeal.SuspendLayout()
        CType(Me.grdItems, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsHealItems, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsBodyItems, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlProd.SuspendLayout()
        CType(Me.grdProdList, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlHeal
        '
        Me.pnlHeal.Controls.Add(Me.grdItems)
        resources.ApplyResources(Me.pnlHeal, "pnlHeal")
        Me.pnlHeal.Name = "pnlHeal"
        '
        'grdItems
        '
        Me.grdItems.DataSource = Me.dsHealItems
        Appearance98.BackColor = System.Drawing.SystemColors.ControlLight
        Appearance98.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance98.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance98.FontData, "Appearance98.FontData")
        resources.ApplyResources(Appearance98, "Appearance98")
        Appearance98.ForceApplyResources = "FontData|"
        Me.grdItems.DisplayLayout.Appearance = Appearance98
        UltraGridColumn1.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn1.Header.VisiblePosition = 0
        UltraGridColumn1.Hidden = True
        UltraGridColumn2.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn2.Header.VisiblePosition = 1
        UltraGridColumn2.Hidden = True
        UltraGridColumn3.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance1, "Appearance1")
        resources.ApplyResources(Appearance1.FontData, "Appearance1.FontData")
        Appearance1.ForceApplyResources = "FontData|"
        UltraGridColumn3.CellAppearance = Appearance1
        resources.ApplyResources(Appearance2, "Appearance2")
        resources.ApplyResources(Appearance2.FontData, "Appearance2.FontData")
        Appearance2.ForceApplyResources = "FontData|"
        UltraGridColumn3.Header.Appearance = Appearance2
        resources.ApplyResources(UltraGridColumn3.Header, "UltraGridColumn3.Header")
        UltraGridColumn3.Header.VisiblePosition = 3
        UltraGridColumn3.Width = 79
        UltraGridColumn3.ForceApplyResources = "Header"
        UltraGridColumn4.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn4.Header.VisiblePosition = 5
        UltraGridColumn4.Hidden = True
        UltraGridColumn5.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance3, "Appearance3")
        resources.ApplyResources(Appearance3.FontData, "Appearance3.FontData")
        Appearance3.ForceApplyResources = "FontData|"
        UltraGridColumn5.CellAppearance = Appearance3
        resources.ApplyResources(Appearance4, "Appearance4")
        resources.ApplyResources(Appearance4.FontData, "Appearance4.FontData")
        Appearance4.ForceApplyResources = "FontData|"
        UltraGridColumn5.Header.Appearance = Appearance4
        resources.ApplyResources(UltraGridColumn5.Header, "UltraGridColumn5.Header")
        UltraGridColumn5.Header.VisiblePosition = 10
        UltraGridColumn5.Width = 68
        UltraGridColumn5.ForceApplyResources = "Header"
        UltraGridColumn6.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance5, "Appearance5")
        resources.ApplyResources(Appearance5.FontData, "Appearance5.FontData")
        Appearance5.ForceApplyResources = "FontData|"
        UltraGridColumn6.CellAppearance = Appearance5
        resources.ApplyResources(Appearance6, "Appearance6")
        resources.ApplyResources(Appearance6.FontData, "Appearance6.FontData")
        Appearance6.ForceApplyResources = "FontData|"
        UltraGridColumn6.Header.Appearance = Appearance6
        resources.ApplyResources(UltraGridColumn6.Header, "UltraGridColumn6.Header")
        UltraGridColumn6.Header.VisiblePosition = 9
        UltraGridColumn6.Width = 68
        UltraGridColumn6.ForceApplyResources = "Header"
        UltraGridColumn7.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance7, "Appearance7")
        resources.ApplyResources(Appearance7.FontData, "Appearance7.FontData")
        Appearance7.ForceApplyResources = "FontData|"
        UltraGridColumn7.CellAppearance = Appearance7
        resources.ApplyResources(UltraGridColumn7, "UltraGridColumn7")
        resources.ApplyResources(Appearance8, "Appearance8")
        resources.ApplyResources(Appearance8.FontData, "Appearance8.FontData")
        Appearance8.ForceApplyResources = "FontData|"
        UltraGridColumn7.Header.Appearance = Appearance8
        resources.ApplyResources(UltraGridColumn7.Header, "UltraGridColumn7.Header")
        UltraGridColumn7.Header.VisiblePosition = 13
        UltraGridColumn7.Width = 68
        UltraGridColumn7.ForceApplyResources = "|Header"
        UltraGridColumn8.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance9, "Appearance9")
        resources.ApplyResources(Appearance9.FontData, "Appearance9.FontData")
        Appearance9.ForceApplyResources = "FontData|"
        UltraGridColumn8.CellAppearance = Appearance9
        resources.ApplyResources(UltraGridColumn8, "UltraGridColumn8")
        resources.ApplyResources(Appearance10, "Appearance10")
        resources.ApplyResources(Appearance10.FontData, "Appearance10.FontData")
        Appearance10.ForceApplyResources = "FontData|"
        UltraGridColumn8.Header.Appearance = Appearance10
        resources.ApplyResources(UltraGridColumn8.Header, "UltraGridColumn8.Header")
        UltraGridColumn8.Header.VisiblePosition = 12
        UltraGridColumn8.Width = 74
        UltraGridColumn8.ForceApplyResources = "|Header"
        UltraGridColumn9.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn9.Header.VisiblePosition = 14
        UltraGridColumn9.Hidden = True
        UltraGridColumn10.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn10.Header.VisiblePosition = 15
        UltraGridColumn10.Hidden = True
        UltraGridColumn11.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance11, "Appearance11")
        resources.ApplyResources(Appearance11.FontData, "Appearance11.FontData")
        Appearance11.ForceApplyResources = "FontData|"
        UltraGridColumn11.CellAppearance = Appearance11
        resources.ApplyResources(Appearance12, "Appearance12")
        resources.ApplyResources(Appearance12.FontData, "Appearance12.FontData")
        Appearance12.ForceApplyResources = "FontData|"
        UltraGridColumn11.Header.Appearance = Appearance12
        resources.ApplyResources(UltraGridColumn11.Header, "UltraGridColumn11.Header")
        UltraGridColumn11.Header.VisiblePosition = 7
        UltraGridColumn11.Width = 238
        UltraGridColumn11.ForceApplyResources = "Header"
        UltraGridColumn12.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn12.Header, "UltraGridColumn12.Header")
        UltraGridColumn12.Header.VisiblePosition = 8
        UltraGridColumn12.Width = 74
        UltraGridColumn12.ForceApplyResources = "Header"
        UltraGridColumn13.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance13, "Appearance13")
        resources.ApplyResources(Appearance13.FontData, "Appearance13.FontData")
        Appearance13.ForceApplyResources = "FontData|"
        UltraGridColumn13.CellAppearance = Appearance13
        resources.ApplyResources(Appearance14, "Appearance14")
        resources.ApplyResources(Appearance14.FontData, "Appearance14.FontData")
        Appearance14.ForceApplyResources = "FontData|"
        UltraGridColumn13.Header.Appearance = Appearance14
        resources.ApplyResources(UltraGridColumn13.Header, "UltraGridColumn13.Header")
        UltraGridColumn13.Header.VisiblePosition = 4
        UltraGridColumn13.Hidden = True
        UltraGridColumn13.ForceApplyResources = "Header"
        UltraGridColumn14.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance15, "Appearance15")
        resources.ApplyResources(Appearance15.FontData, "Appearance15.FontData")
        Appearance15.ForceApplyResources = "FontData|"
        UltraGridColumn14.CellAppearance = Appearance15
        resources.ApplyResources(Appearance16, "Appearance16")
        resources.ApplyResources(Appearance16.FontData, "Appearance16.FontData")
        Appearance16.ForceApplyResources = "FontData|"
        UltraGridColumn14.Header.Appearance = Appearance16
        resources.ApplyResources(UltraGridColumn14.Header, "UltraGridColumn14.Header")
        UltraGridColumn14.Header.VisiblePosition = 6
        UltraGridColumn14.Hidden = True
        UltraGridColumn14.Width = 97
        UltraGridColumn14.ForceApplyResources = "Header"
        UltraGridColumn15.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn15.Header.VisiblePosition = 16
        UltraGridColumn15.Hidden = True
        UltraGridColumn16.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn16.Header.VisiblePosition = 17
        UltraGridColumn16.Hidden = True
        UltraGridColumn17.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn17.Header.VisiblePosition = 18
        UltraGridColumn17.Hidden = True
        resources.ApplyResources(UltraGridColumn18.Header, "UltraGridColumn18.Header")
        UltraGridColumn18.Header.VisiblePosition = 19
        UltraGridColumn18.Hidden = True
        UltraGridColumn18.Width = 94
        UltraGridColumn18.ForceApplyResources = "Header"
        UltraGridColumn19.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance17, "Appearance17")
        resources.ApplyResources(Appearance17.FontData, "Appearance17.FontData")
        Appearance17.ForceApplyResources = "FontData|"
        UltraGridColumn19.Header.Appearance = Appearance17
        resources.ApplyResources(UltraGridColumn19.Header, "UltraGridColumn19.Header")
        UltraGridColumn19.Header.VisiblePosition = 2
        UltraGridColumn19.Width = 75
        UltraGridColumn19.ForceApplyResources = "Header"
        UltraGridColumn20.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        UltraGridColumn20.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance18.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(221, Byte), Integer), CType(CType(221, Byte), Integer))
        Appearance18.Image = Global.Clinic13.My.Resources.Resources.camera2
        resources.ApplyResources(Appearance18, "Appearance18")
        resources.ApplyResources(Appearance18.FontData, "Appearance18.FontData")
        Appearance18.ForceApplyResources = "FontData|"
        UltraGridColumn20.CellButtonAppearance = Appearance18
        resources.ApplyResources(Appearance19, "Appearance19")
        resources.ApplyResources(Appearance19.FontData, "Appearance19.FontData")
        Appearance19.ForceApplyResources = "FontData|"
        UltraGridColumn20.Header.Appearance = Appearance19
        resources.ApplyResources(UltraGridColumn20.Header, "UltraGridColumn20.Header")
        UltraGridColumn20.Header.VisiblePosition = 20
        UltraGridColumn20.Hidden = True
        UltraGridColumn20.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.Button
        UltraGridColumn20.Width = 82
        UltraGridColumn20.ForceApplyResources = "Header"
        UltraGridColumn21.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance20, "Appearance20")
        resources.ApplyResources(Appearance20.FontData, "Appearance20.FontData")
        Appearance20.ForceApplyResources = "FontData|"
        UltraGridColumn21.CellAppearance = Appearance20
        resources.ApplyResources(UltraGridColumn21, "UltraGridColumn21")
        resources.ApplyResources(Appearance21, "Appearance21")
        resources.ApplyResources(Appearance21.FontData, "Appearance21.FontData")
        Appearance21.ForceApplyResources = "FontData|"
        UltraGridColumn21.Header.Appearance = Appearance21
        resources.ApplyResources(UltraGridColumn21.Header, "UltraGridColumn21.Header")
        UltraGridColumn21.Header.VisiblePosition = 11
        UltraGridColumn21.Width = 77
        UltraGridColumn21.ForceApplyResources = "|Header"
        UltraGridColumn22.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance22, "Appearance22")
        resources.ApplyResources(Appearance22.FontData, "Appearance22.FontData")
        Appearance22.ForceApplyResources = "FontData|"
        UltraGridColumn22.CellAppearance = Appearance22
        resources.ApplyResources(UltraGridColumn22, "UltraGridColumn22")
        resources.ApplyResources(Appearance23, "Appearance23")
        resources.ApplyResources(Appearance23.FontData, "Appearance23.FontData")
        Appearance23.ForceApplyResources = "FontData|"
        UltraGridColumn22.Header.Appearance = Appearance23
        resources.ApplyResources(UltraGridColumn22.Header, "UltraGridColumn22.Header")
        UltraGridColumn22.Header.VisiblePosition = 21
        UltraGridColumn22.ForceApplyResources = "|Header"
        UltraGridColumn23.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance24, "Appearance24")
        resources.ApplyResources(Appearance24.FontData, "Appearance24.FontData")
        Appearance24.ForceApplyResources = "FontData|"
        UltraGridColumn23.CellAppearance = Appearance24
        resources.ApplyResources(UltraGridColumn23, "UltraGridColumn23")
        resources.ApplyResources(Appearance25, "Appearance25")
        resources.ApplyResources(Appearance25.FontData, "Appearance25.FontData")
        Appearance25.ForceApplyResources = "FontData|"
        UltraGridColumn23.Header.Appearance = Appearance25
        resources.ApplyResources(UltraGridColumn23.Header, "UltraGridColumn23.Header")
        UltraGridColumn23.Header.VisiblePosition = 22
        UltraGridColumn23.ForceApplyResources = "|Header"
        UltraGridColumn24.Header.VisiblePosition = 23
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn1, UltraGridColumn2, UltraGridColumn3, UltraGridColumn4, UltraGridColumn5, UltraGridColumn6, UltraGridColumn7, UltraGridColumn8, UltraGridColumn9, UltraGridColumn10, UltraGridColumn11, UltraGridColumn12, UltraGridColumn13, UltraGridColumn14, UltraGridColumn15, UltraGridColumn16, UltraGridColumn17, UltraGridColumn18, UltraGridColumn19, UltraGridColumn20, UltraGridColumn21, UltraGridColumn22, UltraGridColumn23, UltraGridColumn24})
        resources.ApplyResources(Appearance26.FontData, "Appearance26.FontData")
        resources.ApplyResources(Appearance26, "Appearance26")
        Appearance26.ForceApplyResources = "FontData|"
        UltraGridBand1.Override.CellAppearance = Appearance26
        resources.ApplyResources(Appearance27.FontData, "Appearance27.FontData")
        resources.ApplyResources(Appearance27, "Appearance27")
        Appearance27.ForceApplyResources = "FontData|"
        UltraGridBand1.Override.HeaderAppearance = Appearance27
        UltraGridColumn25.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn25.Header.VisiblePosition = 1
        UltraGridColumn25.Hidden = True
        UltraGridColumn26.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn26.Header.VisiblePosition = 0
        UltraGridColumn26.Hidden = True
        UltraGridColumn27.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn27.Header.VisiblePosition = 2
        UltraGridColumn27.Hidden = True
        UltraGridColumn28.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance28, "Appearance28")
        resources.ApplyResources(Appearance28.FontData, "Appearance28.FontData")
        Appearance28.ForceApplyResources = "FontData|"
        UltraGridColumn28.CellAppearance = Appearance28
        resources.ApplyResources(Appearance29, "Appearance29")
        resources.ApplyResources(Appearance29.FontData, "Appearance29.FontData")
        Appearance29.ForceApplyResources = "FontData|"
        UltraGridColumn28.Header.Appearance = Appearance29
        resources.ApplyResources(UltraGridColumn28.Header, "UltraGridColumn28.Header")
        UltraGridColumn28.Header.TextOrientation = New Infragistics.Win.TextOrientationInfo(0, Infragistics.Win.TextFlowDirection.Horizontal)
        UltraGridColumn28.Header.VisiblePosition = 4
        UltraGridColumn28.Width = 95
        UltraGridColumn28.ForceApplyResources = "Header"
        UltraGridColumn29.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance30, "Appearance30")
        resources.ApplyResources(Appearance30.FontData, "Appearance30.FontData")
        Appearance30.ForceApplyResources = "FontData|"
        UltraGridColumn29.CellAppearance = Appearance30
        resources.ApplyResources(Appearance31, "Appearance31")
        resources.ApplyResources(Appearance31.FontData, "Appearance31.FontData")
        Appearance31.ForceApplyResources = "FontData|"
        UltraGridColumn29.Header.Appearance = Appearance31
        resources.ApplyResources(UltraGridColumn29.Header, "UltraGridColumn29.Header")
        UltraGridColumn29.Header.TextOrientation = New Infragistics.Win.TextOrientationInfo(0, Infragistics.Win.TextFlowDirection.Horizontal)
        UltraGridColumn29.Header.VisiblePosition = 5
        UltraGridColumn29.Width = 179
        UltraGridColumn29.ForceApplyResources = "Header"
        UltraGridColumn30.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance32, "Appearance32")
        resources.ApplyResources(Appearance32.FontData, "Appearance32.FontData")
        Appearance32.ForceApplyResources = "FontData|"
        UltraGridColumn30.CellAppearance = Appearance32
        resources.ApplyResources(UltraGridColumn30, "UltraGridColumn30")
        resources.ApplyResources(Appearance33, "Appearance33")
        resources.ApplyResources(Appearance33.FontData, "Appearance33.FontData")
        Appearance33.ForceApplyResources = "FontData|"
        UltraGridColumn30.Header.Appearance = Appearance33
        resources.ApplyResources(UltraGridColumn30.Header, "UltraGridColumn30.Header")
        UltraGridColumn30.Header.VisiblePosition = 6
        UltraGridColumn30.Width = 53
        UltraGridColumn30.ForceApplyResources = "|Header"
        UltraGridColumn31.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance34, "Appearance34")
        resources.ApplyResources(Appearance34.FontData, "Appearance34.FontData")
        Appearance34.ForceApplyResources = "FontData|"
        UltraGridColumn31.CellAppearance = Appearance34
        resources.ApplyResources(UltraGridColumn31, "UltraGridColumn31")
        resources.ApplyResources(Appearance35, "Appearance35")
        resources.ApplyResources(Appearance35.FontData, "Appearance35.FontData")
        Appearance35.ForceApplyResources = "FontData|"
        UltraGridColumn31.Header.Appearance = Appearance35
        resources.ApplyResources(UltraGridColumn31.Header, "UltraGridColumn31.Header")
        UltraGridColumn31.Header.VisiblePosition = 7
        UltraGridColumn31.Width = 76
        UltraGridColumn31.ForceApplyResources = "|Header"
        UltraGridColumn32.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance36, "Appearance36")
        resources.ApplyResources(Appearance36.FontData, "Appearance36.FontData")
        Appearance36.ForceApplyResources = "FontData|"
        UltraGridColumn32.CellAppearance = Appearance36
        resources.ApplyResources(UltraGridColumn32, "UltraGridColumn32")
        resources.ApplyResources(Appearance37, "Appearance37")
        resources.ApplyResources(Appearance37.FontData, "Appearance37.FontData")
        Appearance37.ForceApplyResources = "FontData|"
        UltraGridColumn32.Header.Appearance = Appearance37
        resources.ApplyResources(UltraGridColumn32.Header, "UltraGridColumn32.Header")
        UltraGridColumn32.Header.VisiblePosition = 10
        UltraGridColumn32.Width = 80
        UltraGridColumn32.ForceApplyResources = "|Header"
        UltraGridColumn33.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance38, "Appearance38")
        resources.ApplyResources(Appearance38.FontData, "Appearance38.FontData")
        Appearance38.ForceApplyResources = "FontData|"
        UltraGridColumn33.CellAppearance = Appearance38
        resources.ApplyResources(UltraGridColumn33, "UltraGridColumn33")
        resources.ApplyResources(Appearance39, "Appearance39")
        resources.ApplyResources(Appearance39.FontData, "Appearance39.FontData")
        Appearance39.ForceApplyResources = "FontData|"
        UltraGridColumn33.Header.Appearance = Appearance39
        resources.ApplyResources(UltraGridColumn33.Header, "UltraGridColumn33.Header")
        UltraGridColumn33.Header.VisiblePosition = 9
        UltraGridColumn33.Width = 73
        UltraGridColumn33.ForceApplyResources = "|Header"
        UltraGridColumn34.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance40, "Appearance40")
        resources.ApplyResources(Appearance40.FontData, "Appearance40.FontData")
        Appearance40.ForceApplyResources = "FontData|"
        UltraGridColumn34.CellAppearance = Appearance40
        resources.ApplyResources(Appearance41, "Appearance41")
        resources.ApplyResources(Appearance41.FontData, "Appearance41.FontData")
        Appearance41.ForceApplyResources = "FontData|"
        UltraGridColumn34.Header.Appearance = Appearance41
        resources.ApplyResources(UltraGridColumn34.Header, "UltraGridColumn34.Header")
        UltraGridColumn34.Header.TextOrientation = New Infragistics.Win.TextOrientationInfo(0, Infragistics.Win.TextFlowDirection.Horizontal)
        UltraGridColumn34.Header.VisiblePosition = 11
        UltraGridColumn34.ForceApplyResources = "Header"
        UltraGridColumn35.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance42, "Appearance42")
        resources.ApplyResources(Appearance42.FontData, "Appearance42.FontData")
        Appearance42.ForceApplyResources = "FontData|"
        UltraGridColumn35.CellAppearance = Appearance42
        resources.ApplyResources(Appearance43, "Appearance43")
        resources.ApplyResources(Appearance43.FontData, "Appearance43.FontData")
        Appearance43.ForceApplyResources = "FontData|"
        UltraGridColumn35.Header.Appearance = Appearance43
        resources.ApplyResources(UltraGridColumn35.Header, "UltraGridColumn35.Header")
        UltraGridColumn35.Header.TextOrientation = New Infragistics.Win.TextOrientationInfo(0, Infragistics.Win.TextFlowDirection.Horizontal)
        UltraGridColumn35.Header.VisiblePosition = 13
        UltraGridColumn35.ForceApplyResources = "Header"
        UltraGridColumn36.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance44, "Appearance44")
        resources.ApplyResources(Appearance44.FontData, "Appearance44.FontData")
        Appearance44.ForceApplyResources = "FontData|"
        UltraGridColumn36.CellAppearance = Appearance44
        resources.ApplyResources(Appearance45, "Appearance45")
        resources.ApplyResources(Appearance45.FontData, "Appearance45.FontData")
        Appearance45.ForceApplyResources = "FontData|"
        UltraGridColumn36.Header.Appearance = Appearance45
        resources.ApplyResources(UltraGridColumn36.Header, "UltraGridColumn36.Header")
        UltraGridColumn36.Header.TextOrientation = New Infragistics.Win.TextOrientationInfo(0, Infragistics.Win.TextFlowDirection.Horizontal)
        UltraGridColumn36.Header.VisiblePosition = 14
        UltraGridColumn36.Hidden = True
        UltraGridColumn36.ForceApplyResources = "Header"
        UltraGridColumn37.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance46, "Appearance46")
        resources.ApplyResources(Appearance46.FontData, "Appearance46.FontData")
        Appearance46.ForceApplyResources = "FontData|"
        UltraGridColumn37.CellAppearance = Appearance46
        resources.ApplyResources(Appearance47, "Appearance47")
        resources.ApplyResources(Appearance47.FontData, "Appearance47.FontData")
        Appearance47.ForceApplyResources = "FontData|"
        UltraGridColumn37.Header.Appearance = Appearance47
        resources.ApplyResources(UltraGridColumn37.Header, "UltraGridColumn37.Header")
        UltraGridColumn37.Header.TextOrientation = New Infragistics.Win.TextOrientationInfo(0, Infragistics.Win.TextFlowDirection.Horizontal)
        UltraGridColumn37.Header.VisiblePosition = 3
        UltraGridColumn37.Width = 83
        UltraGridColumn37.ForceApplyResources = "Header"
        UltraGridColumn38.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance48, "Appearance48")
        resources.ApplyResources(Appearance48.FontData, "Appearance48.FontData")
        Appearance48.ForceApplyResources = "FontData|"
        UltraGridColumn38.CellAppearance = Appearance48
        resources.ApplyResources(UltraGridColumn38, "UltraGridColumn38")
        resources.ApplyResources(Appearance49, "Appearance49")
        resources.ApplyResources(Appearance49.FontData, "Appearance49.FontData")
        Appearance49.ForceApplyResources = "FontData|"
        UltraGridColumn38.Header.Appearance = Appearance49
        resources.ApplyResources(UltraGridColumn38.Header, "UltraGridColumn38.Header")
        UltraGridColumn38.Header.VisiblePosition = 8
        UltraGridColumn38.ForceApplyResources = "|Header"
        UltraGridColumn39.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance50, "Appearance50")
        resources.ApplyResources(Appearance50.FontData, "Appearance50.FontData")
        Appearance50.ForceApplyResources = "FontData|"
        UltraGridColumn39.CellAppearance = Appearance50
        resources.ApplyResources(UltraGridColumn39, "UltraGridColumn39")
        resources.ApplyResources(Appearance51, "Appearance51")
        resources.ApplyResources(Appearance51.FontData, "Appearance51.FontData")
        Appearance51.ForceApplyResources = "FontData|"
        UltraGridColumn39.Header.Appearance = Appearance51
        resources.ApplyResources(UltraGridColumn39.Header, "UltraGridColumn39.Header")
        UltraGridColumn39.Header.VisiblePosition = 12
        UltraGridColumn39.ForceApplyResources = "|Header"
        UltraGridBand2.Columns.AddRange(New Object() {UltraGridColumn25, UltraGridColumn26, UltraGridColumn27, UltraGridColumn28, UltraGridColumn29, UltraGridColumn30, UltraGridColumn31, UltraGridColumn32, UltraGridColumn33, UltraGridColumn34, UltraGridColumn35, UltraGridColumn36, UltraGridColumn37, UltraGridColumn38, UltraGridColumn39})
        UltraGridBand2.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        resources.ApplyResources(Appearance52.FontData, "Appearance52.FontData")
        resources.ApplyResources(Appearance52, "Appearance52")
        Appearance52.ForceApplyResources = "FontData|"
        UltraGridBand2.Override.CellAppearance = Appearance52
        resources.ApplyResources(Appearance53.FontData, "Appearance53.FontData")
        resources.ApplyResources(Appearance53, "Appearance53")
        Appearance53.ForceApplyResources = "FontData|"
        UltraGridBand2.Override.HeaderAppearance = Appearance53
        Me.grdItems.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Me.grdItems.DisplayLayout.BandsSerializer.Add(UltraGridBand2)
        Me.grdItems.DisplayLayout.InterBandSpacing = 10
        Me.grdItems.DisplayLayout.Override.AllowDelete = Infragistics.Win.DefaultableBoolean.[True]
        Appearance109.BackColor = System.Drawing.Color.Transparent
        resources.ApplyResources(Appearance109.FontData, "Appearance109.FontData")
        resources.ApplyResources(Appearance109, "Appearance109")
        Appearance109.ForceApplyResources = "FontData|"
        Me.grdItems.DisplayLayout.Override.CardAreaAppearance = Appearance109
        Appearance110.BackColor = System.Drawing.SystemColors.Control
        Appearance110.BackColor2 = System.Drawing.SystemColors.ControlLightLight
        Appearance110.BackGradientStyle = Infragistics.Win.GradientStyle.VerticalBump
        resources.ApplyResources(Appearance110.FontData, "Appearance110.FontData")
        resources.ApplyResources(Appearance110, "Appearance110")
        Appearance110.ForceApplyResources = "FontData|"
        Me.grdItems.DisplayLayout.Override.CellAppearance = Appearance110
        Me.grdItems.DisplayLayout.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        Appearance111.BackColor = System.Drawing.SystemColors.Control
        Appearance111.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance111.BackGradientStyle = Infragistics.Win.GradientStyle.VerticalBump
        Appearance111.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        resources.ApplyResources(Appearance111.FontData, "Appearance111.FontData")
        resources.ApplyResources(Appearance111, "Appearance111")
        Appearance111.ForceApplyResources = "FontData|"
        Me.grdItems.DisplayLayout.Override.HeaderAppearance = Appearance111
        Appearance112.ForeColor = System.Drawing.SystemColors.ActiveCaption
        resources.ApplyResources(Appearance112.FontData, "Appearance112.FontData")
        resources.ApplyResources(Appearance112, "Appearance112")
        Appearance112.ForceApplyResources = "FontData|"
        Me.grdItems.DisplayLayout.Override.RowSelectorAppearance = Appearance112
        Appearance113.BackColor = System.Drawing.SystemColors.InactiveCaption
        Appearance113.BackColor2 = System.Drawing.SystemColors.ActiveCaption
        Appearance113.BackGradientStyle = Infragistics.Win.GradientStyle.VerticalBump
        resources.ApplyResources(Appearance113.FontData, "Appearance113.FontData")
        resources.ApplyResources(Appearance113, "Appearance113")
        Appearance113.ForceApplyResources = "FontData|"
        Me.grdItems.DisplayLayout.Override.SelectedRowAppearance = Appearance113
        Me.grdItems.DisplayLayout.RowConnectorColor = System.Drawing.SystemColors.ControlDarkDark
        Me.grdItems.DisplayLayout.RowConnectorStyle = Infragistics.Win.UltraWinGrid.RowConnectorStyle.Dashed
        resources.ApplyResources(Me.grdItems, "grdItems")
        Me.grdItems.Name = "grdItems"
        '
        'dsHealItems
        '
        UltraDataColumn1.DataType = GetType(System.Guid)
        UltraDataColumn2.DataType = GetType(System.Guid)
        UltraDataColumn3.DataType = GetType(System.Guid)
        UltraDataColumn6.DataType = GetType(Integer)
        UltraDataColumn7.DataType = GetType(Integer)
        UltraDataColumn8.DataType = GetType(Integer)
        UltraDataColumn9.DataType = GetType(Integer)
        UltraDataColumn15.DataType = GetType(Integer)
        UltraDataBand1.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3, UltraDataColumn4, UltraDataColumn5, UltraDataColumn6, UltraDataColumn7, UltraDataColumn8, UltraDataColumn9, UltraDataColumn10, UltraDataColumn11, UltraDataColumn12, UltraDataColumn13, UltraDataColumn14, UltraDataColumn15})
        Me.dsHealItems.Band.ChildBands.AddRange(New Object() {UltraDataBand1})
        UltraDataColumn16.DataType = GetType(System.Guid)
        UltraDataColumn17.DataType = GetType(System.Guid)
        UltraDataColumn20.DataType = GetType(Integer)
        UltraDataColumn21.DataType = GetType(Integer)
        UltraDataColumn22.DataType = GetType(Double)
        UltraDataColumn23.DataType = GetType(Double)
        UltraDataColumn25.DataType = GetType(Date)
        UltraDataColumn36.DataType = GetType(Integer)
        UltraDataColumn37.DataType = GetType(Integer)
        UltraDataColumn38.DataType = GetType(Integer)
        Me.dsHealItems.Band.Columns.AddRange(New Object() {UltraDataColumn16, UltraDataColumn17, UltraDataColumn18, UltraDataColumn19, UltraDataColumn20, UltraDataColumn21, UltraDataColumn22, UltraDataColumn23, UltraDataColumn24, UltraDataColumn25, UltraDataColumn26, UltraDataColumn27, UltraDataColumn28, UltraDataColumn29, UltraDataColumn30, UltraDataColumn31, UltraDataColumn32, UltraDataColumn33, UltraDataColumn34, UltraDataColumn35, UltraDataColumn36, UltraDataColumn37, UltraDataColumn38})
        Me.dsHealItems.Band.Key = "healItems"
        '
        'dsBodyItems
        '
        UltraDataColumn39.DataType = GetType(System.Guid)
        UltraDataColumn45.DataType = GetType(Integer)
        UltraDataColumn46.DataType = GetType(Double)
        UltraDataColumn47.DataType = GetType(Double)
        UltraDataColumn49.DataType = GetType(Integer)
        UltraDataColumn50.DataType = GetType(Integer)
        UltraDataColumn51.DataType = GetType(Integer)
        UltraDataColumn52.DataType = GetType(Integer)
        UltraDataColumn53.DataType = GetType(Integer)
        UltraDataColumn54.DataType = GetType(Integer)
        UltraDataColumn55.DataType = GetType(Integer)
        UltraDataColumn56.DataType = GetType(Integer)
        Me.dsBodyItems.Band.Columns.AddRange(New Object() {UltraDataColumn39, UltraDataColumn40, UltraDataColumn41, UltraDataColumn42, UltraDataColumn43, UltraDataColumn44, UltraDataColumn45, UltraDataColumn46, UltraDataColumn47, UltraDataColumn48, UltraDataColumn49, UltraDataColumn50, UltraDataColumn51, UltraDataColumn52, UltraDataColumn53, UltraDataColumn54, UltraDataColumn55, UltraDataColumn56})
        Me.dsBodyItems.Band.Key = "ord020_items"
        '
        'pnlProd
        '
        Me.pnlProd.Controls.Add(Me.grdProdList)
        resources.ApplyResources(Me.pnlProd, "pnlProd")
        Me.pnlProd.Name = "pnlProd"
        '
        'grdProdList
        '
        Me.grdProdList.DataSource = Me.dsBodyItems
        Appearance158.BackColor = System.Drawing.SystemColors.ControlLight
        Appearance158.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance158.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance158.FontData, "Appearance158.FontData")
        resources.ApplyResources(Appearance158, "Appearance158")
        Appearance158.ForceApplyResources = "FontData|"
        Me.grdProdList.DisplayLayout.Appearance = Appearance158
        UltraGridColumn40.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn40.Header.VisiblePosition = 0
        UltraGridColumn40.Hidden = True
        UltraGridColumn41.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn41.Header, "UltraGridColumn41.Header")
        UltraGridColumn41.Header.VisiblePosition = 1
        UltraGridColumn41.Hidden = True
        UltraGridColumn41.ForceApplyResources = "Header"
        UltraGridColumn42.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance54, "Appearance54")
        resources.ApplyResources(Appearance54.FontData, "Appearance54.FontData")
        Appearance54.ForceApplyResources = "FontData|"
        UltraGridColumn42.Header.Appearance = Appearance54
        resources.ApplyResources(UltraGridColumn42.Header, "UltraGridColumn42.Header")
        UltraGridColumn42.Header.VisiblePosition = 3
        UltraGridColumn42.Width = 99
        UltraGridColumn42.ForceApplyResources = "Header"
        UltraGridColumn43.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance55, "Appearance55")
        resources.ApplyResources(Appearance55.FontData, "Appearance55.FontData")
        Appearance55.ForceApplyResources = "FontData|"
        UltraGridColumn43.Header.Appearance = Appearance55
        resources.ApplyResources(UltraGridColumn43.Header, "UltraGridColumn43.Header")
        UltraGridColumn43.Header.VisiblePosition = 4
        UltraGridColumn43.Width = 197
        UltraGridColumn43.ForceApplyResources = "Header"
        UltraGridColumn44.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance56, "Appearance56")
        resources.ApplyResources(Appearance56.FontData, "Appearance56.FontData")
        Appearance56.ForceApplyResources = "FontData|"
        UltraGridColumn44.Header.Appearance = Appearance56
        resources.ApplyResources(UltraGridColumn44.Header, "UltraGridColumn44.Header")
        UltraGridColumn44.Header.VisiblePosition = 5
        UltraGridColumn44.Width = 102
        UltraGridColumn44.ForceApplyResources = "Header"
        UltraGridColumn45.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance57, "Appearance57")
        resources.ApplyResources(Appearance57.FontData, "Appearance57.FontData")
        Appearance57.ForceApplyResources = "FontData|"
        UltraGridColumn45.Header.Appearance = Appearance57
        resources.ApplyResources(UltraGridColumn45.Header, "UltraGridColumn45.Header")
        UltraGridColumn45.Header.VisiblePosition = 6
        UltraGridColumn45.Width = 60
        UltraGridColumn45.ForceApplyResources = "Header"
        UltraGridColumn46.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance58, "Appearance58")
        resources.ApplyResources(Appearance58.FontData, "Appearance58.FontData")
        Appearance58.ForceApplyResources = "FontData|"
        UltraGridColumn46.CellAppearance = Appearance58
        resources.ApplyResources(Appearance59, "Appearance59")
        resources.ApplyResources(Appearance59.FontData, "Appearance59.FontData")
        Appearance59.ForceApplyResources = "FontData|"
        UltraGridColumn46.Header.Appearance = Appearance59
        resources.ApplyResources(UltraGridColumn46.Header, "UltraGridColumn46.Header")
        UltraGridColumn46.Header.VisiblePosition = 9
        UltraGridColumn46.Width = 67
        UltraGridColumn46.ForceApplyResources = "Header"
        UltraGridColumn47.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance60, "Appearance60")
        resources.ApplyResources(Appearance60.FontData, "Appearance60.FontData")
        Appearance60.ForceApplyResources = "FontData|"
        UltraGridColumn47.CellAppearance = Appearance60
        resources.ApplyResources(Appearance61, "Appearance61")
        resources.ApplyResources(Appearance61.FontData, "Appearance61.FontData")
        Appearance61.ForceApplyResources = "FontData|"
        UltraGridColumn47.Header.Appearance = Appearance61
        resources.ApplyResources(UltraGridColumn47.Header, "UltraGridColumn47.Header")
        UltraGridColumn47.Header.VisiblePosition = 8
        UltraGridColumn47.Width = 75
        UltraGridColumn47.ForceApplyResources = "Header"
        UltraGridColumn48.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance62, "Appearance62")
        resources.ApplyResources(Appearance62.FontData, "Appearance62.FontData")
        Appearance62.ForceApplyResources = "FontData|"
        UltraGridColumn48.CellAppearance = Appearance62
        UltraGridColumn48.Formula = "[qty] * [unit_price" & Global.Microsoft.VisualBasic.ChrW(9) & "]"
        resources.ApplyResources(Appearance63, "Appearance63")
        resources.ApplyResources(Appearance63.FontData, "Appearance63.FontData")
        Appearance63.ForceApplyResources = "FontData|"
        UltraGridColumn48.Header.Appearance = Appearance63
        resources.ApplyResources(UltraGridColumn48.Header, "UltraGridColumn48.Header")
        UltraGridColumn48.Header.VisiblePosition = 10
        UltraGridColumn48.Hidden = True
        UltraGridColumn48.Width = 92
        UltraGridColumn48.ForceApplyResources = "Header"
        UltraGridColumn49.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance64, "Appearance64")
        resources.ApplyResources(Appearance64.FontData, "Appearance64.FontData")
        Appearance64.ForceApplyResources = "FontData|"
        UltraGridColumn49.Header.Appearance = Appearance64
        resources.ApplyResources(UltraGridColumn49.Header, "UltraGridColumn49.Header")
        UltraGridColumn49.Header.VisiblePosition = 2
        UltraGridColumn49.Width = 62
        UltraGridColumn49.ForceApplyResources = "Header"
        UltraGridColumn50.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance65, "Appearance65")
        resources.ApplyResources(Appearance65.FontData, "Appearance65.FontData")
        Appearance65.ForceApplyResources = "FontData|"
        UltraGridColumn50.CellAppearance = Appearance65
        resources.ApplyResources(UltraGridColumn50, "UltraGridColumn50")
        resources.ApplyResources(Appearance66, "Appearance66")
        resources.ApplyResources(Appearance66.FontData, "Appearance66.FontData")
        Appearance66.ForceApplyResources = "FontData|"
        UltraGridColumn50.Header.Appearance = Appearance66
        resources.ApplyResources(UltraGridColumn50.Header, "UltraGridColumn50.Header")
        UltraGridColumn50.Header.VisiblePosition = 7
        UltraGridColumn50.Width = 75
        UltraGridColumn50.ForceApplyResources = "|Header"
        UltraGridColumn51.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance67, "Appearance67")
        resources.ApplyResources(Appearance67.FontData, "Appearance67.FontData")
        Appearance67.ForceApplyResources = "FontData|"
        UltraGridColumn51.CellAppearance = Appearance67
        resources.ApplyResources(Appearance68, "Appearance68")
        resources.ApplyResources(Appearance68.FontData, "Appearance68.FontData")
        Appearance68.ForceApplyResources = "FontData|"
        UltraGridColumn51.Header.Appearance = Appearance68
        resources.ApplyResources(UltraGridColumn51.Header, "UltraGridColumn51.Header")
        UltraGridColumn51.Header.VisiblePosition = 11
        UltraGridColumn51.Width = 80
        UltraGridColumn51.ForceApplyResources = "Header"
        UltraGridColumn52.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance69, "Appearance69")
        resources.ApplyResources(Appearance69.FontData, "Appearance69.FontData")
        Appearance69.ForceApplyResources = "FontData|"
        UltraGridColumn52.CellAppearance = Appearance69
        resources.ApplyResources(Appearance70, "Appearance70")
        resources.ApplyResources(Appearance70.FontData, "Appearance70.FontData")
        Appearance70.ForceApplyResources = "FontData|"
        UltraGridColumn52.Header.Appearance = Appearance70
        resources.ApplyResources(UltraGridColumn52.Header, "UltraGridColumn52.Header")
        UltraGridColumn52.Header.VisiblePosition = 12
        UltraGridColumn52.Width = 70
        UltraGridColumn52.ForceApplyResources = "Header"
        UltraGridColumn53.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance71, "Appearance71")
        resources.ApplyResources(Appearance71.FontData, "Appearance71.FontData")
        Appearance71.ForceApplyResources = "FontData|"
        UltraGridColumn53.CellAppearance = Appearance71
        resources.ApplyResources(Appearance72, "Appearance72")
        resources.ApplyResources(Appearance72.FontData, "Appearance72.FontData")
        Appearance72.ForceApplyResources = "FontData|"
        UltraGridColumn53.Header.Appearance = Appearance72
        resources.ApplyResources(UltraGridColumn53.Header, "UltraGridColumn53.Header")
        UltraGridColumn53.Header.VisiblePosition = 13
        UltraGridColumn53.Width = 79
        UltraGridColumn53.ForceApplyResources = "Header"
        UltraGridColumn54.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance73, "Appearance73")
        resources.ApplyResources(Appearance73.FontData, "Appearance73.FontData")
        Appearance73.ForceApplyResources = "FontData|"
        UltraGridColumn54.CellAppearance = Appearance73
        resources.ApplyResources(UltraGridColumn54, "UltraGridColumn54")
        resources.ApplyResources(Appearance74, "Appearance74")
        resources.ApplyResources(Appearance74.FontData, "Appearance74.FontData")
        Appearance74.ForceApplyResources = "FontData|"
        UltraGridColumn54.Header.Appearance = Appearance74
        resources.ApplyResources(UltraGridColumn54.Header, "UltraGridColumn54.Header")
        UltraGridColumn54.Header.VisiblePosition = 15
        UltraGridColumn54.Width = 69
        UltraGridColumn54.ForceApplyResources = "|Header"
        UltraGridColumn55.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance75, "Appearance75")
        resources.ApplyResources(Appearance75.FontData, "Appearance75.FontData")
        Appearance75.ForceApplyResources = "FontData|"
        UltraGridColumn55.CellAppearance = Appearance75
        resources.ApplyResources(UltraGridColumn55, "UltraGridColumn55")
        resources.ApplyResources(Appearance76, "Appearance76")
        resources.ApplyResources(Appearance76.FontData, "Appearance76.FontData")
        Appearance76.ForceApplyResources = "FontData|"
        UltraGridColumn55.Header.Appearance = Appearance76
        resources.ApplyResources(UltraGridColumn55.Header, "UltraGridColumn55.Header")
        UltraGridColumn55.Header.VisiblePosition = 16
        UltraGridColumn55.Width = 72
        UltraGridColumn55.ForceApplyResources = "|Header"
        UltraGridColumn56.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance77, "Appearance77")
        resources.ApplyResources(Appearance77.FontData, "Appearance77.FontData")
        Appearance77.ForceApplyResources = "FontData|"
        UltraGridColumn56.CellAppearance = Appearance77
        resources.ApplyResources(UltraGridColumn56, "UltraGridColumn56")
        resources.ApplyResources(Appearance78, "Appearance78")
        resources.ApplyResources(Appearance78.FontData, "Appearance78.FontData")
        Appearance78.ForceApplyResources = "FontData|"
        UltraGridColumn56.Header.Appearance = Appearance78
        resources.ApplyResources(UltraGridColumn56.Header, "UltraGridColumn56.Header")
        UltraGridColumn56.Header.VisiblePosition = 17
        UltraGridColumn56.Width = 69
        UltraGridColumn56.ForceApplyResources = "|Header"
        UltraGridColumn57.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance79, "Appearance79")
        resources.ApplyResources(Appearance79.FontData, "Appearance79.FontData")
        Appearance79.ForceApplyResources = "FontData|"
        UltraGridColumn57.CellAppearance = Appearance79
        resources.ApplyResources(UltraGridColumn57, "UltraGridColumn57")
        resources.ApplyResources(Appearance80, "Appearance80")
        resources.ApplyResources(Appearance80.FontData, "Appearance80.FontData")
        Appearance80.ForceApplyResources = "FontData|"
        UltraGridColumn57.Header.Appearance = Appearance80
        resources.ApplyResources(UltraGridColumn57.Header, "UltraGridColumn57.Header")
        UltraGridColumn57.Header.VisiblePosition = 14
        UltraGridColumn57.Width = 67
        UltraGridColumn57.ForceApplyResources = "|Header"
        UltraGridBand3.Columns.AddRange(New Object() {UltraGridColumn40, UltraGridColumn41, UltraGridColumn42, UltraGridColumn43, UltraGridColumn44, UltraGridColumn45, UltraGridColumn46, UltraGridColumn47, UltraGridColumn48, UltraGridColumn49, UltraGridColumn50, UltraGridColumn51, UltraGridColumn52, UltraGridColumn53, UltraGridColumn54, UltraGridColumn55, UltraGridColumn56, UltraGridColumn57})
        resources.ApplyResources(Appearance81.FontData, "Appearance81.FontData")
        resources.ApplyResources(Appearance81, "Appearance81")
        Appearance81.ForceApplyResources = "FontData|"
        UltraGridBand3.Override.CellAppearance = Appearance81
        UltraGridBand3.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        resources.ApplyResources(Appearance82.FontData, "Appearance82.FontData")
        resources.ApplyResources(Appearance82, "Appearance82")
        Appearance82.ForceApplyResources = "FontData|"
        UltraGridBand3.Override.HeaderAppearance = Appearance82
        UltraGridBand3.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[True]
        UltraGridBand3.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
        Me.grdProdList.DisplayLayout.BandsSerializer.Add(UltraGridBand3)
        Me.grdProdList.DisplayLayout.InterBandSpacing = 10
        Appearance164.BackColor = System.Drawing.Color.Transparent
        resources.ApplyResources(Appearance164.FontData, "Appearance164.FontData")
        resources.ApplyResources(Appearance164, "Appearance164")
        Appearance164.ForceApplyResources = "FontData|"
        Me.grdProdList.DisplayLayout.Override.CardAreaAppearance = Appearance164
        Appearance165.BackColor = System.Drawing.SystemColors.Control
        Appearance165.BackColor2 = System.Drawing.SystemColors.ControlLightLight
        Appearance165.BackGradientStyle = Infragistics.Win.GradientStyle.VerticalBump
        resources.ApplyResources(Appearance165.FontData, "Appearance165.FontData")
        resources.ApplyResources(Appearance165, "Appearance165")
        Appearance165.ForceApplyResources = "FontData|"
        Me.grdProdList.DisplayLayout.Override.CellAppearance = Appearance165
        Appearance166.BackColor = System.Drawing.SystemColors.Control
        Appearance166.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance166.BackGradientStyle = Infragistics.Win.GradientStyle.VerticalBump
        Appearance166.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        resources.ApplyResources(Appearance166.FontData, "Appearance166.FontData")
        resources.ApplyResources(Appearance166, "Appearance166")
        Appearance166.ForceApplyResources = "FontData|"
        Me.grdProdList.DisplayLayout.Override.HeaderAppearance = Appearance166
        Appearance167.ForeColor = System.Drawing.SystemColors.ActiveCaption
        resources.ApplyResources(Appearance167.FontData, "Appearance167.FontData")
        resources.ApplyResources(Appearance167, "Appearance167")
        Appearance167.ForceApplyResources = "FontData|"
        Me.grdProdList.DisplayLayout.Override.RowSelectorAppearance = Appearance167
        Appearance168.BackColor = System.Drawing.SystemColors.InactiveCaption
        Appearance168.BackColor2 = System.Drawing.SystemColors.ActiveCaption
        Appearance168.BackGradientStyle = Infragistics.Win.GradientStyle.VerticalBump
        resources.ApplyResources(Appearance168.FontData, "Appearance168.FontData")
        resources.ApplyResources(Appearance168, "Appearance168")
        Appearance168.ForceApplyResources = "FontData|"
        Me.grdProdList.DisplayLayout.Override.SelectedRowAppearance = Appearance168
        Me.grdProdList.DisplayLayout.RowConnectorColor = System.Drawing.SystemColors.ControlDarkDark
        Me.grdProdList.DisplayLayout.RowConnectorStyle = Infragistics.Win.UltraWinGrid.RowConnectorStyle.Dashed
        resources.ApplyResources(Me.grdProdList, "grdProdList")
        Me.grdProdList.Name = "grdProdList"
        '
        'UltraSplitter1
        '
        Me.UltraSplitter1.BackColor = System.Drawing.SystemColors.Control
        resources.ApplyResources(Me.UltraSplitter1, "UltraSplitter1")
        Me.UltraSplitter1.Name = "UltraSplitter1"
        Me.UltraSplitter1.RestoreExtent = 231
        '
        'bwLoadOrder
        '
        '
        'bwLoadOrderHeader
        '
        '
        'uc訂單明細
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.pnlProd)
        Me.Controls.Add(Me.UltraSplitter1)
        Me.Controls.Add(Me.pnlHeal)
        Me.Name = "uc訂單明細"
        Me.pnlHeal.ResumeLayout(False)
        CType(Me.grdItems, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsHealItems, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsBodyItems, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlProd.ResumeLayout(False)
        CType(Me.grdProdList, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents pnlHeal As System.Windows.Forms.Panel
    Friend WithEvents dsBodyItems As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents dsHealItems As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents pnlProd As System.Windows.Forms.Panel
    Friend WithEvents UltraSplitter1 As Infragistics.Win.Misc.UltraSplitter
    Friend WithEvents bwLoadOrder As System.ComponentModel.BackgroundWorker
    Friend WithEvents grdItems As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents grdProdList As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents bwLoadOrderHeader As System.ComponentModel.BackgroundWorker

End Class
