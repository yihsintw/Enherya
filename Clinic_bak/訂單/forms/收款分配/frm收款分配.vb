Imports Infragistics.Win.UltraWinCalcManager

Public Class frm收款分配
    Private _IsDataDirty As Boolean = False
    Public Property IsDataDirty() As Boolean
        Get
            Return _IsDataDirty
        End Get
        Set(ByVal value As Boolean)
            _IsDataDirty = value
        End Set
    End Property

    Private _SharedPaymentHistory As List(Of ord_SharedPayment)
    Public Property SharedPaymentHistory() As List(Of ord_SharedPayment)
        Get
            Return _SharedPaymentHistory
        End Get
        Set(ByVal value As List(Of ord_SharedPayment))
            _SharedPaymentHistory = value
        End Set
    End Property

    Private _OrderNum As String
    Public Property OrderNum() As String
        Get
            Return _OrderNum
        End Get
        Set(ByVal value As String)
            _OrderNum = value
        End Set
    End Property

    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "關閉"
                Me.Close()
            Case "儲存並關閉"
                If ValidateBeforeUpdate() Then
                    NeedOpenNextOrder = False
                    pb.ShowLoadingBar("更新資料中 ...")
                    bwUpdate.RunWorkerAsync()
                End If
            Case "儲存並開啟另一筆訂單"
                If ValidateBeforeUpdate() Then
                    NeedOpenNextOrder = True
                    pb.ShowLoadingBar("更新資料中 ...")
                    bwUpdate.RunWorkerAsync()
                End If
        End Select
    End Sub

    Private _NeedOpenNextOrder As Boolean = False
    Public Property NeedOpenNextOrder() As Boolean
        Get
            Return _NeedOpenNextOrder
        End Get
        Set(ByVal value As Boolean)
            _NeedOpenNextOrder = value
        End Set
    End Property
    Function ValidateBeforeUpdate() As Boolean
        Dim retVal As Boolean = True
        grdItems.PerformAction(UltraGridAction.ExitEditMode)
        grdProdList.PerformAction(UltraGridAction.ExitEditMode)
        For Each item In SharedPayments
            Dim pkey = item.pkey
            Dim availablepayment = item.payment
            Dim totalSharedpayment = SharedPaymentLogs.Where(Function(p) p.pkey_shared_payment = pkey).Select(Function(p) p.sharing_payment).ToList.Sum()
            If availablepayment <> totalSharedpayment Then
                Dim balance As Integer = availablepayment - totalSharedpayment
                If balance <> 0 Then
                    If balance > 0 Then
                        MessageBox.Show(String.Format("尚有剩餘可分配金額 [{0}]", balance), "系統提示", MessageBoxButtons.OK)
                    Else
                        Dim payment = availablepayment
                        Dim sharedPayment As Integer = totalSharedpayment
                        MessageBox.Show(String.Format("各項目分配的金額加總 [{0}]" & vbCrLf & "已超過可分配的收款金額 [{1}]", sharedPayment, payment), "系統提示", MessageBoxButtons.OK)
                    End If
                End If
                retVal = False
                Return retVal
            End If
        Next

        For Each item In SharedPayments
            Dim pkey_sharedpayment As Guid = item.pkey
            Dim lst = SharedPaymentLogs.Where(Function(p) p.pkey_shared_payment = pkey_sharedpayment).ToList
            Dim SharedHeal = lst.Where(Function(p) p.item_type = "H").Select(Function(p) p.sharing_payment).ToList.Sum
            Dim SharedBody = lst.Where(Function(p) p.item_type = "P").Select(Function(p) p.sharing_payment).ToList.Sum
            item.heal_shared_payment = SharedHeal
            item.prod_shared_payment = SharedBody
        Next
        For Each item In orderItems
            Dim item_pkey As Guid = item.pkey
            Dim TotalSharedPayment = SharedPaymentLogs.Where(Function(p) p.item_key = item_pkey).Select(Function(p) p.sharing_payment).ToList.Sum()
            item.total_shared_payment = item.shared_payment + TotalSharedPayment
        Next

        For Each item In prodItems
            Dim item_pkey As Guid = item.pkey
            Dim TotalSharedPayment = SharedPaymentLogs.Where(Function(p) p.item_key = item_pkey).Select(Function(p) p.sharing_payment).ToList.Sum()
            item.total_shared_payment = item.shared_payment + TotalSharedPayment
        Next

        If orderItems.Where(Function(p) p.total_shared_payment > p.sale_price).Any Then
            MessageBox.Show("療程項目有收款分配金額超過銷售金額", "系統警告", MessageBoxButtons.OK)
            retVal = False
            Return retVal
        ElseIf orderItems.Where(Function(p) p.total_shared_payment < 0).Any then
            MessageBox.Show("收款分配總額有小於零的療程項目", "系統警告", MessageBoxButtons.OK)
            retVal = False
            Return retVal
        End If

        If prodItems.Where(Function(p) p.total_shared_payment > p.sale_price).Any Then
            MessageBox.Show("保養品項目有收款分配金額超過銷售金額", "系統警告", MessageBoxButtons.OK)
            retVal = False
            Return retVal
        ElseIf prodItems.Where(Function(p) p.total_shared_payment < 0).Any Then
            MessageBox.Show("收款分配總額有小於零的保養品項目", "系統警告", MessageBoxButtons.OK)
            retVal = False
            Return retVal
        End If

        For Each item In orderItems
            item.shared_payment = item.total_shared_payment
        Next
        For Each item In prodItems
            item.shared_payment = item.total_shared_payment
        Next

        Return retVal
    End Function
    Private Sub frm收款分配_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        bwLoadOrder = Nothing
        bwDeleteHistory = Nothing
        bwLoadOrderHeader = Nothing
        bwUpdate = Nothing
        pb.Hide()

        If IsDataDirty Then
            If MessageBox.Show(String.Format("你的資料尚未儲存" & vbCrLf & "你確定要捨棄資料且離開 [{0}] 嗎?", Me.Text), "系統警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
                e.Cancel = True
                Exit Sub
            End If
        End If

        orderHeader = Nothing
        orderItems = Nothing
        prodItems = Nothing
        orderPayments = Nothing
    End Sub

    Public Property IsReadOnly As Boolean = False
    Private Sub frm收款分配_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadOrderInfo()
    End Sub

    Public Sub New(orderNum As String)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        Me.OrderNum = orderNum
    End Sub

    Private Sub LoadGrdItems()

        LoadHealItems()
        LoadBodyItems()

        grdPayments.DisplayLayout.Override.AllowDelete = Infragistics.Win.DefaultableBoolean.False
        grdItems.DisplayLayout.Override.AllowDelete = Infragistics.Win.DefaultableBoolean.False
        grdProdList.DisplayLayout.Override.AllowDelete = Infragistics.Win.DefaultableBoolean.False
    End Sub

    Sub LoadPayments()
        dsPayment.Rows.SetCount(orderPayments.Count)
        If grdPayments.Rows.Count > 0 Then
            For i As Integer = 0 To orderPayments.Count - 1
                Dim gr = grdPayments.Rows(i)
                Dim dr As UltraDataRow = gr.ListObject
                gr.Tag = orderPayments(i)
                dr.Tag = orderPayments(i)

                gr.Cells("pkey").Value = orderPayments(i).pkey
                gr.Cells("order_num").Value = orderPayments(i).order_num
                gr.Cells("payment_type").Value = orderPayments(i).payment_type
                gr.Cells("amount").Value = orderPayments(i).amount
                gr.Cells("create_id").Value = orderPayments(i).create_id
                gr.Cells("create_date").Value = orderPayments(i).create_date.Value.ToString("yyyy年MM月dd日")
                gr.Cells("payment_descr").Value = orderPayments(i).payment_descr
                gr.Cells("create_name").Value = orderPayments(i).create_name
                gr.Cells("invoice_type").Value = orderPayments(i).invoice_type
                gr.Cells("invoice_no").Value = orderPayments(i).invoice_no
                gr.Cells("route_num").Value = orderPayments(i).route_num
                gr.Cells("bank_name").Value = orderPayments(i).bank_name
                gr.Cells("refund_type").Value = orderPayments(i).refund_type_name
                gr.Cells("is_shared").Value = orderPayments(i).IsSharedPayment
                gr.Update()
            Next
        End If
    End Sub

    Private Sub LoadHealItems()
        dsHealItems.Rows.Clear()
        Dim lst = orderItems.Where(Function(p) Not p.parent_pkey.HasValue AndAlso Not p.ckey.HasValue AndAlso p.RecordState <> BaseBeauty.enuRecordState.Deleted).ToList()


        dsHealItems.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim dc = lst(i)
            Dim item_pkey As Guid = dc.pkey

            Dim evList_H = orderItems.Where(Function(p) p.parent_pkey.HasValue AndAlso p.parent_pkey = item_pkey).ToList()
            Dim evList_P = prodItems.Where(Function(p) p.parent_pkey.HasValue AndAlso p.parent_pkey = item_pkey).ToList()
            Dim total_ev As Integer = evList_H.Count + evList_P.Count

            Dim gr As UltraGridRow = grdItems.Rows(i) '.Band.AddNew
            gr.Tag = lst(i)
            Dim dr As UltraDataRow = gr.ListObject
            dr.Tag = lst(i)


            Dim sale_type As String
            Dim parent_pkey As Guid?
            Dim parent_shared_payment As Integer = 0
            Dim parent_total_shared_payment As Integer = 0
            With lst(i)
                sale_type = .sale_type
                parent_pkey = .parent_pkey
                dr.SetCellValue("pkey", .pkey)
                dr.SetCellValue("ord_pkey", .ord_pkey)
                dr.SetCellValue("heal_detail_no", .heal_detail_no)
                dr.SetCellValue("master_name", .master_name)
                dr.SetCellValue("item_name", .item_name)
                dr.SetCellValue("detail_name", .detail_full_name) ' .detail_name)
                dr.SetCellValue("sale_method", .sale_method)
                dr.SetCellValue("sale_count", .sale_count)

                If sale_type = "B" AndAlso Not parent_pkey.HasValue Then
                    gr.Cells("sale_price").Value = .event_sale_price
                Else
                    dr.SetCellValue("sale_price", .sale_price)
                End If

                dr.SetCellValue("method_code", .method_code)
                dr.SetCellValue("discount", .discount)
                If .qty.HasValue Then
                    dr.SetCellValue("qty", .qty)
                End If
                dr.SetCellValue("sale_type", .sale_type_name)
                If .base_price.HasValue Then
                    dr.SetCellValue("base_price", .base_price)
                End If
                If Not .shared_payment.HasValue Then
                    .shared_payment = 0
                End If

                dr.SetCellValue("shared_payment", .shared_payment)
                parent_shared_payment = .shared_payment

                If .defined_price.HasValue Then
                    dr.SetCellValue("defined_price", .defined_price)
                End If
                If grdAvailablePayment.Selected.Rows.Count > 0 Then
                    Dim pkey_sharedpayment = CType(grdAvailablePayment.Selected.Rows(0).Tag, ord_SharedPayment).pkey
                    Dim obj = SharedPaymentLogs.Where(Function(p) p.item_key = .pkey AndAlso p.pkey_shared_payment = pkey_sharedpayment).FirstOrDefault
                    If obj IsNot Nothing Then
                        gr.Cells("sharing_payment").Tag = obj
                        dr.SetCellValue("sharing_payment", obj.sharing_payment)
                        .sharing_payment = obj.sharing_payment
                    End If
                    gr.Cells("sharing_payment").Activation = Activation.AllowEdit
                    gr.Cells("sharing_payment").Appearance.BackColor = Drawing.Color.FromArgb(255, 204, 255, 204)
                Else
                    gr.Cells("sharing_payment").Appearance.BackColor = Color.Transparent
                    gr.Cells("sharing_payment").Activation = Activation.NoEdit
                End If

                .total_shared_payment = .shared_payment + .sharing_payment
                dr.SetCellValue("total_shared_payment", .total_shared_payment)
                parent_total_shared_payment = .total_shared_payment '

                If .sharing_payment = .sale_price Then
                    gr.Cells("sharing_payment").Appearance.BackColor = Color.Transparent
                    gr.Cells("sharing_payment").Activation = Activation.NoEdit
                End If
            End With
            gr.Update()

            If sale_type = "B" AndAlso Not parent_pkey.HasValue Then
                dr.GetChildRows("event").Clear()
                dr.GetChildRows("event").SetCount(total_ev)
                Dim sum_total_shared_payment As Integer = 0
                Dim sum_shared_payment As Integer = 0
                For j As Integer = 0 To evList_H.Count - 1
                    Dim dc_e = evList_H(j)
                    Dim gr_e = gr.ChildBands("event").Rows(j)
                    Dim dr_e As UltraDataRow = gr_e.ListObject
                    gr_e.Tag = dc_e
                    dr_e.Tag = dc_e

                    dr_e.SetCellValue("sale_type", dc_e.sale_type_name)
                    dr_e.SetCellValue("item_no", dc_e.heal_detail_no)
                    dr_e.SetCellValue("item_name", dc_e.detail_full_name)
                    dr_e.SetCellValue("sale_price", dc_e.sale_price)
                    dr_e.SetCellValue("qty", dc_e.qty)
                    dr_e.SetCellValue("shared_payment", dc_e.shared_payment)
                    dc_e.total_shared_payment = dc_e.shared_payment + dc_e.sharing_payment
                    dr_e.SetCellValue("total_shared_payment", dc_e.total_shared_payment)

                    sum_total_shared_payment += dc_e.total_shared_payment
                    sum_shared_payment += dc_e.shared_payment

                    If grdAvailablePayment.Selected.Rows.Count > 0 Then
                        Dim pkey_sharedpayment = CType(grdAvailablePayment.Selected.Rows(0).Tag, ord_SharedPayment).pkey
                        Dim obj = SharedPaymentLogs.Where(Function(p) p.item_key = dc_e.pkey AndAlso p.pkey_shared_payment = pkey_sharedpayment).FirstOrDefault
                        If obj IsNot Nothing Then
                            gr_e.Cells("sharing_payment").Tag = obj
                            dr_e.SetCellValue("sharing_payment", obj.sharing_payment)
                            dc_e.sharing_payment = obj.sharing_payment
                        End If
                        gr_e.Cells("sharing_payment").Activation = Activation.AllowEdit
                        gr_e.Cells("sharing_payment").Appearance.BackColor = Drawing.Color.FromArgb(255, 204, 255, 204)
                    Else
                        gr_e.Cells("sharing_payment").Appearance.BackColor = Color.Transparent
                        gr_e.Cells("sharing_payment").Activation = Activation.NoEdit
                    End If

                    dc_e.total_shared_payment = dc_e.shared_payment + dc_e.sharing_payment
                    dr_e.SetCellValue("total_shared_payment", dc_e.total_shared_payment)

                    If dc_e.sharing_payment = dc_e.sale_price Then
                        gr_e.Cells("sharing_payment").Appearance.BackColor = Color.Transparent
                        gr_e.Cells("sharing_payment").Activation = Activation.NoEdit
                    End If
                    gr_e.Update()
                Next

                For j As Integer = 0 To evList_P.Count - 1
                    Dim dc_e = evList_P(j)
                    Dim curr_index = j + evList_H.Count

                    Dim gr_e = gr.ChildBands("event").Rows(curr_index)
                    Dim dr_e As UltraDataRow = gr_e.ListObject

                    gr_e.Tag = dc_e
                    dr_e.Tag = dc_e

                    dr_e.SetCellValue("sale_type", dc_e.sale_type_name)
                    dr_e.SetCellValue("item_no", dc_e.prod_no)
                    dr_e.SetCellValue("item_name", dc_e.prod_name)
                    dr_e.SetCellValue("sale_price", dc_e.sale_price)
                    dr_e.SetCellValue("qty", dc_e.qty)
                    dr_e.SetCellValue("shared_payment", dc_e.shared_payment)
                    dc_e.total_shared_payment = dc_e.shared_payment + dc_e.sharing_payment
                    dr_e.SetCellValue("total_shared_payment", dc_e.total_shared_payment)

                    sum_total_shared_payment += dc_e.total_shared_payment
                    sum_shared_payment += dc_e.shared_payment

                    If grdAvailablePayment.Selected.Rows.Count > 0 Then
                        Dim pkey_sharedpayment = CType(grdAvailablePayment.Selected.Rows(0).Tag, ord_SharedPayment).pkey
                        Dim obj = SharedPaymentLogs.Where(Function(p) p.item_key = dc_e.pkey AndAlso p.pkey_shared_payment = pkey_sharedpayment).FirstOrDefault
                        If obj IsNot Nothing Then
                            gr_e.Cells("sharing_payment").Tag = obj
                            dr_e.SetCellValue("sharing_payment", obj.sharing_payment)
                            dc_e.sharing_payment = obj.sharing_payment
                        End If
                        gr_e.Cells("sharing_payment").Activation = Activation.AllowEdit
                        gr_e.Cells("sharing_payment").Appearance.BackColor = Drawing.Color.FromArgb(255, 204, 255, 204)
                    Else
                        gr_e.Cells("sharing_payment").Appearance.BackColor = Color.Transparent
                        gr_e.Cells("sharing_payment").Activation = Activation.NoEdit
                    End If

                    dc_e.total_shared_payment = dc_e.shared_payment + dc_e.sharing_payment
                    dr_e.SetCellValue("total_shared_payment", dc_e.total_shared_payment)

                    If dc_e.sharing_payment = dc_e.sale_price Then
                        gr_e.Cells("sharing_payment").Appearance.BackColor = Color.Transparent
                        gr_e.Cells("sharing_payment").Activation = Activation.NoEdit
                    End If
                    gr_e.Update()
                Next
                dr.SetCellValue("total_shared_payment", parent_total_shared_payment + sum_total_shared_payment)
                dr.SetCellValue("shared_payment", parent_shared_payment + sum_shared_payment)
                dr.SetCellValue("sharing_payment", Nothing)

                gr.Cells("sharing_payment").Appearance.BackColor = Color.Transparent
                gr.Cells("sharing_payment").Activation = Activation.NoEdit

                gr.Update()
                gr.Expanded = True
            End If

        Next
    End Sub

    Private Sub LoadBodyItems()
        Dim lst = prodItems.Where(Function(p) p.RecordState <> BaseBeauty.enuRecordState.Deleted AndAlso Not p.parent_pkey.HasValue).ToList()
        dsBodyItems.Rows.Clear()
        dsBodyItems.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim gr As UltraGridRow = grdProdList.Rows(i) '.Band.AddNew()  'grdItems.Rows(i) '.Band.AddNew
            gr.Tag = lst(i)
            Dim dr As UltraDataRow = gr.ListObject
            dr.Tag = lst(i)

            With lst(i)
                dr.SetCellValue("pkey", .pkey)
                dr.SetCellValue("orderP_num", .orderP_num)
                dr.SetCellValue("prod_no", .prod_no)
                dr.SetCellValue("prod_name", .prod_name)
                dr.SetCellValue("prod_spec", .prod_spec)
                dr.SetCellValue("prod_unit", .prod_unit)

                dr.SetCellValue("qty", .qty)
                dr.SetCellValue("unit_price", .unit_price)
                If Not .defined_price.HasValue Then
                    .defined_price = 0
                End If
                dr.SetCellValue("defined_price", .defined_price)
                If String.IsNullOrEmpty(.sale_type_name) Then
                    Dim qrySaleType = LookupFactory.GetSaleTypes(.sale_type).FirstOrDefault
                    If qrySaleType IsNot Nothing Then
                        .sale_type_name = qrySaleType.type_name
                    End If
                End If
                dr.SetCellValue("sale_type", .sale_type_name)
                dr.SetCellValue("sale_price", .sale_price)
                If Not .base_price.HasValue Then
                    .base_price = 0
                End If
                dr.SetCellValue("base_price", .base_price * .qty)

                If Not .shared_payment.HasValue Then
                    .shared_payment = 0
                End If
                dr.SetCellValue("shared_payment", .shared_payment)

                dr.SetCellValue("qty_acceptable", .qty_acceptable)
                dr.SetCellValue("qty_claimed", .qty_claimed)
                dr.SetCellValue("qty_balance", .qty_balance)
                dr.SetCellValue("qty_stock", .qty_stock)

                If grdAvailablePayment.Selected.Rows.Count > 0 Then
                    Dim pkey_sharedpayment = CType(grdAvailablePayment.Selected.Rows(0).Tag, ord_SharedPayment).pkey
                    Dim obj = SharedPaymentLogs.Where(Function(p) p.item_key = .pkey AndAlso p.pkey_shared_payment = pkey_sharedpayment).FirstOrDefault
                    If obj IsNot Nothing Then
                        gr.Cells("sharing_payment").Tag = obj
                        dr.SetCellValue("sharing_payment", obj.sharing_payment)
                        .sharing_payment = obj.sharing_payment
                    End If
                    gr.Cells("sharing_payment").Activation = Activation.AllowEdit
                    gr.Cells("sharing_payment").Appearance.BackColor = Drawing.Color.FromArgb(255, 204, 255, 204)
                Else
                    gr.Cells("sharing_payment").Appearance.BackColor = Color.Transparent
                    gr.Cells("sharing_payment").Activation = Activation.NoEdit
                End If

                .total_shared_payment = .shared_payment + .sharing_payment
                dr.SetCellValue("total_shared_payment", .total_shared_payment)

                If .sharing_payment = .sale_price Then
                    gr.Cells("sharing_payment").Appearance.BackColor = Color.Transparent
                    gr.Cells("sharing_payment").Activation = Activation.NoEdit
                End If
            End With
            gr.Update()
        Next
    End Sub

    Dim pb As frmLoadingData = My.Forms.frmLoadingData

    Sub LoadOrderInfo()
        If IsReadOnly Then
            UltraToolbarsManager1.Tools("儲存並關閉").SharedProps.Visible = False
            UltraToolbarsManager1.Tools("儲存並開啟另一筆訂單").SharedProps.Visible = False

            grdPaymentHistory.DisplayLayout.Bands(0).Columns("btnRemove").Hidden = True
        End If

        pb.ShowLoadingBar("訂單查詢中 ..")
        If Not bwLoadOrderHeader.IsBusy Then
            UltraToolbarsManager1.Tools("儲存並關閉").SharedProps.Enabled = False
            UltraToolbarsManager1.Tools("儲存並開啟另一筆訂單").SharedProps.Enabled = False
            bwLoadOrderHeader.RunWorkerAsync()
            'bwLoadOrder.RunWorkerAsync()
        End If
    End Sub

    Sub BindingControls()
        txtSalePrice.DataBindings.Clear()
        txtOrderNum.DataBindings.Clear()

        txtSalePrice.DataBindings.Add("text", orderHeader, "payable_amount")
        txtOrderNum.DataBindings.Add("text", orderHeader, "order_num")
    End Sub

    Private _spb As Integer?
    Public Property spb() As Integer?
        Get
            Return _spb
        End Get
        Set(ByVal value As Integer?)
            _spb = value
        End Set
    End Property


    Private Sub bwLoadOrderHeader_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadOrderHeader.DoWork
        orderHeader = OrderFactory.GetOrderByOrderNum(OrderNum)
        spb = Factory.Get收款分配援衝日()
        If Not spb.HasValue Then
            spb = 5
        End If
    End Sub

    Private Sub bwLoadOrderHeader_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadOrderHeader.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        BindingControls()
                        pb.ShowLoadingBar()
                        bwLoadOrder.RunWorkerAsync()
                    End Sub)
    End Sub

    Private Sub bwLoadOrder_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadOrder.DoWork
        orderItems = OrderFactory.GetOrderItemsByOrderPkey(orderHeader.pkey).Where(Function(p) Not p.ckey.HasValue).ToList
        orderPayments = OrderFactory.GetOrderPaymentsByOrderNum(OrderNum)
        prodItems = OrderFactory.GetProdOrderItems(OrderNum)
        SharedPaymentHistory = OrderFactory.Get收款分配歷史記錄(OrderNum)

        For Each item In orderItems
            Dim dc = item
            If Not item.shared_payment.HasValue Then
                item.shared_payment = 0
            End If

            If dc.parent_pkey.HasValue Then
                dc.sale_price = dc.event_sale_price
            Else
                If dc.sale_type = "B" Then
                    dc.event_sale_price = dc.sale_price
                    'dc.sale_price = 0
                End If
            End If
        Next

        For Each item In prodItems
            Dim dc = item
            If Not item.shared_payment.HasValue Then
                item.shared_payment = 0
            End If

            If dc.parent_pkey.HasValue Then
                dc.sale_price = dc.event_sale_price
            Else
                If dc.sale_type = "B" Then
                    dc.event_sale_price = dc.sale_price
                    'dc.sale_price = 0
                End If
            End If
        Next

        Dim qryAvail = orderPayments.Where(Function(p) p.IsSharedPayment = False).ToList
        Dim qry = qryAvail.Select(Function(p) p.create_date.Value.ToString("yyyy/MM")).ToList.Distinct

        SharedPayments = New List(Of ord_SharedPayment)
        SharedPaymentLogs = New List(Of ord_SharedPayment_Log)

        For Each item In qry
            Dim yr As Integer = item.Split("/")(0)
            Dim mon As Integer = item.Split("/")(1)

            Dim obj As New ord_SharedPayment
            Dim pkey_SharedPayment = Guid.NewGuid
            obj.pkey = pkey_SharedPayment
            obj.payment_year = yr
            obj.payment_month = mon
            Dim qryMon = qryAvail.Where(Function(p) p.create_date.Value.Year = yr AndAlso p.create_date.Value.Month = mon).ToList
            Dim payment = qryMon.Select(Function(p) p.amount).ToList.Sum
            For Each paymentMon In qryMon
                paymentMon.pkey_SharedPayment = pkey_SharedPayment
            Next
            obj.payment = payment
            obj.order_num = OrderNum
            obj.sale_price = orderHeader.payable_amount
            obj.create_name = CurrentUser.instance.LoginInfo.emp_name
            obj.create_date = DateTime.Now
            SharedPayments.Add(obj)


            For Each heal In orderItems.Where(Function(p) Not p.ckey.HasValue).ToList
                Dim log As New ord_SharedPayment_Log
                log.pkey = Guid.NewGuid
                log.pkey_shared_payment = pkey_SharedPayment
                log.item_type = "H"
                log.order_num = OrderNum
                log.item_key = heal.pkey
                log.prod_no = heal.heal_detail_no
                log.prod_name = heal.full_name
                If Not heal.sale_price.HasValue Then
                    heal.sale_price = 0
                End If
                If heal.ckey.HasValue Then
                    log.sale_price = heal.original_sale_price
                Else
                    log.sale_price = heal.sale_price
                End If

                log.sharing_payment = 0
                If Not heal.shared_payment.HasValue Then
                    heal.shared_payment = 0
                End If
                log.shared_payment = heal.shared_payment
                log.create_date = obj.create_date
                log.create_name = obj.create_name
                SharedPaymentLogs.Add(log)
            Next

            For Each prod In prodItems
                Dim log As New ord_SharedPayment_Log
                log.pkey = Guid.NewGuid
                log.pkey_shared_payment = pkey_SharedPayment
                log.item_type = "P"
                log.order_num = OrderNum
                log.item_key = prod.pkey
                log.prod_no = prod.prod_no
                log.prod_name = prod.full_name
                If Not prod.sale_price.HasValue Then
                    prod.sale_price = 0
                End If
                log.sale_price = prod.sale_price
                log.sharing_payment = 0
                If Not prod.shared_payment.HasValue Then
                    prod.shared_payment = 0
                End If
                log.shared_payment = prod.shared_payment
                log.create_date = obj.create_date
                log.create_name = obj.create_name
                SharedPaymentLogs.Add(log)
            Next
        Next
    End Sub

    Private _SharedPayments As List(Of ord_SharedPayment)
    Public Property SharedPayments() As List(Of ord_SharedPayment)
        Get
            Return _SharedPayments
        End Get
        Set(ByVal value As List(Of ord_SharedPayment))
            _SharedPayments = value
        End Set
    End Property

    Private _SharedPaymentLogs As List(Of ord_SharedPayment_Log)
    Public Property SharedPaymentLogs() As List(Of ord_SharedPayment_Log)
        Get
            Return _SharedPaymentLogs
        End Get
        Set(ByVal value As List(Of ord_SharedPayment_Log))
            _SharedPaymentLogs = value
        End Set
    End Property

    Sub OnPropertyChanged(sender As Object, e As System.ComponentModel.PropertyChangedEventArgs)
        IsDataDirty = True
        UltraToolbarsManager1.Tools("儲存並關閉").SharedProps.Enabled = True
        UltraToolbarsManager1.Tools("儲存並開啟另一筆訂單").SharedProps.Enabled = True
        Select Case Trim(e.PropertyName & "").ToLower
            Case "shared_paymnet"
                
        End Select
    End Sub

    Private Sub bwLoadOrder_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadOrder.RunWorkerCompleted
        BeginInvoke(Sub()
                        LoadDataBackToMain()
                    End Sub)
    End Sub

    Sub LoadGridSharedPaymentHistory()
        dsSharedPaymentHistory.Rows.Clear()
        dsSharedPaymentHistory.Rows.SetCount(SharedPaymentHistory.Count)
        Dim svrDate = Factory.ServerDateTime
        For i As Integer = 0 To SharedPaymentHistory.Count - 1
            Dim gr = grdPaymentHistory.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = SharedPaymentHistory(i)
            dr.Tag = SharedPaymentHistory(i)
            gr.Cells("shared_payment").Value = SharedPaymentHistory(i).payment
            gr.Cells("update_date").Value = SharedPaymentHistory(i).create_date
            gr.Cells("btnRemove").Tag = Nothing
            If SharedPaymentHistory(i).payment_year.HasValue AndAlso SharedPaymentHistory(i).payment_month.HasValue Then
                gr.Cells("payment_month").Value = String.Format("{0}/{1}", SharedPaymentHistory(i).payment_year.ToString, SharedPaymentHistory(i).payment_month.Value.ToString().PadLeft(2, "0"))
                Dim yr As Integer = SharedPaymentHistory(i).payment_year.Value
                Dim mon As Integer = SharedPaymentHistory(i).payment_month.Value
                If yr <> DateTime.Today.Year OrElse mon <> DateTime.Today.Month Then
                    gr.Cells("btnRemove").Hidden = True

                    If Emp.Permission("DelHistPay", Emp.enuPermissionType.enable_access, False) Then
                        gr.Cells("btnRemove").Hidden = False
                        gr.Cells("btnRemove").Tag = "系統管理員強制移除此分配記錄"
                    Else
                        If svrDate.Day <= spb.Value Then
                            If svrDate.AddMonths(-1).Year = yr AndAlso svrDate.AddMonths(-1).Month = mon Then
                                gr.Cells("btnRemove").Hidden = False
                            End If
                        End If
                    End If
                   
                End If
            End If


            gr.Update()
        Next
    End Sub

    Private Sub LoadDataBackToMain()
        Try
            LoadPayments()
            LoadavaiableSharedPayment()
            LoadGridSharedPaymentHistory()

            BindingCalManager()

            For Each item In orderItems
                AddHandler item.PropertyChanged, AddressOf OnPropertyChanged
            Next
            For Each item In prodItems
                AddHandler item.PropertyChanged, AddressOf OnPropertyChanged
            Next
            For Each item In SharedPaymentLogs
                AddHandler item.PropertyChanged, AddressOf OnPropertyChanged
            Next
        Catch ex As Exception
            MessageBox.Show(ex.Message, "系統載入錯誤", MessageBoxButtons.OK)
        Finally
            pb.Hide()
        End Try
    End Sub

    Sub LoadavaiableSharedPayment()
        dsAvailablePayment.Rows.SetCount(SharedPayments.Count)
        For i As Integer = 0 To SharedPayments.Count - 1
            Dim gr = grdAvailablePayment.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = SharedPayments(i)
            dr.Tag = SharedPayments(i)
            gr.Cells("payment_year").Value = SharedPayments(i).payment_year
            gr.Cells("payment_month").Value = SharedPayments(i).payment_month
            gr.Cells("payment").Value = SharedPayments(i).payment
            gr.Cells("shared_payment").Value = 0
            gr.Cells("completed").Value = False
            gr.Cells("payment_ym").Value = String.Format("{0}/{1}", SharedPayments(i).payment_year, SharedPayments(i).payment_month.Value.ToString().PadLeft(2, "0"))

            gr.Update()
        Next

        LoadGrdItems()
        grdAvailablePayment.Selected.Rows.Clear()
        If SharedPayments.Count > 0 Then
            grdAvailablePayment.Rows(0).Selected = True
        Else
            txtSharingPayment.Value = 0
        End If
    End Sub

    Sub BindingCalManager()
        Dim calcSettings As CalcSettings
        calcSettings = UltraCalcManager1.GetCalcSettings(txtSalePrice)
        calcSettings.Alias = "SalePrice"
        calcSettings.PropertyName = "Text"
        'calcSettings.Formula = "sum( [//grdPayments/Band 0/amount] )"

        calcSettings = UltraCalcManager1.GetCalcSettings(txtPayment)
        calcSettings.Alias = "Payment"
        calcSettings.PropertyName = "Text"
        calcSettings.Formula = "sum( [//grdPayments/Band 0/amount] )"

        calcSettings = UltraCalcManager1.GetCalcSettings(txtSharedPayment)
        calcSettings.Alias = "SharedPayment"
        calcSettings.PropertyName = "Text"
        calcSettings.Formula = "sum( [//grdItems/healItems/shared_payment]) + sum( [//grdProdList/ord020_items/shared_payment])"

        calcSettings = UltraCalcManager1.GetCalcSettings(txtSharingPayment)
        calcSettings.Alias = "SharingPayment"
        calcSettings.PropertyName = "Text"

        calcSettings = UltraCalcManager1.GetCalcSettings(txtSharedHeal)
        calcSettings.Alias = "SharedHeal"
        calcSettings.PropertyName = "Text"
        calcSettings.Formula = "sum( [//grdItems/healItems/sharing_payment]) + sum( [//grdItems/healItems/event/sharing_payment])"

        calcSettings = UltraCalcManager1.GetCalcSettings(txtSharedBody)
        calcSettings.Alias = "SharedBody"
        calcSettings.PropertyName = "Text"
        calcSettings.Formula = "sum( [//grdProdList/ord020_items/sharing_payment])"

        calcSettings = UltraCalcManager1.GetCalcSettings(txtBalance)
        calcSettings.Alias = "SharedBalance"
        calcSettings.PropertyName = "Text"
        calcSettings.Formula = "[//SharingPayment] - ([//SharedHeal] + [//SharedBody] )"
    End Sub

    Private Sub grdItems_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdItems.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "sharing_payment"
                If e.Cell.Value Is DBNull.Value Then
                    e.Cell.Value = 0
                End If
                If e.Cell.Row.Tag IsNot Nothing AndAlso e.Cell.Row.Tag.GetType() Is GetType(ord010_item) Then
                    CType(e.Cell.Row.Tag, ord010_item).sharing_payment = e.Cell.Value
                ElseIf e.Cell.Row.Tag IsNot Nothing AndAlso e.Cell.Row.Tag.GetType() Is GetType(ord020_item) Then
                    CType(e.Cell.Row.Tag, ord020_item).sharing_payment = e.Cell.Value
                End If

                CType(e.Cell.Tag, ord_SharedPayment_Log).sharing_payment = e.Cell.Value

                Dim pkey_shared_payment = CType(e.Cell.Tag, ord_SharedPayment_Log).pkey_shared_payment
                Dim sharedpaymentObj = SharedPayments.Where(Function(p) p.pkey = pkey_shared_payment).FirstOrDefault

                Dim AvailPayment = sharedpaymentObj.payment
                Dim TotalSharedPayment As Integer = SharedPaymentLogs.Where(Function(p) p.pkey_shared_payment = pkey_shared_payment).Select(Function(p) p.sharing_payment).ToList.Sum()
                Dim IsCompleted As Boolean = False
                If TotalSharedPayment = AvailPayment Then
                    IsCompleted = True
                End If

                Dim grAvailSharedPayment = grdAvailablePayment.Rows.Where(Function(p) CType(p.Tag, ord_SharedPayment).pkey = pkey_shared_payment).FirstOrDefault
                If grAvailSharedPayment IsNot Nothing Then
                    grAvailSharedPayment.Cells("shared_payment").Value = TotalSharedPayment
                End If
                Dim gr = grdAvailablePayment.Rows.Where(Function(p) CType(p.Tag, ord_SharedPayment).pkey = pkey_shared_payment).FirstOrDefault
                gr.Cells("completed").Value = IsCompleted
                Dim qryPay = grdPayments.Rows.Where(Function(p) CType(p.Tag, ord010_payment).pkey_SharedPayment.HasValue AndAlso CType(p.Tag, ord010_payment).pkey_SharedPayment = pkey_shared_payment).ToList
                For Each p In qryPay
                    p.Cells("is_shared").Value = IsCompleted
                    CType(p.Tag, ord010_payment).IsSharedPayment = IsCompleted
                    p.Update()
                Next

                gr.Update()

                If e.Cell.Row.Tag IsNot Nothing Then
                    If e.Cell.Row.Tag.GetType() Is GetType(ord010_item) Then
                        Dim item010 As ord010_item = e.Cell.Row.Tag
                        Dim item_pkey As Guid = item010.pkey
                        Dim total_shared_payment = SharedPaymentLogs.Where(Function(p) p.item_key = item_pkey).Select(Function(p) p.sharing_payment + p.shared_payment).ToList.Sum()
                        item010.total_shared_payment = total_shared_payment
                        e.Cell.Row.Cells("total_shared_payment").Value = total_shared_payment
                        e.Cell.Row.Update()
                    ElseIf e.Cell.Row.Tag.GetType() Is GetType(ord020_item) Then
                        Dim item020 As ord020_item = e.Cell.Row.Tag
                        Dim item_pkey As Guid = item020.pkey
                        Dim total_shared_payment = SharedPaymentLogs.Where(Function(p) p.item_key = item_pkey).Select(Function(p) p.sharing_payment + p.shared_payment).ToList.Sum()
                        item020.total_shared_payment = total_shared_payment
                        e.Cell.Row.Cells("total_shared_payment").Value = total_shared_payment
                        e.Cell.Row.Update()
                    End If
                End If

        End Select
    End Sub

    Private Sub grdProdList_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdProdList.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "sharing_payment"
                CType(e.Cell.Row.Tag, ord020_item).sharing_payment = e.Cell.Value
                CType(e.Cell.Tag, ord_SharedPayment_Log).sharing_payment = e.Cell.Value

                Dim pkey_shared_payment = CType(e.Cell.Tag, ord_SharedPayment_Log).pkey_shared_payment
                Dim sharedpaymentObj = SharedPayments.Where(Function(p) p.pkey = pkey_shared_payment).FirstOrDefault
                Dim AvailPayment = sharedpaymentObj.payment
                Dim TotalSharedPayment As Integer = SharedPaymentLogs.Where(Function(p) p.pkey_shared_payment = pkey_shared_payment).Select(Function(p) p.sharing_payment).ToList.Sum()
                Dim IsCompleted As Boolean = False
                If TotalSharedPayment = AvailPayment Then
                    IsCompleted = True
                End If

                Dim grAvailSharedPayment = grdAvailablePayment.Rows.Where(Function(p) CType(p.Tag, ord_SharedPayment).pkey = pkey_shared_payment).FirstOrDefault
                If grAvailSharedPayment IsNot Nothing Then
                    grAvailSharedPayment.Cells("shared_payment").Value = TotalSharedPayment
                End If

                Dim gr = grdAvailablePayment.Rows.Where(Function(p) CType(p.Tag, ord_SharedPayment).pkey = pkey_shared_payment).FirstOrDefault
                gr.Cells("completed").Value = IsCompleted
                Dim qryPay = grdPayments.Rows.Where(Function(p) CType(p.Tag, ord010_payment).pkey_SharedPayment.HasValue AndAlso CType(p.Tag, ord010_payment).pkey_SharedPayment = pkey_shared_payment).ToList
                For Each p In qryPay
                    p.Cells("is_shared").Value = IsCompleted
                    CType(p.Tag, ord010_payment).IsSharedPayment = IsCompleted
                    p.Update()
                Next
                gr.Update()

                Dim item020 As ord020_item = e.Cell.Row.Tag
                Dim item_pkey As Guid = item020.pkey
                Dim total_shared_payment = SharedPaymentLogs.Where(Function(p) p.item_key = item_pkey).Select(Function(p) p.sharing_payment + p.shared_payment).ToList.Sum()
                item020.total_shared_payment = total_shared_payment
                e.Cell.Row.Cells("total_shared_payment").Value = total_shared_payment
                e.Cell.Row.Update()

        End Select
    End Sub

    Private Sub grdItems_AfterEnterEditMode(sender As Object, e As EventArgs) Handles grdItems.AfterEnterEditMode
        CType(sender, UltraGrid).ActiveCell.SelectAll()
    End Sub

    Private Sub grdProdList_AfterEnterEditMode(sender As Object, e As EventArgs) Handles grdProdList.AfterEnterEditMode
        CType(sender, UltraGrid).ActiveCell.SelectAll()
    End Sub

    Private Sub grdItems_BeforeCellUpdate(sender As Object, e As BeforeCellUpdateEventArgs) Handles grdItems.BeforeCellUpdate
        Select Case e.Cell.Column.Key
            Case "shared_payment"
                If e.NewValue IsNot DBNull.Value AndAlso Not String.IsNullOrEmpty(e.NewValue) Then
                    Dim Pkey_SelectedSharedPayment = CType(grdAvailablePayment.Selected.Rows(0).Tag, ord_SharedPayment).pkey
                    Dim dc As ord010_item = e.Cell.Row.Tag
                    Dim shared_payment = e.NewValue
                    '目前療程已分配的收款
                    Dim sharing_payment As Integer = CType(e.Cell.Row.Tag, ord010_item).sharing_payment
                    Dim logs = SharedPaymentLogs.Where(Function(p) p.item_key = dc.pkey AndAlso p.pkey_shared_payment <> Pkey_SelectedSharedPayment).ToList
                    '非目前已選取療程已分配的收款
                    Dim OtherSharedPayment As Integer = logs.Select(Function(p) p.shared_payment).ToList.Sum()
                    '所以已分配的收款
                    Dim TotalSharedPayment As Integer = OtherSharedPayment + sharing_payment + shared_payment
                    Dim sale_price = CType(e.Cell.Row.Tag, ord010_item).sale_price
                    If TotalSharedPayment > sale_price Then
                        MessageBox.Show(String.Format("分配金額[{0}] 不得超過銷售金額[{1}]", TotalSharedPayment, sale_price), "系統提示", MessageBoxButtons.OK)
                        e.Cancel = True
                    End If
                End If
                
        End Select
    End Sub

    Private Sub grdItems_KeyDown(sender As Object, e As KeyEventArgs) Handles grdItems.KeyDown
        If e.KeyCode = Keys.Tab Then
            If grdItems.ActiveRow.Index = grdItems.Rows.Count - 1 Then
                If grdItems.Rows.Count > 0 Then
                    grdItems.Rows(0).Cells("sharing_payment").Activated = True
                    grdItems.PerformAction(UltraGridAction.EnterEditMode)
                    e.Handled = True
                End If
            End If
        ElseIf e.KeyCode = Keys.Enter Then
            If grdItems.ActiveCell IsNot Nothing AndAlso grdItems.ActiveCell.IsInEditMode Then
                grdItems.ActiveCell.Row.Update()
            End If
        End If
    End Sub

    Private Sub grdProdList_BeforeCellUpdate(sender As Object, e As BeforeCellUpdateEventArgs) Handles grdProdList.BeforeCellUpdate
        Select Case e.Cell.Column.Key
            Case "shared_payment"
                If Not String.IsNullOrEmpty(e.NewValue) Then
                    Dim shared_payment = e.NewValue
                    Dim sale_price = CType(e.Cell.Row.Tag, ord020_item).sale_price
                    If shared_payment > sale_price Then
                        MessageBox.Show(String.Format("分配金額[{0}] 不得超過銷售金額[{1}]", shared_payment, sale_price), "系統提示", MessageBoxButtons.OK)
                        e.Cancel = True
                    End If
                End If
        End Select
    End Sub

    Private Sub grdProdList_CellChange(sender As Object, e As CellEventArgs) Handles grdProdList.CellChange
        Select Case e.Cell.Column.Key
            Case "sharing_payment"
                CType(e.Cell.Row.Tag, ord020_item).sharing_payment = e.Cell.Value
                CType(e.Cell.Tag, ord_SharedPayment_Log).sharing_payment = e.Cell.Value

                Dim pkey_shared_payment = CType(e.Cell.Tag, ord_SharedPayment_Log).pkey_shared_payment
                Dim sharedpaymentObj = SharedPayments.Where(Function(p) p.pkey = pkey_shared_payment).FirstOrDefault
                Dim AvailPayment = sharedpaymentObj.payment
                Dim TotalSharedPayment As Integer = SharedPaymentLogs.Where(Function(p) p.pkey_shared_payment = pkey_shared_payment).Select(Function(p) p.sharing_payment).ToList.Sum()
                Dim IsCompleted As Boolean = False
                If TotalSharedPayment = AvailPayment Then
                    IsCompleted = True
                End If

                Dim grAvailSharedPayment = grdAvailablePayment.Rows.Where(Function(p) CType(p.Tag, ord_SharedPayment).pkey = pkey_shared_payment).FirstOrDefault
                If grAvailSharedPayment IsNot Nothing Then
                    grAvailSharedPayment.Cells("shared_payment").Value = TotalSharedPayment
                End If

                Dim gr = grdAvailablePayment.Rows.Where(Function(p) CType(p.Tag, ord_SharedPayment).pkey = pkey_shared_payment).FirstOrDefault
                gr.Cells("completed").Value = IsCompleted
                Dim qryPay = grdPayments.Rows.Where(Function(p) CType(p.Tag, ord010_payment).pkey_SharedPayment.HasValue AndAlso CType(p.Tag, ord010_payment).pkey_SharedPayment = pkey_shared_payment).ToList
                For Each p In qryPay
                    p.Cells("is_shared").Value = IsCompleted
                    CType(p.Tag, ord010_payment).IsSharedPayment = IsCompleted
                    p.Update()
                Next
                gr.Update()

                Dim item020 As ord020_item = e.Cell.Row.Tag
                Dim item_pkey As Guid = item020.pkey
                Dim total_shared_payment = SharedPaymentLogs.Where(Function(p) p.item_key = item_pkey).Select(Function(p) p.sharing_payment + p.shared_payment).ToList.Sum()
                item020.total_shared_payment = total_shared_payment
                e.Cell.Row.Cells("total_shared_payment").Value = total_shared_payment
                e.Cell.Row.Update()

        End Select
    End Sub

    Private Sub grdProdList_KeyDown(sender As Object, e As KeyEventArgs) Handles grdProdList.KeyDown
        If e.KeyCode = Keys.Tab Then
            If grdProdList.ActiveRow.Index = grdProdList.Rows.Count - 1 Then
                If grdProdList.Rows.Count > 0 Then
                    grdProdList.Rows(0).Cells("shared_payment").Activated = True
                    grdProdList.PerformAction(UltraGridAction.EnterEditMode)
                    e.Handled = True
                End If
            End If
        ElseIf e.KeyCode = Keys.Enter Then
            If grdItems.ActiveCell IsNot Nothing AndAlso grdItems.ActiveCell.IsInEditMode Then
                grdItems.ActiveCell.Row.Update()
            End If
        End If
    End Sub

    Private Sub bwUpdate_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwUpdate.DoWork
        e.Result = OrderFactory.UpdateSharedPayments(OrderNum, orderItems, prodItems, orderPayments, SharedPayments, SharedPaymentLogs)
    End Sub

    Private Sub bwUpdate_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwUpdate.RunWorkerCompleted
        BeginInvoke(Sub()
                        Try
                            Dim rs As ReturnStatus = e.Result
                            If rs.IsSuccess Then
                                Factory.ShowBalloonTip("收款分配更新成功")
                                IsDataDirty = False
                                If NeedOpenNextOrder Then
                                    Dim frmS As New Selectors.frmSelectOrders
                                    frmS.FormMode = Selectors.frmSelectOrders.enuFormMode.SelectMode
                                    If frmS.ShowDialog() = Windows.Forms.DialogResult.OK Then
                                        orderHeader = frmS.returnOrder
                                        Me.OrderNum = orderHeader.order_num
                                        LoadOrderInfo()
                                    Else
                                        Me.Close()
                                    End If
                                Else
                                    Me.Close()
                                End If

                            Else
                                Factory.ShowBalloonTip(rs.message, "收款分配更新錯誤")
                            End If
                        Catch ex As Exception
                        Finally
                            pb.Hide()
                        End Try
                    End Sub)
    End Sub

    Private Sub grdAvailablePayment_AfterSelectChange(sender As Object, e As AfterSelectChangeEventArgs) Handles grdAvailablePayment.AfterSelectChange
        If orderItems Is Nothing OrElse prodItems Is Nothing Then
            Exit Sub
        End If
        LoadGrdItems()
        If grdAvailablePayment.Selected.Rows.Count > 0 Then
            Dim dc As ord_SharedPayment = grdAvailablePayment.Selected.Rows(0).Tag
            txtSharingPayment.Value = dc.payment
        Else
            txtSharingPayment.Value = 0
        End If
    End Sub

    Private Sub grdAvailablePayment_BeforeSelectChange(sender As Object, e As BeforeSelectChangeEventArgs) Handles grdAvailablePayment.BeforeSelectChange
        grdItems.PerformAction(UltraGridAction.ExitEditMode)
        grdProdList.PerformAction(UltraGridAction.ExitEditMode)
    End Sub

    Private Sub grdPaymentHistory_ClickCellButton(sender As Object, e As CellEventArgs) Handles grdPaymentHistory.ClickCellButton
        Select Case e.Cell.Column.Key
            Case "Shared_payment"
                Dim dc As ord_SharedPayment = e.Cell.Row.Tag
                Dim frm As New frm收款分配明細(dc.pkey)
                frm.ShowDialog()

            Case "btnRemove"
                If e.Cell.Tag IsNot Nothing Then
                    If MessageBox.Show(e.Cell.Tag & vbCrLf & "確定移除此筆分配?", "系統警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
                        Exit Sub
                    End If
                ElseIf MessageBox.Show("確定移除此筆分配?", "系統警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
                    Exit Sub
                End If
                Dim pkey_shared_payment = CType(e.Cell.Row.Tag, ord_SharedPayment).pkey
                pb.ShowLoadingBar("正在刪除歷史記錄")
                bwDeleteHistory.RunWorkerAsync(pkey_shared_payment)
        End Select
    End Sub

    Private Sub bwDeleteHistory_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwDeleteHistory.DoWork
        Dim pkey_shared_payment As Guid = e.Argument
        e.Result = OrderFactory.Delete收款分配歷史記錄(OrderNum, pkey_shared_payment)
        
    End Sub

    Private Sub bwDeleteHistory_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwDeleteHistory.RunWorkerCompleted
        If InvokeRequired Then
            BeginInvoke(Sub()
                            DeleteHistory_BackToMain(e.Result)
                        End Sub)
        Else
            DeleteHistory_BackToMain(e.Result)
        End If
    End Sub

    Sub DeleteHistory_BackToMain(rs As ReturnStatus)
        pb.Hide()
        If Not rs.IsSuccess Then
            Factory.ShowBalloonTip(rs.message, "移除失敗")
        Else
            LoadOrderInfo()
        End If
    End Sub


    Private Sub grdItems_CellChange(sender As Object, e As CellEventArgs) Handles grdItems.CellChange
        'Select Case e.Cell.Column.Key
        '    Case "sharing_payment"
        '        CType(e.Cell.Row.Tag, ord010_item).sharing_payment = e.Cell.Value
        '        CType(e.Cell.Tag, ord_SharedPayment_Log).sharing_payment = e.Cell.Value

        '        Dim pkey_shared_payment = CType(e.Cell.Tag, ord_SharedPayment_Log).pkey_shared_payment
        '        Dim sharedpaymentObj = SharedPayments.Where(Function(p) p.pkey = pkey_shared_payment).FirstOrDefault

        '        Dim AvailPayment = sharedpaymentObj.payment
        '        Dim TotalSharedPayment As Integer = SharedPaymentLogs.Where(Function(p) p.pkey_shared_payment = pkey_shared_payment).Select(Function(p) p.sharing_payment).ToList.Sum()
        '        Dim IsCompleted As Boolean = False
        '        If TotalSharedPayment = AvailPayment Then
        '            IsCompleted = True
        '        End If

        '        Dim grAvailSharedPayment = grdAvailablePayment.Rows.Where(Function(p) CType(p.Tag, ord_SharedPayment).pkey = pkey_shared_payment).FirstOrDefault
        '        If grAvailSharedPayment IsNot Nothing Then
        '            grAvailSharedPayment.Cells("shared_payment").Value = TotalSharedPayment
        '        End If
        '        Dim gr = grdAvailablePayment.Rows.Where(Function(p) CType(p.Tag, ord_SharedPayment).pkey = pkey_shared_payment).FirstOrDefault
        '        gr.Cells("completed").Value = IsCompleted
        '        Dim qryPay = grdPayments.Rows.Where(Function(p) CType(p.Tag, ord010_payment).pkey_SharedPayment.HasValue AndAlso CType(p.Tag, ord010_payment).pkey_SharedPayment = pkey_shared_payment).ToList
        '        For Each p In qryPay
        '            p.Cells("is_shared").Value = IsCompleted
        '            CType(p.Tag, ord010_payment).IsSharedPayment = IsCompleted
        '            p.Update()
        '        Next

        '        'gr.Update()

        '        Dim item010 As ord010_item = e.Cell.Row.Tag
        '        Dim item_pkey As Guid = item010.pkey
        '        Dim total_shared_payment = SharedPaymentLogs.Where(Function(p) p.item_key = item_pkey).Select(Function(p) p.sharing_payment + p.shared_payment).ToList.Sum()
        '        item010.total_shared_payment = total_shared_payment
        '        e.Cell.Row.Cells("total_shared_payment").Value = total_shared_payment
        '        e.Cell.Row.Update()
        'End Select
    End Sub

    Private Sub btnCustSelect_Click(sender As Object, e As EventArgs) Handles btnCustSelect.Click
        Dim frmS As New Selectors.frmSelectOrders
        frmS.FormMode = Selectors.frmSelectOrders.enuFormMode.SelectMode
        If frmS.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            orderHeader = frmS.returnOrder
            Me.OrderNum = orderHeader.order_num
            LoadOrderInfo()
        End If
    End Sub

    Private Sub grdItems_ClickCell(sender As Object, e As ClickCellEventArgs) Handles grdItems.ClickCell
        If Not e.Cell.Row.HasParent Then
            If e.Cell.Row.Tag IsNot Nothing Then
                If e.Cell.Row.Tag.GetType() Is GetType(ord010_item) Then
                    Dim dc As ord010_item = e.Cell.Row.Tag
                    Dim sale_type As String = dc.sale_type
                    Dim parent_pkey = dc.parent_pkey
                    If sale_type = "B" AndAlso Not parent_pkey.HasValue Then
                        e.Cell.Row.Expanded = Not e.Cell.Row.Expanded
                    End If
                End If
            End If
        End If



    End Sub

    Private Sub frm收款分配_KeyUp(sender As Object, e As KeyEventArgs) Handles Me.KeyUp
        Select Case e.KeyCode
            Case Keys.Escape
                If IsReadOnly Then
                    Me.Close()
                End If
        End Select
    End Sub
End Class
