Public Class ucOrderInfo
    Enum enuDisplayType
        StandardDisplay
        ClaimDisplay
    End Enum

    Private _ShowOperationAdjustA As Boolean = False
    Public Property ShowOperationAdjustA() As Boolean
        Get
            Return _ShowOperationAdjustA
        End Get
        Set(ByVal value As Boolean)
            _ShowOperationAdjustA = value
        End Set
    End Property

    Private _DisplayType As enuDisplayType = enuDisplayType.StandardDisplay
    Public Property DisplayType() As enuDisplayType
        Get
            Return _DisplayType
        End Get
        Set(ByVal value As enuDisplayType)
            _DisplayType = value
        End Set
    End Property


    Private _OrderNum As String
    Public Property OrderNum() As String
        Get
            Return _OrderNum
        End Get
        Set(ByVal value As String)
            _OrderNum = value
        End Set
    End Property

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        orderHeader = Nothing
        orderItems = Nothing
        prodItems = Nothing
    End Sub

    Public Sub New(order_num As String)

        ' This call is required by the designer.
        InitializeComponent()
        orderHeader = Nothing
        orderItems = Nothing
        prodItems = Nothing
        ' Add any initialization after the InitializeComponent() call.
        OrderNum = order_num
    End Sub
    Dim WithEvents pb As New frmLoadingData
    Sub LoadOrderInfo(order_num As String)
        OrderNum = order_num
        pb.ShowLoadingBar("訂單查詢中 ..")
        bwLoadOrderHeader.RunWorkerAsync()
        'bwLoadOrder.RunWorkerAsync()
    End Sub

    Private Sub bwLoadOrder_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadOrder.DoWork
        orderHeader = OrderFactory.GetOrderByOrderNum(OrderNum)
        orderItems = OrderFactory.GetOrderItemsByOrderPkey(orderHeader.pkey)
        prodItems = OrderFactory.GetProdOrderItems(OrderNum)
    End Sub

    Sub FormClosing()
        bwLoadOrder = Nothing
        bwLoadOrderHeader = Nothing
    End Sub
    Private Sub bwLoadOrder_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadOrder.RunWorkerCompleted
        If InvokeRequired Then
            BeginInvoke(Sub()
                            LoadDataBackToMain()
                        End Sub)
        Else
            LoadDataBackToMain()
        End If

    End Sub

    Public Event LoadOrderInfoCompleted(sender As Object, rs As ReturnStatus)

    Private Sub LoadDataBackToMain()
        pb.Hide()
        LoadGrdItems()
        Dim rs As New ReturnStatus
        rs.IsSuccess = True
        RaiseEvent LoadOrderInfoCompleted(Me, rs)
    End Sub

    Private Sub LoadGrdItems()
        LoadHealItems()
        LoadBodyItems()

        grdItems.DisplayLayout.Override.AllowDelete = Infragistics.Win.DefaultableBoolean.False
        grdProdList.DisplayLayout.Override.AllowDelete = Infragistics.Win.DefaultableBoolean.False
    End Sub

    Private Sub LoadHealItems()
        dsHealItems.Rows.Clear()
        If orderItems IsNot Nothing Then
            Dim lst = orderItems.Where(Function(p) Not p.parent_pkey.HasValue AndAlso p.RecordState <> BaseBeauty.enuRecordState.Deleted).ToList()
            Dim eventlst = orderItems.Where(Function(p) p.parent_pkey.HasValue AndAlso p.RecordState <> BaseBeauty.enuRecordState.Deleted).OrderBy(Function(p) p.parent_pkey).ToList()
            Dim eventlst_p = prodItems.Where(Function(p) p.parent_pkey.HasValue AndAlso p.RecordState <> BaseBeauty.enuRecordState.Deleted).OrderBy(Function(p) p.parent_pkey).ToList()

            dsHealItems.Rows.SetCount(lst.Count)
            For i As Integer = 0 To lst.Count - 1
                Dim idxI As Integer = i
                Dim gr As UltraGridRow = grdItems.Rows(i) '.Band.AddNew
                gr.Tag = lst(i)
                Dim dr As UltraDataRow = gr.ListObject
                gr.Tag = lst(i)
                Dim parent_shared_payment As Integer = 0
                Dim sale_type As String = ""
                With lst(i)
                    sale_type = .sale_type
                    gr.Cells("pkey").Value = .pkey
                    gr.Cells("ord_pkey").Value = .ord_pkey
                    gr.Cells("heal_detail_no").Value = .heal_detail_no
                    gr.Cells("master_name").Value = .master_name
                    gr.Cells("item_name").Value = .item_name
                    gr.Cells("detail_name").Value = .detail_full_name ' .detail_name
                    gr.Cells("sale_method").Value = .sale_method
                    gr.Cells("sale_count").Value = .sale_count
                    If Not .sale_price.HasValue Then
                        .sale_price = 0
                    End If
                    If .parent_pkey.HasValue Then
                        If Not .event_sale_price.HasValue Then
                            .event_sale_price = 0
                        End If
                        gr.Cells("sale_price").Value = .event_sale_price
                    Else
                        gr.Cells("sale_price").Value = .sale_price
                    End If

                    gr.Cells("method_code").Value = .method_code
                    If Not .discount.HasValue Then
                        .discount = 0
                    End If
                    gr.Cells("discount").Value = .discount
                    If .qty.HasValue Then
                        gr.Cells("qty").Value = .qty
                    End If
                    gr.Cells("sale_type").Value = .sale_type_name
                    If Not .base_price.HasValue Then
                        .base_price = 0
                    End If
                    If .base_price.HasValue Then
                        gr.Cells("base_price").Value = .base_price
                    End If
                    If Not .shared_payment.HasValue Then
                        .shared_payment = 0
                    End If
                    If .shared_payment.HasValue Then
                        gr.Cells("shared_payment").Value = .shared_payment
                        parent_shared_payment = .shared_payment
                    End If

                    gr.Cells("photo_track").Value = .photo_track
                    If .ckey.HasValue Then
                        gr.Appearance.BackColor = GetCombinedTherapyColor()
                    Else
                        gr.Appearance.BackColor = Drawing.Color.Transparent
                    End If
                    If .parent_ckey.HasValue Then
                        gr.Cells("parent_ckey").Value = .parent_ckey
                    End If
                    If .defined_price.HasValue Then
                        gr.Cells("defined_price").Value = .defined_price
                    End If
                    If .heal_no = "01" OrElse .heal_no = "02" Then
                        gr.Cells("OperationAdjustA").Hidden = False
                    Else
                        gr.Cells("OperationAdjustA").Hidden = True
                    End If
                    gr.Cells("OperationAdjustA").Value = .OperationAdjustA
                    If .RatioA.HasValue Then
                        gr.Cells("OperationAdjustA").ToolTipText = .RatioA.Value
                    End If

                End With
                gr.ExpansionIndicator = ShowExpansionIndicator.CheckOnDisplay

                gr.Update()
                If lst(i).ckey.HasValue Then
                    Dim citemList = orderItems.Where(Function(p) p.parent_ckey.HasValue AndAlso p.parent_ckey = lst(idxI).ckey).ToList()
                    CType(gr.ListObject, UltraDataRow).GetChildRows("citems").SetCount(citemList.Count)
                    For j As Integer = 0 To citemList.Count - 1
                        Dim drr = gr.ChildBands("citems").Rows(j)
                        drr.Tag = citemList(j)
                        drr.Cells("pkey").Value = citemList(j).pkey
                        drr.Cells("parent_ckey").Value = citemList(j).parent_ckey
                        drr.Cells("ord_pkey").Value = citemList(j).ord_pkey
                        drr.Cells("sale_method").Value = citemList(j).sale_method
                        drr.Cells("heal_detail_no").Value = citemList(j).heal_detail_no
                        drr.Cells("qty").Value = citemList(j).qty
                        drr.Cells("sale_count").Value = citemList(j).sale_count
                        drr.Cells("detail_name").Value = citemList(j).detail_full_name
                        If Not citemList(j).sale_price.HasValue Then
                            citemList(j).sale_price = 0
                        End If
                        drr.Cells("sale_price").Value = citemList(j).sale_price
                        If Not citemList(j).discount.HasValue Then
                            citemList(j).discount = 0
                        End If
                        drr.Cells("discount").Value = citemList(j).discount
                        If Not citemList(j).defined_price.HasValue Then
                            citemList(j).defined_price = 0
                        End If
                        drr.Cells("defined_price").Value = citemList(j).defined_price
                        If Not citemList(j).shared_payment.HasValue Then
                            citemList(j).shared_payment = 0
                        End If
                        drr.Cells("shared_payment").Value = citemList(j).shared_payment
                        drr.Cells("create_name").Value = citemList(j).create_id
                        drr.Cells("create_date").Value = citemList(j).create_date.Value.ToString("yyyy/MM/dd")

                        drr.Update()
                    Next
                End If

                Dim parent_pkey As Guid = lst(i).pkey
                If sale_type = "B" Then
                    Dim sum_shared_payment As Integer = 0
                    Dim vcList = eventlst.Where(Function(p) p.parent_pkey = parent_pkey).ToList()
                    Dim vcList_p = eventlst_p.Where(Function(p) p.parent_pkey = parent_pkey).ToList()

                    Dim total_items As Integer = vcList.Count + vcList_p.Count
                    dr.GetChildRows("event").Clear()
                    dr.GetChildRows("event").SetCount(total_items)
                    For ii As Integer = 0 To vcList.Count - 1
                        Dim dcc = vcList(ii)
                        Dim gr_vc = gr.ChildBands("event").Rows(ii)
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

                    'For ii As Integer = 0 To vcList_p.Count - 1
                    '    Dim dcc = vcList_p(ii)
                    '    Dim curr_index As Integer = ii + vcList.Count
                    '    Dim gr_vc = gr.ChildBands("event").Rows(curr_index)
                    '    Dim dr_vc As UltraDataRow = gr_vc.ListObject
                    '    dr_vc.SetCellValue("sale_type", dcc.sale_type_name)
                    '    dr_vc.SetCellValue("item_no", dcc.prod_no)
                    '    dr_vc.SetCellValue("item_name", dcc.prod_name)
                    '    dr_vc.SetCellValue("qty", dcc.qty)
                    '    Dim prod_unit As String = ""
                    '    prod_unit = dcc.prod_spec
                    '    If Not String.IsNullOrEmpty(dcc.prod_unit) Then
                    '        prod_unit &= "/" & dcc.prod_unit
                    '    End If
                    '    dr_vc.SetCellValue("unit", prod_unit)
                    '    dr_vc.SetCellValue("event_sale_price", dcc.event_sale_price)
                    '    dr_vc.SetCellValue("shared_payment", dcc.shared_payment)
                    '    sum_shared_payment += dcc.shared_payment
                    '    gr_vc.Update()
                    'Next


                    gr.Cells("shared_payment").Value = parent_shared_payment + sum_shared_payment
                    gr.Expanded = True
                End If
            Next
        End If
    End Sub

    Private Sub LoadBodyItems()
        Dim lst = prodItems.Where(Function(p) p.RecordState <> BaseBeauty.enuRecordState.Deleted).ToList()
        '活動套組項目
        Dim actLst = lst.Where(Function(p) p.parent_pkey.HasValue).ToList()
        '活動套組項目parent_key不存在活動套組主項
        Dim nonexistActList = actLst.Where(Function(p) Not orderItems.Where(Function(o) o.pkey = p.parent_pkey).Any).ToList()
        If nonexistActList.Count > 0 Then
            For Each item In nonexistActList
                lst.Remove(item)
            Next
        End If

        dsBodyItems.Rows.Clear()
        dsBodyItems.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim gr As UltraGridRow = grdProdList.Rows(i) '.Band.AddNew()  'grdItems.Rows(i) '.Band.AddNew
            gr.Tag = lst(i)
            Dim dr As UltraDataRow = gr.ListObject
            dr.Tag = lst(i)
            With lst(i)
                gr.Cells("pkey").Value = .pkey
                gr.Cells("orderP_num").Value = .orderP_num
                gr.Cells("prod_no").Value = .prod_no
                gr.Cells("prod_name").Value = .prod_name
                gr.Cells("prod_spec").Value = .prod_spec
                gr.Cells("prod_unit").Value = .prod_unit

                gr.Cells("qty").Value = .qty
                gr.Cells("unit_price").Value = .unit_price
                If Not .defined_price.HasValue Then
                    .defined_price = 0
                End If
                gr.Cells("defined_price").Value = .defined_price
                If String.IsNullOrEmpty(.sale_type_name) Then
                    Dim qrySaleType = LookupFactory.GetSaleTypes(.sale_type).FirstOrDefault
                    If qrySaleType IsNot Nothing Then
                        .sale_type_name = qrySaleType.type_name
                    End If
                End If
                If .parent_pkey.HasValue Then
                    gr.Cells("sale_type").Value = String.Format("{0}-活動", .sale_type_name)
                Else
                    gr.Cells("sale_type").Value = .sale_type_name
                End If

                If .parent_pkey.HasValue Then
                    If Not .event_sale_price.HasValue Then
                        .event_sale_price = 0
                    End If
                    gr.Cells("sale_price").Value = .event_sale_price
                Else
                    gr.Cells("sale_price").Value = .sale_price
                End If

                If Not .base_price.HasValue Then
                    .base_price = 0
                End If
                gr.Cells("base_price").Value = .base_price * .qty

                If .shared_payment.HasValue Then
                    gr.Cells("shared_payment").Value = .shared_payment
                End If

                gr.Cells("qty_acceptable").Value = .qty_acceptable
                gr.Cells("qty_claimed").Value = .qty_claimed
                gr.Cells("qty_balance").Value = .qty_balance
                gr.Cells("qty_stock").Value = .qty_stock
                gr.Update()
            End With
        Next

        If selectedProdIndex.HasValue AndAlso selectedProdIndex.Value >= 0 AndAlso grdProdList.Rows.Count > selectedProdIndex Then
            grdProdList.Rows(selectedProdIndex).Selected = True
            grdProdList_AfterSelectChange(grdProdList, Nothing)
        End If
    End Sub


    Private Sub bwLoadOrderHeader_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadOrderHeader.DoWork
        e.Result = OrderFactory.GetOrdersByOrderNum(OrderNum)
    End Sub

    Private Sub bwLoadOrderHeader_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadOrderHeader.RunWorkerCompleted
        Dim lst As List(Of ord010) = e.Result
        Dim rs As New ReturnStatus
        BeginInvoke(Sub()
                        pb.Hide()
                        If lst.Count = 0 Then
                            rs.IsSuccess = False
                            rs.message = String.Format("查無此訂單編號 [{0}]", OrderNum)
                            RaiseEvent LoadOrderInfoCompleted(Me, rs)
                        Else
                            If lst.Count > 1 Then
                                Dim frm As New Selectors.frmOrderListSelectors()
                                frm.OrderList = lst
                                If frm.ShowDialog(Me) = DialogResult.OK Then
                                    orderHeader = frm.ReturnOrder
                                    OrderNum = orderHeader.order_num
                                    BindOrderHeader()
                                    pb.ShowLoadingBar()
                                    bwLoadOrder.RunWorkerAsync()
                                End If
                            Else
                                orderHeader = lst(0)
                                OrderNum = orderHeader.order_num
                                BindOrderHeader()
                                pb.ShowLoadingBar()
                                bwLoadOrder.RunWorkerAsync()
                            End If
                        End If
                    End Sub)
    End Sub
    Dim selectedProdIndex As Integer?

    Public Sub ReloadGridItems()
        If Not bwLoadOrder.IsBusy Then
            pb.ShowLoadingBar("重載訂單項目中...")
            bwLoadOrder.RunWorkerAsync()
        End If
    End Sub

    Sub BindOrderHeader()
        txtOrderNum.DataBindings.Clear()
        txtOrderDate.DataBindings.Clear()
        txtCustID.DataBindings.Clear()
        txtCustName.DataBindings.Clear()
        txtSalePrice.DataBindings.Clear()
        txtPaid.DataBindings.Clear()
        txtBalance.DataBindings.Clear()

        txtOrderNum.DataBindings.Add("text", orderHeader, "order_num", True, DataSourceUpdateMode.OnPropertyChanged)
        txtOrderDate.DataBindings.Add("text", orderHeader, "create_date", True, DataSourceUpdateMode.OnPropertyChanged)
        txtCustID.DataBindings.Add("text", orderHeader, "cust_id", True, DataSourceUpdateMode.OnPropertyChanged)
        txtCustName.DataBindings.Add("text", orderHeader, "cust_name", True, DataSourceUpdateMode.OnPropertyChanged)
        txtSalePrice.DataBindings.Add("text", orderHeader, "payable_amount", True, DataSourceUpdateMode.OnPropertyChanged)
        txtPaid.DataBindings.Add("text", orderHeader, "payment", True, DataSourceUpdateMode.OnPropertyChanged)
        txtBalance.DataBindings.Add("text", orderHeader, "balance", True, DataSourceUpdateMode.OnPropertyChanged)
    End Sub

    Public Event OnGridHealItems_AfterRowActivate(sender As Object, ActiveRow As UltraGridRow)
    Private Sub grdItems_AfterRowActivate(sender As Object, e As EventArgs) Handles grdItems.AfterRowActivate
        RaiseEvent OnGridHealItems_AfterRowActivate(sender, grdItems.ActiveRow)
    End Sub

    Public Event OnGridHealItems_AfterSelectChange(sender As Object, SelectedRow As UltraGridRow)
    Private Sub grdItems_AfterSelectChange(sender As Object, e As AfterSelectChangeEventArgs) Handles grdItems.AfterSelectChange
        RaiseEvent OnGridHealItems_AfterSelectChange(sender, grdItems.ActiveRow)
    End Sub

    Public Event OnGridProdItems_fterRowActivate(sender As Object, ActiveRow As UltraGridRow)
    Private Sub grdProdList_AfterRowActivate(sender As Object, e As EventArgs) Handles grdProdList.AfterRowActivate
        RaiseEvent OnGridProdItems_fterRowActivate(sender, grdProdList.ActiveRow)
    End Sub

    Public Event OnGridProdItems_AfterSelectChange(sender As Object, ActiveRow As UltraGridRow)
    Private Sub grdProdList_AfterSelectChange(sender As Object, e As AfterSelectChangeEventArgs) Handles grdProdList.AfterSelectChange
        If grdProdList.Selected.Rows.Count > 0 Then
            selectedProdIndex = grdProdList.Selected.Rows(0).Index
            RaiseEvent OnGridProdItems_AfterSelectChange(sender, grdProdList.Selected.Rows(0))
        Else
            selectedProdIndex = -1
            RaiseEvent OnGridProdItems_AfterSelectChange(sender, Nothing)
        End If

    End Sub

    Public Function GetSelectedProdItem() As ord020_item
        If grdProdList.Selected.Rows.Count > 0 Then
            Return grdProdList.Selected.Rows(0).Tag
        Else
            Return Nothing
        End If
    End Function
    Private Sub ucOrderInfo_Load(sender As Object, e As EventArgs) Handles Me.Load
        Select Case DisplayType
            Case enuDisplayType.ClaimDisplay
                grdProdList.Rows.Band.Columns("qty_acceptable").Hidden = False
                grdProdList.Rows.Band.Columns("qty_claimed").Hidden = False
                grdProdList.Rows.Band.Columns("qty_balance").Hidden = False
                grdProdList.Rows.Band.Columns("qty_stock").Hidden = False
            Case enuDisplayType.StandardDisplay
                grdProdList.Rows.Band.Columns("qty_acceptable").Hidden = True
                grdProdList.Rows.Band.Columns("qty_claimed").Hidden = True
                grdProdList.Rows.Band.Columns("qty_balance").Hidden = True
                grdProdList.Rows.Band.Columns("qty_stock").Hidden = True
            Case Else
        End Select
    End Sub
    Public Sub ChangeDisplayType(ColumnDisplayType As enuDisplayType)
        DisplayType = ColumnDisplayType
        Select Case DisplayType
            Case enuDisplayType.ClaimDisplay
                grdProdList.Rows.Band.Columns("qty_acceptable").Hidden = False
                grdProdList.Rows.Band.Columns("qty_claimed").Hidden = False
                grdProdList.Rows.Band.Columns("qty_balance").Hidden = False
                grdProdList.Rows.Band.Columns("qty_stock").Hidden = False
            Case enuDisplayType.StandardDisplay
                grdProdList.Rows.Band.Columns("qty_acceptable").Hidden = True
                grdProdList.Rows.Band.Columns("qty_claimed").Hidden = True
                grdProdList.Rows.Band.Columns("qty_balance").Hidden = True
                grdProdList.Rows.Band.Columns("qty_stock").Hidden = True
            Case Else
        End Select
    End Sub

    Private Sub grdItems_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdItems.AfterCellUpdate
        Select Case e.Cell.Column.Key.ToLower()
            Case "operationadjusta"
                Dim dc As ord010_item = e.Cell.Row.Tag
                If dc IsNot Nothing Then
                    dc.OperationAdjustA = e.Cell.Value
                End If
        End Select
    End Sub

    Private Sub grdItems_ClickCell(sender As Object, e As ClickCellEventArgs) Handles grdItems.ClickCell
        Select Case e.Cell.Column.Key
            Case "OperationAdjustA"
                'grdItems.PerformAction(UltraGridAction.ExitEditMode)

        End Select

    End Sub

    Private Sub grdItems_CellChange(sender As Object, e As CellEventArgs) Handles grdItems.CellChange
        Dim dc As ord010_item = e.Cell.Row.Tag
        Dim OperationAdjustA As Boolean? = Nothing
        If Not String.IsNullOrEmpty(e.Cell.Text) Then
            OperationAdjustA = Convert.ToBoolean(e.Cell.Text)
        End If
        dc.OperationAdjustA = OperationAdjustA
        Dim rs = CommFactory.UpdateOperationAdjustA(e.Cell.Row.Tag)
        If rs.IsSuccess Then
            If OperationAdjustA.HasValue Then
                If OperationAdjustA.Value Then
                    Factory.ShowBalloonTip(LangTo("手術調整新增成功"))
                Else
                    Factory.ShowBalloonTip(LangTo("手術調整移除成功"))
                End If
            End If
        Else
            Factory.ShowBalloonTip(rs.message)
        End If
    End Sub
End Class
