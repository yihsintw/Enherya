<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmServicePlanCalendar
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
        Me.UltraCalendarInfo1 = New Infragistics.Win.UltraWinSchedule.UltraCalendarInfo(Me.components)
        Me.UltraCalendarLook1 = New Infragistics.Win.UltraWinSchedule.UltraCalendarLook(Me.components)
        Me.UltraSchedulePrintDocument1 = New Infragistics.Win.UltraWinSchedule.UltraSchedulePrintDocument(Me.components)
        Me.UltraMonthViewSingle1 = New Infragistics.Win.UltraWinSchedule.UltraMonthViewSingle()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.UltraMonthViewMulti1 = New Infragistics.Win.UltraWinSchedule.UltraMonthViewMulti()
        Me.UltraSplitter1 = New Infragistics.Win.Misc.UltraSplitter()
        CType(Me.UltraMonthViewSingle1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.UltraMonthViewMulti1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'UltraCalendarInfo1
        '
        Me.UltraCalendarInfo1.DataBindingsForAppointments.BindingContextControl = Me
        Me.UltraCalendarInfo1.DataBindingsForOwners.BindingContextControl = Me
        '
        'UltraCalendarLook1
        '
        Me.UltraCalendarLook1.ViewStyle = Infragistics.Win.UltraWinSchedule.ViewStyle.Office2007
        '
        'UltraSchedulePrintDocument1
        '
        Me.UltraSchedulePrintDocument1.CalendarInfo = Me.UltraCalendarInfo1
        Me.UltraSchedulePrintDocument1.CalendarLook = Me.UltraCalendarLook1
        '
        'UltraMonthViewSingle1
        '
        Me.UltraMonthViewSingle1.ActivityDisplayStyle = Infragistics.Win.UltraWinSchedule.ActivityDisplayStyleEnum.Appointments
        Me.UltraMonthViewSingle1.AutoAppointmentDialog = False
        Me.UltraMonthViewSingle1.CalendarInfo = Me.UltraCalendarInfo1
        Me.UltraMonthViewSingle1.CalendarLook = Me.UltraCalendarLook1
        Me.UltraMonthViewSingle1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.UltraMonthViewSingle1.Location = New System.Drawing.Point(0, 153)
        Me.UltraMonthViewSingle1.Name = "UltraMonthViewSingle1"
        Me.UltraMonthViewSingle1.ScrollbarVisible = False
        Me.UltraMonthViewSingle1.ShowClickToAddIndicator = Infragistics.Win.DefaultableBoolean.[False]
        Me.UltraMonthViewSingle1.Size = New System.Drawing.Size(1190, 508)
        Me.UltraMonthViewSingle1.TabIndex = 1
        Me.UltraMonthViewSingle1.TabStop = False
        Me.UltraMonthViewSingle1.TimeDisplayStyle = Infragistics.Win.UltraWinSchedule.TimeDisplayStyleEnum.Time24Hour
        Me.UltraMonthViewSingle1.WeekendDisplayStyle = Infragistics.Win.UltraWinSchedule.WeekendDisplayStyleEnum.Full
        Me.UltraMonthViewSingle1.YearDisplayStyle = Infragistics.Win.UltraWinSchedule.YearDisplayStyleEnum.FirstDayOfMonth
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.UltraMonthViewMulti1)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1190, 147)
        Me.Panel1.TabIndex = 2
        '
        'UltraMonthViewMulti1
        '
        Me.UltraMonthViewMulti1.BackColor = System.Drawing.SystemColors.Window
        Me.UltraMonthViewMulti1.CalendarInfo = Me.UltraCalendarInfo1
        Me.UltraMonthViewMulti1.CalendarLook = Me.UltraCalendarLook1
        Me.UltraMonthViewMulti1.Dock = System.Windows.Forms.DockStyle.Top
        Me.UltraMonthViewMulti1.Location = New System.Drawing.Point(0, 0)
        Me.UltraMonthViewMulti1.MonthDimensions = New System.Drawing.Size(8, 1)
        Me.UltraMonthViewMulti1.Name = "UltraMonthViewMulti1"
        Me.UltraMonthViewMulti1.Size = New System.Drawing.Size(1192, 140)
        Me.UltraMonthViewMulti1.TabIndex = 0
        '
        'UltraSplitter1
        '
        Me.UltraSplitter1.BackColor = System.Drawing.SystemColors.Control
        Me.UltraSplitter1.Dock = System.Windows.Forms.DockStyle.Top
        Me.UltraSplitter1.Location = New System.Drawing.Point(0, 147)
        Me.UltraSplitter1.Name = "UltraSplitter1"
        Me.UltraSplitter1.RestoreExtent = 198
        Me.UltraSplitter1.Size = New System.Drawing.Size(1190, 6)
        Me.UltraSplitter1.TabIndex = 3
        '
        'frmServicePlanCalendar
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1190, 661)
        Me.Controls.Add(Me.UltraMonthViewSingle1)
        Me.Controls.Add(Me.UltraSplitter1)
        Me.Controls.Add(Me.Panel1)
        Me.KeyPreview = True
        Me.Name = "frmServicePlanCalendar"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        CType(Me.UltraMonthViewSingle1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        CType(Me.UltraMonthViewMulti1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents UltraCalendarInfo1 As Infragistics.Win.UltraWinSchedule.UltraCalendarInfo
    Friend WithEvents UltraCalendarLook1 As Infragistics.Win.UltraWinSchedule.UltraCalendarLook
    Friend WithEvents UltraSchedulePrintDocument1 As Infragistics.Win.UltraWinSchedule.UltraSchedulePrintDocument
    Friend WithEvents UltraMonthViewSingle1 As Infragistics.Win.UltraWinSchedule.UltraMonthViewSingle
    Friend WithEvents UltraSplitter1 As Infragistics.Win.Misc.UltraSplitter
    Friend WithEvents Panel1 As Panel
    Friend WithEvents UltraMonthViewMulti1 As Infragistics.Win.UltraWinSchedule.UltraMonthViewMulti
End Class
