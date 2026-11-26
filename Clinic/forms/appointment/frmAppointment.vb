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

Public Class frmAppointment
    Inherits System.Windows.Forms.Form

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
    Friend WithEvents cbxDoctocContaining As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents ultraGrid1 As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents UltraDataSource1 As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents pnlGridList As System.Windows.Forms.Panel
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents lblDateRange As System.Windows.Forms.Label
    Friend WithEvents lblDateRangeValue As System.Windows.Forms.Label
    Friend WithEvents lvDoctors As System.Windows.Forms.ListView
    Friend WithEvents ColumnHeader1 As System.Windows.Forms.ColumnHeader
    Friend WithEvents ColumnHeader2 As System.Windows.Forms.ColumnHeader
    Friend WithEvents ColumnHeader3 As System.Windows.Forms.ColumnHeader
    Friend WithEvents colEmpID As System.Windows.Forms.ColumnHeader
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents cbxPosType As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents printPreviewDialog1 As System.Windows.Forms.PrintPreviewDialog
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("doctor", -1)
        Dim UltraGridColumn1 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("emp_id")
        Dim UltraGridColumn2 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("emp_name")
        Dim UltraGridColumn3 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("email")
        Dim UltraGridColumn4 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cnt", -1, Nothing, 0, Infragistics.Win.UltraWinGrid.SortIndicator.Descending, False)
        Dim UltraGridColumn5 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("appointment")
        Dim UltraGridBand2 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("appointment", 0)
        Dim UltraGridColumn6 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("emp_id")
        Dim UltraGridColumn7 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("emp_name")
        Dim UltraGridColumn8 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("subject")
        Dim UltraGridColumn9 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name")
        Dim UltraGridColumn10 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("startdatetime")
        Dim UltraGridColumn11 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("enddatetime")
        Dim UltraGridColumn12 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("description")
        Dim UltraDataBand1 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("appointment")
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("emp_id")
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("emp_name")
        Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("subject")
        Dim UltraDataColumn4 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn5 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("startdatetime")
        Dim UltraDataColumn6 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("enddatetime")
        Dim UltraDataColumn7 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("description")
        Dim UltraDataColumn8 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("emp_id")
        Dim UltraDataColumn9 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("emp_name")
        Dim UltraDataColumn10 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("email")
        Dim UltraDataColumn11 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cnt")
        Dim TimeInterval1 As Infragistics.Win.UltraWinSchedule.TimeInterval = New Infragistics.Win.UltraWinSchedule.TimeInterval
        Dim OptionSet1 As Infragistics.Win.UltraWinToolbars.OptionSet = New Infragistics.Win.UltraWinToolbars.OptionSet("DateButtons")
        Dim OptionSet2 As Infragistics.Win.UltraWinToolbars.OptionSet = New Infragistics.Win.UltraWinToolbars.OptionSet("ViewStyle")
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("tlbMainMenu")
        Dim ButtonTool19 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("menuMain_File_Exit")
        Dim PopupMenuTool2 As Infragistics.Win.UltraWinToolbars.PopupMenuTool = New Infragistics.Win.UltraWinToolbars.PopupMenuTool("menuView")
        Dim ButtonTool5 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuAppointmentSeach")
        Dim Appearance25 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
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
        Dim LabelTool1 As Infragistics.Win.UltraWinToolbars.LabelTool = New Infragistics.Win.UltraWinToolbars.LabelTool("¥Ø«e«È¤á¦WºÙ")
        Dim TextBoxTool5 As Infragistics.Win.UltraWinToolbars.TextBoxTool = New Infragistics.Win.UltraWinToolbars.TextBoxTool("mnuCustID")
        Dim TextBoxTool6 As Infragistics.Win.UltraWinToolbars.TextBoxTool = New Infragistics.Win.UltraWinToolbars.TextBoxTool("mnuCustName")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuAssignCust")
        Dim Appearance26 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim PopupMenuTool5 As Infragistics.Win.UltraWinToolbars.PopupMenuTool = New Infragistics.Win.UltraWinToolbars.PopupMenuTool("New")
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmAppointment))
        Dim ButtonTool7 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("AddAppointment")
        Dim ButtonTool8 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("AddNote")
        Dim ButtonTool9 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("AddOwner")
        Dim ButtonTool10 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("AddAppointment")
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim ButtonTool11 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("AddNote")
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim ButtonTool12 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("AddOwner")
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim ButtonTool13 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("Color")
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim ButtonTool14 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("Print")
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim StateButtonTool5 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("Day", "DateButtons")
        Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim StateButtonTool6 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("Week", "DateButtons")
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim StateButtonTool7 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("Month", "DateButtons")
        Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim ButtonTool15 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("Today")
        Dim StateButtonTool8 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("WorkWeek", "DateButtons")
        Dim Appearance10 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim PopupMenuTool6 As Infragistics.Win.UltraWinToolbars.PopupMenuTool = New Infragistics.Win.UltraWinToolbars.PopupMenuTool("menuView")
        Dim StateButtonTool9 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("menuMain_View_Standard", "ViewStyle")
        Dim StateButtonTool10 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("menuMain_View_Office2003", "ViewStyle")
        Dim StateButtonTool11 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("menuMain_View_VisualStudio2005", "ViewStyle")
        Dim PopupMenuTool7 As Infragistics.Win.UltraWinToolbars.PopupMenuTool = New Infragistics.Win.UltraWinToolbars.PopupMenuTool("Office2007")
        Dim StateButtonTool12 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("menuMain_View_Standard", "ViewStyle")
        Dim StateButtonTool13 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("menuMain_View_Office2003", "ViewStyle")
        Dim ButtonTool16 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("Owners")
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim ComboBoxTool2 As Infragistics.Win.UltraWinToolbars.ComboBoxTool = New Infragistics.Win.UltraWinToolbars.ComboBoxTool("FindOwner")
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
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
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim ButtonTool17 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("menuMain_File_Exit")
        Dim ButtonTool21 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuAppoint")
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim StateButtonTool24 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("mnuGrid", "DateButtons")
        Dim LabelTool2 As Infragistics.Win.UltraWinToolbars.LabelTool = New Infragistics.Win.UltraWinToolbars.LabelTool("¥Ø«e«È¤á¦WºÙ")
        Dim TextBoxTool2 As Infragistics.Win.UltraWinToolbars.TextBoxTool = New Infragistics.Win.UltraWinToolbars.TextBoxTool("mnuCustName")
        Dim ButtonTool4 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuAssignCust")
        Dim TextBoxTool3 As Infragistics.Win.UltraWinToolbars.TextBoxTool = New Infragistics.Win.UltraWinToolbars.TextBoxTool("mnuCustID")
        Dim ButtonTool6 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuAppointmentSeach")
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
        Me.ColumnHeader3 = New System.Windows.Forms.ColumnHeader
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.cbxDoctocContaining = New Infragistics.Win.UltraWinEditors.UltraComboEditor
        Me.lblPosType = New System.Windows.Forms.Label
        Me.cbxPosType = New Infragistics.Win.UltraWinEditors.UltraComboEditor
        Me.splitter2 = New System.Windows.Forms.Splitter
        Me.pnlMonthViewMulti = New System.Windows.Forms.Panel
        Me.ultraMonthViewMulti1 = New Infragistics.Win.UltraWinSchedule.UltraMonthViewMulti
        Me.printPreviewDialog1 = New System.Windows.Forms.PrintPreviewDialog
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
        Me.Panel1.SuspendLayout()
        CType(Me.cbxDoctocContaining, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.pnlRight.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlRight.Location = New System.Drawing.Point(348, 60)
        Me.pnlRight.Name = "pnlRight"
        Me.pnlRight.Size = New System.Drawing.Size(620, 606)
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
        Me.pnlGridList.Location = New System.Drawing.Point(136, 397)
        Me.pnlGridList.Name = "pnlGridList"
        Me.pnlGridList.Size = New System.Drawing.Size(424, 153)
        Me.pnlGridList.TabIndex = 6
        Me.pnlGridList.Visible = False
        '
        'ultraGrid1
        '
        Me.ultraGrid1.DataMember = Nothing
        Me.ultraGrid1.DataSource = Me.UltraDataSource1
        UltraGridColumn1.Header.VisiblePosition = 0
        UltraGridColumn1.Hidden = True
        UltraGridColumn2.Header.Caption = "Âå¥Í©m¦W"
        UltraGridColumn2.Header.VisiblePosition = 1
        UltraGridColumn3.Header.Caption = "¹q¤l¶l¥ó"
        UltraGridColumn3.Header.VisiblePosition = 2
        UltraGridColumn4.Header.Caption = "¹w¬ù¼Æ"
        UltraGridColumn4.Header.VisiblePosition = 3
        UltraGridColumn4.Width = 200
        UltraGridColumn5.Header.VisiblePosition = 4
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn1, UltraGridColumn2, UltraGridColumn3, UltraGridColumn4, UltraGridColumn5})
        UltraGridColumn6.Header.VisiblePosition = 0
        UltraGridColumn6.Hidden = True
        UltraGridColumn7.Header.Caption = "Âå¥Í©m¦W"
        UltraGridColumn7.Header.VisiblePosition = 1
        UltraGridColumn7.Hidden = True
        UltraGridColumn8.Header.Caption = "±¾¸¹³æ¸¹"
        UltraGridColumn8.Header.VisiblePosition = 3
        UltraGridColumn8.RowLayoutColumnInfo.OriginX = 0
        UltraGridColumn8.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn8.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn8.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn9.Header.Caption = "«È¤á©m¦W"
        UltraGridColumn9.Header.VisiblePosition = 2
        UltraGridColumn9.RowLayoutColumnInfo.OriginX = 2
        UltraGridColumn9.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn9.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn9.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn10.Header.Caption = "¶}©l®É¶¡"
        UltraGridColumn10.Header.VisiblePosition = 5
        UltraGridColumn10.RowLayoutColumnInfo.OriginX = 4
        UltraGridColumn10.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn10.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn10.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn11.Header.Caption = "µ²§ô®É¶¡"
        UltraGridColumn11.Header.VisiblePosition = 6
        UltraGridColumn11.RowLayoutColumnInfo.OriginX = 6
        UltraGridColumn11.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn11.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn11.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn12.Header.Caption = "»¡©ú"
        UltraGridColumn12.Header.VisiblePosition = 4
        UltraGridColumn12.RowLayoutColumnInfo.OriginX = 8
        UltraGridColumn12.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn12.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn12.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn12.Width = 200
        UltraGridBand2.Columns.AddRange(New Object() {UltraGridColumn6, UltraGridColumn7, UltraGridColumn8, UltraGridColumn9, UltraGridColumn10, UltraGridColumn11, UltraGridColumn12})
        UltraGridBand2.RowLayoutStyle = Infragistics.Win.UltraWinGrid.RowLayoutStyle.ColumnLayout
        Me.ultraGrid1.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Me.ultraGrid1.DisplayLayout.BandsSerializer.Add(UltraGridBand2)
        Me.ultraGrid1.DisplayLayout.Override.AllowAddNew = Infragistics.Win.UltraWinGrid.AllowAddNew.No
        Me.ultraGrid1.DisplayLayout.Override.AllowDelete = Infragistics.Win.DefaultableBoolean.[False]
        Me.ultraGrid1.DisplayLayout.Override.AllowGroupBy = Infragistics.Win.DefaultableBoolean.[True]
        Me.ultraGrid1.DisplayLayout.Override.AllowUpdate = Infragistics.Win.DefaultableBoolean.[False]
        Me.ultraGrid1.DisplayLayout.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        Me.ultraGrid1.DisplayLayout.Override.HeaderClickAction = Infragistics.Win.UltraWinGrid.HeaderClickAction.SortMulti
        Me.ultraGrid1.DisplayLayout.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[False]
        Me.ultraGrid1.DisplayLayout.Override.SelectTypeCell = Infragistics.Win.UltraWinGrid.SelectType.None
        Me.ultraGrid1.DisplayLayout.Override.SelectTypeCol = Infragistics.Win.UltraWinGrid.SelectType.None
        Me.ultraGrid1.DisplayLayout.Override.SelectTypeGroupByRow = Infragistics.Win.UltraWinGrid.SelectType.None
        Me.ultraGrid1.DisplayLayout.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.Extended
        Me.ultraGrid1.DisplayLayout.ScrollStyle = Infragistics.Win.UltraWinGrid.ScrollStyle.Immediate
        Me.ultraGrid1.DisplayLayout.TabNavigation = Infragistics.Win.UltraWinGrid.TabNavigation.NextControlOnLastCell
        Me.ultraGrid1.DisplayLayout.ViewStyleBand = Infragistics.Win.UltraWinGrid.ViewStyleBand.OutlookGroupBy
        Me.ultraGrid1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ultraGrid1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!)
        Me.ultraGrid1.Location = New System.Drawing.Point(0, 31)
        Me.ultraGrid1.Name = "ultraGrid1"
        Me.ultraGrid1.Size = New System.Drawing.Size(424, 122)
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
        Me.Panel2.Size = New System.Drawing.Size(424, 31)
        Me.Panel2.TabIndex = 6
        '
        'lblDateRangeValue
        '
        Me.lblDateRangeValue.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblDateRangeValue.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDateRangeValue.Location = New System.Drawing.Point(139, 0)
        Me.lblDateRangeValue.Name = "lblDateRangeValue"
        Me.lblDateRangeValue.Size = New System.Drawing.Size(285, 31)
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
        Me.lblDateRange.Text = "¿ï¨ú®É¶¡½d³ò:"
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
        '
        'ultraCalendarLook1
        '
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
        'contextMenu1
        '
        Me.contextMenu1.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.mnuEditOwner})
        '
        'mnuEditOwner
        '
        Me.mnuEditOwner.Index = 0
        Me.mnuEditOwner.Text = "Edit Owner"
        '
        'splitter1
        '
        Me.splitter1.BackColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(235, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.splitter1.Location = New System.Drawing.Point(344, 60)
        Me.splitter1.Name = "splitter1"
        Me.splitter1.Size = New System.Drawing.Size(4, 606)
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
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Top.Size = New System.Drawing.Size(968, 60)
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
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool19, PopupMenuTool2, ButtonTool5})
        Appearance25.FontData.SizeInPoints = 12.0!
        UltraToolbar1.Settings.Appearance = Appearance25
        UltraToolbar1.Text = "tlbMainMenu"
        UltraToolbar2.DockedColumn = 0
        UltraToolbar2.DockedRow = 1
        ButtonTool20.InstanceProps.IsFirstInGroup = True
        ButtonTool3.InstanceProps.IsFirstInGroup = True
        StateButtonTool1.Checked = True
        StateButtonTool1.InstanceProps.IsFirstInGroup = True
        UltraToolbar2.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool20, ButtonTool2, ButtonTool3, StateButtonTool1, StateButtonTool2, StateButtonTool3, StateButtonTool4, StateButtonTool23, StateButtonTool22, LabelTool1, TextBoxTool5, TextBoxTool6, ButtonTool1})
        Appearance26.FontData.SizeInPoints = 9.0!
        UltraToolbar2.Settings.Appearance = Appearance26
        UltraToolbar2.Text = "tlbMainToolbar"
        Me.ultraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1, UltraToolbar2})
        Appearance1.Image = CType(resources.GetObject("Appearance1.Image"), Object)
        PopupMenuTool5.SharedPropsInternal.AppearancesSmall.Appearance = Appearance1
        PopupMenuTool5.SharedPropsInternal.Caption = "&New"
        PopupMenuTool5.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        PopupMenuTool5.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool7, ButtonTool8, ButtonTool9})
        Appearance2.Image = CType(resources.GetObject("Appearance2.Image"), Object)
        ButtonTool10.SharedPropsInternal.AppearancesSmall.Appearance = Appearance2
        ButtonTool10.SharedPropsInternal.Caption = "&Appointment"
        ButtonTool10.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool10.SharedPropsInternal.ToolTipText = "Add a new Appointment"
        Appearance3.Image = CType(resources.GetObject("Appearance3.Image"), Object)
        ButtonTool11.SharedPropsInternal.AppearancesSmall.Appearance = Appearance3
        ButtonTool11.SharedPropsInternal.Caption = "&Note"
        ButtonTool11.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool11.SharedPropsInternal.ToolTipText = "Add a new Note"
        Appearance4.Image = CType(resources.GetObject("Appearance4.Image"), Object)
        ButtonTool12.SharedPropsInternal.AppearancesSmall.Appearance = Appearance4
        ButtonTool12.SharedPropsInternal.Caption = "&Owner"
        ButtonTool12.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool12.SharedPropsInternal.ToolTipText = "Add a new Owner"
        Appearance5.Image = CType(resources.GetObject("Appearance5.Image"), Object)
        ButtonTool13.SharedPropsInternal.AppearancesSmall.Appearance = Appearance5
        ButtonTool13.SharedPropsInternal.Caption = "Color"
        ButtonTool13.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageOnlyOnToolbars
        ButtonTool13.SharedPropsInternal.ToolTipText = "Calendar Coloring"
        Appearance6.Image = Global.Clinic.My.Resources.Resources.Appointment
        ButtonTool14.SharedPropsInternal.AppearancesSmall.Appearance = Appearance6
        ButtonTool14.SharedPropsInternal.Caption = "¦C¦L"
        StateButtonTool5.Checked = True
        StateButtonTool5.OptionSetKey = "DateButtons"
        Appearance7.Image = CType(resources.GetObject("Appearance7.Image"), Object)
        StateButtonTool5.SharedPropsInternal.AppearancesSmall.Appearance = Appearance7
        StateButtonTool5.SharedPropsInternal.Caption = "¤é"
        StateButtonTool5.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        StateButtonTool6.OptionSetKey = "DateButtons"
        Appearance8.Image = CType(resources.GetObject("Appearance8.Image"), Object)
        StateButtonTool6.SharedPropsInternal.AppearancesSmall.Appearance = Appearance8
        StateButtonTool6.SharedPropsInternal.Caption = "¶g"
        StateButtonTool6.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        StateButtonTool7.OptionSetKey = "DateButtons"
        Appearance9.Image = CType(resources.GetObject("Appearance9.Image"), Object)
        StateButtonTool7.SharedPropsInternal.AppearancesSmall.Appearance = Appearance9
        StateButtonTool7.SharedPropsInternal.Caption = "¤ë"
        StateButtonTool7.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool15.SharedPropsInternal.Caption = "¤µ¤é"
        ButtonTool15.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.TextOnlyAlways
        StateButtonTool8.OptionSetKey = "DateButtons"
        Appearance10.Image = CType(resources.GetObject("Appearance10.Image"), Object)
        StateButtonTool8.SharedPropsInternal.AppearancesSmall.Appearance = Appearance10
        StateButtonTool8.SharedPropsInternal.Caption = "¤u§@¤é"
        StateButtonTool8.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        PopupMenuTool6.SharedPropsInternal.Caption = "ÀËµø"
        StateButtonTool9.MenuDisplayStyle = Infragistics.Win.UltraWinToolbars.StateButtonMenuDisplayStyle.DisplayCheckmark
        StateButtonTool10.MenuDisplayStyle = Infragistics.Win.UltraWinToolbars.StateButtonMenuDisplayStyle.DisplayCheckmark
        StateButtonTool11.MenuDisplayStyle = Infragistics.Win.UltraWinToolbars.StateButtonMenuDisplayStyle.DisplayCheckmark
        PopupMenuTool6.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {StateButtonTool9, StateButtonTool10, StateButtonTool11, PopupMenuTool7})
        StateButtonTool12.MenuDisplayStyle = Infragistics.Win.UltraWinToolbars.StateButtonMenuDisplayStyle.DisplayCheckmark
        StateButtonTool12.OptionSetKey = "ViewStyle"
        StateButtonTool12.SharedPropsInternal.Caption = "Standard"
        StateButtonTool13.MenuDisplayStyle = Infragistics.Win.UltraWinToolbars.StateButtonMenuDisplayStyle.DisplayCheckmark
        StateButtonTool13.OptionSetKey = "ViewStyle"
        StateButtonTool13.SharedPropsInternal.Caption = "Office2003"
        Appearance11.Image = CType(resources.GetObject("Appearance11.Image"), Object)
        ButtonTool16.SharedPropsInternal.AppearancesSmall.Appearance = Appearance11
        ButtonTool16.SharedPropsInternal.Caption = "Edit Owners..."
        ButtonTool16.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ComboBoxTool2.DropDownStyle = Infragistics.Win.DropDownStyle.DropDown
        Appearance12.Image = CType(resources.GetObject("Appearance12.Image"), Object)
        ComboBoxTool2.SharedPropsInternal.AppearancesSmall.Appearance = Appearance12
        ComboBoxTool2.SharedPropsInternal.Caption = "Find an Owner"
        ComboBoxTool2.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ComboBoxTool2.SharedPropsInternal.Width = 150
        ComboBoxTool2.Text = "(Find an Owner)"
        ValueList1.PreferredDropDownSize = New System.Drawing.Size(0, 0)
        ComboBoxTool2.ValueList = ValueList1
        PopupMenuTool8.SharedPropsInternal.Caption = "Office2007"
        StateButtonTool14.Checked = True
        StateButtonTool14.MenuDisplayStyle = Infragistics.Win.UltraWinToolbars.StateButtonMenuDisplayStyle.DisplayCheckmark
        StateButtonTool15.MenuDisplayStyle = Infragistics.Win.UltraWinToolbars.StateButtonMenuDisplayStyle.DisplayCheckmark
        StateButtonTool16.MenuDisplayStyle = Infragistics.Win.UltraWinToolbars.StateButtonMenuDisplayStyle.DisplayCheckmark
        PopupMenuTool8.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {StateButtonTool14, StateButtonTool15, StateButtonTool16})
        StateButtonTool17.MenuDisplayStyle = Infragistics.Win.UltraWinToolbars.StateButtonMenuDisplayStyle.DisplayCheckmark
        StateButtonTool17.OptionSetKey = "ViewStyle"
        StateButtonTool17.SharedPropsInternal.Caption = "VisualStudio2005"
        StateButtonTool18.Checked = True
        StateButtonTool18.MenuDisplayStyle = Infragistics.Win.UltraWinToolbars.StateButtonMenuDisplayStyle.DisplayCheckmark
        StateButtonTool18.OptionSetKey = "ViewStyle"
        StateButtonTool18.SharedPropsInternal.Caption = "Blue"
        StateButtonTool19.MenuDisplayStyle = Infragistics.Win.UltraWinToolbars.StateButtonMenuDisplayStyle.DisplayCheckmark
        StateButtonTool19.OptionSetKey = "ViewStyle"
        StateButtonTool19.SharedPropsInternal.Caption = "Black"
        StateButtonTool20.MenuDisplayStyle = Infragistics.Win.UltraWinToolbars.StateButtonMenuDisplayStyle.DisplayCheckmark
        StateButtonTool20.OptionSetKey = "ViewStyle"
        StateButtonTool20.SharedPropsInternal.Caption = "Silver"
        StateButtonTool21.OptionSetKey = "DateButtons"
        Appearance13.Image = CType(resources.GetObject("Appearance13.Image"), Object)
        StateButtonTool21.SharedPropsInternal.AppearancesSmall.Appearance = Appearance13
        StateButtonTool21.SharedPropsInternal.Caption = "®É¶¡¶b"
        StateButtonTool21.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool17.SharedPropsInternal.Caption = "Â÷¶}"
        ButtonTool17.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.TextOnlyAlways
        Appearance14.Image = Global.Clinic.My.Resources.Resources.Appointment
        ButtonTool21.SharedPropsInternal.AppearancesSmall.Appearance = Appearance14
        ButtonTool21.SharedPropsInternal.Caption = "·s¼W±Æµ{"
        ButtonTool21.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.TextOnlyAlways
        StateButtonTool24.OptionSetKey = "DateButtons"
        StateButtonTool24.SharedPropsInternal.Caption = "¦Cªí"
        StateButtonTool24.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.TextOnlyAlways
        LabelTool2.SharedPropsInternal.Caption = "¥Ø«e«È¤á¦WºÙ"
        TextBoxTool2.Locked = True
        ButtonTool4.SharedPropsInternal.Caption = "«ü©w¥Ø«e«È¤á"
        ButtonTool4.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.TextOnlyAlways
        TextBoxTool3.Locked = True
        TextBoxTool3.SharedPropsInternal.Caption = "mnuCustID"
        ButtonTool6.SharedPropsInternal.Caption = "¨ì¹w¬ù¬d¸ß"
        ButtonTool6.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.TextOnlyAlways
        Me.ultraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {PopupMenuTool5, ButtonTool10, ButtonTool11, ButtonTool12, ButtonTool13, ButtonTool14, StateButtonTool5, StateButtonTool6, StateButtonTool7, ButtonTool15, StateButtonTool8, PopupMenuTool6, StateButtonTool12, StateButtonTool13, ButtonTool16, ComboBoxTool2, PopupMenuTool8, StateButtonTool17, StateButtonTool18, StateButtonTool19, StateButtonTool20, StateButtonTool21, ButtonTool17, ButtonTool21, StateButtonTool24, LabelTool2, TextBoxTool2, ButtonTool4, TextBoxTool3, ButtonTool6})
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
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Left.Location = New System.Drawing.Point(0, 60)
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Left.Name = "_frmAppointmentGrouping_Toolbars_Dock_Area_Left"
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Left.Size = New System.Drawing.Size(0, 606)
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Left.ToolbarsManager = Me.ultraToolbarsManager1
        '
        '_frmAppointmentGrouping_Toolbars_Dock_Area_Right
        '
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Right.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Right.Location = New System.Drawing.Point(968, 60)
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Right.Name = "_frmAppointmentGrouping_Toolbars_Dock_Area_Right"
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Right.Size = New System.Drawing.Size(0, 606)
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
        Me.pnlLeft.Location = New System.Drawing.Point(0, 60)
        Me.pnlLeft.Name = "pnlLeft"
        Me.pnlLeft.Size = New System.Drawing.Size(344, 606)
        Me.pnlLeft.TabIndex = 7
        '
        'pnlPropertyGrid
        '
        Me.pnlPropertyGrid.Controls.Add(Me.pnlDoctorsList)
        Me.pnlPropertyGrid.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlPropertyGrid.Location = New System.Drawing.Point(0, 152)
        Me.pnlPropertyGrid.Name = "pnlPropertyGrid"
        Me.pnlPropertyGrid.Size = New System.Drawing.Size(342, 452)
        Me.pnlPropertyGrid.TabIndex = 3
        '
        'pnlDoctorsList
        '
        '
        'pnlDoctorsList.ClientArea
        '
        Me.pnlDoctorsList.ClientArea.Controls.Add(Me.lvDoctors)
        Me.pnlDoctorsList.ClientArea.Controls.Add(Me.Panel1)
        Me.pnlDoctorsList.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlDoctorsList.Location = New System.Drawing.Point(0, 0)
        Me.pnlDoctorsList.Name = "pnlDoctorsList"
        Me.pnlDoctorsList.Size = New System.Drawing.Size(342, 452)
        Me.pnlDoctorsList.TabIndex = 0
        '
        'lvDoctors
        '
        Me.lvDoctors.CheckBoxes = True
        Me.lvDoctors.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.ColumnHeader1, Me.colEmpID, Me.ColumnHeader2, Me.ColumnHeader3})
        Me.lvDoctors.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lvDoctors.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lvDoctors.FullRowSelect = True
        Me.lvDoctors.Location = New System.Drawing.Point(0, 25)
        Me.lvDoctors.Name = "lvDoctors"
        Me.lvDoctors.Size = New System.Drawing.Size(342, 427)
        Me.lvDoctors.TabIndex = 1
        Me.lvDoctors.UseCompatibleStateImageBehavior = False
        Me.lvDoctors.View = System.Windows.Forms.View.Details
        '
        'ColumnHeader1
        '
        Me.ColumnHeader1.Text = "Åã¥Ü"
        Me.ColumnHeader1.Width = 57
        '
        'colEmpID
        '
        Me.colEmpID.Text = "emp_id"
        Me.colEmpID.Width = 0
        '
        'ColumnHeader2
        '
        Me.ColumnHeader2.Text = "Âå¥Í©m¦W"
        Me.ColumnHeader2.Width = 112
        '
        'ColumnHeader3
        '
        Me.ColumnHeader3.Text = "¹q¤l¶l¥ó"
        Me.ColumnHeader3.Width = 150
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.cbxDoctocContaining)
        Me.Panel1.Controls.Add(Me.lblPosType)
        Me.Panel1.Controls.Add(Me.cbxPosType)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(342, 25)
        Me.Panel1.TabIndex = 0
        '
        'cbxDoctocContaining
        '
        Me.cbxDoctocContaining.Dock = System.Windows.Forms.DockStyle.Left
        Me.cbxDoctocContaining.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cbxDoctocContaining.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cbxDoctocContaining.Location = New System.Drawing.Point(208, 0)
        Me.cbxDoctocContaining.Name = "cbxDoctocContaining"
        Me.cbxDoctocContaining.Size = New System.Drawing.Size(55, 23)
        Me.cbxDoctocContaining.TabIndex = 2
        '
        'lblPosType
        '
        Me.lblPosType.Dock = System.Windows.Forms.DockStyle.Left
        Me.lblPosType.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPosType.Location = New System.Drawing.Point(84, 0)
        Me.lblPosType.Name = "lblPosType"
        Me.lblPosType.Size = New System.Drawing.Size(124, 25)
        Me.lblPosType.TabIndex = 0
        Me.lblPosType.Text = "µe­±¥i®e¯ÇÂå¥Í¼Æ:"
        Me.lblPosType.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'cbxPosType
        '
        Me.cbxPosType.Dock = System.Windows.Forms.DockStyle.Left
        Me.cbxPosType.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cbxPosType.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cbxPosType.Location = New System.Drawing.Point(0, 0)
        Me.cbxPosType.Name = "cbxPosType"
        Me.cbxPosType.Size = New System.Drawing.Size(84, 23)
        Me.cbxPosType.TabIndex = 3
        '
        'splitter2
        '
        Me.splitter2.Dock = System.Windows.Forms.DockStyle.Top
        Me.splitter2.Location = New System.Drawing.Point(0, 144)
        Me.splitter2.Name = "splitter2"
        Me.splitter2.Size = New System.Drawing.Size(342, 8)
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
        Me.pnlMonthViewMulti.Size = New System.Drawing.Size(342, 144)
        Me.pnlMonthViewMulti.TabIndex = 0
        '
        'ultraMonthViewMulti1
        '
        Me.ultraMonthViewMulti1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ultraMonthViewMulti1.BackColor = System.Drawing.SystemColors.Window
        Me.ultraMonthViewMulti1.CalendarInfo = Me.ultraCalendarInfo1
        Me.ultraMonthViewMulti1.CalendarLook = Me.ultraCalendarLook1
        Me.ultraMonthViewMulti1.Location = New System.Drawing.Point(16, 8)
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
        'frmAppointment
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.CancelButton = Me.btnClose
        Me.ClientSize = New System.Drawing.Size(968, 666)
        Me.Controls.Add(Me.pnlRight)
        Me.Controls.Add(Me.splitter1)
        Me.Controls.Add(Me.pnlLeft)
        Me.Controls.Add(Me._frmAppointmentGrouping_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._frmAppointmentGrouping_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._frmAppointmentGrouping_Toolbars_Dock_Area_Top)
        Me.Controls.Add(Me._frmAppointmentGrouping_Toolbars_Dock_Area_Bottom)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!)
        Me.Name = "frmAppointment"
        Me.ShowIcon = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "¹w¬ù/±Æµ{"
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
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.cbxDoctocContaining, System.ComponentModel.ISupportInitialize).EndInit()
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
                Tool_AddNew()
            Case "mnuAssignCust"
                Tool_AssignCustomer()
            Case "mnuAppointmentSeach"
                My.Forms.MainMenu.GoToNextForm = "frmAppointmentSearch"
                My.Forms.FrmSignInList.Show(My.Forms.main)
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
            Dim strEmpID As String
            For Each item In ultraGrid1.Rows
                strEmpID = item.Cells("emp_id").Text
                Dim qry = AppointmentLst.Where(Function(p) p.emp_id = strEmpID AndAlso p.StartDateTime >= sRange(0).StartDate AndAlso p.EndDateTime < sRange(0).EndDate.AddDays(1)).ToList
                UltraDataSource1.Rows(item.Index).SetCellValue("cnt", qry.Count)
                UltraDataSource1.Rows(item.Index).GetChildRows("appointment").SetCount(qry.Count)
                For i As Integer = 0 To qry.Count - 1
                    UltraDataSource1.Rows(item.Index).GetChildRows(0)(i).SetCellValue("cust_name", qry(i).cust_name)
                    UltraDataSource1.Rows(item.Index).GetChildRows(0)(i).SetCellValue("subject", qry(i).reg_id)
                    UltraDataSource1.Rows(item.Index).GetChildRows(0)(i).SetCellValue("StartDateTime", qry(i).StartDateTime)
                    UltraDataSource1.Rows(item.Index).GetChildRows(0)(i).SetCellValue("EndDateTime", qry(i).EndDateTime)
                    UltraDataSource1.Rows(item.Index).GetChildRows(0)(i).SetCellValue("Description", qry(i).Description)
                Next
            Next
        End If
    End Sub

    Sub Tool_AddNew()
        '·s¼W¹w¬ù±Æµ{
        Dim appEditor As FrmAppointmentEditor = OpenAppointmentEditor(Factory.FormMode.Create)
        If appEditor IsNot Nothing Then
            If appEditor.ShowDialog = Windows.Forms.DialogResult.OK Then

            Else
                ultraCalendarInfo1.Appointments.Remove(appEditor.appointmentObj)
            End If
        End If
    End Sub

    Sub Tool_AssignCustomer()
        Using frmSelect As New frmSelectCustomer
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
    ''' ²£¥Í±Æµ{¬ù
    ''' </summary>
    ''' <remarks></remarks>
    Function OpenAppointmentEditor(ByVal formMode As BeautyBase.Factory.FormMode, Optional ByVal existingAppointment As Appointment = Nothing) As FrmAppointmentEditor
        Dim assignedDoctor As Owner = Nothing
        Dim appointmentObj As Appointment = Nothing

        '¨ú±oAppointmentª«¥ó
        Select Case formMode
            Case Factory.FormMode.Create
                '¨ú±o«ü©wÂå¥Í
                If String.IsNullOrEmpty(currentSelectedDoctor) Then
                    Dim frmEmp As New frmSelectEmp
                    frmEmp.specifiedPosition = 1 '«ü©wÂå¥Í¸s
                    If frmEmp.ShowDialog = Windows.Forms.DialogResult.OK Then
                        Dim empObj As empp010 = frmEmp.returnEMP
                        currentSelectedDoctor = empObj.emp_id
                    Else
                        ultraCalendarInfo1.Appointments.Remove(appointmentObj)
                        MessageBox.Show("½Ð¥ý¿ï¾Ü«ü©wÂå¥Í", "·s¼W¹w¬ù±Æµ{´£¥Ü", MessageBoxButtons.OK)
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

                '«ü©w®É¶¡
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
            Case Factory.FormMode.Edit
                appointmentObj = existingAppointment
                assignedDoctor = existingAppointment.Owner
        End Select


        '¨ú±o«È¤á
        If String.IsNullOrEmpty(CType(ultraToolbarsManager1.Tools("mnuCustID"), TextBoxTool).Text & "") Then
            Using frmSelect As New frmSelectCustomer
                If frmSelect.ShowDialog = Windows.Forms.DialogResult.OK Then
                    Dim cst As customer = frmSelect.returnCustomer
                    CType(ultraToolbarsManager1.Tools("mnuCustID"), TextBoxTool).Text = cst.cust_id
                    CType(ultraToolbarsManager1.Tools("mnuCustID"), TextBoxTool).Tag = cst
                    CType(ultraToolbarsManager1.Tools("mnuCustName"), TextBoxTool).Text = cst.cust_name
                    appointmentObj.Subject = cst.cust_name
                Else
                    CType(ultraToolbarsManager1.Tools("mnuCustID"), TextBoxTool).Text = String.Empty
                    CType(ultraToolbarsManager1.Tools("mnuCustID"), TextBoxTool).Tag = Nothing
                    CType(ultraToolbarsManager1.Tools("mnuCustName"), TextBoxTool).Text = String.Empty
                    MessageBox.Show("¦b«ü©w¹w¬ù±Æµ{«e, ½Ð¥ý«ü©w¹w«È¤á", "·s¼W¹w¬ù±Æµ{´£¥Ü", MessageBoxButtons.OK)
                    ultraCalendarInfo1.Appointments.Remove(appointmentObj)
                    Return Nothing
                End If
            End Using
        Else
            If String.IsNullOrEmpty(appointmentObj.Subject) Then
                appointmentObj.Subject = CType(ultraToolbarsManager1.Tools("mnuCustName"), TextBoxTool).Text
            End If
        End If

        Dim AppEditor As New FrmAppointmentEditor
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

        lookupObj.Add(New LookupString() With {.descr = "1¤H", .code = 1})
        lookupObj.Add(New LookupString() With {.descr = "2¤H", .code = 2})
        lookupObj.Add(New LookupString() With {.descr = "3¤H", .code = 3})
        lookupObj.Add(New LookupString() With {.descr = "4¤H", .code = 4})
        lookupObj.Add(New LookupString() With {.descr = "5¤H", .code = 5})

        cbxDoctocContaining.DataSource = lookupObj
        cbxDoctocContaining.DisplayMember = "descr"
        cbxDoctocContaining.ValueMember = "code"
        cbxDoctocContaining.Value = 3


        LoadBindingData()
        LoadDoctorList()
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
            
            '	Set some control properties to highlight the Appointment Grouping features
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
            appObj = ultraCalendarInfo1.Appointments.Add(app.StartDateTime, app.EndDateTime, app.cust_name)
            appObj.Location = app.reg_id & ""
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
            Dim pkey As Guid = e.Appointment.DataKey
            Dim lst = AppointmentLst.Where(Function(p) p.pkey = pkey).FirstOrDefault
            If lst IsNot Nothing Then
                CType(ultraToolbarsManager1.Tools("mnuCustID"), TextBoxTool).Text = lst.cust_id
                CType(ultraToolbarsManager1.Tools("mnuCustName"), TextBoxTool).Text = lst.cust_name
                Dim cst As customer = CustFactory.instance.GetCustomer(lst.cust_id)
                CType(ultraToolbarsManager1.Tools("mnuCustID"), TextBoxTool).Tag = cst
            End If

            frmEditor = OpenAppointmentEditor(Factory.FormMode.Edit, e.Appointment)
        Else
            frmEditor = OpenAppointmentEditor(Factory.FormMode.Create)
        End If
        If frmEditor IsNot Nothing AndAlso frmEditor.ShowDialog() = Windows.Forms.DialogResult.OK Then
            If frmEditor.currentFormMode = Factory.FormMode.Delete Then
                Dim strMsg As String = ""
                strMsg = vbCrLf & "±¾¸¹³æ: " & frmEditor.appointmentObj.Location
                strMsg &= vbCrLf & "«È¤á©m¦W: " & frmEditor.appointmentObj.Subject
                strMsg &= vbCrLf & "¶}©l®É¶¡: " & frmEditor.appointmentObj.StartDateTime
                strMsg &= vbCrLf & "µ²§ô®É¶¡: " & frmEditor.appointmentObj.EndDateTime

                If MessageBox.Show("§A½T©w­n§R°£¦¹¶µ¹w¬ù±Æµ{¶Ü?" & vbCrLf & vbCrLf & strMsg, "¹w¬ù±Æµ{§R°£Äµ§i", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.OK Then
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
                Dim frm As FrmAppointmentEditor = OpenAppointmentEditor(Factory.FormMode.Edit, app)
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
            '¦pªGÅÜ§óªº¤é´Á»P­ì¥»¤£¤@,´N­«·s¨ú±o±¾¸¹³æ
            If origApp.StartDateTime.Value.ToString("yyyy/MM/dd") <> app.StartDateTime.ToString("yyyy/MM/dd") Then
                app.Location = Factory.GetNextNum("REG", app.StartDateTime)
            End If
            .reg_id = app.Location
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
        e.Cancel = True
        If MessageBox.Show("§A½T©w­n§R°£³o­Ó±Æµ{?", "§R°£±Æµ{Äµ§i", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.OK Then
            ScheduleFactory.DeleteAppoint(e.Appointments(0).DataKey)
            AppointmentLst.Remove(AppointmentLst.Where(Function(p) p.pkey = e.Appointments(0).DataKey).FirstOrDefault)
            ultraCalendarInfo1.Appointments.Remove(e.Appointments(0))

        End If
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

    Private Sub cbxPosType_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxPosType.ValueChanged
        lblPosType.Text = String.Format("µe­±¥i®e¯Ç{0}¼Æ:", cbxPosType.Text)
        DoctorLst = ScheduleFactory.GetDoctors(cbxPosType.Value)
        LoadDoctorList()
        SetDoctorsBindings()
        SetAppointmentBindings()
        UpdateGridTable()
    End Sub

    ''' <summary>
    ''' «ü©w¥Ø«e«È¤á
    ''' </summary>
    ''' <param name="cst"></param>
    ''' <remarks></remarks>
    Public Sub SetCurrentCustomer(ByVal cst As customer)
        CType(ultraToolbarsManager1.Tools("mnuCustID"), TextBoxTool).Text = cst.cust_id
        CType(ultraToolbarsManager1.Tools("mnuCustID"), TextBoxTool).Tag = cst
        CType(ultraToolbarsManager1.Tools("mnuCustName"), TextBoxTool).Text = cst.cust_name
    End Sub
