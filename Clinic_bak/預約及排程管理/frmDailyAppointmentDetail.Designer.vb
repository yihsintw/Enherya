<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDailyAppointmentDetail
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
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("idx")
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("start_time")
        Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("end_time")
        Dim UltraDataColumn4 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("event_name")
        Dim UltraDataColumn5 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("emp_name")
        Dim UltraDataColumn6 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn7 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_name")
        Dim UltraDataColumn8 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_date")
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmDailyAppointmentDetail))
        Dim Appearance23 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
        Dim UltraGridColumn1 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("idx")
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn2 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("start_time")
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn3 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("end_time")
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn4 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("event_name")
        Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn5 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("emp_name")
        Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance10 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn6 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name")
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn7 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_name")
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn8 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_date")
        Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance24 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance25 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance26 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance27 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance28 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance18 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim OptionSet1 As Infragistics.Win.UltraWinToolbars.OptionSet = New Infragistics.Win.UltraWinToolbars.OptionSet("DateType")
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("UltraToolbar1")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuClose")
        Dim StateButtonTool1 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("mnuDay", "DateType")
        Dim StateButtonTool2 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("mnuGrid", "DateType")
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuClose")
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim StateButtonTool3 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("mnuDay", "DateType")
        Dim Appearance67 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim StateButtonTool4 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("mnuGrid", "DateType")
        Dim Appearance68 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.UltraDataSource1 = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.UltraGrid1 = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.frmDailyAppointmentDetail_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        Me.UltraDayView1 = New Infragistics.Win.UltraWinSchedule.UltraDayView()
        Me.UltraCalendarInfo1 = New Infragistics.Win.UltraWinSchedule.UltraCalendarInfo(Me.components)
        Me.UltraCalendarLook1 = New Infragistics.Win.UltraWinSchedule.UltraCalendarLook(Me.components)
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.dteEventDate = New Infragistics.Win.UltraWinEditors.UltraDateTimeEditor()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me._frmDailyAppointmentDetail_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me._frmDailyAppointmentDetail_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmDailyAppointmentDetail_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmDailyAppointmentDetail_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.UltraToolTipManager1 = New Infragistics.Win.UltraWinToolTip.UltraToolTipManager(Me.components)
        Me.AppContextMenu = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.cust = New System.Windows.Forms.ToolStripMenuItem()
        Me.order = New System.Windows.Forms.ToolStripMenuItem()
        CType(Me.UltraDataSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraGrid1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.frmDailyAppointmentDetail_Fill_Panel.ClientArea.SuspendLayout()
        Me.frmDailyAppointmentDetail_Fill_Panel.SuspendLayout()
        CType(Me.UltraDayView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.dteEventDate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.AppContextMenu.SuspendLayout()
        Me.SuspendLayout()
        '
        'UltraDataSource1
        '
        UltraDataColumn1.DataType = GetType(Integer)
        UltraDataColumn2.DataType = GetType(Date)
        UltraDataColumn3.DataType = GetType(Date)
        UltraDataColumn8.DataType = GetType(Date)
        Me.UltraDataSource1.Band.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3, UltraDataColumn4, UltraDataColumn5, UltraDataColumn6, UltraDataColumn7, UltraDataColumn8})
        '
        'UltraGrid1
        '
        Me.UltraGrid1.DataSource = Me.UltraDataSource1
        Appearance23.BackColor = System.Drawing.SystemColors.ControlLight
        Appearance23.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance23.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance23.FontData, "Appearance23.FontData")
        resources.ApplyResources(Appearance23, "Appearance23")
        Appearance23.ForceApplyResources = "FontData|"
        Me.UltraGrid1.DisplayLayout.Appearance = Appearance23
        UltraGridColumn1.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance1, "Appearance1")
        Appearance1.ForceApplyResources = ""
        UltraGridColumn1.CellAppearance = Appearance1
        resources.ApplyResources(Appearance2, "Appearance2")
        Appearance2.ForceApplyResources = ""
        UltraGridColumn1.Header.Appearance = Appearance2
        resources.ApplyResources(UltraGridColumn1.Header, "UltraGridColumn1.Header")
        UltraGridColumn1.Header.VisiblePosition = 0
        UltraGridColumn1.Width = 28
        UltraGridColumn1.ForceApplyResources = "Header"
        UltraGridColumn2.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance3, "Appearance3")
        Appearance3.ForceApplyResources = ""
        UltraGridColumn2.CellAppearance = Appearance3
        resources.ApplyResources(Appearance4, "Appearance4")
        Appearance4.ForceApplyResources = ""
        UltraGridColumn2.Header.Appearance = Appearance4
        resources.ApplyResources(UltraGridColumn2.Header, "UltraGridColumn2.Header")
        UltraGridColumn2.Header.VisiblePosition = 1
        resources.ApplyResources(UltraGridColumn2, "UltraGridColumn2")
        UltraGridColumn2.Width = 76
        UltraGridColumn2.ForceApplyResources = "Header|"
        UltraGridColumn3.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance5, "Appearance5")
        Appearance5.ForceApplyResources = ""
        UltraGridColumn3.CellAppearance = Appearance5
        resources.ApplyResources(Appearance6, "Appearance6")
        Appearance6.ForceApplyResources = ""
        UltraGridColumn3.Header.Appearance = Appearance6
        resources.ApplyResources(UltraGridColumn3.Header, "UltraGridColumn3.Header")
        UltraGridColumn3.Header.VisiblePosition = 2
        resources.ApplyResources(UltraGridColumn3, "UltraGridColumn3")
        UltraGridColumn3.Width = 75
        UltraGridColumn3.ForceApplyResources = "Header|"
        UltraGridColumn4.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance7, "Appearance7")
        Appearance7.ForceApplyResources = ""
        UltraGridColumn4.CellAppearance = Appearance7
        resources.ApplyResources(Appearance8, "Appearance8")
        Appearance8.ForceApplyResources = ""
        UltraGridColumn4.Header.Appearance = Appearance8
        resources.ApplyResources(UltraGridColumn4.Header, "UltraGridColumn4.Header")
        UltraGridColumn4.Header.VisiblePosition = 3
        UltraGridColumn4.Width = 71
        UltraGridColumn4.ForceApplyResources = "Header"
        UltraGridColumn5.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance9, "Appearance9")
        Appearance9.ForceApplyResources = ""
        UltraGridColumn5.CellAppearance = Appearance9
        resources.ApplyResources(Appearance10, "Appearance10")
        Appearance10.ForceApplyResources = ""
        UltraGridColumn5.Header.Appearance = Appearance10
        resources.ApplyResources(UltraGridColumn5.Header, "UltraGridColumn5.Header")
        UltraGridColumn5.Header.VisiblePosition = 4
        UltraGridColumn5.Width = 72
        UltraGridColumn5.ForceApplyResources = "Header"
        UltraGridColumn6.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance12, "Appearance12")
        Appearance12.ForceApplyResources = ""
        UltraGridColumn6.CellAppearance = Appearance12
        resources.ApplyResources(Appearance13, "Appearance13")
        Appearance13.ForceApplyResources = ""
        UltraGridColumn6.Header.Appearance = Appearance13
        resources.ApplyResources(UltraGridColumn6.Header, "UltraGridColumn6.Header")
        UltraGridColumn6.Header.VisiblePosition = 5
        UltraGridColumn6.Width = 67
        UltraGridColumn6.ForceApplyResources = "Header"
        UltraGridColumn7.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance14, "Appearance14")
        Appearance14.ForceApplyResources = ""
        UltraGridColumn7.CellAppearance = Appearance14
        resources.ApplyResources(Appearance15, "Appearance15")
        Appearance15.ForceApplyResources = ""
        UltraGridColumn7.Header.Appearance = Appearance15
        resources.ApplyResources(UltraGridColumn7.Header, "UltraGridColumn7.Header")
        UltraGridColumn7.Header.VisiblePosition = 6
        UltraGridColumn7.Width = 71
        UltraGridColumn7.ForceApplyResources = "Header"
        UltraGridColumn8.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance16, "Appearance16")
        Appearance16.ForceApplyResources = ""
        UltraGridColumn8.CellAppearance = Appearance16
        resources.ApplyResources(Appearance17, "Appearance17")
        Appearance17.ForceApplyResources = ""
        UltraGridColumn8.Header.Appearance = Appearance17
        resources.ApplyResources(UltraGridColumn8.Header, "UltraGridColumn8.Header")
        UltraGridColumn8.Header.VisiblePosition = 7
        resources.ApplyResources(UltraGridColumn8, "UltraGridColumn8")
        UltraGridColumn8.Width = 193
        UltraGridColumn8.ForceApplyResources = "Header|"
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn1, UltraGridColumn2, UltraGridColumn3, UltraGridColumn4, UltraGridColumn5, UltraGridColumn6, UltraGridColumn7, UltraGridColumn8})
        UltraGridBand1.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        UltraGridBand1.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[True]
        UltraGridBand1.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
        Me.UltraGrid1.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Me.UltraGrid1.DisplayLayout.InterBandSpacing = 10
        Appearance24.BackColor = System.Drawing.Color.Transparent
        resources.ApplyResources(Appearance24.FontData, "Appearance24.FontData")
        resources.ApplyResources(Appearance24, "Appearance24")
        Appearance24.ForceApplyResources = "FontData|"
        Me.UltraGrid1.DisplayLayout.Override.CardAreaAppearance = Appearance24
        Appearance25.BackColor = System.Drawing.SystemColors.Control
        Appearance25.BackColor2 = System.Drawing.SystemColors.ControlLightLight
        Appearance25.BackGradientStyle = Infragistics.Win.GradientStyle.VerticalBump
        resources.ApplyResources(Appearance25.FontData, "Appearance25.FontData")
        resources.ApplyResources(Appearance25, "Appearance25")
        Appearance25.ForceApplyResources = "FontData|"
        Me.UltraGrid1.DisplayLayout.Override.CellAppearance = Appearance25
        Appearance26.BackColor = System.Drawing.SystemColors.Control
        Appearance26.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance26.BackGradientStyle = Infragistics.Win.GradientStyle.VerticalBump
        Appearance26.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        resources.ApplyResources(Appearance26.FontData, "Appearance26.FontData")
        resources.ApplyResources(Appearance26, "Appearance26")
        Appearance26.ForceApplyResources = "FontData|"
        Me.UltraGrid1.DisplayLayout.Override.HeaderAppearance = Appearance26
        Appearance27.ForeColor = System.Drawing.SystemColors.ActiveCaption
        resources.ApplyResources(Appearance27.FontData, "Appearance27.FontData")
        resources.ApplyResources(Appearance27, "Appearance27")
        Appearance27.ForceApplyResources = "FontData|"
        Me.UltraGrid1.DisplayLayout.Override.RowSelectorAppearance = Appearance27
        Appearance28.BackColor = System.Drawing.SystemColors.InactiveCaption
        Appearance28.BackColor2 = System.Drawing.SystemColors.ActiveCaption
        Appearance28.BackGradientStyle = Infragistics.Win.GradientStyle.VerticalBump
        resources.ApplyResources(Appearance28.FontData, "Appearance28.FontData")
        resources.ApplyResources(Appearance28, "Appearance28")
        Appearance28.ForceApplyResources = "FontData|"
        Me.UltraGrid1.DisplayLayout.Override.SelectedRowAppearance = Appearance28
        Me.UltraGrid1.DisplayLayout.RowConnectorColor = System.Drawing.SystemColors.ControlDarkDark
        Me.UltraGrid1.DisplayLayout.RowConnectorStyle = Infragistics.Win.UltraWinGrid.RowConnectorStyle.Dashed
        resources.ApplyResources(Me.UltraGrid1, "UltraGrid1")
        Me.UltraGrid1.Name = "UltraGrid1"
        '
        'frmDailyAppointmentDetail_Fill_Panel
        '
        '
        'frmDailyAppointmentDetail_Fill_Panel.ClientArea
        '
        Me.frmDailyAppointmentDetail_Fill_Panel.ClientArea.Controls.Add(Me.UltraDayView1)
        Me.frmDailyAppointmentDetail_Fill_Panel.ClientArea.Controls.Add(Me.UltraGrid1)
        Me.frmDailyAppointmentDetail_Fill_Panel.ClientArea.Controls.Add(Me.Panel1)
        Me.frmDailyAppointmentDetail_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        resources.ApplyResources(Me.frmDailyAppointmentDetail_Fill_Panel, "frmDailyAppointmentDetail_Fill_Panel")
        Me.frmDailyAppointmentDetail_Fill_Panel.Name = "frmDailyAppointmentDetail_Fill_Panel"
        '
        'UltraDayView1
        '
        Me.UltraDayView1.CalendarInfo = Me.UltraCalendarInfo1
        Me.UltraDayView1.CalendarLook = Me.UltraCalendarLook1
        resources.ApplyResources(Me.UltraDayView1, "UltraDayView1")
        Me.UltraDayView1.GroupingStyle = Infragistics.Win.UltraWinSchedule.DayViewGroupingStyle.OwnerWithinDate
        Me.UltraDayView1.Name = "UltraDayView1"
        Me.UltraDayView1.PreferredColumnWidth = 100
        Me.UltraDayView1.PreferredInViewColumnCount = 5
        Me.UltraDayView1.ShowClickToAddIndicator = Infragistics.Win.DefaultableBoolean.[False]
        Me.UltraDayView1.TimeSlotInterval = Infragistics.Win.UltraWinSchedule.TimeSlotInterval.ThirtyMinutes
        '
        'UltraCalendarInfo1
        '
        Me.UltraCalendarInfo1.DataBindingsForAppointments.BindingContextControl = Me
        Me.UltraCalendarInfo1.DataBindingsForOwners.BindingContextControl = Me
        Me.UltraCalendarInfo1.LogicalDayDuration = System.TimeSpan.Parse("16:00:00")
        Me.UltraCalendarInfo1.LogicalDayOffset = System.TimeSpan.Parse("08:00:00")
        '
        'UltraCalendarLook1
        '
        Me.UltraCalendarLook1.ViewStyle = Infragistics.Win.UltraWinSchedule.ViewStyle.Office2003
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.dteEventDate)
        Me.Panel1.Controls.Add(Me.UltraLabel1)
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Name = "Panel1"
        '
        'dteEventDate
        '
        resources.ApplyResources(Me.dteEventDate, "dteEventDate")
        Me.dteEventDate.Name = "dteEventDate"
        '
        'UltraLabel1
        '
        resources.ApplyResources(Appearance18, "Appearance18")
        resources.ApplyResources(Appearance18.FontData, "Appearance18.FontData")
        Appearance18.ForceApplyResources = "FontData|"
        Me.UltraLabel1.Appearance = Appearance18
        resources.ApplyResources(Me.UltraLabel1, "UltraLabel1")
        Me.UltraLabel1.Name = "UltraLabel1"
        '
        '_frmDailyAppointmentDetail_Toolbars_Dock_Area_Left
        '
        Me._frmDailyAppointmentDetail_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmDailyAppointmentDetail_Toolbars_Dock_Area_Left.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._frmDailyAppointmentDetail_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._frmDailyAppointmentDetail_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmDailyAppointmentDetail_Toolbars_Dock_Area_Left, "_frmDailyAppointmentDetail_Toolbars_Dock_Area_Left")
        Me._frmDailyAppointmentDetail_Toolbars_Dock_Area_Left.Name = "_frmDailyAppointmentDetail_Toolbars_Dock_Area_Left"
        Me._frmDailyAppointmentDetail_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'UltraToolbarsManager1
        '
        Me.UltraToolbarsManager1.DesignerFlags = 1
        Me.UltraToolbarsManager1.DockWithinContainer = Me
        Me.UltraToolbarsManager1.DockWithinContainerBaseType = GetType(System.Windows.Forms.Form)
        Me.UltraToolbarsManager1.MenuAnimationStyle = Infragistics.Win.UltraWinToolbars.MenuAnimationStyle.Slide
        OptionSet1.AllowAllUp = False
        Me.UltraToolbarsManager1.OptionSets.Add(OptionSet1)
        Me.UltraToolbarsManager1.ShowFullMenusDelay = 500
        Me.UltraToolbarsManager1.Style = Infragistics.Win.UltraWinToolbars.ToolbarStyle.Office2010
        UltraToolbar1.DockedColumn = 0
        UltraToolbar1.DockedRow = 0
        StateButtonTool1.Checked = True
        StateButtonTool1.InstanceProps.IsFirstInGroup = True
        StateButtonTool2.InstanceProps.IsFirstInGroup = True
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1, StateButtonTool1, StateButtonTool2})
        resources.ApplyResources(UltraToolbar1, "UltraToolbar1")
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
        Appearance11.Image = Global.Clinic13.My.Resources.Resources.PurpleSquare
        resources.ApplyResources(Appearance11.FontData, "Appearance11.FontData")
        resources.ApplyResources(Appearance11, "Appearance11")
        Appearance11.ForceApplyResources = "FontData|"
        ButtonTool2.SharedPropsInternal.AppearancesSmall.Appearance = Appearance11
        resources.ApplyResources(ButtonTool2.SharedPropsInternal, "ButtonTool2.SharedPropsInternal")
        ButtonTool2.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool2.ForceApplyResources = "SharedPropsInternal"
        StateButtonTool3.Checked = True
        StateButtonTool3.OptionSetKey = "DateType"
        StateButtonTool3.SharedPropsInternal.AllowMultipleInstances = False
        Appearance67.Image = Global.Clinic13.My.Resources.Resources.schedule
        resources.ApplyResources(Appearance67.FontData, "Appearance67.FontData")
        resources.ApplyResources(Appearance67, "Appearance67")
        Appearance67.ForceApplyResources = "FontData|"
        StateButtonTool3.SharedPropsInternal.AppearancesSmall.Appearance = Appearance67
        resources.ApplyResources(StateButtonTool3.SharedPropsInternal, "StateButtonTool3.SharedPropsInternal")
        StateButtonTool3.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        StateButtonTool3.ForceApplyResources = "SharedPropsInternal"
        StateButtonTool4.OptionSetKey = "DateType"
        StateButtonTool4.SharedPropsInternal.AllowMultipleInstances = False
        Appearance68.Image = Global.Clinic13.My.Resources.Resources.Appointment
        resources.ApplyResources(Appearance68.FontData, "Appearance68.FontData")
        resources.ApplyResources(Appearance68, "Appearance68")
        Appearance68.ForceApplyResources = "FontData|"
        StateButtonTool4.SharedPropsInternal.AppearancesSmall.Appearance = Appearance68
        resources.ApplyResources(StateButtonTool4.SharedPropsInternal, "StateButtonTool4.SharedPropsInternal")
        StateButtonTool4.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        StateButtonTool4.SharedPropsInternal.ShowInCustomizer = False
        StateButtonTool4.ForceApplyResources = "SharedPropsInternal"
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool2, StateButtonTool3, StateButtonTool4})
        '
        '_frmDailyAppointmentDetail_Toolbars_Dock_Area_Right
        '
        Me._frmDailyAppointmentDetail_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmDailyAppointmentDetail_Toolbars_Dock_Area_Right.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._frmDailyAppointmentDetail_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._frmDailyAppointmentDetail_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmDailyAppointmentDetail_Toolbars_Dock_Area_Right, "_frmDailyAppointmentDetail_Toolbars_Dock_Area_Right")
        Me._frmDailyAppointmentDetail_Toolbars_Dock_Area_Right.Name = "_frmDailyAppointmentDetail_Toolbars_Dock_Area_Right"
        Me._frmDailyAppointmentDetail_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmDailyAppointmentDetail_Toolbars_Dock_Area_Top
        '
        Me._frmDailyAppointmentDetail_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmDailyAppointmentDetail_Toolbars_Dock_Area_Top.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._frmDailyAppointmentDetail_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._frmDailyAppointmentDetail_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmDailyAppointmentDetail_Toolbars_Dock_Area_Top, "_frmDailyAppointmentDetail_Toolbars_Dock_Area_Top")
        Me._frmDailyAppointmentDetail_Toolbars_Dock_Area_Top.Name = "_frmDailyAppointmentDetail_Toolbars_Dock_Area_Top"
        Me._frmDailyAppointmentDetail_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmDailyAppointmentDetail_Toolbars_Dock_Area_Bottom
        '
        Me._frmDailyAppointmentDetail_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmDailyAppointmentDetail_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._frmDailyAppointmentDetail_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._frmDailyAppointmentDetail_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmDailyAppointmentDetail_Toolbars_Dock_Area_Bottom, "_frmDailyAppointmentDetail_Toolbars_Dock_Area_Bottom")
        Me._frmDailyAppointmentDetail_Toolbars_Dock_Area_Bottom.Name = "_frmDailyAppointmentDetail_Toolbars_Dock_Area_Bottom"
        Me._frmDailyAppointmentDetail_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'UltraToolTipManager1
        '
        Me.UltraToolTipManager1.ContainingControl = Me
        '
        'AppContextMenu
        '
        Me.AppContextMenu.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.AppContextMenu.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.cust, Me.order})
        Me.AppContextMenu.Name = "AppContextMenu"
        resources.ApplyResources(Me.AppContextMenu, "AppContextMenu")
        '
        'cust
        '
        Me.cust.Name = "cust"
        resources.ApplyResources(Me.cust, "cust")
        '
        'order
        '
        Me.order.Name = "order"
        resources.ApplyResources(Me.order, "order")
        '
        'frmDailyAppointmentDetail
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.frmDailyAppointmentDetail_Fill_Panel)
        Me.Controls.Add(Me._frmDailyAppointmentDetail_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._frmDailyAppointmentDetail_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._frmDailyAppointmentDetail_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me._frmDailyAppointmentDetail_Toolbars_Dock_Area_Top)
        Me.Name = "frmDailyAppointmentDetail"
        CType(Me.UltraDataSource1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraGrid1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.frmDailyAppointmentDetail_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.frmDailyAppointmentDetail_Fill_Panel.ResumeLayout(False)
        CType(Me.UltraDayView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.dteEventDate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.AppContextMenu.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents UltraDataSource1 As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents UltraGrid1 As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents frmDailyAppointmentDetail_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents _frmDailyAppointmentDetail_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmDailyAppointmentDetail_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmDailyAppointmentDetail_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmDailyAppointmentDetail_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents dteEventDate As Infragistics.Win.UltraWinEditors.UltraDateTimeEditor
    Friend WithEvents UltraDayView1 As Infragistics.Win.UltraWinSchedule.UltraDayView
    Friend WithEvents UltraCalendarInfo1 As Infragistics.Win.UltraWinSchedule.UltraCalendarInfo
    Friend WithEvents UltraCalendarLook1 As Infragistics.Win.UltraWinSchedule.UltraCalendarLook
    Friend WithEvents UltraToolTipManager1 As Infragistics.Win.UltraWinToolTip.UltraToolTipManager
    Friend WithEvents AppContextMenu As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents cust As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents order As System.Windows.Forms.ToolStripMenuItem
End Class
