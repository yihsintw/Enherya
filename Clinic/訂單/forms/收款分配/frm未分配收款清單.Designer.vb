<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm未分配收款清單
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm未分配收款清單))
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
        Dim UltraGridColumn6 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_date")
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn7 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
        Dim Appearance19 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn8 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name")
        Dim Appearance20 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance21 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn9 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("amount")
        Dim Appearance22 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance23 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn10 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payment_type")
        Dim Appearance24 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance25 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance10 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_date")
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn4 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("amount")
        Dim UltraDataColumn5 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payment_type")
        Dim Appearance35 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance36 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance18 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("UltraToolbar1")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("關閉")
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("關閉")
        Me.frm未分配收款_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        Me.grdResult = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsResult = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.lblReturnCount = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.lblRecCount = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.btnFind = New Infragistics.Win.Misc.UltraButton()
        Me.chkCurrentUser = New Infragistics.Win.UltraWinEditors.UltraCheckEditor()
        Me.rbnPrevious = New System.Windows.Forms.RadioButton()
        Me.rbnCurrent = New System.Windows.Forms.RadioButton()
        Me._frm未分配收款_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me._frm未分配收款_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frm未分配收款_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frm未分配收款_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.bwLoad = New System.ComponentModel.BackgroundWorker()
        Me.frm未分配收款_Fill_Panel.ClientArea.SuspendLayout()
        Me.frm未分配收款_Fill_Panel.SuspendLayout()
        CType(Me.grdResult, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsResult, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.chkCurrentUser, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'frm未分配收款_Fill_Panel
        '
        '
        'frm未分配收款_Fill_Panel.ClientArea
        '
        Me.frm未分配收款_Fill_Panel.ClientArea.Controls.Add(Me.grdResult)
        Me.frm未分配收款_Fill_Panel.ClientArea.Controls.Add(Me.Panel1)
        Me.frm未分配收款_Fill_Panel.ClientArea.Controls.Add(Me.Panel2)
        Me.frm未分配收款_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        resources.ApplyResources(Me.frm未分配收款_Fill_Panel, "frm未分配收款_Fill_Panel")
        Me.frm未分配收款_Fill_Panel.Name = "frm未分配收款_Fill_Panel"
        '
        'grdResult
        '
        Me.grdResult.DataSource = Me.dsResult
        Appearance1.BackColor = System.Drawing.Color.White
        resources.ApplyResources(Appearance1.FontData, "Appearance1.FontData")
        resources.ApplyResources(Appearance1, "Appearance1")
        Appearance1.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Appearance = Appearance1
        UltraGridColumn6.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance17, "Appearance17")
        Appearance17.ForceApplyResources = ""
        UltraGridColumn6.Header.Appearance = Appearance17
        resources.ApplyResources(UltraGridColumn6.Header, "UltraGridColumn6.Header")
        UltraGridColumn6.Header.VisiblePosition = 0
        UltraGridColumn6.Width = 176
        UltraGridColumn6.ForceApplyResources = "Header"
        UltraGridColumn7.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance19, "Appearance19")
        Appearance19.ForceApplyResources = ""
        UltraGridColumn7.Header.Appearance = Appearance19
        resources.ApplyResources(UltraGridColumn7.Header, "UltraGridColumn7.Header")
        UltraGridColumn7.Header.VisiblePosition = 2
        UltraGridColumn7.Width = 121
        UltraGridColumn7.ForceApplyResources = "Header"
        UltraGridColumn8.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance20, "Appearance20")
        Appearance20.ForceApplyResources = ""
        UltraGridColumn8.CellAppearance = Appearance20
        resources.ApplyResources(UltraGridColumn8, "UltraGridColumn8")
        resources.ApplyResources(Appearance21, "Appearance21")
        Appearance21.ForceApplyResources = ""
        UltraGridColumn8.Header.Appearance = Appearance21
        resources.ApplyResources(UltraGridColumn8.Header, "UltraGridColumn8.Header")
        UltraGridColumn8.Header.VisiblePosition = 3
        UltraGridColumn8.Width = 123
        UltraGridColumn8.ForceApplyResources = "|Header"
        UltraGridColumn9.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance22, "Appearance22")
        Appearance22.ForceApplyResources = ""
        UltraGridColumn9.CellAppearance = Appearance22
        resources.ApplyResources(UltraGridColumn9, "UltraGridColumn9")
        resources.ApplyResources(Appearance23, "Appearance23")
        Appearance23.ForceApplyResources = ""
        UltraGridColumn9.Header.Appearance = Appearance23
        resources.ApplyResources(UltraGridColumn9.Header, "UltraGridColumn9.Header")
        UltraGridColumn9.Header.VisiblePosition = 4
        UltraGridColumn9.Width = 122
        UltraGridColumn9.ForceApplyResources = "|Header"
        UltraGridColumn10.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance24, "Appearance24")
        Appearance24.ForceApplyResources = ""
        UltraGridColumn10.Header.Appearance = Appearance24
        resources.ApplyResources(UltraGridColumn10.Header, "UltraGridColumn10.Header")
        UltraGridColumn10.Header.VisiblePosition = 1
        UltraGridColumn10.Width = 111
        UltraGridColumn10.ForceApplyResources = "Header"
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn6, UltraGridColumn7, UltraGridColumn8, UltraGridColumn9, UltraGridColumn10})
        resources.ApplyResources(Appearance25.FontData, "Appearance25.FontData")
        Appearance25.ForceApplyResources = "FontData"
        UltraGridBand1.Override.CellAppearance = Appearance25
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Appearance8.BackColor = System.Drawing.Color.Transparent
        resources.ApplyResources(Appearance8.FontData, "Appearance8.FontData")
        resources.ApplyResources(Appearance8, "Appearance8")
        Appearance8.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.CardAreaAppearance = Appearance8
        Appearance9.BackColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Appearance9.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(112, Byte), Integer), CType(CType(111, Byte), Integer), CType(CType(145, Byte), Integer))
        Appearance9.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance9.FontData, "Appearance9.FontData")
        Appearance9.ForeColor = System.Drawing.Color.White
        Appearance9.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        resources.ApplyResources(Appearance9, "Appearance9")
        Appearance9.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.HeaderAppearance = Appearance9
        Appearance10.BackColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Appearance10.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(112, Byte), Integer), CType(CType(111, Byte), Integer), CType(CType(145, Byte), Integer))
        Appearance10.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance10.FontData, "Appearance10.FontData")
        resources.ApplyResources(Appearance10, "Appearance10")
        Appearance10.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.RowSelectorAppearance = Appearance10
        Appearance14.BackColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(148, Byte), Integer))
        Appearance14.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(149, Byte), Integer), CType(CType(21, Byte), Integer))
        Appearance14.BackGradientStyle = Infragistics.Win.GradientStyle.None
        Appearance14.ForeColor = System.Drawing.Color.Black
        resources.ApplyResources(Appearance14.FontData, "Appearance14.FontData")
        resources.ApplyResources(Appearance14, "Appearance14")
        Appearance14.ForceApplyResources = "FontData|"
        Me.grdResult.DisplayLayout.Override.SelectedRowAppearance = Appearance14
        resources.ApplyResources(Me.grdResult, "grdResult")
        Me.grdResult.Name = "grdResult"
        '
        'dsResult
        '
        UltraDataColumn4.DataType = GetType(Integer)
        Me.dsResult.Band.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3, UltraDataColumn4, UltraDataColumn5})
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.lblReturnCount)
        Me.Panel1.Controls.Add(Me.UltraLabel2)
        Me.Panel1.Controls.Add(Me.lblRecCount)
        Me.Panel1.Controls.Add(Me.UltraLabel1)
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Name = "Panel1"
        '
        'lblReturnCount
        '
        resources.ApplyResources(Appearance35, "Appearance35")
        resources.ApplyResources(Appearance35.FontData, "Appearance35.FontData")
        Appearance35.ForceApplyResources = "FontData|"
        Me.lblReturnCount.Appearance = Appearance35
        resources.ApplyResources(Me.lblReturnCount, "lblReturnCount")
        Me.lblReturnCount.Name = "lblReturnCount"
        '
        'UltraLabel2
        '
        resources.ApplyResources(Appearance2, "Appearance2")
        resources.ApplyResources(Appearance2.FontData, "Appearance2.FontData")
        Appearance2.ForceApplyResources = "FontData|"
        Me.UltraLabel2.Appearance = Appearance2
        resources.ApplyResources(Me.UltraLabel2, "UltraLabel2")
        Me.UltraLabel2.Name = "UltraLabel2"
        '
        'lblRecCount
        '
        resources.ApplyResources(Appearance36, "Appearance36")
        resources.ApplyResources(Appearance36.FontData, "Appearance36.FontData")
        Appearance36.ForceApplyResources = "FontData|"
        Me.lblRecCount.Appearance = Appearance36
        resources.ApplyResources(Me.lblRecCount, "lblRecCount")
        Me.lblRecCount.Name = "lblRecCount"
        '
        'UltraLabel1
        '
        resources.ApplyResources(Appearance18, "Appearance18")
        resources.ApplyResources(Appearance18.FontData, "Appearance18.FontData")
        Appearance18.ForceApplyResources = "FontData|"
        Me.UltraLabel1.Appearance = Appearance18
        resources.ApplyResources(Me.UltraLabel1, "UltraLabel1")
        Me.UltraLabel1.Name = "UltraLabel1"
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.btnFind)
        Me.Panel2.Controls.Add(Me.chkCurrentUser)
        Me.Panel2.Controls.Add(Me.rbnPrevious)
        Me.Panel2.Controls.Add(Me.rbnCurrent)
        resources.ApplyResources(Me.Panel2, "Panel2")
        Me.Panel2.Name = "Panel2"
        '
        'btnFind
        '
        resources.ApplyResources(Me.btnFind, "btnFind")
        Me.btnFind.Name = "btnFind"
        '
        'chkCurrentUser
        '
        resources.ApplyResources(Appearance3.FontData, "Appearance3.FontData")
        resources.ApplyResources(Appearance3, "Appearance3")
        Appearance3.ForceApplyResources = "FontData|"
        Me.chkCurrentUser.Appearance = Appearance3
        Me.chkCurrentUser.Checked = True
        Me.chkCurrentUser.CheckState = System.Windows.Forms.CheckState.Checked
        resources.ApplyResources(Me.chkCurrentUser, "chkCurrentUser")
        Me.chkCurrentUser.Name = "chkCurrentUser"
        '
        'rbnPrevious
        '
        resources.ApplyResources(Me.rbnPrevious, "rbnPrevious")
        Me.rbnPrevious.Name = "rbnPrevious"
        Me.rbnPrevious.UseVisualStyleBackColor = True
        '
        'rbnCurrent
        '
        resources.ApplyResources(Me.rbnCurrent, "rbnCurrent")
        Me.rbnCurrent.Checked = True
        Me.rbnCurrent.Name = "rbnCurrent"
        Me.rbnCurrent.TabStop = True
        Me.rbnCurrent.UseVisualStyleBackColor = True
        '
        '_frm未分配收款_Toolbars_Dock_Area_Left
        '
        Me._frm未分配收款_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm未分配收款_Toolbars_Dock_Area_Left.BackColor = System.Drawing.SystemColors.Control
        Me._frm未分配收款_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._frm未分配收款_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frm未分配收款_Toolbars_Dock_Area_Left, "_frm未分配收款_Toolbars_Dock_Area_Left")
        Me._frm未分配收款_Toolbars_Dock_Area_Left.Name = "_frm未分配收款_Toolbars_Dock_Area_Left"
        Me._frm未分配收款_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'UltraToolbarsManager1
        '
        resources.ApplyResources(Appearance11.FontData, "Appearance11.FontData")
        resources.ApplyResources(Appearance11, "Appearance11")
        Appearance11.ForceApplyResources = "FontData|"
        Me.UltraToolbarsManager1.Appearance = Appearance11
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
        '_frm未分配收款_Toolbars_Dock_Area_Right
        '
        Me._frm未分配收款_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm未分配收款_Toolbars_Dock_Area_Right.BackColor = System.Drawing.SystemColors.Control
        Me._frm未分配收款_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._frm未分配收款_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frm未分配收款_Toolbars_Dock_Area_Right, "_frm未分配收款_Toolbars_Dock_Area_Right")
        Me._frm未分配收款_Toolbars_Dock_Area_Right.Name = "_frm未分配收款_Toolbars_Dock_Area_Right"
        Me._frm未分配收款_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frm未分配收款_Toolbars_Dock_Area_Top
        '
        Me._frm未分配收款_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm未分配收款_Toolbars_Dock_Area_Top.BackColor = System.Drawing.SystemColors.Control
        Me._frm未分配收款_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._frm未分配收款_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frm未分配收款_Toolbars_Dock_Area_Top, "_frm未分配收款_Toolbars_Dock_Area_Top")
        Me._frm未分配收款_Toolbars_Dock_Area_Top.Name = "_frm未分配收款_Toolbars_Dock_Area_Top"
        Me._frm未分配收款_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frm未分配收款_Toolbars_Dock_Area_Bottom
        '
        Me._frm未分配收款_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm未分配收款_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.SystemColors.Control
        Me._frm未分配收款_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._frm未分配收款_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frm未分配收款_Toolbars_Dock_Area_Bottom, "_frm未分配收款_Toolbars_Dock_Area_Bottom")
        Me._frm未分配收款_Toolbars_Dock_Area_Bottom.Name = "_frm未分配收款_Toolbars_Dock_Area_Bottom"
        Me._frm未分配收款_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'bwLoad
        '
        '
        'frm未分配收款清單
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.frm未分配收款_Fill_Panel)
        Me.Controls.Add(Me._frm未分配收款_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._frm未分配收款_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._frm未分配收款_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me._frm未分配收款_Toolbars_Dock_Area_Top)
        Me.Name = "frm未分配收款清單"
        Me.frm未分配收款_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.frm未分配收款_Fill_Panel.ResumeLayout(False)
        CType(Me.grdResult, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsResult, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        CType(Me.chkCurrentUser, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents frm未分配收款_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents _frm未分配收款_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frm未分配收款_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frm未分配收款_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frm未分配收款_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents grdResult As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents dsResult As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents bwLoad As System.ComponentModel.BackgroundWorker
    Friend WithEvents lblReturnCount As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents lblRecCount As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents rbnPrevious As System.Windows.Forms.RadioButton
    Friend WithEvents rbnCurrent As System.Windows.Forms.RadioButton
    Friend WithEvents btnFind As Infragistics.Win.Misc.UltraButton
    Friend WithEvents chkCurrentUser As Infragistics.Win.UltraWinEditors.UltraCheckEditor
End Class
