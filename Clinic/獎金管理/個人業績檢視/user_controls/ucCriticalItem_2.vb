Imports BeautyDAL

Public Class ucCriticalItem_2

    Private _CriticalItemList As List(Of BeautyDAL.sp_getComm_CriticalItemsResult)
    Public Property CriticalItemList() As List(Of BeautyDAL.sp_getComm_CriticalItemsResult)
        Get
            Return _CriticalItemList
        End Get
        Set(ByVal value As List(Of BeautyDAL.sp_getComm_CriticalItemsResult))
            _CriticalItemList = value
        End Set
    End Property

    Private Sub ucCash_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Public Sub LoadData()
        Dim dt As New DataTable
        dt.Columns.Add(New DataColumn("item_type", GetType(String)))
        dt.Columns.Add(New DataColumn("prod_no", GetType(String)))
        dt.Columns.Add(New DataColumn("prod_name", GetType(String)))
        dt.Columns.Add(New DataColumn("item_name", GetType(String)))

        dt.Columns.Add(New DataColumn("shared_payment", GetType(Integer)))
        dt.Columns.Add(New DataColumn("amount_aft_item", GetType(Integer)))
        dt.Columns.Add(New DataColumn("amount_aft_sale", GetType(Integer)))

        ReportFactory.業績獎金個表.dt重要銷售項目_2 = dt

        Dim lst = (From p In CriticalItemList Select p.item_name, p.prod_no, p.prod_name, p.item_type).ToList.Distinct

        dsItems.Rows.Clear()
        dsItems.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Try
                Dim gr = grdResult.Rows(i)
                Dim dr As UltraDataRow = gr.ListObject
                gr.Tag = lst(i)
                dr.Tag = lst(i)
                Dim dtr As DataRow = dt.Rows.Add
                With lst(i)
                    Dim item_type As String = ""
                    Select Case .item_type
                        Case "H"
                            item_type = "療程"
                        Case "P"
                            item_type = "保養品"
                    End Select
                    Dim prod_no As String = .prod_no
                    Dim prod_name As String = .prod_name
                    Dim item_name As String = .item_name
                    Dim ItemList = CriticalItemList.Where(Function(p) p.prod_no = prod_no).OrderBy(Function(p) p.payment_date).ToList
                    Dim shared_payment As Integer = ItemList.Where(Function(p) p.shared_payment.HasValue).Select(Function(p) p.shared_payment).ToList.Sum
                    Dim amount_aft_sale As Integer = ItemList.Where(Function(p) p.amount_aft_sale.HasValue).Select(Function(p) p.amount_aft_sale).ToList.Sum
                    Dim amount_aft_item As Integer = ItemList.Where(Function(p) p.amount_aft_item.HasValue).Select(Function(p) p.amount_aft_item).ToList.Sum

                    dr.SetCellValue("item_type", item_type)
                    dr.SetCellValue("prod_no", prod_no)
                    dr.SetCellValue("prod_name", prod_name)
                    dr.SetCellValue("item_name", item_name)
                    dr.SetCellValue("shared_payment", shared_payment)
                    dr.SetCellValue("amount_aft_item", amount_aft_item)
                    dr.SetCellValue("amount_aft_sale", amount_aft_sale)

                    dtr("item_type") = item_type
                    dtr("prod_no") = prod_no
                    dtr("prod_name") = prod_name
                    dtr("item_name") = item_name
                    dtr("shared_payment") = shared_payment
                    dtr("amount_aft_item") = amount_aft_item
                    dtr("amount_aft_sale") = amount_aft_sale

                    dr.GetChildRows("detail").Clear()
                    dr.GetChildRows("detail").SetCount(ItemList.Count)
                    For j As Integer = 0 To ItemList.Count - 1
                        Dim grr = gr.ChildBands("detail").Rows(j)
                        Dim drr As UltraDataRow = grr.ListObject

                        Dim payment_date = ItemList(j).payment_date
                        Dim order_num As String = ItemList(j).order_num
                        Dim cust_name As String = ItemList(j).cust_name
                        Dim ord_price As Integer? = ItemList(j).ord_price
                        Dim payment As Integer? = ItemList(j).payment
                        Dim shared_payment1 As Integer? = ItemList(j).shared_payment
                        Dim amount_aft_sale1 As Integer? = ItemList(j).amount_aft_sale
                        Dim amount_aft_item1 As Integer? = ItemList(j).amount_aft_item
                        Dim perc_sale As Double? = ItemList(j).perc_sale
                        Dim perc_critical As Double? = ItemList(j).perc_critical
                        If Not ItemList(j).booked.HasValue Then
                            ItemList(j).booked = False
                        End If
                        Dim booked As Boolean = ItemList(j).booked.Value

                        If Not perc_critical.HasValue Then
                            perc_critical = 0
                        End If
                        If Not perc_sale.HasValue Then
                            perc_sale = 0
                        End If
                        If Not amount_aft_item1.HasValue Then
                            amount_aft_item1 = 0
                        End If
                        If Not amount_aft_sale1.HasValue Then
                            amount_aft_sale1 = 0
                        End If


                        drr.SetCellValue("payment_date", payment_date)
                        drr.SetCellValue("order_num", order_num)
                        drr.SetCellValue("cust_name", cust_name)

                        drr.SetCellValue("ord_price", ord_price)
                        drr.SetCellValue("payment", payment)
                        drr.SetCellValue("shared_payment", shared_payment1)

                        drr.SetCellValue("perc_sale", perc_sale)
                        drr.SetCellValue("perc_critical", perc_critical)

                        drr.SetCellValue("amount_aft_item", amount_aft_item1)
                        drr.SetCellValue("amount_aft_sale", amount_aft_sale1)
                        'drr.SetCellValue("booked", booked)

                        grr.Update()
                    Next
                    'gr.Band.Columns("prod_no").SortIndicator = SortIndicator.Ascending
                    'gr.ChildBands("detail").Band.Columns("payment_date").SortIndicator = SortIndicator.Ascending
                End With
                gr.Update()
            Catch ex As Exception

            End Try

        Next
        grdResult.DisplayLayout.Bands(0).Columns("prod_no").SortIndicator = SortIndicator.Ascending
        ' grdResult.DisplayLayout.Bands(0).SortedColumns.Add("item_name", True, True)

        'grdResult.Rows.ExpandAll(False)
    End Sub

    Private Sub grdResult_AfterSortChange(sender As Object, e As BandEventArgs) Handles grdResult.AfterSortChange
        For Each col In e.Band.SortedColumns
            Dim dv = ReportFactory.業績獎金個表.dt重要銷售項目_2.AsDataView
            Select Case e.Band.SortedColumns(0).SortIndicator
                Case SortIndicator.Descending
                    dv.Sort = col.ToString() & " DESC"
                Case Else
                    dv.Sort = col.ToString()
            End Select
            ReportFactory.業績獎金個表.dt重要銷售項目_2 = dv.ToTable()
        Next
    End Sub

    Private Sub grdResult_DoubleClickRow(sender As Object, e As DoubleClickRowEventArgs) Handles grdResult.DoubleClickRow
        If Not e.Row.HasParent Then
            e.Row.Expanded = Not e.Row.Expanded
        End If
    End Sub
End Class
