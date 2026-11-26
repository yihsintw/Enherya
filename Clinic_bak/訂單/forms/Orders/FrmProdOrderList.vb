Imports Infragistics.Win.UltraWinToolbars
Imports Infragistics.Win
Imports BeautyDAL
Imports Infragistics.Win.UltraWinGrid
Imports BeautyBase

Public Class FrmProdOrderList

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuExit"
                Me.Close()
            Case "mnuDelete"
                If Not Emp.Permission("CustOrder", Emp.enuPermissionType.enable_delete) Then
                    Factory.DeleteDeny()
                    Exit Sub
                End If

                If grdResult.ActiveRow IsNot Nothing AndAlso grdResult.ActiveRow.Band.ParentBand Is Nothing Then
                    grdResult.ActiveRow.Delete(False)
                End If
            Case "mnuModifyOrder"
                If Not Emp.Permission("CustOrder", Emp.enuPermissionType.enable_modify) Then
                    Factory.ModifyDeny()
                    Exit Sub
                End If

                If grdResult.ActiveRow IsNot Nothing AndAlso grdResult.ActiveRow.Band.ParentBand Is Nothing Then
                    Dim dr As UltraGridRow = grdResult.ActiveRow
                    Dim orderP_num As String = dr.GetCellValue("orderP_num")
                    Dim frm As New frmProdOrderDetail
                    frm.FormMode = frmProdOrderDetail.enuFormMode.modify
                    frm.orderObj = dr.Tag
                    If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                        dr.Tag = frm.orderObj
                        With frm.orderObj
                            dr.Cells("cust_id").Value = .cust_id
                            dr.Cells("cust_name").Value = .cust_name
                            dr.Cells("sale_price").Value = .sale_price
                            dr.Cells("is_claimed").Value = .is_claimed
                            dr.Cells("is_closed").Value = .is_closed
                            dr.Cells("is_paidoff").Value = .is_paidoff
                            dr.Cells("update_date").Value = .update_date
                            dr.Cells("update_name").Value = .update_name
                            dr.Cells("emp_code").Value = .emp_code

                            dr.Cells("payment_type").Value = .payment_type
                        End With
                        LoadChildBands(dr)
                    End If
                    frm.Dispose()
                End If
            Case "mnuPrint"
                If grdResult.ActiveRow.Band.ParentBand Is Nothing Then
                    Dim ord_no As String = grdResult.ActiveRow.Cells("orderP_num").Value
                    Dim frm As New ReportViewer(ord_no, ReportViewer.enuFormName.ProdOrder)
                    frm.ShowDialog(Me)
                End If
            Case "mnuCustInfo"
                If grdResult.ActiveRow.Band.ParentBand Is Nothing Then
                    Dim cust_id As String = grdResult.ActiveRow.Cells("cust_id").Value

                    Dim frm As New frmCustProfile(cust_id)
                    frm.Show(My.Forms.MainMenu)
                    Me.Close()
                End If
            Case "mnuAdd"
                If Not Emp.Permission("CustOrder", Emp.enuPermissionType.enable_insert) Then
                    Factory.InsertDeny()
                    Exit Sub
                End If

                Dim frm As New frmProdOrderDetail
                If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                    Dim dr As UltraGridRow = grdResult.Rows.Band.AddNew
                    dr.Tag = frm.orderObj

                    dr.Cells("pkey").Value = frm.orderObj.pkey
                    dr.Cells("orderP_num").Value = frm.orderObj.orderP_num
                    dr.Cells("cust_id").Value = frm.orderObj.cust_id
                    dr.Cells("cust_name").Value = frm.orderObj.cust_name
                    dr.Cells("phone_home").Value = frm.orderObj.phone_home
                    dr.Cells("phone_mobile").Value = frm.orderObj.phone_mobile
                    dr.Cells("phone_work").Value = frm.orderObj.phone_work
                    dr.Cells("comment").Value = frm.orderObj.comment
                    dr.Cells("sale_price").Value = frm.orderObj.sale_price
                    dr.Cells("payment_type").Value = frm.orderObj.payment_type
                    dr.Cells("is_claimed").Value = frm.orderObj.is_claimed
                    dr.Cells("is_paidoff").Value = frm.orderObj.is_paidoff
                    dr.Cells("is_closed").Value = frm.orderObj.is_closed
                    dr.Cells("create_id").Value = frm.orderObj.create_id
                    dr.Cells("create_date").Value = frm.orderObj.create_date
                    dr.Cells("update_name").Value = frm.orderObj.update_name
                    dr.Cells("update_date").Value = frm.orderObj.update_date

                    Dim frmViewer As New ReportViewer(frm.orderObj.orderP_num, ReportViewer.enuFormName.ProdOrder)
                    frmViewer.Show(Me)
                End If
                frm.Dispose()
        End Select
    End Sub

    Sub OnOrderUpdateCompleted(ByVal sender As Object, ByVal order_num As String)
        Dim ordObj = BeautyBase.OrderFactory.GetOrderByOrderNum(order_num)
        'Dim dr = grdResult.Rows.Where(Function(p) p.Cells("order_num").Value = order_num).FirstOrDefault
        For x As Integer = 0 To UltraDataSource1.Rows.Count - 1
            Dim dr = UltraDataSource1.Rows(x)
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
                    Dim intBalance As Integer = BeautyBase.OrderFactory.GetOrderBalance(.order_num)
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

    Private Sub FrmAppointmentSearch_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        LoadInit()
        btnSearch.PerformClick()
    End Sub

    Sub LoadInit()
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
    End Sub

    Public Sub SearchOrders()
        LoadInit()
        Dim order_no As String = txtOrdNo.Value
        Dim orderStatus As String = cbxOrderStatus.Value
        Dim balanceStatus As String = cbxBalanceStatus.Value
        Dim cust_name As String = txtCustName.Value

        btnPrintList.Tag = Nothing

        Dim qry = BeautyBase.OrderFactory.SearchProdOrders(order_no, cust_name, orderStatus, balanceStatus)
        UltraDataSource1.Rows.SetCount(qry.Count)
        For i As Integer = 0 To qry.Count - 1
            Dim item = qry(i)
            'Dim dr = grdResult.Rows.Band.AddNew
            Dim dr = grdResult.Rows(i)
            dr.Tag = qry(i)

            With item
                dr.Cells("pkey").Value = qry(i).pkey
                dr.Cells("orderP_num").Value = qry(i).orderP_num
                dr.Cells("cust_id").Value = qry(i).cust_id
                dr.Cells("cust_name").Value = qry(i).cust_name
                dr.Cells("phone_home").Value = qry(i).phone_home
                dr.Cells("phone_mobile").Value = qry(i).phone_mobile
                dr.Cells("phone_work").Value = qry(i).phone_work
                dr.Cells("comment").Value = qry(i).comment
                dr.Cells("sale_price").Value = qry(i).sale_price
                dr.Cells("payment_type").Value = qry(i).payment_type
                dr.Cells("is_claimed").Value = qry(i).is_claimed
                dr.Cells("is_paidoff").Value = qry(i).is_paidoff
                dr.Cells("is_closed").Value = qry(i).is_closed
                'dr.Cells("create_id").Value = qry(i).create_id
                'dr.Cells("create_date").Value = qry(i).create_date
                dr.Cells("update_name").Value = qry(i).update_name
                dr.Cells("update_date").Value = qry(i).update_date
                dr.Cells("emp_code").Value = qry(i).emp_code
            End With

            LoadChildBands(dr)
        Next

        Dim dic As New Dictionary(Of String, Object)
        If dic.Keys.Contains("order_no") Then
            dic("order_no") = order_no
        Else
            dic.Add("order_no", order_no)
        End If
        If dic.Keys.Contains("orderStatus") Then
            dic("orderStatus") = orderStatus
        Else
            dic.Add("orderStatus", orderStatus)
        End If
        If dic.Keys.Contains("balanceStatus") Then
            dic("balanceStatus") = balanceStatus
        Else
            dic.Add("balanceStatus", balanceStatus)
        End If
        If dic.Keys.Contains("cust_name") Then
            dic("cust_name") = cust_name
        Else
            dic.Add("cust_name", cust_name)
        End If
        btnPrintList.Tag = dic
        btnPrintList.Enabled = True
    End Sub
    Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        SearchOrders()
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Sub LoadChildBands(ByVal dr As UltraGridRow)
        Dim orderP_num As String = dr.Cells("orderP_num").Value
        Dim crows = BeautyBase.OrderFactory.GetProdOrderItems(orderP_num)
        UltraDataSource1.Rows(dr.Index).GetChildRows("ord020_items").SetCount(crows.Count)
        dr.Cells("item_count").Value = crows.Count
        For i As Integer = 0 To crows.Count - 1
            UltraDataSource1.Rows(dr.Index).GetChildRows("ord020_items")(i).Tag = crows(i)
            'dr.ChildBands("ord020_items").Rows(i).Tag = crows(i)
            With UltraDataSource1.Rows(dr.Index).GetChildRows("ord020_items")(i)
                .SetCellValue("pkey", crows(i).pkey)
                .SetCellValue("orderP_num", crows(i).orderP_num)
                .SetCellValue("prod_no", crows(i).prod_no)
                .SetCellValue("prod_name", crows(i).prod_name)
                .SetCellValue("prod_spec", crows(i).prod_spec)
                .SetCellValue("prod_unit", crows(i).prod_unit)
                .SetCellValue("qty", crows(i).qty)
                .SetCellValue("unit_price", crows(i).unit_price)
            End With
        Next
    End Sub
    Private Sub grdResult_BeforeRowExpanded(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CancelableRowEventArgs) Handles grdResult.BeforeRowExpanded
        LoadChildBands(e.Row)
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
            UltraToolbarsManager1.Tools("mnuDelete").SharedProps.Enabled = True
        Else
            UltraToolbarsManager1.Tools("mnuConsult").SharedProps.Enabled = False
            UltraToolbarsManager1.Tools("mnuModifyOrder").SharedProps.Enabled = False
            UltraToolbarsManager1.Tools("mnuPrint").SharedProps.Enabled = False
            UltraToolbarsManager1.Tools("mnuCustInfo").SharedProps.Enabled = False
            UltraToolbarsManager1.Tools("mnuDelete").SharedProps.Enabled = False
        End If
    End Sub

    Private Sub grdResult_DoubleClickRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles grdResult.DoubleClickRow
        If e.Row.Band.ParentBand Is Nothing Then
            e.Row.Expanded = Not e.Row.Expanded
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
        'If e.Row.ParentRow Is Nothing Then
        '    If e.Row.GetCellValue("is_closed") IsNot DBNull.Value AndAlso e.Row.GetCellValue("is_closed") Then
        '        e.Row.Cells("btnStatus").ButtonAppearance.ForeColor = Color.FromArgb(255, 128, 128, 128)
        '    Else
        '        e.Row.Cells("btnStatus").ButtonAppearance.ForeColor = Color.Black
        '    End If
        'End If
    End Sub

    Private Sub UltraDataSource1_CellDataRequested(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinDataSource.CellDataRequestedEventArgs) Handles UltraDataSource1.CellDataRequested

    End Sub

    Private Sub grdResult_InitializeLayout(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.InitializeLayoutEventArgs) Handles grdResult.InitializeLayout

    End Sub

    Private Sub grdResult_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdResult.AfterSelectChange
        If grdResult.Selected.Rows.Count > 0 Then
            If grdResult.Selected.Rows(0).Band.ParentBand Is Nothing Then
                UltraToolbarsManager1.Tools("mnuModifyOrder").SharedProps.Enabled = True
                UltraToolbarsManager1.Tools("mnuPrint").SharedProps.Enabled = True
            Else
                UltraToolbarsManager1.Tools("mnuModifyOrder").SharedProps.Enabled = False
                UltraToolbarsManager1.Tools("mnuPrint").SharedProps.Enabled = False
            End If
        End If
    End Sub

    Private Sub grdResult_BeforeRowsDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs) Handles grdResult.BeforeRowsDeleted
        e.DisplayPromptMsg = False
        If Not Emp.Permission("CustOrder", Emp.enuPermissionType.enable_delete) Then
            Factory.DeleteDeny()
            e.Cancel = True
            Exit Sub
        End If

        If e.Rows(0).GetCellValue("is_claimed") OrElse e.Rows(0).GetCellValue("is_paidoff") Then
            MessageBox.Show(String.Format("訂單 [{0}]" & vbCrLf & "狀態: 已付清或已領款產品" & vbCrLf & "無法刪除此訂單", e.Rows(0).GetCellValue("orderP_num")), "系統警告")
            e.Cancel = True
            Exit Sub
        End If
        If MessageBox.Show(String.Format("訂單編號 [{0}]" & vbCrLf & "客戶姓名 [{1}]" & vbCrLf & vbCrLf & "確定刪除此訂單 ?", e.Rows(0).GetCellValue("orderP_num"), e.Rows(0).GetCellValue("cust_name")), "刪除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
            e.Cancel = True
        End If
    End Sub

    Private Sub UltraDataSource1_RowDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinDataSource.RowDeletedEventArgs) Handles UltraDataSource1.RowDeleted

    End Sub

    Private Sub UltraDataSource1_RowDeleting(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinDataSource.RowDeletingEventArgs) Handles UltraDataSource1.RowDeleting
        Dim orderP_num As String = e.Row.GetCellValue("orderP_num")
        Dim rs = BeautyBase.OrderFactory.DeleteOrder020(orderP_num)
        If rs.IsSuccess Then
            BeautyBase.Factory.ShowBalloonTip(String.Format("訂單 [{0}] 已成功刪除", e.Row.GetCellValue("orderP_num")))
        Else
            e.Cancel = True
            BeautyBase.Factory.ShowBalloonTip(rs.message, "刪除失敗")
        End If

    End Sub

    Private Sub btnPrintList_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrintList.Click
        If btnPrintList.Tag IsNot Nothing Then
            Dim dic As Dictionary(Of String, Object) = btnPrintList.Tag
            Dim order_no As String = dic("order_no")
            Dim orderStatus As String = dic("orderStatus")
            Dim balanceStatus As String = dic("balanceStatus")
            Dim cust_name As String = dic("cust_name")

            Dim rpt As New ReportViewer()
            rpt.LoadProdListParameters(ReportViewer.enuFormName.ProdList, dic)
            rpt.ShowDialog(Me)
        End If
    End Sub
End Class