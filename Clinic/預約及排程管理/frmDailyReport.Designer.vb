<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDailyReport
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
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("emp_id")
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("emp_name")
        Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("position")
        Dim UltraDataColumn4 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("item_count")
        Dim DayOfWeek1 As Infragistics.Win.UltraWinSchedule.DayOfWeek = New Infragistics.Win.UltraWinSchedule.DayOfWeek(System.DayOfWeek.Monday)
        Dim DayOfWeek2 As Infragistics.Win.UltraWinSchedule.DayOfWeek = New Infragistics.Win.UltraWinSchedule.DayOfWeek(System.DayOfWeek.Tuesday)
        Dim DayOfWeek3 As Infragistics.Win.UltraWinSchedule.DayOfWeek = New Infragistics.Win.UltraWinSchedule.DayOfWeek(System.DayOfWeek.Wednesday)
        Dim DayOfWeek4 As Infragistics.Win.UltraWinSchedule.DayOfWeek = New Infragistics.Win.UltraWinSchedule.DayOfWeek(System.DayOfWeek.Thursday)
        Dim DayOfWeek5 As Infragistics.Win.UltraWinSchedule.DayOfWeek = New Infragistics.Win.UltraWinSchedule.DayOfWeek(System.DayOfWeek.Friday)
        Dim DayOfWeek6 As Infragistics.Win.UltraWinSchedule.DayOfWeek = New Infragistics.Win.UltraWinSchedule.DayOfWeek(System.DayOfWeek.Saturday)
        Dim TimeInterval1 As Infragistics.Win.UltraWinSchedule.TimeInterval = New Infragistics.Win.UltraWinSchedule.TimeInterval()
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
        Dim UltraGridColumn13 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("emp_id")
        Dim UltraGridColumn14 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("emp_name")
        Dim Appearance21 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance22 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn15 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("event_date")
        Dim Appearance23 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance24 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn16 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("startdatetime")
        Dim Appearance25 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance26 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn17 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("enddatetime")
        Dim Appearance27 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance28 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn18 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name")
        Dim Appearance29 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance30 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn19 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("event_name")
        Dim Appearance31 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance32 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn20 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("facility_occupied")
        Dim Appearance33 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance34 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn5 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("emp_id")
        Dim UltraDataColumn6 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("emp_name")
        Dim UltraDataColumn7 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("event_date")
        Dim UltraDataColumn8 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("startdatetime")
        Dim UltraDataColumn9 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("enddatetime")
        Dim UltraDataColumn10 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn11 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("event_name")
        Dim UltraDataColumn12 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("facility_occupied")
        Dim UltraGridBand2 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
        Dim UltraGridColumn21 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("emp_id")
        Dim UltraGridColumn22 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("emp_name")
        Dim Appearance35 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance36 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn23 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("position")
        Dim Appearance37 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance38 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn24 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("item_count")
        Dim Appearance39 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance40 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("UltraToolbar1")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuClose")
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuClose")
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmDailyReport))
        Me.UltraDataSource1 = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.UltraCalendarInfo1 = New Infragistics.Win.UltraWinSchedule.UltraCalendarInfo(Me.components)
        Me.UltraCalendarLook1 = New Infragistics.Win.UltraWinSchedule.UltraCalendarLook(Me.components)
        Me.frmDailyReport_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.pnlRight = New System.Windows.Forms.Panel()
        Me.UltraTimelineView1 = New Infragistics.Win.UltraWinSchedule.UltraTimelineView()
        Me.UltraSplitter1 = New Infragistics.Win.Misc.UltraSplitter()
        Me.pnlLeft = New System.Windows.Forms.Panel()
        Me.grdAppointments = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsAppointments = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.UltraSplitter2 = New Infragistics.Win.Misc.UltraSplitter()
        Me.lvAppointmentsPerOwner = New System.Windows.Forms.ListView()
        Me.ColumnHeader1 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.UltraGrid1 = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.ddlEmp = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraMonthViewMulti1 = New Infragistics.Win.UltraWinSchedule.UltraMonthViewMulti()
        Me.UltraToolTipManager1 = New Infragistics.Win.UltraWinToolTip.UltraToolTipManager(Me.components)
        Me._frmDailyReport_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me._frmDailyReport_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmDailyReport_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmDailyReport_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        CType(Me.UltraDataSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.frmDailyReport_Fill_Panel.ClientArea.SuspendLayout()
        Me.frmDailyReport_Fill_Panel.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.pnlRight.SuspendLayout()
        CType(Me.UltraTimelineView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlLeft.SuspendLayout()
        CType(Me.grdAppointments, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsAppointments, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraGrid1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel4.SuspendLayout()
        CType(Me.ddlEmp, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraMonthViewMulti1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'UltraDataSource1
        '
        UltraDataColumn1.ReadOnly = Infragistics.Win.DefaultableBoolean.[False]
        UltraDataColumn2.ReadOnly = Infragistics.Win.DefaultableBoolean.[False]
        UltraDataColumn3.ReadOnly = Infragistics.Win.DefaultableBoolean.[False]
        UltraDataColumn4.DataType = GetType(Integer)
        UltraDataColumn4.ReadOnly = Infragistics.Win.DefaultableBoolean.[False]
        Me.UltraDataSource1.Band.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3, UltraDataColumn4})
        '
        'UltraCalendarInfo1
        '
        Me.UltraCalendarInfo1.DataBindingsForAppointments.BindingContextControl = Me
        Me.UltraCalendarInfo1.DataBindingsForOwners.BindingContextControl = Me
        DayOfWeek1.WorkDayEndTime = New Date(2001, 12, 31, 23, 0, 0, 0)
        DayOfWeek2.WorkDayEndTime = New Date(2001, 12, 31, 23, 0, 0, 0)
        DayOfWeek3.WorkDayEndTime = New Date(2001, 12, 31, 23, 0, 0, 0)
        DayOfWeek4.WorkDayEndTime = New Date(2001, 12, 31, 23, 0, 0, 0)
        DayOfWeek5.WorkDayEndTime = New Date(2001, 12, 31, 23, 0, 0, 0)
        DayOfWeek6.IsWorkDay = True
        DayOfWeek6.WorkDayEndTime = New Date(2001, 12, 31, 23, 0, 0, 0)
        Me.UltraCalendarInfo1.DaysOfWeek.Add(DayOfWeek1)
        Me.UltraCalendarInfo1.DaysOfWeek.Add(DayOfWeek2)
        Me.UltraCalendarInfo1.DaysOfWeek.Add(DayOfWeek3)
        Me.UltraCalendarInfo1.DaysOfWeek.Add(DayOfWeek4)
        Me.UltraCalendarInfo1.DaysOfWeek.Add(DayOfWeek5)
        Me.UltraCalendarInfo1.DaysOfWeek.Add(DayOfWeek6)
        Me.UltraCalendarInfo1.LogicalDayDuration = System.TimeSpan.Parse("16:00:00")
        Me.UltraCalendarInfo1.LogicalDayOffset = System.TimeSpan.Parse("08:00:00")
        '
        'UltraCalendarLook1
        '
        Me.UltraCalendarLook1.ViewStyle = Infragistics.Win.UltraWinSchedule.ViewStyle.Office2007
        '
        'frmDailyReport_Fill_Panel
        '
        '
        'frmDailyReport_Fill_Panel.ClientArea
        '
        Me.frmDailyReport_Fill_Panel.ClientArea.Controls.Add(Me.Panel2)
        Me.frmDailyReport_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        resources.ApplyResources(Me.frmDailyReport_Fill_Panel, "frmDailyReport_Fill_Panel")
        Me.frmDailyReport_Fill_Panel.Name = "frmDailyReport_Fill_Panel"
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.pnlRight)
        Me.Panel2.Controls.Add(Me.UltraSplitter1)
        Me.Panel2.Controls.Add(Me.pnlLeft)
        resources.ApplyResources(Me.Panel2, "Panel2")
        Me.Panel2.Name = "Panel2"
        '
        'pnlRight
        '
        Me.pnlRight.Controls.Add(Me.UltraTimelineView1)
        resources.ApplyResources(Me.pnlRight, "pnlRight")
        Me.pnlRight.Name = "pnlRight"
        '
        'UltraTimelineView1
        '
        Me.UltraTimelineView1.AllowAppointmentResize = False
        Me.UltraTimelineView1.AppointmentDragMode = Infragistics.Win.UltraWinSchedule.TimelineViewAppointmentDragMode.NotAllowed
        Me.UltraTimelineView1.AppointmentToolTipVisibility = Infragistics.Win.UltraWinSchedule.TimelineViewActivityToolTipVisibility.Never
        Me.UltraTimelineView1.AutoAppointmentCreate = False
        Me.UltraTimelineView1.AutoAppointmentDialog = False
        Me.UltraTimelineView1.CalendarInfo = Me.UltraCalendarInfo1
        Me.UltraTimelineView1.CalendarLook = Me.UltraCalendarLook1
        Me.UltraTimelineView1.ColumnSizing = Infragistics.Win.UltraWinSchedule.TimelineViewColumnSizing.Column
        Me.UltraTimelineView1.ColumnWidth = 70
        resources.ApplyResources(Me.UltraTimelineView1, "UltraTimelineView1")
        Me.UltraTimelineView1.MaximumOwnersInView = 30
        Me.UltraTimelineView1.Name = "UltraTimelineView1"
        TimeInterval1.Interval = 30
        Me.UltraTimelineView1.PrimaryInterval = TimeInterval1
        '
        'UltraSplitter1
        '
        resources.ApplyResources(Me.UltraSplitter1, "UltraSplitter1")
        Me.UltraSplitter1.Name = "UltraSplitter1"
        Me.UltraSplitter1.RestoreExtent = 0
        '
        'pnlLeft
        '
        Me.pnlLeft.Controls.Add(Me.grdAppointments)
        Me.pnlLeft.Controls.Add(Me.UltraSplitter2)
        Me.pnlLeft.Controls.Add(Me.lvAppointmentsPerOwner)
        Me.pnlLeft.Controls.Add(Me.UltraGrid1)
        Me.pnlLeft.Controls.Add(Me.Panel4)
        Me.pnlLeft.Controls.Add(Me.UltraMonthViewMulti1)
        resources.ApplyResources(Me.pnlLeft, "pnlLeft")
        Me.pnlLeft.Name = "pnlLeft"
        '
        'grdAppointments
        '
        Me.grdAppointments.DataSource = Me.dsAppointments
        UltraGridColumn13.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn13.Header.VisiblePosition = 0
        UltraGridColumn13.Hidden = True
        UltraGridColumn14.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance21, "Appearance21")
        Appearance21.ForceApplyResources = ""
        UltraGridColumn14.CellAppearance = Appearance21
        resources.ApplyResources(Appearance22, "Appearance22")
        Appearance22.ForceApplyResources = ""
        UltraGridColumn14.Header.Appearance = Appearance22
        resources.ApplyResources(UltraGridColumn14.Header, "UltraGridColumn14.Header")
        UltraGridColumn14.Header.VisiblePosition = 1
        UltraGridColumn14.Width = 52
        UltraGridColumn14.ForceApplyResources = "Header"
        UltraGridColumn15.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance23, "Appearance23")
        Appearance23.ForceApplyResources = ""
        UltraGridColumn15.CellAppearance = Appearance23
        resources.ApplyResources(Appearance24, "Appearance24")
        Appearance24.ForceApplyResources = ""
        UltraGridColumn15.Header.Appearance = Appearance24
        resources.ApplyResources(UltraGridColumn15.Header, "UltraGridColumn15.Header")
        UltraGridColumn15.Header.VisiblePosition = 2
        UltraGridColumn15.Width = 70
        UltraGridColumn15.ForceApplyResources = "Header"
        UltraGridColumn16.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance25, "Appearance25")
        Appearance25.ForceApplyResources = ""
        UltraGridColumn16.CellAppearance = Appearance25
        resources.ApplyResources(Appearance26, "Appearance26")
        Appearance26.ForceApplyResources = ""
        UltraGridColumn16.Header.Appearance = Appearance26
        resources.ApplyResources(UltraGridColumn16.Header, "UltraGridColumn16.Header")
        UltraGridColumn16.Header.VisiblePosition = 3
        resources.ApplyResources(UltraGridColumn16, "UltraGridColumn16")
        UltraGridColumn16.Width = 41
        UltraGridColumn16.ForceApplyResources = "Header|"
        UltraGridColumn17.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance27, "Appearance27")
        Appearance27.ForceApplyResources = ""
        UltraGridColumn17.CellAppearance = Appearance27
        resources.ApplyResources(Appearance28, "Appearance28")
        Appearance28.ForceApplyResources = ""
        UltraGridColumn17.Header.Appearance = Appearance28
        resources.ApplyResources(UltraGridColumn17.Header, "UltraGridColumn17.Header")
        UltraGridColumn17.Header.VisiblePosition = 4
        resources.ApplyResources(UltraGridColumn17, "UltraGridColumn17")
        UltraGridColumn17.Width = 39
        UltraGridColumn17.ForceApplyResources = "Header|"
        UltraGridColumn18.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance29, "Appearance29")
        Appearance29.ForceApplyResources = ""
        UltraGridColumn18.CellAppearance = Appearance29
        resources.ApplyResources(Appearance30, "Appearance30")
        Appearance30.ForceApplyResources = ""
        UltraGridColumn18.Header.Appearance = Appearance30
        resources.ApplyResources(UltraGridColumn18.Header, "UltraGridColumn18.Header")
        UltraGridColumn18.Header.VisiblePosition = 5
        UltraGridColumn18.Width = 47
        UltraGridColumn18.ForceApplyResources = "Header"
        UltraGridColumn19.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance31, "Appearance31")
        Appearance31.ForceApplyResources = ""
        UltraGridColumn19.CellAppearance = Appearance31
        resources.ApplyResources(Appearance32, "Appearance32")
        Appearance32.ForceApplyResources = ""
        UltraGridColumn19.Header.Appearance = Appearance32
        resources.ApplyResources(UltraGridColumn19.Header, "UltraGridColumn19.Header")
        UltraGridColumn19.Header.VisiblePosition = 6
        UltraGridColumn19.Width = 40
        UltraGridColumn19.ForceApplyResources = "Header"
        UltraGridColumn20.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance33, "Appearance33")
        Appearance33.ForceApplyResources = ""
        UltraGridColumn20.CellAppearance = Appearance33
        resources.ApplyResources(Appearance34, "Appearance34")
        Appearance34.ForceApplyResources = ""
        UltraGridColumn20.Header.Appearance = Appearance34
        resources.ApplyResources(UltraGridColumn20.Header, "UltraGridColumn20.Header")
        UltraGridColumn20.Header.VisiblePosition = 7
        UltraGridColumn20.Width = 34
        UltraGridColumn20.ForceApplyResources = "Header"
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn13, UltraGridColumn14, UltraGridColumn15, UltraGridColumn16, UltraGridColumn17, UltraGridColumn18, UltraGridColumn19, UltraGridColumn20})
        UltraGridBand1.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        UltraGridBand1.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[False]
        UltraGridBand1.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
        Me.grdAppointments.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Me.grdAppointments.DisplayLayout.Override.WrapHeaderText = Infragistics.Win.DefaultableBoolean.[False]
        resources.ApplyResources(Me.grdAppointments, "grdAppointments")
        Me.grdAppointments.Name = "grdAppointments"
        '
        'dsAppointments
        '
        UltraDataColumn5.ReadOnly = Infragistics.Win.DefaultableBoolean.[False]
        UltraDataColumn6.ReadOnly = Infragistics.Win.DefaultableBoolean.[False]
        UltraDataColumn8.ReadOnly = Infragistics.Win.DefaultableBoolean.[False]
        UltraDataColumn9.ReadOnly = Infragistics.Win.DefaultableBoolean.[False]
        Me.dsAppointments.Band.Columns.AddRange(New Object() {UltraDataColumn5, UltraDataColumn6, UltraDataColumn7, UltraDataColumn8, UltraDataColumn9, UltraDataColumn10, UltraDataColumn11, UltraDataColumn12})
        '
        'UltraSplitter2
        '
        Me.UltraSplitter2.BackColor = System.Drawing.SystemColors.Control
        resources.ApplyResources(Me.UltraSplitter2, "UltraSplitter2")
        Me.UltraSplitter2.Name = "UltraSplitter2"
        Me.UltraSplitter2.RestoreExtent = 293
        '
        'lvAppointmentsPerOwner
        '
        Me.lvAppointmentsPerOwner.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.ColumnHeader1})
        resources.ApplyResources(Me.lvAppointmentsPerOwner, "lvAppointmentsPerOwner")
        Me.lvAppointmentsPerOwner.Name = "lvAppointmentsPerOwner"
        Me.lvAppointmentsPerOwner.UseCompatibleStateImageBehavior = False
        Me.lvAppointmentsPerOwner.View = System.Windows.Forms.View.Details
        '
        'ColumnHeader1
        '
        resources.ApplyResources(Me.ColumnHeader1, "ColumnHeader1")
        '
        'UltraGrid1
        '
        Me.UltraGrid1.DataSource = Me.UltraDataSource1
        UltraGridColumn21.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn21.Header.VisiblePosition = 0
        UltraGridColumn21.Hidden = True
        UltraGridColumn22.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance35, "Appearance35")
        Appearance35.ForceApplyResources = ""
        UltraGridColumn22.CellAppearance = Appearance35
        resources.ApplyResources(Appearance36, "Appearance36")
        Appearance36.ForceApplyResources = ""
        UltraGridColumn22.Header.Appearance = Appearance36
        resources.ApplyResources(UltraGridColumn22.Header, "UltraGridColumn22.Header")
        UltraGridColumn22.Header.VisiblePosition = 1
        UltraGridColumn22.Width = 59
        UltraGridColumn22.ForceApplyResources = "Header"
        UltraGridColumn23.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance37, "Appearance37")
        Appearance37.ForceApplyResources = ""
        UltraGridColumn23.CellAppearance = Appearance37
        resources.ApplyResources(Appearance38, "Appearance38")
        Appearance38.ForceApplyResources = ""
        UltraGridColumn23.Header.Appearance = Appearance38
        resources.ApplyResources(UltraGridColumn23.Header, "UltraGridColumn23.Header")
        UltraGridColumn23.Header.VisiblePosition = 2
        UltraGridColumn23.Width = 206
        UltraGridColumn23.ForceApplyResources = "Header"
        UltraGridColumn24.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance39, "Appearance39")
        Appearance39.ForceApplyResources = ""
        UltraGridColumn24.CellAppearance = Appearance39
        resources.ApplyResources(Appearance40, "Appearance40")
        Appearance40.ForceApplyResources = ""
        UltraGridColumn24.Header.Appearance = Appearance40
        resources.ApplyResources(UltraGridColumn24.Header, "UltraGridColumn24.Header")
        UltraGridColumn24.Header.VisiblePosition = 3
        UltraGridColumn24.Width = 36
        UltraGridColumn24.ForceApplyResources = "Header"
        UltraGridBand2.Columns.AddRange(New Object() {UltraGridColumn21, UltraGridColumn22, UltraGridColumn23, UltraGridColumn24})
        UltraGridBand2.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        UltraGridBand2.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[True]
        UltraGridBand2.RowLayoutLabelStyle = Infragistics.Win.UltraWinGrid.RowLayoutLabelStyle.WithCellData
        Me.UltraGrid1.DisplayLayout.BandsSerializer.Add(UltraGridBand2)
        Me.UltraGrid1.DisplayLayout.Override.WrapHeaderText = Infragistics.Win.DefaultableBoolean.[False]
        Me.UltraGrid1.DisplayLayout.ViewStyle = Infragistics.Win.UltraWinGrid.ViewStyle.SingleBand
        resources.ApplyResources(Me.UltraGrid1, "UltraGrid1")
        Me.UltraGrid1.Name = "UltraGrid1"
        '
        'Panel4
        '
        Me.Panel4.Controls.Add(Me.ddlEmp)
        resources.ApplyResources(Me.Panel4, "Panel4")
        Me.Panel4.Name = "Panel4"
        '
        'ddlEmp
        '
        resources.ApplyResources(Me.ddlEmp, "ddlEmp")
        Me.ddlEmp.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.ddlEmp.Name = "ddlEmp"
        '
        'UltraMonthViewMulti1
        '
        Me.UltraMonthViewMulti1.BackColor = System.Drawing.SystemColors.Window
        Me.UltraMonthViewMulti1.CalendarInfo = Me.UltraCalendarInfo1
        Me.UltraMonthViewMulti1.CalendarLook = Me.UltraCalendarLook1
        resources.ApplyResources(Me.UltraMonthViewMulti1, "UltraMonthViewMulti1")
        Me.UltraMonthViewMulti1.MonthDimensions = New System.Drawing.Size(2, 1)
        Me.UltraMonthViewMulti1.Name = "UltraMonthViewMulti1"
        '
        'UltraToolTipManager1
        '
        Me.UltraToolTipManager1.ContainingControl = Me
        '
        '_frmDailyReport_Toolbars_Dock_Area_Left
        '
        Me._frmDailyReport_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmDailyReport_Toolbars_Dock_Area_Left.BackColor = System.Drawing.SystemColors.Control
        Me._frmDailyReport_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._frmDailyReport_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmDailyReport_Toolbars_Dock_Area_Left, "_frmDailyReport_Toolbars_Dock_Area_Left")
        Me._frmDailyReport_Toolbars_Dock_Area_Left.Name = "_frmDailyReport_Toolbars_Dock_Area_Left"
        Me._frmDailyReport_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'UltraToolbarsManager1
        '
        Me.UltraToolbarsManager1.DesignerFlags = 1
        Me.UltraToolbarsManager1.DockWithinContainer = Me
        Me.UltraToolbarsManager1.DockWithinContainerBaseType = GetType(System.Windows.Forms.Form)
        UltraToolbar1.DockedColumn = 0
        UltraToolbar1.DockedRow = 0
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1})
        resources.ApplyResources(UltraToolbar1, "UltraToolbar1")
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
        resources.ApplyResources(ButtonTool2.SharedPropsInternal, "ButtonTool2.SharedPropsInternal")
        ButtonTool2.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool2.ForceApplyResources = "SharedPropsInternal"
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool2})
        '
        '_frmDailyReport_Toolbars_Dock_Area_Right
        '
        Me._frmDailyReport_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmDailyReport_Toolbars_Dock_Area_Right.BackColor = System.Drawing.SystemColors.Control
        Me._frmDailyReport_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._frmDailyReport_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmDailyReport_Toolbars_Dock_Area_Right, "_frmDailyReport_Toolbars_Dock_Area_Right")
        Me._frmDailyReport_Toolbars_Dock_Area_Right.Name = "_frmDailyReport_Toolbars_Dock_Area_Right"
        Me._frmDailyReport_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmDailyReport_Toolbars_Dock_Area_Top
        '
        Me._frmDailyReport_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmDailyReport_Toolbars_Dock_Area_Top.BackColor = System.Drawing.SystemColors.Control
        Me._frmDailyReport_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._frmDailyReport_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmDailyReport_Toolbars_Dock_Area_Top, "_frmDailyReport_Toolbars_Dock_Area_Top")
        Me._frmDailyReport_Toolbars_Dock_Area_Top.Name = "_frmDailyReport_Toolbars_Dock_Area_Top"
        Me._frmDailyReport_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmDailyReport_Toolbars_Dock_Area_Bottom
        '
        Me._frmDailyReport_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmDailyReport_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.SystemColors.Control
        Me._frmDailyReport_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._frmDailyReport_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmDailyReport_Toolbars_Dock_Area_Bottom, "_frmDailyReport_Toolbars_Dock_Area_Bottom")
        Me._frmDailyReport_Toolbars_Dock_Area_Bottom.Name = "_frmDailyReport_Toolbars_Dock_Area_Bottom"
        Me._frmDailyReport_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'frmDailyReport
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.frmDailyReport_Fill_Panel)
        Me.Controls.Add(Me._frmDailyReport_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._frmDailyReport_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._frmDailyReport_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me._frmDailyReport_Toolbars_Dock_Area_Top)
        Me.Name = "frmDailyReport"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.UltraDataSource1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.frmDailyReport_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.frmDailyReport_Fill_Panel.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.pnlRight.ResumeLayout(False)
        CType(Me.UltraTimelineView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlLeft.ResumeLayout(False)
        CType(Me.grdAppointments, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsAppointments, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraGrid1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel4.ResumeLayout(False)
        Me.Panel4.PerformLayout()
        CType(Me.ddlEmp, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraMonthViewMulti1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents UltraDataSource1 As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents UltraCalendarInfo1 As Infragistics.Win.UltraWinSchedule.UltraCalendarInfo
    Friend WithEvents UltraCalendarLook1 As Infragistics.Win.UltraWinSchedule.UltraCalendarLook
    Friend WithEvents frmDailyReport_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents UltraToolTipManager1 As Infragistics.Win.UltraWinToolTip.UltraToolTipManager
    Friend WithEvents _frmDailyReport_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents _frmDailyReport_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmDailyReport_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmDailyReport_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents pnlRight As System.Windows.Forms.Panel
    Friend WithEvents UltraTimelineView1 As Infragistics.Win.UltraWinSchedule.UltraTimelineView
    Friend WithEvents UltraSplitter1 As Infragistics.Win.Misc.UltraSplitter
    Friend WithEvents pnlLeft As System.Windows.Forms.Panel
    Friend WithEvents UltraGrid1 As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents lvAppointmentsPerOwner As System.Windows.Forms.ListView
    Friend WithEvents ColumnHeader1 As System.Windows.Forms.ColumnHeader
    Friend WithEvents Panel4 As System.Windows.Forms.Panel
    Friend WithEvents ddlEmp As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraMonthViewMulti1 As Infragistics.Win.UltraWinSchedule.UltraMonthViewMulti
    Friend WithEvents dsAppointments As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents grdAppointments As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents UltraSplitter2 As Infragistics.Win.Misc.UltraSplitter
End Class
