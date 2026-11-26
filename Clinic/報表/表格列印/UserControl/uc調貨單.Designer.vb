<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class uc調貨單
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(uc調貨單))
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnFind = New Infragistics.Win.Misc.UltraButton()
        Me.dtpDateEnd = New Infragistics.Win.UltraWinEditors.UltraDateTimeEditor()
        Me.dtpDateFrom = New Infragistics.Win.UltraWinEditors.UltraDateTimeEditor()
        Me.lblSearchRange = New Infragistics.Win.Misc.UltraLabel()
        Me.ReportViewer1 = New Microsoft.Reporting.WinForms.ReportViewer()
        Me.bwLoad = New System.ComponentModel.BackgroundWorker()
        Me.bwLoadMaster = New System.ComponentModel.BackgroundWorker()
        Me.Panel1.SuspendLayout()
        CType(Me.dtpDateEnd, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtpDateFrom, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.btnFind)
        Me.Panel1.Controls.Add(Me.dtpDateEnd)
        Me.Panel1.Controls.Add(Me.dtpDateFrom)
        Me.Panel1.Controls.Add(Me.lblSearchRange)
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Name = "Panel1"
        '
        'btnFind
        '
        resources.ApplyResources(Me.btnFind, "btnFind")
        Me.btnFind.Name = "btnFind"
        '
        'dtpDateEnd
        '
        resources.ApplyResources(Me.dtpDateEnd, "dtpDateEnd")
        Me.dtpDateEnd.FormatProvider = New System.Globalization.CultureInfo("zh-TW")
        Me.dtpDateEnd.MaskInput = "{LOC}yyyy/mm/dd"
        Me.dtpDateEnd.Name = "dtpDateEnd"
        '
        'dtpDateFrom
        '
        resources.ApplyResources(Me.dtpDateFrom, "dtpDateFrom")
        Me.dtpDateFrom.FormatProvider = New System.Globalization.CultureInfo("zh-TW")
        Me.dtpDateFrom.MaskInput = "{LOC}yyyy/mm/dd"
        Me.dtpDateFrom.Name = "dtpDateFrom"
        '
        'lblSearchRange
        '
        resources.ApplyResources(Appearance1, "Appearance1")
        resources.ApplyResources(Appearance1.FontData, "Appearance1.FontData")
        Appearance1.ForceApplyResources = "FontData|"
        Me.lblSearchRange.Appearance = Appearance1
        resources.ApplyResources(Me.lblSearchRange, "lblSearchRange")
        Me.lblSearchRange.Name = "lblSearchRange"
        '
        'ReportViewer1
        '
        resources.ApplyResources(Me.ReportViewer1, "ReportViewer1")
        Me.ReportViewer1.Name = "ReportViewer1"
        Me.ReportViewer1.ZoomMode = Microsoft.Reporting.WinForms.ZoomMode.PageWidth
        '
        'bwLoad
        '
        '
        'bwLoadMaster
        '
        '
        'uc調貨單
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.ReportViewer1)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "uc調貨單"
        Me.Panel1.ResumeLayout(False)
        CType(Me.dtpDateEnd, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtpDateFrom, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents lblSearchRange As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents ReportViewer1 As Microsoft.Reporting.WinForms.ReportViewer
    Friend WithEvents btnFind As Infragistics.Win.Misc.UltraButton
    Friend WithEvents bwLoad As System.ComponentModel.BackgroundWorker
    Friend WithEvents dtpDateEnd As Infragistics.Win.UltraWinEditors.UltraDateTimeEditor
    Friend WithEvents dtpDateFrom As Infragistics.Win.UltraWinEditors.UltraDateTimeEditor
    Friend WithEvents bwLoadMaster As System.ComponentModel.BackgroundWorker

End Class
