<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class EmpAccountMaintain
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(EmpAccountMaintain))
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance20 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance21 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("UltraToolbar1")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuClose")
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuClose")
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
        Dim UltraGridColumn3 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("position_id")
        Dim UltraGridColumn4 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("position_name")
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance10 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance18 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("position_id")
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("position_name")
        Dim Appearance19 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.txtEmpID = New System.Windows.Forms.TextBox()
        Me.txtPass = New System.Windows.Forms.TextBox()
        Me.txtEmpName = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.lbxPositions = New System.Windows.Forms.ListBox()
        Me.lbxAvailPositions = New System.Windows.Forms.ListBox()
        Me.btnAddPosition = New System.Windows.Forms.Button()
        Me.btnRemovePosition = New System.Windows.Forms.Button()
        Me.cbxPriority = New System.Windows.Forms.ComboBox()
        Me.pnlEmpAccounts = New System.Windows.Forms.Panel()
        Me.lbxAccounts = New System.Windows.Forms.ListBox()
        Me.ExistingAccountsContextMenu = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.mnuDelete = New System.Windows.Forms.ToolStripMenuItem()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.chkDisplayDisabledAccounts = New Infragistics.Win.UltraWinEditors.UltraCheckEditor()
        Me.lblAccountCount = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.btnAdd = New System.Windows.Forms.Button()
        Me.btnModify = New System.Windows.Forms.Button()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.pnlContent = New System.Windows.Forms.Panel()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.chkTemoraryUse = New Infragistics.Win.UltraWinEditors.UltraCheckEditor()
        Me.chkExcludeGroupPerformance = New Infragistics.Win.UltraWinEditors.UltraCheckEditor()
        Me.chkDisabled = New Infragistics.Win.UltraWinEditors.UltraCheckEditor()
        Me.GroupBox5 = New System.Windows.Forms.GroupBox()
        Me.cbxBoss = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.txtSalary = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.dtpBirthday = New System.Windows.Forms.DateTimePicker()
        Me.pbxProfile = New System.Windows.Forms.PictureBox()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtPass1 = New System.Windows.Forms.TextBox()
        Me.btnUploadImage = New System.Windows.Forms.Button()
        Me.btnCAM = New System.Windows.Forms.Button()
        Me.txtPriority_ID = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label24 = New System.Windows.Forms.Label()
        Me.Label23 = New System.Windows.Forms.Label()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.txtMemo = New System.Windows.Forms.TextBox()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.Label21 = New System.Windows.Forms.Label()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.txtContact_Emergent = New System.Windows.Forms.TextBox()
        Me.txtPhoneContact = New System.Windows.Forms.TextBox()
        Me.txtAreaCodeContact = New System.Windows.Forms.TextBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.txtPhoneHome = New System.Windows.Forms.TextBox()
        Me.txtPhoneMobile = New System.Windows.Forms.TextBox()
        Me.txtAreaCodeHome = New System.Windows.Forms.TextBox()
        Me.txtAreaCodeMobile = New System.Windows.Forms.TextBox()
        Me.txtAddress_C = New System.Windows.Forms.TextBox()
        Me.txtZipCode_C = New System.Windows.Forms.TextBox()
        Me.txtAddress_P = New System.Windows.Forms.TextBox()
        Me.txtZipCode_P = New System.Windows.Forms.TextBox()
        Me.txtEmail = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.btnCopyAddress = New System.Windows.Forms.Button()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.pnlMenu = New System.Windows.Forms.Panel()
        Me.TableLayoutPanel2 = New System.Windows.Forms.TableLayoutPanel()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.btnCancel = New System.Windows.Forms.Button()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.Label22 = New System.Windows.Forms.Label()
        Me.txtEmpCode = New System.Windows.Forms.TextBox()
        Me.Splitter1 = New System.Windows.Forms.Splitter()
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.BindingNav = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.bsEmps = New System.Windows.Forms.BindingSource(Me.components)
        Me.BindingNavigatorCountItem = New System.Windows.Forms.ToolStripLabel()
        Me.BindingNavigatorMoveFirstItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMovePreviousItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorPositionItem = New System.Windows.Forms.ToolStripTextBox()
        Me.BindingNavigatorSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorMoveNextItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveLastItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorAddNewItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorDeleteItem = New System.Windows.Forms.ToolStripButton()
        Me._EmpAccountMaintain_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me._EmpAccountMaintain_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._EmpAccountMaintain_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._EmpAccountMaintain_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.HelpProvider1 = New System.Windows.Forms.HelpProvider()
        Me.UltraButton2 = New Infragistics.Win.Misc.UltraButton()
        Me.ImageLibrary = New System.Windows.Forms.ImageList(Me.components)
        Me.ErrorProvider1 = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.bwInitLoad = New System.ComponentModel.BackgroundWorker()
        Me.bwUpdate = New System.ComponentModel.BackgroundWorker()
        Me.pnlUserAccounts = New System.Windows.Forms.Panel()
        Me.UltraSplitter1 = New Infragistics.Win.Misc.UltraSplitter()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.UltraSplitter2 = New Infragistics.Win.Misc.UltraSplitter()
        Me.GroupBox6 = New System.Windows.Forms.GroupBox()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.btnAddAccountToPosition = New Infragistics.Win.Misc.UltraButton()
        Me.UltraSplitter3 = New Infragistics.Win.Misc.UltraSplitter()
        Me.grdPosition = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsPosition = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.pnlEmpAccounts.SuspendLayout()
        Me.ExistingAccountsContextMenu.SuspendLayout()
        Me.Panel1.SuspendLayout()
        CType(Me.chkDisplayDisabledAccounts, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.pnlContent.SuspendLayout()
        Me.Panel4.SuspendLayout()
        CType(Me.chkTemoraryUse, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.chkExcludeGroupPerformance, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.chkDisabled, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox5.SuspendLayout()
        CType(Me.cbxBoss, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtSalary, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pbxProfile, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox4.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.pnlMenu.SuspendLayout()
        Me.TableLayoutPanel2.SuspendLayout()
        CType(Me.BindingNav, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.BindingNav.SuspendLayout()
        CType(Me.bsEmps, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ErrorProvider1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlUserAccounts.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.GroupBox6.SuspendLayout()
        Me.Panel3.SuspendLayout()
        CType(Me.grdPosition, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsPosition, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txtEmpID
        '
        resources.ApplyResources(Me.txtEmpID, "txtEmpID")
        Me.txtEmpID.Name = "txtEmpID"
        Me.HelpProvider1.SetShowHelp(Me.txtEmpID, CType(resources.GetObject("txtEmpID.ShowHelp"), Boolean))
        Me.txtEmpID.Tag = ""
        '
        'txtPass
        '
        resources.ApplyResources(Me.txtPass, "txtPass")
        Me.txtPass.Name = "txtPass"
        Me.HelpProvider1.SetShowHelp(Me.txtPass, CType(resources.GetObject("txtPass.ShowHelp"), Boolean))
        '
        'txtEmpName
        '
        resources.ApplyResources(Me.txtEmpName, "txtEmpName")
        Me.txtEmpName.Name = "txtEmpName"
        Me.HelpProvider1.SetShowHelp(Me.txtEmpName, CType(resources.GetObject("txtEmpName.ShowHelp"), Boolean))
        '
        'Label7
        '
        resources.ApplyResources(Me.Label7, "Label7")
        Me.Label7.Name = "Label7"
        Me.HelpProvider1.SetShowHelp(Me.Label7, CType(resources.GetObject("Label7.ShowHelp"), Boolean))
        '
        'Label8
        '
        resources.ApplyResources(Me.Label8, "Label8")
        Me.Label8.Name = "Label8"
        Me.HelpProvider1.SetShowHelp(Me.Label8, CType(resources.GetObject("Label8.ShowHelp"), Boolean))
        '
        'lbxPositions
        '
        Me.lbxPositions.DisplayMember = "position"
        resources.ApplyResources(Me.lbxPositions, "lbxPositions")
        Me.lbxPositions.FormattingEnabled = True
        Me.lbxPositions.Name = "lbxPositions"
        Me.HelpProvider1.SetShowHelp(Me.lbxPositions, CType(resources.GetObject("lbxPositions.ShowHelp"), Boolean))
        Me.lbxPositions.ValueMember = "position_id"
        '
        'lbxAvailPositions
        '
        resources.ApplyResources(Me.lbxAvailPositions, "lbxAvailPositions")
        Me.lbxAvailPositions.FormattingEnabled = True
        Me.lbxAvailPositions.Name = "lbxAvailPositions"
        Me.HelpProvider1.SetShowHelp(Me.lbxAvailPositions, CType(resources.GetObject("lbxAvailPositions.ShowHelp"), Boolean))
        '
        'btnAddPosition
        '
        resources.ApplyResources(Me.btnAddPosition, "btnAddPosition")
        Me.btnAddPosition.Name = "btnAddPosition"
        Me.HelpProvider1.SetShowHelp(Me.btnAddPosition, CType(resources.GetObject("btnAddPosition.ShowHelp"), Boolean))
        Me.btnAddPosition.UseVisualStyleBackColor = True
        '
        'btnRemovePosition
        '
        resources.ApplyResources(Me.btnRemovePosition, "btnRemovePosition")
        Me.btnRemovePosition.Name = "btnRemovePosition"
        Me.HelpProvider1.SetShowHelp(Me.btnRemovePosition, CType(resources.GetObject("btnRemovePosition.ShowHelp"), Boolean))
        Me.btnRemovePosition.UseVisualStyleBackColor = True
        '
        'cbxPriority
        '
        Me.cbxPriority.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        resources.ApplyResources(Me.cbxPriority, "cbxPriority")
        Me.cbxPriority.FormattingEnabled = True
        Me.cbxPriority.Name = "cbxPriority"
        Me.HelpProvider1.SetShowHelp(Me.cbxPriority, CType(resources.GetObject("cbxPriority.ShowHelp"), Boolean))
        '
        'pnlEmpAccounts
        '
        Me.pnlEmpAccounts.Controls.Add(Me.lbxAccounts)
        Me.pnlEmpAccounts.Controls.Add(Me.Panel1)
        Me.pnlEmpAccounts.Controls.Add(Me.TableLayoutPanel1)
        resources.ApplyResources(Me.pnlEmpAccounts, "pnlEmpAccounts")
        Me.pnlEmpAccounts.Name = "pnlEmpAccounts"
        Me.HelpProvider1.SetShowHelp(Me.pnlEmpAccounts, CType(resources.GetObject("pnlEmpAccounts.ShowHelp"), Boolean))
        '
        'lbxAccounts
        '
        Me.lbxAccounts.ContextMenuStrip = Me.ExistingAccountsContextMenu
        resources.ApplyResources(Me.lbxAccounts, "lbxAccounts")
        Me.lbxAccounts.FormattingEnabled = True
        Me.lbxAccounts.Name = "lbxAccounts"
        Me.HelpProvider1.SetShowHelp(Me.lbxAccounts, CType(resources.GetObject("lbxAccounts.ShowHelp"), Boolean))
        '
        'ExistingAccountsContextMenu
        '
        Me.ExistingAccountsContextMenu.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.ExistingAccountsContextMenu.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuDelete})
        Me.ExistingAccountsContextMenu.Name = "ExistingAccountsContextMenu"
        Me.HelpProvider1.SetShowHelp(Me.ExistingAccountsContextMenu, CType(resources.GetObject("ExistingAccountsContextMenu.ShowHelp"), Boolean))
        resources.ApplyResources(Me.ExistingAccountsContextMenu, "ExistingAccountsContextMenu")
        '
        'mnuDelete
        '
        Me.mnuDelete.Name = "mnuDelete"
        resources.ApplyResources(Me.mnuDelete, "mnuDelete")
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.chkDisplayDisabledAccounts)
        Me.Panel1.Controls.Add(Me.lblAccountCount)
        Me.Panel1.Controls.Add(Me.Label1)
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Name = "Panel1"
        '
        'chkDisplayDisabledAccounts
        '
        resources.ApplyResources(Appearance6.FontData, "Appearance6.FontData")
        resources.ApplyResources(Appearance6, "Appearance6")
        Appearance6.ForceApplyResources = "FontData|"
        Me.chkDisplayDisabledAccounts.Appearance = Appearance6
        resources.ApplyResources(Me.chkDisplayDisabledAccounts, "chkDisplayDisabledAccounts")
        Me.chkDisplayDisabledAccounts.Name = "chkDisplayDisabledAccounts"
        '
        'lblAccountCount
        '
        resources.ApplyResources(Me.lblAccountCount, "lblAccountCount")
        Me.lblAccountCount.Name = "lblAccountCount"
        Me.HelpProvider1.SetShowHelp(Me.lblAccountCount, CType(resources.GetObject("lblAccountCount.ShowHelp"), Boolean))
        '
        'Label1
        '
        resources.ApplyResources(Me.Label1, "Label1")
        Me.Label1.Name = "Label1"
        Me.HelpProvider1.SetShowHelp(Me.Label1, CType(resources.GetObject("Label1.ShowHelp"), Boolean))
        '
        'TableLayoutPanel1
        '
        resources.ApplyResources(Me.TableLayoutPanel1, "TableLayoutPanel1")
        Me.TableLayoutPanel1.Controls.Add(Me.btnAdd, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.btnModify, 1, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.btnDelete, 2, 0)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.HelpProvider1.SetShowHelp(Me.TableLayoutPanel1, CType(resources.GetObject("TableLayoutPanel1.ShowHelp"), Boolean))
        '
        'btnAdd
        '
        resources.ApplyResources(Me.btnAdd, "btnAdd")
        Me.btnAdd.Name = "btnAdd"
        Me.HelpProvider1.SetShowHelp(Me.btnAdd, CType(resources.GetObject("btnAdd.ShowHelp"), Boolean))
        Me.ToolTip1.SetToolTip(Me.btnAdd, resources.GetString("btnAdd.ToolTip"))
        Me.btnAdd.UseVisualStyleBackColor = True
        '
        'btnModify
        '
        resources.ApplyResources(Me.btnModify, "btnModify")
        Me.btnModify.Name = "btnModify"
        Me.HelpProvider1.SetShowHelp(Me.btnModify, CType(resources.GetObject("btnModify.ShowHelp"), Boolean))
        Me.ToolTip1.SetToolTip(Me.btnModify, resources.GetString("btnModify.ToolTip"))
        Me.btnModify.UseVisualStyleBackColor = True
        '
        'btnDelete
        '
        resources.ApplyResources(Me.btnDelete, "btnDelete")
        Me.btnDelete.Name = "btnDelete"
        Me.HelpProvider1.SetShowHelp(Me.btnDelete, CType(resources.GetObject("btnDelete.ShowHelp"), Boolean))
        Me.ToolTip1.SetToolTip(Me.btnDelete, resources.GetString("btnDelete.ToolTip"))
        Me.btnDelete.UseVisualStyleBackColor = True
        '
        'pnlContent
        '
        Me.pnlContent.Controls.Add(Me.Panel4)
        Me.pnlContent.Controls.Add(Me.GroupBox5)
        Me.pnlContent.Controls.Add(Me.GroupBox4)
        Me.pnlContent.Controls.Add(Me.GroupBox3)
        Me.pnlContent.Controls.Add(Me.GroupBox2)
        Me.pnlContent.Controls.Add(Me.pnlMenu)
        resources.ApplyResources(Me.pnlContent, "pnlContent")
        Me.pnlContent.Name = "pnlContent"
        Me.HelpProvider1.SetShowHelp(Me.pnlContent, CType(resources.GetObject("pnlContent.ShowHelp"), Boolean))
        '
        'Panel4
        '
        Me.Panel4.Controls.Add(Me.chkTemoraryUse)
        Me.Panel4.Controls.Add(Me.chkExcludeGroupPerformance)
        Me.Panel4.Controls.Add(Me.chkDisabled)
        resources.ApplyResources(Me.Panel4, "Panel4")
        Me.Panel4.Name = "Panel4"
        '
        'chkTemoraryUse
        '
        resources.ApplyResources(Appearance20.FontData, "Appearance20.FontData")
        resources.ApplyResources(Appearance20, "Appearance20")
        Appearance20.ForceApplyResources = "FontData|"
        Me.chkTemoraryUse.Appearance = Appearance20
        resources.ApplyResources(Me.chkTemoraryUse, "chkTemoraryUse")
        Me.chkTemoraryUse.Name = "chkTemoraryUse"
        Me.HelpProvider1.SetShowHelp(Me.chkTemoraryUse, CType(resources.GetObject("chkTemoraryUse.ShowHelp"), Boolean))
        '
        'chkExcludeGroupPerformance
        '
        resources.ApplyResources(Appearance21.FontData, "Appearance21.FontData")
        resources.ApplyResources(Appearance21, "Appearance21")
        Appearance21.ForceApplyResources = "FontData|"
        Me.chkExcludeGroupPerformance.Appearance = Appearance21
        resources.ApplyResources(Me.chkExcludeGroupPerformance, "chkExcludeGroupPerformance")
        Me.chkExcludeGroupPerformance.Name = "chkExcludeGroupPerformance"
        Me.HelpProvider1.SetShowHelp(Me.chkExcludeGroupPerformance, CType(resources.GetObject("chkExcludeGroupPerformance.ShowHelp"), Boolean))
        '
        'chkDisabled
        '
        resources.ApplyResources(Appearance5.FontData, "Appearance5.FontData")
        resources.ApplyResources(Appearance5, "Appearance5")
        Appearance5.ForceApplyResources = "FontData|"
        Me.chkDisabled.Appearance = Appearance5
        resources.ApplyResources(Me.chkDisabled, "chkDisabled")
        Me.chkDisabled.Name = "chkDisabled"
        Me.HelpProvider1.SetShowHelp(Me.chkDisabled, CType(resources.GetObject("chkDisabled.ShowHelp"), Boolean))
        '
        'GroupBox5
        '
        Me.GroupBox5.Controls.Add(Me.cbxBoss)
        Me.GroupBox5.Controls.Add(Me.txtSalary)
        Me.GroupBox5.Controls.Add(Me.Label4)
        Me.GroupBox5.Controls.Add(Me.dtpBirthday)
        Me.GroupBox5.Controls.Add(Me.lbxPositions)
        Me.GroupBox5.Controls.Add(Me.btnRemovePosition)
        Me.GroupBox5.Controls.Add(Me.btnAddPosition)
        Me.GroupBox5.Controls.Add(Me.Label7)
        Me.GroupBox5.Controls.Add(Me.pbxProfile)
        Me.GroupBox5.Controls.Add(Me.Label19)
        Me.GroupBox5.Controls.Add(Me.GroupBox1)
        Me.GroupBox5.Controls.Add(Me.btnUploadImage)
        Me.GroupBox5.Controls.Add(Me.btnCAM)
        Me.GroupBox5.Controls.Add(Me.lbxAvailPositions)
        Me.GroupBox5.Controls.Add(Me.txtPriority_ID)
        Me.GroupBox5.Controls.Add(Me.txtEmpName)
        Me.GroupBox5.Controls.Add(Me.cbxPriority)
        Me.GroupBox5.Controls.Add(Me.Label5)
        Me.GroupBox5.Controls.Add(Me.Label24)
        Me.GroupBox5.Controls.Add(Me.Label23)
        Me.GroupBox5.Controls.Add(Me.Label8)
        resources.ApplyResources(Me.GroupBox5, "GroupBox5")
        Me.GroupBox5.Name = "GroupBox5"
        Me.HelpProvider1.SetShowHelp(Me.GroupBox5, CType(resources.GetObject("GroupBox5.ShowHelp"), Boolean))
        Me.GroupBox5.TabStop = False
        '
        'cbxBoss
        '
        Me.cbxBoss.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        resources.ApplyResources(Me.cbxBoss, "cbxBoss")
        Me.cbxBoss.Name = "cbxBoss"
        Me.HelpProvider1.SetShowHelp(Me.cbxBoss, CType(resources.GetObject("cbxBoss.ShowHelp"), Boolean))
        '
        'txtSalary
        '
        resources.ApplyResources(Appearance1, "Appearance1")
        resources.ApplyResources(Appearance1.FontData, "Appearance1.FontData")
        Appearance1.ForceApplyResources = "FontData|"
        Me.txtSalary.Appearance = Appearance1
        resources.ApplyResources(Me.txtSalary, "txtSalary")
        Me.txtSalary.Name = "txtSalary"
        Me.HelpProvider1.SetShowHelp(Me.txtSalary, CType(resources.GetObject("txtSalary.ShowHelp"), Boolean))
        '
        'Label4
        '
        resources.ApplyResources(Me.Label4, "Label4")
        Me.Label4.Name = "Label4"
        Me.HelpProvider1.SetShowHelp(Me.Label4, CType(resources.GetObject("Label4.ShowHelp"), Boolean))
        '
        'dtpBirthday
        '
        resources.ApplyResources(Me.dtpBirthday, "dtpBirthday")
        Me.dtpBirthday.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpBirthday.Name = "dtpBirthday"
        Me.HelpProvider1.SetShowHelp(Me.dtpBirthday, CType(resources.GetObject("dtpBirthday.ShowHelp"), Boolean))
        '
        'pbxProfile
        '
        Me.pbxProfile.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pbxProfile.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pbxProfile.Image = Global.Clinic13.My.Resources.Resources.no_picture
        resources.ApplyResources(Me.pbxProfile, "pbxProfile")
        Me.pbxProfile.Name = "pbxProfile"
        Me.HelpProvider1.SetShowHelp(Me.pbxProfile, CType(resources.GetObject("pbxProfile.ShowHelp"), Boolean))
        Me.pbxProfile.TabStop = False
        '
        'Label19
        '
        resources.ApplyResources(Me.Label19, "Label19")
        Me.Label19.Name = "Label19"
        Me.HelpProvider1.SetShowHelp(Me.Label19, CType(resources.GetObject("Label19.ShowHelp"), Boolean))
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.Label9)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.txtPass)
        Me.GroupBox1.Controls.Add(Me.txtPass1)
        resources.ApplyResources(Me.GroupBox1, "GroupBox1")
        Me.GroupBox1.Name = "GroupBox1"
        Me.HelpProvider1.SetShowHelp(Me.GroupBox1, CType(resources.GetObject("GroupBox1.ShowHelp"), Boolean))
        Me.GroupBox1.TabStop = False
        '
        'Label9
        '
        resources.ApplyResources(Me.Label9, "Label9")
        Me.Label9.Name = "Label9"
        Me.HelpProvider1.SetShowHelp(Me.Label9, CType(resources.GetObject("Label9.ShowHelp"), Boolean))
        '
        'Label3
        '
        resources.ApplyResources(Me.Label3, "Label3")
        Me.Label3.Name = "Label3"
        Me.HelpProvider1.SetShowHelp(Me.Label3, CType(resources.GetObject("Label3.ShowHelp"), Boolean))
        '
        'txtPass1
        '
        resources.ApplyResources(Me.txtPass1, "txtPass1")
        Me.txtPass1.Name = "txtPass1"
        Me.HelpProvider1.SetShowHelp(Me.txtPass1, CType(resources.GetObject("txtPass1.ShowHelp"), Boolean))
        '
        'btnUploadImage
        '
        resources.ApplyResources(Me.btnUploadImage, "btnUploadImage")
        Me.btnUploadImage.Name = "btnUploadImage"
        Me.HelpProvider1.SetShowHelp(Me.btnUploadImage, CType(resources.GetObject("btnUploadImage.ShowHelp"), Boolean))
        Me.ToolTip1.SetToolTip(Me.btnUploadImage, resources.GetString("btnUploadImage.ToolTip"))
        Me.btnUploadImage.UseVisualStyleBackColor = True
        '
        'btnCAM
        '
        resources.ApplyResources(Me.btnCAM, "btnCAM")
        Me.btnCAM.Name = "btnCAM"
        Me.HelpProvider1.SetShowHelp(Me.btnCAM, CType(resources.GetObject("btnCAM.ShowHelp"), Boolean))
        Me.ToolTip1.SetToolTip(Me.btnCAM, resources.GetString("btnCAM.ToolTip"))
        Me.btnCAM.UseVisualStyleBackColor = True
        '
        'txtPriority_ID
        '
        resources.ApplyResources(Me.txtPriority_ID, "txtPriority_ID")
        Me.txtPriority_ID.Name = "txtPriority_ID"
        Me.HelpProvider1.SetShowHelp(Me.txtPriority_ID, CType(resources.GetObject("txtPriority_ID.ShowHelp"), Boolean))
        '
        'Label5
        '
        resources.ApplyResources(Me.Label5, "Label5")
        Me.Label5.Name = "Label5"
        Me.HelpProvider1.SetShowHelp(Me.Label5, CType(resources.GetObject("Label5.ShowHelp"), Boolean))
        '
        'Label24
        '
        resources.ApplyResources(Me.Label24, "Label24")
        Me.Label24.Name = "Label24"
        Me.HelpProvider1.SetShowHelp(Me.Label24, CType(resources.GetObject("Label24.ShowHelp"), Boolean))
        '
        'Label23
        '
        resources.ApplyResources(Me.Label23, "Label23")
        Me.Label23.Name = "Label23"
        Me.HelpProvider1.SetShowHelp(Me.Label23, CType(resources.GetObject("Label23.ShowHelp"), Boolean))
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.txtMemo)
        resources.ApplyResources(Me.GroupBox4, "GroupBox4")
        Me.GroupBox4.Name = "GroupBox4"
        Me.HelpProvider1.SetShowHelp(Me.GroupBox4, CType(resources.GetObject("GroupBox4.ShowHelp"), Boolean))
        Me.GroupBox4.TabStop = False
        '
        'txtMemo
        '
        resources.ApplyResources(Me.txtMemo, "txtMemo")
        Me.txtMemo.Name = "txtMemo"
        Me.HelpProvider1.SetShowHelp(Me.txtMemo, CType(resources.GetObject("txtMemo.ShowHelp"), Boolean))
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.Label21)
        Me.GroupBox3.Controls.Add(Me.Label17)
        Me.GroupBox3.Controls.Add(Me.Label18)
        Me.GroupBox3.Controls.Add(Me.txtContact_Emergent)
        Me.GroupBox3.Controls.Add(Me.txtPhoneContact)
        Me.GroupBox3.Controls.Add(Me.txtAreaCodeContact)
        resources.ApplyResources(Me.GroupBox3, "GroupBox3")
        Me.GroupBox3.Name = "GroupBox3"
        Me.HelpProvider1.SetShowHelp(Me.GroupBox3, CType(resources.GetObject("GroupBox3.ShowHelp"), Boolean))
        Me.GroupBox3.TabStop = False
        '
        'Label21
        '
        resources.ApplyResources(Me.Label21, "Label21")
        Me.Label21.Name = "Label21"
        Me.HelpProvider1.SetShowHelp(Me.Label21, CType(resources.GetObject("Label21.ShowHelp"), Boolean))
        '
        'Label17
        '
        resources.ApplyResources(Me.Label17, "Label17")
        Me.Label17.Name = "Label17"
        Me.HelpProvider1.SetShowHelp(Me.Label17, CType(resources.GetObject("Label17.ShowHelp"), Boolean))
        '
        'Label18
        '
        resources.ApplyResources(Me.Label18, "Label18")
        Me.Label18.Name = "Label18"
        Me.HelpProvider1.SetShowHelp(Me.Label18, CType(resources.GetObject("Label18.ShowHelp"), Boolean))
        '
        'txtContact_Emergent
        '
        resources.ApplyResources(Me.txtContact_Emergent, "txtContact_Emergent")
        Me.txtContact_Emergent.Name = "txtContact_Emergent"
        Me.HelpProvider1.SetShowHelp(Me.txtContact_Emergent, CType(resources.GetObject("txtContact_Emergent.ShowHelp"), Boolean))
        '
        'txtPhoneContact
        '
        resources.ApplyResources(Me.txtPhoneContact, "txtPhoneContact")
        Me.txtPhoneContact.Name = "txtPhoneContact"
        Me.HelpProvider1.SetShowHelp(Me.txtPhoneContact, CType(resources.GetObject("txtPhoneContact.ShowHelp"), Boolean))
        '
        'txtAreaCodeContact
        '
        resources.ApplyResources(Me.txtAreaCodeContact, "txtAreaCodeContact")
        Me.txtAreaCodeContact.Name = "txtAreaCodeContact"
        Me.HelpProvider1.SetShowHelp(Me.txtAreaCodeContact, CType(resources.GetObject("txtAreaCodeContact.ShowHelp"), Boolean))
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.Label20)
        Me.GroupBox2.Controls.Add(Me.Label6)
        Me.GroupBox2.Controls.Add(Me.Label11)
        Me.GroupBox2.Controls.Add(Me.txtPhoneHome)
        Me.GroupBox2.Controls.Add(Me.txtPhoneMobile)
        Me.GroupBox2.Controls.Add(Me.txtAreaCodeHome)
        Me.GroupBox2.Controls.Add(Me.txtAreaCodeMobile)
        Me.GroupBox2.Controls.Add(Me.txtAddress_C)
        Me.GroupBox2.Controls.Add(Me.txtZipCode_C)
        Me.GroupBox2.Controls.Add(Me.txtAddress_P)
        Me.GroupBox2.Controls.Add(Me.txtZipCode_P)
        Me.GroupBox2.Controls.Add(Me.txtEmail)
        Me.GroupBox2.Controls.Add(Me.Label10)
        Me.GroupBox2.Controls.Add(Me.btnCopyAddress)
        Me.GroupBox2.Controls.Add(Me.Label13)
        Me.GroupBox2.Controls.Add(Me.Label14)
        Me.GroupBox2.Controls.Add(Me.Label12)
        Me.GroupBox2.Controls.Add(Me.Label16)
        Me.GroupBox2.Controls.Add(Me.Label15)
        resources.ApplyResources(Me.GroupBox2, "GroupBox2")
        Me.GroupBox2.Name = "GroupBox2"
        Me.HelpProvider1.SetShowHelp(Me.GroupBox2, CType(resources.GetObject("GroupBox2.ShowHelp"), Boolean))
        Me.GroupBox2.TabStop = False
        '
        'Label20
        '
        resources.ApplyResources(Me.Label20, "Label20")
        Me.Label20.Name = "Label20"
        Me.HelpProvider1.SetShowHelp(Me.Label20, CType(resources.GetObject("Label20.ShowHelp"), Boolean))
        '
        'Label6
        '
        resources.ApplyResources(Me.Label6, "Label6")
        Me.Label6.Name = "Label6"
        Me.HelpProvider1.SetShowHelp(Me.Label6, CType(resources.GetObject("Label6.ShowHelp"), Boolean))
        '
        'Label11
        '
        resources.ApplyResources(Me.Label11, "Label11")
        Me.Label11.Name = "Label11"
        Me.HelpProvider1.SetShowHelp(Me.Label11, CType(resources.GetObject("Label11.ShowHelp"), Boolean))
        '
        'txtPhoneHome
        '
        resources.ApplyResources(Me.txtPhoneHome, "txtPhoneHome")
        Me.txtPhoneHome.Name = "txtPhoneHome"
        Me.HelpProvider1.SetShowHelp(Me.txtPhoneHome, CType(resources.GetObject("txtPhoneHome.ShowHelp"), Boolean))
        '
        'txtPhoneMobile
        '
        resources.ApplyResources(Me.txtPhoneMobile, "txtPhoneMobile")
        Me.txtPhoneMobile.Name = "txtPhoneMobile"
        Me.HelpProvider1.SetShowHelp(Me.txtPhoneMobile, CType(resources.GetObject("txtPhoneMobile.ShowHelp"), Boolean))
        '
        'txtAreaCodeHome
        '
        resources.ApplyResources(Me.txtAreaCodeHome, "txtAreaCodeHome")
        Me.txtAreaCodeHome.Name = "txtAreaCodeHome"
        Me.HelpProvider1.SetShowHelp(Me.txtAreaCodeHome, CType(resources.GetObject("txtAreaCodeHome.ShowHelp"), Boolean))
        '
        'txtAreaCodeMobile
        '
        resources.ApplyResources(Me.txtAreaCodeMobile, "txtAreaCodeMobile")
        Me.txtAreaCodeMobile.Name = "txtAreaCodeMobile"
        Me.HelpProvider1.SetShowHelp(Me.txtAreaCodeMobile, CType(resources.GetObject("txtAreaCodeMobile.ShowHelp"), Boolean))
        '
        'txtAddress_C
        '
        resources.ApplyResources(Me.txtAddress_C, "txtAddress_C")
        Me.txtAddress_C.Name = "txtAddress_C"
        Me.HelpProvider1.SetShowHelp(Me.txtAddress_C, CType(resources.GetObject("txtAddress_C.ShowHelp"), Boolean))
        '
        'txtZipCode_C
        '
        resources.ApplyResources(Me.txtZipCode_C, "txtZipCode_C")
        Me.txtZipCode_C.Name = "txtZipCode_C"
        Me.HelpProvider1.SetShowHelp(Me.txtZipCode_C, CType(resources.GetObject("txtZipCode_C.ShowHelp"), Boolean))
        '
        'txtAddress_P
        '
        resources.ApplyResources(Me.txtAddress_P, "txtAddress_P")
        Me.txtAddress_P.Name = "txtAddress_P"
        Me.HelpProvider1.SetShowHelp(Me.txtAddress_P, CType(resources.GetObject("txtAddress_P.ShowHelp"), Boolean))
        '
        'txtZipCode_P
        '
        resources.ApplyResources(Me.txtZipCode_P, "txtZipCode_P")
        Me.txtZipCode_P.Name = "txtZipCode_P"
        Me.HelpProvider1.SetShowHelp(Me.txtZipCode_P, CType(resources.GetObject("txtZipCode_P.ShowHelp"), Boolean))
        '
        'txtEmail
        '
        resources.ApplyResources(Me.txtEmail, "txtEmail")
        Me.txtEmail.Name = "txtEmail"
        Me.HelpProvider1.SetShowHelp(Me.txtEmail, CType(resources.GetObject("txtEmail.ShowHelp"), Boolean))
        '
        'Label10
        '
        resources.ApplyResources(Me.Label10, "Label10")
        Me.Label10.Name = "Label10"
        Me.HelpProvider1.SetShowHelp(Me.Label10, CType(resources.GetObject("Label10.ShowHelp"), Boolean))
        '
        'btnCopyAddress
        '
        resources.ApplyResources(Me.btnCopyAddress, "btnCopyAddress")
        Me.btnCopyAddress.Name = "btnCopyAddress"
        Me.HelpProvider1.SetShowHelp(Me.btnCopyAddress, CType(resources.GetObject("btnCopyAddress.ShowHelp"), Boolean))
        Me.btnCopyAddress.UseVisualStyleBackColor = True
        '
        'Label13
        '
        resources.ApplyResources(Me.Label13, "Label13")
        Me.Label13.Name = "Label13"
        Me.HelpProvider1.SetShowHelp(Me.Label13, CType(resources.GetObject("Label13.ShowHelp"), Boolean))
        '
        'Label14
        '
        resources.ApplyResources(Me.Label14, "Label14")
        Me.Label14.Name = "Label14"
        Me.HelpProvider1.SetShowHelp(Me.Label14, CType(resources.GetObject("Label14.ShowHelp"), Boolean))
        '
        'Label12
        '
        resources.ApplyResources(Me.Label12, "Label12")
        Me.Label12.Name = "Label12"
        Me.HelpProvider1.SetShowHelp(Me.Label12, CType(resources.GetObject("Label12.ShowHelp"), Boolean))
        '
        'Label16
        '
        resources.ApplyResources(Me.Label16, "Label16")
        Me.Label16.Name = "Label16"
        Me.HelpProvider1.SetShowHelp(Me.Label16, CType(resources.GetObject("Label16.ShowHelp"), Boolean))
        '
        'Label15
        '
        resources.ApplyResources(Me.Label15, "Label15")
        Me.Label15.Name = "Label15"
        Me.HelpProvider1.SetShowHelp(Me.Label15, CType(resources.GetObject("Label15.ShowHelp"), Boolean))
        '
        'pnlMenu
        '
        Me.pnlMenu.Controls.Add(Me.TableLayoutPanel2)
        resources.ApplyResources(Me.pnlMenu, "pnlMenu")
        Me.pnlMenu.Name = "pnlMenu"
        Me.HelpProvider1.SetShowHelp(Me.pnlMenu, CType(resources.GetObject("pnlMenu.ShowHelp"), Boolean))
        '
        'TableLayoutPanel2
        '
        resources.ApplyResources(Me.TableLayoutPanel2, "TableLayoutPanel2")
        Me.TableLayoutPanel2.Controls.Add(Me.Label2, 0, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.txtEmpID, 1, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.btnCancel, 6, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.btnSave, 5, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.Label22, 2, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.txtEmpCode, 3, 0)
        Me.TableLayoutPanel2.Name = "TableLayoutPanel2"
        Me.HelpProvider1.SetShowHelp(Me.TableLayoutPanel2, CType(resources.GetObject("TableLayoutPanel2.ShowHelp"), Boolean))
        '
        'Label2
        '
        resources.ApplyResources(Me.Label2, "Label2")
        Me.Label2.Name = "Label2"
        Me.HelpProvider1.SetShowHelp(Me.Label2, CType(resources.GetObject("Label2.ShowHelp"), Boolean))
        '
        'btnCancel
        '
        resources.ApplyResources(Me.btnCancel, "btnCancel")
        Me.btnCancel.Name = "btnCancel"
        Me.HelpProvider1.SetShowHelp(Me.btnCancel, CType(resources.GetObject("btnCancel.ShowHelp"), Boolean))
        Me.btnCancel.UseVisualStyleBackColor = True
        '
        'btnSave
        '
        resources.ApplyResources(Me.btnSave, "btnSave")
        Me.btnSave.Name = "btnSave"
        Me.HelpProvider1.SetShowHelp(Me.btnSave, CType(resources.GetObject("btnSave.ShowHelp"), Boolean))
        Me.btnSave.UseVisualStyleBackColor = True
        '
        'Label22
        '
        resources.ApplyResources(Me.Label22, "Label22")
        Me.Label22.Name = "Label22"
        Me.HelpProvider1.SetShowHelp(Me.Label22, CType(resources.GetObject("Label22.ShowHelp"), Boolean))
        '
        'txtEmpCode
        '
        resources.ApplyResources(Me.txtEmpCode, "txtEmpCode")
        Me.txtEmpCode.Name = "txtEmpCode"
        Me.HelpProvider1.SetShowHelp(Me.txtEmpCode, CType(resources.GetObject("txtEmpCode.ShowHelp"), Boolean))
        Me.txtEmpCode.Tag = ""
        '
        'Splitter1
        '
        resources.ApplyResources(Me.Splitter1, "Splitter1")
        Me.Splitter1.Name = "Splitter1"
        Me.HelpProvider1.SetShowHelp(Me.Splitter1, CType(resources.GetObject("Splitter1.ShowHelp"), Boolean))
        Me.Splitter1.TabStop = False
        '
        'BindingNav
        '
        Me.BindingNav.AddNewItem = Nothing
        Me.BindingNav.BindingSource = Me.bsEmps
        Me.BindingNav.CountItem = Me.BindingNavigatorCountItem
        Me.BindingNav.DeleteItem = Nothing
        Me.BindingNav.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.BindingNav.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.BindingNavigatorAddNewItem, Me.BindingNavigatorDeleteItem})
        resources.ApplyResources(Me.BindingNav, "BindingNav")
        Me.BindingNav.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.BindingNav.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.BindingNav.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.BindingNav.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.BindingNav.Name = "BindingNav"
        Me.BindingNav.PositionItem = Me.BindingNavigatorPositionItem
        Me.HelpProvider1.SetShowHelp(Me.BindingNav, CType(resources.GetObject("BindingNav.ShowHelp"), Boolean))
        '
        'bsEmps
        '
        '
        'BindingNavigatorCountItem
        '
        Me.BindingNavigatorCountItem.Name = "BindingNavigatorCountItem"
        resources.ApplyResources(Me.BindingNavigatorCountItem, "BindingNavigatorCountItem")
        '
        'BindingNavigatorMoveFirstItem
        '
        Me.BindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        resources.ApplyResources(Me.BindingNavigatorMoveFirstItem, "BindingNavigatorMoveFirstItem")
        Me.BindingNavigatorMoveFirstItem.Name = "BindingNavigatorMoveFirstItem"
        '
        'BindingNavigatorMovePreviousItem
        '
        Me.BindingNavigatorMovePreviousItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        resources.ApplyResources(Me.BindingNavigatorMovePreviousItem, "BindingNavigatorMovePreviousItem")
        Me.BindingNavigatorMovePreviousItem.Name = "BindingNavigatorMovePreviousItem"
        '
        'BindingNavigatorSeparator
        '
        Me.BindingNavigatorSeparator.Name = "BindingNavigatorSeparator"
        resources.ApplyResources(Me.BindingNavigatorSeparator, "BindingNavigatorSeparator")
        '
        'BindingNavigatorPositionItem
        '
        resources.ApplyResources(Me.BindingNavigatorPositionItem, "BindingNavigatorPositionItem")
        Me.BindingNavigatorPositionItem.Name = "BindingNavigatorPositionItem"
        '
        'BindingNavigatorSeparator1
        '
        Me.BindingNavigatorSeparator1.Name = "BindingNavigatorSeparator1"
        resources.ApplyResources(Me.BindingNavigatorSeparator1, "BindingNavigatorSeparator1")
        '
        'BindingNavigatorMoveNextItem
        '
        Me.BindingNavigatorMoveNextItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        resources.ApplyResources(Me.BindingNavigatorMoveNextItem, "BindingNavigatorMoveNextItem")
        Me.BindingNavigatorMoveNextItem.Name = "BindingNavigatorMoveNextItem"
        '
        'BindingNavigatorMoveLastItem
        '
        Me.BindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        resources.ApplyResources(Me.BindingNavigatorMoveLastItem, "BindingNavigatorMoveLastItem")
        Me.BindingNavigatorMoveLastItem.Name = "BindingNavigatorMoveLastItem"
        '
        'BindingNavigatorSeparator2
        '
        Me.BindingNavigatorSeparator2.Name = "BindingNavigatorSeparator2"
        resources.ApplyResources(Me.BindingNavigatorSeparator2, "BindingNavigatorSeparator2")
        '
        'BindingNavigatorAddNewItem
        '
        Me.BindingNavigatorAddNewItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        resources.ApplyResources(Me.BindingNavigatorAddNewItem, "BindingNavigatorAddNewItem")
        Me.BindingNavigatorAddNewItem.Name = "BindingNavigatorAddNewItem"
        '
        'BindingNavigatorDeleteItem
        '
        Me.BindingNavigatorDeleteItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        resources.ApplyResources(Me.BindingNavigatorDeleteItem, "BindingNavigatorDeleteItem")
        Me.BindingNavigatorDeleteItem.Name = "BindingNavigatorDeleteItem"
        '
        '_EmpAccountMaintain_Toolbars_Dock_Area_Left
        '
        Me._EmpAccountMaintain_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._EmpAccountMaintain_Toolbars_Dock_Area_Left.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._EmpAccountMaintain_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._EmpAccountMaintain_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._EmpAccountMaintain_Toolbars_Dock_Area_Left, "_EmpAccountMaintain_Toolbars_Dock_Area_Left")
        Me._EmpAccountMaintain_Toolbars_Dock_Area_Left.Name = "_EmpAccountMaintain_Toolbars_Dock_Area_Left"
        Me.HelpProvider1.SetShowHelp(Me._EmpAccountMaintain_Toolbars_Dock_Area_Left, CType(resources.GetObject("_EmpAccountMaintain_Toolbars_Dock_Area_Left.ShowHelp"), Boolean))
        Me._EmpAccountMaintain_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'UltraToolbarsManager1
        '
        resources.ApplyResources(Appearance2.FontData, "Appearance2.FontData")
        resources.ApplyResources(Appearance2, "Appearance2")
        Appearance2.ForceApplyResources = "FontData|"
        Me.UltraToolbarsManager1.Appearance = Appearance2
        Me.UltraToolbarsManager1.DesignerFlags = 1
        Me.UltraToolbarsManager1.DockWithinContainer = Me
        Me.UltraToolbarsManager1.DockWithinContainerBaseType = GetType(System.Windows.Forms.Form)
        Me.UltraToolbarsManager1.MenuAnimationStyle = Infragistics.Win.UltraWinToolbars.MenuAnimationStyle.Random
        Me.UltraToolbarsManager1.Style = Infragistics.Win.UltraWinToolbars.ToolbarStyle.Office2007
        UltraToolbar1.DockedColumn = 0
        UltraToolbar1.DockedRow = 0
        UltraToolbar1.IsMainMenuBar = True
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1})
        resources.ApplyResources(UltraToolbar1, "UltraToolbar1")
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
        Appearance3.Image = Global.Clinic13.My.Resources.Resources.PurpleSquare
        resources.ApplyResources(Appearance3.FontData, "Appearance3.FontData")
        resources.ApplyResources(Appearance3, "Appearance3")
        Appearance3.ForceApplyResources = "FontData|"
        ButtonTool2.SharedPropsInternal.AppearancesSmall.Appearance = Appearance3
        resources.ApplyResources(ButtonTool2.SharedPropsInternal, "ButtonTool2.SharedPropsInternal")
        ButtonTool2.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool2.ForceApplyResources = "SharedPropsInternal"
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool2})
        '
        '_EmpAccountMaintain_Toolbars_Dock_Area_Right
        '
        Me._EmpAccountMaintain_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._EmpAccountMaintain_Toolbars_Dock_Area_Right.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._EmpAccountMaintain_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._EmpAccountMaintain_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._EmpAccountMaintain_Toolbars_Dock_Area_Right, "_EmpAccountMaintain_Toolbars_Dock_Area_Right")
        Me._EmpAccountMaintain_Toolbars_Dock_Area_Right.Name = "_EmpAccountMaintain_Toolbars_Dock_Area_Right"
        Me.HelpProvider1.SetShowHelp(Me._EmpAccountMaintain_Toolbars_Dock_Area_Right, CType(resources.GetObject("_EmpAccountMaintain_Toolbars_Dock_Area_Right.ShowHelp"), Boolean))
        Me._EmpAccountMaintain_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_EmpAccountMaintain_Toolbars_Dock_Area_Top
        '
        Me._EmpAccountMaintain_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._EmpAccountMaintain_Toolbars_Dock_Area_Top.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._EmpAccountMaintain_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._EmpAccountMaintain_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._EmpAccountMaintain_Toolbars_Dock_Area_Top, "_EmpAccountMaintain_Toolbars_Dock_Area_Top")
        Me._EmpAccountMaintain_Toolbars_Dock_Area_Top.Name = "_EmpAccountMaintain_Toolbars_Dock_Area_Top"
        Me.HelpProvider1.SetShowHelp(Me._EmpAccountMaintain_Toolbars_Dock_Area_Top, CType(resources.GetObject("_EmpAccountMaintain_Toolbars_Dock_Area_Top.ShowHelp"), Boolean))
        Me._EmpAccountMaintain_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_EmpAccountMaintain_Toolbars_Dock_Area_Bottom
        '
        Me._EmpAccountMaintain_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._EmpAccountMaintain_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._EmpAccountMaintain_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._EmpAccountMaintain_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._EmpAccountMaintain_Toolbars_Dock_Area_Bottom, "_EmpAccountMaintain_Toolbars_Dock_Area_Bottom")
        Me._EmpAccountMaintain_Toolbars_Dock_Area_Bottom.Name = "_EmpAccountMaintain_Toolbars_Dock_Area_Bottom"
        Me.HelpProvider1.SetShowHelp(Me._EmpAccountMaintain_Toolbars_Dock_Area_Bottom, CType(resources.GetObject("_EmpAccountMaintain_Toolbars_Dock_Area_Bottom.ShowHelp"), Boolean))
        Me._EmpAccountMaintain_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'UltraButton2
        '
        resources.ApplyResources(Me.UltraButton2, "UltraButton2")
        Me.UltraButton2.Name = "UltraButton2"
        Me.HelpProvider1.SetShowHelp(Me.UltraButton2, CType(resources.GetObject("UltraButton2.ShowHelp"), Boolean))
        '
        'ImageLibrary
        '
        Me.ImageLibrary.ImageStream = CType(resources.GetObject("ImageLibrary.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.ImageLibrary.TransparentColor = System.Drawing.Color.Transparent
        Me.ImageLibrary.Images.SetKeyName(0, "no_picture")
        '
        'ErrorProvider1
        '
        Me.ErrorProvider1.ContainerControl = Me
        '
        'bwInitLoad
        '
        '
        'bwUpdate
        '
        '
        'pnlUserAccounts
        '
        Me.pnlUserAccounts.Controls.Add(Me.pnlContent)
        Me.pnlUserAccounts.Controls.Add(Me.UltraSplitter1)
        Me.pnlUserAccounts.Controls.Add(Me.Panel2)
        resources.ApplyResources(Me.pnlUserAccounts, "pnlUserAccounts")
        Me.pnlUserAccounts.Name = "pnlUserAccounts"
        '
        'UltraSplitter1
        '
        resources.ApplyResources(Me.UltraSplitter1, "UltraSplitter1")
        Me.UltraSplitter1.Name = "UltraSplitter1"
        Me.UltraSplitter1.RestoreExtent = 0
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.pnlEmpAccounts)
        Me.Panel2.Controls.Add(Me.BindingNav)
        resources.ApplyResources(Me.Panel2, "Panel2")
        Me.Panel2.Name = "Panel2"
        '
        'UltraSplitter2
        '
        resources.ApplyResources(Me.UltraSplitter2, "UltraSplitter2")
        Me.UltraSplitter2.Name = "UltraSplitter2"
        Me.UltraSplitter2.RestoreExtent = 0
        '
        'GroupBox6
        '
        Me.GroupBox6.Controls.Add(Me.Panel3)
        Me.GroupBox6.Controls.Add(Me.UltraSplitter3)
        Me.GroupBox6.Controls.Add(Me.grdPosition)
        Me.GroupBox6.Controls.Add(Me.UltraLabel1)
        resources.ApplyResources(Me.GroupBox6, "GroupBox6")
        Me.GroupBox6.Name = "GroupBox6"
        Me.GroupBox6.TabStop = False
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.UltraButton2)
        Me.Panel3.Controls.Add(Me.btnAddAccountToPosition)
        resources.ApplyResources(Me.Panel3, "Panel3")
        Me.Panel3.Name = "Panel3"
        '
        'btnAddAccountToPosition
        '
        resources.ApplyResources(Me.btnAddAccountToPosition, "btnAddAccountToPosition")
        Me.btnAddAccountToPosition.Name = "btnAddAccountToPosition"
        '
        'UltraSplitter3
        '
        Me.UltraSplitter3.BackColor = System.Drawing.SystemColors.Control
        resources.ApplyResources(Me.UltraSplitter3, "UltraSplitter3")
        Me.UltraSplitter3.Name = "UltraSplitter3"
        Me.UltraSplitter3.RestoreExtent = 304
        '
        'grdPosition
        '
        Me.grdPosition.DataSource = Me.dsPosition
        Appearance7.BackColor = System.Drawing.SystemColors.Window
        Appearance7.BorderColor = System.Drawing.SystemColors.InactiveCaption
        resources.ApplyResources(Appearance7.FontData, "Appearance7.FontData")
        resources.ApplyResources(Appearance7, "Appearance7")
        Appearance7.ForceApplyResources = "FontData|"
        Me.grdPosition.DisplayLayout.Appearance = Appearance7
        resources.ApplyResources(UltraGridColumn3.Header, "UltraGridColumn3.Header")
        UltraGridColumn3.Header.VisiblePosition = 0
        UltraGridColumn3.Width = 25
        UltraGridColumn3.ForceApplyResources = "Header"
        resources.ApplyResources(UltraGridColumn4.Header, "UltraGridColumn4.Header")
        UltraGridColumn4.Header.VisiblePosition = 1
        UltraGridColumn4.ForceApplyResources = "Header"
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn3, UltraGridColumn4})
        Me.grdPosition.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Me.grdPosition.DisplayLayout.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Me.grdPosition.DisplayLayout.CaptionVisible = Infragistics.Win.DefaultableBoolean.[False]
        Appearance8.BackColor = System.Drawing.SystemColors.ActiveBorder
        Appearance8.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance8.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance8.BorderColor = System.Drawing.SystemColors.Window
        resources.ApplyResources(Appearance8.FontData, "Appearance8.FontData")
        resources.ApplyResources(Appearance8, "Appearance8")
        Appearance8.ForceApplyResources = "FontData|"
        Me.grdPosition.DisplayLayout.GroupByBox.Appearance = Appearance8
        Appearance10.ForeColor = System.Drawing.SystemColors.GrayText
        resources.ApplyResources(Appearance10.FontData, "Appearance10.FontData")
        resources.ApplyResources(Appearance10, "Appearance10")
        Appearance10.ForceApplyResources = "FontData|"
        Me.grdPosition.DisplayLayout.GroupByBox.BandLabelAppearance = Appearance10
        Me.grdPosition.DisplayLayout.GroupByBox.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Appearance9.BackColor = System.Drawing.SystemColors.ControlLightLight
        Appearance9.BackColor2 = System.Drawing.SystemColors.Control
        Appearance9.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance9.ForeColor = System.Drawing.SystemColors.GrayText
        resources.ApplyResources(Appearance9.FontData, "Appearance9.FontData")
        resources.ApplyResources(Appearance9, "Appearance9")
        Appearance9.ForceApplyResources = "FontData|"
        Me.grdPosition.DisplayLayout.GroupByBox.PromptAppearance = Appearance9
        Appearance13.BackColor = System.Drawing.SystemColors.Window
        Appearance13.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Appearance13.FontData, "Appearance13.FontData")
        resources.ApplyResources(Appearance13, "Appearance13")
        Appearance13.ForceApplyResources = "FontData|"
        Me.grdPosition.DisplayLayout.Override.ActiveCellAppearance = Appearance13
        Appearance16.BackColor = System.Drawing.SystemColors.Highlight
        Appearance16.ForeColor = System.Drawing.SystemColors.HighlightText
        resources.ApplyResources(Appearance16.FontData, "Appearance16.FontData")
        resources.ApplyResources(Appearance16, "Appearance16")
        Appearance16.ForceApplyResources = "FontData|"
        Me.grdPosition.DisplayLayout.Override.ActiveRowAppearance = Appearance16
        Me.grdPosition.DisplayLayout.Override.AllowAddNew = Infragistics.Win.UltraWinGrid.AllowAddNew.No
        Me.grdPosition.DisplayLayout.Override.AllowDelete = Infragistics.Win.DefaultableBoolean.[False]
        Me.grdPosition.DisplayLayout.Override.AllowUpdate = Infragistics.Win.DefaultableBoolean.[False]
        Me.grdPosition.DisplayLayout.Override.BorderStyleCell = Infragistics.Win.UIElementBorderStyle.Dotted
        Me.grdPosition.DisplayLayout.Override.BorderStyleRow = Infragistics.Win.UIElementBorderStyle.Dotted
        Appearance18.BackColor = System.Drawing.SystemColors.Window
        resources.ApplyResources(Appearance18.FontData, "Appearance18.FontData")
        resources.ApplyResources(Appearance18, "Appearance18")
        Appearance18.ForceApplyResources = "FontData|"
        Me.grdPosition.DisplayLayout.Override.CardAreaAppearance = Appearance18
        Appearance14.BorderColor = System.Drawing.Color.Silver
        Appearance14.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter
        resources.ApplyResources(Appearance14.FontData, "Appearance14.FontData")
        resources.ApplyResources(Appearance14, "Appearance14")
        Appearance14.ForceApplyResources = "FontData|"
        Me.grdPosition.DisplayLayout.Override.CellAppearance = Appearance14
        Me.grdPosition.DisplayLayout.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        Me.grdPosition.DisplayLayout.Override.CellPadding = 0
        Me.grdPosition.DisplayLayout.Override.ColumnAutoSizeMode = Infragistics.Win.UltraWinGrid.ColumnAutoSizeMode.AllRowsInBand
        Appearance12.BackColor = System.Drawing.SystemColors.Control
        Appearance12.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance12.BackGradientAlignment = Infragistics.Win.GradientAlignment.Element
        Appearance12.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance12.BorderColor = System.Drawing.SystemColors.Window
        resources.ApplyResources(Appearance12.FontData, "Appearance12.FontData")
        resources.ApplyResources(Appearance12, "Appearance12")
        Appearance12.ForceApplyResources = "FontData|"
        Me.grdPosition.DisplayLayout.Override.GroupByRowAppearance = Appearance12
        resources.ApplyResources(Appearance11, "Appearance11")
        resources.ApplyResources(Appearance11.FontData, "Appearance11.FontData")
        Appearance11.ForceApplyResources = "FontData|"
        Me.grdPosition.DisplayLayout.Override.HeaderAppearance = Appearance11
        Me.grdPosition.DisplayLayout.Override.HeaderClickAction = Infragistics.Win.UltraWinGrid.HeaderClickAction.SortMulti
        Me.grdPosition.DisplayLayout.Override.HeaderStyle = Infragistics.Win.HeaderStyle.WindowsXPCommand
        Appearance17.BackColor = System.Drawing.SystemColors.Window
        Appearance17.BorderColor = System.Drawing.Color.Silver
        resources.ApplyResources(Appearance17.FontData, "Appearance17.FontData")
        resources.ApplyResources(Appearance17, "Appearance17")
        Appearance17.ForceApplyResources = "FontData|"
        Me.grdPosition.DisplayLayout.Override.RowAppearance = Appearance17
        Me.grdPosition.DisplayLayout.Override.SelectTypeCell = Infragistics.Win.UltraWinGrid.SelectType.None
        Me.grdPosition.DisplayLayout.Override.SelectTypeCol = Infragistics.Win.UltraWinGrid.SelectType.None
        Me.grdPosition.DisplayLayout.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
        Appearance15.BackColor = System.Drawing.SystemColors.ControlLight
        resources.ApplyResources(Appearance15.FontData, "Appearance15.FontData")
        resources.ApplyResources(Appearance15, "Appearance15")
        Appearance15.ForceApplyResources = "FontData|"
        Me.grdPosition.DisplayLayout.Override.TemplateAddRowAppearance = Appearance15
        Me.grdPosition.DisplayLayout.ScrollBounds = Infragistics.Win.UltraWinGrid.ScrollBounds.ScrollToFill
        Me.grdPosition.DisplayLayout.ScrollStyle = Infragistics.Win.UltraWinGrid.ScrollStyle.Immediate
        Me.grdPosition.DisplayLayout.TabNavigation = Infragistics.Win.UltraWinGrid.TabNavigation.NextControl
        Me.grdPosition.DisplayLayout.ViewStyle = Infragistics.Win.UltraWinGrid.ViewStyle.SingleBand
        resources.ApplyResources(Me.grdPosition, "grdPosition")
        Me.grdPosition.Name = "grdPosition"
        '
        'dsPosition
        '
        UltraDataColumn1.DataType = GetType(Integer)
        Me.dsPosition.Band.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2})
        '
        'UltraLabel1
        '
        Appearance19.BackColor = System.Drawing.Color.Black
        Appearance19.ForeColor = System.Drawing.Color.Yellow
        resources.ApplyResources(Appearance19.FontData, "Appearance19.FontData")
        resources.ApplyResources(Appearance19, "Appearance19")
        Appearance19.ForceApplyResources = "FontData|"
        Me.UltraLabel1.Appearance = Appearance19
        resources.ApplyResources(Me.UltraLabel1, "UltraLabel1")
        Me.UltraLabel1.Name = "UltraLabel1"
        '
        'EmpAccountMaintain
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Control
        Me.Controls.Add(Me.GroupBox6)
        Me.Controls.Add(Me.UltraSplitter2)
        Me.Controls.Add(Me.pnlUserAccounts)
        Me.Controls.Add(Me.Splitter1)
        Me.Controls.Add(Me._EmpAccountMaintain_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._EmpAccountMaintain_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._EmpAccountMaintain_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me._EmpAccountMaintain_Toolbars_Dock_Area_Top)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.Name = "EmpAccountMaintain"
        Me.HelpProvider1.SetShowHelp(Me, CType(resources.GetObject("$this.ShowHelp"), Boolean))
        Me.ShowIcon = False
        Me.TopMost = True
        Me.pnlEmpAccounts.ResumeLayout(False)
        Me.ExistingAccountsContextMenu.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        CType(Me.chkDisplayDisabledAccounts, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.pnlContent.ResumeLayout(False)
        Me.Panel4.ResumeLayout(False)
        CType(Me.chkTemoraryUse, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.chkExcludeGroupPerformance, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.chkDisabled, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox5.ResumeLayout(False)
        Me.GroupBox5.PerformLayout()
        CType(Me.cbxBoss, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtSalary, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pbxProfile, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox4.ResumeLayout(False)
        Me.GroupBox4.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.pnlMenu.ResumeLayout(False)
        Me.TableLayoutPanel2.ResumeLayout(False)
        Me.TableLayoutPanel2.PerformLayout()
        CType(Me.BindingNav, System.ComponentModel.ISupportInitialize).EndInit()
        Me.BindingNav.ResumeLayout(False)
        Me.BindingNav.PerformLayout()
        CType(Me.bsEmps, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ErrorProvider1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlUserAccounts.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.GroupBox6.ResumeLayout(False)
        Me.Panel3.ResumeLayout(False)
        CType(Me.grdPosition, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsPosition, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents txtEmpID As System.Windows.Forms.TextBox
    Friend WithEvents txtPass As System.Windows.Forms.TextBox
    Friend WithEvents txtEmpName As System.Windows.Forms.TextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents lbxPositions As System.Windows.Forms.ListBox
    Friend WithEvents lbxAvailPositions As System.Windows.Forms.ListBox
    Friend WithEvents btnAddPosition As System.Windows.Forms.Button
    Friend WithEvents btnRemovePosition As System.Windows.Forms.Button
    Friend WithEvents cbxPriority As System.Windows.Forms.ComboBox
    Friend WithEvents pnlEmpAccounts As System.Windows.Forms.Panel
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents lbxAccounts As System.Windows.Forms.ListBox
    Friend WithEvents pnlContent As System.Windows.Forms.Panel
    Friend WithEvents Splitter1 As System.Windows.Forms.Splitter
    Friend WithEvents pnlMenu As System.Windows.Forms.Panel
    Friend WithEvents TableLayoutPanel1 As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents btnAdd As System.Windows.Forms.Button
    Friend WithEvents btnModify As System.Windows.Forms.Button
    Friend WithEvents btnDelete As System.Windows.Forms.Button
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents TableLayoutPanel2 As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents txtPass1 As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents pbxProfile As System.Windows.Forms.PictureBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents btnCAM As System.Windows.Forms.Button
    Friend WithEvents btnUploadImage As System.Windows.Forms.Button
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents txtAddress_C As System.Windows.Forms.TextBox
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents txtEmail As System.Windows.Forms.TextBox
    Friend WithEvents txtAddress_P As System.Windows.Forms.TextBox
    Friend WithEvents txtZipCode_P As System.Windows.Forms.TextBox
    Friend WithEvents txtZipCode_C As System.Windows.Forms.TextBox
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents HelpProvider1 As System.Windows.Forms.HelpProvider
    Friend WithEvents Label18 As System.Windows.Forms.Label
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents txtContact_Emergent As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents Label19 As System.Windows.Forms.Label
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents txtMemo As System.Windows.Forms.TextBox
    Friend WithEvents dtpBirthday As System.Windows.Forms.DateTimePicker
    Friend WithEvents GroupBox5 As System.Windows.Forms.GroupBox
    Friend WithEvents btnCopyAddress As System.Windows.Forms.Button
    Friend WithEvents btnCancel As System.Windows.Forms.Button
    Friend WithEvents btnSave As System.Windows.Forms.Button
    Friend WithEvents BindingNav As System.Windows.Forms.BindingNavigator
    Friend WithEvents BindingNavigatorAddNewItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorCountItem As System.Windows.Forms.ToolStripLabel
    Friend WithEvents BindingNavigatorDeleteItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorMoveFirstItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorMovePreviousItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorSeparator As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents BindingNavigatorPositionItem As System.Windows.Forms.ToolStripTextBox
    Friend WithEvents BindingNavigatorSeparator1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents BindingNavigatorMoveNextItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorMoveLastItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorSeparator2 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents bsEmps As System.Windows.Forms.BindingSource
    Friend WithEvents txtPriority_ID As System.Windows.Forms.TextBox
    Friend WithEvents txtAreaCodeMobile As System.Windows.Forms.TextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents txtPhoneMobile As System.Windows.Forms.TextBox
    Friend WithEvents Label20 As System.Windows.Forms.Label
    Friend WithEvents txtPhoneHome As System.Windows.Forms.TextBox
    Friend WithEvents txtAreaCodeHome As System.Windows.Forms.TextBox
    Friend WithEvents Label21 As System.Windows.Forms.Label
    Friend WithEvents txtPhoneContact As System.Windows.Forms.TextBox
    Friend WithEvents txtAreaCodeContact As System.Windows.Forms.TextBox
    Friend WithEvents ImageLibrary As System.Windows.Forms.ImageList
    Friend WithEvents ErrorProvider1 As System.Windows.Forms.ErrorProvider
    Friend WithEvents ExistingAccountsContextMenu As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents mnuDelete As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents _EmpAccountMaintain_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents _EmpAccountMaintain_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _EmpAccountMaintain_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _EmpAccountMaintain_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents Label22 As System.Windows.Forms.Label
    Friend WithEvents txtEmpCode As System.Windows.Forms.TextBox
    Friend WithEvents Label24 As System.Windows.Forms.Label
    Friend WithEvents Label23 As System.Windows.Forms.Label
    Friend WithEvents txtSalary As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents cbxBoss As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents chkDisabled As Infragistics.Win.UltraWinEditors.UltraCheckEditor
    Friend WithEvents bwInitLoad As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwUpdate As System.ComponentModel.BackgroundWorker
    Friend WithEvents chkExcludeGroupPerformance As Infragistics.Win.UltraWinEditors.UltraCheckEditor
    Friend WithEvents Panel1 As Panel
    Friend WithEvents chkDisplayDisabledAccounts As Infragistics.Win.UltraWinEditors.UltraCheckEditor
    Friend WithEvents lblAccountCount As Label
    Friend WithEvents pnlUserAccounts As Panel
    Friend WithEvents UltraSplitter1 As Infragistics.Win.Misc.UltraSplitter
    Friend WithEvents Panel2 As Panel
    Friend WithEvents GroupBox6 As GroupBox
    Friend WithEvents UltraSplitter2 As Infragistics.Win.Misc.UltraSplitter
    Friend WithEvents grdPosition As UltraGrid
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents dsPosition As UltraDataSource
    Friend WithEvents UltraSplitter3 As Infragistics.Win.Misc.UltraSplitter
    Friend WithEvents Panel3 As Panel
    Friend WithEvents UltraButton2 As Infragistics.Win.Misc.UltraButton
    Friend WithEvents btnAddAccountToPosition As Infragistics.Win.Misc.UltraButton
    Friend WithEvents Panel4 As Panel
    Friend WithEvents chkTemoraryUse As Infragistics.Win.UltraWinEditors.UltraCheckEditor
End Class
