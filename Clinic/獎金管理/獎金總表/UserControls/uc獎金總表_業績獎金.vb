Imports BeautyDAL
Imports System.Text

Public Class uc獎金總表_業績獎金
    Private _pComm As BeautyBase.Commission.Base.PersonalCommission

    Public Property ParentControl As frm總表業績檢視
    Public Property ManagerFrequenterWeigh As Double?
    Public Property ManagerReferralRate As Double?
    Public Property GroupPerformances As New List(Of CompanyGroupPerformance)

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

    Private Sub ucCash_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        InitLoad()
    End Sub

    Sub InitLoad()
        'lblSummHeader.Text = String.Format("{0}月 業績獎金總表", comm_month)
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

        Dim indAnesthesia = AnesthesiaCostList.Where(Function(p) p.emp_id = emp_id)
        Dim anesthesia = indAnesthesia.Sum(Function(p) p.cost_aft_item)
        retVal = amt_aft_item + amt_aft_adj - transfer_amount + op_adj - anesthesia
        Return retVal
    End Function

    Function Get成員總業績(emp_id As String) As Integer
        Dim retVal As Integer = 0
        Dim lst = SaleList.Where(Function(p) p.emp_id = emp_id)
        Dim 新客折後業績 = lst.Where(Function(f) f.IsNewCust.Value = True).Sum(Function(p) p.amt_aft_item + p.amt_aft_adj).Value
        Dim 舊客折後業績 = lst.Where(Function(f) f.IsNewCust.Value = False).Sum(Function(p) p.amt_aft_item + p.amt_aft_adj).Value

        Dim anesDet = AnesthesiaCostList.Where(Function(p) p.emp_id = emp_id).ToList()
        Dim 新客折後麻醉成本 = anesDet.Where(Function(f) f.is_new_cust_order.Value = True).Sum(Function(p) p.cost_aft_item).Value
        Dim 舊客折後麻醉成本 = anesDet.Where(Function(f) f.is_new_cust_order.Value = False).Sum(Function(p) p.cost_aft_item).Value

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
            Dim MB As comm_group_manager = MBs(j)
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
        dsItems.Rows.Clear()
        dsItems.Rows.SetCount(3)

        For idx As Integer = 1 To 3
            Dim companyID As Integer = idx
            Dim gr = grdResult.Rows(idx - 1)
            Dim dr As UltraDataRow = gr.ListObject
            Dim areaName As String = ""
            Dim position As String = ""
            Dim positionID As Integer

            Select Case idx
                Case 1
                    areaName = "台北"
                Case 2
                    areaName = "高雄"
                Case 3
                    areaName = "台南"
            End Select

            '允許檢視所有診所獎金總表
            'AppCode=ViewAllCSB
            If Not Emp.Permission("ViewAllCSB", Emp.enuPermissionType.enable_access, False, Nothing, True) Then
                Dim storeID As Integer = SysInfo.CompanyInfo.store_id
                Select Case storeID
                    Case 1, 2, 3
                        If (storeID = 1 AndAlso areaName <> "台北") = True Then
                            gr.Hidden = True
                            Continue For
                        ElseIf (storeID = 2 AndAlso areaName <> "高雄") = True Then
                            gr.Hidden = True
                            Continue For
                        ElseIf (storeID = 3 AndAlso areaName <> "台南") = True Then
                            gr.Hidden = True
                            Continue For
                        End If
                    Case Else
                        gr.Hidden = True
                        Continue For
                End Select
            End If




            dr.SetCellValue("title", areaName)
            gr.Appearance.BackColor = Color.Black
            gr.Appearance.ForeColor = Color.White

            Dim compPerf = GroupPerformances.FirstOrDefault(Function(p) p.CompanyID = companyID)
            If compPerf IsNot Nothing Then
                Dim updateUser = compPerf.CreateUser
                Dim updateDate = compPerf.CreateDate.ToString("yyyy年MM月dd日 HH:mm")
                dr.SetCellValue("UpdateUser", updateUser)
                dr.SetCellValue("UpdateDate", updateDate)
            End If

            position = "經理"
            positionID = 1
            Dim managers = GroupPerformances.Where(Function(p) p.CompanyID = companyID AndAlso p.PositionID = positionID).ToList()

            dr.GetChildRows(position).Clear()
            dr.GetChildRows(position).SetCount(managers.Count)
            For i As Integer = 0 To managers.Count - 1
                Dim grr = gr.ChildBands(position).Rows(i)
                Dim drr As UltraDataRow = grr.ListObject
                Dim dc As CompanyGroupPerformance = managers(i)

                grr.Tag = dc
                drr.Tag = dc
                drr.SetCellValue("position", dc.PositionName)
                drr.SetCellValue("emp_name", dc.EmpName)
                drr.SetCellValue("net_perf", dc.NetPerformance)
                drr.SetCellValue("total_perf", dc.GroupNetPerformance)
                drr.SetCellValue("bonus_perf", dc.PerformanceBonus)
                drr.SetCellValue("bonus_cash", dc.IncentiveBonus)
                drr.SetCellValue("bonus_transfer", dc.ReferralBonus)
                drr.SetCellValue("bonus", dc.TotalAmount)
                gr.Update()
                grr.Update()

                'dt.Add業績總表Row(dc.position, dc.emp_name, net_perf, bonus_perf, bonus_cash, bonus_transfer, total_bonus, 0, 診所總業績)
            Next

            positionID = 2
            position = "諮詢師"
            Dim consultants = GroupPerformances.Where(Function(p) p.CompanyID = companyID AndAlso p.PositionID = positionID).ToList()
            dr.GetChildRows(position).Clear()
            dr.GetChildRows(position).SetCount(consultants.Count)
            For j As Integer = 0 To consultants.Count - 1
                Dim grr = gr.ChildBands(position).Rows(j)
                Dim drr As UltraDataRow = grr.ListObject
                Dim dc As CompanyGroupPerformance = consultants(j)

                grr.Tag = dc
                drr.Tag = dc
                drr.SetCellValue("position", dc.PositionName)
                drr.SetCellValue("emp_name", dc.EmpName)
                drr.SetCellValue("net_perf", dc.NetPerformance)
                drr.SetCellValue("total_perf", dc.GroupNetPerformance)
                drr.SetCellValue("bonus_perf", dc.PerformanceBonus)
                drr.SetCellValue("bonus_cash", dc.IncentiveBonus)

                drr.SetCellValue("bonus_transfer", dc.ReferralBonus)
                drr.SetCellValue("bonus", dc.TotalAmount)
                'dt.Add業績總表Row(dc.position, dc.emp_name, net_perf, bonus_perf, bonus_cash, bonus_transfer, total_bonus, 0, total_group_net_perf)
            Next

            positionID = 3
            position = "醫美師"
            Dim practitioners = GroupPerformances.Where(Function(p) p.CompanyID = companyID AndAlso p.PositionID = positionID).ToList()
            dr.GetChildRows(position).Clear()
            dr.GetChildRows(position).SetCount(practitioners.Count)
            For k As Integer = 0 To practitioners.Count - 1
                Dim grr = gr.ChildBands(position).Rows(k)
                Dim drr As UltraDataRow = grr.ListObject
                Dim dc As CompanyGroupPerformance = practitioners(k)
                grr.Tag = dc
                drr.Tag = dc
                drr.SetCellValue("position", dc.PositionName)
                drr.SetCellValue("emp_name", dc.EmpName)
                drr.SetCellValue("net_perf", dc.NetPerformance)

                drr.SetCellValue("bonus_perf", dc.PerformanceBonus)
                drr.SetCellValue("bonus_group", dc.GroupBonus)

                drr.SetCellValue("bonus_cash", dc.IncentiveBonus)
                grr.Cells("bonus_cash").Appearance.Cursor = Cursors.Hand
                grr.Cells("bonus_cash").Appearance.FontData.Underline = Infragistics.Win.DefaultableBoolean.True
                drr.SetCellValue("bonus_transfer", dc.ReferralBonus)
                If Not dc.ServiceBonus.HasValue Then
                    dc.ServiceBonus = 0
                End If
                drr.SetCellValue("bonus_service", dc.ServiceBonus)
                drr.SetCellValue("bonus", dc.TotalAmount)

                'dt.Add業績總表Row(dc.position, dc.emp_name, net_perf, bonus_perf, bonus_cash, bonus_transfer, total_bonus, 分組目標獎金, 0)
            Next
            gr.Update()
            gr.Expanded = True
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
        'Select Case e.Cell.Column.Key
        '    Case "net_perf"
        '        Select Case e.Cell.Row.Band.Key
        '            Case "經理", "諮詢師", "醫美師"
        '                Dim dc As comm_group_special_member = e.Cell.Row.Tag
        '                Dim emp_id = dc.emp_id
        '                Dim emp_name = dc.emp_name
        '                Dim lst = SaleList.Where(Function(p) p.emp_id = emp_id).ToList()
        '                Dim frm As New frm淨業績
        '                frm.SaleList = lst
        '                frm.AnesthesiaCostList = AnesthesiaCostList
        '                frm.TransferOrders = TransferOrders
        '                frm.SummaryTransfer = SummaryTransfer
        '                frm.OperationAdjustAmount = OperationAdjustAmount.Where(Function(p) p.emp_id = emp_id).ToList
        '                frm.emp_id = emp_id
        '                frm.emp_name = emp_name
        '                frm.comm_year = comm_year
        '                frm.comm_month = comm_month
        '                frm.ShowDialog(Me)

        '        End Select
        '    Case "bonus_perf", "total_perf"
        '        '業績獎金
        '        Select Case e.Cell.Row.Band.Key
        '            Case "經理"
        '                If Not Emp.Permission("SummNetPerf", Emp.enuPermissionType.enable_access) Then
        '                    Exit Sub
        '                End If

        '                Dim dc As comm_group_special_member = e.Cell.Row.Tag
        '                Dim emp_id = dc.emp_id
        '                Dim emp_name = dc.emp_name
        '                Dim totalReferralAmount As Integer = ParentControl.GetTotalReferralAmount
        '                Dim frm As New frm店經理業績獎金計算
        '                frm.emp_id = emp_id
        '                frm.emp_name = emp_name
        '                frm.comm_year = comm_year
        '                frm.comm_month = comm_month
        '                frm.ClinicMembers = ClinicMembers
        '                frm.SaleList = SaleList
        '                frm.AnesthesiaCostList = AnesthesiaCostList
        '                frm.ManagerBonusList = ManagerBonusList
        '                frm.MB = e.Cell.Tag
        '                frm.TotalReferralAmount = totalReferralAmount
        '                frm.ManagerFrequenterWeigh = ManagerFrequenterWeigh
        '                frm.ManagerReferralRate = ManagerReferralRate
        '                frm.SummaryTransfer = SummaryTransfer
        '                frm.TransferOrders = TransferOrders
        '                frm.SummaryTransfer = SummaryTransfer
        '                frm.OperationAdjustAmount = OperationAdjustAmount.Where(Function(p) p.emp_id = emp_id).ToList

        '                frm.ShowDialog(Me)

        '            Case "諮詢師"
        '                Dim dc As comm_group_special_member = e.Cell.Row.Tag
        '                Dim emp_id = dc.emp_id
        '                Dim emp_name = dc.emp_name
        '                Dim frm As New frm諮詢師業績獎金計算
        '                frm.SaleList = SaleList
        '                frm.emp_id = emp_id
        '                frm.emp_name = emp_name
        '                frm.comm_year = comm_year
        '                frm.comm_month = comm_month
        '                Dim consultant = GroupMembers.Where(Function(p) p.emp_id = emp_id).FirstOrDefault
        '                Dim Consultantgroup As New List(Of comm_group_member)
        '                If consultant IsNot Nothing Then
        '                    Dim pkey_group = consultant.pkey_group
        '                    Consultantgroup = GroupMembers.Where(Function(p) p.pkey_group = pkey_group).ToList()
        '                End If

        '                frm.GroupMembers = Consultantgroup
        '                frm.GroupRatios = GroupRatios
        '                frm.GRatio = e.Cell.Tag
        '                frm.OperationAdjustAmount = OperationAdjustAmount
        '                frm.TransferOrders = TransferOrders
        '                frm.bonus = e.Cell.Value
        '                frm.ShowDialog(Me)
        '            Case "醫美師"
        '                Dim dc As comm_group_special_member = e.Cell.Row.Tag
        '                Dim emp_id = dc.emp_id
        '                Dim emp_name = dc.emp_name
        '                Dim frm As New frm醫美師業績獎金計算
        '                frm.SaleList = SaleList
        '                frm.emp_id = emp_id
        '                frm.emp_name = emp_name
        '                frm.comm_year = comm_year
        '                frm.comm_month = comm_month
        '                Dim consultant = GroupMembers.Where(Function(p) p.emp_id = emp_id).FirstOrDefault
        '                Dim Consultantgroup As New List(Of comm_group_member)
        '                If consultant IsNot Nothing Then
        '                    Dim pkey_group = consultant.pkey_group
        '                    Consultantgroup = GroupMembers.Where(Function(p) p.pkey_group = pkey_group).ToList()
        '                End If

        '                frm.GroupMembers = Consultantgroup
        '                frm.PractitionerRatios = PractitionerRatios
        '                frm.PRatio = e.Cell.Tag
        '                frm.OperationAdjustAmount = OperationAdjustAmount
        '                frm.TransferOrders = TransferOrders
        '                frm.bonus = e.Cell.Value
        '                frm.ShowDialog(Me)
        '        End Select
        '    Case "bonus_group"
        '        'frm醫美師分組目標獎金計算
        '        Dim dc As comm_group_special_member = e.Cell.Row.Tag
        '        Dim emp_id = dc.emp_id
        '        Dim emp_name = dc.emp_name
        '        Dim frm As New frm醫美師分組目標獎金計算()
        '        frm.SaleList = SaleList
        '        frm.emp_id = emp_id
        '        frm.emp_name = emp_name
        '        frm.comm_year = comm_year
        '        frm.comm_month = comm_month
        '        'Dim consultant = GroupMembers.Where(Function(p) p.emp_id = emp_id).FirstOrDefault
        '        'Dim Consultantgroup As New List(Of comm_group_member)
        '        'If consultant IsNot Nothing Then
        '        '    Dim pkey_group = consultant.pkey_group
        '        '    Consultantgroup = GroupMembers.Where(Function(p) p.pkey_group = pkey_group).ToList()
        '        'End If
        '        frm.Groups = Groups
        '        frm.GroupMembers = GroupMembers
        '        frm.PractitionerRatios = PractitionerRatios
        '        frm.PRatio = e.Cell.Tag
        '        frm.OperationAdjustAmount = OperationAdjustAmount
        '        frm.TransferOrders = TransferOrders
        '        frm.bonus = e.Cell.Value
        '        frm.ShowDialog(Me)
        '    Case "bonus_cash"
        '        Dim dc As comm_group_special_member = e.Cell.Row.Tag
        '        Dim emp_id = dc.emp_id
        '        Dim emp_name = dc.emp_name

        '        Dim frm As New frm收現獎金明細
        '        frm.SaleList = SaleList
        '        frm.CashList = CashList.Where(Function(p) p.emp_id = emp_id).ToList()
        '        frm.emp_id = emp_id
        '        frm.emp_name = emp_name
        '        frm.comm_year = comm_year
        '        frm.comm_month = comm_month
        '        frm.ShowDialog(Me)
        '    Case "bonus_transfer"
        '        Dim dc As comm_group_special_member = e.Cell.Row.Tag
        '        Dim emp_id = dc.emp_id
        '        Dim emp_name = dc.emp_name

        '        Dim frm As New frm轉介獎金明細
        '        frm.SaleList = SaleList
        '        frm.SummaryTransfer = SummaryTransfer.ToList()
        '        frm.emp_id = emp_id
        '        frm.emp_name = emp_name
        '        frm.comm_year = comm_year
        '        frm.comm_month = comm_month
        '        frm.ShowDialog(Me)
        'End Select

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
