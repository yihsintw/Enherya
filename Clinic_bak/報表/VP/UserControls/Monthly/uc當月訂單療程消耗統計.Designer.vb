<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class uc當月訂單療程消耗統計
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(uc當月訂單療程消耗統計))
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnFind = New Infragistics.Win.Misc.UltraButton()
        Me.chkDisplayUnUseAmount = New Infragistics.Win.UltraWinEditors.UltraCheckEditor()
        Me.pnlCategory = New System.Windows.Forms.Panel()
        Me.cboDetail = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel()
        Me.cboPart = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel5 = New Infragistics.Win.Misc.UltraLabel()
        Me.cboItem = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.cboMaster = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel4 = New Infragistics.Win.Misc.UltraLabel()
        Me.cboCreateId = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel6 = New Infragistics.Win.Misc.UltraLabel()
        Me.lblSearchRange = New Infragistics.Win.Misc.UltraLabel()
        Me.ReportViewer1 = New Microsoft.Reporting.WinForms.ReportViewer()
        Me.bwLoad = New System.ComponentModel.BackgroundWorker()
        Me.bwLoadEmp = New System.ComponentModel.BackgroundWorker()
        Me.bwLoadMaster = New System.ComponentModel.BackgroundWorker()
        Me.dtpYrMon = New Clinic13.ucYearMonth()
        Me.Panel1.SuspendLayout()
        CType(Me.chkDisplayUnUseAmount, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlCategory.SuspendLayout()
        CType(Me.cboDetail, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cboPart, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cboItem, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cboMaster, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cboCreateId, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.btnFind)
        Me.Panel1.Controls.Add(Me.chkDisplayUnUseAmount)
        Me.Panel1.Controls.Add(Me.pnlCategory)
        Me.Panel1.Controls.Add(Me.cboCreateId)
        Me.Panel1.Controls.Add(Me.UltraLabel6)
        Me.Panel1.Controls.Add(Me.dtpYrMon)
        Me.Panel1.Controls.Add(Me.lblSearchRange)
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Name = "Panel1"
        '
        'btnFind
        '
        resources.ApplyResources(Me.btnFind, "btnFind")
        Me.btnFind.Name = "btnFind"
        '
        'chkDisplayUnUseAmount
        '
        resources.ApplyResources(Appearance4.FontData, "Appearance4.FontData")
        resources.ApplyResources(Appearance4, "Appearance4")
        Appearance4.ForceApplyResources = "FontData|"
        Me.chkDisplayUnUseAmount.Appearance = Appearance4
        resources.ApplyResources(Me.chkDisplayUnUseAmount, "chkDisplayUnUseAmount")
        Me.chkDisplayUnUseAmount.Name = "chkDisplayUnUseAmount"
        '
        'pnlCategory
        '
        Me.pnlCategory.Controls.Add(Me.cboDetail)
        Me.pnlCategory.Controls.Add(Me.UltraLabel3)
        Me.pnlCategory.Controls.Add(Me.cboPart)
        Me.pnlCategory.Controls.Add(Me.UltraLabel5)
        Me.pnlCategory.Controls.Add(Me.cboItem)
        Me.pnlCategory.Controls.Add(Me.UltraLabel2)
        Me.pnlCategory.Controls.Add(Me.cboMaster)
        Me.pnlCategory.Controls.Add(Me.UltraLabel4)
        resources.ApplyResources(Me.pnlCategory, "pnlCategory")
        Me.pnlCategory.Name = "pnlCategory"
        '
        'cboDetail
        '
        resources.ApplyResources(Me.cboDetail, "cboDetail")
        Me.cboDetail.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cboDetail.Name = "cboDetail"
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
        'cboPart
        '
        resources.ApplyResources(Me.cboPart, "cboPart")
        Me.cboPart.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cboPart.Name = "cboPart"
        '
        'UltraLabel5
        '
        resources.ApplyResources(Appearance7, "Appearance7")
        resources.ApplyResources(Appearance7.FontData, "Appearance7.FontData")
        Appearance7.ForceApplyResources = "FontData|"
        Me.UltraLabel5.Appearance = Appearance7
        resources.ApplyResources(Me.UltraLabel5, "UltraLabel5")
        Me.UltraLabel5.Name = "UltraLabel5"
        '
        'cboItem
        '
        resources.ApplyResources(Me.cboItem, "cboItem")
        Me.cboItem.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cboItem.Name = "cboItem"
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
        'cboMaster
        '
        resources.ApplyResources(Me.cboMaster, "cboMaster")
        Me.cboMaster.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cboMaster.Name = "cboMaster"
        '
        'UltraLabel4
        '
        resources.ApplyResources(Appearance6, "Appearance6")
        resources.ApplyResources(Appearance6.FontData, "Appearance6.FontData")
        Appearance6.ForceApplyResources = "FontData|"
        Me.UltraLabel4.Appearance = Appearance6
        resources.ApplyResources(Me.UltraLabel4, "UltraLabel4")
        Me.UltraLabel4.Name = "UltraLabel4"
        '
        'cboCreateId
        '
        resources.ApplyResources(Me.cboCreateId, "cboCreateId")
        Me.cboCreateId.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cboCreateId.Name = "cboCreateId"
        '
        'UltraLabel6
        '
        resources.ApplyResources(Appearance1, "Appearance1")
        resources.ApplyResources(Appearance1.FontData, "Appearance1.FontData")
        Appearance1.ForceApplyResources = "FontData|"
        Me.UltraLabel6.Appearance = Appearance1
        resources.ApplyResources(Me.UltraLabel6, "UltraLabel6")
        Me.UltraLabel6.Name = "UltraLabel6"
        '
        'lblSearchRange
        '
        resources.ApplyResources(Appearance8, "Appearance8")
        resources.ApplyResources(Appearance8.FontData, "Appearance8.FontData")
        Appearance8.ForceApplyResources = "FontData|"
        Me.lblSearchRange.Appearance = Appearance8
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
        'bwLoadMaster
        '
        '
        'dtpYrMon
        '
        Me.dtpYrMon.AllowNull = False
        resources.ApplyResources(Me.dtpYrMon, "dtpYrMon")
        'Me.dtpYrMon.Month = 9
        Me.dtpYrMon.Name = "dtpYrMon"
        Me.dtpYrMon.OpenFullPermission = False
        Me.dtpYrMon.PermissionType = BeautyDAL.BaseUserControl.enuPermissionType.Limited
        Me.dtpYrMon.SizeInPoints = 0!
        'Me.dtpYrMon.Year = 2021
        '
        'uc當月訂單療程消耗統計
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.ReportViewer1)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "uc當月訂單療程消耗統計"
        Me.Panel1.ResumeLayout(False)
        CType(Me.chkDisplayUnUseAmount, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlCategory.ResumeLayout(False)
        CType(Me.cboDetail, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cboPart, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cboItem, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cboMaster, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cboCreateId, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents lblSearchRange As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents ReportViewer1 As Microsoft.Reporting.WinForms.ReportViewer
    Friend WithEvents btnFind As Infragistics.Win.Misc.UltraButton
    Friend WithEvents bwLoad As System.ComponentModel.BackgroundWorker
    Friend WithEvents pnlCategory As System.Windows.Forms.Panel
    Friend WithEvents bwLoadEmp As System.ComponentModel.BackgroundWorker
    Friend WithEvents cboDetail As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel3 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents cboItem As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents cboMaster As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel4 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents bwLoadMaster As System.ComponentModel.BackgroundWorker
    Friend WithEvents cboPart As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel5 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents chkDisplayUnUseAmount As Infragistics.Win.UltraWinEditors.UltraCheckEditor
    Friend WithEvents UltraLabel6 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents cboCreateId As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents dtpYrMon As ucYearMonth
End Class