End Class

#Region " UltraDayViewAppointmentGroupingProperties Class"

' Wrapper class that contains only the properties that were
' added to the UltraDayView control to support the NAS 2004
' Volume 2 'Appointment Grouping' feature.
Public Class UltraDayViewAppointmentGroupingProperties
    Private ultraDayView As UltraDayView = Nothing

    '	Appointment Grouping properties

    ' Creates a new instance of the <see cref="UltraDayViewAppointmentGroupingProperties"/> class.
    ' <param name="ultraDayView">The UltraDayView control with which Me instance is associated.</param>
    Public Sub New(ByVal ultraDayView As UltraDayView)
        Me.ultraDayView = ultraDayView
    End Sub

#Region " Properties"

#Region " ActiveOwner"
    <TypeConverter(GetType(ExpandableObjectConverter)), _
    Description("Gets/sets the owner that has the current focus. This, along with the associated CalendarInfo's 'ActiveDay' property, will determine the active column."), _
    Category("AppointmentGrouping")> _
    Public Property ActiveOwner() As Owner
        Get
            Return Me.ultraDayView.ActiveOwner
        End Get
        Set(ByVal Value As Owner)
            Me.ultraDayView.ActiveOwner = Value
        End Set
    End Property

#End Region   'ActiveOwner

