Imports Infragistics.Win.UltraWinToolbars
Imports Infragistics.Win
Imports BeautyDAL
Imports Infragistics.Win.UltraWinGrid
Imports BeautyBase

Public Class FrmOrderConfirm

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
                'If Not Emp.Permission("CustTran", Emp.enuPermissionType.enable_modify) Then
                '    Factory.ModifyDeny()
                '    Exit Sub
                'End If

                If grdResult.ActiveRow.Band.ParentBand Is Nothing Then
                    Dim ord As ord010 = grdResult.ActiveRow.Tag
                    Dim ord_no As String = ord.order_num

                    If Not ord.is_approved Then
                        Dim frmO = New frmOrderSheet()
                        frmO.ShowOrderInfo(ord_no)
                        frmO.Show(Me)
                    Else
                        Dim frm As New frmOrderViewer
                        frm.currentTreatMode = frmOrderSheet.enuTreatMode.Confirm
                        frm.ShowOrderInfo(ord_no)
                        frm.ShowDialog(Me)
                    End If
                End If
            Case "mnuCustInfo"
                If Not Emp.Permission("Cust", Emp.enuPermissionType.enable_access,True) Then
                    Exit Sub
                End If

                If grdResult.ActiveRow.Band.ParentBand Is Nothing Then
                    Dim cust_id As String = grdResult.ActiveRow.Cells("cust_id").Value
                    Dim frm As New frmCustProfile(cust_id)
                    frm.Show()
                End If
            Case "mnuPrint"
                If grdResult.ActiveRow.Band.ParentBand Is Nothing Then
                    Dim ord_no As String = grdResult.ActiveRow.Cells("order_num").Value
                    Dim frm As New ReportViewer(ord_no, ReportViewer.enuFormName.OrderAgreement)
                    frm.ShowDialog(My.Forms.main)
                End If


        End Select
    End Sub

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
        'LoadOrderStatus()
        cbxOrderStatus.Value = "U"
    End Sub

    Sub LoadOrderStatus()
        If cbxOrderStatus.DataSource Is Nothing Then
            Dim retval = BeautyBase.LookupFactory.GetOrderStatus
            cbxOrderStatus.DataSource = retval
            cbxOrderStatus.DisplayMember = "descr"
            cbxOrderStatus.ValueMember = "code"
            cbxOrderStatus.Value = "A"
        End If
    End Sub

    Dim date_type As String = ""
    Dim dateFrom As Date = Nothing
    Dim dateEnd As Date = Nothing
    Dim pb As New frmLoadingData
    Public Sub SearchOrders()
        Dim order_num As String = txtOrdNo.Text
        Dim confirmStatus As String = cbxOrderStatus.Value
        Dim cust_name As String = txtCustName.Text

        date_type = ""
        If rbtnPaymentDate.Checked Then
            date_type = "P"
        ElseIf rbtnOrderDate.Checked Then
            date_type = "O"
        End If

        Dim Yr = ucYM.Year
        Dim Mon = ucYM.Month
        dateFrom = New Date(Yr, Mon, 1)
        dateEnd = dateFrom.AddMonths(1).AddDays(-1)

        If String.IsNullOrEmpty(order_num) _
            AndAlso String.IsNullOrEmpty(date_type) _
            AndAlso String.IsNullOrEmpty(cust_name) _
            Then
            MessageBox.Show(LangTo("訂單號碼/日期型態/客戶 至少必須選擇一項查詢條件"), LangTo("系統提示"), MessageBoxButtons.OK)
            Exit Sub
        End If
        Dim dic As New Dictionary(Of String, Object)
        dic.Add("order_num", order_num)
        dic.Add("cust_name", cust_name)
        dic.Add("confirm_status", confirmStatus)
        If Not bwLoad.IsBusy Then
            pb.ShowLoadingBar()
            bwLoad.RunWorkerAsync(dic)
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

    Private Sub grdResult_AfterRowExpanded(sender As Object, e As RowEventArgs) Handles grdResult.AfterRowExpanded

    End Sub

    Private Sub grdResult_AfterSelectChange(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdResult.AfterSelectChange
        If grdResult.ActiveRow IsNot Nothing AndAlso grdResult.ActiveRow.Band.ParentBand Is Nothing Then
            UltraToolbarsManager1.Tools("mnuModifyOrder").SharedProps.Enabled = True
            UltraToolbarsManager1.Tools("mnuCustInfo").SharedProps.Enabled = True
        Else
            UltraToolbarsManager1.Tools("mnuModifyOrder").SharedProps.Enabled = False
            UltraToolbarsManager1.Tools("mnuCustInfo").SharedProps.Enabled = False
        End If
    End Sub
    Private Sub grdResult_BeforeRowExpanded(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CancelableRowEventArgs) Handles grdResult.BeforeRowExpanded
        Dim gr = e.Row
        Dim ordObj As ord010 = gr.Tag
        Dim order_num As String = ordObj.order_num
        pb.ShowLoadingBar()
        bwLoadSubItem.RunWorkerAsync(gr)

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
            'UltraToolbarsManager1.Tools("mnuModifyOrder").SharedProps.Enabled = True
            'UltraToolbarsManager1.Tools("mnuCustInfo").SharedProps.Enabled = True
            UltraToolbarsManager1.Tools("mnuPrint").SharedProps.Enabled = True


        Else
            UltraToolbarsManager1.Tools("mnuConsult").SharedProps.Enabled = False
            'UltraToolbarsManager1.Tools("mnuModifyOrder").SharedProps.Enabled = False
            'UltraToolbarsManager1.Tools("mnuPrint").SharedProps.Enabled = False
            'UltraToolbarsManager1.Tools("mnuCustInfo").SharedProps.Enabled = False
        End If
    End Sub

    Private Sub grdResult_DoubleClickRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles grdResult.DoubleClickRow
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

    Private Sub grdResult_ClickCellButton(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdResult.ClickCellButton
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

    Private Sub grdResult_InitializeRow(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.InitializeRowEventArgs) Handles grdResult.InitializeRow
        If e.Row.ParentRow Is Nothing Then
            If e.Row.GetCellValue("is_closed") IsNot DBNull.Value AndAlso e.Row.GetCellValue("is_closed") Then
                e.Row.Cells("btnStatus").ButtonAppearance.ForeColor = Color.FromArgb(255, 128, 128, 128)
            Else
                e.Row.Cells("btnStatus").ButtonAppearance.ForeColor = Color.Black
            End If
        End If
    End Sub

    
    Private Sub btnCustSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCustSearch.Click
        Dim frm As New frm客戶清單 ' Selectors.frmSelectCustomer
        Dim cust_id As String = ""
        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            If frm.ReturnItem IsNot Nothing Then
                Dim cust = frm.ReturnItem
                cust_id = cust.cust_id

                txtCustName.Text = cust.cust_name
                txtCustName.Tag = cust.cust_id
            End If
        End If
    End Sub

    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        Dim dic As Dictionary(Of String, Object) = e.Argument
        Dim order_num = dic("order_num")
        Dim cust_name = dic("cust_name")
        Dim confirmStatus = dic("confirm_status")

        e.Result = OrderFactory.GetAuditOrders(order_num, confirmStatus, cust_name, date_type, dateFrom, dateEnd).OrderByDescending(Function(p) p.create_date).ToList
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(New MethodInvoker(Sub()

                                          Dim lst As List(Of ord010) = e.Result
                                          dsAudit.Rows.Clear()
                                          dsAudit.Rows.SetCount(lst.Count)
                                          lblCount.Text = String.Format("查詢共 {0} 筆", lst.Count)
                                          For i As Integer = 0 To lst.Count - 1
                                              Dim gr = grdResult.Rows(i)
                                              Dim dr As UltraDataRow = gr.ListObject
                                              dr.Tag = lst(i)
                                              With gr
                                                  '.ExpansionIndicator = ShowExpansionIndicator.CheckOnDisplay
                                                  .Tag = lst(i)
                                                  .Cells("pkey").Value = lst(i).pkey
                                                  .Cells("order_num").Value = lst(i).order_num
                                                  .Cells("cust_id").Value = lst(i).cust_id
                                                  .Cells("payable_amount").Value = lst(i).payable_amount
                                                  .Cells("payment").Value = lst(i).payment
                                                  .Cells("is_paidoff").Value = lst(i).is_paidoff
                                                  .Cells("is_closed").Value = lst(i).is_closed
                                                  .Cells("cust_name").Value = lst(i).cust_name
                                                  .Cells("create_name").Value = lst(i).create_name
                                                  .Cells("create_date").Value = lst(i).create_date
                                                  .Cells("balance").Value = lst(i).balance
                                                  .Cells("is_approved").Value = lst(i).is_approved
                                                  .Cells("comm_type").Value = lst(i).comm_type
                                                  If lst(i).perc_comm.HasValue Then
                                                      .Cells("perc_comm").Value = lst(i).perc_comm
                                                  End If
                                                  If lst(i).commission.HasValue Then
                                                      .Cells("commission").Value = lst(i).commission
                                                  End If
                                                  If lst(i).latest_payment_date IsNot Nothing Then
                                                      .Cells("latest_payment_date").Value = Convert.ToDateTime(lst(i).latest_payment_date).ToString("yyyy/MM/dd")
                                                  End If
                                                  .Cells("auditor").Value = lst(i).auditor
                                                  If lst(i).audit_date.HasValue Then
                                                      .Cells("audit_date").Value = lst(i).audit_date.Value.ToString("yyyy/MM/dd HH:mm:ss")
                                                  End If
                                                  .Cells("ord_shared_user").Value = lst(i).ord_shared_user
                                                  .Update()
                                              End With


                                              grdResult.Rows(i).Update()

                                          Next
                                          pb.Hide()
                                      End Sub))
    End Sub

    Private Sub bwLoadSubItem_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadSubItem.DoWork
        Dim gr As UltraGridRow = e.Argument
        Dim ordObj As ord010 = gr.Tag
        Dim order_num As String = ordObj.order_num
        Dim lst = OrderFactory.GetPaymentByOrderNum(order_num)
        Dim dic As New Dictionary(Of String, Object)
        dic.Add("lst", lst)
        dic.Add("gr", gr)
        e.Result = dic
    End Sub

    Private Sub bwLoadSubItem_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadSubItem.RunWorkerCompleted
        BeginInvoke(New MethodInvoker(Sub()
                                          Dim dic As Dictionary(Of String, Object) = e.Result
                                          Dim gr As UltraGridRow = dic("gr")
                                          Dim paymentLst As List(Of ord010_payment) = dic("lst")
                                          Dim dr As UltraDataRow = gr.ListObject
                                          dr.GetChildRows("ordPayment").Clear()
                                          dr.GetChildRows("ordPayment").SetCount(paymentLst.Count)
                                          For j As Integer = 0 To paymentLst.Count - 1
                                              Dim grr = gr.ChildBands("ordPayment").Rows(j)
                                              Dim drr As UltraDataRow = grr.ListObject
                                              drr.Tag = paymentLst(j)
                                              With grr
                                                  .Tag = paymentLst(j)
                                                  .Cells("pkey").Value = paymentLst(j).pkey
                                                  .Cells("order_num").Value = paymentLst(j).order_num
                                                  If paymentLst(j).amount.HasValue AndAlso paymentLst(j).amount < 0 Then
                                                      .Cells("spayment_type").Value = paymentLst(j).refund_type_name
                                                  Else
                                                      .Cells("spayment_type").Value = paymentLst(j).payment_descr
                                                  End If

                                                  .Cells("amount").Value = paymentLst(j).amount
                                                  .Cells("invoice_type").Value = paymentLst(j).invoice_type
                                                  .Cells("invoice_no").Value = paymentLst(j).invoice_no
                                                  .Cells("bank_name").Value = paymentLst(j).bank_name
                                                  If paymentLst(j).create_date.HasValue Then
                                                      .Cells("create_date").Value = paymentLst(j).create_date.Value.ToString("yyyy/MM/dd")
                                                  End If
                                                  .Cells("is_reviewed").Value = paymentLst(j).is_reviewed
                                                  .Update()
                                              End With
                                          Next
                                          pb.Hide()
                                      End Sub))
    End Sub

    Private Sub grdResult_Paint(sender As Object, e As PaintEventArgs) Handles grdResult.Paint
        If grdResult.ActiveRow IsNot Nothing AndAlso grdResult.ActiveRow.ParentRow Is Nothing Then
            Dim ord As ord010 = grdResult.ActiveRow.Tag
            If Not ord.is_approved Then
                UltraToolbarsManager1.Tools("mnuModifyOrder").SharedProps.Caption = "修改訂單"
            Else
                UltraToolbarsManager1.Tools("mnuModifyOrder").SharedProps.Caption = "檢視訂單"
            End If
            UltraToolbarsManager1.Tools("mnuModifyOrder").SharedProps.Visible = True
        Else
            UltraToolbarsManager1.Tools("mnuModifyOrder").SharedProps.Visible = False
        End If
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        txtOrdNo.Text = String.Empty
        rbtnOrderDate.Checked = False
        rbtnPaymentDate.Checked = False
        txtCustName.Text = String.Empty
        txtCustName.Tag = Nothing
        cbxOrderStatus.Value = String.Empty
    End Sub

    Private Sub FrmOrderConfirm_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If e.Control Then
            Select Case e.KeyCode
                Case Keys.T
                    Factory.SetUcYearMonthPermission(ucYM)
            End Select
        End If

        Select Case e.KeyCode
            Case Keys.Escape
                Me.Close()
        End Select
    End Sub
End Class