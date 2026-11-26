<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmTherapyMicro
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
        Me.components = New System.ComponentModel.Container
        Dim Appearance38 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
        Dim UltraGridColumn1 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pkey")
        Dim UltraGridColumn2 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pkey_micro")
        Dim UltraGridColumn3 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("operate_status")
        Dim UltraGridColumn4 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("measure_date")
        Dim UltraGridColumn5 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("weight")
        Dim UltraGridColumn6 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("body_fat")
        Dim UltraGridColumn7 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("blood_pressure")
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance18 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim UltraGridColumn8 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pulse")
        Dim Appearance19 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance20 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim UltraGridColumn9 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("healthy_status")
        Dim UltraGridColumn10 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("log_measure")
        Dim UltraGridBand2 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("log_measure", 0)
        Dim UltraGridColumn11 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pkey")
        Dim UltraGridColumn12 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pkey_log")
        Dim UltraGridColumn13 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("part")
        Dim UltraGridColumn14 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("measure_loc")
        Dim UltraGridColumn15 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("left_status")
        Dim UltraGridColumn16 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("right_status")
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim UltraDataBand1 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("log_measure")
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey_log")
        Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("part")
        Dim UltraDataColumn4 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("measure_loc")
        Dim UltraDataColumn5 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("left_status")
        Dim UltraDataColumn6 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("right_status")
        Dim UltraDataColumn7 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn8 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey_micro")
        Dim UltraDataColumn9 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("operate_status")
        Dim UltraDataColumn10 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("measure_date")
        Dim UltraDataColumn11 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("weight")
        Dim UltraDataColumn12 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("body_fat")
        Dim UltraDataColumn13 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("blood_pressure")
        Dim UltraDataColumn14 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pulse")
        Dim UltraDataColumn15 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("healthy_status")
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim ValueListItem1 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem
        Dim ValueListItem2 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem
        Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance10 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance28 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance29 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance33 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance34 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance35 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance36 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance37 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance43 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("UltraToolbar1")
        Dim ButtonTool5 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuModify")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuClose")
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuClose")
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim ButtonTool8 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuAdd")
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmTherapyMicro))
        Dim ButtonTool9 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuModify")
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim ButtonTool10 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuDelete")
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Me.frmLaserTreatRecords_Fill_Panel = New Infragistics.Win.Misc.UltraPanel
        Me.grdResult = New Infragistics.Win.UltraWinGrid.UltraGrid
        Me.UltraCalcManager1 = New Infragistics.Win.UltraWinCalcManager.UltraCalcManager(Me.components)
        Me.dsMicro = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.Panel9 = New System.Windows.Forms.Panel
        Me.pnlClosing = New System.Windows.Forms.Panel
        Me.UltraLabel15 = New Infragistics.Win.Misc.UltraLabel
        Me.cboIsClosed = New Infragistics.Win.UltraWinEditors.UltraComboEditor
        Me.UltraLabel16 = New Infragistics.Win.Misc.UltraLabel
        Me.lblClosedDate = New Infragistics.Win.Misc.UltraLabel
        Me.lblCloseEmpTitle = New Infragistics.Win.Misc.UltraLabel
        Me.lblClosedEmpName = New Infragistics.Win.Misc.UltraLabel
        Me.btnCommentAfterOperate = New Infragistics.Win.Misc.UltraButton
        Me.btnRemoveLog = New Infragistics.Win.Misc.UltraButton
        Me.btnAddLog = New Infragistics.Win.Misc.UltraButton
        Me.Panel3 = New System.Windows.Forms.Panel
        Me.pnlPeople = New System.Windows.Forms.Panel
        Me.UltraSplitter1 = New Infragistics.Win.Misc.UltraSplitter
        Me.pnlOperate = New System.Windows.Forms.Panel
        Me.txtRemarks = New Infragistics.Win.UltraWinEditors.UltraTextEditor
        Me.UltraLabel14 = New Infragistics.Win.Misc.UltraLabel
        Me.Panel2 = New System.Windows.Forms.Panel
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.txtHeight = New Infragistics.Win.UltraWinEditors.UltraTextEditor
        Me.UltraLabel6 = New Infragistics.Win.Misc.UltraLabel
        Me.txtAge = New Infragistics.Win.UltraWinEditors.UltraTextEditor
        Me.UltraLabel5 = New Infragistics.Win.Misc.UltraLabel
        Me.txtBirthday = New Infragistics.Win.UltraWinEditors.UltraTextEditor
        Me.UltraLabel4 = New Infragistics.Win.Misc.UltraLabel
        Me.txtGender = New Infragistics.Win.UltraWinEditors.UltraTextEditor
        Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel
        Me.txtName = New Infragistics.Win.UltraWinEditors.UltraTextEditor
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel
        Me.lblTitle = New Infragistics.Win.Misc.UltraLabel
        Me._frmLaserTreatRecords_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me._frmLaserTreatRecords_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
        Me._frmLaserTreatRecords_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
        Me._frmLaserTreatRecords_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
        Me.UltraTextEditor1 = New Infragistics.Win.UltraWinEditors.UltraTextEditor
        Me.UltraTextEditor2 = New Infragistics.Win.UltraWinEditors.UltraTextEditor
        Me.btnPhoto = New Clinic.ucButtonCustImages
        Me.frmLaserTreatRecords_Fill_Panel.ClientArea.SuspendLayout()
        Me.frmLaserTreatRecords_Fill_Panel.SuspendLayout()
        CType(Me.grdResult, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraCalcManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsMicro, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel9.SuspendLayout()
        Me.pnlClosing.SuspendLayout()
        CType(Me.cboIsClosed, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel3.SuspendLayout()
        Me.pnlPeople.SuspendLayout()
        Me.pnlOperate.SuspendLayout()
        CType(Me.txtRemarks, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        Me.Panel1.SuspendLayout()
        CType(Me.txtHeight, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtAge, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtBirthday, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtGender, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraTextEditor1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraTextEditor2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'frmLaserTreatRecords_Fill_Panel
        '
        '
        'frmLaserTreatRecords_Fill_Panel.ClientArea
        '
        Me.frmLaserTreatRecords_Fill_Panel.ClientArea.Controls.Add(Me.grdResult)
        Me.frmLaserTreatRecords_Fill_Panel.ClientArea.Controls.Add(Me.Panel9)
        Me.frmLaserTreatRecords_Fill_Panel.ClientArea.Controls.Add(Me.Panel3)
        Me.frmLaserTreatRecords_Fill_Panel.ClientArea.Controls.Add(Me.Panel2)
        Me.frmLaserTreatRecords_Fill_Panel.ClientArea.Controls.Add(Me.lblTitle)
        Me.frmLaserTreatRecords_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        Me.frmLaserTreatRecords_Fill_Panel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.frmLaserTreatRecords_Fill_Panel.Location = New System.Drawing.Point(0, 29)
        Me.frmLaserTreatRecords_Fill_Panel.Name = "frmLaserTreatRecords_Fill_Panel"
        Me.frmLaserTreatRecords_Fill_Panel.Size = New System.Drawing.Size(1017, 431)
        Me.frmLaserTreatRecords_Fill_Panel.TabIndex = 0
        '
        'grdResult
        '
        Me.grdResult.CalcManager = Me.UltraCalcManager1
        Me.grdResult.DataMember = Nothing
        Me.grdResult.DataSource = Me.dsMicro
        Appearance38.BackColor = System.Drawing.Color.White
        Appearance38.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Appearance38.BackGradientStyle = Infragistics.Win.GradientStyle.ForwardDiagonal
        Me.grdResult.DisplayLayout.Appearance = Appearance38
        UltraGridColumn1.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn1.Header.VisiblePosition = 0
        UltraGridColumn1.Hidden = True
        UltraGridColumn2.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn2.Header.VisiblePosition = 1
        UltraGridColumn2.Hidden = True
        UltraGridColumn3.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn3.Header.Caption = "測量點"
        UltraGridColumn3.Header.VisiblePosition = 2
        UltraGridColumn4.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn4.Header.Caption = "測試日期"
        UltraGridColumn4.Header.VisiblePosition = 3
        UltraGridColumn4.Width = 129
        UltraGridColumn5.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn5.Header.Caption = "體重"
        UltraGridColumn5.Header.VisiblePosition = 4
        UltraGridColumn5.Width = 120
        UltraGridColumn6.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn6.Header.Caption = "體脂"
        UltraGridColumn6.Header.VisiblePosition = 5
        UltraGridColumn6.Width = 120
        UltraGridColumn7.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance11.TextHAlignAsString = "Left"
        UltraGridColumn7.CellAppearance = Appearance11
        Appearance18.TextHAlignAsString = "Left"
        UltraGridColumn7.Header.Appearance = Appearance18
        UltraGridColumn7.Header.Caption = "血壓"
        UltraGridColumn7.Header.VisiblePosition = 6
        UltraGridColumn8.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance19.TextHAlignAsString = "Left"
        UltraGridColumn8.CellAppearance = Appearance19
        Appearance20.TextHAlignAsString = "Left"
        UltraGridColumn8.Header.Appearance = Appearance20
        UltraGridColumn8.Header.Caption = "脈搏"
        UltraGridColumn8.Header.VisiblePosition = 7
        UltraGridColumn9.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn9.Header.Caption = "血氧"
        UltraGridColumn9.Header.VisiblePosition = 8
        UltraGridColumn9.Width = 267
        UltraGridColumn10.Header.VisiblePosition = 9
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn1, UltraGridColumn2, UltraGridColumn3, UltraGridColumn4, UltraGridColumn5, UltraGridColumn6, UltraGridColumn7, UltraGridColumn8, UltraGridColumn9, UltraGridColumn10})
        UltraGridBand1.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        UltraGridBand1.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        UltraGridBand1.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[True]
        UltraGridBand1.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
        UltraGridColumn11.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn11.Header.VisiblePosition = 0
        UltraGridColumn11.Hidden = True
        UltraGridColumn12.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn12.Header.VisiblePosition = 1
        UltraGridColumn12.Hidden = True
        UltraGridColumn13.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn13.Header.Caption = "部位"
        UltraGridColumn13.Header.VisiblePosition = 2
        UltraGridColumn13.Width = 174
        UltraGridColumn14.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn14.Header.Caption = "測量位置"
        UltraGridColumn14.Header.VisiblePosition = 3
        UltraGridColumn14.Width = 176
        UltraGridColumn15.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn15.Header.Caption = "(左) 測量結果"
        UltraGridColumn15.Header.VisiblePosition = 4
        UltraGridColumn15.Width = 188
        UltraGridColumn16.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn16.Header.Caption = "(右) 測量結果"
        UltraGridColumn16.Header.VisiblePosition = 5
        UltraGridColumn16.Width = 211
        UltraGridBand2.Columns.AddRange(New Object() {UltraGridColumn11, UltraGridColumn12, UltraGridColumn13, UltraGridColumn14, UltraGridColumn15, UltraGridColumn16})
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand2)
        Me.grdResult.DisplayLayout.InterBandSpacing = 10
        Appearance12.BackColor = System.Drawing.Color.Transparent
        Me.grdResult.DisplayLayout.Override.CardAreaAppearance = Appearance12
        Appearance13.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(249, Byte), Integer))
        Appearance13.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Appearance13.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance13.ForeColor = System.Drawing.Color.Black
        Appearance13.TextHAlignAsString = "Left"
        Appearance13.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        Me.grdResult.DisplayLayout.Override.HeaderAppearance = Appearance13
        Appearance14.BorderColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Me.grdResult.DisplayLayout.Override.RowAppearance = Appearance14
        Appearance15.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(249, Byte), Integer))
        Appearance15.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Appearance15.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Me.grdResult.DisplayLayout.Override.RowSelectorAppearance = Appearance15
        Me.grdResult.DisplayLayout.Override.RowSelectorWidth = 12
        Me.grdResult.DisplayLayout.Override.RowSpacingBefore = 2
        Appearance16.BackColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Appearance16.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(249, Byte), Integer))
        Appearance16.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance16.ForeColor = System.Drawing.Color.Black
        Me.grdResult.DisplayLayout.Override.SelectedRowAppearance = Appearance16
        Me.grdResult.DisplayLayout.RowConnectorColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Me.grdResult.DisplayLayout.RowConnectorStyle = Infragistics.Win.UltraWinGrid.RowConnectorStyle.Solid
        Me.grdResult.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdResult.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.grdResult.Location = New System.Drawing.Point(0, 231)
        Me.grdResult.Name = "grdResult"
        Me.grdResult.Size = New System.Drawing.Size(1017, 200)
        Me.grdResult.TabIndex = 4
        '
        'UltraCalcManager1
        '
        Me.UltraCalcManager1.ContainingControl = Me
        '
        'dsMicro
        '
        UltraDataColumn1.DataType = GetType(System.Guid)
        UltraDataColumn2.DataType = GetType(System.Guid)
        UltraDataBand1.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3, UltraDataColumn4, UltraDataColumn5, UltraDataColumn6})
        Me.dsMicro.Band.ChildBands.AddRange(New Object() {UltraDataBand1})
        UltraDataColumn7.DataType = GetType(System.Guid)
        UltraDataColumn8.DataType = GetType(System.Guid)
        UltraDataColumn10.DataType = GetType(Date)
        UltraDataColumn13.DataType = GetType(Double)
        UltraDataColumn14.DataType = GetType(Integer)
        Me.dsMicro.Band.Columns.AddRange(New Object() {UltraDataColumn7, UltraDataColumn8, UltraDataColumn9, UltraDataColumn10, UltraDataColumn11, UltraDataColumn12, UltraDataColumn13, UltraDataColumn14, UltraDataColumn15})
        '
        'Panel9
        '
        Me.Panel9.Controls.Add(Me.btnPhoto)
        Me.Panel9.Controls.Add(Me.pnlClosing)
        Me.Panel9.Controls.Add(Me.btnCommentAfterOperate)
        Me.Panel9.Controls.Add(Me.btnRemoveLog)
        Me.Panel9.Controls.Add(Me.btnAddLog)
        Me.Panel9.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel9.Location = New System.Drawing.Point(0, 205)
        Me.Panel9.Name = "Panel9"
        Me.Panel9.Size = New System.Drawing.Size(1017, 26)
        Me.Panel9.TabIndex = 6
        '
        'pnlClosing
        '
        Me.pnlClosing.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
        Me.pnlClosing.Controls.Add(Me.UltraLabel15)
        Me.pnlClosing.Controls.Add(Me.cboIsClosed)
        Me.pnlClosing.Controls.Add(Me.UltraLabel16)
        Me.pnlClosing.Controls.Add(Me.lblClosedDate)
        Me.pnlClosing.Controls.Add(Me.lblCloseEmpTitle)
        Me.pnlClosing.Controls.Add(Me.lblClosedEmpName)
        Me.pnlClosing.Dock = System.Windows.Forms.DockStyle.Right
        Me.pnlClosing.Location = New System.Drawing.Point(357, 0)
        Me.pnlClosing.Name = "pnlClosing"
        Me.pnlClosing.Size = New System.Drawing.Size(533, 26)
        Me.pnlClosing.TabIndex = 17
        '
        'UltraLabel15
        '
        Appearance1.TextHAlignAsString = "Center"
        Appearance1.TextVAlignAsString = "Middle"
        Me.UltraLabel15.Appearance = Appearance1
        Me.UltraLabel15.Dock = System.Windows.Forms.DockStyle.Right
        Me.UltraLabel15.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!)
        Me.UltraLabel15.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel15.Name = "UltraLabel15"
        Me.UltraLabel15.Size = New System.Drawing.Size(70, 26)
        Me.UltraLabel15.TabIndex = 1
        Me.UltraLabel15.Text = "狀態"
        '
        'cboIsClosed
        '
        Me.cboIsClosed.AutoSize = False
        Me.cboIsClosed.Dock = System.Windows.Forms.DockStyle.Right
        Me.cboIsClosed.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cboIsClosed.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        ValueListItem1.DataValue = True
        ValueListItem1.DisplayText = "已完成"
        ValueListItem2.DataValue = False
        ValueListItem2.DisplayText = "進行中"
        Me.cboIsClosed.Items.AddRange(New Infragistics.Win.ValueListItem() {ValueListItem1, ValueListItem2})
        Me.cboIsClosed.Location = New System.Drawing.Point(70, 0)
        Me.cboIsClosed.Name = "cboIsClosed"
        Me.cboIsClosed.Size = New System.Drawing.Size(96, 26)
        Me.cboIsClosed.TabIndex = 5
        '
        'UltraLabel16
        '
        Appearance7.TextHAlignAsString = "Right"
        Appearance7.TextVAlignAsString = "Middle"
        Me.UltraLabel16.Appearance = Appearance7
        Me.UltraLabel16.Dock = System.Windows.Forms.DockStyle.Right
        Me.UltraLabel16.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UltraLabel16.Location = New System.Drawing.Point(166, 0)
        Me.UltraLabel16.Name = "UltraLabel16"
        Me.UltraLabel16.Size = New System.Drawing.Size(95, 26)
        Me.UltraLabel16.TabIndex = 2
        Me.UltraLabel16.Text = "完成日期:"
        '
        'lblClosedDate
        '
        Appearance8.TextHAlignAsString = "Left"
        Appearance8.TextVAlignAsString = "Middle"
        Me.lblClosedDate.Appearance = Appearance8
        Me.lblClosedDate.Dock = System.Windows.Forms.DockStyle.Right
        Me.lblClosedDate.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle))
        Me.lblClosedDate.Location = New System.Drawing.Point(261, 0)
        Me.lblClosedDate.Name = "lblClosedDate"
        Me.lblClosedDate.Size = New System.Drawing.Size(95, 26)
        Me.lblClosedDate.TabIndex = 3
        '
        'lblCloseEmpTitle
        '
        Appearance9.TextHAlignAsString = "Right"
        Appearance9.TextVAlignAsString = "Middle"
        Me.lblCloseEmpTitle.Appearance = Appearance9
        Me.lblCloseEmpTitle.Dock = System.Windows.Forms.DockStyle.Right
        Me.lblCloseEmpTitle.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCloseEmpTitle.Location = New System.Drawing.Point(356, 0)
        Me.lblCloseEmpTitle.Name = "lblCloseEmpTitle"
        Me.lblCloseEmpTitle.Size = New System.Drawing.Size(94, 26)
        Me.lblCloseEmpTitle.TabIndex = 0
        Me.lblCloseEmpTitle.Text = "結案人員:"
        '
        'lblClosedEmpName
        '
        Appearance10.TextHAlignAsString = "Left"
        Appearance10.TextVAlignAsString = "Middle"
        Me.lblClosedEmpName.Appearance = Appearance10
        Me.lblClosedEmpName.Dock = System.Windows.Forms.DockStyle.Right
        Me.lblClosedEmpName.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle))
        Me.lblClosedEmpName.Location = New System.Drawing.Point(450, 0)
        Me.lblClosedEmpName.Name = "lblClosedEmpName"
        Me.lblClosedEmpName.Size = New System.Drawing.Size(83, 26)
        Me.lblClosedEmpName.TabIndex = 4
        '
        'btnCommentAfterOperate
        '
        Appearance17.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Appearance17.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Appearance17.Image = Global.Clinic.My.Resources.Resources.Accountant_Edit
        Appearance17.TextHAlignAsString = "Center"
        Me.btnCommentAfterOperate.Appearance = Appearance17
        Me.btnCommentAfterOperate.ButtonStyle = Infragistics.Win.UIElementButtonStyle.Popup
        Me.btnCommentAfterOperate.Dock = System.Windows.Forms.DockStyle.Right
        Me.btnCommentAfterOperate.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCommentAfterOperate.Location = New System.Drawing.Point(890, 0)
        Me.btnCommentAfterOperate.Name = "btnCommentAfterOperate"
        Me.btnCommentAfterOperate.Size = New System.Drawing.Size(127, 26)
        Me.btnCommentAfterOperate.TabIndex = 13
        Me.btnCommentAfterOperate.Text = "術後追蹤 (0)"
        '
        'btnRemoveLog
        '
        Me.btnRemoveLog.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnRemoveLog.Enabled = False
        Me.btnRemoveLog.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRemoveLog.Location = New System.Drawing.Point(109, 0)
        Me.btnRemoveLog.Name = "btnRemoveLog"
        Me.btnRemoveLog.Size = New System.Drawing.Size(109, 26)
        Me.btnRemoveLog.TabIndex = 1
        Me.btnRemoveLog.Text = "移除記錄表"
        '
        'btnAddLog
        '
        Me.btnAddLog.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnAddLog.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAddLog.Location = New System.Drawing.Point(0, 0)
        Me.btnAddLog.Name = "btnAddLog"
        Me.btnAddLog.Size = New System.Drawing.Size(109, 26)
        Me.btnAddLog.TabIndex = 0
        Me.btnAddLog.Text = "新增記錄表"
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.pnlPeople)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel3.Location = New System.Drawing.Point(0, 62)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(1017, 143)
        Me.Panel3.TabIndex = 5
        '
        'pnlPeople
        '
        Me.pnlPeople.Controls.Add(Me.UltraSplitter1)
        Me.pnlPeople.Controls.Add(Me.pnlOperate)
        Me.pnlPeople.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlPeople.Location = New System.Drawing.Point(0, 0)
        Me.pnlPeople.Name = "pnlPeople"
        Me.pnlPeople.Size = New System.Drawing.Size(1017, 111)
        Me.pnlPeople.TabIndex = 0
        '
        'UltraSplitter1
        '
        Me.UltraSplitter1.BackColor = System.Drawing.SystemColors.Control
        Me.UltraSplitter1.Dock = System.Windows.Forms.DockStyle.Right
        Me.UltraSplitter1.Location = New System.Drawing.Point(1011, 0)
        Me.UltraSplitter1.Name = "UltraSplitter1"
        Me.UltraSplitter1.RestoreExtent = 2147483647
        Me.UltraSplitter1.Size = New System.Drawing.Size(6, 111)
        Me.UltraSplitter1.TabIndex = 7
        '
        'pnlOperate
        '
        Me.pnlOperate.Controls.Add(Me.txtRemarks)
        Me.pnlOperate.Controls.Add(Me.UltraLabel14)
        Me.pnlOperate.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlOperate.Location = New System.Drawing.Point(0, 0)
        Me.pnlOperate.Name = "pnlOperate"
        Me.pnlOperate.Size = New System.Drawing.Size(1017, 111)
        Me.pnlOperate.TabIndex = 4
        '
        'txtRemarks
        '
        Me.txtRemarks.AcceptsReturn = True
        Appearance28.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
        Me.txtRemarks.Appearance = Appearance28
        Me.txtRemarks.AutoSize = False
        Me.txtRemarks.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
        Me.txtRemarks.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtRemarks.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRemarks.Location = New System.Drawing.Point(23, 0)
        Me.txtRemarks.Multiline = True
        Me.txtRemarks.Name = "txtRemarks"
        Me.txtRemarks.Scrollbars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtRemarks.Size = New System.Drawing.Size(994, 111)
        Me.txtRemarks.TabIndex = 2
        '
        'UltraLabel14
        '
        Appearance29.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
        Appearance29.TextHAlignAsString = "Center"
        Appearance29.TextVAlignAsString = "Middle"
        Me.UltraLabel14.Appearance = Appearance29
        Me.UltraLabel14.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel14.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UltraLabel14.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel14.Name = "UltraLabel14"
        Me.UltraLabel14.Size = New System.Drawing.Size(23, 111)
        Me.UltraLabel14.TabIndex = 1
        Me.UltraLabel14.Text = "備註"
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.Panel1)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel2.Location = New System.Drawing.Point(0, 25)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(1017, 37)
        Me.Panel2.TabIndex = 3
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.txtHeight)
        Me.Panel1.Controls.Add(Me.UltraLabel6)
        Me.Panel1.Controls.Add(Me.txtAge)
        Me.Panel1.Controls.Add(Me.UltraLabel5)
        Me.Panel1.Controls.Add(Me.txtBirthday)
        Me.Panel1.Controls.Add(Me.UltraLabel4)
        Me.Panel1.Controls.Add(Me.txtGender)
        Me.Panel1.Controls.Add(Me.UltraLabel3)
        Me.Panel1.Controls.Add(Me.txtName)
        Me.Panel1.Controls.Add(Me.UltraLabel2)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel1.Location = New System.Drawing.Point(0, 8)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1017, 29)
        Me.Panel1.TabIndex = 3
        '
        'txtHeight
        '
        Me.txtHeight.AutoSize = False
        Me.txtHeight.Dock = System.Windows.Forms.DockStyle.Left
        Me.txtHeight.Enabled = False
        Me.txtHeight.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtHeight.Location = New System.Drawing.Point(631, 0)
        Me.txtHeight.Name = "txtHeight"
        Me.txtHeight.Size = New System.Drawing.Size(65, 29)
        Me.txtHeight.TabIndex = 9
        '
        'UltraLabel6
        '
        Appearance33.TextHAlignAsString = "Right"
        Appearance33.TextVAlignAsString = "Middle"
        Me.UltraLabel6.Appearance = Appearance33
        Me.UltraLabel6.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel6.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!)
        Me.UltraLabel6.Location = New System.Drawing.Point(569, 0)
        Me.UltraLabel6.Name = "UltraLabel6"
        Me.UltraLabel6.Size = New System.Drawing.Size(62, 29)
        Me.UltraLabel6.TabIndex = 8
        Me.UltraLabel6.Text = "身高:"
        '
        'txtAge
        '
        Me.txtAge.AutoSize = False
        Me.txtAge.Dock = System.Windows.Forms.DockStyle.Left
        Me.txtAge.Enabled = False
        Me.txtAge.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAge.Location = New System.Drawing.Point(525, 0)
        Me.txtAge.Name = "txtAge"
        Me.txtAge.Size = New System.Drawing.Size(44, 29)
        Me.txtAge.TabIndex = 7
        '
        'UltraLabel5
        '
        Appearance34.TextHAlignAsString = "Right"
        Appearance34.TextVAlignAsString = "Middle"
        Me.UltraLabel5.Appearance = Appearance34
        Me.UltraLabel5.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel5.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!)
        Me.UltraLabel5.Location = New System.Drawing.Point(463, 0)
        Me.UltraLabel5.Name = "UltraLabel5"
        Me.UltraLabel5.Size = New System.Drawing.Size(62, 29)
        Me.UltraLabel5.TabIndex = 6
        Me.UltraLabel5.Text = "年齡:"
        '
        'txtBirthday
        '
        Me.txtBirthday.AutoSize = False
        Me.txtBirthday.Dock = System.Windows.Forms.DockStyle.Left
        Me.txtBirthday.Enabled = False
        Me.txtBirthday.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBirthday.Location = New System.Drawing.Point(310, 0)
        Me.txtBirthday.Name = "txtBirthday"
        Me.txtBirthday.Size = New System.Drawing.Size(153, 29)
        Me.txtBirthday.TabIndex = 5
        '
        'UltraLabel4
        '
        Appearance35.TextHAlignAsString = "Right"
        Appearance35.TextVAlignAsString = "Middle"
        Me.UltraLabel4.Appearance = Appearance35
        Me.UltraLabel4.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel4.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!)
        Me.UltraLabel4.Location = New System.Drawing.Point(248, 0)
        Me.UltraLabel4.Name = "UltraLabel4"
        Me.UltraLabel4.Size = New System.Drawing.Size(62, 29)
        Me.UltraLabel4.TabIndex = 4
        Me.UltraLabel4.Text = "生日:"
        '
        'txtGender
        '
        Me.txtGender.AutoSize = False
        Me.txtGender.Dock = System.Windows.Forms.DockStyle.Left
        Me.txtGender.Enabled = False
        Me.txtGender.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtGender.Location = New System.Drawing.Point(204, 0)
        Me.txtGender.Name = "txtGender"
        Me.txtGender.Size = New System.Drawing.Size(44, 29)
        Me.txtGender.TabIndex = 3
        '
        'UltraLabel3
        '
        Appearance36.TextHAlignAsString = "Right"
        Appearance36.TextVAlignAsString = "Middle"
        Me.UltraLabel3.Appearance = Appearance36
        Me.UltraLabel3.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel3.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!)
        Me.UltraLabel3.Location = New System.Drawing.Point(142, 0)
        Me.UltraLabel3.Name = "UltraLabel3"
        Me.UltraLabel3.Size = New System.Drawing.Size(62, 29)
        Me.UltraLabel3.TabIndex = 2
        Me.UltraLabel3.Text = "性別:"
        '
        'txtName
        '
        Me.txtName.AutoSize = False
        Me.txtName.Dock = System.Windows.Forms.DockStyle.Left
        Me.txtName.Enabled = False
        Me.txtName.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtName.Location = New System.Drawing.Point(62, 0)
        Me.txtName.Name = "txtName"
        Me.txtName.Size = New System.Drawing.Size(80, 29)
        Me.txtName.TabIndex = 1
        '
        'UltraLabel2
        '
        Appearance37.TextHAlignAsString = "Right"
        Appearance37.TextVAlignAsString = "Middle"
        Me.UltraLabel2.Appearance = Appearance37
        Me.UltraLabel2.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel2.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!)
        Me.UltraLabel2.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel2.Name = "UltraLabel2"
        Me.UltraLabel2.Size = New System.Drawing.Size(62, 29)
        Me.UltraLabel2.TabIndex = 0
        Me.UltraLabel2.Text = "姓名:"
        '
        'lblTitle
        '
        Appearance43.TextHAlignAsString = "Center"
        Appearance43.TextVAlignAsString = "Bottom"
        Me.lblTitle.Appearance = Appearance43
        Me.lblTitle.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblTitle.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Underline)
        Me.lblTitle.Location = New System.Drawing.Point(0, 0)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(1017, 25)
        Me.lblTitle.TabIndex = 1
        Me.lblTitle.Text = "微整型記錄表"
        '
        '_frmLaserTreatRecords_Toolbars_Dock_Area_Left
        '
        Me._frmLaserTreatRecords_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmLaserTreatRecords_Toolbars_Dock_Area_Left.BackColor = System.Drawing.SystemColors.Control
        Me._frmLaserTreatRecords_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._frmLaserTreatRecords_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmLaserTreatRecords_Toolbars_Dock_Area_Left.Location = New System.Drawing.Point(0, 29)
        Me._frmLaserTreatRecords_Toolbars_Dock_Area_Left.Name = "_frmLaserTreatRecords_Toolbars_Dock_Area_Left"
        Me._frmLaserTreatRecords_Toolbars_Dock_Area_Left.Size = New System.Drawing.Size(0, 431)
        Me._frmLaserTreatRecords_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'UltraToolbarsManager1
        '
        Me.UltraToolbarsManager1.DesignerFlags = 1
        Me.UltraToolbarsManager1.DockWithinContainer = Me
        Me.UltraToolbarsManager1.DockWithinContainerBaseType = GetType(System.Windows.Forms.Form)
        Me.UltraToolbarsManager1.ShowFullMenusDelay = 500
        UltraToolbar1.DockedColumn = 0
        UltraToolbar1.DockedRow = 0
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool5, ButtonTool1})
        Appearance2.FontData.SizeInPoints = 11.0!
        UltraToolbar1.Settings.Appearance = Appearance2
        UltraToolbar1.Text = "UltraToolbar1"
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
        Appearance3.Image = Global.Clinic.My.Resources.Resources.PurpleSquare
        ButtonTool2.SharedPropsInternal.AppearancesSmall.Appearance = Appearance3
        ButtonTool2.SharedPropsInternal.Caption = "關閉"
        ButtonTool2.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        Appearance4.Image = CType(resources.GetObject("Appearance4.Image"), Object)
        ButtonTool8.SharedPropsInternal.AppearancesSmall.Appearance = Appearance4
        ButtonTool8.SharedPropsInternal.Caption = "新增"
        ButtonTool8.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        Appearance5.Image = CType(resources.GetObject("Appearance5.Image"), Object)
        ButtonTool9.SharedPropsInternal.AppearancesSmall.Appearance = Appearance5
        ButtonTool9.SharedPropsInternal.Caption = "儲存並關閉"
        ButtonTool9.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        Appearance6.Image = CType(resources.GetObject("Appearance6.Image"), Object)
        ButtonTool10.SharedPropsInternal.AppearancesSmall.Appearance = Appearance6
        ButtonTool10.SharedPropsInternal.Caption = "刪除"
        ButtonTool10.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool2, ButtonTool8, ButtonTool9, ButtonTool10})
        '
        '_frmLaserTreatRecords_Toolbars_Dock_Area_Right
        '
        Me._frmLaserTreatRecords_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmLaserTreatRecords_Toolbars_Dock_Area_Right.BackColor = System.Drawing.SystemColors.Control
        Me._frmLaserTreatRecords_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._frmLaserTreatRecords_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmLaserTreatRecords_Toolbars_Dock_Area_Right.Location = New System.Drawing.Point(1017, 29)
        Me._frmLaserTreatRecords_Toolbars_Dock_Area_Right.Name = "_frmLaserTreatRecords_Toolbars_Dock_Area_Right"
        Me._frmLaserTreatRecords_Toolbars_Dock_Area_Right.Size = New System.Drawing.Size(0, 431)
        Me._frmLaserTreatRecords_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmLaserTreatRecords_Toolbars_Dock_Area_Top
        '
        Me._frmLaserTreatRecords_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmLaserTreatRecords_Toolbars_Dock_Area_Top.BackColor = System.Drawing.SystemColors.Control
        Me._frmLaserTreatRecords_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._frmLaserTreatRecords_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmLaserTreatRecords_Toolbars_Dock_Area_Top.Location = New System.Drawing.Point(0, 0)
        Me._frmLaserTreatRecords_Toolbars_Dock_Area_Top.Name = "_frmLaserTreatRecords_Toolbars_Dock_Area_Top"
        Me._frmLaserTreatRecords_Toolbars_Dock_Area_Top.Size = New System.Drawing.Size(1017, 29)
        Me._frmLaserTreatRecords_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmLaserTreatRecords_Toolbars_Dock_Area_Bottom
        '
        Me._frmLaserTreatRecords_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmLaserTreatRecords_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.SystemColors.Control
        Me._frmLaserTreatRecords_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._frmLaserTreatRecords_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmLaserTreatRecords_Toolbars_Dock_Area_Bottom.Location = New System.Drawing.Point(0, 460)
        Me._frmLaserTreatRecords_Toolbars_Dock_Area_Bottom.Name = "_frmLaserTreatRecords_Toolbars_Dock_Area_Bottom"
        Me._frmLaserTreatRecords_Toolbars_Dock_Area_Bottom.Size = New System.Drawing.Size(1017, 0)
        Me._frmLaserTreatRecords_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'UltraTextEditor1
        '
        Me.UltraTextEditor1.AutoSize = False
        Me.UltraTextEditor1.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraTextEditor1.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UltraTextEditor1.Location = New System.Drawing.Point(49, 0)
        Me.UltraTextEditor1.Name = "UltraTextEditor1"
        Me.UltraTextEditor1.Size = New System.Drawing.Size(78, 28)
        Me.UltraTextEditor1.TabIndex = 7
        Me.UltraTextEditor1.Text = "UltraTextEditor1"
        '
        'UltraTextEditor2
        '
        Me.UltraTextEditor2.AutoSize = False
        Me.UltraTextEditor2.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraTextEditor2.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UltraTextEditor2.Location = New System.Drawing.Point(714, 0)
        Me.UltraTextEditor2.Name = "UltraTextEditor2"
        Me.UltraTextEditor2.Size = New System.Drawing.Size(55, 28)
        Me.UltraTextEditor2.TabIndex = 8
        '
        'btnPhoto
        '
        Me.btnPhoto.custObj = Nothing
        Me.btnPhoto.detailObj = Nothing
        Me.btnPhoto.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnPhoto.Location = New System.Drawing.Point(218, 0)
        Me.btnPhoto.Name = "btnPhoto"
        Me.btnPhoto.ordHeader = Nothing
        Me.btnPhoto.Size = New System.Drawing.Size(127, 26)
        Me.btnPhoto.TabIndex = 18
        '
        'frmTherapyMicro
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1017, 460)
        Me.Controls.Add(Me.frmLaserTreatRecords_Fill_Panel)
        Me.Controls.Add(Me._frmLaserTreatRecords_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._frmLaserTreatRecords_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._frmLaserTreatRecords_Toolbars_Dock_Area_Top)
        Me.Controls.Add(Me._frmLaserTreatRecords_Toolbars_Dock_Area_Bottom)
        Me.Name = "frmTherapyMicro"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.WindowsDefaultBounds
        Me.Text = "微整型記錄表"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.frmLaserTreatRecords_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.frmLaserTreatRecords_Fill_Panel.ResumeLayout(False)
        CType(Me.grdResult, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraCalcManager1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsMicro, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel9.ResumeLayout(False)
        Me.pnlClosing.ResumeLayout(False)
        CType(Me.cboIsClosed, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel3.ResumeLayout(False)
        Me.pnlPeople.ResumeLayout(False)
        Me.pnlOperate.ResumeLayout(False)
        CType(Me.txtRemarks, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        CType(Me.txtHeight, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtAge, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtBirthday, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtGender, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraTextEditor1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraTextEditor2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents frmLaserTreatRecords_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents _frmLaserTreatRecords_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmLaserTreatRecords_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmLaserTreatRecords_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmLaserTreatRecords_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents lblTitle As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraTextEditor1 As Infragistics.Win.UltraWinEditors.UltraTextEditor
    'Friend WithEvents ucBirthday As Clinic.ucChineseDate
    'Friend WithEvents txtAge As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraTextEditor2 As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents txtHeight As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel6 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtAge As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel5 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtBirthday As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel4 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtGender As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel3 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtName As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents grdResult As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents dsMicro As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents pnlPeople As System.Windows.Forms.Panel
    Friend WithEvents Panel9 As System.Windows.Forms.Panel
    Friend WithEvents btnRemoveLog As Infragistics.Win.Misc.UltraButton
    Friend WithEvents btnAddLog As Infragistics.Win.Misc.UltraButton
    Friend WithEvents UltraCalcManager1 As Infragistics.Win.UltraWinCalcManager.UltraCalcManager
    Friend WithEvents btnCommentAfterOperate As Infragistics.Win.Misc.UltraButton
    Friend WithEvents pnlOperate As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel14 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtRemarks As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraSplitter1 As Infragistics.Win.Misc.UltraSplitter
    Friend WithEvents pnlClosing As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel15 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents cboIsClosed As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel16 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents lblClosedDate As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents lblCloseEmpTitle As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents lblClosedEmpName As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents btnPhoto As ucButtonCustImages
End Class
