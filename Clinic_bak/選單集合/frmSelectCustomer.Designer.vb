Namespace Selectors


    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class frmSelectCustomer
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
        Dim ColumnHeader1 As System.Windows.Forms.ColumnHeader
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSelectCustomer))
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("ord010", -1)
        Dim UltraGridColumn1 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pkey")
        Dim UltraGridColumn2 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
        Dim UltraGridColumn3 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_id")
        Dim UltraGridColumn4 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("payable_amount")
        Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn5 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_paidoff")
        Dim UltraGridColumn6 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_id")
        Dim UltraGridColumn7 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_name")
        Dim UltraGridColumn8 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_date")
        Dim UltraGridColumn9 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("item_count")
        Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance10 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn10 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("balance")
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn11 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ord010_items")
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand2 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("ord010_items", 0)
        Dim UltraGridColumn12 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pkey")
        Dim UltraGridColumn13 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ord_pkey")
        Dim UltraGridColumn14 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("heal_detail_no")
        Dim UltraGridColumn15 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("detail_name")
        Dim UltraGridColumn16 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sale_count")
        Dim UltraGridColumn17 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("master_name")
        Dim UltraGridColumn18 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("item_name")
        Dim UltraGridColumn19 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("laser_count")
        Dim UltraGridColumn20 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("niddle_count")
        Dim UltraGridColumn21 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("nursing_count")
        Dim UltraGridColumn22 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("detail_fullname", 0)
        Dim UltraGridColumn23 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("balance", 1)
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance27 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance18 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance19 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance20 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance21 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance22 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance23 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance24 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance25 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance26 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataBand1 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("ord010_items")
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ord_pkey")
        Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("heal_detail_no")
        Dim UltraDataColumn4 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("detail_name")
        Dim UltraDataColumn5 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sale_count")
        Dim UltraDataColumn6 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("master_name")
        Dim UltraDataColumn7 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("item_name")
        Dim UltraDataColumn8 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("laser_count")
        Dim UltraDataColumn9 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("niddle_count")
        Dim UltraDataColumn10 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("nursing_count")
        Dim UltraDataColumn11 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn12 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn13 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_id")
        Dim UltraDataColumn14 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payable_amount")
        Dim UltraDataColumn15 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_paidoff")
        Dim UltraDataColumn16 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_id")
        Dim UltraDataColumn17 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_name")
        Dim UltraDataColumn18 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_date")
        Dim UltraDataColumn19 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("item_count")
        Dim UltraDataColumn20 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("balance")
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.txtDay = New Infragistics.Win.UltraWinMaskedEdit.UltraMaskedEdit()
        Me.txtMonth = New Infragistics.Win.UltraWinMaskedEdit.UltraMaskedEdit()
        Me.txtYear = New Infragistics.Win.UltraWinMaskedEdit.UltraMaskedEdit()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.btnNewCust = New Infragistics.Win.Misc.UltraButton()
        Me.btnSearch = New Infragistics.Win.Misc.UltraButton()
        Me.btnSelect = New Infragistics.Win.Misc.UltraButton()
        Me.btnCancel = New Infragistics.Win.Misc.UltraButton()
        Me.cbxPhoneType = New System.Windows.Forms.ComboBox()
        Me.txtPhone = New Infragistics.Win.UltraWinMaskedEdit.UltraMaskedEdit()
        Me.lblID = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtPID = New System.Windows.Forms.TextBox()
        Me.txtCustName = New System.Windows.Forms.TextBox()
        Me.txtCustID = New System.Windows.Forms.TextBox()
        Me.pnlQuery = New System.Windows.Forms.Panel()
        Me.lvCustomers = New System.Windows.Forms.ListView()
        Me.ColumnHeader2 = CType(New System.Windows.Forms.ColumnHeader(),System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader3 = CType(New System.Windows.Forms.ColumnHeader(),System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader4 = CType(New System.Windows.Forms.ColumnHeader(),System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader5 = CType(New System.Windows.Forms.ColumnHeader(),System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader6 = CType(New System.Windows.Forms.ColumnHeader(),System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader7 = CType(New System.Windows.Forms.ColumnHeader(),System.Windows.Forms.ColumnHeader)
        Me.UltraSplitter1 = New Infragistics.Win.Misc.UltraSplitter()
        Me.UltraFormManager1 = New Infragistics.Win.UltraWinForm.UltraFormManager(Me.components)
        Me._frmSelectCustomer_UltraFormManager_Dock_Area_Left = New Infragistics.Win.UltraWinForm.UltraFormDockArea()
        Me._frmSelectCustomer_UltraFormManager_Dock_Area_Right = New Infragistics.Win.UltraWinForm.UltraFormDockArea()
        Me._frmSelectCustomer_UltraFormManager_Dock_Area_Top = New Infragistics.Win.UltraWinForm.UltraFormDockArea()
        Me._frmSelectCustomer_UltraFormManager_Dock_Area_Bottom = New Infragistics.Win.UltraWinForm.UltraFormDockArea()
        Me.pnlOrd = New System.Windows.Forms.Panel()
        Me.grdOrder = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.UltraCalcManager1 = New Infragistics.Win.UltraWinCalcManager.UltraCalcManager(Me.components)
        Me.dsOrders = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.ordSplitter = New Infragistics.Win.Misc.UltraSplitter()
        Me.bwloading = New System.ComponentModel.BackgroundWorker()
        Me.bwInitLoad = New System.ComponentModel.BackgroundWorker()
        ColumnHeader1 = CType(New System.Windows.Forms.ColumnHeader(),System.Windows.Forms.ColumnHeader)
        Me.Panel1.SuspendLayout
        Me.pnlQuery.SuspendLayout
        CType(Me.UltraFormManager1,System.ComponentModel.ISupportInitialize).BeginInit
        Me.pnlOrd.SuspendLayout
        CType(Me.grdOrder,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.UltraCalcManager1,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.dsOrders,System.ComponentModel.ISupportInitialize).BeginInit
        Me.SuspendLayout
        '
        'ColumnHeader1
        '
        resources.ApplyResources(ColumnHeader1, "ColumnHeader1")
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.txtDay)
        Me.Panel1.Controls.Add(Me.txtMonth)
        Me.Panel1.Controls.Add(Me.txtYear)
        Me.Panel1.Controls.Add(Me.Label7)
        Me.Panel1.Controls.Add(Me.Label6)
        Me.Panel1.Controls.Add(Me.Label5)
        Me.Panel1.Controls.Add(Me.Label4)
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Controls.Add(Me.btnNewCust)
        Me.Panel1.Controls.Add(Me.btnSearch)
        Me.Panel1.Controls.Add(Me.btnSelect)
        Me.Panel1.Controls.Add(Me.btnCancel)
        Me.Panel1.Controls.Add(Me.cbxPhoneType)
        Me.Panel1.Controls.Add(Me.txtPhone)
        Me.Panel1.Controls.Add(Me.lblID)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.txtPID)
        Me.Panel1.Controls.Add(Me.txtCustName)
        Me.Panel1.Controls.Add(Me.txtCustID)
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Name = "Panel1"
        '
        'txtDay
        '
        resources.ApplyResources(Appearance1.FontData, "Appearance1.FontData")
        resources.ApplyResources(Appearance1, "Appearance1")
        Appearance1.ForceApplyResources = "FontData|"
        Me.txtDay.Appearance = Appearance1
        resources.ApplyResources(Me.txtDay, "txtDay")
        Me.txtDay.DisplayMode = Infragistics.Win.UltraWinMaskedEdit.MaskMode.Raw
        Me.txtDay.EditAs = Infragistics.Win.UltraWinMaskedEdit.EditAsType.UseSpecifiedMask
        Me.txtDay.InputMask = "99"
        Me.txtDay.Name = "txtDay"
        '
        'txtMonth
        '
        resources.ApplyResources(Appearance2.FontData, "Appearance2.FontData")
        resources.ApplyResources(Appearance2, "Appearance2")
        Appearance2.ForceApplyResources = "FontData|"
        Me.txtMonth.Appearance = Appearance2
        resources.ApplyResources(Me.txtMonth, "txtMonth")
        Me.txtMonth.DisplayMode = Infragistics.Win.UltraWinMaskedEdit.MaskMode.Raw
        Me.txtMonth.EditAs = Infragistics.Win.UltraWinMaskedEdit.EditAsType.UseSpecifiedMask
        Me.txtMonth.InputMask = "99"
        Me.txtMonth.Name = "txtMonth"
        '
        'txtYear
        '
        resources.ApplyResources(Appearance3.FontData, "Appearance3.FontData")
        resources.ApplyResources(Appearance3, "Appearance3")
        Appearance3.ForceApplyResources = "FontData|"
        Me.txtYear.Appearance = Appearance3
        resources.ApplyResources(Me.txtYear, "txtYear")
        Me.txtYear.EditAs = Infragistics.Win.UltraWinMaskedEdit.EditAsType.UseSpecifiedMask
        Me.txtYear.InputMask = "999"
        Me.txtYear.Name = "txtYear"
        '
        'Label7
        '
        resources.ApplyResources(Me.Label7, "Label7")
        Me.Label7.Name = "Label7"
        '
        'Label6
        '
        resources.ApplyResources(Me.Label6, "Label6")
        Me.Label6.Name = "Label6"
        '
        'Label5
        '
        resources.ApplyResources(Me.Label5, "Label5")
        Me.Label5.Name = "Label5"
        '
        'Label4
        '
        resources.ApplyResources(Me.Label4, "Label4")
        Me.Label4.Name = "Label4"
        '
        'Label3
        '
        resources.ApplyResources(Me.Label3, "Label3")
        Me.Label3.Name = "Label3"
        '
        'btnNewCust
        '
        resources.ApplyResources(Me.btnNewCust, "btnNewCust")
        Me.btnNewCust.Name = "btnNewCust"
        Me.btnNewCust.StyleLibraryName = "MenuButton"
        Me.btnNewCust.StyleSetName = "button"
        '
        'btnSearch
        '
        resources.ApplyResources(Me.btnSearch, "btnSearch")
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.StyleLibraryName = "MenuButton"
        Me.btnSearch.StyleSetName = "button"
        '
        'btnSelect
        '
        resources.ApplyResources(Me.btnSelect, "btnSelect")
        Me.btnSelect.Name = "btnSelect"
        Me.btnSelect.StyleLibraryName = "MenuButton"
        Me.btnSelect.StyleSetName = "button"
        '
        'btnCancel
        '
        Me.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
        resources.ApplyResources(Me.btnCancel, "btnCancel")
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.StyleLibraryName = "MenuButton"
        Me.btnCancel.StyleSetName = "button"
        '
        'cbxPhoneType
        '
        Me.cbxPhoneType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        resources.ApplyResources(Me.cbxPhoneType, "cbxPhoneType")
        Me.cbxPhoneType.FormattingEnabled = true
        Me.cbxPhoneType.Items.AddRange(New Object() {resources.GetString("cbxPhoneType.Items"), resources.GetString("cbxPhoneType.Items1"), resources.GetString("cbxPhoneType.Items2")})
        Me.cbxPhoneType.Name = "cbxPhoneType"
        '
        'txtPhone
        '
        resources.ApplyResources(Appearance4.FontData, "Appearance4.FontData")
        resources.ApplyResources(Appearance4, "Appearance4")
        Appearance4.ForceApplyResources = "FontData|"
        Me.txtPhone.Appearance = Appearance4
        Me.txtPhone.DataMode = Infragistics.Win.UltraWinMaskedEdit.MaskMode.Raw
        Me.txtPhone.DisplayMode = Infragistics.Win.UltraWinMaskedEdit.MaskMode.IncludeLiterals
        Me.txtPhone.DisplayStyle = Infragistics.Win.EmbeddableElementDisplayStyle.WindowsVista
        Me.txtPhone.EditAs = Infragistics.Win.UltraWinMaskedEdit.EditAsType.UseSpecifiedMask
        Me.txtPhone.InputMask = "(99)9999-9999"
        resources.ApplyResources(Me.txtPhone, "txtPhone")
        Me.txtPhone.Name = "txtPhone"
        '
        'lblID
        '
        resources.ApplyResources(Me.lblID, "lblID")
        Me.lblID.Name = "lblID"
        '
        'Label1
        '
        resources.ApplyResources(Me.Label1, "Label1")
        Me.Label1.Name = "Label1"
        '
        'Label2
        '
        resources.ApplyResources(Me.Label2, "Label2")
        Me.Label2.Name = "Label2"
        '
        'txtPID
        '
        Me.txtPID.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.txtPID.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource
        Me.txtPID.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        resources.ApplyResources(Me.txtPID, "txtPID")
        Me.txtPID.Name = "txtPID"
        '
        'txtCustName
        '
        Me.txtCustName.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.txtCustName.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource
        resources.ApplyResources(Me.txtCustName, "txtCustName")
        Me.txtCustName.Name = "txtCustName"
        '
        'txtCustID
        '
        Me.txtCustID.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.txtCustID.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource
        Me.txtCustID.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        resources.ApplyResources(Me.txtCustID, "txtCustID")
        Me.txtCustID.Name = "txtCustID"
        '
        'pnlQuery
        '
        Me.pnlQuery.BackColor = System.Drawing.Color.PaleGoldenrod
        Me.pnlQuery.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlQuery.Controls.Add(Me.lvCustomers)
        Me.pnlQuery.Controls.Add(Me.UltraSplitter1)
        Me.pnlQuery.Controls.Add(Me.Panel1)
        resources.ApplyResources(Me.pnlQuery, "pnlQuery")
        Me.pnlQuery.Name = "pnlQuery"
        '
        'lvCustomers
        '
        Me.lvCustomers.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {ColumnHeader1, Me.ColumnHeader2, Me.ColumnHeader3, Me.ColumnHeader4, Me.ColumnHeader5, Me.ColumnHeader6, Me.ColumnHeader7})
        resources.ApplyResources(Me.lvCustomers, "lvCustomers")
        Me.lvCustomers.FullRowSelect = true
        Me.lvCustomers.MultiSelect = false
        Me.lvCustomers.Name = "lvCustomers"
        Me.lvCustomers.UseCompatibleStateImageBehavior = false
        Me.lvCustomers.View = System.Windows.Forms.View.Details
        '
        'ColumnHeader2
        '
        resources.ApplyResources(Me.ColumnHeader2, "ColumnHeader2")
        '
        'ColumnHeader3
        '
        resources.ApplyResources(Me.ColumnHeader3, "ColumnHeader3")
        '
        'ColumnHeader4
        '
        resources.ApplyResources(Me.ColumnHeader4, "ColumnHeader4")
        '
        'ColumnHeader5
        '
        resources.ApplyResources(Me.ColumnHeader5, "ColumnHeader5")
        '
        'ColumnHeader6
        '
        resources.ApplyResources(Me.ColumnHeader6, "ColumnHeader6")
        '
        'ColumnHeader7
        '
        resources.ApplyResources(Me.ColumnHeader7, "ColumnHeader7")
        '
        'UltraSplitter1
        '
        resources.ApplyResources(Me.UltraSplitter1, "UltraSplitter1")
        Me.UltraSplitter1.Name = "UltraSplitter1"
        Me.UltraSplitter1.RestoreExtent = 0
        '
        'UltraFormManager1
        '
        Me.UltraFormManager1.Form = Me
        Me.UltraFormManager1.FormStyleSettings.Caption = "客户选单 [请撰取一位客户]"
        resources.ApplyResources(Appearance6.FontData, "Appearance6.FontData")
        Appearance6.ForeColor = System.Drawing.Color.Black
        resources.ApplyResources(Appearance6, "Appearance6")
        Appearance6.ForceApplyResources = "FontData|"
        Me.UltraFormManager1.FormStyleSettings.CaptionAreaAppearance = Appearance6
        '
        '_frmSelectCustomer_UltraFormManager_Dock_Area_Left
        '
        Me._frmSelectCustomer_UltraFormManager_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmSelectCustomer_UltraFormManager_Dock_Area_Left.BackColor = System.Drawing.Color.FromArgb(CType(CType(191,Byte),Integer), CType(CType(219,Byte),Integer), CType(CType(255,Byte),Integer))
        Me._frmSelectCustomer_UltraFormManager_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinForm.DockedPosition.Left
        Me._frmSelectCustomer_UltraFormManager_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmSelectCustomer_UltraFormManager_Dock_Area_Left.FormManager = Me.UltraFormManager1
        Me._frmSelectCustomer_UltraFormManager_Dock_Area_Left.InitialResizeAreaExtent = 4
        resources.ApplyResources(Me._frmSelectCustomer_UltraFormManager_Dock_Area_Left, "_frmSelectCustomer_UltraFormManager_Dock_Area_Left")
        Me._frmSelectCustomer_UltraFormManager_Dock_Area_Left.Name = "_frmSelectCustomer_UltraFormManager_Dock_Area_Left"
        '
        '_frmSelectCustomer_UltraFormManager_Dock_Area_Right
        '
        Me._frmSelectCustomer_UltraFormManager_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmSelectCustomer_UltraFormManager_Dock_Area_Right.BackColor = System.Drawing.Color.FromArgb(CType(CType(191,Byte),Integer), CType(CType(219,Byte),Integer), CType(CType(255,Byte),Integer))
        Me._frmSelectCustomer_UltraFormManager_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinForm.DockedPosition.Right
        Me._frmSelectCustomer_UltraFormManager_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmSelectCustomer_UltraFormManager_Dock_Area_Right.FormManager = Me.UltraFormManager1
        Me._frmSelectCustomer_UltraFormManager_Dock_Area_Right.InitialResizeAreaExtent = 4
        resources.ApplyResources(Me._frmSelectCustomer_UltraFormManager_Dock_Area_Right, "_frmSelectCustomer_UltraFormManager_Dock_Area_Right")
        Me._frmSelectCustomer_UltraFormManager_Dock_Area_Right.Name = "_frmSelectCustomer_UltraFormManager_Dock_Area_Right"
        '
        '_frmSelectCustomer_UltraFormManager_Dock_Area_Top
        '
        Me._frmSelectCustomer_UltraFormManager_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmSelectCustomer_UltraFormManager_Dock_Area_Top.BackColor = System.Drawing.Color.FromArgb(CType(CType(191,Byte),Integer), CType(CType(219,Byte),Integer), CType(CType(255,Byte),Integer))
        Me._frmSelectCustomer_UltraFormManager_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinForm.DockedPosition.Top
        Me._frmSelectCustomer_UltraFormManager_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmSelectCustomer_UltraFormManager_Dock_Area_Top.FormManager = Me.UltraFormManager1
        resources.ApplyResources(Me._frmSelectCustomer_UltraFormManager_Dock_Area_Top, "_frmSelectCustomer_UltraFormManager_Dock_Area_Top")
        Me._frmSelectCustomer_UltraFormManager_Dock_Area_Top.Name = "_frmSelectCustomer_UltraFormManager_Dock_Area_Top"
        '
        '_frmSelectCustomer_UltraFormManager_Dock_Area_Bottom
        '
        Me._frmSelectCustomer_UltraFormManager_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmSelectCustomer_UltraFormManager_Dock_Area_Bottom.BackColor = System.Drawing.Color.FromArgb(CType(CType(191,Byte),Integer), CType(CType(219,Byte),Integer), CType(CType(255,Byte),Integer))
        Me._frmSelectCustomer_UltraFormManager_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinForm.DockedPosition.Bottom
        Me._frmSelectCustomer_UltraFormManager_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmSelectCustomer_UltraFormManager_Dock_Area_Bottom.FormManager = Me.UltraFormManager1
        Me._frmSelectCustomer_UltraFormManager_Dock_Area_Bottom.InitialResizeAreaExtent = 4
        resources.ApplyResources(Me._frmSelectCustomer_UltraFormManager_Dock_Area_Bottom, "_frmSelectCustomer_UltraFormManager_Dock_Area_Bottom")
        Me._frmSelectCustomer_UltraFormManager_Dock_Area_Bottom.Name = "_frmSelectCustomer_UltraFormManager_Dock_Area_Bottom"
        '
        'pnlOrd
        '
        Me.pnlOrd.Controls.Add(Me.grdOrder)
        resources.ApplyResources(Me.pnlOrd, "pnlOrd")
        Me.pnlOrd.Name = "pnlOrd"
        '
        'grdOrder
        '
        Me.grdOrder.CalcManager = Me.UltraCalcManager1
        Me.grdOrder.DataSource = Me.dsOrders
        Appearance5.BackColor = System.Drawing.SystemColors.Window
        Appearance5.BorderColor = System.Drawing.SystemColors.InactiveCaption
        resources.ApplyResources(Appearance5.FontData, "Appearance5.FontData")
        resources.ApplyResources(Appearance5, "Appearance5")
        Appearance5.ForceApplyResources = "FontData|"
        Me.grdOrder.DisplayLayout.Appearance = Appearance5
        UltraGridColumn1.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn1.Header.VisiblePosition = 0
        UltraGridColumn1.Hidden = true
        UltraGridColumn2.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn2.Header, "UltraGridColumn2.Header")
        UltraGridColumn2.Header.VisiblePosition = 1
        UltraGridColumn2.Width = 80
        UltraGridColumn2.ForceApplyResources = "Header"
        UltraGridColumn3.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn3.Header.VisiblePosition = 2
        UltraGridColumn3.Hidden = true
        UltraGridColumn4.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance7, "Appearance7")
        Appearance7.ForceApplyResources = ""
        UltraGridColumn4.CellAppearance = Appearance7
        resources.ApplyResources(UltraGridColumn4, "UltraGridColumn4")
        resources.ApplyResources(Appearance8, "Appearance8")
        Appearance8.ForceApplyResources = ""
        UltraGridColumn4.Header.Appearance = Appearance8
        resources.ApplyResources(UltraGridColumn4.Header, "UltraGridColumn4.Header")
        UltraGridColumn4.Header.VisiblePosition = 4
        UltraGridColumn4.Width = 116
        UltraGridColumn4.ForceApplyResources = "|Header"
        UltraGridColumn5.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn5.Header, "UltraGridColumn5.Header")
        UltraGridColumn5.Header.VisiblePosition = 6
        UltraGridColumn5.Width = 47
        UltraGridColumn5.ForceApplyResources = "Header"
        UltraGridColumn6.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn6.Header.VisiblePosition = 7
        UltraGridColumn6.Hidden = true
        UltraGridColumn7.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn7.Header, "UltraGridColumn7.Header")
        UltraGridColumn7.Header.VisiblePosition = 8
        UltraGridColumn7.Width = 79
        UltraGridColumn7.ForceApplyResources = "Header"
        UltraGridColumn8.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn8.Header, "UltraGridColumn8.Header")
        UltraGridColumn8.Header.VisiblePosition = 9
        UltraGridColumn8.Width = 75
        UltraGridColumn8.ForceApplyResources = "Header"
        UltraGridColumn9.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance9, "Appearance9")
        Appearance9.ForceApplyResources = ""
        UltraGridColumn9.CellAppearance = Appearance9
        resources.ApplyResources(Appearance10, "Appearance10")
        Appearance10.ForceApplyResources = ""
        UltraGridColumn9.Header.Appearance = Appearance10
        resources.ApplyResources(UltraGridColumn9.Header, "UltraGridColumn9.Header")
        UltraGridColumn9.Header.VisiblePosition = 3
        UltraGridColumn9.Width = 48
        UltraGridColumn9.ForceApplyResources = "Header"
        UltraGridColumn10.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance11, "Appearance11")
        Appearance11.ForceApplyResources = ""
        UltraGridColumn10.CellAppearance = Appearance11
        resources.ApplyResources(UltraGridColumn10, "UltraGridColumn10")
        resources.ApplyResources(Appearance12, "Appearance12")
        Appearance12.ForceApplyResources = ""
        UltraGridColumn10.Header.Appearance = Appearance12
        resources.ApplyResources(UltraGridColumn10.Header, "UltraGridColumn10.Header")
        UltraGridColumn10.Header.VisiblePosition = 5
        UltraGridColumn10.ForceApplyResources = "|Header"
        UltraGridColumn11.Header.VisiblePosition = 10
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn1, UltraGridColumn2, UltraGridColumn3, UltraGridColumn4, UltraGridColumn5, UltraGridColumn6, UltraGridColumn7, UltraGridColumn8, UltraGridColumn9, UltraGridColumn10, UltraGridColumn11})
        Appearance13.BackColor = System.Drawing.Color.FromArgb(CType(CType(255,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer))
        UltraGridBand1.Header.Appearance = Appearance13
        UltraGridBand1.Header.Caption = resources.GetString("resource.Caption")
        UltraGridBand1.HeaderVisible = true
        UltraGridBand1.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        UltraGridBand1.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
        UltraGridColumn12.Header.VisiblePosition = 0
        UltraGridColumn12.Hidden = true
        UltraGridColumn12.Width = 61
        UltraGridColumn13.Header.VisiblePosition = 1
        UltraGridColumn13.Hidden = true
        UltraGridColumn13.Width = 84
        resources.ApplyResources(UltraGridColumn14.Header, "UltraGridColumn14.Header")
        UltraGridColumn14.Header.VisiblePosition = 2
        UltraGridColumn14.Width = 89
        UltraGridColumn14.ForceApplyResources = "Header"
        resources.ApplyResources(UltraGridColumn15.Header, "UltraGridColumn15.Header")
        UltraGridColumn15.Header.VisiblePosition = 5
        UltraGridColumn15.Hidden = true
        UltraGridColumn15.Width = 73
        UltraGridColumn15.ForceApplyResources = "Header"
        resources.ApplyResources(UltraGridColumn16.Header, "UltraGridColumn16.Header")
        UltraGridColumn16.Header.VisiblePosition = 4
        UltraGridColumn16.ForceApplyResources = "Header"
        UltraGridColumn17.Header.VisiblePosition = 6
        UltraGridColumn17.Hidden = true
        UltraGridColumn18.Header.VisiblePosition = 7
        UltraGridColumn18.Hidden = true
        UltraGridColumn19.Header.VisiblePosition = 8
        UltraGridColumn19.Hidden = true
        UltraGridColumn20.Header.VisiblePosition = 9
        UltraGridColumn20.Hidden = true
        UltraGridColumn21.Header.VisiblePosition = 10
        UltraGridColumn21.Hidden = true
        UltraGridColumn22.Formula = "[master_name] & ""/"" & [item_name]  & ""/"" &  [detail_name]"
        resources.ApplyResources(UltraGridColumn22.Header, "UltraGridColumn22.Header")
        UltraGridColumn22.Header.VisiblePosition = 3
        UltraGridColumn22.Width = 193
        UltraGridColumn22.ForceApplyResources = "Header"
        resources.ApplyResources(Appearance14, "Appearance14")
        Appearance14.ForceApplyResources = ""
        UltraGridColumn23.CellAppearance = Appearance14
        UltraGridColumn23.DataType = GetType(Integer)
        resources.ApplyResources(UltraGridColumn23, "UltraGridColumn23")
        UltraGridColumn23.Formula = "[sale_count] - [laser_count] - [niddle_count] - [nursing_count]"
        resources.ApplyResources(Appearance15, "Appearance15")
        Appearance15.ForceApplyResources = ""
        UltraGridColumn23.Header.Appearance = Appearance15
        resources.ApplyResources(UltraGridColumn23.Header, "UltraGridColumn23.Header")
        UltraGridColumn23.Header.VisiblePosition = 11
        UltraGridColumn23.ForceApplyResources = "|Header"
        UltraGridBand2.Columns.AddRange(New Object() {UltraGridColumn12, UltraGridColumn13, UltraGridColumn14, UltraGridColumn15, UltraGridColumn16, UltraGridColumn17, UltraGridColumn18, UltraGridColumn19, UltraGridColumn20, UltraGridColumn21, UltraGridColumn22, UltraGridColumn23})
        Appearance27.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
        UltraGridBand2.Header.Appearance = Appearance27
        UltraGridBand2.Header.Caption = resources.GetString("resource.Caption1")
        UltraGridBand2.HeaderVisible = true
        UltraGridBand2.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        UltraGridBand2.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        UltraGridBand2.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
        Me.grdOrder.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Me.grdOrder.DisplayLayout.BandsSerializer.Add(UltraGridBand2)
        Me.grdOrder.DisplayLayout.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Me.grdOrder.DisplayLayout.CaptionVisible = Infragistics.Win.DefaultableBoolean.[False]
        Appearance16.BackColor = System.Drawing.SystemColors.ActiveBorder
        Appearance16.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance16.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance16.BorderColor = System.Drawing.SystemColors.Window
        resources.ApplyResources(Appearance16.FontData, "Appearance16.FontData")
        resources.ApplyResources(Appearance16, "Appearance16")
        Appearance16.ForceApplyResources = "FontData|"
        Me.grdOrder.DisplayLayout.GroupByBox.Appearance = Appearance16
        Appearance17.ForeColor = System.Drawing.SystemColors.GrayText
        resources.ApplyResources(Appearance17.FontData, "Appearance17.FontData")
        resources.ApplyResources(Appearance17, "Appearance17")
        Appearance17.ForceApplyResources = "FontData|"
        Me.grdOrder.DisplayLayout.GroupByBox.BandLabelAppearance = Appearance17
        Me.grdOrder.DisplayLayout.GroupByBox.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Appearance18.BackColor = System.Drawing.SystemColors.ControlLightLight
        Appearance18.BackColor2 = System.Drawing.SystemColors.Control
        Appearance18.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance18.ForeColor = System.Drawing.SystemColors.GrayText
        resources.ApplyResources(Appearance18.FontData, "Appearance18.FontData")
        resources.ApplyResources(Appearance18, "Appearance18")
        Appearance18.ForceApplyResources = "FontData|"
        Me.grdOrder.DisplayLayout.GroupByBox.PromptAppearance = Appearance18
        Appearance19.BackColor = System.Drawing.SystemColors.Window
        Appearance19.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Appearance19.FontData, "Appearance19.FontData")
        resources.ApplyResources(Appearance19, "Appearance19")
        Appearance19.ForceApplyResources = "FontData|"
        Me.grdOrder.DisplayLayout.Override.ActiveCellAppearance = Appearance19
        Appearance20.BackColor = System.Drawing.SystemColors.Highlight
        Appearance20.ForeColor = System.Drawing.SystemColors.HighlightText
        resources.ApplyResources(Appearance20.FontData, "Appearance20.FontData")
        resources.ApplyResources(Appearance20, "Appearance20")
        Appearance20.ForceApplyResources = "FontData|"
        Me.grdOrder.DisplayLayout.Override.ActiveRowAppearance = Appearance20
        Me.grdOrder.DisplayLayout.Override.BorderStyleCell = Infragistics.Win.UIElementBorderStyle.Dotted
        Me.grdOrder.DisplayLayout.Override.BorderStyleRow = Infragistics.Win.UIElementBorderStyle.Dotted
        Appearance21.BackColor = System.Drawing.SystemColors.Window
        resources.ApplyResources(Appearance21.FontData, "Appearance21.FontData")
        resources.ApplyResources(Appearance21, "Appearance21")
        Appearance21.ForceApplyResources = "FontData|"
        Me.grdOrder.DisplayLayout.Override.CardAreaAppearance = Appearance21
        Appearance22.BorderColor = System.Drawing.Color.Silver
        Appearance22.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter
        resources.ApplyResources(Appearance22.FontData, "Appearance22.FontData")
        resources.ApplyResources(Appearance22, "Appearance22")
        Appearance22.ForceApplyResources = "FontData|"
        Me.grdOrder.DisplayLayout.Override.CellAppearance = Appearance22
        Me.grdOrder.DisplayLayout.Override.CellPadding = 0
        Appearance23.BackColor = System.Drawing.SystemColors.Control
        Appearance23.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance23.BackGradientAlignment = Infragistics.Win.GradientAlignment.Element
        Appearance23.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance23.BorderColor = System.Drawing.SystemColors.Window
        resources.ApplyResources(Appearance23.FontData, "Appearance23.FontData")
        resources.ApplyResources(Appearance23, "Appearance23")
        Appearance23.ForceApplyResources = "FontData|"
        Me.grdOrder.DisplayLayout.Override.GroupByRowAppearance = Appearance23
        resources.ApplyResources(Appearance24, "Appearance24")
        resources.ApplyResources(Appearance24.FontData, "Appearance24.FontData")
        Appearance24.ForceApplyResources = "FontData|"
        Me.grdOrder.DisplayLayout.Override.HeaderAppearance = Appearance24
        Me.grdOrder.DisplayLayout.Override.HeaderStyle = Infragistics.Win.HeaderStyle.WindowsXPCommand
        Appearance25.BackColor = System.Drawing.SystemColors.Window
        Appearance25.BorderColor = System.Drawing.Color.Silver
        resources.ApplyResources(Appearance25.FontData, "Appearance25.FontData")
        resources.ApplyResources(Appearance25, "Appearance25")
        Appearance25.ForceApplyResources = "FontData|"
        Me.grdOrder.DisplayLayout.Override.RowAppearance = Appearance25
        Appearance26.BackColor = System.Drawing.SystemColors.ControlLight
        resources.ApplyResources(Appearance26.FontData, "Appearance26.FontData")
        resources.ApplyResources(Appearance26, "Appearance26")
        Appearance26.ForceApplyResources = "FontData|"
        Me.grdOrder.DisplayLayout.Override.TemplateAddRowAppearance = Appearance26
        resources.ApplyResources(Me.grdOrder, "grdOrder")
        Me.grdOrder.Name = "grdOrder"
        '
        'UltraCalcManager1
        '
        Me.UltraCalcManager1.ContainingControl = Me
        '
        'dsOrders
        '
        UltraDataColumn1.DataType = GetType(System.Guid)
        UltraDataColumn2.DataType = GetType(System.Guid)
        UltraDataColumn8.DataType = GetType(Integer)
        UltraDataColumn9.DataType = GetType(Integer)
        UltraDataColumn10.DataType = GetType(Integer)
        UltraDataBand1.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3, UltraDataColumn4, UltraDataColumn5, UltraDataColumn6, UltraDataColumn7, UltraDataColumn8, UltraDataColumn9, UltraDataColumn10})
        Me.dsOrders.Band.ChildBands.AddRange(New Object() {UltraDataBand1})
        UltraDataColumn11.DataType = GetType(System.Guid)
        UltraDataColumn14.DataType = GetType(Integer)
        UltraDataColumn15.DataType = GetType(Boolean)
        UltraDataColumn18.DataType = GetType(Date)
        UltraDataColumn19.DataType = GetType(Integer)
        UltraDataColumn20.DataType = GetType(Integer)
        Me.dsOrders.Band.Columns.AddRange(New Object() {UltraDataColumn11, UltraDataColumn12, UltraDataColumn13, UltraDataColumn14, UltraDataColumn15, UltraDataColumn16, UltraDataColumn17, UltraDataColumn18, UltraDataColumn19, UltraDataColumn20})
        Me.dsOrders.Band.Key = "ord010"
        '
        'ordSplitter
        '
        Me.ordSplitter.BackColor = System.Drawing.SystemColors.Control
        resources.ApplyResources(Me.ordSplitter, "ordSplitter")
        Me.ordSplitter.Name = "ordSplitter"
        Me.ordSplitter.RestoreExtent = 162
        '
        'bwloading
        '
        '
        'bwInitLoad
        '
        '
        'frmSelectCustomer
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.btnCancel
        Me.Controls.Add(Me.pnlQuery)
        Me.Controls.Add(Me.ordSplitter)
        Me.Controls.Add(Me.pnlOrd)
        Me.Controls.Add(Me._frmSelectCustomer_UltraFormManager_Dock_Area_Left)
        Me.Controls.Add(Me._frmSelectCustomer_UltraFormManager_Dock_Area_Right)
        Me.Controls.Add(Me._frmSelectCustomer_UltraFormManager_Dock_Area_Top)
        Me.Controls.Add(Me._frmSelectCustomer_UltraFormManager_Dock_Area_Bottom)
        Me.Name = "frmSelectCustomer"
        Me.ShowIcon = false
        Me.Panel1.ResumeLayout(false)
        Me.Panel1.PerformLayout
        Me.pnlQuery.ResumeLayout(false)
        CType(Me.UltraFormManager1,System.ComponentModel.ISupportInitialize).EndInit
        Me.pnlOrd.ResumeLayout(false)
        CType(Me.grdOrder,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.UltraCalcManager1,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.dsOrders,System.ComponentModel.ISupportInitialize).EndInit
        Me.ResumeLayout(false)

