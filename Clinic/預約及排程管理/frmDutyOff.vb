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

Public Class frmDutyOff
    Inherits System.Windows.Forms.Form

    Const app_code As String = "Hol"
    Friend WithEvents UltraSplitter1 As Infragistics.Win.Misc.UltraSplitter
    Friend WithEvents pnlRemark As System.Windows.Forms.Panel
    Friend WithEvents txtRemarks As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents btnSaveRemark As Infragistics.Win.Misc.UltraButton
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
    Friend WithEvents ultraWeekView1 As Infragistics.Win.UltraWinSchedule.UltraWeekView
    Friend WithEvents ultraMonthViewSingle1 As Infragistics.Win.UltraWinSchedule.UltraMonthViewSingle
    Friend WithEvents ultraDayView1 As Infragistics.Win.UltraWinSchedule.UltraDayView
    Friend WithEvents ultraCalendarInfo1 As Infragistics.Win.UltraWinSchedule.UltraCalendarInfo
    Friend WithEvents ultraCalendarLook1 As Infragistics.Win.UltraWinSchedule.UltraCalendarLook
    Friend WithEvents contextMenu1 As System.Windows.Forms.ContextMenu
    Friend WithEvents mnuEditOwner As System.Windows.Forms.MenuItem
    Friend WithEvents ultraSchedulePrintDocument1 As Infragistics.Win.UltraWinSchedule.UltraSchedulePrintDocument
    Friend WithEvents splitter1 As System.Windows.Forms.Splitter
    Friend WithEvents ultraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents _frmAppointmentGrouping_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmAppointmentGrouping_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmAppointmentGrouping_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmAppointmentGrouping_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents pnlLeft As System.Windows.Forms.Panel
    Friend WithEvents pnlPropertyGrid As System.Windows.Forms.Panel
    Friend WithEvents splitter2 As System.Windows.Forms.Splitter
    Friend WithEvents pnlMonthViewMulti As System.Windows.Forms.Panel
    Friend WithEvents ultraMonthViewMulti1 As Infragistics.Win.UltraWinSchedule.UltraMonthViewMulti
    Private WithEvents ultraTimelineView1 As Infragistics.Win.UltraWinSchedule.UltraTimelineView
    Friend WithEvents pnlDoctorsList As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents lblPosType As System.Windows.Forms.Label
    Friend WithEvents ultraGrid1 As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents UltraDataSource1 As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents pnlGridList As System.Windows.Forms.Panel
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents lblDateRange As System.Windows.Forms.Label
    Friend WithEvents lblDateRangeValue As System.Windows.Forms.Label
    Friend WithEvents lvDoctors As System.Windows.Forms.ListView
    Friend WithEvents colEmpName As System.Windows.Forms.ColumnHeader
    Friend WithEvents colEmpID As System.Windows.Forms.ColumnHeader
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents btnFilter As Infragistics.Win.Misc.UltraButton
    Friend WithEvents txtEmpName As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents printPreviewDialog1 As System.Windows.Forms.PrintPreviewDialog
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmDutyOff))
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("doctor", -1)
        Dim UltraGridColumn13 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("emp_id")
        Dim UltraGridColumn14 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("emp_name")
        Dim UltraGridColumn15 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("email")
        Dim UltraGridColumn16 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cnt", -1, Nothing, 0, Infragistics.Win.UltraWinGrid.SortIndicator.Ascending, False)
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn17 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("appointment")
        Dim UltraGridBand2 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("appointment", 0)
        Dim UltraGridColumn18 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("emp_id")
        Dim UltraGridColumn19 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("emp_name")
        Dim UltraGridColumn20 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
        Dim UltraGridColumn21 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name", -1, Nothing, 0, Infragistics.Win.UltraWinGrid.SortIndicator.Ascending, False)
        Dim UltraGridColumn22 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("startdatetime")
        Dim UltraGridColumn23 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("enddatetime")
        Dim UltraGridColumn24 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("description")
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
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
        Dim TimeInterval1 As Infragistics.Win.UltraWinSchedule.TimeInterval = New Infragistics.Win.UltraWinSchedule.TimeInterval()
        Dim OptionSet1 As Infragistics.Win.UltraWinToolbars.OptionSet = New Infragistics.Win.UltraWinToolbars.OptionSet("DateButtons")
        Dim OptionSet2 As Infragistics.Win.UltraWinToolbars.OptionSet = New Infragistics.Win.UltraWinToolbars.OptionSet("ViewStyle")
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("tlbMainMenu")
        Dim ButtonTool19 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("menuMain_File_Exit")
        Dim Appearance63 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraToolbar2 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("tlbMainToolbar")
        Dim ButtonTool20 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuAppoint")
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("Print")
        Dim ButtonTool3 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("Today")
        Dim StateButtonTool1 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("Day", "DateButtons")
        Dim StateButtonTool2 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("WorkWeek", "DateButtons")
        Dim StateButtonTool3 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("Week", "DateButtons")
        Dim StateButtonTool4 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("Month", "DateButtons")
        Dim StateButtonTool23 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("Timeline", "DateButtons")
        Dim StateButtonTool22 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("mnuGrid", "DateButtons")
        Dim LabelTool1 As Infragistics.Win.UltraWinToolbars.LabelTool = New Infragistics.Win.UltraWinToolbars.LabelTool("目前客戶名稱")
        Dim TextBoxTool5 As Infragistics.Win.UltraWinToolbars.TextBoxTool = New Infragistics.Win.UltraWinToolbars.TextBoxTool("mnuCustID")
        Dim TextBoxTool6 As Infragistics.Win.UltraWinToolbars.TextBoxTool = New Infragistics.Win.UltraWinToolbars.TextBoxTool("mnuCustName")
        Dim Appearance64 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim PopupMenuTool5 As Infragistics.Win.UltraWinToolbars.PopupMenuTool = New Infragistics.Win.UltraWinToolbars.PopupMenuTool("New")
        Dim Appearance65 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool7 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("AddAppointment")
        Dim ButtonTool8 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("AddNote")
        Dim ButtonTool9 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("AddOwner")
        Dim ButtonTool10 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("AddAppointment")
        Dim Appearance66 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool11 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("AddNote")
        Dim Appearance67 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool12 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("AddOwner")
        Dim Appearance68 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool13 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("Color")
        Dim Appearance69 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool14 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("Print")
        Dim Appearance70 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim StateButtonTool5 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("Day", "DateButtons")
        Dim Appearance71 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim StateButtonTool6 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("Week", "DateButtons")
        Dim Appearance72 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim StateButtonTool7 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("Month", "DateButtons")
        Dim Appearance73 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool15 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("Today")
        Dim StateButtonTool8 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("WorkWeek", "DateButtons")
        Dim Appearance74 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim PopupMenuTool6 As Infragistics.Win.UltraWinToolbars.PopupMenuTool = New Infragistics.Win.UltraWinToolbars.PopupMenuTool("menuView")
        Dim StateButtonTool9 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("menuMain_View_Standard", "ViewStyle")
        Dim StateButtonTool10 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("menuMain_View_Office2003", "ViewStyle")
        Dim StateButtonTool11 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("menuMain_View_VisualStudio2005", "ViewStyle")
        Dim PopupMenuTool7 As Infragistics.Win.UltraWinToolbars.PopupMenuTool = New Infragistics.Win.UltraWinToolbars.PopupMenuTool("Office2007")
        Dim StateButtonTool12 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("menuMain_View_Standard", "ViewStyle")
        Dim StateButtonTool13 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("menuMain_View_Office2003", "ViewStyle")
        Dim ButtonTool16 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("Owners")
        Dim Appearance75 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ComboBoxTool2 As Infragistics.Win.UltraWinToolbars.ComboBoxTool = New Infragistics.Win.UltraWinToolbars.ComboBoxTool("FindOwner")
        Dim Appearance76 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ValueList1 As Infragistics.Win.ValueList = New Infragistics.Win.ValueList(0)
        Dim PopupMenuTool8 As Infragistics.Win.UltraWinToolbars.PopupMenuTool = New Infragistics.Win.UltraWinToolbars.PopupMenuTool("Office2007")
        Dim StateButtonTool14 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("menuMain_View_Office2007_Blue", "ViewStyle")
        Dim StateButtonTool15 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("menuMain_View_Office2007_Black", "ViewStyle")
        Dim StateButtonTool16 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("menuMain_View_Office2007_Silver", "ViewStyle")
        Dim StateButtonTool17 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("menuMain_View_VisualStudio2005", "ViewStyle")
        Dim StateButtonTool18 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("menuMain_View_Office2007_Blue", "ViewStyle")
        Dim StateButtonTool19 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("menuMain_View_Office2007_Black", "ViewStyle")
        Dim StateButtonTool20 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("menuMain_View_Office2007_Silver", "ViewStyle")
        Dim StateButtonTool21 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("Timeline", "DateButtons")
        Dim Appearance77 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool17 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("menuMain_File_Exit")
        Dim ButtonTool21 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuAppoint")
        Dim Appearance78 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim StateButtonTool24 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("mnuGrid", "DateButtons")
        Dim LabelTool2 As Infragistics.Win.UltraWinToolbars.LabelTool = New Infragistics.Win.UltraWinToolbars.LabelTool("目前客戶名稱")
        Dim TextBoxTool2 As Infragistics.Win.UltraWinToolbars.TextBoxTool = New Infragistics.Win.UltraWinToolbars.TextBoxTool("mnuCustName")
        Dim ButtonTool4 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuAssignCust")
        Dim TextBoxTool3 As Infragistics.Win.UltraWinToolbars.TextBoxTool = New Infragistics.Win.UltraWinToolbars.TextBoxTool("mnuCustID")
        Dim ButtonTool6 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuAppointmentSeach")
        Dim Appearance42 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.pnlRight = New System.Windows.Forms.Panel()
        Me.btnClose = New System.Windows.Forms.Button()
        Me.pnlGridList = New System.Windows.Forms.Panel()
        Me.ultraGrid1 = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.UltraDataSource1 = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.lblDateRangeValue = New System.Windows.Forms.Label()
        Me.lblDateRange = New System.Windows.Forms.Label()
        Me.ultraTimelineView1 = New Infragistics.Win.UltraWinSchedule.UltraTimelineView()
        Me.ultraCalendarInfo1 = New Infragistics.Win.UltraWinSchedule.UltraCalendarInfo(Me.components)
        Me.ultraCalendarLook1 = New Infragistics.Win.UltraWinSchedule.UltraCalendarLook(Me.components)
        Me.ultraWeekView1 = New Infragistics.Win.UltraWinSchedule.UltraWeekView()
        Me.ultraMonthViewSingle1 = New Infragistics.Win.UltraWinSchedule.UltraMonthViewSingle()
        Me.ultraDayView1 = New Infragistics.Win.UltraWinSchedule.UltraDayView()
        Me.contextMenu1 = New System.Windows.Forms.ContextMenu()
        Me.mnuEditOwner = New System.Windows.Forms.MenuItem()
        Me.ultraSchedulePrintDocument1 = New Infragistics.Win.UltraWinSchedule.UltraSchedulePrintDocument(Me.components)
        Me.splitter1 = New System.Windows.Forms.Splitter()
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.ultraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.pnlLeft = New System.Windows.Forms.Panel()
        Me.pnlPropertyGrid = New System.Windows.Forms.Panel()
        Me.pnlDoctorsList = New Infragistics.Win.Misc.UltraPanel()
        Me.lvDoctors = New System.Windows.Forms.ListView()
        Me.colEmpID = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.colEmpName = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.UltraSplitter1 = New Infragistics.Win.Misc.UltraSplitter()
        Me.pnlRemark = New System.Windows.Forms.Panel()
        Me.txtRemarks = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.btnSaveRemark = New Infragistics.Win.Misc.UltraButton()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnFilter = New Infragistics.Win.Misc.UltraButton()
        Me.txtEmpName = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.lblPosType = New System.Windows.Forms.Label()
        Me.splitter2 = New System.Windows.Forms.Splitter()
        Me.pnlMonthViewMulti = New System.Windows.Forms.Panel()
        Me.ultraMonthViewMulti1 = New Infragistics.Win.UltraWinSchedule.UltraMonthViewMulti()
        Me.printPreviewDialog1 = New System.Windows.Forms.PrintPreviewDialog()
        Me.pnlRight.SuspendLayout()
        Me.pnlGridList.SuspendLayout()
        CType(Me.ultraGrid1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraDataSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        CType(Me.ultraTimelineView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ultraWeekView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ultraMonthViewSingle1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ultraDayView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ultraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlLeft.SuspendLayout()
        Me.pnlPropertyGrid.SuspendLayout()
        Me.pnlDoctorsList.ClientArea.SuspendLayout()
        Me.pnlDoctorsList.SuspendLayout()
        Me.pnlRemark.SuspendLayout()
        CType(Me.txtRemarks, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.txtEmpName, System.ComponentModel.ISupportInitialize).BeginInit()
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
        resources.ApplyResources(Me.pnlRight, "pnlRight")
        Me.pnlRight.Name = "pnlRight"
        '
        'btnClose
        '
        Me.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel
        resources.ApplyResources(Me.btnClose, "btnClose")
        Me.btnClose.Name = "btnClose"
        Me.btnClose.UseVisualStyleBackColor = True
        '
        'pnlGridList
        '
        Me.pnlGridList.Controls.Add(Me.ultraGrid1)
        Me.pnlGridList.Controls.Add(Me.Panel2)
        resources.ApplyResources(Me.pnlGridList, "pnlGridList")
        Me.pnlGridList.Name = "pnlGridList"
        '
        'ultraGrid1
        '
        Me.ultraGrid1.DataSource = Me.UltraDataSource1
        UltraGridColumn13.Header.VisiblePosition = 0
        UltraGridColumn13.Hidden = True
        resources.ApplyResources(UltraGridColumn14.Header, "UltraGridColumn14.Header")
        UltraGridColumn14.Header.VisiblePosition = 1
        UltraGridColumn14.ForceApplyResources = "Header"
        resources.ApplyResources(UltraGridColumn15.Header, "UltraGridColumn15.Header")
        UltraGridColumn15.Header.VisiblePosition = 2
        UltraGridColumn15.Width = 202
        UltraGridColumn15.ForceApplyResources = "Header"
        resources.ApplyResources(Appearance4, "Appearance4")
        Appearance4.ForceApplyResources = ""
        UltraGridColumn16.CellAppearance = Appearance4
        resources.ApplyResources(UltraGridColumn16.Header, "UltraGridColumn16.Header")
        UltraGridColumn16.Header.VisiblePosition = 3
        UltraGridColumn16.Width = 114
        UltraGridColumn16.ForceApplyResources = "Header"
        UltraGridColumn17.Header.VisiblePosition = 4
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn13, UltraGridColumn14, UltraGridColumn15, UltraGridColumn16, UltraGridColumn17})
        UltraGridColumn18.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn18.Header.VisiblePosition = 0
        UltraGridColumn18.Hidden = True
        UltraGridColumn19.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn19.Header, "UltraGridColumn19.Header")
        UltraGridColumn19.Header.VisiblePosition = 1
        UltraGridColumn19.Hidden = True
        UltraGridColumn19.ForceApplyResources = "Header"
        UltraGridColumn20.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn20.Header, "UltraGridColumn20.Header")
        UltraGridColumn20.Header.VisiblePosition = 3
        UltraGridColumn20.RowLayoutColumnInfo.OriginX = 0
        UltraGridColumn20.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn20.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn20.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn20.ForceApplyResources = "Header"
        UltraGridColumn21.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn21.Header, "UltraGridColumn21.Header")
        UltraGridColumn21.Header.VisiblePosition = 2
        UltraGridColumn21.RowLayoutColumnInfo.OriginX = 2
        UltraGridColumn21.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn21.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(117, 0)
        UltraGridColumn21.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn21.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn21.ForceApplyResources = "Header"
        UltraGridColumn22.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn22.Header, "UltraGridColumn22.Header")
        UltraGridColumn22.Header.VisiblePosition = 5
        UltraGridColumn22.MaskDisplayMode = Infragistics.Win.UltraWinMaskedEdit.MaskMode.IncludeLiterals
        resources.ApplyResources(UltraGridColumn22, "UltraGridColumn22")
        UltraGridColumn22.RowLayoutColumnInfo.OriginX = 4
        UltraGridColumn22.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn22.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(157, 0)
        UltraGridColumn22.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn22.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn22.ForceApplyResources = "Header|"
        UltraGridColumn23.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn23.Header, "UltraGridColumn23.Header")
        UltraGridColumn23.Header.VisiblePosition = 6
        UltraGridColumn23.MaskDisplayMode = Infragistics.Win.UltraWinMaskedEdit.MaskMode.IncludeLiterals
        resources.ApplyResources(UltraGridColumn23, "UltraGridColumn23")
        UltraGridColumn23.RowLayoutColumnInfo.OriginX = 6
        UltraGridColumn23.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn23.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(158, 0)
        UltraGridColumn23.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn23.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn23.ForceApplyResources = "Header|"
        UltraGridColumn24.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance5, "Appearance5")
        Appearance5.ForceApplyResources = ""
        UltraGridColumn24.Header.Appearance = Appearance5
        resources.ApplyResources(UltraGridColumn24.Header, "UltraGridColumn24.Header")
        UltraGridColumn24.Header.VisiblePosition = 4
        UltraGridColumn24.RowLayoutColumnInfo.OriginX = 8
        UltraGridColumn24.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn24.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn24.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn24.Width = 200
        UltraGridColumn24.ForceApplyResources = "Header"
        UltraGridBand2.Columns.AddRange(New Object() {UltraGridColumn18, UltraGridColumn19, UltraGridColumn20, UltraGridColumn21, UltraGridColumn22, UltraGridColumn23, UltraGridColumn24})
        Appearance6.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        UltraGridBand2.Header.Appearance = Appearance6
        UltraGridBand2.Header.Caption = resources.GetString("resource.Caption")
        UltraGridBand2.HeaderVisible = True
        UltraGridBand2.RowLayoutStyle = Infragistics.Win.UltraWinGrid.RowLayoutStyle.ColumnLayout
        Me.ultraGrid1.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Me.ultraGrid1.DisplayLayout.BandsSerializer.Add(UltraGridBand2)
        resources.ApplyResources(Me.ultraGrid1, "ultraGrid1")
        Me.ultraGrid1.Name = "ultraGrid1"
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
        resources.ApplyResources(Me.Panel2, "Panel2")
        Me.Panel2.Name = "Panel2"
        '
        'lblDateRangeValue
        '
        resources.ApplyResources(Me.lblDateRangeValue, "lblDateRangeValue")
        Me.lblDateRangeValue.Name = "lblDateRangeValue"
        '
        'lblDateRange
        '
        resources.ApplyResources(Me.lblDateRange, "lblDateRange")
        Me.lblDateRange.Name = "lblDateRange"
        '
        'ultraTimelineView1
        '
        Me.ultraTimelineView1.CalendarInfo = Me.ultraCalendarInfo1
        Me.ultraTimelineView1.CalendarLook = Me.ultraCalendarLook1
        Me.ultraTimelineView1.ColumnWidth = 0
        resources.ApplyResources(Me.ultraTimelineView1, "ultraTimelineView1")
        Me.ultraTimelineView1.Name = "ultraTimelineView1"
        Me.ultraTimelineView1.PrimaryInterval = TimeInterval1
        '
        'ultraCalendarInfo1
        '
        Me.ultraCalendarInfo1.AllowAllDayEvents = False
        '
        'ultraCalendarLook1
        '
        Me.ultraCalendarLook1.ViewStyle = Infragistics.Win.UltraWinSchedule.ViewStyle.Office2007
        '
        'ultraWeekView1
        '
        Me.ultraWeekView1.CalendarInfo = Me.ultraCalendarInfo1
        Me.ultraWeekView1.CalendarLook = Me.ultraCalendarLook1
        resources.ApplyResources(Me.ultraWeekView1, "ultraWeekView1")
        Me.ultraWeekView1.Name = "ultraWeekView1"
        '
        'ultraMonthViewSingle1
        '
        Me.ultraMonthViewSingle1.CalendarInfo = Me.ultraCalendarInfo1
        Me.ultraMonthViewSingle1.CalendarLook = Me.ultraCalendarLook1
        resources.ApplyResources(Me.ultraMonthViewSingle1, "ultraMonthViewSingle1")
        Me.ultraMonthViewSingle1.Name = "ultraMonthViewSingle1"
        '
        'ultraDayView1
        '
        Me.ultraDayView1.CalendarInfo = Me.ultraCalendarInfo1
        Me.ultraDayView1.CalendarLook = Me.ultraCalendarLook1
        resources.ApplyResources(Me.ultraDayView1, "ultraDayView1")
        Me.ultraDayView1.Name = "ultraDayView1"
        Me.ultraDayView1.ShowClickToAddIndicator = Infragistics.Win.DefaultableBoolean.[False]
        '
        'contextMenu1
        '
        Me.contextMenu1.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.mnuEditOwner})
        '
        'mnuEditOwner
        '
        Me.mnuEditOwner.Index = 0
        resources.ApplyResources(Me.mnuEditOwner, "mnuEditOwner")
        '
        'splitter1
        '
        Me.splitter1.BackColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(235, Byte), Integer), CType(CType(254, Byte), Integer))
        resources.ApplyResources(Me.splitter1, "splitter1")
        Me.splitter1.Name = "splitter1"
        Me.splitter1.TabStop = False
        '
        '_frmAppointmentGrouping_Toolbars_Dock_Area_Top
        '
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Top.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmAppointmentGrouping_Toolbars_Dock_Area_Top, "_frmAppointmentGrouping_Toolbars_Dock_Area_Top")
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Top.Name = "_frmAppointmentGrouping_Toolbars_Dock_Area_Top"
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
        Me.ultraToolbarsManager1.ShowFullMenusDelay = 500
        Me.ultraToolbarsManager1.Style = Infragistics.Win.UltraWinToolbars.ToolbarStyle.Office2007
        UltraToolbar1.DockedColumn = 0
        UltraToolbar1.DockedRow = 0
        UltraToolbar1.IsMainMenuBar = True
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool19})
        resources.ApplyResources(Appearance63.FontData, "Appearance63.FontData")
        resources.ApplyResources(Appearance63, "Appearance63")
        Appearance63.ForceApplyResources = "FontData|"
        UltraToolbar1.Settings.Appearance = Appearance63
        resources.ApplyResources(UltraToolbar1, "UltraToolbar1")
        UltraToolbar2.DockedColumn = 0
        UltraToolbar2.DockedRow = 1
        ButtonTool20.InstanceProps.IsFirstInGroup = True
        ButtonTool3.InstanceProps.IsFirstInGroup = True
        StateButtonTool1.Checked = True
        StateButtonTool1.InstanceProps.IsFirstInGroup = True
        UltraToolbar2.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool20, ButtonTool2, ButtonTool3, StateButtonTool1, StateButtonTool2, StateButtonTool3, StateButtonTool4, StateButtonTool23, StateButtonTool22, LabelTool1, TextBoxTool5, TextBoxTool6})
        resources.ApplyResources(Appearance64.FontData, "Appearance64.FontData")
        resources.ApplyResources(Appearance64, "Appearance64")
        Appearance64.ForceApplyResources = "FontData|"
        UltraToolbar2.Settings.Appearance = Appearance64
        resources.ApplyResources(UltraToolbar2, "UltraToolbar2")
        Me.ultraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1, UltraToolbar2})
        Appearance65.Image = CType(resources.GetObject("Appearance65.Image"), Object)
        resources.ApplyResources(Appearance65.FontData, "Appearance65.FontData")
        resources.ApplyResources(Appearance65, "Appearance65")
        Appearance65.ForceApplyResources = "FontData|"
        PopupMenuTool5.SharedPropsInternal.AppearancesSmall.Appearance = Appearance65
        resources.ApplyResources(PopupMenuTool5.SharedPropsInternal, "PopupMenuTool5.SharedPropsInternal")
        PopupMenuTool5.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        PopupMenuTool5.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool7, ButtonTool8, ButtonTool9})
        PopupMenuTool5.ForceApplyResources = "SharedPropsInternal"
        Appearance66.Image = CType(resources.GetObject("Appearance66.Image"), Object)
        resources.ApplyResources(Appearance66.FontData, "Appearance66.FontData")
        resources.ApplyResources(Appearance66, "Appearance66")
        Appearance66.ForceApplyResources = "FontData|"
        ButtonTool10.SharedPropsInternal.AppearancesSmall.Appearance = Appearance66
        resources.ApplyResources(ButtonTool10.SharedPropsInternal, "ButtonTool10.SharedPropsInternal")
        ButtonTool10.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool10.ForceApplyResources = "SharedPropsInternal"
        Appearance67.Image = CType(resources.GetObject("Appearance67.Image"), Object)
        resources.ApplyResources(Appearance67.FontData, "Appearance67.FontData")
        resources.ApplyResources(Appearance67, "Appearance67")
        Appearance67.ForceApplyResources = "FontData|"
        ButtonTool11.SharedPropsInternal.AppearancesSmall.Appearance = Appearance67
        resources.ApplyResources(ButtonTool11.SharedPropsInternal, "ButtonTool11.SharedPropsInternal")
        ButtonTool11.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool11.ForceApplyResources = "SharedPropsInternal"
        Appearance68.Image = CType(resources.GetObject("Appearance68.Image"), Object)
        resources.ApplyResources(Appearance68.FontData, "Appearance68.FontData")
        resources.ApplyResources(Appearance68, "Appearance68")
        Appearance68.ForceApplyResources = "FontData|"
        ButtonTool12.SharedPropsInternal.AppearancesSmall.Appearance = Appearance68
        resources.ApplyResources(ButtonTool12.SharedPropsInternal, "ButtonTool12.SharedPropsInternal")
        ButtonTool12.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool12.ForceApplyResources = "SharedPropsInternal"
        Appearance69.Image = CType(resources.GetObject("Appearance69.Image"), Object)
        resources.ApplyResources(Appearance69.FontData, "Appearance69.FontData")
        resources.ApplyResources(Appearance69, "Appearance69")
        Appearance69.ForceApplyResources = "FontData|"
        ButtonTool13.SharedPropsInternal.AppearancesSmall.Appearance = Appearance69
        resources.ApplyResources(ButtonTool13.SharedPropsInternal, "ButtonTool13.SharedPropsInternal")
        ButtonTool13.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageOnlyOnToolbars
        ButtonTool13.ForceApplyResources = "SharedPropsInternal"
        Appearance70.Image = Global.Clinic13.My.Resources.Resources.Appointment
        resources.ApplyResources(Appearance70.FontData, "Appearance70.FontData")
        resources.ApplyResources(Appearance70, "Appearance70")
        Appearance70.ForceApplyResources = "FontData|"
        ButtonTool14.SharedPropsInternal.AppearancesSmall.Appearance = Appearance70
        resources.ApplyResources(ButtonTool14.SharedPropsInternal, "ButtonTool14.SharedPropsInternal")
        ButtonTool14.ForceApplyResources = "SharedPropsInternal"
        StateButtonTool5.Checked = True
        StateButtonTool5.OptionSetKey = "DateButtons"
        Appearance71.Image = CType(resources.GetObject("Appearance71.Image"), Object)
        resources.ApplyResources(Appearance71.FontData, "Appearance71.FontData")
        resources.ApplyResources(Appearance71, "Appearance71")
        Appearance71.ForceApplyResources = "FontData|"
        StateButtonTool5.SharedPropsInternal.AppearancesSmall.Appearance = Appearance71
        resources.ApplyResources(StateButtonTool5.SharedPropsInternal, "StateButtonTool5.SharedPropsInternal")
        StateButtonTool5.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        StateButtonTool5.ForceApplyResources = "SharedPropsInternal"
        StateButtonTool6.OptionSetKey = "DateButtons"
        Appearance72.Image = CType(resources.GetObject("Appearance72.Image"), Object)
        resources.ApplyResources(Appearance72.FontData, "Appearance72.FontData")
        resources.ApplyResources(Appearance72, "Appearance72")
        Appearance72.ForceApplyResources = "FontData|"
        StateButtonTool6.SharedPropsInternal.AppearancesSmall.Appearance = Appearance72
        resources.ApplyResources(StateButtonTool6.SharedPropsInternal, "StateButtonTool6.SharedPropsInternal")
        StateButtonTool6.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        StateButtonTool6.ForceApplyResources = "SharedPropsInternal"
        StateButtonTool7.OptionSetKey = "DateButtons"
        Appearance73.Image = CType(resources.GetObject("Appearance73.Image"), Object)
        resources.ApplyResources(Appearance73.FontData, "Appearance73.FontData")
        resources.ApplyResources(Appearance73, "Appearance73")
        Appearance73.ForceApplyResources = "FontData|"
        StateButtonTool7.SharedPropsInternal.AppearancesSmall.Appearance = Appearance73
        resources.ApplyResources(StateButtonTool7.SharedPropsInternal, "StateButtonTool7.SharedPropsInternal")
        StateButtonTool7.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        StateButtonTool7.ForceApplyResources = "SharedPropsInternal"
        resources.ApplyResources(ButtonTool15.SharedPropsInternal, "ButtonTool15.SharedPropsInternal")
        ButtonTool15.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.TextOnlyAlways
        ButtonTool15.ForceApplyResources = "SharedPropsInternal"
        StateButtonTool8.OptionSetKey = "DateButtons"
        Appearance74.Image = CType(resources.GetObject("Appearance74.Image"), Object)
        resources.ApplyResources(Appearance74.FontData, "Appearance74.FontData")
        resources.ApplyResources(Appearance74, "Appearance74")
        Appearance74.ForceApplyResources = "FontData|"
        StateButtonTool8.SharedPropsInternal.AppearancesSmall.Appearance = Appearance74
        resources.ApplyResources(StateButtonTool8.SharedPropsInternal, "StateButtonTool8.SharedPropsInternal")
        StateButtonTool8.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        StateButtonTool8.ForceApplyResources = "SharedPropsInternal"
        resources.ApplyResources(PopupMenuTool6.SharedPropsInternal, "PopupMenuTool6.SharedPropsInternal")
        StateButtonTool9.MenuDisplayStyle = Infragistics.Win.UltraWinToolbars.StateButtonMenuDisplayStyle.DisplayCheckmark
        StateButtonTool10.MenuDisplayStyle = Infragistics.Win.UltraWinToolbars.StateButtonMenuDisplayStyle.DisplayCheckmark
        StateButtonTool11.MenuDisplayStyle = Infragistics.Win.UltraWinToolbars.StateButtonMenuDisplayStyle.DisplayCheckmark
        PopupMenuTool6.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {StateButtonTool9, StateButtonTool10, StateButtonTool11, PopupMenuTool7})
        PopupMenuTool6.ForceApplyResources = "SharedPropsInternal"
        StateButtonTool12.MenuDisplayStyle = Infragistics.Win.UltraWinToolbars.StateButtonMenuDisplayStyle.DisplayCheckmark
        StateButtonTool12.OptionSetKey = "ViewStyle"
        resources.ApplyResources(StateButtonTool12.SharedPropsInternal, "StateButtonTool12.SharedPropsInternal")
        StateButtonTool12.ForceApplyResources = "SharedPropsInternal"
        StateButtonTool13.MenuDisplayStyle = Infragistics.Win.UltraWinToolbars.StateButtonMenuDisplayStyle.DisplayCheckmark
        StateButtonTool13.OptionSetKey = "ViewStyle"
        resources.ApplyResources(StateButtonTool13.SharedPropsInternal, "StateButtonTool13.SharedPropsInternal")
        StateButtonTool13.ForceApplyResources = "SharedPropsInternal"
        Appearance75.Image = CType(resources.GetObject("Appearance75.Image"), Object)
        resources.ApplyResources(Appearance75.FontData, "Appearance75.FontData")
        resources.ApplyResources(Appearance75, "Appearance75")
        Appearance75.ForceApplyResources = "FontData|"
        ButtonTool16.SharedPropsInternal.AppearancesSmall.Appearance = Appearance75
        resources.ApplyResources(ButtonTool16.SharedPropsInternal, "ButtonTool16.SharedPropsInternal")
        ButtonTool16.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool16.ForceApplyResources = "SharedPropsInternal"
        ComboBoxTool2.DropDownStyle = Infragistics.Win.DropDownStyle.DropDown
        Appearance76.Image = CType(resources.GetObject("Appearance76.Image"), Object)
        resources.ApplyResources(Appearance76.FontData, "Appearance76.FontData")
        resources.ApplyResources(Appearance76, "Appearance76")
        Appearance76.ForceApplyResources = "FontData|"
        ComboBoxTool2.SharedPropsInternal.AppearancesSmall.Appearance = Appearance76
        resources.ApplyResources(ComboBoxTool2.SharedPropsInternal, "ComboBoxTool2.SharedPropsInternal")
        ComboBoxTool2.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ComboBoxTool2.SharedPropsInternal.Width = 150
        resources.ApplyResources(ComboBoxTool2, "ComboBoxTool2")
        ComboBoxTool2.ValueList = ValueList1
        ComboBoxTool2.ForceApplyResources = "SharedPropsInternal|"
        resources.ApplyResources(PopupMenuTool8.SharedPropsInternal, "PopupMenuTool8.SharedPropsInternal")
        StateButtonTool14.Checked = True
        StateButtonTool14.MenuDisplayStyle = Infragistics.Win.UltraWinToolbars.StateButtonMenuDisplayStyle.DisplayCheckmark
        StateButtonTool15.MenuDisplayStyle = Infragistics.Win.UltraWinToolbars.StateButtonMenuDisplayStyle.DisplayCheckmark
        StateButtonTool16.MenuDisplayStyle = Infragistics.Win.UltraWinToolbars.StateButtonMenuDisplayStyle.DisplayCheckmark
        PopupMenuTool8.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {StateButtonTool14, StateButtonTool15, StateButtonTool16})
        PopupMenuTool8.ForceApplyResources = "SharedPropsInternal"
        StateButtonTool17.MenuDisplayStyle = Infragistics.Win.UltraWinToolbars.StateButtonMenuDisplayStyle.DisplayCheckmark
        StateButtonTool17.OptionSetKey = "ViewStyle"
        resources.ApplyResources(StateButtonTool17.SharedPropsInternal, "StateButtonTool17.SharedPropsInternal")
        StateButtonTool17.ForceApplyResources = "SharedPropsInternal"
        StateButtonTool18.Checked = True
        StateButtonTool18.MenuDisplayStyle = Infragistics.Win.UltraWinToolbars.StateButtonMenuDisplayStyle.DisplayCheckmark
        StateButtonTool18.OptionSetKey = "ViewStyle"
        resources.ApplyResources(StateButtonTool18.SharedPropsInternal, "StateButtonTool18.SharedPropsInternal")
        StateButtonTool18.ForceApplyResources = "SharedPropsInternal"
        StateButtonTool19.MenuDisplayStyle = Infragistics.Win.UltraWinToolbars.StateButtonMenuDisplayStyle.DisplayCheckmark
        StateButtonTool19.OptionSetKey = "ViewStyle"
        resources.ApplyResources(StateButtonTool19.SharedPropsInternal, "StateButtonTool19.SharedPropsInternal")
        StateButtonTool19.ForceApplyResources = "SharedPropsInternal"
        StateButtonTool20.MenuDisplayStyle = Infragistics.Win.UltraWinToolbars.StateButtonMenuDisplayStyle.DisplayCheckmark
        StateButtonTool20.OptionSetKey = "ViewStyle"
        resources.ApplyResources(StateButtonTool20.SharedPropsInternal, "StateButtonTool20.SharedPropsInternal")
        StateButtonTool20.ForceApplyResources = "SharedPropsInternal"
        StateButtonTool21.OptionSetKey = "DateButtons"
        Appearance77.Image = CType(resources.GetObject("Appearance77.Image"), Object)
        resources.ApplyResources(Appearance77.FontData, "Appearance77.FontData")
        resources.ApplyResources(Appearance77, "Appearance77")
        Appearance77.ForceApplyResources = "FontData|"
        StateButtonTool21.SharedPropsInternal.AppearancesSmall.Appearance = Appearance77
        resources.ApplyResources(StateButtonTool21.SharedPropsInternal, "StateButtonTool21.SharedPropsInternal")
        StateButtonTool21.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        StateButtonTool21.ForceApplyResources = "SharedPropsInternal"
        resources.ApplyResources(ButtonTool17.SharedPropsInternal, "ButtonTool17.SharedPropsInternal")
        ButtonTool17.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.TextOnlyAlways
        ButtonTool17.ForceApplyResources = "SharedPropsInternal"
        Appearance78.Image = Global.Clinic13.My.Resources.Resources.Appointment
        resources.ApplyResources(Appearance78.FontData, "Appearance78.FontData")
        resources.ApplyResources(Appearance78, "Appearance78")
        Appearance78.ForceApplyResources = "FontData|"
        ButtonTool21.SharedPropsInternal.AppearancesSmall.Appearance = Appearance78
        resources.ApplyResources(ButtonTool21.SharedPropsInternal, "ButtonTool21.SharedPropsInternal")
        ButtonTool21.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.TextOnlyAlways
        ButtonTool21.ForceApplyResources = "SharedPropsInternal"
        StateButtonTool24.OptionSetKey = "DateButtons"
        resources.ApplyResources(StateButtonTool24.SharedPropsInternal, "StateButtonTool24.SharedPropsInternal")
        StateButtonTool24.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.TextOnlyAlways
        StateButtonTool24.ForceApplyResources = "SharedPropsInternal"
        resources.ApplyResources(LabelTool2.SharedPropsInternal, "LabelTool2.SharedPropsInternal")
        LabelTool2.ForceApplyResources = "SharedPropsInternal"
        TextBoxTool2.Locked = True
        resources.ApplyResources(ButtonTool4.SharedPropsInternal, "ButtonTool4.SharedPropsInternal")
        ButtonTool4.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.TextOnlyAlways
        ButtonTool4.ForceApplyResources = "SharedPropsInternal"
        TextBoxTool3.Locked = True
        resources.ApplyResources(TextBoxTool3.SharedPropsInternal, "TextBoxTool3.SharedPropsInternal")
        TextBoxTool3.ForceApplyResources = "SharedPropsInternal"
        resources.ApplyResources(ButtonTool6.SharedPropsInternal, "ButtonTool6.SharedPropsInternal")
        ButtonTool6.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.TextOnlyAlways
        ButtonTool6.ForceApplyResources = "SharedPropsInternal"
        Me.ultraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {PopupMenuTool5, ButtonTool10, ButtonTool11, ButtonTool12, ButtonTool13, ButtonTool14, StateButtonTool5, StateButtonTool6, StateButtonTool7, ButtonTool15, StateButtonTool8, PopupMenuTool6, StateButtonTool12, StateButtonTool13, ButtonTool16, ComboBoxTool2, PopupMenuTool8, StateButtonTool17, StateButtonTool18, StateButtonTool19, StateButtonTool20, StateButtonTool21, ButtonTool17, ButtonTool21, StateButtonTool24, LabelTool2, TextBoxTool2, ButtonTool4, TextBoxTool3, ButtonTool6})
        '
        '_frmAppointmentGrouping_Toolbars_Dock_Area_Bottom
        '
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmAppointmentGrouping_Toolbars_Dock_Area_Bottom, "_frmAppointmentGrouping_Toolbars_Dock_Area_Bottom")
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Bottom.Name = "_frmAppointmentGrouping_Toolbars_Dock_Area_Bottom"
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.ultraToolbarsManager1
        '
        '_frmAppointmentGrouping_Toolbars_Dock_Area_Left
        '
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Left.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmAppointmentGrouping_Toolbars_Dock_Area_Left, "_frmAppointmentGrouping_Toolbars_Dock_Area_Left")
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Left.Name = "_frmAppointmentGrouping_Toolbars_Dock_Area_Left"
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Left.ToolbarsManager = Me.ultraToolbarsManager1
        '
        '_frmAppointmentGrouping_Toolbars_Dock_Area_Right
        '
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Right.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmAppointmentGrouping_Toolbars_Dock_Area_Right, "_frmAppointmentGrouping_Toolbars_Dock_Area_Right")
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Right.Name = "_frmAppointmentGrouping_Toolbars_Dock_Area_Right"
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Right.ToolbarsManager = Me.ultraToolbarsManager1
        '
        'pnlLeft
        '
        Me.pnlLeft.BackColor = System.Drawing.Color.White
        Me.pnlLeft.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlLeft.Controls.Add(Me.pnlPropertyGrid)
        Me.pnlLeft.Controls.Add(Me.splitter2)
        Me.pnlLeft.Controls.Add(Me.pnlMonthViewMulti)
        resources.ApplyResources(Me.pnlLeft, "pnlLeft")
        Me.pnlLeft.Name = "pnlLeft"
        '
        'pnlPropertyGrid
        '
        Me.pnlPropertyGrid.Controls.Add(Me.pnlDoctorsList)
        resources.ApplyResources(Me.pnlPropertyGrid, "pnlPropertyGrid")
        Me.pnlPropertyGrid.Name = "pnlPropertyGrid"
        '
        'pnlDoctorsList
        '
        '
        'pnlDoctorsList.ClientArea
        '
        Me.pnlDoctorsList.ClientArea.Controls.Add(Me.lvDoctors)
        Me.pnlDoctorsList.ClientArea.Controls.Add(Me.UltraSplitter1)
        Me.pnlDoctorsList.ClientArea.Controls.Add(Me.pnlRemark)
        Me.pnlDoctorsList.ClientArea.Controls.Add(Me.Panel1)
        resources.ApplyResources(Me.pnlDoctorsList, "pnlDoctorsList")
        Me.pnlDoctorsList.Name = "pnlDoctorsList"
        '
        'lvDoctors
        '
        Me.lvDoctors.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.colEmpID, Me.colEmpName})
        resources.ApplyResources(Me.lvDoctors, "lvDoctors")
        Me.lvDoctors.FullRowSelect = True
        Me.lvDoctors.MultiSelect = False
        Me.lvDoctors.Name = "lvDoctors"
        Me.lvDoctors.UseCompatibleStateImageBehavior = False
        Me.lvDoctors.View = System.Windows.Forms.View.Details
        '
        'colEmpID
        '
        resources.ApplyResources(Me.colEmpID, "colEmpID")
        '
        'colEmpName
        '
        resources.ApplyResources(Me.colEmpName, "colEmpName")
        '
        'UltraSplitter1
        '
        Me.UltraSplitter1.BackColor = System.Drawing.Color.White
        resources.ApplyResources(Me.UltraSplitter1, "UltraSplitter1")
        Me.UltraSplitter1.Name = "UltraSplitter1"
        Me.UltraSplitter1.RestoreExtent = 196
        '
        'pnlRemark
        '
        Me.pnlRemark.Controls.Add(Me.txtRemarks)
        Me.pnlRemark.Controls.Add(Me.btnSaveRemark)
        resources.ApplyResources(Me.pnlRemark, "pnlRemark")
        Me.pnlRemark.Name = "pnlRemark"
        '
        'txtRemarks
        '
        Me.txtRemarks.AcceptsReturn = True
        Appearance42.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
        resources.ApplyResources(Appearance42.FontData, "Appearance42.FontData")
        resources.ApplyResources(Appearance42, "Appearance42")
        Appearance42.ForceApplyResources = "FontData|"
        Me.txtRemarks.Appearance = Appearance42
        resources.ApplyResources(Me.txtRemarks, "txtRemarks")
        Me.txtRemarks.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
        Me.txtRemarks.Name = "txtRemarks"
        Me.txtRemarks.Scrollbars = System.Windows.Forms.ScrollBars.Vertical
        '
        'btnSaveRemark
        '
        resources.ApplyResources(Me.btnSaveRemark, "btnSaveRemark")
        Me.btnSaveRemark.Name = "btnSaveRemark"
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.btnFilter)
        Me.Panel1.Controls.Add(Me.txtEmpName)
        Me.Panel1.Controls.Add(Me.lblPosType)
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Name = "Panel1"
        '
        'btnFilter
        '
        resources.ApplyResources(Me.btnFilter, "btnFilter")
        Me.btnFilter.Name = "btnFilter"
        '
        'txtEmpName
        '
        resources.ApplyResources(Me.txtEmpName, "txtEmpName")
        Me.txtEmpName.Name = "txtEmpName"
        '
        'lblPosType
        '
        resources.ApplyResources(Me.lblPosType, "lblPosType")
        Me.lblPosType.Name = "lblPosType"
        '
        'splitter2
        '
        resources.ApplyResources(Me.splitter2, "splitter2")
        Me.splitter2.Name = "splitter2"
        Me.splitter2.TabStop = False
        '
        'pnlMonthViewMulti
        '
        Me.pnlMonthViewMulti.BackColor = System.Drawing.Color.Transparent
        Me.pnlMonthViewMulti.Controls.Add(Me.ultraMonthViewMulti1)
        resources.ApplyResources(Me.pnlMonthViewMulti, "pnlMonthViewMulti")
        Me.pnlMonthViewMulti.Name = "pnlMonthViewMulti"
        '
        'ultraMonthViewMulti1
        '
        Me.ultraMonthViewMulti1.BackColor = System.Drawing.SystemColors.Window
        Me.ultraMonthViewMulti1.CalendarInfo = Me.ultraCalendarInfo1
        Me.ultraMonthViewMulti1.CalendarLook = Me.ultraCalendarLook1
        resources.ApplyResources(Me.ultraMonthViewMulti1, "ultraMonthViewMulti1")
        Me.ultraMonthViewMulti1.Name = "ultraMonthViewMulti1"
        '
        'printPreviewDialog1
        '
        resources.ApplyResources(Me.printPreviewDialog1, "printPreviewDialog1")
        Me.printPreviewDialog1.Name = "printPreviewDialog1"
        '
        'frmDutyOff
        '
        resources.ApplyResources(Me, "$this")
        Me.CancelButton = Me.btnClose
        Me.Controls.Add(Me.pnlRight)
        Me.Controls.Add(Me.splitter1)
        Me.Controls.Add(Me.pnlLeft)
        Me.Controls.Add(Me._frmAppointmentGrouping_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._frmAppointmentGrouping_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._frmAppointmentGrouping_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me._frmAppointmentGrouping_Toolbars_Dock_Area_Top)
        Me.Name = "frmDutyOff"
        Me.ShowIcon = False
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
        CType(Me.ultraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlLeft.ResumeLayout(False)
        Me.pnlPropertyGrid.ResumeLayout(False)
        Me.pnlDoctorsList.ClientArea.ResumeLayout(False)
        Me.pnlDoctorsList.ResumeLayout(False)
        Me.pnlRemark.ResumeLayout(False)
        CType(Me.txtRemarks, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        CType(Me.txtEmpName, System.ComponentModel.ISupportInitialize).EndInit()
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
                    Me.SelectWorkWeek(_date)

                    If (e.Tool.Key = "WorkWeek") Then
                        Me.SelectWorkWeek(_date)
                    Else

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
        ''UltraDataSource1.Rows.SetCount(DoctorLst.Count)
        'Dim sRange As SelectedDateRanges = ultraCalendarInfo1.SelectedDateRanges
        'If sRange.Count > 0 Then
        '    lblDateRangeValue.Text = String.Format("{0}-{1}", sRange(0).StartDate.ToString("yyyy/MM/dd"), sRange(0).EndDate.ToString("yyyy/MM/dd"))
        '    Dim qryApp = From app In AppointmentLst Join dr In EmpLst On dr.emp_id Equals app.emp_id Where app.StartDateTime >= sRange(0).StartDate AndAlso app.EndDateTime < sRange(0).EndDate.AddDays(1) _
        '                 Select app, dr.emp_name

        '    'UltraGrid1.DataSource = DoctorLst   'AppointmentLst.Where(Function(p) p.StartDateTime >= sRange(0).StartDate AndAlso p.EndDateTime < sRange(0).EndDate.AddDays(1)).ToList
        '    UltraDataSource1.Rows.SetCount(EmpLst.Count)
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

        'UltraDataSource1.Rows.SetCount(DoctorLst.Count)
        Dim sRange As SelectedDateRanges = ultraCalendarInfo1.SelectedDateRanges
        If sRange.Count > 0 Then
            lblDateRangeValue.Text = String.Format("{0}-{1}", sRange(0).StartDate.ToString("yyyy/MM/dd"), sRange(0).EndDate.ToString("yyyy/MM/dd"))
            Dim qryApp = From app In AppointmentLst Join dr In EmpLst On dr.emp_id Equals app.emp_id Where app.StartDateTime >= sRange(0).StartDate AndAlso app.EndDateTime < sRange(0).EndDate.AddDays(1) _
                         Select app, dr.emp_name

            'UltraGrid1.DataSource = DoctorLst   'AppointmentLst.Where(Function(p) p.StartDateTime >= sRange(0).StartDate AndAlso p.EndDateTime < sRange(0).EndDate.AddDays(1)).ToList
            UltraDataSource1.Rows.SetCount(EmpLst.Count)
            Dim strEmpID As String = ""
            For j As Integer = 0 To EmpLst.Count - 1
                strEmpID = EmpLst(j).emp_id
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
        '新增假日排程
        Dim appEditor As FrmDutyOffEditor = OpenAppointmentEditor(Factory.enuFormMode.Create)
        If appEditor IsNot Nothing Then
            If appEditor.ShowDialog = Windows.Forms.DialogResult.OK Then
                AppointmentLst.Add(appEditor.appObj)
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
    Function OpenAppointmentEditor(ByVal formMode As BeautyBase.Factory.enuFormMode, Optional ByVal existingAppointment As Appointment = Nothing) As FrmDutyOffEditor
        Dim assignedDoctor As Owner = Nothing
        Dim appointmentObj As Appointment = Nothing

        '取得Appointment物件
        Select Case formMode
            Case Factory.enuFormMode.Create
                '取得EmpID
                If String.IsNullOrEmpty(CType(ultraToolbarsManager1.Tools("mnuCustID"), TextBoxTool).Text) Then
                    MessageBox.Show("請先選擇指定員工", "新增假日排程提示", MessageBoxButtons.OK)
                    Return Nothing
                Else
                    currentSelectedDoctor = CType(ultraToolbarsManager1.Tools("mnuCustID"), TextBoxTool).Text
                End If

                If CurrentUser.instance.LoginInfo.priority_id > 1 AndAlso CurrentUser.instance.LoginInfo.emp_id <> currentSelectedDoctor Then
                    MessageBox.Show("非本人或系統管理員" & vbCrLf & "無法新增他人假日排程", "假日排程新增提示")
                    Return Nothing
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
                appointmentObj.Subject = "休假"

            Case Factory.enuFormMode.Edit
                If CurrentUser.instance.LoginInfo.priority_id > 1 AndAlso CurrentUser.instance.LoginInfo.emp_id <> currentSelectedDoctor Then
                    MessageBox.Show("非本人或系統管理員" & vbCrLf & "無法新增他人假日排程", "假日排程新增提示")
                    Return Nothing
                ElseIf existingAppointment.Subject <> "休假" Then
                    MessageBox.Show("無法在休假排程修改[預約排程]", "排程修改提示")
                    Return Nothing
                End If
                appointmentObj = existingAppointment
                assignedDoctor = existingAppointment.Owner
        End Select

        Dim AppEditor As New FrmDutyOffEditor
        AppEditor.currentFormMode = formMode
        AppEditor.currentCalendarInfo = ultraCalendarInfo1
        AppEditor.appointmentObj = appointmentObj
        AppEditor.assignedDoctor = assignedDoctor
        Return AppEditor
    End Function
    Private Sub frmAppointment_FormClosed(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed
        'My.Forms.MainMenu.MdiParent = Me.MdiParent
        'My.Forms.MainMenu.Show()
    End Sub

    Dim AppointmentLst As List(Of BeautyDAL.appointmentB)
    Dim EmpLst As List(Of empp010)

    Sub InitLoad()
        'LoadPosType()
        LoadBindingData()
    End Sub

    Sub LoadDoctorList()
        lvDoctors.Items.Clear()
        Dim lvItem As ListViewItem
        For Each item In EmpLst
            lvItem = New ListViewItem
            lvItem.Text = item.emp_id
            'lvItem.SubItems.Add(New ListViewItem.ListViewSubItem(lvItem, item.emp_id))
            lvItem.SubItems.Add(New ListViewItem.ListViewSubItem(lvItem, item.emp_name))
            lvDoctors.Items.Add(lvItem)
        Next
        If lvDoctors.Items.Count > 0 Then
            lvDoctors.Items(0).Selected = True
            lvDoctors_Click(lvDoctors, Nothing)
        End If

    End Sub

    Sub LoadBindingData()
        AppointmentLst = ScheduleFactory.GetAppointments
        EmpLst = Emp.GetExistingAccounts()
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

            '	Set some control properties to highlight the Appointment Grouping features
            Me.ultraDayView1.GroupingStyle = DayViewGroupingStyle.DateWithinOwner
            Me.ultraDayView1.MinimumColumnWidth = 150
            'Me.ultraDayView1.MaximumVisibleDays = 5

            'Me.ultraDayView1.CalendarInfo.SelectedDateRanges.Clear()
            'Me.ultraDayView1.CalendarInfo.SelectedDateRanges.Add(DateTime.Today, 3)

            Dim _date As DateTime = DateTime.Now
            Me.SelectWorkWeek(_date)

            'Dim drawFilter As IUIElementDrawFilter = New DayDrawFilter()
            'Me.ultraDayView1.DrawFilter = drawFilter
            'For Each item In ultraDayView1.CalendarInfo.DaysOfWeek
            '    item.IsWorkDay = False
            'Next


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

            LoadDoctorList()
        Catch ex As Exception

        End Try
    End Sub

    Private Sub ultraCalendarInfo1_BeforeAppointmentRemoved(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinSchedule.CancelableAppointmentEventArgs) Handles ultraCalendarInfo1.BeforeAppointmentRemoved
        Dim emp_id As String = e.Appointment.Owner.Key
        If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_delete, True) Then
            e.Cancel = True
            Exit Sub
        End If

        If e.Appointment.Subject <> "休假" Then
            MessageBox.Show("無法在休假排程刪除預約排程", "排程刪除提示")
            e.Cancel = True
            Exit Sub
        ElseIf CurrentUser.instance.LoginInfo.priority_id > 1 AndAlso CurrentUser.instance.LoginInfo.emp_id <> emp_id Then
            MessageBox.Show("非此排程的擁有者或系統管理員" & vbCrLf & "無法刪除此排程", "排程刪除提示")
            e.Cancel = True
            Exit Sub
        End If

        If MessageBox.Show("你確定要刪除這個排程?", "刪除排程警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.OK Then
            ScheduleFactory.DeleteAppoint(e.Appointment.DataKey)
            AppointmentLst.Remove(AppointmentLst.Where(Function(p) p.pkey = e.Appointment.DataKey).FirstOrDefault)
            'ultraCalendarInfo1.Appointments.Remove(e.Appointment)
        Else
            e.Cancel = True
        End If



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

        'Dim stateButton As StateButtonTool = DirectCast(Me.ultraToolbarsManager1.Tools("WorkWeek"), StateButtonTool)
        'If Not stateButton Is Nothing AndAlso stateButton.Checked AndAlso Me.ultraCalendarInfo1.SelectedDateRanges.SelectedDaysCount = 1 Then
        '    Dim _date As DateTime = Me.ultraCalendarInfo1.SelectedDateRanges(0).StartDate
        '    Me.SelectWorkWeek(_date)
        'End If

        If Me.ultraCalendarInfo1.SelectedDateRanges.SelectedDaysCount = 1 Then
            Dim _date As DateTime = Me.ultraCalendarInfo1.SelectedDateRanges(0).StartDate
            Me.SelectWorkWeek(_date)
        End If


        UpdateGridTable()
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

    Private Sub cbxDoctocContaining_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'Dim cnt As Integer = cbxDoctocContaining.Value
        'ultraDayView1.PreferredInViewColumnCount = cnt
        'ultraWeekView1.MaximumOwnersInView = cnt
        'ultraMonthViewSingle1.MaximumOwnersInView = cnt
        'ultraTimelineView1.MaximumOwnersInView = cnt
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
    Private Sub SetDoctorsBindings(Optional ByVal emp_id As String = "")
        ' DataSource & DataMember
        Dim specEmp = EmpLst.Where(Function(p) String.IsNullOrEmpty(emp_id) OrElse p.emp_id = emp_id).ToList
        Me.ultraCalendarInfo1.DataBindingsForOwners.SetDataBinding(specEmp, Nothing)

        ' Set the BindingContextControl so the component will use the same context
        ' that the grid and any other controls on the form are using. 
        Me.ultraCalendarInfo1.DataBindingsForOwners.BindingContextControl = Me

        ' Basic Owner properties
        Me.ultraCalendarInfo1.DataBindingsForOwners.KeyMember = "emp_id"
        Me.ultraCalendarInfo1.DataBindingsForOwners.NameMember = "emp_name"
        Me.ultraCalendarInfo1.DataBindingsForOwners.EmailAddressMember = "email"
        'Me.ultraCalendarInfo1.DataBindingsForOwners.VisibleMember = "Visible"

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

        Dim frmEditor As FrmDutyOffEditor
        If e.IsExistingAppointment Then
            If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_modify, True) Then
                Exit Sub
            End If

            Dim pkey As Guid = e.Appointment.DataKey
            Dim lst = AppointmentLst.Where(Function(p) p.pkey = pkey).FirstOrDefault
            If lst IsNot Nothing Then
                If String.IsNullOrEmpty(lst.cust_name & "") Then
                    For Each item In lst.Subject.Split(vbCrLf)
                        If item.Contains("姓名") Then
                            lst.cust_name = item.Replace("姓名", "").Replace(":", "").Replace(Chr(10), "").Trim()
                            If Not item.Contains("姓名:") Then
                                lst.Subject = lst.Subject.Replace("姓名", "姓名:")
                                e.Appointment.Subject = lst.Subject
                            End If
                            Exit For
                        End If
                    Next
                Else
                    If lst.Subject.Contains("姓名") AndAlso Not lst.Subject.Contains("姓名:") Then
                        lst.Subject = lst.Subject.Replace("姓名", "姓名:")
                        e.Appointment.Subject = lst.Subject
                    End If
                End If

                CType(ultraToolbarsManager1.Tools("mnuCustID"), TextBoxTool).Text = lst.cust_id
                CType(ultraToolbarsManager1.Tools("mnuCustName"), TextBoxTool).Text = lst.cust_name
                Dim cst As customer = CustFactory.instance.GetCustomer(lst.cust_id)
                CType(ultraToolbarsManager1.Tools("mnuCustID"), TextBoxTool).Tag = cst
            End If

            frmEditor = OpenAppointmentEditor(Factory.enuFormMode.Edit, e.Appointment)
        Else
            If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_insert, True) Then
                Exit Sub
            End If

            frmEditor = OpenAppointmentEditor(Factory.enuFormMode.Create)
        End If
        If frmEditor IsNot Nothing AndAlso frmEditor.ShowDialog() = Windows.Forms.DialogResult.OK Then
            If frmEditor.currentFormMode = Factory.enuFormMode.Delete Then
                Dim strMsg As String = ""
                strMsg = vbCrLf & "掛號單: " & frmEditor.appointmentObj.Location
                strMsg &= vbCrLf & "客戶姓名: " & frmEditor.appointmentObj.Subject
                strMsg &= vbCrLf & "開始時間: " & frmEditor.appointmentObj.StartDateTime
                strMsg &= vbCrLf & "結束時間: " & frmEditor.appointmentObj.EndDateTime

                If MessageBox.Show("你確定要刪除此項預約排程嗎?" & vbCrLf & vbCrLf & strMsg, "預約排程刪除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.OK Then
                    ultraCalendarInfo1.Appointments.Remove(frmEditor.appointmentObj)
                End If
            ElseIf frmEditor.currentFormMode = Factory.enuFormMode.Edit Then
                Dim oldObj = AppointmentLst.Where(Function(p) p.pkey = frmEditor.appObj.pkey).FirstOrDefault
                If oldObj IsNot Nothing Then
                    AppointmentLst.Remove(oldObj)
                End If
                AppointmentLst.Add(frmEditor.appObj)
            ElseIf frmEditor.currentFormMode = Factory.enuFormMode.Create Then
                Dim oldObj = AppointmentLst.Where(Function(p) p.pkey = frmEditor.appObj.pkey).FirstOrDefault
                If oldObj Is Nothing Then
                    AppointmentLst.Add(frmEditor.appObj)
                End If
            End If
        End If

    End Sub

    Private Sub UltraDataSource1_CellDataRequested(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinDataSource.CellDataRequestedEventArgs) Handles UltraDataSource1.CellDataRequested
        Select Case e.Column.Key
            Case "emp_id"
                If e.Row.Band.Key = "doctor" Then
                    e.Data = EmpLst(e.Row.Index).emp_id
                End If
            Case "emp_name"
                If e.Row.Band.Key = "doctor" Then
                    e.Data = EmpLst(e.Row.Index).emp_name
                End If
            Case "email"
                If e.Row.Band.Key = "doctor" Then
                    e.Data = EmpLst(e.Row.Index).email
                End If
        End Select
    End Sub

    Private Sub UltraGrid1_BeforeRowExpanded(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CancelableRowEventArgs) Handles ultraGrid1.BeforeRowExpanded
        'UltraDataSource1.Rows(e.Row.Index).GetChildRows("appointment").SetCount(AppointmentLst.Count)
    End Sub

    Private Sub lvDoctors_ItemCheck(ByVal sender As System.Object, ByVal e As System.Windows.Forms.ItemCheckEventArgs) Handles lvDoctors.ItemCheck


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
                Dim frm As FrmDutyOffEditor = OpenAppointmentEditor(Factory.enuFormMode.Edit, app)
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
            If origApp IsNot Nothing AndAlso origApp.StartDateTime.Value.ToString("yyyy/MM/dd") <> app.StartDateTime.ToString("yyyy/MM/dd") Then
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
        'e.Cancel = True
        'If MessageBox.Show("你確定要刪除這個排程?", "刪除排程警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.OK Then
        '    ScheduleFactory.DeleteAppoint(e.Appointments(0).DataKey)
        '    AppointmentLst.Remove(AppointmentLst.Where(Function(p) p.pkey = e.Appointments(0).DataKey).FirstOrDefault)
        '    ultraCalendarInfo1.Appointments.Remove(e.Appointments(0))

        'End If
        e.DisplayPromptMsg = False
    End Sub


    Private Sub ultraDayView1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ultraDayView1.Click
        If ultraDayView1.ActiveOwner IsNot Nothing Then
            currentSelectedDoctor = ultraDayView1.ActiveOwner.Key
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

    'Private Sub cbxPosType_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
    '    lblPosType.Text = String.Format("畫面可容納{0}數:", cbxPosType.Text)
    '    DoctorLst = ScheduleFactory.GetDoctors(cbxPosType.Value)
    '    LoadDoctorList()
    '    SetDoctorsBindings()
    '    SetAppointmentBindings()
    '    UpdateGridTable()
    'End Sub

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

    Private Sub btnFilter_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFilter.Click
        Dim strEmpName As String = ""
        strEmpName = Trim(txtEmpName.Value & "")
        lvDoctors.Items.Clear()
        Dim lvItem As ListViewItem
        For Each item In EmpLst.Where(Function(p) p.emp_name.Contains(strEmpName)).ToList()
            lvItem = New ListViewItem
            lvItem.Text = item.emp_id
            lvItem.SubItems.Add(New ListViewItem.ListViewSubItem(lvItem, item.emp_name))
            lvDoctors.Items.Add(lvItem)
        Next
    End Sub

    Private Sub lvDoctors_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lvDoctors.Click
        If lvDoctors.SelectedItems.Count > 0 Then
            Dim empID As String = lvDoctors.SelectedItems(0).Text
            Dim empName As String = lvDoctors.SelectedItems(0).SubItems(1).Text
            CType(ultraToolbarsManager1.Tools("mnuCustID"), TextBoxTool).Text = empID
            CType(ultraToolbarsManager1.Tools("mnuCustName"), TextBoxTool).Text = empName


            SetDoctorsBindings(empID)
            SetAppointmentBindings()
            UpdateGridTable()
        End If
    End Sub

    Private Sub ultraDayView1_BeforeAppointmentResized(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinSchedule.BeforeAppointmentResizedEventArgs) Handles ultraDayView1.BeforeAppointmentResized
        Dim emp_id As String = e.Appointment.Owner.Key
        If e.Appointment.Subject <> "休假" Then
            MessageBox.Show("無法在休假排程變動[預約排程時區]大小", "時區變動提示")
            e.Cancel = True
            Exit Sub
        ElseIf CurrentUser.instance.LoginInfo.priority_id > 1 AndAlso CurrentUser.instance.LoginInfo.emp_id <> emp_id Then
            MessageBox.Show("非此排程的擁有者或系統管理員" & vbCrLf & "無法變動[排程時區]大小", "時區變動提示")
            e.Cancel = True
            Exit Sub
        End If
    End Sub

    Private Sub ultraDayView1_BeforeAppointmentsMoved(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinSchedule.CancelableAppointmentsEventArgs) Handles ultraDayView1.BeforeAppointmentsMoved
        If e.Appointments.Count > 0 Then
            Dim emp_id As String = e.Appointments(0).Owner.Key
            If e.Appointments(0).Subject <> "休假" Then
                MessageBox.Show("無法在休假排程移動[預約排程時區]", "時區移動提示")
                e.Cancel = True
                Exit Sub
            ElseIf CurrentUser.instance.LoginInfo.priority_id > 1 AndAlso CurrentUser.instance.LoginInfo.emp_id <> emp_id Then
                MessageBox.Show("非此排程的擁有者或系統管理員" & vbCrLf & "無法移動[排程時區]", "時區移動提示")
                e.Cancel = True
                Exit Sub
            End If
        End If
    End Sub

    Private Sub ultraWeekView1_AppointmentsDragging(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinSchedule.AppointmentsDraggingEventArgs) Handles ultraWeekView1.AppointmentsDragging
        If e.Appointments.Count > 0 Then
            Dim emp_id As String = e.Appointments(0).Owner.Key
            If e.Appointments(0).Subject <> "休假" Then
                MessageBox.Show("無法在休假排程移動[預約排程時區]", "時區移動提示")
                e.Cancel = True
                Exit Sub
            ElseIf CurrentUser.instance.LoginInfo.priority_id > 1 AndAlso CurrentUser.instance.LoginInfo.emp_id <> emp_id Then
                MessageBox.Show("非此排程的擁有者或系統管理員" & vbCrLf & "無法移動[排程時區]", "時區移動提示")
                e.Cancel = True
                Exit Sub
            End If
        End If
    End Sub

    Private Sub ultraMonthViewSingle1_AppointmentsDragging(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinSchedule.AppointmentsDraggingEventArgs) Handles ultraMonthViewSingle1.AppointmentsDragging
        If e.Appointments.Count > 0 Then
            Dim emp_id As String = e.Appointments(0).Owner.Key
            If e.Appointments(0).Subject <> "休假" Then
                MessageBox.Show("無法在休假排程移動[預約排程時區]", "時區移動提示")
                e.Cancel = True
                Exit Sub
            ElseIf CurrentUser.instance.LoginInfo.priority_id > 1 AndAlso CurrentUser.instance.LoginInfo.emp_id <> emp_id Then
                MessageBox.Show("非此排程的擁有者或系統管理員" & vbCrLf & "無法移動[排程時區]", "時區移動提示")
                e.Cancel = True
                Exit Sub
            End If
        End If
    End Sub

    Private Sub ultraTimelineView1_AppointmentsDragging(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinSchedule.AppointmentsDraggingEventArgs) Handles ultraTimelineView1.AppointmentsDragging
        If e.Appointments.Count > 0 Then
            Dim emp_id As String = e.Appointments(0).Owner.Key
            If e.Appointments(0).Subject <> "休假" Then
                MessageBox.Show("無法在休假排程移動[預約排程時區]", "時區移動提示")
                e.Cancel = True
                Exit Sub
            ElseIf CurrentUser.instance.LoginInfo.priority_id > 1 AndAlso CurrentUser.instance.LoginInfo.emp_id <> emp_id Then
                MessageBox.Show("非此排程的擁有者或系統管理員" & vbCrLf & "無法移動[排程時區]", "時區移動提示")
                e.Cancel = True
                Exit Sub
            End If
        End If
    End Sub

    Private Sub ultraTimelineView1_AppointmentResizing(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinSchedule.AppointmentResizingEventArgs) Handles ultraTimelineView1.AppointmentResizing
        Dim emp_id As String = e.Appointment.Owner.Key
        If e.Appointment.Subject <> "休假" Then
            MessageBox.Show("無法在休假排程變動[預約排程時區]大小", "時區變動提示")
            e.Cancel = True
            Exit Sub
        ElseIf CurrentUser.instance.LoginInfo.priority_id > 1 AndAlso CurrentUser.instance.LoginInfo.emp_id <> emp_id Then
            MessageBox.Show("非此排程的擁有者或系統管理員" & vbCrLf & "無法變動[排程時區]大小", "時區變動提示")
            e.Cancel = True
            Exit Sub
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

    Private Sub btnSaveRemark_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSaveRemark.Click
        Dim rs = ScheduleFactory.UpdateAppointmentRemark(txtRemarks.Tag)
        If rs.IsSuccess Then
            Factory.ShowBalloonTip("備註己更新")
        Else
            Factory.ShowBalloonTip(rs.message, "更新失敗")
        End If
    End Sub
End Class