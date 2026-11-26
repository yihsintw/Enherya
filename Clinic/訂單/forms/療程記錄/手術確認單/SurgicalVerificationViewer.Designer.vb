<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class SurgicalVerificationViewer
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(SurgicalVerificationViewer))
        Dim ReportDataSource1 As Microsoft.Reporting.WinForms.ReportDataSource = New Microsoft.Reporting.WinForms.ReportDataSource()
        Me.ord010BindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.clinicDataSet = New Clinic13.clinicDataSet()
        Me.ord010TableAdapter = New Clinic13.clinicDataSetTableAdapters.ord010TableAdapter()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.ReportViewer1 = New Microsoft.Reporting.WinForms.ReportViewer()
        Me.bwLoad = New System.ComponentModel.BackgroundWorker()
        Me.bwOrderItems = New System.ComponentModel.BackgroundWorker()
        Me.bwProdItems = New System.ComponentModel.BackgroundWorker()
        Me.bwOrderPayments = New System.ComponentModel.BackgroundWorker()
        Me.bwLog = New System.ComponentModel.BackgroundWorker()
        CType(Me.ord010BindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.clinicDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'clinicDataSet
        '
        Me.clinicDataSet.DataSetName = "clinicDataSet"
        Me.clinicDataSet.Locale = New System.Globalization.CultureInfo("en-US")
        Me.clinicDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'ord010TableAdapter
        '
        Me.ord010TableAdapter.ClearBeforeFill = True
        '
        'TableLayoutPanel1
        '
        resources.ApplyResources(Me.TableLayoutPanel1, "TableLayoutPanel1")
        Me.TableLayoutPanel1.Controls.Add(Me.ReportViewer1, 1, 0)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        '
        'ReportViewer1
        '
        resources.ApplyResources(Me.ReportViewer1, "ReportViewer1")
        ReportDataSource1.Name = "clinicDataSet_ord010"
        ReportDataSource1.Value = Me.ord010BindingSource
        Me.ReportViewer1.LocalReport.DataSources.Add(ReportDataSource1)
        Me.ReportViewer1.Name = "ReportViewer1"
        Me.ReportViewer1.ProcessingMode = Microsoft.Reporting.WinForms.ProcessingMode.Remote
        Me.ReportViewer1.ServerReport.BearerToken = Nothing
        Me.ReportViewer1.ZoomMode = Microsoft.Reporting.WinForms.ZoomMode.PageWidth
        '
        'bwLoad
        '
        '
        'bwOrderItems
        '
        '
        'bwProdItems
        '
        '
        'bwOrderPayments
        '
        '
        'bwLog
        '
        '
        'SurgicalVerificationViewer
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.TableLayoutPanel1)
        Me.KeyPreview = True
        Me.Name = "SurgicalVerificationViewer"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.ord010BindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.clinicDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ord010BindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents clinicDataSet As clinicDataSet
    Friend WithEvents ord010TableAdapter As Clinic13.clinicDataSetTableAdapters.ord010TableAdapter
    Friend WithEvents TableLayoutPanel1 As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents ReportViewer1 As Microsoft.Reporting.WinForms.ReportViewer
    Friend WithEvents bwLoad As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwOrderItems As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwProdItems As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwOrderPayments As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwLog As System.ComponentModel.BackgroundWorker
End Class
