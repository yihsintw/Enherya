<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmKeepDescription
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
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
        Dim UltraGridColumn1 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Description", -1, Nothing, 0, Infragistics.Win.UltraWinGrid.SortIndicator.Ascending, False)
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn2 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Amount")
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn3 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("CreateUser")
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn4 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("CreateDate")
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance18 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance19 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("Description")
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("Amount")
        Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("CreateUser")
        Dim UltraDataColumn4 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("CreateDate")
        Dim Appearance33 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("UltraToolbar1")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuClose")
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuSave")
        Dim ButtonTool5 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuAdd")
        Dim ButtonTool6 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuRemove")
        Dim ButtonTool3 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuClose")
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool4 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuSave")
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmKeepDescription))
        Dim ButtonTool7 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuAdd")
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool8 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuRemove")
        Dim Appearance28 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.frmKeepDescription_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        Me.grdResult = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsKeep = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me._frmKeepDescription_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me._frmKeepDescription_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmKeepDescription_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmKeepDescription_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.bwLoad = New System.ComponentModel.BackgroundWorker()
        Me.bwSave = New System.ComponentModel.BackgroundWorker()
        Me.frmKeepDescription_Fill_Panel.ClientArea.SuspendLayout()
        Me.frmKeepDescription_Fill_Panel.SuspendLayout()
        CType(Me.grdResult, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsKeep, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'frmKeepDescription_Fill_Panel
        '
        '
        'frmKeepDescription_Fill_Panel.ClientArea
        '
        Me.frmKeepDescription_Fill_Panel.ClientArea.Controls.Add(Me.grdResult)
        Me.frmKeepDescription_Fill_Panel.ClientArea.Controls.Add(Me.Panel1)
        Me.frmKeepDescription_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        Me.frmKeepDescription_Fill_Panel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.frmKeepDescription_Fill_Panel.Location = New System.Drawing.Point(0, 29)
        Me.frmKeepDescription_Fill_Panel.Name = "frmKeepDescription_Fill_Panel"
        Me.frmKeepDescription_Fill_Panel.Size = New System.Drawing.Size(591, 367)
        Me.frmKeepDescription_Fill_Panel.TabIndex = 0
        '
        'grdResult
        '
        Me.grdResult.DataSource = Me.dsKeep
        Appearance15.BackColor = System.Drawing.Color.White
        Me.grdResult.DisplayLayout.Appearance = Appearance15
        Appearance1.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
        UltraGridColumn1.CellAppearance = Appearance1
        UltraGridColumn1.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.EditAndSelectText
        Appearance2.TextHAlignAsString = "Left"
        UltraGridColumn1.Header.Appearance = Appearance2
        UltraGridColumn1.Header.Caption = "說明"
        UltraGridColumn1.Header.VisiblePosition = 0
        UltraGridColumn1.Width = 253
        Appearance3.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
        Appearance3.TextHAlignAsString = "Right"
        UltraGridColumn2.CellAppearance = Appearance3
        UltraGridColumn2.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.EditAndSelectText
        UltraGridColumn2.Format = "#,##0"
        Appearance4.TextHAlignAsString = "Right"
        UltraGridColumn2.Header.Appearance = Appearance4
        UltraGridColumn2.Header.Caption = "金額"
        UltraGridColumn2.Header.VisiblePosition = 1
        UltraGridColumn2.Width = 81
        UltraGridColumn3.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance5.TextHAlignAsString = "Left"
        UltraGridColumn3.Header.Appearance = Appearance5
        UltraGridColumn3.Header.Caption = "建立者"
        UltraGridColumn3.Header.VisiblePosition = 2
        UltraGridColumn3.Width = 85
        UltraGridColumn4.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn4.Format = "yyyy年MM月dd日"
        Appearance6.TextHAlignAsString = "Left"
        UltraGridColumn4.Header.Appearance = Appearance6
        UltraGridColumn4.Header.Caption = "建立日期"
        UltraGridColumn4.Header.VisiblePosition = 3
        UltraGridColumn4.Width = 134
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn1, UltraGridColumn2, UltraGridColumn3, UltraGridColumn4})
        UltraGridBand1.Override.AllowAddNew = Infragistics.Win.UltraWinGrid.AllowAddNew.Yes
        Appearance7.FontData.SizeInPoints = 11.0!
        Appearance7.TextVAlignAsString = "Middle"
        UltraGridBand1.Override.CellAppearance = Appearance7
        UltraGridBand1.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.EditAndSelectText
        Appearance8.FontData.SizeInPoints = 11.0!
        UltraGridBand1.Override.HeaderAppearance = Appearance8
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Me.grdResult.DisplayLayout.Override.AllowAddNew = Infragistics.Win.UltraWinGrid.AllowAddNew.TemplateOnBottom
        Me.grdResult.DisplayLayout.Override.AllowDelete = Infragistics.Win.DefaultableBoolean.[True]
        Me.grdResult.DisplayLayout.Override.AllowUpdate = Infragistics.Win.DefaultableBoolean.[True]
        Appearance16.BackColor = System.Drawing.Color.Transparent
        Me.grdResult.DisplayLayout.Override.CardAreaAppearance = Appearance16
        Appearance17.BackColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Appearance17.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(112, Byte), Integer), CType(CType(111, Byte), Integer), CType(CType(145, Byte), Integer))
        Appearance17.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance17.FontData.BoldAsString = "True"
        Appearance17.FontData.Name = "Arial"
        Appearance17.FontData.SizeInPoints = 10.0!
        Appearance17.ForeColor = System.Drawing.Color.White
        Appearance17.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        Me.grdResult.DisplayLayout.Override.HeaderAppearance = Appearance17
        Appearance18.BackColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Appearance18.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(112, Byte), Integer), CType(CType(111, Byte), Integer), CType(CType(145, Byte), Integer))
        Appearance18.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Me.grdResult.DisplayLayout.Override.RowSelectorAppearance = Appearance18
        Appearance19.BackColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(148, Byte), Integer))
        Appearance19.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(149, Byte), Integer), CType(CType(21, Byte), Integer))
        Appearance19.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Me.grdResult.DisplayLayout.Override.SelectedRowAppearance = Appearance19
        Me.grdResult.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdResult.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.grdResult.Location = New System.Drawing.Point(0, 31)
        Me.grdResult.Name = "grdResult"
        Me.grdResult.Size = New System.Drawing.Size(591, 336)
        Me.grdResult.TabIndex = 1
        '
        'dsKeep
        '
        Me.dsKeep.Band.AllowAdd = Infragistics.Win.DefaultableBoolean.[True]
        Me.dsKeep.Band.AllowDelete = Infragistics.Win.DefaultableBoolean.[True]
        UltraDataColumn2.DataType = GetType(Integer)
        UltraDataColumn4.DataType = GetType(Date)
        Me.dsKeep.Band.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3, UltraDataColumn4})
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.UltraLabel1)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(591, 31)
        Me.Panel1.TabIndex = 0
        '
        'UltraLabel1
        '
        Appearance33.TextHAlignAsString = "Center"
        Appearance33.TextVAlignAsString = "Middle"
        Me.UltraLabel1.Appearance = Appearance33
        Me.UltraLabel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.UltraLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel1.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel1.Name = "UltraLabel1"
        Me.UltraLabel1.Size = New System.Drawing.Size(591, 31)
        Me.UltraLabel1.TabIndex = 0
        Me.UltraLabel1.Text = "項目說明"
        '
        '_frmKeepDescription_Toolbars_Dock_Area_Left
        '
        Me._frmKeepDescription_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmKeepDescription_Toolbars_Dock_Area_Left.BackColor = System.Drawing.SystemColors.Control
        Me._frmKeepDescription_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._frmKeepDescription_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmKeepDescription_Toolbars_Dock_Area_Left.Location = New System.Drawing.Point(0, 29)
        Me._frmKeepDescription_Toolbars_Dock_Area_Left.Name = "_frmKeepDescription_Toolbars_Dock_Area_Left"
        Me._frmKeepDescription_Toolbars_Dock_Area_Left.Size = New System.Drawing.Size(0, 367)
        Me._frmKeepDescription_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'UltraToolbarsManager1
        '
        Appearance11.FontData.SizeInPoints = 11.0!
        Me.UltraToolbarsManager1.Appearance = Appearance11
        Me.UltraToolbarsManager1.DesignerFlags = 1
        Me.UltraToolbarsManager1.DockWithinContainer = Me
        Me.UltraToolbarsManager1.DockWithinContainerBaseType = GetType(System.Windows.Forms.Form)
        Me.UltraToolbarsManager1.ShowFullMenusDelay = 500
        UltraToolbar1.DockedColumn = 0
        UltraToolbar1.DockedRow = 0
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1, ButtonTool2, ButtonTool5, ButtonTool6})
        UltraToolbar1.Text = "UltraToolbar1"
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
        Appearance12.Image = Global.Clinic13.My.Resources.Resources.close
        ButtonTool3.SharedPropsInternal.AppearancesSmall.Appearance = Appearance12
        ButtonTool3.SharedPropsInternal.Caption = "取消"
        ButtonTool3.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        Appearance13.Image = CType(resources.GetObject("Appearance13.Image"), Object)
        ButtonTool4.SharedPropsInternal.AppearancesSmall.Appearance = Appearance13
        ButtonTool4.SharedPropsInternal.Caption = "確定變更"
        ButtonTool4.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        Appearance14.Image = CType(resources.GetObject("Appearance14.Image"), Object)
        ButtonTool7.SharedPropsInternal.AppearancesSmall.Appearance = Appearance14
        ButtonTool7.SharedPropsInternal.Caption = "新增項目"
        ButtonTool7.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        Appearance28.Image = Global.Clinic13.My.Resources.Resources.remove
        ButtonTool8.SharedPropsInternal.AppearancesSmall.Appearance = Appearance28
        ButtonTool8.SharedPropsInternal.Caption = "移除項目"
        ButtonTool8.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool3, ButtonTool4, ButtonTool7, ButtonTool8})
        '
        '_frmKeepDescription_Toolbars_Dock_Area_Right
        '
        Me._frmKeepDescription_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmKeepDescription_Toolbars_Dock_Area_Right.BackColor = System.Drawing.SystemColors.Control
        Me._frmKeepDescription_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._frmKeepDescription_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmKeepDescription_Toolbars_Dock_Area_Right.Location = New System.Drawing.Point(591, 29)
        Me._frmKeepDescription_Toolbars_Dock_Area_Right.Name = "_frmKeepDescription_Toolbars_Dock_Area_Right"
        Me._frmKeepDescription_Toolbars_Dock_Area_Right.Size = New System.Drawing.Size(0, 367)
        Me._frmKeepDescription_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmKeepDescription_Toolbars_Dock_Area_Top
        '
        Me._frmKeepDescription_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmKeepDescription_Toolbars_Dock_Area_Top.BackColor = System.Drawing.SystemColors.Control
        Me._frmKeepDescription_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._frmKeepDescription_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmKeepDescription_Toolbars_Dock_Area_Top.Location = New System.Drawing.Point(0, 0)
        Me._frmKeepDescription_Toolbars_Dock_Area_Top.Name = "_frmKeepDescription_Toolbars_Dock_Area_Top"
        Me._frmKeepDescription_Toolbars_Dock_Area_Top.Size = New System.Drawing.Size(591, 29)
        Me._frmKeepDescription_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmKeepDescription_Toolbars_Dock_Area_Bottom
        '
        Me._frmKeepDescription_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmKeepDescription_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.SystemColors.Control
        Me._frmKeepDescription_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._frmKeepDescription_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmKeepDescription_Toolbars_Dock_Area_Bottom.Location = New System.Drawing.Point(0, 396)
        Me._frmKeepDescription_Toolbars_Dock_Area_Bottom.Name = "_frmKeepDescription_Toolbars_Dock_Area_Bottom"
        Me._frmKeepDescription_Toolbars_Dock_Area_Bottom.Size = New System.Drawing.Size(591, 0)
        Me._frmKeepDescription_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'frmKeepDescription
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(591, 396)
        Me.Controls.Add(Me.frmKeepDescription_Fill_Panel)
        Me.Controls.Add(Me._frmKeepDescription_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._frmKeepDescription_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._frmKeepDescription_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me._frmKeepDescription_Toolbars_Dock_Area_Top)
        Me.KeyPreview = True
        Me.Name = "frmKeepDescription"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "項目說明"
        Me.frmKeepDescription_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.frmKeepDescription_Fill_Panel.ResumeLayout(False)
        CType(Me.grdResult, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsKeep, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents frmKeepDescription_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents _frmKeepDescription_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmKeepDescription_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmKeepDescription_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmKeepDescription_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents Panel1 As Panel
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents grdResult As UltraGrid
    Friend WithEvents dsKeep As UltraDataSource
    Friend WithEvents bwLoad As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwSave As System.ComponentModel.BackgroundWorker
End Class
