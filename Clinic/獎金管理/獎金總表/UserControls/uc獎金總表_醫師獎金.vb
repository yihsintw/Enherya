Imports BeautyDAL
Imports System.Text
Imports System.ComponentModel
Imports Infragistics.Win.UltraWinToolbars
Imports Infragistics.Win.UltraWinEditors

Public Class uc獎金總表_醫師獎金
    Private _pComm As BeautyBase.Commission.Base.PersonalCommission

    Public Property ReportYear As Integer
    Public Property ReportMonth As Integer

    Public Property GroupOperations As New List(Of CompanyGroupOperation)
    Public Property GroupOperationDoctors As New List(Of CompanyGroupOperationDoctor)
    Public Property GroupDoctorBonusKeeps As New List(Of CompanyGroupDoctorBonusKeep)
    Public Property GroupReferrals As New List(Of CompanyGroupReferral)
    Public Property GroupEmployees As New List(Of CompanyGroupEmployee)
    Public Property GroupSetting As New CompanyGroupSetting
    Public Property KeepDescriptionList As New List(Of CompanyGroupKeepDescription)
    Public Overloads Property ParentForm As frm獎金總表 = Nothing

    Public Property IsDirty() As Boolean
        Get
            Return ParentForm.UltraToolbarsManager1.Tools("mnuSave").SharedProps.Enabled
        End Get
        Set(ByVal value As Boolean)
            ParentForm.UltraToolbarsManager1.Tools("mnuSave").SharedProps.Enabled = value
        End Set
    End Property
    Public Property IsLocalDirty As Boolean = False

    Public Event OnUpdateSaveButtonStatus(value As Boolean)
    Public UltraToolbarsManager1 As UltraToolbarsManager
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

    Public Sub LoadData()
        Dim perm = CurrentUser.instance.LoginInfo.ValidatePermission("OPSUMMBONUS")
        Dim positionID As Integer
        Dim position As String = ""

        dsItems.Rows.Clear()
        dsItems.Rows.SetCount(3)
        For idx As Integer = 1 To 3
            Dim companyID As Integer = idx
            Dim gr = grdResult.Rows(idx - 1)
            Dim dr As UltraDataRow = gr.ListObject
            Dim areaName As String = ""
            gr.Appearance.BackColor = Color.Black
            gr.Appearance.ForeColor = Color.White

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

            dr.SetCellValue("CompanyName", areaName)

            Dim compPerf = GroupOperations.FirstOrDefault(Function(p) p.CompanyID = companyID)
            If compPerf IsNot Nothing Then
                Dim updateUser = compPerf.CreateUser
                Dim updateDate = compPerf.CreateDate.ToString("yyyy年MM月dd日 HH:mm")
                dr.SetCellValue("UpdateUser", updateUser)
                dr.SetCellValue("UpdateDate", updateDate)
            End If

            '醫生
            positionID = 1
            position = "醫師"
            Dim doctors = GroupOperations.Where(Function(p) p.CompanyID = companyID AndAlso p.PositionID = positionID).ToList()
            dr.GetChildRows(position).Clear()
            dr.GetChildRows(position).SetCount(doctors.Count)
            'BeautyBase.ReportTables.dt醫師工獎 = New BeautyBase.ReportDataSet.dt醫師工獎DataTable
            'Dim dt = BeautyBase.ReportTables.dt醫師工獎
            For i As Integer = 0 To doctors.Count - 1

                Dim grr = gr.ChildBands(position).Rows(i)
                Dim drr As UltraDataRow = grr.ListObject
                Dim dc As CompanyGroupOperation = doctors(i)
                grr.Tag = dc
                drr.Tag = dc

                Dim empID = dc.EmpID

                If String.IsNullOrEmpty(dc.EmpName) Then
                    drr.SetCellValue("EmpName", dc.EmpID)
                Else
                    drr.SetCellValue("EmpName", dc.EmpName)
                End If

                drr.SetCellValue("Comm", dc.TotalAmount)

                grr.Update()

                Dim totalReferral As Integer = 0
                Dim records = GroupOperationDoctors.Where(Function(p) p.CompanyID = companyID AndAlso
                                                              p.EmpID = empID).ToList()

                drr.GetChildRows("record").Clear()
                drr.GetChildRows("record").SetCount(records.Count)

                For j As Integer = 0 To records.Count - 1
                    Dim grDet = grr.ChildBands("record").Rows(j)
                    Dim drDet As UltraDataRow = grDet.ListObject
                    Dim dcDet As CompanyGroupOperationDoctor = records(j)
                    Dim orderNum = dcDet.OrderNum
                    Dim referral = GroupReferrals.Where(Function(p) p.OrderNum = orderNum).Sum(Function(p) p.TotalAmount)

                    With drDet
                        .SetCellValue("last_execute_date", dcDet.LastExecuteDate)
                        .SetCellValue("order_num", dcDet.OrderNum)
                        .SetCellValue("cust_name", dcDet.CustName)
                        .SetCellValue("cust_type", dcDet.CustType)
                        .SetCellValue("shared_payment", dcDet.SharedPayment)
                        .SetCellValue("record_id", dcDet.RecordId)
                        .SetCellValue("merged", dcDet.Merged)
                        .SetCellValue("log_count", dcDet.LogCount)
                        .SetCellValue("is_reviewed", dcDet.IsReviewed)
                        .SetCellValue("comm", dcDet.Comm)
                        .SetCellValue("adj_shared_payment", dcDet.AdjSharedPayment)
                        .SetCellValue("referral", referral)
                        '.SetCellValue("perc_referral", dcDet.PercReferral)
                        totalReferral += referral
                    End With
                    grDet.Update()
                Next

                Dim referralList = GroupReferrals.Where(Function(p) p.ReferralID = empID).ToList()
                totalReferral = referralList.Sum(Function(p) p.TotalAmount)

                drr.GetChildRows("ReferralBonus").Clear()
                drr.GetChildRows("ReferralBonus").SetCount(referralList.Count)
                For j As Integer = 0 To referralList.Count - 1
                    Dim dcRef As CompanyGroupReferral = referralList(j)
                    Dim orderNum = dcRef.OrderNum
                    Dim grRef = grr.ChildBands("ReferralBonus").Rows(j)
                    Dim drRef As UltraDataRow = grRef.ListObject
                    grRef.Tag = dcRef
                    drRef.Tag = dcRef
                    With dcRef
                        If .IssueDate.HasValue Then
                            drRef.SetCellValue("IssueDate", .IssueDate.Value.ToString("yyyy年MM月dd日"))
                        End If

                        Dim referralUser = Trim(.ReferralName)
                        If String.IsNullOrEmpty(.ReferralID) Then
                            referralUser = String.Format("{0} (外部)", referralUser)
                        End If
                        drRef.SetCellValue("ReferralUserName", referralUser)

                        drRef.SetCellValue("CustName", .CustName)
                        drRef.SetCellValue("OrderNum", .OrderNum)
                        drRef.SetCellValue("InitReferral", .InitOrder)
                        drRef.SetCellValue("SalePrice", .SalePrice)
                        drRef.SetCellValue("ReferralRate", .ReferralRate)
                        drRef.SetCellValue("ReferralAmount", .TotalAmount)
                        drRef.SetCellValue("ReferralCondition", .MatchCondition)

                    End With
                    grRef.Update()
                Next

                dc.Referral = totalReferral
                UpdateDynamicValues(grr)
                grr.Update()
            Next


            gr.Update()
            gr.Expanded = True
        Next
        IsDirty = False
        IsLocalDirty = False

        CheckIfUpdateAllow()
    End Sub

    Sub CheckIfUpdateAllow()
        Dim currentUserName = CurrentUser.instance.LoginInfo.emp_name
        Dim lastDay As Integer = 20
        Dim dteCurrentMonth = Factory.ServerDateTime
        Dim dtePrvMonth = dteCurrentMonth.AddMonths(-1)

        grdResult.DisplayLayout.Bands("醫師").Columns("OtherAdd").CellActivation = Activation.NoEdit
        grdResult.DisplayLayout.Bands("醫師").Columns("OtherSubstract").CellActivation = Activation.NoEdit
        grdResult.DisplayLayout.Bands("醫師").Columns("PaidClinicFee").CellActivation = Activation.AllowEdit

        '255, 192, 192
        grdResult.DisplayLayout.Bands("醫師").Columns("OtherAdd").CellButtonAppearance.BackColor = Color.FromArgb(255, 255, 192, 192)
        grdResult.DisplayLayout.Bands("醫師").Columns("OtherSubstract").CellButtonAppearance.BackColor = Color.FromArgb(255, 255, 192, 192)
        grdResult.DisplayLayout.Bands("醫師").Columns("PaidClinicFee").CellButtonAppearance.BackColor = Color.FromArgb(255, 255, 192, 192)

        'If (dteCurrentMonth.Year = ReportYear AndAlso dteCurrentMonth.Month = ReportMonth) = True OrElse
        '    (dtePrvMonth.Year = ReportYear AndAlso dtePrvMonth.Month = ReportMonth AndAlso dteCurrentMonth.Day < lastDay) = True Then

        '    grdResult.DisplayLayout.Bands("醫師").Columns("OtherAdd").CellActivation = Activation.NoEdit
        '    grdResult.DisplayLayout.Bands("醫師").Columns("OtherSubstract").CellActivation = Activation.NoEdit
        '    grdResult.DisplayLayout.Bands("醫師").Columns("PaidClinicFee").CellActivation = Activation.AllowEdit

        '    '255, 192, 192
        '    grdResult.DisplayLayout.Bands("醫師").Columns("OtherAdd").CellButtonAppearance.BackColor = Color.FromArgb(255, 255, 192, 192)
        '    grdResult.DisplayLayout.Bands("醫師").Columns("OtherSubstract").CellButtonAppearance.BackColor = Color.FromArgb(255, 255, 192, 192)
        '    grdResult.DisplayLayout.Bands("醫師").Columns("PaidClinicFee").CellButtonAppearance.BackColor = Color.FromArgb(255, 255, 192, 192)
        'Else
        '    grdResult.DisplayLayout.Bands("醫師").Columns("OtherAdd").CellActivation = Activation.Disabled
        '    grdResult.DisplayLayout.Bands("醫師").Columns("OtherSubstract").CellActivation = Activation.Disabled
        '    grdResult.DisplayLayout.Bands("醫師").Columns("PaidClinicFee").CellActivation = Activation.NoEdit

        '    grdResult.DisplayLayout.Bands("醫師").Columns("OtherAdd").CellButtonAppearance.BackColor = Color.Transparent
        '    grdResult.DisplayLayout.Bands("醫師").Columns("OtherSubstract").CellButtonAppearance.BackColor = Color.Transparent
        '    grdResult.DisplayLayout.Bands("醫師").Columns("PaidClinicFee").CellButtonAppearance.BackColor = Color.Transparent
        'End If
    End Sub

    Sub UpdateDynamicValues(grr As UltraGridRow)
        Dim drr As UltraDataRow = grr.ListObject
        Dim dc As CompanyGroupOperation = drr.Tag

        Dim totalReferral As Integer = dc.Referral
        Dim comm As Integer = dc.TotalAmount
        Dim otherAdd As Integer = dc.PreTaxAdjust
        Dim otherSubstract As Integer = dc.PostTaxAdjust
        Dim paidClinicFee As Integer = dc.PaidClinicFee
        Dim preBalance As Integer = 0
        Dim balance As Integer = 0
        Dim companyID = dc.CompanyID
        Dim empID = dc.EmpID
        Dim guaranteeSalary As Integer?


        Dim keep = GroupDoctorBonusKeeps.FirstOrDefault(Function(p) _
                                                                    p.CompanyID = companyID AndAlso
                                                                    p.EmpID = empID)

        If keep IsNot Nothing Then
            otherAdd = keep.OtherAdd
            paidClinicFee = keep.PaidClinicFee
            otherSubstract = keep.OtherSubstract
        End If
        dc.PreTaxAdjust = otherAdd
        dc.PostTaxAdjust = otherSubstract
        dc.PaidClinicFee = paidClinicFee

        Dim adjComm = comm + totalReferral
        Dim monthlyTotalPayment As Integer = 0
        If adjComm > paidClinicFee Then
            preBalance = adjComm - paidClinicFee
            monthlyTotalPayment = adjComm
        Else
            monthlyTotalPayment = paidClinicFee
        End If

        Dim emp As CompanyGroupEmployee = GetGroupEmployee(empID, companyID)

        Dim salaryFileRatio As Double? = 0
        Dim IncomeTaxWithheldRatio As Double? = 0
        Dim HealthInsuranceWithheldRatio As Double? = 0

        If emp IsNot Nothing Then
            If GroupSetting IsNot Nothing Then
                If Not emp.IncomeTaxWithheldRatio.HasValue Then
                    emp.IncomeTaxWithheldRatio = GroupSetting.IncomeTaxWithheldRatio
                End If
                If Not emp.HealthInsuranceWithheldRatio.HasValue Then
                    emp.HealthInsuranceWithheldRatio = GroupSetting.HealthcareAmendmentRatio
                End If
            End If

            guaranteeSalary = emp.GuaranteeSalary
            If emp.IncomeFileRatio.HasValue Then
                salaryFileRatio = emp.IncomeFileRatio.Value / 100
            End If

            IncomeTaxWithheldRatio = emp.IncomeTaxWithheldRatio
            HealthInsuranceWithheldRatio = emp.HealthInsuranceWithheldRatio
        End If
        '保證薪調整
        If Not guaranteeSalary.HasValue Then
            guaranteeSalary = 0
        End If

        Dim adjGuaranteeSalary As Integer = 0
        If guaranteeSalary > 0 Then
            If guaranteeSalary > monthlyTotalPayment Then
                adjGuaranteeSalary = guaranteeSalary - monthlyTotalPayment
            End If
        End If
        balance = preBalance + adjGuaranteeSalary + otherAdd


        Dim percIncomeTaxRatio As Double
        If Not IncomeTaxWithheldRatio.HasValue Then
            If GroupSetting IsNot Nothing Then
                IncomeTaxWithheldRatio = GroupSetting.IncomeTaxWithheldRatio
            Else
                IncomeTaxWithheldRatio = 0
            End If
            percIncomeTaxRatio = IncomeTaxWithheldRatio
        Else
            percinpercIncomeTaxRatiocometaxra = IncomeTaxWithheldRatio / 100
        End If

        If Not HealthInsuranceWithheldRatio.HasValue Then
            If GroupSetting IsNot Nothing Then
                HealthInsuranceWithheldRatio = GroupSetting.HealthcareAmendmentRatio
            Else
                HealthInsuranceWithheldRatio = 0
            End If
        End If

        '薪資申報數
        Dim salaryFileAmount As Integer = balance * salaryFileRatio
        '補充保費扣繳率
        Dim percHealthInsuranceWithheldRatio As Double = HealthInsuranceWithheldRatio
        '應扣小計
        Dim deductible As Integer = 0
        Dim bankDeposit As Integer = 0
        If emp IsNot Nothing Then
            Dim cal As New TaxEngine(ReportYear, ReportMonth, emp)

            cal.CalculateTax(salaryFileAmount)
            Dim incomeTax As Integer = cal.IncomeTax ' salaryFileAmount * percIncomeTaxRatio
            Dim HealthcareInsuranceAmendment As Integer = cal.PremiumAmendment ' salaryFileAmount * percHealthInsuranceWithheldRatio
            percIncomeTaxRatio = cal.IncomeTaxWithheldRatio
            percHealthInsuranceWithheldRatio = cal.PremiumRatio
            deductible = incomeTax + HealthcareInsuranceAmendment
            bankDeposit = balance - deductible + otherSubstract

            dc.Referral = totalReferral
            dc.PreTaxAdjust = otherAdd
            dc.PaidClinicFee = paidClinicFee
            dc.GuaranteeSalary = guaranteeSalary
            dc.AdjGuaranteeSalary = adjGuaranteeSalary
            dc.Balance = balance
            dc.SalaryFileRatio = salaryFileRatio.Value
            dc.SalaryFileAmount = salaryFileAmount
            dc.IncomeTax = incomeTax
            dc.HealthcareInsuranceAmendment = HealthcareInsuranceAmendment
            dc.HealthInsuranceWithheldRatio = percHealthInsuranceWithheldRatio
            dc.Deductible = deductible
            dc.PostTaxAdjust = otherSubstract
            dc.BankDeposit = bankDeposit

            drr.SetCellValue("Referral", totalReferral)
            drr.SetCellValue("PaidClinicFee", paidClinicFee)
            drr.SetCellValue("PreBalance", preBalance)
            grr.Cells("PreBalance").ToolTipText = String.Format("獎金小計 = 操作獎金({0}) + 轉介獎金({1}) - 已付診費（{2}）",
                                                             comm.ToString("#,##0"),
                                                             totalReferral.ToString("#,##0"),
                                                             paidClinicFee.ToString("#,##0"))


            drr.SetCellValue("AdjGuaranteeSalary", adjGuaranteeSalary)
            grr.Cells("AdjGuaranteeSalary").ToolTipText = String.Format("保證薪:{0}, 調整前應發獎金小計:{1}", guaranteeSalary.Value.ToString("#,##0"), monthlyTotalPayment.ToString("#,##0"))

            drr.SetCellValue("OtherAdd", otherAdd)
            drr.SetCellValue("Balance", balance)
            grr.Cells("Balance").ToolTipText = String.Format("應發小計 = 獎金小計({0}) + 稅前修正({1})",
                                                             preBalance.ToString("#,##0"),
                                                             otherAdd.ToString("#,##0"))
            drr.SetCellValue("SalaryFileRatio", salaryFileRatio.Value)
            drr.SetCellValue("SalaryFileAmount", salaryFileAmount)
            drr.SetCellValue("IncomeTax", incomeTax)
            grr.Cells("IncomeTax").ToolTipText = String.Format("所得稅率: {0}", percIncomeTaxRatio.ToString("0.##%"))

            drr.SetCellValue("HealthcareInsuranceAmendment", HealthcareInsuranceAmendment)
            grr.Cells("HealthcareInsuranceAmendment").ToolTipText = String.Format("補充保費扣繳率: {0}", percHealthInsuranceWithheldRatio.ToString("0.##%"))

            drr.SetCellValue("OtherSubstract", otherSubstract)
            drr.SetCellValue("Deductible", deductible)
            grr.Cells("Deductible").ToolTipText = String.Format("所得稅({0}) + 補充保費({1})",
                                                                incomeTax.ToString("#,##0"),
                                                                HealthcareInsuranceAmendment.ToString("#,##0"))

            drr.SetCellValue("BankDeposit", bankDeposit)
            grr.Cells("BankDeposit").ToolTipText = String.Format("應發小計({0}) - 應扣小計({1}) + 稅後修正({2})",
                                                                 balance.ToString("#,##0"),
                                                                 deductible.ToString("#,##0"),
                                                                 otherSubstract.ToString("#,##0"))


            drr.GetChildRows("Tax").Clear()
            drr.GetChildRows("Tax").SetCount(1)
            drr.GetChildRows("PremiumTax").Clear()
            drr.GetChildRows("PremiumTax").SetCount(1)
            Dim grT = grr.ChildBands("Tax").Rows(0)
            Dim drT As UltraDataRow = grT.ListObject
            Dim grP = grr.ChildBands("PremiumTax").Rows(0)
            Dim drP As UltraDataRow = grP.ListObject
            grT.Tag = dc
            drT.Tag = dc
            grP.Tag = dc
            drP.Tag = dc
            drT.SetCellValue("IncomeTaxType", cal.IncomeTaxTypeDescription)
            drT.SetCellValue("IncomeTaxWithheldRatio", percIncomeTaxRatio.ToString("0.#%"))
            drT.SetCellValue("Description", cal.所得稅計算說明)
            drT.SetCellValue("Formula", cal.所得稅公式說明)

            drP.SetCellValue("PremiumType", cal.PremiumTypeDescription)
            drP.SetCellValue("PremiumWithheldRatio", cal.PremiumRatio.Value.ToString("0.##%"))
            drP.SetCellValue("Description", cal.補充保費計算說明)
            drP.SetCellValue("Formula", cal.補充保費公式說明)

            grT.Update()
            grP.Update()

            grr.Update()
        Else
            'empty em
            Dim msg As String = ""
        End If

    End Sub

    Function GetGroupEmployee(empID As String, companyID As Integer) As CompanyGroupEmployee
        Dim empList = GroupEmployees.Where(Function(p) p.EmpID = empID).ToList()
        Dim emp As CompanyGroupEmployee = Nothing
        If empList.Count > 0 Then
            If empList.Count = 1 Then
                emp = empList(0)
            Else
                Dim emps = empList.Where(Function(p) p.CompanyID = companyID).ToList
                If emps.Count = 1 Then
                    emp = emps(0)
                Else
                    emp = empList(0)
                End If
            End If
        End If
        Return emp
    End Function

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
        'Select Case Trim(e.Row.Band.Key).ToLower()
        '    Case "record"
        '        If Not bwLoadSubItems.IsBusy Then
        '            pb.ShowLoadingBar("載入明細中")
        '            Dim order_num = e.Row.Cells("order_num").Value
        '            bwLoadSubItems.RunWorkerAsync(e.Row)
        '        End If
        'End Select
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

        Select Case e.Cell.Band.Key
            Case "醫師"
                Dim dc As CompanyGroupOperation = e.Cell.Row.Tag
                Dim empID = dc.EmpID
                Dim companyID = dc.CompanyID

                Dim keep = GroupDoctorBonusKeeps.FirstOrDefault(Function(p) _
                                                                    p.CompanyID = companyID AndAlso
                                                                    p.EmpID = empID)
                If keep Is Nothing Then
                    keep = New CompanyGroupDoctorBonusKeep
                    keep.RecordState = BaseBeauty.enuRecordState.Inserted
                    keep.Pkey = Guid.NewGuid
                    GroupDoctorBonusKeeps.Add(keep)
                    keep.ReportMonth = dc.ReportMonth
                    keep.ReportYear = dc.ReportYear
                    keep.CompanyID = companyID
                    keep.EmpID = empID
                    keep.EmpName = dc.EmpName
                End If

                If Not keep.OtherAdd.HasValue Then
                    keep.OtherAdd = 0
                End If
                If Not keep.PaidClinicFee.HasValue Then
                    keep.PaidClinicFee = 0
                End If
                If Not keep.OtherSubstract.HasValue Then
                    keep.OtherSubstract = 0
                End If
                Dim otherAdd As Integer = keep.OtherAdd
                Dim otherSubstract As Integer = keep.OtherSubstract
                Dim paidClinicFee As Integer = keep.PaidClinicFee

                Select Case e.Cell.Column.Key
                    Case "OtherAdd"
                        otherAdd = e.Cell.Value
                        keep.OtherAdd = otherAdd
                        dc.PreTaxAdjust = otherAdd
                    Case "OtherSubstract"
                        otherSubstract = e.Cell.Value
                        keep.OtherSubstract = otherSubstract
                        dc.PostTaxAdjust = otherSubstract
                    Case "PaidClinicFee"
                        paidClinicFee = e.Cell.Value
                        keep.PaidClinicFee = paidClinicFee
                        dc.PaidClinicFee = paidClinicFee
                End Select

                If keep.RecordState <> BaseBeauty.enuRecordState.Inserted Then
                    keep.RecordState = BaseBeauty.enuRecordState.Modified
                End If

                Dim balance As Integer = 0
                Dim comm = dc.TotalAmount
                Dim referral = e.Cell.Row.Cells("Referral").Value
                Dim adjComm = comm + referral
                If adjComm > paidClinicFee Then
                    balance = adjComm - paidClinicFee
                End If

                '稅前修正
                balance = balance + otherAdd

                e.Cell.Row.Cells("Balance").Value = balance
                dc.Balance = balance

                UpdateDynamicValues(e.Cell.Row)

                IsDirty = True
                IsLocalDirty = True
                'RaiseEvent OnUpdateSaveButtonStatus(True)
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

    Sub UpdateData()
        grdResult.PerformAction(UltraGridAction.ExitEditMode)
        If Not bwUpdateData.IsBusy Then
            pb.ShowLoadingBar("儲存變更中...")
            bwUpdateData.RunWorkerAsync()
        End If
    End Sub

    Private Sub bwUpdateDoctorReferral_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdateData.DoWork
        Dim rs = CompGroupFactory.Instance.UpdateGroupDoctorBonusKeeps(GroupDoctorBonusKeeps, KeepDescriptionList)
        e.Result = rs
    End Sub

    Public Event OnUpdateDataSuccess(msg As String)
    Public Event OnUpdateReferralCompleted()
    Private Sub bwUpdateDoctorReferral_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUpdateData.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then

                            'Factory.ShowBalloonTip("儲存變更 成功")
                            IsDirty = False
                            IsLocalDirty = False
                            RaiseEvent OnUpdateDataSuccess("儲存變更 成功")
                        Else
                            MessageBox.Show(rs.message, "儲存失敗", MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub
    Private Sub grdResult_ClickCellButton(sender As Object, e As CellEventArgs) Handles grdResult.ClickCellButton
        Dim dc As CompanyGroupOperation = e.Cell.Row.Tag
        Dim empID = dc.EmpID
        Dim empName = dc.EmpName
        Dim companyID = dc.CompanyID
        Dim keep = GroupDoctorBonusKeeps.FirstOrDefault(Function(p) p.CompanyID = companyID AndAlso p.EmpID = empID)
        If keep Is Nothing Then
            keep = New CompanyGroupDoctorBonusKeep
            GroupDoctorBonusKeeps.Add(keep)
            keep.Pkey = Guid.NewGuid()
            keep.ReportYear = ReportYear
            keep.ReportMonth = ReportMonth
            keep.EmpID = empID
            keep.EmpName = empName
            keep.CompanyID = companyID
        End If
        Dim keepPkey As Guid = keep.Pkey
        Dim frm As New frmKeepDescription
        Dim propName As String = e.Cell.Column.Key
        frm.ReportYear = ReportYear
        frm.ReportMonth = ReportMonth
        frm.KeepPkey = keepPkey

        Select Case propName
            Case "OtherAdd", "OtherSubstract", "PaidClinicFee"
                Dim descriptionList = KeepDescriptionList.Where(Function(p) p.KeepPkey = keepPkey AndAlso
                                                                    p.PropName = propName AndAlso
                                                                    p.RecordState <> BaseBeauty.enuRecordState.Deleted
                                                                    ).ToList()


                frm.DescriptionList = descriptionList

                frm.PropName = e.Cell.Column.Key
                If frm.ShowDialog() = DialogResult.OK Then


                    Dim oldList = KeepDescriptionList.Where(Function(p) p.KeepPkey = keepPkey AndAlso
                                                                    p.PropName = propName
                                                                    ).ToList()

                    For Each delItem In oldList
                        KeepDescriptionList.Remove(delItem)
                    Next
                    KeepDescriptionList.AddRange(descriptionList)

                    Dim totalAmount As Integer = descriptionList.Where(Function(p) p.RecordState <> BaseBeauty.enuRecordState.Deleted).Sum(Function(p) p.Amount)
                    Select Case propName
                        Case "OtherAdd"
                            keep.OtherAdd = totalAmount
                            dc.PreTaxAdjust = totalAmount
                        Case "OtherSubstract"
                            keep.OtherSubstract = totalAmount
                            dc.PostTaxAdjust = totalAmount
                        Case "PaidClinicFee"
                            keep.PaidClinicFee = totalAmount
                            dc.PaidClinicFee = totalAmount
                    End Select
                    e.Cell.Value = totalAmount

                    IsDirty = True
                    IsLocalDirty = True
                End If
        End Select
    End Sub
End Class
