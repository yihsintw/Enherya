Imports BeautyDAL

Public Class uc轉介電腦
    Private _Yr As Integer
    Public Property Yr() As Integer
        Get
            Return _Yr
        End Get
        Set(ByVal value As Integer)
            _Yr = value
        End Set
    End Property
    Private _Mon As Integer
    Public Property Mon() As Integer
        Get
            Return _Mon
        End Get
        Set(ByVal value As Integer)
            _Mon = value
        End Set
    End Property


    Private _SummSaleList As List(Of BeautyDAL.sp_getComm_SummSaleResult)
    Public Property SummTranserList() As List(Of BeautyDAL.sp_getComm_SummSaleResult)
        Get
            Return _SummSaleList
        End Get
        Set(ByVal value As List(Of BeautyDAL.sp_getComm_SummSaleResult))
            _SummSaleList = value
        End Set
    End Property

    Private Sub ucCash_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Public Sub LoadData()
        Dim lst = (
            From p In SummTranserList
            Order By p.payment_date, p.order_num
            Select p.emp_id, p.emp_name, p.order_num, p.cust_name, p.ord_sale, p.payment, p.perc_ord, p.is_reviewed, p.booked, p.payment_date, p.init_tsf, p.referral_name
            ).ToList().Distinct


        Dim dt As New DataTable
        dt.Columns.Add(New DataColumn("payment_date", GetType(Date)))
        dt.Columns.Add(New DataColumn("cust_name", GetType(String)))
        dt.Columns.Add(New DataColumn("order_num", GetType(String)))
        dt.Columns.Add(New DataColumn("reviewed", GetType(Boolean)))
        dt.Columns.Add(New DataColumn("booked", GetType(Boolean)))
        dt.Columns.Add(New DataColumn("ord_sale", GetType(Integer)))
        dt.Columns.Add(New DataColumn("payment", GetType(Integer)))
        dt.Columns.Add(New DataColumn("perc_ord", GetType(Double)))
        dt.Columns.Add(New DataColumn("emp_id", GetType(String)))
        dt.Columns.Add(New DataColumn("shared_payment", GetType(Integer)))
        dt.Columns.Add(New DataColumn("amt_aft_ord", GetType(Integer)))
        dt.Columns.Add(New DataColumn("referral_name", GetType(String)))
        dt.Columns.Add(New DataColumn("amt_aft_tsf", GetType(Integer)))
        ReportFactory.業績獎金總表.dt轉介電腦 = dt

        dsResult.Rows.Clear()
        dsResult.Rows.SetCount(lst.Count)
        For Each gr In grdResult.Rows
            Try
                Dim dr As UltraDataRow = gr.ListObject
                Dim dc = lst(gr.Index)
                gr.Tag = dc
                dr.Tag = dc

                With dc
                    dr.SetCellValue("payment_date", .payment_date)
                    dr.SetCellValue("cust_name", .cust_name)
                    dr.SetCellValue("order_num", .order_num)
                    dr.SetCellValue("reviewed", .is_reviewed)
                    dr.SetCellValue("booked", .booked)
                    dr.SetCellValue("ord_sale", .ord_sale)
                    dr.SetCellValue("payment", .payment)
                    dr.SetCellValue("perc_ord", .perc_ord)
                    dr.SetCellValue("emp_id", .emp_name)

                    Dim detailList = SummTranserList.Where(Function(p) p.emp_id = .emp_id AndAlso p.order_num = .order_num).ToList

                    Dim shared_payment = detailList.Where(Function(p) p.shared_payment.HasValue).Select(Function(p) p.shared_payment).ToList.Sum
                    dr.SetCellValue("shared_payment", shared_payment)

                    Dim amt_aft_ord = detailList.Where(Function(p) p.amt_aft_ord.HasValue).Select(Function(p) p.amt_aft_ord).ToList.Sum
                    dr.SetCellValue("amt_aft_ord", amt_aft_ord)
                    dr.SetCellValue("referral_name", .referral_name)
                    Dim amt_aft_tsf = detailList.Where(Function(p) p.amt_aft_tsf.HasValue).Select(Function(p) p.amt_aft_tsf).ToList.Sum
                    dr.SetCellValue("amt_aft_tsf", amt_aft_tsf)


                    Dim dtr As DataRow = dt.Rows.Add
                    dtr("payment_date") = .payment_date
                    dtr("cust_name") = .cust_name
                    dtr("order_num") = .order_num
                    dtr("reviewed") = .is_reviewed
                    dtr("booked") = .booked
                    dtr("ord_sale") = .ord_sale
                    dtr("payment") = .payment
                    dtr("perc_ord") = .perc_ord
                    dtr("emp_id") = .emp_name
                    dtr("shared_payment") = shared_payment
                    dtr("amt_aft_ord") = amt_aft_ord
                    dtr("referral_name") = .referral_name
                    dtr("amt_aft_tsf") = amt_aft_tsf







                    dr.GetChildRows("detail").Clear()
                    dr.GetChildRows("detail").SetCount(detailList.Count)
                    For Each grr In gr.ChildBands("detail").Rows
                        Dim drr As UltraDataRow = grr.ListObject
                        Dim dcc = detailList(grr.Index)
                        grr.Tag = dcc
                        drr.Tag = dcc

                        With dcc
                            drr.SetCellValue("prod_no", .heal_detail_no)
                            drr.SetCellValue("prod_name", .full_name)
                            If Not .shared_payment.HasValue Then
                                .shared_payment = 0
                            End If
                            drr.SetCellValue("shared_payment", .shared_payment)
                            If Not .perc_ord.HasValue Then
                                .perc_ord = 0
                            End If
                            drr.SetCellValue("perc_ord", .perc_ord)
                            If Not .amt_aft_ord.HasValue Then
                                .amt_aft_ord = 0
                            End If
                            drr.SetCellValue("amt_aft_ord", .amt_aft_ord)
                            If Not .has_tsf.HasValue Then
                                .has_tsf = False
                            End If
                            drr.SetCellValue("has_tsf", .has_tsf)
                            If Not .perc_tsf.HasValue Then
                                .perc_tsf = 0
                            End If
                            drr.SetCellValue("perc_tsf", .perc_tsf)
                            If Not .amt_aft_tsf.HasValue Then
                                .amt_aft_tsf = 0
                            End If
                            drr.SetCellValue("amt_aft_tsf", .amt_aft_tsf)
                        End With
                        grr.Update()
                    Next
                End With
                gr.Update()
            Catch ex As Exception

            End Try

        Next

        ' grdResult.DisplayLayout.Bands(0).SortedColumns.Add("item_name", True, True)

        'grdResult.Rows.ExpandAll(False)
    End Sub

    Private Sub grdResult_DoubleClickRow(sender As Object, e As DoubleClickRowEventArgs)
        If Not e.Row.HasParent Then
            e.Row.Expanded = Not e.Row.Expanded
        End If
    End Sub

    Private Sub grdResult_DoubleClickRow1(sender As Object, e As DoubleClickRowEventArgs) Handles grdResult.DoubleClickRow
        If Not e.Row.HasParent Then
            e.Row.Expanded = Not e.Row.Expanded
        End If
    End Sub
End Class
