<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmIdleTimeoutSetting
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
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("UltraToolbar1")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("關閉")
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("儲存變更")
        Dim ButtonTool3 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("關閉")
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool4 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("儲存變更")
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmIdleTimeoutSetting))
        Dim Appearance22 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
        Dim UltraGridColumn1 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("CompName")
        Dim UltraGridColumn2 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("CreateUser")
        Dim UltraGridColumn3 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("CreateDate")
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance25 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance26 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance27 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance28 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("CompName")
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("CreateUser")
        Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("CreateDate")
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ValueListItem1 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem2 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me.frmIdleTimeoutSetting_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        Me.grdList = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsList = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.btnRemoveComp = New Infragistics.Win.Misc.UltraButton()
        Me.btnAddOtherComp = New Infragistics.Win.Misc.UltraButton()
        Me.btnAddCurrentComp = New Infragistics.Win.Misc.UltraButton()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.UltraLabel5 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel4 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.cboStatus = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtInterval = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me._frmIdleTimeoutSetting_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmIdleTimeoutSetting_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmIdleTimeoutSetting_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmIdleTimeoutSetting_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.bwUpdate = New System.ComponentModel.BackgroundWorker()
        Me.bwInitialLoad = New System.ComponentModel.BackgroundWorker()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.frmIdleTimeoutSetting_Fill_Panel.ClientArea.SuspendLayout()
        Me.frmIdleTimeoutSetting_Fill_Panel.SuspendLayout()
        CType(Me.grdList, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsList, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel5.SuspendLayout()
        Me.Panel4.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.Panel3.SuspendLayout()
        CType(Me.cboStatus, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.txtInterval, System.ComponentModel.ISupportInitialize).BeginInit()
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
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1, ButtonTool2})
        UltraToolbar1.Text = "UltraToolbar1"
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
        Appearance12.Image = Global.Clinic13.My.Resources.Resources.ExitForm
        ButtonTool3.SharedPropsInternal.AppearancesSmall.Appearance = Appearance12
        ButtonTool3.SharedPropsInternal.Caption = "關閉"
        ButtonTool3.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        Appearance13.Image = CType(resources.GetObject("Appearance13.Image"), Object)
        ButtonTool4.SharedPropsInternal.AppearancesSmall.Appearance = Appearance13
        ButtonTool4.SharedPropsInternal.Caption = "儲存變更"
        ButtonTool4.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool3, ButtonTool4})
        '
        'frmIdleTimeoutSetting_Fill_Panel
        '
        '
        'frmIdleTimeoutSetting_Fill_Panel.ClientArea
        '
        Me.frmIdleTimeoutSetting_Fill_Panel.ClientArea.Controls.Add(Me.grdList)
        Me.frmIdleTimeoutSetting_Fill_Panel.ClientArea.Controls.Add(Me.Panel5)
        Me.frmIdleTimeoutSetting_Fill_Panel.ClientArea.Controls.Add(Me.Panel4)
        Me.frmIdleTimeoutSetting_Fill_Panel.ClientArea.Controls.Add(Me.Panel2)
        Me.frmIdleTimeoutSetting_Fill_Panel.ClientArea.Controls.Add(Me.Panel1)
        Me.frmIdleTimeoutSetting_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        Me.frmIdleTimeoutSetting_Fill_Panel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.frmIdleTimeoutSetting_Fill_Panel.Location = New System.Drawing.Point(0, 29)
        Me.frmIdleTimeoutSetting_Fill_Panel.Name = "frmIdleTimeoutSetting_Fill_Panel"
        Me.frmIdleTimeoutSetting_Fill_Panel.Size = New System.Drawing.Size(416, 313)
        Me.frmIdleTimeoutSetting_Fill_Panel.TabIndex = 0
        '
        'grdList
        '
        Me.grdList.DataSource = Me.dsList
        Appearance22.BackColor = System.Drawing.Color.White
        Me.grdList.DisplayLayout.Appearance = Appearance22
        UltraGridColumn1.Header.Caption = "電腦名稱"
        UltraGridColumn1.Header.VisiblePosition = 0
        UltraGridColumn1.Width = 181
        UltraGridColumn2.Header.Caption = "建立人員"
        UltraGridColumn2.Header.VisiblePosition = 1
        UltraGridColumn2.Width = 82
        UltraGridColumn3.Header.Caption = "建立日期"
        UltraGridColumn3.Header.VisiblePosition = 2
        UltraGridColumn3.Width = 135
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn1, UltraGridColumn2, UltraGridColumn3})
        Appearance3.FontData.SizeInPoints = 11.0!
        UltraGridBand1.Override.CellAppearance = Appearance3
        UltraGridBand1.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        Appearance4.FontData.SizeInPoints = 11.0!
        UltraGridBand1.Override.HeaderAppearance = Appearance4
        UltraGridBand1.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
        Me.grdList.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Me.grdList.DisplayLayout.Override.AllowAddNew = Infragistics.Win.UltraWinGrid.AllowAddNew.No
        Me.grdList.DisplayLayout.Override.AllowDelete = Infragistics.Win.DefaultableBoolean.[False]
        Me.grdList.DisplayLayout.Override.AllowUpdate = Infragistics.Win.DefaultableBoolean.[False]
        Me.grdList.DisplayLayout.Override.BorderStyleCell = Infragistics.Win.UIElementBorderStyle.None
        Appearance25.BackColor = System.Drawing.Color.Transparent
        Me.grdList.DisplayLayout.Override.CardAreaAppearance = Appearance25
        Me.grdList.DisplayLayout.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        Me.grdList.DisplayLayout.Override.CellPadding = 3
        Me.grdList.DisplayLayout.Override.ColumnAutoSizeMode = Infragistics.Win.UltraWinGrid.ColumnAutoSizeMode.AllRowsInBand
        Appearance26.TextHAlignAsString = "Left"
        Me.grdList.DisplayLayout.Override.HeaderAppearance = Appearance26
        Me.grdList.DisplayLayout.Override.HeaderClickAction = Infragistics.Win.UltraWinGrid.HeaderClickAction.SortMulti
        Appearance27.BorderColor = System.Drawing.Color.LightGray
        Appearance27.TextVAlignAsString = "Middle"
        Me.grdList.DisplayLayout.Override.RowAppearance = Appearance27
        Me.grdList.DisplayLayout.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[False]
        Appearance28.BackColor = System.Drawing.Color.LightSteelBlue
        Appearance28.BorderColor = System.Drawing.Color.Black
        Appearance28.ForeColor = System.Drawing.Color.Black
        Me.grdList.DisplayLayout.Override.SelectedRowAppearance = Appearance28
        Me.grdList.DisplayLayout.Override.SelectTypeCell = Infragistics.Win.UltraWinGrid.SelectType.None
        Me.grdList.DisplayLayout.Override.SelectTypeCol = Infragistics.Win.UltraWinGrid.SelectType.None
        Me.grdList.DisplayLayout.RowConnectorStyle = Infragistics.Win.UltraWinGrid.RowConnectorStyle.None
        Me.grdList.DisplayLayout.ScrollBounds = Infragistics.Win.UltraWinGrid.ScrollBounds.ScrollToFill
        Me.grdList.DisplayLayout.ScrollStyle = Infragistics.Win.UltraWinGrid.ScrollStyle.Immediate
        Me.grdList.DisplayLayout.TabNavigation = Infragistics.Win.UltraWinGrid.TabNavigation.NextControl
        Me.grdList.DisplayLayout.ViewStyle = Infragistics.Win.UltraWinGrid.ViewStyle.SingleBand
        Me.grdList.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdList.Location = New System.Drawing.Point(0, 158)
        Me.grdList.Name = "grdList"
        Me.grdList.Size = New System.Drawing.Size(416, 155)
        Me.grdList.TabIndex = 4
        '
        'dsList
        '
        UltraDataColumn3.DataType = GetType(Date)
        Me.dsList.Band.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3})
        '
        'Panel5
        '
        Me.Panel5.Controls.Add(Me.btnRemoveComp)
        Me.Panel5.Controls.Add(Me.btnAddOtherComp)
        Me.Panel5.Controls.Add(Me.btnAddCurrentComp)
        Me.Panel5.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel5.Location = New System.Drawing.Point(0, 120)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Size = New System.Drawing.Size(416, 38)
        Me.Panel5.TabIndex = 3
        '
        'btnRemoveComp
        '
        Me.btnRemoveComp.ButtonStyle = Infragistics.Win.UIElementButtonStyle.Button3D
        Me.btnRemoveComp.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnRemoveComp.Font = New System.Drawing.Font("Microsoft Sans Serif", 11!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136,Byte))
        Me.btnRemoveComp.Location = New System.Drawing.Point(270, 0)
        Me.btnRemoveComp.Name = "btnRemoveComp"
        Me.btnRemoveComp.Size = New System.Drawing.Size(134, 38)
        Me.btnRemoveComp.TabIndex = 2
        Me.btnRemoveComp.Text = "從清單移除電腦"
        '
        'btnAddOtherComp
        '
        Me.btnAddOtherComp.ButtonStyle = Infragistics.Win.UIElementButtonStyle.Button3D
        Me.btnAddOtherComp.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnAddOtherComp.Font = New System.Drawing.Font("Microsoft Sans Serif", 11!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136,Byte))
        Me.btnAddOtherComp.Location = New System.Drawing.Point(119, 0)
        Me.btnAddOtherComp.Name = "btnAddOtherComp"
        Me.btnAddOtherComp.Size = New System.Drawing.Size(151, 38)
        Me.btnAddOtherComp.TabIndex = 0
        Me.btnAddOtherComp.Text = "加入其它電腦"
        '
        'btnAddCurrentComp
        '
        Me.btnAddCurrentComp.ButtonStyle = Infragistics.Win.UIElementButtonStyle.Button3D
        Me.btnAddCurrentComp.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnAddCurrentComp.Font = New System.Drawing.Font("Microsoft Sans Serif", 11!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136,Byte))
        Me.btnAddCurrentComp.Location = New System.Drawing.Point(0, 0)
        Me.btnAddCurrentComp.Name = "btnAddCurrentComp"
        Me.btnAddCurrentComp.Size = New System.Drawing.Size(119, 38)
        Me.btnAddCurrentComp.TabIndex = 1
        Me.btnAddCurrentComp.Text = "加入這台電腦"
        '
        'Panel4
        '
        Me.Panel4.Controls.Add(Me.UltraLabel5)
        Me.Panel4.Controls.Add(Me.UltraLabel4)
        Me.Panel4.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel4.Location = New System.Drawing.Point(0, 66)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(416, 54)
        Me.Panel4.TabIndex = 2
        '
        'UltraLabel5
        '
        Appearance1.BackColor = System.Drawing.Color.Black
        Appearance1.FontData.SizeInPoints = 11!
        Appearance1.ForeColor = System.Drawing.Color.Yellow
        Appearance1.TextHAlignAsString = "Center"
        Appearance1.TextVAlignAsString = "Middle"
        Me.UltraLabel5.Appearance = Appearance1
        Me.UltraLabel5.Dock = System.Windows.Forms.DockStyle.Top
        Me.UltraLabel5.Location = New System.Drawing.Point(0, 30)
        Me.UltraLabel5.Name = "UltraLabel5"
        Me.UltraLabel5.Size = New System.Drawing.Size(416, 24)
        Me.UltraLabel5.TabIndex = 1
        Me.UltraLabel5.Text = "(清單內的電腦不受自動登出的影響)"
        '
        'UltraLabel4
        '
        Appearance2.BackColor = System.Drawing.Color.Black
        Appearance2.FontData.BoldAsString = "True"
        Appearance2.FontData.SizeInPoints = 11!
        Appearance2.ForeColor = System.Drawing.Color.White
        Appearance2.TextHAlignAsString = "Center"
        Appearance2.TextVAlignAsString = "Bottom"
        Me.UltraLabel4.Appearance = Appearance2
        Me.UltraLabel4.Dock = System.Windows.Forms.DockStyle.Top
        Me.UltraLabel4.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel4.Name = "UltraLabel4"
        Me.UltraLabel4.Size = New System.Drawing.Size(416, 30)
        Me.UltraLabel4.TabIndex = 0
        Me.UltraLabel4.Text = "例外清單"
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.Panel3)
        Me.Panel2.Controls.Add(Me.UltraLabel2)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel2.Location = New System.Drawing.Point(0, 33)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(416, 33)
        Me.Panel2.TabIndex = 1
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.cboStatus)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel3.Location = New System.Drawing.Point(151, 0)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(265, 33)
        Me.Panel3.TabIndex = 3
        '
        'cboStatus
        '
        Me.cboStatus.Dock = System.Windows.Forms.DockStyle.Left
        Me.cboStatus.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cboStatus.Font = New System.Drawing.Font("Microsoft Sans Serif", 11!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136,Byte))
        ValueListItem1.DataValue = true
        ValueListItem1.DisplayText = "啟動"
        ValueListItem2.DataValue = false
        ValueListItem2.DisplayText = "關閉"
        Me.cboStatus.Items.AddRange(New Infragistics.Win.ValueListItem() {ValueListItem1, ValueListItem2})
        Me.cboStatus.Location = New System.Drawing.Point(0, 0)
        Me.cboStatus.Name = "cboStatus"
        Me.cboStatus.Size = New System.Drawing.Size(76, 26)
        Me.cboStatus.TabIndex = 0
        '
        'UltraLabel2
        '
        Appearance14.TextVAlignAsString = "Middle"
        Me.UltraLabel2.Appearance = Appearance14
        Me.UltraLabel2.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel2.Font = New System.Drawing.Font("Microsoft Sans Serif", 11!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136,Byte))
        Me.UltraLabel2.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel2.Name = "UltraLabel2"
        Me.UltraLabel2.Size = New System.Drawing.Size(151, 33)
        Me.UltraLabel2.TabIndex = 2
        Me.UltraLabel2.Text = "系統自動登出狀態"
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.UltraLabel3)
        Me.Panel1.Controls.Add(Me.txtInterval)
        Me.Panel1.Controls.Add(Me.UltraLabel1)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(416, 33)
        Me.Panel1.TabIndex = 0
        '
        'UltraLabel3
        '
        Appearance16.TextVAlignAsString = "Middle"
        Me.UltraLabel3.Appearance = Appearance16
        Me.UltraLabel3.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel3.Font = New System.Drawing.Font("Microsoft Sans Serif", 11!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136,Byte))
        Me.UltraLabel3.Location = New System.Drawing.Point(233, 0)
        Me.UltraLabel3.Name = "UltraLabel3"
        Me.UltraLabel3.Size = New System.Drawing.Size(178, 33)
        Me.UltraLabel3.TabIndex = 2
        Me.UltraLabel3.Text = "分鐘"
        '
        'txtInterval
        '
        Appearance15.TextHAlignAsString = "Center"
        Appearance15.TextVAlignAsString = "Middle"
        Me.txtInterval.Appearance = Appearance15
        Me.txtInterval.Dock = System.Windows.Forms.DockStyle.Left
        Me.txtInterval.Font = New System.Drawing.Font("Microsoft Sans Serif", 11!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136,Byte))
        Me.txtInterval.Location = New System.Drawing.Point(178, 0)
        Me.txtInterval.Name = "txtInterval"
        Me.txtInterval.Size = New System.Drawing.Size(55, 26)
        Me.txtInterval.TabIndex = 1
        Me.txtInterval.Text = "5"
        '
        'UltraLabel1
        '
        Appearance17.TextVAlignAsString = "Middle"
        Me.UltraLabel1.Appearance = Appearance17
        Me.UltraLabel1.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 11!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136,Byte))
        Me.UltraLabel1.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel1.Name = "UltraLabel1"
        Me.UltraLabel1.Size = New System.Drawing.Size(178, 33)
        Me.UltraLabel1.TabIndex = 0
        Me.UltraLabel1.Text = "系統閒置時間自動登出"
        '
        '_frmIdleTimeoutSetting_Toolbars_Dock_Area_Left
        '
        Me._frmIdleTimeoutSetting_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmIdleTimeoutSetting_Toolbars_Dock_Area_Left.BackColor = System.Drawing.SystemColors.Control
        Me._frmIdleTimeoutSetting_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._frmIdleTimeoutSetting_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmIdleTimeoutSetting_Toolbars_Dock_Area_Left.Location = New System.Drawing.Point(0, 29)
        Me._frmIdleTimeoutSetting_Toolbars_Dock_Area_Left.Name = "_frmIdleTimeoutSetting_Toolbars_Dock_Area_Left"
        Me._frmIdleTimeoutSetting_Toolbars_Dock_Area_Left.Size = New System.Drawing.Size(0, 313)
        Me._frmIdleTimeoutSetting_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmIdleTimeoutSetting_Toolbars_Dock_Area_Right
        '
        Me._frmIdleTimeoutSetting_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmIdleTimeoutSetting_Toolbars_Dock_Area_Right.BackColor = System.Drawing.SystemColors.Control
        Me._frmIdleTimeoutSetting_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._frmIdleTimeoutSetting_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmIdleTimeoutSetting_Toolbars_Dock_Area_Right.Location = New System.Drawing.Point(416, 29)
        Me._frmIdleTimeoutSetting_Toolbars_Dock_Area_Right.Name = "_frmIdleTimeoutSetting_Toolbars_Dock_Area_Right"
        Me._frmIdleTimeoutSetting_Toolbars_Dock_Area_Right.Size = New System.Drawing.Size(0, 313)
        Me._frmIdleTimeoutSetting_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmIdleTimeoutSetting_Toolbars_Dock_Area_Top
        '
        Me._frmIdleTimeoutSetting_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmIdleTimeoutSetting_Toolbars_Dock_Area_Top.BackColor = System.Drawing.SystemColors.Control
        Me._frmIdleTimeoutSetting_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._frmIdleTimeoutSetting_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmIdleTimeoutSetting_Toolbars_Dock_Area_Top.Location = New System.Drawing.Point(0, 0)
        Me._frmIdleTimeoutSetting_Toolbars_Dock_Area_Top.Name = "_frmIdleTimeoutSetting_Toolbars_Dock_Area_Top"
        Me._frmIdleTimeoutSetting_Toolbars_Dock_Area_Top.Size = New System.Drawing.Size(416, 29)
        Me._frmIdleTimeoutSetting_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmIdleTimeoutSetting_Toolbars_Dock_Area_Bottom
        '
        Me._frmIdleTimeoutSetting_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmIdleTimeoutSetting_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.SystemColors.Control
        Me._frmIdleTimeoutSetting_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._frmIdleTimeoutSetting_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmIdleTimeoutSetting_Toolbars_Dock_Area_Bottom.Location = New System.Drawing.Point(0, 342)
        Me._frmIdleTimeoutSetting_Toolbars_Dock_Area_Bottom.Name = "_frmIdleTimeoutSetting_Toolbars_Dock_Area_Bottom"
        Me._frmIdleTimeoutSetting_Toolbars_Dock_Area_Bottom.Size = New System.Drawing.Size(416, 0)
        Me._frmIdleTimeoutSetting_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'bwUpdate
        '
        '
        'bwInitialLoad
        '
        '
        'frmIdleTimeoutSetting
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(416, 342)
        Me.Controls.Add(Me.frmIdleTimeoutSetting_Fill_Panel)
        Me.Controls.Add(Me._frmIdleTimeoutSetting_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._frmIdleTimeoutSetting_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._frmIdleTimeoutSetting_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me._frmIdleTimeoutSetting_Toolbars_Dock_Area_Top)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.KeyPreview = true
        Me.Name = "frmIdleTimeoutSetting"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "系統閒置自動登出設定"
        CType(Me.UltraToolbarsManager1,System.ComponentModel.ISupportInitialize).EndInit
        Me.frmIdleTimeoutSetting_Fill_Panel.ClientArea.ResumeLayout(false)
        Me.frmIdleTimeoutSetting_Fill_Panel.ResumeLayout(false)
        CType(Me.grdList,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.dsList,System.ComponentModel.ISupportInitialize).EndInit
        Me.Panel5.ResumeLayout(false)
        Me.Panel4.ResumeLayout(false)
        Me.Panel2.ResumeLayout(false)
        Me.Panel3.ResumeLayout(false)
        Me.Panel3.PerformLayout
        CType(Me.cboStatus,System.ComponentModel.ISupportInitialize).EndInit
        Me.Panel1.ResumeLayout(false)
        Me.Panel1.PerformLayout
        CType(Me.txtInterval,System.ComponentModel.ISupportInitialize).EndInit
        Me.ResumeLayout(false)

End Sub

    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents frmIdleTimeoutSetting_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents _frmIdleTimeoutSetting_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmIdleTimeoutSetting_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmIdleTimeoutSetting_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmIdleTimeoutSetting_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents cboStatus As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel3 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtInterval As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents bwUpdate As System.ComponentModel.BackgroundWorker
    Friend WithEvents grdList As UltraGrid
    Friend WithEvents Panel5 As Panel
    Friend WithEvents btnRemoveComp As Infragistics.Win.Misc.UltraButton
    Friend WithEvents btnAddOtherComp As Infragistics.Win.Misc.UltraButton
    Friend WithEvents btnAddCurrentComp As Infragistics.Win.Misc.UltraButton
    Friend WithEvents Panel4 As Panel
    Friend WithEvents UltraLabel5 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel4 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents dsList As UltraDataSource
    Friend WithEvents bwInitialLoad As System.ComponentModel.BackgroundWorker
End Class
