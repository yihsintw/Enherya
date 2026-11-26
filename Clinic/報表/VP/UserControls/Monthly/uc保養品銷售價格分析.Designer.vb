<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class uc保養品銷售價格分析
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
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(uc保養品銷售價格分析))
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnFind = New Infragistics.Win.Misc.UltraButton()
        Me.chkExcludePublic = New Infragistics.Win.UltraWinEditors.UltraCheckEditor()
        Me.cboProdName = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel()
        Me.cboCat = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.cboRoot = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.lblSearchRange = New Infragistics.Win.Misc.UltraLabel()
        Me.ReportViewer1 = New Microsoft.Reporting.WinForms.ReportViewer()
        Me.bwLoad = New System.ComponentModel.BackgroundWorker()
        Me.bwLoadRoot = New System.ComponentModel.BackgroundWorker()
        Me.ucYM = New Clinic13.ucYearMonth()
        Me.UcYearMonth1 = New Clinic13.ucYearMonth()
        Me.Panel1.SuspendLayout()
        CType(Me.chkExcludePublic, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cboProdName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cboCat, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cboRoot, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.UcYearMonth1)
        Me.Panel1.Controls.Add(Me.btnFind)
        Me.Panel1.Controls.Add(Me.chkExcludePublic)
        Me.Panel1.Controls.Add(Me.cboProdName)
        Me.Panel1.Controls.Add(Me.UltraLabel3)
        Me.Panel1.Controls.Add(Me.cboCat)
        Me.Panel1.Controls.Add(Me.UltraLabel2)
        Me.Panel1.Controls.Add(Me.cboRoot)
        Me.Panel1.Controls.Add(Me.UltraLabel1)
        Me.Panel1.Controls.Add(Me.ucYM)
        Me.Panel1.Controls.Add(Me.lblSearchRange)
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Name = "Panel1"
        '
        'btnFind
        '
        resources.ApplyResources(Me.btnFind, "btnFind")
        Me.btnFind.Name = "btnFind"
        '
        'chkExcludePublic
        '
        resources.ApplyResources(Appearance5.FontData, "Appearance5.FontData")
        resources.ApplyResources(Appearance5, "Appearance5")
        Appearance5.ForceApplyResources = "FontData|"
        Me.chkExcludePublic.Appearance = Appearance5
        Me.chkExcludePublic.CheckAlign = System.Drawing.ContentAlignment.MiddleRight
        resources.ApplyResources(Me.chkExcludePublic, "chkExcludePublic")
        Me.chkExcludePublic.Name = "chkExcludePublic"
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
        Me.ReportViewer1.ServerReport.BearerToken = Nothing
        Me.ReportViewer1.ZoomMode = Microsoft.Reporting.WinForms.ZoomMode.PageWidth
        '
        'bwLoad
        '
        '
        'bwLoadRoot
        '
        '
        'ucYM
        '
        Me.ucYM.AllowNull = False
        'Me.ucYM.DataValue = New Date(2021, 9, 1, 0, 0, 0, 0)
        resources.ApplyResources(Me.ucYM, "ucYM")
        'Me.ucYM.Month = 9
        Me.ucYM.Name = "ucYM"
        Me.ucYM.OpenFullPermission = False
        Me.ucYM.PermissionType = BeautyDAL.BaseUserControl.enuPermissionType.Limited
        Me.ucYM.SizeInPoints = 0!
        'Me.ucYM.Year = 2021
        '
        'UcYearMonth1
        '
        Me.UcYearMonth1.AllowNull = False
        'Me.UcYearMonth1.DataValue = New Date(2021, 9, 1, 0, 0, 0, 0)
        resources.ApplyResources(Me.UcYearMonth1, "UcYearMonth1")
        'Me.UcYearMonth1.Month = 9
        Me.UcYearMonth1.Name = "UcYearMonth1"
        Me.UcYearMonth1.OpenFullPermission = False
        Me.UcYearMonth1.PermissionType = BeautyDAL.BaseUserControl.enuPermissionType.Limited
        Me.UcYearMonth1.SizeInPoints = 0!
        'Me.UcYearMonth1.Year = 2021
        '
        'uc保養品銷售價格分析
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.ReportViewer1)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "uc保養品銷售價格分析"
        Me.Panel1.ResumeLayout(False)
        CType(Me.chkExcludePublic, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cboProdName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cboCat, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cboRoot, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents lblSearchRange As Infragistics.Win.Misc.UltraLabel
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
    Friend WithEvents chkExcludePublic As Infragistics.Win.UltraWinEditors.UltraCheckEditor
    Friend WithEvents ucYM As ucYearMonth
    Friend WithEvents UcYearMonth1 As ucYearMonth
End Class
