<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class uc重要銷售項目統計表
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(uc重要銷售項目統計表))
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.cboEmpName = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.lblEmpName = New Infragistics.Win.Misc.UltraLabel()
        Me.btnFind = New Infragistics.Win.Misc.UltraButton()
        Me.cboCriticalItem = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.pnlEmp = New System.Windows.Forms.Panel()
        Me.cboItemType = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.dtpYrMon = New Clinic13.ucYearMonth()
        Me.lblSearchRange = New Infragistics.Win.Misc.UltraLabel()
        Me.ReportViewer1 = New Microsoft.Reporting.WinForms.ReportViewer()
        Me.bwLoad = New System.ComponentModel.BackgroundWorker()
        Me.bwLoadEmp = New System.ComponentModel.BackgroundWorker()
        Me.Panel1.SuspendLayout()
        CType(Me.cboEmpName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cboCriticalItem, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlEmp.SuspendLayout()
        CType(Me.cboItemType, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.cboEmpName)
        Me.Panel1.Controls.Add(Me.lblEmpName)
        Me.Panel1.Controls.Add(Me.btnFind)
        Me.Panel1.Controls.Add(Me.cboCriticalItem)
        Me.Panel1.Controls.Add(Me.UltraLabel2)
        Me.Panel1.Controls.Add(Me.pnlEmp)
        Me.Panel1.Controls.Add(Me.dtpYrMon)
        Me.Panel1.Controls.Add(Me.lblSearchRange)
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Name = "Panel1"
        '
        'cboEmpName
        '
        resources.ApplyResources(Me.cboEmpName, "cboEmpName")
        Me.cboEmpName.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cboEmpName.Name = "cboEmpName"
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
        'btnFind
        '
        resources.ApplyResources(Me.btnFind, "btnFind")
        Me.btnFind.Name = "btnFind"
        '
        'cboCriticalItem
        '
        resources.ApplyResources(Me.cboCriticalItem, "cboCriticalItem")
        Me.cboCriticalItem.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cboCriticalItem.Name = "cboCriticalItem"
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
        'pnlEmp
        '
        Me.pnlEmp.Controls.Add(Me.cboItemType)
        Me.pnlEmp.Controls.Add(Me.UltraLabel1)
        resources.ApplyResources(Me.pnlEmp, "pnlEmp")
        Me.pnlEmp.Name = "pnlEmp"
        '
        'cboItemType
        '
        resources.ApplyResources(Me.cboItemType, "cboItemType")
        Me.cboItemType.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cboItemType.Name = "cboItemType"
        '
        'UltraLabel1
        '
        resources.ApplyResources(Appearance3, "Appearance3")
        resources.ApplyResources(Appearance3.FontData, "Appearance3.FontData")
        Appearance3.ForceApplyResources = "FontData|"
        Me.UltraLabel1.Appearance = Appearance3
        resources.ApplyResources(Me.UltraLabel1, "UltraLabel1")
        Me.UltraLabel1.Name = "UltraLabel1"
        '
        'dtpYrMon
        '
        'Me.dtpYrMon.DataValue = New Date(2013, 6, 1, 0, 0, 0, 0)
        resources.ApplyResources(Me.dtpYrMon, "dtpYrMon")
        'Me.dtpYrMon.Month = 6
        Me.dtpYrMon.Name = "dtpYrMon"
        'Me.dtpYrMon.Year = 2013
        '
        'lblSearchRange
        '
        resources.ApplyResources(Appearance4, "Appearance4")
        resources.ApplyResources(Appearance4.FontData, "Appearance4.FontData")
        Appearance4.ForceApplyResources = "FontData|"
        Me.lblSearchRange.Appearance = Appearance4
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
        'bwLoadEmp
        '
        '
        'uc重要銷售項目統計表
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.ReportViewer1)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "uc重要銷售項目統計表"
        Me.Panel1.ResumeLayout(False)
        CType(Me.cboEmpName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cboCriticalItem, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlEmp.ResumeLayout(False)
        CType(Me.cboItemType, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents lblSearchRange As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents ReportViewer1 As Microsoft.Reporting.WinForms.ReportViewer
    Friend WithEvents btnFind As Infragistics.Win.Misc.UltraButton
    Friend WithEvents bwLoad As System.ComponentModel.BackgroundWorker
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents cboItemType As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents pnlEmp As System.Windows.Forms.Panel
    Friend WithEvents bwLoadEmp As System.ComponentModel.BackgroundWorker
    Friend WithEvents dtpYrMon As Clinic13.ucYearMonth
    Friend WithEvents cboCriticalItem As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents cboEmpName As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents lblEmpName As Infragistics.Win.Misc.UltraLabel

End Class
