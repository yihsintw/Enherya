<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frm醫美師業績獎金計算W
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
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("UltraToolbar1")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("關閉")
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("關閉")
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance260 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
        Dim UltraGridColumn5 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("amount_level")
        Dim UltraGridColumn6 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ratio")
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn7 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("performance")
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn8 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("bonus")
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance18 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance19 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance20 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance265 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance266 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance267 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance268 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("amount_level")
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ratio")
        Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("performance")
        Dim UltraDataColumn4 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("bonus")
        Dim Appearance124 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand2 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("transferList", -1)
        Dim UltraGridColumn9 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("emp_name")
        Dim UltraGridColumn10 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("net_perf")
        Dim Appearance21 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance22 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn11 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ratio")
        Dim Appearance23 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance24 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn12 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("bonus")
        Dim Appearance25 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance26 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance27 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance28 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings1 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "net_perf", 1, True, "transferList", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "net_perf", 1, True)
        Dim Appearance29 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance30 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance143 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance144 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance145 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance146 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance147 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn5 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("emp_name")
        Dim UltraDataColumn6 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("net_perf")
        Dim UltraDataColumn7 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ratio")
        Dim UltraDataColumn8 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("bonus")
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me._frm淨業績_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frm淨業績_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frm淨業績_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frm淨業績_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.frm店經理業績獎金計算_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.grdGroupRatio = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsGroupRatios = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.grdMember = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsClinicMembers = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.frm店經理業績獎金計算_Fill_Panel.ClientArea.SuspendLayout()
        Me.frm店經理業績獎金計算_Fill_Panel.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.grdGroupRatio, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsGroupRatios, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.grdMember, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsClinicMembers, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'UltraToolbarsManager1
        '
        Appearance11.FontData.SizeInPoints = 11.0!
        Me.UltraToolbarsManager1.Appearance = Appearance11
        Me.UltraToolbarsManager1.DesignerFlags = 1
        Me.UltraToolbarsManager1.DockWithinContainer = Me
        Me.UltraToolbarsManager1.DockWithinContainerBaseType = GetType(System.Windows.Forms.Form)
        UltraToolbar1.DockedColumn = 0
        UltraToolbar1.DockedRow = 0
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1})
        UltraToolbar1.Text = "UltraToolbar1"
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
        Appearance12.Image = Global.Clinic13.My.Resources.Resources.ExitForm
        ButtonTool2.SharedPropsInternal.AppearancesSmall.Appearance = Appearance12
        ButtonTool2.SharedPropsInternal.Caption = "關閉"
        ButtonTool2.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool2})
        '
        '_frm淨業績_Toolbars_Dock_Area_Top
        '
        Me._frm淨業績_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm淨業績_Toolbars_Dock_Area_Top.BackColor = System.Drawing.SystemColors.Control
        Me._frm淨業績_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._frm淨業績_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frm淨業績_Toolbars_Dock_Area_Top.Location = New System.Drawing.Point(0, 0)
        Me._frm淨業績_Toolbars_Dock_Area_Top.Name = "_frm淨業績_Toolbars_Dock_Area_Top"
        Me._frm淨業績_Toolbars_Dock_Area_Top.Size = New System.Drawing.Size(1232, 29)
        Me._frm淨業績_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frm淨業績_Toolbars_Dock_Area_Bottom
        '
        Me._frm淨業績_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm淨業績_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.SystemColors.Control
        Me._frm淨業績_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._frm淨業績_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frm淨業績_Toolbars_Dock_Area_Bottom.Location = New System.Drawing.Point(0, 573)
        Me._frm淨業績_Toolbars_Dock_Area_Bottom.Name = "_frm淨業績_Toolbars_Dock_Area_Bottom"
        Me._frm淨業績_Toolbars_Dock_Area_Bottom.Size = New System.Drawing.Size(1232, 0)
        Me._frm淨業績_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frm淨業績_Toolbars_Dock_Area_Left
        '
        Me._frm淨業績_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm淨業績_Toolbars_Dock_Area_Left.BackColor = System.Drawing.SystemColors.Control
        Me._frm淨業績_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._frm淨業績_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frm淨業績_Toolbars_Dock_Area_Left.Location = New System.Drawing.Point(0, 29)
        Me._frm淨業績_Toolbars_Dock_Area_Left.Name = "_frm淨業績_Toolbars_Dock_Area_Left"
        Me._frm淨業績_Toolbars_Dock_Area_Left.Size = New System.Drawing.Size(0, 544)
        Me._frm淨業績_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frm淨業績_Toolbars_Dock_Area_Right
        '
        Me._frm淨業績_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm淨業績_Toolbars_Dock_Area_Right.BackColor = System.Drawing.SystemColors.Control
        Me._frm淨業績_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._frm淨業績_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frm淨業績_Toolbars_Dock_Area_Right.Location = New System.Drawing.Point(1232, 29)
        Me._frm淨業績_Toolbars_Dock_Area_Right.Name = "_frm淨業績_Toolbars_Dock_Area_Right"
        Me._frm淨業績_Toolbars_Dock_Area_Right.Size = New System.Drawing.Size(0, 544)
        Me._frm淨業績_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'frm店經理業績獎金計算_Fill_Panel
        '
        '
        'frm店經理業績獎金計算_Fill_Panel.ClientArea
        '
        Me.frm店經理業績獎金計算_Fill_Panel.ClientArea.Controls.Add(Me.Panel2)
        Me.frm店經理業績獎金計算_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        Me.frm店經理業績獎金計算_Fill_Panel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.frm店經理業績獎金計算_Fill_Panel.Location = New System.Drawing.Point(0, 29)
        Me.frm店經理業績獎金計算_Fill_Panel.Name = "frm店經理業績獎金計算_Fill_Panel"
        Me.frm店經理業績獎金計算_Fill_Panel.Size = New System.Drawing.Size(1232, 544)
        Me.frm店經理業績獎金計算_Fill_Panel.TabIndex = 8
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.grdGroupRatio)
        Me.Panel2.Controls.Add(Me.grdMember)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(1232, 544)
        Me.Panel2.TabIndex = 10
        '
        'grdGroupRatio
        '
        Me.grdGroupRatio.DataSource = Me.dsGroupRatios
        Appearance260.BackColor = System.Drawing.Color.White
        Me.grdGroupRatio.DisplayLayout.Appearance = Appearance260
        UltraGridColumn5.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn5.Header.Caption = "分組業績(萬元)"
        UltraGridColumn5.Header.VisiblePosition = 0
        UltraGridColumn5.Width = 135
        UltraGridColumn6.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance13.TextHAlignAsString = "Right"
        UltraGridColumn6.CellAppearance = Appearance13
        UltraGridColumn6.Format = "0.00"
        Appearance14.TextHAlignAsString = "Right"
        UltraGridColumn6.Header.Appearance = Appearance14
        UltraGridColumn6.Header.Caption = "獎金%"
        UltraGridColumn6.Header.VisiblePosition = 1
        UltraGridColumn7.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance15.TextHAlignAsString = "Right"
        UltraGridColumn7.CellAppearance = Appearance15
        UltraGridColumn7.Format = "#,##0"
        Appearance16.TextHAlignAsString = "Right"
        UltraGridColumn7.Header.Appearance = Appearance16
        UltraGridColumn7.Header.Caption = "分組團績"
        UltraGridColumn7.Header.VisiblePosition = 2
        UltraGridColumn8.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance17.TextHAlignAsString = "Right"
        UltraGridColumn8.CellAppearance = Appearance17
        UltraGridColumn8.Format = "#,##0"
        Appearance18.TextHAlignAsString = "Right"
        UltraGridColumn8.Header.Appearance = Appearance18
        UltraGridColumn8.Header.Caption = "獎金"
        UltraGridColumn8.Header.VisiblePosition = 3
        UltraGridColumn8.Width = 93
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn5, UltraGridColumn6, UltraGridColumn7, UltraGridColumn8})
        Appearance19.FontData.SizeInPoints = 11.0!
        UltraGridBand1.Override.CellAppearance = Appearance19
        Appearance20.FontData.SizeInPoints = 11.0!
        UltraGridBand1.Override.HeaderAppearance = Appearance20
        Me.grdGroupRatio.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Appearance265.BackColor = System.Drawing.Color.Transparent
        Me.grdGroupRatio.DisplayLayout.Override.CardAreaAppearance = Appearance265
        Appearance266.BackColor = System.Drawing.Color.FromArgb(CType(CType(89, Byte), Integer), CType(CType(135, Byte), Integer), CType(CType(214, Byte), Integer))
        Appearance266.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(7, Byte), Integer), CType(CType(59, Byte), Integer), CType(CType(150, Byte), Integer))
        Appearance266.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance266.FontData.BoldAsString = "True"
        Appearance266.FontData.Name = "Arial"
        Appearance266.FontData.SizeInPoints = 10.0!
        Appearance266.ForeColor = System.Drawing.Color.White
        Appearance266.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        Me.grdGroupRatio.DisplayLayout.Override.HeaderAppearance = Appearance266
        Appearance267.BackColor = System.Drawing.Color.FromArgb(CType(CType(89, Byte), Integer), CType(CType(135, Byte), Integer), CType(CType(214, Byte), Integer))
        Appearance267.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(7, Byte), Integer), CType(CType(59, Byte), Integer), CType(CType(150, Byte), Integer))
        Appearance267.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Me.grdGroupRatio.DisplayLayout.Override.RowSelectorAppearance = Appearance267
        Appearance268.BackColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(148, Byte), Integer))
        Appearance268.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(149, Byte), Integer), CType(CType(21, Byte), Integer))
        Appearance268.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Me.grdGroupRatio.DisplayLayout.Override.SelectedRowAppearance = Appearance268
        Me.grdGroupRatio.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdGroupRatio.Location = New System.Drawing.Point(774, 0)
        Me.grdGroupRatio.Name = "grdGroupRatio"
        Me.grdGroupRatio.Size = New System.Drawing.Size(458, 544)
        Me.grdGroupRatio.TabIndex = 14
        '
        'dsGroupRatios
        '
        UltraDataColumn2.DataType = GetType(Double)
        UltraDataColumn3.DataType = GetType(Integer)
        UltraDataColumn4.DataType = GetType(Integer)
        Me.dsGroupRatios.Band.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3, UltraDataColumn4})
        '
        'grdMember
        '
        Me.grdMember.DataSource = Me.dsClinicMembers
        Appearance124.BackColor = System.Drawing.Color.White
        Appearance124.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance124.BackGradientStyle = Infragistics.Win.GradientStyle.ForwardDiagonal
        Appearance124.TextHAlignAsString = "Left"
        Me.grdMember.DisplayLayout.Appearance = Appearance124
        UltraGridColumn9.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn9.Header.Caption = "姓名"
        UltraGridColumn9.Header.VisiblePosition = 0
        UltraGridColumn9.RowLayoutColumnInfo.OriginX = 2
        UltraGridColumn9.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn9.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(128, 0)
        UltraGridColumn9.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn9.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn9.TabStop = False
        UltraGridColumn9.Width = 87
        UltraGridColumn10.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance21.TextHAlignAsString = "Right"
        UltraGridColumn10.CellAppearance = Appearance21
        UltraGridColumn10.Format = "#,##0"
        Appearance22.TextHAlignAsString = "Right"
        UltraGridColumn10.Header.Appearance = Appearance22
        UltraGridColumn10.Header.Caption = "淨業績"
        UltraGridColumn10.Header.VisiblePosition = 1
        UltraGridColumn10.RowLayoutColumnInfo.OriginX = 16
        UltraGridColumn10.RowLayoutColumnInfo.OriginY = 0
        UltraGridColumn10.RowLayoutColumnInfo.PreferredCellSize = New System.Drawing.Size(135, 0)
        UltraGridColumn10.RowLayoutColumnInfo.SpanX = 2
        UltraGridColumn10.RowLayoutColumnInfo.SpanY = 2
        UltraGridColumn10.TabStop = False
        UltraGridColumn10.Width = 100
        UltraGridColumn11.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance23.TextHAlignAsString = "Right"
        UltraGridColumn11.CellAppearance = Appearance23
        Appearance24.TextHAlignAsString = "Right"
        UltraGridColumn11.Header.Appearance = Appearance24
        UltraGridColumn11.Header.Caption = "獎金比例"
        UltraGridColumn11.Header.VisiblePosition = 2
        UltraGridColumn12.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance25.TextHAlignAsString = "Right"
        UltraGridColumn12.CellAppearance = Appearance25
        UltraGridColumn12.Format = "#,##0"
        Appearance26.TextHAlignAsString = "Right"
        UltraGridColumn12.Header.Appearance = Appearance26
        UltraGridColumn12.Header.Caption = "獎金"
        UltraGridColumn12.Header.VisiblePosition = 3
        UltraGridBand2.Columns.AddRange(New Object() {UltraGridColumn9, UltraGridColumn10, UltraGridColumn11, UltraGridColumn12})
        UltraGridBand2.Header.Caption = "醫美師"
        Appearance27.FontData.SizeInPoints = 11.0!
        UltraGridBand2.Override.CellAppearance = Appearance27
        Appearance28.FontData.SizeInPoints = 11.0!
        UltraGridBand2.Override.HeaderAppearance = Appearance28
        UltraGridBand2.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[True]
        UltraGridBand2.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
        UltraGridBand2.Override.SummaryDisplayArea = Infragistics.Win.UltraWinGrid.SummaryDisplayAreas.Bottom
        UltraGridBand2.RowLayoutStyle = Infragistics.Win.UltraWinGrid.RowLayoutStyle.ColumnLayout
        Appearance29.TextHAlignAsString = "Right"
        SummarySettings1.Appearance = Appearance29
        SummarySettings1.DisplayFormat = "{0:#,##0}"
        Appearance30.TextHAlignAsString = "Right"
        SummarySettings1.GroupBySummaryValueAppearance = Appearance30
        UltraGridBand2.Summaries.AddRange(New Infragistics.Win.UltraWinGrid.SummarySettings() {SummarySettings1})
        UltraGridBand2.SummaryFooterCaption = "金額小計"
        Me.grdMember.DisplayLayout.BandsSerializer.Add(UltraGridBand2)
        Me.grdMember.DisplayLayout.InterBandSpacing = 10
        Appearance143.BackColor = System.Drawing.Color.Transparent
        Me.grdMember.DisplayLayout.Override.CardAreaAppearance = Appearance143
        Appearance144.BackColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance144.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Appearance144.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance144.ForeColor = System.Drawing.Color.Black
        Appearance144.TextHAlignAsString = "Left"
        Appearance144.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        Me.grdMember.DisplayLayout.Override.HeaderAppearance = Appearance144
        Appearance145.BorderColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Me.grdMember.DisplayLayout.Override.RowAppearance = Appearance145
        Appearance146.BackColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance146.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Appearance146.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Me.grdMember.DisplayLayout.Override.RowSelectorAppearance = Appearance146
        Me.grdMember.DisplayLayout.Override.RowSelectorWidth = 12
        Me.grdMember.DisplayLayout.Override.RowSpacingBefore = 2
        Appearance147.BackColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Appearance147.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance147.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance147.ForeColor = System.Drawing.Color.Black
        Me.grdMember.DisplayLayout.Override.SelectedRowAppearance = Appearance147
        Me.grdMember.DisplayLayout.RowConnectorColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Me.grdMember.DisplayLayout.RowConnectorStyle = Infragistics.Win.UltraWinGrid.RowConnectorStyle.Solid
        Me.grdMember.Dock = System.Windows.Forms.DockStyle.Left
        Me.grdMember.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!)
        Me.grdMember.Location = New System.Drawing.Point(0, 0)
        Me.grdMember.Name = "grdMember"
        Me.grdMember.Size = New System.Drawing.Size(774, 544)
        Me.grdMember.TabIndex = 8
        '
        'dsClinicMembers
        '
        UltraDataColumn6.DataType = GetType(Integer)
        Me.dsClinicMembers.Band.Columns.AddRange(New Object() {UltraDataColumn5, UltraDataColumn6, UltraDataColumn7, UltraDataColumn8})
        Me.dsClinicMembers.Band.Key = "transferList"
        '
        'frm醫美師業績獎金計算
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1232, 573)
        Me.Controls.Add(Me.frm店經理業績獎金計算_Fill_Panel)
        Me.Controls.Add(Me._frm淨業績_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._frm淨業績_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._frm淨業績_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me._frm淨業績_Toolbars_Dock_Area_Top)
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frm醫美師業績獎金計算"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "醫美師業績獎金計算"
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.frm店經理業績獎金計算_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.frm店經理業績獎金計算_Fill_Panel.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        CType(Me.grdGroupRatio, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsGroupRatios, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.grdMember, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsClinicMembers, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents _frm淨業績_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frm淨業績_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frm淨業績_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frm淨業績_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents frm店經理業績獎金計算_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents grdMember As UltraGrid
    Friend WithEvents dsClinicMembers As UltraDataSource
    Friend WithEvents Panel2 As Panel
    Friend WithEvents grdGroupRatio As UltraGrid
    Friend WithEvents dsGroupRatios As UltraDataSource
End Class
