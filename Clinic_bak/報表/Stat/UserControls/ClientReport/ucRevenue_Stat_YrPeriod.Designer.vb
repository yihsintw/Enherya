<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ucRevenue_Stat_YrPeriod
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
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.btnFind = New Infragistics.Win.Misc.UltraButton
        Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel
        Me.txtEndYr = New System.Windows.Forms.NumericUpDown
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel
        Me.txtYr = New System.Windows.Forms.NumericUpDown
        Me.lblSearchRange = New Infragistics.Win.Misc.UltraLabel
        Me.ReportViewer1 = New Microsoft.Reporting.WinForms.ReportViewer
        Me.Panel1.SuspendLayout()
        CType(Me.txtEndYr, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtYr, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.btnFind)
        Me.Panel1.Controls.Add(Me.UltraLabel3)
        Me.Panel1.Controls.Add(Me.txtEndYr)
        Me.Panel1.Controls.Add(Me.UltraLabel2)
        Me.Panel1.Controls.Add(Me.UltraLabel1)
        Me.Panel1.Controls.Add(Me.txtYr)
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
        Me.btnFind.Location = New System.Drawing.Point(318, 0)
        Me.btnFind.Name = "btnFind"
        Me.btnFind.Size = New System.Drawing.Size(75, 27)
        Me.btnFind.TabIndex = 5
        Me.btnFind.Text = "查詢"
        '
        'UltraLabel3
        '
        Appearance4.TextHAlignAsString = "Center"
        Appearance4.TextVAlignAsString = "Middle"
        Me.UltraLabel3.Appearance = Appearance4
        Me.UltraLabel3.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel3.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UltraLabel3.Location = New System.Drawing.Point(286, 0)
        Me.UltraLabel3.Name = "UltraLabel3"
        Me.UltraLabel3.Size = New System.Drawing.Size(32, 27)
        Me.UltraLabel3.TabIndex = 11
        Me.UltraLabel3.Text = "年"
        '
        'txtEndYr
        '
        Me.txtEndYr.Dock = System.Windows.Forms.DockStyle.Left
        Me.txtEndYr.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtEndYr.Location = New System.Drawing.Point(225, 0)
        Me.txtEndYr.Maximum = New Decimal(New Integer() {2999, 0, 0, 0})
        Me.txtEndYr.Minimum = New Decimal(New Integer() {1900, 0, 0, 0})
        Me.txtEndYr.Name = "txtEndYr"
        Me.txtEndYr.Size = New System.Drawing.Size(61, 24)
        Me.txtEndYr.TabIndex = 10
        Me.txtEndYr.Value = New Decimal(New Integer() {1900, 0, 0, 0})
        '
        'UltraLabel2
        '
        Appearance2.TextHAlignAsString = "Center"
        Appearance2.TextVAlignAsString = "Middle"
        Me.UltraLabel2.Appearance = Appearance2
        Me.UltraLabel2.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel2.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UltraLabel2.Location = New System.Drawing.Point(193, 0)
        Me.UltraLabel2.Name = "UltraLabel2"
        Me.UltraLabel2.Size = New System.Drawing.Size(32, 27)
        Me.UltraLabel2.TabIndex = 9
        Me.UltraLabel2.Text = "至"
        '
        'UltraLabel1
        '
        Appearance5.TextHAlignAsString = "Center"
        Appearance5.TextVAlignAsString = "Middle"
        Me.UltraLabel1.Appearance = Appearance5
        Me.UltraLabel1.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UltraLabel1.Location = New System.Drawing.Point(161, 0)
        Me.UltraLabel1.Name = "UltraLabel1"
        Me.UltraLabel1.Size = New System.Drawing.Size(32, 27)
        Me.UltraLabel1.TabIndex = 8
        Me.UltraLabel1.Text = "年"
        '
        'txtYr
        '
        Me.txtYr.Dock = System.Windows.Forms.DockStyle.Left
        Me.txtYr.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtYr.Location = New System.Drawing.Point(100, 0)
        Me.txtYr.Maximum = New Decimal(New Integer() {2999, 0, 0, 0})
        Me.txtYr.Minimum = New Decimal(New Integer() {1900, 0, 0, 0})
        Me.txtYr.Name = "txtYr"
        Me.txtYr.Size = New System.Drawing.Size(61, 24)
        Me.txtYr.TabIndex = 7
        Me.txtYr.Value = New Decimal(New Integer() {1900, 0, 0, 0})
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
        Me.lblSearchRange.Text = "查詢年份:"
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
        'ucRevenue_Stat_YrPeriod
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.ReportViewer1)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "ucRevenue_Stat_YrPeriod"
        Me.Size = New System.Drawing.Size(726, 358)
        Me.Panel1.ResumeLayout(False)
        CType(Me.txtEndYr, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtYr, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents lblSearchRange As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents ReportViewer1 As Microsoft.Reporting.WinForms.ReportViewer
    Friend WithEvents btnFind As Infragistics.Win.Misc.UltraButton
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtYr As System.Windows.Forms.NumericUpDown
    Friend WithEvents UltraLabel3 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtEndYr As System.Windows.Forms.NumericUpDown
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel

End Class
