<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frm療程項目設定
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm療程項目設定))
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("UltraToolbar1")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuClose")
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuClose")
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.pnlHealMaster = New System.Windows.Forms.Panel()
        Me.pnlHealItem = New System.Windows.Forms.Panel()
        Me.lbxHealItem = New System.Windows.Forms.ListBox()
        Me.HealItemCMenu = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.新增ToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripMenuItem2 = New System.Windows.Forms.ToolStripMenuItem()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.btnAddItem = New System.Windows.Forms.Button()
        Me.btnDelItem = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.UltraSplitter1 = New Infragistics.Win.Misc.UltraSplitter()
        Me.pnlMaster = New System.Windows.Forms.Panel()
        Me.lbxHealMaster = New System.Windows.Forms.ListBox()
        Me.HealMasterCMenu = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.新增ToolStripMenuItem2 = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuDelete = New System.Windows.Forms.ToolStripMenuItem()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.btnAddMaster = New System.Windows.Forms.Button()
        Me.btnDelMaster = New System.Windows.Forms.Button()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.pnlHealDetail = New System.Windows.Forms.Panel()
        Me.lbxHealDetail = New System.Windows.Forms.ListBox()
        Me.HealDetailCMenu = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.新增ToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripMenuItem4 = New System.Windows.Forms.ToolStripMenuItem()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnAddDetail = New System.Windows.Forms.Button()
        Me.btnDelDetail = New System.Windows.Forms.Button()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.pnlContent = New System.Windows.Forms.Panel()
        Me.ImageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.bsMaster = New System.Windows.Forms.BindingSource(Me.components)
        Me.bsItem = New System.Windows.Forms.BindingSource(Me.components)
        Me.bsDetail = New System.Windows.Forms.BindingSource(Me.components)
        Me._HealItemSetting_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me._HealItemSetting_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._HealItemSetting_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._HealItemSetting_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.bwInitLoad = New System.ComponentModel.BackgroundWorker()
        Me.pnlHealPart = New System.Windows.Forms.Panel()
        Me.lbxHealPart = New System.Windows.Forms.ListBox()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.pnlLeftOption = New System.Windows.Forms.Panel()
        Me.UltraSplitter2 = New Infragistics.Win.Misc.UltraSplitter()
        Me.pnlHealMaster.SuspendLayout()
        Me.pnlHealItem.SuspendLayout()
        Me.HealItemCMenu.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.pnlMaster.SuspendLayout()
        Me.HealMasterCMenu.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.pnlHealDetail.SuspendLayout()
        Me.HealDetailCMenu.SuspendLayout()
        Me.Panel1.SuspendLayout()
        CType(Me.bsMaster, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.bsItem, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.bsDetail, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlHealPart.SuspendLayout()
        Me.Panel5.SuspendLayout()
        Me.pnlLeftOption.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlHealMaster
        '
        Me.pnlHealMaster.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.pnlHealMaster.Controls.Add(Me.pnlHealItem)
        Me.pnlHealMaster.Controls.Add(Me.UltraSplitter1)
        Me.pnlHealMaster.Controls.Add(Me.pnlMaster)
        resources.ApplyResources(Me.pnlHealMaster, "pnlHealMaster")
        Me.pnlHealMaster.Name = "pnlHealMaster"
        '
        'pnlHealItem
        '
        Me.pnlHealItem.Controls.Add(Me.lbxHealItem)
        Me.pnlHealItem.Controls.Add(Me.Panel2)
        Me.pnlHealItem.Controls.Add(Me.Label1)
        resources.ApplyResources(Me.pnlHealItem, "pnlHealItem")
        Me.pnlHealItem.Name = "pnlHealItem"
        '
        'lbxHealItem
        '
        Me.lbxHealItem.ContextMenuStrip = Me.HealItemCMenu
        resources.ApplyResources(Me.lbxHealItem, "lbxHealItem")
        Me.lbxHealItem.FormattingEnabled = True
        Me.lbxHealItem.Name = "lbxHealItem"
        '
        'HealItemCMenu
        '
        Me.HealItemCMenu.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.HealItemCMenu.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.新增ToolStripMenuItem1, Me.ToolStripMenuItem2})
        Me.HealItemCMenu.Name = "ContextMenu"
        resources.ApplyResources(Me.HealItemCMenu, "HealItemCMenu")
        '
        '新增ToolStripMenuItem1
        '
        Me.新增ToolStripMenuItem1.Name = "新增ToolStripMenuItem1"
        resources.ApplyResources(Me.新增ToolStripMenuItem1, "新增ToolStripMenuItem1")
        '
        'ToolStripMenuItem2
        '
        Me.ToolStripMenuItem2.Name = "ToolStripMenuItem2"
        resources.ApplyResources(Me.ToolStripMenuItem2, "ToolStripMenuItem2")
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.btnAddItem)
        Me.Panel2.Controls.Add(Me.btnDelItem)
        resources.ApplyResources(Me.Panel2, "Panel2")
        Me.Panel2.Name = "Panel2"
        '
        'btnAddItem
        '
        resources.ApplyResources(Me.btnAddItem, "btnAddItem")
        Me.btnAddItem.Name = "btnAddItem"
        Me.btnAddItem.UseVisualStyleBackColor = True
        '
        'btnDelItem
        '
        resources.ApplyResources(Me.btnDelItem, "btnDelItem")
        Me.btnDelItem.Name = "btnDelItem"
        Me.btnDelItem.UseVisualStyleBackColor = True
        '
        'Label1
        '
        resources.ApplyResources(Me.Label1, "Label1")
        Me.Label1.Name = "Label1"
        '
        'UltraSplitter1
        '
        Me.UltraSplitter1.BackColor = System.Drawing.SystemColors.Control
        resources.ApplyResources(Me.UltraSplitter1, "UltraSplitter1")
        Me.UltraSplitter1.Name = "UltraSplitter1"
        Me.UltraSplitter1.RestoreExtent = 408
        '
        'pnlMaster
        '
        Me.pnlMaster.Controls.Add(Me.lbxHealMaster)
        Me.pnlMaster.Controls.Add(Me.Panel3)
        Me.pnlMaster.Controls.Add(Me.Label3)
        resources.ApplyResources(Me.pnlMaster, "pnlMaster")
        Me.pnlMaster.Name = "pnlMaster"
        '
        'lbxHealMaster
        '
        Me.lbxHealMaster.ContextMenuStrip = Me.HealMasterCMenu
        resources.ApplyResources(Me.lbxHealMaster, "lbxHealMaster")
        Me.lbxHealMaster.FormattingEnabled = True
        Me.lbxHealMaster.Name = "lbxHealMaster"
        '
        'HealMasterCMenu
        '
        Me.HealMasterCMenu.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.HealMasterCMenu.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.新增ToolStripMenuItem2, Me.mnuDelete})
        Me.HealMasterCMenu.Name = "HealMasterCMenu"
        resources.ApplyResources(Me.HealMasterCMenu, "HealMasterCMenu")
        '
        '新增ToolStripMenuItem2
        '
        Me.新增ToolStripMenuItem2.Name = "新增ToolStripMenuItem2"
        resources.ApplyResources(Me.新增ToolStripMenuItem2, "新增ToolStripMenuItem2")
        '
        'mnuDelete
        '
        Me.mnuDelete.Name = "mnuDelete"
        resources.ApplyResources(Me.mnuDelete, "mnuDelete")
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.btnAddMaster)
        Me.Panel3.Controls.Add(Me.btnDelMaster)
        resources.ApplyResources(Me.Panel3, "Panel3")
        Me.Panel3.Name = "Panel3"
        '
        'btnAddMaster
        '
        resources.ApplyResources(Me.btnAddMaster, "btnAddMaster")
        Me.btnAddMaster.Name = "btnAddMaster"
        Me.btnAddMaster.UseVisualStyleBackColor = True
        '
        'btnDelMaster
        '
        resources.ApplyResources(Me.btnDelMaster, "btnDelMaster")
        Me.btnDelMaster.Name = "btnDelMaster"
        Me.btnDelMaster.UseVisualStyleBackColor = True
        '
        'Label3
        '
        resources.ApplyResources(Me.Label3, "Label3")
        Me.Label3.Name = "Label3"
        '
        'pnlHealDetail
        '
        Me.pnlHealDetail.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.pnlHealDetail.Controls.Add(Me.lbxHealDetail)
        Me.pnlHealDetail.Controls.Add(Me.Panel1)
        Me.pnlHealDetail.Controls.Add(Me.Label2)
        resources.ApplyResources(Me.pnlHealDetail, "pnlHealDetail")
        Me.pnlHealDetail.Name = "pnlHealDetail"
        '
        'lbxHealDetail
        '
        Me.lbxHealDetail.ContextMenuStrip = Me.HealDetailCMenu
        resources.ApplyResources(Me.lbxHealDetail, "lbxHealDetail")
        Me.lbxHealDetail.FormattingEnabled = True
        Me.lbxHealDetail.Name = "lbxHealDetail"
        '
        'HealDetailCMenu
        '
        Me.HealDetailCMenu.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.HealDetailCMenu.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.新增ToolStripMenuItem, Me.ToolStripMenuItem4})
        Me.HealDetailCMenu.Name = "ContextMenu"
        resources.ApplyResources(Me.HealDetailCMenu, "HealDetailCMenu")
        '
        '新增ToolStripMenuItem
        '
        Me.新增ToolStripMenuItem.Name = "新增ToolStripMenuItem"
        resources.ApplyResources(Me.新增ToolStripMenuItem, "新增ToolStripMenuItem")
        '
        'ToolStripMenuItem4
        '
        Me.ToolStripMenuItem4.Name = "ToolStripMenuItem4"
        resources.ApplyResources(Me.ToolStripMenuItem4, "ToolStripMenuItem4")
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.btnAddDetail)
        Me.Panel1.Controls.Add(Me.btnDelDetail)
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Name = "Panel1"
        '
        'btnAddDetail
        '
        resources.ApplyResources(Me.btnAddDetail, "btnAddDetail")
        Me.btnAddDetail.Name = "btnAddDetail"
        Me.btnAddDetail.UseVisualStyleBackColor = True
        '
        'btnDelDetail
        '
        resources.ApplyResources(Me.btnDelDetail, "btnDelDetail")
        Me.btnDelDetail.Name = "btnDelDetail"
        Me.btnDelDetail.UseVisualStyleBackColor = True
        '
        'Label2
        '
        resources.ApplyResources(Me.Label2, "Label2")
        Me.Label2.Name = "Label2"
        '
        'pnlContent
        '
        resources.ApplyResources(Me.pnlContent, "pnlContent")
        Me.pnlContent.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.pnlContent.Name = "pnlContent"
        '
        'ImageList1
        '
        Me.ImageList1.ImageStream = CType(resources.GetObject("ImageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.ImageList1.TransparentColor = System.Drawing.Color.Transparent
        Me.ImageList1.Images.SetKeyName(0, "no_picture")
        Me.ImageList1.Images.SetKeyName(1, "TaskDialogNotes.png")
        Me.ImageList1.Images.SetKeyName(2, "event_16.png")
        Me.ImageList1.Images.SetKeyName(3, "delete16.png")
        '
        '_HealItemSetting_Toolbars_Dock_Area_Left
        '
        Me._HealItemSetting_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._HealItemSetting_Toolbars_Dock_Area_Left.BackColor = System.Drawing.SystemColors.Control
        Me._HealItemSetting_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._HealItemSetting_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._HealItemSetting_Toolbars_Dock_Area_Left, "_HealItemSetting_Toolbars_Dock_Area_Left")
        Me._HealItemSetting_Toolbars_Dock_Area_Left.Name = "_HealItemSetting_Toolbars_Dock_Area_Left"
        Me._HealItemSetting_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'UltraToolbarsManager1
        '
        resources.ApplyResources(Appearance13.FontData, "Appearance13.FontData")
        resources.ApplyResources(Appearance13, "Appearance13")
        Appearance13.ForceApplyResources = "FontData|"
        Me.UltraToolbarsManager1.Appearance = Appearance13
        Me.UltraToolbarsManager1.DesignerFlags = 1
        Me.UltraToolbarsManager1.DockWithinContainer = Me
        Me.UltraToolbarsManager1.DockWithinContainerBaseType = GetType(System.Windows.Forms.Form)
        UltraToolbar1.DockedColumn = 0
        UltraToolbar1.DockedRow = 0
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1})
        resources.ApplyResources(UltraToolbar1, "UltraToolbar1")
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
        Appearance14.Image = Global.Clinic13.My.Resources.Resources.PurpleSquare
        resources.ApplyResources(Appearance14.FontData, "Appearance14.FontData")
        resources.ApplyResources(Appearance14, "Appearance14")
        Appearance14.ForceApplyResources = "FontData|"
        ButtonTool2.SharedPropsInternal.AppearancesSmall.Appearance = Appearance14
        resources.ApplyResources(ButtonTool2.SharedPropsInternal, "ButtonTool2.SharedPropsInternal")
        ButtonTool2.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool2.ForceApplyResources = "SharedPropsInternal"
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool2})
        '
        '_HealItemSetting_Toolbars_Dock_Area_Right
        '
        Me._HealItemSetting_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._HealItemSetting_Toolbars_Dock_Area_Right.BackColor = System.Drawing.SystemColors.Control
        Me._HealItemSetting_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._HealItemSetting_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._HealItemSetting_Toolbars_Dock_Area_Right, "_HealItemSetting_Toolbars_Dock_Area_Right")
        Me._HealItemSetting_Toolbars_Dock_Area_Right.Name = "_HealItemSetting_Toolbars_Dock_Area_Right"
        Me._HealItemSetting_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_HealItemSetting_Toolbars_Dock_Area_Top
        '
        Me._HealItemSetting_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._HealItemSetting_Toolbars_Dock_Area_Top.BackColor = System.Drawing.SystemColors.Control
        Me._HealItemSetting_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._HealItemSetting_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._HealItemSetting_Toolbars_Dock_Area_Top, "_HealItemSetting_Toolbars_Dock_Area_Top")
        Me._HealItemSetting_Toolbars_Dock_Area_Top.Name = "_HealItemSetting_Toolbars_Dock_Area_Top"
        Me._HealItemSetting_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_HealItemSetting_Toolbars_Dock_Area_Bottom
        '
        Me._HealItemSetting_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._HealItemSetting_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.SystemColors.Control
        Me._HealItemSetting_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._HealItemSetting_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._HealItemSetting_Toolbars_Dock_Area_Bottom, "_HealItemSetting_Toolbars_Dock_Area_Bottom")
        Me._HealItemSetting_Toolbars_Dock_Area_Bottom.Name = "_HealItemSetting_Toolbars_Dock_Area_Bottom"
        Me._HealItemSetting_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'bwInitLoad
        '
        '
        'pnlHealPart
        '
        Me.pnlHealPart.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.pnlHealPart.Controls.Add(Me.lbxHealPart)
        Me.pnlHealPart.Controls.Add(Me.Panel5)
        Me.pnlHealPart.Controls.Add(Me.Label4)
        resources.ApplyResources(Me.pnlHealPart, "pnlHealPart")
        Me.pnlHealPart.Name = "pnlHealPart"
        '
        'lbxHealPart
        '
        Me.lbxHealPart.ContextMenuStrip = Me.HealDetailCMenu
        resources.ApplyResources(Me.lbxHealPart, "lbxHealPart")
        Me.lbxHealPart.FormattingEnabled = True
        Me.lbxHealPart.Name = "lbxHealPart"
        '
        'Panel5
        '
        Me.Panel5.Controls.Add(Me.Button1)
        Me.Panel5.Controls.Add(Me.Button2)
        resources.ApplyResources(Me.Panel5, "Panel5")
        Me.Panel5.Name = "Panel5"
        '
        'Button1
        '
        resources.ApplyResources(Me.Button1, "Button1")
        Me.Button1.Name = "Button1"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Button2
        '
        resources.ApplyResources(Me.Button2, "Button2")
        Me.Button2.Name = "Button2"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'Label4
        '
        resources.ApplyResources(Me.Label4, "Label4")
        Me.Label4.Name = "Label4"
        '
        'pnlLeftOption
        '
        Me.pnlLeftOption.Controls.Add(Me.pnlHealDetail)
        Me.pnlLeftOption.Controls.Add(Me.pnlHealPart)
        Me.pnlLeftOption.Controls.Add(Me.pnlHealMaster)
        resources.ApplyResources(Me.pnlLeftOption, "pnlLeftOption")
        Me.pnlLeftOption.Name = "pnlLeftOption"
        '
        'UltraSplitter2
        '
        resources.ApplyResources(Me.UltraSplitter2, "UltraSplitter2")
        Me.UltraSplitter2.Name = "UltraSplitter2"
        Me.UltraSplitter2.RestoreExtent = 0
        '
        'frm療程項目設定
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.pnlContent)
        Me.Controls.Add(Me.UltraSplitter2)
        Me.Controls.Add(Me.pnlLeftOption)
        Me.Controls.Add(Me._HealItemSetting_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._HealItemSetting_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._HealItemSetting_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me._HealItemSetting_Toolbars_Dock_Area_Top)
        Me.Name = "frm療程項目設定"
        Me.ShowIcon = False
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.pnlHealMaster.ResumeLayout(False)
        Me.pnlHealItem.ResumeLayout(False)
        Me.HealItemCMenu.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.pnlMaster.ResumeLayout(False)
        Me.HealMasterCMenu.ResumeLayout(False)
        Me.Panel3.ResumeLayout(False)
        Me.pnlHealDetail.ResumeLayout(False)
        Me.HealDetailCMenu.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        CType(Me.bsMaster, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.bsItem, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.bsDetail, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlHealPart.ResumeLayout(False)
        Me.Panel5.ResumeLayout(False)
        Me.pnlLeftOption.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents pnlHealMaster As System.Windows.Forms.Panel
    Friend WithEvents pnlHealItem As System.Windows.Forms.Panel
    Friend WithEvents pnlHealDetail As System.Windows.Forms.Panel
    Friend WithEvents pnlContent As System.Windows.Forms.Panel
    Friend WithEvents lbxHealMaster As System.Windows.Forms.ListBox
    Friend WithEvents lbxHealItem As System.Windows.Forms.ListBox
    Friend WithEvents lbxHealDetail As System.Windows.Forms.ListBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents HealMasterCMenu As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents mnuDelete As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents HealItemCMenu As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents ToolStripMenuItem2 As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents HealDetailCMenu As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents ToolStripMenuItem4 As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents btnDelDetail As System.Windows.Forms.Button
    Friend WithEvents 新增ToolStripMenuItem2 As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents 新增ToolStripMenuItem1 As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents btnAddDetail As System.Windows.Forms.Button
    Friend WithEvents 新增ToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents btnAddMaster As System.Windows.Forms.Button
    Friend WithEvents btnDelMaster As System.Windows.Forms.Button
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents btnAddItem As System.Windows.Forms.Button
    Friend WithEvents btnDelItem As System.Windows.Forms.Button
    Friend WithEvents ImageList1 As System.Windows.Forms.ImageList
    Friend WithEvents bsMaster As System.Windows.Forms.BindingSource
    Friend WithEvents bsItem As System.Windows.Forms.BindingSource
    Friend WithEvents bsDetail As System.Windows.Forms.BindingSource
    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents _HealItemSetting_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _HealItemSetting_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _HealItemSetting_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _HealItemSetting_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents pnlMaster As System.Windows.Forms.Panel
    Friend WithEvents UltraSplitter1 As Infragistics.Win.Misc.UltraSplitter
    Friend WithEvents bwInitLoad As System.ComponentModel.BackgroundWorker
    Friend WithEvents pnlHealPart As Panel
    Friend WithEvents lbxHealPart As ListBox
    Friend WithEvents Panel5 As Panel
    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Label4 As Label
    Friend WithEvents pnlLeftOption As Panel
    Friend WithEvents UltraSplitter2 As Infragistics.Win.Misc.UltraSplitter
End Class
