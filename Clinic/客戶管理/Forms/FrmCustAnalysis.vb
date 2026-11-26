Imports Infragistics.Win.UltraWinToolbars
Imports Infragistics.Win
Imports BeautyDAL
Imports Infragistics.Win.UltraWinGrid
Imports BeautyBase
Imports Infragistics.Win.UltraWinDataSource

Public Class FrmCustAnalysis

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuExit"
                Me.Close()
            Case "mnuConsult"
                'If Not Emp.Permission("CustCst", Emp.enuPermissionType.enable_access, True) Then
                '    Exit Sub
                'End If

                'If grdResult.ActiveRow.Band.ParentBand Is Nothing Then
                '    Dim cust_id As String = grdResult.ActiveRow.Cells("cust_id").Value
                '    Dim frm As New FrmCustomerConsult
                '    frm.cust_id = cust_id
                '    frm.ShowDialog(Me)
                'End If
            Case "mnuTreatLog"
            Case "mnuPrint"
                '    If grdResult.ActiveRow.Band.ParentBand Is Nothing Then
                '        Dim ord_no As String = grdResult.ActiveRow.Cells("order_num").Value
                '        Dim frm As New ReportViewer(ord_no, ReportViewer.enuFormName.OrderAgreement)
                '        frm.ShowDialog(My.Forms.main)
                '    End If
            Case "mnuCustInfo"
                If Not Emp.Permission("Cust", Emp.enuPermissionType.enable_access) Then
                    Factory.AccessDeny()
                    Exit Sub
                End If

                Select Case tabCtrl.ActiveTab.Key
                    Case "oldcall"
                        If grdOldCustRecall.ActiveRow IsNot Nothing AndAlso grdOldCustRecall.ActiveRow.Band.ParentBand Is Nothing Then
                            Dim cust_id As String = grdOldCustRecall.ActiveRow.Cells("cust_id").Value

                            Dim frm As New frmCustProfile(cust_id)
                            AddHandler frm.OnUpdateCompleted, AddressOf OnCustomerUpdateCompleted
                            frm.Show(My.Forms.main)
                            'Me.Close()
                        End If
                    Case "oldsale"
                        If grdOldCustSale.ActiveRow IsNot Nothing AndAlso grdOldCustSale.ActiveRow.Band.ParentBand Is Nothing Then
                            Dim cust_id As String = grdOldCustSale.ActiveRow.Cells("cust_id").Value

                            Dim frm As New frmCustProfile(cust_id)
                            AddHandler frm.OnUpdateCompleted, AddressOf OnCustomerUpdateCompleted
                            frm.Show(My.Forms.main)
                            'Me.Close()
                        End If
                    Case "newsource"
                        If grdNewSourceFrom.ActiveRow IsNot Nothing Then
                            Dim cust_id As String = grdNewSourceFrom.ActiveRow.Cells("cust_id").Value
                            Dim frm As New frmCustProfile(cust_id)
                            AddHandler frm.OnUpdateCompleted, AddressOf OnCustomerUpdateCompleted
                            frm.Show(My.Forms.main)
                            'Me.Close()
                        End If
                End Select
            Case "mnuModifyOrder"
                Select Case tabCtrl.ActiveTab.Key
                    Case "oldsale"
                        Dim ord_no As String = grdOldCustSale.ActiveRow.Cells("order_num").Value
                        Dim frm As New frmOrderSheet()
                        AddHandler frm.OnUpdateCompleted, AddressOf OnOrderUpdateCompleted

                        frm.currentTreatMode = frmOrderSheet.enuTreatMode.Confirm
                        frm.ShowOrderInfo(ord_no)
                        frm.Show(Me)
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

    Private Sub FrmAppointmentSearch_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        InitLoad()

    End Sub

    Sub LoadInit()

    End Sub

    Sub LoadCustCatList()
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
    Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        SearchOrders()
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
    Private Sub grdResult_BeforeRowExpanded(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CancelableRowEventArgs)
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
        'If grdResult.ActiveRow.Band.ParentBand Is Nothing Then
        '    UltraToolbarsManager1.Tools("mnuConsult").SharedProps.Enabled = True
        '    UltraToolbarsManager1.Tools("mnuModifyOrder").SharedProps.Enabled = True
        '    UltraToolbarsManager1.Tools("mnuPrint").SharedProps.Enabled = True
        '    UltraToolbarsManager1.Tools("mnuCustInfo").SharedProps.Enabled = True
        '    'If grdResult.ActiveRow.GetCellValue("is_closed") Then
        '    '    UltraToolbarsManager1.Tools("mnuModifyOrder").SharedProps.Caption = "檢視訂單"
        '    'Else
        '    '    UltraToolbarsManager1.Tools("mnuModifyOrder").SharedProps.Caption = "修改訂單"
        '    'End If
        'Else
        '    UltraToolbarsManager1.Tools("mnuConsult").SharedProps.Enabled = False
        '    UltraToolbarsManager1.Tools("mnuModifyOrder").SharedProps.Enabled = False
        '    UltraToolbarsManager1.Tools("mnuPrint").SharedProps.Enabled = False
        '    UltraToolbarsManager1.Tools("mnuCustInfo").SharedProps.Enabled = False
        'End If
    End Sub

    Private Sub grdResult_DoubleClickRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs)
        'If e.Row.Band.ParentBand Is Nothing Then
        '    If Not Emp.Permission("Cust", Emp.enuPermissionType.enable_access) Then
        '        Factory.AccessDeny()
        '        Exit Sub
        '    End If

        '    If grdResult.ActiveRow.Band.ParentBand Is Nothing Then
        '        Dim cust_id As String = grdResult.ActiveRow.Cells("cust_id").Value

        '        Dim frm As New frmCustProfile(cust_id)
        '        AddHandler frm.OnUpdateCompleted, AddressOf OnCustomerUpdateCompleted
        '        frm.Show(My.Forms.main)
        '        'Me.Close()
        '    End If

        'End If
    End Sub

    Sub OnCustomerUpdateCompleted(ByVal sender As Object, ByVal rs As ReturnStatus)
        Dim cust As customer = sender
        If rs.IsSuccess Then
            If cust IsNot Nothing Then
                'Dim custID As String = cust.cust_id
                'Dim dr = grdResult.Rows.Where(Function(p) p.Cells("cust_id").Value = custID).FirstOrDefault()
                'If dr IsNot Nothing Then
                '    With dr
                '        dr.Tag = cust
                '        .Cells("cust_name").Value = cust.cust_name
                '        .Cells("cust_cat_name").Value = cust.cust_cat_name
                '        .Cells("sex").Value = cust.sex
                '        .Cells("email").Value = cust.email
                '        .Cells("address").Value = cust.address
                '        .Cells("birthday").Value = cust.birthday
                '        .Cells("phone_home").Value = cust.phone_home
                '        .Cells("phone_mobile").Value = cust.phone_mobile
                '        .Cells("phone_work").Value = cust.phone_work
                '    End With
                'End If
            End If
        End If
    End Sub
    Private Sub grdResult_ClickCellButton(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs)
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

    Private Sub grdResult_InitializeRow(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.InitializeRowEventArgs)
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

    Private Sub grdResult_DoubleClickRow_1(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs)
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

    Private Sub grdUnTrans_DoubleClickRow(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs)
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

    Private Sub grdOrdItem_DoubleClickRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs)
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



    Private Sub grdResult_ClickCellButton_1(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs)

    End Sub

    Private Sub grdTrack_ClickCellButton(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs)
        Select Case e.Cell.Column.Key
            Case "cmt_count"
                Dim frm As New frmCommentAfterOperate
                frm.heal_detail_no = e.Cell.Row.Cells("heal_detail_no").Value
                frm.pkey_item = e.Cell.Row.Cells("pkey").Value
                If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
                    e.Cell.Value = frm.GetCommentCount
                End If
        End Select
    End Sub



    Private Sub grdUnTrans_ClickCellButton(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs)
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

    Dim pb As frmLoadingData = My.Forms.frmLoadingData

    Private Sub tabCtrl_ActiveTabChanged(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinTabControl.ActiveTabChangedEventArgs) Handles tabCtrl.ActiveTabChanged
        UltraToolbarsManager1.Tools("mnuCustInfo").SharedProps.Enabled = False
        UltraToolbarsManager1.Tools("mnuTreatLog").SharedProps.Enabled = False
        UltraToolbarsManager1.Tools("mnuModifyOrder").SharedProps.Enabled = False
        'mnuTreatLog
        Select Case e.Tab.Index
            Case 1
                UltraToolbarsManager1.Tools("mnuModifyOrder").SharedProps.Visible = True
                'UltraToolbarsManager1.Tools("mnuTreatLog").SharedProps.Visible = True
            Case Else
                UltraToolbarsManager1.Tools("mnuModifyOrder").SharedProps.Visible = False
                UltraToolbarsManager1.Tools("mnuTreatLog").SharedProps.Visible = False
        End Select

        Select Case e.Tab.Key
            Case "oldcall"
                'lblOldRecallDesc.Text = String.Format(lblOldRecallDesc.Text, Date.Today.AddMonths(-6).ToString("yyyy/MM/dd"))
                'If Not bwOldCustRecall.IsBusy Then
                '    pb.ShowLoadingBar()
                '    bwOldCustRecall.RunWorkerAsync()
                'End If
            Case "oldsale"
                txtOldSaleYear.Text = Date.Today.Year
                cboOldSaleMonth.Value = Date.Today.Month
            Case "newsource"
                txtNewSourceYear.Text = Date.Today.Year
                cboNewSourceMonth.Value = Date.Today.Month
        End Select
    End Sub

    Private Sub lblOldCallCount_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lblOldCallCount.Click

    End Sub

    Private Sub grdOldCustRecall_AfterRowActivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdOldCustRecall.AfterRowActivate

    End Sub

    Private Sub grdOldCustRecall_AfterSelectChange(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdOldCustRecall.AfterSelectChange
        If grdOldCustRecall.ActiveRow IsNot Nothing Then
            UltraToolbarsManager1.Tools("mnuCustInfo").SharedProps.Enabled = True
        Else
            UltraToolbarsManager1.Tools("mnuCustInfo").SharedProps.Enabled = False
        End If
    End Sub

    Private Sub cboOldSaleSearchType_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboOldSaleSearchType.SelectionChangeCommitted
        If cboOldSaleSearchType.Value = "S" Then
            txtOldSaleYear.Enabled = True
            cboOldSaleMonth.Enabled = True
        Else
            txtOldSaleYear.Text = Date.Today.Year
            txtOldSaleYear.Enabled = False
            cboOldSaleMonth.Value = Date.Today.Month
            cboOldSaleMonth.Enabled = False
        End If
    End Sub

    Private Sub UltraButton3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UltraButton3.Click
        Dim yr As Integer = txtOldSaleYear.Text
        Dim mn As Integer
        If cboOldSaleSearchType.Value = "P" Then
            mn = Date.Today.Month
        Else
            mn = cboOldSaleMonth.Value
        End If

        If Not bwOldCustSale.IsBusy Then
            pb.ShowLoadingBar()
            bwOldCustSale.RunWorkerAsync(New Object() {yr, mn})
        End If
        
    End Sub

    Private Sub grdOldCustSale_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdOldCustSale.AfterSelectChange
        If grdOldCustSale.ActiveRow IsNot Nothing AndAlso grdOldCustSale.ActiveRow.Band.Key = "ord010" Then
            UltraToolbarsManager1.Tools("mnuCustInfo").SharedProps.Enabled = True
        Else
            UltraToolbarsManager1.Tools("mnuCustInfo").SharedProps.Enabled = False
        End If
        If grdOldCustSale.ActiveRow IsNot Nothing AndAlso grdOldCustSale.ActiveRow.Band.Key = "ordItems" Then
            UltraToolbarsManager1.Tools("mnuModifyOrder").SharedProps.Enabled = True
        Else
            UltraToolbarsManager1.Tools("mnuModifyOrder").SharedProps.Enabled = False
        End If

    End Sub

    Private Sub grdOldCustSale_BeforeRowExpanded(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CancelableRowEventArgs) Handles grdOldCustSale.BeforeRowExpanded
        Select Case e.Row.Band.Key
            Case "ordItems"
                Dim order_num As String = e.Row.Cells("order_num").Value
                Dim paymentList = OrderFactory.GetOrderPaymentsByOrderNum(order_num).OrderByDescending(Function(p) p.create_date)

                Dim ddr As UltraDataRow = e.Row.ListObject()

                ddr.GetChildRows("payments").SetCount(paymentList.Count)
                For i As Integer = 0 To paymentList.Count - 1
                    e.Row.ChildBands("payments").Rows(i).Cells("payment_type").Value = paymentList(i).payment_descr
                    e.Row.ChildBands("payments").Rows(i).Cells("amount").Value = paymentList(i).amount
                    e.Row.ChildBands("payments").Rows(i).Cells("create_date").Value = paymentList(i).create_date.Value.ToString("yyyy/MM/dd")
                    e.Row.ChildBands("payments").Rows(i).Update()
                Next
        End Select
    End Sub

    Private Sub grdOldCustSale_DoubleClickRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles grdOldCustSale.DoubleClickRow
        e.Row.Expanded = Not e.Row.Expanded
    End Sub

    Private Sub cboNewSourceSearchType_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboNewSourceSearchType.SelectionChangeCommitted
        If cboNewSourceSearchType.Value = "S" Then
            txtNewSourceYear.Enabled = True
            cboNewSourceMonth.Enabled = True
        Else
            txtNewSourceYear.Enabled = False
            cboNewSourceMonth.Enabled = False
            txtNewSourceYear.Text = Date.Today.Year
            cboNewSourceMonth.Value = Date.Today.Month
        End If
    End Sub

    Private Sub UltraButton4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UltraButton4.Click
        Dim yr As Integer = txtNewSourceYear.Text
        Dim mn As Integer
        If cboNewSourceSearchType.Value = "P" Then
            mn = Date.Today.Month
        Else
            mn = cboNewSourceMonth.Value
        End If
        Dim startDate As Date = New Date(yr, mn, 1)
        Dim endDate As Date = startDate.AddMonths(1).AddDays(-1)

        If Not bwNewSourceFrom.IsBusy Then
            pb.ShowLoadingBar()
            bwNewSourceFrom.RunWorkerAsync(New Object() {yr, mn})
        End If

    End Sub

    Private Sub grdNewSourceFrom_BeforeRowExpanded(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CancelableRowEventArgs) Handles grdNewSourceFrom.BeforeRowExpanded
        Select Case e.Row.Band.Key.ToLower()
            Case "ord010"
                Dim order_num As String = e.Row.Cells("order_num").Value
                Dim lst = OrderFactory.GetOrderPaymentsByOrderNum(order_num).OrderByDescending(Function(p) p.create_date)
                Dim drr As UltraDataRow = e.Row.ListObject()
                drr.GetChildRows("payments").SetCount(lst.Count)
                For i As Integer = 0 To lst.Count - 1
                    e.Row.ChildBands("payments").Rows(i).Cells("payment_type").Value = lst(i).payment_descr
                    e.Row.ChildBands("payments").Rows(i).Cells("amount").Value = lst(i).amount
                    e.Row.ChildBands("payments").Rows(i).Cells("create_date").Value = lst(i).create_date.Value.ToString("yyyy/MM/dd")
                    e.Row.ChildBands("payments").Rows(i).Update()
                Next
            Case "customer"
                Dim drr = e.Row
                e.Row.ListObject.GetChildRows("ord010").Clear()
                Dim cust = e.Row.Tag
                Dim ordList = OrderFactory.GetOrdersByCustID(cust.cust_id, StartDate, EndDate).ToList()
                CType(drr.ListObject, UltraDataRow).GetChildRows("ord010").SetCount(ordList.Count)
                For k As Integer = 0 To ordList.Count - 1
                    Dim drrr = drr.ChildBands("ord010").Rows(k)
                    drrr.Tag = ordList(k)
                    drrr.Cells("order_num").Value = ordList(k).order_num
                    drrr.Cells("payable_amount").Value = ordList(k).payable_amount
                    drrr.Cells("order_payment").Value = ordList(k).payment
                    drrr.Cells("create_date").Value = ordList(k).create_date.ToString("yyyy/MM/dd")
                    drrr.Update()
                Next
        End Select
    End Sub

    Private Sub grdNewSourceFrom_DoubleClickRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles grdNewSourceFrom.DoubleClickRow
        Select Case e.Row.Band.Key
            Case "ord010"
                Dim order_num As String = e.Row.Cells("order_num").Value
                'Dim frm As New frmOrderViewer(frmOrderSheet.enuTreatMode.Confirm)
                'frm.ShowOrderInfo(order_num)
                'frm.ShowDialog(Me)
                OpenOrder(Me, order_num, Factory.enuFormMode.Display)
            Case Else
                e.Row.Expanded = Not e.Row.Expanded
        End Select
    End Sub

    Private Sub grdNewSourceFrom_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdNewSourceFrom.AfterSelectChange
        If grdNewSourceFrom.ActiveRow IsNot Nothing AndAlso grdNewSourceFrom.ActiveRow.Band.Key = "customer" Then
            UltraToolbarsManager1.Tools("mnuCustInfo").SharedProps.Enabled = True
        Else
            UltraToolbarsManager1.Tools("mnuCustInfo").SharedProps.Enabled = False
        End If

        If grdNewSourceFrom.ActiveRow IsNot Nothing AndAlso grdNewSourceFrom.ActiveRow.Band.Key = "ord010" Then
            UltraToolbarsManager1.Tools("mnuModifyOrder").SharedProps.Enabled = True
        Else
            UltraToolbarsManager1.Tools("mnuModifyOrder").SharedProps.Enabled = False
        End If
    End Sub

    Private Sub bwOldCustRecall_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwOldCustRecall.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim arr As Object() = e.Result(0)
                        Dim intOrderYear As Integer? = arr(0)
                        Dim pkey_root As Guid? = arr(1)
                        Dim master_no As String = arr(2)
                        Dim item_no As String = arr(3)
                        Dim detail_no As String = arr(4)
                        Dim prod_no As String = arr(5)

                        Dim lst As List(Of customer) = e.Result(1)
                        dsOldCustRecall.Rows.Clear()
                        dsOldCustRecall.Rows.SetCount(lst.Count)
                        For i As Integer = 0 To lst.Count - 1
                            Dim gr = grdOldCustRecall.Rows(i)
                            Dim dr As UltraDataRow = gr.ListObject
                            gr.Tag = lst(i)
                            dr.Tag = lst(i)
                            gr.Cells("cust_id").Tag = arr
                            With dr
                                .SetCellValue("cust_id", lst(i).cust_id)
                                .SetCellValue("cust_cat_name", lst(i).cust_cat_name)
                                .SetCellValue("cust_name", lst(i).cust_name)
                                Dim strGender As String = ""
                                Select Case (lst(i).sex & "").Trim().ToUpper
                                    Case "F"
                                        strGender = "女"
                                    Case "M"
                                        strGender = "男"
                                End Select
                                .SetCellValue("sex", strGender)
                                .SetCellValue("phone_home", lst(i).phone_home)
                                .SetCellValue("phone_mobile", lst(i).phone_mobile)
                                .SetCellValue("phone_work", lst(i).phone_work)
                                .SetCellValue("email", lst(i).email)
                                .SetCellValue("sBirthday", lst(i).sBirthday)
                                .SetCellValue("address", lst(i).address)
                                .SetCellValue("reason_absent", lst(i).reason_absent)
                                .SetCellValue("last_order_num", lst(i).last_order_num)
                                If lst(i).last_order_date.HasValue Then
                                    .SetCellValue("last_order_date", lst(i).last_order_date.Value.ToString("yyyy年MM月dd日"))
                                End If
                            End With
                        Next
                        grdOldCustRecall.DisplayLayout.SortedBands(0).Columns("last_order_date").SortIndicator = SortIndicator.Descending
                        grdOldCustRecall.Update()

                        pb.Hide()
                        lblOldCallCount.Text = String.Format(" (共 {0} 筆 資料)", lst.Count)
                        If grdOldCustRecall.Rows.Count > 0 Then
                            UltraToolbarsManager1.Tools("mnuCustInfo").SharedProps.Enabled = True
                        End If
                    End Sub)
        
    End Sub

    Private Sub tabCtrl_SelectedTabChanged(sender As Object, e As UltraWinTabControl.SelectedTabChangedEventArgs) Handles tabCtrl.SelectedTabChanged

    End Sub

    Private Sub bwNewSourceFrom_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwNewSourceFrom.DoWork
        Dim arr As Object() = e.Argument
        StartDate = New Date(arr(0), arr(1), 1)
        EndDate = StartDate.AddMonths(1).AddDays(-1)
        e.Result = CustFactory.instance.GetMonthlyNewSourceStat(arr(0), arr(1))
    End Sub
    Dim StartDate As Date
    Dim EndDate As Date

    Private Sub bwNewSourceFrom_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwNewSourceFrom.RunWorkerCompleted
        BeginInvoke(Sub()

                        Dim lst As List(Of customer) = e.Result
                        lblNewSourceCount.Text = String.Format(" (共 {0} 新客人數)", lst.Count)
                        Dim sourceFromList = (From p In lst Select p.source_from).ToList().Distinct()
                        'dsNewSourceStat.Rows.Clear()
                        dsNewSourceStat.Rows.Clear()
                        dsNewSourceStat.Rows.SetCount(sourceFromList.Count)
                        Dim strSourceFrom As String
                        grdNewSourceFrom.DisplayLayout.Bands("sourcefrom").ResetSortedColumns()
                        For i As Integer = 0 To sourceFromList.Count - 1
                            strSourceFrom = sourceFromList(i)
                            Dim dr = grdNewSourceFrom.Rows(i)
                            dr.ChildBands("customer").Band.ResetSortedColumns()

                            dr.Cells("source_from").Value = IIf(String.IsNullOrEmpty(Trim(strSourceFrom & "")), "未設定", strSourceFrom)

                            Dim cust = lst.Where(Function(p) p.source_from = strSourceFrom).ToList()
                            dr.Cells("cust_count").Value = cust.Count
                            dr.Update()

                            CType(dr.ListObject, UltraDataRow).GetChildRows("customer").Clear()
                            CType(dr.ListObject, UltraDataRow).GetChildRows("customer").SetCount(cust.Count)
                            For j As Integer = 0 To cust.Count - 1
                                Dim grr = dr.ChildBands("customer").Rows(j)
                                Dim drr As UltraDataRow = grr.ListObject
                                grr.Tag = cust(j)
                                drr.Tag = cust(j)
                                grr.Cells("cust_id").Value = cust(j).cust_id
                                grr.Cells("cust_name").Value = cust(j).cust_name
                                grr.Cells("cust_cat_name").Value = cust(j).cust_cat_name
                                grr.Cells("phone_mobile").Value = cust(j).phone_mobile
                                grr.Cells("phone_work").Value = cust(j).phone_work
                                grr.Cells("phone_home").Value = cust(j).phone_home
                                grr.Cells("email").Value = cust(j).email
                                grr.Cells("sex").Value = IIf(cust(j).sex = "F", "女", IIf(cust(j).sex = "M", "男", ""))
                                grr.Cells("create_date").Value = cust(j).create_date.ToString("yyyy/MM/dd")
                                grr.Cells("order_amount").Value = cust(j).monthlyOrderAmount
                                grr.Cells("payment").Value = cust(j).monthlyOrderPayment
                                'drr.ExpansionIndicator = ShowExpansionIndicator.CheckOnDisplay
                                grr.Update()



                            Next
                            dr.ChildBands("customer").Band.Columns("order_amount").SortIndicator = SortIndicator.Descending
                        Next
                        grdNewSourceFrom.DisplayLayout.Bands("sourcefrom").Columns("cust_count").SortIndicator = SortIndicator.Descending
                        pb.Hide()
                    End Sub)
    End Sub

    Private Sub bwOldCustSale_DoWork1(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwOldCustSale.DoWork
        Dim arr As Object() = e.Argument
        actualMonthlyReceiving = OrderFactory.GetOrderMonthActualReceiving(arr(0), arr(1))
        e.Result = CustFactory.instance.GetOldCustSaleStat(arr(0), arr(1))

    End Sub

    Dim actualMonthlyReceiving As Integer
    Private Sub bwOldCustSale_RunWorkerCompleted1(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwOldCustSale.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim lst As List(Of sp_get_OldCustSaleStatResult) = e.Result
                        Dim custIDlst = (From p In lst Select p.cust_id, p.cust_name).ToList().Distinct()
                        Dim oldCustActualMonthReceiving As Integer = lst.Select(Function(p) p.payment).ToList().Sum()
                        Dim perc As Double = Math.Round((oldCustActualMonthReceiving / actualMonthlyReceiving), 4)
                        lblOrderMonthlyReceiving.Text = String.Format("舊客訂單實收金額: {0}/訂單當月實收金額: {1} = 比重 ({2})", oldCustActualMonthReceiving.ToString("$#,##0"), actualMonthlyReceiving.ToString("$#,##0"), perc.ToString("0.##%"))
                        lblOrderMonthlyReceiving.Tag = actualMonthlyReceiving
                        Dim realReceiving As Integer
                        Dim strCustID As String = ""
                        Dim strCustName As String = ""
                        dsOldCustSale.Rows.Clear()
                        dsOldCustSale.Rows.SetCount(custIDlst.Count)
                        For i As Integer = 0 To custIDlst.Count - 1
                            strCustID = custIDlst(i).cust_id
                            strCustName = custIDlst(i).cust_name

                            realReceiving = lst.Where(Function(p) p.cust_id = strCustID).Select(Function(p) p.payment).ToList().Sum()
                            Dim dr = grdOldCustSale.Rows(i)
                            dr.Tag = custIDlst(i)
                            dr.Cells("cust_name").Value = custIDlst(i).cust_name
                            dr.Cells("cust_id").Value = custIDlst(i).cust_id
                            dr.Cells("realReceiving").Value = realReceiving
                            dr.Cells("realReceivingPerc").Value = Math.Round(realReceiving / actualMonthlyReceiving, 4)

                            dr.ExpansionIndicator = ShowExpansionIndicator.CheckOnDisplay
                            dr.Update()

                            Dim ordItems = lst.Where(Function(p) p.cust_id = strCustID).ToList()
                            dsOldCustSale.Rows(i).GetChildRows("ordItems").Clear()
                            dsOldCustSale.Rows(i).GetChildRows("ordItems").SetCount(ordItems.Count)
                            For j As Integer = 0 To ordItems.Count - 1
                                Dim drr = dr.ChildBands("ordItems").Rows(j)
                                drr.Tag = ordItems(j)
                                drr.Cells("pkey").Value = ordItems(j).pkey
                                drr.Cells("order_num").Value = ordItems(j).order_num
                                drr.Cells("payment").Value = ordItems(j).payment
                                drr.Cells("payable_amount").Value = ordItems(j).payable_amount
                                drr.Cells("create_date").Value = ordItems(j).create_date

                                drr.Update()
                            Next

                        Next
                        grdOldCustSale.DisplayLayout.Bands("ord010").Columns("realReceiving").SortIndicator = SortIndicator.Descending

                        lblOrdCustSaleCount.Text = String.Format(" (共 {0} 筆 資料)", custIDlst.Count)
                        pb.Hide()
                    End Sub)
    End Sub

    Private Sub btnFind_Click(sender As Object, e As EventArgs) Handles btnFind.Click
        lblOldRecallDesc.Text = String.Format(lblOldRecallDesc.Text, Date.Today.AddMonths(-6).ToString("yyyy/MM/dd"))
        Dim intOrderYear As Integer?
        Dim intVal As Integer
        If Not String.IsNullOrEmpty(txtOrderYear.Text) AndAlso Not Integer.TryParse(txtOrderYear.Text, intVal) Then
            MessageBox.Show("含有訂單的年份需填內", "提示", MessageBoxButtons.OK)
            Exit Sub
        End If
        If intVal > 0 Then
            intOrderYear = intVal
        End If


        Dim prod_no As String = ""
        Dim pkey_root As Guid?
        Dim master_no As String = ""
        Dim item_no As String = ""
        Dim detail_no As String = ""
        If txtOrdItem.Tag IsNot Nothing Then
            If txtOrdItem.Tag.GetType() Is GetType(Selectors.frmSelectTreatment) Then
                Dim frm As Selectors.frmSelectTreatment = txtOrdItem.Tag

                If frm.master_no IsNot Nothing Then
                    master_no = frm.master_no.heal_no
                End If
                If frm.item_no IsNot Nothing Then
                    item_no = frm.item_no.heal_item_no
                End If
                If frm.detail_no IsNot Nothing Then
                    detail_no = frm.detail_no.heal_detail_no
                End If
                'pkey_root, master_no, item_no, detail_no
            ElseIf txtOrdItem.Tag.GetType() Is GetType(Selectors.frmSelectProdItems) Then
                Dim frm As Selectors.frmSelectProdItems = txtOrdItem.Tag
                If Not frm.prodItem Is Nothing Then
                    prod_no = frm.prodItem.prod_no
                End If
            End If
        End If
        
        If Not bwOldCustRecall.IsBusy Then
            pb.ShowLoadingBar()

            bwOldCustRecall.RunWorkerAsync(New Object() {intOrderYear, pkey_root, master_no, item_no, detail_no, prod_no})
        End If
    End Sub

    Private Sub bwOldCustRecall_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwOldCustRecall.DoWork
        Dim arr As Object() = e.Argument
        Dim intOrderYear As Integer? = arr(0)
        Dim pkey_root As Guid? = arr(1)
        Dim master_no As String = arr(2)
        Dim item_no As String = arr(3)
        Dim detail_no As String = arr(4)
        Dim prod_no As String = arr(5)

        Dim lst = CustFactory.instance.GetCustomersByUnTransInSixMonth(intOrderYear, pkey_root, master_no, item_no, detail_no, prod_no)
        e.Result = New Object() {arr, lst}
    End Sub

    Private Sub btnSupCategory_Click(sender As Object, e As EventArgs) Handles btnSupCategory.Click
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

    Private Sub InitLoad()
        cbxItemType.SelectedIndex = 0
    End Sub

    Private Sub cbxItemType_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cbxItemType.SelectionChangeCommitted
        txtOrdItem.Text = String.Empty
        txtOrdItem.Tag = Nothing
    End Sub

    Private Sub grdOldCustRecall_BeforeRowExpanded(sender As Object, e As CancelableRowEventArgs) Handles grdOldCustRecall.BeforeRowExpanded
        Select Case e.Row.Band.Key
            Case "ord010"
                Dim gr = e.Row
                Dim dr As UltraDataRow = gr.ListObject
                Dim order As ord010 = gr.Tag
                Dim order_num As String = order.order_num
                Dim arr As Object() = gr.Cells("order_num").Tag
                Dim HealItems = OrderFactory.GetHealItemsByOrderNum(order_num)
                Dim ProdItems = OrderFactory.GetProdItemsByOrderNum(order_num)
                Dim payments = OrderFactory.GetPaymentByOrderNum(order_num)

                dr.GetChildRows("orderpayment").Clear()
                dr.GetChildRows("orderpayment").SetCount(payments.Count)
                For i As Integer = 0 To payments.Count - 1
                    Dim grr = gr.ChildBands("orderpayment").Rows(i)
                    Dim drr As UltraDataRow = grr.ListObject
                    grr.Tag = payments(i)
                    drr.Tag = payments(i)
                    drr.SetCellValue("amount", payments(i).amount)
                    drr.SetCellValue("payment_type", payments(i).payment_descr)
                    drr.SetCellValue("payment_date", payments(i).create_date.Value.ToString("yyyy年MM月dd日"))
                    drr.SetCellValue("create_name", payments(i).create_name)
                Next
                gr.Update()

                Dim lst As New List(Of Object)
                lst.AddRange(HealItems)
                lst.AddRange(ProdItems)
                dr.GetChildRows("item").Clear()
                dr.GetChildRows("item").SetCount(lst.Count)
                For i As Integer = 0 To lst.Count - 1
                    Dim grr = gr.ChildBands("item").Rows(i)
                    Dim drr As UltraDataRow = grr.ListObject
                    grr.Tag = lst(i)
                    drr.Tag = lst(i)
                    If lst(i).GetType() Is GetType(ord010_item) Then
                        Dim itm As ord010_item = lst(i)
                        drr.SetCellValue("item_type", "療程")
                        drr.SetCellValue("prod_no", itm.heal_detail_no)
                        drr.SetCellValue("prod_name", itm.full_name)
                        drr.SetCellValue("qty", itm.qty)
                        drr.SetCellValue("amount", itm.sale_price)
                    ElseIf lst(i).GetType() Is GetType(ord020_item) Then
                        Dim itm As ord020_item = lst(i)
                        drr.SetCellValue("item_type", "保養品")
                        drr.SetCellValue("prod_no", itm.prod_no)
                        drr.SetCellValue("prod_name", itm.full_name)
                        drr.SetCellValue("qty", itm.qty)
                        drr.SetCellValue("amount", itm.sale_price)
                    End If
                Next
                gr.Update()
            Case "cust_info"
                Dim gr = e.Row
                Dim dr As UltraDataRow = gr.ListObject
                Dim cust As customer = dr.Tag
                Dim cust_id As String = cust.cust_id
                Dim arr As Object() = gr.Cells("cust_id").Tag
                Dim intOrderYear As Integer? = arr(0)
                Dim pkey_root As Guid? = arr(1)
                Dim master_no As String = arr(2)
                Dim item_no As String = arr(3)
                Dim detail_no As String = arr(4)
                Dim prod_no As String = arr(5)

                Dim lst = CustFactory.instance.GetOldCustRecallOrders(cust_id, intOrderYear, pkey_root, master_no, item_no, detail_no, prod_no)

                dr.GetChildRows("ord010").Clear()
                dr.GetChildRows("ord010").SetCount(lst.Count)
                For i As Integer = 0 To lst.Count - 1
                    Dim grr = gr.ChildBands("ord010").Rows(i)
                    Dim drr As UltraDataRow = grr.ListObject
                    grr.Cells("order_num").Tag = arr
                    grr.Tag = lst(i)
                    drr.Tag = lst(i)
                    drr.SetCellValue("order_num", lst(i).order_num)
                    drr.SetCellValue("order_date", lst(i).create_date.ToString("yyyy年MM月dd日"))
                    drr.SetCellValue("create_name", lst(i).create_name)
                    If lst(i).payable_amount.HasValue Then
                        drr.SetCellValue("sale_price", lst(i).payable_amount.Value)
                    End If
                    drr.SetCellValue("payment", lst(i).payment)
                Next
                gr.Update()
            Case "items"
        End Select
    End Sub

    Private Sub grdOldCustRecall_DoubleClickCell(sender As Object, e As DoubleClickCellEventArgs) Handles grdOldCustRecall.DoubleClickCell
        e.Cell.Row.Expanded = Not e.Cell.Row.Expanded
    End Sub
End Class