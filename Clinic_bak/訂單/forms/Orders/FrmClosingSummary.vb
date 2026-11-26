Imports BeautyBase
Imports BeautyDAL
Imports Infragistics.Win.UltraWinDataSource

Public Class FrmClosingSummary

    Private _ordHeader As ord010
    Public Property ordHeader() As ord010
        Get
            Return _ordHeader
        End Get
        Set(ByVal value As ord010)
            _ordHeader = value
        End Set
    End Property

    Private _ordItem As List(Of ord010_item)
    Public Property ordItems() As List(Of ord010_item)
        Get
            Return _ordItem
        End Get
        Set(ByVal value As List(Of ord010_item))
            _ordItem = value
        End Set
    End Property

    Private _prodItem As List(Of ord020_item)
    Public Property prodItems() As List(Of ord020_item)
        Get
            Return _prodItem
        End Get
        Set(ByVal value As List(Of ord020_item))
            _prodItem = value
        End Set
    End Property

    Private _payments As List(Of ord010_payment)
    Public Property payments() As List(Of ord010_payment)
        Get
            Return _payments
        End Get
        Set(ByVal value As List(Of ord010_payment))
            _payments = value
        End Set
    End Property

    Private Sub FrmClosingSummary_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        InitLoad()
    End Sub

    Sub InitLoad()
        LoadHeader()
        LoadOrdItems()
        LoadProdItems()
        LoadPayments()
        ValidateRules()
    End Sub

    Sub LoadPayments()
        Dim order_num As String = ordHeader.order_num
        payments = BeautyBase.OrderFactory.GetOrderPaymentsByOrderNum(order_num)

        dsOrd010_payment.Rows.SetCount(payments.Count)
        For i As Integer = 0 To payments.Count - 1
            Dim drr = grdPayments.Rows(i)
            With drr
                .Tag = payments(i)
                .Cells("pkey").Value = payments(i).pkey
                .Cells("payment_descr").Value = payments(i).payment_descr
                .Cells("payment_type").Value = payments(i).payment_type
                .Cells("order_num").Value = payments(i).order_num
                .Cells("create_name").Value = payments(i).create_name
                .Cells("create_date").Value = payments(i).create_date
                .Cells("create_id").Value = payments(i).create_id
                .Cells("amount").Value = payments(i).amount
                .Update()
            End With
        Next
        Dim intPayment As Integer = payments.Select(Function(p) p.amount).ToList().Sum()
        grdPayments.Rows.Band.Header.Caption = String.Format("付款明細 [{0}]", intPayment.ToString("$#,##0"))
    End Sub

    Sub LoadHeader()
        txtOrderNum.Text = ordHeader.order_num
        txtCustName.Text = ordHeader.cust_name
        txtPayable.Text = Convert.ToInt32(ordHeader.payable_amount).ToString("$#,##0")
        txtPayable.Tag = ordHeader.payable_amount

        txtBalance.Text = ordHeader.balance.ToString("$#,##0")
        txtBalance.Tag = ordHeader.balance
        If ordHeader.is_force_closed Then
            txtCloseStatus.Text = "強制結案"
            btnCloseAdvise.Enabled = False
            btnCloseForce.Enabled = False
            btnUnclosed.Enabled = True
        ElseIf ordHeader.is_closed Then
            txtCloseStatus.Text = "已結案"
            btnCloseAdvise.Enabled = False
            btnCloseForce.Enabled = False
            btnUnclosed.Enabled = True
        Else
            txtCloseStatus.Text = "未結案"
            'btnCloseAdvise.Enabled = True
            btnCloseForce.Enabled = True
            btnUnclosed.Enabled = False
        End If
    End Sub

    Sub LoadOrdItems()
        Dim pkey As Guid = ordHeader.pkey
        ordItems = BeautyBase.OrderFactory.GetOrderItemsByOrderPkey(pkey)

        Dim lst = ordItems.Where(Function(p) Not p.parent_ckey.HasValue).ToList
        dsOrd010_items.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim dr = grdOrdItems.Rows(i)
            With dr
                .Tag = lst(i)
                .Cells("pkey").Value = lst(i).pkey
                .Cells("heal_detail_no").Value = lst(i).heal_detail_no
                .Cells("master_name").Value = lst(i).master_name
                .Cells("item_name").Value = lst(i).item_name
                .Cells("detail_name").Value = lst(i).detail_full_name
                .Cells("sale_method").Value = lst(i).sale_method
                .Cells("qty").Value = lst(i).qty
                .Cells("sale_count").Value = lst(i).sale_count
                .Cells("sale_price").Value = lst(i).sale_price
                .Cells("discount").Value = lst(i).discount
                .Cells("is_closed").Value = lst(i).is_closed
                Dim log_type = lst(i).log_type
                .Cells("btnLog").Tag = log_type
                .Update()
                If lst(i).ckey.HasValue Then
                    .Appearance.BackColor = GetCombinedTherapyColor()
                    Dim ckey As Guid = lst(i).ckey
                    Dim citemList = ordItems.Where(Function(p) p.parent_ckey.HasValue AndAlso p.parent_ckey = ckey).ToList
                    CType(dr.ListObject, UltraDataRow).GetChildRows("citems").Clear()
                    CType(dr.ListObject, UltraDataRow).GetChildRows("citems").SetCount(citemList.Count)
                    For j As Integer = 0 To citemList.Count - 1
                        Dim drr = dr.ChildBands("citems").Rows(j)
                        drr.Tag = citemList(j)
                        drr.Cells("parent_ckey").Value = citemList(j).parent_ckey
                        drr.Cells("pkey").Value = citemList(j).pkey
                        drr.Cells("ord_pkey").Value = citemList(j).ord_pkey
                        drr.Cells("heal_detail_no").Value = citemList(j).heal_detail_no
                        drr.Cells("detail_name").Value = citemList(j).detail_full_name
                        drr.Cells("sale_method").Value = citemList(j).sale_method
                        drr.Cells("original_sale_price").Value = citemList(j).original_sale_price
                        drr.Cells("original_discount").Value = citemList(j).original_discount
                        drr.Cells("qty").Value = citemList(j).qty
                        drr.Cells("sale_count").Value = citemList(j).sale_count
                        drr.Update()
                    Next
                Else
                    .Appearance.BackColor = Color.Transparent
                End If
            End With
        Next
    End Sub

    Sub LoadProdItems()
        Dim order_num As String = ordHeader.order_num
        prodItems = BeautyBase.OrderFactory.GetProdOrderItems(order_num)
        dsOrd020_items.Rows.SetCount(prodItems.Count)
        For i As Integer = 0 To prodItems.Count - 1
            Dim dr = grdProdItems.Rows(i)
            dr.Tag = prodItems(i)
            With prodItems(i)
                dr.Cells("pkey").Value = .pkey
                dr.Cells("orderP_num").Value = .orderP_num
                dr.Cells("prod_name").Value = .prod_name
                dr.Cells("prod_no").Value = .prod_no
                dr.Cells("prod_spec").Value = .prod_spec
                dr.Cells("prod_unit").Value = .prod_unit
                dr.Cells("qty").Value = .qty
                dr.Cells("unit_price").Value = .unit_price
                dr.Update()
            End With
        Next

        'ds_dr.GetChildRows("ord010_balance").SetCount(crows.Count)
        'For i As Integer = 0 To crows.Count - 1
        '    Dim drr = dr.ChildBands("ord010_balance").Rows(i)
        '    With drr 'dr.ChildBands("ord010_balance").Rows(i)
        '        .Tag = crows(i)
        '        .Cells("pkey").Value = crows(i).pkey
        '        .Cells("ord_pkey").Value = crows(i).ord_pkey
        '        .Cells("heal_detail_no").Value = crows(i).heal_detail_no
        '        .Cells("master_name").Value = crows(i).master_name
        '        .Cells("item_name").Value = crows(i).item_name
        '        .Cells("detail_name").Value = crows(i).detail_name
        '        .Cells("sale_count").Value = crows(i).sale_count

        '        .Cells("laser_count").Value = crows(i).laser_count
        '        .Cells("niddle_count").Value = crows(i).niddle_count
        '        .Cells("nursing_count").Value = crows(i).nursing_count

        '        .Cells("operate_count").Value = crows(i).operate_count
        '        .Cells("micro_count").Value = crows(i).micro_count

        '        .Update()
        '    End With
        'Next

    End Sub

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Me.DialogResult = Windows.Forms.DialogResult.Cancel
    End Sub

    Private Sub rbnComplete_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbnComplete.CheckedChanged
        If rbnComplete.Checked Then
            btnValidate3.Text = "通過"
            btnValidate3.Appearance.BackColor = Color.FromArgb(255, 153, 255, 153)
            ValidateRules()
        End If
    End Sub

    Private Sub rbnIncomplete_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbnIncomplete.CheckedChanged
        If rbnIncomplete.Checked Then
            btnValidate3.Text = "失敗"
            btnValidate3.Appearance.BackColor = Color.FromArgb(255, 255, 153, 153)
            ValidateRules()
        End If
    End Sub

    Sub ValidateRules()
        'Valiate 1
        Dim is_completed As Boolean = True
        For Each item In grdOrdItems.Rows
            Dim ordItem As ord010_item = item.Tag
            If Not (ordItem.is_closed <> Nothing AndAlso ordItem.is_closed) Then
                is_completed = False
            End If
        Next
        If is_completed Then
            btnValidate1.Text = "通過"
            btnValidate1.Appearance.BackColor = Color.FromArgb(255, 153, 255, 153)
        Else
            btnValidate1.Text = "失敗"
            btnValidate1.Appearance.BackColor = Color.FromArgb(255, 255, 153, 153)
        End If

        If btnValidate1.Text = "通過" AndAlso btnValidate2.Text = "通過" AndAlso btnValidate3.Text = "通過" Then
            btnCloseAdvise.Enabled = True
        Else
            btnCloseAdvise.Enabled = False
        End If

        'Valiate 2
        If txtBalance.Tag IsNot Nothing AndAlso txtBalance.Tag <= 0 Then
            btnValidate2.Text = "通過"
            btnValidate2.Appearance.BackColor = Color.FromArgb(255, 153, 255, 153)
        Else
            btnValidate2.Text = "失敗"
            btnValidate2.Appearance.BackColor = Color.FromArgb(255, 255, 153, 153)
        End If

    End Sub

    Private Sub grdOrdItems_ClickCellButton(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdOrdItems.ClickCellButton
        Select Case e.Cell.Column.Key
            Case "btnLog"
                Dim pkey As Guid = e.Cell.Row.Cells("pkey").Value
                Dim order_num As String = ordHeader.order_num
                Dim heal_detail_no As String = e.Cell.Row.Cells("heal_detail_no").Value
                Select Case e.Cell.Tag
                    Case "L"
                        Dim frm As New frmTherapyLaser
                        frm.pkey = pkey
                        frm.order_num = order_num
                        frm.heal_detail_no = heal_detail_no
                        If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
                            e.Cell.Row.Cells("is_closed").Value = frm.laserHeader.is_closed
                            CType(e.Cell.Row.Tag, ord010_item).is_closed = frm.laserHeader.is_closed
                            ValidateRules()
                        End If
                    Case "N"
                        Dim frm As New frmTherapyNiddle
                        frm.pkey = pkey
                        frm.order_num = order_num
                        frm.heal_detail_no = heal_detail_no
                        If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
                            e.Cell.Row.Cells("is_closed").Value = frm.niddleHeader.is_closed
                            CType(e.Cell.Row.Tag, ord010_item).is_closed = frm.niddleHeader.is_closed
                            ValidateRules()
                        End If
                    Case "M"
                        Dim cust_id = ordHeader.cust_id
                        Dim frm As frmTherapyMicroNew
                        frm = New frmTherapyMicroNew
                        frm.pkey = pkey
                        frm.order_num = order_num
                        frm.heal_detail_no = heal_detail_no
                        If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
                            e.Cell.Row.Cells("is_closed").Value = frm.microHeader.is_closed
                            CType(e.Cell.Row.Tag, ord010_item).is_closed = frm.microHeader.is_closed
                            ValidateRules()
                        End If
                    Case "D", "O"
                        Dim cust_id = ordHeader.cust_id
                        Dim frm As frmTherapyDisfat
                        If Not String.IsNullOrEmpty(cust_id) Then
                            frm = New frmTherapyDisfat(pkey, cust_id)
                        Else
                            frm = New frmTherapyDisfat
                        End If
                        frm.pkey = pkey
                        frm.order_num = order_num
                        frm.heal_detail_no = heal_detail_no
                        frm.log_type = e.Cell.Tag
                        If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
                            e.Cell.Row.Cells("is_closed").Value = frm.disfatObject.is_closed
                            CType(e.Cell.Row.Tag, ord010_item).is_closed = frm.disfatObject.is_closed
                            ValidateRules()
                        End If
                End Select
        End Select
    End Sub

    Private Sub btnCloseAdvise_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCloseAdvise.Click
        ordHeader.is_closed = True
        ordHeader.closed_date = DateTime.Now
        ordHeader.closed_emp_id = CurrentUser.instance.LoginInfo.emp_id

        Dim rs = OrderFactory.UpdateOrderStatus(ordHeader.order_num, True)
        If rs.IsSuccess Then
            Factory.ShowBalloonTip("訂單 [{0}] 已經 結案", ordHeader.order_num)
            Me.DialogResult = Windows.Forms.DialogResult.OK
        Else
            Factory.ShowBalloonTip(rs.message, "結案失敗")
        End If
    End Sub

    Private Sub btnCloseForce_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCloseForce.Click
        ordHeader.is_closed = True
        ordHeader.closed_date = DateTime.Now
        ordHeader.closed_emp_id = CurrentUser.instance.LoginInfo.emp_id

        ordHeader.is_force_closed = True
        ordHeader.force_closed_date = DateTime.Now
        ordHeader.force_closed_emp_id = CurrentUser.instance.LoginInfo.emp_id

        Dim rs = OrderFactory.UpdateOrderForceClose(ordHeader.order_num, True)
        If rs.IsSuccess Then
            Factory.ShowBalloonTip("訂單 [{0}] 已經 強制結案", ordHeader.order_num)
            Me.DialogResult = Windows.Forms.DialogResult.OK
        Else
            Factory.ShowBalloonTip(rs.message, "結案失敗")
        End If

    End Sub

    Private Sub btnUnclosed_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUnclosed.Click
        ordHeader.is_closed = False
        ordHeader.closed_date = Nothing
        ordHeader.closed_emp_id = Nothing

        ordHeader.is_force_closed = False
        ordHeader.force_closed_date = Nothing
        ordHeader.force_closed_emp_id = Nothing
        ordHeader.force_unclosed_emp_id = CurrentUser.instance.LoginInfo.emp_id
        ordHeader.force_unclosed_date = DateTime.Now

        Dim rs = OrderFactory.UpdateOrderUnClose(ordHeader)
        If rs.IsSuccess Then
            Factory.ShowBalloonTip("訂單 [{0}] 已經 變更為[未]結案", ordHeader.order_num)
            Me.DialogResult = Windows.Forms.DialogResult.OK
        Else
            Factory.ShowBalloonTip(rs.message, "變更未結案失敗")
        End If
    End Sub
End Class