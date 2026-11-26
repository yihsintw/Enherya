<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmTherapyMicroNew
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmTherapyMicroNew))
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("UltraToolbar1")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuSave")
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuClose")
        Dim ButtonTool5 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuProdOrder")
        Dim Appearance155 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool3 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuSave")
        Dim Appearance156 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool4 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuClose")
        Dim Appearance157 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool6 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuProdOrder")
        Dim Appearance158 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance30 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
        Dim UltraGridColumn1 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pkey")
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn2 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("micro_pkey")
        Dim UltraGridColumn3 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("heal_detail_no")
        Dim UltraGridColumn4 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("comment")
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn5 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("doctor")
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn6 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("operator")
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn7 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_id")
        Dim UltraGridColumn8 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_date")
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn9 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("doctor_name")
        Dim Appearance18 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance19 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn10 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("operator_name")
        Dim Appearance20 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance21 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn11 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("inject_date")
        Dim UltraGridColumn12 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("inject_loc")
        Dim UltraGridColumn13 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("total_vol")
        Dim Appearance24 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance25 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn14 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("after_vol")
        Dim Appearance26 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance27 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn15 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_name")
        Dim UltraGridColumn16 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("unit")
        Dim Appearance28 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance29 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn17 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_complete")
        Dim Appearance31 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance32 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn18 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("inject_count")
        Dim Appearance33 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance34 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn19 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("log_count")
        Dim Appearance35 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance36 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn20 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("btnComplete", 0)
        Dim Appearance37 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance38 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance48 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance49 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance50 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance51 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance52 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance53 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance54 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance55 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance56 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance57 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance60 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("micro_pkey")
        Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("heal_detail_no")
        Dim UltraDataColumn4 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("comment")
        Dim UltraDataColumn5 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("doctor")
        Dim UltraDataColumn6 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("operator")
        Dim UltraDataColumn7 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_id")
        Dim UltraDataColumn8 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_date")
        Dim UltraDataColumn9 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("doctor_name")
        Dim UltraDataColumn10 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("operator_name")
        Dim UltraDataColumn11 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("inject_date")
        Dim UltraDataColumn12 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("inject_loc")
        Dim UltraDataColumn13 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("total_vol")
        Dim UltraDataColumn14 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("after_vol")
        Dim UltraDataColumn15 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_name")
        Dim UltraDataColumn16 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("unit")
        Dim UltraDataColumn17 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_complete")
        Dim UltraDataColumn18 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("inject_count")
        Dim UltraDataColumn19 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("log_count")
        Dim Appearance61 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance62 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance75 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance76 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance77 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance78 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance79 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance80 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance81 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance82 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance83 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance84 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance22 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance86 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance87 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance23 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance85 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance88 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance89 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ValueListItem1 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem2 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim Appearance92 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance93 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance94 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance95 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance96 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance97 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance98 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance99 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance100 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance101 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance102 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance103 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance104 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance105 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance106 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance154 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me._frmTherapyLaser_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me._frmTherapyLaser_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmTherapyLaser_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmTherapyLaser_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.frmTherapyNiddle_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        Me.frmTherapyNursing_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        Me.grdResult = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.UltraCalcManager1 = New Infragistics.Win.UltraWinCalcManager.UltraCalcManager(Me.components)
        Me.UltraDataSource1 = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.AddSplitter = New Infragistics.Win.Misc.UltraSplitter()
        Me.pnlDetail = New System.Windows.Forms.Panel()
        Me.tpnlDetail = New System.Windows.Forms.TableLayoutPanel()
        Me.lblDate = New Infragistics.Win.Misc.UltraLabel()
        Me.dtpInjectDate = New Infragistics.Win.UltraWinEditors.UltraDateTimeEditor()
        Me.UltraLabel12 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtInjectLocation = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel6 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel10 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtCommentAdd = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel16 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel15 = New Infragistics.Win.Misc.UltraLabel()
        Me.cbxOperator = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel14 = New Infragistics.Win.Misc.UltraLabel()
        Me.cbxDoctor = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel11 = New Infragistics.Win.Misc.UltraLabel()
        Me.cbxUnit = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.txt_tot_vol = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.txt_aft_vol = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel13 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtInjectCount = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.Panel15 = New System.Windows.Forms.Panel()
        Me.btnCancel = New Infragistics.Win.Misc.UltraButton()
        Me.btnUpdate = New Infragistics.Win.Misc.UltraButton()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.btnPhoto = New Clinic13.ucButtonCustImages()
        Me.pnlClosing = New System.Windows.Forms.Panel()
        Me.UltraLabel8 = New Infragistics.Win.Misc.UltraLabel()
        Me.cboIsClosed = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel9 = New Infragistics.Win.Misc.UltraLabel()
        Me.lblClosedDate = New Infragistics.Win.Misc.UltraLabel()
        Me.lblCloseEmpTitle = New Infragistics.Win.Misc.UltraLabel()
        Me.lblClosedEmpName = New Infragistics.Win.Misc.UltraLabel()
        Me.btnCommentAfterOperate = New Infragistics.Win.Misc.UltraButton()
        Me.btnRemove = New Infragistics.Win.Misc.UltraButton()
        Me.btnAdd = New Infragistics.Win.Misc.UltraButton()
        Me.Panel6 = New System.Windows.Forms.Panel()
        Me.txtComment = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.lblCustName = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel5 = New Infragistics.Win.Misc.UltraLabel()
        Me.lblClasses = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel7 = New Infragistics.Win.Misc.UltraLabel()
        Me.lblDetailFullName = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.lblOrderNum = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.UltraLabel4 = New Infragistics.Win.Misc.UltraLabel()
        Me.bwLoadHeader = New System.ComponentModel.BackgroundWorker()
        Me.bwLoadItem = New System.ComponentModel.BackgroundWorker()
        Me.bwLoadComment = New System.ComponentModel.BackgroundWorker()
        Me.bwUpdateItem = New System.ComponentModel.BackgroundWorker()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.frmTherapyNiddle_Fill_Panel.ClientArea.SuspendLayout()
        Me.frmTherapyNiddle_Fill_Panel.SuspendLayout()
        Me.frmTherapyNursing_Fill_Panel.ClientArea.SuspendLayout()
        Me.frmTherapyNursing_Fill_Panel.SuspendLayout()
        CType(Me.grdResult, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraCalcManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraDataSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlDetail.SuspendLayout()
        Me.tpnlDetail.SuspendLayout()
        CType(Me.dtpInjectDate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtInjectLocation, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCommentAdd, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cbxOperator, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cbxDoctor, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cbxUnit, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txt_tot_vol, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txt_aft_vol, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtInjectCount, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel15.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.pnlClosing.SuspendLayout()
        CType(Me.cboIsClosed, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel6.SuspendLayout()
        CType(Me.txtComment, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        Me.Panel4.SuspendLayout()
        Me.SuspendLayout()
        '
        '_frmTherapyLaser_Toolbars_Dock_Area_Top
        '
        Me._frmTherapyLaser_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmTherapyLaser_Toolbars_Dock_Area_Top.BackColor = System.Drawing.Color.Azure
        Me._frmTherapyLaser_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._frmTherapyLaser_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmTherapyLaser_Toolbars_Dock_Area_Top, "_frmTherapyLaser_Toolbars_Dock_Area_Top")
        Me._frmTherapyLaser_Toolbars_Dock_Area_Top.Name = "_frmTherapyLaser_Toolbars_Dock_Area_Top"
        Me._frmTherapyLaser_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'UltraToolbarsManager1
        '
        Me.UltraToolbarsManager1.DesignerFlags = 1
        Me.UltraToolbarsManager1.DockWithinContainer = Me
        Me.UltraToolbarsManager1.DockWithinContainerBaseType = GetType(System.Windows.Forms.Form)
        Me.UltraToolbarsManager1.ShowFullMenusDelay = 500
        UltraToolbar1.DockedColumn = 0
        UltraToolbar1.DockedRow = 0
        UltraToolbar1.IsMainMenuBar = True
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1, ButtonTool2, ButtonTool5})
        Appearance155.BackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(225, Byte), Integer))
        resources.ApplyResources(Appearance155.FontData, "Appearance155.FontData")
        resources.ApplyResources(Appearance155, "Appearance155")
        Appearance155.ForceApplyResources = "FontData|"
        UltraToolbar1.Settings.Appearance = Appearance155
        resources.ApplyResources(UltraToolbar1, "UltraToolbar1")
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
        Appearance156.Image = CType(resources.GetObject("Appearance156.Image"), Object)
        resources.ApplyResources(Appearance156.FontData, "Appearance156.FontData")
        resources.ApplyResources(Appearance156, "Appearance156")
        Appearance156.ForceApplyResources = "FontData|"
        ButtonTool3.SharedPropsInternal.AppearancesSmall.Appearance = Appearance156
        resources.ApplyResources(ButtonTool3.SharedPropsInternal, "ButtonTool3.SharedPropsInternal")
        ButtonTool3.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool3.ForceApplyResources = "SharedPropsInternal"
        Appearance157.Image = CType(resources.GetObject("Appearance157.Image"), Object)
        resources.ApplyResources(Appearance157.FontData, "Appearance157.FontData")
        resources.ApplyResources(Appearance157, "Appearance157")
        Appearance157.ForceApplyResources = "FontData|"
        ButtonTool4.SharedPropsInternal.AppearancesSmall.Appearance = Appearance157
        resources.ApplyResources(ButtonTool4.SharedPropsInternal, "ButtonTool4.SharedPropsInternal")
        ButtonTool4.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool4.ForceApplyResources = "SharedPropsInternal"
        Appearance158.Image = Global.Clinic13.My.Resources.Resources.TaskDialog
        resources.ApplyResources(Appearance158.FontData, "Appearance158.FontData")
        resources.ApplyResources(Appearance158, "Appearance158")
        Appearance158.ForceApplyResources = "FontData|"
        ButtonTool6.SharedPropsInternal.AppearancesSmall.Appearance = Appearance158
        resources.ApplyResources(ButtonTool6.SharedPropsInternal, "ButtonTool6.SharedPropsInternal")
        ButtonTool6.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool6.ForceApplyResources = "SharedPropsInternal"
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool3, ButtonTool4, ButtonTool6})
        '
        '_frmTherapyLaser_Toolbars_Dock_Area_Bottom
        '
        Me._frmTherapyLaser_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmTherapyLaser_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.Color.Azure
        Me._frmTherapyLaser_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._frmTherapyLaser_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmTherapyLaser_Toolbars_Dock_Area_Bottom, "_frmTherapyLaser_Toolbars_Dock_Area_Bottom")
        Me._frmTherapyLaser_Toolbars_Dock_Area_Bottom.Name = "_frmTherapyLaser_Toolbars_Dock_Area_Bottom"
        Me._frmTherapyLaser_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmTherapyLaser_Toolbars_Dock_Area_Left
        '
        Me._frmTherapyLaser_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmTherapyLaser_Toolbars_Dock_Area_Left.BackColor = System.Drawing.Color.Azure
        Me._frmTherapyLaser_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._frmTherapyLaser_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmTherapyLaser_Toolbars_Dock_Area_Left, "_frmTherapyLaser_Toolbars_Dock_Area_Left")
        Me._frmTherapyLaser_Toolbars_Dock_Area_Left.Name = "_frmTherapyLaser_Toolbars_Dock_Area_Left"
        Me._frmTherapyLaser_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmTherapyLaser_Toolbars_Dock_Area_Right
        '
        Me._frmTherapyLaser_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmTherapyLaser_Toolbars_Dock_Area_Right.BackColor = System.Drawing.Color.Azure
        Me._frmTherapyLaser_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._frmTherapyLaser_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmTherapyLaser_Toolbars_Dock_Area_Right, "_frmTherapyLaser_Toolbars_Dock_Area_Right")
        Me._frmTherapyLaser_Toolbars_Dock_Area_Right.Name = "_frmTherapyLaser_Toolbars_Dock_Area_Right"
        Me._frmTherapyLaser_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'frmTherapyNiddle_Fill_Panel
        '
        '
        'frmTherapyNiddle_Fill_Panel.ClientArea
        '
        Me.frmTherapyNiddle_Fill_Panel.ClientArea.Controls.Add(Me.frmTherapyNursing_Fill_Panel)
        Me.frmTherapyNiddle_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        resources.ApplyResources(Me.frmTherapyNiddle_Fill_Panel, "frmTherapyNiddle_Fill_Panel")
        Me.frmTherapyNiddle_Fill_Panel.Name = "frmTherapyNiddle_Fill_Panel"
        '
        'frmTherapyNursing_Fill_Panel
        '
        '
        'frmTherapyNursing_Fill_Panel.ClientArea
        '
        Me.frmTherapyNursing_Fill_Panel.ClientArea.Controls.Add(Me.grdResult)
        Me.frmTherapyNursing_Fill_Panel.ClientArea.Controls.Add(Me.AddSplitter)
        Me.frmTherapyNursing_Fill_Panel.ClientArea.Controls.Add(Me.pnlDetail)
        Me.frmTherapyNursing_Fill_Panel.ClientArea.Controls.Add(Me.Panel3)
        Me.frmTherapyNursing_Fill_Panel.ClientArea.Controls.Add(Me.Panel6)
        Me.frmTherapyNursing_Fill_Panel.ClientArea.Controls.Add(Me.Panel1)
        Me.frmTherapyNursing_Fill_Panel.ClientArea.Controls.Add(Me.Panel2)
        Me.frmTherapyNursing_Fill_Panel.ClientArea.Controls.Add(Me.Panel4)
        Me.frmTherapyNursing_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        resources.ApplyResources(Me.frmTherapyNursing_Fill_Panel, "frmTherapyNursing_Fill_Panel")
        Me.frmTherapyNursing_Fill_Panel.Name = "frmTherapyNursing_Fill_Panel"
        '
        'grdResult
        '
        Me.grdResult.CalcManager = Me.UltraCalcManager1
        Me.grdResult.DataSource = Me.UltraDataSource1
        Appearance30.BackColor = System.Drawing.Color.Silver
        Appearance30.BorderColor = System.Drawing.SystemColors.InactiveCaption
        resources.ApplyResources(Appearance30.FontData, "Appearance30.FontData")
        resources.ApplyResources(Appearance30, "Appearance30")
        Appearance30.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Appearance = Appearance30
        UltraGridColumn1.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance11.BackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
        resources.ApplyResources(Appearance11.FontData, "Appearance11.FontData")
        resources.ApplyResources(Appearance11, "Appearance11")
        Appearance11.ForceApplyResources = "FontData|"
        UltraGridColumn1.Header.Appearance = Appearance11
        UltraGridColumn1.Header.VisiblePosition = 0
        UltraGridColumn1.Hidden = True
        UltraGridColumn2.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn2.Header.VisiblePosition = 1
        UltraGridColumn2.Hidden = True
        UltraGridColumn3.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn3.Header.VisiblePosition = 2
        UltraGridColumn3.Hidden = True
        UltraGridColumn4.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance12.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        resources.ApplyResources(Appearance12.FontData, "Appearance12.FontData")
        resources.ApplyResources(Appearance12, "Appearance12")
        Appearance12.ForceApplyResources = "FontData|"
        UltraGridColumn4.Header.Appearance = Appearance12
        resources.ApplyResources(UltraGridColumn4.Header, "UltraGridColumn4.Header")
        UltraGridColumn4.Header.VisiblePosition = 15
        UltraGridColumn4.Width = 253
        UltraGridColumn4.ForceApplyResources = "Header"
        UltraGridColumn5.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance13, "Appearance13")
        resources.ApplyResources(Appearance13.FontData, "Appearance13.FontData")
        Appearance13.ForceApplyResources = "FontData|"
        UltraGridColumn5.CellAppearance = Appearance13
        Appearance14.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        resources.ApplyResources(Appearance14, "Appearance14")
        resources.ApplyResources(Appearance14.FontData, "Appearance14.FontData")
        Appearance14.ForceApplyResources = "FontData|"
        UltraGridColumn5.Header.Appearance = Appearance14
        resources.ApplyResources(UltraGridColumn5.Header, "UltraGridColumn5.Header")
        UltraGridColumn5.Header.VisiblePosition = 9
        UltraGridColumn5.Hidden = True
        UltraGridColumn5.Width = 85
        UltraGridColumn5.ForceApplyResources = "Header"
        UltraGridColumn6.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance15, "Appearance15")
        resources.ApplyResources(Appearance15.FontData, "Appearance15.FontData")
        Appearance15.ForceApplyResources = "FontData|"
        UltraGridColumn6.CellAppearance = Appearance15
        Appearance16.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        resources.ApplyResources(Appearance16, "Appearance16")
        resources.ApplyResources(Appearance16.FontData, "Appearance16.FontData")
        Appearance16.ForceApplyResources = "FontData|"
        UltraGridColumn6.Header.Appearance = Appearance16
        resources.ApplyResources(UltraGridColumn6.Header, "UltraGridColumn6.Header")
        UltraGridColumn6.Header.VisiblePosition = 8
        UltraGridColumn6.Hidden = True
        UltraGridColumn6.Width = 81
        UltraGridColumn6.ForceApplyResources = "Header"
        UltraGridColumn7.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn7.Header.VisiblePosition = 10
        UltraGridColumn7.Hidden = True
        UltraGridColumn8.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance17.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        resources.ApplyResources(Appearance17.FontData, "Appearance17.FontData")
        resources.ApplyResources(Appearance17, "Appearance17")
        Appearance17.ForceApplyResources = "FontData|"
        UltraGridColumn8.Header.Appearance = Appearance17
        resources.ApplyResources(UltraGridColumn8.Header, "UltraGridColumn8.Header")
        UltraGridColumn8.Header.VisiblePosition = 3
        UltraGridColumn8.Hidden = True
        resources.ApplyResources(UltraGridColumn8, "UltraGridColumn8")
        UltraGridColumn8.Width = 98
        UltraGridColumn8.ForceApplyResources = "Header|"
        UltraGridColumn9.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance18, "Appearance18")
        resources.ApplyResources(Appearance18.FontData, "Appearance18.FontData")
        Appearance18.ForceApplyResources = "FontData|"
        UltraGridColumn9.CellAppearance = Appearance18
        resources.ApplyResources(Appearance19, "Appearance19")
        resources.ApplyResources(Appearance19.FontData, "Appearance19.FontData")
        Appearance19.ForceApplyResources = "FontData|"
        UltraGridColumn9.Header.Appearance = Appearance19
        resources.ApplyResources(UltraGridColumn9.Header, "UltraGridColumn9.Header")
        UltraGridColumn9.Header.VisiblePosition = 13
        UltraGridColumn9.Width = 76
        UltraGridColumn9.ForceApplyResources = "Header"
        UltraGridColumn10.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance20, "Appearance20")
        resources.ApplyResources(Appearance20.FontData, "Appearance20.FontData")
        Appearance20.ForceApplyResources = "FontData|"
        UltraGridColumn10.CellAppearance = Appearance20
        resources.ApplyResources(Appearance21, "Appearance21")
        resources.ApplyResources(Appearance21.FontData, "Appearance21.FontData")
        Appearance21.ForceApplyResources = "FontData|"
        UltraGridColumn10.Header.Appearance = Appearance21
        resources.ApplyResources(UltraGridColumn10.Header, "UltraGridColumn10.Header")
        UltraGridColumn10.Header.VisiblePosition = 14
        UltraGridColumn10.Width = 77
        UltraGridColumn10.ForceApplyResources = "Header"
        UltraGridColumn11.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn11.Header, "UltraGridColumn11.Header")
        UltraGridColumn11.Header.VisiblePosition = 4
        UltraGridColumn11.Width = 133
        UltraGridColumn11.ForceApplyResources = "Header"
        UltraGridColumn12.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn12.Header, "UltraGridColumn12.Header")
        UltraGridColumn12.Header.VisiblePosition = 5
        UltraGridColumn12.Width = 230
        UltraGridColumn12.ForceApplyResources = "Header"
        UltraGridColumn13.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance24, "Appearance24")
        resources.ApplyResources(Appearance24.FontData, "Appearance24.FontData")
        Appearance24.ForceApplyResources = "FontData|"
        UltraGridColumn13.CellAppearance = Appearance24
        resources.ApplyResources(UltraGridColumn13, "UltraGridColumn13")
        resources.ApplyResources(Appearance25, "Appearance25")
        resources.ApplyResources(Appearance25.FontData, "Appearance25.FontData")
        Appearance25.ForceApplyResources = "FontData|"
        UltraGridColumn13.Header.Appearance = Appearance25
        resources.ApplyResources(UltraGridColumn13.Header, "UltraGridColumn13.Header")
        UltraGridColumn13.Header.VisiblePosition = 6
        UltraGridColumn13.Width = 71
        UltraGridColumn13.ForceApplyResources = "|Header"
        UltraGridColumn14.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance26, "Appearance26")
        resources.ApplyResources(Appearance26.FontData, "Appearance26.FontData")
        Appearance26.ForceApplyResources = "FontData|"
        UltraGridColumn14.CellAppearance = Appearance26
        resources.ApplyResources(UltraGridColumn14, "UltraGridColumn14")
        Appearance27.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        resources.ApplyResources(Appearance27, "Appearance27")
        resources.ApplyResources(Appearance27.FontData, "Appearance27.FontData")
        Appearance27.ForceApplyResources = "FontData|"
        UltraGridColumn14.Header.Appearance = Appearance27
        resources.ApplyResources(UltraGridColumn14.Header, "UltraGridColumn14.Header")
        UltraGridColumn14.Header.VisiblePosition = 7
        UltraGridColumn14.Width = 61
        UltraGridColumn14.ForceApplyResources = "|Header"
        UltraGridColumn15.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn15.Header, "UltraGridColumn15.Header")
        UltraGridColumn15.Header.VisiblePosition = 16
        UltraGridColumn15.Width = 79
        UltraGridColumn15.ForceApplyResources = "Header"
        UltraGridColumn16.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance28, "Appearance28")
        resources.ApplyResources(Appearance28.FontData, "Appearance28.FontData")
        Appearance28.ForceApplyResources = "FontData|"
        UltraGridColumn16.CellAppearance = Appearance28
        resources.ApplyResources(Appearance29, "Appearance29")
        resources.ApplyResources(Appearance29.FontData, "Appearance29.FontData")
        Appearance29.ForceApplyResources = "FontData|"
        UltraGridColumn16.Header.Appearance = Appearance29
        resources.ApplyResources(UltraGridColumn16.Header, "UltraGridColumn16.Header")
        UltraGridColumn16.Header.VisiblePosition = 11
        UltraGridColumn16.Width = 56
        UltraGridColumn16.ForceApplyResources = "Header"
        UltraGridColumn17.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance31, "Appearance31")
        resources.ApplyResources(Appearance31.FontData, "Appearance31.FontData")
        Appearance31.ForceApplyResources = "FontData|"
        UltraGridColumn17.CellAppearance = Appearance31
        resources.ApplyResources(Appearance32, "Appearance32")
        resources.ApplyResources(Appearance32.FontData, "Appearance32.FontData")
        Appearance32.ForceApplyResources = "FontData|"
        UltraGridColumn17.Header.Appearance = Appearance32
        resources.ApplyResources(UltraGridColumn17.Header, "UltraGridColumn17.Header")
        UltraGridColumn17.Header.VisiblePosition = 18
        UltraGridColumn17.ForceApplyResources = "Header"
        UltraGridColumn18.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance33, "Appearance33")
        resources.ApplyResources(Appearance33.FontData, "Appearance33.FontData")
        Appearance33.ForceApplyResources = "FontData|"
        UltraGridColumn18.CellAppearance = Appearance33
        resources.ApplyResources(Appearance34, "Appearance34")
        resources.ApplyResources(Appearance34.FontData, "Appearance34.FontData")
        Appearance34.ForceApplyResources = "FontData|"
        UltraGridColumn18.Header.Appearance = Appearance34
        resources.ApplyResources(UltraGridColumn18.Header, "UltraGridColumn18.Header")
        UltraGridColumn18.Header.VisiblePosition = 12
        UltraGridColumn18.Width = 103
        UltraGridColumn18.ForceApplyResources = "Header"
        UltraGridColumn19.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        UltraGridColumn19.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance35.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
        resources.ApplyResources(Appearance35, "Appearance35")
        resources.ApplyResources(Appearance35.FontData, "Appearance35.FontData")
        Appearance35.ForceApplyResources = "FontData|"
        UltraGridColumn19.CellButtonAppearance = Appearance35
        resources.ApplyResources(Appearance36, "Appearance36")
        resources.ApplyResources(Appearance36.FontData, "Appearance36.FontData")
        Appearance36.ForceApplyResources = "FontData|"
        UltraGridColumn19.Header.Appearance = Appearance36
        resources.ApplyResources(UltraGridColumn19.Header, "UltraGridColumn19.Header")
        UltraGridColumn19.Header.VisiblePosition = 17
        UltraGridColumn19.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.Button
        UltraGridColumn19.Width = 140
        UltraGridColumn19.ForceApplyResources = "Header"
        UltraGridColumn20.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        resources.ApplyResources(Appearance37, "Appearance37")
        resources.ApplyResources(Appearance37.FontData, "Appearance37.FontData")
        Appearance37.ForceApplyResources = "FontData|"
        UltraGridColumn20.CellButtonAppearance = Appearance37
        UltraGridColumn20.Formula = "if([is_complete],""取消"",""完成"")"
        resources.ApplyResources(Appearance38, "Appearance38")
        resources.ApplyResources(Appearance38.FontData, "Appearance38.FontData")
        Appearance38.ForceApplyResources = "FontData|"
        UltraGridColumn20.Header.Appearance = Appearance38
        resources.ApplyResources(UltraGridColumn20.Header, "UltraGridColumn20.Header")
        UltraGridColumn20.Header.VisiblePosition = 19
        UltraGridColumn20.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.Button
        UltraGridColumn20.Width = 91
        UltraGridColumn20.ForceApplyResources = "Header"
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn1, UltraGridColumn2, UltraGridColumn3, UltraGridColumn4, UltraGridColumn5, UltraGridColumn6, UltraGridColumn7, UltraGridColumn8, UltraGridColumn9, UltraGridColumn10, UltraGridColumn11, UltraGridColumn12, UltraGridColumn13, UltraGridColumn14, UltraGridColumn15, UltraGridColumn16, UltraGridColumn17, UltraGridColumn18, UltraGridColumn19, UltraGridColumn20})
        UltraGridBand1.Override.AllowDelete = Infragistics.Win.DefaultableBoolean.[False]
        UltraGridBand1.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        UltraGridBand1.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Me.grdResult.DisplayLayout.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Me.grdResult.DisplayLayout.CaptionVisible = Infragistics.Win.DefaultableBoolean.[False]
        Appearance48.BackColor = System.Drawing.SystemColors.ActiveBorder
        Appearance48.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance48.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance48.BorderColor = System.Drawing.SystemColors.Window
        resources.ApplyResources(Appearance48.FontData, "Appearance48.FontData")
        resources.ApplyResources(Appearance48, "Appearance48")
        Appearance48.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.GroupByBox.Appearance = Appearance48
        Appearance49.ForeColor = System.Drawing.SystemColors.GrayText
        resources.ApplyResources(Appearance49.FontData, "Appearance49.FontData")
        resources.ApplyResources(Appearance49, "Appearance49")
        Appearance49.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.GroupByBox.BandLabelAppearance = Appearance49
        Me.grdResult.DisplayLayout.GroupByBox.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Appearance50.BackColor = System.Drawing.SystemColors.ControlLightLight
        Appearance50.BackColor2 = System.Drawing.SystemColors.Control
        Appearance50.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance50.ForeColor = System.Drawing.SystemColors.GrayText
        resources.ApplyResources(Appearance50.FontData, "Appearance50.FontData")
        resources.ApplyResources(Appearance50, "Appearance50")
        Appearance50.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.GroupByBox.PromptAppearance = Appearance50
        Appearance51.BackColor = System.Drawing.SystemColors.Window
        Appearance51.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Appearance51.FontData, "Appearance51.FontData")
        resources.ApplyResources(Appearance51, "Appearance51")
        Appearance51.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.ActiveCellAppearance = Appearance51
        Appearance52.BackColor = System.Drawing.SystemColors.Highlight
        Appearance52.ForeColor = System.Drawing.SystemColors.HighlightText
        resources.ApplyResources(Appearance52.FontData, "Appearance52.FontData")
        resources.ApplyResources(Appearance52, "Appearance52")
        Appearance52.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.ActiveRowAppearance = Appearance52
        Me.grdResult.DisplayLayout.Override.BorderStyleCell = Infragistics.Win.UIElementBorderStyle.Dotted
        Me.grdResult.DisplayLayout.Override.BorderStyleRow = Infragistics.Win.UIElementBorderStyle.Dotted
        Appearance53.BackColor = System.Drawing.SystemColors.Window
        resources.ApplyResources(Appearance53.FontData, "Appearance53.FontData")
        resources.ApplyResources(Appearance53, "Appearance53")
        Appearance53.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.CardAreaAppearance = Appearance53
        Appearance54.BorderColor = System.Drawing.Color.Silver
        Appearance54.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter
        resources.ApplyResources(Appearance54.FontData, "Appearance54.FontData")
        resources.ApplyResources(Appearance54, "Appearance54")
        Appearance54.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.CellAppearance = Appearance54
        Me.grdResult.DisplayLayout.Override.CellPadding = 0
        Appearance55.BackColor = System.Drawing.SystemColors.Control
        Appearance55.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance55.BackGradientAlignment = Infragistics.Win.GradientAlignment.Element
        Appearance55.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance55.BorderColor = System.Drawing.SystemColors.Window
        resources.ApplyResources(Appearance55.FontData, "Appearance55.FontData")
        resources.ApplyResources(Appearance55, "Appearance55")
        Appearance55.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.GroupByRowAppearance = Appearance55
        resources.ApplyResources(Appearance56, "Appearance56")
        resources.ApplyResources(Appearance56.FontData, "Appearance56.FontData")
        Appearance56.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.HeaderAppearance = Appearance56
        Me.grdResult.DisplayLayout.Override.HeaderStyle = Infragistics.Win.HeaderStyle.WindowsXPCommand
        Appearance57.BackColor = System.Drawing.SystemColors.Window
        Appearance57.BorderColor = System.Drawing.Color.Silver
        resources.ApplyResources(Appearance57.FontData, "Appearance57.FontData")
        resources.ApplyResources(Appearance57, "Appearance57")
        Appearance57.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.RowAppearance = Appearance57
        Appearance60.BackColor = System.Drawing.SystemColors.ControlLight
        resources.ApplyResources(Appearance60.FontData, "Appearance60.FontData")
        resources.ApplyResources(Appearance60, "Appearance60")
        Appearance60.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.TemplateAddRowAppearance = Appearance60
        resources.ApplyResources(Me.grdResult, "grdResult")
        Me.grdResult.Name = "grdResult"
        '
        'UltraCalcManager1
        '
        Me.UltraCalcManager1.ContainingControl = Me
        '
        'UltraDataSource1
        '
        UltraDataColumn1.DataType = GetType(System.Guid)
        UltraDataColumn2.DataType = GetType(System.Guid)
        UltraDataColumn8.DataType = GetType(Date)
        UltraDataColumn11.DataType = GetType(Date)
        UltraDataColumn13.DataType = GetType(Double)
        UltraDataColumn14.DataType = GetType(Double)
        UltraDataColumn17.DataType = GetType(Boolean)
        UltraDataColumn18.DataType = GetType(Integer)
        UltraDataColumn19.DataType = GetType(Integer)
        Me.UltraDataSource1.Band.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3, UltraDataColumn4, UltraDataColumn5, UltraDataColumn6, UltraDataColumn7, UltraDataColumn8, UltraDataColumn9, UltraDataColumn10, UltraDataColumn11, UltraDataColumn12, UltraDataColumn13, UltraDataColumn14, UltraDataColumn15, UltraDataColumn16, UltraDataColumn17, UltraDataColumn18, UltraDataColumn19})
        '
        'AddSplitter
        '
        Me.AddSplitter.BackColor = System.Drawing.Color.Azure
        resources.ApplyResources(Me.AddSplitter, "AddSplitter")
        Me.AddSplitter.Name = "AddSplitter"
        Me.AddSplitter.RestoreExtent = 32
        '
        'pnlDetail
        '
        Me.pnlDetail.Controls.Add(Me.tpnlDetail)
        Me.pnlDetail.Controls.Add(Me.Panel15)
        resources.ApplyResources(Me.pnlDetail, "pnlDetail")
        Me.pnlDetail.Name = "pnlDetail"
        '
        'tpnlDetail
        '
        resources.ApplyResources(Me.tpnlDetail, "tpnlDetail")
        Me.tpnlDetail.Controls.Add(Me.lblDate, 0, 0)
        Me.tpnlDetail.Controls.Add(Me.dtpInjectDate, 0, 1)
        Me.tpnlDetail.Controls.Add(Me.UltraLabel12, 1, 0)
        Me.tpnlDetail.Controls.Add(Me.txtInjectLocation, 1, 1)
        Me.tpnlDetail.Controls.Add(Me.UltraLabel6, 2, 0)
        Me.tpnlDetail.Controls.Add(Me.UltraLabel10, 3, 0)
        Me.tpnlDetail.Controls.Add(Me.txtCommentAdd, 8, 1)
        Me.tpnlDetail.Controls.Add(Me.UltraLabel16, 8, 0)
        Me.tpnlDetail.Controls.Add(Me.UltraLabel15, 7, 0)
        Me.tpnlDetail.Controls.Add(Me.cbxOperator, 7, 1)
        Me.tpnlDetail.Controls.Add(Me.UltraLabel14, 6, 0)
        Me.tpnlDetail.Controls.Add(Me.cbxDoctor, 6, 1)
        Me.tpnlDetail.Controls.Add(Me.UltraLabel11, 4, 0)
        Me.tpnlDetail.Controls.Add(Me.cbxUnit, 4, 1)
        Me.tpnlDetail.Controls.Add(Me.txt_tot_vol, 2, 1)
        Me.tpnlDetail.Controls.Add(Me.txt_aft_vol, 3, 1)
        Me.tpnlDetail.Controls.Add(Me.UltraLabel13, 5, 0)
        Me.tpnlDetail.Controls.Add(Me.txtInjectCount, 5, 1)
        Me.tpnlDetail.Name = "tpnlDetail"
        '
        'lblDate
        '
        Appearance61.BackColor = System.Drawing.Color.Silver
        resources.ApplyResources(Appearance61, "Appearance61")
        resources.ApplyResources(Appearance61.FontData, "Appearance61.FontData")
        Appearance61.ForceApplyResources = "FontData|"
        Me.lblDate.Appearance = Appearance61
        resources.ApplyResources(Me.lblDate, "lblDate")
        Me.lblDate.Name = "lblDate"
        '
        'dtpInjectDate
        '
        Appearance62.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
        resources.ApplyResources(Appearance62.FontData, "Appearance62.FontData")
        resources.ApplyResources(Appearance62, "Appearance62")
        Appearance62.ForceApplyResources = "FontData|"
        Me.dtpInjectDate.Appearance = Appearance62
        Me.dtpInjectDate.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.dtpInjectDate.DateTime = New Date(1753, 1, 1, 0, 0, 0, 0)
        resources.ApplyResources(Me.dtpInjectDate, "dtpInjectDate")
        Me.dtpInjectDate.MaskInput = "{LOC}yyyy/mm/dd"
        Me.dtpInjectDate.Name = "dtpInjectDate"
        Me.dtpInjectDate.TabStop = False
        Me.dtpInjectDate.Value = Nothing
        '
        'UltraLabel12
        '
        Appearance75.BackColor = System.Drawing.Color.Silver
        resources.ApplyResources(Appearance75, "Appearance75")
        resources.ApplyResources(Appearance75.FontData, "Appearance75.FontData")
        Appearance75.ForceApplyResources = "FontData|"
        Me.UltraLabel12.Appearance = Appearance75
        resources.ApplyResources(Me.UltraLabel12, "UltraLabel12")
        Me.UltraLabel12.Name = "UltraLabel12"
        '
        'txtInjectLocation
        '
        Appearance76.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
        resources.ApplyResources(Appearance76.FontData, "Appearance76.FontData")
        resources.ApplyResources(Appearance76, "Appearance76")
        Appearance76.ForceApplyResources = "FontData|"
        Me.txtInjectLocation.Appearance = Appearance76
        resources.ApplyResources(Me.txtInjectLocation, "txtInjectLocation")
        Me.txtInjectLocation.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.txtInjectLocation.CausesValidation = False
        Me.txtInjectLocation.DisplayStyle = Infragistics.Win.EmbeddableElementDisplayStyle.Office2007
        Me.txtInjectLocation.Name = "txtInjectLocation"
        Me.txtInjectLocation.Scrollbars = System.Windows.Forms.ScrollBars.Vertical
        '
        'UltraLabel6
        '
        Appearance77.BackColor = System.Drawing.Color.Silver
        resources.ApplyResources(Appearance77, "Appearance77")
        resources.ApplyResources(Appearance77.FontData, "Appearance77.FontData")
        Appearance77.ForceApplyResources = "FontData|"
        Me.UltraLabel6.Appearance = Appearance77
        resources.ApplyResources(Me.UltraLabel6, "UltraLabel6")
        Me.UltraLabel6.Name = "UltraLabel6"
        '
        'UltraLabel10
        '
        Appearance78.BackColor = System.Drawing.Color.Silver
        resources.ApplyResources(Appearance78, "Appearance78")
        resources.ApplyResources(Appearance78.FontData, "Appearance78.FontData")
        Appearance78.ForceApplyResources = "FontData|"
        Me.UltraLabel10.Appearance = Appearance78
        resources.ApplyResources(Me.UltraLabel10, "UltraLabel10")
        Me.UltraLabel10.Name = "UltraLabel10"
        '
        'txtCommentAdd
        '
        Appearance79.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
        resources.ApplyResources(Appearance79.FontData, "Appearance79.FontData")
        resources.ApplyResources(Appearance79, "Appearance79")
        Appearance79.ForceApplyResources = "FontData|"
        Me.txtCommentAdd.Appearance = Appearance79
        resources.ApplyResources(Me.txtCommentAdd, "txtCommentAdd")
        Me.txtCommentAdd.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.txtCommentAdd.CausesValidation = False
        Me.txtCommentAdd.DisplayStyle = Infragistics.Win.EmbeddableElementDisplayStyle.Office2007
        Me.txtCommentAdd.Name = "txtCommentAdd"
        Me.txtCommentAdd.Scrollbars = System.Windows.Forms.ScrollBars.Vertical
        '
        'UltraLabel16
        '
        Appearance80.BackColor = System.Drawing.Color.Silver
        resources.ApplyResources(Appearance80, "Appearance80")
        resources.ApplyResources(Appearance80.FontData, "Appearance80.FontData")
        Appearance80.ForceApplyResources = "FontData|"
        Me.UltraLabel16.Appearance = Appearance80
        resources.ApplyResources(Me.UltraLabel16, "UltraLabel16")
        Me.UltraLabel16.Name = "UltraLabel16"
        '
        'UltraLabel15
        '
        Appearance81.BackColor = System.Drawing.Color.Silver
        resources.ApplyResources(Appearance81, "Appearance81")
        resources.ApplyResources(Appearance81.FontData, "Appearance81.FontData")
        Appearance81.ForceApplyResources = "FontData|"
        Me.UltraLabel15.Appearance = Appearance81
        resources.ApplyResources(Me.UltraLabel15, "UltraLabel15")
        Me.UltraLabel15.Name = "UltraLabel15"
        '
        'cbxOperator
        '
        Appearance82.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
        resources.ApplyResources(Appearance82.FontData, "Appearance82.FontData")
        resources.ApplyResources(Appearance82, "Appearance82")
        Appearance82.ForceApplyResources = "FontData|"
        Me.cbxOperator.Appearance = Appearance82
        resources.ApplyResources(Me.cbxOperator, "cbxOperator")
        Me.cbxOperator.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.cbxOperator.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cbxOperator.Name = "cbxOperator"
        '
        'UltraLabel14
        '
        Appearance83.BackColor = System.Drawing.Color.Silver
        resources.ApplyResources(Appearance83, "Appearance83")
        resources.ApplyResources(Appearance83.FontData, "Appearance83.FontData")
        Appearance83.ForceApplyResources = "FontData|"
        Me.UltraLabel14.Appearance = Appearance83
        resources.ApplyResources(Me.UltraLabel14, "UltraLabel14")
        Me.UltraLabel14.Name = "UltraLabel14"
        '
        'cbxDoctor
        '
        Appearance84.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
        resources.ApplyResources(Appearance84.FontData, "Appearance84.FontData")
        resources.ApplyResources(Appearance84, "Appearance84")
        Appearance84.ForceApplyResources = "FontData|"
        Me.cbxDoctor.Appearance = Appearance84
        resources.ApplyResources(Me.cbxDoctor, "cbxDoctor")
        Me.cbxDoctor.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.cbxDoctor.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cbxDoctor.Name = "cbxDoctor"
        '
        'UltraLabel11
        '
        Appearance22.BackColor = System.Drawing.Color.Silver
        resources.ApplyResources(Appearance22, "Appearance22")
        resources.ApplyResources(Appearance22.FontData, "Appearance22.FontData")
        Appearance22.ForceApplyResources = "FontData|"
        Me.UltraLabel11.Appearance = Appearance22
        resources.ApplyResources(Me.UltraLabel11, "UltraLabel11")
        Me.UltraLabel11.Name = "UltraLabel11"
        '
        'cbxUnit
        '
        Appearance86.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
        resources.ApplyResources(Appearance86.FontData, "Appearance86.FontData")
        resources.ApplyResources(Appearance86, "Appearance86")
        Appearance86.ForceApplyResources = "FontData|"
        Me.cbxUnit.Appearance = Appearance86
        resources.ApplyResources(Me.cbxUnit, "cbxUnit")
        Me.cbxUnit.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.cbxUnit.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cbxUnit.Name = "cbxUnit"
        '
        'txt_tot_vol
        '
        Appearance87.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
        resources.ApplyResources(Appearance87, "Appearance87")
        resources.ApplyResources(Appearance87.FontData, "Appearance87.FontData")
        Appearance87.ForceApplyResources = "FontData|"
        Me.txt_tot_vol.Appearance = Appearance87
        resources.ApplyResources(Me.txt_tot_vol, "txt_tot_vol")
        Me.txt_tot_vol.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.txt_tot_vol.Name = "txt_tot_vol"
        '
        'txt_aft_vol
        '
        Appearance23.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
        resources.ApplyResources(Appearance23, "Appearance23")
        resources.ApplyResources(Appearance23.FontData, "Appearance23.FontData")
        Appearance23.ForceApplyResources = "FontData|"
        Me.txt_aft_vol.Appearance = Appearance23
        resources.ApplyResources(Me.txt_aft_vol, "txt_aft_vol")
        Me.txt_aft_vol.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.txt_aft_vol.Name = "txt_aft_vol"
        '
        'UltraLabel13
        '
        Appearance85.BackColor = System.Drawing.Color.Silver
        resources.ApplyResources(Appearance85, "Appearance85")
        resources.ApplyResources(Appearance85.FontData, "Appearance85.FontData")
        Appearance85.ForceApplyResources = "FontData|"
        Me.UltraLabel13.Appearance = Appearance85
        resources.ApplyResources(Me.UltraLabel13, "UltraLabel13")
        Me.UltraLabel13.Name = "UltraLabel13"
        '
        'txtInjectCount
        '
        Appearance88.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
        resources.ApplyResources(Appearance88, "Appearance88")
        resources.ApplyResources(Appearance88.FontData, "Appearance88.FontData")
        Appearance88.ForceApplyResources = "FontData|"
        Me.txtInjectCount.Appearance = Appearance88
        resources.ApplyResources(Me.txtInjectCount, "txtInjectCount")
        Me.txtInjectCount.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.txtInjectCount.Name = "txtInjectCount"
        '
        'Panel15
        '
        Me.Panel15.Controls.Add(Me.btnCancel)
        Me.Panel15.Controls.Add(Me.btnUpdate)
        resources.ApplyResources(Me.Panel15, "Panel15")
        Me.Panel15.Name = "Panel15"
        '
        'btnCancel
        '
        resources.ApplyResources(Me.btnCancel, "btnCancel")
        Me.btnCancel.Name = "btnCancel"
        '
        'btnUpdate
        '
        resources.ApplyResources(Me.btnUpdate, "btnUpdate")
        Me.btnUpdate.Name = "btnUpdate"
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.btnPhoto)
        Me.Panel3.Controls.Add(Me.pnlClosing)
        Me.Panel3.Controls.Add(Me.btnCommentAfterOperate)
        Me.Panel3.Controls.Add(Me.btnRemove)
        Me.Panel3.Controls.Add(Me.btnAdd)
        resources.ApplyResources(Me.Panel3, "Panel3")
        Me.Panel3.Name = "Panel3"
        '
        'btnPhoto
        '
        Me.btnPhoto.custObj = Nothing
        Me.btnPhoto.detailObj = Nothing
        resources.ApplyResources(Me.btnPhoto, "btnPhoto")
        Me.btnPhoto.Name = "btnPhoto"
        Me.btnPhoto.ordHeader = Nothing
        '
        'pnlClosing
        '
        Me.pnlClosing.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
        Me.pnlClosing.Controls.Add(Me.UltraLabel8)
        Me.pnlClosing.Controls.Add(Me.cboIsClosed)
        Me.pnlClosing.Controls.Add(Me.UltraLabel9)
        Me.pnlClosing.Controls.Add(Me.lblClosedDate)
        Me.pnlClosing.Controls.Add(Me.lblCloseEmpTitle)
        Me.pnlClosing.Controls.Add(Me.lblClosedEmpName)
        resources.ApplyResources(Me.pnlClosing, "pnlClosing")
        Me.pnlClosing.Name = "pnlClosing"
        '
        'UltraLabel8
        '
        resources.ApplyResources(Appearance89, "Appearance89")
        resources.ApplyResources(Appearance89.FontData, "Appearance89.FontData")
        Appearance89.ForceApplyResources = "FontData|"
        Me.UltraLabel8.Appearance = Appearance89
        resources.ApplyResources(Me.UltraLabel8, "UltraLabel8")
        Me.UltraLabel8.Name = "UltraLabel8"
        '
        'cboIsClosed
        '
        resources.ApplyResources(Me.cboIsClosed, "cboIsClosed")
        Me.cboIsClosed.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        ValueListItem1.DataValue = True
        resources.ApplyResources(ValueListItem1, "ValueListItem1")
        ValueListItem1.ForceApplyResources = ""
        ValueListItem2.DataValue = False
        resources.ApplyResources(ValueListItem2, "ValueListItem2")
        ValueListItem2.ForceApplyResources = ""
        Me.cboIsClosed.Items.AddRange(New Infragistics.Win.ValueListItem() {ValueListItem1, ValueListItem2})
        Me.cboIsClosed.Name = "cboIsClosed"
        '
        'UltraLabel9
        '
        resources.ApplyResources(Appearance92, "Appearance92")
        resources.ApplyResources(Appearance92.FontData, "Appearance92.FontData")
        Appearance92.ForceApplyResources = "FontData|"
        Me.UltraLabel9.Appearance = Appearance92
        resources.ApplyResources(Me.UltraLabel9, "UltraLabel9")
        Me.UltraLabel9.Name = "UltraLabel9"
        '
        'lblClosedDate
        '
        resources.ApplyResources(Appearance93, "Appearance93")
        resources.ApplyResources(Appearance93.FontData, "Appearance93.FontData")
        Appearance93.ForceApplyResources = "FontData|"
        Me.lblClosedDate.Appearance = Appearance93
        resources.ApplyResources(Me.lblClosedDate, "lblClosedDate")
        Me.lblClosedDate.Name = "lblClosedDate"
        '
        'lblCloseEmpTitle
        '
        resources.ApplyResources(Appearance94, "Appearance94")
        resources.ApplyResources(Appearance94.FontData, "Appearance94.FontData")
        Appearance94.ForceApplyResources = "FontData|"
        Me.lblCloseEmpTitle.Appearance = Appearance94
        resources.ApplyResources(Me.lblCloseEmpTitle, "lblCloseEmpTitle")
        Me.lblCloseEmpTitle.Name = "lblCloseEmpTitle"
        '
        'lblClosedEmpName
        '
        resources.ApplyResources(Appearance95, "Appearance95")
        resources.ApplyResources(Appearance95.FontData, "Appearance95.FontData")
        Appearance95.ForceApplyResources = "FontData|"
        Me.lblClosedEmpName.Appearance = Appearance95
        resources.ApplyResources(Me.lblClosedEmpName, "lblClosedEmpName")
        Me.lblClosedEmpName.Name = "lblClosedEmpName"
        '
        'btnCommentAfterOperate
        '
        Appearance96.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Appearance96.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Appearance96.Image = Global.Clinic13.My.Resources.Resources.Accountant_Edit
        resources.ApplyResources(Appearance96, "Appearance96")
        resources.ApplyResources(Appearance96.FontData, "Appearance96.FontData")
        Appearance96.ForceApplyResources = "FontData|"
        Me.btnCommentAfterOperate.Appearance = Appearance96
        Me.btnCommentAfterOperate.ButtonStyle = Infragistics.Win.UIElementButtonStyle.Popup
        resources.ApplyResources(Me.btnCommentAfterOperate, "btnCommentAfterOperate")
        Me.btnCommentAfterOperate.Name = "btnCommentAfterOperate"
        '
        'btnRemove
        '
        resources.ApplyResources(Me.btnRemove, "btnRemove")
        Me.btnRemove.Name = "btnRemove"
        '
        'btnAdd
        '
        resources.ApplyResources(Me.btnAdd, "btnAdd")
        Me.btnAdd.Name = "btnAdd"
        '
        'Panel6
        '
        Me.Panel6.Controls.Add(Me.txtComment)
        Me.Panel6.Controls.Add(Me.UltraLabel1)
        resources.ApplyResources(Me.Panel6, "Panel6")
        Me.Panel6.Name = "Panel6"
        '
        'txtComment
        '
        Appearance97.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
        resources.ApplyResources(Appearance97.FontData, "Appearance97.FontData")
        resources.ApplyResources(Appearance97, "Appearance97")
        Appearance97.ForceApplyResources = "FontData|"
        Me.txtComment.Appearance = Appearance97
        resources.ApplyResources(Me.txtComment, "txtComment")
        Me.txtComment.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.txtComment.CausesValidation = False
        Me.txtComment.Name = "txtComment"
        Me.txtComment.Scrollbars = System.Windows.Forms.ScrollBars.Vertical
        '
        'UltraLabel1
        '
        resources.ApplyResources(Appearance98, "Appearance98")
        resources.ApplyResources(Appearance98.FontData, "Appearance98.FontData")
        Appearance98.ForceApplyResources = "FontData|"
        Me.UltraLabel1.Appearance = Appearance98
        resources.ApplyResources(Me.UltraLabel1, "UltraLabel1")
        Me.UltraLabel1.Name = "UltraLabel1"
        '
        'Panel1
        '
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Name = "Panel1"
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.lblCustName)
        Me.Panel2.Controls.Add(Me.UltraLabel5)
        Me.Panel2.Controls.Add(Me.lblClasses)
        Me.Panel2.Controls.Add(Me.UltraLabel7)
        Me.Panel2.Controls.Add(Me.lblDetailFullName)
        Me.Panel2.Controls.Add(Me.UltraLabel2)
        Me.Panel2.Controls.Add(Me.lblOrderNum)
        Me.Panel2.Controls.Add(Me.UltraLabel3)
        resources.ApplyResources(Me.Panel2, "Panel2")
        Me.Panel2.Name = "Panel2"
        '
        'lblCustName
        '
        resources.ApplyResources(Appearance99, "Appearance99")
        resources.ApplyResources(Appearance99.FontData, "Appearance99.FontData")
        Appearance99.ForceApplyResources = "FontData|"
        Me.lblCustName.Appearance = Appearance99
        resources.ApplyResources(Me.lblCustName, "lblCustName")
        Me.lblCustName.Name = "lblCustName"
        '
        'UltraLabel5
        '
        resources.ApplyResources(Appearance100, "Appearance100")
        resources.ApplyResources(Appearance100.FontData, "Appearance100.FontData")
        Appearance100.ForceApplyResources = "FontData|"
        Me.UltraLabel5.Appearance = Appearance100
        resources.ApplyResources(Me.UltraLabel5, "UltraLabel5")
        Me.UltraLabel5.Name = "UltraLabel5"
        '
        'lblClasses
        '
        resources.ApplyResources(Appearance101, "Appearance101")
        resources.ApplyResources(Appearance101.FontData, "Appearance101.FontData")
        Appearance101.ForceApplyResources = "FontData|"
        Me.lblClasses.Appearance = Appearance101
        resources.ApplyResources(Me.lblClasses, "lblClasses")
        Me.lblClasses.Name = "lblClasses"
        Me.lblClasses.WrapText = False
        '
        'UltraLabel7
        '
        resources.ApplyResources(Appearance102, "Appearance102")
        resources.ApplyResources(Appearance102.FontData, "Appearance102.FontData")
        Appearance102.ForceApplyResources = "FontData|"
        Me.UltraLabel7.Appearance = Appearance102
        resources.ApplyResources(Me.UltraLabel7, "UltraLabel7")
        Me.UltraLabel7.Name = "UltraLabel7"
        Me.UltraLabel7.WrapText = False
        '
        'lblDetailFullName
        '
        resources.ApplyResources(Appearance103, "Appearance103")
        resources.ApplyResources(Appearance103.FontData, "Appearance103.FontData")
        Appearance103.ForceApplyResources = "FontData|"
        Me.lblDetailFullName.Appearance = Appearance103
        resources.ApplyResources(Me.lblDetailFullName, "lblDetailFullName")
        Me.lblDetailFullName.Name = "lblDetailFullName"
        '
        'UltraLabel2
        '
        resources.ApplyResources(Appearance104, "Appearance104")
        resources.ApplyResources(Appearance104.FontData, "Appearance104.FontData")
        Appearance104.ForceApplyResources = "FontData|"
        Me.UltraLabel2.Appearance = Appearance104
        resources.ApplyResources(Me.UltraLabel2, "UltraLabel2")
        Me.UltraLabel2.Name = "UltraLabel2"
        '
        'lblOrderNum
        '
        resources.ApplyResources(Appearance105, "Appearance105")
        resources.ApplyResources(Appearance105.FontData, "Appearance105.FontData")
        Appearance105.ForceApplyResources = "FontData|"
        Me.lblOrderNum.Appearance = Appearance105
        resources.ApplyResources(Me.lblOrderNum, "lblOrderNum")
        Me.lblOrderNum.Name = "lblOrderNum"
        '
        'UltraLabel3
        '
        resources.ApplyResources(Appearance106, "Appearance106")
        resources.ApplyResources(Appearance106.FontData, "Appearance106.FontData")
        Appearance106.ForceApplyResources = "FontData|"
        Me.UltraLabel3.Appearance = Appearance106
        resources.ApplyResources(Me.UltraLabel3, "UltraLabel3")
        Me.UltraLabel3.Name = "UltraLabel3"
        '
        'Panel4
        '
        Me.Panel4.Controls.Add(Me.UltraLabel4)
        resources.ApplyResources(Me.Panel4, "Panel4")
        Me.Panel4.Name = "Panel4"
        '
        'UltraLabel4
        '
        resources.ApplyResources(Appearance154, "Appearance154")
        resources.ApplyResources(Appearance154.FontData, "Appearance154.FontData")
        Appearance154.ForceApplyResources = "FontData|"
        Me.UltraLabel4.Appearance = Appearance154
        resources.ApplyResources(Me.UltraLabel4, "UltraLabel4")
        Me.UltraLabel4.Name = "UltraLabel4"
        '
        'bwLoadHeader
        '
        '
        'bwLoadItem
        '
        '
        'bwLoadComment
        '
        '
        'bwUpdateItem
        '
        '
        'frmTherapyMicroNew
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Azure
        Me.Controls.Add(Me.frmTherapyNiddle_Fill_Panel)
        Me.Controls.Add(Me._frmTherapyLaser_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._frmTherapyLaser_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._frmTherapyLaser_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me._frmTherapyLaser_Toolbars_Dock_Area_Top)
        Me.Name = "frmTherapyMicroNew"
        Me.ShowIcon = False
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.frmTherapyNiddle_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.frmTherapyNiddle_Fill_Panel.ResumeLayout(False)
        Me.frmTherapyNursing_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.frmTherapyNursing_Fill_Panel.ResumeLayout(False)
        CType(Me.grdResult, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraCalcManager1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraDataSource1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlDetail.ResumeLayout(False)
        Me.tpnlDetail.ResumeLayout(False)
        Me.tpnlDetail.PerformLayout()
        CType(Me.dtpInjectDate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtInjectLocation, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCommentAdd, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cbxOperator, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cbxDoctor, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cbxUnit, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txt_tot_vol, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txt_aft_vol, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtInjectCount, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel15.ResumeLayout(False)
        Me.Panel3.ResumeLayout(False)
        Me.pnlClosing.ResumeLayout(False)
        CType(Me.cboIsClosed, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel6.ResumeLayout(False)
        CType(Me.txtComment, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        Me.Panel4.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents frmTherapyNiddle_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents _frmTherapyLaser_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmTherapyLaser_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmTherapyLaser_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmTherapyLaser_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents frmTherapyNursing_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents grdResult As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents UltraDataSource1 As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents btnAdd As Infragistics.Win.Misc.UltraButton
    Friend WithEvents Panel6 As System.Windows.Forms.Panel
    Friend WithEvents txtComment As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel5 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents lblDetailFullName As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents lblOrderNum As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel3 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents lblCustName As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel4 As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel4 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents AddSplitter As Infragistics.Win.Misc.UltraSplitter
    Friend WithEvents pnlDetail As System.Windows.Forms.Panel
    Friend WithEvents tpnlDetail As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents cbxDoctor As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents cbxOperator As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents txtCommentAdd As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel12 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents lblDate As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel14 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel15 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel16 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents dtpInjectDate As Infragistics.Win.UltraWinEditors.UltraDateTimeEditor
    Friend WithEvents txtInjectLocation As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents Panel15 As System.Windows.Forms.Panel
    Friend WithEvents btnCancel As Infragistics.Win.Misc.UltraButton
    Friend WithEvents btnUpdate As Infragistics.Win.Misc.UltraButton
    Friend WithEvents lblClasses As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel7 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents btnRemove As Infragistics.Win.Misc.UltraButton
    Friend WithEvents btnCommentAfterOperate As Infragistics.Win.Misc.UltraButton
    Friend WithEvents pnlClosing As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel8 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents cboIsClosed As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel9 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents lblClosedDate As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents lblCloseEmpTitle As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents lblClosedEmpName As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel6 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel10 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents btnPhoto As ucButtonCustImages
    Friend WithEvents UltraLabel11 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents cbxUnit As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents txt_tot_vol As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents txt_aft_vol As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraCalcManager1 As Infragistics.Win.UltraWinCalcManager.UltraCalcManager
    Friend WithEvents UltraLabel13 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtInjectCount As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents bwLoadHeader As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwLoadItem As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwLoadComment As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwUpdateItem As System.ComponentModel.BackgroundWorker
End Class
