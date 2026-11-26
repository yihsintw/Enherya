<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class uc新客諮詢成交率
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(uc新客諮詢成交率))
        Dim ValueListItem1 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnFind = New Infragistics.Win.Misc.UltraButton()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.cboConsultItem = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.cboOnlineEditor = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.rbtnOnlineEditor = New System.Windows.Forms.RadioButton()
        Me.cboNewCustType = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.rbtnNewCustType = New System.Windows.Forms.RadioButton()
        Me.dtpYrMon = New Clinic13.ucYearMonth()
        Me.lblSearchRange = New Infragistics.Win.Misc.UltraLabel()
        Me.ReportViewer1 = New Microsoft.Reporting.WinForms.ReportViewer()
        Me.bwLoad = New System.ComponentModel.BackgroundWorker()
        Me.bwInitLoad = New System.ComponentModel.BackgroundWorker()
        Me.bwLoadConsultItem = New System.ComponentModel.BackgroundWorker()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.Panel3.SuspendLayout()
        CType(Me.cboConsultItem, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cboOnlineEditor, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cboNewCustType, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.btnFind)
        Me.Panel1.Controls.Add(Me.Panel2)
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
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.Panel3)
        Me.Panel2.Controls.Add(Me.cboOnlineEditor)
        Me.Panel2.Controls.Add(Me.rbtnOnlineEditor)
        Me.Panel2.Controls.Add(Me.cboNewCustType)
        Me.Panel2.Controls.Add(Me.rbtnNewCustType)
        resources.ApplyResources(Me.Panel2, "Panel2")
        Me.Panel2.Name = "Panel2"
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.cboConsultItem)
        Me.Panel3.Controls.Add(Me.UltraLabel1)
        resources.ApplyResources(Me.Panel3, "Panel3")
        Me.Panel3.Name = "Panel3"
        '
        'cboConsultItem
        '
        resources.ApplyResources(Me.cboConsultItem, "cboConsultItem")
        Me.cboConsultItem.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        ValueListItem1.DataValue = ""
        resources.ApplyResources(ValueListItem1, "ValueListItem1")
        ValueListItem1.ForceApplyResources = ""
        Me.cboConsultItem.Items.AddRange(New Infragistics.Win.ValueListItem() {ValueListItem1})
        Me.cboConsultItem.Name = "cboConsultItem"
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
        'dtpYrMon
        '
        Me.dtpYrMon.AllowNull = False
        'Me.dtpYrMon.DataValue = New Date(2021, 9, 1, 0, 0, 0, 0)
        resources.ApplyResources(Me.dtpYrMon, "dtpYrMon")
        'Me.dtpYrMon.Month = 9
        Me.dtpYrMon.Name = "dtpYrMon"
        Me.dtpYrMon.OpenFullPermission = False
        Me.dtpYrMon.PermissionType = BeautyDAL.BaseUserControl.enuPermissionType.Limited
        Me.dtpYrMon.SizeInPoints = 0!
        'Me.dtpYrMon.Year = 2021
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
        'bwLoadConsultItem
        '
        '
        'uc新客諮詢成交率
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.ReportViewer1)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "uc新客諮詢成交率"
        Me.Panel1.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        CType(Me.cboConsultItem, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cboOnlineEditor, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cboNewCustType, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents lblSearchRange As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents ReportViewer1 As Microsoft.Reporting.WinForms.ReportViewer
    Friend WithEvents btnFind As Infragistics.Win.Misc.UltraButton
    Friend WithEvents bwLoad As System.ComponentModel.BackgroundWorker
    Friend WithEvents dtpYrMon As Clinic13.ucYearMonth
    Friend WithEvents bwInitLoad As System.ComponentModel.BackgroundWorker
    Friend WithEvents Panel2 As Panel
    Friend WithEvents cboOnlineEditor As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents rbtnOnlineEditor As RadioButton
    Friend WithEvents cboNewCustType As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents rbtnNewCustType As RadioButton
    Friend WithEvents Panel3 As Panel
    Friend WithEvents cboConsultItem As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents bwLoadConsultItem As System.ComponentModel.BackgroundWorker
End Class
