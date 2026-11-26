<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmCustSrch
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
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand9 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("cust_info", -1)
        Dim UltraGridColumn1 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_id")
        Dim UltraGridColumn2 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_cat_name")
        Dim UltraGridColumn3 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name")
        Dim UltraGridColumn4 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sex")
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn5 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("phone_home")
        Dim UltraGridColumn6 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("phone_work")
        Dim UltraGridColumn7 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("phone_mobile")
        Dim UltraGridColumn8 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("email")
        Dim UltraGridColumn9 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("birthday")
        Dim UltraGridColumn10 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("address")
        Dim UltraGridColumn11 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sBirthday")
        Dim UltraGridColumn12 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("init_treatment_date")
        Dim UltraGridColumn13 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("PortraitContract")
        Dim UltraGridColumn14 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("PortraitContractDescription")
        Dim UltraGridColumn15 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("account_disabled")
        Dim UltraGridColumn16 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sSex", 0)
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance18 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance10 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_id")
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_cat_name")
        Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn4 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sex")
        Dim UltraDataColumn5 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("phone_home")
        Dim UltraDataColumn6 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("phone_work")
        Dim UltraDataColumn7 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("phone_mobile")
        Dim UltraDataColumn8 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("email")
        Dim UltraDataColumn9 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("birthday")
        Dim UltraDataColumn10 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("address")
        Dim UltraDataColumn11 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sBirthday")
        Dim UltraDataColumn12 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("init_treatment_date")
        Dim UltraDataColumn13 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("PortraitContract")
        Dim UltraDataColumn14 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("PortraitContractDescription")
        Dim UltraDataColumn15 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("account_disabled")
        Dim Appearance176 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance165 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance178 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance177 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance179 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance180 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance181 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance182 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance167 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance168 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance166 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance183 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance184 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance187 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance188 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance37 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("cust_info", -1)
        Dim UltraGridColumn17 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_id")
        Dim UltraGridColumn18 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_cat_name")
        Dim UltraGridColumn19 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name")
        Dim UltraGridColumn20 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sex")
        Dim UltraGridColumn21 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("phone_home")
        Dim UltraGridColumn22 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("phone_work")
        Dim UltraGridColumn23 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("phone_mobile")
        Dim UltraGridColumn24 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("email")
        Dim UltraGridColumn25 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("birthday")
        Dim UltraGridColumn26 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("address")
        Dim UltraGridColumn27 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sBirthday")
        Dim UltraGridColumn28 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("init_treatment_date")
        Dim UltraGridColumn29 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("PortraitContract")
        Dim UltraGridColumn30 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("PortraitContractDescription")
        Dim UltraGridColumn31 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("account_disabled")
        Dim Appearance38 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance39 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance40 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance41 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance42 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance43 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance44 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance45 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance46 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance47 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance48 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance49 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance50 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmCustSrch))
        Dim Appearance35 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance51 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance52 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand2 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("customer", -1)
        Dim UltraGridColumn32 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_id")
        Dim UltraGridColumn33 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name")
        Dim UltraGridColumn34 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("source_from")
        Dim UltraGridColumn35 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("source_from_other")
        Dim UltraGridColumn36 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("reason_absent")
        Dim Appearance19 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance54 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance55 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance56 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance57 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance58 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance59 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance60 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance61 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance62 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance63 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance64 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn16 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_id")
        Dim UltraDataColumn17 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn18 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("source_from")
        Dim UltraDataColumn19 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("source_from_other")
        Dim UltraDataColumn20 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("reason_absent")
        Dim Appearance65 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance66 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance67 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ValueListItem1 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem2 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem3 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem4 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem5 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem6 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim Appearance69 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance70 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand3 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("ord010", -1)
        Dim UltraGridColumn37 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pkey")
        Dim UltraGridColumn38 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
        Dim UltraGridColumn39 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_id")
        Dim UltraGridColumn40 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payable_amount")
        Dim Appearance20 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance21 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn41 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_closed")
        Dim UltraGridColumn42 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name")
        Dim UltraGridColumn43 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_name")
        Dim UltraGridColumn44 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_date")
        Dim UltraGridColumn45 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("balance")
        Dim Appearance22 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance23 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn46 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("btnStatus", 0)
        Dim Appearance24 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance25 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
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
        Dim Appearance87 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn21 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn22 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn23 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_id")
        Dim UltraDataColumn24 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payable_amount")
        Dim UltraDataColumn25 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_closed")
        Dim UltraDataColumn26 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn27 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_name")
        Dim UltraDataColumn28 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_date")
        Dim UltraDataColumn29 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("balance")
        Dim Appearance88 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance89 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance90 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance91 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance92 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance93 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance94 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand4 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("ord010", -1)
        Dim UltraGridColumn47 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pkey")
        Dim UltraGridColumn48 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
        Dim UltraGridColumn49 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_id")
        Dim UltraGridColumn50 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payable_amount")
        Dim Appearance26 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance27 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn51 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_closed")
        Dim UltraGridColumn52 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name")
        Dim UltraGridColumn53 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_name")
        Dim UltraGridColumn54 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_date")
        Dim UltraGridColumn55 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("balance")
        Dim Appearance28 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn56 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("btnStatus", 0)
        Dim Appearance29 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance30 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance100 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance101 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance102 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance103 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance104 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance105 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance106 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance107 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance108 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance109 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance110 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn30 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn31 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn32 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_id")
        Dim UltraDataColumn33 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payable_amount")
        Dim UltraDataColumn34 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_closed")
        Dim UltraDataColumn35 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn36 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_name")
        Dim UltraDataColumn37 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_date")
        Dim UltraDataColumn38 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("balance")
        Dim Appearance111 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance112 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance113 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance114 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance115 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance116 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance117 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ValueListItem7 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem8 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem9 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem10 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem11 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem12 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem13 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem14 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem15 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem16 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem17 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem18 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem19 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem20 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem21 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem22 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim Appearance118 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance119 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance120 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ValueListItem23 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem24 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem25 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim Appearance121 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance122 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand5 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("ord010", -1)
        Dim UltraGridColumn57 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_id")
        Dim UltraGridColumn58 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name")
        Dim UltraGridColumn59 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cat_name")
        Dim UltraGridColumn60 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("item_id")
        Dim UltraGridColumn61 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("item_name")
        Dim UltraGridColumn62 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("item_count")
        Dim Appearance31 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance32 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn63 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("item_qty")
        Dim Appearance33 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance34 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn64 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_count")
        Dim UltraGridColumn65 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_price")
        Dim Appearance53 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance71 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn66 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("btnStatus", 0)
        Dim Appearance72 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance73 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance131 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance132 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance133 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance134 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance137 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance138 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance139 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance140 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance141 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance142 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance143 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn39 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_id")
        Dim UltraDataColumn40 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn41 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cat_name")
        Dim UltraDataColumn42 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("item_id")
        Dim UltraDataColumn43 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("item_name")
        Dim UltraDataColumn44 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("item_count")
        Dim UltraDataColumn45 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("item_qty")
        Dim UltraDataColumn46 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_count")
        Dim UltraDataColumn47 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_price")
        Dim Appearance144 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance149 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance150 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance151 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance152 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ValueListItem26 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem27 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim Appearance153 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand6 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("cust_info", -1)
        Dim UltraGridColumn67 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("new_count")
        Dim Appearance74 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance75 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn68 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("total_sale")
        Dim Appearance76 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance95 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn69 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("perc")
        Dim Appearance96 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance97 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn70 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ord_total")
        Dim Appearance98 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance99 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn71 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust")
        Dim UltraGridBand7 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("cust", 0)
        Dim UltraGridColumn72 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_id")
        Dim Appearance123 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn73 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name")
        Dim Appearance124 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn74 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_date")
        Dim Appearance125 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn75 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_cat_name")
        Dim Appearance126 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn76 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_price")
        Dim Appearance127 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance128 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn77 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("items")
        Dim UltraGridBand8 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("items", 1)
        Dim UltraGridColumn78 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_id")
        Dim UltraGridColumn79 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("heal_detail_no")
        Dim Appearance129 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn80 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod_name")
        Dim Appearance130 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn81 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("qty")
        Dim Appearance135 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance136 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn82 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_price")
        Dim Appearance145 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance146 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn83 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("discount")
        Dim Appearance147 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance148 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn84 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("amount", 0)
        Dim Appearance154 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance164 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataBand1 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("cust")
        Dim UltraDataBand2 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("items")
        Dim UltraDataColumn48 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_id")
        Dim UltraDataColumn49 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("heal_detail_no")
        Dim UltraDataColumn50 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_name")
        Dim UltraDataColumn51 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("qty")
        Dim UltraDataColumn52 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_price")
        Dim UltraDataColumn53 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("discount")
        Dim UltraDataColumn54 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_id")
        Dim UltraDataColumn55 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn56 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_date")
        Dim UltraDataColumn57 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_cat_name")
        Dim UltraDataColumn58 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_price")
        Dim UltraDataColumn59 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("new_count")
        Dim UltraDataColumn60 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("total_sale")
        Dim UltraDataColumn61 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("perc")
        Dim UltraDataColumn62 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ord_total")
        Dim Appearance155 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance156 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance157 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance68 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ValueListItem28 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem29 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem30 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem31 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem32 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem33 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem34 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem35 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem36 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem37 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem38 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem39 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem40 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem41 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem42 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem43 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim Appearance158 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance159 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance160 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ValueListItem44 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem45 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem46 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim Appearance161 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataBand3 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("ord010_items")
        Dim UltraDataColumn63 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn64 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ord_pkey")
        Dim UltraDataColumn65 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("heal_detail_no")
        Dim UltraDataColumn66 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("method_code")
        Dim UltraDataColumn67 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("qty")
        Dim UltraDataColumn68 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_count")
        Dim UltraDataColumn69 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_price")
        Dim UltraDataColumn70 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("discount")
        Dim UltraDataColumn71 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_id")
        Dim UltraDataColumn72 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_date")
        Dim UltraDataColumn73 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("additional_items")
        Dim UltraDataColumn74 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("master_name")
        Dim UltraDataColumn75 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("item_name")
        Dim UltraDataColumn76 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_method")
        Dim UltraDataColumn77 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("detail_name")
        Dim UltraDataBand4 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("ord010_balance")
        Dim UltraDataColumn78 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn79 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ord_pkey")
        Dim UltraDataColumn80 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("heal_detail_no")
        Dim UltraDataColumn81 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_count")
        Dim UltraDataColumn82 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("master_name")
        Dim UltraDataColumn83 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("item_name")
        Dim UltraDataColumn84 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("detail_name")
        Dim UltraDataColumn85 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("laser_count")
        Dim UltraDataColumn86 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("niddle_count")
        Dim UltraDataColumn87 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("nursing_count")
        Dim UltraDataColumn88 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("balance")
        Dim UltraDataBand5 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("ord010_payment")
        Dim UltraDataColumn89 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn90 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn91 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payment_type")
        Dim UltraDataColumn92 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payment_descr")
        Dim UltraDataColumn93 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("amount")
        Dim UltraDataColumn94 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_id")
        Dim UltraDataColumn95 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_date")
        Dim UltraDataColumn96 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_name")
        Dim UltraDataColumn97 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn98 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn99 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_id")
        Dim UltraDataColumn100 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("photoshot_compare")
        Dim UltraDataColumn101 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("phone_afterservice")
        Dim UltraDataColumn102 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payable_amount")
        Dim UltraDataColumn103 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_paidoff")
        Dim UltraDataColumn104 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_closed")
        Dim UltraDataColumn105 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn106 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_name")
        Dim UltraDataColumn107 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_date")
        Dim UltraDataColumn108 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("balance")
        Dim Appearance36 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraTab1 As Infragistics.Win.UltraWinTabControl.UltraTab = New Infragistics.Win.UltraWinTabControl.UltraTab()
        Dim UltraTab2 As Infragistics.Win.UltraWinTabControl.UltraTab = New Infragistics.Win.UltraWinTabControl.UltraTab()
        Dim UltraTab3 As Infragistics.Win.UltraWinTabControl.UltraTab = New Infragistics.Win.UltraWinTabControl.UltraTab()
        Dim UltraTab4 As Infragistics.Win.UltraWinTabControl.UltraTab = New Infragistics.Win.UltraWinTabControl.UltraTab()
        Dim UltraTab5 As Infragistics.Win.UltraWinTabControl.UltraTab = New Infragistics.Win.UltraWinTabControl.UltraTab()
        Dim UltraTab6 As Infragistics.Win.UltraWinTabControl.UltraTab = New Infragistics.Win.UltraWinTabControl.UltraTab()
        Dim UltraTab7 As Infragistics.Win.UltraWinTabControl.UltraTab = New Infragistics.Win.UltraWinTabControl.UltraTab()
        Dim Appearance162 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance163 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("MainMenu")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuExit")
        Dim ButtonTool11 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuCustInfo")
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuExit")
        Dim Appearance172 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool8 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuConsult")
        Dim Appearance173 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim PopupMenuTool1 As Infragistics.Win.UltraWinToolbars.PopupMenuTool = New Infragistics.Win.UltraWinToolbars.PopupMenuTool("PopupMenuTool1")
        Dim ButtonTool6 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuModifyOrder")
        Dim ButtonTool7 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuExit")
        Dim ButtonTool4 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuModifyOrder")
        Dim Appearance174 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool9 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuPrint")
        Dim ButtonTool12 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuCustInfo")
        Dim Appearance175 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.UltraTabPageControl6 = New Infragistics.Win.UltraWinTabControl.UltraTabPageControl()
        Me.grdResult = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.UltraCalcManager1 = New Infragistics.Win.UltraWinCalcManager.UltraCalcManager(Me.components)
        Me.dsBasicInfo = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.UltraPanel7 = New Infragistics.Win.Misc.UltraPanel()
        Me.lblCustCount = New Infragistics.Win.Misc.UltraLabel()
        Me.btnFind1 = New Infragistics.Win.Misc.UltraButton()
        Me.ImageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.chkAccountDisabled = New Infragistics.Win.UltraWinEditors.UltraCheckEditor()
        Me.UltraLabel26 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtAddress = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel18 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtEmail = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel19 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraPanel6 = New Infragistics.Win.Misc.UltraPanel()
        Me.txtPortraitContractDescription = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel23 = New Infragistics.Win.Misc.UltraLabel()
        Me.chkPortraitContract = New Infragistics.Win.UltraWinEditors.UltraCheckEditor()
        Me.UltraLabel22 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtPhone = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel14 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtDOB = New Infragistics.Win.UltraWinMaskedEdit.UltraMaskedEdit()
        Me.UltraLabel15 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtCustName = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel16 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtCustNo = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel17 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraTabPageControl1 = New Infragistics.Win.UltraWinTabControl.UltraTabPageControl()
        Me.grdCat = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.UltraPanel3 = New Infragistics.Win.Misc.UltraPanel()
        Me.lblCatCount = New Infragistics.Win.Misc.UltraLabel()
        Me.btnSearch = New Infragistics.Win.Misc.UltraButton()
        Me.cbxCustCat = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel6 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraTabPageControl2 = New Infragistics.Win.UltraWinTabControl.UltraTabPageControl()
        Me.grdSource = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsSource = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.UltraPanel5 = New Infragistics.Win.Misc.UltraPanel()
        Me.lblSourceCount = New Infragistics.Win.Misc.UltraLabel()
        Me.btnSourceSearch = New Infragistics.Win.Misc.UltraButton()
        Me.cbxMissingOrder = New Infragistics.Win.UltraWinEditors.UltraCheckEditor()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.txtSourceOther = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.cbxSource = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel13 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraTabPageControl3 = New Infragistics.Win.UltraWinTabControl.UltraTabPageControl()
        Me.grdTranDate = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsTranDate = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.UltraPanel1 = New Infragistics.Win.Misc.UltraPanel()
        Me.lblOrdDateCount = New Infragistics.Win.Misc.UltraLabel()
        Me.btnTranDateFind = New Infragistics.Win.Misc.UltraButton()
        Me.dtpOrderDateEnd = New Infragistics.Win.UltraWinEditors.UltraDateTimeEditor()
        Me.UltraLabel9 = New Infragistics.Win.Misc.UltraLabel()
        Me.dtpOrderDateFrom = New Infragistics.Win.UltraWinEditors.UltraDateTimeEditor()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel10 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraTabPageControl4 = New Infragistics.Win.UltraWinTabControl.UltraTabPageControl()
        Me.grdOrdAmount = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsTranAmount = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.UltraPanel4 = New Infragistics.Win.Misc.UltraPanel()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.lblOrdAmountCount = New Infragistics.Win.Misc.UltraLabel()
        Me.btnFindBOrdAmount = New Infragistics.Win.Misc.UltraButton()
        Me.UltraLabel5 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtAmountEnd = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.txtAmountStart = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel20 = New Infragistics.Win.Misc.UltraLabel()
        Me.cbxTranMonth = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.cbxTranQuarter = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel12 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtTranYear = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel11 = New Infragistics.Win.Misc.UltraLabel()
        Me.cbxTranSearchType = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel4 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraTabPageControl5 = New Infragistics.Win.UltraWinTabControl.UltraTabPageControl()
        Me.grdOrdItem = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsOrdItem = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.UltraPanel8 = New Infragistics.Win.Misc.UltraPanel()
        Me.lblProdCount = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraButton5 = New Infragistics.Win.Misc.UltraButton()
        Me.btnSupCategory = New Infragistics.Win.Misc.UltraButton()
        Me.txtOrdItem = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel()
        Me.cbxItemType = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraTabPageControl7 = New Infragistics.Win.UltraWinTabControl.UltraTabPageControl()
        Me.grdNewCust = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsNewCust = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.UltraPanel9 = New Infragistics.Win.Misc.UltraPanel()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.UltraLabel21 = New Infragistics.Win.Misc.UltraLabel()
        Me.btnNewCustFind = New Infragistics.Win.Misc.UltraButton()
        Me.cbxNewCustUntran = New Infragistics.Win.UltraWinEditors.UltraCheckEditor()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.cbxMonth_newcust = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.cbxQuarter_newcust = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel24 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtYear_newcust = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel25 = New Infragistics.Win.Misc.UltraLabel()
        Me.cbxFindType = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel7 = New Infragistics.Win.Misc.UltraLabel()
        Me.dsClassify = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.FrmAppointmentSearch_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        Me.tabCtrl = New Infragistics.Win.UltraWinTabControl.UltraTabControl()
        Me.UltraTabSharedControlsPage1 = New Infragistics.Win.UltraWinTabControl.UltraTabSharedControlsPage()
        Me.btnClose = New System.Windows.Forms.Button()
        Me.UltraPanel2 = New Infragistics.Win.Misc.UltraPanel()
        Me.UltraLabel8 = New Infragistics.Win.Misc.UltraLabel()
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.bwLoading = New System.ComponentModel.BackgroundWorker()
        Me.bwInitLoad = New System.ComponentModel.BackgroundWorker()
        Me.UltraTabPageControl6.SuspendLayout()
        CType(Me.grdResult, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraCalcManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsBasicInfo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.UltraPanel7.ClientArea.SuspendLayout()
        Me.UltraPanel7.SuspendLayout()
        CType(Me.chkAccountDisabled, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtAddress, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtEmail, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.UltraPanel6.ClientArea.SuspendLayout()
        Me.UltraPanel6.SuspendLayout()
        CType(Me.txtPortraitContractDescription, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.chkPortraitContract, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtPhone, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCustName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCustNo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.UltraTabPageControl1.SuspendLayout()
        CType(Me.grdCat, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.UltraPanel3.ClientArea.SuspendLayout()
        Me.UltraPanel3.SuspendLayout()
        CType(Me.cbxCustCat, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.UltraTabPageControl2.SuspendLayout()
        CType(Me.grdSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.UltraPanel5.ClientArea.SuspendLayout()
        Me.UltraPanel5.SuspendLayout()
        CType(Me.cbxMissingOrder, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtSourceOther, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cbxSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.UltraTabPageControl3.SuspendLayout()
        CType(Me.grdTranDate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsTranDate, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.UltraPanel1.ClientArea.SuspendLayout()
        Me.UltraPanel1.SuspendLayout()
        CType(Me.dtpOrderDateEnd, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtpOrderDateFrom, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.UltraTabPageControl4.SuspendLayout()
        CType(Me.grdOrdAmount, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsTranAmount, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.UltraPanel4.ClientArea.SuspendLayout()
        Me.UltraPanel4.SuspendLayout()
        Me.Panel1.SuspendLayout()
        CType(Me.txtAmountEnd, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtAmountStart, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cbxTranMonth, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cbxTranQuarter, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtTranYear, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cbxTranSearchType, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.UltraTabPageControl5.SuspendLayout()
        CType(Me.grdOrdItem, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsOrdItem, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.UltraPanel8.ClientArea.SuspendLayout()
        Me.UltraPanel8.SuspendLayout()
        CType(Me.txtOrdItem, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cbxItemType, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.UltraTabPageControl7.SuspendLayout()
        CType(Me.grdNewCust, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsNewCust, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.UltraPanel9.ClientArea.SuspendLayout()
        Me.UltraPanel9.SuspendLayout()
        Me.Panel3.SuspendLayout()
        CType(Me.cbxNewCustUntran, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cbxMonth_newcust, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cbxQuarter_newcust, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtYear_newcust, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cbxFindType, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsClassify, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.FrmAppointmentSearch_Fill_Panel.ClientArea.SuspendLayout()
        Me.FrmAppointmentSearch_Fill_Panel.SuspendLayout()
        CType(Me.tabCtrl, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tabCtrl.SuspendLayout()
        Me.UltraPanel2.ClientArea.SuspendLayout()
        Me.UltraPanel2.SuspendLayout()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'UltraTabPageControl6
        '
        Me.UltraTabPageControl6.Controls.Add(Me.grdResult)
        Me.UltraTabPageControl6.Controls.Add(Me.UltraPanel7)
        Me.UltraTabPageControl6.Controls.Add(Me.UltraPanel6)
        resources.ApplyResources(Me.UltraTabPageControl6, "UltraTabPageControl6")
        Me.UltraTabPageControl6.Name = "UltraTabPageControl6"
        '
        'grdResult
        '
        Me.grdResult.CalcManager = Me.UltraCalcManager1
        Me.grdResult.DataSource = Me.dsBasicInfo
        Appearance1.BackColor = System.Drawing.SystemColors.Window
        Appearance1.BorderColor = System.Drawing.SystemColors.InactiveCaption
        resources.ApplyResources(Appearance1.FontData, "Appearance1.FontData")
        resources.ApplyResources(Appearance1, "Appearance1")
        Appearance1.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Appearance = Appearance1
        UltraGridColumn1.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn1.Header, "UltraGridColumn1.Header")
        UltraGridColumn1.Header.VisiblePosition = 1
        UltraGridColumn1.Width = 80
        UltraGridColumn1.ForceApplyResources = "Header"
        UltraGridColumn2.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn2.Header, "UltraGridColumn2.Header")
        UltraGridColumn2.Header.VisiblePosition = 0
        UltraGridColumn2.Width = 90
        UltraGridColumn2.ForceApplyResources = "Header"
        UltraGridColumn3.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn3.Header, "UltraGridColumn3.Header")
        UltraGridColumn3.Header.VisiblePosition = 2
        UltraGridColumn3.Width = 122
        UltraGridColumn3.ForceApplyResources = "Header"
        resources.ApplyResources(Appearance15, "Appearance15")
        resources.ApplyResources(Appearance15.FontData, "Appearance15.FontData")
        Appearance15.ForceApplyResources = "FontData|"
        UltraGridColumn4.CellAppearance = Appearance15
        resources.ApplyResources(Appearance16, "Appearance16")
        resources.ApplyResources(Appearance16.FontData, "Appearance16.FontData")
        Appearance16.ForceApplyResources = "FontData|"
        UltraGridColumn4.Header.Appearance = Appearance16
        resources.ApplyResources(UltraGridColumn4.Header, "UltraGridColumn4.Header")
        UltraGridColumn4.Header.VisiblePosition = 3
        UltraGridColumn4.Hidden = True
        UltraGridColumn4.Width = 54
        UltraGridColumn4.ForceApplyResources = "Header"
        UltraGridColumn5.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn5.Header, "UltraGridColumn5.Header")
        UltraGridColumn5.Header.VisiblePosition = 7
        UltraGridColumn5.Width = 97
        UltraGridColumn5.ForceApplyResources = "Header"
        UltraGridColumn6.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn6.Header, "UltraGridColumn6.Header")
        UltraGridColumn6.Header.VisiblePosition = 8
        UltraGridColumn6.Width = 92
        UltraGridColumn6.ForceApplyResources = "Header"
        UltraGridColumn7.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn7.Header, "UltraGridColumn7.Header")
        UltraGridColumn7.Header.VisiblePosition = 9
        UltraGridColumn7.Width = 89
        UltraGridColumn7.ForceApplyResources = "Header"
        UltraGridColumn8.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn8.Header, "UltraGridColumn8.Header")
        UltraGridColumn8.Header.VisiblePosition = 6
        UltraGridColumn8.Hidden = True
        UltraGridColumn8.Width = 218
        UltraGridColumn8.ForceApplyResources = "Header"
        UltraGridColumn9.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn9.Header, "UltraGridColumn9.Header")
        UltraGridColumn9.Header.VisiblePosition = 11
        UltraGridColumn9.Hidden = True
        UltraGridColumn9.Width = 97
        UltraGridColumn9.ForceApplyResources = "Header"
        UltraGridColumn10.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn10.Header, "UltraGridColumn10.Header")
        UltraGridColumn10.Header.VisiblePosition = 10
        UltraGridColumn10.Width = 261
        UltraGridColumn10.ForceApplyResources = "Header"
        UltraGridColumn11.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn11.Header, "UltraGridColumn11.Header")
        UltraGridColumn11.Header.VisiblePosition = 5
        UltraGridColumn11.Width = 87
        UltraGridColumn11.ForceApplyResources = "Header"
        UltraGridColumn12.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn12.Header, "UltraGridColumn12.Header")
        UltraGridColumn12.Header.VisiblePosition = 12
        UltraGridColumn12.Width = 151
        UltraGridColumn12.ForceApplyResources = "Header"
        UltraGridColumn13.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn13.Header, "UltraGridColumn13.Header")
        UltraGridColumn13.Header.VisiblePosition = 13
        UltraGridColumn13.Width = 64
        UltraGridColumn13.ForceApplyResources = "Header"
        UltraGridColumn14.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn14.Header, "UltraGridColumn14.Header")
        UltraGridColumn14.Header.VisiblePosition = 14
        UltraGridColumn14.Width = 242
        UltraGridColumn14.ForceApplyResources = "Header"
        UltraGridColumn15.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn15.Header, "UltraGridColumn15.Header")
        UltraGridColumn15.Header.VisiblePosition = 15
        UltraGridColumn15.Width = 98
        UltraGridColumn15.ForceApplyResources = "Header"
        UltraGridColumn16.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance17, "Appearance17")
        resources.ApplyResources(Appearance17.FontData, "Appearance17.FontData")
        Appearance17.ForceApplyResources = "FontData|"
        UltraGridColumn16.CellAppearance = Appearance17
        UltraGridColumn16.Formula = "if([sex]=""M"",""男"",if([sex]=""F"",""女"",""""))"
        resources.ApplyResources(Appearance18, "Appearance18")
        resources.ApplyResources(Appearance18.FontData, "Appearance18.FontData")
        Appearance18.ForceApplyResources = "FontData|"
        UltraGridColumn16.Header.Appearance = Appearance18
        resources.ApplyResources(UltraGridColumn16.Header, "UltraGridColumn16.Header")
        UltraGridColumn16.Header.VisiblePosition = 4
        UltraGridColumn16.Width = 54
        UltraGridColumn16.ForceApplyResources = "Header"
        UltraGridBand9.Columns.AddRange(New Object() {UltraGridColumn1, UltraGridColumn2, UltraGridColumn3, UltraGridColumn4, UltraGridColumn5, UltraGridColumn6, UltraGridColumn7, UltraGridColumn8, UltraGridColumn9, UltraGridColumn10, UltraGridColumn11, UltraGridColumn12, UltraGridColumn13, UltraGridColumn14, UltraGridColumn15, UltraGridColumn16})
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand9)
        Me.grdResult.DisplayLayout.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Me.grdResult.DisplayLayout.CaptionVisible = Infragistics.Win.DefaultableBoolean.[False]
        Appearance2.BackColor = System.Drawing.SystemColors.ActiveBorder
        Appearance2.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance2.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance2.BorderColor = System.Drawing.SystemColors.Window
        resources.ApplyResources(Appearance2.FontData, "Appearance2.FontData")
        resources.ApplyResources(Appearance2, "Appearance2")
        Appearance2.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.GroupByBox.Appearance = Appearance2
        Appearance3.ForeColor = System.Drawing.SystemColors.GrayText
        resources.ApplyResources(Appearance3.FontData, "Appearance3.FontData")
        resources.ApplyResources(Appearance3, "Appearance3")
        Appearance3.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.GroupByBox.BandLabelAppearance = Appearance3
        Me.grdResult.DisplayLayout.GroupByBox.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Appearance4.BackColor = System.Drawing.SystemColors.ControlLightLight
        Appearance4.BackColor2 = System.Drawing.SystemColors.Control
        Appearance4.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance4.ForeColor = System.Drawing.SystemColors.GrayText
        resources.ApplyResources(Appearance4.FontData, "Appearance4.FontData")
        resources.ApplyResources(Appearance4, "Appearance4")
        Appearance4.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.GroupByBox.PromptAppearance = Appearance4
        Appearance5.BackColor = System.Drawing.SystemColors.Window
        Appearance5.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Appearance5.FontData, "Appearance5.FontData")
        resources.ApplyResources(Appearance5, "Appearance5")
        Appearance5.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.ActiveCellAppearance = Appearance5
        Appearance6.BackColor = System.Drawing.SystemColors.Highlight
        Appearance6.ForeColor = System.Drawing.SystemColors.HighlightText
        resources.ApplyResources(Appearance6.FontData, "Appearance6.FontData")
        resources.ApplyResources(Appearance6, "Appearance6")
        Appearance6.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.ActiveRowAppearance = Appearance6
        Me.grdResult.DisplayLayout.Override.BorderStyleCell = Infragistics.Win.UIElementBorderStyle.Dotted
        Me.grdResult.DisplayLayout.Override.BorderStyleRow = Infragistics.Win.UIElementBorderStyle.Dotted
        Appearance7.BackColor = System.Drawing.SystemColors.Window
        resources.ApplyResources(Appearance7.FontData, "Appearance7.FontData")
        resources.ApplyResources(Appearance7, "Appearance7")
        Appearance7.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.CardAreaAppearance = Appearance7
        Appearance8.BorderColor = System.Drawing.Color.Silver
        Appearance8.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter
        resources.ApplyResources(Appearance8.FontData, "Appearance8.FontData")
        resources.ApplyResources(Appearance8, "Appearance8")
        Appearance8.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.CellAppearance = Appearance8
        Me.grdResult.DisplayLayout.Override.CellPadding = 0
        Appearance9.BackColor = System.Drawing.SystemColors.Control
        Appearance9.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance9.BackGradientAlignment = Infragistics.Win.GradientAlignment.Element
        Appearance9.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance9.BorderColor = System.Drawing.SystemColors.Window
        resources.ApplyResources(Appearance9.FontData, "Appearance9.FontData")
        resources.ApplyResources(Appearance9, "Appearance9")
        Appearance9.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.GroupByRowAppearance = Appearance9
        resources.ApplyResources(Appearance10, "Appearance10")
        resources.ApplyResources(Appearance10.FontData, "Appearance10.FontData")
        Appearance10.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.HeaderAppearance = Appearance10
        Me.grdResult.DisplayLayout.Override.HeaderStyle = Infragistics.Win.HeaderStyle.WindowsXPCommand
        Appearance11.BackColor = System.Drawing.SystemColors.Window
        Appearance11.BorderColor = System.Drawing.Color.Silver
        resources.ApplyResources(Appearance11.FontData, "Appearance11.FontData")
        resources.ApplyResources(Appearance11, "Appearance11")
        Appearance11.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.RowAppearance = Appearance11
        Appearance12.BackColor = System.Drawing.SystemColors.ControlLight
        resources.ApplyResources(Appearance12.FontData, "Appearance12.FontData")
        resources.ApplyResources(Appearance12, "Appearance12")
        Appearance12.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.TemplateAddRowAppearance = Appearance12
        resources.ApplyResources(Me.grdResult, "grdResult")
        Me.grdResult.Name = "grdResult"
        '
        'UltraCalcManager1
        '
        Me.UltraCalcManager1.ContainingControl = Me
        '
        'dsBasicInfo
        '
        UltraDataColumn9.DataType = GetType(Date)
        UltraDataColumn12.DataType = GetType(Date)
        UltraDataColumn13.DataType = GetType(Boolean)
        UltraDataColumn15.DataType = GetType(Boolean)
        Me.dsBasicInfo.Band.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3, UltraDataColumn4, UltraDataColumn5, UltraDataColumn6, UltraDataColumn7, UltraDataColumn8, UltraDataColumn9, UltraDataColumn10, UltraDataColumn11, UltraDataColumn12, UltraDataColumn13, UltraDataColumn14, UltraDataColumn15})
        Me.dsBasicInfo.Band.Key = "cust_info"
        '
        'UltraPanel7
        '
        Appearance176.BackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(255, Byte), Integer))
        resources.ApplyResources(Appearance176.FontData, "Appearance176.FontData")
        resources.ApplyResources(Appearance176, "Appearance176")
        Appearance176.ForceApplyResources = "FontData|"
        Me.UltraPanel7.Appearance = Appearance176
        '
        'UltraPanel7.ClientArea
        '
        Me.UltraPanel7.ClientArea.Controls.Add(Me.lblCustCount)
        Me.UltraPanel7.ClientArea.Controls.Add(Me.btnFind1)
        Me.UltraPanel7.ClientArea.Controls.Add(Me.chkAccountDisabled)
        Me.UltraPanel7.ClientArea.Controls.Add(Me.UltraLabel26)
        Me.UltraPanel7.ClientArea.Controls.Add(Me.txtAddress)
        Me.UltraPanel7.ClientArea.Controls.Add(Me.UltraLabel18)
        Me.UltraPanel7.ClientArea.Controls.Add(Me.txtEmail)
        Me.UltraPanel7.ClientArea.Controls.Add(Me.UltraLabel19)
        resources.ApplyResources(Me.UltraPanel7, "UltraPanel7")
        Me.UltraPanel7.Name = "UltraPanel7"
        '
        'lblCustCount
        '
        resources.ApplyResources(Appearance165, "Appearance165")
        resources.ApplyResources(Appearance165.FontData, "Appearance165.FontData")
        Appearance165.ForceApplyResources = "FontData|"
        Me.lblCustCount.Appearance = Appearance165
        resources.ApplyResources(Me.lblCustCount, "lblCustCount")
        Me.lblCustCount.Name = "lblCustCount"
        '
        'btnFind1
        '
        Appearance178.Image = "Refresh.png"
        resources.ApplyResources(Appearance178.FontData, "Appearance178.FontData")
        resources.ApplyResources(Appearance178, "Appearance178")
        Appearance178.ForceApplyResources = "FontData|"
        Me.btnFind1.Appearance = Appearance178
        Me.btnFind1.ButtonStyle = Infragistics.Win.UIElementButtonStyle.ButtonSoft
        resources.ApplyResources(Me.btnFind1, "btnFind1")
        Me.btnFind1.ImageList = Me.ImageList1
        Me.btnFind1.Name = "btnFind1"
        '
        'ImageList1
        '
        Me.ImageList1.ImageStream = CType(resources.GetObject("ImageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.ImageList1.TransparentColor = System.Drawing.Color.Transparent
        Me.ImageList1.Images.SetKeyName(0, "Refresh.png")
        '
        'chkAccountDisabled
        '
        resources.ApplyResources(Appearance14.FontData, "Appearance14.FontData")
        resources.ApplyResources(Appearance14, "Appearance14")
        Appearance14.ForceApplyResources = "FontData|"
        Me.chkAccountDisabled.Appearance = Appearance14
        resources.ApplyResources(Me.chkAccountDisabled, "chkAccountDisabled")
        Me.chkAccountDisabled.Name = "chkAccountDisabled"
        '
        'UltraLabel26
        '
        resources.ApplyResources(Appearance177, "Appearance177")
        resources.ApplyResources(Appearance177.FontData, "Appearance177.FontData")
        Appearance177.ForceApplyResources = "FontData|"
        Me.UltraLabel26.Appearance = Appearance177
        resources.ApplyResources(Me.UltraLabel26, "UltraLabel26")
        Me.UltraLabel26.Name = "UltraLabel26"
        '
        'txtAddress
        '
        resources.ApplyResources(Me.txtAddress, "txtAddress")
        Me.txtAddress.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtAddress.Name = "txtAddress"
        '
        'UltraLabel18
        '
        resources.ApplyResources(Appearance179, "Appearance179")
        resources.ApplyResources(Appearance179.FontData, "Appearance179.FontData")
        Appearance179.ForceApplyResources = "FontData|"
        Me.UltraLabel18.Appearance = Appearance179
        resources.ApplyResources(Me.UltraLabel18, "UltraLabel18")
        Me.UltraLabel18.Name = "UltraLabel18"
        '
        'txtEmail
        '
        resources.ApplyResources(Me.txtEmail, "txtEmail")
        Me.txtEmail.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtEmail.Name = "txtEmail"
        '
        'UltraLabel19
        '
        resources.ApplyResources(Appearance180, "Appearance180")
        resources.ApplyResources(Appearance180.FontData, "Appearance180.FontData")
        Appearance180.ForceApplyResources = "FontData|"
        Me.UltraLabel19.Appearance = Appearance180
        resources.ApplyResources(Me.UltraLabel19, "UltraLabel19")
        Me.UltraLabel19.Name = "UltraLabel19"
        '
        'UltraPanel6
        '
        Appearance181.BackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(255, Byte), Integer))
        resources.ApplyResources(Appearance181.FontData, "Appearance181.FontData")
        resources.ApplyResources(Appearance181, "Appearance181")
        Appearance181.ForceApplyResources = "FontData|"
        Me.UltraPanel6.Appearance = Appearance181
        '
        'UltraPanel6.ClientArea
        '
        Me.UltraPanel6.ClientArea.Controls.Add(Me.txtPortraitContractDescription)
        Me.UltraPanel6.ClientArea.Controls.Add(Me.UltraLabel23)
        Me.UltraPanel6.ClientArea.Controls.Add(Me.chkPortraitContract)
        Me.UltraPanel6.ClientArea.Controls.Add(Me.UltraLabel22)
        Me.UltraPanel6.ClientArea.Controls.Add(Me.txtPhone)
        Me.UltraPanel6.ClientArea.Controls.Add(Me.UltraLabel14)
        Me.UltraPanel6.ClientArea.Controls.Add(Me.txtDOB)
        Me.UltraPanel6.ClientArea.Controls.Add(Me.UltraLabel15)
        Me.UltraPanel6.ClientArea.Controls.Add(Me.txtCustName)
        Me.UltraPanel6.ClientArea.Controls.Add(Me.UltraLabel16)
        Me.UltraPanel6.ClientArea.Controls.Add(Me.txtCustNo)
        Me.UltraPanel6.ClientArea.Controls.Add(Me.UltraLabel17)
        resources.ApplyResources(Me.UltraPanel6, "UltraPanel6")
        Me.UltraPanel6.Name = "UltraPanel6"
        '
        'txtPortraitContractDescription
        '
        resources.ApplyResources(Me.txtPortraitContractDescription, "txtPortraitContractDescription")
        Me.txtPortraitContractDescription.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtPortraitContractDescription.Name = "txtPortraitContractDescription"
        '
        'UltraLabel23
        '
        resources.ApplyResources(Appearance182, "Appearance182")
        resources.ApplyResources(Appearance182.FontData, "Appearance182.FontData")
        Appearance182.ForceApplyResources = "FontData|"
        Me.UltraLabel23.Appearance = Appearance182
        resources.ApplyResources(Me.UltraLabel23, "UltraLabel23")
        Me.UltraLabel23.Name = "UltraLabel23"
        '
        'chkPortraitContract
        '
        resources.ApplyResources(Appearance167.FontData, "Appearance167.FontData")
        resources.ApplyResources(Appearance167, "Appearance167")
        Appearance167.ForceApplyResources = "FontData|"
        Me.chkPortraitContract.Appearance = Appearance167
        resources.ApplyResources(Me.chkPortraitContract, "chkPortraitContract")
        Me.chkPortraitContract.Name = "chkPortraitContract"
        '
        'UltraLabel22
        '
        resources.ApplyResources(Appearance168, "Appearance168")
        resources.ApplyResources(Appearance168.FontData, "Appearance168.FontData")
        Appearance168.ForceApplyResources = "FontData|"
        Me.UltraLabel22.Appearance = Appearance168
        resources.ApplyResources(Me.UltraLabel22, "UltraLabel22")
        Me.UltraLabel22.Name = "UltraLabel22"
        '
        'txtPhone
        '
        resources.ApplyResources(Me.txtPhone, "txtPhone")
        Me.txtPhone.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtPhone.Name = "txtPhone"
        '
        'UltraLabel14
        '
        resources.ApplyResources(Appearance166, "Appearance166")
        resources.ApplyResources(Appearance166.FontData, "Appearance166.FontData")
        Appearance166.ForceApplyResources = "FontData|"
        Me.UltraLabel14.Appearance = Appearance166
        resources.ApplyResources(Me.UltraLabel14, "UltraLabel14")
        Me.UltraLabel14.Name = "UltraLabel14"
        '
        'txtDOB
        '
        resources.ApplyResources(Appearance183.FontData, "Appearance183.FontData")
        resources.ApplyResources(Appearance183, "Appearance183")
        Appearance183.ForceApplyResources = "FontData|"
        Me.txtDOB.Appearance = Appearance183
        resources.ApplyResources(Me.txtDOB, "txtDOB")
        Me.txtDOB.EditAs = Infragistics.Win.UltraWinMaskedEdit.EditAsType.UseSpecifiedMask
        Me.txtDOB.ImageTransparentColor = System.Drawing.Color.Turquoise
        Me.txtDOB.InputMask = "99年99月99日"
        Me.txtDOB.Name = "txtDOB"
        '
        'UltraLabel15
        '
        resources.ApplyResources(Appearance184, "Appearance184")
        resources.ApplyResources(Appearance184.FontData, "Appearance184.FontData")
        Appearance184.ForceApplyResources = "FontData|"
        Me.UltraLabel15.Appearance = Appearance184
        resources.ApplyResources(Me.UltraLabel15, "UltraLabel15")
        Me.UltraLabel15.Name = "UltraLabel15"
        '
        'txtCustName
        '
        resources.ApplyResources(Me.txtCustName, "txtCustName")
        Me.txtCustName.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCustName.Name = "txtCustName"
        '
        'UltraLabel16
        '
        resources.ApplyResources(Appearance187, "Appearance187")
        resources.ApplyResources(Appearance187.FontData, "Appearance187.FontData")
        Appearance187.ForceApplyResources = "FontData|"
        Me.UltraLabel16.Appearance = Appearance187
        resources.ApplyResources(Me.UltraLabel16, "UltraLabel16")
        Me.UltraLabel16.Name = "UltraLabel16"
        '
        'txtCustNo
        '
        resources.ApplyResources(Me.txtCustNo, "txtCustNo")
        Me.txtCustNo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCustNo.Name = "txtCustNo"
        '
        'UltraLabel17
        '
        resources.ApplyResources(Appearance188, "Appearance188")
        resources.ApplyResources(Appearance188.FontData, "Appearance188.FontData")
        Appearance188.ForceApplyResources = "FontData|"
        Me.UltraLabel17.Appearance = Appearance188
        resources.ApplyResources(Me.UltraLabel17, "UltraLabel17")
        Me.UltraLabel17.Name = "UltraLabel17"
        '
        'UltraTabPageControl1
        '
        Me.UltraTabPageControl1.Controls.Add(Me.grdCat)
        Me.UltraTabPageControl1.Controls.Add(Me.UltraPanel3)
        resources.ApplyResources(Me.UltraTabPageControl1, "UltraTabPageControl1")
        Me.UltraTabPageControl1.Name = "UltraTabPageControl1"
        '
        'grdCat
        '
        Me.grdCat.CalcManager = Me.UltraCalcManager1
        Me.grdCat.DataSource = Me.dsBasicInfo
        Appearance37.BackColor = System.Drawing.SystemColors.Window
        Appearance37.BorderColor = System.Drawing.SystemColors.InactiveCaption
        resources.ApplyResources(Appearance37.FontData, "Appearance37.FontData")
        resources.ApplyResources(Appearance37, "Appearance37")
        Appearance37.ForceApplyResources = "FontData|"
        Me.grdCat.DisplayLayout.Appearance = Appearance37
        UltraGridColumn17.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn17.Header, "UltraGridColumn17.Header")
        UltraGridColumn17.Header.VisiblePosition = 1
        UltraGridColumn17.Width = 85
        UltraGridColumn17.ForceApplyResources = "Header"
        UltraGridColumn18.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn18.Header, "UltraGridColumn18.Header")
        UltraGridColumn18.Header.VisiblePosition = 0
        UltraGridColumn18.ForceApplyResources = "Header"
        UltraGridColumn19.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn19.Header, "UltraGridColumn19.Header")
        UltraGridColumn19.Header.VisiblePosition = 2
        UltraGridColumn19.Width = 88
        UltraGridColumn19.ForceApplyResources = "Header"
        UltraGridColumn20.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn20.Header, "UltraGridColumn20.Header")
        UltraGridColumn20.Header.VisiblePosition = 3
        UltraGridColumn20.Width = 54
        UltraGridColumn20.ForceApplyResources = "Header"
        UltraGridColumn21.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn21.Header, "UltraGridColumn21.Header")
        UltraGridColumn21.Header.VisiblePosition = 5
        UltraGridColumn21.Width = 97
        UltraGridColumn21.ForceApplyResources = "Header"
        UltraGridColumn22.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn22.Header, "UltraGridColumn22.Header")
        UltraGridColumn22.Header.VisiblePosition = 6
        UltraGridColumn22.Width = 92
        UltraGridColumn22.ForceApplyResources = "Header"
        UltraGridColumn23.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn23.Header, "UltraGridColumn23.Header")
        UltraGridColumn23.Header.VisiblePosition = 7
        UltraGridColumn23.Width = 89
        UltraGridColumn23.ForceApplyResources = "Header"
        UltraGridColumn24.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn24.Header, "UltraGridColumn24.Header")
        UltraGridColumn24.Header.VisiblePosition = 4
        UltraGridColumn24.Width = 218
        UltraGridColumn24.ForceApplyResources = "Header"
        UltraGridColumn25.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn25.Header, "UltraGridColumn25.Header")
        UltraGridColumn25.Header.VisiblePosition = 9
        UltraGridColumn25.Hidden = True
        UltraGridColumn25.Width = 97
        UltraGridColumn25.ForceApplyResources = "Header"
        UltraGridColumn26.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn26.Header, "UltraGridColumn26.Header")
        UltraGridColumn26.Header.VisiblePosition = 8
        UltraGridColumn26.Width = 230
        UltraGridColumn26.ForceApplyResources = "Header"
        UltraGridColumn27.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn27.Header, "UltraGridColumn27.Header")
        UltraGridColumn27.Header.VisiblePosition = 10
        UltraGridColumn27.Width = 116
        UltraGridColumn27.ForceApplyResources = "Header"
        UltraGridColumn28.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn28.Header, "UltraGridColumn28.Header")
        UltraGridColumn28.Header.VisiblePosition = 11
        UltraGridColumn28.ForceApplyResources = "Header"
        UltraGridColumn29.Header.VisiblePosition = 12
        UltraGridColumn30.Header.VisiblePosition = 13
        UltraGridColumn31.Header.VisiblePosition = 14
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn17, UltraGridColumn18, UltraGridColumn19, UltraGridColumn20, UltraGridColumn21, UltraGridColumn22, UltraGridColumn23, UltraGridColumn24, UltraGridColumn25, UltraGridColumn26, UltraGridColumn27, UltraGridColumn28, UltraGridColumn29, UltraGridColumn30, UltraGridColumn31})
        Me.grdCat.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Me.grdCat.DisplayLayout.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Me.grdCat.DisplayLayout.CaptionVisible = Infragistics.Win.DefaultableBoolean.[False]
        Appearance38.BackColor = System.Drawing.SystemColors.ActiveBorder
        Appearance38.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance38.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance38.BorderColor = System.Drawing.SystemColors.Window
        resources.ApplyResources(Appearance38.FontData, "Appearance38.FontData")
        resources.ApplyResources(Appearance38, "Appearance38")
        Appearance38.ForceApplyResources = "FontData|"
        Me.grdCat.DisplayLayout.GroupByBox.Appearance = Appearance38
        Appearance39.ForeColor = System.Drawing.SystemColors.GrayText
        resources.ApplyResources(Appearance39.FontData, "Appearance39.FontData")
        resources.ApplyResources(Appearance39, "Appearance39")
        Appearance39.ForceApplyResources = "FontData|"
        Me.grdCat.DisplayLayout.GroupByBox.BandLabelAppearance = Appearance39
        Me.grdCat.DisplayLayout.GroupByBox.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Appearance40.BackColor = System.Drawing.SystemColors.ControlLightLight
        Appearance40.BackColor2 = System.Drawing.SystemColors.Control
        Appearance40.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance40.ForeColor = System.Drawing.SystemColors.GrayText
        resources.ApplyResources(Appearance40.FontData, "Appearance40.FontData")
        resources.ApplyResources(Appearance40, "Appearance40")
        Appearance40.ForceApplyResources = "FontData|"
        Me.grdCat.DisplayLayout.GroupByBox.PromptAppearance = Appearance40
        Appearance41.BackColor = System.Drawing.SystemColors.Window
        Appearance41.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Appearance41.FontData, "Appearance41.FontData")
        resources.ApplyResources(Appearance41, "Appearance41")
        Appearance41.ForceApplyResources = "FontData|"
        Me.grdCat.DisplayLayout.Override.ActiveCellAppearance = Appearance41
        Appearance42.BackColor = System.Drawing.SystemColors.Highlight
        Appearance42.ForeColor = System.Drawing.SystemColors.HighlightText
        resources.ApplyResources(Appearance42.FontData, "Appearance42.FontData")
        resources.ApplyResources(Appearance42, "Appearance42")
        Appearance42.ForceApplyResources = "FontData|"
        Me.grdCat.DisplayLayout.Override.ActiveRowAppearance = Appearance42
        Me.grdCat.DisplayLayout.Override.BorderStyleCell = Infragistics.Win.UIElementBorderStyle.Dotted
        Me.grdCat.DisplayLayout.Override.BorderStyleRow = Infragistics.Win.UIElementBorderStyle.Dotted
        Appearance43.BackColor = System.Drawing.SystemColors.Window
        resources.ApplyResources(Appearance43.FontData, "Appearance43.FontData")
        resources.ApplyResources(Appearance43, "Appearance43")
        Appearance43.ForceApplyResources = "FontData|"
        Me.grdCat.DisplayLayout.Override.CardAreaAppearance = Appearance43
        Appearance44.BorderColor = System.Drawing.Color.Silver
        Appearance44.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter
        resources.ApplyResources(Appearance44.FontData, "Appearance44.FontData")
        resources.ApplyResources(Appearance44, "Appearance44")
        Appearance44.ForceApplyResources = "FontData|"
        Me.grdCat.DisplayLayout.Override.CellAppearance = Appearance44
        Me.grdCat.DisplayLayout.Override.CellPadding = 0
        Appearance45.BackColor = System.Drawing.SystemColors.Control
        Appearance45.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance45.BackGradientAlignment = Infragistics.Win.GradientAlignment.Element
        Appearance45.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance45.BorderColor = System.Drawing.SystemColors.Window
        resources.ApplyResources(Appearance45.FontData, "Appearance45.FontData")
        resources.ApplyResources(Appearance45, "Appearance45")
        Appearance45.ForceApplyResources = "FontData|"
        Me.grdCat.DisplayLayout.Override.GroupByRowAppearance = Appearance45
        resources.ApplyResources(Appearance46, "Appearance46")
        resources.ApplyResources(Appearance46.FontData, "Appearance46.FontData")
        Appearance46.ForceApplyResources = "FontData|"
        Me.grdCat.DisplayLayout.Override.HeaderAppearance = Appearance46
        Me.grdCat.DisplayLayout.Override.HeaderStyle = Infragistics.Win.HeaderStyle.WindowsXPCommand
        Appearance47.BackColor = System.Drawing.SystemColors.Window
        Appearance47.BorderColor = System.Drawing.Color.Silver
        resources.ApplyResources(Appearance47.FontData, "Appearance47.FontData")
        resources.ApplyResources(Appearance47, "Appearance47")
        Appearance47.ForceApplyResources = "FontData|"
        Me.grdCat.DisplayLayout.Override.RowAppearance = Appearance47
        Appearance48.BackColor = System.Drawing.SystemColors.ControlLight
        resources.ApplyResources(Appearance48.FontData, "Appearance48.FontData")
        resources.ApplyResources(Appearance48, "Appearance48")
        Appearance48.ForceApplyResources = "FontData|"
        Me.grdCat.DisplayLayout.Override.TemplateAddRowAppearance = Appearance48
        resources.ApplyResources(Me.grdCat, "grdCat")
        Me.grdCat.Name = "grdCat"
        '
        'UltraPanel3
        '
        Appearance49.BackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(255, Byte), Integer))
        resources.ApplyResources(Appearance49.FontData, "Appearance49.FontData")
        resources.ApplyResources(Appearance49, "Appearance49")
        Appearance49.ForceApplyResources = "FontData|"
        Me.UltraPanel3.Appearance = Appearance49
        '
        'UltraPanel3.ClientArea
        '
        Me.UltraPanel3.ClientArea.Controls.Add(Me.lblCatCount)
        Me.UltraPanel3.ClientArea.Controls.Add(Me.btnSearch)
        Me.UltraPanel3.ClientArea.Controls.Add(Me.cbxCustCat)
        Me.UltraPanel3.ClientArea.Controls.Add(Me.UltraLabel6)
        resources.ApplyResources(Me.UltraPanel3, "UltraPanel3")
        Me.UltraPanel3.Name = "UltraPanel3"
        '
        'lblCatCount
        '
        resources.ApplyResources(Appearance50, "Appearance50")
        resources.ApplyResources(Appearance50.FontData, "Appearance50.FontData")
        Appearance50.ForceApplyResources = "FontData|"
        Me.lblCatCount.Appearance = Appearance50
        resources.ApplyResources(Me.lblCatCount, "lblCatCount")
        Me.lblCatCount.Name = "lblCatCount"
        '
        'btnSearch
        '
        Appearance35.Image = "Refresh.png"
        resources.ApplyResources(Appearance35.FontData, "Appearance35.FontData")
        resources.ApplyResources(Appearance35, "Appearance35")
        Appearance35.ForceApplyResources = "FontData|"
        Me.btnSearch.Appearance = Appearance35
        Me.btnSearch.ButtonStyle = Infragistics.Win.UIElementButtonStyle.ButtonSoft
        resources.ApplyResources(Me.btnSearch, "btnSearch")
        Me.btnSearch.ImageList = Me.ImageList1
        Me.btnSearch.Name = "btnSearch"
        '
        'cbxCustCat
        '
        resources.ApplyResources(Me.cbxCustCat, "cbxCustCat")
        Me.cbxCustCat.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cbxCustCat.Name = "cbxCustCat"
        '
        'UltraLabel6
        '
        resources.ApplyResources(Appearance51, "Appearance51")
        resources.ApplyResources(Appearance51.FontData, "Appearance51.FontData")
        Appearance51.ForceApplyResources = "FontData|"
        Me.UltraLabel6.Appearance = Appearance51
        resources.ApplyResources(Me.UltraLabel6, "UltraLabel6")
        Me.UltraLabel6.Name = "UltraLabel6"
        '
        'UltraTabPageControl2
        '
        Me.UltraTabPageControl2.Controls.Add(Me.grdSource)
        Me.UltraTabPageControl2.Controls.Add(Me.UltraPanel5)
        resources.ApplyResources(Me.UltraTabPageControl2, "UltraTabPageControl2")
        Me.UltraTabPageControl2.Name = "UltraTabPageControl2"
        '
        'grdSource
        '
        Me.grdSource.CalcManager = Me.UltraCalcManager1
        Me.grdSource.DataSource = Me.dsSource
        Appearance52.BackColor = System.Drawing.SystemColors.Window
        Appearance52.BorderColor = System.Drawing.SystemColors.InactiveCaption
        resources.ApplyResources(Appearance52.FontData, "Appearance52.FontData")
        resources.ApplyResources(Appearance52, "Appearance52")
        Appearance52.ForceApplyResources = "FontData|"
        Me.grdSource.DisplayLayout.Appearance = Appearance52
        UltraGridColumn32.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn32.Header, "UltraGridColumn32.Header")
        UltraGridColumn32.Header.VisiblePosition = 0
        UltraGridColumn32.ForceApplyResources = "Header"
        UltraGridColumn33.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn33.Header, "UltraGridColumn33.Header")
        UltraGridColumn33.Header.VisiblePosition = 1
        UltraGridColumn33.ForceApplyResources = "Header"
        UltraGridColumn34.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn34.Header, "UltraGridColumn34.Header")
        UltraGridColumn34.Header.VisiblePosition = 2
        UltraGridColumn34.Width = 162
        UltraGridColumn34.ForceApplyResources = "Header"
        UltraGridColumn35.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn35.Header, "UltraGridColumn35.Header")
        UltraGridColumn35.Header.VisiblePosition = 3
        UltraGridColumn35.Width = 310
        UltraGridColumn35.ForceApplyResources = "Header"
        UltraGridColumn36.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        Appearance19.Image = Global.Clinic13.My.Resources.Resources.TaskDialog
        UltraGridColumn36.CellButtonAppearance = Appearance19
        resources.ApplyResources(UltraGridColumn36.Header, "UltraGridColumn36.Header")
        UltraGridColumn36.Header.VisiblePosition = 4
        UltraGridColumn36.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.Button
        UltraGridColumn36.Width = 404
        UltraGridColumn36.ForceApplyResources = "Header"
        UltraGridBand2.Columns.AddRange(New Object() {UltraGridColumn32, UltraGridColumn33, UltraGridColumn34, UltraGridColumn35, UltraGridColumn36})
        Me.grdSource.DisplayLayout.BandsSerializer.Add(UltraGridBand2)
        Me.grdSource.DisplayLayout.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Me.grdSource.DisplayLayout.CaptionVisible = Infragistics.Win.DefaultableBoolean.[False]
        Appearance54.BackColor = System.Drawing.SystemColors.ActiveBorder
        Appearance54.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance54.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance54.BorderColor = System.Drawing.SystemColors.Window
        resources.ApplyResources(Appearance54.FontData, "Appearance54.FontData")
        resources.ApplyResources(Appearance54, "Appearance54")
        Appearance54.ForceApplyResources = "FontData|"
        Me.grdSource.DisplayLayout.GroupByBox.Appearance = Appearance54
        Appearance55.ForeColor = System.Drawing.SystemColors.GrayText
        resources.ApplyResources(Appearance55.FontData, "Appearance55.FontData")
        resources.ApplyResources(Appearance55, "Appearance55")
        Appearance55.ForceApplyResources = "FontData|"
        Me.grdSource.DisplayLayout.GroupByBox.BandLabelAppearance = Appearance55
        Me.grdSource.DisplayLayout.GroupByBox.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Appearance56.BackColor = System.Drawing.SystemColors.ControlLightLight
        Appearance56.BackColor2 = System.Drawing.SystemColors.Control
        Appearance56.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance56.ForeColor = System.Drawing.SystemColors.GrayText
        resources.ApplyResources(Appearance56.FontData, "Appearance56.FontData")
        resources.ApplyResources(Appearance56, "Appearance56")
        Appearance56.ForceApplyResources = "FontData|"
        Me.grdSource.DisplayLayout.GroupByBox.PromptAppearance = Appearance56
        Appearance57.BackColor = System.Drawing.SystemColors.Window
        Appearance57.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Appearance57.FontData, "Appearance57.FontData")
        resources.ApplyResources(Appearance57, "Appearance57")
        Appearance57.ForceApplyResources = "FontData|"
        Me.grdSource.DisplayLayout.Override.ActiveCellAppearance = Appearance57
        Appearance58.BackColor = System.Drawing.SystemColors.Highlight
        Appearance58.ForeColor = System.Drawing.SystemColors.HighlightText
        resources.ApplyResources(Appearance58.FontData, "Appearance58.FontData")
        resources.ApplyResources(Appearance58, "Appearance58")
        Appearance58.ForceApplyResources = "FontData|"
        Me.grdSource.DisplayLayout.Override.ActiveRowAppearance = Appearance58
        Me.grdSource.DisplayLayout.Override.BorderStyleCell = Infragistics.Win.UIElementBorderStyle.Dotted
        Me.grdSource.DisplayLayout.Override.BorderStyleRow = Infragistics.Win.UIElementBorderStyle.Dotted
        Appearance59.BackColor = System.Drawing.SystemColors.Window
        resources.ApplyResources(Appearance59.FontData, "Appearance59.FontData")
        resources.ApplyResources(Appearance59, "Appearance59")
        Appearance59.ForceApplyResources = "FontData|"
        Me.grdSource.DisplayLayout.Override.CardAreaAppearance = Appearance59
        Appearance60.BorderColor = System.Drawing.Color.Silver
        Appearance60.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter
        resources.ApplyResources(Appearance60.FontData, "Appearance60.FontData")
        resources.ApplyResources(Appearance60, "Appearance60")
        Appearance60.ForceApplyResources = "FontData|"
        Me.grdSource.DisplayLayout.Override.CellAppearance = Appearance60
        Me.grdSource.DisplayLayout.Override.CellPadding = 0
        Appearance61.BackColor = System.Drawing.SystemColors.Control
        Appearance61.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance61.BackGradientAlignment = Infragistics.Win.GradientAlignment.Element
        Appearance61.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance61.BorderColor = System.Drawing.SystemColors.Window
        resources.ApplyResources(Appearance61.FontData, "Appearance61.FontData")
        resources.ApplyResources(Appearance61, "Appearance61")
        Appearance61.ForceApplyResources = "FontData|"
        Me.grdSource.DisplayLayout.Override.GroupByRowAppearance = Appearance61
        resources.ApplyResources(Appearance62, "Appearance62")
        resources.ApplyResources(Appearance62.FontData, "Appearance62.FontData")
        Appearance62.ForceApplyResources = "FontData|"
        Me.grdSource.DisplayLayout.Override.HeaderAppearance = Appearance62
        Me.grdSource.DisplayLayout.Override.HeaderStyle = Infragistics.Win.HeaderStyle.WindowsXPCommand
        Appearance63.BackColor = System.Drawing.SystemColors.Window
        Appearance63.BorderColor = System.Drawing.Color.Silver
        resources.ApplyResources(Appearance63.FontData, "Appearance63.FontData")
        resources.ApplyResources(Appearance63, "Appearance63")
        Appearance63.ForceApplyResources = "FontData|"
        Me.grdSource.DisplayLayout.Override.RowAppearance = Appearance63
        Appearance64.BackColor = System.Drawing.SystemColors.ControlLight
        resources.ApplyResources(Appearance64.FontData, "Appearance64.FontData")
        resources.ApplyResources(Appearance64, "Appearance64")
        Appearance64.ForceApplyResources = "FontData|"
        Me.grdSource.DisplayLayout.Override.TemplateAddRowAppearance = Appearance64
        resources.ApplyResources(Me.grdSource, "grdSource")
        Me.grdSource.Name = "grdSource"
        '
        'dsSource
        '
        Me.dsSource.Band.Columns.AddRange(New Object() {UltraDataColumn16, UltraDataColumn17, UltraDataColumn18, UltraDataColumn19, UltraDataColumn20})
        Me.dsSource.Band.Key = "customer"
        '
        'UltraPanel5
        '
        Appearance65.BackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(255, Byte), Integer))
        resources.ApplyResources(Appearance65.FontData, "Appearance65.FontData")
        resources.ApplyResources(Appearance65, "Appearance65")
        Appearance65.ForceApplyResources = "FontData|"
        Me.UltraPanel5.Appearance = Appearance65
        '
        'UltraPanel5.ClientArea
        '
        Me.UltraPanel5.ClientArea.Controls.Add(Me.lblSourceCount)
        Me.UltraPanel5.ClientArea.Controls.Add(Me.btnSourceSearch)
        Me.UltraPanel5.ClientArea.Controls.Add(Me.cbxMissingOrder)
        Me.UltraPanel5.ClientArea.Controls.Add(Me.Panel2)
        Me.UltraPanel5.ClientArea.Controls.Add(Me.txtSourceOther)
        Me.UltraPanel5.ClientArea.Controls.Add(Me.cbxSource)
        Me.UltraPanel5.ClientArea.Controls.Add(Me.UltraLabel13)
        resources.ApplyResources(Me.UltraPanel5, "UltraPanel5")
        Me.UltraPanel5.Name = "UltraPanel5"
        '
        'lblSourceCount
        '
        resources.ApplyResources(Appearance66, "Appearance66")
        resources.ApplyResources(Appearance66.FontData, "Appearance66.FontData")
        Appearance66.ForceApplyResources = "FontData|"
        Me.lblSourceCount.Appearance = Appearance66
        resources.ApplyResources(Me.lblSourceCount, "lblSourceCount")
        Me.lblSourceCount.Name = "lblSourceCount"
        '
        'btnSourceSearch
        '
        Appearance67.Image = "Refresh.png"
        resources.ApplyResources(Appearance67.FontData, "Appearance67.FontData")
        resources.ApplyResources(Appearance67, "Appearance67")
        Appearance67.ForceApplyResources = "FontData|"
        Me.btnSourceSearch.Appearance = Appearance67
        Me.btnSourceSearch.ButtonStyle = Infragistics.Win.UIElementButtonStyle.ButtonSoft
        resources.ApplyResources(Me.btnSourceSearch, "btnSourceSearch")
        Me.btnSourceSearch.ImageList = Me.ImageList1
        Me.btnSourceSearch.Name = "btnSourceSearch"
        '
        'cbxMissingOrder
        '
        resources.ApplyResources(Appearance13.FontData, "Appearance13.FontData")
        resources.ApplyResources(Appearance13, "Appearance13")
        Appearance13.ForceApplyResources = "FontData|"
        Me.cbxMissingOrder.Appearance = Appearance13
        Me.cbxMissingOrder.ButtonStyle = Infragistics.Win.UIElementButtonStyle.ButtonSoft
        resources.ApplyResources(Me.cbxMissingOrder, "cbxMissingOrder")
        Me.cbxMissingOrder.Name = "cbxMissingOrder"
        '
        'Panel2
        '
        resources.ApplyResources(Me.Panel2, "Panel2")
        Me.Panel2.Name = "Panel2"
        '
        'txtSourceOther
        '
        resources.ApplyResources(Me.txtSourceOther, "txtSourceOther")
        Me.txtSourceOther.Name = "txtSourceOther"
        '
        'cbxSource
        '
        resources.ApplyResources(Me.cbxSource, "cbxSource")
        Me.cbxSource.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        ValueListItem1.DataValue = "ALL"
        resources.ApplyResources(ValueListItem1, "ValueListItem1")
        ValueListItem1.ForceApplyResources = ""
        ValueListItem2.DataValue = "網路得知"
        resources.ApplyResources(ValueListItem2, "ValueListItem2")
        ValueListItem2.ForceApplyResources = ""
        ValueListItem3.DataValue = "朋友介紹"
        resources.ApplyResources(ValueListItem3, "ValueListItem3")
        ValueListItem3.ForceApplyResources = ""
        ValueListItem4.DataValue = "部落客推薦"
        resources.ApplyResources(ValueListItem4, "ValueListItem4")
        ValueListItem4.ForceApplyResources = ""
        ValueListItem5.DataValue = "關鍵字搜尋"
        resources.ApplyResources(ValueListItem5, "ValueListItem5")
        ValueListItem5.ForceApplyResources = ""
        ValueListItem6.DataValue = "其他"
        resources.ApplyResources(ValueListItem6, "ValueListItem6")
        ValueListItem6.ForceApplyResources = ""
        Me.cbxSource.Items.AddRange(New Infragistics.Win.ValueListItem() {ValueListItem1, ValueListItem2, ValueListItem3, ValueListItem4, ValueListItem5, ValueListItem6})
        Me.cbxSource.Name = "cbxSource"
        '
        'UltraLabel13
        '
        resources.ApplyResources(Appearance69, "Appearance69")
        resources.ApplyResources(Appearance69.FontData, "Appearance69.FontData")
        Appearance69.ForceApplyResources = "FontData|"
        Me.UltraLabel13.Appearance = Appearance69
        resources.ApplyResources(Me.UltraLabel13, "UltraLabel13")
        Me.UltraLabel13.Name = "UltraLabel13"
        '
        'UltraTabPageControl3
        '
        Me.UltraTabPageControl3.Controls.Add(Me.grdTranDate)
        Me.UltraTabPageControl3.Controls.Add(Me.UltraPanel1)
        resources.ApplyResources(Me.UltraTabPageControl3, "UltraTabPageControl3")
        Me.UltraTabPageControl3.Name = "UltraTabPageControl3"
        '
        'grdTranDate
        '
        Me.grdTranDate.CalcManager = Me.UltraCalcManager1
        Me.grdTranDate.DataSource = Me.dsTranDate
        Appearance70.BackColor = System.Drawing.SystemColors.Window
        Appearance70.BorderColor = System.Drawing.SystemColors.InactiveCaption
        resources.ApplyResources(Appearance70.FontData, "Appearance70.FontData")
        resources.ApplyResources(Appearance70, "Appearance70")
        Appearance70.ForceApplyResources = "FontData|"
        Me.grdTranDate.DisplayLayout.Appearance = Appearance70
        UltraGridColumn37.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn37.Header.VisiblePosition = 0
        UltraGridColumn37.Hidden = True
        UltraGridColumn37.Width = 73
        UltraGridColumn38.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn38.Header, "UltraGridColumn38.Header")
        UltraGridColumn38.Header.VisiblePosition = 2
        UltraGridColumn38.Width = 121
        UltraGridColumn38.ForceApplyResources = "Header"
        UltraGridColumn39.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn39.Header.VisiblePosition = 3
        UltraGridColumn39.Hidden = True
        UltraGridColumn39.Width = 58
        UltraGridColumn40.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance20, "Appearance20")
        Appearance20.ForceApplyResources = ""
        UltraGridColumn40.CellAppearance = Appearance20
        resources.ApplyResources(UltraGridColumn40, "UltraGridColumn40")
        resources.ApplyResources(Appearance21, "Appearance21")
        Appearance21.ForceApplyResources = ""
        UltraGridColumn40.Header.Appearance = Appearance21
        resources.ApplyResources(UltraGridColumn40.Header, "UltraGridColumn40.Header")
        UltraGridColumn40.Header.VisiblePosition = 5
        UltraGridColumn40.Width = 128
        UltraGridColumn40.ForceApplyResources = "|Header"
        UltraGridColumn41.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn41.Header, "UltraGridColumn41.Header")
        UltraGridColumn41.Header.VisiblePosition = 7
        UltraGridColumn41.Hidden = True
        UltraGridColumn41.Width = 98
        UltraGridColumn41.ForceApplyResources = "Header"
        UltraGridColumn42.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn42.Header, "UltraGridColumn42.Header")
        UltraGridColumn42.Header.VisiblePosition = 1
        UltraGridColumn42.Width = 115
        UltraGridColumn42.ForceApplyResources = "Header"
        UltraGridColumn43.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn43.Header, "UltraGridColumn43.Header")
        UltraGridColumn43.Header.VisiblePosition = 8
        UltraGridColumn43.Width = 143
        UltraGridColumn43.ForceApplyResources = "Header"
        UltraGridColumn44.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn44.Header, "UltraGridColumn44.Header")
        UltraGridColumn44.Header.VisiblePosition = 4
        UltraGridColumn44.MaskDisplayMode = Infragistics.Win.UltraWinMaskedEdit.MaskMode.IncludeLiterals
        resources.ApplyResources(UltraGridColumn44, "UltraGridColumn44")
        UltraGridColumn44.Width = 143
        UltraGridColumn44.ForceApplyResources = "Header|"
        UltraGridColumn45.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance22, "Appearance22")
        Appearance22.ForceApplyResources = ""
        UltraGridColumn45.CellAppearance = Appearance22
        resources.ApplyResources(UltraGridColumn45, "UltraGridColumn45")
        resources.ApplyResources(Appearance23, "Appearance23")
        Appearance23.ForceApplyResources = ""
        UltraGridColumn45.Header.Appearance = Appearance23
        resources.ApplyResources(UltraGridColumn45.Header, "UltraGridColumn45.Header")
        UltraGridColumn45.Header.VisiblePosition = 6
        UltraGridColumn45.Width = 128
        UltraGridColumn45.ForceApplyResources = "|Header"
        UltraGridColumn46.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        UltraGridColumn46.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance24, "Appearance24")
        Appearance24.ForceApplyResources = ""
        UltraGridColumn46.CellButtonAppearance = Appearance24
        UltraGridColumn46.Formula = "if( [is_closed] , ""已結案"" , ""變更為已結案"" )"
        resources.ApplyResources(Appearance25, "Appearance25")
        Appearance25.ForceApplyResources = ""
        UltraGridColumn46.Header.Appearance = Appearance25
        resources.ApplyResources(UltraGridColumn46.Header, "UltraGridColumn46.Header")
        UltraGridColumn46.Header.VisiblePosition = 9
        UltraGridColumn46.Hidden = True
        UltraGridColumn46.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.Button
        UltraGridColumn46.ForceApplyResources = "Header"
        UltraGridBand3.Columns.AddRange(New Object() {UltraGridColumn37, UltraGridColumn38, UltraGridColumn39, UltraGridColumn40, UltraGridColumn41, UltraGridColumn42, UltraGridColumn43, UltraGridColumn44, UltraGridColumn45, UltraGridColumn46})
        Me.grdTranDate.DisplayLayout.BandsSerializer.Add(UltraGridBand3)
        Me.grdTranDate.DisplayLayout.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Me.grdTranDate.DisplayLayout.CaptionVisible = Infragistics.Win.DefaultableBoolean.[False]
        Appearance77.BackColor = System.Drawing.SystemColors.ActiveBorder
        Appearance77.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance77.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance77.BorderColor = System.Drawing.SystemColors.Window
        resources.ApplyResources(Appearance77.FontData, "Appearance77.FontData")
        resources.ApplyResources(Appearance77, "Appearance77")
        Appearance77.ForceApplyResources = "FontData|"
        Me.grdTranDate.DisplayLayout.GroupByBox.Appearance = Appearance77
        Appearance78.ForeColor = System.Drawing.SystemColors.GrayText
        resources.ApplyResources(Appearance78.FontData, "Appearance78.FontData")
        resources.ApplyResources(Appearance78, "Appearance78")
        Appearance78.ForceApplyResources = "FontData|"
        Me.grdTranDate.DisplayLayout.GroupByBox.BandLabelAppearance = Appearance78
        Me.grdTranDate.DisplayLayout.GroupByBox.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Appearance79.BackColor = System.Drawing.SystemColors.ControlLightLight
        Appearance79.BackColor2 = System.Drawing.SystemColors.Control
        Appearance79.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance79.ForeColor = System.Drawing.SystemColors.GrayText
        resources.ApplyResources(Appearance79.FontData, "Appearance79.FontData")
        resources.ApplyResources(Appearance79, "Appearance79")
        Appearance79.ForceApplyResources = "FontData|"
        Me.grdTranDate.DisplayLayout.GroupByBox.PromptAppearance = Appearance79
        Appearance80.BackColor = System.Drawing.SystemColors.Window
        Appearance80.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Appearance80.FontData, "Appearance80.FontData")
        resources.ApplyResources(Appearance80, "Appearance80")
        Appearance80.ForceApplyResources = "FontData|"
        Me.grdTranDate.DisplayLayout.Override.ActiveCellAppearance = Appearance80
        Appearance81.BackColor = System.Drawing.SystemColors.Highlight
        Appearance81.ForeColor = System.Drawing.SystemColors.HighlightText
        resources.ApplyResources(Appearance81.FontData, "Appearance81.FontData")
        resources.ApplyResources(Appearance81, "Appearance81")
        Appearance81.ForceApplyResources = "FontData|"
        Me.grdTranDate.DisplayLayout.Override.ActiveRowAppearance = Appearance81
        Me.grdTranDate.DisplayLayout.Override.BorderStyleCell = Infragistics.Win.UIElementBorderStyle.Dotted
        Me.grdTranDate.DisplayLayout.Override.BorderStyleRow = Infragistics.Win.UIElementBorderStyle.Dotted
        Appearance82.BackColor = System.Drawing.SystemColors.Window
        resources.ApplyResources(Appearance82.FontData, "Appearance82.FontData")
        resources.ApplyResources(Appearance82, "Appearance82")
        Appearance82.ForceApplyResources = "FontData|"
        Me.grdTranDate.DisplayLayout.Override.CardAreaAppearance = Appearance82
        Appearance83.BorderColor = System.Drawing.Color.Silver
        Appearance83.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter
        resources.ApplyResources(Appearance83.FontData, "Appearance83.FontData")
        resources.ApplyResources(Appearance83, "Appearance83")
        Appearance83.ForceApplyResources = "FontData|"
        Me.grdTranDate.DisplayLayout.Override.CellAppearance = Appearance83
        Me.grdTranDate.DisplayLayout.Override.CellPadding = 0
        Appearance84.BackColor = System.Drawing.SystemColors.Control
        Appearance84.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance84.BackGradientAlignment = Infragistics.Win.GradientAlignment.Element
        Appearance84.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance84.BorderColor = System.Drawing.SystemColors.Window
        resources.ApplyResources(Appearance84.FontData, "Appearance84.FontData")
        resources.ApplyResources(Appearance84, "Appearance84")
        Appearance84.ForceApplyResources = "FontData|"
        Me.grdTranDate.DisplayLayout.Override.GroupByRowAppearance = Appearance84
        resources.ApplyResources(Appearance85, "Appearance85")
        resources.ApplyResources(Appearance85.FontData, "Appearance85.FontData")
        Appearance85.ForceApplyResources = "FontData|"
        Me.grdTranDate.DisplayLayout.Override.HeaderAppearance = Appearance85
        Me.grdTranDate.DisplayLayout.Override.HeaderStyle = Infragistics.Win.HeaderStyle.WindowsXPCommand
        Appearance86.BackColor = System.Drawing.SystemColors.Window
        Appearance86.BorderColor = System.Drawing.Color.Silver
        resources.ApplyResources(Appearance86.FontData, "Appearance86.FontData")
        resources.ApplyResources(Appearance86, "Appearance86")
        Appearance86.ForceApplyResources = "FontData|"
        Me.grdTranDate.DisplayLayout.Override.RowAppearance = Appearance86
        Appearance87.BackColor = System.Drawing.SystemColors.ControlLight
        resources.ApplyResources(Appearance87.FontData, "Appearance87.FontData")
        resources.ApplyResources(Appearance87, "Appearance87")
        Appearance87.ForceApplyResources = "FontData|"
        Me.grdTranDate.DisplayLayout.Override.TemplateAddRowAppearance = Appearance87
        resources.ApplyResources(Me.grdTranDate, "grdTranDate")
        Me.grdTranDate.Name = "grdTranDate"
        '
        'dsTranDate
        '
        UltraDataColumn21.DataType = GetType(System.Guid)
        UltraDataColumn24.DataType = GetType(Integer)
        UltraDataColumn25.DataType = GetType(Boolean)
        UltraDataColumn28.DataType = GetType(Date)
        UltraDataColumn29.DataType = GetType(Integer)
        Me.dsTranDate.Band.Columns.AddRange(New Object() {UltraDataColumn21, UltraDataColumn22, UltraDataColumn23, UltraDataColumn24, UltraDataColumn25, UltraDataColumn26, UltraDataColumn27, UltraDataColumn28, UltraDataColumn29})
        Me.dsTranDate.Band.Key = "ord010"
        '
        'UltraPanel1
        '
        Appearance88.BackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(255, Byte), Integer))
        resources.ApplyResources(Appearance88.FontData, "Appearance88.FontData")
        resources.ApplyResources(Appearance88, "Appearance88")
        Appearance88.ForceApplyResources = "FontData|"
        Me.UltraPanel1.Appearance = Appearance88
        '
        'UltraPanel1.ClientArea
        '
        Me.UltraPanel1.ClientArea.Controls.Add(Me.lblOrdDateCount)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.btnTranDateFind)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.dtpOrderDateEnd)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.UltraLabel9)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.dtpOrderDateFrom)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.UltraLabel1)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.UltraLabel10)
        resources.ApplyResources(Me.UltraPanel1, "UltraPanel1")
        Me.UltraPanel1.Name = "UltraPanel1"
        '
        'lblOrdDateCount
        '
        resources.ApplyResources(Appearance89, "Appearance89")
        resources.ApplyResources(Appearance89.FontData, "Appearance89.FontData")
        Appearance89.ForceApplyResources = "FontData|"
        Me.lblOrdDateCount.Appearance = Appearance89
        resources.ApplyResources(Me.lblOrdDateCount, "lblOrdDateCount")
        Me.lblOrdDateCount.Name = "lblOrdDateCount"
        '
        'btnTranDateFind
        '
        Appearance90.Image = "Refresh.png"
        resources.ApplyResources(Appearance90.FontData, "Appearance90.FontData")
        resources.ApplyResources(Appearance90, "Appearance90")
        Appearance90.ForceApplyResources = "FontData|"
        Me.btnTranDateFind.Appearance = Appearance90
        Me.btnTranDateFind.ButtonStyle = Infragistics.Win.UIElementButtonStyle.ButtonSoft
        resources.ApplyResources(Me.btnTranDateFind, "btnTranDateFind")
        Me.btnTranDateFind.ImageList = Me.ImageList1
        Me.btnTranDateFind.Name = "btnTranDateFind"
        '
        'dtpOrderDateEnd
        '
        resources.ApplyResources(Me.dtpOrderDateEnd, "dtpOrderDateEnd")
        Me.dtpOrderDateEnd.DateTime = New Date(2011, 7, 2, 0, 0, 0, 0)
        Me.dtpOrderDateEnd.Name = "dtpOrderDateEnd"
        Me.dtpOrderDateEnd.Value = New Date(2011, 7, 2, 0, 0, 0, 0)
        '
        'UltraLabel9
        '
        resources.ApplyResources(Appearance91, "Appearance91")
        resources.ApplyResources(Appearance91.FontData, "Appearance91.FontData")
        Appearance91.ForceApplyResources = "FontData|"
        Me.UltraLabel9.Appearance = Appearance91
        resources.ApplyResources(Me.UltraLabel9, "UltraLabel9")
        Me.UltraLabel9.Name = "UltraLabel9"
        '
        'dtpOrderDateFrom
        '
        resources.ApplyResources(Me.dtpOrderDateFrom, "dtpOrderDateFrom")
        Me.dtpOrderDateFrom.DateTime = New Date(2011, 7, 2, 0, 0, 0, 0)
        Me.dtpOrderDateFrom.Name = "dtpOrderDateFrom"
        Me.dtpOrderDateFrom.Value = New Date(2011, 7, 2, 0, 0, 0, 0)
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
        'UltraLabel10
        '
        resources.ApplyResources(Appearance93, "Appearance93")
        resources.ApplyResources(Appearance93.FontData, "Appearance93.FontData")
        Appearance93.ForceApplyResources = "FontData|"
        Me.UltraLabel10.Appearance = Appearance93
        resources.ApplyResources(Me.UltraLabel10, "UltraLabel10")
        Me.UltraLabel10.Name = "UltraLabel10"
        '
        'UltraTabPageControl4
        '
        Me.UltraTabPageControl4.Controls.Add(Me.grdOrdAmount)
        Me.UltraTabPageControl4.Controls.Add(Me.UltraPanel4)
        resources.ApplyResources(Me.UltraTabPageControl4, "UltraTabPageControl4")
        Me.UltraTabPageControl4.Name = "UltraTabPageControl4"
        '
        'grdOrdAmount
        '
        Me.grdOrdAmount.CalcManager = Me.UltraCalcManager1
        Me.grdOrdAmount.DataSource = Me.dsTranAmount
        Appearance94.BackColor = System.Drawing.SystemColors.Window
        Appearance94.BorderColor = System.Drawing.SystemColors.InactiveCaption
        resources.ApplyResources(Appearance94.FontData, "Appearance94.FontData")
        resources.ApplyResources(Appearance94, "Appearance94")
        Appearance94.ForceApplyResources = "FontData|"
        Me.grdOrdAmount.DisplayLayout.Appearance = Appearance94
        UltraGridColumn47.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn47.Header.VisiblePosition = 0
        UltraGridColumn47.Hidden = True
        UltraGridColumn47.Width = 73
        UltraGridColumn48.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn48.Header, "UltraGridColumn48.Header")
        UltraGridColumn48.Header.VisiblePosition = 2
        UltraGridColumn48.Width = 121
        UltraGridColumn48.ForceApplyResources = "Header"
        UltraGridColumn49.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn49.Header.VisiblePosition = 3
        UltraGridColumn49.Hidden = True
        UltraGridColumn49.Width = 58
        UltraGridColumn50.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance26, "Appearance26")
        Appearance26.ForceApplyResources = ""
        UltraGridColumn50.CellAppearance = Appearance26
        resources.ApplyResources(UltraGridColumn50, "UltraGridColumn50")
        resources.ApplyResources(Appearance27, "Appearance27")
        Appearance27.ForceApplyResources = ""
        UltraGridColumn50.Header.Appearance = Appearance27
        resources.ApplyResources(UltraGridColumn50.Header, "UltraGridColumn50.Header")
        UltraGridColumn50.Header.VisiblePosition = 5
        UltraGridColumn50.Width = 128
        UltraGridColumn50.ForceApplyResources = "|Header"
        UltraGridColumn51.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn51.Header, "UltraGridColumn51.Header")
        UltraGridColumn51.Header.VisiblePosition = 7
        UltraGridColumn51.Hidden = True
        UltraGridColumn51.Width = 98
        UltraGridColumn51.ForceApplyResources = "Header"
        UltraGridColumn52.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn52.Header, "UltraGridColumn52.Header")
        UltraGridColumn52.Header.VisiblePosition = 1
        UltraGridColumn52.Width = 115
        UltraGridColumn52.ForceApplyResources = "Header"
        UltraGridColumn53.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn53.Header, "UltraGridColumn53.Header")
        UltraGridColumn53.Header.VisiblePosition = 8
        UltraGridColumn53.Width = 143
        UltraGridColumn53.ForceApplyResources = "Header"
        UltraGridColumn54.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn54.Header, "UltraGridColumn54.Header")
        UltraGridColumn54.Header.VisiblePosition = 4
        UltraGridColumn54.MaskDisplayMode = Infragistics.Win.UltraWinMaskedEdit.MaskMode.IncludeLiterals
        resources.ApplyResources(UltraGridColumn54, "UltraGridColumn54")
        UltraGridColumn54.Width = 143
        UltraGridColumn54.ForceApplyResources = "Header|"
        UltraGridColumn55.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance28, "Appearance28")
        Appearance28.ForceApplyResources = ""
        UltraGridColumn55.CellAppearance = Appearance28
        resources.ApplyResources(UltraGridColumn55, "UltraGridColumn55")
        resources.ApplyResources(UltraGridColumn55.Header, "UltraGridColumn55.Header")
        UltraGridColumn55.Header.VisiblePosition = 6
        UltraGridColumn55.Width = 128
        UltraGridColumn55.ForceApplyResources = "|Header"
        UltraGridColumn56.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        UltraGridColumn56.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance29, "Appearance29")
        Appearance29.ForceApplyResources = ""
        UltraGridColumn56.CellButtonAppearance = Appearance29
        UltraGridColumn56.Formula = "if( [is_closed] , ""已結案"" , ""變更為已結案"" )"
        resources.ApplyResources(Appearance30, "Appearance30")
        Appearance30.ForceApplyResources = ""
        UltraGridColumn56.Header.Appearance = Appearance30
        resources.ApplyResources(UltraGridColumn56.Header, "UltraGridColumn56.Header")
        UltraGridColumn56.Header.VisiblePosition = 9
        UltraGridColumn56.Hidden = True
        UltraGridColumn56.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.Button
        UltraGridColumn56.ForceApplyResources = "Header"
        UltraGridBand4.Columns.AddRange(New Object() {UltraGridColumn47, UltraGridColumn48, UltraGridColumn49, UltraGridColumn50, UltraGridColumn51, UltraGridColumn52, UltraGridColumn53, UltraGridColumn54, UltraGridColumn55, UltraGridColumn56})
        Me.grdOrdAmount.DisplayLayout.BandsSerializer.Add(UltraGridBand4)
        Me.grdOrdAmount.DisplayLayout.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Me.grdOrdAmount.DisplayLayout.CaptionVisible = Infragistics.Win.DefaultableBoolean.[False]
        Appearance100.BackColor = System.Drawing.SystemColors.ActiveBorder
        Appearance100.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance100.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance100.BorderColor = System.Drawing.SystemColors.Window
        resources.ApplyResources(Appearance100.FontData, "Appearance100.FontData")
        resources.ApplyResources(Appearance100, "Appearance100")
        Appearance100.ForceApplyResources = "FontData|"
        Me.grdOrdAmount.DisplayLayout.GroupByBox.Appearance = Appearance100
        Appearance101.ForeColor = System.Drawing.SystemColors.GrayText
        resources.ApplyResources(Appearance101.FontData, "Appearance101.FontData")
        resources.ApplyResources(Appearance101, "Appearance101")
        Appearance101.ForceApplyResources = "FontData|"
        Me.grdOrdAmount.DisplayLayout.GroupByBox.BandLabelAppearance = Appearance101
        Me.grdOrdAmount.DisplayLayout.GroupByBox.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Appearance102.BackColor = System.Drawing.SystemColors.ControlLightLight
        Appearance102.BackColor2 = System.Drawing.SystemColors.Control
        Appearance102.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance102.ForeColor = System.Drawing.SystemColors.GrayText
        resources.ApplyResources(Appearance102.FontData, "Appearance102.FontData")
        resources.ApplyResources(Appearance102, "Appearance102")
        Appearance102.ForceApplyResources = "FontData|"
        Me.grdOrdAmount.DisplayLayout.GroupByBox.PromptAppearance = Appearance102
        Appearance103.BackColor = System.Drawing.SystemColors.Window
        Appearance103.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Appearance103.FontData, "Appearance103.FontData")
        resources.ApplyResources(Appearance103, "Appearance103")
        Appearance103.ForceApplyResources = "FontData|"
        Me.grdOrdAmount.DisplayLayout.Override.ActiveCellAppearance = Appearance103
        Appearance104.BackColor = System.Drawing.SystemColors.Highlight
        Appearance104.ForeColor = System.Drawing.SystemColors.HighlightText
        resources.ApplyResources(Appearance104.FontData, "Appearance104.FontData")
        resources.ApplyResources(Appearance104, "Appearance104")
        Appearance104.ForceApplyResources = "FontData|"
        Me.grdOrdAmount.DisplayLayout.Override.ActiveRowAppearance = Appearance104
        Me.grdOrdAmount.DisplayLayout.Override.BorderStyleCell = Infragistics.Win.UIElementBorderStyle.Dotted
        Me.grdOrdAmount.DisplayLayout.Override.BorderStyleRow = Infragistics.Win.UIElementBorderStyle.Dotted
        Appearance105.BackColor = System.Drawing.SystemColors.Window
        resources.ApplyResources(Appearance105.FontData, "Appearance105.FontData")
        resources.ApplyResources(Appearance105, "Appearance105")
        Appearance105.ForceApplyResources = "FontData|"
        Me.grdOrdAmount.DisplayLayout.Override.CardAreaAppearance = Appearance105
        Appearance106.BorderColor = System.Drawing.Color.Silver
        Appearance106.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter
        resources.ApplyResources(Appearance106.FontData, "Appearance106.FontData")
        resources.ApplyResources(Appearance106, "Appearance106")
        Appearance106.ForceApplyResources = "FontData|"
        Me.grdOrdAmount.DisplayLayout.Override.CellAppearance = Appearance106
        Me.grdOrdAmount.DisplayLayout.Override.CellPadding = 0
        Appearance107.BackColor = System.Drawing.SystemColors.Control
        Appearance107.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance107.BackGradientAlignment = Infragistics.Win.GradientAlignment.Element
        Appearance107.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance107.BorderColor = System.Drawing.SystemColors.Window
        resources.ApplyResources(Appearance107.FontData, "Appearance107.FontData")
        resources.ApplyResources(Appearance107, "Appearance107")
        Appearance107.ForceApplyResources = "FontData|"
        Me.grdOrdAmount.DisplayLayout.Override.GroupByRowAppearance = Appearance107
        resources.ApplyResources(Appearance108, "Appearance108")
        resources.ApplyResources(Appearance108.FontData, "Appearance108.FontData")
        Appearance108.ForceApplyResources = "FontData|"
        Me.grdOrdAmount.DisplayLayout.Override.HeaderAppearance = Appearance108
        Me.grdOrdAmount.DisplayLayout.Override.HeaderStyle = Infragistics.Win.HeaderStyle.WindowsXPCommand
        Appearance109.BackColor = System.Drawing.SystemColors.Window
        Appearance109.BorderColor = System.Drawing.Color.Silver
        resources.ApplyResources(Appearance109.FontData, "Appearance109.FontData")
        resources.ApplyResources(Appearance109, "Appearance109")
        Appearance109.ForceApplyResources = "FontData|"
        Me.grdOrdAmount.DisplayLayout.Override.RowAppearance = Appearance109
        Appearance110.BackColor = System.Drawing.SystemColors.ControlLight
        resources.ApplyResources(Appearance110.FontData, "Appearance110.FontData")
        resources.ApplyResources(Appearance110, "Appearance110")
        Appearance110.ForceApplyResources = "FontData|"
        Me.grdOrdAmount.DisplayLayout.Override.TemplateAddRowAppearance = Appearance110
        resources.ApplyResources(Me.grdOrdAmount, "grdOrdAmount")
        Me.grdOrdAmount.Name = "grdOrdAmount"
        '
        'dsTranAmount
        '
        UltraDataColumn30.DataType = GetType(System.Guid)
        UltraDataColumn33.DataType = GetType(Integer)
        UltraDataColumn34.DataType = GetType(Boolean)
        UltraDataColumn37.DataType = GetType(Date)
        UltraDataColumn38.DataType = GetType(Integer)
        Me.dsTranAmount.Band.Columns.AddRange(New Object() {UltraDataColumn30, UltraDataColumn31, UltraDataColumn32, UltraDataColumn33, UltraDataColumn34, UltraDataColumn35, UltraDataColumn36, UltraDataColumn37, UltraDataColumn38})
        Me.dsTranAmount.Band.Key = "ord010"
        '
        'UltraPanel4
        '
        Appearance111.BackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(255, Byte), Integer))
        resources.ApplyResources(Appearance111.FontData, "Appearance111.FontData")
        resources.ApplyResources(Appearance111, "Appearance111")
        Appearance111.ForceApplyResources = "FontData|"
        Me.UltraPanel4.Appearance = Appearance111
        '
        'UltraPanel4.ClientArea
        '
        Me.UltraPanel4.ClientArea.Controls.Add(Me.Panel1)
        resources.ApplyResources(Me.UltraPanel4, "UltraPanel4")
        Me.UltraPanel4.Name = "UltraPanel4"
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.lblOrdAmountCount)
        Me.Panel1.Controls.Add(Me.btnFindBOrdAmount)
        Me.Panel1.Controls.Add(Me.UltraLabel5)
        Me.Panel1.Controls.Add(Me.txtAmountEnd)
        Me.Panel1.Controls.Add(Me.txtAmountStart)
        Me.Panel1.Controls.Add(Me.UltraLabel20)
        Me.Panel1.Controls.Add(Me.cbxTranMonth)
        Me.Panel1.Controls.Add(Me.cbxTranQuarter)
        Me.Panel1.Controls.Add(Me.UltraLabel12)
        Me.Panel1.Controls.Add(Me.txtTranYear)
        Me.Panel1.Controls.Add(Me.UltraLabel11)
        Me.Panel1.Controls.Add(Me.cbxTranSearchType)
        Me.Panel1.Controls.Add(Me.UltraLabel4)
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Name = "Panel1"
        '
        'lblOrdAmountCount
        '
        resources.ApplyResources(Appearance112, "Appearance112")
        resources.ApplyResources(Appearance112.FontData, "Appearance112.FontData")
        Appearance112.ForceApplyResources = "FontData|"
        Me.lblOrdAmountCount.Appearance = Appearance112
        resources.ApplyResources(Me.lblOrdAmountCount, "lblOrdAmountCount")
        Me.lblOrdAmountCount.Name = "lblOrdAmountCount"
        '
        'btnFindBOrdAmount
        '
        Appearance113.Image = "Refresh.png"
        resources.ApplyResources(Appearance113.FontData, "Appearance113.FontData")
        resources.ApplyResources(Appearance113, "Appearance113")
        Appearance113.ForceApplyResources = "FontData|"
        Me.btnFindBOrdAmount.Appearance = Appearance113
        Me.btnFindBOrdAmount.ButtonStyle = Infragistics.Win.UIElementButtonStyle.ButtonSoft
        resources.ApplyResources(Me.btnFindBOrdAmount, "btnFindBOrdAmount")
        Me.btnFindBOrdAmount.ImageList = Me.ImageList1
        Me.btnFindBOrdAmount.Name = "btnFindBOrdAmount"
        '
        'UltraLabel5
        '
        resources.ApplyResources(Appearance114, "Appearance114")
        resources.ApplyResources(Appearance114.FontData, "Appearance114.FontData")
        Appearance114.ForceApplyResources = "FontData|"
        Me.UltraLabel5.Appearance = Appearance114
        resources.ApplyResources(Me.UltraLabel5, "UltraLabel5")
        Me.UltraLabel5.Name = "UltraLabel5"
        '
        'txtAmountEnd
        '
        resources.ApplyResources(Appearance115, "Appearance115")
        resources.ApplyResources(Appearance115.FontData, "Appearance115.FontData")
        Appearance115.ForceApplyResources = "FontData|"
        Me.txtAmountEnd.Appearance = Appearance115
        resources.ApplyResources(Me.txtAmountEnd, "txtAmountEnd")
        Me.txtAmountEnd.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtAmountEnd.Name = "txtAmountEnd"
        '
        'txtAmountStart
        '
        resources.ApplyResources(Appearance116, "Appearance116")
        resources.ApplyResources(Appearance116.FontData, "Appearance116.FontData")
        Appearance116.ForceApplyResources = "FontData|"
        Me.txtAmountStart.Appearance = Appearance116
        resources.ApplyResources(Me.txtAmountStart, "txtAmountStart")
        Me.txtAmountStart.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtAmountStart.Name = "txtAmountStart"
        '
        'UltraLabel20
        '
        resources.ApplyResources(Appearance117, "Appearance117")
        resources.ApplyResources(Appearance117.FontData, "Appearance117.FontData")
        Appearance117.ForceApplyResources = "FontData|"
        Me.UltraLabel20.Appearance = Appearance117
        resources.ApplyResources(Me.UltraLabel20, "UltraLabel20")
        Me.UltraLabel20.Name = "UltraLabel20"
        '
        'cbxTranMonth
        '
        resources.ApplyResources(Me.cbxTranMonth, "cbxTranMonth")
        Me.cbxTranMonth.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        ValueListItem7.DataValue = "1"
        resources.ApplyResources(ValueListItem7, "ValueListItem7")
        ValueListItem7.ForceApplyResources = ""
        ValueListItem8.DataValue = "2"
        resources.ApplyResources(ValueListItem8, "ValueListItem8")
        ValueListItem8.ForceApplyResources = ""
        ValueListItem9.DataValue = "3"
        resources.ApplyResources(ValueListItem9, "ValueListItem9")
        ValueListItem9.ForceApplyResources = ""
        ValueListItem10.DataValue = "4"
        resources.ApplyResources(ValueListItem10, "ValueListItem10")
        ValueListItem10.ForceApplyResources = ""
        ValueListItem11.DataValue = "5"
        resources.ApplyResources(ValueListItem11, "ValueListItem11")
        ValueListItem11.ForceApplyResources = ""
        ValueListItem12.DataValue = "6"
        resources.ApplyResources(ValueListItem12, "ValueListItem12")
        ValueListItem12.ForceApplyResources = ""
        ValueListItem13.DataValue = "7"
        resources.ApplyResources(ValueListItem13, "ValueListItem13")
        ValueListItem13.ForceApplyResources = ""
        ValueListItem14.DataValue = "8"
        resources.ApplyResources(ValueListItem14, "ValueListItem14")
        ValueListItem14.ForceApplyResources = ""
        ValueListItem15.DataValue = "9"
        resources.ApplyResources(ValueListItem15, "ValueListItem15")
        ValueListItem15.ForceApplyResources = ""
        ValueListItem16.DataValue = "10"
        resources.ApplyResources(ValueListItem16, "ValueListItem16")
        ValueListItem16.ForceApplyResources = ""
        ValueListItem17.DataValue = "11"
        resources.ApplyResources(ValueListItem17, "ValueListItem17")
        ValueListItem17.ForceApplyResources = ""
        ValueListItem18.DataValue = "12"
        resources.ApplyResources(ValueListItem18, "ValueListItem18")
        ValueListItem18.ForceApplyResources = ""
        Me.cbxTranMonth.Items.AddRange(New Infragistics.Win.ValueListItem() {ValueListItem7, ValueListItem8, ValueListItem9, ValueListItem10, ValueListItem11, ValueListItem12, ValueListItem13, ValueListItem14, ValueListItem15, ValueListItem16, ValueListItem17, ValueListItem18})
        Me.cbxTranMonth.Name = "cbxTranMonth"
        '
        'cbxTranQuarter
        '
        resources.ApplyResources(Me.cbxTranQuarter, "cbxTranQuarter")
        Me.cbxTranQuarter.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        ValueListItem19.DataValue = "1"
        resources.ApplyResources(ValueListItem19, "ValueListItem19")
        ValueListItem19.ForceApplyResources = ""
        ValueListItem20.DataValue = "2"
        resources.ApplyResources(ValueListItem20, "ValueListItem20")
        ValueListItem20.ForceApplyResources = ""
        ValueListItem21.DataValue = "3"
        resources.ApplyResources(ValueListItem21, "ValueListItem21")
        ValueListItem21.ForceApplyResources = ""
        ValueListItem22.DataValue = "4"
        resources.ApplyResources(ValueListItem22, "ValueListItem22")
        ValueListItem22.ForceApplyResources = ""
        Me.cbxTranQuarter.Items.AddRange(New Infragistics.Win.ValueListItem() {ValueListItem19, ValueListItem20, ValueListItem21, ValueListItem22})
        Me.cbxTranQuarter.Name = "cbxTranQuarter"
        '
        'UltraLabel12
        '
        resources.ApplyResources(Appearance118, "Appearance118")
        resources.ApplyResources(Appearance118.FontData, "Appearance118.FontData")
        Appearance118.ForceApplyResources = "FontData|"
        Me.UltraLabel12.Appearance = Appearance118
        resources.ApplyResources(Me.UltraLabel12, "UltraLabel12")
        Me.UltraLabel12.Name = "UltraLabel12"
        '
        'txtTranYear
        '
        resources.ApplyResources(Appearance119, "Appearance119")
        resources.ApplyResources(Appearance119.FontData, "Appearance119.FontData")
        Appearance119.ForceApplyResources = "FontData|"
        Me.txtTranYear.Appearance = Appearance119
        resources.ApplyResources(Me.txtTranYear, "txtTranYear")
        Me.txtTranYear.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtTranYear.Name = "txtTranYear"
        '
        'UltraLabel11
        '
        resources.ApplyResources(Appearance120, "Appearance120")
        resources.ApplyResources(Appearance120.FontData, "Appearance120.FontData")
        Appearance120.ForceApplyResources = "FontData|"
        Me.UltraLabel11.Appearance = Appearance120
        resources.ApplyResources(Me.UltraLabel11, "UltraLabel11")
        Me.UltraLabel11.Name = "UltraLabel11"
        '
        'cbxTranSearchType
        '
        resources.ApplyResources(Me.cbxTranSearchType, "cbxTranSearchType")
        Me.cbxTranSearchType.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        ValueListItem23.DataValue = "M"
        resources.ApplyResources(ValueListItem23, "ValueListItem23")
        ValueListItem23.ForceApplyResources = ""
        ValueListItem24.DataValue = "Q"
        resources.ApplyResources(ValueListItem24, "ValueListItem24")
        ValueListItem24.ForceApplyResources = ""
        ValueListItem25.DataValue = "Y"
        resources.ApplyResources(ValueListItem25, "ValueListItem25")
        ValueListItem25.ForceApplyResources = ""
        Me.cbxTranSearchType.Items.AddRange(New Infragistics.Win.ValueListItem() {ValueListItem23, ValueListItem24, ValueListItem25})
        Me.cbxTranSearchType.Name = "cbxTranSearchType"
        '
        'UltraLabel4
        '
        resources.ApplyResources(Appearance121, "Appearance121")
        resources.ApplyResources(Appearance121.FontData, "Appearance121.FontData")
        Appearance121.ForceApplyResources = "FontData|"
        Me.UltraLabel4.Appearance = Appearance121
        resources.ApplyResources(Me.UltraLabel4, "UltraLabel4")
        Me.UltraLabel4.Name = "UltraLabel4"
        '
        'UltraTabPageControl5
        '
        Me.UltraTabPageControl5.Controls.Add(Me.grdOrdItem)
        Me.UltraTabPageControl5.Controls.Add(Me.UltraPanel8)
        resources.ApplyResources(Me.UltraTabPageControl5, "UltraTabPageControl5")
        Me.UltraTabPageControl5.Name = "UltraTabPageControl5"
        '
        'grdOrdItem
        '
        Me.grdOrdItem.CalcManager = Me.UltraCalcManager1
        Me.grdOrdItem.DataSource = Me.dsOrdItem
        Appearance122.BackColor = System.Drawing.SystemColors.Window
        Appearance122.BorderColor = System.Drawing.SystemColors.InactiveCaption
        resources.ApplyResources(Appearance122.FontData, "Appearance122.FontData")
        resources.ApplyResources(Appearance122, "Appearance122")
        Appearance122.ForceApplyResources = "FontData|"
        Me.grdOrdItem.DisplayLayout.Appearance = Appearance122
        UltraGridColumn57.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn57.Header.VisiblePosition = 1
        UltraGridColumn57.Hidden = True
        UltraGridColumn57.Width = 58
        UltraGridColumn58.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn58.Header, "UltraGridColumn58.Header")
        UltraGridColumn58.Header.VisiblePosition = 0
        UltraGridColumn58.Width = 115
        UltraGridColumn58.ForceApplyResources = "Header"
        UltraGridColumn59.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn59.Header, "UltraGridColumn59.Header")
        UltraGridColumn59.Header.VisiblePosition = 2
        UltraGridColumn59.Width = 143
        UltraGridColumn59.ForceApplyResources = "Header"
        UltraGridColumn60.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn60.Header, "UltraGridColumn60.Header")
        UltraGridColumn60.Header.VisiblePosition = 3
        UltraGridColumn60.ForceApplyResources = "Header"
        UltraGridColumn61.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn61.Header, "UltraGridColumn61.Header")
        UltraGridColumn61.Header.VisiblePosition = 4
        UltraGridColumn61.Width = 247
        UltraGridColumn61.ForceApplyResources = "Header"
        UltraGridColumn62.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance31, "Appearance31")
        Appearance31.ForceApplyResources = ""
        UltraGridColumn62.CellAppearance = Appearance31
        resources.ApplyResources(UltraGridColumn62, "UltraGridColumn62")
        resources.ApplyResources(Appearance32, "Appearance32")
        Appearance32.ForceApplyResources = ""
        UltraGridColumn62.Header.Appearance = Appearance32
        resources.ApplyResources(UltraGridColumn62.Header, "UltraGridColumn62.Header")
        UltraGridColumn62.Header.VisiblePosition = 5
        UltraGridColumn62.ForceApplyResources = "|Header"
        UltraGridColumn63.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance33, "Appearance33")
        Appearance33.ForceApplyResources = ""
        UltraGridColumn63.CellAppearance = Appearance33
        resources.ApplyResources(UltraGridColumn63, "UltraGridColumn63")
        resources.ApplyResources(Appearance34, "Appearance34")
        Appearance34.ForceApplyResources = ""
        UltraGridColumn63.Header.Appearance = Appearance34
        resources.ApplyResources(UltraGridColumn63.Header, "UltraGridColumn63.Header")
        UltraGridColumn63.Header.VisiblePosition = 8
        UltraGridColumn63.ForceApplyResources = "|Header"
        UltraGridColumn64.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn64.Header.VisiblePosition = 6
        UltraGridColumn64.Hidden = True
        UltraGridColumn65.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance53, "Appearance53")
        Appearance53.ForceApplyResources = ""
        UltraGridColumn65.CellAppearance = Appearance53
        resources.ApplyResources(UltraGridColumn65, "UltraGridColumn65")
        resources.ApplyResources(Appearance71, "Appearance71")
        Appearance71.ForceApplyResources = ""
        UltraGridColumn65.Header.Appearance = Appearance71
        resources.ApplyResources(UltraGridColumn65.Header, "UltraGridColumn65.Header")
        UltraGridColumn65.Header.VisiblePosition = 7
        UltraGridColumn65.ForceApplyResources = "|Header"
        UltraGridColumn66.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        UltraGridColumn66.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance72, "Appearance72")
        Appearance72.ForceApplyResources = ""
        UltraGridColumn66.CellButtonAppearance = Appearance72
        UltraGridColumn66.Formula = "if( [is_closed] , ""已結案"" , ""變更為已結案"" )"
        resources.ApplyResources(Appearance73, "Appearance73")
        Appearance73.ForceApplyResources = ""
        UltraGridColumn66.Header.Appearance = Appearance73
        resources.ApplyResources(UltraGridColumn66.Header, "UltraGridColumn66.Header")
        UltraGridColumn66.Header.VisiblePosition = 9
        UltraGridColumn66.Hidden = True
        UltraGridColumn66.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.Button
        UltraGridColumn66.ForceApplyResources = "Header"
        UltraGridBand5.Columns.AddRange(New Object() {UltraGridColumn57, UltraGridColumn58, UltraGridColumn59, UltraGridColumn60, UltraGridColumn61, UltraGridColumn62, UltraGridColumn63, UltraGridColumn64, UltraGridColumn65, UltraGridColumn66})
        Me.grdOrdItem.DisplayLayout.BandsSerializer.Add(UltraGridBand5)
        Me.grdOrdItem.DisplayLayout.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Me.grdOrdItem.DisplayLayout.CaptionVisible = Infragistics.Win.DefaultableBoolean.[False]
        Appearance131.BackColor = System.Drawing.SystemColors.ActiveBorder
        Appearance131.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance131.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance131.BorderColor = System.Drawing.SystemColors.Window
        resources.ApplyResources(Appearance131.FontData, "Appearance131.FontData")
        resources.ApplyResources(Appearance131, "Appearance131")
        Appearance131.ForceApplyResources = "FontData|"
        Me.grdOrdItem.DisplayLayout.GroupByBox.Appearance = Appearance131
        Appearance132.ForeColor = System.Drawing.SystemColors.GrayText
        resources.ApplyResources(Appearance132.FontData, "Appearance132.FontData")
        resources.ApplyResources(Appearance132, "Appearance132")
        Appearance132.ForceApplyResources = "FontData|"
        Me.grdOrdItem.DisplayLayout.GroupByBox.BandLabelAppearance = Appearance132
        Me.grdOrdItem.DisplayLayout.GroupByBox.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Appearance133.BackColor = System.Drawing.SystemColors.ControlLightLight
        Appearance133.BackColor2 = System.Drawing.SystemColors.Control
        Appearance133.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance133.ForeColor = System.Drawing.SystemColors.GrayText
        resources.ApplyResources(Appearance133.FontData, "Appearance133.FontData")
        resources.ApplyResources(Appearance133, "Appearance133")
        Appearance133.ForceApplyResources = "FontData|"
        Me.grdOrdItem.DisplayLayout.GroupByBox.PromptAppearance = Appearance133
        Appearance134.BackColor = System.Drawing.SystemColors.Window
        Appearance134.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Appearance134.FontData, "Appearance134.FontData")
        resources.ApplyResources(Appearance134, "Appearance134")
        Appearance134.ForceApplyResources = "FontData|"
        Me.grdOrdItem.DisplayLayout.Override.ActiveCellAppearance = Appearance134
        Appearance137.BackColor = System.Drawing.SystemColors.Highlight
        Appearance137.ForeColor = System.Drawing.SystemColors.HighlightText
        resources.ApplyResources(Appearance137.FontData, "Appearance137.FontData")
        resources.ApplyResources(Appearance137, "Appearance137")
        Appearance137.ForceApplyResources = "FontData|"
        Me.grdOrdItem.DisplayLayout.Override.ActiveRowAppearance = Appearance137
        Me.grdOrdItem.DisplayLayout.Override.BorderStyleCell = Infragistics.Win.UIElementBorderStyle.Dotted
        Me.grdOrdItem.DisplayLayout.Override.BorderStyleRow = Infragistics.Win.UIElementBorderStyle.Dotted
        Appearance138.BackColor = System.Drawing.SystemColors.Window
        resources.ApplyResources(Appearance138.FontData, "Appearance138.FontData")
        resources.ApplyResources(Appearance138, "Appearance138")
        Appearance138.ForceApplyResources = "FontData|"
        Me.grdOrdItem.DisplayLayout.Override.CardAreaAppearance = Appearance138
        Appearance139.BorderColor = System.Drawing.Color.Silver
        Appearance139.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter
        resources.ApplyResources(Appearance139.FontData, "Appearance139.FontData")
        resources.ApplyResources(Appearance139, "Appearance139")
        Appearance139.ForceApplyResources = "FontData|"
        Me.grdOrdItem.DisplayLayout.Override.CellAppearance = Appearance139
        Me.grdOrdItem.DisplayLayout.Override.CellPadding = 0
        Appearance140.BackColor = System.Drawing.SystemColors.Control
        Appearance140.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance140.BackGradientAlignment = Infragistics.Win.GradientAlignment.Element
        Appearance140.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance140.BorderColor = System.Drawing.SystemColors.Window
        resources.ApplyResources(Appearance140.FontData, "Appearance140.FontData")
        resources.ApplyResources(Appearance140, "Appearance140")
        Appearance140.ForceApplyResources = "FontData|"
        Me.grdOrdItem.DisplayLayout.Override.GroupByRowAppearance = Appearance140
        resources.ApplyResources(Appearance141, "Appearance141")
        resources.ApplyResources(Appearance141.FontData, "Appearance141.FontData")
        Appearance141.ForceApplyResources = "FontData|"
        Me.grdOrdItem.DisplayLayout.Override.HeaderAppearance = Appearance141
        Me.grdOrdItem.DisplayLayout.Override.HeaderStyle = Infragistics.Win.HeaderStyle.WindowsXPCommand
        Appearance142.BackColor = System.Drawing.SystemColors.Window
        Appearance142.BorderColor = System.Drawing.Color.Silver
        resources.ApplyResources(Appearance142.FontData, "Appearance142.FontData")
        resources.ApplyResources(Appearance142, "Appearance142")
        Appearance142.ForceApplyResources = "FontData|"
        Me.grdOrdItem.DisplayLayout.Override.RowAppearance = Appearance142
        Appearance143.BackColor = System.Drawing.SystemColors.ControlLight
        resources.ApplyResources(Appearance143.FontData, "Appearance143.FontData")
        resources.ApplyResources(Appearance143, "Appearance143")
        Appearance143.ForceApplyResources = "FontData|"
        Me.grdOrdItem.DisplayLayout.Override.TemplateAddRowAppearance = Appearance143
        resources.ApplyResources(Me.grdOrdItem, "grdOrdItem")
        Me.grdOrdItem.Name = "grdOrdItem"
        '
        'dsOrdItem
        '
        UltraDataColumn44.DataType = GetType(Integer)
        UltraDataColumn45.DataType = GetType(Integer)
        UltraDataColumn46.DataType = GetType(Integer)
        UltraDataColumn47.DataType = GetType(Integer)
        Me.dsOrdItem.Band.Columns.AddRange(New Object() {UltraDataColumn39, UltraDataColumn40, UltraDataColumn41, UltraDataColumn42, UltraDataColumn43, UltraDataColumn44, UltraDataColumn45, UltraDataColumn46, UltraDataColumn47})
        Me.dsOrdItem.Band.Key = "ord010"
        '
        'UltraPanel8
        '
        Appearance144.BackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(255, Byte), Integer))
        resources.ApplyResources(Appearance144.FontData, "Appearance144.FontData")
        resources.ApplyResources(Appearance144, "Appearance144")
        Appearance144.ForceApplyResources = "FontData|"
        Me.UltraPanel8.Appearance = Appearance144
        '
        'UltraPanel8.ClientArea
        '
        Me.UltraPanel8.ClientArea.Controls.Add(Me.lblProdCount)
        Me.UltraPanel8.ClientArea.Controls.Add(Me.UltraButton5)
        Me.UltraPanel8.ClientArea.Controls.Add(Me.btnSupCategory)
        Me.UltraPanel8.ClientArea.Controls.Add(Me.txtOrdItem)
        Me.UltraPanel8.ClientArea.Controls.Add(Me.UltraLabel3)
        Me.UltraPanel8.ClientArea.Controls.Add(Me.cbxItemType)
        Me.UltraPanel8.ClientArea.Controls.Add(Me.UltraLabel2)
        resources.ApplyResources(Me.UltraPanel8, "UltraPanel8")
        Me.UltraPanel8.Name = "UltraPanel8"
        '
        'lblProdCount
        '
        resources.ApplyResources(Appearance149, "Appearance149")
        resources.ApplyResources(Appearance149.FontData, "Appearance149.FontData")
        Appearance149.ForceApplyResources = "FontData|"
        Me.lblProdCount.Appearance = Appearance149
        resources.ApplyResources(Me.lblProdCount, "lblProdCount")
        Me.lblProdCount.Name = "lblProdCount"
        '
        'UltraButton5
        '
        Appearance150.Image = "Refresh.png"
        resources.ApplyResources(Appearance150.FontData, "Appearance150.FontData")
        resources.ApplyResources(Appearance150, "Appearance150")
        Appearance150.ForceApplyResources = "FontData|"
        Me.UltraButton5.Appearance = Appearance150
        Me.UltraButton5.ButtonStyle = Infragistics.Win.UIElementButtonStyle.ButtonSoft
        resources.ApplyResources(Me.UltraButton5, "UltraButton5")
        Me.UltraButton5.ImageList = Me.ImageList1
        Me.UltraButton5.Name = "UltraButton5"
        '
        'btnSupCategory
        '
        Appearance151.Image = CType(resources.GetObject("Appearance151.Image"), Object)
        resources.ApplyResources(Appearance151.FontData, "Appearance151.FontData")
        resources.ApplyResources(Appearance151, "Appearance151")
        Appearance151.ForceApplyResources = "FontData|"
        Me.btnSupCategory.Appearance = Appearance151
        resources.ApplyResources(Me.btnSupCategory, "btnSupCategory")
        Me.btnSupCategory.Name = "btnSupCategory"
        '
        'txtOrdItem
        '
        resources.ApplyResources(Me.txtOrdItem, "txtOrdItem")
        Me.txtOrdItem.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtOrdItem.Name = "txtOrdItem"
        Me.txtOrdItem.ReadOnly = True
        '
        'UltraLabel3
        '
        resources.ApplyResources(Appearance152, "Appearance152")
        resources.ApplyResources(Appearance152.FontData, "Appearance152.FontData")
        Appearance152.ForceApplyResources = "FontData|"
        Me.UltraLabel3.Appearance = Appearance152
        resources.ApplyResources(Me.UltraLabel3, "UltraLabel3")
        Me.UltraLabel3.Name = "UltraLabel3"
        '
        'cbxItemType
        '
        resources.ApplyResources(Me.cbxItemType, "cbxItemType")
        Me.cbxItemType.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        ValueListItem26.DataValue = "P"
        resources.ApplyResources(ValueListItem26, "ValueListItem26")
        ValueListItem26.ForceApplyResources = ""
        ValueListItem27.DataValue = "B"
        resources.ApplyResources(ValueListItem27, "ValueListItem27")
        ValueListItem27.ForceApplyResources = ""
        Me.cbxItemType.Items.AddRange(New Infragistics.Win.ValueListItem() {ValueListItem26, ValueListItem27})
        Me.cbxItemType.Name = "cbxItemType"
        '
        'UltraLabel2
        '
        resources.ApplyResources(Appearance153, "Appearance153")
        resources.ApplyResources(Appearance153.FontData, "Appearance153.FontData")
        Appearance153.ForceApplyResources = "FontData|"
        Me.UltraLabel2.Appearance = Appearance153
        resources.ApplyResources(Me.UltraLabel2, "UltraLabel2")
        Me.UltraLabel2.Name = "UltraLabel2"
        '
        'UltraTabPageControl7
        '
        Me.UltraTabPageControl7.Controls.Add(Me.grdNewCust)
        Me.UltraTabPageControl7.Controls.Add(Me.UltraPanel9)
        resources.ApplyResources(Me.UltraTabPageControl7, "UltraTabPageControl7")
        Me.UltraTabPageControl7.Name = "UltraTabPageControl7"
        '
        'grdNewCust
        '
        Me.grdNewCust.CalcManager = Me.UltraCalcManager1
        Me.grdNewCust.DataSource = Me.dsNewCust
        UltraGridColumn67.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance74, "Appearance74")
        Appearance74.ForceApplyResources = ""
        UltraGridColumn67.CellAppearance = Appearance74
        resources.ApplyResources(Appearance75, "Appearance75")
        Appearance75.ForceApplyResources = ""
        UltraGridColumn67.Header.Appearance = Appearance75
        resources.ApplyResources(UltraGridColumn67.Header, "UltraGridColumn67.Header")
        UltraGridColumn67.Header.VisiblePosition = 0
        UltraGridColumn67.Width = 142
        UltraGridColumn67.ForceApplyResources = "Header"
        UltraGridColumn68.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance76, "Appearance76")
        Appearance76.ForceApplyResources = ""
        UltraGridColumn68.CellAppearance = Appearance76
        resources.ApplyResources(UltraGridColumn68, "UltraGridColumn68")
        resources.ApplyResources(Appearance95, "Appearance95")
        Appearance95.ForceApplyResources = ""
        UltraGridColumn68.Header.Appearance = Appearance95
        resources.ApplyResources(UltraGridColumn68.Header, "UltraGridColumn68.Header")
        UltraGridColumn68.Header.VisiblePosition = 1
        UltraGridColumn68.Width = 224
        UltraGridColumn68.ForceApplyResources = "|Header"
        UltraGridColumn69.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance96, "Appearance96")
        Appearance96.ForceApplyResources = ""
        UltraGridColumn69.CellAppearance = Appearance96
        resources.ApplyResources(Appearance97, "Appearance97")
        Appearance97.ForceApplyResources = ""
        UltraGridColumn69.Header.Appearance = Appearance97
        resources.ApplyResources(UltraGridColumn69.Header, "UltraGridColumn69.Header")
        UltraGridColumn69.Header.VisiblePosition = 3
        UltraGridColumn69.Width = 110
        UltraGridColumn69.ForceApplyResources = "Header"
        UltraGridColumn70.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance98, "Appearance98")
        Appearance98.ForceApplyResources = ""
        UltraGridColumn70.CellAppearance = Appearance98
        resources.ApplyResources(UltraGridColumn70, "UltraGridColumn70")
        resources.ApplyResources(Appearance99, "Appearance99")
        Appearance99.ForceApplyResources = ""
        UltraGridColumn70.Header.Appearance = Appearance99
        resources.ApplyResources(UltraGridColumn70.Header, "UltraGridColumn70.Header")
        UltraGridColumn70.Header.VisiblePosition = 2
        UltraGridColumn70.Width = 111
        UltraGridColumn70.ForceApplyResources = "|Header"
        UltraGridColumn71.Header.VisiblePosition = 4
        UltraGridBand6.Columns.AddRange(New Object() {UltraGridColumn67, UltraGridColumn68, UltraGridColumn69, UltraGridColumn70, UltraGridColumn71})
        UltraGridBand6.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        UltraGridBand6.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[True]
        UltraGridBand6.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
        UltraGridColumn72.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance123, "Appearance123")
        Appearance123.ForceApplyResources = ""
        UltraGridColumn72.Header.Appearance = Appearance123
        resources.ApplyResources(UltraGridColumn72.Header, "UltraGridColumn72.Header")
        UltraGridColumn72.Header.VisiblePosition = 0
        UltraGridColumn72.Width = 101
        UltraGridColumn72.ForceApplyResources = "Header"
        UltraGridColumn73.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance124, "Appearance124")
        Appearance124.ForceApplyResources = ""
        UltraGridColumn73.Header.Appearance = Appearance124
        resources.ApplyResources(UltraGridColumn73.Header, "UltraGridColumn73.Header")
        UltraGridColumn73.Header.VisiblePosition = 1
        UltraGridColumn73.Width = 114
        UltraGridColumn73.ForceApplyResources = "Header"
        UltraGridColumn74.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance125, "Appearance125")
        Appearance125.ForceApplyResources = ""
        UltraGridColumn74.Header.Appearance = Appearance125
        resources.ApplyResources(UltraGridColumn74.Header, "UltraGridColumn74.Header")
        UltraGridColumn74.Header.VisiblePosition = 4
        UltraGridColumn74.Width = 137
        UltraGridColumn74.ForceApplyResources = "Header"
        UltraGridColumn75.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance126, "Appearance126")
        Appearance126.ForceApplyResources = ""
        UltraGridColumn75.Header.Appearance = Appearance126
        resources.ApplyResources(UltraGridColumn75.Header, "UltraGridColumn75.Header")
        UltraGridColumn75.Header.VisiblePosition = 2
        UltraGridColumn75.ForceApplyResources = "Header"
        UltraGridColumn76.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance127, "Appearance127")
        Appearance127.ForceApplyResources = ""
        UltraGridColumn76.CellAppearance = Appearance127
        resources.ApplyResources(UltraGridColumn76, "UltraGridColumn76")
        resources.ApplyResources(Appearance128, "Appearance128")
        Appearance128.ForceApplyResources = ""
        UltraGridColumn76.Header.Appearance = Appearance128
        resources.ApplyResources(UltraGridColumn76.Header, "UltraGridColumn76.Header")
        UltraGridColumn76.Header.VisiblePosition = 3
        UltraGridColumn76.Width = 114
        UltraGridColumn76.ForceApplyResources = "|Header"
        UltraGridColumn77.Header.VisiblePosition = 5
        UltraGridBand7.Columns.AddRange(New Object() {UltraGridColumn72, UltraGridColumn73, UltraGridColumn74, UltraGridColumn75, UltraGridColumn76, UltraGridColumn77})
        UltraGridBand7.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        UltraGridBand7.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        UltraGridBand7.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[True]
        UltraGridBand7.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
        UltraGridColumn78.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn78.Header.VisiblePosition = 0
        UltraGridColumn78.Hidden = True
        UltraGridColumn79.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance129, "Appearance129")
        Appearance129.ForceApplyResources = ""
        UltraGridColumn79.Header.Appearance = Appearance129
        resources.ApplyResources(UltraGridColumn79.Header, "UltraGridColumn79.Header")
        UltraGridColumn79.Header.VisiblePosition = 1
        UltraGridColumn79.Width = 104
        UltraGridColumn79.ForceApplyResources = "Header"
        UltraGridColumn80.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance130, "Appearance130")
        Appearance130.ForceApplyResources = ""
        UltraGridColumn80.Header.Appearance = Appearance130
        resources.ApplyResources(UltraGridColumn80.Header, "UltraGridColumn80.Header")
        UltraGridColumn80.Header.VisiblePosition = 2
        UltraGridColumn80.Width = 224
        UltraGridColumn80.ForceApplyResources = "Header"
        UltraGridColumn81.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance135, "Appearance135")
        Appearance135.ForceApplyResources = ""
        UltraGridColumn81.CellAppearance = Appearance135
        resources.ApplyResources(UltraGridColumn81, "UltraGridColumn81")
        resources.ApplyResources(Appearance136, "Appearance136")
        Appearance136.ForceApplyResources = ""
        UltraGridColumn81.Header.Appearance = Appearance136
        resources.ApplyResources(UltraGridColumn81.Header, "UltraGridColumn81.Header")
        UltraGridColumn81.Header.VisiblePosition = 3
        UltraGridColumn81.Width = 111
        UltraGridColumn81.ForceApplyResources = "|Header"
        UltraGridColumn82.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance145, "Appearance145")
        Appearance145.ForceApplyResources = ""
        UltraGridColumn82.CellAppearance = Appearance145
        resources.ApplyResources(UltraGridColumn82, "UltraGridColumn82")
        resources.ApplyResources(Appearance146, "Appearance146")
        Appearance146.ForceApplyResources = ""
        UltraGridColumn82.Header.Appearance = Appearance146
        resources.ApplyResources(UltraGridColumn82.Header, "UltraGridColumn82.Header")
        UltraGridColumn82.Header.VisiblePosition = 4
        UltraGridColumn82.Width = 110
        UltraGridColumn82.ForceApplyResources = "|Header"
        UltraGridColumn83.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance147, "Appearance147")
        Appearance147.ForceApplyResources = ""
        UltraGridColumn83.CellAppearance = Appearance147
        resources.ApplyResources(UltraGridColumn83, "UltraGridColumn83")
        resources.ApplyResources(Appearance148, "Appearance148")
        Appearance148.ForceApplyResources = ""
        UltraGridColumn83.Header.Appearance = Appearance148
        resources.ApplyResources(UltraGridColumn83.Header, "UltraGridColumn83.Header")
        UltraGridColumn83.Header.VisiblePosition = 5
        UltraGridColumn83.Width = 85
        UltraGridColumn83.ForceApplyResources = "|Header"
        UltraGridColumn84.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance154, "Appearance154")
        Appearance154.ForceApplyResources = ""
        UltraGridColumn84.CellAppearance = Appearance154
        UltraGridColumn84.DataType = GetType(Integer)
        resources.ApplyResources(UltraGridColumn84, "UltraGridColumn84")
        UltraGridColumn84.Formula = "[sale_price] - [discount]"
        resources.ApplyResources(Appearance164, "Appearance164")
        Appearance164.ForceApplyResources = ""
        UltraGridColumn84.Header.Appearance = Appearance164
        resources.ApplyResources(UltraGridColumn84.Header, "UltraGridColumn84.Header")
        UltraGridColumn84.Header.VisiblePosition = 6
        UltraGridColumn84.Width = 91
        UltraGridColumn84.ForceApplyResources = "|Header"
        UltraGridBand8.Columns.AddRange(New Object() {UltraGridColumn78, UltraGridColumn79, UltraGridColumn80, UltraGridColumn81, UltraGridColumn82, UltraGridColumn83, UltraGridColumn84})
        UltraGridBand8.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        UltraGridBand8.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[True]
        UltraGridBand8.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
        Me.grdNewCust.DisplayLayout.BandsSerializer.Add(UltraGridBand6)
        Me.grdNewCust.DisplayLayout.BandsSerializer.Add(UltraGridBand7)
        Me.grdNewCust.DisplayLayout.BandsSerializer.Add(UltraGridBand8)
        resources.ApplyResources(Me.grdNewCust, "grdNewCust")
        Me.grdNewCust.Name = "grdNewCust"
        '
        'dsNewCust
        '
        UltraDataColumn51.DataType = GetType(Integer)
        UltraDataColumn52.DataType = GetType(Integer)
        UltraDataColumn53.DataType = GetType(Integer)
        UltraDataBand2.Columns.AddRange(New Object() {UltraDataColumn48, UltraDataColumn49, UltraDataColumn50, UltraDataColumn51, UltraDataColumn52, UltraDataColumn53})
        UltraDataBand1.ChildBands.AddRange(New Object() {UltraDataBand2})
        UltraDataColumn56.DataType = GetType(Date)
        UltraDataColumn58.DataType = GetType(Integer)
        UltraDataBand1.Columns.AddRange(New Object() {UltraDataColumn54, UltraDataColumn55, UltraDataColumn56, UltraDataColumn57, UltraDataColumn58})
        Me.dsNewCust.Band.ChildBands.AddRange(New Object() {UltraDataBand1})
        UltraDataColumn59.DataType = GetType(Integer)
        UltraDataColumn60.DataType = GetType(Double)
        UltraDataColumn61.DataType = GetType(Double)
        UltraDataColumn62.DataType = GetType(Integer)
        Me.dsNewCust.Band.Columns.AddRange(New Object() {UltraDataColumn59, UltraDataColumn60, UltraDataColumn61, UltraDataColumn62})
        Me.dsNewCust.Band.Key = "cust_info"
        '
        'UltraPanel9
        '
        Appearance155.BackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(255, Byte), Integer))
        resources.ApplyResources(Appearance155.FontData, "Appearance155.FontData")
        resources.ApplyResources(Appearance155, "Appearance155")
        Appearance155.ForceApplyResources = "FontData|"
        Me.UltraPanel9.Appearance = Appearance155
        '
        'UltraPanel9.ClientArea
        '
        Me.UltraPanel9.ClientArea.Controls.Add(Me.Panel3)
        resources.ApplyResources(Me.UltraPanel9, "UltraPanel9")
        Me.UltraPanel9.Name = "UltraPanel9"
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.UltraLabel21)
        Me.Panel3.Controls.Add(Me.btnNewCustFind)
        Me.Panel3.Controls.Add(Me.cbxNewCustUntran)
        Me.Panel3.Controls.Add(Me.Panel4)
        Me.Panel3.Controls.Add(Me.cbxMonth_newcust)
        Me.Panel3.Controls.Add(Me.cbxQuarter_newcust)
        Me.Panel3.Controls.Add(Me.UltraLabel24)
        Me.Panel3.Controls.Add(Me.txtYear_newcust)
        Me.Panel3.Controls.Add(Me.UltraLabel25)
        Me.Panel3.Controls.Add(Me.cbxFindType)
        Me.Panel3.Controls.Add(Me.UltraLabel7)
        resources.ApplyResources(Me.Panel3, "Panel3")
        Me.Panel3.Name = "Panel3"
        '
        'UltraLabel21
        '
        resources.ApplyResources(Appearance156, "Appearance156")
        resources.ApplyResources(Appearance156.FontData, "Appearance156.FontData")
        Appearance156.ForceApplyResources = "FontData|"
        Me.UltraLabel21.Appearance = Appearance156
        resources.ApplyResources(Me.UltraLabel21, "UltraLabel21")
        Me.UltraLabel21.Name = "UltraLabel21"
        '
        'btnNewCustFind
        '
        Appearance157.Image = "Refresh.png"
        resources.ApplyResources(Appearance157.FontData, "Appearance157.FontData")
        resources.ApplyResources(Appearance157, "Appearance157")
        Appearance157.ForceApplyResources = "FontData|"
        Me.btnNewCustFind.Appearance = Appearance157
        Me.btnNewCustFind.ButtonStyle = Infragistics.Win.UIElementButtonStyle.ButtonSoft
        resources.ApplyResources(Me.btnNewCustFind, "btnNewCustFind")
        Me.btnNewCustFind.ImageList = Me.ImageList1
        Me.btnNewCustFind.Name = "btnNewCustFind"
        '
        'cbxNewCustUntran
        '
        resources.ApplyResources(Appearance68.FontData, "Appearance68.FontData")
        resources.ApplyResources(Appearance68, "Appearance68")
        Appearance68.ForceApplyResources = "FontData|"
        Me.cbxNewCustUntran.Appearance = Appearance68
        Me.cbxNewCustUntran.ButtonStyle = Infragistics.Win.UIElementButtonStyle.ButtonSoft
        resources.ApplyResources(Me.cbxNewCustUntran, "cbxNewCustUntran")
        Me.cbxNewCustUntran.Name = "cbxNewCustUntran"
        '
        'Panel4
        '
        resources.ApplyResources(Me.Panel4, "Panel4")
        Me.Panel4.Name = "Panel4"
        '
        'cbxMonth_newcust
        '
        resources.ApplyResources(Me.cbxMonth_newcust, "cbxMonth_newcust")
        Me.cbxMonth_newcust.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        ValueListItem28.DataValue = "1"
        resources.ApplyResources(ValueListItem28, "ValueListItem28")
        ValueListItem28.ForceApplyResources = ""
        ValueListItem29.DataValue = "2"
        resources.ApplyResources(ValueListItem29, "ValueListItem29")
        ValueListItem29.ForceApplyResources = ""
        ValueListItem30.DataValue = "3"
        resources.ApplyResources(ValueListItem30, "ValueListItem30")
        ValueListItem30.ForceApplyResources = ""
        ValueListItem31.DataValue = "4"
        resources.ApplyResources(ValueListItem31, "ValueListItem31")
        ValueListItem31.ForceApplyResources = ""
        ValueListItem32.DataValue = "5"
        resources.ApplyResources(ValueListItem32, "ValueListItem32")
        ValueListItem32.ForceApplyResources = ""
        ValueListItem33.DataValue = "6"
        resources.ApplyResources(ValueListItem33, "ValueListItem33")
        ValueListItem33.ForceApplyResources = ""
        ValueListItem34.DataValue = "7"
        resources.ApplyResources(ValueListItem34, "ValueListItem34")
        ValueListItem34.ForceApplyResources = ""
        ValueListItem35.DataValue = "8"
        resources.ApplyResources(ValueListItem35, "ValueListItem35")
        ValueListItem35.ForceApplyResources = ""
        ValueListItem36.DataValue = "9"
        resources.ApplyResources(ValueListItem36, "ValueListItem36")
        ValueListItem36.ForceApplyResources = ""
        ValueListItem37.DataValue = "10"
        resources.ApplyResources(ValueListItem37, "ValueListItem37")
        ValueListItem37.ForceApplyResources = ""
        ValueListItem38.DataValue = "11"
        resources.ApplyResources(ValueListItem38, "ValueListItem38")
        ValueListItem38.ForceApplyResources = ""
        ValueListItem39.DataValue = "12"
        resources.ApplyResources(ValueListItem39, "ValueListItem39")
        ValueListItem39.ForceApplyResources = ""
        Me.cbxMonth_newcust.Items.AddRange(New Infragistics.Win.ValueListItem() {ValueListItem28, ValueListItem29, ValueListItem30, ValueListItem31, ValueListItem32, ValueListItem33, ValueListItem34, ValueListItem35, ValueListItem36, ValueListItem37, ValueListItem38, ValueListItem39})
        Me.cbxMonth_newcust.Name = "cbxMonth_newcust"
        '
        'cbxQuarter_newcust
        '
        resources.ApplyResources(Me.cbxQuarter_newcust, "cbxQuarter_newcust")
        Me.cbxQuarter_newcust.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        ValueListItem40.DataValue = "1"
        resources.ApplyResources(ValueListItem40, "ValueListItem40")
        ValueListItem40.ForceApplyResources = ""
        ValueListItem41.DataValue = "2"
        resources.ApplyResources(ValueListItem41, "ValueListItem41")
        ValueListItem41.ForceApplyResources = ""
        ValueListItem42.DataValue = "3"
        resources.ApplyResources(ValueListItem42, "ValueListItem42")
        ValueListItem42.ForceApplyResources = ""
        ValueListItem43.DataValue = "4"
        resources.ApplyResources(ValueListItem43, "ValueListItem43")
        ValueListItem43.ForceApplyResources = ""
        Me.cbxQuarter_newcust.Items.AddRange(New Infragistics.Win.ValueListItem() {ValueListItem40, ValueListItem41, ValueListItem42, ValueListItem43})
        Me.cbxQuarter_newcust.Name = "cbxQuarter_newcust"
        '
        'UltraLabel24
        '
        resources.ApplyResources(Appearance158, "Appearance158")
        resources.ApplyResources(Appearance158.FontData, "Appearance158.FontData")
        Appearance158.ForceApplyResources = "FontData|"
        Me.UltraLabel24.Appearance = Appearance158
        resources.ApplyResources(Me.UltraLabel24, "UltraLabel24")
        Me.UltraLabel24.Name = "UltraLabel24"
        '
        'txtYear_newcust
        '
        resources.ApplyResources(Appearance159, "Appearance159")
        resources.ApplyResources(Appearance159.FontData, "Appearance159.FontData")
        Appearance159.ForceApplyResources = "FontData|"
        Me.txtYear_newcust.Appearance = Appearance159
        resources.ApplyResources(Me.txtYear_newcust, "txtYear_newcust")
        Me.txtYear_newcust.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtYear_newcust.Name = "txtYear_newcust"
        '
        'UltraLabel25
        '
        resources.ApplyResources(Appearance160, "Appearance160")
        resources.ApplyResources(Appearance160.FontData, "Appearance160.FontData")
        Appearance160.ForceApplyResources = "FontData|"
        Me.UltraLabel25.Appearance = Appearance160
        resources.ApplyResources(Me.UltraLabel25, "UltraLabel25")
        Me.UltraLabel25.Name = "UltraLabel25"
        '
        'cbxFindType
        '
        resources.ApplyResources(Me.cbxFindType, "cbxFindType")
        Me.cbxFindType.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        ValueListItem44.DataValue = "M"
        resources.ApplyResources(ValueListItem44, "ValueListItem44")
        ValueListItem44.ForceApplyResources = ""
        ValueListItem45.DataValue = "Q"
        resources.ApplyResources(ValueListItem45, "ValueListItem45")
        ValueListItem45.ForceApplyResources = ""
        ValueListItem46.DataValue = "Y"
        resources.ApplyResources(ValueListItem46, "ValueListItem46")
        ValueListItem46.ForceApplyResources = ""
        Me.cbxFindType.Items.AddRange(New Infragistics.Win.ValueListItem() {ValueListItem44, ValueListItem45, ValueListItem46})
        Me.cbxFindType.Name = "cbxFindType"
        '
        'UltraLabel7
        '
        resources.ApplyResources(Appearance161, "Appearance161")
        resources.ApplyResources(Appearance161.FontData, "Appearance161.FontData")
        Appearance161.ForceApplyResources = "FontData|"
        Me.UltraLabel7.Appearance = Appearance161
        resources.ApplyResources(Me.UltraLabel7, "UltraLabel7")
        Me.UltraLabel7.Name = "UltraLabel7"
        '
        'dsClassify
        '
        UltraDataColumn63.DataType = GetType(System.Guid)
        UltraDataColumn64.DataType = GetType(System.Guid)
        UltraDataColumn67.DataType = GetType(Integer)
        UltraDataColumn68.DataType = GetType(Integer)
        UltraDataColumn69.DataType = GetType(Integer)
        UltraDataColumn70.DataType = GetType(Integer)
        UltraDataColumn72.DataType = GetType(Date)
        UltraDataBand3.Columns.AddRange(New Object() {UltraDataColumn63, UltraDataColumn64, UltraDataColumn65, UltraDataColumn66, UltraDataColumn67, UltraDataColumn68, UltraDataColumn69, UltraDataColumn70, UltraDataColumn71, UltraDataColumn72, UltraDataColumn73, UltraDataColumn74, UltraDataColumn75, UltraDataColumn76, UltraDataColumn77})
        UltraDataColumn78.DataType = GetType(System.Guid)
        UltraDataColumn79.DataType = GetType(System.Guid)
        UltraDataColumn81.DataType = GetType(Integer)
        UltraDataColumn85.DataType = GetType(Integer)
        UltraDataColumn86.DataType = GetType(Integer)
        UltraDataColumn87.DataType = GetType(Integer)
        UltraDataColumn88.DataType = GetType(Integer)
        UltraDataBand4.Columns.AddRange(New Object() {UltraDataColumn78, UltraDataColumn79, UltraDataColumn80, UltraDataColumn81, UltraDataColumn82, UltraDataColumn83, UltraDataColumn84, UltraDataColumn85, UltraDataColumn86, UltraDataColumn87, UltraDataColumn88})
        UltraDataColumn89.DataType = GetType(System.Guid)
        UltraDataColumn93.DataType = GetType(Integer)
        UltraDataColumn95.DataType = GetType(Date)
        UltraDataBand5.Columns.AddRange(New Object() {UltraDataColumn89, UltraDataColumn90, UltraDataColumn91, UltraDataColumn92, UltraDataColumn93, UltraDataColumn94, UltraDataColumn95, UltraDataColumn96})
        Me.dsClassify.Band.ChildBands.AddRange(New Object() {UltraDataBand3, UltraDataBand4, UltraDataBand5})
        UltraDataColumn97.DataType = GetType(System.Guid)
        UltraDataColumn100.DataType = GetType(Boolean)
        UltraDataColumn101.DataType = GetType(Boolean)
        UltraDataColumn102.DataType = GetType(Integer)
        UltraDataColumn103.DataType = GetType(Boolean)
        UltraDataColumn104.DataType = GetType(Boolean)
        UltraDataColumn107.DataType = GetType(Date)
        UltraDataColumn108.DataType = GetType(Integer)
        Me.dsClassify.Band.Columns.AddRange(New Object() {UltraDataColumn97, UltraDataColumn98, UltraDataColumn99, UltraDataColumn100, UltraDataColumn101, UltraDataColumn102, UltraDataColumn103, UltraDataColumn104, UltraDataColumn105, UltraDataColumn106, UltraDataColumn107, UltraDataColumn108})
        Me.dsClassify.Band.Key = "ord010"
        '
        'FrmAppointmentSearch_Fill_Panel
        '
        '
        'FrmAppointmentSearch_Fill_Panel.ClientArea
        '
        Me.FrmAppointmentSearch_Fill_Panel.ClientArea.Controls.Add(Me.tabCtrl)
        Me.FrmAppointmentSearch_Fill_Panel.ClientArea.Controls.Add(Me.btnClose)
        Me.FrmAppointmentSearch_Fill_Panel.ClientArea.Controls.Add(Me.UltraPanel2)
        Me.FrmAppointmentSearch_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        resources.ApplyResources(Me.FrmAppointmentSearch_Fill_Panel, "FrmAppointmentSearch_Fill_Panel")
        Me.FrmAppointmentSearch_Fill_Panel.Name = "FrmAppointmentSearch_Fill_Panel"
        '
        'tabCtrl
        '
        resources.ApplyResources(Appearance36.FontData, "Appearance36.FontData")
        resources.ApplyResources(Appearance36, "Appearance36")
        Appearance36.ForceApplyResources = "FontData|"
        Me.tabCtrl.Appearance = Appearance36
        Me.tabCtrl.Controls.Add(Me.UltraTabSharedControlsPage1)
        Me.tabCtrl.Controls.Add(Me.UltraTabPageControl1)
        Me.tabCtrl.Controls.Add(Me.UltraTabPageControl2)
        Me.tabCtrl.Controls.Add(Me.UltraTabPageControl3)
        Me.tabCtrl.Controls.Add(Me.UltraTabPageControl4)
        Me.tabCtrl.Controls.Add(Me.UltraTabPageControl5)
        Me.tabCtrl.Controls.Add(Me.UltraTabPageControl6)
        Me.tabCtrl.Controls.Add(Me.UltraTabPageControl7)
        resources.ApplyResources(Me.tabCtrl, "tabCtrl")
        Me.tabCtrl.Name = "tabCtrl"
        Me.tabCtrl.SharedControlsPage = Me.UltraTabSharedControlsPage1
        UltraTab1.Key = "BasicInfo"
        UltraTab1.TabPage = Me.UltraTabPageControl6
        resources.ApplyResources(UltraTab1, "UltraTab1")
        UltraTab1.ForceApplyResources = ""
        UltraTab2.TabPage = Me.UltraTabPageControl1
        resources.ApplyResources(UltraTab2, "UltraTab2")
        UltraTab2.ForceApplyResources = ""
        UltraTab3.TabPage = Me.UltraTabPageControl2
        resources.ApplyResources(UltraTab3, "UltraTab3")
        UltraTab3.ForceApplyResources = ""
        UltraTab4.TabPage = Me.UltraTabPageControl3
        resources.ApplyResources(UltraTab4, "UltraTab4")
        UltraTab4.ForceApplyResources = ""
        UltraTab5.TabPage = Me.UltraTabPageControl4
        resources.ApplyResources(UltraTab5, "UltraTab5")
        UltraTab5.ForceApplyResources = ""
        UltraTab6.TabPage = Me.UltraTabPageControl5
        resources.ApplyResources(UltraTab6, "UltraTab6")
        UltraTab6.ForceApplyResources = ""
        UltraTab7.Key = "NewCustStat"
        UltraTab7.TabPage = Me.UltraTabPageControl7
        resources.ApplyResources(UltraTab7, "UltraTab7")
        UltraTab7.ForceApplyResources = ""
        Me.tabCtrl.Tabs.AddRange(New Infragistics.Win.UltraWinTabControl.UltraTab() {UltraTab1, UltraTab2, UltraTab3, UltraTab4, UltraTab5, UltraTab6, UltraTab7})
        '
        'UltraTabSharedControlsPage1
        '
        resources.ApplyResources(Me.UltraTabSharedControlsPage1, "UltraTabSharedControlsPage1")
        Me.UltraTabSharedControlsPage1.Name = "UltraTabSharedControlsPage1"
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
        Appearance162.BackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(255, Byte), Integer))
        resources.ApplyResources(Appearance162.FontData, "Appearance162.FontData")
        resources.ApplyResources(Appearance162, "Appearance162")
        Appearance162.ForceApplyResources = "FontData|"
        Me.UltraPanel2.Appearance = Appearance162
        '
        'UltraPanel2.ClientArea
        '
        Me.UltraPanel2.ClientArea.Controls.Add(Me.UltraLabel8)
        resources.ApplyResources(Me.UltraPanel2, "UltraPanel2")
        Me.UltraPanel2.Name = "UltraPanel2"
        '
        'UltraLabel8
        '
        resources.ApplyResources(Appearance163, "Appearance163")
        resources.ApplyResources(Appearance163.FontData, "Appearance163.FontData")
        Appearance163.ForceApplyResources = "FontData|"
        Me.UltraLabel8.Appearance = Appearance163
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
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1, ButtonTool11})
        resources.ApplyResources(UltraToolbar1, "UltraToolbar1")
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
        resources.ApplyResources(Appearance172.FontData, "Appearance172.FontData")
        Appearance172.Image = CType(resources.GetObject("Appearance172.Image"), Object)
        resources.ApplyResources(Appearance172, "Appearance172")
        Appearance172.ForceApplyResources = "FontData|"
        ButtonTool2.SharedPropsInternal.AppearancesSmall.Appearance = Appearance172
        resources.ApplyResources(ButtonTool2.SharedPropsInternal, "ButtonTool2.SharedPropsInternal")
        ButtonTool2.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool2.ForceApplyResources = "SharedPropsInternal"
        Appearance173.Image = CType(resources.GetObject("Appearance173.Image"), Object)
        resources.ApplyResources(Appearance173.FontData, "Appearance173.FontData")
        resources.ApplyResources(Appearance173, "Appearance173")
        Appearance173.ForceApplyResources = "FontData|"
        ButtonTool8.SharedPropsInternal.AppearancesSmall.Appearance = Appearance173
        resources.ApplyResources(ButtonTool8.SharedPropsInternal, "ButtonTool8.SharedPropsInternal")
        ButtonTool8.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool8.SharedPropsInternal.Enabled = False
        ButtonTool8.ForceApplyResources = "SharedPropsInternal"
        resources.ApplyResources(PopupMenuTool1.SharedPropsInternal, "PopupMenuTool1.SharedPropsInternal")
        PopupMenuTool1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool6, ButtonTool7})
        PopupMenuTool1.ForceApplyResources = "SharedPropsInternal"
        Appearance174.Image = CType(resources.GetObject("Appearance174.Image"), Object)
        resources.ApplyResources(Appearance174.FontData, "Appearance174.FontData")
        resources.ApplyResources(Appearance174, "Appearance174")
        Appearance174.ForceApplyResources = "FontData|"
        ButtonTool4.SharedPropsInternal.AppearancesSmall.Appearance = Appearance174
        resources.ApplyResources(ButtonTool4.SharedPropsInternal, "ButtonTool4.SharedPropsInternal")
        ButtonTool4.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool4.SharedPropsInternal.Enabled = False
        ButtonTool4.ForceApplyResources = "SharedPropsInternal"
        resources.ApplyResources(ButtonTool9.SharedPropsInternal, "ButtonTool9.SharedPropsInternal")
        ButtonTool9.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool9.SharedPropsInternal.Enabled = False
        ButtonTool9.ForceApplyResources = "SharedPropsInternal"
        Appearance175.Image = CType(resources.GetObject("Appearance175.Image"), Object)
        resources.ApplyResources(Appearance175.FontData, "Appearance175.FontData")
        resources.ApplyResources(Appearance175, "Appearance175")
        Appearance175.ForceApplyResources = "FontData|"
        ButtonTool12.SharedPropsInternal.AppearancesSmall.Appearance = Appearance175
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
        'bwLoading
        '
        '
        'bwInitLoad
        '
        '
        'FrmCustSrch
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
        Me.Name = "FrmCustSrch"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.UltraTabPageControl6.ResumeLayout(False)
        CType(Me.grdResult, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraCalcManager1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsBasicInfo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.UltraPanel7.ClientArea.ResumeLayout(False)
        Me.UltraPanel7.ResumeLayout(False)
        CType(Me.chkAccountDisabled, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtAddress, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtEmail, System.ComponentModel.ISupportInitialize).EndInit()
        Me.UltraPanel6.ClientArea.ResumeLayout(False)
        Me.UltraPanel6.ResumeLayout(False)
        CType(Me.txtPortraitContractDescription, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.chkPortraitContract, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtPhone, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCustName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCustNo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.UltraTabPageControl1.ResumeLayout(False)
        CType(Me.grdCat, System.ComponentModel.ISupportInitialize).EndInit()
        Me.UltraPanel3.ClientArea.ResumeLayout(False)
        Me.UltraPanel3.ResumeLayout(False)
        CType(Me.cbxCustCat, System.ComponentModel.ISupportInitialize).EndInit()
        Me.UltraTabPageControl2.ResumeLayout(False)
        CType(Me.grdSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.UltraPanel5.ClientArea.ResumeLayout(False)
        Me.UltraPanel5.ResumeLayout(False)
        CType(Me.cbxMissingOrder, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtSourceOther, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cbxSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.UltraTabPageControl3.ResumeLayout(False)
        CType(Me.grdTranDate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsTranDate, System.ComponentModel.ISupportInitialize).EndInit()
        Me.UltraPanel1.ClientArea.ResumeLayout(False)
        Me.UltraPanel1.ResumeLayout(False)
        CType(Me.dtpOrderDateEnd, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtpOrderDateFrom, System.ComponentModel.ISupportInitialize).EndInit()
        Me.UltraTabPageControl4.ResumeLayout(False)
        CType(Me.grdOrdAmount, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsTranAmount, System.ComponentModel.ISupportInitialize).EndInit()
        Me.UltraPanel4.ClientArea.ResumeLayout(False)
        Me.UltraPanel4.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        CType(Me.txtAmountEnd, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtAmountStart, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cbxTranMonth, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cbxTranQuarter, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtTranYear, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cbxTranSearchType, System.ComponentModel.ISupportInitialize).EndInit()
        Me.UltraTabPageControl5.ResumeLayout(False)
        CType(Me.grdOrdItem, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsOrdItem, System.ComponentModel.ISupportInitialize).EndInit()
        Me.UltraPanel8.ClientArea.ResumeLayout(False)
        Me.UltraPanel8.ResumeLayout(False)
        CType(Me.txtOrdItem, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cbxItemType, System.ComponentModel.ISupportInitialize).EndInit()
        Me.UltraTabPageControl7.ResumeLayout(False)
        CType(Me.grdNewCust, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsNewCust, System.ComponentModel.ISupportInitialize).EndInit()
        Me.UltraPanel9.ClientArea.ResumeLayout(False)
        Me.UltraPanel9.ResumeLayout(False)
        Me.Panel3.ResumeLayout(False)
        CType(Me.cbxNewCustUntran, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cbxMonth_newcust, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cbxQuarter_newcust, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtYear_newcust, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cbxFindType, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsClassify, System.ComponentModel.ISupportInitialize).EndInit()
        Me.FrmAppointmentSearch_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.FrmAppointmentSearch_Fill_Panel.ResumeLayout(False)
        CType(Me.tabCtrl, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tabCtrl.ResumeLayout(False)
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
    Friend WithEvents btnSearch As Infragistics.Win.Misc.UltraButton
    Friend WithEvents ImageList1 As System.Windows.Forms.ImageList
    Friend WithEvents grdResult As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents dsBasicInfo As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents UltraCalcManager1 As Infragistics.Win.UltraWinCalcManager.UltraCalcManager
    Friend WithEvents UltraPanel2 As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents UltraLabel8 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents ContextMenuStrip1 As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents UltraPanel3 As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents UltraLabel6 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents tabCtrl As Infragistics.Win.UltraWinTabControl.UltraTabControl
    Friend WithEvents UltraTabSharedControlsPage1 As Infragistics.Win.UltraWinTabControl.UltraTabSharedControlsPage
    Friend WithEvents UltraTabPageControl1 As Infragistics.Win.UltraWinTabControl.UltraTabPageControl
    Friend WithEvents UltraTabPageControl2 As Infragistics.Win.UltraWinTabControl.UltraTabPageControl
    Friend WithEvents UltraTabPageControl3 As Infragistics.Win.UltraWinTabControl.UltraTabPageControl
    Friend WithEvents UltraTabPageControl4 As Infragistics.Win.UltraWinTabControl.UltraTabPageControl
    Friend WithEvents UltraTabPageControl5 As Infragistics.Win.UltraWinTabControl.UltraTabPageControl
    Friend WithEvents UltraPanel5 As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents btnSourceSearch As Infragistics.Win.Misc.UltraButton
    Friend WithEvents txtSourceOther As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel13 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraTabPageControl6 As Infragistics.Win.UltraWinTabControl.UltraTabPageControl
    Friend WithEvents UltraPanel7 As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents btnFind1 As Infragistics.Win.Misc.UltraButton
    Friend WithEvents txtAddress As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel18 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtEmail As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel19 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraPanel6 As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents txtPhone As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel14 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtDOB As Infragistics.Win.UltraWinMaskedEdit.UltraMaskedEdit
    Friend WithEvents UltraLabel15 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtCustName As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel16 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtCustNo As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel17 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraPanel4 As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents btnFindBOrdAmount As Infragistics.Win.Misc.UltraButton
    Friend WithEvents UltraPanel8 As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents UltraButton5 As Infragistics.Win.Misc.UltraButton
    Friend WithEvents UltraPanel1 As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents btnTranDateFind As Infragistics.Win.Misc.UltraButton
    Friend WithEvents UltraLabel10 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtAmountStart As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents dsClassify As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents dsSource As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents grdTranDate As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents dsTranDate As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents grdCat As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents cbxCustCat As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents cbxSource As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents grdSource As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents dtpOrderDateEnd As Infragistics.Win.UltraWinEditors.UltraDateTimeEditor
    Friend WithEvents UltraLabel9 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents dtpOrderDateFrom As Infragistics.Win.UltraWinEditors.UltraDateTimeEditor
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents grdOrdAmount As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents dsTranAmount As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents txtAmountEnd As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents grdOrdItem As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents dsOrdItem As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents cbxItemType As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents btnSupCategory As Infragistics.Win.Misc.UltraButton
    Friend WithEvents txtOrdItem As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel3 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel4 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents cbxTranSearchType As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents cbxTranMonth As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents cbxTranQuarter As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents txtTranYear As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel11 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel12 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel5 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel20 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents cbxMissingOrder As Infragistics.Win.UltraWinEditors.UltraCheckEditor
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents lblSourceCount As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents lblCustCount As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents lblCatCount As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents lblOrdDateCount As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents lblOrdAmountCount As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents lblProdCount As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraTabPageControl7 As Infragistics.Win.UltraWinTabControl.UltraTabPageControl
    Friend WithEvents UltraPanel9 As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel21 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents btnNewCustFind As Infragistics.Win.Misc.UltraButton
    Friend WithEvents cbxMonth_newcust As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents cbxQuarter_newcust As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel24 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtYear_newcust As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel25 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents cbxFindType As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel7 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents grdNewCust As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents dsNewCust As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents cbxNewCustUntran As Infragistics.Win.UltraWinEditors.UltraCheckEditor
    Friend WithEvents Panel4 As System.Windows.Forms.Panel
    Friend WithEvents bwLoading As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwInitLoad As System.ComponentModel.BackgroundWorker
    Friend WithEvents txtPortraitContractDescription As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel23 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents chkPortraitContract As Infragistics.Win.UltraWinEditors.UltraCheckEditor
    Friend WithEvents UltraLabel22 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents chkAccountDisabled As Infragistics.Win.UltraWinEditors.UltraCheckEditor
    Friend WithEvents UltraLabel26 As Infragistics.Win.Misc.UltraLabel
End Class
