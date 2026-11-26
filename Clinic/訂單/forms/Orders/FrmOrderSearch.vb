Imports Infragistics.Win.UltraWinToolbars
Imports Infragistics.Win
Imports BeautyDAL
Imports Infragistics.Win.UltraWinGrid
Imports BeautyBase
Imports Infragistics.Win.UltraWinDataSource

Public Class FrmOrderSearch

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuExit"
                Me.Close()
            Case "mnuOrdPRec"
                If Not Emp.Permission("OrdPRec", Emp.enuPermissionType.enable_access, True) Then
                    Exit Sub
                End If

                If grdResult.ActiveRow IsNot Nothing AndAlso grdResult.ActiveRow.Band.ParentBand Is Nothing Then
                    Dim order_num As String = grdResult.ActiveRow.Cells("order_num").Value
                    Dim ord As ord010 = grdResult.ActiveRow.Tag
                    Dim frm As New frmOrdPRec(ord)
                    If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                        btnSearch.PerformClick()
                        'Dim paid = frm.GetPayment
                        'Dim balance = frm.GetBalance()
                        'CType(grdResult.ActiveRow.Tag, ord010).balance = balance
                        'CType(grdResult.ActiveRow.Tag, ord010).payment = paid
                        'grdResult.ActiveRow.Cells("Balance").Value = frm.GetBalance()
                        'grdResult.ActiveRow.Cells("Payment").Value = paid
                    End If
                End If
            Case "mnuConsult"
                If Not Emp.Permission("CustCst", Emp.enuPermissionType.enable_access, True) Then
                    Exit Sub
                End If

                If grdResult.ActiveRow.Band.ParentBand Is Nothing Then
                    Dim cust_id As String = grdResult.ActiveRow.Cells("cust_id").Value
                    Dim frm As New FrmCustomerConsult
                    frm.cust_id = cust_id
                    frm.ShowDialog(Me)
                End If
            Case "mnuModifyOrder"
                If grdResult.ActiveRow IsNot Nothing AndAlso grdResult.ActiveRow.Band.ParentBand Is Nothing Then
                    Dim ord_no As String = grdResult.ActiveRow.Cells("order_num").Value
                    OrderFactory.CurrentFormMode = Factory.enuFormMode.Display
                    Dim frm As New frmOrderViewer(frmOrderSheet.enuTreatMode.Confirm)
                    frm.ShowOrderInfo(ord_no)
                    frm.ShowDialog(Me)
                End If
            Case "mnuPrint"
                If grdResult.ActiveRow IsNot Nothing AndAlso grdResult.ActiveRow.Band.ParentBand Is Nothing Then
                    Dim ord_no As String = grdResult.ActiveRow.Cells("order_num").Value
                    Dim frm As New ReportViewer(ord_no, ReportViewer.enuFormName.OrderAgreement)
                    frm.ShowDialog(My.Forms.main)
                End If
            Case "mnuCustInfo"
                If Not Emp.Permission("Cust", Emp.enuPermissionType.enable_access) Then
                    Factory.AccessDeny()
                    Exit Sub
                End If

                If grdResult.ActiveRow.Band.ParentBand Is Nothing Then
                    Dim cust_id As String = grdResult.ActiveRow.Cells("cust_id").Value

                    Dim frm As New frmCustProfile(cust_id)
                    frm.Show()
                End If
            Case "DeletedOrders"
                If Not CurrentUser.instance.LoginInfo.HasPosition("系統管理員") Then
                    Factory.AccessDeny()
                    Exit Sub
                End If

                Dim frm As New FrmDeletedOrder
                frm.Show()
        End Select
    End Sub

    Sub OnOrderUpdateCompleted(ByVal sender As Object, ByVal order_num As String)
        Dim ordObj = BeautyBase.OrderFactory.GetOrderByOrderNum(order_num)
        'Dim dr = grdResult.Rows.Where(Function(p) p.Cells("order_num").Value = order_num).FirstOrDefault
        For x As Integer = 0 To dsOrd010.Rows.Count - 1
            Dim dr = dsOrd010.Rows(x)
            If dr.GetCellValue("pkey") = OrderHeader.pkey Then
                With OrderHeader
                    dr.SetCellValue("pkey", .pkey)
                    dr.SetCellValue("order_num", .order_num)
                    dr.SetCellValue("cust_id", .cust_id)
                    dr.SetCellValue("cust_name", .cust_name)
                    dr.SetCellValue("phone_afterservice", .phone_afterservice)
                    dr.SetCellValue("photoshot_compare", .photoshot_compare)

                    dr.SetCellValue("payable_amount", .payable_amount)
                    dr.SetCellValue("is_paidoff", .is_paidoff)
                    dr.SetCellValue("is_closed", .is_closed)
                    dr.SetCellValue("create_name", .create_name)
                    dr.SetCellValue("create_date", .create_date)
                    Dim intPayment As Integer
                    Dim intBalance As Integer
                    BeautyBase.OrderFactory.GetOrderBalance(.order_num, intPayment, intBalance)
                    dr.SetCellValue("balance", intBalance)
                End With

                dr.GetChildRows(0).SetCount(OrderItems.Count)
                Dim crows = OrderItems
                dr.GetChildRows("ord010_items").SetCount(crows.Count)
                For i As Integer = 0 To crows.Count - 1
                    With dr.GetChildRows("ord010_items")(i)
                        .SetCellValue("heal_detail_no", crows(i).heal_detail_no)
                        .SetCellValue("master_name", crows(i).master_name)
                        .SetCellValue("item_name", crows(i).item_name)
                        .SetCellValue("detail_name", crows(i).detail_name)
                        .SetCellValue("sale_method", crows(i).sale_method)
                        If crows(i).qty.HasValue Then
                            .SetCellValue("qty", crows(i).qty)
                        End If
                        .SetCellValue("sale_count", crows(i).sale_count)
                        .SetCellValue("sale_price", crows(i).sale_price)
                        .SetCellValue("discount", crows(i).discount)
                        .SetCellValue("additional_items", crows(i).additional_items)
                    End With
                Next

                dr.GetChildRows("ord010_balance").SetCount(crows.Count)
                For i As Integer = 0 To crows.Count - 1
                    With dr.GetChildRows("ord010_balance")(i)
                        .SetCellValue("pkey", crows(i).pkey)
                        .SetCellValue("ord_pkey", crows(i).ord_pkey)
                        .SetCellValue("heal_detail_no", crows(i).heal_detail_no)
                        .SetCellValue("master_name", crows(i).master_name)
                        .SetCellValue("item_name", crows(i).item_name)
                        .SetCellValue("detail_name", crows(i).detail_name)
                        .SetCellValue("sale_count", crows(i).sale_count)

                        .SetCellValue("laser_count", crows(i).laser_count)
                        .SetCellValue("niddle_count", crows(i).niddle_count)
                        .SetCellValue("nursing_count", crows(i).nursing_count)
                    End With
                Next

                dr.GetChildRows("ord010_payment").SetCount(orderPayments.Count)
                For i As Integer = 0 To orderPayments.Count - 1
                    With dr.GetChildRows("ord010_payment")(i)
                        .SetCellValue("pkey", orderPayments(i).pkey)
                        .SetCellValue("payment_descr", orderPayments(i).payment_descr)
                        .SetCellValue("payment_type", orderPayments(i).payment_type)
                        .SetCellValue("order_num", orderPayments(i).order_num)
                        .SetCellValue("create_name", orderPayments(i).create_name)
                        .SetCellValue("create_date", orderPayments(i).create_date)
                        .SetCellValue("create_id", orderPayments(i).create_id)
                        .SetCellValue("amount", orderPayments(i).amount)
                        .SetCellValue("bank_name", orderPayments(i).bank_name)
                    End With
                Next
                Exit For
            End If
        Next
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

    Private Sub FrmOrderSearch_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        main.ApplyAppStyle(0)

        If bwLoadSubItems IsNot Nothing Then
            bwLoadSubItems.Dispose()
            bwLoadSubItems = Nothing
        End If
        If bwSearch IsNot Nothing Then
            bwSearch.Dispose()
            bwSearch = Nothing
        End If
    End Sub

    Public orders As New List(Of String)
    Private Sub FrmAppointmentSearch_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        main.ApplyAppStyle(1)

        dtpOrderDate.Value = Date.Today
        dtpPaymentDate.Value = Nothing
        dtpPaymentDate2.Value = Nothing
        LoadInit()

        If orders IsNot Nothing AndAlso orders.Count > 0 Then
            Dim param() As String = New String() {}
            If Not bwSearch.IsBusy Then
                LoadingBar.ShowLoadingBar()
                bwSearch.RunWorkerAsync(param)
            End If
        ElseIf Not String.IsNullOrEmpty(CustID) Then
            SearchOrders(CustID)
        End If
    End Sub

    Sub LoadInit()
        If Not CurrentUser.instance.LoginInfo.HasPosition("系統管理員") Then
            UltraToolbarsManager1.Tools("DeletedOrders").SharedProps.Visible = False
        End If

        LoadOrderStatus()
        LoadBalanceStatus()
        LoadCustList()
    End Sub

    Sub LoadOrderStatus()
        If cbxOrderStatus.DataSource Is Nothing Then
            Dim retval = BeautyBase.LookupFactory.GetOrderStatus
            cbxOrderStatus.DataSource = retval
            cbxOrderStatus.DisplayMember = "descr"
            cbxOrderStatus.ValueMember = "code"
            cbxOrderStatus.Value = "U"
        End If
    End Sub
    Sub LoadBalanceStatus()
        If cbxBalanceStatus.DataSource Is Nothing Then
            Dim retval = BeautyBase.LookupFactory.GetOrderBalanceStatus
            cbxBalanceStatus.DataSource = retval
            cbxBalanceStatus.DisplayMember = "descr"
            cbxBalanceStatus.ValueMember = "code"
            cbxBalanceStatus.Value = "A"
        End If
    End Sub

    Sub LoadCustList()
        'If cbxCustName.DataSource Is Nothing Then
        '    cbxCustName.DataSource = BeautyBase.CustFactory.instance.GetCustomers
        '    cbxCustName.DisplayMember = "cust_name"
        '    cbxCustName.ValueMember = "cust_id"
        'End If
    End Sub
    Public Property CustID As String
    Private Sub btnCustSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCustSearch.Click
        Dim frm As New frm客戶清單 ' Selectors.frmSelectCustomer
        'Dim cust_id As String = ""
        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            If frm.ReturnItem IsNot Nothing Then
                Dim cust = frm.ReturnItem
                CustID = cust.cust_id
                txtCustName.Value = cust.cust_name
                txtCustName.Tag = cust
            End If
        End If
    End Sub

    Public Shared Function ShowOrdersByCustID(custID As String) As FrmOrderSearch
        Dim custObj As customer = CustFactory.instance.GetCustomer(custID)
        Dim custName = custObj.cust_name

        Dim frm As New FrmOrderSearch()
        frm.txtCustName.Value = custName
        frm.txtCustName.Tag = custObj
        frm.Show()
        frm.SearchOrders(custID)

        Return frm
    End Function

    Public Shared Function ShowOrdersByOrderNum(orderNum As String) As FrmOrderSearch
        Dim frm As New FrmOrderSearch()
        frm.txtOrdNo.Value = orderNum
        frm.txtCustName.Tag = Nothing
        frm.txtCustName.Value = String.Empty

        frm.Show()
        frm.btnSearch.PerformClick()

        Return frm
    End Function

    Dim LoadingBar As New frmLoadingData
    Dim onlyHasUsedBalance As Boolean = False
    Public Sub SearchOrders(Optional ByVal cust_id As String = "")
        LoadInit()
        Dim custName As String = ""
        Dim custId As String = ""
        If Not String.IsNullOrEmpty(cust_id) Then
            Dim custObj As customer = CustFactory.instance.GetCustomer(cust_id)
            If custObj IsNot Nothing Then
                custName = custObj.cust_name
                custId = cust_id
                txtCustName.Text = custName
                txtCustName.Tag = custObj
            End If
        Else
            custName = txtCustName.Text
        End If
        Dim order_no As String = txtOrdNo.Value
        Dim orderStatus As String = cbxOrderStatus.Value
        Dim balanceStatus As String = cbxBalanceStatus.Value
        Dim emp_name As String = txtCreateName.Text
        Dim paymentDate As Object = dtpPaymentDate.Value
        Dim paymentDate2 As Object = dtpPaymentDate2.Value
        Dim orderdate As Object = dtpOrderDate.Value
        'pb.ShowProgressBar()

        onlyHasUsedBalance = chkExecStatus.Checked

        Dim param() As String = New String() {order_no, custName, orderStatus, balanceStatus, emp_name, paymentDate, paymentDate2, orderdate, custId}
        If Not bwSearch.IsBusy Then
            LoadingBar.ShowLoadingBar()
            bwSearch.RunWorkerAsync(param)
        End If
    End Sub


    Sub SearchBackToMain(ByVal qry As List(Of ord010))
        Try
            Dim lst = qry.ToList()
            If chkExecStatus.Checked Then
                Dim arrExecStatus As String() = {"已執行", "無療程項目"}
                lst = lst.Where(Function(p) Not arrExecStatus.Contains(p.ExecStatus)).ToList()
            End If
            dsOrd010.Rows.Clear()
            dsOrd010.Rows.SetCount(lst.Count)
            For i As Integer = 0 To lst.Count - 1
                Dim item = lst(i)
                Dim gr = grdResult.Rows(i) ' UltraDataSource1.Rows(i)
                Dim dr As UltraDataRow = gr.ListObject
                gr.Tag = item
                dr.Tag = item
                With item
                    gr.Cells("pkey").Value = .pkey
                    gr.Cells("order_num").Value = .order_num
                    gr.Cells("cust_id").Value = .cust_id
                    gr.Cells("cust_name").Value = .cust_name
                    gr.Cells("phone_afterservice").Value = .phone_afterservice
                    gr.Cells("photoshot_compare").Value = .photoshot_compare
                    gr.Cells("payable_amount").Value = .payable_amount
                    gr.Cells("is_paidoff").Value = .is_paidoff
                    gr.Cells("is_closed").Value = IIf(.is_closed.HasValue, .is_closed, False)
                    gr.Cells("create_name").Value = .create_name
                    gr.Cells("create_date").Value = Convert.ToDateTime(item.create_date.ToShortDateString)

                    gr.Cells("is_force_closed").Value = IIf(.is_force_closed.HasValue, .is_force_closed, False)
                    gr.Cells("payment").Value = .payment
                    Dim intBalance As Integer = .payable_amount - .payment
                    gr.Cells("balance").Value = intBalance
                    dr.SetCellValue("is_approved", .is_approved)
                    Dim isTreatExec As Boolean = False
                    If .ExecStatus = "已執行" Then
                        isTreatExec = True
                    End If
                    gr.Cells("ExecStatus").Value = .ExecStatus
                    gr.Cells("ExecStatus").ToolTipText = .ExecStatus
                    gr.Update()
                End With
            Next
            grdResult.DisplayLayout.Bands(0).Columns("create_date").SortIndicator = SortIndicator.Descending
            grdResult.DisplayLayout.Bands(0).Columns("order_num").SortIndicator = SortIndicator.Ascending
            LoadingBar.Hide()

            If lst.Count > 0 Then
                grdResult.Rows(0).Activated = True
                If lst.Count = 1 Then
                    grdResult.Rows(0).Expanded = True
                End If
            End If
            If grdResult.ActiveRow IsNot Nothing Then
                grdResult.ActiveRow = Nothing
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "系統錯誤", MessageBoxButtons.OK)
        End Try

    End Sub

    Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        CustID = ""
        If txtCustName.Tag IsNot Nothing Then
            Dim cust As customer = txtCustName.Tag
            CustID = cust.cust_id
        End If
        SearchOrders(CustID)

    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Sub LoadChildBands(ByVal dr As UltraGridRow)
        Dim pkey As Guid = dr.Cells("pkey").Value
        Dim orderno As String = dr.Cells("order_num").Value

        OrderItems = BeautyBase.OrderFactory.GetOrderItemsByOrderPkey(pkey).OrderBy(Function(p) p.heal_detail_no).ToList
        ProdItems = BeautyBase.OrderFactory.GetProdOrderItems_Simple(orderno).OrderBy(Function(p) p.prod_no).ToList
        orderPayments = BeautyBase.OrderFactory.GetOrderPaymentsByOrderNum(orderno).OrderBy(Function(p) p.create_date).ToList
    End Sub

    Sub SubItemsBackToMain(ByVal gr As UltraGridRow)
        Try
            Dim ds_dr As UltraDataRow = Nothing
            For Each item As UltraDataRow In dsOrd010.Rows
                Dim ordNum = gr.Cells("order_num").Value
                If String.IsNullOrEmpty(ordNum) Then
                    If grdResult.ActiveCell IsNot Nothing Then
                        ordNum = grdResult.ActiveCell.Value
                    End If

                End If
                If item.GetCellValue("order_num") = ordNum Then
                    ds_dr = item
                    Exit For
                End If
            Next

            If ds_dr Is Nothing Then
                Exit Sub
            End If
            Dim lst = OrderItems.Where(Function(p) Not p.parent_pkey.HasValue AndAlso p.parent_ckey Is Nothing).OrderBy(Function(p) p.heal_detail_no).ToList()
            Dim eventlst = OrderItems.Where(Function(p) p.parent_pkey.HasValue AndAlso p.RecordState <> BaseBeauty.enuRecordState.Deleted).OrderBy(Function(p) p.parent_pkey).ToList()
            Dim eventlst_p = ProdItems.Where(Function(p) p.parent_pkey.HasValue AndAlso p.RecordState <> BaseBeauty.enuRecordState.Deleted).OrderBy(Function(p) p.parent_pkey).ToList()

            ds_dr.GetChildRows("ord010_items").Clear()
            ds_dr.GetChildRows("ord010_items").SetCount(lst.Count)
            For i As Integer = 0 To lst.Count - 1
                Try
                    Dim idxI As Integer = i
                    Dim grr = gr.ChildBands("ord010_items").Rows(i)
                    Dim drr As UltraDataRow = grr.ListObject
                    drr.Tag = lst(i)
                    Dim parent_shared_payment As Integer = 0
                    With grr
                        .Tag = lst(i)
                        .Cells("heal_detail_no").Value = lst(idxI).heal_detail_no
                        .Cells("detail_name").Value = lst(i).full_name '.detail_full_name '.detail_name
                        .Cells("sale_method").Value = lst(i).sale_method
                        If lst(i).qty.HasValue Then
                            .Cells("qty").Value = lst(i).qty
                        End If
                        .Cells("sale_count").Value = lst(i).sale_count
                        If lst(i).ckey.HasValue Then
                            .Cells("sale_price").Value = lst(i).original_sale_price
                            .Cells("discount").Value = lst(i).original_discount
                        Else
                            .Cells("sale_price").Value = lst(i).sale_price
                            .Cells("discount").Value = lst(i).discount
                        End If


                        .Cells("additional_items").Value = lst(i).additional_items
                        If Not lst(i).defined_price.HasValue Then
                            lst(i).defined_price = 0
                        End If
                        If Not lst(i).defined_price.HasValue Then
                            lst(i).defined_price = 0
                        End If
                        .Cells("defined_price").Value = lst(i).defined_price
                        If Not lst(i).base_price.HasValue Then
                            lst(i).base_price = 0
                        End If
                        .Cells("base_price").Value = lst(i).base_price
                        If Not lst(i).shared_payment.HasValue Then
                            lst(i).shared_payment = 0
                        End If
                        .Cells("shared_payment").Value = lst(i).shared_payment
                        parent_shared_payment = lst(i).shared_payment
                        Dim sale_type As String = lst(i).sale_type
                        If String.IsNullOrEmpty(lst(i).sale_type_name) Then
                            Dim qrySaleType = LookupFactory.GetSaleTypes(lst(i).sale_type).FirstOrDefault
                            If qrySaleType IsNot Nothing Then
                                lst(i).sale_type_name = qrySaleType.type_name
                            End If
                        End If
                        .Cells("sale_type").Value = lst(i).sale_type_name

                        .Cells("used_balance").Value = lst(i).used_balance
                        .Cells("used_balance_qty").Value = lst(i).used_balance_qty


                        .ExpansionIndicator = ShowExpansionIndicator.CheckOnDisplay
                        .Update()

                        Dim parent_pkey As Guid = lst(i).pkey
                        If lst(i).ckey.HasValue Then
                            .Appearance.BackColor = GetCombinedTherapyColor()

                            Dim citemList = OrderItems.Where(Function(p) p.parent_ckey.HasValue AndAlso p.parent_ckey = lst(idxI).ckey.Value).ToList()
                            CType(grr.ListObject, UltraDataRow).GetChildRows("citems").Clear()
                            CType(grr.ListObject, UltraDataRow).GetChildRows("citems").SetCount(citemList.Count)

                            For j As Integer = 0 To citemList.Count - 1
                                Dim drr1 = grr.ChildBands("citems").Rows(j)
                                drr1.Tag = citemList(j)
                                drr1.Cells("pkey").Value = citemList(j).pkey
                                drr1.Cells("parent_ckey").Value = citemList(j).parent_ckey
                                drr1.Cells("ord_pkey").Value = citemList(j).ord_pkey
                                drr1.Cells("method_code").Value = citemList(j).method_code
                                drr1.Cells("sale_method").Value = citemList(j).sale_method
                                drr1.Cells("heal_detail_no").Value = citemList(j).heal_detail_no
                                drr1.Cells("qty").Value = citemList(j).qty
                                drr1.Cells("sale_count").Value = citemList(j).sale_count
                                drr1.Cells("detail_name").Value = citemList(j).detail_full_name
                                drr1.Cells("original_sale_price").Value = citemList(j).sale_price
                                drr1.Cells("original_discount").Value = citemList(j).discount
                                drr1.Cells("defined_price").Value = citemList(j).defined_price


                                If Not citemList(j).base_price.HasValue Then
                                    citemList(j).base_price = 0
                                End If
                                drr1.Cells("base_price").Value = citemList(j).base_price
                                If Not citemList(j).shared_payment.HasValue Then
                                    citemList(j).shared_payment = 0
                                End If
                                drr1.Cells("shared_payment").Value = citemList(j).shared_payment

                                drr1.Cells("used_balance").Value = citemList(j).used_balance

                                drr1.Update()
                            Next
                        Else
                            .Appearance.BackColor = Drawing.Color.Transparent
                        End If


                        If sale_type = "B" Then
                            Dim sum_shared_payment As Integer = 0
                            Dim vcList = eventlst.Where(Function(p) p.parent_pkey = parent_pkey).ToList()
                            Dim vcList_p = eventlst_p.Where(Function(p) p.parent_pkey = parent_pkey).ToList()


                            Dim usedBalance = vcList.Where(Function(p) p.parent_pkey = parent_pkey).ToList().Sum(Function(p) p.used_balance)
                            .Cells("used_balance").Value = usedBalance

                            Dim total_items As Integer = vcList.Count + vcList_p.Count
                            drr.GetChildRows("event").Clear()
                            drr.GetChildRows("event").SetCount(total_items)
                            For ii As Integer = 0 To vcList.Count - 1
                                Dim dcc = vcList(ii)
                                Dim gr_vc = grr.ChildBands("event").Rows(ii)
                                Dim dr_vc As UltraDataRow = gr_vc.ListObject
                                dr_vc.SetCellValue("sale_type", dcc.sale_type_name)
                                dr_vc.SetCellValue("item_no", dcc.heal_detail_no)
                                dr_vc.SetCellValue("item_name", dcc.item_name)
                                dr_vc.SetCellValue("qty", dcc.qty)
                                dr_vc.SetCellValue("unit", dcc.unit)
                                dr_vc.SetCellValue("event_sale_price", dcc.event_sale_price)
                                dr_vc.SetCellValue("shared_payment", dcc.shared_payment)
                                dr_vc.SetCellValue("used_balance", dcc.used_balance)
                                sum_shared_payment += dcc.shared_payment
                                gr_vc.Update()
                            Next

                            For ii As Integer = 0 To vcList_p.Count - 1
                                Dim dcc = vcList_p(ii)
                                Dim curr_index As Integer = ii + vcList.Count
                                Dim gr_vc = grr.ChildBands("event").Rows(curr_index)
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
                                If Not dcc.shared_payment.HasValue Then
                                    dcc.shared_payment = 0
                                End If
                                dr_vc.SetCellValue("used_balance", 0)

                                sum_shared_payment += dcc.shared_payment
                                gr_vc.Update()
                            Next
                            grr.Cells("shared_payment").Value = parent_shared_payment + sum_shared_payment
                            grr.Expanded = True
                        End If
                    End With
                Catch ex As Exception
                    Dim msg As String = ex.Message
                End Try

            Next

            ds_dr.GetChildRows("ord010_balance").SetCount(OrderItems.Count)
            For i As Integer = 0 To OrderItems.Count - 1
                Dim grr = gr.ChildBands("ord010_balance").Rows(i)
                Dim drr As UltraDataRow = grr.ListObject
                drr.Tag = OrderItems(i)
                With grr 'dr.ChildBands("ord010_balance").Rows(i)
                    .Tag = OrderItems(i)
                    .Cells("pkey").Value = OrderItems(i).pkey
                    .Cells("ord_pkey").Value = OrderItems(i).ord_pkey
                    .Cells("heal_detail_no").Value = OrderItems(i).heal_detail_no
                    .Cells("master_name").Value = OrderItems(i).master_name
                    .Cells("item_name").Value = OrderItems(i).item_name
                    .Cells("detail_name").Value = OrderItems(i).detail_name
                    .Cells("sale_count").Value = OrderItems(i).sale_count

                    .Cells("laser_count").Value = OrderItems(i).laser_count
                    .Cells("niddle_count").Value = OrderItems(i).niddle_count
                    .Cells("nursing_count").Value = OrderItems(i).nursing_count

                    .Cells("operate_count").Value = OrderItems(i).operate_count
                    .Cells("micro_count").Value = OrderItems(i).micro_count

                    .Update()
                End With
            Next

            ds_dr.GetChildRows("ord020_items").Clear()
            Dim lst20 = ProdItems.Where(Function(p) Not p.parent_pkey.HasValue).ToList
            ds_dr.GetChildRows("ord020_items").Clear()
            ds_dr.GetChildRows("ord020_items").SetCount(lst20.Count)
            For i As Integer = 0 To lst20.Count - 1
                Dim grC = gr.ChildBands("ord020_items").Rows(i)
                grC.Tag = lst20(i)
                Dim drc As UltraDataRow = grC.ListObject
                drc.Tag = lst20(i)

                With lst20(i)
                    grC.Cells("pkey").Value = .pkey
                    grC.Cells("orderP_num").Value = .orderP_num
                    grC.Cells("prod_name").Value = .prod_name
                    grC.Cells("prod_no").Value = .prod_no
                    grC.Cells("prod_spec").Value = .prod_spec
                    grC.Cells("prod_unit").Value = .prod_unit
                    If .qty.HasValue Then
                        grC.Cells("qty").Value = .qty
                    End If
                    grC.Cells("unit_price").Value = .unit_price
                    'drC.Cells("pkey_claimed").Value = item.pkey_claimed
                    grC.Cells("sale_price").Value = .sale_price
                    If Not .base_price.HasValue Then
                        .base_price = 0
                    End If
                    grC.Cells("base_price").Value = .base_price

                    If Not .shared_payment.HasValue Then
                        .shared_payment = 0
                    End If
                    grC.Cells("shared_payment").Value = .shared_payment
                    If .defined_price.HasValue Then
                        grC.Cells("defined_price").Value = .defined_price
                    End If
                    grC.Cells("sale_type").Value = .sale_type_name

                    grC.Update()
                End With
            Next

            ds_dr.GetChildRows("ord010_payment").SetCount(orderPayments.Count)
            For i As Integer = 0 To orderPayments.Count - 1
                Dim grr = gr.ChildBands("ord010_payment").Rows(i)
                Dim drr As UltraDataRow = grr.ListObject
                grr.Tag = orderPayments(i)
                With grr 'dr.ChildBands("ord010_payment").Rows(i)
                    .Tag = orderPayments(i)
                    .Cells("pkey").Value = orderPayments(i).pkey
                    .Cells("payment_descr").Value = orderPayments(i).payment_descr
                    .Cells("payment_type").Value = orderPayments(i).payment_type
                    .Cells("order_num").Value = orderPayments(i).order_num
                    .Cells("create_name").Value = orderPayments(i).create_name
                    .Cells("create_date").Value = orderPayments(i).create_date
                    .Cells("create_id").Value = orderPayments(i).create_id
                    .Cells("amount").Value = orderPayments(i).amount
                    .Cells("bank_name").Value = orderPayments(i).bank_name
                    .Cells("accounted").Value = orderPayments(i).is_approved
                    .Cells("is_reviewed").Value = orderPayments(i).is_reviewed
                    .Update()
                End With
            Next
        Catch ex As Exception
        Finally
            LoadingBar.Hide()
            pb.HideProgressBar()
        End Try
    End Sub

    Private Sub grdResult_BeforeRowExpanded(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CancelableRowEventArgs) Handles grdResult.BeforeRowExpanded
        Select Case e.Row.Band.Key
            Case "ord010"
                If Not bwLoadSubItems.IsBusy Then
                    LoadingBar.ShowLoadingBar()
                    pb.ShowProgressBar()
                    bwLoadSubItems.RunWorkerAsync(e.Row)
                Else
                    e.Cancel = True
                End If
        End Select
    End Sub

    Private Sub grdResult_AfterRowActivate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles grdResult.AfterRowActivate
        If grdResult.ActiveRow.Band.ParentBand Is Nothing Then
            UltraToolbarsManager1.Tools("mnuConsult").SharedProps.Enabled = True
            UltraToolbarsManager1.Tools("mnuModifyOrder").SharedProps.Enabled = True
            UltraToolbarsManager1.Tools("mnuPrint").SharedProps.Enabled = True
            UltraToolbarsManager1.Tools("mnuCustInfo").SharedProps.Enabled = True
            'If grdResult.ActiveRow.GetCellValue("is_closed") IsNot DBNull.Value AndAlso grdResult.ActiveRow.GetCellValue("is_closed") Then
            '    UltraToolbarsManager1.Tools("mnuModifyOrder").SharedProps.Caption = "檢視訂單"
            'Else
            '    UltraToolbarsManager1.Tools("mnuModifyOrder").SharedProps.Caption = "修改訂單"
            'End If
        Else
            UltraToolbarsManager1.Tools("mnuConsult").SharedProps.Enabled = False
            UltraToolbarsManager1.Tools("mnuModifyOrder").SharedProps.Enabled = False
            UltraToolbarsManager1.Tools("mnuPrint").SharedProps.Enabled = False
            UltraToolbarsManager1.Tools("mnuCustInfo").SharedProps.Enabled = False
        End If
    End Sub

    Private Sub grdResult_DoubleClickRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles grdResult.DoubleClickRow
        Select Case e.Row.Band.Key
            Case "ord010", "ord010_items"
                e.Row.Expanded = Not e.Row.Expanded
            Case ""
        End Select
    End Sub

    Private Sub grdResult_ClickCellButton(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdResult.ClickCellButton
        If e.Cell.Row.Band.ParentBand Is Nothing Then
            Select Case e.Cell.Column.Key
                Case "cust_name"
                    If Not Emp.Permission("Cust", Emp.enuPermissionType.enable_access) Then
                        Factory.AccessDeny()
                        Exit Sub
                    End If

                    'Dim custId As String = e.Cell.Row.Cells("cust_id").Value

                    Dim ord As ord010 = e.Cell.Row.Tag
                    Dim custName = e.Cell.Value
                    Dim custID = ord.cust_id

                    txtCustName.Value = custName
                    txtOrdNo.Value = String.Empty
                    SearchOrders(custID)
                Case "order_num"
                    Dim orderNum As String = e.Cell.Value
                    OpenOrder(Me, orderNum, Factory.enuFormMode.Display)
                Case "btnStatus"
                    Dim is_closed As Boolean = e.Cell.Row.GetCellValue("is_closed")
                    Dim order_num As String = e.Cell.Row.GetCellValue("order_num")
                    Dim is_paid As Boolean = e.Cell.Row.GetCellValue("is_paidoff")
                    Dim intBalance As Integer = 0
                    Dim msg As String = ""
                    If Not is_closed Then
                        intBalance = IIf(e.Cell.Row.GetCellValue("balance") Is DBNull.Value, 0, e.Cell.Row.GetCellValue("balance"))
                        If Not is_paid Then
                            msg = String.Format("此訂單尚有" & vbCrLf & "未付清餘額 {0}", intBalance.ToString("$#,##0"))
                        End If
                        intBalance = 0
                        For Each item In e.Cell.Row.ChildBands("ord010_balance").Rows
                            If (item.GetCellValue("sale_count") - (item.GetCellValue("laser_count") + item.GetCellValue("niddle_count") + item.GetCellValue("nursing_count"))) > 0 Then
                                intBalance += (item.GetCellValue("sale_count") - (item.GetCellValue("laser_count") + item.GetCellValue("niddle_count") + item.GetCellValue("nursing_count")))
                            End If
                        Next

                        If intBalance > 0 Then
                            If String.IsNullOrEmpty(msg) Then
                                msg = String.Format("此訂單尚有" & vbCrLf & "剩餘診療次數 {0} 次", intBalance.ToString())
                            Else
                                msg &= vbCrLf & String.Format("剩餘診療次數 {0} 次", intBalance.ToString())
                            End If
                        End If

                        If String.IsNullOrEmpty(msg) Then
                            msg = String.Format("確定將此訂單 [{0}]" & vbCrLf & "變更為[已結案] ?", order_num)
                        Else
                            msg &= vbCrLf & vbCrLf & String.Format("確定將此訂單 [{0}]" & vbCrLf & "變更為[已結案] ?", order_num)
                        End If
                        If MessageBox.Show(msg, "狀態變更警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.OK Then

                            Dim rs = BeautyBase.OrderFactory.UpdateOrderStatus(order_num, True)
                            If rs.IsSuccess Then
                                e.Cell.Row.Cells("is_closed").Value = True
                                e.Cell.ButtonAppearance.ForeColor = Color.FromArgb(255, 128, 128, 128)
                            End If
                        End If
                    Else
                        If MessageBox.Show(String.Format("確定將此訂單 [{0}]" & vbCrLf & "變更為[未結案] ?", order_num), "狀態變更警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.OK Then

                            Dim rs = BeautyBase.OrderFactory.UpdateOrderStatus(order_num, False)
                            If rs.IsSuccess Then
                                e.Cell.Row.Cells("is_closed").Value = False
                                e.Cell.ButtonAppearance.ForeColor = Color.Black
                            End If
                        End If
                    End If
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

    Private Sub grdResult_InitializeRow(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.InitializeRowEventArgs) Handles grdResult.InitializeRow
        If e.Row.Band.Key = "ord010" Then
            If e.Row.GetCellValue("is_force_closed") IsNot DBNull.Value AndAlso e.Row.GetCellValue("is_force_closed") Then
                e.Row.Cells("btnStatus").Appearance.BackColor = Color.FromArgb(255, 255, 225, 225)
            Else
                If e.Row.GetCellValue("is_closed") IsNot DBNull.Value AndAlso e.Row.GetCellValue("is_closed") Then
                    e.Row.Cells("btnStatus").Appearance.BackColor = Color.FromArgb(255, 225, 225, 225)
                    'Else
                    '    e.Row.Cells("btnStatus").ButtonAppearance.BackColor = Color.Black
                End If
            End If
        End If
    End Sub

    Delegate Sub deleSearchBackToMain(ByVal sender As List(Of ord010))

    Private Sub bwSearch_DoWork(ByVal sender As Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles bwSearch.DoWork
        Dim param() As String = e.Argument
        If orders IsNot Nothing AndAlso orders.Count > 0 Then
            Dim lst As New List(Of ord010)
            For Each order_num In orders
                lst.AddRange(BeautyBase.OrderFactory.SearchOrders(onlyHasUsedBalance, order_num, "", "", "", ""))
            Next
            e.Result = lst
        Else
            e.Result = BeautyBase.OrderFactory.SearchOrders(onlyHasUsedBalance, param(0), param(8), param(1), param(2), param(3), param(4), param(5), param(6), param(7))
        End If
    End Sub
    Private Sub bwSearch_RunWorkerCompleted(ByVal sender As Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwSearch.RunWorkerCompleted
        BeginInvoke(Sub()
                        SearchBackToMain(e.Result)
                    End Sub)
    End Sub

    Private Sub bwLoadSubItems_DoWork(ByVal sender As Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadSubItems.DoWork
        e.Result = e.Argument
        LoadChildBands(e.Argument)
    End Sub

    Delegate Sub deleSubItemsBackToMain(ByVal dr As UltraGridRow)
    Private Sub bwLoadSubItems_RunWorkerCompleted(ByVal sender As Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadSubItems.RunWorkerCompleted
        BeginInvoke(Sub()
                        SubItemsBackToMain(e.Result)
                    End Sub)
    End Sub

    Private Sub grdResult_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdResult.AfterSelectChange
        If grdResult.ActiveRow IsNot Nothing Then
            Select Case grdResult.ActiveRow.Band.Key
                Case "ord010"
                    Dim cust_name As String = ""
                    cust_name = Trim(grdResult.ActiveRow.Cells("cust_name").Value & "")
                    If String.IsNullOrEmpty(cust_name) Then
                        UltraToolbarsManager1.Tools("mnuCustInfo").SharedProps.Enabled = False
                    Else
                        UltraToolbarsManager1.Tools("mnuCustInfo").SharedProps.Enabled = True
                    End If

                Case Else

            End Select
        Else

        End If
    End Sub

    Private Sub btnEmpSelect_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnEmpSelect.Click
        Dim frm As New Selectors.frmSelectEmp
        If frm.ShowDialog() = Windows.Forms.DialogResult.OK Then
            Dim emp_name As String = frm.returnEMP.emp_name
            txtCreateName.Text = emp_name
        End If
    End Sub

    Private Sub grdResult_Paint(sender As Object, e As PaintEventArgs) Handles grdResult.Paint

        If grdResult.ActiveRow IsNot Nothing Then
            Select Case grdResult.ActiveRow.Band.Key
                Case "ord010"
                    UltraToolbarsManager1.Tools("mnuPrint").SharedProps.Enabled = True
                    UltraToolbarsManager1.Tools("mnuModifyOrder").SharedProps.Enabled = True
                    UltraToolbarsManager1.Tools("mnuCustInfo").SharedProps.Enabled = True
                    UltraToolbarsManager1.Tools("mnuOrdPRec").SharedProps.Enabled = True
                Case Else
                    UltraToolbarsManager1.Tools("mnuPrint").SharedProps.Enabled = False
                    UltraToolbarsManager1.Tools("mnuModifyOrder").SharedProps.Enabled = False
                    UltraToolbarsManager1.Tools("mnuCustInfo").SharedProps.Enabled = False
                    UltraToolbarsManager1.Tools("mnuOrdPRec").SharedProps.Enabled = False
            End Select
        Else
            UltraToolbarsManager1.Tools("mnuPrint").SharedProps.Enabled = False
            UltraToolbarsManager1.Tools("mnuModifyOrder").SharedProps.Enabled = False
            UltraToolbarsManager1.Tools("mnuCustInfo").SharedProps.Enabled = False
            UltraToolbarsManager1.Tools("mnuOrdPRec").SharedProps.Enabled = False
        End If
    End Sub

    Private Sub FrmOrderSearch_KeyUp(sender As Object, e As KeyEventArgs) Handles Me.KeyUp
        Select Case e.KeyCode
            Case Keys.Escape
                Me.Close()
            Case Keys.Enter
                btnSearch.PerformClick()
        End Select
    End Sub

    Private Sub txtCustName_ValueChanged(sender As Object, e As EventArgs) Handles txtCustName.ValueChanged
        txtCustName.Tag = Nothing
    End Sub

    Private Sub grdResult_DoubleClickCell(sender As Object, e As DoubleClickCellEventArgs) Handles grdResult.DoubleClickCell
        Select Case e.Cell.Column.Key
            Case "cust_name"
                'Dim ord As ord010 = e.Cell.Row.Tag

                'Dim custName = e.Cell.Value
                'Dim custID = ord.cust_id

                'txtCustName.Value = custName
                'txtOrdNo.Value = String.Empty
                'SearchOrders(custID)
        End Select
    End Sub
End Class