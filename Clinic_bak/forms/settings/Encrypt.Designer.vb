<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Encrypt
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Encrypt))
        Me.txtDestination = New System.Windows.Forms.TextBox()
        Me.btnAction = New System.Windows.Forms.Button()
        Me.txtSource = New System.Windows.Forms.TextBox()
        Me.rbnEncode = New System.Windows.Forms.RadioButton()
        Me.rbnDecode = New System.Windows.Forms.RadioButton()
        Me.UltraFormManager1 = New Infragistics.Win.UltraWinForm.UltraFormManager(Me.components)
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Top = New Infragistics.Win.UltraWinForm.UltraFormDockArea()
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Bottom = New Infragistics.Win.UltraWinForm.UltraFormDockArea()
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Left = New Infragistics.Win.UltraWinForm.UltraFormDockArea()
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Right = New Infragistics.Win.UltraWinForm.UltraFormDockArea()
        Me.Encrypt_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        CType(Me.UltraFormManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Encrypt_Fill_Panel.ClientArea.SuspendLayout()
        Me.Encrypt_Fill_Panel.SuspendLayout()
        Me.SuspendLayout()
        '
        'txtDestination
        '
        resources.ApplyResources(Me.txtDestination, "txtDestination")
        Me.txtDestination.Name = "txtDestination"
        '
        'btnAction
        '
        resources.ApplyResources(Me.btnAction, "btnAction")
        Me.btnAction.Name = "btnAction"
        Me.btnAction.UseVisualStyleBackColor = True
        '
        'txtSource
        '
        resources.ApplyResources(Me.txtSource, "txtSource")
        Me.txtSource.Name = "txtSource"
        '
        'rbnEncode
        '
        resources.ApplyResources(Me.rbnEncode, "rbnEncode")
        Me.rbnEncode.Checked = True
        Me.rbnEncode.Name = "rbnEncode"
        Me.rbnEncode.TabStop = True
        Me.rbnEncode.UseVisualStyleBackColor = True
        '
        'rbnDecode
        '
        resources.ApplyResources(Me.rbnDecode, "rbnDecode")
        Me.rbnDecode.Name = "rbnDecode"
        Me.rbnDecode.UseVisualStyleBackColor = True
        '
        'UltraFormManager1
        '
        Me.UltraFormManager1.Form = Me
        '
        '_EmpAccountMaintain_UltraFormManager_Dock_Area_Top
        '
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Top.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinForm.DockedPosition.Top
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Top.FormManager = Me.UltraFormManager1
        resources.ApplyResources(Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Top, "_EmpAccountMaintain_UltraFormManager_Dock_Area_Top")
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Top.Name = "_EmpAccountMaintain_UltraFormManager_Dock_Area_Top"
        '
        '_EmpAccountMaintain_UltraFormManager_Dock_Area_Bottom
        '
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Bottom.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinForm.DockedPosition.Bottom
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Bottom.FormManager = Me.UltraFormManager1
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Bottom.InitialResizeAreaExtent = 4
        resources.ApplyResources(Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Bottom, "_EmpAccountMaintain_UltraFormManager_Dock_Area_Bottom")
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Bottom.Name = "_EmpAccountMaintain_UltraFormManager_Dock_Area_Bottom"
        '
        '_EmpAccountMaintain_UltraFormManager_Dock_Area_Left
        '
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Left.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinForm.DockedPosition.Left
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Left.FormManager = Me.UltraFormManager1
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Left.InitialResizeAreaExtent = 4
        resources.ApplyResources(Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Left, "_EmpAccountMaintain_UltraFormManager_Dock_Area_Left")
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Left.Name = "_EmpAccountMaintain_UltraFormManager_Dock_Area_Left"
        '
        '_EmpAccountMaintain_UltraFormManager_Dock_Area_Right
        '
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Right.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinForm.DockedPosition.Right
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Right.FormManager = Me.UltraFormManager1
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Right.InitialResizeAreaExtent = 4
        resources.ApplyResources(Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Right, "_EmpAccountMaintain_UltraFormManager_Dock_Area_Right")
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Right.Name = "_EmpAccountMaintain_UltraFormManager_Dock_Area_Right"
        '
        'Encrypt_Fill_Panel
        '
        '
        'Encrypt_Fill_Panel.ClientArea
        '
        Me.Encrypt_Fill_Panel.ClientArea.Controls.Add(Me.rbnDecode)
        Me.Encrypt_Fill_Panel.ClientArea.Controls.Add(Me.rbnEncode)
        Me.Encrypt_Fill_Panel.ClientArea.Controls.Add(Me.btnAction)
        Me.Encrypt_Fill_Panel.ClientArea.Controls.Add(Me.txtSource)
        Me.Encrypt_Fill_Panel.ClientArea.Controls.Add(Me.txtDestination)
        Me.Encrypt_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        resources.ApplyResources(Me.Encrypt_Fill_Panel, "Encrypt_Fill_Panel")
        Me.Encrypt_Fill_Panel.Name = "Encrypt_Fill_Panel"
        '
        'Encrypt
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.Encrypt_Fill_Panel)
        Me.Controls.Add(Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Left)
        Me.Controls.Add(Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Right)
        Me.Controls.Add(Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Top)
        Me.Controls.Add(Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Bottom)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.Name = "Encrypt"
        Me.ShowIcon = False
        Me.TopMost = True
        CType(Me.UltraFormManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Encrypt_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.Encrypt_Fill_Panel.ClientArea.PerformLayout()
        Me.Encrypt_Fill_Panel.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents txtDestination As System.Windows.Forms.TextBox
    Friend WithEvents btnAction As System.Windows.Forms.Button
    Friend WithEvents txtSource As System.Windows.Forms.TextBox
    Friend WithEvents rbnEncode As System.Windows.Forms.RadioButton
    Friend WithEvents rbnDecode As System.Windows.Forms.RadioButton
    Friend WithEvents UltraFormManager1 As Infragistics.Win.UltraWinForm.UltraFormManager
    Friend WithEvents _EmpAccountMaintain_UltraFormManager_Dock_Area_Top As Infragistics.Win.UltraWinForm.UltraFormDockArea
    Friend WithEvents _EmpAccountMaintain_UltraFormManager_Dock_Area_Bottom As Infragistics.Win.UltraWinForm.UltraFormDockArea
    Friend WithEvents _EmpAccountMaintain_UltraFormManager_Dock_Area_Left As Infragistics.Win.UltraWinForm.UltraFormDockArea
    Friend WithEvents _EmpAccountMaintain_UltraFormManager_Dock_Area_Right As Infragistics.Win.UltraWinForm.UltraFormDockArea
    Friend WithEvents Encrypt_Fill_Panel As Infragistics.Win.Misc.UltraPanel
End Class
