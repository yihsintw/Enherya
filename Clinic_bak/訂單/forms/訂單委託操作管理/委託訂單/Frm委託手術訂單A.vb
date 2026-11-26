Imports Infragistics.Win.UltraWinToolbars
Imports Infragistics.Win
Imports BeautyDAL
Imports Infragistics.Win.UltraWinGrid
Imports BeautyBase
Imports System.ComponentModel

Public Class Frm委託手術訂單A

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs)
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
                If Not Emp.Permission("Cust", Emp.enuPermissionType.enable_access, True) Then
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
        Dim svrDate = Factory.ServerDateTime
        ucYM.Year = svrDate.Year
        ucYM.Month = svrDate.Month
        'LoadOrderStatus()
        'cbxOrderStatus.Value = "U"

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
    Dim searchOrderNum As String = ""
    Dim searchCustID As String = ""
    Dim searchCustName As String = ""
    Dim searchYr As Integer? = Nothing
    Dim searchMon As Integer? = Nothing
    Dim searchDateFrom As Date? = Nothing
    Dim searchDateEnd As Date? = Nothing
    Dim searchOrderDate As Boolean = False
    Dim searchDateType As String = ""
    Public Sub SearchOrders()
        If rbnOrderDate.Checked Then
            searchDateType = "O"
        ElseIf rbnTransferDate.Checked Then
            searchDateType = "T"
        End If

        searchOrderNum = txtOrdNo.Text
        searchCustID = txtCustName.Tag
        'Dim confirmStatus As String = cbxOrderStatus.Value
        searchCustName = txtCustName.Text
        searchYr = ucYM.Year
        searchMon = ucYM.Month
        searchDateFrom = New Date(searchYr, searchMon, 1)
        searchDateEnd = searchDateFrom.Value.AddMonths(1).AddDays(-1)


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

    Sub LoadChildBands(ByVal gr As UltraGridRow)
        Dim dc As OrderTransferSheet = gr.Tag
        Dim orderNum As String = dc.OrderNum
        'OrderItems = BeautyBase.OrderFactory.GetOrderItemsByOrderPkey(pkey).OrderBy(Function(p) p.heal_detail_no).ToList
        'ProdItems = BeautyBase.OrderFactory.GetProdOrderItems_Simple(orderno).OrderBy(Function(p) p.prod_no).ToList
        'orderPayments = BeautyBase.OrderFactory.GetOrderPaymentsByOrderNum(orderno).OrderBy(Function(p) p.create_date).ToList
    End Sub

    Private Sub grdResult_AfterRowExpanded(sender As Object, e As RowEventArgs) Handles grdResult.AfterRowExpanded

    End Sub

    Private Sub grdResult_AfterSelectChange(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdResult.AfterSelectChange

    End Sub
    Private Sub grdResult_BeforeRowExpanded(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CancelableRowEventArgs) Handles grdResult.BeforeRowExpanded
        Dim gr = e.Row

        If gr.Tag IsNot Nothing AndAlso TypeOf (gr.Tag) Is OrderTransferSheet Then
            Dim ordObj As OrderTransferSheet = gr.Tag
            Dim order_num As String = ordObj.OrderNum

            'If Not ordObj.Accepted.HasValue Then
            '    ordObj.Accepted = False
            'End If
            'Dim toTransfereeName As String = ordObj.ToTransfereeName
            'If ordObj.Accepted Then
            '    If Not bwLoadSubItem.IsBusy Then
            '        pb.ShowLoadingBar()
            '        bwLoadSubItem.RunWorkerAsync(gr)
            '    End If
            'Else
            '    Factory.ShowBalloonTip(String.Format("[{0}]尚未接受此委託單", toTransfereeName))
            'End If


            'LoadSubItems(e.Row)
            Select Case e.Row.Band.Key
                Case "ord010"
                    If Not bwLoadSubItem.IsBusy Then
                        pb.ShowLoadingBar(LangTo("載入訂單明細項目中"))
                        'pb.ShowProgressBar()
                        bwLoadSubItem.RunWorkerAsync(e.Row)
                    Else
                        e.Cancel = True
                    End If
            End Select
        End If

    End Sub

    Private Sub grdResult_AfterRowActivate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles grdResult.AfterRowActivate
        'If grdResult.ActiveRow.Band.ParentBand Is Nothing Then
        '    UltraToolbarsManager1.Tools("mnuConsult").SharedProps.Enabled = True

        '    'UltraToolbarsManager1.Tools("mnuCustInfo").SharedProps.Enabled = True
        '    UltraToolbarsManager1.Tools("mnuPrint").SharedProps.Enabled = True


        'Else
        '    UltraToolbarsManager1.Tools("mnuConsult").SharedProps.Enabled = False

        '    'UltraToolbarsManager1.Tools("mnuPrint").SharedProps.Enabled = False
        '    'UltraToolbarsManager1.Tools("mnuCustInfo").SharedProps.Enabled = False
        'End If
    End Sub

    Private Sub grdResult_DoubleClickRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles grdResult.DoubleClickRow
        If e.Row.Band.ParentBand Is Nothing Then
            'Dim frm As New Frm訂單審核明細
            'frm.ordHeader = e.Row.Tag
            'If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
            '    btnSearch.PerformClick()
            'End If
        Else
        End If
    End Sub

    Private Sub grdResult_ClickCellButton(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdResult.ClickCellButton
        If e.Cell.Row.Band.ParentBand Is Nothing Then
            Select Case e.Cell.Column.Key
                Case "OrderNum"
                    Dim dc As OrderTransferSheet = e.Cell.Row.Tag
                    Dim orderNum = dc.OrderNum
                    Dim frm As New frmOrderViewer
                    OrderFactory.CurrentFormMode = Factory.enuFormMode.Display
                    'frm.currentTreatMode = frmOrderSheet.enuTreatMode.Confirm
                    'frm.ShowOrderInfo(orderNum)
                    'frm.ShowDialog(Me)

                    Dim frmO = New frmOrderSheet()
                    frmO.ShowOrderInfo(orderNum)
                    frmO.Show(Me)
                Case "btnViewStatus"
                    Dim status As String = e.Cell.Tag
                    Select Case status
                        Case "ViewOrder"
                            If e.Cell.Row.Expanded Then
                                e.Cell.Row.Expanded = False
                            End If
                            e.Cell.Row.Expanded = True
                        Case "CancelRequest"
                            Dim dc As OrderTransferSheet = e.Cell.Row.Tag
                            Dim toTransfereeName As String = dc.ToTransfereeName
                            If MessageBox.Show(String.Format("[{0}] 要求取消訂單委託", toTransfereeName) & vbCrLf &
                                               "確定接受[取消訂單委託]", "系統提示", MessageBoxButtons.YesNo) = DialogResult.Yes Then
                                If Not bwAcceptCancelRequest.IsBusy Then
                                    pb.ShowLoadingBar("接受 [取消訂單委託]")
                                    bwAcceptCancelRequest.RunWorkerAsync(e.Cell.Row)
                                End If
                            End If
                        Case "AcceptCancelRequest"
                    End Select

            End Select
        End If
    End Sub

    Private Sub grdResult_InitializeRow(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.InitializeRowEventArgs) Handles grdResult.InitializeRow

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

    Dim OrderList As New List(Of OrderTransferSheet)
    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        Dim companyId = SysInfo.CompanyInfo.store_id
        OrderList = OrderTransferFactory.Instance.GetOrderTransferSheet("F", companyId,
                                                                        searchDateType,
                                                                        searchDateFrom,
                                                                        searchDateEnd,
                                                                        searchOrderNum,
                                                                        searchCustID
                                                                        )
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(New MethodInvoker(Sub()
                                          Dim lst As List(Of OrderTransferSheet) = OrderList

                                          dsRecords.Rows.Clear()
                                          dsRecords.Rows.SetCount(lst.Count)
                                          lblCount.Text = String.Format("查詢共 {0} 筆", lst.Count)
                                          For i As Integer = 0 To lst.Count - 1
                                              Dim dc As OrderTransferSheet = lst(i)
                                              Dim gr = grdResult.Rows(i)
                                              Dim dr As UltraDataRow = gr.ListObject
                                              dr.Tag = dc
                                              gr.Tag = dc
                                              With gr
                                                  .Cells("OrderNum").Value = lst(i).OrderNum
                                                  .Cells("CustId").Value = lst(i).CustId
                                                  .Cells("CustName").Value = lst(i).CustName

                                                  .Cells("OrderCreateUser").Value = lst(i).OrderCreateUser
                                                  .Cells("OrderDate").Value = lst(i).OrderDate

                                                  .Cells("CreateUser").Value = lst(i).CreateUser
                                                  .Cells("CreateDate").Value = lst(i).CreateDate
                                                  If Not lst(i).Accepted.HasValue Then
                                                      lst(i).Accepted = False
                                                  End If
                                                  If lst(i).Accepted.HasValue Then
                                                      If lst(i).Accepted.Value Then
                                                          .Cells("Accepted").Value = "已接受"
                                                      Else
                                                          .Cells("Accepted").Value = ""
                                                      End If
                                                  Else
                                                      .Cells("Accepted").Value = ""
                                                  End If

                                                  .Cells("AcceptedUser").Value = lst(i).AcceptedUser
                                                  If lst(i).AcceptedDate.HasValue Then
                                                      .Cells("AcceptedDate").Value = lst(i).AcceptedDate
                                                  End If

                                                  '.Cells("ToTransfereeId").Value = lst(i).ToTransfereeId
                                                  .Cells("ToTransfereeName").Value = lst(i).ToTransfereeName

                                                  .Cells("ToTransfereeOrderNum").Value = lst(i).ToTransfereeOrderNum
                                                  If lst(i).ToTransfereeOrderDate.HasValue Then
                                                      .Cells("ToTransfereeOrderDate").Value = lst(i).ToTransfereeOrderDate
                                                  End If
                                                  .Cells("ToTransfereeOrderCreateUser").Value = lst(i).ToTransfereeOrderCreateUser

                                                  If Not dc.CancelRequest.HasValue Then
                                                      dc.CancelRequest = False
                                                  End If
                                                  If Not dc.AcceptCancelRequest.HasValue Then
                                                      dc.AcceptCancelRequest = False
                                                  End If
                                                  If Not String.IsNullOrEmpty(lst(i).ToTransfereeOrderNum) Then
                                                      If dc.CancelRequest Then
                                                          If dc.AcceptCancelRequest Then
                                                              .Cells("btnViewStatus").Tag = "AcceptCancelRequest"

                                                              .Cells("btnViewStatus").Value = "接受[取消訂單委託]"
                                                              .Cells("btnViewStatus").Style = ColumnStyle.Default
                                                              .Cells("btnViewStatus").ButtonAppearance.BackColor = Drawing.Color.FromArgb(255, 204, 204, 255)
                                                              .Cells("btnViewStatus").Activation = Activation.Disabled
                                                          Else
                                                              .Cells("btnViewStatus").Tag = "CancelRequest"

                                                              .Cells("btnViewStatus").Value = "要求[取消訂單委託]"
                                                              .Cells("btnViewStatus").Style = ColumnStyle.Button
                                                              .Cells("btnViewStatus").ButtonAppearance.BackColor = Drawing.Color.FromArgb(255, 255, 204, 204)
                                                              .Cells("btnViewStatus").Activation = Activation.NoEdit
                                                          End If
                                                      Else
                                                          .Cells("btnViewStatus").Tag = "ViewOrder"

                                                          .Cells("btnViewStatus").Value = "檢視訂單執行狀態"
                                                          .Cells("btnViewStatus").Style = ColumnStyle.Button
                                                          .Cells("btnViewStatus").ButtonAppearance.BackColor = Drawing.Color.FromArgb(255, 204, 255, 204)
                                                          .Cells("btnViewStatus").Activation = Activation.NoEdit
                                                      End If
                                                  Else
                                                      .Cells("btnViewStatus").Value = "等待委託"
                                                      .Cells("btnViewStatus").Tag = ""
                                                      .Cells("btnViewStatus").Style = ColumnStyle.Default
                                                      .Cells("btnViewStatus").ButtonAppearance.BackColor = Drawing.Color.Transparent
                                                      .Cells("btnViewStatus").Activation = Activation.Disabled
                                                  End If

                                                  '.Cells("payable_amount").Value = lst(i).payable_amount
                                                  '.Cells("payment").Value = lst(i).payment
                                                  '.Cells("is_paidoff").Value = lst(i).is_paidoff
                                                  '.Cells("is_closed").Value = lst(i).is_closed
                                                  '.Cells("cust_name").Value = lst(i).cust_name
                                                  '.Cells("create_name").Value = lst(i).create_name
                                                  '.Cells("create_date").Value = lst(i).create_date
                                                  '.Cells("balance").Value = lst(i).balance
                                                  '.Cells("is_approved").Value = lst(i).is_approved
                                                  '.Cells("comm_type").Value = lst(i).comm_type
                                                  'If lst(i).perc_comm.HasValue Then
                                                  '    .Cells("perc_comm").Value = lst(i).perc_comm
                                                  'End If
                                                  'If lst(i).commission.HasValue Then
                                                  '    .Cells("commission").Value = lst(i).commission
                                                  'End If
                                                  'If lst(i).latest_payment_date IsNot Nothing Then
                                                  '    .Cells("latest_payment_date").Value = Convert.ToDateTime(lst(i).latest_payment_date).ToString("yyyy/MM/dd")
                                                  'End If
                                                  '.Cells("auditor").Value = lst(i).auditor
                                                  'If lst(i).audit_date.HasValue Then
                                                  '    .Cells("audit_date").Value = lst(i).audit_date.Value.ToString("yyyy/MM/dd HH:mm:ss")
                                                  'End If
                                                  '.Cells("ord_shared_user").Value = lst(i).ord_shared_user
                                                  .Update()
                                              End With

                                              If dc.CancelRequest.HasValue AndAlso dc.CancelRequest.Value Then
                                                  gr.Appearance.BackColor = Drawing.Color.FromArgb(255, 255, 204, 204)
                                              Else
                                                  gr.Appearance.BackColor = Drawing.Color.Transparent
                                              End If
                                              gr.Update()

                                          Next
                                          pb.Hide()
                                      End Sub))
    End Sub

    Private Sub bwLoadSubItem_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadSubItem.DoWork
        LoadSubItems(e.Argument)
        e.Result = e.Argument
    End Sub

    Sub LoadSubItems(ByVal gr As UltraGridRow)
        Dim dc As OrderTransferSheet = gr.Tag
        Dim orderNum As String = dc.ToTransfereeOrderNum
        Dim toTransfereeId As Integer = dc.ToTransfereeId
        OrderItems = BeautyBase.OrderTransferFactory.Instance.Get療程記錄項目(toTransfereeId, orderNum)
    End Sub

    Private Sub bwLoadSubItem_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadSubItem.RunWorkerCompleted
        Dim dr As UltraGridRow = e.Result
        BeginInvoke(Sub()
                        LoadingSubItemsBackToMain(dr)
                    End Sub)

        'BeginInvoke(New MethodInvoker(Sub()
        '                                  Dim dic As Dictionary(Of String, Object) = e.Result
        '                                  Dim gr As UltraGridRow = dic("gr")
        '                                  Dim paymentLst As List(Of ord010_payment) = dic("lst")
        '                                  Dim dr As UltraDataRow = gr.ListObject
        '                                  dr.GetChildRows("ordPayment").Clear()
        '                                  dr.GetChildRows("ordPayment").SetCount(paymentLst.Count)
        '                                  For j As Integer = 0 To paymentLst.Count - 1
        '                                      Dim grr = gr.ChildBands("ordPayment").Rows(j)
        '                                      Dim drr As UltraDataRow = grr.ListObject
        '                                      drr.Tag = paymentLst(j)
        '                                      With grr
        '                                          .Tag = paymentLst(j)
        '                                          .Cells("pkey").Value = paymentLst(j).pkey
        '                                          .Cells("order_num").Value = paymentLst(j).order_num
        '                                          If paymentLst(j).amount.HasValue AndAlso paymentLst(j).amount < 0 Then
        '                                              .Cells("spayment_type").Value = paymentLst(j).refund_type_name
        '                                          Else
        '                                              .Cells("spayment_type").Value = paymentLst(j).payment_descr
        '                                          End If

        '                                          .Cells("amount").Value = paymentLst(j).amount
        '                                          .Cells("invoice_type").Value = paymentLst(j).invoice_type
        '                                          .Cells("invoice_no").Value = paymentLst(j).invoice_no
        '                                          .Cells("bank_name").Value = paymentLst(j).bank_name
        '                                          If paymentLst(j).create_date.HasValue Then
        '                                              .Cells("create_date").Value = paymentLst(j).create_date.Value.ToString("yyyy/MM/dd")
        '                                          End If
        '                                          .Cells("is_reviewed").Value = paymentLst(j).is_reviewed
        '                                          .Update()
        '                                      End With
        '                                  Next
        '                                  pb.Hide()
        '                              End Sub))
    End Sub

    Sub LoadingSubItemsBackToMain(ByVal gr As UltraGridRow)
        Try
            Dim dr As UltraDataRow = Nothing
            dr = gr.ListObject
            dr.GetChildRows("ord010_items").Clear()
            Dim lst = OrderItems.Where(Function(p) Not p.parent_ckey.HasValue).ToList
            dr.GetChildRows("ord010_items").SetCount(lst.Count)
            Dim heal_detail_no As String = ""
            For i As Integer = 0 To lst.Count - 1
                Dim grr = gr.ChildBands("ord010_items").Rows(i)
                Dim drr As UltraDataRow = grr.ListObject
                With grr
                    .Tag = lst(i)
                    drr.Tag = lst(i)

                    .Cells("pkey").Value = lst(i).pkey
                    .Cells("heal_detail_no").Value = lst(i).heal_detail_no
                    Dim sale_method As String = lst(i).sale_type_name
                    If lst(i).parent_pkey.HasValue Then
                        sale_method = String.Format("子項-{0}", sale_method)
                    End If
                    .Cells("sale_method").Value = sale_method

                    heal_detail_no = lst(i).heal_detail_no
                    .Cells("master_name").Value = lst(i).master_name
                    .Cells("item_name").Value = lst(i).item_name
                    .Cells("detail_name").Value = lst(i).full_name
                    '.Cells("sale_method").Value = lst(i).sale_method
                    .Cells("unit").Value = lst(i).unit
                    If lst(i).sale_price.HasValue Then
                        .Cells("sale_price").Value = lst(i).sale_price
                    End If
                    If lst(i).discount.HasValue Then
                        .Cells("discount").Value = lst(i).discount
                    End If
                    .Cells("shared_payment").Value = lst(i).shared_payment
                    If lst(i).line_item.HasValue Then
                        .Cells("line_item").Value = lst(i).line_item
                    End If
                    If lst(i).parent_line_item.HasValue Then
                        .Cells("parent_line_item").Value = lst(i).parent_line_item
                        .Cells("parent_line_item").Appearance.BackColor = Color.FromArgb(255, 255, 224, 224)
                    End If

                    Select Case sale_method
                        Case "活動套組"
                            .Cells("record_status").Hidden = True
                            '.Cells("EditCombo").Hidden = True
                            .Appearance.BackColor = Color.FromArgb(255, 224, 255, 224)
                        Case Else
                            .Cells("total_use_qty").Value = String.Format("{0} {1}", lst(i).total_use_qty, lst(i).use_unit)
                            .Cells("available_use_qty").Value = String.Format("{0} {1}", lst(i).available_use_qty, lst(i).use_unit)

                            .Cells("use_unit").Value = lst(i).use_unit
                            .Cells("used_qty").Value = String.Format("{0} {1}", lst(i).therapy_used_qty, lst(i).use_unit)

                            .Cells("record").Value = String.Format("{0} 筆", lst(i).record_count)
                            If lst(i).record_id.HasValue Then
                                .Cells("record_id").Value = lst(i).record_id
                                '.Cells("EditCombo").Hidden = False
                                '.Cells("EditCombo").Value = "變更組合"
                            Else
                                '.Cells("EditCombo").Hidden = True
                                '.Cells("EditCombo").Value = ""
                            End If
                            If lst(i).update_date.HasValue Then
                                .Cells("update_date").Value = lst(i).update_date.Value.ToString("yyyy年MM月dd日")
                                .Cells("update_date").ToolTipText = lst(i).update_date.Value.ToString("yyyy年MM月dd日HH:mm:ss")
                            End If

                            .Cells("lblBalance").Value = String.Format("{0} {1}", lst(i).therapy_balance, lst(i).use_unit)

                            .Cells("therapy_status").Value = lst(i).therapy_status
                            .Cells("therapy_status_descr").Value = lst(i).therapy_status
                            .Cells("record_status").Value = lst(i).record_status

                            If Not lst(i).shared_payment.HasValue Then
                                lst(i).shared_payment = 0
                            End If

                            .Appearance.BackColor = Color.Transparent

                            If lst(i).parent_pkey.HasValue Then
                                Dim parent_pkey = lst(i).parent_pkey.Value
                                Dim parent_item = OrderItems.Where(Function(p) p.pkey = parent_pkey).FirstOrDefault
                                If parent_item IsNot Nothing Then
                                    Dim sale_price = parent_item.sale_price
                                    Dim shared_payment = parent_item.shared_payment
                                    If sale_price <> shared_payment Then
                                        '.Cells("EditCombo").Activation = Activation.Disabled
                                        '.Cells("EditCombo").ButtonAppearance.BackColor = Color.FromArgb(255, 204, 204, 204)
                                        '.Cells("EditCombo").ToolTipText = "收款分配尚未收足額(應收金額<>收款分配)"

                                        '.Cells("record_status").Activation = Activation.Disabled
                                        .Cells("record_status").ButtonAppearance.BackColor = Color.FromArgb(255, 204, 204, 204)
                                        .Cells("record_status").ToolTipText = "收款分配尚未收足額(應收金額<>收款分配)"
                                    End If
                                End If
                            End If
                    End Select

                    .ExpansionIndicator = ShowExpansionIndicator.CheckOnDisplay
                    .Update()
                End With
            Next

        Catch ex As Exception
        Finally
            pb.Hide()
        End Try
    End Sub

    Private Sub grdResult_Paint(sender As Object, e As PaintEventArgs) Handles grdResult.Paint
        If grdResult.ActiveRow IsNot Nothing Then
            UltraToolbarsManager1.Tools("移除委託訂單").SharedProps.Enabled = True
        Else
            UltraToolbarsManager1.Tools("移除委託訂單").SharedProps.Enabled = False
        End If
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        txtOrdNo.Text = String.Empty
        txtCustName.Text = String.Empty
        txtCustName.Tag = Nothing
        Dim svrDate = Factory.ServerDateTime
        ucYM.Year = svrDate.Year
        ucYM.Month = svrDate.Month
        cbxOrderStatus.Value = String.Empty
    End Sub

    Private Sub chkOrderDate_Click(sender As Object, e As EventArgs)
        ucYM.Enabled = True
    End Sub

    Private Sub UltraToolbarsManager1_ToolClick_1(sender As Object, e As ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "關閉"
                Me.Close()
            Case "新增委託訂單"
                Dim frm As New FrmAdd委託手術訂單()
                If frm.ShowDialog(Me) = DialogResult.OK Then
                    btnSearch.PerformClick()
                End If
            Case "移除委託訂單"
                If grdResult.ActiveRow IsNot Nothing Then
                    Dim gr As UltraGridRow = grdResult.ActiveRow
                    Dim dc As OrderTransferSheet = gr.Tag
                    If Not dc.Accepted.HasValue Then
                        dc.Accepted = False
                    End If
                    If dc.Accepted Then
                        MessageBox.Show("此委託單已被接受" & vbCrLf & "不得被刪除", "系統警告", MessageBoxButtons.OK)
                        Exit Sub
                    End If
                    If MessageBox.Show(String.Format("確定刪除此委託單[{0}]", dc.OrderNum), "系統訊息", MessageBoxButtons.YesNo) = DialogResult.Yes Then
                        If Not bwDeleteSheet.IsBusy Then
                            pb.ShowLoadingBar(String.Format("刪除委託單[{0}]...", dc.OrderNum))
                            bwDeleteSheet.RunWorkerAsync(grdResult.ActiveRow)
                        End If
                    End If

                End If
        End Select
    End Sub

    Private Sub grdResult_DoubleClickCell(sender As Object, e As DoubleClickCellEventArgs) Handles grdResult.DoubleClickCell

    End Sub

    Private Sub bwAcceptCancelRequest_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwAcceptCancelRequest.DoWork
        Dim gr As UltraGridRow = e.Argument
        Dim dc As OrderTransferSheet = gr.Tag
        Dim orderNum As String = dc.OrderNum
        Dim rs = OrderTransferFactory.Instance.AcceptCancelRequest(orderNum)
        rs.Tag = gr
        e.Result = rs
    End Sub

    Private Sub bwAcceptCancelRequest_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwAcceptCancelRequest.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        If e.Error Is Nothing Then
                            Dim rs As ReturnStatus = e.Result
                            If rs.IsSuccess Then
                                Factory.ShowBalloonTip("已接受[取消委託訂單]")

                                Dim gr As UltraGridRow = rs.Tag
                                gr.Cells("btnViewStatus").Tag = "AcceptCancelRequest"
                                gr.Cells("btnViewStatus").Value = "接受[取消訂單委託]"
                                gr.Cells("btnViewStatus").Style = ColumnStyle.Default
                                gr.Cells("btnViewStatus").ButtonAppearance.BackColor = Drawing.Color.FromArgb(255, 204, 204, 255)
                                gr.Cells("btnViewStatus").Activation = Activation.Disabled
                            Else
                                MessageBox.Show(rs.message, "系統訊息", MessageBoxButtons.OK)
                            End If
                        End If
                    End Sub)
    End Sub

    Private Sub bwDeleteSheet_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwDeleteSheet.DoWork
        Dim gr As UltraGridRow = e.Argument
        Dim dc As OrderTransferSheet = gr.Tag
        If Not dc.Accepted.HasValue Then
            dc.Accepted = False
        End If
        Dim rs = OrderTransferFactory.Instance.DeleteTransferOrder(dc)
        rs.Tag = gr
        e.Result = rs
    End Sub

    Private Sub bwDeleteSheet_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwDeleteSheet.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        Dim gr As UltraGridRow = rs.Tag
                        If rs.IsSuccess Then
                            gr.Delete(False)
                            Factory.ShowBalloonTip("此委託單已刪除")
                        Else
                            MessageBox.Show(rs.message, "系統訊息", MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub

    Private Sub Frm委託手術訂單A_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyCode
            Case Keys.T
                Factory.SetUcYearMonthPermission(ucYM)
        End Select
    End Sub
End Class