#Region " AllowColumnResizing"
    <Description("Gets/sets whether columns that separate owners/days can be resized via the user interface."), _
    Category("AppointmentGrouping")> _
    Public Property AllowColumnResizing() As DefaultableBoolean
        Get
            Return Me.ultraDayView.AllowColumnResizing
        End Get
        Set(ByVal Value As DefaultableBoolean)
            Me.ultraDayView.AllowColumnResizing = Value
        End Set
    End Property
#End Region   'AllowColumnResizing

#Region " AllowColumnResizingResolved"
    <Description("Returns true if columns can be resized via the user interface. If AllowColumnResizing is set to Default, Me property will return false if GroupingStyle is set to 'NoGrouping'."), _
    Category("AppointmentGrouping")> _
    Public ReadOnly Property AllowColumnResizingResolved() As Boolean
        Get
            Return Me.ultraDayView.AllowColumnResizingResolved
        End Get
    End Property
#End Region   'AllowColumnResizing

#Region " ColumnScrolling"
    <Description("Gets/sets the type of user interface that is presented to the end user to scroll columns and groups into view."), _
    Category("AppointmentGrouping")> _
    Public Property ColumnScrolling() As DayViewColumnScrolling
        Get
            Return Me.ultraDayView.ColumnScrolling
        End Get
        Set(ByVal Value As DayViewColumnScrolling)
            Me.ultraDayView.ColumnScrolling = Value
        End Set
    End Property
