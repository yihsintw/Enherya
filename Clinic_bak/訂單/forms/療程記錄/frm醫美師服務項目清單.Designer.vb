Namespace Selectors
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class frm醫美師服務項目清單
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
            Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm醫美師服務項目清單))
            Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance19 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
            Dim UltraGridColumn1 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_checked")
            Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim UltraGridColumn2 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("service_name")
            Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim UltraGridColumn3 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("unit")
            Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim UltraGridColumn4 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("qty")
            Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim UltraGridColumn5 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("unit_price")
            Dim Appearance10 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim UltraGridColumn6 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("position")
            Dim Appearance20 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance21 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance22 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance23 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_checked")
            Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("service_name")
            Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("unit")
            Dim UltraDataColumn4 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("qty")
            Dim UltraDataColumn5 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("unit_price")
            Dim UltraDataColumn6 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("position")
            Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("UltraToolbar1")
            Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("關閉")
            Dim ButtonTool3 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("確認選取項目")
            Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("關閉")
            Dim Appearance29 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim ButtonTool4 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("確認選取項目")
            Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Me.Panel1 = New System.Windows.Forms.Panel()
            Me.lblPositionList = New Infragistics.Win.Misc.UltraLabel()
            Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
            Me.grdResult = New Infragistics.Win.UltraWinGrid.UltraGrid()
            Me.dsPractitionerServices = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
            Me.btnClose = New Infragistics.Win.Misc.UltraButton()
            Me.bwLoad = New System.ComponentModel.BackgroundWorker()
            Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
            Me._frm新增療程組合_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
            Me._frm新增療程組合_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
            Me._frm新增療程組合_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
            Me._frm新增療程組合_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
            Me.Panel1.SuspendLayout()
            CType(Me.grdResult, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.dsPractitionerServices, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'Panel1
            '
            Me.Panel1.Controls.Add(Me.lblPositionList)
            Me.Panel1.Controls.Add(Me.UltraLabel1)
            resources.ApplyResources(Me.Panel1, "Panel1")
            Me.Panel1.Name = "Panel1"
            '
            'lblPositionList
            '
            resources.ApplyResources(Appearance1, "Appearance1")
            resources.ApplyResources(Appearance1.FontData, "Appearance1.FontData")
            Appearance1.ForceApplyResources = "FontData|"
            Me.lblPositionList.Appearance = Appearance1
            resources.ApplyResources(Me.lblPositionList, "lblPositionList")
            Me.lblPositionList.Name = "lblPositionList"
            '
            'UltraLabel1
            '
            resources.ApplyResources(Appearance2, "Appearance2")
            resources.ApplyResources(Appearance2.FontData, "Appearance2.FontData")
            Appearance2.ForceApplyResources = "FontData|"
            Me.UltraLabel1.Appearance = Appearance2
            resources.ApplyResources(Me.UltraLabel1, "UltraLabel1")
            Me.UltraLabel1.Name = "UltraLabel1"
            '
            'grdResult
            '
            Me.grdResult.DataSource = Me.dsPractitionerServices
            Appearance19.BackColor = System.Drawing.Color.White
            resources.ApplyResources(Appearance19.FontData, "Appearance19.FontData")
            resources.ApplyResources(Appearance19, "Appearance19")
            Appearance19.ForceApplyResources = "FontData|"
            Me.grdResult.DisplayLayout.Appearance = Appearance19
            resources.ApplyResources(Appearance3, "Appearance3")
            resources.ApplyResources(Appearance3.FontData, "Appearance3.FontData")
            Appearance3.ForceApplyResources = "FontData|"
            UltraGridColumn1.CellAppearance = Appearance3
            UltraGridColumn1.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.Edit
            resources.ApplyResources(UltraGridColumn1.Header, "UltraGridColumn1.Header")
            UltraGridColumn1.Header.CheckBoxAlignment = Infragistics.Win.UltraWinGrid.HeaderCheckBoxAlignment.Right
            UltraGridColumn1.Header.CheckBoxVisibility = Infragistics.Win.UltraWinGrid.HeaderCheckBoxVisibility.Always
            UltraGridColumn1.Header.VisiblePosition = 0
            UltraGridColumn1.Hidden = True
            UltraGridColumn1.TabStop = False
            UltraGridColumn1.Width = 17
            UltraGridColumn1.ForceApplyResources = "Header"
            UltraGridColumn2.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
            resources.ApplyResources(Appearance4, "Appearance4")
            resources.ApplyResources(Appearance4.FontData, "Appearance4.FontData")
            Appearance4.ForceApplyResources = "FontData|"
            UltraGridColumn2.CellAppearance = Appearance4
            resources.ApplyResources(Appearance5, "Appearance5")
            resources.ApplyResources(Appearance5.FontData, "Appearance5.FontData")
            Appearance5.ForceApplyResources = "FontData|"
            UltraGridColumn2.Header.Appearance = Appearance5
            resources.ApplyResources(UltraGridColumn2.Header, "UltraGridColumn2.Header")
            UltraGridColumn2.Header.VisiblePosition = 2
            UltraGridColumn2.TabStop = False
            UltraGridColumn2.Width = 395
            UltraGridColumn2.ForceApplyResources = "Header"
            UltraGridColumn3.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
            resources.ApplyResources(Appearance6, "Appearance6")
            resources.ApplyResources(Appearance6.FontData, "Appearance6.FontData")
            Appearance6.ForceApplyResources = "FontData|"
            UltraGridColumn3.CellAppearance = Appearance6
            resources.ApplyResources(Appearance7, "Appearance7")
            resources.ApplyResources(Appearance7.FontData, "Appearance7.FontData")
            Appearance7.ForceApplyResources = "FontData|"
            UltraGridColumn3.Header.Appearance = Appearance7
            resources.ApplyResources(UltraGridColumn3.Header, "UltraGridColumn3.Header")
            UltraGridColumn3.Header.VisiblePosition = 3
            UltraGridColumn3.TabStop = False
            UltraGridColumn3.Width = 120
            UltraGridColumn3.ForceApplyResources = "Header"
            Appearance8.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
            resources.ApplyResources(Appearance8, "Appearance8")
            resources.ApplyResources(Appearance8.FontData, "Appearance8.FontData")
            Appearance8.ForceApplyResources = "FontData|"
            UltraGridColumn4.CellAppearance = Appearance8
            UltraGridColumn4.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.EditAndSelectText
            resources.ApplyResources(Appearance9, "Appearance9")
            resources.ApplyResources(Appearance9.FontData, "Appearance9.FontData")
            Appearance9.ForceApplyResources = "FontData|"
            UltraGridColumn4.Header.Appearance = Appearance9
            resources.ApplyResources(UltraGridColumn4.Header, "UltraGridColumn4.Header")
            UltraGridColumn4.Header.VisiblePosition = 5
            UltraGridColumn4.Width = 70
            UltraGridColumn4.ForceApplyResources = "Header"
            UltraGridColumn5.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
            resources.ApplyResources(Appearance10, "Appearance10")
            resources.ApplyResources(Appearance10.FontData, "Appearance10.FontData")
            Appearance10.ForceApplyResources = "FontData|"
            UltraGridColumn5.CellAppearance = Appearance10
            resources.ApplyResources(UltraGridColumn5, "UltraGridColumn5")
            resources.ApplyResources(Appearance12, "Appearance12")
            resources.ApplyResources(Appearance12.FontData, "Appearance12.FontData")
            Appearance12.ForceApplyResources = "FontData|"
            UltraGridColumn5.Header.Appearance = Appearance12
            resources.ApplyResources(UltraGridColumn5.Header, "UltraGridColumn5.Header")
            UltraGridColumn5.Header.VisiblePosition = 4
            UltraGridColumn5.Width = 77
            UltraGridColumn5.ForceApplyResources = "|Header"
            UltraGridColumn6.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
            resources.ApplyResources(UltraGridColumn6.Header, "UltraGridColumn6.Header")
            UltraGridColumn6.Header.VisiblePosition = 1
            UltraGridColumn6.Width = 90
            UltraGridColumn6.ForceApplyResources = "Header"
            UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn1, UltraGridColumn2, UltraGridColumn3, UltraGridColumn4, UltraGridColumn5, UltraGridColumn6})
            UltraGridBand1.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
            UltraGridBand1.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[True]
            UltraGridBand1.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
            Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
            Me.grdResult.DisplayLayout.Override.BorderStyleCell = Infragistics.Win.UIElementBorderStyle.None
            Appearance20.BackColor = System.Drawing.Color.Transparent
            resources.ApplyResources(Appearance20.FontData, "Appearance20.FontData")
            resources.ApplyResources(Appearance20, "Appearance20")
            Appearance20.ForceApplyResources = "FontData|"
            Me.grdResult.DisplayLayout.Override.CardAreaAppearance = Appearance20
            Me.grdResult.DisplayLayout.Override.CellPadding = 3
            resources.ApplyResources(Appearance21, "Appearance21")
            resources.ApplyResources(Appearance21.FontData, "Appearance21.FontData")
            Appearance21.ForceApplyResources = "FontData|"
            Me.grdResult.DisplayLayout.Override.HeaderAppearance = Appearance21
            Appearance22.BorderColor = System.Drawing.Color.LightGray
            resources.ApplyResources(Appearance22, "Appearance22")
            resources.ApplyResources(Appearance22.FontData, "Appearance22.FontData")
            Appearance22.ForceApplyResources = "FontData|"
            Me.grdResult.DisplayLayout.Override.RowAppearance = Appearance22
            Me.grdResult.DisplayLayout.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[False]
            Appearance23.BackColor = System.Drawing.Color.LightSteelBlue
            Appearance23.BorderColor = System.Drawing.Color.Black
            Appearance23.ForeColor = System.Drawing.Color.Black
            resources.ApplyResources(Appearance23.FontData, "Appearance23.FontData")
            resources.ApplyResources(Appearance23, "Appearance23")
            Appearance23.ForceApplyResources = "FontData|"
            Me.grdResult.DisplayLayout.Override.SelectedRowAppearance = Appearance23
            Me.grdResult.DisplayLayout.RowConnectorStyle = Infragistics.Win.UltraWinGrid.RowConnectorStyle.None
            resources.ApplyResources(Me.grdResult, "grdResult")
            Me.grdResult.Name = "grdResult"
            '
            'dsPractitionerServices
            '
            UltraDataColumn1.DataType = GetType(Boolean)
            UltraDataColumn4.DataType = GetType(Integer)
            UltraDataColumn5.DataType = GetType(Integer)
            Me.dsPractitionerServices.Band.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3, UltraDataColumn4, UltraDataColumn5, UltraDataColumn6})
            '
            'btnClose
            '
            Me.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel
            resources.ApplyResources(Me.btnClose, "btnClose")
            Me.btnClose.Name = "btnClose"
            '
            'bwLoad
            '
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
            Me.UltraToolbarsManager1.ShowFullMenusDelay = 500
            UltraToolbar1.DockedColumn = 0
            UltraToolbar1.DockedRow = 0
            UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1, ButtonTool3})
            resources.ApplyResources(UltraToolbar1, "UltraToolbar1")
            Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
            Appearance29.Image = Global.Clinic13.My.Resources.Resources.ExitForm
            resources.ApplyResources(Appearance29.FontData, "Appearance29.FontData")
            resources.ApplyResources(Appearance29, "Appearance29")
            Appearance29.ForceApplyResources = "FontData|"
            ButtonTool2.SharedPropsInternal.AppearancesSmall.Appearance = Appearance29
            resources.ApplyResources(ButtonTool2.SharedPropsInternal, "ButtonTool2.SharedPropsInternal")
            ButtonTool2.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
            ButtonTool2.ForceApplyResources = "SharedPropsInternal"
            Appearance17.Image = Global.Clinic13.My.Resources.Resources.handpoint
            resources.ApplyResources(Appearance17.FontData, "Appearance17.FontData")
            resources.ApplyResources(Appearance17, "Appearance17")
            Appearance17.ForceApplyResources = "FontData|"
            ButtonTool4.SharedPropsInternal.AppearancesSmall.Appearance = Appearance17
            resources.ApplyResources(ButtonTool4.SharedPropsInternal, "ButtonTool4.SharedPropsInternal")
            ButtonTool4.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
            ButtonTool4.SharedPropsInternal.Enabled = False
            ButtonTool4.ForceApplyResources = "SharedPropsInternal"
            Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool2, ButtonTool4})
            '
            '_frm新增療程組合_Toolbars_Dock_Area_Top
            '
            Me._frm新增療程組合_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
            Me._frm新增療程組合_Toolbars_Dock_Area_Top.BackColor = System.Drawing.SystemColors.Control
            Me._frm新增療程組合_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
            Me._frm新增療程組合_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
            resources.ApplyResources(Me._frm新增療程組合_Toolbars_Dock_Area_Top, "_frm新增療程組合_Toolbars_Dock_Area_Top")
            Me._frm新增療程組合_Toolbars_Dock_Area_Top.Name = "_frm新增療程組合_Toolbars_Dock_Area_Top"
            Me._frm新增療程組合_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
            '
            '_frm新增療程組合_Toolbars_Dock_Area_Bottom
            '
            Me._frm新增療程組合_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
            Me._frm新增療程組合_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.SystemColors.Control
            Me._frm新增療程組合_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
            Me._frm新增療程組合_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
            resources.ApplyResources(Me._frm新增療程組合_Toolbars_Dock_Area_Bottom, "_frm新增療程組合_Toolbars_Dock_Area_Bottom")
            Me._frm新增療程組合_Toolbars_Dock_Area_Bottom.Name = "_frm新增療程組合_Toolbars_Dock_Area_Bottom"
            Me._frm新增療程組合_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
            '
            '_frm新增療程組合_Toolbars_Dock_Area_Left
            '
            Me._frm新增療程組合_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
            Me._frm新增療程組合_Toolbars_Dock_Area_Left.BackColor = System.Drawing.SystemColors.Control
            Me._frm新增療程組合_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
            Me._frm新增療程組合_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
            resources.ApplyResources(Me._frm新增療程組合_Toolbars_Dock_Area_Left, "_frm新增療程組合_Toolbars_Dock_Area_Left")
            Me._frm新增療程組合_Toolbars_Dock_Area_Left.Name = "_frm新增療程組合_Toolbars_Dock_Area_Left"
            Me._frm新增療程組合_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
            '
            '_frm新增療程組合_Toolbars_Dock_Area_Right
            '
            Me._frm新增療程組合_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
            Me._frm新增療程組合_Toolbars_Dock_Area_Right.BackColor = System.Drawing.SystemColors.Control
            Me._frm新增療程組合_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
            Me._frm新增療程組合_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
            resources.ApplyResources(Me._frm新增療程組合_Toolbars_Dock_Area_Right, "_frm新增療程組合_Toolbars_Dock_Area_Right")
            Me._frm新增療程組合_Toolbars_Dock_Area_Right.Name = "_frm新增療程組合_Toolbars_Dock_Area_Right"
            Me._frm新增療程組合_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
            '
            'frm醫美師服務項目清單
            '
            resources.ApplyResources(Me, "$this")
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
            Me.CancelButton = Me.btnClose
            Me.Controls.Add(Me.grdResult)
            Me.Controls.Add(Me.Panel1)
            Me.Controls.Add(Me.btnClose)
            Me.Controls.Add(Me._frm新增療程組合_Toolbars_Dock_Area_Left)
            Me.Controls.Add(Me._frm新增療程組合_Toolbars_Dock_Area_Right)
            Me.Controls.Add(Me._frm新增療程組合_Toolbars_Dock_Area_Bottom)
            Me.Controls.Add(Me._frm新增療程組合_Toolbars_Dock_Area_Top)
            Me.Name = "frm醫美師服務項目清單"
            Me.Panel1.ResumeLayout(False)
            CType(Me.grdResult, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.dsPractitionerServices, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)

        End Sub
        Friend WithEvents Panel1 As System.Windows.Forms.Panel
        Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
        Friend WithEvents lblPositionList As Infragistics.Win.Misc.UltraLabel
        Friend WithEvents grdResult As Infragistics.Win.UltraWinGrid.UltraGrid
        Friend WithEvents dsPractitionerServices As Infragistics.Win.UltraWinDataSource.UltraDataSource
        Friend WithEvents btnClose As Infragistics.Win.Misc.UltraButton
        Friend WithEvents bwLoad As System.ComponentModel.BackgroundWorker
        Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
        Friend WithEvents _frm新增療程組合_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
        Friend WithEvents _frm新增療程組合_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
        Friend WithEvents _frm新增療程組合_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
        Friend WithEvents _frm新增療程組合_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    End Class
End Namespace