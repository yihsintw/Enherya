Namespace Selectors


    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class frmSelectOrders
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
            Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
            Dim UltraGridColumn1 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pkey")
            Dim UltraGridColumn2 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
            Dim UltraGridColumn3 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_id")
            Dim UltraGridColumn4 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name")
            Dim UltraGridColumn5 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_date")
            Dim UltraGridColumn6 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_approved")
            Dim UltraGridColumn7 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_closed")
            Dim UltraGridColumn8 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_item")
            Dim UltraGridColumn9 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("approved", 0)
            Dim UltraGridColumn10 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("closed", 1)
            Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance10 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim UltraGridBand2 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("order_item", 0)
            Dim UltraGridColumn11 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pkey")
            Dim UltraGridColumn12 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("heal_detail_no")
            Dim UltraGridColumn13 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("full_name")
            Dim UltraGridColumn14 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_method")
            Dim Appearance20 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance21 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance18 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance19 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim UltraDataBand1 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("order_item")
            Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
            Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("heal_detail_no")
            Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("full_name")
            Dim UltraDataColumn4 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_method")
            Dim UltraDataColumn5 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
            Dim UltraDataColumn6 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
            Dim UltraDataColumn7 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_id")
            Dim UltraDataColumn8 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
            Dim UltraDataColumn9 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_date")
            Dim UltraDataColumn10 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_approved")
            Dim UltraDataColumn11 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_closed")
            Dim ValueListItem4 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
            Dim ValueListItem5 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
            Dim ValueListItem6 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
            Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim ValueListItem3 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
            Dim ValueListItem1 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
            Dim ValueListItem2 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
            Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSelectOrders))
            Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("UltraToolbar1")
            Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuClose")
            Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuClose")
            Me.frmSelectOrders_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
            Me.grdResult = New Infragistics.Win.UltraWinGrid.UltraGrid()
            Me.UltraCalcManager1 = New Infragistics.Win.UltraWinCalcManager.UltraCalcManager(Me.components)
            Me.dsOrder = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
            Me.Panel1 = New System.Windows.Forms.Panel()
            Me.cbxOrdStatus = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
            Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel()
            Me.cbxConfirmStatus = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
            Me.UltraLabel6 = New Infragistics.Win.Misc.UltraLabel()
            Me.lblCount = New Infragistics.Win.Misc.UltraLabel()
            Me.dtpEndDate = New Infragistics.Win.UltraWinEditors.UltraDateTimeEditor()
            Me.UltraLabel4 = New Infragistics.Win.Misc.UltraLabel()
            Me.dtpStartDate = New Infragistics.Win.UltraWinEditors.UltraDateTimeEditor()
            Me.UltraLabel5 = New Infragistics.Win.Misc.UltraLabel()
            Me.pnlHeader = New System.Windows.Forms.Panel()
            Me.btnClearAll = New Infragistics.Win.Misc.UltraButton()
            Me.btnFind = New Infragistics.Win.Misc.UltraButton()
            Me.txtCustID = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
            Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
            Me.txtCustName = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
            Me.F = New Infragistics.Win.Misc.UltraLabel()
            Me.txtOrderNum = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
            Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
            Me.btnCancel = New Infragistics.Win.Misc.UltraButton()
            Me._frmSelectOrders_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
            Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
            Me._frmSelectOrders_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
            Me._frmSelectOrders_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
            Me._frmSelectOrders_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
            Me.bwLoad = New System.ComponentModel.BackgroundWorker()
            Me.frmSelectOrders_Fill_Panel.ClientArea.SuspendLayout()
            Me.frmSelectOrders_Fill_Panel.SuspendLayout()
            CType(Me.grdResult, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.UltraCalcManager1, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.dsOrder, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.Panel1.SuspendLayout()
            CType(Me.cbxOrdStatus, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.cbxConfirmStatus, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.dtpEndDate, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.dtpStartDate, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.pnlHeader.SuspendLayout()
            CType(Me.txtCustID, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.txtCustName, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.txtOrderNum, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'frmSelectOrders_Fill_Panel
            '
            '
            'frmSelectOrders_Fill_Panel.ClientArea
            '
            Me.frmSelectOrders_Fill_Panel.ClientArea.Controls.Add(Me.grdResult)
            Me.frmSelectOrders_Fill_Panel.ClientArea.Controls.Add(Me.Panel1)
            Me.frmSelectOrders_Fill_Panel.ClientArea.Controls.Add(Me.pnlHeader)
            Me.frmSelectOrders_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
            resources.ApplyResources(Me.frmSelectOrders_Fill_Panel, "frmSelectOrders_Fill_Panel")
            Me.frmSelectOrders_Fill_Panel.Name = "frmSelectOrders_Fill_Panel"
            '
            'grdResult
            '
            Me.grdResult.CalcManager = Me.UltraCalcManager1
            Me.grdResult.DataSource = Me.dsOrder
            Appearance14.BackColor = System.Drawing.Color.White
            Appearance14.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(61, Byte), Integer), CType(CType(149, Byte), Integer), CType(CType(255, Byte), Integer))
            Appearance14.BackGradientStyle = Infragistics.Win.GradientStyle.ForwardDiagonal
            resources.ApplyResources(Appearance14.FontData, "Appearance14.FontData")
            resources.ApplyResources(Appearance14, "Appearance14")
            Appearance14.ForceApplyResources = "FontData|"
            Me.grdResult.DisplayLayout.Appearance = Appearance14
            UltraGridColumn1.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
            UltraGridColumn1.Header.VisiblePosition = 0
            UltraGridColumn1.Hidden = True
            UltraGridColumn2.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
            resources.ApplyResources(UltraGridColumn2.Header, "UltraGridColumn2.Header")
            UltraGridColumn2.Header.VisiblePosition = 1
            UltraGridColumn2.Width = 121
            UltraGridColumn2.ForceApplyResources = "Header"
            UltraGridColumn3.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
            resources.ApplyResources(UltraGridColumn3.Header, "UltraGridColumn3.Header")
            UltraGridColumn3.Header.VisiblePosition = 3
            UltraGridColumn3.Width = 107
            UltraGridColumn3.ForceApplyResources = "Header"
            UltraGridColumn4.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
            resources.ApplyResources(UltraGridColumn4.Header, "UltraGridColumn4.Header")
            UltraGridColumn4.Header.VisiblePosition = 2
            UltraGridColumn4.Width = 102
            UltraGridColumn4.ForceApplyResources = "Header"
            UltraGridColumn5.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
            resources.ApplyResources(UltraGridColumn5.Header, "UltraGridColumn5.Header")
            UltraGridColumn5.Header.VisiblePosition = 4
            UltraGridColumn5.Width = 169
            UltraGridColumn5.ForceApplyResources = "Header"
            UltraGridColumn6.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
            resources.ApplyResources(UltraGridColumn6.Header, "UltraGridColumn6.Header")
            UltraGridColumn6.Header.VisiblePosition = 5
            UltraGridColumn6.Hidden = True
            UltraGridColumn6.ForceApplyResources = "Header"
            UltraGridColumn7.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
            UltraGridColumn7.Header.VisiblePosition = 6
            UltraGridColumn7.Hidden = True
            UltraGridColumn8.Header.VisiblePosition = 9
            UltraGridColumn9.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
            UltraGridColumn9.Formula = "if([is_approved],""已審核"",""待審核"")"
            resources.ApplyResources(UltraGridColumn9.Header, "UltraGridColumn9.Header")
            UltraGridColumn9.Header.VisiblePosition = 7
            UltraGridColumn9.ForceApplyResources = "Header"
            UltraGridColumn10.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
            UltraGridColumn10.Formula = "if([is_closed],""已結案"",""未結案"")"
            resources.ApplyResources(UltraGridColumn10.Header, "UltraGridColumn10.Header")
            UltraGridColumn10.Header.VisiblePosition = 8
            UltraGridColumn10.ForceApplyResources = "Header"
            UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn1, UltraGridColumn2, UltraGridColumn3, UltraGridColumn4, UltraGridColumn5, UltraGridColumn6, UltraGridColumn7, UltraGridColumn8, UltraGridColumn9, UltraGridColumn10})
            resources.ApplyResources(Appearance9.FontData, "Appearance9.FontData")
            resources.ApplyResources(Appearance9, "Appearance9")
            Appearance9.ForceApplyResources = "FontData|"
            UltraGridBand1.Override.CellAppearance = Appearance9
            UltraGridBand1.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
            resources.ApplyResources(Appearance10.FontData, "Appearance10.FontData")
            resources.ApplyResources(Appearance10, "Appearance10")
            Appearance10.ForceApplyResources = "FontData|"
            UltraGridBand1.Override.HeaderAppearance = Appearance10
            UltraGridBand1.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[True]
            UltraGridBand1.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
            UltraGridColumn11.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
            UltraGridColumn11.Header.VisiblePosition = 0
            UltraGridColumn11.Hidden = True
            UltraGridColumn12.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
            resources.ApplyResources(UltraGridColumn12.Header, "UltraGridColumn12.Header")
            UltraGridColumn12.Header.VisiblePosition = 2
            UltraGridColumn12.Width = 114
            UltraGridColumn12.ForceApplyResources = "Header"
            UltraGridColumn13.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
            resources.ApplyResources(UltraGridColumn13.Header, "UltraGridColumn13.Header")
            UltraGridColumn13.Header.VisiblePosition = 3
            UltraGridColumn13.Width = 560
            UltraGridColumn13.ForceApplyResources = "Header"
            UltraGridColumn14.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
            resources.ApplyResources(UltraGridColumn14.Header, "UltraGridColumn14.Header")
            UltraGridColumn14.Header.VisiblePosition = 1
            UltraGridColumn14.Width = 84
            UltraGridColumn14.ForceApplyResources = "Header"
            UltraGridBand2.Columns.AddRange(New Object() {UltraGridColumn11, UltraGridColumn12, UltraGridColumn13, UltraGridColumn14})
            UltraGridBand2.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
            resources.ApplyResources(Appearance20.FontData, "Appearance20.FontData")
            resources.ApplyResources(Appearance20, "Appearance20")
            Appearance20.ForceApplyResources = "FontData|"
            UltraGridBand2.Override.CellAppearance = Appearance20
            resources.ApplyResources(Appearance21.FontData, "Appearance21.FontData")
            resources.ApplyResources(Appearance21, "Appearance21")
            Appearance21.ForceApplyResources = "FontData|"
            UltraGridBand2.Override.HeaderAppearance = Appearance21
            Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
            Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand2)
            Me.grdResult.DisplayLayout.InterBandSpacing = 10
            Appearance15.BackColor = System.Drawing.Color.Transparent
            resources.ApplyResources(Appearance15.FontData, "Appearance15.FontData")
            resources.ApplyResources(Appearance15, "Appearance15")
            Appearance15.ForceApplyResources = "FontData|"
            Me.grdResult.DisplayLayout.Override.CardAreaAppearance = Appearance15
            Appearance16.BackColor = System.Drawing.Color.FromArgb(CType(CType(61, Byte), Integer), CType(CType(149, Byte), Integer), CType(CType(255, Byte), Integer))
            Appearance16.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(1, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(208, Byte), Integer))
            Appearance16.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
            Appearance16.ForeColor = System.Drawing.Color.White
            resources.ApplyResources(Appearance16, "Appearance16")
            Appearance16.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
            resources.ApplyResources(Appearance16.FontData, "Appearance16.FontData")
            Appearance16.ForceApplyResources = "FontData|"
            Me.grdResult.DisplayLayout.Override.HeaderAppearance = Appearance16
            Appearance17.BorderColor = System.Drawing.Color.FromArgb(CType(CType(1, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(208, Byte), Integer))
            resources.ApplyResources(Appearance17.FontData, "Appearance17.FontData")
            resources.ApplyResources(Appearance17, "Appearance17")
            Appearance17.ForceApplyResources = "FontData|"
            Me.grdResult.DisplayLayout.Override.RowAppearance = Appearance17
            Appearance18.BackColor = System.Drawing.Color.FromArgb(CType(CType(61, Byte), Integer), CType(CType(149, Byte), Integer), CType(CType(255, Byte), Integer))
            Appearance18.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(1, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(208, Byte), Integer))
            Appearance18.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
            resources.ApplyResources(Appearance18.FontData, "Appearance18.FontData")
            resources.ApplyResources(Appearance18, "Appearance18")
            Appearance18.ForceApplyResources = "FontData|"
            Me.grdResult.DisplayLayout.Override.RowSelectorAppearance = Appearance18
            Me.grdResult.DisplayLayout.Override.RowSelectorWidth = 12
            Me.grdResult.DisplayLayout.Override.RowSpacingBefore = 2
            Appearance19.BackColor = System.Drawing.Color.FromArgb(CType(CType(129, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(226, Byte), Integer))
            Appearance19.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(221, Byte), Integer), CType(CType(235, Byte), Integer), CType(CType(254, Byte), Integer))
            Appearance19.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
            Appearance19.ForeColor = System.Drawing.Color.Black
            resources.ApplyResources(Appearance19.FontData, "Appearance19.FontData")
            resources.ApplyResources(Appearance19, "Appearance19")
            Appearance19.ForceApplyResources = "FontData|"
            Me.grdResult.DisplayLayout.Override.SelectedRowAppearance = Appearance19
            Me.grdResult.DisplayLayout.RowConnectorColor = System.Drawing.Color.FromArgb(CType(CType(1, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(208, Byte), Integer))
            Me.grdResult.DisplayLayout.RowConnectorStyle = Infragistics.Win.UltraWinGrid.RowConnectorStyle.Solid
            resources.ApplyResources(Me.grdResult, "grdResult")
            Me.grdResult.Name = "grdResult"
            '
            'UltraCalcManager1
            '
            Me.UltraCalcManager1.ContainingControl = Me
            '
            'dsOrder
            '
            UltraDataColumn1.DataType = GetType(System.Guid)
            UltraDataBand1.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3, UltraDataColumn4})
            Me.dsOrder.Band.ChildBands.AddRange(New Object() {UltraDataBand1})
            UltraDataColumn5.DataType = GetType(System.Guid)
            UltraDataColumn9.DataType = GetType(Date)
            UltraDataColumn10.DataType = GetType(Boolean)
            UltraDataColumn11.DataType = GetType(Boolean)
            Me.dsOrder.Band.Columns.AddRange(New Object() {UltraDataColumn5, UltraDataColumn6, UltraDataColumn7, UltraDataColumn8, UltraDataColumn9, UltraDataColumn10, UltraDataColumn11})
            '
            'Panel1
            '
            Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
            Me.Panel1.Controls.Add(Me.cbxOrdStatus)
            Me.Panel1.Controls.Add(Me.UltraLabel3)
            Me.Panel1.Controls.Add(Me.cbxConfirmStatus)
            Me.Panel1.Controls.Add(Me.UltraLabel6)
            Me.Panel1.Controls.Add(Me.lblCount)
            Me.Panel1.Controls.Add(Me.dtpEndDate)
            Me.Panel1.Controls.Add(Me.UltraLabel4)
            Me.Panel1.Controls.Add(Me.dtpStartDate)
            Me.Panel1.Controls.Add(Me.UltraLabel5)
            resources.ApplyResources(Me.Panel1, "Panel1")
            Me.Panel1.Name = "Panel1"
            '
            'cbxOrdStatus
            '
            resources.ApplyResources(Me.cbxOrdStatus, "cbxOrdStatus")
            Me.cbxOrdStatus.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
            ValueListItem4.DataValue = "A"
            resources.ApplyResources(ValueListItem4, "ValueListItem4")
            ValueListItem4.ForceApplyResources = ""
            ValueListItem5.DataValue = "U"
            resources.ApplyResources(ValueListItem5, "ValueListItem5")
            ValueListItem5.ForceApplyResources = ""
            ValueListItem6.DataValue = "C"
            resources.ApplyResources(ValueListItem6, "ValueListItem6")
            ValueListItem6.ForceApplyResources = ""
            Me.cbxOrdStatus.Items.AddRange(New Infragistics.Win.ValueListItem() {ValueListItem4, ValueListItem5, ValueListItem6})
            Me.cbxOrdStatus.Name = "cbxOrdStatus"
            '
            'UltraLabel3
            '
            resources.ApplyResources(Appearance5, "Appearance5")
            resources.ApplyResources(Appearance5.FontData, "Appearance5.FontData")
            Appearance5.ForceApplyResources = "FontData|"
            Me.UltraLabel3.Appearance = Appearance5
            resources.ApplyResources(Me.UltraLabel3, "UltraLabel3")
            Me.UltraLabel3.Name = "UltraLabel3"
            '
            'cbxConfirmStatus
            '
            resources.ApplyResources(Me.cbxConfirmStatus, "cbxConfirmStatus")
            Me.cbxConfirmStatus.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
            ValueListItem3.DataValue = "A"
            resources.ApplyResources(ValueListItem3, "ValueListItem3")
            ValueListItem3.ForceApplyResources = ""
            ValueListItem1.DataValue = "U"
            resources.ApplyResources(ValueListItem1, "ValueListItem1")
            ValueListItem1.ForceApplyResources = ""
            ValueListItem2.DataValue = "C"
            resources.ApplyResources(ValueListItem2, "ValueListItem2")
            ValueListItem2.ForceApplyResources = ""
            Me.cbxConfirmStatus.Items.AddRange(New Infragistics.Win.ValueListItem() {ValueListItem3, ValueListItem1, ValueListItem2})
            Me.cbxConfirmStatus.Name = "cbxConfirmStatus"
            '
            'UltraLabel6
            '
            resources.ApplyResources(Appearance12, "Appearance12")
            resources.ApplyResources(Appearance12.FontData, "Appearance12.FontData")
            Appearance12.ForceApplyResources = "FontData|"
            Me.UltraLabel6.Appearance = Appearance12
            resources.ApplyResources(Me.UltraLabel6, "UltraLabel6")
            Me.UltraLabel6.Name = "UltraLabel6"
            '
            'lblCount
            '
            resources.ApplyResources(Appearance11, "Appearance11")
            resources.ApplyResources(Appearance11.FontData, "Appearance11.FontData")
            Appearance11.ForceApplyResources = "FontData|"
            Me.lblCount.Appearance = Appearance11
            resources.ApplyResources(Me.lblCount, "lblCount")
            Me.lblCount.Name = "lblCount"
            '
            'dtpEndDate
            '
            resources.ApplyResources(Me.dtpEndDate, "dtpEndDate")
            Me.dtpEndDate.DateTime = New Date(2011, 9, 18, 0, 0, 0, 0)
            Me.dtpEndDate.Name = "dtpEndDate"
            Me.dtpEndDate.Value = New Date(2011, 9, 18, 0, 0, 0, 0)
            '
            'UltraLabel4
            '
            resources.ApplyResources(Appearance13, "Appearance13")
            resources.ApplyResources(Appearance13.FontData, "Appearance13.FontData")
            Appearance13.ForceApplyResources = "FontData|"
            Me.UltraLabel4.Appearance = Appearance13
            resources.ApplyResources(Me.UltraLabel4, "UltraLabel4")
            Me.UltraLabel4.Name = "UltraLabel4"
            '
            'dtpStartDate
            '
            resources.ApplyResources(Me.dtpStartDate, "dtpStartDate")
            Me.dtpStartDate.DateTime = New Date(2011, 9, 18, 0, 0, 0, 0)
            Me.dtpStartDate.Name = "dtpStartDate"
            Me.dtpStartDate.Value = New Date(2011, 9, 18, 0, 0, 0, 0)
            '
            'UltraLabel5
            '
            resources.ApplyResources(Appearance4, "Appearance4")
            resources.ApplyResources(Appearance4.FontData, "Appearance4.FontData")
            Appearance4.ForceApplyResources = "FontData|"
            Me.UltraLabel5.Appearance = Appearance4
            resources.ApplyResources(Me.UltraLabel5, "UltraLabel5")
            Me.UltraLabel5.Name = "UltraLabel5"
            '
            'pnlHeader
            '
            Me.pnlHeader.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
            Me.pnlHeader.Controls.Add(Me.btnClearAll)
            Me.pnlHeader.Controls.Add(Me.btnFind)
            Me.pnlHeader.Controls.Add(Me.txtCustID)
            Me.pnlHeader.Controls.Add(Me.UltraLabel2)
            Me.pnlHeader.Controls.Add(Me.txtCustName)
            Me.pnlHeader.Controls.Add(Me.F)
            Me.pnlHeader.Controls.Add(Me.txtOrderNum)
            Me.pnlHeader.Controls.Add(Me.UltraLabel1)
            Me.pnlHeader.Controls.Add(Me.btnCancel)
            resources.ApplyResources(Me.pnlHeader, "pnlHeader")
            Me.pnlHeader.Name = "pnlHeader"
            '
            'btnClearAll
            '
            resources.ApplyResources(Me.btnClearAll, "btnClearAll")
            Me.btnClearAll.Name = "btnClearAll"
            '
            'btnFind
            '
            resources.ApplyResources(Me.btnFind, "btnFind")
            Me.btnFind.Name = "btnFind"
            '
            'txtCustID
            '
            resources.ApplyResources(Appearance8.FontData, "Appearance8.FontData")
            resources.ApplyResources(Appearance8, "Appearance8")
            Appearance8.ForceApplyResources = "FontData|"
            Me.txtCustID.Appearance = Appearance8
            resources.ApplyResources(Me.txtCustID, "txtCustID")
            Me.txtCustID.Name = "txtCustID"
            '
            'UltraLabel2
            '
            resources.ApplyResources(Appearance1.FontData, "Appearance1.FontData")
            resources.ApplyResources(Appearance1, "Appearance1")
            Appearance1.ForceApplyResources = "FontData|"
            Me.UltraLabel2.Appearance = Appearance1
            resources.ApplyResources(Me.UltraLabel2, "UltraLabel2")
            Me.UltraLabel2.Name = "UltraLabel2"
            '
            'txtCustName
            '
            resources.ApplyResources(Appearance7.FontData, "Appearance7.FontData")
            resources.ApplyResources(Appearance7, "Appearance7")
            Appearance7.ForceApplyResources = "FontData|"
            Me.txtCustName.Appearance = Appearance7
            resources.ApplyResources(Me.txtCustName, "txtCustName")
            Me.txtCustName.Name = "txtCustName"
            '
            'F
            '
            resources.ApplyResources(Appearance2.FontData, "Appearance2.FontData")
            resources.ApplyResources(Appearance2, "Appearance2")
            Appearance2.ForceApplyResources = "FontData|"
            Me.F.Appearance = Appearance2
            resources.ApplyResources(Me.F, "F")
            Me.F.Name = "F"
            '
            'txtOrderNum
            '
            resources.ApplyResources(Appearance6.FontData, "Appearance6.FontData")
            resources.ApplyResources(Appearance6, "Appearance6")
            Appearance6.ForceApplyResources = "FontData|"
            Me.txtOrderNum.Appearance = Appearance6
            resources.ApplyResources(Me.txtOrderNum, "txtOrderNum")
            Me.txtOrderNum.Name = "txtOrderNum"
            '
            'UltraLabel1
            '
            resources.ApplyResources(Appearance3.FontData, "Appearance3.FontData")
            resources.ApplyResources(Appearance3, "Appearance3")
            Appearance3.ForceApplyResources = "FontData|"
            Me.UltraLabel1.Appearance = Appearance3
            resources.ApplyResources(Me.UltraLabel1, "UltraLabel1")
            Me.UltraLabel1.Name = "UltraLabel1"
            '
            'btnCancel
            '
            Me.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
            resources.ApplyResources(Me.btnCancel, "btnCancel")
            Me.btnCancel.Name = "btnCancel"
            '
            '_frmSelectOrders_Toolbars_Dock_Area_Left
            '
            Me._frmSelectOrders_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
            Me._frmSelectOrders_Toolbars_Dock_Area_Left.BackColor = System.Drawing.SystemColors.Control
            Me._frmSelectOrders_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
            Me._frmSelectOrders_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
            resources.ApplyResources(Me._frmSelectOrders_Toolbars_Dock_Area_Left, "_frmSelectOrders_Toolbars_Dock_Area_Left")
            Me._frmSelectOrders_Toolbars_Dock_Area_Left.Name = "_frmSelectOrders_Toolbars_Dock_Area_Left"
            Me._frmSelectOrders_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
            '
            'UltraToolbarsManager1
            '
            Me.UltraToolbarsManager1.DesignerFlags = 1
            Me.UltraToolbarsManager1.DockWithinContainer = Me
            Me.UltraToolbarsManager1.DockWithinContainerBaseType = GetType(System.Windows.Forms.Form)
            UltraToolbar1.DockedColumn = 0
            UltraToolbar1.DockedRow = 0
            UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1})
            resources.ApplyResources(UltraToolbar1, "UltraToolbar1")
            Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
            resources.ApplyResources(ButtonTool2.SharedPropsInternal, "ButtonTool2.SharedPropsInternal")
            ButtonTool2.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.TextOnlyAlways
            ButtonTool2.ForceApplyResources = "SharedPropsInternal"
            Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool2})
            '
            '_frmSelectOrders_Toolbars_Dock_Area_Right
            '
            Me._frmSelectOrders_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
            Me._frmSelectOrders_Toolbars_Dock_Area_Right.BackColor = System.Drawing.SystemColors.Control
            Me._frmSelectOrders_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
            Me._frmSelectOrders_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
            resources.ApplyResources(Me._frmSelectOrders_Toolbars_Dock_Area_Right, "_frmSelectOrders_Toolbars_Dock_Area_Right")
            Me._frmSelectOrders_Toolbars_Dock_Area_Right.Name = "_frmSelectOrders_Toolbars_Dock_Area_Right"
            Me._frmSelectOrders_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
            '
            '_frmSelectOrders_Toolbars_Dock_Area_Top
            '
            Me._frmSelectOrders_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
            Me._frmSelectOrders_Toolbars_Dock_Area_Top.BackColor = System.Drawing.SystemColors.Control
            Me._frmSelectOrders_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
            Me._frmSelectOrders_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
            resources.ApplyResources(Me._frmSelectOrders_Toolbars_Dock_Area_Top, "_frmSelectOrders_Toolbars_Dock_Area_Top")
            Me._frmSelectOrders_Toolbars_Dock_Area_Top.Name = "_frmSelectOrders_Toolbars_Dock_Area_Top"
            Me._frmSelectOrders_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
            '
            '_frmSelectOrders_Toolbars_Dock_Area_Bottom
            '
            Me._frmSelectOrders_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
            Me._frmSelectOrders_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.SystemColors.Control
            Me._frmSelectOrders_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
            Me._frmSelectOrders_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
            resources.ApplyResources(Me._frmSelectOrders_Toolbars_Dock_Area_Bottom, "_frmSelectOrders_Toolbars_Dock_Area_Bottom")
            Me._frmSelectOrders_Toolbars_Dock_Area_Bottom.Name = "_frmSelectOrders_Toolbars_Dock_Area_Bottom"
            Me._frmSelectOrders_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
            '
            'bwLoad
            '
            '
            'frmSelectOrders
            '
            Me.AcceptButton = Me.btnFind
            resources.ApplyResources(Me, "$this")
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
            Me.CancelButton = Me.btnCancel
            Me.Controls.Add(Me.frmSelectOrders_Fill_Panel)
            Me.Controls.Add(Me._frmSelectOrders_Toolbars_Dock_Area_Left)
            Me.Controls.Add(Me._frmSelectOrders_Toolbars_Dock_Area_Right)
            Me.Controls.Add(Me._frmSelectOrders_Toolbars_Dock_Area_Bottom)
            Me.Controls.Add(Me._frmSelectOrders_Toolbars_Dock_Area_Top)
            Me.Name = "frmSelectOrders"
            Me.frmSelectOrders_Fill_Panel.ClientArea.ResumeLayout(False)
            Me.frmSelectOrders_Fill_Panel.ResumeLayout(False)
            CType(Me.grdResult, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.UltraCalcManager1, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.dsOrder, System.ComponentModel.ISupportInitialize).EndInit()
            Me.Panel1.ResumeLayout(False)
            CType(Me.cbxOrdStatus, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.cbxConfirmStatus, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.dtpEndDate, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.dtpStartDate, System.ComponentModel.ISupportInitialize).EndInit()
            Me.pnlHeader.ResumeLayout(False)
            CType(Me.txtCustID, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.txtCustName, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.txtOrderNum, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)

        End Sub
        Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
        Friend WithEvents frmSelectOrders_Fill_Panel As Infragistics.Win.Misc.UltraPanel
        Friend WithEvents _frmSelectOrders_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
        Friend WithEvents _frmSelectOrders_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
        Friend WithEvents _frmSelectOrders_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
        Friend WithEvents _frmSelectOrders_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
        Friend WithEvents pnlHeader As System.Windows.Forms.Panel
        Friend WithEvents F As Infragistics.Win.Misc.UltraLabel
        Friend WithEvents txtOrderNum As Infragistics.Win.UltraWinEditors.UltraTextEditor
        Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
        Friend WithEvents txtCustName As Infragistics.Win.UltraWinEditors.UltraTextEditor
        Friend WithEvents txtCustID As Infragistics.Win.UltraWinEditors.UltraTextEditor
        Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
        Friend WithEvents btnFind As Infragistics.Win.Misc.UltraButton
        Friend WithEvents grdResult As Infragistics.Win.UltraWinGrid.UltraGrid
        Friend WithEvents dsOrder As Infragistics.Win.UltraWinDataSource.UltraDataSource
        Friend WithEvents btnCancel As Infragistics.Win.Misc.UltraButton
        Friend WithEvents Panel1 As System.Windows.Forms.Panel
        Friend WithEvents UltraLabel4 As Infragistics.Win.Misc.UltraLabel
        Friend WithEvents UltraLabel5 As Infragistics.Win.Misc.UltraLabel
        Friend WithEvents dtpEndDate As Infragistics.Win.UltraWinEditors.UltraDateTimeEditor
        Friend WithEvents dtpStartDate As Infragistics.Win.UltraWinEditors.UltraDateTimeEditor
        Friend WithEvents btnClearAll As Infragistics.Win.Misc.UltraButton
        Friend WithEvents lblCount As Infragistics.Win.Misc.UltraLabel
        Friend WithEvents UltraLabel3 As Infragistics.Win.Misc.UltraLabel
        Friend WithEvents cbxOrdStatus As Infragistics.Win.UltraWinEditors.UltraComboEditor
        Friend WithEvents cbxConfirmStatus As Infragistics.Win.UltraWinEditors.UltraComboEditor
        Friend WithEvents UltraLabel6 As Infragistics.Win.Misc.UltraLabel
        Friend WithEvents UltraCalcManager1 As Infragistics.Win.UltraWinCalcManager.UltraCalcManager
        Friend WithEvents bwLoad As System.ComponentModel.BackgroundWorker
    End Class

End Namespace