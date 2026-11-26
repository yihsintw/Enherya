<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class uc療程執行統計分析
    Inherits BaseUserControl ' System.Windows.Forms.UserControl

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
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(uc療程執行統計分析))
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnReset = New Infragistics.Win.Misc.UltraButton()
        Me.btnFind = New Infragistics.Win.Misc.UltraButton()
        Me.pnlEmp = New System.Windows.Forms.Panel()
        Me.btnCustSearch = New Infragistics.Win.Misc.UltraButton()
        Me.txtOrdEmpName = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.lblSearchRange = New Infragistics.Win.Misc.UltraLabel()
        Me.cboHealItem = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.cboHealMaster = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel5 = New Infragistics.Win.Misc.UltraLabel()
        Me.ucYr = New Clinic13.ucYear()
        Me.UltraLabel8 = New Infragistics.Win.Misc.UltraLabel()
        Me.ReportViewer1 = New Microsoft.Reporting.WinForms.ReportViewer()
        Me.bwLoad = New System.ComponentModel.BackgroundWorker()
        Me.bwLoadMaster = New System.ComponentModel.BackgroundWorker()
        Me.UcYearMonth2 = New Clinic13.ucYearMonth()
        Me.Panel1.SuspendLayout()
        Me.pnlEmp.SuspendLayout()
        CType(Me.txtOrdEmpName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cboHealItem, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cboHealMaster, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.btnReset)
        Me.Panel1.Controls.Add(Me.btnFind)
        Me.Panel1.Controls.Add(Me.pnlEmp)
        Me.Panel1.Controls.Add(Me.lblSearchRange)
        Me.Panel1.Controls.Add(Me.cboHealItem)
        Me.Panel1.Controls.Add(Me.UltraLabel1)
        Me.Panel1.Controls.Add(Me.cboHealMaster)
        Me.Panel1.Controls.Add(Me.UltraLabel5)
        Me.Panel1.Controls.Add(Me.ucYr)
        Me.Panel1.Controls.Add(Me.UltraLabel8)
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Name = "Panel1"
        '
        'btnReset
        '
        resources.ApplyResources(Appearance8, "Appearance8")
        resources.ApplyResources(Appearance8.FontData, "Appearance8.FontData")
        Appearance8.ForceApplyResources = "FontData|"
        Me.btnReset.Appearance = Appearance8
        Me.btnReset.ButtonStyle = Infragistics.Win.UIElementButtonStyle.ButtonSoft
        resources.ApplyResources(Me.btnReset, "btnReset")
        Me.btnReset.Name = "btnReset"
        '
        'btnFind
        '
        resources.ApplyResources(Me.btnFind, "btnFind")
        Me.btnFind.Name = "btnFind"
        '
        'pnlEmp
        '
        Me.pnlEmp.Controls.Add(Me.btnCustSearch)
        Me.pnlEmp.Controls.Add(Me.txtOrdEmpName)
        resources.ApplyResources(Me.pnlEmp, "pnlEmp")
        Me.pnlEmp.Name = "pnlEmp"
        '
        'btnCustSearch
        '
        Appearance2.Image = Global.Clinic13.My.Resources.Resources.sil_male
        resources.ApplyResources(Appearance2.FontData, "Appearance2.FontData")
        resources.ApplyResources(Appearance2, "Appearance2")
        Appearance2.ForceApplyResources = "FontData|"
        Me.btnCustSearch.Appearance = Appearance2
        resources.ApplyResources(Me.btnCustSearch, "btnCustSearch")
        Me.btnCustSearch.Name = "btnCustSearch"
        '
        'txtOrdEmpName
        '
        resources.ApplyResources(Me.txtOrdEmpName, "txtOrdEmpName")
        Me.txtOrdEmpName.Name = "txtOrdEmpName"
        Me.txtOrdEmpName.ReadOnly = True
        '
        'lblSearchRange
        '
        resources.ApplyResources(Appearance3, "Appearance3")
        resources.ApplyResources(Appearance3.FontData, "Appearance3.FontData")
        Appearance3.ForceApplyResources = "FontData|"
        Me.lblSearchRange.Appearance = Appearance3
        resources.ApplyResources(Me.lblSearchRange, "lblSearchRange")
        Me.lblSearchRange.Name = "lblSearchRange"
        '
        'cboHealItem
        '
        resources.ApplyResources(Me.cboHealItem, "cboHealItem")
        Me.cboHealItem.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cboHealItem.Name = "cboHealItem"
        '
        'UltraLabel1
        '
        resources.ApplyResources(Appearance14, "Appearance14")
        resources.ApplyResources(Appearance14.FontData, "Appearance14.FontData")
        Appearance14.ForceApplyResources = "FontData|"
        Me.UltraLabel1.Appearance = Appearance14
        resources.ApplyResources(Me.UltraLabel1, "UltraLabel1")
        Me.UltraLabel1.Name = "UltraLabel1"
        '
        'cboHealMaster
        '
        resources.ApplyResources(Me.cboHealMaster, "cboHealMaster")
        Me.cboHealMaster.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cboHealMaster.Name = "cboHealMaster"
        '
        'UltraLabel5
        '
        resources.ApplyResources(Appearance15, "Appearance15")
        resources.ApplyResources(Appearance15.FontData, "Appearance15.FontData")
        Appearance15.ForceApplyResources = "FontData|"
        Me.UltraLabel5.Appearance = Appearance15
        resources.ApplyResources(Me.UltraLabel5, "UltraLabel5")
        Me.UltraLabel5.Name = "UltraLabel5"
        '
        'ucYr
        '
        resources.ApplyResources(Me.ucYr, "ucYr")
        Me.ucYr.Name = "ucYr"
        Me.ucYr.OpenFullPermission = False
        Me.ucYr.PermissionType = BeautyDAL.BaseUserControl.enuPermissionType.Limited
        Me.ucYr.SizeInPoints = 0!
        'Me.ucYr.Year = 2023
        '
        'UltraLabel8
        '
        resources.ApplyResources(Appearance4, "Appearance4")
        resources.ApplyResources(Appearance4.FontData, "Appearance4.FontData")
        Appearance4.ForceApplyResources = "FontData|"
        Me.UltraLabel8.Appearance = Appearance4
        resources.ApplyResources(Me.UltraLabel8, "UltraLabel8")
        Me.UltraLabel8.Name = "UltraLabel8"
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
        'bwLoadMaster
        '
        '
        'UcYearMonth2
        '
        Me.UcYearMonth2.AllowNull = False
        'Me.UcYearMonth2.DataValue = New Date(2023, 8, 1, 0, 0, 0, 0)
        resources.ApplyResources(Me.UcYearMonth2, "UcYearMonth2")
        'Me.UcYearMonth2.Month = 8
        Me.UcYearMonth2.Name = "UcYearMonth2"
        Me.UcYearMonth2.OpenFullPermission = False
        Me.UcYearMonth2.PermissionType = BeautyDAL.BaseUserControl.enuPermissionType.Limited
        Me.UcYearMonth2.SizeInPoints = 0!
        'Me.UcYearMonth2.Year = 2023
        '
        'uc療程執行統計分析
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.ReportViewer1)
        Me.Controls.Add(Me.UcYearMonth2)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "uc療程執行統計分析"
        Me.Panel1.ResumeLayout(False)
        Me.pnlEmp.ResumeLayout(False)
        CType(Me.txtOrdEmpName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cboHealItem, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cboHealMaster, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents lblSearchRange As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents ReportViewer1 As Microsoft.Reporting.WinForms.ReportViewer
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents bwLoad As System.ComponentModel.BackgroundWorker
    Friend WithEvents cboHealItem As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents bwLoadMaster As System.ComponentModel.BackgroundWorker
    Friend WithEvents UcYearMonth2 As ucYearMonth
    Friend WithEvents pnlEmp As Panel
    Friend WithEvents cboHealMaster As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents txtOrdEmpName As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents btnCustSearch As Infragistics.Win.Misc.UltraButton
    Friend WithEvents UltraLabel5 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents btnReset As Infragistics.Win.Misc.UltraButton
    Friend WithEvents btnFind As Infragistics.Win.Misc.UltraButton
    Friend WithEvents ucYr As ucYear
    Friend WithEvents UltraLabel8 As Infragistics.Win.Misc.UltraLabel
End Class
