<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmInvSafeStock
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
        Me.components = New System.ComponentModel.Container()
        Dim Appearance10 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
        Dim UltraGridColumn23 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pkey")
        Dim UltraGridColumn24 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pkey_closed_date")
        Dim UltraGridColumn25 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod_cat")
        Dim UltraGridColumn26 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod_no")
        Dim UltraGridColumn27 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod_name")
        Dim UltraGridColumn28 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod_spec")
        Dim UltraGridColumn29 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod_unit")
        Dim UltraGridColumn30 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("qty_closed")
        Dim Appearance25 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance26 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn31 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("qty_add")
        Dim Appearance27 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance28 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance29 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn32 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("qty_remove")
        Dim Appearance30 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance31 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance32 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn33 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("bias")
        Dim Appearance33 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance34 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn34 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pkey_cat")
        Dim UltraGridColumn35 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("qty_shared")
        Dim Appearance35 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance36 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance37 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn36 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_price")
        Dim Appearance38 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance39 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn37 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("img_id")
        Dim UltraGridColumn38 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("price_staff")
        Dim UltraGridColumn39 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("price_non")
        Dim UltraGridColumn40 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("comment")
        Dim UltraGridColumn41 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("root_cat")
        Dim UltraGridColumn42 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sub_cat")
        Dim UltraGridColumn43 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("safe_stock")
        Dim Appearance40 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance41 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn44 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("in_stock", 0)
        Dim Appearance42 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance43 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance56 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance57 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance58 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance59 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance60 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey_closed_date")
        Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_cat")
        Dim UltraDataColumn4 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_no")
        Dim UltraDataColumn5 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_name")
        Dim UltraDataColumn6 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_spec")
        Dim UltraDataColumn7 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_unit")
        Dim UltraDataColumn8 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("qty_closed")
        Dim UltraDataColumn9 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("qty_add")
        Dim UltraDataColumn10 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("qty_remove")
        Dim UltraDataColumn11 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("bias")
        Dim UltraDataColumn12 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey_cat")
        Dim UltraDataColumn13 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("qty_shared")
        Dim UltraDataColumn14 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_price")
        Dim UltraDataColumn15 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("img_id")
        Dim UltraDataColumn16 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("price_staff")
        Dim UltraDataColumn17 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("price_non")
        Dim UltraDataColumn18 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("comment")
        Dim UltraDataColumn19 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("root_cat")
        Dim UltraDataColumn20 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sub_cat")
        Dim UltraDataColumn21 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("safe_stock")
        Dim ValueListItem1 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem2 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance61 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance62 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance63 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance92 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("UltraToolbar1")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuClose")
        Dim ButtonTool3 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuConfirm")
        Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuClose")
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool4 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuConfirm")
        Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmInvSafeStock))
        Me.frmInvAudit_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        Me.UltraGrid1 = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.UltraCalcManager1 = New Infragistics.Win.UltraWinCalcManager.UltraCalcManager(Me.components)
        Me.UltraDataSource1 = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnFind = New Infragistics.Win.Misc.UltraButton()
        Me.cbxStockLevel = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel5 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtProdSpec = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtProdName = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.cbxCat = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.cbxRootCat = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel4 = New Infragistics.Win.Misc.UltraLabel()
        Me.btnClose = New System.Windows.Forms.Button()
        Me._frmInvAudit_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me._frmInvAudit_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmInvAudit_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmInvAudit_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.frmInvAudit_Fill_Panel.ClientArea.SuspendLayout()
        Me.frmInvAudit_Fill_Panel.SuspendLayout()
        CType(Me.UltraGrid1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraCalcManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraDataSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.cbxStockLevel, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtProdSpec, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtProdName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cbxCat, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cbxRootCat, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'frmInvAudit_Fill_Panel
        '
        '
        'frmInvAudit_Fill_Panel.ClientArea
        '
        Me.frmInvAudit_Fill_Panel.ClientArea.Controls.Add(Me.UltraGrid1)
        Me.frmInvAudit_Fill_Panel.ClientArea.Controls.Add(Me.Panel1)
        Me.frmInvAudit_Fill_Panel.ClientArea.Controls.Add(Me.btnClose)
        Me.frmInvAudit_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        resources.ApplyResources(Me.frmInvAudit_Fill_Panel, "frmInvAudit_Fill_Panel")
        Me.frmInvAudit_Fill_Panel.Name = "frmInvAudit_Fill_Panel"
        '
        'UltraGrid1
        '
        Me.UltraGrid1.CalcManager = Me.UltraCalcManager1
        Me.UltraGrid1.DataSource = Me.UltraDataSource1
        Appearance10.BackColor = System.Drawing.Color.White
        Appearance10.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(61, Byte), Integer), CType(CType(149, Byte), Integer), CType(CType(255, Byte), Integer))
        Appearance10.BackGradientStyle = Infragistics.Win.GradientStyle.ForwardDiagonal
        resources.ApplyResources(Appearance10.FontData, "Appearance10.FontData")
        resources.ApplyResources(Appearance10, "Appearance10")
        Appearance10.ForceApplyResources = "FontData|"
        Me.UltraGrid1.DisplayLayout.Appearance = Appearance10
        UltraGridColumn23.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn23.Header.VisiblePosition = 0
        UltraGridColumn23.Hidden = True
        UltraGridColumn24.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn24.Header.VisiblePosition = 1
        UltraGridColumn24.Hidden = True
        UltraGridColumn25.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn25.Header, "UltraGridColumn25.Header")
        UltraGridColumn25.Header.VisiblePosition = 4
        UltraGridColumn25.Width = 102
        UltraGridColumn25.ForceApplyResources = "Header"
        UltraGridColumn26.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn26.Header, "UltraGridColumn26.Header")
        UltraGridColumn26.Header.VisiblePosition = 5
        UltraGridColumn26.Width = 123
        UltraGridColumn26.ForceApplyResources = "Header"
        UltraGridColumn27.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn27.Header, "UltraGridColumn27.Header")
        UltraGridColumn27.Header.VisiblePosition = 6
        UltraGridColumn27.Width = 259
        UltraGridColumn27.ForceApplyResources = "Header"
        UltraGridColumn28.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn28.Header, "UltraGridColumn28.Header")
        UltraGridColumn28.Header.VisiblePosition = 7
        UltraGridColumn28.Width = 142
        UltraGridColumn28.ForceApplyResources = "Header"
        UltraGridColumn29.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn29.Header, "UltraGridColumn29.Header")
        UltraGridColumn29.Header.VisiblePosition = 8
        UltraGridColumn29.Width = 86
        UltraGridColumn29.ForceApplyResources = "Header"
        UltraGridColumn30.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance25, "Appearance25")
        resources.ApplyResources(Appearance25.FontData, "Appearance25.FontData")
        Appearance25.ForceApplyResources = "FontData|"
        UltraGridColumn30.CellAppearance = Appearance25
        resources.ApplyResources(Appearance26, "Appearance26")
        resources.ApplyResources(Appearance26.FontData, "Appearance26.FontData")
        Appearance26.ForceApplyResources = "FontData|"
        UltraGridColumn30.Header.Appearance = Appearance26
        resources.ApplyResources(UltraGridColumn30.Header, "UltraGridColumn30.Header")
        UltraGridColumn30.Header.VisiblePosition = 9
        UltraGridColumn30.Hidden = True
        UltraGridColumn30.ForceApplyResources = "Header"
        UltraGridColumn31.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        UltraGridColumn31.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance27, "Appearance27")
        resources.ApplyResources(Appearance27.FontData, "Appearance27.FontData")
        Appearance27.ForceApplyResources = "FontData|"
        UltraGridColumn31.CellAppearance = Appearance27
        resources.ApplyResources(Appearance28, "Appearance28")
        resources.ApplyResources(Appearance28.FontData, "Appearance28.FontData")
        Appearance28.ForceApplyResources = "FontData|"
        UltraGridColumn31.CellButtonAppearance = Appearance28
        resources.ApplyResources(Appearance29, "Appearance29")
        resources.ApplyResources(Appearance29.FontData, "Appearance29.FontData")
        Appearance29.ForceApplyResources = "FontData|"
        UltraGridColumn31.Header.Appearance = Appearance29
        resources.ApplyResources(UltraGridColumn31.Header, "UltraGridColumn31.Header")
        UltraGridColumn31.Header.VisiblePosition = 10
        UltraGridColumn31.Hidden = True
        UltraGridColumn31.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.Button
        UltraGridColumn31.Width = 90
        UltraGridColumn31.ForceApplyResources = "Header"
        UltraGridColumn32.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        UltraGridColumn32.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance30, "Appearance30")
        resources.ApplyResources(Appearance30.FontData, "Appearance30.FontData")
        Appearance30.ForceApplyResources = "FontData|"
        UltraGridColumn32.CellAppearance = Appearance30
        resources.ApplyResources(Appearance31, "Appearance31")
        resources.ApplyResources(Appearance31.FontData, "Appearance31.FontData")
        Appearance31.ForceApplyResources = "FontData|"
        UltraGridColumn32.CellButtonAppearance = Appearance31
        resources.ApplyResources(Appearance32, "Appearance32")
        resources.ApplyResources(Appearance32.FontData, "Appearance32.FontData")
        Appearance32.ForceApplyResources = "FontData|"
        UltraGridColumn32.Header.Appearance = Appearance32
        resources.ApplyResources(UltraGridColumn32.Header, "UltraGridColumn32.Header")
        UltraGridColumn32.Header.VisiblePosition = 11
        UltraGridColumn32.Hidden = True
        UltraGridColumn32.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.Button
        UltraGridColumn32.Width = 82
        UltraGridColumn32.ForceApplyResources = "Header"
        UltraGridColumn33.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance33, "Appearance33")
        resources.ApplyResources(Appearance33.FontData, "Appearance33.FontData")
        Appearance33.ForceApplyResources = "FontData|"
        UltraGridColumn33.CellAppearance = Appearance33
        UltraGridColumn33.Formula = "[real_stock]-[in_stock]"
        resources.ApplyResources(Appearance34, "Appearance34")
        resources.ApplyResources(Appearance34.FontData, "Appearance34.FontData")
        Appearance34.ForceApplyResources = "FontData|"
        UltraGridColumn33.Header.Appearance = Appearance34
        resources.ApplyResources(UltraGridColumn33.Header, "UltraGridColumn33.Header")
        UltraGridColumn33.Header.VisiblePosition = 12
        UltraGridColumn33.Hidden = True
        UltraGridColumn33.ForceApplyResources = "Header"
        UltraGridColumn34.Header.VisiblePosition = 13
        UltraGridColumn34.Hidden = True
        UltraGridColumn35.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        UltraGridColumn35.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance35, "Appearance35")
        resources.ApplyResources(Appearance35.FontData, "Appearance35.FontData")
        Appearance35.ForceApplyResources = "FontData|"
        UltraGridColumn35.CellAppearance = Appearance35
        resources.ApplyResources(Appearance36, "Appearance36")
        resources.ApplyResources(Appearance36.FontData, "Appearance36.FontData")
        Appearance36.ForceApplyResources = "FontData|"
        UltraGridColumn35.CellButtonAppearance = Appearance36
        resources.ApplyResources(Appearance37, "Appearance37")
        resources.ApplyResources(Appearance37.FontData, "Appearance37.FontData")
        Appearance37.ForceApplyResources = "FontData|"
        UltraGridColumn35.Header.Appearance = Appearance37
        resources.ApplyResources(UltraGridColumn35.Header, "UltraGridColumn35.Header")
        UltraGridColumn35.Header.VisiblePosition = 14
        UltraGridColumn35.Hidden = True
        UltraGridColumn35.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.Button
        UltraGridColumn35.ForceApplyResources = "Header"
        resources.ApplyResources(Appearance38, "Appearance38")
        resources.ApplyResources(Appearance38.FontData, "Appearance38.FontData")
        Appearance38.ForceApplyResources = "FontData|"
        UltraGridColumn36.CellAppearance = Appearance38
        resources.ApplyResources(Appearance39, "Appearance39")
        resources.ApplyResources(Appearance39.FontData, "Appearance39.FontData")
        Appearance39.ForceApplyResources = "FontData|"
        UltraGridColumn36.Header.Appearance = Appearance39
        resources.ApplyResources(UltraGridColumn36.Header, "UltraGridColumn36.Header")
        UltraGridColumn36.Header.VisiblePosition = 17
        UltraGridColumn36.Hidden = True
        UltraGridColumn36.Width = 93
        UltraGridColumn36.ForceApplyResources = "Header"
        UltraGridColumn37.Header.VisiblePosition = 15
        UltraGridColumn37.Hidden = True
        UltraGridColumn38.Header.VisiblePosition = 18
        UltraGridColumn38.Hidden = True
        UltraGridColumn39.Header.VisiblePosition = 19
        UltraGridColumn39.Hidden = True
        UltraGridColumn40.Header.VisiblePosition = 20
        UltraGridColumn40.Hidden = True
        UltraGridColumn41.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn41.Header, "UltraGridColumn41.Header")
        UltraGridColumn41.Header.VisiblePosition = 2
        UltraGridColumn41.ForceApplyResources = "Header"
        UltraGridColumn42.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn42.Header, "UltraGridColumn42.Header")
        UltraGridColumn42.Header.VisiblePosition = 3
        UltraGridColumn42.Width = 112
        UltraGridColumn42.ForceApplyResources = "Header"
        UltraGridColumn43.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance40, "Appearance40")
        resources.ApplyResources(Appearance40.FontData, "Appearance40.FontData")
        Appearance40.ForceApplyResources = "FontData|"
        UltraGridColumn43.CellAppearance = Appearance40
        resources.ApplyResources(Appearance41, "Appearance41")
        resources.ApplyResources(Appearance41.FontData, "Appearance41.FontData")
        Appearance41.ForceApplyResources = "FontData|"
        UltraGridColumn43.Header.Appearance = Appearance41
        resources.ApplyResources(UltraGridColumn43.Header, "UltraGridColumn43.Header")
        UltraGridColumn43.Header.VisiblePosition = 21
        UltraGridColumn43.Width = 94
        UltraGridColumn43.ForceApplyResources = "Header"
        UltraGridColumn44.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance42.BackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(255, Byte), Integer))
        resources.ApplyResources(Appearance42, "Appearance42")
        resources.ApplyResources(Appearance42.FontData, "Appearance42.FontData")
        Appearance42.ForceApplyResources = "FontData|"
        UltraGridColumn44.CellAppearance = Appearance42
        UltraGridColumn44.DataType = GetType(Integer)
        UltraGridColumn44.Formula = "[qty_closed] + [qty_add] - [qty_remove]"
        resources.ApplyResources(Appearance43, "Appearance43")
        resources.ApplyResources(Appearance43.FontData, "Appearance43.FontData")
        Appearance43.ForceApplyResources = "FontData|"
        UltraGridColumn44.Header.Appearance = Appearance43
        resources.ApplyResources(UltraGridColumn44.Header, "UltraGridColumn44.Header")
        UltraGridColumn44.Header.VisiblePosition = 16
        UltraGridColumn44.Width = 84
        UltraGridColumn44.ForceApplyResources = "Header"
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn23, UltraGridColumn24, UltraGridColumn25, UltraGridColumn26, UltraGridColumn27, UltraGridColumn28, UltraGridColumn29, UltraGridColumn30, UltraGridColumn31, UltraGridColumn32, UltraGridColumn33, UltraGridColumn34, UltraGridColumn35, UltraGridColumn36, UltraGridColumn37, UltraGridColumn38, UltraGridColumn39, UltraGridColumn40, UltraGridColumn41, UltraGridColumn42, UltraGridColumn43, UltraGridColumn44})
        UltraGridBand1.Override.AllowDelete = Infragistics.Win.DefaultableBoolean.[False]
        UltraGridBand1.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        UltraGridBand1.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[True]
        UltraGridBand1.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
        Me.UltraGrid1.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Me.UltraGrid1.DisplayLayout.InterBandSpacing = 10
        Appearance56.BackColor = System.Drawing.Color.Transparent
        resources.ApplyResources(Appearance56.FontData, "Appearance56.FontData")
        resources.ApplyResources(Appearance56, "Appearance56")
        Appearance56.ForceApplyResources = "FontData|"
        Me.UltraGrid1.DisplayLayout.Override.CardAreaAppearance = Appearance56
        Appearance57.BackColor = System.Drawing.Color.FromArgb(CType(CType(61, Byte), Integer), CType(CType(149, Byte), Integer), CType(CType(255, Byte), Integer))
        Appearance57.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(1, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(208, Byte), Integer))
        Appearance57.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance57.ForeColor = System.Drawing.Color.White
        resources.ApplyResources(Appearance57, "Appearance57")
        Appearance57.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        resources.ApplyResources(Appearance57.FontData, "Appearance57.FontData")
        Appearance57.ForceApplyResources = "FontData|"
        Me.UltraGrid1.DisplayLayout.Override.HeaderAppearance = Appearance57
        Appearance58.BorderColor = System.Drawing.Color.FromArgb(CType(CType(1, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(208, Byte), Integer))
        resources.ApplyResources(Appearance58.FontData, "Appearance58.FontData")
        resources.ApplyResources(Appearance58, "Appearance58")
        Appearance58.ForceApplyResources = "FontData|"
        Me.UltraGrid1.DisplayLayout.Override.RowAppearance = Appearance58
        Appearance59.BackColor = System.Drawing.Color.FromArgb(CType(CType(61, Byte), Integer), CType(CType(149, Byte), Integer), CType(CType(255, Byte), Integer))
        Appearance59.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(1, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(208, Byte), Integer))
        Appearance59.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance59.FontData, "Appearance59.FontData")
        resources.ApplyResources(Appearance59, "Appearance59")
        Appearance59.ForceApplyResources = "FontData|"
        Me.UltraGrid1.DisplayLayout.Override.RowSelectorAppearance = Appearance59
        Me.UltraGrid1.DisplayLayout.Override.RowSelectorWidth = 12
        Me.UltraGrid1.DisplayLayout.Override.RowSpacingBefore = 2
        Appearance60.BackColor = System.Drawing.Color.FromArgb(CType(CType(129, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(226, Byte), Integer))
        Appearance60.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(221, Byte), Integer), CType(CType(235, Byte), Integer), CType(CType(254, Byte), Integer))
        Appearance60.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance60.ForeColor = System.Drawing.Color.Black
        resources.ApplyResources(Appearance60.FontData, "Appearance60.FontData")
        resources.ApplyResources(Appearance60, "Appearance60")
        Appearance60.ForceApplyResources = "FontData|"
        Me.UltraGrid1.DisplayLayout.Override.SelectedRowAppearance = Appearance60
        Me.UltraGrid1.DisplayLayout.RowConnectorColor = System.Drawing.Color.FromArgb(CType(CType(1, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.UltraGrid1.DisplayLayout.RowConnectorStyle = Infragistics.Win.UltraWinGrid.RowConnectorStyle.Solid
        resources.ApplyResources(Me.UltraGrid1, "UltraGrid1")
        Me.UltraGrid1.Name = "UltraGrid1"
        '
        'UltraCalcManager1
        '
        Me.UltraCalcManager1.ContainingControl = Me
        '
        'UltraDataSource1
        '
        UltraDataColumn1.DataType = GetType(System.Guid)
        UltraDataColumn2.DataType = GetType(System.Guid)
        UltraDataColumn8.DataType = GetType(Integer)
        UltraDataColumn9.DataType = GetType(Integer)
        UltraDataColumn10.DataType = GetType(Integer)
        UltraDataColumn11.DataType = GetType(Integer)
        UltraDataColumn12.DataType = GetType(System.Guid)
        UltraDataColumn13.DataType = GetType(Integer)
        UltraDataColumn14.DataType = GetType(Double)
        UltraDataColumn16.DataType = GetType(Double)
        UltraDataColumn17.DataType = GetType(Double)
        UltraDataColumn21.DataType = GetType(Integer)
        Me.UltraDataSource1.Band.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3, UltraDataColumn4, UltraDataColumn5, UltraDataColumn6, UltraDataColumn7, UltraDataColumn8, UltraDataColumn9, UltraDataColumn10, UltraDataColumn11, UltraDataColumn12, UltraDataColumn13, UltraDataColumn14, UltraDataColumn15, UltraDataColumn16, UltraDataColumn17, UltraDataColumn18, UltraDataColumn19, UltraDataColumn20, UltraDataColumn21})
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.btnFind)
        Me.Panel1.Controls.Add(Me.cbxStockLevel)
        Me.Panel1.Controls.Add(Me.UltraLabel5)
        Me.Panel1.Controls.Add(Me.txtProdSpec)
        Me.Panel1.Controls.Add(Me.UltraLabel3)
        Me.Panel1.Controls.Add(Me.txtProdName)
        Me.Panel1.Controls.Add(Me.UltraLabel2)
        Me.Panel1.Controls.Add(Me.cbxCat)
        Me.Panel1.Controls.Add(Me.UltraLabel1)
        Me.Panel1.Controls.Add(Me.cbxRootCat)
        Me.Panel1.Controls.Add(Me.UltraLabel4)
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Name = "Panel1"
        '
        'btnFind
        '
        resources.ApplyResources(Me.btnFind, "btnFind")
        Me.btnFind.Name = "btnFind"
        '
        'cbxStockLevel
        '
        resources.ApplyResources(Me.cbxStockLevel, "cbxStockLevel")
        Me.cbxStockLevel.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        ValueListItem1.DataValue = 1
        resources.ApplyResources(ValueListItem1, "ValueListItem1")
        ValueListItem1.ForceApplyResources = ""
        ValueListItem2.DataValue = 0
        resources.ApplyResources(ValueListItem2, "ValueListItem2")
        ValueListItem2.ForceApplyResources = ""
        Me.cbxStockLevel.Items.AddRange(New Infragistics.Win.ValueListItem() {ValueListItem1, ValueListItem2})
        Me.cbxStockLevel.Name = "cbxStockLevel"
        '
        'UltraLabel5
        '
        resources.ApplyResources(Appearance6, "Appearance6")
        resources.ApplyResources(Appearance6.FontData, "Appearance6.FontData")
        Appearance6.ForceApplyResources = "FontData|"
        Me.UltraLabel5.Appearance = Appearance6
        resources.ApplyResources(Me.UltraLabel5, "UltraLabel5")
        Me.UltraLabel5.Name = "UltraLabel5"
        '
        'txtProdSpec
        '
        resources.ApplyResources(Me.txtProdSpec, "txtProdSpec")
        Me.txtProdSpec.Name = "txtProdSpec"
        '
        'UltraLabel3
        '
        resources.ApplyResources(Appearance61, "Appearance61")
        resources.ApplyResources(Appearance61.FontData, "Appearance61.FontData")
        Appearance61.ForceApplyResources = "FontData|"
        Me.UltraLabel3.Appearance = Appearance61
        resources.ApplyResources(Me.UltraLabel3, "UltraLabel3")
        Me.UltraLabel3.Name = "UltraLabel3"
        '
        'txtProdName
        '
        resources.ApplyResources(Me.txtProdName, "txtProdName")
        Me.txtProdName.Name = "txtProdName"
        '
        'UltraLabel2
        '
        resources.ApplyResources(Appearance62, "Appearance62")
        resources.ApplyResources(Appearance62.FontData, "Appearance62.FontData")
        Appearance62.ForceApplyResources = "FontData|"
        Me.UltraLabel2.Appearance = Appearance62
        resources.ApplyResources(Me.UltraLabel2, "UltraLabel2")
        Me.UltraLabel2.Name = "UltraLabel2"
        '
        'cbxCat
        '
        resources.ApplyResources(Me.cbxCat, "cbxCat")
        Me.cbxCat.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cbxCat.Name = "cbxCat"
        '
        'UltraLabel1
        '
        resources.ApplyResources(Appearance63, "Appearance63")
        resources.ApplyResources(Appearance63.FontData, "Appearance63.FontData")
        Appearance63.ForceApplyResources = "FontData|"
        Me.UltraLabel1.Appearance = Appearance63
        resources.ApplyResources(Me.UltraLabel1, "UltraLabel1")
        Me.UltraLabel1.Name = "UltraLabel1"
        '
        'cbxRootCat
        '
        resources.ApplyResources(Me.cbxRootCat, "cbxRootCat")
        Me.cbxRootCat.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cbxRootCat.Name = "cbxRootCat"
        '
        'UltraLabel4
        '
        resources.ApplyResources(Appearance92, "Appearance92")
        resources.ApplyResources(Appearance92.FontData, "Appearance92.FontData")
        Appearance92.ForceApplyResources = "FontData|"
        Me.UltraLabel4.Appearance = Appearance92
        resources.ApplyResources(Me.UltraLabel4, "UltraLabel4")
        Me.UltraLabel4.Name = "UltraLabel4"
        '
        'btnClose
        '
        Me.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel
        resources.ApplyResources(Me.btnClose, "btnClose")
        Me.btnClose.Name = "btnClose"
        Me.btnClose.UseVisualStyleBackColor = True
        '
        '_frmInvAudit_Toolbars_Dock_Area_Left
        '
        Me._frmInvAudit_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmInvAudit_Toolbars_Dock_Area_Left.BackColor = System.Drawing.SystemColors.Control
        Me._frmInvAudit_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._frmInvAudit_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmInvAudit_Toolbars_Dock_Area_Left, "_frmInvAudit_Toolbars_Dock_Area_Left")
        Me._frmInvAudit_Toolbars_Dock_Area_Left.Name = "_frmInvAudit_Toolbars_Dock_Area_Left"
        Me._frmInvAudit_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'UltraToolbarsManager1
        '
        Me.UltraToolbarsManager1.DesignerFlags = 1
        Me.UltraToolbarsManager1.DockWithinContainer = Me
        Me.UltraToolbarsManager1.DockWithinContainerBaseType = GetType(System.Windows.Forms.Form)
        Me.UltraToolbarsManager1.ShowFullMenusDelay = 500
        UltraToolbar1.DockedColumn = 0
        UltraToolbar1.DockedRow = 0
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1, ButtonTool3})
        resources.ApplyResources(Appearance7.FontData, "Appearance7.FontData")
        resources.ApplyResources(Appearance7, "Appearance7")
        Appearance7.ForceApplyResources = "FontData|"
        UltraToolbar1.Settings.Appearance = Appearance7
        resources.ApplyResources(UltraToolbar1, "UltraToolbar1")
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
        Appearance8.Image = Global.Clinic13.My.Resources.Resources.PurpleSquare
        resources.ApplyResources(Appearance8.FontData, "Appearance8.FontData")
        resources.ApplyResources(Appearance8, "Appearance8")
        Appearance8.ForceApplyResources = "FontData|"
        ButtonTool2.SharedPropsInternal.AppearancesSmall.Appearance = Appearance8
        resources.ApplyResources(ButtonTool2.SharedPropsInternal, "ButtonTool2.SharedPropsInternal")
        ButtonTool2.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool2.ForceApplyResources = "SharedPropsInternal"
        Appearance9.Image = CType(resources.GetObject("Appearance9.Image"), Object)
        resources.ApplyResources(Appearance9.FontData, "Appearance9.FontData")
        resources.ApplyResources(Appearance9, "Appearance9")
        Appearance9.ForceApplyResources = "FontData|"
        ButtonTool4.SharedPropsInternal.AppearancesSmall.Appearance = Appearance9
        resources.ApplyResources(ButtonTool4.SharedPropsInternal, "ButtonTool4.SharedPropsInternal")
        ButtonTool4.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool4.SharedPropsInternal.Visible = False
        ButtonTool4.ForceApplyResources = "SharedPropsInternal"
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool2, ButtonTool4})
        '
        '_frmInvAudit_Toolbars_Dock_Area_Right
        '
        Me._frmInvAudit_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmInvAudit_Toolbars_Dock_Area_Right.BackColor = System.Drawing.SystemColors.Control
        Me._frmInvAudit_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._frmInvAudit_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmInvAudit_Toolbars_Dock_Area_Right, "_frmInvAudit_Toolbars_Dock_Area_Right")
        Me._frmInvAudit_Toolbars_Dock_Area_Right.Name = "_frmInvAudit_Toolbars_Dock_Area_Right"
        Me._frmInvAudit_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmInvAudit_Toolbars_Dock_Area_Top
        '
        Me._frmInvAudit_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmInvAudit_Toolbars_Dock_Area_Top.BackColor = System.Drawing.SystemColors.Control
        Me._frmInvAudit_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._frmInvAudit_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmInvAudit_Toolbars_Dock_Area_Top, "_frmInvAudit_Toolbars_Dock_Area_Top")
        Me._frmInvAudit_Toolbars_Dock_Area_Top.Name = "_frmInvAudit_Toolbars_Dock_Area_Top"
        Me._frmInvAudit_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmInvAudit_Toolbars_Dock_Area_Bottom
        '
        Me._frmInvAudit_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmInvAudit_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.SystemColors.Control
        Me._frmInvAudit_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._frmInvAudit_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmInvAudit_Toolbars_Dock_Area_Bottom, "_frmInvAudit_Toolbars_Dock_Area_Bottom")
        Me._frmInvAudit_Toolbars_Dock_Area_Bottom.Name = "_frmInvAudit_Toolbars_Dock_Area_Bottom"
        Me._frmInvAudit_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'frmInvSafeStock
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.btnClose
        Me.Controls.Add(Me.frmInvAudit_Fill_Panel)
        Me.Controls.Add(Me._frmInvAudit_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._frmInvAudit_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._frmInvAudit_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me._frmInvAudit_Toolbars_Dock_Area_Top)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmInvSafeStock"
        Me.frmInvAudit_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.frmInvAudit_Fill_Panel.ResumeLayout(False)
        CType(Me.UltraGrid1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraCalcManager1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraDataSource1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        CType(Me.cbxStockLevel, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtProdSpec, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtProdName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cbxCat, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cbxRootCat, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents frmInvAudit_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents _frmInvAudit_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmInvAudit_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmInvAudit_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmInvAudit_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents cbxCat As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents btnFind As Infragistics.Win.Misc.UltraButton
    Friend WithEvents UltraGrid1 As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents UltraDataSource1 As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents UltraCalcManager1 As Infragistics.Win.UltraWinCalcManager.UltraCalcManager
    Friend WithEvents txtProdName As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtProdSpec As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel3 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents cbxRootCat As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel4 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents cbxStockLevel As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel5 As Infragistics.Win.Misc.UltraLabel
End Class
