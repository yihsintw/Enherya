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
Imports Infragistics.Win.UltraWinGrid
Imports Infragistics.Win.UltraWinSchedule.MonthViewSingle
Imports Infragistics.Win.UltraWinToolTip
Imports System.Text
Imports Infragistics.Win.UltraMessageBox


Public Class frmAppointment
    Inherits System.Windows.Forms.Form

    Const app_code As String = "App"
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents pnlRemark As System.Windows.Forms.Panel
    Friend WithEvents txtRemarks As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents btnSaveRemark As Infragistics.Win.Misc.UltraButton
    Friend WithEvents UltraSplitter1 As Infragistics.Win.Misc.UltraSplitter
    Friend WithEvents Panel5 As System.Windows.Forms.Panel
    Friend WithEvents sptr As Infragistics.Win.Misc.UltraSplitter
    Friend WithEvents Panel6 As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents grdBBS As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents dsBBS As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents bwLoadBBS As System.ComponentModel.BackgroundWorker
    Friend WithEvents Panel8 As System.Windows.Forms.Panel
    Friend WithEvents btnAddBBS As Infragistics.Win.Misc.UltraButton
    Friend WithEvents bkLoad As System.ComponentModel.BackgroundWorker
    Friend WithEvents chkAllEmp As Infragistics.Win.UltraWinEditors.UltraCheckEditor
    Friend WithEvents dsGrid As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents grdResult As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents bwLoadGrid As System.ComponentModel.BackgroundWorker
    Friend WithEvents pnlHeader As System.Windows.Forms.Panel
    Friend WithEvents Panel9 As System.Windows.Forms.Panel
    Friend WithEvents pnlLoading As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel4 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents pb As Clinic13.ucProgressBar
    Friend WithEvents grdDoctors As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents dsDoctors As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents UltraToolTipManager1 As Infragistics.Win.UltraWinToolTip.UltraToolTipManager
    Friend WithEvents pnlDisplayWeeks As System.Windows.Forms.Panel
    Friend WithEvents cbxWeeks As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents UltraMessageBoxManager1 As Infragistics.Win.UltraMessageBox.UltraMessageBoxManager
    Friend WithEvents AppContextMenu As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents cust As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents order As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents bwLoadDoctor As System.ComponentModel.BackgroundWorker
    Friend WithEvents tm_AutoRefresh As System.Windows.Forms.Timer
    Friend WithEvents mnuCheckOut As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents bwLoadInit As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwReloadData As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwLoadTipMessage As BackgroundWorker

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
        'MyBase.New()

        'This call is required by the Windows Form Designer.
        InitializeComponent()

        'Add any initialization after the InitializeComponent() call
    End Sub
    Sub Combobox_ToolsValue_Changed(ByVal sender As Object, ByVal e As ToolEventArgs)
        dDays = CType(e.Tool, ComboBoxTool).Value
        ReloadData()
    End Sub

    Sub ReloadData(Optional ByVal bindDoctor As Boolean = False)
        If Not bwReloadData.IsBusy Then
            bwReloadData.RunWorkerAsync(bindDoctor)
        End If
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
    Friend WithEvents ultraMonthViewMulti1 As Infragistics.Win.UltraWinSchedule.UltraMonthViewMulti
    Private WithEvents ultraTimelineView1 As Infragistics.Win.UltraWinSchedule.UltraTimelineView
    Friend WithEvents pnlDoctorsList As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents lblPosType As System.Windows.Forms.Label
    Friend WithEvents cbxDoctocContaining As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraDataSource1 As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents pnlGridList As System.Windows.Forms.Panel
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents lblDateRange As System.Windows.Forms.Label
    Friend WithEvents lblDateRangeValue As System.Windows.Forms.Label
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents cbxPosType As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents printPreviewDialog1 As System.Windows.Forms.PrintPreviewDialog
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim Appearance47 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("main", -1)
        Dim UltraGridColumn1 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("reg_id")
        Dim UltraGridColumn2 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_id")
        Dim UltraGridColumn3 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name")
        Dim UltraGridColumn4 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pkey")
        Dim UltraGridColumn5 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("emp_id")
        Dim UltraGridColumn6 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("emp_name")
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn7 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Subject")
        Dim UltraGridColumn8 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Location")
        Dim UltraGridColumn9 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Description")
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn10 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("StartDateTime")
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn11 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("EndDateTime")
        Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn12 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("AllDayEvent")
        Dim UltraGridColumn13 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ReminderEnabled")
        Dim UltraGridColumn14 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ReminderInterval")
        Dim UltraGridColumn15 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ReminderUnits")
        Dim UltraGridColumn16 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("RecurrenceId")
        Dim UltraGridColumn17 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Recurrence")
        Dim UltraGridColumn18 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("OriginalStartDateTime")
        Dim UltraGridColumn19 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("DataKey")
        Dim UltraGridColumn20 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("AllProperties")
        Dim UltraGridColumn21 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("CreateId")
        Dim UltraGridColumn22 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("CreateDate")
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn23 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("UpdateId")
        Dim UltraGridColumn24 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("UpdateDate")
        Dim UltraGridColumn25 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("SignIn")
        Dim UltraGridColumn26 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("SignInDateTime")
        Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn27 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("CheckOut")
        Dim UltraGridColumn28 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("customer")
        Dim UltraGridColumn29 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("empp010")
        Dim UltraGridColumn30 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("RecordState")
        Dim UltraGridColumn31 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("CheckOutDateTime")
        Dim UltraGridColumn32 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("CheckOutButton")
        Dim UltraGridColumn33 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("orditem_pkey")
        Dim UltraGridColumn34 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
        Dim UltraGridColumn35 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("heal_detail_no")
        Dim UltraGridColumn36 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("detail_name")
        Dim UltraGridColumn37 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ord010_item")
        Dim UltraGridColumn38 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("remarks")
        Dim UltraGridColumn39 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_new_cust")
        Dim Appearance10 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn40 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("event_name", -1, Nothing, 0, Infragistics.Win.UltraWinGrid.SortIndicator.Descending, False)
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn41 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("app")
        Dim UltraGridColumn42 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order")
        Dim UltraGridBand2 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("app", 0)
        Dim UltraGridColumn43 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("description")
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn44 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("remarks")
        Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand3 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("order", 0)
        Dim UltraGridColumn45 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
        Dim Appearance18 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance19 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn46 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("heal_detail_no")
        Dim Appearance20 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance21 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn47 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("detail_name")
        Dim Appearance22 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance23 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance48 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance49 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance50 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance51 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataBand1 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("app")
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("description")
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("remarks")
        Dim UltraDataBand2 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("order")
        Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn4 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("heal_detail_no")
        Dim UltraDataColumn5 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("detail_name")
        Dim UltraDataColumn6 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("reg_id")
        Dim UltraDataColumn7 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_id")
        Dim UltraDataColumn8 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn9 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn10 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("emp_id")
        Dim UltraDataColumn11 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("emp_name")
        Dim UltraDataColumn12 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("Subject")
        Dim UltraDataColumn13 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("Location")
        Dim UltraDataColumn14 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("Description")
        Dim UltraDataColumn15 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("StartDateTime")
        Dim UltraDataColumn16 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("EndDateTime")
        Dim UltraDataColumn17 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("AllDayEvent")
        Dim UltraDataColumn18 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ReminderEnabled")
        Dim UltraDataColumn19 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ReminderInterval")
        Dim UltraDataColumn20 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ReminderUnits")
        Dim UltraDataColumn21 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("RecurrenceId")
        Dim UltraDataColumn22 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("Recurrence")
        Dim UltraDataColumn23 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("OriginalStartDateTime")
        Dim UltraDataColumn24 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("DataKey")
        Dim UltraDataColumn25 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("AllProperties")
        Dim UltraDataColumn26 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("CreateId")
        Dim UltraDataColumn27 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("CreateDate")
        Dim UltraDataColumn28 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("UpdateId")
        Dim UltraDataColumn29 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("UpdateDate")
        Dim UltraDataColumn30 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("SignIn")
        Dim UltraDataColumn31 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("SignInDateTime")
        Dim UltraDataColumn32 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("CheckOut")
        Dim UltraDataColumn33 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("customer")
        Dim UltraDataColumn34 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("empp010")
        Dim UltraDataColumn35 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("RecordState")
        Dim UltraDataColumn36 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("CheckOutDateTime")
        Dim UltraDataColumn37 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("CheckOutButton")
        Dim UltraDataColumn38 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("orditem_pkey")
        Dim UltraDataColumn39 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn40 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("heal_detail_no")
        Dim UltraDataColumn41 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("detail_name")
        Dim UltraDataColumn42 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ord010_item")
        Dim UltraDataColumn43 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("remarks")
        Dim UltraDataColumn44 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_new_cust")
        Dim UltraDataColumn45 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("event_name")
        Dim TimeInterval1 As Infragistics.Win.UltraWinSchedule.TimeInterval = New Infragistics.Win.UltraWinSchedule.TimeInterval()
        Dim DayOfWeek1 As Infragistics.Win.UltraWinSchedule.DayOfWeek = New Infragistics.Win.UltraWinSchedule.DayOfWeek(System.DayOfWeek.Monday)
        Dim DayOfWeek2 As Infragistics.Win.UltraWinSchedule.DayOfWeek = New Infragistics.Win.UltraWinSchedule.DayOfWeek(System.DayOfWeek.Tuesday)
        Dim DayOfWeek3 As Infragistics.Win.UltraWinSchedule.DayOfWeek = New Infragistics.Win.UltraWinSchedule.DayOfWeek(System.DayOfWeek.Wednesday)
        Dim DayOfWeek4 As Infragistics.Win.UltraWinSchedule.DayOfWeek = New Infragistics.Win.UltraWinSchedule.DayOfWeek(System.DayOfWeek.Thursday)
        Dim DayOfWeek5 As Infragistics.Win.UltraWinSchedule.DayOfWeek = New Infragistics.Win.UltraWinSchedule.DayOfWeek(System.DayOfWeek.Friday)
        Dim DayOfWeek6 As Infragistics.Win.UltraWinSchedule.DayOfWeek = New Infragistics.Win.UltraWinSchedule.DayOfWeek(System.DayOfWeek.Saturday)
        Dim Appearance53 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand4 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
        Dim UltraGridColumn48 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pkey")
        Dim UltraGridColumn49 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("comment")
        Dim UltraGridColumn50 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_id")
        Dim UltraGridColumn51 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_name")
        Dim UltraGridColumn52 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_date")
        Dim UltraGridColumn53 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("item_no")
        Dim UltraGridColumn54 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("SentFrom")
        Dim Appearance54 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance55 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance56 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance57 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance58 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn46 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn47 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("comment")
        Dim UltraDataColumn48 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_id")
        Dim UltraDataColumn49 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_name")
        Dim UltraDataColumn50 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_date")
        Dim UltraDataColumn51 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("item_no")
        Dim UltraDataColumn52 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("SentFrom")
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance59 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance60 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance106 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataBand3 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("appointment")
        Dim UltraDataColumn53 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("emp_id")
        Dim UltraDataColumn54 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("emp_name")
        Dim UltraDataColumn55 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn56 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn57 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("startdatetime")
        Dim UltraDataColumn58 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("enddatetime")
        Dim UltraDataColumn59 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("description")
        Dim UltraDataColumn60 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("emp_id")
        Dim UltraDataColumn61 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("emp_name")
        Dim UltraDataColumn62 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("email")
        Dim UltraDataColumn63 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cnt")
        Dim OptionSet1 As Infragistics.Win.UltraWinToolbars.OptionSet = New Infragistics.Win.UltraWinToolbars.OptionSet("ViewStyle")
        Dim OptionSet2 As Infragistics.Win.UltraWinToolbars.OptionSet = New Infragistics.Win.UltraWinToolbars.OptionSet("DateButtons")
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("tlbMainMenu")
        Dim ButtonTool19 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("menuMain_File_Exit")
        Dim PopupMenuTool2 As Infragistics.Win.UltraWinToolbars.PopupMenuTool = New Infragistics.Win.UltraWinToolbars.PopupMenuTool("menuView")
        Dim ButtonTool5 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuAppointmentSeach")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuDailyReport")
        Dim ComboBoxTool4 As Infragistics.Win.UltraWinToolbars.ComboBoxTool = New Infragistics.Win.UltraWinToolbars.ComboBoxTool("mnuTimer")
        Dim StateButtonTool22 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("mnuAutoRefresh", "")
        Dim TextBoxTool1 As Infragistics.Win.UltraWinToolbars.TextBoxTool = New Infragistics.Win.UltraWinToolbars.TextBoxTool("mnuSec")
        Dim Appearance61 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraToolbar2 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("tlbMainToolbar")
        Dim ButtonTool18 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuAddPointment")
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("Print")
        Dim ButtonTool3 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("Today")
        Dim StateButtonTool4 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("Month", "DateButtons")
        Dim StateButtonTool1 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("Day", "DateButtons")
        Dim StateButtonTool2 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("WorkWeek", "DateButtons")
        Dim StateButtonTool3 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("Week", "DateButtons")
        Dim StateButtonTool23 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("Timeline", "DateButtons")
        Dim ComboBoxTool1 As Infragistics.Win.UltraWinToolbars.ComboBoxTool = New Infragistics.Win.UltraWinToolbars.ComboBoxTool("cbxD")
        Dim ButtonTool23 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("¤µ¤Ñ¹w¬ù¤H¼Æ²M³æ")
        Dim Appearance62 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim PopupMenuTool5 As Infragistics.Win.UltraWinToolbars.PopupMenuTool = New Infragistics.Win.UltraWinToolbars.PopupMenuTool("New")
        Dim Appearance63 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmAppointment))
        Dim ButtonTool7 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("AddAppointment")
        Dim ButtonTool8 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("AddNote")
        Dim ButtonTool9 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("AddOwner")
        Dim ButtonTool10 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("AddAppointment")
        Dim Appearance64 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool11 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("AddNote")
        Dim Appearance65 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool12 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("AddOwner")
        Dim Appearance66 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool13 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("Color")
        Dim Appearance67 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool14 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("Print")
        Dim Appearance68 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim StateButtonTool5 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("Day", "DateButtons")
        Dim Appearance69 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim StateButtonTool6 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("Week", "DateButtons")
        Dim Appearance70 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim StateButtonTool7 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("Month", "DateButtons")
        Dim Appearance71 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool15 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("Today")
        Dim StateButtonTool8 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("WorkWeek", "DateButtons")
        Dim Appearance72 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim PopupMenuTool6 As Infragistics.Win.UltraWinToolbars.PopupMenuTool = New Infragistics.Win.UltraWinToolbars.PopupMenuTool("menuView")
        Dim StateButtonTool9 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("menuMain_View_Standard", "ViewStyle")
        Dim StateButtonTool10 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("menuMain_View_Office2003", "ViewStyle")
        Dim StateButtonTool11 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("menuMain_View_VisualStudio2005", "ViewStyle")
        Dim PopupMenuTool7 As Infragistics.Win.UltraWinToolbars.PopupMenuTool = New Infragistics.Win.UltraWinToolbars.PopupMenuTool("Office2007")
        Dim StateButtonTool12 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("menuMain_View_Standard", "ViewStyle")
        Dim StateButtonTool13 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("menuMain_View_Office2003", "ViewStyle")
        Dim ButtonTool16 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("Owners")
        Dim Appearance73 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ComboBoxTool2 As Infragistics.Win.UltraWinToolbars.ComboBoxTool = New Infragistics.Win.UltraWinToolbars.ComboBoxTool("FindOwner")
        Dim Appearance74 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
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
        Dim Appearance75 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool17 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("menuMain_File_Exit")
        Dim ButtonTool21 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuAppoint")
        Dim Appearance76 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim StateButtonTool24 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("mnuGrid", "DateButtons")
        Dim LabelTool2 As Infragistics.Win.UltraWinToolbars.LabelTool = New Infragistics.Win.UltraWinToolbars.LabelTool("¥Ø«e«È¤á¦WºÙ")
        Dim TextBoxTool2 As Infragistics.Win.UltraWinToolbars.TextBoxTool = New Infragistics.Win.UltraWinToolbars.TextBoxTool("mnuCustName")
        Dim ButtonTool4 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuAssignCust")
        Dim TextBoxTool3 As Infragistics.Win.UltraWinToolbars.TextBoxTool = New Infragistics.Win.UltraWinToolbars.TextBoxTool("mnuCustID")
        Dim ButtonTool6 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuAppointmentSeach")
        Dim ButtonTool22 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuAddPointment")
        Dim ProgressBarTool2 As Infragistics.Win.UltraWinToolbars.ProgressBarTool = New Infragistics.Win.UltraWinToolbars.ProgressBarTool("ProgressBarTool1")
        Dim ComboBoxTool3 As Infragistics.Win.UltraWinToolbars.ComboBoxTool = New Infragistics.Win.UltraWinToolbars.ComboBoxTool("cbxD")
        Dim ValueList2 As Infragistics.Win.ValueList = New Infragistics.Win.ValueList(0)
        Dim ValueListItem6 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem7 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem8 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem9 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ButtonTool20 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuDailyReport")
        Dim StateButtonTool25 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("mnuAutoRefresh", "")
        Dim ComboBoxTool5 As Infragistics.Win.UltraWinToolbars.ComboBoxTool = New Infragistics.Win.UltraWinToolbars.ComboBoxTool("mnuTimer")
        Dim ValueList3 As Infragistics.Win.ValueList = New Infragistics.Win.ValueList(0)
        Dim ValueListItem10 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem11 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem12 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem13 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim TextBoxTool4 As Infragistics.Win.UltraWinToolbars.TextBoxTool = New Infragistics.Win.UltraWinToolbars.TextBoxTool("mnuSec")
        Dim ButtonTool24 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("¤µ¤Ñ¹w¬ù¤H¼Æ²M³æ")
        Dim Appearance33 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance34 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand5 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
        Dim UltraGridColumn55 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("emp_id")
        Dim UltraGridColumn56 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("emp_name")
        Dim UltraGridColumn57 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("position")
        Dim UltraGridColumn58 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("chkemp", 0)
        Dim UltraDataColumn64 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("emp_id")
        Dim UltraDataColumn65 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("emp_name")
        Dim UltraDataColumn66 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("position")
        Dim ValueListItem1 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem2 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem3 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem4 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem5 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Me.pnlRight = New System.Windows.Forms.Panel()
        Me.pnlGridList = New System.Windows.Forms.Panel()
        Me.grdResult = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsGrid = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.lblDateRangeValue = New System.Windows.Forms.Label()
        Me.lblDateRange = New System.Windows.Forms.Label()
        Me.ultraTimelineView1 = New Infragistics.Win.UltraWinSchedule.UltraTimelineView()
        Me.ultraCalendarInfo1 = New Infragistics.Win.UltraWinSchedule.UltraCalendarInfo(Me.components)
        Me.ultraCalendarLook1 = New Infragistics.Win.UltraWinSchedule.UltraCalendarLook(Me.components)
        Me.ultraWeekView1 = New Infragistics.Win.UltraWinSchedule.UltraWeekView()
        Me.ultraMonthViewSingle1 = New Infragistics.Win.UltraWinSchedule.UltraMonthViewSingle()
        Me.ultraDayView1 = New Infragistics.Win.UltraWinSchedule.UltraDayView()
        Me.sptr = New Infragistics.Win.Misc.UltraSplitter()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.grdBBS = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsBBS = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.Panel8 = New System.Windows.Forms.Panel()
        Me.btnAddBBS = New Infragistics.Win.Misc.UltraButton()
        Me.Panel6 = New System.Windows.Forms.Panel()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.Panel9 = New System.Windows.Forms.Panel()
        Me.pnlRemark = New System.Windows.Forms.Panel()
        Me.txtRemarks = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.btnSaveRemark = New Infragistics.Win.Misc.UltraButton()
        Me.pnlLoading = New System.Windows.Forms.Panel()
        Me.pb = New Clinic13.ucProgressBar()
        Me.UltraLabel4 = New Infragistics.Win.Misc.UltraLabel()
        Me.ultraMonthViewMulti1 = New Infragistics.Win.UltraWinSchedule.UltraMonthViewMulti()
        Me.btnClose = New System.Windows.Forms.Button()
        Me.AppContextMenu = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.cust = New System.Windows.Forms.ToolStripMenuItem()
        Me.order = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuCheckOut = New System.Windows.Forms.ToolStripMenuItem()
        Me.UltraDataSource1 = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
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
        Me.grdDoctors = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsDoctors = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.UltraSplitter1 = New Infragistics.Win.Misc.UltraSplitter()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.chkAllEmp = New Infragistics.Win.UltraWinEditors.UltraCheckEditor()
        Me.lblPosType = New System.Windows.Forms.Label()
        Me.cbxDoctocContaining = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.cbxPosType = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.pnlDisplayWeeks = New System.Windows.Forms.Panel()
        Me.cbxWeeks = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.printPreviewDialog1 = New System.Windows.Forms.PrintPreviewDialog()
        Me.bwLoadBBS = New System.ComponentModel.BackgroundWorker()
        Me.bkLoad = New System.ComponentModel.BackgroundWorker()
        Me.bwLoadGrid = New System.ComponentModel.BackgroundWorker()
        Me.UltraToolTipManager1 = New Infragistics.Win.UltraWinToolTip.UltraToolTipManager(Me.components)
        Me.UltraMessageBoxManager1 = New Infragistics.Win.UltraMessageBox.UltraMessageBoxManager(Me.components)
        Me.bwLoadDoctor = New System.ComponentModel.BackgroundWorker()
        Me.tm_AutoRefresh = New System.Windows.Forms.Timer(Me.components)
        Me.bwLoadInit = New System.ComponentModel.BackgroundWorker()
        Me.bwReloadData = New System.ComponentModel.BackgroundWorker()
        Me.bwLoadTipMessage = New System.ComponentModel.BackgroundWorker()
        Me.pnlRight.SuspendLayout()
        Me.pnlGridList.SuspendLayout()
        CType(Me.grdResult, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsGrid, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        CType(Me.ultraTimelineView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ultraWeekView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ultraMonthViewSingle1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ultraDayView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel5.SuspendLayout()
        CType(Me.grdBBS, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsBBS, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel8.SuspendLayout()
        Me.Panel6.SuspendLayout()
        Me.pnlHeader.SuspendLayout()
        Me.Panel9.SuspendLayout()
        Me.pnlRemark.SuspendLayout()
        CType(Me.txtRemarks, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlLoading.SuspendLayout()
        CType(Me.ultraMonthViewMulti1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.AppContextMenu.SuspendLayout()
        CType(Me.UltraDataSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ultraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlLeft.SuspendLayout()
        Me.pnlPropertyGrid.SuspendLayout()
        Me.pnlDoctorsList.ClientArea.SuspendLayout()
        Me.pnlDoctorsList.SuspendLayout()
        CType(Me.grdDoctors, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsDoctors, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.Panel3.SuspendLayout()
        CType(Me.chkAllEmp, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cbxDoctocContaining, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cbxPosType, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlDisplayWeeks.SuspendLayout()
        CType(Me.cbxWeeks, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlRight
        '
        Me.pnlRight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlRight.Controls.Add(Me.pnlGridList)
        Me.pnlRight.Controls.Add(Me.ultraTimelineView1)
        Me.pnlRight.Controls.Add(Me.ultraWeekView1)
        Me.pnlRight.Controls.Add(Me.ultraMonthViewSingle1)
        Me.pnlRight.Controls.Add(Me.ultraDayView1)
        Me.pnlRight.Controls.Add(Me.sptr)
        Me.pnlRight.Controls.Add(Me.Panel5)
        Me.pnlRight.Controls.Add(Me.pnlHeader)
        Me.pnlRight.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlRight.Location = New System.Drawing.Point(242, 67)
        Me.pnlRight.Name = "pnlRight"
        Me.pnlRight.Size = New System.Drawing.Size(915, 599)
        Me.pnlRight.TabIndex = 9
        '
        'pnlGridList
        '
        Me.pnlGridList.Controls.Add(Me.grdResult)
        Me.pnlGridList.Controls.Add(Me.Panel2)
        Me.pnlGridList.Location = New System.Drawing.Point(53, 613)
        Me.pnlGridList.Name = "pnlGridList"
        Me.pnlGridList.Size = New System.Drawing.Size(844, 281)
        Me.pnlGridList.TabIndex = 6
        Me.pnlGridList.Visible = False
        '
        'grdResult
        '
        Me.grdResult.DataSource = Me.dsGrid
        Appearance47.BackColor = System.Drawing.Color.White
        Me.grdResult.DisplayLayout.Appearance = Appearance47
        UltraGridColumn1.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn1.Header.VisiblePosition = 0
        UltraGridColumn1.Hidden = True
        UltraGridColumn2.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn2.Header.VisiblePosition = 1
        UltraGridColumn2.Hidden = True
        UltraGridColumn3.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn3.Header.Caption = "«È¤á©m¦W"
        UltraGridColumn3.Header.VisiblePosition = 5
        UltraGridColumn3.Width = 82
        UltraGridColumn4.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn4.Header.VisiblePosition = 9
        UltraGridColumn4.Hidden = True
        UltraGridColumn5.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn5.Header.VisiblePosition = 10
        UltraGridColumn5.Hidden = True
        UltraGridColumn6.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance3.TextHAlignAsString = "Left"
        UltraGridColumn6.Header.Appearance = Appearance3
        UltraGridColumn6.Header.Caption = "«ü¬£¹ï¶H"
        UltraGridColumn6.Header.VisiblePosition = 8
        UltraGridColumn6.Width = 73
        UltraGridColumn7.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn7.Header.VisiblePosition = 11
        UltraGridColumn7.Hidden = True
        UltraGridColumn8.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn8.Header.VisiblePosition = 12
        UltraGridColumn8.Hidden = True
        UltraGridColumn9.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance4.TextHAlignAsString = "Left"
        UltraGridColumn9.CellAppearance = Appearance4
        Appearance5.TextHAlignAsString = "Left"
        UltraGridColumn9.Header.Appearance = Appearance5
        UltraGridColumn9.Header.Caption = "¨Æ¥ó"
        UltraGridColumn9.Header.VisiblePosition = 7
        UltraGridColumn9.Hidden = True
        UltraGridColumn9.Width = 151
        UltraGridColumn10.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance6.TextHAlignAsString = "Left"
        UltraGridColumn10.Header.Appearance = Appearance6
        UltraGridColumn10.Header.Caption = "¹w¬ù®É¶¡(°_)"
        UltraGridColumn10.Header.VisiblePosition = 3
        UltraGridColumn10.MaskInput = "{date} {time}"
        UltraGridColumn10.Width = 189
        UltraGridColumn11.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance7.TextHAlignAsString = "Left"
        UltraGridColumn11.Header.Appearance = Appearance7
        UltraGridColumn11.Header.Caption = "¹w¬ù®É¶¡(¨´)"
        UltraGridColumn11.Header.VisiblePosition = 4
        UltraGridColumn11.MaskInput = "{date} {time}"
        UltraGridColumn11.Width = 190
        UltraGridColumn12.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn12.Header.VisiblePosition = 13
        UltraGridColumn12.Hidden = True
        UltraGridColumn13.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn13.Header.VisiblePosition = 14
        UltraGridColumn13.Hidden = True
        UltraGridColumn14.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn14.Header.VisiblePosition = 15
        UltraGridColumn14.Hidden = True
        UltraGridColumn15.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn15.Header.VisiblePosition = 16
        UltraGridColumn15.Hidden = True
        UltraGridColumn16.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn16.Header.VisiblePosition = 17
        UltraGridColumn16.Hidden = True
        UltraGridColumn17.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn17.Header.VisiblePosition = 18
        UltraGridColumn17.Hidden = True
        UltraGridColumn18.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn18.Header.VisiblePosition = 19
        UltraGridColumn18.Hidden = True
        UltraGridColumn19.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn19.Header.VisiblePosition = 20
        UltraGridColumn19.Hidden = True
        UltraGridColumn20.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn20.Header.VisiblePosition = 21
        UltraGridColumn20.Hidden = True
        UltraGridColumn21.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn21.Header.VisiblePosition = 22
        UltraGridColumn21.Hidden = True
        UltraGridColumn22.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance8.TextHAlignAsString = "Left"
        UltraGridColumn22.Header.Appearance = Appearance8
        UltraGridColumn22.Header.Caption = "«Ø¥ß®É¶¡"
        UltraGridColumn22.Header.VisiblePosition = 27
        UltraGridColumn22.MaskInput = "{date} {time}"
        UltraGridColumn22.Width = 114
        UltraGridColumn23.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn23.Header.VisiblePosition = 23
        UltraGridColumn23.Hidden = True
        UltraGridColumn24.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn24.Header.VisiblePosition = 24
        UltraGridColumn24.Hidden = True
        UltraGridColumn25.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn25.Header.VisiblePosition = 25
        UltraGridColumn25.Hidden = True
        UltraGridColumn26.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance9.TextHAlignAsString = "Left"
        UltraGridColumn26.Header.Appearance = Appearance9
        UltraGridColumn26.Header.Caption = "³ø¨ì®É¶¡"
        UltraGridColumn26.Header.VisiblePosition = 26
        UltraGridColumn26.Hidden = True
        UltraGridColumn26.MaskInput = "{date} {time}"
        UltraGridColumn26.Width = 186
        UltraGridColumn27.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn27.Header.VisiblePosition = 28
        UltraGridColumn27.Hidden = True
        UltraGridColumn28.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn28.Header.VisiblePosition = 29
        UltraGridColumn28.Hidden = True
        UltraGridColumn29.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn29.Header.VisiblePosition = 30
        UltraGridColumn29.Hidden = True
        UltraGridColumn30.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn30.Header.VisiblePosition = 31
        UltraGridColumn30.Hidden = True
        UltraGridColumn31.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn31.Header.VisiblePosition = 32
        UltraGridColumn31.Hidden = True
        UltraGridColumn32.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn32.Header.VisiblePosition = 33
        UltraGridColumn32.Hidden = True
        UltraGridColumn33.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn33.Header.VisiblePosition = 34
        UltraGridColumn33.Hidden = True
        UltraGridColumn34.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn34.Header.VisiblePosition = 35
        UltraGridColumn34.Hidden = True
        UltraGridColumn35.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn35.Header.VisiblePosition = 36
        UltraGridColumn35.Hidden = True
        UltraGridColumn36.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn36.Header.VisiblePosition = 37
        UltraGridColumn36.Hidden = True
        UltraGridColumn37.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn37.Header.VisiblePosition = 38
        UltraGridColumn37.Hidden = True
        UltraGridColumn38.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn38.Header.VisiblePosition = 39
        UltraGridColumn38.Hidden = True
        UltraGridColumn39.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance10.TextHAlignAsString = "Center"
        UltraGridColumn39.CellAppearance = Appearance10
        Appearance11.TextHAlignAsString = "Center"
        UltraGridColumn39.Header.Appearance = Appearance11
        UltraGridColumn39.Header.Caption = "NEW"
        UltraGridColumn39.Header.VisiblePosition = 6
        UltraGridColumn39.Width = 46
        UltraGridColumn40.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance12.TextHAlignAsString = "Right"
        UltraGridColumn40.CellAppearance = Appearance12
        Appearance13.TextHAlignAsString = "Right"
        UltraGridColumn40.Header.Appearance = Appearance13
        UltraGridColumn40.Header.Caption = "¨Æ¥ó"
        UltraGridColumn40.Header.VisiblePosition = 2
        UltraGridColumn40.Width = 52
        UltraGridColumn41.Header.VisiblePosition = 41
        UltraGridColumn42.Header.VisiblePosition = 40
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn1, UltraGridColumn2, UltraGridColumn3, UltraGridColumn4, UltraGridColumn5, UltraGridColumn6, UltraGridColumn7, UltraGridColumn8, UltraGridColumn9, UltraGridColumn10, UltraGridColumn11, UltraGridColumn12, UltraGridColumn13, UltraGridColumn14, UltraGridColumn15, UltraGridColumn16, UltraGridColumn17, UltraGridColumn18, UltraGridColumn19, UltraGridColumn20, UltraGridColumn21, UltraGridColumn22, UltraGridColumn23, UltraGridColumn24, UltraGridColumn25, UltraGridColumn26, UltraGridColumn27, UltraGridColumn28, UltraGridColumn29, UltraGridColumn30, UltraGridColumn31, UltraGridColumn32, UltraGridColumn33, UltraGridColumn34, UltraGridColumn35, UltraGridColumn36, UltraGridColumn37, UltraGridColumn38, UltraGridColumn39, UltraGridColumn40, UltraGridColumn41, UltraGridColumn42})
        UltraGridBand1.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        UltraGridBand1.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        UltraGridBand1.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[True]
        UltraGridBand1.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
        UltraGridColumn43.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance14.TextHAlignAsString = "Left"
        UltraGridColumn43.CellAppearance = Appearance14
        Appearance15.TextHAlignAsString = "Left"
        UltraGridColumn43.Header.Appearance = Appearance15
        UltraGridColumn43.Header.Caption = "»¡©ú"
        UltraGridColumn43.Header.VisiblePosition = 0
        UltraGridColumn43.Width = 520
        UltraGridColumn44.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance16.TextHAlignAsString = "Left"
        UltraGridColumn44.CellAppearance = Appearance16
        Appearance17.TextHAlignAsString = "Left"
        UltraGridColumn44.Header.Appearance = Appearance17
        UltraGridColumn44.Header.Caption = "³Æµù"
        UltraGridColumn44.Header.VisiblePosition = 1
        UltraGridColumn44.Width = 485
        UltraGridBand2.Columns.AddRange(New Object() {UltraGridColumn43, UltraGridColumn44})
        UltraGridColumn45.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance18.TextHAlignAsString = "Left"
        UltraGridColumn45.CellAppearance = Appearance18
        Appearance19.TextHAlignAsString = "Left"
        UltraGridColumn45.Header.Appearance = Appearance19
        UltraGridColumn45.Header.Caption = "­q³æ½s¸¹"
        UltraGridColumn45.Header.VisiblePosition = 0
        UltraGridColumn46.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance20.TextHAlignAsString = "Left"
        UltraGridColumn46.CellAppearance = Appearance20
        Appearance21.TextHAlignAsString = "Left"
        UltraGridColumn46.Header.Appearance = Appearance21
        UltraGridColumn46.Header.Caption = "Àøµ{¥N½X"
        UltraGridColumn46.Header.VisiblePosition = 1
        UltraGridColumn47.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance22.TextHAlignAsString = "Left"
        UltraGridColumn47.CellAppearance = Appearance22
        Appearance23.TextHAlignAsString = "Left"
        UltraGridColumn47.Header.Appearance = Appearance23
        UltraGridColumn47.Header.Caption = "Àøµ{¦WºÙ"
        UltraGridColumn47.Header.VisiblePosition = 2
        UltraGridColumn47.Width = 282
        UltraGridBand3.Columns.AddRange(New Object() {UltraGridColumn45, UltraGridColumn46, UltraGridColumn47})
        UltraGridBand3.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand2)
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand3)
        Appearance48.BackColor = System.Drawing.Color.Transparent
        Me.grdResult.DisplayLayout.Override.CardAreaAppearance = Appearance48
        Appearance49.BackColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Appearance49.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(112, Byte), Integer), CType(CType(111, Byte), Integer), CType(CType(145, Byte), Integer))
        Appearance49.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance49.FontData.BoldAsString = "True"
        Appearance49.FontData.Name = "Arial"
        Appearance49.FontData.SizeInPoints = 10.0!
        Appearance49.ForeColor = System.Drawing.Color.White
        Appearance49.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        Me.grdResult.DisplayLayout.Override.HeaderAppearance = Appearance49
        Appearance50.BackColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Appearance50.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(112, Byte), Integer), CType(CType(111, Byte), Integer), CType(CType(145, Byte), Integer))
        Appearance50.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Me.grdResult.DisplayLayout.Override.RowSelectorAppearance = Appearance50
        Appearance51.BackColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(148, Byte), Integer))
        Appearance51.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(149, Byte), Integer), CType(CType(21, Byte), Integer))
        Appearance51.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Me.grdResult.DisplayLayout.Override.SelectedRowAppearance = Appearance51
        Me.grdResult.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdResult.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.grdResult.Location = New System.Drawing.Point(0, 38)
        Me.grdResult.Name = "grdResult"
        Me.grdResult.Size = New System.Drawing.Size(844, 243)
        Me.grdResult.TabIndex = 7
        '
        'dsGrid
        '
        UltraDataBand1.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2})
        UltraDataBand2.Columns.AddRange(New Object() {UltraDataColumn3, UltraDataColumn4, UltraDataColumn5})
        Me.dsGrid.Band.ChildBands.AddRange(New Object() {UltraDataBand1, UltraDataBand2})
        UltraDataColumn9.DataType = GetType(System.Guid)
        UltraDataColumn15.DataType = GetType(Date)
        UltraDataColumn16.DataType = GetType(Date)
        UltraDataColumn27.DataType = GetType(Date)
        UltraDataColumn30.DataType = GetType(Boolean)
        UltraDataColumn31.DataType = GetType(Date)
        UltraDataColumn32.DataType = GetType(Boolean)
        UltraDataColumn36.DataType = GetType(Date)
        UltraDataColumn38.DataType = GetType(System.Guid)
        UltraDataColumn44.DataType = GetType(Boolean)
        Me.dsGrid.Band.Columns.AddRange(New Object() {UltraDataColumn6, UltraDataColumn7, UltraDataColumn8, UltraDataColumn9, UltraDataColumn10, UltraDataColumn11, UltraDataColumn12, UltraDataColumn13, UltraDataColumn14, UltraDataColumn15, UltraDataColumn16, UltraDataColumn17, UltraDataColumn18, UltraDataColumn19, UltraDataColumn20, UltraDataColumn21, UltraDataColumn22, UltraDataColumn23, UltraDataColumn24, UltraDataColumn25, UltraDataColumn26, UltraDataColumn27, UltraDataColumn28, UltraDataColumn29, UltraDataColumn30, UltraDataColumn31, UltraDataColumn32, UltraDataColumn33, UltraDataColumn34, UltraDataColumn35, UltraDataColumn36, UltraDataColumn37, UltraDataColumn38, UltraDataColumn39, UltraDataColumn40, UltraDataColumn41, UltraDataColumn42, UltraDataColumn43, UltraDataColumn44, UltraDataColumn45})
        Me.dsGrid.Band.Key = "main"
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.MistyRose
        Me.Panel2.Controls.Add(Me.lblDateRangeValue)
        Me.Panel2.Controls.Add(Me.lblDateRange)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(844, 38)
        Me.Panel2.TabIndex = 6
        '
        'lblDateRangeValue
        '
        Me.lblDateRangeValue.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblDateRangeValue.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDateRangeValue.Location = New System.Drawing.Point(195, 0)
        Me.lblDateRangeValue.Name = "lblDateRangeValue"
        Me.lblDateRangeValue.Size = New System.Drawing.Size(649, 38)
        Me.lblDateRangeValue.TabIndex = 1
        Me.lblDateRangeValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblDateRange
        '
        Me.lblDateRange.Dock = System.Windows.Forms.DockStyle.Left
        Me.lblDateRange.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDateRange.Location = New System.Drawing.Point(0, 0)
        Me.lblDateRange.Name = "lblDateRange"
        Me.lblDateRange.Size = New System.Drawing.Size(195, 38)
        Me.lblDateRange.TabIndex = 0
        Me.lblDateRange.Text = "¿ï¨ú¤é´Á:"
        Me.lblDateRange.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'ultraTimelineView1
        '
        Me.ultraTimelineView1.CalendarInfo = Me.ultraCalendarInfo1
        Me.ultraTimelineView1.CalendarLook = Me.ultraCalendarLook1
        Me.ultraTimelineView1.ColumnWidth = 0
        Me.ultraTimelineView1.Location = New System.Drawing.Point(248, 305)
        Me.ultraTimelineView1.Name = "ultraTimelineView1"
        Me.ultraTimelineView1.PrimaryInterval = TimeInterval1
        Me.ultraTimelineView1.Size = New System.Drawing.Size(235, 197)
        Me.ultraTimelineView1.TabIndex = 4
        Me.ultraTimelineView1.Visible = False
        '
        'ultraCalendarInfo1
        '
        Me.ultraCalendarInfo1.AllowAllDayEvents = False
        DayOfWeek1.WorkDayEndTime = New Date(2001, 12, 31, 20, 0, 0, 0)
        DayOfWeek2.WorkDayEndTime = New Date(2001, 12, 31, 20, 0, 0, 0)
        DayOfWeek3.WorkDayEndTime = New Date(2001, 12, 31, 20, 0, 0, 0)
        DayOfWeek4.WorkDayEndTime = New Date(2001, 12, 31, 20, 0, 0, 0)
        DayOfWeek5.WorkDayEndTime = New Date(2001, 12, 31, 20, 0, 0, 0)
        DayOfWeek6.IsWorkDay = True
        DayOfWeek6.WorkDayEndTime = New Date(2001, 12, 31, 20, 0, 0, 0)
        Me.ultraCalendarInfo1.DaysOfWeek.Add(DayOfWeek1)
        Me.ultraCalendarInfo1.DaysOfWeek.Add(DayOfWeek2)
        Me.ultraCalendarInfo1.DaysOfWeek.Add(DayOfWeek3)
        Me.ultraCalendarInfo1.DaysOfWeek.Add(DayOfWeek4)
        Me.ultraCalendarInfo1.DaysOfWeek.Add(DayOfWeek5)
        Me.ultraCalendarInfo1.DaysOfWeek.Add(DayOfWeek6)
        Me.ultraCalendarInfo1.LogicalDayDuration = System.TimeSpan.Parse("16:00:00")
        Me.ultraCalendarInfo1.LogicalDayOffset = System.TimeSpan.Parse("08:00:00")
        Me.ultraCalendarInfo1.TaskDurationWorkingTimePerDay = System.TimeSpan.Parse("00:01:00")
        Me.ultraCalendarInfo1.TaskWorkingHourMode = Infragistics.Win.UltraWinSchedule.TaskWorkingHourMode.AutoAdjust
        '
        'ultraCalendarLook1
        '
        Me.ultraCalendarLook1.ViewStyle = Infragistics.Win.UltraWinSchedule.ViewStyle.Office2007
        '
        'ultraWeekView1
        '
        Me.ultraWeekView1.CalendarInfo = Me.ultraCalendarInfo1
        Me.ultraWeekView1.CalendarLook = Me.ultraCalendarLook1
        Me.ultraWeekView1.Location = New System.Drawing.Point(7, 191)
        Me.ultraWeekView1.Name = "ultraWeekView1"
        Me.ultraWeekView1.Size = New System.Drawing.Size(258, 197)
        Me.ultraWeekView1.TabIndex = 2
        Me.ultraWeekView1.TipStyleActivity = Infragistics.Win.UltraWinSchedule.TipStyleActivity.None
        Me.ultraWeekView1.Visible = False
        '
        'ultraMonthViewSingle1
        '
        Me.ultraMonthViewSingle1.CalendarInfo = Me.ultraCalendarInfo1
        Me.ultraMonthViewSingle1.CalendarLook = Me.ultraCalendarLook1
        Me.ultraMonthViewSingle1.Location = New System.Drawing.Point(367, 188)
        Me.ultraMonthViewSingle1.Name = "ultraMonthViewSingle1"
        Me.ultraMonthViewSingle1.ShowClickToAddIndicator = Infragistics.Win.DefaultableBoolean.[True]
        Me.ultraMonthViewSingle1.ShowOwnerHeader = Infragistics.Win.DefaultableBoolean.[True]
        Me.ultraMonthViewSingle1.Size = New System.Drawing.Size(343, 262)
        Me.ultraMonthViewSingle1.TabIndex = 1
        Me.ultraMonthViewSingle1.TipStyleActivity = Infragistics.Win.UltraWinSchedule.TipStyleActivity.None
        Me.ultraMonthViewSingle1.Visible = False
        Me.ultraMonthViewSingle1.VisibleWeeks = 3
        '
        'ultraDayView1
        '
        Me.ultraDayView1.CalendarInfo = Me.ultraCalendarInfo1
        Me.ultraDayView1.CalendarLook = Me.ultraCalendarLook1
        Me.ultraDayView1.GroupingStyle = Infragistics.Win.UltraWinSchedule.DayViewGroupingStyle.DateWithinOwner
        Me.ultraDayView1.Location = New System.Drawing.Point(416, 510)
        Me.ultraDayView1.Name = "ultraDayView1"
        Me.ultraDayView1.PreferredColumnWidth = 30
        Me.ultraDayView1.PreferredInViewColumnCount = 20
        Me.ultraDayView1.ShowClickToAddIndicator = Infragistics.Win.DefaultableBoolean.[False]
        Me.ultraDayView1.ShowOwnerHeader = Infragistics.Win.DefaultableBoolean.[True]
        Me.ultraDayView1.Size = New System.Drawing.Size(257, 196)
        Me.ultraDayView1.TabIndex = 0
        Me.ultraDayView1.Text = "ultraDayView1"
        Me.ultraDayView1.TimeSlotInterval = Infragistics.Win.UltraWinSchedule.TimeSlotInterval.ThirtyMinutes
        Me.ultraDayView1.Visible = False
        '
        'sptr
        '
        Appearance53.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(207, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.sptr.Appearance = Appearance53
        Me.sptr.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(207, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.sptr.Dock = System.Windows.Forms.DockStyle.Right
        Me.sptr.Location = New System.Drawing.Point(396, 158)
        Me.sptr.Name = "sptr"
        Me.sptr.RestoreExtent = 289
        Me.sptr.Size = New System.Drawing.Size(17, 439)
        Me.sptr.TabIndex = 9
        '
        'Panel5
        '
        Me.Panel5.Controls.Add(Me.grdBBS)
        Me.Panel5.Controls.Add(Me.Panel8)
        Me.Panel5.Controls.Add(Me.Panel6)
        Me.Panel5.Dock = System.Windows.Forms.DockStyle.Right
        Me.Panel5.Location = New System.Drawing.Point(413, 158)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Size = New System.Drawing.Size(500, 439)
        Me.Panel5.TabIndex = 8
        '
        'grdBBS
        '
        Me.grdBBS.DataSource = Me.dsBBS
        Appearance1.BackColor = System.Drawing.Color.White
        Appearance1.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Appearance1.BackGradientStyle = Infragistics.Win.GradientStyle.ForwardDiagonal
        Me.grdBBS.DisplayLayout.Appearance = Appearance1
        UltraGridColumn48.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn48.Header.VisiblePosition = 0
        UltraGridColumn48.Hidden = True
        UltraGridColumn49.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn49.Header.Caption = "¤º®e"
        UltraGridColumn49.Header.VisiblePosition = 4
        UltraGridColumn49.Width = 205
        UltraGridColumn50.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn50.Header.VisiblePosition = 5
        UltraGridColumn50.Hidden = True
        UltraGridColumn51.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn51.Header.Caption = "«Ø¥ß¤H­û"
        UltraGridColumn51.Header.VisiblePosition = 3
        UltraGridColumn51.Width = 54
        UltraGridColumn52.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn52.Format = "MM/dd"
        UltraGridColumn52.Header.Caption = "¤é´Á"
        UltraGridColumn52.Header.VisiblePosition = 1
        UltraGridColumn52.MaskInput = "{LOC}yyyy/mm/dd"
        UltraGridColumn52.Width = 43
        UltraGridColumn53.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn53.Header.Caption = ""
        UltraGridColumn53.Header.VisiblePosition = 2
        UltraGridColumn53.Hidden = True
        UltraGridColumn53.Width = 28
        UltraGridColumn54.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn54.Header.Caption = "¨Ó¦Ü"
        UltraGridColumn54.Header.VisiblePosition = 6
        UltraGridBand4.Columns.AddRange(New Object() {UltraGridColumn48, UltraGridColumn49, UltraGridColumn50, UltraGridColumn51, UltraGridColumn52, UltraGridColumn53, UltraGridColumn54})
        UltraGridBand4.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        UltraGridBand4.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[True]
        UltraGridBand4.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
        Me.grdBBS.DisplayLayout.BandsSerializer.Add(UltraGridBand4)
        Me.grdBBS.DisplayLayout.InterBandSpacing = 10
        Appearance54.BackColor = System.Drawing.Color.Transparent
        Me.grdBBS.DisplayLayout.Override.CardAreaAppearance = Appearance54
        Appearance55.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(249, Byte), Integer))
        Appearance55.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Appearance55.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance55.ForeColor = System.Drawing.Color.Black
        Appearance55.TextHAlignAsString = "Left"
        Appearance55.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        Me.grdBBS.DisplayLayout.Override.HeaderAppearance = Appearance55
        Appearance56.BorderColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Me.grdBBS.DisplayLayout.Override.RowAppearance = Appearance56
        Appearance57.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(249, Byte), Integer))
        Appearance57.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Appearance57.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Me.grdBBS.DisplayLayout.Override.RowSelectorAppearance = Appearance57
        Me.grdBBS.DisplayLayout.Override.RowSelectorWidth = 12
        Me.grdBBS.DisplayLayout.Override.RowSpacingBefore = 2
        Appearance58.BackColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Appearance58.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(249, Byte), Integer))
        Appearance58.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance58.ForeColor = System.Drawing.Color.Black
        Me.grdBBS.DisplayLayout.Override.SelectedRowAppearance = Appearance58
        Me.grdBBS.DisplayLayout.RowConnectorColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Me.grdBBS.DisplayLayout.RowConnectorStyle = Infragistics.Win.UltraWinGrid.RowConnectorStyle.Solid
        Me.grdBBS.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdBBS.Location = New System.Drawing.Point(0, 73)
        Me.grdBBS.Name = "grdBBS"
        Me.grdBBS.Size = New System.Drawing.Size(500, 366)
        Me.grdBBS.TabIndex = 1
        '
        'dsBBS
        '
        UltraDataColumn46.DataType = GetType(System.Guid)
        UltraDataColumn50.DataType = GetType(Date)
        UltraDataColumn51.DataType = GetType(Integer)
        Me.dsBBS.Band.Columns.AddRange(New Object() {UltraDataColumn46, UltraDataColumn47, UltraDataColumn48, UltraDataColumn49, UltraDataColumn50, UltraDataColumn51, UltraDataColumn52})
        '
        'Panel8
        '
        Me.Panel8.Controls.Add(Me.btnAddBBS)
        Me.Panel8.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel8.Location = New System.Drawing.Point(0, 34)
        Me.Panel8.Name = "Panel8"
        Me.Panel8.Size = New System.Drawing.Size(500, 39)
        Me.Panel8.TabIndex = 3
        '
        'btnAddBBS
        '
        Appearance2.TextHAlignAsString = "Center"
        Appearance2.TextVAlignAsString = "Middle"
        Me.btnAddBBS.Appearance = Appearance2
        Me.btnAddBBS.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnAddBBS.Location = New System.Drawing.Point(0, 0)
        Me.btnAddBBS.Name = "btnAddBBS"
        Me.btnAddBBS.Size = New System.Drawing.Size(111, 39)
        Me.btnAddBBS.TabIndex = 3
        Me.btnAddBBS.Text = "·s¼W³Æ§Ñ¿ý"
        '
        'Panel6
        '
        Me.Panel6.BackColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(175, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Panel6.Controls.Add(Me.UltraLabel1)
        Me.Panel6.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel6.Location = New System.Drawing.Point(0, 0)
        Me.Panel6.Name = "Panel6"
        Me.Panel6.Size = New System.Drawing.Size(500, 34)
        Me.Panel6.TabIndex = 0
        '
        'UltraLabel1
        '
        Appearance59.BackColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        Appearance59.ForeColor = System.Drawing.Color.Yellow
        Appearance59.TextHAlignAsString = "Center"
        Appearance59.TextVAlignAsString = "Middle"
        Me.UltraLabel1.Appearance = Appearance59
        Me.UltraLabel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.UltraLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle))
        Me.UltraLabel1.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel1.Name = "UltraLabel1"
        Me.UltraLabel1.Size = New System.Drawing.Size(500, 31)
        Me.UltraLabel1.TabIndex = 0
        Me.UltraLabel1.Text = "³Æ§Ñ¿ý"
        '
        'pnlHeader
        '
        Me.pnlHeader.Controls.Add(Me.Panel9)
        Me.pnlHeader.Controls.Add(Me.ultraMonthViewMulti1)
        Me.pnlHeader.Controls.Add(Me.btnClose)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(913, 158)
        Me.pnlHeader.TabIndex = 10
        '
        'Panel9
        '
        Me.Panel9.Controls.Add(Me.pnlRemark)
        Me.Panel9.Controls.Add(Me.pnlLoading)
        Me.Panel9.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel9.Location = New System.Drawing.Point(348, 0)
        Me.Panel9.Name = "Panel9"
        Me.Panel9.Size = New System.Drawing.Size(565, 158)
        Me.Panel9.TabIndex = 1
        '
        'pnlRemark
        '
        Me.pnlRemark.Controls.Add(Me.txtRemarks)
        Me.pnlRemark.Controls.Add(Me.btnSaveRemark)
        Me.pnlRemark.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlRemark.Location = New System.Drawing.Point(0, 33)
        Me.pnlRemark.Name = "pnlRemark"
        Me.pnlRemark.Size = New System.Drawing.Size(565, 125)
        Me.pnlRemark.TabIndex = 2
        '
        'txtRemarks
        '
        Me.txtRemarks.AcceptsReturn = True
        Appearance60.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
        Me.txtRemarks.Appearance = Appearance60
        Me.txtRemarks.AutoSize = False
        Me.txtRemarks.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
        Me.txtRemarks.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtRemarks.Location = New System.Drawing.Point(0, 28)
        Me.txtRemarks.Multiline = True
        Me.txtRemarks.Name = "txtRemarks"
        Me.txtRemarks.Scrollbars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtRemarks.Size = New System.Drawing.Size(565, 97)
        Me.txtRemarks.TabIndex = 1
        '
        'btnSaveRemark
        '
        Me.btnSaveRemark.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnSaveRemark.Location = New System.Drawing.Point(0, 0)
        Me.btnSaveRemark.Name = "btnSaveRemark"
        Me.btnSaveRemark.Size = New System.Drawing.Size(565, 28)
        Me.btnSaveRemark.TabIndex = 0
        Me.btnSaveRemark.Text = "§ó·s³Æµù"
        Me.btnSaveRemark.Visible = False
        '
        'pnlLoading
        '
        Me.pnlLoading.Controls.Add(Me.pb)
        Me.pnlLoading.Controls.Add(Me.UltraLabel4)
        Me.pnlLoading.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlLoading.Location = New System.Drawing.Point(0, 0)
        Me.pnlLoading.Name = "pnlLoading"
        Me.pnlLoading.Size = New System.Drawing.Size(565, 33)
        Me.pnlLoading.TabIndex = 3
        '
        'pb
        '
        Me.pb.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pb.Location = New System.Drawing.Point(113, 0)
        Me.pb.Margin = New System.Windows.Forms.Padding(4)
        Me.pb.Name = "pb"
        Me.pb.Size = New System.Drawing.Size(452, 33)
        Me.pb.TabIndex = 1
        '
        'UltraLabel4
        '
        Appearance106.BackColor = System.Drawing.Color.Red
        Appearance106.ForeColor = System.Drawing.Color.White
        Appearance106.TextHAlignAsString = "Center"
        Appearance106.TextVAlignAsString = "Middle"
        Me.UltraLabel4.Appearance = Appearance106
        Me.UltraLabel4.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel4.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel4.Name = "UltraLabel4"
        Me.UltraLabel4.Size = New System.Drawing.Size(113, 33)
        Me.UltraLabel4.TabIndex = 0
        Me.UltraLabel4.Text = "¸ü¤J¤¤ ..."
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
        Me.ultraMonthViewMulti1.Size = New System.Drawing.Size(348, 156)
        Me.ultraMonthViewMulti1.TabIndex = 0
        '
        'btnClose
        '
        Me.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btnClose.Location = New System.Drawing.Point(820, 58)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(28, 18)
        Me.btnClose.TabIndex = 7
        Me.btnClose.Text = "close"
        Me.btnClose.UseVisualStyleBackColor = True
        Me.btnClose.Visible = False
        '
        'AppContextMenu
        '
        Me.AppContextMenu.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.AppContextMenu.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.cust, Me.order, Me.mnuCheckOut})
        Me.AppContextMenu.Name = "AppContextMenu"
        Me.AppContextMenu.Size = New System.Drawing.Size(146, 76)
        '
        'cust
        '
        Me.cust.Name = "cust"
        Me.cust.Size = New System.Drawing.Size(145, 24)
        Me.cust.Text = "«È¤á"
        '
        'order
        '
        Me.order.Name = "order"
        Me.order.Size = New System.Drawing.Size(145, 24)
        Me.order.Text = "­q³æ"
        '
        'mnuCheckOut
        '
        Me.mnuCheckOut.Name = "mnuCheckOut"
        Me.mnuCheckOut.Size = New System.Drawing.Size(145, 24)
        Me.mnuCheckOut.Text = "¨ì©±®É¶¡:"
        '
        'UltraDataSource1
        '
        UltraDataColumn57.DataType = GetType(Date)
        UltraDataColumn58.DataType = GetType(Date)
        UltraDataBand3.Columns.AddRange(New Object() {UltraDataColumn53, UltraDataColumn54, UltraDataColumn55, UltraDataColumn56, UltraDataColumn57, UltraDataColumn58, UltraDataColumn59})
        Me.UltraDataSource1.Band.ChildBands.AddRange(New Object() {UltraDataBand3})
        UltraDataColumn61.ReadOnly = Infragistics.Win.DefaultableBoolean.[True]
        Me.UltraDataSource1.Band.Columns.AddRange(New Object() {UltraDataColumn60, UltraDataColumn61, UltraDataColumn62, UltraDataColumn63})
        Me.UltraDataSource1.Band.Key = "doctor"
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
        Me.splitter1.Location = New System.Drawing.Point(237, 67)
        Me.splitter1.Name = "splitter1"
        Me.splitter1.Size = New System.Drawing.Size(5, 599)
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
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Top.Size = New System.Drawing.Size(1157, 67)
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
        ComboBoxTool4.InstanceProps.Width = 59
        TextBoxTool1.InstanceProps.Width = 26
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool19, PopupMenuTool2, ButtonTool5, ButtonTool1, ComboBoxTool4, StateButtonTool22, TextBoxTool1})
        Appearance61.FontData.SizeInPoints = 10.0!
        UltraToolbar1.Settings.Appearance = Appearance61
        UltraToolbar1.Text = "tlbMainMenu"
        UltraToolbar2.DockedColumn = 0
        UltraToolbar2.DockedRow = 1
        ButtonTool18.InstanceProps.IsFirstInGroup = True
        ButtonTool3.InstanceProps.IsFirstInGroup = True
        StateButtonTool4.Checked = True
        StateButtonTool4.InstanceProps.IsFirstInGroup = True
        ComboBoxTool1.InstanceProps.Width = 153
        UltraToolbar2.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool18, ButtonTool2, ButtonTool3, StateButtonTool4, StateButtonTool1, StateButtonTool2, StateButtonTool3, StateButtonTool23, ComboBoxTool1, ButtonTool23})
        Appearance62.FontData.SizeInPoints = 9.0!
        UltraToolbar2.Settings.Appearance = Appearance62
        UltraToolbar2.Text = "tlbMainToolbar"
        Me.ultraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1, UltraToolbar2})
        Appearance63.Image = CType(resources.GetObject("Appearance63.Image"), Object)
        PopupMenuTool5.SharedPropsInternal.AppearancesSmall.Appearance = Appearance63
        PopupMenuTool5.SharedPropsInternal.Caption = "&New"
        PopupMenuTool5.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        PopupMenuTool5.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool7, ButtonTool8, ButtonTool9})
        Appearance64.Image = CType(resources.GetObject("Appearance64.Image"), Object)
        ButtonTool10.SharedPropsInternal.AppearancesSmall.Appearance = Appearance64
        ButtonTool10.SharedPropsInternal.Caption = "&Appointment"
        ButtonTool10.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool10.SharedPropsInternal.ToolTipText = "Add a new Appointment"
        Appearance65.Image = CType(resources.GetObject("Appearance65.Image"), Object)
        ButtonTool11.SharedPropsInternal.AppearancesSmall.Appearance = Appearance65
        ButtonTool11.SharedPropsInternal.Caption = "&Note"
        ButtonTool11.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool11.SharedPropsInternal.ToolTipText = "Add a new Note"
        Appearance66.Image = CType(resources.GetObject("Appearance66.Image"), Object)
        ButtonTool12.SharedPropsInternal.AppearancesSmall.Appearance = Appearance66
        ButtonTool12.SharedPropsInternal.Caption = "&Owner"
        ButtonTool12.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool12.SharedPropsInternal.ToolTipText = "Add a new Owner"
        Appearance67.Image = CType(resources.GetObject("Appearance67.Image"), Object)
        ButtonTool13.SharedPropsInternal.AppearancesSmall.Appearance = Appearance67
        ButtonTool13.SharedPropsInternal.Caption = "Color"
        ButtonTool13.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageOnlyOnToolbars
        ButtonTool13.SharedPropsInternal.ToolTipText = "Calendar Coloring"
        Appearance68.Image = Global.Clinic13.My.Resources.Resources.Appointment
        ButtonTool14.SharedPropsInternal.AppearancesSmall.Appearance = Appearance68
        ButtonTool14.SharedPropsInternal.Caption = "¦C¦L"
        StateButtonTool5.OptionSetKey = "DateButtons"
        Appearance69.Image = CType(resources.GetObject("Appearance69.Image"), Object)
        StateButtonTool5.SharedPropsInternal.AppearancesSmall.Appearance = Appearance69
        StateButtonTool5.SharedPropsInternal.Caption = "¤é"
        StateButtonTool5.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        StateButtonTool6.OptionSetKey = "DateButtons"
        Appearance70.Image = CType(resources.GetObject("Appearance70.Image"), Object)
        StateButtonTool6.SharedPropsInternal.AppearancesSmall.Appearance = Appearance70
        StateButtonTool6.SharedPropsInternal.Caption = "¶g"
        StateButtonTool6.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        StateButtonTool7.Checked = True
        StateButtonTool7.OptionSetKey = "DateButtons"
        Appearance71.Image = CType(resources.GetObject("Appearance71.Image"), Object)
        StateButtonTool7.SharedPropsInternal.AppearancesSmall.Appearance = Appearance71
        StateButtonTool7.SharedPropsInternal.Caption = "¤ë"
        StateButtonTool7.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool15.SharedPropsInternal.Caption = "¤µ¤é"
        ButtonTool15.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.TextOnlyAlways
        StateButtonTool8.OptionSetKey = "DateButtons"
        Appearance72.Image = CType(resources.GetObject("Appearance72.Image"), Object)
        StateButtonTool8.SharedPropsInternal.AppearancesSmall.Appearance = Appearance72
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
        Appearance73.Image = CType(resources.GetObject("Appearance73.Image"), Object)
        ButtonTool16.SharedPropsInternal.AppearancesSmall.Appearance = Appearance73
        ButtonTool16.SharedPropsInternal.Caption = "Edit Owners..."
        ButtonTool16.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ComboBoxTool2.DropDownStyle = Infragistics.Win.DropDownStyle.DropDown
        Appearance74.Image = CType(resources.GetObject("Appearance74.Image"), Object)
        ComboBoxTool2.SharedPropsInternal.AppearancesSmall.Appearance = Appearance74
        ComboBoxTool2.SharedPropsInternal.Caption = "Find an Owner"
        ComboBoxTool2.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ComboBoxTool2.SharedPropsInternal.Width = 150
        ComboBoxTool2.Text = "(Find an Owner)"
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
        Appearance75.Image = CType(resources.GetObject("Appearance75.Image"), Object)
        StateButtonTool21.SharedPropsInternal.AppearancesSmall.Appearance = Appearance75
        StateButtonTool21.SharedPropsInternal.Caption = "®É¶¡¶b"
        StateButtonTool21.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool17.SharedPropsInternal.Caption = "Â÷¶}"
        ButtonTool17.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.TextOnlyAlways
        Appearance76.Image = Global.Clinic13.My.Resources.Resources.Appointment
        ButtonTool21.SharedPropsInternal.AppearancesSmall.Appearance = Appearance76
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
        ButtonTool22.SharedPropsInternal.Caption = "·s¼W±Æµ{"
        ButtonTool22.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.TextOnlyAlways
        ProgressBarTool2.SharedPropsInternal.Caption = "ProgressBarTool1"
        ComboBoxTool3.SharedPropsInternal.Caption = "¸ü¤J°Ï¶¡¤j©ó D-"
        ComboBoxTool3.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.TextOnlyAlways
        ValueListItem6.DataValue = "15"
        ValueListItem6.DisplayText = "15¤Ñ"
        ValueListItem7.CheckState = System.Windows.Forms.CheckState.Checked
        ValueListItem7.DataValue = "30"
        ValueListItem7.DisplayText = "30¤Ñ"
        ValueListItem8.DataValue = "60"
        ValueListItem8.DisplayText = "60¤Ñ"
        ValueListItem9.DataValue = "90"
        ValueListItem9.DisplayText = "90¤Ñ"
        ValueList2.ValueListItems.AddRange(New Infragistics.Win.ValueListItem() {ValueListItem6, ValueListItem7, ValueListItem8, ValueListItem9})
        ComboBoxTool3.ValueList = ValueList2
        ButtonTool20.SharedPropsInternal.Caption = "¹w¬ù±Æµ{¤é³øªí"
        ButtonTool20.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.TextOnlyAlways
        StateButtonTool25.SharedPropsInternal.Caption = "¦Û°Ê§ó·s"
        StateButtonTool25.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.TextOnlyAlways
        ComboBoxTool5.SharedPropsInternal.Caption = "10 ¬í"
        ComboBoxTool5.Text = "10"
        ValueList3.FormatFilteredItems = Infragistics.Win.DefaultableBoolean.[False]
        ValueListItem10.DataValue = 7
        ValueListItem10.DisplayText = "7 ¬í"
        ValueListItem11.DataValue = 10
        ValueListItem11.DisplayText = "10 ¬í"
        ValueListItem12.DataValue = 20
        ValueListItem12.DisplayText = "20 ¬í"
        ValueListItem13.DataValue = 30
        ValueListItem13.DisplayText = "30 ¬í"
        ValueList3.ValueListItems.AddRange(New Infragistics.Win.ValueListItem() {ValueListItem10, ValueListItem11, ValueListItem12, ValueListItem13})
        ComboBoxTool5.ValueList = ValueList3
        TextBoxTool4.SharedPropsInternal.Enabled = False
        Appearance33.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
        ButtonTool24.SharedPropsInternal.AppearancesLarge.Appearance = Appearance33
        Appearance34.BackColor = System.Drawing.Color.LightGreen
        ButtonTool24.SharedPropsInternal.AppearancesSmall.Appearance = Appearance34
        ButtonTool24.SharedPropsInternal.Caption = "¤µ¤Ñ¹w¬ù¤H¼Æ²M³æ"
        ButtonTool24.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.TextOnlyAlways
        Me.ultraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {PopupMenuTool5, ButtonTool10, ButtonTool11, ButtonTool12, ButtonTool13, ButtonTool14, StateButtonTool5, StateButtonTool6, StateButtonTool7, ButtonTool15, StateButtonTool8, PopupMenuTool6, StateButtonTool12, StateButtonTool13, ButtonTool16, ComboBoxTool2, PopupMenuTool8, StateButtonTool17, StateButtonTool18, StateButtonTool19, StateButtonTool20, StateButtonTool21, ButtonTool17, ButtonTool21, StateButtonTool24, LabelTool2, TextBoxTool2, ButtonTool4, TextBoxTool3, ButtonTool6, ButtonTool22, ProgressBarTool2, ComboBoxTool3, ButtonTool20, StateButtonTool25, ComboBoxTool5, TextBoxTool4, ButtonTool24})
        '
        '_frmAppointmentGrouping_Toolbars_Dock_Area_Bottom
        '
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Bottom.Location = New System.Drawing.Point(0, 666)
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Bottom.Name = "_frmAppointmentGrouping_Toolbars_Dock_Area_Bottom"
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Bottom.Size = New System.Drawing.Size(1157, 0)
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.ultraToolbarsManager1
        '
        '_frmAppointmentGrouping_Toolbars_Dock_Area_Left
        '
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Left.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Left.Location = New System.Drawing.Point(0, 67)
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Left.Name = "_frmAppointmentGrouping_Toolbars_Dock_Area_Left"
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Left.Size = New System.Drawing.Size(0, 599)
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Left.ToolbarsManager = Me.ultraToolbarsManager1
        '
        '_frmAppointmentGrouping_Toolbars_Dock_Area_Right
        '
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Right.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Right.Location = New System.Drawing.Point(1157, 67)
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Right.Name = "_frmAppointmentGrouping_Toolbars_Dock_Area_Right"
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Right.Size = New System.Drawing.Size(0, 599)
        Me._frmAppointmentGrouping_Toolbars_Dock_Area_Right.ToolbarsManager = Me.ultraToolbarsManager1
        '
        'pnlLeft
        '
        Me.pnlLeft.BackColor = System.Drawing.Color.White
        Me.pnlLeft.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlLeft.Controls.Add(Me.pnlPropertyGrid)
        Me.pnlLeft.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlLeft.Location = New System.Drawing.Point(0, 67)
        Me.pnlLeft.Name = "pnlLeft"
        Me.pnlLeft.Size = New System.Drawing.Size(237, 599)
        Me.pnlLeft.TabIndex = 7
        '
        'pnlPropertyGrid
        '
        Me.pnlPropertyGrid.Controls.Add(Me.pnlDoctorsList)
        Me.pnlPropertyGrid.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlPropertyGrid.Location = New System.Drawing.Point(0, 0)
        Me.pnlPropertyGrid.Name = "pnlPropertyGrid"
        Me.pnlPropertyGrid.Size = New System.Drawing.Size(235, 597)
        Me.pnlPropertyGrid.TabIndex = 3
        '
        'pnlDoctorsList
        '
        '
        'pnlDoctorsList.ClientArea
        '
        Me.pnlDoctorsList.ClientArea.Controls.Add(Me.grdDoctors)
        Me.pnlDoctorsList.ClientArea.Controls.Add(Me.UltraSplitter1)
        Me.pnlDoctorsList.ClientArea.Controls.Add(Me.Panel1)
        Me.pnlDoctorsList.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlDoctorsList.Location = New System.Drawing.Point(0, 0)
        Me.pnlDoctorsList.Name = "pnlDoctorsList"
        Me.pnlDoctorsList.Size = New System.Drawing.Size(235, 597)
        Me.pnlDoctorsList.TabIndex = 0
        '
        'grdDoctors
        '
        Me.grdDoctors.DataSource = Me.dsDoctors
        UltraGridColumn55.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn55.Header.VisiblePosition = 0
        UltraGridColumn55.Hidden = True
        UltraGridColumn56.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn56.Header.Caption = "©m¦W"
        UltraGridColumn56.Header.VisiblePosition = 2
        UltraGridColumn56.Width = 53
        UltraGridColumn57.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn57.Header.Caption = "Â¾ºÙ"
        UltraGridColumn57.Header.VisiblePosition = 3
        UltraGridColumn58.DataType = GetType(Boolean)
        UltraGridColumn58.Header.Caption = ""
        UltraGridColumn58.Header.VisiblePosition = 1
        UltraGridColumn58.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.CheckBox
        UltraGridColumn58.Width = 24
        UltraGridBand5.Columns.AddRange(New Object() {UltraGridColumn55, UltraGridColumn56, UltraGridColumn57, UltraGridColumn58})
        UltraGridBand5.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[False]
        UltraGridBand5.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
        Me.grdDoctors.DisplayLayout.BandsSerializer.Add(UltraGridBand5)
        Me.grdDoctors.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdDoctors.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!)
        Me.grdDoctors.Location = New System.Drawing.Point(0, 69)
        Me.grdDoctors.Name = "grdDoctors"
        Me.grdDoctors.Size = New System.Drawing.Size(235, 521)
        Me.grdDoctors.TabIndex = 0
        '
        'dsDoctors
        '
        Me.dsDoctors.Band.Columns.AddRange(New Object() {UltraDataColumn64, UltraDataColumn65, UltraDataColumn66})
        '
        'UltraSplitter1
        '
        Me.UltraSplitter1.BackColor = System.Drawing.Color.White
        Me.UltraSplitter1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.UltraSplitter1.Location = New System.Drawing.Point(0, 590)
        Me.UltraSplitter1.Name = "UltraSplitter1"
        Me.UltraSplitter1.RestoreExtent = 196
        Me.UltraSplitter1.Size = New System.Drawing.Size(235, 7)
        Me.UltraSplitter1.TabIndex = 3
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.Panel3)
        Me.Panel1.Controls.Add(Me.pnlDisplayWeeks)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(235, 69)
        Me.Panel1.TabIndex = 0
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.chkAllEmp)
        Me.Panel3.Controls.Add(Me.lblPosType)
        Me.Panel3.Controls.Add(Me.cbxDoctocContaining)
        Me.Panel3.Controls.Add(Me.cbxPosType)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel3.Location = New System.Drawing.Point(0, 33)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(235, 32)
        Me.Panel3.TabIndex = 4
        '
        'chkAllEmp
        '
        Me.chkAllEmp.Dock = System.Windows.Forms.DockStyle.Left
        Me.chkAllEmp.Location = New System.Drawing.Point(14, 0)
        Me.chkAllEmp.Name = "chkAllEmp"
        Me.chkAllEmp.Size = New System.Drawing.Size(57, 32)
        Me.chkAllEmp.TabIndex = 1
        Me.chkAllEmp.Text = "All"
        '
        'lblPosType
        '
        Me.lblPosType.Dock = System.Windows.Forms.DockStyle.Right
        Me.lblPosType.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPosType.Location = New System.Drawing.Point(79, 0)
        Me.lblPosType.Name = "lblPosType"
        Me.lblPosType.Size = New System.Drawing.Size(79, 32)
        Me.lblPosType.TabIndex = 2
        Me.lblPosType.Text = "Äæ¦ì¼Æ:"
        Me.lblPosType.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'cbxDoctocContaining
        '
        Me.cbxDoctocContaining.Dock = System.Windows.Forms.DockStyle.Right
        Me.cbxDoctocContaining.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cbxDoctocContaining.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cbxDoctocContaining.Location = New System.Drawing.Point(158, 0)
        Me.cbxDoctocContaining.Name = "cbxDoctocContaining"
        Me.cbxDoctocContaining.Size = New System.Drawing.Size(77, 26)
        Me.cbxDoctocContaining.TabIndex = 0
        '
        'cbxPosType
        '
        Me.cbxPosType.Dock = System.Windows.Forms.DockStyle.Left
        Me.cbxPosType.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cbxPosType.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cbxPosType.Location = New System.Drawing.Point(0, 0)
        Me.cbxPosType.Name = "cbxPosType"
        Me.cbxPosType.Size = New System.Drawing.Size(14, 26)
        Me.cbxPosType.TabIndex = 0
        Me.cbxPosType.Visible = False
        '
        'pnlDisplayWeeks
        '
        Me.pnlDisplayWeeks.Controls.Add(Me.cbxWeeks)
        Me.pnlDisplayWeeks.Controls.Add(Me.Label1)
        Me.pnlDisplayWeeks.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlDisplayWeeks.Location = New System.Drawing.Point(0, 0)
        Me.pnlDisplayWeeks.Name = "pnlDisplayWeeks"
        Me.pnlDisplayWeeks.Size = New System.Drawing.Size(235, 33)
        Me.pnlDisplayWeeks.TabIndex = 0
        '
        'cbxWeeks
        '
        Me.cbxWeeks.Dock = System.Windows.Forms.DockStyle.Left
        Me.cbxWeeks.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cbxWeeks.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        ValueListItem1.DataValue = 1
        ValueListItem1.DisplayText = "1"
        ValueListItem2.DataValue = 2
        ValueListItem2.DisplayText = "2"
        ValueListItem3.DataValue = 3
        ValueListItem3.DisplayText = "3"
        ValueListItem4.DataValue = 4
        ValueListItem4.DisplayText = "4"
        ValueListItem5.DataValue = 5
        ValueListItem5.DisplayText = "5"
        Me.cbxWeeks.Items.AddRange(New Infragistics.Win.ValueListItem() {ValueListItem1, ValueListItem2, ValueListItem3, ValueListItem4, ValueListItem5})
        Me.cbxWeeks.Location = New System.Drawing.Point(92, 0)
        Me.cbxWeeks.Name = "cbxWeeks"
        Me.cbxWeeks.Size = New System.Drawing.Size(65, 26)
        Me.cbxWeeks.TabIndex = 1
        Me.cbxWeeks.Text = "3"
        '
        'Label1
        '
        Me.Label1.Dock = System.Windows.Forms.DockStyle.Left
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(0, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(92, 33)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Åã¥Ü¶g¼Æ:"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight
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
        'bkLoad
        '
        '
        'bwLoadGrid
        '
        '
        'UltraToolTipManager1
        '
        Me.UltraToolTipManager1.AutoPopDelay = 0
        Me.UltraToolTipManager1.ContainingControl = Me
        Me.UltraToolTipManager1.ToolTipImage = Infragistics.Win.ToolTipImage.Info
        '
        'UltraMessageBoxManager1
        '
        Me.UltraMessageBoxManager1.ContainingControl = Me
        '
        'bwLoadDoctor
        '
        '
        'tm_AutoRefresh
        '
        Me.tm_AutoRefresh.Interval = 1000
        '
        'bwLoadInit
        '
        '
        'bwReloadData
        '
        '
        'bwLoadTipMessage
        '
        '
        'frmAppointment
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(7, 16)
        Me.CancelButton = Me.btnClose
        Me.ClientSize = New System.Drawing.Size(1157, 666)
        Me.Controls.Add(Me.pnlRight)
        Me.Controls.Add(Me.splitter1)
        Me.Controls.Add(Me.pnlLeft)
        Me.Controls.Add(Me._frmAppointmentGrouping_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._frmAppointmentGrouping_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._frmAppointmentGrouping_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me._frmAppointmentGrouping_Toolbars_Dock_Area_Top)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!)
        Me.Name = "frmAppointment"
        Me.ShowIcon = false
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "¹w¬ù/±Æµ{"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.pnlRight.ResumeLayout(false)
        Me.pnlGridList.ResumeLayout(false)
        CType(Me.grdResult,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.dsGrid,System.ComponentModel.ISupportInitialize).EndInit
        Me.Panel2.ResumeLayout(false)
        CType(Me.ultraTimelineView1,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.ultraWeekView1,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.ultraMonthViewSingle1,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.ultraDayView1,System.ComponentModel.ISupportInitialize).EndInit
        Me.Panel5.ResumeLayout(false)
        CType(Me.grdBBS,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.dsBBS,System.ComponentModel.ISupportInitialize).EndInit
        Me.Panel8.ResumeLayout(false)
        Me.Panel6.ResumeLayout(false)
        Me.pnlHeader.ResumeLayout(false)
        Me.Panel9.ResumeLayout(false)
        Me.pnlRemark.ResumeLayout(false)
        CType(Me.txtRemarks,System.ComponentModel.ISupportInitialize).EndInit
        Me.pnlLoading.ResumeLayout(false)
        CType(Me.ultraMonthViewMulti1,System.ComponentModel.ISupportInitialize).EndInit
        Me.AppContextMenu.ResumeLayout(false)
        CType(Me.UltraDataSource1,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.ultraToolbarsManager1,System.ComponentModel.ISupportInitialize).EndInit
        Me.pnlLeft.ResumeLayout(false)
        Me.pnlPropertyGrid.ResumeLayout(false)
        Me.pnlDoctorsList.ClientArea.ResumeLayout(false)
        Me.pnlDoctorsList.ResumeLayout(false)
        CType(Me.grdDoctors,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.dsDoctors,System.ComponentModel.ISupportInitialize).EndInit
        Me.Panel1.ResumeLayout(false)
        Me.Panel3.ResumeLayout(false)
        Me.Panel3.PerformLayout
        CType(Me.chkAllEmp,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.cbxDoctocContaining,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.cbxPosType,System.ComponentModel.ISupportInitialize).EndInit
        Me.pnlDisplayWeeks.ResumeLayout(false)
        Me.pnlDisplayWeeks.PerformLayout
        CType(Me.cbxWeeks,System.ComponentModel.ISupportInitialize).EndInit
        Me.ResumeLayout(false)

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
            Case "¤µ¤Ñ¹w¬ù¤H¼Æ²M³æ"
                Dim frm As New frmDailyAppointmentsGrid
                frm.appointmentLst = AppointmentLst
                frm.scheduleDay = Me.ultraCalendarInfo1.GetDay(DateTime.Today, True)
                frm.ShowDialog(Me)
            Case "mnuAutoRefresh"
                AutoFreshCheck()
            Case "mnuDailyReport"
                Dim frm As New frmDailyReport
                frm.ShowDialog()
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
                    If (e.Tool.Key = "WorkWeek") Then
                        Me.SelectWorkWeek(_date)
                    Else
                        '	For 'Day', clear the SelectedDateRanges collection,
                        '	and reset it to contain only the current day
                        Me.SelectActiveDay()
                    End If

                    Me.ultraDayView1.Dock = DockStyle.Fill
                    Me.ultraDayView1.Visible = True

                    For Each item In AllDoctorLst
                        item.Visible = True
                    Next
                    LoadDoctorList()

                    For Each item As Owner In ultraCalendarInfo1.Owners
                        If Not item.IsUnassigned Then
                            item.Visible = True
                        End If
                    Next
                Else
                    Me.SelectActiveDay()

                    If (e.Tool.Key = "Week") Then
                        Me.ultraWeekView1.Dock = DockStyle.Fill
                        Me.ultraWeekView1.Visible = True
                    Else
                        If (e.Tool.Key = "Month") Then
                            Me.ultraMonthViewSingle1.Dock = DockStyle.Fill
                            Me.ultraMonthViewSingle1.Visible = True
                        Else
                            If (e.Tool.Key = "Timeline") Then
                                Me.ultraTimelineView1.Dock = DockStyle.Fill
                                Me.ultraTimelineView1.Visible = True
                            ElseIf e.Tool.Key = "mnuGrid" Then
                                UpdateGridTable()

                                pnlGridList.Dock = DockStyle.Fill
                                pnlGridList.Visible = True
                            End If
                        End If
                    End If

                    Dim emp_id As String = ""
                    For Each item In AllDoctorLst
                        emp_id = item.emp_id
                        item.Visible = AppointmentLst.Where(Function(pp) pp.emp_id = emp_id).Any
                    Next
                    LoadDoctorList()
                    For Each item As Owner In ultraCalendarInfo1.Owners
                        Dim emp = AllDoctorLst.Where(Function(p) p.emp_id = item.Key).FirstOrDefault
                        If emp IsNot Nothing Then
                            If item.Visible <> emp.Visible Then
                                item.Visible = emp.Visible
                            End If
                        End If
                    Next
                End If
            Case "menuMain_File_Exit"
                Me.Close()
            Case "menuMain_View_Standard"
                Me.ultraToolbarsManager1.Style = ToolbarStyle.OfficeXP
                Me.ultraCalendarLook1.ViewStyle = Infragistics.Win.UltraWinSchedule.ViewStyle.Standard
                Me.ultraMonthViewMulti1.BorderStyle = UIElementBorderStyle.None
                Me.UpdateColors()
            Case "menuMain_View_Office2003"
                Me.ultraToolbarsManager1.Style = ToolbarStyle.Office2003
                Me.ultraCalendarLook1.ViewStyle = Infragistics.Win.UltraWinSchedule.ViewStyle.Office2003
                Me.ultraMonthViewMulti1.BorderStyle = UIElementBorderStyle.Default
                Me.UpdateColors()
            Case "menuMain_View_VisualStudio2005"
                Me.ultraToolbarsManager1.Style = ToolbarStyle.VisualStudio2005
                Me.ultraCalendarLook1.ViewStyle = Infragistics.Win.UltraWinSchedule.ViewStyle.VisualStudio2005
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
                Me.ultraCalendarLook1.ViewStyle = Infragistics.Win.UltraWinSchedule.ViewStyle.Office2007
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
            Case "mnuAddPointment"
                Dim frm As New frmAssignSteps
                frm.ShowDialog()
                If Not bkLoad.IsBusy Then
                    'bkLoad.RunWorkerAsync()
                    ReloadData()
                    'LoadBindingData()
                    'SetAppointmentBindings()

                    'LoadAppointmentColor()
                End If
        End Select
    End Sub

    Sub LoadAppointmentColor()
        For Each app In ultraCalendarInfo1.Appointments
            Dim obj = AppointmentLst.Where(Function(p) p.pkey = app.DataKey).FirstOrDefault
            If obj IsNot Nothing Then
                Dim eventName As String = obj.event_name
                app.Appearance.BackColor = GetEventColor(eventName)
                If obj.CheckOut.HasValue AndAlso obj.CheckOut = True Then
                    app.Appearance.FontData.Bold = DefaultableBoolean.True
                Else
                    app.Appearance.FontData.Bold = DefaultableBoolean.False
                End If
                app.Tag = obj
            End If
        Next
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
        If ultraCalendarInfo1.SelectedDateRanges.Count > 0 Then
            Dim dte As Date = ultraCalendarInfo1.SelectedDateRanges(0).StartDate
            lblDateRangeValue.Text = dte.ToShortDateString
            If Not bwLoadGrid.IsBusy Then
                If Not bwLoadGrid.IsBusy Then
                    bwLoadGrid.RunWorkerAsync(dte)
                End If
            End If
        End If
    End Sub

    Sub Tool_AddNew()
        '·s¼W¹w¬ù±Æµ{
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
    ''' ²£¥Í±Æµ{¬ù
    ''' </summary>
    ''' <remarks></remarks>
    Function OpenAppointmentEditor(ByVal formMode As BeautyBase.Factory.enuFormMode, Optional ByVal existingAppointment As Appointment = Nothing) As FrmAppointmentEditor
        Dim assignedDoctor As Owner = Nothing
        Dim appointmentObj As Appointment = Nothing

        '¨ú±oAppointmentª«¥ó
        Select Case formMode
            Case Factory.enuFormMode.Create
                '¨ú±o«ü©wÂå¥Í
                If String.IsNullOrEmpty(currentSelectedDoctor) Then
                    Dim frmEmp As New Selectors.frmSelectEmp
                    frmEmp.specifiedPosition = 1 '«ü©wÂå¥Í¸s
                    If frmEmp.ShowDialog = Windows.Forms.DialogResult.OK Then
                        Dim empObj As empp010 = frmEmp.returnEMP
                        currentSelectedDoctor = empObj.emp_id
                    Else
                        If appointmentObj IsNot Nothing Then
                            ultraCalendarInfo1.Appointments.Remove(appointmentObj)
                        End If
                        'MessageBox.Show("½Ð¥ý¿ï¾Ü«ü©wÂå¥Í", "·s¼W¹w¬ù±Æµ{´£¥Ü", MessageBoxButtons.OK)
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
            Case Factory.enuFormMode.Edit
                appointmentObj = existingAppointment
                assignedDoctor = existingAppointment.Owner
        End Select


        '¨ú±o«È¤á­q³æ
        Dim strOrder_Num As String = ""
        Dim ord_Item As ord010_item = Nothing
        Dim ord_header As ord010 = Nothing
        Dim is_new_cust As Boolean = False
        Dim cst As customer = Nothing
        If String.IsNullOrEmpty(CType(ultraToolbarsManager1.Tools("mnuCustName"), TextBoxTool).Text & "") Then
            Using frmSelect As New Selectors.frmSelectCustomer
                frmSelect.targetValue = Selectors.frmSelectCustomer.enuTargetValue.Order_Num
                If frmSelect.ShowDialog = Windows.Forms.DialogResult.OK Then
                    ord_header = frmSelect.orderHeader
                    cst = frmSelect.returnCustomer
                    If frmSelect.targetValue = Selectors.frmSelectCustomer.enuTargetValue.NewCustomer Then
                        appointmentObj.Subject = "©m¦W: " & frmSelect.cust_name
                        is_new_cust = True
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
                        appointmentObj.Subject = String.Format("©m¦W:{0}{4}{1}" & vbCrLf & "Ápµ¸¹q¸Ü: {2}" & vbCrLf & "¥Í¤é: {3}", cst.cust_name, IIf(Not String.IsNullOrEmpty(strOrderItem), vbCrLf & "Àøµ{¶µ¥Ø: " & strOrderItem, ""), cst.phone_mobile, Factory.ConvertDateToTwnDate(cst.birthday), IIf(Not String.IsNullOrEmpty(strOrder_Num), vbCrLf & "­q³æ½s¸¹: " & strOrder_Num, ""))
                    End If

                Else
                    CType(ultraToolbarsManager1.Tools("mnuCustID"), TextBoxTool).Text = String.Empty
                    CType(ultraToolbarsManager1.Tools("mnuCustID"), TextBoxTool).Tag = Nothing
                    CType(ultraToolbarsManager1.Tools("mnuCustName"), TextBoxTool).Text = String.Empty
                    'MessageBox.Show("¦b«ü©w¹w¬ù±Æµ{«e, ½Ð¥ý«ü©w«È¤á", "·s¼W¹w¬ù±Æµ{´£¥Ü", MessageBoxButtons.OK)
                    'ultraCalendarInfo1.Appointments.Remove(appointmentObj)
                    Return Nothing
                End If
            End Using
        Else
            If formMode = Factory.enuFormMode.Edit Then
                cst = CType(ultraToolbarsManager1.Tools("mnuCustID"), TextBoxTool).Tag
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
                        cst = frmSelect.returnCustomer
                        If frmSelect.targetValue = Selectors.frmSelectCustomer.enuTargetValue.NewCustomer Then
                            Dim strCustName As String = frmSelect.cust_name
                            appointmentObj.Subject = String.Format("©m¦W:{0}", strCustName)
                            CType(ultraToolbarsManager1.Tools("mnuCustID"), TextBoxTool).Tag = Nothing
                            is_new_cust = True
                        Else
                            cst = frmSelect.returnCustomer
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
                                appointmentObj.Subject = String.Format("©m¦W:{0}{4}{1}" & vbCrLf & "Ápµ¸¹q¸Ü: {2}" & vbCrLf & "¥Í¤é: {3}", cst.cust_name, IIf(Not String.IsNullOrEmpty(strOrderItem), vbCrLf & "Àøµ{¶µ¥Ø: " & strOrderItem, ""), cst.phone_mobile, Factory.ConvertDateToTwnDate(cst.birthday), IIf(Not String.IsNullOrEmpty(strOrder_Num), vbCrLf & "­q³æ½s¸¹: " & strOrder_Num, ""))
                            ElseIf Not String.IsNullOrEmpty(frmSelect.cust_name) Then
                                Dim strCustName As String = frmSelect.cust_name
                                appointmentObj.Subject = String.Format("©m¦W:{0}", strCustName)
                            End If
                        End If
                    Else
                        CType(ultraToolbarsManager1.Tools("mnuCustID"), TextBoxTool).Text = String.Empty
                        CType(ultraToolbarsManager1.Tools("mnuCustID"), TextBoxTool).Tag = Nothing
                        CType(ultraToolbarsManager1.Tools("mnuCustName"), TextBoxTool).Text = String.Empty
                        If frmSelect.targetValue = Selectors.frmSelectCustomer.enuTargetValue.NewCustomer Then
                            Dim strCustName As String = frmSelect.cust_name
                            appointmentObj.Subject = String.Format("©m¦W:{0}", strCustName)
                            is_new_cust = True
                        Else
                            cst = frmSelect.returnCustomer
                            appointmentObj.Location = ""

                            Dim strOrderItem As String = ""
                            If frmSelect.orderItem IsNot Nothing Then
                                strOrder_Num = frmSelect.orderItem.order_num
                                strOrderItem = String.Format("{0}/{1}/{2}", frmSelect.orderItem.master_name, frmSelect.orderItem.item_name, frmSelect.orderItem.detail_name)
                            End If
                            appointmentObj.Subject = String.Format("©m¦W:{0}{4}{1}" & vbCrLf & "Ápµ¸¹q¸Ü: {2}" & vbCrLf & "¥Í¤é: {3}", cst.cust_name, IIf(Not String.IsNullOrEmpty(strOrderItem), vbCrLf & "Àøµ{¶µ¥Ø: " & strOrderItem, ""), cst.phone_mobile, Factory.ConvertDateToTwnDate(cst.birthday), IIf(Not String.IsNullOrEmpty(strOrder_Num), vbCrLf & "­q³æ½s¸¹: " & strOrder_Num, ""))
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
        If Not is_new_cust Then
            AppEditor.currentCustomer = cst
        End If

        Return AppEditor
    End Function

    Dim AppointmentLst As List(Of BeautyDAL.appointmentB)
    Dim DoctorLst As List(Of v_Doctor)
    Dim AllDoctorLst As List(Of empp010) ' v_Doctor)

    Sub LoadPosType()
        cbxPosType.DataSource = LookupFactory.GetSchedulePositionType()
        cbxPosType.DisplayMember = "position"
        cbxPosType.ValueMember = "position_id"
    End Sub
    Dim dDays As Integer = 60
    Sub InitLoad()
        LookupFactory.LoadSysColors()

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
        cbxDoctocContaining.Value = 5
        'LoadBindingData()

        'dtpEndDate.Value = Date.Today
        'dtpStartDate.Value = Date.Today 'Date.Today.AddMonths(-1)


        LoadBBS()
        pnlLeft.Visible = True

        'If Not bkLoad.IsBusy Then
        '    pb.ShowProgressBar()
        '    bkLoad.RunWorkerAsync()
        'End If
        ReloadData(True)
        AutoFreshCheck()
    End Sub

    Sub LoadDoctorList()
        'AllDoctorLst = Emp.GetAllEmployees() ' ScheduleFactory.GetDoctors(0)
        Try
            dsDoctors.Rows.Clear()
            dsDoctors.Rows.SetCount(AllDoctorLst.Count)
            For i As Integer = 0 To AllDoctorLst.Count - 1
                Dim dr = grdDoctors.Rows(i)
                dr.Cells("emp_id").Value = AllDoctorLst(i).emp_id
                dr.Cells("emp_name").Value = AllDoctorLst(i).emp_name
                dr.Cells("position").Value = AllDoctorLst(i).positionList
                dr.Cells("chkemp").Value = AllDoctorLst(i).Visible
                dr.Update()
                'If Not AllDoctorLst(i).Visible Then
                '    chkAllEmp.Checked = False
                'End If
            Next

        Catch ex As Exception

        End Try
    End Sub

    Sub LoadDoctors()

        'AllDoctorLst = Emp.GetAllEmployees() ' ScheduleFactory.GetDoctors(0)
    End Sub

    Sub LoadBindingData()
    End Sub

    Sub AutoFreshCheck()
        If CType(ultraToolbarsManager1.Tools("mnuAutoRefresh"), StateButtonTool).Checked Then
            intSec = 0
            Dim sec As Integer = CType(ultraToolbarsManager1.Tools("mnuTimer"), ComboBoxTool).Value
            CType(ultraToolbarsManager1.Tools("mnuSec"), TextBoxTool).Text = sec

            tm_AutoRefresh.Enabled = True
            tm_AutoRefresh.Start()
        Else
            tm_AutoRefresh.Enabled = False
        End If

    End Sub
    ' Handles the Form's 'Load' event
    Dim loadingbar As New frmLoadingData
    Private Sub frmAppointmentGrouping_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            loadingbar.ShowLoadingBar()
            If Not bwLoadInit.IsBusy Then
                bwLoadInit.RunWorkerAsync()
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
        'pnlRemark.Visible = False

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

            Case Infragistics.Win.UltraWinSchedule.ViewStyle.Standard

                Me.splitter1.BackColor = SystemColors.Control
                'labelAppearance.BackColor = SystemColors.Control
                'labelAppearance.BackGradientStyle = Infragistics.Win.GradientStyle.None
                'labelAppearance.ForeColor = SystemColors.WindowText

            Case Infragistics.Win.UltraWinSchedule.ViewStyle.Office2003

                Me.splitter1.BackColor = Office2003Colors.ToolbarGradientLight
                'labelAppearance.BackColor = System.Drawing.Color.FromArgb(89, 135, 214)
                'labelAppearance.BackColor2 = System.Drawing.Color.FromArgb(7, 59, 150)
                'labelAppearance.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
                'labelAppearance.ForeColor = System.Drawing.Color.White

            Case Infragistics.Win.UltraWinSchedule.ViewStyle.VisualStudio2005
                Me.splitter1.BackColor = VisualStudio2005ColorTable.Colors.ToolbarGradientLight
                'labelAppearance.BackColor = VisualStudio2005ColorTable.Colors.ToolbarGradientLight
                'labelAppearance.BackColor2 = VisualStudio2005ColorTable.Colors.ToolbarGradientDark
                'labelAppearance.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
                'labelAppearance.ForeColor = SystemColors.WindowText

            Case Infragistics.Win.UltraWinSchedule.ViewStyle.Office2007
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

                Case Infragistics.Win.UltraWinSchedule.ViewStyle.Office2003, Infragistics.Win.UltraWinSchedule.ViewStyle.VisualStudio2005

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

        For Each app In AppointmentLst '.Where(Function(p) drLst.Contains(p.emp_id)).ToList()
            app.Subject = String.Format("{0}({1})", app.emp_name, app.cust_name)
        Next
        ' DataSource & DataMember
        Me.ultraCalendarInfo1.DataBindingsForAppointments.SetDataBinding(AppointmentLst, Nothing)
        Me.ultraCalendarInfo1.DataBindingsForAppointments.BindingContextControl = Me
        Me.ultraCalendarInfo1.DataBindingsForAppointments.SubjectMember = "Subject"
        Me.ultraCalendarInfo1.DataBindingsForAppointments.StartDateTimeMember = "StartDateTime"
        Me.ultraCalendarInfo1.DataBindingsForAppointments.EndDateTimeMember = "EndDateTime"
        Me.ultraCalendarInfo1.DataBindingsForAppointments.OwnerKeyMember = "emp_id"
        Me.ultraCalendarInfo1.DataBindingsForAppointments.DataKeyMember = "pkey"


        'Me.ultraCalendarInfo1.DataBindingsForAppointments.DescriptionMember = "Description"
        'Me.ultraCalendarInfo1.DataBindingsForAppointments.AllDayEventMember = "AllDayEvent"
        'Me.ultraCalendarInfo1.DataBindingsForAppointments.ReminderEnabledMember = "ReminderEnabled"
        'Me.ultraCalendarInfo1.DataBindingsForAppointments.OriginalStartDateTimeMember = "OriginalStartDateTime"






        ' Set the BindingContextControl so the component will use the same context
        ' that the grid and any other controls on the form are using. 


        ' Basic Appointment properties

        'Me.ultraCalendarInfo1.DataBindingsForAppointments.ReminderIntervalMember = "ReminderInterval"
        'Me.ultraCalendarInfo1.DataBindingsForAppointments.ReminderUnitsMember = "ReminderUnits"

        'Properties when imports owners


        'Properties when imports recurring appointments. 
        'Me.ultraCalendarInfo1.DataBindingsForAppointments.RecurrenceIdMember = "RecurrenceId"
        'Me.ultraCalendarInfo1.DataBindingsForAppointments.RecurrenceMember = "Recurrence"



        'All other properties
        'Me.ultraCalendarInfo1.DataBindingsForAppointments.AllPropertiesMember = "AllProperties"

    End Sub

#End Region

#Region " SetDoctorsBindings "
    'Set the Data Bindings for Owners
    Private Sub SetDoctorsBindings()
        Me.ultraCalendarInfo1.DataBindingsForOwners.SetDataBinding(AllDoctorLst, Nothing)
        Me.ultraCalendarInfo1.DataBindingsForOwners.BindingContextControl = Me
        Me.ultraCalendarInfo1.DataBindingsForOwners.KeyMember = "emp_id"
        Me.ultraCalendarInfo1.DataBindingsForOwners.NameMember = "emp_name"
        Me.ultraCalendarInfo1.DataBindingsForOwners.EmailAddressMember = "email"
        Me.ultraCalendarInfo1.DataBindingsForOwners.VisibleMember = "Visible"

        'Me.ultraCalendarInfo1.Owners.Add("¦^¶E", "¦^¶E")
        'Me.ultraCalendarInfo1.Owners.Add("«È¶D", "«È¶D")
        'Me.ultraCalendarInfo1.Owners.Add("¿Ô¸ß", "¿Ô¸ß")
        'Me.ultraCalendarInfo1.Owners.Add("Àøµ{", "Àøµ{")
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
        If e.Appointment IsNot Nothing AndAlso Not e.Appointment.IsSelected Then
            Exit Sub
        End If

        Dim obj As appointmentB = Nothing
        Dim frmEditor As FrmAppointmentEditor
        If e.IsExistingAppointment Then
            obj = AppointmentLst.Where(Function(p) p.pkey = e.Appointment.DataKey).FirstOrDefault
            If obj IsNot Nothing Then
                If obj.SignIn.HasValue AndAlso obj.SignIn = True Then
                    MessageBox.Show("¹w¬ù±Æµ{¤w½T»{" & vbCrLf & "µLªk§@­×§ï", "±Æµ{½s¿è´£¥Ü")
                    Exit Sub
                ElseIf obj.cust_id = "HOLIDAY" Then
                    MessageBox.Show("µLªk¦b¹w¬ù±Æµ{½s¿è[¥ð°²±Æµ{]", "±Æµ{½s¿è´£¥Ü")
                    Exit Sub
                End If
            End If
            If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_modify, True) Then
                Exit Sub
            End If

            Dim pkey As Guid = e.Appointment.DataKey
            Dim lst = AppointmentLst.Where(Function(p) p.pkey = pkey).FirstOrDefault
            If lst IsNot Nothing Then
                CType(ultraToolbarsManager1.Tools("mnuCustID"), TextBoxTool).Text = lst.cust_id
                If String.IsNullOrEmpty(lst.cust_name & "") Then
                    For Each item In lst.Subject.Split(vbCrLf)
                        If item.Contains("©m¦W") Then
                            lst.cust_name = item.Replace("©m¦W", "").Replace(":", "").Replace(Chr(10), "").Trim()
                            If Not item.Contains("©m¦W:") Then
                                lst.Subject = lst.Subject.Replace("©m¦W", "©m¦W:")
                                e.Appointment.Subject = lst.Subject
                            End If
                            Exit For
                        End If
                    Next
                Else
                    If lst.Subject.Contains("©m¦W") AndAlso Not lst.Subject.Contains("©m¦W:") Then
                        lst.Subject = lst.Subject.Replace("©m¦W", "©m¦W:")
                        e.Appointment.Subject = lst.Subject
                    End If
                End If
                CType(ultraToolbarsManager1.Tools("mnuCustName"), TextBoxTool).Text = lst.cust_name
                Dim cst As customer = CustFactory.instance.GetCustomer(lst.cust_id)
                CType(ultraToolbarsManager1.Tools("mnuCustID"), TextBoxTool).Tag = cst
                If lst.emp_id Is Nothing Then
                    lst.emp_id = e.Appointment.Owner.Key
                End If
                e.Appointment.Tag = lst
            End If

            'e.Appointment.Tag
            frmEditor = OpenAppointmentEditor(Factory.enuFormMode.Edit, e.Appointment)
        Else
            frmEditor = OpenAppointmentEditor(Factory.enuFormMode.Create)
        End If
        If frmEditor IsNot Nothing AndAlso frmEditor.ShowDialog() = Windows.Forms.DialogResult.OK Then
            e.Appointment.Subject = frmEditor.appointmentObj.Subject
            If obj IsNot Nothing Then
                obj.Subject = e.Appointment.Subject
            End If

            If frmEditor.currentFormMode = Factory.enuFormMode.Delete Then

                Dim strMsg As String = ""
                strMsg = vbCrLf & "±Æµ{¨Æ¥ó: " & frmEditor.appObj.event_name
                strMsg &= vbCrLf & "³æ¸¹: " & frmEditor.appointmentObj.Location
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

    Private Sub UltraGrid1_BeforeRowExpanded(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CancelableRowEventArgs)
        'UltraDataSource1.Rows(e.Row.Index).GetChildRows("appointment").SetCount(AppointmentLst.Count)
    End Sub

    Private Sub lvDoctors_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim strEmpID As String = ""

        'If lvDoctors.Items(e.Item.Index).SubItems.Count > 0 Then
        '    strEmpID = lvDoctors.Items(e.Item.Index).SubItems(1).Text
        '    For Each item As Owner In ultraCalendarInfo1.Owners
        '        If item.Key = strEmpID Then
        '            If lvDoctors.Items(e.Item.Index).Checked Then
        '                item.Visible = True
        '            Else
        '                item.Visible = False
        '            End If
        '            Exit For
        '        End If
        '    Next
        'End If
    End Sub

    Private Sub lvDoctors_ItemChecked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.ItemCheckedEventArgs)
        'Dim strEmpID As String = ""
        'If lvDoctors.Items(e.Item.Index).SubItems.Count > 0 Then
        '    strEmpID = lvDoctors.Items(e.Item.Index).SubItems(1).Text
        '    For Each item As Owner In ultraCalendarInfo1.Owners
        '        If item.Key = strEmpID Then
        '            If lvDoctors.Items(e.Item.Index).Checked Then
        '                item.Visible = True
        '            Else
        '                item.Visible = False
        '            End If
        '            Exit For
        '        End If
        '    Next
        'End If
    End Sub

    Private Sub ultraGrid1_DoubleClickRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs)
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

    Private Sub lvDoctors_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'If lvDoctors.SelectedIndices.Count > 0 Then
        '    currentSelectedDoctor = lvDoctors.SelectedItems(0).SubItems(1).Text
        'End If

    End Sub


    Private Sub ultraGrid1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
    End Sub

    Private Sub ultraGrid1_AfterRowActivate(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'If ultraGrid1.ActiveRow.ParentRow Is Nothing Then
        '    currentSelectedDoctor = ultraGrid1.ActiveRow.Cells(0).Text
        'Else
        '    currentSelectedDoctor = ultraGrid1.ActiveRow.ParentRow.Cells(0).Text
        'End If
    End Sub

    Private Sub ultraGrid1_InitializeLayout(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.InitializeLayoutEventArgs)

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
        Dim pkey As Guid = app.DataKey
        Dim appObj = appointmentLst.Where(Function(p) p.pkey = pkey).FirstOrDefault
        If appObj IsNot Nothing Then
            With appObj
                .emp_id = app.OwnerKey
                'Dim cust = AppointmentLst.Where(Function(p) p.pkey = app.DataKey).FirstOrDefault
                'If cust IsNot Nothing Then
                '    .cust_id = cust.cust_id
                '    .cust_name = cust.cust_name
                'End If

                'Dim origApp = BeautyBase.ScheduleFactory.GetAppointmentByPkey(appObj.pkey)
                '.Description = app.Description
                '.Subject = app.Subject
                .StartDateTime = app.StartDateTime
                .EndDateTime = app.EndDateTime
                .UpdateId = CurrentUser.instance.LoginInfo.emp_id
                .UpdateDate = DateTime.Now()
            End With
            ScheduleFactory.UpdateAppointment(appObj)
        End If
    End Sub

    Private Sub ultraDayView1_BeforeAppointmentsDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinSchedule.BeforeAppointmentsDeletedEventArgs) Handles ultraDayView1.BeforeAppointmentsDeleted
        e.DisplayPromptMsg = False

        If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_delete, True) Then
            e.Cancel = True
            Exit Sub
        End If

        If MessageBox.Show("§A½T©w­n§R°£³o­Ó±Æµ{?", "§R°£±Æµ{Äµ§i", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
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
        ''pnlRemark.Visible = False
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

    Private Sub printPreviewDialog1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles printPreviewDialog1.Load

    End Sub

    Private Sub ultraCalendarInfo1_BeforeAppointmentRemoved(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinSchedule.CancelableAppointmentEventArgs) Handles ultraCalendarInfo1.BeforeAppointmentRemoved
        Dim obj = AppointmentLst.Where(Function(p) p.pkey = e.Appointment.DataKey).FirstOrDefault
        If obj IsNot Nothing Then
            If obj.SignIn.HasValue AndAlso obj.SignIn = True Then
                e.Cancel = True
                MessageBox.Show("¹w¬ù¤w½T»{" & vbCrLf & "¤£¥i§R°£", "¨t²ÎÄµ§i")
                Exit Sub
            ElseIf obj.cust_id = "HOLIDAY" Then
                e.Cancel = True
                BeautyBase.Factory.ShowBalloonTip("µLªk¦b¹w¬ù±Æµ{§R°£¥ð°²±Æµ{", "±Æµ{§R°£´£¥Ü")
                Exit Sub
            End If
        End If
        Dim emp_id As String = e.Appointment.Owner.Key

        If MessageBox.Show("§A½T©w­n§R°£³o­Ó±Æµ{?", "§R°£±Æµ{Äµ§i", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
            e.Cancel = True
            Exit Sub
        End If
        If obj.event_name = "Àøµ{" Then
            BeautyBase.ScheduleFactory.UpdateTherapyLog("R", obj)
        End If

        ScheduleFactory.DeleteAppoint(e.Appointment.DataKey)
        AppointmentLst.Remove(obj)
    End Sub


    Private Sub ultraDayView1_BeforeAppointmentsMoved(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinSchedule.CancelableAppointmentsEventArgs) Handles ultraDayView1.BeforeAppointmentsMoved
        If e.Appointments.Count > 0 Then
            Dim emp_id As String = e.Appointments(0).Owner.Key
            Dim appObj = AppointmentLst.Where(Function(p) p.pkey = e.Appointments(0).DataKey).FirstOrDefault
            If appObj IsNot Nothing AndAlso appObj.cust_id = "HOLIDAY" Then
                MessageBox.Show("µLªk¦b¹w¬ù±Æµ{²¾°Ê[¥ð°²±Æµ{®É°Ï]", "®É°Ï²¾°Ê´£¥Ü")
                e.Cancel = True
                Exit Sub
            End If
        End If
    End Sub

    Private Sub ultraDayView1_BeforeAppointmentResized(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinSchedule.BeforeAppointmentResizedEventArgs) Handles ultraDayView1.BeforeAppointmentResized
        Dim emp_id As String = e.Appointment.Owner.Key
        Dim appObj = AppointmentLst.Where(Function(p) p.pkey = e.Appointment.DataKey).FirstOrDefault
        If appObj IsNot Nothing AndAlso appObj.cust_id = "HOLIDAY" Then
            MessageBox.Show("µLªk¦b¹w¬ù±Æµ{ÅÜ°Ê[¥ð°²±Æµ{®É°Ï]¤j¤p", "®É°ÏÅÜ°Ê´£¥Ü")
            e.Cancel = True
            Exit Sub
        End If
    End Sub

    Private Sub ultraWeekView1_AppointmentsDragging(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinSchedule.AppointmentsDraggingEventArgs) Handles ultraWeekView1.AppointmentsDragging
        If e.Appointments.Count > 0 Then
            Dim emp_id As String = e.Appointments(0).Owner.Key
            Dim appObj = AppointmentLst.Where(Function(p) p.pkey = e.Appointments(0).DataKey).FirstOrDefault
            If appObj IsNot Nothing AndAlso appObj.cust_id = "HOLIDAY" Then
                MessageBox.Show("µLªk¦b¹w¬ù±Æµ{²¾°Ê[¥ð°²±Æµ{®É°Ï]", "®É°Ï²¾°Ê´£¥Ü")
                e.Cancel = True
                Exit Sub
            End If
        End If
    End Sub

    Private Sub ultraMonthViewSingle1_AppointmentsDragging(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinSchedule.AppointmentsDraggingEventArgs) Handles ultraMonthViewSingle1.AppointmentsDragging
        If e.Appointments.Count > 0 Then
            Dim emp_id As String = e.Appointments(0).Owner.Key
            'Dim appObj = AppointmentLst.Where(Function(p) p.pkey = e.Appointments'(0).DataKey).FirstOrDefault
            Dim obj = AppointmentLst.Where(Function(p) p.pkey = e.Appointments(0).DataKey).FirstOrDefault
            If obj IsNot Nothing Then
                If obj.SignIn.HasValue AndAlso obj.SignIn = True Then
                    e.Cancel = True
                    MessageBox.Show("¹w¬ù±Æµ{¤w½T»{" & vbCrLf & "µLªk§@­×§ï", "±Æµ{½s¿è´£¥Ü")
                    Exit Sub
                ElseIf obj.cust_id = "HOLIDAY" Then
                    e.Cancel = True
                    MessageBox.Show("µLªk¦b¹w¬ù±Æµ{²¾°Ê[¥ð°²±Æµ{®É°Ï]", "®É°Ï²¾°Ê´£¥Ü")
                    Exit Sub
                End If
            End If

        End If
    End Sub

    Private Sub ultraTimelineView1_AppointmentResizing(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinSchedule.AppointmentResizingEventArgs) Handles ultraTimelineView1.AppointmentResizing
        Dim emp_id As String = e.Appointment.Owner.Key
        Dim appObj = AppointmentLst.Where(Function(p) p.pkey = e.Appointment.DataKey).FirstOrDefault
        If appObj IsNot Nothing AndAlso appObj.cust_id = "HOLIDAY" Then
            MessageBox.Show("µLªk¦b¹w¬ù±Æµ{ÅÜ°Ê[¥ð°²±Æµ{®É°Ï]¤j¤p", "®É°ÏÅÜ°Ê´£¥Ü")
            e.Cancel = True
            Exit Sub
        End If
    End Sub

    Private Sub ultraTimelineView1_AppointmentsDragging(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinSchedule.AppointmentsDraggingEventArgs) Handles ultraTimelineView1.AppointmentsDragging
        If e.Appointments.Count > 0 Then
            Dim emp_id As String = e.Appointments(0).Owner.Key
            Dim appObj = AppointmentLst.Where(Function(p) p.pkey = e.Appointments(0).DataKey).FirstOrDefault
            If appObj IsNot Nothing AndAlso appObj.cust_id = "HOLIDAY" Then
                MessageBox.Show("µLªk¦b¹w¬ù±Æµ{²¾°Ê[¥ð°²±Æµ{®É°Ï]", "®É°Ï²¾°Ê´£¥Ü")
                e.Cancel = True
                Exit Sub
            End If
        End If
    End Sub

    Private Sub ultraWeekView1_BeforeActivitiesDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinSchedule.BeforeActivitiesDeletedEventArgs) Handles ultraWeekView1.BeforeActivitiesDeleted
        e.DisplayPromptMsg = False
        If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_delete, True) Then
            e.Cancel = True
            Exit Sub
        End If
        If MessageBox.Show("§A½T©w­n§R°£³o­Ó±Æµ{?", "§R°£±Æµ{Äµ§i", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
            e.Cancel = True
        End If
    End Sub

    Private Sub ultraMonthViewSingle1_BeforeActivitiesDeleted(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinSchedule.BeforeActivitiesDeletedEventArgs) Handles ultraMonthViewSingle1.BeforeActivitiesDeleted
        e.DisplayPromptMsg = False
        If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_delete, True) Then
            e.Cancel = True
            Exit Sub
        End If
    End Sub

    Private Sub ultraTimelineView1_SelectedAppointmentsDeleting(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinSchedule.SelectedAppointmentsDeletingEventArgs) Handles ultraTimelineView1.SelectedAppointmentsDeleting
        e.DisplayPrompt = False
        If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_delete, True) Then
            e.Cancel = True
            Exit Sub
        End If

        Dim obj = AppointmentLst.Where(Function(p) p.pkey = e.SelectedAppointments(0).DataKey).FirstOrDefault
        If obj IsNot Nothing Then
            If obj.SignIn.HasValue AndAlso obj.SignIn = True Then
                e.Cancel = True
                MessageBox.Show("¹w¬ù±Æµ{¤w½T»{" & vbCrLf & "µLªk§@­×§ï", "±Æµ{½s¿è´£¥Ü")
                Exit Sub
            ElseIf obj.cust_id = "HOLIDAY" Then
                e.Cancel = True
                MessageBox.Show("µLªk¦b¹w¬ù±Æµ{ÅÜ§ó[¥ð°²±Æµ{®É°Ï]", "®É°ÏÅÜ§ó´£¥Ü")
                Exit Sub
            End If
        End If


        If MessageBox.Show("§A½T©w­n§R°£³o­Ó±Æµ{?", "§R°£±Æµ{Äµ§i", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
            e.Cancel = True
        End If
    End Sub

    Private Sub btnSaveRemark_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSaveRemark.Click
        Dim rs = ScheduleFactory.UpdateAppointmentRemark(txtRemarks.Tag)
        If rs.IsSuccess Then
            Factory.ShowBalloonTip("³Æµù¤v§ó·s")
        Else
            Factory.ShowBalloonTip(rs.message, "§ó·s¥¢±Ñ")
        End If
    End Sub

    Private Sub ultraDayView1_MouseClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles ultraDayView1.MouseClick
        Dim app = ultraDayView1.GetAppointmentFromPoint(e.X, e.Y)
        If app IsNot Nothing Then
            Dim pkey As Guid = app.DataKey
            Dim appObj As appointmentB = ScheduleFactory.GetAppointmentByPkey(pkey)
            If appObj Is Nothing Then
                Exit Sub
            End If
            Dim strRemarks As String = appObj.remarks
            txtRemarks.DataBindings.Clear()
            txtRemarks.DataBindings.Add("value", appObj, "remarks", True, DataSourceUpdateMode.OnPropertyChanged)
            txtRemarks.Tag = appObj
            'pnlRemark.Enabled = True

            'pnlRemark.Controls.Clear()
            'Dim frm As New ucAppointmentComment(pkey)
            'AddHandler frm.OnCommentUpdated, AddressOf OnCommentUpdated
            'frm.Dock = DockStyle.Fill
            'pnlRemark.Controls.Add(frm)
            'pnlRemark.Visible = True
        Else
            'txtRemarks.Text = String.Empty
            'pnlRemark.Enabled = False
            'pnlRemark.Visible = False
        End If

        If e.Button = Windows.Forms.MouseButtons.Right AndAlso app IsNot Nothing Then
            Dim app_pkey As Guid = app.DataKey
            Dim appB As appointmentB = AppointmentLst.Where(Function(p) p.pkey = app_pkey).FirstOrDefault
            Dim order_num As String = ""
            Dim cust_name As String = ""
            Dim cust_id As String = ""
            Dim event_name As String = ""
            If appB IsNot Nothing Then
                order_num = appB.order_num
                cust_name = appB.cust_name & ""
                If Not String.IsNullOrEmpty(appB.cust_id & "") Then
                    cust_id = appB.cust_id
                End If
                event_name = appB.event_name
            End If
            If Not String.IsNullOrEmpty(cust_id) Then
                AppContextMenu.Items("cust").Text = String.Format("«È¤á[{0}]", cust_name)
                AppContextMenu.Items("cust").Tag = cust_id
                AppContextMenu.Items("cust").Enabled = True
            Else
                AppContextMenu.Items("cust").Text = "«È¤á"
                AppContextMenu.Items("cust").Enabled = False
            End If

            If Not String.IsNullOrEmpty(order_num) Then
                AppContextMenu.Items("order").Enabled = True
                AppContextMenu.Items("order").Text = String.Format("­q³æ[{0}]", order_num)
                AppContextMenu.Items("order").Tag = order_num
            Else
                AppContextMenu.Items("order").Text = "­q³æ"
                AppContextMenu.Items("order").Enabled = False
            End If
            AppContextMenu.Show(ultraDayView1, e.X, e.Y)
        Else
            AppContextMenu.Hide()
        End If
    End Sub

    Sub OnCommentUpdated(ByVal sender As appointment_bb)
        'btnbbsSearch.PerformClick()
    End Sub

    Private Sub bwLoadBBS_DoWork(ByVal sender As System.Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadBBS.DoWork
        'Dim startDate As Date, endDate As Date
        'Dim dic As Dictionary(Of String, Object) = e.Argument
        'startDate = dic("startDate")
        'endDate = dic("endDate")
        e.Result = ScheduleFactory.GetBBS()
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
                Dim gr = grdBBS.Rows(i)
                gr.Tag = lst(i)
                gr.Cells("pkey").Value = lst(i).pkey
                gr.Cells("comment").Value = lst(i).comment
                If lst(i).create_date.HasValue Then
                    gr.Cells("create_date").Value = lst(i).create_date.Value.ToString("MM/dd")
                End If
                
                gr.Cells("create_id").Value = lst(i).create_id
                gr.Cells("create_name").Value = lst(i).create_name
                gr.Cells("SentFrom").Value = lst(i).SentFrom
                gr.Cells("item_no").Value = i + 1
                gr.Update()
            Next
        End If
    End Sub

    Private Sub btnbbsSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'Dim bbsStartDate As Date = dtpStartDate.Value
        'Dim bbsEndDate As Date = dtpEndDate.Value
        'Dim dic As New Dictionary(Of String, Object)
        'dic.Add("startDate", bbsStartDate)
        'dic.Add("endDate", bbsEndDate)
        'If Not bwLoadBBS.IsBusy Then
        '    bwLoadBBS.RunWorkerAsync(dic)
        'End If
    End Sub

    Private Sub btnAddBBS_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAddBBS.Click
        Dim frm As New frmBBS_Editor
        frm.form_mode = frmBBS_Editor.enuFormMode.Insert
        If frm.ShowDialog() = Windows.Forms.DialogResult.OK Then
            If Not bwLoadBBS.IsBusy Then
                bwLoadBBS.RunWorkerAsync()
            End If
        End If
    End Sub

    Private Sub grdBBS_BeforeRowsDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs) Handles grdBBS.BeforeRowsDeleted
        e.DisplayPromptMsg = False
        Dim create_id As String = e.Rows(0).Cells("create_id").Value & ""
        If Trim(create_id).ToLower() <> Trim(CurrentUser.instance.LoginInfo.emp_id.ToLower()) AndAlso Not CurrentUser.instance.LoginInfo.HasPosition("¨t²ÎºÞ²z­û") Then
            e.Cancel = True
            Factory.ShowBalloonTip("µLªk§R°£!!¶È¥i§R°£¦Û¤v©Ò«Ø¥ßªº³Æ§Ñ", "²¾°£Äµ§i")
            Exit Sub
        End If
        If MessageBox.Show("½T©w²¾°£¦¹°O¿ý?", "§R°£´£¥Ü", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
            e.Cancel = True
        Else
            Dim obj As appointment_bb = e.Rows(0).Tag
            Dim orgStatus = obj.record_state
            obj.record_state = enuRecordState.Deleted
            Dim rs = ScheduleFactory.UpdateBBS(obj)
            If rs.IsSuccess Then
                Factory.ShowBalloonTip("²¾°£¦¨¥\")
            Else
                obj.record_state = orgStatus
                Factory.ShowBalloonTip(rs.message, "²¾°£¥¢±Ñ")
            End If
        End If
    End Sub

    Private Sub grdBBS_DoubleClickRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles grdBBS.DoubleClickRow
        Dim currObj As appointment_bb = e.Row.Tag
        Dim frm As New frmBBS_Editor
        frm.form_mode = frmBBS_Editor.enuFormMode.Update
        frm.bbsObj = currObj
        If frm.ShowDialog() = Windows.Forms.DialogResult.OK Then
            If frm.form_mode = frmBBS_Editor.enuFormMode.Delete Then
                'e.Row.Delete(False)
                If Not bwLoadBBS.IsBusy Then
                    bwLoadBBS.RunWorkerAsync()
                End If
            Else
                currObj = frm.bbsObj
                e.Row.Tag = currObj
                e.Row.Cells("comment").Value = currObj.comment
                e.Row.Cells("create_date").Value = currObj.create_date.Value.ToString("MM/dd")
                e.Row.Cells("create_id").Value = currObj.create_id
                e.Row.Cells("create_name").Value = currObj.create_name
                e.Row.Update()
            End If
            
        End If
    End Sub

    Private Sub bkLoad_DoWork(ByVal sender As System.Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles bkLoad.DoWork
        LoadBindingData()
    End Sub

    Private Sub bkLoad_RunWorkerCompleted(ByVal sender As Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bkLoad.RunWorkerCompleted
        If InvokeRequired Then
            Invoke(New MethodInvoker(AddressOf BackToMain_Load))
        Else
            BackToMain_Load()
        End If
    End Sub

    Sub BackToMain_Load()
        SetDoctorsBindings()
        SetAppointmentBindings()
        pnlLoading.Visible = False
        pb.HideProgressBar()
        For Each app In ultraCalendarInfo1.Appointments
            Dim appObj As appointmentB = app.BindingListObject
            If appObj IsNot Nothing Then
                Dim eventName As String = appObj.event_name
                If GetEventColor(eventName) <> Nothing Then
                    app.Appearance.BackColor = GetEventColor(eventName)
                End If
            End If
        Next
    End Sub

    Dim pb1 As frmLoadingData = My.Forms.frmLoadingData
    Private Sub chkAllEmp_AfterCheckStateChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkAllEmp.AfterCheckStateChanged
        If chkAllEmp.Checked Then
            pb1.ShowLoadingBar("Åã¥Ü¹w¬ù±Æµ{¤¤...")
            If AllDoctorLst IsNot Nothing Then
                For Each item In AllDoctorLst
                    Dim emp_id = item.emp_id
                    item.Visible = AppointmentLst.Where(Function(pp) pp.emp_id = emp_id).Any
                    If emp_id = CurrentUser.instance.LoginInfo.emp_id Then
                        item.Visible = True
                    End If
                Next
                LoadDoctorList()
            End If

            For Each item In ultraCalendarInfo1.Owners
                If Not item.IsUnassigned Then
                    item.Visible = True
                End If
            Next
        Else
            pb1.ShowLoadingBar("ÁôÂÃ¹w¬ù±Æµ{¤¤...")
            If AllDoctorLst IsNot Nothing Then
                For Each item In AllDoctorLst
                    item.Visible = False
                Next
                LoadDoctorList()
            End If

            For Each item In ultraCalendarInfo1.Owners
                item.Visible = False
            Next
        End If
        grdDoctors.Update()
        pb1.Hide()
    End Sub

    Private Sub bwLoadGrid_DoWork(ByVal sender As Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadGrid.DoWork
        Dim dte As Date = e.Argument
        e.Result = BeautyBase.ScheduleFactory.SearchAppointments("¥þ³¡", dte, dte, 0, "", "", "", Nothing)
    End Sub

    Private Sub bwLoadGrid_RunWorkerCompleted(ByVal sender As Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadGrid.RunWorkerCompleted
        BeginInvoke(New deleLoadGrid(AddressOf BackToMain_LoadGrid), e.Result)
    End Sub

    Delegate Sub deleLoadGrid(ByVal sender As List(Of appointmentB))
    Sub BackToMain_LoadGrid(ByVal qry As List(Of appointmentB))
        For Each item In qry
            If item.SignIn Is Nothing Then
                item.SignIn = False
            End If
            If item.CheckOut Is Nothing Then
                item.CheckOut = False
            End If
        Next
        'UltraDataSource1.Band.DataSource = qry
        dsGrid.Rows.Clear()
        dsGrid.Rows.SetCount(qry.Count)
        For i As Integer = 0 To qry.Count - 1
            With grdResult.Rows(i)
                .Tag = qry(i)
                .Cells("pkey").Value = qry(i).pkey
                .Cells("cust_name").Value = qry(i).cust_name
                If qry(i).StartDateTime.HasValue Then
                    .Cells("StartDateTime").Value = qry(i).StartDateTime
                End If
                If qry(i).EndDateTime.HasValue Then
                    .Cells("EndDateTime").Value = qry(i).EndDateTime
                End If
                .Cells("description").Value = qry(i).Description
                .Cells("emp_name").Value = qry(i).emp_name
                .Cells("emp_id").Value = qry(i).emp_id
                .Cells("CreateDate").Value = qry(i).CreateDate
                .Cells("CreateId").Value = qry(i).CreateId
                .Cells("SignIn").Value = qry(i).SignIn
                If qry(i).SignInDateTime.HasValue Then
                    .Cells("SignInDateTime").Value = qry(i).SignInDateTime
                End If
                .Cells("is_new_cust").Value = IIf(qry(i).is_new_cust.HasValue, qry(i).is_new_cust, False)

                .Cells("event_name").Value = qry(i).event_name

                dsGrid.Rows(i).GetChildRows("app").Clear()
                dsGrid.Rows(i).GetChildRows("app").SetCount(1)
                dsGrid.Rows(i).GetChildRows("app")(0).SetCellValue("description", qry(i).Description)
                dsGrid.Rows(i).GetChildRows("app")(0).SetCellValue("remarks", qry(i).remarks)
                .Update()


                If Not (String.IsNullOrEmpty(qry(i).order_num) AndAlso String.IsNullOrEmpty(qry(i).heal_detail_no)) Then
                    dsGrid.Rows(i).GetChildRows("order").Clear()
                    dsGrid.Rows(i).GetChildRows("order").SetCount(1)
                    .ChildBands("order").Rows(0).Cells("order_num").Value = qry(i).order_num
                    .ChildBands("order").Rows(0).Cells("heal_detail_no").Value = qry(i).heal_detail_no
                    .ChildBands("order").Rows(0).Cells("detail_name").Value = qry(i).detail_name

                    .ChildBands("order").Rows(0).Update()
                End If

            End With
        Next


    End Sub

    Sub LoadBBS()
        pnlRemark.Controls.Clear()
        Dim frm As New ucAppointmentComment()
        AddHandler frm.OnCommentUpdated, AddressOf OnCommentUpdated
        frm.Dock = DockStyle.Fill
        pnlRemark.Controls.Add(frm)
    End Sub

    Private Sub grdDoctors_CellChange(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdDoctors.CellChange
        Select Case e.Cell.Column.Key
            Case "chkemp"
                Dim bolChk As Boolean
                If Boolean.TryParse(e.Cell.Text, bolChk) Then
                    Dim strEmpID As String = e.Cell.Row.Cells("emp_id").Value
                    For Each item As Owner In ultraCalendarInfo1.Owners
                        If item.Key = strEmpID Then
                            If bolChk Then
                                item.Visible = True
                            Else
                                item.Visible = False
                            End If
                            Exit For
                        End If
                    Next
                End If

        End Select
    End Sub

    Private Sub ultraMonthViewSingle1_MouseEnterElement(ByVal sender As System.Object, ByVal e As Infragistics.Win.UIElementEventArgs) Handles ultraMonthViewSingle1.MouseEnterElement
        If e.Element.GetType() Is GetType(SingleDayAppointmentUIElement) Then
            Dim app = ultraMonthViewSingle1.GetAppointmentFromPoint(e.Element.Rect.X, e.Element.Rect.Y)
            If app IsNot Nothing Then
                Dim appBindObj As appointmentB = app.BindingListObject

                If Not bwLoadTipMessage.IsBusy Then
                    pb1.ShowLoadingBar(String.Format("¸ü¤J°õ¦æ¤H­û[{0}]±Æµ{°T®§¤¤...", appBindObj.emp_name))
                    bwLoadTipMessage.RunWorkerAsync(New Object() {e.Element, appBindObj})
                End If

            End If
        End If


    End Sub

    Private Sub ultraMonthViewSingle1_MouseLeaveElement(ByVal sender As Object, ByVal e As Infragistics.Win.UIElementEventArgs) Handles ultraMonthViewSingle1.MouseLeaveElement
        If e.Element.GetType() Is GetType(SingleDayAppointmentUIElement) Then
            If UltraToolTipManager1.IsToolTipVisible(ultraMonthViewSingle1) Then
                UltraToolTipManager1.HideToolTip()
                UltraToolTipManager1.SetUltraToolTip(ultraMonthViewSingle1, Nothing)
            End If
        End If
    End Sub

    Private Sub cbxWeeks_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxWeeks.SelectionChangeCommitted
        ultraMonthViewSingle1.VisibleWeeks = cbxWeeks.Value
    End Sub

    Private Sub ultraDayView1_BeforeAppointmentToolTipDisplayed(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinSchedule.BeforeAppointmentToolTipDisplayedEventArgs) Handles ultraDayView1.BeforeAppointmentToolTipDisplayed
        e.Cancel = True
    End Sub

    Private Sub ultraDayView1_MouseEnterElement(ByVal sender As Object, ByVal e As Infragistics.Win.UIElementEventArgs) Handles ultraDayView1.MouseEnterElement
        If e.Element.GetType() Is GetType(Infragistics.Win.UltraWinSchedule.DayView.AppointmentUIElement) Then
            Dim app = ultraDayView1.GetAppointmentFromPoint(e.Element.Rect.X, e.Element.Rect.Y)
            If app IsNot Nothing Then
                Dim appBindObj As appointmentB = AppointmentLst.Where(Function(p) p.pkey = app.DataKey).FirstOrDefault

                Dim ToolTipInfo As UltraToolTipInfo = New UltraToolTipInfo(String.Empty, ToolTipImage.Info, "¹w¬ù±Æµ{¸Ô²Ó¸ê°T", DefaultableBoolean.True)
                ToolTipInfo.ToolTipTextStyle = ToolTipTextStyle.Raw
                'ToolTipInfo.Appearance.FontData.Name = "Lucida Console"
                ToolTipInfo.Appearance.FontData.SizeInPoints = 10

                ToolTipInfo.ToolTipText = GetAppointmentToolTip(appBindObj)

                UltraToolTipManager1.SetUltraToolTip(ultraDayView1, ToolTipInfo)

                UltraToolTipManager1.ShowToolTip(ultraDayView1)

            End If
        End If
    End Sub

    Private Sub ultraDayView1_MouseLeaveElement(ByVal sender As Object, ByVal e As Infragistics.Win.UIElementEventArgs) Handles ultraDayView1.MouseLeaveElement
        If e.Element.GetType() Is GetType(DayView.AppointmentUIElement) Then
            If UltraToolTipManager1.IsToolTipVisible(ultraDayView1) Then
                UltraToolTipManager1.HideToolTip()
                UltraToolTipManager1.SetUltraToolTip(ultraDayView1, Nothing)
            End If
        End If
    End Sub

    Private Sub ultraWeekView1_MouseEnterElement(ByVal sender As Object, ByVal e As Infragistics.Win.UIElementEventArgs) Handles ultraWeekView1.MouseEnterElement
        If e.Element.GetType() Is GetType(Infragistics.Win.UltraWinSchedule.MonthViewSingle.SingleDayAppointmentUIElement) Then
            Dim app = ultraWeekView1.GetAppointmentFromPoint(e.Element.Rect.X, e.Element.Rect.Y)
            If app IsNot Nothing Then
                Dim appBindObj As appointmentB = AppointmentLst.Where(Function(p) p.pkey = app.DataKey).FirstOrDefault

                Dim ToolTipInfo As UltraToolTipInfo = New UltraToolTipInfo(String.Empty, ToolTipImage.Info, "¹w¬ù±Æµ{¸Ô²Ó¸ê°T", DefaultableBoolean.True)
                ToolTipInfo.ToolTipTextStyle = ToolTipTextStyle.Raw
                'ToolTipInfo.Appearance.FontData.Name = "Lucida Console"
                ToolTipInfo.Appearance.FontData.SizeInPoints = 10

                ToolTipInfo.ToolTipText = GetAppointmentToolTip(appBindObj)

                UltraToolTipManager1.SetUltraToolTip(ultraWeekView1, ToolTipInfo)

                UltraToolTipManager1.ShowToolTip(ultraWeekView1)

            End If
        End If
    End Sub

    Private Sub ultraWeekView1_MouseLeaveElement(ByVal sender As Object, ByVal e As Infragistics.Win.UIElementEventArgs) Handles ultraWeekView1.MouseLeaveElement
        If e.Element.GetType() Is GetType(Infragistics.Win.UltraWinSchedule.MonthViewSingle.SingleDayAppointmentUIElement) Then
            If UltraToolTipManager1.IsToolTipVisible(ultraWeekView1) Then
                UltraToolTipManager1.HideToolTip()
                UltraToolTipManager1.SetUltraToolTip(ultraWeekView1, Nothing)
            End If
        End If
    End Sub

    Private Sub ultraMonthViewSingle1_MoreActivityIndicatorClicked(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinSchedule.MoreActivityIndicatorClickedEventArgs) Handles ultraMonthViewSingle1.MoreActivityIndicatorClicked
        Dim frm As New frmDailyAppointmentsGrid
        frm.appointmentLst = AppointmentLst
        frm.scheduleDay = e.Day
        If frm.ShowDialog() = Windows.Forms.DialogResult.OK Then
        End If

        'Dim frm As New frmDailyAppointmentDetail
        'frm.appointmentLst = AppointmentLst
        'frm.scheduleDay = e.Day
        'If frm.ShowDialog() = Windows.Forms.DialogResult.OK Then
        '    Dim dailyAppointments = frm.dailyAppointments
        '    For Each item In dailyAppointments
        '        For Each app In e.Day.Appointments
        '            If app.DataKey = item.DataKey Then
        '                With app
        '                    .StartDateTime = item.StartDateTime
        '                    .EndDateTime = item.EndDateTime
        '                    .Subject = item.Subject
        '                    .Location = item.Location
        '                    .Description = item.Description
        '                End With
        '                Exit For
        '            End If
        '        Next
        '    Next
        'End If
    End Sub

    Private Sub ultraWeekView1_MoreActivityIndicatorClicked(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinSchedule.MoreActivityIndicatorClickedEventArgs) Handles ultraWeekView1.MoreActivityIndicatorClicked
        Dim frm As New frmDailyAppointmentDetail
        frm.appointmentLst = AppointmentLst
        frm.scheduleDay = e.Day
        If frm.ShowDialog() = Windows.Forms.DialogResult.OK Then
            Dim dailyAppointments = frm.dailyAppointments
            For Each item In dailyAppointments
                For Each app In e.Day.Appointments
                    If app.DataKey = item.DataKey Then
                        With app
                            .StartDateTime = item.StartDateTime
                            .EndDateTime = item.EndDateTime
                            .Subject = item.Subject
                            .Location = item.Location
                            .Description = item.Description
                        End With
                        Exit For
                    End If
                Next
            Next
        End If
    End Sub

    Private Sub AppContextMenu_ItemClicked(ByVal sender As Object, ByVal e As System.Windows.Forms.ToolStripItemClickedEventArgs) Handles AppContextMenu.ItemClicked
        Select Case e.ClickedItem.Name
            Case "mnuCheckOut"
                If e.ClickedItem.Tag IsNot Nothing Then
                    Dim app As Appointment = e.ClickedItem.Tag
                    Dim frm As New frmCheckOut
                    Dim pkey As Guid = app.DataKey
                    Dim appB As appointmentB = AppointmentLst.Where(Function(p) p.pkey = pkey).FirstOrDefault
                    If appB IsNot Nothing Then
                        frm.app = app
                        frm.appB = appB
                        If frm.ShowDialog() = Windows.Forms.DialogResult.OK Then
                            Dim app1 = ultraCalendarInfo1.Appointments.Cast(Of Appointment).Where(Function(p) p.DataKey = appB.pkey).FirstOrDefault
                            If frm.appB.CheckOut.HasValue AndAlso frm.appB.CheckOut = True Then
                                app1.Appearance.FontData.Bold = DefaultableBoolean.True
                            Else
                                app1.Appearance.FontData.Bold = DefaultableBoolean.False
                            End If
                        End If
                    End If
                End If
            Case "cust"
                Dim cust_id As String = e.ClickedItem.Tag
                Dim frm As New frmCustProfile(cust_id)
                frm.Show()
            Case "order"
                Dim order_num As String = e.ClickedItem.Tag
                Dim frm As New frmOrderViewer
                frm.currentTreatMode = frmOrderSheet.enuTreatMode.Confirm
                frm.ShowOrderInfo(order_num)
                frm.ShowDialog(Me)
            Case Else
                If e.ClickedItem.Name.Contains("order") Then
                    Dim order_num As String = e.ClickedItem.Tag
                    Dim frm As New frmOrderViewer
                    frm.currentTreatMode = frmOrderSheet.enuTreatMode.Confirm
                    frm.ShowOrderInfo(order_num)
                    frm.ShowDialog(Me)
                End If
        End Select
    End Sub

    Private Sub ultraMonthViewSingle1_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles ultraMonthViewSingle1.MouseClick
        Dim app = ultraMonthViewSingle1.GetAppointmentFromPoint(e.X, e.Y)
        If e.Button = Windows.Forms.MouseButtons.Right AndAlso app IsNot Nothing Then
            Dim app_pkey As Guid = app.DataKey
            Dim appB As appointmentB = AppointmentLst.Where(Function(p) p.pkey = app_pkey).FirstOrDefault
            Dim order_num As String = ""
            Dim cust_name As String = ""
            Dim cust_id As String = ""
            Dim event_name As String = ""
            If appB IsNot Nothing Then
                order_num = appB.order_num
                cust_name = appB.cust_name & ""
                If Not String.IsNullOrEmpty(appB.cust_id & "") Then
                    cust_id = appB.cust_id
                End If
                event_name = appB.event_name
                If appB.CheckOut.HasValue AndAlso appB.CheckOut = True Then
                    If appB.CheckOutDateTime.HasValue Then
                        AppContextMenu.Items("mnuCheckOut").Text = String.Format("¨ì©±®É¶¡: {0}", appB.CheckOutDateTime.Value.ToString("yyyy/MM/dd tt hh:mm"))
                    End If
                Else
                    AppContextMenu.Items("mnuCheckOut").Text = String.Format("¨ì©±®É¶¡: {0}", "[µL]")
                End If
                AppContextMenu.Items("mnuCheckOut").Tag = app
            End If
            If Not String.IsNullOrEmpty(cust_id) Then
                AppContextMenu.Items("cust").Text = String.Format("«È¤á[{0}]", cust_name)
                AppContextMenu.Items("cust").Tag = cust_id
                AppContextMenu.Items("cust").Enabled = True
            Else
                AppContextMenu.Items("cust").Text = "«È¤á"
                AppContextMenu.Items("cust").Enabled = False
            End If

            For i As Integer = AppContextMenu.Items.Count - 1 To 0 Step -1
                Dim item As ToolStripItem = AppContextMenu.Items(i)
                If item.Name.Length > 5 AndAlso item.Name.Contains("order") Then
                    AppContextMenu.Items.Remove(item)
                End If
            Next

            If Not String.IsNullOrEmpty(order_num) Then
                AppContextMenu.Items("order").Visible = True
                AppContextMenu.Items("order").Enabled = True
                AppContextMenu.Items("order").Text = String.Format("­q³æ[{0}]", order_num)
                AppContextMenu.Items("order").Tag = order_num
            Else
                Select Case appB.event_name
                    Case "¦^¶E"
                        AppContextMenu.Items("order").Visible = False
                        Dim ords As List(Of ord010) = OrderFactory.GetLatestOrdersByCustID(appB.cust_id)
                        If ords.Count > 0 Then
                            For Each item In ords
                                Dim titem As ToolStripItem = AppContextMenu.Items.Add(String.Format("­q³æ[{0}]", item.order_num))
                                titem.Tag = item.order_num
                                titem.Name = "order" & item.order_num
                            Next
                        Else
                            AppContextMenu.Items("order").Visible = True
                            AppContextMenu.Items("order").Text = "­q³æ"
                            AppContextMenu.Items("order").Enabled = False
                        End If
                    Case Else
                        AppContextMenu.Items("order").Visible = True
                        AppContextMenu.Items("order").Text = "­q³æ"
                        AppContextMenu.Items("order").Enabled = False
                End Select
            End If
            AppContextMenu.Show(ultraMonthViewSingle1, e.X, e.Y)
        Else
            AppContextMenu.Hide()
            DayHeaderClicked(sender, e)
        End If
    End Sub

    Sub DayHeaderClicked(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs)
        Dim controlElement As UIElement = Nothing
        If sender.GetType() Is GetType(UltraMonthViewSingle) Then
            controlElement = CType(sender, UltraMonthViewSingle).UIElement
        ElseIf sender.GetType() Is GetType(UltraWeekView) Then
            controlElement = CType(sender, UltraWeekView).UIElement
        End If
        If controlElement Is Nothing Then
            Exit Sub
        End If
        Dim elementAtPoint As UIElement = IIf(controlElement IsNot Nothing, controlElement.ElementFromPoint(e.Location), Nothing)
        Dim headerElement As Object = Nothing
        While elementAtPoint IsNot Nothing
            If elementAtPoint.GetType() Is GetType(MonthViewSingle.DayNumberUIElement) _
                OrElse elementAtPoint.GetType() Is GetType(WeekView.DayNumberUIElement) Then
                headerElement = elementAtPoint
                Exit While
            End If

            elementAtPoint = elementAtPoint.Parent
        End While
        If headerElement IsNot Nothing Then

            Dim dte As UltraWinSchedule.Day = Nothing
            If sender.GetType() Is GetType(UltraMonthViewSingle) Then
                dte = ultraMonthViewSingle1.GetDayFromPoint(e.X, e.Y)
            ElseIf sender.GetType() Is GetType(UltraWeekView) Then
                dte = ultraWeekView1.GetDayFromPoint(e.X, e.Y)
            End If
            If dte IsNot Nothing Then
                If dte.Appointments.Count = 0 Then
                    Exit Sub
                End If
                Dim frm As New frmDailyAppointmentDetail
                frm.appointmentLst = AppointmentLst
                frm.scheduleDay = dte
                If frm.ShowDialog() = Windows.Forms.DialogResult.OK Then
                    Dim dailyAppointments = frm.dailyAppointments
                    For Each item In dailyAppointments
                        For Each app In dte.Appointments
                            If app.DataKey = item.DataKey Then
                                With app
                                    .StartDateTime = item.StartDateTime
                                    .EndDateTime = item.EndDateTime
                                    .Subject = item.Subject
                                    .Location = item.Location
                                    .Description = item.Description
                                End With
                                Exit For
                            End If
                        Next
                    Next
                End If
            End If
        End If
    End Sub


    Private Sub ultraWeekView1_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles ultraWeekView1.MouseClick
        Dim app = ultraWeekView1.GetAppointmentFromPoint(e.X, e.Y)
        If e.Button = Windows.Forms.MouseButtons.Right AndAlso app IsNot Nothing Then
            Dim app_pkey As Guid = app.DataKey
            Dim appB As appointmentB = AppointmentLst.Where(Function(p) p.pkey = app_pkey).FirstOrDefault
            Dim order_num As String = ""
            Dim cust_name As String = ""
            Dim cust_id As String = ""
            Dim event_name As String = ""
            If appB IsNot Nothing Then
                order_num = appB.order_num
                cust_name = appB.cust_name & ""
                If Not String.IsNullOrEmpty(appB.cust_id & "") Then
                    cust_id = appB.cust_id
                End If
                event_name = appB.event_name
            End If
            If Not String.IsNullOrEmpty(cust_id) Then
                AppContextMenu.Items("cust").Text = String.Format("«È¤á[{0}]", cust_name)
                AppContextMenu.Items("cust").Tag = cust_id
                AppContextMenu.Items("cust").Enabled = True
            Else
                AppContextMenu.Items("cust").Text = "«È¤á"
                AppContextMenu.Items("cust").Enabled = False
            End If

            If Not String.IsNullOrEmpty(order_num) Then
                AppContextMenu.Items("order").Enabled = True
                AppContextMenu.Items("order").Text = String.Format("­q³æ[{0}]", order_num)
                AppContextMenu.Items("order").Tag = order_num
            Else
                AppContextMenu.Items("order").Text = "­q³æ"
                AppContextMenu.Items("order").Enabled = False
            End If
            AppContextMenu.Show(ultraWeekView1, e.X, e.Y)
        Else
            AppContextMenu.Hide()
            DayHeaderClicked(sender, e)
        End If
    End Sub

    Private Sub bwLoadDoctor_DoWork(ByVal sender As Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadDoctor.DoWork
        LoadDoctors()
    End Sub

    Private Sub bwLoadDoctor_RunWorkerCompleted(ByVal sender As Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadDoctor.RunWorkerCompleted
        If InvokeRequired Then
            Invoke(New MethodInvoker(AddressOf BackToMain_LoadDoctor))
        Else
            BackToMain_LoadDoctor()
        End If
    End Sub

    Sub BackToMain_LoadDoctor()
        SetDoctorsBindings()
        LoadDoctorList()
        'chkAllEmp.Checked = True
    End Sub

    Private Sub ultraMonthViewSingle1_BeforeAppointmentEdit(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinSchedule.BeforeAppointmentEditEventArgs) Handles ultraMonthViewSingle1.BeforeAppointmentEdit
        e.Cancel = True
    End Sub

    Private Sub ultraWeekView1_BeforeAppointmentEdit(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinSchedule.BeforeAppointmentEditEventArgs) Handles ultraWeekView1.BeforeAppointmentEdit
        e.Cancel = True
    End Sub

    Private Sub ultraDayView1_BeforeAppointmentEdited(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinSchedule.CancelableAppointmentEventArgs) Handles ultraDayView1.BeforeAppointmentEdited
        e.Cancel = True
    End Sub

    Private Sub ultraMonthViewSingle1_DayOfWeekHeaderClicked(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinSchedule.DayOfWeekHeaderClickedEventArgs) Handles ultraMonthViewSingle1.DayOfWeekHeaderClicked

    End Sub

    Dim intSec As Integer = 0
    Private Sub tm_AutoRefresh_Tick(ByVal sender As Object, ByVal e As System.EventArgs) Handles tm_AutoRefresh.Tick
        Dim tmSec As Integer = CType(ultraToolbarsManager1.Tools("mnuTimer"), ComboBoxTool).Value
        CType(ultraToolbarsManager1.Tools("mnuSec"), TextBoxTool).Text = (tmSec - intSec)
        If intSec >= tmSec Then
            ReloadData()
            intSec = 0
        Else
            intSec += 1
        End If
    End Sub

    Private Sub ultraMonthViewSingle1_AppointmentResizing(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinSchedule.AppointmentResizingEventArgs) Handles ultraMonthViewSingle1.AppointmentResizing
        Dim obj = AppointmentLst.Where(Function(p) p.pkey = e.Appointment.DataKey).FirstOrDefault
        If obj IsNot Nothing Then
            If obj.SignIn.HasValue AndAlso obj.SignIn = True Then
                e.Cancel = True
                MessageBox.Show("¹w¬ù±Æµ{¤w½T»{" & vbCrLf & "µLªk§@­×§ï", "±Æµ{½s¿è´£¥Ü")
                Exit Sub
            ElseIf obj.cust_id = "HOLIDAY" Then
                e.Cancel = True
                MessageBox.Show("µLªk¦b¹w¬ù±Æµ{ÅÜ§ó[¥ð°²±Æµ{®É°Ï]", "®É°ÏÅÜ§ó´£¥Ü")
                Exit Sub
            End If
        End If
    End Sub

    Private Sub bwLoadInit_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoadInit.DoWork
        AllDoctorLst = Emp.GetAllEmployees()
        'For Each item In AllDoctorLst
        '    If item.emp_id = CurrentUser.instance.LoginInfo.emp_id Then
        '        item.Visible = True
        '    Else
        '        item.Visible = False
        '    End If
        'Next

        'AppointmentLst = ScheduleFactory.GetAppointments(dDays)
        'Dim lst = AllDoctorLst.Where(Function(p) Not AppointmentLst.Where(Function(pp) pp.emp_id = p.emp_id).Any).ToList()
        'For Each item In lst
        '    item.Visible = False
        'Next

        'LoadDoctorList()

    End Sub

    Private Sub bwLoadInit_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadInit.RunWorkerCompleted
        If InvokeRequired Then
            BeginInvoke(Sub()
                            InitLoad_BackToThread()
                        End Sub)
        Else
            InitLoad_BackToThread()
        End If
    End Sub

    Sub InitLoad_BackToThread()
        Try
            CType(ultraToolbarsManager1.Tools("cbxD"), ComboBoxTool).Value = dDays
            AddHandler CType(ultraToolbarsManager1.Tools("cbxD"), ComboBoxTool).ToolValueChanged, AddressOf Combobox_ToolsValue_Changed
            If Not bwLoadBBS.IsBusy Then
                bwLoadBBS.RunWorkerAsync()
            End If

            CType(ultraToolbarsManager1.Tools("mnuTimer"), ComboBoxTool).SelectedIndex = 1
            AppointmentWorkingSetting(ultraCalendarInfo1)

            '	Hook the MouseDown events for the schedule controls
            AddHandler ultraDayView1.MouseDown, AddressOf Me.scheduleControl_MouseDown
            AddHandler ultraWeekView1.MouseDown, AddressOf Me.scheduleControl_MouseDown
            AddHandler Me.ultraMonthViewSingle1.MouseDown, AddressOf Me.scheduleControl_MouseDown
            AddHandler Me.ultraTimelineView1.MouseDown, AddressOf Me.scheduleControl_MouseDown

            Me.ultraCalendarInfo1.Owners.UnassignedOwner.Visible = False

            'Set some control properties to highlight the Appointment Grouping features
            Me.ultraDayView1.GroupingStyle = DayViewGroupingStyle.OwnerWithinDate
            Me.ultraDayView1.PreferredColumnWidth = 30
            ultraDayView1.PreferredInViewColumnCount = 30

            Me.ultraWeekView1.OwnerDisplayStyle = OwnerDisplayStyle.Merged
            Me.ultraWeekView1.MaximumOwnersInView = 2

            Me.ultraMonthViewSingle1.OwnerDisplayStyle = OwnerDisplayStyle.Merged
            Me.ultraMonthViewSingle1.MaximumOwnersInView = 50
            Me.ultraMonthViewSingle1.VisibleWeeks = cbxWeeks.Value

            Me.ultraTimelineView1.OwnerGroupingStyle = TimelineViewOwnerGroupingStyle.Merged
            Me.ultraTimelineView1.MaximumOwnersInView = 2

            Me.ultraMonthViewSingle1.Dock = DockStyle.Fill
            Me.ultraMonthViewSingle1.Visible = True
            '	Set the view style properties of each relevant component to Office2007.
            Me.ultraToolbarsManager1.Style = ToolbarStyle.Office2007
            Me.ultraCalendarLook1.ViewStyle = Infragistics.Win.UltraWinSchedule.ViewStyle.Office2007
            Me.splitter1.BackColor = Me.ultraCalendarLook1.Outlook2007ColorSchemes.DefaultScheme.BaseColor

            InitLoad()


        Catch ex As Exception
        Finally
            loadingbar.Hide()
        End Try
        
    End Sub

    Private Sub bwReloadData_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwReloadData.DoWork
        e.Result = e.Argument
        AppointmentLst = ScheduleFactory.GetAppointments(dDays)

    End Sub

    Private Sub bwReloadData_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwReloadData.RunWorkerCompleted
        If InvokeRequired Then
            BeginInvoke(Sub()
                            ReloadData_BackToThread(e.Result)
                        End Sub)
        Else
            ReloadData_BackToThread(e.Result)
        End If
    End Sub
    Sub ReloadData_BackToThread(bindDoctor As Boolean)
        Dim emp_id As String = ""
        '§PÂ_±Æµ{¦³¨S¦³,¦³ªº¸Ü, ÅV¥Ü¦b­û¤u²M³æ¤W
        'For Each item In AllDoctorLst
        '    emp_id = item.emp_id
        '    item.Visible = AppointmentLst.Where(Function(pp) pp.emp_id = emp_id).Any
        'Next

        LoadDoctorList()
        If bindDoctor Then
            SetDoctorsBindings()
        Else
            For Each item As Owner In ultraCalendarInfo1.Owners
                Dim emp = AllDoctorLst.Where(Function(p) p.emp_id = item.Key).FirstOrDefault
                If emp IsNot Nothing Then
                    If item.Visible <> emp.Visible Then
                        item.Visible = emp.Visible
                    End If
                End If
            Next
        End If
        SetAppointmentBindings()
        LoadAppointmentColor()
        pnlLoading.Visible = False
        chkAllEmp.Checked = True
    End Sub



    Private Sub frmAppointment_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        bwLoadBBS = Nothing
        bwLoadDoctor = Nothing
        bwLoadGrid = Nothing
        bwLoadInit = Nothing
        bwLoadTipMessage = Nothing
        pb1.Hide()
    End Sub

    Private Sub bwLoadTipMessage_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoadTipMessage.DoWork
        Dim appBindObj = e.Argument(1)
        Dim elm As UIElement = e.Argument(0)
        Dim msg = GetAppointmentToolTip(appBindObj)
        e.Result = New Object() {elm, msg}

    End Sub

    Private Sub bwLoadTipMessage_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadTipMessage.RunWorkerCompleted
        Me.BeginInvoke(Sub()
                           pb1.Hide()
                           Dim msg As String = e.Result(1)
                           Dim elm As UIElement = e.Result(0)

                           Dim toolTipInfo As UltraToolTipInfo = New UltraToolTipInfo(String.Empty, ToolTipImage.Info, "¹w¬ù±Æµ{¸Ô²Ó¸ê°T", DefaultableBoolean.True)
                           toolTipInfo.ToolTipTextStyle = ToolTipTextStyle.Raw
                           'ToolTipInfo.Appearance.FontData.Name = "Lucida Console"
                           toolTipInfo.Appearance.FontData.SizeInPoints = 10
                           toolTipInfo.ToolTipText = msg
                           UltraToolTipManager1.SetUltraToolTip(ultraMonthViewSingle1, toolTipInfo)
                           UltraToolTipManager1.ShowToolTip(elm.Control)
                       End Sub)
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