#End Region   'ColumnScrolling

#Region " GroupingStyle"
    <Description("Gets/sets whether days are grouped within owners, owners are grouped within days, or appointments for all owners are mixed together."), _
    Category("AppointmentGrouping")> _
    Public Property GroupingStyle() As DayViewGroupingStyle
        Get
            Return Me.ultraDayView.GroupingStyle
        End Get
        Set(ByVal Value As DayViewGroupingStyle)
            Me.ultraDayView.GroupingStyle = Value
        End Set
    End Property
#End Region   'GroupingStyle

#Region " InViewColumns"
    <Description("Returns a collection of the columns that are currently being displayed by the control."), _
    TypeConverter(GetType(ExpandableObjectConverter)), _
    Category("AppointmentGrouping")> _
    Public ReadOnly Property InViewColumns() As InViewColumnsCollection
        Get
            Return Me.ultraDayView.InViewColumns
        End Get
    End Property
#End Region   'InViewColumns

#Region " InViewColumnCount"
    <Description("Returns the number of columns that are currently in view"), _
    Category("AppointmentGrouping")> _
    Public ReadOnly Property InViewColumnCount() As Integer
        Get
            Return Me.ultraDayView.InViewColumnCount
        End Get
    End Property
#End Region   'InViewColumnCount

