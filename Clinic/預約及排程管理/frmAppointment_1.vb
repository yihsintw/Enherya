Imports BeautyDAL
Imports System
Imports System.Drawing
Imports System.Collections
Imports System.ComponentModel
Imports System.Windows.Forms
Imports System.Data
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinSchedule
Imports Infragistics.Win.UltraWinToolbars
Imports Infragistics.Win.IGControls
Imports BeautyBase
Imports Infragistics.Win.UltraWinListView
Imports Infragistics.Win.UltraWinDataSource

Public Class frmAppointment_1
    Inherits System.Windows.Forms.Form

    Const app_code As String = "App"
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents Panel4 As System.Windows.Forms.Panel
    Friend WithEvents pnlRemark As System.Windows.Forms.Panel
    Private WithEvents txtRemarks As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Private WithEvents btnSaveRemark As Infragistics.Win.Misc.UltraButton
    Private WithEvents UltraSplitter1 As Infragistics.Win.Misc.UltraSplitter
    Friend WithEvents Panel5 As System.Windows.Forms.Panel
    Private WithEvents sptr As Infragistics.Win.Misc.UltraSplitter
    Friend WithEvents Panel6 As System.Windows.Forms.Panel
    Private WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Private WithEvents grdBBS As Infragistics.Win.UltraWinGrid.UltraGrid
    Private WithEvents dsBBS As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents bwLoadBBS As System.ComponentModel.BackgroundWorker
    Friend WithEvents Panel7 As System.Windows.Forms.Panel
    Private WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel8 As System.Windows.Forms.Panel
    Private WithEvents UltraLabel3 As Infragistics.Win.Misc.UltraLabel
    Private WithEvents dtpStartDate As Infragistics.Win.UltraWinEditors.UltraDateTimeEditor
    Private WithEvents dtpEndDate As Infragistics.Win.UltraWinEditors.UltraDateTimeEditor
    Private WithEvents btnbbsSearch As Infragistics.Win.Misc.UltraButton
    Private WithEvents btnAddBBS As Infragistics.Win.Misc.UltraButton

