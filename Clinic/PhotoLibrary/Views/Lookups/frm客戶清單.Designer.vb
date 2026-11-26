<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm客戶清單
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
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_id")
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("birthday")
        Dim UltraDataColumn4 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("status")
        Dim UltraDataColumn5 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("phone_m")
        Dim UltraDataColumn6 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("phone_w")
        Dim UltraDataColumn7 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("phone_h")
        Dim Appearance18 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance19 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance20 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance21 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
        Dim UltraGridColumn8 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_id")
        Dim UltraGridColumn9 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name")
        Dim UltraGridColumn10 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("birthday")
        Dim UltraGridColumn11 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("status")
        Dim Appearance31 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance32 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn12 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("phone_m")
        Dim UltraGridColumn13 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("phone_w")
        Dim UltraGridColumn14 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("phone_h")
        Dim Appearance33 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance34 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance10 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("UltraToolbar1")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("取消")
        Dim ButtonTool3 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("選取")
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("取消")
        Dim ButtonTool4 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("選取")
        Me.dsCust = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.chkDisplayActiveOnly = New Infragistics.Win.UltraWinEditors.UltraCheckEditor()
        Me.lblCount = New Infragistics.Win.Misc.UltraLabel()
        Me.btnFind = New Infragistics.Win.Misc.UltraButton()
        Me.UltraLabel6 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtPhone = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel7 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel5 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtDay = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel4 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtMonth = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtCustName = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtCustID = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.bwLoad = New System.ComponentModel.BackgroundWorker()
        Me.grdCust = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        CType(Me.dsCust, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.chkDisplayActiveOnly, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtPhone, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtDay, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtMonth, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCustName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCustID, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.grdCust, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dsCust
        '
        Me.dsCust.Band.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3, UltraDataColumn4, UltraDataColumn5, UltraDataColumn6, UltraDataColumn7})
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.chkDisplayActiveOnly)
        Me.Panel1.Controls.Add(Me.lblCount)
        Me.Panel1.Controls.Add(Me.btnFind)
        Me.Panel1.Controls.Add(Me.UltraLabel6)
        Me.Panel1.Controls.Add(Me.txtPhone)
        Me.Panel1.Controls.Add(Me.UltraLabel7)
        Me.Panel1.Controls.Add(Me.UltraLabel5)
        Me.Panel1.Controls.Add(Me.txtDay)
        Me.Panel1.Controls.Add(Me.UltraLabel4)
        Me.Panel1.Controls.Add(Me.txtMonth)
        Me.Panel1.Controls.Add(Me.UltraLabel3)
        Me.Panel1.Controls.Add(Me.txtCustName)
        Me.Panel1.Controls.Add(Me.UltraLabel2)
        Me.Panel1.Controls.Add(Me.txtCustID)
        Me.Panel1.Controls.Add(Me.UltraLabel1)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 29)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(2)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(830, 30)
        Me.Panel1.TabIndex = 0
        Me.Panel1.TabStop = True
        '
        'chkDisplayActiveOnly
        '
        Appearance18.FontData.SizeInPoints = 11.0!
        Me.chkDisplayActiveOnly.Appearance = Appearance18
        Me.chkDisplayActiveOnly.Dock = System.Windows.Forms.DockStyle.Left
        Me.chkDisplayActiveOnly.Location = New System.Drawing.Point(757, 0)
        Me.chkDisplayActiveOnly.Margin = New System.Windows.Forms.Padding(2)
        Me.chkDisplayActiveOnly.Name = "chkDisplayActiveOnly"
        Me.chkDisplayActiveOnly.Size = New System.Drawing.Size(157, 30)
        Me.chkDisplayActiveOnly.TabIndex = 4
        Me.chkDisplayActiveOnly.Text = "不顯示[停用]帳號"
        Me.chkDisplayActiveOnly.Visible = False
        '
        'lblCount
        '
        Appearance19.TextHAlignAsString = "Right"
        Appearance19.TextVAlignAsString = "Middle"
        Me.lblCount.Appearance = Appearance19
        Me.lblCount.Dock = System.Windows.Forms.DockStyle.Left
        Me.lblCount.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lblCount.Location = New System.Drawing.Point(639, 0)
        Me.lblCount.Margin = New System.Windows.Forms.Padding(2)
        Me.lblCount.Name = "lblCount"
        Me.lblCount.Size = New System.Drawing.Size(118, 30)
        Me.lblCount.TabIndex = 4
        '
        'btnFind
        '
        Me.btnFind.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnFind.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.btnFind.Location = New System.Drawing.Point(583, 0)
        Me.btnFind.Margin = New System.Windows.Forms.Padding(2)
        Me.btnFind.Name = "btnFind"
        Me.btnFind.Size = New System.Drawing.Size(56, 30)
        Me.btnFind.TabIndex = 6
        Me.btnFind.Text = "搜尋"
        '
        'UltraLabel6
        '
        Appearance3.TextHAlignAsString = "Right"
        Appearance3.TextVAlignAsString = "Middle"
        Me.UltraLabel6.Appearance = Appearance3
        Me.UltraLabel6.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel6.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel6.Location = New System.Drawing.Point(570, 0)
        Me.UltraLabel6.Margin = New System.Windows.Forms.Padding(2)
        Me.UltraLabel6.Name = "UltraLabel6"
        Me.UltraLabel6.Size = New System.Drawing.Size(13, 30)
        Me.UltraLabel6.TabIndex = 16
        '
        'txtPhone
        '
        Me.txtPhone.AutoSize = False
        Me.txtPhone.Dock = System.Windows.Forms.DockStyle.Left
        Me.txtPhone.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.txtPhone.Location = New System.Drawing.Point(496, 0)
        Me.txtPhone.Margin = New System.Windows.Forms.Padding(2)
        Me.txtPhone.Name = "txtPhone"
        Me.txtPhone.Size = New System.Drawing.Size(74, 30)
        Me.txtPhone.TabIndex = 5
        '
        'UltraLabel7
        '
        Appearance6.TextHAlignAsString = "Right"
        Appearance6.TextVAlignAsString = "Middle"
        Me.UltraLabel7.Appearance = Appearance6
        Me.UltraLabel7.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel7.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel7.Location = New System.Drawing.Point(452, 0)
        Me.UltraLabel7.Margin = New System.Windows.Forms.Padding(2)
        Me.UltraLabel7.Name = "UltraLabel7"
        Me.UltraLabel7.Size = New System.Drawing.Size(44, 30)
        Me.UltraLabel7.TabIndex = 4
        Me.UltraLabel7.Text = "電話:"
        '
        'UltraLabel5
        '
        Appearance20.TextHAlignAsString = "Right"
        Appearance20.TextVAlignAsString = "Middle"
        Me.UltraLabel5.Appearance = Appearance20
        Me.UltraLabel5.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel5.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel5.Location = New System.Drawing.Point(428, 0)
        Me.UltraLabel5.Margin = New System.Windows.Forms.Padding(2)
        Me.UltraLabel5.Name = "UltraLabel5"
        Me.UltraLabel5.Size = New System.Drawing.Size(24, 30)
        Me.UltraLabel5.TabIndex = 12
        Me.UltraLabel5.Text = "日"
        '
        'txtDay
        '
        Me.txtDay.AutoSize = False
        Me.txtDay.Dock = System.Windows.Forms.DockStyle.Left
        Me.txtDay.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.txtDay.Location = New System.Drawing.Point(394, 0)
        Me.txtDay.Margin = New System.Windows.Forms.Padding(2)
        Me.txtDay.MaxLength = 2
        Me.txtDay.Name = "txtDay"
        Me.txtDay.Size = New System.Drawing.Size(34, 30)
        Me.txtDay.TabIndex = 3
        '
        'UltraLabel4
        '
        Appearance4.TextHAlignAsString = "Right"
        Appearance4.TextVAlignAsString = "Middle"
        Me.UltraLabel4.Appearance = Appearance4
        Me.UltraLabel4.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel4.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel4.Location = New System.Drawing.Point(370, 0)
        Me.UltraLabel4.Margin = New System.Windows.Forms.Padding(2)
        Me.UltraLabel4.Name = "UltraLabel4"
        Me.UltraLabel4.Size = New System.Drawing.Size(24, 30)
        Me.UltraLabel4.TabIndex = 2
        Me.UltraLabel4.Text = "月"
        '
        'txtMonth
        '
        Me.txtMonth.AutoSize = False
        Me.txtMonth.Dock = System.Windows.Forms.DockStyle.Left
        Me.txtMonth.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.txtMonth.Location = New System.Drawing.Point(336, 0)
        Me.txtMonth.Margin = New System.Windows.Forms.Padding(2)
        Me.txtMonth.MaxLength = 2
        Me.txtMonth.Name = "txtMonth"
        Me.txtMonth.Size = New System.Drawing.Size(34, 30)
        Me.txtMonth.TabIndex = 2
        '
        'UltraLabel3
        '
        Appearance13.TextHAlignAsString = "Right"
        Appearance13.TextVAlignAsString = "Middle"
        Me.UltraLabel3.Appearance = Appearance13
        Me.UltraLabel3.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel3.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel3.Location = New System.Drawing.Point(286, 0)
        Me.UltraLabel3.Margin = New System.Windows.Forms.Padding(2)
        Me.UltraLabel3.Name = "UltraLabel3"
        Me.UltraLabel3.Size = New System.Drawing.Size(50, 30)
        Me.UltraLabel3.TabIndex = 9
        Me.UltraLabel3.Text = "生日:"
        '
        'txtCustName
        '
        Me.txtCustName.AutoSize = False
        Me.txtCustName.Dock = System.Windows.Forms.DockStyle.Left
        Me.txtCustName.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.txtCustName.Location = New System.Drawing.Point(220, 0)
        Me.txtCustName.Margin = New System.Windows.Forms.Padding(2)
        Me.txtCustName.Name = "txtCustName"
        Me.txtCustName.Size = New System.Drawing.Size(66, 30)
        Me.txtCustName.TabIndex = 1
        '
        'UltraLabel2
        '
        Appearance21.TextHAlignAsString = "Right"
        Appearance21.TextVAlignAsString = "Middle"
        Me.UltraLabel2.Appearance = Appearance21
        Me.UltraLabel2.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel2.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel2.Location = New System.Drawing.Point(176, 0)
        Me.UltraLabel2.Margin = New System.Windows.Forms.Padding(2)
        Me.UltraLabel2.Name = "UltraLabel2"
        Me.UltraLabel2.Size = New System.Drawing.Size(44, 30)
        Me.UltraLabel2.TabIndex = 2
        Me.UltraLabel2.Text = "姓名:"
        '
        'txtCustID
        '
        Me.txtCustID.AutoSize = False
        Me.txtCustID.Dock = System.Windows.Forms.DockStyle.Left
        Me.txtCustID.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.txtCustID.Location = New System.Drawing.Point(95, 0)
        Me.txtCustID.Margin = New System.Windows.Forms.Padding(2)
        Me.txtCustID.Name = "txtCustID"
        Me.txtCustID.Size = New System.Drawing.Size(81, 30)
        Me.txtCustID.TabIndex = 0
        '
        'UltraLabel1
        '
        Appearance2.TextHAlignAsString = "Right"
        Appearance2.TextVAlignAsString = "Middle"
        Me.UltraLabel1.Appearance = Appearance2
        Me.UltraLabel1.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel1.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel1.Margin = New System.Windows.Forms.Padding(2)
        Me.UltraLabel1.Name = "UltraLabel1"
        Me.UltraLabel1.Size = New System.Drawing.Size(95, 30)
        Me.UltraLabel1.TabIndex = 0
        Me.UltraLabel1.Text = "客戶編號:"
        '
        '_frm已索引客戶清單_Toolbars_Dock_Area_Left
        '
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Left.BackColor = System.Drawing.SystemColors.Control
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Left.Location = New System.Drawing.Point(0, 29)
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Left.Margin = New System.Windows.Forms.Padding(2)
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Left.Name = "_frm已索引客戶清單_Toolbars_Dock_Area_Left"
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Left.Size = New System.Drawing.Size(0, 397)
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frm已索引客戶清單_Toolbars_Dock_Area_Right
        '
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Right.BackColor = System.Drawing.SystemColors.Control
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Right.Location = New System.Drawing.Point(830, 29)
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Right.Margin = New System.Windows.Forms.Padding(2)
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Right.Name = "_frm已索引客戶清單_Toolbars_Dock_Area_Right"
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Right.Size = New System.Drawing.Size(0, 397)
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frm已索引客戶清單_Toolbars_Dock_Area_Top
        '
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Top.BackColor = System.Drawing.SystemColors.Control
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Top.Location = New System.Drawing.Point(0, 0)
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Top.Margin = New System.Windows.Forms.Padding(2)
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Top.Name = "_frm已索引客戶清單_Toolbars_Dock_Area_Top"
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Top.Size = New System.Drawing.Size(830, 29)
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frm已索引客戶清單_Toolbars_Dock_Area_Bottom
        '
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.SystemColors.Control
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Bottom.Location = New System.Drawing.Point(0, 426)
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Bottom.Margin = New System.Windows.Forms.Padding(2)
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Bottom.Name = "_frm已索引客戶清單_Toolbars_Dock_Area_Bottom"
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Bottom.Size = New System.Drawing.Size(830, 0)
        Me._frm已索引客戶清單_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'bwLoad
        '
        '
        'grdCust
        '
        Me.grdCust.DataSource = Me.dsCust
        Appearance8.BackColor = System.Drawing.Color.White
        Appearance8.BackGradientStyle = Infragistics.Win.GradientStyle.ForwardDiagonal
        Me.grdCust.DisplayLayout.Appearance = Appearance8
        UltraGridColumn8.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn8.Header.Caption = "客戶編號"
        UltraGridColumn8.Header.VisiblePosition = 0
        UltraGridColumn8.Width = 98
        UltraGridColumn9.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn9.Header.Caption = "客戶姓名"
        UltraGridColumn9.Header.VisiblePosition = 1
        UltraGridColumn9.Width = 121
        UltraGridColumn10.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn10.Header.Caption = "生日"
        UltraGridColumn10.Header.VisiblePosition = 2
        UltraGridColumn10.Width = 190
        UltraGridColumn11.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance31.TextHAlignAsString = "Center"
        UltraGridColumn11.CellAppearance = Appearance31
        Appearance32.TextHAlignAsString = "Center"
        UltraGridColumn11.Header.Appearance = Appearance32
        UltraGridColumn11.Header.Caption = "啟用狀態"
        UltraGridColumn11.Header.VisiblePosition = 6
        UltraGridColumn11.Hidden = True
        UltraGridColumn11.Width = 122
        UltraGridColumn12.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn12.Header.Caption = "手機"
        UltraGridColumn12.Header.VisiblePosition = 3
        UltraGridColumn12.Width = 127
        UltraGridColumn13.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn13.Header.Caption = "電括(公)"
        UltraGridColumn13.Header.VisiblePosition = 4
        UltraGridColumn13.Width = 121
        UltraGridColumn14.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn14.Header.Caption = "電話(家)"
        UltraGridColumn14.Header.VisiblePosition = 5
        UltraGridColumn14.Width = 132
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn8, UltraGridColumn9, UltraGridColumn10, UltraGridColumn11, UltraGridColumn12, UltraGridColumn13, UltraGridColumn14})
        Appearance33.FontData.SizeInPoints = 11.25!
        UltraGridBand1.Override.CellAppearance = Appearance33
        Appearance34.FontData.SizeInPoints = 11.25!
        UltraGridBand1.Override.HeaderAppearance = Appearance34
        Me.grdCust.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Me.grdCust.DisplayLayout.InterBandSpacing = 10
        Me.grdCust.DisplayLayout.Override.AllowDelete = Infragistics.Win.DefaultableBoolean.[True]
        Appearance9.BackColor = System.Drawing.Color.Transparent
        Me.grdCust.DisplayLayout.Override.CardAreaAppearance = Appearance9
        Me.grdCust.DisplayLayout.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        Appearance10.BackColor = System.Drawing.Color.FromArgb(CType(CType(61, Byte), Integer), CType(CType(149, Byte), Integer), CType(CType(255, Byte), Integer))
        Appearance10.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(1, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(208, Byte), Integer))
        Appearance10.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance10.ForeColor = System.Drawing.Color.White
        Appearance10.TextHAlignAsString = "Left"
        Appearance10.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        Me.grdCust.DisplayLayout.Override.HeaderAppearance = Appearance10
        Appearance11.BackColor = System.Drawing.Color.White
        Appearance11.BorderColor = System.Drawing.Color.FromArgb(CType(CType(1, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.grdCust.DisplayLayout.Override.RowAppearance = Appearance11
        Appearance12.BackColor = System.Drawing.Color.FromArgb(CType(CType(61, Byte), Integer), CType(CType(149, Byte), Integer), CType(CType(255, Byte), Integer))
        Appearance12.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(1, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(208, Byte), Integer))
        Appearance12.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Me.grdCust.DisplayLayout.Override.RowSelectorAppearance = Appearance12
        Me.grdCust.DisplayLayout.Override.RowSelectorWidth = 12
        Me.grdCust.DisplayLayout.Override.RowSpacingBefore = 2
        Appearance16.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Appearance16.BackColor2 = System.Drawing.Color.White
        Appearance16.BackGradientStyle = Infragistics.Win.GradientStyle.VerticalBump
        Appearance16.ForeColor = System.Drawing.Color.Black
        Me.grdCust.DisplayLayout.Override.SelectedRowAppearance = Appearance16
        Me.grdCust.DisplayLayout.RowConnectorColor = System.Drawing.Color.FromArgb(CType(CType(1, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.grdCust.DisplayLayout.RowConnectorStyle = Infragistics.Win.UltraWinGrid.RowConnectorStyle.Solid
        Me.grdCust.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdCust.Location = New System.Drawing.Point(0, 59)
        Me.grdCust.Name = "grdCust"
        Me.grdCust.Size = New System.Drawing.Size(830, 367)
        Me.grdCust.TabIndex = 5
        Me.grdCust.TabStop = False
        '
        'UltraToolbarsManager1
        '
        Appearance1.FontData.SizeInPoints = 11.0!
        Me.UltraToolbarsManager1.Appearance = Appearance1
        Me.UltraToolbarsManager1.DesignerFlags = 1
        Me.UltraToolbarsManager1.DockWithinContainer = Me
        Me.UltraToolbarsManager1.DockWithinContainerBaseType = GetType(System.Windows.Forms.Form)
        Me.UltraToolbarsManager1.ShowFullMenusDelay = 500
        UltraToolbar1.DockedColumn = 0
        UltraToolbar1.DockedRow = 0
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1, ButtonTool3})
        UltraToolbar1.Text = "UltraToolbar1"
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
        ButtonTool2.SharedPropsInternal.Caption = "取消"
        ButtonTool2.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool4.SharedPropsInternal.Caption = "選取"
        ButtonTool4.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool2, ButtonTool4})
        '
        'frm客戶清單
        '
        Me.AcceptButton = Me.btnFind
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(830, 426)
        Me.Controls.Add(Me.grdCust)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me._frm已索引客戶清單_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._frm已索引客戶清單_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._frm已索引客戶清單_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me._frm已索引客戶清單_Toolbars_Dock_Area_Top)
        Me.KeyPreview = True
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.Name = "frm客戶清單"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "客戶清單"
        CType(Me.dsCust, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        CType(Me.chkDisplayActiveOnly, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtPhone, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtDay, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtMonth, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCustName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCustID, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.grdCust, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents _frm已索引客戶清單_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frm已索引客戶清單_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frm已索引客戶清單_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frm已索引客戶清單_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents Panel1 As Panel
    Friend WithEvents txtCustName As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtCustID As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents dsCust As UltraDataSource
    Friend WithEvents bwLoad As System.ComponentModel.BackgroundWorker
    Friend WithEvents grdCust As UltraGrid
    Friend WithEvents UltraLabel5 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtDay As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel4 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtMonth As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel3 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents btnFind As Infragistics.Win.Misc.UltraButton
    Friend WithEvents chkDisplayActiveOnly As Infragistics.Win.UltraWinEditors.UltraCheckEditor
    Friend WithEvents UltraLabel6 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents lblCount As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtPhone As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel7 As Infragistics.Win.Misc.UltraLabel
End Class
