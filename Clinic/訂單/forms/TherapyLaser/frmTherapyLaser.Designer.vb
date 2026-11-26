<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmTherapyLaser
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
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
        Dim UltraGridColumn1 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pkey")
        Dim UltraGridColumn2 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("laser_pkey")
        Dim UltraGridColumn3 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("heal_detail_no")
        Dim UltraGridColumn4 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("energy")
        Dim UltraGridColumn5 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("response")
        Dim UltraGridColumn6 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("comment")
        Dim UltraGridColumn7 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("doctor")
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn8 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("operator")
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn9 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_id")
        Dim UltraGridColumn10 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_date")
        Dim UltraGridColumn11 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("doctor_name")
        Dim UltraGridColumn12 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("operator_name")
        Dim UltraGridColumn13 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("response_name")
        Dim UltraGridColumn14 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_complete")
        Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance31 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn15 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("log_count")
        Dim Appearance56 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn16 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("btnComplete", 0)
        Dim Appearance57 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance58 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance59 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance10 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance18 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance19 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("laser_pkey")
        Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("heal_detail_no")
        Dim UltraDataColumn4 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("energy")
        Dim UltraDataColumn5 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("response")
        Dim UltraDataColumn6 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("comment")
        Dim UltraDataColumn7 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("doctor")
        Dim UltraDataColumn8 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("operator")
        Dim UltraDataColumn9 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_id")
        Dim UltraDataColumn10 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_date")
        Dim UltraDataColumn11 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("doctor_name")
        Dim UltraDataColumn12 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("operator_name")
        Dim UltraDataColumn13 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("response_name")
        Dim UltraDataColumn14 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_complete")
        Dim UltraDataColumn15 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("log_count")
        Dim Appearance30 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance20 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance21 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance22 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance23 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance24 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance25 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance26 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance27 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance28 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance29 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance81 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance32 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance33 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ValueListItem1 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem2 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim Appearance34 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance35 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance36 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance37 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance38 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance39 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance40 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance41 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance42 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance43 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance44 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance45 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance46 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance47 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance48 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance49 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance50 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance51 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance52 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance53 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance54 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance55 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance60 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance61 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance62 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance63 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance64 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance75 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("UltraToolbar1")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuSave")
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuClose")
        Dim ButtonTool5 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuProdOrder")
        Dim Appearance76 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool3 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuSave")
        Dim Appearance77 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool4 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuClose")
        Dim Appearance78 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool6 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuProdOrder")
        Dim Appearance79 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmTherapyLaser))
        Me.frmTherapyLaser_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        Me.pnlGrid = New System.Windows.Forms.Panel()
        Me.grdResult = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.UltraCalcManager1 = New Infragistics.Win.UltraWinCalcManager.UltraCalcManager(Me.components)
        Me.dsLogs = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.AddSplitter = New Infragistics.Win.Misc.UltraSplitter()
        Me.pnlDetail = New System.Windows.Forms.Panel()
        Me.tpnlDetail = New System.Windows.Forms.TableLayoutPanel()
        Me.txtEnergy = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.cbxDoctor = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.cbxOperator = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.txtCommentAdd = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel12 = New Infragistics.Win.Misc.UltraLabel()
        Me.lblDate = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel13 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel14 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel15 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel16 = New Infragistics.Win.Misc.UltraLabel()
        Me.dtpCreateDate = New Infragistics.Win.UltraWinEditors.UltraDateTimeEditor()
        Me.txtResponse = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.Panel15 = New System.Windows.Forms.Panel()
        Me.btnCancel = New Infragistics.Win.Misc.UltraButton()
        Me.btnUpdate = New Infragistics.Win.Misc.UltraButton()
        Me.Panel12 = New System.Windows.Forms.Panel()
        Me.pnlClosing = New System.Windows.Forms.Panel()
        Me.UltraLabel18 = New Infragistics.Win.Misc.UltraLabel()
        Me.cboIsClosed = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel20 = New Infragistics.Win.Misc.UltraLabel()
        Me.lblClosedDate = New Infragistics.Win.Misc.UltraLabel()
        Me.lblCloseEmpTitle = New Infragistics.Win.Misc.UltraLabel()
        Me.lblClosedEmpName = New Infragistics.Win.Misc.UltraLabel()
        Me.btnPhoto = New Clinic13.ucButtonCustImages()
        Me.btnRemove = New Infragistics.Win.Misc.UltraButton()
        Me.btnAdd = New Infragistics.Win.Misc.UltraButton()
        Me.Panel14 = New System.Windows.Forms.Panel()
        Me.Panel13 = New System.Windows.Forms.Panel()
        Me.txtSkinType = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel9 = New Infragistics.Win.Misc.UltraLabel()
        Me.btnCommentAfterOperate = New Infragistics.Win.Misc.UltraButton()
        Me.Panel11 = New System.Windows.Forms.Panel()
        Me.UltraLabel8 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.Panel16 = New System.Windows.Forms.Panel()
        Me.txtComment = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel10 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel20 = New System.Windows.Forms.Panel()
        Me.Panel17 = New System.Windows.Forms.Panel()
        Me.rbnNoOtherTherapy = New System.Windows.Forms.RadioButton()
        Me.pnlOtherTherapy = New System.Windows.Forms.Panel()
        Me.txtCommentOtherTherapy = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.rbnYesOtherTherapy = New System.Windows.Forms.RadioButton()
        Me.UltraLabel11 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel10 = New System.Windows.Forms.Panel()
        Me.rbnNoDisease = New System.Windows.Forms.RadioButton()
        Me.pnlCommentDisease = New System.Windows.Forms.Panel()
        Me.txtCommentDisease = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.rbnYesDisease = New System.Windows.Forms.RadioButton()
        Me.UltraLabel7 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel7 = New System.Windows.Forms.Panel()
        Me.Panel9 = New System.Windows.Forms.Panel()
        Me.rbnSkinLevel3 = New System.Windows.Forms.RadioButton()
        Me.rbnSkinLevel2 = New System.Windows.Forms.RadioButton()
        Me.rbnSkinLevel1 = New System.Windows.Forms.RadioButton()
        Me.Panel8 = New System.Windows.Forms.Panel()
        Me.UltraLabel6 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel6 = New System.Windows.Forms.Panel()
        Me.rbnNoSun = New System.Windows.Forms.RadioButton()
        Me.rbnYesSun = New System.Windows.Forms.RadioButton()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.rbnNoReact = New System.Windows.Forms.RadioButton()
        Me.pnlCommentReact = New System.Windows.Forms.Panel()
        Me.txtCommentReact = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.lblCommentReact = New Infragistics.Win.Misc.UltraLabel()
        Me.rbnYesReact = New System.Windows.Forms.RadioButton()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.UltraLabel4 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.lblCustName = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel5 = New Infragistics.Win.Misc.UltraLabel()
        Me.lblClasses = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel19 = New Infragistics.Win.Misc.UltraLabel()
        Me.lblDetailFullName = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.lblOrderNum = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel18 = New System.Windows.Forms.Panel()
        Me.UltraLabel17 = New Infragistics.Win.Misc.UltraLabel()
        Me._frmTherapyLaser_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me._frmTherapyLaser_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmTherapyLaser_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmTherapyLaser_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.bwLoadItems = New System.ComponentModel.BackgroundWorker()
        Me.bwLoadHeader = New System.ComponentModel.BackgroundWorker()
        Me.bwComments = New System.ComponentModel.BackgroundWorker()
        Me.bwLoadOrder = New System.ComponentModel.BackgroundWorker()
        Me.bwLoadHealDetail = New System.ComponentModel.BackgroundWorker()
        Me.bwUpdateItem = New System.ComponentModel.BackgroundWorker()
        Me.frmTherapyLaser_Fill_Panel.ClientArea.SuspendLayout()
        Me.frmTherapyLaser_Fill_Panel.SuspendLayout()
        Me.pnlGrid.SuspendLayout()
        CType(Me.grdResult, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraCalcManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsLogs, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlDetail.SuspendLayout()
        Me.tpnlDetail.SuspendLayout()
        CType(Me.txtEnergy, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cbxDoctor, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cbxOperator, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCommentAdd, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtpCreateDate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtResponse, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel15.SuspendLayout()
        Me.Panel12.SuspendLayout()
        Me.pnlClosing.SuspendLayout()
        CType(Me.cboIsClosed, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel13.SuspendLayout()
        CType(Me.txtSkinType, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel11.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.Panel16.SuspendLayout()
        CType(Me.txtComment, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel20.SuspendLayout()
        Me.Panel17.SuspendLayout()
        Me.pnlOtherTherapy.SuspendLayout()
        CType(Me.txtCommentOtherTherapy, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel10.SuspendLayout()
        Me.pnlCommentDisease.SuspendLayout()
        CType(Me.txtCommentDisease, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel7.SuspendLayout()
        Me.Panel9.SuspendLayout()
        Me.Panel8.SuspendLayout()
        Me.Panel6.SuspendLayout()
        Me.Panel4.SuspendLayout()
        Me.pnlCommentReact.SuspendLayout()
        CType(Me.txtCommentReact, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        Me.Panel18.SuspendLayout()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'frmTherapyLaser_Fill_Panel
        '
        '
        'frmTherapyLaser_Fill_Panel.ClientArea
        '
        Me.frmTherapyLaser_Fill_Panel.ClientArea.Controls.Add(Me.pnlGrid)
        Me.frmTherapyLaser_Fill_Panel.ClientArea.Controls.Add(Me.AddSplitter)
        Me.frmTherapyLaser_Fill_Panel.ClientArea.Controls.Add(Me.pnlDetail)
        Me.frmTherapyLaser_Fill_Panel.ClientArea.Controls.Add(Me.Panel12)
        Me.frmTherapyLaser_Fill_Panel.ClientArea.Controls.Add(Me.Panel11)
        Me.frmTherapyLaser_Fill_Panel.ClientArea.Controls.Add(Me.Panel3)
        Me.frmTherapyLaser_Fill_Panel.ClientArea.Controls.Add(Me.Panel1)
        Me.frmTherapyLaser_Fill_Panel.ClientArea.Controls.Add(Me.Panel2)
        Me.frmTherapyLaser_Fill_Panel.ClientArea.Controls.Add(Me.Panel18)
        Me.frmTherapyLaser_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        resources.ApplyResources(Me.frmTherapyLaser_Fill_Panel, "frmTherapyLaser_Fill_Panel")
        Me.frmTherapyLaser_Fill_Panel.Name = "frmTherapyLaser_Fill_Panel"
        '
        'pnlGrid
        '
        Me.pnlGrid.Controls.Add(Me.grdResult)
        resources.ApplyResources(Me.pnlGrid, "pnlGrid")
        Me.pnlGrid.Name = "pnlGrid"
        '
        'grdResult
        '
        Me.grdResult.CalcManager = Me.UltraCalcManager1
        Me.grdResult.DataSource = Me.dsLogs
        Appearance2.BackColor = System.Drawing.SystemColors.Window
        Appearance2.BorderColor = System.Drawing.SystemColors.InactiveCaption
        resources.ApplyResources(Appearance2.FontData, "Appearance2.FontData")
        resources.ApplyResources(Appearance2, "Appearance2")
        Appearance2.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Appearance = Appearance2
        UltraGridColumn1.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn1.Header.VisiblePosition = 13
        UltraGridColumn1.Hidden = True
        UltraGridColumn2.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn2.Header.VisiblePosition = 1
        UltraGridColumn2.Hidden = True
        UltraGridColumn3.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn3.Header.VisiblePosition = 2
        UltraGridColumn3.Hidden = True
        UltraGridColumn4.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn4.Header, "UltraGridColumn4.Header")
        UltraGridColumn4.Header.VisiblePosition = 3
        UltraGridColumn4.Width = 266
        UltraGridColumn4.ForceApplyResources = "Header"
        UltraGridColumn5.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn5.Header, "UltraGridColumn5.Header")
        UltraGridColumn5.Header.VisiblePosition = 4
        UltraGridColumn5.Width = 206
        UltraGridColumn5.ForceApplyResources = "Header"
        UltraGridColumn6.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn6.Header, "UltraGridColumn6.Header")
        UltraGridColumn6.Header.VisiblePosition = 10
        UltraGridColumn6.Width = 247
        UltraGridColumn6.ForceApplyResources = "Header"
        UltraGridColumn7.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance3, "Appearance3")
        resources.ApplyResources(Appearance3.FontData, "Appearance3.FontData")
        Appearance3.ForceApplyResources = "FontData|"
        UltraGridColumn7.CellAppearance = Appearance3
        resources.ApplyResources(Appearance4, "Appearance4")
        resources.ApplyResources(Appearance4.FontData, "Appearance4.FontData")
        Appearance4.ForceApplyResources = "FontData|"
        UltraGridColumn7.Header.Appearance = Appearance4
        resources.ApplyResources(UltraGridColumn7.Header, "UltraGridColumn7.Header")
        UltraGridColumn7.Header.VisiblePosition = 5
        UltraGridColumn7.Hidden = True
        UltraGridColumn7.Width = 95
        UltraGridColumn7.ForceApplyResources = "Header"
        UltraGridColumn8.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance5, "Appearance5")
        resources.ApplyResources(Appearance5.FontData, "Appearance5.FontData")
        Appearance5.ForceApplyResources = "FontData|"
        UltraGridColumn8.CellAppearance = Appearance5
        resources.ApplyResources(Appearance6, "Appearance6")
        resources.ApplyResources(Appearance6.FontData, "Appearance6.FontData")
        Appearance6.ForceApplyResources = "FontData|"
        UltraGridColumn8.Header.Appearance = Appearance6
        resources.ApplyResources(UltraGridColumn8.Header, "UltraGridColumn8.Header")
        UltraGridColumn8.Header.VisiblePosition = 6
        UltraGridColumn8.Hidden = True
        UltraGridColumn8.Width = 95
        UltraGridColumn8.ForceApplyResources = "Header"
        UltraGridColumn9.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn9.Header.VisiblePosition = 12
        UltraGridColumn9.Hidden = True
        UltraGridColumn10.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn10, "UltraGridColumn10")
        resources.ApplyResources(UltraGridColumn10.Header, "UltraGridColumn10.Header")
        UltraGridColumn10.Header.VisiblePosition = 0
        UltraGridColumn10.Width = 141
        UltraGridColumn10.ForceApplyResources = "|Header"
        UltraGridColumn11.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn11.Header, "UltraGridColumn11.Header")
        UltraGridColumn11.Header.VisiblePosition = 8
        UltraGridColumn11.Width = 101
        UltraGridColumn11.ForceApplyResources = "Header"
        UltraGridColumn12.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn12.Header, "UltraGridColumn12.Header")
        UltraGridColumn12.Header.VisiblePosition = 9
        UltraGridColumn12.Width = 97
        UltraGridColumn12.ForceApplyResources = "Header"
        resources.ApplyResources(UltraGridColumn13.Header, "UltraGridColumn13.Header")
        UltraGridColumn13.Header.VisiblePosition = 7
        UltraGridColumn13.Hidden = True
        UltraGridColumn13.Width = 195
        UltraGridColumn13.ForceApplyResources = "Header"
        UltraGridColumn14.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance7, "Appearance7")
        resources.ApplyResources(Appearance7.FontData, "Appearance7.FontData")
        Appearance7.ForceApplyResources = "FontData|"
        UltraGridColumn14.CellAppearance = Appearance7
        resources.ApplyResources(Appearance31, "Appearance31")
        resources.ApplyResources(Appearance31.FontData, "Appearance31.FontData")
        Appearance31.ForceApplyResources = "FontData|"
        UltraGridColumn14.Header.Appearance = Appearance31
        resources.ApplyResources(UltraGridColumn14.Header, "UltraGridColumn14.Header")
        UltraGridColumn14.Header.VisiblePosition = 14
        UltraGridColumn14.ForceApplyResources = "Header"
        UltraGridColumn15.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        UltraGridColumn15.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance56.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
        resources.ApplyResources(Appearance56, "Appearance56")
        resources.ApplyResources(Appearance56.FontData, "Appearance56.FontData")
        Appearance56.ForceApplyResources = "FontData|"
        UltraGridColumn15.CellButtonAppearance = Appearance56
        resources.ApplyResources(UltraGridColumn15.Header, "UltraGridColumn15.Header")
        UltraGridColumn15.Header.VisiblePosition = 11
        UltraGridColumn15.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.Button
        UltraGridColumn15.ForceApplyResources = "Header"
        UltraGridColumn16.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        resources.ApplyResources(Appearance57, "Appearance57")
        resources.ApplyResources(Appearance57.FontData, "Appearance57.FontData")
        Appearance57.ForceApplyResources = "FontData|"
        UltraGridColumn16.CellButtonAppearance = Appearance57
        UltraGridColumn16.Formula = "if([is_complete],""取消"",""完成"")"
        resources.ApplyResources(Appearance58, "Appearance58")
        resources.ApplyResources(Appearance58.FontData, "Appearance58.FontData")
        Appearance58.ForceApplyResources = "FontData|"
        UltraGridColumn16.Header.Appearance = Appearance58
        resources.ApplyResources(UltraGridColumn16.Header, "UltraGridColumn16.Header")
        UltraGridColumn16.Header.VisiblePosition = 15
        UltraGridColumn16.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.Button
        UltraGridColumn16.Width = 84
        UltraGridColumn16.ForceApplyResources = "Header"
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn1, UltraGridColumn2, UltraGridColumn3, UltraGridColumn4, UltraGridColumn5, UltraGridColumn6, UltraGridColumn7, UltraGridColumn8, UltraGridColumn9, UltraGridColumn10, UltraGridColumn11, UltraGridColumn12, UltraGridColumn13, UltraGridColumn14, UltraGridColumn15, UltraGridColumn16})
        Appearance59.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        resources.ApplyResources(Appearance59, "Appearance59")
        resources.ApplyResources(Appearance59.FontData, "Appearance59.FontData")
        Appearance59.ForceApplyResources = "FontData|"
        UltraGridBand1.Header.Appearance = Appearance59
        UltraGridBand1.Header.Caption = resources.GetString("resource.Caption")
        UltraGridBand1.HeaderVisible = True
        UltraGridBand1.Override.AllowDelete = Infragistics.Win.DefaultableBoolean.[False]
        UltraGridBand1.Override.ButtonStyle = Infragistics.Win.UIElementButtonStyle.PopupSoft
        UltraGridBand1.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        UltraGridBand1.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Me.grdResult.DisplayLayout.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Appearance8.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        resources.ApplyResources(Appearance8.FontData, "Appearance8.FontData")
        resources.ApplyResources(Appearance8, "Appearance8")
        Appearance8.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.CaptionAppearance = Appearance8
        Me.grdResult.DisplayLayout.CaptionVisible = Infragistics.Win.DefaultableBoolean.[False]
        Appearance9.BackColor = System.Drawing.SystemColors.ActiveBorder
        Appearance9.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance9.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance9.BorderColor = System.Drawing.SystemColors.Window
        resources.ApplyResources(Appearance9.FontData, "Appearance9.FontData")
        resources.ApplyResources(Appearance9, "Appearance9")
        Appearance9.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.GroupByBox.Appearance = Appearance9
        Appearance10.ForeColor = System.Drawing.SystemColors.GrayText
        resources.ApplyResources(Appearance10.FontData, "Appearance10.FontData")
        resources.ApplyResources(Appearance10, "Appearance10")
        Appearance10.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.GroupByBox.BandLabelAppearance = Appearance10
        Me.grdResult.DisplayLayout.GroupByBox.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Appearance11.BackColor = System.Drawing.SystemColors.ControlLightLight
        Appearance11.BackColor2 = System.Drawing.SystemColors.Control
        Appearance11.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance11.ForeColor = System.Drawing.SystemColors.GrayText
        resources.ApplyResources(Appearance11.FontData, "Appearance11.FontData")
        resources.ApplyResources(Appearance11, "Appearance11")
        Appearance11.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.GroupByBox.PromptAppearance = Appearance11
        Appearance12.BackColor = System.Drawing.SystemColors.Window
        Appearance12.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Appearance12.FontData, "Appearance12.FontData")
        resources.ApplyResources(Appearance12, "Appearance12")
        Appearance12.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.ActiveCellAppearance = Appearance12
        Appearance13.BackColor = System.Drawing.SystemColors.Highlight
        Appearance13.ForeColor = System.Drawing.SystemColors.HighlightText
        resources.ApplyResources(Appearance13.FontData, "Appearance13.FontData")
        resources.ApplyResources(Appearance13, "Appearance13")
        Appearance13.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.ActiveRowAppearance = Appearance13
        Me.grdResult.DisplayLayout.Override.BorderStyleCell = Infragistics.Win.UIElementBorderStyle.Dotted
        Me.grdResult.DisplayLayout.Override.BorderStyleRow = Infragistics.Win.UIElementBorderStyle.Dotted
        Appearance14.BackColor = System.Drawing.SystemColors.Window
        resources.ApplyResources(Appearance14.FontData, "Appearance14.FontData")
        resources.ApplyResources(Appearance14, "Appearance14")
        Appearance14.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.CardAreaAppearance = Appearance14
        Appearance15.BorderColor = System.Drawing.Color.Silver
        Appearance15.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter
        resources.ApplyResources(Appearance15.FontData, "Appearance15.FontData")
        resources.ApplyResources(Appearance15, "Appearance15")
        Appearance15.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.CellAppearance = Appearance15
        Me.grdResult.DisplayLayout.Override.CellPadding = 0
        Appearance16.BackColor = System.Drawing.SystemColors.Control
        Appearance16.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance16.BackGradientAlignment = Infragistics.Win.GradientAlignment.Element
        Appearance16.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance16.BorderColor = System.Drawing.SystemColors.Window
        resources.ApplyResources(Appearance16.FontData, "Appearance16.FontData")
        resources.ApplyResources(Appearance16, "Appearance16")
        Appearance16.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.GroupByRowAppearance = Appearance16
        resources.ApplyResources(Appearance17, "Appearance17")
        resources.ApplyResources(Appearance17.FontData, "Appearance17.FontData")
        Appearance17.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.HeaderAppearance = Appearance17
        Me.grdResult.DisplayLayout.Override.HeaderStyle = Infragistics.Win.HeaderStyle.WindowsXPCommand
        Appearance18.BackColor = System.Drawing.SystemColors.Window
        Appearance18.BorderColor = System.Drawing.Color.Silver
        resources.ApplyResources(Appearance18.FontData, "Appearance18.FontData")
        resources.ApplyResources(Appearance18, "Appearance18")
        Appearance18.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.RowAppearance = Appearance18
        Appearance19.BackColor = System.Drawing.SystemColors.ControlLight
        resources.ApplyResources(Appearance19.FontData, "Appearance19.FontData")
        resources.ApplyResources(Appearance19, "Appearance19")
        Appearance19.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.TemplateAddRowAppearance = Appearance19
        Me.grdResult.DisplayLayout.ViewStyle = Infragistics.Win.UltraWinGrid.ViewStyle.SingleBand
        resources.ApplyResources(Me.grdResult, "grdResult")
        Me.grdResult.Name = "grdResult"
        '
        'UltraCalcManager1
        '
        Me.UltraCalcManager1.ContainingControl = Me
        '
        'dsLogs
        '
        UltraDataColumn1.DataType = GetType(System.Guid)
        UltraDataColumn2.DataType = GetType(System.Guid)
        UltraDataColumn10.DataType = GetType(Date)
        UltraDataColumn14.DataType = GetType(Boolean)
        UltraDataColumn15.DataType = GetType(Integer)
        Me.dsLogs.Band.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3, UltraDataColumn4, UltraDataColumn5, UltraDataColumn6, UltraDataColumn7, UltraDataColumn8, UltraDataColumn9, UltraDataColumn10, UltraDataColumn11, UltraDataColumn12, UltraDataColumn13, UltraDataColumn14, UltraDataColumn15})
        '
        'AddSplitter
        '
        Me.AddSplitter.BackColor = System.Drawing.Color.WhiteSmoke
        resources.ApplyResources(Me.AddSplitter, "AddSplitter")
        Me.AddSplitter.Name = "AddSplitter"
        Me.AddSplitter.RestoreExtent = 96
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
        Me.tpnlDetail.Controls.Add(Me.txtEnergy, 0, 1)
        Me.tpnlDetail.Controls.Add(Me.cbxDoctor, 3, 1)
        Me.tpnlDetail.Controls.Add(Me.cbxOperator, 4, 1)
        Me.tpnlDetail.Controls.Add(Me.txtCommentAdd, 5, 1)
        Me.tpnlDetail.Controls.Add(Me.UltraLabel12, 1, 0)
        Me.tpnlDetail.Controls.Add(Me.lblDate, 0, 0)
        Me.tpnlDetail.Controls.Add(Me.UltraLabel13, 2, 0)
        Me.tpnlDetail.Controls.Add(Me.UltraLabel14, 3, 0)
        Me.tpnlDetail.Controls.Add(Me.UltraLabel15, 4, 0)
        Me.tpnlDetail.Controls.Add(Me.UltraLabel16, 5, 0)
        Me.tpnlDetail.Controls.Add(Me.dtpCreateDate, 0, 1)
        Me.tpnlDetail.Controls.Add(Me.txtResponse, 1, 1)
        Me.tpnlDetail.Name = "tpnlDetail"
        '
        'txtEnergy
        '
        Me.txtEnergy.AcceptsReturn = True
        Appearance30.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
        resources.ApplyResources(Appearance30.FontData, "Appearance30.FontData")
        resources.ApplyResources(Appearance30, "Appearance30")
        Appearance30.ForceApplyResources = "FontData|"
        Me.txtEnergy.Appearance = Appearance30
        resources.ApplyResources(Me.txtEnergy, "txtEnergy")
        Me.txtEnergy.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.txtEnergy.CausesValidation = False
        Me.txtEnergy.DisplayStyle = Infragistics.Win.EmbeddableElementDisplayStyle.Office2007
        Me.txtEnergy.Name = "txtEnergy"
        Me.txtEnergy.Scrollbars = System.Windows.Forms.ScrollBars.Vertical
        '
        'cbxDoctor
        '
        Appearance20.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
        resources.ApplyResources(Appearance20.FontData, "Appearance20.FontData")
        resources.ApplyResources(Appearance20, "Appearance20")
        Appearance20.ForceApplyResources = "FontData|"
        Me.cbxDoctor.Appearance = Appearance20
        resources.ApplyResources(Me.cbxDoctor, "cbxDoctor")
        Me.cbxDoctor.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.cbxDoctor.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cbxDoctor.Name = "cbxDoctor"
        '
        'cbxOperator
        '
        Appearance21.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
        resources.ApplyResources(Appearance21.FontData, "Appearance21.FontData")
        resources.ApplyResources(Appearance21, "Appearance21")
        Appearance21.ForceApplyResources = "FontData|"
        Me.cbxOperator.Appearance = Appearance21
        resources.ApplyResources(Me.cbxOperator, "cbxOperator")
        Me.cbxOperator.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.cbxOperator.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cbxOperator.Name = "cbxOperator"
        '
        'txtCommentAdd
        '
        Appearance22.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
        resources.ApplyResources(Appearance22.FontData, "Appearance22.FontData")
        resources.ApplyResources(Appearance22, "Appearance22")
        Appearance22.ForceApplyResources = "FontData|"
        Me.txtCommentAdd.Appearance = Appearance22
        resources.ApplyResources(Me.txtCommentAdd, "txtCommentAdd")
        Me.txtCommentAdd.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.txtCommentAdd.CausesValidation = False
        Me.txtCommentAdd.DisplayStyle = Infragistics.Win.EmbeddableElementDisplayStyle.Office2007
        Me.txtCommentAdd.Name = "txtCommentAdd"
        Me.txtCommentAdd.Scrollbars = System.Windows.Forms.ScrollBars.Vertical
        '
        'UltraLabel12
        '
        Appearance23.BackColor = System.Drawing.Color.Silver
        resources.ApplyResources(Appearance23, "Appearance23")
        resources.ApplyResources(Appearance23.FontData, "Appearance23.FontData")
        Appearance23.ForceApplyResources = "FontData|"
        Me.UltraLabel12.Appearance = Appearance23
        resources.ApplyResources(Me.UltraLabel12, "UltraLabel12")
        Me.UltraLabel12.Name = "UltraLabel12"
        '
        'lblDate
        '
        Appearance24.BackColor = System.Drawing.Color.Silver
        resources.ApplyResources(Appearance24, "Appearance24")
        resources.ApplyResources(Appearance24.FontData, "Appearance24.FontData")
        Appearance24.ForceApplyResources = "FontData|"
        Me.lblDate.Appearance = Appearance24
        resources.ApplyResources(Me.lblDate, "lblDate")
        Me.lblDate.Name = "lblDate"
        '
        'UltraLabel13
        '
        Appearance25.BackColor = System.Drawing.Color.Silver
        resources.ApplyResources(Appearance25, "Appearance25")
        resources.ApplyResources(Appearance25.FontData, "Appearance25.FontData")
        Appearance25.ForceApplyResources = "FontData|"
        Me.UltraLabel13.Appearance = Appearance25
        resources.ApplyResources(Me.UltraLabel13, "UltraLabel13")
        Me.UltraLabel13.Name = "UltraLabel13"
        '
        'UltraLabel14
        '
        Appearance26.BackColor = System.Drawing.Color.Silver
        resources.ApplyResources(Appearance26, "Appearance26")
        resources.ApplyResources(Appearance26.FontData, "Appearance26.FontData")
        Appearance26.ForceApplyResources = "FontData|"
        Me.UltraLabel14.Appearance = Appearance26
        resources.ApplyResources(Me.UltraLabel14, "UltraLabel14")
        Me.UltraLabel14.Name = "UltraLabel14"
        '
        'UltraLabel15
        '
        Appearance27.BackColor = System.Drawing.Color.Silver
        resources.ApplyResources(Appearance27, "Appearance27")
        resources.ApplyResources(Appearance27.FontData, "Appearance27.FontData")
        Appearance27.ForceApplyResources = "FontData|"
        Me.UltraLabel15.Appearance = Appearance27
        resources.ApplyResources(Me.UltraLabel15, "UltraLabel15")
        Me.UltraLabel15.Name = "UltraLabel15"
        '
        'UltraLabel16
        '
        Appearance28.BackColor = System.Drawing.Color.Silver
        resources.ApplyResources(Appearance28, "Appearance28")
        resources.ApplyResources(Appearance28.FontData, "Appearance28.FontData")
        Appearance28.ForceApplyResources = "FontData|"
        Me.UltraLabel16.Appearance = Appearance28
        resources.ApplyResources(Me.UltraLabel16, "UltraLabel16")
        Me.UltraLabel16.Name = "UltraLabel16"
        '
        'dtpCreateDate
        '
        Appearance29.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
        resources.ApplyResources(Appearance29.FontData, "Appearance29.FontData")
        resources.ApplyResources(Appearance29, "Appearance29")
        Appearance29.ForceApplyResources = "FontData|"
        Me.dtpCreateDate.Appearance = Appearance29
        Me.dtpCreateDate.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.dtpCreateDate.DateTime = New Date(1753, 1, 1, 0, 0, 0, 0)
        resources.ApplyResources(Me.dtpCreateDate, "dtpCreateDate")
        Me.dtpCreateDate.FormatProvider = New System.Globalization.CultureInfo("en-US")
        Me.dtpCreateDate.FormatString = ""
        Me.dtpCreateDate.MaskInput = "{LOC}yyyy/mm/dd"
        Me.dtpCreateDate.Name = "dtpCreateDate"
        Me.dtpCreateDate.Value = Nothing
        '
        'txtResponse
        '
        Me.txtResponse.AcceptsReturn = True
        Appearance81.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
        resources.ApplyResources(Appearance81.FontData, "Appearance81.FontData")
        resources.ApplyResources(Appearance81, "Appearance81")
        Appearance81.ForceApplyResources = "FontData|"
        Me.txtResponse.Appearance = Appearance81
        resources.ApplyResources(Me.txtResponse, "txtResponse")
        Me.txtResponse.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.txtResponse.CausesValidation = False
        Me.txtResponse.DisplayStyle = Infragistics.Win.EmbeddableElementDisplayStyle.Office2007
        Me.txtResponse.Name = "txtResponse"
        Me.txtResponse.Scrollbars = System.Windows.Forms.ScrollBars.Vertical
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
        Me.btnCancel.ButtonStyle = Infragistics.Win.UIElementButtonStyle.Popup
        resources.ApplyResources(Me.btnCancel, "btnCancel")
        Me.btnCancel.Name = "btnCancel"
        '
        'btnUpdate
        '
        Appearance32.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        resources.ApplyResources(Appearance32.FontData, "Appearance32.FontData")
        resources.ApplyResources(Appearance32, "Appearance32")
        Appearance32.ForceApplyResources = "FontData|"
        Me.btnUpdate.Appearance = Appearance32
        Me.btnUpdate.ButtonStyle = Infragistics.Win.UIElementButtonStyle.Popup
        resources.ApplyResources(Me.btnUpdate, "btnUpdate")
        Me.btnUpdate.Name = "btnUpdate"
        '
        'Panel12
        '
        Me.Panel12.Controls.Add(Me.pnlClosing)
        Me.Panel12.Controls.Add(Me.btnPhoto)
        Me.Panel12.Controls.Add(Me.btnRemove)
        Me.Panel12.Controls.Add(Me.btnAdd)
        Me.Panel12.Controls.Add(Me.Panel14)
        Me.Panel12.Controls.Add(Me.Panel13)
        Me.Panel12.Controls.Add(Me.UltraLabel9)
        Me.Panel12.Controls.Add(Me.btnCommentAfterOperate)
        resources.ApplyResources(Me.Panel12, "Panel12")
        Me.Panel12.Name = "Panel12"
        '
        'pnlClosing
        '
        Me.pnlClosing.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
        Me.pnlClosing.Controls.Add(Me.UltraLabel18)
        Me.pnlClosing.Controls.Add(Me.cboIsClosed)
        Me.pnlClosing.Controls.Add(Me.UltraLabel20)
        Me.pnlClosing.Controls.Add(Me.lblClosedDate)
        Me.pnlClosing.Controls.Add(Me.lblCloseEmpTitle)
        Me.pnlClosing.Controls.Add(Me.lblClosedEmpName)
        resources.ApplyResources(Me.pnlClosing, "pnlClosing")
        Me.pnlClosing.Name = "pnlClosing"
        '
        'UltraLabel18
        '
        resources.ApplyResources(Appearance33, "Appearance33")
        resources.ApplyResources(Appearance33.FontData, "Appearance33.FontData")
        Appearance33.ForceApplyResources = "FontData|"
        Me.UltraLabel18.Appearance = Appearance33
        resources.ApplyResources(Me.UltraLabel18, "UltraLabel18")
        Me.UltraLabel18.Name = "UltraLabel18"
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
        'UltraLabel20
        '
        resources.ApplyResources(Appearance34, "Appearance34")
        resources.ApplyResources(Appearance34.FontData, "Appearance34.FontData")
        Appearance34.ForceApplyResources = "FontData|"
        Me.UltraLabel20.Appearance = Appearance34
        resources.ApplyResources(Me.UltraLabel20, "UltraLabel20")
        Me.UltraLabel20.Name = "UltraLabel20"
        '
        'lblClosedDate
        '
        resources.ApplyResources(Appearance35, "Appearance35")
        resources.ApplyResources(Appearance35.FontData, "Appearance35.FontData")
        Appearance35.ForceApplyResources = "FontData|"
        Me.lblClosedDate.Appearance = Appearance35
        resources.ApplyResources(Me.lblClosedDate, "lblClosedDate")
        Me.lblClosedDate.Name = "lblClosedDate"
        '
        'lblCloseEmpTitle
        '
        resources.ApplyResources(Appearance36, "Appearance36")
        resources.ApplyResources(Appearance36.FontData, "Appearance36.FontData")
        Appearance36.ForceApplyResources = "FontData|"
        Me.lblCloseEmpTitle.Appearance = Appearance36
        resources.ApplyResources(Me.lblCloseEmpTitle, "lblCloseEmpTitle")
        Me.lblCloseEmpTitle.Name = "lblCloseEmpTitle"
        '
        'lblClosedEmpName
        '
        resources.ApplyResources(Appearance37, "Appearance37")
        resources.ApplyResources(Appearance37.FontData, "Appearance37.FontData")
        Appearance37.ForceApplyResources = "FontData|"
        Me.lblClosedEmpName.Appearance = Appearance37
        resources.ApplyResources(Me.lblClosedEmpName, "lblClosedEmpName")
        Me.lblClosedEmpName.Name = "lblClosedEmpName"
        '
        'btnPhoto
        '
        Me.btnPhoto.custObj = Nothing
        Me.btnPhoto.detailObj = Nothing
        resources.ApplyResources(Me.btnPhoto, "btnPhoto")
        Me.btnPhoto.Name = "btnPhoto"
        Me.btnPhoto.ordHeader = Nothing
        '
        'btnRemove
        '
        Appearance1.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Appearance1.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        resources.ApplyResources(Appearance1.FontData, "Appearance1.FontData")
        resources.ApplyResources(Appearance1, "Appearance1")
        Appearance1.ForceApplyResources = "FontData|"
        Me.btnRemove.Appearance = Appearance1
        Me.btnRemove.ButtonStyle = Infragistics.Win.UIElementButtonStyle.Popup
        resources.ApplyResources(Me.btnRemove, "btnRemove")
        Me.btnRemove.Name = "btnRemove"
        Me.btnRemove.WrapText = False
        '
        'btnAdd
        '
        Appearance38.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Appearance38.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        resources.ApplyResources(Appearance38.FontData, "Appearance38.FontData")
        resources.ApplyResources(Appearance38, "Appearance38")
        Appearance38.ForceApplyResources = "FontData|"
        Me.btnAdd.Appearance = Appearance38
        Me.btnAdd.ButtonStyle = Infragistics.Win.UIElementButtonStyle.Popup
        resources.ApplyResources(Me.btnAdd, "btnAdd")
        Me.btnAdd.Name = "btnAdd"
        '
        'Panel14
        '
        resources.ApplyResources(Me.Panel14, "Panel14")
        Me.Panel14.Name = "Panel14"
        '
        'Panel13
        '
        Me.Panel13.Controls.Add(Me.txtSkinType)
        resources.ApplyResources(Me.Panel13, "Panel13")
        Me.Panel13.Name = "Panel13"
        '
        'txtSkinType
        '
        Appearance39.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
        resources.ApplyResources(Appearance39.FontData, "Appearance39.FontData")
        resources.ApplyResources(Appearance39, "Appearance39")
        Appearance39.ForceApplyResources = "FontData|"
        Me.txtSkinType.Appearance = Appearance39
        resources.ApplyResources(Me.txtSkinType, "txtSkinType")
        Me.txtSkinType.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.txtSkinType.DisplayStyle = Infragistics.Win.EmbeddableElementDisplayStyle.Office2007
        Me.txtSkinType.Name = "txtSkinType"
        '
        'UltraLabel9
        '
        resources.ApplyResources(Appearance40, "Appearance40")
        resources.ApplyResources(Appearance40.FontData, "Appearance40.FontData")
        Appearance40.ForceApplyResources = "FontData|"
        Me.UltraLabel9.Appearance = Appearance40
        resources.ApplyResources(Me.UltraLabel9, "UltraLabel9")
        Me.UltraLabel9.Name = "UltraLabel9"
        '
        'btnCommentAfterOperate
        '
        Appearance41.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Appearance41.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Appearance41.Image = Global.Clinic13.My.Resources.Resources.Accountant_Edit
        resources.ApplyResources(Appearance41, "Appearance41")
        resources.ApplyResources(Appearance41.FontData, "Appearance41.FontData")
        Appearance41.ForceApplyResources = "FontData|"
        Me.btnCommentAfterOperate.Appearance = Appearance41
        Me.btnCommentAfterOperate.ButtonStyle = Infragistics.Win.UIElementButtonStyle.Popup
        resources.ApplyResources(Me.btnCommentAfterOperate, "btnCommentAfterOperate")
        Me.btnCommentAfterOperate.Name = "btnCommentAfterOperate"
        '
        'Panel11
        '
        Me.Panel11.Controls.Add(Me.UltraLabel8)
        resources.ApplyResources(Me.Panel11, "Panel11")
        Me.Panel11.Name = "Panel11"
        '
        'UltraLabel8
        '
        Appearance42.ForeColor = System.Drawing.Color.Blue
        resources.ApplyResources(Appearance42, "Appearance42")
        resources.ApplyResources(Appearance42.FontData, "Appearance42.FontData")
        Appearance42.ForceApplyResources = "FontData|"
        Me.UltraLabel8.Appearance = Appearance42
        resources.ApplyResources(Me.UltraLabel8, "UltraLabel8")
        Me.UltraLabel8.Name = "UltraLabel8"
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.Panel16)
        Me.Panel3.Controls.Add(Me.Panel20)
        resources.ApplyResources(Me.Panel3, "Panel3")
        Me.Panel3.Name = "Panel3"
        '
        'Panel16
        '
        Me.Panel16.Controls.Add(Me.txtComment)
        Me.Panel16.Controls.Add(Me.UltraLabel10)
        resources.ApplyResources(Me.Panel16, "Panel16")
        Me.Panel16.Name = "Panel16"
        '
        'txtComment
        '
        resources.ApplyResources(Me.txtComment, "txtComment")
        Me.txtComment.Name = "txtComment"
        Me.txtComment.Scrollbars = System.Windows.Forms.ScrollBars.Vertical
        '
        'UltraLabel10
        '
        Appearance43.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(192, Byte), Integer))
        resources.ApplyResources(Appearance43, "Appearance43")
        resources.ApplyResources(Appearance43.FontData, "Appearance43.FontData")
        Appearance43.ForceApplyResources = "FontData|"
        Me.UltraLabel10.Appearance = Appearance43
        resources.ApplyResources(Me.UltraLabel10, "UltraLabel10")
        Me.UltraLabel10.Name = "UltraLabel10"
        '
        'Panel20
        '
        Me.Panel20.Controls.Add(Me.Panel17)
        Me.Panel20.Controls.Add(Me.Panel10)
        Me.Panel20.Controls.Add(Me.Panel7)
        Me.Panel20.Controls.Add(Me.Panel6)
        Me.Panel20.Controls.Add(Me.Panel4)
        Me.Panel20.Controls.Add(Me.UltraLabel4)
        resources.ApplyResources(Me.Panel20, "Panel20")
        Me.Panel20.Name = "Panel20"
        '
        'Panel17
        '
        Me.Panel17.Controls.Add(Me.rbnNoOtherTherapy)
        Me.Panel17.Controls.Add(Me.pnlOtherTherapy)
        Me.Panel17.Controls.Add(Me.rbnYesOtherTherapy)
        Me.Panel17.Controls.Add(Me.UltraLabel11)
        resources.ApplyResources(Me.Panel17, "Panel17")
        Me.Panel17.Name = "Panel17"
        '
        'rbnNoOtherTherapy
        '
        resources.ApplyResources(Me.rbnNoOtherTherapy, "rbnNoOtherTherapy")
        Me.rbnNoOtherTherapy.Name = "rbnNoOtherTherapy"
        Me.rbnNoOtherTherapy.UseVisualStyleBackColor = True
        '
        'pnlOtherTherapy
        '
        Me.pnlOtherTherapy.Controls.Add(Me.txtCommentOtherTherapy)
        resources.ApplyResources(Me.pnlOtherTherapy, "pnlOtherTherapy")
        Me.pnlOtherTherapy.Name = "pnlOtherTherapy"
        '
        'txtCommentOtherTherapy
        '
        Appearance44.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
        resources.ApplyResources(Appearance44.FontData, "Appearance44.FontData")
        resources.ApplyResources(Appearance44, "Appearance44")
        Appearance44.ForceApplyResources = "FontData|"
        Me.txtCommentOtherTherapy.Appearance = Appearance44
        resources.ApplyResources(Me.txtCommentOtherTherapy, "txtCommentOtherTherapy")
        Me.txtCommentOtherTherapy.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.txtCommentOtherTherapy.DisplayStyle = Infragistics.Win.EmbeddableElementDisplayStyle.Office2007
        Me.txtCommentOtherTherapy.Name = "txtCommentOtherTherapy"
        '
        'rbnYesOtherTherapy
        '
        resources.ApplyResources(Me.rbnYesOtherTherapy, "rbnYesOtherTherapy")
        Me.rbnYesOtherTherapy.Name = "rbnYesOtherTherapy"
        Me.rbnYesOtherTherapy.UseVisualStyleBackColor = True
        '
        'UltraLabel11
        '
        resources.ApplyResources(Appearance45, "Appearance45")
        resources.ApplyResources(Appearance45.FontData, "Appearance45.FontData")
        Appearance45.ForceApplyResources = "FontData|"
        Me.UltraLabel11.Appearance = Appearance45
        resources.ApplyResources(Me.UltraLabel11, "UltraLabel11")
        Me.UltraLabel11.Name = "UltraLabel11"
        '
        'Panel10
        '
        Me.Panel10.Controls.Add(Me.rbnNoDisease)
        Me.Panel10.Controls.Add(Me.pnlCommentDisease)
        Me.Panel10.Controls.Add(Me.rbnYesDisease)
        Me.Panel10.Controls.Add(Me.UltraLabel7)
        resources.ApplyResources(Me.Panel10, "Panel10")
        Me.Panel10.Name = "Panel10"
        '
        'rbnNoDisease
        '
        resources.ApplyResources(Me.rbnNoDisease, "rbnNoDisease")
        Me.rbnNoDisease.Name = "rbnNoDisease"
        Me.rbnNoDisease.UseVisualStyleBackColor = True
        '
        'pnlCommentDisease
        '
        Me.pnlCommentDisease.Controls.Add(Me.txtCommentDisease)
        resources.ApplyResources(Me.pnlCommentDisease, "pnlCommentDisease")
        Me.pnlCommentDisease.Name = "pnlCommentDisease"
        '
        'txtCommentDisease
        '
        Appearance46.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
        resources.ApplyResources(Appearance46.FontData, "Appearance46.FontData")
        resources.ApplyResources(Appearance46, "Appearance46")
        Appearance46.ForceApplyResources = "FontData|"
        Me.txtCommentDisease.Appearance = Appearance46
        resources.ApplyResources(Me.txtCommentDisease, "txtCommentDisease")
        Me.txtCommentDisease.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.txtCommentDisease.DisplayStyle = Infragistics.Win.EmbeddableElementDisplayStyle.Office2007
        Me.txtCommentDisease.Name = "txtCommentDisease"
        '
        'rbnYesDisease
        '
        resources.ApplyResources(Me.rbnYesDisease, "rbnYesDisease")
        Me.rbnYesDisease.Name = "rbnYesDisease"
        Me.rbnYesDisease.UseVisualStyleBackColor = True
        '
        'UltraLabel7
        '
        resources.ApplyResources(Appearance47, "Appearance47")
        resources.ApplyResources(Appearance47.FontData, "Appearance47.FontData")
        Appearance47.ForceApplyResources = "FontData|"
        Me.UltraLabel7.Appearance = Appearance47
        resources.ApplyResources(Me.UltraLabel7, "UltraLabel7")
        Me.UltraLabel7.Name = "UltraLabel7"
        '
        'Panel7
        '
        Me.Panel7.Controls.Add(Me.Panel9)
        Me.Panel7.Controls.Add(Me.Panel8)
        resources.ApplyResources(Me.Panel7, "Panel7")
        Me.Panel7.Name = "Panel7"
        '
        'Panel9
        '
        Me.Panel9.Controls.Add(Me.rbnSkinLevel3)
        Me.Panel9.Controls.Add(Me.rbnSkinLevel2)
        Me.Panel9.Controls.Add(Me.rbnSkinLevel1)
        resources.ApplyResources(Me.Panel9, "Panel9")
        Me.Panel9.Name = "Panel9"
        '
        'rbnSkinLevel3
        '
        resources.ApplyResources(Me.rbnSkinLevel3, "rbnSkinLevel3")
        Me.rbnSkinLevel3.Name = "rbnSkinLevel3"
        Me.rbnSkinLevel3.UseVisualStyleBackColor = True
        '
        'rbnSkinLevel2
        '
        resources.ApplyResources(Me.rbnSkinLevel2, "rbnSkinLevel2")
        Me.rbnSkinLevel2.Name = "rbnSkinLevel2"
        Me.rbnSkinLevel2.UseVisualStyleBackColor = True
        '
        'rbnSkinLevel1
        '
        resources.ApplyResources(Me.rbnSkinLevel1, "rbnSkinLevel1")
        Me.rbnSkinLevel1.Name = "rbnSkinLevel1"
        Me.rbnSkinLevel1.UseVisualStyleBackColor = True
        '
        'Panel8
        '
        Me.Panel8.Controls.Add(Me.UltraLabel6)
        resources.ApplyResources(Me.Panel8, "Panel8")
        Me.Panel8.Name = "Panel8"
        '
        'UltraLabel6
        '
        resources.ApplyResources(Appearance48, "Appearance48")
        resources.ApplyResources(Appearance48.FontData, "Appearance48.FontData")
        Appearance48.ForceApplyResources = "FontData|"
        Me.UltraLabel6.Appearance = Appearance48
        resources.ApplyResources(Me.UltraLabel6, "UltraLabel6")
        Me.UltraLabel6.Name = "UltraLabel6"
        '
        'Panel6
        '
        Me.Panel6.Controls.Add(Me.rbnNoSun)
        Me.Panel6.Controls.Add(Me.rbnYesSun)
        Me.Panel6.Controls.Add(Me.UltraLabel1)
        resources.ApplyResources(Me.Panel6, "Panel6")
        Me.Panel6.Name = "Panel6"
        '
        'rbnNoSun
        '
        resources.ApplyResources(Me.rbnNoSun, "rbnNoSun")
        Me.rbnNoSun.Name = "rbnNoSun"
        Me.rbnNoSun.UseVisualStyleBackColor = True
        '
        'rbnYesSun
        '
        resources.ApplyResources(Me.rbnYesSun, "rbnYesSun")
        Me.rbnYesSun.Name = "rbnYesSun"
        Me.rbnYesSun.UseVisualStyleBackColor = True
        '
        'UltraLabel1
        '
        resources.ApplyResources(Appearance49, "Appearance49")
        resources.ApplyResources(Appearance49.FontData, "Appearance49.FontData")
        Appearance49.ForceApplyResources = "FontData|"
        Me.UltraLabel1.Appearance = Appearance49
        resources.ApplyResources(Me.UltraLabel1, "UltraLabel1")
        Me.UltraLabel1.Name = "UltraLabel1"
        '
        'Panel4
        '
        Me.Panel4.Controls.Add(Me.rbnNoReact)
        Me.Panel4.Controls.Add(Me.pnlCommentReact)
        Me.Panel4.Controls.Add(Me.rbnYesReact)
        Me.Panel4.Controls.Add(Me.Panel5)
        resources.ApplyResources(Me.Panel4, "Panel4")
        Me.Panel4.Name = "Panel4"
        '
        'rbnNoReact
        '
        resources.ApplyResources(Me.rbnNoReact, "rbnNoReact")
        Me.rbnNoReact.Name = "rbnNoReact"
        Me.rbnNoReact.UseVisualStyleBackColor = True
        '
        'pnlCommentReact
        '
        Me.pnlCommentReact.Controls.Add(Me.txtCommentReact)
        Me.pnlCommentReact.Controls.Add(Me.lblCommentReact)
        resources.ApplyResources(Me.pnlCommentReact, "pnlCommentReact")
        Me.pnlCommentReact.Name = "pnlCommentReact"
        '
        'txtCommentReact
        '
        Appearance50.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
        resources.ApplyResources(Appearance50.FontData, "Appearance50.FontData")
        resources.ApplyResources(Appearance50, "Appearance50")
        Appearance50.ForceApplyResources = "FontData|"
        Me.txtCommentReact.Appearance = Appearance50
        resources.ApplyResources(Me.txtCommentReact, "txtCommentReact")
        Me.txtCommentReact.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.txtCommentReact.DisplayStyle = Infragistics.Win.EmbeddableElementDisplayStyle.Office2007
        Me.txtCommentReact.Name = "txtCommentReact"
        '
        'lblCommentReact
        '
        resources.ApplyResources(Appearance51, "Appearance51")
        resources.ApplyResources(Appearance51.FontData, "Appearance51.FontData")
        Appearance51.ForceApplyResources = "FontData|"
        Me.lblCommentReact.Appearance = Appearance51
        resources.ApplyResources(Me.lblCommentReact, "lblCommentReact")
        Me.lblCommentReact.Name = "lblCommentReact"
        '
        'rbnYesReact
        '
        resources.ApplyResources(Me.rbnYesReact, "rbnYesReact")
        Me.rbnYesReact.Name = "rbnYesReact"
        Me.rbnYesReact.UseVisualStyleBackColor = True
        '
        'Panel5
        '
        resources.ApplyResources(Me.Panel5, "Panel5")
        Me.Panel5.Name = "Panel5"
        '
        'UltraLabel4
        '
        resources.ApplyResources(Appearance52, "Appearance52")
        resources.ApplyResources(Appearance52.FontData, "Appearance52.FontData")
        Appearance52.ForceApplyResources = "FontData|"
        Me.UltraLabel4.Appearance = Appearance52
        resources.ApplyResources(Me.UltraLabel4, "UltraLabel4")
        Me.UltraLabel4.Name = "UltraLabel4"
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
        Me.Panel2.Controls.Add(Me.UltraLabel19)
        Me.Panel2.Controls.Add(Me.lblDetailFullName)
        Me.Panel2.Controls.Add(Me.UltraLabel2)
        Me.Panel2.Controls.Add(Me.lblOrderNum)
        Me.Panel2.Controls.Add(Me.UltraLabel3)
        resources.ApplyResources(Me.Panel2, "Panel2")
        Me.Panel2.Name = "Panel2"
        '
        'lblCustName
        '
        resources.ApplyResources(Appearance53, "Appearance53")
        resources.ApplyResources(Appearance53.FontData, "Appearance53.FontData")
        Appearance53.ForceApplyResources = "FontData|"
        Me.lblCustName.Appearance = Appearance53
        resources.ApplyResources(Me.lblCustName, "lblCustName")
        Me.lblCustName.Name = "lblCustName"
        '
        'UltraLabel5
        '
        resources.ApplyResources(Appearance54, "Appearance54")
        resources.ApplyResources(Appearance54.FontData, "Appearance54.FontData")
        Appearance54.ForceApplyResources = "FontData|"
        Me.UltraLabel5.Appearance = Appearance54
        resources.ApplyResources(Me.UltraLabel5, "UltraLabel5")
        Me.UltraLabel5.Name = "UltraLabel5"
        '
        'lblClasses
        '
        resources.ApplyResources(Appearance55, "Appearance55")
        resources.ApplyResources(Appearance55.FontData, "Appearance55.FontData")
        Appearance55.ForceApplyResources = "FontData|"
        Me.lblClasses.Appearance = Appearance55
        resources.ApplyResources(Me.lblClasses, "lblClasses")
        Me.lblClasses.Name = "lblClasses"
        '
        'UltraLabel19
        '
        resources.ApplyResources(Appearance60, "Appearance60")
        resources.ApplyResources(Appearance60.FontData, "Appearance60.FontData")
        Appearance60.ForceApplyResources = "FontData|"
        Me.UltraLabel19.Appearance = Appearance60
        resources.ApplyResources(Me.UltraLabel19, "UltraLabel19")
        Me.UltraLabel19.Name = "UltraLabel19"
        '
        'lblDetailFullName
        '
        resources.ApplyResources(Appearance61, "Appearance61")
        resources.ApplyResources(Appearance61.FontData, "Appearance61.FontData")
        Appearance61.ForceApplyResources = "FontData|"
        Me.lblDetailFullName.Appearance = Appearance61
        resources.ApplyResources(Me.lblDetailFullName, "lblDetailFullName")
        Me.lblDetailFullName.Name = "lblDetailFullName"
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
        'lblOrderNum
        '
        resources.ApplyResources(Appearance63, "Appearance63")
        resources.ApplyResources(Appearance63.FontData, "Appearance63.FontData")
        Appearance63.ForceApplyResources = "FontData|"
        Me.lblOrderNum.Appearance = Appearance63
        resources.ApplyResources(Me.lblOrderNum, "lblOrderNum")
        Me.lblOrderNum.Name = "lblOrderNum"
        '
        'UltraLabel3
        '
        resources.ApplyResources(Appearance64, "Appearance64")
        resources.ApplyResources(Appearance64.FontData, "Appearance64.FontData")
        Appearance64.ForceApplyResources = "FontData|"
        Me.UltraLabel3.Appearance = Appearance64
        resources.ApplyResources(Me.UltraLabel3, "UltraLabel3")
        Me.UltraLabel3.Name = "UltraLabel3"
        '
        'Panel18
        '
        Me.Panel18.Controls.Add(Me.UltraLabel17)
        resources.ApplyResources(Me.Panel18, "Panel18")
        Me.Panel18.Name = "Panel18"
        '
        'UltraLabel17
        '
        resources.ApplyResources(Appearance75, "Appearance75")
        resources.ApplyResources(Appearance75.FontData, "Appearance75.FontData")
        Appearance75.ForceApplyResources = "FontData|"
        Me.UltraLabel17.Appearance = Appearance75
        resources.ApplyResources(Me.UltraLabel17, "UltraLabel17")
        Me.UltraLabel17.Name = "UltraLabel17"
        '
        '_frmTherapyLaser_Toolbars_Dock_Area_Left
        '
        Me._frmTherapyLaser_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmTherapyLaser_Toolbars_Dock_Area_Left.BackColor = System.Drawing.Color.WhiteSmoke
        Me._frmTherapyLaser_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._frmTherapyLaser_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmTherapyLaser_Toolbars_Dock_Area_Left, "_frmTherapyLaser_Toolbars_Dock_Area_Left")
        Me._frmTherapyLaser_Toolbars_Dock_Area_Left.Name = "_frmTherapyLaser_Toolbars_Dock_Area_Left"
        Me._frmTherapyLaser_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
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
        Appearance76.BackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(225, Byte), Integer))
        resources.ApplyResources(Appearance76.FontData, "Appearance76.FontData")
        resources.ApplyResources(Appearance76, "Appearance76")
        Appearance76.ForceApplyResources = "FontData|"
        UltraToolbar1.Settings.Appearance = Appearance76
        resources.ApplyResources(UltraToolbar1, "UltraToolbar1")
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
        Appearance77.Image = CType(resources.GetObject("Appearance77.Image"), Object)
        resources.ApplyResources(Appearance77.FontData, "Appearance77.FontData")
        resources.ApplyResources(Appearance77, "Appearance77")
        Appearance77.ForceApplyResources = "FontData|"
        ButtonTool3.SharedPropsInternal.AppearancesSmall.Appearance = Appearance77
        resources.ApplyResources(ButtonTool3.SharedPropsInternal, "ButtonTool3.SharedPropsInternal")
        ButtonTool3.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool3.ForceApplyResources = "SharedPropsInternal"
        Appearance78.Image = CType(resources.GetObject("Appearance78.Image"), Object)
        resources.ApplyResources(Appearance78.FontData, "Appearance78.FontData")
        resources.ApplyResources(Appearance78, "Appearance78")
        Appearance78.ForceApplyResources = "FontData|"
        ButtonTool4.SharedPropsInternal.AppearancesSmall.Appearance = Appearance78
        resources.ApplyResources(ButtonTool4.SharedPropsInternal, "ButtonTool4.SharedPropsInternal")
        ButtonTool4.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool4.ForceApplyResources = "SharedPropsInternal"
        Appearance79.Image = Global.Clinic13.My.Resources.Resources.TaskDialog
        resources.ApplyResources(Appearance79.FontData, "Appearance79.FontData")
        resources.ApplyResources(Appearance79, "Appearance79")
        Appearance79.ForceApplyResources = "FontData|"
        ButtonTool6.SharedPropsInternal.AppearancesSmall.Appearance = Appearance79
        resources.ApplyResources(ButtonTool6.SharedPropsInternal, "ButtonTool6.SharedPropsInternal")
        ButtonTool6.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool6.ForceApplyResources = "SharedPropsInternal"
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool3, ButtonTool4, ButtonTool6})
        '
        '_frmTherapyLaser_Toolbars_Dock_Area_Right
        '
        Me._frmTherapyLaser_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmTherapyLaser_Toolbars_Dock_Area_Right.BackColor = System.Drawing.Color.WhiteSmoke
        Me._frmTherapyLaser_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._frmTherapyLaser_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmTherapyLaser_Toolbars_Dock_Area_Right, "_frmTherapyLaser_Toolbars_Dock_Area_Right")
        Me._frmTherapyLaser_Toolbars_Dock_Area_Right.Name = "_frmTherapyLaser_Toolbars_Dock_Area_Right"
        Me._frmTherapyLaser_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmTherapyLaser_Toolbars_Dock_Area_Top
        '
        Me._frmTherapyLaser_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmTherapyLaser_Toolbars_Dock_Area_Top.BackColor = System.Drawing.Color.WhiteSmoke
        Me._frmTherapyLaser_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._frmTherapyLaser_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmTherapyLaser_Toolbars_Dock_Area_Top, "_frmTherapyLaser_Toolbars_Dock_Area_Top")
        Me._frmTherapyLaser_Toolbars_Dock_Area_Top.Name = "_frmTherapyLaser_Toolbars_Dock_Area_Top"
        Me._frmTherapyLaser_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmTherapyLaser_Toolbars_Dock_Area_Bottom
        '
        Me._frmTherapyLaser_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmTherapyLaser_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.Color.WhiteSmoke
        Me._frmTherapyLaser_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._frmTherapyLaser_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmTherapyLaser_Toolbars_Dock_Area_Bottom, "_frmTherapyLaser_Toolbars_Dock_Area_Bottom")
        Me._frmTherapyLaser_Toolbars_Dock_Area_Bottom.Name = "_frmTherapyLaser_Toolbars_Dock_Area_Bottom"
        Me._frmTherapyLaser_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'bwLoadItems
        '
        '
        'bwLoadHeader
        '
        '
        'bwComments
        '
        '
        'bwLoadHealDetail
        '
        '
        'bwUpdateItem
        '
        '
        'frmTherapyLaser
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.WhiteSmoke
        Me.Controls.Add(Me.frmTherapyLaser_Fill_Panel)
        Me.Controls.Add(Me._frmTherapyLaser_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._frmTherapyLaser_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._frmTherapyLaser_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me._frmTherapyLaser_Toolbars_Dock_Area_Top)
        Me.Name = "frmTherapyLaser"
        Me.ShowIcon = False
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.frmTherapyLaser_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.frmTherapyLaser_Fill_Panel.ResumeLayout(False)
        Me.pnlGrid.ResumeLayout(False)
        CType(Me.grdResult, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraCalcManager1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsLogs, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlDetail.ResumeLayout(False)
        Me.tpnlDetail.ResumeLayout(False)
        Me.tpnlDetail.PerformLayout()
        CType(Me.txtEnergy, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cbxDoctor, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cbxOperator, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCommentAdd, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtpCreateDate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtResponse, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel15.ResumeLayout(False)
        Me.Panel12.ResumeLayout(False)
        Me.pnlClosing.ResumeLayout(False)
        CType(Me.cboIsClosed, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel13.ResumeLayout(False)
        CType(Me.txtSkinType, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel11.ResumeLayout(False)
        Me.Panel3.ResumeLayout(False)
        Me.Panel16.ResumeLayout(False)
        CType(Me.txtComment, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel20.ResumeLayout(False)
        Me.Panel17.ResumeLayout(False)
        Me.pnlOtherTherapy.ResumeLayout(False)
        CType(Me.txtCommentOtherTherapy, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel10.ResumeLayout(False)
        Me.pnlCommentDisease.ResumeLayout(False)
        CType(Me.txtCommentDisease, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel7.ResumeLayout(False)
        Me.Panel9.ResumeLayout(False)
        Me.Panel8.ResumeLayout(False)
        Me.Panel6.ResumeLayout(False)
        Me.Panel4.ResumeLayout(False)
        Me.pnlCommentReact.ResumeLayout(False)
        CType(Me.txtCommentReact, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        Me.Panel18.ResumeLayout(False)
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

End Sub
    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents frmTherapyLaser_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents _frmTherapyLaser_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmTherapyLaser_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmTherapyLaser_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmTherapyLaser_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents lblOrderNum As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel3 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents lblDetailFullName As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel5 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents lblCustName As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel4 As System.Windows.Forms.Panel
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel4 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents rbnYesReact As System.Windows.Forms.RadioButton
    Friend WithEvents pnlCommentReact As System.Windows.Forms.Panel
    Friend WithEvents txtCommentReact As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents lblCommentReact As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents rbnNoReact As System.Windows.Forms.RadioButton
    Friend WithEvents Panel5 As System.Windows.Forms.Panel
    Friend WithEvents Panel6 As System.Windows.Forms.Panel
    Friend WithEvents rbnNoSun As System.Windows.Forms.RadioButton
    Friend WithEvents rbnYesSun As System.Windows.Forms.RadioButton
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel8 As System.Windows.Forms.Panel
    Friend WithEvents Panel7 As System.Windows.Forms.Panel
    Friend WithEvents Panel9 As System.Windows.Forms.Panel
    Friend WithEvents rbnSkinLevel3 As System.Windows.Forms.RadioButton
    Friend WithEvents rbnSkinLevel2 As System.Windows.Forms.RadioButton
    Friend WithEvents rbnSkinLevel1 As System.Windows.Forms.RadioButton
    Friend WithEvents UltraLabel6 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel10 As System.Windows.Forms.Panel
    Friend WithEvents rbnNoDisease As System.Windows.Forms.RadioButton
    Friend WithEvents rbnYesDisease As System.Windows.Forms.RadioButton
    Friend WithEvents UltraLabel7 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents pnlCommentDisease As System.Windows.Forms.Panel
    Friend WithEvents txtCommentDisease As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents Panel11 As System.Windows.Forms.Panel
    Friend WithEvents Panel12 As System.Windows.Forms.Panel
    Friend WithEvents Panel13 As System.Windows.Forms.Panel
    Friend WithEvents txtSkinType As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel9 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents dsLogs As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents Panel14 As System.Windows.Forms.Panel
    Friend WithEvents btnAdd As Infragistics.Win.Misc.UltraButton
    Friend WithEvents pnlGrid As System.Windows.Forms.Panel
    Friend WithEvents grdResult As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents Panel16 As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel10 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtComment As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents Panel17 As System.Windows.Forms.Panel
    Friend WithEvents rbnNoOtherTherapy As System.Windows.Forms.RadioButton
    Friend WithEvents pnlOtherTherapy As System.Windows.Forms.Panel
    Friend WithEvents txtCommentOtherTherapy As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents rbnYesOtherTherapy As System.Windows.Forms.RadioButton
    Friend WithEvents UltraLabel11 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents AddSplitter As Infragistics.Win.Misc.UltraSplitter
    Friend WithEvents pnlDetail As System.Windows.Forms.Panel
    Friend WithEvents tpnlDetail As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents Panel15 As System.Windows.Forms.Panel
    Friend WithEvents btnCancel As Infragistics.Win.Misc.UltraButton
    Friend WithEvents btnUpdate As Infragistics.Win.Misc.UltraButton
    Friend WithEvents UltraLabel12 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents lblDate As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel13 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel14 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel15 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel16 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtCommentAdd As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents dtpCreateDate As Infragistics.Win.UltraWinEditors.UltraDateTimeEditor
    Friend WithEvents cbxDoctor As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents cbxOperator As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents Panel18 As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel17 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents lblClasses As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel19 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel8 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtResponse As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents btnRemove As Infragistics.Win.Misc.UltraButton
    Friend WithEvents Panel20 As System.Windows.Forms.Panel
    Friend WithEvents btnCommentAfterOperate As Infragistics.Win.Misc.UltraButton
    Friend WithEvents pnlClosing As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel18 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents cboIsClosed As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents lblCloseEmpTitle As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents lblClosedEmpName As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel20 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents lblClosedDate As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents btnPhoto As ucButtonCustImages
    Friend WithEvents UltraCalcManager1 As Infragistics.Win.UltraWinCalcManager.UltraCalcManager
    Friend WithEvents txtEnergy As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents bwLoadItems As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwLoadHeader As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwComments As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwLoadOrder As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwLoadHealDetail As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwUpdateItem As System.ComponentModel.BackgroundWorker
End Class
