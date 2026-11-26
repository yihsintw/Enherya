Imports System.ComponentModel
Imports System.Text

Public Class uc訂單審核明細

    Private _commConfigs As List(Of comm_config)
    Public Property commConfigs() As List(Of comm_config)
        Get
            Return _commConfigs
        End Get
        Set(ByVal value As List(Of comm_config))
            _commConfigs = value
        End Set
    End Property

    Public Sub FormClosing()
        If pb IsNot Nothing Then
            pb.Hide()
            pb.Dispose()
        End If
        bwLoadComm = Nothing
        bwLoadCommConfig = Nothing
        bwLoadPayments = Nothing
        bwUpdateData = Nothing
    End Sub
    Private _orderRealReceiving As Integer
    Public Property orderRealReceiving() As Integer
        Get
            Return _orderRealReceiving
        End Get
        Set(ByVal value As Integer)
            _orderRealReceiving = value
        End Set
    End Property

    Private _ordHeader As ord010
    Public Property ordHeader() As ord010
        Get
            Return _ordHeader
        End Get
        Set(ByVal value As ord010)
            _ordHeader = value
        End Set
    End Property

    Dim pb As frmLoadingData = My.Forms.frmLoadingData
    Private Sub uc訂單審核明細_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dim uc As New ucOrderInfo
        pnlHeader.Controls.Add(uc)
        uc.Dock = DockStyle.Top
        uc.BringToFront()
        uc.LoadOrderInfo(ordHeader.order_num)

        LoadInit()
        BindingControl()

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

        'calcSettings = UltraCalcManager1.GetCalcSettings(lblTsfAmount)
        'calcSettings.Alias = "TsfAmount"
        'calcSettings.PropertyName = "Text"
        'calcSettings.Formula = " Sum([//grdTsfCalList/Band 0/tsf_comm]) "

        'calcSettings = UltraCalcManager1.GetCalcSettings(lblSaleAmount)
        'calcSettings.Alias = "SaleAmount"
        'calcSettings.PropertyName = "Text"
        'calcSettings.Formula = " Sum([//grdTsfCalList/Band 0/sale_bonus]) "
    End Sub

    Private Sub bwLoadPayments_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadPayments.DoWork
        Dim order_num As String = ordHeader.order_num
        orderPayments = OrderFactory.GetPaymentByOrderNum(order_num)
    End Sub

    Private Sub bwLoadPayments_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadPayments.RunWorkerCompleted
        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(Sub()
                                              LoadPayments()
                                              CheckRunStatus()
                                          End Sub))
        Else
            LoadPayments()
            CheckRunStatus()
        End If

    End Sub

    Sub LoadPayments()
        dsPayment.Rows.SetCount(orderPayments.Count)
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

    Sub CheckRunStatus()
        If Not bwLoadPayments.IsBusy _
            AndAlso Not bwLoadCommConfig.IsBusy _
            AndAlso Not bwLoadComm.IsBusy Then
            pb.Hide()
        End If
    End Sub

    Private Sub UltraLabel3_Click(sender As Object, e As EventArgs) Handles UltraLabel3.Click

    End Sub

    Private Sub txtReferralName_ValueChanged(sender As Object, e As EventArgs)

    End Sub

    Private _OrdReferral As ord010_referral
    Public Property OrdReferral() As ord010_referral
        Get
            Return _OrdReferral
        End Get
        Set(ByVal value As ord010_referral)
            _OrdReferral = value
        End Set
    End Property

    Public Property OrderCustomer As customer
    Private Sub bwLoadComm_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadComm.DoWork
        Dim order_no As String = ordHeader.order_num
        Dim custID As String = ordHeader.cust_id
        e.Result = OrderFactory.GetOrd010Commission(order_no)
        '訂單實收金額
        orderRealReceiving = OrderFactory.GetPaymentByOrderNum(order_no).Select(Function(p) p.amount).ToList().Sum()
        OrdReferral = OrderFactory.GetOrd010_Referral(order_no)

        Dim emp = OrderFactory.GetOrd010_ReferralEmpRelatedTo(order_no)
        If emp IsNot Nothing Then
            ReferralRelatedTo = emp.emp_name
            ReferralIDRelatedTo = emp.emp_id
        Else
            ReferralRelatedTo = OrderFactory.GetOrd010_ReferralRelatedTo(order_no)
            ReferralIDRelatedTo = ""
        End If

        OrderCustomer = CustFactory.instance.GetCustomer(custID)
        If OrderCustomer IsNot Nothing AndAlso
             OrderCustomer.FromEditor.HasValue AndAlso OrderCustomer.FromEditor.Value Then

            Dim editorName = OrderCustomer.FromEditorName
            EditorInstance = ScheduleFactory.GetOnlineEditors().FirstOrDefault(Function(p) p.EditorName = editorName)
        End If
    End Sub
    Dim EditorInstance As AppointmentOnlineEditor = Nothing
    Dim ReferralRelatedTo As String = ""
    Dim ReferralIDRelatedTo As String = ""

    Private Sub bwLoadComm_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadComm.RunWorkerCompleted
        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(Sub()
                                              LoadComm(e.Result)
                                              CheckRunStatus()
                                          End Sub))
        Else
            LoadComm(e.Result)
            CheckRunStatus()
        End If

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

            'Dim intSharedCash As Integer = lblCashBonusCalc.Tag
            'Dim emp_count As Integer = grdCash.Rows.Count
            'Dim intCashPerc As Double = txtCashBonusPerc.Text
            'If emp_count > 0 Then
            '    If emp_idList.Count > 0 Then
            '        Dim intAvgCashPerc As Double = Math.Round(intCashPerc / emp_count, 2)

            '        For Each item In grdCash.Rows
            '            item.Cells("perc_general").Value = intAvgCashPerc
            '            item.Cells("amount").Value = Math.Round(intSharedCash / emp_count, 0)

            '            CType(item.Tag, ord010_commission).perc_general = intAvgCashPerc
            '            CType(item.Tag, ord010_commission).amount = Math.Round(intSharedCash / emp_count, 0)
            '            item.Update()
            '        Next
            '    End If
            'End If

        End If

        '轉介獎金
        If OrdReferral IsNot Nothing Then
            If Not String.IsNullOrEmpty(OrdReferral.referral_id) Then
                txtReferralName.Text = OrdReferral.referral_name
                txtReferralName.Tag = OrdReferral.referral_id
                'txtOtherReferral.ReadOnly = True
            Else
                txtOtherReferral.Text = OrdReferral.referral_name
            End If

            Dim dblReferralRate = OrdReferral.referral_rate
            If dblReferralRate = 0 Then
                dblReferralRate = 0.1
            End If
            lblReferralRate.Text = String.Format("{0:0.#%}", dblReferralRate)
            lblReferralRate.Tag = dblReferralRate
        End If
        lblReferralRelatedTo.Text = ReferralRelatedTo

        Dim ord_pkey As Guid = ordHeader.pkey
        Dim order_num As String = ordHeader.order_num
        Dim tsfCalList = OrderFactory.GetOrderItemsByOrderPkey(ord_pkey)
        Dim tsfProdList = OrderFactory.GetProdOrderItems(order_num)

        Dim cust_id As String = ordHeader.cust_id
        Dim ords = CommFactory.GetCommTransferOrders(cust_id)
        Dim tsfCount As Integer = ords.Count + 1
        'grdTsfCalList.Rows.Band.Header.Caption = String.Format("產品項目獎金分配比率 [轉介]: 第 {0} 次轉介", ords.Count + 1)

        dsTsfCalList.Rows.Clear()
        Dim prod_no As String = "", method_code As String = ""
        Dim sale_price As Integer = 0
        '療程項目清單
        'For Each item In tsfCalList
        '    Dim dr = grdTsfCalList.Rows.Band.AddNew
        '    dr.Tag = item

        '    dr.Cells("pkey").Value = item.pkey
        '    dr.Cells("prod_no").Value = item.heal_detail_no
        '    dr.Cells("prod_name").Value = item.detail_full_name
        '    If Not item.sale_price.HasValue Then
        '        item.sale_price = 0
        '    End If
        '    dr.Cells("sale_price").Value = item.sale_price
        '    If item.sale_price = 0 Then
        '        prod_no = item.heal_detail_no
        '        Dim detailObj As heal_detail = Treatment.instance.GetHealDetail(prod_no)
        '        If detailObj IsNot Nothing Then
        '            method_code = item.method_code
        '            Select Case method_code
        '                Case "P"
        '                    If detailObj.pack_price.HasValue Then
        '                        sale_price = detailObj.pack_price
        '                    Else
        '                        sale_price = 0
        '                    End If

        '                Case "S"
        '                    If detailObj.unit_price.HasValue Then
        '                        sale_price = detailObj.unit_price * item.qty
        '                    Else
        '                        sale_price = 0
        '                    End If
        '            End Select
        '            dr.Cells("real_receiving").Value = 0 '-(sale_price)
        '            dr.Cells("apportioned_cost").Value = sale_price
        '        Else
        '            dr.Cells("real_receiving").Value = 0
        '        End If

        '        'Else
        '        '    dr.Cells("real_receiving").Value = tsfCalList(i).real_receiving
        '    End If

        '    If tsfCount = 1 Then
        '        If item.comm_tsf_first = Nothing Then
        '            dr.Cells("tsf_perc").Value = 0
        '        Else
        '            dr.Cells("tsf_perc").Value = item.comm_tsf_first
        '        End If
        '    Else
        '        If item.comm_tsf_next = Nothing Then
        '            dr.Cells("tsf_perc").Value = 0
        '        Else
        '            dr.Cells("tsf_perc").Value = item.comm_tsf_next
        '        End If
        '    End If


        '    dr.Cells("ptype").Value = "療程"
        '    dr.Update()
        'Next

        '保耗品清單
        'For Each item In tsfProdList
        '    Dim dr = grdTsfCalList.Rows.Band.AddNew
        '    dr.Tag = item
        '    prod_no = item.prod_no
        '    dr.Cells("pkey").Value = item.pkey
        '    dr.Cells("prod_no").Value = prod_no
        '    Dim prodObj = SupFactory.GetProd010ByProdNo(prod_no)
        '    Dim prod_name As String = ""
        '    If prodObj IsNot Nothing Then
        '        prod_name = String.Format("{0}{1}", item.prod_name, IIf(Not String.IsNullOrEmpty(prodObj.prod_sub_cat), " [" & prodObj.prod_sub_cat & "]", ""))
        '    Else
        '        prod_name = item.prod_name
        '    End If
        '    dr.Cells("prod_name").Value = prod_name

        '    dr.Cells("sale_price").Value = item.sale_price
        '    If item.sale_price = 0 Then
        '        prod_no = item.prod_no
        '        sale_price = SupFactory.GetLastPurchasePrice(prod_no)
        '        dr.Cells("real_receiving").Value = -(sale_price)
        '    End If

        '    If prodObj IsNot Nothing Then
        '        Dim pkey_sub_cat As Guid = Guid.Empty

        '        If prodObj.pkey_sub_cat.HasValue Then
        '            pkey_sub_cat = prodObj.pkey_sub_cat
        '            Dim subCatObj = SupFactory.GetProdSubCategory(pkey_sub_cat)
        '            If subCatObj IsNot Nothing Then
        '                If tsfCount = 1 Then
        '                    If subCatObj.comm_tsf_first.HasValue Then
        '                        dr.Cells("tsf_perc").Value = subCatObj.comm_tsf_first
        '                    Else
        '                        dr.Cells("tsf_perc").Value = 0
        '                    End If
        '                Else
        '                    If subCatObj.comm_tsf_next.HasValue Then
        '                        dr.Cells("tsf_perc").Value = subCatObj.comm_tsf_next
        '                    Else
        '                        dr.Cells("tsf_perc").Value = 0
        '                    End If
        '                End If
        '            Else
        '                dr.Cells("tsf_perc").Value = 0
        '            End If
        '        Else
        '            dr.Cells("tsf_perc").Value = 0
        '        End If
        '    Else
        '        dr.Cells("tsf_perc").Value = 0
        '    End If
        '    dr.Cells("ptype").Value = "保耗品"
        '    dr.Update()
        'Next

        '訂單實收金額
        Dim intRealReceiving As Integer = orderRealReceiving
        '需分攤的贈送應銷售金額
        Dim sharedCost As Integer = 0 'Math.Abs(grdTsfCalList.Rows.Where(Function(p) p.Cells("sale_price").Value = 0).Select(Function(p) Convert.ToInt32(p.Cells("apportioned_cost").Value)).ToList().Sum)
        '項目分攤後實金額
        Dim intItemRealReceiving As Integer = 0
        '訂單銷售金額
        Dim intOrderSalePrice As Integer = ordHeader.payable_amount
        '項目分攤百分比
        'Dim dblSharedPerc As Double
        'For Each item In grdTsfCalList.Rows.Where(Function(p) p.Cells("sale_price").Value > 0).ToList
        '    '計算有銷售金額項目的分配比例
        '    dblSharedPerc = Convert.ToInt32(item.Cells("sale_price").Value) / intOrderSalePrice
        '    item.Cells("apportioned_cost").Value = -Math.Abs(Math.Round((sharedCost * dblSharedPerc), 0))
        '    '計算每個項目實際收到的金額(實收金額*分配百分比 - 按比例分攤的贈送應銷售金額)
        '    intItemRealReceiving = intRealReceiving * dblSharedPerc - Math.Round((sharedCost * dblSharedPerc), 0)
        '    item.Cells("real_receiving").Value = intItemRealReceiving
        '    item.Cells("tsf_comm").Value = Math.Round(intItemRealReceiving * item.Cells("tsf_perc").Value / 100, 0)
        '    item.Update()
        'Next

        ''取得已存在資料庫的分攤人員
        'Dim transferLst = lst.Where(Function(p) p.bonus_type = "T").ToList()
        'dsTransfer.Rows.SetCount(transferLst.Count)
        'For i As Integer = 0 To transferLst.Count - 1
        '    Dim dr = grdTransfer.Rows(i)
        '    Dim newObj = transferLst(i)
        '    With dr
        '        .Tag = newObj
        '        .Cells("pkey").Value = newObj.pkey
        '        .Cells("order_num").Value = newObj.order_num
        '        .Cells("emp_id").Value = newObj.emp_id
        '        .Cells("emp_name").Value = newObj.emp_name
        '        .Cells("create_id").Value = newObj.create_id
        '        .Cells("create_name").Value = newObj.create_name
        '        .Cells("create_date").Value = newObj.create_date

        '        '.Cells("transfer_count").Value = newObj.transfer_count
        '        If newObj.amount.HasValue Then
        '            .Cells("amount").Value = newObj.amount
        '        End If
        '        .Update()
        '    End With
        'Next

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

                If Not newObj.perc_general.HasValue Then
                    newObj.perc_general = 0
                End If
                .Cells("perc").Value = newObj.perc_general
                .Update()
            End With
        Next

        '還未核准
        'If Not is_approved Then
        '    '取得訂單處理人員
        '    Dim emp_id As String = ordHeader.create_id
        '    Dim emp_name As String = ordHeader.create_name
        '    If grdSale.Rows.Where(Function(p) (p.Cells("emp_id").Value & "").ToString().ToLower() = emp_id.ToLower()).FirstOrDefault IsNot Nothing Then
        '        Exit Sub
        '    End If

        '    Dim posList = Emp.GetPositionsByEmpID(emp_id)
        '    If posList.Count = 0 Then
        '        Exit Sub
        '    End If

        '    Dim poslst As List(Of String) = (New String() {"醫美師", "諮詢師"}).ToList()

        '    'If Not posList.Where(Function(p) poslst.Contains(p.position)).Any Then
        '    '    Exit Sub
        '    'End If


        '    Dim newObj As New ord010_commission
        '    newObj.pkey = Guid.NewGuid
        '    newObj.order_num = order_no
        '    newObj.emp_id = emp_id
        '    newObj.emp_name = emp_name
        '    newObj.create_id = CurrentUser.instance.LoginInfo.emp_id
        '    newObj.create_name = CurrentUser.instance.LoginInfo.emp_name
        '    newObj.create_date = DateTime.Now
        '    newObj.position_id = posList(0).position_id
        '    newObj.position_name = posList(0).position
        '    newObj.perc_general = 100
        '    Dim dr = grdSale.Rows.Band.AddNew
        '    With dr
        '        .Tag = newObj

        '        .Cells("pkey").Value = Guid.NewGuid
        '        .Cells("order_num").Value = order_no
        '        .Cells("emp_id").Value = emp_id
        '        .Cells("emp_name").Value = emp_name
        '        .Cells("position_id").Value = newObj.position_id
        '        .Cells("position").Value = newObj.position_name
        '        .Cells("create_id").Value = CurrentUser.instance.LoginInfo.emp_id
        '        .Cells("create_name").Value = CurrentUser.instance.LoginInfo.emp_name
        '        .Cells("create_date").Value = DateTime.Now
        '        .Cells("perc").Value = newObj.perc_general
        '        .Update()
        '    End With

        '    CalSaleConfig()

        'End If
    End Sub

    Sub CalSaleConfig()
        'Dim empCount As Integer = grdSale.Rows.Count
        'Dim position_name As String = ""
        'If empCount > 0 Then
        '    '產品類型
        '    Dim ptype As String = ""
        '    '產品代碼
        '    Dim prod_no As String = ""
        '    '每人平圴後的實收金額
        '    Dim indRealReceiving As Integer = Math.Round(orderRealReceiving / empCount, 0)
        '    '每項產品實際收款金額
        '    Dim sharedRealReceiving As Integer = 0
        '    '訂單銷售金額
        '    Dim sale_price As Integer = ordHeader.payable_amount
        '    '單項產品銷售金額
        '    Dim itemSalePrice As Integer
        '    Dim position_id As Integer
        '    For Each dr In grdSale.Rows
        '        If dr.Cells("position_id").Value Is DBNull.Value Then
        '            Continue For
        '        End If

        '        position_id = dr.Cells("position_id").Value

        '        Dim bonusAmount As Integer = 0

        '        For Each item In grdTsfCalList.Rows.Where(Function(p) p.Cells("sale_price").Value > 0)
        '            ptype = item.Cells("ptype").Value
        '            prod_no = item.Cells("prod_no").Value
        '            itemSalePrice = item.Cells("sale_price").Value
        '            '產品實際收款金額 = 個人分得的實收金額 * 產品項目所佔銷售金額百分比
        '            sharedRealReceiving = indRealReceiving * (itemSalePrice / sale_price)
        '            Dim perc As Double
        '            Select Case ptype
        '                Case "療程"
        '                    perc = CommFactory.GetSalePerc(position_id, "H", prod_no, sharedRealReceiving)
        '                Case "保耗品"
        '                    perc = CommFactory.GetSalePerc(position_id, "P", prod_no, sharedRealReceiving)
        '            End Select
        '            bonusAmount += Math.Round(sharedRealReceiving * perc / 100, 0)
        '        Next

        '        dr.Cells("amount").Value = bonusAmount

        '        dr.Update()
        '        CType(dr.Tag, ord010_commission).amount = bonusAmount
        '    Next
        'End If
    End Sub

    Private Sub btnSelectEmp_Click(sender As Object, e As EventArgs) Handles btnSelectEmp.Click

        '''判斷是否為線上小編
        If OrderCustomer IsNot Nothing Then
            If OrderCustomer.FromEditor.HasValue AndAlso OrderCustomer.FromEditor.Value Then
                MessageBox.Show("此客戶來自線上小編" & vbCrLf & vbCrLf & "不得指定轉介人員", "系統警告", MessageBoxButtons.OK)
                Exit Sub
            ElseIf OrderCustomer.IsReferral.HasValue AndAlso OrderCustomer.IsReferral.Value Then
                MessageBox.Show("此客戶來自[客戶介紹]" & vbCrLf & vbCrLf & "轉介人員不得為[內部員工]", "系統警告", MessageBoxButtons.OK)
                Exit Sub
            End If
        End If


        Dim frm As New Selectors.EmployeeSelectWithPosition()
        frm.IncludeDisabledUsers = True

        frm.ExcludeList = New String() {"系統管理員"}.ToList()

        If frm.ShowDialog(Me) = DialogResult.OK Then
            Dim emp = frm.returnRows(0)
            Dim emp_name As String = emp.emp_name & ""
            Dim emp_id As String = emp.emp_id

            If Not CurrentUser.instance.LoginInfo.HasPosition("系統管理員") Then
                Dim duplicateUser As Boolean = False
                Dim notMatched As Boolean = False
                If Not String.IsNullOrEmpty(ReferralIDRelatedTo) AndAlso ReferralIDRelatedTo <> emp_id Then
                    notMatched = True
                ElseIf Not String.IsNullOrEmpty(ReferralRelatedTo) AndAlso Not ReferralRelatedTo.Contains(emp_name) Then
                    notMatched = True
                End If
                If notMatched Then
                    MessageBox.Show("此客戶己經有其他被指定的轉介人員" & vbCrLf & "不允許同一客戶有一個以上的轉介人員", "系統提示", MessageBoxButtons.OK)
                    Exit Sub
                End If
            End If

            txtReferralName.Text = emp.emp_name
            txtReferralName.Tag = emp.emp_id
            txtOtherReferral.Text = String.Empty

            Dim dblRate As Double = 0.1
            lblReferralRate.Text = String.Format("{0:0.#%}", dblRate)
            lblReferralRate.Tag = dblRate
        Else
            txtReferralName.Text = String.Empty
            txtReferralName.Tag = Nothing
            'txtOtherReferral.ReadOnly = False
        End If
    End Sub

    Private Sub txtOtherReferral_TextChanged(sender As Object, e As EventArgs) Handles txtOtherReferral.TextChanged
        'Dim referral_name As String = txtOtherReferral.Text
        'If Not String.IsNullOrEmpty(referral_name) Then
        '    txtReferralName.Name = String.Empty
        '    txtReferralName.Tag = Nothing
        'End If

        'If Not String.IsNullOrEmpty(txtReferralName.Text) OrElse Not String.IsNullOrEmpty(txtOtherReferral.Text) Then
        '    btnClear.Enabled = True
        'Else
        '    btnClear.Enabled = False
        'End If
    End Sub

    Private Sub btnAddSale_Click(sender As Object, e As EventArgs) Handles btnAddSale.Click
        Dim empSelect As New Selectors.EmployeeSelectWithPosition
        empSelect.positionList = (New String() {"醫美師", "諮詢師"}).ToList()
        If empSelect.ShowDialog() = Windows.Forms.DialogResult.OK Then
            Dim emp = empSelect.returnRows(0)

            If grdSale.Rows.Where(Function(p) p.Cells("emp_id").Value = emp.emp_id).FirstOrDefault IsNot Nothing Then
                Factory.ShowBalloonTip(String.Format("員工[{0}] 已經存在!!", emp.emp_name), "員工帳號重覆")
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
            Dim gr = grdSale.Rows.Band.AddNew
            Dim dr As UltraDataRow = gr.ListObject
            dr.Tag = newObj
            With gr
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
            gr.Update()

            Dim cnt = grdSale.Rows.Count
            Dim perc = Math.Round(100 / cnt, 0)
            For i As Integer = 0 To grdSale.Rows.Count - 1
                Dim obj = grdSale.Rows(i)
                If i = grdSale.Rows.Count - 1 Then
                    CType(obj.Tag, ord010_commission).perc_general = 100 - (perc * i)
                    obj.Cells("perc").Value = 100 - (perc * i)
                Else
                    CType(obj.Tag, ord010_commission).perc_general = perc
                    obj.Cells("perc").Value = perc
                End If
                obj.Update()
            Next
            CalSaleConfig()
        End If
    End Sub

    Sub ExitEditMode()
        grdSale.PerformAction(UltraGridAction.ExitEditMode)
        grdCash.PerformAction(Infragistics.Win.UltraWinGrid.UltraGridAction.ExitEditMode)
    End Sub

    Public Event OnUpdateDataCompleted(rs As ReturnStatus)
    Public Property OrderNum As String


    ''' <summary>
    ''' 重設第一單
    ''' </summary>
    Sub ResetFirstOrder()
        OrderNum = ordHeader.order_num
        Dim ori_frequenter_date = OrderCustomer.frequenter_date
        Dim frequenter_date = ordHeader.create_date.AddDays(10)
        Dim msg As New StringBuilder()
        msg.Append(String.Format("訂單號碼 [{0}]", OrderNum))
        msg.Append(String.Format(vbCrLf & "訂單日期: {0}", OrderCustomer.create_date.ToString("yyyy年MM月dd日")))

        If ori_frequenter_date.HasValue Then
            msg.Append(vbCrLf & String.Format(vbCrLf & "目前[舊客生效日]為{0}", ori_frequenter_date.Value.ToString("yyyy年MM月dd日")))
        Else
            msg.Append(vbCrLf)
        End If

        msg.Append(vbCrLf & String.Format("客戶的舊客生效日將變更為" & vbCrLf & "{0}", frequenter_date.ToString("yyyy年MM月dd日")))

        msg.Append(vbCrLf & vbCrLf & "確定重設第一單?")

        If MessageBox.Show(msg.ToString(), "系統警告", MessageBoxButtons.YesNo) = DialogResult.No Then
            Exit Sub
        End If

        If Not bwResetFirstOrder.IsBusy Then
            pb.ShowLoadingBar("重設第一單...")
            bwResetFirstOrder.RunWorkerAsync()
        End If
    End Sub

    Sub UpdateData()
        ExitEditMode()
        Dim rs As New ReturnStatus
        If grdSale.Rows.Count > 0 Then
            Dim perc = grdSale.Rows.Select(Function(p) CType(p.Tag, ord010_commission).perc_general).ToList().Sum
            If perc <> 100 Then
                rs.IsSuccess = False
                rs.message = "訂單分享百分比總和必需等於 100"
                RaiseEvent OnUpdateDataCompleted(rs)
                Exit Sub
            End If
        End If


        ordHeader.is_approved = cbxApproved.Value

        Dim svrTime = Factory.ServerDateTime
        If ordHeader.is_approved Then
            ordHeader.auditor = CurrentUser.instance.LoginInfo.emp_name
            ordHeader.audit_date = svrTime
        Else
            ordHeader.auditor = Nothing
            ordHeader.audit_date = Nothing
        End If
        ordHeader.update_date = svrTime
        ordHeader.update_id = CurrentUser.instance.LoginInfo.emp_id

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

        For Each item In grdSale.Rows
            comm = New ord010_commission
            Dim ord_comm As ord010_commission = item.Tag
            commList.Add(comm)
            comm.pkey = ord_comm.pkey ' item.Cells("pkey").Value
            comm.order_num = ord_comm.order_num ' item.Cells("order_num").Value
            comm.emp_id = ord_comm.emp_id ' item.Cells("emp_id").Value
            comm.amount = ord_comm.amount ' item.Cells("amount").Value

            comm.create_id = ord_comm.create_id ' item.Cells("create_id").Value
            comm.create_date = ord_comm.create_date ' item.Cells("create_date").Value
            comm.position_id = ord_comm.position_id ' item.Cells("position_id").Value
            comm.bonus_type = "S"
            comm.perc_general = ord_comm.perc_general ' item.Cells("perc").Value
        Next

        Dim NewReferral As ord010_referral = Nothing
        If Not String.IsNullOrEmpty(txtReferralName.Text) OrElse Not String.IsNullOrEmpty(txtOtherReferral.Text) Then
            NewReferral = New ord010_referral
            NewReferral.order_num = ordHeader.order_num
            NewReferral.create_user = CurrentUser.instance.LoginInfo.emp_name
            NewReferral.create_date = DateTime.Now
            If Not String.IsNullOrEmpty(txtReferralName.Text) Then
                NewReferral.referral_id = txtReferralName.Tag
                NewReferral.referral_name = txtReferralName.Text
            Else
                NewReferral.referral_name = txtOtherReferral.Text
            End If
            NewReferral.referral_rate = lblReferralRate.Tag
            OrdReferral = NewReferral
        Else
            OrdReferral = Nothing
        End If

        If Not bwUpdateData.IsBusy Then
            pb.ShowLoadingBar("更新貟料中")
            bwUpdateData.RunWorkerAsync(New Object() {commList, NewReferral})
        End If


    End Sub

    Private Sub UltraCalcManager1_ValueDirtied(sender As Object, e As Infragistics.Win.UltraWinCalcManager.ValueDirtiedEventArgs) Handles UltraCalcManager1.ValueDirtied

    End Sub

    Private Sub grdSale_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdSale.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "perc"
                Dim perc As Integer? = e.Cell.Value
                If Not perc.HasValue Then
                    perc = 0
                End If
                CType(e.Cell.Row.Tag, ord010_commission).perc_general = perc.Value
        End Select

        CalSaleConfig()
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtReferralName.Text = String.Empty
        txtReferralName.Tag = Nothing
        txtOtherReferral.Text = String.Empty
        txtOtherReferral.Tag = Nothing
        lblReferralRate.Text = String.Empty
        lblReferralRate.Tag = Nothing
        If OrdReferral IsNot Nothing Then
            OrdReferral.referral_id = Nothing
            OrdReferral.referral_name = Nothing
            OrdReferral.referral_rate = Nothing
        End If
    End Sub

    Private Sub txtReferralName_TextChanged(sender As Object, e As EventArgs) Handles txtReferralName.TextChanged
        If Not String.IsNullOrEmpty(txtReferralName.Text) OrElse Not String.IsNullOrEmpty(txtOtherReferral.Text) Then
            btnClear.Enabled = True
        Else
            btnClear.Enabled = False
        End If
    End Sub

    Private Sub btnAddCash_Click(sender As Object, e As EventArgs) Handles btnAddCash.Click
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
            'newObj.amount = Convert.ToDouble(lblCashBonusCalc.Tag)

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
                'Dim intAvailableCash As Integer = lblCashBonusCalc.Tag
                Dim avgPerc As Double = Math.Round(txtCashBonusPerc.Text / emp_count, 2)
                For Each item In grdCash.Rows
                    'item.Cells("amount").Value = Math.Round(intAvailableCash / emp_count)
                    item.Cells("perc_general").Value = avgPerc
                    Dim obj = CType(item.Tag, ord010_commission)
                    'obj.amount = Math.Round(intAvailableCash / emp_count)
                    obj.perc_general = avgPerc
                    item.Update()
                Next
            End If

        End If
    End Sub

    Private Sub grdCash_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdCash.AfterCellUpdate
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

    Private Sub grdCash_AfterRowsDeleted(sender As Object, e As EventArgs) Handles grdCash.AfterRowsDeleted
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
            'Dim intAvailableCash As Integer = lblCashBonusCalc.Tag
            Dim avgPerc As Double = Math.Round(txtCashBonusPerc.Text / emp_count, 2)
            For Each item In grdCash.Rows
                'item.Cells("amount").Value = Math.Round(intAvailableCash / emp_count)
                item.Cells("perc_general").Value = avgPerc
                Dim obj = CType(item.Tag, ord010_commission)
                'obj.amount = Math.Round(intAvailableCash / emp_count)
                obj.perc_general = avgPerc
                item.Update()
            Next
        End If
    End Sub

    Private Sub grdCash_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles grdCash.BeforeRowsDeleted
        e.DisplayPromptMsg = False
        If MessageBox.Show(String.Format("確定移除員工 [{0}]?", e.Rows(0).Cells("emp_name").Value), "移除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
            e.Cancel = True
        End If
    End Sub

    Private Sub grdCash_Paint(sender As Object, e As PaintEventArgs) Handles grdCash.Paint
        If grdCash.ActiveRow IsNot Nothing Then
            btnRemove.Enabled = True
        Else
            btnRemove.Enabled = False
        End If
    End Sub

    Private Sub btnRemove_Click(sender As Object, e As EventArgs) Handles btnRemove.Click
        If grdCash.ActiveRow IsNot Nothing Then
            grdCash.ActiveRow.Delete(False)
        End If
    End Sub

    Private Sub grdSale_AfterRowsDeleted(sender As Object, e As EventArgs) Handles grdSale.AfterRowsDeleted
        CalSaleConfig()
    End Sub

    Private Sub grdSale_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles grdSale.BeforeRowsDeleted
        e.DisplayPromptMsg = False
        If MessageBox.Show(String.Format("確定移除員工 [{0}]?", e.Rows(0).Cells("emp_name").Value), "移除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
            e.Cancel = True
        End If
    End Sub

    Private Sub grdSale_Paint(sender As Object, e As PaintEventArgs) Handles grdSale.Paint
        If grdSale.ActiveRow IsNot Nothing Then
            btnSaleRemove.Enabled = True
        Else
            btnSaleRemove.Enabled = False
        End If
    End Sub

    Private Sub btnSaleRemove_Click(sender As Object, e As EventArgs) Handles btnSaleRemove.Click
        If grdSale.ActiveRow IsNot Nothing Then
            grdSale.ActiveRow.Delete(False)
        End If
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

    Sub LoadCommConfig()
        Dim cashConfig = commConfigs.Where(Function(p) p.comm_type = "C").FirstOrDefault
        If cashConfig IsNot Nothing Then
            txtCashBonusPerc.Text = cashConfig.perc1
        End If
        'Dim operateConfigs = commConfigs.Where(Function(p) p.comm_type = "O").ToList
    End Sub

    ''' <summary>
    ''' 驗證訂單分享員工是否為小編, 如果是的話, 必須在訂單客戶有指定小編
    ''' </summary>
    ''' <returns></returns>
    Function ValidateGrdSaleExistingEditor() As ReturnStatus
        Dim retVal As New ReturnStatus
        Dim onlineEditorList = OrderFactory.GetOnlineEditors()
        Dim custID As String = OrderHeader.cust_id
        Try
            For Each gr In grdSale.Rows
                Dim item As ord010_commission = gr.Tag
                Dim shareEmpID As String = item.emp_id
                Dim shareEmpName As String = item.emp_name
                Dim shareEditor = onlineEditorList.FirstOrDefault(Function(p) p.EmpId = shareEmpID)
                Dim isShareEditor As Boolean = False
                Dim shareEditorName As String = ""
                Dim shareEditorID As String = ""
                If shareEditor IsNot Nothing Then
                    isShareEditor = True
                    shareEditorName = shareEditor.EditorName
                    shareEditorID = shareEditor.EmpId
                End If

                If isShareEditor Then
                    '判斷是否在客戶基本是否有勾選From Editor
                    Dim cust = CustFactory.instance.GetCustomerByCustID(custID)
                    If cust IsNot Nothing Then
                        Dim custFromEditor As Boolean = False
                        Dim custEditorName As String = ""
                        Dim custEditorID As String = ""
                        If cust.FromEditor.HasValue Then
                            custFromEditor = cust.FromEditor
                            custEditorName = cust.FromEditorName
                        End If
                        If Not custFromEditor Then
                            '未設定FromEditor
                            Throw New Exception(String.Format("訂單分享設定的員工[{0}]是小編", shareEmpName) &
                                                vbCrLf & "但此訂單的客戶未指定小編")
                        Else
                            If custEditorName <> shareEditorName Then
                                Throw New Exception(String.Format("訂單分享設定的員工[{0}]為小編{1}" & vbCrLf & "但與訂單客戶指定的小編[{2}]不符", shareEmpName, shareEditorName, custEditorName))
                            End If
                        End If

                    End If
                End If
            Next
            retVal.IsSuccess = True
        Catch ex As Exception
            retVal.IsSuccess = False
            retVal.message = ex.Message
        End Try
        Return retVal
    End Function

    Private Sub bwUpdateData_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwUpdateData.DoWork
        LogFactory.LogOrderAuditShadowTable(ordHeader.order_num)
        Dim rs As New ReturnStatus
        Dim arr() As Object = e.Argument
        Dim commList As List(Of ord010_commission) = arr(0)
        Dim NewReferral As ord010_referral = arr(1)
        Dim orderNum As String = ordHeader.order_num
        Dim isApproved As Boolean = ordHeader.is_approved

        Try
            rs = ValidateGrdSaleExistingEditor()
            If Not rs.IsSuccess Then
                Throw New Exception(rs.message)
            End If

            rs = OrderFactory.UpdateOrder(ordHeader)
            If rs.IsSuccess Then
                '變更付款審核狀態
                If ordHeader.is_approved Then
                    rs = OrderFactory.ChangePaymentReviewStatus(ordHeader.order_num, True)
                End If

                If rs.IsSuccess Then
                    'If ordHeader.is_approved Then
                    '    rs = OrderFactory.ChangePaymentReviewStatus(ordHeader.order_num, ordHeader.is_approved)
                    'End If

                    rs = OrderFactory.UpdateOrderCommission(ordHeader.order_num, commList)
                    If rs.IsSuccess Then
                        OrderFactory.UpdateOrd010_Referral(ordHeader.order_num, NewReferral)
                    End If
                End If
            End If
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        e.Result = rs
    End Sub

    Private Sub bwUpdateData_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwUpdateData.RunWorkerCompleted
        If InvokeRequired Then
            BeginInvoke(Sub()
                            pb.Hide()
                            RaiseEvent OnUpdateDataCompleted(e.Result)
                        End Sub)
        Else
            pb.Hide()
            RaiseEvent OnUpdateDataCompleted(e.Result)
        End If
    End Sub

    Private Sub txtOtherReferral_LostFocus(sender As Object, e As EventArgs) Handles txtOtherReferral.LostFocus
        Dim referral_name As String = txtOtherReferral.Text
        If Not String.IsNullOrEmpty(referral_name) Then
            If Not String.IsNullOrEmpty(ReferralRelatedTo) _
                AndAlso Not ReferralRelatedTo.Contains(referral_name) Then
                Dim msg As String = "此客戶己經有其他被指定的轉介人員" & vbCrLf & "不允許同一客戶有一個以上的轉介人員"
                Factory.ShowBalloonTip(msg)
                txtOtherReferral.Focus()
                txtOtherReferral.SelectAll()
            End If
        End If
    End Sub

    Private Sub btnRemoveOtherReferral_Click(sender As Object, e As EventArgs)
        txtOtherReferral.Text = String.Empty
        txtOtherReferral.Tag = Nothing

    End Sub

    Private Sub btnAddOtherReferral_Click(sender As Object, e As EventArgs) Handles btnAddOtherReferral.Click
        '''判斷是否為線上小編
        If OrderCustomer IsNot Nothing Then
            If OrderCustomer.FromEditor.HasValue AndAlso OrderCustomer.FromEditor.Value Then
                MessageBox.Show("此客戶來自線上小編" & vbCrLf & vbCrLf & "不得指定轉介人員", "系統警告", MessageBoxButtons.OK)
                Exit Sub
            End If
        End If

        Dim frm As New Selectors.frmNonemployeeReferralRate
        If frm.ShowDialog(Me) = DialogResult.OK Then
            If frm.ReturnItem IsNot Nothing Then
                Dim rr = frm.ReturnItem
                Dim referralUserName = rr.ReferralUserName
                Dim referralRate = rr.ReferralRate
                Dim keywordReferralName As String = (referralUserName & "").Trim()
                If keywordReferralName.Contains("(") AndAlso keywordReferralName.Contains(")") Then
                    Dim keywordIndex As Integer = keywordReferralName.IndexOf("(")
                    Dim keywordLastIndex As Integer = keywordReferralName.IndexOf(")")
                    Dim keyword As String = keywordReferralName.Substring(keywordIndex, keywordLastIndex - keywordIndex + 1)
                    keywordReferralName = keywordReferralName.Replace(keyword, "").Trim()
                End If
                If Not String.IsNullOrEmpty(ReferralRelatedTo) _
                AndAlso Not ReferralRelatedTo.Contains(keywordReferralName) Then
                    MessageBox.Show("此客戶己經有其他被指定的轉介人員" & vbCrLf & "不允許同一客戶有一個以上的轉介人員", "系統提示", MessageBoxButtons.OK)
                    Exit Sub
                End If

                txtOtherReferral.Text = referralUserName
                lblReferralRate.Text = String.Format("{0:0.#%}", referralRate)
                lblReferralRate.Tag = referralRate

                txtReferralName.Text = String.Empty
                txtReferralName.Tag = Nothing
            End If
        End If
    End Sub

    Private Sub bwResetFirstOrder_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwResetFirstOrder.DoWork
        Dim rs As ReturnStatus = OrderFactory.ResetFirstOrder(OrderNum)
        e.Result = rs
    End Sub

    Private Sub bwResetFirstOrder_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwResetFirstOrder.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            Factory.ShowBalloonTip("[重設第一單]完成")
                        Else
                            MessageBox.Show(rs.message, "[重設第一單]失敗", MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub
End Class
