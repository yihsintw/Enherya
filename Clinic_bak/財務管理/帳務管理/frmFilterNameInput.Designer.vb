<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmFilterNameInput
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
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("UltraToolbar1")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("Cancel")
        Dim ButtonTool3 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("Update")
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("Cancel")
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool4 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("Update")
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmFilterNameInput))
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me.frmFilterNameInput_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        Me.txtFilterDescription = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.txtFilterName = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me._frmFilterNameInput_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmFilterNameInput_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmFilterNameInput_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmFilterNameInput_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.bwUpdate = New System.ComponentModel.BackgroundWorker()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.frmFilterNameInput_Fill_Panel.ClientArea.SuspendLayout()
        Me.frmFilterNameInput_Fill_Panel.SuspendLayout()
        CType(Me.txtFilterDescription, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        Me.Panel1.SuspendLayout()
        CType(Me.txtFilterName, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'UltraToolbarsManager1
        '
        Appearance12.FontData.SizeInPoints = 11.0!
        Me.UltraToolbarsManager1.Appearance = Appearance12
        Me.UltraToolbarsManager1.DesignerFlags = 1
        Me.UltraToolbarsManager1.DockWithinContainer = Me
        Me.UltraToolbarsManager1.DockWithinContainerBaseType = GetType(System.Windows.Forms.Form)
        UltraToolbar1.DockedColumn = 0
        UltraToolbar1.DockedRow = 0
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1, ButtonTool3})
        UltraToolbar1.Text = "UltraToolbar1"
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
        Appearance11.Image = Global.Clinic13.My.Resources.Resources.ExitForm
        ButtonTool2.SharedPropsInternal.AppearancesSmall.Appearance = Appearance11
        ButtonTool2.SharedPropsInternal.Caption = "取消"
        ButtonTool2.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        Appearance13.Image = CType(resources.GetObject("Appearance13.Image"), Object)
        ButtonTool4.SharedPropsInternal.AppearancesSmall.Appearance = Appearance13
        ButtonTool4.SharedPropsInternal.Caption = "變更並關閉"
        ButtonTool4.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool2, ButtonTool4})
        '
        'frmFilterNameInput_Fill_Panel
        '
        '
        'frmFilterNameInput_Fill_Panel.ClientArea
        '
        Me.frmFilterNameInput_Fill_Panel.ClientArea.Controls.Add(Me.txtFilterDescription)
        Me.frmFilterNameInput_Fill_Panel.ClientArea.Controls.Add(Me.Panel2)
        Me.frmFilterNameInput_Fill_Panel.ClientArea.Controls.Add(Me.Panel1)
        Me.frmFilterNameInput_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        Me.frmFilterNameInput_Fill_Panel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.frmFilterNameInput_Fill_Panel.Location = New System.Drawing.Point(0, 29)
        Me.frmFilterNameInput_Fill_Panel.Name = "frmFilterNameInput_Fill_Panel"
        Me.frmFilterNameInput_Fill_Panel.Size = New System.Drawing.Size(511, 307)
        Me.frmFilterNameInput_Fill_Panel.TabIndex = 0
        '
        'txtFilterDescription
        '
        Me.txtFilterDescription.AutoSize = False
        Me.txtFilterDescription.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtFilterDescription.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.txtFilterDescription.Location = New System.Drawing.Point(0, 60)
        Me.txtFilterDescription.Multiline = True
        Me.txtFilterDescription.Name = "txtFilterDescription"
        Me.txtFilterDescription.Scrollbars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtFilterDescription.Size = New System.Drawing.Size(511, 247)
        Me.txtFilterDescription.TabIndex = 2
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.UltraLabel2)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel2.Location = New System.Drawing.Point(0, 30)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(511, 30)
        Me.Panel2.TabIndex = 1
        '
        'UltraLabel2
        '
        Appearance14.TextHAlignAsString = "Center"
        Appearance14.TextVAlignAsString = "Middle"
        Me.UltraLabel2.Appearance = Appearance14
        Me.UltraLabel2.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel2.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel2.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel2.Name = "UltraLabel2"
        Me.UltraLabel2.Size = New System.Drawing.Size(81, 30)
        Me.UltraLabel2.TabIndex = 0
        Me.UltraLabel2.Text = "條件說明"
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.txtFilterName)
        Me.Panel1.Controls.Add(Me.UltraLabel1)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(511, 30)
        Me.Panel1.TabIndex = 0
        '
        'txtFilterName
        '
        Me.txtFilterName.AutoSize = False
        Me.txtFilterName.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtFilterName.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.txtFilterName.Location = New System.Drawing.Point(81, 0)
        Me.txtFilterName.Name = "txtFilterName"
        Me.txtFilterName.Size = New System.Drawing.Size(430, 30)
        Me.txtFilterName.TabIndex = 1
        '
        'UltraLabel1
        '
        Appearance15.TextHAlignAsString = "Center"
        Appearance15.TextVAlignAsString = "Middle"
        Me.UltraLabel1.Appearance = Appearance15
        Me.UltraLabel1.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel1.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel1.Name = "UltraLabel1"
        Me.UltraLabel1.Size = New System.Drawing.Size(81, 30)
        Me.UltraLabel1.TabIndex = 0
        Me.UltraLabel1.Text = "條件名稱"
        '
        '_frmFilterNameInput_Toolbars_Dock_Area_Left
        '
        Me._frmFilterNameInput_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmFilterNameInput_Toolbars_Dock_Area_Left.BackColor = System.Drawing.SystemColors.Control
        Me._frmFilterNameInput_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._frmFilterNameInput_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmFilterNameInput_Toolbars_Dock_Area_Left.Location = New System.Drawing.Point(0, 29)
        Me._frmFilterNameInput_Toolbars_Dock_Area_Left.Name = "_frmFilterNameInput_Toolbars_Dock_Area_Left"
        Me._frmFilterNameInput_Toolbars_Dock_Area_Left.Size = New System.Drawing.Size(0, 307)
        Me._frmFilterNameInput_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmFilterNameInput_Toolbars_Dock_Area_Right
        '
        Me._frmFilterNameInput_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmFilterNameInput_Toolbars_Dock_Area_Right.BackColor = System.Drawing.SystemColors.Control
        Me._frmFilterNameInput_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._frmFilterNameInput_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmFilterNameInput_Toolbars_Dock_Area_Right.Location = New System.Drawing.Point(511, 29)
        Me._frmFilterNameInput_Toolbars_Dock_Area_Right.Name = "_frmFilterNameInput_Toolbars_Dock_Area_Right"
        Me._frmFilterNameInput_Toolbars_Dock_Area_Right.Size = New System.Drawing.Size(0, 307)
        Me._frmFilterNameInput_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmFilterNameInput_Toolbars_Dock_Area_Top
        '
        Me._frmFilterNameInput_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmFilterNameInput_Toolbars_Dock_Area_Top.BackColor = System.Drawing.SystemColors.Control
        Me._frmFilterNameInput_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._frmFilterNameInput_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmFilterNameInput_Toolbars_Dock_Area_Top.Location = New System.Drawing.Point(0, 0)
        Me._frmFilterNameInput_Toolbars_Dock_Area_Top.Name = "_frmFilterNameInput_Toolbars_Dock_Area_Top"
        Me._frmFilterNameInput_Toolbars_Dock_Area_Top.Size = New System.Drawing.Size(511, 29)
        Me._frmFilterNameInput_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmFilterNameInput_Toolbars_Dock_Area_Bottom
        '
        Me._frmFilterNameInput_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmFilterNameInput_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.SystemColors.Control
        Me._frmFilterNameInput_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._frmFilterNameInput_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmFilterNameInput_Toolbars_Dock_Area_Bottom.Location = New System.Drawing.Point(0, 336)
        Me._frmFilterNameInput_Toolbars_Dock_Area_Bottom.Name = "_frmFilterNameInput_Toolbars_Dock_Area_Bottom"
        Me._frmFilterNameInput_Toolbars_Dock_Area_Bottom.Size = New System.Drawing.Size(511, 0)
        Me._frmFilterNameInput_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'bwUpdate
        '
        '
        'frmFilterNameInput
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(511, 336)
        Me.Controls.Add(Me.frmFilterNameInput_Fill_Panel)
        Me.Controls.Add(Me._frmFilterNameInput_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._frmFilterNameInput_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._frmFilterNameInput_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me._frmFilterNameInput_Toolbars_Dock_Area_Top)
        Me.KeyPreview = True
        Me.Name = "frmFilterNameInput"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "frmFilterNameInput"
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.frmFilterNameInput_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.frmFilterNameInput_Fill_Panel.ResumeLayout(False)
        CType(Me.txtFilterDescription, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        CType(Me.txtFilterName, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents frmFilterNameInput_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents _frmFilterNameInput_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmFilterNameInput_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmFilterNameInput_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmFilterNameInput_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents txtFilterName As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtFilterDescription As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents bwUpdate As System.ComponentModel.BackgroundWorker
End Class