End Sub
        Friend WithEvents Panel1 As System.Windows.Forms.Panel
        Friend WithEvents cbxPhoneType As System.Windows.Forms.ComboBox
        Friend WithEvents txtPhone As Infragistics.Win.UltraWinMaskedEdit.UltraMaskedEdit
        Friend WithEvents lblID As System.Windows.Forms.Label
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents txtPID As System.Windows.Forms.TextBox
        Friend WithEvents txtCustName As System.Windows.Forms.TextBox
        Friend WithEvents txtCustID As System.Windows.Forms.TextBox
        Friend WithEvents pnlQuery As System.Windows.Forms.Panel
        Friend WithEvents lvCustomers As System.Windows.Forms.ListView
        Friend WithEvents ColumnHeader2 As System.Windows.Forms.ColumnHeader
        Friend WithEvents ColumnHeader3 As System.Windows.Forms.ColumnHeader
        Friend WithEvents ColumnHeader4 As System.Windows.Forms.ColumnHeader
        Friend WithEvents ColumnHeader5 As System.Windows.Forms.ColumnHeader
        Friend WithEvents ColumnHeader6 As System.Windows.Forms.ColumnHeader
        Friend WithEvents UltraSplitter1 As Infragistics.Win.Misc.UltraSplitter
        Friend WithEvents UltraFormManager1 As Infragistics.Win.UltraWinForm.UltraFormManager
        Friend WithEvents _frmSelectCustomer_UltraFormManager_Dock_Area_Left As Infragistics.Win.UltraWinForm.UltraFormDockArea
        Friend WithEvents _frmSelectCustomer_UltraFormManager_Dock_Area_Right As Infragistics.Win.UltraWinForm.UltraFormDockArea
        Friend WithEvents _frmSelectCustomer_UltraFormManager_Dock_Area_Top As Infragistics.Win.UltraWinForm.UltraFormDockArea
        Friend WithEvents _frmSelectCustomer_UltraFormManager_Dock_Area_Bottom As Infragistics.Win.UltraWinForm.UltraFormDockArea
        Friend WithEvents btnCancel As Infragistics.Win.Misc.UltraButton
        Friend WithEvents btnSelect As Infragistics.Win.Misc.UltraButton
        Friend WithEvents btnSearch As Infragistics.Win.Misc.UltraButton
        Friend WithEvents ordSplitter As Infragistics.Win.Misc.UltraSplitter
        Friend WithEvents pnlOrd As System.Windows.Forms.Panel
        Friend WithEvents grdOrder As Infragistics.Win.UltraWinGrid.UltraGrid
        Friend WithEvents dsOrders As Infragistics.Win.UltraWinDataSource.UltraDataSource
        Friend WithEvents UltraCalcManager1 As Infragistics.Win.UltraWinCalcManager.UltraCalcManager
        Friend WithEvents txtDay As Infragistics.Win.UltraWinMaskedEdit.UltraMaskedEdit
        Friend WithEvents txtMonth As Infragistics.Win.UltraWinMaskedEdit.UltraMaskedEdit
        Friend WithEvents txtYear As Infragistics.Win.UltraWinMaskedEdit.UltraMaskedEdit
        Friend WithEvents Label7 As System.Windows.Forms.Label
        Friend WithEvents Label6 As System.Windows.Forms.Label
        Friend WithEvents Label5 As System.Windows.Forms.Label
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents ColumnHeader7 As System.Windows.Forms.ColumnHeader
        Friend WithEvents btnNewCust As Infragistics.Win.Misc.UltraButton
        Friend WithEvents bwloading As System.ComponentModel.BackgroundWorker
        Friend WithEvents bwInitLoad As System.ComponentModel.BackgroundWorker
    End Class
End Namespace