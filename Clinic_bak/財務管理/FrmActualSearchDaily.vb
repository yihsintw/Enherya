Imports Infragistics.Win.UltraWinToolbars
Imports Infragistics.Win
Imports BeautyDAL
Imports Infragistics.Win.UltraWinGrid
Imports BeautyBase

Public Class FrmActualSearchDaily

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuExit"
                Me.Close()

            Case "mnuPrint"
                If grdDailyRealIncome.ActiveRow.Band.ParentBand Is Nothing Then
                    Dim ord_no As String = grdDailyRealIncome.ActiveRow.Cells("order_num").Value
                    Dim frm As New ReportViewer(ord_no, ReportViewer.enuFormName.OrderAgreement)
                    frm.ShowDialog(My.Forms.main)
                End If


        End Select
    End Sub

    Sub OnOrderUpdateCompleted(ByVal sender As Object, ByVal order_num As String)
        Dim ordObj = BeautyBase.OrderFactory.GetOrderByOrderNum(order_num)
        'Dim dr = grdResult.Rows.Where(Function(p) p.Cells("order_num").Value = order_num).FirstOrDefault
        For x As Integer = 0 To dsDailyRealIncome.Rows.Count - 1
            Dim dr = dsDailyRealIncome.Rows(x)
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

    Private Sub FrmActualSearch_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If pb IsNot Nothing Then
            pb.Hide()
            pb.Dispose()
        End If
    End Sub

    Private Sub FrmAppointmentSearch_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        LoadInit()
    End Sub

    Sub LoadInit()
        Dim svrDate As Date = Factory.ServerDateTime
        Dim priorDate As Date = svrDate.AddDays(-1)
        If priorDate.DayOfWeek = 0 Then
            priorDate = priorDate.AddDays(-1)
        End If

        Dim lst As New List(Of LookupString)
        lst.Add(New LookupString With {.descr = svrDate.ToString("yyyy年MM月dd日"), .code = svrDate})
        lst.Add(New LookupString With {.descr = priorDate.ToString("yyyy年MM月dd日"), .code = priorDate})
        cboRec.DataSource = lst
        cboRec.DisplayMember = "descr"
        cboRec.ValueMember = "code"
        cboRec.SelectedIndex = 0

        btnSearch.PerformClick()
    End Sub

    'Sub LoadCustList()
    '    If cbxSearchMonth.DataSource Is Nothing Then
    '        cbxSearchMonth.DataSource = BeautyBase.CustFactory.instance.GetCustomers
    '        cbxSearchMonth.DisplayMember = "cust_name"
    '        cbxSearchMonth.ValueMember = "cust_id"
    '    End If
    'End Sub

    Dim pb As frmLoadingData = My.Forms.frmLoadingData

    Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        LoadData()
    End Sub

    Dim OrderDate As Date? = Nothing
    Sub LoadData()
        OrderDate = cboRec.Value
        If Not bwLoad.IsBusy Then
            pb.ShowLoadingBar()
            bwLoad.RunWorkerAsync()
        End If
    End Sub

    Sub LoadEmpCombo()
        Emplist = New List(Of empp010)
        If reports IsNot Nothing Then
            Dim lst = (From l In reports Select l.create_id, l.create_name).ToList().Distinct()
            For Each e In lst
                Emplist.Add(New empp010 With {.emp_id = e.create_id, .emp_name = e.create_name})
            Next
        End If

        Emplist.Insert(0, New empp010 With {.emp_id = "", .emp_name = "全部"})
        cboCreateId.DataSource = Emplist
        cboCreateId.DisplayMember = "emp_name"
        cboCreateId.ValueMember = "emp_id"
        cboCreateId.SelectedIndex = 0
    End Sub

    Sub RefreshReport()
        Dim lst = reports
        If Not String.IsNullOrEmpty(cboCreateId.Value) Then
            Dim createId As String = cboCreateId.Value
            lst = lst.Where(Function(p) p.create_id = createId).ToList()
        End If

        dsDailyRealIncome.Rows.Clear()
        dsDailyRealIncome.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim dc = lst(i)
            Dim gr = grdDailyRealIncome.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = dc
            dr.Tag = dc

            With dr
                .SetCellValue("cust_name", dc.cust_name)
                .SetCellValue("order_num", dc.order_num)
                .SetCellValue("payable_amount", dc.payable_amount)
                .SetCellValue("cash_amount", dc.cash_amount)
                .SetCellValue("remit_amount", dc.remit_amount)
                .SetCellValue("credit_amount", dc.credit_amount)
                .SetCellValue("check_amount", dc.check_amount)
                .SetCellValue("handsheet_amount", dc.handsheet_amount)
                .SetCellValue("third_amount", dc.third_amount)
                .SetCellValue("agency", dc.agency)
                .SetCellValue("refund_amount", dc.refund_amount)
                .SetCellValue("refund_type", dc.refund_type)

                .SetCellValue("amount", dc.amount)
                .SetCellValue("diff_amount", dc.diff_amount)

                .SetCellValue("create_id", dc.create_id)
                .SetCellValue("new_flag", dc.new_flag)
                .SetCellValue("create_date", dc.create_date.Value.ToString("yyyy年MM月dd日"))
            End With

            gr.Update()
        Next
        grdDailyRealIncome.Update()

    End Sub

    Sub LoadReport()

        LoadEmpCombo()

        RefreshReport()


    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Sub LoadChildBands(ByVal dr As UltraGridRow)
        Dim pkey As Guid = dr.Cells("pkey").Value
        Dim orderno As String = dr.Cells("order_num").Value

        Dim crows = BeautyBase.OrderFactory.GetOrderItemsByOrderPkey(pkey)
        dsDailyRealIncome.Rows(dr.Index).GetChildRows("ord010_items").SetCount(crows.Count)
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

        dsDailyRealIncome.Rows(dr.Index).GetChildRows("ord010_balance").SetCount(crows.Count)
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
        dsDailyRealIncome.Rows(dr.Index).GetChildRows("ord020_items").SetCount(qryProdItems.Count)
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
        dsDailyRealIncome.Rows(dr.Index).GetChildRows("ord010_payment").SetCount(qryPayments.Count)
        For i As Integer = 0 To qryPayments.Count - 1
            With dr.ChildBands("ord010_payment").Rows(i)
                .Tag = qryPayments(i)
                .Cells("pkey").Value = qryPayments(i).pkey
                .Cells("payment_descr").Value = qryPayments(i).payment_descr
                .Cells("payment_type").Value = qryPayments(i).payment_type
                .Cells("order_num").Value = qryPayments(i).order_num
                .Cells("create_name").Value = qryPayments(i).create_name
                .Cells("create_date").Value = qryPayments(i).create_date
                .Cells("create_id").Value = qryPayments(i).create_id
                .Cells("amount").Value = qryPayments(i).amount
                .Update()
            End With
        Next
    End Sub
    Private Sub grdResult_BeforeRowExpanded(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CancelableRowEventArgs)

    End Sub

    Private Sub grdResult_AfterRowActivate(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'If grdReceivable.ActiveRow.Band.ParentBand Is Nothing Then
        '    UltraToolbarsManager1.Tools("mnuConsult").SharedProps.Enabled = True
        '    UltraToolbarsManager1.Tools("mnuModifyOrder").SharedProps.Enabled = True
        '    UltraToolbarsManager1.Tools("mnuPrint").SharedProps.Enabled = True
        '    UltraToolbarsManager1.Tools("mnuCustInfo").SharedProps.Enabled = True
        '    If grdReceivable.ActiveRow.GetCellValue("is_closed") IsNot DBNull.Value AndAlso grdReceivable.ActiveRow.GetCellValue("is_closed") Then
        '        UltraToolbarsManager1.Tools("mnuModifyOrder").SharedProps.Caption = "檢視訂單"
        '    Else
        '        UltraToolbarsManager1.Tools("mnuModifyOrder").SharedProps.Caption = "修改訂單"
        '    End If
        'Else
        '    UltraToolbarsManager1.Tools("mnuConsult").SharedProps.Enabled = False
        '    UltraToolbarsManager1.Tools("mnuModifyOrder").SharedProps.Enabled = False
        '    UltraToolbarsManager1.Tools("mnuPrint").SharedProps.Enabled = False
        '    UltraToolbarsManager1.Tools("mnuCustInfo").SharedProps.Enabled = False
        'End If
    End Sub

    Private Sub grdResult_DoubleClickRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs)
        If Not Emp.Permission("CustTran", Emp.enuPermissionType.enable_modify, True) Then
            Exit Sub
        End If

        If grdDailyRealIncome.ActiveRow.Band.ParentBand Is Nothing Then
            Dim ord_no As String = grdDailyRealIncome.ActiveRow.Cells("order_num").Value
            Dim frm As New frmOrderSheet()
            AddHandler frm.OnUpdateCompleted, AddressOf OnOrderUpdateCompleted

            frm.currentTreatMode = frmOrderSheet.enuTreatMode.Confirm
            frm.ShowOrderInfo(ord_no)
            If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                'SearchOrders()
            End If
        End If
    End Sub

    Private Sub grdResult_ClickCellButton(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs)
        If e.Cell.Row.Band.ParentBand Is Nothing Then
            Select Case e.Cell.Column.Key
                Case "btnConfirm"
                    Dim is_approved As Boolean = e.Cell.Row.GetCellValue("is_approved")
                    Dim isConfirmed As Boolean = Not is_approved

                    Dim pkey = e.Cell.Row.Cells("pkey").Value
                    Dim obj = CType(e.Cell.Row.Tag, sp_get_receivableResult)
                    obj.is_approved = isConfirmed

                    If isConfirmed Then
                        obj.approved_emp_id = CurrentUser.instance.LoginInfo.emp_id
                        obj.approved_date = Date.Today
                    Else
                        obj.unapproved_emp_id = CurrentUser.instance.LoginInfo.emp_id
                        obj.unapproved_date = Date.Today
                    End If
                    If e.Cell.Row.Cells("accounting_date").Value IsNot DBNull.Value Then
                        obj.accounting_date = e.Cell.Row.Cells("accounting_date").Value
                    End If

                    Dim rs = OrderFactory.UpdatePaymentConfirm(obj)
                    If Not rs.IsSuccess Then
                        Factory.ShowBalloonTip(rs.message, "變更失敗")
                        Exit Sub
                    End If
                    e.Cell.Row.Cells("is_approved").Value = isConfirmed

                    If isConfirmed Then
                        Factory.ShowBalloonTip("此款項已變更為 [已確認]")
                    Else
                        Factory.ShowBalloonTip("此款項已回復為 [待確認]")
                    End If
                    'SearchOrders()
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

    Private Sub grdNonTransferred_BeforeRowExpanded(sender As Object, e As CancelableRowEventArgs) Handles grdDailyRealIncome.BeforeRowExpanded

        Dim gr = e.Row
        Select Case e.Row.Band.Key
            Case "ord010"
                If Not bwLoadEmp.IsBusy Then
                    pb.ShowLoadingBar()
                    bwLoadEmp.RunWorkerAsync(New Object() {gr, False})
                End If
        End Select

    End Sub

    Private Sub grdReceivable_DoubleClickRow(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles grdDailyRealIncome.DoubleClickRow
        Select Case e.Row.Band.Key
            Case "ord010"
                e.Row.Expanded = Not e.Row.Expanded
            Case "ord010_payment"
                Dim ord_no As String = e.Row.Cells("order_num").Value
                OrderFactory.CurrentFormMode = Factory.enuFormMode.Display
                Dim frm As New frmOrderViewer
                frm.currentTreatMode = frmOrderSheet.enuTreatMode.Confirm
                frm.ShowOrderInfo(ord_no)
                frm.ShowDialog(Me)
        End Select

        If e.Row.Tag IsNot Nothing Then
            Dim rp As rssp_VP_DailyIncomeReportResult = e.Row.Tag
            Dim orderNum = rp.order_num

            Dim frm As New frmOrderViewer
            frm.currentTreatMode = frmOrderSheet.enuTreatMode.Confirm
            frm.ShowOrderInfo(orderNum)
            frm.ShowDialog(Me)
        End If
    End Sub

    Private _NonTransferredList As List(Of sp_fin_GetActualSearchResult)
    Public Property NonTransferredList() As List(Of sp_fin_GetActualSearchResult)
        Get
            Return _NonTransferredList
        End Get
        Set(ByVal value As List(Of sp_fin_GetActualSearchResult))
            _NonTransferredList = value
        End Set
    End Property

    Private _TransferredList As List(Of sp_fin_GetActualSearchResult)

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        InitLoad()
    End Sub

    Sub InitLoad()
        Dim svrDate As Date = Factory.ServerDateTime
        dtpRec.Value = svrDate

        Dim lst As New List(Of empp010)
        lst.Add(New empp010 With {.emp_id = "", .emp_name = "全部"})
        cboCreateId.DataSource = lst
        cboCreateId.DisplayMember = "emp_name"
        cboCreateId.ValueMember = "emp_id"
        cboCreateId.SelectedIndex = 0
    End Sub

    Public Property TransferredList() As List(Of sp_fin_GetActualSearchResult)
        Get
            Return _TransferredList
        End Get
        Set(ByVal value As List(Of sp_fin_GetActualSearchResult))
            _TransferredList = value
        End Set
    End Property

    Dim reports As List(Of rssp_VP_DailyIncomeReportResult) = Nothing
    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        Dim DateRec = OrderDate.Value
        reports = RptFactory.instance.當日實收明細(DateRec)
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        LoadReport()
                        pb.Hide()
                    End Sub)
    End Sub

    Private Sub grdTransferred_BeforeRowExpanded(sender As Object, e As CancelableRowEventArgs) Handles grdTransferred.BeforeRowExpanded
        Dim gr = e.Row
        Select Case e.Row.Band.Key
            Case "ord010"
                If Not bwLoadEmp.IsBusy Then
                    pb.ShowLoadingBar()
                    bwLoadEmp.RunWorkerAsync(New Object() {gr, True})
                End If
        End Select


    End Sub

    Public Property Emplist As List(Of empp010)
    Private Sub bwLoadItems_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadEmp.DoWork
        If empList Is Nothing Then
            empList = Emp.GetAllEmployees
            empList.Insert(0, New empp010 With {.emp_id = "", .emp_name = "全部"})
        End If
    End Sub

    Private Sub bwLoadEmp_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadEmp.RunWorkerCompleted
        BeginInvoke(Sub()
                        cboCreateId.DataSource = Emplist
                        cboCreateId.DisplayMember = "emp_name"
                        cboCreateId.ValueMember = "emp_id"
                        cboCreateId.SelectedIndex = 0
                    End Sub)

    End Sub

    Private Sub grdTransferred_DoubleClickRow(sender As Object, e As DoubleClickRowEventArgs) Handles grdTransferred.DoubleClickRow
        Select Case e.Row.Band.Key
            Case "ord010"
                e.Row.Expanded = Not e.Row.Expanded
            Case "ord010_payment"
                Dim ord_no As String = e.Row.Cells("order_num").Value
                OrderFactory.CurrentFormMode = Factory.enuFormMode.Display
                Dim frm As New frmOrderViewer
                frm.currentTreatMode = frmOrderSheet.enuTreatMode.Confirm
                frm.ShowOrderInfo(ord_no)
                frm.ShowDialog(Me)
        End Select
    End Sub

    Private Sub cboCreateId_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cboCreateId.SelectionChangeCommitted
        If reports IsNot Nothing Then
            RefreshReport()
        End If
    End Sub

    Private Sub dtpRec_ValueChanged(sender As Object, e As EventArgs) Handles dtpRec.ValueChanged
        Dim dte As Date = Factory.ServerDateTime.Date
        Dim monthAgoDate = dte.AddMonths(-1)
        Dim selectedValue As Date = dtpRec.Value
        If selectedValue < monthAgoDate Then
            dtpRec.Value = monthAgoDate
            Factory.ShowBalloonTip("查詢日期不允許超過一個月以上")
        End If

    End Sub
End Class