Imports Infragistics.Win.UltraWinToolbars
Imports Infragistics.Win
Imports BeautyDAL
Imports Infragistics.Win.UltraWinGrid
Imports BeautyBase
Imports Infragistics.Win.UltraWinEditors

Public Class FrmCustSrch

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuExit"
                Me.Close()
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
                If Not Emp.Permission("CustTran", Emp.enuPermissionType.enable_modify) Then
                    Factory.ModifyDeny()
                    Exit Sub
                End If

                If grdResult.ActiveRow.Band.ParentBand Is Nothing Then
                    Dim ord_no As String = grdResult.ActiveRow.Cells("order_num").Value
                    Dim frm As New frmOrderSheet()
                    AddHandler frm.OnUpdateCompleted, AddressOf OnOrderUpdateCompleted

                    frm.currentTreatMode = frmOrderSheet.enuTreatMode.Confirm
                    frm.ShowOrderInfo(ord_no)
                    If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                        SearchOrders()
                    End If
                End If
            Case "mnuPrint"
                If grdResult.ActiveRow.Band.ParentBand Is Nothing Then
                    Dim ord_no As String = grdResult.ActiveRow.Cells("order_num").Value
                    Dim frm As New ReportViewer(ord_no, ReportViewer.enuFormName.OrderAgreement)
                    frm.ShowDialog(My.Forms.main)
                End If
            Case "mnuCustInfo"
                If Not Emp.Permission("Cust", Emp.enuPermissionType.enable_access) Then
                    Factory.AccessDeny()
                    Exit Sub
                End If

                Select Case tabCtrl.ActiveTab.Key
                    Case "BasicInfo"
                        If grdResult.ActiveRow.Band.ParentBand Is Nothing Then
                            Dim cust_id As String = grdResult.ActiveRow.Cells("cust_id").Value
                            Dim frm As New frmCustProfile(cust_id)
                            AddHandler frm.OnUpdateCompleted, AddressOf OnCustomerUpdateCompleted
                            frm.Show(My.Forms.main)
                            'Me.Close()
                        End If
                    Case "NewCustStat"
                        If grdNewCust.ActiveRow.Band.Key = "cust" Then
                            Dim cust_id As String = grdNewCust.ActiveRow.Cells("cust_id").Value
                            Dim frm As New frmCustProfile(cust_id)
                            AddHandler frm.OnUpdateCompleted, AddressOf OnCustomerUpdateCompleted
                            frm.Show(My.Forms.main)
                            'Me.Close()
                        End If
                End Select

        End Select
    End Sub

    Sub OnOrderUpdateCompleted(ByVal sender As Object, ByVal order_num As String)
        Dim ordObj = BeautyBase.OrderFactory.GetOrderByOrderNum(order_num)
        'Dim dr = grdResult.Rows.Where(Function(p) p.Cells("order_num").Value = order_num).FirstOrDefault
        For x As Integer = 0 To dsBasicInfo.Rows.Count - 1
            Dim dr = dsBasicInfo.Rows(x)
            If dr.GetCellValue("pkey") = orderHeader.pkey Then
                With orderHeader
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

                dr.GetChildRows(0).SetCount(orderItems.Count)
                Dim crows = orderItems
                dr.GetChildRows("ord010_items").SetCount(crows.Count)
                For i As Integer = 0 To crows.Count - 1
                    With dr.GetChildRows("ord010_items")(i)
                        .SetCellValue("heal_detail_no", crows(i).heal_detail_no)
                        .SetCellValue("master_name", crows(i).master_name)
                        .SetCellValue("item_name", crows(i).item_name)
                        .SetCellValue("detail_name", crows(i).detail_name)
                        .SetCellValue("sale_method", crows(i).sale_method)
                        .SetCellValue("qty", crows(i).qty)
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

    Private Sub FrmCustSrch_FormClosed(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed
    End Sub

    Private Sub FrmCustSrch_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        bwLoading = Nothing
    End Sub

    Private Sub FrmAppointmentSearch_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        LoadInit()
    End Sub

    Sub LoadInit()
        If Not bwInitLoad.IsBusy Then
            bwInitLoad.RunWorkerAsync()
        End If

        '查詢交易餘額Initialized.
        cbxTranSearchType.SelectedIndex = 0
        txtTranYear.Text = DateTime.Today.Year
        cbxTranMonth.Value = DateTime.Today.Month
        cbxTranQuarter.Value = Math.Ceiling(Convert.ToDecimal(DateTime.Today.Month / 3))

        '新客來源
        txtYear_newcust.Value = DateTime.Today.Year
        cbxMonth_newcust.Value = DateTime.Today.Month
        cbxQuarter_newcust.Value = Math.Ceiling(Convert.ToDecimal(DateTime.Today.Month / 3))
        cbxFindType_SelectionChangeCommitted(Nothing, Nothing)

        dtpOrderDateFrom.Value = Date.Today.AddMonths(-1)
        dtpOrderDateEnd.Value = DateTime.Today
    End Sub

    Sub LoadCustCatList()
        Dim lst = CustFactory.instance.GetCustCategories
        cbxCustCat.DataSource = lst
        lst.Insert(0, New customer_category() With {.cust_cat_name = "全部", .cat_code = "ALL"})
        cbxCustCat.DisplayMember = "cust_cat_name"
        cbxCustCat.ValueMember = "cat_code"
        cbxCustCat.SelectedIndex = 0
    End Sub

    Private Sub btnCustSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim frm As New Selectors.frmSelectCustomer
        'If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
        '    cbxCustName.Text = frm.returnCustomer.cust_id
        'End If
    End Sub
    Public Sub SearchOrders(Optional ByVal cust_id As String = "")
        LoadInit()
        'If Not String.IsNullOrEmpty(cust_id) Then
        '    cbxCustName.Value = cust_id
        'Else
        '    cust_id = cbxCustName.Value
        'End If
        'Dim order_no As String = txtOrdNo.Value
        'Dim orderStatus As String = cbxOrderStatus.Value
        'Dim balanceStatus As String = cbxBalanceStatus.Value

        'Dim qry = BeautyBase.OrderFactory.SearchOrders(order_no, cust_id, orderStatus, balanceStatus)
        'UltraDataSource1.Rows.SetCount(qry.Count)
        'For i As Integer = 0 To qry.Count - 1
        '    Dim item = qry(i)
        '    Dim dr = UltraDataSource1.Rows(i)
        '    With item
        '        dr.SetCellValue("pkey", .pkey)
        '        dr.SetCellValue("order_num", .order_num)
        '        dr.SetCellValue("cust_id", .cust_id)
        '        dr.SetCellValue("cust_name", .cust_name)
        '        dr.SetCellValue("phone_afterservice", .phone_afterservice)
        '        dr.SetCellValue("photoshot_compare", .photoshot_compare)

        '        dr.SetCellValue("payable_amount", .payable_amount)
        '        dr.SetCellValue("is_paidoff", .is_paidoff)
        '        dr.SetCellValue("is_closed", .is_closed)
        '        dr.SetCellValue("create_name", .create_name)
        '        dr.SetCellValue("create_date", .create_date)
        '        Dim intBalance As Integer = BeautyBase.OrderFactory.GetOrderBalance(.order_num)
        '        dr.SetCellValue("balance", intBalance)
        '    End With

        '    LoadChildBands(grdResult.Rows(i))
        'Next
    End Sub
    Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        SearchByCat()
    End Sub
    Dim pb As frmLoadingData = My.Forms.frmLoadingData
    Dim strCat As String = ""
    Sub SearchByCat()
        If Not bwLoading.IsBusy Then
            SearchType = "客戶類別"
            pb.ShowLoadingBar("客戶類別查詢中...")
            strCat = cbxCustCat.Value
            bwLoading.RunWorkerAsync()
        End If
        
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Sub LoadChildBands(ByVal dr As UltraGridRow)
        Dim pkey As Guid = dr.Cells("pkey").Value
        Dim crows = BeautyBase.OrderFactory.GetOrderItemsByOrderPkey(pkey)
        dsBasicInfo.Rows(dr.Index).GetChildRows("ord010_items").SetCount(crows.Count)
        For i As Integer = 0 To crows.Count - 1
            With dr.ChildBands("ord010_items").Rows(i)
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
            End With
        Next

        dsBasicInfo.Rows(dr.Index).GetChildRows("ord010_balance").SetCount(crows.Count)
        For i As Integer = 0 To crows.Count - 1
            With dr.ChildBands("ord010_balance").Rows(i)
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
            End With
        Next

        Dim orderno As String = dr.Cells("order_num").Value
        Dim qryPayments = BeautyBase.OrderFactory.GetOrderPaymentsByOrderNum(orderno)
        dsBasicInfo.Rows(dr.Index).GetChildRows("ord010_payment").SetCount(qryPayments.Count)
        For i As Integer = 0 To qryPayments.Count - 1
            With dr.ChildBands("ord010_payment").Rows(i)
                .Cells("pkey").Value = qryPayments(i).pkey
                .Cells("payment_descr").Value = qryPayments(i).payment_descr
                .Cells("payment_type").Value = qryPayments(i).payment_type
                .Cells("order_num").Value = qryPayments(i).order_num
                .Cells("create_name").Value = qryPayments(i).create_name
                .Cells("create_date").Value = qryPayments(i).create_date
                .Cells("create_id").Value = qryPayments(i).create_id
                .Cells("amount").Value = qryPayments(i).amount
            End With
        Next
    End Sub
    Private Sub grdResult_BeforeRowExpanded(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CancelableRowEventArgs) Handles grdResult.BeforeRowExpanded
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

    Private Sub grdResult_AfterRowActivate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles grdResult.AfterRowActivate
        If grdResult.ActiveRow.Band.ParentBand Is Nothing Then
            UltraToolbarsManager1.Tools("mnuConsult").SharedProps.Enabled = True
            UltraToolbarsManager1.Tools("mnuModifyOrder").SharedProps.Enabled = True
            UltraToolbarsManager1.Tools("mnuPrint").SharedProps.Enabled = True
            UltraToolbarsManager1.Tools("mnuCustInfo").SharedProps.Enabled = True
            'If grdResult.ActiveRow.GetCellValue("is_closed") Then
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
        If e.Row.Band.ParentBand Is Nothing Then
            If Not Emp.Permission("Cust", Emp.enuPermissionType.enable_access) Then
                Factory.AccessDeny()
                Exit Sub
            End If

            If grdResult.ActiveRow.Band.ParentBand Is Nothing Then
                Dim cust_id As String = grdResult.ActiveRow.Cells("cust_id").Value

                Dim frm As New frmCustProfile(cust_id)
                AddHandler frm.OnUpdateCompleted, AddressOf OnCustomerUpdateCompleted
                frm.Show(My.Forms.main)
                'Me.Close()
            End If

        End If
    End Sub

    Sub OnCustomerUpdateCompleted(ByVal sender As Object, ByVal rs As ReturnStatus)
        Dim cust As customer = sender
        If rs.IsSuccess Then
            btnFind1.PerformClick()

            'If cust IsNot Nothing Then
            '    Dim custID As String = cust.cust_id
            '    Dim dr = grdResult.Rows.Where(Function(p) p.Cells("cust_id").Value = custID).FirstOrDefault()
            '    If dr IsNot Nothing Then
            '        With dr
            '            dr.Tag = cust
            '            .Cells("cust_name").Value = cust.cust_name
            '            .Cells("cust_cat_name").Value = cust.cust_cat_name
            '            .Cells("sex").Value = cust.sex
            '            .Cells("email").Value = cust.email
            '            .Cells("address").Value = cust.address
            '            .Cells("birthday").Value = cust.birthday
            '            .Cells("phone_home").Value = cust.phone_home
            '            .Cells("phone_mobile").Value = cust.phone_mobile
            '            .Cells("phone_work").Value = cust.phone_work
            '        End With
            '    End If
            'End If
        End If
    End Sub
    Private Sub grdResult_ClickCellButton(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdResult.ClickCellButton
        If e.Cell.Row.Band.ParentBand Is Nothing Then
            Select Case e.Cell.Column.Key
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
        If e.Row.ParentRow Is Nothing Then
            'If e.Row.GetCellValue("is_closed") IsNot DBNull.Value AndAlso e.Row.GetCellValue("is_closed") Then
            '    e.Row.Cells("btnStatus").ButtonAppearance.ForeColor = Color.FromArgb(255, 128, 128, 128)
            'Else
            '    e.Row.Cells("btnStatus").ButtonAppearance.ForeColor = Color.Black
            'End If
        End If
    End Sub

    Public Sub SwitchTab(ByVal tabIndex As Integer)
        tabCtrl.Tabs(tabIndex - 1).Selected = True

    End Sub

    Dim SearchType As String = ""
    Dim strCustNO As String = ""
    Dim strCustName As String = ""
    Dim strBirthday As String = ""
    Dim strPhone As String = ""
    Dim strEmail As String = ""
    Dim strAddress As String = ""
    Dim strYear As String = "", strMonth As String = "", strDay As String = ""
    Dim PortraitContract As Boolean? = Nothing
    Dim PortraitContractDescription As String = ""
    Dim AccountDisabled As Boolean? = Nothing
    Private Sub UltraButton2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFind1.Click
       
        strCustNO = txtCustNo.Value
        strCustName = txtCustName.Value
        strBirthday = ""
        strPhone = txtPhone.Value
        strEmail = txtEmail.Value
        strAddress = txtAddress.Value
        PortraitContract = chkPortraitContract.Checked
        PortraitContractDescription = txtPortraitContractDescription.Text & ""
        AccountDisabled = chkAccountDisabled.Checked

        If txtDOB.Value IsNot DBNull.Value Then
            Dim strDOB As String = txtDOB.Value
            strYear = strDOB.Split("年")(0)
            If Not String.IsNullOrEmpty(strYear) Then
                strYear = Convert.ToInt32(strYear) + 1911
            End If
            Dim strYear1 = strDOB.Split("年")(1)
            strMonth = strYear1.Split("月")(0)
            Dim strMonth1 = strYear1.Split("月")(1)
            strDay = strMonth1.Split("日")(0)
            'strBirthday = CType(txtDOB.Value, Date).AddYears(11)
        End If
        If Not bwLoading.IsBusy Then
            SearchType = "基本資料"
            pb.ShowLoadingBar("資料查詢中...")
            bwLoading.RunWorkerAsync()
        End If

        
    End Sub

    Private Sub grdCat_DoubleClickRow(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles grdCat.DoubleClickRow
        If e.Row.Band.ParentBand Is Nothing Then
            If Not Emp.Permission("Cust", Emp.enuPermissionType.enable_access, True) Then
                Exit Sub
            End If

            If grdCat.ActiveRow.Band.ParentBand Is Nothing Then
                Dim cust_id As String = grdCat.ActiveRow.Cells("cust_id").Value

                Dim frm As New frmCustProfile(cust_id)
                AddHandler frm.OnUpdateCompleted, AddressOf OnCustomerUpdateCompleted
                frm.Show(My.Forms.main)
                'Me.Close()
            End If

        End If
    End Sub

    Private Sub cbxSource_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxSource.SelectionChangeCommitted
        If cbxSource.Value = "其他" Then
            txtSourceOther.Enabled = True
            txtSourceOther.Focus()
            txtSourceOther.SelectAll()
        Else
            txtSourceOther.Enabled = False
            txtSourceOther.Text = String.Empty
        End If
    End Sub

    Dim strSource As String = ""
    Dim strOther As String = ""
    Dim not_order As Boolean
    Private Sub btnSourceSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSourceSearch.Click
        If Not bwInitLoad.IsBusy Then
            pb.ShowLoadingBar("客戶來源查詢中...")
            SearchType = "客戶來源"
            strSource = cbxSource.Value
            strOther = txtSourceOther.Value
            not_order = cbxMissingOrder.Checked

            bwLoading.RunWorkerAsync()
        End If
        
        
    End Sub


    Private Sub grdSource_DoubleClickRow_1(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles grdSource.DoubleClickRow
        If e.Row.Band.ParentBand Is Nothing Then
            If Not Emp.Permission("Cust", Emp.enuPermissionType.enable_access, True) Then
                Exit Sub
            End If

            If grdSource.ActiveRow.Band.ParentBand Is Nothing Then
                Dim cust_id As String = grdSource.ActiveRow.Cells("cust_id").Value

                Dim frm As New frmCustProfile(cust_id)
                AddHandler frm.OnUpdateCompleted, AddressOf OnCustomerUpdateCompleted
                frm.Show(My.Forms.main)
                'Me.Close()
            End If

        End If
    End Sub

    Dim ordDateFrom As Date = Nothing
    Dim ordDateEnd As Date = Nothing
    Private Sub btnTranDateFind_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnTranDateFind.Click
        
        If Not bwLoading.IsBusy Then
            pb.ShowLoadingBar("訂單交易日期 查詢中...")
            SearchType = "訂單交易日期"
            ordDateFrom = dtpOrderDateFrom.Value
            ordDateEnd = dtpOrderDateEnd.Value
            bwLoading.RunWorkerAsync()
        End If
        
    End Sub

    Private Sub grdTranDate_DoubleClickRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles grdTranDate.DoubleClickRow
        If e.Row.Band.ParentBand Is Nothing Then
            If Not Emp.Permission("Cust", Emp.enuPermissionType.enable_access, True) Then
                Exit Sub
            End If

            If grdTranDate.ActiveRow.Band.ParentBand Is Nothing Then
                Dim cust_id As String = grdTranDate.ActiveRow.Cells("cust_id").Value

                Dim frm As New frmCustProfile(cust_id)
                AddHandler frm.OnUpdateCompleted, AddressOf OnCustomerUpdateCompleted
                frm.Show()
                'Me.Close()
            End If

        End If
    End Sub

    Dim startAmount As String = ""
    Dim endAmount As String = ""
    Dim startDate As Date = Nothing
    Dim endDate As Date = Nothing
    Private Sub btnFindBOrdAmount_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFindBOrdAmount.Click
        startAmount = txtAmountStart.Value
        endAmount = txtAmountEnd.Value
        Dim tranSearchType = cbxTranSearchType.Value

        Dim intYear As Integer, intMonth As Integer

        If Not Integer.TryParse(txtTranYear.Value, intYear) Then
            MessageBox.Show("無效查詢年份", "查詢提示")
            Exit Sub
        End If
        Select Case tranSearchType
            Case "M"
                If cbxTranMonth.SelectedIndex < 0 Then
                    MessageBox.Show("月份查詢必須選取月份", "查詢提示")
                    Exit Sub
                End If
                intMonth = cbxTranMonth.Value
                startDate = New DateTime(intYear, intMonth, 1)
                endDate = startDate.AddMonths(1).AddDays(-1)
            Case "Q"
                If cbxTranQuarter.SelectedIndex < 0 Then
                    MessageBox.Show("按季查詢必須選取季別", "查詢提示")
                    Exit Sub
                End If
                Dim intQuarter As Integer = cbxTranQuarter.Value
                Select Case intQuarter
                    Case 1
                        startDate = New DateTime(intYear, 1, 1)
                    Case 2
                        startDate = New DateTime(intYear, 4, 1)
                    Case 3
                        startDate = New DateTime(intYear, 7, 1)
                    Case 4
                        startDate = New DateTime(intYear, 10, 1)

                End Select
                endDate = startDate.AddMonths(3).AddDays(-1)
            Case "Y"
                startDate = New DateTime(intYear, 1, 1)
                endDate = startDate.AddYears(1).AddDays(-1)
        End Select

        If Not bwLoading.IsBusy Then
            pb.ShowLoadingBar("訂單交易金額 查詢中...")
            SearchType = "訂單交易金額"
            bwLoading.RunWorkerAsync()
        End If
        
    End Sub

    Private Sub txtAmountStart_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAmountStart.Enter
        CType(sender, UltraTextEditor).SelectAll()
    End Sub

    Private Sub grdOrdAmount_DoubleClickRow(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles grdOrdAmount.DoubleClickRow
        If e.Row.Band.ParentBand Is Nothing Then
            If Not Emp.Permission("Cust", Emp.enuPermissionType.enable_access, True) Then
                Exit Sub
            End If

            If CType(sender, UltraGrid).ActiveRow.Band.ParentBand Is Nothing Then
                Dim cust_id As String = CType(sender, UltraGrid).ActiveRow.Cells("cust_id").Value

                Dim frm As New frmCustProfile(cust_id)
                AddHandler frm.OnUpdateCompleted, AddressOf OnCustomerUpdateCompleted
                frm.ShowDialog()
                'Me.Close()
            End If

        End If
    End Sub

    Private Sub btnSupCategory_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSupCategory.Click
        Select Case cbxItemType.Value
            Case "P"
                Dim frm As New Selectors.frmSelectTreatment
                If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
                    txtOrdItem.Tag = frm
                    Dim strValue As String = ""

                    If frm.master_no IsNot Nothing Then
                        If String.IsNullOrEmpty(strValue) Then
                            strValue = frm.master_no.item_name
                        Else
                            strValue &= "/" & frm.master_no.item_name
                        End If
                    End If
                    If frm.item_no IsNot Nothing Then
                        If String.IsNullOrEmpty(strValue) Then
                            strValue = frm.item_no.item_name
                        Else
                            strValue &= "/" & frm.item_no.item_name
                        End If
                    End If
                    If frm.detail_no IsNot Nothing Then
                        If String.IsNullOrEmpty(strValue) Then
                            strValue = frm.detail_no.detail_name
                        Else
                            strValue &= "/" & frm.detail_no.detail_name
                        End If
                    End If
                    txtOrdItem.Text = String.Format(strValue)
                    'Dim pkey_root As Guid = frm.item_root
                    'Dim master_no As String = frm.master_no
                    'Dim item_no As String = frm.item_no
                    'Dim detail_no As String = frm.detail_no
                    'Dim lst = CustFactory.instance.GetCustomersByOrderItem(pkey_root, master_no, item_no, detail_no)
                End If
            Case "B"
                Dim frm As New Selectors.frmSelectProdItems
                If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
                    txtOrdItem.Tag = frm
                    Dim strValue As String = ""
                    strValue = String.Format("{0}/{1}", frm.prodItem.prod_sub_cat, frm.prodItem.prod_name)
                    txtOrdItem.Text = strValue
                End If
        End Select
    End Sub

    Dim pkey_root As Guid = Guid.Empty
    Dim master_no As String = ""
    Dim item_no As String = ""
    Dim part_no As String = ""
    Dim detail_no As String = ""
    Dim prod_no As String = ""
    Private Sub UltraButton5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UltraButton5.Click
        If txtOrdItem.Tag IsNot Nothing Then
            If txtOrdItem.Tag.GetType() Is GetType(Selectors.frmSelectTreatment) Then
                Dim frm As Selectors.frmSelectTreatment = txtOrdItem.Tag
                pkey_root = Guid.Empty

                master_no = ""
                If frm.master_no IsNot Nothing Then
                    master_no = frm.master_no.heal_no
                End If

                item_no = ""
                If frm.item_no IsNot Nothing Then
                    item_no = frm.item_no.heal_item_no
                End If
                detail_no = ""
                If frm.detail_no IsNot Nothing Then
                    detail_no = frm.detail_no.heal_detail_no
                End If
                If Not bwLoading.IsBusy Then
                    pb.ShowLoadingBar("購買產品 查詢中...")
                    SearchType = "購買產品-H"
                    bwLoading.RunWorkerAsync()
                End If

                
            ElseIf txtOrdItem.Tag.GetType() Is GetType(Selectors.frmSelectProdItems) Then
                prod_no = ""
                Dim frm As Selectors.frmSelectProdItems = txtOrdItem.Tag
                If Not frm.prodItem Is Nothing Then
                    prod_no = frm.prodItem.prod_no
                    If Not bwLoading.IsBusy Then
                        pb.ShowLoadingBar("購買產品 查詢中...")
                        SearchType = "購買產品-P"
                        bwLoading.RunWorkerAsync()
                    End If

                End If
            End If
        Else
            MessageBox.Show("請先選取訂購項目", "查詢提示", MessageBoxButtons.OK)
        End If
    End Sub

    Private Sub grdOrdItem_DoubleClickRow(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles grdOrdItem.DoubleClickRow
        If e.Row.Band.ParentBand Is Nothing Then
            If Not Emp.Permission("Cust", Emp.enuPermissionType.enable_access, True) Then
                Exit Sub
            End If

            If CType(sender, UltraGrid).ActiveRow.Band.ParentBand Is Nothing Then
                Dim cust_id As String = CType(sender, UltraGrid).ActiveRow.Cells("cust_id").Value

                Dim frm As New frmCustProfile(cust_id)
                AddHandler frm.OnUpdateCompleted, AddressOf OnCustomerUpdateCompleted
                frm.ShowDialog()
                'Me.Close()
            End If

        End If
    End Sub

    Private Sub cbxSearchType_SelectionChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxTranSearchType.SelectionChanged
        If cbxTranSearchType.SelectedIndex > -1 Then
            Dim strSelect As String = cbxTranSearchType.Value
            Select Case strSelect
                Case "M"
                    cbxTranMonth.Visible = True
                    cbxTranQuarter.Visible = False
                Case "Q"
                    cbxTranMonth.Visible = False
                    cbxTranQuarter.Visible = True
                Case "Y"
                    cbxTranMonth.Visible = False
                    cbxTranQuarter.Visible = False
            End Select
        End If
    End Sub

    Private Sub cbxMissingOrder_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxMissingOrder.CheckedChanged

    End Sub

    Private Sub grdSource_ClickCellButton(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdSource.ClickCellButton
        Select Case e.Cell.Column.Key
            Case "reason_absent"
                Dim custObj = e.Cell.Row.Tag
                Dim frm As New frmCustUntranReason(custObj)
                If frm.ShowDialog() = Windows.Forms.DialogResult.OK Then
                    e.Cell.Value = frm.cust.reason_absent
                    e.Cell.Row.Tag = frm.cust
                End If
        End Select
    End Sub

    Private Sub btnNewCustFind_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnNewCustFind.Click
        Dim ftype As String = cbxFindType.Value
        Dim startDate As Date, endDate As Date
        Dim intYear As Integer = txtYear_newcust.Value
        Select Case ftype
            Case "M"
                Dim intMonth As Integer = cbxMonth_newcust.Value
                startDate = New Date(intYear, intMonth, 1)
                endDate = startDate.AddMonths(1).AddDays(-1)
            Case "Q"
                Dim intQuarter As Integer = cbxQuarter_newcust.Value
                startDate = New Date(intYear, 3 * (intQuarter - 1) + 1, 1)
                endDate = startDate.AddMonths(3).AddDays(-1)
            Case "Y"
                startDate = New Date(intYear, 1, 1)
                endDate = New Date(intYear, 12, 31)
        End Select

        Dim stype As Integer = IIf(cbxNewCustUntran.Checked, 0, 1)

        Dim newCustList = CustFactory.instance.GetNewCust(startDate, endDate, stype)
        Dim intOrdTotalPrice = OrderFactory.GetOrdTotalSalePrice(startDate, endDate)
        dsNewCust.Rows.SetCount(0)
        Dim dr = grdNewCust.Rows.Band.AddNew
        dr.Cells("new_count").Value = newCustList.Count
        dr.Cells("total_sale").Value = newCustList.Select(Function(p) p.sale_price).Sum()
        dr.Cells("ord_total").Value = intOrdTotalPrice
        dr.Cells("perc").Value = Math.Round((dr.Cells("total_sale").Value / intOrdTotalPrice) * 100, 1)

        dr.Update()
        dsNewCust.Rows(dr.Index).GetChildRows("cust").SetCount(newCustList.Count)

        For i As Integer = 0 To newCustList.Count - 1
            dr.Tag = newCustList(i)
            dr.ChildBands("cust").Rows(i).Cells("cust_id").Value = newCustList(i).cust_id
            dr.ChildBands("cust").Rows(i).Cells("cust_name").Value = newCustList(i).cust_name
            dr.ChildBands("cust").Rows(i).Cells("create_date").Value = newCustList(i).create_date
            If newCustList(i).sale_price IsNot Nothing Then
                dr.ChildBands("cust").Rows(i).Cells("sale_price").Value = newCustList(i).sale_price
            Else
                dr.ChildBands("cust").Rows(i).Cells("sale_price").Value = 0
            End If

            dr.ChildBands("cust").Rows(i).Cells("cust_cat_name").Value = newCustList(i).cust_cat_name
            dr.ChildBands("cust").Rows(i).Update()
        Next
    End Sub

    Private Sub cbxFindType_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxFindType.SelectionChangeCommitted
        Dim ftype As String = cbxFindType.Value
        Select Case ftype
            Case "M"
                cbxMonth_newcust.Visible = True
                cbxQuarter_newcust.Visible = False
            Case "Q"
                cbxMonth_newcust.Visible = False
                cbxQuarter_newcust.Visible = True
            Case "Y"
                cbxMonth_newcust.Visible = False
                cbxQuarter_newcust.Visible = False
        End Select
    End Sub

    Private Sub grdNewCust_BeforeRowExpanded(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CancelableRowEventArgs) Handles grdNewCust.BeforeRowExpanded
        Select Case e.Row.Band.Key
            Case "cust"
                Dim cust_id As String = e.Row.Cells("cust_id").Value
                Dim ftype As String = cbxFindType.Value
                Dim startDate As Date, endDate As Date
                Dim intYear As Integer = txtYear_newcust.Value
                Select Case ftype
                    Case "M"
                        Dim intMonth As Integer = cbxMonth_newcust.Value
                        startDate = New Date(intYear, intMonth, 1)
                        endDate = startDate.AddMonths(1).AddDays(-1)
                    Case "Q"
                        Dim intQuarter As Integer = cbxQuarter_newcust.Value
                        startDate = New Date(intYear, 3 * (intQuarter - 1) + 1, 1)
                        endDate = startDate.AddMonths(3).AddDays(-1)
                    Case "Y"
                        startDate = New Date(intYear, 1, 1)
                        endDate = New Date(intYear, 12, 31)
                End Select
                Dim custOrderItems = OrderFactory.GetOrderItemsByCustID(cust_id, startDate, endDate)
                dsNewCust.Rows(e.Row.ParentRow.Index).GetChildRows("cust")(e.Row.Index).GetChildRows("items").SetCount(custOrderItems.Count)
                For i As Integer = 0 To custOrderItems.Count - 1
                    Dim dr = e.Row.ChildBands("items").Rows(i)
                    With dr
                        .Tag = custOrderItems(i)
                        .Cells("cust_id").Value = custOrderItems(i).cust_id
                        .Cells("heal_detail_no").Value = custOrderItems(i).heal_detail_no
                        .Cells("prod_name").Value = custOrderItems(i).prod_name
                        .Cells("qty").Value = custOrderItems(i).qty
                        .Cells("sale_price").Value = custOrderItems(i).sale_price
                        .Cells("discount").Value = custOrderItems(i).discount


                        .Update()
                    End With

                Next
        End Select

    End Sub

    Private Sub grdNewCust_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdNewCust.AfterSelectChange
        If grdNewCust.ActiveRow IsNot Nothing AndAlso grdNewCust.ActiveRow.Band.Key = "cust" Then
            UltraToolbarsManager1.Tools("mnuCustInfo").SharedProps.Enabled = True
        Else
            UltraToolbarsManager1.Tools("mnuCustInfo").SharedProps.Enabled = False
        End If
    End Sub

    Private Sub grdNewCust_DoubleClickRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles grdNewCust.DoubleClickRow
        If grdNewCust.ActiveRow IsNot Nothing Then
            e.Row.Expanded = Not e.Row.Expanded
        End If
    End Sub

    Private Sub bwLoading_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoading.DoWork
        Select Case SearchType
            Case "基本資料"
                e.Result = CustFactory.instance.GetCustomersByCriteria(strCustNO, strCustName, strYear, strMonth, strDay, strPhone, strEmail, strAddress, PortraitContract, PortraitContractDescription, AccountDisabled)
            Case "客戶類別"
                e.Result = CustFactory.instance.GetCustomersByCategory(strCat)
            Case "客戶來源"
                e.Result = CustFactory.instance.GetCustomersBySourceFrom(strSource, strOther, not_order)
            Case "訂單交易日期"
                e.Result = CustFactory.instance.GetCustomersByOrderDate(ordDateFrom, ordDateEnd)
            Case "訂單交易金額"
                e.Result = CustFactory.instance.GetCustomersByOrderAmount(startDate, endDate, startAmount, endAmount)
            Case "購買產品-H"
                e.Result = OrderFactory.GetOrderItemsByOrd010(pkey_root, master_no, item_no, part_no, detail_no)
            Case "購買產品-P"
                e.Result = OrderFactory.GetOrderItemsByOrd020(prod_no)
        End Select
    End Sub

    Private Sub bwLoading_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoading.RunWorkerCompleted
        BeginInvoke(Sub()
                        Try
                            Select Case SearchType
                                Case "購買產品-H"
                                    Dim lst = e.Result
                                    dsOrdItem.Rows.Clear()
                                    dsOrdItem.Rows.SetCount(lst.Count)
                                    For i As Integer = 0 To lst.Count - 1
                                        Dim gr = grdOrdItem.Rows(i)
                                        Dim dr As UltraDataRow = gr.ListObject
                                        gr.Tag = lst(i)
                                        dr.Tag = lst(i)
                                        With gr
                                            .Cells("cust_id").Value = lst(i).cust_id
                                            .Cells("cust_name").Value = lst(i).cust_name
                                            .Cells("cat_name").Value = lst(i).cat_name
                                            .Cells("item_id").Value = lst(i).item_id
                                            .Cells("item_name").Value = lst(i).item_name
                                            .Cells("item_count").Value = lst(i).item_count
                                            .Cells("order_count").Value = lst(i).order_count
                                            .Cells("sale_price").Value = lst(i).sale_price
                                            .Cells("item_qty").Value = lst(i).item_qty
                                            .Update()
                                        End With
                                        gr.Update()
                                    Next
                                    lblProdCount.Text = String.Format(" ({0} 筆 產品項目)", lst.Count.ToString("#,##0"))
                                Case "購買產品-P"
                                    Dim lst = e.Result
                                    dsOrdItem.Rows.Clear()
                                    dsOrdItem.Rows.SetCount(lst.Count)
                                    For i As Integer = 0 To lst.Count - 1
                                        Dim gr = grdOrdItem.Rows(i)
                                        Dim dr As UltraDataRow = gr.ListObject

                                        gr.Tag = lst(i)
                                        dr.Tag = lst(i)

                                        With gr
                                            .Cells("cust_id").Value = lst(i).cust_id
                                            .Cells("cust_name").Value = lst(i).cust_name
                                            .Cells("cat_name").Value = lst(i).cat_name
                                            .Cells("item_id").Value = lst(i).item_id
                                            .Cells("item_name").Value = lst(i).item_name
                                            .Cells("item_count").Value = lst(i).item_count
                                            .Cells("order_count").Value = lst(i).order_count
                                            .Cells("sale_price").Value = lst(i).sale_price
                                            .Cells("item_qty").Value = lst(i).item_qty
                                            .Update()
                                        End With
                                        gr.Update()
                                    Next
                                    lblProdCount.Text = String.Format(" ({0} 筆 產品項目)", lst.Count.ToString("#,##0"))
                                Case "訂單交易金額"
                                    Dim lst As List(Of ord010) = e.Result
                                    dsTranAmount.Rows.Clear()
                                    dsTranAmount.Rows.SetCount(lst.Count)
                                    For i As Integer = 0 To lst.Count - 1
                                        Dim gr = grdOrdAmount.Rows(i)
                                        Dim dr As UltraDataRow = gr.ListObject
                                        gr.Tag = lst(i)
                                        dr.Tag = lst(i)
                                        With gr
                                            .Cells("pkey").Value = lst(i).pkey
                                            .Cells("cust_id").Value = lst(i).cust_id
                                            .Cells("cust_name").Value = lst(i).cust_name
                                            .Cells("order_num").Value = lst(i).order_num
                                            .Cells("payable_amount").Value = lst(i).payable_amount
                                            .Cells("is_closed").Value = lst(i).is_closed
                                            .Cells("create_name").Value = lst(i).create_name
                                            .Cells("create_date").Value = lst(i).create_date
                                            .Cells("balance").Value = lst(i).balance
                                            .Update()
                                        End With
                                        gr.Update()
                                    Next

                                    lblOrdAmountCount.Text = String.Format(" ({0} 筆 訂單交易)", lst.Count.ToString("#,##0"))
                                Case "訂單交易日期"
                                    Dim lst As List(Of ord010) = e.Result
                                    dsTranDate.Rows.Clear()
                                    dsTranDate.Rows.SetCount(lst.Count)
                                    For i As Integer = 0 To lst.Count - 1
                                        Dim gr = grdTranDate.Rows(i)
                                        Dim dr As UltraDataRow = gr.ListObject
                                        gr.Tag = lst(i)
                                        dr.Tag = lst(i)

                                        With gr
                                            .Cells("pkey").Value = lst(i).pkey
                                            .Cells("cust_id").Value = lst(i).cust_id
                                            .Cells("cust_name").Value = lst(i).cust_name
                                            .Cells("order_num").Value = lst(i).order_num
                                            .Cells("payable_amount").Value = lst(i).payable_amount
                                            .Cells("is_closed").Value = lst(i).is_closed
                                            .Cells("create_name").Value = lst(i).create_name
                                            .Cells("create_date").Value = lst(i).create_date
                                            .Cells("balance").Value = lst(i).balance
                                            .Update()
                                        End With
                                        gr.Update()
                                    Next
                                    lblOrdDateCount.Text = String.Format(" ({0} 筆 訂單交易)", lst.Count.ToString("#,##0"))
                                Case "客戶來源"
                                    Dim lst As List(Of customer) = e.Result
                                    dsSource.Rows.Clear()
                                    dsSource.Rows.SetCount(lst.Count)
                                    For i As Integer = 0 To lst.Count - 1
                                        Dim gr = grdSource.Rows(i)
                                        Dim dr As UltraDataRow = gr.ListObject
                                        With gr
                                            .Tag = lst(i)
                                            dr.Tag = lst(i)

                                            .Cells("cust_id").Value = lst(i).cust_id
                                            .Cells("cust_name").Value = lst(i).cust_name
                                            .Cells("source_from").Value = lst(i).source_from
                                            .Cells("source_from_other").Value = lst(i).source_from_other
                                            .Cells("reason_absent").Value = lst(i).reason_absent
                                            .Update()
                                        End With
                                        gr.Update()
                                    Next
                                    lblSourceCount.Text = String.Format(" (共 {0} 筆客戶資料)", lst.Count.ToString())
                                Case "客戶類別"
                                    Dim lst As List(Of customer) = e.Result
                                    dsBasicInfo.Rows.Clear()
                                    dsBasicInfo.Rows.SetCount(lst.Count)
                                    For i As Integer = 0 To lst.Count - 1
                                        Dim gr = grdCat.Rows(i)
                                        Dim dr As UltraDataRow = gr.ListObject
                                        With gr
                                            .Tag = lst(i)
                                            dr.Tag = lst(i)

                                            .Cells("cust_id").Value = lst(i).cust_id
                                            .Cells("cust_cat_name").Value = lst(i).cust_cat_name
                                            .Cells("cust_name").Value = lst(i).cust_name
                                            .Cells("sex").Value = lst(i).sex
                                            .Cells("phone_home").Value = lst(i).phone_home
                                            .Cells("phone_work").Value = lst(i).phone_work
                                            .Cells("phone_mobile").Value = lst(i).phone_mobile
                                            .Cells("email").Value = lst(i).email
                                            '.Cells("birthday").Value = lst(i).birthday
                                            .Cells("address").Value = lst(i).address
                                            .Cells("sBirthday").Value = lst(i).sBirthday
                                            If lst(i).init_treatment_date.HasValue Then
                                                .Cells("init_treatment_date").Value = lst(i).init_treatment_date.Value.ToString("yyyy年MM月dd日")
                                            End If
                                            .Update()
                                        End With
                                        gr.Update()
                                    Next
                                    lblCatCount.Text = String.Format(" ( {0} 筆 客戶資料)", lst.Count.ToString("#,##0"))
                                Case "基本資料"
                                    Dim lst As List(Of customer) = e.Result ' CustFactory.instance.GetCustomersByCriteria(strCustNO, strCustName, strYear, strMonth, strDay, strPhone, strEmail, strAddress)
                                    dsBasicInfo.Rows.Clear()
                                    dsBasicInfo.Rows.SetCount(lst.Count)
                                    For i As Integer = 0 To lst.Count - 1
                                        Dim gr = grdResult.Rows(i)
                                        Dim dr As UltraDataRow = gr.ListObject
                                        With gr
                                            .Tag = lst(i)
                                            dr.Tag = lst(i)

                                            .Cells("cust_id").Value = lst(i).cust_id
                                            .Cells("cust_cat_name").Value = lst(i).cust_cat_name
                                            .Cells("cust_name").Value = lst(i).cust_name
                                            .Cells("sex").Value = lst(i).sex
                                            .Cells("phone_home").Value = lst(i).phone_home
                                            .Cells("phone_work").Value = lst(i).phone_work
                                            .Cells("phone_mobile").Value = lst(i).phone_mobile
                                            .Cells("email").Value = lst(i).email
                                            '.Cells("birthday").Value = lst(i).birthday
                                            .Cells("address").Value = lst(i).address
                                            .Cells("sBirthday").Value = lst(i).sBirthday
                                            If lst(i).init_treatment_date.HasValue Then
                                                .Cells("init_treatment_date").Value = lst(i).init_treatment_date.Value.ToString("yyyy年MM月dd日")
                                            End If


                                            If Not lst(i).PortraitContract.HasValue Then
                                                lst(i).PortraitContract = False
                                            End If
                                            .Cells("PortraitContract").Value = lst(i).PortraitContract
                                            .Cells("PortraitContractDescription").Value = lst(i).PortraitContractDescription

                                            .Cells("account_disabled").Value = lst(i).account_disabled

                                            .Update()


                                        End With

                                        gr.Update()
                                    Next
                                    lblCustCount.Text = String.Format(" ( {0} 筆 客戶資料)", lst.Count.ToString("#,##0"))
                            End Select
                        Catch ex As Exception
                        Finally
                            pb.Hide()
                        End Try

                    End Sub)
    End Sub

    Private Sub FrmCustSrch_KeyUp(sender As Object, e As KeyEventArgs) Handles MyBase.KeyUp
        Select Case e.KeyCode
            Case Keys.Enter
                btnFind1.PerformClick()
        End Select
    End Sub

    Private Sub bwInitLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwInitLoad.DoWork
        Dim lst = CustFactory.instance.GetCustCategories
        lst.Insert(0, New customer_category() With {.cust_cat_name = "全部", .cat_code = "ALL"})
        e.Result = lst
    End Sub

    Private Sub bwInitLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwInitLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim lst As List(Of customer_category) = e.Result
                        cbxCustCat.DataSource = lst

                        cbxCustCat.DisplayMember = "cust_cat_name"
                        cbxCustCat.ValueMember = "cat_code"
                        cbxCustCat.SelectedIndex = 0
                    End Sub)
    End Sub
End Class