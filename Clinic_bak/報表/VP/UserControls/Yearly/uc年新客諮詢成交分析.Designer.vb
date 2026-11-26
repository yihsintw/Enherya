<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class uc年新客諮詢成交分析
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(uc年新客諮詢成交分析))
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnFind = New Infragistics.Win.Misc.UltraButton()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.cboOnlineEditor = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.rbtnOnlineEditor = New System.Windows.Forms.RadioButton()
        Me.cboNewCustType = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.rbtnNewCustType = New System.Windows.Forms.RadioButton()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.ucYr = New Clinic13.ucYear()
        Me.UcYear1 = New Clinic13.ucYear()
        Me.lblSearchRange = New Infragistics.Win.Misc.UltraLabel()
        Me.ReportViewer1 = New Microsoft.Reporting.WinForms.ReportViewer()
        Me.bwLoad = New System.ComponentModel.BackgroundWorker()
        Me.bwInitLoad = New System.ComponentModel.BackgroundWorker()
        Me.UcYearMonth1 = New Clinic13.ucYearMonth()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.cboOnlineEditor, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cboNewCustType, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.btnFind)
        Me.Panel1.Controls.Add(Me.Panel2)
        Me.Panel1.Controls.Add(Me.Panel3)
        Me.Panel1.Controls.Add(Me.ucYr)
        Me.Panel1.Controls.Add(Me.UcYear1)
        Me.Panel1.Controls.Add(Me.lblSearchRange)
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Name = "Panel1"
        '
        'btnFind
        '
        resources.ApplyResources(Me.btnFind, "btnFind")
        Me.btnFind.Name = "btnFind"
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.cboOnlineEditor)
        Me.Panel2.Controls.Add(Me.rbtnOnlineEditor)
        Me.Panel2.Controls.Add(Me.cboNewCustType)
        Me.Panel2.Controls.Add(Me.rbtnNewCustType)
        resources.ApplyResources(Me.Panel2, "Panel2")
        Me.Panel2.Name = "Panel2"
        '
        'cboOnlineEditor
        '
        resources.ApplyResources(Me.cboOnlineEditor, "cboOnlineEditor")
        Me.cboOnlineEditor.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cboOnlineEditor.Name = "cboOnlineEditor"
        '
        'rbtnOnlineEditor
        '
        resources.ApplyResources(Me.rbtnOnlineEditor, "rbtnOnlineEditor")
        Me.rbtnOnlineEditor.Name = "rbtnOnlineEditor"
        Me.rbtnOnlineEditor.TabStop = True
        Me.rbtnOnlineEditor.UseVisualStyleBackColor = True
        '
        'cboNewCustType
        '
        resources.ApplyResources(Me.cboNewCustType, "cboNewCustType")
        Me.cboNewCustType.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cboNewCustType.Name = "cboNewCustType"
        '
        'rbtnNewCustType
        '
        resources.ApplyResources(Me.rbtnNewCustType, "rbtnNewCustType")
        Me.rbtnNewCustType.Name = "rbtnNewCustType"
        Me.rbtnNewCustType.TabStop = True
        Me.rbtnNewCustType.UseVisualStyleBackColor = True
        '
        'Panel3
        '
        resources.ApplyResources(Me.Panel3, "Panel3")
        Me.Panel3.Name = "Panel3"
        '
        'ucYr
        '
        resources.ApplyResources(Me.ucYr, "ucYr")
        Me.ucYr.Name = "ucYr"
        Me.ucYr.OpenFullPermission = False
        Me.ucYr.PermissionType = BeautyDAL.BaseUserControl.enuPermissionType.Limited
        Me.ucYr.SizeInPoints = 0!
        Me.ucYr.Year = 2021
        '
        'UcYear1
        '
        resources.ApplyResources(Me.UcYear1, "UcYear1")
        Me.UcYear1.Name = "UcYear1"
        Me.UcYear1.OpenFullPermission = False
        Me.UcYear1.PermissionType = BeautyDAL.BaseUserControl.enuPermissionType.Limited
        Me.UcYear1.SizeInPoints = 0!
        Me.UcYear1.Year = 2021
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
        'bwInitLoad
        '
        '
        'UcYearMonth1
        '
        Me.UcYearMonth1.AllowNull = False
        Me.UcYearMonth1.DataValue = New Date(2021, 9, 1, 0, 0, 0, 0)
        resources.ApplyResources(Me.UcYearMonth1, "UcYearMonth1")
        Me.UcYearMonth1.Month = 9
        Me.UcYearMonth1.Name = "UcYearMonth1"
        Me.UcYearMonth1.OpenFullPermission = False
        Me.UcYearMonth1.PermissionType = BeautyDAL.BaseUserControl.enuPermissionType.Limited
        Me.UcYearMonth1.SizeInPoints = 0!
        Me.UcYearMonth1.Year = 2021
        '
        'uc年新客諮詢成交分析
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.UcYearMonth1)
        Me.Controls.Add(Me.ReportViewer1)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "uc年新客諮詢成交分析"
        Me.Panel1.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        CType(Me.cboOnlineEditor, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cboNewCustType, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents lblSearchRange As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents ReportViewer1 As Microsoft.Reporting.WinForms.ReportViewer
    Friend WithEvents btnFind As Infragistics.Win.Misc.UltraButton
    Friend WithEvents bwLoad As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwInitLoad As System.ComponentModel.BackgroundWorker
    Friend WithEvents Panel2 As Panel
    Friend WithEvents cboOnlineEditor As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents rbtnOnlineEditor As RadioButton
    Friend WithEvents cboNewCustType As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents rbtnNewCustType As RadioButton
    Friend WithEvents Panel3 As Panel
    Friend WithEvents UcYearMonth1 As ucYearMonth
    Friend WithEvents ucYr As ucYear
    Friend WithEvents UcYear1 As ucYear
End Class