#Region " InViewGroupCount"
    <Description("Returns the number of groups that are currently in view"), _
    Category("AppointmentGrouping")> _
    Public ReadOnly Property InViewGroupCount() As Integer
        Get
            Return Me.ultraDayView.InViewGroupCount
        End Get
    End Property
#End Region   'InViewGroupCount

#Region " LogicalColumnCount"
    <Description("Returns the number of logical columns, which is equal to the number of visible owners (or 1 if the GroupingStyle property is set to ‘NoGrouping?, multiplied by the number of selected days."), _
    Category("AppointmentGrouping")> _
    Public ReadOnly Property LogicalColumnCount() As Integer
        Get
            Return Me.ultraDayView.LogicalColumnCount
        End Get
    End Property
#End Region   'LogicalColumnCount

#Region " MaximumVisibleDays"
    <Description("Returns or sets the maximum number of visible days. If set to 0, a maximum of 14 days will be displayed when GroupingStyle is set to 'NoGrouping' (to preserve legacy behavior). Otherwise, no limit is imposed when Me property is set to 0."), _
    Category("AppointmentGrouping")> _
    Public Property MaximumVisibleDays() As Integer
        Get
            Return Me.ultraDayView.MaximumVisibleDays
        End Get
        Set(ByVal Value As Integer)
            Me.ultraDayView.MaximumVisibleDays = Value
        End Set
    End Property
