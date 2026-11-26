<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPosPermissionInApp_New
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmPosPermissionInApp_New))
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("UltraToolbar1")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuClose")
        Dim ButtonTool3 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuSave")
        Dim Appearance53 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuClose")
        Dim Appearance54 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool5 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuSave")
        Dim Appearance55 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn12 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("app_code")
        Dim UltraDataColumn13 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("app_name")
        Dim UltraDataColumn14 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("app_group")
        Dim UltraDataColumn15 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("item")
        Dim UltraDataColumn16 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("subitem")
        Dim Appearance10 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand2 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
        Dim UltraGridColumn1 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pkey")
        Dim UltraGridColumn2 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("app_code")
        Dim UltraGridColumn3 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("position_id")
        Dim UltraGridColumn4 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("position")
        Dim Appearance18 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance21 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn5 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("enable_access")
        Dim Appearance22 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn6 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("enable_insert")
        Dim UltraGridColumn7 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("enable_modify")
        Dim Appearance23 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn8 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("enable_delete")
        Dim Appearance25 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn9 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_deleted")
        Dim Appearance19 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance20 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance26 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance32 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance33 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraToolTipInfo2 As Infragistics.Win.UltraWinToolTip.UltraToolTipInfo = New Infragistics.Win.UltraWinToolTip.UltraToolTipInfo("職稱權限 [移除] 提示:" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "先選取一個或多個要移除的職稱" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "然後直接按下 [Del] 鍵 " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "從權限表移除職稱", Infragistics.Win.ToolTipImage.[Default], Nothing, Infragistics.Win.DefaultableBoolean.[Default])
        Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn4 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("app_code")
        Dim UltraDataColumn5 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("position_id")
        Dim UltraDataColumn6 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("position")
        Dim UltraDataColumn7 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("enable_access")
        Dim UltraDataColumn8 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("enable_insert")
        Dim UltraDataColumn9 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("enable_modify")
        Dim UltraDataColumn10 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("enable_delete")
        Dim UltraDataColumn11 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_deleted")
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
        Dim UltraGridColumn10 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("position_id")
        Dim UltraGridColumn11 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("position")
        Dim Appearance27 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraToolTipInfo1 As Infragistics.Win.UltraWinToolTip.UltraToolTipInfo = New Infragistics.Win.UltraWinToolTip.UltraToolTipInfo("[新增] 職位權限表 提示:" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "請先選取一個或多個職位," & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "然後再以[拖曳]的方式," & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "移至左邊[職位權限表]", Infragistics.Win.ToolTipImage.[Default], Nothing, Infragistics.Win.DefaultableBoolean.[Default])
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("position_id")
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("position")
        Dim Appearance24 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me._frmPosPermissionInApp_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me._frmPosPermissionInApp_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmPosPermissionInApp_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmPosPermissionInApp_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.dsApp = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.grdPermission = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsPermission = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.grdPosition = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsPosition = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.btnCancel = New System.Windows.Forms.Button()
        Me.UltraToolTipManager1 = New Infragistics.Win.UltraWinToolTip.UltraToolTipManager(Me.components)
        Me.bwLoadPermission = New System.ComponentModel.BackgroundWorker()
        Me.bwLoadApp = New System.ComponentModel.BackgroundWorker()
        Me.bwLoadPosition = New System.ComponentModel.BackgroundWorker()
        Me.bwUpdate = New System.ComponentModel.BackgroundWorker()
        Me.treApps = New Infragistics.Win.UltraWinTree.UltraTree()
        Me.pnlAppList = New System.Windows.Forms.Panel()
        Me.dsApps = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.pnlPermission = New System.Windows.Forms.Panel()
        Me.UltraSplitter1 = New Infragistics.Win.Misc.UltraSplitter()
        Me.UltraSplitter2 = New Infragistics.Win.Misc.UltraSplitter()
        Me.Panel1 = New System.Windows.Forms.Panel()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsApp, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.grdPermission, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsPermission, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.grdPosition, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsPosition, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.treApps, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlAppList.SuspendLayout()
        CType(Me.dsApps, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlPermission.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        '_frmPosPermissionInApp_Toolbars_Dock_Area_Left
        '
        Me._frmPosPermissionInApp_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmPosPermissionInApp_Toolbars_Dock_Area_Left.BackColor = System.Drawing.SystemColors.Control
        Me._frmPosPermissionInApp_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._frmPosPermissionInApp_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmPosPermissionInApp_Toolbars_Dock_Area_Left, "_frmPosPermissionInApp_Toolbars_Dock_Area_Left")
        Me._frmPosPermissionInApp_Toolbars_Dock_Area_Left.Name = "_frmPosPermissionInApp_Toolbars_Dock_Area_Left"
        Me._frmPosPermissionInApp_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'UltraToolbarsManager1
        '
        resources.ApplyResources(Appearance1.FontData, "Appearance1.FontData")
        resources.ApplyResources(Appearance1, "Appearance1")
        Appearance1.ForceApplyResources = "FontData|"
        Me.UltraToolbarsManager1.Appearance = Appearance1
        Me.UltraToolbarsManager1.DesignerFlags = 1
        Me.UltraToolbarsManager1.DockWithinContainer = Me
        Me.UltraToolbarsManager1.DockWithinContainerBaseType = GetType(System.Windows.Forms.Form)
        Me.UltraToolbarsManager1.ShowFullMenusDelay = 500
        UltraToolbar1.DockedColumn = 0
        UltraToolbar1.DockedRow = 0
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1, ButtonTool3})
        resources.ApplyResources(Appearance53.FontData, "Appearance53.FontData")
        resources.ApplyResources(Appearance53, "Appearance53")
        Appearance53.ForceApplyResources = "FontData|"
        UltraToolbar1.Settings.Appearance = Appearance53
        resources.ApplyResources(UltraToolbar1, "UltraToolbar1")
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
        Appearance54.Image = Global.Clinic13.My.Resources.Resources.PurpleSquare
        resources.ApplyResources(Appearance54.FontData, "Appearance54.FontData")
        resources.ApplyResources(Appearance54, "Appearance54")
        Appearance54.ForceApplyResources = "FontData|"
        ButtonTool2.SharedPropsInternal.AppearancesSmall.Appearance = Appearance54
        resources.ApplyResources(ButtonTool2.SharedPropsInternal, "ButtonTool2.SharedPropsInternal")
        ButtonTool2.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool2.ForceApplyResources = "SharedPropsInternal"
        Appearance55.Image = CType(resources.GetObject("Appearance55.Image"), Object)
        resources.ApplyResources(Appearance55.FontData, "Appearance55.FontData")
        resources.ApplyResources(Appearance55, "Appearance55")
        Appearance55.ForceApplyResources = "FontData|"
        ButtonTool5.SharedPropsInternal.AppearancesSmall.Appearance = Appearance55
        resources.ApplyResources(ButtonTool5.SharedPropsInternal, "ButtonTool5.SharedPropsInternal")
        ButtonTool5.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool5.SharedPropsInternal.Enabled = False
        ButtonTool5.ForceApplyResources = "SharedPropsInternal"
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool2, ButtonTool5})
        '
        '_frmPosPermissionInApp_Toolbars_Dock_Area_Right
        '
        Me._frmPosPermissionInApp_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmPosPermissionInApp_Toolbars_Dock_Area_Right.BackColor = System.Drawing.SystemColors.Control
        Me._frmPosPermissionInApp_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._frmPosPermissionInApp_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmPosPermissionInApp_Toolbars_Dock_Area_Right, "_frmPosPermissionInApp_Toolbars_Dock_Area_Right")
        Me._frmPosPermissionInApp_Toolbars_Dock_Area_Right.Name = "_frmPosPermissionInApp_Toolbars_Dock_Area_Right"
        Me._frmPosPermissionInApp_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmPosPermissionInApp_Toolbars_Dock_Area_Top
        '
        Me._frmPosPermissionInApp_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmPosPermissionInApp_Toolbars_Dock_Area_Top.BackColor = System.Drawing.SystemColors.Control
        Me._frmPosPermissionInApp_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._frmPosPermissionInApp_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmPosPermissionInApp_Toolbars_Dock_Area_Top, "_frmPosPermissionInApp_Toolbars_Dock_Area_Top")
        Me._frmPosPermissionInApp_Toolbars_Dock_Area_Top.Name = "_frmPosPermissionInApp_Toolbars_Dock_Area_Top"
        Me._frmPosPermissionInApp_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmPosPermissionInApp_Toolbars_Dock_Area_Bottom
        '
        Me._frmPosPermissionInApp_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmPosPermissionInApp_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.SystemColors.Control
        Me._frmPosPermissionInApp_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._frmPosPermissionInApp_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmPosPermissionInApp_Toolbars_Dock_Area_Bottom, "_frmPosPermissionInApp_Toolbars_Dock_Area_Bottom")
        Me._frmPosPermissionInApp_Toolbars_Dock_Area_Bottom.Name = "_frmPosPermissionInApp_Toolbars_Dock_Area_Bottom"
        Me._frmPosPermissionInApp_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'dsApp
        '
        UltraDataColumn15.DataType = GetType(Integer)
        UltraDataColumn16.DataType = GetType(Integer)
        Me.dsApp.Band.Columns.AddRange(New Object() {UltraDataColumn12, UltraDataColumn13, UltraDataColumn14, UltraDataColumn15, UltraDataColumn16})
        '
        'grdPermission
        '
        Me.grdPermission.AllowDrop = True
        Me.grdPermission.DataSource = Me.dsPermission
        Appearance10.BackColor = System.Drawing.Color.WhiteSmoke
        Appearance10.BackColor2 = System.Drawing.Color.White
        Appearance10.BackHatchStyle = Infragistics.Win.BackHatchStyle.LightHorizontal
        resources.ApplyResources(Appearance10.FontData, "Appearance10.FontData")
        resources.ApplyResources(Appearance10, "Appearance10")
        Appearance10.ForceApplyResources = "FontData|"
        Me.grdPermission.DisplayLayout.Appearance = Appearance10
        UltraGridColumn1.Header.VisiblePosition = 0
        UltraGridColumn1.Hidden = True
        UltraGridColumn2.Header.VisiblePosition = 1
        UltraGridColumn2.Hidden = True
        UltraGridColumn3.Header.VisiblePosition = 2
        UltraGridColumn3.Hidden = True
        UltraGridColumn4.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance18, "Appearance18")
        resources.ApplyResources(Appearance18.FontData, "Appearance18.FontData")
        Appearance18.ForceApplyResources = "FontData|"
        UltraGridColumn4.CellAppearance = Appearance18
        UltraGridColumn4.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        resources.ApplyResources(Appearance21, "Appearance21")
        resources.ApplyResources(Appearance21.FontData, "Appearance21.FontData")
        Appearance21.ForceApplyResources = "FontData|"
        UltraGridColumn4.Header.Appearance = Appearance21
        resources.ApplyResources(UltraGridColumn4.Header, "UltraGridColumn4.Header")
        UltraGridColumn4.Header.VisiblePosition = 3
        UltraGridColumn4.Width = 134
        UltraGridColumn4.ForceApplyResources = "Header"
        resources.ApplyResources(Appearance22, "Appearance22")
        resources.ApplyResources(Appearance22.FontData, "Appearance22.FontData")
        Appearance22.ForceApplyResources = "FontData|"
        UltraGridColumn5.CellAppearance = Appearance22
        resources.ApplyResources(UltraGridColumn5.Header, "UltraGridColumn5.Header")
        UltraGridColumn5.Header.VisiblePosition = 4
        UltraGridColumn5.Width = 90
        UltraGridColumn5.ForceApplyResources = "Header"
        resources.ApplyResources(UltraGridColumn6.Header, "UltraGridColumn6.Header")
        UltraGridColumn6.Header.VisiblePosition = 5
        UltraGridColumn6.ForceApplyResources = "Header"
        resources.ApplyResources(Appearance23, "Appearance23")
        resources.ApplyResources(Appearance23.FontData, "Appearance23.FontData")
        Appearance23.ForceApplyResources = "FontData|"
        UltraGridColumn7.CellAppearance = Appearance23
        resources.ApplyResources(UltraGridColumn7.Header, "UltraGridColumn7.Header")
        UltraGridColumn7.Header.VisiblePosition = 6
        UltraGridColumn7.Width = 93
        UltraGridColumn7.ForceApplyResources = "Header"
        resources.ApplyResources(Appearance25, "Appearance25")
        resources.ApplyResources(Appearance25.FontData, "Appearance25.FontData")
        Appearance25.ForceApplyResources = "FontData|"
        UltraGridColumn8.CellAppearance = Appearance25
        resources.ApplyResources(UltraGridColumn8.Header, "UltraGridColumn8.Header")
        UltraGridColumn8.Header.VisiblePosition = 7
        UltraGridColumn8.Width = 100
        UltraGridColumn8.ForceApplyResources = "Header"
        UltraGridColumn9.Header.VisiblePosition = 8
        UltraGridColumn9.Hidden = True
        UltraGridBand2.Columns.AddRange(New Object() {UltraGridColumn1, UltraGridColumn2, UltraGridColumn3, UltraGridColumn4, UltraGridColumn5, UltraGridColumn6, UltraGridColumn7, UltraGridColumn8, UltraGridColumn9})
        UltraGridBand2.Header.Caption = resources.GetString("resource.Caption1")
        UltraGridBand2.HeaderVisible = True
        UltraGridBand2.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[True]
        Me.grdPermission.DisplayLayout.BandsSerializer.Add(UltraGridBand2)
        Me.grdPermission.DisplayLayout.InterBandSpacing = 10
        Me.grdPermission.DisplayLayout.Override.BorderStyleHeader = Infragistics.Win.UIElementBorderStyle.Etched
        Me.grdPermission.DisplayLayout.Override.BorderStyleRowSelector = Infragistics.Win.UIElementBorderStyle.Solid
        Appearance19.BackColor = System.Drawing.Color.Transparent
        resources.ApplyResources(Appearance19.FontData, "Appearance19.FontData")
        resources.ApplyResources(Appearance19, "Appearance19")
        Appearance19.ForceApplyResources = "FontData|"
        Me.grdPermission.DisplayLayout.Override.CardAreaAppearance = Appearance19
        Appearance20.BackColor = System.Drawing.Color.LightYellow
        Appearance20.BackColor2 = System.Drawing.Color.PaleGoldenrod
        Appearance20.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance20.FontData, "Appearance20.FontData")
        resources.ApplyResources(Appearance20, "Appearance20")
        Appearance20.ForceApplyResources = "FontData|"
        Me.grdPermission.DisplayLayout.Override.CellAppearance = Appearance20
        Appearance26.BackColor = System.Drawing.Color.DarkKhaki
        Appearance26.BackColor2 = System.Drawing.Color.SaddleBrown
        Appearance26.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance26.FontData, "Appearance26.FontData")
        Appearance26.ForeColor = System.Drawing.Color.WhiteSmoke
        Appearance26.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        resources.ApplyResources(Appearance26, "Appearance26")
        Appearance26.ForceApplyResources = "FontData|"
        Me.grdPermission.DisplayLayout.Override.HeaderAppearance = Appearance26
        Appearance32.BackColor = System.Drawing.Color.Transparent
        Appearance32.ForeColor = System.Drawing.Color.SaddleBrown
        resources.ApplyResources(Appearance32.FontData, "Appearance32.FontData")
        resources.ApplyResources(Appearance32, "Appearance32")
        Appearance32.ForceApplyResources = "FontData|"
        Me.grdPermission.DisplayLayout.Override.RowSelectorAppearance = Appearance32
        Me.grdPermission.DisplayLayout.Override.RowSelectorWidth = 10
        Me.grdPermission.DisplayLayout.Override.RowSpacingAfter = 3
        Me.grdPermission.DisplayLayout.Override.RowSpacingBefore = 3
        Appearance33.BackColor = System.Drawing.Color.SaddleBrown
        Appearance33.BackGradientStyle = Infragistics.Win.GradientStyle.None
        Appearance33.BackHatchStyle = Infragistics.Win.BackHatchStyle.None
        Appearance33.ForeColor = System.Drawing.Color.PaleGoldenrod
        resources.ApplyResources(Appearance33.FontData, "Appearance33.FontData")
        resources.ApplyResources(Appearance33, "Appearance33")
        Appearance33.ForceApplyResources = "FontData|"
        Me.grdPermission.DisplayLayout.Override.SelectedRowAppearance = Appearance33
        Me.grdPermission.DisplayLayout.RowConnectorColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.grdPermission.DisplayLayout.RowConnectorStyle = Infragistics.Win.UltraWinGrid.RowConnectorStyle.Solid
        Me.grdPermission.DisplayLayout.ViewStyle = Infragistics.Win.UltraWinGrid.ViewStyle.SingleBand
        resources.ApplyResources(Me.grdPermission, "grdPermission")
        Me.grdPermission.Name = "grdPermission"
        resources.ApplyResources(UltraToolTipInfo2, "UltraToolTipInfo2")
        Me.UltraToolTipManager1.SetUltraToolTip(Me.grdPermission, UltraToolTipInfo2)
        Me.grdPermission.UpdateMode = Infragistics.Win.UltraWinGrid.UpdateMode.OnCellChangeOrLostFocus
        '
        'dsPermission
        '
        UltraDataColumn3.AllowDBNull = Infragistics.Win.DefaultableBoolean.[True]
        UltraDataColumn3.DataType = GetType(System.Guid)
        UltraDataColumn5.DataType = GetType(Integer)
        UltraDataColumn7.DataType = GetType(Boolean)
        UltraDataColumn8.DataType = GetType(Boolean)
        UltraDataColumn9.DataType = GetType(Boolean)
        UltraDataColumn10.DataType = GetType(Boolean)
        UltraDataColumn11.DataType = GetType(Boolean)
        Me.dsPermission.Band.Columns.AddRange(New Object() {UltraDataColumn3, UltraDataColumn4, UltraDataColumn5, UltraDataColumn6, UltraDataColumn7, UltraDataColumn8, UltraDataColumn9, UltraDataColumn10, UltraDataColumn11})
        '
        'grdPosition
        '
        Me.grdPosition.AllowDrop = True
        Me.grdPosition.DataSource = Me.dsPosition
        Appearance2.BackColor = System.Drawing.Color.White
        resources.ApplyResources(Appearance2.FontData, "Appearance2.FontData")
        resources.ApplyResources(Appearance2, "Appearance2")
        Appearance2.ForceApplyResources = "FontData|"
        Me.grdPosition.DisplayLayout.Appearance = Appearance2
        UltraGridColumn10.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn10.Header.VisiblePosition = 0
        UltraGridColumn10.Hidden = True
        UltraGridColumn11.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance27, "Appearance27")
        resources.ApplyResources(Appearance27.FontData, "Appearance27.FontData")
        Appearance27.ForceApplyResources = "FontData|"
        UltraGridColumn11.Header.Appearance = Appearance27
        resources.ApplyResources(UltraGridColumn11.Header, "UltraGridColumn11.Header")
        UltraGridColumn11.Header.VisiblePosition = 1
        UltraGridColumn11.Width = 157
        UltraGridColumn11.ForceApplyResources = "Header"
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn10, UltraGridColumn11})
        UltraGridBand1.Header.Caption = resources.GetString("resource.Caption")
        UltraGridBand1.HeaderVisible = True
        UltraGridBand1.Override.AllowDelete = Infragistics.Win.DefaultableBoolean.[False]
        UltraGridBand1.Override.AllowUpdate = Infragistics.Win.DefaultableBoolean.[False]
        UltraGridBand1.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        UltraGridBand1.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[True]
        UltraGridBand1.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.ExtendedAutoDrag
        Me.grdPosition.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Me.grdPosition.DisplayLayout.Override.AllowAddNew = Infragistics.Win.UltraWinGrid.AllowAddNew.No
        Me.grdPosition.DisplayLayout.Override.AllowDelete = Infragistics.Win.DefaultableBoolean.[False]
        Me.grdPosition.DisplayLayout.Override.AllowUpdate = Infragistics.Win.DefaultableBoolean.[False]
        Appearance6.BackColor = System.Drawing.Color.Transparent
        resources.ApplyResources(Appearance6.FontData, "Appearance6.FontData")
        resources.ApplyResources(Appearance6, "Appearance6")
        Appearance6.ForceApplyResources = "FontData|"
        Me.grdPosition.DisplayLayout.Override.CardAreaAppearance = Appearance6
        Me.grdPosition.DisplayLayout.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        Me.grdPosition.DisplayLayout.Override.ColumnAutoSizeMode = Infragistics.Win.UltraWinGrid.ColumnAutoSizeMode.AllRowsInBand
        Appearance7.BackColor = System.Drawing.Color.FromArgb(CType(CType(175, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(130, Byte), Integer))
        Appearance7.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer), CType(CType(68, Byte), Integer))
        Appearance7.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance7.FontData, "Appearance7.FontData")
        Appearance7.ForeColor = System.Drawing.Color.White
        Appearance7.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        resources.ApplyResources(Appearance7, "Appearance7")
        Appearance7.ForceApplyResources = "FontData|"
        Me.grdPosition.DisplayLayout.Override.HeaderAppearance = Appearance7
        Me.grdPosition.DisplayLayout.Override.HeaderClickAction = Infragistics.Win.UltraWinGrid.HeaderClickAction.SortMulti
        Appearance8.BackColor = System.Drawing.Color.FromArgb(CType(CType(175, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(130, Byte), Integer))
        Appearance8.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer), CType(CType(68, Byte), Integer))
        Appearance8.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance8.FontData, "Appearance8.FontData")
        resources.ApplyResources(Appearance8, "Appearance8")
        Appearance8.ForceApplyResources = "FontData|"
        Me.grdPosition.DisplayLayout.Override.RowSelectorAppearance = Appearance8
        Me.grdPosition.DisplayLayout.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[True]
        Appearance9.BackColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(148, Byte), Integer))
        Appearance9.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(149, Byte), Integer), CType(CType(21, Byte), Integer))
        Appearance9.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance9.FontData, "Appearance9.FontData")
        resources.ApplyResources(Appearance9, "Appearance9")
        Appearance9.ForceApplyResources = "FontData|"
        Me.grdPosition.DisplayLayout.Override.SelectedRowAppearance = Appearance9
        Me.grdPosition.DisplayLayout.Override.SelectTypeCell = Infragistics.Win.UltraWinGrid.SelectType.None
        Me.grdPosition.DisplayLayout.Override.SelectTypeCol = Infragistics.Win.UltraWinGrid.SelectType.None
        Me.grdPosition.DisplayLayout.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
        Me.grdPosition.DisplayLayout.ScrollBounds = Infragistics.Win.UltraWinGrid.ScrollBounds.ScrollToFill
        Me.grdPosition.DisplayLayout.ScrollStyle = Infragistics.Win.UltraWinGrid.ScrollStyle.Immediate
        Me.grdPosition.DisplayLayout.TabNavigation = Infragistics.Win.UltraWinGrid.TabNavigation.NextControl
        Me.grdPosition.DisplayLayout.ViewStyle = Infragistics.Win.UltraWinGrid.ViewStyle.SingleBand
        resources.ApplyResources(Me.grdPosition, "grdPosition")
        Me.grdPosition.Name = "grdPosition"
        resources.ApplyResources(UltraToolTipInfo1, "UltraToolTipInfo1")
        Me.UltraToolTipManager1.SetUltraToolTip(Me.grdPosition, UltraToolTipInfo1)
        '
        'dsPosition
        '
        UltraDataColumn1.DataType = GetType(Integer)
        Me.dsPosition.Band.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2})
        '
        'btnCancel
        '
        Me.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
        resources.ApplyResources(Me.btnCancel, "btnCancel")
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.UseVisualStyleBackColor = True
        '
        'UltraToolTipManager1
        '
        Me.UltraToolTipManager1.ContainingControl = Me
        '
        'bwLoadPermission
        '
        '
        'bwLoadApp
        '
        '
        'bwLoadPosition
        '
        '
        'bwUpdate
        '
        '
        'treApps
        '
        resources.ApplyResources(Appearance24.FontData, "Appearance24.FontData")
        resources.ApplyResources(Appearance24, "Appearance24")
        Appearance24.ForceApplyResources = "FontData|"
        Me.treApps.Appearance = Appearance24
        resources.ApplyResources(Me.treApps, "treApps")
        Me.treApps.Name = "treApps"
        Me.treApps.ViewStyle = Infragistics.Win.UltraWinTree.ViewStyle.Standard
        '
        'pnlAppList
        '
        Me.pnlAppList.Controls.Add(Me.treApps)
        resources.ApplyResources(Me.pnlAppList, "pnlAppList")
        Me.pnlAppList.Name = "pnlAppList"
        '
        'pnlPermission
        '
        Me.pnlPermission.Controls.Add(Me.grdPermission)
        resources.ApplyResources(Me.pnlPermission, "pnlPermission")
        Me.pnlPermission.Name = "pnlPermission"
        '
        'UltraSplitter1
        '
        resources.ApplyResources(Me.UltraSplitter1, "UltraSplitter1")
        Me.UltraSplitter1.Name = "UltraSplitter1"
        Me.UltraSplitter1.RestoreExtent = 0
        '
        'UltraSplitter2
        '
        resources.ApplyResources(Me.UltraSplitter2, "UltraSplitter2")
        Me.UltraSplitter2.Name = "UltraSplitter2"
        Me.UltraSplitter2.RestoreExtent = 0
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.grdPosition)
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Name = "Panel1"
        '
        'frmPosPermissionInApp_New
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.btnCancel
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.UltraSplitter2)
        Me.Controls.Add(Me.pnlPermission)
        Me.Controls.Add(Me.UltraSplitter1)
        Me.Controls.Add(Me.pnlAppList)
        Me.Controls.Add(Me.btnCancel)
        Me.Controls.Add(Me._frmPosPermissionInApp_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._frmPosPermissionInApp_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._frmPosPermissionInApp_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me._frmPosPermissionInApp_Toolbars_Dock_Area_Top)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmPosPermissionInApp_New"
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsApp, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.grdPermission, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsPermission, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.grdPosition, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsPosition, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.treApps, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlAppList.ResumeLayout(False)
        CType(Me.dsApps, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlPermission.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents _frmPosPermissionInApp_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmPosPermissionInApp_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmPosPermissionInApp_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmPosPermissionInApp_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents dsApp As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents grdPermission As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents dsPermission As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents grdPosition As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents dsPosition As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents btnCancel As System.Windows.Forms.Button
    Friend WithEvents UltraToolTipManager1 As Infragistics.Win.UltraWinToolTip.UltraToolTipManager
    Friend WithEvents bwLoadPermission As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwLoadApp As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwLoadPosition As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwUpdate As System.ComponentModel.BackgroundWorker
    Friend WithEvents pnlAppList As System.Windows.Forms.Panel
    Friend WithEvents treApps As Infragistics.Win.UltraWinTree.UltraTree
    Friend WithEvents dsApps As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents UltraSplitter2 As Infragistics.Win.Misc.UltraSplitter
    Friend WithEvents pnlPermission As System.Windows.Forms.Panel
    Friend WithEvents UltraSplitter1 As Infragistics.Win.Misc.UltraSplitter
End Class
