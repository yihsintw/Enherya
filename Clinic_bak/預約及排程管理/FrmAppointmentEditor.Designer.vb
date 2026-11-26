<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmAppointmentEditor
    Inherits BaseForm ' System.Windows.Forms.Form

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
        Dim ScrollBarLook2 As Infragistics.Win.UltraWinScrollBar.ScrollBarLook = New Infragistics.Win.UltraWinScrollBar.ScrollBarLook()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmAppointmentEditor))
        Dim Appearance18 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
        Dim UltraGridColumn1 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("facility_id")
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn2 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("facility_name")
        Dim UltraGridColumn3 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("rec_count")
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn4 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("detail")
        Dim UltraGridBand2 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("detail", 0)
        Dim UltraGridColumn5 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("StartTime")
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn6 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("EndTime")
        Dim Appearance10 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn7 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pkey_app")
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance41 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn8 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_name")
        Dim Appearance42 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance43 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn9 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("emp_name")
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataBand1 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("detail")
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("StartTime")
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("EndTime")
        Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey_app")
        Dim UltraDataColumn4 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_name")
        Dim UltraDataColumn5 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("emp_name")
        Dim UltraDataColumn6 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("facility_id")
        Dim UltraDataColumn7 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("facility_name")
        Dim UltraDataColumn8 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("rec_count")
        Dim ScrollBarLook1 As Infragistics.Win.UltraWinScrollBar.ScrollBarLook = New Infragistics.Win.UltraWinScrollBar.ScrollBarLook()
        Dim UltraToolTipInfo1 As Infragistics.Win.UltraWinToolTip.UltraToolTipInfo = New Infragistics.Win.UltraWinToolTip.UltraToolTipInfo("檢查手術室是否有空出", Infragistics.Win.ToolTipImage.[Default], Nothing, Infragistics.Win.DefaultableBoolean.[Default])
        Dim Appearance28 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance29 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance30 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance31 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance32 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance89 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraToolTipInfo2 As Infragistics.Win.UltraWinToolTip.UltraToolTipInfo = New Infragistics.Win.UltraWinToolTip.UltraToolTipInfo("選取客戶", Infragistics.Win.ToolTipImage.[Default], Nothing, Infragistics.Win.DefaultableBoolean.[Default])
        Dim Appearance33 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance34 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance35 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance36 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance37 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance38 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance39 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance40 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance44 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance46 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance47 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance45 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("MainTool")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuSave")
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuDelete")
        Dim ButtonTool3 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuClose")
        Dim ButtonTool4 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuSave")
        Dim Appearance19 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance20 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance21 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool5 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuDelete")
        Dim Appearance22 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance23 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance24 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool6 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuClose")
        Dim Appearance25 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance26 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance27 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.FrmAppointmentEditor_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.txtDescription = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel7 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.grdOp = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsOp_Rooms = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.UltraSplitter1 = New Infragistics.Win.Misc.UltraSplitter()
        Me.UltraPanel3 = New Infragistics.Win.Misc.UltraPanel()
        Me.btnCheckOpAvailable = New Infragistics.Win.Misc.UltraButton()
        Me.cbxOpRoom = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel11 = New Infragistics.Win.Misc.UltraLabel()
        Me.cbxEndTime = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel5 = New Infragistics.Win.Misc.UltraLabel()
        Me.cbxStartTime = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel4 = New Infragistics.Win.Misc.UltraLabel()
        Me.dtpDate = New Infragistics.Win.UltraWinEditors.UltraDateTimeEditor()
        Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraPanel1 = New Infragistics.Win.Misc.UltraPanel()
        Me.pnlCustomer = New System.Windows.Forms.Panel()
        Me.btnCustSelect = New Infragistics.Win.Misc.UltraButton()
        Me.lblCustName = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.pnlPractitioner = New System.Windows.Forms.Panel()
        Me.btnPractitionerId = New Infragistics.Win.Misc.UltraButton()
        Me.txtPractitionerId = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel13 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraPanel2 = New Infragistics.Win.Misc.UltraPanel()
        Me.cbxDoctors = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.pnlOrder = New Infragistics.Win.Misc.UltraPanel()
        Me.txtFullName = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel8 = New Infragistics.Win.Misc.UltraLabel()
        Me.btnOrderItem = New Infragistics.Win.Misc.UltraButton()
        Me.txtHeal_Detail_No = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel9 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtOrderNo = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel6 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraPanel5 = New Infragistics.Win.Misc.UltraPanel()
        Me.pnlScheduledItemName = New System.Windows.Forms.Panel()
        Me.txtEventDescr = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.lblConsultDescr = New Infragistics.Win.Misc.UltraLabel()
        Me.pnlNewCustType = New System.Windows.Forms.Panel()
        Me.pnlOnlineEditorName = New System.Windows.Forms.Panel()
        Me.lblOnlineEditorName = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel16 = New Infragistics.Win.Misc.UltraLabel()
        Me.lblNewCustType = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel14 = New Infragistics.Win.Misc.UltraLabel()
        Me.cbxEventName = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel12 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraToolTipManager1 = New Infragistics.Win.UltraWinToolTip.UltraToolTipManager(Me.components)
        Me.bwInitLoad = New System.ComponentModel.BackgroundWorker()
        Me.bwLoadOpRoom = New System.ComponentModel.BackgroundWorker()
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.FrmAppointmentEditor_Fill_Panel.ClientArea.SuspendLayout()
        Me.FrmAppointmentEditor_Fill_Panel.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.Panel3.SuspendLayout()
        CType(Me.txtDescription, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        CType(Me.grdOp, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsOp_Rooms, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.UltraPanel3.ClientArea.SuspendLayout()
        Me.UltraPanel3.SuspendLayout()
        CType(Me.cbxOpRoom, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cbxEndTime, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cbxStartTime, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtpDate, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.UltraPanel1.ClientArea.SuspendLayout()
        Me.UltraPanel1.SuspendLayout()
        Me.pnlCustomer.SuspendLayout()
        Me.pnlPractitioner.SuspendLayout()
        CType(Me.txtPractitionerId, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.UltraPanel2.SuspendLayout()
        CType(Me.cbxDoctors, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlOrder.ClientArea.SuspendLayout()
        Me.pnlOrder.SuspendLayout()
        CType(Me.txtFullName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtHeal_Detail_No, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtOrderNo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.UltraPanel5.ClientArea.SuspendLayout()
        Me.UltraPanel5.SuspendLayout()
        Me.pnlScheduledItemName.SuspendLayout()
        CType(Me.txtEventDescr, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlNewCustType.SuspendLayout()
        Me.pnlOnlineEditorName.SuspendLayout()
        CType(Me.cbxEventName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'FrmAppointmentEditor_Fill_Panel
        '
        '
        'FrmAppointmentEditor_Fill_Panel.ClientArea
        '
        Me.FrmAppointmentEditor_Fill_Panel.ClientArea.Controls.Add(Me.Panel1)
        Me.FrmAppointmentEditor_Fill_Panel.ClientArea.Controls.Add(Me.UltraSplitter1)
        Me.FrmAppointmentEditor_Fill_Panel.ClientArea.Controls.Add(Me.UltraPanel3)
        Me.FrmAppointmentEditor_Fill_Panel.ClientArea.Controls.Add(Me.UltraPanel1)
        Me.FrmAppointmentEditor_Fill_Panel.ClientArea.Controls.Add(Me.pnlOrder)
        Me.FrmAppointmentEditor_Fill_Panel.ClientArea.Controls.Add(Me.UltraPanel5)
        Me.FrmAppointmentEditor_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        resources.ApplyResources(Me.FrmAppointmentEditor_Fill_Panel, "FrmAppointmentEditor_Fill_Panel")
        Me.FrmAppointmentEditor_Fill_Panel.Name = "FrmAppointmentEditor_Fill_Panel"
        ScrollBarLook2.ViewStyle = Infragistics.Win.UltraWinScrollBar.ScrollBarViewStyle.Office2007
        Me.FrmAppointmentEditor_Fill_Panel.ScrollBarLook = ScrollBarLook2
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.Panel3)
        Me.Panel1.Controls.Add(Me.Panel2)
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Name = "Panel1"
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.txtDescription)
        Me.Panel3.Controls.Add(Me.UltraLabel7)
        resources.ApplyResources(Me.Panel3, "Panel3")
        Me.Panel3.Name = "Panel3"
        '
        'txtDescription
        '
        Me.txtDescription.AcceptsReturn = True
        resources.ApplyResources(Me.txtDescription, "txtDescription")
        Me.txtDescription.Name = "txtDescription"
        Me.txtDescription.Scrollbars = System.Windows.Forms.ScrollBars.Vertical
        '
        'UltraLabel7
        '
        resources.ApplyResources(Appearance18, "Appearance18")
        resources.ApplyResources(Appearance18.FontData, "Appearance18.FontData")
        Appearance18.ForceApplyResources = "FontData|"
        Me.UltraLabel7.Appearance = Appearance18
        resources.ApplyResources(Me.UltraLabel7, "UltraLabel7")
        Me.UltraLabel7.Name = "UltraLabel7"
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.grdOp)
        resources.ApplyResources(Me.Panel2, "Panel2")
        Me.Panel2.Name = "Panel2"
        '
        'grdOp
        '
        Me.grdOp.DataSource = Me.dsOp_Rooms
        Appearance1.BackColor = System.Drawing.Color.White
        resources.ApplyResources(Appearance1.FontData, "Appearance1.FontData")
        resources.ApplyResources(Appearance1, "Appearance1")
        Appearance1.ForceApplyResources = "FontData|"
        Me.grdOp.DisplayLayout.Appearance = Appearance1
        UltraGridColumn1.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance2, "Appearance2")
        Appearance2.ForceApplyResources = ""
        UltraGridColumn1.CellAppearance = Appearance2
        resources.ApplyResources(Appearance5, "Appearance5")
        Appearance5.ForceApplyResources = ""
        UltraGridColumn1.Header.Appearance = Appearance5
        resources.ApplyResources(UltraGridColumn1.Header, "UltraGridColumn1.Header")
        UltraGridColumn1.Header.VisiblePosition = 0
        UltraGridColumn1.Hidden = True
        UltraGridColumn1.Width = 49
        UltraGridColumn1.ForceApplyResources = "Header"
        UltraGridColumn2.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn2.Header, "UltraGridColumn2.Header")
        UltraGridColumn2.Header.VisiblePosition = 1
        UltraGridColumn2.Width = 156
        UltraGridColumn2.ForceApplyResources = "Header"
        UltraGridColumn3.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance6, "Appearance6")
        Appearance6.ForceApplyResources = ""
        UltraGridColumn3.CellAppearance = Appearance6
        resources.ApplyResources(Appearance7, "Appearance7")
        Appearance7.ForceApplyResources = ""
        UltraGridColumn3.Header.Appearance = Appearance7
        resources.ApplyResources(UltraGridColumn3.Header, "UltraGridColumn3.Header")
        UltraGridColumn3.Header.VisiblePosition = 2
        UltraGridColumn3.Width = 78
        UltraGridColumn3.ForceApplyResources = "Header"
        UltraGridColumn4.Header.VisiblePosition = 3
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn1, UltraGridColumn2, UltraGridColumn3, UltraGridColumn4})
        UltraGridBand1.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        UltraGridBand1.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        UltraGridColumn5.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance8, "Appearance8")
        Appearance8.ForceApplyResources = ""
        UltraGridColumn5.CellAppearance = Appearance8
        resources.ApplyResources(Appearance9, "Appearance9")
        Appearance9.ForceApplyResources = ""
        UltraGridColumn5.Header.Appearance = Appearance9
        resources.ApplyResources(UltraGridColumn5.Header, "UltraGridColumn5.Header")
        UltraGridColumn5.Header.VisiblePosition = 0
        UltraGridColumn5.Width = 75
        UltraGridColumn5.ForceApplyResources = "Header"
        UltraGridColumn6.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance10, "Appearance10")
        Appearance10.ForceApplyResources = ""
        UltraGridColumn6.CellAppearance = Appearance10
        resources.ApplyResources(Appearance12, "Appearance12")
        Appearance12.ForceApplyResources = ""
        UltraGridColumn6.Header.Appearance = Appearance12
        resources.ApplyResources(UltraGridColumn6.Header, "UltraGridColumn6.Header")
        UltraGridColumn6.Header.VisiblePosition = 1
        UltraGridColumn6.Width = 78
        UltraGridColumn6.ForceApplyResources = "Header"
        UltraGridColumn7.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance13, "Appearance13")
        Appearance13.ForceApplyResources = ""
        UltraGridColumn7.CellAppearance = Appearance13
        resources.ApplyResources(Appearance41, "Appearance41")
        Appearance41.ForceApplyResources = ""
        UltraGridColumn7.Header.Appearance = Appearance41
        UltraGridColumn7.Header.VisiblePosition = 2
        UltraGridColumn7.Hidden = True
        UltraGridColumn8.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance42, "Appearance42")
        Appearance42.ForceApplyResources = ""
        UltraGridColumn8.CellAppearance = Appearance42
        resources.ApplyResources(Appearance43, "Appearance43")
        Appearance43.ForceApplyResources = ""
        UltraGridColumn8.Header.Appearance = Appearance43
        resources.ApplyResources(UltraGridColumn8.Header, "UltraGridColumn8.Header")
        UltraGridColumn8.Header.VisiblePosition = 3
        UltraGridColumn8.Width = 65
        UltraGridColumn8.ForceApplyResources = "Header"
        UltraGridColumn9.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn9.Header, "UltraGridColumn9.Header")
        UltraGridColumn9.Header.VisiblePosition = 4
        UltraGridColumn9.Width = 63
        UltraGridColumn9.ForceApplyResources = "Header"
        UltraGridBand2.Columns.AddRange(New Object() {UltraGridColumn5, UltraGridColumn6, UltraGridColumn7, UltraGridColumn8, UltraGridColumn9})
        UltraGridBand2.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        Me.grdOp.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Me.grdOp.DisplayLayout.BandsSerializer.Add(UltraGridBand2)
        Appearance14.BackColor = System.Drawing.Color.Transparent
        resources.ApplyResources(Appearance14.FontData, "Appearance14.FontData")
        resources.ApplyResources(Appearance14, "Appearance14")
        Appearance14.ForceApplyResources = "FontData|"
        Me.grdOp.DisplayLayout.Override.CardAreaAppearance = Appearance14
        Appearance15.BackColor = System.Drawing.Color.FromArgb(CType(CType(175, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(130, Byte), Integer))
        Appearance15.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer), CType(CType(68, Byte), Integer))
        Appearance15.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance15.FontData, "Appearance15.FontData")
        Appearance15.ForeColor = System.Drawing.Color.White
        Appearance15.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        resources.ApplyResources(Appearance15, "Appearance15")
        Appearance15.ForceApplyResources = "FontData|"
        Me.grdOp.DisplayLayout.Override.HeaderAppearance = Appearance15
        Appearance16.BackColor = System.Drawing.Color.FromArgb(CType(CType(175, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(130, Byte), Integer))
        Appearance16.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer), CType(CType(68, Byte), Integer))
        Appearance16.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance16.FontData, "Appearance16.FontData")
        resources.ApplyResources(Appearance16, "Appearance16")
        Appearance16.ForceApplyResources = "FontData|"
        Me.grdOp.DisplayLayout.Override.RowSelectorAppearance = Appearance16
        Appearance17.BackColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(148, Byte), Integer))
        Appearance17.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(149, Byte), Integer), CType(CType(21, Byte), Integer))
        Appearance17.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance17.FontData, "Appearance17.FontData")
        resources.ApplyResources(Appearance17, "Appearance17")
        Appearance17.ForceApplyResources = "FontData|"
        Me.grdOp.DisplayLayout.Override.SelectedRowAppearance = Appearance17
        resources.ApplyResources(Me.grdOp, "grdOp")
        Me.grdOp.Name = "grdOp"
        '
        'dsOp_Rooms
        '
        UltraDataColumn3.DataType = GetType(System.Guid)
        UltraDataBand1.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3, UltraDataColumn4, UltraDataColumn5})
        Me.dsOp_Rooms.Band.ChildBands.AddRange(New Object() {UltraDataBand1})
        UltraDataColumn6.DataType = GetType(Integer)
        UltraDataColumn8.DataType = GetType(Integer)
        Me.dsOp_Rooms.Band.Columns.AddRange(New Object() {UltraDataColumn6, UltraDataColumn7, UltraDataColumn8})
        '
        'UltraSplitter1
        '
        Me.UltraSplitter1.BackColor = System.Drawing.SystemColors.Control
        resources.ApplyResources(Me.UltraSplitter1, "UltraSplitter1")
        Me.UltraSplitter1.Name = "UltraSplitter1"
        Me.UltraSplitter1.RestoreExtent = 27
        '
        'UltraPanel3
        '
        '
        'UltraPanel3.ClientArea
        '
        Me.UltraPanel3.ClientArea.Controls.Add(Me.btnCheckOpAvailable)
        Me.UltraPanel3.ClientArea.Controls.Add(Me.cbxOpRoom)
        Me.UltraPanel3.ClientArea.Controls.Add(Me.UltraLabel11)
        Me.UltraPanel3.ClientArea.Controls.Add(Me.cbxEndTime)
        Me.UltraPanel3.ClientArea.Controls.Add(Me.UltraLabel5)
        Me.UltraPanel3.ClientArea.Controls.Add(Me.cbxStartTime)
        Me.UltraPanel3.ClientArea.Controls.Add(Me.UltraLabel4)
        Me.UltraPanel3.ClientArea.Controls.Add(Me.dtpDate)
        Me.UltraPanel3.ClientArea.Controls.Add(Me.UltraLabel3)
        resources.ApplyResources(Me.UltraPanel3, "UltraPanel3")
        Me.UltraPanel3.Name = "UltraPanel3"
        ScrollBarLook1.ViewStyle = Infragistics.Win.UltraWinScrollBar.ScrollBarViewStyle.Office2007
        Me.UltraPanel3.ScrollBarLook = ScrollBarLook1
        '
        'btnCheckOpAvailable
        '
        resources.ApplyResources(Me.btnCheckOpAvailable, "btnCheckOpAvailable")
        Me.btnCheckOpAvailable.Name = "btnCheckOpAvailable"
        resources.ApplyResources(UltraToolTipInfo1, "UltraToolTipInfo1")
        Me.UltraToolTipManager1.SetUltraToolTip(Me.btnCheckOpAvailable, UltraToolTipInfo1)
        '
        'cbxOpRoom
        '
        resources.ApplyResources(Appearance28, "Appearance28")
        resources.ApplyResources(Appearance28.FontData, "Appearance28.FontData")
        Appearance28.ForceApplyResources = "FontData|"
        Me.cbxOpRoom.Appearance = Appearance28
        resources.ApplyResources(Me.cbxOpRoom, "cbxOpRoom")
        Me.cbxOpRoom.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cbxOpRoom.Name = "cbxOpRoom"
        '
        'UltraLabel11
        '
        resources.ApplyResources(Appearance29, "Appearance29")
        resources.ApplyResources(Appearance29.FontData, "Appearance29.FontData")
        Appearance29.ForceApplyResources = "FontData|"
        Me.UltraLabel11.Appearance = Appearance29
        resources.ApplyResources(Me.UltraLabel11, "UltraLabel11")
        Me.UltraLabel11.Name = "UltraLabel11"
        '
        'cbxEndTime
        '
        resources.ApplyResources(Me.cbxEndTime, "cbxEndTime")
        Me.cbxEndTime.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cbxEndTime.Name = "cbxEndTime"
        '
        'UltraLabel5
        '
        resources.ApplyResources(Appearance30, "Appearance30")
        resources.ApplyResources(Appearance30.FontData, "Appearance30.FontData")
        Appearance30.ForceApplyResources = "FontData|"
        Me.UltraLabel5.Appearance = Appearance30
        resources.ApplyResources(Me.UltraLabel5, "UltraLabel5")
        Me.UltraLabel5.Name = "UltraLabel5"
        '
        'cbxStartTime
        '
        resources.ApplyResources(Me.cbxStartTime, "cbxStartTime")
        Me.cbxStartTime.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cbxStartTime.Name = "cbxStartTime"
        '
        'UltraLabel4
        '
        resources.ApplyResources(Appearance31, "Appearance31")
        resources.ApplyResources(Appearance31.FontData, "Appearance31.FontData")
        Appearance31.ForceApplyResources = "FontData|"
        Me.UltraLabel4.Appearance = Appearance31
        resources.ApplyResources(Me.UltraLabel4, "UltraLabel4")
        Me.UltraLabel4.Name = "UltraLabel4"
        '
        'dtpDate
        '
        resources.ApplyResources(Me.dtpDate, "dtpDate")
        Me.dtpDate.DisplayStyle = Infragistics.Win.EmbeddableElementDisplayStyle.Office2007
        Me.dtpDate.FormatProvider = New System.Globalization.CultureInfo("zh-TW")
        Me.dtpDate.FormatString = ""
        Me.dtpDate.Name = "dtpDate"
        '
        'UltraLabel3
        '
        resources.ApplyResources(Appearance32, "Appearance32")
        resources.ApplyResources(Appearance32.FontData, "Appearance32.FontData")
        Appearance32.ForceApplyResources = "FontData|"
        Me.UltraLabel3.Appearance = Appearance32
        resources.ApplyResources(Me.UltraLabel3, "UltraLabel3")
        Me.UltraLabel3.Name = "UltraLabel3"
        '
        'UltraPanel1
        '
        '
        'UltraPanel1.ClientArea
        '
        Me.UltraPanel1.ClientArea.Controls.Add(Me.pnlCustomer)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.pnlPractitioner)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.UltraPanel2)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.cbxDoctors)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.UltraLabel1)
        resources.ApplyResources(Me.UltraPanel1, "UltraPanel1")
        Me.UltraPanel1.Name = "UltraPanel1"
        '
        'pnlCustomer
        '
        Me.pnlCustomer.Controls.Add(Me.btnCustSelect)
        Me.pnlCustomer.Controls.Add(Me.lblCustName)
        Me.pnlCustomer.Controls.Add(Me.UltraLabel2)
        resources.ApplyResources(Me.pnlCustomer, "pnlCustomer")
        Me.pnlCustomer.Name = "pnlCustomer"
        '
        'btnCustSelect
        '
        Appearance89.Image = CType(resources.GetObject("Appearance89.Image"), Object)
        resources.ApplyResources(Appearance89.FontData, "Appearance89.FontData")
        resources.ApplyResources(Appearance89, "Appearance89")
        Appearance89.ForceApplyResources = "FontData|"
        Me.btnCustSelect.Appearance = Appearance89
        resources.ApplyResources(Me.btnCustSelect, "btnCustSelect")
        Me.btnCustSelect.Name = "btnCustSelect"
        resources.ApplyResources(UltraToolTipInfo2, "UltraToolTipInfo2")
        Me.UltraToolTipManager1.SetUltraToolTip(Me.btnCustSelect, UltraToolTipInfo2)
        '
        'lblCustName
        '
        resources.ApplyResources(Appearance33, "Appearance33")
        resources.ApplyResources(Appearance33.FontData, "Appearance33.FontData")
        Appearance33.ForceApplyResources = "FontData|"
        Me.lblCustName.Appearance = Appearance33
        resources.ApplyResources(Me.lblCustName, "lblCustName")
        Me.lblCustName.Name = "lblCustName"
        '
        'UltraLabel2
        '
        resources.ApplyResources(Appearance34, "Appearance34")
        resources.ApplyResources(Appearance34.FontData, "Appearance34.FontData")
        Appearance34.ForceApplyResources = "FontData|"
        Me.UltraLabel2.Appearance = Appearance34
        resources.ApplyResources(Me.UltraLabel2, "UltraLabel2")
        Me.UltraLabel2.Name = "UltraLabel2"
        '
        'pnlPractitioner
        '
        Me.pnlPractitioner.Controls.Add(Me.btnPractitionerId)
        Me.pnlPractitioner.Controls.Add(Me.txtPractitionerId)
        Me.pnlPractitioner.Controls.Add(Me.UltraLabel13)
        resources.ApplyResources(Me.pnlPractitioner, "pnlPractitioner")
        Me.pnlPractitioner.Name = "pnlPractitioner"
        '
        'btnPractitionerId
        '
        Appearance3.Image = CType(resources.GetObject("Appearance3.Image"), Object)
        resources.ApplyResources(Appearance3.FontData, "Appearance3.FontData")
        resources.ApplyResources(Appearance3, "Appearance3")
        Appearance3.ForceApplyResources = "FontData|"
        Me.btnPractitionerId.Appearance = Appearance3
        resources.ApplyResources(Me.btnPractitionerId, "btnPractitionerId")
        Me.btnPractitionerId.Name = "btnPractitionerId"
        '
        'txtPractitionerId
        '
        Appearance11.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(168, Byte), Integer))
        resources.ApplyResources(Appearance11.FontData, "Appearance11.FontData")
        resources.ApplyResources(Appearance11, "Appearance11")
        Appearance11.ForceApplyResources = "FontData|"
        Me.txtPractitionerId.Appearance = Appearance11
        resources.ApplyResources(Me.txtPractitionerId, "txtPractitionerId")
        Me.txtPractitionerId.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.txtPractitionerId.Name = "txtPractitionerId"
        Me.txtPractitionerId.ReadOnly = True
        Me.txtPractitionerId.TabStop = False
        '
        'UltraLabel13
        '
        Appearance4.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Appearance4.ForeColor = System.Drawing.Color.White
        resources.ApplyResources(Appearance4, "Appearance4")
        resources.ApplyResources(Appearance4.FontData, "Appearance4.FontData")
        Appearance4.ForceApplyResources = "FontData|"
        Me.UltraLabel13.Appearance = Appearance4
        resources.ApplyResources(Me.UltraLabel13, "UltraLabel13")
        Me.UltraLabel13.Name = "UltraLabel13"
        '
        'UltraPanel2
        '
        resources.ApplyResources(Me.UltraPanel2, "UltraPanel2")
        Me.UltraPanel2.Name = "UltraPanel2"
        '
        'cbxDoctors
        '
        resources.ApplyResources(Me.cbxDoctors, "cbxDoctors")
        Me.cbxDoctors.DisplayStyle = Infragistics.Win.EmbeddableElementDisplayStyle.Office2007
        Me.cbxDoctors.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cbxDoctors.Name = "cbxDoctors"
        '
        'UltraLabel1
        '
        resources.ApplyResources(Appearance35, "Appearance35")
        resources.ApplyResources(Appearance35.FontData, "Appearance35.FontData")
        Appearance35.ForceApplyResources = "FontData|"
        Me.UltraLabel1.Appearance = Appearance35
        resources.ApplyResources(Me.UltraLabel1, "UltraLabel1")
        Me.UltraLabel1.Name = "UltraLabel1"
        '
        'pnlOrder
        '
        '
        'pnlOrder.ClientArea
        '
        Me.pnlOrder.ClientArea.Controls.Add(Me.txtFullName)
        Me.pnlOrder.ClientArea.Controls.Add(Me.UltraLabel8)
        Me.pnlOrder.ClientArea.Controls.Add(Me.btnOrderItem)
        Me.pnlOrder.ClientArea.Controls.Add(Me.txtHeal_Detail_No)
        Me.pnlOrder.ClientArea.Controls.Add(Me.UltraLabel9)
        Me.pnlOrder.ClientArea.Controls.Add(Me.txtOrderNo)
        Me.pnlOrder.ClientArea.Controls.Add(Me.UltraLabel6)
        resources.ApplyResources(Me.pnlOrder, "pnlOrder")
        Me.pnlOrder.Name = "pnlOrder"
        '
        'txtFullName
        '
        resources.ApplyResources(Me.txtFullName, "txtFullName")
        Me.txtFullName.Name = "txtFullName"
        Me.txtFullName.ReadOnly = True
        '
        'UltraLabel8
        '
        resources.ApplyResources(Appearance36, "Appearance36")
        resources.ApplyResources(Appearance36.FontData, "Appearance36.FontData")
        Appearance36.ForceApplyResources = "FontData|"
        Me.UltraLabel8.Appearance = Appearance36
        resources.ApplyResources(Me.UltraLabel8, "UltraLabel8")
        Me.UltraLabel8.Name = "UltraLabel8"
        '
        'btnOrderItem
        '
        resources.ApplyResources(Me.btnOrderItem, "btnOrderItem")
        Me.btnOrderItem.Name = "btnOrderItem"
        '
        'txtHeal_Detail_No
        '
        resources.ApplyResources(Me.txtHeal_Detail_No, "txtHeal_Detail_No")
        Me.txtHeal_Detail_No.Name = "txtHeal_Detail_No"
        Me.txtHeal_Detail_No.ReadOnly = True
        '
        'UltraLabel9
        '
        resources.ApplyResources(Appearance37, "Appearance37")
        resources.ApplyResources(Appearance37.FontData, "Appearance37.FontData")
        Appearance37.ForceApplyResources = "FontData|"
        Me.UltraLabel9.Appearance = Appearance37
        resources.ApplyResources(Me.UltraLabel9, "UltraLabel9")
        Me.UltraLabel9.Name = "UltraLabel9"
        '
        'txtOrderNo
        '
        resources.ApplyResources(Me.txtOrderNo, "txtOrderNo")
        Me.txtOrderNo.Name = "txtOrderNo"
        Me.txtOrderNo.ReadOnly = True
        '
        'UltraLabel6
        '
        resources.ApplyResources(Appearance38, "Appearance38")
        resources.ApplyResources(Appearance38.FontData, "Appearance38.FontData")
        Appearance38.ForceApplyResources = "FontData|"
        Me.UltraLabel6.Appearance = Appearance38
        resources.ApplyResources(Me.UltraLabel6, "UltraLabel6")
        Me.UltraLabel6.Name = "UltraLabel6"
        '
        'UltraPanel5
        '
        '
        'UltraPanel5.ClientArea
        '
        Me.UltraPanel5.ClientArea.Controls.Add(Me.pnlScheduledItemName)
        Me.UltraPanel5.ClientArea.Controls.Add(Me.pnlNewCustType)
        Me.UltraPanel5.ClientArea.Controls.Add(Me.cbxEventName)
        Me.UltraPanel5.ClientArea.Controls.Add(Me.UltraLabel12)
        resources.ApplyResources(Me.UltraPanel5, "UltraPanel5")
        Me.UltraPanel5.Name = "UltraPanel5"
        '
        'pnlScheduledItemName
        '
        Me.pnlScheduledItemName.Controls.Add(Me.txtEventDescr)
        Me.pnlScheduledItemName.Controls.Add(Me.lblConsultDescr)
        resources.ApplyResources(Me.pnlScheduledItemName, "pnlScheduledItemName")
        Me.pnlScheduledItemName.Name = "pnlScheduledItemName"
        '
        'txtEventDescr
        '
        resources.ApplyResources(Me.txtEventDescr, "txtEventDescr")
        Me.txtEventDescr.Name = "txtEventDescr"
        '
        'lblConsultDescr
        '
        resources.ApplyResources(Appearance39, "Appearance39")
        resources.ApplyResources(Appearance39.FontData, "Appearance39.FontData")
        Appearance39.ForceApplyResources = "FontData|"
        Me.lblConsultDescr.Appearance = Appearance39
        resources.ApplyResources(Me.lblConsultDescr, "lblConsultDescr")
        Me.lblConsultDescr.Name = "lblConsultDescr"
        '
        'pnlNewCustType
        '
        Me.pnlNewCustType.Controls.Add(Me.pnlOnlineEditorName)
        Me.pnlNewCustType.Controls.Add(Me.lblNewCustType)
        Me.pnlNewCustType.Controls.Add(Me.UltraLabel14)
        resources.ApplyResources(Me.pnlNewCustType, "pnlNewCustType")
        Me.pnlNewCustType.Name = "pnlNewCustType"
        '
        'pnlOnlineEditorName
        '
        Me.pnlOnlineEditorName.Controls.Add(Me.lblOnlineEditorName)
        Me.pnlOnlineEditorName.Controls.Add(Me.UltraLabel16)
        resources.ApplyResources(Me.pnlOnlineEditorName, "pnlOnlineEditorName")
        Me.pnlOnlineEditorName.Name = "pnlOnlineEditorName"
        '
        'lblOnlineEditorName
        '
        resources.ApplyResources(Appearance40.FontData, "Appearance40.FontData")
        resources.ApplyResources(Appearance40, "Appearance40")
        Appearance40.ForceApplyResources = "FontData|"
        Me.lblOnlineEditorName.Appearance = Appearance40
        resources.ApplyResources(Me.lblOnlineEditorName, "lblOnlineEditorName")
        Me.lblOnlineEditorName.Name = "lblOnlineEditorName"
        '
        'UltraLabel16
        '
        resources.ApplyResources(Appearance44, "Appearance44")
        resources.ApplyResources(Appearance44.FontData, "Appearance44.FontData")
        Appearance44.ForceApplyResources = "FontData|"
        Me.UltraLabel16.Appearance = Appearance44
        resources.ApplyResources(Me.UltraLabel16, "UltraLabel16")
        Me.UltraLabel16.Name = "UltraLabel16"
        '
        'lblNewCustType
        '
        resources.ApplyResources(Appearance46.FontData, "Appearance46.FontData")
        resources.ApplyResources(Appearance46, "Appearance46")
        Appearance46.ForceApplyResources = "FontData|"
        Me.lblNewCustType.Appearance = Appearance46
        resources.ApplyResources(Me.lblNewCustType, "lblNewCustType")
        Me.lblNewCustType.Name = "lblNewCustType"
        '
        'UltraLabel14
        '
        resources.ApplyResources(Appearance47, "Appearance47")
        resources.ApplyResources(Appearance47.FontData, "Appearance47.FontData")
        Appearance47.ForceApplyResources = "FontData|"
        Me.UltraLabel14.Appearance = Appearance47
        resources.ApplyResources(Me.UltraLabel14, "UltraLabel14")
        Me.UltraLabel14.Name = "UltraLabel14"
        '
        'cbxEventName
        '
        resources.ApplyResources(Me.cbxEventName, "cbxEventName")
        Me.cbxEventName.DisplayStyle = Infragistics.Win.EmbeddableElementDisplayStyle.Office2007
        Me.cbxEventName.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cbxEventName.Name = "cbxEventName"
        Me.cbxEventName.ReadOnly = True
        Me.cbxEventName.TabStop = False
        '
        'UltraLabel12
        '
        resources.ApplyResources(Appearance45, "Appearance45")
        resources.ApplyResources(Appearance45.FontData, "Appearance45.FontData")
        Appearance45.ForceApplyResources = "FontData|"
        Me.UltraLabel12.Appearance = Appearance45
        resources.ApplyResources(Me.UltraLabel12, "UltraLabel12")
        Me.UltraLabel12.Name = "UltraLabel12"
        '
        'UltraToolTipManager1
        '
        Me.UltraToolTipManager1.ContainingControl = Me
        '
        'bwInitLoad
        '
        '
        'bwLoadOpRoom
        '
        '
        '_FrmAppointmentEditor_Toolbars_Dock_Area_Top
        '
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Top.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._FrmAppointmentEditor_Toolbars_Dock_Area_Top, "_FrmAppointmentEditor_Toolbars_Dock_Area_Top")
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Top.Name = "_FrmAppointmentEditor_Toolbars_Dock_Area_Top"
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'UltraToolbarsManager1
        '
        Me.UltraToolbarsManager1.DesignerFlags = 1
        Me.UltraToolbarsManager1.DockWithinContainer = Me
        Me.UltraToolbarsManager1.DockWithinContainerBaseType = GetType(System.Windows.Forms.Form)
        Me.UltraToolbarsManager1.MenuAnimationStyle = Infragistics.Win.UltraWinToolbars.MenuAnimationStyle.Random
        Me.UltraToolbarsManager1.ShowFullMenusDelay = 500
        Me.UltraToolbarsManager1.Style = Infragistics.Win.UltraWinToolbars.ToolbarStyle.Office2007
        UltraToolbar1.DockedColumn = 0
        UltraToolbar1.DockedRow = 0
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1, ButtonTool2, ButtonTool3})
        resources.ApplyResources(UltraToolbar1, "UltraToolbar1")
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
        resources.ApplyResources(Appearance19.FontData, "Appearance19.FontData")
        resources.ApplyResources(Appearance19, "Appearance19")
        Appearance19.ForceApplyResources = "FontData|"
        ButtonTool4.SharedPropsInternal.AppearancesLarge.AppearanceOnToolbar = Appearance19
        resources.ApplyResources(Appearance20.FontData, "Appearance20.FontData")
        Appearance20.Image = CType(resources.GetObject("Appearance20.Image"), Object)
        resources.ApplyResources(Appearance20, "Appearance20")
        Appearance20.ForceApplyResources = "FontData|"
        ButtonTool4.SharedPropsInternal.AppearancesSmall.Appearance = Appearance20
        resources.ApplyResources(Appearance21.FontData, "Appearance21.FontData")
        resources.ApplyResources(Appearance21, "Appearance21")
        Appearance21.ForceApplyResources = "FontData|"
        ButtonTool4.SharedPropsInternal.AppearancesSmall.AppearanceOnToolbar = Appearance21
        resources.ApplyResources(ButtonTool4.SharedPropsInternal, "ButtonTool4.SharedPropsInternal")
        ButtonTool4.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool4.ForceApplyResources = "SharedPropsInternal"
        resources.ApplyResources(Appearance22.FontData, "Appearance22.FontData")
        resources.ApplyResources(Appearance22, "Appearance22")
        Appearance22.ForceApplyResources = "FontData|"
        ButtonTool5.SharedPropsInternal.AppearancesLarge.AppearanceOnToolbar = Appearance22
        resources.ApplyResources(Appearance23.FontData, "Appearance23.FontData")
        Appearance23.Image = CType(resources.GetObject("Appearance23.Image"), Object)
        resources.ApplyResources(Appearance23, "Appearance23")
        Appearance23.ForceApplyResources = "FontData|"
        ButtonTool5.SharedPropsInternal.AppearancesSmall.Appearance = Appearance23
        resources.ApplyResources(Appearance24.FontData, "Appearance24.FontData")
        resources.ApplyResources(Appearance24, "Appearance24")
        Appearance24.ForceApplyResources = "FontData|"
        ButtonTool5.SharedPropsInternal.AppearancesSmall.AppearanceOnToolbar = Appearance24
        resources.ApplyResources(ButtonTool5.SharedPropsInternal, "ButtonTool5.SharedPropsInternal")
        ButtonTool5.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool5.ForceApplyResources = "SharedPropsInternal"
        resources.ApplyResources(Appearance25.FontData, "Appearance25.FontData")
        resources.ApplyResources(Appearance25, "Appearance25")
        Appearance25.ForceApplyResources = "FontData|"
        ButtonTool6.SharedPropsInternal.AppearancesLarge.AppearanceOnToolbar = Appearance25
        resources.ApplyResources(Appearance26.FontData, "Appearance26.FontData")
        Appearance26.Image = CType(resources.GetObject("Appearance26.Image"), Object)
        resources.ApplyResources(Appearance26, "Appearance26")
        Appearance26.ForceApplyResources = "FontData|"
        ButtonTool6.SharedPropsInternal.AppearancesSmall.Appearance = Appearance26
        resources.ApplyResources(Appearance27.FontData, "Appearance27.FontData")
        resources.ApplyResources(Appearance27, "Appearance27")
        Appearance27.ForceApplyResources = "FontData|"
        ButtonTool6.SharedPropsInternal.AppearancesSmall.AppearanceOnToolbar = Appearance27
        resources.ApplyResources(ButtonTool6.SharedPropsInternal, "ButtonTool6.SharedPropsInternal")
        ButtonTool6.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool6.ForceApplyResources = "SharedPropsInternal"
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool4, ButtonTool5, ButtonTool6})
        '
        '_FrmAppointmentEditor_Toolbars_Dock_Area_Bottom
        '
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._FrmAppointmentEditor_Toolbars_Dock_Area_Bottom, "_FrmAppointmentEditor_Toolbars_Dock_Area_Bottom")
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Bottom.Name = "_FrmAppointmentEditor_Toolbars_Dock_Area_Bottom"
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_FrmAppointmentEditor_Toolbars_Dock_Area_Left
        '
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Left.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._FrmAppointmentEditor_Toolbars_Dock_Area_Left, "_FrmAppointmentEditor_Toolbars_Dock_Area_Left")
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Left.Name = "_FrmAppointmentEditor_Toolbars_Dock_Area_Left"
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_FrmAppointmentEditor_Toolbars_Dock_Area_Right
        '
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Right.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._FrmAppointmentEditor_Toolbars_Dock_Area_Right, "_FrmAppointmentEditor_Toolbars_Dock_Area_Right")
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Right.Name = "_FrmAppointmentEditor_Toolbars_Dock_Area_Right"
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'FrmAppointmentEditor
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.FrmAppointmentEditor_Fill_Panel)
        Me.Controls.Add(Me._FrmAppointmentEditor_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._FrmAppointmentEditor_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._FrmAppointmentEditor_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me._FrmAppointmentEditor_Toolbars_Dock_Area_Top)
        Me.Name = "FrmAppointmentEditor"
        Me.ShowIcon = False
        Me.FrmAppointmentEditor_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.FrmAppointmentEditor_Fill_Panel.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.Panel3.ResumeLayout(False)
        CType(Me.txtDescription, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        CType(Me.grdOp, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsOp_Rooms, System.ComponentModel.ISupportInitialize).EndInit()
        Me.UltraPanel3.ClientArea.ResumeLayout(False)
        Me.UltraPanel3.ClientArea.PerformLayout()
        Me.UltraPanel3.ResumeLayout(False)
        CType(Me.cbxOpRoom, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cbxEndTime, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cbxStartTime, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtpDate, System.ComponentModel.ISupportInitialize).EndInit()
        Me.UltraPanel1.ClientArea.ResumeLayout(False)
        Me.UltraPanel1.ResumeLayout(False)
        Me.pnlCustomer.ResumeLayout(False)
        Me.pnlPractitioner.ResumeLayout(False)
        CType(Me.txtPractitionerId, System.ComponentModel.ISupportInitialize).EndInit()
        Me.UltraPanel2.ResumeLayout(False)
        CType(Me.cbxDoctors, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlOrder.ClientArea.ResumeLayout(False)
        Me.pnlOrder.ClientArea.PerformLayout()
        Me.pnlOrder.ResumeLayout(False)
        CType(Me.txtFullName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtHeal_Detail_No, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtOrderNo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.UltraPanel5.ClientArea.ResumeLayout(False)
        Me.UltraPanel5.ResumeLayout(False)
        Me.pnlScheduledItemName.ResumeLayout(False)
        CType(Me.txtEventDescr, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlNewCustType.ResumeLayout(False)
        Me.pnlOnlineEditorName.ResumeLayout(False)
        CType(Me.cbxEventName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents FrmAppointmentEditor_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents UltraPanel1 As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents cbxDoctors As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraPanel2 As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents lblCustName As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraPanel3 As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents UltraLabel3 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents dtpDate As Infragistics.Win.UltraWinEditors.UltraDateTimeEditor
    Friend WithEvents UltraLabel4 As Infragistics.Win.Misc.UltraLabel
    'Friend WithEvents cbxStartTime As Clinic.TimeComboBox
    '    Friend WithEvents cbxEndTime As Clinic.TimeComboBox
    Friend WithEvents UltraLabel5 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents pnlOrder As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents UltraLabel6 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtOrderNo As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraSplitter1 As Infragistics.Win.Misc.UltraSplitter
    Friend WithEvents UltraLabel7 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents cbxEndTime As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents cbxStartTime As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel9 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtHeal_Detail_No As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel8 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtFullName As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents txtDescription As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraPanel5 As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents UltraLabel12 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents cbxEventName As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents btnOrderItem As Infragistics.Win.Misc.UltraButton
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents grdOp As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents dsOp_Rooms As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents cbxOpRoom As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel11 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents btnCheckOpAvailable As Infragistics.Win.Misc.UltraButton
    Friend WithEvents UltraToolTipManager1 As Infragistics.Win.UltraWinToolTip.UltraToolTipManager
    Friend WithEvents btnCustSelect As Infragistics.Win.Misc.UltraButton
    Friend WithEvents bwInitLoad As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwLoadOpRoom As System.ComponentModel.BackgroundWorker
    Friend WithEvents _FrmAppointmentEditor_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents _FrmAppointmentEditor_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _FrmAppointmentEditor_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _FrmAppointmentEditor_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents pnlCustomer As Panel
    Friend WithEvents pnlPractitioner As Panel
    Friend WithEvents btnPractitionerId As Infragistics.Win.Misc.UltraButton
    Friend WithEvents txtPractitionerId As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel13 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents pnlNewCustType As Panel
    Friend WithEvents lblNewCustType As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel14 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents pnlScheduledItemName As Panel
    Friend WithEvents txtEventDescr As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents lblConsultDescr As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents pnlOnlineEditorName As Panel
    Friend WithEvents lblOnlineEditorName As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel16 As Infragistics.Win.Misc.UltraLabel
End Class
