<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class uc醫師工獎列印
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(uc醫師工獎列印))
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.cbxDoctor = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel4 = New Infragistics.Win.Misc.UltraLabel()
        Me.lblYearMonth = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.ReportViewer1 = New Microsoft.Reporting.WinForms.ReportViewer()
        Me.bwLoad = New System.ComponentModel.BackgroundWorker()
        Me.bwLoadRoot = New System.ComponentModel.BackgroundWorker()
        Me.bwLoadClosedDate = New System.ComponentModel.BackgroundWorker()
        Me.Panel1.SuspendLayout()
        CType(Me.cbxDoctor, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.cbxDoctor)
        Me.Panel1.Controls.Add(Me.UltraLabel4)
        Me.Panel1.Controls.Add(Me.lblYearMonth)
        Me.Panel1.Controls.Add(Me.UltraLabel2)
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Name = "Panel1"
        '
        'cbxDoctor
        '
        resources.ApplyResources(Me.cbxDoctor, "cbxDoctor")
        Me.cbxDoctor.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cbxDoctor.Name = "cbxDoctor"
        '
        'UltraLabel4
        '
        resources.ApplyResources(Appearance3, "Appearance3")
        resources.ApplyResources(Appearance3.FontData, "Appearance3.FontData")
        Appearance3.ForceApplyResources = "FontData|"
        Me.UltraLabel4.Appearance = Appearance3
        resources.ApplyResources(Me.UltraLabel4, "UltraLabel4")
        Me.UltraLabel4.Name = "UltraLabel4"
        '
        'lblYearMonth
        '
        resources.ApplyResources(Appearance2, "Appearance2")
        resources.ApplyResources(Appearance2.FontData, "Appearance2.FontData")
        Appearance2.ForceApplyResources = "FontData|"
        Me.lblYearMonth.Appearance = Appearance2
        resources.ApplyResources(Me.lblYearMonth, "lblYearMonth")
        Me.lblYearMonth.Name = "lblYearMonth"
        '
        'UltraLabel2
        '
        resources.ApplyResources(Appearance1, "Appearance1")
        resources.ApplyResources(Appearance1.FontData, "Appearance1.FontData")
        Appearance1.ForceApplyResources = "FontData|"
        Me.UltraLabel2.Appearance = Appearance1
        resources.ApplyResources(Me.UltraLabel2, "UltraLabel2")
        Me.UltraLabel2.Name = "UltraLabel2"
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
        'bwLoadClosedDate
        '
        '
        'uc醫師工獎列印
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.ReportViewer1)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "uc醫師工獎列印"
        Me.Panel1.ResumeLayout(False)
        CType(Me.cbxDoctor, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents ReportViewer1 As Microsoft.Reporting.WinForms.ReportViewer
    Friend WithEvents bwLoad As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwLoadRoot As System.ComponentModel.BackgroundWorker
    Friend WithEvents cbxDoctor As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel4 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents bwLoadClosedDate As System.ComponentModel.BackgroundWorker
    Friend WithEvents lblYearMonth As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
End Class
