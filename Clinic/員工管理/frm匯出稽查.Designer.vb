<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm匯出稽查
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm匯出稽查))
        Dim Appearance35 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
        Dim UltraGridColumn1 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("AppName")
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn2 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("EmpId")
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn3 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("EmpName")
        Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn4 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("MachineName")
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn5 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("MachineIp")
        Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn6 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("PermissionType")
        Dim Appearance21 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance22 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn7 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("AccessStatus")
        Dim Appearance23 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance24 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn8 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("AccessDateTime")
        Dim Appearance25 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance26 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn9 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Comment")
        Dim Appearance30 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance31 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance34 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance18 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance19 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance20 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("AppName")
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("EmpId")
        Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("EmpName")
        Dim UltraDataColumn4 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("MachineName")
        Dim UltraDataColumn5 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("MachineIp")
        Dim UltraDataColumn6 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("PermissionType")
        Dim UltraDataColumn7 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("AccessStatus")
        Dim UltraDataColumn8 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("AccessDateTime")
        Dim UltraDataColumn9 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("Comment")
        Dim Appearance32 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance28 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance29 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ValueListItem1 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem2 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem3 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem4 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem5 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim Appearance33 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance27 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance63 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand2 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("NewCust", -1)
        Dim UltraGridColumn10 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("PaymentDate")
        Dim Appearance36 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance37 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn11 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("CustName")
        Dim Appearance38 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance39 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn12 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Amount")
        Dim Appearance40 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance42 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn13 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("OrderNum")
        Dim Appearance43 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance44 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn14 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("NotMatched")
        Dim Appearance45 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance48 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn15 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Action")
        Dim Appearance49 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance50 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn16 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Comment")
        Dim Appearance51 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance52 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn17 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("IsChecked")
        Dim UltraGridColumn18 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("RowNum")
        Dim Appearance53 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance54 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance55 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings1 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "Amount", 2, True, "NewCust", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "Amount", 2, True)
        Dim Appearance57 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance61 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance83 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance84 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance85 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance86 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn10 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("PaymentDate")
        Dim UltraDataColumn11 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("CustName")
        Dim UltraDataColumn12 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("Amount")
        Dim UltraDataColumn13 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("OrderNum")
        Dim UltraDataColumn14 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("NotMatched")
        Dim UltraDataColumn15 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("Action")
        Dim UltraDataColumn16 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("Comment")
        Dim UltraDataColumn17 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("IsChecked")
        Dim UltraDataColumn18 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("RowNum")
        Dim Appearance87 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance58 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance88 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance89 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance90 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance91 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance92 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance93 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand3 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("NewCust", -1)
        Dim UltraGridColumn19 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("OrderDate")
        Dim Appearance62 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance64 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn20 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("OrderNum")
        Dim Appearance65 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance66 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn21 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("CustName")
        Dim Appearance67 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance68 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn22 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("PaymentType")
        Dim Appearance69 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance70 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn23 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Amount")
        Dim Appearance71 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance72 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn24 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("PayEmpName")
        Dim Appearance73 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn25 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("CreateDate")
        Dim Appearance74 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn26 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("IsChecked")
        Dim UltraGridColumn27 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("RowNum")
        Dim Appearance75 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance76 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn28 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("OrderEmpName")
        Dim Appearance77 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance78 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings2 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "Amount", 4, True, "NewCust", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "Amount", 4, True)
        Dim Appearance79 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance80 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance10 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn19 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("OrderDate")
        Dim UltraDataColumn20 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("OrderNum")
        Dim UltraDataColumn21 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("CustName")
        Dim UltraDataColumn22 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("PaymentType")
        Dim UltraDataColumn23 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("Amount")
        Dim UltraDataColumn24 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("PayEmpName")
        Dim UltraDataColumn25 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("CreateDate")
        Dim UltraDataColumn26 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("IsChecked")
        Dim UltraDataColumn27 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("RowNum")
        Dim UltraDataColumn28 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("OrderEmpName")
        Dim Appearance59 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance81 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance56 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance60 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance41 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraTab1 As Infragistics.Win.UltraWinTabControl.UltraTab = New Infragistics.Win.UltraWinTabControl.UltraTab()
        Dim UltraTab2 As Infragistics.Win.UltraWinTabControl.UltraTab = New Infragistics.Win.UltraWinTabControl.UltraTab()
        Dim UltraTab3 As Infragistics.Win.UltraWinTabControl.UltraTab = New Infragistics.Win.UltraWinTabControl.UltraTab()
        Dim Appearance46 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("UltraToolbar1")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("關閉")
        Dim ButtonTool3 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("稽查工具")
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("關閉")
        Dim Appearance47 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool4 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("稽查工具")
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.UltraTabPageControl1 = New Infragistics.Win.UltraWinTabControl.UltraTabPageControl()
        Me.grdResult = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsLog = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnLoad = New Infragistics.Win.Misc.UltraButton()
        Me.txtApplicationName = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel4 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtUserName = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.cboAction = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel()
        Me.dteDateEnd = New Infragistics.Win.UltraWinEditors.UltraDateTimeEditor()
        Me.dteDateFrom = New Infragistics.Win.UltraWinEditors.UltraDateTimeEditor()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraTabPageControl2 = New Infragistics.Win.UltraWinTabControl.UltraTabPageControl()
        Me.grdReviewFilter = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsReviewFilter = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.btnExecDelPay = New Infragistics.Win.Misc.UltraButton()
        Me.btnDelete = New Infragistics.Win.Misc.UltraButton()
        Me.UltraLabel8 = New Infragistics.Win.Misc.UltraLabel()
        Me.btnSearch = New Infragistics.Win.Misc.UltraButton()
        Me.pnlOrder = New System.Windows.Forms.Panel()
        Me.txtOrderNum = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel5 = New Infragistics.Win.Misc.UltraLabel()
        Me.pnlDate = New System.Windows.Forms.Panel()
        Me.dteYrMon = New Clinic13.ucYearMonth()
        Me.UltraLabel6 = New Infragistics.Win.Misc.UltraLabel()
        Me.rbnSpecificDate = New System.Windows.Forms.RadioButton()
        Me.rbnDate = New System.Windows.Forms.RadioButton()
        Me.UltraLabel7 = New Infragistics.Win.Misc.UltraLabel()
        Me.btnSave = New Infragistics.Win.Misc.UltraButton()
        Me.btnPreview = New Infragistics.Win.Misc.UltraButton()
        Me.UltraTabPageControl3 = New Infragistics.Win.UltraWinTabControl.UltraTabPageControl()
        Me.grdDelPay = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsDelPay = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.btnRestore = New Infragistics.Win.Misc.UltraButton()
        Me.UltraLabel9 = New Infragistics.Win.Misc.UltraLabel()
        Me.btnLoadDelPay = New Infragistics.Win.Misc.UltraButton()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.txtOrderNumDelPay = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel10 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.dtpYrMnDelPay = New Clinic13.ucYearMonth()
        Me.rbnOrderDate = New System.Windows.Forms.RadioButton()
        Me.rbnPayDate = New System.Windows.Forms.RadioButton()
        Me.rbnNoDate = New System.Windows.Forms.RadioButton()
        Me.UltraLabel12 = New Infragistics.Win.Misc.UltraLabel()
        Me.frm使用者登入查詢_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        Me.UltraTabControl1 = New Infragistics.Win.UltraWinTabControl.UltraTabControl()
        Me.UltraTabSharedControlsPage1 = New Infragistics.Win.UltraWinTabControl.UltraTabSharedControlsPage()
        Me._frm使用者登入查詢_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me._frm使用者登入查詢_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frm使用者登入查詢_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frm使用者登入查詢_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.bwLoad = New System.ComponentModel.BackgroundWorker()
        Me.bwImport = New System.ComponentModel.BackgroundWorker()
        Me.bwParsing = New System.ComponentModel.BackgroundWorker()
        Me.bwUpdateImport = New System.ComponentModel.BackgroundWorker()
        Me.bwSearch = New System.ComponentModel.BackgroundWorker()
        Me.bwLoadDelPay = New System.ComponentModel.BackgroundWorker()
        Me.bwRestoreDelPay = New System.ComponentModel.BackgroundWorker()
        Me.bwExecDelPay = New System.ComponentModel.BackgroundWorker()
        Me.chkNonworkTime = New Infragistics.Win.UltraWinEditors.UltraCheckEditor()
        Me.UltraLabel11 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraTabPageControl1.SuspendLayout()
        CType(Me.grdResult, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsLog, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.txtApplicationName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtUserName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cboAction, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dteDateEnd, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dteDateFrom, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.UltraTabPageControl2.SuspendLayout()
        CType(Me.grdReviewFilter, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsReviewFilter, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        Me.pnlOrder.SuspendLayout()
        CType(Me.txtOrderNum, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlDate.SuspendLayout()
        Me.UltraTabPageControl3.SuspendLayout()
        CType(Me.grdDelPay, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsDelPay, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel3.SuspendLayout()
        Me.Panel4.SuspendLayout()
        CType(Me.txtOrderNumDelPay, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel5.SuspendLayout()
        Me.frm使用者登入查詢_Fill_Panel.ClientArea.SuspendLayout()
        Me.frm使用者登入查詢_Fill_Panel.SuspendLayout()
        CType(Me.UltraTabControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.UltraTabControl1.SuspendLayout()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.chkNonworkTime, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'UltraTabPageControl1
        '
        Me.UltraTabPageControl1.Controls.Add(Me.grdResult)
        Me.UltraTabPageControl1.Controls.Add(Me.Panel1)
        resources.ApplyResources(Me.UltraTabPageControl1, "UltraTabPageControl1")
        Me.UltraTabPageControl1.Name = "UltraTabPageControl1"
        '
        'grdResult
        '
        Me.grdResult.DataSource = Me.dsLog
        Appearance35.BackColor = System.Drawing.Color.White
        resources.ApplyResources(Appearance35, "Appearance35")
        resources.ApplyResources(Appearance35.FontData, "Appearance35.FontData")
        Appearance35.ForceApplyResources = "|FontData"
        Me.grdResult.DisplayLayout.Appearance = Appearance35
        resources.ApplyResources(Appearance2.FontData, "Appearance2.FontData")
        resources.ApplyResources(Appearance2, "Appearance2")
        Appearance2.ForceApplyResources = "FontData|"
        UltraGridColumn1.CellAppearance = Appearance2
        resources.ApplyResources(Appearance4.FontData, "Appearance4.FontData")
        resources.ApplyResources(Appearance4, "Appearance4")
        Appearance4.ForceApplyResources = "FontData|"
        UltraGridColumn1.Header.Appearance = Appearance4
        resources.ApplyResources(UltraGridColumn1.Header, "UltraGridColumn1.Header")
        UltraGridColumn1.Header.VisiblePosition = 1
        UltraGridColumn1.Width = 182
        UltraGridColumn1.ForceApplyResources = "Header"
        resources.ApplyResources(Appearance5.FontData, "Appearance5.FontData")
        resources.ApplyResources(Appearance5, "Appearance5")
        Appearance5.ForceApplyResources = "FontData|"
        UltraGridColumn2.CellAppearance = Appearance5
        resources.ApplyResources(Appearance6.FontData, "Appearance6.FontData")
        resources.ApplyResources(Appearance6, "Appearance6")
        Appearance6.ForceApplyResources = "FontData|"
        UltraGridColumn2.Header.Appearance = Appearance6
        resources.ApplyResources(UltraGridColumn2.Header, "UltraGridColumn2.Header")
        UltraGridColumn2.Header.VisiblePosition = 2
        UltraGridColumn2.Width = 94
        UltraGridColumn2.ForceApplyResources = "Header"
        resources.ApplyResources(Appearance7.FontData, "Appearance7.FontData")
        resources.ApplyResources(Appearance7, "Appearance7")
        Appearance7.ForceApplyResources = "FontData|"
        UltraGridColumn3.CellAppearance = Appearance7
        resources.ApplyResources(Appearance8.FontData, "Appearance8.FontData")
        resources.ApplyResources(Appearance8, "Appearance8")
        Appearance8.ForceApplyResources = "FontData|"
        UltraGridColumn3.Header.Appearance = Appearance8
        resources.ApplyResources(UltraGridColumn3.Header, "UltraGridColumn3.Header")
        UltraGridColumn3.Header.VisiblePosition = 3
        UltraGridColumn3.Width = 91
        UltraGridColumn3.ForceApplyResources = "Header"
        UltraGridColumn4.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance11.FontData, "Appearance11.FontData")
        resources.ApplyResources(Appearance11, "Appearance11")
        Appearance11.ForceApplyResources = "FontData|"
        UltraGridColumn4.CellAppearance = Appearance11
        resources.ApplyResources(Appearance12.FontData, "Appearance12.FontData")
        resources.ApplyResources(Appearance12, "Appearance12")
        Appearance12.ForceApplyResources = "FontData|"
        UltraGridColumn4.Header.Appearance = Appearance12
        resources.ApplyResources(UltraGridColumn4.Header, "UltraGridColumn4.Header")
        UltraGridColumn4.Header.VisiblePosition = 5
        UltraGridColumn4.Width = 142
        UltraGridColumn4.ForceApplyResources = "Header"
        UltraGridColumn5.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance16.FontData, "Appearance16.FontData")
        resources.ApplyResources(Appearance16, "Appearance16")
        Appearance16.ForceApplyResources = "FontData|"
        UltraGridColumn5.CellAppearance = Appearance16
        resources.ApplyResources(Appearance17.FontData, "Appearance17.FontData")
        resources.ApplyResources(Appearance17, "Appearance17")
        Appearance17.ForceApplyResources = "FontData|"
        UltraGridColumn5.Header.Appearance = Appearance17
        resources.ApplyResources(UltraGridColumn5.Header, "UltraGridColumn5.Header")
        UltraGridColumn5.Header.VisiblePosition = 6
        UltraGridColumn5.Width = 203
        UltraGridColumn5.ForceApplyResources = "Header"
        UltraGridColumn6.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance21.FontData, "Appearance21.FontData")
        resources.ApplyResources(Appearance21, "Appearance21")
        Appearance21.ForceApplyResources = "FontData|"
        UltraGridColumn6.CellAppearance = Appearance21
        resources.ApplyResources(Appearance22.FontData, "Appearance22.FontData")
        resources.ApplyResources(Appearance22, "Appearance22")
        Appearance22.ForceApplyResources = "FontData|"
        UltraGridColumn6.Header.Appearance = Appearance22
        resources.ApplyResources(UltraGridColumn6.Header, "UltraGridColumn6.Header")
        UltraGridColumn6.Header.VisiblePosition = 4
        UltraGridColumn6.Width = 89
        UltraGridColumn6.ForceApplyResources = "Header"
        resources.ApplyResources(Appearance23.FontData, "Appearance23.FontData")
        resources.ApplyResources(Appearance23, "Appearance23")
        Appearance23.ForceApplyResources = "FontData|"
        UltraGridColumn7.CellAppearance = Appearance23
        resources.ApplyResources(Appearance24.FontData, "Appearance24.FontData")
        resources.ApplyResources(Appearance24, "Appearance24")
        Appearance24.ForceApplyResources = "FontData|"
        UltraGridColumn7.Header.Appearance = Appearance24
        resources.ApplyResources(UltraGridColumn7.Header, "UltraGridColumn7.Header")
        UltraGridColumn7.Header.VisiblePosition = 7
        UltraGridColumn7.Width = 142
        UltraGridColumn7.ForceApplyResources = "Header"
        UltraGridColumn8.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance25.FontData, "Appearance25.FontData")
        resources.ApplyResources(Appearance25, "Appearance25")
        Appearance25.ForceApplyResources = "FontData|"
        UltraGridColumn8.CellAppearance = Appearance25
        resources.ApplyResources(Appearance26.FontData, "Appearance26.FontData")
        resources.ApplyResources(Appearance26, "Appearance26")
        Appearance26.ForceApplyResources = "FontData|"
        UltraGridColumn8.Header.Appearance = Appearance26
        resources.ApplyResources(UltraGridColumn8.Header, "UltraGridColumn8.Header")
        UltraGridColumn8.Header.VisiblePosition = 0
        resources.ApplyResources(UltraGridColumn8, "UltraGridColumn8")
        UltraGridColumn8.Width = 230
        UltraGridColumn8.ForceApplyResources = "Header|"
        resources.ApplyResources(Appearance30.FontData, "Appearance30.FontData")
        resources.ApplyResources(Appearance30, "Appearance30")
        Appearance30.ForceApplyResources = "FontData|"
        UltraGridColumn9.CellAppearance = Appearance30
        resources.ApplyResources(Appearance31.FontData, "Appearance31.FontData")
        resources.ApplyResources(Appearance31, "Appearance31")
        Appearance31.ForceApplyResources = "FontData|"
        UltraGridColumn9.Header.Appearance = Appearance31
        resources.ApplyResources(UltraGridColumn9.Header, "UltraGridColumn9.Header")
        UltraGridColumn9.Header.VisiblePosition = 8
        UltraGridColumn9.Width = 271
        UltraGridColumn9.ForceApplyResources = "Header"
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn1, UltraGridColumn2, UltraGridColumn3, UltraGridColumn4, UltraGridColumn5, UltraGridColumn6, UltraGridColumn7, UltraGridColumn8, UltraGridColumn9})
        UltraGridBand1.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        UltraGridBand1.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Appearance34.BackColor = System.Drawing.Color.Transparent
        resources.ApplyResources(Appearance34, "Appearance34")
        resources.ApplyResources(Appearance34.FontData, "Appearance34.FontData")
        Appearance34.ForceApplyResources = "|FontData"
        Me.grdResult.DisplayLayout.Override.CardAreaAppearance = Appearance34
        Appearance18.BackColor = System.Drawing.Color.FromArgb(CType(CType(175, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(130, Byte), Integer))
        Appearance18.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer), CType(CType(68, Byte), Integer))
        Appearance18.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance18.FontData, "Appearance18.FontData")
        Appearance18.ForeColor = System.Drawing.Color.White
        Appearance18.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        resources.ApplyResources(Appearance18, "Appearance18")
        Appearance18.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.HeaderAppearance = Appearance18
        Appearance19.BackColor = System.Drawing.Color.FromArgb(CType(CType(175, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(130, Byte), Integer))
        Appearance19.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer), CType(CType(68, Byte), Integer))
        Appearance19.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance19, "Appearance19")
        resources.ApplyResources(Appearance19.FontData, "Appearance19.FontData")
        Appearance19.ForceApplyResources = "|FontData"
        Me.grdResult.DisplayLayout.Override.RowSelectorAppearance = Appearance19
        Appearance20.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Appearance20.ForeColor = System.Drawing.Color.Black
        resources.ApplyResources(Appearance20, "Appearance20")
        resources.ApplyResources(Appearance20.FontData, "Appearance20.FontData")
        Appearance20.ForceApplyResources = "|FontData"
        Me.grdResult.DisplayLayout.Override.SelectedRowAppearance = Appearance20
        resources.ApplyResources(Me.grdResult, "grdResult")
        Me.grdResult.Name = "grdResult"
        '
        'dsLog
        '
        UltraDataColumn8.DataType = GetType(Date)
        Me.dsLog.Band.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3, UltraDataColumn4, UltraDataColumn5, UltraDataColumn6, UltraDataColumn7, UltraDataColumn8, UltraDataColumn9})
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.chkNonworkTime)
        Me.Panel1.Controls.Add(Me.UltraLabel11)
        Me.Panel1.Controls.Add(Me.btnLoad)
        Me.Panel1.Controls.Add(Me.txtApplicationName)
        Me.Panel1.Controls.Add(Me.UltraLabel4)
        Me.Panel1.Controls.Add(Me.txtUserName)
        Me.Panel1.Controls.Add(Me.UltraLabel2)
        Me.Panel1.Controls.Add(Me.cboAction)
        Me.Panel1.Controls.Add(Me.UltraLabel3)
        Me.Panel1.Controls.Add(Me.dteDateEnd)
        Me.Panel1.Controls.Add(Me.dteDateFrom)
        Me.Panel1.Controls.Add(Me.UltraLabel1)
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Name = "Panel1"
        '
        'btnLoad
        '
        resources.ApplyResources(Appearance32.FontData, "Appearance32.FontData")
        resources.ApplyResources(Appearance32, "Appearance32")
        Appearance32.ForceApplyResources = "FontData|"
        Me.btnLoad.Appearance = Appearance32
        resources.ApplyResources(Me.btnLoad, "btnLoad")
        Me.btnLoad.Name = "btnLoad"
        '
        'txtApplicationName
        '
        resources.ApplyResources(Me.txtApplicationName, "txtApplicationName")
        Me.txtApplicationName.Name = "txtApplicationName"
        '
        'UltraLabel4
        '
        resources.ApplyResources(Appearance28, "Appearance28")
        resources.ApplyResources(Appearance28.FontData, "Appearance28.FontData")
        Appearance28.ForceApplyResources = "|FontData"
        Me.UltraLabel4.Appearance = Appearance28
        resources.ApplyResources(Me.UltraLabel4, "UltraLabel4")
        Me.UltraLabel4.Name = "UltraLabel4"
        '
        'txtUserName
        '
        resources.ApplyResources(Me.txtUserName, "txtUserName")
        Me.txtUserName.Name = "txtUserName"
        '
        'UltraLabel2
        '
        resources.ApplyResources(Appearance29, "Appearance29")
        resources.ApplyResources(Appearance29.FontData, "Appearance29.FontData")
        Appearance29.ForceApplyResources = "|FontData"
        Me.UltraLabel2.Appearance = Appearance29
        resources.ApplyResources(Me.UltraLabel2, "UltraLabel2")
        Me.UltraLabel2.Name = "UltraLabel2"
        '
        'cboAction
        '
        resources.ApplyResources(Me.cboAction, "cboAction")
        Me.cboAction.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        ValueListItem1.CheckState = System.Windows.Forms.CheckState.Checked
        ValueListItem1.DataValue = ""
        resources.ApplyResources(ValueListItem1, "ValueListItem1")
        ValueListItem1.ForceApplyResources = ""
        ValueListItem2.DataValue = "使用"
        resources.ApplyResources(ValueListItem2, "ValueListItem2")
        ValueListItem2.ForceApplyResources = ""
        ValueListItem3.DataValue = "檢視"
        resources.ApplyResources(ValueListItem3, "ValueListItem3")
        ValueListItem3.ForceApplyResources = ""
        ValueListItem4.DataValue = "列印"
        resources.ApplyResources(ValueListItem4, "ValueListItem4")
        ValueListItem4.ForceApplyResources = ""
        ValueListItem5.DataValue = "匯出"
        resources.ApplyResources(ValueListItem5, "ValueListItem5")
        ValueListItem5.ForceApplyResources = ""
        Me.cboAction.Items.AddRange(New Infragistics.Win.ValueListItem() {ValueListItem1, ValueListItem2, ValueListItem3, ValueListItem4, ValueListItem5})
        Me.cboAction.Name = "cboAction"
        '
        'UltraLabel3
        '
        resources.ApplyResources(Appearance33, "Appearance33")
        resources.ApplyResources(Appearance33.FontData, "Appearance33.FontData")
        Appearance33.ForceApplyResources = "|FontData"
        Me.UltraLabel3.Appearance = Appearance33
        resources.ApplyResources(Me.UltraLabel3, "UltraLabel3")
        Me.UltraLabel3.Name = "UltraLabel3"
        '
        'dteDateEnd
        '
        Me.dteDateEnd.DateTime = New Date(2018, 4, 29, 0, 0, 0, 0)
        resources.ApplyResources(Me.dteDateEnd, "dteDateEnd")
        Me.dteDateEnd.Name = "dteDateEnd"
        Me.dteDateEnd.Value = New Date(2018, 4, 29, 0, 0, 0, 0)
        '
        'dteDateFrom
        '
        Me.dteDateFrom.DateTime = New Date(2018, 4, 29, 0, 0, 0, 0)
        resources.ApplyResources(Me.dteDateFrom, "dteDateFrom")
        Me.dteDateFrom.Name = "dteDateFrom"
        Me.dteDateFrom.Value = New Date(2018, 4, 29, 0, 0, 0, 0)
        '
        'UltraLabel1
        '
        resources.ApplyResources(Appearance27, "Appearance27")
        resources.ApplyResources(Appearance27.FontData, "Appearance27.FontData")
        Appearance27.ForceApplyResources = "|FontData"
        Me.UltraLabel1.Appearance = Appearance27
        resources.ApplyResources(Me.UltraLabel1, "UltraLabel1")
        Me.UltraLabel1.Name = "UltraLabel1"
        '
        'UltraTabPageControl2
        '
        Me.UltraTabPageControl2.Controls.Add(Me.grdReviewFilter)
        Me.UltraTabPageControl2.Controls.Add(Me.Panel2)
        resources.ApplyResources(Me.UltraTabPageControl2, "UltraTabPageControl2")
        Me.UltraTabPageControl2.Name = "UltraTabPageControl2"
        '
        'grdReviewFilter
        '
        Me.grdReviewFilter.DataSource = Me.dsReviewFilter
        Appearance63.BackColor = System.Drawing.Color.White
        resources.ApplyResources(Appearance63.FontData, "Appearance63.FontData")
        resources.ApplyResources(Appearance63, "Appearance63")
        Appearance63.ForceApplyResources = "FontData|"
        Me.grdReviewFilter.DisplayLayout.Appearance = Appearance63
        UltraGridColumn10.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance36, "Appearance36")
        Appearance36.ForceApplyResources = ""
        UltraGridColumn10.CellAppearance = Appearance36
        resources.ApplyResources(Appearance37, "Appearance37")
        Appearance37.ForceApplyResources = ""
        UltraGridColumn10.Header.Appearance = Appearance37
        resources.ApplyResources(UltraGridColumn10.Header, "UltraGridColumn10.Header")
        UltraGridColumn10.Header.VisiblePosition = 2
        UltraGridColumn10.Width = 151
        UltraGridColumn10.ForceApplyResources = "Header"
        UltraGridColumn11.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance38, "Appearance38")
        Appearance38.ForceApplyResources = ""
        UltraGridColumn11.CellAppearance = Appearance38
        resources.ApplyResources(Appearance39, "Appearance39")
        Appearance39.ForceApplyResources = ""
        UltraGridColumn11.Header.Appearance = Appearance39
        resources.ApplyResources(UltraGridColumn11.Header, "UltraGridColumn11.Header")
        UltraGridColumn11.Header.VisiblePosition = 5
        UltraGridColumn11.Hidden = True
        UltraGridColumn11.Width = 134
        UltraGridColumn11.ForceApplyResources = "Header"
        UltraGridColumn12.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance40, "Appearance40")
        Appearance40.ForceApplyResources = ""
        UltraGridColumn12.CellAppearance = Appearance40
        resources.ApplyResources(Appearance42, "Appearance42")
        Appearance42.ForceApplyResources = ""
        UltraGridColumn12.Header.Appearance = Appearance42
        resources.ApplyResources(UltraGridColumn12.Header, "UltraGridColumn12.Header")
        UltraGridColumn12.Header.VisiblePosition = 4
        UltraGridColumn12.Width = 152
        UltraGridColumn12.ForceApplyResources = "Header"
        UltraGridColumn13.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance43, "Appearance43")
        Appearance43.ForceApplyResources = ""
        UltraGridColumn13.CellAppearance = Appearance43
        resources.ApplyResources(Appearance44, "Appearance44")
        Appearance44.ForceApplyResources = ""
        UltraGridColumn13.Header.Appearance = Appearance44
        resources.ApplyResources(UltraGridColumn13.Header, "UltraGridColumn13.Header")
        UltraGridColumn13.Header.VisiblePosition = 3
        UltraGridColumn13.Width = 138
        UltraGridColumn13.ForceApplyResources = "Header"
        UltraGridColumn14.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance45, "Appearance45")
        Appearance45.ForceApplyResources = ""
        UltraGridColumn14.CellAppearance = Appearance45
        resources.ApplyResources(Appearance48, "Appearance48")
        Appearance48.ForceApplyResources = ""
        UltraGridColumn14.Header.Appearance = Appearance48
        resources.ApplyResources(UltraGridColumn14.Header, "UltraGridColumn14.Header")
        UltraGridColumn14.Header.VisiblePosition = 6
        UltraGridColumn14.Width = 78
        UltraGridColumn14.ForceApplyResources = "Header"
        UltraGridColumn15.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance49, "Appearance49")
        Appearance49.ForceApplyResources = ""
        UltraGridColumn15.CellAppearance = Appearance49
        resources.ApplyResources(Appearance50, "Appearance50")
        Appearance50.ForceApplyResources = ""
        UltraGridColumn15.Header.Appearance = Appearance50
        resources.ApplyResources(UltraGridColumn15.Header, "UltraGridColumn15.Header")
        UltraGridColumn15.Header.VisiblePosition = 7
        UltraGridColumn15.Hidden = True
        UltraGridColumn15.Width = 229
        UltraGridColumn15.ForceApplyResources = "Header"
        UltraGridColumn16.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance51, "Appearance51")
        Appearance51.ForceApplyResources = ""
        UltraGridColumn16.CellAppearance = Appearance51
        resources.ApplyResources(Appearance52, "Appearance52")
        Appearance52.ForceApplyResources = ""
        UltraGridColumn16.Header.Appearance = Appearance52
        resources.ApplyResources(UltraGridColumn16.Header, "UltraGridColumn16.Header")
        UltraGridColumn16.Header.VisiblePosition = 8
        UltraGridColumn16.Width = 368
        UltraGridColumn16.ForceApplyResources = "Header"
        resources.ApplyResources(UltraGridColumn17.Header, "UltraGridColumn17.Header")
        UltraGridColumn17.Header.VisiblePosition = 0
        UltraGridColumn17.Width = 30
        UltraGridColumn17.ForceApplyResources = "Header"
        UltraGridColumn18.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance53, "Appearance53")
        Appearance53.ForceApplyResources = ""
        UltraGridColumn18.CellAppearance = Appearance53
        resources.ApplyResources(Appearance54, "Appearance54")
        Appearance54.ForceApplyResources = ""
        UltraGridColumn18.Header.Appearance = Appearance54
        resources.ApplyResources(UltraGridColumn18.Header, "UltraGridColumn18.Header")
        UltraGridColumn18.Header.VisiblePosition = 1
        UltraGridColumn18.Width = 57
        UltraGridColumn18.ForceApplyResources = "Header"
        UltraGridBand2.Columns.AddRange(New Object() {UltraGridColumn10, UltraGridColumn11, UltraGridColumn12, UltraGridColumn13, UltraGridColumn14, UltraGridColumn15, UltraGridColumn16, UltraGridColumn17, UltraGridColumn18})
        resources.ApplyResources(Appearance55.FontData, "Appearance55.FontData")
        Appearance55.ForceApplyResources = "FontData"
        UltraGridBand2.Override.CellAppearance = Appearance55
        resources.ApplyResources(Appearance57.FontData, "Appearance57.FontData")
        resources.ApplyResources(Appearance57, "Appearance57")
        Appearance57.ForceApplyResources = "FontData|"
        SummarySettings1.Appearance = Appearance57
        SummarySettings1.DisplayFormat = "{0:#,##0}"
        SummarySettings1.GroupBySummaryValueAppearance = Appearance61
        UltraGridBand2.Summaries.AddRange(New Infragistics.Win.UltraWinGrid.SummarySettings() {SummarySettings1})
        Me.grdReviewFilter.DisplayLayout.BandsSerializer.Add(UltraGridBand2)
        Appearance83.BackColor = System.Drawing.Color.Transparent
        resources.ApplyResources(Appearance83.FontData, "Appearance83.FontData")
        resources.ApplyResources(Appearance83, "Appearance83")
        Appearance83.ForceApplyResources = "FontData|"
        Me.grdReviewFilter.DisplayLayout.Override.CardAreaAppearance = Appearance83
        Appearance84.BackColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Appearance84.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(112, Byte), Integer), CType(CType(111, Byte), Integer), CType(CType(145, Byte), Integer))
        Appearance84.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance84.FontData, "Appearance84.FontData")
        Appearance84.ForeColor = System.Drawing.Color.White
        Appearance84.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        resources.ApplyResources(Appearance84, "Appearance84")
        Appearance84.ForceApplyResources = "FontData|"
        Me.grdReviewFilter.DisplayLayout.Override.HeaderAppearance = Appearance84
        Appearance85.BackColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Appearance85.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(112, Byte), Integer), CType(CType(111, Byte), Integer), CType(CType(145, Byte), Integer))
        Appearance85.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance85.FontData, "Appearance85.FontData")
        resources.ApplyResources(Appearance85, "Appearance85")
        Appearance85.ForceApplyResources = "FontData|"
        Me.grdReviewFilter.DisplayLayout.Override.RowSelectorAppearance = Appearance85
        Appearance86.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Appearance86.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance86.ForeColor = System.Drawing.Color.Black
        resources.ApplyResources(Appearance86.FontData, "Appearance86.FontData")
        resources.ApplyResources(Appearance86, "Appearance86")
        Appearance86.ForceApplyResources = "FontData|"
        Me.grdReviewFilter.DisplayLayout.Override.SelectedRowAppearance = Appearance86
        resources.ApplyResources(Me.grdReviewFilter, "grdReviewFilter")
        Me.grdReviewFilter.Name = "grdReviewFilter"
        '
        'dsReviewFilter
        '
        UltraDataColumn14.DataType = GetType(Boolean)
        UltraDataColumn17.DataType = GetType(Boolean)
        UltraDataColumn18.DataType = GetType(Integer)
        Me.dsReviewFilter.Band.Columns.AddRange(New Object() {UltraDataColumn10, UltraDataColumn11, UltraDataColumn12, UltraDataColumn13, UltraDataColumn14, UltraDataColumn15, UltraDataColumn16, UltraDataColumn17, UltraDataColumn18})
        Me.dsReviewFilter.Band.Key = "NewCust"
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.btnExecDelPay)
        Me.Panel2.Controls.Add(Me.btnDelete)
        Me.Panel2.Controls.Add(Me.UltraLabel8)
        Me.Panel2.Controls.Add(Me.btnSearch)
        Me.Panel2.Controls.Add(Me.pnlOrder)
        Me.Panel2.Controls.Add(Me.pnlDate)
        Me.Panel2.Controls.Add(Me.UltraLabel7)
        Me.Panel2.Controls.Add(Me.btnSave)
        Me.Panel2.Controls.Add(Me.btnPreview)
        resources.ApplyResources(Me.Panel2, "Panel2")
        Me.Panel2.Name = "Panel2"
        '
        'btnExecDelPay
        '
        Appearance87.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(204, Byte), Integer))
        resources.ApplyResources(Appearance87.FontData, "Appearance87.FontData")
        resources.ApplyResources(Appearance87, "Appearance87")
        Appearance87.ForceApplyResources = "FontData|"
        Me.btnExecDelPay.Appearance = Appearance87
        resources.ApplyResources(Me.btnExecDelPay, "btnExecDelPay")
        Me.btnExecDelPay.Name = "btnExecDelPay"
        Me.btnExecDelPay.UseOsThemes = Infragistics.Win.DefaultableBoolean.[False]
        '
        'btnDelete
        '
        Appearance58.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(204, Byte), Integer))
        resources.ApplyResources(Appearance58.FontData, "Appearance58.FontData")
        resources.ApplyResources(Appearance58, "Appearance58")
        Appearance58.ForceApplyResources = "FontData|"
        Me.btnDelete.Appearance = Appearance58
        resources.ApplyResources(Me.btnDelete, "btnDelete")
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.UseOsThemes = Infragistics.Win.DefaultableBoolean.[False]
        '
        'UltraLabel8
        '
        resources.ApplyResources(Appearance88, "Appearance88")
        resources.ApplyResources(Appearance88.FontData, "Appearance88.FontData")
        Appearance88.ForceApplyResources = "FontData|"
        Me.UltraLabel8.Appearance = Appearance88
        resources.ApplyResources(Me.UltraLabel8, "UltraLabel8")
        Me.UltraLabel8.Name = "UltraLabel8"
        '
        'btnSearch
        '
        resources.ApplyResources(Me.btnSearch, "btnSearch")
        Me.btnSearch.Name = "btnSearch"
        '
        'pnlOrder
        '
        Me.pnlOrder.Controls.Add(Me.txtOrderNum)
        Me.pnlOrder.Controls.Add(Me.UltraLabel5)
        resources.ApplyResources(Me.pnlOrder, "pnlOrder")
        Me.pnlOrder.Name = "pnlOrder"
        '
        'txtOrderNum
        '
        resources.ApplyResources(Me.txtOrderNum, "txtOrderNum")
        Me.txtOrderNum.Name = "txtOrderNum"
        '
        'UltraLabel5
        '
        resources.ApplyResources(Appearance89, "Appearance89")
        resources.ApplyResources(Appearance89.FontData, "Appearance89.FontData")
        Appearance89.ForceApplyResources = "FontData|"
        Me.UltraLabel5.Appearance = Appearance89
        resources.ApplyResources(Me.UltraLabel5, "UltraLabel5")
        Me.UltraLabel5.Name = "UltraLabel5"
        '
        'pnlDate
        '
        Me.pnlDate.Controls.Add(Me.dteYrMon)
        Me.pnlDate.Controls.Add(Me.UltraLabel6)
        Me.pnlDate.Controls.Add(Me.rbnSpecificDate)
        Me.pnlDate.Controls.Add(Me.rbnDate)
        resources.ApplyResources(Me.pnlDate, "pnlDate")
        Me.pnlDate.Name = "pnlDate"
        '
        'dteYrMon
        '
        Me.dteYrMon.DataValue = New Date(2013, 11, 1, 0, 0, 0, 0)
        resources.ApplyResources(Me.dteYrMon, "dteYrMon")
        Me.dteYrMon.Month = 11
        Me.dteYrMon.Name = "dteYrMon"
        Me.dteYrMon.Year = 2013
        '
        'UltraLabel6
        '
        resources.ApplyResources(Appearance90, "Appearance90")
        resources.ApplyResources(Appearance90.FontData, "Appearance90.FontData")
        Appearance90.ForceApplyResources = "FontData|"
        Me.UltraLabel6.Appearance = Appearance90
        resources.ApplyResources(Me.UltraLabel6, "UltraLabel6")
        Me.UltraLabel6.Name = "UltraLabel6"
        '
        'rbnSpecificDate
        '
        resources.ApplyResources(Me.rbnSpecificDate, "rbnSpecificDate")
        Me.rbnSpecificDate.Name = "rbnSpecificDate"
        Me.rbnSpecificDate.UseVisualStyleBackColor = True
        '
        'rbnDate
        '
        resources.ApplyResources(Me.rbnDate, "rbnDate")
        Me.rbnDate.Checked = True
        Me.rbnDate.Name = "rbnDate"
        Me.rbnDate.TabStop = True
        Me.rbnDate.UseVisualStyleBackColor = True
        '
        'UltraLabel7
        '
        resources.ApplyResources(Appearance91, "Appearance91")
        resources.ApplyResources(Appearance91.FontData, "Appearance91.FontData")
        Appearance91.ForceApplyResources = "FontData|"
        Me.UltraLabel7.Appearance = Appearance91
        resources.ApplyResources(Me.UltraLabel7, "UltraLabel7")
        Me.UltraLabel7.Name = "UltraLabel7"
        '
        'btnSave
        '
        Appearance92.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer))
        Appearance92.Image = CType(resources.GetObject("Appearance92.Image"), Object)
        resources.ApplyResources(Appearance92.FontData, "Appearance92.FontData")
        resources.ApplyResources(Appearance92, "Appearance92")
        Appearance92.ForceApplyResources = "FontData|"
        Me.btnSave.Appearance = Appearance92
        resources.ApplyResources(Me.btnSave, "btnSave")
        Me.btnSave.Name = "btnSave"
        Me.btnSave.UseOsThemes = Infragistics.Win.DefaultableBoolean.[False]
        '
        'btnPreview
        '
        Appearance93.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(204, Byte), Integer))
        Appearance93.Image = Global.Clinic13.My.Resources.Resources.search1
        resources.ApplyResources(Appearance93.FontData, "Appearance93.FontData")
        resources.ApplyResources(Appearance93, "Appearance93")
        Appearance93.ForceApplyResources = "FontData|"
        Me.btnPreview.Appearance = Appearance93
        resources.ApplyResources(Me.btnPreview, "btnPreview")
        Me.btnPreview.Name = "btnPreview"
        Me.btnPreview.UseOsThemes = Infragistics.Win.DefaultableBoolean.[False]
        '
        'UltraTabPageControl3
        '
        Me.UltraTabPageControl3.Controls.Add(Me.grdDelPay)
        Me.UltraTabPageControl3.Controls.Add(Me.Panel3)
        resources.ApplyResources(Me.UltraTabPageControl3, "UltraTabPageControl3")
        Me.UltraTabPageControl3.Name = "UltraTabPageControl3"
        '
        'grdDelPay
        '
        Me.grdDelPay.DataSource = Me.dsDelPay
        Appearance3.BackColor = System.Drawing.Color.White
        resources.ApplyResources(Appearance3.FontData, "Appearance3.FontData")
        resources.ApplyResources(Appearance3, "Appearance3")
        Appearance3.ForceApplyResources = "FontData|"
        Me.grdDelPay.DisplayLayout.Appearance = Appearance3
        UltraGridColumn19.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance62, "Appearance62")
        Appearance62.ForceApplyResources = ""
        UltraGridColumn19.CellAppearance = Appearance62
        resources.ApplyResources(Appearance64, "Appearance64")
        Appearance64.ForceApplyResources = ""
        UltraGridColumn19.Header.Appearance = Appearance64
        resources.ApplyResources(UltraGridColumn19.Header, "UltraGridColumn19.Header")
        UltraGridColumn19.Header.VisiblePosition = 2
        UltraGridColumn19.Width = 151
        UltraGridColumn19.ForceApplyResources = "Header"
        UltraGridColumn20.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance65, "Appearance65")
        Appearance65.ForceApplyResources = ""
        UltraGridColumn20.CellAppearance = Appearance65
        resources.ApplyResources(Appearance66, "Appearance66")
        Appearance66.ForceApplyResources = ""
        UltraGridColumn20.Header.Appearance = Appearance66
        resources.ApplyResources(UltraGridColumn20.Header, "UltraGridColumn20.Header")
        UltraGridColumn20.Header.VisiblePosition = 3
        UltraGridColumn20.Width = 138
        UltraGridColumn20.ForceApplyResources = "Header"
        UltraGridColumn21.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance67, "Appearance67")
        Appearance67.ForceApplyResources = ""
        UltraGridColumn21.CellAppearance = Appearance67
        resources.ApplyResources(Appearance68, "Appearance68")
        Appearance68.ForceApplyResources = ""
        UltraGridColumn21.Header.Appearance = Appearance68
        resources.ApplyResources(UltraGridColumn21.Header, "UltraGridColumn21.Header")
        UltraGridColumn21.Header.VisiblePosition = 4
        UltraGridColumn21.Width = 100
        UltraGridColumn21.ForceApplyResources = "Header"
        UltraGridColumn22.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance69, "Appearance69")
        Appearance69.ForceApplyResources = ""
        UltraGridColumn22.CellAppearance = Appearance69
        resources.ApplyResources(Appearance70, "Appearance70")
        Appearance70.ForceApplyResources = ""
        UltraGridColumn22.Header.Appearance = Appearance70
        resources.ApplyResources(UltraGridColumn22.Header, "UltraGridColumn22.Header")
        UltraGridColumn22.Header.VisiblePosition = 6
        UltraGridColumn22.Width = 134
        UltraGridColumn22.ForceApplyResources = "Header"
        UltraGridColumn23.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance71, "Appearance71")
        Appearance71.ForceApplyResources = ""
        UltraGridColumn23.CellAppearance = Appearance71
        resources.ApplyResources(Appearance72, "Appearance72")
        Appearance72.ForceApplyResources = ""
        UltraGridColumn23.Header.Appearance = Appearance72
        resources.ApplyResources(UltraGridColumn23.Header, "UltraGridColumn23.Header")
        UltraGridColumn23.Header.VisiblePosition = 7
        UltraGridColumn23.Width = 152
        UltraGridColumn23.ForceApplyResources = "Header"
        UltraGridColumn24.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance73, "Appearance73")
        Appearance73.ForceApplyResources = ""
        UltraGridColumn24.Header.Appearance = Appearance73
        resources.ApplyResources(UltraGridColumn24.Header, "UltraGridColumn24.Header")
        UltraGridColumn24.Header.VisiblePosition = 8
        UltraGridColumn24.ForceApplyResources = "Header"
        UltraGridColumn25.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance74, "Appearance74")
        Appearance74.ForceApplyResources = ""
        UltraGridColumn25.Header.Appearance = Appearance74
        resources.ApplyResources(UltraGridColumn25.Header, "UltraGridColumn25.Header")
        UltraGridColumn25.Header.VisiblePosition = 9
        UltraGridColumn25.Width = 137
        UltraGridColumn25.ForceApplyResources = "Header"
        resources.ApplyResources(UltraGridColumn26.Header, "UltraGridColumn26.Header")
        UltraGridColumn26.Header.VisiblePosition = 0
        UltraGridColumn26.Width = 30
        UltraGridColumn26.ForceApplyResources = "Header"
        UltraGridColumn27.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance75, "Appearance75")
        Appearance75.ForceApplyResources = ""
        UltraGridColumn27.CellAppearance = Appearance75
        resources.ApplyResources(Appearance76, "Appearance76")
        Appearance76.ForceApplyResources = ""
        UltraGridColumn27.Header.Appearance = Appearance76
        resources.ApplyResources(UltraGridColumn27.Header, "UltraGridColumn27.Header")
        UltraGridColumn27.Header.VisiblePosition = 1
        UltraGridColumn27.Width = 57
        UltraGridColumn27.ForceApplyResources = "Header"
        UltraGridColumn28.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance77, "Appearance77")
        Appearance77.ForceApplyResources = ""
        UltraGridColumn28.Header.Appearance = Appearance77
        resources.ApplyResources(UltraGridColumn28.Header, "UltraGridColumn28.Header")
        UltraGridColumn28.Header.VisiblePosition = 5
        UltraGridColumn28.ForceApplyResources = "Header"
        UltraGridBand3.Columns.AddRange(New Object() {UltraGridColumn19, UltraGridColumn20, UltraGridColumn21, UltraGridColumn22, UltraGridColumn23, UltraGridColumn24, UltraGridColumn25, UltraGridColumn26, UltraGridColumn27, UltraGridColumn28})
        resources.ApplyResources(Appearance78.FontData, "Appearance78.FontData")
        Appearance78.ForceApplyResources = "FontData"
        UltraGridBand3.Override.CellAppearance = Appearance78
        resources.ApplyResources(Appearance79.FontData, "Appearance79.FontData")
        resources.ApplyResources(Appearance79, "Appearance79")
        Appearance79.ForceApplyResources = "FontData|"
        SummarySettings2.Appearance = Appearance79
        SummarySettings2.DisplayFormat = "{0:#,##0}"
        SummarySettings2.GroupBySummaryValueAppearance = Appearance80
        UltraGridBand3.Summaries.AddRange(New Infragistics.Win.UltraWinGrid.SummarySettings() {SummarySettings2})
        Me.grdDelPay.DisplayLayout.BandsSerializer.Add(UltraGridBand3)
        Appearance9.BackColor = System.Drawing.Color.Transparent
        resources.ApplyResources(Appearance9.FontData, "Appearance9.FontData")
        resources.ApplyResources(Appearance9, "Appearance9")
        Appearance9.ForceApplyResources = "FontData|"
        Me.grdDelPay.DisplayLayout.Override.CardAreaAppearance = Appearance9
        Appearance10.BackColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Appearance10.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(112, Byte), Integer), CType(CType(111, Byte), Integer), CType(CType(145, Byte), Integer))
        Appearance10.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance10.FontData, "Appearance10.FontData")
        Appearance10.ForeColor = System.Drawing.Color.White
        Appearance10.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        resources.ApplyResources(Appearance10, "Appearance10")
        Appearance10.ForceApplyResources = "FontData|"
        Me.grdDelPay.DisplayLayout.Override.HeaderAppearance = Appearance10
        Appearance14.BackColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Appearance14.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(112, Byte), Integer), CType(CType(111, Byte), Integer), CType(CType(145, Byte), Integer))
        Appearance14.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance14.FontData, "Appearance14.FontData")
        resources.ApplyResources(Appearance14, "Appearance14")
        Appearance14.ForceApplyResources = "FontData|"
        Me.grdDelPay.DisplayLayout.Override.RowSelectorAppearance = Appearance14
        Appearance15.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Appearance15.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance15.ForeColor = System.Drawing.Color.Black
        resources.ApplyResources(Appearance15.FontData, "Appearance15.FontData")
        resources.ApplyResources(Appearance15, "Appearance15")
        Appearance15.ForceApplyResources = "FontData|"
        Me.grdDelPay.DisplayLayout.Override.SelectedRowAppearance = Appearance15
        resources.ApplyResources(Me.grdDelPay, "grdDelPay")
        Me.grdDelPay.Name = "grdDelPay"
        '
        'dsDelPay
        '
        UltraDataColumn19.DataType = GetType(Date)
        UltraDataColumn23.DataType = GetType(Integer)
        UltraDataColumn25.DataType = GetType(Date)
        UltraDataColumn26.DataType = GetType(Boolean)
        UltraDataColumn27.DataType = GetType(Integer)
        Me.dsDelPay.Band.Columns.AddRange(New Object() {UltraDataColumn19, UltraDataColumn20, UltraDataColumn21, UltraDataColumn22, UltraDataColumn23, UltraDataColumn24, UltraDataColumn25, UltraDataColumn26, UltraDataColumn27, UltraDataColumn28})
        Me.dsDelPay.Band.Key = "NewCust"
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.btnRestore)
        Me.Panel3.Controls.Add(Me.UltraLabel9)
        Me.Panel3.Controls.Add(Me.btnLoadDelPay)
        Me.Panel3.Controls.Add(Me.Panel4)
        Me.Panel3.Controls.Add(Me.Panel5)
        Me.Panel3.Controls.Add(Me.UltraLabel12)
        resources.ApplyResources(Me.Panel3, "Panel3")
        Me.Panel3.Name = "Panel3"
        '
        'btnRestore
        '
        Appearance59.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(204, Byte), Integer))
        resources.ApplyResources(Appearance59.FontData, "Appearance59.FontData")
        resources.ApplyResources(Appearance59, "Appearance59")
        Appearance59.ForceApplyResources = "FontData|"
        Me.btnRestore.Appearance = Appearance59
        resources.ApplyResources(Me.btnRestore, "btnRestore")
        Me.btnRestore.Name = "btnRestore"
        Me.btnRestore.UseOsThemes = Infragistics.Win.DefaultableBoolean.[False]
        '
        'UltraLabel9
        '
        resources.ApplyResources(Appearance81, "Appearance81")
        resources.ApplyResources(Appearance81.FontData, "Appearance81.FontData")
        Appearance81.ForceApplyResources = "FontData|"
        Me.UltraLabel9.Appearance = Appearance81
        resources.ApplyResources(Me.UltraLabel9, "UltraLabel9")
        Me.UltraLabel9.Name = "UltraLabel9"
        '
        'btnLoadDelPay
        '
        resources.ApplyResources(Me.btnLoadDelPay, "btnLoadDelPay")
        Me.btnLoadDelPay.Name = "btnLoadDelPay"
        '
        'Panel4
        '
        Me.Panel4.Controls.Add(Me.txtOrderNumDelPay)
        Me.Panel4.Controls.Add(Me.UltraLabel10)
        resources.ApplyResources(Me.Panel4, "Panel4")
        Me.Panel4.Name = "Panel4"
        '
        'txtOrderNumDelPay
        '
        resources.ApplyResources(Me.txtOrderNumDelPay, "txtOrderNumDelPay")
        Me.txtOrderNumDelPay.Name = "txtOrderNumDelPay"
        '
        'UltraLabel10
        '
        resources.ApplyResources(Appearance56, "Appearance56")
        resources.ApplyResources(Appearance56.FontData, "Appearance56.FontData")
        Appearance56.ForceApplyResources = "FontData|"
        Me.UltraLabel10.Appearance = Appearance56
        resources.ApplyResources(Me.UltraLabel10, "UltraLabel10")
        Me.UltraLabel10.Name = "UltraLabel10"
        '
        'Panel5
        '
        Me.Panel5.Controls.Add(Me.dtpYrMnDelPay)
        Me.Panel5.Controls.Add(Me.rbnOrderDate)
        Me.Panel5.Controls.Add(Me.rbnPayDate)
        Me.Panel5.Controls.Add(Me.rbnNoDate)
        resources.ApplyResources(Me.Panel5, "Panel5")
        Me.Panel5.Name = "Panel5"
        '
        'dtpYrMnDelPay
        '
        Me.dtpYrMnDelPay.DataValue = New Date(2013, 11, 1, 0, 0, 0, 0)
        resources.ApplyResources(Me.dtpYrMnDelPay, "dtpYrMnDelPay")
        Me.dtpYrMnDelPay.Month = 11
        Me.dtpYrMnDelPay.Name = "dtpYrMnDelPay"
        Me.dtpYrMnDelPay.Year = 2013
        '
        'rbnOrderDate
        '
        resources.ApplyResources(Me.rbnOrderDate, "rbnOrderDate")
        Me.rbnOrderDate.Name = "rbnOrderDate"
        Me.rbnOrderDate.UseVisualStyleBackColor = True
        '
        'rbnPayDate
        '
        resources.ApplyResources(Me.rbnPayDate, "rbnPayDate")
        Me.rbnPayDate.Name = "rbnPayDate"
        Me.rbnPayDate.UseVisualStyleBackColor = True
        '
        'rbnNoDate
        '
        resources.ApplyResources(Me.rbnNoDate, "rbnNoDate")
        Me.rbnNoDate.Checked = True
        Me.rbnNoDate.Name = "rbnNoDate"
        Me.rbnNoDate.TabStop = True
        Me.rbnNoDate.UseVisualStyleBackColor = True
        '
        'UltraLabel12
        '
        resources.ApplyResources(Appearance60, "Appearance60")
        resources.ApplyResources(Appearance60.FontData, "Appearance60.FontData")
        Appearance60.ForceApplyResources = "FontData|"
        Me.UltraLabel12.Appearance = Appearance60
        resources.ApplyResources(Me.UltraLabel12, "UltraLabel12")
        Me.UltraLabel12.Name = "UltraLabel12"
        '
        'frm使用者登入查詢_Fill_Panel
        '
        '
        'frm使用者登入查詢_Fill_Panel.ClientArea
        '
        Me.frm使用者登入查詢_Fill_Panel.ClientArea.Controls.Add(Me.UltraTabControl1)
        Me.frm使用者登入查詢_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        resources.ApplyResources(Me.frm使用者登入查詢_Fill_Panel, "frm使用者登入查詢_Fill_Panel")
        Me.frm使用者登入查詢_Fill_Panel.Name = "frm使用者登入查詢_Fill_Panel"
        '
        'UltraTabControl1
        '
        resources.ApplyResources(Appearance41.FontData, "Appearance41.FontData")
        resources.ApplyResources(Appearance41, "Appearance41")
        Appearance41.ForceApplyResources = "FontData|"
        Me.UltraTabControl1.Appearance = Appearance41
        Me.UltraTabControl1.Controls.Add(Me.UltraTabSharedControlsPage1)
        Me.UltraTabControl1.Controls.Add(Me.UltraTabPageControl1)
        Me.UltraTabControl1.Controls.Add(Me.UltraTabPageControl2)
        Me.UltraTabControl1.Controls.Add(Me.UltraTabPageControl3)
        resources.ApplyResources(Me.UltraTabControl1, "UltraTabControl1")
        Me.UltraTabControl1.Name = "UltraTabControl1"
        Me.UltraTabControl1.SharedControlsPage = Me.UltraTabSharedControlsPage1
        UltraTab1.Key = "programAudit"
        UltraTab1.TabPage = Me.UltraTabPageControl1
        resources.ApplyResources(UltraTab1, "UltraTab1")
        UltraTab1.ForceApplyResources = ""
        UltraTab2.Key = "auditTool"
        UltraTab2.TabPage = Me.UltraTabPageControl2
        resources.ApplyResources(UltraTab2, "UltraTab2")
        UltraTab2.ForceApplyResources = ""
        UltraTab3.Key = "delPay"
        UltraTab3.TabPage = Me.UltraTabPageControl3
        resources.ApplyResources(UltraTab3, "UltraTab3")
        UltraTab3.ForceApplyResources = ""
        Me.UltraTabControl1.Tabs.AddRange(New Infragistics.Win.UltraWinTabControl.UltraTab() {UltraTab1, UltraTab2, UltraTab3})
        '
        'UltraTabSharedControlsPage1
        '
        resources.ApplyResources(Me.UltraTabSharedControlsPage1, "UltraTabSharedControlsPage1")
        Me.UltraTabSharedControlsPage1.Name = "UltraTabSharedControlsPage1"
        '
        '_frm使用者登入查詢_Toolbars_Dock_Area_Left
        '
        Me._frm使用者登入查詢_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm使用者登入查詢_Toolbars_Dock_Area_Left.BackColor = System.Drawing.SystemColors.Control
        Me._frm使用者登入查詢_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._frm使用者登入查詢_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frm使用者登入查詢_Toolbars_Dock_Area_Left, "_frm使用者登入查詢_Toolbars_Dock_Area_Left")
        Me._frm使用者登入查詢_Toolbars_Dock_Area_Left.Name = "_frm使用者登入查詢_Toolbars_Dock_Area_Left"
        Me._frm使用者登入查詢_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'UltraToolbarsManager1
        '
        resources.ApplyResources(Appearance46.FontData, "Appearance46.FontData")
        resources.ApplyResources(Appearance46, "Appearance46")
        Appearance46.ForceApplyResources = "FontData|"
        Me.UltraToolbarsManager1.Appearance = Appearance46
        Me.UltraToolbarsManager1.DesignerFlags = 1
        Me.UltraToolbarsManager1.DockWithinContainer = Me
        Me.UltraToolbarsManager1.DockWithinContainerBaseType = GetType(System.Windows.Forms.Form)
        Me.UltraToolbarsManager1.ShowFullMenusDelay = 500
        UltraToolbar1.DockedColumn = 0
        UltraToolbar1.DockedRow = 0
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1, ButtonTool3})
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
        Appearance47.Image = Global.Clinic13.My.Resources.Resources.ExitForm
        resources.ApplyResources(Appearance47, "Appearance47")
        resources.ApplyResources(Appearance47.FontData, "Appearance47.FontData")
        Appearance47.ForceApplyResources = "|FontData"
        ButtonTool2.SharedPropsInternal.AppearancesSmall.Appearance = Appearance47
        resources.ApplyResources(ButtonTool2.SharedPropsInternal, "ButtonTool2.SharedPropsInternal")
        ButtonTool2.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool2.ForceApplyResources = "SharedPropsInternal"
        resources.ApplyResources(ButtonTool4.SharedPropsInternal, "ButtonTool4.SharedPropsInternal")
        ButtonTool4.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool4.SharedPropsInternal.Visible = False
        ButtonTool4.ForceApplyResources = "SharedPropsInternal"
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool2, ButtonTool4})
        '
        '_frm使用者登入查詢_Toolbars_Dock_Area_Right
        '
        Me._frm使用者登入查詢_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm使用者登入查詢_Toolbars_Dock_Area_Right.BackColor = System.Drawing.SystemColors.Control
        Me._frm使用者登入查詢_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._frm使用者登入查詢_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frm使用者登入查詢_Toolbars_Dock_Area_Right, "_frm使用者登入查詢_Toolbars_Dock_Area_Right")
        Me._frm使用者登入查詢_Toolbars_Dock_Area_Right.Name = "_frm使用者登入查詢_Toolbars_Dock_Area_Right"
        Me._frm使用者登入查詢_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frm使用者登入查詢_Toolbars_Dock_Area_Top
        '
        Me._frm使用者登入查詢_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm使用者登入查詢_Toolbars_Dock_Area_Top.BackColor = System.Drawing.SystemColors.Control
        Me._frm使用者登入查詢_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._frm使用者登入查詢_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frm使用者登入查詢_Toolbars_Dock_Area_Top, "_frm使用者登入查詢_Toolbars_Dock_Area_Top")
        Me._frm使用者登入查詢_Toolbars_Dock_Area_Top.Name = "_frm使用者登入查詢_Toolbars_Dock_Area_Top"
        Me._frm使用者登入查詢_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frm使用者登入查詢_Toolbars_Dock_Area_Bottom
        '
        Me._frm使用者登入查詢_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm使用者登入查詢_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.SystemColors.Control
        Me._frm使用者登入查詢_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._frm使用者登入查詢_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frm使用者登入查詢_Toolbars_Dock_Area_Bottom, "_frm使用者登入查詢_Toolbars_Dock_Area_Bottom")
        Me._frm使用者登入查詢_Toolbars_Dock_Area_Bottom.Name = "_frm使用者登入查詢_Toolbars_Dock_Area_Bottom"
        Me._frm使用者登入查詢_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'bwLoad
        '
        '
        'bwImport
        '
        '
        'bwParsing
        '
        '
        'bwUpdateImport
        '
        '
        'bwSearch
        '
        '
        'bwLoadDelPay
        '
        '
        'bwRestoreDelPay
        '
        '
        'bwExecDelPay
        '
        '
        'chkNonworkTime
        '
        resources.ApplyResources(Appearance1.FontData, "Appearance1.FontData")
        resources.ApplyResources(Appearance1, "Appearance1")
        Appearance1.ForceApplyResources = "FontData|"
        Me.chkNonworkTime.Appearance = Appearance1
        resources.ApplyResources(Me.chkNonworkTime, "chkNonworkTime")
        Me.chkNonworkTime.Name = "chkNonworkTime"
        '
        'UltraLabel11
        '
        resources.ApplyResources(Appearance13, "Appearance13")
        resources.ApplyResources(Appearance13.FontData, "Appearance13.FontData")
        Appearance13.ForceApplyResources = "|FontData"
        Me.UltraLabel11.Appearance = Appearance13
        resources.ApplyResources(Me.UltraLabel11, "UltraLabel11")
        Me.UltraLabel11.Name = "UltraLabel11"
        '
        'frm匯出稽查
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.frm使用者登入查詢_Fill_Panel)
        Me.Controls.Add(Me._frm使用者登入查詢_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._frm使用者登入查詢_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._frm使用者登入查詢_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me._frm使用者登入查詢_Toolbars_Dock_Area_Top)
        Me.Name = "frm匯出稽查"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.UltraTabPageControl1.ResumeLayout(False)
        CType(Me.grdResult, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsLog, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.txtApplicationName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtUserName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cboAction, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dteDateEnd, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dteDateFrom, System.ComponentModel.ISupportInitialize).EndInit()
        Me.UltraTabPageControl2.ResumeLayout(False)
        CType(Me.grdReviewFilter, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsReviewFilter, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        Me.pnlOrder.ResumeLayout(False)
        CType(Me.txtOrderNum, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlDate.ResumeLayout(False)
        Me.pnlDate.PerformLayout()
        Me.UltraTabPageControl3.ResumeLayout(False)
        CType(Me.grdDelPay, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsDelPay, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel3.ResumeLayout(False)
        Me.Panel4.ResumeLayout(False)
        CType(Me.txtOrderNumDelPay, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel5.ResumeLayout(False)
        Me.Panel5.PerformLayout()
        Me.frm使用者登入查詢_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.frm使用者登入查詢_Fill_Panel.ResumeLayout(False)
        CType(Me.UltraTabControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.UltraTabControl1.ResumeLayout(False)
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.chkNonworkTime, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents frm使用者登入查詢_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents _frm使用者登入查詢_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frm使用者登入查詢_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frm使用者登入查詢_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frm使用者登入查詢_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents dteDateEnd As Infragistics.Win.UltraWinEditors.UltraDateTimeEditor
    Friend WithEvents dteDateFrom As Infragistics.Win.UltraWinEditors.UltraDateTimeEditor
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents grdResult As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents dsLog As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents bwLoad As System.ComponentModel.BackgroundWorker
    Friend WithEvents btnLoad As Infragistics.Win.Misc.UltraButton
    Friend WithEvents txtUserName As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents cboAction As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel3 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtApplicationName As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel4 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraTabControl1 As Infragistics.Win.UltraWinTabControl.UltraTabControl
    Friend WithEvents UltraTabSharedControlsPage1 As Infragistics.Win.UltraWinTabControl.UltraTabSharedControlsPage
    Friend WithEvents UltraTabPageControl1 As Infragistics.Win.UltraWinTabControl.UltraTabPageControl
    Friend WithEvents UltraTabPageControl2 As Infragistics.Win.UltraWinTabControl.UltraTabPageControl
    Friend WithEvents Panel2 As Panel
    Friend WithEvents btnSave As Infragistics.Win.Misc.UltraButton
    Friend WithEvents UltraLabel5 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents dteYrMon As ucYearMonth
    Friend WithEvents UltraLabel6 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents btnPreview As Infragistics.Win.Misc.UltraButton
    Friend WithEvents grdReviewFilter As UltraGrid
    Friend WithEvents btnSearch As Infragistics.Win.Misc.UltraButton
    Friend WithEvents txtOrderNum As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents pnlDate As Panel
    Friend WithEvents rbnSpecificDate As RadioButton
    Friend WithEvents rbnDate As RadioButton
    Friend WithEvents pnlOrder As Panel
    Friend WithEvents dsReviewFilter As UltraDataSource
    Friend WithEvents bwImport As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwParsing As System.ComponentModel.BackgroundWorker
    Friend WithEvents UltraLabel7 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents bwUpdateImport As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwSearch As System.ComponentModel.BackgroundWorker
    Friend WithEvents btnDelete As Infragistics.Win.Misc.UltraButton
    Friend WithEvents UltraLabel8 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraTabPageControl3 As Infragistics.Win.UltraWinTabControl.UltraTabPageControl
    Friend WithEvents grdDelPay As UltraGrid
    Friend WithEvents Panel3 As Panel
    Friend WithEvents btnRestore As Infragistics.Win.Misc.UltraButton
    Friend WithEvents UltraLabel9 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents btnLoadDelPay As Infragistics.Win.Misc.UltraButton
    Friend WithEvents Panel4 As Panel
    Friend WithEvents txtOrderNumDelPay As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel10 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel5 As Panel
    Friend WithEvents rbnNoDate As RadioButton
    Friend WithEvents dtpYrMnDelPay As ucYearMonth
    Friend WithEvents rbnPayDate As RadioButton
    Friend WithEvents UltraLabel12 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents rbnOrderDate As RadioButton
    Friend WithEvents dsDelPay As UltraDataSource
    Friend WithEvents bwLoadDelPay As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwRestoreDelPay As System.ComponentModel.BackgroundWorker
    Friend WithEvents btnExecDelPay As Infragistics.Win.Misc.UltraButton
    Friend WithEvents bwExecDelPay As System.ComponentModel.BackgroundWorker
    Friend WithEvents chkNonworkTime As Infragistics.Win.UltraWinEditors.UltraCheckEditor
    Friend WithEvents UltraLabel11 As Infragistics.Win.Misc.UltraLabel
End Class
