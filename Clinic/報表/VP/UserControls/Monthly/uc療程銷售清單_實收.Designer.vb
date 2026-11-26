<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class uc療程銷售清單_實收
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(uc療程銷售清單_實收))
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnFind = New Infragistics.Win.Misc.UltraButton()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.btnCustSearch = New Infragistics.Win.Misc.UltraButton()
        Me.txtOrdEmpName = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel4 = New Infragistics.Win.Misc.UltraLabel()
        Me.dtpYrMon = New Clinic13.ucYearMonth()
        Me.UcYearMonth1 = New Clinic13.ucYearMonth()
        Me.lblSearchRange = New Infragistics.Win.Misc.UltraLabel()
        Me.ReportViewer1 = New Microsoft.Reporting.WinForms.ReportViewer()
        Me.bwLoad = New System.ComponentModel.BackgroundWorker()
        Me.bwLoadMaster = New System.ComponentModel.BackgroundWorker()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.cboDetail = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel()
        Me.cboItem = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.cboMaster = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.txtOrdEmpName, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel3.SuspendLayout()
        CType(Me.cboDetail, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cboItem, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cboMaster, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.btnFind)
        Me.Panel1.Controls.Add(Me.Panel2)
        Me.Panel1.Controls.Add(Me.dtpYrMon)
        Me.Panel1.Controls.Add(Me.UcYearMonth1)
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
        Me.Panel2.Controls.Add(Me.btnCustSearch)
        Me.Panel2.Controls.Add(Me.txtOrdEmpName)
        Me.Panel2.Controls.Add(Me.UltraLabel4)
        resources.ApplyResources(Me.Panel2, "Panel2")
        Me.Panel2.Name = "Panel2"
        '
        'btnCustSearch
        '
        Appearance6.Image = Global.Clinic13.My.Resources.Resources.sil_male
        resources.ApplyResources(Appearance6.FontData, "Appearance6.FontData")
        resources.ApplyResources(Appearance6, "Appearance6")
        Appearance6.ForceApplyResources = "FontData|"
        Me.btnCustSearch.Appearance = Appearance6
        resources.ApplyResources(Me.btnCustSearch, "btnCustSearch")
        Me.btnCustSearch.Name = "btnCustSearch"
        '
        'txtOrdEmpName
        '
        resources.ApplyResources(Me.txtOrdEmpName, "txtOrdEmpName")
        Me.txtOrdEmpName.Name = "txtOrdEmpName"
        Me.txtOrdEmpName.ReadOnly = True
        '
        'UltraLabel4
        '
        resources.ApplyResources(Appearance7, "Appearance7")
        resources.ApplyResources(Appearance7.FontData, "Appearance7.FontData")
        Appearance7.ForceApplyResources = "FontData|"
        Me.UltraLabel4.Appearance = Appearance7
        resources.ApplyResources(Me.UltraLabel4, "UltraLabel4")
        Me.UltraLabel4.Name = "UltraLabel4"
        '
        'dtpYrMon
        '
        Me.dtpYrMon.AllowNull = False
        'Me.dtpYrMon.DataValue = New Date(2023, 8, 1, 0, 0, 0, 0)
        resources.ApplyResources(Me.dtpYrMon, "dtpYrMon")
        'Me.dtpYrMon.Month = 8
        Me.dtpYrMon.Name = "dtpYrMon"
        Me.dtpYrMon.OpenFullPermission = False
        Me.dtpYrMon.PermissionType = BeautyDAL.BaseUserControl.enuPermissionType.Limited
        Me.dtpYrMon.SizeInPoints = 0!
        'Me.dtpYrMon.Year = 2023
        '
        'UcYearMonth1
        '
        Me.UcYearMonth1.AllowNull = False
        resources.ApplyResources(Me.UcYearMonth1, "UcYearMonth1")
        Me.UcYearMonth1.Month = 0
        Me.UcYearMonth1.Name = "UcYearMonth1"
        Me.UcYearMonth1.OpenFullPermission = False
        Me.UcYearMonth1.PermissionType = BeautyDAL.BaseUserControl.enuPermissionType.Limited
        Me.UcYearMonth1.SizeInPoints = 0!
        Me.UcYearMonth1.Year = 2021
        '
        'lblSearchRange
        '
        resources.ApplyResources(Appearance12, "Appearance12")
        resources.ApplyResources(Appearance12.FontData, "Appearance12.FontData")
        Appearance12.ForceApplyResources = "FontData|"
        Me.lblSearchRange.Appearance = Appearance12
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
        'bwLoadMaster
        '
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.cboDetail)
        Me.Panel3.Controls.Add(Me.UltraLabel3)
        Me.Panel3.Controls.Add(Me.cboItem)
        Me.Panel3.Controls.Add(Me.UltraLabel2)
        Me.Panel3.Controls.Add(Me.cboMaster)
        Me.Panel3.Controls.Add(Me.UltraLabel1)
        resources.ApplyResources(Me.Panel3, "Panel3")
        Me.Panel3.Name = "Panel3"
        '
        'cboDetail
        '
        resources.ApplyResources(Me.cboDetail, "cboDetail")
        Me.cboDetail.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cboDetail.Name = "cboDetail"
        '
        'UltraLabel3
        '
        resources.ApplyResources(Appearance8, "Appearance8")
        resources.ApplyResources(Appearance8.FontData, "Appearance8.FontData")
        Appearance8.ForceApplyResources = "FontData|"
        Me.UltraLabel3.Appearance = Appearance8
        resources.ApplyResources(Me.UltraLabel3, "UltraLabel3")
        Me.UltraLabel3.Name = "UltraLabel3"
        '
        'cboItem
        '
        resources.ApplyResources(Me.cboItem, "cboItem")
        Me.cboItem.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cboItem.Name = "cboItem"
        '
        'UltraLabel2
        '
        resources.ApplyResources(Appearance9, "Appearance9")
        resources.ApplyResources(Appearance9.FontData, "Appearance9.FontData")
        Appearance9.ForceApplyResources = "FontData|"
        Me.UltraLabel2.Appearance = Appearance9
        resources.ApplyResources(Me.UltraLabel2, "UltraLabel2")
        Me.UltraLabel2.Name = "UltraLabel2"
        '
        'cboMaster
        '
        resources.ApplyResources(Me.cboMaster, "cboMaster")
        Me.cboMaster.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cboMaster.Name = "cboMaster"
        '
        'UltraLabel1
        '
        resources.ApplyResources(Appearance5, "Appearance5")
        resources.ApplyResources(Appearance5.FontData, "Appearance5.FontData")
        Appearance5.ForceApplyResources = "FontData|"
        Me.UltraLabel1.Appearance = Appearance5
        resources.ApplyResources(Me.UltraLabel1, "UltraLabel1")
        Me.UltraLabel1.Name = "UltraLabel1"
        '
        'uc療程銷售清單_實收
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.ReportViewer1)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "uc療程銷售清單_實收"
        Me.Panel1.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        CType(Me.txtOrdEmpName, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel3.ResumeLayout(False)
        CType(Me.cboDetail, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cboItem, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cboMaster, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents lblSearchRange As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents ReportViewer1 As Microsoft.Reporting.WinForms.ReportViewer
    Friend WithEvents btnFind As Infragistics.Win.Misc.UltraButton
    Friend WithEvents bwLoad As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwLoadMaster As System.ComponentModel.BackgroundWorker
    Friend WithEvents dtpYrMon As ucYearMonth
    Friend WithEvents UcYearMonth1 As ucYearMonth
    Friend WithEvents Panel2 As Panel
    Friend WithEvents btnCustSearch As Infragistics.Win.Misc.UltraButton
    Friend WithEvents txtOrdEmpName As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel4 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents cboDetail As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel3 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents cboItem As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents cboMaster As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
End Class
