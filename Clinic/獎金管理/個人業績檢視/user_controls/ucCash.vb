Imports BeautyDAL

Public Class ucCash

    Private _cashList As List(Of BeautyDAL.sp_getComm_CashBonusResult)
    Public Property cashList() As List(Of BeautyDAL.sp_getComm_CashBonusResult)
        Get
            Return _cashList
        End Get
        Set(ByVal value As List(Of BeautyDAL.sp_getComm_CashBonusResult))
            _cashList = value
        End Set
    End Property

    Private Sub ucCash_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Public Sub LoadData()
        Dim dt As New DataTable
        dt.Columns.Add(New DataColumn("payment_date", GetType(Date)))
        dt.Columns.Add(New DataColumn("order_num", GetType(String)))
        dt.Columns.Add(New DataColumn("cust_name", GetType(String)))
        dt.Columns.Add(New DataColumn("sale_price", GetType(Integer)))
        dt.Columns.Add(New DataColumn("month_cash", GetType(Integer)))
        dt.Columns.Add(New DataColumn("shared_perc", GetType(Double)))
        dt.Columns.Add(New DataColumn("shared_cash", GetType(Integer)))
        dt.Columns.Add(New DataColumn("ind_shared_cash", GetType(Integer)))
        dt.Columns.Add(New DataColumn("divided_count", GetType(Integer)))

        ReportFactory.業績獎金個表.dt收現 = dt

        UltraDataSource1.Rows.Clear()
        UltraDataSource1.Rows.SetCount(cashList.Count)
        For i As Integer = 0 To cashList.Count - 1
            Try
                Dim dr = grdResult.Rows(i)
                dr.Tag = cashList(i)
                dr.Cells("payment_date").Value = cashList(i).payment_date
                dr.Cells("order_num").Value = cashList(i).order_num
                dr.Cells("cust_name").Value = cashList(i).cust_name
                dr.Cells("sale_price").Value = cashList(i).sale_price
                dr.Cells("month_cash").Value = cashList(i).month_cash
                dr.Cells("shared_perc").Value = cashList(i).shared_perc
                dr.Cells("shared_cash").Value = cashList(i).shared_cash
                dr.Cells("ind_shared_cash").Value = cashList(i).ind_shared_cash
                dr.Cells("divided_count").Value = cashList(i).divided_count
                dr.Update()

                Dim drr As DataRow = dt.Rows.Add
                drr("payment_date") = cashList(i).payment_date
                drr("order_num") = cashList(i).order_num
                drr("cust_name") = cashList(i).cust_name
                drr("sale_price") = cashList(i).sale_price
                drr("month_cash") = cashList(i).month_cash
                drr("shared_perc") = cashList(i).shared_perc
                drr("shared_cash") = cashList(i).shared_cash
                drr("ind_shared_cash") = cashList(i).ind_shared_cash
                drr("divided_count") = cashList(i).divided_count
            Catch ex As Exception

            End Try

        Next
        grdResult.DisplayLayout.SortedBands(0).Columns(0).SortIndicator = SortIndicator.Ascending
    End Sub

    Private Sub grdResult_AfterSortChange(sender As Object, e As BandEventArgs) Handles grdResult.AfterSortChange
        For Each col In e.Band.SortedColumns
            Dim dv = ReportFactory.業績獎金個表.dt收現.AsDataView
            Select Case e.Band.SortedColumns(0).SortIndicator
                Case SortIndicator.Descending
                    dv.Sort = col.ToString() & " DESC"
                Case Else
                    dv.Sort = col.ToString()
            End Select
            ReportFactory.業績獎金個表.dt收現 = dv.ToTable()
        Next
    End Sub


End Class
