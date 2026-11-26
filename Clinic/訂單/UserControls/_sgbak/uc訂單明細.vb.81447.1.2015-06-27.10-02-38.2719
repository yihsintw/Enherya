Imports Infragistics.Win.UltraWinGrid
Imports Infragistics.Win.UltraWinDataSource
Imports BeautyBase
Imports BeautyDAL
Imports BeautyBase.Factory

''' <summary>
''' 包括療程明細/保養品明細
''' </summary>
''' <remarks></remarks>
Public Class uc訂單明細
    Enum enuDisplayType
        StandardDisplay
        ClaimDisplay
    End Enum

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

    End Sub

    Public Sub New(order_num As String)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        OrderNum = order_num
    End Sub

    Private _ShowLoadingBar As Boolean = True
    Public Property IsShowLoadingBar() As Boolean
        Get
            Return _ShowLoadingBar
        End Get
        Set(ByVal value As Boolean)
            _ShowLoadingBar = value
        End Set
    End Property

    Dim WithEvents pb As New frmLoadingData
    Sub LoadOrderInfo(order_num As String, Optional ShowLoadingBar As Boolean = True)
        Me.IsShowLoadingBar = ShowLoadingBar

        OrderNum = order_num
        If IsShowLoadingBar Then
            pb.ShowLoadingBar("訂單查詢中 ..")
        End If
        bwLoadOrderHeader.RunWorkerAsync()
        'bwLoadOrder.RunWorkerAsync()
    End Sub

    Private Sub bwLoadOrder_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadOrder.DoWork
        orderHeader = OrderFactory.GetOrderByOrderNum(OrderNum)
        orderItems = OrderFactory.GetOrderItemsByOrderPkey(orderHeader.pkey)
        orderPayments = OrderFactory.GetOrderPaymentsByOrderNum(OrderNum)
        prodItems = OrderFactory.GetProdOrderItems(OrderNum)
    End Sub

    Private Sub bwLoadOrder_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadOrder.RunWorkerCompleted
        BeginInvoke(Sub()
                        LoadDataBackToMain()
                    End Sub)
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
        Dim lst = orderItems.Where(Function(p) Not p.parent_ckey.HasValue AndAlso p.RecordState <> BaseBeauty.enuRecordState.Deleted).ToList()
        dsHealItems.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim idxI As Integer = i
            Dim gr As UltraGridRow = grdItems.Rows(i) '.Band.AddNew
            gr.Tag = lst(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = lst(i)

            With lst(i)
                gr.Cells("pkey").Value = .pkey
                gr.Cells("ord_pkey").Value = .ord_pkey
                gr.Cells("heal_detail_no").Value = .heal_detail_no
                gr.Cells("master_name").Value = .master_name
                gr.Cells("item_name").Value = .item_name
                gr.Cells("detail_name").Value = .detail_full_name ' .detail_name
                gr.Cells("sale_method").Value = .sale_method
                gr.Cells("sale_count").Value = .sale_count
                gr.Cells("sale_price").Value = .sale_price
                gr.Cells("method_code").Value = .method_code
                gr.Cells("discount").Value = .discount
                If .qty.HasValue Then
                    gr.Cells("qty").Value = .qty
                End If
                gr.Cells("sale_type").Value = .sale_type_name
                If .base_price.HasValue Then
                    gr.Cells("base_price").Value = .base_price
                End If
                If .shared_payment.HasValue Then
                    gr.Cells("shared_payment").Value = .shared_payment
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
                    drr.Cells("sale_price").Value = citemList(j).sale_price
                    drr.Cells("discount").Value = citemList(j).discount
                    If Not citemList(j).shared_payment.HasValue Then
                        citemList(j).shared_payment = 0
                    End If
                    drr.Cells("shared_payment").Value = citemList(j).shared_payment
                    If Not citemList(j).defined_price.HasValue Then
                        citemList(j).defined_price = 0
                    End If
                    drr.Cells("defined_price").Value = citemList(j).defined_price

                    drr.Cells("create_name").Value = citemList(j).create_id
                    drr.Cells("create_date").Value = citemList(j).create_date.Value.ToString("yyyy/MM/dd")

                    drr.Update()
                Next
            End If
        Next
    End Sub

    Private Sub LoadBodyItems()
        Dim lst = prodItems.Where(Function(p) p.RecordState <> BaseBeauty.enuRecordState.Deleted)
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
                gr.Cells("sale_type").Value = .sale_type_name
                gr.Cells("sale_price").Value = .sale_price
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
                                    If IsShowLoadingBar Then
                                        pb.ShowLoadingBar()
                                    End If
                                    bwLoadOrder.RunWorkerAsync()
                                End If
                            Else
                                orderHeader = lst(0)
                                OrderNum = orderHeader.order_num
                                BindOrderHeader()
                                If IsShowLoadingBar Then
                                    pb.ShowLoadingBar()
                                End If
                                bwLoadOrder.RunWorkerAsync()
                            End If
                        End If
                    End Sub)
    End Sub

    Public Sub ReloadGridItems()
        bwLoadOrder.RunWorkerAsync()
    End Sub

    Sub BindOrderHeader()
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
        RaiseEvent OnGridProdItems_AfterSelectChange(sender, grdProdList.ActiveRow)
    End Sub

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

End Class
