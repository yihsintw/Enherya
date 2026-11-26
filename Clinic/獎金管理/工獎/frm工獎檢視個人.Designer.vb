<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frm工獎檢視個人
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm工獎檢視個人))
        Dim UltraTaskPaneToolbar1 As Infragistics.Win.UltraWinToolbars.UltraTaskPaneToolbar = New Infragistics.Win.UltraWinToolbars.UltraTaskPaneToolbar("UltraToolbar1")
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("UltraToolbar2")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuClose")
        Dim ButtonTool26 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("列印")
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuClose")
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool4 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuSave")
        Dim Appearance18 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool7 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("儲存轉介修正")
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool8 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("saveReferral")
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool27 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("列印")
        Dim Appearance21 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraTab6 As Infragistics.Win.UltraWinTabControl.UltraTab = New Infragistics.Win.UltraWinTabControl.UltraTab()
        Dim UltraTab1 As Infragistics.Win.UltraWinTabControl.UltraTab = New Infragistics.Win.UltraWinTabControl.UltraTab()
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ValueListItem1 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem2 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.TabPractitioner = New Infragistics.Win.UltraWinTabControl.UltraTabPageControl()
        Me.TabNurse = New Infragistics.Win.UltraWinTabControl.UltraTabPageControl()
        Me._frmBonusMaintain_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me._frmBonusMaintain_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmBonusMaintain_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmBonusMaintain_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.frmBonusSummary_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        Me.bonusTabs = New Infragistics.Win.UltraWinTabControl.UltraTabControl()
        Me.UltraTabSharedControlsPage1 = New Infragistics.Win.UltraWinTabControl.UltraTabSharedControlsPage()
        Me.UltraSplitter1 = New Infragistics.Win.Misc.UltraSplitter()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.pnlCriteria = New System.Windows.Forms.Panel()
        Me.btnFind = New Infragistics.Win.Misc.UltraButton()
        Me.cboEmp = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.pBar = New Clinic13.ucProgressBar()
        Me.ucYM = New Clinic13.ucYearMonth()
        Me.UcYearMonth1 = New Clinic13.ucYearMonth()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraCalcManager1 = New Infragistics.Win.UltraWinCalcManager.UltraCalcManager(Me.components)
        Me.bwLoadPComm = New System.ComponentModel.BackgroundWorker()
        Me.bwInitLoad = New System.ComponentModel.BackgroundWorker()
        Me.bwReferralUpdate = New System.ComponentModel.BackgroundWorker()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.frmBonusSummary_Fill_Panel.ClientArea.SuspendLayout()
        Me.frmBonusSummary_Fill_Panel.SuspendLayout()
        CType(Me.bonusTabs, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.bonusTabs.SuspendLayout()
        Me.pnlHeader.SuspendLayout()
        Me.pnlCriteria.SuspendLayout()
        CType(Me.cboEmp, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraCalcManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'TabPractitioner
        '
        resources.ApplyResources(Me.TabPractitioner, "TabPractitioner")
        Me.TabPractitioner.Name = "TabPractitioner"
        '
        'TabNurse
        '
        resources.ApplyResources(Me.TabNurse, "TabNurse")
        Me.TabNurse.Name = "TabNurse"
        '
        '_frmBonusMaintain_Toolbars_Dock_Area_Top
        '
        Me._frmBonusMaintain_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmBonusMaintain_Toolbars_Dock_Area_Top.BackColor = System.Drawing.SystemColors.Control
        Me._frmBonusMaintain_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._frmBonusMaintain_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmBonusMaintain_Toolbars_Dock_Area_Top, "_frmBonusMaintain_Toolbars_Dock_Area_Top")
        Me._frmBonusMaintain_Toolbars_Dock_Area_Top.Name = "_frmBonusMaintain_Toolbars_Dock_Area_Top"
        Me._frmBonusMaintain_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'UltraToolbarsManager1
        '
        Me.UltraToolbarsManager1.DesignerFlags = 1
        Me.UltraToolbarsManager1.DockWithinContainer = Me
        Me.UltraToolbarsManager1.DockWithinContainerBaseType = GetType(System.Windows.Forms.Form)
        Me.UltraToolbarsManager1.ShowFullMenusDelay = 500
        UltraTaskPaneToolbar1.DockedColumn = 0
        UltraTaskPaneToolbar1.DockedContentExtent = 22
        UltraTaskPaneToolbar1.DockedRow = 0
        resources.ApplyResources(UltraTaskPaneToolbar1, "UltraTaskPaneToolbar1")
        UltraTaskPaneToolbar1.Visible = False
        UltraToolbar1.DockedColumn = 0
        UltraToolbar1.DockedRow = 0
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1, ButtonTool26})
        resources.ApplyResources(UltraToolbar1, "UltraToolbar1")
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraTaskPaneToolbar1, UltraToolbar1})
        Appearance17.Image = Global.Clinic13.My.Resources.Resources.PurpleSquare
        resources.ApplyResources(Appearance17.FontData, "Appearance17.FontData")
        resources.ApplyResources(Appearance17, "Appearance17")
        Appearance17.ForceApplyResources = "FontData|"
        ButtonTool2.SharedPropsInternal.AppearancesSmall.Appearance = Appearance17
        resources.ApplyResources(ButtonTool2.SharedPropsInternal, "ButtonTool2.SharedPropsInternal")
        ButtonTool2.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool2.ForceApplyResources = "SharedPropsInternal"
        Appearance18.Image = CType(resources.GetObject("Appearance18.Image"), Object)
        resources.ApplyResources(Appearance18.FontData, "Appearance18.FontData")
        resources.ApplyResources(Appearance18, "Appearance18")
        Appearance18.ForceApplyResources = "FontData|"
        ButtonTool4.SharedPropsInternal.AppearancesSmall.Appearance = Appearance18
        resources.ApplyResources(ButtonTool4.SharedPropsInternal, "ButtonTool4.SharedPropsInternal")
        ButtonTool4.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool4.ForceApplyResources = "SharedPropsInternal"
        Appearance14.Image = CType(resources.GetObject("Appearance14.Image"), Object)
        resources.ApplyResources(Appearance14.FontData, "Appearance14.FontData")
        resources.ApplyResources(Appearance14, "Appearance14")
        Appearance14.ForceApplyResources = "FontData|"
        ButtonTool7.SharedPropsInternal.AppearancesSmall.Appearance = Appearance14
        resources.ApplyResources(ButtonTool7.SharedPropsInternal, "ButtonTool7.SharedPropsInternal")
        ButtonTool7.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool7.SharedPropsInternal.Enabled = False
        ButtonTool7.ForceApplyResources = "SharedPropsInternal"
        Appearance13.Image = CType(resources.GetObject("Appearance13.Image"), Object)
        resources.ApplyResources(Appearance13.FontData, "Appearance13.FontData")
        resources.ApplyResources(Appearance13, "Appearance13")
        Appearance13.ForceApplyResources = "FontData|"
        ButtonTool8.SharedPropsInternal.AppearancesSmall.Appearance = Appearance13
        resources.ApplyResources(ButtonTool8.SharedPropsInternal, "ButtonTool8.SharedPropsInternal")
        ButtonTool8.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool8.SharedPropsInternal.Enabled = False
        ButtonTool8.ForceApplyResources = "SharedPropsInternal"
        Appearance21.Image = CType(resources.GetObject("Appearance21.Image"), Object)
        resources.ApplyResources(Appearance21.FontData, "Appearance21.FontData")
        resources.ApplyResources(Appearance21, "Appearance21")
        Appearance21.ForceApplyResources = "FontData|"
        ButtonTool27.SharedPropsInternal.AppearancesSmall.Appearance = Appearance21
        resources.ApplyResources(ButtonTool27.SharedPropsInternal, "ButtonTool27.SharedPropsInternal")
        ButtonTool27.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool27.SharedPropsInternal.Enabled = False
        ButtonTool27.ForceApplyResources = "SharedPropsInternal"
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool2, ButtonTool4, ButtonTool7, ButtonTool8, ButtonTool27})
        '
        '_frmBonusMaintain_Toolbars_Dock_Area_Bottom
        '
        Me._frmBonusMaintain_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmBonusMaintain_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.SystemColors.Control
        Me._frmBonusMaintain_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._frmBonusMaintain_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmBonusMaintain_Toolbars_Dock_Area_Bottom, "_frmBonusMaintain_Toolbars_Dock_Area_Bottom")
        Me._frmBonusMaintain_Toolbars_Dock_Area_Bottom.Name = "_frmBonusMaintain_Toolbars_Dock_Area_Bottom"
        Me._frmBonusMaintain_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmBonusMaintain_Toolbars_Dock_Area_Left
        '
        Me._frmBonusMaintain_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmBonusMaintain_Toolbars_Dock_Area_Left.BackColor = System.Drawing.SystemColors.Control
        Me._frmBonusMaintain_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._frmBonusMaintain_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmBonusMaintain_Toolbars_Dock_Area_Left, "_frmBonusMaintain_Toolbars_Dock_Area_Left")
        Me._frmBonusMaintain_Toolbars_Dock_Area_Left.Name = "_frmBonusMaintain_Toolbars_Dock_Area_Left"
        Me._frmBonusMaintain_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmBonusMaintain_Toolbars_Dock_Area_Right
        '
        Me._frmBonusMaintain_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmBonusMaintain_Toolbars_Dock_Area_Right.BackColor = System.Drawing.SystemColors.Control
        Me._frmBonusMaintain_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._frmBonusMaintain_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmBonusMaintain_Toolbars_Dock_Area_Right, "_frmBonusMaintain_Toolbars_Dock_Area_Right")
        Me._frmBonusMaintain_Toolbars_Dock_Area_Right.Name = "_frmBonusMaintain_Toolbars_Dock_Area_Right"
        Me._frmBonusMaintain_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'frmBonusSummary_Fill_Panel
        '
        '
        'frmBonusSummary_Fill_Panel.ClientArea
        '
        Me.frmBonusSummary_Fill_Panel.ClientArea.Controls.Add(Me.bonusTabs)
        Me.frmBonusSummary_Fill_Panel.ClientArea.Controls.Add(Me.UltraSplitter1)
        Me.frmBonusSummary_Fill_Panel.ClientArea.Controls.Add(Me.pnlHeader)
        Me.frmBonusSummary_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        resources.ApplyResources(Me.frmBonusSummary_Fill_Panel, "frmBonusSummary_Fill_Panel")
        Me.frmBonusSummary_Fill_Panel.Name = "frmBonusSummary_Fill_Panel"
        '
        'bonusTabs
        '
        Me.bonusTabs.Controls.Add(Me.UltraTabSharedControlsPage1)
        Me.bonusTabs.Controls.Add(Me.TabPractitioner)
        Me.bonusTabs.Controls.Add(Me.TabNurse)
        resources.ApplyResources(Me.bonusTabs, "bonusTabs")
        Me.bonusTabs.Name = "bonusTabs"
        Me.bonusTabs.SharedControlsPage = Me.UltraTabSharedControlsPage1
        UltraTab6.Key = "Practitioner"
        UltraTab6.TabPage = Me.TabPractitioner
        resources.ApplyResources(UltraTab6, "UltraTab6")
        UltraTab6.ForceApplyResources = ""
        UltraTab1.Key = "Nurse"
        UltraTab1.TabPage = Me.TabNurse
        resources.ApplyResources(UltraTab1, "UltraTab1")
        UltraTab1.ForceApplyResources = ""
        Me.bonusTabs.Tabs.AddRange(New Infragistics.Win.UltraWinTabControl.UltraTab() {UltraTab6, UltraTab1})
        '
        'UltraTabSharedControlsPage1
        '
        resources.ApplyResources(Me.UltraTabSharedControlsPage1, "UltraTabSharedControlsPage1")
        Me.UltraTabSharedControlsPage1.Name = "UltraTabSharedControlsPage1"
        '
        'UltraSplitter1
        '
        Me.UltraSplitter1.BackColor = System.Drawing.SystemColors.Control
        resources.ApplyResources(Me.UltraSplitter1, "UltraSplitter1")
        Me.UltraSplitter1.Name = "UltraSplitter1"
        Me.UltraSplitter1.RestoreExtent = 130
        '
        'pnlHeader
        '
        Me.pnlHeader.Controls.Add(Me.pnlCriteria)
        resources.ApplyResources(Me.pnlHeader, "pnlHeader")
        Me.pnlHeader.Name = "pnlHeader"
        '
        'pnlCriteria
        '
        Me.pnlCriteria.Controls.Add(Me.btnFind)
        Me.pnlCriteria.Controls.Add(Me.cboEmp)
        Me.pnlCriteria.Controls.Add(Me.UltraLabel3)
        Me.pnlCriteria.Controls.Add(Me.UltraLabel2)
        Me.pnlCriteria.Controls.Add(Me.pBar)
        Me.pnlCriteria.Controls.Add(Me.ucYM)
        Me.pnlCriteria.Controls.Add(Me.UcYearMonth1)
        Me.pnlCriteria.Controls.Add(Me.UltraLabel1)
        resources.ApplyResources(Me.pnlCriteria, "pnlCriteria")
        Me.pnlCriteria.Name = "pnlCriteria"
        '
        'btnFind
        '
        resources.ApplyResources(Appearance1.FontData, "Appearance1.FontData")
        resources.ApplyResources(Appearance1, "Appearance1")
        Appearance1.ForceApplyResources = "FontData|"
        Me.btnFind.Appearance = Appearance1
        resources.ApplyResources(Me.btnFind, "btnFind")
        Me.btnFind.Name = "btnFind"
        '
        'cboEmp
        '
        resources.ApplyResources(Me.cboEmp, "cboEmp")
        Me.cboEmp.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        ValueListItem1.DataValue = "C"
        resources.ApplyResources(ValueListItem1, "ValueListItem1")
        ValueListItem1.ForceApplyResources = ""
        ValueListItem2.DataValue = "P"
        resources.ApplyResources(ValueListItem2, "ValueListItem2")
        ValueListItem2.ForceApplyResources = ""
        Me.cboEmp.Items.AddRange(New Infragistics.Win.ValueListItem() {ValueListItem1, ValueListItem2})
        Me.cboEmp.Name = "cboEmp"
        '
        'UltraLabel3
        '
        resources.ApplyResources(Appearance11.FontData, "Appearance11.FontData")
        resources.ApplyResources(Appearance11, "Appearance11")
        Appearance11.ForceApplyResources = "FontData|"
        Me.UltraLabel3.Appearance = Appearance11
        resources.ApplyResources(Me.UltraLabel3, "UltraLabel3")
        Me.UltraLabel3.Name = "UltraLabel3"
        '
        'UltraLabel2
        '
        resources.ApplyResources(Appearance3.FontData, "Appearance3.FontData")
        resources.ApplyResources(Appearance3, "Appearance3")
        Appearance3.ForceApplyResources = "FontData|"
        Me.UltraLabel2.Appearance = Appearance3
        resources.ApplyResources(Me.UltraLabel2, "UltraLabel2")
        Me.UltraLabel2.Name = "UltraLabel2"
        '
        'pBar
        '
        resources.ApplyResources(Me.pBar, "pBar")
        Me.pBar.Name = "pBar"
        '
        'ucYM
        '
        Me.ucYM.AllowNull = False
        'Me.ucYM.DataValue = New Date(2021, 9, 1, 0, 0, 0, 0)
        resources.ApplyResources(Me.ucYM, "ucYM")
        'Me.ucYM.Month = 9
        Me.ucYM.Name = "ucYM"
        Me.ucYM.OpenFullPermission = False
        Me.ucYM.PermissionType = Clinic13.ucYearMonth.enuPermissionType.Limited
        Me.ucYM.SizeInPoints = 0!
        'Me.ucYM.Year = 2021
        '
        'UcYearMonth1
        '
        Me.UcYearMonth1.AllowNull = False
        'Me.UcYearMonth1.DataValue = New Date(2021, 9, 1, 0, 0, 0, 0)
        resources.ApplyResources(Me.UcYearMonth1, "UcYearMonth1")
        'Me.UcYearMonth1.Month = 9
        Me.UcYearMonth1.Name = "UcYearMonth1"
        Me.UcYearMonth1.OpenFullPermission = False
        Me.UcYearMonth1.PermissionType = Clinic13.ucYearMonth.enuPermissionType.Limited
        Me.UcYearMonth1.SizeInPoints = 0!
        'Me.UcYearMonth1.Year = 2021
        '
        'UltraLabel1
        '
        resources.ApplyResources(Appearance4.FontData, "Appearance4.FontData")
        resources.ApplyResources(Appearance4, "Appearance4")
        Appearance4.ForceApplyResources = "FontData|"
        Me.UltraLabel1.Appearance = Appearance4
        resources.ApplyResources(Me.UltraLabel1, "UltraLabel1")
        Me.UltraLabel1.Name = "UltraLabel1"
        '
        'UltraCalcManager1
        '
        Me.UltraCalcManager1.ContainingControl = Me
        '
        'bwLoadPComm
        '
        '
        'bwInitLoad
        '
        '
        'bwReferralUpdate
        '
        '
        'frm工獎檢視個人
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.frmBonusSummary_Fill_Panel)
        Me.Controls.Add(Me._frmBonusMaintain_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._frmBonusMaintain_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._frmBonusMaintain_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me._frmBonusMaintain_Toolbars_Dock_Area_Top)
        Me.KeyPreview = True
        Me.Name = "frm工獎檢視個人"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.frmBonusSummary_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.frmBonusSummary_Fill_Panel.ResumeLayout(False)
        CType(Me.bonusTabs, System.ComponentModel.ISupportInitialize).EndInit()
        Me.bonusTabs.ResumeLayout(False)
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlCriteria.ResumeLayout(False)
        CType(Me.cboEmp, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraCalcManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents _frmBonusMaintain_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmBonusMaintain_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmBonusMaintain_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmBonusMaintain_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents frmBonusSummary_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents pnlHeader As System.Windows.Forms.Panel
    Friend WithEvents pnlCriteria As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraSplitter1 As Infragistics.Win.Misc.UltraSplitter
    Friend WithEvents UltraCalcManager1 As Infragistics.Win.UltraWinCalcManager.UltraCalcManager
    Friend WithEvents bwLoadPComm As System.ComponentModel.BackgroundWorker
    Friend WithEvents pBar As Clinic13.ucProgressBar
    Friend WithEvents bwInitLoad As System.ComponentModel.BackgroundWorker
    Friend WithEvents bonusTabs As Infragistics.Win.UltraWinTabControl.UltraTabControl
    Friend WithEvents UltraTabSharedControlsPage1 As Infragistics.Win.UltraWinTabControl.UltraTabSharedControlsPage
    Friend WithEvents TabPractitioner As Infragistics.Win.UltraWinTabControl.UltraTabPageControl
    Friend WithEvents btnFind As Infragistics.Win.Misc.UltraButton
    Friend WithEvents bwReferralUpdate As System.ComponentModel.BackgroundWorker
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents TabNurse As Infragistics.Win.UltraWinTabControl.UltraTabPageControl
    Friend WithEvents cboEmp As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel3 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents ucYM As ucYearMonth
    Friend WithEvents UcYearMonth1 As ucYearMonth
End Class
