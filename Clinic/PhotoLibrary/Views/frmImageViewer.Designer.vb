<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmImageViewer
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmImageViewer))
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("UltraToolbar1")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("關閉")
        Dim ButtonTool3 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("放大")
        Dim ButtonTool4 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("縮小")
        Dim ButtonTool5 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("轉左")
        Dim ButtonTool6 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("轉右")
        Dim ButtonTool11 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("還原")
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("關閉")
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool7 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("放大")
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool8 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("縮小")
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool9 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("轉左")
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool10 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("轉右")
        Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim StateButtonTool2 As Infragistics.Win.UltraWinToolbars.StateButtonTool = New Infragistics.Win.UltraWinToolbars.StateButtonTool("移動", "")
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool12 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("還原")
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me.frmImageViewer_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.pbxImage = New Infragistics.Win.UltraWinEditors.UltraPictureBox()
        Me.btnCancel = New Infragistics.Win.Misc.UltraButton()
        Me._frmImageViewer_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmImageViewer_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmImageViewer_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmImageViewer_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.frmImageViewer_Fill_Panel.ClientArea.SuspendLayout()
        Me.frmImageViewer_Fill_Panel.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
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
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1, ButtonTool3, ButtonTool4, ButtonTool5, ButtonTool6, ButtonTool11})
        resources.ApplyResources(UltraToolbar1, "UltraToolbar1")
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
        Appearance11.Image = Global.Clinic13.My.Resources.Resources.ExitForm
        resources.ApplyResources(Appearance11.FontData, "Appearance11.FontData")
        resources.ApplyResources(Appearance11, "Appearance11")
        Appearance11.ForceApplyResources = "FontData|"
        ButtonTool2.SharedPropsInternal.AppearancesSmall.Appearance = Appearance11
        resources.ApplyResources(ButtonTool2.SharedPropsInternal, "ButtonTool2.SharedPropsInternal")
        ButtonTool2.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool2.ForceApplyResources = "SharedPropsInternal"
        Appearance13.Image = Global.Clinic13.My.Resources.Resources.plus
        resources.ApplyResources(Appearance13.FontData, "Appearance13.FontData")
        resources.ApplyResources(Appearance13, "Appearance13")
        Appearance13.ForceApplyResources = "FontData|"
        ButtonTool7.SharedPropsInternal.AppearancesSmall.Appearance = Appearance13
        resources.ApplyResources(ButtonTool7.SharedPropsInternal, "ButtonTool7.SharedPropsInternal")
        ButtonTool7.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool7.ForceApplyResources = "SharedPropsInternal"
        Appearance14.Image = Global.Clinic13.My.Resources.Resources.minus
        resources.ApplyResources(Appearance14.FontData, "Appearance14.FontData")
        resources.ApplyResources(Appearance14, "Appearance14")
        Appearance14.ForceApplyResources = "FontData|"
        ButtonTool8.SharedPropsInternal.AppearancesSmall.Appearance = Appearance14
        resources.ApplyResources(ButtonTool8.SharedPropsInternal, "ButtonTool8.SharedPropsInternal")
        ButtonTool8.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool8.ForceApplyResources = "SharedPropsInternal"
        Appearance15.Image = Global.Clinic13.My.Resources.Resources.rotate_left
        resources.ApplyResources(Appearance15.FontData, "Appearance15.FontData")
        resources.ApplyResources(Appearance15, "Appearance15")
        Appearance15.ForceApplyResources = "FontData|"
        ButtonTool9.SharedPropsInternal.AppearancesSmall.Appearance = Appearance15
        resources.ApplyResources(ButtonTool9.SharedPropsInternal, "ButtonTool9.SharedPropsInternal")
        ButtonTool9.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool9.ForceApplyResources = "SharedPropsInternal"
        Appearance16.Image = Global.Clinic13.My.Resources.Resources.rotate_right
        resources.ApplyResources(Appearance16.FontData, "Appearance16.FontData")
        resources.ApplyResources(Appearance16, "Appearance16")
        Appearance16.ForceApplyResources = "FontData|"
        ButtonTool10.SharedPropsInternal.AppearancesSmall.Appearance = Appearance16
        resources.ApplyResources(ButtonTool10.SharedPropsInternal, "ButtonTool10.SharedPropsInternal")
        ButtonTool10.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool10.ForceApplyResources = "SharedPropsInternal"
        Appearance17.Image = Global.Clinic13.My.Resources.Resources.Hand_icon
        resources.ApplyResources(Appearance17.FontData, "Appearance17.FontData")
        resources.ApplyResources(Appearance17, "Appearance17")
        Appearance17.ForceApplyResources = "FontData|"
        StateButtonTool2.SharedPropsInternal.AppearancesSmall.Appearance = Appearance17
        resources.ApplyResources(StateButtonTool2.SharedPropsInternal, "StateButtonTool2.SharedPropsInternal")
        StateButtonTool2.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        StateButtonTool2.ForceApplyResources = "SharedPropsInternal"
        resources.ApplyResources(ButtonTool12.SharedPropsInternal, "ButtonTool12.SharedPropsInternal")
        ButtonTool12.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool12.ForceApplyResources = "SharedPropsInternal"
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool2, ButtonTool7, ButtonTool8, ButtonTool9, ButtonTool10, StateButtonTool2, ButtonTool12})
        '
        'frmImageViewer_Fill_Panel
        '
        resources.ApplyResources(Me.frmImageViewer_Fill_Panel, "frmImageViewer_Fill_Panel")
        '
        'frmImageViewer_Fill_Panel.ClientArea
        '
        Me.frmImageViewer_Fill_Panel.ClientArea.Controls.Add(Me.Panel1)
        Me.frmImageViewer_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        Me.frmImageViewer_Fill_Panel.Name = "frmImageViewer_Fill_Panel"
        '
        'Panel1
        '
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Controls.Add(Me.pbxImage)
        Me.Panel1.Controls.Add(Me.btnCancel)
        Me.Panel1.Name = "Panel1"
        '
        'pbxImage
        '
        Me.pbxImage.BorderShadowColor = System.Drawing.Color.Empty
        resources.ApplyResources(Me.pbxImage, "pbxImage")
        Me.pbxImage.Name = "pbxImage"
        Me.pbxImage.ScaleImage = Infragistics.Win.ScaleImage.Always
        '
        'btnCancel
        '
        Me.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
        resources.ApplyResources(Me.btnCancel, "btnCancel")
        Me.btnCancel.Name = "btnCancel"
        '
        '_frmImageViewer_Toolbars_Dock_Area_Left
        '
        Me._frmImageViewer_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmImageViewer_Toolbars_Dock_Area_Left.BackColor = System.Drawing.SystemColors.Control
        Me._frmImageViewer_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._frmImageViewer_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmImageViewer_Toolbars_Dock_Area_Left, "_frmImageViewer_Toolbars_Dock_Area_Left")
        Me._frmImageViewer_Toolbars_Dock_Area_Left.Name = "_frmImageViewer_Toolbars_Dock_Area_Left"
        Me._frmImageViewer_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmImageViewer_Toolbars_Dock_Area_Right
        '
        Me._frmImageViewer_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmImageViewer_Toolbars_Dock_Area_Right.BackColor = System.Drawing.SystemColors.Control
        Me._frmImageViewer_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._frmImageViewer_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmImageViewer_Toolbars_Dock_Area_Right, "_frmImageViewer_Toolbars_Dock_Area_Right")
        Me._frmImageViewer_Toolbars_Dock_Area_Right.Name = "_frmImageViewer_Toolbars_Dock_Area_Right"
        Me._frmImageViewer_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmImageViewer_Toolbars_Dock_Area_Top
        '
        Me._frmImageViewer_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmImageViewer_Toolbars_Dock_Area_Top.BackColor = System.Drawing.SystemColors.Control
        Me._frmImageViewer_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._frmImageViewer_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmImageViewer_Toolbars_Dock_Area_Top, "_frmImageViewer_Toolbars_Dock_Area_Top")
        Me._frmImageViewer_Toolbars_Dock_Area_Top.Name = "_frmImageViewer_Toolbars_Dock_Area_Top"
        Me._frmImageViewer_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmImageViewer_Toolbars_Dock_Area_Bottom
        '
        Me._frmImageViewer_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmImageViewer_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.SystemColors.Control
        Me._frmImageViewer_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._frmImageViewer_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmImageViewer_Toolbars_Dock_Area_Bottom, "_frmImageViewer_Toolbars_Dock_Area_Bottom")
        Me._frmImageViewer_Toolbars_Dock_Area_Bottom.Name = "_frmImageViewer_Toolbars_Dock_Area_Bottom"
        Me._frmImageViewer_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'frmImageViewer
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.btnCancel
        Me.Controls.Add(Me.frmImageViewer_Fill_Panel)
        Me.Controls.Add(Me._frmImageViewer_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._frmImageViewer_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._frmImageViewer_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me._frmImageViewer_Toolbars_Dock_Area_Top)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow
        Me.Name = "frmImageViewer"
        Me.TopMost = True
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.frmImageViewer_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.frmImageViewer_Fill_Panel.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents frmImageViewer_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents _frmImageViewer_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmImageViewer_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmImageViewer_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmImageViewer_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents pbxImage As Infragistics.Win.UltraWinEditors.UltraPictureBox
    Friend WithEvents btnCancel As Infragistics.Win.Misc.UltraButton
End Class
