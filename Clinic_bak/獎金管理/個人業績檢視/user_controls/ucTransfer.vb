Public Class ucTransfer
    Private _transferList As List(Of BeautyDAL.sp_getComm_TransferBonus_v1Result)
    Public Property transferList() As List(Of BeautyDAL.sp_getComm_TransferBonus_v1Result)
        Get
            Return _transferList
        End Get
        Set(ByVal value As List(Of BeautyDAL.sp_getComm_TransferBonus_v1Result))
            _transferList = value
        End Set
    End Property

    Public Sub LoadData()
        Dim dt As New DataTable
        dt.Columns.Add(New DataColumn("payment_date", GetType(Date)))
        dt.Columns.Add(New DataColumn("order_num", GetType(String)))
        dt.Columns.Add(New DataColumn("cust_name", GetType(String)))
        dt.Columns.Add(New DataColumn("init_order", GetType(Boolean)))
        dt.Columns.Add(New DataColumn("ord_price", GetType(Integer)))
        dt.Columns.Add(New DataColumn("sale_emp_name", GetType(String)))
        dt.Columns.Add(New DataColumn("perc_sale", GetType(Double)))
        dt.Columns.Add(New DataColumn("referral_name", GetType(String)))
        dt.Columns.Add(New DataColumn("is_shared", GetType(Boolean)))
        dt.Columns.Add(New DataColumn("shared_payment", GetType(Integer)))
        dt.Columns.Add(New DataColumn("payment", GetType(Integer)))
        dt.Columns.Add(New DataColumn("amount_aft_ord", GetType(Integer)))
        dt.Columns.Add(New DataColumn("amount_aft_item", GetType(Integer)))
        dt.Columns.Add(New DataColumn("amount_referral", GetType(Integer)))
        ReportFactory.業績獎金個表.dt轉介 = dt

        Dim lst = (From t In transferList Select t.payment_date, t.order_num, t.cust_name, t.init_order, t.ord_price, t.sale_emp_name, t.perc_sale, t.referral_name, t.is_shared).Distinct.ToList()
        Dim intTotalCount As Integer = lst.Count
        dsTransfer.Rows.Clear()
        dsTransfer.Rows.SetCount(intTotalCount)
        'Dim strOrderNum As String, dtePaymentDate As Date

        Dim idx As Integer = 0
        dsTransfer.Rows.Clear()
        dsTransfer.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim gr = grdResult.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = lst(i)
            dr.Tag = lst(i)
            Dim dtr As DataRow = dt.Rows.Add

            Dim payment_date? = lst(i).payment_date
            Dim order_num As String = lst(i).order_num
            Dim cust_name As String = lst(i).cust_name
            Dim init_order As Boolean? = lst(i).init_order
            Dim ord_price As Integer? = lst(i).ord_price
            Dim sale_emp_name As String = lst(i).sale_emp_name
            Dim perc_sale As Double? = lst(i).perc_sale
            Dim referral_name As String = lst(i).referral_name
            Dim is_shared As Boolean? = lst(i).is_shared

            If Not is_shared.HasValue Then
                is_shared = False
            End If
            If Not perc_sale.HasValue Then
                perc_sale = 0
            End If
            If payment_date.HasValue Then
                dr.SetCellValue("payment_date", payment_date)
                dtr("payment_date") = payment_date
            End If
            dr.SetCellValue("order_num", order_num)
            dr.SetCellValue("cust_name", cust_name)
            dtr("order_num") = order_num
            dtr("cust_name") = cust_name

            If Not init_order.HasValue Then
                init_order = False
            End If
            dr.SetCellValue("init_order", init_order)
            dtr("init_order") = init_order

            If Not ord_price.HasValue Then
                ord_price = 0
            End If
            dr.SetCellValue("ord_price", ord_price)
            dr.SetCellValue("sale_emp_name", sale_emp_name)
            dtr("ord_price") = ord_price
            dtr("sale_emp_name") = sale_emp_name

            If perc_sale.HasValue Then
                dr.SetCellValue("perc_sale", perc_sale)
                dtr("perc_sale") = perc_sale
            End If
            dr.SetCellValue("referral_name", referral_name)
            dr.SetCellValue("is_shared", is_shared)
            dtr("referral_name") = referral_name
            dtr("is_shared") = is_shared

            Dim ItemList As List(Of sp_getComm_TransferBonus_v1Result)
            If payment_date.HasValue Then
                ItemList = transferList.Where(Function(p) _
                                                  p.payment_date = payment_date AndAlso
                                                  p.order_num = order_num AndAlso
                                                  p.cust_name = cust_name AndAlso
                                                  p.init_order = init_order AndAlso
                                                  p.ord_price = ord_price AndAlso
                                                  p.sale_emp_name = sale_emp_name AndAlso
                                                  p.perc_sale = perc_sale AndAlso
                                                  p.referral_name = referral_name AndAlso
                                                  p.is_shared = is_shared).ToList
            Else
                ItemList = transferList.Where(Function(p) p.order_num = order_num AndAlso
                                                  p.cust_name = cust_name AndAlso
                                                  p.init_order = init_order AndAlso
                                                  p.ord_price = ord_price AndAlso
                                                  p.sale_emp_name = sale_emp_name AndAlso
                                                  p.perc_sale = perc_sale AndAlso
                                                  p.referral_name = referral_name AndAlso
                                                  p.is_shared = is_shared).ToList
            End If


            Dim shared_payment = ItemList.Where(Function(p) p.shared_payment.HasValue).Select(Function(p) p.shared_payment).ToList.Sum
            Dim payment = ItemList.Where(Function(p) p.payment.HasValue).Select(Function(p) p.payment).ToList.Sum
            Dim amount_aft_ord = ItemList.Where(Function(p) p.amount_aft_ord.HasValue).Select(Function(p) p.amount_aft_ord).ToList.Sum
            Dim amount_aft_item = ItemList.Where(Function(p) p.amount_aft_item.HasValue).Select(Function(p) p.amount_aft_item).ToList.Sum
            Dim amount_referral = ItemList.Where(Function(p) p.amount_referral.HasValue).Select(Function(p) p.amount_referral).ToList.Sum
            dr.SetCellValue("shared_payment", shared_payment)
            dr.SetCellValue("payment", payment)
            dr.SetCellValue("amount_aft_ord", amount_aft_ord)
            dr.SetCellValue("amount_aft_item", amount_aft_item)
            dr.SetCellValue("amount_referral", amount_referral)

            gr.Update()

            dtr("shared_payment") = shared_payment
            dtr("payment") = payment
            dtr("amount_aft_ord") = amount_aft_ord
            dtr("amount_aft_item") = amount_aft_item
            dtr("amount_referral") = amount_referral


            dr.GetChildRows("detail").Clear()
            dr.GetChildRows("detail").SetCount(ItemList.Count)
            For j As Integer = 0 To ItemList.Count - 1
                Dim grr = gr.ChildBands("detail").Rows(j)
                Dim drr As UltraDataRow = grr.ListObject
                grr.Tag = ItemList(j)
                drr.Tag = ItemList(j)

                Dim prod_no As String = ItemList(j).prod_no
                Dim prod_name As String = ItemList(j).prod_name
                Dim payment1 As Integer? = ItemList(j).payment
                Dim shared_payment1 As Integer? = ItemList(j).shared_payment
                Dim perc_sale1 As Double? = ItemList(j).perc_sale
                Dim perc_referral As Double? = ItemList(j).perc_referral
                Dim amount_aft_item1 As Integer? = ItemList(j).amount_aft_item
                Dim amount_aft_ord1 As Integer? = ItemList(j).amount_aft_ord
                Dim amount_referral1 As Integer? = ItemList(j).amount_referral

                drr.SetCellValue("prod_no", prod_no)
                drr.SetCellValue("prod_name", prod_name)
                If Not payment1.HasValue Then
                    payment1 = 0
                End If

                drr.SetCellValue("payment", payment1)
                If Not shared_payment1.HasValue Then
                    shared_payment1 = 0
                End If
                drr.SetCellValue("shared_payment", shared_payment1)
                If Not perc_sale1.HasValue Then
                    perc_sale1 = 0
                End If
                drr.SetCellValue("perc_sale", perc_sale1)
                If Not perc_referral.HasValue Then
                    perc_referral = 0
                End If
                drr.SetCellValue("perc_referral", perc_referral)

                If Not amount_aft_item1.HasValue Then
                    amount_aft_item1 = 0
                End If
                If Not amount_aft_ord1.HasValue Then
                    amount_aft_ord1 = 0
                End If
                If Not amount_referral1.HasValue Then
                    amount_referral1 = 0
                End If

                drr.SetCellValue("amount_aft_item", amount_aft_item1)
                drr.SetCellValue("amount_aft_ord", amount_aft_ord1)
                drr.SetCellValue("amount_referral", amount_referral1)

                grr.Update()
            Next
        Next
        grdResult.DisplayLayout.SortedBands(0).Columns(0).SortIndicator = SortIndicator.Ascending

        'For Each item In lst
        '    strOrderNum = item.order_num
        '    dtePaymentDate = item.payment_date
        '    Dim lstSumm = (From t In transferList Where t.order_num = strOrderNum AndAlso t.payment_date = dtePaymentDate Select t).ToList()

        '    Dim real_receiving As Integer, perc As Double, bonus As Integer
        '    real_receiving = lstSumm.Select(Function(p) p.real_receiving).ToList().Sum()
        '    perc = lstSumm.Select(Function(p) p.perc).ToList().Average
        '    bonus = lstSumm.Select(Function(p) p.ind_shared).ToList().Sum()

        '    Dim dr = grdResult.Rows(idx)
        '    dr.Tag = item
        '    dr.Cells("payment_date").Value = item.payment_date
        '    dr.Cells("order_num").Value = item.order_num
        '    dr.Cells("cust_name").Value = item.cust_name
        '    dr.Cells("real_receiving").Value = real_receiving
        '    dr.Cells("perc").Value = perc
        '    dr.Cells("ind_shared").Value = bonus
        '    dr.Cells("tsf_count").Value = 0 'item.tsf_count

        '    dr.Update()

        '    dsTransfer.Rows(idx).GetChildRows("detail").SetCount(lstSumm.Count)
        '    For j As Integer = 0 To lstSumm.Count - 1
        '        Try
        '            dr.ChildBands("detail").Rows(j).Cells("prod_no").Value = lstSumm(j).prod_no
        '            dr.ChildBands("detail").Rows(j).Cells("prod_name").Value = lstSumm(j).prod_name
        '            dr.ChildBands("detail").Rows(j).Cells("real_receiving").Value = lstSumm(j).real_receiving
        '            dr.ChildBands("detail").Rows(j).Cells("perc").Value = lstSumm(j).perc
        '            dr.ChildBands("detail").Rows(j).Cells("ind_shared").Value = lstSumm(j).ind_shared

        '            dr.ChildBands("detail").Rows(j).Update()
        '        Catch ex As Exception

        '        End Try
        '    Next

        '    idx += 1
        'Next


        'For i As Integer = 0 To transferList.Count - 1
        '    Dim dr = grdResult.Rows(i)
        '    dr.Tag = transferList(i)
        '    'dr.Cells("payment_date").Value = transferList(i).payment_date

        'Next
    End Sub

    Private Sub ucCash_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub grdResult_AfterSortChange(sender As Object, e As BandEventArgs) Handles grdResult.AfterSortChange
        For Each col In e.Band.SortedColumns
            Dim dv = ReportFactory.業績獎金個表.dt轉介.AsDataView
            Select Case e.Band.SortedColumns(0).SortIndicator
                Case SortIndicator.Descending
                    dv.Sort = col.ToString() & " DESC"
                Case Else
                    dv.Sort = col.ToString()
            End Select
            ReportFactory.業績獎金個表.dt轉介 = dv.ToTable()
        Next
    End Sub

    Private Sub grdResult_DoubleClickRow(sender As Object, e As DoubleClickRowEventArgs) Handles grdResult.DoubleClickRow
        If Not e.Row.HasParent Then
            e.Row.Expanded = Not e.Row.Expanded
        End If
    End Sub
End Class
