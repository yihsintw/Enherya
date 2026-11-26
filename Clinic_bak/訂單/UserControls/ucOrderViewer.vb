Imports BeautyBase
Imports BeautyDAL
Imports Infragistics.Win.CalcEngine
Imports Infragistics.Win.UltraWinCalcManager
Imports Infragistics.Win.UltraWinGrid
Imports Infragistics.Win.UltraWinDataSource


Public Class ucOrderViewer
    Dim custObj As BeautyDAL.customer
    Delegate Sub deleConfirm(ByVal ord_no As String)
    Event OnConfirm As deleConfirm

    Sub LoadInit()
        If CurrentCustomer.instance.CustInfo IsNot Nothing Then
            custObj = CurrentCustomer.instance.CustInfo.instance
            If custObj IsNot Nothing Then
                lblCustName.Text = custObj.cust_name
            End If
        End If

        If String.IsNullOrEmpty(orderHeader.order_num) Then
            'btnConfirm.Text = "訂單確認並列印簽名"
        Else
            'btnConfirm.Text = "列印訂單"
            lblOrdNo.Text = orderHeader.order_num
        End If

        'cbxPaymentType.DataSource = LookupFactory.GetPaymentType
        'cbxPaymentType.DisplayMember = "description"
        'cbxPaymentType.ValueMember = "payment_type"
        'cbxPaymentType.SelectedIndex = 0
        'cbxInvoiceType.Value = 2

        LoadGrdItems()

        BindControls()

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
        grdPayments.Update()

        LoadBanksInfo()
    End Sub

    Sub LoadBanksInfo()
        'Dim Banklst = Factory.GetBanksInfo()
        'Dim lst = (From bk In Banklst Select bk.display_name, bk.route_num).Distinct().ToList()
        'cbxBankName.DisplayMember = "display_name"
        'cbxBankName.ValueMember = "route_num"
        'cbxBankName.DataSource = lst
    End Sub

    Sub BindControls()
        If orderHeader IsNot Nothing Then
            If orderHeader.photoshot_compare = True Then
                rbnPhoto.Checked = True
            ElseIf orderHeader.photoshot_compare = False Then
                rbnNoPhoto.Checked = True
            End If

            If orderHeader.phone_afterservice = True Then
                rbnYesService.Checked = True
            ElseIf orderHeader.phone_afterservice = False Then
                rbnNoService.Checked = True
            End If

            txtCommentNoService.Text = orderHeader.comment_noservice
            txtMemo.Text = orderHeader.memo

            If orderHeader.create_date = Nothing Then
                dtpOrderDate.Value = DateTime.Today
            Else
                dtpOrderDate.Value = orderHeader.create_date
            End If

            If String.IsNullOrEmpty(orderHeader.create_id) Then
                txtCreateID.Text = CurrentUser.instance.LoginInfo.emp_name
                txtCreateID.Tag = CurrentUser.instance.LoginInfo.emp_id
            Else
                txtCreateID.Text = orderHeader.create_name
                txtCreateID.Tag = orderHeader.create_id
            End If

        End If
    End Sub
    Sub LoadGrdItems()

        LoadHealItems()
        LoadBodyItems()

        'UltraDataSource1.Rows.SetCount(orderItems.Count)
        'UltraDataSource1.Rows.SetCount(0)
        'For i As Integer = 0 To orderItems.Count - 1
        '    Dim dr As UltraGridRow = grdItems.Rows.Band.AddNew()  'grdItems.Rows(i) '.Band.AddNew
        '    dr.Tag = orderItems(i)
        '    With orderItems(i)
        '        dr.Cells("pkey").Value = .pkey
        '        dr.Cells("ord_pkey").Value = .ord_pkey
        '        dr.Cells("heal_detail_no").Value = .heal_detail_no
        '        dr.Cells("master_name").Value = .master_name
        '        dr.Cells("item_name").Value = .item_name
        '        dr.Cells("detail_name").Value = .detail_name
        '        dr.Cells("sale_method").Value = .sale_method
        '        dr.Cells("sale_count").Value = .sale_count
        '        dr.Cells("sale_price").Value = .sale_price
        '        dr.Cells("method_code").Value = .method_code
        '        dr.Cells("discount").Value = .discount
        '        dr.Cells("qty").Value = .qty
        '        dr.Cells("sale_type").Value = .sale_type
        '        If .defined_price.HasValue Then
        '            dr.Cells("defined_price").Value = .defined_price
        '        End If

        '        dr.Cells("photo_track").Value = .photo_track
        '    End With
        '    dr.Update()

        'Next
        'dsBodyItems.Rows.SetCount(0)
        'For i As Integer = 0 To prodItems.Count - 1
        '    If prodItems(i).is_deleted Then
        '        Continue For
        '    End If

        '    Dim dr As UltraGridRow = grdProdList.Rows.Band.AddNew()  'grdItems.Rows(i) '.Band.AddNew
        '    dr.Tag = prodItems(i)
        '    With prodItems(i)
        '        dr.Cells("pkey").Value = .pkey
        '        dr.Cells("orderP_num").Value = .orderP_num
        '        dr.Cells("prod_no").Value = .prod_no
        '        dr.Cells("prod_name").Value = .prod_name
        '        dr.Cells("prod_spec").Value = .prod_spec
        '        dr.Cells("prod_unit").Value = .prod_unit
        '        dr.Cells("qty").Value = .qty
        '        dr.Cells("unit_price").Value = .unit_price
        '        dr.Cells("img_id").Value = .img_id
        '        dr.Cells("is_claimed").Value = .is_claimed
        '        dr.Cells("price_type").Value = .price_type
        '        dr.Cells("sale_type").Value = .sale_type
        '        If .defined_price.HasValue Then
        '            dr.Cells("defined_price").Value = .defined_price
        '        End If

        '    End With
        '    dr.Update()
        'Next

        'grdItems.DataSource = (From itm In orderItems Select itm).ToList
        'Dim intTotalPrice As Integer = (From itm In orderItems Select (itm.sale_price - itm.discount)).Sum()
        'lblTotalPrice.Text = intTotalPrice '.ToString("$#,##0")
        'lblTotalPrice.Tag = intTotalPrice
        'txtBalance.Text = lblTotalPrice.Text - txtPaidAmount.Text


        If String.IsNullOrEmpty(orderHeader.order_num) Then
            grdItems.DisplayLayout.Override.AllowDelete = Infragistics.Win.DefaultableBoolean.True
        Else
            grdItems.DisplayLayout.Override.AllowDelete = Infragistics.Win.DefaultableBoolean.False
        End If
    End Sub

    Sub LoadBodyItems()
        dsBodyItems.Rows.Clear()
        dsBodyItems.Rows.SetCount(prodItems.Count)
        For i As Integer = 0 To prodItems.Count - 1
            If prodItems(i).is_deleted Then
                Continue For
            End If

            Dim dr As UltraGridRow = grdProdList.Rows(i) '.Band.AddNew()  'grdItems.Rows(i) '.Band.AddNew
            dr.Tag = prodItems(i)
            With prodItems(i)
                dr.Cells("pkey").Value = .pkey
                dr.Cells("orderP_num").Value = .orderP_num
                dr.Cells("prod_no").Value = .prod_no
                dr.Cells("prod_name").Value = .prod_name
                dr.Cells("prod_spec").Value = .prod_spec
                dr.Cells("prod_unit").Value = .prod_unit
                dr.Cells("qty").Value = .qty
                dr.Cells("unit_price").Value = .unit_price
                dr.Cells("img_id").Value = .img_id
                dr.Cells("is_claimed").Value = .is_claimed
                dr.Cells("price_type").Value = .price_type
                dr.Cells("sale_type").Value = .sale_type
                If .defined_price.HasValue Then
                    dr.Cells("defined_price").Value = .defined_price
                End If
            End With
            dr.Update()
        Next
    End Sub

    Sub LoadHealItems()
        dsHealItems.Rows.Clear()
        Dim lst = orderItems.Where(Function(p) Not p.parent_ckey.HasValue).ToList()
        dsHealItems.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim dr As UltraGridRow = grdItems.Rows(i) '.Band.AddNew
            dr.Tag = lst(i)
            With lst(i)
                dr.Cells("pkey").Value = .pkey
                dr.Cells("ord_pkey").Value = .ord_pkey
                dr.Cells("heal_detail_no").Value = .heal_detail_no
                dr.Cells("master_name").Value = .master_name
                dr.Cells("item_name").Value = .item_name
                dr.Cells("detail_name").Value = .detail_full_name ' .detail_name
                dr.Cells("sale_method").Value = .sale_method
                dr.Cells("sale_count").Value = .sale_count
                dr.Cells("sale_price").Value = .sale_price
                dr.Cells("method_code").Value = .method_code
                dr.Cells("discount").Value = .discount
                If .qty.HasValue Then
                    dr.Cells("qty").Value = .qty
                End If
                dr.Cells("sale_type").Value = .sale_type
                If .defined_price.HasValue Then
                    dr.Cells("defined_price").Value = .defined_price
                End If

                dr.Cells("photo_track").Value = .photo_track
                If .ckey.HasValue Then
                    dr.Cells("ckey").Value = .ckey
                    dr.Appearance.BackColor = GetCombinedTherapyColor()
                Else
                    dr.Appearance.BackColor = Drawing.Color.Transparent
                End If
                If .parent_ckey.HasValue Then
                    dr.Cells("parent_ckey").Value = .parent_ckey
                End If
            End With
            dr.ExpansionIndicator = ShowExpansionIndicator.CheckOnDisplay

            dr.Update()
            If lst(i).ckey.HasValue Then
                Dim citemList = orderItems.Where(Function(p) p.parent_ckey.HasValue).ToList()
                CType(dr.ListObject, UltraDataRow).GetChildRows("citems").SetCount(citemList.Count)
                For j As Integer = 0 To citemList.Count - 1
                    Dim drr = dr.ChildBands("citems").Rows(j)
                    drr.Tag = citemList(j)
                    drr.Cells("pkey").Value = citemList(j).pkey
                    drr.Cells("parent_ckey").Value = citemList(j).parent_ckey
                    drr.Cells("ord_pkey").Value = citemList(j).ord_pkey
                    drr.Cells("method_code").Value = citemList(j).method_code
                    drr.Cells("sale_method").Value = citemList(j).sale_method
                    drr.Cells("heal_detail_no").Value = citemList(j).heal_detail_no
                    drr.Cells("qty").Value = citemList(j).qty
                    drr.Cells("sale_count").Value = citemList(j).sale_count
                    drr.Cells("detail_name").Value = citemList(j).detail_full_name
                    drr.Cells("original_sale_price").Value = citemList(j).original_sale_price
                    drr.Cells("original_discount").Value = citemList(j).original_discount
                    drr.Cells("total_price").Value = citemList(j).original_sale_price - citemList(j).original_discount
                    drr.Update()
                Next
            End If
        Next
    End Sub

    Private Sub ucTreatmentSuggest_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        LoadInit()
        Me.ScrollControlIntoView(lblTitle)

        If orderHeader IsNot Nothing AndAlso orderHeader.is_closed Then
            'btnRemvePayment.Enabled = False
            'btnAddPayment.Enabled = False
            'btnItemAdd.Enabled = False

            txtMemo.Enabled = False
            'grdPayments.Rows.Band.Override.AllowDelete = Infragistics.Win.DefaultableBoolean.False
            'btnPhotoTrack.Enabled = False
            Panel2.Enabled = False
            Panel4.Enabled = False
        End If

        'If orderHeader IsNot Nothing AndAlso Not String.IsNullOrEmpty(orderHeader.order_num) Then
        '    dtpOrderDate.Enabled = False
        '    'btnCreateID.Enabled = False
        '    'btnCustSelect.Enabled = False
        'Else
        '    dtpOrderDate.Enabled = True
        '    btnCreateID.Enabled = True
        '    btnCustSelect.Enabled = True
        'End If

        Dim calcSettings As CalcSettings
        calcSettings = UltraCalcManager1.GetCalcSettings(lblTotalPrice)
        calcSettings.Alias = "Payable"
        calcSettings.PropertyName = "Text"
        calcSettings.Formula = "sum( [//grdItems/Band 0/TotalPrice] ) + sum( [//grdProdList/ord020_items/balance] )"

        Dim calcSettings1 As CalcSettings
        calcSettings1 = UltraCalcManager1.GetCalcSettings(txtPaidAmount)
        calcSettings1.Alias = "PaidAmount"
        calcSettings1.PropertyName = "Text"
        calcSettings1.Formula = "sum( [//grdPayments/Band 0/amount] )"

        Dim calcSettings2 As CalcSettings
        calcSettings2 = UltraCalcManager1.GetCalcSettings(txtBalance)
        calcSettings2.Alias = "Balance"
        calcSettings2.PropertyName = "Text"
        calcSettings2.Formula = "[//Payable]-[//PaidAmount]"
    End Sub

    Sub UpdateCommonOrderHeader()
        orderHeader.photoshot_compare = rbnPhoto.Checked
        orderHeader.phone_afterservice = rbnYesService.Checked
        orderHeader.comment_noservice = txtCommentNoService.Value
        orderHeader.memo = txtMemo.Value
        Dim intTotal As Integer = lblTotalPrice.Text
        Dim intPayment As Integer = 0
        intPayment = (From p In orderPayments Where p.record_state <> enuRecordState.Deleted Select p.amount).Sum()
        If intPayment >= intTotal Then
            orderHeader.is_paidoff = True
        Else
            orderHeader.is_paidoff = False
        End If

        orderHeader.payable_amount = lblTotalPrice.Text

    End Sub

    Public Sub UpdateOrder()
        Dim strOrdNo As String = ""
        Try
            UpdateCommonOrderHeader()

            strOrdNo = lblOrdNo.Text
            If String.IsNullOrEmpty(strOrdNo) Then
                Try
                    strOrdNo = Factory.GetNextNum("ORD")
                    orderHeader.order_num = strOrdNo
                    orderHeader.cust_id = CurrentCustomer.instance.CustInfo.instance.cust_id
                    orderHeader.cust_name = CurrentCustomer.instance.CustInfo.instance.cust_name

                    orderHeader.is_closed = False
                    orderHeader.create_date = dtpOrderDate.Value
                    orderHeader.create_id = txtCreateID.Tag
                    Dim rs As ReturnStatus = OrderFactory.UpdateOrder(orderHeader)
                    If rs.IsSuccess Then
                        rs = OrderFactory.UpdateOrderItems(orderItems)
                        If rs.IsSuccess Then
                            Dim itm As ord020_item
                            Dim itms As New List(Of ord020_item)
                            grdProdList.PerformAction(UltraGridAction.ExitEditMode)
                            For Each item In prodItems
                                itm = New ord020_item
                                itm.pkey = item.pkey
                                item.orderP_num = strOrdNo
                                itm.orderP_num = item.orderP_num
                                itm.prod_no = item.prod_no
                                itm.prod_name = item.prod_name
                                itm.prod_spec = item.prod_spec
                                itm.prod_unit = item.prod_unit
                                itm.qty = item.qty
                                itm.unit_price = item.unit_price
                                itm.price_type = item.price_type
                                itm.is_claimed = item.is_claimed
                                itm.is_deleted = item.is_deleted
                                If item.pkey_claimed.HasValue Then
                                    itm.pkey_claimed = item.pkey_claimed
                                End If
                                'If itm.is_claimed Then
                                '    'item.Cells("is_claimed1").Activation = Activation.Disabled
                                'End If
                                itms.Add(itm)
                            Next

                            rs = OrderFactory.UpdateOrder020Items(strOrdNo, itms)
                            If rs.IsSuccess Then
                                prodItems = itms 'OrderFactory.GetProdOrderItems(strOrdNo)
                                For Each obj In prodItems.Where(Function(p) p.is_deleted)
                                    prodItems.Remove(obj)
                                Next

                                Factory.ShowBalloonTip(String.Format("產生訂單號碼 [{0}]", strOrdNo))
                                'btnConfirm.Text = "列印訂單"
                                lblOrdNo.Text = strOrdNo
                                'grdItems.DisplayLayout.Override.AllowDelete = Infragistics.Win.DefaultableBoolean.False
                            Else
                                Throw New Exception(rs.message)
                            End If

                        Else
                            Throw New Exception(rs.message)
                        End If


                        If orderPayments Is Nothing Then
                            orderPayments = New List(Of ord010_payment)
                        End If

                        orderPayments.Clear()
                        Dim orderPayment As ord010_payment
                        Dim dcs = Factory.GetDataColumns(Factory.ConnStr, "ord010_payment")
                        For Each item In grdPayments.Rows
                            CType(item.Tag, ord010_payment).order_num = strOrdNo
                            orderPayment = Factory.CloneProperties(Of ord010_payment)(dcs, item.Tag)
                            orderPayments.Add(orderPayment)
                        Next

                        rs = OrderFactory.UpdateOrderPayments(strOrdNo, orderPayments)
                        If rs.IsSuccess Then
                            'grdPayments.DisplayLayout.Override.AllowDelete = Infragistics.Win.DefaultableBoolean.False
                        Else
                            Throw New Exception(rs.message)
                        End If

                        LoadGrdItems()
                        RaiseEvent OnConfirm(strOrdNo)
                        dtpOrderDate.Enabled = False
                        'btnCreateID.Enabled = False
                    Else
                        Throw New Exception(rs.message)
                    End If
                Catch ex As Exception
                    Factory.ShowBalloonTip(ex.Message, "訂單產生失敗")
                End Try
            Else
                Try
                    Dim rs As ReturnStatus = OrderFactory.UpdateOrder(orderHeader)
                    If rs.IsSuccess Then
                        rs = OrderFactory.UpdateOrderItems(orderItems)
                        If Not rs.IsSuccess Then
                            Throw New Exception("訂單明細更新失敗" & vbCrLf & rs.message)
                        End If

                        Dim itm As ord020_item
                        Dim itms As New List(Of ord020_item)
                        grdProdList.PerformAction(UltraGridAction.ExitEditMode)
                        For Each item In prodItems
                            itm = New ord020_item
                            itm.pkey = item.pkey
                            itm.orderP_num = item.orderP_num
                            itm.prod_no = item.prod_no
                            itm.prod_name = item.prod_name
                            itm.prod_spec = item.prod_spec
                            itm.prod_unit = item.prod_unit
                            itm.qty = item.qty
                            itm.unit_price = item.unit_price
                            itm.price_type = item.price_type
                            itm.sale_type = item.sale_type
                            itm.is_claimed = item.is_claimed
                            itm.is_deleted = item.is_deleted
                            If item.pkey_claimed.HasValue Then
                                itm.pkey_claimed = item.pkey_claimed
                            End If
                            itms.Add(itm)
                        Next

                        rs = OrderFactory.UpdateOrder020Items(strOrdNo, itms)
                        prodItems = itms
                        For Each obj In prodItems.Where(Function(p) p.is_deleted)
                            prodItems.Remove(obj)
                        Next

                        For Each item In orderPayments
                            item.order_num = strOrdNo
                        Next

                        If orderPayments Is Nothing Then
                            orderPayments = New List(Of ord010_payment)
                        End If
                        Dim ordPayment As ord010_payment
                        orderPayments.Clear()
                        Dim dcs = Factory.GetDataColumns(Factory.ConnStr, "ord010_payment")
                        For Each item In grdPayments.Rows
                            ordPayment = Factory.CloneProperties(Of ord010_payment)(dcs, item.Tag)
                            orderPayments.Add(ordPayment)
                        Next
                        rs = OrderFactory.UpdateOrderPayments(strOrdNo, orderPayments)
                        If rs.IsSuccess Then
                            'grdPayments.DisplayLayout.Override.AllowDelete = Infragistics.Win.DefaultableBoolean.False
                            LoadGrdItems()
                        Else
                            Throw New Exception(rs.message)
                        End If
                        RaiseEvent OnConfirm(strOrdNo)
                    Else
                        Throw New Exception("訂單更新失敗" & vbCrLf & rs.message)
                    End If
                Catch ex As Exception
                    Factory.ShowBalloonTip(ex.Message, "訂單更新失敗")
                End Try
            End If
        Catch ex As Exception
            Factory.ShowBalloonTip(ex.Message)
        End Try
    End Sub
    Private Sub btnConfirm_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If custObj Is Nothing Then
            BeautyBase.Factory.ShowBalloonTip("確認訂單前" & vbCrLf & "請先指定目前客戶", "系統提示")
            Exit Sub
        End If
        UpdateOrder()
        '列印訂單
        Dim frm As New ReportViewer(lblOrdNo.Text, ReportViewer.enuFormName.OrderAgreement)
        frm.ShowDialog()
    End Sub

    Private Sub grdItems_BeforeRowsDeleted(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs) Handles grdItems.BeforeRowsDeleted
        DeleteCurrentRow()
        e.Cancel = True
    End Sub

    Sub DeleteCurrentRow()
        Dim pkey As Guid = grdItems.ActiveRow.Cells("pkey").Value
        Dim obj = orderItems.Where(Function(p) p.pkey = pkey).FirstOrDefault
        If obj IsNot Nothing Then
            If MessageBox.Show(String.Format("確定移除此筆項目 [{0}]?" & vbCrLf & vbCrLf & "類別:{1}" & vbCrLf & "細項:{2}" & vbCrLf & "部位:{3}", obj.heal_detail_no, obj.master_name, obj.item_name, obj.detail_name), "移除警告", MessageBoxButtons.OKCancel) = DialogResult.OK Then
                orderItems.Remove(obj)
                'grdItems.DataSource = (From itm In orderItems Select itm).ToList()

                'Dim intTotalPrice As Integer = (From itm In orderItems Select (itm.sale_price - itm.discount)).Sum()
                'lblTotalPrice.Text = intTotalPrice.ToString("$#,##0")
                LoadGrdItems()

                If orderItems.Count > 0 Then
                    grdItems.Rows(0).Selected = True
                End If
            End If
        End If
    End Sub

    Private Sub rbnNoService_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbnNoService.Click
        If rbnNoService.Checked Then
            txtCommentNoService.Visible = True
        Else
            txtCommentNoService.Visible = False
        End If
    End Sub

    Private Sub UltraCalcManager1_FormatValue(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinCalcManager.FormatValueEventArgs) Handles UltraCalcManager1.FormatValue
        If e.Control Is txtBalance Then
            'e.Value = Integer.Parse(e.Value).ToString("$#,##0")
        ElseIf e.Control Is txtPaidAmount Then
            'If e.Value Is Nothing Then
            '    e.Value = 0
            'End If
            'e.Value = Integer.Parse(e.Value).ToString("$#,##0")
        End If

    End Sub

    Private Sub rbnYesService_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbnYesService.Click
        If rbnYesService.Checked Then
            txtCommentNoService.Visible = False
        End If
    End Sub

    Private Sub lblTotalPrice_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lblTotalPrice.Click

    End Sub

    Private Sub btnAddPayment_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'If String.IsNullOrEmpty(txtPayment.Value) Then
        '    Factory.ShowBalloonTip("付款金額不可空白")
        '    Exit Sub
        'ElseIf Not IsNumeric(txtPayment.Value) Then
        '    Factory.ShowBalloonTip("付款金額不可填入非數字文字")
        '    Exit Sub
        'End If
        'Dim newPayment As ord010_payment = Nothing
        'If btnAddPayment.Tag IsNot Nothing Then
        '    newPayment = CType(btnAddPayment.Tag, UltraGridRow).Tag
        '    newPayment.record_state = BeautyDAL.enuRecordState.Modified
        'Else
        '    newPayment = New ord010_payment
        '    newPayment.record_state = BeautyDAL.enuRecordState.Inserted

        '    newPayment.pkey = Guid.NewGuid
        '    newPayment.order_num = orderHeader.order_num
        'End If
        'newPayment.payment_type = cbxPaymentType.Value
        'newPayment.payment_descr = cbxPaymentType.Text

        'If newPayment.payment_type = "CREDIT" Then
        '    Dim route_num As String = ""
        '    route_num = cbxBankName.Value & ""
        '    If Not String.IsNullOrEmpty(route_num) Then
        '        newPayment.route_num = route_num
        '        Dim bank_name As String = cbxBankName.Text
        '        bank_name = IIf(bank_name.Split(" ").Count > 1, bank_name.Split(" ")(0), bank_name)
        '        newPayment.bank_name = bank_name
        '    End If
        'End If

        'newPayment.amount = Convert.ToInt32(txtPayment.Value)
        'newPayment.create_date = dtpInvoiceDate.Value
        'newPayment.create_id = CurrentUser.instance.LoginInfo.emp_id
        'newPayment.create_name = CurrentUser.instance.LoginInfo.emp_name
        'newPayment.invoice_type = cbxInvoiceType.Value
        'newPayment.invoice_no = txtInvoiceNo.Value
        'If btnAddPayment.Tag IsNot Nothing Then
        '    Dim dr = btnAddPayment.Tag
        '    dr.Tag = newPayment
        '    With newPayment
        '        dr.Cells("payment_type").Value = .payment_type
        '        dr.Cells("amount").Value = .amount
        '        dr.Cells("create_id").Value = .create_id
        '        dr.Cells("create_date").Value = .create_date
        '        dr.Cells("payment_descr").Value = .payment_descr
        '        dr.Cells("create_name").Value = .create_name
        '        dr.Cells("invoice_type").Value = .invoice_type
        '        dr.Cells("invoice_no").Value = .invoice_no
        '        dr.Cells("bank_name").Value = .bank_name


        '    End With
        '    dr.Update()
        '    Dim obj = orderPayments.Where(Function(p) p.pkey = newPayment.pkey).FirstOrDefault
        '    If obj IsNot Nothing Then
        '        orderPayments.Remove(obj)
        '    End If
        '    orderPayments.Add(newPayment)
        '    Dim rs = OrderFactory.UpdateOrderPayments(newPayment.order_num, orderPayments)
        '    If Not rs.IsSuccess Then
        '        Factory.ShowBalloonTip(rs.message, "修改付款明細失敗")
        '    End If
        'Else
        '    Dim dr = grdPayments.Rows.Band.AddNew()
        '    dr.Tag = newPayment
        '    With newPayment
        '        dr.Cells("pkey").Value = newPayment.pkey
        '        dr.Cells("order_num").Value = newPayment.order_num
        '        dr.Cells("payment_type").Value = .payment_type
        '        dr.Cells("amount").Value = .amount
        '        dr.Cells("create_id").Value = .create_id
        '        dr.Cells("create_date").Value = .create_date
        '        dr.Cells("payment_descr").Value = .payment_descr
        '        dr.Cells("create_name").Value = .create_name
        '        dr.Cells("invoice_type").Value = .invoice_type
        '        dr.Cells("invoice_no").Value = .invoice_no
        '        dr.Cells("bank_name").Value = .bank_name
        '    End With
        '    'grdPayments.Update()
        '    dr.Update()
        '    'grdPayments.PerformAction(Infragistics.Win.UltraWinGrid.UltraGridAction.ExitEditMode)
        '    If Not String.IsNullOrEmpty(orderHeader.order_num) Then
        '        Dim strOrdNo As String = orderHeader.order_num
        '        Dim rs As New ReturnStatus
        '        UpdateCommonOrderHeader()
        '        rs = OrderFactory.UpdateOrder(orderHeader)
        '        If rs.IsSuccess Then
        '            orderPayments.Add(newPayment)
        '            rs = OrderFactory.UpdateOrderPayments(strOrdNo, orderPayments)
        '            If rs.IsSuccess Then
        '                For Each item In orderPayments
        '                    item.record_state = enuRecordState.None
        '                Next
        '            Else
        '                orderPayments.Remove(newPayment)
        '                dr.Delete(False)
        '                Factory.ShowBalloonTip(rs.message, "新增付款明細失敗")
        '            End If
        '        Else
        '            Factory.ShowBalloonTip(rs.message, "修改訂單表頭失敗")
        '        End If
        '    End If
        'End If

        'txtPayment.Value = 0
        'txtInvoiceNo.Text = String.Empty
        'dtpInvoiceDate.Value = DateTime.Today
        'cbxInvoiceType.Value = 2


        'btnAddPayment.Tag = Nothing
        'btnAddPayment.Text = "新增"

        ''Dim intPaidAmount As Integer = (From p In orderPayments Select p.amount).Sum
        ''txtPaidAmount.Text = intPaidAmount
    End Sub

    Private Sub txtPayment_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs)
        'If e.KeyCode = Keys.Enter Then
        '    btnAddPayment.PerformClick()
        'End If
    End Sub

    Private Sub grdPayments_AfterRowsDeleted(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdPayments.AfterRowsDeleted
        'btnAddPayment.Tag = Nothing
        'btnAddPayment.Text = "新增"
    End Sub

    Private Sub grdPayments_BeforeRowsDeleted(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs) Handles grdPayments.BeforeRowsDeleted
        e.DisplayPromptMsg = False

        If orderHeader IsNot Nothing AndAlso orderHeader.is_closed Then
            Factory.ShowBalloonTip("此訂單已結案" & vbCrLf & "不可刪除")
            e.Cancel = True
            Exit Sub
        End If

        Dim is_reviewed As Boolean = False
        is_reviewed = CType(e.Rows(0).Tag, ord010_payment).is_reviewed

        If is_reviewed Then
            Factory.ShowBalloonTip("此付款記錄已審核" & vbCrLf & "不可刪除")
            e.Cancel = True
            Exit Sub
        Else
            If MessageBox.Show("確定移除此筆支付款項?", "移除警告", MessageBoxButtons.OKCancel) = DialogResult.OK Then
                Dim obj = orderPayments.Where(Function(p) p.pkey = e.Rows(0).Cells("pkey").Value).FirstOrDefault
                If obj IsNot Nothing Then
                    obj.record_state = enuRecordState.Deleted
                    If Not String.IsNullOrEmpty(orderHeader.order_num) Then
                        Dim rs As New ReturnStatus
                        UpdateCommonOrderHeader()
                        rs = OrderFactory.UpdateOrder(orderHeader)
                        If rs.IsSuccess Then
                            rs = OrderFactory.DeleteOrderPayment(obj)
                            If rs.IsSuccess Then
                                orderPayments.Remove(obj)
                            Else
                                Factory.ShowBalloonTip(rs.message, "移除失敗")
                            End If
                        Else
                            Factory.ShowBalloonTip(rs.message, "訂單表頭更新失敗")
                        End If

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
        Dim intBalance As Integer
        If IsNumeric(txtBalance.Text) Then
            intBalance = Convert.ToInt32(txtBalance.Text)
            If intBalance <= 0 Then
                cbxIsPaidOff.Checked = True
            Else
                cbxIsPaidOff.Checked = False
            End If
        End If
    End Sub

    Private Sub btnPhoto_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If custObj Is Nothing Then
            Factory.ShowBalloonTip("請先指定客戶")
            Exit Sub
        End If
        Dim frm As New frmCustPhotoLibrary
        frm.custObj = custObj
        frm.orderHeader = orderHeader
        frm.ShowDialog()
    End Sub

    'Private Sub rbnPhoto_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbnPhoto.CheckedChanged
    '    If rbnPhoto.Checked Then
    '        orderHeader.photoshot_compare = True
    '        btnPhotoTrack.Enabled = True
    '    End If
    'End Sub

    'Private Sub rbnNoPhoto_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbnNoPhoto.CheckedChanged
    '    If rbnNoPhoto.Checked Then
    '        orderHeader.photoshot_compare = False
    '        btnPhotoTrack.Enabled = False
    '    End If

    'End Sub

    Public Sub New()

        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub

    Private Sub rbnYesService_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbnYesService.CheckedChanged
        If rbnYesService.Checked Then
            orderHeader.phone_afterservice = True
        End If
    End Sub

    Private Sub rbnNoService_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbnNoService.CheckedChanged
        If rbnNoService.Checked Then
            orderHeader.phone_afterservice = False
            txtCommentNoService.Visible = True
        End If
    End Sub

    Private Sub txtCommentNoService_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtCommentNoService.ValueChanged
        orderHeader.comment_noservice = txtCommentNoService.Text
    End Sub

    Private Sub txtMemo_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtMemo.ValueChanged
        If orderHeader IsNot Nothing Then
            orderHeader.memo = txtMemo.Value
        End If
    End Sub

    'Private Sub grdPayments_AfterRowActivate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles grdPayments.AfterRowActivate
    '    If orderHeader IsNot Nothing AndAlso orderHeader.is_closed <> True Then
    '        If grdPayments.ActiveRow IsNot Nothing Then
    '            btnRemvePayment.Enabled = True
    '        Else
    '            btnRemvePayment.Enabled = False
    '        End If
    '    End If
    'End Sub

    Private Sub btnRemvePayment_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If grdPayments.ActiveRow IsNot Nothing Then
            grdPayments.ActiveRow.Delete()
        End If
    End Sub

    'Private Sub txtPayment_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
    '    txtPayment.SelectAll()
    'End Sub

    Private Sub grdPayments_DoubleClickRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles grdPayments.DoubleClickRow
        Dim obj As ord010_payment = e.Row.Tag

        If orderHeader IsNot Nothing AndAlso orderHeader.is_closed Then
            Factory.ShowBalloonTip("此訂單已結案" & vbCrLf & "不能修改")
            Exit Sub
        ElseIf obj.is_reviewed Then
            Factory.ShowBalloonTip("此付款記錄已審核" & vbCrLf & "不能修改")
            Exit Sub
        Else
            'cbxInvoiceType.Value = obj.invoice_type
            'txtInvoiceNo.Value = obj.invoice_no
            'cbxPaymentType.Value = obj.payment_type
            'txtPayment.Text = obj.amount
            'dtpInvoiceDate.Value = obj.create_date
            'If cbxPaymentType.Value = "CREDIT" Then
            '    pnlBankInfo.Visible = True
            'End If
            'If Not String.IsNullOrEmpty(obj.route_num & "") Then
            '    cbxBankName.Value = obj.route_num
            'End If

            'btnAddPayment.Tag = e.Row
            'btnAddPayment.Text = "修改"
        End If
    End Sub

    Private Sub dtpOrderDate_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dtpOrderDate.ValueChanged
        'orderHeader.create_date = dtpOrderDate.Value

    End Sub

    Private Sub btnItemAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim frm As New frmInvStockSearch
        frm.PriceMode = frmInvStockSearch.enuPriceMode.Member
        frm.SearchType = frmInvStockSearch.enuSearchType.BodyItems

        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            Dim orderItemObj = frm.orderObj
            Dim isExisted As Boolean = False
            Dim dr As UltraGridRow = Nothing

            If dr Is Nothing Then
                dr = grdProdList.Rows.Band.AddNew
                dr.Cells("pkey").Value = Guid.NewGuid
                dr.Cells("orderP_num").Value = orderHeader.order_num
                dr.Cells("prod_no").Value = orderItemObj.prod_no
                dr.Cells("prod_name").Value = orderItemObj.prod_name
                dr.Cells("prod_spec").Value = orderItemObj.prod_spec
                dr.Cells("prod_unit").Value = orderItemObj.prod_unit
                dr.Cells("qty").Value = orderItemObj.qty
                dr.Cells("unit_price").Value = orderItemObj.unit_price
                dr.Cells("img_id").Value = orderItemObj.img_id
                dr.Cells("is_claimed").Value = True
                dr.Cells("price_type").Value = orderItemObj.price_type
                dr.Cells("sale_type").Value = orderItemObj.sale_type
                dr.Update()
            End If

            Dim qryItem = prodItems.Where(Function(p) p.prod_no = orderItemObj.prod_no AndAlso Not p.is_deleted).FirstOrDefault
            'If qryItem IsNot Nothing Then
            '    qryItem.qty = dr.Cells("qty").Value
            '    qryItem.unit_price = dr.Cells("unit_price").Value
            'Else

            qryItem = New ord020_item
            prodItems.Add(qryItem)
            With qryItem
                .pkey = dr.Cells("pkey").Value
                .orderP_num = dr.Cells("orderP_num").Value
                .prod_no = dr.Cells("prod_no").Value
                .prod_name = dr.Cells("prod_name").Value
                .prod_spec = dr.Cells("prod_spec").Value
                .prod_unit = dr.Cells("prod_unit").Value
                .qty = dr.Cells("qty").Value
                .unit_price = dr.Cells("unit_price").Value
                .img_id = dr.Cells("img_id").Value
                .is_claimed = dr.Cells("is_claimed").Value
                .is_deleted = False
                .price_type = dr.Cells("price_type").Value
                .sale_type = dr.Cells("sale_type").Value
            End With

            'End If
        End If
        frm.Dispose()
    End Sub

    Private Sub grdProdList_AfterSelectChange(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdProdList.AfterSelectChange
        'If grdProdList.Selected.Rows.Count > 0 Then
        '    btnItemRemove.Enabled = True
        'Else
        '    btnItemRemove.Enabled = False
        'End If

    End Sub

    Private Sub grdProdList_BeforeRowsDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs) Handles grdProdList.BeforeRowsDeleted
        e.DisplayPromptMsg = False
        Dim pkey As Guid = e.Rows(0).GetCellValue("pkey")
        Dim prod_no As String = e.Rows(0).GetCellValue("prod_no")
        Dim prod_name As String = e.Rows(0).GetCellValue("prod_name")
        Dim qty As Integer = e.Rows(0).GetCellValue("qty")

        If MessageBox.Show(String.Format("產品代碼:{0}" & vbCrLf & "產品名稱:{1}" & vbCrLf & "訂購數量:{2}" & vbCrLf & vbCrLf & "確定移除此項目?", prod_no, prod_name, qty), "移除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
            e.Cancel = True
        Else
            Dim qry = prodItems.Where(Function(p) p.pkey = pkey).FirstOrDefault
            If qry IsNot Nothing Then
                qry.is_deleted = True
            End If
        End If
    End Sub

    Private Sub grdProdList_ClickCellButton(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdProdList.ClickCellButton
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

    Private Sub grdProdList_InitializeRow(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.InitializeRowEventArgs) Handles grdProdList.InitializeRow
        If Not String.IsNullOrEmpty(e.Row.GetCellValue("img_id") & "") Then
            e.Row.Cells("btnImage").Activation = Activation.ActivateOnly
        Else
            e.Row.Cells("btnImage").Activation = Activation.Disabled
        End If
    End Sub

    Private Sub btnItemRemove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If grdProdList.Selected.Rows.Count > 0 Then
            grdProdList.Selected.Rows(0).Delete(False)
        End If
    End Sub

    Private Sub btnCustSelect_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim frm As New Selectors.frmSelectCustomer
        Dim cust_id As String = ""
        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            If frm.returnCustomer IsNot Nothing Then
                cust_id = frm.returnCustomer.cust_id
                CurrentCustomer.instance.LoadCustomerInfo(cust_id)
                If CurrentCustomer.instance.CustInfo IsNot Nothing Then
                    custObj = CurrentCustomer.instance.CustInfo.instance
                    lblCustName.Text = custObj.cust_name
                    orderHeader.cust_id = custObj.cust_id
                    orderHeader.cust_name = custObj.cust_name
                End If
            End If
        Else
            lblCustName.Text = String.Empty
        End If
        frm.Dispose()
    End Sub

    Private Sub grdPayments_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdPayments.AfterSelectChange
        'If orderHeader IsNot Nothing AndAlso orderHeader.is_closed Then
        '    btnRemvePayment.Enabled = False
        'Else
        '    If grdPayments.ActiveRow IsNot Nothing Then
        '        btnRemvePayment.Enabled = True
        '    Else
        '        btnRemvePayment.Enabled = False
        '    End If
        'End If

    End Sub

    Private Sub txtCreateID_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtCreateID.ValueChanged
        'If orderHeader IsNot Nothing Then
        '    orderHeader.create_id = txtCreateID.Tag
        'End If
    End Sub

    Private Sub btnCreateID_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim frm As New Selectors.frmSelectEmp
        If frm.ShowDialog() = DialogResult.OK Then
            txtCreateID.Text = frm.returnEMP.emp_name
            txtCreateID.Tag = frm.returnEMP.emp_id
        End If
    End Sub

    Private Sub grdItems_ClickCellButton(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdItems.ClickCellButton
        Select Case e.Cell.Column.Key
            Case "photo_track"
                If custObj Is Nothing Then
                    Factory.ShowBalloonTip("請先指定訂單客戶")
                    Exit Sub
                ElseIf String.IsNullOrEmpty(orderHeader.order_num) Then
                    Factory.ShowBalloonTip("需先產生訂單(編號)後,方可檢視/修改影像追蹤")
                    Exit Sub
                End If
                Dim frm As New frmCustPhotoLibrary
                frm.custObj = custObj
                frm.orderHeader = orderHeader
                frm.detailItem = e.Cell.Row.Tag
                If frm.ShowDialog = DialogResult.OK Then
                    e.Cell.Value = frm.GetPhotoTrackCount
                End If
        End Select

    End Sub

    Private Sub cbxPaymentType_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'If cbxPaymentType.Value = "CREDIT" Then
        '    pnlBankInfo.Visible = True
        'Else
        '    pnlBankInfo.Visible = False
        'End If
    End Sub

    Private Sub lblTitle_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lblTitle.Click

    End Sub

    Private Sub grdProdList_InitializeLayout(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.InitializeLayoutEventArgs) Handles grdProdList.InitializeLayout

    End Sub
End Class
