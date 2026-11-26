<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frm收現獎金明細W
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
        Dim Appearance52 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("UltraToolbar1")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("關閉")
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("關閉")
        Dim Appearance56 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("cashList", -1)
        Dim UltraGridColumn10 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payment_date")
        Dim UltraGridColumn11 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name")
        Dim UltraGridColumn12 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
        Dim UltraGridColumn13 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_price")
        Dim Appearance24 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance25 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn14 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("month_cash")
        Dim Appearance26 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance27 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn15 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("shared_perc")
        Dim Appearance28 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance29 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn16 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("shared_cash")
        Dim Appearance30 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance31 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn17 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("divided_count")
        Dim Appearance32 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance33 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn18 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ind_shared_cash")
        Dim Appearance34 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance35 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance36 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance37 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings1 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Sum, Nothing, "ind_shared_cash", 8, True, "cashList", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, Nothing, -1, False)
        Dim Appearance38 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance39 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance10 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payment_date")
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn4 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_price")
        Dim UltraDataColumn5 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("month_cash")
        Dim UltraDataColumn6 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("shared_perc")
        Dim UltraDataColumn7 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("shared_cash")
        Dim UltraDataColumn8 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("divided_count")
        Dim UltraDataColumn9 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ind_shared_cash")
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance53 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance54 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance55 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me.frm淨業績_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        Me.grdResult = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsCash = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.lblCashBonus = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel()
        Me.lblEmpName = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me._frm淨業績_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frm淨業績_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frm淨業績_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frm淨業績_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.frm淨業績_Fill_Panel.ClientArea.SuspendLayout()
        Me.frm淨業績_Fill_Panel.SuspendLayout()
        CType(Me.grdResult, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsCash, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'UltraToolbarsManager1
        '
        Appearance52.FontData.SizeInPoints = 11.0!
        Me.UltraToolbarsManager1.Appearance = Appearance52
        Me.UltraToolbarsManager1.DesignerFlags = 1
        Me.UltraToolbarsManager1.DockWithinContainer = Me
        Me.UltraToolbarsManager1.DockWithinContainerBaseType = GetType(System.Windows.Forms.Form)
        UltraToolbar1.DockedColumn = 0
        UltraToolbar1.DockedRow = 0
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1})
        UltraToolbar1.Text = "UltraToolbar1"
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
        Appearance56.Image = Global.Clinic13.My.Resources.Resources.ExitForm
        ButtonTool2.SharedPropsInternal.AppearancesSmall.Appearance = Appearance56
        ButtonTool2.SharedPropsInternal.Caption = "關閉"
        ButtonTool2.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool2})
        '
        'frm淨業績_Fill_Panel
        '
        '
        'frm淨業績_Fill_Panel.ClientArea
        '
        Me.frm淨業績_Fill_Panel.ClientArea.Controls.Add(Me.grdResult)
        Me.frm淨業績_Fill_Panel.ClientArea.Controls.Add(Me.Panel1)
        Me.frm淨業績_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        Me.frm淨業績_Fill_Panel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.frm淨業績_Fill_Panel.Location = New System.Drawing.Point(0, 29)
        Me.frm淨業績_Fill_Panel.Name = "frm淨業績_Fill_Panel"
        Me.frm淨業績_Fill_Panel.Size = New System.Drawing.Size(862, 555)
        Me.frm淨業績_Fill_Panel.TabIndex = 0
        '
        'grdResult
        '
        Me.grdResult.DataSource = Me.dsCash
        Appearance8.BackColor = System.Drawing.Color.White
        Appearance8.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance8.BackGradientStyle = Infragistics.Win.GradientStyle.ForwardDiagonal
        Me.grdResult.DisplayLayout.Appearance = Appearance8
        UltraGridColumn10.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn10.Header.Caption = "激勵日期"
        UltraGridColumn10.Header.VisiblePosition = 0
        UltraGridColumn10.Width = 155
        UltraGridColumn11.Header.Caption = "客戶姓名"
        UltraGridColumn11.Header.VisiblePosition = 1
        UltraGridColumn11.Width = 95
        UltraGridColumn12.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn12.Header.Caption = "訂單號碼"
        UltraGridColumn12.Header.VisiblePosition = 2
        UltraGridColumn12.Width = 131
        UltraGridColumn13.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance24.TextHAlignAsString = "Right"
        UltraGridColumn13.CellAppearance = Appearance24
        UltraGridColumn13.Format = "$#,##0"
        Appearance25.TextHAlignAsString = "Right"
        UltraGridColumn13.Header.Appearance = Appearance25
        UltraGridColumn13.Header.Caption = "訂單金額"
        UltraGridColumn13.Header.VisiblePosition = 3
        UltraGridColumn13.Hidden = True
        UltraGridColumn14.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance26.TextHAlignAsString = "Right"
        UltraGridColumn14.CellAppearance = Appearance26
        UltraGridColumn14.Format = "$#,##0"
        Appearance27.TextHAlignAsString = "Right"
        UltraGridColumn14.Header.Appearance = Appearance27
        UltraGridColumn14.Header.Caption = "激勵金額"
        UltraGridColumn14.Header.VisiblePosition = 4
        UltraGridColumn14.Width = 113
        UltraGridColumn15.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance28.TextHAlignAsString = "Right"
        UltraGridColumn15.CellAppearance = Appearance28
        UltraGridColumn15.Format = "0.##%"
        Appearance29.TextHAlignAsString = "Right"
        UltraGridColumn15.Header.Appearance = Appearance29
        UltraGridColumn15.Header.Caption = "獎金%"
        UltraGridColumn15.Header.VisiblePosition = 5
        UltraGridColumn15.Width = 74
        UltraGridColumn16.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance30.TextHAlignAsString = "Right"
        UltraGridColumn16.CellAppearance = Appearance30
        UltraGridColumn16.Format = "$#,##0"
        Appearance31.TextHAlignAsString = "Right"
        UltraGridColumn16.Header.Appearance = Appearance31
        UltraGridColumn16.Header.Caption = "可分配獎金"
        UltraGridColumn16.Header.VisiblePosition = 6
        UltraGridColumn16.Width = 125
        Appearance32.TextHAlignAsString = "Right"
        UltraGridColumn17.CellAppearance = Appearance32
        Appearance33.TextHAlignAsString = "Right"
        UltraGridColumn17.Header.Appearance = Appearance33
        UltraGridColumn17.Header.Caption = "分攤人數"
        UltraGridColumn17.Header.VisiblePosition = 7
        UltraGridColumn17.Width = 117
        UltraGridColumn18.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance34.TextHAlignAsString = "Right"
        UltraGridColumn18.CellAppearance = Appearance34
        UltraGridColumn18.Format = "$#,##0"
        Appearance35.TextHAlignAsString = "Right"
        UltraGridColumn18.Header.Appearance = Appearance35
        UltraGridColumn18.Header.Caption = "獎金"
        UltraGridColumn18.Header.VisiblePosition = 8
        UltraGridColumn18.Width = 111
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn10, UltraGridColumn11, UltraGridColumn12, UltraGridColumn13, UltraGridColumn14, UltraGridColumn15, UltraGridColumn16, UltraGridColumn17, UltraGridColumn18})
        Appearance36.FontData.SizeInPoints = 11.0!
        UltraGridBand1.Override.CellAppearance = Appearance36
        UltraGridBand1.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        Appearance37.FontData.SizeInPoints = 11.0!
        UltraGridBand1.Override.HeaderAppearance = Appearance37
        UltraGridBand1.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[True]
        UltraGridBand1.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
        UltraGridBand1.Override.SummaryDisplayArea = Infragistics.Win.UltraWinGrid.SummaryDisplayAreas.Bottom
        Appearance38.TextHAlignAsString = "Right"
        SummarySettings1.Appearance = Appearance38
        SummarySettings1.DisplayFormat = "{0:$#,##0}"
        SummarySettings1.GroupBySummaryValueAppearance = Appearance39
        UltraGridBand1.Summaries.AddRange(New Infragistics.Win.UltraWinGrid.SummarySettings() {SummarySettings1})
        UltraGridBand1.SummaryFooterCaption = "獎金小計"
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Me.grdResult.DisplayLayout.InterBandSpacing = 10
        Appearance9.BackColor = System.Drawing.Color.Transparent
        Me.grdResult.DisplayLayout.Override.CardAreaAppearance = Appearance9
        Appearance10.BackColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance10.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Appearance10.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance10.ForeColor = System.Drawing.Color.Black
        Appearance10.TextHAlignAsString = "Left"
        Appearance10.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        Me.grdResult.DisplayLayout.Override.HeaderAppearance = Appearance10
        Appearance11.BorderColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Me.grdResult.DisplayLayout.Override.RowAppearance = Appearance11
        Appearance12.BackColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance12.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Appearance12.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Me.grdResult.DisplayLayout.Override.RowSelectorAppearance = Appearance12
        Me.grdResult.DisplayLayout.Override.RowSelectorWidth = 12
        Me.grdResult.DisplayLayout.Override.RowSpacingBefore = 2
        Appearance13.BackColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Appearance13.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance13.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance13.ForeColor = System.Drawing.Color.Black
        Me.grdResult.DisplayLayout.Override.SelectedRowAppearance = Appearance13
        Me.grdResult.DisplayLayout.RowConnectorColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Me.grdResult.DisplayLayout.RowConnectorStyle = Infragistics.Win.UltraWinGrid.RowConnectorStyle.Solid
        Me.grdResult.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdResult.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!)
        Me.grdResult.Location = New System.Drawing.Point(0, 35)
        Me.grdResult.Name = "grdResult"
        Me.grdResult.Size = New System.Drawing.Size(862, 520)
        Me.grdResult.TabIndex = 11
        '
        'dsCash
        '
        UltraDataColumn1.DataType = GetType(Date)
        UltraDataColumn4.DataType = GetType(Integer)
        UltraDataColumn5.DataType = GetType(Integer)
        UltraDataColumn6.DataType = GetType(Double)
        UltraDataColumn7.DataType = GetType(Integer)
        UltraDataColumn8.DataType = GetType(Integer)
        UltraDataColumn8.DefaultValue = 0
        UltraDataColumn9.DataType = GetType(Integer)
        Me.dsCash.Band.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3, UltraDataColumn4, UltraDataColumn5, UltraDataColumn6, UltraDataColumn7, UltraDataColumn8, UltraDataColumn9})
        Me.dsCash.Band.Key = "cashList"
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.lblCashBonus)
        Me.Panel1.Controls.Add(Me.UltraLabel3)
        Me.Panel1.Controls.Add(Me.lblEmpName)
        Me.Panel1.Controls.Add(Me.UltraLabel1)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(862, 35)
        Me.Panel1.TabIndex = 10
        '
        'lblCashBonus
        '
        Appearance1.TextHAlignAsString = "Left"
        Appearance1.TextVAlignAsString = "Middle"
        Me.lblCashBonus.Appearance = Appearance1
        Me.lblCashBonus.Dock = System.Windows.Forms.DockStyle.Left
        Me.lblCashBonus.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lblCashBonus.Location = New System.Drawing.Point(262, 0)
        Me.lblCashBonus.Name = "lblCashBonus"
        Me.lblCashBonus.Size = New System.Drawing.Size(112, 35)
        Me.lblCashBonus.TabIndex = 3
        '
        'UltraLabel3
        '
        Appearance53.TextHAlignAsString = "Right"
        Appearance53.TextVAlignAsString = "Middle"
        Me.UltraLabel3.Appearance = Appearance53
        Me.UltraLabel3.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel3.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel3.Location = New System.Drawing.Point(152, 0)
        Me.UltraLabel3.Name = "UltraLabel3"
        Me.UltraLabel3.Size = New System.Drawing.Size(110, 35)
        Me.UltraLabel3.TabIndex = 2
        Me.UltraLabel3.Text = "個人激勵獎金:"
        '
        'lblEmpName
        '
        Appearance54.TextHAlignAsString = "Left"
        Appearance54.TextVAlignAsString = "Middle"
        Me.lblEmpName.Appearance = Appearance54
        Me.lblEmpName.Dock = System.Windows.Forms.DockStyle.Left
        Me.lblEmpName.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lblEmpName.Location = New System.Drawing.Point(67, 0)
        Me.lblEmpName.Name = "lblEmpName"
        Me.lblEmpName.Size = New System.Drawing.Size(85, 35)
        Me.lblEmpName.TabIndex = 1
        '
        'UltraLabel1
        '
        Appearance55.TextHAlignAsString = "Right"
        Appearance55.TextVAlignAsString = "Middle"
        Me.UltraLabel1.Appearance = Appearance55
        Me.UltraLabel1.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel1.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel1.Name = "UltraLabel1"
        Me.UltraLabel1.Size = New System.Drawing.Size(67, 35)
        Me.UltraLabel1.TabIndex = 0
        Me.UltraLabel1.Text = "姓名:"
        '
        '_frm淨業績_Toolbars_Dock_Area_Left
        '
        Me._frm淨業績_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm淨業績_Toolbars_Dock_Area_Left.BackColor = System.Drawing.SystemColors.Control
        Me._frm淨業績_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._frm淨業績_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frm淨業績_Toolbars_Dock_Area_Left.Location = New System.Drawing.Point(0, 29)
        Me._frm淨業績_Toolbars_Dock_Area_Left.Name = "_frm淨業績_Toolbars_Dock_Area_Left"
        Me._frm淨業績_Toolbars_Dock_Area_Left.Size = New System.Drawing.Size(0, 555)
        Me._frm淨業績_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frm淨業績_Toolbars_Dock_Area_Right
        '
        Me._frm淨業績_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm淨業績_Toolbars_Dock_Area_Right.BackColor = System.Drawing.SystemColors.Control
        Me._frm淨業績_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._frm淨業績_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frm淨業績_Toolbars_Dock_Area_Right.Location = New System.Drawing.Point(862, 29)
        Me._frm淨業績_Toolbars_Dock_Area_Right.Name = "_frm淨業績_Toolbars_Dock_Area_Right"
        Me._frm淨業績_Toolbars_Dock_Area_Right.Size = New System.Drawing.Size(0, 555)
        Me._frm淨業績_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frm淨業績_Toolbars_Dock_Area_Top
        '
        Me._frm淨業績_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm淨業績_Toolbars_Dock_Area_Top.BackColor = System.Drawing.SystemColors.Control
        Me._frm淨業績_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._frm淨業績_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frm淨業績_Toolbars_Dock_Area_Top.Location = New System.Drawing.Point(0, 0)
        Me._frm淨業績_Toolbars_Dock_Area_Top.Name = "_frm淨業績_Toolbars_Dock_Area_Top"
        Me._frm淨業績_Toolbars_Dock_Area_Top.Size = New System.Drawing.Size(862, 29)
        Me._frm淨業績_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frm淨業績_Toolbars_Dock_Area_Bottom
        '
        Me._frm淨業績_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm淨業績_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.SystemColors.Control
        Me._frm淨業績_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._frm淨業績_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frm淨業績_Toolbars_Dock_Area_Bottom.Location = New System.Drawing.Point(0, 584)
        Me._frm淨業績_Toolbars_Dock_Area_Bottom.Name = "_frm淨業績_Toolbars_Dock_Area_Bottom"
        Me._frm淨業績_Toolbars_Dock_Area_Bottom.Size = New System.Drawing.Size(862, 0)
        Me._frm淨業績_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'frm收現獎金明細
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(862, 584)
        Me.Controls.Add(Me.frm淨業績_Fill_Panel)
        Me.Controls.Add(Me._frm淨業績_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._frm淨業績_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._frm淨業績_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me._frm淨業績_Toolbars_Dock_Area_Top)
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frm收現獎金明細"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "激勵獎金明細"
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.frm淨業績_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.frm淨業績_Fill_Panel.ResumeLayout(False)
        CType(Me.grdResult, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsCash, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents frm淨業績_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents _frm淨業績_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frm淨業績_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frm淨業績_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frm淨業績_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents Panel1 As Panel
    Friend WithEvents lblCashBonus As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel3 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents lblEmpName As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents grdResult As UltraGrid
    Friend WithEvents dsCash As UltraDataSource
End Class
