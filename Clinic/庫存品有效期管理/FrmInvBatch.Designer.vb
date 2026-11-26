<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmInvBatch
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
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("UltraToolbar1")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("關閉")
        Dim ButtonTool3 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("新增")
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("關閉")
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool4 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("新增")
        Dim Appearance18 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance19 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me.FrmInvBatch_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.txtQty = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel4 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.dtpExpDate = New Infragistics.Win.UltraWinEditors.UltraDateTimeEditor()
        Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtBatchNo = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me._FrmInvBatch_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._FrmInvBatch_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._FrmInvBatch_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._FrmInvBatch_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.bwUpdate = New System.ComponentModel.BackgroundWorker()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.FrmInvBatch_Fill_Panel.ClientArea.SuspendLayout()
        Me.FrmInvBatch_Fill_Panel.SuspendLayout()
        Me.Panel1.SuspendLayout()
        CType(Me.txtQty, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel3.SuspendLayout()
        CType(Me.dtpExpDate, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        CType(Me.txtBatchNo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'UltraToolbarsManager1
        '
        Appearance11.FontData.SizeInPoints = 11.0!
        Me.UltraToolbarsManager1.Appearance = Appearance11
        Me.UltraToolbarsManager1.DesignerFlags = 1
        Me.UltraToolbarsManager1.DockWithinContainer = Me
        Me.UltraToolbarsManager1.DockWithinContainerBaseType = GetType(System.Windows.Forms.Form)
        UltraToolbar1.DockedColumn = 0
        UltraToolbar1.DockedRow = 0
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1, ButtonTool3})
        UltraToolbar1.Text = "UltraToolbar1"
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
        Appearance12.Image = Global.Clinic13.My.Resources.Resources.ExitForm
        ButtonTool2.SharedPropsInternal.AppearancesSmall.Appearance = Appearance12
        ButtonTool2.SharedPropsInternal.Caption = "關閉"
        ButtonTool2.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        Appearance18.Image = Global.Clinic13.My.Resources.Resources.add
        ButtonTool4.SharedPropsInternal.AppearancesSmall.Appearance = Appearance18
        ButtonTool4.SharedPropsInternal.Caption = "新增"
        ButtonTool4.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool2, ButtonTool4})
        '
        'FrmInvBatch_Fill_Panel
        '
        '
        'FrmInvBatch_Fill_Panel.ClientArea
        '
        Me.FrmInvBatch_Fill_Panel.ClientArea.Controls.Add(Me.Panel1)
        Me.FrmInvBatch_Fill_Panel.ClientArea.Controls.Add(Me.Panel3)
        Me.FrmInvBatch_Fill_Panel.ClientArea.Controls.Add(Me.Panel2)
        Me.FrmInvBatch_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        Me.FrmInvBatch_Fill_Panel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.FrmInvBatch_Fill_Panel.Location = New System.Drawing.Point(0, 29)
        Me.FrmInvBatch_Fill_Panel.Name = "FrmInvBatch_Fill_Panel"
        Me.FrmInvBatch_Fill_Panel.Size = New System.Drawing.Size(256, 108)
        Me.FrmInvBatch_Fill_Panel.TabIndex = 0
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.txtQty)
        Me.Panel1.Controls.Add(Me.UltraLabel4)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 69)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(256, 32)
        Me.Panel1.TabIndex = 3
        '
        'txtQty
        '
        Appearance16.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
        Appearance16.FontData.SizeInPoints = 11.0!
        Appearance16.TextHAlignAsString = "Center"
        Me.txtQty.Appearance = Appearance16
        Me.txtQty.AutoSize = False
        Me.txtQty.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
        Me.txtQty.Dock = System.Windows.Forms.DockStyle.Left
        Me.txtQty.Location = New System.Drawing.Point(80, 0)
        Me.txtQty.Name = "txtQty"
        Me.txtQty.Size = New System.Drawing.Size(62, 32)
        Me.txtQty.TabIndex = 3
        Me.txtQty.Text = "1"
        '
        'UltraLabel4
        '
        Appearance13.TextVAlignAsString = "Middle"
        Me.UltraLabel4.Appearance = Appearance13
        Me.UltraLabel4.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel4.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel4.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel4.Name = "UltraLabel4"
        Me.UltraLabel4.Size = New System.Drawing.Size(80, 32)
        Me.UltraLabel4.TabIndex = 0
        Me.UltraLabel4.Text = "庫存量"
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.dtpExpDate)
        Me.Panel3.Controls.Add(Me.UltraLabel3)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel3.Location = New System.Drawing.Point(0, 37)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(256, 32)
        Me.Panel3.TabIndex = 2
        '
        'dtpExpDate
        '
        Appearance3.FontData.SizeInPoints = 11.0!
        Me.dtpExpDate.Appearance = Appearance3
        Me.dtpExpDate.AutoSize = False
        Me.dtpExpDate.DateTime = New Date(2018, 2, 25, 0, 0, 0, 0)
        Me.dtpExpDate.Dock = System.Windows.Forms.DockStyle.Left
        Me.dtpExpDate.FormatProvider = New System.Globalization.CultureInfo("zh-TW")
        Me.dtpExpDate.Location = New System.Drawing.Point(80, 0)
        Me.dtpExpDate.Name = "dtpExpDate"
        Me.dtpExpDate.Size = New System.Drawing.Size(157, 32)
        Me.dtpExpDate.TabIndex = 1
        Me.dtpExpDate.Value = New Date(2018, 2, 25, 0, 0, 0, 0)
        '
        'UltraLabel3
        '
        Appearance4.TextVAlignAsString = "Middle"
        Me.UltraLabel3.Appearance = Appearance4
        Me.UltraLabel3.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel3.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel3.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel3.Name = "UltraLabel3"
        Me.UltraLabel3.Size = New System.Drawing.Size(80, 32)
        Me.UltraLabel3.TabIndex = 0
        Me.UltraLabel3.Text = "有效期"
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.UltraLabel1)
        Me.Panel2.Controls.Add(Me.txtBatchNo)
        Me.Panel2.Controls.Add(Me.UltraLabel2)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(256, 37)
        Me.Panel2.TabIndex = 1
        '
        'UltraLabel1
        '
        Appearance17.TextVAlignAsString = "Middle"
        Me.UltraLabel1.Appearance = Appearance17
        Me.UltraLabel1.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel1.Location = New System.Drawing.Point(127, 0)
        Me.UltraLabel1.Name = "UltraLabel1"
        Me.UltraLabel1.Size = New System.Drawing.Size(231, 37)
        Me.UltraLabel1.TabIndex = 3
        Me.UltraLabel1.Text = "(建議的批號)"
        '
        'txtBatchNo
        '
        Appearance2.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
        Appearance2.FontData.SizeInPoints = 11.0!
        Appearance2.TextHAlignAsString = "Center"
        Me.txtBatchNo.Appearance = Appearance2
        Me.txtBatchNo.AutoSize = False
        Me.txtBatchNo.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
        Me.txtBatchNo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtBatchNo.Dock = System.Windows.Forms.DockStyle.Left
        Me.txtBatchNo.Location = New System.Drawing.Point(80, 0)
        Me.txtBatchNo.Name = "txtBatchNo"
        Me.txtBatchNo.Size = New System.Drawing.Size(47, 37)
        Me.txtBatchNo.TabIndex = 2
        '
        'UltraLabel2
        '
        Appearance19.TextVAlignAsString = "Middle"
        Me.UltraLabel2.Appearance = Appearance19
        Me.UltraLabel2.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel2.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel2.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel2.Name = "UltraLabel2"
        Me.UltraLabel2.Size = New System.Drawing.Size(80, 37)
        Me.UltraLabel2.TabIndex = 0
        Me.UltraLabel2.Text = "標籤編號"
        '
        '_FrmInvBatch_Toolbars_Dock_Area_Left
        '
        Me._FrmInvBatch_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._FrmInvBatch_Toolbars_Dock_Area_Left.BackColor = System.Drawing.SystemColors.Control
        Me._FrmInvBatch_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._FrmInvBatch_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        Me._FrmInvBatch_Toolbars_Dock_Area_Left.Location = New System.Drawing.Point(0, 29)
        Me._FrmInvBatch_Toolbars_Dock_Area_Left.Name = "_FrmInvBatch_Toolbars_Dock_Area_Left"
        Me._FrmInvBatch_Toolbars_Dock_Area_Left.Size = New System.Drawing.Size(0, 108)
        Me._FrmInvBatch_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_FrmInvBatch_Toolbars_Dock_Area_Right
        '
        Me._FrmInvBatch_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._FrmInvBatch_Toolbars_Dock_Area_Right.BackColor = System.Drawing.SystemColors.Control
        Me._FrmInvBatch_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._FrmInvBatch_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        Me._FrmInvBatch_Toolbars_Dock_Area_Right.Location = New System.Drawing.Point(256, 29)
        Me._FrmInvBatch_Toolbars_Dock_Area_Right.Name = "_FrmInvBatch_Toolbars_Dock_Area_Right"
        Me._FrmInvBatch_Toolbars_Dock_Area_Right.Size = New System.Drawing.Size(0, 108)
        Me._FrmInvBatch_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_FrmInvBatch_Toolbars_Dock_Area_Top
        '
        Me._FrmInvBatch_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._FrmInvBatch_Toolbars_Dock_Area_Top.BackColor = System.Drawing.SystemColors.Control
        Me._FrmInvBatch_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._FrmInvBatch_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        Me._FrmInvBatch_Toolbars_Dock_Area_Top.Location = New System.Drawing.Point(0, 0)
        Me._FrmInvBatch_Toolbars_Dock_Area_Top.Name = "_FrmInvBatch_Toolbars_Dock_Area_Top"
        Me._FrmInvBatch_Toolbars_Dock_Area_Top.Size = New System.Drawing.Size(256, 29)
        Me._FrmInvBatch_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_FrmInvBatch_Toolbars_Dock_Area_Bottom
        '
        Me._FrmInvBatch_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._FrmInvBatch_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.SystemColors.Control
        Me._FrmInvBatch_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._FrmInvBatch_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        Me._FrmInvBatch_Toolbars_Dock_Area_Bottom.Location = New System.Drawing.Point(0, 137)
        Me._FrmInvBatch_Toolbars_Dock_Area_Bottom.Name = "_FrmInvBatch_Toolbars_Dock_Area_Bottom"
        Me._FrmInvBatch_Toolbars_Dock_Area_Bottom.Size = New System.Drawing.Size(256, 0)
        Me._FrmInvBatch_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'bwUpdate
        '
        '
        'FrmInvBatch
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(256, 137)
        Me.Controls.Add(Me.FrmInvBatch_Fill_Panel)
        Me.Controls.Add(Me._FrmInvBatch_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._FrmInvBatch_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._FrmInvBatch_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me._FrmInvBatch_Toolbars_Dock_Area_Top)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.KeyPreview = True
        Me.Name = "FrmInvBatch"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "庫存品批號標籤"
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.FrmInvBatch_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.FrmInvBatch_Fill_Panel.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        CType(Me.txtQty, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel3.ResumeLayout(False)
        CType(Me.dtpExpDate, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        CType(Me.txtBatchNo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents FrmInvBatch_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents _FrmInvBatch_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _FrmInvBatch_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _FrmInvBatch_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _FrmInvBatch_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents Panel2 As Panel
    Friend WithEvents txtBatchNo As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents UltraLabel3 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents dtpExpDate As Infragistics.Win.UltraWinEditors.UltraDateTimeEditor
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents bwUpdate As System.ComponentModel.BackgroundWorker
    Friend WithEvents Panel1 As Panel
    Friend WithEvents txtQty As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel4 As Infragistics.Win.Misc.UltraLabel
End Class
