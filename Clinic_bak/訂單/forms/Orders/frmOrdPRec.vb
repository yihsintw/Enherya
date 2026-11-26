Imports BeautyBase
Imports BeautyDAL
Imports Infragistics.Win.UltraWinCalcManager
Imports Infragistics.Win.UltraWinGrid

Public Class frmOrdPRec
#Region "Properties"

    Private _ordObj As ord010
    Public Property ordObj() As ord010
        Get
            Return _ordObj
        End Get
        Set(ByVal value As ord010)
            _ordObj = value
        End Set
    End Property


    Private _paymentList As List(Of ord010_payment)
    Public Property paymentList() As List(Of ord010_payment)
        Get
            Return _paymentList
        End Get
        Set(ByVal value As List(Of ord010_payment))
            _paymentList = value
        End Set
    End Property

    'Private _item010List As List(Of ord010_item)
    'Public Property item010List() As List(Of ord010_item)
    '    Get
    '        Return _item010List
    '    End Get
    '    Set(ByVal value As List(Of ord010_item))
    '        _item010List = value
    '    End Set
    'End Property

    'Private _item020List As List(Of ord020_item)
    'Public Property item020List() As List(Of ord020_item)
    '    Get
    '        Return _item020List
    '    End Get
    '    Set(ByVal value As List(Of ord020_item))
    '        _item020List = value
    '    End Set
    'End Property

