<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AppPermissionSetting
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(AppPermissionSetting))
        Me.AppPermissionSetting_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        Me.btnClose = New System.Windows.Forms.Button()
        Me.btnUpdate = New System.Windows.Forms.Button()
        Me.chkEnable = New System.Windows.Forms.CheckBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.cbxPriority = New System.Windows.Forms.ComboBox()
        Me.cbxApps = New System.Windows.Forms.ComboBox()
        Me.bsPermision = New System.Windows.Forms.BindingSource(Me.components)
        Me.UltraFormManager1 = New Infragistics.Win.UltraWinForm.UltraFormManager(Me.components)
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Top = New Infragistics.Win.UltraWinForm.UltraFormDockArea()
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Bottom = New Infragistics.Win.UltraWinForm.UltraFormDockArea()
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Left = New Infragistics.Win.UltraWinForm.UltraFormDockArea()
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Right = New Infragistics.Win.UltraWinForm.UltraFormDockArea()
        Me.AppPermissionSetting_Fill_Panel.ClientArea.SuspendLayout()
        Me.AppPermissionSetting_Fill_Panel.SuspendLayout()
        CType(Me.bsPermision, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraFormManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'AppPermissionSetting_Fill_Panel
        '
        resources.ApplyResources(Me.AppPermissionSetting_Fill_Panel, "AppPermissionSetting_Fill_Panel")
        '
        'AppPermissionSetting_Fill_Panel.ClientArea
        '
        resources.ApplyResources(Me.AppPermissionSetting_Fill_Panel.ClientArea, "AppPermissionSetting_Fill_Panel.ClientArea")
        Me.AppPermissionSetting_Fill_Panel.ClientArea.Controls.Add(Me.btnClose)
        Me.AppPermissionSetting_Fill_Panel.ClientArea.Controls.Add(Me.btnUpdate)
        Me.AppPermissionSetting_Fill_Panel.ClientArea.Controls.Add(Me.chkEnable)
        Me.AppPermissionSetting_Fill_Panel.ClientArea.Controls.Add(Me.Label2)
        Me.AppPermissionSetting_Fill_Panel.ClientArea.Controls.Add(Me.Label1)
        Me.AppPermissionSetting_Fill_Panel.ClientArea.Controls.Add(Me.cbxPriority)
        Me.AppPermissionSetting_Fill_Panel.ClientArea.Controls.Add(Me.cbxApps)
        Me.AppPermissionSetting_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        Me.AppPermissionSetting_Fill_Panel.Name = "AppPermissionSetting_Fill_Panel"
        '
        'btnClose
        '
        resources.ApplyResources(Me.btnClose, "btnClose")
        Me.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btnClose.Name = "btnClose"
        Me.btnClose.UseVisualStyleBackColor = True
        '
        'btnUpdate
        '
        resources.ApplyResources(Me.btnUpdate, "btnUpdate")
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.UseVisualStyleBackColor = True
        '
        'chkEnable
        '
        resources.ApplyResources(Me.chkEnable, "chkEnable")
        Me.chkEnable.Name = "chkEnable"
        Me.chkEnable.UseVisualStyleBackColor = True
        '
        'Label2
        '
        resources.ApplyResources(Me.Label2, "Label2")
        Me.Label2.Name = "Label2"
        '
        'Label1
        '
        resources.ApplyResources(Me.Label1, "Label1")
        Me.Label1.Name = "Label1"
        '
        'cbxPriority
        '
        resources.ApplyResources(Me.cbxPriority, "cbxPriority")
        Me.cbxPriority.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxPriority.FormattingEnabled = True
        Me.cbxPriority.Name = "cbxPriority"
        '
        'cbxApps
        '
        resources.ApplyResources(Me.cbxApps, "cbxApps")
        Me.cbxApps.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxApps.FormattingEnabled = True
        Me.cbxApps.Name = "cbxApps"
        '
        'UltraFormManager1
        '
        Me.UltraFormManager1.Form = Me
        '
        '_EmpAccountMaintain_UltraFormManager_Dock_Area_Top
        '
        resources.ApplyResources(Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Top, "_EmpAccountMaintain_UltraFormManager_Dock_Area_Top")
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Top.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinForm.DockedPosition.Top
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Top.FormManager = Me.UltraFormManager1
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Top.Name = "_EmpAccountMaintain_UltraFormManager_Dock_Area_Top"
        '
        '_EmpAccountMaintain_UltraFormManager_Dock_Area_Bottom
        '
        resources.ApplyResources(Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Bottom, "_EmpAccountMaintain_UltraFormManager_Dock_Area_Bottom")
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Bottom.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinForm.DockedPosition.Bottom
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Bottom.FormManager = Me.UltraFormManager1
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Bottom.InitialResizeAreaExtent = 4
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Bottom.Name = "_EmpAccountMaintain_UltraFormManager_Dock_Area_Bottom"
        '
        '_EmpAccountMaintain_UltraFormManager_Dock_Area_Left
        '
        resources.ApplyResources(Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Left, "_EmpAccountMaintain_UltraFormManager_Dock_Area_Left")
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Left.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinForm.DockedPosition.Left
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Left.FormManager = Me.UltraFormManager1
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Left.InitialResizeAreaExtent = 4
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Left.Name = "_EmpAccountMaintain_UltraFormManager_Dock_Area_Left"
        '
        '_EmpAccountMaintain_UltraFormManager_Dock_Area_Right
        '
        resources.ApplyResources(Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Right, "_EmpAccountMaintain_UltraFormManager_Dock_Area_Right")
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Right.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinForm.DockedPosition.Right
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Right.FormManager = Me.UltraFormManager1
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Right.InitialResizeAreaExtent = 4
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Right.Name = "_EmpAccountMaintain_UltraFormManager_Dock_Area_Right"
        '
        'AppPermissionSetting
        '
        Me.AcceptButton = Me.btnUpdate
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.CancelButton = Me.btnClose
        Me.Controls.Add(Me.AppPermissionSetting_Fill_Panel)
        Me.Controls.Add(Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Left)
        Me.Controls.Add(Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Right)
        Me.Controls.Add(Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Top)
        Me.Controls.Add(Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Bottom)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.Name = "AppPermissionSetting"
        Me.ShowIcon = False
        Me.AppPermissionSetting_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.AppPermissionSetting_Fill_Panel.ClientArea.PerformLayout()
        Me.AppPermissionSetting_Fill_Panel.ResumeLayout(False)
        CType(Me.bsPermision, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraFormManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents cbxApps As System.Windows.Forms.ComboBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents cbxPriority As System.Windows.Forms.ComboBox
    Friend WithEvents chkEnable As System.Windows.Forms.CheckBox
    Friend WithEvents btnUpdate As System.Windows.Forms.Button
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents bsPermision As System.Windows.Forms.BindingSource
    Friend WithEvents UltraFormManager1 As Infragistics.Win.UltraWinForm.UltraFormManager
    Friend WithEvents AppPermissionSetting_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents _EmpAccountMaintain_UltraFormManager_Dock_Area_Left As Infragistics.Win.UltraWinForm.UltraFormDockArea
    Friend WithEvents _EmpAccountMaintain_UltraFormManager_Dock_Area_Right As Infragistics.Win.UltraWinForm.UltraFormDockArea
    Friend WithEvents _EmpAccountMaintain_UltraFormManager_Dock_Area_Top As Infragistics.Win.UltraWinForm.UltraFormDockArea
    Friend WithEvents _EmpAccountMaintain_UltraFormManager_Dock_Area_Bottom As Infragistics.Win.UltraWinForm.UltraFormDockArea
End Class
