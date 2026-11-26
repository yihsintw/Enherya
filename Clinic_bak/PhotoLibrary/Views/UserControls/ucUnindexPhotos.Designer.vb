<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ucUnindexPhotos
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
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
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ucUnindexPhotos))
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance26 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance25 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ValueListItem1 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem2 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance24 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance18 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance20 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance22 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance27 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance10 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance21 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance23 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance19 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraToolTipInfo1 As Infragistics.Win.UltraWinToolTip.UltraToolTipInfo = New Infragistics.Win.UltraWinToolTip.UltraToolTipInfo("連按兩下, 打開圖檔", Infragistics.Win.ToolTipImage.[Default], Nothing, Infragistics.Win.DefaultableBoolean.[Default])
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim GridBagConstraint1 As Infragistics.Win.Layout.GridBagConstraint = New Infragistics.Win.Layout.GridBagConstraint()
        Dim UltraListViewSubItemColumn1 As Infragistics.Win.UltraWinListView.UltraListViewSubItemColumn = New Infragistics.Win.UltraWinListView.UltraListViewSubItemColumn("DirName")
        Dim UltraListViewSubItemColumn2 As Infragistics.Win.UltraWinListView.UltraListViewSubItemColumn = New Infragistics.Win.UltraWinListView.UltraListViewSubItemColumn("CreateTime")
        Dim UltraListViewSubItemColumn3 As Infragistics.Win.UltraWinListView.UltraListViewSubItemColumn = New Infragistics.Win.UltraWinListView.UltraListViewSubItemColumn("FileSize")
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnFindUnindex = New Infragistics.Win.Misc.UltraButton()
        Me.btnIndex = New Infragistics.Win.Misc.UltraButton()
        Me.bwLoadUnindex = New System.ComponentModel.BackgroundWorker()
        Me.pnlFileProperty = New System.Windows.Forms.Panel()
        Me.pnlDefaultProperties = New System.Windows.Forms.Panel()
        Me.Panel10 = New System.Windows.Forms.Panel()
        Me.dtpPhotoTime = New Infragistics.Win.UltraWinEditors.UltraDateTimeEditor()
        Me.UltraLabel11 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel9 = New System.Windows.Forms.Panel()
        Me.cboPeriod = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel10 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel7 = New System.Windows.Forms.Panel()
        Me.txtDoctor = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraButton1 = New Infragistics.Win.Misc.UltraButton()
        Me.UltraLabel8 = New Infragistics.Win.Misc.UltraLabel()
        Me.pnlCustomer = New System.Windows.Forms.Panel()
        Me.Panel6 = New System.Windows.Forms.Panel()
        Me.dtpBirthday = New Infragistics.Win.UltraWinEditors.UltraDateTimeEditor()
        Me.UltraLabel7 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.txtCustID = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel5 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.txtCustName = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.btnFindCustomer = New Infragistics.Win.Misc.UltraButton()
        Me.UltraLabel6 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel4 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.txtDescription = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel()
        Me.pnlFileName = New System.Windows.Forms.Panel()
        Me.txtName = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.pnlButtons = New System.Windows.Forms.Panel()
        Me.chkSelected = New Infragistics.Win.UltraWinEditors.UltraCheckEditor()
        Me.UltraLabel9 = New Infragistics.Win.Misc.UltraLabel()
        Me.pnlImage = New System.Windows.Forms.Panel()
        Me.pbxSelected = New Infragistics.Win.UltraWinEditors.UltraPictureBox()
        Me.lblSelectedFileName = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraSplitter1 = New Infragistics.Win.Misc.UltraSplitter()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.pnlFileList = New Infragistics.Win.Misc.UltraGridBagLayoutPanel()
        Me.lvFileList = New Infragistics.Win.UltraWinListView.UltraListView()
        Me.pnlMenu = New System.Windows.Forms.Panel()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.lblTotalFiles = New Infragistics.Win.Misc.UltraLabel()
        Me.btnThumbNail = New Infragistics.Win.Misc.UltraButton()
        Me.btnIcon = New Infragistics.Win.Misc.UltraButton()
        Me.btnDetail = New Infragistics.Win.Misc.UltraButton()
        Me.UltraGridBagLayoutManager1 = New Infragistics.Win.Misc.UltraGridBagLayoutManager(Me.components)
        Me.ImageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.UltraToolTipManager1 = New Infragistics.Win.UltraWinToolTip.UltraToolTipManager(Me.components)
        Me.UltraMessageBoxManager1 = New Infragistics.Win.UltraMessageBox.UltraMessageBoxManager(Me.components)
        Me.bwDeleteFile = New System.ComponentModel.BackgroundWorker()
        Me.bwIndexImages = New System.ComponentModel.BackgroundWorker()
        Me.Panel1.SuspendLayout()
        Me.pnlFileProperty.SuspendLayout()
        Me.pnlDefaultProperties.SuspendLayout()
        Me.Panel10.SuspendLayout()
        CType(Me.dtpPhotoTime, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel9.SuspendLayout()
        CType(Me.cboPeriod, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel7.SuspendLayout()
        CType(Me.txtDoctor, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlCustomer.SuspendLayout()
        Me.Panel6.SuspendLayout()
        CType(Me.dtpBirthday, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel5.SuspendLayout()
        CType(Me.txtCustID, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel4.SuspendLayout()
        CType(Me.txtCustName, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        CType(Me.txtDescription, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlFileName.SuspendLayout()
        CType(Me.txtName, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlButtons.SuspendLayout()
        CType(Me.chkSelected, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlImage.SuspendLayout()
        Me.Panel3.SuspendLayout()
        CType(Me.pnlFileList, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlFileList.SuspendLayout()
        CType(Me.lvFileList, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlMenu.SuspendLayout()
        CType(Me.UltraGridBagLayoutManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.btnFindUnindex)
        Me.Panel1.Controls.Add(Me.btnIndex)
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Name = "Panel1"
        '
        'btnFindUnindex
        '
        Appearance1.Image = CType(resources.GetObject("Appearance1.Image"), Object)
        resources.ApplyResources(Appearance1.FontData, "Appearance1.FontData")
        resources.ApplyResources(Appearance1, "Appearance1")
        Appearance1.ForceApplyResources = "FontData|"
        Me.btnFindUnindex.Appearance = Appearance1
        resources.ApplyResources(Me.btnFindUnindex, "btnFindUnindex")
        Me.btnFindUnindex.Name = "btnFindUnindex"
        '
        'btnIndex
        '
        Appearance15.Image = CType(resources.GetObject("Appearance15.Image"), Object)
        resources.ApplyResources(Appearance15.FontData, "Appearance15.FontData")
        resources.ApplyResources(Appearance15, "Appearance15")
        Appearance15.ForceApplyResources = "FontData|"
        Me.btnIndex.Appearance = Appearance15
        resources.ApplyResources(Me.btnIndex, "btnIndex")
        Me.btnIndex.ImageSize = New System.Drawing.Size(32, 32)
        Me.btnIndex.Name = "btnIndex"
        '
        'bwLoadUnindex
        '
        '
        'pnlFileProperty
        '
        Me.pnlFileProperty.Controls.Add(Me.pnlDefaultProperties)
        Me.pnlFileProperty.Controls.Add(Me.pnlImage)
        resources.ApplyResources(Me.pnlFileProperty, "pnlFileProperty")
        Me.pnlFileProperty.Name = "pnlFileProperty"
        '
        'pnlDefaultProperties
        '
        Me.pnlDefaultProperties.Controls.Add(Me.Panel10)
        Me.pnlDefaultProperties.Controls.Add(Me.Panel9)
        Me.pnlDefaultProperties.Controls.Add(Me.Panel7)
        Me.pnlDefaultProperties.Controls.Add(Me.pnlCustomer)
        Me.pnlDefaultProperties.Controls.Add(Me.Panel2)
        Me.pnlDefaultProperties.Controls.Add(Me.pnlFileName)
        Me.pnlDefaultProperties.Controls.Add(Me.pnlButtons)
        resources.ApplyResources(Me.pnlDefaultProperties, "pnlDefaultProperties")
        Me.pnlDefaultProperties.Name = "pnlDefaultProperties"
        '
        'Panel10
        '
        Me.Panel10.Controls.Add(Me.dtpPhotoTime)
        Me.Panel10.Controls.Add(Me.UltraLabel11)
        resources.ApplyResources(Me.Panel10, "Panel10")
        Me.Panel10.Name = "Panel10"
        '
        'dtpPhotoTime
        '
        Appearance26.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
        resources.ApplyResources(Appearance26.FontData, "Appearance26.FontData")
        resources.ApplyResources(Appearance26, "Appearance26")
        Appearance26.ForceApplyResources = "FontData|"
        Me.dtpPhotoTime.Appearance = Appearance26
        resources.ApplyResources(Me.dtpPhotoTime, "dtpPhotoTime")
        Me.dtpPhotoTime.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
        Me.dtpPhotoTime.DateTime = New Date(2015, 1, 25, 0, 0, 0, 0)
        Me.dtpPhotoTime.Name = "dtpPhotoTime"
        Me.dtpPhotoTime.Value = New Date(2015, 1, 25, 0, 0, 0, 0)
        '
        'UltraLabel11
        '
        resources.ApplyResources(Appearance25, "Appearance25")
        resources.ApplyResources(Appearance25.FontData, "Appearance25.FontData")
        Appearance25.ForceApplyResources = "FontData|"
        Me.UltraLabel11.Appearance = Appearance25
        resources.ApplyResources(Me.UltraLabel11, "UltraLabel11")
        Me.UltraLabel11.Name = "UltraLabel11"
        '
        'Panel9
        '
        Me.Panel9.Controls.Add(Me.cboPeriod)
        Me.Panel9.Controls.Add(Me.UltraLabel10)
        resources.ApplyResources(Me.Panel9, "Panel9")
        Me.Panel9.Name = "Panel9"
        '
        'cboPeriod
        '
        resources.ApplyResources(Me.cboPeriod, "cboPeriod")
        Me.cboPeriod.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        ValueListItem1.CheckState = System.Windows.Forms.CheckState.Checked
        ValueListItem1.DataValue = "術前"
        resources.ApplyResources(ValueListItem1, "ValueListItem1")
        ValueListItem1.ForceApplyResources = ""
        ValueListItem2.DataValue = "術後"
        resources.ApplyResources(ValueListItem2, "ValueListItem2")
        ValueListItem2.ForceApplyResources = ""
        Me.cboPeriod.Items.AddRange(New Infragistics.Win.ValueListItem() {ValueListItem1, ValueListItem2})
        Me.cboPeriod.Name = "cboPeriod"
        '
        'UltraLabel10
        '
        resources.ApplyResources(Appearance13, "Appearance13")
        resources.ApplyResources(Appearance13.FontData, "Appearance13.FontData")
        Appearance13.ForceApplyResources = "FontData|"
        Me.UltraLabel10.Appearance = Appearance13
        resources.ApplyResources(Me.UltraLabel10, "UltraLabel10")
        Me.UltraLabel10.Name = "UltraLabel10"
        '
        'Panel7
        '
        Me.Panel7.Controls.Add(Me.txtDoctor)
        Me.Panel7.Controls.Add(Me.UltraButton1)
        Me.Panel7.Controls.Add(Me.UltraLabel8)
        resources.ApplyResources(Me.Panel7, "Panel7")
        Me.Panel7.Name = "Panel7"
        '
        'txtDoctor
        '
        resources.ApplyResources(Me.txtDoctor, "txtDoctor")
        Me.txtDoctor.Name = "txtDoctor"
        Me.txtDoctor.ReadOnly = True
        Me.txtDoctor.TabStop = False
        '
        'UltraButton1
        '
        Appearance24.Image = CType(resources.GetObject("Appearance24.Image"), Object)
        resources.ApplyResources(Appearance24.FontData, "Appearance24.FontData")
        resources.ApplyResources(Appearance24, "Appearance24")
        Appearance24.ForceApplyResources = "FontData|"
        Me.UltraButton1.Appearance = Appearance24
        resources.ApplyResources(Me.UltraButton1, "UltraButton1")
        Me.UltraButton1.Name = "UltraButton1"
        '
        'UltraLabel8
        '
        resources.ApplyResources(Appearance18, "Appearance18")
        resources.ApplyResources(Appearance18.FontData, "Appearance18.FontData")
        Appearance18.ForceApplyResources = "FontData|"
        Me.UltraLabel8.Appearance = Appearance18
        resources.ApplyResources(Me.UltraLabel8, "UltraLabel8")
        Me.UltraLabel8.Name = "UltraLabel8"
        '
        'pnlCustomer
        '
        Me.pnlCustomer.Controls.Add(Me.Panel6)
        Me.pnlCustomer.Controls.Add(Me.Panel5)
        Me.pnlCustomer.Controls.Add(Me.Panel4)
        Me.pnlCustomer.Controls.Add(Me.UltraLabel4)
        resources.ApplyResources(Me.pnlCustomer, "pnlCustomer")
        Me.pnlCustomer.Name = "pnlCustomer"
        '
        'Panel6
        '
        Me.Panel6.Controls.Add(Me.dtpBirthday)
        Me.Panel6.Controls.Add(Me.UltraLabel7)
        resources.ApplyResources(Me.Panel6, "Panel6")
        Me.Panel6.Name = "Panel6"
        '
        'dtpBirthday
        '
        resources.ApplyResources(Me.dtpBirthday, "dtpBirthday")
        Me.dtpBirthday.DateTime = New Date(2015, 1, 25, 0, 0, 0, 0)
        Me.dtpBirthday.Name = "dtpBirthday"
        Me.dtpBirthday.ReadOnly = True
        Me.dtpBirthday.Value = New Date(2015, 1, 25, 0, 0, 0, 0)
        '
        'UltraLabel7
        '
        resources.ApplyResources(Appearance12, "Appearance12")
        resources.ApplyResources(Appearance12.FontData, "Appearance12.FontData")
        Appearance12.ForceApplyResources = "FontData|"
        Me.UltraLabel7.Appearance = Appearance12
        resources.ApplyResources(Me.UltraLabel7, "UltraLabel7")
        Me.UltraLabel7.Name = "UltraLabel7"
        '
        'Panel5
        '
        Me.Panel5.Controls.Add(Me.txtCustID)
        Me.Panel5.Controls.Add(Me.UltraLabel5)
        resources.ApplyResources(Me.Panel5, "Panel5")
        Me.Panel5.Name = "Panel5"
        '
        'txtCustID
        '
        resources.ApplyResources(Me.txtCustID, "txtCustID")
        Me.txtCustID.Name = "txtCustID"
        Me.txtCustID.ReadOnly = True
        Me.txtCustID.TabStop = False
        '
        'UltraLabel5
        '
        resources.ApplyResources(Appearance20, "Appearance20")
        resources.ApplyResources(Appearance20.FontData, "Appearance20.FontData")
        Appearance20.ForceApplyResources = "FontData|"
        Me.UltraLabel5.Appearance = Appearance20
        resources.ApplyResources(Me.UltraLabel5, "UltraLabel5")
        Me.UltraLabel5.Name = "UltraLabel5"
        '
        'Panel4
        '
        Me.Panel4.Controls.Add(Me.txtCustName)
        Me.Panel4.Controls.Add(Me.btnFindCustomer)
        Me.Panel4.Controls.Add(Me.UltraLabel6)
        resources.ApplyResources(Me.Panel4, "Panel4")
        Me.Panel4.Name = "Panel4"
        '
        'txtCustName
        '
        resources.ApplyResources(Me.txtCustName, "txtCustName")
        Me.txtCustName.Name = "txtCustName"
        Me.txtCustName.ReadOnly = True
        Me.txtCustName.TabStop = False
        '
        'btnFindCustomer
        '
        Appearance17.Image = CType(resources.GetObject("Appearance17.Image"), Object)
        resources.ApplyResources(Appearance17.FontData, "Appearance17.FontData")
        resources.ApplyResources(Appearance17, "Appearance17")
        Appearance17.ForceApplyResources = "FontData|"
        Me.btnFindCustomer.Appearance = Appearance17
        resources.ApplyResources(Me.btnFindCustomer, "btnFindCustomer")
        Me.btnFindCustomer.Name = "btnFindCustomer"
        '
        'UltraLabel6
        '
        resources.ApplyResources(Appearance22, "Appearance22")
        resources.ApplyResources(Appearance22.FontData, "Appearance22.FontData")
        Appearance22.ForceApplyResources = "FontData|"
        Me.UltraLabel6.Appearance = Appearance22
        resources.ApplyResources(Me.UltraLabel6, "UltraLabel6")
        Me.UltraLabel6.Name = "UltraLabel6"
        '
        'UltraLabel4
        '
        resources.ApplyResources(Appearance27, "Appearance27")
        resources.ApplyResources(Appearance27.FontData, "Appearance27.FontData")
        Appearance27.ForceApplyResources = "FontData|"
        Me.UltraLabel4.Appearance = Appearance27
        resources.ApplyResources(Me.UltraLabel4, "UltraLabel4")
        Me.UltraLabel4.Name = "UltraLabel4"
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.txtDescription)
        Me.Panel2.Controls.Add(Me.UltraLabel3)
        resources.ApplyResources(Me.Panel2, "Panel2")
        Me.Panel2.Name = "Panel2"
        '
        'txtDescription
        '
        Appearance10.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
        resources.ApplyResources(Appearance10.FontData, "Appearance10.FontData")
        resources.ApplyResources(Appearance10, "Appearance10")
        Appearance10.ForceApplyResources = "FontData|"
        Me.txtDescription.Appearance = Appearance10
        resources.ApplyResources(Me.txtDescription, "txtDescription")
        Me.txtDescription.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
        Me.txtDescription.Name = "txtDescription"
        Me.txtDescription.Scrollbars = System.Windows.Forms.ScrollBars.Vertical
        '
        'UltraLabel3
        '
        resources.ApplyResources(Appearance9, "Appearance9")
        resources.ApplyResources(Appearance9.FontData, "Appearance9.FontData")
        Appearance9.ForceApplyResources = "FontData|"
        Me.UltraLabel3.Appearance = Appearance9
        resources.ApplyResources(Me.UltraLabel3, "UltraLabel3")
        Me.UltraLabel3.Name = "UltraLabel3"
        '
        'pnlFileName
        '
        Me.pnlFileName.Controls.Add(Me.txtName)
        Me.pnlFileName.Controls.Add(Me.UltraLabel1)
        resources.ApplyResources(Me.pnlFileName, "pnlFileName")
        Me.pnlFileName.Name = "pnlFileName"
        '
        'txtName
        '
        Appearance21.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
        resources.ApplyResources(Appearance21.FontData, "Appearance21.FontData")
        resources.ApplyResources(Appearance21, "Appearance21")
        Appearance21.ForceApplyResources = "FontData|"
        Me.txtName.Appearance = Appearance21
        resources.ApplyResources(Me.txtName, "txtName")
        Me.txtName.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
        Me.txtName.Name = "txtName"
        '
        'UltraLabel1
        '
        resources.ApplyResources(Appearance23, "Appearance23")
        resources.ApplyResources(Appearance23.FontData, "Appearance23.FontData")
        Appearance23.ForceApplyResources = "FontData|"
        Me.UltraLabel1.Appearance = Appearance23
        resources.ApplyResources(Me.UltraLabel1, "UltraLabel1")
        Me.UltraLabel1.Name = "UltraLabel1"
        '
        'pnlButtons
        '
        Me.pnlButtons.Controls.Add(Me.chkSelected)
        Me.pnlButtons.Controls.Add(Me.UltraLabel9)
        resources.ApplyResources(Me.pnlButtons, "pnlButtons")
        Me.pnlButtons.Name = "pnlButtons"
        '
        'chkSelected
        '
        resources.ApplyResources(Appearance19, "Appearance19")
        resources.ApplyResources(Appearance19.FontData, "Appearance19.FontData")
        Appearance19.ForceApplyResources = "FontData|"
        Me.chkSelected.Appearance = Appearance19
        Me.chkSelected.CheckAlign = System.Drawing.ContentAlignment.MiddleCenter
        resources.ApplyResources(Me.chkSelected, "chkSelected")
        Me.chkSelected.Name = "chkSelected"
        '
        'UltraLabel9
        '
        resources.ApplyResources(Appearance16, "Appearance16")
        resources.ApplyResources(Appearance16.FontData, "Appearance16.FontData")
        Appearance16.ForceApplyResources = "FontData|"
        Me.UltraLabel9.Appearance = Appearance16
        resources.ApplyResources(Me.UltraLabel9, "UltraLabel9")
        Me.UltraLabel9.Name = "UltraLabel9"
        '
        'pnlImage
        '
        Me.pnlImage.Controls.Add(Me.pbxSelected)
        Me.pnlImage.Controls.Add(Me.lblSelectedFileName)
        resources.ApplyResources(Me.pnlImage, "pnlImage")
        Me.pnlImage.Name = "pnlImage"
        '
        'pbxSelected
        '
        Appearance11.BackColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
        resources.ApplyResources(Appearance11.FontData, "Appearance11.FontData")
        resources.ApplyResources(Appearance11, "Appearance11")
        Appearance11.ForceApplyResources = "FontData|"
        Me.pbxSelected.Appearance = Appearance11
        Me.pbxSelected.BorderShadowColor = System.Drawing.Color.Empty
        resources.ApplyResources(Me.pbxSelected, "pbxSelected")
        Me.pbxSelected.Name = "pbxSelected"
        resources.ApplyResources(UltraToolTipInfo1, "UltraToolTipInfo1")
        Me.UltraToolTipManager1.SetUltraToolTip(Me.pbxSelected, UltraToolTipInfo1)
        '
        'lblSelectedFileName
        '
        Appearance6.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Appearance6.ForeColor = System.Drawing.Color.Yellow
        resources.ApplyResources(Appearance6, "Appearance6")
        resources.ApplyResources(Appearance6.FontData, "Appearance6.FontData")
        Appearance6.ForceApplyResources = "FontData|"
        Me.lblSelectedFileName.Appearance = Appearance6
        resources.ApplyResources(Me.lblSelectedFileName, "lblSelectedFileName")
        Me.lblSelectedFileName.Name = "lblSelectedFileName"
        '
        'UltraSplitter1
        '
        resources.ApplyResources(Me.UltraSplitter1, "UltraSplitter1")
        Me.UltraSplitter1.Name = "UltraSplitter1"
        Me.UltraSplitter1.RestoreExtent = 0
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.pnlFileList)
        Me.Panel3.Controls.Add(Me.pnlMenu)
        resources.ApplyResources(Me.Panel3, "Panel3")
        Me.Panel3.Name = "Panel3"
        '
        'pnlFileList
        '
        Me.pnlFileList.Controls.Add(Me.lvFileList)
        resources.ApplyResources(Me.pnlFileList, "pnlFileList")
        Me.pnlFileList.Name = "pnlFileList"
        '
        'lvFileList
        '
        resources.ApplyResources(Appearance14.FontData, "Appearance14.FontData")
        resources.ApplyResources(Appearance14, "Appearance14")
        Appearance14.ForceApplyResources = "FontData|"
        Me.lvFileList.Appearance = Appearance14
        resources.ApplyResources(Me.lvFileList, "lvFileList")
        GridBagConstraint1.Fill = Infragistics.Win.Layout.FillType.Both
        GridBagConstraint1.OriginX = 0
        GridBagConstraint1.OriginY = 0
        Me.pnlFileList.SetGridBagConstraint(Me.lvFileList, GridBagConstraint1)
        Me.lvFileList.MainColumn.Key = "FileName"
        Me.lvFileList.MainColumn.Text = resources.GetString("lvFileList.MainColumn.Text")
        Me.lvFileList.MainColumn.VisiblePositionInDetailsView = 0
        Me.lvFileList.MainColumn.Width = 250
        Me.lvFileList.Name = "lvFileList"
        Me.pnlFileList.SetPreferredSize(Me.lvFileList, New System.Drawing.Size(120, 96))
        UltraListViewSubItemColumn1.Key = "DirName"
        resources.ApplyResources(UltraListViewSubItemColumn1, "UltraListViewSubItemColumn1")
        UltraListViewSubItemColumn1.VisiblePositionInDetailsView = 1
        UltraListViewSubItemColumn1.Width = 300
        UltraListViewSubItemColumn2.Key = "CreateTime"
        resources.ApplyResources(UltraListViewSubItemColumn2, "UltraListViewSubItemColumn2")
        UltraListViewSubItemColumn2.VisiblePositionInDetailsView = 3
        UltraListViewSubItemColumn2.Width = 200
        resources.ApplyResources(UltraListViewSubItemColumn3, "UltraListViewSubItemColumn3")
        UltraListViewSubItemColumn3.Key = "FileSize"
        resources.ApplyResources(Appearance5, "Appearance5")
        resources.ApplyResources(Appearance5.FontData, "Appearance5.FontData")
        Appearance5.ForceApplyResources = "FontData|"
        UltraListViewSubItemColumn3.SubItemAppearance = Appearance5
        UltraListViewSubItemColumn3.VisiblePositionInDetailsView = 2
        UltraListViewSubItemColumn3.Width = 120
        Me.lvFileList.SubItemColumns.AddRange(New Infragistics.Win.UltraWinListView.UltraListViewSubItemColumn() {UltraListViewSubItemColumn1, UltraListViewSubItemColumn2, UltraListViewSubItemColumn3})
        Me.lvFileList.View = Infragistics.Win.UltraWinListView.UltraListViewStyle.Details
        Me.lvFileList.ViewSettingsDetails.CheckBoxStyle = Infragistics.Win.UltraWinListView.CheckBoxStyle.CheckBox
        Me.lvFileList.ViewSettingsDetails.FullRowSelect = True
        '
        'pnlMenu
        '
        Me.pnlMenu.Controls.Add(Me.UltraLabel2)
        Me.pnlMenu.Controls.Add(Me.lblTotalFiles)
        Me.pnlMenu.Controls.Add(Me.btnThumbNail)
        Me.pnlMenu.Controls.Add(Me.btnIcon)
        Me.pnlMenu.Controls.Add(Me.btnDetail)
        resources.ApplyResources(Me.pnlMenu, "pnlMenu")
        Me.pnlMenu.Name = "pnlMenu"
        '
        'UltraLabel2
        '
        resources.ApplyResources(Appearance7.FontData, "Appearance7.FontData")
        resources.ApplyResources(Appearance7, "Appearance7")
        Appearance7.ForceApplyResources = "FontData|"
        Me.UltraLabel2.Appearance = Appearance7
        resources.ApplyResources(Me.UltraLabel2, "UltraLabel2")
        Me.UltraLabel2.Name = "UltraLabel2"
        '
        'lblTotalFiles
        '
        resources.ApplyResources(Appearance8.FontData, "Appearance8.FontData")
        resources.ApplyResources(Appearance8, "Appearance8")
        Appearance8.ForceApplyResources = "FontData|"
        Me.lblTotalFiles.Appearance = Appearance8
        resources.ApplyResources(Me.lblTotalFiles, "lblTotalFiles")
        Me.lblTotalFiles.Name = "lblTotalFiles"
        '
        'btnThumbNail
        '
        Appearance4.Image = Global.Clinic13.My.Resources.Resources.ThumbNail
        Appearance4.ImageHAlign = Infragistics.Win.HAlign.Center
        resources.ApplyResources(Appearance4.FontData, "Appearance4.FontData")
        resources.ApplyResources(Appearance4, "Appearance4")
        Appearance4.ForceApplyResources = "FontData|"
        Me.btnThumbNail.Appearance = Appearance4
        Me.btnThumbNail.ButtonStyle = Infragistics.Win.UIElementButtonStyle.PopupSoft
        resources.ApplyResources(Me.btnThumbNail, "btnThumbNail")
        Me.btnThumbNail.ImageSize = New System.Drawing.Size(32, 32)
        Me.btnThumbNail.Name = "btnThumbNail"
        '
        'btnIcon
        '
        Appearance2.Image = Global.Clinic13.My.Resources.Resources.SmallIcon
        Appearance2.ImageHAlign = Infragistics.Win.HAlign.Center
        resources.ApplyResources(Appearance2.FontData, "Appearance2.FontData")
        resources.ApplyResources(Appearance2, "Appearance2")
        Appearance2.ForceApplyResources = "FontData|"
        Me.btnIcon.Appearance = Appearance2
        Me.btnIcon.ButtonStyle = Infragistics.Win.UIElementButtonStyle.PopupSoft
        resources.ApplyResources(Me.btnIcon, "btnIcon")
        Me.btnIcon.ImageSize = New System.Drawing.Size(32, 32)
        Me.btnIcon.Name = "btnIcon"
        '
        'btnDetail
        '
        Appearance3.Image = Global.Clinic13.My.Resources.Resources.DetailView
        Appearance3.ImageHAlign = Infragistics.Win.HAlign.Center
        resources.ApplyResources(Appearance3.FontData, "Appearance3.FontData")
        resources.ApplyResources(Appearance3, "Appearance3")
        Appearance3.ForceApplyResources = "FontData|"
        Me.btnDetail.Appearance = Appearance3
        Me.btnDetail.ButtonStyle = Infragistics.Win.UIElementButtonStyle.PopupSoft
        resources.ApplyResources(Me.btnDetail, "btnDetail")
        Me.btnDetail.ImageSize = New System.Drawing.Size(32, 32)
        Me.btnDetail.Name = "btnDetail"
        '
        'UltraGridBagLayoutManager1
        '
        Me.UltraGridBagLayoutManager1.ContainerControl = Me
        '
        'ImageList1
        '
        Me.ImageList1.ImageStream = CType(resources.GetObject("ImageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.ImageList1.TransparentColor = System.Drawing.Color.Transparent
        Me.ImageList1.Images.SetKeyName(0, "user-1.png")
        '
        'UltraToolTipManager1
        '
        Me.UltraToolTipManager1.ContainingControl = Me
        '
        'UltraMessageBoxManager1
        '
        Me.UltraMessageBoxManager1.ContainingControl = Me
        '
        'bwDeleteFile
        '
        '
        'bwIndexImages
        '
        '
        'ucUnindexPhotos
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.UltraSplitter1)
        Me.Controls.Add(Me.pnlFileProperty)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "ucUnindexPhotos"
        Me.Panel1.ResumeLayout(False)
        Me.pnlFileProperty.ResumeLayout(False)
        Me.pnlDefaultProperties.ResumeLayout(False)
        Me.Panel10.ResumeLayout(False)
        CType(Me.dtpPhotoTime, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel9.ResumeLayout(False)
        CType(Me.cboPeriod, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel7.ResumeLayout(False)
        CType(Me.txtDoctor, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlCustomer.ResumeLayout(False)
        Me.Panel6.ResumeLayout(False)
        CType(Me.dtpBirthday, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel5.ResumeLayout(False)
        CType(Me.txtCustID, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel4.ResumeLayout(False)
        CType(Me.txtCustName, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        CType(Me.txtDescription, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlFileName.ResumeLayout(False)
        CType(Me.txtName, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlButtons.ResumeLayout(False)
        CType(Me.chkSelected, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlImage.ResumeLayout(False)
        Me.Panel3.ResumeLayout(False)
        CType(Me.pnlFileList, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlFileList.ResumeLayout(False)
        CType(Me.lvFileList, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlMenu.ResumeLayout(False)
        CType(Me.UltraGridBagLayoutManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents btnFindUnindex As Infragistics.Win.Misc.UltraButton
    Friend WithEvents bwLoadUnindex As System.ComponentModel.BackgroundWorker
    Friend WithEvents pnlFileProperty As System.Windows.Forms.Panel
    Friend WithEvents UltraSplitter1 As Infragistics.Win.Misc.UltraSplitter
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents pnlMenu As System.Windows.Forms.Panel
    Friend WithEvents btnDetail As Infragistics.Win.Misc.UltraButton
    Friend WithEvents btnThumbNail As Infragistics.Win.Misc.UltraButton
    Friend WithEvents UltraGridBagLayoutManager1 As Infragistics.Win.Misc.UltraGridBagLayoutManager
    Friend WithEvents pnlFileList As Infragistics.Win.Misc.UltraGridBagLayoutPanel
    Friend WithEvents lvFileList As Infragistics.Win.UltraWinListView.UltraListView
    Friend WithEvents ImageList1 As System.Windows.Forms.ImageList
    Friend WithEvents btnIcon As Infragistics.Win.Misc.UltraButton
    Friend WithEvents pbxSelected As Infragistics.Win.UltraWinEditors.UltraPictureBox
    Friend WithEvents pnlImage As System.Windows.Forms.Panel
    Friend WithEvents lblSelectedFileName As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraToolTipManager1 As Infragistics.Win.UltraWinToolTip.UltraToolTipManager
    Friend WithEvents UltraMessageBoxManager1 As Infragistics.Win.UltraMessageBox.UltraMessageBoxManager
    Friend WithEvents bwDeleteFile As System.ComponentModel.BackgroundWorker
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents lblTotalFiles As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents pnlFileName As System.Windows.Forms.Panel
    Friend WithEvents txtName As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents txtDescription As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel3 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents pnlDefaultProperties As System.Windows.Forms.Panel
    Friend WithEvents pnlButtons As System.Windows.Forms.Panel
    Friend WithEvents pnlCustomer As System.Windows.Forms.Panel
    Friend WithEvents Panel5 As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel5 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel4 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtCustID As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents Panel6 As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel7 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel4 As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel6 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtCustName As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents btnFindCustomer As Infragistics.Win.Misc.UltraButton
    Friend WithEvents dtpBirthday As Infragistics.Win.UltraWinEditors.UltraDateTimeEditor
    Friend WithEvents Panel10 As System.Windows.Forms.Panel
    Friend WithEvents dtpPhotoTime As Infragistics.Win.UltraWinEditors.UltraDateTimeEditor
    Friend WithEvents UltraLabel11 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel9 As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel10 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel7 As System.Windows.Forms.Panel
    Friend WithEvents txtDoctor As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraButton1 As Infragistics.Win.Misc.UltraButton
    Friend WithEvents UltraLabel8 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents cboPeriod As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents chkSelected As Infragistics.Win.UltraWinEditors.UltraCheckEditor
    Friend WithEvents btnIndex As Infragistics.Win.Misc.UltraButton
    Friend WithEvents UltraLabel9 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents bwIndexImages As System.ComponentModel.BackgroundWorker

End Class
