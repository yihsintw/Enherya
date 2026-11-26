<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmSingleImageViewer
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
        Me.components = New System.ComponentModel.Container
        Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("UltraToolbar1")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuClose")
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuClose")
        Me.pnlFooter = New System.Windows.Forms.Panel
        Me.pnlRemarks = New System.Windows.Forms.Panel
        Me.txtRemarks = New Infragistics.Win.UltraWinEditors.UltraTextEditor
        Me.UltraLabel6 = New Infragistics.Win.Misc.UltraLabel
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.lblDetailName = New Infragistics.Win.Misc.UltraLabel
        Me.UltraLabel5 = New Infragistics.Win.Misc.UltraLabel
        Me.lblOrderNum = New Infragistics.Win.Misc.UltraLabel
        Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel
        Me.lblCustName = New Infragistics.Win.Misc.UltraLabel
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel
        Me.pnlImage = New System.Windows.Forms.Panel
        Me.picBox = New System.Windows.Forms.PictureBox
        Me._frmSingleImageViewer_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me._frmSingleImageViewer_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
        Me._frmSingleImageViewer_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
        Me._frmSingleImageViewer_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
        Me.pnlFooter.SuspendLayout()
        Me.pnlRemarks.SuspendLayout()
        CType(Me.txtRemarks, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.pnlImage.SuspendLayout()
        CType(Me.picBox, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlFooter
        '
        Me.pnlFooter.Controls.Add(Me.pnlRemarks)
        Me.pnlFooter.Controls.Add(Me.Panel1)
        Me.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnlFooter.Location = New System.Drawing.Point(0, 556)
        Me.pnlFooter.Name = "pnlFooter"
        Me.pnlFooter.Size = New System.Drawing.Size(790, 52)
        Me.pnlFooter.TabIndex = 0
        '
        'pnlRemarks
        '
        Me.pnlRemarks.Controls.Add(Me.txtRemarks)
        Me.pnlRemarks.Controls.Add(Me.UltraLabel6)
        Me.pnlRemarks.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlRemarks.Location = New System.Drawing.Point(0, 27)
        Me.pnlRemarks.Name = "pnlRemarks"
        Me.pnlRemarks.Size = New System.Drawing.Size(790, 25)
        Me.pnlRemarks.TabIndex = 1
        '
        'txtRemarks
        '
        Me.txtRemarks.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtRemarks.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRemarks.Location = New System.Drawing.Point(45, 0)
        Me.txtRemarks.Name = "txtRemarks"
        Me.txtRemarks.ReadOnly = True
        Me.txtRemarks.Size = New System.Drawing.Size(745, 24)
        Me.txtRemarks.TabIndex = 2
        Me.txtRemarks.TabStop = False
        '
        'UltraLabel6
        '
        Appearance16.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(207, Byte), Integer), CType(CType(255, Byte), Integer))
        Appearance16.TextHAlignAsString = "Right"
        Appearance16.TextVAlignAsString = "Middle"
        Me.UltraLabel6.Appearance = Appearance16
        Me.UltraLabel6.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel6.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UltraLabel6.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel6.Name = "UltraLabel6"
        Me.UltraLabel6.Size = New System.Drawing.Size(45, 25)
        Me.UltraLabel6.TabIndex = 1
        Me.UltraLabel6.Text = "註解:"
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.lblDetailName)
        Me.Panel1.Controls.Add(Me.UltraLabel5)
        Me.Panel1.Controls.Add(Me.lblOrderNum)
        Me.Panel1.Controls.Add(Me.UltraLabel3)
        Me.Panel1.Controls.Add(Me.lblCustName)
        Me.Panel1.Controls.Add(Me.UltraLabel1)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(790, 27)
        Me.Panel1.TabIndex = 0
        '
        'lblDetailName
        '
        Appearance11.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(204, Byte), Integer))
        Appearance11.TextHAlignAsString = "Left"
        Appearance11.TextVAlignAsString = "Middle"
        Me.lblDetailName.Appearance = Appearance11
        Me.lblDetailName.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblDetailName.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle))
        Me.lblDetailName.Location = New System.Drawing.Point(341, 0)
        Me.lblDetailName.Name = "lblDetailName"
        Me.lblDetailName.Size = New System.Drawing.Size(449, 27)
        Me.lblDetailName.TabIndex = 5
        '
        'UltraLabel5
        '
        Appearance12.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(207, Byte), Integer), CType(CType(255, Byte), Integer))
        Appearance12.TextHAlignAsString = "Right"
        Appearance12.TextVAlignAsString = "Middle"
        Me.UltraLabel5.Appearance = Appearance12
        Me.UltraLabel5.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel5.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UltraLabel5.Location = New System.Drawing.Point(271, 0)
        Me.UltraLabel5.Name = "UltraLabel5"
        Me.UltraLabel5.Size = New System.Drawing.Size(70, 27)
        Me.UltraLabel5.TabIndex = 4
        Me.UltraLabel5.Text = "療程項目:"
        '
        'lblOrderNum
        '
        Appearance13.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(204, Byte), Integer))
        Appearance13.TextHAlignAsString = "Left"
        Appearance13.TextVAlignAsString = "Middle"
        Me.lblOrderNum.Appearance = Appearance13
        Me.lblOrderNum.Dock = System.Windows.Forms.DockStyle.Left
        Me.lblOrderNum.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle))
        Me.lblOrderNum.Location = New System.Drawing.Point(190, 0)
        Me.lblOrderNum.Name = "lblOrderNum"
        Me.lblOrderNum.Size = New System.Drawing.Size(81, 27)
        Me.lblOrderNum.TabIndex = 3
        '
        'UltraLabel3
        '
        Appearance14.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(207, Byte), Integer), CType(CType(255, Byte), Integer))
        Appearance14.TextHAlignAsString = "Right"
        Appearance14.TextVAlignAsString = "Middle"
        Me.UltraLabel3.Appearance = Appearance14
        Me.UltraLabel3.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UltraLabel3.Location = New System.Drawing.Point(120, 0)
        Me.UltraLabel3.Name = "UltraLabel3"
        Me.UltraLabel3.Size = New System.Drawing.Size(70, 27)
        Me.UltraLabel3.TabIndex = 2
        Me.UltraLabel3.Text = "訂單編號:"
        '
        'lblCustName
        '
        Appearance15.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(204, Byte), Integer))
        Appearance15.TextHAlignAsString = "Left"
        Appearance15.TextVAlignAsString = "Middle"
        Me.lblCustName.Appearance = Appearance15
        Me.lblCustName.Dock = System.Windows.Forms.DockStyle.Left
        Me.lblCustName.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle))
        Me.lblCustName.Location = New System.Drawing.Point(45, 0)
        Me.lblCustName.Name = "lblCustName"
        Me.lblCustName.Size = New System.Drawing.Size(75, 27)
        Me.lblCustName.TabIndex = 1
        '
        'UltraLabel1
        '
        Appearance17.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(207, Byte), Integer), CType(CType(255, Byte), Integer))
        Appearance17.TextHAlignAsString = "Right"
        Appearance17.TextVAlignAsString = "Middle"
        Me.UltraLabel1.Appearance = Appearance17
        Me.UltraLabel1.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UltraLabel1.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel1.Name = "UltraLabel1"
        Me.UltraLabel1.Size = New System.Drawing.Size(45, 27)
        Me.UltraLabel1.TabIndex = 0
        Me.UltraLabel1.Text = "客戶:"
        '
        'pnlImage
        '
        Me.pnlImage.Controls.Add(Me.picBox)
        Me.pnlImage.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlImage.Location = New System.Drawing.Point(0, 25)
        Me.pnlImage.Name = "pnlImage"
        Me.pnlImage.Size = New System.Drawing.Size(790, 531)
        Me.pnlImage.TabIndex = 0
        '
        'picBox
        '
        Me.picBox.Dock = System.Windows.Forms.DockStyle.Fill
        Me.picBox.Location = New System.Drawing.Point(0, 0)
        Me.picBox.Name = "picBox"
        Me.picBox.Size = New System.Drawing.Size(790, 531)
        Me.picBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picBox.TabIndex = 0
        Me.picBox.TabStop = False
        '
        '_frmSingleImageViewer_Toolbars_Dock_Area_Left
        '
        Me._frmSingleImageViewer_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmSingleImageViewer_Toolbars_Dock_Area_Left.BackColor = System.Drawing.SystemColors.Control
        Me._frmSingleImageViewer_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._frmSingleImageViewer_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmSingleImageViewer_Toolbars_Dock_Area_Left.Location = New System.Drawing.Point(0, 25)
        Me._frmSingleImageViewer_Toolbars_Dock_Area_Left.Name = "_frmSingleImageViewer_Toolbars_Dock_Area_Left"
        Me._frmSingleImageViewer_Toolbars_Dock_Area_Left.Size = New System.Drawing.Size(0, 583)
        Me._frmSingleImageViewer_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'UltraToolbarsManager1
        '
        Me.UltraToolbarsManager1.DesignerFlags = 1
        Me.UltraToolbarsManager1.DockWithinContainer = Me
        Me.UltraToolbarsManager1.DockWithinContainerBaseType = GetType(System.Windows.Forms.Form)
        Me.UltraToolbarsManager1.ShowFullMenusDelay = 500
        UltraToolbar1.DockedColumn = 0
        UltraToolbar1.DockedRow = 0
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1})
        UltraToolbar1.Text = "UltraToolbar1"
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
        ButtonTool2.SharedPropsInternal.Caption = "關閉"
        ButtonTool2.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.TextOnlyAlways
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool2})
        '
        '_frmSingleImageViewer_Toolbars_Dock_Area_Right
        '
        Me._frmSingleImageViewer_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmSingleImageViewer_Toolbars_Dock_Area_Right.BackColor = System.Drawing.SystemColors.Control
        Me._frmSingleImageViewer_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._frmSingleImageViewer_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmSingleImageViewer_Toolbars_Dock_Area_Right.Location = New System.Drawing.Point(790, 25)
        Me._frmSingleImageViewer_Toolbars_Dock_Area_Right.Name = "_frmSingleImageViewer_Toolbars_Dock_Area_Right"
        Me._frmSingleImageViewer_Toolbars_Dock_Area_Right.Size = New System.Drawing.Size(0, 583)
        Me._frmSingleImageViewer_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmSingleImageViewer_Toolbars_Dock_Area_Top
        '
        Me._frmSingleImageViewer_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmSingleImageViewer_Toolbars_Dock_Area_Top.BackColor = System.Drawing.SystemColors.Control
        Me._frmSingleImageViewer_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._frmSingleImageViewer_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmSingleImageViewer_Toolbars_Dock_Area_Top.Location = New System.Drawing.Point(0, 0)
        Me._frmSingleImageViewer_Toolbars_Dock_Area_Top.Name = "_frmSingleImageViewer_Toolbars_Dock_Area_Top"
        Me._frmSingleImageViewer_Toolbars_Dock_Area_Top.Size = New System.Drawing.Size(790, 25)
        Me._frmSingleImageViewer_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmSingleImageViewer_Toolbars_Dock_Area_Bottom
        '
        Me._frmSingleImageViewer_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmSingleImageViewer_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.SystemColors.Control
        Me._frmSingleImageViewer_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._frmSingleImageViewer_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmSingleImageViewer_Toolbars_Dock_Area_Bottom.Location = New System.Drawing.Point(0, 608)
        Me._frmSingleImageViewer_Toolbars_Dock_Area_Bottom.Name = "_frmSingleImageViewer_Toolbars_Dock_Area_Bottom"
        Me._frmSingleImageViewer_Toolbars_Dock_Area_Bottom.Size = New System.Drawing.Size(790, 0)
        Me._frmSingleImageViewer_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'frmSingleImageViewer
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(790, 608)
        Me.Controls.Add(Me.pnlImage)
        Me.Controls.Add(Me.pnlFooter)
        Me.Controls.Add(Me._frmSingleImageViewer_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._frmSingleImageViewer_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._frmSingleImageViewer_Toolbars_Dock_Area_Top)
        Me.Controls.Add(Me._frmSingleImageViewer_Toolbars_Dock_Area_Bottom)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmSingleImageViewer"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "檢視圖片"
        Me.pnlFooter.ResumeLayout(False)
        Me.pnlRemarks.ResumeLayout(False)
        Me.pnlRemarks.PerformLayout()
        CType(Me.txtRemarks, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.pnlImage.ResumeLayout(False)
        CType(Me.picBox, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents pnlFooter As System.Windows.Forms.Panel
    Friend WithEvents pnlImage As System.Windows.Forms.Panel
    Friend WithEvents picBox As System.Windows.Forms.PictureBox
    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents _frmSingleImageViewer_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmSingleImageViewer_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmSingleImageViewer_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmSingleImageViewer_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents lblDetailName As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel5 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents lblOrderNum As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel3 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents lblCustName As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents pnlRemarks As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel6 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtRemarks As Infragistics.Win.UltraWinEditors.UltraTextEditor
End Class
