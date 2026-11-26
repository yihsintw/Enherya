Imports System.ComponentModel
Imports BeautyDAL

Public Class uc所有人員績效統計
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

    Private _SaleList As List(Of sp_getComm_SummSaleResult)
    Public Property SaleList() As List(Of sp_getComm_SummSaleResult)
        Get
            Return _SaleList
        End Get
        Set(ByVal value As List(Of sp_getComm_SummSaleResult))
            _SaleList = value
        End Set
    End Property
    Private _transferOrders As List(Of comm_transfer_order)
    Public Property transferOrders() As List(Of comm_transfer_order)
        Get
            Return _transferOrders
        End Get
        Set(ByVal value As List(Of comm_transfer_order))
            _transferOrders = value
        End Set
    End Property
    Private _SummTranserUpdate As List(Of sp_getComm_SummSaleResult)
    Public Property SummTranserUpdate() As List(Of sp_getComm_SummSaleResult)
        Get
            Return _SummTranserUpdate
        End Get
        Set(ByVal value As List(Of sp_getComm_SummSaleResult))
            _SummTranserUpdate = value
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

    Private Sub ucCash_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        lblHeader.Text = String.Format("{0}年{1}月 所有人員業績統計", comm_year, comm_month)
    End Sub

    Private _SummTransferList As List(Of sp_getComm_SummSaleResult)
    Public Property SummTransferList() As List(Of sp_getComm_SummSaleResult)
        Get
            Return _SummTransferList
        End Get
        Set(ByVal value As List(Of sp_getComm_SummSaleResult))
            _SummTransferList = value
        End Set
    End Property

    Private _clinicMembers As List(Of comm_group_special_member)
    Public Property clinicMembers() As List(Of comm_group_special_member)
        Get
            Return _clinicMembers
        End Get
        Set(ByVal value As List(Of comm_group_special_member))
            _clinicMembers = value
        End Set
    End Property

    Public Property EventCompletedRates As List(Of comm_EventCompleted)

    Dim SummaryTransfer As New List(Of sp_getComm_SummSaleResult)
    Sub UpdateSummTransfer()
        Dim lst = (
            From p In SummTransferList
            Order By p.payment_date, p.order_num
            Select p.payment_date, p.order_num, p.emp_id
            ).ToList().Distinct

        For i As Integer = 0 To lst.Count - 1
            Dim newObj As New sp_getComm_SummSaleResult
            SummaryTransfer.Add(newObj)
            Try
                Dim payment_date = lst(i).payment_date
                Dim order_num = lst(i).order_num
                Dim emp_id = lst(i).emp_id
                newObj.payment_date = payment_date
                newObj.order_num = order_num
                newObj.emp_id = emp_id

                Dim detailList = SummTransferList.Where(Function(p) p.payment_date = payment_date _
                                                           AndAlso p.order_num = order_num _
                                                           AndAlso p.emp_id = emp_id).ToList


                Dim dc = detailList.FirstOrDefault
                With dc
                    newObj.referral_id = .referral_id
                    newObj.referral_name = .referral_name
                    newObj.emp_name = .emp_name
                    newObj.cust_name = .cust_name
                    newObj.cust_id = .cust_id
                    newObj.ord_sale = .ord_sale
                    newObj.perc_ord = .perc_ord

                    Dim payment = detailList.Where(Function(p) p.payment.HasValue).Select(Function(p) p.payment).ToList.Sum
                    newObj.payment = payment

                    Dim shared_payment = detailList.Where(Function(p) p.shared_payment.HasValue).Select(Function(p) p.shared_payment).ToList.Sum
                    newObj.shared_payment = shared_payment


                    Dim amt_aft_ord = detailList.Where(Function(p) p.amt_aft_ord.HasValue).Select(Function(p) p.amt_aft_ord).ToList.Sum
                    newObj.amt_aft_ord = amt_aft_ord

                    Dim amt_aft_tsf = detailList.Where(Function(p) p.amt_aft_tsf.HasValue).Select(Function(p) p.amt_aft_tsf).ToList.Sum
                    newObj.amt_aft_tsf = amt_aft_tsf

                    Dim referral_amount_update = detailList.Select(Function(p) p.referral_amount_update).ToList.Sum
                    Dim ref_ords = transferOrders.Where(Function(p) p.payment_date = .payment_date AndAlso p.order_num = .order_num AndAlso p.emp_id = emp_id).ToList
                    If ref_ords.Count > 0 Then
                        newObj.referral_amount_update = ref_ords.Sum(Function(p) p.amount)
                    Else
                        newObj.referral_amount_update = referral_amount_update
                    End If
                End With
            Catch ex As Exception

            End Try

        Next
    End Sub

    Public Sub LoadData()
        UpdateSummTransfer()
        Dim emp_ids = SaleList.Where(Function(p) Not String.IsNullOrEmpty(p.emp_name)).OrderBy(Function(p) p.position).Select(Function(p) p.emp_id).Distinct()

        Dim InStaff = clinicMembers.OrderBy(Function(p) p.position).Select(Function(p) p.emp_id)
        Dim OutStaff = emp_ids.Where(Function(p) Not InStaff.Contains(p)).ToList()
        Dim OrdStaff As New List(Of String)
        OrdStaff.AddRange(InStaff)
        OrdStaff.AddRange(OutStaff)

        Dim dt As New List(Of sp_getComm_SummSaleResult)
        BeautyBase.ReportFactory.業績獎金總表.dt所有人員績效統計 = dt

        dsResult.Rows.Clear()
        dsResult.Rows.SetCount(OrdStaff.Count)
        For i As Integer = 0 To OrdStaff.Count - 1
            Dim dtr As New sp_getComm_SummSaleResult
            dt.Add(dtr)

            Dim emp_id = OrdStaff(i)
            Dim emp_name As String = ""
            Dim qryE = SaleList.Where(Function(p) Not String.IsNullOrEmpty(p.emp_id) AndAlso p.emp_id = emp_id).FirstOrDefault
            If qryE IsNot Nothing Then
                emp_name = qryE.emp_name
            Else
                Dim emp = clinicMembers.Where(Function(p) p.emp_id = emp_id).FirstOrDefault
                If emp IsNot Nothing Then
                    emp_name = emp.emp_name
                End If
            End If
            Dim gr = grdResult.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            dr.SetCellValue("emp_name", emp_name)
            dtr.emp_name = emp_name

            Dim paymentList = (From p In SaleList Where p.emp_id = emp_id Select p.order_num, p.payment_date, payment1 = p.payment, payment_adj1 = Convert.ToInt32(p.payment * p.perc_ord)).Distinct
            Dim payment = paymentList.Sum(Function(p) p.payment1)
            Dim payment_adj = paymentList.Sum(Function(p) p.payment_adj1)

            'Dim payment = SaleList.Where(Function(p) p.emp_id = emp_id).Sum(Function(p) p.payment)
            Dim amt_aft_ord = SaleList.Where(Function(p) p.emp_id = emp_id).Sum(Function(p) p.amt_aft_ord)
            Dim amt_aft_item = SaleList.Where(Function(p) p.emp_id = emp_id).Sum(Function(p) p.amt_aft_item)
            Dim amt_aft_adj = SaleList.Where(Function(p) p.emp_id = emp_id).Sum(Function(p) p.amt_aft_adj)

            dtr.payment = payment
            dtr.payment_adj = payment_adj
            dtr.amt_aft_ord = amt_aft_ord
            dtr.amt_aft_item = amt_aft_item
            dtr.amt_aft_adj = amt_aft_adj

            dr.SetCellValue("payment", payment)
            dr.SetCellValue("payment_adj", payment_adj)
            dr.SetCellValue("amt_aft_ord", amt_aft_ord)
            dr.SetCellValue("amt_aft_item", amt_aft_item)
            dr.SetCellValue("amt_aft_adj", amt_aft_adj)

            Dim op_adj As Integer = OperationAdjustAmount.Where(Function(p) p.emp_id = emp_id).Sum(Function(p) p.op_adj_amount)
            Dim bonus_transfer As Integer = SummaryTransfer.Where(Function(p) p.emp_id = emp_id).Sum(Function(p) p.referral_amount_update)
            dr.SetCellValue("amt_aft_tsf", bonus_transfer)
            dr.SetCellValue("op_adj", op_adj)

            dtr.amt_aft_tsf = bonus_transfer
            dtr.op_adj = op_adj

            Dim net_perf As Integer = 0
            net_perf = amt_aft_item + amt_aft_adj + op_adj - bonus_transfer
            dr.SetCellValue("net_perf", net_perf)
            dtr.balance = net_perf

            Dim completedRate = EventCompletedRates.FirstOrDefault(Function(p) p.EmpID = emp_id)
            If completedRate Is Nothing Then
                completedRate = New comm_EventCompleted
                With completedRate
                    .pkey = Guid.NewGuid
                    .ReportYear = comm_year
                    .ReportMonth = comm_month
                    .EmpID = emp_id
                    .EmpName = emp_name
                    .CompletedRate = 1
                    .CreateDate = DateTime.Now
                    .CreateUser = CurrentUser.instance.LoginInfo.emp_name
                    .UpdateDate = DateTime.Now
                    .UpdateUser = CurrentUser.instance.LoginInfo.emp_name
                    .RecordState = BaseBeauty.enuRecordState.Inserted
                End With
                EventCompletedRates.Add(completedRate)
                btnUpdateCompletedRate.Enabled = True
            End If
            dr.SetCellValue("EventCompleted", completedRate.CompletedRate)
            gr.Cells("EventCompleted").Tag = emp_id
            gr.Update()
        Next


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

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub

    Private Sub grdResult_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdResult.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "EventCompleted"
                Dim empID = e.Cell.Tag
                If e.Cell.Value Is DBNull.Value Then
                    e.Cell.Value = 1
                End If
                If EventCompletedRates IsNot Nothing Then
                    Dim cr = EventCompletedRates.FirstOrDefault(Function(p) p.EmpID = empID)
                    If cr IsNot Nothing Then
                        cr.CompletedRate = e.Cell.Value
                        cr.UpdateDate = DateTime.Now
                        cr.UpdateUser = CurrentUser.instance.LoginInfo.emp_name
                        If cr.RecordState <> BaseBeauty.enuRecordState.Inserted Then
                            cr.RecordState = BaseBeauty.enuRecordState.Modified
                        End If
                    End If
                End If
        End Select
        btnUpdateCompletedRate.Enabled = True
    End Sub

    Private Sub grdResult_KeyUp(sender As Object, e As KeyEventArgs) Handles grdResult.KeyUp
        Select Case e.KeyCode
            Case Keys.Enter
                grdResult.PerformAction(UltraGridAction.ExitEditMode)
        End Select
    End Sub

    Dim pb As frmLoadingData = My.Forms.frmLoadingData
    Private Sub btnUpdateCompletedRate_Click(sender As Object, e As EventArgs) Handles btnUpdateCompletedRate.Click
        grdResult.PerformAction(UltraGridAction.ExitEditMode)
        If Not bwUpdate.IsBusy Then
            pb.ShowLoadingBar()
            bwUpdate.RunWorkerAsync()
        End If
    End Sub

    Private Sub bwUpdate_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdate.DoWork
        Dim rs = CommFactory.UpdateEventCompletedRates(EventCompletedRates)
        e.Result = rs
    End Sub

    Private Sub bwUpdate_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUpdate.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()

                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            btnUpdateCompletedRate.Enabled = False
                            Factory.ShowBalloonTip("活動完成率 更新成功")

                            RaiseEvent OnUpdateEventCompletedRateCompleted()
                        Else
                            MessageBox.Show(rs.message, "更新錯誤", MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub

    Public Event OnUpdateEventCompletedRateCompleted()
End Class
