<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmSelectEmployee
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
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
        Dim UltraGridColumn10 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("emp_id")
        Dim UltraGridColumn11 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("emp_name")
        Dim UltraGridColumn12 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("email")
        Dim Appearance27 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance28 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance18 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance19 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance20 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance21 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance22 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("emp_id")
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("emp_name")
        Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("email")
        Dim Appearance30 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance23 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("UltraToolbar1")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuClose")
        Dim ButtonTool3 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuClose")
        Dim Appearance24 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim ButtonTool4 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuAdd")
        Dim Appearance25 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSelectEmployee))
        Dim ButtonTool6 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuDelete")
        Dim Appearance26 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim ButtonTool8 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuUpdate")
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Me.frmPosition_Fill_Panel = New Infragistics.Win.Misc.UltraPanel
        Me.grdEmp = New Infragistics.Win.UltraWinGrid.UltraGrid
        Me.dsEmp = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me._frmPosition_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
        Me._frmPosition_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
        Me._frmPosition_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
        Me._frmPosition_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me.cbxEmpName = New Infragistics.Win.UltraWinEditors.UltraComboEditor
        Me.cbxEmpID = New Infragistics.Win.UltraWinEditors.UltraComboEditor
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel
        Me.btnSearch = New Infragistics.Win.Misc.UltraButton
        Me.frmPosition_Fill_Panel.ClientArea.SuspendLayout()
        Me.frmPosition_Fill_Panel.SuspendLayout()
        CType(Me.grdEmp, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsEmp, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cbxEmpName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cbxEmpID, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'frmPosition_Fill_Panel
        '
        '
        'frmPosition_Fill_Panel.ClientArea
        '
        Me.frmPosition_Fill_Panel.ClientArea.Controls.Add(Me.grdEmp)
        Me.frmPosition_Fill_Panel.ClientArea.Controls.Add(Me.Panel1)
        Me.frmPosition_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        Me.frmPosition_Fill_Panel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.frmPosition_Fill_Panel.Location = New System.Drawing.Point(0, 29)
        Me.frmPosition_Fill_Panel.Name = "frmPosition_Fill_Panel"
        Me.frmPosition_Fill_Panel.Size = New System.Drawing.Size(523, 319)
        Me.frmPosition_Fill_Panel.TabIndex = 0
        '
        'grdEmp
        '
        Me.grdEmp.DataSource = Me.dsEmp
        Appearance15.BackColor = System.Drawing.Color.White
        Appearance15.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Appearance15.BackGradientStyle = Infragistics.Win.GradientStyle.ForwardDiagonal
        Me.grdEmp.DisplayLayout.Appearance = Appearance15
        UltraGridColumn10.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn10.Header.Caption = "帳號"
        UltraGridColumn10.Header.VisiblePosition = 0
        UltraGridColumn10.Width = 105
        UltraGridColumn11.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn11.Header.Caption = "員工姓名"
        UltraGridColumn11.Header.VisiblePosition = 1
        UltraGridColumn11.Width = 118
        UltraGridColumn12.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn12.Header.Caption = "電子郵件"
        UltraGridColumn12.Header.VisiblePosition = 2
        UltraGridColumn12.Width = 271
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn10, UltraGridColumn11, UltraGridColumn12})
        Appearance27.FontData.SizeInPoints = 10.0!
        UltraGridBand1.Override.CellAppearance = Appearance27
        Appearance28.FontData.SizeInPoints = 10.0!
        UltraGridBand1.Override.HeaderAppearance = Appearance28
        UltraGridBand1.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[True]
        UltraGridBand1.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
        Me.grdEmp.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Me.grdEmp.DisplayLayout.InterBandSpacing = 10
        Appearance18.BackColor = System.Drawing.Color.Transparent
        Me.grdEmp.DisplayLayout.Override.CardAreaAppearance = Appearance18
        Appearance19.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(249, Byte), Integer))
        Appearance19.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Appearance19.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance19.ForeColor = System.Drawing.Color.Black
        Appearance19.TextHAlignAsString = "Left"
        Appearance19.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        Me.grdEmp.DisplayLayout.Override.HeaderAppearance = Appearance19
        Appearance20.BorderColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Me.grdEmp.DisplayLayout.Override.RowAppearance = Appearance20
        Appearance21.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(249, Byte), Integer))
        Appearance21.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Appearance21.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Me.grdEmp.DisplayLayout.Override.RowSelectorAppearance = Appearance21
        Me.grdEmp.DisplayLayout.Override.RowSelectorWidth = 12
        Me.grdEmp.DisplayLayout.Override.RowSpacingBefore = 2
        Appearance22.BackColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Appearance22.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(249, Byte), Integer))
        Appearance22.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance22.ForeColor = System.Drawing.Color.Black
        Me.grdEmp.DisplayLayout.Override.SelectedRowAppearance = Appearance22
        Me.grdEmp.DisplayLayout.RowConnectorColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Me.grdEmp.DisplayLayout.RowConnectorStyle = Infragistics.Win.UltraWinGrid.RowConnectorStyle.Solid
        Me.grdEmp.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdEmp.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.grdEmp.Location = New System.Drawing.Point(0, 27)
        Me.grdEmp.Name = "grdEmp"
        Me.grdEmp.Size = New System.Drawing.Size(523, 292)
        Me.grdEmp.TabIndex = 0
        Me.grdEmp.UpdateMode = Infragistics.Win.UltraWinGrid.UpdateMode.OnCellChangeOrLostFocus
        '
        'dsEmp
        '
        Me.dsEmp.Band.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3})
        '
        '_frmPosition_Toolbars_Dock_Area_Left
        '
        Me._frmPosition_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmPosition_Toolbars_Dock_Area_Left.BackColor = System.Drawing.SystemColors.Control
        Me._frmPosition_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._frmPosition_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmPosition_Toolbars_Dock_Area_Left.Location = New System.Drawing.Point(0, 29)
        Me._frmPosition_Toolbars_Dock_Area_Left.Name = "_frmPosition_Toolbars_Dock_Area_Left"
        Me._frmPosition_Toolbars_Dock_Area_Left.Size = New System.Drawing.Size(0, 319)
        Me._frmPosition_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmPosition_Toolbars_Dock_Area_Right
        '
        Me._frmPosition_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmPosition_Toolbars_Dock_Area_Right.BackColor = System.Drawing.SystemColors.Control
        Me._frmPosition_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._frmPosition_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmPosition_Toolbars_Dock_Area_Right.Location = New System.Drawing.Point(523, 29)
        Me._frmPosition_Toolbars_Dock_Area_Right.Name = "_frmPosition_Toolbars_Dock_Area_Right"
        Me._frmPosition_Toolbars_Dock_Area_Right.Size = New System.Drawing.Size(0, 319)
        Me._frmPosition_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmPosition_Toolbars_Dock_Area_Top
        '
        Me._frmPosition_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmPosition_Toolbars_Dock_Area_Top.BackColor = System.Drawing.SystemColors.Control
        Me._frmPosition_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._frmPosition_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmPosition_Toolbars_Dock_Area_Top.Location = New System.Drawing.Point(0, 0)
        Me._frmPosition_Toolbars_Dock_Area_Top.Name = "_frmPosition_Toolbars_Dock_Area_Top"
        Me._frmPosition_Toolbars_Dock_Area_Top.Size = New System.Drawing.Size(523, 29)
        Me._frmPosition_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmPosition_Toolbars_Dock_Area_Bottom
        '
        Me._frmPosition_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmPosition_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.SystemColors.Control
        Me._frmPosition_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._frmPosition_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmPosition_Toolbars_Dock_Area_Bottom.Location = New System.Drawing.Point(0, 348)
        Me._frmPosition_Toolbars_Dock_Area_Bottom.Name = "_frmPosition_Toolbars_Dock_Area_Bottom"
        Me._frmPosition_Toolbars_Dock_Area_Bottom.Size = New System.Drawing.Size(523, 0)
        Me._frmPosition_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.btnSearch)
        Me.Panel1.Controls.Add(Me.cbxEmpName)
        Me.Panel1.Controls.Add(Me.UltraLabel1)
        Me.Panel1.Controls.Add(Me.cbxEmpID)
        Me.Panel1.Controls.Add(Me.UltraLabel2)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(523, 27)
        Me.Panel1.TabIndex = 1
        '
        'UltraLabel1
        '
        Appearance30.TextHAlignAsString = "Right"
        Appearance30.TextVAlignAsString = "Middle"
        Me.UltraLabel1.Appearance = Appearance30
        Me.UltraLabel1.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UltraLabel1.Location = New System.Drawing.Point(153, 0)
        Me.UltraLabel1.Name = "UltraLabel1"
        Me.UltraLabel1.Size = New System.Drawing.Size(52, 27)
        Me.UltraLabel1.TabIndex = 0
        Me.UltraLabel1.Text = "姓名:"
        '
        'UltraToolbarsManager1
        '
        Appearance23.FontData.SizeInPoints = 11.0!
        Me.UltraToolbarsManager1.Appearance = Appearance23
        Me.UltraToolbarsManager1.DesignerFlags = 1
        Me.UltraToolbarsManager1.DockWithinContainer = Me
        Me.UltraToolbarsManager1.DockWithinContainerBaseType = GetType(System.Windows.Forms.Form)
        Me.UltraToolbarsManager1.ShowFullMenusDelay = 500
        UltraToolbar1.DockedColumn = 0
        UltraToolbar1.DockedRow = 0
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1})
        UltraToolbar1.Text = "UltraToolbar1"
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
        Appearance24.Image = Global.Clinic.My.Resources.Resources.PurpleSquare
        ButtonTool3.SharedPropsInternal.AppearancesSmall.Appearance = Appearance24
        ButtonTool3.SharedPropsInternal.Caption = "關閉"
        ButtonTool3.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        Appearance25.Image = CType(resources.GetObject("Appearance25.Image"), Object)
        ButtonTool4.SharedPropsInternal.AppearancesSmall.Appearance = Appearance25
        ButtonTool4.SharedPropsInternal.Caption = "新增"
        ButtonTool4.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        Appearance26.Image = CType(resources.GetObject("Appearance26.Image"), Object)
        ButtonTool6.SharedPropsInternal.AppearancesSmall.Appearance = Appearance26
        ButtonTool6.SharedPropsInternal.Caption = "刪除"
        ButtonTool6.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        Appearance13.Image = CType(resources.GetObject("Appearance13.Image"), Object)
        ButtonTool8.SharedPropsInternal.AppearancesSmall.Appearance = Appearance13
        ButtonTool8.SharedPropsInternal.Caption = "更新"
        ButtonTool8.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool3, ButtonTool4, ButtonTool6, ButtonTool8})
        '
        'cbxEmpName
        '
        Me.cbxEmpName.AutoSize = False
        Me.cbxEmpName.Dock = System.Windows.Forms.DockStyle.Left
        Me.cbxEmpName.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cbxEmpName.Location = New System.Drawing.Point(205, 0)
        Me.cbxEmpName.Name = "cbxEmpName"
        Me.cbxEmpName.Size = New System.Drawing.Size(121, 27)
        Me.cbxEmpName.TabIndex = 1
        '
        'cbxEmpID
        '
        Me.cbxEmpID.AutoSize = False
        Me.cbxEmpID.Dock = System.Windows.Forms.DockStyle.Left
        Me.cbxEmpID.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cbxEmpID.Location = New System.Drawing.Point(52, 0)
        Me.cbxEmpID.Name = "cbxEmpID"
        Me.cbxEmpID.Size = New System.Drawing.Size(101, 27)
        Me.cbxEmpID.TabIndex = 3
        '
        'UltraLabel2
        '
        Appearance1.TextHAlignAsString = "Right"
        Appearance1.TextVAlignAsString = "Middle"
        Me.UltraLabel2.Appearance = Appearance1
        Me.UltraLabel2.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UltraLabel2.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel2.Name = "UltraLabel2"
        Me.UltraLabel2.Size = New System.Drawing.Size(52, 27)
        Me.UltraLabel2.TabIndex = 2
        Me.UltraLabel2.Text = "帳號:"
        '
        'btnSearch
        '
        Appearance3.Image = "Refresh.png"
        Me.btnSearch.Appearance = Appearance3
        Me.btnSearch.ButtonStyle = Infragistics.Win.UIElementButtonStyle.ButtonSoft
        Me.btnSearch.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnSearch.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSearch.Location = New System.Drawing.Point(326, 0)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(65, 27)
        Me.btnSearch.TabIndex = 11
        Me.btnSearch.Text = "查詢"
        '
        'frmSelectEmployee
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(523, 348)
        Me.Controls.Add(Me.frmPosition_Fill_Panel)
        Me.Controls.Add(Me._frmPosition_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._frmPosition_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._frmPosition_Toolbars_Dock_Area_Top)
        Me.Controls.Add(Me._frmPosition_Toolbars_Dock_Area_Bottom)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmSelectEmployee"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "選取員工"
        Me.frmPosition_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.frmPosition_Fill_Panel.ResumeLayout(False)
        CType(Me.grdEmp, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsEmp, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cbxEmpName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cbxEmpID, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents frmPosition_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents _frmPosition_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmPosition_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmPosition_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmPosition_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents grdEmp As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents dsEmp As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents cbxEmpName As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents cbxEmpID As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents btnSearch As Infragistics.Win.Misc.UltraButton
End Class
