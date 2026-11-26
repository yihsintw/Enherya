Imports BeautyDAL
Imports System.ComponentModel
Imports System.Text

Public Class uc業績獎金總表_v2

#Region "Properties"
    Dim reportDate As Date
    Dim bonusMinusPlusStartDate As New Date(2021, 9, 1)

    Public Property DocTorActualExpenseList As List(Of sp_GetDoctorActualExpenseResult)

    Private _pComm As BeautyBase.Commission.Base.PersonalCommission

    Public Property ParentControl As frm總表業績檢視
    Public Property ManagerFrequenterWeigh As Double?
    Public Property ManagerReferralRate As Double?

    Private _Yr As Integer
    Public Property comm_year() As Integer
        Get
            Return _Yr
        End Get
        Set(ByVal value As Integer)
            _Yr = value
        End Set
    End Property
    Private _Mon As Integer
    Public Property comm_month() As Integer
        Get
            Return _Mon
        End Get
        Set(ByVal value As Integer)
            _Mon = value
        End Set
    End Property
    Private _ManagerBonusList As List(Of comm_group_manager)
    Public Property ManagerBonusList() As List(Of comm_group_manager)
        Get
            Return _ManagerBonusList
        End Get
        Set(ByVal value As List(Of comm_group_manager))
            _ManagerBonusList = value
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

    Private _PractitionerRatios As List(Of comm_group_practitioner)
    Public Property PractitionerRatios() As List(Of comm_group_practitioner)
        Get
            Return _PractitionerRatios
        End Get
        Set(ByVal value As List(Of comm_group_practitioner))
            _PractitionerRatios = value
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

    Private _SummTranserUpdate As List(Of sp_getComm_SummSaleResult)
    Public Property SummTransferList() As List(Of sp_getComm_SummSaleResult)
        Get
            Return _SummTranserUpdate
        End Get
        Set(ByVal value As List(Of sp_getComm_SummSaleResult))
            _SummTranserUpdate = value
        End Set
    End Property
    Private _Groups As List(Of comm_group)
    Public Property Groups() As List(Of comm_group)
        Get
            Return _Groups
        End Get
        Set(ByVal value As List(Of comm_group))
            _Groups = value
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

    Public Property AnesthesiaCostList As List(Of sp_GetCommAnesthesiaCostResult)

    Private _clinicMembers As List(Of comm_group_special_member)
    Public Property ClinicMembers() As List(Of comm_group_special_member)
        Get
            Return _clinicMembers
        End Get
        Set(ByVal value As List(Of comm_group_special_member))
            _clinicMembers = value
        End Set
    End Property
    Private _TransferOrders As List(Of comm_transfer_order)
    Public Property TransferOrders() As List(Of comm_transfer_order)
        Get
            Return _TransferOrders
        End Get
        Set(ByVal value As List(Of comm_transfer_order))
            _TransferOrders = value
        End Set
    End Property
    Private _OperationAdjustAmount As List(Of comm_operation_adjust_amount)
    Public Property OperationAdjustAmount() As List(Of comm_operation_adjust_amount)
        Get
            Return _OperationAdjustAmount
        End Get
        Set(ByVal value As List(Of comm_operation_adjust_amount))
            _OperationAdjustAmount = value
        End Set
    End Property

    Public Property PractitionerServiceList As List(Of sp_Stat_PractitionerServiceResult)

    Public Property ReferralBonusList As List(Of sp_GetReferralBonusListResult)

    Public Property EventCompletedRates As List(Of comm_EventCompleted)

    Public Property RecordItemList As List(Of sp_GetRecordItemsResult)
