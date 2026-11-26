<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class NumGenSys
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(NumGenSys))
        Me.cbxNumType = New System.Windows.Forms.ComboBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.btnUpdate = New System.Windows.Forms.Button()
        Me.btnClose = New System.Windows.Forms.Button()
        Me.txtPrefix = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtLength = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtNextNum = New System.Windows.Forms.TextBox()
        Me.bsNumGen = New System.Windows.Forms.BindingSource(Me.components)
        Me.UltraFormManager1 = New Infragistics.Win.UltraWinForm.UltraFormManager(Me.components)
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Top = New Infragistics.Win.UltraWinForm.UltraFormDockArea()
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Bottom = New Infragistics.Win.UltraWinForm.UltraFormDockArea()
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Left = New Infragistics.Win.UltraWinForm.UltraFormDockArea()
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Right = New Infragistics.Win.UltraWinForm.UltraFormDockArea()
        Me.NumGenSys_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        CType(Me.bsNumGen, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraFormManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.NumGenSys_Fill_Panel.ClientArea.SuspendLayout()
        Me.NumGenSys_Fill_Panel.SuspendLayout()
        Me.SuspendLayout()
        '
        'cbxNumType
        '
        Me.cbxNumType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxNumType.FormattingEnabled = True
        resources.ApplyResources(Me.cbxNumType, "cbxNumType")
        Me.cbxNumType.Name = "cbxNumType"
        '
        'Label1
        '
        resources.ApplyResources(Me.Label1, "Label1")
        Me.Label1.Name = "Label1"
        '
        'Label2
        '
        resources.ApplyResources(Me.Label2, "Label2")
        Me.Label2.Name = "Label2"
        '
        'btnUpdate
        '
        resources.ApplyResources(Me.btnUpdate, "btnUpdate")
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.UseVisualStyleBackColor = True
        '
        'btnClose
        '
        Me.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel
        resources.ApplyResources(Me.btnClose, "btnClose")
        Me.btnClose.Name = "btnClose"
        Me.btnClose.UseVisualStyleBackColor = True
        '
        'txtPrefix
        '
        resources.ApplyResources(Me.txtPrefix, "txtPrefix")
        Me.txtPrefix.Name = "txtPrefix"
        '
        'Label3
        '
        resources.ApplyResources(Me.Label3, "Label3")
        Me.Label3.Name = "Label3"
        '
        'txtLength
        '
        resources.ApplyResources(Me.txtLength, "txtLength")
        Me.txtLength.Name = "txtLength"
        '
        'Label4
        '
        resources.ApplyResources(Me.Label4, "Label4")
        Me.Label4.Name = "Label4"
        '
        'txtNextNum
        '
        resources.ApplyResources(Me.txtNextNum, "txtNextNum")
        Me.txtNextNum.Name = "txtNextNum"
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
        'NumGenSys_Fill_Panel
        '
        '
        'NumGenSys_Fill_Panel.ClientArea
        '
        Me.NumGenSys_Fill_Panel.ClientArea.Controls.Add(Me.txtLength)
        Me.NumGenSys_Fill_Panel.ClientArea.Controls.Add(Me.txtNextNum)
        Me.NumGenSys_Fill_Panel.ClientArea.Controls.Add(Me.txtPrefix)
        Me.NumGenSys_Fill_Panel.ClientArea.Controls.Add(Me.btnClose)
        Me.NumGenSys_Fill_Panel.ClientArea.Controls.Add(Me.btnUpdate)
        Me.NumGenSys_Fill_Panel.ClientArea.Controls.Add(Me.Label3)
        Me.NumGenSys_Fill_Panel.ClientArea.Controls.Add(Me.Label4)
        Me.NumGenSys_Fill_Panel.ClientArea.Controls.Add(Me.Label2)
        Me.NumGenSys_Fill_Panel.ClientArea.Controls.Add(Me.Label1)
        Me.NumGenSys_Fill_Panel.ClientArea.Controls.Add(Me.cbxNumType)
        Me.NumGenSys_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        resources.ApplyResources(Me.NumGenSys_Fill_Panel, "NumGenSys_Fill_Panel")
        Me.NumGenSys_Fill_Panel.Name = "NumGenSys_Fill_Panel"
        '
        'NumGenSys
        '
        Me.AcceptButton = Me.btnUpdate
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Control
        Me.CancelButton = Me.btnClose
        Me.Controls.Add(Me.NumGenSys_Fill_Panel)
        Me.Controls.Add(Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Left)
        Me.Controls.Add(Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Right)
        Me.Controls.Add(Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Top)
        Me.Controls.Add(Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Bottom)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.Name = "NumGenSys"
        Me.ShowIcon = False
        CType(Me.bsNumGen, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraFormManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.NumGenSys_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.NumGenSys_Fill_Panel.ClientArea.PerformLayout()
        Me.NumGenSys_Fill_Panel.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents cbxNumType As System.Windows.Forms.ComboBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents btnUpdate As System.Windows.Forms.Button
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents bsNumGen As System.Windows.Forms.BindingSource
    Friend WithEvents txtPrefix As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtLength As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtNextNum As System.Windows.Forms.TextBox
    Friend WithEvents UltraFormManager1 As Infragistics.Win.UltraWinForm.UltraFormManager
    Friend WithEvents NumGenSys_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents _EmpAccountMaintain_UltraFormManager_Dock_Area_Left As Infragistics.Win.UltraWinForm.UltraFormDockArea
    Friend WithEvents _EmpAccountMaintain_UltraFormManager_Dock_Area_Right As Infragistics.Win.UltraWinForm.UltraFormDockArea
    Friend WithEvents _EmpAccountMaintain_UltraFormManager_Dock_Area_Top As Infragistics.Win.UltraWinForm.UltraFormDockArea
    Friend WithEvents _EmpAccountMaintain_UltraFormManager_Dock_Area_Bottom As Infragistics.Win.UltraWinForm.UltraFormDockArea
End Class
