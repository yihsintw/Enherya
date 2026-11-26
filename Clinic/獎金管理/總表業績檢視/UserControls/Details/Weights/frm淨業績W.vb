Public Class frm淨業績W
    Private _emp_id As String
    Public Property emp_id() As String
        Get
            Return _emp_id
        End Get
        Set(ByVal value As String)
            _emp_id = value
        End Set
    End Property
    Private _emp_name As String
    Public Property emp_name() As String
        Get
            Return _emp_name
        End Get
        Set(ByVal value As String)
            _emp_name = value
        End Set
    End Property
    Private _comm_year As Integer
    Public Property comm_year() As Integer
        Get
            Return _comm_year
        End Get
        Set(ByVal value As Integer)
            _comm_year = value
        End Set
    End Property
    Private _comm_month As Integer
    Public Property comm_month() As Integer
        Get
            Return _comm_month
        End Get
        Set(ByVal value As Integer)
            _comm_month = value
        End Set
    End Property

    Public Property SaleList() As List(Of sp_getComm_SummSaleWResult)

    Private _TransferOrders As List(Of comm_transfer_order)
    Public Property TransferOrders() As List(Of comm_transfer_order)
        Get
            Return _TransferOrders
        End Get
        Set(ByVal value As List(Of comm_transfer_order))
            _TransferOrders = value
        End Set
    End Property

    Public Property SummaryTransfer() As List(Of sp_getComm_SummSaleWResult)

    Private _OperationAdjustAmount As List(Of comm_operation_adjust_amount)
    Public Property OperationAdjustAmount() As List(Of comm_operation_adjust_amount)
        Get
            Return _OperationAdjustAmount
        End Get
        Set(ByVal value As List(Of comm_operation_adjust_amount))
            _OperationAdjustAmount = value
        End Set
    End Property

    Public Property AnesthesiaCostList As New List(Of sp_GetCommAnesthesiaCostResult)

    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "關閉"
                Me.Close()
            Case "列印"
                Dim frmPrint As frm總表列印 = Nothing
                frmPrint = New frm總表列印(frm總表列印.enuReportType.個人淨業績_權重)
                frmPrint.comm_year = comm_year
                frmPrint.comm_month = comm_month
                frmPrint.emp_name = emp_name
                frmPrint.ShowDialog(Me)

        End Select
    End Sub

    Private Sub frm淨業績_PreviewKeyDown(sender As Object, e As PreviewKeyDownEventArgs) Handles MyBase.PreviewKeyDown

    End Sub

    Private Sub frm淨業績_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub

    Sub LoadData()
        Me.Text = String.Format("{0} - 淨業績", emp_name)
        lblEmpName.Text = emp_name

        Dim dt As New List(Of sp_getComm_SummSaleWResult)
        BeautyBase.ReportFactory.業績獎金總表.dt個人淨業績_權重 = dt



        Dim order_nums = (From p In SaleList Select p.order_num, p.perform_type, p.ratio_weights).Distinct()
        dsOrders.Rows.Clear()
        dsOrders.Rows.SetCount(order_nums.Count)
        Dim net_perf As Integer = 0
        For i As Integer = 0 To order_nums.Count - 1
            Dim order_num = order_nums(i).order_num
            Dim performType As String = order_nums(i).perform_type
            Dim performTypeS As String = IIf(performType = "E", "執行", "銷售")
            Dim ratioWeights As String = order_nums(i).ratio_weights

            Dim dtr As New sp_getComm_SummSaleWResult

            dt.Add(dtr)

            Dim gr = grdConsultant.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject

            Dim ord = SaleList.Where(Function(p) p.order_num = order_num).FirstOrDefault
            Dim cust_name As String = ord.cust_name
            Dim ord_sale = ord.ord_sale
            Dim is_reviewed = ord.is_reviewed
            Dim booked = ord.booked
            Dim perc_ord = ord.perc_ord
            Dim payment = (From p In SaleList Where p.order_num = order_num AndAlso p.perform_type = performType AndAlso p.ratio_weights = ratioWeights Select p.payment_date, payment1 = p.payment).Distinct().ToList().Sum(Function(p) p.payment1)
            Dim shared_payment = SaleList.Where(Function(p) p.order_num = order_num AndAlso p.perform_type = performType AndAlso p.ratio_weights = ratioWeights).Sum(Function(p) p.shared_payment)
            Dim amt_aft_ord = SaleList.Where(Function(p) p.order_num = order_num AndAlso p.perform_type = performType AndAlso p.ratio_weights = ratioWeights).Sum(Function(p) p.amt_aft_ord)
            Dim amt_aft_item = SaleList.Where(Function(p) p.order_num = order_num AndAlso p.perform_type = performType AndAlso p.ratio_weights = ratioWeights).Sum(Function(p) p.amt_aft_item)
            Dim amt_aft_item_weights As Integer = amt_aft_item * ratioWeights
            Dim amt_aft_adj = SaleList.Where(Function(p) p.order_num = order_num AndAlso p.perform_type = performType AndAlso p.ratio_weights = ratioWeights).Sum(Function(p) p.amt_aft_adj)
            Dim amt_aft_adj_weights As Integer = amt_aft_adj * ratioWeights
            ' SaleList.Where(Function(p) p.order_num = order_num AndAlso p.perform_type = performType AndAlso p.ratio_weights = ratioWeights).Sum(Function(p) p.amt_aft_adj)

            Dim op_adj = OperationAdjustAmount.Where(Function(p) p.order_num = order_num).Sum(Function(p) p.op_adj_amount * ratioWeights)
            Dim op_adj_weights As Integer = op_adj * ratioWeights ' OperationAdjustAmount.Where(Function(p) p.order_num = order_num).Sum(Function(p) p.op_adj_amount * ratioWeights)

            Dim transfer_amount = SummaryTransfer.Where(Function(p) p.order_num = order_num AndAlso p.emp_id = emp_id AndAlso p.perform_type = performType).Sum(Function(p) p.referral_amount_update)
            Dim amt_aft_tsf_weights As Integer = transfer_amount * ratioWeights

            'Dim anesthesia_cost = AnesthesiaCostList.Where(Function(p) p.order_num = order_num).Sum(Function(p) p.cost_aft_item)

            Dim balance As Integer = amt_aft_item_weights + amt_aft_adj_weights - amt_aft_tsf_weights + op_adj_weights ' - anesthesia_cost

            dr.SetCellValue("perform_type", performTypeS)
            dtr.perform_type = performTypeS
            dr.SetCellValue("ratio_weights", ratioWeights)
            dtr.ratio_weights = ratioWeights
            dr.SetCellValue("referral_name", ord.referral_name)
            dtr.referral_name = ord.referral_name
            dr.SetCellValue("order_num", order_num)
            dtr.order_num = order_num
            dr.SetCellValue("cust_name", cust_name)
            dtr.cust_name = cust_name
            dr.SetCellValue("ord_sale", ord_sale)
            dtr.ord_sale = ord_sale
            dr.SetCellValue("reviewed", is_reviewed)
            dtr.is_reviewed = is_reviewed
            dr.SetCellValue("booked", booked)
            dtr.booked = booked
            dr.SetCellValue("perc_ord", perc_ord)
            dtr.perc_ord = perc_ord




            dr.SetCellValue("payment", payment)
            dtr.payment = payment
            dr.SetCellValue("amt_aft_ord", amt_aft_ord)
            dtr.amt_aft_ord = amt_aft_ord
            dr.SetCellValue("amt_aft_item", amt_aft_item)
            dtr.amt_aft_item = amt_aft_item
            dr.SetCellValue("amt_aft_item_weights", amt_aft_item_weights)

            dr.SetCellValue("amt_aft_adj", amt_aft_adj_weights)
            dtr.amt_aft_adj = amt_aft_adj
            dr.SetCellValue("op_adj", op_adj)
            dtr.op_adj = op_adj
            dr.SetCellValue("amt_aft_tsf", transfer_amount)
            dtr.amt_aft_tsf = transfer_amount
            dr.SetCellValue("amt_aft_tsf_weights", amt_aft_tsf_weights)

            'dr.SetCellValue("anesthesia_cost", anesthesia_cost)
            'dtr.AdjustAnesthesiaCost = anesthesia_cost

            dr.SetCellValue("balance", balance)
            dtr.balance = balance
            dr.SetCellValue("shared_payment", shared_payment)
            dtr.shared_payment = shared_payment

            net_perf += balance
            gr.Update()
        Next

        Dim anesDet = AnesthesiaCostList.Where(Function(p) p.emp_id = emp_id).ToList()
        Dim totalAnesthesiaCost = anesDet.Sum(Function(p) p.cost_aft_item)

        dsOrders.Rows.Add()
        Dim dr1 As UltraDataRow = dsOrders.Rows.Add
        dr1.SetCellValue("order_num", "麻醉成本減項")
        dr1.SetCellValue("balance", -totalAnesthesiaCost)

        Dim dtr1 As New sp_getComm_SummSaleWResult
        dt.Add(dtr1)
        dtr1.order_num = "麻醉成本減項"
        dtr1.balance = -totalAnesthesiaCost

        Dim totalIndNet = net_perf - totalAnesthesiaCost
        lblNetPerf.Text = String.Format("{0:#,##0} = {1:#,##0} (淨業績) - {2:#,##0} (麻醉減項)", totalIndNet, net_perf, totalAnesthesiaCost)
    End Sub

    Private Sub frm淨業績_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyCode
            Case Keys.Escape
                Me.Close()
        End Select
    End Sub

End Class