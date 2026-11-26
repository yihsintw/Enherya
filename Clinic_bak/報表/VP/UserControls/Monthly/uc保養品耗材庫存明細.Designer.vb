<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class uc保養品耗材庫存明細
    Inherits BaseUserControl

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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(uc保養品耗材庫存明細))
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnFind = New Infragistics.Win.Misc.UltraButton()
        Me.cboProdName = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel()
        Me.cboCat = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.cboRoot = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.cbxCloseDate = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel4 = New Infragistics.Win.Misc.UltraLabel()
        Me.ReportViewer1 = New Microsoft.Reporting.WinForms.ReportViewer()
        Me.bwLoad = New System.ComponentModel.BackgroundWorker()
        Me.bwLoadRoot = New System.ComponentModel.BackgroundWorker()
        Me.bwLoadClosedDate = New System.ComponentModel.BackgroundWorker()
        Me.Panel1.SuspendLayout()
        CType(Me.cboProdName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cboCat, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cboRoot, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cbxCloseDate, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.btnFind)
        Me.Panel1.Controls.Add(Me.cboProdName)
        Me.Panel1.Controls.Add(Me.UltraLabel3)
        Me.Panel1.Controls.Add(Me.cboCat)
        Me.Panel1.Controls.Add(Me.UltraLabel2)
        Me.Panel1.Controls.Add(Me.cboRoot)
        Me.Panel1.Controls.Add(Me.UltraLabel1)
        Me.Panel1.Controls.Add(Me.cbxCloseDate)
        Me.Panel1.Controls.Add(Me.UltraLabel4)
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Name = "Panel1"
        '
        'btnFind
        '
        resources.ApplyResources(Me.btnFind, "btnFind")
        Me.btnFind.Name = "btnFind"
        '
        'cboProdName
        '
        resources.ApplyResources(Me.cboProdName, "cboProdName")
        Me.cboProdName.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cboProdName.Name = "cboProdName"
        '
        'UltraLabel3
        '
        resources.ApplyResources(Appearance3, "Appearance3")
        resources.ApplyResources(Appearance3.FontData, "Appearance3.FontData")
        Appearance3.ForceApplyResources = "FontData|"
        Me.UltraLabel3.Appearance = Appearance3
        resources.ApplyResources(Me.UltraLabel3, "UltraLabel3")
        Me.UltraLabel3.Name = "UltraLabel3"
        '
        'cboCat
        '
        resources.ApplyResources(Me.cboCat, "cboCat")
        Me.cboCat.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cboCat.Name = "cboCat"
        '
        'UltraLabel2
        '
        resources.ApplyResources(Appearance2, "Appearance2")
        resources.ApplyResources(Appearance2.FontData, "Appearance2.FontData")
        Appearance2.ForceApplyResources = "FontData|"
        Me.UltraLabel2.Appearance = Appearance2
        resources.ApplyResources(Me.UltraLabel2, "UltraLabel2")
        Me.UltraLabel2.Name = "UltraLabel2"
        '
        'cboRoot
        '
        resources.ApplyResources(Me.cboRoot, "cboRoot")
        Me.cboRoot.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cboRoot.Name = "cboRoot"
        '
        'UltraLabel1
        '
        resources.ApplyResources(Appearance4, "Appearance4")
        resources.ApplyResources(Appearance4.FontData, "Appearance4.FontData")
        Appearance4.ForceApplyResources = "FontData|"
        Me.UltraLabel1.Appearance = Appearance4
        resources.ApplyResources(Me.UltraLabel1, "UltraLabel1")
        Me.UltraLabel1.Name = "UltraLabel1"
        '
        'cbxCloseDate
        '
        resources.ApplyResources(Me.cbxCloseDate, "cbxCloseDate")
        Me.cbxCloseDate.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cbxCloseDate.Name = "cbxCloseDate"
        '
        'UltraLabel4
        '
        resources.ApplyResources(Appearance1, "Appearance1")
        resources.ApplyResources(Appearance1.FontData, "Appearance1.FontData")
        Appearance1.ForceApplyResources = "FontData|"
        Me.UltraLabel4.Appearance = Appearance1
        resources.ApplyResources(Me.UltraLabel4, "UltraLabel4")
        Me.UltraLabel4.Name = "UltraLabel4"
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
        'bwLoadRoot
        '
        '
        'bwLoadClosedDate
        '
        '
        'uc保養品耗材庫存明細
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.ReportViewer1)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "uc保養品耗材庫存明細"
        Me.Panel1.ResumeLayout(False)
        CType(Me.cboProdName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cboCat, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cboRoot, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cbxCloseDate, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents ReportViewer1 As Microsoft.Reporting.WinForms.ReportViewer
    Friend WithEvents btnFind As Infragistics.Win.Misc.UltraButton
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents bwLoad As System.ComponentModel.BackgroundWorker
    Friend WithEvents cboRoot As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents cboProdName As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel3 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents cboCat As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents bwLoadRoot As System.ComponentModel.BackgroundWorker
    Friend WithEvents cbxCloseDate As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel4 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents bwLoadClosedDate As System.ComponentModel.BackgroundWorker

End Class
