<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmSupplierSearch
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSupplierSearch))
        Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraListViewSubItemColumn1 As Infragistics.Win.UltraWinListView.UltraListViewSubItemColumn = New Infragistics.Win.UltraWinListView.UltraListViewSubItemColumn("colSupNo")
        Dim UltraListViewSubItemColumn2 As Infragistics.Win.UltraWinListView.UltraListViewSubItemColumn = New Infragistics.Win.UltraWinListView.UltraListViewSubItemColumn("colSupName")
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnFilter = New Infragistics.Win.Misc.UltraButton()
        Me.txtSupName = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtSupNo = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.cbxCompanyType = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel4 = New Infragistics.Win.Misc.UltraLabel()
        Me.lvSupplier = New Infragistics.Win.UltraWinListView.UltraListView()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.txtProdName = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel7 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtProdNo = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel8 = New Infragistics.Win.Misc.UltraLabel()
        Me.cbxCatRoot = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel()
        Me.bwInitLoad = New System.ComponentModel.BackgroundWorker()
        Me.bwLoad = New System.ComponentModel.BackgroundWorker()
        Me.Panel1.SuspendLayout()
        CType(Me.txtSupName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtSupNo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cbxCompanyType, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lvSupplier, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        CType(Me.txtProdName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtProdNo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cbxCatRoot, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.btnFilter)
        Me.Panel1.Controls.Add(Me.txtSupName)
        Me.Panel1.Controls.Add(Me.UltraLabel2)
        Me.Panel1.Controls.Add(Me.txtSupNo)
        Me.Panel1.Controls.Add(Me.UltraLabel1)
        Me.Panel1.Controls.Add(Me.cbxCompanyType)
        Me.Panel1.Controls.Add(Me.UltraLabel4)
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Name = "Panel1"
        '
        'btnFilter
        '
        resources.ApplyResources(Me.btnFilter, "btnFilter")
        Me.btnFilter.Name = "btnFilter"
        '
        'txtSupName
        '
        resources.ApplyResources(Me.txtSupName, "txtSupName")
        Me.txtSupName.Name = "txtSupName"
        '
        'UltraLabel2
        '
        resources.ApplyResources(Appearance7, "Appearance7")
        resources.ApplyResources(Appearance7.FontData, "Appearance7.FontData")
        Appearance7.ForceApplyResources = "FontData|"
        Me.UltraLabel2.Appearance = Appearance7
        resources.ApplyResources(Me.UltraLabel2, "UltraLabel2")
        Me.UltraLabel2.Name = "UltraLabel2"
        '
        'txtSupNo
        '
        resources.ApplyResources(Me.txtSupNo, "txtSupNo")
        Me.txtSupNo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtSupNo.Name = "txtSupNo"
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
        'cbxCompanyType
        '
        resources.ApplyResources(Me.cbxCompanyType, "cbxCompanyType")
        Me.cbxCompanyType.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cbxCompanyType.Name = "cbxCompanyType"
        '
        'UltraLabel4
        '
        resources.ApplyResources(Appearance8, "Appearance8")
        resources.ApplyResources(Appearance8.FontData, "Appearance8.FontData")
        Appearance8.ForceApplyResources = "FontData|"
        Me.UltraLabel4.Appearance = Appearance8
        resources.ApplyResources(Me.UltraLabel4, "UltraLabel4")
        Me.UltraLabel4.Name = "UltraLabel4"
        '
        'lvSupplier
        '
        resources.ApplyResources(Me.lvSupplier, "lvSupplier")
        Me.lvSupplier.ItemSettings.SelectionType = Infragistics.Win.UltraWinListView.SelectionType.[Single]
        Me.lvSupplier.MainColumn.Key = "colCompanyType"
        Me.lvSupplier.MainColumn.Text = resources.GetString("lvSupplier.MainColumn.Text")
        Me.lvSupplier.MainColumn.VisiblePositionInDetailsView = 0
        Me.lvSupplier.MainColumn.Width = 150
        Me.lvSupplier.Name = "lvSupplier"
        UltraListViewSubItemColumn1.Key = "colSupNo"
        UltraListViewSubItemColumn1.Sorting = Infragistics.Win.UltraWinListView.Sorting.Ascending
        resources.ApplyResources(UltraListViewSubItemColumn1, "UltraListViewSubItemColumn1")
        UltraListViewSubItemColumn1.VisiblePositionInDetailsView = 1
        UltraListViewSubItemColumn1.Width = 120
        UltraListViewSubItemColumn2.Key = "colSupName"
        resources.ApplyResources(UltraListViewSubItemColumn2, "UltraListViewSubItemColumn2")
        UltraListViewSubItemColumn2.VisiblePositionInDetailsView = 2
        UltraListViewSubItemColumn2.Width = 300
        Me.lvSupplier.SubItemColumns.AddRange(New Infragistics.Win.UltraWinListView.UltraListViewSubItemColumn() {UltraListViewSubItemColumn1, UltraListViewSubItemColumn2})
        Me.lvSupplier.View = Infragistics.Win.UltraWinListView.UltraListViewStyle.Details
        Me.lvSupplier.ViewSettingsDetails.ColumnHeaderStyle = Infragistics.Win.HeaderStyle.Standard
        Me.lvSupplier.ViewSettingsDetails.FullRowSelect = True
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.txtProdName)
        Me.Panel2.Controls.Add(Me.UltraLabel7)
        Me.Panel2.Controls.Add(Me.txtProdNo)
        Me.Panel2.Controls.Add(Me.UltraLabel8)
        Me.Panel2.Controls.Add(Me.cbxCatRoot)
        Me.Panel2.Controls.Add(Me.UltraLabel3)
        resources.ApplyResources(Me.Panel2, "Panel2")
        Me.Panel2.Name = "Panel2"
        '
        'txtProdName
        '
        resources.ApplyResources(Me.txtProdName, "txtProdName")
        Me.txtProdName.Name = "txtProdName"
        '
        'UltraLabel7
        '
        resources.ApplyResources(Appearance3, "Appearance3")
        resources.ApplyResources(Appearance3.FontData, "Appearance3.FontData")
        Appearance3.ForceApplyResources = "FontData|"
        Me.UltraLabel7.Appearance = Appearance3
        resources.ApplyResources(Me.UltraLabel7, "UltraLabel7")
        Me.UltraLabel7.Name = "UltraLabel7"
        '
        'txtProdNo
        '
        resources.ApplyResources(Me.txtProdNo, "txtProdNo")
        Me.txtProdNo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtProdNo.Name = "txtProdNo"
        '
        'UltraLabel8
        '
        resources.ApplyResources(Appearance5, "Appearance5")
        resources.ApplyResources(Appearance5.FontData, "Appearance5.FontData")
        Appearance5.ForceApplyResources = "FontData|"
        Me.UltraLabel8.Appearance = Appearance5
        resources.ApplyResources(Me.UltraLabel8, "UltraLabel8")
        Me.UltraLabel8.Name = "UltraLabel8"
        '
        'cbxCatRoot
        '
        resources.ApplyResources(Me.cbxCatRoot, "cbxCatRoot")
        Me.cbxCatRoot.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cbxCatRoot.Name = "cbxCatRoot"
        '
        'UltraLabel3
        '
        resources.ApplyResources(Appearance4, "Appearance4")
        resources.ApplyResources(Appearance4.FontData, "Appearance4.FontData")
        Appearance4.ForceApplyResources = "FontData|"
        Me.UltraLabel3.Appearance = Appearance4
        resources.ApplyResources(Me.UltraLabel3, "UltraLabel3")
        Me.UltraLabel3.Name = "UltraLabel3"
        '
        'bwInitLoad
        '
        '
        'bwLoad
        '
        '
        'frmSupplierSearch
        '
        Me.AcceptButton = Me.btnFilter
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.lvSupplier)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "frmSupplierSearch"
        Me.Panel1.ResumeLayout(False)
        CType(Me.txtSupName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtSupNo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cbxCompanyType, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lvSupplier, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        CType(Me.txtProdName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtProdNo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cbxCatRoot, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtSupNo As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents btnFilter As Infragistics.Win.Misc.UltraButton
    Friend WithEvents txtSupName As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents lvSupplier As Infragistics.Win.UltraWinListView.UltraListView
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents txtProdName As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel7 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtProdNo As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel8 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel3 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents cbxCatRoot As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents cbxCompanyType As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel4 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents bwInitLoad As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwLoad As System.ComponentModel.BackgroundWorker
End Class
