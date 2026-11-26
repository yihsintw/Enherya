<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frm配客資料比對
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm配客資料比對))
        Dim Appearance73 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("NewCust", -1)
        Dim UltraGridColumn1 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("EditorName", -1, Nothing, 0, Infragistics.Win.UltraWinGrid.SortIndicator.Ascending, False)
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn2 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("count")
        Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance10 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn3 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("detail")
        Dim UltraGridBand2 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("detail", 0)
        Dim UltraGridColumn4 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("InqueryDate")
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn5 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("CustName")
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn6 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ItemName")
        Dim Appearance18 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance19 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn7 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ScheduleDate")
        Dim Appearance20 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance21 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn8 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("CustID")
        Dim Appearance23 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance24 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn9 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("CreateDate")
        Dim Appearance26 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance27 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance90 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance91 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance92 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance93 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataBand1 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("detail")
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("InqueryDate")
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("CustName")
        Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ItemName")
        Dim UltraDataColumn4 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ScheduleDate")
        Dim UltraDataColumn5 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("CustID")
        Dim UltraDataColumn6 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("CreateDate")
        Dim UltraDataColumn7 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("EditorName")
        Dim UltraDataColumn8 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("count")
        Dim Appearance94 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance46 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand3 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("NewCust", -1)
        Dim UltraGridColumn10 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("EditorName", -1, Nothing, 0, Infragistics.Win.UltraWinGrid.SortIndicator.Ascending, False)
        Dim Appearance28 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance30 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn11 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("count")
        Dim Appearance31 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance32 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn12 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("detail")
        Dim UltraGridBand4 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("detail", 0)
        Dim UltraGridColumn13 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("InqueryDate")
        Dim Appearance33 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance34 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn14 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("CustName")
        Dim Appearance35 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance36 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn15 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ItemName")
        Dim Appearance37 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance38 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn16 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ScheduleDate")
        Dim Appearance39 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance40 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn17 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("CustID")
        Dim Appearance41 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance42 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn18 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("CreateDate")
        Dim Appearance43 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance44 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn19 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("FromEditorName")
        Dim Appearance45 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance47 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance107 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance108 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance109 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance110 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataBand2 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("detail")
        Dim UltraDataColumn9 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("InqueryDate")
        Dim UltraDataColumn10 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("CustName")
        Dim UltraDataColumn11 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ItemName")
        Dim UltraDataColumn12 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ScheduleDate")
        Dim UltraDataColumn13 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("CustID")
        Dim UltraDataColumn14 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("CreateDate")
        Dim UltraDataColumn15 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("FromEditorName")
        Dim UltraDataColumn16 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("EditorName")
        Dim UltraDataColumn17 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("count")
        Dim Appearance111 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance51 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand5 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("NewCust", -1)
        Dim UltraGridColumn20 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("EditorName", -1, Nothing, 0, Infragistics.Win.UltraWinGrid.SortIndicator.Ascending, False)
        Dim Appearance48 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance49 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn21 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("count")
        Dim Appearance50 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance52 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn22 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("detail")
        Dim UltraGridBand6 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("detail", 0)
        Dim UltraGridColumn23 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("InqueryDate")
        Dim Appearance53 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance54 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn24 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("CustName")
        Dim Appearance55 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance56 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn25 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ItemName")
        Dim Appearance57 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance58 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn26 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ScheduleDate")
        Dim Appearance59 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance60 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn27 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("CustID")
        Dim Appearance61 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance62 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn28 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("CreateDate")
        Dim Appearance63 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance64 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance68 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance69 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance70 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance71 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataBand3 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("detail")
        Dim UltraDataColumn18 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("InqueryDate")
        Dim UltraDataColumn19 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("CustName")
        Dim UltraDataColumn20 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ItemName")
        Dim UltraDataColumn21 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ScheduleDate")
        Dim UltraDataColumn22 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("CustID")
        Dim UltraDataColumn23 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("CreateDate")
        Dim UltraDataColumn24 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("EditorName")
        Dim UltraDataColumn25 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("count")
        Dim Appearance72 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ValueListItem1 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn26 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ItemName")
        Dim UltraDataColumn27 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("InqueryCount")
        Dim UltraDataColumn28 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("Taipei")
        Dim UltraDataColumn29 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("Kaohsiung")
        Dim UltraDataColumn30 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("Tainan")
        Dim UltraDataColumn31 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("DistCount")
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraTab2 As Infragistics.Win.UltraWinTabControl.UltraTab = New Infragistics.Win.UltraWinTabControl.UltraTab()
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn32 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("InqueryDate")
        Dim UltraDataColumn33 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("TotalCustomer")
        Dim UltraDataColumn34 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("EmpName")
        Dim UltraDataColumn35 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("CustName")
        Dim UltraDataColumn36 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("CompanyName")
        Dim UltraDataColumn37 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ScheduleDate")
        Dim UltraDataColumn38 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ScheduleHour")
        Dim UltraDataColumn39 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ScheduleTime")
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("匯入客戶來源")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("關閉")
        Dim ButtonTool5 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("刪除詢問統計表")
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("列印")
        Dim Appearance22 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool3 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("關閉")
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool4 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("新增詢問統計表")
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool6 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("刪除詢問統計表")
        Dim Appearance25 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool7 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("列印")
        Dim Appearance29 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.UltraTabPageControl2 = New Infragistics.Win.UltraWinTabControl.UltraTabPageControl()
        Me.Panel8 = New System.Windows.Forms.Panel()
        Me.Panel9 = New System.Windows.Forms.Panel()
        Me.pnlReview = New System.Windows.Forms.Panel()
        Me.grdReview = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsReview = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraSplitter2 = New Infragistics.Win.Misc.UltraSplitter()
        Me.pnlPending = New System.Windows.Forms.Panel()
        Me.grdPending = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsPending = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraSplitter1 = New Infragistics.Win.Misc.UltraSplitter()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.grdDetail = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsDetail = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel10 = New System.Windows.Forms.Panel()
        Me.Panel11 = New System.Windows.Forms.Panel()
        Me.lblClinicLabel = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel12 = New System.Windows.Forms.Panel()
        Me.btnSearch = New Infragistics.Win.Misc.UltraButton()
        Me.Panel13 = New System.Windows.Forms.Panel()
        Me.cboItemName = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel4 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel14 = New System.Windows.Forms.Panel()
        Me.Panel15 = New System.Windows.Forms.Panel()
        Me.ucYM1 = New Clinic13.ucYearMonth()
        Me.UltraLabel5 = New Infragistics.Win.Misc.UltraLabel()
        Me.rbnScheduleMonth = New System.Windows.Forms.RadioButton()
        Me.rbnInqueryMonth = New System.Windows.Forms.RadioButton()
        Me.dsCustDist = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.frm匯入客戶來源_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        Me.tabCtrl = New Infragistics.Win.UltraWinTabControl.UltraTabControl()
        Me.UltraTabSharedControlsPage1 = New Infragistics.Win.UltraWinTabControl.UltraTabSharedControlsPage()
        Me.dsInqueryDetail = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.dsDistDetail = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.bwInitLoad = New System.ComponentModel.BackgroundWorker()
        Me.bwLoad = New System.ComponentModel.BackgroundWorker()
        Me.bwUpdate = New System.ComponentModel.BackgroundWorker()
        Me.bwDeleteDailyInquery = New System.ComponentModel.BackgroundWorker()
        Me.bwInitialInquery = New System.ComponentModel.BackgroundWorker()
        Me.bwLoadDist = New System.ComponentModel.BackgroundWorker()
        Me.bwUpdateDist = New System.ComponentModel.BackgroundWorker()
        Me.bwLoad_1 = New System.ComponentModel.BackgroundWorker()
        Me.ImageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.UltraTabPageControl2.SuspendLayout()
        Me.Panel8.SuspendLayout()
        Me.Panel9.SuspendLayout()
        Me.pnlReview.SuspendLayout()
        CType(Me.grdReview, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsReview, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel5.SuspendLayout()
        Me.pnlPending.SuspendLayout()
        CType(Me.grdPending, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsPending, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel4.SuspendLayout()
        Me.Panel1.SuspendLayout()
        CType(Me.grdDetail, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsDetail, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        Me.Panel10.SuspendLayout()
        Me.Panel11.SuspendLayout()
        Me.Panel12.SuspendLayout()
        Me.Panel13.SuspendLayout()
        CType(Me.cboItemName, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel15.SuspendLayout()
        CType(Me.dsCustDist, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.frm匯入客戶來源_Fill_Panel.ClientArea.SuspendLayout()
        Me.frm匯入客戶來源_Fill_Panel.SuspendLayout()
        CType(Me.tabCtrl, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tabCtrl.SuspendLayout()
        CType(Me.dsInqueryDetail, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsDistDetail, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'UltraTabPageControl2
        '
        Me.UltraTabPageControl2.Controls.Add(Me.Panel8)
        resources.ApplyResources(Me.UltraTabPageControl2, "UltraTabPageControl2")
        Me.UltraTabPageControl2.Name = "UltraTabPageControl2"
        '
        'Panel8
        '
        Me.Panel8.Controls.Add(Me.Panel9)
        Me.Panel8.Controls.Add(Me.Panel10)
        Me.Panel8.Controls.Add(Me.Panel12)
        resources.ApplyResources(Me.Panel8, "Panel8")
        Me.Panel8.Name = "Panel8"
        '
        'Panel9
        '
        Me.Panel9.Controls.Add(Me.pnlReview)
        Me.Panel9.Controls.Add(Me.UltraSplitter2)
        Me.Panel9.Controls.Add(Me.pnlPending)
        Me.Panel9.Controls.Add(Me.UltraSplitter1)
        Me.Panel9.Controls.Add(Me.Panel1)
        resources.ApplyResources(Me.Panel9, "Panel9")
        Me.Panel9.Name = "Panel9"
        '
        'pnlReview
        '
        Me.pnlReview.Controls.Add(Me.grdReview)
        Me.pnlReview.Controls.Add(Me.Panel5)
        resources.ApplyResources(Me.pnlReview, "pnlReview")
        Me.pnlReview.Name = "pnlReview"
        '
        'grdReview
        '
        Me.grdReview.DataSource = Me.dsReview
        Appearance73.BackColor = System.Drawing.Color.White
        resources.ApplyResources(Appearance73, "Appearance73")
        resources.ApplyResources(Appearance73.FontData, "Appearance73.FontData")
        Appearance73.ForceApplyResources = "|FontData"
        Me.grdReview.DisplayLayout.Appearance = Appearance73
        resources.ApplyResources(Appearance4, "Appearance4")
        Appearance4.ForceApplyResources = ""
        UltraGridColumn1.CellAppearance = Appearance4
        resources.ApplyResources(Appearance7, "Appearance7")
        Appearance7.ForceApplyResources = ""
        UltraGridColumn1.Header.Appearance = Appearance7
        resources.ApplyResources(UltraGridColumn1.Header, "UltraGridColumn1.Header")
        UltraGridColumn1.Header.VisiblePosition = 0
        UltraGridColumn1.Width = 155
        UltraGridColumn1.ForceApplyResources = "Header"
        UltraGridColumn2.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance9, "Appearance9")
        Appearance9.ForceApplyResources = ""
        UltraGridColumn2.CellAppearance = Appearance9
        resources.ApplyResources(Appearance10, "Appearance10")
        Appearance10.ForceApplyResources = ""
        UltraGridColumn2.Header.Appearance = Appearance10
        resources.ApplyResources(UltraGridColumn2.Header, "UltraGridColumn2.Header")
        UltraGridColumn2.Header.VisiblePosition = 1
        UltraGridColumn2.Width = 107
        UltraGridColumn2.ForceApplyResources = "Header"
        UltraGridColumn3.Header.VisiblePosition = 2
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn1, UltraGridColumn2, UltraGridColumn3})
        UltraGridBand1.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.EditAndSelectText
        resources.ApplyResources(UltraGridBand1, "UltraGridBand1")
        UltraGridColumn4.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance13, "Appearance13")
        Appearance13.ForceApplyResources = ""
        UltraGridColumn4.CellAppearance = Appearance13
        resources.ApplyResources(Appearance14, "Appearance14")
        Appearance14.ForceApplyResources = ""
        UltraGridColumn4.Header.Appearance = Appearance14
        resources.ApplyResources(UltraGridColumn4.Header, "UltraGridColumn4.Header")
        UltraGridColumn4.Header.VisiblePosition = 3
        UltraGridColumn4.Hidden = True
        UltraGridColumn4.Width = 133
        UltraGridColumn4.ForceApplyResources = "Header"
        UltraGridColumn5.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance15, "Appearance15")
        Appearance15.ForceApplyResources = ""
        UltraGridColumn5.CellAppearance = Appearance15
        resources.ApplyResources(Appearance17, "Appearance17")
        Appearance17.ForceApplyResources = ""
        UltraGridColumn5.Header.Appearance = Appearance17
        resources.ApplyResources(UltraGridColumn5.Header, "UltraGridColumn5.Header")
        UltraGridColumn5.Header.VisiblePosition = 1
        UltraGridColumn5.Width = 107
        UltraGridColumn5.ForceApplyResources = "Header"
        UltraGridColumn6.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance18, "Appearance18")
        Appearance18.ForceApplyResources = ""
        UltraGridColumn6.CellAppearance = Appearance18
        resources.ApplyResources(Appearance19, "Appearance19")
        Appearance19.ForceApplyResources = ""
        UltraGridColumn6.Header.Appearance = Appearance19
        resources.ApplyResources(UltraGridColumn6.Header, "UltraGridColumn6.Header")
        UltraGridColumn6.Header.VisiblePosition = 2
        UltraGridColumn6.Width = 144
        UltraGridColumn6.ForceApplyResources = "Header"
        UltraGridColumn7.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance20, "Appearance20")
        Appearance20.ForceApplyResources = ""
        UltraGridColumn7.CellAppearance = Appearance20
        resources.ApplyResources(Appearance21, "Appearance21")
        Appearance21.ForceApplyResources = ""
        UltraGridColumn7.Header.Appearance = Appearance21
        resources.ApplyResources(UltraGridColumn7.Header, "UltraGridColumn7.Header")
        UltraGridColumn7.Header.VisiblePosition = 4
        UltraGridColumn7.Hidden = True
        UltraGridColumn7.Width = 129
        UltraGridColumn7.ForceApplyResources = "Header"
        UltraGridColumn8.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        resources.ApplyResources(Appearance23, "Appearance23")
        Appearance23.ForceApplyResources = ""
        UltraGridColumn8.CellAppearance = Appearance23
        resources.ApplyResources(Appearance24, "Appearance24")
        Appearance24.ForceApplyResources = ""
        UltraGridColumn8.Header.Appearance = Appearance24
        resources.ApplyResources(UltraGridColumn8.Header, "UltraGridColumn8.Header")
        UltraGridColumn8.Header.VisiblePosition = 0
        UltraGridColumn8.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.Button
        UltraGridColumn8.Width = 136
        UltraGridColumn8.ForceApplyResources = "Header"
        UltraGridColumn9.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance26, "Appearance26")
        Appearance26.ForceApplyResources = ""
        UltraGridColumn9.CellAppearance = Appearance26
        resources.ApplyResources(Appearance27, "Appearance27")
        Appearance27.ForceApplyResources = ""
        UltraGridColumn9.Header.Appearance = Appearance27
        resources.ApplyResources(UltraGridColumn9.Header, "UltraGridColumn9.Header")
        UltraGridColumn9.Header.VisiblePosition = 5
        UltraGridColumn9.Hidden = True
        UltraGridColumn9.Width = 133
        UltraGridColumn9.ForceApplyResources = "Header"
        UltraGridBand2.Columns.AddRange(New Object() {UltraGridColumn4, UltraGridColumn5, UltraGridColumn6, UltraGridColumn7, UltraGridColumn8, UltraGridColumn9})
        Me.grdReview.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Me.grdReview.DisplayLayout.BandsSerializer.Add(UltraGridBand2)
        Appearance90.BackColor = System.Drawing.Color.Transparent
        resources.ApplyResources(Appearance90, "Appearance90")
        resources.ApplyResources(Appearance90.FontData, "Appearance90.FontData")
        Appearance90.ForceApplyResources = "|FontData"
        Me.grdReview.DisplayLayout.Override.CardAreaAppearance = Appearance90
        Appearance91.BackColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Appearance91.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(112, Byte), Integer), CType(CType(111, Byte), Integer), CType(CType(145, Byte), Integer))
        Appearance91.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance91.FontData, "Appearance91.FontData")
        Appearance91.ForeColor = System.Drawing.Color.White
        Appearance91.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        resources.ApplyResources(Appearance91, "Appearance91")
        Appearance91.ForceApplyResources = "FontData|"
        Me.grdReview.DisplayLayout.Override.HeaderAppearance = Appearance91
        Appearance92.BackColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Appearance92.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(112, Byte), Integer), CType(CType(111, Byte), Integer), CType(CType(145, Byte), Integer))
        Appearance92.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance92, "Appearance92")
        resources.ApplyResources(Appearance92.FontData, "Appearance92.FontData")
        Appearance92.ForceApplyResources = "|FontData"
        Me.grdReview.DisplayLayout.Override.RowSelectorAppearance = Appearance92
        Appearance93.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Appearance93.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance93.ForeColor = System.Drawing.Color.Black
        resources.ApplyResources(Appearance93, "Appearance93")
        resources.ApplyResources(Appearance93.FontData, "Appearance93.FontData")
        Appearance93.ForceApplyResources = "|FontData"
        Me.grdReview.DisplayLayout.Override.SelectedRowAppearance = Appearance93
        resources.ApplyResources(Me.grdReview, "grdReview")
        Me.grdReview.Name = "grdReview"
        '
        'dsReview
        '
        UltraDataColumn1.DataType = GetType(Date)
        UltraDataColumn4.DataType = GetType(Date)
        UltraDataColumn6.DataType = GetType(Date)
        UltraDataBand1.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3, UltraDataColumn4, UltraDataColumn5, UltraDataColumn6})
        Me.dsReview.Band.ChildBands.AddRange(New Object() {UltraDataBand1})
        UltraDataColumn8.DataType = GetType(Integer)
        Me.dsReview.Band.Columns.AddRange(New Object() {UltraDataColumn7, UltraDataColumn8})
        Me.dsReview.Band.Key = "NewCust"
        '
        'Panel5
        '
        Me.Panel5.Controls.Add(Me.UltraLabel3)
        resources.ApplyResources(Me.Panel5, "Panel5")
        Me.Panel5.Name = "Panel5"
        '
        'UltraLabel3
        '
        Appearance94.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        resources.ApplyResources(Appearance94.FontData, "Appearance94.FontData")
        Appearance94.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
        resources.ApplyResources(Appearance94, "Appearance94")
        Appearance94.ForceApplyResources = "FontData|"
        Me.UltraLabel3.Appearance = Appearance94
        resources.ApplyResources(Me.UltraLabel3, "UltraLabel3")
        Me.UltraLabel3.Name = "UltraLabel3"
        '
        'UltraSplitter2
        '
        Me.UltraSplitter2.BackColor = System.Drawing.SystemColors.Control
        resources.ApplyResources(Me.UltraSplitter2, "UltraSplitter2")
        Me.UltraSplitter2.Name = "UltraSplitter2"
        Me.UltraSplitter2.RestoreExtent = 0
        '
        'pnlPending
        '
        Me.pnlPending.Controls.Add(Me.grdPending)
        Me.pnlPending.Controls.Add(Me.Panel4)
        resources.ApplyResources(Me.pnlPending, "pnlPending")
        Me.pnlPending.Name = "pnlPending"
        '
        'grdPending
        '
        Me.grdPending.DataSource = Me.dsPending
        Appearance46.BackColor = System.Drawing.Color.White
        resources.ApplyResources(Appearance46, "Appearance46")
        resources.ApplyResources(Appearance46.FontData, "Appearance46.FontData")
        Appearance46.ForceApplyResources = "|FontData"
        Me.grdPending.DisplayLayout.Appearance = Appearance46
        resources.ApplyResources(Appearance28, "Appearance28")
        Appearance28.ForceApplyResources = ""
        UltraGridColumn10.CellAppearance = Appearance28
        resources.ApplyResources(Appearance30, "Appearance30")
        Appearance30.ForceApplyResources = ""
        UltraGridColumn10.Header.Appearance = Appearance30
        resources.ApplyResources(UltraGridColumn10.Header, "UltraGridColumn10.Header")
        UltraGridColumn10.Header.VisiblePosition = 0
        UltraGridColumn10.Width = 95
        UltraGridColumn10.ForceApplyResources = "Header"
        UltraGridColumn11.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance31, "Appearance31")
        Appearance31.ForceApplyResources = ""
        UltraGridColumn11.CellAppearance = Appearance31
        resources.ApplyResources(Appearance32, "Appearance32")
        Appearance32.ForceApplyResources = ""
        UltraGridColumn11.Header.Appearance = Appearance32
        resources.ApplyResources(UltraGridColumn11.Header, "UltraGridColumn11.Header")
        UltraGridColumn11.Header.VisiblePosition = 1
        UltraGridColumn11.Width = 96
        UltraGridColumn11.ForceApplyResources = "Header"
        UltraGridColumn12.Header.VisiblePosition = 2
        UltraGridBand3.Columns.AddRange(New Object() {UltraGridColumn10, UltraGridColumn11, UltraGridColumn12})
        UltraGridBand3.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.EditAndSelectText
        resources.ApplyResources(UltraGridBand3, "UltraGridBand3")
        UltraGridColumn13.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance33, "Appearance33")
        Appearance33.ForceApplyResources = ""
        UltraGridColumn13.CellAppearance = Appearance33
        resources.ApplyResources(Appearance34, "Appearance34")
        Appearance34.ForceApplyResources = ""
        UltraGridColumn13.Header.Appearance = Appearance34
        resources.ApplyResources(UltraGridColumn13.Header, "UltraGridColumn13.Header")
        UltraGridColumn13.Header.VisiblePosition = 4
        UltraGridColumn13.Hidden = True
        UltraGridColumn13.Width = 133
        UltraGridColumn13.ForceApplyResources = "Header"
        UltraGridColumn14.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance35, "Appearance35")
        Appearance35.ForceApplyResources = ""
        UltraGridColumn14.CellAppearance = Appearance35
        resources.ApplyResources(Appearance36, "Appearance36")
        Appearance36.ForceApplyResources = ""
        UltraGridColumn14.Header.Appearance = Appearance36
        resources.ApplyResources(UltraGridColumn14.Header, "UltraGridColumn14.Header")
        UltraGridColumn14.Header.VisiblePosition = 0
        UltraGridColumn14.Width = 76
        UltraGridColumn14.ForceApplyResources = "Header"
        UltraGridColumn15.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance37, "Appearance37")
        Appearance37.ForceApplyResources = ""
        UltraGridColumn15.CellAppearance = Appearance37
        resources.ApplyResources(Appearance38, "Appearance38")
        Appearance38.ForceApplyResources = ""
        UltraGridColumn15.Header.Appearance = Appearance38
        resources.ApplyResources(UltraGridColumn15.Header, "UltraGridColumn15.Header")
        UltraGridColumn15.Header.VisiblePosition = 2
        UltraGridColumn15.Width = 96
        UltraGridColumn15.ForceApplyResources = "Header"
        UltraGridColumn16.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance39, "Appearance39")
        Appearance39.ForceApplyResources = ""
        UltraGridColumn16.CellAppearance = Appearance39
        resources.ApplyResources(Appearance40, "Appearance40")
        Appearance40.ForceApplyResources = ""
        UltraGridColumn16.Header.Appearance = Appearance40
        resources.ApplyResources(UltraGridColumn16.Header, "UltraGridColumn16.Header")
        UltraGridColumn16.Header.VisiblePosition = 5
        UltraGridColumn16.Hidden = True
        UltraGridColumn16.Width = 129
        UltraGridColumn16.ForceApplyResources = "Header"
        UltraGridColumn17.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        UltraGridColumn17.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance41, "Appearance41")
        Appearance41.ForceApplyResources = ""
        UltraGridColumn17.CellAppearance = Appearance41
        resources.ApplyResources(Appearance42, "Appearance42")
        Appearance42.ForceApplyResources = ""
        UltraGridColumn17.Header.Appearance = Appearance42
        resources.ApplyResources(UltraGridColumn17.Header, "UltraGridColumn17.Header")
        UltraGridColumn17.Header.VisiblePosition = 1
        UltraGridColumn17.Width = 96
        UltraGridColumn17.ForceApplyResources = "Header"
        UltraGridColumn18.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance43, "Appearance43")
        Appearance43.ForceApplyResources = ""
        UltraGridColumn18.CellAppearance = Appearance43
        resources.ApplyResources(Appearance44, "Appearance44")
        Appearance44.ForceApplyResources = ""
        UltraGridColumn18.Header.Appearance = Appearance44
        resources.ApplyResources(UltraGridColumn18.Header, "UltraGridColumn18.Header")
        UltraGridColumn18.Header.VisiblePosition = 6
        UltraGridColumn18.Hidden = True
        UltraGridColumn18.Width = 133
        UltraGridColumn18.ForceApplyResources = "Header"
        UltraGridColumn19.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        resources.ApplyResources(Appearance45, "Appearance45")
        Appearance45.ForceApplyResources = ""
        UltraGridColumn19.Header.Appearance = Appearance45
        resources.ApplyResources(UltraGridColumn19.Header, "UltraGridColumn19.Header")
        UltraGridColumn19.Header.VisiblePosition = 3
        UltraGridColumn19.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.Button
        UltraGridColumn19.Width = 117
        UltraGridColumn19.ForceApplyResources = "Header"
        UltraGridBand4.Columns.AddRange(New Object() {UltraGridColumn13, UltraGridColumn14, UltraGridColumn15, UltraGridColumn16, UltraGridColumn17, UltraGridColumn18, UltraGridColumn19})
        UltraGridBand4.Override.ButtonStyle = Infragistics.Win.UIElementButtonStyle.PopupSoft
        Appearance47.BackColor = System.Drawing.Color.Aqua
        UltraGridBand4.Override.CellButtonAppearance = Appearance47
        Me.grdPending.DisplayLayout.BandsSerializer.Add(UltraGridBand3)
        Me.grdPending.DisplayLayout.BandsSerializer.Add(UltraGridBand4)
        Appearance107.BackColor = System.Drawing.Color.Transparent
        resources.ApplyResources(Appearance107, "Appearance107")
        resources.ApplyResources(Appearance107.FontData, "Appearance107.FontData")
        Appearance107.ForceApplyResources = "|FontData"
        Me.grdPending.DisplayLayout.Override.CardAreaAppearance = Appearance107
        Appearance108.BackColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Appearance108.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(112, Byte), Integer), CType(CType(111, Byte), Integer), CType(CType(145, Byte), Integer))
        Appearance108.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance108.FontData, "Appearance108.FontData")
        Appearance108.ForeColor = System.Drawing.Color.White
        Appearance108.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        resources.ApplyResources(Appearance108, "Appearance108")
        Appearance108.ForceApplyResources = "FontData|"
        Me.grdPending.DisplayLayout.Override.HeaderAppearance = Appearance108
        Appearance109.BackColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Appearance109.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(112, Byte), Integer), CType(CType(111, Byte), Integer), CType(CType(145, Byte), Integer))
        Appearance109.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance109, "Appearance109")
        resources.ApplyResources(Appearance109.FontData, "Appearance109.FontData")
        Appearance109.ForceApplyResources = "|FontData"
        Me.grdPending.DisplayLayout.Override.RowSelectorAppearance = Appearance109
        Appearance110.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Appearance110.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance110.ForeColor = System.Drawing.Color.Black
        resources.ApplyResources(Appearance110, "Appearance110")
        resources.ApplyResources(Appearance110.FontData, "Appearance110.FontData")
        Appearance110.ForceApplyResources = "|FontData"
        Me.grdPending.DisplayLayout.Override.SelectedRowAppearance = Appearance110
        resources.ApplyResources(Me.grdPending, "grdPending")
        Me.grdPending.Name = "grdPending"
        '
        'dsPending
        '
        UltraDataColumn9.DataType = GetType(Date)
        UltraDataColumn12.DataType = GetType(Date)
        UltraDataColumn14.DataType = GetType(Date)
        UltraDataBand2.Columns.AddRange(New Object() {UltraDataColumn9, UltraDataColumn10, UltraDataColumn11, UltraDataColumn12, UltraDataColumn13, UltraDataColumn14, UltraDataColumn15})
        Me.dsPending.Band.ChildBands.AddRange(New Object() {UltraDataBand2})
        UltraDataColumn17.DataType = GetType(Integer)
        Me.dsPending.Band.Columns.AddRange(New Object() {UltraDataColumn16, UltraDataColumn17})
        Me.dsPending.Band.Key = "NewCust"
        '
        'Panel4
        '
        Me.Panel4.Controls.Add(Me.UltraLabel2)
        resources.ApplyResources(Me.Panel4, "Panel4")
        Me.Panel4.Name = "Panel4"
        '
        'UltraLabel2
        '
        Appearance111.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        resources.ApplyResources(Appearance111.FontData, "Appearance111.FontData")
        Appearance111.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
        resources.ApplyResources(Appearance111, "Appearance111")
        Appearance111.ForceApplyResources = "FontData|"
        Me.UltraLabel2.Appearance = Appearance111
        resources.ApplyResources(Me.UltraLabel2, "UltraLabel2")
        Me.UltraLabel2.Name = "UltraLabel2"
        '
        'UltraSplitter1
        '
        resources.ApplyResources(Me.UltraSplitter1, "UltraSplitter1")
        Me.UltraSplitter1.Name = "UltraSplitter1"
        Me.UltraSplitter1.RestoreExtent = 0
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.grdDetail)
        Me.Panel1.Controls.Add(Me.Panel2)
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Name = "Panel1"
        '
        'grdDetail
        '
        Me.grdDetail.DataSource = Me.dsDetail
        Appearance51.BackColor = System.Drawing.Color.White
        resources.ApplyResources(Appearance51, "Appearance51")
        resources.ApplyResources(Appearance51.FontData, "Appearance51.FontData")
        Appearance51.ForceApplyResources = "|FontData"
        Me.grdDetail.DisplayLayout.Appearance = Appearance51
        resources.ApplyResources(Appearance48, "Appearance48")
        Appearance48.ForceApplyResources = ""
        UltraGridColumn20.CellAppearance = Appearance48
        resources.ApplyResources(Appearance49, "Appearance49")
        Appearance49.ForceApplyResources = ""
        UltraGridColumn20.Header.Appearance = Appearance49
        resources.ApplyResources(UltraGridColumn20.Header, "UltraGridColumn20.Header")
        UltraGridColumn20.Header.VisiblePosition = 0
        UltraGridColumn20.Width = 123
        UltraGridColumn20.ForceApplyResources = "Header"
        UltraGridColumn21.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance50, "Appearance50")
        Appearance50.ForceApplyResources = ""
        UltraGridColumn21.CellAppearance = Appearance50
        resources.ApplyResources(Appearance52, "Appearance52")
        Appearance52.ForceApplyResources = ""
        UltraGridColumn21.Header.Appearance = Appearance52
        resources.ApplyResources(UltraGridColumn21.Header, "UltraGridColumn21.Header")
        UltraGridColumn21.Header.VisiblePosition = 1
        UltraGridColumn21.Width = 99
        UltraGridColumn21.ForceApplyResources = "Header"
        UltraGridColumn22.Header.VisiblePosition = 2
        UltraGridBand5.Columns.AddRange(New Object() {UltraGridColumn20, UltraGridColumn21, UltraGridColumn22})
        UltraGridBand5.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.EditAndSelectText
        resources.ApplyResources(UltraGridBand5, "UltraGridBand5")
        UltraGridColumn23.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance53, "Appearance53")
        Appearance53.ForceApplyResources = ""
        UltraGridColumn23.CellAppearance = Appearance53
        resources.ApplyResources(Appearance54, "Appearance54")
        Appearance54.ForceApplyResources = ""
        UltraGridColumn23.Header.Appearance = Appearance54
        resources.ApplyResources(UltraGridColumn23.Header, "UltraGridColumn23.Header")
        UltraGridColumn23.Header.VisiblePosition = 3
        UltraGridColumn23.Width = 133
        UltraGridColumn23.ForceApplyResources = "Header"
        UltraGridColumn24.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance55, "Appearance55")
        Appearance55.ForceApplyResources = ""
        UltraGridColumn24.CellAppearance = Appearance55
        resources.ApplyResources(Appearance56, "Appearance56")
        Appearance56.ForceApplyResources = ""
        UltraGridColumn24.Header.Appearance = Appearance56
        resources.ApplyResources(UltraGridColumn24.Header, "UltraGridColumn24.Header")
        UltraGridColumn24.Header.VisiblePosition = 0
        UltraGridColumn24.Width = 104
        UltraGridColumn24.ForceApplyResources = "Header"
        UltraGridColumn25.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance57, "Appearance57")
        Appearance57.ForceApplyResources = ""
        UltraGridColumn25.CellAppearance = Appearance57
        resources.ApplyResources(Appearance58, "Appearance58")
        Appearance58.ForceApplyResources = ""
        UltraGridColumn25.Header.Appearance = Appearance58
        resources.ApplyResources(UltraGridColumn25.Header, "UltraGridColumn25.Header")
        UltraGridColumn25.Header.VisiblePosition = 2
        UltraGridColumn25.Width = 121
        UltraGridColumn25.ForceApplyResources = "Header"
        UltraGridColumn26.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance59, "Appearance59")
        Appearance59.ForceApplyResources = ""
        UltraGridColumn26.CellAppearance = Appearance59
        resources.ApplyResources(Appearance60, "Appearance60")
        Appearance60.ForceApplyResources = ""
        UltraGridColumn26.Header.Appearance = Appearance60
        resources.ApplyResources(UltraGridColumn26.Header, "UltraGridColumn26.Header")
        UltraGridColumn26.Header.VisiblePosition = 4
        UltraGridColumn26.Width = 129
        UltraGridColumn26.ForceApplyResources = "Header"
        UltraGridColumn27.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        UltraGridColumn27.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance61, "Appearance61")
        Appearance61.ForceApplyResources = ""
        UltraGridColumn27.CellAppearance = Appearance61
        resources.ApplyResources(Appearance62, "Appearance62")
        Appearance62.ForceApplyResources = ""
        UltraGridColumn27.Header.Appearance = Appearance62
        resources.ApplyResources(UltraGridColumn27.Header, "UltraGridColumn27.Header")
        UltraGridColumn27.Header.VisiblePosition = 1
        UltraGridColumn27.Width = 99
        UltraGridColumn27.ForceApplyResources = "Header"
        UltraGridColumn28.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance63, "Appearance63")
        Appearance63.ForceApplyResources = ""
        UltraGridColumn28.CellAppearance = Appearance63
        resources.ApplyResources(Appearance64, "Appearance64")
        Appearance64.ForceApplyResources = ""
        UltraGridColumn28.Header.Appearance = Appearance64
        resources.ApplyResources(UltraGridColumn28.Header, "UltraGridColumn28.Header")
        UltraGridColumn28.Header.VisiblePosition = 5
        UltraGridColumn28.Width = 133
        UltraGridColumn28.ForceApplyResources = "Header"
        UltraGridBand6.Columns.AddRange(New Object() {UltraGridColumn23, UltraGridColumn24, UltraGridColumn25, UltraGridColumn26, UltraGridColumn27, UltraGridColumn28})
        Me.grdDetail.DisplayLayout.BandsSerializer.Add(UltraGridBand5)
        Me.grdDetail.DisplayLayout.BandsSerializer.Add(UltraGridBand6)
        Appearance68.BackColor = System.Drawing.Color.Transparent
        resources.ApplyResources(Appearance68, "Appearance68")
        resources.ApplyResources(Appearance68.FontData, "Appearance68.FontData")
        Appearance68.ForceApplyResources = "|FontData"
        Me.grdDetail.DisplayLayout.Override.CardAreaAppearance = Appearance68
        Appearance69.BackColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Appearance69.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(112, Byte), Integer), CType(CType(111, Byte), Integer), CType(CType(145, Byte), Integer))
        Appearance69.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance69.FontData, "Appearance69.FontData")
        Appearance69.ForeColor = System.Drawing.Color.White
        Appearance69.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        resources.ApplyResources(Appearance69, "Appearance69")
        Appearance69.ForceApplyResources = "FontData|"
        Me.grdDetail.DisplayLayout.Override.HeaderAppearance = Appearance69
        Appearance70.BackColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Appearance70.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(112, Byte), Integer), CType(CType(111, Byte), Integer), CType(CType(145, Byte), Integer))
        Appearance70.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance70, "Appearance70")
        resources.ApplyResources(Appearance70.FontData, "Appearance70.FontData")
        Appearance70.ForceApplyResources = "|FontData"
        Me.grdDetail.DisplayLayout.Override.RowSelectorAppearance = Appearance70
        Appearance71.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Appearance71.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance71.ForeColor = System.Drawing.Color.Black
        resources.ApplyResources(Appearance71, "Appearance71")
        resources.ApplyResources(Appearance71.FontData, "Appearance71.FontData")
        Appearance71.ForceApplyResources = "|FontData"
        Me.grdDetail.DisplayLayout.Override.SelectedRowAppearance = Appearance71
        resources.ApplyResources(Me.grdDetail, "grdDetail")
        Me.grdDetail.Name = "grdDetail"
        '
        'dsDetail
        '
        UltraDataColumn18.DataType = GetType(Date)
        UltraDataColumn21.DataType = GetType(Date)
        UltraDataColumn23.DataType = GetType(Date)
        UltraDataBand3.Columns.AddRange(New Object() {UltraDataColumn18, UltraDataColumn19, UltraDataColumn20, UltraDataColumn21, UltraDataColumn22, UltraDataColumn23})
        Me.dsDetail.Band.ChildBands.AddRange(New Object() {UltraDataBand3})
        UltraDataColumn25.DataType = GetType(Integer)
        Me.dsDetail.Band.Columns.AddRange(New Object() {UltraDataColumn24, UltraDataColumn25})
        Me.dsDetail.Band.Key = "NewCust"
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.UltraLabel1)
        resources.ApplyResources(Me.Panel2, "Panel2")
        Me.Panel2.Name = "Panel2"
        '
        'UltraLabel1
        '
        Appearance72.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        resources.ApplyResources(Appearance72.FontData, "Appearance72.FontData")
        Appearance72.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
        resources.ApplyResources(Appearance72, "Appearance72")
        Appearance72.ForceApplyResources = "FontData|"
        Me.UltraLabel1.Appearance = Appearance72
        resources.ApplyResources(Me.UltraLabel1, "UltraLabel1")
        Me.UltraLabel1.Name = "UltraLabel1"
        '
        'Panel10
        '
        Me.Panel10.Controls.Add(Me.Panel11)
        resources.ApplyResources(Me.Panel10, "Panel10")
        Me.Panel10.Name = "Panel10"
        '
        'Panel11
        '
        Me.Panel11.Controls.Add(Me.lblClinicLabel)
        resources.ApplyResources(Me.Panel11, "Panel11")
        Me.Panel11.Name = "Panel11"
        '
        'lblClinicLabel
        '
        resources.ApplyResources(Appearance8, "Appearance8")
        resources.ApplyResources(Appearance8.FontData, "Appearance8.FontData")
        Appearance8.ForceApplyResources = "|FontData"
        Me.lblClinicLabel.Appearance = Appearance8
        resources.ApplyResources(Me.lblClinicLabel, "lblClinicLabel")
        Me.lblClinicLabel.Name = "lblClinicLabel"
        '
        'Panel12
        '
        Me.Panel12.Controls.Add(Me.btnSearch)
        Me.Panel12.Controls.Add(Me.Panel13)
        Me.Panel12.Controls.Add(Me.Panel14)
        Me.Panel12.Controls.Add(Me.Panel15)
        Me.Panel12.Controls.Add(Me.rbnScheduleMonth)
        Me.Panel12.Controls.Add(Me.rbnInqueryMonth)
        resources.ApplyResources(Me.Panel12, "Panel12")
        Me.Panel12.Name = "Panel12"
        '
        'btnSearch
        '
        Appearance1.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(255, Byte), Integer))
        Appearance1.Image = CType(resources.GetObject("Appearance1.Image"), Object)
        resources.ApplyResources(Appearance1, "Appearance1")
        resources.ApplyResources(Appearance1.FontData, "Appearance1.FontData")
        Appearance1.ForceApplyResources = "|FontData"
        Me.btnSearch.Appearance = Appearance1
        resources.ApplyResources(Me.btnSearch, "btnSearch")
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.UseOsThemes = Infragistics.Win.DefaultableBoolean.[False]
        '
        'Panel13
        '
        Me.Panel13.Controls.Add(Me.cboItemName)
        Me.Panel13.Controls.Add(Me.UltraLabel4)
        resources.ApplyResources(Me.Panel13, "Panel13")
        Me.Panel13.Name = "Panel13"
        '
        'cboItemName
        '
        resources.ApplyResources(Me.cboItemName, "cboItemName")
        Me.cboItemName.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        ValueListItem1.CheckState = System.Windows.Forms.CheckState.Checked
        ValueListItem1.DataValue = ""
        resources.ApplyResources(ValueListItem1, "ValueListItem1")
        ValueListItem1.ForceApplyResources = ""
        Me.cboItemName.Items.AddRange(New Infragistics.Win.ValueListItem() {ValueListItem1})
        Me.cboItemName.Name = "cboItemName"
        '
        'UltraLabel4
        '
        resources.ApplyResources(Appearance16, "Appearance16")
        resources.ApplyResources(Appearance16.FontData, "Appearance16.FontData")
        Appearance16.ForceApplyResources = "|FontData"
        Me.UltraLabel4.Appearance = Appearance16
        resources.ApplyResources(Me.UltraLabel4, "UltraLabel4")
        Me.UltraLabel4.Name = "UltraLabel4"
        '
        'Panel14
        '
        resources.ApplyResources(Me.Panel14, "Panel14")
        Me.Panel14.Name = "Panel14"
        '
        'Panel15
        '
        Me.Panel15.Controls.Add(Me.ucYM1)
        Me.Panel15.Controls.Add(Me.UltraLabel5)
        resources.ApplyResources(Me.Panel15, "Panel15")
        Me.Panel15.Name = "Panel15"
        '
        'ucYM1
        '
        Me.ucYM1.AllowNull = False
        Me.ucYM1.DataValue = New Date(2021, 10, 1, 0, 0, 0, 0)
        resources.ApplyResources(Me.ucYM1, "ucYM1")
        Me.ucYM1.Month = 10
        Me.ucYM1.Name = "ucYM1"
        Me.ucYM1.OpenFullPermission = False
        Me.ucYM1.PermissionType = BeautyDAL.BaseUserControl.enuPermissionType.Limited
        Me.ucYM1.SizeInPoints = 0!
        Me.ucYM1.Year = 2021
        '
        'UltraLabel5
        '
        resources.ApplyResources(Appearance6, "Appearance6")
        Appearance6.ForceApplyResources = ""
        Me.UltraLabel5.Appearance = Appearance6
        resources.ApplyResources(Me.UltraLabel5, "UltraLabel5")
        Me.UltraLabel5.Name = "UltraLabel5"
        '
        'rbnScheduleMonth
        '
        resources.ApplyResources(Me.rbnScheduleMonth, "rbnScheduleMonth")
        Me.rbnScheduleMonth.Name = "rbnScheduleMonth"
        Me.rbnScheduleMonth.UseVisualStyleBackColor = True
        '
        'rbnInqueryMonth
        '
        resources.ApplyResources(Me.rbnInqueryMonth, "rbnInqueryMonth")
        Me.rbnInqueryMonth.Checked = True
        Me.rbnInqueryMonth.Name = "rbnInqueryMonth"
        Me.rbnInqueryMonth.TabStop = True
        Me.rbnInqueryMonth.UseVisualStyleBackColor = True
        '
        'dsCustDist
        '
        UltraDataColumn27.DataType = GetType(Integer)
        UltraDataColumn28.DataType = GetType(Integer)
        UltraDataColumn29.DataType = GetType(Integer)
        UltraDataColumn30.DataType = GetType(Integer)
        UltraDataColumn31.DataType = GetType(Integer)
        Me.dsCustDist.Band.Columns.AddRange(New Object() {UltraDataColumn26, UltraDataColumn27, UltraDataColumn28, UltraDataColumn29, UltraDataColumn30, UltraDataColumn31})
        Me.dsCustDist.Band.Key = "NewCust"
        '
        'frm匯入客戶來源_Fill_Panel
        '
        '
        'frm匯入客戶來源_Fill_Panel.ClientArea
        '
        Me.frm匯入客戶來源_Fill_Panel.ClientArea.Controls.Add(Me.tabCtrl)
        Me.frm匯入客戶來源_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        resources.ApplyResources(Me.frm匯入客戶來源_Fill_Panel, "frm匯入客戶來源_Fill_Panel")
        Me.frm匯入客戶來源_Fill_Panel.Name = "frm匯入客戶來源_Fill_Panel"
        '
        'tabCtrl
        '
        resources.ApplyResources(Appearance2.FontData, "Appearance2.FontData")
        resources.ApplyResources(Appearance2, "Appearance2")
        Appearance2.ForceApplyResources = "FontData|"
        Me.tabCtrl.Appearance = Appearance2
        Me.tabCtrl.Controls.Add(Me.UltraTabSharedControlsPage1)
        Me.tabCtrl.Controls.Add(Me.UltraTabPageControl2)
        resources.ApplyResources(Me.tabCtrl, "tabCtrl")
        Me.tabCtrl.Name = "tabCtrl"
        Me.tabCtrl.SharedControlsPage = Me.UltraTabSharedControlsPage1
        Me.tabCtrl.TabButtonStyle = Infragistics.Win.UIElementButtonStyle.PopupSoft
        Appearance3.BackColor = System.Drawing.Color.DarkKhaki
        resources.ApplyResources(Appearance3.FontData, "Appearance3.FontData")
        resources.ApplyResources(Appearance3, "Appearance3")
        Appearance3.ForceApplyResources = "FontData|"
        Me.tabCtrl.TabHeaderAreaAppearance = Appearance3
        Appearance5.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        resources.ApplyResources(Appearance5.FontData, "Appearance5.FontData")
        resources.ApplyResources(Appearance5, "Appearance5")
        Appearance5.ForceApplyResources = "FontData|"
        UltraTab2.ActiveAppearance = Appearance5
        UltraTab2.Key = "ClinicStat"
        UltraTab2.TabPage = Me.UltraTabPageControl2
        resources.ApplyResources(UltraTab2, "UltraTab2")
        UltraTab2.ForceApplyResources = ""
        Me.tabCtrl.Tabs.AddRange(New Infragistics.Win.UltraWinTabControl.UltraTab() {UltraTab2})
        '
        'UltraTabSharedControlsPage1
        '
        resources.ApplyResources(Me.UltraTabSharedControlsPage1, "UltraTabSharedControlsPage1")
        Me.UltraTabSharedControlsPage1.Name = "UltraTabSharedControlsPage1"
        '
        'dsInqueryDetail
        '
        UltraDataColumn32.DataType = GetType(Date)
        UltraDataColumn33.DataType = GetType(Integer)
        Me.dsInqueryDetail.Band.Columns.AddRange(New Object() {UltraDataColumn32, UltraDataColumn33, UltraDataColumn34})
        Me.dsInqueryDetail.Band.Key = "Detail"
        '
        'dsDistDetail
        '
        UltraDataColumn37.DataType = GetType(Date)
        UltraDataColumn38.DataType = GetType(Integer)
        Me.dsDistDetail.Band.Columns.AddRange(New Object() {UltraDataColumn35, UltraDataColumn36, UltraDataColumn37, UltraDataColumn38, UltraDataColumn39})
        Me.dsDistDetail.Band.Key = "Dist"
        '
        'UltraToolbarsManager1
        '
        Me.UltraToolbarsManager1.DesignerFlags = 1
        Me.UltraToolbarsManager1.DockWithinContainer = Me
        Me.UltraToolbarsManager1.DockWithinContainerBaseType = GetType(System.Windows.Forms.Form)
        Me.UltraToolbarsManager1.ShowFullMenusDelay = 500
        UltraToolbar1.DockedColumn = 0
        UltraToolbar1.DockedRow = 0
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1, ButtonTool5, ButtonTool2})
        resources.ApplyResources(Appearance22.FontData, "Appearance22.FontData")
        resources.ApplyResources(Appearance22, "Appearance22")
        Appearance22.ForceApplyResources = "FontData|"
        UltraToolbar1.Settings.Appearance = Appearance22
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
        Appearance11.Image = CType(resources.GetObject("Appearance11.Image"), Object)
        resources.ApplyResources(Appearance11, "Appearance11")
        resources.ApplyResources(Appearance11.FontData, "Appearance11.FontData")
        Appearance11.ForceApplyResources = "|FontData"
        ButtonTool3.SharedPropsInternal.AppearancesSmall.Appearance = Appearance11
        resources.ApplyResources(ButtonTool3.SharedPropsInternal, "ButtonTool3.SharedPropsInternal")
        ButtonTool3.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool3.ForceApplyResources = "SharedPropsInternal"
        Appearance12.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Appearance12.Image = CType(resources.GetObject("Appearance12.Image"), Object)
        resources.ApplyResources(Appearance12, "Appearance12")
        resources.ApplyResources(Appearance12.FontData, "Appearance12.FontData")
        Appearance12.ForceApplyResources = "|FontData"
        ButtonTool4.SharedPropsInternal.AppearancesSmall.Appearance = Appearance12
        resources.ApplyResources(ButtonTool4.SharedPropsInternal, "ButtonTool4.SharedPropsInternal")
        ButtonTool4.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool4.ForceApplyResources = "SharedPropsInternal"
        Appearance25.Image = CType(resources.GetObject("Appearance25.Image"), Object)
        resources.ApplyResources(Appearance25.FontData, "Appearance25.FontData")
        resources.ApplyResources(Appearance25, "Appearance25")
        Appearance25.ForceApplyResources = "FontData|"
        ButtonTool6.SharedPropsInternal.AppearancesSmall.Appearance = Appearance25
        resources.ApplyResources(ButtonTool6.SharedPropsInternal, "ButtonTool6.SharedPropsInternal")
        ButtonTool6.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool6.SharedPropsInternal.Visible = False
        ButtonTool6.ForceApplyResources = "SharedPropsInternal"
        Appearance29.Image = CType(resources.GetObject("Appearance29.Image"), Object)
        resources.ApplyResources(Appearance29.FontData, "Appearance29.FontData")
        resources.ApplyResources(Appearance29, "Appearance29")
        Appearance29.ForceApplyResources = "FontData|"
        ButtonTool7.SharedPropsInternal.AppearancesSmall.Appearance = Appearance29
        resources.ApplyResources(ButtonTool7.SharedPropsInternal, "ButtonTool7.SharedPropsInternal")
        ButtonTool7.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool7.ForceApplyResources = "SharedPropsInternal"
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool3, ButtonTool4, ButtonTool6, ButtonTool7})
        '
        '_frm匯入客戶來源_Toolbars_Dock_Area_Left
        '
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Left.BackColor = System.Drawing.SystemColors.Control
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frm匯入客戶來源_Toolbars_Dock_Area_Left, "_frm匯入客戶來源_Toolbars_Dock_Area_Left")
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Left.Name = "_frm匯入客戶來源_Toolbars_Dock_Area_Left"
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frm匯入客戶來源_Toolbars_Dock_Area_Right
        '
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Right.BackColor = System.Drawing.SystemColors.Control
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frm匯入客戶來源_Toolbars_Dock_Area_Right, "_frm匯入客戶來源_Toolbars_Dock_Area_Right")
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Right.Name = "_frm匯入客戶來源_Toolbars_Dock_Area_Right"
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frm匯入客戶來源_Toolbars_Dock_Area_Top
        '
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Top.BackColor = System.Drawing.SystemColors.Control
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frm匯入客戶來源_Toolbars_Dock_Area_Top, "_frm匯入客戶來源_Toolbars_Dock_Area_Top")
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Top.Name = "_frm匯入客戶來源_Toolbars_Dock_Area_Top"
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frm匯入客戶來源_Toolbars_Dock_Area_Bottom
        '
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.SystemColors.Control
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frm匯入客戶來源_Toolbars_Dock_Area_Bottom, "_frm匯入客戶來源_Toolbars_Dock_Area_Bottom")
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Bottom.Name = "_frm匯入客戶來源_Toolbars_Dock_Area_Bottom"
        Me._frm匯入客戶來源_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'bwInitLoad
        '
        '
        'bwLoad
        '
        '
        'bwUpdate
        '
        '
        'bwDeleteDailyInquery
        '
        '
        'bwInitialInquery
        '
        '
        'bwLoadDist
        '
        '
        'bwUpdateDist
        '
        '
        'bwLoad_1
        '
        '
        'ImageList1
        '
        Me.ImageList1.ImageStream = CType(resources.GetObject("ImageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.ImageList1.TransparentColor = System.Drawing.Color.Transparent
        Me.ImageList1.Images.SetKeyName(0, "Edit")
        Me.ImageList1.Images.SetKeyName(1, "Ok")
        Me.ImageList1.Images.SetKeyName(2, "Delete")
        '
        'frm配客資料比對
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.frm匯入客戶來源_Fill_Panel)
        Me.Controls.Add(Me._frm匯入客戶來源_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._frm匯入客戶來源_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._frm匯入客戶來源_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me._frm匯入客戶來源_Toolbars_Dock_Area_Top)
        Me.KeyPreview = True
        Me.Name = "frm配客資料比對"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.UltraTabPageControl2.ResumeLayout(False)
        Me.Panel8.ResumeLayout(False)
        Me.Panel9.ResumeLayout(False)
        Me.pnlReview.ResumeLayout(False)
        CType(Me.grdReview, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsReview, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel5.ResumeLayout(False)
        Me.pnlPending.ResumeLayout(False)
        CType(Me.grdPending, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsPending, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel4.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        CType(Me.grdDetail, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsDetail, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        Me.Panel10.ResumeLayout(False)
        Me.Panel11.ResumeLayout(False)
        Me.Panel12.ResumeLayout(False)
        Me.Panel12.PerformLayout()
        Me.Panel13.ResumeLayout(False)
        CType(Me.cboItemName, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel15.ResumeLayout(False)
        CType(Me.dsCustDist, System.ComponentModel.ISupportInitialize).EndInit()
        Me.frm匯入客戶來源_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.frm匯入客戶來源_Fill_Panel.ResumeLayout(False)
        CType(Me.tabCtrl, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tabCtrl.ResumeLayout(False)
        CType(Me.dsInqueryDetail, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsDistDetail, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents frm匯入客戶來源_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents _frm匯入客戶來源_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frm匯入客戶來源_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frm匯入客戶來源_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frm匯入客戶來源_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents bwInitLoad As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwLoad As System.ComponentModel.BackgroundWorker
    Friend WithEvents dsCustDist As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents lblTotalCount As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents bwUpdate As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwDeleteDailyInquery As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwInitialInquery As System.ComponentModel.BackgroundWorker
    Friend WithEvents dsInqueryDetail As UltraDataSource
    Friend WithEvents dsDistDetail As UltraDataSource
    Friend WithEvents bwLoadDist As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwUpdateDist As System.ComponentModel.BackgroundWorker
    Friend WithEvents tabCtrl As Infragistics.Win.UltraWinTabControl.UltraTabControl
    Friend WithEvents UltraTabSharedControlsPage1 As Infragistics.Win.UltraWinTabControl.UltraTabSharedControlsPage
    Friend WithEvents UltraTabPageControl2 As Infragistics.Win.UltraWinTabControl.UltraTabPageControl
    Friend WithEvents Panel8 As Panel
    Friend WithEvents Panel9 As Panel
    Friend WithEvents grdDetail As UltraGrid
    Friend WithEvents Panel10 As Panel
    Friend WithEvents Panel11 As Panel
    Friend WithEvents lblClinicLabel As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel12 As Panel
    Friend WithEvents btnSearch As Infragistics.Win.Misc.UltraButton
    Friend WithEvents Panel13 As Panel
    Friend WithEvents cboItemName As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel4 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel14 As Panel
    Friend WithEvents Panel15 As Panel
    Friend WithEvents ucYM1 As ucYearMonth
    Friend WithEvents UltraLabel5 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents dsDetail As UltraDataSource
    Friend WithEvents bwLoad_1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents rbnScheduleMonth As RadioButton
    Friend WithEvents rbnInqueryMonth As RadioButton
    Friend WithEvents ImageList1 As ImageList
    Friend WithEvents UltraSplitter1 As Infragistics.Win.Misc.UltraSplitter
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents pnlPending As Panel
    Friend WithEvents grdPending As UltraGrid
    Friend WithEvents Panel4 As Panel
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents dsPending As UltraDataSource
    Friend WithEvents UltraSplitter2 As Infragistics.Win.Misc.UltraSplitter
    Friend WithEvents pnlReview As Panel
    Friend WithEvents grdReview As UltraGrid
    Friend WithEvents Panel5 As Panel
    Friend WithEvents UltraLabel3 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents dsReview As UltraDataSource
End Class
