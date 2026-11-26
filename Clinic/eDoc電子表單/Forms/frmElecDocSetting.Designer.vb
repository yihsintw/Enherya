<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmElecDocSetting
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
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("UltraToolbar1")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("Close")
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("Close")
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me.frmElecDocSetting_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        Me.pnlContent = New System.Windows.Forms.Panel()
        Me.UltraSplitter1 = New Infragistics.Win.Misc.UltraSplitter()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.btnFieldNameMapping = New Infragistics.Win.Misc.UltraButton()
        Me.btnTreatmentForm = New Infragistics.Win.Misc.UltraButton()
        Me.btnFormMaintain = New Infragistics.Win.Misc.UltraButton()
        Me.btnFileMaintain = New Infragistics.Win.Misc.UltraButton()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.lblMenu = New Infragistics.Win.Misc.UltraLabel()
        Me._frmElecDocSetting_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmElecDocSetting_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmElecDocSetting_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmElecDocSetting_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.frmElecDocSetting_Fill_Panel.ClientArea.SuspendLayout()
        Me.frmElecDocSetting_Fill_Panel.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.SuspendLayout()
        '
        'UltraToolbarsManager1
        '
        Appearance11.FontData.SizeInPoints = 12.0!
        Me.UltraToolbarsManager1.Appearance = Appearance11
        Me.UltraToolbarsManager1.DesignerFlags = 1
        Me.UltraToolbarsManager1.DockWithinContainer = Me
        Me.UltraToolbarsManager1.DockWithinContainerBaseType = GetType(System.Windows.Forms.Form)
        UltraToolbar1.DockedColumn = 0
        UltraToolbar1.DockedRow = 0
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1})
        UltraToolbar1.Text = "UltraToolbar1"
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
        Appearance12.Image = Global.Clinic13.My.Resources.Resources.close
        ButtonTool2.SharedPropsInternal.AppearancesSmall.Appearance = Appearance12
        ButtonTool2.SharedPropsInternal.Caption = "關閉"
        ButtonTool2.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool2})
        '
        'frmElecDocSetting_Fill_Panel
        '
        '
        'frmElecDocSetting_Fill_Panel.ClientArea
        '
        Me.frmElecDocSetting_Fill_Panel.ClientArea.Controls.Add(Me.pnlContent)
        Me.frmElecDocSetting_Fill_Panel.ClientArea.Controls.Add(Me.UltraSplitter1)
        Me.frmElecDocSetting_Fill_Panel.ClientArea.Controls.Add(Me.Panel1)
        Me.frmElecDocSetting_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        Me.frmElecDocSetting_Fill_Panel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.frmElecDocSetting_Fill_Panel.Location = New System.Drawing.Point(0, 30)
        Me.frmElecDocSetting_Fill_Panel.Name = "frmElecDocSetting_Fill_Panel"
        Me.frmElecDocSetting_Fill_Panel.Size = New System.Drawing.Size(962, 493)
        Me.frmElecDocSetting_Fill_Panel.TabIndex = 0
        '
        'pnlContent
        '
        Me.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlContent.Location = New System.Drawing.Point(179, 0)
        Me.pnlContent.Name = "pnlContent"
        Me.pnlContent.Size = New System.Drawing.Size(783, 493)
        Me.pnlContent.TabIndex = 1
        '
        'UltraSplitter1
        '
        Me.UltraSplitter1.Location = New System.Drawing.Point(173, 0)
        Me.UltraSplitter1.Name = "UltraSplitter1"
        Me.UltraSplitter1.RestoreExtent = 0
        Me.UltraSplitter1.Size = New System.Drawing.Size(6, 493)
        Me.UltraSplitter1.TabIndex = 2
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.Panel3)
        Me.Panel1.Controls.Add(Me.Panel2)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(173, 493)
        Me.Panel1.TabIndex = 0
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.btnFieldNameMapping)
        Me.Panel3.Controls.Add(Me.btnTreatmentForm)
        Me.Panel3.Controls.Add(Me.btnFormMaintain)
        Me.Panel3.Controls.Add(Me.btnFileMaintain)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel3.Location = New System.Drawing.Point(0, 48)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(173, 445)
        Me.Panel3.TabIndex = 1
        '
        'btnFieldNameMapping
        '
        Appearance15.FontData.SizeInPoints = 12.0!
        Me.btnFieldNameMapping.Appearance = Appearance15
        Me.btnFieldNameMapping.ButtonStyle = Infragistics.Win.UIElementButtonStyle.WindowsVistaButton
        Me.btnFieldNameMapping.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnFieldNameMapping.Location = New System.Drawing.Point(0, 135)
        Me.btnFieldNameMapping.Name = "btnFieldNameMapping"
        Me.btnFieldNameMapping.Size = New System.Drawing.Size(173, 45)
        Me.btnFieldNameMapping.TabIndex = 4
        Me.btnFieldNameMapping.Text = "表單欄位名稱設定"
        '
        'btnTreatmentForm
        '
        Appearance13.FontData.SizeInPoints = 12.0!
        Me.btnTreatmentForm.Appearance = Appearance13
        Me.btnTreatmentForm.ButtonStyle = Infragistics.Win.UIElementButtonStyle.WindowsVistaButton
        Me.btnTreatmentForm.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnTreatmentForm.Location = New System.Drawing.Point(0, 90)
        Me.btnTreatmentForm.Name = "btnTreatmentForm"
        Me.btnTreatmentForm.Size = New System.Drawing.Size(173, 45)
        Me.btnTreatmentForm.TabIndex = 2
        Me.btnTreatmentForm.Text = "療程>衛教表單設定"
        '
        'btnFormMaintain
        '
        Appearance2.FontData.SizeInPoints = 12.0!
        Me.btnFormMaintain.Appearance = Appearance2
        Me.btnFormMaintain.ButtonStyle = Infragistics.Win.UIElementButtonStyle.WindowsVistaButton
        Me.btnFormMaintain.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnFormMaintain.Location = New System.Drawing.Point(0, 45)
        Me.btnFormMaintain.Name = "btnFormMaintain"
        Me.btnFormMaintain.Size = New System.Drawing.Size(173, 45)
        Me.btnFormMaintain.TabIndex = 3
        Me.btnFormMaintain.Text = "表單維護"
        Me.btnFormMaintain.Visible = False
        '
        'btnFileMaintain
        '
        Appearance1.FontData.SizeInPoints = 12.0!
        Me.btnFileMaintain.Appearance = Appearance1
        Me.btnFileMaintain.ButtonStyle = Infragistics.Win.UIElementButtonStyle.WindowsVistaButton
        Me.btnFileMaintain.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnFileMaintain.Location = New System.Drawing.Point(0, 0)
        Me.btnFileMaintain.Name = "btnFileMaintain"
        Me.btnFileMaintain.Size = New System.Drawing.Size(173, 45)
        Me.btnFileMaintain.TabIndex = 1
        Me.btnFileMaintain.Text = "檔案維護"
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.Panel2.Controls.Add(Me.lblMenu)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(173, 48)
        Me.Panel2.TabIndex = 1
        '
        'lblMenu
        '
        Appearance14.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(200, Byte), Integer))
        Appearance14.FontData.BoldAsString = "True"
        Appearance14.ForeColor = System.Drawing.Color.Yellow
        Appearance14.TextHAlignAsString = "Center"
        Appearance14.TextVAlignAsString = "Middle"
        Me.lblMenu.Appearance = Appearance14
        Me.lblMenu.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblMenu.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lblMenu.Location = New System.Drawing.Point(0, 0)
        Me.lblMenu.Name = "lblMenu"
        Me.lblMenu.Size = New System.Drawing.Size(173, 48)
        Me.lblMenu.TabIndex = 1
        Me.lblMenu.Text = "功能表"
        '
        '_frmElecDocSetting_Toolbars_Dock_Area_Left
        '
        Me._frmElecDocSetting_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmElecDocSetting_Toolbars_Dock_Area_Left.BackColor = System.Drawing.SystemColors.Control
        Me._frmElecDocSetting_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._frmElecDocSetting_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmElecDocSetting_Toolbars_Dock_Area_Left.Location = New System.Drawing.Point(0, 30)
        Me._frmElecDocSetting_Toolbars_Dock_Area_Left.Name = "_frmElecDocSetting_Toolbars_Dock_Area_Left"
        Me._frmElecDocSetting_Toolbars_Dock_Area_Left.Size = New System.Drawing.Size(0, 493)
        Me._frmElecDocSetting_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmElecDocSetting_Toolbars_Dock_Area_Right
        '
        Me._frmElecDocSetting_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmElecDocSetting_Toolbars_Dock_Area_Right.BackColor = System.Drawing.SystemColors.Control
        Me._frmElecDocSetting_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._frmElecDocSetting_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmElecDocSetting_Toolbars_Dock_Area_Right.Location = New System.Drawing.Point(962, 30)
        Me._frmElecDocSetting_Toolbars_Dock_Area_Right.Name = "_frmElecDocSetting_Toolbars_Dock_Area_Right"
        Me._frmElecDocSetting_Toolbars_Dock_Area_Right.Size = New System.Drawing.Size(0, 493)
        Me._frmElecDocSetting_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmElecDocSetting_Toolbars_Dock_Area_Top
        '
        Me._frmElecDocSetting_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmElecDocSetting_Toolbars_Dock_Area_Top.BackColor = System.Drawing.SystemColors.Control
        Me._frmElecDocSetting_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._frmElecDocSetting_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmElecDocSetting_Toolbars_Dock_Area_Top.Location = New System.Drawing.Point(0, 0)
        Me._frmElecDocSetting_Toolbars_Dock_Area_Top.Name = "_frmElecDocSetting_Toolbars_Dock_Area_Top"
        Me._frmElecDocSetting_Toolbars_Dock_Area_Top.Size = New System.Drawing.Size(962, 30)
        Me._frmElecDocSetting_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmElecDocSetting_Toolbars_Dock_Area_Bottom
        '
        Me._frmElecDocSetting_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmElecDocSetting_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.SystemColors.Control
        Me._frmElecDocSetting_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._frmElecDocSetting_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmElecDocSetting_Toolbars_Dock_Area_Bottom.Location = New System.Drawing.Point(0, 523)
        Me._frmElecDocSetting_Toolbars_Dock_Area_Bottom.Name = "_frmElecDocSetting_Toolbars_Dock_Area_Bottom"
        Me._frmElecDocSetting_Toolbars_Dock_Area_Bottom.Size = New System.Drawing.Size(962, 0)
        Me._frmElecDocSetting_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'frmElecDocSetting
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(962, 523)
        Me.Controls.Add(Me.frmElecDocSetting_Fill_Panel)
        Me.Controls.Add(Me._frmElecDocSetting_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._frmElecDocSetting_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._frmElecDocSetting_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me._frmElecDocSetting_Toolbars_Dock_Area_Top)
        Me.Name = "frmElecDocSetting"
        Me.Text = "電子表單設定設定"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.frmElecDocSetting_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.frmElecDocSetting_Fill_Panel.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.Panel3.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents frmElecDocSetting_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents _frmElecDocSetting_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmElecDocSetting_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmElecDocSetting_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmElecDocSetting_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents Panel1 As Panel
    Friend WithEvents btnFileMaintain As Infragistics.Win.Misc.UltraButton
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents lblMenu As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents btnTreatmentForm As Infragistics.Win.Misc.UltraButton
    Friend WithEvents pnlContent As Panel
    Friend WithEvents UltraSplitter1 As Infragistics.Win.Misc.UltraSplitter
    Friend WithEvents btnFormMaintain As Infragistics.Win.Misc.UltraButton
    Friend WithEvents btnFieldNameMapping As Infragistics.Win.Misc.UltraButton
End Class
