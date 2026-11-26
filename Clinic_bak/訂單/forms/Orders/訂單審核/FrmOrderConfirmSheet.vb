Imports BeautyBase
Imports BeautyDAL
Public Class FrmOrderConfirmSheet

    Private _ordHeader As ord010
    Public Property ordHeader() As ord010
        Get
            Return _ordHeader
        End Get
        Set(ByVal value As ord010)
            _ordHeader = value
        End Set
    End Property

    Private _orderRealReceiving As Integer
    Public Property orderRealReceiving() As Integer
        Get
            Return _orderRealReceiving
        End Get
        Set(ByVal value As Integer)
            _orderRealReceiving = value
        End Set
    End Property

    Dim pb As New frmLoadingData

    Private Sub FrmOrderConfirmSheet_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If pb IsNot Nothing Then
            pb.Hide()
            pb.Dispose()
            pb = Nothing
        End If
    End Sub
    Private Sub frmConsultSheet_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'UcOrderInfo1.LoadOrderInfo(ordHeader.order_num)
        Dim uc As New ucOrderInfo
        pnlHeader.Controls.Add(uc)
        uc.Dock = DockStyle.Top
        uc.BringToFront()
        uc.LoadOrderInfo(ordHeader.order_num)

        LoadInit()
        BindingControl()
        'ordHeader.auditor = CurrentUser.instance.LoginInfo.emp_name

        If Not bwLoadPayments.IsBusy Then
            pb.ShowLoadingBar()
            bwLoadPayments.RunWorkerAsync()
        End If
        If Not bwLoadCommConfig.IsBusy Then
            pb.ShowLoadingBar()
            bwLoadCommConfig.RunWorkerAsync()
        End If
        If Not bwLoadComm.IsBusy Then
            pb.ShowLoadingBar()
            bwLoadComm.RunWorkerAsync()
        End If

    End Sub

    Sub LoadPayments()
        bsPayment.Rows.SetCount(orderPayments.Count)
        For i As Integer = 0 To orderPayments.Count - 1
            With grdPayments.Rows(i)
                .Tag = orderPayments(i)
                .Cells("pkey").Value = orderPayments(i).pkey
                .Cells("order_num").Value = orderPayments(i).order_num
                .Cells("payment_type").Value = orderPayments(i).payment_type
                .Cells("amount").Value = orderPayments(i).amount
                .Cells("create_id").Value = orderPayments(i).create_id
                .Cells("create_date").Value = orderPayments(i).create_date
                .Cells("create_name").Value = orderPayments(i).create_name
                .Cells("payment_descr").Value = orderPayments(i).payment_descr
                .Cells("invoice_type").Value = orderPayments(i).invoice_type
                .Cells("invoice_no").Value = orderPayments(i).invoice_no
                .Cells("bank_name").Value = orderPayments(i).bank_name
                .Update()
            End With
        Next
    End Sub

    Sub LoadComm(lst As List(Of ord010_commission))
        Dim order_no As String = ordHeader.order_num
        Dim is_approved As Boolean = ordHeader.is_approved

        '收現獎金
        Dim cashLst = lst.Where(Function(p) p.bonus_type = "C").ToList()
        dsCash.Rows.SetCount(cashLst.Count)
        For i As Integer = 0 To cashLst.Count - 1
            Dim dr = grdCash.Rows(i)
            Dim newObj = cashLst(i)
            With dr
                .Tag = newObj
                .Cells("pkey").Value = newObj.pkey
                .Cells("order_num").Value = newObj.order_num
                .Cells("emp_id").Value = newObj.emp_id
                .Cells("emp_name").Value = newObj.emp_name
                .Cells("create_id").Value = newObj.create_id
                .Cells("create_name").Value = newObj.create_name
                .Cells("create_date").Value = newObj.create_date
                If newObj.perc_general.HasValue Then
                    .Cells("perc_general").Value = newObj.perc_general
                End If
                If newObj.perc_credit.HasValue Then
                    .Cells("perc_credit").Value = newObj.perc_credit
                End If
                If newObj.perc_cash.HasValue Then
                    .Cells("perc_cash").Value = newObj.perc_cash
                End If
                If Not newObj.amount.HasValue Then
                    newObj.amount = 0
                End If
                .Cells("amount").Value = newObj.amount
                .Update()
            End With
        Next

        '還未核准
        If Not is_approved Then
            Dim Paymentlst = OrderFactory.GetOrderPaymentsByOrderNum(order_no)
            Dim cplst = Paymentlst.Where(Function(p) p.payment_type <> "CREDIT").ToList()
            Dim emp_idList = cplst.Select(Function(p) p.create_id).ToList().Distinct()
            Dim emp_id As String
            'For i As Integer = 0 To emp_idList.Count - 1
            emp_id = ordHeader.create_id ' emp_idList(i)
            If grdCash.Rows.Where(Function(p) (p.Cells("emp_id").Value & "").ToString().ToLower() = emp_id.ToLower()).FirstOrDefault Is Nothing Then
                Dim newObj As New ord010_commission
                newObj.pkey = Guid.NewGuid
                newObj.order_num = order_no
                newObj.emp_id = emp_id 'emp_idList(i)
                newObj.emp_name = ordHeader.create_name ' cplst.Where(Function(p) p.create_id = emp_id).Select(Function(p) p.create_name).ToList()(0)
                newObj.create_id = CurrentUser.instance.LoginInfo.emp_id
                newObj.create_name = CurrentUser.instance.LoginInfo.emp_name
                newObj.create_date = DateTime.Now
                'newObj.perc_general = intAvgCashPerc
                'newObj.amount = newObj.amount
                Dim dr = grdCash.Rows.Band.AddNew
                With dr
                    .Tag = newObj

                    .Cells("pkey").Value = Guid.NewGuid
                    .Cells("order_num").Value = order_no
                    .Cells("emp_id").Value = emp_id ' emp_idList(i)
                    .Cells("emp_name").Value = ordHeader.create_name ' cplst.Where(Function(p) p.create_id = emp_id).Select(Function(p) p.create_name).ToList()(0)
                    .Cells("create_id").Value = CurrentUser.instance.LoginInfo.emp_id
                    .Cells("create_name").Value = CurrentUser.instance.LoginInfo.emp_name
                    .Cells("create_date").Value = DateTime.Now
                    '.Cells("perc_general").Value = intAvgCashPerc
                    '.Cells("amount").Value = newObj.amount
                    .Update()
                End With
            End If


            'Next

            Dim intSharedCash As Integer = lblCashBonusCalc.Tag
            Dim emp_count As Integer = grdCash.Rows.Count
            Dim intCashPerc As Double = txtCashBonusPerc.Text
            If emp_count > 0 Then
                If emp_idList.Count > 0 Then
                    Dim intAvgCashPerc As Double = Math.Round(intCashPerc / emp_count, 2)

                    For Each item In grdCash.Rows
                        item.Cells("perc_general").Value = intAvgCashPerc
                        item.Cells("amount").Value = Math.Round(intSharedCash / emp_count, 0)

                        CType(item.Tag, ord010_commission).perc_general = intAvgCashPerc
                        CType(item.Tag, ord010_commission).amount = Math.Round(intSharedCash / emp_count, 0)
                        item.Update()
                    Next
                End If
            End If

        End If

        '操作獎金
        'Dim ordItemsList = OrderFactory.GetOrderItemsByOrderPkey(ordHeader.pkey)
        'dsOperate1.Rows.SetCount(ordItemsList.Count)

        ''療程金額
        'Dim intSaleAmount As Integer = txtSaleAmount.Text
        'Dim intCash As Integer, intCredit As Integer
        'Integer.TryParse(txtSaleCash.Text, intCash)
        'Integer.TryParse(txtSaleCredit.Text, intCredit)
        ''實收金額
        'Dim realReceiving As Integer = intCash + intCredit
        ''按療程價分攤實收金額
        'Dim sharedRealReceiving As Integer
        'For i As Integer = 0 To ordItemsList.Count - 1
        '    sharedRealReceiving = realReceiving * (ordItemsList(i).sale_price / intSaleAmount)

        '    Dim dr = grdOperate1.Rows(i)
        '    dr.Tag = ordItemsList(i)
        '    dr.Cells("pkey").Value = ordItemsList(i).pkey
        '    dr.Cells("ord_pkey").Value = ordItemsList(i).ord_pkey
        '    dr.Cells("heal_detail_no").Value = ordItemsList(i).heal_detail_no
        '    dr.Cells("detail_name").Value = String.Format("{0}/{1}/{2}", ordItemsList(i).master_name, ordItemsList(i).item_name, ordItemsList(i).detail_name)
        '    dr.Cells("sale_count").Value = ordItemsList(i).sale_count
        '    dr.Cells("sale_price").Value = sharedRealReceiving 'ordItemsList(i).sale_price
        '    dr.Cells("discount").Value = ordItemsList(i).discount
        '    dr.Cells("comm_cost").Value = ordItemsList(i).comm_cost
        '    dr.Cells("log_type").Value = ordItemsList(i).log_type
        '    dr.Update()

        '    Dim pkey As Guid = ordItemsList(i).pkey
        '    Select Case ordItemsList(i).log_type
        '        Case "L"
        '            Dim doctorList = Treatment.instance.GetLaserTreatCount(pkey, "D")
        '            Dim totalcount As Integer = doctorList.Select(Function(p) p.treat_count).ToList().Sum()

        '            Dim commCost As Integer = ordItemsList(i).comm_cost
        '            For Each item In doctorList
        '                item.amount = commCost * item.treat_count
        '                item.total_amount = Math.Floor((sharedRealReceiving - item.amount) * item.perc / 100)
        '            Next



        '            'Dim operateList As New List(Of TreatCount)

        '            dsOperate1.Rows(dr.Index).GetChildRows("drList").SetCount(doctorList.Count)
        '            For j As Integer = 0 To doctorList.Count - 1
        '                Dim cdr = dr.ChildBands("drList").Rows(j)
        '                cdr.Tag = doctorList(j)
        '                cdr.Cells("emp_id").Value = doctorList(j).emp_id
        '                cdr.Cells("emp_name").Value = doctorList(j).emp_name
        '                cdr.Cells("real_receiving").Value = sharedRealReceiving
        '                cdr.Cells("treat_count").Value = doctorList(j).treat_count
        '                cdr.Cells("treat_cost").Value = doctorList(j).amount
        '                cdr.Cells("amount").Value = sharedRealReceiving - doctorList(j).amount
        '                cdr.Cells("perc").Value = doctorList(j).perc
        '                cdr.Cells("total_amount").Value = Math.Floor((sharedRealReceiving - doctorList(j).amount) * doctorList(j).perc / 100)
        '                cdr.Update()
        '            Next

        '            Dim opList = Treatment.instance.GetLaserTreatCount(pkey, "O")
        '            dsOperate1.Rows(dr.Index).GetChildRows("opList").SetCount(opList.Count)
        '            For j As Integer = 0 To opList.Count - 1
        '                Dim cdr = dr.ChildBands("opList").Rows(j)
        '                cdr.Tag = opList(j)
        '                cdr.Cells("emp_id").Value = opList(j).emp_id
        '                cdr.Cells("emp_name").Value = opList(j).emp_name
        '                cdr.Cells("treat_count").Value = opList(j).treat_count
        '                cdr.Cells("treat_cost").Value = opList(j).amount
        '                'cdr.Cells("amount").Value = sharedRealReceiving - doctorList(j).amount
        '                cdr.Cells("total_amount").Value = opList(j).treat_count * opList(j).amount
        '                cdr.Update()
        '            Next
        '        Case "N"
        '        Case "D"
        '        Case "M"
        '        Case "O"
        '    End Select
        'Next



        'Dim operateLst = lst.Where(Function(p) p.bonus_type = "O").ToList()
        'dsOperate.Rows.SetCount(operateLst.Count)
        'For i As Integer = 0 To operateLst.Count - 1
        '    Dim dr = grdOperate.Rows(i)
        '    Dim newObj = operateLst(i)
        '    With dr
        '        .Tag = newObj
        '        .Cells("pkey").Value = newObj.pkey
        '        .Cells("order_num").Value = newObj.order_num
        '        .Cells("emp_id").Value = newObj.emp_id
        '        .Cells("emp_name").Value = newObj.emp_name
        '        .Cells("create_id").Value = newObj.create_id
        '        .Cells("create_name").Value = newObj.create_name
        '        .Cells("create_date").Value = newObj.create_date

        '        .Cells("base_bonus").Value = newObj.base_bonus
        '        .Cells("bonus_hour").Value = newObj.bonus_hour
        '        If newObj.amount.HasValue Then
        '            .Cells("amount").Value = newObj.amount
        '        End If
        '        .Update()
        '    End With
        'Next

        '轉介獎金
        Dim ord_pkey As Guid = ordHeader.pkey
        Dim order_num As String = ordHeader.order_num
        Dim tsfCalList = OrderFactory.GetOrderItemsByOrderPkey(ord_pkey)
        Dim tsfProdList = OrderFactory.GetProdOrderItems(order_num)

        Dim cust_id As String = ordHeader.cust_id
        Dim ords = CommFactory.GetCommTransferOrders(cust_id)
        Dim tsfCount As Integer = ords.Count + 1
        grdTsfCalList.Rows.Band.Header.Caption = String.Format("產品項目獎金分配比率 [轉介]: 第 {0} 次轉介", ords.Count + 1)

        dsTsfCalList.Rows.Clear()
        Dim prod_no As String = "", method_code As String = ""
        Dim sale_price As Integer = 0
        '療程項目清單
        For Each item In tsfCalList
            Dim dr = grdTsfCalList.Rows.Band.AddNew
            dr.Tag = item

            dr.Cells("pkey").Value = item.pkey
            dr.Cells("prod_no").Value = item.heal_detail_no
            dr.Cells("prod_name").Value = item.detail_full_name
            If Not item.sale_price.HasValue Then
                item.sale_price = 0
            End If
            dr.Cells("sale_price").Value = item.sale_price
            If item.sale_price = 0 Then
                prod_no = item.heal_detail_no
                Dim detailObj As heal_detail = Treatment.instance.GetHealDetail(prod_no)
                If detailObj IsNot Nothing Then
                    method_code = item.method_code
                    Select Case method_code
                        Case "P"
                            If detailObj.pack_price.HasValue Then
                                sale_price = detailObj.pack_price
                            Else
                                sale_price = 0
                            End If

                        Case "S"
                            If detailObj.unit_price.HasValue Then
                                sale_price = detailObj.unit_price * item.qty
                            Else
                                sale_price = 0
                            End If
                    End Select
                    dr.Cells("real_receiving").Value = 0 '-(sale_price)
                    dr.Cells("apportioned_cost").Value = sale_price
                Else
                    dr.Cells("real_receiving").Value = 0
                End If

                'Else
                '    dr.Cells("real_receiving").Value = tsfCalList(i).real_receiving
            End If

            If tsfCount = 1 Then
                If item.comm_tsf_first = Nothing Then
                    dr.Cells("tsf_perc").Value = 0
                Else
                    dr.Cells("tsf_perc").Value = item.comm_tsf_first
                End If
            Else
                If item.comm_tsf_next = Nothing Then
                    dr.Cells("tsf_perc").Value = 0
                Else
                    dr.Cells("tsf_perc").Value = item.comm_tsf_next
                End If
            End If


            dr.Cells("ptype").Value = "療程"
            dr.Update()
        Next

        '保耗品清單
        For Each item In tsfProdList
            Dim dr = grdTsfCalList.Rows.Band.AddNew
            dr.Tag = item
            prod_no = item.prod_no
            dr.Cells("pkey").Value = item.pkey
            dr.Cells("prod_no").Value = prod_no
            Dim prodObj = SupFactory.GetProd010ByProdNo(prod_no)
            Dim prod_name As String = ""
            If prodObj IsNot Nothing Then
                prod_name = String.Format("{0}{1}", item.prod_name, IIf(Not String.IsNullOrEmpty(prodObj.prod_sub_cat), " [" & prodObj.prod_sub_cat & "]", ""))
            Else
                prod_name = item.prod_name
            End If
            dr.Cells("prod_name").Value = prod_name

            dr.Cells("sale_price").Value = item.sale_price
            If item.sale_price = 0 Then
                prod_no = item.prod_no
                sale_price = SupFactory.GetLastPurchasePrice(prod_no)
                dr.Cells("real_receiving").Value = -(sale_price)
            End If

            If prodObj IsNot Nothing Then
                Dim pkey_sub_cat As Guid = Guid.Empty

                If prodObj.pkey_sub_cat.HasValue Then
                    pkey_sub_cat = prodObj.pkey_sub_cat
                    Dim subCatObj = SupFactory.GetProdSubCategory(pkey_sub_cat)
                    If subCatObj IsNot Nothing Then
                        If tsfCount = 1 Then
                            If subCatObj.comm_tsf_first.HasValue Then
                                dr.Cells("tsf_perc").Value = subCatObj.comm_tsf_first
                            Else
                                dr.Cells("tsf_perc").Value = 0
                            End If
                        Else
                            If subCatObj.comm_tsf_next.HasValue Then
                                dr.Cells("tsf_perc").Value = subCatObj.comm_tsf_next
                            Else
                                dr.Cells("tsf_perc").Value = 0
                            End If
                        End If
                    Else
                        dr.Cells("tsf_perc").Value = 0
                    End If
                Else
                    dr.Cells("tsf_perc").Value = 0
                End If
            Else
                dr.Cells("tsf_perc").Value = 0
            End If
            dr.Cells("ptype").Value = "保耗品"
            dr.Update()
        Next

        '訂單實收金額
        Dim intRealReceiving As Integer = orderRealReceiving
        '需分攤的贈送應銷售金額
        Dim sharedCost As Integer = 0 'Math.Abs(grdTsfCalList.Rows.Where(Function(p) p.Cells("sale_price").Value = 0).Select(Function(p) Convert.ToInt32(p.Cells("apportioned_cost").Value)).ToList().Sum)
        '項目分攤後實金額
        Dim intItemRealReceiving As Integer = 0
        '訂單銷售金額
        Dim intOrderSalePrice As Integer = ordHeader.payable_amount
        '項目分攤百分比
        Dim dblSharedPerc As Double
        For Each item In grdTsfCalList.Rows.Where(Function(p) p.Cells("sale_price").Value > 0).ToList
            '計算有銷售金額項目的分配比例
            dblSharedPerc = Convert.ToInt32(item.Cells("sale_price").Value) / intOrderSalePrice
            item.Cells("apportioned_cost").Value = -Math.Abs(Math.Round((sharedCost * dblSharedPerc), 0))
            '計算每個項目實際收到的金額(實收金額*分配百分比 - 按比例分攤的贈送應銷售金額)
            intItemRealReceiving = intRealReceiving * dblSharedPerc - Math.Round((sharedCost * dblSharedPerc), 0)
            item.Cells("real_receiving").Value = intItemRealReceiving
            item.Cells("tsf_comm").Value = Math.Round(intItemRealReceiving * item.Cells("tsf_perc").Value / 100, 0)
            item.Update()
        Next

        '取得已存在資料庫的分攤人員
        Dim transferLst = lst.Where(Function(p) p.bonus_type = "T").ToList()
        dsTransfer.Rows.SetCount(transferLst.Count)
        For i As Integer = 0 To transferLst.Count - 1
            Dim dr = grdTransfer.Rows(i)
            Dim newObj = transferLst(i)
            With dr
                .Tag = newObj
                .Cells("pkey").Value = newObj.pkey
                .Cells("order_num").Value = newObj.order_num
                .Cells("emp_id").Value = newObj.emp_id
                .Cells("emp_name").Value = newObj.emp_name
                .Cells("create_id").Value = newObj.create_id
                .Cells("create_name").Value = newObj.create_name
                .Cells("create_date").Value = newObj.create_date

                '.Cells("transfer_count").Value = newObj.transfer_count
                If newObj.amount.HasValue Then
                    .Cells("amount").Value = newObj.amount
                End If
                .Update()
            End With
        Next

        '業務獎金
        Dim saleLst = lst.Where(Function(p) p.bonus_type = "S").ToList()
        dsSale.Rows.SetCount(saleLst.Count)
        For i As Integer = 0 To saleLst.Count - 1
            Dim dr = grdSale.Rows(i)
            Dim newObj = saleLst(i)
            With dr
                .Tag = newObj
                .Cells("pkey").Value = newObj.pkey
                .Cells("order_num").Value = newObj.order_num
                .Cells("emp_id").Value = newObj.emp_id
                .Cells("emp_name").Value = newObj.emp_name
                .Cells("create_id").Value = newObj.create_id
                .Cells("create_name").Value = newObj.create_name
                .Cells("create_date").Value = newObj.create_date
                If newObj.position_id.HasValue Then
                    .Cells("position_id").Value = newObj.position_id
                    .Cells("position").Value = newObj.position_name
                End If
                If newObj.amount.HasValue Then
                    .Cells("amount").Value = newObj.amount
                End If
                .Update()
            End With
        Next

        '還未核准
        If Not is_approved Then
            '取得訂單處理人員
            Dim emp_id As String = ordHeader.create_id
            Dim emp_name As String = ordHeader.create_name
            If grdSale.Rows.Where(Function(p) (p.Cells("emp_id").Value & "").ToString().ToLower() = emp_id.ToLower()).FirstOrDefault IsNot Nothing Then
                Exit Sub
            End If

            Dim posList = Emp.GetPositionsByEmpID(emp_id)
            If posList.Count = 0 Then
                Exit Sub
            End If

            Dim poslst As List(Of String) = (New String() {"醫美師", "諮詢師"}).ToList()

            If Not posList.Where(Function(p) poslst.Contains(p.position)).Any Then
                Exit Sub
            End If


            Dim newObj As New ord010_commission
            newObj.pkey = Guid.NewGuid
            newObj.order_num = order_no
            newObj.emp_id = emp_id
            newObj.emp_name = emp_name
            newObj.create_id = CurrentUser.instance.LoginInfo.emp_id
            newObj.create_name = CurrentUser.instance.LoginInfo.emp_name
            newObj.create_date = DateTime.Now
            newObj.position_id = posList(0).position_id
            newObj.position_name = posList(0).position
            Dim dr = grdSale.Rows.Band.AddNew
            With dr
                .Tag = newObj

                .Cells("pkey").Value = Guid.NewGuid
                .Cells("order_num").Value = order_no
                .Cells("emp_id").Value = emp_id
                .Cells("emp_name").Value = emp_name
                .Cells("position_id").Value = newObj.position_id
                .Cells("position").Value = newObj.position_name
                .Cells("create_id").Value = CurrentUser.instance.LoginInfo.emp_id
                .Cells("create_name").Value = CurrentUser.instance.LoginInfo.emp_name
                .Cells("create_date").Value = DateTime.Now
                .Update()
            End With

            CalSaleConfig()

            'Dim emp_count As Integer = grdSale.Rows.Count
            'Dim avgAmount As Integer = 0
            'If emp_count > 0 Then
            '    Dim intTotalSaleAmount As Integer = 0
            '    If grdTsfCalList.Rows.Count > 0 Then
            '        intTotalSaleAmount = grdTsfCalList.Rows.Select(Function(p) Convert.ToInt32(Math.Round(p.Cells("real_receiving").Value * p.Cells("sale_perc").Value / 100, 0))).ToList().Sum()
            '    End If

            '    avgAmount = Math.Round(intTotalSaleAmount / emp_count, 0)
            'End If
            'For Each item In grdSale.Rows
            '    Dim obj = CType(item.Tag, ord010_commission)
            '    obj.amount = avgAmount
            '    item.Cells("amount").Value = avgAmount
            '    item.Update()
            'Next
        End If
    End Sub

    Sub CalSaleConfig()
        Dim empCount As Integer = grdSale.Rows.Count
        Dim position_name As String = ""
        If empCount > 0 Then
            '產品類型
            Dim ptype As String = ""
            '產品代碼
            Dim prod_no As String = ""
            '每人平圴後的實收金額
            Dim indRealReceiving As Integer = Math.Round(orderRealReceiving / empCount, 0)
            '每項產品實際收款金額
            Dim sharedRealReceiving As Integer = 0
            '訂單銷售金額
            Dim sale_price As Integer = ordHeader.payable_amount
            '單項產品銷售金額
            Dim itemSalePrice As Integer
            Dim position_id As Integer
            For Each dr In grdSale.Rows
                If dr.Cells("position_id").Value Is DBNull.Value Then
                    Continue For
                End If

                position_id = dr.Cells("position_id").Value

                Dim bonusAmount As Integer = 0

                For Each item In grdTsfCalList.Rows.Where(Function(p) p.Cells("sale_price").Value > 0)
                    ptype = item.Cells("ptype").Value
                    prod_no = item.Cells("prod_no").Value
                    itemSalePrice = item.Cells("sale_price").Value
                    '產品實際收款金額 = 個人分得的實收金額 * 產品項目所佔銷售金額百分比
                    sharedRealReceiving = indRealReceiving * (itemSalePrice / sale_price)
                    Dim perc As Double
                    Select Case ptype
                        Case "療程"
                            perc = CommFactory.GetSalePerc(position_id, "H", prod_no, sharedRealReceiving)
                        Case "保耗品"
                            perc = CommFactory.GetSalePerc(position_id, "P", prod_no, sharedRealReceiving)
                    End Select
                    bonusAmount += Math.Round(sharedRealReceiving * perc / 100, 0)
                Next

                dr.Cells("amount").Value = bonusAmount

                dr.Update()
                CType(dr.Tag, ord010_commission).amount = bonusAmount
            Next
        End If
    End Sub

    Private _commConfigs As List(Of comm_config)
    Public Property commConfigs() As List(Of comm_config)
        Get
            Return _commConfigs
        End Get
        Set(ByVal value As List(Of comm_config))
            _commConfigs = value
        End Set
    End Property

    Sub LoadCommConfig()
        Dim cashConfig = commConfigs.Where(Function(p) p.comm_type = "C").FirstOrDefault
        If cashConfig IsNot Nothing Then
            txtCashBonusPerc.Text = cashConfig.perc1
        End If
        Dim operateConfigs = commConfigs.Where(Function(p) p.comm_type = "O").ToList

        'If operateConfigs.Count > 0 Then
        '    txtOperateBase.Text = operateConfigs(0).amount
        'End If

        'Dim transferConfig = commConfigs.Where(Function(p) p.comm_type = "T").FirstOrDefault
    End Sub

    Sub LoadInit()
        cbxApproved.Value = False
        Dim calcSettings As Infragistics.Win.UltraWinCalcManager.CalcSettings
        'calcSettings = UltraCalcManager1.GetCalcSettings(txtOperateBase)
        'calcSettings.Alias = "OperateBase"
        'calcSettings.PropertyName = "Text"

        'calcSettings = UltraCalcManager1.GetCalcSettings(txtOperateHour)
        'calcSettings.Alias = "OperateHour"
        'calcSettings.PropertyName = "Text"
        'calcSettings = UltraCalcManager1.GetCalcSettings(lblOperateCalc)
        'calcSettings.Alias = "OperateCalc"
        'calcSettings.PropertyName = "Text"
        'calcSettings.Formula = "[//OperateBase] * [//OperateHour]"


        calcSettings = UltraCalcManager1.GetCalcSettings(txtCashSumm)
        calcSettings.Alias = "CashSumm"
        calcSettings.PropertyName = "Text"
        calcSettings.Formula = " Sum([//grdCash/Band 0/amount]) "

        calcSettings = UltraCalcManager1.GetCalcSettings(txtOperateSumm)
        calcSettings.Alias = "OperateSumm"
        calcSettings.PropertyName = "Text"
        calcSettings.Formula = " Sum([//grdOperate/Band 0/amount]) "

        calcSettings = UltraCalcManager1.GetCalcSettings(txtTransferSumm)
        calcSettings.Alias = "TransferSumm"
        calcSettings.PropertyName = "Text"
        calcSettings.Formula = " Sum([//grdTransfer/Band 0/amount]) "

        calcSettings = UltraCalcManager1.GetCalcSettings(txtSaleSumm)
        calcSettings.Alias = "SaleSumm"
        calcSettings.PropertyName = "Text"
        calcSettings.Formula = " Sum([//grdSale/Band 0/amount]) "

        calcSettings = UltraCalcManager1.GetCalcSettings(txtBonusSumm)
        calcSettings.Alias = "BonusSumm"
        calcSettings.PropertyName = "Text"
        calcSettings.Formula = "[//CashSumm] + [//OperateSumm] + [//TransferSumm] + [//SaleSumm]"

        calcSettings = UltraCalcManager1.GetCalcSettings(txtSaleCash)
        calcSettings.Alias = "OrderCash"
        calcSettings.PropertyName = "Text"

        calcSettings = UltraCalcManager1.GetCalcSettings(txtSaleCredit)
        calcSettings.Alias = "OrderCredit"
        calcSettings.PropertyName = "Text"

        'calcSettings = UltraCalcManager1.GetCalcSettings(lblOrderRealReceiving)
        'calcSettings.Alias = "OrderRealReceiving"
        'calcSettings.PropertyName = "Text"
        'calcSettings.Formula = " [//OrderCash] + [//OrderCredit] "

        calcSettings = UltraCalcManager1.GetCalcSettings(lblTsfAmount)
        calcSettings.Alias = "TsfAmount"
        calcSettings.PropertyName = "Text"
        calcSettings.Formula = " Sum([//grdTsfCalList/Band 0/tsf_comm]) "

        'calcSettings = UltraCalcManager1.GetCalcSettings(lblSaleAmount)
        'calcSettings.Alias = "SaleAmount"
        'calcSettings.PropertyName = "Text"
        'calcSettings.Formula = " Sum([//grdTsfCalList/Band 0/sale_bonus]) "
    End Sub

    Sub BindingControl()
        'txtOrderNum.DataBindings.Add("value", ordHeader, "order_num", True, DataSourceUpdateMode.OnPropertyChanged)
        'txtSaleAmount.DataBindings.Add("value", ordHeader, "payable_amount", True, DataSourceUpdateMode.OnPropertyChanged)
        txtSaleCash.DataBindings.Add("value", ordHeader, "cash_amount", True, DataSourceUpdateMode.OnPropertyChanged, 0)
        txtSaleCredit.DataBindings.Add("value", ordHeader, "credit_amount", True, DataSourceUpdateMode.OnPropertyChanged, 0)

        cbxApproved.DataBindings.Add("value", ordHeader, "is_approved", True, DataSourceUpdateMode.OnPropertyChanged)
        txtAuditor.DataBindings.Add("value", ordHeader, "auditor", True, DataSourceUpdateMode.OnPropertyChanged)
        txtCustName.DataBindings.Add("value", ordHeader, "cust_name", True, DataSourceUpdateMode.OnPropertyChanged)

        'cbxCommType.DataBindings.Add("value", ordHeader, "comm_type", True, DataSourceUpdateMode.OnPropertyChanged, "PERC")
        'txtPerc.DataBindings.Add("value", ordHeader, "perc_comm", True, DataSourceUpdateMode.OnPropertyChanged)
        'txtAfterCalc.DataBindings.Add("value", ordHeader, "commission", True, DataSourceUpdateMode.OnPropertyChanged)


        If ordHeader.is_closed.HasValue AndAlso ordHeader.is_closed Then
            txtIsClosed.Text = "已結案"
            txtIsClosed.Appearance.BackColor = Color.FromArgb(255, 225, 225, 225)
            btnForceClosed.Tag = ""
            btnForceClosed.Enabled = False
        Else
            txtIsClosed.Text = "未結案"
            txtIsClosed.Appearance.BackColor = System.Drawing.Color.FromArgb(255, 255, 225, 225)
            btnForceClosed.Enabled = True
            btnForceClosed.Tag = "F"
        End If

        If ordHeader.is_force_closed.HasValue AndAlso ordHeader.is_force_closed Then
            txtIsClosed.Text = "強制結案"
            txtIsClosed.Appearance.BackColor = Color.FromArgb(255, 225, 225, 255)
            btnForceClosed.Tag = "U"
            btnForceClosed.Text = "變更未結案"
            btnForceClosed.Enabled = True
        End If
    End Sub

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuClose"
                DialogResult = Windows.Forms.DialogResult.Cancel
            Case "mnuSave"
                grdCash.PerformAction(Infragistics.Win.UltraWinGrid.UltraGridAction.ExitEditMode)

                'ordHeader.comm_type = cbxCommType.Value
                'ordHeader.perc_comm = txtPerc.Value
                ordHeader.auditor = txtAuditor.Value
                'If IsNumeric(txtComm.Value) Then
                '    ordHeader.commission = Convert.ToInt32(txtComm.Value)
                'End If
                ordHeader.is_approved = cbxApproved.Value

                Dim rs As ReturnStatus = OrderFactory.UpdateOrder(ordHeader)
                If rs.IsSuccess Then
                    '變更付款審核狀態
                    If ordHeader.is_approved Then
                        rs = OrderFactory.ChangePaymentReviewStatus(ordHeader.order_num, ordHeader.is_approved)
                    End If

                    Dim commList As New List(Of ord010_commission)
                    Dim comm As ord010_commission
                    For Each item In grdCash.Rows
                        comm = New ord010_commission
                        commList.Add(comm)
                        comm.pkey = item.Cells("pkey").Value
                        comm.order_num = item.Cells("order_num").Value
                        comm.emp_id = item.Cells("emp_id").Value
                        If IsNumeric(item.Cells("perc_general").Value) Then
                            comm.perc_general = item.Cells("perc_general").Value
                        End If
                        If IsNumeric(item.Cells("perc_credit").Value) Then
                            comm.perc_credit = item.Cells("perc_credit").Value
                        End If
                        If IsNumeric(item.Cells("perc_cash").Value) Then
                            comm.perc_cash = item.Cells("perc_cash").Value
                        End If
                        If item.Cells("amount").Value IsNot DBNull.Value Then
                            comm.amount = item.Cells("amount").Value
                        End If

                        comm.create_id = item.Cells("create_id").Value
                        comm.create_date = item.Cells("create_date").Value

                        comm.bonus_type = "C"
                    Next

                    For Each item In grdTransfer.Rows
                        comm = New ord010_commission
                        commList.Add(comm)
                        comm.pkey = item.Cells("pkey").Value
                        comm.order_num = item.Cells("order_num").Value
                        comm.emp_id = item.Cells("emp_id").Value
                        'comm.transfer_count = item.Cells("transfer_count").Value
                        comm.amount = item.Cells("amount").Value

                        comm.create_id = item.Cells("create_id").Value
                        comm.create_date = item.Cells("create_date").Value
                        comm.bonus_type = "T"
                    Next

                    For Each item In grdSale.Rows
                        comm = New ord010_commission
                        commList.Add(comm)
                        comm.pkey = item.Cells("pkey").Value
                        comm.order_num = item.Cells("order_num").Value
                        comm.emp_id = item.Cells("emp_id").Value
                        comm.amount = item.Cells("amount").Value

                        comm.create_id = item.Cells("create_id").Value
                        comm.create_date = item.Cells("create_date").Value
                        comm.position_id = item.Cells("position_id").Value

                        comm.bonus_type = "S"
                    Next

                    rs = OrderFactory.UpdateOrderCommission(ordHeader.order_num, commList)
                    Dim ordItems = OrderFactory.GetOrderItemsByOrderPkey(ordHeader.pkey)

                    OrderFactory.UpdateOrderItemsTsfCount(ordItems)
                    If rs.IsSuccess Then
                        Factory.ShowBalloonTip("訂單更新成功")
                        DialogResult = Windows.Forms.DialogResult.OK
                    Else
                        Factory.ShowBalloonTip(rs.message, "更新失敗")
                    End If

                Else
                    Factory.ShowBalloonTip(rs.message, "更新失敗")
                End If
        End Select
    End Sub

    Private Sub txtPerc_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub txtPerc_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub txtPerc_Leave(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub cbxCommType_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'Select Case cbxCommType.Value
        '    Case "PERC"
        '        txtPerc.Enabled = True
        '        txtComm.Enabled = False

        '        Dim intPerc As Integer
        '        If Integer.TryParse(txtPerc.Value, intPerc) Then
        '            ordHeader.commission = Math.Round(Convert.ToDouble(ordHeader.payable_amount * intPerc / 100), 0)
        '        End If
        '    Case "FIX"
        '        txtPerc.Enabled = False
        '        txtComm.Enabled = True
        '        If IsNumeric(txtComm.Value) Then
        '            ordHeader.commission = Convert.ToInt32(txtComm.Value)
        '        End If
        'End Select
    End Sub

    Private Sub txtPerc_ValueChanged_1(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'Dim intPerc As Integer
        'If Integer.TryParse(txtPerc.Value, intPerc) Then
        '    If ordHeader IsNot Nothing Then
        '        ordHeader.commission = Math.Round(Convert.ToDouble(ordHeader.payable_amount * intPerc / 100), 0)
        '    End If
        'End If
    End Sub

    'Private Sub txtComm_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
    '    If IsNumeric(txtComm.Value) Then
    '        If ordHeader IsNot Nothing Then
    '            ordHeader.commission = Convert.ToInt32(txtComm.Value)
    '        End If
    '    End If
    'End Sub

    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAddCash.Click
        Dim frm As New Selectors.frmSelectEmp
        If frm.ShowDialog() = Windows.Forms.DialogResult.OK Then
            Dim emp = frm.returnEMP
            If grdCash.Rows.Where(Function(p) p.Cells("emp_id").Value = emp.emp_id).FirstOrDefault IsNot Nothing Then
                Factory.ShowBalloonTip(String.Format("員工[{0}]已經存在!!", emp.emp_name), "員工帳號重覆")
                Exit Sub
            End If

            Dim newObj As New ord010_commission
            newObj.pkey = Guid.NewGuid
            newObj.order_num = ordHeader.order_num
            newObj.emp_id = emp.emp_id
            newObj.emp_name = emp.emp_name
            newObj.bonus_type = "C" '收現獎金類型

            newObj.create_id = CurrentUser.instance.LoginInfo.emp_id
            newObj.create_date = DateTime.Now
            newObj.create_name = CurrentUser.instance.LoginInfo.emp_name
            Dim dblCashBonusPerc As Double
            If Double.TryParse(txtCashBonusPerc.Value, dblCashBonusPerc) Then
                newObj.perc_general = dblCashBonusPerc
            Else
                newObj.perc_general = 0.3
            End If

            newObj.perc_cash = 0
            newObj.perc_credit = 0
            newObj.amount = Convert.ToDouble(lblCashBonusCalc.Tag)

            Dim dr = grdCash.Rows.Band.AddNew
            With dr
                .Tag = newObj
                .Cells("pkey").Value = newObj.pkey
                .Cells("order_num").Value = newObj.order_num
                .Cells("emp_id").Value = newObj.emp_id
                .Cells("emp_name").Value = newObj.emp_name
                .Cells("create_id").Value = newObj.create_id
                .Cells("create_name").Value = newObj.create_name
                .Cells("create_date").Value = newObj.create_date
                .Cells("perc_general").Value = newObj.perc_general
                .Cells("perc_cash").Value = newObj.perc_cash
                .Cells("perc_credit").Value = newObj.perc_credit
                .Cells("amount").Value = newObj.amount
            End With
            dr.Update()

            Dim emp_count As Integer = grdCash.Rows.Count
            If emp_count > 0 Then
                Dim intAvailableCash As Integer = lblCashBonusCalc.Tag
                Dim avgPerc As Double = Math.Round(txtCashBonusPerc.Text / emp_count, 2)
                For Each item In grdCash.Rows
                    item.Cells("amount").Value = Math.Round(intAvailableCash / emp_count)
                    item.Cells("perc_general").Value = avgPerc
                    Dim obj = CType(item.Tag, ord010_commission)
                    obj.amount = Math.Round(intAvailableCash / emp_count)
                    obj.perc_general = avgPerc
                    item.Update()
                Next
            End If

        End If
    End Sub

    Private Sub grdResult_AfterCellUpdate(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdCash.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "perc_general"
                If e.Cell.Value IsNot DBNull.Value Then
                    CType(e.Cell.Row.Tag, ord010_commission).perc_general = e.Cell.Value

                    'Dim intAfterCalc As Integer
                    'If Integer.TryParse(txtSaleCash.Text, intAfterCalc) Then
                    '    Dim dblCashBonusPerc As Double
                    '    If Double.TryParse(e.Cell.Value, dblCashBonusPerc) Then
                    '        Dim dblTotal As Integer = Math.Round(intAfterCalc * dblCashBonusPerc / 100, 0)
                    '        e.Cell.Row.Cells("amount").Value = dblTotal
                    '        CType(e.Cell.Row.Tag, ord010_commission).amount = dblTotal
                    '    End If
                    'End If
                End If
            Case "perc_credit"
                If e.Cell.Value IsNot DBNull.Value Then
                    CType(e.Cell.Row.Tag, ord010_commission).perc_credit = e.Cell.Value
                End If
            Case "perc_cash"
                If e.Cell.Value IsNot DBNull.Value Then
                    CType(e.Cell.Row.Tag, ord010_commission).perc_cash = e.Cell.Value
                End If
        End Select
        e.Cell.Row.Update()
    End Sub

    Private Sub btnRemove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRemove.Click
        If grdCash.ActiveRow IsNot Nothing Then
            grdCash.ActiveRow.Delete(False)
        End If
    End Sub

    Private Sub grdCash_AfterRowsDeleted(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdCash.AfterRowsDeleted
        'If grdCash.Rows.Count = 1 Then
        '    grdCash.Rows(0).Cells("amount").Value = lblCashBonusCalc.Tag
        'ElseIf grdCash.Rows.Count > 1 Then
        '    Dim avgCash As Integer = Math.Floor(lblCashBonusCalc.Tag / grdCash.Rows.Count)
        '    For Each item In grdCash.Rows
        '        item.Cells("amount").Value = avgCash
        '        CType(item.Tag, ord010_commission).amount = avgCash
        '        item.Update()
        '    Next
        'End If

        Dim emp_count As Integer = grdCash.Rows.Count
        If emp_count > 0 Then
            Dim intAvailableCash As Integer = lblCashBonusCalc.Tag
            Dim avgPerc As Double = Math.Round(txtCashBonusPerc.Text / emp_count, 2)
            For Each item In grdCash.Rows
                item.Cells("amount").Value = Math.Round(intAvailableCash / emp_count)
                item.Cells("perc_general").Value = avgPerc
                Dim obj = CType(item.Tag, ord010_commission)
                obj.amount = Math.Round(intAvailableCash / emp_count)
                obj.perc_general = avgPerc
                item.Update()
            Next
        End If
    End Sub


    Private Sub grdResult_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdCash.AfterSelectChange
        If grdCash.ActiveRow IsNot Nothing Then
            btnRemove.Enabled = True
        Else
            btnRemove.Enabled = False
        End If
    End Sub

    Private Sub grdResult_BeforeRowsDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs) Handles grdCash.BeforeRowsDeleted
        e.DisplayPromptMsg = False
        If MessageBox.Show(String.Format("確定移除員工 [{0}]?", e.Rows(0).Cells("emp_name").Value), "移除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
            e.Cancel = True
        End If
    End Sub

    Private Sub txtAfterCalc_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'Dim intAfterCalc As Double
        'If Double.TryParse(txtAfterCalc.Text, intAfterCalc) Then

        Dim intCashTotal As Integer = txtSaleCash.Value
        Dim dblCashBonusPerc As Double
        If Double.TryParse(txtCashBonusPerc.Text, dblCashBonusPerc) Then
            Dim dblTotal As Double = Math.Floor(Math.Round(intCashTotal * dblCashBonusPerc / 100, 1))
            lblCashBonusCalc.Text = dblTotal.ToString("$#,##0")
            lblCashBonusCalc.Tag = dblTotal
        End If
        'End If

    End Sub

    Private Sub txtCashBonusPerc_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtCashBonusPerc.ValueChanged
        'Dim intAfterCalc As Integer
        'If Integer.TryParse(txtSaleCash.Text, intAfterCalc) Then
        '    Dim dblCashBonusPerc As Double
        '    If Double.TryParse(txtCashBonusPerc.Text, dblCashBonusPerc) Then
        '        Dim dblTotal As Integer = Math.Round(intAfterCalc * dblCashBonusPerc / 100, 0)
        '        lblCashBonusCalc.Text = dblTotal.ToString("$#,##0")
        '        lblCashBonusCalc.Tag = dblTotal
        '    End If
        'End If

        Dim intCashTotal As Integer = txtSaleCash.Value
        Dim dblCashBonusPerc As Double
        If Double.TryParse(txtCashBonusPerc.Text, dblCashBonusPerc) Then
            Dim dblTotal As Double = Math.Floor(Math.Round(intCashTotal * dblCashBonusPerc / 100, 1))
            lblCashBonusCalc.Text = dblTotal.ToString("$#,##0")
            lblCashBonusCalc.Tag = dblTotal
        End If
    End Sub

    'Private Sub UltraButton2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
    '    Dim posList() As String = {"醫生", "醫美師", "護士"}
    '    Dim frm As New frmSelectEmp(posList.ToList())
    '    If frm.ShowDialog() = Windows.Forms.DialogResult.OK Then
    '        Dim emp = frm.returnEMP
    '        If grdOperate.Rows.Where(Function(p) p.Cells("emp_id").Value = emp.emp_id).FirstOrDefault IsNot Nothing Then
    '            Factory.ShowBalloonTip(String.Format("員工[{0}]已經存在!!", emp.emp_name), "員工帳號重覆")
    '            Exit Sub
    '        End If
    '        Dim newObj As New ord010_commission
    '        newObj.pkey = Guid.NewGuid
    '        newObj.order_num = ordHeader.order_num
    '        newObj.emp_id = emp.emp_id
    '        newObj.emp_name = emp.emp_name

    '        newObj.create_id = CurrentUser.instance.LoginInfo.emp_id
    '        newObj.create_date = DateTime.Now
    '        newObj.create_name = CurrentUser.instance.LoginInfo.emp_name

    '        newObj.base_bonus = Convert.ToDouble(txtOperateBase.Value)
    '        newObj.bonus_hour = Convert.ToDouble(txtOperateHour.Value)
    '        newObj.bonus_type = "O"

    '        newObj.amount = Convert.ToDouble(lblOperateCalc.Text)

    '        Dim dr = grdOperate.Rows.Band.AddNew
    '        With dr
    '            .Tag = newObj
    '            .Cells("pkey").Value = newObj.pkey
    '            .Cells("order_num").Value = newObj.order_num
    '            .Cells("emp_id").Value = newObj.emp_id
    '            .Cells("emp_name").Value = newObj.emp_name
    '            .Cells("create_id").Value = newObj.create_id
    '            .Cells("create_name").Value = newObj.create_name
    '            .Cells("create_date").Value = newObj.create_date

    '            .Cells("base_bonus").Value = newObj.base_bonus
    '            .Cells("bonus_hour").Value = newObj.bonus_hour
    '            .Cells("amount").Value = newObj.amount
    '        End With
    '        dr.Update()
    '    End If
    'End Sub

    Private Sub grdOperate_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs)
        'If grdOperate.ActiveRow IsNot Nothing Then
        '    btnOperateRemove.Enabled = True
        'Else
        '    btnOperateRemove.Enabled = False
        'End If
    End Sub

    Private Sub btnOperateRemove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'If grdOperate.ActiveRow IsNot Nothing Then
        '    grdOperate.ActiveRow.Delete(False)
        'End If
    End Sub

    Private Sub btnSaleRemove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSaleRemove.Click
        If grdSale.ActiveRow IsNot Nothing Then
            grdSale.ActiveRow.Delete(False)
        End If
    End Sub

    Private Sub btnTransferRemove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnTransferRemove.Click
        If grdTransfer.ActiveRow IsNot Nothing Then
            grdTransfer.ActiveRow.Delete(False)
        End If
    End Sub

    Private Sub grdSale_AfterRowsDeleted(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdSale.AfterRowsDeleted
        'Dim emp_count As Integer = grdSale.Rows.Count
        'Dim avgAmount As Integer = 0
        'If emp_count > 0 Then
        '    avgAmount = Math.Round(lblSaleAmount.Tag / emp_count, 0)
        'End If
        'For Each item In grdSale.Rows
        '    Dim obj = CType(item.Tag, ord010_commission)
        '    obj.amount = avgAmount
        '    item.Cells("amount").Value = avgAmount
        '    item.Update()
        'Next

        CalSaleConfig()
    End Sub

    Private Sub grdSale_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdSale.AfterSelectChange
        If grdSale.ActiveRow IsNot Nothing Then
            btnSaleRemove.Enabled = True
        Else
            btnSaleRemove.Enabled = False
        End If
    End Sub

    Private Sub grdTransfer_AfterRowsDeleted(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdTransfer.AfterRowsDeleted
        Dim emp_count As Integer = grdTransfer.Rows.Count
        Dim avgAmount As Integer = 0
        If emp_count > 0 Then
            avgAmount = Math.Round(lblTsfAmount.Tag / emp_count, 0)
        End If
        For Each item In grdTransfer.Rows
            Dim obj = CType(item.Tag, ord010_commission)
            obj.amount = avgAmount
            item.Cells("amount").Value = avgAmount
            item.Update()
        Next
    End Sub

    Private Sub grdTransfer_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdTransfer.AfterSelectChange
        If grdTransfer.ActiveRow IsNot Nothing Then
            btnTransferRemove.Enabled = True
        Else
            btnTransferRemove.Enabled = False
        End If
    End Sub

    Private Sub btnAddSale_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAddSale.Click
        Dim empSelect As New Selectors.EmployeeSelectWithPosition
        empSelect.positionList = (New String() {"醫美師", "諮詢師"}).ToList()
        If empSelect.ShowDialog() = Windows.Forms.DialogResult.OK Then
            Dim emp = empSelect.returnRows(0)

            If grdSale.Rows.Where(Function(p) p.Cells("emp_id").Value = emp.emp_id AndAlso p.Cells("position_id").Value IsNot DBNull.Value AndAlso p.Cells("position_id").Value = CType(emp.Tag, sec_Position).position_id).FirstOrDefault IsNot Nothing Then
                Factory.ShowBalloonTip(String.Format("員工[{0}]/職稱[{1}] 已經存在!!", emp.emp_name, CType(emp.Tag, sec_Position).position), "員工帳號重覆")
                Exit Sub
            End If
            Dim newObj As New ord010_commission
            newObj.pkey = Guid.NewGuid
            newObj.order_num = ordHeader.order_num
            newObj.emp_id = emp.emp_id
            newObj.emp_name = emp.emp_name
            newObj.position_id = CType(emp.Tag, sec_Position).position_id
            newObj.position_name = CType(emp.Tag, sec_Position).position

            newObj.create_id = CurrentUser.instance.LoginInfo.emp_id
            newObj.create_date = DateTime.Now
            newObj.create_name = CurrentUser.instance.LoginInfo.emp_name
            newObj.bonus_type = "S"
            newObj.amount = 0
            Dim dr = grdSale.Rows.Band.AddNew
            With dr
                .Tag = newObj
                .Cells("pkey").Value = newObj.pkey
                .Cells("order_num").Value = newObj.order_num
                .Cells("emp_id").Value = newObj.emp_id
                .Cells("emp_name").Value = newObj.emp_name
                .Cells("create_id").Value = newObj.create_id
                .Cells("create_name").Value = newObj.create_name
                .Cells("create_date").Value = newObj.create_date
                .Cells("amount").Value = newObj.amount
                .Cells("position_id").Value = newObj.position_id
                .Cells("position").Value = newObj.position_name
            End With
            dr.Update()

            CalSaleConfig()
            'Dim emp_count As Integer = grdSale.Rows.Count
            'Dim avgAmount As Integer = 0
            'If emp_count > 0 Then
            '    avgAmount = Math.Round(lblSaleAmount.Tag / emp_count, 0)
            'End If
            'For Each item In grdSale.Rows
            '    Dim obj = CType(item.Tag, ord010_commission)
            '    obj.amount = avgAmount
            '    item.Cells("amount").Value = avgAmount
            '    item.Update()
            'Next

        End If
        'Dim posList() As String = {"諮詢師", "醫美師", "經理"}
        'Dim frm As New frmSelectEmp(posList.ToList())
        'If frm.ShowDialog() = Windows.Forms.DialogResult.OK Then
        '    Dim emp = frm.returnEMP
        '    If grdSale.Rows.Where(Function(p) p.Cells("emp_id").Value = emp.emp_id).FirstOrDefault IsNot Nothing Then
        '        Factory.ShowBalloonTip(String.Format("員工[{0}]已經存在!!", emp.emp_name), "員工帳號重覆")
        '        Exit Sub
        '    End If
        '    Dim newObj As New ord010_commission
        '    newObj.pkey = Guid.NewGuid
        '    newObj.order_num = ordHeader.order_num
        '    newObj.emp_id = emp.emp_id
        '    newObj.emp_name = emp.emp_name

        '    newObj.create_id = CurrentUser.instance.LoginInfo.emp_id
        '    newObj.create_date = DateTime.Now
        '    newObj.create_name = CurrentUser.instance.LoginInfo.emp_name
        '    newObj.bonus_type = "S"
        '    newObj.amount = 0
        '    Dim dr = grdSale.Rows.Band.AddNew
        '    With dr
        '        .Tag = newObj
        '        .Cells("pkey").Value = newObj.pkey
        '        .Cells("order_num").Value = newObj.order_num
        '        .Cells("emp_id").Value = newObj.emp_id
        '        .Cells("emp_name").Value = newObj.emp_name
        '        .Cells("create_id").Value = newObj.create_id
        '        .Cells("create_name").Value = newObj.create_name
        '        .Cells("create_date").Value = newObj.create_date
        '        .Cells("amount").Value = newObj.amount
        '    End With
        '    dr.Update()

        '    Dim emp_count As Integer = grdSale.Rows.Count
        '    Dim avgAmount As Integer = 0
        '    If emp_count > 0 Then
        '        avgAmount = Math.Round(lblSaleAmount.Tag / emp_count, 0)
        '    End If
        '    For Each item In grdSale.Rows
        '        Dim obj = CType(item.Tag, ord010_commission)
        '        obj.amount = avgAmount
        '        item.Cells("amount").Value = avgAmount
        '        item.Update()
        '    Next
        'End If
    End Sub

    Private Sub txtTransferPerc1_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim dblPerc1 As Double = 0, dblPerc2 As Double = 0, intTransferCount As Integer = 0, dblTotal As Double = 0
        Dim dblSharedSale As Double = 0

        Select Case intTransferCount
            Case 0
                dblTotal = 0
            Case 1
                dblTotal = Math.Round(dblSharedSale * dblPerc1 / 100, 0)
            Case Else
                dblTotal = Math.Round(dblSharedSale * dblPerc2 / 100, 0)
        End Select
    End Sub

    Private Sub UltraButton6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAddTransfer.Click
        Dim frm As New Selectors.frmSelectEmp()
        If frm.ShowDialog() = Windows.Forms.DialogResult.OK Then
            Dim emp = frm.returnEMP
            If grdTransfer.Rows.Where(Function(p) p.Cells("emp_id").Value = emp.emp_id).FirstOrDefault IsNot Nothing Then
                Factory.ShowBalloonTip(String.Format("員工[{0}]已經存在!!", emp.emp_name), "員工帳號重覆")
                Exit Sub
            End If
            Dim newObj As New ord010_commission
            newObj.pkey = Guid.NewGuid
            newObj.order_num = ordHeader.order_num
            newObj.emp_id = emp.emp_id
            newObj.emp_name = emp.emp_name

            newObj.create_id = CurrentUser.instance.LoginInfo.emp_id
            newObj.create_date = DateTime.Now
            newObj.create_name = CurrentUser.instance.LoginInfo.emp_name

            'newObj.transfer_count = Convert.ToInt32(txtTransferCount.Value)
            newObj.bonus_type = "T"

            'newObj.amount = Convert.ToDouble(lblTransferCalc.Text)

            Dim dr = grdTransfer.Rows.Band.AddNew
            With dr
                .Tag = newObj
                .Cells("pkey").Value = newObj.pkey
                .Cells("order_num").Value = newObj.order_num
                .Cells("emp_id").Value = newObj.emp_id
                .Cells("emp_name").Value = newObj.emp_name
                .Cells("create_id").Value = newObj.create_id
                .Cells("create_name").Value = newObj.create_name
                .Cells("create_date").Value = newObj.create_date

                '.Cells("transfer_count").Value = newObj.transfer_count
                .Cells("amount").Value = lblTsfAmount.Tag
            End With
            dr.Update()

            Dim emp_count As Integer = grdTransfer.Rows.Count
            Dim avgAmount As Integer = 0
            If emp_count > 0 Then
                avgAmount = Math.Round(lblTsfAmount.Tag / emp_count, 0)
            End If
            For Each item In grdTransfer.Rows
                Dim obj = CType(item.Tag, ord010_commission)
                obj.amount = avgAmount
                item.Cells("amount").Value = avgAmount
                item.Update()
            Next
        End If
    End Sub

    Private Sub grdTransfer_AfterCellUpdate(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdTransfer.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "transfer_count"
                'Dim dblPerc1 As Double = 0, dblPerc2 As Double = 0, intTransferCount As Integer = 0, dblTotal As Double = 0
                'Dim dblSharedSale As Double = 0
                ''Double.TryParse(txtTransferPerc1.Value, dblPerc1)
                ''Double.TryParse(txtTransferPerc2.Value, dblPerc2)

                'Integer.TryParse(e.Cell.Value, intTransferCount)

                'Double.TryParse(txtAfterCalc.Value, dblSharedSale)

                'Select Case intTransferCount
                '    Case 0
                '        dblTotal = 0
                '    Case 1
                '        dblTotal = Math.Round(dblSharedSale * dblPerc1 / 100, 0)
                '    Case Else
                '        dblTotal = Math.Round(dblSharedSale * dblPerc2 / 100, 0)
                'End Select
                'e.Cell.Row.Cells("amount").Value = dblTotal
        End Select
    End Sub

    Private Sub grdOperate_BeforeRowsDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs)
        e.DisplayPromptMsg = False
        If MessageBox.Show(String.Format("確定移除員工 [{0}]?", e.Rows(0).Cells("emp_name").Value), "移除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
            e.Cancel = True
        End If
    End Sub

    Private Sub grdTransfer_BeforeRowsDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs) Handles grdTransfer.BeforeRowsDeleted
        e.DisplayPromptMsg = False
        If MessageBox.Show(String.Format("確定移除員工 [{0}]?", e.Rows(0).Cells("emp_name").Value), "移除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
            e.Cancel = True
        End If
    End Sub

    Private Sub grdSale_BeforeRowsDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs) Handles grdSale.BeforeRowsDeleted
        e.DisplayPromptMsg = False
        If MessageBox.Show(String.Format("確定移除員工 [{0}]?", e.Rows(0).Cells("emp_name").Value), "移除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
            e.Cancel = True
        End If
    End Sub

    Private Sub UltraCalcManager1_FormatValue(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinCalcManager.FormatValueEventArgs) Handles UltraCalcManager1.FormatValue
        Select Case e.Control.Name
            Case "lblTsfAmount"
                e.Value = Convert.ToInt32(e.CalcValue).ToString("$#,##0")
                lblTsfAmount.Tag = e.CalcValue
            Case "lblSaleAmount"
                e.Value = Convert.ToInt32(e.CalcValue).ToString("$#,##0")
                lblSaleAmount.Tag = e.CalcValue
        End Select
    End Sub

    Private Sub grdCash_InitializeRow(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.InitializeRowEventArgs) Handles grdCash.InitializeRow

    End Sub

    Private Sub grdOperate1_InitializeRow(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.InitializeRowEventArgs)
        Select Case e.Row.Band.Key
            Case "ordItems"
                If e.Row.Cells("log_type").Value IsNot DBNull.Value Then
                    Dim log_type As String = e.Row.Cells("log_type").Value
                    Select Case log_type
                        Case "L"
                            e.Row.Cells("slog_type").Value = "電射"
                        Case "N"
                            e.Row.Cells("slog_type").Value = "針理療"
                        Case "M"
                            e.Row.Cells("slog_type").Value = "微整"
                        Case "D"
                            e.Row.Cells("slog_type").Value = "溶脂"
                        Case "O"
                            e.Row.Cells("slog_type").Value = "手術"
                    End Select
                End If

        End Select

    End Sub

    Private Sub grdOperate1_ClickCellButton(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs)
        Select Case e.Cell.Row.Band.Key
            Case "ordItems"
                Select Case e.Cell.Column.Key
                    Case "btnAdd"
                        Dim item_pkey As Guid = e.Cell.Row.Cells("pkey").Value
                        Dim frm As New frmOperateConfig
                        frm.ordHeader = ordHeader
                        Dim ord_pkey As Guid = e.Cell.Row.Cells("ord_pkey").Value
                        frm.item_pkey = item_pkey
                        frm.heal_detail_no = e.Cell.Row.Cells("heal_detail_no").Value
                        If frm.DialogResult = Windows.Forms.DialogResult.OK Then

                        End If
                    Case "btnRemove"
                End Select
        End Select
    End Sub

    Private Sub grdOperate1_DoubleClickRow(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs)
        If e.Row.ParentRow Is Nothing Then
            e.Row.Expanded = Not e.Row.Expanded
        End If
    End Sub

    Private Sub btnForceClosed_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnForceClosed.Click
        Select Case btnForceClosed.Tag
            Case "F"
                ordHeader.is_force_closed = True
                ordHeader.is_closed = True
                txtIsClosed.Text = "強制結案"
                txtIsClosed.Appearance.BackColor = Color.FromArgb(255, 225, 225, 255)

                ordHeader.force_closed_emp_id = CurrentUser.instance.LoginInfo.emp_id
                ordHeader.force_closed_date = Date.Today()
                btnForceClosed.Text = "變更未結案"
                btnForceClosed.Tag = "U"

            Case "U"
                ordHeader.is_force_closed = False
                ordHeader.is_closed = False
                txtIsClosed.Text = "未結案"
                txtIsClosed.Appearance.BackColor = Color.FromArgb(255, 255, 225, 225)

                ordHeader.force_unclosed_emp_id = CurrentUser.instance.LoginInfo.emp_id
                ordHeader.force_unclosed_date = Date.Today()
                btnForceClosed.Text = "強制結案"
                btnForceClosed.Tag = "F"
        End Select
    End Sub

    Private Sub grdTsfCalList_BeforeRowsDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs) Handles grdTsfCalList.BeforeRowsDeleted
        e.DisplayPromptMsg = False
        e.Cancel = True
    End Sub

    Private Sub grdPayments_BeforeRowsDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs) Handles grdPayments.BeforeRowsDeleted
        e.DisplayPromptMsg = False
        e.Cancel = True
    End Sub

    Private Sub pnlTransferBonus_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles pnlTransferBonus.Paint

    End Sub

    Private Sub grdSale_InitializeLayout(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.InitializeLayoutEventArgs) Handles grdSale.InitializeLayout

    End Sub

    Private Sub grdTransfer_InitializeLayout(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.InitializeLayoutEventArgs) Handles grdTransfer.InitializeLayout

    End Sub

    Private Sub grdTsfCalList_InitializeLayout(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.InitializeLayoutEventArgs) Handles grdTsfCalList.InitializeLayout

    End Sub

    Private Sub Panel13_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles Panel13.Paint

    End Sub

    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadPayments.DoWork
        Dim order_num As String = ordHeader.order_num
        orderPayments = OrderFactory.GetPaymentByOrderNum(order_num)


        '
        
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadPayments.RunWorkerCompleted
        BeginInvoke(New MethodInvoker(Sub()
                                          LoadPayments()
                                          CheckRunStatus()
                                      End Sub))
    End Sub

    Private Sub bwLoadCommConfig_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadCommConfig.DoWork
        commConfigs = CommFactory.GetCommConfigs()
    End Sub

    Private Sub bwLoadCommConfig_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadCommConfig.RunWorkerCompleted
        BeginInvoke(New MethodInvoker(Sub()
                                          LoadCommConfig()
                                          CheckRunStatus()
                                      End Sub))
    End Sub

    Private Sub bwLoadComm_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadComm.DoWork
        Dim order_no As String = ordHeader.order_num
        e.Result = OrderFactory.GetOrd010Commission(order_no)
        '訂單實收金額
        orderRealReceiving = OrderFactory.GetPaymentByOrderNum(order_no).Select(Function(p) p.amount).ToList().Sum()
    End Sub

    Private Sub bwLoadComm_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadComm.RunWorkerCompleted
        BeginInvoke(New MethodInvoker(Sub()
                                          LoadComm(e.Result)
                                          CheckRunStatus()
                                      End Sub))
    End Sub

    Sub CheckRunStatus()
        If Not bwLoadPayments.IsBusy _
            AndAlso Not bwLoadCommConfig.IsBusy _
            AndAlso Not bwLoadComm.IsBusy Then
            pb.Hide()
        End If
    End Sub
End Class