#End Region   'MaximumVisibleDays

#Region " MaximumVisibleDaysResolved"
    <Description("Returns the resolved value of the MaximumVisibleDays property."), _
    Category("AppointmentGrouping")> _
    Public ReadOnly Property MaximumVisibleDaysResolved() As Integer
        Get
            Return Me.ultraDayView.MaximumVisibleDaysResolved
        End Get
    End Property
#End Region   'MaximumVisibleDaysResolved

#Region " MinimumColumnWidth"
    <Description("Gets/sets the minimumn width (in pixels) of a column."), _
    Category("AppointmentGrouping")> _
    Public Property MinimumColumnWidth() As Integer
        Get
            Return Me.ultraDayView.MinimumColumnWidth
        End Get
        Set(ByVal Value As Integer)
            Me.ultraDayView.MinimumColumnWidth = Value
        End Set
    End Property
#End Region   'MaximumColumnWidth

#Region " PreferredColumnWidth"
    <Description("Gets/sets the preferred width for columns in pixels. This property is ignored if the PreferredInViewColumnCount property is greater than 0. Note: if Me property is greater than 0 the value will get automatically adjusted as the user resizes columns."), _
    Category("AppointmentGrouping")> _
    Public Property PreferredColumnWidth() As Integer
        Get
            Return Me.ultraDayView.PreferredColumnWidth
        End Get
        Set(ByVal Value As Integer)
            Me.ultraDayView.PreferredColumnWidth = Value
        End Set
    End Property
