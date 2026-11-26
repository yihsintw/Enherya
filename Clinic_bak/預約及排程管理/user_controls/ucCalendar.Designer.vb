<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ucCalendar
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
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ucCalendar))
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.pnlLeft = New System.Windows.Forms.Panel()
        Me.pnlEmp = New System.Windows.Forms.Panel()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.lblEmpName1 = New Infragistics.Win.Misc.UltraLabel()
        Me.lblEmpName = New Infragistics.Win.Misc.UltraLabel()
        Me.pnlMonthView = New System.Windows.Forms.Panel()
        Me.ultraMonthViewMulti1 = New Infragistics.Win.UltraWinSchedule.UltraMonthViewMulti()
        Me.ultraCalendarInfo1 = New Infragistics.Win.UltraWinSchedule.UltraCalendarInfo(Me.components)
        Me.ultraCalendarLook1 = New Infragistics.Win.UltraWinSchedule.UltraCalendarLook(Me.components)
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.ultraDayView1 = New Infragistics.Win.UltraWinSchedule.UltraDayView()
        Me.UltraSplitter1 = New Infragistics.Win.Misc.UltraSplitter()
        Me.UltraToolTipManager1 = New Infragistics.Win.UltraWinToolTip.UltraToolTipManager(Me.components)
        Me.AppContextMenu = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.cust = New System.Windows.Forms.ToolStripMenuItem()
        Me.order = New System.Windows.Forms.ToolStripMenuItem()
        Me.pnlLeft.SuspendLayout()
        Me.pnlEmp.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.pnlMonthView.SuspendLayout()
        CType(Me.ultraMonthViewMulti1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.ultraDayView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.AppContextMenu.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlLeft
        '
        Me.pnlLeft.Controls.Add(Me.pnlEmp)
        Me.pnlLeft.Controls.Add(Me.pnlMonthView)
        resources.ApplyResources(Me.pnlLeft, "pnlLeft")
        Me.pnlLeft.Name = "pnlLeft"
        '
        'pnlEmp
        '
        Me.pnlEmp.Controls.Add(Me.Panel2)
        Me.pnlEmp.Controls.Add(Me.lblEmpName)
        resources.ApplyResources(Me.pnlEmp, "pnlEmp")
        Me.pnlEmp.Name = "pnlEmp"
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.lblEmpName1)
        resources.ApplyResources(Me.Panel2, "Panel2")
        Me.Panel2.Name = "Panel2"
        '
        'lblEmpName1
        '
        resources.ApplyResources(Appearance1, "Appearance1")
        resources.ApplyResources(Appearance1.FontData, "Appearance1.FontData")
        Appearance1.ForceApplyResources = "FontData|"
        Me.lblEmpName1.Appearance = Appearance1
        resources.ApplyResources(Me.lblEmpName1, "lblEmpName1")
        Me.lblEmpName1.Name = "lblEmpName1"
        '
        'lblEmpName
        '
        resources.ApplyResources(Appearance2, "Appearance2")
        resources.ApplyResources(Appearance2.FontData, "Appearance2.FontData")
        Appearance2.ForceApplyResources = "FontData|"
        Me.lblEmpName.Appearance = Appearance2
        resources.ApplyResources(Me.lblEmpName, "lblEmpName")
        Me.lblEmpName.Name = "lblEmpName"
        '
        'pnlMonthView
        '
        Me.pnlMonthView.Controls.Add(Me.ultraMonthViewMulti1)
        resources.ApplyResources(Me.pnlMonthView, "pnlMonthView")
        Me.pnlMonthView.Name = "pnlMonthView"
        '
        'ultraMonthViewMulti1
        '
        Me.ultraMonthViewMulti1.BackColor = System.Drawing.SystemColors.Window
        Me.ultraMonthViewMulti1.CalendarInfo = Me.ultraCalendarInfo1
        Me.ultraMonthViewMulti1.CalendarLook = Me.ultraCalendarLook1
        resources.ApplyResources(Me.ultraMonthViewMulti1, "ultraMonthViewMulti1")
        Me.ultraMonthViewMulti1.MonthDimensions = New System.Drawing.Size(1, 2)
        Me.ultraMonthViewMulti1.Name = "ultraMonthViewMulti1"
        '
        'ultraCalendarInfo1
        '
        Me.ultraCalendarInfo1.AllowAllDayEvents = False
        Me.ultraCalendarInfo1.LogicalDayDuration = System.TimeSpan.Parse("16:00:00")
        Me.ultraCalendarInfo1.LogicalDayOffset = System.TimeSpan.Parse("08:00:00")
        Me.ultraCalendarInfo1.SettingsKey = "ucCalendar.ultraCalendarInfo1"
        '
        'ultraCalendarLook1
        '
        Me.ultraCalendarLook1.SettingsKey = "ucCalendar.ultraCalendarLook1"
        Me.ultraCalendarLook1.ViewStyle = Infragistics.Win.UltraWinSchedule.ViewStyle.Office2007
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.ultraDayView1)
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Name = "Panel1"
        '
        'ultraDayView1
        '
        Me.ultraDayView1.CalendarInfo = Me.ultraCalendarInfo1
        Me.ultraDayView1.CalendarLook = Me.ultraCalendarLook1
        resources.ApplyResources(Me.ultraDayView1, "ultraDayView1")
        Me.ultraDayView1.Name = "ultraDayView1"
        Me.ultraDayView1.ShowClickToAddIndicator = Infragistics.Win.DefaultableBoolean.[False]
        '
        'UltraSplitter1
        '
        resources.ApplyResources(Me.UltraSplitter1, "UltraSplitter1")
        Me.UltraSplitter1.Name = "UltraSplitter1"
        Me.UltraSplitter1.RestoreExtent = 0
        '
        'UltraToolTipManager1
        '
        Me.UltraToolTipManager1.AutoPopDelay = 0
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
        'ucCalendar
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.UltraSplitter1)
        Me.Controls.Add(Me.pnlLeft)
        Me.Name = "ucCalendar"
        Me.pnlLeft.ResumeLayout(False)
        Me.pnlEmp.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.pnlMonthView.ResumeLayout(False)
        CType(Me.ultraMonthViewMulti1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        CType(Me.ultraDayView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.AppContextMenu.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents pnlLeft As System.Windows.Forms.Panel
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents pnlMonthView As System.Windows.Forms.Panel
    Friend WithEvents pnlEmp As System.Windows.Forms.Panel
    Friend WithEvents AppContextMenu As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents cust As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents order As System.Windows.Forms.ToolStripMenuItem
    Private WithEvents ultraDayView1 As Infragistics.Win.UltraWinSchedule.UltraDayView
    Private WithEvents UltraSplitter1 As Infragistics.Win.Misc.UltraSplitter
    Private WithEvents ultraMonthViewMulti1 As Infragistics.Win.UltraWinSchedule.UltraMonthViewMulti
    Private WithEvents lblEmpName As Infragistics.Win.Misc.UltraLabel
    Private WithEvents ultraCalendarInfo1 As Infragistics.Win.UltraWinSchedule.UltraCalendarInfo
    Private WithEvents ultraCalendarLook1 As Infragistics.Win.UltraWinSchedule.UltraCalendarLook
    Private WithEvents UltraToolTipManager1 As Infragistics.Win.UltraWinToolTip.UltraToolTipManager
    Friend WithEvents Panel2 As Panel
    Private WithEvents lblEmpName1 As Infragistics.Win.Misc.UltraLabel
End Class
