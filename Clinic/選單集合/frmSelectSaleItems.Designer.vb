Namespace Selectors
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class frmSelectSaleItems
        Inherits System.Windows.Forms.Form

        'Form overrides dispose to clean up the component list.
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
            Me.components = New System.ComponentModel.Container()
            Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
            Dim UltraGridColumn11 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod_cat")
            Dim UltraGridColumn12 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod_no")
            Dim UltraGridColumn13 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod_name")
            Dim UltraGridColumn14 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod_spec")
            Dim UltraGridColumn15 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod_unit")
            Dim UltraGridColumn16 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_price")
            Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim UltraGridColumn17 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("root_cat")
            Dim UltraGridColumn18 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sub_cat")
            Dim UltraGridColumn19 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("base_price")
            Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim UltraGridColumn20 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("btnClaim", 0)
            Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance68 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance69 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance70 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance71 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance72 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_cat")
            Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_no")
            Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_name")
            Dim UltraDataColumn4 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_spec")
            Dim UltraDataColumn5 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_unit")
            Dim UltraDataColumn6 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_price")
            Dim UltraDataColumn7 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("root_cat")
            Dim UltraDataColumn8 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sub_cat")
            Dim UltraDataColumn9 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("base_price")
            Dim Appearance73 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance74 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance75 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("UltraToolbar1")
            Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuClose")
            Dim ButtonTool3 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuConfirm")
            Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuClose")
            Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim ButtonTool4 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuConfirm")
            Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSelectSaleItems))
            Me.frmInvAudit_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
            Me.UltraGrid1 = New Infragistics.Win.UltraWinGrid.UltraGrid()
            Me.UltraCalcManager1 = New Infragistics.Win.UltraWinCalcManager.UltraCalcManager(Me.components)
            Me.UltraDataSource1 = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
            Me.Panel1 = New System.Windows.Forms.Panel()
            Me.btnFind = New Infragistics.Win.Misc.UltraButton()
            Me.txtProdSpec = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
            Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel()
            Me.txtProdName = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
            Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
            Me.cbxCat = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
            Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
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
            CType(Me.txtProdSpec, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.txtProdName, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.cbxCat, System.ComponentModel.ISupportInitialize).BeginInit()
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
            Me.frmInvAudit_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
            resources.ApplyResources(Me.frmInvAudit_Fill_Panel, "frmInvAudit_Fill_Panel")
            Me.frmInvAudit_Fill_Panel.Name = "frmInvAudit_Fill_Panel"
            '
            'UltraGrid1
            '
            Me.UltraGrid1.CalcManager = Me.UltraCalcManager1
            Me.UltraGrid1.DataSource = Me.UltraDataSource1
            Appearance5.BackColor = System.Drawing.Color.White
            Appearance5.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(61, Byte), Integer), CType(CType(149, Byte), Integer), CType(CType(255, Byte), Integer))
            Appearance5.BackGradientStyle = Infragistics.Win.GradientStyle.ForwardDiagonal
            resources.ApplyResources(Appearance5.FontData, "Appearance5.FontData")
            resources.ApplyResources(Appearance5, "Appearance5")
            Appearance5.ForceApplyResources = "FontData|"
            Me.UltraGrid1.DisplayLayout.Appearance = Appearance5
            UltraGridColumn11.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
            resources.ApplyResources(UltraGridColumn11.Header, "UltraGridColumn11.Header")
            UltraGridColumn11.Header.VisiblePosition = 2
            UltraGridColumn11.Hidden = True
            UltraGridColumn11.Width = 102
            UltraGridColumn11.ForceApplyResources = "Header"
            UltraGridColumn12.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
            resources.ApplyResources(UltraGridColumn12.Header, "UltraGridColumn12.Header")
            UltraGridColumn12.Header.VisiblePosition = 3
            UltraGridColumn12.Width = 116
            UltraGridColumn12.ForceApplyResources = "Header"
            UltraGridColumn13.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
            resources.ApplyResources(UltraGridColumn13.Header, "UltraGridColumn13.Header")
            UltraGridColumn13.Header.VisiblePosition = 4
            UltraGridColumn13.Width = 227
            UltraGridColumn13.ForceApplyResources = "Header"
            UltraGridColumn14.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
            resources.ApplyResources(UltraGridColumn14.Header, "UltraGridColumn14.Header")
            UltraGridColumn14.Header.VisiblePosition = 5
            UltraGridColumn14.Width = 118
            UltraGridColumn14.ForceApplyResources = "Header"
            UltraGridColumn15.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
            resources.ApplyResources(UltraGridColumn15.Header, "UltraGridColumn15.Header")
            UltraGridColumn15.Header.VisiblePosition = 6
            UltraGridColumn15.Width = 65
            UltraGridColumn15.ForceApplyResources = "Header"
            resources.ApplyResources(Appearance11, "Appearance11")
            Appearance11.ForceApplyResources = ""
            UltraGridColumn16.CellAppearance = Appearance11
            resources.ApplyResources(Appearance12, "Appearance12")
            Appearance12.ForceApplyResources = ""
            UltraGridColumn16.Header.Appearance = Appearance12
            resources.ApplyResources(UltraGridColumn16.Header, "UltraGridColumn16.Header")
            UltraGridColumn16.Header.VisiblePosition = 7
            UltraGridColumn16.Width = 84
            UltraGridColumn16.ForceApplyResources = "Header"
            UltraGridColumn17.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
            resources.ApplyResources(UltraGridColumn17.Header, "UltraGridColumn17.Header")
            UltraGridColumn17.Header.VisiblePosition = 0
            UltraGridColumn17.Width = 149
            UltraGridColumn17.ForceApplyResources = "Header"
            UltraGridColumn18.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
            resources.ApplyResources(UltraGridColumn18.Header, "UltraGridColumn18.Header")
            UltraGridColumn18.Header.VisiblePosition = 1
            UltraGridColumn18.Width = 135
            UltraGridColumn18.ForceApplyResources = "Header"
            UltraGridColumn19.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
            resources.ApplyResources(Appearance13, "Appearance13")
            Appearance13.ForceApplyResources = ""
            UltraGridColumn19.CellAppearance = Appearance13
            resources.ApplyResources(UltraGridColumn19, "UltraGridColumn19")
            resources.ApplyResources(Appearance14, "Appearance14")
            Appearance14.ForceApplyResources = ""
            UltraGridColumn19.Header.Appearance = Appearance14
            resources.ApplyResources(UltraGridColumn19.Header, "UltraGridColumn19.Header")
            UltraGridColumn19.Header.VisiblePosition = 8
            UltraGridColumn19.ForceApplyResources = "|Header"
            UltraGridColumn20.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
            resources.ApplyResources(Appearance15, "Appearance15")
            Appearance15.ForceApplyResources = ""
            UltraGridColumn20.CellAppearance = Appearance15
            UltraGridColumn20.Formula = """選取"""
            resources.ApplyResources(Appearance16, "Appearance16")
            Appearance16.ForceApplyResources = ""
            UltraGridColumn20.Header.Appearance = Appearance16
            resources.ApplyResources(UltraGridColumn20.Header, "UltraGridColumn20.Header")
            UltraGridColumn20.Header.VisiblePosition = 9
            UltraGridColumn20.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.Button
            UltraGridColumn20.Width = 104
            UltraGridColumn20.ForceApplyResources = "Header"
            UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn11, UltraGridColumn12, UltraGridColumn13, UltraGridColumn14, UltraGridColumn15, UltraGridColumn16, UltraGridColumn17, UltraGridColumn18, UltraGridColumn19, UltraGridColumn20})
            UltraGridBand1.Override.AllowDelete = Infragistics.Win.DefaultableBoolean.[False]
            UltraGridBand1.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
            UltraGridBand1.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[True]
            UltraGridBand1.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
            Me.UltraGrid1.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
            Me.UltraGrid1.DisplayLayout.InterBandSpacing = 10
            Appearance68.BackColor = System.Drawing.Color.Transparent
            resources.ApplyResources(Appearance68.FontData, "Appearance68.FontData")
            resources.ApplyResources(Appearance68, "Appearance68")
            Appearance68.ForceApplyResources = "FontData|"
            Me.UltraGrid1.DisplayLayout.Override.CardAreaAppearance = Appearance68
            Appearance69.BackColor = System.Drawing.Color.FromArgb(CType(CType(61, Byte), Integer), CType(CType(149, Byte), Integer), CType(CType(255, Byte), Integer))
            Appearance69.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(1, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(208, Byte), Integer))
            Appearance69.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
            Appearance69.ForeColor = System.Drawing.Color.White
            resources.ApplyResources(Appearance69, "Appearance69")
            Appearance69.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
            resources.ApplyResources(Appearance69.FontData, "Appearance69.FontData")
            Appearance69.ForceApplyResources = "FontData|"
            Me.UltraGrid1.DisplayLayout.Override.HeaderAppearance = Appearance69
            Appearance70.BorderColor = System.Drawing.Color.FromArgb(CType(CType(1, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(208, Byte), Integer))
            resources.ApplyResources(Appearance70.FontData, "Appearance70.FontData")
            resources.ApplyResources(Appearance70, "Appearance70")
            Appearance70.ForceApplyResources = "FontData|"
            Me.UltraGrid1.DisplayLayout.Override.RowAppearance = Appearance70
            Appearance71.BackColor = System.Drawing.Color.FromArgb(CType(CType(61, Byte), Integer), CType(CType(149, Byte), Integer), CType(CType(255, Byte), Integer))
            Appearance71.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(1, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(208, Byte), Integer))
            Appearance71.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
            resources.ApplyResources(Appearance71.FontData, "Appearance71.FontData")
            resources.ApplyResources(Appearance71, "Appearance71")
            Appearance71.ForceApplyResources = "FontData|"
            Me.UltraGrid1.DisplayLayout.Override.RowSelectorAppearance = Appearance71
            Me.UltraGrid1.DisplayLayout.Override.RowSelectorWidth = 12
            Me.UltraGrid1.DisplayLayout.Override.RowSpacingBefore = 2
            Appearance72.BackColor = System.Drawing.Color.FromArgb(CType(CType(129, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(226, Byte), Integer))
            Appearance72.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(221, Byte), Integer), CType(CType(235, Byte), Integer), CType(CType(254, Byte), Integer))
            Appearance72.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
            Appearance72.ForeColor = System.Drawing.Color.Black
            resources.ApplyResources(Appearance72.FontData, "Appearance72.FontData")
            resources.ApplyResources(Appearance72, "Appearance72")
            Appearance72.ForceApplyResources = "FontData|"
            Me.UltraGrid1.DisplayLayout.Override.SelectedRowAppearance = Appearance72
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
            UltraDataColumn6.DataType = GetType(Double)
            UltraDataColumn9.DataType = GetType(Integer)
            Me.UltraDataSource1.Band.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3, UltraDataColumn4, UltraDataColumn5, UltraDataColumn6, UltraDataColumn7, UltraDataColumn8, UltraDataColumn9})
            '
            'Panel1
            '
            Me.Panel1.Controls.Add(Me.btnFind)
            Me.Panel1.Controls.Add(Me.txtProdSpec)
            Me.Panel1.Controls.Add(Me.UltraLabel3)
            Me.Panel1.Controls.Add(Me.txtProdName)
            Me.Panel1.Controls.Add(Me.UltraLabel2)
            Me.Panel1.Controls.Add(Me.cbxCat)
            Me.Panel1.Controls.Add(Me.UltraLabel1)
            resources.ApplyResources(Me.Panel1, "Panel1")
            Me.Panel1.Name = "Panel1"
            '
            'btnFind
            '
            resources.ApplyResources(Me.btnFind, "btnFind")
            Me.btnFind.Name = "btnFind"
            '
            'txtProdSpec
            '
            resources.ApplyResources(Me.txtProdSpec, "txtProdSpec")
            Me.txtProdSpec.Name = "txtProdSpec"
            '
            'UltraLabel3
            '
            resources.ApplyResources(Appearance73, "Appearance73")
            resources.ApplyResources(Appearance73.FontData, "Appearance73.FontData")
            Appearance73.ForceApplyResources = "FontData|"
            Me.UltraLabel3.Appearance = Appearance73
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
            resources.ApplyResources(Appearance74, "Appearance74")
            resources.ApplyResources(Appearance74.FontData, "Appearance74.FontData")
            Appearance74.ForceApplyResources = "FontData|"
            Me.UltraLabel2.Appearance = Appearance74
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
            resources.ApplyResources(Appearance75, "Appearance75")
            resources.ApplyResources(Appearance75.FontData, "Appearance75.FontData")
            Appearance75.ForceApplyResources = "FontData|"
            Me.UltraLabel1.Appearance = Appearance75
            resources.ApplyResources(Me.UltraLabel1, "UltraLabel1")
            Me.UltraLabel1.Name = "UltraLabel1"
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
            resources.ApplyResources(Appearance2.FontData, "Appearance2.FontData")
            resources.ApplyResources(Appearance2, "Appearance2")
            Appearance2.ForceApplyResources = "FontData|"
            UltraToolbar1.Settings.Appearance = Appearance2
            resources.ApplyResources(UltraToolbar1, "UltraToolbar1")
            Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
            Appearance3.Image = Global.Clinic13.My.Resources.Resources.PurpleSquare
            resources.ApplyResources(Appearance3.FontData, "Appearance3.FontData")
            resources.ApplyResources(Appearance3, "Appearance3")
            Appearance3.ForceApplyResources = "FontData|"
            ButtonTool2.SharedPropsInternal.AppearancesSmall.Appearance = Appearance3
            resources.ApplyResources(ButtonTool2.SharedPropsInternal, "ButtonTool2.SharedPropsInternal")
            ButtonTool2.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
            ButtonTool2.ForceApplyResources = "SharedPropsInternal"
            Appearance4.Image = CType(resources.GetObject("Appearance4.Image"), Object)
            resources.ApplyResources(Appearance4.FontData, "Appearance4.FontData")
            resources.ApplyResources(Appearance4, "Appearance4")
            Appearance4.ForceApplyResources = "FontData|"
            ButtonTool4.SharedPropsInternal.AppearancesSmall.Appearance = Appearance4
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
            'frmSelectSaleItems
            '
            resources.ApplyResources(Me, "$this")
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
            Me.Controls.Add(Me.frmInvAudit_Fill_Panel)
            Me.Controls.Add(Me._frmInvAudit_Toolbars_Dock_Area_Left)
            Me.Controls.Add(Me._frmInvAudit_Toolbars_Dock_Area_Right)
            Me.Controls.Add(Me._frmInvAudit_Toolbars_Dock_Area_Bottom)
            Me.Controls.Add(Me._frmInvAudit_Toolbars_Dock_Area_Top)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
            Me.KeyPreview = True
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "frmSelectSaleItems"
            Me.frmInvAudit_Fill_Panel.ClientArea.ResumeLayout(False)
            Me.frmInvAudit_Fill_Panel.ResumeLayout(False)
            CType(Me.UltraGrid1, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.UltraCalcManager1, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.UltraDataSource1, System.ComponentModel.ISupportInitialize).EndInit()
            Me.Panel1.ResumeLayout(False)
            CType(Me.txtProdSpec, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.txtProdName, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.cbxCat, System.ComponentModel.ISupportInitialize).EndInit()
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
    End Class
End Namespace