#End Region   'PreferredColumnWidth

#Region " PreferredInViewColumnCount"
    <Description("Gets/sets the preferred number of columns to display. Note: if Me property is greater than 0 the value will be automatically adjusted as the user resizes columns."), _
    Category("AppointmentGrouping")> _
    Public Property PreferredInViewColumnCount() As Integer
        Get
            Return Me.ultraDayView.PreferredInViewColumnCount
        End Get
        Set(ByVal Value As Integer)
            Me.ultraDayView.PreferredInViewColumnCount = Value
        End Set
    End Property
#End Region   'PreferredInViewColumnCount

#Region " PreferredInViewGroupCount"
    <Description("Gets/sets the preferred number of groups to display."), _
    Category("AppointmentGrouping")> _
    Public Property PreferredInViewGroupCount() As Integer
        Get
            Return Me.ultraDayView.PreferredInViewGroupCount
        End Get
        Set(ByVal Value As Integer)
            Me.ultraDayView.PreferredInViewGroupCount = Value
        End Set
    End Property
#End Region   'PreferredInViewGroupCount

#Region " ShowOwnerHeader"
    <Description("Gets/sets whether headers are displayed for the visible owners."), _
    Category("AppointmentGrouping")> _
    Public Property ShowOwnerHeader() As DefaultableBoolean
        Get
            Return Me.ultraDayView.ShowOwnerHeader
        End Get
        Set(ByVal Value As DefaultableBoolean)
            Me.ultraDayView.ShowOwnerHeader = Value
        End Set
    End Property
#End Region   'ShowOwnerHeader

#Region " ShowOwnerHeaderResolved"
    <Description("Returns the resolved value of the ShowOwnerHeader property."), _
    Category("AppointmentGrouping")> _
    Public ReadOnly Property ShowOwnerHeaderResolved() As Boolean
        Get
            Return Me.ultraDayView.ShowOwnerHeaderResolved
        End Get
    End Property
#End Region   'ShowOwnerHeaderResolved

    '	Miscellaneous properties
#Region " AutoAppointmentCreate"
    <Description("Gets/sets whether a new Appointment is created and placed into edit mode when the user presses the Enter key."), _
    Category("Misc")> _
    Public Property AutoAppointmentCreate() As Boolean
        Get
            Return Me.ultraDayView.AutoAppointmentCreate
        End Get
        Set(ByVal Value As Boolean)
            Me.ultraDayView.AutoAppointmentCreate = Value
        End Set
    End Property
#End Region   'AutoAppointmentCreate

#Region " TimeSlotDescriptorLabelStyle"
    <Description("Determines when TimeSlotDescriptorLabels are shown."), _
    Category("Misc")> _
    Public Property TimeSlotDescriptorLabelStyle() As TimeSlotDescriptorLabelStyle
        Get
            Return Me.ultraDayView.TimeSlotDescriptorLabelStyle
        End Get
        Set(ByVal Value As TimeSlotDescriptorLabelStyle)
            Me.ultraDayView.TimeSlotDescriptorLabelStyle = Value
        End Set
    End Property
#End Region   'TimeSlotDescriptorLabelStyle

#End Region   'Properties

End Class

#End Region  'UltraDayViewAppointmentGroupingProperties Class

