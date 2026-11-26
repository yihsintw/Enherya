<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCustUntranReason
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmCustUntranReason))
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("UltraToolbar1")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuUpdate")
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuClose")
        Dim ButtonTool3 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuUpdate")
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool4 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuClose")
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.frmCustUntranReason_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        Me.txtAbsentReason = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.btnCancel = New Infragistics.Win.Misc.UltraButton()
        Me._frmCustUntranReason_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me._frmCustUntranReason_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmCustUntranReason_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmCustUntranReason_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.frmCustUntranReason_Fill_Panel.ClientArea.SuspendLayout()
        Me.frmCustUntranReason_Fill_Panel.SuspendLayout()
        CType(Me.txtAbsentReason, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'frmCustUntranReason_Fill_Panel
        '
        '
        'frmCustUntranReason_Fill_Panel.ClientArea
        '
        Me.frmCustUntranReason_Fill_Panel.ClientArea.Controls.Add(Me.txtAbsentReason)
        Me.frmCustUntranReason_Fill_Panel.ClientArea.Controls.Add(Me.btnCancel)
        Me.frmCustUntranReason_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        resources.ApplyResources(Me.frmCustUntranReason_Fill_Panel, "frmCustUntranReason_Fill_Panel")
        Me.frmCustUntranReason_Fill_Panel.Name = "frmCustUntranReason_Fill_Panel"
        '
        'txtAbsentReason
        '
        Appearance13.BackColor = System.Drawing.Color.FromArgb(CType(CType(221, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(221, Byte), Integer))
        resources.ApplyResources(Appearance13.FontData, "Appearance13.FontData")
        resources.ApplyResources(Appearance13, "Appearance13")
        Appearance13.ForceApplyResources = "FontData|"
        Me.txtAbsentReason.Appearance = Appearance13
        resources.ApplyResources(Me.txtAbsentReason, "txtAbsentReason")
        Me.txtAbsentReason.BackColor = System.Drawing.Color.FromArgb(CType(CType(221, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(221, Byte), Integer))
        Me.txtAbsentReason.Name = "txtAbsentReason"
        Me.txtAbsentReason.Scrollbars = System.Windows.Forms.ScrollBars.Vertical
        '
        'btnCancel
        '
        Me.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
        resources.ApplyResources(Me.btnCancel, "btnCancel")
        Me.btnCancel.Name = "btnCancel"
        '
        '_frmCustUntranReason_Toolbars_Dock_Area_Left
        '
        Me._frmCustUntranReason_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmCustUntranReason_Toolbars_Dock_Area_Left.BackColor = System.Drawing.SystemColors.Control
        Me._frmCustUntranReason_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._frmCustUntranReason_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmCustUntranReason_Toolbars_Dock_Area_Left, "_frmCustUntranReason_Toolbars_Dock_Area_Left")
        Me._frmCustUntranReason_Toolbars_Dock_Area_Left.Name = "_frmCustUntranReason_Toolbars_Dock_Area_Left"
        Me._frmCustUntranReason_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'UltraToolbarsManager1
        '
        Me.UltraToolbarsManager1.DesignerFlags = 1
        Me.UltraToolbarsManager1.DockWithinContainer = Me
        Me.UltraToolbarsManager1.DockWithinContainerBaseType = GetType(System.Windows.Forms.Form)
        Me.UltraToolbarsManager1.ShowFullMenusDelay = 500
        UltraToolbar1.DockedColumn = 0
        UltraToolbar1.DockedRow = 0
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1, ButtonTool2})
        resources.ApplyResources(UltraToolbar1, "UltraToolbar1")
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
        Appearance11.Image = CType(resources.GetObject("Appearance11.Image"), Object)
        resources.ApplyResources(Appearance11.FontData, "Appearance11.FontData")
        resources.ApplyResources(Appearance11, "Appearance11")
        Appearance11.ForceApplyResources = "FontData|"
        ButtonTool3.SharedPropsInternal.AppearancesSmall.Appearance = Appearance11
        resources.ApplyResources(ButtonTool3.SharedPropsInternal, "ButtonTool3.SharedPropsInternal")
        ButtonTool3.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool3.ForceApplyResources = "SharedPropsInternal"
        Appearance12.Image = Global.Clinic13.My.Resources.Resources.PurpleSquare
        resources.ApplyResources(Appearance12.FontData, "Appearance12.FontData")
        resources.ApplyResources(Appearance12, "Appearance12")
        Appearance12.ForceApplyResources = "FontData|"
        ButtonTool4.SharedPropsInternal.AppearancesSmall.Appearance = Appearance12
        resources.ApplyResources(ButtonTool4.SharedPropsInternal, "ButtonTool4.SharedPropsInternal")
        ButtonTool4.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool4.ForceApplyResources = "SharedPropsInternal"
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool3, ButtonTool4})
        '
        '_frmCustUntranReason_Toolbars_Dock_Area_Right
        '
        Me._frmCustUntranReason_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmCustUntranReason_Toolbars_Dock_Area_Right.BackColor = System.Drawing.SystemColors.Control
        Me._frmCustUntranReason_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._frmCustUntranReason_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmCustUntranReason_Toolbars_Dock_Area_Right, "_frmCustUntranReason_Toolbars_Dock_Area_Right")
        Me._frmCustUntranReason_Toolbars_Dock_Area_Right.Name = "_frmCustUntranReason_Toolbars_Dock_Area_Right"
        Me._frmCustUntranReason_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmCustUntranReason_Toolbars_Dock_Area_Top
        '
        Me._frmCustUntranReason_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmCustUntranReason_Toolbars_Dock_Area_Top.BackColor = System.Drawing.SystemColors.Control
        Me._frmCustUntranReason_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._frmCustUntranReason_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmCustUntranReason_Toolbars_Dock_Area_Top, "_frmCustUntranReason_Toolbars_Dock_Area_Top")
        Me._frmCustUntranReason_Toolbars_Dock_Area_Top.Name = "_frmCustUntranReason_Toolbars_Dock_Area_Top"
        Me._frmCustUntranReason_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmCustUntranReason_Toolbars_Dock_Area_Bottom
        '
        Me._frmCustUntranReason_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmCustUntranReason_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.SystemColors.Control
        Me._frmCustUntranReason_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._frmCustUntranReason_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmCustUntranReason_Toolbars_Dock_Area_Bottom, "_frmCustUntranReason_Toolbars_Dock_Area_Bottom")
        Me._frmCustUntranReason_Toolbars_Dock_Area_Bottom.Name = "_frmCustUntranReason_Toolbars_Dock_Area_Bottom"
        Me._frmCustUntranReason_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'frmCustUntranReason
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.btnCancel
        Me.Controls.Add(Me.frmCustUntranReason_Fill_Panel)
        Me.Controls.Add(Me._frmCustUntranReason_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._frmCustUntranReason_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._frmCustUntranReason_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me._frmCustUntranReason_Toolbars_Dock_Area_Top)
        Me.Name = "frmCustUntranReason"
        Me.frmCustUntranReason_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.frmCustUntranReason_Fill_Panel.ResumeLayout(False)
        CType(Me.txtAbsentReason, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents frmCustUntranReason_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents _frmCustUntranReason_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmCustUntranReason_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmCustUntranReason_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmCustUntranReason_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents txtAbsentReason As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents btnCancel As Infragistics.Win.Misc.UltraButton
End Class
