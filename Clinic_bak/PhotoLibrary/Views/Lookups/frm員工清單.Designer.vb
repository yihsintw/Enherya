<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm員工清單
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
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("emp_id")
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("emp_name")
        Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("position")
        Dim UltraDataColumn4 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("status")
        Dim Appearance19 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance21 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("UltraToolbar1")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("取消")
        Dim ButtonTool3 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("選取")
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("取消")
        Dim ButtonTool4 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("選取")
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
        Dim UltraGridColumn1 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("emp_id")
        Dim UltraGridColumn2 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("emp_name")
        Dim UltraGridColumn3 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("position")
        Dim UltraGridColumn4 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("status")
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance10 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.dsCust = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.lblCount = New Infragistics.Win.Misc.UltraLabel()
        Me.btnFind = New Infragistics.Win.Misc.UltraButton()
        Me.UltraLabel6 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtEmpName = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtEmpID = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.bwLoad = New System.ComponentModel.BackgroundWorker()
        Me.grdCust = New Infragistics.Win.UltraWinGrid.UltraGrid()
        CType(Me.dsCust, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.txtEmpName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtEmpID, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.grdCust, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dsCust
        '
        Me.dsCust.Band.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3, UltraDataColumn4})
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.lblCount)
        Me.Panel1.Controls.Add(Me.btnFind)
        Me.Panel1.Controls.Add(Me.UltraLabel6)
        Me.Panel1.Controls.Add(Me.txtEmpName)
        Me.Panel1.Controls.Add(Me.UltraLabel2)
        Me.Panel1.Controls.Add(Me.txtEmpID)
        Me.Panel1.Controls.Add(Me.UltraLabel1)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 29)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(622, 30)
        Me.Panel1.TabIndex = 0
        '
        'lblCount
        '
        Appearance19.TextHAlignAsString = "Right"
        Appearance19.TextVAlignAsString = "Middle"
        Me.lblCount.Appearance = Appearance19
        Me.lblCount.Dock = System.Windows.Forms.DockStyle.Left
        Me.lblCount.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lblCount.Location = New System.Drawing.Point(335, 0)
        Me.lblCount.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.lblCount.Name = "lblCount"
        Me.lblCount.Size = New System.Drawing.Size(118, 30)
        Me.lblCount.TabIndex = 17
        '
        'btnFind
        '
        Me.btnFind.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnFind.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.btnFind.Location = New System.Drawing.Point(279, 0)
        Me.btnFind.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.btnFind.Name = "btnFind"
        Me.btnFind.Size = New System.Drawing.Size(56, 30)
        Me.btnFind.TabIndex = 15
        Me.btnFind.Text = "搜尋"
        '
        'UltraLabel6
        '
        Appearance3.TextHAlignAsString = "Right"
        Appearance3.TextVAlignAsString = "Middle"
        Me.UltraLabel6.Appearance = Appearance3
        Me.UltraLabel6.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel6.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel6.Location = New System.Drawing.Point(266, 0)
        Me.UltraLabel6.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.UltraLabel6.Name = "UltraLabel6"
        Me.UltraLabel6.Size = New System.Drawing.Size(13, 30)
        Me.UltraLabel6.TabIndex = 16
        '
        'txtEmpName
        '
        Me.txtEmpName.AutoSize = False
        Me.txtEmpName.Dock = System.Windows.Forms.DockStyle.Left
        Me.txtEmpName.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.txtEmpName.Location = New System.Drawing.Point(200, 0)
        Me.txtEmpName.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.txtEmpName.Name = "txtEmpName"
        Me.txtEmpName.Size = New System.Drawing.Size(66, 30)
        Me.txtEmpName.TabIndex = 3
        Me.txtEmpName.TabStop = False
        '
        'UltraLabel2
        '
        Appearance21.TextHAlignAsString = "Right"
        Appearance21.TextVAlignAsString = "Middle"
        Me.UltraLabel2.Appearance = Appearance21
        Me.UltraLabel2.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel2.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel2.Location = New System.Drawing.Point(156, 0)
        Me.UltraLabel2.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.UltraLabel2.Name = "UltraLabel2"
        Me.UltraLabel2.Size = New System.Drawing.Size(44, 30)
        Me.UltraLabel2.TabIndex = 2
        Me.UltraLabel2.Text = "姓名:"
        '
        'txtEmpID
        '
        Me.txtEmpID.AutoSize = False
        Me.txtEmpID.Dock = System.Windows.Forms.DockStyle.Left
        Me.txtEmpID.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.txtEmpID.Location = New System.Drawing.Point(75, 0)
        Me.txtEmpID.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.txtEmpID.Name = "txtEmpID"
        Me.txtEmpID.Size = New System.Drawing.Size(81, 30)
        Me.txtEmpID.TabIndex = 1
        Me.txtEmpID.TabStop = False
        '
        'UltraLabel1
        '
        Appearance2.TextHAlignAsString = "Right"
        Appearance2.TextVAlignAsString = "Middle"
        Me.UltraLabel1.Appearance = Appearance2
        Me.UltraLabel1.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel1.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel1.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.UltraLabel1.Name = "UltraLabel1"
        Me.UltraLabel1.Size = New System.Drawing.Size(75, 30)
        Me.UltraLabel1.TabIndex = 0
        Me.UltraLabel1.Text = "員工ID:"
        '
        '_frm已索引客戶清單_Toolbars_Dock_Area_Left
        '
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Left.BackColor = System.Drawing.SystemColors.Control
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Left.Location = New System.Drawing.Point(0, 29)
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Left.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Left.Name = "_frm已索引客戶清單_Toolbars_Dock_Area_Left"
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Left.Size = New System.Drawing.Size(0, 397)
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'UltraToolbarsManager1
        '
        Appearance1.FontData.SizeInPoints = 11.0!
        Me.UltraToolbarsManager1.Appearance = Appearance1
        Me.UltraToolbarsManager1.DesignerFlags = 1
        Me.UltraToolbarsManager1.DockWithinContainer = Me
        Me.UltraToolbarsManager1.DockWithinContainerBaseType = GetType(System.Windows.Forms.Form)
        Me.UltraToolbarsManager1.ShowFullMenusDelay = 500
        UltraToolbar1.DockedColumn = 0
        UltraToolbar1.DockedRow = 0
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1, ButtonTool3})
        UltraToolbar1.Text = "UltraToolbar1"
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
        ButtonTool2.SharedPropsInternal.Caption = "取消"
        ButtonTool2.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool4.SharedPropsInternal.Caption = "選取"
        ButtonTool4.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool2, ButtonTool4})
        '
        '_frm已索引客戶清單_Toolbars_Dock_Area_Right
        '
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Right.BackColor = System.Drawing.SystemColors.Control
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Right.Location = New System.Drawing.Point(622, 29)
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Right.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Right.Name = "_frm已索引客戶清單_Toolbars_Dock_Area_Right"
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Right.Size = New System.Drawing.Size(0, 397)
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frm已索引客戶清單_Toolbars_Dock_Area_Top
        '
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Top.BackColor = System.Drawing.SystemColors.Control
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Top.Location = New System.Drawing.Point(0, 0)
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Top.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Top.Name = "_frm已索引客戶清單_Toolbars_Dock_Area_Top"
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Top.Size = New System.Drawing.Size(622, 29)
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frm已索引客戶清單_Toolbars_Dock_Area_Bottom
        '
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.SystemColors.Control
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Bottom.Location = New System.Drawing.Point(0, 426)
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Bottom.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Bottom.Name = "_frm已索引客戶清單_Toolbars_Dock_Area_Bottom"
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Bottom.Size = New System.Drawing.Size(622, 0)
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'bwLoad
        '
        '
        'grdCust
        '
        Me.grdCust.DataSource = Me.dsCust
        Appearance8.BackColor = System.Drawing.Color.White
        Appearance8.BackGradientStyle = Infragistics.Win.GradientStyle.ForwardDiagonal
        Me.grdCust.DisplayLayout.Appearance = Appearance8
        UltraGridColumn1.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn1.Header.Caption = "員工ID"
        UltraGridColumn1.Header.VisiblePosition = 0
        UltraGridColumn1.Width = 128
        UltraGridColumn2.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn2.Header.Caption = "員工姓名"
        UltraGridColumn2.Header.VisiblePosition = 1
        UltraGridColumn2.Width = 146
        UltraGridColumn3.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn3.Header.Caption = "職稱"
        UltraGridColumn3.Header.VisiblePosition = 3
        UltraGridColumn3.Width = 317
        UltraGridColumn4.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance4.TextHAlignAsString = "Center"
        UltraGridColumn4.CellAppearance = Appearance4
        Appearance5.TextHAlignAsString = "Center"
        UltraGridColumn4.Header.Appearance = Appearance5
        UltraGridColumn4.Header.Caption = "啟用狀態"
        UltraGridColumn4.Header.VisiblePosition = 2
        UltraGridColumn4.Hidden = True
        UltraGridColumn4.Width = 122
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn1, UltraGridColumn2, UltraGridColumn3, UltraGridColumn4})
        Appearance6.FontData.SizeInPoints = 11.25!
        UltraGridBand1.Override.CellAppearance = Appearance6
        Appearance7.FontData.SizeInPoints = 11.25!
        UltraGridBand1.Override.HeaderAppearance = Appearance7
        Me.grdCust.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Me.grdCust.DisplayLayout.InterBandSpacing = 10
        Me.grdCust.DisplayLayout.Override.AllowDelete = Infragistics.Win.DefaultableBoolean.[True]
        Appearance9.BackColor = System.Drawing.Color.Transparent
        Me.grdCust.DisplayLayout.Override.CardAreaAppearance = Appearance9
        Me.grdCust.DisplayLayout.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        Appearance10.BackColor = System.Drawing.Color.FromArgb(CType(CType(61, Byte), Integer), CType(CType(149, Byte), Integer), CType(CType(255, Byte), Integer))
        Appearance10.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(1, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(208, Byte), Integer))
        Appearance10.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance10.ForeColor = System.Drawing.Color.White
        Appearance10.TextHAlignAsString = "Left"
        Appearance10.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        Me.grdCust.DisplayLayout.Override.HeaderAppearance = Appearance10
        Appearance11.BackColor = System.Drawing.Color.White
        Appearance11.BorderColor = System.Drawing.Color.FromArgb(CType(CType(1, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.grdCust.DisplayLayout.Override.RowAppearance = Appearance11
        Appearance12.BackColor = System.Drawing.Color.FromArgb(CType(CType(61, Byte), Integer), CType(CType(149, Byte), Integer), CType(CType(255, Byte), Integer))
        Appearance12.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(1, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(208, Byte), Integer))
        Appearance12.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Me.grdCust.DisplayLayout.Override.RowSelectorAppearance = Appearance12
        Me.grdCust.DisplayLayout.Override.RowSelectorWidth = 12
        Me.grdCust.DisplayLayout.Override.RowSpacingBefore = 2
        Appearance16.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Appearance16.BackColor2 = System.Drawing.Color.White
        Appearance16.BackGradientStyle = Infragistics.Win.GradientStyle.VerticalBump
        Appearance16.ForeColor = System.Drawing.Color.Black
        Me.grdCust.DisplayLayout.Override.SelectedRowAppearance = Appearance16
        Me.grdCust.DisplayLayout.RowConnectorColor = System.Drawing.Color.FromArgb(CType(CType(1, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.grdCust.DisplayLayout.RowConnectorStyle = Infragistics.Win.UltraWinGrid.RowConnectorStyle.Solid
        Me.grdCust.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdCust.Location = New System.Drawing.Point(0, 59)
        Me.grdCust.Name = "grdCust"
        Me.grdCust.Size = New System.Drawing.Size(622, 367)
        Me.grdCust.TabIndex = 5
        '
        'frm員工清單
        '
        Me.AcceptButton = Me.btnFind
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(622, 426)
        Me.Controls.Add(Me.grdCust)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me._frm已索引客戶清單_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._frm已索引客戶清單_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._frm已索引客戶清單_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me._frm已索引客戶清單_Toolbars_Dock_Area_Top)
        Me.KeyPreview = True
        Me.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.Name = "frm員工清單"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "客戶清單"
        CType(Me.dsCust, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        CType(Me.txtEmpName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtEmpID, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.grdCust, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents _frm已索引客戶清單_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frm已索引客戶清單_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frm已索引客戶清單_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frm已索引客戶清單_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents Panel1 As Panel
    Friend WithEvents txtEmpName As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtEmpID As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents dsCust As UltraDataSource
    Friend WithEvents bwLoad As System.ComponentModel.BackgroundWorker
    Friend WithEvents grdCust As UltraGrid
    Friend WithEvents btnFind As Infragistics.Win.Misc.UltraButton
    Friend WithEvents UltraLabel6 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents lblCount As Infragistics.Win.Misc.UltraLabel
End Class
