<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmAppointmentEditor
    Inherits BaseForm ' System.Windows.Forms.Form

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
        Dim ScrollBarLook2 As Infragistics.Win.UltraWinScrollBar.ScrollBarLook = New Infragistics.Win.UltraWinScrollBar.ScrollBarLook
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim ScrollBarLook1 As Infragistics.Win.UltraWinScrollBar.ScrollBarLook = New Infragistics.Win.UltraWinScrollBar.ScrollBarLook
        Dim Appearance19 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance20 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance21 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance22 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance23 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance24 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance18 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("MainTool")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuSave")
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuDelete")
        Dim ButtonTool3 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuClose")
        Dim ButtonTool4 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuSave")
        Dim Appearance25 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance26 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmAppointmentEditor))
        Dim Appearance38 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim ButtonTool5 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuDelete")
        Dim Appearance39 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance40 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance41 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim ButtonTool6 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuClose")
        Dim Appearance42 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance43 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance44 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Me.FrmAppointmentEditor_Fill_Panel = New Infragistics.Win.Misc.UltraPanel
        Me.txtDescription = New Infragistics.Win.UltraWinEditors.UltraTextEditor
        Me.UltraLabel7 = New Infragistics.Win.Misc.UltraLabel
        Me.UltraSplitter1 = New Infragistics.Win.Misc.UltraSplitter
        Me.UltraPanel3 = New Infragistics.Win.Misc.UltraPanel
        Me.cbxEndTime = New Infragistics.Win.UltraWinEditors.UltraComboEditor
        Me.UltraLabel5 = New Infragistics.Win.Misc.UltraLabel
        Me.cbxStartTime = New Infragistics.Win.UltraWinEditors.UltraComboEditor
        Me.UltraLabel4 = New Infragistics.Win.Misc.UltraLabel
        Me.dtpDate = New Infragistics.Win.UltraWinEditors.UltraDateTimeEditor
        Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel
        Me.UltraPanel1 = New Infragistics.Win.Misc.UltraPanel
        Me.lblCustName = New Infragistics.Win.Misc.UltraLabel
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel
        Me.UltraPanel2 = New Infragistics.Win.Misc.UltraPanel
        Me.cbxDoctors = New Infragistics.Win.UltraWinEditors.UltraComboEditor
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel
        Me.UltraPanel4 = New Infragistics.Win.Misc.UltraPanel
        Me.txtRegID = New Infragistics.Win.UltraWinEditors.UltraTextEditor
        Me.UltraLabel6 = New Infragistics.Win.Misc.UltraLabel
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
        Me.FrmAppointmentEditor_Fill_Panel.ClientArea.SuspendLayout()
        Me.FrmAppointmentEditor_Fill_Panel.SuspendLayout()
        CType(Me.txtDescription, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.UltraPanel3.ClientArea.SuspendLayout()
        Me.UltraPanel3.SuspendLayout()
        CType(Me.cbxEndTime, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cbxStartTime, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtpDate, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.UltraPanel1.ClientArea.SuspendLayout()
        Me.UltraPanel1.SuspendLayout()
        Me.UltraPanel2.SuspendLayout()
        CType(Me.cbxDoctors, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.UltraPanel4.ClientArea.SuspendLayout()
        Me.UltraPanel4.SuspendLayout()
        CType(Me.txtRegID, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'FrmAppointmentEditor_Fill_Panel
        '
        '
        'FrmAppointmentEditor_Fill_Panel.ClientArea
        '
        Me.FrmAppointmentEditor_Fill_Panel.ClientArea.Controls.Add(Me.txtDescription)
        Me.FrmAppointmentEditor_Fill_Panel.ClientArea.Controls.Add(Me.UltraLabel7)
        Me.FrmAppointmentEditor_Fill_Panel.ClientArea.Controls.Add(Me.UltraSplitter1)
        Me.FrmAppointmentEditor_Fill_Panel.ClientArea.Controls.Add(Me.UltraPanel3)
        Me.FrmAppointmentEditor_Fill_Panel.ClientArea.Controls.Add(Me.UltraPanel1)
        Me.FrmAppointmentEditor_Fill_Panel.ClientArea.Controls.Add(Me.UltraPanel4)
        Me.FrmAppointmentEditor_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        Me.FrmAppointmentEditor_Fill_Panel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.FrmAppointmentEditor_Fill_Panel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FrmAppointmentEditor_Fill_Panel.Location = New System.Drawing.Point(0, 53)
        Me.FrmAppointmentEditor_Fill_Panel.Name = "FrmAppointmentEditor_Fill_Panel"
        ScrollBarLook2.ViewStyle = Infragistics.Win.UltraWinScrollBar.ScrollBarViewStyle.Office2007
        Me.FrmAppointmentEditor_Fill_Panel.ScrollBarLook = ScrollBarLook2
        Me.FrmAppointmentEditor_Fill_Panel.Size = New System.Drawing.Size(641, 330)
        Me.FrmAppointmentEditor_Fill_Panel.TabIndex = 0
        '
        'txtDescription
        '
        Me.txtDescription.AcceptsReturn = True
        Me.txtDescription.AutoSize = False
        Me.txtDescription.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtDescription.Location = New System.Drawing.Point(0, 110)
        Me.txtDescription.Multiline = True
        Me.txtDescription.Name = "txtDescription"
        Me.txtDescription.Scrollbars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtDescription.Size = New System.Drawing.Size(641, 220)
        Me.txtDescription.TabIndex = 4
        '
        'UltraLabel7
        '
        Appearance17.TextHAlignAsString = "Left"
        Appearance17.TextVAlignAsString = "Middle"
        Me.UltraLabel7.Appearance = Appearance17
        Me.UltraLabel7.Dock = System.Windows.Forms.DockStyle.Top
        Me.UltraLabel7.Location = New System.Drawing.Point(0, 84)
        Me.UltraLabel7.Name = "UltraLabel7"
        Me.UltraLabel7.Size = New System.Drawing.Size(641, 26)
        Me.UltraLabel7.TabIndex = 5
        Me.UltraLabel7.Text = "說明"
        '
        'UltraSplitter1
        '
        Me.UltraSplitter1.BackColor = System.Drawing.SystemColors.Control
        Me.UltraSplitter1.Dock = System.Windows.Forms.DockStyle.Top
        Me.UltraSplitter1.Location = New System.Drawing.Point(0, 78)
        Me.UltraSplitter1.Name = "UltraSplitter1"
        Me.UltraSplitter1.RestoreExtent = 27
        Me.UltraSplitter1.Size = New System.Drawing.Size(641, 6)
        Me.UltraSplitter1.TabIndex = 3
        '
        'UltraPanel3
        '
        '
        'UltraPanel3.ClientArea
        '
        Me.UltraPanel3.ClientArea.Controls.Add(Me.cbxEndTime)
        Me.UltraPanel3.ClientArea.Controls.Add(Me.UltraLabel5)
        Me.UltraPanel3.ClientArea.Controls.Add(Me.cbxStartTime)
        Me.UltraPanel3.ClientArea.Controls.Add(Me.UltraLabel4)
        Me.UltraPanel3.ClientArea.Controls.Add(Me.dtpDate)
        Me.UltraPanel3.ClientArea.Controls.Add(Me.UltraLabel3)
        Me.UltraPanel3.Dock = System.Windows.Forms.DockStyle.Top
        Me.UltraPanel3.Location = New System.Drawing.Point(0, 51)
        Me.UltraPanel3.Name = "UltraPanel3"
        ScrollBarLook1.ViewStyle = Infragistics.Win.UltraWinScrollBar.ScrollBarViewStyle.Office2007
        Me.UltraPanel3.ScrollBarLook = ScrollBarLook1
        Me.UltraPanel3.Size = New System.Drawing.Size(641, 27)
        Me.UltraPanel3.TabIndex = 1
        '
        'cbxEndTime
        '
        Me.cbxEndTime.Dock = System.Windows.Forms.DockStyle.Left
        Me.cbxEndTime.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cbxEndTime.Location = New System.Drawing.Point(470, 0)
        Me.cbxEndTime.Name = "cbxEndTime"
        Me.cbxEndTime.Size = New System.Drawing.Size(105, 24)
        Me.cbxEndTime.TabIndex = 8
        '
        'UltraLabel5
        '
        Appearance19.TextHAlignAsString = "Right"
        Appearance19.TextVAlignAsString = "Middle"
        Me.UltraLabel5.Appearance = Appearance19
        Me.UltraLabel5.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel5.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UltraLabel5.Location = New System.Drawing.Point(397, 0)
        Me.UltraLabel5.Name = "UltraLabel5"
        Me.UltraLabel5.Size = New System.Drawing.Size(73, 27)
        Me.UltraLabel5.TabIndex = 6
        Me.UltraLabel5.Text = "結束時間"
        '
        'cbxStartTime
        '
        Me.cbxStartTime.Dock = System.Windows.Forms.DockStyle.Left
        Me.cbxStartTime.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cbxStartTime.Location = New System.Drawing.Point(292, 0)
        Me.cbxStartTime.Name = "cbxStartTime"
        Me.cbxStartTime.Size = New System.Drawing.Size(105, 24)
        Me.cbxStartTime.TabIndex = 7
        '
        'UltraLabel4
        '
        Appearance20.TextHAlignAsString = "Right"
        Appearance20.TextVAlignAsString = "Middle"
        Me.UltraLabel4.Appearance = Appearance20
        Me.UltraLabel4.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UltraLabel4.Location = New System.Drawing.Point(192, 0)
        Me.UltraLabel4.Name = "UltraLabel4"
        Me.UltraLabel4.Size = New System.Drawing.Size(100, 27)
        Me.UltraLabel4.TabIndex = 4
        Me.UltraLabel4.Text = "開始時間"
        '
        'dtpDate
        '
        Me.dtpDate.AutoSize = False
        Me.dtpDate.DateTime = New Date(2010, 11, 6, 0, 0, 0, 0)
        Me.dtpDate.DisplayStyle = Infragistics.Win.EmbeddableElementDisplayStyle.Office2007
        Me.dtpDate.Dock = System.Windows.Forms.DockStyle.Left
        Me.dtpDate.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpDate.FormatProvider = New System.Globalization.CultureInfo("zh-TW")
        Me.dtpDate.FormatString = ""
        Me.dtpDate.Location = New System.Drawing.Point(55, 0)
        Me.dtpDate.Name = "dtpDate"
        Me.dtpDate.Size = New System.Drawing.Size(137, 27)
        Me.dtpDate.TabIndex = 3
        Me.dtpDate.Value = New Date(2010, 11, 6, 0, 0, 0, 0)
        '
        'UltraLabel3
        '
        Appearance21.TextHAlignAsString = "Center"
        Appearance21.TextVAlignAsString = "Middle"
        Me.UltraLabel3.Appearance = Appearance21
        Me.UltraLabel3.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UltraLabel3.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel3.Name = "UltraLabel3"
        Me.UltraLabel3.Size = New System.Drawing.Size(55, 27)
        Me.UltraLabel3.TabIndex = 1
        Me.UltraLabel3.Text = "日期"
        '
        'UltraPanel1
        '
        '
        'UltraPanel1.ClientArea
        '
        Me.UltraPanel1.ClientArea.Controls.Add(Me.lblCustName)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.UltraLabel2)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.UltraPanel2)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.cbxDoctors)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.UltraLabel1)
        Me.UltraPanel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.UltraPanel1.Location = New System.Drawing.Point(0, 27)
        Me.UltraPanel1.Name = "UltraPanel1"
        Me.UltraPanel1.Size = New System.Drawing.Size(641, 24)
        Me.UltraPanel1.TabIndex = 0
        '
        'lblCustName
        '
        Appearance22.TextVAlignAsString = "Middle"
        Me.lblCustName.Appearance = Appearance22
        Me.lblCustName.Dock = System.Windows.Forms.DockStyle.Left
        Me.lblCustName.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCustName.Location = New System.Drawing.Point(253, 0)
        Me.lblCustName.Name = "lblCustName"
        Me.lblCustName.Size = New System.Drawing.Size(100, 24)
        Me.lblCustName.TabIndex = 5
        '
        'UltraLabel2
        '
        Appearance23.TextHAlignAsString = "Center"
        Appearance23.TextVAlignAsString = "Middle"
        Me.UltraLabel2.Appearance = Appearance23
        Me.UltraLabel2.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UltraLabel2.Location = New System.Drawing.Point(198, 0)
        Me.UltraLabel2.Name = "UltraLabel2"
        Me.UltraLabel2.Size = New System.Drawing.Size(55, 24)
        Me.UltraLabel2.TabIndex = 3
        Me.UltraLabel2.Text = "客戶"
        '
        'UltraPanel2
        '
        Me.UltraPanel2.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraPanel2.Location = New System.Drawing.Point(141, 0)
        Me.UltraPanel2.Name = "UltraPanel2"
        Me.UltraPanel2.Size = New System.Drawing.Size(57, 24)
        Me.UltraPanel2.TabIndex = 2
        '
        'cbxDoctors
        '
        Me.cbxDoctors.AutoSize = False
        Me.cbxDoctors.DisplayStyle = Infragistics.Win.EmbeddableElementDisplayStyle.Office2007
        Me.cbxDoctors.Dock = System.Windows.Forms.DockStyle.Left
        Me.cbxDoctors.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cbxDoctors.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cbxDoctors.Location = New System.Drawing.Point(55, 0)
        Me.cbxDoctors.Name = "cbxDoctors"
        Me.cbxDoctors.Size = New System.Drawing.Size(86, 24)
        Me.cbxDoctors.TabIndex = 1
        '
        'UltraLabel1
        '
        Appearance24.TextHAlignAsString = "Center"
        Appearance24.TextVAlignAsString = "Middle"
        Me.UltraLabel1.Appearance = Appearance24
        Me.UltraLabel1.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UltraLabel1.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel1.Name = "UltraLabel1"
        Me.UltraLabel1.Size = New System.Drawing.Size(55, 24)
        Me.UltraLabel1.TabIndex = 0
        Me.UltraLabel1.Text = "醫生"
        '
        'UltraPanel4
        '
        '
        'UltraPanel4.ClientArea
        '
        Me.UltraPanel4.ClientArea.Controls.Add(Me.txtRegID)
        Me.UltraPanel4.ClientArea.Controls.Add(Me.UltraLabel6)
        Me.UltraPanel4.Dock = System.Windows.Forms.DockStyle.Top
        Me.UltraPanel4.Location = New System.Drawing.Point(0, 0)
        Me.UltraPanel4.Name = "UltraPanel4"
        Me.UltraPanel4.Size = New System.Drawing.Size(641, 27)
        Me.UltraPanel4.TabIndex = 2
        '
        'txtRegID
        '
        Me.txtRegID.Dock = System.Windows.Forms.DockStyle.Left
        Me.txtRegID.Location = New System.Drawing.Point(77, 0)
        Me.txtRegID.Name = "txtRegID"
        Me.txtRegID.ReadOnly = True
        Me.txtRegID.Size = New System.Drawing.Size(53, 24)
        Me.txtRegID.TabIndex = 3
        '
        'UltraLabel6
        '
        Appearance18.TextHAlignAsString = "Center"
        Appearance18.TextVAlignAsString = "Middle"
        Me.UltraLabel6.Appearance = Appearance18
        Me.UltraLabel6.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel6.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UltraLabel6.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel6.Name = "UltraLabel6"
        Me.UltraLabel6.Size = New System.Drawing.Size(77, 27)
        Me.UltraLabel6.TabIndex = 2
        Me.UltraLabel6.Text = "掛號編號"
        '
        '_FrmAppointmentEditor_Toolbars_Dock_Area_Left
        '
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Left.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Left.Location = New System.Drawing.Point(0, 53)
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Left.Name = "_FrmAppointmentEditor_Toolbars_Dock_Area_Left"
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Left.Size = New System.Drawing.Size(0, 330)
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'UltraToolbarsManager1
        '
        Me.UltraToolbarsManager1.DesignerFlags = 1
        Me.UltraToolbarsManager1.DockWithinContainer = Me
        Me.UltraToolbarsManager1.DockWithinContainerBaseType = GetType(System.Windows.Forms.Form)
        Me.UltraToolbarsManager1.MenuAnimationStyle = Infragistics.Win.UltraWinToolbars.MenuAnimationStyle.Random
        Me.UltraToolbarsManager1.ShowFullMenusDelay = 500
        Me.UltraToolbarsManager1.Style = Infragistics.Win.UltraWinToolbars.ToolbarStyle.Office2007
        UltraToolbar1.DockedColumn = 0
        UltraToolbar1.DockedRow = 0
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1, ButtonTool2, ButtonTool3})
        UltraToolbar1.Text = "MainTool"
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
        Appearance25.FontData.SizeInPoints = 12.0!
        ButtonTool4.SharedPropsInternal.AppearancesLarge.AppearanceOnToolbar = Appearance25
        Appearance26.FontData.SizeInPoints = 10.0!
        Appearance26.Image = CType(resources.GetObject("Appearance26.Image"), Object)
        ButtonTool4.SharedPropsInternal.AppearancesSmall.Appearance = Appearance26
        Appearance38.FontData.SizeInPoints = 10.0!
        ButtonTool4.SharedPropsInternal.AppearancesSmall.AppearanceOnToolbar = Appearance38
        ButtonTool4.SharedPropsInternal.Caption = "儲存並關閉"
        ButtonTool4.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        Appearance39.FontData.SizeInPoints = 12.0!
        ButtonTool5.SharedPropsInternal.AppearancesLarge.AppearanceOnToolbar = Appearance39
        Appearance40.FontData.SizeInPoints = 10.0!
        Appearance40.Image = CType(resources.GetObject("Appearance40.Image"), Object)
        ButtonTool5.SharedPropsInternal.AppearancesSmall.Appearance = Appearance40
        Appearance41.FontData.SizeInPoints = 10.0!
        ButtonTool5.SharedPropsInternal.AppearancesSmall.AppearanceOnToolbar = Appearance41
        ButtonTool5.SharedPropsInternal.Caption = "刪除"
        ButtonTool5.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        Appearance42.FontData.SizeInPoints = 12.0!
        ButtonTool6.SharedPropsInternal.AppearancesLarge.AppearanceOnToolbar = Appearance42
        Appearance43.FontData.SizeInPoints = 10.0!
        Appearance43.Image = Global.Clinic.My.Resources.Resources.PurpleSquare
        ButtonTool6.SharedPropsInternal.AppearancesSmall.Appearance = Appearance43
        Appearance44.FontData.SizeInPoints = 10.0!
        ButtonTool6.SharedPropsInternal.AppearancesSmall.AppearanceOnToolbar = Appearance44
        ButtonTool6.SharedPropsInternal.Caption = "關閉"
        ButtonTool6.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool4, ButtonTool5, ButtonTool6})
        '
        '_FrmAppointmentEditor_Toolbars_Dock_Area_Right
        '
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Right.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Right.Location = New System.Drawing.Point(641, 53)
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Right.Name = "_FrmAppointmentEditor_Toolbars_Dock_Area_Right"
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Right.Size = New System.Drawing.Size(0, 330)
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_FrmAppointmentEditor_Toolbars_Dock_Area_Top
        '
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Top.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Top.Location = New System.Drawing.Point(0, 0)
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Top.Name = "_FrmAppointmentEditor_Toolbars_Dock_Area_Top"
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Top.Size = New System.Drawing.Size(641, 53)
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_FrmAppointmentEditor_Toolbars_Dock_Area_Bottom
        '
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Bottom.Location = New System.Drawing.Point(0, 383)
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Bottom.Name = "_FrmAppointmentEditor_Toolbars_Dock_Area_Bottom"
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Bottom.Size = New System.Drawing.Size(641, 0)
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'FrmAppointmentEditor
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(641, 383)
        Me.Controls.Add(Me.FrmAppointmentEditor_Fill_Panel)
        Me.Controls.Add(Me._FrmAppointmentEditor_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._FrmAppointmentEditor_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._FrmAppointmentEditor_Toolbars_Dock_Area_Top)
        Me.Controls.Add(Me._FrmAppointmentEditor_Toolbars_Dock_Area_Bottom)
        Me.Name = "FrmAppointmentEditor"
        Me.ShowIcon = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "新預約排程"
        Me.FrmAppointmentEditor_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.FrmAppointmentEditor_Fill_Panel.ResumeLayout(False)
        CType(Me.txtDescription, System.ComponentModel.ISupportInitialize).EndInit()
        Me.UltraPanel3.ClientArea.ResumeLayout(False)
        Me.UltraPanel3.ClientArea.PerformLayout()
        Me.UltraPanel3.ResumeLayout(False)
        CType(Me.cbxEndTime, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cbxStartTime, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtpDate, System.ComponentModel.ISupportInitialize).EndInit()
        Me.UltraPanel1.ClientArea.ResumeLayout(False)
        Me.UltraPanel1.ResumeLayout(False)
        Me.UltraPanel2.ResumeLayout(False)
        CType(Me.cbxDoctors, System.ComponentModel.ISupportInitialize).EndInit()
        Me.UltraPanel4.ClientArea.ResumeLayout(False)
        Me.UltraPanel4.ClientArea.PerformLayout()
        Me.UltraPanel4.ResumeLayout(False)
        CType(Me.txtRegID, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents FrmAppointmentEditor_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents _FrmAppointmentEditor_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _FrmAppointmentEditor_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _FrmAppointmentEditor_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _FrmAppointmentEditor_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents UltraPanel1 As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents cbxDoctors As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraPanel2 As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents lblCustName As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraPanel3 As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents UltraLabel3 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents dtpDate As Infragistics.Win.UltraWinEditors.UltraDateTimeEditor
    Friend WithEvents UltraLabel4 As Infragistics.Win.Misc.UltraLabel
    'Friend WithEvents cbxStartTime As Clinic.TimeComboBox
    '    Friend WithEvents cbxEndTime As Clinic.TimeComboBox
    Friend WithEvents UltraLabel5 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraPanel4 As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents UltraLabel6 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtRegID As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraSplitter1 As Infragistics.Win.Misc.UltraSplitter
    Friend WithEvents txtDescription As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel7 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents cbxEndTime As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents cbxStartTime As Infragistics.Win.UltraWinEditors.UltraComboEditor
End Class
