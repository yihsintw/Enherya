<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frm外部人員轉介比率設定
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
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("取消")
        Dim ButtonTool5 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("新增")
        Dim ButtonTool3 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("取消")
        Dim Appearance19 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool4 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("儲存")
        Dim Appearance18 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm外部人員轉介比率設定))
        Dim ButtonTool6 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("新增")
        Dim Appearance28 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me.frm手術調整比率設定_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtReferralRate = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.txtReferralUserName = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel10 = New Infragistics.Win.Misc.UltraLabel()
        Me._frm手術調整比率設定_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frm手術調整比率設定_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frm手術調整比率設定_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frm手術調整比率設定_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.bwVerLoad = New System.ComponentModel.BackgroundWorker()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.frm手術調整比率設定_Fill_Panel.ClientArea.SuspendLayout()
        Me.frm手術調整比率設定_Fill_Panel.SuspendLayout()
        Me.Panel1.SuspendLayout()
        CType(Me.txtReferralRate, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel4.SuspendLayout()
        CType(Me.txtReferralUserName, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'UltraToolbarsManager1
        '
        Appearance11.FontData.SizeInPoints = 11.0!
        Me.UltraToolbarsManager1.Appearance = Appearance11
        Me.UltraToolbarsManager1.DesignerFlags = 1
        Me.UltraToolbarsManager1.DockWithinContainer = Me
        Me.UltraToolbarsManager1.DockWithinContainerBaseType = GetType(System.Windows.Forms.Form)
        Me.UltraToolbarsManager1.ShowFullMenusDelay = 500
        UltraToolbar1.DockedColumn = 0
        UltraToolbar1.DockedRow = 0
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1, ButtonTool5})
        UltraToolbar1.Text = "UltraToolbar1"
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
        Appearance19.Image = Global.Clinic13.My.Resources.Resources.ExitForm
        ButtonTool3.SharedPropsInternal.AppearancesSmall.Appearance = Appearance19
        ButtonTool3.SharedPropsInternal.Caption = "取消"
        ButtonTool3.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        Appearance18.Image = CType(resources.GetObject("Appearance18.Image"), Object)
        ButtonTool4.SharedPropsInternal.AppearancesSmall.Appearance = Appearance18
        ButtonTool4.SharedPropsInternal.Caption = "儲存"
        ButtonTool4.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        Appearance28.Image = Global.Clinic13.My.Resources.Resources.add
        ButtonTool6.SharedPropsInternal.AppearancesSmall.Appearance = Appearance28
        ButtonTool6.SharedPropsInternal.Caption = "新增"
        ButtonTool6.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool3, ButtonTool4, ButtonTool6})
        '
        'frm手術調整比率設定_Fill_Panel
        '
        '
        'frm手術調整比率設定_Fill_Panel.ClientArea
        '
        Me.frm手術調整比率設定_Fill_Panel.ClientArea.Controls.Add(Me.Panel1)
        Me.frm手術調整比率設定_Fill_Panel.ClientArea.Controls.Add(Me.Panel5)
        Me.frm手術調整比率設定_Fill_Panel.ClientArea.Controls.Add(Me.Panel4)
        Me.frm手術調整比率設定_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        Me.frm手術調整比率設定_Fill_Panel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.frm手術調整比率設定_Fill_Panel.Location = New System.Drawing.Point(0, 29)
        Me.frm手術調整比率設定_Fill_Panel.Name = "frm手術調整比率設定_Fill_Panel"
        Me.frm手術調整比率設定_Fill_Panel.Size = New System.Drawing.Size(238, 80)
        Me.frm手術調整比率設定_Fill_Panel.TabIndex = 0
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.UltraLabel3)
        Me.Panel1.Controls.Add(Me.txtReferralRate)
        Me.Panel1.Controls.Add(Me.UltraLabel1)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 41)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(238, 29)
        Me.Panel1.TabIndex = 1
        '
        'UltraLabel3
        '
        Appearance16.TextHAlignAsString = "Center"
        Appearance16.TextVAlignAsString = "Middle"
        Me.UltraLabel3.Appearance = Appearance16
        Me.UltraLabel3.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel3.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel3.Location = New System.Drawing.Point(147, 0)
        Me.UltraLabel3.Name = "UltraLabel3"
        Me.UltraLabel3.Size = New System.Drawing.Size(35, 29)
        Me.UltraLabel3.TabIndex = 1
        Me.UltraLabel3.Text = "%"
        '
        'txtReferralRate
        '
        Appearance15.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
        Appearance15.FontData.SizeInPoints = 11.0!
        Appearance15.TextHAlignAsString = "Right"
        Me.txtReferralRate.Appearance = Appearance15
        Me.txtReferralRate.AutoSize = False
        Me.txtReferralRate.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
        Me.txtReferralRate.Dock = System.Windows.Forms.DockStyle.Left
        Me.txtReferralRate.Location = New System.Drawing.Point(97, 0)
        Me.txtReferralRate.Name = "txtReferralRate"
        Me.txtReferralRate.Size = New System.Drawing.Size(50, 29)
        Me.txtReferralRate.TabIndex = 2
        Me.txtReferralRate.Text = "10"
        '
        'UltraLabel1
        '
        Appearance17.TextHAlignAsString = "Center"
        Appearance17.TextVAlignAsString = "Middle"
        Me.UltraLabel1.Appearance = Appearance17
        Me.UltraLabel1.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel1.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel1.Name = "UltraLabel1"
        Me.UltraLabel1.Size = New System.Drawing.Size(97, 29)
        Me.UltraLabel1.TabIndex = 2
        Me.UltraLabel1.Text = "轉介 %"
        '
        'Panel5
        '
        Me.Panel5.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel5.Location = New System.Drawing.Point(0, 29)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Size = New System.Drawing.Size(238, 12)
        Me.Panel5.TabIndex = 2
        '
        'Panel4
        '
        Me.Panel4.Controls.Add(Me.txtReferralUserName)
        Me.Panel4.Controls.Add(Me.UltraLabel10)
        Me.Panel4.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel4.Location = New System.Drawing.Point(0, 0)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(238, 29)
        Me.Panel4.TabIndex = 0
        Me.Panel4.TabStop = True
        '
        'txtReferralUserName
        '
        Appearance5.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
        Appearance5.FontData.SizeInPoints = 11.0!
        Me.txtReferralUserName.Appearance = Appearance5
        Me.txtReferralUserName.AutoSize = False
        Me.txtReferralUserName.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
        Me.txtReferralUserName.Dock = System.Windows.Forms.DockStyle.Left
        Me.txtReferralUserName.Location = New System.Drawing.Point(97, 0)
        Me.txtReferralUserName.MaxLength = 0
        Me.txtReferralUserName.Name = "txtReferralUserName"
        Me.txtReferralUserName.Size = New System.Drawing.Size(128, 29)
        Me.txtReferralUserName.TabIndex = 0
        '
        'UltraLabel10
        '
        Appearance12.TextHAlignAsString = "Center"
        Appearance12.TextVAlignAsString = "Middle"
        Me.UltraLabel10.Appearance = Appearance12
        Me.UltraLabel10.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel10.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel10.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel10.Name = "UltraLabel10"
        Me.UltraLabel10.Size = New System.Drawing.Size(97, 29)
        Me.UltraLabel10.TabIndex = 1
        Me.UltraLabel10.Text = "轉介者姓名"
        '
        '_frm手術調整比率設定_Toolbars_Dock_Area_Left
        '
        Me._frm手術調整比率設定_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm手術調整比率設定_Toolbars_Dock_Area_Left.BackColor = System.Drawing.SystemColors.Control
        Me._frm手術調整比率設定_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._frm手術調整比率設定_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frm手術調整比率設定_Toolbars_Dock_Area_Left.Location = New System.Drawing.Point(0, 29)
        Me._frm手術調整比率設定_Toolbars_Dock_Area_Left.Name = "_frm手術調整比率設定_Toolbars_Dock_Area_Left"
        Me._frm手術調整比率設定_Toolbars_Dock_Area_Left.Size = New System.Drawing.Size(0, 80)
        Me._frm手術調整比率設定_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frm手術調整比率設定_Toolbars_Dock_Area_Right
        '
        Me._frm手術調整比率設定_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm手術調整比率設定_Toolbars_Dock_Area_Right.BackColor = System.Drawing.SystemColors.Control
        Me._frm手術調整比率設定_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._frm手術調整比率設定_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frm手術調整比率設定_Toolbars_Dock_Area_Right.Location = New System.Drawing.Point(238, 29)
        Me._frm手術調整比率設定_Toolbars_Dock_Area_Right.Name = "_frm手術調整比率設定_Toolbars_Dock_Area_Right"
        Me._frm手術調整比率設定_Toolbars_Dock_Area_Right.Size = New System.Drawing.Size(0, 80)
        Me._frm手術調整比率設定_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frm手術調整比率設定_Toolbars_Dock_Area_Top
        '
        Me._frm手術調整比率設定_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm手術調整比率設定_Toolbars_Dock_Area_Top.BackColor = System.Drawing.SystemColors.Control
        Me._frm手術調整比率設定_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._frm手術調整比率設定_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frm手術調整比率設定_Toolbars_Dock_Area_Top.Location = New System.Drawing.Point(0, 0)
        Me._frm手術調整比率設定_Toolbars_Dock_Area_Top.Name = "_frm手術調整比率設定_Toolbars_Dock_Area_Top"
        Me._frm手術調整比率設定_Toolbars_Dock_Area_Top.Size = New System.Drawing.Size(238, 29)
        Me._frm手術調整比率設定_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frm手術調整比率設定_Toolbars_Dock_Area_Bottom
        '
        Me._frm手術調整比率設定_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm手術調整比率設定_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.SystemColors.Control
        Me._frm手術調整比率設定_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._frm手術調整比率設定_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frm手術調整比率設定_Toolbars_Dock_Area_Bottom.Location = New System.Drawing.Point(0, 109)
        Me._frm手術調整比率設定_Toolbars_Dock_Area_Bottom.Name = "_frm手術調整比率設定_Toolbars_Dock_Area_Bottom"
        Me._frm手術調整比率設定_Toolbars_Dock_Area_Bottom.Size = New System.Drawing.Size(238, 0)
        Me._frm手術調整比率設定_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'bwVerLoad
        '
        '
        'frm外部人員轉介比率設定
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(238, 109)
        Me.Controls.Add(Me.frm手術調整比率設定_Fill_Panel)
        Me.Controls.Add(Me._frm手術調整比率設定_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._frm手術調整比率設定_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._frm手術調整比率設定_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me._frm手術調整比率設定_Toolbars_Dock_Area_Top)
        Me.KeyPreview = True
        Me.Name = "frm外部人員轉介比率設定"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "外部人員轉介比率-新增"
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.frm手術調整比率設定_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.frm手術調整比率設定_Fill_Panel.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        CType(Me.txtReferralRate, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel4.ResumeLayout(False)
        CType(Me.txtReferralUserName, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents frm手術調整比率設定_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents _frm手術調整比率設定_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frm手術調整比率設定_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frm手術調整比率設定_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frm手術調整比率設定_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents Panel1 As Panel
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel3 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtReferralRate As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents Panel4 As Panel
    Friend WithEvents UltraLabel10 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents bwVerLoad As System.ComponentModel.BackgroundWorker
    Friend WithEvents Panel5 As Panel
    Friend WithEvents txtReferralUserName As Infragistics.Win.UltraWinEditors.UltraTextEditor
End Class
