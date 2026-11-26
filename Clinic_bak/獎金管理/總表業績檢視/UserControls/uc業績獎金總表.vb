Imports BeautyDAL
Imports System.Text

Public Class uc業績獎金總表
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

    Private _criticalItemList1 As List(Of sp_getComm_SummCriticalItemsResult)
    Public Property CriticalItemList1() As List(Of sp_getComm_SummCriticalItemsResult)
        Get
            Return _criticalItemList1
        End Get
        Set(ByVal value As List(Of sp_getComm_SummCriticalItemsResult))
            _criticalItemList1 = value
        End Set
    End Property
    Private _criticalItemList2 As List(Of sp_getComm_SummCriticalItemsResult)
    Public Property CriticalItemList2() As List(Of sp_getComm_SummCriticalItemsResult)
        Get
            Return _criticalItemList2
        End Get
        Set(ByVal value As List(Of sp_getComm_SummCriticalItemsResult))
            _criticalItemList2 = value
        End Set
    End Property

    Private _CashList As List(Of sp_getComm_SummCashResult)
    Public Property CashList() As List(Of sp_getComm_SummCashResult)
        Get
            Return _CashList
        End Get
        Set(ByVal value As List(Of sp_getComm_SummCashResult))
            _CashList = value
        End Set
    End Property
    Private _TransferList As List(Of sp_getComm_SummTransferResult)
    Public Property TransferList() As List(Of sp_getComm_SummTransferResult)
        Get
            Return _TransferList
        End Get
        Set(ByVal value As List(Of sp_getComm_SummTransferResult))
            _TransferList = value
        End Set
    End Property
    Private _SummTransferAmountList As List(Of comm_transfer_amount)
    Public Property SummTransferAmountList() As List(Of comm_transfer_amount)
        Get
            Return _SummTransferAmountList
        End Get
        Set(ByVal value As List(Of comm_transfer_amount))
            _SummTransferAmountList = value
        End Set
    End Property
    
    Private _ManagerList As List(Of comm_manager)
    Public Property ManagerList() As List(Of comm_manager)
        Get
            Return _ManagerList
        End Get
        Set(ByVal value As List(Of comm_manager))
            _ManagerList = value
        End Set
    End Property

    Private _ConsultantList As List(Of comm_consultant)
    Public Property ConsultantList() As List(Of comm_consultant)
        Get
            Return _ConsultantList
        End Get
        Set(ByVal value As List(Of comm_consultant))
            _ConsultantList = value
        End Set
    End Property

    Private _TransferMonth As comm_transfer_month
    Public Property TransferMonth() As comm_transfer_month
        Get
            Return _TransferMonth
        End Get
        Set(ByVal value As comm_transfer_month)
            _TransferMonth = value
        End Set
    End Property

    Private _ConfigList As List(Of comm_config)
    Public Property ConfigList() As List(Of comm_config)
        Get
            Return _ConfigList
        End Get
        Set(ByVal value As List(Of comm_config))
            _ConfigList = value
        End Set
    End Property

    Private _BonusConfigList As List(Of comm_sale_bonus_config)
    Public Property BonusConfigList() As List(Of comm_sale_bonus_config)
        Get
            Return _BonusConfigList
        End Get
        Set(ByVal value As List(Of comm_sale_bonus_config))
            _BonusConfigList = value
        End Set
    End Property


    Private _SaleList As List(Of BeautyDAL.sp_getComm_SummSaleResult)
    Public Property SaleList() As List(Of BeautyDAL.sp_getComm_SummSaleResult)
        Get
            Return _SaleList
        End Get
        Set(ByVal value As List(Of BeautyDAL.sp_getComm_SummSaleResult))
            _SaleList = value
        End Set
    End Property

    Private Sub ucCash_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Function GetBonusPerc(amt As Integer) As Double
        Dim retVal As Double = 0
        Dim idx As Integer = 0
        For Each item In BonusConfigList
            idx += 1
            If idx = 1 AndAlso amt < item.floor_amount Then
                Return 0
            Else
                If amt < item.ceil_amount Then
                    retVal = item.perc
                    Exit For
                ElseIf idx = BonusConfigList.Count Then
                    retVal = item.perc
                    Exit For
                End If
            End If
        Next

        Return retVal / 100
    End Function
    Public Sub LoadData()

        'Dim lst = (From p In SaleList Select p.item_name, p.prod_no, p.prod_name, p.item_type).ToList.Distinct

        dsItems.Rows.Clear()
        dsItems.Rows.SetCount(1)
        Dim gr = grdResult.Rows(0)
        Dim dr As UltraDataRow = gr.ListObject

        Dim percManager As Double = 0
        Dim percConsultant As Double = 0
        Dim qryConfig = ConfigList.Where(Function(p) p.comm_type = "SM").FirstOrDefault
        If qryConfig IsNot Nothing Then
            If Not qryConfig.perc1.HasValue Then
                qryConfig.perc1 = 0
            End If
            Dim dblPerc = qryConfig.perc1 / 100
            percManager = dblPerc
        End If
       
        Dim amt_aft_ord As Integer = SaleList.Where(Function(p) p.amt_aft_ord.HasValue).Select(Function(p) p.amt_aft_ord).ToList.Sum
        Dim amt_aft_item As Integer = SaleList.Where(Function(p) p.amt_aft_item.HasValue).Select(Function(p) p.amt_aft_item).ToList.Sum
        Dim amt_aft_adj As Integer = SaleList.Where(Function(p) p.amt_aft_adj.HasValue).Select(Function(p) p.amt_aft_adj).ToList.Sum
        Dim total_op_adj As Integer = SaleList.Where(Function(p) p.op_adj.HasValue).Select(Function(p) p.op_adj.Value).ToList.Sum
        Dim amt_aft_total As Integer = amt_aft_item + amt_aft_adj + total_op_adj

        Dim amt_aft_tsf As Integer = SaleList.Where(Function(p) p.amt_aft_tsf.HasValue).Select(Function(p) p.amt_aft_tsf).ToList.Sum
        Dim amt_final = amt_aft_total - amt_aft_tsf

        Dim amt_critical_item1 = CriticalItemList1.Where(Function(p) p.amount_aft_item.HasValue).Select(Function(p) p.amount_aft_item).ToList.Sum
        Dim amt_critical_item2 = CriticalItemList2.Where(Function(p) p.amount_aft_item.HasValue).Select(Function(p) p.amount_aft_item).ToList.Sum

        Dim EnableTsfSetting As Boolean = False
        Dim sys_TotalTsf As Integer = 0
        If TransferMonth IsNot Nothing Then
            EnableTsfSetting = TransferMonth.enabled
        End If

        Dim IndTransferList As New List(Of comm_transfer_amount)
        If EnableTsfSetting Then
            If SummTransferAmountList IsNot Nothing AndAlso SummTransferAmountList.Count > 0 Then
                Dim qryTsf = SummTransferAmountList.Where(Function(p) p.comm_type = "總獎金").FirstOrDefault
                If qryTsf IsNot Nothing Then
                    sys_TotalTsf = qryTsf.amount
                End If
                IndTransferList = SummTransferAmountList.Where(Function(p) p.comm_type = "個人獎金").ToList

            End If
            amt_aft_tsf = sys_TotalTsf
            gr.Cells("amt_aft_tsf").Appearance.BackColor = Color.Yellow
            gr.Cells("amt_aft_tsf").ToolTipText = "目前套用轉介總獎金"
        End If

        Dim dt As New DataTable
        dt.Columns.Add(New DataColumn("amt_aft_ord", GetType(Integer)))
        dt.Columns.Add(New DataColumn("amt_aft_item", GetType(Integer)))
        dt.Columns.Add(New DataColumn("amt_aft_tsf", GetType(Integer)))
        dt.Columns.Add(New DataColumn("amt_final", GetType(Integer)))
        dt.Columns.Add(New DataColumn("amt_critical1", GetType(Integer)))
        dt.Columns.Add(New DataColumn("amt_critical2", GetType(Integer)))

        Dim dtr As DataRow = dt.Rows.Add
        dt.TableName = "業績獎金總表"

        dr.SetCellValue("amt_aft_ord", amt_aft_ord)
        dtr("amt_aft_ord") = amt_aft_ord
        dr.SetCellValue("amt_aft_item", amt_aft_total)
        dtr("amt_aft_item") = amt_aft_total
        dr.SetCellValue("amt_aft_tsf", amt_aft_tsf)
        dtr("amt_aft_tsf") = amt_aft_tsf
        dr.SetCellValue("amt_final", amt_final)
        dtr("amt_final") = amt_final
        dr.SetCellValue("amt_critical1", amt_critical_item1)
        dtr("amt_critical1") = amt_critical_item1
        dr.SetCellValue("amt_critical2", amt_critical_item2)
        dtr("amt_critical2") = amt_critical_item2
        gr.Cells("amt_final").ToolTipText = String.Format("公司團績[D]=公司團績[B]-轉介業績[C]={0}-{1}", amt_aft_total.ToString("#,##0"), amt_aft_tsf.ToString("#,##0"))
        ReportFactory.業績獎金總表.dt業績總表 = dt

        Dim dtDetail As New DataTable
        dtDetail.Columns.Add(New DataColumn("position", GetType(String)))
        dtDetail.Columns.Add(New DataColumn("emp_name", GetType(String)))
        dtDetail.Columns.Add(New DataColumn("amt_ind_total", GetType(Integer)))
        dtDetail.Columns.Add(New DataColumn("amt_aft_ord", GetType(Integer)))
        dtDetail.Columns.Add(New DataColumn("amt_aft_item", GetType(Integer)))
        dtDetail.Columns.Add(New DataColumn("amt_aft_adj", GetType(Integer)))
        dtDetail.Columns.Add(New DataColumn("amt_aft", GetType(Integer)))
        dtDetail.Columns.Add(New DataColumn("amt_aft_tsf", GetType(Integer)))
        dtDetail.Columns.Add(New DataColumn("perc_perf", GetType(Double)))
        dtDetail.Columns.Add(New DataColumn("amt_critical1", GetType(Integer)))
        dtDetail.Columns.Add(New DataColumn("amt_critical2", GetType(Integer)))
        dtDetail.Columns.Add(New DataColumn("amt_ind_cash", GetType(Integer)))
        dtDetail.Columns.Add(New DataColumn("amt_ind_tsf", GetType(Integer)))
        dtDetail.Columns.Add(New DataColumn("amt_perf", GetType(Integer)))
        ReportFactory.業績獎金總表.dt業績總表明細 = dtDetail

        '諮詢師
        Dim ConsultList = SaleList.Where(Function(p) p.position = "諮詢師").ToList
        Dim ConsultEmps = (From emp In ConsultList Select emp.emp_id, emp.emp_name).ToList.Distinct
        dr.GetChildRows("諮詢師").Clear()
        dr.GetChildRows("諮詢師").SetCount(ConsultEmps.Count)
        For Each grr In gr.ChildBands("諮詢師").Rows
            Dim drr As UltraDataRow = grr.ListObject
            Dim dc = ConsultEmps(grr.Index)
            Dim emp_id = dc.emp_id
            Dim emp_name = dc.emp_name
            Dim is_manager As Boolean = False
            If ManagerList.Where(Function(p) p.emp_id = emp_id).Any Then
                is_manager = True
            End If
            Dim qryConsultant = ConsultantList.Where(Function(p) p.emp_id = emp_id).FirstOrDefault
            percConsultant = 0
            If qryConsultant IsNot Nothing Then
                percConsultant = qryConsultant.perc / 100
            End If
            amt_aft_ord = ConsultList.Where(Function(p) p.emp_id = emp_id AndAlso p.amt_aft_ord.HasValue).Select(Function(p) p.amt_aft_ord).ToList.Sum
            amt_aft_item = ConsultList.Where(Function(p) p.emp_id = emp_id AndAlso p.amt_aft_item.HasValue).Select(Function(p) p.amt_aft_item).ToList.Sum
            amt_aft_adj = ConsultList.Where(Function(p) p.emp_id = emp_id AndAlso p.amt_aft_adj.HasValue).Select(Function(p) p.amt_aft_adj).ToList.Sum
            Dim op_adj = ConsultList.Where(Function(p) p.emp_id = emp_id AndAlso p.op_adj.HasValue).Select(Function(p) p.op_adj.Value).ToList.Sum
            Dim amt_aft = amt_aft_item + amt_aft_adj + op_adj

            amt_aft_tsf = ConsultList.Where(Function(p) p.emp_id = emp_id AndAlso p.amt_aft_tsf.HasValue).Select(Function(p) p.amt_aft_tsf).ToList.Sum
            If EnableTsfSetting Then
                Dim qryIndTsf = IndTransferList.Where(Function(p) p.emp_id = emp_id).FirstOrDefault
                If qryIndTsf IsNot Nothing Then
                    amt_aft_tsf = qryIndTsf.amount
                    grr.Cells("amt_aft_tsf").Appearance.BackColor = Color.Yellow
                    grr.Cells("amt_aft_tsf").ToolTipText = "目前套用個人轉介獎金"
                End If
            End If

            amt_critical_item1 = CriticalItemList1.Where(Function(p) p.sale_emp_id = emp_id AndAlso p.amount_aft_item.HasValue).Select(Function(p) p.amount_aft_item).ToList.Sum
            amt_critical_item2 = CriticalItemList2.Where(Function(p) p.sale_emp_id = emp_id AndAlso p.amount_aft_item.HasValue).Select(Function(p) p.amount_aft_item).ToList.Sum
            Dim amt_cash = CashList.Where(Function(p) p.emp_id = emp_id AndAlso p.ind_shared_cash.HasValue).Select(Function(p) p.ind_shared_cash).ToList.Sum
            Dim amt_ind_tsf = TransferList.Where(Function(p) p.referral_id = emp_id AndAlso p.amount_referral.HasValue).Select(Function(p) p.amount_referral).ToList.Sum
            If Not amt_cash.HasValue Then
                amt_cash = 0
            End If
            If Not amt_ind_tsf.HasValue Then
                amt_ind_tsf = 0
            End If
            Dim amt_perf = Math.Round(amt_final * percConsultant, 0)
            Dim amt_ind_total = amt_perf + amt_cash + amt_ind_tsf
            grr.Cells("amt_ind_total").ToolTipText = String.Format("業績獎金 + 收現獎金 + 轉介獎金 ={0}+{1}+{2}", amt_perf.ToString("#,##0"), amt_cash.Value.ToString("#,##0"), amt_ind_tsf.Value.ToString("#,##0"))

            If is_manager Then
                grr.Appearance.BackColor = Color.FromArgb(255, 255, 204, 204)
                grr.Cells("emp_name").ToolTipText = "此員工包含 [經理] 職稱"
            End If

            drr.SetCellValue("amt_ind_total", amt_ind_total)
            drr.SetCellValue("emp_name", emp_name)
            drr.SetCellValue("amt_aft_ord", amt_aft_ord)
            drr.SetCellValue("amt_aft_item", amt_aft_item)
            drr.SetCellValue("amt_aft_adj", amt_aft_adj + op_adj)
            grr.Cells("amt_aft_adj").ToolTipText = String.Format("調整認列 + 手術調整 = {0} + {1}", amt_aft_adj, op_adj)

            drr.SetCellValue("amt_aft", amt_aft)
            drr.SetCellValue("amt_aft_tsf", amt_aft_tsf)
            drr.SetCellValue("perc_perf", percConsultant)
            drr.SetCellValue("amt_critical1", amt_critical_item1)
            drr.SetCellValue("amt_critical2", amt_critical_item2)
            drr.SetCellValue("amt_ind_cash", amt_cash)
            drr.SetCellValue("amt_ind_tsf", amt_ind_tsf)
            drr.SetCellValue("amt_perf", amt_perf)

            dtr = dtDetail.Rows.Add
            dtr("position") = "諮詢師"
            dtr("amt_ind_total") = amt_ind_total
            dtr("emp_name") = emp_name
            dtr("amt_aft_ord") = amt_aft_ord
            dtr("amt_aft_item") = amt_aft_item
            dtr("amt_aft_adj") = amt_aft_adj + op_adj
            dtr("amt_aft") = amt_aft
            dtr("amt_aft_tsf") = amt_aft_tsf
            dtr("perc_perf") = percConsultant
            dtr("amt_critical1") = amt_critical_item1
            dtr("amt_critical2") = amt_critical_item2
            dtr("amt_ind_cash") = amt_cash
            dtr("amt_ind_tsf") = amt_ind_tsf
            dtr("amt_perf") = amt_perf



            grr.Cells("emp_name").Tag = emp_id
            grr.Cells("amt_ind_cash").Tag = emp_id
            grr.Cells("amt_ind_tsf").Tag = emp_id
            grr.Cells("amt_perf").ToolTipText = String.Format("公司團績[D] X 團績% = {0} X {1}%", amt_final, Math.Round(percConsultant * 100, 2))


            Dim itemList = ConsultList.Where(Function(p) p.emp_id = emp_id).OrderBy(Function(p) p.payment_date).ToList
            drr.GetChildRows("item1").Clear()
            drr.GetChildRows("item1").SetCount(itemList.Count)

            For Each grr1 In grr.ChildBands("item1").Rows
                Dim drr1 As UltraDataRow = grr1.ListObject
                Dim dc1 = itemList(grr1.Index)
                grr1.Tag = dc1
                drr1.Tag = dc1
                With dc1
                    If .payment_date.HasValue Then
                        drr1.SetCellValue("payment_date", .payment_date.Value.ToString("yyyy年MM月dd日"))
                    End If
                    drr1.SetCellValue("order_num", .order_num)
                    drr1.SetCellValue("cust_name", .cust_name)
                    drr1.SetCellValue("ord_sale", .ord_sale)
                    drr1.SetCellValue("payment", .payment)
                    drr1.SetCellValue("prod_no", .heal_detail_no)
                    drr1.SetCellValue("prod_name", .full_name)
                    drr1.SetCellValue("shared_payment", .shared_payment)
                    drr1.SetCellValue("perc_ord", .perc_ord)
                    drr1.SetCellValue("amt_aft_ord", .amt_aft_ord)
                    drr1.SetCellValue("perc_item", .perc_item)
                    drr1.SetCellValue("amt_aft_item", .amt_aft_item)
                    If Not .amt_aft_adj.HasValue Then
                        .amt_aft_adj = 0
                    End If
                    If Not .perc_adj.HasValue Then
                        .perc_adj = 0
                    End If
                    drr1.SetCellValue("amt_aft_adj", .amt_aft_adj)
                    drr1.SetCellValue("perc_adj", .perc_adj)

                    If Not .op_adj.HasValue Then
                        .op_adj = 0
                    End If
                    If Not .perc_op_adj.HasValue Then
                        .perc_op_adj = 0
                    End If
                    drr1.SetCellValue("op_adj", .op_adj)
                    drr1.SetCellValue("perc_op_adj", .perc_op_adj)

                    drr1.SetCellValue("amt_aft", .amt_aft_item + .amt_aft_adj + .op_adj)

                    drr1.SetCellValue("perc_tsf", .perc_tsf)
                    drr1.SetCellValue("amt_aft_tsf", .amt_aft_tsf)
                    drr1.SetCellValue("referral_name", .referral_name)
                End With


                grr1.Update()
            Next
            grr.Update()
            grr.ChildBands("item1").Band.Columns(0).SortIndicator = SortIndicator.Ascending
        Next


        '醫美師
        Dim BeautyList = SaleList.Where(Function(p) p.position = "醫美師").ToList
        Dim BeautyEmps = (From emp In BeautyList Select emp.emp_id, emp.emp_name).ToList.Distinct
        dr.GetChildRows("醫美師").Clear()
        dr.GetChildRows("醫美師").SetCount(BeautyEmps.Count)
        For Each grr In gr.ChildBands("醫美師").Rows
            Dim drr As UltraDataRow = grr.ListObject
            Dim dc = BeautyEmps(grr.Index)
            Dim emp_id = dc.emp_id
            Dim emp_name = dc.emp_name
            amt_aft_ord = BeautyList.Where(Function(p) p.emp_id = emp_id AndAlso p.amt_aft_ord.HasValue).Select(Function(p) p.amt_aft_ord).ToList.Sum
            amt_aft_item = BeautyList.Where(Function(p) p.emp_id = emp_id AndAlso p.amt_aft_item.HasValue).Select(Function(p) p.amt_aft_item).ToList.Sum
            amt_aft_adj = BeautyList.Where(Function(p) p.emp_id = emp_id AndAlso p.amt_aft_adj.HasValue).Select(Function(p) p.amt_aft_adj).ToList.Sum
            Dim op_adj = BeautyList.Where(Function(p) p.emp_id = emp_id AndAlso p.op_adj.HasValue).Select(Function(p) p.op_adj).ToList.Sum
            Dim amt_aft = amt_aft_item + amt_aft_adj + op_adj

            amt_aft_tsf = BeautyList.Where(Function(p) p.emp_id = emp_id AndAlso p.amt_aft_tsf.HasValue).Select(Function(p) p.amt_aft_tsf).ToList.Sum

            amt_critical_item1 = CriticalItemList1.Where(Function(p) p.sale_emp_id = emp_id AndAlso p.amount_aft_item.HasValue).Select(Function(p) p.amount_aft_item).ToList.Sum
            amt_critical_item2 = CriticalItemList2.Where(Function(p) p.sale_emp_id = emp_id AndAlso p.amount_aft_item.HasValue).Select(Function(p) p.amount_aft_item).ToList.Sum

            Dim amt_cash = CashList.Where(Function(p) p.emp_id = emp_id AndAlso p.ind_shared_cash.HasValue).Select(Function(p) p.ind_shared_cash).ToList.Sum
            Dim amt_ind_tsf = TransferList.Where(Function(p) p.referral_id = emp_id AndAlso p.amount_referral.HasValue).Select(Function(p) p.amount_referral).ToList.Sum
            If EnableTsfSetting Then
                Dim qryIndTsf = IndTransferList.Where(Function(p) p.emp_id = emp_id).FirstOrDefault
                If qryIndTsf IsNot Nothing Then
                    amt_aft_tsf = qryIndTsf.amount
                    grr.Cells("amt_aft_tsf").Appearance.BackColor = Color.Yellow
                    grr.Cells("amt_aft_tsf").ToolTipText = "目前套用個人轉介獎金"
                End If
            End If


            If Not amt_cash.HasValue Then
                amt_cash = 0
            End If
            If Not amt_ind_tsf.HasValue Then
                amt_ind_tsf = 0
            End If

            Dim perc_perf = GetBonusPerc(amt_aft_total)
            Dim amt_perf = Math.Round(perc_perf * amt_aft_total, 0)

            Dim amt_ind_total = amt_perf + amt_cash + amt_ind_tsf
            drr.SetCellValue("amt_ind_total", amt_ind_total)
            drr.SetCellValue("emp_name", emp_name)
            drr.SetCellValue("amt_aft_ord", amt_aft_ord)
            drr.SetCellValue("amt_aft_item", amt_aft_item)
            drr.SetCellValue("amt_aft_adj", amt_aft_adj + op_adj)
            grr.Cells("amt_aft_adj").ToolTipText = String.Format("調整認列 + 手術調整 = {0} + {1}", amt_aft_adj, op_adj)

            drr.SetCellValue("amt_aft", amt_aft)
            drr.SetCellValue("amt_aft_tsf", amt_aft_tsf)
            drr.SetCellValue("amt_critical1", amt_critical_item1)
            drr.SetCellValue("amt_critical2", amt_critical_item2)
            drr.SetCellValue("amt_ind_cash", amt_cash)
            drr.SetCellValue("amt_ind_tsf", amt_ind_tsf)
            drr.SetCellValue("perc_perf", perc_perf)
            drr.SetCellValue("amt_perf", amt_perf)

            dtr = dtDetail.Rows.Add
            dtr("position") = "醫美師"
            dtr("amt_ind_total") = amt_ind_total
            dtr("emp_name") = emp_name
            dtr("amt_aft_ord") = amt_aft_ord
            dtr("amt_aft_item") = amt_aft_item
            dtr("amt_aft_adj") = amt_aft_adj + op_adj
            dtr("amt_aft") = amt_aft
            dtr("amt_aft_tsf") = amt_aft_tsf
            dtr("perc_perf") = percConsultant
            dtr("amt_critical1") = amt_critical_item1
            dtr("amt_critical2") = amt_critical_item2
            dtr("amt_ind_cash") = amt_cash
            dtr("amt_ind_tsf") = amt_ind_tsf
            dtr("amt_perf") = amt_perf

            grr.Cells("amt_ind_total").ToolTipText = String.Format("業績獎金 + 收現獎金 + 轉介獎金 ={0}+{1}+{2}", amt_perf.ToString("#,##0"), amt_cash.Value.ToString("#,##0"), amt_ind_tsf.Value.ToString("#,##0"))
            grr.Cells("emp_name").Tag = emp_id
            grr.Cells("amt_ind_cash").Tag = emp_id
            grr.Cells("amt_ind_tsf").Tag = emp_id
            Dim strPercTable As New StringBuilder
            strPercTable.Append("團績(起) 至 團績(迄), %")
            For Each item In BonusConfigList
                strPercTable.Append(String.Format(vbCrLf & "{0} 至 {1}, {2}%", IIf(item.floor_amount = 0, "     ~    ", item.floor_amount.Value.ToString("#,##0").PadLeft(10, " ")), If(item.ceil_amount = 0, "     ~    ", item.ceil_amount.Value.ToString("#,##0").PadLeft(10, " ")), item.perc))
            Next
            grr.Cells("perc_perf").ToolTipText = strPercTable.ToString()
            grr.Cells("amt_perf").ToolTipText = String.Format("打折後業績 X 團績% = {0} X {1}%", amt_aft_total.ToString("#,##0"), Math.Round((perc_perf * 100), 2))

            Dim itemList = BeautyList.Where(Function(p) p.emp_id = emp_id).OrderBy(Function(p) p.payment).ToList
            drr.GetChildRows("item2").Clear()
            drr.GetChildRows("item2").SetCount(itemList.Count)

            For Each grr1 In grr.ChildBands("item2").Rows
                Dim drr1 As UltraDataRow = grr1.ListObject
                Dim dc1 = itemList(grr1.Index)
                grr1.Tag = dc1
                drr1.Tag = dc1
                With dc1
                    If .payment_date.HasValue Then
                        drr1.SetCellValue("payment_date", .payment_date.Value.ToString("yyyy年MM月dd日"))
                    End If
                    drr1.SetCellValue("order_num", .order_num)
                    drr1.SetCellValue("cust_name", .cust_name)
                    drr1.SetCellValue("ord_sale", .ord_sale)
                    drr1.SetCellValue("payment", .payment)
                    drr1.SetCellValue("prod_no", .heal_detail_no)
                    drr1.SetCellValue("prod_name", .full_name)
                    drr1.SetCellValue("shared_payment", .shared_payment)
                    drr1.SetCellValue("perc_ord", .perc_ord)
                    drr1.SetCellValue("amt_aft_ord", .amt_aft_ord)
                    drr1.SetCellValue("perc_item", .perc_item)
                    drr1.SetCellValue("amt_aft_item", .amt_aft_item)

                    If Not .amt_aft_adj.HasValue Then
                        .amt_aft_adj = 0
                    End If
                    If Not .perc_adj.HasValue Then
                        .perc_adj = 0
                    End If
                    drr1.SetCellValue("perc_adj", .perc_adj.Value)
                    drr1.SetCellValue("amt_aft_adj", .amt_aft_adj)

                    If Not .op_adj.HasValue Then
                        .op_adj = 0
                    End If
                    If Not .perc_op_adj.HasValue Then
                        .perc_op_adj = 0
                    End If
                    drr1.SetCellValue("op_adj", .op_adj)
                    drr1.SetCellValue("perc_op_adj", .perc_op_adj)

                    drr1.SetCellValue("amt_aft", .amt_aft_item + .amt_aft_adj + .op_adj)

                    drr1.SetCellValue("perc_tsf", .perc_tsf)
                    drr1.SetCellValue("amt_aft_tsf", .amt_aft_tsf)
                    drr1.SetCellValue("referral_name", .referral_name)
                End With
                grr1.Update()
            Next
            grr.Update()
            grr.ChildBands("item2").Band.Columns(0).SortIndicator = SortIndicator.Ascending
        Next

        '經理
        dr.GetChildRows("經理").Clear()
        dr.GetChildRows("經理").SetCount(ManagerList.Count)
        For Each grr In gr.ChildBands("經理").Rows
            Dim drr As UltraDataRow = grr.ListObject
            Dim dc As comm_manager = ManagerList(grr.Index)
            grr.Tag = dc
            drr.Tag = dc
            drr.SetCellValue("emp_name", dc.emp_name)
            drr.SetCellValue("perc_perf", percManager)
            Dim amt_perf = Math.Round(amt_final * percManager, 0)
            drr.SetCellValue("amt_perf", amt_perf)
            grr.Cells("amt_perf").ToolTipText = String.Format("公司團績[D] X 團績% = {0} X {1}%", amt_final, Math.Round(percManager * 100, 2))
            drr.SetCellValue("amt_ind_total", amt_perf)
            grr.Update()

            dtr = dtDetail.Rows.Add
            dtr("position") = "經理"
            dtr("emp_name") = dc.emp_name
            dtr("perc_perf") = percManager
            dtr("amt_perf") = amt_perf
            dtr("amt_ind_total") = amt_perf
        Next

        gr.Update()
        gr.Expanded = True

    End Sub

    Private Sub grdResult_AfterSortChange(sender As Object, e As BandEventArgs) Handles grdResult.AfterSortChange
        Select Case e.Band.Key
            Case "Item1", "Item2"
                'For Each col In e.Band.SortedColumns
                '    Dim dv = ReportFactory.業績獎金總表.dt業績總表明細.AsDataView
                '    Select Case e.Band.SortedColumns(0).SortIndicator
                '        Case SortIndicator.Descending
                '            dv.Sort = col.ToString() & " DESC"
                '        Case Else
                '            dv.Sort = col.ToString()
                '    End Select
                '    ReportFactory.業績獎金總表.dt業績總表明細 = dv.ToTable()
                'Next
        End Select
        
    End Sub

    Private Sub grdResult_DoubleClickCell(sender As Object, e As DoubleClickCellEventArgs) Handles grdResult.DoubleClickCell
        Select Case e.Cell.Row.Band.Key
            Case "諮詢師", "醫美師"
                Select Case e.Cell.Column.Key
                    Case "emp_name", "amt_ind_cash", "amt_ind_tsf"
                        Dim svrdate = Factory.ServerDateTime
                        Dim emp_id As String = e.Cell.Tag
                        Dim frm As New frmCommViewer
                        frm.init_emp_id = emp_id
                        frm.init_YrMon = String.Format("{0}{1}", Yr.ToString().PadLeft(4, "0"), Mon.ToString.PadLeft(2, "0"))
                        Select Case e.Cell.Column.Key
                            Case "amt_ind_cash"
                                frm.init_tab = 0
                            Case "amt_ind_tsf"
                                frm.init_tab = 1
                            Case Else
                                frm.init_tab = 2
                        End Select
                        frm.init_run = True
                        frm.ShowDialog(Me)
                End Select
        End Select
        
    End Sub

    Private Sub grdResult_DoubleClickRow(sender As Object, e As DoubleClickRowEventArgs) Handles grdResult.DoubleClickRow
        If grdResult.ActiveCell IsNot Nothing Then
            Select Case grdResult.ActiveCell.Column.Key
                Case "emp_name", "amt_ind_cash", "amt_ind_tsf"
                Case Else
                    e.Row.Expanded = Not e.Row.Expanded
            End Select
        End If
    End Sub

    Private Sub grdResult_MouseEnter(sender As Object, e As EventArgs) Handles grdResult.MouseEnter

    End Sub

    Private Sub grdResult_MouseEnterElement(sender As Object, e As Infragistics.Win.UIElementEventArgs) Handles grdResult.MouseEnterElement
    End Sub

    Private Sub grdResult_MouseLeaveElement(sender As Object, e As Infragistics.Win.UIElementEventArgs) Handles grdResult.MouseLeaveElement

    End Sub
End Class
