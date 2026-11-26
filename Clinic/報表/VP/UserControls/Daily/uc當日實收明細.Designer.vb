<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class uc當日實收明細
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(uc當日實收明細))
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnFind = New Infragistics.Win.Misc.UltraButton()
        Me.cboCreateId = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.dtpRec = New Infragistics.Win.UltraWinEditors.UltraDateTimeEditor()
        Me.cboRec = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.lblSearchRange = New Infragistics.Win.Misc.UltraLabel()
        Me.ReportViewer1 = New Microsoft.Reporting.WinForms.ReportViewer()
        Me.bwLoad = New System.ComponentModel.BackgroundWorker()
        Me.bwLoadEmp = New System.ComponentModel.BackgroundWorker()
        Me.Panel1.SuspendLayout()
        CType(Me.cboCreateId, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtpRec, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cboRec, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.btnFind)
        Me.Panel1.Controls.Add(Me.cboCreateId)
        Me.Panel1.Controls.Add(Me.UltraLabel1)
        Me.Panel1.Controls.Add(Me.dtpRec)
        Me.Panel1.Controls.Add(Me.cboRec)
        Me.Panel1.Controls.Add(Me.lblSearchRange)
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Name = "Panel1"
        '
        'btnFind
        '
        resources.ApplyResources(Me.btnFind, "btnFind")
        Me.btnFind.Name = "btnFind"
        '
        'cboCreateId
        '
        resources.ApplyResources(Me.cboCreateId, "cboCreateId")
        Me.cboCreateId.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cboCreateId.Name = "cboCreateId"
        '
        'UltraLabel1
        '
        resources.ApplyResources(Appearance1, "Appearance1")
        resources.ApplyResources(Appearance1.FontData, "Appearance1.FontData")
        Appearance1.ForceApplyResources = "FontData|"
        Me.UltraLabel1.Appearance = Appearance1
        resources.ApplyResources(Me.UltraLabel1, "UltraLabel1")
        Me.UltraLabel1.Name = "UltraLabel1"
        '
        'dtpRec
        '
        resources.ApplyResources(Me.dtpRec, "dtpRec")
        Me.dtpRec.DateTime = New Date(2019, 5, 17, 0, 0, 0, 0)
        Me.dtpRec.FormatProvider = New System.Globalization.CultureInfo("zh-TW")
        Me.dtpRec.Name = "dtpRec"
        Me.dtpRec.Value = New Date(2019, 5, 17, 0, 0, 0, 0)
        '
        'cboRec
        '
        resources.ApplyResources(Me.cboRec, "cboRec")
        Me.cboRec.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cboRec.Name = "cboRec"
        '
        'lblSearchRange
        '
        resources.ApplyResources(Appearance2, "Appearance2")
        resources.ApplyResources(Appearance2.FontData, "Appearance2.FontData")
        Appearance2.ForceApplyResources = "FontData|"
        Me.lblSearchRange.Appearance = Appearance2
        resources.ApplyResources(Me.lblSearchRange, "lblSearchRange")
        Me.lblSearchRange.Name = "lblSearchRange"
        '
        'ReportViewer1
        '
        resources.ApplyResources(Me.ReportViewer1, "ReportViewer1")
        Me.ReportViewer1.Name = "ReportViewer1"
        Me.ReportViewer1.ServerReport.BearerToken = Nothing
        Me.ReportViewer1.ZoomMode = Microsoft.Reporting.WinForms.ZoomMode.PageWidth
        '
        'bwLoad
        '
        '
        'bwLoadEmp
        '
        '
        'uc當日實收明細
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.ReportViewer1)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "uc當日實收明細"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.cboCreateId, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtpRec, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cboRec, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents lblSearchRange As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents ReportViewer1 As Microsoft.Reporting.WinForms.ReportViewer
    Friend WithEvents btnFind As Infragistics.Win.Misc.UltraButton
    Friend WithEvents bwLoad As System.ComponentModel.BackgroundWorker
    Friend WithEvents dtpRec As Infragistics.Win.UltraWinEditors.UltraDateTimeEditor
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents cboCreateId As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents bwLoadEmp As System.ComponentModel.BackgroundWorker
    Friend WithEvents cboRec As Infragistics.Win.UltraWinEditors.UltraComboEditor
End Class