#End Region

    Private IsDataDirty As Boolean = False
    Public Sub New()

        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub

    Sub New(ByVal order_num As String)
        Me.New()
        ordObj = OrderFactory.GetOrderByOrderNum(order_num)
    End Sub

    Sub New(ByVal ord As ord010)
        Me.New()
        ordObj = ord
    End Sub

    Private Sub frmOrdPRec_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If pb IsNot Nothing Then
            pb.Hide()
            pb.Dispose()
            pb = Nothing
        End If
        If IsDataDirty Then
            If MessageBox.Show("資料已變更" & vbCrLf & "確定要捨棄變更的資料離開嗎?", "系統警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
                e.Cancel = True
                Exit Sub
            End If
        End If
        If bwLoadData IsNot Nothing Then
            bwLoadData.Dispose()
            bwLoadData = Nothing
        End If
        If bwUpdate IsNot Nothing Then
            bwUpdate.Dispose()
            bwUpdate = Nothing
        End If
    End Sub

    Private Sub frmOrdPRec_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        InitLoad()
    End Sub

    Sub InitLoad()
        LoadBanksInfo()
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

        If ordObj Is Nothing Then
            Factory.ShowBalloonTip("無效的訂單號碼", "系統警告")
            DialogResult = Windows.Forms.DialogResult.Cancel
            Exit Sub
        End If
        Me.Text = String.Format("訂單收款 [訂單編號: {0}]", ordObj.order_num)
        BindControls()
        pbar.ShowProgressBar()

        UcOrderDetail.LoadOrderInfo(ordObj.order_num)

        Dim calcSettings As CalcSettings
        calcSettings = UltraCalcManager1.GetCalcSettings(txtSalePrice)
        calcSettings.Alias = "SalePrice"
        calcSettings.PropertyName = "Tag"

        calcSettings = UltraCalcManager1.GetCalcSettings(txtPaid)
        calcSettings.Alias = "TotalPaid"
        calcSettings.PropertyName = "Text"
        calcSettings.Formula = "sum( [//grdPayments/Band 0/amount] )"

        calcSettings = UltraCalcManager1.GetCalcSettings(txtBalance)
        calcSettings.Alias = "Balance"
        calcSettings.PropertyName = "Text"
        calcSettings.Formula = "[SalePrice] - [TotalPaid]"

        bwLoadData.RunWorkerAsync()
        If ordObj.is_closed Then
            pnlPaymentHeader.Visible = False
            grdPayments.DisplayLayout.Override.AllowDelete = Infragistics.Win.DefaultableBoolean.False
        End If
        pnlBankInfo.Visible = False
    End Sub


    Sub BindControls()
        txtOrderNum.Text = ordObj.order_num
        dteOrderDate.Value = ordObj.create_date
        txtCustName.Text = ordObj.cust_name
        txtCustID.Text = ordObj.cust_id
        txtSalePrice.Text = Convert.ToInt32(ordObj.payable_amount).ToString("$#,##0")
        txtSalePrice.Tag = ordObj.payable_amount
        If ordObj.is_force_closed.HasValue AndAlso ordObj.is_force_closed = True Then
            lblClosedStatus.Text = "強制結案"
        Else
            lblClosedStatus.Text = IIf(ordObj.is_closed.HasValue, IIf(ordObj.is_closed, "已結案", "處理中"), "未結案")
        End If

        lblApprovedStatus.Text = IIf(ordObj.is_approved, "[已]審核", "[未]審核")
        dtpInvoiceDate.Value = Date.Today
    End Sub

    Private Sub bwLoadData_DoWork(ByVal sender As Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadData.DoWork
        Dim order_num As String = ordObj.order_num
        Dim pkey_ord As Guid = ordObj.pkey
        paymentList = OrderFactory.GetPaymentByOrderNum(order_num)
        'item010List = OrderFactory.GetOrderItemsByOrderPkey(pkey_ord)
        'item020List = OrderFactory.GetProdOrderItems(order_num)
    End Sub

    Private Sub bwLoadData_RunWorkerCompleted(ByVal sender As Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadData.RunWorkerCompleted
        BeginInvoke(New MethodInvoker(AddressOf BackToMainThread_LoadData))
    End Sub
    Sub BackToMainThread_LoadData()
        dsPayment.Rows.SetCount(paymentList.Count)
        For i As Integer = 0 To paymentList.Count - 1
            Dim gr = grdPayments.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = paymentList(i)
            dr.Tag = paymentList(i)

            gr.Cells("pkey").Value = paymentList(i).pkey
            gr.Cells("order_num").Value = paymentList(i).order_num
            gr.Cells("payment_type").Value = paymentList(i).payment_type
            gr.Cells("amount").Value = paymentList(i).amount
            gr.Cells("create_id").Value = paymentList(i).create_id
            gr.Cells("create_date").Value = paymentList(i).create_date
            gr.Cells("payment_descr").Value = paymentList(i).payment_descr
            gr.Cells("create_name").Value = paymentList(i).create_name
            gr.Cells("invoice_type").Value = paymentList(i).invoice_type
            gr.Cells("invoice_no").Value = paymentList(i).invoice_no
            gr.Cells("route_num").Value = paymentList(i).route_num
            gr.Cells("bank_name").Value = paymentList(i).bank_name
            gr.Cells("refund_type").Value = paymentList(i).refund_type_name
            gr.Cells("IsSharedPayment").Value = paymentList(i).IsSharedPayment

            gr.Update()
        Next
        'If item010List.Count > 0 Then
        '    dsItems.Rows.SetCount(item010List.Count)
        '    For i As Integer = 0 To item010List.Count - 1
        '        Dim dr = grdItems.Rows(i)
        '        dr.Tag = item010List(i)
        '        With item010List(i)
        '            dr.Cells("pkey").Value = .pkey
        '            dr.Cells("ord_pkey").Value = .ord_pkey
        '            dr.Cells("heal_detail_no").Value = .heal_detail_no
        '            dr.Cells("master_name").Value = .master_name
        '            dr.Cells("item_name").Value = .item_name
        '            dr.Cells("detail_name").Value = .detail_name
        '            dr.Cells("sale_method").Value = .sale_method
        '            dr.Cells("sale_count").Value = .sale_count
        '            dr.Cells("sale_price").Value = .sale_price
        '            dr.Cells("method_code").Value = .method_code
        '            dr.Cells("discount").Value = .discount
        '            dr.Cells("qty").Value = .qty
        '            dr.Cells("sale_type").Value = .sale_type
        '            dr.Cells("photo_track").Value = .photo_track
        '        End With
        '        dr.Update()

        '    Next
        'Else
        '    'grdItems.Visible = False
        'End If

        'If item020List.Count > 0 Then
        '    dsBodyItems.Rows.SetCount(item020List.Count)
        '    For i As Integer = 0 To item020List.Count - 1
        '        Dim dr = grdProdList.Rows(i)
        '        dr.Tag = item020List(i)
        '        With item020List(i)
        '            dr.Cells("pkey").Value = .pkey
        '            dr.Cells("orderP_num").Value = .orderP_num
        '            dr.Cells("prod_no").Value = .prod_no
        '            dr.Cells("prod_name").Value = .prod_name
        '            dr.Cells("prod_spec").Value = .prod_spec
        '            dr.Cells("prod_unit").Value = .prod_unit
        '            dr.Cells("qty").Value = .qty
        '            dr.Cells("unit_price").Value = .unit_price
        '            dr.Cells("img_id").Value = .img_id
        '            dr.Cells("is_claimed").Value = .is_claimed
        '            dr.Cells("price_type").Value = .price_type
        '            dr.Cells("sale_type").Value = .sale_type
        '        End With
        '        dr.Update()
        '    Next
        'Else
        '    'grdProdList.Visible = False
        '    'grdItems.Dock = DockStyle.Fill
        'End If


        pbar.HideProgressBar()
    End Sub

    Private Sub UltraCalcManager1_FormatValue(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinCalcManager.FormatValueEventArgs) Handles UltraCalcManager1.FormatValue
        Select Case e.Control.Name
            Case "txtPaid"
                If e.CalcValue IsNot Nothing Then
                    e.Value = Convert.ToInt32(e.CalcValue).ToString("$#,##0")
                End If

            Case "txtBalance"
                If e.CalcValue IsNot Nothing Then
                    e.Value = Convert.ToInt32(e.CalcValue).ToString("$#,##0")
                End If
        End Select
    End Sub

    Sub LoadBanksInfo()
        Dim Banklst = Factory.GetBanksInfo()
        Dim lst = (From bk In Banklst Select bk.display_name, bk.route_num).Distinct().ToList()
        cbxBankName.DisplayMember = "display_name"
        cbxBankName.ValueMember = "route_num"
        cbxBankName.DataSource = lst
    End Sub

    Private Sub grdPayments_DoubleClickRow(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles grdPayments.DoubleClickRow
        'Dim obj As ord010_payment = e.Row.Tag

        'If ordObj IsNot Nothing AndAlso ordObj.is_closed Then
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
        '    If cbxPaymentType.Value = "CREDIT" Then
        '        pnlBankInfo.Visible = True
        '    End If
        '    If Not String.IsNullOrEmpty(obj.route_num & "") Then
        '        cbxBankName.Value = obj.route_num
        '    End If

        '    btnAddPayment.Tag = e.Row
        '    btnAddPayment.Text = "修改"
        'End If
    End Sub

    Private Sub cbxPaymentType_SelectionChangeCommitted(ByVal sender As Object, ByVal e As System.EventArgs) Handles cbxPaymentType.SelectionChangeCommitted
        pnlBankInfo.Visible = False
        Select Case cbxPaymentType.Value
            Case "CREDIT"
                pnlCreditCard.Visible = True
                pnlRefundType.Visible = False
                pnlBankInfo.Visible = True
                cboRefundType.SelectedIndex = -1
            Case "REFUND"
                pnlRefundType.Visible = True
                pnlCreditCard.Visible = False
                pnlBankInfo.Visible = True
                cboRefundType.SelectedIndex = 0
            Case Else
                pnlBankInfo.Visible = False
                cboRefundType.SelectedIndex = -1
        End Select
    End Sub

    Private Sub btnAddPayment_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAddPayment.Click
        If String.IsNullOrEmpty(txtPayment.Value) Then
            Factory.ShowBalloonTip("付款金額不可空白")
            Exit Sub
        ElseIf Not IsNumeric(txtPayment.Value) Then
            Factory.ShowBalloonTip("付款金額不可填入非數字文字")
            Exit Sub
        ElseIf Convert.ToInt32(txtPayment.Value) <= 0 Then
            Factory.ShowBalloonTip("付款金額必須大於 0")
            Exit Sub
        End If

        If cbxPaymentType.Value <> "REFUND" Then
            Dim calcSettings As CalcSettings
            calcSettings = UltraCalcManager1.GetCalcSettings(txtBalance)
            Dim intValue = calcSettings.FormulaResult.Value
            If Convert.ToInt32(txtPayment.Value) > intValue Then
                Factory.ShowBalloonTip(String.Format("收款金額 {0} 不得超過應收餘額 {1}", Convert.ToInt32(txtPayment.Value), intValue))
                txtPayment.Focus()
                txtPayment.SelectAll()
                Exit Sub
            End If
        End If


        Dim newPayment As ord010_payment = Nothing
        newPayment = New ord010_payment
        Select Case cbxPaymentType.Value
            Case "CREDIT"
                'If cbxBankName.SelectedIndex < 0 Then
                '    MessageBox.Show("必須指定信用卡發卡銀行", "系統提示", MessageBoxButtons.OK)
                '    cbxBankName.Focus()
                '    Exit Sub
                'End If
            Case "REFUND"
                If cboRefundType.SelectedIndex < 0 Then
                    MessageBox.Show("退款類型必須指定", "系統提示", MessageBoxButtons.OK)
                    cboRefundType.Focus()
                    Exit Sub
                End If
                If MessageBox.Show("此為退款金額" & vbCrLf & "確定新增退款金額?", "退款機制", MessageBoxButtons.OKCancel) = DialogResult.Cancel Then
                    Exit Sub
                End If
                newPayment.amount = -Math.Abs(Convert.ToInt32(newPayment.amount))
        End Select



        newPayment.record_state = enuRecordState.Inserted
        newPayment.record_state = BeautyDAL.enuRecordState.Inserted

        newPayment.pkey = Guid.NewGuid
        newPayment.order_num = ordObj.order_num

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

        If newPayment.payment_type = "CREDIT" Then
            Dim route_num As String = ""
            route_num = cbxBankName.Value & ""
            If Not String.IsNullOrEmpty(route_num) Then
                newPayment.route_num = route_num
                Dim bank_name As String = cbxBankName.Text
                bank_name = IIf(bank_name.Split(" ").Count > 1, bank_name.Split(" ")(0), bank_name)
                newPayment.bank_name = bank_name
            End If
        End If

        If newPayment.payment_type <> "REFUND" Then
            newPayment.refund_type = Nothing
            newPayment.refund_type_name = Nothing
        End If

        newPayment.amount = Convert.ToInt32(txtPayment.Value)

        If cbxPaymentType.Value = "REFUND" Then
            If newPayment.amount > 0 Then
                newPayment.amount = -Math.Abs(Convert.ToInt32(newPayment.amount))
            End If
        End If

        newPayment.create_date = dtpInvoiceDate.Value
        newPayment.create_id = CurrentUser.instance.LoginInfo.emp_id
        newPayment.create_name = CurrentUser.instance.LoginInfo.emp_name
        newPayment.invoice_type = cbxInvoiceType.Value
        newPayment.invoice_no = txtInvoiceNo.Value
        newPayment.create_receipt = False

        Dim gr = grdPayments.Rows.Band.AddNew()
        Dim dr As UltraDataRow = gr.ListObject
        gr.Tag = newPayment
        dr.Tag = newPayment

        With newPayment
            gr.Cells("pkey").Value = newPayment.pkey
            gr.Cells("order_num").Value = newPayment.order_num
            gr.Cells("payment_type").Value = .payment_type
            gr.Cells("amount").Value = .amount
            gr.Cells("create_id").Value = .create_id
            gr.Cells("create_date").Value = .create_date
            gr.Cells("payment_descr").Value = .payment_descr
            gr.Cells("create_name").Value = .create_name
            gr.Cells("invoice_type").Value = .invoice_type
            gr.Cells("invoice_no").Value = .invoice_no
            gr.Cells("bank_name").Value = .bank_name
            gr.Cells("refund_type").Value = .refund_type_name
        End With

        gr.Update()
        If paymentList Is Nothing Then
            paymentList = New List(Of ord010_payment)
        End If
        paymentList.Add(newPayment)

        'grdPayments.PerformAction(Infragistics.Win.UltraWinGrid.UltraGridAction.ExitEditMode)
        UpdateCommonOrderHeader()


        ordObj.is_approved = False
        lblApprovedStatus.Text = IIf(ordObj.is_approved, "[已]審核", "[未]審核")

        txtPayment.Value = 0
        txtInvoiceNo.Text = String.Empty
        dtpInvoiceDate.Value = DateTime.Today
        cbxInvoiceType.Value = 2

        btnAddPayment.Tag = Nothing
        btnAddPayment.Text = "新增"
        UltraToolbarsManager1.Tools("儲存並關閉").SharedProps.Enabled = True
        IsDataDirty = True
        cbxPaymentType.SelectedIndex = 0
    End Sub

    Private Sub btnRemvePayment_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRemvePayment.Click
        If grdPayments.ActiveRow IsNot Nothing Then
            grdPayments.ActiveRow.Delete()
        End If
    End Sub

    Sub UpdateCommonOrderHeader()
        Dim intTotal As Integer = ordObj.payable_amount
        Dim intPayment As Integer = 0
        intPayment = grdPayments.Rows.Where(Function(p) CType(p.Tag, ord010_payment).record_state <> enuRecordState.Deleted).Select(Function(p) Convert.ToInt32(p.Cells("amount").Value)).ToList().Sum()
        If intPayment >= intTotal Then
            ordObj.is_paidoff = True
        Else
            ordObj.is_paidoff = False
        End If
    End Sub

    Private Sub grdPayments_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdPayments.AfterSelectChange
        If orderHeader IsNot Nothing AndAlso orderHeader.is_closed Then
            btnRemvePayment.Enabled = False
        Else
            If grdPayments.ActiveRow IsNot Nothing Then
                btnRemvePayment.Enabled = True
            Else
                btnRemvePayment.Enabled = False
            End If
        End If
    End Sub

    Private Sub grdPayments_AfterRowsDeleted(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles grdPayments.AfterRowsDeleted
        btnAddPayment.Tag = Nothing
        btnAddPayment.Text = "新增"
        UltraToolbarsManager1.Tools("儲存並關閉").SharedProps.Enabled = True
        IsDataDirty = True
    End Sub

    Private Sub grdPayments_BeforeRowsDeleted(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs) Handles grdPayments.BeforeRowsDeleted
        e.DisplayPromptMsg = False

        If ordObj.is_closed Then
            Factory.ShowBalloonTip("此訂單已結案" & vbCrLf & "不可刪除")
            e.Cancel = True
            Exit Sub
        End If

        Dim is_reviewed As Boolean = False
        Dim is_approved As Boolean = False
        is_reviewed = CType(e.Rows(0).Tag, ord010_payment).is_reviewed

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
                Dim obj = paymentList.Where(Function(p) p.pkey = e.Rows(0).Cells("pkey").Value).FirstOrDefault
                If obj IsNot Nothing Then
                    obj.record_state = enuRecordState.Deleted
                End If
            Else
                e.Cancel = True
            End If
        End If
    End Sub

    ''' <summary>
    ''' 取得餘款
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function GetBalance() As Integer
        Dim salePrice As Integer = ordObj.payable_amount
        Dim paid As Integer = grdPayments.Rows.Select(Function(p) Convert.ToInt32(p.Cells("amount").Value)).ToList().Sum()
        Return salePrice - paid
    End Function

    Public Function GetPayment() As Integer
        Dim retVal As Integer = 0
        retVal = paymentList.Where(Function(p) p.record_state <> enuRecordState.Deleted).Select(Function(p) p.amount).ToList.Sum()
    End Function

    Private Sub txtPayment_AfterEnterEditMode(sender As Object, e As EventArgs) Handles txtPayment.AfterEnterEditMode
        txtPayment.SelectAll()
    End Sub

    Private Sub txtPayment_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtPayment.KeyDown
        If e.KeyCode = Keys.Enter Then
            btnAddPayment.PerformClick()
        End If
    End Sub

    Private Sub dteOrderDate_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dteOrderDate.ValueChanged

    End Sub

    Dim pb As frmLoadingData = My.Forms.frmLoadingData
    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuClose"

                Me.DialogResult = Windows.Forms.DialogResult.Cancel
            Case "儲存並關閉"
                Dim rs = OrderFactory.ValidateRefundItems(OrderItems, paymentList)
                If rs.IsSuccess Then
                    UpdateCommonOrderHeader()
                    If Not bwUpdate.IsBusy Then
                        pb.ShowLoadingBar("更新資料中 ...")
                        bwUpdate.RunWorkerAsync()
                    End If
                Else
                    MessageBox.Show(rs.message, "系統警告", MessageBoxButtons.OK)
                End If
            Case "足額收款分配攤平"
                Dim rs = BalanceFullSharedPayment()
                If rs.IsSuccess Then
                    Me.DialogResult = Windows.Forms.DialogResult.OK
                End If
        End Select
    End Sub

    'Function ValidateRefundItems() As Boolean
    '    Dim retval As Boolean = True

    '    Dim payment = paymentList.Where(Function(p) p.record_state <> enuRecordState.Deleted).ToList()
    '    Dim totalPayment = payment.Sum(Function(p) p.amount)
    '    Dim refundItems = payment.Where(Function(p) p.payment_type = "REFUND").ToList()
    '    If refundItems.Count > 0 Then
    '        Dim refundAmount As Integer = refundItems.Sum(Function(p) p.amount)
    '        Dim totalUsedCredit As Integer = 0
    '        If OrderItems IsNot Nothing Then
    '            For Each item In OrderItems
    '                Dim sharedPayment = item.shared_payment
    '                Dim available_use_qty = item.available_use_qty
    '                Dim therapy_used_qty = item.therapy_used_qty
    '                Dim therapy_balance = item.therapy_balance
    '                If available_use_qty > 0 Then
    '                    totalUsedCredit = totalUsedCredit + (sharedPayment * therapy_used_qty / available_use_qty)
    '                End If
    '            Next
    '            If totalPayment < totalUsedCredit Then
    '                If Not CurrentUser.instance.LoginInfo.HasPosition("會計") AndAlso
    '                    Not CurrentUser.instance.LoginInfo.HasPosition("系統管理員") Then
    '                    MessageBox.Show("退款金額大過目前訂單可退款金額" & vbCrLf & "請洽會計室協助退款項", "系統警告", MessageBoxButtons.OK)
    '                    retval = False
    '                End If
    '            End If
    '        End If
    '    End If


    '    Return retval
    'End Function

    Private Sub bwUpdate_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwUpdate.DoWork
        Dim rs = OrderFactory.UpdateOrder(ordObj)
        Try
            If rs.IsSuccess Then
                LogFactory.LogPaymentShadowTable(ordObj.order_num)
                rs = OrderFactory.UpdateOrderPayments(ordObj.order_num, paymentList)
                If Not rs.IsSuccess Then
                    Throw New Exception(rs.message)
                End If
            Else
                Throw New Exception(rs.message)
            End If
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        e.Result = rs
    End Sub

    Function BalanceFullSharedPayment() As ReturnStatus
        Dim rs As New ReturnStatus
        rs.IsSuccess = True
        Dim intBalance As Integer = UltraCalcManager1.GetCalcSettings(txtBalance).FormulaResult.Value
        If intBalance = 0 Then
            pb.ShowLoadingBar("已足額收款, 收款分配中...")
            rs = OrderFactory.補足未分配收款(ordObj.order_num)
            If Not rs.IsSuccess Then
                MessageBox.Show(rs.message, "警告:足額收款分配失敗", MessageBoxButtons.OK)
            End If
        End If
        Return rs
    End Function

    Private Sub bwUpdate_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwUpdate.RunWorkerCompleted
        BeginInvoke(New MethodInvoker(Sub()
                                          Try
                                              If e.Error Is Nothing Then
                                                  Dim rs As ReturnStatus = e.Result
                                                  If rs.IsSuccess Then
                                                      BalanceFullSharedPayment()

                                                      IsDataDirty = False
                                                      Me.DialogResult = Windows.Forms.DialogResult.OK
                                                  Else
                                                      Throw New Exception(rs.message)
                                                  End If
                                              Else
                                                  Throw New Exception(e.Error.Message)
                                              End If
                                          Catch ex As Exception
                                              pb.Hide()
                                              MessageBox.Show(ex.Message, "更新失敗", MessageBoxButtons.OK)
                                          Finally
                                              pb.Hide()
                                          End Try
                                      End Sub))
    End Sub

    Private Sub grdPayments_Paint(sender As Object, e As PaintEventArgs) Handles grdPayments.Paint
        UltraToolbarsManager1.Tools("足額收款分配攤平").SharedProps.Visible = False
        If Not IsDataDirty Then
            Dim balance = UltraCalcManager1.GetCalcSettings(txtBalance).FormulaResult
            If balance IsNot Nothing AndAlso Not balance.IsDBNull AndAlso Not balance.IsError AndAlso balance.Value = 0 Then
                UltraToolbarsManager1.Tools("足額收款分配攤平").SharedProps.Visible = True
            End If
        End If
    End Sub
End Class