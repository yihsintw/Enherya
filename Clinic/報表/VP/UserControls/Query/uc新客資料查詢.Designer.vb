<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class uc新客資料查詢
    Inherits BaseUserControl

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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(uc新客資料查詢))
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnFind = New Infragistics.Win.Misc.UltraButton()
        Me.chkOnlyFrequenterOrder = New Infragistics.Win.UltraWinEditors.UltraCheckEditor()
        Me.pnlEmp = New System.Windows.Forms.Panel()
        Me.cboCreateId = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.pnlDate = New System.Windows.Forms.Panel()
        Me.dtpYrMon = New Clinic13.ucYearMonth()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.ReportViewer1 = New Microsoft.Reporting.WinForms.ReportViewer()
        Me.bwLoad = New System.ComponentModel.BackgroundWorker()
        Me.bwLoadEmp = New System.ComponentModel.BackgroundWorker()
        Me.Panel1.SuspendLayout()
        CType(Me.chkOnlyFrequenterOrder, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlEmp.SuspendLayout()
        CType(Me.cboCreateId, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlDate.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.btnFind)
        Me.Panel1.Controls.Add(Me.chkOnlyFrequenterOrder)
        Me.Panel1.Controls.Add(Me.pnlEmp)
        Me.Panel1.Controls.Add(Me.pnlDate)
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Name = "Panel1"
        '
        'btnFind
        '
        resources.ApplyResources(Me.btnFind, "btnFind")
        Me.btnFind.Name = "btnFind"
        '
        'chkOnlyFrequenterOrder
        '
        resources.ApplyResources(Appearance2.FontData, "Appearance2.FontData")
        resources.ApplyResources(Appearance2, "Appearance2")
        Appearance2.ForceApplyResources = "FontData|"
        Me.chkOnlyFrequenterOrder.Appearance = Appearance2
        resources.ApplyResources(Me.chkOnlyFrequenterOrder, "chkOnlyFrequenterOrder")
        Me.chkOnlyFrequenterOrder.Name = "chkOnlyFrequenterOrder"
        '
        'pnlEmp
        '
        Me.pnlEmp.Controls.Add(Me.cboCreateId)
        Me.pnlEmp.Controls.Add(Me.UltraLabel1)
        resources.ApplyResources(Me.pnlEmp, "pnlEmp")
        Me.pnlEmp.Name = "pnlEmp"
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
        'pnlDate
        '
        Me.pnlDate.Controls.Add(Me.dtpYrMon)
        Me.pnlDate.Controls.Add(Me.UltraLabel2)
        resources.ApplyResources(Me.pnlDate, "pnlDate")
        Me.pnlDate.Name = "pnlDate"
        '
        'dtpYrMon
        '
        Me.dtpYrMon.AllowNull = False
        'Me.dtpYrMon.DataValue = New Date(2021, 10, 1, 0, 0, 0, 0)
        resources.ApplyResources(Me.dtpYrMon, "dtpYrMon")
        'Me.dtpYrMon.Month = 10
        Me.dtpYrMon.Name = "dtpYrMon"
        Me.dtpYrMon.OpenFullPermission = False
        Me.dtpYrMon.PermissionType = BeautyDAL.BaseUserControl.enuPermissionType.Limited
        Me.dtpYrMon.SizeInPoints = 0!
        'Me.dtpYrMon.Year = 2021
        '
        'UltraLabel2
        '
        resources.ApplyResources(Appearance5, "Appearance5")
        resources.ApplyResources(Appearance5.FontData, "Appearance5.FontData")
        Appearance5.ForceApplyResources = "FontData|"
        Me.UltraLabel2.Appearance = Appearance5
        resources.ApplyResources(Me.UltraLabel2, "UltraLabel2")
        Me.UltraLabel2.Name = "UltraLabel2"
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
        'uc新客資料查詢
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.ReportViewer1)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "uc新客資料查詢"
        Me.Panel1.ResumeLayout(False)
        CType(Me.chkOnlyFrequenterOrder, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlEmp.ResumeLayout(False)
        CType(Me.cboCreateId, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlDate.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents ReportViewer1 As Microsoft.Reporting.WinForms.ReportViewer
    Friend WithEvents btnFind As Infragistics.Win.Misc.UltraButton
    Friend WithEvents bwLoad As System.ComponentModel.BackgroundWorker
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents cboCreateId As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents pnlEmp As System.Windows.Forms.Panel
    Friend WithEvents bwLoadEmp As System.ComponentModel.BackgroundWorker
    Friend WithEvents pnlDate As Panel
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents chkOnlyFrequenterOrder As Infragistics.Win.UltraWinEditors.UltraCheckEditor
    Friend WithEvents dtpYrMon As ucYearMonth
End Class
