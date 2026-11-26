<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ucRevenue_StatePeriod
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
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.btnFind = New Infragistics.Win.Misc.UltraButton
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel
        Me.lblSearchRange = New Infragistics.Win.Misc.UltraLabel
        Me.ReportViewer1 = New Microsoft.Reporting.WinForms.ReportViewer
        Me.ucDateFrom = New Clinic13.ucYearMonth
        Me.ucDateEnd = New Clinic13.ucYearMonth
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.btnFind)
        Me.Panel1.Controls.Add(Me.ucDateEnd)
        Me.Panel1.Controls.Add(Me.UltraLabel2)
        Me.Panel1.Controls.Add(Me.ucDateFrom)
        Me.Panel1.Controls.Add(Me.lblSearchRange)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(726, 27)
        Me.Panel1.TabIndex = 0
        '
        'btnFind
        '
        Me.btnFind.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnFind.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnFind.Location = New System.Drawing.Point(490, 0)
        Me.btnFind.Name = "btnFind"
        Me.btnFind.Size = New System.Drawing.Size(75, 27)
        Me.btnFind.TabIndex = 5
        Me.btnFind.Text = "查詢"
        '
        'UltraLabel2
        '
        Appearance2.TextHAlignAsString = "Center"
        Appearance2.TextVAlignAsString = "Middle"
        Me.UltraLabel2.Appearance = Appearance2
        Me.UltraLabel2.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel2.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UltraLabel2.Location = New System.Drawing.Point(279, 0)
        Me.UltraLabel2.Name = "UltraLabel2"
        Me.UltraLabel2.Size = New System.Drawing.Size(32, 27)
        Me.UltraLabel2.TabIndex = 9
        Me.UltraLabel2.Text = "至"
        '
        'lblSearchRange
        '
        Appearance1.TextHAlignAsString = "Right"
        Appearance1.TextVAlignAsString = "Middle"
        Me.lblSearchRange.Appearance = Appearance1
        Me.lblSearchRange.Dock = System.Windows.Forms.DockStyle.Left
        Me.lblSearchRange.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!)
        Me.lblSearchRange.Location = New System.Drawing.Point(0, 0)
        Me.lblSearchRange.Name = "lblSearchRange"
        Me.lblSearchRange.Size = New System.Drawing.Size(100, 27)
        Me.lblSearchRange.TabIndex = 0
        Me.lblSearchRange.Text = "查詢月份:"
        '
        'ReportViewer1
        '
        Me.ReportViewer1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ReportViewer1.Location = New System.Drawing.Point(0, 27)
        Me.ReportViewer1.Name = "ReportViewer1"
        Me.ReportViewer1.Size = New System.Drawing.Size(726, 331)
        Me.ReportViewer1.TabIndex = 1
        Me.ReportViewer1.ZoomMode = Microsoft.Reporting.WinForms.ZoomMode.PageWidth
        '
        'ucDateFrom
        '
        Me.ucDateFrom.DataValue = New Date(2011, 5, 1, 0, 0, 0, 0)
        Me.ucDateFrom.Dock = System.Windows.Forms.DockStyle.Left
        Me.ucDateFrom.Location = New System.Drawing.Point(100, 0)
        Me.ucDateFrom.Month = 5
        Me.ucDateFrom.Name = "ucDateFrom"
        Me.ucDateFrom.Size = New System.Drawing.Size(179, 27)
        Me.ucDateFrom.TabIndex = 12
        Me.ucDateFrom.Year = 2011
        '
        'ucDateEnd
        '
        Me.ucDateEnd.DataValue = New Date(2011, 5, 1, 0, 0, 0, 0)
        Me.ucDateEnd.Dock = System.Windows.Forms.DockStyle.Left
        Me.ucDateEnd.Location = New System.Drawing.Point(311, 0)
        Me.ucDateEnd.Month = 5
        Me.ucDateEnd.Name = "ucDateEnd"
        Me.ucDateEnd.Size = New System.Drawing.Size(179, 27)
        Me.ucDateEnd.TabIndex = 13
        Me.ucDateEnd.Year = 2011
        '
        'ucRevenue_StatePeriod
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.ReportViewer1)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "ucRevenue_StatePeriod"
        Me.Size = New System.Drawing.Size(726, 358)
        Me.Panel1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents lblSearchRange As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents ReportViewer1 As Microsoft.Reporting.WinForms.ReportViewer
    Friend WithEvents btnFind As Infragistics.Win.Misc.UltraButton
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents ucDateEnd As ucYearMonth
    Friend WithEvents ucDateFrom As Clinic13.ucYearMonth

End Class