#Region " Windows Form Designer generated code "

    Private _currentSelectedDoctor As String
    Public Property currentSelectedDoctor() As String
        Get
            Return _currentSelectedDoctor
        End Get
        Set(ByVal value As String)
            _currentSelectedDoctor = value
        End Set
    End Property

    Public Sub New()
        MyBase.New()

        'This call is required by the Windows Form Designer.
        InitializeComponent()

        'Add any initialization after the InitializeComponent() call

    End Sub

    'Form overrides dispose to clean up the component list.
    Protected Overloads Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing Then
            If Not (components Is Nothing) Then
                components.Dispose()
            End If
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified imports the Windows Form Designer.  
    'Do not modify it imports the code editor.
    Friend WithEvents pnlRight As System.Windows.Forms.Panel
    Private WithEvents ultraWeekView1 As Infragistics.Win.UltraWinSchedule.UltraWeekView
    Private WithEvents ultraMonthViewSingle1 As Infragistics.Win.UltraWinSchedule.UltraMonthViewSingle
    Private WithEvents ultraDayView1 As Infragistics.Win.UltraWinSchedule.UltraDayView
    Private WithEvents ultraCalendarInfo1 As Infragistics.Win.UltraWinSchedule.UltraCalendarInfo
    Private WithEvents ultraCalendarLook1 As Infragistics.Win.UltraWinSchedule.UltraCalendarLook
    Friend WithEvents contextMenu1 As System.Windows.Forms.ContextMenu
    Friend WithEvents mnuEditOwner As System.Windows.Forms.MenuItem
    Private WithEvents ultraSchedulePrintDocument1 As Infragistics.Win.UltraWinSchedule.UltraSchedulePrintDocument
    Friend WithEvents splitter1 As System.Windows.Forms.Splitter
    Private WithEvents ultraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Private WithEvents _frmAppointmentGrouping_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Private WithEvents _frmAppointmentGrouping_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Private WithEvents _frmAppointmentGrouping_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Private WithEvents _frmAppointmentGrouping_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents pnlLeft As System.Windows.Forms.Panel
    Friend WithEvents pnlPropertyGrid As System.Windows.Forms.Panel
    Friend WithEvents splitter2 As System.Windows.Forms.Splitter
    Friend WithEvents pnlMonthViewMulti As System.Windows.Forms.Panel
    Private WithEvents ultraMonthViewMulti1 As Infragistics.Win.UltraWinSchedule.UltraMonthViewMulti
    Private WithEvents ultraTimelineView1 As Infragistics.Win.UltraWinSchedule.UltraTimelineView
    Private WithEvents pnlDoctorsList As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents lblPosType As System.Windows.Forms.Label
    Private WithEvents cbxDoctocContaining As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Private WithEvents ultraGrid1 As Infragistics.Win.UltraWinGrid.UltraGrid
    Private WithEvents UltraDataSource1 As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents pnlGridList As System.Windows.Forms.Panel
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents lblDateRange As System.Windows.Forms.Label
    Friend WithEvents lblDateRangeValue As System.Windows.Forms.Label
    Friend WithEvents lvDoctors As System.Windows.Forms.ListView
    Friend WithEvents ColumnHeader1 As System.Windows.Forms.ColumnHeader
    Friend WithEvents ColumnHeader2 As System.Windows.Forms.ColumnHeader
    Friend WithEvents colEmpID As System.Windows.Forms.ColumnHeader
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Private WithEvents cbxPosType As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents printPreviewDialog1 As System.Windows.Forms.PrintPreviewDialog
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container
        Dim UltraDataBand1 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("appointment")
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("emp_id")
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("emp_name")
        Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn4 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn5 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("startdatetime")
        Dim UltraDataColumn6 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("enddatetime")
        Dim UltraDataColumn7 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("description")
        Dim UltraDataColumn8 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("emp_id")
        Dim UltraDataColumn9 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("emp_name")
        Dim UltraDataColumn10 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("email")
        Dim UltraDataColumn11 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cnt")
        Dim TimeInterval1 As Infragistics.Win.UltraWinSchedule.TimeInterval = New Infragistics.Win.UltraWinSchedule.TimeInterval
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim UltraDataColumn12 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn13 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("comment")
        Dim UltraDataColumn14 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_id")
        Dim UltraDataColumn15 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_name")
        Dim UltraDataColumn16 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_date")
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance10 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim OptionSet1 As Infragistics.Win.UltraWinToolbars.OptionSet = New Infragistics.Win.UltraWinToolbars.OptionSet("DateButtons")
        Dim OptionSet2 As Infragistics.Win.UltraWinToolbars.OptionSet = New Infragistics.Win.UltraWinToolbars.OptionSet("ViewStyle")
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("tlbMainMenu")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("menuMain_File_Exit")
        Dim PopupMenuTool1 As Infragistics.Win.UltraWinToolbars.PopupMenuTool = New Infragistics.Win.UltraWinToolbars.PopupMenuTool("menuView")
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuAppointmentSeach")
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim UltraToolbar2 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("tlbMainToolbar")
        Dim ButtonTool3 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuAppoint")
        Dim ButtonTool4 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("Print")
        Dim ButtonTool5 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("Today")
        Dim StateButtonTool1 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("Day", "DateButtons")
        Dim StateButtonTool2 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("WorkWeek", "DateButtons")
        Dim StateButtonTool3 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("Week", "DateButtons")
        Dim StateButtonTool4 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("Month", "DateButtons")
        Dim StateButtonTool5 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("Timeline", "DateButtons")
        Dim StateButtonTool6 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("mnuGrid", "DateButtons")
        Dim LabelTool1 As Infragistics.Win.UltraWinToolbars.LabelTool = New Infragistics.Win.UltraWinToolbars.LabelTool("目前客戶名稱")
        Dim TextBoxTool1 As Infragistics.Win.UltraWinToolbars.TextBoxTool = New Infragistics.Win.UltraWinToolbars.TextBoxTool("mnuCustID")
        Dim TextBoxTool2 As Infragistics.Win.UltraWinToolbars.TextBoxTool = New Infragistics.Win.UltraWinToolbars.TextBoxTool("mnuCustName")
        Dim ButtonTool6 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuAssignCust")
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim PopupMenuTool2 As Infragistics.Win.UltraWinToolbars.PopupMenuTool = New Infragistics.Win.UltraWinToolbars.PopupMenuTool("New")
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmAppointment_1))
        Dim ButtonTool7 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("AddAppointment")
        Dim ButtonTool8 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("AddNote")
        Dim ButtonTool9 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("AddOwner")
        Dim ButtonTool10 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("AddAppointment")
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim ButtonTool11 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("AddNote")
        Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim ButtonTool12 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("AddOwner")
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim ButtonTool13 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("Color")
        Dim Appearance18 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim ButtonTool14 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("Print")
        Dim Appearance19 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim StateButtonTool7 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("Day", "DateButtons")
        Dim Appearance20 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim StateButtonTool8 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("Week", "DateButtons")
        Dim Appearance21 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim StateButtonTool9 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("Month", "DateButtons")
        Dim Appearance22 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim ButtonTool15 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("Today")
        Dim StateButtonTool10 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("WorkWeek", "DateButtons")
        Dim Appearance23 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim PopupMenuTool3 As Infragistics.Win.UltraWinToolbars.PopupMenuTool = New Infragistics.Win.UltraWinToolbars.PopupMenuTool("menuView")
        Dim StateButtonTool11 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("menuMain_View_Standard", "ViewStyle")
        Dim StateButtonTool12 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("menuMain_View_Office2003", "ViewStyle")
        Dim StateButtonTool13 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("menuMain_View_VisualStudio2005", "ViewStyle")
        Dim PopupMenuTool4 As Infragistics.Win.UltraWinToolbars.PopupMenuTool = New Infragistics.Win.UltraWinToolbars.PopupMenuTool("Office2007")
        Dim StateButtonTool14 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("menuMain_View_Standard", "ViewStyle")
        Dim StateButtonTool15 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("menuMain_View_Office2003", "ViewStyle")
        Dim ButtonTool16 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("Owners")
        Dim Appearance24 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim ComboBoxTool1 As Infragistics.Win.UltraWinToolbars.ComboBoxTool = New Infragistics.Win.UltraWinToolbars.ComboBoxTool("FindOwner")
        Dim Appearance25 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim ValueList1 As Infragistics.Win.ValueList = New Infragistics.Win.ValueList(0)
        Dim PopupMenuTool5 As Infragistics.Win.UltraWinToolbars.PopupMenuTool = New Infragistics.Win.UltraWinToolbars.PopupMenuTool("Office2007")
        Dim StateButtonTool16 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("menuMain_View_Office2007_Blue", "ViewStyle")
        Dim StateButtonTool17 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("menuMain_View_Office2007_Black", "ViewStyle")
        Dim StateButtonTool18 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("menuMain_View_Office2007_Silver", "ViewStyle")
        Dim StateButtonTool19 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("menuMain_View_VisualStudio2005", "ViewStyle")
        Dim StateButtonTool20 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("menuMain_View_Office2007_Blue", "ViewStyle")
        Dim StateButtonTool21 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("menuMain_View_Office2007_Black", "ViewStyle")
        Dim StateButtonTool22 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("menuMain_View_Office2007_Silver", "ViewStyle")
        Dim StateButtonTool23 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("Timeline", "DateButtons")
        Dim Appearance26 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim ButtonTool17 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("menuMain_File_Exit")
        Dim ButtonTool18 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuAppoint")
        Dim Appearance27 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim StateButtonTool24 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("mnuGrid", "DateButtons")
        Dim LabelTool2 As Infragistics.Win.UltraWinToolbars.LabelTool = New Infragistics.Win.UltraWinToolbars.LabelTool("目前客戶名稱")
        Dim TextBoxTool3 As Infragistics.Win.UltraWinToolbars.TextBoxTool = New Infragistics.Win.UltraWinToolbars.TextBoxTool("mnuCustName")
        Dim ButtonTool19 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuAssignCust")
        Dim TextBoxTool4 As Infragistics.Win.UltraWinToolbars.TextBoxTool = New Infragistics.Win.UltraWinToolbars.TextBoxTool("mnuCustID")
        Dim ButtonTool20 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuAppointmentSeach")
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Me.pnlRight = New System.Windows.Forms.Panel
        Me.btnClose = New System.Windows.Forms.Button
        Me.pnlGridList = New System.Windows.Forms.Panel
        Me.ultraGrid1 = New Infragistics.Win.UltraWinGrid.UltraGrid
        Me.UltraDataSource1 = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.Panel2 = New System.Windows.Forms.Panel
        Me.lblDateRangeValue = New System.Windows.Forms.Label
        Me.lblDateRange = New System.Windows.Forms.Label
        Me.ultraTimelineView1 = New Infragistics.Win.UltraWinSchedule.UltraTimelineView
        Me.ultraCalendarInfo1 = New Infragistics.Win.UltraWinSchedule.UltraCalendarInfo(Me.components)
        Me.ultraCalendarLook1 = New Infragistics.Win.UltraWinSchedule.UltraCalendarLook(Me.components)
        Me.ultraWeekView1 = New Infragistics.Win.UltraWinSchedule.UltraWeekView
        Me.ultraMonthViewSingle1 = New Infragistics.Win.UltraWinSchedule.UltraMonthViewSingle
        Me.ultraDayView1 = New Infragistics.Win.UltraWinSchedule.UltraDayView
        Me.sptr = New Infragistics.Win.Misc.UltraSplitter
        Me.Panel5 = New System.Windows.Forms.Panel
        Me.grdBBS = New Infragistics.Win.UltraWinGrid.UltraGrid
        Me.dsBBS = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.Panel8 = New System.Windows.Forms.Panel
        Me.btnAddBBS = New Infragistics.Win.Misc.UltraButton
        Me.dtpEndDate = New Infragistics.Win.UltraWinEditors.UltraDateTimeEditor
        Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel
        Me.Panel7 = New System.Windows.Forms.Panel
        Me.btnbbsSearch = New Infragistics.Win.Misc.UltraButton
        Me.dtpStartDate = New Infragistics.Win.UltraWinEditors.UltraDateTimeEditor
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel
        Me.Panel6 = New System.Windows.Forms.Panel
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel
        Me.contextMenu1 = New System.Windows.Forms.ContextMenu
        Me.mnuEditOwner = New System.Windows.Forms.MenuItem
        Me.ultraSchedulePrintDocument1 = New Infragistics.Win.UltraWinSchedule.UltraSchedulePrintDocument(Me.components)
        Me.splitter1 = New System.Windows.Forms.Splitter
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
        Me.ultraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
        Me.pnlLeft = New System.Windows.Forms.Panel
        Me.pnlPropertyGrid = New System.Windows.Forms.Panel
        Me.pnlDoctorsList = New Infragistics.Win.Misc.UltraPanel
        Me.lvDoctors = New System.Windows.Forms.ListView
        Me.ColumnHeader1 = New System.Windows.Forms.ColumnHeader
        Me.colEmpID = New System.Windows.Forms.ColumnHeader
        Me.ColumnHeader2 = New System.Windows.Forms.ColumnHeader
        Me.UltraSplitter1 = New Infragistics.Win.Misc.UltraSplitter
        Me.pnlRemark = New System.Windows.Forms.Panel
        Me.txtRemarks = New Infragistics.Win.UltraWinEditors.UltraTextEditor
        Me.btnSaveRemark = New Infragistics.Win.Misc.UltraButton
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.Panel4 = New System.Windows.Forms.Panel
        Me.cbxDoctocContaining = New Infragistics.Win.UltraWinEditors.UltraComboEditor
        Me.lblPosType = New System.Windows.Forms.Label
        Me.Panel3 = New System.Windows.Forms.Panel
        Me.cbxPosType = New Infragistics.Win.UltraWinEditors.UltraComboEditor
        Me.splitter2 = New System.Windows.Forms.Splitter
        Me.pnlMonthViewMulti = New System.Windows.Forms.Panel
        Me.ultraMonthViewMulti1 = New Infragistics.Win.UltraWinSchedule.UltraMonthViewMulti
        Me.printPreviewDialog1 = New System.Windows.Forms.PrintPreviewDialog
        Me.bwLoadBBS = New System.ComponentModel.BackgroundWorker
        Me.pnlRight.SuspendLayout()
        Me.pnlGridList.SuspendLayout()
        CType(Me.ultraGrid1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraDataSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        CType(Me.ultraTimelineView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ultraWeekView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ultraMonthViewSingle1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ultraDayView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel5.SuspendLayout()
        CType(Me.grdBBS, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsBBS, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel8.SuspendLayout()
        CType(Me.dtpEndDate, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel7.SuspendLayout()
        CType(Me.dtpStartDate, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel6.SuspendLayout()
        CType(Me.ultraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlLeft.SuspendLayout()
        Me.pnlPropertyGrid.SuspendLayout()
        Me.pnlDoctorsList.ClientArea.SuspendLayout()
        Me.pnlRemark.SuspendLayout()
        CType(Me.txtRemarks, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.Panel4.SuspendLayout()
        CType(Me.cbxDoctocContaining, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel3.SuspendLayout()
        CType(Me.cbxPosType, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlMonthViewMulti.SuspendLayout()
        CType(Me.ultraMonthViewMulti1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlRight
        '
        Me.pnlRight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlRight.Controls.Add(Me.btnClose)
        Me.pnlRight.Controls.Add(Me.pnlGridList)
        Me.pnlRight.Controls.Add(Me.ultraTimelineView1)
        Me.pnlRight.Controls.Add(Me.ultraWeekView1)
        Me.pnlRight.Controls.Add(Me.ultraMonthViewSingle1)
        Me.pnlRight.Controls.Add(Me.ultraDayView1)
        Me.pnlRight.Controls.Add(Me.sptr)
        Me.pnlRight.Controls.Add(Me.Panel5)
        Me.pnlRight.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlRight.Location = New System.Drawing.Point(166, 62)
        Me.pnlRight.Name = "pnlRight"
        Me.pnlRight.Size = New System.Drawing.Size(802, 604)
        Me.pnlRight.TabIndex = 9
        '
        'btnClose
        '
        Me.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btnClose.Location = New System.Drawing.Point(468, 5)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(20, 15)
        Me.btnClose.TabIndex = 7
        Me.btnClose.Text = "close"
        Me.btnClose.UseVisualStyleBackColor = True
        Me.btnClose.Visible = False
        '
        'pnlGridList
        '
        Me.pnlGridList.Controls.Add(Me.ultraGrid1)
        Me.pnlGridList.Controls.Add(Me.Panel2)
        Me.pnlGridList.Location = New System.Drawing.Point(16, 377)
        Me.pnlGridList.Name = "pnlGridList"
        Me.pnlGridList.Size = New System.Drawing.Size(603, 228)
        Me.pnlGridList.TabIndex = 6
        Me.pnlGridList.Visible = False
        '
        'ultraGrid1
        '
        Me.ultraGrid1.DataSource = Me.UltraDataSource1
        Me.ultraGrid1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ultraGrid1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ultraGrid1.Location = New System.Drawing.Point(0, 31)
        Me.ultraGrid1.Name = "ultraGrid1"
        Me.ultraGrid1.Size = New System.Drawing.Size(603, 197)
        Me.ultraGrid1.TabIndex = 5
        '
        'UltraDataSource1
        '
        UltraDataColumn5.DataType = GetType(Date)
        UltraDataColumn6.DataType = GetType(Date)
        UltraDataBand1.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3, UltraDataColumn4, UltraDataColumn5, UltraDataColumn6, UltraDataColumn7})
        Me.UltraDataSource1.Band.ChildBands.AddRange(New Object() {UltraDataBand1})
        UltraDataColumn9.ReadOnly = Infragistics.Win.DefaultableBoolean.[True]
        Me.UltraDataSource1.Band.Columns.AddRange(New Object() {UltraDataColumn8, UltraDataColumn9, UltraDataColumn10, UltraDataColumn11})
        Me.UltraDataSource1.Band.Key = "doctor"
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.MistyRose
        Me.Panel2.Controls.Add(Me.lblDateRangeValue)
        Me.Panel2.Controls.Add(Me.lblDateRange)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(603, 31)
        Me.Panel2.TabIndex = 6
        '
        'lblDateRangeValue
        '
        Me.lblDateRangeValue.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblDateRangeValue.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDateRangeValue.Location = New System.Drawing.Point(139, 0)
        Me.lblDateRangeValue.Name = "lblDateRangeValue"
        Me.lblDateRangeValue.Size = New System.Drawing.Size(464, 31)
        Me.lblDateRangeValue.TabIndex = 1
        Me.lblDateRangeValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblDateRange
        '
        Me.lblDateRange.Dock = System.Windows.Forms.DockStyle.Left
        Me.lblDateRange.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDateRange.Location = New System.Drawing.Point(0, 0)
        Me.lblDateRange.Name = "lblDateRange"
        Me.lblDateRange.Size = New System.Drawing.Size(139, 31)
        Me.lblDateRange.TabIndex = 0
        Me.lblDateRange.Text = "選取時間範圍:"
        Me.lblDateRange.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'ultraTimelineView1
        '
        Me.ultraTimelineView1.CalendarInfo = Me.ultraCalendarInfo1
        Me.ultraTimelineView1.CalendarLook = Me.ultraCalendarLook1
        Me.ultraTimelineView1.ColumnWidth = 0
        Me.ultraTimelineView1.Location = New System.Drawing.Point(216, 200)
        Me.ultraTimelineView1.Name = "ultraTimelineView1"
        Me.ultraTimelineView1.PrimaryInterval = TimeInterval1
        Me.ultraTimelineView1.Size = New System.Drawing.Size(168, 160)
        Me.ultraTimelineView1.TabIndex = 4
        Me.ultraTimelineView1.Visible = False
        '
        'ultraCalendarInfo1
        '
        Me.ultraCalendarInfo1.AllowAllDayEvents = False
        Me.ultraCalendarInfo1.SettingsKey = ""
        '
        'ultraCalendarLook1
        '
        Me.ultraCalendarLook1.SettingsKey = ""
        Me.ultraCalendarLook1.ViewStyle = Infragistics.Win.UltraWinSchedule.ViewStyle.Office2007
        '
        'ultraWeekView1
        '
        Me.ultraWeekView1.CalendarInfo = Me.ultraCalendarInfo1
        Me.ultraWeekView1.CalendarLook = Me.ultraCalendarLook1
        Me.ultraWeekView1.Location = New System.Drawing.Point(16, 200)
        Me.ultraWeekView1.Name = "ultraWeekView1"
        Me.ultraWeekView1.Size = New System.Drawing.Size(184, 160)
        Me.ultraWeekView1.TabIndex = 2
        Me.ultraWeekView1.Visible = False
        '
        'ultraMonthViewSingle1
        '
        Me.ultraMonthViewSingle1.CalendarInfo = Me.ultraCalendarInfo1
        Me.ultraMonthViewSingle1.CalendarLook = Me.ultraCalendarLook1
        Me.ultraMonthViewSingle1.Location = New System.Drawing.Point(216, 24)
        Me.ultraMonthViewSingle1.Name = "ultraMonthViewSingle1"
        Me.ultraMonthViewSingle1.Size = New System.Drawing.Size(168, 152)
        Me.ultraMonthViewSingle1.TabIndex = 1
        Me.ultraMonthViewSingle1.Visible = False
        '
        'ultraDayView1
        '
        Me.ultraDayView1.CalendarInfo = Me.ultraCalendarInfo1
        Me.ultraDayView1.CalendarLook = Me.ultraCalendarLook1
        Me.ultraDayView1.Location = New System.Drawing.Point(16, 24)
        Me.ultraDayView1.Name = "ultraDayView1"
        Me.ultraDayView1.ShowClickToAddIndicator = Infragistics.Win.DefaultableBoolean.[False]
        Me.ultraDayView1.Size = New System.Drawing.Size(184, 160)
        Me.ultraDayView1.TabIndex = 0
        Me.ultraDayView1.Text = "ultraDayView1"
        Me.ultraDayView1.Visible = False
        '
        'sptr
        '
        Appearance1.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(207, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.sptr.Appearance = Appearance1
        Me.sptr.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(207, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.sptr.Dock = System.Windows.Forms.DockStyle.Right
        Me.sptr.Location = New System.Drawing.Point(499, 0)
        Me.sptr.Name = "sptr"
        Me.sptr.RestoreExtent = 256
        Me.sptr.Size = New System.Drawing.Size(12, 602)
        Me.sptr.TabIndex = 9
        '
        'Panel5
        '
        Me.Panel5.Controls.Add(Me.grdBBS)
        Me.Panel5.Controls.Add(Me.Panel8)
        Me.Panel5.Controls.Add(Me.Panel7)
        Me.Panel5.Controls.Add(Me.Panel6)
        Me.Panel5.Dock = System.Windows.Forms.DockStyle.Right
        Me.Panel5.Location = New System.Drawing.Point(511, 0)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Size = New System.Drawing.Size(289, 602)
        Me.Panel5.TabIndex = 8
        '
        'grdBBS
        '
        Me.grdBBS.DataSource = Me.dsBBS
        Appearance2.BackColor = System.Drawing.Color.White
        Appearance2.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Appearance2.BackGradientStyle = Infragistics.Win.GradientStyle.ForwardDiagonal
        Me.grdBBS.DisplayLayout.Appearance = Appearance2
        Me.grdBBS.DisplayLayout.InterBandSpacing = 10
        Appearance3.BackColor = System.Drawing.Color.Transparent
        Me.grdBBS.DisplayLayout.Override.CardAreaAppearance = Appearance3
        Appearance4.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(249, Byte), Integer))
        Appearance4.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Appearance4.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance4.ForeColor = System.Drawing.Color.Black
        Appearance4.TextHAlignAsString = "Left"
        Appearance4.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        Me.grdBBS.DisplayLayout.Override.HeaderAppearance = Appearance4
        Appearance5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Me.grdBBS.DisplayLayout.Override.RowAppearance = Appearance5
        Appearance6.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(249, Byte), Integer))
        Appearance6.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Appearance6.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Me.grdBBS.DisplayLayout.Override.RowSelectorAppearance = Appearance6
        Me.grdBBS.DisplayLayout.Override.RowSelectorWidth = 12
        Me.grdBBS.DisplayLayout.Override.RowSpacingBefore = 2
        Appearance7.BackColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Appearance7.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(249, Byte), Integer))
        Appearance7.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance7.ForeColor = System.Drawing.Color.Black
        Me.grdBBS.DisplayLayout.Override.SelectedRowAppearance = Appearance7
        Me.grdBBS.DisplayLayout.RowConnectorColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Me.grdBBS.DisplayLayout.RowConnectorStyle = Infragistics.Win.UltraWinGrid.RowConnectorStyle.Solid
        Me.grdBBS.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdBBS.Location = New System.Drawing.Point(0, 68)
        Me.grdBBS.Name = "grdBBS"
        Me.grdBBS.Size = New System.Drawing.Size(289, 534)
        Me.grdBBS.TabIndex = 1
        '
        'dsBBS
        '
        UltraDataColumn12.DataType = GetType(System.Guid)
        UltraDataColumn16.DataType = GetType(Date)
        Me.dsBBS.Band.Columns.AddRange(New Object() {UltraDataColumn12, UltraDataColumn13, UltraDataColumn14, UltraDataColumn15, UltraDataColumn16})
        '
        'Panel8
        '
        Me.Panel8.Controls.Add(Me.btnAddBBS)
        Me.Panel8.Controls.Add(Me.dtpEndDate)
        Me.Panel8.Controls.Add(Me.UltraLabel3)
        Me.Panel8.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel8.Location = New System.Drawing.Point(0, 49)
        Me.Panel8.Name = "Panel8"
        Me.Panel8.Size = New System.Drawing.Size(289, 19)
        Me.Panel8.TabIndex = 3
        '
        'btnAddBBS
        '
        Me.btnAddBBS.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnAddBBS.Location = New System.Drawing.Point(188, 0)
        Me.btnAddBBS.Name = "btnAddBBS"
        Me.btnAddBBS.Size = New System.Drawing.Size(79, 19)
        Me.btnAddBBS.TabIndex = 3
        Me.btnAddBBS.Text = "新增備忘錄"
        '
        'dtpEndDate
        '
        Me.dtpEndDate.Dock = System.Windows.Forms.DockStyle.Left
        Me.dtpEndDate.Location = New System.Drawing.Point(67, 0)
        Me.dtpEndDate.Name = "dtpEndDate"
        Me.dtpEndDate.Size = New System.Drawing.Size(121, 21)
        Me.dtpEndDate.TabIndex = 2
        '
        'UltraLabel3
        '
        Appearance8.BackColor = System.Drawing.Color.White
        Appearance8.TextHAlignAsString = "Center"
        Appearance8.TextVAlignAsString = "Middle"
        Me.UltraLabel3.Appearance = Appearance8
        Me.UltraLabel3.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel3.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel3.Name = "UltraLabel3"
        Me.UltraLabel3.Size = New System.Drawing.Size(67, 19)
        Me.UltraLabel3.TabIndex = 0
        Me.UltraLabel3.Text = "日期(迄): "
        '
        'Panel7
        '
        Me.Panel7.Controls.Add(Me.btnbbsSearch)
        Me.Panel7.Controls.Add(Me.dtpStartDate)
        Me.Panel7.Controls.Add(Me.UltraLabel2)
        Me.Panel7.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel7.Location = New System.Drawing.Point(0, 28)
        Me.Panel7.Name = "Panel7"
        Me.Panel7.Size = New System.Drawing.Size(289, 21)
        Me.Panel7.TabIndex = 2
        '
        'btnbbsSearch
        '
        Me.btnbbsSearch.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnbbsSearch.Location = New System.Drawing.Point(188, 0)
        Me.btnbbsSearch.Name = "btnbbsSearch"
        Me.btnbbsSearch.Size = New System.Drawing.Size(66, 21)
        Me.btnbbsSearch.TabIndex = 3
        Me.btnbbsSearch.Text = "查詢"
        '
        'dtpStartDate
        '
        Me.dtpStartDate.Dock = System.Windows.Forms.DockStyle.Left
        Me.dtpStartDate.Location = New System.Drawing.Point(67, 0)
        Me.dtpStartDate.Name = "dtpStartDate"
        Me.dtpStartDate.Size = New System.Drawing.Size(121, 21)
        Me.dtpStartDate.TabIndex = 1
        '
        'UltraLabel2
        '
        Appearance9.BackColor = System.Drawing.Color.White
        Appearance9.TextHAlignAsString = "Center"
        Appearance9.TextVAlignAsString = "Middle"
        Me.UltraLabel2.Appearance = Appearance9
        Me.UltraLabel2.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel2.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel2.Name = "UltraLabel2"
        Me.UltraLabel2.Size = New System.Drawing.Size(67, 21)
        Me.UltraLabel2.TabIndex = 0
        Me.UltraLabel2.Text = "日期(起): "
        '
        'Panel6
        '
        Me.Panel6.BackColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(175, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Panel6.Controls.Add(Me.UltraLabel1)
        Me.Panel6.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel6.Location = New System.Drawing.Point(0, 0)
        Me.Panel6.Name = "Panel6"
        Me.Panel6.Size = New System.Drawing.Size(289, 28)
        Me.Panel6.TabIndex = 0
        '
        'UltraLabel1
        '
        Appearance10.BackColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Appearance10.ForeColor = System.Drawing.Color.Yellow
        Appearance10.TextHAlignAsString = "Center"
        Appearance10.TextVAlignAsString = "Middle"
        Me.UltraLabel1.Appearance = Appearance10
        Me.UltraLabel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.UltraLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle))
        Me.UltraLabel1.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel1.Name = "UltraLabel1"
        Me.UltraLabel1.Size = New System.Drawing.Size(289, 25)
        Me.UltraLabel1.TabIndex = 0
        Me.UltraLabel1.Text = "備忘錄"
        '
        'contextMenu1
        '
        Me.contextMenu1.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.mnuEditOwner})
        '
        'mnuEditOwner
        '
        Me.mnuEditOwner.Index = 0
        Me.mnuEditOwner.Text = "Edit Owner"
        '
        'ultraSchedulePrintDocument1
        '
        Me.ultraSchedulePrintDocument1.SettingsKey = ""
        '
        'splitter1
        '
        Me.splitter1.BackColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(235, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.splitter1.Location = New System.Drawing.Point(162, 62)
        Me.splitter1.Name = "splitter1"
        Me.splitter1.Size = New System.Drawing.Size(4, 604)
        Me.splitter1.TabIndex = 8
        Me.splitter1.TabStop = False
        '
        '_frmAppointmentGrouping_Toolbars_Dock_Area_Top
        '
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Top.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Top.Location = New System.Drawing.Point(0, 0)
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Top.Name = "_frmAppointmentGrouping_Toolbars_Dock_Area_Top"
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Top.Size = New System.Drawing.Size(968, 62)
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Top.ToolbarsManager = Me.ultraToolbarsManager1
        '
        'ultraToolbarsManager1
        '
        Me.ultraToolbarsManager1.DesignerFlags = 1
        Me.ultraToolbarsManager1.DockWithinContainer = Me
        Me.ultraToolbarsManager1.DockWithinContainerBaseType = GetType(System.Windows.Forms.Form)
        Me.ultraToolbarsManager1.ImageTransparentColor = System.Drawing.Color.Magenta
        OptionSet1.AllowAllUp = False
        OptionSet2.AllowAllUp = False
        Me.ultraToolbarsManager1.OptionSets.Add(OptionSet1)
        Me.ultraToolbarsManager1.OptionSets.Add(OptionSet2)
        Me.ultraToolbarsManager1.SettingsKey = ""
        Me.ultraToolbarsManager1.ShowFullMenusDelay = 500
        Me.ultraToolbarsManager1.Style = Infragistics.Win.UltraWinToolbars.ToolbarStyle.Office2007
        UltraToolbar1.DockedColumn = 0
        UltraToolbar1.DockedRow = 0
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1, PopupMenuTool1, ButtonTool2})
        Appearance12.FontData.SizeInPoints = 12.0!
        UltraToolbar1.Settings.Appearance = Appearance12
        UltraToolbar1.Text = "tlbMainMenu"
        UltraToolbar2.DockedColumn = 0
        UltraToolbar2.DockedRow = 1
        ButtonTool3.InstanceProps.IsFirstInGroup = True
        ButtonTool5.InstanceProps.IsFirstInGroup = True
        StateButtonTool1.Checked = True
        StateButtonTool1.InstanceProps.IsFirstInGroup = True
        UltraToolbar2.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool3, ButtonTool4, ButtonTool5, StateButtonTool1, StateButtonTool2, StateButtonTool3, StateButtonTool4, StateButtonTool5, StateButtonTool6, LabelTool1, TextBoxTool1, TextBoxTool2, ButtonTool6})
        Appearance13.FontData.SizeInPoints = 9.0!
        UltraToolbar2.Settings.Appearance = Appearance13
        UltraToolbar2.Text = "tlbMainToolbar"
        Me.ultraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1, UltraToolbar2})
        Appearance14.Image = CType(resources.GetObject("Appearance14.Image"), Object)
        PopupMenuTool2.SharedPropsInternal.AppearancesSmall.Appearance = Appearance14
        PopupMenuTool2.SharedPropsInternal.Caption = "&New"
        PopupMenuTool2.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        PopupMenuTool2.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool7, ButtonTool8, ButtonTool9})
        Appearance15.Image = CType(resources.GetObject("Appearance15.Image"), Object)
        ButtonTool10.SharedPropsInternal.AppearancesSmall.Appearance = Appearance15
        ButtonTool10.SharedPropsInternal.Caption = "&Appointment"
        ButtonTool10.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool10.SharedPropsInternal.ToolTipText = "Add a new Appointment"
        Appearance16.Image = CType(resources.GetObject("Appearance16.Image"), Object)
        ButtonTool11.SharedPropsInternal.AppearancesSmall.Appearance = Appearance16
        ButtonTool11.SharedPropsInternal.Caption = "&Note"
        ButtonTool11.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool11.SharedPropsInternal.ToolTipText = "Add a new Note"
        Appearance17.Image = CType(resources.GetObject("Appearance17.Image"), Object)
        ButtonTool12.SharedPropsInternal.AppearancesSmall.Appearance = Appearance17
        ButtonTool12.SharedPropsInternal.Caption = "&Owner"
        ButtonTool12.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool12.SharedPropsInternal.ToolTipText = "Add a new Owner"
        Appearance18.Image = CType(resources.GetObject("Appearance18.Image"), Object)
        ButtonTool13.SharedPropsInternal.AppearancesSmall.Appearance = Appearance18
        ButtonTool13.SharedPropsInternal.Caption = "Color"
        ButtonTool13.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageOnlyOnToolbars
        ButtonTool13.SharedPropsInternal.ToolTipText = "Calendar Coloring"
        Appearance19.Image = Global.Clinic13.My.Resources.Resources.Appointment
        ButtonTool14.SharedPropsInternal.AppearancesSmall.Appearance = Appearance19
        ButtonTool14.SharedPropsInternal.Caption = "列印"
        StateButtonTool7.Checked = True
        StateButtonTool7.OptionSetKey = "DateButtons"
        Appearance20.Image = CType(resources.GetObject("Appearance20.Image"), Object)
        StateButtonTool7.SharedPropsInternal.AppearancesSmall.Appearance = Appearance20
        StateButtonTool7.SharedPropsInternal.Caption = "日"
        StateButtonTool7.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        StateButtonTool8.OptionSetKey = "DateButtons"
        Appearance21.Image = CType(resources.GetObject("Appearance21.Image"), Object)
        StateButtonTool8.SharedPropsInternal.AppearancesSmall.Appearance = Appearance21
        StateButtonTool8.SharedPropsInternal.Caption = "週"
        StateButtonTool8.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        StateButtonTool9.OptionSetKey = "DateButtons"
        Appearance22.Image = CType(resources.GetObject("Appearance22.Image"), Object)
        StateButtonTool9.SharedPropsInternal.AppearancesSmall.Appearance = Appearance22
        StateButtonTool9.SharedPropsInternal.Caption = "月"
        StateButtonTool9.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool15.SharedPropsInternal.Caption = "今日"
        ButtonTool15.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.TextOnlyAlways
        StateButtonTool10.OptionSetKey = "DateButtons"
        Appearance23.Image = CType(resources.GetObject("Appearance23.Image"), Object)
        StateButtonTool10.SharedPropsInternal.AppearancesSmall.Appearance = Appearance23
        StateButtonTool10.SharedPropsInternal.Caption = "工作日"
        StateButtonTool10.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        PopupMenuTool3.SharedPropsInternal.Caption = "檢視"
        StateButtonTool11.MenuDisplayStyle = Infragistics.Win.UltraWinToolbars.StateButtonMenuDisplayStyle.DisplayCheckmark
        StateButtonTool12.MenuDisplayStyle = Infragistics.Win.UltraWinToolbars.StateButtonMenuDisplayStyle.DisplayCheckmark
        StateButtonTool13.MenuDisplayStyle = Infragistics.Win.UltraWinToolbars.StateButtonMenuDisplayStyle.DisplayCheckmark
        PopupMenuTool3.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {StateButtonTool11, StateButtonTool12, StateButtonTool13, PopupMenuTool4})
        StateButtonTool14.MenuDisplayStyle = Infragistics.Win.UltraWinToolbars.StateButtonMenuDisplayStyle.DisplayCheckmark
        StateButtonTool14.OptionSetKey = "ViewStyle"
        StateButtonTool14.SharedPropsInternal.Caption = "Standard"
        StateButtonTool15.MenuDisplayStyle = Infragistics.Win.UltraWinToolbars.StateButtonMenuDisplayStyle.DisplayCheckmark
        StateButtonTool15.OptionSetKey = "ViewStyle"
        StateButtonTool15.SharedPropsInternal.Caption = "Office2003"
        Appearance24.Image = CType(resources.GetObject("Appearance24.Image"), Object)
        ButtonTool16.SharedPropsInternal.AppearancesSmall.Appearance = Appearance24
        ButtonTool16.SharedPropsInternal.Caption = "Edit Owners..."
        ButtonTool16.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ComboBoxTool1.DropDownStyle = Infragistics.Win.DropDownStyle.DropDown
        Appearance25.Image = CType(resources.GetObject("Appearance25.Image"), Object)
        ComboBoxTool1.SharedPropsInternal.AppearancesSmall.Appearance = Appearance25
        ComboBoxTool1.SharedPropsInternal.Caption = "Find an Owner"
        ComboBoxTool1.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ComboBoxTool1.SharedPropsInternal.Width = 150
        ComboBoxTool1.Text = "(Find an Owner)"
        ComboBoxTool1.ValueList = ValueList1
        PopupMenuTool5.SharedPropsInternal.Caption = "Office2007"
        StateButtonTool16.Checked = True
        StateButtonTool16.MenuDisplayStyle = Infragistics.Win.UltraWinToolbars.StateButtonMenuDisplayStyle.DisplayCheckmark
        StateButtonTool17.MenuDisplayStyle = Infragistics.Win.UltraWinToolbars.StateButtonMenuDisplayStyle.DisplayCheckmark
        StateButtonTool18.MenuDisplayStyle = Infragistics.Win.UltraWinToolbars.StateButtonMenuDisplayStyle.DisplayCheckmark
        PopupMenuTool5.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {StateButtonTool16, StateButtonTool17, StateButtonTool18})
        StateButtonTool19.MenuDisplayStyle = Infragistics.Win.UltraWinToolbars.StateButtonMenuDisplayStyle.DisplayCheckmark
        StateButtonTool19.OptionSetKey = "ViewStyle"
        StateButtonTool19.SharedPropsInternal.Caption = "VisualStudio2005"
        StateButtonTool20.Checked = True
        StateButtonTool20.MenuDisplayStyle = Infragistics.Win.UltraWinToolbars.StateButtonMenuDisplayStyle.DisplayCheckmark
        StateButtonTool20.OptionSetKey = "ViewStyle"
        StateButtonTool20.SharedPropsInternal.Caption = "Blue"
        StateButtonTool21.MenuDisplayStyle = Infragistics.Win.UltraWinToolbars.StateButtonMenuDisplayStyle.DisplayCheckmark
        StateButtonTool21.OptionSetKey = "ViewStyle"
        StateButtonTool21.SharedPropsInternal.Caption = "Black"
        StateButtonTool22.MenuDisplayStyle = Infragistics.Win.UltraWinToolbars.StateButtonMenuDisplayStyle.DisplayCheckmark
        StateButtonTool22.OptionSetKey = "ViewStyle"
        StateButtonTool22.SharedPropsInternal.Caption = "Silver"
        StateButtonTool23.OptionSetKey = "DateButtons"
        Appearance26.Image = CType(resources.GetObject("Appearance26.Image"), Object)
        StateButtonTool23.SharedPropsInternal.AppearancesSmall.Appearance = Appearance26
        StateButtonTool23.SharedPropsInternal.Caption = "時間軸"
        StateButtonTool23.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool17.SharedPropsInternal.Caption = "離開"
        ButtonTool17.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.TextOnlyAlways
        Appearance27.Image = Global.Clinic13.My.Resources.Resources.Appointment
        ButtonTool18.SharedPropsInternal.AppearancesSmall.Appearance = Appearance27
        ButtonTool18.SharedPropsInternal.Caption = "新增排程"
        ButtonTool18.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.TextOnlyAlways
        StateButtonTool24.OptionSetKey = "DateButtons"
        StateButtonTool24.SharedPropsInternal.Caption = "列表"
        StateButtonTool24.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.TextOnlyAlways
        LabelTool2.SharedPropsInternal.Caption = "目前客戶名稱"
        TextBoxTool3.Locked = True
        ButtonTool19.SharedPropsInternal.Caption = "指定目前客戶"
        ButtonTool19.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.TextOnlyAlways
        TextBoxTool4.Locked = True
        TextBoxTool4.SharedPropsInternal.Caption = "mnuCustID"
        ButtonTool20.SharedPropsInternal.Caption = "到預約查詢"
        ButtonTool20.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.TextOnlyAlways
        Me.ultraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {PopupMenuTool2, ButtonTool10, ButtonTool11, ButtonTool12, ButtonTool13, ButtonTool14, StateButtonTool7, StateButtonTool8, StateButtonTool9, ButtonTool15, StateButtonTool10, PopupMenuTool3, StateButtonTool14, StateButtonTool15, ButtonTool16, ComboBoxTool1, PopupMenuTool5, StateButtonTool19, StateButtonTool20, StateButtonTool21, StateButtonTool22, StateButtonTool23, ButtonTool17, ButtonTool18, StateButtonTool24, LabelTool2, TextBoxTool3, ButtonTool19, TextBoxTool4, ButtonTool20})
        '
        '_frmAppointmentGrouping_Toolbars_Dock_Area_Bottom
        '
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Bottom.Location = New System.Drawing.Point(0, 666)
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Bottom.Name = "_frmAppointmentGrouping_Toolbars_Dock_Area_Bottom"
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Bottom.Size = New System.Drawing.Size(968, 0)
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.ultraToolbarsManager1
        '
        '_frmAppointmentGrouping_Toolbars_Dock_Area_Left
        '
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Left.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Left.Location = New System.Drawing.Point(0, 62)
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Left.Name = "_frmAppointmentGrouping_Toolbars_Dock_Area_Left"
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Left.Size = New System.Drawing.Size(0, 604)
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Left.ToolbarsManager = Me.ultraToolbarsManager1
        '
        '_frmAppointmentGrouping_Toolbars_Dock_Area_Right
        '
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Right.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Right.Location = New System.Drawing.Point(968, 62)
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Right.Name = "_frmAppointmentGrouping_Toolbars_Dock_Area_Right"
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Right.Size = New System.Drawing.Size(0, 604)
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Right.ToolbarsManager = Me.ultraToolbarsManager1
        '
        'pnlLeft
        '
        Me.pnlLeft.BackColor = System.Drawing.Color.White
        Me.pnlLeft.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlLeft.Controls.Add(Me.pnlPropertyGrid)
        Me.pnlLeft.Controls.Add(Me.splitter2)
        Me.pnlLeft.Controls.Add(Me.pnlMonthViewMulti)
        Me.pnlLeft.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlLeft.Location = New System.Drawing.Point(0, 62)
        Me.pnlLeft.Name = "pnlLeft"
        Me.pnlLeft.Size = New System.Drawing.Size(162, 604)
        Me.pnlLeft.TabIndex = 7
        '
        'pnlPropertyGrid
        '
        Me.pnlPropertyGrid.Controls.Add(Me.pnlDoctorsList)
        Me.pnlPropertyGrid.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlPropertyGrid.Location = New System.Drawing.Point(0, 138)
        Me.pnlPropertyGrid.Name = "pnlPropertyGrid"
        Me.pnlPropertyGrid.Size = New System.Drawing.Size(160, 464)
        Me.pnlPropertyGrid.TabIndex = 3
        '
        'pnlDoctorsList
        '
        '
        '
        '
        Me.pnlDoctorsList.ClientArea.Controls.Add(Me.lvDoctors)
        Me.pnlDoctorsList.ClientArea.Controls.Add(Me.UltraSplitter1)
        Me.pnlDoctorsList.ClientArea.Controls.Add(Me.pnlRemark)
        Me.pnlDoctorsList.ClientArea.Controls.Add(Me.Panel1)
        Me.pnlDoctorsList.Controls.Add(Me.pnlDoctorsList.ClientArea)
        Me.pnlDoctorsList.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlDoctorsList.Location = New System.Drawing.Point(0, 0)
        Me.pnlDoctorsList.Name = "pnlDoctorsList"
        Me.pnlDoctorsList.Size = New System.Drawing.Size(160, 464)
        Me.pnlDoctorsList.TabIndex = 0
        '
        'lvDoctors
        '
        Me.lvDoctors.CheckBoxes = True
        Me.lvDoctors.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.ColumnHeader1, Me.colEmpID, Me.ColumnHeader2})
        Me.lvDoctors.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lvDoctors.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lvDoctors.FullRowSelect = True
        Me.lvDoctors.Location = New System.Drawing.Point(0, 84)
        Me.lvDoctors.Name = "lvDoctors"
        Me.lvDoctors.Size = New System.Drawing.Size(160, 178)
        Me.lvDoctors.TabIndex = 1
        Me.lvDoctors.UseCompatibleStateImageBehavior = False
        Me.lvDoctors.View = System.Windows.Forms.View.Details
        '
        'ColumnHeader1
        '
        Me.ColumnHeader1.Text = "顯示"
        Me.ColumnHeader1.Width = 57
        '
        'colEmpID
        '
        Me.colEmpID.Text = "emp_id"
        Me.colEmpID.Width = 0
        '
        'ColumnHeader2
        '
        Me.ColumnHeader2.Text = "姓名"
        Me.ColumnHeader2.Width = 87
        '
        'UltraSplitter1
        '
        Me.UltraSplitter1.BackColor = System.Drawing.Color.White
        Me.UltraSplitter1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.UltraSplitter1.Location = New System.Drawing.Point(0, 262)
        Me.UltraSplitter1.Name = "UltraSplitter1"
        Me.UltraSplitter1.RestoreExtent = 196
        Me.UltraSplitter1.Size = New System.Drawing.Size(160, 6)
        Me.UltraSplitter1.TabIndex = 3
        '
        'pnlRemark
        '
        Me.pnlRemark.Controls.Add(Me.txtRemarks)
        Me.pnlRemark.Controls.Add(Me.btnSaveRemark)
        Me.pnlRemark.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnlRemark.Enabled = False
        Me.pnlRemark.Location = New System.Drawing.Point(0, 268)
        Me.pnlRemark.Name = "pnlRemark"
        Me.pnlRemark.Size = New System.Drawing.Size(160, 196)
        Me.pnlRemark.TabIndex = 2
        '
        'txtRemarks
        '
        Me.txtRemarks.AcceptsReturn = True
        Appearance11.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
        Me.txtRemarks.Appearance = Appearance11
        Me.txtRemarks.AutoSize = False
        Me.txtRemarks.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
        Me.txtRemarks.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtRemarks.Location = New System.Drawing.Point(0, 23)
        Me.txtRemarks.Multiline = True
        Me.txtRemarks.Name = "txtRemarks"
        Me.txtRemarks.Scrollbars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtRemarks.Size = New System.Drawing.Size(160, 173)
        Me.txtRemarks.TabIndex = 1
        '
        'btnSaveRemark
        '
        Me.btnSaveRemark.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnSaveRemark.Location = New System.Drawing.Point(0, 0)
        Me.btnSaveRemark.Name = "btnSaveRemark"
        Me.btnSaveRemark.Size = New System.Drawing.Size(160, 23)
        Me.btnSaveRemark.TabIndex = 0
        Me.btnSaveRemark.Text = "更新備註"
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.Panel4)
        Me.Panel1.Controls.Add(Me.Panel3)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(160, 84)
        Me.Panel1.TabIndex = 0
        '
        'Panel4
        '
        Me.Panel4.Controls.Add(Me.cbxDoctocContaining)
        Me.Panel4.Controls.Add(Me.lblPosType)
        Me.Panel4.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel4.Location = New System.Drawing.Point(0, 26)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(160, 20)
        Me.Panel4.TabIndex = 5
        '
        'cbxDoctocContaining
        '
        Me.cbxDoctocContaining.Dock = System.Windows.Forms.DockStyle.Left
        Me.cbxDoctocContaining.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cbxDoctocContaining.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cbxDoctocContaining.Location = New System.Drawing.Point(83, 0)
        Me.cbxDoctocContaining.Name = "cbxDoctocContaining"
        Me.cbxDoctocContaining.Size = New System.Drawing.Size(55, 23)
        Me.cbxDoctocContaining.TabIndex = 2
        '
        'lblPosType
        '
        Me.lblPosType.Dock = System.Windows.Forms.DockStyle.Left
        Me.lblPosType.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPosType.Location = New System.Drawing.Point(0, 0)
        Me.lblPosType.Name = "lblPosType"
        Me.lblPosType.Size = New System.Drawing.Size(83, 20)
        Me.lblPosType.TabIndex = 0
        Me.lblPosType.Text = "畫面醫生數:"
        Me.lblPosType.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.cbxPosType)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel3.Location = New System.Drawing.Point(0, 0)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(160, 26)
        Me.Panel3.TabIndex = 4
        '
        'cbxPosType
        '
        Me.cbxPosType.Dock = System.Windows.Forms.DockStyle.Left
        Me.cbxPosType.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cbxPosType.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cbxPosType.Location = New System.Drawing.Point(0, 0)
        Me.cbxPosType.Name = "cbxPosType"
        Me.cbxPosType.Size = New System.Drawing.Size(138, 23)
        Me.cbxPosType.TabIndex = 3
        '
        'splitter2
        '
        Me.splitter2.Dock = System.Windows.Forms.DockStyle.Top
        Me.splitter2.Location = New System.Drawing.Point(0, 130)
        Me.splitter2.Name = "splitter2"
        Me.splitter2.Size = New System.Drawing.Size(160, 8)
        Me.splitter2.TabIndex = 1
        Me.splitter2.TabStop = False
        '
        'pnlMonthViewMulti
        '
        Me.pnlMonthViewMulti.BackColor = System.Drawing.Color.Transparent
        Me.pnlMonthViewMulti.Controls.Add(Me.ultraMonthViewMulti1)
        Me.pnlMonthViewMulti.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlMonthViewMulti.Location = New System.Drawing.Point(0, 0)
        Me.pnlMonthViewMulti.Name = "pnlMonthViewMulti"
        Me.pnlMonthViewMulti.Size = New System.Drawing.Size(160, 130)
        Me.pnlMonthViewMulti.TabIndex = 0
        '
        'ultraMonthViewMulti1
        '
        Me.ultraMonthViewMulti1.BackColor = System.Drawing.SystemColors.Window
        Me.ultraMonthViewMulti1.CalendarInfo = Me.ultraCalendarInfo1
        Me.ultraMonthViewMulti1.CalendarLook = Me.ultraCalendarLook1
        Me.ultraMonthViewMulti1.Dock = System.Windows.Forms.DockStyle.Left
        Me.ultraMonthViewMulti1.Location = New System.Drawing.Point(0, 0)
        Me.ultraMonthViewMulti1.MonthDimensions = New System.Drawing.Size(2, 1)
        Me.ultraMonthViewMulti1.Name = "ultraMonthViewMulti1"
        Me.ultraMonthViewMulti1.Size = New System.Drawing.Size(284, 124)
        Me.ultraMonthViewMulti1.TabIndex = 0
        '
        'printPreviewDialog1
        '
        Me.printPreviewDialog1.AutoScrollMargin = New System.Drawing.Size(0, 0)
        Me.printPreviewDialog1.AutoScrollMinSize = New System.Drawing.Size(0, 0)
        Me.printPreviewDialog1.ClientSize = New System.Drawing.Size(400, 300)
        Me.printPreviewDialog1.Enabled = True
        Me.printPreviewDialog1.Icon = CType(resources.GetObject("printPreviewDialog1.Icon"), System.Drawing.Icon)
        Me.printPreviewDialog1.Name = "printPreviewDialog1"
        Me.printPreviewDialog1.Visible = False
        '
        'bwLoadBBS
        '
        '
        'frmAppointment_1
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.CancelButton = Me.btnClose
        Me.ClientSize = New System.Drawing.Size(968, 666)
        Me.Controls.Add(Me.pnlRight)
        Me.Controls.Add(Me.splitter1)
        Me.Controls.Add(Me.pnlLeft)
        Me.Controls.Add(Me._frmAppointmentGrouping_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._frmAppointmentGrouping_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._frmAppointmentGrouping_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me._frmAppointmentGrouping_Toolbars_Dock_Area_Top)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!)
        Me.Name = "frmAppointment_1"
        Me.ShowIcon = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "預約/排程"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.pnlRight.ResumeLayout(False)
        Me.pnlGridList.ResumeLayout(False)
        CType(Me.ultraGrid1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraDataSource1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        CType(Me.ultraTimelineView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ultraWeekView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ultraMonthViewSingle1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ultraDayView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel5.ResumeLayout(False)
        CType(Me.grdBBS, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsBBS, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel8.ResumeLayout(False)
        Me.Panel8.PerformLayout()
        CType(Me.dtpEndDate, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel7.ResumeLayout(False)
        Me.Panel7.PerformLayout()
        CType(Me.dtpStartDate, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel6.ResumeLayout(False)
        CType(Me.ultraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlLeft.ResumeLayout(False)
        Me.pnlPropertyGrid.ResumeLayout(False)
        Me.pnlDoctorsList.ClientArea.ResumeLayout(False)
        Me.pnlRemark.ResumeLayout(False)
        CType(Me.txtRemarks, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel4.ResumeLayout(False)
        Me.Panel4.PerformLayout()
        CType(Me.cbxDoctocContaining, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        CType(Me.cbxPosType, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlMonthViewMulti.ResumeLayout(False)
        CType(Me.ultraMonthViewMulti1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

#End Region

#Region " Member variables "

    Private _ultraDayViewAppointmentGroupingProperties As UltraDayViewAppointmentGroupingProperties = Nothing
    Private _ultraWeekViewAppointmentGroupingProperties As UltraMonthViewSingleBaseAppointmentGroupingProperties = Nothing
    Private _ultraMonthViewSingleAppointmentGroupingProperties As UltraMonthViewSingleBaseAppointmentGroupingProperties = Nothing
    Private _ultraTimelineViewAppointmentGroupingProperties As UltraTimelineViewAppointmentGroupingProperties = Nothing
    Private _ownerAtPoint As Infragistics.Win.UltraWinSchedule.Owner = Nothing

#End Region   'Member variables

#Region " Event handlers"

    ' Handles the UltraToolbarsManager's 'ToolClick' event
    Private Sub ultraToolbarsManager1_ToolClick(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles ultraToolbarsManager1.ToolClick
        '	Get the current ActiveDay, and get its date.
        Dim day As Infragistics.Win.UltraWinSchedule.Day = Me.ultraCalendarInfo1.ActiveDay
        Dim _date As DateTime = IIf(Not day Is Nothing, day.Date, DateTime.Today)

        Select Case (e.Tool.Key)
            Case "Today"
                '	Set the ActiveDay to the current date
                day = Me.ultraCalendarInfo1.GetDay(DateTime.Today, True)
                Me.ultraCalendarInfo1.ActiveDay = day

                '	Reset the SelectedDateRanges collection
                Dim workWeek As StateButtonTool = DirectCast(Me.ultraToolbarsManager1.Tools("WorkWeek"), StateButtonTool)
                If (workWeek.Checked) Then
                    Me.SelectWorkWeek(DateTime.Today)
                Else
                    Me.SelectActiveDay()
                End If
            Case "Day", "WorkWeek", "Week", "Month", "Timeline", "mnuGrid"
                '	Initially hide the schedule controls
                Me.ultraDayView1.Visible = False
                Me.ultraWeekView1.Visible = False
                Me.ultraMonthViewSingle1.Visible = False
                Me.ultraTimelineView1.Visible = False
                pnlGridList.Visible = False
                If (e.Tool.Key = "Day" OrElse e.Tool.Key = "WorkWeek") Then
                    '	For 'Work Week', set the SelectedDateRanges to a 5-day
                    '	range of dates, beginning with the first Monday in the
                    '	current week.
                    If (e.Tool.Key = "WorkWeek") Then
                        Me.SelectWorkWeek(_date)
                    Else
                        '	For 'Day', clear the SelectedDateRanges collection,
                        '	and reset it to contain only the current day
                        Me.SelectActiveDay()
                    End If

                    '	Set up the property grid to display the UltraDayView's
                    '	appointment grouping related properties
                    'Me.propertyGrid1.SelectedObject = Me.UltraDayViewAppointmentGroupingProperties

                    '	Show the UltraDayView control
                    Me.ultraDayView1.Dock = DockStyle.Fill
                    Me.ultraDayView1.Visible = True
                Else
                    '	For 'Week' and 'Month', clear the SelectedDateRanges collection,
                    '	and reset it to contain only the current day
                    Me.SelectActiveDay()

                    If (e.Tool.Key = "Week") Then

                        '	Set up the property grid to display the UltraWeekView's
                        '	appointment grouping related properties
                        'Me.propertyGrid1.SelectedObject = Me.UltraWeekViewAppointmentGroupingProperties

                        '	Show the UltraWeekView control
                        Me.ultraWeekView1.Dock = DockStyle.Fill
                        Me.ultraWeekView1.Visible = True
                    Else
                        If (e.Tool.Key = "Month") Then
                            '	Set up the property grid to display the UltraMonthViewSingle's
                            '	appointment grouping related properties
                            'Me.propertyGrid1.SelectedObject = Me.UltraMonthViewSingleAppointmentGroupingProperties

                            '	Show the UltraMonthViewSingle control
                            Me.ultraMonthViewSingle1.Dock = DockStyle.Fill
                            Me.ultraMonthViewSingle1.Visible = True
                        Else
                            If (e.Tool.Key = "Timeline") Then
                                '	Set up the property grid to display the UltraTimelineView's
                                '	appointment grouping related properties
                                'Me.propertyGrid1.SelectedObject = Me.UltraTimelineViewAppointmentGroupingProperties

                                '	Show the UltraTimelineView control
                                Me.ultraTimelineView1.Dock = DockStyle.Fill
                                Me.ultraTimelineView1.Visible = True
                            ElseIf e.Tool.Key = "mnuGrid" Then
                                UpdateGridTable()

                                pnlGridList.Dock = DockStyle.Fill
                                pnlGridList.Visible = True
                            Else
                            End If
                        End If
                    End If
                End If
            Case "menuMain_File_Exit"
                Me.Close()
            Case "menuMain_View_Standard"
                Me.ultraToolbarsManager1.Style = ToolbarStyle.OfficeXP
                Me.ultraCalendarLook1.ViewStyle = ViewStyle.Standard
                Me.ultraMonthViewMulti1.BorderStyle = UIElementBorderStyle.None
                Me.UpdateColors()
            Case "menuMain_View_Office2003"
                Me.ultraToolbarsManager1.Style = ToolbarStyle.Office2003
                Me.ultraCalendarLook1.ViewStyle = ViewStyle.Office2003
                Me.ultraMonthViewMulti1.BorderStyle = UIElementBorderStyle.Default
                Me.UpdateColors()
            Case "menuMain_View_VisualStudio2005"
                Me.ultraToolbarsManager1.Style = ToolbarStyle.VisualStudio2005
                Me.ultraCalendarLook1.ViewStyle = ViewStyle.VisualStudio2005
                Me.ultraMonthViewMulti1.BorderStyle = UIElementBorderStyle.Default
                Me.UpdateColors()
            Case "menuMain_View_Office2007_Blue", "menuMain_View_Office2007_Black", "menuMain_View_Office2007_Silver"
                '   Set the static 'ColorScheme' property to either 'Black',
                '	'Blue', or 'Silver', depending on which was selected.
                If e.Tool.Key = "menuMain_View_Office2007_Blue" Then
                    Office2007ColorTable.ColorScheme = Office2007ColorScheme.Blue
                ElseIf e.Tool.Key = "menuMain_View_Office2007_Black" Then
                    Office2007ColorTable.ColorScheme = Office2007ColorScheme.Black
                ElseIf e.Tool.Key = "menuMain_View_Office2007_Silver" Then
                    Office2007ColorTable.ColorScheme = Office2007ColorScheme.Silver
                End If

                Me.ultraToolbarsManager1.Style = ToolbarStyle.Office2007
                Me.ultraCalendarLook1.ViewStyle = ViewStyle.Office2007
                Me.ultraMonthViewMulti1.BorderStyle = UIElementBorderStyle.Default
                Me.UpdateColors()
            Case "mnuAppoint"
                If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_insert, True) Then
                    Exit Sub
                End If

                Tool_AddNew()
            Case "mnuAssignCust"
                Tool_AssignCustomer()
            Case "mnuAppointmentSeach"
                If Not Emp.Permission("ModApp", Emp.enuPermissionType.enable_access, True) Then
                    Exit Sub
                End If
                My.Forms.FrmAppointmentSearch.Show(My.Forms.main)
                Me.Close() ' Me.DialogResult = Windows.Forms.DialogResult.OK
        End Select
    End Sub

    Private _GoToForm As String = Nothing
    Public Property GoToForm() As String
        Get
            Return _GoToForm
        End Get
        Set(ByVal value As String)
            _GoToForm = value
        End Set
    End Property

    Sub UpdateGridTable()
        'UltraDataSource1.Rows.SetCount(DoctorLst.Count)
        Dim sRange As SelectedDateRanges = ultraCalendarInfo1.SelectedDateRanges
        If sRange.Count > 0 Then
            lblDateRangeValue.Text = String.Format("{0}-{1}", sRange(0).StartDate.ToString("yyyy/MM/dd"), sRange(0).EndDate.ToString("yyyy/MM/dd"))
            Dim qryApp = From app In AppointmentLst Join dr In DoctorLst On dr.emp_id Equals app.emp_id Where app.StartDateTime >= sRange(0).StartDate AndAlso app.EndDateTime < sRange(0).EndDate.AddDays(1) _
                         Select app, dr.emp_name

            'UltraGrid1.DataSource = DoctorLst   'AppointmentLst.Where(Function(p) p.StartDateTime >= sRange(0).StartDate AndAlso p.EndDateTime < sRange(0).EndDate.AddDays(1)).ToList
            UltraDataSource1.Rows.SetCount(DoctorLst.Count)
            Dim strEmpID As String = ""
            For j As Integer = 0 To DoctorLst.Count - 1
                strEmpID = DoctorLst(j).emp_id
                Dim qry = AppointmentLst.Where(Function(p) p.emp_id = strEmpID AndAlso p.StartDateTime >= sRange(0).StartDate AndAlso p.EndDateTime < sRange(0).EndDate.AddDays(1)).ToList
                Dim item As UltraDataRow = UltraDataSource1.Rows(j)
                item.SetCellValue("cnt", qry.Count)
                item.GetChildRows("appointment").SetCount(qry.Count)
                For i As Integer = 0 To qry.Count - 1
                    With item.GetChildRows("appointment")(i)
                        .SetCellValue("cust_name", qry(i).cust_name)
                        If qry(i).cust_id <> "HOLIDAY" Then
                            .SetCellValue("order_num", qry(i).order_num)
                        End If
                        .SetCellValue("StartDateTime", qry(i).StartDateTime)
                        .SetCellValue("EndDateTime", qry(i).EndDateTime)
                        .SetCellValue("Description", qry(i).Description)
                    End With
                Next

            Next
        End If
    End Sub

    Sub Tool_AddNew()
        '新增預約排程
        Dim appEditor As FrmAppointmentEditor = OpenAppointmentEditor(Factory.enuFormMode.Create)
        If appEditor IsNot Nothing Then
            If appEditor.ShowDialog = Windows.Forms.DialogResult.OK Then
                Dim pkey = appEditor.appObj.pkey
                If AppointmentLst.Where(Function(p) p.pkey = pkey).Count = 0 Then
                    AppointmentLst.Add(appEditor.appObj)
                End If
            Else
                ultraCalendarInfo1.Appointments.Remove(appEditor.appointmentObj)
            End If
        End If
    End Sub

    Sub Tool_AssignCustomer()
        Using frmSelect As New Selectors.frmSelectCustomer
            If frmSelect.ShowDialog = Windows.Forms.DialogResult.OK Then
                Dim cst As customer = frmSelect.returnCustomer
                CType(ultraToolbarsManager1.Tools("mnuCustID"), TextBoxTool).Text = cst.cust_id
                CType(ultraToolbarsManager1.Tools("mnuCustID"), TextBoxTool).Tag = cst
                CType(ultraToolbarsManager1.Tools("mnuCustName"), TextBoxTool).Text = cst.cust_name
            Else
                CType(ultraToolbarsManager1.Tools("mnuCustID"), TextBoxTool).Text = String.Empty
                CType(ultraToolbarsManager1.Tools("mnuCustID"), TextBoxTool).Tag = Nothing
                CType(ultraToolbarsManager1.Tools("mnuCustName"), TextBoxTool).Text = String.Empty
            End If
        End Using
    End Sub

    Sub GetStartEndDateTime(ByRef startDateTime As DateTime, ByRef endDateTime As DateTime)
        If ultraDayView1.Visible Then
            startDateTime = ultraDayView1.SelectedTimeSlotRange.StartDateTime
            endDateTime = ultraDayView1.SelectedTimeSlotRange.EndDateTime
        ElseIf ultraWeekView1.Visible Then
            startDateTime = New DateTime(ultraCalendarInfo1.SelectedDateRanges(0).StartDate.Year, ultraCalendarInfo1.SelectedDateRanges(0).StartDate.Month, ultraCalendarInfo1.SelectedDateRanges(0).StartDate.Day, 8, 0, 0)
            endDateTime = New DateTime(ultraCalendarInfo1.SelectedDateRanges(0).StartDate.Year, ultraCalendarInfo1.SelectedDateRanges(0).StartDate.Month, ultraCalendarInfo1.SelectedDateRanges(0).StartDate.Day, 17, 30, 0)
        ElseIf ultraMonthViewSingle1.Visible Then
            startDateTime = New DateTime(ultraCalendarInfo1.SelectedDateRanges(0).StartDate.Year, ultraCalendarInfo1.SelectedDateRanges(0).StartDate.Month, ultraCalendarInfo1.SelectedDateRanges(0).StartDate.Day, 8, 0, 0)
            endDateTime = New DateTime(ultraCalendarInfo1.SelectedDateRanges(0).StartDate.Year, ultraCalendarInfo1.SelectedDateRanges(0).StartDate.Month, ultraCalendarInfo1.SelectedDateRanges(0).StartDate.Day, 17, 30, 0)
        ElseIf ultraTimelineView1.Visible Then
            startDateTime = ultraTimelineView1.SelectedDateTimeRange.StartDateTime
            endDateTime = ultraTimelineView1.SelectedDateTimeRange.EndDateTime
        Else
            startDateTime = New DateTime(Now.Year, Now.Month, Now.Day, 8, 0, 0)
            endDateTime = New DateTime(Now.Year, Now.Month, Now.Day, 8, 30, 0)
        End If
    End Sub
    ''' <summary>
    ''' 產生排程約
    ''' </summary>
    ''' <remarks></remarks>
    Function OpenAppointmentEditor(ByVal formMode As BeautyBase.Factory.enuFormMode, Optional ByVal existingAppointment As Appointment = Nothing) As FrmAppointmentEditor
        Dim assignedDoctor As Owner = Nothing
        Dim appointmentObj As Appointment = Nothing

        '取得Appointment物件
        Select Case formMode
            Case Factory.enuFormMode.Create
                '取得指定醫生
                If String.IsNullOrEmpty(currentSelectedDoctor) Then
                    Dim frmEmp As New Selectors.frmSelectEmp
                    frmEmp.specifiedPosition = 1 '指定醫生群
                    If frmEmp.ShowDialog = Windows.Forms.DialogResult.OK Then
                        Dim empObj As empp010 = frmEmp.returnEMP
                        currentSelectedDoctor = empObj.emp_id
                    Else
                        If appointmentObj IsNot Nothing Then
                            ultraCalendarInfo1.Appointments.Remove(appointmentObj)
                        End If
                        'MessageBox.Show("請先選擇指定醫生", "新增預約排程提示", MessageBoxButtons.OK)
                        Return Nothing
                    End If
                End If

                appointmentObj = Me.ultraCalendarInfo1.Appointments.Add(DateTime.Now, DateTime.Now.AddMinutes(30.0), "")
                appointmentObj.DataKey = Guid.NewGuid
                For Each item In ultraCalendarInfo1.Owners
                    If item.Key = currentSelectedDoctor Then
                        assignedDoctor = item
                        appointmentObj.Owner = assignedDoctor
                        Exit For
                    End If
                Next

                '指定時間
                Dim startDateTime As DateTime, endDateTime As DateTime
                GetStartEndDateTime(startDateTime, endDateTime)

                If startDateTime.Year = 1 Then
                    startDateTime = New DateTime(Now.Year, Now.Month, Now.Day, startDateTime.Hour, startDateTime.Minute, startDateTime.Second)
                End If
                If endDateTime.Year = 1 Then
                    endDateTime = New DateTime(Now.Year, Now.Month, Now.Day, endDateTime.Hour, endDateTime.Minute, endDateTime.Second)
                End If

                appointmentObj.StartDateTime = startDateTime
                If endDateTime.Minute Mod 15 <> 0 Then
                    appointmentObj.EndDateTime = endDateTime.AddMinutes(15 - (endDateTime.Minute Mod 15))
                Else
                    appointmentObj.EndDateTime = endDateTime
                End If
            Case Factory.enuFormMode.Edit
                appointmentObj = existingAppointment
                assignedDoctor = existingAppointment.Owner
        End Select


        '取得客戶訂單
        Dim strOrder_Num As String = ""
        Dim ord_Item As ord010_item = Nothing
        Dim ord_header As ord010 = Nothing
        If String.IsNullOrEmpty(CType(ultraToolbarsManager1.Tools("mnuCustName"), TextBoxTool).Text & "") Then
            Using frmSelect As New Selectors.frmSelectCustomer
                frmSelect.targetValue = Selectors.frmSelectCustomer.enuTargetValue.Order_Num
                If frmSelect.ShowDialog = Windows.Forms.DialogResult.OK Then
                    ord_header = frmSelect.orderHeader
                    Dim cst As customer = frmSelect.returnCustomer
                    If frmSelect.targetValue = Selectors.frmSelectCustomer.enuTargetValue.NewCustomer Then
                        appointmentObj.Subject = "姓名: " & frmSelect.cust_name
                    Else
                        ord_Item = frmSelect.orderItem
                        CType(ultraToolbarsManager1.Tools("mnuCustID"), TextBoxTool).Text = cst.cust_id
                        CType(ultraToolbarsManager1.Tools("mnuCustID"), TextBoxTool).Tag = cst
                        CType(ultraToolbarsManager1.Tools("mnuCustName"), TextBoxTool).Text = cst.cust_name

                        If ord_header IsNot Nothing Then
                            strOrder_Num = ord_header.order_num
                            appointmentObj.Location = strOrder_Num
                        ElseIf ord_Item IsNot Nothing Then
                            strOrder_Num = ord_Item.order_num
                            appointmentObj.Location = strOrder_Num
                        End If

                        Dim strOrderItem As String = ""
                        If frmSelect.orderItem IsNot Nothing Then
                            strOrderItem = String.Format("{0}/{1}/{2}", frmSelect.orderItem.master_name, frmSelect.orderItem.item_name, frmSelect.orderItem.detail_name)
                        End If
                        appointmentObj.Subject = String.Format("姓名:{0}{4}{1}" & vbCrLf & "聯絡電話: {2}" & vbCrLf & "生日: {3}", cst.cust_name, IIf(Not String.IsNullOrEmpty(strOrderItem), vbCrLf & "療程項目: " & strOrderItem, ""), cst.phone_mobile, Factory.ConvertDateToTwnDate(cst.birthday), IIf(Not String.IsNullOrEmpty(strOrder_Num), vbCrLf & "訂單編號: " & strOrder_Num, ""))
                    End If

                Else
                    CType(ultraToolbarsManager1.Tools("mnuCustID"), TextBoxTool).Text = String.Empty
                    CType(ultraToolbarsManager1.Tools("mnuCustID"), TextBoxTool).Tag = Nothing
                    CType(ultraToolbarsManager1.Tools("mnuCustName"), TextBoxTool).Text = String.Empty
                    MessageBox.Show("在指定預約排程前, 請先指定客戶", "新增預約排程提示", MessageBoxButtons.OK)
                    ultraCalendarInfo1.Appointments.Remove(appointmentObj)
                    Return Nothing
                End If
            End Using
        Else
            If formMode = Factory.enuFormMode.Edit Then
                Dim pkey As Guid = existingAppointment.DataKey
                Dim lst = AppointmentLst.Where(Function(p) p.pkey = pkey).FirstOrDefault
                If lst IsNot Nothing AndAlso lst.orditem_pkey.HasValue Then
                    ord_Item = OrderFactory.GetOrderItemByItemPkey(lst.orditem_pkey)
                End If
            Else
                Using frmSelect As New Selectors.frmSelectCustomer
                    frmSelect.targetValue = Selectors.frmSelectCustomer.enuTargetValue.Order_Num
                    frmSelect.returnCustomer = CType(ultraToolbarsManager1.Tools("mnuCustID"), TextBoxTool).Tag
                    If frmSelect.ShowDialog = Windows.Forms.DialogResult.OK Then
                        If frmSelect.targetValue = Selectors.frmSelectCustomer.enuTargetValue.NewCustomer Then
                            Dim strCustName As String = frmSelect.cust_name
                            appointmentObj.Subject = String.Format("姓名:{0}", strCustName)
                        Else
                            Dim cst As customer = frmSelect.returnCustomer
                            ord_header = frmSelect.orderHeader
                            ord_Item = frmSelect.orderItem
                            CType(ultraToolbarsManager1.Tools("mnuCustID"), TextBoxTool).Text = cst.cust_id
                            CType(ultraToolbarsManager1.Tools("mnuCustID"), TextBoxTool).Tag = cst
                            CType(ultraToolbarsManager1.Tools("mnuCustName"), TextBoxTool).Text = cst.cust_name
                            'appointmentObj.Subject = cst.cust_name

                            If ord_header IsNot Nothing Then
                                strOrder_Num = ord_header.order_num
                                appointmentObj.Location = strOrder_Num
                            End If
                            If ord_Item IsNot Nothing Then
                                strOrder_Num = ord_Item.order_num
                                appointmentObj.Location = strOrder_Num
                            End If

                            Dim strOrderItem As String = ""
                            If frmSelect.orderItem IsNot Nothing Then
                                strOrderItem = String.Format("{0}/{1}/{2}", frmSelect.orderItem.master_name, frmSelect.orderItem.item_name, frmSelect.orderItem.detail_name)
                            End If
                            If cst IsNot Nothing Then
                                appointmentObj.Subject = String.Format("姓名:{0}{4}{1}" & vbCrLf & "聯絡電話: {2}" & vbCrLf & "生日: {3}", cst.cust_name, IIf(Not String.IsNullOrEmpty(strOrderItem), vbCrLf & "療程項目: " & strOrderItem, ""), cst.phone_mobile, Factory.ConvertDateToTwnDate(cst.birthday), IIf(Not String.IsNullOrEmpty(strOrder_Num), vbCrLf & "訂單編號: " & strOrder_Num, ""))
                            ElseIf Not String.IsNullOrEmpty(frmSelect.cust_name) Then
                                Dim strCustName As String = frmSelect.cust_name
                                appointmentObj.Subject = String.Format("姓名:{0}", strCustName)
                            End If
                        End If
                    Else
                        CType(ultraToolbarsManager1.Tools("mnuCustID"), TextBoxTool).Text = String.Empty
                        CType(ultraToolbarsManager1.Tools("mnuCustID"), TextBoxTool).Tag = Nothing
                        CType(ultraToolbarsManager1.Tools("mnuCustName"), TextBoxTool).Text = String.Empty
                        If frmSelect.targetValue = Selectors.frmSelectCustomer.enuTargetValue.NewCustomer Then
                            Dim strCustName As String = frmSelect.cust_name
                            appointmentObj.Subject = String.Format("姓名:{0}", strCustName)
                        Else
                            Dim cst As customer = frmSelect.returnCustomer
                            appointmentObj.Location = ""

                            Dim strOrderItem As String = ""
                            If frmSelect.orderItem IsNot Nothing Then
                                strOrder_Num = frmSelect.orderItem.order_num
                                strOrderItem = String.Format("{0}/{1}/{2}", frmSelect.orderItem.master_name, frmSelect.orderItem.item_name, frmSelect.orderItem.detail_name)
                            End If
                            appointmentObj.Subject = String.Format("姓名:{0}{4}{1}" & vbCrLf & "聯絡電話: {2}" & vbCrLf & "生日: {3}", cst.cust_name, IIf(Not String.IsNullOrEmpty(strOrderItem), vbCrLf & "療程項目: " & strOrderItem, ""), cst.phone_mobile, Factory.ConvertDateToTwnDate(cst.birthday), IIf(Not String.IsNullOrEmpty(strOrder_Num), vbCrLf & "訂單編號: " & strOrder_Num, ""))
                        End If
                    End If
                End Using
            End If
        End If

        Dim AppEditor As New FrmAppointmentEditor
        AppEditor.ordItem = ord_Item
        AppEditor.ordHeader = ord_header
        AppEditor.currentFormMode = formMode
        AppEditor.currentCalendarInfo = ultraCalendarInfo1
        AppEditor.appointmentObj = appointmentObj
        AppEditor.assignedDoctor = assignedDoctor
        AppEditor.currentCustomer = CType(ultraToolbarsManager1.Tools("mnuCustID"), TextBoxTool).Tag
        Return AppEditor
    End Function
    Private Sub frmAppointment_FormClosed(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed
        'My.Forms.MainMenu.MdiParent = Me.MdiParent
        'My.Forms.MainMenu.Show()
    End Sub

    Dim AppointmentLst As List(Of BeautyDAL.appointmentB)
    Dim DoctorLst As List(Of v_Doctor)

    Sub LoadPosType()
        cbxPosType.DataSource = LookupFactory.GetSchedulePositionType()
        cbxPosType.DisplayMember = "position"
        cbxPosType.ValueMember = "position_id"
    End Sub
    Sub InitLoad()
        LoadPosType()
        Dim lookupObj As New List(Of LookupString)

        lookupObj.Add(New LookupString() With {.descr = "1人", .code = 1})
        lookupObj.Add(New LookupString() With {.descr = "2人", .code = 2})
        lookupObj.Add(New LookupString() With {.descr = "3人", .code = 3})
        lookupObj.Add(New LookupString() With {.descr = "4人", .code = 4})
        lookupObj.Add(New LookupString() With {.descr = "5人", .code = 5})

        cbxDoctocContaining.DataSource = lookupObj
        cbxDoctocContaining.DisplayMember = "descr"
        cbxDoctocContaining.ValueMember = "code"
        cbxDoctocContaining.Value = 5


        LoadBindingData()
        LoadDoctorList()

        dtpEndDate.Value = Date.Today
        dtpStartDate.Value = Date.Today.AddMonths(-1)


        btnbbsSearch.PerformClick()
    End Sub

    Sub LoadDoctorList()
        lvDoctors.Items.Clear()
        Dim lvItem As ListViewItem
        For Each item In DoctorLst
            lvItem = New ListViewItem
            lvItem.SubItems.Add(New ListViewItem.ListViewSubItem(lvItem, item.emp_id))
            lvItem.SubItems.Add(New ListViewItem.ListViewSubItem(lvItem, item.emp_name))
            lvItem.SubItems.Add(New ListViewItem.ListViewSubItem(lvItem, item.email))
            lvDoctors.Items.Add(lvItem)
            lvItem.Checked = item.Visible
        Next

    End Sub

    Sub LoadBindingData()
        AppointmentLst = ScheduleFactory.GetAppointments
        DoctorLst = ScheduleFactory.GetDoctors(1)
    End Sub

    ' Handles the Form's 'Load' event
    Private Sub frmAppointmentGrouping_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            InitLoad()
            '	Hook the MouseDown events for the schedule controls
            AddHandler ultraDayView1.MouseDown, AddressOf Me.scheduleControl_MouseDown
            AddHandler ultraWeekView1.MouseDown, AddressOf Me.scheduleControl_MouseDown
            AddHandler Me.ultraMonthViewSingle1.MouseDown, AddressOf Me.scheduleControl_MouseDown
            AddHandler Me.ultraTimelineView1.MouseDown, AddressOf Me.scheduleControl_MouseDown

            '	Add some owners
            'AddOwners()
            Me.ultraCalendarInfo1.Owners.UnassignedOwner.Visible = False
            SetDoctorsBindings()
            'SetAppointmentBindings()

            'Set some control properties to highlight the Appointment Grouping features
            Me.ultraDayView1.GroupingStyle = DayViewGroupingStyle.DateWithinOwner
            Me.ultraDayView1.MinimumColumnWidth = 150

            Me.ultraWeekView1.OwnerDisplayStyle = OwnerDisplayStyle.Separate
            Me.ultraWeekView1.MaximumOwnersInView = 2

            Me.ultraMonthViewSingle1.OwnerDisplayStyle = OwnerDisplayStyle.Separate
            Me.ultraMonthViewSingle1.MaximumOwnersInView = 2

            Me.ultraTimelineView1.OwnerGroupingStyle = TimelineViewOwnerGroupingStyle.Separate
            Me.ultraTimelineView1.MaximumOwnersInView = 2

            '	Initially show the UltraDayView control
            '        Me.propertyGrid1.SelectedObject = Me.UltraDayViewAppointmentGroupingProperties
            Me.ultraDayView1.Dock = DockStyle.Fill
            Me.ultraDayView1.Visible = True

            '	Set the view style properties of each relevant component to Office2007.
            Me.ultraToolbarsManager1.Style = ToolbarStyle.Office2007
            Me.ultraCalendarLook1.ViewStyle = ViewStyle.Office2007
            Me.splitter1.BackColor = Me.ultraCalendarLook1.Outlook2007ColorSchemes.DefaultScheme.BaseColor
            If cbxPosType.Items.Count > 0 Then
                cbxPosType.SelectedIndex = 0
            End If
        Catch ex As Exception

        End Try
    End Sub

    ' Handles the UltraCalnedarInfo's 'CalendarInfoChanged' event
    Private Sub ultraCalendarInfo1_CalendarInfoChanged(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinSchedule.CalendarInfoChangedEventArgs) Handles ultraCalendarInfo1.CalendarInfoChanged
        '	If the contents of the Owners collection changes, repopulate the 'FindOwner' COmboBoxTool's list
        If (Not e.PropChangeInfo.FindPropId(Infragistics.Win.UltraWinSchedule.PropertyIds.Owners) Is Nothing) Then
            Me.PopulateFindOwnerCombo()
        End If
    End Sub

    ' Handles the UltraToolbarsManager's 'ToolValueChanged' event
    Private Sub ultraToolbarsManager1_ToolValueChanged(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolEventArgs) Handles ultraToolbarsManager1.ToolValueChanged
        '	Handle the ToolValueChanged event so we are notified when a new item
        '	is selected in the 'FindOwner' ComboBoxTool
        If (e.Tool.Key = "FindOwner") Then
            Dim comboTool As ComboBoxTool = DirectCast(e.Tool, ComboBoxTool)

            If (Not comboTool Is Nothing AndAlso TypeOf comboTool.SelectedItem Is ValueListItem) Then
                Dim item As ValueListItem = DirectCast(comboTool.SelectedItem, ValueListItem)
                Dim owner As Infragistics.Win.UltraWinSchedule.Owner = DirectCast(item.DataValue, Infragistics.Win.UltraWinSchedule.Owner)

                '	If we have an Owner, use the 'EnsureOwnerInView' method
                '	to bring it into the control's viewable area.
                '	Specify true for the 'forceFirst' parameter, so the owner
                '	is made to be the first owner in view.
                If (Not owner Is Nothing) Then
                    If (Me.ultraDayView1.Visible) Then
                        Dim _date As DateTime = IIf(Not Me.ultraCalendarInfo1.ActiveDay Is Nothing, Me.ultraCalendarInfo1.ActiveDay.Date(), DateTime.Today())

                        '	Use the IsColumnInView method to determine whether the
                        '	owner's column is already in view if it is, we don't
                        '	have to bring it into view.
                        If (Not Me.ultraDayView1.IsColumnInView(_date, owner)) Then
                            Me.ultraDayView1.EnsureColumnInView(_date, owner, True)
                        End If
                    Else
                        If (Me.ultraWeekView1.Visible) Then
                            '	Use the IsOwnerInView method to determine whether the
                            '	owneris already in view if it is, we don't need to
                            '	call EnsureOwnerInView.
                            If (Not Me.ultraWeekView1.IsOwnerInView(owner)) Then
                                Me.ultraWeekView1.EnsureOwnerInView(owner, True)
                            End If
                        Else
                            If (Me.ultraMonthViewSingle1.Visible) Then
                                '	Use the IsOwnerInView method to determine whether the
                                '	owneris already in view if it is, we don't need to
                                '	call EnsureOwnerInView.
                                If (Not Me.ultraMonthViewSingle1.IsOwnerInView(owner)) Then
                                    Me.ultraMonthViewSingle1.EnsureOwnerInView(owner, True)
                                End If
                            Else
                                If (Me.ultraTimelineView1.Visible) Then
                                    Me.ultraTimelineView1.EnsureOwnerVisible(owner, False, True)
                                End If
                            End If

                            comboTool.Text = "(Find An Owner)"
                        End If
                    End If
                End If
            End If
        End If
    End Sub

    ' Handles the 'MouseDown' event for the UltraDayView, UltraWeekView, and UltraMonthViewSingle controls
    Private Sub scheduleControl_MouseDown(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs)
        Me._ownerAtPoint = Nothing

        '	Use the 'GetOwnerFromPoint' method to get the owner at
        '	the current cursor position, if any
        If (sender Is Me.ultraDayView1) Then
            Me._ownerAtPoint = Me.ultraDayView1.GetOwnerFromPoint(e.X, e.Y)
        ElseIf (sender Is Me.ultraWeekView1) Then
            Me._ownerAtPoint = Me.ultraWeekView1.GetOwnerFromPoint(e.X, e.Y)
        ElseIf (sender Is Me.ultraMonthViewSingle1) Then
            Me._ownerAtPoint = Me.ultraMonthViewSingle1.GetOwnerFromPoint(e.X, e.Y)
        ElseIf (sender Is Me.ultraTimelineView1) Then
            Me._ownerAtPoint = Me.ultraTimelineView1.OwnerFromPoint(New Point(e.X, e.Y))
        End If

        '	Enable the mnuEditOwner menu item if we got an owner
        If (Not Me._ownerAtPoint Is Nothing) Then
            Me.mnuEditOwner.Enabled = True
        Else
            Me.mnuEditOwner.Enabled = False
        End If
    End Sub

    ' Handles the 'Click' event for the 'Edit Owner' context menu item
    Private Sub mnuEditOwner_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles mnuEditOwner.Click
        '	Launch the 'edit owners' form, imports the owner we got from
        '	the last MouseDown.
        'If (Not Me._ownerAtPoint Is Nothing) Then
        '    Dim ownerForm As New frmOwners(Me.ultraCalendarInfo1, Me._ownerAtPoint)
        '    ownerForm.ShowDialog(Me)
        'End If
    End Sub

    ' Handles the UltraCalendarInfo's 'AfterSelectedDateRangeChange' event
    Private Sub ultraCalendarInfo1_AfterSelectedDateRangeChange(ByVal sender As Object, ByVal e As System.EventArgs) Handles ultraCalendarInfo1.AfterSelectedDateRangeChange
        '	If the "Work Week" button is checked, adjust the date selection
        '	to include the entire work week.

        Dim stateButton As StateButtonTool = DirectCast(Me.ultraToolbarsManager1.Tools("WorkWeek"), StateButtonTool)
        If Not stateButton Is Nothing AndAlso stateButton.Checked AndAlso Me.ultraCalendarInfo1.SelectedDateRanges.SelectedDaysCount = 1 Then
            Dim _date As DateTime = Me.ultraCalendarInfo1.SelectedDateRanges(0).StartDate
            Me.SelectWorkWeek(_date)
        End If

        UpdateGridTable()
        'Dim sRange As SelectedDateRanges = ultraCalendarInfo1.SelectedDateRanges
        'If sRange.Count > 0 Then
        '    lblDateRangeValue.Text = String.Format("{0}-{1}", sRange(0).StartDate.ToString("yyyy/MM/dd"), sRange(0).EndDate.ToString("yyyy/MM/dd"))
        '    Dim qryApp = From app In AppointmentLst Join dr In DoctorLst On dr.emp_id Equals app.emp_id Where app.StartDateTime >= sRange(0).StartDate AndAlso app.EndDateTime < sRange(0).EndDate.AddDays(1) _
        '                 Select app, dr.emp_name

        '    'UltraGrid1.DataSource = DoctorLst   'AppointmentLst.Where(Function(p) p.StartDateTime >= sRange(0).StartDate AndAlso p.EndDateTime < sRange(0).EndDate.AddDays(1)).ToList
        '    UltraDataSource1.Rows.SetCount(DoctorLst.Count)
        '    Dim strEmpID As String
        '    For Each item In ultraGrid1.Rows
        '        strEmpID = item.Cells("emp_id").Text
        '        Dim qry = AppointmentLst.Where(Function(p) p.emp_id = strEmpID AndAlso p.StartDateTime >= sRange(0).StartDate AndAlso p.EndDateTime < sRange(0).EndDate.AddDays(1)).ToList
        '        UltraDataSource1.Rows(item.Index).SetCellValue("cnt", qry.Count)
        '        UltraDataSource1.Rows(item.Index).GetChildRows("appointment").SetCount(qry.Count)
        '        For i As Integer = 0 To qry.Count - 1
        '            UltraDataSource1.Rows(item.Index).GetChildRows(0)(i).SetCellValue("cust_name", qry(i).cust_name)
        '            UltraDataSource1.Rows(item.Index).GetChildRows(0)(i).SetCellValue("subject", qry(i).reg_id)
        '            UltraDataSource1.Rows(item.Index).GetChildRows(0)(i).SetCellValue("StartDateTime", qry(i).StartDateTime)
        '            UltraDataSource1.Rows(item.Index).GetChildRows(0)(i).SetCellValue("EndDateTime", qry(i).EndDateTime)
        '            UltraDataSource1.Rows(item.Index).GetChildRows(0)(i).SetCellValue("Description", qry(i).Description)
        '        Next
        '    Next
        'End If

    End Sub

#End Region   'Event handlers

#Region " Properties "

#Region " UltraDayViewAppointmentGroupingProperties"
    ' Returns an instance of the wrapper class that contains the
    ' properties that are new to NAS2004 Volume 2 for UltraDayView
    Private ReadOnly Property UltraDayViewAppointmentGroupingProperties() As UltraDayViewAppointmentGroupingProperties
        Get
            If (Me._ultraDayViewAppointmentGroupingProperties Is Nothing) Then
                Me._ultraDayViewAppointmentGroupingProperties = New UltraDayViewAppointmentGroupingProperties(Me.ultraDayView1)
            End If

            Return Me._ultraDayViewAppointmentGroupingProperties
        End Get
    End Property
#End Region    'UltraDayViewAppointmentGroupingProperties

#Region " UltraMonthViewSingleAppointmentGroupingProperties"

    ' Returns an instance of the wrapper class that contains the
    ' properties that are new to NAS2004 Volume 2 for UltraMonthViewSingle
    Private ReadOnly Property UltraMonthViewSingleAppointmentGroupingProperties() As UltraMonthViewSingleBaseAppointmentGroupingProperties
        Get
            If (Me._ultraMonthViewSingleAppointmentGroupingProperties Is Nothing) Then
                Me._ultraMonthViewSingleAppointmentGroupingProperties = New UltraMonthViewSingleBaseAppointmentGroupingProperties(Me.ultraMonthViewSingle1)
            End If

            Return Me._ultraMonthViewSingleAppointmentGroupingProperties
        End Get
    End Property

#End Region    'UltraMonthViewSingleAppointmentGroupingProperties

#Region " UltraWeekViewAppointmentGroupingProperties"
    ' Returns an instance of the wrapper class that contains the
    ' properties that are new to NAS2004 Volume 2 for UltraWeekView
    Private ReadOnly Property UltraWeekViewAppointmentGroupingProperties() As UltraMonthViewSingleBaseAppointmentGroupingProperties
        Get
            If (Me._ultraWeekViewAppointmentGroupingProperties Is Nothing) Then
                Me._ultraWeekViewAppointmentGroupingProperties = New UltraMonthViewSingleBaseAppointmentGroupingProperties(Me.ultraWeekView1)
            End If

            Return Me._ultraWeekViewAppointmentGroupingProperties
        End Get
    End Property
#End Region    'UltraWeekViewAppointmentGroupingProperties

#Region " UltraTimelineViewAppointmentGroupingProperties"
    ' Returns an instance of the wrapper class that contains the
    ' properties that are new to NAS2004 Volume 2 for UltraTimelineView
    Private ReadOnly Property UltraTimelineViewAppointmentGroupingProperties() As UltraTimelineViewAppointmentGroupingProperties
        Get
            If (Me._ultraTimelineViewAppointmentGroupingProperties Is Nothing) Then
                Me._ultraTimelineViewAppointmentGroupingProperties = New UltraTimelineViewAppointmentGroupingProperties(Me.ultraTimelineView1)
            End If

            Return Me._ultraTimelineViewAppointmentGroupingProperties
        End Get
    End Property
#End Region    'UltraTimelineViewAppointmentGroupingProperties

#Region " IsAppointmentGroupingInEffect"
    ' Returns whether appointment grouping is currently in effect
    Private ReadOnly Property IsAppointmentGroupingInEffect() As Boolean
        Get
            Return ((Me.ultraDayView1.Visible AndAlso Me.ultraDayView1.GroupingStyle <> DayViewGroupingStyle.NoGrouping) OrElse _
               (Me.ultraWeekView1.Visible AndAlso Me.ultraWeekView1.OwnerDisplayStyle = OwnerDisplayStyle.Separate) OrElse _
               (Me.ultraTimelineView1.Visible AndAlso Me.ultraTimelineView1.OwnerGroupingStyleResolved = TimelineViewOwnerGroupingStyle.Separate) OrElse _
               (Me.ultraMonthViewSingle1.Visible AndAlso Me.ultraMonthViewSingle1.OwnerDisplayStyle = OwnerDisplayStyle.Separate))
        End Get
    End Property
#End Region    'IsAppointmentGroupingInEffect

#End Region   'Properties

#Region " Helper Routines"

#Region " SelectWorkWeek"
    ' Selects a 5-day range of dates, beginning with the first
    ' Monday that falls on or after the specified date.
    Private Sub SelectWorkWeek(ByVal _date As DateTime)
        Dim i As Integer
        For i = 0 To 5
            _date = _date.AddDays(-1.0)
            If (_date.DayOfWeek <> System.DayOfWeek.Monday) Then Exit For
        Next

        Me.ultraCalendarInfo1.SelectedDateRanges.Clear()
        Me.ultraCalendarInfo1.SelectedDateRanges.Add(_date, _date.AddDays(4.0))

    End Sub
#End Region    'SelectWorkWeek

#Region " SelectActiveDay "
    ' Resets the SelectedDateRanges collection to
    ' contain only the current day.
    Private Sub SelectActiveDay()
        Me.ultraCalendarInfo1.SelectedDateRanges.Clear()
        Dim _date As DateTime = IIf(Not Me.ultraCalendarInfo1.ActiveDay Is Nothing, Me.ultraCalendarInfo1.ActiveDay.Date, DateTime.Today)
        Me.ultraCalendarInfo1.SelectedDateRanges.Add(_date, 0)
    End Sub
#End Region    'SelectActiveDay

#Region " AddOwners "
    ' Adds owners to the Owners collection.
    Private Sub AddOwners()
        '	Hide the unassigned owner
        Me.ultraCalendarInfo1.Owners.UnassignedOwner.Visible = False

        '	Add the Owners
        Me.ultraCalendarInfo1.Owners.Add("Brandon", "Brandon Boyd")
        Me.ultraCalendarInfo1.Owners.Add("Mike", "Mike Einziger")
        Me.ultraCalendarInfo1.Owners.Add("Ben", "Ben Kenney")
        Me.ultraCalendarInfo1.Owners.Add("Jose", "Jose Pasillas")
        Me.ultraCalendarInfo1.Owners.Add("DJ", "DJ Kilmore")
        Me.ultraCalendarInfo1.Owners.Add("Dirk", "Dirk Lance")

        '	Loop on the owners we just added and set some relevant properties
        Dim i As Integer
        For i = 0 To Me.ultraCalendarInfo1.Owners.Count - 1
            Dim owner As Infragistics.Win.UltraWinSchedule.Owner = Me.ultraCalendarInfo1.Owners(i)

            Dim light As New Color()
            Dim dark As New Color()
            Dim border As New Color()

            Select Case owner.Key
                Case "Brandon"
                    owner.EmailAddress = "brandonb@enjoyincubus.com"
                Case "Mike"
                    owner.EmailAddress = "mikee@enjoyincubus.com"
                Case "Ben"
                    owner.EmailAddress = "benk@enjoyincubus.com"
                Case "Jose"
                    owner.EmailAddress = "josep@enjoyincubus.com"
                Case "DJ"
                    owner.EmailAddress = "djk@enjoyincubus.com"
                Case "Dirk"
                    owner.EmailAddress = "Dirkl@enjoyincubus.com"
                    owner.Visible = False
            End Select

        Next

        Me.UpdateColors()

    End Sub
#End Region    'AddOwners


    ' Sets the appropriate colors based on the ViewStyle.
    Private Sub UpdateColors()
        'Dim labelAppearance As AppearanceBase = Me.lblPropertyGrid.Appearance
        Select Case Me.ultraCalendarLook1.ViewStyle

            Case ViewStyle.Standard

                Me.splitter1.BackColor = SystemColors.Control
                'labelAppearance.BackColor = SystemColors.Control
                'labelAppearance.BackGradientStyle = Infragistics.Win.GradientStyle.None
                'labelAppearance.ForeColor = SystemColors.WindowText

            Case ViewStyle.Office2003

                Me.splitter1.BackColor = Office2003Colors.ToolbarGradientLight
                'labelAppearance.BackColor = System.Drawing.Color.FromArgb(89, 135, 214)
                'labelAppearance.BackColor2 = System.Drawing.Color.FromArgb(7, 59, 150)
                'labelAppearance.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
                'labelAppearance.ForeColor = System.Drawing.Color.White

            Case ViewStyle.VisualStudio2005
                Me.splitter1.BackColor = VisualStudio2005ColorTable.Colors.ToolbarGradientLight
                'labelAppearance.BackColor = VisualStudio2005ColorTable.Colors.ToolbarGradientLight
                'labelAppearance.BackColor2 = VisualStudio2005ColorTable.Colors.ToolbarGradientDark
                'labelAppearance.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
                'labelAppearance.ForeColor = SystemColors.WindowText

            Case ViewStyle.Office2007
                Dim colorSchemes As Outlook2007ColorSchemeCollection = Me.ultraCalendarLook1.Outlook2007ColorSchemes
                Dim colorScheme As Outlook2007ColorScheme = colorSchemes.DefaultScheme
                Me.splitter1.BackColor = colorScheme.BaseColor
                'labelAppearance.BackColor = colorScheme.AppointmentBackColor
                'labelAppearance.BackColor2 = colorScheme.AppointmentBackColor2
                'labelAppearance.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
                'labelAppearance.ForeColor = colorScheme.SelectedTimeSlotBackColor

                If (Me.ultraCalendarInfo1.Owners.Exists("Brandon")) Then

                    '	Reserve the default color scheme for the first owner, and
                    '	assign that scheme to that owner. This prevents that scheme
                    '	from being arbitrarily assigned to another owner.
                    Dim defaultSchemeBaseColor As Color = colorSchemes.DefaultScheme.BaseColor
                    colorSchemes.DisallowAutoAssignment(defaultSchemeBaseColor)

                    Me.ultraCalendarInfo1.Owners("Brandon").Outlook2007ColorScheme = colorScheme
                End If

        End Select

        Dim i As Integer
        For i = 0 To Me.ultraCalendarInfo1.Owners.Count - 1

            Dim owner As Infragistics.Win.UltraWinSchedule.Owner = Me.ultraCalendarInfo1.Owners(i)

            Select Case (Me.ultraCalendarLook1.ViewStyle)

                Case ViewStyle.Office2003, ViewStyle.VisualStudio2005

                    Dim light As Color = New Color()
                    Dim dark As Color = New Color()
                    Dim border As Color = New Color()

                    If (owner.Key = "Brandon") Then

                        light = Color.FromArgb(205, 228, 180)
                        dark = Color.FromArgb(186, 209, 162)
                        border = Color.FromArgb(140, 180, 104)

                    ElseIf (owner.Key = "Mike") Then

                        light = Color.FromArgb(193, 201, 219)
                        dark = Color.FromArgb(161, 175, 204)
                        border = Color.FromArgb(97, 116, 152)
                    ElseIf (owner.Key = "Ben") Then
                        light = Color.FromArgb(218, 189, 199)
                        dark = Color.FromArgb(197, 163, 171)
                        border = Color.FromArgb(156, 101, 122)
                    ElseIf (owner.Key = "Jose") Then
                        light = Color.FromArgb(233, 187, 189)
                        dark = Color.FromArgb(222, 164, 166)
                        border = Color.FromArgb(179, 100, 101)
                    ElseIf (owner.Key = "DJ") Then
                        light = Color.FromArgb(144, 226, 227)
                        dark = Color.FromArgb(84, 203, 204)
                        border = Color.FromArgb(0, 151, 153)
                    ElseIf (owner.Key = "Dirk") Then
                        light = Color.FromArgb(144, 226, 227)
                        dark = Color.FromArgb(84, 203, 204)
                        border = Color.FromArgb(0, 151, 153)
                    End If


                    '	Set some appearance properties to give each owner a different look
                    owner.DayAppearance.BackColor = light
                    owner.WorkingHourTimeSlotAppearance.BackColor = light
                    owner.WorkingHourTimeSlotAppearance.BorderColor = border
                    owner.AlternateMonthDayAppearance.BackColor = dark
                    owner.NonWorkingHourTimeSlotAppearance.BackColor = dark
                    owner.NonWorkingHourTimeSlotAppearance.BorderColor = border


                Case Else

                    owner.DayAppearance.Reset()
                    owner.WorkingHourTimeSlotAppearance.Reset()
                    owner.WorkingHourTimeSlotAppearance.Reset()
                    owner.AlternateMonthDayAppearance.Reset()
                    owner.NonWorkingHourTimeSlotAppearance.Reset()
                    owner.NonWorkingHourTimeSlotAppearance.Reset()

            End Select

            If owner.Key = "Dirk" Then
                owner.Visible = False
            End If
        Next

    End Sub


#Region " PopulateFindOwnerCombo "
    ' Populates the 'FindOwner' ComboBoxTool's list with the members
    ' of the VisibleOwners collection.
    Private Sub PopulateFindOwnerCombo()
        Dim comboTool As ComboBoxTool = DirectCast(Me.ultraToolbarsManager1.Tools("FindOwner"), ComboBoxTool)
        If (Not comboTool Is Nothing) Then
            Dim list As ValueListItemsCollection = comboTool.ValueList.ValueListItems
            list.Clear()

            Dim i As Integer
            For i = 0 To Me.ultraCalendarInfo1.VisibleOwners.Count - 1
                Dim owner As Infragistics.Win.UltraWinSchedule.Owner = Me.ultraCalendarInfo1.VisibleOwners(i)
                list.Add(owner, owner.Name)
            Next

            comboTool.Text = "(Find an Owner)"

        End If
    End Sub
#End Region    'PopulateFindOwnerCombo

#End Region   'Helper Routines

    Private Sub cbxDoctocContaining_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxDoctocContaining.ValueChanged
        Dim cnt As Integer = cbxDoctocContaining.Value
        ultraDayView1.PreferredInViewColumnCount = cnt
        ultraWeekView1.MaximumOwnersInView = cnt
        ultraMonthViewSingle1.MaximumOwnersInView = cnt
        ultraTimelineView1.MaximumOwnersInView = cnt
    End Sub

#Region " SetAppointmentBindings"
    'Set the Data Bindings for Appointments
    Private Sub SetAppointmentBindings()
        ' DataSource & DataMember
        'Me.ultraCalendarInfo1.DataBindingsForAppointments.SetDataBinding(Me.AppointmentLst, Nothing)

        '' Set the BindingContextControl so the component will use the same context
        '' that the grid and any other controls on the form are using. 
        'Me.ultraCalendarInfo1.DataBindingsForAppointments.BindingContextControl = Me

        '' Basic Appointment properties
        'Me.ultraCalendarInfo1.DataBindingsForAppointments.SubjectMember = "cust_name"
        'Me.ultraCalendarInfo1.DataBindingsForAppointments.DescriptionMember = "Description"
        'Me.ultraCalendarInfo1.DataBindingsForAppointments.StartDateTimeMember = "StartDateTime"
        'Me.ultraCalendarInfo1.DataBindingsForAppointments.EndDateTimeMember = "EndDateTime"

        'Me.ultraCalendarInfo1.DataBindingsForAppointments.AllDayEventMember = "AllDayEvent"
        'Me.ultraCalendarInfo1.DataBindingsForAppointments.ReminderEnabledMember = "ReminderEnabled"
        ''Me.ultraCalendarInfo1.DataBindingsForAppointments.ReminderIntervalMember = "ReminderInterval"
        ''Me.ultraCalendarInfo1.DataBindingsForAppointments.ReminderUnitsMember = "ReminderUnits"

        ''Properties when imports owners
        'Me.ultraCalendarInfo1.DataBindingsForAppointments.OwnerKeyMember = "emp_id"
        'Me.ultraCalendarInfo1.DataBindingsForAppointments.DataKeyMember = "pkey"

        ''Properties when imports recurring appointments. 
        ''Me.ultraCalendarInfo1.DataBindingsForAppointments.RecurrenceIdMember = "RecurrenceId"
        ''Me.ultraCalendarInfo1.DataBindingsForAppointments.RecurrenceMember = "Recurrence"
        'Me.ultraCalendarInfo1.DataBindingsForAppointments.OriginalStartDateTimeMember = "OriginalStartDateTime"


        ' All other properties
        'Me.ultraCalendarInfo1.DataBindingsForAppointments.AllPropertiesMember = "AllProperties"

        Dim appObj As Appointment
        ultraCalendarInfo1.Appointments.Clear()
        For Each app In AppointmentLst
            appObj = ultraCalendarInfo1.Appointments.Add(app.StartDateTime, app.EndDateTime, app.Subject)
            appObj.Location = app.order_num & ""
            appObj.Description = app.Description
            appObj.DataKey = app.pkey
            For Each item In ultraCalendarInfo1.Owners
                If item.Key = app.emp_id Then
                    appObj.Owner = item
                    appObj.OwnerKey = item.Key
                    Exit For
                End If
            Next
        Next

    End Sub

#End Region

#Region " SetDoctorsBindings "
    'Set the Data Bindings for Owners
    Private Sub SetDoctorsBindings()
        ' DataSource & DataMember
        Me.ultraCalendarInfo1.DataBindingsForOwners.SetDataBinding(Me.DoctorLst, Nothing)

        ' Set the BindingContextControl so the component will use the same context
        ' that the grid and any other controls on the form are using. 
        Me.ultraCalendarInfo1.DataBindingsForOwners.BindingContextControl = Me

        ' Basic Owner properties
        Me.ultraCalendarInfo1.DataBindingsForOwners.KeyMember = "emp_id"
        Me.ultraCalendarInfo1.DataBindingsForOwners.NameMember = "emp_name"
        Me.ultraCalendarInfo1.DataBindingsForOwners.EmailAddressMember = "email"
        Me.ultraCalendarInfo1.DataBindingsForOwners.VisibleMember = "Visible"

        '' All other properties
        'Me.ultraCalendarInfo1.DataBindingsForOwners.AllPropertiesMember = "AllProperties"
    End Sub
#End Region

#Region "Test Recurance"
    Private Sub AddAppointmentRecurrances()
        Dim i As Integer
        For i = 0 To 9
            Dim app As Appointment = Me.ultraCalendarInfo1.Appointments(i)
            app.Recurrence = New AppointmentRecurrence()
            app.Recurrence.PatternFrequency = RecurrencePatternFrequency.Weekly
            app.Recurrence.RangeLimit = RecurrenceRangeLimit.LimitByNumberOfOccurrences
            app.Recurrence.RangeMaxOccurrences = 10
            app.BarColor = Color.Green
        Next
    End Sub
#End Region

    Private Sub ultraMonthViewMulti1_DragOver(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DragEventArgs) Handles ultraMonthViewMulti1.DragOver

    End Sub

    Private Sub ultraCalendarInfo1_BeforeDisplayAppointmentDialog(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinSchedule.DisplayAppointmentDialogEventArgs) Handles ultraCalendarInfo1.BeforeDisplayAppointmentDialog
        e.Cancel = True
        Dim frmEditor As FrmAppointmentEditor
        If e.IsExistingAppointment Then
            If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_modify, True) Then
                Exit Sub
            End If
            If e.Appointment.Subject = "休假" Then
                MessageBox.Show("無法在預約排程編輯[休假排程]", "排程編輯提示")
                Exit Sub
            End If
            Dim pkey As Guid = e.Appointment.DataKey
            Dim lst = AppointmentLst.Where(Function(p) p.pkey = pkey).FirstOrDefault
            If lst IsNot Nothing Then
                CType(ultraToolbarsManager1.Tools("mnuCustID"), TextBoxTool).Text = lst.cust_id
                CType(ultraToolbarsManager1.Tools("mnuCustName"), TextBoxTool).Text = lst.cust_name
                Dim cst As customer = CustFactory.instance.GetCustomer(lst.cust_id)
                CType(ultraToolbarsManager1.Tools("mnuCustID"), TextBoxTool).Tag = cst
            End If

            frmEditor = OpenAppointmentEditor(Factory.enuFormMode.Edit, e.Appointment)
        Else
            frmEditor = OpenAppointmentEditor(Factory.enuFormMode.Create)
        End If
        If frmEditor IsNot Nothing AndAlso frmEditor.ShowDialog() = Windows.Forms.DialogResult.OK Then
            If frmEditor.currentFormMode = Factory.enuFormMode.Delete Then

                Dim strMsg As String = ""
                strMsg = vbCrLf & "單號: " & frmEditor.appointmentObj.Location
                strMsg &= vbCrLf & "客戶姓名: " & frmEditor.appointmentObj.Subject
                strMsg &= vbCrLf & "開始時間: " & frmEditor.appointmentObj.StartDateTime
                strMsg &= vbCrLf & "結束時間: " & frmEditor.appointmentObj.EndDateTime

                If MessageBox.Show("你確定要刪除此項預約排程嗎?" & vbCrLf & vbCrLf & strMsg, "預約排程刪除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.OK Then
                    ultraCalendarInfo1.Appointments.Remove(frmEditor.appointmentObj)
                End If
            End If
        End If

    End Sub

    Private Sub UltraDataSource1_CellDataRequested(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinDataSource.CellDataRequestedEventArgs) Handles UltraDataSource1.CellDataRequested
        Select Case e.Column.Key
            Case "emp_id"
                If e.Row.Band.Key = "doctor" Then
                    e.Data = DoctorLst(e.Row.Index).emp_id
                End If
            Case "emp_name"
                If e.Row.Band.Key = "doctor" Then
                    e.Data = DoctorLst(e.Row.Index).emp_name
                End If
            Case "email"
                If e.Row.Band.Key = "doctor" Then
                    e.Data = DoctorLst(e.Row.Index).email
                End If
            Case "Cnt"
                If e.Row.Band.Key = "doctor" Then
                    Dim sRange As UltraWinSchedule.SelectedDateRanges = ultraCalendarInfo1.SelectedDateRanges
                    e.Data = AppointmentLst.Where(Function(p) p.emp_id = DoctorLst(e.Row.Index).emp_id AndAlso p.StartDateTime >= sRange(0).StartDate AndAlso p.EndDateTime < sRange(0).EndDate.AddDays(1)).ToList().Count
                End If
        End Select
    End Sub

    Private Sub UltraGrid1_BeforeRowExpanded(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CancelableRowEventArgs) Handles ultraGrid1.BeforeRowExpanded
        'UltraDataSource1.Rows(e.Row.Index).GetChildRows("appointment").SetCount(AppointmentLst.Count)
    End Sub

    Private Sub lvDoctors_ItemChecked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.ItemCheckedEventArgs) Handles lvDoctors.ItemChecked
        Dim strEmpID As String = ""
        If lvDoctors.Items(e.Item.Index).SubItems.Count > 0 Then
            strEmpID = lvDoctors.Items(e.Item.Index).SubItems(1).Text
            For Each item As Owner In ultraCalendarInfo1.Owners
                If item.Key = strEmpID Then
                    If lvDoctors.Items(e.Item.Index).Checked Then
                        item.Visible = True
                    Else
                        item.Visible = False
                    End If
                    Exit For
                End If
            Next
        End If


    End Sub

    Private Sub ultraGrid1_DoubleClickRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles ultraGrid1.DoubleClickRow
        If e.Row.Band.Key = "appointment" Then
            Dim app As Appointment = Nothing
            Dim emp_id As String = e.Row.Cells(0).Text
            Dim starttime As DateTime = e.Row.Cells(4).Text
            Dim endtime As DateTime = e.Row.Cells(5).Text
            For Each item In ultraCalendarInfo1.Appointments
                If item.Owner.Key = emp_id AndAlso item.StartDateTime = starttime AndAlso item.EndDateTime = endtime Then
                    app = item
                    Exit For
                End If
            Next
            If app IsNot Nothing Then
                Dim frm As FrmAppointmentEditor = OpenAppointmentEditor(Factory.enuFormMode.Edit, app)
                If frm.ShowDialog() = Windows.Forms.DialogResult.OK Then

                End If
            End If
        End If

    End Sub

    Private Sub lvDoctors_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lvDoctors.SelectedIndexChanged
        If lvDoctors.SelectedIndices.Count > 0 Then
            currentSelectedDoctor = lvDoctors.SelectedItems(0).SubItems(1).Text
        End If

    End Sub


    Private Sub ultraGrid1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ultraGrid1.Click
    End Sub

    Private Sub ultraGrid1_AfterRowActivate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ultraGrid1.AfterRowActivate
        If ultraGrid1.ActiveRow.ParentRow Is Nothing Then
            currentSelectedDoctor = ultraGrid1.ActiveRow.Cells(0).Text
        Else
            currentSelectedDoctor = ultraGrid1.ActiveRow.ParentRow.Cells(0).Text
        End If
    End Sub

    Private Sub ultraGrid1_InitializeLayout(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.InitializeLayoutEventArgs) Handles ultraGrid1.InitializeLayout

    End Sub

    Private Sub ultraCalendarInfo1_AfterActiveDayChanged(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinSchedule.AfterActiveDayChangedEventArgs) Handles ultraCalendarInfo1.AfterActiveDayChanged

    End Sub

    Private Sub ultraDayView1_AfterAppointmentEdited(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinSchedule.AppointmentEventArgs) Handles ultraDayView1.AfterAppointmentEdited
        If e.Appointment.DataKey Is Nothing Then
            e.Appointment.DataKey = Guid.NewGuid
        End If
        UpdateAppointment(e.Appointment)
    End Sub

    Private Sub ultraDayView1_AfterAppointmentResized(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinSchedule.AppointmentEventArgs) Handles ultraDayView1.AfterAppointmentResized
        UpdateAppointment(e.Appointment)
    End Sub

    Private Sub ultraDayView1_AfterAppointmentsMoved(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinSchedule.AfterAppointmentsMovedEventArgs) Handles ultraDayView1.AfterAppointmentsMoved
        UpdateAppointment(e.Appointments(0))
    End Sub

    Sub UpdateAppointment(ByVal app As Appointment)
        Dim appObj As New appointmentB
        With appObj
            .pkey = app.DataKey
            .emp_id = app.OwnerKey
            If app.DataKey Is Nothing Then
                app.DataKey = Guid.NewGuid
            End If
            Dim cust = AppointmentLst.Where(Function(p) p.pkey = app.DataKey).FirstOrDefault
            If cust IsNot Nothing Then
                .cust_id = cust.cust_id
            End If

            Dim origApp = BeautyBase.ScheduleFactory.GetAppointmentByPkey(appObj.pkey)
            '如果變更的日期與原本不一,就重新取得掛號單
            If origApp.StartDateTime.Value.ToString("yyyy/MM/dd") <> app.StartDateTime.ToString("yyyy/MM/dd") Then
                .reg_id = Factory.GetNextNum("REG", app.StartDateTime)
            End If

            .Description = app.Description
            .Subject = app.Subject
            .StartDateTime = app.StartDateTime
            .EndDateTime = app.EndDateTime
            .UpdateId = CurrentUser.instance.LoginInfo.emp_id
            .UpdateDate = DateTime.Now()
        End With
        ScheduleFactory.UpdateAppointment(appObj)

        Dim existApp = AppointmentLst.Where(Function(p) p.pkey = appObj.pkey).FirstOrDefault
        If existApp IsNot Nothing Then
            With existApp
                .emp_id = appObj.emp_id
                .cust_id = appObj.cust_id
                .Location = appObj.Location
                .reg_id = appObj.reg_id
                .Description = appObj.Description
                .Subject = appObj.Subject
                .StartDateTime = appObj.StartDateTime
                .EndDateTime = appObj.EndDateTime
                .UpdateId = appObj.UpdateId
                .UpdateDate = appObj.UpdateDate
            End With
        End If
    End Sub

    Private Sub ultraDayView1_BeforeAppointmentsDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinSchedule.BeforeAppointmentsDeletedEventArgs) Handles ultraDayView1.BeforeAppointmentsDeleted
        e.DisplayPromptMsg = False

        If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_delete, True) Then
            e.Cancel = True
            Exit Sub
        End If

        If MessageBox.Show("你確定要刪除這個排程?", "刪除排程警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
            e.Cancel = True
        End If

    End Sub


    Private Sub ultraDayView1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ultraDayView1.Click
        If ultraDayView1.ActiveOwner IsNot Nothing Then
            currentSelectedDoctor = ultraDayView1.ActiveOwner.Key
            'ultraDayView1.AppointmentEditor.
        End If
    End Sub

    Private Sub ultraWeekView1_AppointmentResized(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinSchedule.AppointmentResizedEventArgs) Handles ultraWeekView1.AppointmentResized
        UpdateAppointment(e.Appointment)
    End Sub

    Private Sub ultraWeekView1_AppointmentsDragDrop(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinSchedule.AppointmentsDragDropEventArgs) Handles ultraWeekView1.AppointmentsDragDrop
        UpdateAppointment(e.Appointments(0))
    End Sub

    Private Sub ultraWeekView1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ultraWeekView1.Click
        If ultraWeekView1.ActiveOwner IsNot Nothing Then
            currentSelectedDoctor = ultraWeekView1.ActiveOwner.Key
        End If
    End Sub

    Private Sub ultraMonthViewSingle1_AppointmentResized(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinSchedule.AppointmentResizedEventArgs) Handles ultraMonthViewSingle1.AppointmentResized
        UpdateAppointment(e.Appointment)
    End Sub

    Private Sub ultraMonthViewSingle1_AppointmentsDragDrop(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinSchedule.AppointmentsDragDropEventArgs) Handles ultraMonthViewSingle1.AppointmentsDragDrop
        UpdateAppointment(e.Appointments(0))
    End Sub

    Private Sub ultraMonthViewSingle1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ultraMonthViewSingle1.Click
        'currentSelectedDoctor = 
        If ultraMonthViewSingle1.ActiveOwner IsNot Nothing Then
            currentSelectedDoctor = ultraMonthViewSingle1.ActiveOwner.Key
        End If
    End Sub

    Private Sub ultraTimelineView1_AppointmentResized(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinSchedule.AppointmentResizedEventArgs) Handles ultraTimelineView1.AppointmentResized
        UpdateAppointment(e.Appointment)
    End Sub

    Private Sub ultraTimelineView1_AppointmentsDragDrop(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinSchedule.AppointmentsDragDropEventArgs) Handles ultraTimelineView1.AppointmentsDragDrop
        UpdateAppointment(e.Appointments(0))
    End Sub

    Private Sub ultraTimelineView1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ultraTimelineView1.Click
        If ultraTimelineView1.ActiveOwner IsNot Nothing Then
            currentSelectedDoctor = ultraTimelineView1.ActiveOwner.Key
        End If
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub cbxPosType_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxPosType.ValueChanged
        lblPosType.Text = String.Format("畫面可容納{0}數:", cbxPosType.Text)
        DoctorLst = ScheduleFactory.GetDoctors(cbxPosType.Value)
        LoadDoctorList()
        SetDoctorsBindings()
        SetAppointmentBindings()
        UpdateGridTable()
    End Sub

    ''' <summary>
    ''' 指定目前客戶
    ''' </summary>
    ''' <param name="cst"></param>
    ''' <remarks></remarks>
    Public Sub SetCurrentCustomer(ByVal cst As customer)
        CType(ultraToolbarsManager1.Tools("mnuCustID"), TextBoxTool).Text = cst.cust_id
        CType(ultraToolbarsManager1.Tools("mnuCustID"), TextBoxTool).Tag = cst
        CType(ultraToolbarsManager1.Tools("mnuCustName"), TextBoxTool).Text = cst.cust_name
    End Sub

    Private Sub printPreviewDialog1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles printPreviewDialog1.Load

    End Sub

    Private Sub ultraCalendarInfo1_BeforeAppointmentRemoved(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinSchedule.CancelableAppointmentEventArgs) Handles ultraCalendarInfo1.BeforeAppointmentRemoved
        Dim emp_id As String = e.Appointment.Owner.Key
        'If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_delete, True) Then
        '    e.Cancel = True
        '    Exit Sub
        'End If
        If e.Appointment.Subject = "休假" Then
            BeautyBase.Factory.ShowBalloonTip("無法在預約排程刪除休假排程", "排程刪除提示")
            e.Cancel = True
            Exit Sub
        End If

        ScheduleFactory.DeleteAppoint(e.Appointment.DataKey)
        AppointmentLst.Remove(AppointmentLst.Where(Function(p) p.pkey = e.Appointment.DataKey).FirstOrDefault)
    End Sub


    Private Sub ultraDayView1_BeforeAppointmentsMoved(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinSchedule.CancelableAppointmentsEventArgs) Handles ultraDayView1.BeforeAppointmentsMoved
        If e.Appointments.Count > 0 Then
            Dim emp_id As String = e.Appointments(0).Owner.Key
            If e.Appointments(0).Subject = "休假" Then
                MessageBox.Show("無法在預約排程移動[休假排程時區]", "時區移動提示")
                e.Cancel = True
                Exit Sub
                'ElseIf CurrentUser.instance.LoginInfo.priority_id > 1 AndAlso CurrentUser.instance.LoginInfo.emp_id <> emp_id Then
                '    MessageBox.Show("非此排程的擁有者或系統管理員" & vbCrLf & "無法移動[排程時區]", "時區移動提示")
                '    e.Cancel = True
                '    Exit Sub
            End If
        End If
    End Sub

    Private Sub ultraDayView1_BeforeAppointmentResized(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinSchedule.BeforeAppointmentResizedEventArgs) Handles ultraDayView1.BeforeAppointmentResized
        Dim emp_id As String = e.Appointment.Owner.Key
        If e.Appointment.Subject = "休假" Then
            MessageBox.Show("無法在預約排程變動[休假排程時區]大小", "時區變動提示")
            e.Cancel = True
            Exit Sub
            'ElseIf CurrentUser.instance.LoginInfo.priority_id > 1 AndAlso CurrentUser.instance.LoginInfo.emp_id <> emp_id Then
            '    MessageBox.Show("非此排程的擁有者或系統管理員" & vbCrLf & "無法變動[排程時區]大小", "時區變動提示")
            '    e.Cancel = True
            '    Exit Sub
        End If
    End Sub

    Private Sub ultraWeekView1_AppointmentsDragging(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinSchedule.AppointmentsDraggingEventArgs) Handles ultraWeekView1.AppointmentsDragging
        If e.Appointments.Count > 0 Then
            Dim emp_id As String = e.Appointments(0).Owner.Key
            If e.Appointments(0).Subject = "休假" Then
                MessageBox.Show("無法在預約排程移動[休假排程時區]", "時區移動提示")
                e.Cancel = True
                Exit Sub
                'ElseIf CurrentUser.instance.LoginInfo.priority_id > 1 AndAlso CurrentUser.instance.LoginInfo.emp_id <> emp_id Then
                '    MessageBox.Show("非此排程的擁有者或系統管理員" & vbCrLf & "無法移動[排程時區]", "時區移動提示")
                '    e.Cancel = True
                '    Exit Sub
            End If
        End If
    End Sub

    Private Sub ultraMonthViewSingle1_AppointmentsDragging(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinSchedule.AppointmentsDraggingEventArgs) Handles ultraMonthViewSingle1.AppointmentsDragging
        If e.Appointments.Count > 0 Then
            Dim emp_id As String = e.Appointments(0).Owner.Key
            If e.Appointments(0).Subject = "休假" Then
                MessageBox.Show("無法在預約排程移動[休假排程時區]", "時區移動提示")
                e.Cancel = True
                Exit Sub
                'ElseIf CurrentUser.instance.LoginInfo.priority_id > 1 AndAlso CurrentUser.instance.LoginInfo.emp_id <> emp_id Then
                '    MessageBox.Show("非此排程的擁有者或系統管理員" & vbCrLf & "無法移動[排程時區]", "時區移動提示")
                '    e.Cancel = True
                '    Exit Sub
            End If
        End If
    End Sub

    Private Sub ultraTimelineView1_AppointmentResizing(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinSchedule.AppointmentResizingEventArgs) Handles ultraTimelineView1.AppointmentResizing
        Dim emp_id As String = e.Appointment.Owner.Key
        If e.Appointment.Subject = "休假" Then
            MessageBox.Show("無法在預約排程變動[休假排程時區]大小", "時區變動提示")
            e.Cancel = True
            Exit Sub
            'ElseIf CurrentUser.instance.LoginInfo.priority_id > 1 AndAlso CurrentUser.instance.LoginInfo.emp_id <> emp_id Then
            '    MessageBox.Show("非此排程的擁有者或系統管理員" & vbCrLf & "無法變動[排程時區]大小", "時區變動提示")
            '    e.Cancel = True
            '    Exit Sub
        End If
    End Sub

    Private Sub ultraTimelineView1_AppointmentsDragging(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinSchedule.AppointmentsDraggingEventArgs) Handles ultraTimelineView1.AppointmentsDragging
        If e.Appointments.Count > 0 Then
            Dim emp_id As String = e.Appointments(0).Owner.Key
            If e.Appointments(0).Subject = "休假" Then
                MessageBox.Show("無法在預約排程移動[休假排程時區]", "時區移動提示")
                e.Cancel = True
                Exit Sub
                'ElseIf CurrentUser.instance.LoginInfo.priority_id > 1 AndAlso CurrentUser.instance.LoginInfo.emp_id <> emp_id Then
                '    MessageBox.Show("非此排程的擁有者或系統管理員" & vbCrLf & "無法移動[排程時區]", "時區移動提示")
                '    e.Cancel = True
                '    Exit Sub
            End If
        End If
    End Sub

    Private Sub ultraWeekView1_BeforeActivitiesDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinSchedule.BeforeActivitiesDeletedEventArgs) Handles ultraWeekView1.BeforeActivitiesDeleted
        e.DisplayPromptMsg = False
        If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_delete, True) Then
            e.Cancel = True
            Exit Sub
        End If
        If MessageBox.Show("你確定要刪除這個排程?", "刪除排程警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
            e.Cancel = True
        End If
    End Sub

    Private Sub ultraMonthViewSingle1_BeforeActivitiesDeleted(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinSchedule.BeforeActivitiesDeletedEventArgs) Handles ultraMonthViewSingle1.BeforeActivitiesDeleted
        e.DisplayPromptMsg = False
        If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_delete, True) Then
            e.Cancel = True
            Exit Sub
        End If
        If MessageBox.Show("你確定要刪除這個排程?", "刪除排程警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
            e.Cancel = True
        End If
    End Sub

    Private Sub ultraTimelineView1_SelectedAppointmentsDeleting(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinSchedule.SelectedAppointmentsDeletingEventArgs) Handles ultraTimelineView1.SelectedAppointmentsDeleting
        e.DisplayPrompt = False
        If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_delete, True) Then
            e.Cancel = True
            Exit Sub
        End If

        If MessageBox.Show("你確定要刪除這個排程?", "刪除排程警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
            e.Cancel = True
        End If
    End Sub

    Private Sub btnSaveRemark_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSaveRemark.Click
        Dim rs = ScheduleFactory.UpdateAppointmentRemark(txtRemarks.Tag)
        If rs.IsSuccess Then
            Factory.ShowBalloonTip("備註己更新")
        Else
            Factory.ShowBalloonTip(rs.message, "更新失敗")
        End If
    End Sub

    Private Sub ultraDayView1_MouseClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles ultraDayView1.MouseClick
        Dim app = ultraDayView1.GetAppointmentFromPoint(e.X, e.Y)
        If app IsNot Nothing Then
            Dim pkey As Guid = app.DataKey
            Dim appObj As appointmentB = ScheduleFactory.GetAppointmentByPkey(pkey)
            Dim strRemarks As String = appObj.remarks
            txtRemarks.DataBindings.Clear()
            txtRemarks.DataBindings.Add("value", appObj, "remarks", True, DataSourceUpdateMode.OnPropertyChanged)
            txtRemarks.Tag = appObj
            pnlRemark.Enabled = True
        Else
            txtRemarks.Text = String.Empty
            pnlRemark.Enabled = False
        End If
    End Sub

    Private Sub bwLoadBBS_DoWork(ByVal sender As System.Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadBBS.DoWork
        Dim startDate As Date, endDate As Date
        Dim dic As Dictionary(Of String, Object) = e.Argument
        startDate = dic("startDate")
        endDate = dic("endDate")
        e.Result = ScheduleFactory.GetBBS(startDate, endDate)
    End Sub

    Delegate Sub deleBBSBacktoMain(ByVal lst As List(Of appointment_bb))
    Private Sub bwLoadBBS_RunWorkerCompleted(ByVal sender As Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadBBS.RunWorkerCompleted
        Dim lst = e.Result
        If InvokeRequired Then
            Invoke(New deleBBSBacktoMain(AddressOf BBS_BackToMain), lst)
        Else
            BBS_BackToMain(lst)
        End If
    End Sub

    Sub BBS_BackToMain(ByVal lst As List(Of appointment_bb))
        If lst IsNot Nothing Then
            dsBBS.Rows.SetCount(lst.Count)
            For i As Integer = 0 To lst.Count - 1
                Dim dr = grdBBS.Rows(i)
                dr.Tag = lst(i)
                dr.Cells("pkey").Value = lst(i).pkey
                dr.Cells("comment").Value = lst(i).comment
                dr.Cells("create_date").Value = lst(i).create_date
                dr.Cells("create_id").Value = lst(i).create_id
                dr.Cells("create_name").Value = lst(i).create_name
                dr.Update()

            Next
        End If
    End Sub

    Private Sub btnbbsSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnbbsSearch.Click
        Dim bbsStartDate As Date = dtpStartDate.Value
        Dim bbsEndDate As Date = dtpEndDate.Value
        Dim dic As New Dictionary(Of String, Object)
        dic.Add("startDate", bbsStartDate)
        dic.Add("endDate", bbsEndDate)
        If Not bwLoadBBS.IsBusy Then
            bwLoadBBS.RunWorkerAsync(dic)
        End If
    End Sub

    Private Sub btnAddBBS_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAddBBS.Click
        Dim frm As New frmBBS_Editor
        frm.form_mode = frmBBS_Editor.enuFormMode.Insert
        If frm.ShowDialog() = Windows.Forms.DialogResult.OK Then
            Dim dr = grdBBS.Rows.Band.AddNew
            Dim newObj = frm.bbsObj
            dr.Tag = newObj
            dr.Cells("pkey").Value = newObj.pkey
            dr.Cells("create_date").Value = newObj.create_date
            dr.Cells("create_id").Value = newObj.create_id
            dr.Cells("create_name").Value = newObj.create_name
            dr.Cells("comment").Value = newObj.comment
            dr.Update()
        End If
    End Sub

    Private Sub grdBBS_BeforeRowsDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs) Handles grdBBS.BeforeRowsDeleted
        e.DisplayPromptMsg = False
        Dim create_id As String = e.Rows(0).Cells("create_id").Value & ""
        If Trim(create_id).ToLower() <> Trim(CurrentUser.instance.LoginInfo.emp_id.ToLower()) Then
            e.Cancel = True
            Factory.ShowBalloonTip("無法刪除!!僅可刪除自己所建立的備忘", "移除警告")
            Exit Sub
        End If
        If MessageBox.Show("確定移除此記錄?", "刪除提示", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
            e.Cancel = True
        Else
            Dim obj As appointment_bb = e.Rows(0).Tag
            Dim orgStatus = obj.record_state
            obj.record_state = enuRecordState.Deleted
            Dim rs = ScheduleFactory.UpdateBBS(obj)
            If rs.IsSuccess Then
                Factory.ShowBalloonTip("移除成功")
            Else
                obj.record_state = orgStatus
                Factory.ShowBalloonTip(rs.message, "移除失敗")
            End If
        End If
    End Sub

    Private Sub grdBBS_DoubleClickRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles grdBBS.DoubleClickRow
        Dim currObj As appointment_bb = e.Row.Tag
        Dim frm As New frmBBS_Editor
        frm.form_mode = frmBBS_Editor.enuFormMode.Update
        frm.bbsObj = currObj
        If frm.ShowDialog() = Windows.Forms.DialogResult.OK Then
            currObj = frm.bbsObj
            e.Row.Tag = currObj
            e.Row.Cells("comment").Value = currObj.comment
            e.Row.Cells("create_date").Value = currObj.create_date
            e.Row.Cells("create_id").Value = currObj.create_id
            e.Row.Cells("create_name").Value = currObj.create_name
            e.Row.Update()
        End If
    End Sub
End Class