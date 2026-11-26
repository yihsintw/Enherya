Imports Infragistics.Win.UltraWinToolbars
Imports Infragistics.Win
Imports BeautyDAL
Imports Infragistics.Win.UltraWinGrid
Imports BeautyBase
Imports System.ComponentModel

Public Class FrmAdd委託手術訂單

    Sub OnOrderUpdateCompleted(ByVal sender As Object, ByVal order_num As String)
        SearchOrders()
    End Sub

    Private _goToNextForm As String = Nothing
    Public Property GoToNextForm() As String
        Get
            Return _goToNextForm
        End Get
        Set(ByVal value As String)
            _goToNextForm = value
        End Set
    End Property

    Private Sub FrmAppointmentSearch_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        LoadInit()
    End Sub

    Sub LoadInit()
        UltraToolbarsManager1.Tools("新增委託訂單").SharedProps.Enabled = False
        If Not bwInitLoad.IsBusy Then
            pb.ShowLoadingBar()
            bwInitLoad.RunWorkerAsync()
        End If
    End Sub

    Sub LoadOrderStatus()

    End Sub

    Dim date_type As String = ""
    Dim dateFrom As Date = Nothing
    Dim dateEnd As Date = Nothing
    Dim pb As New frmLoadingData
    Dim searchOrderNum As String = ""
    Dim searchCustID As String = ""
    Dim searchCustName As String = ""
    Dim searchYr As Integer? = Nothing
    Dim searchMon As Integer? = Nothing
    Dim searchDateFrom As Date? = Nothing
    Dim searchDateEnd As Date? = Nothing
    Dim searchOrderDate As Boolean = False
    Dim OrderNum As String = ""
    Public Sub SearchOrders()
        OrderNum = txtSearchOrderNum.Text
        If String.IsNullOrEmpty(OrderNum) Then
            MessageBox.Show("需提供訂單號碼", "", MessageBoxButtons.OK)
            txtSearchOrderNum.Focus()
            Exit Sub
        End If

        If Not bwLoad.IsBusy Then
            pb.ShowLoadingBar()
            bwLoad.RunWorkerAsync()
        End If
    End Sub
    Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        SearchOrders()
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Sub LoadChildBands(ByVal dr As UltraGridRow)
        Dim pkey As Guid = dr.Cells("pkey").Value
        Dim orderno As String = dr.Cells("order_num").Value

        Dim crows = BeautyBase.OrderFactory.GetOrderItemsByOrderPkey(pkey)
        dsAudit.Rows(dr.Index).GetChildRows("ord010_items").SetCount(crows.Count)
        For i As Integer = 0 To crows.Count - 1
            With dr.ChildBands("ord010_items").Rows(i)
                .Tag = crows(i)
                .Cells("heal_detail_no").Value = crows(i).heal_detail_no
                .Cells("master_name").Value = crows(i).master_name
                .Cells("item_name").Value = crows(i).item_name
                .Cells("detail_name").Value = crows(i).detail_name
                .Cells("sale_method").Value = crows(i).sale_method
                .Cells("qty").Value = crows(i).qty
                .Cells("sale_count").Value = crows(i).sale_count
                .Cells("sale_price").Value = crows(i).sale_price
                .Cells("discount").Value = crows(i).discount
                .Cells("additional_items").Value = crows(i).additional_items
                .Update()
            End With
        Next

        dsAudit.Rows(dr.Index).GetChildRows("ord010_balance").SetCount(crows.Count)
        For i As Integer = 0 To crows.Count - 1
            With dr.ChildBands("ord010_balance").Rows(i)
                .Tag = crows(i)
                .Cells("pkey").Value = crows(i).pkey
                .Cells("ord_pkey").Value = crows(i).ord_pkey
                .Cells("heal_detail_no").Value = crows(i).heal_detail_no
                .Cells("master_name").Value = crows(i).master_name
                .Cells("item_name").Value = crows(i).item_name
                .Cells("detail_name").Value = crows(i).detail_name
                .Cells("sale_count").Value = crows(i).sale_count

                .Cells("laser_count").Value = crows(i).laser_count
                .Cells("niddle_count").Value = crows(i).niddle_count
                .Cells("nursing_count").Value = crows(i).nursing_count

                .Cells("operate_count").Value = crows(i).operate_count
                .Cells("micro_count").Value = crows(i).micro_count

                .Update()
            End With
        Next

        Dim qryProdItems = BeautyBase.OrderFactory.GetProdOrderItems(orderno)
        dsAudit.Rows(dr.Index).GetChildRows("ord020_items").SetCount(qryProdItems.Count)
        For i As Integer = 0 To qryProdItems.Count - 1
            Dim drC = dr.ChildBands("ord020_items").Rows(i)
            drC.Tag = qryProdItems(i)
            With qryProdItems(i)
                drC.Cells("pkey").Value = .pkey
                drC.Cells("orderP_num").Value = .orderP_num
                drC.Cells("prod_name").Value = .prod_name
                drC.Cells("prod_no").Value = .prod_no
                drC.Cells("prod_spec").Value = .prod_spec
                drC.Cells("prod_unit").Value = .prod_unit
                drC.Cells("qty").Value = .qty
                drC.Cells("unit_price").Value = .unit_price
                'drC.Cells("pkey_claimed").Value = item.pkey_claimed

                drC.Update()
            End With
        Next

        Dim qryPayments = BeautyBase.OrderFactory.GetOrderPaymentsByOrderNum(orderno)
        dsAudit.Rows(dr.Index).GetChildRows("ord010_payment").SetCount(qryPayments.Count)
        For i As Integer = 0 To qryPayments.Count - 1
            With dr.ChildBands("ord010_payment").Rows(i)
                .Tag = qryPayments(i)
                .Cells("pkey").Value = qryPayments(i).pkey
                .Cells("payment_descr").Value = qryPayments(i).payment_descr
                .Cells("payment_type").Value = qryPayments(i).payment_type
                .Cells("order_num").Value = qryPayments(i).order_num
                .Cells("create_name").Value = qryPayments(i).create_name.ToString("yyyy年MM月dd日")
                .Cells("create_date").Value = qryPayments(i).create_date
                .Cells("create_id").Value = qryPayments(i).create_id
                .Cells("amount").Value = qryPayments(i).amount
                .Cells("bank_name").Value = qryPayments(i).bank_name
                .Update()
            End With
        Next
    End Sub

    Private Sub grdResult_AfterRowExpanded(sender As Object, e As RowEventArgs)

    End Sub

    Private Sub grdResult_AfterSelectChange(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs)

    End Sub
    Private Sub grdResult_BeforeRowExpanded(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CancelableRowEventArgs)
        Dim gr = e.Row
        Dim ordObj As ord010 = gr.Tag
        Dim order_num As String = ordObj.order_num
        pb.ShowLoadingBar()
        bwUpdate.RunWorkerAsync(gr)

        'LoadChildBands(e.Row)
        'Dim pkey As Guid = e.Row.Cells("pkey").Value
        'Dim crows = BeautyBase.OrderFactory.GetOrderItemsByOrderPkey(pkey)
        'UltraDataSource1.Rows(e.Row.Index).GetChildRows("ord010_items").SetCount(crows.Count)
        'For i As Integer = 0 To crows.Count - 1
        '    e.Row.ChildBands(0).Rows(i).Cells("heal_detail_no").Value = crows(i).heal_detail_no
        '    e.Row.ChildBands(0).Rows(i).Cells("master_name").Value = crows(i).master_name
        '    e.Row.ChildBands(0).Rows(i).Cells("item_name").Value = crows(i).item_name
        '    e.Row.ChildBands(0).Rows(i).Cells("detail_name").Value = crows(i).detail_name
        '    e.Row.ChildBands(0).Rows(i).Cells("sale_method").Value = crows(i).sale_method
        '    e.Row.ChildBands(0).Rows(i).Cells("qty").Value = crows(i).qty
        '    e.Row.ChildBands(0).Rows(i).Cells("sale_count").Value = crows(i).sale_count
        '    e.Row.ChildBands(0).Rows(i).Cells("sale_price").Value = crows(i).sale_price
        '    e.Row.ChildBands(0).Rows(i).Cells("discount").Value = crows(i).discount
        '    e.Row.ChildBands(0).Rows(i).Cells("additional_items").Value = crows(i).additional_items
        'Next

        'UltraDataSource1.Rows(e.Row.Index).GetChildRows("ord010_balance").SetCount(crows.Count)
        'For i As Integer = 0 To crows.Count - 1
        '    e.Row.ChildBands("ord010_balance").Rows(i).Cells("pkey").Value = crows(i).pkey
        '    e.Row.ChildBands("ord010_balance").Rows(i).Cells("ord_pkey").Value = crows(i).ord_pkey
        '    e.Row.ChildBands("ord010_balance").Rows(i).Cells("heal_detail_no").Value = crows(i).heal_detail_no
        '    e.Row.ChildBands("ord010_balance").Rows(i).Cells("master_name").Value = crows(i).master_name
        '    e.Row.ChildBands("ord010_balance").Rows(i).Cells("item_name").Value = crows(i).item_name
        '    e.Row.ChildBands("ord010_balance").Rows(i).Cells("detail_name").Value = crows(i).detail_name
        '    e.Row.ChildBands("ord010_balance").Rows(i).Cells("sale_count").Value = crows(i).sale_count

        '    e.Row.ChildBands("ord010_balance").Rows(i).Cells("laser_count").Value = crows(i).laser_count
        '    e.Row.ChildBands("ord010_balance").Rows(i).Cells("niddle_count").Value = crows(i).niddle_count
        '    e.Row.ChildBands("ord010_balance").Rows(i).Cells("nursing_count").Value = crows(i).nursing_count
        'Next

        'Dim orderno As String = e.Row.Cells("order_num").Value
        'Dim qryPayments = BeautyBase.OrderFactory.GetOrderPaymentsByOrderNum(orderno)
        'UltraDataSource1.Rows(e.Row.Index).GetChildRows("ord010_payment").SetCount(qryPayments.Count)
        'For i As Integer = 0 To qryPayments.Count - 1
        '    e.Row.ChildBands("ord010_payment").Rows(i).Cells("pkey").Value = qryPayments(i).pkey
        '    e.Row.ChildBands("ord010_payment").Rows(i).Cells("payment_descr").Value = qryPayments(i).payment_descr
        '    e.Row.ChildBands("ord010_payment").Rows(i).Cells("payment_type").Value = qryPayments(i).payment_type
        '    e.Row.ChildBands("ord010_payment").Rows(i).Cells("order_num").Value = qryPayments(i).order_num
        '    e.Row.ChildBands("ord010_payment").Rows(i).Cells("create_name").Value = qryPayments(i).create_name
        '    e.Row.ChildBands("ord010_payment").Rows(i).Cells("create_date").Value = qryPayments(i).create_date
        '    e.Row.ChildBands("ord010_payment").Rows(i).Cells("create_id").Value = qryPayments(i).create_id
        '    e.Row.ChildBands("ord010_payment").Rows(i).Cells("amount").Value = qryPayments(i).amount
        'Next
    End Sub

    Private Sub grdResult_AfterRowActivate(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub grdResult_DoubleClickRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs)
        If e.Row.Band.ParentBand Is Nothing Then
            Dim frm As New Frm訂單審核明細 ' FrmOrderConfirmSheet
            frm.ordHeader = e.Row.Tag
            If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
                btnSearch.PerformClick()
                'Dim ord = frm.ordHeader
                'e.Row.Tag = ord
                'With e.Row
                '    .Cells("is_approved").Value = ord.is_approved
                '    .Cells("comm_type").Value = ord.comm_type
                '    If ord.perc_comm.HasValue Then
                '        .Cells("perc_comm").Value = ord.perc_comm
                '    End If
                '    If ord.commission.HasValue Then
                '        .Cells("commission").Value = ord.commission
                '    End If
                '    .Cells("auditor").Value = ord.auditor
                '    If ord.audit_date.HasValue Then
                '        .Cells("audit_date").Value = ord.audit_date.Value.ToString("yyyy/MM/dd HH:mm:ss")
                '    End If
                'End With

            End If
        Else
        End If
    End Sub

    Private Sub grdResult_ClickCellButton(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs)
        If e.Cell.Row.Band.ParentBand Is Nothing Then
            Select Case e.Cell.Column.Key
                Case "btnStatus"
                    Dim oldValue As Boolean = e.Cell.Row.Cells("is_approved").Value
                    Dim newValue As Boolean = Not oldValue

                    'Dim is_closed As Boolean = e.Cell.Row.GetCellValue("is_closed")
                    'Dim order_num As String = e.Cell.Row.GetCellValue("order_num")
                    'Dim is_paid As Boolean = e.Cell.Row.GetCellValue("is_paidoff")
                    'Dim intBalance As Integer = 0
                    'Dim msg As String = ""
                    'If Not is_closed Then
                    '    intBalance = IIf(e.Cell.Row.GetCellValue("balance") Is DBNull.Value, 0, e.Cell.Row.GetCellValue("balance"))
                    '    If Not is_paid Then
                    '        msg = String.Format("此訂單尚有" & vbCrLf & "未付清餘額 {0}", intBalance.ToString("$#,##0"))
                    '    End If
                    '    intBalance = 0
                    '    For Each item In e.Cell.Row.ChildBands("ord010_balance").Rows
                    '        If (item.GetCellValue("sale_count") - (item.GetCellValue("laser_count") + item.GetCellValue("niddle_count") + item.GetCellValue("nursing_count"))) > 0 Then
                    '            intBalance += (item.GetCellValue("sale_count") - (item.GetCellValue("laser_count") + item.GetCellValue("niddle_count") + item.GetCellValue("nursing_count")))
                    '        End If
                    '    Next

                    '    If intBalance > 0 Then
                    '        If String.IsNullOrEmpty(msg) Then
                    '            msg = String.Format("此訂單尚有" & vbCrLf & "剩餘診療次數 {0} 次", intBalance.ToString())
                    '        Else
                    '            msg &= vbCrLf & String.Format("剩餘診療次數 {0} 次", intBalance.ToString())
                    '        End If
                    '    End If

                    '    If String.IsNullOrEmpty(msg) Then
                    '        msg = String.Format("確定將此訂單 [{0}]" & vbCrLf & "變更為[已結案] ?", order_num)
                    '    Else
                    '        msg &= vbCrLf & vbCrLf & String.Format("確定將此訂單 [{0}]" & vbCrLf & "變更為[已結案] ?", order_num)
                    '    End If
                    '    If MessageBox.Show(msg, "狀態變更警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.OK Then

                    '        Dim rs = BeautyBase.OrderFactory.UpdateOrderStatus(order_num, True)
                    '        If rs.IsSuccess Then
                    '            e.Cell.Row.Cells("is_closed").Value = True
                    '            e.Cell.ButtonAppearance.ForeColor = Color.FromArgb(255, 128, 128, 128)
                    '        End If
                    '    End If
                    'Else
                    '    If MessageBox.Show(String.Format("確定將此訂單 [{0}]" & vbCrLf & "變更為[未結案] ?", order_num), "狀態變更警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.OK Then

                    '        Dim rs = BeautyBase.OrderFactory.UpdateOrderStatus(order_num, False)
                    '        If rs.IsSuccess Then
                    '            e.Cell.Row.Cells("is_closed").Value = False
                    '            e.Cell.ButtonAppearance.ForeColor = Color.Black
                    '        End If
                    '    End If
                    'End If
            End Select
        ElseIf e.Cell.Row.Band.ParentBand IsNot Nothing Then
            Dim pkey As Guid = e.Cell.Row.Cells("pkey").Value
            Dim heal_detail_no As String = e.Cell.Row.Cells("heal_detail_no").Value
            Dim order_num As String = ""
            If e.Cell.Row.ParentRow IsNot Nothing Then
                order_num = e.Cell.Row.ParentRow.Cells("order_num").Value
            End If

            Select Case e.Cell.Column.Key
                Case "laser_count"
                    Dim frm As New frmTherapyLaser
                    frm.pkey = pkey
                    frm.order_num = order_num
                    frm.heal_detail_no = heal_detail_no
                    If frm.ShowDialog = Windows.Forms.DialogResult.OK Then

                    End If
                    Dim dic As Dictionary(Of String, Integer) = BeautyBase.Treatment.instance.GetTherapyCount(pkey)
                    e.Cell.Value = dic("laser")
                Case "niddle_count"
                    Dim frm As New frmTherapyNiddle
                    frm.pkey = pkey
                    frm.order_num = order_num
                    frm.heal_detail_no = heal_detail_no
                    If frm.ShowDialog = Windows.Forms.DialogResult.OK Then

                    End If
                    Dim dic As Dictionary(Of String, Integer) = BeautyBase.Treatment.instance.GetTherapyCount(pkey)
                    e.Cell.Value = dic("niddle")
                Case "nursing_count"
                    Dim frm As New frmTherapyNursing
                    frm.pkey = pkey
                    frm.order_num = order_num
                    frm.heal_detail_no = heal_detail_no
                    If frm.ShowDialog = Windows.Forms.DialogResult.OK Then

                    End If
                    Dim dic As Dictionary(Of String, Integer) = BeautyBase.Treatment.instance.GetTherapyCount(pkey)
                    e.Cell.Value = dic("nursing")
            End Select
        End If

    End Sub

    Private Sub grdResult_InitializeRow(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.InitializeRowEventArgs)
        If e.Row.ParentRow Is Nothing Then
            If e.Row.GetCellValue("is_closed") IsNot DBNull.Value AndAlso e.Row.GetCellValue("is_closed") Then
                e.Row.Cells("btnStatus").ButtonAppearance.ForeColor = Color.FromArgb(255, 128, 128, 128)
            Else
                e.Row.Cells("btnStatus").ButtonAppearance.ForeColor = Color.Black
            End If
        End If
    End Sub


    Private Sub btnCustSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Dim OrderList As New List(Of ord010)
    Dim OrderSheet As ord010
    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        OrderSheet = OrderFactory.GetOrderByOrderNum(OrderNum)
        If OrderSheet IsNot Nothing Then
            Dim orderPkey = OrderSheet.pkey
            OrderItems = OrderFactory.GetOrderItemsByOrderPkey(orderPkey)
            ProdItems = OrderFactory.GetProdOrderItems(OrderNum)
            orderPayments = OrderFactory.GetOrderPaymentsByOrderNum(OrderNum)
        End If
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(New MethodInvoker(Sub()
                                          pb.Hide()
                                          UltraToolbarsManager1.Tools("新增委託訂單").SharedProps.Enabled = True
                                          If OrderSheet Is Nothing Then
                                              UltraToolbarsManager1.Tools("新增委託訂單").SharedProps.Enabled = False
                                              MessageBox.Show("訂單號碼不存在!!")
                                              txtSearchOrderNum.Focus()
                                              txtSearchOrderNum.SelectAll()
                                              Exit Sub
                                          End If

                                          txtCustName.Text = OrderSheet.cust_name
                                          If OrderSheet.payable_amount.HasValue Then
                                              txtOrderPrice.Text = OrderSheet.payable_amount.Value.ToString("#,##0")
                                          Else
                                              txtOrderPrice.Text = String.Empty
                                          End If

                                          txtCreateUser.Text = OrderSheet.create_name
                                          txtCreateDate.Text = OrderSheet.create_date.ToString("yyyy年MM月dd日 HH:mm")

                                          txtOrderNum.Text = OrderSheet.order_num
                                          txtTransferOutOrderNum.Text = OrderSheet.TransferOutOrderNum & ""
                                          If OrderSheet.TransferOutOrderNumCreateDate.HasValue Then
                                              txtTransferOutCreateDate.Text = OrderSheet.TransferOutOrderNumCreateDate.Value.ToString("yyyy年MM月dd日 HH:mm")
                                          Else
                                              txtTransferOutCreateDate.Text = String.Empty
                                          End If

                                          cboTransferredStore.Value = OrderSheet.transfer_store & ""

                                          cboTransferredStore.Enabled = True
                                          If OrderSheet.TransferOut.HasValue Then
                                              If OrderSheet.TransferOut.Value Then
                                                  cboTransferredStore.Enabled = False
                                                  UltraToolbarsManager1.Tools("新增委託訂單").SharedProps.Enabled = False
                                              End If
                                          End If

                                          txtSearchOrderNum.Text = String.Empty

                                          LoadHealItems()

                                          If OrderSheet.is_transferred.HasValue Then
                                              If OrderSheet.is_transferred.Value Then
                                                  cboTransferredStore.Enabled = False
                                                  UltraToolbarsManager1.Tools("新增委託訂單").SharedProps.Enabled = False
                                                  MessageBox.Show("此訂單為轉入訂單, 不可再轉出", "系統警告", MessageBoxButtons.OK)
                                              End If
                                          End If

                                          If Not hasTreatmentItem Then
                                              UltraToolbarsManager1.Tools("新增委託訂單").SharedProps.Enabled = False
                                              Factory.ShowBalloonTip("此訂單無任何手術項目")
                                          End If
                                      End Sub))
    End Sub
    Public Property NewOrderTransferSheet As OrderTransferSheet = Nothing
    Private Sub bwUpdate_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwUpdate.DoWork
        'Dim gr As UltraGridRow = e.Argument
        'Dim ordObj As ord010 = gr.Tag
        'Dim order_num As String = ordObj.order_num
        'Dim lst = OrderFactory.GetPaymentByOrderNum(order_num)
        'Dim dic As New Dictionary(Of String, Object)
        'dic.Add("lst", lst)
        'dic.Add("gr", gr)
        'e.Result = dic

        Dim rs As New ReturnStatus With {.IsSuccess = True}
        rs = OrderTransferFactory.Instance.AddOrderTransferSheet(NewOrderTransferSheet)
        e.Result = rs
    End Sub

    Private Sub bwLoadSubItem_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwUpdate.RunWorkerCompleted
        BeginInvoke(New MethodInvoker(Sub()
                                          'Dim dic As Dictionary(Of String, Object) = e.Result
                                          'Dim gr As UltraGridRow = dic("gr")
                                          'Dim paymentLst As List(Of ord010_payment) = dic("lst")
                                          'Dim dr As UltraDataRow = gr.ListObject
                                          'dr.GetChildRows("ordPayment").Clear()
                                          'dr.GetChildRows("ordPayment").SetCount(paymentLst.Count)
                                          'For j As Integer = 0 To paymentLst.Count - 1
                                          '    Dim grr = gr.ChildBands("ordPayment").Rows(j)
                                          '    Dim drr As UltraDataRow = grr.ListObject
                                          '    drr.Tag = paymentLst(j)
                                          '    With grr
                                          '        .Tag = paymentLst(j)
                                          '        .Cells("pkey").Value = paymentLst(j).pkey
                                          '        .Cells("order_num").Value = paymentLst(j).order_num
                                          '        If paymentLst(j).amount.HasValue AndAlso paymentLst(j).amount < 0 Then
                                          '            .Cells("spayment_type").Value = paymentLst(j).refund_type_name
                                          '        Else
                                          '            .Cells("spayment_type").Value = paymentLst(j).payment_descr
                                          '        End If

                                          '        .Cells("amount").Value = paymentLst(j).amount
                                          '        .Cells("invoice_type").Value = paymentLst(j).invoice_type
                                          '        .Cells("invoice_no").Value = paymentLst(j).invoice_no
                                          '        .Cells("bank_name").Value = paymentLst(j).bank_name
                                          '        If paymentLst(j).create_date.HasValue Then
                                          '            .Cells("create_date").Value = paymentLst(j).create_date.Value.ToString("yyyy/MM/dd")
                                          '        End If
                                          '        .Cells("is_reviewed").Value = paymentLst(j).is_reviewed
                                          '        .Update()
                                          '    End With
                                          'Next

                                          pb.Hide()

                                          If e.Error Is Nothing Then
                                              Dim rs As ReturnStatus = e.Result
                                              Me.DialogResult = DialogResult.OK
                                          Else
                                              MessageBox.Show(e.Error.Message, "系統錯誤", MessageBoxButtons.OK)
                                          End If

                                      End Sub))
    End Sub

    Private Sub grdResult_Paint(sender As Object, e As PaintEventArgs)

    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub chkOrderDate_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub UltraToolbarsManager1_ToolClick_1(sender As Object, e As ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "關閉", "取消"
                DialogResult = DialogResult.Cancel
                Me.Close()
            Case "新增委託訂單"
                grdItems.PerformAction(UltraGridAction.ExitEditMode)
                If Not ValidateCheckBeforeAdd() Then
                    Exit Sub
                End If

                Dim fromTransfererId = SysInfo.CompanyInfo.store_id
                Dim fromTransfererName = SysInfo.CompanyInfo.store_name
                Dim transferredStoreName As String = cboTransferredStore.Value
                Dim toTransfereeId As Integer
                If transferredStoreName.Contains("台北") Then
                    toTransfereeId = 1
                ElseIf transferredStoreName.Contains("高雄") Then
                    toTransfereeId = 2
                ElseIf transferredStoreName.Contains("台南") Then
                    toTransfereeId = 3
                End If

                Dim toTransfereeName = cboTransferredStore.Text
                Dim svrDate = Factory.ServerDateTime
                If Not bwUpdate.IsBusy Then
                    NewOrderTransferSheet = New OrderTransferSheet()
                    With NewOrderTransferSheet
                        .pkey = Guid.NewGuid
                        .OrderNum = OrderSheet.order_num
                        .OrderPrice = OrderSheet.payable_amount
                        .OrderDate = OrderSheet.create_date
                        .OrderCreateUser = OrderSheet.create_name
                        .CustId = OrderSheet.cust_id
                        .CustName = OrderSheet.cust_name
                        .CreateUser = CurrentUser.instance.LoginInfo.emp_name
                        .CreateDate = svrDate
                        .FromTransfererId = fromTransfererId
                        .FromTransfererName = fromTransfererName
                        .ToTransfereeId = toTransfereeId
                        .ToTransfereeName = toTransfereeName

                        .CancelRequest = False
                        .AcceptCancelRequest = False
                    End With

                    pb.ShowLoadingBar("新增...")
                    bwUpdate.RunWorkerAsync()
                End If
        End Select
    End Sub

    Function ValidateCheckBeforeAdd() As Boolean
        Dim retVal As Boolean = True
        Dim controlName As String = ""
        Try
            Dim companyName As String = cboTransferredStore.Value
            Dim isChecked As Boolean = False
            Dim masterNos As String() = {"01", "02"}

            If Not OrderSheet.is_transferred.HasValue Then
                OrderSheet.is_transferred = False
            End If

            If String.IsNullOrEmpty(txtOrderNum.Text) Then
                controlName = "txtOrderNum"
                Throw New Exception("必須先載入訂單")
            ElseIf String.IsNullOrEmpty(companyName) Then
                controlName = "cboTransferredStore"
                Throw New Exception("必須指定委託診所")
            ElseIf OrderSheet.is_transferred Then
                controlName = ""
                Throw New Exception("此訂單己經是委託控管訂單" & vbCrLf & "不得再新增")
            ElseIf OrderSheet.is_transferred Then
                Throw New Exception("受委託訂單不得再委託給其它診所")
            ElseIf OrderSheet.balance > 0 Then
                Throw New Exception("訂單收款必須收足額 方可委託")
            ElseIf Not OrderItems.Where(Function(p) masterNos.Contains(p.heal_detail_no.Substring(0, 2))).Any Then
                Throw New Exception("訂單必須包含手術療程項目 方可委託")
            ElseIf OrderItems.Where(Function(p) p.record_count > 0).Any Then
                Throw New Exception("委託訂單不得有任何療程記錄 方可委託")
            ElseIf orderPayments.Where(Function(p) Not p.is_approved).Any Then
                Throw New Exception("委託訂單收款必須全入帳 方可委託")
                'ElseIf orderPayments.Where(Function(p) Not p.payment_type.Contains("AGENCY") AndAlso
                '                           Not p.is_approved).Any Then
                '    Throw New Exception("委託訂單不得有任何療程記錄 方可委託")
            End If


        Catch ex As Exception
            MessageBox.Show(ex.Message, "系統警告", MessageBoxButtons.OK)
            Select Case controlName
                Case "txtOrderNum"
                    txtOrderNum.Focus()
                Case "cboTransferredStore"
                    cboTransferredStore.Focus()
                Case "grdItems"

            End Select
            retVal = False
        End Try
        Return retVal
    End Function

    Dim TransferStores As New List(Of LookupString)
    Private Sub bwInitLoad_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwInitLoad.DoWork
        TransferStores = LookupFactory.GetTransferredStores
    End Sub

    Private Sub bwInitLoad_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwInitLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim companyID = SysInfo.CompanyInfo.store_id
                        Dim selItem As LookupString = Nothing
                        If companyID.HasValue Then
                            Select Case companyID.Value
                                Case 1
                                    selItem = TransferStores.FirstOrDefault(Function(p) p.descr.Contains("台北"))
                                Case 2
                                    selItem = TransferStores.FirstOrDefault(Function(p) p.descr.Contains("高雄"))
                                Case 3
                                    selItem = TransferStores.FirstOrDefault(Function(p) p.descr.Contains("台南"))
                            End Select
                        End If
                        If selItem IsNot Nothing Then
                            TransferStores.Remove(selItem)
                        End If

                        cboTransferredStore.DataSource = TransferStores
                        cboTransferredStore.DisplayMember = "descr"
                        cboTransferredStore.ValueMember = "code"
                        cboTransferredStore.SelectedIndex = 0
                        cboTransferredStore.Enabled = True
                    End Sub)
    End Sub

    Private Sub FrmAdd委託手術訂單_KeyUp(sender As Object, e As KeyEventArgs) Handles MyBase.KeyUp
        Select Case e.KeyCode
            Case Keys.Escape
                Me.DialogResult = DialogResult.Cancel
                Me.Close()
        End Select
    End Sub

    Dim hasTreatmentItem As Boolean = False
    Sub LoadHealItems()
        dsHealItems.Rows.Clear()
        Dim lst = OrderItems.Where(Function(p) Not p.parent_pkey.HasValue AndAlso p.RecordState <> BaseBeauty.enuRecordState.Deleted).OrderBy(Function(p) p.parent_pkey).ToList()
        Dim eventlst = OrderItems.Where(Function(p) p.parent_pkey.HasValue AndAlso p.RecordState <> BaseBeauty.enuRecordState.Deleted).OrderBy(Function(p) p.parent_pkey).ToList()
        Dim eventlst_p = ProdItems.Where(Function(p) p.parent_pkey.HasValue AndAlso p.RecordState <> BaseBeauty.enuRecordState.Deleted).OrderBy(Function(p) p.parent_pkey).ToList()
        dsHealItems.Rows.SetCount(lst.Count)

        hasTreatmentItem = False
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

                If Not .TransferOut.HasValue Then
                    .TransferOut = False
                End If
                If Not .TransferIn.HasValue Then
                    .TransferIn = False
                End If
                gr.Cells("TransferOut").Value = .TransferOut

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
                'If .parent_ckey.HasValue Then
                '    gr.Cells("parent_ckey").Value = .parent_ckey
                'End If
                If .defined_price.HasValue Then
                    gr.Cells("defined_price").Value = .defined_price
                End If
                gr.Cells("unit").Value = .unit

                Dim healNo As String = (.heal_detail_no & "").Substring(0, 2)
                Select Case healNo
                    Case "01", "02"
                        gr.Cells("TransferOut").Hidden = False
                        hasTreatmentItem = True
                    Case Else
                        gr.Cells("TransferOut").Hidden = True
                End Select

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
                        If Not dcc.TransferOut.HasValue Then
                            dcc.TransferOut = False
                        End If
                        dr_vc.SetCellValue("TransferOut", dcc.TransferOut)

                        healNo = (dcc.heal_detail_no & "").Substring(0, 2)
                        Select Case healNo
                            Case "01", "02"
                                gr_vc.Cells("TransferOut").Hidden = False
                                hasTreatmentItem = True
                            Case Else
                                gr_vc.Cells("TransferOut").Hidden = True
                        End Select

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

    Private Sub FrmAdd委託手術訂單_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        OrderItems = Nothing
        bwInitLoad = Nothing
        bwLoad = Nothing
        bwUpdate = Nothing
    End Sub

    Private Sub grdItems_AfterCellUpdate(sender As Object, e As CellEventArgs)
        Dim dc As ord010_item = e.Cell.Row.Tag
        Select Case e.Cell.Column.Key
            Case "TransferOut"
                dc.TransferOut = e.Cell.Value
        End Select
    End Sub

End Class