#End Region

    Private Sub ucCash_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        InitLoad()
    End Sub

    Sub InitLoad()
        lblSummHeader.Text = String.Format("{0}月 業績獎金總表", comm_month)

        If Emp.Permission("DoctorBaseCost", Emp.enuPermissionType.enable_access, False, Nothing) Then
            btnDoctorBaseCost.Visible = True
        Else
            btnDoctorBaseCost.Visible = False
        End If

        Dim svrDate = Factory.ServerDateTime
        Dim currentYear = svrDate.Year
        Dim currentMonth = svrDate.Month
        Dim currentDay = svrDate.Day
        Dim preYear = svrDate.AddMonths(-1).Year
        Dim preMonth = svrDate.AddMonths(-1).Month
        If (currentYear = comm_year AndAlso currentMonth = comm_month) OrElse
            (preYear = comm_year AndAlso preMonth = comm_month AndAlso currentDay < 20) Then
            btnDoctorBaseCost.Enabled = True
        Else
            btnDoctorBaseCost.Enabled = False
        End If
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

    Function GetNetPerf(emp_id As String) As Integer
        Dim retVal As Integer = 0
        Dim lst = SaleList.Where(Function(p) p.emp_id = emp_id)
        Dim amt_aft_item = lst.Sum(Function(p) p.amt_aft_item)
        Dim amt_aft_adj = lst.Sum(Function(p) p.amt_aft_adj)
        Dim transfer_amount = SummaryTransfer.Where(Function(p) p.emp_id = emp_id).Sum(Function(p) p.referral_amount_update)
        Dim op_adj = OperationAdjustAmount.Where(Function(p) p.emp_id = emp_id).Sum(Function(p) p.op_adj_amount)

        Dim indAnesthesia = AnesthesiaCostList.Where(Function(p) p.emp_id = emp_id).ToList()
        Dim anesthesia = indAnesthesia.Sum(Function(p) p.cost_aft_item)

        'Dim anesthesia = SaleList.Where(Function(p) p.emp_id = emp_id).Sum(Function(p) p.AdjustAnesthesiaCost)

        retVal = amt_aft_item + amt_aft_adj - transfer_amount + op_adj - anesthesia
        'retVal = amt_aft_item + amt_aft_adj - transfer_amount + op_adj

        Return retVal
    End Function

    Function Get成員總業績(emp_id As String) As Integer
        Dim retVal As Integer = 0
        Dim lst = SaleList.Where(Function(p) p.emp_id = emp_id)
        Dim 新客折後業績 = lst.Where(Function(f) f.IsNewCust.Value = True).Sum(Function(p) p.amt_aft_item + p.amt_aft_adj).Value
        Dim 舊客折後業績 = lst.Where(Function(f) f.IsNewCust.Value = False).Sum(Function(p) p.amt_aft_item + p.amt_aft_adj).Value

        'Dim anesDet = AnesthesiaCostList.Where(Function(p) p.emp_id = emp_id).ToList()
        'Dim 新客折後麻醉成本 = anesDet.Where(Function(f) f.is_new_cust_order.Value = True).Sum(Function(p) p.cost_aft_item).Value
        'Dim 舊客折後麻醉成本 = anesDet.Where(Function(f) f.is_new_cust_order.Value = False).Sum(Function(p) p.cost_aft_item).Value

        Dim 新客折後麻醉成本 = lst.Where(Function(f) f.IsNewCust.Value = True).Sum(Function(p) p.AdjustAnesthesiaCost).Value
        Dim 舊客折後麻醉成本 = lst.Where(Function(f) f.IsNewCust.Value = False).Sum(Function(p) p.AdjustAnesthesiaCost).Value


        Dim amt_aft_adj = lst.Sum(Function(p) p.amt_aft_adj)
        Dim transfer_amount = SummaryTransfer.Where(Function(p) p.emp_id = emp_id).Sum(Function(p) p.referral_amount_update)
        Dim op_adj = OperationAdjustAmount.Where(Function(p) p.emp_id = emp_id).Sum(Function(p) p.op_adj_amount)
        If Not ManagerFrequenterWeigh.HasValue Then
            ManagerFrequenterWeigh = 1
        End If
        If Not ManagerReferralRate.HasValue Then
            ManagerReferralRate = 1
        End If

        retVal = (新客折後業績 - 新客折後麻醉成本) + Math.Round((舊客折後業績 - 舊客折後麻醉成本) * ManagerFrequenterWeigh.Value, 0) - Math.Round(ManagerReferralRate.Value * transfer_amount, 0)
        Return retVal
    End Function

    Function Get不打折業績() As Integer
        Dim total_perf As Integer = 0
        For i As Integer = 0 To ClinicMembers.Count - 1
            Dim dc As comm_group_special_member = ClinicMembers(i)
            Dim empId = dc.emp_id
            Dim shared_payment = SaleList.Where(Function(p) p.emp_id = empId).Sum(Function(p) p.amt_aft_ord)
            total_perf += shared_payment
        Next
        Return total_perf
    End Function

    Function Get診所淨業績() As Integer
        Dim totalNetPerf As Integer = 0
        For i As Integer = 0 To ClinicMembers.Count - 1
            Dim dc As comm_group_special_member = ClinicMembers(i)
            Dim empId = dc.emp_id
            Dim netPerf = GetNetPerf(empId)
            totalNetPerf += netPerf
        Next
        Return totalNetPerf
    End Function

    Function Get醫師基本費用() As Integer
        Dim retVal As Integer = 0
        retVal = DocTorActualExpenseList.Sum(Function(p) p.OverExpenseShared)
        Return retVal
    End Function

    Function Get診所總業績() As Integer
        Dim totalNetPerf As Integer = 0
        For i As Integer = 0 To ClinicMembers.Count - 1
            Dim dc As comm_group_special_member = ClinicMembers(i)
            Dim empId = dc.emp_id
            Dim netPerf = Get成員總業績(empId)
            totalNetPerf += netPerf
        Next
        Return totalNetPerf
    End Function

    Function GetManagerBonus(不打折業績 As Integer) As comm_group_manager
        Dim bonus As Integer = 0
        Dim MBs = ManagerBonusList.OrderBy(Function(p) p.amount_level).OrderBy(Function(p) p.operator).ToList
        Dim retVal As comm_group_manager = Nothing
        For j As Integer = 0 To MBs.Count - 1
            Dim prev_MB As comm_group_manager = Nothing
            Dim MB As New comm_group_manager
            Factory.CopyClass(MBs(j), MB)
            Dim ratio = MB.ratio / 100
            If j > 0 Then
                prev_MB = MBs(j - 1)
            End If
            Dim op = MB.operator
            Dim amount_level = MB.amount_level * 10000
            Dim prev_amount_level As Integer? = Nothing
            Dim prev_preset_amount As Integer? = Nothing
            If prev_MB IsNot Nothing Then
                prev_amount_level = prev_MB.amount_level * 10000
                prev_preset_amount = prev_MB.preset_amount * 10000
            End If
            Dim preset_amount As Integer = MB.preset_amount * 10000
            Select Case op
                Case "未達"
                    If 不打折業績 < amount_level Then
                        If prev_MB Is Nothing Then
                            bonus = preset_amount + 不打折業績 * ratio
                        Else
                            If Not prev_amount_level.HasValue Then
                                prev_amount_level = prev_MB.amount_level * 10000
                            End If
                            If Not prev_preset_amount.HasValue Then
                                prev_preset_amount = prev_MB.preset_amount * 10000
                            End If
                            bonus = preset_amount + (不打折業績 - prev_amount_level) * ratio
                        End If
                        MB.bonus = bonus
                        MB.amt_aft_ord = 不打折業績
                        retVal = MB
                        Exit For
                    End If
                Case "超過"
                    If 不打折業績 >= amount_level Then
                        bonus = preset_amount + (不打折業績 - amount_level) * ratio
                        MB.bonus = bonus
                        retVal = MB
                        Exit For
                    End If
            End Select
        Next
        Return retVal
    End Function

    Function Get諮詢師比例Bonus(TotalNetPerf As Integer) As comm_group_number_ratio
        Dim bonus As Integer = 0
        Dim GRs = GroupRatios.OrderBy(Function(p) p.amount_level).OrderBy(Function(p) p.operator).ToList
        Dim retVal As New comm_group_number_ratio
        For j As Integer = 0 To GRs.Count - 1
            Dim prev_GR As comm_group_number_ratio = Nothing
            Dim GR As comm_group_number_ratio = GRs(j)
            GR.TotalNetPerf = TotalNetPerf
            Dim ratio = GR.ratio / 100
            If j > 0 Then
                prev_GR = GRs(j - 1)
            End If
            Dim op = GR.operator
            Dim amount_level = GR.amount_level * 10000
            Select Case op
                Case "未達"
                    If TotalNetPerf < amount_level Then
                        bonus = TotalNetPerf * ratio
                        GR.bonus = bonus
                        retVal = GetNewGroupNumberRatio(GR)
                        Exit For
                    End If
                Case "超過"
                    If TotalNetPerf >= amount_level Then
                        bonus = TotalNetPerf * ratio
                        GR.bonus = bonus
                        retVal = GetNewGroupNumberRatio(GR)
                        Exit For
                    End If
            End Select
        Next

        Return retVal
    End Function

    Function Get醫美師比例Bonus(NetPerformance As Integer) As comm_group_practitioner
        Dim bonus As Integer = 0
        Dim PRs = PractitionerRatios.OrderBy(Function(p) p.amount_level).OrderBy(Function(p) p.operator).ToList
        Dim retVal As New comm_group_practitioner
        For j As Integer = 0 To PRs.Count - 1
            Dim PR As comm_group_practitioner = PRs(j)
            PR.NetPerformance = NetPerformance
            Dim ratio = PR.ratio / 100
            Dim op = PR.operator
            Dim amount_level = PR.amount_level * 10000
            Select Case op
                Case "未達"
                    If NetPerformance < amount_level Then
                        bonus = NetPerformance * ratio
                        PR.bonus = bonus
                        retVal = GetNewGroupPractitioner(PR)
                        Exit For
                    End If
                Case "超過"
                    If NetPerformance >= amount_level Then
                        bonus = NetPerformance * ratio
                        PR.bonus = bonus
                        retVal = GetNewGroupPractitioner(PR)
                        Exit For
                    End If
            End Select
        Next

        Return retVal
    End Function

    Function GetNewGroupNumberRatio(sender As comm_group_number_ratio) As comm_group_number_ratio
        Dim retval As New comm_group_number_ratio
        With retval
            .pkey_ratio = sender.pkey_ratio
            .group_num = sender.group_num
            .operator = sender.operator
            .ratio = sender.ratio
            .TotalNetPerf = sender.TotalNetPerf
            .amount_level = sender.amount_level
            .bonus = sender.bonus
        End With
        Return retval
    End Function

    Function GetNewGroupPractitioner(sender As comm_group_practitioner) As comm_group_practitioner
        Dim retval As New comm_group_practitioner
        With retval
            .pkey_practitioner = sender.pkey_practitioner
            .operator = sender.operator
            .ratio = sender.ratio
            .amount_level = sender.amount_level
            .NetPerformance = sender.NetPerformance
            .bonus = sender.bonus
        End With
        Return retval
    End Function

    Private _group_members As List(Of comm_group_member)
    Public Property GroupMembers() As List(Of comm_group_member)
        Get
            Return _group_members
        End Get
        Set(ByVal value As List(Of comm_group_member))
            _group_members = value
        End Set
    End Property

    Private _GroupRatios As List(Of comm_group_number_ratio)
    Public Property GroupRatios() As List(Of comm_group_number_ratio)
        Get
            Return _GroupRatios
        End Get
        Set(ByVal value As List(Of comm_group_number_ratio))
            _GroupRatios = value
        End Set
    End Property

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

                    Dim shared_payment = detailList.Where(Function(p) p.shared_payment.HasValue).Select(Function(p) p.shared_payment).ToList.Sum
                    newObj.shared_payment = shared_payment

                    Dim amt_aft_ord = detailList.Where(Function(p) p.amt_aft_ord.HasValue).Select(Function(p) p.amt_aft_ord).ToList.Sum
                    newObj.amt_aft_ord = amt_aft_ord

                    Dim amt_aft_tsf = detailList.Where(Function(p) p.amt_aft_tsf.HasValue).Select(Function(p) p.amt_aft_tsf).ToList.Sum
                    newObj.amt_aft_tsf = amt_aft_tsf
                    'Dim referral_amount_update = detailList.Select(Function(p) p.referral_amount_update).ToList.Sum
                    Dim ref_ords = TransferOrders.Where(Function(p) p.payment_date = .payment_date AndAlso p.order_num = .order_num AndAlso p.emp_id = .emp_id).ToList
                    If ref_ords.Count > 0 Then
                        newObj.referral_amount_update = ref_ords.Sum(Function(p) p.amount)
                    Else
                        newObj.referral_amount_update = amt_aft_tsf
                    End If
                End With
            Catch ex As Exception

            End Try

        Next
    End Sub

    Public Sub LoadData()
        reportDate = New Date(comm_year, comm_month, 15)

        Dim collPerformances As New List(Of CompanySummaryPerformance)
        Dim dt As New BeautyBase.ReportDataSet.業績總表DataTable
        BeautyBase.ReportFactory.業績獎金總表.dt業績總表 = dt

        dsItems.Rows.Clear()
        dsItems.Rows.SetCount(1)
        Dim gr = grdResult.Rows(0)
        Dim dr As UltraDataRow = gr.ListObject
        dr.SetCellValue("comm_yr", comm_year)
        dr.SetCellValue("comm_month", comm_month)
        dr.SetCellValue("title", "業績獎金總表")
        Dim lst = SaleList.Where(Function(p) ClinicMembers.Select(Function(pp) pp.emp_id).ToList().Contains(p.emp_id)).ToList()
        Dim position As String = ""

        UpdateSummTransfer()

        position = "經理"
        Dim managers = ClinicMembers.Where(Function(p) p.position = position).ToList
        dr.GetChildRows(position).Clear()
        dr.GetChildRows(position).SetCount(managers.Count)
        Dim 不打折業績 = Get不打折業績()
        Dim 診所淨業績 = Get診所淨業績()
        Dim 診所總業績 = Get診所總業績()
        Dim 診所總業績Ori = 診所總業績
        Dim 醫師基本費用 = Math.Abs(Get醫師基本費用())
        If 診所總業績 > 醫師基本費用 Then
            診所總業績 = 診所總業績 - 醫師基本費用
        Else
            診所總業績 = 0
        End If

        For i As Integer = 0 To managers.Count - 1
            Dim grr = gr.ChildBands(position).Rows(i)
            Dim drr As UltraDataRow = grr.ListObject
            Dim dc = managers(i)
            Dim emp_id = dc.emp_id

            grr.Tag = dc
            drr.Tag = dc
            drr.SetCellValue("position", dc.position)

            drr.SetCellValue("emp_name", dc.emp_name)
            Dim net_perf = GetNetPerf(dc.emp_id)
            drr.SetCellValue("net_perf", net_perf)

            If net_perf > 0 Then
                grr.Cells("net_perf").Appearance.FontData.Underline = Infragistics.Win.DefaultableBoolean.True
                grr.Cells("net_perf").Appearance.Cursor = Cursors.Hand
            End If
            'drr.SetCellValue("total_perf", 不打折業績)
            'drr.SetCellValue("total_perf", 診所淨業績)
            drr.SetCellValue("total_perf", 診所總業績Ori)
            drr.SetCellValue("total_perf_adj", 診所總業績)
            grr.Cells("total_perf_adj").ToolTipText = String.Format("調整後診所淨業績({0}) = 診所淨業績({1}) - 醫生基本費用({2})", 診所總業績.ToString("#,##0"), 診所總業績Ori.ToString("#,##0"), 醫師基本費用.ToString("#,##0"))

            If Emp.Permission("SummNetPerf", Emp.enuPermissionType.enable_access) Then
                grr.Cells("total_perf").Appearance.FontData.Underline = Infragistics.Win.DefaultableBoolean.True
                grr.Cells("total_perf").Appearance.Cursor = Cursors.Hand

                grr.Cells("total_perf_adj").Appearance.FontData.Underline = Infragistics.Win.DefaultableBoolean.True
                grr.Cells("total_perf_adj").Appearance.Cursor = Cursors.Hand
            End If


            Dim bonus_perf As Integer = 0
            Dim totalReferralAmount As Integer = ParentControl.GetTotalReferralAmount
            'Dim mb = GetManagerBonus(不打折業績 - totalReferralAmount)
            Dim mb = GetManagerBonus(診所總業績)
            If mb IsNot Nothing Then
                bonus_perf = mb.bonus
            End If
            drr.SetCellValue("bonus_perf", bonus_perf)
            grr.Cells("bonus_perf").Tag = mb
            grr.Cells("total_perf").Tag = mb
            'total_perf_adj
            grr.Cells("total_perf_adj").Tag = mb

            If Emp.Permission("SummNetPerf", Emp.enuPermissionType.enable_access) Then
                grr.Cells("bonus_perf").Appearance.FontData.Underline = Infragistics.Win.DefaultableBoolean.True
                grr.Cells("bonus_perf").Appearance.Cursor = Cursors.Hand
            End If

            Dim bonus_cash = CashList.Where(Function(p) p.emp_id = dc.emp_id).Sum(Function(p) p.ind_shared_cash)
            drr.SetCellValue("bonus_cash", bonus_cash)
            grr.Cells("bonus_cash").Appearance.Cursor = Cursors.Hand
            grr.Cells("bonus_cash").Appearance.FontData.Underline = Infragistics.Win.DefaultableBoolean.True

            Dim bonus_transfer = SummaryTransfer.Where(Function(p) p.referral_id = dc.emp_id).Sum(Function(p) p.referral_amount_update)
            drr.SetCellValue("bonus_transfer", bonus_transfer)
            grr.Cells("bonus_transfer").Appearance.Cursor = Cursors.Hand
            grr.Cells("bonus_transfer").Appearance.FontData.Underline = Infragistics.Win.DefaultableBoolean.True

            '轉介發放
            Dim bonus_referral As Integer = 0
            bonus_referral = ReferralBonusList.Where(Function(p) p.ReferralUserID = emp_id).Sum(Function(p) p.ReferralAmount)
            drr.SetCellValue("bonus_referral", bonus_referral)

            Dim total_bonus As Integer = bonus_perf + bonus_cash + bonus_referral 'bonus_transfer
            drr.SetCellValue("bonus", total_bonus)

            Dim completedRate As Double = 1
            Dim cr = EventCompletedRates.FirstOrDefault(Function(p) p.EmpID = dc.emp_id)
            If cr IsNot Nothing Then
                completedRate = cr.CompletedRate
            End If
            drr.SetCellValue("CompletedRate", completedRate)
            Dim UncompletedRate As Double = 1 - completedRate
            drr.SetCellValue("UncompletedRate", UncompletedRate)
            Dim BonusDeduct As Integer = total_bonus * (1 - completedRate)
            drr.SetCellValue("BonusDeduct", BonusDeduct)
            Dim DeductedBonus As Integer = total_bonus - BonusDeduct
            drr.SetCellValue("DeductedBonus", DeductedBonus)

            gr.Update()
            grr.Update()
            'dt.Add業績總表Row(dc.position, dc.emp_name, net_perf, bonus_perf, bonus_cash, bonus_transfer, total_bonus, 0, 不打折業績)
            dt.Add業績總表Row(dc.position, dc.emp_name, net_perf, bonus_perf, bonus_cash, bonus_transfer, total_bonus, 0, 診所總業績, bonus_referral, completedRate, UncompletedRate, BonusDeduct, DeductedBonus, 0, 0, DeductedBonus, 0)
            grr.Update()

            Dim perf As New CompanySummaryPerformance
            With perf
                .Pkey = Guid.NewGuid
                .ReportYear = comm_year
                .ReportMonth = comm_month
                .PositionID = 1
                .PositionName = position
                .EmpName = drr.GetCellValue("emp_name")
                .EmpID = emp_id
                .NetPerformance = drr.GetCellValue("net_perf")
                .GroupNetPerformance = drr.GetCellValue("total_perf")
                .PerformanceBonus = drr.GetCellValue("bonus_perf")
                .IncentiveBonus = drr.GetCellValue("bonus_cash")
                '.ReferralBonus = drr.GetCellValue("bonus_transfer")
                .ReferralBonus = drr.GetCellValue("bonus_referral")
                .GroupBonus = 0
                .TotalAmount = drr.GetCellValue("bonus")
                .CreateUser = CurrentUser.instance.LoginInfo.emp_name
                .CreateDate = DateTime.Now
                .ServiceBonus = 0
            End With

            collPerformances.Add(perf)
        Next

        position = "諮詢師"
        Dim consultants = ClinicMembers.Where(Function(p) p.position = position).ToList
        dr.GetChildRows(position).Clear()
        dr.GetChildRows(position).SetCount(consultants.Count)
        For i As Integer = 0 To consultants.Count - 1
            Dim grr = gr.ChildBands(position).Rows(i)
            Dim drr As UltraDataRow = grr.ListObject
            Dim dc = consultants(i)
            Dim emp_id As String = dc.emp_id
            Dim consultant = GroupMembers.Where(Function(p) p.emp_id = emp_id).FirstOrDefault
            Dim Consultantgroup As List(Of comm_group_member) = Nothing
            If consultant IsNot Nothing Then
                Dim pkey_group = consultant.pkey_group
                Consultantgroup = GroupMembers.Where(Function(p) p.pkey_group = pkey_group).ToList()
            End If

            Dim total_group_net_perf As Integer = 0
            If Consultantgroup IsNot Nothing Then
                For Each c In Consultantgroup
                    Dim mem_emp_id = c.emp_id
                    total_group_net_perf += GetNetPerf(mem_emp_id)
                Next
            End If
            Dim GRatio = Get諮詢師比例Bonus(total_group_net_perf)

            grr.Tag = dc
            drr.Tag = dc
            drr.SetCellValue("position", dc.position)
            drr.SetCellValue("emp_name", dc.emp_name)
            Dim net_perf = GetNetPerf(dc.emp_id)
            drr.SetCellValue("net_perf", net_perf)
            grr.Cells("net_perf").Appearance.FontData.Underline = Infragistics.Win.DefaultableBoolean.True
            grr.Cells("net_perf").Appearance.Cursor = Cursors.Hand

            drr.SetCellValue("total_perf", total_group_net_perf)
            grr.Cells("total_perf").Appearance.FontData.Underline = Infragistics.Win.DefaultableBoolean.True
            grr.Cells("total_perf").Appearance.Cursor = Cursors.Hand

            Dim bonus_perf As Integer = 0
            If GRatio IsNot Nothing Then
                bonus_perf = GRatio.bonus
            End If
            drr.SetCellValue("bonus_perf", GRatio.bonus)
            grr.Cells("bonus_perf").Tag = GRatio
            grr.Cells("total_perf").Tag = GRatio
            grr.Cells("bonus_perf").Appearance.FontData.Underline = Infragistics.Win.DefaultableBoolean.True
            grr.Cells("bonus_perf").Appearance.Cursor = Cursors.Hand

            Dim bonus_cash = CashList.Where(Function(p) p.emp_id = dc.emp_id).Sum(Function(p) p.ind_shared_cash)
            drr.SetCellValue("bonus_cash", bonus_cash)
            grr.Cells("bonus_cash").Appearance.Cursor = Cursors.Hand
            grr.Cells("bonus_cash").Appearance.FontData.Underline = Infragistics.Win.DefaultableBoolean.True

            Dim bonus_transfer = SummaryTransfer.Where(Function(p) p.referral_id = dc.emp_id).Sum(Function(p) p.referral_amount_update)
            drr.SetCellValue("bonus_transfer", bonus_transfer)
            If bonus_transfer > 0 Then
                grr.Cells("bonus_transfer").Appearance.Cursor = Cursors.Hand
                grr.Cells("bonus_transfer").Appearance.FontData.Underline = Infragistics.Win.DefaultableBoolean.True
            End If

            '轉介發放
            Dim bonus_referral As Integer = 0
            bonus_referral = ReferralBonusList.Where(Function(p) p.ReferralUserID = emp_id).Sum(Function(p) p.ReferralAmount)
            drr.SetCellValue("bonus_referral", bonus_referral)

            Dim total_bonus As Integer = bonus_perf + bonus_cash + bonus_referral 'bonus_transfer
            drr.SetCellValue("bonus", total_bonus)

            Dim completedRate As Double = 1
            Dim cr = EventCompletedRates.FirstOrDefault(Function(p) p.EmpID = dc.emp_id)
            If cr IsNot Nothing Then
                completedRate = cr.CompletedRate
            End If
            drr.SetCellValue("CompletedRate", completedRate)
            Dim UncompletedRate As Double = 1 - completedRate
            drr.SetCellValue("UncompletedRate", UncompletedRate)
            Dim BonusDeduct As Integer = total_bonus * (1 - completedRate)
            drr.SetCellValue("BonusDeduct", BonusDeduct)
            Dim DeductedBonus As Integer = total_bonus - BonusDeduct
            drr.SetCellValue("DeductedBonus", DeductedBonus)

            '使用業績獎金
            If bonus_perf > 0 Then
                BonusMinusPlus(emp_id, bonus_perf)
            Else
                BonusMinusPlus(emp_id, total_group_net_perf * 0.08)
            End If

            drr.SetCellValue("AdjustPlus", totalPlusBonus)
            drr.SetCellValue("AdjustMinus", totalMinusBonus)

            Dim AdjustBalance As Integer = DeductedBonus - totalMinusBonus + totalPlusBonus
            drr.SetCellValue("AdjustBalance", AdjustBalance)

            dt.Add業績總表Row(dc.position, dc.emp_name, net_perf, bonus_perf, bonus_cash, bonus_transfer, total_bonus, 0, total_group_net_perf, bonus_referral, completedRate, UncompletedRate, BonusDeduct, DeductedBonus,
totalMinusBonus, totalPlusBonus, AdjustBalance, 0)
            grr.Update()

            Dim perf As New CompanySummaryPerformance
            With perf
                .Pkey = Guid.NewGuid
                .ReportYear = comm_year
                .ReportMonth = comm_month
                .PositionID = 2
                .PositionName = position
                .EmpName = drr.GetCellValue("emp_name")
                .EmpID = emp_id
                .NetPerformance = drr.GetCellValue("net_perf")
                .GroupNetPerformance = drr.GetCellValue("total_perf")
                .PerformanceBonus = drr.GetCellValue("bonus_perf")
                .IncentiveBonus = drr.GetCellValue("bonus_cash")
                '.ReferralBonus = drr.GetCellValue("bonus_transfer")
                .ReferralBonus = drr.GetCellValue("bonus_referral")
                .GroupBonus = 0
                .TotalAmount = drr.GetCellValue("bonus")
                .CreateUser = CurrentUser.instance.LoginInfo.emp_name
                .CreateDate = DateTime.Now
                .ServiceBonus = 0
            End With

            collPerformances.Add(perf)
        Next

        position = "醫美師"
        Dim practitioners = ClinicMembers.Where(Function(p) p.position = position).ToList
        dr.GetChildRows(position).Clear()
        dr.GetChildRows(position).SetCount(practitioners.Count)
        For i As Integer = 0 To practitioners.Count - 1
            Dim grr = gr.ChildBands(position).Rows(i)
            Dim drr As UltraDataRow = grr.ListObject
            Dim dc = practitioners(i)
            Dim emp_id As String = dc.emp_id

            grr.Tag = dc
            drr.Tag = dc
            drr.SetCellValue("position", dc.position)
            drr.SetCellValue("emp_name", dc.emp_name)
            Dim net_perf = GetNetPerf(emp_id)
            drr.SetCellValue("net_perf", net_perf)
            grr.Cells("net_perf").Appearance.FontData.Underline = Infragistics.Win.DefaultableBoolean.True
            grr.Cells("net_perf").Appearance.Cursor = Cursors.Hand

            Dim PRatio = Get醫美師比例Bonus(net_perf)
            Dim bonus_perf As Integer = 0
            If PRatio IsNot Nothing Then
                bonus_perf = PRatio.bonus
            End If
            drr.SetCellValue("bonus_perf", bonus_perf)
            grr.Cells("bonus_perf").Tag = PRatio

            grr.Cells("bonus_perf").Appearance.FontData.Underline = Infragistics.Win.DefaultableBoolean.True
            grr.Cells("bonus_perf").Appearance.Cursor = Cursors.Hand

            Dim practitioner = GroupMembers.Where(Function(p) p.emp_id = emp_id).FirstOrDefault
            Dim 分組目標獎金 As Integer = 0
            If practitioner IsNot Nothing Then
                Dim Consultantgroup As List(Of comm_group_member) = Nothing
                If practitioner IsNot Nothing Then
                    Dim pkey_group = practitioner.pkey_group
                    Consultantgroup = GroupMembers.Where(Function(p) p.pkey_group = pkey_group).ToList()
                End If
                Dim 分組分攤收款分配 = Get分組分攤收款分配(Consultantgroup)
                Dim 個人分攤收款分配 = Get個人分攤收款分配(emp_id)
                Dim 分組數 As Integer = 0
                If GroupRatios IsNot Nothing AndAlso GroupRatios.Count > 0 Then
                    分組數 = GroupRatios.FirstOrDefault.group_num
                End If
                Dim 目標績效 As Integer = 0
                Dim 個人目標績效 As Integer = 0
                Dim 達標分組獎金比例 As Double = 0
                Select Case 分組數
                    Case 2
                        目標績效 = 4000000
                        達標分組獎金比例 = 0.003
                        個人目標績效 = 500000
                    Case 3
                        目標績效 = 3000000
                        達標分組獎金比例 = 0.003
                        個人目標績效 = 500000
                End Select

                Dim 分組團績認列業績 = 0
                If Consultantgroup IsNot Nothing Then
                    分組團績認列業績 = Get分組團績認列業績(Consultantgroup)
                End If

                If 目標績效 > 0 AndAlso 分組數 > 0 Then
                    If 分組分攤收款分配 >= 目標績效 Then
                        Dim bonus = 分組團績認列業績 * 達標分組獎金比例
                        Dim winners = Get分組達標人員(Consultantgroup, 500000)
                        If winners.Where(Function(p) p.code = emp_id).Any Then
                            分組目標獎金 = Math.Round(bonus / winners.Count, 0)
                        End If
                    End If
                End If

            End If
            drr.SetCellValue("bonus_group", 分組目標獎金)
            grr.Cells("bonus_group").Appearance.FontData.Underline = Infragistics.Win.DefaultableBoolean.True
            grr.Cells("bonus_group").Appearance.Cursor = Cursors.Hand

            Dim bonus_cash = CashList.Where(Function(p) p.emp_id = dc.emp_id).Sum(Function(p) p.ind_shared_cash)
            drr.SetCellValue("bonus_cash", bonus_cash)
            grr.Cells("bonus_cash").Appearance.Cursor = Cursors.Hand
            grr.Cells("bonus_cash").Appearance.FontData.Underline = Infragistics.Win.DefaultableBoolean.True

            Dim bonus_transfer = SummaryTransfer.Where(Function(p) p.referral_id = dc.emp_id).Sum(Function(p) p.referral_amount_update)
            drr.SetCellValue("bonus_transfer", bonus_transfer)
            If bonus_transfer > 0 Then
                grr.Cells("bonus_transfer").Appearance.Cursor = Cursors.Hand
                grr.Cells("bonus_transfer").Appearance.FontData.Underline = Infragistics.Win.DefaultableBoolean.True
            End If

            '轉介發放
            Dim bonus_referral As Integer = 0
            bonus_referral = ReferralBonusList.Where(Function(p) p.ReferralUserID = emp_id).Sum(Function(p) p.ReferralAmount)
            drr.SetCellValue("bonus_referral", bonus_referral)

            '服務工獎
            Dim bonus_service As Integer = 0
            Dim serviceList = PractitionerServiceList.Where(Function(p) p.practitioner_id = emp_id).ToList()
            bonus_service = serviceList.Sum(Function(p) p.bonus)
            drr.SetCellValue("bonus_service", bonus_service)

            Dim total_bonus As Integer = bonus_perf + 分組目標獎金 + bonus_cash + bonus_referral + bonus_service 'bonus_transfer
            drr.SetCellValue("bonus", total_bonus)


            Dim completedRate As Double = 1
            Dim cr = EventCompletedRates.FirstOrDefault(Function(p) p.EmpID = dc.emp_id)
            If cr IsNot Nothing Then
                completedRate = cr.CompletedRate
            End If
            drr.SetCellValue("CompletedRate", completedRate)
            Dim UncompletedRate As Double = 1 - completedRate
            drr.SetCellValue("UncompletedRate", UncompletedRate)
            Dim BonusDeduct As Integer = total_bonus * (1 - completedRate)
            drr.SetCellValue("BonusDeduct", BonusDeduct)
            Dim DeductedBonus As Integer = total_bonus - BonusDeduct
            drr.SetCellValue("DeductedBonus", DeductedBonus)

            '使用業績獎金
            If bonus_perf > 0 Then
                BonusMinusPlus(emp_id, bonus_perf)
            Else
                BonusMinusPlus(emp_id, net_perf * 0.08)
            End If

            drr.SetCellValue("AdjustPlus", totalPlusBonus)
            drr.SetCellValue("AdjustMinus", totalMinusBonus)

            Dim AdjustBalance As Integer = DeductedBonus - totalMinusBonus + totalPlusBonus
            drr.SetCellValue("AdjustBalance", AdjustBalance)

            dt.Add業績總表Row(dc.position, dc.emp_name, net_perf, bonus_perf, bonus_cash, bonus_transfer, total_bonus, 分組目標獎金, 0, bonus_referral, completedRate, UncompletedRate, BonusDeduct, DeductedBonus,
totalMinusBonus, totalPlusBonus, AdjustBalance, bonus_service)

            grr.Update()



            Dim perf As New CompanySummaryPerformance
            With perf
                .Pkey = Guid.NewGuid
                .ReportYear = comm_year
                .ReportMonth = comm_month
                .PositionID = 3
                .PositionName = position
                .EmpName = drr.GetCellValue("emp_name")
                .EmpID = emp_id
                .NetPerformance = drr.GetCellValue("net_perf")
                .GroupNetPerformance = drr.GetCellValue("bonus_group")
                .PerformanceBonus = drr.GetCellValue("bonus_perf")
                .IncentiveBonus = drr.GetCellValue("bonus_cash")
                '.ReferralBonus = drr.GetCellValue("bonus_transfer")
                .ReferralBonus = drr.GetCellValue("bonus_referral")
                .GroupBonus = drr.GetCellValue("bonus_group")
                .TotalAmount = drr.GetCellValue("bonus")
                .CreateUser = CurrentUser.instance.LoginInfo.emp_name
                .CreateDate = DateTime.Now
                .ServiceBonus = bonus_service
            End With

            collPerformances.Add(perf)

        Next
        gr.Update()
        gr.Expanded = True

        If Not bwUpdateGroupBonus.IsBusy Then
            bwUpdateGroupBonus.RunWorkerAsync(collPerformances)
        End If

        '2021年11月開始執行,儲存遞延減項的資料

        If reportDate >= bonusMinusPlusStartDate Then
            If Not bwUpdateCommSharedBonus.IsBusy Then
                bwUpdateCommSharedBonus.RunWorkerAsync()
            End If
        End If
    End Sub

    '遞延減項
    Dim totalMinusBonus As Integer = 0
    '遞延加項
    Dim totalPlusBonus As Integer = 0

    Public Property CommSharedBonusList As New List(Of comm_SharedBonus)

    ''' <summary>
    ''' 獎金舢延加減項
    ''' </summary>
    ''' <param name="empID"></param>
    ''' <param name="adjBonus">調整後獎金</param>
    Sub BonusMinusPlus(empID As String, adjBonus As Integer)
        Dim percPlusMinus As Double = 0.7
        totalMinusBonus = 0
        totalPlusBonus = 0

        If reportDate < bonusMinusPlusStartDate Then
            Exit Sub
        End If

        Dim lst = SaleList.Where(Function(p) p.emp_id = empID).ToList()
        'Total收款分款
        Dim totalSharedPayment As Integer = lst.Sum(Function(p) p.shared_payment)
        '認列業績
        Dim totalAmountAfterItem As Integer = lst.Sum(Function(p) p.amt_aft_item)


        '處理的療程分類 "03","04"
        Dim healMasters As String() = {"03", "04"}
        Dim incompleteList As List(Of sp_getComm_SummSaleResult) = lst.Where(Function(p) (p.heal_item_no & "").Length >= 2 AndAlso
                                                                                 healMasters.Contains((p.heal_item_no & "").Substring(0, 2)) AndAlso p.TreatComplete = False).ToList()

        '遞延減項

        If CommSharedBonusList Is Nothing Then
            CommSharedBonusList = New List(Of comm_SharedBonus)
        End If
        For Each item In incompleteList
            Dim itemPkey As Guid = item.item_key
            Dim itemBonus As Integer = 0

            If Not item.ItemPrice.HasValue Then
                item.ItemPrice = 0
            End If
            If Not item.shared_payment.HasValue Then
                item.shared_payment = 0
            End If
            If Not item.amt_aft_item.HasValue Then
                item.amt_aft_item = 0
            End If
            Dim itemPrice As Integer = item.ItemPrice.Value
            Dim sharedPayment = item.shared_payment
            Dim amtAftItem = item.amt_aft_item

            Dim itemTotalSharedPayment = item.TotalSharedPayment
            'If totalSharedPayment > 0 Then
            '    itemBonus = (CType(sharedPayment, Double) * adjBonus) / totalSharedPayment
            'End If
            If totalAmountAfterItem > 0 Then
                itemBonus = (CType(amtAftItem, Double) * adjBonus) / totalAmountAfterItem
            End If

            Dim bonus As Integer = 0
            bonus = itemBonus * percPlusMinus
            totalMinusBonus += bonus

            Dim inst As New comm_SharedBonus
            With inst
                .ItemPkey = itemPkey
                .heal_detail_no = item.heal_detail_no
                .ItemName = item.full_name
                .OrderNum = item.order_num
                .ItemBonus = itemBonus
                .ItemPrice = itemPrice
                .Bonus = bonus
                .SharedBonus = itemBonus - bonus

                .Qty = item.qty

                If item.qty > 0 Then
                    '如果收款分配不是收足額, 以收足的獎金作為下次遞延加項目的單位獎金
                    If itemPrice > itemTotalSharedPayment AndAlso itemTotalSharedPayment > 0 Then
                        bonus = (CType(bonus, Double) * itemPrice) / itemTotalSharedPayment
                    End If

                    Dim val As Integer = .Bonus.Value / item.qty
                    .UnitBonus = val
                Else
                    .UnitBonus = 0
                End If


                .EmpID = empID
                .ReportYear = comm_year
                .ReportMonth = comm_month
                .CreateDate = DateTime.Now
                .Completed = False
            End With

            Dim comm = CommSharedBonusList.FirstOrDefault(Function(p) p.ItemPkey = itemPkey)
            If comm IsNot Nothing Then
                With comm
                    .Bonus = inst.Bonus
                    .SharedBonus = inst.SharedBonus

                    '以第一次的收足額單位獎金為主
                    '.UnitBonus = inst.UnitBonus

                    .RecordState = BaseBeauty.enuRecordState.Modified
                End With
            Else
                inst.RecordState = BaseBeauty.enuRecordState.Inserted
                CommSharedBonusList.Add(inst)
            End If
        Next

        '遞延加項

        Dim itemList = RecordItemList.Where(Function(p) p.EmpID = empID)
        For Each item In itemList
            Dim itemPkey = item.ItemPkey
            Dim healDetailNo As String = item.heal_detail_no
            '當月消耗數量
            Dim monthUsedQty = item.MonthUsedQty
            '全部購買消耗數量
            Dim totalUseQty = item.TotalUseQty
            '全部己消耗數量
            Dim totalUsedQty = item.TotalUsedQty

            totalPlusBonus += item.MonthPlusBonus

        Next
    End Sub

    Function Get分組分攤收款分配(Consultantgroup As List(Of comm_group_member)) As Integer
        Dim total_perf As Integer = 0
        For Each item In Consultantgroup
            Dim emp_id As String = item.emp_id
            Dim shared_payment = SaleList.Where(Function(p) p.emp_id = emp_id).Sum(Function(p) p.amt_aft_ord)
            total_perf += shared_payment
        Next
        Return total_perf
    End Function

    Function Get分組團績認列業績(Consultantgroup As List(Of comm_group_member)) As Integer
        Dim total_perf As Integer = 0
        For Each item In Consultantgroup
            Dim emp_id As String = item.emp_id
            Dim shared_payment = SaleList.Where(Function(p) p.emp_id = emp_id).Sum(Function(p) p.amt_aft_item)
            total_perf += shared_payment
        Next
        Return total_perf
    End Function

    Function Get分組達標人員(Consultantgroup As List(Of comm_group_member), target_perf As Integer) As List(Of LookupString)
        Dim retVal As New List(Of LookupString)
        For Each item In Consultantgroup
            Dim emp_id As String = item.emp_id
            Dim shared_payment = SaleList.Where(Function(p) p.emp_id = emp_id).Sum(Function(p) p.amt_aft_ord)
            If shared_payment >= target_perf _
                AndAlso item.position.Contains("醫美師") Then
                retVal.Add(New LookupString With {.code = item.emp_id, .descr = item.emp_name})
            End If
        Next
        Return retVal
    End Function

    Function Get個人分攤收款分配(emp_id As String) As Integer
        Dim shared_payment = SaleList.Where(Function(p) p.emp_id = emp_id).Sum(Function(p) p.amt_aft_ord)
        Return shared_payment
    End Function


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
        Select Case e.Cell.Column.Key
            Case "net_perf"
                Select Case e.Cell.Row.Band.Key
                    Case "經理", "諮詢師", "醫美師"
                        Dim dc As comm_group_special_member = e.Cell.Row.Tag
                        Dim emp_id = dc.emp_id
                        Dim emp_name = dc.emp_name
                        Dim lst = SaleList.Where(Function(p) p.emp_id = emp_id).ToList()
                        Dim frm As New frm淨業績
                        frm.SaleList = lst
                        frm.AnesthesiaCostList = AnesthesiaCostList
                        frm.TransferOrders = TransferOrders
                        frm.SummaryTransfer = SummaryTransfer
                        frm.OperationAdjustAmount = OperationAdjustAmount.Where(Function(p) p.emp_id = emp_id).ToList
                        frm.emp_id = emp_id
                        frm.emp_name = emp_name
                        frm.comm_year = comm_year
                        frm.comm_month = comm_month
                        frm.ShowDialog(Me)

                End Select
            Case "bonus_perf", "total_perf", "total_perf_adj"
                '業績獎金
                Select Case e.Cell.Row.Band.Key
                    Case "經理"
                        If Not Emp.Permission("SummNetPerf", Emp.enuPermissionType.enable_access) Then
                            Exit Sub
                        End If

                        Dim dc As comm_group_special_member = e.Cell.Row.Tag
                        Dim emp_id = dc.emp_id
                        Dim emp_name = dc.emp_name
                        Dim totalReferralAmount As Integer = ParentControl.GetTotalReferralAmount
                        Dim frm As New frm店經理業績獎金計算
                        frm.emp_id = emp_id
                        frm.emp_name = emp_name
                        frm.comm_year = comm_year
                        frm.comm_month = comm_month
                        frm.ClinicMembers = ClinicMembers
                        frm.SaleList = SaleList
                        frm.AnesthesiaCostList = AnesthesiaCostList
                        frm.ManagerBonusList = ManagerBonusList
                        frm.MB = e.Cell.Tag
                        frm.TotalReferralAmount = totalReferralAmount
                        frm.ManagerFrequenterWeigh = ManagerFrequenterWeigh
                        frm.ManagerReferralRate = ManagerReferralRate
                        frm.SummaryTransfer = SummaryTransfer
                        frm.TransferOrders = TransferOrders
                        frm.SummaryTransfer = SummaryTransfer
                        frm.OperationAdjustAmount = OperationAdjustAmount.Where(Function(p) p.emp_id = emp_id).ToList
                        frm.DocTorActualExpenseList = DocTorActualExpenseList
                        frm.ShowDialog(Me)

                    Case "諮詢師"
                        Dim dc As comm_group_special_member = e.Cell.Row.Tag
                        Dim emp_id = dc.emp_id
                        Dim emp_name = dc.emp_name
                        Dim frm As New frm諮詢師業績獎金計算
                        frm.SaleList = SaleList
                        frm.emp_id = emp_id
                        frm.emp_name = emp_name
                        frm.comm_year = comm_year
                        frm.comm_month = comm_month
                        frm.AnesthesiaCostList = AnesthesiaCostList

                        Dim consultant = GroupMembers.Where(Function(p) p.emp_id = emp_id).FirstOrDefault
                        Dim Consultantgroup As New List(Of comm_group_member)
                        If consultant IsNot Nothing Then
                            Dim pkey_group = consultant.pkey_group
                            Consultantgroup = GroupMembers.Where(Function(p) p.pkey_group = pkey_group).ToList()
                        End If

                        frm.GroupMembers = Consultantgroup
                        frm.GroupRatios = GroupRatios
                        frm.GRatio = e.Cell.Tag
                        frm.OperationAdjustAmount = OperationAdjustAmount
                        frm.TransferOrders = SummaryTransfer
                        frm.bonus = e.Cell.Value
                        frm.ShowDialog(Me)
                    Case "醫美師"
                        Dim dc As comm_group_special_member = e.Cell.Row.Tag
                        Dim emp_id = dc.emp_id
                        Dim emp_name = dc.emp_name
                        Dim frm As New frm醫美師業績獎金計算
                        frm.SaleList = SaleList
                        frm.emp_id = emp_id
                        frm.emp_name = emp_name
                        frm.comm_year = comm_year
                        frm.comm_month = comm_month
                        Dim consultant = GroupMembers.Where(Function(p) p.emp_id = emp_id).FirstOrDefault
                        Dim Consultantgroup As New List(Of comm_group_member)
                        If consultant IsNot Nothing Then
                            Dim pkey_group = consultant.pkey_group
                            Consultantgroup = GroupMembers.Where(Function(p) p.pkey_group = pkey_group).ToList()
                        End If

                        frm.GroupMembers = Consultantgroup
                        frm.PractitionerRatios = PractitionerRatios
                        frm.PRatio = e.Cell.Tag
                        frm.OperationAdjustAmount = OperationAdjustAmount
                        frm.TransferOrders = TransferOrders
                        frm.bonus = e.Cell.Value
                        frm.ShowDialog(Me)
                End Select
            Case "bonus_group"
                'frm醫美師分組目標獎金計算
                Dim dc As comm_group_special_member = e.Cell.Row.Tag
                Dim emp_id = dc.emp_id
                Dim emp_name = dc.emp_name
                Dim frm As New frm醫美師分組目標獎金計算()
                frm.SaleList = SaleList
                frm.emp_id = emp_id
                frm.emp_name = emp_name
                frm.comm_year = comm_year
                frm.comm_month = comm_month
                'Dim consultant = GroupMembers.Where(Function(p) p.emp_id = emp_id).FirstOrDefault
                'Dim Consultantgroup As New List(Of comm_group_member)
                'If consultant IsNot Nothing Then
                '    Dim pkey_group = consultant.pkey_group
                '    Consultantgroup = GroupMembers.Where(Function(p) p.pkey_group = pkey_group).ToList()
                'End If
                frm.Groups = Groups
                frm.GroupMembers = GroupMembers
                frm.PractitionerRatios = PractitionerRatios
                frm.PRatio = e.Cell.Tag
                frm.OperationAdjustAmount = OperationAdjustAmount
                frm.TransferOrders = TransferOrders
                frm.bonus = e.Cell.Value
                frm.ShowDialog(Me)
            Case "bonus_cash"
                Dim dc As comm_group_special_member = e.Cell.Row.Tag
                Dim emp_id = dc.emp_id
                Dim emp_name = dc.emp_name

                Dim frm As New frm收現獎金明細
                frm.SaleList = SaleList
                frm.CashList = CashList.Where(Function(p) p.emp_id = emp_id).ToList()
                frm.emp_id = emp_id
                frm.emp_name = emp_name
                frm.comm_year = comm_year
                frm.comm_month = comm_month
                frm.ShowDialog(Me)
            Case "bonus_transfer"
                Dim dc As comm_group_special_member = e.Cell.Row.Tag
                Dim emp_id = dc.emp_id
                Dim emp_name = dc.emp_name

                Dim frm As New frm轉介獎金明細
                frm.SaleList = SaleList
                frm.SummaryTransfer = SummaryTransfer.ToList()
                frm.emp_id = emp_id
                frm.emp_name = emp_name
                frm.comm_year = comm_year
                frm.comm_month = comm_month
                frm.ShowDialog(Me)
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

    Private Sub bwUpdateGroupBonus_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdateGroupBonus.DoWork
        Dim lst As List(Of CompanySummaryPerformance) = e.Argument
        Dim rs = CommFactory.UpdateSummaryPerformances(comm_year, comm_month, lst)
        e.Result = rs
    End Sub

    Private Sub bwUpdateGroupBonus_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUpdateGroupBonus.RunWorkerCompleted
        BeginInvoke(Sub()

                    End Sub)
    End Sub

    Private Sub btnDoctorBaseCost_Click(sender As Object, e As EventArgs) Handles btnDoctorBaseCost.Click
        Dim frm As New frm醫生基本費用設定(comm_year, comm_month)
        If frm.ShowDialog(Me) = DialogResult.OK Then

        End If
    End Sub

    Private Sub grdResult_ClickCellButton(sender As Object, e As CellEventArgs) Handles grdResult.ClickCellButton
        Select Case e.Cell.Band.Key
            Case "諮詢師"
                Dim dc As comm_group_special_member = e.Cell.Row.Tag
                Dim empID As String = dc.emp_id
                Dim empName As String = dc.emp_name
                Select Case e.Cell.Column.Key
                    Case "AdjustMinus"
                        Dim frm As New frm遞延減項明細
                        Dim lst = CommSharedBonusList.Where(Function(p) p.EmpID = empID).ToList
                        frm.CommSharedBonusList = lst
                        frm.EmpName = empName
                        frm.Show()
                    Case "AdjustPlus"
                        'frm遞延加項明細
                        Dim frm As New frm遞延加項明細
                        Dim lst = RecordItemList.Where(Function(p) p.EmpID = empID).ToList()
                        frm.RecordItemList = lst
                        frm.EmpName = empName
                        frm.Show()
                End Select
            Case "醫美師"
                Dim dc As comm_group_special_member = e.Cell.Row.Tag
                Dim empID As String = dc.emp_id
                Dim empName As String = dc.emp_name
                Select Case e.Cell.Column.Key
                    Case "AdjustMinus"
                        Dim frm As New frm遞延減項明細
                        Dim lst = CommSharedBonusList.Where(Function(p) p.EmpID = empID).ToList
                        frm.CommSharedBonusList = lst
                        frm.EmpName = empName
                        frm.Show()
                    Case "AdjustPlus"
                        'frm遞延加項明細
                        Dim frm As New frm遞延加項明細
                        Dim lst = RecordItemList.Where(Function(p) p.EmpID = empID).ToList()
                        frm.RecordItemList = lst
                        frm.EmpName = empName
                        frm.Show()

                End Select
        End Select
    End Sub

    Private Sub bwUpdateCommSharedBonus_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdateCommSharedBonus.DoWork
        Dim rs = CommFactory.UpdateCommSharedBonus(CommSharedBonusList)
        e.Result = rs
    End Sub

    Private Sub bwUpdateCommSharedBonus_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUpdateCommSharedBonus.RunWorkerCompleted
        Dim rs As ReturnStatus = e.Result
        BeginInvoke(Sub()
                        If Not rs.IsSuccess Then
                            Factory.ShowBalloonTip(rs.message)
                        End If
                    End Sub)
    End Sub
End Class
