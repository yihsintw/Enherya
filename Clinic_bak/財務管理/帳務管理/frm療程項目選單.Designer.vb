<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm療程項目選單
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm療程項目選單))
        Dim ValueListItem1 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem2 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem3 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance21 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("UltraToolbar1")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("關閉")
        Dim ButtonTool3 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("新增")
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("關閉")
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool4 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("新增")
        Dim Appearance22 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.frmEventCombo_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        Me.cboRecordLog = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.cbxHealItemNo = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.Ultralbl1 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.cbxHealNo = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.lblHealNo = New Infragistics.Win.Misc.UltraLabel()
        Me._frmEventCombo_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me._frmEventCombo_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmEventCombo_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmEventCombo_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.bwLoad = New System.ComponentModel.BackgroundWorker()
        Me.frmEventCombo_Fill_Panel.ClientArea.SuspendLayout()
        Me.frmEventCombo_Fill_Panel.SuspendLayout()
        CType(Me.cboRecordLog, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        CType(Me.cbxHealItemNo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.cbxHealNo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'frmEventCombo_Fill_Panel
        '
        '
        'frmEventCombo_Fill_Panel.ClientArea
        '
        Me.frmEventCombo_Fill_Panel.ClientArea.Controls.Add(Me.cboRecordLog)
        Me.frmEventCombo_Fill_Panel.ClientArea.Controls.Add(Me.UltraLabel1)
        Me.frmEventCombo_Fill_Panel.ClientArea.Controls.Add(Me.Panel2)
        Me.frmEventCombo_Fill_Panel.ClientArea.Controls.Add(Me.Panel1)
        Me.frmEventCombo_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        resources.ApplyResources(Me.frmEventCombo_Fill_Panel, "frmEventCombo_Fill_Panel")
        Me.frmEventCombo_Fill_Panel.Name = "frmEventCombo_Fill_Panel"
        '
        'cboRecordLog
        '
        resources.ApplyResources(Me.cboRecordLog, "cboRecordLog")
        Me.cboRecordLog.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        ValueListItem1.CheckState = System.Windows.Forms.CheckState.Checked
        ValueListItem1.DataValue = ""
        resources.ApplyResources(ValueListItem1, "ValueListItem1")
        ValueListItem1.ForceApplyResources = ""
        ValueListItem2.DataValue = "Y"
        resources.ApplyResources(ValueListItem2, "ValueListItem2")
        ValueListItem2.ForceApplyResources = ""
        ValueListItem3.DataValue = "N"
        resources.ApplyResources(ValueListItem3, "ValueListItem3")
        ValueListItem3.ForceApplyResources = ""
        Me.cboRecordLog.Items.AddRange(New Infragistics.Win.ValueListItem() {ValueListItem1, ValueListItem2, ValueListItem3})
        Me.cboRecordLog.Name = "cboRecordLog"
        '
        'UltraLabel1
        '
        resources.ApplyResources(Appearance16, "Appearance16")
        resources.ApplyResources(Appearance16.FontData, "Appearance16.FontData")
        Appearance16.ForceApplyResources = "FontData|"
        Me.UltraLabel1.Appearance = Appearance16
        resources.ApplyResources(Me.UltraLabel1, "UltraLabel1")
        Me.UltraLabel1.Name = "UltraLabel1"
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.cbxHealItemNo)
        Me.Panel2.Controls.Add(Me.Ultralbl1)
        resources.ApplyResources(Me.Panel2, "Panel2")
        Me.Panel2.Name = "Panel2"
        '
        'cbxHealItemNo
        '
        resources.ApplyResources(Me.cbxHealItemNo, "cbxHealItemNo")
        Me.cbxHealItemNo.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cbxHealItemNo.Name = "cbxHealItemNo"
        '
        'Ultralbl1
        '
        resources.ApplyResources(Appearance1, "Appearance1")
        resources.ApplyResources(Appearance1.FontData, "Appearance1.FontData")
        Appearance1.ForceApplyResources = "FontData|"
        Me.Ultralbl1.Appearance = Appearance1
        resources.ApplyResources(Me.Ultralbl1, "Ultralbl1")
        Me.Ultralbl1.Name = "Ultralbl1"
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.cbxHealNo)
        Me.Panel1.Controls.Add(Me.lblHealNo)
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Name = "Panel1"
        '
        'cbxHealNo
        '
        resources.ApplyResources(Me.cbxHealNo, "cbxHealNo")
        Me.cbxHealNo.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cbxHealNo.Name = "cbxHealNo"
        '
        'lblHealNo
        '
        resources.ApplyResources(Appearance21, "Appearance21")
        resources.ApplyResources(Appearance21.FontData, "Appearance21.FontData")
        Appearance21.ForceApplyResources = "FontData|"
        Me.lblHealNo.Appearance = Appearance21
        resources.ApplyResources(Me.lblHealNo, "lblHealNo")
        Me.lblHealNo.Name = "lblHealNo"
        '
        '_frmEventCombo_Toolbars_Dock_Area_Left
        '
        Me._frmEventCombo_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmEventCombo_Toolbars_Dock_Area_Left.BackColor = System.Drawing.SystemColors.Control
        Me._frmEventCombo_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._frmEventCombo_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmEventCombo_Toolbars_Dock_Area_Left, "_frmEventCombo_Toolbars_Dock_Area_Left")
        Me._frmEventCombo_Toolbars_Dock_Area_Left.Name = "_frmEventCombo_Toolbars_Dock_Area_Left"
        Me._frmEventCombo_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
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
        Appearance12.Image = Global.Clinic13.My.Resources.Resources.ExitForm
        resources.ApplyResources(Appearance12.FontData, "Appearance12.FontData")
        resources.ApplyResources(Appearance12, "Appearance12")
        Appearance12.ForceApplyResources = "FontData|"
        ButtonTool2.SharedPropsInternal.AppearancesSmall.Appearance = Appearance12
        resources.ApplyResources(ButtonTool2.SharedPropsInternal, "ButtonTool2.SharedPropsInternal")
        ButtonTool2.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool2.ForceApplyResources = "SharedPropsInternal"
        Appearance22.Image = CType(resources.GetObject("Appearance22.Image"), Object)
        resources.ApplyResources(Appearance22.FontData, "Appearance22.FontData")
        resources.ApplyResources(Appearance22, "Appearance22")
        Appearance22.ForceApplyResources = "FontData|"
        ButtonTool4.SharedPropsInternal.AppearancesSmall.Appearance = Appearance22
        resources.ApplyResources(ButtonTool4.SharedPropsInternal, "ButtonTool4.SharedPropsInternal")
        ButtonTool4.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool4.ForceApplyResources = "SharedPropsInternal"
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool2, ButtonTool4})
        '
        '_frmEventCombo_Toolbars_Dock_Area_Right
        '
        Me._frmEventCombo_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmEventCombo_Toolbars_Dock_Area_Right.BackColor = System.Drawing.SystemColors.Control
        Me._frmEventCombo_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._frmEventCombo_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmEventCombo_Toolbars_Dock_Area_Right, "_frmEventCombo_Toolbars_Dock_Area_Right")
        Me._frmEventCombo_Toolbars_Dock_Area_Right.Name = "_frmEventCombo_Toolbars_Dock_Area_Right"
        Me._frmEventCombo_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmEventCombo_Toolbars_Dock_Area_Top
        '
        Me._frmEventCombo_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmEventCombo_Toolbars_Dock_Area_Top.BackColor = System.Drawing.SystemColors.Control
        Me._frmEventCombo_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._frmEventCombo_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmEventCombo_Toolbars_Dock_Area_Top, "_frmEventCombo_Toolbars_Dock_Area_Top")
        Me._frmEventCombo_Toolbars_Dock_Area_Top.Name = "_frmEventCombo_Toolbars_Dock_Area_Top"
        Me._frmEventCombo_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmEventCombo_Toolbars_Dock_Area_Bottom
        '
        Me._frmEventCombo_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmEventCombo_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.SystemColors.Control
        Me._frmEventCombo_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._frmEventCombo_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmEventCombo_Toolbars_Dock_Area_Bottom, "_frmEventCombo_Toolbars_Dock_Area_Bottom")
        Me._frmEventCombo_Toolbars_Dock_Area_Bottom.Name = "_frmEventCombo_Toolbars_Dock_Area_Bottom"
        Me._frmEventCombo_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'bwLoad
        '
        '
        'frm療程項目選單
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.frmEventCombo_Fill_Panel)
        Me.Controls.Add(Me._frmEventCombo_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._frmEventCombo_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._frmEventCombo_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me._frmEventCombo_Toolbars_Dock_Area_Top)
        Me.KeyPreview = True
        Me.Name = "frm療程項目選單"
        Me.frmEventCombo_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.frmEventCombo_Fill_Panel.ResumeLayout(False)
        CType(Me.cboRecordLog, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        CType(Me.cbxHealItemNo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        CType(Me.cbxHealNo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents frmEventCombo_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents _frmEventCombo_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmEventCombo_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmEventCombo_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmEventCombo_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents cbxHealItemNo As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents Ultralbl1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents cbxHealNo As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents lblHealNo As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents bwLoad As System.ComponentModel.BackgroundWorker
    Friend WithEvents cboRecordLog As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
End Class
