<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmOrderFilter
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
        Dim Appearance20 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance23 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance25 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmOrderFilter))
        Dim Appearance37 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("UltraToolbar1")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("close")
        Dim ButtonTool3 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("AddNewFilter")
        Dim ButtonTool5 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("DeleteName")
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("close")
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool4 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("AddNewFilter")
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool6 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("DeleteName")
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.frmOrderFilter_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        Me.pnlBody = New System.Windows.Forms.Panel()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.pnlContentBar = New System.Windows.Forms.Panel()
        Me.Panel6 = New System.Windows.Forms.Panel()
        Me.btnPreviewData = New Infragistics.Win.Misc.UltraButton()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.rbnOrderDate = New System.Windows.Forms.RadioButton()
        Me.rbnPaymentDate = New System.Windows.Forms.RadioButton()
        Me.PreViewYM = New Clinic13.ucYearMonth()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.btnSaveSetting = New Infragistics.Win.Misc.UltraButton()
        Me.btnCustSelect = New Infragistics.Win.Misc.UltraButton()
        Me.txtFilterName = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me._frmOrderFilter_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me._frmOrderFilter_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmOrderFilter_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmOrderFilter_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.bwDelete = New System.ComponentModel.BackgroundWorker()
        Me.frmOrderFilter_Fill_Panel.ClientArea.SuspendLayout()
        Me.frmOrderFilter_Fill_Panel.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.pnlContentBar.SuspendLayout()
        Me.Panel6.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.txtFilterName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'frmOrderFilter_Fill_Panel
        '
        '
        'frmOrderFilter_Fill_Panel.ClientArea
        '
        Me.frmOrderFilter_Fill_Panel.ClientArea.Controls.Add(Me.pnlBody)
        Me.frmOrderFilter_Fill_Panel.ClientArea.Controls.Add(Me.Panel1)
        Me.frmOrderFilter_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        Me.frmOrderFilter_Fill_Panel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.frmOrderFilter_Fill_Panel.Location = New System.Drawing.Point(0, 28)
        Me.frmOrderFilter_Fill_Panel.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.frmOrderFilter_Fill_Panel.Name = "frmOrderFilter_Fill_Panel"
        Me.frmOrderFilter_Fill_Panel.Size = New System.Drawing.Size(1924, 623)
        Me.frmOrderFilter_Fill_Panel.TabIndex = 0
        '
        'pnlBody
        '
        Me.pnlBody.AutoScroll = True
        Me.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlBody.Location = New System.Drawing.Point(0, 43)
        Me.pnlBody.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.pnlBody.Name = "pnlBody"
        Me.pnlBody.Size = New System.Drawing.Size(1924, 580)
        Me.pnlBody.TabIndex = 1
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.pnlContentBar)
        Me.Panel1.Controls.Add(Me.btnCustSelect)
        Me.Panel1.Controls.Add(Me.txtFilterName)
        Me.Panel1.Controls.Add(Me.UltraLabel1)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1924, 43)
        Me.Panel1.TabIndex = 0
        '
        'pnlContentBar
        '
        Me.pnlContentBar.Controls.Add(Me.Panel6)
        Me.pnlContentBar.Controls.Add(Me.btnSaveSetting)
        Me.pnlContentBar.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlContentBar.Location = New System.Drawing.Point(627, 0)
        Me.pnlContentBar.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.pnlContentBar.Name = "pnlContentBar"
        Me.pnlContentBar.Size = New System.Drawing.Size(1297, 46)
        Me.pnlContentBar.TabIndex = 6
        Me.pnlContentBar.Visible = False
        '
        'Panel6
        '
        Me.Panel6.Controls.Add(Me.btnPreviewData)
        Me.Panel6.Controls.Add(Me.Panel2)
        Me.Panel6.Controls.Add(Me.PreViewYM)
        Me.Panel6.Controls.Add(Me.UltraLabel2)
        Me.Panel6.Dock = System.Windows.Forms.DockStyle.Right
        Me.Panel6.Location = New System.Drawing.Point(151, 0)
        Me.Panel6.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Panel6.Name = "Panel6"
        Me.Panel6.Size = New System.Drawing.Size(885, 46)
        Me.Panel6.TabIndex = 0
        '
        'btnPreviewData
        '
        Appearance20.Image = Global.Clinic13.My.Resources.Resources.search1
        Me.btnPreviewData.Appearance = Appearance20
        Me.btnPreviewData.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnPreviewData.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.btnPreviewData.Location = New System.Drawing.Point(787, 0)
        Me.btnPreviewData.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.btnPreviewData.Name = "btnPreviewData"
        Me.btnPreviewData.Size = New System.Drawing.Size(162, 46)
        Me.btnPreviewData.TabIndex = 3
        Me.btnPreviewData.Text = "預覽資料"
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.rbnOrderDate)
        Me.Panel2.Controls.Add(Me.rbnPaymentDate)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel2.Location = New System.Drawing.Point(526, 0)
        Me.Panel2.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(261, 46)
        Me.Panel2.TabIndex = 6
        '
        'rbnOrderDate
        '
        Me.rbnOrderDate.AutoSize = True
        Me.rbnOrderDate.Dock = System.Windows.Forms.DockStyle.Left
        Me.rbnOrderDate.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.rbnOrderDate.Location = New System.Drawing.Point(86, 0)
        Me.rbnOrderDate.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.rbnOrderDate.Name = "rbnOrderDate"
        Me.rbnOrderDate.Size = New System.Drawing.Size(86, 46)
        Me.rbnOrderDate.TabIndex = 1
        Me.rbnOrderDate.Text = "訂單日期"
        Me.rbnOrderDate.UseVisualStyleBackColor = True
        '
        'rbnPaymentDate
        '
        Me.rbnPaymentDate.AutoSize = True
        Me.rbnPaymentDate.Checked = True
        Me.rbnPaymentDate.Dock = System.Windows.Forms.DockStyle.Left
        Me.rbnPaymentDate.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.rbnPaymentDate.Location = New System.Drawing.Point(0, 0)
        Me.rbnPaymentDate.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.rbnPaymentDate.Name = "rbnPaymentDate"
        Me.rbnPaymentDate.Size = New System.Drawing.Size(86, 46)
        Me.rbnPaymentDate.TabIndex = 0
        Me.rbnPaymentDate.TabStop = True
        Me.rbnPaymentDate.Text = "收款日期"
        Me.rbnPaymentDate.UseVisualStyleBackColor = True
        '
        'PreViewYM
        '
        Me.PreViewYM.AllowNull = False
        Me.PreViewYM.DataValue = New Date(2024, 12, 1, 0, 0, 0, 0)
        Me.PreViewYM.Dock = System.Windows.Forms.DockStyle.Left
        Me.PreViewYM.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!)
        Me.PreViewYM.Location = New System.Drawing.Point(176, 0)
        Me.PreViewYM.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.PreViewYM.Month = 12
        Me.PreViewYM.Name = "PreViewYM"
        Me.PreViewYM.OpenFullPermission = False
        Me.PreViewYM.PermissionType = BeautyDAL.BaseUserControl.enuPermissionType.Limited
        Me.PreViewYM.Size = New System.Drawing.Size(350, 46)
        Me.PreViewYM.SizeInPoints = 0!
        Me.PreViewYM.TabIndex = 2
        Me.PreViewYM.Year = 2024
        '
        'UltraLabel2
        '
        Appearance23.TextHAlignAsString = "Center"
        Appearance23.TextVAlignAsString = "Middle"
        Me.UltraLabel2.Appearance = Appearance23
        Me.UltraLabel2.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel2.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel2.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel2.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.UltraLabel2.Name = "UltraLabel2"
        Me.UltraLabel2.Size = New System.Drawing.Size(176, 46)
        Me.UltraLabel2.TabIndex = 1
        Me.UltraLabel2.Text = "預覽訂單月份:"
        '
        'btnSaveSetting
        '
        Appearance25.Image = CType(resources.GetObject("Appearance25.Image"), Object)
        Me.btnSaveSetting.Appearance = Appearance25
        Me.btnSaveSetting.Dock = System.Windows.Forms.DockStyle.Right
        Me.btnSaveSetting.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.btnSaveSetting.Location = New System.Drawing.Point(1036, 0)
        Me.btnSaveSetting.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.btnSaveSetting.Name = "btnSaveSetting"
        Me.btnSaveSetting.Size = New System.Drawing.Size(261, 46)
        Me.btnSaveSetting.TabIndex = 4
        Me.btnSaveSetting.Text = "儲存篩選條件設定"
        '
        'btnCustSelect
        '
        Appearance37.Image = CType(resources.GetObject("Appearance37.Image"), Object)
        Appearance37.ImageHAlign = Infragistics.Win.HAlign.Center
        Me.btnCustSelect.Appearance = Appearance37
        Me.btnCustSelect.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnCustSelect.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.btnCustSelect.Location = New System.Drawing.Point(585, 0)
        Me.btnCustSelect.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.btnCustSelect.Name = "btnCustSelect"
        Me.btnCustSelect.Size = New System.Drawing.Size(42, 43)
        Me.btnCustSelect.TabIndex = 5
        '
        'txtFilterName
        '
        Me.txtFilterName.AutoSize = False
        Me.txtFilterName.Dock = System.Windows.Forms.DockStyle.Left
        Me.txtFilterName.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.txtFilterName.Location = New System.Drawing.Point(165, 0)
        Me.txtFilterName.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.txtFilterName.MaxLength = 40
        Me.txtFilterName.Name = "txtFilterName"
        Me.txtFilterName.ReadOnly = True
        Me.txtFilterName.Size = New System.Drawing.Size(420, 43)
        Me.txtFilterName.TabIndex = 3
        Me.txtFilterName.TabStop = False
        '
        'UltraLabel1
        '
        Appearance14.TextHAlignAsString = "Center"
        Appearance14.TextVAlignAsString = "Middle"
        Me.UltraLabel1.Appearance = Appearance14
        Me.UltraLabel1.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel1.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel1.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.UltraLabel1.Name = "UltraLabel1"
        Me.UltraLabel1.Size = New System.Drawing.Size(165, 43)
        Me.UltraLabel1.TabIndex = 0
        Me.UltraLabel1.Text = "篩選條件名稱"
        '
        '_frmOrderFilter_Toolbars_Dock_Area_Left
        '
        Me._frmOrderFilter_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmOrderFilter_Toolbars_Dock_Area_Left.BackColor = System.Drawing.SystemColors.Control
        Me._frmOrderFilter_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._frmOrderFilter_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmOrderFilter_Toolbars_Dock_Area_Left.Location = New System.Drawing.Point(0, 28)
        Me._frmOrderFilter_Toolbars_Dock_Area_Left.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me._frmOrderFilter_Toolbars_Dock_Area_Left.Name = "_frmOrderFilter_Toolbars_Dock_Area_Left"
        Me._frmOrderFilter_Toolbars_Dock_Area_Left.Size = New System.Drawing.Size(0, 623)
        Me._frmOrderFilter_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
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
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1, ButtonTool3, ButtonTool5})
        UltraToolbar1.Text = "UltraToolbar1"
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
        Appearance11.Image = Global.Clinic13.My.Resources.Resources.ExitForm
        ButtonTool2.SharedPropsInternal.AppearancesSmall.Appearance = Appearance11
        ButtonTool2.SharedPropsInternal.Caption = "關閉"
        ButtonTool2.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        Appearance13.Image = Global.Clinic13.My.Resources.Resources.add
        ButtonTool4.SharedPropsInternal.AppearancesSmall.Appearance = Appearance13
        ButtonTool4.SharedPropsInternal.Caption = "新增篩選條件"
        ButtonTool4.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        Appearance15.Image = CType(resources.GetObject("Appearance15.Image"), Object)
        ButtonTool6.SharedPropsInternal.AppearancesSmall.Appearance = Appearance15
        ButtonTool6.SharedPropsInternal.Caption = "刪除篩選條件"
        ButtonTool6.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool2, ButtonTool4, ButtonTool6})
        '
        '_frmOrderFilter_Toolbars_Dock_Area_Right
        '
        Me._frmOrderFilter_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmOrderFilter_Toolbars_Dock_Area_Right.BackColor = System.Drawing.SystemColors.Control
        Me._frmOrderFilter_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._frmOrderFilter_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmOrderFilter_Toolbars_Dock_Area_Right.Location = New System.Drawing.Point(1924, 28)
        Me._frmOrderFilter_Toolbars_Dock_Area_Right.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me._frmOrderFilter_Toolbars_Dock_Area_Right.Name = "_frmOrderFilter_Toolbars_Dock_Area_Right"
        Me._frmOrderFilter_Toolbars_Dock_Area_Right.Size = New System.Drawing.Size(0, 623)
        Me._frmOrderFilter_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmOrderFilter_Toolbars_Dock_Area_Top
        '
        Me._frmOrderFilter_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmOrderFilter_Toolbars_Dock_Area_Top.BackColor = System.Drawing.SystemColors.Control
        Me._frmOrderFilter_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._frmOrderFilter_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmOrderFilter_Toolbars_Dock_Area_Top.Location = New System.Drawing.Point(0, 0)
        Me._frmOrderFilter_Toolbars_Dock_Area_Top.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me._frmOrderFilter_Toolbars_Dock_Area_Top.Name = "_frmOrderFilter_Toolbars_Dock_Area_Top"
        Me._frmOrderFilter_Toolbars_Dock_Area_Top.Size = New System.Drawing.Size(1924, 28)
        Me._frmOrderFilter_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmOrderFilter_Toolbars_Dock_Area_Bottom
        '
        Me._frmOrderFilter_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmOrderFilter_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.SystemColors.Control
        Me._frmOrderFilter_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._frmOrderFilter_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmOrderFilter_Toolbars_Dock_Area_Bottom.Location = New System.Drawing.Point(0, 651)
        Me._frmOrderFilter_Toolbars_Dock_Area_Bottom.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me._frmOrderFilter_Toolbars_Dock_Area_Bottom.Name = "_frmOrderFilter_Toolbars_Dock_Area_Bottom"
        Me._frmOrderFilter_Toolbars_Dock_Area_Bottom.Size = New System.Drawing.Size(1924, 0)
        Me._frmOrderFilter_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'bwDelete
        '
        '
        'frmOrderFilter
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1924, 651)
        Me.Controls.Add(Me.frmOrderFilter_Fill_Panel)
        Me.Controls.Add(Me._frmOrderFilter_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._frmOrderFilter_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._frmOrderFilter_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me._frmOrderFilter_Toolbars_Dock_Area_Top)
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Name = "frmOrderFilter"
        Me.Text = "帳務篩選條件設定"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.frmOrderFilter_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.frmOrderFilter_Fill_Panel.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.pnlContentBar.ResumeLayout(False)
        Me.Panel6.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        CType(Me.txtFilterName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents frmOrderFilter_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents _frmOrderFilter_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmOrderFilter_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmOrderFilter_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmOrderFilter_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtFilterName As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents btnCustSelect As Infragistics.Win.Misc.UltraButton
    Friend WithEvents bwDelete As System.ComponentModel.BackgroundWorker
    Friend WithEvents pnlBody As System.Windows.Forms.Panel
    Friend WithEvents pnlContentBar As System.Windows.Forms.Panel
    Friend WithEvents Panel6 As System.Windows.Forms.Panel
    Friend WithEvents btnPreviewData As Infragistics.Win.Misc.UltraButton
    Friend WithEvents PreViewYM As Clinic13.ucYearMonth
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents btnSaveSetting As Infragistics.Win.Misc.UltraButton
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents rbnOrderDate As System.Windows.Forms.RadioButton
    Friend WithEvents rbnPaymentDate As System.Windows.Forms.RadioButton
End Class
