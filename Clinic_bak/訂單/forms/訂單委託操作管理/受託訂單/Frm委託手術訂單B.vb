Imports Infragistics.Win.UltraWinToolbars
Imports Infragistics.Win
Imports BeautyDAL
Imports Infragistics.Win.UltraWinGrid
Imports BeautyBase
Imports System.ComponentModel

Public Class Frm委託手術訂單B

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
        If rbnAcceptDate.Checked Then
            searchDateType = "A"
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
        Dim fromTransfererId = dc.FromTransfererId

        With OrderTransferFactory.Instance
            OrderItems = .GetOrderItemsByOrderNum(fromTransfererId, orderNum).OrderBy(Function(p) p.heal_detail_no).ToList
            ProdItems = .GetProdOrderItems(fromTransfererId, orderNum).OrderBy(Function(p) p.prod_no).ToList
            orderPayments = .GetOrderPaymentsByOrderNum(fromTransfererId, orderNum).OrderBy(Function(p) p.create_date).ToList
        End With
    End Sub

    Private Sub grdResult_AfterRowExpanded(sender As Object, e As RowEventArgs)

    End Sub

    Private Sub grdResult_AfterSelectChange(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs)

    End Sub

    Private Sub grdResult_AfterRowActivate(ByVal sender As System.Object, ByVal e As System.EventArgs)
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

    Private Sub grdResult_DoubleClickRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs)
        'If e.Row.Band.ParentBand Is Nothing Then
        '    Dim frm As New Frm訂單審核明細 ' FrmOrderConfirmSheet
        '    frm.ordHeader = e.Row.Tag
        '    If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
        '        btnSearch.PerformClick()
        '        'Dim ord = frm.ordHeader
        '        'e.Row.Tag = ord
        '        'With e.Row
        '        '    .Cells("is_approved").Value = ord.is_approved
        '        '    .Cells("comm_type").Value = ord.comm_type
        '        '    If ord.perc_comm.HasValue Then
        '        '        .Cells("perc_comm").Value = ord.perc_comm
        '        '    End If
        '        '    If ord.commission.HasValue Then
        '        '        .Cells("commission").Value = ord.commission
        '        '    End If
        '        '    .Cells("auditor").Value = ord.auditor
        '        '    If ord.audit_date.HasValue Then
        '        '        .Cells("audit_date").Value = ord.audit_date.Value.ToString("yyyy/MM/dd HH:mm:ss")
        '        '    End If
        '        'End With

        '    End If
        'Else
        'End If
    End Sub

    Private Sub grdResult_ClickCellButton(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdResult.ClickCellButton
        If e.Cell.Row.Band.ParentBand Is Nothing Then
            Select Case e.Cell.Column.Key
                Case "btnDeleteOrder"
                    If Not bwDeleteOrder.IsBusy Then
                        pb.ShowLoadingBar("刪除訂單...")
                        bwDeleteOrder.RunWorkerAsync(e.Cell.Row)
                    End If
                Case "ToTransfereeOrderNum"
                    If e.Cell.Row.Band.Key = "ord010" Then
                        Dim orderNum As String = Trim(e.Cell.Value & "")
                        If Not String.IsNullOrEmpty(orderNum) Then
                            Dim frm As New frmOrderViewer
                            OrderFactory.CurrentFormMode = Factory.enuFormMode.Display
                            'frm.currentTreatMode = frmOrderSheet.enuTreatMode.Confirm
                            'frm.ShowOrderInfo(orderNum)
                            'frm.ShowDialog(Me)

                            Dim frmO = New frmOrderSheet()
                            frmO.ShowOrderInfo(orderNum)
                            frmO.Show(Me)
                        End If
                    End If
                Case "btnView"
                    If e.Cell.Row.Band.Key = "ord010" Then
                        If e.Cell.Row.Expanded Then
                            e.Cell.Row.Expanded = False
                        End If
                        e.Cell.Row.Expanded = True
                    End If
                Case "Accepted"
                    Dim dc As OrderTransferSheet = e.Cell.Row.Tag
                    Dim orderNum As String = dc.OrderNum
                    Dim action As String = e.Cell.Tag & ""
                    If Not dc.Accepted.HasValue Then
                        dc.Accepted = False
                    End If
                    Select Case action
                        Case "Accept"
                            Dim accepted = dc.Accepted.Value
                            If Not accepted Then
                                Dim frm As New FrmCreate委託手術訂單B
                                frm.Sheet = dc
                                If frm.ShowDialog() = DialogResult.OK Then
                                    orderNum = dc.ToTransfereeOrderNum
                                    e.Cell.Row.Cells("ToTransfereeOrderNum").Value = dc.ToTransfereeOrderNum
                                    If Not String.IsNullOrEmpty(dc.ToTransfereeOrderNum) Then
                                        e.Cell.Row.Cells("ToTransfereeOrderNum").Activation = Activation.NoEdit
                                        e.Cell.Row.Cells("ToTransfereeOrderNum").ButtonAppearance.BackColor = Drawing.Color.FromArgb(255, 204, 255, 204)
                                    Else
                                        e.Cell.Row.Cells("ToTransfereeOrderNum").Activation = Activation.Disabled
                                        e.Cell.Row.Cells("ToTransfereeOrderNum").ButtonAppearance.BackColor = Drawing.Color.Transparent
                                    End If

                                    e.Cell.Row.Cells("ToTransfereeOrderDate").Value = dc.ToTransfereeOrderDate
                                    e.Cell.Row.Cells("ToTransfereeOrderCreateUser").Value = dc.ToTransfereeOrderCreateUser

                                    e.Cell.Row.Cells("AcceptedDate").Value = dc.AcceptedDate
                                    e.Cell.Row.Cells("AcceptedUser").Value = dc.AcceptedUser

                                    If dc.Accepted Then
                                        e.Cell.Row.Cells("Accepted").Value = "己接收"
                                        e.Cell.Row.Cells("Accepted").ButtonAppearance.BackColor = Drawing.Color.FromArgb(255, 204, 204, 255)
                                        e.Cell.Row.Cells("Accepted").Activation = Activation.Disabled
                                    Else
                                        e.Cell.Row.Cells("Accepted").Value = "接收委託"
                                        e.Cell.Row.Cells("Accepted").ButtonAppearance.BackColor = Drawing.Color.FromArgb(255, 255, 192, 192)
                                        e.Cell.Row.Cells("Accepted").Activation = Activation.NoEdit
                                    End If



                                    OrderFactory.CurrentFormMode = Factory.enuFormMode.Update
                                    Dim frmO = New frmOrderSheet()
                                    frmO.ShowOrderInfo(orderNum)
                                    frmO.Show(Me)
                                    'Dim frmO As New frmOrderViewer
                                    'frmO.currentTreatMode = frmOrderSheet.enuTreatMode.Confirm
                                    'frmO.ShowOrderInfo(orderNum)
                                    'frmO.ShowDialog(Me)
                                End If
                            End If
                        Case "CancelRequest"
                            Dim toTransfereeOrderNum As String = dc.ToTransfereeOrderNum
                            If OrderFactory.Check是否已收款(toTransfereeOrderNum) Then
                                MessageBox.Show("此訂單已有本店收款資訊" & vbCrLf & "不可取消委託!!", "刪除失敗")
                                Exit Sub
                            ElseIf InvFactory.Check是否已領貨(toTransfereeOrderNum) Then
                                MessageBox.Show("此訂單已有領貨記錄" & vbCrLf & "不可取消委託!!", "刪除失敗")
                                Exit Sub
                            End If

                            Dim fromTransfererName As String = dc.FromTransfererName
                            If MessageBox.Show(String.Format("向 [{0}] 要求取消委託", fromTransfererName) & vbCrLf & "確定送出要求取消委託?", "接受委託確認", MessageBoxButtons.YesNo) = DialogResult.Yes Then
                                If Not bwCancelRequest.IsBusy Then
                                    pb.ShowLoadingBar("送出取消委託要求")
                                    bwCancelRequest.RunWorkerAsync(e.Cell.Row)
                                End If
                            End If
                        Case "Cancel"
                            Dim fromTransfererName As String = dc.FromTransfererName
                            If MessageBox.Show(String.Format("確定 刪除[{0}]的委託訂單?", fromTransfererName), "刪除委託訂單確認", MessageBoxButtons.YesNo) = DialogResult.Yes Then
                                If Not bwDeleteOrder.IsBusy Then
                                    pb.ShowLoadingBar("刪除委託訂單")
                                    bwDeleteOrder.RunWorkerAsync(e.Cell.Row)
                                End If
                            End If
                        Case "PendingCancel"


                    End Select



            End Select
        ElseIf e.Cell.Row.Band.ParentBand IsNot Nothing Then
            Dim pkey As Guid = e.Cell.Row.Cells("pkey").Value
            Dim heal_detail_no As String = e.Cell.Row.Cells("heal_detail_no").Value
            Dim order_num As String = ""
            If e.Cell.Row.ParentRow IsNot Nothing Then
                order_num = e.Cell.Row.ParentRow.Cells("order_num").Value

            End If
        End If

    End Sub
    Function Test_Fibonacci() As String
        Dim ret As String = ""
        Dim arr As New List(Of Double)
        arr.Add(0)
        For i As Integer = 0 To 20
            Dim nextVal As Integer = 0
            If arr.Count < 2 Then
                arr.Add(1)
            Else
                arr.Add(arr.OrderByDescending(Function(p) p).Take(2).Sum())
            End If
        Next
        ret = String.Join(",", arr.ToArray)
        Return ret
    End Function

    Private Sub grdResult_InitializeRow(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.InitializeRowEventArgs)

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
        OrderList = OrderTransferFactory.Instance.GetOrderTransferSheet("T", companyId,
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
                                          dsOrd010.Rows.Clear()
                                          dsOrd010.Rows.SetCount(lst.Count)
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

                                                  If Not lst(i).CancelRequest.HasValue Then
                                                      lst(i).CancelRequest = False
                                                  End If
                                                  If Not lst(i).AcceptCancelRequest.HasValue Then
                                                      lst(i).AcceptCancelRequest = False
                                                  End If

                                                  .Cells("Accepted").Style = ColumnStyle.Button
                                                  .Cells("Accepted").Appearance.TextHAlign = HAlign.Center

                                                  If lst(i).Accepted Then
                                                      If lst(i).CancelRequest.Value Then
                                                          If lst(i).AcceptCancelRequest.Value Then
                                                              .Cells("Accepted").Value = "刪除委託訂單"
                                                              .Cells("Accepted").ButtonAppearance.BackColor = Drawing.Color.FromArgb(255, 255, 204, 204)
                                                              .Cells("Accepted").Appearance.BackColor = Drawing.Color.FromArgb(255, 255, 204, 204)
                                                              .Cells("Accepted").Activation = Activation.NoEdit
                                                              .Cells("Accepted").Tag = "Cancel"
                                                          Else
                                                              .Cells("Accepted").Value = "等待[取消委託]"
                                                              .Cells("Accepted").Appearance.BackColor = Drawing.Color.FromArgb(255, 204, 255, 204)
                                                              .Cells("Accepted").ButtonAppearance.BackColor = Drawing.Color.FromArgb(255, 204, 255, 204)
                                                              .Cells("Accepted").Activation = Activation.Disabled
                                                              .Cells("Accepted").Tag = "PendingCancel"
                                                              .Cells("Accepted").Style = ColumnStyle.Default
                                                              .Update()
                                                          End If
                                                      Else
                                                          .Cells("Accepted").Value = "要求取消委託"
                                                          .Cells("Accepted").ButtonAppearance.BackColor = Drawing.Color.FromArgb(255, 255, 204, 255)
                                                          .Cells("Accepted").Appearance.BackColor = Drawing.Color.FromArgb(255, 255, 204, 255)
                                                          .Cells("Accepted").Activation = Activation.NoEdit
                                                          .Cells("Accepted").Tag = "CancelRequest"
                                                      End If
                                                  Else
                                                      .Cells("Accepted").Value = "接收委託"
                                                      .Cells("Accepted").ButtonAppearance.BackColor = Drawing.Color.FromArgb(255, 255, 192, 192)
                                                      .Cells("Accepted").Appearance.BackColor = Drawing.Color.FromArgb(255, 255, 192, 192)
                                                      .Cells("Accepted").Activation = Activation.NoEdit
                                                      .Cells("Accepted").Tag = "Accept"
                                                  End If

                                                  .Cells("AcceptedUser").Value = lst(i).AcceptedUser
                                                  If lst(i).AcceptedDate.HasValue Then
                                                      .Cells("AcceptedDate").Value = lst(i).AcceptedDate
                                                  End If

                                                  .Cells("FromTransfererName").Value = lst(i).FromTransfererName

                                                  .Cells("ToTransfereeOrderNum").Value = lst(i).ToTransfereeOrderNum

                                                  If Not String.IsNullOrEmpty(lst(i).ToTransfereeOrderNum) Then
                                                      .Cells("ToTransfereeOrderNum").Activation = Activation.NoEdit
                                                      .Cells("ToTransfereeOrderNum").ButtonAppearance.BackColor = Drawing.Color.FromArgb(255, 204, 255, 204)
                                                  Else
                                                      .Cells("ToTransfereeOrderNum").Activation = Activation.Disabled
                                                      .Cells("ToTransfereeOrderNum").ButtonAppearance.BackColor = Drawing.Color.Transparent
                                                  End If

                                                  If lst(i).ToTransfereeOrderDate.HasValue Then
                                                      .Cells("ToTransfereeOrderDate").Value = lst(i).ToTransfereeOrderDate
                                                  End If
                                                  .Cells("ToTransfereeOrderCreateUser").Value = lst(i).ToTransfereeOrderCreateUser

                                                  .Cells("btnView").Value = "訂單內容"

                                                  .Cells("btnDeleteOrder").Value = "刪除訂單"
                                                  .Update()
                                              End With


                                              grdResult.Rows(i).Update()

                                          Next
                                          pb.Hide()
                                      End Sub))
    End Sub

    Private Sub bwLoadSubItem_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadSubItem.DoWork
        e.Result = e.Argument
        LoadChildBands(e.Argument)
    End Sub

    Private Sub bwLoadSubItem_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadSubItem.RunWorkerCompleted
        BeginInvoke(Sub()
                        SubItemsBackToMain(e.Result)
                    End Sub)
    End Sub

    Sub SubItemsBackToMain(ByVal gr As UltraGridRow)
        Try
            Dim ds_dr As UltraDataRow = gr.ListObject

            If ds_dr Is Nothing Then
                Exit Sub
            End If

            Dim lst = OrderItems.Where(Function(p) Not p.parent_pkey.HasValue AndAlso p.parent_ckey Is Nothing).OrderBy(Function(p) p.heal_detail_no).ToList()
            Dim eventlst = OrderItems.Where(Function(p) p.parent_pkey.HasValue AndAlso p.RecordState <> BaseBeauty.enuRecordState.Deleted).OrderBy(Function(p) p.parent_pkey).ToList()
            Dim eventlst_p = ProdItems.Where(Function(p) p.parent_pkey.HasValue AndAlso p.RecordState <> BaseBeauty.enuRecordState.Deleted).OrderBy(Function(p) p.parent_pkey).ToList()

            ds_dr.GetChildRows("ord010_items").Clear()
            ds_dr.GetChildRows("ord010_items").SetCount(lst.Count)
            For i As Integer = 0 To lst.Count - 1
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

                    .ExpansionIndicator = ShowExpansionIndicator.CheckOnDisplay
                    .Update()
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

                            drr1.Update()
                        Next
                    Else
                        .Appearance.BackColor = Drawing.Color.Transparent
                    End If

                    Dim parent_pkey As Guid = lst(i).pkey
                    If sale_type = "B" Then
                        Dim sum_shared_payment As Integer = 0
                        Dim vcList = eventlst.Where(Function(p) p.parent_pkey = parent_pkey).ToList()
                        Dim vcList_p = eventlst_p.Where(Function(p) p.parent_pkey = parent_pkey).ToList()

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
                            sum_shared_payment += dcc.shared_payment
                            gr_vc.Update()
                        Next
                        grr.Cells("shared_payment").Value = parent_shared_payment + sum_shared_payment
                        grr.Expanded = True
                    End If
                End With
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
            pb.Hide()
        End Try
    End Sub

    Private Sub grdResult_Paint(sender As Object, e As PaintEventArgs)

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

                End If
            Case "移除委託訂單"

        End Select
    End Sub

    Private Sub grdResult_BeforeRowExpanded(sender As Object, e As CancelableRowEventArgs) Handles grdResult.BeforeRowExpanded
        Select Case e.Row.Band.Key
            Case "ord010"
                If Not bwLoadSubItem.IsBusy Then
                    pb.ShowLoadingBar()
                    bwLoadSubItem.RunWorkerAsync(e.Row)
                Else
                    e.Cancel = True
                End If
        End Select
    End Sub

    Private Sub bwDeleteOrder_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwDeleteOrder.DoWork
        Dim gr As UltraGridRow = e.Argument
        Dim dc As OrderTransferSheet = gr.Tag
        Dim ToTransfereeOrderNum As String = dc.ToTransfereeOrderNum
        Dim rs As New ReturnStatus
        OrderHeader = OrderFactory.GetOrderByOrderNum(ToTransfereeOrderNum)
        If OrderHeader IsNot Nothing Then
            OrderHeader.is_active = False
            rs = OrderFactory.UpdateOrder(OrderHeader)
            If rs.IsSuccess Then
                dc.ToTransfereeOrderCreateUser = Nothing
                dc.ToTransfereeOrderDate = Nothing
                dc.ToTransfereeOrderNum = Nothing
                dc.Accepted = False
                dc.AcceptedDate = Nothing
                dc.AcceptedUser = Nothing

                rs = OrderTransferFactory.Instance.InitOrderTransferSheet(dc)
            End If
            rs.Tag = gr
        Else
            rs.IsSuccess = False
            rs.message = String.Format("訂單[#{0}]找不到", orderNum)
        End If
        e.Result = rs

    End Sub

    Private Sub bwDeleteOrder_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwDeleteOrder.RunWorkerCompleted
        Me.BeginInvoke(Sub()
                           pb.Hide()
                           Dim rs As ReturnStatus = e.Result
                           If rs.IsSuccess Then
                               Dim gr As UltraGridRow = rs.Tag
                               Dim dc As OrderTransferSheet = gr.Tag

                               gr.Cells("ToTransfereeOrderNum").Value = dc.ToTransfereeOrderNum
                               gr.Cells("ToTransfereeOrderDate").Value = DBNull.Value
                               gr.Cells("ToTransfereeOrderCreateUser").Value = dc.ToTransfereeOrderCreateUser

                               If dc.Accepted Then
                                   gr.Cells("Accepted").Value = "己接收"
                                   gr.Cells("Accepted").ButtonAppearance.BackColor = Drawing.Color.FromArgb(255, 204, 204, 255)
                                   gr.Cells("Accepted").Activation = Activation.Disabled
                               Else
                                   gr.Cells("Accepted").Value = "接收委託"
                                   gr.Cells("Accepted").ButtonAppearance.BackColor = Drawing.Color.FromArgb(255, 255, 192, 192)
                                   gr.Cells("Accepted").Activation = Activation.NoEdit
                               End If

                               gr.Cells("AcceptedDate").Value = DBNull.Value
                               gr.Cells("AcceptedUser").Value = Nothing
                               gr.Cells("Accepted").Tag = "Accept"

                               Factory.ShowBalloonTip("訂單已被刪除")
                           Else
                               MessageBox.Show(rs.message, "刪除失敗", MessageBoxButtons.OK)
                           End If
                       End Sub)
    End Sub

    Private Sub bwCancelRequest_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwCancelRequest.DoWork
        Dim gr As UltraGridRow = e.Argument
        Dim dc As OrderTransferSheet = gr.Tag
        Dim orderNum As String = dc.OrderNum
        Dim rs = OrderTransferFactory.Instance.OrderTransferSheetCancelRequest(orderNum)
        rs.Tag = gr
        e.Result = rs
    End Sub

    Private Sub bwCancelRequest_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwCancelRequest.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        If e.Error Is Nothing Then
                            Dim rs As ReturnStatus = e.Result
                            Dim gr As UltraGridRow = rs.Tag
                            If rs.IsSuccess Then
                                Factory.ShowBalloonTip("[要求取消委託] 己送出")
                                gr.Cells("Accepted").Value = "等待[取消委託]"
                                gr.Cells("Accepted").ButtonAppearance.BackColor = Drawing.Color.FromArgb(255, 204, 255, 204)
                                gr.Cells("Accepted").Activation = Activation.Disabled
                                gr.Cells("Accepted").Tag = "PendingCancel"
                            Else
                                MessageBox.Show(rs.message, "系統錯誤", MessageBoxButtons.OK)
                            End If
                        Else
                            MessageBox.Show(e.Error.Message, "系統誤錯", MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub

    Private Sub bwDeleteTransferOrder_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwDeleteTransferOrder.DoWork
        Dim gr As UltraGridRow = e.Argument
        Dim dc As OrderTransferSheet = gr.Tag
        Dim orderNum As String = dc.OrderNum
        OrderTransferFactory.Instance()
    End Sub

    Private Sub bwDeleteTransferOrder_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwDeleteTransferOrder.RunWorkerCompleted

    End Sub

    Private Sub Frm委託手術訂單B_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyCode
            Case Keys.T
                Factory.SetUcYearMonthPermission(ucYM)
        End Select
    End Sub
End Class