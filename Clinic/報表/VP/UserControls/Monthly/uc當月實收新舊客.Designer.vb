<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class uc當月實收新舊客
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(uc當月實收新舊客))
        Dim ValueListItem4 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem5 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem6 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ValueListItem1 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem2 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem3 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnFind = New Infragistics.Win.Misc.UltraButton()
        Me.cboCustType = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.cboCreateId = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.lblSearchRange = New Infragistics.Win.Misc.UltraLabel()
        Me.ReportViewer1 = New Microsoft.Reporting.WinForms.ReportViewer()
        Me.bwLoad = New System.ComponentModel.BackgroundWorker()
        Me.bwLoadEmp = New System.ComponentModel.BackgroundWorker()
        Me.dtpYrMon = New Clinic13.ucYearMonth()
        Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel()
        Me.cboNewOrder = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.Panel1.SuspendLayout()
        CType(Me.cboCustType, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cboCreateId, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cboNewOrder, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.btnFind)
        Me.Panel1.Controls.Add(Me.cboNewOrder)
        Me.Panel1.Controls.Add(Me.UltraLabel3)
        Me.Panel1.Controls.Add(Me.cboCustType)
        Me.Panel1.Controls.Add(Me.UltraLabel2)
        Me.Panel1.Controls.Add(Me.cboCreateId)
        Me.Panel1.Controls.Add(Me.UltraLabel1)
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
        'cboCustType
        '
        resources.ApplyResources(Me.cboCustType, "cboCustType")
        Me.cboCustType.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        ValueListItem4.DataValue = ""
        resources.ApplyResources(ValueListItem4, "ValueListItem4")
        ValueListItem4.ForceApplyResources = ""
        ValueListItem5.DataValue = "N"
        resources.ApplyResources(ValueListItem5, "ValueListItem5")
        ValueListItem5.ForceApplyResources = ""
        ValueListItem6.DataValue = "O"
        resources.ApplyResources(ValueListItem6, "ValueListItem6")
        ValueListItem6.ForceApplyResources = ""
        Me.cboCustType.Items.AddRange(New Infragistics.Win.ValueListItem() {ValueListItem4, ValueListItem5, ValueListItem6})
        Me.cboCustType.Name = "cboCustType"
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
        'cboCreateId
        '
        resources.ApplyResources(Me.cboCreateId, "cboCreateId")
        Me.cboCreateId.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cboCreateId.Name = "cboCreateId"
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
        'bwLoadEmp
        '
        '
        'dtpYrMon
        '
        'Me.dtpYrMon.DataValue = New Date(2013, 6, 1, 0, 0, 0, 0)
        resources.ApplyResources(Me.dtpYrMon, "dtpYrMon")
        'Me.dtpYrMon.Month = 6
        Me.dtpYrMon.Name = "dtpYrMon"
        'Me.dtpYrMon.Year = 2013
        '
        'UltraLabel3
        '
        resources.ApplyResources(Appearance1, "Appearance1")
        resources.ApplyResources(Appearance1.FontData, "Appearance1.FontData")
        Appearance1.ForceApplyResources = "FontData|"
        Me.UltraLabel3.Appearance = Appearance1
        resources.ApplyResources(Me.UltraLabel3, "UltraLabel3")
        Me.UltraLabel3.Name = "UltraLabel3"
        '
        'cboNewOrder
        '
        resources.ApplyResources(Me.cboNewOrder, "cboNewOrder")
        Me.cboNewOrder.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        ValueListItem1.DataValue = ""
        resources.ApplyResources(ValueListItem1, "ValueListItem1")
        ValueListItem1.ForceApplyResources = ""
        ValueListItem2.DataValue = "Y"
        resources.ApplyResources(ValueListItem2, "ValueListItem2")
        ValueListItem2.ForceApplyResources = ""
        ValueListItem3.DataValue = "N"
        resources.ApplyResources(ValueListItem3, "ValueListItem3")
        ValueListItem3.ForceApplyResources = ""
        Me.cboNewOrder.Items.AddRange(New Infragistics.Win.ValueListItem() {ValueListItem1, ValueListItem2, ValueListItem3})
        Me.cboNewOrder.Name = "cboNewOrder"
        '
        'uc當月實收新舊客
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.ReportViewer1)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "uc當月實收新舊客"
        Me.Panel1.ResumeLayout(False)
        CType(Me.cboCustType, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cboCreateId, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cboNewOrder, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents lblSearchRange As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents ReportViewer1 As Microsoft.Reporting.WinForms.ReportViewer
    Friend WithEvents btnFind As Infragistics.Win.Misc.UltraButton
    Friend WithEvents bwLoad As System.ComponentModel.BackgroundWorker
    Friend WithEvents dtpYrMon As Clinic13.ucYearMonth
    Friend WithEvents cboCreateId As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents bwLoadEmp As System.ComponentModel.BackgroundWorker
    Friend WithEvents cboCustType As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents cboNewOrder As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel3 As Infragistics.Win.Misc.UltraLabel
End Class
