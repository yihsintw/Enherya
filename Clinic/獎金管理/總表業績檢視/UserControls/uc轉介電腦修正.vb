Imports BeautyDAL

Public Class uc轉介電腦修正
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

    Private _SummTransferOrderList As List(Of comm_transfer_order)
    Public Property SummTransferOrderList() As List(Of comm_transfer_order)
        Get
            Return _SummTransferOrderList
        End Get
        Set(ByVal value As List(Of comm_transfer_order))
            _SummTransferOrderList = value
        End Set
    End Property

    Public Sub LoadData()
        Dim lst = (
            From p In SummTranserList
            Order By p.payment_date, p.order_num
            Select p.payment_date, p.order_num, p.emp_id, p.paidoff
            ).ToList().Distinct

        Dim hasModifyPermission = Emp.Permission("SummBonus", Emp.enuPermissionType.enable_modify, False)

        chkMonthEnabled.Enabled = hasModifyPermission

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
        dt.Columns.Add(New DataColumn("referral_amount_update", GetType(Integer)))
        dt.Columns.Add(New DataColumn("paidoff", GetType(Boolean)))
        ReportFactory.業績獎金總表.dt轉介修正 = dt

        dsResult.Rows.Clear()
        dsResult.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Try
                Dim gr = grdResult.Rows(i)
                Dim dr As UltraDataRow = gr.ListObject
                Dim payment_date = lst(i).payment_date
                Dim order_num = lst(i).order_num
                Dim emp_id = lst(i).emp_id
                Dim paidOff As Boolean = lst(i).paidoff.Value

                Dim detailList = SummTranserList.Where(Function(p) p.payment_date = payment_date _
                                                           AndAlso p.order_num = order_num _
                                                           AndAlso p.emp_id = emp_id).ToList


                'Dim total_tsf = SummTranserList.Sum(Function(p) p.amt_aft_tsf)
                Dim obj = detailList.FirstOrDefault
                Dim dc = Factory.CopyClass(Of sp_getComm_SummSaleResult)(obj)
                gr.Tag = dc
                dr.Tag = dc

                With dc
                    dr.SetCellValue("payment_date", .payment_date)
                    dr.SetCellValue("order_num", .order_num)
                    dr.SetCellValue("emp_id", .emp_name)
                    dr.SetCellValue("payment", .payment)
                    dr.SetCellValue("cust_name", .cust_name)
                    dr.SetCellValue("reviewed", .is_reviewed)
                    dr.SetCellValue("booked", .booked)
                    dr.SetCellValue("ord_sale", .ord_sale)
                    dr.SetCellValue("perc_ord", .perc_ord)
                    dr.SetCellValue("referral_name", .referral_name)

                    Dim shared_payment = detailList.Where(Function(p) p.shared_payment.HasValue).Select(Function(p) p.shared_payment).ToList.Sum
                    dr.SetCellValue("shared_payment", shared_payment)

                    Dim amt_aft_ord = detailList.Where(Function(p) p.amt_aft_ord.HasValue).Select(Function(p) p.amt_aft_ord).ToList.Sum
                    dr.SetCellValue("amt_aft_ord", amt_aft_ord)

                    Dim amt_aft_tsf = detailList.Where(Function(p) p.amt_aft_tsf.HasValue).Select(Function(p) p.amt_aft_tsf).ToList.Sum
                    dr.SetCellValue("amt_aft_tsf", amt_aft_tsf)
                    dc.amt_aft_tsf = amt_aft_tsf

                    Dim referral_amount_update = detailList.Select(Function(p) p.referral_amount_update).ToList.Sum
                    Dim ref_ords = SummTransferOrderList.Where(Function(p) p.payment_date = .payment_date AndAlso p.order_num = .order_num AndAlso p.emp_id = .emp_id).ToList
                    If ref_ords.Count > 0 Then
                        dr.SetCellValue("referral_amount_update", ref_ords.Sum(Function(p) p.amount))
                    Else
                        dr.SetCellValue("referral_amount_update", referral_amount_update)
                    End If

                    dr.SetCellValue("paidoff", paidoff)

                    dc.referral_amount_update = dr.GetCellValue("referral_amount_update")

                    If Not hasModifyPermission Then
                        gr.Cells("referral_amount_update").Appearance.BackColor = Drawing.Color.Transparent
                        gr.Cells("referral_amount_update").Activation = Activation.NoEdit

                    End If

                    If paidOff Then
                        gr.Cells("paidoff").Appearance.BackColor = Drawing.Color.Transparent
                    Else
                        gr.Cells("paidoff").Appearance.BackColor = Drawing.Color.FromArgb(255,255,168,168)
                    End If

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
                    dtr("referral_amount_update") = referral_amount_update
                    dtr("paidoff") = paidOff
                    dc.PaidOff = paidOff 

                    dr.GetChildRows("detail").Clear()
                    dr.GetChildRows("detail").SetCount(detailList.Count)
                    For j As Integer = 0 To detailList.Count - 1 ' Each grr In gr.ChildBands("detail").Rows
                        Dim grr = gr.ChildBands("detail").Rows(j)
                        Dim drr As UltraDataRow = grr.ListObject
                        Dim dcc = detailList(j)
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

    Private Sub grdResult_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdResult.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "referral_amount_update"
                Dim dc As sp_getComm_SummSaleResult = e.Cell.Row.Tag
                If e.Cell.Value Is DBNull.Value Then
                    dc.referral_amount_update = dc.amt_aft_tsf
                Else
                    dc.referral_amount_update = e.Cell.Value
                End If
                
            'Case "paidoff"
            '    Dim dc As sp_getComm_SummSaleResult = e.Cell.Row.Tag
            '    dc.PaidOff = e.Cell.Value
        End Select
    End Sub

    Private Sub grdResult_DoubleClickRow1(sender As Object, e As DoubleClickRowEventArgs) Handles grdResult.DoubleClickRow
        If Not e.Row.HasParent Then
            e.Row.Expanded = Not e.Row.Expanded
        End If
    End Sub

    Private Sub grdResult_KeyDown(sender As Object, e As KeyEventArgs) Handles grdResult.KeyDown
        Select Case e.KeyCode
            Case Keys.Enter
                If grdResult.ActiveCell IsNot Nothing Then
                    Select Case grdResult.ActiveCell.Column.Key
                        Case "referral_amount_update","paidoff"
                            grdResult.PerformAction(UltraGridAction.ExitEditMode)
                    End Select
                End If
        End Select
    End Sub

    'Private Sub uc轉介電腦修正_Load(sender As Object, e As EventArgs) Handles Me.Load
    '    If Not Emp.Permission("SummTsfUpd", Emp.enuPermissionType.enable_access, False) Then
    '        grdResult.Rows.Band.Columns("referral_amount_update").CellActivation = Activation.NoEdit
    '        grdResult.Rows.Band.Columns("referral_amount_update").CellAppearance.BackColor = Color.Transparent
    '    End If

    'End Sub

    Public Function GetTotalReferralAmount() As Integer
        Dim retVal As Integer = 0
        grdResult.PerformAction(UltraGridAction.ExitEditMode)
        For Each item In grdResult.Rows
            Dim dc As sp_getComm_SummSaleResult = item.Tag
            retVal += dc.referral_amount_update
        Next
        Return retVal
    End Function
End Class
