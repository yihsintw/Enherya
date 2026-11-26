Imports BeautyBase
Imports BeautyDAL
Imports System.IO
Imports Infragistics.Win.UltraWinDataSource
Imports Infragistics.Win.UltraWinGrid
Imports System.ComponentModel

Public Class ucTreatmentSuggest
    Dim custObj As BeautyDAL.customer

    WithEvents PbxItem As New ucImageViewerOnly
    Private _healno As List(Of heal_master)
    Public Property MasterObj() As List(Of heal_master)
        Get
            Return _healno
        End Get
        Set(ByVal value As List(Of heal_master))
            _healno = value
        End Set
    End Property

    Private _item As List(Of heal_item)
    Public Property itemObj() As List(Of heal_item)
        Get
            Return _item
        End Get
        Set(ByVal value As List(Of heal_item))
            _item = value
        End Set
    End Property

    Private _detail As List(Of heal_detail)
    Public Property detailObj() As List(Of heal_detail)
        Get
            Return _detail
        End Get
        Set(ByVal value As List(Of heal_detail))
            _detail = value
        End Set
    End Property

    Private _PartList As List(Of heal_part)
    Public Property PartList() As List(Of heal_part)
        Get
            Return _PartList
        End Get
        Set(ByVal value As List(Of heal_part))
            _PartList = value
        End Set
    End Property

    Sub New()
        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
    End Sub

    Dim pb As New frmLoadingData
    Private Sub UcTreatmentSuggest_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        ucViewDetail.Enabled = False
        dtpOrderDate.Enabled = False

        If OrderHeader IsNot Nothing Then
            dtpOrderDate.DataBindings.Clear()
            dtpOrderDate.DataBindings.Add(New Binding("Value", OrderHeader, "create_date", True, DataSourceUpdateMode.OnPropertyChanged))
        End If

        pb.ShowLoadingBar()
        bwInitLoad.RunWorkerAsync()
    End Sub

    Sub LoadInit()
        If CurrentCustomer.instance.CustInfo IsNot Nothing Then
            custObj = CurrentCustomer.instance.CustInfo.instance
            If custObj IsNot Nothing Then
                lblCustName.Text = custObj.cust_name
                'txtCustName.Text = custObj.cust_name
            End If
        End If

        For Each item In MasterObj
            Dim heal_no As String = item.heal_no
            Dim item_count = detailObj.Where(Function(p) p.heal_no = heal_no).Count
            item.ItemNamewNo = String.Format("{0}-{1}[{2}]", item.heal_no, item.item_name, item_count)
        Next
        cbxHealNo.DataSource = MasterObj
        cbxHealNo.ValueMember = "heal_no"
        cbxHealNo.DisplayMember = "ItemNamewNo"

        'cbxHealItemNo.DataSource = itemObj
        cbxHealItemNo.ValueMember = "heal_item_no"
        cbxHealItemNo.DisplayMember = "ItemNamewNo"

        'cbxHealDetailNo.DataSource = detailObj
        cbxHealDetailNo.ValueMember = "heal_detail_no"
        cbxHealDetailNo.DisplayMember = "DetailNamewNo"

        PbxItem.Image = My.Resources.no_picture

        LoadGrdItems()
    End Sub

    Private Sub cbxHealNo_SelectionChangeCommitted(ByVal sender As Object, ByVal e As System.EventArgs) Handles cbxHealNo.SelectionChangeCommitted
        If cbxHealNo.SelectedIndex > -1 Then
            Dim strHealNo As String = cbxHealNo.Value
            Dim itemList = itemObj.Where(Function(p) p.heal_no = strHealNo).ToList()
            For Each item In itemList
                Dim heal_item_no As String = item.heal_item_no
                Dim item_no As String = heal_item_no.Replace(item.heal_no & "-", "")
                Dim detail_count = detailObj.Where(Function(p) p.heal_item_no = heal_item_no).Count
                item.ItemNamewNo = String.Format("{0}-{1}[{2}]", item_no, item.item_name, detail_count)
            Next
            cbxHealItemNo.DataSource = itemList
            If cbxHealItemNo.Items.Count > 0 Then
                cbxHealItemNo.SelectedIndex = 0
                LoadHealParts()

            End If
            txtMasterNo.Text = strHealNo
            txtMasterName.Text = cbxHealNo.Text

        Else
            txtMasterNo.Text = String.Empty
            txtMasterName.Text = String.Empty
        End If
    End Sub

    Sub LoadHealParts()
        Dim strHealItemNo As String = cbxHealItemNo.Value
        Dim detailList = detailObj.Where(Function(p) p.heal_item_no = strHealItemNo).ToList()
        Dim heal_part_nos = detailList.Select(Function(p) p.heal_part_no).ToList
        Dim lst = PartList.Where(Function(p) heal_part_nos.Contains(p.heal_part_no)).ToList
        For Each item In lst
            Dim heal_part_no = item.heal_part_no
            Dim part_name As String = (item.item_name & "").Trim()
            If String.IsNullOrEmpty(part_name) Then
                part_name = "未設定"
            End If
            Dim item_count = detailList.Where(Function(p) p.heal_part_no = heal_part_no).Count
            item.ItemNamewNo = String.Format("{0}-{1}[{2}]", item.heal_part_no, part_name, item_count)
        Next
        cbxHealPart.DataSource = lst
        cbxHealPart.DisplayMember = "ItemNamewNo"
        cbxHealPart.ValueMember = "heal_part_no"
        If cbxHealPart.Items.Count > 0 Then
            cbxHealPart.SelectedIndex = -1
            cbxHealPart.SelectedIndex = 0
        End If
        'txtItemNo.Text = strHealItemNo
        'txtItemName.Text = cbxHealItemNo.Text
    End Sub

    Sub LoadHealDetailsItems()
        Dim strHealItemNo As String = cbxHealItemNo.Value
        Dim strHealPartNo As String = cbxHealPart.Value
        Dim lst = detailObj.Where(Function(p) p.heal_item_no = strHealItemNo).ToList()
        If Not String.IsNullOrEmpty(strHealPartNo) Then
            lst = lst.Where(Function(p) p.heal_part_no = strHealPartNo).ToList
        End If
        cbxHealDetailNo.DataSource = lst
        If cbxHealDetailNo.Items.Count > 0 Then
            cbxHealDetailNo.SelectedIndex = -1
            cbxHealDetailNo.SelectedIndex = 0
        End If

        'txtDetailNo.Text = strHealItemNo
        'txtDetailName.Text = cbxHealItemNo.Text
    End Sub

    Private Sub cbxHealItemNo_SelectionChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cbxHealItemNo.SelectionChanged
        If cbxHealItemNo.SelectedIndex > -1 Then
            LoadHealParts()
            'LoadHealDetailsItems()
            txtItemNo.Text = CType(cbxHealItemNo.SelectedItem.ListObject, heal_item).heal_item_no
            txtItemName.Text = CType(cbxHealItemNo.SelectedItem.ListObject, heal_item).item_name
        Else
            txtItemNo.Text = String.Empty
            txtItemName.Text = String.Empty
        End If
    End Sub

    Private Sub cbxHealDetailNo_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxHealDetailNo.ValueChanged
        'If cbxHealDetailNo.SelectedIndex > -1 Then
        '    ucViewDetail.Enabled = True
        '    btnAdd.Enabled = True
        '    LoadItemDetailInfo()
        'Else
        '    ucViewDetail.Enabled = False
        '    txtDetailNo.Text = String.Empty
        '    txtDetailName.Text = String.Empty
        'End If
    End Sub

    Dim SaleMethods As List(Of sys_sale_method)
    Dim SaleTypes As List(Of sys_sale_type)

    Sub LoadItemDetailInfo()
        If cbxHealDetailNo.SelectedIndex > -1 Then
            Dim strHealDetailNo As String = cbxHealDetailNo.Value
            txtDetailNo.Text = strHealDetailNo
            txtDetailName.Text = cbxHealDetailNo.Text

            Dim qryDetail = pnlItemDetail.Controls.Find("ucViewItem", False)
            If qryDetail.Count > 0 Then
                qryDetail(0).Visible = False
            End If

            Dim obj As heal_detail = detailObj.Where(Function(p) p.heal_detail_no = strHealDetailNo).FirstOrDefault
            Dim uc As ucViewHealDetail = Nothing
            If obj IsNot Nothing Then

                Dim heal_detail_no As String = obj.heal_detail_no
                Dim tlst = EventComboList.Where(Function(p) p.heal_detail_no = heal_detail_no).ToList
                obj.event_combo_count = tlst.Count

                If Not String.IsNullOrEmpty(obj.img_id) Then
                    PbxItem.Image = obj.image_content
                    PbxItem.Tag = obj.img_id
                Else
                    PbxItem.Tag = Nothing
                    PbxItem.Image = My.Resources.no_picture
                End If

                Dim qry = pnlItemDetail.Controls.Find("ucViewDetail", False)
                If qry.Count > 0 Then
                    uc = pnlItemDetail.Controls.Find("ucViewDetail", False)(0)

                    If uc.SaleMethods Is Nothing Then
                        uc.SaleMethods = SaleMethods
                    End If
                    If uc.SaleTypes Is Nothing Then
                        uc.SaleTypes = SaleTypes
                    End If
                    uc.LoadInit()
                    uc.LoadData(obj)
                Else
                    uc = New ucViewHealDetail()
                    uc.UpdateScreen(obj)
                    uc.Name = "ucViewDetail"
                    uc.Dock = DockStyle.Fill

                    uc.SaleMethods = SaleMethods
                    uc.SaleTypes = SaleTypes

                    uc.LoadInit()
                    pnlItemDetail.Controls.Add(uc)
                End If
                uc.StopUnitLowerThanBasePrice = obj.StopUnitLessThanBasePrice

                uc.Visible = True
            Else
                pnlItemDetail.Controls.Clear()
                uc = New ucViewHealDetail With {
                    .Name = "ucViewDetail",
                    .Dock = DockStyle.Fill,
                    .SaleMethods = SaleMethods,
                    .SaleTypes = SaleTypes
                }
                uc.LoadInit()
                pnlItemDetail.Controls.Add(uc)
            End If
        End If

    End Sub

    Private Sub PbxItem_Click(sender As System.Object, ByVal e As System.EventArgs)
        'If pbxItem.Tag IsNot Nothing Then
        '    Dim ucViewer As New ImageRepository.ViewImage()

        'End If
    End Sub

    Private Sub btnHealItemNoInfo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If cbxHealItemNo.SelectedIndex > -1 Then
            LoadMasterInfo(sender)
        End If

    End Sub

    Sub LoadMasterInfo(ByVal sender As Object)
        Dim uc As ucViewHealMaster = Nothing
        Dim qryDetail = pnlItemDetail.Controls.Find("ucViewDetail", False)
        If qryDetail.Count > 0 Then
            qryDetail(0).Visible = False
        End If

        Dim obj As Object = Nothing
        Select Case CType(sender, Infragistics.Win.Misc.UltraButton).Name
            Case "btnHealItemNoInfo"
                Dim HealItemNo As String = cbxHealItemNo.Value
                obj = itemObj.Where(Function(p) p.heal_item_no = HealItemNo).FirstOrDefault
            Case "btnHealNoInfo"
                Dim HealNo As String = cbxHealNo.Value
                obj = MasterObj.Where(Function(p) p.heal_no = HealNo).FirstOrDefault
        End Select

        If obj IsNot Nothing Then
            Dim qry = pnlItemDetail.Controls.Find("ucViewItem", False)
            If qry.Count > 0 Then
                uc = pnlItemDetail.Controls.Find("ucViewItem", False)(0)
                uc.LoadData(obj)
            Else
                uc = New ucViewHealMaster(obj) With {
                    .Name = "ucViewItem",
                    .Dock = DockStyle.Fill
                }
                Try
                    pnlItemDetail.Controls.Add(uc)
                Catch ex As Exception

                End Try

            End If
            uc.Visible = True
        Else
            uc = New ucViewHealMaster With {
                .Name = "ucViewItem",
                .Dock = DockStyle.Fill
            }
            pnlItemDetail.Controls.Add(uc)
        End If

    End Sub

    Private Sub btnHealNoInfo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If cbxHealNo.SelectedIndex > -1 Then
            LoadMasterInfo(sender)
        End If
    End Sub


    Private Sub btnDetailInfo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDetailInfo.Click
        LoadItemDetailInfo()
    End Sub

    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdd.Click
        If Not CurrentUser.instance.LoginInfo.HasPosition("系統管理員") Then
            If OrderFactory.CurrentFormMode <> Factory.enuFormMode.Create Then
                If OrderHeader IsNot Nothing Then
                    If OrderHeader IsNot Nothing AndAlso
                       DateTime.Now.Subtract(OrderHeader.create_date).TotalDays > 10 Then
                        MessageBox.Show("訂單建立已超過10日,無法再新增項目。" & vbCrLf & "建議另新增訂單", "系統提示", MessageBoxButtons.OK)
                        Exit Sub
                    End If
                End If
            End If
        End If

        Dim qry = pnlItemDetail.Controls.Find("ucViewDetail", False)
        Dim uc As ucViewHealDetail
        If cbxHealDetailNo.SelectedIndex < 0 Then
            MessageBox.Show(Factory.LanguageTo("請先選取療程項目"), Factory.LanguageTo("系統提示"), MessageBoxButtons.OK)
            Exit Sub
        End If
        Dim heal_detail_no As String = ""
        If qry.Count > 0 Then
            Dim lst As New List(Of ord010_item)
            Dim pkey As Guid = Guid.NewGuid

            uc = pnlItemDetail.Controls.Find("ucViewDetail", False)(0)
            Dim obj As ord010_item = uc.GetCurrentInfo()
            obj.pkey = pkey
            obj.heal_no = cbxHealNo.Value
            Dim heal_no = obj.heal_no
            obj.heal_item_no = cbxHealItemNo.Value
            obj.heal_part_no = cbxHealPart.Value
            obj.heal_detail_no = cbxHealDetailNo.Value

            obj.ord_pkey = OrderHeader.pkey
            obj.master_name = CType(cbxHealNo.SelectedItem.ListObject, heal_master).item_name '  txtMasterName.Value
            obj.item_name = CType(cbxHealItemNo.SelectedItem.ListObject, heal_item).item_name 'txtItemName.Value
            obj.detail_name = CType(cbxHealDetailNo.SelectedItem.ListObject, heal_detail).detail_name  'txtItemName.Value
            obj.part_name = CType(cbxHealPart.SelectedItem.ListObject, heal_part).item_name

            obj.create_id = CurrentUser.instance.LoginInfo.emp_id
            obj.create_date = Factory.ServerDateTime
            obj.photo_track = "0/0"
            obj.detail_full_name = String.Format("{0}/{1}/{2}/{3}", obj.master_name, obj.item_name, obj.part_name, obj.detail_name)
            obj.full_name = String.Format("{0}/{1}/{2}/{3}", obj.master_name, obj.item_name, obj.part_name, obj.detail_name)

            obj.therapy_status = "TU"
            obj.RecordState = BaseBeauty.enuRecordState.Inserted
            heal_detail_no = obj.heal_detail_no
            Dim dtl = detailObj.Where(Function(p) p.heal_detail_no = heal_detail_no).FirstOrDefault
            If dtl IsNot Nothing Then
                obj.log_type = dtl.log_type
            Else
                obj.log_type = Treatment.instance.GetLogType(obj.heal_detail_no)
            End If
            obj.unit = uc.txtUnit.Text


            Dim mstObj = MasterObj.Where(Function(p) p.heal_no = heal_no).FirstOrDefault
            If mstObj IsNot Nothing AndAlso mstObj.event_combo Then
                Dim ecList As New List(Of heal_event_combo)
                Dim tlst = EventComboList.Where(Function(p) p.heal_detail_no = heal_detail_no).ToList
                If tlst.Count > 0 Then
                    '有設定活動套組
                    Dim cols = Factory.GetDataColumns(Factory.ConnStr, "heal_event_combo")
                    For Each item In tlst
                        Dim tmp = Factory.CloneProperties(Of heal_event_combo)(cols, item)
                        ecList.Add(tmp)
                    Next

                    Dim frmEvent As New frm活動套組選單 With {
                        .ParentItem = obj,
                        .intQty = obj.qty,
                        .eventComboList = ecList
                    }
                    If frmEvent.ShowDialog(Me) <> DialogResult.OK Then
                        Exit Sub
                    End If
                    ecList = frmEvent.eventComboList
                    uc.txtQty.Text = frmEvent.intQty

                    AddEventComboList(pkey, ecList)
                    obj.qty = uc.txtQty.Text
                    obj.sale_count = obj.qty

                    obj.sale_price = uc.txtSalePrice.Text
                    Dim sale_price = obj.sale_price

                    obj.defined_price = uc.txtDefinedPrice.Text
                    obj.base_price = uc.txtBasePrice.Text

                    uc.cboSaleType.Value = "B"

                    '計算活動套組子項銷售價格
                    計算活動套組子項銷售價格(pkey, sale_price, OrderItems, ProdItems)

                Else
                    '視為一般項目
                    uc.cboSaleType.Value = "S"
                End If
            Else
                uc.cboSaleType.Value = "S"
            End If
            uc.cboSaleType.ReadOnly = False

            If uc.StopUnitLowerThanBasePrice Then
                If obj.sale_price < obj.base_price Then
                    If Not CurrentUser.instance.LoginInfo.HasPosition("系統管理員") Then
                        MessageBox.Show("銷售金額低於底價金額，不允許新增" & vbCrLf & "請找權責主管處理", "系統警告", MessageBoxButtons.OK)
                        Return
                    End If
                End If
            End If


            OrderItems.Add(obj)

            LoadGrdItems()
            uc.cboSaleType_SelectionChangeCommitted(Nothing, Nothing)
        End If
    End Sub

    Sub 計算活動套組子項銷售價格(parent_pkey As Guid, sale_price As Integer, ByRef hItems As List(Of ord010_item), ByRef pItems As List(Of ord020_item))
        Dim evlst = hItems.Where(Function(p) p.parent_pkey.HasValue AndAlso p.parent_pkey.Value = parent_pkey).ToList()
        Dim pdlst = pItems.Where(Function(p) p.parent_pkey.HasValue AndAlso p.parent_pkey.Value = parent_pkey).ToList()

        Dim totalEventPrice = evlst.Where(Function(p) p.event_price.HasValue).Sum(Function(p) p.event_price.Value)
        totalEventPrice += pdlst.Where(Function(p) p.event_price.HasValue).Sum(Function(p) p.event_price.Value)

        Dim total_index = evlst.Count + pdlst.Count
        Dim curr_index As Integer = 0
        Dim sum_price As Integer = 0
        For Each item In evlst
            curr_index += 1
            If Not item.event_price.HasValue Then
                item.event_price = 0
            End If
            Dim event_price = item.event_price
            Dim event_sale_price As Integer = 0
            If totalEventPrice > 0 Then
                If curr_index >= total_index Then
                    event_sale_price = sale_price - sum_price
                Else
                    event_sale_price = sale_price * (event_price / totalEventPrice)
                End If
            End If
            item.event_sale_price = event_sale_price
            sum_price += event_sale_price
        Next

        For Each item In pdlst
            curr_index += 1
            If Not item.event_price.HasValue Then
                item.event_price = 0
            End If
            Dim event_price = item.event_price
            Dim event_sale_price As Integer = 0
            If totalEventPrice > 0 Then
                If curr_index >= total_index Then
                    event_sale_price = sale_price - sum_price
                Else
                    event_sale_price = sale_price * event_price / totalEventPrice
                End If
            End If
            item.event_sale_price = event_sale_price
            sum_price += event_sale_price
        Next
    End Sub

    Sub AddEventComboList(pkey As Guid, lst As List(Of heal_event_combo))
        For Each ec In lst
            Dim item_type As String = ec.item_type
            Select Case item_type
                Case "H"
                    Dim obj As New ord010_item With {
                        .pkey = Guid.NewGuid,
                        .heal_no = "",
                        .heal_item_no = "", '
                        .ord_pkey = OrderHeader.pkey,
                        .master_name = ec.master_name,
                        .item_name = ec.item_name,
                        .detail_name = ec.detail_name,
                        .create_id = CurrentUser.instance.LoginInfo.emp_id,
                        .create_date = Factory.ServerDateTime,
                        .photo_track = "0/0",
                        .detail_full_name = ec.full_name,
                        .full_name = ec.full_name,
                        .log_type = ec.log_type,
                        .therapy_status = "TU",
                        .qty = ec.qty,
                        .sale_count = ec.sale_count,
                        .sale_price = ec.sale_price,
                        .discount = ec.discount,
                        .defined_price = ec.defined_price
                    }
                    Dim sale_type_name As String = LookupFactory.GetSaleType(ec.sale_type)
                    obj.sale_type = ec.sale_type
                    obj.sale_type_name = sale_type_name
                    obj.method_code = ec.method_code
                    obj.heal_detail_no = ec.heal_detail_no_rel
                    obj.base_price = 0
                    obj.parent_pkey = pkey

                    Dim sale_method As String = ""
                    Select Case ec.method_code
                        Case "S"
                            sale_method = "單次"
                        Case "P"
                            sale_method = "療程"
                    End Select
                    obj.sale_method = sale_method
                    obj.event_no = ec.heal_detail_no
                    obj.event_price = ec.event_price

                    obj.RecordState = BaseBeauty.enuRecordState.Inserted
                    OrderItems.Add(obj)
                Case "P"
                    Dim orderItemObj = New ord020_item With {
                        .pkey = Guid.NewGuid,
                        .orderP_num = OrderHeader.order_num,
                        .RecordState = BaseBeauty.enuRecordState.Inserted,
                        .prod_no = ec.prod_no,
                        .prod_name = ec.prod_name,
                        .prod_spec = ec.prod_spec,
                        .prod_unit = ec.prod_unit,
                        .qty = ec.qty,
                        .sale_price = ec.sale_price,
                        .discount = ec.discount,
                        .defined_price = ec.defined_price,
                        .base_price = 0,
                        .full_name = ec.full_name,
                        .parent_pkey = pkey,
                        .root_name = ec.root_name,
                        .sub_cat_name = ec.sub_cat_name
                    }
                    Dim sale_type_name As String = LookupFactory.GetSaleType(ec.sale_type)
                    orderItemObj.sale_type = ec.sale_type
                    orderItemObj.sale_type_name = sale_type_name
                    orderItemObj.unit_price = 0
                    orderItemObj.is_deleted = False
                    orderItemObj.event_no = ec.heal_detail_no
                    orderItemObj.event_price = ec.event_price

                    ProdItems.Add(orderItemObj)
                    'Dim isExisted As Boolean = False
                    Dim gr As UltraGridRow = Nothing
                    gr = grdProdList.Rows.Band.AddNew
                    Dim dr As UltraDataRow = gr.ListObject
                    gr.Tag = orderItemObj
                    dr.Tag = orderItemObj

                    With orderItemObj
                        gr.Cells("pkey").Value = .pkey
                        gr.Cells("orderP_num").Value = .orderP_num
                        gr.Cells("prod_no").Value = .prod_no
                        gr.Cells("prod_name").Value = .prod_name
                        gr.Cells("prod_spec").Value = .prod_spec
                        gr.Cells("prod_unit").Value = .prod_unit

                        gr.Cells("qty").Value = .qty
                        gr.Cells("unit_price").Value = .unit_price
                        If Not .defined_price.HasValue Then
                            .defined_price = 0
                        End If
                        gr.Cells("defined_price").Value = .defined_price
                        gr.Cells("sale_type").Value = orderItemObj.sale_type_name
                        gr.Cells("sale_price").Value = .sale_price
                        If Not .base_price.HasValue Then
                            .base_price = 0
                        End If
                        gr.Cells("base_price").Value = .base_price

                        If .shared_payment.HasValue Then
                            gr.Cells("shared_payment").Value = .shared_payment
                        End If
                        gr.Update()
                    End With
            End Select
        Next
    End Sub

    Private Sub grdItems_BeforeRowsDeleted(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs) Handles grdItems.BeforeRowsDeleted
        e.DisplayPromptMsg = False

        Dim gr As UltraGridRow = e.Rows(0)
        Dim itm As ord010_item = gr.Tag
        If itm IsNot Nothing Then
            If itm.parent_pkey.HasValue Then
                MessageBox.Show("不可直接移除活動套組細項" & vbCrLf & "請由活動套組主項移除", "警告", MessageBoxButtons.OK)
                e.Cancel = True
                Exit Sub
            End If
        End If

        Dim pkey As Guid = gr.Cells("pkey").Value
        Dim obj = OrderItems.Where(Function(p) p.pkey = pkey).FirstOrDefault
        Dim dr As UltraDataRow = gr.ListObject

        If obj IsNot Nothing Then
            If Not obj.shared_payment.HasValue Then
                obj.shared_payment = 0
            End If
            If obj.shared_payment > 0 Then
                MessageBox.Show("欲刪除的項目仍有收款分配" & vbCrLf & "請先移除收款分配後再移除項目")
                e.Cancel = True
                Exit Sub
            End If

            Dim deleteMessage As String = String.Format("確定移除此筆項目 [{0}]?" & vbCrLf & vbCrLf & "療程名稱:{1}", obj.heal_detail_no, obj.detail_full_name)
            Dim parent_pkey As Guid?
            If itm.sale_type = "B" AndAlso Not itm.parent_pkey.HasValue Then
                deleteMessage &= vbCrLf & "**活動套組細項會一併移除**"
                parent_pkey = obj.pkey
            End If
            If MessageBox.Show(deleteMessage, "移除警告", MessageBoxButtons.OKCancel) = DialogResult.OK Then
                If obj.ckey.HasValue Then
                    Dim ckey As Guid = obj.ckey
                    Dim lst = OrderItems.Where(Function(p) p.parent_ckey.HasValue AndAlso p.parent_ckey = ckey).ToList
                    For Each item In lst
                        item.parent_ckey = Nothing
                    Next
                End If
                obj.RecordState = BaseBeauty.enuRecordState.Deleted

                If parent_pkey.HasValue Then
                    Dim childEventHItems = OrderItems.Where(Function(p) p.parent_pkey.HasValue AndAlso p.parent_pkey = parent_pkey.Value).ToList
                    For Each item In childEventHItems
                        item.RecordState = BaseBeauty.enuRecordState.Deleted
                    Next
                    Dim childEventPItems = ProdItems.Where(Function(p) p.parent_pkey = parent_pkey.Value).ToList
                    For Each item In childEventPItems
                        item.RecordState = BaseBeauty.enuRecordState.Deleted
                    Next
                End If


            Else
                e.Cancel = True
            End If
        End If

    End Sub

    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        DeleteCurrentRow()
        'If grdItems.ActiveRow IsNot Nothing Then
        '    grdItems.ActiveRow.Delete(False)
        'End If
    End Sub

    Sub DeleteCurrentRow()
        If grdItems.ActiveRow IsNot Nothing Then
            Dim gr = grdItems.ActiveRow
            If gr.HasParent Then
                Exit Sub
            End If
            gr.Delete(False)
        End If

    End Sub

    Private Sub grdItems_AfterRowActivate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles grdItems.AfterRowActivate
        btnDelete.Enabled = True
    End Sub

    Private Sub btnHealNoInfo_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHealNoInfo.Click
        LoadMasterInfo(sender)
    End Sub

    Private Sub btnHealItemNoInfo_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHealItemNoInfo.Click
        LoadMasterInfo(sender)
    End Sub

    Sub LoadHealItems()
        dsHealItems.Rows.Clear()
        Dim lst = OrderItems.Where(Function(p) Not p.parent_pkey.HasValue AndAlso p.RecordState <> BaseBeauty.enuRecordState.Deleted).OrderBy(Function(p) p.parent_pkey).ToList()
        Dim eventlst = OrderItems.Where(Function(p) p.parent_pkey.HasValue AndAlso p.RecordState <> BaseBeauty.enuRecordState.Deleted).OrderBy(Function(p) p.parent_pkey).ToList()
        Dim eventlst_p = ProdItems.Where(Function(p) p.parent_pkey.HasValue AndAlso p.RecordState <> BaseBeauty.enuRecordState.Deleted).OrderBy(Function(p) p.parent_pkey).ToList()
        dsHealItems.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim idxI As Integer = i
            Dim gr As UltraGridRow = grdItems.Rows(i) '.Band.AddNew
            gr.Tag = lst(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = lst(i)
            With lst(i)
                Dim sale_type As String = .sale_type
                Dim parent_pkey As Guid = .pkey
                gr.Cells("pkey").Value = .pkey
                gr.Cells("ord_pkey").Value = .ord_pkey
                gr.Cells("heal_detail_no").Value = .heal_detail_no
                gr.Cells("master_name").Value = .master_name
                gr.Cells("item_name").Value = .item_name
                gr.Cells("detail_name").Value = .detail_full_name ' .detail_name
                gr.Cells("sale_method").Value = .sale_method
                gr.Cells("sale_count").Value = .sale_count
                If Not .original_sale_price.HasValue Then
                    .original_sale_price = 0
                End If
                If Not .original_discount.HasValue Then
                    .original_discount = 0
                End If
                If Not .defined_price.HasValue Then
                    .defined_price = 0
                End If
                If .ckey.HasValue Then
                    gr.Cells("sale_price").Value = .original_sale_price
                    gr.Cells("discount").Value = .original_discount
                Else
                    gr.Cells("sale_price").Value = .sale_price
                    gr.Cells("discount").Value = .discount
                End If

                gr.Cells("method_code").Value = .method_code

                If .qty.HasValue Then
                    gr.Cells("qty").Value = .qty
                End If

                gr.Cells("sale_type").Value = .sale_type_name
                If .sale_type = "B" AndAlso Not .parent_pkey.HasValue Then
                    '主項
                    gr.Cells("sale_type").Appearance.BackColor = Color.FromArgb(255, 168, 225, 168)
                End If
                If .parent_pkey.HasValue Then
                    '細項
                    gr.Cells("sale_type").Appearance.BackColor = Color.FromArgb(255, 192, 255, 192)
                End If

                If .base_price.HasValue Then
                    gr.Cells("base_price").Value = .base_price
                End If
                If .shared_payment.HasValue Then
                    gr.Cells("shared_payment").Value = .shared_payment
                End If

                gr.Cells("photo_track").Value = .photo_track
                If .ckey.HasValue Then
                    gr.Appearance.BackColor = GetCombinedTherapyColor()
                Else
                    gr.Appearance.BackColor = Drawing.Color.Transparent
                End If
                If .parent_ckey.HasValue Then
                    gr.Cells("parent_ckey").Value = .parent_ckey
                End If
                If .defined_price.HasValue Then
                    gr.Cells("defined_price").Value = .defined_price
                End If
                gr.Cells("unit").Value = .unit

                If sale_type = "B" Then
                    Dim vcList = eventlst.Where(Function(p) p.parent_pkey = parent_pkey).ToList()
                    Dim vcList_p = eventlst_p.Where(Function(p) p.parent_pkey = parent_pkey).ToList()

                    Dim total_items As Integer = vcList.Count + vcList_p.Count
                    dr.GetChildRows("event").Clear()
                    dr.GetChildRows("event").SetCount(total_items)
                    For ii As Integer = 0 To vcList.Count - 1
                        Dim dcc = vcList(ii)
                        Dim gr_vc = gr.ChildBands("event").Rows(ii)
                        Dim dr_vc As UltraDataRow = gr_vc.ListObject
                        dr_vc.SetCellValue("sale_type", dcc.sale_type_name)
                        dr_vc.SetCellValue("item_no", dcc.heal_detail_no)
                        dr_vc.SetCellValue("item_name", dcc.item_name)
                        dr_vc.SetCellValue("qty", dcc.qty)
                        dr_vc.SetCellValue("unit", dcc.unit)
                        dr_vc.SetCellValue("event_sale_price", dcc.event_sale_price)
                        dr_vc.SetCellValue("shared_payment", dcc.shared_payment)
                        gr_vc.Update()
                    Next

                    For ii As Integer = 0 To vcList_p.Count - 1
                        Dim dcc = vcList_p(ii)
                        Dim curr_index As Integer = ii + vcList.Count
                        Dim gr_vc = gr.ChildBands("event").Rows(curr_index)
                        Dim dr_vc As UltraDataRow = gr_vc.ListObject
                        dr_vc.SetCellValue("sale_type", dcc.sale_type_name)
                        dr_vc.SetCellValue("item_no", dcc.prod_no)
                        dr_vc.SetCellValue("item_name", dcc.prod_name)
                        dr_vc.SetCellValue("qty", dcc.qty)
                        Dim prod_unit As String = ""
                        prod_unit = dcc.prod_spec
                        If Not String.IsNullOrEmpty(dcc.prod_unit) Then
                            prod_unit &= "/" & dcc.prod_unit
                        End If
                        dr_vc.SetCellValue("unit", prod_unit)
                        dr_vc.SetCellValue("event_sale_price", dcc.event_sale_price)
                        dr_vc.SetCellValue("shared_payment", dcc.shared_payment)
                        gr_vc.Update()
                    Next

                    gr.Expanded = True
                End If
            End With
            gr.ExpansionIndicator = ShowExpansionIndicator.CheckOnDisplay

            gr.Update()
            If lst(i).ckey.HasValue Then
                Dim citemList = OrderItems.Where(Function(p) p.parent_ckey.HasValue AndAlso p.parent_ckey = lst(idxI).ckey).ToList()
                CType(gr.ListObject, UltraDataRow).GetChildRows("citems").SetCount(citemList.Count)
                For j As Integer = 0 To citemList.Count - 1
                    Dim drr = gr.ChildBands("citems").Rows(j)
                    drr.Tag = citemList(j)
                    drr.Cells("pkey").Value = citemList(j).pkey
                    drr.Cells("parent_ckey").Value = citemList(j).parent_ckey
                    drr.Cells("ord_pkey").Value = citemList(j).ord_pkey
                    drr.Cells("sale_method").Value = citemList(j).sale_method
                    drr.Cells("heal_detail_no").Value = citemList(j).heal_detail_no
                    drr.Cells("qty").Value = citemList(j).qty
                    drr.Cells("sale_count").Value = citemList(j).sale_count
                    drr.Cells("detail_name").Value = citemList(j).detail_full_name
                    If Not citemList(j).sale_price.HasValue Then
                        citemList(j).sale_price = 0
                    End If
                    drr.Cells("original_sale_price").Value = citemList(j).sale_price
                    If Not citemList(j).discount.HasValue Then
                        citemList(j).discount = 0
                    End If
                    drr.Cells("original_discount").Value = citemList(j).discount
                    If Not citemList(j).defined_price.HasValue Then
                        citemList(j).defined_price = 0
                    End If
                    drr.Cells("defined_price").Value = citemList(j).defined_price
                    drr.Update()
                Next
            End If
        Next
    End Sub

    Sub LoadBodyItems()
        Dim lst = ProdItems.Where(Function(p) Not p.parent_pkey.HasValue AndAlso p.RecordState <> BaseBeauty.enuRecordState.Deleted)
        dsBodyItems.Rows.Clear()
        dsBodyItems.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim gr As UltraGridRow = grdProdList.Rows(i) '.Band.AddNew()  'grdItems.Rows(i) '.Band.AddNew
            gr.Tag = lst(i)
            Dim dr As UltraDataRow = gr.ListObject
            dr.Tag = lst(i)
            With lst(i)
                gr.Cells("pkey").Value = .pkey
                gr.Cells("orderP_num").Value = .orderP_num
                gr.Cells("prod_no").Value = .prod_no
                gr.Cells("prod_name").Value = .prod_name
                gr.Cells("prod_spec").Value = .prod_spec
                gr.Cells("prod_unit").Value = .prod_unit

                gr.Cells("qty").Value = .qty
                gr.Cells("unit_price").Value = .unit_price
                If Not .defined_price.HasValue Then
                    .defined_price = 0
                End If
                gr.Cells("defined_price").Value = .defined_price
                If String.IsNullOrEmpty(.sale_type_name) Then
                    Dim qrySaleType = LookupFactory.GetSaleTypes(.sale_type).FirstOrDefault
                    If qrySaleType IsNot Nothing Then
                        .sale_type_name = qrySaleType.type_name
                    End If
                End If
                gr.Cells("sale_type").Value = .sale_type_name
                If .sale_type = "B" AndAlso Not .parent_pkey.HasValue Then
                    '主項
                    gr.Cells("sale_type").Appearance.BackColor = Color.FromArgb(255, 168, 225, 168)
                End If

                If .parent_pkey.HasValue Then
                    '細項
                    gr.Cells("sale_type").Appearance.BackColor = Color.FromArgb(255, 192, 255, 192)
                End If

                gr.Cells("sale_price").Value = .sale_price
                If Not .base_price.HasValue Then
                    .base_price = 0
                End If
                gr.Cells("base_price").Value = .base_price * .qty

                If .shared_payment.HasValue Then
                    gr.Cells("shared_payment").Value = .shared_payment
                End If
                gr.Update()
            End With
        Next
    End Sub

    Sub LoadGrdItems()
        LoadHealItems()
        LoadBodyItems()

        If dsHealItems.Rows.Count > 0 Then
            btnCombination.Enabled = True
        Else
            btnCombination.Enabled = False
        End If
    End Sub

    Private Sub cbxHealNo_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles cbxHealNo.KeyDown, cbxHealItemNo.KeyDown, cbxHealDetailNo.KeyDown
        If e.KeyCode = Keys.Enter Then
            btnAdd.PerformClick()
        End If
    End Sub

    Private Sub btnCustSelect_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCustSelect.Click
        Dim frm As New frm客戶清單 ' Selectors.frmSelectCustomer
        'Dim cust_id As String = ""
        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            If frm.ReturnItem IsNot Nothing Then
                Dim cust = frm.ReturnItem
                cust_id = cust.cust_id
                CurrentCustomer.instance.LoadCustomerInfo(cust_id)
                If CurrentCustomer.instance.CustInfo IsNot Nothing Then
                    custObj = CurrentCustomer.instance.CustInfo.instance
                    lblCustName.Text = custObj.cust_name
                    OrderHeader.cust_id = custObj.cust_id
                    OrderHeader.cust_name = custObj.cust_name

                    If cbxHealDetailNo.SelectedIndex > -1 Then
                        LoadItemDetailInfo()
                    End If
                End If
            End If
        Else
            lblCustName.Text = String.Empty
        End If
        frm.Dispose()
    End Sub

    Private Sub btnItemAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnItemAdd.Click
        If OrderFactory.CurrentFormMode <> Factory.enuFormMode.Create Then
            If OrderHeader IsNot Nothing Then
                If OrderHeader IsNot Nothing AndAlso
                   DateTime.Now.Subtract(OrderHeader.create_date).TotalDays > 10 Then
                    MessageBox.Show("訂單建立已超過10日,無法再新增項目。" & vbCrLf & "建議另新增訂單", "系統提示", MessageBoxButtons.OK)
                    Exit Sub
                End If
            End If
        End If

        Dim frm As New Selectors.frmSelectSaleItems

        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            Dim orderItemObj = frm.orderObj
            orderItemObj.pkey = Guid.NewGuid
            orderItemObj.orderP_num = OrderHeader.order_num
            orderItemObj.RecordState = BaseBeauty.enuRecordState.Inserted
            orderItemObj.is_deleted = False
            ProdItems.Add(orderItemObj)
            'Dim isExisted As Boolean = False
            Dim gr As UltraGridRow = Nothing
            gr = grdProdList.Rows.Band.AddNew
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = orderItemObj
            dr.Tag = orderItemObj

            With orderItemObj
                gr.Cells("pkey").Value = .pkey
                gr.Cells("orderP_num").Value = .orderP_num
                gr.Cells("prod_no").Value = .prod_no
                gr.Cells("prod_name").Value = .prod_name
                gr.Cells("prod_spec").Value = .prod_spec
                gr.Cells("prod_unit").Value = .prod_unit

                gr.Cells("qty").Value = .qty
                gr.Cells("unit_price").Value = .unit_price
                If Not .defined_price.HasValue Then
                    .defined_price = 0
                End If
                gr.Cells("defined_price").Value = .defined_price

                Dim qrySaleType = LookupFactory.GetSaleTypes(.sale_type).FirstOrDefault
                If qrySaleType IsNot Nothing Then
                    orderItemObj.sale_type_name = qrySaleType.type_name
                End If
                gr.Cells("sale_type").Value = orderItemObj.sale_type_name


                gr.Cells("sale_price").Value = .sale_price
                If Not .base_price.HasValue Then
                    .base_price = 0
                End If
                gr.Cells("base_price").Value = .base_price

                If .shared_payment.HasValue Then
                    gr.Cells("shared_payment").Value = .shared_payment
                End If
                gr.Update()
            End With

        End If
        frm.Dispose()
    End Sub

    Private Sub btnItemRemove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnItemRemove.Click
        If grdProdList.ActiveRow IsNot Nothing Then
            Dim itm As ord020_item = grdProdList.ActiveRow.Tag
            If itm IsNot Nothing Then
                If itm.parent_pkey.HasValue Then
                    MessageBox.Show("不可直接移除活動套組細項" & vbCrLf & "請由活動套組主項移除", "警告", MessageBoxButtons.OK)
                    Exit Sub
                End If
            End If
            grdProdList.ActiveRow.Delete(False)
        End If
    End Sub

    Private Sub grdProdList_BeforeRowsDeleted(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs) Handles grdProdList.BeforeRowsDeleted
        e.DisplayPromptMsg = False
        Dim pkey As Guid = e.Rows(0).GetCellValue("pkey")
        Dim prod_no As String = e.Rows(0).GetCellValue("prod_no")
        Dim prod_name As String = e.Rows(0).GetCellValue("prod_name")
        Dim qty As Integer = e.Rows(0).GetCellValue("qty")

        For Each item In e.Rows
            If Not CType(item.Tag, ord020_item).shared_payment.HasValue Then
                CType(item.Tag, ord020_item).shared_payment = 0
            End If
            If CType(item.Tag, ord020_item).shared_payment > 0 Then
                MessageBox.Show("欲刪除的項目仍有收款分配" & vbCrLf & "請先移除收款分配後再移除項目")
                e.Cancel = True
                Exit Sub
            End If
        Next

        If InvFactory.instance.CheckOrderItemIsClaimed(pkey) Then
            MessageBox.Show("此產品已被領貨, 不得移除" & vbCrLf & "如果要移除項目, 請先至 [訂單領貨作業] 移除已領出的項目", "系統警告", MessageBoxButtons.OK)
            e.Cancel = True
        ElseIf MessageBox.Show(String.Format("產品代碼:{0}" & vbCrLf & "產品名稱:{1}" & vbCrLf & "訂購數量:{2}" & vbCrLf & vbCrLf & "確定移除此項目?", prod_no, prod_name, qty), "移除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
            e.Cancel = True
        Else
            Dim qry = ProdItems.Where(Function(p) p.pkey = pkey).FirstOrDefault
            If qry IsNot Nothing Then
                qry.is_deleted = True
                qry.RecordState = BaseBeauty.enuRecordState.Deleted
            End If
        End If
    End Sub

    Private Sub grdProdList_ClickCellButton(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdProdList.ClickCellButton
        Select Case e.Cell.Column.Key
            Case "is_claimed1"
                If e.Cell.Row.Cells("is_claimed").Value Is Nothing Then
                    e.Cell.Row.Cells("is_claimed").Value = True
                Else
                    e.Cell.Row.Cells("is_claimed").Value = Not e.Cell.Row.Cells("is_claimed").Value
                End If

                If e.Cell.Row.Cells("is_claimed").Value Then
                    e.Cell.Row.Cells("is_claimed1").ButtonAppearance.BackColor = Color.FromArgb(255, 225, 225, 225)
                Else
                    e.Cell.Row.Cells("is_claimed1").ButtonAppearance.BackColor = Color.FromArgb(255, 255, 192, 192)
                End If
            Case "btnImage"
                Dim img_id As String = e.Cell.Row.GetCellValue("img_id")
                If Not String.IsNullOrEmpty(img_id) Then
                    Dim frm As New ViewImage
                    Dim irObj = ImageFactory.GetImageByID(img_id)
                    frm.SetImage(irObj)
                    frm.ShowDialog(Me)
                End If
        End Select
    End Sub

    Private Sub UltraCalcManager1_FormatValue(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinCalcManager.FormatValueEventArgs) Handles UltraCalcManager1.FormatValue
        Select Case e.Control.Name
            Case "lblTotalPrice"
                If IsNumeric(e.Value) Then
                    e.Value = Convert.ToInt32(e.Value).ToString("#,##0")
                End If
            Case "lblTotalBasePrice"
                If IsNumeric(e.Value) Then
                    e.Value = Convert.ToInt32(e.Value).ToString("#,##0")
                End If
            Case "lblPerc"
                If IsNumeric(e.Value) Then
                    If Convert.ToDecimal(e.Value) < 1 Then
                        lblTotalPrice.Appearance.BackColor = Drawing.Color.FromArgb(255, 255, 204, 204)
                        'Dim floorPerc As Integer = 0
                        'For Each item In Factory.GetBasePriceConfigs
                        '    Select Case item.item_no
                        '        Case 1
                        '            floorPerc = item.floor_perc
                        '        Case 2

                        '    End Select
                        'Next

                        'If Convert.ToDecimal(e.Value) * 100 < floorPerc Then
                        '    lblTotalPrice.Appearance.BackColor = Drawing.Color.FromArgb(255, 255, 204, 204)
                        'Else
                        '    lblTotalPrice.Appearance.BackColor = Drawing.Color.Transparent
                        'End If

                        'lblPerc.Visible = True
                        e.Value = Convert.ToDecimal(e.Value).ToString("0%")
                    Else
                        e.Value = ""
                    End If
                Else
                    lblTotalPrice.Appearance.BackColor = Drawing.Color.Transparent
                End If
        End Select
    End Sub

    Private Sub grdProdList_InitializeRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.InitializeRowEventArgs) Handles grdProdList.InitializeRow

    End Sub

    Private Sub grdItems_ClickCellButton(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdItems.ClickCellButton
        Select Case e.Cell.Column.Key
            'Case "photo_track"
            '    If custObj Is Nothing Then
            '        Factory.ShowBalloonTip("請先指定訂單客戶")
            '        Exit Sub
            '    ElseIf String.IsNullOrEmpty(orderHeader.order_num) Then
            '        Factory.ShowBalloonTip("需先產生訂單(編號)後,方可檢視/修改影像追蹤")
            '        Exit Sub
            '    End If
            '    Dim frm As New frmCustPhotoLibrary
            '    frm.custObj = custObj
            '    frm.orderHeader = orderHeader
            '    frm.detailItem = e.Cell.Row.Tag
            '    If frm.ShowDialog = DialogResult.OK Then
            '        e.Cell.Value = frm.GetPhotoTrackCount
            '    End If
        End Select
    End Sub

    Private Sub btnCombination_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCombination.Click
        Dim frmCItem As New frmCombinedHealItems()
        Dim lst As New List(Of ord010_item)
        Dim dcs = Factory.GetDataColumns(Factory.ConnStr, "ord010_items")
        For Each item In OrderItems.Where(Function(p) Not p.ckey.HasValue AndAlso Not p.parent_ckey.HasValue).ToList()
            Dim newItem = Factory.CloneProperties(Of ord010_item)(dcs, item)
            lst.Add(newItem)
        Next
        frmCItem.ordItems = lst
        If frmCItem.ShowDialog() = DialogResult.OK Then
            Dim ckey As Guid = frmCItem.combinedItem.ckey
            OrderItems.Add(frmCItem.combinedItem)

            Dim citemList = frmCItem.ordItems.Where(Function(p) p.parent_ckey.HasValue AndAlso p.parent_ckey = ckey).ToList()
            Dim item_pkey As Guid
            For Each item In citemList
                item_pkey = item.pkey
                Dim itemObj = OrderItems.Where(Function(p) p.pkey = item_pkey).FirstOrDefault
                If itemObj IsNot Nothing Then
                    itemObj.original_sale_price = itemObj.sale_price
                    itemObj.sale_price = 0
                    itemObj.original_discount = itemObj.discount
                    itemObj.discount = 0
                    itemObj.parent_ckey = item.parent_ckey
                End If
            Next

            LoadHealItems()
        End If
    End Sub

    Private Sub grdItems_DoubleClickRow(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles grdItems.DoubleClickRow
        Select Case e.Row.Band.Key
            Case "healItems"
                Dim healItem = CType(e.Row.Tag, ord010_item)
                If healItem.ckey.HasValue Then
                    Dim ckey As Guid = healItem.ckey
                    Dim frmCItem As New frmCombinedHealItems()
                    Dim lst As New List(Of ord010_item)
                    Dim dcs = Factory.GetDataColumns(Factory.ConnStr, "ord010_items")
                    For Each item In OrderItems.Where(Function(p) Not p.ckey.HasValue AndAlso Not p.parent_ckey.HasValue).ToList
                        Dim newItem = Factory.CloneProperties(Of ord010_item)(dcs, item)
                        lst.Add(newItem)
                    Next
                    For Each item In OrderItems.Where(Function(p) (p.ckey.HasValue AndAlso p.ckey = ckey) OrElse (p.parent_ckey.HasValue AndAlso p.parent_ckey = ckey)).ToList()
                        Dim newItem = Factory.CloneProperties(Of ord010_item)(dcs, item)
                        lst.Add(newItem)
                        If item.ckey.HasValue Then
                            frmCItem.combinedItem = newItem
                        End If
                    Next

                    frmCItem.ordItems = lst
                    If frmCItem.ShowDialog() = DialogResult.OK Then
                        Dim citem = OrderItems.Where(Function(p) p.ckey.HasValue AndAlso p.ckey = frmCItem.combinedItem.ckey).FirstOrDefault
                        If citem IsNot Nothing Then
                            With frmCItem.combinedItem
                                citem.heal_detail_no = .heal_detail_no
                                citem.sale_price = .sale_price
                                citem.sale_count = .sale_count
                                citem.combined_name = .combined_name
                                citem.closed_date = .closed_date
                                citem.closed_emp_id = .closed_emp_id
                                citem.detail_full_name = .combined_name
                                citem.detail_name = .combined_name
                                citem.qty = .qty
                                citem.method_code = .method_code
                                citem.sale_method = .sale_method
                                citem.sale_type = .sale_type
                            End With
                        Else
                            OrderItems.Add(frmCItem.combinedItem)
                            ckey = frmCItem.combinedItem.ckey
                        End If

                        Dim citemList = frmCItem.ordItems.Where(Function(p) p.parent_ckey.HasValue AndAlso p.parent_ckey = ckey).ToList()
                        Dim item_pkey As Guid
                        For Each item In citemList
                            item_pkey = item.pkey
                            Dim itemObj = OrderItems.Where(Function(p) p.pkey = item_pkey).FirstOrDefault
                            If itemObj IsNot Nothing Then
                                itemObj.sale_price = item.sale_price
                                itemObj.original_sale_price = item.original_sale_price
                                itemObj.discount = item.discount
                                itemObj.original_discount = item.original_discount

                                If item.parent_ckey.HasValue Then
                                    itemObj.parent_ckey = item.parent_ckey
                                End If
                            End If
                        Next

                        Dim availList = frmCItem.ordItems.Where(Function(p) Not p.ckey.HasValue AndAlso Not p.parent_ckey.HasValue).ToList()
                        For Each item In availList
                            item_pkey = item.pkey
                            Dim itemObj = OrderItems.Where(Function(p) p.pkey = item_pkey).FirstOrDefault
                            If itemObj IsNot Nothing Then
                                itemObj.ckey = item.ckey
                                itemObj.parent_ckey = item.parent_ckey
                                itemObj.sale_price = item.sale_price
                                itemObj.original_sale_price = item.original_sale_price
                                itemObj.discount = item.discount
                                itemObj.original_discount = item.original_discount
                            End If
                        Next
                        LoadHealItems()
                    End If
                End If
        End Select
    End Sub

    Private Sub bsOrder_Items_RowAdded(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinDataSource.RowAddedEventArgs) Handles dsHealItems.RowAdded

    End Sub

    Private Sub bsOrder_Items_RowDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinDataSource.RowDeletedEventArgs) Handles dsHealItems.RowDeleted

    End Sub

    Private Sub grdItems_AfterRowsDeleted(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdItems.AfterRowsDeleted
        'orderItems.Remove(obj)
        LoadGrdItems()

        If OrderItems.Where(Function(p) p.RecordState <> BaseBeauty.enuRecordState.Deleted).ToList.Count > 0 Then
            If grdItems.Rows.Count > 0 Then
                grdItems.Rows(0).Selected = True
            End If
        Else
            btnDelete.Enabled = False
        End If
    End Sub

    Private Sub grdProdList_Paint(sender As Object, e As PaintEventArgs) Handles grdProdList.Paint
        If grdProdList.ActiveRow IsNot Nothing Then
            btnItemRemove.Enabled = True
        Else
            btnItemRemove.Enabled = False
        End If

        UpdatePricePanel()
    End Sub

    Private _EventComboList As List(Of heal_event_combo)
    Public Property EventComboList() As List(Of heal_event_combo)
        Get
            Return _EventComboList
        End Get
        Set(ByVal value As List(Of heal_event_combo))
            _EventComboList = value
        End Set
    End Property

    Private Sub bwInitLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwInitLoad.DoWork
        If MasterObj Is Nothing Then
            MasterObj = BeautyBase.Treatment.instance.GetHealMasters()
            For Each item In MasterObj
                If item.event_combo Then
                    item.ItemNamewNo = String.Format("{1}-[x]{0}", item.item_name, item.heal_no)
                Else
                    item.ItemNamewNo = String.Format("{1}-{0}", item.item_name, item.heal_no)
                End If

            Next
        End If
        If itemObj Is Nothing Then
            itemObj = Treatment.instance.GetHealItems
            For Each item In itemObj
                item.ItemNamewNo = String.Format("{1}-{0}", item.item_name, item.heal_item_no.Replace(item.heal_no & "-", "").PadLeft(2, "0"))
            Next
        End If

        If EventComboList Is Nothing Then
            EventComboList = Treatment.instance.GetEventComboList
        End If

        If PartList Is Nothing Then
            PartList = Treatment.instance.GetHealParts(False)
            For Each item In PartList
                If String.IsNullOrEmpty(item.item_name) Then
                    item.ItemNamewNo = String.Format("{1}-{0}", "未設定", item.heal_part_no)
                Else
                    item.ItemNamewNo = String.Format("{1}-{0}", item.item_name, item.heal_part_no)
                End If
            Next

        End If

        If detailObj Is Nothing Then
            detailObj = Treatment.instance.GetHealDetails
            For Each item In detailObj
                Dim arr = item.heal_detail_no.Split("-")
                If arr.Count > 0 Then
                    detail_no = arr(arr.Count - 1)
                Else
                    detail_no = item.heal_detail_no
                End If
                Dim detail_name As String = ""
                detail_name = (item.detail_name & "").Trim()
                If String.IsNullOrEmpty(detail_name) Then
                    detail_name = "未設定"
                End If
                item.DetailNamewNo = String.Format("{0}-{1}", detail_no, detail_name)
                Dim heal_detail_no As String = item.heal_detail_no
                Dim heal_no As String = item.heal_no
                If item.event_combo Then
                    item.DetailNamewNo = String.Format("{0}-{1}[{2}]", detail_no, detail_name, item.event_combo_count)
                End If
            Next
        End If

        If OrderHeader Is Nothing Then
            OrderHeader = New ord010 With {
                .pkey = Guid.NewGuid
            }
            If CurrentCustomer.instance.CustInfo IsNot Nothing Then
                OrderHeader.cust_id = CurrentCustomer.instance.CustInfo.instance.cust_id
            End If
            OrderHeader.create_id = CurrentUser.instance.LoginInfo.emp_id
            OrderHeader.create_name = CurrentUser.instance.LoginInfo.emp_name
            OrderHeader.create_date = Factory.ServerDateTime
            OrderHeader.is_active = True
            OrderHeader.photoshot_compare = True
            OrderHeader.phone_afterservice = True

            OrderItems = New List(Of ord010_item)
            'grdItems.DataSource = orderItems

            orderPayments = New List(Of ord010_payment)
            ProdItems = New List(Of ord020_item)


        Else
            If OrderItems Is Nothing Then
                OrderItems = New List(Of ord010_item)
                'grdItems.DataSource = orderItems
            End If

            If orderPayments Is Nothing Then
                orderPayments = New List(Of ord010_payment)
            End If

            If ProdItems Is Nothing Then
                ProdItems = New List(Of ord020_item)
            End If
        End If

        SaleMethods = LookupFactory.GetSale_Methods
        SaleTypes = LookupFactory.GetSaleTypes

        ProcedureTypes = eDocFactory.instance.GetProtraitRightProcedureTypeList(True)

    End Sub
    Public Property ProcedureTypes As New List(Of PortraitRightProcedureType)
    Sub BindOrderHead()
#Region "清除資料綁定"
        chkPortraitRight.DataBindings.Clear()
        txtPortraitRightNumber.DataBindings.Clear()
        cbxPortraitRightType.DataBindings.Clear()
        cbxProcedureType.DataBindings.Clear()
        lblPortraitRightSystemNumber.DataBindings.Clear()
        pnlPortraitRightDetail.DataBindings.Clear()
#End Region

#Region "資料綁定"
        chkPortraitRight.DataBindings.Add("Checked", OrderHeader, "HasPortraitRight", True, DataSourceUpdateMode.OnPropertyChanged)
        txtPortraitRightNumber.DataBindings.Add(New Binding("Value", OrderHeader, "PortraitRightNumber", True, DataSourceUpdateMode.OnPropertyChanged))
        cbxPortraitRightType.DataBindings.Add(New Binding("Value", OrderHeader, "PortraitRightType", True, DataSourceUpdateMode.OnPropertyChanged))
        cbxProcedureType.DataBindings.Add(New Binding("Value", OrderHeader, "PortraitRightProcedureType", True, DataSourceUpdateMode.OnPropertyChanged))
        lblPortraitRightSystemNumber.DataBindings.Add(New Binding("Text", OrderHeader, "PortraitRightSystemNumber", True, DataSourceUpdateMode.OnPropertyChanged))
        pnlPortraitRightDetail.DataBindings.Add("Visible", OrderHeader, "HasPortraitRight", True, DataSourceUpdateMode.OnPropertyChanged)
#End Region

    End Sub

    Sub InitLoadProcedureTypes()
        cbxProcedureType.DataSource = ProcedureTypes
        cbxProcedureType.ValueMember = "ProcedureTypeName"
        cbxProcedureType.DisplayMember = "ProcedureTypeName"
    End Sub

    Private Sub bwInitLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwInitLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        InitLoadProcedureTypes()

                        BindOrderHead()
                        InitLoad_BackToMain()

                        pb.Hide()
                        If btnCustSelect.Enabled Then
                            '建立新訂單, 如果還沒選客戶, 直接跳出客戶選單
                            If OrderFactory.CurrentFormMode = Factory.enuFormMode.Create AndAlso OrderHeader IsNot Nothing AndAlso String.IsNullOrEmpty(OrderHeader.cust_id & "") Then
                                btnCustSelect.PerformClick()
                            End If
                        End If
                    End Sub)
    End Sub

    Sub InitLoad_BackToMain()
        dtpOrderDate.DataBindings.Clear()
        dtpOrderDate.DataBindings.Add(New Binding("Value", OrderHeader, "create_date", True, DataSourceUpdateMode.OnPropertyChanged))

        LoadInit()

        If OrderHeader IsNot Nothing AndAlso Not String.IsNullOrEmpty(OrderHeader.order_num) Then
            btnCustSelect.Enabled = False
            'If orderHeader.is_approved Then
            '    dtpOrderDate.Enabled = False
            'End If
        Else
            btnCustSelect.Enabled = True
        End If

        'Dim calcSettings As Infragistics.Win.UltraWinCalcManager.CalcSettings
        'calcSettings = UltraCalcManager1.GetCalcSettings(lblTotalPrice)
        'calcSettings.Alias = "Payable"
        'calcSettings.PropertyName = "Text"
        'calcSettings.Formula = "sum( [//grdItems/healItems/sale_price] ) + sum( [//grdProdList/ord020_items/sale_price] )"

        'calcSettings = UltraCalcManager1.GetCalcSettings(lblTotalBasePrice)
        'calcSettings.Alias = "BasePrice"
        'calcSettings.PropertyName = "Text"
        'calcSettings.Formula = "sum( [//grdItems/healItems/base_price] ) + sum( [//grdProdList/ord020_items/base_price] )"

        'calcSettings = UltraCalcManager1.GetCalcSettings(lblPerc)
        'calcSettings.Alias = "Perc"
        'calcSettings.PropertyName = "Text"
        'calcSettings.Formula = "[//Payable] / [//BasePrice]"
        btnUploadFile.Text = $"合約上傳({OrderHeader.PortraitRightAttachments.Count})"
    End Sub

    Private Sub cbxHealPart_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cbxHealPart.SelectionChangeCommitted
        'LoadHealDetailsItems()
        If cbxHealPart.SelectedItem IsNot Nothing Then
            txtHealPartNo.Text = CType(cbxHealPart.SelectedItem.ListObject, heal_part).heal_part_no
            txtHealPartName.Text = CType(cbxHealPart.SelectedItem.ListObject, heal_part).item_name
        Else
            txtHealPartNo.Text = String.Empty
            txtHealPartName.Text = String.Empty
        End If
    End Sub

    Private Sub cbxHealItemNo_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cbxHealItemNo.SelectionChangeCommitted

    End Sub

    Private Sub cbxHealPart_SelectionChanged(sender As Object, e As EventArgs) Handles cbxHealPart.SelectionChanged
        If cbxHealPart.SelectedIndex > -1 Then
            'LoadHealParts()
            LoadHealDetailsItems()
        Else
            'txtItemNo.Text = String.Empty
            'txtItemName.Text = String.Empty
        End If
    End Sub

    Private Sub cbxHealDetailNo_SelectionChanged(sender As Object, e As EventArgs) Handles cbxHealDetailNo.SelectionChanged
        If cbxHealDetailNo.SelectedIndex > -1 Then
            ucViewDetail.Enabled = True
            btnAdd.Enabled = True
            LoadItemDetailInfo()
        Else
            ucViewDetail.Enabled = False
            txtDetailNo.Text = String.Empty
            txtDetailName.Text = String.Empty
        End If
    End Sub

    Private Sub grdItems_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles grdItems.InitializeLayout

    End Sub

    Sub UpdatePricePanel()
        Dim total_price As Integer = 0
        Dim total_base_price As Integer = 0
        For Each item In grdItems.Rows
            Dim dc As ord010_item = item.Tag
            If dc.sale_price.HasValue Then
                total_price += dc.sale_price.Value
            End If
            If dc.base_price.HasValue Then
                total_base_price += dc.base_price.Value
            End If
        Next

        For Each item In grdProdList.Rows
            Dim dc As ord020_item = item.Tag
            If dc.sale_price.HasValue Then
                total_price += dc.sale_price
            End If
            If dc.base_price.HasValue Then
                total_base_price += dc.base_price.Value
            End If
        Next
        lblTotalPrice.Text = total_price.ToString("#,##0")
        lblTotalPrice.Tag = total_price

        lblTotalBasePrice.Text = total_base_price.ToString("#,##0")
        lblTotalBasePrice.Tag = total_base_price

        Dim decPerc As Decimal? = Nothing
        If total_base_price > 0 Then
            decPerc = Math.Round(total_price / total_base_price, 2)
        End If
        If decPerc.HasValue Then
            If decPerc.Value > 0 Then
                lblPerc.Text = decPerc.Value.ToString("0%")
            Else
                lblPerc.Text = "0"
            End If
        Else
            lblPerc.Text = ""
        End If

        lblPerc.Tag = decPerc
        If decPerc.HasValue Then
            If decPerc.Value < 1 Then
                lblTotalPrice.Appearance.BackColor = Drawing.Color.FromArgb(255, 255, 204, 204)
            Else
                lblTotalPrice.Appearance.BackColor = Drawing.Color.Transparent
                lblPerc.Text = ""
            End If
        Else
            lblTotalPrice.Appearance.BackColor = Drawing.Color.Transparent
        End If

    End Sub

    Private Sub grdItems_Paint(sender As Object, e As PaintEventArgs) Handles grdItems.Paint
        UpdatePricePanel()
        If grdItems.ActiveRow IsNot Nothing _
            AndAlso Not grdItems.ActiveRow.HasParent Then
            btnDelete.Enabled = True
        Else
            btnDelete.Enabled = False
        End If
    End Sub

    Private Sub LblCustName_Paint(sender As Object, e As PaintEventArgs) Handles lblCustName.Paint
        Try
            Dim specialGuest As Boolean? = False
            If CurrentCustomer.instance.HasCustomerInfo Then
                specialGuest = CurrentCustomer.instance.CustInfo.instance.special_guest
            End If
            Select Case specialGuest
                Case True
                    lblCustName.Appearance.ForeColor = Color.Purple
                    lblCustName.Appearance.BackColor = Color.FromArgb(255, 255, 236, 224)
                Case Else
                    lblCustName.Appearance.ForeColor = Color.Black
                    lblCustName.Appearance.BackColor = Color.Transparent
            End Select
        Catch ex As Exception

        End Try
    End Sub

    Private Sub grdItems_ClickCell(sender As Object, e As ClickCellEventArgs) Handles grdItems.ClickCell
        If Not e.Cell.Row.HasParent Then
            Dim dc As ord010_item = e.Cell.Row.Tag
            Dim sale_type = dc.sale_type
            Select Case sale_type
                Case "B"
                    e.Cell.Row.Expanded = Not e.Cell.Row.Expanded
            End Select
        End If
    End Sub

    Private Sub chkPortraitRight_CheckedChanged(sender As Object, e As EventArgs) Handles chkPortraitRight.CheckedChanged

    End Sub

    Private Sub chkPortraitRight_CheckedValueChanged(sender As Object, e As EventArgs) Handles chkPortraitRight.CheckedValueChanged
        pnlPortraitRightDetail.Visible = chkPortraitRight.Checked

        If Not chkPortraitRight.Checked Then

            With OrderHeader
                .PortraitRightNumber = String.Empty
                .HasPortraitRightFileUploaded = False
                .PortraitRightType = String.Empty

            End With

        End If
    End Sub

    Public Function ValidateInputBeforeConfirmSheet() As ReturnStatus
        Dim rs As New ReturnStatus

        Dim msgs As New List(Of String)
        If OrderHeader.HasPortraitRight Then
            If String.IsNullOrEmpty(OrderHeader.PortraitRightType) Then
                msgs.Add("- [肖像權類型]必須選取")
            End If
            '取消肖像權分類及編編欄位 modified on 2026.11.26 by 瑛偵
            'If String.IsNullOrEmpty(OrderHeader.PortraitRightProcedureType) Then
            '    msgs.Add("- [肖像權手術類別]必須選取")
            'End If
            'If String.IsNullOrEmpty(OrderHeader.PortraitRightNumber) Then
            '    msgs.Add("- [肖像權編碼]必須提供")
            'End If
        End If
        If Not (OrderItems IsNot Nothing AndAlso OrderItems.Where(Function(p) p.RecordState <> BaseBeauty.enuRecordState.Deleted).ToList().Count > 0) _
                        AndAlso Not (ProdItems IsNot Nothing AndAlso ProdItems.Where(Function(p) p.RecordState <> BaseBeauty.enuRecordState.Deleted).ToList().Count > 0) Then
            msgs.Add("- 至少必須新增一個[療程/消耗品]項目")
        End If

        If msgs.Count > 0 Then
            rs.IsSuccess = False
            rs.message = String.Join(Environment.NewLine, msgs)
        End If

        Return rs
    End Function

    Sub UpdateUploadFileButtonText()
        btnUploadFile.Text = $"合約上傳({OrderHeader.PortraitRightAttachments.Count})"
    End Sub
    Dim m_openFileDialog As OpenFileDialog
    Dim filesSelected As String
    Dim myStream As FileStream = Nothing
    Private Sub btnUploadFile_Click(sender As Object, e As EventArgs) Handles btnUploadFile.Click

        Dim frm As New frmPortraitRightAttachment(OrderHeader.PortraitRightAttachments, frmPortraitRightAttachment.enuFormMode.Edit)
        AddHandler frm.OnSuccessFileUploaded, Sub()
                                                  UpdateUploadFileButtonText()
                                              End Sub
        AddHandler frm.OnDeleteFile, Sub()
                                         UpdateUploadFileButtonText()
                                     End Sub
        If frm.ShowDialog(Me) = DialogResult.OK Then
            UpdateUploadFileButtonText()
        End If
        'm_openFileDialog = New OpenFileDialog
        ''m_openFileDialog.Filter = "PDF Files (*.pdf)|*.pdf"
        'm_openFileDialog.FilterIndex = 1
        'm_openFileDialog.Multiselect = False
        'Try
        '    If Not bwUploadFile.IsBusy Then
        '        If m_openFileDialog.ShowDialog() = DialogResult.OK Then
        '            pb.ShowLoadingBar("上傳檔案")
        '            filesSelected = m_openFileDialog.FileName
        '            bwUploadFile.RunWorkerAsync()
        '        End If
        '    End If

        'Catch ex As Exception
        '    MessageBox.Show(ex.Message, "", MessageBoxButtons.OK)
        'End Try
    End Sub

    Private Sub bwUploadFile_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwUploadFile.DoWork
        Dim rs As New ReturnStatus
        Try
            Dim uploadedFiles As New List(Of ElecDoc)
            Dim fileFullName As String = filesSelected
            myStream = New FileStream(fileFullName, FileMode.Open)

            Dim fileData As Byte() = New Byte(myStream.Length - 1) {}
            Using streamReader As New StreamReader(myStream)
                For i As Integer = 0 To myStream.Length - 1
                    fileData(i) = CByte(myStream.ReadByte())
                Next
            End Using

            'Dim fileFullName As String = m_openFileDialog.FileName
            Dim fileInfo = My.Computer.FileSystem.GetFileInfo(fileFullName)
            Dim fileName As String = fileInfo.Name
            Dim fileExt As String = fileInfo.Extension

            Dim ext As String = m_openFileDialog.FileName.Substring(InStrRev(m_openFileDialog.FileName, ".")).ToLower
            OrderHeader.HasPortraitRightFileUploaded = True

            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try

        e.Result = rs
    End Sub

    Private Sub bwUploadFile_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUploadFile.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()

                        Dim rs As ReturnStatus = e.Result
                        If Not rs.IsSuccess Then
                            MessageBox.Show(rs.message, "檔案上傳失敗", MessageBoxButtons.OK)

                            Exit Sub
                        End If

                    End Sub)
    End Sub

    Private Sub btnWebUpload_Click(sender As Object, e As EventArgs) Handles btnWebUploadFile.Click
        Dim orderNumber As String = OrderHeader.order_num
        Dim portraitRightSystemNumber As String = OrderHeader.PortraitRightSystemNumber
        Dim updateName As String = CurrentUser.instance.LoginInfo.emp_name
        Dim param As String = Factory.Encrypt(String.Format("{0}-{1}", orderNumber, updateName))

        Dim frm As New frmQRCodeViewer() With {
            .Param = param
            }
        If frm.ShowDialog = DialogResult.OK Then

        End If
    End Sub
End Class
