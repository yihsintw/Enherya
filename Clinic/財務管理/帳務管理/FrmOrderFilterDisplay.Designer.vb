<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmOrderFilterDisplay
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmOrderFilterDisplay))
        Dim Appearance58 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("ord010", -1)
        Dim UltraGridColumn1 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_date")
        Dim UltraGridColumn2 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
        Dim UltraGridColumn3 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name")
        Dim UltraGridColumn4 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_price")
        Dim UltraGridColumn5 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payment")
        Dim UltraGridColumn6 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("comment")
        Dim UltraGridColumn7 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cash")
        Dim UltraGridColumn8 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("credit")
        Dim UltraGridColumn9 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("checks")
        Dim UltraGridColumn10 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("remit")
        Dim UltraGridColumn11 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("third")
        Dim UltraGridColumn12 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("refund")
        Dim UltraGridColumn13 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("handsheet")
        Dim Appearance98 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance99 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance100 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance101 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance102 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance103 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance104 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance105 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance106 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance107 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance121 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn27 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_date")
        Dim UltraDataColumn28 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn29 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn30 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_price")
        Dim UltraDataColumn31 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payment")
        Dim UltraDataColumn32 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("comment")
        Dim UltraDataColumn33 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cash")
        Dim UltraDataColumn34 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("credit")
        Dim UltraDataColumn35 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("checks")
        Dim UltraDataColumn36 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("remit")
        Dim UltraDataColumn37 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("third")
        Dim UltraDataColumn38 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("refund")
        Dim UltraDataColumn39 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("handsheet")
        Dim Appearance113 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance118 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance44 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance119 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance120 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataBand2 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("ord010_payment")
        Dim UltraDataColumn40 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn41 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn42 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payment_type")
        Dim UltraDataColumn43 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("amount")
        Dim UltraDataColumn44 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("refund_type")
        Dim UltraDataColumn45 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("acc_date")
        Dim UltraDataColumn46 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cash")
        Dim UltraDataColumn47 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("credit")
        Dim UltraDataColumn48 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("checks")
        Dim UltraDataColumn49 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("remit")
        Dim UltraDataColumn50 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("third")
        Dim UltraDataColumn51 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("refund")
        Dim UltraDataColumn52 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("handsheet")
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraToolbar2 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("MainMenu")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuExit")
        Dim ButtonTool3 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("ViewOrder")
        Dim ButtonTool10 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("ChangeOrderFilterSetting")
        Dim ButtonTool13 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("OrderExceptionList")
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuExit")
        Dim Appearance109 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool8 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuConsult")
        Dim Appearance110 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim PopupMenuTool1 As Infragistics.Win.UltraWinToolbars.PopupMenuTool = New Infragistics.Win.UltraWinToolbars.PopupMenuTool("PopupMenuTool1")
        Dim ButtonTool6 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuModifyOrder")
        Dim ButtonTool7 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuExit")
        Dim ButtonTool4 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuModifyOrder")
        Dim Appearance111 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool9 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuPrint")
        Dim ButtonTool12 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuCustInfo")
        Dim Appearance112 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool5 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("ViewOrder")
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool11 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("ChangeOrderFilterSetting")
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool14 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("OrderExceptionList")
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.FrmAppointmentSearch_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        Me.pnlContent = New System.Windows.Forms.Panel()
        Me.grdDisplay = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.UltraCalcManager1 = New Infragistics.Win.UltraWinCalcManager.UltraCalcManager(Me.components)
        Me.dsDisplay = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.UltraSplitter1 = New Infragistics.Win.Misc.UltraSplitter()
        Me.UltraPanel1 = New Infragistics.Win.Misc.UltraPanel()
        Me.pnlDisplayPane = New System.Windows.Forms.Panel()
        Me.btnExport = New Infragistics.Win.Misc.UltraButton()
        Me.ImageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.btnSearch = New Infragistics.Win.Misc.UltraButton()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.rbnOrderDate = New System.Windows.Forms.RadioButton()
        Me.rbnPaymentDate = New System.Windows.Forms.RadioButton()
        Me.SearchYrMon = New Clinic13.ucYearMonth()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.btnCustSelect = New Infragistics.Win.Misc.UltraButton()
        Me.txtFilterName = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.btnClose = New System.Windows.Forms.Button()
        Me.UltraPanel2 = New Infragistics.Win.Misc.UltraPanel()
        Me.UltraLabel8 = New Infragistics.Win.Misc.UltraLabel()
        Me.dsTransferred = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.bwLoad = New System.ComponentModel.BackgroundWorker()
        Me.bwLoadItems = New System.ComponentModel.BackgroundWorker()
        Me.FrmAppointmentSearch_Fill_Panel.ClientArea.SuspendLayout()
        Me.FrmAppointmentSearch_Fill_Panel.SuspendLayout()
        CType(Me.grdDisplay, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraCalcManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsDisplay, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.UltraPanel1.ClientArea.SuspendLayout()
        Me.UltraPanel1.SuspendLayout()
        Me.pnlDisplayPane.SuspendLayout()
        Me.Panel1.SuspendLayout()
        CType(Me.txtFilterName, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.UltraPanel2.ClientArea.SuspendLayout()
        Me.UltraPanel2.SuspendLayout()
        CType(Me.dsTransferred, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'FrmAppointmentSearch_Fill_Panel
        '
        '
        'FrmAppointmentSearch_Fill_Panel.ClientArea
        '
        Me.FrmAppointmentSearch_Fill_Panel.ClientArea.Controls.Add(Me.pnlContent)
        Me.FrmAppointmentSearch_Fill_Panel.ClientArea.Controls.Add(Me.grdDisplay)
        Me.FrmAppointmentSearch_Fill_Panel.ClientArea.Controls.Add(Me.UltraSplitter1)
        Me.FrmAppointmentSearch_Fill_Panel.ClientArea.Controls.Add(Me.UltraPanel1)
        Me.FrmAppointmentSearch_Fill_Panel.ClientArea.Controls.Add(Me.btnClose)
        Me.FrmAppointmentSearch_Fill_Panel.ClientArea.Controls.Add(Me.UltraPanel2)
        Me.FrmAppointmentSearch_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        resources.ApplyResources(Me.FrmAppointmentSearch_Fill_Panel, "FrmAppointmentSearch_Fill_Panel")
        Me.FrmAppointmentSearch_Fill_Panel.Name = "FrmAppointmentSearch_Fill_Panel"
        '
        'pnlContent
        '
        resources.ApplyResources(Me.pnlContent, "pnlContent")
        Me.pnlContent.Name = "pnlContent"
        '
        'grdDisplay
        '
        Me.grdDisplay.CalcManager = Me.UltraCalcManager1
        Me.grdDisplay.DataSource = Me.dsDisplay
        Appearance58.BackColor = System.Drawing.SystemColors.Window
        Appearance58.BorderColor = System.Drawing.SystemColors.InactiveCaption
        resources.ApplyResources(Appearance58.FontData, "Appearance58.FontData")
        resources.ApplyResources(Appearance58, "Appearance58")
        Appearance58.ForceApplyResources = "FontData|"
        Me.grdDisplay.DisplayLayout.Appearance = Appearance58
        UltraGridColumn1.Header.VisiblePosition = 0
        UltraGridColumn2.Header.VisiblePosition = 1
        UltraGridColumn3.Header.VisiblePosition = 2
        UltraGridColumn4.Header.VisiblePosition = 3
        UltraGridColumn5.Header.VisiblePosition = 4
        UltraGridColumn6.Header.VisiblePosition = 5
        UltraGridColumn7.Header.VisiblePosition = 6
        UltraGridColumn8.Header.VisiblePosition = 7
        UltraGridColumn9.Header.VisiblePosition = 8
        UltraGridColumn10.Header.VisiblePosition = 9
        UltraGridColumn11.Header.VisiblePosition = 10
        UltraGridColumn12.Header.VisiblePosition = 11
        UltraGridColumn13.Header.VisiblePosition = 12
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn1, UltraGridColumn2, UltraGridColumn3, UltraGridColumn4, UltraGridColumn5, UltraGridColumn6, UltraGridColumn7, UltraGridColumn8, UltraGridColumn9, UltraGridColumn10, UltraGridColumn11, UltraGridColumn12, UltraGridColumn13})
        UltraGridBand1.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        UltraGridBand1.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[True]
        UltraGridBand1.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
        resources.ApplyResources(UltraGridBand1, "UltraGridBand1")
        Me.grdDisplay.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Me.grdDisplay.DisplayLayout.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Me.grdDisplay.DisplayLayout.CaptionVisible = Infragistics.Win.DefaultableBoolean.[False]
        Appearance98.BackColor = System.Drawing.SystemColors.ActiveBorder
        Appearance98.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance98.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance98.BorderColor = System.Drawing.SystemColors.Window
        resources.ApplyResources(Appearance98.FontData, "Appearance98.FontData")
        resources.ApplyResources(Appearance98, "Appearance98")
        Appearance98.ForceApplyResources = "FontData|"
        Me.grdDisplay.DisplayLayout.GroupByBox.Appearance = Appearance98
        Appearance99.ForeColor = System.Drawing.SystemColors.GrayText
        resources.ApplyResources(Appearance99.FontData, "Appearance99.FontData")
        resources.ApplyResources(Appearance99, "Appearance99")
        Appearance99.ForceApplyResources = "FontData|"
        Me.grdDisplay.DisplayLayout.GroupByBox.BandLabelAppearance = Appearance99
        Me.grdDisplay.DisplayLayout.GroupByBox.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Appearance100.BackColor = System.Drawing.SystemColors.ControlLightLight
        Appearance100.BackColor2 = System.Drawing.SystemColors.Control
        Appearance100.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance100.ForeColor = System.Drawing.SystemColors.GrayText
        resources.ApplyResources(Appearance100.FontData, "Appearance100.FontData")
        resources.ApplyResources(Appearance100, "Appearance100")
        Appearance100.ForceApplyResources = "FontData|"
        Me.grdDisplay.DisplayLayout.GroupByBox.PromptAppearance = Appearance100
        Appearance101.BackColor = System.Drawing.SystemColors.Window
        Appearance101.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Appearance101.FontData, "Appearance101.FontData")
        resources.ApplyResources(Appearance101, "Appearance101")
        Appearance101.ForceApplyResources = "FontData|"
        Me.grdDisplay.DisplayLayout.Override.ActiveCellAppearance = Appearance101
        Appearance102.BackColor = System.Drawing.SystemColors.Highlight
        Appearance102.ForeColor = System.Drawing.SystemColors.HighlightText
        resources.ApplyResources(Appearance102.FontData, "Appearance102.FontData")
        resources.ApplyResources(Appearance102, "Appearance102")
        Appearance102.ForceApplyResources = "FontData|"
        Me.grdDisplay.DisplayLayout.Override.ActiveRowAppearance = Appearance102
        Me.grdDisplay.DisplayLayout.Override.BorderStyleCell = Infragistics.Win.UIElementBorderStyle.Dotted
        Me.grdDisplay.DisplayLayout.Override.BorderStyleRow = Infragistics.Win.UIElementBorderStyle.Dotted
        Appearance103.BackColor = System.Drawing.SystemColors.Window
        resources.ApplyResources(Appearance103.FontData, "Appearance103.FontData")
        resources.ApplyResources(Appearance103, "Appearance103")
        Appearance103.ForceApplyResources = "FontData|"
        Me.grdDisplay.DisplayLayout.Override.CardAreaAppearance = Appearance103
        Appearance104.BorderColor = System.Drawing.Color.Silver
        Appearance104.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter
        resources.ApplyResources(Appearance104.FontData, "Appearance104.FontData")
        resources.ApplyResources(Appearance104, "Appearance104")
        Appearance104.ForceApplyResources = "FontData|"
        Me.grdDisplay.DisplayLayout.Override.CellAppearance = Appearance104
        Me.grdDisplay.DisplayLayout.Override.CellPadding = 0
        Appearance105.BackColor = System.Drawing.SystemColors.Control
        Appearance105.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance105.BackGradientAlignment = Infragistics.Win.GradientAlignment.Element
        Appearance105.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance105.BorderColor = System.Drawing.SystemColors.Window
        resources.ApplyResources(Appearance105.FontData, "Appearance105.FontData")
        resources.ApplyResources(Appearance105, "Appearance105")
        Appearance105.ForceApplyResources = "FontData|"
        Me.grdDisplay.DisplayLayout.Override.GroupByRowAppearance = Appearance105
        resources.ApplyResources(Appearance106, "Appearance106")
        resources.ApplyResources(Appearance106.FontData, "Appearance106.FontData")
        Appearance106.ForceApplyResources = "FontData|"
        Me.grdDisplay.DisplayLayout.Override.HeaderAppearance = Appearance106
        Me.grdDisplay.DisplayLayout.Override.HeaderStyle = Infragistics.Win.HeaderStyle.WindowsXPCommand
        Appearance107.BackColor = System.Drawing.SystemColors.Window
        Appearance107.BorderColor = System.Drawing.Color.Silver
        resources.ApplyResources(Appearance107.FontData, "Appearance107.FontData")
        resources.ApplyResources(Appearance107, "Appearance107")
        Appearance107.ForceApplyResources = "FontData|"
        Me.grdDisplay.DisplayLayout.Override.RowAppearance = Appearance107
        Appearance121.BackColor = System.Drawing.SystemColors.ControlLight
        resources.ApplyResources(Appearance121.FontData, "Appearance121.FontData")
        resources.ApplyResources(Appearance121, "Appearance121")
        Appearance121.ForceApplyResources = "FontData|"
        Me.grdDisplay.DisplayLayout.Override.TemplateAddRowAppearance = Appearance121
        resources.ApplyResources(Me.grdDisplay, "grdDisplay")
        Me.grdDisplay.Name = "grdDisplay"
        Me.grdDisplay.UpdateMode = Infragistics.Win.UltraWinGrid.UpdateMode.OnCellChangeOrLostFocus
        '
        'UltraCalcManager1
        '
        Me.UltraCalcManager1.ContainingControl = Me
        '
        'dsDisplay
        '
        UltraDataColumn30.DataType = GetType(Integer)
        UltraDataColumn31.DataType = GetType(Integer)
        UltraDataColumn33.DataType = GetType(Integer)
        UltraDataColumn33.DefaultValue = 0
        UltraDataColumn34.DataType = GetType(Integer)
        UltraDataColumn34.DefaultValue = 0
        UltraDataColumn35.DataType = GetType(Integer)
        UltraDataColumn35.DefaultValue = 0
        UltraDataColumn36.DataType = GetType(Integer)
        UltraDataColumn36.DefaultValue = 0
        UltraDataColumn37.DataType = GetType(Integer)
        UltraDataColumn38.DataType = GetType(Integer)
        UltraDataColumn39.DataType = GetType(Integer)
        Me.dsDisplay.Band.Columns.AddRange(New Object() {UltraDataColumn27, UltraDataColumn28, UltraDataColumn29, UltraDataColumn30, UltraDataColumn31, UltraDataColumn32, UltraDataColumn33, UltraDataColumn34, UltraDataColumn35, UltraDataColumn36, UltraDataColumn37, UltraDataColumn38, UltraDataColumn39})
        Me.dsDisplay.Band.Key = "ord010"
        '
        'UltraSplitter1
        '
        Me.UltraSplitter1.BackColor = System.Drawing.SystemColors.Control
        resources.ApplyResources(Me.UltraSplitter1, "UltraSplitter1")
        Me.UltraSplitter1.Name = "UltraSplitter1"
        Me.UltraSplitter1.RestoreExtent = 121
        '
        'UltraPanel1
        '
        Appearance113.BackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(255, Byte), Integer))
        resources.ApplyResources(Appearance113.FontData, "Appearance113.FontData")
        resources.ApplyResources(Appearance113, "Appearance113")
        Appearance113.ForceApplyResources = "FontData|"
        Me.UltraPanel1.Appearance = Appearance113
        '
        'UltraPanel1.ClientArea
        '
        Me.UltraPanel1.ClientArea.Controls.Add(Me.pnlDisplayPane)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.btnCustSelect)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.txtFilterName)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.UltraLabel2)
        resources.ApplyResources(Me.UltraPanel1, "UltraPanel1")
        Me.UltraPanel1.Name = "UltraPanel1"
        '
        'pnlDisplayPane
        '
        Me.pnlDisplayPane.Controls.Add(Me.btnExport)
        Me.pnlDisplayPane.Controls.Add(Me.btnSearch)
        Me.pnlDisplayPane.Controls.Add(Me.Panel1)
        Me.pnlDisplayPane.Controls.Add(Me.SearchYrMon)
        Me.pnlDisplayPane.Controls.Add(Me.UltraLabel1)
        resources.ApplyResources(Me.pnlDisplayPane, "pnlDisplayPane")
        Me.pnlDisplayPane.Name = "pnlDisplayPane"
        '
        'btnExport
        '
        Me.btnExport.ButtonStyle = Infragistics.Win.UIElementButtonStyle.ButtonSoft
        resources.ApplyResources(Me.btnExport, "btnExport")
        Me.btnExport.ImageList = Me.ImageList1
        Me.btnExport.Name = "btnExport"
        '
        'ImageList1
        '
        Me.ImageList1.ImageStream = CType(resources.GetObject("ImageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.ImageList1.TransparentColor = System.Drawing.Color.Transparent
        Me.ImageList1.Images.SetKeyName(0, "Refresh.png")
        '
        'btnSearch
        '
        Appearance2.Image = "Refresh.png"
        resources.ApplyResources(Appearance2.FontData, "Appearance2.FontData")
        resources.ApplyResources(Appearance2, "Appearance2")
        Appearance2.ForceApplyResources = "FontData|"
        Me.btnSearch.Appearance = Appearance2
        Me.btnSearch.ButtonStyle = Infragistics.Win.UIElementButtonStyle.ButtonSoft
        resources.ApplyResources(Me.btnSearch, "btnSearch")
        Me.btnSearch.ImageList = Me.ImageList1
        Me.btnSearch.Name = "btnSearch"
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.rbnOrderDate)
        Me.Panel1.Controls.Add(Me.rbnPaymentDate)
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Name = "Panel1"
        '
        'rbnOrderDate
        '
        resources.ApplyResources(Me.rbnOrderDate, "rbnOrderDate")
        Me.rbnOrderDate.Name = "rbnOrderDate"
        Me.rbnOrderDate.UseVisualStyleBackColor = True
        '
        'rbnPaymentDate
        '
        resources.ApplyResources(Me.rbnPaymentDate, "rbnPaymentDate")
        Me.rbnPaymentDate.Checked = True
        Me.rbnPaymentDate.Name = "rbnPaymentDate"
        Me.rbnPaymentDate.TabStop = True
        Me.rbnPaymentDate.UseVisualStyleBackColor = True
        '
        'SearchYrMon
        '
        Me.SearchYrMon.AllowNull = False
        resources.ApplyResources(Me.SearchYrMon, "SearchYrMon")
        'Me.SearchYrMon.Month = 0
        Me.SearchYrMon.Name = "SearchYrMon"
        Me.SearchYrMon.OpenFullPermission = False
        Me.SearchYrMon.PermissionType = BeautyDAL.BaseUserControl.enuPermissionType.Limited
        Me.SearchYrMon.SizeInPoints = 0!
        'Me.SearchYrMon.Year = 2015
        '
        'UltraLabel1
        '
        resources.ApplyResources(Appearance118, "Appearance118")
        resources.ApplyResources(Appearance118.FontData, "Appearance118.FontData")
        Appearance118.ForceApplyResources = "FontData|"
        Me.UltraLabel1.Appearance = Appearance118
        resources.ApplyResources(Me.UltraLabel1, "UltraLabel1")
        Me.UltraLabel1.Name = "UltraLabel1"
        '
        'btnCustSelect
        '
        Appearance44.Image = CType(resources.GetObject("Appearance44.Image"), Object)
        Appearance44.ImageHAlign = Infragistics.Win.HAlign.Center
        resources.ApplyResources(Appearance44, "Appearance44")
        resources.ApplyResources(Appearance44.FontData, "Appearance44.FontData")
        Appearance44.ForceApplyResources = "|FontData"
        Me.btnCustSelect.Appearance = Appearance44
        resources.ApplyResources(Me.btnCustSelect, "btnCustSelect")
        Me.btnCustSelect.Name = "btnCustSelect"
        '
        'txtFilterName
        '
        resources.ApplyResources(Me.txtFilterName, "txtFilterName")
        Me.txtFilterName.MaxLength = 40
        Me.txtFilterName.Name = "txtFilterName"
        Me.txtFilterName.ReadOnly = True
        Me.txtFilterName.TabStop = False
        '
        'UltraLabel2
        '
        resources.ApplyResources(Appearance14, "Appearance14")
        resources.ApplyResources(Appearance14.FontData, "Appearance14.FontData")
        Appearance14.ForceApplyResources = "|FontData"
        Me.UltraLabel2.Appearance = Appearance14
        resources.ApplyResources(Me.UltraLabel2, "UltraLabel2")
        Me.UltraLabel2.Name = "UltraLabel2"
        '
        'btnClose
        '
        Me.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel
        resources.ApplyResources(Me.btnClose, "btnClose")
        Me.btnClose.Name = "btnClose"
        Me.btnClose.UseVisualStyleBackColor = True
        '
        'UltraPanel2
        '
        Appearance119.BackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(255, Byte), Integer))
        resources.ApplyResources(Appearance119.FontData, "Appearance119.FontData")
        resources.ApplyResources(Appearance119, "Appearance119")
        Appearance119.ForceApplyResources = "FontData|"
        Me.UltraPanel2.Appearance = Appearance119
        '
        'UltraPanel2.ClientArea
        '
        Me.UltraPanel2.ClientArea.Controls.Add(Me.UltraLabel8)
        resources.ApplyResources(Me.UltraPanel2, "UltraPanel2")
        Me.UltraPanel2.Name = "UltraPanel2"
        '
        'UltraLabel8
        '
        resources.ApplyResources(Appearance120, "Appearance120")
        resources.ApplyResources(Appearance120.FontData, "Appearance120.FontData")
        Appearance120.ForceApplyResources = "FontData|"
        Me.UltraLabel8.Appearance = Appearance120
        resources.ApplyResources(Me.UltraLabel8, "UltraLabel8")
        Me.UltraLabel8.Name = "UltraLabel8"
        '
        'dsTransferred
        '
        UltraDataColumn43.DataType = GetType(Integer)
        UltraDataBand2.Columns.AddRange(New Object() {UltraDataColumn40, UltraDataColumn41, UltraDataColumn42, UltraDataColumn43, UltraDataColumn44})
        Me.dsTransferred.Band.ChildBands.AddRange(New Object() {UltraDataBand2})
        UltraDataColumn45.DataType = GetType(Date)
        UltraDataColumn46.DataType = GetType(Integer)
        UltraDataColumn46.DefaultValue = 0
        UltraDataColumn47.DataType = GetType(Integer)
        UltraDataColumn47.DefaultValue = 0
        UltraDataColumn48.DataType = GetType(Integer)
        UltraDataColumn48.DefaultValue = 0
        UltraDataColumn49.DataType = GetType(Integer)
        UltraDataColumn49.DefaultValue = 0
        UltraDataColumn50.DataType = GetType(Integer)
        UltraDataColumn51.DataType = GetType(Integer)
        UltraDataColumn52.DataType = GetType(Integer)
        Me.dsTransferred.Band.Columns.AddRange(New Object() {UltraDataColumn45, UltraDataColumn46, UltraDataColumn47, UltraDataColumn48, UltraDataColumn49, UltraDataColumn50, UltraDataColumn51, UltraDataColumn52})
        Me.dsTransferred.Band.Key = "ord010"
        '
        '_FrmAppointmentSearch_Toolbars_Dock_Area_Left
        '
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Left.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._FrmAppointmentSearch_Toolbars_Dock_Area_Left, "_FrmAppointmentSearch_Toolbars_Dock_Area_Left")
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Left.Name = "_FrmAppointmentSearch_Toolbars_Dock_Area_Left"
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'UltraToolbarsManager1
        '
        resources.ApplyResources(Appearance12.FontData, "Appearance12.FontData")
        resources.ApplyResources(Appearance12, "Appearance12")
        Appearance12.ForceApplyResources = "FontData|"
        Me.UltraToolbarsManager1.Appearance = Appearance12
        Me.UltraToolbarsManager1.DesignerFlags = 1
        Me.UltraToolbarsManager1.DockWithinContainer = Me
        Me.UltraToolbarsManager1.DockWithinContainerBaseType = GetType(System.Windows.Forms.Form)
        Me.UltraToolbarsManager1.ShowFullMenusDelay = 500
        Me.UltraToolbarsManager1.Style = Infragistics.Win.UltraWinToolbars.ToolbarStyle.Office2007
        UltraToolbar2.DockedColumn = 0
        UltraToolbar2.DockedRow = 0
        UltraToolbar2.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1, ButtonTool3, ButtonTool10, ButtonTool13})
        resources.ApplyResources(UltraToolbar2, "UltraToolbar2")
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar2})
        resources.ApplyResources(Appearance109.FontData, "Appearance109.FontData")
        Appearance109.Image = Global.Clinic13.My.Resources.Resources.PurpleSquare
        resources.ApplyResources(Appearance109, "Appearance109")
        Appearance109.ForceApplyResources = "FontData|"
        ButtonTool2.SharedPropsInternal.AppearancesSmall.Appearance = Appearance109
        resources.ApplyResources(ButtonTool2.SharedPropsInternal, "ButtonTool2.SharedPropsInternal")
        ButtonTool2.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool2.ForceApplyResources = "SharedPropsInternal"
        Appearance110.Image = Global.Clinic13.My.Resources.Resources.one_cell_left
        resources.ApplyResources(Appearance110.FontData, "Appearance110.FontData")
        resources.ApplyResources(Appearance110, "Appearance110")
        Appearance110.ForceApplyResources = "FontData|"
        ButtonTool8.SharedPropsInternal.AppearancesSmall.Appearance = Appearance110
        resources.ApplyResources(ButtonTool8.SharedPropsInternal, "ButtonTool8.SharedPropsInternal")
        ButtonTool8.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool8.SharedPropsInternal.Enabled = False
        ButtonTool8.ForceApplyResources = "SharedPropsInternal"
        resources.ApplyResources(PopupMenuTool1.SharedPropsInternal, "PopupMenuTool1.SharedPropsInternal")
        PopupMenuTool1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool6, ButtonTool7})
        PopupMenuTool1.ForceApplyResources = "SharedPropsInternal"
        Appearance111.Image = Global.Clinic13.My.Resources.Resources.TaskDialog
        resources.ApplyResources(Appearance111.FontData, "Appearance111.FontData")
        resources.ApplyResources(Appearance111, "Appearance111")
        Appearance111.ForceApplyResources = "FontData|"
        ButtonTool4.SharedPropsInternal.AppearancesSmall.Appearance = Appearance111
        resources.ApplyResources(ButtonTool4.SharedPropsInternal, "ButtonTool4.SharedPropsInternal")
        ButtonTool4.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool4.SharedPropsInternal.Enabled = False
        ButtonTool4.ForceApplyResources = "SharedPropsInternal"
        resources.ApplyResources(ButtonTool9.SharedPropsInternal, "ButtonTool9.SharedPropsInternal")
        ButtonTool9.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool9.SharedPropsInternal.Enabled = False
        ButtonTool9.ForceApplyResources = "SharedPropsInternal"
        Appearance112.Image = Global.Clinic13.My.Resources.Resources.Accountant_Edit
        resources.ApplyResources(Appearance112.FontData, "Appearance112.FontData")
        resources.ApplyResources(Appearance112, "Appearance112")
        Appearance112.ForceApplyResources = "FontData|"
        ButtonTool12.SharedPropsInternal.AppearancesSmall.Appearance = Appearance112
        resources.ApplyResources(ButtonTool12.SharedPropsInternal, "ButtonTool12.SharedPropsInternal")
        ButtonTool12.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool12.SharedPropsInternal.Enabled = False
        ButtonTool12.ForceApplyResources = "SharedPropsInternal"
        Appearance11.Image = Global.Clinic13.My.Resources.Resources.clipboard
        resources.ApplyResources(Appearance11.FontData, "Appearance11.FontData")
        resources.ApplyResources(Appearance11, "Appearance11")
        Appearance11.ForceApplyResources = "FontData|"
        ButtonTool5.SharedPropsInternal.AppearancesSmall.Appearance = Appearance11
        resources.ApplyResources(ButtonTool5.SharedPropsInternal, "ButtonTool5.SharedPropsInternal")
        ButtonTool5.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool5.ForceApplyResources = "SharedPropsInternal"
        Appearance1.Image = Global.Clinic13.My.Resources.Resources.settings2
        resources.ApplyResources(Appearance1.FontData, "Appearance1.FontData")
        resources.ApplyResources(Appearance1, "Appearance1")
        Appearance1.ForceApplyResources = "FontData|"
        ButtonTool11.SharedPropsInternal.AppearancesSmall.Appearance = Appearance1
        resources.ApplyResources(ButtonTool11.SharedPropsInternal, "ButtonTool11.SharedPropsInternal")
        ButtonTool11.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool11.ForceApplyResources = "SharedPropsInternal"
        Appearance13.Image = Global.Clinic13.My.Resources.Resources.ThumbNail
        resources.ApplyResources(Appearance13.FontData, "Appearance13.FontData")
        resources.ApplyResources(Appearance13, "Appearance13")
        Appearance13.ForceApplyResources = "FontData|"
        ButtonTool14.SharedPropsInternal.AppearancesSmall.Appearance = Appearance13
        resources.ApplyResources(ButtonTool14.SharedPropsInternal, "ButtonTool14.SharedPropsInternal")
        ButtonTool14.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool14.ForceApplyResources = "SharedPropsInternal"
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool2, ButtonTool8, PopupMenuTool1, ButtonTool4, ButtonTool9, ButtonTool12, ButtonTool5, ButtonTool11, ButtonTool14})
        '
        '_FrmAppointmentSearch_Toolbars_Dock_Area_Right
        '
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Right.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._FrmAppointmentSearch_Toolbars_Dock_Area_Right, "_FrmAppointmentSearch_Toolbars_Dock_Area_Right")
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Right.Name = "_FrmAppointmentSearch_Toolbars_Dock_Area_Right"
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_FrmAppointmentSearch_Toolbars_Dock_Area_Top
        '
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Top.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._FrmAppointmentSearch_Toolbars_Dock_Area_Top, "_FrmAppointmentSearch_Toolbars_Dock_Area_Top")
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Top.Name = "_FrmAppointmentSearch_Toolbars_Dock_Area_Top"
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_FrmAppointmentSearch_Toolbars_Dock_Area_Bottom
        '
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._FrmAppointmentSearch_Toolbars_Dock_Area_Bottom, "_FrmAppointmentSearch_Toolbars_Dock_Area_Bottom")
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Bottom.Name = "_FrmAppointmentSearch_Toolbars_Dock_Area_Bottom"
        Me._FrmAppointmentSearch_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        resources.ApplyResources(Me.ContextMenuStrip1, "ContextMenuStrip1")
        '
        'bwLoad
        '
        '
        'bwLoadItems
        '
        '
        'FrmOrderFilterDisplay
        '
        Me.AcceptButton = Me.btnSearch
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.btnClose
        Me.Controls.Add(Me.FrmAppointmentSearch_Fill_Panel)
        Me.Controls.Add(Me._FrmAppointmentSearch_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._FrmAppointmentSearch_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._FrmAppointmentSearch_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me._FrmAppointmentSearch_Toolbars_Dock_Area_Top)
        Me.Name = "FrmOrderFilterDisplay"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.FrmAppointmentSearch_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.FrmAppointmentSearch_Fill_Panel.ResumeLayout(False)
        CType(Me.grdDisplay, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraCalcManager1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsDisplay, System.ComponentModel.ISupportInitialize).EndInit()
        Me.UltraPanel1.ClientArea.ResumeLayout(False)
        Me.UltraPanel1.ResumeLayout(False)
        Me.pnlDisplayPane.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.txtFilterName, System.ComponentModel.ISupportInitialize).EndInit()
        Me.UltraPanel2.ClientArea.ResumeLayout(False)
        Me.UltraPanel2.ResumeLayout(False)
        CType(Me.dsTransferred, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents FrmAppointmentSearch_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents _FrmAppointmentSearch_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _FrmAppointmentSearch_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _FrmAppointmentSearch_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _FrmAppointmentSearch_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents UltraPanel1 As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents ImageList1 As System.Windows.Forms.ImageList
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents UltraCalcManager1 As Infragistics.Win.UltraWinCalcManager.UltraCalcManager
    Friend WithEvents UltraPanel2 As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents UltraLabel8 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents ContextMenuStrip1 As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents dsDisplay As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents dsTransferred As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents UltraSplitter1 As Infragistics.Win.Misc.UltraSplitter
    Friend WithEvents bwLoad As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwLoadItems As System.ComponentModel.BackgroundWorker
    Friend WithEvents SearchYrMon As Clinic13.ucYearMonth
    Friend WithEvents btnSearch As Infragistics.Win.Misc.UltraButton
    Friend WithEvents btnCustSelect As Infragistics.Win.Misc.UltraButton
    Friend WithEvents txtFilterName As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents pnlDisplayPane As System.Windows.Forms.Panel
    Friend WithEvents pnlContent As System.Windows.Forms.Panel
    Friend WithEvents grdDisplay As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents rbnOrderDate As System.Windows.Forms.RadioButton
    Friend WithEvents rbnPaymentDate As System.Windows.Forms.RadioButton
    Friend WithEvents btnExport As Infragistics.Win.Misc.UltraButton
End Class
