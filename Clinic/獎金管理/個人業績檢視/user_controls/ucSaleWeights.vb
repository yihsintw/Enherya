Imports Infragistics.UltraChart.Core.Layers
''' <summary>
''' 績效權重
''' </summary>
Public Class ucSaleWeights
    Dim pb As frmLoadingData = My.Forms.frmLoadingData

    ''' <summary>
    ''' 績效業績
    ''' </summary>
    ''' <returns></returns>
    Public Property PerformanceBonus As Integer? = Nothing

    Public Property TrialCal As Boolean = False

    Public Property OriginalSaleList As List(Of sp_getComm_SaleBonus_v2Result)

    Public Property SaleBonusConfigs() As List(Of comm_sale_bonus_config)

    Public Property saleList() As List(Of BeautyDAL.sp_getComm_SaleBonus_v2Result)

    Public Property AnesthesiacostList As List(Of sp_GetCommAnesthesiaCostResult)

    Public Property OpAdjListt() As List(Of BeautyDAL.comm_operation_adjust_amount)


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


    ''' <summary>
    ''' 載入績效
    ''' </summary>
    Public Sub LoadData()
        If TrialCal Then
            lblSaleCaption.Text = "績效獎金 (此為個人績效試算, 尚未排除[未審核]及[未入帳]結果)"
        Else
            lblSaleCaption.Text = "績效獎金"
        End If

        Dim ordCustType As String = cboOrdCustType.Value

        Select Case ordCustType
            Case "N"
                saleList = OriginalSaleList.Where(Function(p) p.NewCustOrder.Value = True).ToList()
            Case "O"
                saleList = OriginalSaleList.Where(Function(p) p.NewCustOrder.Value = False).ToList()
            Case Else
                If OriginalSaleList Is Nothing Then
                    OriginalSaleList = saleList.ToList()
                Else
                    saleList = OriginalSaleList
                End If

        End Select

        Dim performType As String = cboPerformType.Value

        Select Case performType
            Case "S"
                saleList = OriginalSaleList.Where(Function(p) p.perform_type = "S").ToList()
            Case "E"
                saleList = OriginalSaleList.Where(Function(p) p.perform_type = "E").ToList()
            Case Else
                If OriginalSaleList Is Nothing Then
                    OriginalSaleList = saleList.ToList()
                Else
                    saleList = OriginalSaleList
                End If

        End Select

        Dim dt As New DataTable
        dt.Columns.Add(New DataColumn("payment_date", GetType(Date)))
        dt.Columns.Add(New DataColumn("cust_name", GetType(String)))
        dt.Columns.Add(New DataColumn("order_num", GetType(String)))
        dt.Columns.Add(New DataColumn("reviewed", GetType(Boolean)))
        dt.Columns.Add(New DataColumn("booked", GetType(Boolean)))
        dt.Columns.Add(New DataColumn("ord_sale", GetType(Integer)))
        dt.Columns.Add(New DataColumn("payment", GetType(Integer)))
        dt.Columns.Add(New DataColumn("payment_adj", GetType(Integer)))
        dt.Columns.Add(New DataColumn("perc_ord", GetType(Double)))
        dt.Columns.Add(New DataColumn("shared_payment", GetType(Integer)))
        dt.Columns.Add(New DataColumn("amt_aft_ord", GetType(Integer)))
        dt.Columns.Add(New DataColumn("amt_aft_item", GetType(Integer)))
        dt.Columns.Add(New DataColumn("referral_name", GetType(String)))
        dt.Columns.Add(New DataColumn("amt_aft_tsf", GetType(Integer)))
        dt.Columns.Add(New DataColumn("amt_aft_adj", GetType(Integer)))
        dt.Columns.Add(New DataColumn("op_adj", GetType(Integer)))
        dt.Columns.Add(New DataColumn("FromEditor", GetType(Boolean)))
        ReportFactory.業績獎金個表.dt績效_權重 = dt

        Dim poslst = BeautyBase.Emp.GetPositionsByEmpID(emp_id)
        'Dim intPosition_ID As Integer
        Dim positions() As String = {"諮詢師", "醫美師"}
        grdConsultant.Visible = True

        pnlManager.Visible = False
        Dim strPosition As String = ""
        Dim PositionList As List(Of sec_Position) = Factory.GetPositions
        Dim 醫美師ID As Integer = PositionList.Where(Function(p) p.position = "醫美師").FirstOrDefault.position_id
        Dim 諮詢師ID As Integer = PositionList.Where(Function(p) p.position = "諮詢師").FirstOrDefault.position_id

        Dim consultantBonus As Integer = 0
        Dim beautyBonus As Integer = 0
        'Dim lst = saleList.ToList
        Dim intTotalCount As Integer = saleList.Count

        Dim strBType As String = ""
        Dim lstSumm = (From l In saleList Select l.payment_date,
                                              l.order_num,
                                              l.cust_name,
                                              l.ord_sale,
                                              l.payment,
                                              l.perc_ord,
                                              l.referral_name,
                                              l.NewCustOrder,
                                              l.perform_type,
                                              l.ratio_weights
                                              ).ToList().Distinct()
        dsConsultant.Rows.Clear()
        dsConsultant.Rows.SetCount(lstSumm.Count)

        Dim idx As Integer
        For i As Integer = 0 To lstSumm.Count - 1
            idx = i
            Dim order_num = lstSumm(i).order_num
            Dim payment_amount = lstSumm(i).payment
            Dim payment_date = lstSumm(i).payment_date
            Dim newCustOrder = lstSumm(i).NewCustOrder.Value
            Dim ratio_weights = lstSumm(i).ratio_weights
            'Dim execute_date = lstSumm(i).execute_date
            'payment_amount = payment_amount * ratio_weights

            Dim gr = grdConsultant.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = lstSumm(i)
            dr.Tag = lstSumm(i)
            Dim dtr As DataRow = dt.Rows.Add

            With lstSumm(i)
                Dim referral_name As String = .referral_name & ""
                dr.SetCellValue("payment_date", .payment_date)
                'dr.SetCellValue("execute_date", .execute_date)
                dr.SetCellValue("cust_name", .cust_name)
                dr.SetCellValue("order_num", .order_num)
                dr.SetCellValue("NewCustOrder", .NewCustOrder.Value)
                'dr.SetCellValue("reviewed", .is_reviewed)
                Select Case .perform_type
                    Case "E"
                        dr.SetCellValue("perform_type", "執行")
                    Case "S"
                        dr.SetCellValue("perform_type", "銷售")
                End Select

                If payment_date.HasValue Then
                    dtr("payment_date") = .payment_date
                End If

                dtr("cust_name") = .cust_name
                dtr("order_num") = .order_num
                '審核
                If Not saleList.Where(Function(p) p.perform_type = .perform_type AndAlso p.order_num = .order_num AndAlso Not (p.is_reviewed.HasValue AndAlso p.is_reviewed = True)).Any Then
                    gr.Cells("reviewed").Value = True
                    dtr("reviewed") = True
                    gr.Cells("reviewed").Appearance.BackColor = Color.Transparent
                Else
                    gr.Cells("reviewed").Value = False
                    dtr("reviewed") = False
                    gr.Cells("reviewed").Appearance.BackColor = Color.FromArgb(255, 255, 192, 192)
                End If

                '入帳
                If Not saleList.Where(Function(p) p.perform_type = .perform_type AndAlso p.order_num = .order_num AndAlso p.booked = False).Any Then
                    gr.Cells("booked").Value = True
                    dtr("booked") = True
                    gr.Cells("booked").Appearance.BackColor = Color.Transparent
                Else
                    gr.Cells("booked").Value = False
                    dtr("booked") = False
                    gr.Cells("booked").Appearance.BackColor = Color.FromArgb(255, 255, 192, 192)
                End If
                '來自小編
                If saleList.Where(Function(p) p.perform_type = .perform_type AndAlso p.order_num = .order_num AndAlso p.FromEditor.HasValue AndAlso p.FromEditor.Value).Any Then
                    gr.Cells("FromEditor").Value = True
                    dtr("FromEditor") = True
                Else
                    gr.Cells("FromEditor").Value = False
                    dtr("FromEditor") = True
                End If

                'Dim orderSaleWeights As Double = .ord_sale * .ratio_weights
                dr.SetCellValue("ord_sale", .ord_sale) ' orderSaleWeights)
                'gr.Cells("ord_sale").ToolTipText = String.Format("原銷售金額:{0:#,##0}", .ord_sale)
                dr.SetCellValue("payment", payment_amount)
                Dim payment_adj As Integer = 0
                If .perc_ord.HasValue Then
                    payment_adj = payment_amount * .perc_ord
                    dr.SetCellValue("payment_adj", payment_adj)
                    gr.Cells("payment_adj").ToolTipText = String.Format("實收金額({0}) x 訂單分享({1})", .payment, .perc_ord.Value.ToString("#,##0.##%"))
                End If
                dr.SetCellValue("perc_ord", .perc_ord)

                dtr("ord_sale") = .ord_sale ' orderSaleWeights
                dtr("payment") = payment_amount
                dtr("perc_ord") = .perc_ord
                dtr("payment_adj") = payment_adj

                '計算權重收款分配
                Dim shared_payment As Integer = 0

                If .payment_date.HasValue Then
                    shared_payment = saleList.Where(Function(p) p.perform_type = .perform_type AndAlso p.order_num = .order_num AndAlso p.payment_date.HasValue AndAlso p.payment_date = payment_date AndAlso p.shared_payment.HasValue).Select(Function(p) p.shared_payment).ToList.Sum
                Else
                    shared_payment = saleList.Where(Function(p) p.perform_type = .perform_type AndAlso p.order_num = .order_num AndAlso Not p.payment_date.HasValue AndAlso p.shared_payment.HasValue).Select(Function(p) p.shared_payment).ToList.Sum
                End If


                dr.SetCellValue("shared_payment", shared_payment)
                dtr("shared_payment") = shared_payment

                dr.SetCellValue("ratio_weights", .ratio_weights)


                Dim amt_aft_ord = saleList.Where(Function(p) p.perform_type = .perform_type AndAlso p.order_num = .order_num AndAlso p.amt_aft_ord.HasValue).Select(Function(p) p.amt_aft_ord).ToList.Sum
                dr.SetCellValue("amt_aft_ord", amt_aft_ord)
                dtr("amt_aft_ord") = amt_aft_ord

                Dim amt_aft_item = saleList.Where(Function(p) p.perform_type = .perform_type AndAlso p.order_num = .order_num AndAlso p.amt_aft_item.HasValue).Select(Function(p) p.amt_aft_item).ToList.Sum
                dr.SetCellValue("amt_aft_item", amt_aft_item)
                dr.SetCellValue("referral_name", referral_name)
                dtr("amt_aft_item") = amt_aft_item
                '權重調整業績
                Dim amt_aft_item_weights = amt_aft_item * ratio_weights ' saleList.Where(Function(p) p.perform_type = .perform_type AndAlso p.order_num = .order_num AndAlso p.amt_aft_adj.HasValue).Select(Function(p) p.amt_aft_adj).ToList.Sum
                dr.SetCellValue("amt_aft_item_weights", amt_aft_item_weights)


                dtr("referral_name") = referral_name


                Dim amt_aft_tsf = saleList.Where(Function(p) p.perform_type = .perform_type AndAlso p.order_num = .order_num AndAlso p.amt_aft_tsf.HasValue).Select(Function(p) p.amt_aft_tsf).ToList.Sum
                dr.SetCellValue("amt_aft_tsf", amt_aft_tsf)
                dtr("amt_aft_tsf") = amt_aft_tsf

                Dim amt_aft_tsf_weights As Integer = amt_aft_tsf * ratio_weights
                dr.SetCellValue("amt_aft_tsf_weights", amt_aft_tsf_weights)

                Dim amt_aft_adj = saleList.Where(Function(p) p.perform_type = .perform_type AndAlso p.order_num = .order_num AndAlso p.amt_aft_adj.HasValue).Select(Function(p) p.amt_aft_adj).ToList.Sum
                dr.SetCellValue("amt_aft_adj", amt_aft_adj)
                dtr("amt_aft_adj") = amt_aft_adj


                If payment_date.HasValue Then
                    Dim op_adj = OpAdjListt.Where(Function(p) p.order_num = order_num AndAlso p.payment_date = payment_date AndAlso p.payment_amount = payment_amount).FirstOrDefault
                    If op_adj IsNot Nothing Then
                        dr.SetCellValue("op_adj", op_adj.op_adj_amount)
                        dtr("op_adj") = op_adj.op_adj_amount
                    Else
                        dr.SetCellValue("op_adj", 0)
                        dtr("op_adj") = 0
                    End If
                Else
                    dr.SetCellValue("op_adj", 0)
                    dtr("op_adj") = 0
                End If

                Dim adjustAnesthesiaCost As Integer = 0
                If .payment_date.HasValue Then
                    adjustAnesthesiaCost = saleList.Where(Function(p) p.perform_type = .perform_type AndAlso p.order_num = .order_num AndAlso p.payment_date = .payment_date AndAlso p.payment = .payment).ToList().Sum(Function(p) p.AdjustAnesthesiaCost).Value
                End If
                dr.SetCellValue("AdjustAnesthesiaCost", adjustAnesthesiaCost)
                Dim itemList = saleList.Where(Function(p) p.perform_type = .perform_type AndAlso p.order_num = .order_num AndAlso p.perform_type = .perform_type).ToList
                dr.GetChildRows("detail").SetCount(itemList.Count)
                For j As Integer = 0 To itemList.Count - 1
                    Dim grr = gr.ChildBands("detail").Rows(j)
                    Dim drr As UltraDataRow = grr.ListObject
                    grr.Tag = itemList(j)
                    drr.Tag = itemList(j)
                    drr.SetCellValue("prod_no", itemList(j).heal_detail_no)
                    drr.SetCellValue("prod_name", itemList(j).full_name)

                    Dim item_shared_payment = itemList(j).shared_payment
                    drr.SetCellValue("shared_payment", item_shared_payment)

                    drr.SetCellValue("shared_payment_weights", itemList(j).shared_payment_weights)
                    drr.SetCellValue("ratio_weights", itemList(j).ratio_weights)



                    drr.SetCellValue("perc_ord", itemList(j).perc_ord)
                    drr.SetCellValue("amt_aft_ord", itemList(j).amt_aft_ord)
                    drr.SetCellValue("perc_item", itemList(j).perc_item)
                    drr.SetCellValue("amt_aft_item", itemList(j).amt_aft_item)

                    amt_aft_item_weights = itemList(j).amt_aft_item * ratio_weights
                    drr.SetCellValue("amt_aft_item_weights", amt_aft_item_weights)

                    If Not itemList(j).has_tsf.HasValue Then
                        itemList(j).has_tsf = False
                    End If
                    drr.SetCellValue("has_tsf", itemList(j).has_tsf)
                    If Not itemList(j).perc_tsf.HasValue Then
                        itemList(j).perc_tsf = 0
                    End If
                    drr.SetCellValue("perc_tsf", itemList(j).perc_tsf)
                    If Not itemList(j).amt_aft_tsf.HasValue Then

                        itemList(j).amt_aft_tsf = 0
                    End If
                    drr.SetCellValue("amt_aft_tsf", itemList(j).amt_aft_tsf)

                    If Not itemList(j).perc_adj.HasValue Then
                        itemList(j).perc_adj = 0
                    End If
                    drr.SetCellValue("perc_adj", itemList(j).perc_adj)
                    If Not itemList(j).amt_aft_adj.HasValue Then
                        itemList(j).amt_aft_adj = 0
                    End If
                    drr.SetCellValue("amt_aft_adj", itemList(j).amt_aft_adj)

                    If Not itemList(j).perc_op_adj.HasValue Then
                        itemList(j).perc_op_adj = 0
                    End If
                    If Not itemList(j).op_adj.HasValue Then
                        itemList(j).op_adj = 0
                    End If
                    drr.SetCellValue("perc_op_adj", itemList(j).perc_op_adj)
                    drr.SetCellValue("op_adj", itemList(j).op_adj)

                    'If itemList(j).execute_date.HasValue Then
                    '    drr.SetCellValue("execute_date", itemList(j).execute_date)
                    'End If
                    grr.Update()
                Next

            End With
            gr.Update()


        Next
        grdConsultant.DisplayLayout.SortedBands(0).Columns(0).SortIndicator = SortIndicator.Ascending
        grdConsultant.Visible = True
        'ReportFactory.業績獎金個表.dt績效.AsDataView.Sort = "payment_date"



        'Hide經理 Panel on 1/5/2004
        pnlManager.Visible = False
        'beautyBonus = grdBeauty.Rows.Select(Function(p) Convert.ToInt32(p.Cells("bonus").Value)).ToList().Sum()
        Dim 權重認列業績 As Integer = grdConsultant.Rows.Select(Function(p) Convert.ToInt32(p.Cells("amt_aft_item_weights").Value)).ToList().Sum()

        Dim 權重調整認列業績 = grdConsultant.Rows.Select(Function(p) Convert.ToInt32(p.Cells("amt_aft_adj").Value)).ToList().Sum()
        Dim 手術週整 = grdConsultant.Rows.Select(Function(p) Convert.ToInt32(p.Cells("op_adj").Value)).ToList().Sum()
        Dim 轉介金額 = grdConsultant.Rows.Select(Function(p) Convert.ToInt32(p.Cells("amt_aft_tsf").Value)).ToList().Sum()
        Dim 權重轉介金額 = grdConsultant.Rows.Select(Function(p) Convert.ToInt32(p.Cells("amt_aft_tsf_weights").Value)).ToList().Sum()

        Dim anesList As New List(Of sp_GetCommAnesthesiaCostResult)
        Select Case ordCustType
            Case "N"
                anesList = AnesthesiacostList.Where(Function(p) p.emp_id = emp_id AndAlso p.is_new_cust_order.Value = True).ToList()
            Case "O"
                anesList = AnesthesiacostList.Where(Function(p) p.emp_id = emp_id AndAlso p.is_new_cust_order.Value = False).ToList()
            Case Else
                anesList = AnesthesiacostList.Where(Function(p) p.emp_id = emp_id).ToList()
        End Select

        Dim 麻醉減項 = anesList.Sum(Function(p) p.cost_aft_item).Value

        Dim finalBonus As Integer = 權重認列業績 + 權重調整認列業績 + 手術週整 - 權重轉介金額 - 麻醉減項
        lblIndNet.Text = String.Format("{0:#,##0} = {1:#,##0}(權重認列業績) + {2:#,##0}(調整認列業績) + {3:#,##0}(手術調整) - {4:#,##0}(轉重轉介金額) - {5:#,##0}(麻醉減項)",
                                       finalBonus,
                                        權重認列業績,
                                        權重調整認列業績,
                                        手術週整,
                                        權重轉介金額,
                                        麻醉減項)

        RaiseEvent GetBonus_OnLoaded(finalBonus)
        PerformanceBonus = finalBonus

        Dim lstAnesthesiaOrd = anesList.OrderBy(Function(f) f.order_num).Select(Function(p) p.order_num).Distinct()

        dsAnesthesia.Rows.Clear()
        dsAnesthesia.Rows.SetCount(lstAnesthesiaOrd.Count)
        For i As Integer = 0 To lstAnesthesiaOrd.Count - 1
            Dim orderNum = lstAnesthesiaOrd(i)
            Dim custName As String = "", custID As String = ""
            Dim anesDet = anesList.Where(Function(p) p.order_num = orderNum)
            If anesDet.Count > 0 Then
                custName = anesDet(0).cust_name
                custID = anesDet(0).cust_id
            End If
            Dim gr = grdAnesthesia.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject()
            dr.SetCellValue("order_num", orderNum)
            dr.SetCellValue("cust_name", custName)


            Dim totalAnesthesia = anesDet.Sum(Function(p) p.item_anesthesia_cost)
            Dim totalAdjAnesthesia = anesDet.Sum(Function(p) p.cost_aft_item)

            dr.SetCellValue("anesthesia_cost", totalAnesthesia)
            dr.SetCellValue("adj_anesthesia_cost", totalAdjAnesthesia)


            dr.GetChildRows("OrdAnes").Clear()
            dr.GetChildRows("OrdAnes").SetCount(anesDet.Count)

            For j As Integer = 0 To anesDet.Count - 1
                Dim grr = gr.ChildBands("OrdAnes").Rows(j)
                Dim drr As UltraDataRow = grr.ListObject
                Dim dc = anesDet(j)
                grr.Tag = dc
                drr.Tag = dc
                drr.SetCellValue("heal_detail_no", dc.heal_detail_no)
                drr.SetCellValue("full_name", dc.full_name)
                drr.SetCellValue("anesthesia_cost", dc.item_anesthesia_cost)
                drr.SetCellValue("perc_ord", dc.perc_order)
                drr.SetCellValue("perc_item", dc.perc_item)
                drr.SetCellValue("adj_anesthesia_cost", dc.cost_aft_item)
                grr.Update()
            Next
            gr.Update()
        Next

        grdAnesthesia.Update()
    End Sub

    Function 計算分配實收後的獎金(btype As String, position_id As Integer, amt As Integer) As Integer
        Dim qry = SaleBonusConfigs.Where(Function(p) p.btype = btype AndAlso p.position_id = position_id).OrderBy(Function(p) p.floor_amount).ToList
        Dim total_bonus As Integer = 0
        For Each item In qry
            If amt > item.ceil_amount AndAlso item.ceil_amount <> 0 Then
                total_bonus += Math.Round(Convert.ToDouble((item.ceil_amount - item.floor_amount) * item.perc / 100), 0)
                Continue For
            ElseIf amt < item.floor_amount Then
                Exit For
            Else
                total_bonus += Math.Round(Convert.ToDouble((amt - item.floor_amount) * item.perc / 100), 0)
            End If
        Next

        Return total_bonus
    End Function

    Private Sub ucCash_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'LoadData()
        InitLoad()
    End Sub

    Sub InitLoad()
        If Not Emp.Permission("OpAdjust", Emp.enuPermissionType.enable_access, False) Then
            grdConsultant.DisplayLayout.Bands(0).Columns("op_adj").CellAppearance.BackColor = Color.Transparent
            grdConsultant.DisplayLayout.Bands(0).Columns("op_adj").CellActivation = Activation.NoEdit
            grdConsultant.DisplayLayout.Bands(0).Columns("op_adj").TabStop = False
        End If
        cboOrdCustType.SelectedIndex = 0
        cboPerformType.SelectedIndex = 0

        OriginalSaleList = saleList.ToList()
    End Sub



    Delegate Sub deleLoaded(ByVal bonus As Integer)
    Event GetBonus_OnLoaded As deleLoaded

    Private Sub UltraLabel4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UltraLabel4.Click

    End Sub

    Private Sub UltraTextEditor1_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtBeautyBonus.ValueChanged

    End Sub

    Private Sub grdManager_InitializeLayout(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.InitializeLayoutEventArgs)

    End Sub

    Private Sub grdConsultant_AfterSortChange(sender As Object, e As BandEventArgs) Handles grdConsultant.AfterSortChange
        For Each col In e.Band.SortedColumns
            Dim dv = ReportFactory.業績獎金個表.dt績效.AsDataView
            Select Case e.Band.SortedColumns(0).SortIndicator
                Case SortIndicator.Descending
                    dv.Sort = col.ToString() & " DESC"
                Case Else
                    dv.Sort = col.ToString()
            End Select
            ReportFactory.業績獎金個表.dt績效 = dv.ToTable()
        Next
    End Sub

    Private Sub grdConsultant_BeforeRowExpanded(sender As Object, e As CancelableRowEventArgs) Handles grdConsultant.BeforeRowExpanded
        Select Case e.Row.Band.Key
            Case "transferList"
                Dim dc = e.Row.Tag
                Dim order_num As String = dc.order_num ' e.Row.Cells("order_num").Value
                Dim payment_date As Date? = dc.payment_date ' e.Row.Cells("payment_date").Value
                'Dim execute_date As Date? = dc.execute_date
                Dim yr As Integer?
                Dim mon As Integer?
                If payment_date.HasValue Then
                    yr = payment_date.Value.Year
                    mon = payment_date.Value.Month
                End If

                If Not bwLoadItem.IsBusy Then
                    If yr.HasValue AndAlso mon.HasValue Then
                        pb.ShowLoadingBar()
                        bwLoadItem.RunWorkerAsync(New Object() {order_num, yr, mon, e.Row})
                    Else
                        e.Cancel = True
                    End If

                End If
        End Select



    End Sub

    Private Sub bwLoadItem_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadItem.DoWork
        Dim arr() As Object = e.Argument
        Dim order_num = arr(0)
        Dim yr As Integer = arr(1)
        Dim mon As Integer = arr(2)
        Dim gr As UltraGridRow = arr(3)
        Dim lst = OrderFactory.GetPaymentByMonth(order_num, yr, mon)
        e.Result = New Object() {lst, gr}
    End Sub

    Private Sub bwLoadItem_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadItem.RunWorkerCompleted
        If InvokeRequired Then
            BeginInvoke(Sub()
                            LoadItemBackToMain(e.Result(0), e.Result(1))
                        End Sub)
        Else
            LoadItemBackToMain(e.Result(0), e.Result(1))
        End If
    End Sub

    Sub LoadItemBackToMain(lst As List(Of ord010_payment), gr As UltraGridRow)
        pb.Hide()
        Dim dr As UltraDataRow = gr.ListObject
        dr.GetChildRows("payments").Clear()
        dr.GetChildRows("payments").SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim grr = gr.ChildBands("payments").Rows(i)
            Dim drr As UltraDataRow = grr.ListObject
            grr.Tag = lst(i)
            drr.Tag = lst(i)
            With lst(i)
                drr.SetCellValue("payment_type", .payment_descr)
                drr.SetCellValue("create_date", .create_date.Value.ToString("yyyy年MM月dd日"))
                drr.SetCellValue("payment", .amount)
                drr.SetCellValue("create_name", .create_name)
                If .accounting_date.HasValue Then
                    drr.SetCellValue("booked_date", .accounting_date.Value.ToString("yyyy年MM月dd日"))
                End If
                drr.SetCellValue("is_shared_payment", .pkey_SharedPayment.HasValue)
                drr.SetCellValue("is_reviewed", .is_reviewed)
            End With
            grr.Update()
        Next
    End Sub

    Private Sub grdConsultant_DoubleClickRow(sender As Object, e As DoubleClickRowEventArgs) Handles grdConsultant.DoubleClickRow
        Select Case e.Row.Band.Key
            Case "transferList"
                e.Row.Expanded = Not e.Row.Expanded
        End Select

    End Sub

    Private Sub grdConsultant_BeforeCellUpdate(sender As Object, e As BeforeCellUpdateEventArgs) Handles grdConsultant.BeforeCellUpdate

    End Sub

    Private Sub grdConsultant_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdConsultant.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "op_adj"
                Dim val = e.Cell.Value
                Dim op_adj_amount As Integer
                If Not String.IsNullOrEmpty(val) _
                    AndAlso Integer.TryParse(val, op_adj_amount) Then

                    Dim dt As DataTable = ReportFactory.業績獎金個表.dt績效

                    Dim payment_date = e.Cell.Row.Cells("payment_date").Value
                    Dim payment_amount = e.Cell.Row.Cells("payment").Value
                    Dim order_num = e.Cell.Row.Cells("order_num").Value

                    For Each item In dt.Rows
                        If item("payment") = payment_amount _
                            AndAlso item("payment_date") = payment_date _
                            AndAlso item("order_num") = order_num Then

                            item("op_adj") = op_adj_amount
                            Exit For
                        End If
                    Next
                    Dim qry = OpAdjListt.Where(Function(p) p.order_num = order_num _
                                                   AndAlso p.payment_amount = payment_amount _
                                                   AndAlso p.payment_date = payment_date).FirstOrDefault

                    If qry IsNot Nothing Then
                        qry.op_adj_amount = op_adj_amount
                        If op_adj_amount = 0 Then
                            OpAdjListt.Remove(qry)
                        End If
                    Else
                        If op_adj_amount <> 0 Then
                            Dim newObj As New comm_operation_adjust_amount
                            newObj.pkey = Guid.NewGuid
                            newObj.emp_id = emp_id
                            newObj.emp_name = emp_name
                            newObj.yr = comm_year
                            newObj.mon = comm_month
                            newObj.order_num = order_num
                            newObj.payment_amount = payment_amount
                            newObj.payment_date = payment_date
                            newObj.op_adj_amount = op_adj_amount
                            newObj.create_user = CurrentUser.instance.LoginInfo.emp_name
                            newObj.create_date = DateTime.Now
                            OpAdjListt.Add(newObj)
                        End If
                    End If

                End If

        End Select
    End Sub


    Private Sub cboOrdCustType_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cboOrdCustType.SelectionChangeCommitted
        LoadData()
    End Sub

    Private Sub grdAnesthesia_DoubleClickRow(sender As Object, e As DoubleClickRowEventArgs) Handles grdAnesthesia.DoubleClickRow
        If Not e.Row.HasParent Then
            e.Row.Expanded = Not e.Row.Expanded
        End If
    End Sub

    Private Sub UltraComboEditor1_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cboPerformType.SelectionChangeCommitted
        LoadData()
    End Sub
End Class
