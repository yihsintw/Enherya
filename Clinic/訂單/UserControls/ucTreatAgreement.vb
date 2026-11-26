Imports BeautyBase
Imports BeautyDAL
Imports Infragistics.Win.CalcEngine
Imports Infragistics.Win.UltraWinCalcManager
Imports Infragistics.Win.UltraWinGrid
Imports Infragistics.Win.UltraWinDataSource
Imports Infragistics.Win.Misc


Public Class ucTreatAgreement
    Dim custObj As BeautyDAL.customer
    Delegate Sub deleConfirm(ByVal ord_no As String)
    Event OnConfirm As deleConfirm

    Sub LoadInit()
        dtpInvoiceDate.Value = DateTime.Today
        If CurrentCustomer.instance.CustInfo IsNot Nothing Then
            custObj = CurrentCustomer.instance.CustInfo.instance
            If custObj IsNot Nothing Then
                lblCustName.Text = custObj.cust_name
            End If
        End If

        If String.IsNullOrEmpty(OrderHeader.order_num) Then
            btnConfirm.Text = "訂單確認並列印簽名"
        Else
            btnConfirm.Text = "列印訂單"
            lblOrdNo.Text = OrderHeader.order_num
        End If

        Dim PaymentTypeList = LookupFactory.GetPaymentType
        cbxPaymentType.DataSource = PaymentTypeList
        cbxPaymentType.DisplayMember = "description"
        cbxPaymentType.ValueMember = "payment_type"
        cbxPaymentType.SelectedIndex = 0

        Dim RefundTypeList = PaymentTypeList.Where(Function(p) p.payment_type <> "REFUND").ToList
        cboRefundType.DataSource = RefundTypeList
        cboRefundType.DisplayMember = "description"
        cboRefundType.ValueMember = "payment_type"


        cbxInvoiceType.Value = 2

        Dim TransferredStoreList = LookupFactory.GetTransferredStores
        cboTransferredStore.DataSource = TransferredStoreList
        cboTransferredStore.DisplayMember = "descr"
        cboTransferredStore.ValueMember = "code"
        cboTransferredStore.SelectedIndex = 0
        BindControls()

        LoadGrdItems()

        LoadBanksInfo()
        pnlBankInfo.Visible = False

        BindOrderHead()

        UpdatePortraitRightAttachmentsViewButtonText()
    End Sub

    Sub UpdatePortraitRightAttachmentsViewButtonText()
        btnViewPortraitRightAgreement.Text = $"({OrderHeader.PortraitRightAttachments.Count})"
    End Sub

    Sub LoadBanksInfo()
        Dim Banklst = Factory.GetBanksInfo()
        Dim lst = (From bk In Banklst Select bk.display_name, bk.route_num).Distinct().ToList()
        cbxBankName.DisplayMember = "display_name"
        cbxBankName.ValueMember = "route_num"
        cbxBankName.DataSource = lst
    End Sub

    Sub BindControls()
        If OrderHeader IsNot Nothing Then
            txtMemo.Text = OrderHeader.memo

            dtpOrderDate.DataBindings.Clear()
            dtpOrderDate.DataBindings.Add(New Binding("Value", OrderHeader, "create_date", True, DataSourceUpdateMode.OnPropertyChanged))
            'If orderHeader.create_date = Nothing Then
            '    dtpOrderDate.Value = DateTime.Today
            'Else
            '    dtpOrderDate.Value = orderHeader.create_date
            'End If

            If String.IsNullOrEmpty(OrderHeader.create_id) Then
                txtCreateID.Text = CurrentUser.instance.LoginInfo.emp_name
                txtCreateID.Tag = CurrentUser.instance.LoginInfo.emp_id
            Else
                txtCreateID.Text = OrderHeader.create_name
                txtCreateID.Tag = OrderHeader.create_id
            End If
            chkDisagreePortrait.Checked = Not OrderHeader.phone_afterservice

            chkIsTransferred.DataBindings.Add("Checked", OrderHeader, "is_transferred", True, DataSourceUpdateMode.OnPropertyChanged)
            cboTransferredStore.DataBindings.Add("Value", OrderHeader, "transfer_store", True, DataSourceUpdateMode.OnPropertyChanged)

            txtDeposit.DataBindings.Add("text", OrderHeader, "deposit", True, DataSourceUpdateMode.OnPropertyChanged)
            'txtLeadDays.DataBindings.Add("text", orderHeader, "lead_days", True, DataSourceUpdateMode.OnPropertyChanged)
            'txtNoServiceComment.DataBindings.Add("text", orderHeader, "comment_noservice", True, DataSourceUpdateMode.OnPropertyChanged)

            chkSecretGarden.DataBindings.Add("Checked", OrderHeader, "secret_garden", True, DataSourceUpdateMode.OnPropertyChanged, False)
        End If
    End Sub

    'Sub LoadHealItems()
    '    dsHealItems.Rows.Clear()
    '    Dim lst = orderItems.Where(Function(p) Not p.parent_ckey.HasValue).ToList()
    '    dsHealItems.Rows.SetCount(lst.Count)
    '    For i As Integer = 0 To lst.Count - 1
    '        Dim dr As UltraGridRow = grdItems.Rows(i) '.Band.AddNew
    '        dr.Tag = lst(i)
    '        With lst(i)
    '            dr.Cells("pkey").Value = .pkey
    '            dr.Cells("ord_pkey").Value = .ord_pkey
    '            dr.Cells("heal_detail_no").Value = .heal_detail_no
    '            dr.Cells("master_name").Value = .master_name
    '            dr.Cells("item_name").Value = .item_name
    '            dr.Cells("detail_name").Value = .detail_full_name ' .detail_name
    '            dr.Cells("sale_method").Value = .sale_method
    '            dr.Cells("sale_count").Value = .sale_count
    '            dr.Cells("sale_price").Value = .sale_price
    '            dr.Cells("method_code").Value = .method_code
    '            dr.Cells("discount").Value = .discount
    '            If .qty.HasValue Then
    '                dr.Cells("qty").Value = .qty
    '            End If
    '            dr.Cells("sale_type").Value = .sale_type
    '            If .defined_price.HasValue Then
    '                dr.Cells("defined_price").Value = .defined_price
    '            End If

    '            dr.Cells("photo_track").Value = .photo_track
    '            If .ckey.HasValue Then
    '                dr.Cells("ckey").Value = .ckey
    '                dr.Appearance.BackColor = GetCombinedTherapyColor()
    '            Else
    '                dr.Appearance.BackColor = Drawing.Color.Transparent
    '            End If
    '            If .parent_ckey.HasValue Then
    '                dr.Cells("parent_ckey").Value = .parent_ckey
    '            End If
    '        End With
    '        dr.ExpansionIndicator = ShowExpansionIndicator.CheckOnDisplay

    '        dr.Update()
    '        If lst(i).ckey.HasValue Then
    '            Dim citemList = orderItems.Where(Function(p) p.parent_ckey.HasValue AndAlso p.parent_ckey = lst(i).ckey).ToList()
    '            CType(dr.ListObject, UltraDataRow).GetChildRows("citems").SetCount(citemList.Count)
    '            For j As Integer = 0 To citemList.Count - 1
    '                Dim drr = dr.ChildBands("citems").Rows(j)
    '                drr.Tag = citemList(j)
    '                drr.Cells("pkey").Value = citemList(j).pkey
    '                drr.Cells("parent_ckey").Value = citemList(j).parent_ckey
    '                drr.Cells("ord_pkey").Value = citemList(j).ord_pkey
    '                drr.Cells("method_code").Value = citemList(j).method_code
    '                drr.Cells("sale_method").Value = citemList(j).sale_method
    '                drr.Cells("heal_detail_no").Value = citemList(j).heal_detail_no
    '                drr.Cells("qty").Value = citemList(j).qty
    '                drr.Cells("sale_count").Value = citemList(j).sale_count
    '                drr.Cells("detail_name").Value = citemList(j).detail_full_name
    '                drr.Cells("original_sale_price").Value = citemList(j).original_sale_price
    '                drr.Cells("original_discount").Value = citemList(j).original_discount
    '                drr.Cells("total_price").Value = citemList(j).original_sale_price - citemList(j).original_discount
    '                drr.Update()
    '            Next
    '        End If
    '    Next
    'End Sub

    'Sub LoadHealItems()
    '    dsHealItems.Rows.Clear()
    '    Dim lst = orderItems.Where(Function(p) Not p.parent_ckey.HasValue AndAlso p.RecordState <> BaseBeauty.enuRecordState.Deleted).ToList()
    '    dsHealItems.Rows.SetCount(lst.Count)
    '    For i As Integer = 0 To lst.Count - 1
    '        Dim idxI As Integer = i
    '        Dim gr As UltraGridRow = grdItems.Rows(i) '.Band.AddNew
    '        gr.Tag = lst(i)
    '        Dim dr As UltraDataRow = gr.ListObject
    '        gr.Tag = lst(i)

    '        With lst(i)
    '            gr.Cells("pkey").Value = .pkey
    '            gr.Cells("ord_pkey").Value = .ord_pkey
    '            gr.Cells("heal_detail_no").Value = .heal_detail_no
    '            gr.Cells("master_name").Value = .master_name
    '            gr.Cells("item_name").Value = .item_name
    '            gr.Cells("detail_name").Value = .detail_full_name ' .detail_name
    '            gr.Cells("sale_method").Value = .sale_method
    '            gr.Cells("sale_count").Value = .sale_count
    '            If .ckey.HasValue Then
    '                gr.Cells("sale_price").Value = .original_sale_price
    '                gr.Cells("discount").Value = .original_discount
    '            Else
    '                gr.Cells("sale_price").Value = .sale_price
    '                gr.Cells("discount").Value = .discount
    '            End If

    '            gr.Cells("method_code").Value = .method_code

    '            If .qty.HasValue Then
    '                gr.Cells("qty").Value = .qty
    '            End If
    '            gr.Cells("sale_type").Value = .sale_type_name
    '            If .sale_type = "B" Then
    '                If Not .parent_pkey.HasValue Then
    '                    '主項
    '                    gr.Cells("sale_type").Appearance.BackColor = Color.FromArgb(255, 168, 225, 168)
    '                Else
    '                    '細項
    '                    gr.Cells("sale_type").Appearance.BackColor = Color.FromArgb(255, 192, 255, 192)
    '                End If
    '            End If

    '            If .base_price.HasValue Then
    '                gr.Cells("base_price").Value = .base_price
    '            End If
    '            If .shared_payment.HasValue Then
    '                gr.Cells("shared_payment").Value = .shared_payment
    '            End If

    '            gr.Cells("photo_track").Value = .photo_track
    '            If .ckey.HasValue Then
    '                gr.Appearance.BackColor = GetCombinedTherapyColor()
    '            Else
    '                gr.Appearance.BackColor = Drawing.Color.Transparent
    '            End If
    '            If .parent_ckey.HasValue Then
    '                gr.Cells("parent_ckey").Value = .parent_ckey
    '            End If
    '            If .defined_price.HasValue Then
    '                gr.Cells("defined_price").Value = .defined_price
    '            End If
    '            gr.Cells("unit").Value = .unit
    '        End With
    '        gr.ExpansionIndicator = ShowExpansionIndicator.CheckOnDisplay

    '        gr.Update()
    '        If lst(i).ckey.HasValue Then
    '            Dim citemList = orderItems.Where(Function(p) p.parent_ckey.HasValue AndAlso p.parent_ckey = lst(idxI).ckey).ToList()
    '            CType(gr.ListObject, UltraDataRow).GetChildRows("citems").SetCount(citemList.Count)
    '            gr.Cells("shared_payment").Value = citemList.Where(Function(p) p.shared_payment.HasValue).Select(Function(p) p.shared_payment).ToList.Sum
    '            gr.Cells("base_price").Value = citemList.Where(Function(p) p.base_price.HasValue).Select(Function(p) p.base_price).ToList.Sum

    '            For j As Integer = 0 To citemList.Count - 1
    '                Dim drr = gr.ChildBands("citems").Rows(j)
    '                drr.Tag = citemList(j)
    '                drr.Cells("pkey").Value = citemList(j).pkey
    '                drr.Cells("parent_ckey").Value = citemList(j).parent_ckey
    '                drr.Cells("ord_pkey").Value = citemList(j).ord_pkey
    '                drr.Cells("sale_method").Value = citemList(j).sale_method
    '                drr.Cells("heal_detail_no").Value = citemList(j).heal_detail_no
    '                drr.Cells("qty").Value = citemList(j).qty
    '                drr.Cells("sale_count").Value = citemList(j).sale_count
    '                drr.Cells("detail_name").Value = citemList(j).detail_full_name
    '                drr.Cells("sale_price").Value = citemList(j).sale_price
    '                If Not citemList(j).discount.HasValue Then
    '                    citemList(j).discount = 0
    '                End If
    '                drr.Cells("discount").Value = citemList(j).discount
    '                If Not citemList(j).defined_price.HasValue Then
    '                    citemList(j).defined_price = 0
    '                End If
    '                drr.Cells("defined_price").Value = citemList(j).defined_price
    '                drr.Cells("base_price").Value = citemList(j).base_price
    '                If Not citemList(j).shared_payment.HasValue Then
    '                    citemList(j).shared_payment = 0
    '                End If
    '                drr.Cells("shared_payment").Value = citemList(j).shared_payment
    '                'drr.Cells("total_price").Value = citemList(j).original_sale_price - citemList(j).original_discount
    '                drr.Update()
    '            Next
    '        End If
    '    Next
    'End Sub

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
                    ' gr.Cells("parent_ckey").Value = .parent_ckey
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
                If .sale_type = "B" Then
                    If Not .parent_pkey.HasValue Then
                        '主項
                        gr.Cells("sale_type").Appearance.BackColor = Color.FromArgb(255, 168, 225, 168)
                    Else
                        '細項
                        gr.Cells("sale_type").Appearance.BackColor = Color.FromArgb(255, 192, 255, 192)
                    End If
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
        LoadPayments()

        If String.IsNullOrEmpty(OrderHeader.order_num) Then
            grdItems.DisplayLayout.Override.AllowDelete = Infragistics.Win.DefaultableBoolean.True
        Else
            grdItems.DisplayLayout.Override.AllowDelete = Infragistics.Win.DefaultableBoolean.False
        End If
    End Sub
    Sub LoadPayments()
        Dim lst = orderPayments.Where(Function(p) p.record_state <> enuRecordState.Deleted).ToList
        dsPayment.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim gr = grdPayments.Rows(i)
            With gr
                Dim dr As UltraDataRow = .ListObject
                dr.Tag = lst(i)
                .Tag = lst(i)
                .Cells("pkey").Value = lst(i).pkey
                .Cells("order_num").Value = lst(i).order_num
                .Cells("payment_type").Value = lst(i).payment_type
                .Cells("amount").Value = lst(i).amount
                .Cells("create_id").Value = lst(i).create_id
                .Cells("create_date").Value = lst(i).create_date.Value.ToString("yyyy年MM月dd日")
                .Cells("create_name").Value = lst(i).create_name
                .Cells("payment_descr").Value = lst(i).payment_descr
                .Cells("invoice_type").Value = lst(i).invoice_type
                .Cells("invoice_no").Value = lst(i).invoice_no
                .Cells("bank_name").Value = lst(i).bank_name
                .Cells("create_receipt").Value = lst(i).create_receipt
                .Update()
            End With
        Next
        grdPayments.Update()
    End Sub

    Private Sub ucTreatmentSuggest_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        LoadInit()
        Me.ScrollControlIntoView(lblTitle)

        If OrderHeader IsNot Nothing AndAlso OrderHeader.is_closed Then
            btnRemvePayment.Enabled = False
            btnAddPayment.Enabled = False
            btnItemAdd.Enabled = False

            txtMemo.Enabled = False
            'grdPayments.Rows.Band.Override.AllowDelete = Infragistics.Win.DefaultableBoolean.False

            'Panel2.Enabled = False
            'Panel4.Enabled = False
        End If

        If OrderHeader IsNot Nothing AndAlso Not String.IsNullOrEmpty(OrderHeader.order_num) Then
            If OrderHeader.is_approved _
                OrElse OrderFactory.CurrentFormMode = Factory.enuFormMode.Display Then
                'dtpOrderDate.Enabled = False
                chkDisagreePortrait.Enabled = False

                pnlPaymentHeader.Enabled = False
                grdPayments.DisplayLayout.Override.AllowDelete = Infragistics.Win.DefaultableBoolean.False

                'pnlTransferredorder.Enabled = False
                ChangeControlEnableProperty(pnlTransferredorder)

                btnItemAdd.Visible = False
                btnItemRemove.Visible = False
            End If

            btnCreateID.Enabled = False
            btnCustSelect.Enabled = False


        Else
            'dtpOrderDate.Enabled = True
            btnCreateID.Enabled = True
            btnCustSelect.Enabled = True
        End If

        'Dim calcSettings As CalcSettings
        'calcSettings = UltraCalcManager1.GetCalcSettings(lblTotalPrice)
        'calcSettings.Alias = "Payable"
        'calcSettings.PropertyName = "Text"
        'calcSettings.Formula = "sum( [//grdItems/healItems/sale_price] ) + sum( [//grdProdList/ord020_items/sale_price] )"

        'calcSettings = UltraCalcManager1.GetCalcSettings(txtPaidAmount)
        'calcSettings.Alias = "PaidAmount"
        'calcSettings.PropertyName = "Text"
        'calcSettings.Formula = "sum( [//grdPayments/Band 0/amount] )"

        'calcSettings = UltraCalcManager1.GetCalcSettings(txtBalance)
        'calcSettings.Alias = "Balance"
        'calcSettings.PropertyName = "Text"
        'calcSettings.Formula = "[//Payable]-[//PaidAmount]"

        'calcSettings = UltraCalcManager1.GetCalcSettings(lblTotalBasePrice)
        'calcSettings.Alias = "BasePrice"
        'calcSettings.PropertyName = "Text"
        'calcSettings.Formula = "sum( [//grdItems/healItems/base_price] ) + sum( [//grdProdList/ord020_items/base_price] )"

        'calcSettings = UltraCalcManager1.GetCalcSettings(lblPerc)
        'calcSettings.Alias = "Perc"
        'calcSettings.PropertyName = "Text"
        'calcSettings.Formula = "[//Payable] / [//BasePrice]"

        'UpdateFormStatus()
    End Sub

    Sub ChangeControlEnableProperty(sender As Control, Optional isEnabled As Boolean = False)
        If sender.Controls.Count > 0 Then
            For Each item As Control In sender.Controls
                ChangeControlEnableProperty(item, isEnabled)
            Next
        Else
            If TypeOf (sender) Is UltraButton Then
                Dim btn As UltraButton = sender
                Select Case btn.Name
                    Case btnViewPortraitRightAgreement.Name
                    Case Else
                        btn.Enabled = isEnabled
                End Select
            Else
                sender.Enabled = isEnabled
            End If

        End If
    End Sub

    Sub UpdateFormStatus()
        Select Case OrderFactory.CurrentFormMode
            Case Factory.enuFormMode.Display
                btnCustSelect.Visible = False
                'pnlTransferredorder.Enabled = False
                chkIsTransferred.Enabled = False
                cboTransferredStore.ReadOnly = True

                pnlProdItems.Enabled = False
                pnlPaymentHeader.Visible = False
                grdProdList.Rows.Band.Override.AllowDelete = Infragistics.Win.DefaultableBoolean.False
                grdPayments.Rows.Band.Override.AllowDelete = Infragistics.Win.DefaultableBoolean.False
                'grpOrder.Enabled = False
                btnConfirm.Visible = False
            Case Else

        End Select
    End Sub

    Sub UpdateCommonOrderHeader()
        OrderHeader.memo = txtMemo.Value
        Dim intTotal As Integer = lblTotalPrice.Tag
        Dim intPayment As Integer = txtPaidAmount.Tag
        'intPayment = grdPayments.Rows.Where(Function(p) CType(p.Tag, ord010_payment).record_state <> enuRecordState.Deleted).Select(Function(p) Convert.ToInt32(p.Cells("amount").Value)).ToList().Sum()
        If intPayment >= intTotal Then
            OrderHeader.is_paidoff = True
        Else
            OrderHeader.is_paidoff = False
        End If
        OrderHeader.is_transferred = chkIsTransferred.Checked
        OrderHeader.transfer_store = cboTransferredStore.Value

        OrderHeader.payable_amount = intTotal

        Dim intDeposit As Integer = 0
        If Not Integer.TryParse(txtDeposit.Text, intDeposit) Then
            intDeposit = 0
        End If
        OrderHeader.deposit = intDeposit
        Dim intLeadDays As Integer = 0
        'If Not Integer.TryParse(txtLeadDays.Text, intLeadDays) Then
        '    intLeadDays = 0
        'End If
        OrderHeader.lead_days = intLeadDays

        OrderHeader.phone_afterservice = Not chkDisagreePortrait.Checked
    End Sub

    Dim NeedFillSharedPayment As Boolean = False
    Dim pb As frmLoadingData = My.Forms.frmLoadingData()
    Public Sub UpdateOrder(Optional action As String = Nothing)
        Dim strOrdNo As String = ""
        Dim db As New BeautyDCDataContext(Factory.ConnStr)
        Try
            grdProdList.PerformAction(UltraGridAction.ExitEditMode)
            grdItems.PerformAction(UltraGridAction.ExitEditMode)
            grdPayments.PerformAction(UltraGridAction.ExitEditMode)


            If orderPayments Is Nothing Then
                orderPayments = New List(Of ord010_payment)
            End If
            UpdateCommonOrderHeader()

            If Not bwUpdate.IsBusy Then
                pb.ShowLoadingBar("更新訂單中..")
                Dim intBalance As Integer = txtBalance.Text
                If intBalance = 0 Then
                    NeedFillSharedPayment = True
                End If
                bwUpdate.RunWorkerAsync(action)
            End If



            'If OrderFactory.CurrentFormMode = Factory.enuFormMode.Create Then
            '    Try
            '        If Not bwUpdate.IsBusy Then
            '            pb.ShowLoadingBar("更新訂單中..")
            '            Dim intBalance As Integer = txtBalance.Text
            '            If intBalance = 0 Then
            '                NeedFillSharedPayment = True
            '            End If
            '            bwUpdate.RunWorkerAsync(action)
            '        End If

            '    Catch ex As Exception
            '        'db.Transaction.Rollback()
            '        Factory.ShowBalloonTip(ex.Message, "訂單產生失敗")
            '    Finally
            '        'If db.Connection.State = ConnectionState.Open Then
            '        '    db.Connection.Close()
            '        'End If
            '    End Try
            'Else
            '    Try
            '        strOrdNo = orderHeader.order_num
            '        Dim ord_pkey As Guid = orderHeader.pkey

            '        LogFactory.LogOrderShadowTable(strOrdNo, LogFactory.enuAction.UPDATE, "訂單修改")

            '        For Each item In orderItems
            '            item.ord_pkey = ord_pkey
            '            item.orderH_num = strOrdNo
            '            item.order_num = strOrdNo
            '        Next
            '        For Each item In prodItems
            '            item.orderP_num = strOrdNo
            '        Next
            '        If orderPayments Is Nothing Then
            '            orderPayments = New List(Of ord010_payment)
            '        End If
            '        For Each item In orderPayments
            '            item.order_num = strOrdNo
            '        Next

            '        Dim rs As ReturnStatus = OrderFactory.UpdateOrder(orderHeader)
            '        If Not rs.IsSuccess Then
            '            Throw New Exception("訂單更新失敗" & vbCrLf & rs.message)
            '        End If
            '        rs = OrderFactory.UpdateOrderItems(orderItems)
            '        If Not rs.IsSuccess Then
            '            Throw New Exception("訂單明細(療程)更新失敗" & vbCrLf & rs.message)
            '        End If
            '        rs = OrderFactory.UpdateOrder020Items(prodItems)
            '        If Not rs.IsSuccess Then
            '            Throw New Exception("訂單明細(產品)更新失敗" & vbCrLf & rs.message)
            '        End If
            '        rs = OrderFactory.UpdateOrderPayments(strOrdNo, orderPayments)
            '        If Not rs.IsSuccess Then
            '            Throw New Exception("訂單付款明細更新失敗" & vbCrLf & rs.message)
            '        End If

            '        Dim intBalance As Integer = txtBalance.Text
            '        If intBalance = 0 Then
            '            rs = OrderFactory.補足未分配收款(strOrdNo)
            '            If Not rs.IsSuccess Then
            '                Throw New Exception("收款分配失敗,原因:" & vbCrLf & rs.message)
            '            End If
            '        End If

            '        'If Not rs.IsSuccess Then
            '        '    db.Transaction.Commit()
            '        'Else
            '        '    Throw New Exception(rs.message)
            '        'End If
            '        LoadGrdItems()
            '        RaiseEvent OnConfirm(strOrdNo)

            '    Catch ex As Exception
            '        'db.Transaction.Rollback()
            '        Factory.ShowBalloonTip(ex.Message, "訂單更新失敗")
            '    Finally
            '        'If db.Connection.State = ConnectionState.Open Then
            '        '    db.Connection.Close()
            '        'End If
            '    End Try
            'End If
        Catch ex As Exception
            Factory.ShowBalloonTip(ex.Message)
        End Try
    End Sub
    Private Sub btnConfirm_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnConfirm.Click
        If custObj Is Nothing Then
            BeautyBase.Factory.ShowBalloonTip("確認訂單前" & vbCrLf & "請先指定目前客戶", "系統提示")
            Exit Sub
        ElseIf Not (OrderItems IsNot Nothing AndAlso OrderItems.Where(Function(p) p.RecordState <> BaseBeauty.enuRecordState.Deleted).ToList().Count > 0) _
                        AndAlso Not (ProdItems IsNot Nothing AndAlso ProdItems.Where(Function(p) p.RecordState <> BaseBeauty.enuRecordState.Deleted).ToList().Count > 0) Then
            MessageBox.Show("至少必須選取一個項目", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        End If
        UpdateOrder("PRINT")

    End Sub

    Private Sub grdItems_BeforeRowsDeleted(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs)
        Select Case e.Rows(0).Band.Key
            Case "healItems"
                DeleteCurrentRow()
            Case Else

        End Select

        e.Cancel = True
    End Sub

    Sub DeleteCurrentRow()
        Dim pkey As Guid = grdItems.ActiveRow.Cells("pkey").Value
        Dim obj = OrderItems.Where(Function(p) p.pkey = pkey).FirstOrDefault
        If obj IsNot Nothing Then
            If MessageBox.Show(String.Format("確定移除此筆項目 [{0}]?" & vbCrLf & vbCrLf & "療程名稱:{1}", obj.heal_detail_no, obj.detail_full_name), "移除警告", MessageBoxButtons.OKCancel) = DialogResult.OK Then
                If obj.ckey.HasValue Then
                    Dim ckey As Guid = obj.ckey
                    Dim lst = OrderItems.Where(Function(p) p.parent_ckey.HasValue AndAlso p.parent_ckey = ckey).ToList
                    For Each item In lst
                        item.sale_price = item.original_sale_price
                        item.discount = item.original_discount
                        item.original_sale_price = 0
                        item.original_discount = 0
                        item.parent_ckey = Nothing
                    Next
                End If
                OrderItems.Remove(obj)
                LoadGrdItems()
                If OrderItems.Count > 0 Then
                    grdItems.Rows(0).Selected = True
                End If
            End If
        End If
    End Sub

    Private Sub UltraCalcManager1_FormatValue(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinCalcManager.FormatValueEventArgs) Handles UltraCalcManager1.FormatValue
        Select Case e.Control.Name
            Case "lblTotalPrice"
                e.Value = Integer.Parse(e.Value).ToString("#,##0")
            Case "txtPaidAmount"
                e.Value = Integer.Parse(e.Value).ToString("#,##0")
            Case "txtBalance"
                Dim intBalance = e.Value
                If intBalance <= 0 Then
                    cbxIsPaidOff.Checked = True
                Else
                    cbxIsPaidOff.Checked = False
                End If

                e.Value = Integer.Parse(e.Value).ToString("#,##0")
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

                        e.Value = Convert.ToDecimal(e.Value).ToString("0%")
                    Else
                        e.Value = ""
                    End If
                Else
                    lblTotalPrice.Appearance.BackColor = Drawing.Color.Transparent
                End If
        End Select
        If e.Control Is txtBalance Then
            'e.Value = Integer.Parse(e.Value).ToString("$#,##0")
        ElseIf e.Control Is txtPaidAmount Then
            'If e.Value Is Nothing Then
            '    e.Value = 0
            'End If
            'e.Value = Integer.Parse(e.Value).ToString("$#,##0")
        End If

    End Sub


    Private Sub btnAddPayment_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAddPayment.Click
        If String.IsNullOrEmpty(txtPayment.Value) Then
            Factory.ShowBalloonTip("付款金額不可空白")
            txtPayment.Focus()
            Exit Sub
        ElseIf Not IsNumeric(txtPayment.Value) Then
            Factory.ShowBalloonTip("付款金額不可填入非數字文字")
            txtPayment.Focus()
            Exit Sub
        ElseIf Convert.ToInt32(txtPayment.Value) <= 0 Then
            Factory.ShowBalloonTip("付款金額必須大於 0")
            txtPayment.Focus()
            Exit Sub
            'ElseIf dtpInvoiceDate.Value Is Nothing Then
            '    Factory.ShowBalloonTip("收款日期不可空白")
            '    dtpInvoiceDate.Focus()
            '    Exit Sub
        End If

        If cbxPaymentType.Value <> "REFUND" Then
            'Dim calcSettings As CalcSettings
            'CalcSettings = UltraCalcManager1.GetCalcSettings(txtBalance)

            Dim intValue = txtBalance.Tag ' calcSettings.FormulaResult.Value
            If Convert.ToInt32(txtPayment.Value) > intValue Then
                Factory.ShowBalloonTip(String.Format("收款金額 {0} 不得超過應收餘額 {1}", Convert.ToInt32(txtPayment.Value), intValue))
                txtPayment.Focus()
                txtPayment.SelectAll()
                Exit Sub
            End If
        End If

        Dim newPayment As ord010_payment = Nothing
        newPayment = New ord010_payment
        newPayment.record_state = BeautyDAL.enuRecordState.Inserted
        newPayment.pkey = Guid.NewGuid
        newPayment.order_num = OrderHeader.order_num

        newPayment.amount = Convert.ToInt32(txtPayment.Value)
        Select Case cbxPaymentType.Value
            Case "CREDIT"
                'If cbxBankName.SelectedIndex < 0 Then
                '    MessageBox.Show("必須指定信用卡發卡銀行", "系統提示", MessageBoxButtons.OK)
                '    cbxBankName.Focus()
                '    Exit Sub
                'End If
            Case "REFUND"
                If cboRefundType.SelectedIndex < 0 Then
                    Factory.ShowBalloonTip("退款類型必須指定")
                    cboRefundType.Focus()
                    Exit Sub
                End If

                'If cboRefundType.SelectedIndex < 0 Then
                '    MessageBox.Show("退款類型必須指定", "系統提示", MessageBoxButtons.OK)
                '    cboRefundType.Focus()
                '    Exit Sub
                'End If
                If MessageBox.Show("此為退款金額" & vbCrLf & "確定新增退款金額?", "退款機制", MessageBoxButtons.OKCancel) = DialogResult.Cancel Then
                    Exit Sub
                End If
                newPayment.amount = -Math.Abs(Convert.ToInt32(newPayment.amount))
        End Select

        newPayment.payment_type = cbxPaymentType.Value
        newPayment.payment_descr = cbxPaymentType.Text

        Select Case newPayment.payment_type
            Case "CREDIT"
                Dim route_num As String = ""
                route_num = cbxBankName.Value & ""
                If Not String.IsNullOrEmpty(route_num) Then
                    newPayment.route_num = route_num
                    Dim bank_name As String = cbxBankName.Text
                    bank_name = IIf(bank_name.Split(" ").Count > 1, bank_name.Split(" ")(0), bank_name)
                    newPayment.bank_name = bank_name
                End If
            Case "REFUND"
                newPayment.refund_type = cboRefundType.Value
                newPayment.refund_type_name = cboRefundType.Text
        End Select
        If newPayment.payment_type <> "REFUND" Then
            newPayment.refund_type = Nothing
            newPayment.refund_type_name = Nothing
        End If


        If dtpInvoiceDate.Value Is Nothing Then
            newPayment.create_date = DateTime.Now
        Else
            newPayment.create_date = dtpInvoiceDate.Value
        End If

        newPayment.create_id = CurrentUser.instance.LoginInfo.emp_id
        newPayment.create_name = CurrentUser.instance.LoginInfo.emp_name
        newPayment.invoice_type = cbxInvoiceType.Value
        newPayment.invoice_no = txtInvoiceNo.Value
        newPayment.create_receipt = False

        'Dim gr = grdPayments.Rows.Band.AddNew()
        'gr.Tag = newPayment
        'Dim dr As UltraDataRow = gr.ListObject
        'dr.Tag = newPayment

        'With newPayment
        '    gr.Cells("pkey").Value = newPayment.pkey
        '    gr.Cells("order_num").Value = newPayment.order_num
        '    gr.Cells("payment_type").Value = .payment_type
        '    gr.Cells("amount").Value = .amount
        '    gr.Cells("create_id").Value = .create_id
        '    gr.Cells("create_date").Value = .create_date.Value.ToString("yyyy年MM月dd日")
        '    gr.Cells("payment_descr").Value = .payment_descr
        '    gr.Cells("create_name").Value = .create_name
        '    gr.Cells("invoice_type").Value = .invoice_type
        '    gr.Cells("invoice_no").Value = .invoice_no
        '    gr.Cells("bank_name").Value = .bank_name
        '    gr.Cells("refund_type").Value = .refund_type_name
        'End With
        'gr.Update()

        UpdateCommonOrderHeader()

        orderPayments.Add(newPayment)
        LoadPayments()

        txtPayment.Value = 0
        txtInvoiceNo.Text = String.Empty
        dtpInvoiceDate.Value = DateTime.Today
        cbxInvoiceType.Value = 2
        btnAddPayment.Tag = Nothing
        btnAddPayment.Text = "新增"
        cbxPaymentType.SelectedIndex = 0
    End Sub

    Private Sub txtPayment_AfterEnterEditMode(sender As Object, e As EventArgs) Handles txtPayment.AfterEnterEditMode
        txtPayment.SelectAll()
    End Sub

    Private Sub txtPayment_GotFocus(sender As Object, e As EventArgs) Handles txtPayment.GotFocus
        txtPayment.SelectAll()
    End Sub

    Private Sub txtPayment_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtPayment.KeyDown
        If e.KeyCode = Keys.Enter Then
            btnAddPayment.PerformClick()
        End If
    End Sub

    Private Sub grdPayments_AfterRowsDeleted(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdPayments.AfterRowsDeleted
        btnAddPayment.Tag = Nothing
        btnAddPayment.Text = "新增"
    End Sub

    Private Sub grdPayments_BeforeRowsDeleted(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs) Handles grdPayments.BeforeRowsDeleted
        e.DisplayPromptMsg = False

        If OrderHeader IsNot Nothing AndAlso OrderHeader.is_closed Then
            Factory.ShowBalloonTip("此訂單已結案" & vbCrLf & "不可刪除")
            e.Cancel = True
            Exit Sub
        End If
        '是否已審核
        Dim is_reviewed As Boolean = False
        is_reviewed = CType(e.Rows(0).Tag, ord010_payment).is_reviewed

        '是否已入帳
        Dim is_approved As Boolean = False
        is_approved = CType(e.Rows(0).Tag, ord010_payment).is_approved
        Dim IsSharedPayment = CType(e.Rows(0).Tag, ord010_payment).IsSharedPayment

        If is_approved Then
            Factory.ShowBalloonTip("此付款記錄已入帳" & vbCrLf & "不可刪除")
            e.Cancel = True
            Exit Sub
        ElseIf IsSharedPayment Then
            Factory.ShowBalloonTip("此付款記錄已作收款分配" & vbCrLf & "不可刪除")
            e.Cancel = True
            Exit Sub
        Else
            If MessageBox.Show("確定移除此筆支付款項?", "移除警告", MessageBoxButtons.OKCancel) = DialogResult.OK Then
                Dim obj = orderPayments.Where(Function(p) p.pkey = e.Rows(0).Cells("pkey").Value).FirstOrDefault
                If obj IsNot Nothing Then
                    obj.record_state = enuRecordState.Deleted
                    If Not String.IsNullOrEmpty(OrderHeader.order_num) Then
                        Dim rs As New ReturnStatus
                        UpdateCommonOrderHeader()
                        'rs = OrderFactory.UpdateOrder(orderHeader)
                        'If rs.IsSuccess Then
                        '    rs = OrderFactory.DeleteOrderPayment(obj)
                        '    If rs.IsSuccess Then
                        '        orderPayments.Remove(obj)
                        '    Else
                        '        Factory.ShowBalloonTip(rs.message, "移除失敗")
                        '    End If
                        'Else
                        '    Factory.ShowBalloonTip(rs.message, "訂單表頭更新失敗")
                        'End If

                    End If

                    If grdPayments.Rows.Count > 0 Then
                        grdPayments.Rows(0).Selected = True
                    End If
                End If
            Else
                e.Cancel = True
            End If
        End If

    End Sub

    Private Sub UltraCalcManager1_CalculationsCompleted(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UltraCalcManager1.CalculationsCompleted

        'Dim intBalance As Integer
        'If IsNumeric(txtBalance.Text) Then
        '    intBalance = Convert.ToInt32(txtBalance.Text)
        '    If intBalance <= 0 Then
        '        cbxIsPaidOff.Checked = True
        '    Else
        '        cbxIsPaidOff.Checked = False
        '    End If
        'End If
    End Sub

    Private Sub btnPhoto_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If custObj Is Nothing Then
            Factory.ShowBalloonTip("請先指定客戶")
            Exit Sub
        End If
        Dim frm As New frmCustPhotoLibrary
        frm.custObj = custObj
        frm.orderHeader = OrderHeader
        frm.ShowDialog()
    End Sub

    Public Sub New()

        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub

    Private Sub txtMemo_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtMemo.ValueChanged
        If OrderHeader IsNot Nothing Then
            OrderHeader.memo = txtMemo.Value
        End If
    End Sub

    Private Sub btnRemvePayment_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRemvePayment.Click
        If grdPayments.ActiveRow IsNot Nothing Then
            grdPayments.ActiveRow.Delete()
        End If
    End Sub

    Private Sub txtPayment_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtPayment.Click
        txtPayment.SelectAll()
    End Sub

    Private Sub UltraLabel17_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UltraLabel17.Click

    End Sub

    Private Sub grdPayments_DoubleClickRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles grdPayments.DoubleClickRow
        'Dim obj As ord010_payment = e.Row.Tag

        'If orderHeader IsNot Nothing AndAlso orderHeader.is_closed Then
        '    Factory.ShowBalloonTip("此訂單已結案" & vbCrLf & "不能修改")
        '    Exit Sub
        'ElseIf obj.is_reviewed.HasValue AndAlso obj.is_reviewed Then
        '    Factory.ShowBalloonTip("此付款記錄已審核" & vbCrLf & "不能修改")
        '    Exit Sub
        'Else
        '    cbxInvoiceType.Value = obj.invoice_type
        '    txtInvoiceNo.Value = obj.invoice_no
        '    cbxPaymentType.Value = obj.payment_type
        '    txtPayment.Text = Math.Abs(Convert.ToInt32(obj.amount))
        '    dtpInvoiceDate.Value = obj.create_date

        '    Select Case cbxPaymentType.Value
        '        Case "CREDIT"
        '            If Not String.IsNullOrEmpty(obj.route_num & "") Then
        '                cbxBankName.Value = obj.route_num
        '            End If
        '            pnlCreditCard.Visible = True
        '            pnlRefundType.Visible = False
        '            pnlBankInfo.Visible = True
        '        Case "REFUND"
        '            If Not String.IsNullOrEmpty(obj.refund_type) Then
        '                cboRefundType.Value = obj.refund_type
        '            End If
        '            pnlCreditCard.Visible = False
        '            pnlRefundType.Visible = True
        '            pnlBankInfo.Visible = True
        '        Case Else
        '            pnlBankInfo.Visible = False
        '    End Select


        '    btnAddPayment.Tag = e.Row
        '    btnAddPayment.Text = "修改"
        'End If
    End Sub

    Private Sub dtpOrderDate_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dtpOrderDate.ValueChanged
        'orderHeader.create_date = dtpOrderDate.Value

    End Sub

    Private Sub btnItemAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnItemAdd.Click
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

        Dim frm As New Selectors.frmSelectSaleItems

        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            Dim orderItemObj = frm.orderObj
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
                gr.Cells("base_price").Value = .base_price * .qty

                If .shared_payment.HasValue Then
                    gr.Cells("shared_payment").Value = .shared_payment
                End If
                gr.Update()
            End With

        End If
        frm.Dispose()
    End Sub

    Private Sub grdProdList_AfterSelectChange(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs)
        If grdProdList.Selected.Rows.Count > 0 Then
            If OrderHeader.is_closed Then
                btnItemRemove.Enabled = False
            Else
                btnItemRemove.Enabled = True
            End If
        Else
            btnItemRemove.Enabled = False
        End If

    End Sub

    Private Sub grdProdList_BeforeRowsDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs)
        e.DisplayPromptMsg = False
        If OrderHeader.is_closed Then
            e.Cancel = True
            Exit Sub
        End If
        Dim pkey As Guid = e.Rows(0).GetCellValue("pkey")
        Dim prod_no As String = e.Rows(0).GetCellValue("prod_no")
        Dim prod_name As String = e.Rows(0).GetCellValue("prod_name")
        Dim qty As Integer = e.Rows(0).GetCellValue("qty")

        If MessageBox.Show(String.Format("產品代碼:{0}" & vbCrLf & "產品名稱:{1}" & vbCrLf & "訂購數量:{2}" & vbCrLf & vbCrLf & "確定移除此項目?", prod_no, prod_name, qty), "移除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
            e.Cancel = True
        Else
            Dim qry = ProdItems.Where(Function(p) p.pkey = pkey).FirstOrDefault
            If qry IsNot Nothing Then
                qry.is_deleted = True
            End If
        End If
    End Sub

    Private Sub grdProdList_ClickCellButton(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs)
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

    Private Sub grdProdList_InitializeRow(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.InitializeRowEventArgs)
        If Not String.IsNullOrEmpty(e.Row.GetCellValue("img_id") & "") Then
            e.Row.Cells("btnImage").Activation = Activation.ActivateOnly
        Else
            e.Row.Cells("btnImage").Activation = Activation.Disabled
        End If
    End Sub

    Private Sub btnItemRemove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnItemRemove.Click
        If grdProdList.ActiveRow IsNot Nothing Then
            grdProdList.ActiveRow.Delete(False)
        End If
    End Sub

    Private Sub btnCustSelect_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCustSelect.Click
        Dim frm As New frm客戶清單
        Dim cust_id As String = ""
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
                End If
            End If
        Else
            lblCustName.Text = String.Empty
        End If
        frm.Dispose()
    End Sub

    Private Sub grdPayments_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdPayments.AfterSelectChange
        If OrderHeader IsNot Nothing AndAlso OrderHeader.is_closed Then
            btnRemvePayment.Enabled = False
        Else
            If grdPayments.ActiveRow IsNot Nothing Then
                btnRemvePayment.Enabled = True
            Else
                btnRemvePayment.Enabled = False
            End If
        End If

    End Sub

    Private Sub txtCreateID_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtCreateID.ValueChanged
        'If orderHeader IsNot Nothing Then
        '    orderHeader.create_id = txtCreateID.Tag
        'End If
    End Sub

    Private Sub btnCreateID_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCreateID.Click
        Dim frm As New Selectors.frmSelectEmp
        If frm.ShowDialog() = DialogResult.OK Then
            txtCreateID.Text = frm.returnEMP.emp_name
            txtCreateID.Tag = frm.returnEMP.emp_id
        End If
    End Sub

    Private Sub grdItems_ClickCellButton(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs)
        Select Case e.Cell.Column.Key
            Case "photo_track"
                If custObj Is Nothing Then
                    Factory.ShowBalloonTip("請先指定訂單客戶")
                    Exit Sub
                ElseIf String.IsNullOrEmpty(OrderHeader.order_num) Then
                    Factory.ShowBalloonTip("需先產生訂單(編號)後,方可檢視/修改影像追蹤")
                    Exit Sub
                End If
                Dim frm As New frmCustPhotoLibrary
                frm.custObj = custObj
                frm.orderHeader = OrderHeader
                frm.detailItem = e.Cell.Row.Tag
                If frm.ShowDialog = DialogResult.OK Then
                    e.Cell.Value = frm.GetPhotoTrackCount
                End If
        End Select

    End Sub

    Private Sub cbxPaymentType_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxPaymentType.SelectionChangeCommitted
        pnlBankInfo.Visible = False
        Select Case cbxPaymentType.Value
            Case "CREDIT"
                pnlCreditCard.Visible = True
                pnlRefundType.Visible = False
                pnlBankInfo.Visible = True
                cboRefundType.SelectedIndex = -1
            Case "REFUND"
                pnlRefundType.Visible = True
                pnlBankInfo.Visible = True
                cboRefundType.SelectedIndex = 0
                pnlCreditCard.Visible = False
            Case Else
                pnlBankInfo.Visible = False
                cboRefundType.SelectedIndex = -1
        End Select

    End Sub

    Private Sub btnCreateMerge_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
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

    Private Sub grdItems_DoubleClickRow(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs)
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

    Private Sub lblTitle_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lblTitle.Click

    End Sub

    Private Sub chkIsTransferred_CheckStateChanged(sender As Object, e As EventArgs) Handles chkIsTransferred.CheckStateChanged
        If chkIsTransferred.Checked Then
            cboTransferredStore.Enabled = True
        Else
            cboTransferredStore.Enabled = False
            cboTransferredStore.SelectedIndex = 0
        End If
    End Sub

    Private Sub grdProdList_BeforeRowsDeleted1(sender As Object, e As BeforeRowsDeletedEventArgs) Handles grdProdList.BeforeRowsDeleted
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

    Private Sub grdProdList_Paint(sender As Object, e As PaintEventArgs) Handles grdProdList.Paint
        If grdProdList.ActiveRow IsNot Nothing Then
            btnItemRemove.Enabled = True
        Else
            btnItemRemove.Enabled = False
        End If

        UpdatePricePanel()
    End Sub

    Private Sub grdPayments_Paint(sender As Object, e As PaintEventArgs) Handles grdPayments.Paint
        If grdPayments.ActiveRow IsNot Nothing Then
            btnRemvePayment.Enabled = True
        Else
            btnRemvePayment.Enabled = False
        End If

        UpdatePricePanel()
    End Sub

    Private Sub grdItems_BeforeRowsDeleted1(sender As Object, e As BeforeRowsDeletedEventArgs) Handles grdItems.BeforeRowsDeleted

    End Sub

    Private Sub UltraLabel11_Click(sender As Object, e As EventArgs)

    End Sub

    Sub UpdatePricePanel()
        Dim total_price As Integer = 0
        Dim total_base_price As Integer = 0
        Dim total_payment As Integer = 0
        For Each item In grdItems.Rows
            Dim dc As ord010_item = item.Tag
            If dc Is Nothing Then
                Throw New Exception("Empty ord010_item.tag")
            End If
            If dc.sale_price.HasValue Then
                total_price += dc.sale_price.Value
            End If
            If dc.base_price.HasValue Then
                total_base_price += dc.base_price.Value
            End If
        Next

        For Each item In grdProdList.Rows
            Dim dc As ord020_item = item.Tag
            If dc Is Nothing Then
                Throw New Exception("Empty ord020_item.tag")
            End If
            If dc.sale_price.HasValue Then
                total_price += dc.sale_price.Value
            End If
            If dc.base_price.HasValue Then
                total_base_price += dc.base_price.Value
            End If
        Next

        For Each item In grdPayments.Rows
            Dim dc As ord010_payment = item.Tag
            If dc Is Nothing Then
                Throw New Exception("Empty ord010_payment.tag")
            End If
            If dc.amount.HasValue Then
                total_payment += dc.amount.Value
            End If
        Next
        lblTotalPrice.Text = total_price.ToString("#,##0")
        lblTotalPrice.Tag = total_price

        lblTotalBasePrice.Text = total_base_price.ToString("#,##0")
        lblTotalBasePrice.Tag = total_base_price

        txtPaidAmount.Text = total_payment.ToString("#,##0")
        txtPaidAmount.Tag = total_payment

        Dim intBalance As Integer = total_price - total_payment
        txtBalance.Text = intBalance.ToString("#,##0")
        txtBalance.Tag = intBalance

        If intBalance <= 0 Then
            cbxIsPaidOff.Checked = True
        Else
            cbxIsPaidOff.Checked = False
        End If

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
    End Sub

    Private Sub bwUpdate_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwUpdate.DoWork
        Dim rs As New ReturnStatus
        Dim action As String = e.Argument
        Try
            Dim strOrdNo As String = ""
            Dim ord_pkey As Guid = Guid.Empty
            Select Case OrderFactory.CurrentFormMode
                Case Factory.enuFormMode.Create
                    If OrderHeader.pkey = Guid.Empty Then
                        OrderHeader.pkey = Guid.NewGuid
                    End If
                    ord_pkey = OrderHeader.pkey

                    If Not String.IsNullOrEmpty(OrderHeader.order_num) Then
                        Throw New Exception(LangTo("已存在的訂單被重覆使用"))
                    Else
                        strOrdNo = Factory.GetNextNum("ORD")
                        OrderHeader.order_num = strOrdNo
                    End If

                    OrderHeader.cust_id = CurrentCustomer.instance.CustInfo.instance.cust_id
                    OrderHeader.cust_name = CurrentCustomer.instance.CustInfo.instance.cust_name
                    If Not OrderHeader.secret_garden.HasValue Then
                        OrderHeader.secret_garden = False
                    End If
                    OrderHeader.is_closed = False
                    OrderHeader.create_date = dtpOrderDate.Value
                    OrderHeader.create_id = txtCreateID.Tag

                    For Each item In OrderItems
                        item.ord_pkey = ord_pkey
                        item.order_num = strOrdNo
                        item.orderH_num = strOrdNo
                        If Not item.shared_payment.HasValue Then
                            item.shared_payment = 0
                        End If
                    Next
                    For Each item In ProdItems
                        item.orderP_num = strOrdNo
                        If Not item.shared_payment.HasValue Then
                            item.shared_payment = 0
                        End If
                    Next
                    For Each item In orderPayments
                        item.order_num = strOrdNo
                    Next

                    rs = OrderFactory.UpdateOrder(OrderHeader)
                    If Not rs.IsSuccess Then
                        Throw New Exception(rs.message)
                    End If
                    rs = OrderFactory.UpdateOrderItems(OrderItems)
                    If Not rs.IsSuccess Then
                        Throw New Exception("訂單明細(療程)更新失敗" & vbCrLf & rs.message)
                    End If
                    rs = OrderFactory.UpdateOrder020Items(ProdItems)
                    If Not rs.IsSuccess Then
                        Throw New Exception("訂單明細(產品)更新失敗" & vbCrLf & rs.message)
                    End If
                    rs = OrderFactory.UpdateOrderPayments(strOrdNo, orderPayments)
                    If Not rs.IsSuccess Then
                        Throw New Exception("訂單付款明細更新失敗" & vbCrLf & rs.message)
                    End If
                    If NeedFillSharedPayment Then
                        rs = OrderFactory.補足未分配收款(strOrdNo)
                        If Not rs.IsSuccess Then
                            Throw New Exception("收款分配失敗,原因:" & vbCrLf & rs.message)
                        Else
                            orderPayments = OrderFactory.GetOrderPaymentsByOrderNum(strOrdNo)
                        End If
                    End If
                Case Else
                    Try
                        rs = OrderFactory.ValidateRefundItems(OrderItems, orderPayments)
                        If Not rs.IsSuccess() Then
                            Throw New Exception(rs.message)
                        End If
                        strOrdNo = OrderHeader.order_num
                        ord_pkey = OrderHeader.pkey
                        LogFactory.LogOrderShadowTable(strOrdNo, LogFactory.enuAction.UPDATE, "訂單修改")

                        For Each item In OrderItems
                            item.ord_pkey = ord_pkey
                            item.orderH_num = strOrdNo
                            item.order_num = strOrdNo
                        Next
                        For Each item In ProdItems
                            item.orderP_num = strOrdNo
                        Next
                        If orderPayments Is Nothing Then
                            orderPayments = New List(Of ord010_payment)
                        End If
                        For Each item In orderPayments
                            item.order_num = strOrdNo
                        Next

                        rs = OrderFactory.UpdateOrder(OrderHeader)
                        If Not rs.IsSuccess Then
                            Throw New Exception("訂單更新失敗" & vbCrLf & rs.message)
                        End If
                        rs = OrderFactory.UpdateOrderItems(OrderItems)
                        If Not rs.IsSuccess Then
                            Throw New Exception("訂單明細(療程)更新失敗" & vbCrLf & rs.message)
                        End If
                        rs = OrderFactory.UpdateOrder020Items(ProdItems)
                        If Not rs.IsSuccess Then
                            Throw New Exception("訂單明細(產品)更新失敗" & vbCrLf & rs.message)
                        End If
                        rs = OrderFactory.UpdateOrderPayments(strOrdNo, orderPayments)
                        If Not rs.IsSuccess Then
                            Throw New Exception("訂單付款明細更新失敗" & vbCrLf & rs.message)
                        End If

                        If NeedFillSharedPayment Then
                            rs = OrderFactory.補足未分配收款(strOrdNo)
                            If Not rs.IsSuccess Then
                                Throw New Exception("收款分配失敗,原因:" & vbCrLf & rs.message)
                            Else
                                orderPayments = OrderFactory.GetOrderPaymentsByOrderNum(strOrdNo)
                            End If
                        End If

                    Catch ex As Exception
                        'db.Transaction.Rollback()
                        Factory.ShowBalloonTip(ex.Message, "訂單更新失敗")
                    Finally
                        'If db.Connection.State = ConnectionState.Open Then
                        '    db.Connection.Close()
                        'End If
                    End Try
            End Select
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try

        rs.Tag = action
        e.Result = rs
    End Sub

    Private Sub bwUpdate_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwUpdate.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim strOrdNo As String = OrderHeader.order_num
                        Dim rs As ReturnStatus = e.Result
                        Dim action As String = rs.Tag

                        Select Case OrderFactory.CurrentFormMode
                            Case Factory.enuFormMode.Create
                                If rs.IsSuccess Then
                                    If NeedFillSharedPayment Then
                                        LoadPayments()
                                    End If

                                    LogFactory.LogOrderShadowTableAsync(strOrdNo, LogFactory.enuAction.INSERT, "訂單建立")
                                    rs.message = LangTo(String.Format("產生訂單號碼 [{0}]", strOrdNo))
                                    btnConfirm.Text = "列印訂單"
                                    lblOrdNo.Text = strOrdNo

                                    OrderFactory.CurrentFormMode = Factory.enuFormMode.Edit

                                    LoadGrdItems()
                                    RaiseEvent OnConfirm(strOrdNo)
                                    'dtpOrderDate.Enabled = False
                                    btnCreateID.Enabled = False
                                End If
                                RaiseEvent OnUpdateOrderCompleted(rs, "NEW")

                            Case Else
                                If rs.IsSuccess Then
                                    If action = "PRINT" Then
                                        rs.message = LangTo(String.Format("準備產生列印白單 [{0}]", strOrdNo))
                                    Else
                                        rs.message = LangTo(String.Format("修改訂單號碼 [{0}]成功", strOrdNo))
                                    End If

                                    LoadGrdItems()
                                    RaiseEvent OnConfirm(strOrdNo)
                                End If
                                RaiseEvent OnUpdateOrderCompleted(rs, "UPDATE")
                        End Select

                        If action = "PRINT" Then
                            '列印訂單
                            Dim frm As New ReportViewer(lblOrdNo.Text, ReportViewer.enuFormName.OrderAgreement)
                            frm.ShowDialog()
                        End If

                    End Sub)
    End Sub

    Public Event OnUpdateOrderCompleted(rs As ReturnStatus, action As String)

    Private Sub cboRefundType_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cboRefundType.SelectionChangeCommitted

    End Sub

    Private Sub lblCustName_Paint(sender As Object, e As PaintEventArgs) Handles lblCustName.Paint
        Try
            Dim special_guest As Boolean? = False
            If CurrentCustomer.instance.HasCustomerInfo Then
                special_guest = CurrentCustomer.instance.CustInfo.instance.special_guest
            End If
            Select Case special_guest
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

    Sub BindOrderHead()
#Region "清除資料綁定"
        chkPortraitRight.DataBindings.Clear()
        lblPortraitRightNumber.DataBindings.Clear()
        lblPortraitRightType.DataBindings.Clear()
        lblPortraitRightProcedureType.DataBindings.Clear()
        lblPortraitRightSystemNumber.DataBindings.Clear()
        'btnViewPortraitRightAgreement.DataBindings.Clear()
        pnlPortraitRightDetail.DataBindings.Clear()
#End Region

#Region "資料綁定"
        chkPortraitRight.DataBindings.Add("Checked", OrderHeader, "HasPortraitRight", True, DataSourceUpdateMode.OnPropertyChanged)
        lblPortraitRightNumber.DataBindings.Add(New Binding("Text", OrderHeader, "PortraitRightNumber", True, DataSourceUpdateMode.OnPropertyChanged))
        lblPortraitRightType.DataBindings.Add(New Binding("Text", OrderHeader, "PortraitRightType", True, DataSourceUpdateMode.OnPropertyChanged))
        lblPortraitRightProcedureType.DataBindings.Add(New Binding("Text", OrderHeader, "PortraitRightProcedureType", True, DataSourceUpdateMode.OnPropertyChanged))
        lblPortraitRightSystemNumber.DataBindings.Add(New Binding("Text", OrderHeader, "PortraitRightSystemNumber", True, DataSourceUpdateMode.OnPropertyChanged))
        'btnViewPortraitRightAgreement.DataBindings.Add(New Binding("Visible", OrderHeader, "HasPortraitRightFileUploaded", True, DataSourceUpdateMode.OnPropertyChanged))
        pnlPortraitRightDetail.DataBindings.Add("Visible", OrderHeader, "HasPortraitRight", True, DataSourceUpdateMode.OnPropertyChanged)
#End Region

    End Sub

    Private Sub chkPortraitRight_CheckedValueChanged(sender As Object, e As EventArgs) Handles chkPortraitRight.CheckedValueChanged
        pnlPortraitRightDetail.Visible = OrderHeader.HasPortraitRight
        If OrderHeader.HasPortraitRight Then
            lblPortraitRight.Appearance.BackColor = Drawing.Color.FromArgb(255, 168, 168, 255)
        Else
            lblPortraitRight.Appearance.BackColor = Drawing.Color.Transparent
        End If
    End Sub

    Private Sub btnViewPortraitRightAgreement_Click(sender As Object, e As EventArgs) Handles btnViewPortraitRightAgreement.Click

        Dim frm As New frmPortraitRightAttachment(OrderHeader.PortraitRightAttachments, frmPortraitRightAttachment.enuFormMode.DisplayOnly)
        Select Case OrderFactory.CurrentFormMode
            Case Factory.enuFormMode.Edit
                frm.FormMode = frmPortraitRightAttachment.enuFormMode.Edit
            Case Else
                frm.FormMode = frmPortraitRightAttachment.enuFormMode.DisplayOnly
        End Select
        AddHandler frm.OnSuccessFileUploaded, Sub()
                                                  UpdatePortraitRightAttachmentsViewButtonText()
                                              End Sub
        AddHandler frm.OnDeleteFile, Sub()
                                         UpdatePortraitRightAttachmentsViewButtonText()
                                     End Sub
        If frm.ShowDialog(Me) = DialogResult.OK Then
            UpdatePortraitRightAttachmentsViewButtonText()
        End If

    End Sub


End Class
