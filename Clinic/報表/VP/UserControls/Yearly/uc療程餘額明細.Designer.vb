<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class uc療程餘額明細
    Inherits BaseUserControl 'BaseBea System.Windows.Forms.b.UserControl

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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(uc療程餘額明細))
        Dim Appearance10 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.pnlEmp = New System.Windows.Forms.Panel()
        Me.btnCustSearch = New Infragistics.Win.Misc.UltraButton()
        Me.txtOrdEmpName = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.lblSearchRange = New Infragistics.Win.Misc.UltraLabel()
        Me.cboHealDetail = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel()
        Me.cboHealPart = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.cboHealItem = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.cboHealMaster = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel5 = New Infragistics.Win.Misc.UltraLabel()
        Me.ReportViewer1 = New Microsoft.Reporting.WinForms.ReportViewer()
        Me.bwLoad = New System.ComponentModel.BackgroundWorker()
        Me.bwLoadMaster = New System.ComponentModel.BackgroundWorker()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.btnReset = New Infragistics.Win.Misc.UltraButton()
        Me.btnFind = New Infragistics.Win.Misc.UltraButton()
        Me.txtMonths = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel11 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.ucOrdDateEnd = New Clinic13.ucYearMonthOpt()
        Me.UltraLabel6 = New Infragistics.Win.Misc.UltraLabel()
        Me.ucOrdDateFrom = New Clinic13.ucYearMonthOpt()
        Me.UltraLabel4 = New Infragistics.Win.Misc.UltraLabel()
        Me.UcYearMonth2 = New Clinic13.ucYearMonth()
        Me.Panel1.SuspendLayout()
        Me.pnlEmp.SuspendLayout()
        CType(Me.txtOrdEmpName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cboHealDetail, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cboHealPart, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cboHealItem, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cboHealMaster, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        CType(Me.txtMonths, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel3.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.pnlEmp)
        Me.Panel1.Controls.Add(Me.lblSearchRange)
        Me.Panel1.Controls.Add(Me.cboHealDetail)
        Me.Panel1.Controls.Add(Me.UltraLabel3)
        Me.Panel1.Controls.Add(Me.cboHealPart)
        Me.Panel1.Controls.Add(Me.UltraLabel2)
        Me.Panel1.Controls.Add(Me.cboHealItem)
        Me.Panel1.Controls.Add(Me.UltraLabel1)
        Me.Panel1.Controls.Add(Me.cboHealMaster)
        Me.Panel1.Controls.Add(Me.UltraLabel5)
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Name = "Panel1"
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
        Appearance10.Image = Global.Clinic13.My.Resources.Resources.sil_male
        resources.ApplyResources(Appearance10.FontData, "Appearance10.FontData")
        resources.ApplyResources(Appearance10, "Appearance10")
        Appearance10.ForceApplyResources = "FontData|"
        Me.btnCustSearch.Appearance = Appearance10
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
        resources.ApplyResources(Appearance11, "Appearance11")
        resources.ApplyResources(Appearance11.FontData, "Appearance11.FontData")
        Appearance11.ForceApplyResources = "FontData|"
        Me.lblSearchRange.Appearance = Appearance11
        resources.ApplyResources(Me.lblSearchRange, "lblSearchRange")
        Me.lblSearchRange.Name = "lblSearchRange"
        '
        'cboHealDetail
        '
        resources.ApplyResources(Me.cboHealDetail, "cboHealDetail")
        Me.cboHealDetail.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cboHealDetail.Name = "cboHealDetail"
        '
        'UltraLabel3
        '
        resources.ApplyResources(Appearance12, "Appearance12")
        resources.ApplyResources(Appearance12.FontData, "Appearance12.FontData")
        Appearance12.ForceApplyResources = "FontData|"
        Me.UltraLabel3.Appearance = Appearance12
        resources.ApplyResources(Me.UltraLabel3, "UltraLabel3")
        Me.UltraLabel3.Name = "UltraLabel3"
        '
        'cboHealPart
        '
        resources.ApplyResources(Me.cboHealPart, "cboHealPart")
        Me.cboHealPart.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cboHealPart.Name = "cboHealPart"
        '
        'UltraLabel2
        '
        resources.ApplyResources(Appearance13, "Appearance13")
        resources.ApplyResources(Appearance13.FontData, "Appearance13.FontData")
        Appearance13.ForceApplyResources = "FontData|"
        Me.UltraLabel2.Appearance = Appearance13
        resources.ApplyResources(Me.UltraLabel2, "UltraLabel2")
        Me.UltraLabel2.Name = "UltraLabel2"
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
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.btnReset)
        Me.Panel2.Controls.Add(Me.btnFind)
        Me.Panel2.Controls.Add(Me.txtMonths)
        Me.Panel2.Controls.Add(Me.UltraLabel11)
        Me.Panel2.Controls.Add(Me.Panel3)
        resources.ApplyResources(Me.Panel2, "Panel2")
        Me.Panel2.Name = "Panel2"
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
        'txtMonths
        '
        resources.ApplyResources(Appearance1, "Appearance1")
        resources.ApplyResources(Appearance1.FontData, "Appearance1.FontData")
        Appearance1.ForceApplyResources = "FontData|"
        Me.txtMonths.Appearance = Appearance1
        resources.ApplyResources(Me.txtMonths, "txtMonths")
        Me.txtMonths.Name = "txtMonths"
        '
        'UltraLabel11
        '
        resources.ApplyResources(Appearance2, "Appearance2")
        resources.ApplyResources(Appearance2.FontData, "Appearance2.FontData")
        Appearance2.ForceApplyResources = "FontData|"
        Me.UltraLabel11.Appearance = Appearance2
        resources.ApplyResources(Me.UltraLabel11, "UltraLabel11")
        Me.UltraLabel11.Name = "UltraLabel11"
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.ucOrdDateEnd)
        Me.Panel3.Controls.Add(Me.UltraLabel6)
        Me.Panel3.Controls.Add(Me.ucOrdDateFrom)
        Me.Panel3.Controls.Add(Me.UltraLabel4)
        resources.ApplyResources(Me.Panel3, "Panel3")
        Me.Panel3.Name = "Panel3"
        '
        'ucOrdDateEnd
        '
        'Me.ucOrdDateEnd.DataValue = New Date(2023, 9, 1, 0, 0, 0, 0)
        resources.ApplyResources(Me.ucOrdDateEnd, "ucOrdDateEnd")
        'Me.ucOrdDateEnd.Month = 9
        Me.ucOrdDateEnd.Name = "ucOrdDateEnd"
        'Me.ucOrdDateEnd.Year = 2023
        '
        'UltraLabel6
        '
        resources.ApplyResources(Appearance4, "Appearance4")
        resources.ApplyResources(Appearance4.FontData, "Appearance4.FontData")
        Appearance4.ForceApplyResources = "FontData|"
        Me.UltraLabel6.Appearance = Appearance4
        resources.ApplyResources(Me.UltraLabel6, "UltraLabel6")
        Me.UltraLabel6.Name = "UltraLabel6"
        '
        'ucOrdDateFrom
        '
        'Me.ucOrdDateFrom.DataValue = New Date(2023, 9, 1, 0, 0, 0, 0)
        resources.ApplyResources(Me.ucOrdDateFrom, "ucOrdDateFrom")
        'Me.ucOrdDateFrom.Month = 9
        Me.ucOrdDateFrom.Name = "ucOrdDateFrom"
        'Me.ucOrdDateFrom.Year = 2023
        '
        'UltraLabel4
        '
        resources.ApplyResources(Appearance16, "Appearance16")
        resources.ApplyResources(Appearance16.FontData, "Appearance16.FontData")
        Appearance16.ForceApplyResources = "FontData|"
        Me.UltraLabel4.Appearance = Appearance16
        resources.ApplyResources(Me.UltraLabel4, "UltraLabel4")
        Me.UltraLabel4.Name = "UltraLabel4"
        '
        'UcYearMonth2
        '
        Me.UcYearMonth2.AllowNull = False
        'Me.UcYearMonth2.DataValue = New Date(2023, 9, 1, 0, 0, 0, 0)
        resources.ApplyResources(Me.UcYearMonth2, "UcYearMonth2")
        'Me.UcYearMonth2.Month = 9
        Me.UcYearMonth2.Name = "UcYearMonth2"
        Me.UcYearMonth2.OpenFullPermission = False
        Me.UcYearMonth2.PermissionType = BeautyDAL.BaseUserControl.enuPermissionType.Limited
        Me.UcYearMonth2.SizeInPoints = 0!
        'Me.UcYearMonth2.Year = 2023
        '
        'uc療程餘額明細
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.ReportViewer1)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.UcYearMonth2)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "uc療程餘額明細"
        Me.Panel1.ResumeLayout(False)
        Me.pnlEmp.ResumeLayout(False)
        CType(Me.txtOrdEmpName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cboHealDetail, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cboHealPart, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cboHealItem, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cboHealMaster, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        CType(Me.txtMonths, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel3.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents lblSearchRange As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents ReportViewer1 As Microsoft.Reporting.WinForms.ReportViewer
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents bwLoad As System.ComponentModel.BackgroundWorker
    Friend WithEvents cboHealItem As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents cboHealDetail As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel3 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents cboHealPart As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents bwLoadMaster As System.ComponentModel.BackgroundWorker
    Friend WithEvents UcYearMonth2 As ucYearMonth
    Friend WithEvents pnlEmp As Panel
    Friend WithEvents cboHealMaster As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents txtOrdEmpName As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents btnCustSearch As Infragistics.Win.Misc.UltraButton
    Friend WithEvents UltraLabel5 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents UltraLabel11 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents btnReset As Infragistics.Win.Misc.UltraButton
    Friend WithEvents btnFind As Infragistics.Win.Misc.UltraButton
    Friend WithEvents txtMonths As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents Panel3 As Panel
    Friend WithEvents ucOrdDateEnd As ucYearMonthOpt
    Friend WithEvents UltraLabel6 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents ucOrdDateFrom As ucYearMonthOpt
    Friend WithEvents UltraLabel4 As Infragistics.Win.Misc.UltraLabel
End Class
