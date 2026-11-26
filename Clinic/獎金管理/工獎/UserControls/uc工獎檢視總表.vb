Imports BeautyDAL
Imports System.Text
Imports System.ComponentModel
Imports Infragistics.Win.UltraWinToolbars
Imports Infragistics.Win.UltraWinEditors

Public Class uc工獎檢視總表
    Private _pComm As BeautyBase.Commission.Base.PersonalCommission

    Public UltraToolbarsManager1 As UltraToolbarsManager
    Public Property SummaryEmployee As List(Of sp_GetCompanySummaryEmployeeResult)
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

    Public NurseHoursList As List(Of sp_Stat_NurseHourResult)
    Public NurseServiceList As List(Of sp_Stat_NurseServiceResult)
    Public RecordServiceList As List(Of sp_Stat_PractitionerServiceResult)
    Public DoctorCommisions As List(Of sp_doctor_commissionResult)
    Public DoctorOrderItem As List(Of sp_doctor_Record_OrderItem_TempResult)
    Public DoctorCommTable As List(Of comm_operate_config)

    Private Sub ucCash_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        InitLoad()
    End Sub

    Sub InitLoad()
        lblSummHeader.Text = String.Format("{0}月 工獎檢視總表", comm_month)
    End Sub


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

    Sub FadeoutUnusedColumns(gr As UltraGridRow, activeItem As String)
        Select Case activeItem
            Case "R"
                gr.Cells("volume").Appearance.BackColor = Drawing.Color.FromArgb(255, 128, 128, 128)
                gr.Cells("volume_comm").Appearance.BackColor = Drawing.Color.FromArgb(255, 128, 128, 128)

                gr.Cells("part_count").Appearance.BackColor = Drawing.Color.FromArgb(255, 128, 128, 128)
                gr.Cells("part_comm").Appearance.BackColor = Drawing.Color.FromArgb(255, 128, 128, 128)

                gr.Cells("single_count").Appearance.BackColor = Drawing.Color.FromArgb(255, 128, 128, 128)
                gr.Cells("single_comm").Appearance.BackColor = Drawing.Color.FromArgb(255, 128, 128, 128)
            Case "V"
                gr.Cells("perc_comm").Appearance.BackColor = Drawing.Color.FromArgb(255, 128, 128, 128)
                gr.Cells("adj_shared_payment").Appearance.BackColor = Drawing.Color.FromArgb(255, 128, 128, 128)

                gr.Cells("part_count").Appearance.BackColor = Drawing.Color.FromArgb(255, 128, 128, 128)
                gr.Cells("part_comm").Appearance.BackColor = Drawing.Color.FromArgb(255, 128, 128, 128)

                gr.Cells("single_count").Appearance.BackColor = Drawing.Color.FromArgb(255, 128, 128, 128)
                gr.Cells("single_comm").Appearance.BackColor = Drawing.Color.FromArgb(255, 128, 128, 128)
            Case "P"
                gr.Cells("perc_comm").Appearance.BackColor = Drawing.Color.FromArgb(255, 128, 128, 128)
                gr.Cells("adj_shared_payment").Appearance.BackColor = Drawing.Color.FromArgb(255, 128, 128, 128)

                gr.Cells("volume").Appearance.BackColor = Drawing.Color.FromArgb(255, 128, 128, 128)
                gr.Cells("volume_comm").Appearance.BackColor = Drawing.Color.FromArgb(255, 128, 128, 128)

                gr.Cells("single_count").Appearance.BackColor = Drawing.Color.FromArgb(255, 128, 128, 128)
                gr.Cells("single_comm").Appearance.BackColor = Drawing.Color.FromArgb(255, 128, 128, 128)
            Case "S"
                gr.Cells("perc_comm").Appearance.BackColor = Drawing.Color.FromArgb(255, 128, 128, 128)
                gr.Cells("adj_shared_payment").Appearance.BackColor = Drawing.Color.FromArgb(255, 128, 128, 128)

                gr.Cells("volume").Appearance.BackColor = Drawing.Color.FromArgb(255, 128, 128, 128)
                gr.Cells("volume_comm").Appearance.BackColor = Drawing.Color.FromArgb(255, 128, 128, 128)

                gr.Cells("part_count").Appearance.BackColor = Drawing.Color.FromArgb(255, 128, 128, 128)
                gr.Cells("part_comm").Appearance.BackColor = Drawing.Color.FromArgb(255, 128, 128, 128)
        End Select

    End Sub

    Dim collOperations As New List(Of CompanySummaryOperation)
    Dim collDetailDoctor As New List(Of CompanyDetailOperationDoctor)
    Dim collDetailNurseAssist As New List(Of CompanyDetailOperationNurseAssist)
    Dim collDetailNurseService As New List(Of CompanyDetailOperationNurseService)
    Dim collDetailPractitionerService As New List(Of CompanyDetailOperationPractitionerService)

    Public Class ErrorMessage
        Property UserName As String
        Property Topic As String
        Property ParentRow As Object
        Property Message As String
    End Class

    Dim _ErrorMessages As List(Of ErrorMessage)
    Public Sub LoadData()
        'Dim dt As New BeautyBase.ReportDataSet.業績總表DataTable
        'BeautyBase.ReportFactory.業績獎金總表.dt業績總表 = dt

        collOperations.Clear() ' As New List(Of CompanySummaryOperation)
        collDetailDoctor.Clear() ' As New List(Of CompanyDetailOperationDoctor)
        collDetailNurseAssist.Clear() ' As New List(Of CompanyDetailOperationNurseAssist)
        collDetailNurseService.Clear() ' As New List(Of CompanyDetailOperationNurseService)
        collDetailPractitionerService.Clear() ' As New List(Of CompanyDetailOperationPractitionerService)

        Dim perm = CurrentUser.instance.LoginInfo.ValidatePermission("OPSUMMBONUS")
        _ErrorMessages = New List(Of ErrorMessage)

        dsItems.Rows.Clear()
        dsItems.Rows.SetCount(1)
        Dim gr = grdResult.Rows(0)
        Dim dr As UltraDataRow = gr.ListObject
        dr.SetCellValue("comm_yr", comm_year)
        dr.SetCellValue("comm_month", comm_month)
        dr.SetCellValue("title", "工獎檢視總表")
        'Dim lst = SaleList.Where(Function(p) ClinicMembers.Select(Function(pp) pp.emp_id).ToList().Contains(p.emp_id)).ToList()
        Dim position As String = ""

        'UpdateSummTransfer()

        position = "醫師"
        Dim doctors = (From d In DoctorCommisions Select d.doctor_id, d.doctor_name).Distinct()
        dr.GetChildRows(position).Clear()
        dr.GetChildRows(position).SetCount(doctors.Count)
        BeautyBase.ReportTables.dt醫師工獎 = New BeautyBase.ReportDataSet.dt醫師工獎DataTable
        Dim dt = BeautyBase.ReportTables.dt醫師工獎
        For i As Integer = 0 To doctors.Count - 1
            Dim doctor_id = doctors(i).doctor_id
            Dim doctor_name = doctors(i).doctor_name
            Dim comm_total As Integer = 0
            Dim grr = gr.ChildBands(position).Rows(i)
            Dim drr As UltraDataRow = grr.ListObject
            Dim bonusRatio As Double = 1
            Dim sEmp = SummaryEmployee.FirstOrDefault(Function(p) p.emp_id = doctor_id)
            If sEmp IsNot Nothing Then
                If Not sEmp.BonusRatio.HasValue Then
                    sEmp.BonusRatio = 100
                End If

                bonusRatio = sEmp.BonusRatio / 100
            End If
            drr.SetCellValue("emp_name", doctor_name)
            grr.Cells("emp_name").Tag = doctor_id


            Dim doctorList = DoctorCommisions.Where(Function(p) p.doctor_id = doctor_id).ToList()

            If Not doctorList.Where(Function(p) Not (p.is_reviewed.HasValue AndAlso p.is_reviewed.Value)).Any Then
                drr.SetCellValue("is_reviewed", True)
            Else
                If Not doctorList.Where(Function(p) (p.is_reviewed.HasValue AndAlso p.is_reviewed.Value)).Any Then
                    drr.SetCellValue("is_reviewed", False)
                End If
                grr.Cells("is_reviewed").Appearance.BackColor = Drawing.Color.FromArgb(255, 255, 220, 220)
            End If

            Dim recordList = (From d In doctorList Select d.RecordID, d.order_num, d.cust_name, d.order_create_name).Distinct()

            drr.GetChildRows("record").Clear()
            drr.GetChildRows("record").SetCount(recordList.Count)

            For ii As Integer = 0 To recordList.Count - 1
                Dim doctor_count As Integer = 1
                'dt.Adddt醫師工獎Row()
                Dim detailDoctorItem As New CompanyDetailOperationDoctor
                collDetailDoctor.Add(detailDoctorItem)

                Dim comm_Rec As Integer = 0
                Dim grRec = grr.ChildBands("record").Rows(ii)
                Dim drRec As UltraDataRow = grRec.ListObject
                Dim last_execute_date As Date? = Nothing

                Dim RecordID = recordList(ii).RecordID
                Dim order_num = recordList(ii).order_num
                Dim cust_name = recordList(ii).cust_name
                Dim order_create_name = Trim(recordList(ii).order_create_name)

                Dim IsMerged As Boolean = False
                Dim ItemList = doctorList.Where(Function(p) p.RecordID = RecordID AndAlso p.order_num = order_num).ToList
                Dim RecordOrderItems = DoctorOrderItem.Where(Function(p) p.record_id.HasValue AndAlso p.record_id = RecordID).ToList()

                doctor_count = ItemList.Max(Function(p) p.doctor_count)

                Dim dcRec = ItemList(0)
                grRec.Tag = dcRec
                drRec.Tag = dcRec
                drRec.SetCellValue("log_count", ItemList.Count)
                last_execute_date = ItemList.Max(Function(p) p.execute_date)
                If last_execute_date.HasValue Then
                    drRec.SetCellValue("last_execute_date", last_execute_date.Value.ToString("yyyy年MM月dd日"))
                End If
                If RecordOrderItems.Count > 1 Then
                    drRec.SetCellValue("merged", True)
                Else
                    drRec.SetCellValue("merged", False)
                End If
                If Not ItemList(0).is_frequenter.HasValue Then
                    ItemList(0).is_frequenter = False
                End If
                Dim is_frequenter As Boolean = dcRec.is_frequenter
                Dim has_referral As Boolean = dcRec.has_referral

                If Not dcRec.perc_referral.HasValue Then
                    dcRec.perc_referral = 0
                End If
                Dim perc_referral As Double = dcRec.perc_referral.Value
                drRec.SetCellValue("perc_referral", perc_referral)

                Dim total_shared_payment = RecordOrderItems.Sum(Function(p) p.shared_payment)
                drRec.SetCellValue("shared_payment", total_shared_payment)
                grRec.Cells("shared_payment").ToolTipText = String.Format("醫師參與人數: {0}", doctor_count)

                Dim total_adj_shared_payment As Integer = 0
                Dim tip_total_adj_shared_payment As String = ""
                For Each oitm In RecordOrderItems
                    Dim shared_payment = oitm.shared_payment.Value
                    Dim sale_price = oitm.sale_price

                    For Each ritm In ItemList
                        Dim total_use_qty = ritm.total_use_qty
                        Dim use_qty = ritm.use_qty
                        Dim perc_use As Double = 0
                        Dim perc_use_s As String = "0"
                        If total_use_qty > 0 Then
                            perc_use = use_qty / total_use_qty
                            perc_use_s = String.Format("({0}/{1})", use_qty, total_use_qty)
                        End If
                        Dim adj_shared_payment As Integer = 0
                        adj_shared_payment = shared_payment * perc_use
                        If doctor_count > 0 Then
                            total_adj_shared_payment += Math.Round(adj_shared_payment / doctor_count, 0)
                        Else
                            total_adj_shared_payment += adj_shared_payment
                        End If

                        If String.IsNullOrEmpty(tip_total_adj_shared_payment) Then
                            tip_total_adj_shared_payment = String.Format("收款分配{0}*消耗數量/銷售數量({1})", shared_payment, perc_use_s)
                        Else
                            tip_total_adj_shared_payment &= " + " & String.Format("收款分配{0}*消耗數量/銷售數量({1})", shared_payment, perc_use_s)
                        End If

                        If doctor_count > 1 Then
                            tip_total_adj_shared_payment = String.Format("{0}/醫生數:{1}人", tip_total_adj_shared_payment, doctor_count)
                        End If
                    Next
                Next
                '業績認列比率
                total_adj_shared_payment = Math.Round(total_adj_shared_payment * bonusRatio, 0)

                tip_total_adj_shared_payment = String.Format("{0} [業績認列比率:{1}]", tip_total_adj_shared_payment, bonusRatio.ToString("0%"))
                drRec.SetCellValue("adj_shared_payment", total_adj_shared_payment)
                If doctor_count > 1 Then
                    grRec.Cells("adj_shared_payment").Appearance.BackColor = Drawing.Color.FromArgb(255, 255, 204, 204)
                End If

                grRec.Cells("adj_shared_payment").ToolTipText = tip_total_adj_shared_payment

                drRec.SetCellValue("record_id", RecordID)
                drRec.SetCellValue("order_num", order_num)
                drRec.SetCellValue("cust_name", cust_name)

                If dcRec.is_frequenter Then
                    drRec.SetCellValue("cust_type", "舊客")
                Else
                    drRec.SetCellValue("cust_type", "新客")
                End If
                drRec.SetCellValue("referral", has_referral)

                If Not ItemList.Where(Function(p) Not (p.is_reviewed.HasValue AndAlso p.is_reviewed.Value)).Any Then
                    drRec.SetCellValue("is_reviewed", True)
                Else
                    If Not ItemList.Where(Function(p) (p.is_reviewed.HasValue AndAlso p.is_reviewed.Value)).Any Then
                        drRec.SetCellValue("is_reviewed", False)
                    End If
                    grRec.Cells("is_reviewed").Appearance.BackColor = Drawing.Color.FromArgb(255, 255, 220, 220)
                End If

                drRec.GetChildRows("order_item").Clear()
                drRec.GetChildRows("order_item").SetCount(RecordOrderItems.Count)

                Dim anesthesia_cost As Integer = 0
                Dim exam_fee As Integer = 0
                Dim prod_cost As Integer = 0
                Dim part_count As Integer = 0
                Dim single_count As Integer = 0
                Dim total_volume As Double = 0

                Dim is_reviewed_ordItem As Boolean = False
                If Not ItemList.Where(Function(p) Not (p.is_reviewed.HasValue AndAlso p.is_reviewed.Value)).Any Then
                    is_reviewed_ordItem = True
                End If
                If chkIgnore.Checked Then
                    is_reviewed_ordItem = True
                End If

                drRec.GetChildRows("record_item").Clear()
                drRec.GetChildRows("record_item").SetCount(ItemList.Count)

                Dim execute_dates As New List(Of Date)
                Dim periods As New List(Of String)
                Dim recordDoctorCount As Integer = 1

                '記錄單明細
                For iii As Integer = 0 To ItemList.Count - 1
                    Dim grRItem = grRec.ChildBands("record_item").Rows(iii)
                    Dim drRItem As UltraDataRow = grRItem.ListObject
                    Dim dcRItem = ItemList(iii)
                    Dim recordItemID As Integer = dcRItem.RecordItemID

                    Dim is_reviewed_dc As Boolean = False
                    If Not dcRItem.doctor_count.HasValue Then
                        dcRItem.doctor_count = 0
                    End If
                    recordDoctorCount = dcRItem.doctor_count.Value

                    grRItem.Tag = dcRItem
                    drRItem.Tag = dcRItem
                    If dcRItem.execute_date.HasValue Then
                        drRItem.SetCellValue("execute_date", dcRItem.execute_date.Value.ToString("yyyy年MM月dd日"))
                        execute_dates.Add(dcRItem.execute_date.Value)
                    End If
                    drRItem.SetCellValue("doctor_execute_time_from", dcRItem.doctor_execute_time_from)
                    drRItem.SetCellValue("doctor_execute_time_end", dcRItem.doctor_execute_time_end)
                    periods.Add(String.Format("{0}-{1}", dcRItem.doctor_execute_time_from, dcRItem.doctor_execute_time_end))

                    drRItem.SetCellValue("total_hours", dcRItem.total_hours)
                    drRItem.SetCellValue("doctor_actual_unit", dcRItem.doctor_actual_unit)
                    drRItem.SetCellValue("doctor_actual_qty", dcRItem.doctor_actual_qty)
                    drRItem.SetCellValue("doctor_count_part", dcRItem.doctor_count_part)
                    If Not dcRItem.anesthesia_cost.HasValue Then
                        dcRItem.anesthesia_cost = 0
                    End If
                    If Not dcRItem.exam_fee.HasValue Then
                        dcRItem.exam_fee = 0
                    End If
                    If Not dcRItem.prod_cost.HasValue Then
                        dcRItem.prod_cost = 0
                    End If
                    If recordDoctorCount > 1 Then
                        dcRItem.anesthesia_cost = Math.Round(dcRItem.anesthesia_cost.Value / recordDoctorCount, 0)
                        dcRItem.exam_fee = Math.Round(dcRItem.exam_fee.Value / recordDoctorCount, 0)
                        dcRItem.prod_cost = Math.Round(dcRItem.prod_cost.Value / recordDoctorCount, 0)
                    End If
                    drRItem.SetCellValue("anesthesia_cost", dcRItem.anesthesia_cost)
                    drRItem.SetCellValue("exam_fee", dcRItem.exam_fee)
                    drRItem.SetCellValue("prod_cost", dcRItem.prod_cost)

                    drRItem.SetCellValue("doctor_count", dcRItem.doctor_count)



                    If Not dcRItem.is_reviewed.HasValue Then
                        dcRItem.is_reviewed = False
                    End If
                    is_reviewed_dc = dcRItem.is_reviewed.Value

                    drRItem.SetCellValue("is_reviewed", dcRItem.is_reviewed)
                    If Not dcRItem.is_reviewed Then
                        grRItem.Cells("is_reviewed").Appearance.BackColor = Drawing.Color.FromArgb(255, 255, 220, 220)
                    End If
                    If Not dcRItem.doctor_actual_qty.HasValue Then
                        dcRItem.doctor_actual_qty = 0
                    End If
                    If chkIgnore.Checked Then
                        is_reviewed_dc = True
                    End If
                    If is_reviewed_dc Then
                        anesthesia_cost += dcRItem.anesthesia_cost
                        exam_fee += dcRItem.exam_fee
                        prod_cost += dcRItem.prod_cost
                        part_count += dcRItem.doctor_count_part
                        single_count += dcRItem.doctor_actual_qty
                        total_volume += dcRItem.doctor_actual_qty

                    End If
                    drRItem.SetCellValue("use_qty", dcRItem.use_qty)
                    grRItem.Update()
                Next

                Dim item_names As New List(Of String)
                Dim total_adj_sharedpayment As Integer = 0
                Dim s_doctor_name As String = doctor_name
                If doctor_count > 1 Then
                    s_doctor_name &= "+" & (doctor_count - 1).ToString()
                End If

                Dim perc_p As Integer? = Nothing
                Dim volume_p As Double? = Nothing
                Dim volume_comm_p As Integer? = Nothing
                Dim part_p As Integer? = Nothing
                Dim part_comm_p As Integer? = Nothing

                For iii As Integer = 0 To RecordOrderItems.Count - 1
                    Dim comm_RecItem As Integer = 0
                    Dim grOrd = grRec.ChildBands("order_item").Rows(iii)
                    Dim drOrd As UltraDataRow = grOrd.ListObject
                    Dim dcOrd = RecordOrderItems(iii)
                    Dim heal_item_no = dcOrd.heal_item_no
                    Dim sale_type As String = dcOrd.sale_type
                    comm_RecItem = 0
                    Dim orderNum = dcOrd.order_num
                    If orderNum.Contains("22151") Then
                        Dim breakpoint As String = ""
                    End If

                    grOrd.Tag = dcOrd
                    drOrd.Tag = dcOrd
                    drOrd.SetCellValue("sale_type_name", dcOrd.sale_type_name)
                    drOrd.SetCellValue("heal_detail_no", dcOrd.heal_detail_no)
                    drOrd.SetCellValue("full_name", dcOrd.full_name)
                    item_names.Add(dcOrd.full_name)

                    Dim sale_price As Integer = dcOrd.sale_price

                    drOrd.SetCellValue("sale_price", dcOrd.sale_price)
                    'drOrd.SetCellValue("qty", dcOrd.qty)

                    Dim sale_qty As Double = ItemList(0).total_use_qty
                    drOrd.SetCellValue("total_use_qty", sale_qty)

                    Dim total_useqty = ItemList.Sum(Function(p) p.use_qty)
                    Dim total_use_qty As Integer = 0
                    If ItemList.Count > 0 Then
                        total_use_qty = ItemList(0).total_use_qty
                    End If
                    drOrd.SetCellValue("use_qty", total_useqty)
                    If Not dcOrd.shared_payment.HasValue Then
                        dcOrd.shared_payment = 0
                    End If
                    Dim shared_payment = Math.Round(dcOrd.shared_payment.Value, 0)

                    drOrd.SetCellValue("shared_payment", shared_payment)
                    grOrd.Cells("shared_payment").ToolTipText = String.Format("醫師參與人數: {0}", doctor_count)

                    Dim adj_sharedpayment As Integer = 0
                    Dim shared_credit_cost As Integer = dcOrd.shared_credit_cost
                    Dim adj_credit As Integer = 0
                    Dim tip_adj_sharedpayment As String = ""
                    Dim tip_shared_credit_cost As String = ""
                    Dim tip_shared_free As String = ""
                    Dim adj_free As Integer = 0
                    Dim shared_free_cost As Integer = dcOrd.shared_free_cost

                    Dim perc_use As Double = 0
                    Dim perc_use_s As String = 0
                    If total_use_qty > 0 Then
                        perc_use = total_useqty / total_use_qty
                        perc_use_s = String.Format("({0}/{1})", total_useqty, total_use_qty)
                    End If
                    If sale_qty > 0 Then
                        If doctor_count > 0 Then
                            adj_sharedpayment = (Math.Round(shared_payment / doctor_count, 0) * total_useqty) / sale_qty
                        Else
                            adj_sharedpayment = (shared_payment * total_useqty) / sale_qty
                        End If

                    Else
                        adj_sharedpayment = 0
                    End If
                    tip_adj_sharedpayment = String.Format("(收款分配{0}x消耗數量{1})/銷售數量{2}", shared_payment, total_useqty, sale_qty)

                    If doctor_count > 1 Then
                        tip_adj_sharedpayment = String.Format("{0}/醫生數:{1}人", tip_adj_sharedpayment, doctor_count)
                    End If

                    '業績認列比率
                    adj_sharedpayment = Math.Round(adj_sharedpayment * bonusRatio, 0)
                    tip_adj_sharedpayment = String.Format("{0} [業績認列比率:{1}]", tip_adj_sharedpayment, bonusRatio.ToString("0%"))

                    adj_credit = shared_credit_cost * perc_use
                    tip_shared_credit_cost = String.Format("{0}x{1}", shared_credit_cost, perc_use_s)

                    adj_free = shared_free_cost * perc_use
                    tip_shared_free = String.Format("{0}(底價)x{1}", shared_free_cost, perc_use_s)

                    total_adj_sharedpayment += adj_sharedpayment
                    drOrd.SetCellValue("adj_sharedpayment", adj_sharedpayment)
                    If doctor_count > 1 Then
                        grOrd.Cells("adj_sharedpayment").Appearance.BackColor = Drawing.Color.FromArgb(255, 255, 204, 204)
                    End If
                    grOrd.Cells("adj_sharedpayment").ToolTipText = tip_adj_sharedpayment

                    drOrd.SetCellValue("shared_credit_cost", adj_credit)
                    grOrd.Cells("shared_credit_cost").ToolTipText = tip_shared_credit_cost
                    drOrd.SetCellValue("shared_free_cost", adj_free)
                    grOrd.Cells("shared_free_cost").ToolTipText = tip_shared_free

                    Dim referral As Integer = 0
                    If has_referral Then
                        referral = adj_sharedpayment * perc_referral
                    End If

                    If perm.enable_modify Then
                        grOrd.Cells("shared_referral").Activation = Activation.AllowEdit
                        grOrd.Cells("shared_referral").Appearance.BackColor = Drawing.Color.FromArgb(255, 204, 255, 204)
                    Else
                        grOrd.Cells("shared_referral").Activation = Activation.NoEdit
                        grOrd.Cells("shared_referral").Appearance.BackColor = Drawing.Color.Transparent
                    End If

                    If False Then 'dcOrd.shared_referral.HasValue Then
                        drOrd.SetCellValue("shared_referral", dcOrd.shared_referral.Value)
                        Dim tip_shared_referral As String = "電腦轉介(修正)" 'String.Format("原轉介分攤金額({0})=>手動變更轉介分攤金額({1})" & vbCrLf & vbCrLf & "還原原計算值: 輸入-1,儲存後並重新載入", referral, dcOrd.shared_referral.HasValue)
                        grOrd.Cells("shared_referral").ToolTipText = tip_shared_referral
                        grOrd.Cells("shared_referral").Appearance.BackColor = Drawing.Color.FromArgb(255, 255, 192, 192)
                        referral = dcOrd.shared_referral.Value
                    Else
                        drOrd.SetCellValue("shared_referral", referral)
                        Dim tip_shared_referral As String = String.Format("分攤後收款分配({0}) * 轉介分攤比率({1})", adj_sharedpayment, perc_referral.ToString("#,##0%"))
                        grOrd.Cells("shared_referral").ToolTipText = tip_shared_referral
                    End If

                    Dim commR = DoctorCommTable.Where(Function(p) p.heal_item_no = heal_item_no _
                                              AndAlso p.emp_id = doctor_id).FirstOrDefault
                    Dim comm_type_name As String = "未設定"
                    Dim comm_type As String = ""
                    Dim perc_comm As Double? = 0


                    If commR IsNot Nothing Then
                        If commR.perc.HasValue AndAlso commR.perc.Value > 0 Then
                            comm_type_name = "金額比率"
                            comm_type = "R"
                            perc_comm = commR.perc / 100
                            If Not perc_p.HasValue Then
                                perc_p = commR.perc
                            End If
                            drOrd.SetCellValue("perc_comm", perc_comm)

                            Dim adj_shared_payment As Integer = adj_sharedpayment - adj_free - adj_credit
                            If iii = 0 Then
                                adj_shared_payment -= anesthesia_cost
                                adj_shared_payment -= exam_fee
                                adj_shared_payment -= prod_cost
                            End If
                            drOrd.SetCellValue("adj_shared_payment", adj_shared_payment)

                            If is_reviewed_ordItem Then
                                comm_RecItem = adj_shared_payment * perc_comm
                            Else
                                comm_RecItem = 0
                            End If


                            FadeoutUnusedColumns(grOrd, "R")
                        ElseIf commR.unit_bonus.HasValue AndAlso commR.unit_bonus.Value > 0 Then
                            comm_type_name = "計量"
                            comm_type = "V"
                            Dim volume_comm = commR.unit_bonus.Value
                            drOrd.SetCellValue("volume", total_volume)
                            drOrd.SetCellValue("volume_comm", commR.unit_bonus.Value)

                            If adj_sharedpayment > 0 Then
                                comm_RecItem = volume_comm * total_volume
                            Else
                                If sale_type = "R" Then
                                    comm_RecItem = volume_comm * total_volume
                                Else
                                    comm_RecItem = 0
                                End If
                            End If

                            FadeoutUnusedColumns(grOrd, comm_type)
                            If Not volume_p.HasValue Then
                                volume_p = 0
                            End If
                            volume_p += total_volume
                            If Not volume_comm_p.HasValue Then
                                volume_comm_p = volume_comm
                            End If
                        ElseIf commR.parts_bonus.HasValue AndAlso commR.parts_bonus.Value > 0 Then
                            comm_type_name = "計部位"
                            comm_type = "P"
                            Dim part_comm = commR.parts_bonus.Value
                            drOrd.SetCellValue("part_comm", commR.parts_bonus.Value)
                            drOrd.SetCellValue("part_count", part_count)

                            If adj_sharedpayment > 0 Then
                                comm_RecItem = part_comm * part_count
                            Else
                                If sale_type = "R" Then
                                    comm_RecItem = part_comm * part_count
                                Else
                                    comm_RecItem = 0
                                End If
                            End If

                            FadeoutUnusedColumns(grOrd, comm_type)
                            If Not part_p.HasValue Then
                                part_p = 0
                            End If
                            part_p += part_count
                            If Not part_comm_p.HasValue Then
                                part_comm_p = part_comm
                            End If
                        ElseIf commR.single_bonus.HasValue AndAlso commR.single_bonus.Value > 0 Then
                            comm_type_name = "計次"
                            comm_type = "S"
                            Dim single_comm = commR.single_bonus.Value
                            drOrd.SetCellValue("single_comm", commR.single_bonus.Value)
                            drOrd.SetCellValue("single_count", single_count)

                            If adj_sharedpayment > 0 Then
                                comm_RecItem = single_comm * single_count
                            Else
                                If sale_type = "R" Then
                                    comm_RecItem = single_comm * single_count
                                Else
                                    comm_RecItem = 0
                                End If
                            End If
                            FadeoutUnusedColumns(grOrd, comm_type)
                        End If
                    End If
                    drOrd.SetCellValue("comm_type_name", comm_type_name)
                    drOrd.SetCellValue("comm_type", comm_type)

                    drOrd.SetCellValue("comm", comm_RecItem)
                    If Not is_reviewed_ordItem Then
                        grOrd.Cells("comm").Appearance.BackColor = Drawing.Color.FromArgb(255, 255, 220, 220)
                        grOrd.Cells("comm").ToolTipText = "含有未審核的項目"
                    End If
                    'comm_Rec += comm_RecItem


                    grOrd.Update()
                Next

                Dim cost As Integer = 0
                Dim total_cost As Integer = 0
                Dim total_net As Integer = 0

                Dim hasRedo As Boolean = False
                If RecordOrderItems.Where(Function(p) p.sale_type = "REDO").Any Then
                    hasRedo = True
                End If



                For Each grOrd In grRec.ChildBands("order_item").Rows
                    Dim comm_RecItem As Integer = 0
                    Dim drOrd As UltraDataRow = grOrd.ListObject
                    Dim dcOrd As sp_doctor_Record_OrderItem_TempResult = drOrd.Tag
                    Dim heal_detail_no As String = dcOrd.heal_detail_no
                    Dim heal_no As String = heal_detail_no.Substring(0, 2)
                    Dim operation_code As String() = New String() {"01", "02"}
                    '組合療程項目的pkey
                    Dim recordItemID As Guid = dcOrd.record_item_id

                    Dim comm_type = drOrd.GetCellValue("comm_type")
                    Dim adj_sharedpayment = drOrd.GetCellValue("adj_sharedpayment")
                    Dim perc As Double = 0
                    Dim sale_type As String = Trim(dcOrd.sale_type & "").ToUpper()

                    If total_adj_sharedpayment > 0 Then
                        perc = Math.Round(adj_sharedpayment / total_adj_sharedpayment, 2)
                    End If
                    If sale_type = "R" Then
                        perc = 1 / RecordOrderItems.Count
                    End If

                    Dim adj_anesthesia_cost As Integer = anesthesia_cost * perc
                    Dim adj_exam_fee As Integer = exam_fee * perc

                    '將消耗成本放在組合療程項目裡 1/20/2024
                    'Dim adj_prod_cost As Integer = prod_cost * perc
                    If Not dcOrd.prod_cost.HasValue Then
                        dcOrd.prod_cost = 0
                    End If
                    Dim adj_prod_cost As Integer = dcOrd.prod_cost.Value

                    Dim shared_credit_cost = drOrd.GetCellValue("shared_credit_cost")
                    Dim shared_free_cost = drOrd.GetCellValue("shared_free_cost")
                    Dim shared_referral = drOrd.GetCellValue("shared_referral")

                    drOrd.SetCellValue("shared_anethesia_cost", adj_anesthesia_cost)
                    drOrd.SetCellValue("shared_exam_fee", adj_exam_fee)

                    drOrd.SetCellValue("shared_prod_cost", adj_prod_cost)

                    Dim adj_shared_payment As Integer = 0

                    If Not operation_code.Contains(heal_no) Then
                        '非手術類, 不扣成本, 不只贈品不用分攤
                        shared_credit_cost = 0
                        shared_free_cost = 0
                        adj_prod_cost = 0
                        adj_anesthesia_cost = 0
                        adj_exam_fee = 0
                        shared_referral = 0

                        tip_total_adj_shared_payment = String.Format("淨收款分配 = 分攤後收款分配:{0} **非手術類項目, 不需攤提成本**", adj_sharedpayment)

                        'tip_total_adj_shared_payment = String.Format("分攤後收款分配:{0} - 信用卡成本:{1} - 贈品成本:{2}(非手術類) - 消耗成本:{3} - 麻醉成本:{4} - 轉介分配:{5}", adj_sharedpayment _
                        '                                                     , shared_credit_cost _
                        '                                                     , shared_free_cost _
                        '                                                     , adj_prod_cost _
                        '                                                     , adj_anesthesia_cost _
                        '                                                     , shared_referral)
                    Else
                        tip_total_adj_shared_payment = String.Format("淨收款分配 = 分攤後收款分配:{0} - 信用卡成本:{1} - 贈品成本:{2} - 消耗成本:{3} - 麻醉成本:{4} - 檢驗費用:{6} - 轉介分配:{5}", adj_sharedpayment _
                                                                             , shared_credit_cost _
                                                                             , shared_free_cost _
                                                                             , adj_prod_cost _
                                                                             , adj_anesthesia_cost _
                                                                             , shared_referral _
                                                                             , adj_exam_fee)
                    End If

                    cost = shared_credit_cost + shared_free_cost + adj_anesthesia_cost + adj_exam_fee + adj_prod_cost + shared_referral

                    total_cost += cost

                    adj_shared_payment = (adj_sharedpayment - cost)
                    total_net += adj_shared_payment

                    grOrd.Cells("adj_shared_payment").ToolTipText = tip_total_adj_shared_payment
                    drOrd.SetCellValue("adj_shared_payment", adj_shared_payment)


                    Select Case comm_type
                        Case "R"
                            Dim perc_comm As Double = drOrd.GetCellValue("perc_comm")
                            comm_RecItem = adj_shared_payment * perc_comm
                        Case Else
                            comm_RecItem = drOrd.GetCellValue("comm")
                    End Select

                    '忽略is_reviwed
                    If Not chkIgnore.Checked Then
                        Dim total_use_qty = ItemList.Sum(Function(p) p.use_qty)
                        Dim reviewed_qty = ItemList.Where(Function(p) p.is_reviewed.HasValue AndAlso p.is_reviewed.Value).Sum(Function(p) p.use_qty)
                        If total_use_qty > 0 Then
                            comm_RecItem = comm_RecItem * (reviewed_qty / total_use_qty)
                        Else
                            comm_RecItem = 0
                        End If
                    End If

                    drOrd.SetCellValue("comm", comm_RecItem)

                    comm_Rec += comm_RecItem
                Next

                drRec.SetCellValue("comm", comm_Rec)
                comm_total += comm_Rec

                Dim s_execute_date As String = ""
                If execute_dates.Count > 0 Then
                    s_execute_date = String.Join(vbCrLf, execute_dates.Select(Function(p) p.ToString("yyyy/MM/dd")).ToArray)
                End If
                Dim s_period As String = ""
                If periods.Count > 0 Then
                    s_period = String.Join(vbCrLf, periods.ToArray)
                End If
                Dim item_name As String = ""
                If item_names.Count > 0 Then
                    item_name = String.Join(vbCrLf, item_names.ToArray())
                End If



                Dim s_perc As String = ""
                Dim s_part_qty As String = ""
                Dim s_part_bonus As String = ""
                Dim s_volume_qty As String = ""
                Dim s_volume_bonus As String = ""
                If perc_p.HasValue Then
                    s_perc = perc_p & "%"
                End If
                If part_p.HasValue Then
                    s_part_qty = part_p
                End If
                If part_comm_p.HasValue Then
                    s_part_bonus = part_comm_p
                End If
                If volume_p.HasValue Then
                    s_volume_qty = volume_p
                End If
                If volume_comm_p.HasValue Then
                    s_volume_bonus = volume_comm_p
                End If

                Dim moreCommRatio As Boolean = False
                If grRec.ChildBands("order_item").Rows.Select(Function(gr1) gr1.GetCellValue("perc_comm")).Distinct.Count > 1 Then
                    moreCommRatio = True
                End If



                If moreCommRatio Then

                    For Each grOrd In grRec.ChildBands("order_item").Rows
                        Dim comm_RecItem As Integer = 0
                        Dim drOrd As UltraDataRow = grOrd.ListObject
                        Dim dcOrd As sp_doctor_Record_OrderItem_TempResult = drOrd.Tag
                        Dim heal_detail_no As String = dcOrd.heal_detail_no
                        Dim heal_no As String = heal_detail_no.Substring(0, 2)
                        Dim operation_code As String() = New String() {"01", "02"}
                        '組合療程項目的pkey
                        Dim recordItemID As Guid = dcOrd.record_item_id

                        Dim adj_sharedpayment = drOrd.GetCellValue("adj_sharedpayment")
                        Dim perc As Double = 0
                        Dim sale_type As String = Trim(dcOrd.sale_type & "").ToUpper()



                        If Not dcOrd.prod_cost.HasValue Then
                            dcOrd.prod_cost = 0
                        End If

                        Dim shared_credit_cost = drOrd.GetCellValue("shared_credit_cost")
                        Dim shared_free_cost = drOrd.GetCellValue("shared_free_cost")
                        Dim adj_anesthesia_cost = drOrd.GetCellValue("shared_anethesia_cost")
                        Dim adj_exam_fee As Integer = drOrd.GetCellValue("shared_exam_fee")
                        Dim adj_prod_cost As Integer = drOrd.GetCellValue("shared_prod_cost")
                        Dim shared_referral = drOrd.GetCellValue("shared_referral")

                        cost = shared_credit_cost +
                            shared_free_cost +
                            adj_anesthesia_cost +
                            adj_exam_fee +
                            adj_prod_cost +
                            shared_referral

                        Try
                            If drOrd.GetCellValue("perc_comm") Is DBNull.Value Then
                                s_perc = ""

                                _ErrorMessages.Add(New ErrorMessage() With {.UserName = doctor_name, .Topic = "計獎方式", .Message = "未設定", .ParentRow = grOrd})
                            Else
                                s_perc = drOrd.GetCellValue("perc_comm") * 100 & "%"
                            End If

                            s_part_qty = IIf(drOrd.GetCellValue("part_count") Is DBNull.Value, "", drOrd.GetCellValue("part_count"))
                            s_part_bonus = IIf(drOrd.GetCellValue("part_comm") Is DBNull.Value, "", drOrd.GetCellValue("part_comm"))

                            s_volume_qty = IIf(drOrd.GetCellValue("volume") Is DBNull.Value, "", drOrd.GetCellValue("volume"))

                            s_volume_bonus = IIf(drOrd.GetCellValue("volume_comm") Is DBNull.Value, "", drOrd.GetCellValue("volume_comm"))

                            dt.Adddt醫師工獎Row(order_num:=order_num _
                            , cust_name:=cust_name _
                            , executive_date:=s_execute_date _
                            , period:=s_period _
                            , item_name:=drOrd.GetCellValue("full_name") _
                            , doctor_name:=s_doctor_name _
                            , order_create_name:=order_create_name _
                            , shared_payment:=drOrd.GetCellValue("shared_payment") _
                            , cost:=cost _
                            , net_amout:=drOrd.GetCellValue("adj_shared_payment") _
                            , ratio:=s_perc _
                            , part_qty:=s_part_qty _
                            , part_bonus:=s_part_bonus _
                            , volume_qty:=s_volume_qty _
                            , volume_bonus:=s_volume_bonus _
                            , bonus:=drOrd.GetCellValue("comm") _
                            , clinic_fee:="" _
                            , doctor_id:=doctor_id)
                        Catch ex As Exception
                            Dim msg As String = ex.Message
                        End Try


                    Next
                Else
                    dt.Adddt醫師工獎Row(order_num:=order_num _
                    , cust_name:=cust_name _
                    , executive_date:=s_execute_date _
                    , period:=s_period _
                    , item_name:=item_name _
                    , doctor_name:=s_doctor_name _
                    , order_create_name:=order_create_name _
                    , shared_payment:=total_adj_shared_payment _
                    , cost:=total_cost _
                    , net_amout:=total_net _
                    , ratio:=s_perc _
                    , part_qty:=s_part_qty _
                    , part_bonus:=s_part_bonus _
                    , volume_qty:=s_volume_qty _
                    , volume_bonus:=s_volume_bonus _
                    , bonus:=comm_Rec _
                    , clinic_fee:="" _
                    , doctor_id:=doctor_id)

                End If
                grRec.Update()


                detailDoctorItem.Pkey = Guid.NewGuid()
                detailDoctorItem.ReportYear = comm_year
                detailDoctorItem.ReportMonth = comm_month
                detailDoctorItem.PositionID = 1
                detailDoctorItem.PositionName = position
                detailDoctorItem.EmpID = doctor_id
                detailDoctorItem.EmpName = doctor_name

                detailDoctorItem.LastExecuteDate = drRec.GetCellValue("last_execute_date")
                detailDoctorItem.SharedPayment = drRec.GetCellValue("shared_payment")
                detailDoctorItem.AdjSharedPayment = drRec.GetCellValue("adj_shared_payment")
                detailDoctorItem.RecordId = drRec.GetCellValue("record_id")
                detailDoctorItem.OrderNum = drRec.GetCellValue("order_num")
                detailDoctorItem.CustName = drRec.GetCellValue("cust_name")
                detailDoctorItem.CustType = drRec.GetCellValue("cust_type")
                detailDoctorItem.Referral = drRec.GetCellValue("referral")
                If drRec.GetCellValue("is_reviewed") IsNot DBNull.Value Then
                    detailDoctorItem.IsReviewed = drRec.GetCellValue("is_reviewed")
                End If
                detailDoctorItem.Comm = drRec.GetCellValue("Comm")
                detailDoctorItem.Merged = drRec.GetCellValue("merged")
                detailDoctorItem.LogCount = drRec.GetCellValue("log_count")
                detailDoctorItem.PercReferral = drRec.GetCellValue("perc_referral")
                detailDoctorItem.CreateDate = DateTime.Now
                detailDoctorItem.CreateUser = CurrentUser.instance.LoginInfo.emp_name
            Next
            drr.SetCellValue("comm", comm_total)
            grr.Update()

            Dim coll As New CompanySummaryOperation
            With coll
                .Pkey = Guid.NewGuid
                .ReportYear = comm_year
                .ReportMonth = comm_month
                .PositionID = 1
                .PositionName = position
                .EmpID = doctor_id
                .EmpName = doctor_name ' drr.GetCellValue("emp_name")
                .TotalAmount = drr.GetCellValue("comm")
                .CreateUser = CurrentUser.instance.LoginInfo.emp_name
                .CreateDate = DateTime.Now
            End With
            collOperations.Add(coll)

        Next

        position = "護理師"
        Dim nurses = (From n In NurseHoursList Select n.nurse_id, n.nurse_name).Distinct()
        dr.GetChildRows(position).Clear()
        dr.GetChildRows(position).SetCount(nurses.Count)

        Dim ReviewIgnored As Boolean = chkIgnore.Checked
        For i As Integer = 0 To nurses.Count - 1

            Dim grr = gr.ChildBands(position).Rows(i)
            Dim drr As UltraDataRow = grr.ListObject
            Dim nurse_id = nurses(i).nurse_id
            Dim nurse_name = nurses(i).nurse_name
            drr.SetCellValue("emp_name", nurse_name)

            Dim NurseList = NurseHoursList.Where(Function(p) p.nurse_id = nurse_id).ToList()
            Dim serviceList = NurseList.Where(Function(p) p.is_reviewed.HasValue AndAlso (ReviewIgnored OrElse p.is_reviewed.Value)).ToList()

            Dim serviceHours = serviceList.Select(Function(p) p.service_hours).Sum()
            Dim payPerHour As Integer ' = NurseList(0).pay_per_hour
            'Dim servicePay = serviceList.Select(Function(p) p.service_hours).Sum()
            Dim servicePay As Integer = serviceList.Sum(Function(p) Convert.ToInt32(p.service_hours * p.pay_per_hour)) '= Convert.ToInt32(service_hours * payPerHour)

            drr.SetCellValue("service_hours", serviceHours)
            'drr.SetCellValue("pay_per_hour", payPerHour)
            drr.SetCellValue("service_pay", servicePay)

            If Not NurseList.Where(Function(p) Not (p.is_reviewed.HasValue AndAlso p.is_reviewed.Value)).Any Then
                drr.SetCellValue("is_reviewed", True)
            Else
                If Not NurseList.Where(Function(p) (p.is_reviewed.HasValue AndAlso p.is_reviewed.Value)).Any Then
                    drr.SetCellValue("is_reviewed", False)
                End If
                grr.Cells("is_reviewed").Appearance.BackColor = Drawing.Color.FromArgb(255, 255, 220, 220)
            End If
            'drr.SetCellValue("total_perf", total_group_net_perf)

            drr.GetChildRows("detail2").Clear()
            drr.GetChildRows("detail2").SetCount(NurseList.Count)
            For ii As Integer = 0 To NurseList.Count - 1
                Dim grd = grr.ChildBands("detail2").Rows(ii)
                Dim drd As UltraDataRow = grd.ListObject
                Dim dc = NurseList(ii)
                payPerHour = dc.pay_per_hour
                serviceHours = dc.service_hours
                servicePay = payPerHour * serviceHours

                grd.Tag = dc
                drd.Tag = dc
                drd.SetCellValue("execute_date", dc.execute_date.Value.ToString("yyyy年MM月dd日"))
                drd.SetCellValue("cust_name", dc.cust_name)
                drd.SetCellValue("doctor_name", dc.doctor_name)
                drd.SetCellValue("order_num", dc.order_num)
                drd.SetCellValue("detail_name", dc.detail_name)
                drd.SetCellValue("service_period", dc.execute_period)
                drd.SetCellValue("service_hours", serviceHours)
                drd.SetCellValue("pay_per_hour", payPerHour)
                If Not dc.is_reviewed.HasValue Then
                    dc.is_reviewed = False
                End If
                drd.SetCellValue("is_reviewed", dc.is_reviewed)

                If ReviewIgnored OrElse dc.is_reviewed Then

                    drd.SetCellValue("service_pay", servicePay)
                    drd.SetCellValue("service_hours_reviewed", serviceHours)
                Else
                    drd.SetCellValue("service_pay", 0)
                    drd.SetCellValue("service_hours_reviewed", 0)
                End If
                If Not dc.is_reviewed Then
                    grd.Cells("is_reviewed").Appearance.BackColor = Drawing.Color.FromArgb(255, 255, 220, 220)
                End If
                grd.Update()

                Dim detailNurseAssist As New CompanyDetailOperationNurseAssist
                collDetailNurseAssist.Add(detailNurseAssist)

                With detailNurseAssist
                    .Pkey = Guid.NewGuid()
                    .ReportYear = comm_year
                    .ReportMonth = comm_month
                    .PositionID = 2
                    .PositionName = "護理師跟診"
                    .EmpID = nurse_id
                    .EmpName = nurse_name

                    .ExecuteDate = drd.GetCellValue("execute_date")
                    .CustName = drd.GetCellValue("cust_name")
                    .DoctorName = drd.GetCellValue("doctor_name")
                    .OrderNum = drd.GetCellValue("order_num")
                    .DetailName = drd.GetCellValue("detail_name")
                    .ServicePeriod = drd.GetCellValue("service_period")
                    .ServiceHours = drd.GetCellValue("service_hours")
                    .ServicePay = drd.GetCellValue("service_pay")
                    If drd.GetCellValue("is_reviewed") IsNot DBNull.Value Then
                        .IsReviewed = drd.GetCellValue("is_reviewed")
                    End If

                    .PayPerHour = drd.GetCellValue("pay_per_hour")
                    .ServiceHoursReviewed = drd.GetCellValue("service_hours_reviewed")
                    .CreateDate = DateTime.Now
                    .CreateUser = CurrentUser.instance.LoginInfo.emp_name
                End With
            Next
            grr.Update()

            Dim coll As New CompanySummaryOperation
            With coll
                .Pkey = Guid.NewGuid
                .ReportYear = comm_year
                .ReportMonth = comm_month
                .PositionID = 2
                .PositionName = "護理師跟診"
                .EmpID = nurse_id
                .EmpName = nurse_name 'drr.GetCellValue("emp_name")
                .TotalAmount = drr.GetCellValue("service_pay")
                .CreateUser = CurrentUser.instance.LoginInfo.emp_name
                .CreateDate = DateTime.Now
            End With
            collOperations.Add(coll)
        Next

        position = "美容師"
        InitGrid(position)
        Dim practitioners = (From p In RecordServiceList Order By p.practitioner_name Select p.practitioner_id, p.practitioner_name).Distinct()
        dr.GetChildRows(position).Clear()
        dr.GetChildRows(position).SetCount(practitioners.Count)
        For i As Integer = 0 To practitioners.Count - 1
            Dim grr = gr.ChildBands(position).Rows(i)
            Dim drr As UltraDataRow = grr.ListObject

            Dim dc = practitioners(i)
            Dim practitioner_id = dc.practitioner_id
            Dim practitioner_name = dc.practitioner_name

            grr.Tag = dc
            drr.Tag = dc
            drr.SetCellValue("emp_name", practitioner_name)

            Dim serviceList = RecordServiceList.Where(Function(p) p.practitioner_id = practitioner_id).ToList()
            serviceList = (From s In serviceList Order By s.cust_name, s.order_num, s.execute_date, s.service_name).ToList()
            Dim total_bonus As Integer = 0
            For Each col In grr.Band.Columns
                Select Case col.Key
                    Case "emp_name", "服務獎金", "is_reviewed"
                    Case Else
                        Dim service_name = col.Key
                        Dim bonus = serviceList.Where(Function(p) p.service_name = service_name AndAlso (ReviewIgnored OrElse p.is_reviewed)).Select(Function(p) p.bonus).Sum()
                        grr.Cells(service_name).Value = bonus
                        total_bonus += bonus
                End Select
            Next
            grr.Cells("服務獎金").Value = total_bonus
            If Not serviceList.Where(Function(p) Not p.is_reviewed).Any Then
                grr.Cells("is_reviewed").Value = True
            Else
                If Not serviceList.Where(Function(p) p.is_reviewed).Any Then
                    grr.Cells("is_reviewed").Value = False
                End If
                grr.Cells("is_reviewed").Appearance.BackColor = Drawing.Color.FromArgb(255, 255, 220, 220)
            End If


            drr.GetChildRows("detail3").Clear()
            drr.GetChildRows("detail3").SetCount(serviceList.Count)
            For ii As Integer = 0 To serviceList.Count - 1
                Dim grd = grr.ChildBands("detail3").Rows(ii)
                Dim drd As UltraDataRow = grd.ListObject
                Dim sc = serviceList(ii)
                drd.SetCellValue("execute_date", sc.execute_date.Value.ToString("yyyy年MM月dd日"))
                drd.SetCellValue("service_name", sc.service_name)
                drd.SetCellValue("cust_name", sc.cust_name)
                drd.SetCellValue("order_num", sc.order_num)
                drd.SetCellValue("unit", sc.unit)
                drd.SetCellValue("unit_price", sc.unit_price)
                drd.SetCellValue("qty", String.Format("{0} {1}", sc.qty, sc.unit))
                drd.SetCellValue("is_reviewed", sc.is_reviewed)
                If ReviewIgnored OrElse sc.is_reviewed Then
                    drd.SetCellValue("bonus", sc.bonus)
                Else
                    drd.SetCellValue("bonus", 0)
                End If
                If Not sc.is_reviewed Then
                    grd.Cells("is_reviewed").Appearance.BackColor = Drawing.Color.FromArgb(255, 255, 220, 220)
                End If
                grd.Update()

                Dim detailPractitionerService As New CompanyDetailOperationPractitionerService
                collDetailPractitionerService.Add(detailPractitionerService)

                With detailPractitionerService
                    .Pkey = Guid.NewGuid()
                    .ReportYear = comm_year
                    .ReportMonth = comm_month
                    .PositionID = 4
                    .PositionName = "醫美師服務"
                    .EmpID = practitioner_id
                    .EmpName = practitioner_name

                    .ExecuteDate = drd.GetCellValue("execute_date")
                    .ServiceName = drd.GetCellValue("service_name")
                    .CustName = drd.GetCellValue("cust_name")
                    .OrderNum = drd.GetCellValue("order_num")
                    .Unit = drd.GetCellValue("unit")
                    .UnitPrice = drd.GetCellValue("unit_price")
                    .Qty = drd.GetCellValue("qty")
                    If drd.GetCellValue("is_reviewed") IsNot DBNull.Value Then
                        .IsReviewed = drd.GetCellValue("is_reviewed")
                    End If

                    .Bonus = drd.GetCellValue("bonus")

                    .CreateDate = DateTime.Now
                    .CreateUser = CurrentUser.instance.LoginInfo.emp_name
                End With
            Next
            grr.Update()

            Dim coll As New CompanySummaryOperation
            With coll
                .Pkey = Guid.NewGuid
                .ReportYear = comm_year
                .ReportMonth = comm_month
                .PositionID = 4
                .PositionName = "醫美師服務"
                .EmpName = drr.GetCellValue("emp_name")
                .TotalAmount = total_bonus
                .CreateUser = CurrentUser.instance.LoginInfo.emp_name
                .CreateDate = DateTime.Now
            End With
            collOperations.Add(coll)
        Next

        position = "護理師1"
        'InitGrid(position)
        Dim nurses1 = (From p In NurseServiceList Order By p.nurse_name Select p.nurser_id, p.nurse_name).Distinct()
        dr.GetChildRows(position).Clear()
        dr.GetChildRows(position).SetCount(nurses1.Count)
        For i As Integer = 0 To nurses1.Count - 1
            Dim grr = gr.ChildBands(position).Rows(i)
            Dim drr As UltraDataRow = grr.ListObject
            Dim dc = nurses1(i)
            Dim nurse_id = dc.nurser_id
            Dim nurse_name = dc.nurse_name

            grr.Tag = dc
            drr.Tag = dc
            drr.SetCellValue("emp_name", nurse_name)

            Dim serviceList = NurseServiceList.Where(Function(p) p.nurser_id = nurse_id).ToList()
            serviceList = (From s In serviceList Order By s.cust_name, s.order_num, s.execute_date, s.service_name).ToList()
            Dim total_bonus As Integer = 0
            If chkIgnore.Checked Then
                total_bonus = serviceList.Sum(Function(p) p.bonus)
            Else
                total_bonus = serviceList.Where(Function(p) p.is_reviewed).Sum(Function(p) p.bonus)
            End If
            drr.SetCellValue("bonus", total_bonus)

            If Not serviceList.Where(Function(p) Not p.is_reviewed).Any Then
                grr.Cells("is_reviewed").Value = True
            Else
                If Not serviceList.Where(Function(p) p.is_reviewed).Any Then
                    grr.Cells("is_reviewed").Value = False
                End If
                grr.Cells("is_reviewed").Appearance.BackColor = Drawing.Color.FromArgb(255, 255, 220, 220)
            End If

            drr.GetChildRows("service1").Clear()
            drr.GetChildRows("service1").SetCount(serviceList.Count)
            For ii As Integer = 0 To serviceList.Count - 1
                Dim grd = grr.ChildBands("service1").Rows(ii)
                Dim drd As UltraDataRow = grd.ListObject
                Dim sc = serviceList(ii)
                drd.SetCellValue("execute_date", sc.execute_date.Value.ToString("yyyy年MM月dd日"))
                drd.SetCellValue("service_name", sc.service_name)
                drd.SetCellValue("cust_name", sc.cust_name)
                drd.SetCellValue("order_num", sc.order_num)
                drd.SetCellValue("unit", sc.unit)
                drd.SetCellValue("unit_price", sc.unit_price)
                drd.SetCellValue("qty", String.Format("{0} {1}", sc.qty, Trim(sc.unit & "")))
                drd.SetCellValue("is_reviewed", sc.is_reviewed)
                If ReviewIgnored OrElse sc.is_reviewed Then
                    drd.SetCellValue("bonus", sc.bonus)
                Else
                    drd.SetCellValue("bonus", 0)
                End If
                If Not sc.is_reviewed Then
                    grd.Cells("is_reviewed").Appearance.BackColor = Drawing.Color.FromArgb(255, 255, 220, 220)
                End If
                grd.Update()


                Dim detailNurseService As New CompanyDetailOperationNurseService
                collDetailNurseService.Add(detailNurseService)

                With detailNurseService
                    .Pkey = Guid.NewGuid()
                    .ReportYear = comm_year
                    .ReportMonth = comm_month
                    .PositionID = 3
                    .PositionName = "護理師服務"
                    .EmpID = nurse_id
                    .EmpName = nurse_name

                    .ExecuteDate = drd.GetCellValue("execute_date")
                    .ServiceName = drd.GetCellValue("service_name")
                    .CustName = drd.GetCellValue("cust_name")
                    .OrderNum = drd.GetCellValue("order_num")
                    .Unit = drd.GetCellValue("unit")
                    .UnitPrice = drd.GetCellValue("unit_price")
                    .Qty = drd.GetCellValue("qty")
                    If drd.GetCellValue("is_reviewed") IsNot DBNull.Value Then
                        .IsReviewed = drd.GetCellValue("is_reviewed")
                    End If

                    .Bonus = drd.GetCellValue("bonus")

                    .CreateDate = DateTime.Now
                    .CreateUser = CurrentUser.instance.LoginInfo.emp_name
                End With
            Next
            grr.Update()

            Dim coll As New CompanySummaryOperation
            With coll
                .Pkey = Guid.NewGuid
                .ReportYear = comm_year
                .ReportMonth = comm_month
                .PositionID = 3
                .PositionName = "護理師服務"
                .EmpID = nurse_id
                .EmpName = nurse_name ' drr.GetCellValue("emp_name")
                .TotalAmount = drr.GetCellValue("bonus")
                .CreateUser = CurrentUser.instance.LoginInfo.emp_name
                .CreateDate = DateTime.Now
            End With
            collOperations.Add(coll)
        Next

        gr.Update()
        gr.Expanded = True

        btnError.Text = String.Format("({0})", _ErrorMessages.Count)

        If _ErrorMessages.Count > 0 Then
            Dim msg As String = "以下項目有錯誤, 請檢查後再重新計算:" & vbCrLf
            For Each Er In _ErrorMessages
                msg &= String.Format("- 員工:{0}, 錯誤位置s:{1}, 說明:{2}" & vbCrLf, Er.UserName, Er.Topic, Er.Message)

                Dim parentR As UltraGridRow
                parentR = Er.ParentRow
                parentR.Appearance.BorderColor = Drawing.Color.Red
                'parentR.Appearance.BorderStyle = Infragistics.Win.UltraWinGrid.UIElementBorderStyle.Solid
                'parentR.Appearance.BorderThickness = New Drawing.Size(2, 2)
                parentR.Appearance.BackColor = Drawing.Color.FromArgb(255, 255, 220, 220)
                parentR.Appearance.ForeColor = Drawing.Color.Red
                parentR.Appearance.FontData.Bold = Infragistics.Win.DefaultableBoolean.True
                parentR.Appearance.BorderColor3DBase = Drawing.Color.Red


            Next

            ShowErrorList()


            'Return
            btnError.Enabled = True
        Else
            btnError.Enabled = False
        End If

        If Not bwUpdateGroupBonus.IsBusy Then
            bwUpdateGroupBonus.RunWorkerAsync()
        End If
    End Sub

    Sub ShowErrorList()
        Dim frm As New frm錯誤訊息
        frm.ErrorMessages = _ErrorMessages
        frm.StartPosition = FormStartPosition.CenterScreen
        AddHandler frm.OnSelectedError, Sub(ByRef err As ErrorMessage)
                                            Dim parentR As UltraGridRow = err.ParentRow
                                            If parentR IsNot Nothing Then
                                                parentR.Appearance.BorderColor = Drawing.Color.Red
                                                parentR.Appearance.BackColor = Drawing.Color.FromArgb(255, 255, 220, 220)
                                                parentR.Appearance.ForeColor = Drawing.Color.Red
                                                parentR.Appearance.FontData.Bold = Infragistics.Win.DefaultableBoolean.True

                                                parentR.Expanded = True
                                                While parentR IsNot Nothing
                                                    parentR.Expanded = True

                                                    parentR = parentR.ParentRow
                                                End While

                                                grdResult.ActiveRow = err.ParentRow

                                                grdResult.ActiveRowScrollRegion.ScrollRowIntoView(err.ParentRow)
                                                'grdResult.DisplayLayout.RowScrollRegions(0).ScrollRowIntoView(err.ParentRow)
                                            End If
                                        End Sub

        frm.Show()
    End Sub

    Sub UpdateDoctorGrid(grr As UltraGridRow)
        Dim drr As UltraDataRow = grr.ListObject
        Dim doctor_name = grr.Cells("emp_name").Value
        Dim doctor_id = grr.Cells("emp_name").Tag
        Dim comm_total As Integer = 0
        Dim doctorList = DoctorCommisions.Where(Function(p) p.doctor_id = doctor_id).ToList()
        Dim recordList = (From d In doctorList Select d.RecordID, d.order_num, d.cust_name).Distinct()
        For ii As Integer = 0 To recordList.Count - 1
            Dim comm_Rec As Integer = 0
            Dim grRec = grr.ChildBands("record").Rows(ii)
            Dim drRec As UltraDataRow = grRec.ListObject
            Dim last_execute_date As Date? = Nothing

            Dim RecordID = recordList(ii).RecordID
            Dim order_num = recordList(ii).order_num
            Dim cust_name = recordList(ii).cust_name
            Dim IsMerged As Boolean = False
            Dim ItemList = doctorList.Where(Function(p) p.RecordID = RecordID AndAlso p.order_num = order_num).ToList
            Dim RecordOrderItems = DoctorOrderItem.Where(Function(p) p.record_id.HasValue AndAlso p.record_id = RecordID).ToList()

            Dim dcRec = ItemList(0)

            Dim is_frequenter As Boolean = dcRec.is_frequenter
            Dim has_referral As Boolean = dcRec.has_referral
            Dim perc_referral As Double = dcRec.perc_referral.Value

            Dim total_shared_payment = RecordOrderItems.Sum(Function(p) p.shared_payment)
            Dim total_adj_shared_payment As Integer = 0
            Dim tip_total_adj_shared_payment As String = ""
            For Each oitm In RecordOrderItems
                Dim shared_payment = oitm.shared_payment

                For Each ritm In ItemList
                    Dim total_use_qty = ritm.total_use_qty
                    Dim use_qty = ritm.use_qty
                    Dim perc_use As Double = 0
                    Dim perc_use_s As String = "0"
                    If total_use_qty > 0 Then
                        perc_use = use_qty / total_use_qty
                        perc_use_s = String.Format("({0}/{1})", use_qty, total_use_qty)
                    End If
                    total_adj_shared_payment += shared_payment * perc_use
                    If String.IsNullOrEmpty(tip_total_adj_shared_payment) Then
                        tip_total_adj_shared_payment = String.Format("{0}*{1}", shared_payment, perc_use_s)
                    Else
                        tip_total_adj_shared_payment &= " + " & String.Format("{0}*{1}", shared_payment, perc_use_s)
                    End If
                Next
            Next
            drRec.SetCellValue("adj_shared_payment", total_adj_shared_payment)

            Dim anesthesia_cost As Integer = 0
            Dim exam_fee As Integer = 0
            Dim prod_cost As Integer = 0
            Dim part_count As Integer = 0
            Dim single_count As Integer = 0
            Dim total_volume As Double = 0
            Dim is_reviewed_ordItem As Boolean = False
            If Not ItemList.Where(Function(p) Not (p.is_reviewed.HasValue AndAlso p.is_reviewed.Value)).Any Then
                is_reviewed_ordItem = True
            End If

            For iii As Integer = 0 To ItemList.Count - 1
                Dim grRItem = grRec.ChildBands("record_item").Rows(iii)
                Dim drRItem As UltraDataRow = grRItem.ListObject
                Dim dcRItem = ItemList(iii)
                If dcRItem.is_reviewed.HasValue AndAlso dcRItem.is_reviewed.Value Then
                    anesthesia_cost += dcRItem.anesthesia_cost
                    exam_fee += dcRItem.exam_fee
                    prod_cost += dcRItem.prod_cost
                    part_count += dcRItem.doctor_count_part
                    single_count += dcRItem.doctor_actual_qty
                    total_volume += dcRItem.doctor_actual_qty
                End If
            Next

            Dim total_adj_sharedpayment As Integer = 0
            For iii As Integer = 0 To RecordOrderItems.Count - 1
                Dim comm_RecItem As Integer = 0
                Dim grOrd = grRec.ChildBands("order_item").Rows(iii)
                Dim drOrd As UltraDataRow = grOrd.ListObject
                Dim dcOrd = RecordOrderItems(iii)
                Dim heal_item_no = dcOrd.heal_item_no
                comm_RecItem = 0

                grOrd.Tag = dcOrd
                drOrd.Tag = dcOrd

                Dim total_useqty = ItemList.Sum(Function(p) p.use_qty)
                Dim total_use_qty As Integer = 0
                If ItemList.Count > 0 Then
                    total_use_qty = ItemList(0).total_use_qty
                End If
                drOrd.SetCellValue("use_qty", total_useqty)

                Dim shared_payment = dcOrd.shared_payment
                drOrd.SetCellValue("shared_payment", shared_payment)

                Dim adj_sharedpayment As Integer = 0
                Dim shared_credit_cost As Integer = dcOrd.shared_credit_cost
                Dim adj_credit As Integer = 0
                Dim tip_adj_sharedpayment As String = ""
                Dim tip_shared_credit_cost As String = ""
                Dim tip_shared_free As String = ""
                Dim adj_free As Integer = 0
                Dim shared_free_cost As Integer = dcOrd.shared_free_cost

                Dim perc_use As Double = 0
                Dim perc_use_s As String = 0
                If total_use_qty > 0 Then
                    perc_use = total_useqty / total_use_qty
                    perc_use_s = String.Format("({0}/{1})", total_useqty, total_use_qty)
                End If
                adj_sharedpayment = shared_payment * perc_use
                tip_adj_sharedpayment = String.Format("{0}x{1}", shared_payment, perc_use_s)

                adj_credit = shared_credit_cost * perc_use
                tip_shared_credit_cost = String.Format("{0}x{1}", shared_credit_cost, perc_use_s)

                adj_free = shared_free_cost * perc_use
                tip_shared_free = String.Format("{0}(底價)x{1}", shared_free_cost, perc_use_s)

                total_adj_sharedpayment += adj_sharedpayment
                drOrd.SetCellValue("adj_sharedpayment", adj_sharedpayment)
                grOrd.Cells("adj_sharedpayment").ToolTipText = tip_adj_sharedpayment

                drOrd.SetCellValue("shared_credit_cost", adj_credit)
                grOrd.Cells("shared_credit_cost").ToolTipText = tip_shared_credit_cost
                drOrd.SetCellValue("shared_free_cost", adj_free)
                grOrd.Cells("shared_free_cost").ToolTipText = tip_shared_free

                Dim referral As Integer = 0
                If has_referral Then
                    referral = adj_sharedpayment * perc_referral
                End If

                If dcOrd.shared_referral.HasValue Then
                    drOrd.SetCellValue("shared_referral", dcOrd.shared_referral.Value)
                    Dim tip_shared_referral As String = String.Format("原轉介分攤金額({0})=>手動變更轉介分攤金額({1})" & vbCrLf & vbCrLf & "轉入-1還原原計算值", referral, dcOrd.shared_referral.HasValue)
                    grOrd.Cells("shared_referral").ToolTipText = tip_shared_referral
                    grOrd.Cells("shared_referral").Appearance.BackColor = Drawing.Color.FromArgb(255, 255, 192, 192)
                    referral = dcOrd.shared_referral.Value
                Else
                    drOrd.SetCellValue("shared_referral", referral)
                    Dim tip_shared_referral As String = String.Format("分攤後收款分配({0}) * 轉介分攤比率({1})", adj_sharedpayment, perc_referral.ToString("#,##0%"))
                    grOrd.Cells("shared_referral").ToolTipText = tip_shared_referral
                End If

                Dim commR = DoctorCommTable.Where(Function(p) p.heal_item_no = heal_item_no _
                                          AndAlso p.emp_id = doctor_id).FirstOrDefault
                Dim comm_type_name As String = "未設定"
                Dim comm_type As String = ""
                Dim perc_comm As Double? = 0
                If commR IsNot Nothing Then
                    If commR.perc.HasValue AndAlso commR.perc.Value > 0 Then
                        comm_type_name = "金額比率"
                        comm_type = "R"
                        perc_comm = commR.perc / 100

                        drOrd.SetCellValue("perc_comm", perc_comm)
                        Dim adj_shared_payment As Integer = adj_sharedpayment - adj_free - adj_credit
                        If iii = 0 Then
                            adj_shared_payment -= anesthesia_cost
                            adj_shared_payment -= exam_fee
                            adj_shared_payment -= prod_cost
                        End If
                        drOrd.SetCellValue("adj_shared_payment", adj_shared_payment)

                        If is_reviewed_ordItem Then
                            comm_RecItem = adj_shared_payment * perc_comm
                        Else
                            comm_RecItem = 0
                        End If
                    ElseIf commR.unit_bonus.HasValue AndAlso commR.unit_bonus.Value > 0 Then
                        comm_type_name = "計量"
                        comm_type = "V"
                        Dim volume_comm = commR.unit_bonus.Value
                        comm_RecItem = volume_comm * total_volume
                    ElseIf commR.parts_bonus.HasValue AndAlso commR.parts_bonus.Value > 0 Then
                        comm_type_name = "計部位"
                        comm_type = "P"
                        Dim part_comm = commR.parts_bonus.Value
                        comm_RecItem = part_comm * part_count
                    ElseIf commR.single_bonus.HasValue AndAlso commR.single_bonus.Value > 0 Then
                        comm_type_name = "計次"
                        comm_type = "S"
                        Dim single_comm = commR.single_bonus.Value
                        comm_RecItem = single_comm * single_count
                    End If
                End If
                drOrd.SetCellValue("comm", comm_RecItem)
                If Not is_reviewed_ordItem Then
                    grOrd.Cells("comm").Appearance.BackColor = Drawing.Color.FromArgb(255, 255, 220, 220)
                    grOrd.Cells("comm").ToolTipText = "含有未審核的項目"
                End If
                'comm_Rec += comm_RecItem
                grOrd.Update()
            Next

            For Each grOrd In grRec.ChildBands("order_item").Rows
                Dim comm_RecItem As Integer = 0
                Dim drOrd As UltraDataRow = grOrd.ListObject
                Dim dcOrd As sp_doctor_Record_OrderItem_TempResult = drOrd.Tag
                Dim heal_detail_no As String = dcOrd.heal_detail_no
                Dim heal_no As String = heal_detail_no.Substring(0, 2)
                Dim operation_code As String() = New String() {"01", "02"}

                Dim comm_type = drOrd.GetCellValue("comm_type")
                Dim adj_sharedpayment = drOrd.GetCellValue("adj_sharedpayment")
                Dim perc As Double = 0

                If total_adj_sharedpayment > 0 Then
                    perc = Math.Round(adj_sharedpayment / total_adj_sharedpayment, 2)
                End If

                Dim adj_anesthesia_cost As Integer = anesthesia_cost * perc
                Dim adj_exam_fee As Integer = exam_fee * perc
                Dim adj_prod_cost As Integer = prod_cost * perc
                Dim shared_credit_cost = drOrd.GetCellValue("shared_credit_cost")
                Dim shared_free_cost = drOrd.GetCellValue("shared_free_cost")
                Dim shared_referral = drOrd.GetCellValue("shared_referral")
                Dim adj_shared_payment As Integer = 0
                If operation_code.Contains(heal_no) Then
                    adj_shared_payment = (adj_sharedpayment _
                                - shared_credit_cost _
                                - shared_free_cost _
                                - adj_anesthesia_cost _
                                - adj_exam_fee _
                                - adj_prod_cost _
                                - shared_referral)

                    tip_total_adj_shared_payment = String.Format("分攤後收款分配:{0} - 信用卡成本:{1} - 贈品成本:{2} - 消耗成本:{3} - 麻醉成本:{4} - 檢驗費用:{6} - 轉介分配:{5}", adj_sharedpayment _
                                                                         , shared_credit_cost _
                                                                         , shared_free_cost _
                                                                         , adj_prod_cost _
                                                                         , adj_anesthesia_cost _
                                                                         , shared_referral _
                                                                         , adj_exam_fee)
                End If

                grOrd.Cells("adj_shared_payment").ToolTipText = tip_total_adj_shared_payment
                drOrd.SetCellValue("adj_shared_payment", adj_shared_payment)

                Select Case comm_type
                    Case "R"
                        Dim perc_comm As Double = drOrd.GetCellValue("perc_comm")
                        comm_RecItem = adj_shared_payment * perc_comm
                        drOrd.SetCellValue("comm", comm_RecItem)
                    Case Else
                        comm_RecItem = drOrd.GetCellValue("comm")
                End Select

                comm_Rec += comm_RecItem
            Next
            drRec.SetCellValue("comm", comm_Rec)
            comm_total += comm_Rec
            grRec.Update()
        Next
        drr.SetCellValue("comm", comm_total)
        grr.Update()
    End Sub

    Sub InitGrid(pos As String)
        Select Case pos
            Case "美容師"
                Clear美容師Columns(pos)
                Dim Services = RecordServiceList.OrderBy(Function(p) p.service_name).Select(Function(p) p.service_name).Distinct()
                Dim bd = grdResult.DisplayLayout.Bands(pos)
                For Each service_name In Services
                    Dim col As UltraGridColumn = bd.Columns.Add()
                    col.Key = service_name
                    col.Header.Caption = service_name
                    col.CellAppearance.TextHAlign = Infragistics.Win.HAlign.Right
                    col.Header.Appearance.TextHAlign = Infragistics.Win.HAlign.Right
                    col.DataType = GetType(Integer)
                    col.Format = "#,##0"
                    col.CellActivation = Activation.NoEdit
                Next

                Dim col1 As UltraGridColumn = bd.Columns.Add()
                col1.Key = "is_reviewed"
                col1.Header.Caption = "己審核"
                col1.CellAppearance.TextHAlign = Infragistics.Win.HAlign.Center
                col1.Header.Appearance.TextHAlign = Infragistics.Win.HAlign.Center
                col1.DataType = GetType(Boolean?)
                col1.CellActivation = Activation.NoEdit

                col1 = bd.Columns.Add()
                col1.Key = "服務獎金"
                col1.Header.Caption = "服務獎金"
                col1.CellAppearance.TextHAlign = Infragistics.Win.HAlign.Right
                col1.Header.Appearance.TextHAlign = Infragistics.Win.HAlign.Right
                col1.DataType = GetType(Integer)
                col1.Format = "#,##0"
                col1.CellActivation = Activation.NoEdit
            Case "護理師1"
                'Clear護理師Columns(pos)
                'Dim Services = RecordServiceList.OrderBy(Function(p) p.service_name).Select(Function(p) p.service_name).Distinct()
                'Dim bd = grdResult.DisplayLayout.Bands(pos)
                'For Each service_name In Services
                '    Dim col As UltraGridColumn = bd.Columns.Add()
                '    col.Key = service_name
                '    col.Header.Caption = service_name
                '    col.CellAppearance.TextHAlign = Infragistics.Win.HAlign.Right
                '    col.Header.Appearance.TextHAlign = Infragistics.Win.HAlign.Right
                '    col.DataType = GetType(Integer)
                '    col.Format = "#,##0"
                '    col.CellActivation = Activation.NoEdit
                'Next

                'Dim col1 As UltraGridColumn = bd.Columns.Add()
                'col1.Key = "is_reviewed"
                'col1.Header.Caption = "己審核"
                'col1.CellAppearance.TextHAlign = Infragistics.Win.HAlign.Center
                'col1.Header.Appearance.TextHAlign = Infragistics.Win.HAlign.Center
                'col1.DataType = GetType(Boolean?)
                'col1.CellActivation = Activation.NoEdit

                'col1 = bd.Columns.Add()
                'col1.Key = "服務獎金"
                'col1.Header.Caption = "服務獎金"
                'col1.CellAppearance.TextHAlign = Infragistics.Win.HAlign.Right
                'col1.Header.Appearance.TextHAlign = Infragistics.Win.HAlign.Right
                'col1.DataType = GetType(Integer)
                'col1.Format = "#,##0"
                'col1.CellActivation = Activation.NoEdit
        End Select

    End Sub

    Sub Clear美容師Columns(pos As String)
        Dim delCols As New List(Of UltraGridColumn)

        For Each col In grdResult.DisplayLayout.Bands(pos).Columns
            Select Case col.Key
                Case "emp_name", "detail1", "detail2", "detail3", "detail4", "service1"
                Case Else
                    delCols.Add(col)
            End Select
        Next
        For Each col In delCols
            grdResult.DisplayLayout.Bands(pos).Columns.Remove(col)
        Next
    End Sub

    Sub Clear護理師Columns(pos As String)
        Dim delCols As New List(Of UltraGridColumn)

        For Each col In grdResult.DisplayLayout.Bands(pos).Columns
            Select Case col.Key
                Case "emp_name", "detail1", "detail2", "detail3", "detail4", "service1"
                Case Else
                    delCols.Add(col)
            End Select
        Next
        For Each col In delCols
            grdResult.DisplayLayout.Bands(pos).Columns.Remove(col)
        Next
    End Sub

    'Function Get分組分攤收款分配(Consultantgroup As List(Of comm_group_member)) As Integer
    '    Dim total_perf As Integer = 0
    '    For Each item In Consultantgroup
    '        Dim emp_id As String = item.emp_id
    '        Dim shared_payment = SaleList.Where(Function(p) p.emp_id = emp_id).Sum(Function(p) p.amt_aft_ord)
    '        total_perf += shared_payment
    '    Next
    '    Return total_perf
    'End Function

    'Function Get分組團績認列業績(Consultantgroup As List(Of comm_group_member)) As Integer
    '    Dim total_perf As Integer = 0
    '    For Each item In Consultantgroup
    '        Dim emp_id As String = item.emp_id
    '        Dim shared_payment = SaleList.Where(Function(p) p.emp_id = emp_id).Sum(Function(p) p.amt_aft_item)
    '        total_perf += shared_payment
    '    Next
    '    Return total_perf
    'End Function

    'Function Get分組達標人員(Consultantgroup As List(Of comm_group_member), target_perf As Integer) As List(Of LookupString)
    '    Dim retVal As New List(Of LookupString)
    '    For Each item In Consultantgroup
    '        Dim emp_id As String = item.emp_id
    '        Dim shared_payment = SaleList.Where(Function(p) p.emp_id = emp_id).Sum(Function(p) p.amt_aft_ord)
    '        If shared_payment >= target_perf _
    '            AndAlso item.position.Contains("醫美師") Then
    '            retVal.Add(New LookupString With {.code = item.emp_id, .descr = item.emp_name})
    '        End If
    '    Next
    '    Return retVal
    'End Function

    'Function Get個人分攤收款分配(emp_id As String) As Integer
    '    Dim shared_payment = SaleList.Where(Function(p) p.emp_id = emp_id).Sum(Function(p) p.amt_aft_ord)
    '    Return shared_payment
    'End Function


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
                        'Dim lst = SaleList.Where(Function(p) p.emp_id = emp_id).ToList()
                        'Dim frm As New frm淨業績
                        'frm.SaleList = lst
                        'frm.TransferOrders = TransferOrders
                        'frm.SummaryTransfer = SummaryTransfer
                        'frm.OperationAdjustAmount = OperationAdjustAmount.Where(Function(p) p.emp_id = emp_id).ToList
                        'frm.emp_id = emp_id
                        'frm.emp_name = emp_name
                        'frm.comm_year = comm_year
                        'frm.comm_month = comm_month
                        'frm.ShowDialog(Me)

                End Select
            Case "bonus_perf", "total_perf"
                '業績獎金
                Select Case e.Cell.Row.Band.Key
                    Case "經理"
                        Dim dc As comm_group_special_member = e.Cell.Row.Tag
                        Dim emp_id = dc.emp_id
                        Dim emp_name = dc.emp_name
                        Dim frm As New frm店經理業績獎金計算
                        frm.emp_id = emp_id
                        frm.emp_name = emp_name
                        frm.comm_year = comm_year
                        frm.comm_month = comm_month

                        'frm.ClinicMembers = ClinicMembers
                        'frm.SaleList = SaleList
                        'frm.ManagerBonusList = ManagerBonusList
                        frm.MB = e.Cell.Tag
                        frm.ShowDialog(Me)

                    Case "諮詢師"
                        Dim dc As comm_group_special_member = e.Cell.Row.Tag
                        Dim emp_id = dc.emp_id
                        Dim emp_name = dc.emp_name
                        Dim frm As New frm諮詢師業績獎金計算
                        'frm.SaleList = SaleList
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

                        'frm.GroupMembers = Consultantgroup
                        'frm.GroupRatios = GroupRatios
                        'frm.GRatio = e.Cell.Tag
                        'frm.OperationAdjustAmount = OperationAdjustAmount
                        'frm.TransferOrders = TransferOrders
                        'frm.bonus = e.Cell.Value
                        'frm.ShowDialog(Me)
                    Case "醫美師"
                        Dim dc As comm_group_special_member = e.Cell.Row.Tag
                        Dim emp_id = dc.emp_id
                        Dim emp_name = dc.emp_name
                        Dim frm As New frm醫美師業績獎金計算
                        'frm.SaleList = SaleList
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

                        'frm.GroupMembers = Consultantgroup
                        'frm.PractitionerRatios = PractitionerRatios
                        'frm.PRatio = e.Cell.Tag
                        'frm.OperationAdjustAmount = OperationAdjustAmount
                        'frm.TransferOrders = TransferOrders
                        'frm.bonus = e.Cell.Value
                        'frm.ShowDialog(Me)
                End Select
            Case "bonus_group"
                'frm醫美師分組目標獎金計算
                Dim dc As comm_group_special_member = e.Cell.Row.Tag
                Dim emp_id = dc.emp_id
                Dim emp_name = dc.emp_name
                Dim frm As New frm醫美師分組目標獎金計算()
                'frm.SaleList = SaleList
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
                'frm.Groups = Groups
                'frm.GroupMembers = GroupMembers
                'frm.PractitionerRatios = PractitionerRatios
                'frm.PRatio = e.Cell.Tag
                'frm.OperationAdjustAmount = OperationAdjustAmount
                'frm.TransferOrders = TransferOrders
                'frm.bonus = e.Cell.Value
                'frm.ShowDialog(Me)
            Case "bonus_cash"
                Dim dc As comm_group_special_member = e.Cell.Row.Tag
                Dim emp_id = dc.emp_id
                Dim emp_name = dc.emp_name

                'Dim frm As New frm收現獎金明細
                'frm.SaleList = SaleList
                'frm.CashList = CashList.Where(Function(p) p.emp_id = emp_id).ToList()
                'frm.emp_id = emp_id
                'frm.emp_name = emp_name
                'frm.comm_year = comm_year
                'frm.comm_month = comm_month
                'frm.ShowDialog(Me)
            Case "bonus_transfer"
                Dim dc As comm_group_special_member = e.Cell.Row.Tag
                Dim emp_id = dc.emp_id
                Dim emp_name = dc.emp_name

                Dim frm As New frm轉介獎金明細
                'frm.SaleList = SaleList
                frm.SummaryTransfer = SummaryTransfer.ToList()
                frm.emp_id = emp_id
                frm.emp_name = emp_name
                frm.comm_year = comm_year
                frm.comm_month = comm_month
                frm.ShowDialog(Me)
        End Select

    End Sub

    Private Sub grdResult_DoubleClickRow(sender As Object, e As DoubleClickRowEventArgs) Handles grdResult.DoubleClickRow
        e.Row.Expanded = Not e.Row.Expanded
        'Select Case e.Row.Band.Key
        '    Case "護理師", "美容師", "醫師"
        '        e.Row.Expanded = Not e.Row.Expanded
        'End Select
    End Sub

    Private Sub grdResult_MouseEnter(sender As Object, e As EventArgs) Handles grdResult.MouseEnter

    End Sub

    Private Sub grdResult_MouseEnterElement(sender As Object, e As Infragistics.Win.UIElementEventArgs) Handles grdResult.MouseEnterElement
    End Sub

    Private Sub grdResult_MouseLeaveElement(sender As Object, e As Infragistics.Win.UIElementEventArgs) Handles grdResult.MouseLeaveElement

    End Sub

    Private Sub grdResult_BeforeColRegionRemoved(sender As Object, e As BeforeColRegionRemovedEventArgs) Handles grdResult.BeforeColRegionRemoved

    End Sub

    Dim pb As frmLoadingData = My.Forms.frmLoadingData
    Private Sub grdResult_BeforeRowExpanded(sender As Object, e As CancelableRowEventArgs) Handles grdResult.BeforeRowExpanded
        Select Case Trim(e.Row.Band.Key).ToLower()
            Case "record"
                If Not bwLoadSubItems.IsBusy Then
                    pb.ShowLoadingBar("載入明細中")
                    Dim order_num = e.Row.Cells("order_num").Value
                    bwLoadSubItems.RunWorkerAsync(e.Row)
                End If
        End Select
    End Sub

    Dim CreditCostTable As New List(Of sp_doctor_credit_costResult)
    Private Sub bwLoadSubItems_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoadSubItems.DoWork
        Dim gr As UltraGridRow = e.Argument
        Dim dr As UltraDataRow = gr.ListObject
        Dim order_num As String = dr.GetCellValue("order_num")
        CreditCostTable = OrderFactory.GetDoctorCreditCostTable(order_num)
        e.Result = gr
    End Sub

    Private Sub bwLoadSubItems_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadSubItems.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim gr As UltraGridRow = e.Result
                        LoadCreditTable(gr)
                    End Sub)
    End Sub

    Sub LoadCreditTable(gr As UltraGridRow)
        Dim dr As UltraDataRow = gr.ListObject
        dr.GetChildRows("credit").Clear()
        dr.GetChildRows("credit").SetCount(CreditCostTable.Count)
        Dim total_nonfree_sale_price = CreditCostTable.Where(Function(p) p.sale_type <> "F").Sum(Function(p) p.sale_price)
        For i As Integer = 0 To CreditCostTable.Count - 1
            Dim grr = gr.ChildBands("credit").Rows(i)
            Dim drr As UltraDataRow = grr.ListObject
            Dim dc As sp_doctor_credit_costResult = CreditCostTable(i)
            drr.SetCellValue("sale_type_name", dc.sale_type_name)
            drr.SetCellValue("heal_detail_no", dc.heal_detail_no)
            drr.SetCellValue("full_name", dc.full_name)
            drr.SetCellValue("sale_price", dc.sale_price)
            drr.SetCellValue("base_price", dc.base_price)

            drr.SetCellValue("qty", dc.qty)
            drr.SetCellValue("shared_payment", dc.shared_payment)

            If Not dc.shared_credit.HasValue Then
                dc.shared_credit = 0
            End If
            If Not dc.perc_credit.HasValue Then
                dc.perc_credit = 0
            End If
            If Not total_nonfree_sale_price.HasValue Then
                total_nonfree_sale_price = 0
            End If
            If Not dc.total_free_cost.HasValue Then
                dc.total_free_cost = 0
            End If
            If Not dc.shared_payment.HasValue Then
                dc.shared_payment = 0
            End If

            drr.SetCellValue("amount_credit", dc.amount_credit)
            drr.SetCellValue("shared_credit", dc.shared_credit)
            drr.SetCellValue("perc_credit", dc.perc_credit)
            drr.SetCellValue("shared_cost", dc.shared_cost)
            grr.Cells("shared_cost").ToolTipText = String.Format("分攤信用卡金額({0}) * 信用卡成本比率({1})", dc.shared_credit.Value.ToString("#,##0"), dc.perc_credit.Value.ToString("#,##0%"))

            drr.SetCellValue("total_free_cost", dc.total_free_cost)
            drr.SetCellValue("shared_free_cost", dc.shared_free_cost)

            Dim tip_shared_free_cost As String = ""
            If total_nonfree_sale_price > 0 Then
                tip_shared_free_cost = String.Format("贈品成本({0}) * ({1}/{2})", dc.total_free_cost.Value, dc.sale_price.Value.ToString("#,##0"), total_nonfree_sale_price.Value.ToString("#,##0"))
            Else
                tip_shared_free_cost = String.Format("贈品成本({0}) * 0", dc.total_free_cost)
            End If
            grr.Cells("shared_free_cost").ToolTipText = tip_shared_free_cost

            grr.Update()
        Next
    End Sub

    Private Sub grdResult_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdResult.AfterCellUpdate
        Select Case e.Cell.Row.Band.Key
            Case "order_item"
                Select Case e.Cell.Column.Key
                    Case "shared_referral"
                        Dim dc As sp_doctor_Record_OrderItem_TempResult = e.Cell.Row.Tag
                        dc.shared_referral = e.Cell.Value
                        If dc.shared_referral.HasValue AndAlso dc.shared_referral.Value >= 0 Then
                            dc.RecordState = BaseBeauty.enuRecordState.Modified
                        Else
                            dc.RecordState = BaseBeauty.enuRecordState.Deleted
                        End If
                        UltraToolbarsManager1.Tools("saveReferral").SharedProps.Enabled = True

                        UpdateDoctorGrid(e.Cell.Row.ParentRow.ParentRow)
                End Select
        End Select
    End Sub

    Private Sub grdResult_KeyDown(sender As Object, e As KeyEventArgs) Handles grdResult.KeyDown
        Select Case e.KeyCode
            Case Keys.Enter
                If grdResult.ActiveCell IsNot Nothing AndAlso grdResult.ActiveCell.Column.Key = "shared_referral" Then
                    grdResult.PerformAction(UltraGridAction.ExitEditMode)
                End If
        End Select
    End Sub

    Sub UpdateReferral()
        grdResult.PerformAction(UltraGridAction.ExitEditMode)
        Dim lst = DoctorOrderItem.Where(Function(p) p.RecordState = BaseBeauty.enuRecordState.Modified _
                                            OrElse p.RecordState = BaseBeauty.enuRecordState.Deleted).ToList()
        If Not bwUpdateDoctorReferral.IsBusy Then
            pb.ShowLoadingBar("儲存變更中...")
            bwUpdateDoctorReferral.RunWorkerAsync(lst)
        End If
    End Sub

    Private Sub bwUpdateDoctorReferral_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdateDoctorReferral.DoWork
        Dim lst As List(Of sp_doctor_Record_OrderItem_TempResult) = e.Argument
        Dim rs = CommFactory.UpdateDoctorReferral(lst)
        If rs.IsSuccess Then
            For Each item In lst
                item.RecordState = BaseBeauty.enuRecordState.None
            Next
        End If
        e.Result = rs
    End Sub

    Public Event OnUpdateReferralCompleted()
    Private Sub bwUpdateDoctorReferral_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUpdateDoctorReferral.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            Factory.ShowBalloonTip("儲存[轉介]變更 成功")
                            'LoadData()
                            'RaiseEvent OnUpdateReferralCompleted()
                        Else
                            MessageBox.Show(rs.message, "儲存失敗", MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub

    Private Sub bwUpdateGroupBonus_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdateGroupBonus.DoWork
        'Dim collOperations As New List(Of CompanySummaryOperation)
        'Dim collDetailDoctor As New List(Of CompanyDetailOperationDoctor)
        'Dim collDetailNurseAssist As New List(Of CompanyDetailOperationNurseAssist)
        'Dim collDetailNurseService As New List(Of CompanyDetailOperationNurseService)
        'Dim collDetailPractitionerService As New List(Of CompanyDetailOperationPractitionerService)

        Dim rs = CommFactory.UpdateSummaryOperations(comm_year, comm_month,
                                                     collOperations,
                                                     collDetailDoctor,
                                                     collDetailNurseAssist,
                                                     collDetailNurseService,
                                                     collDetailPractitionerService)
        e.Result = rs
    End Sub

    Private Sub btnError_Click(sender As Object, e As EventArgs) Handles btnError.Click
        ShowErrorList()
    End Sub
End Class