#Region " UltraMonthViewSingleBaseAppointmentGroupingProperties Class"

' Wrapper class that contains only the properties that were
' added to the UltraMonthViewSingleBase-derived controls to 
' support the NAS 2004 Volume 2 'Appointment Grouping' feature.
Public Class UltraMonthViewSingleBaseAppointmentGroupingProperties
    Private ultraMonthViewSingleBase As UltraMonthViewSingleBase = Nothing

    ' Creates a new instance of the <see cref="UltraMonthViewSingleBaseAppointmentGroupingProperties"/> class.
    ' <param name="ultraMonthViewSingleBase">The UltraMonthViewSingleBase-derived control with which Me instance is associated.</param>
    Public Sub New(ByVal ultraMonthViewSingleBase As UltraMonthViewSingleBase)
        Me.ultraMonthViewSingleBase = ultraMonthViewSingleBase
    End Sub

#Region " Properties"

#Region " ActiveOwner"
    <TypeConverter(GetType(ExpandableObjectConverter)), _
    Description("Gets/sets the owner that has the current focus."), _
    Category("AppointmentGrouping")> _
    Public Property ActiveOwner() As Owner
        Get
            Return Me.ultraMonthViewSingleBase.ActiveOwner
        End Get
        Set(ByVal Value As Owner)
            Me.ultraMonthViewSingleBase.ActiveOwner = Value
        End Set
    End Property
#End Region   'ActiveOwner

#Region " MaximumOwnersInView"
    <Description("Determines how many owners will be displayed simultaneously in the viewable area of the control. Note: Me property is not applicable when OwnerDisplayStyle = 'Merged'."), _
    Category("AppointmentGrouping")> _
    Public Property MaximumOwnersInView() As Integer
        Get
            Return Me.ultraMonthViewSingleBase.MaximumOwnersInView
        End Get
        Set(ByVal Value As Integer)
            Me.ultraMonthViewSingleBase.MaximumOwnersInView = Value
        End Set
    End Property
#End Region   'MaximumOwnersInView

#Region " OwnerDisplayStyle"
    <Description("Determines how owner appointments are displayed."), _
    Category("AppointmentGrouping")> _
    Public Property OwnerDisplayStyle() As OwnerDisplayStyle
        Get
            Return Me.ultraMonthViewSingleBase.OwnerDisplayStyle
        End Get
        Set(ByVal Value As OwnerDisplayStyle)
            Me.ultraMonthViewSingleBase.OwnerDisplayStyle = Value
        End Set
    End Property
#End Region   'OwnerDisplayStyle

#Region " OwnerNavigationStyle"
    <Description("Determines what type of UI is presented to allow the user to navigate between owners. Note: Me property is not applicable when OwnerDisplayStyle = 'Merged'."), _
    Category("AppointmentGrouping")> _
    Public Property OwnerNavigationStyle() As OwnerNavigationStyle
        Get
            Return Me.ultraMonthViewSingleBase.OwnerNavigationStyle
        End Get
        Set(ByVal Value As OwnerNavigationStyle)
            Me.ultraMonthViewSingleBase.OwnerNavigationStyle = Value
        End Set
    End Property
#End Region   'OwnerNavigationStyle

#Region " ShowOwnerHeader"
    <Description("Gets/sets whether headers are displayed for owners. Note: Me property is not applicable when OwnerDisplayStyle = 'Merged'."), _
    Category("AppointmentGrouping")> _
    Public Property ShowOwnerHeader() As DefaultableBoolean
        Get
            Return Me.ultraMonthViewSingleBase.ShowOwnerHeader
        End Get
        Set(ByVal Value As DefaultableBoolean)
            Me.ultraMonthViewSingleBase.ShowOwnerHeader = Value
        End Set
    End Property
#End Region   'ShowOwnerHeader

#Region " ShowOwnerHeaderResolved"
    <Description("Returns the resolved value of the ShowOwnerHeader property."), _
    Category("AppointmentGrouping")> _
    Public ReadOnly Property ShowOwnerHeaderResolved() As Boolean
        Get
            Return Me.ultraMonthViewSingleBase.ShowOwnerHeaderResolved
        End Get
    End Property
#End Region   'ShowOwnerHeaderResolved

#End Region   'Properties

End Class

#End Region  'UltraMonthViewSingleBaseAppointmentGroupingProperties Class

#Region "UltraTimelineViewAppointmentGroupingProperties Class"

''' <summary>
''' Wrapper class that contains only the properties that were
''' added to the UltraTimelineView control to 
''' support the NAS 2004 Volume 2 'Appointment Grouping' feature.
''' </summary>
Public Class UltraTimelineViewAppointmentGroupingProperties
    Private ultraTimelineView As UltraTimelineView = Nothing

    ''' <summary>
    ''' Creates a new instance of the <see cref="UltraTimelineViewAppointmentGroupingProperties"/> class.
    ''' </summary>
    Public Sub New(ByVal ultraTimelineView As UltraTimelineView)
        Me.ultraTimelineView = ultraTimelineView
    End Sub

#Region "Properties"

#Region "ActiveOwner"
    <TypeConverter(GetType(ExpandableObjectConverter))> _
    <Description("Gets/sets the owner that has the current focus.")> _
    <Category("AppointmentGrouping")> _
    Public Property ActiveOwner() As Owner
        Get
            Return Me.ultraTimelineView.ActiveOwner
        End Get
        Set(ByVal value As Owner)
            Me.ultraTimelineView.ActiveOwner = value
        End Set
    End Property
#End Region

#Region "MaximumOwnersInView"
    <Description("Determines how many owners will be displayed simultaneously in the viewable area of the control. Note: this property is not applicable when OwnerDisplayStyle = 'Merged'.")> _
    <Category("AppointmentGrouping")> _
    Public Property MaximumOwnersInView() As Integer
        Get
            Return Me.ultraTimelineView.MaximumOwnersInView
        End Get
        Set(ByVal value As Integer)
            Me.ultraTimelineView.MaximumOwnersInView = value
        End Set
    End Property
#End Region

#Region "OwnerGroupingStyle"
    <Description("Determines how owner appointments are displayed.")> _
    <Category("AppointmentGrouping")> _
    Public Property OwnerGroupingStyle() As TimelineViewOwnerGroupingStyle
        Get
            Return Me.ultraTimelineView.OwnerGroupingStyle
        End Get
        Set(ByVal value As TimelineViewOwnerGroupingStyle)
            Me.ultraTimelineView.OwnerGroupingStyle = value
        End Set
    End Property
#End Region

#Region "OwnerHeadersVisible"
    <Description("Gets/sets whether headers are displayed for owners. Note: this property is not applicable when OwnerDisplayStyle = 'Merged'.")> _
    <Category("AppointmentGrouping")> _
    Public Property OwnerHeadersVisible() As DefaultableBoolean
        Get
            Return Me.ultraTimelineView.OwnerHeadersVisible
        End Get
        Set(ByVal value As DefaultableBoolean)
            Me.ultraTimelineView.OwnerHeadersVisible = value
        End Set
    End Property
#End Region

#Region "OwnerHeadersVisibleResolved"
    <Description("Returns the resolved value of the OwnerHeadersVisible property.")> _
    <Category("AppointmentGrouping")> _
    Public ReadOnly Property OwnerHeadersVisibleResolved() As Boolean
        Get
            Return Me.ultraTimelineView.OwnerHeadersVisibleResolved
        End Get
    End Property
#End Region

#End Region

End Class

#End Region 'UltraTimelineViewAppointmentGroupingProperties Class'
