Imports BeautyDAL
Imports System.Text
Imports System.ComponentModel
Imports Infragistics.Win.UltraWinToolbars
Imports Infragistics.Win.UltraWinEditors

Public Class uc獎金總表_All
    Private _pComm As BeautyBase.Commission.Base.PersonalCommission

    Public Property CompName As String
    Public Property FormTitle As String = ""

    Public Property ReportYear As Integer
    Public Property ReportMonth As Integer

    Public Property GroupOperations As New List(Of CompanyGroupOperation)
    Public Property GroupOperationDoctors As New List(Of CompanyGroupOperationDoctor)
    Public Property GroupKeeps As New List(Of CompanyGroupKeep)
    Public Property GroupReferrals As New List(Of CompanyGroupReferral)
    Public Property GroupEmployees As New List(Of CompanyGroupEmployee)
    Public Property KeepDescriptionList As New List(Of CompanyGroupKeepDescription)
    Public Overloads Property ParentForm As frm獎金總表 = Nothing
    Public Property GroupSetting As New CompanyGroupSetting
    Public Property IncomeTaxTable As New List(Of Ent_IncomeTaxTable)
    Public Property AllList As List(Of sp_GetCompanyGroupAllResult)

    Public Property GroupAccumulation As New List(Of CompanyGroupAccumulation)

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


        '員工
        position = "Employee"
        'Dim empList = MengXingList.Where(Function(p) p.CompanyID = companyID).ToList()
        Dim empIDs = AllList.Select(Function(p) p.EmpID).Distinct().ToList

        dsEmployee.Rows.Clear()
        dsEmployee.Rows.SetCount(empIDs.Count)
        For i As Integer = 0 To empIDs.Count - 1
            Dim empID = empIDs(i)
            Dim emp = GetGroupEmployee(empID)
            Dim empList = AllList.Where(Function(p) p.EmpID = empID).ToList()
            Dim dc As New sp_GetCompanyGroupAllResult
            dc.EmpName = empList(0).EmpName
            dc.EmpID = empList(0).EmpID
            dc.HealthcarePremium = empList(0).HealthcarePremium
            If emp IsNot Nothing Then
                dc.Salary = emp.Salary
                dc.IncomeTaxType = emp.IncomeTaxType
                dc.PremiumType = emp.PremiumType
            End If

            If GroupSetting IsNot Nothing Then
                dc.IncomeTaxWithheldRatio = GroupSetting.IncomeTaxWithheldRatio
                dc.HealthcareAmendmentRatio = GroupSetting.HealthcareAmendmentRatio
            End If
            If dc.IncomeTaxType = "Type3" Then
                dc.IncomeTaxWithheldRatio = empList(0).IncomeTaxWithheldRatio
            End If
            'dc.HealthcareAmendmentRatio = empList(0).HealthcareAmendmentRatio

            If Not dc.IncomeTaxWithheldRatio.HasValue Then
                dc.IncomeTaxWithheldRatio = 0
            End If
            If Not dc.HealthcareAmendmentRatio.HasValue Then
                dc.HealthcareAmendmentRatio = 0
            End If
            If GroupSetting IsNot Nothing Then
                If dc.IncomeTaxWithheldRatio = 0 Then
                    dc.IncomeTaxWithheldRatio = GroupSetting.IncomeTaxWithheldRatio
                End If
                If dc.HealthcareAmendmentRatio = 0 Then
                    dc.HealthcareAmendmentRatio = GroupSetting.HealthcareAmendmentRatio
                End If
            End If

            Dim empName As String = dc.EmpName
            Dim gr = grdResult.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = dc
            dr.Tag = dc

            If String.IsNullOrEmpty(dc.EmpName) Then
                dr.SetCellValue("EmpName", dc.EmpID)
            Else
                dr.SetCellValue("EmpName", dc.EmpName)
            End If
            If (dc.EmpName & "").Contains("**") Then
                '外部人員
                gr.Appearance.BackColor = Color.FromArgb(255, 224, 230, 255)
            End If

            dr.GetChildRows("Bonus").Clear()
            dr.GetChildRows("Bonus").SetCount(empList.Count)

            For j As Integer = 0 To empList.Count - 1
                Dim dcB = empList(j)
                Dim grB = gr.ChildBands("Bonus").Rows(j)
                Dim drB As UltraDataRow = grB.ListObject
                drB.Tag = dcB
                grB.Tag = dcB

                Dim clinicName As String = ""
                Dim companyID = dcB.CompanyID.Value
                Select Case dcB.CompanyID
                    Case 1
                        clinicName = "台北"
                    Case 2
                        clinicName = "高雄"
                    Case 3
                        clinicName = "台南"
                    Case Else

                End Select

                drB.SetCellValue("ClinicName", clinicName)
                drB.SetCellValue("PerformanceBonus", dcB.PerformanceBonus)
                drB.SetCellValue("IncentiveBonus", dcB.IncentiveBonus)
                drB.SetCellValue("ReferralBonus", dcB.ReferralBonus)
                drB.SetCellValue("OperationBonus", dcB.OperationBonus)
                drB.SetCellValue("GroupBonus", dcB.GroupBonus)
                drB.SetCellValue("SurgeryBonus", dcB.SurgeryBonus)
                drB.SetCellValue("AnesthesiaBonus", dcB.AnesthesiaBonus)
                drB.SetCellValue("SaleBonus", dcB.SaleBonus)
                drB.SetCellValue("PreBalance", dcB.PreBalance)

                Dim referralList = GroupReferrals.Where(Function(p) p.CompanyID = companyID And p.ReferralID = empID).ToList
                drB.GetChildRows("Referral").Clear()
                drB.GetChildRows("Referral").SetCount(referralList.Count)
                For r As Integer = 0 To referralList.Count - 1
                    Dim grD = grB.ChildBands("Referral").Rows(r)
                    Dim drD As UltraDataRow = grD.ListObject
                    Dim dcD As CompanyGroupReferral = referralList(r)
                    drD.Tag = dcD
                    grD.Tag = dcD
                    drD.SetCellValue("OrderNum", dcD.OrderNum)
                    drD.SetCellValue("IssueDate", dcD.IssueDate.Value.ToString("yyyy年MM月dd日"))
                    drD.SetCellValue("ReferralBonus", dcD.TotalAmount)
                    grdResult.Update()
                Next
                grB.Update()
            Next


            Dim performanceBonus = empList.Sum(Function(p) p.PerformanceBonus)
            dc.PerformanceBonus = performanceBonus


            Dim incentiveBonus = empList.Sum(Function(p) p.IncentiveBonus)
            dc.IncentiveBonus = incentiveBonus
            Dim referralBonus = empList.Sum(Function(p) p.ReferralBonus)
            dc.ReferralBonus = referralBonus

            Dim groupBonus = empList.Sum(Function(p) p.GroupBonus)
            dc.GroupBonus = groupBonus
            Dim surgeryBonus = empList.Sum(Function(p) p.SurgeryBonus)
            dc.SurgeryBonus = surgeryBonus
            Dim anesthesiaBonus = empList.Sum(Function(p) p.AnesthesiaBonus)
            dc.AnesthesiaBonus = anesthesiaBonus
            Dim saleBonus = empList.Sum(Function(p) p.SaleBonus)
            dc.SaleBonus = saleBonus



            Dim operationBonus = empList.Sum(Function(p) p.OperationBonus)
            dc.OperationBonus = operationBonus


            Dim preBalance = empList.Sum(Function(p) p.PreBalance)
            dc.PreBalance = preBalance
            dr.SetCellValue("PreBalance", preBalance)

            If Not dc.PreAdjust.HasValue Then
                dc.PreAdjust = 0
            End If
            If Not dc.PostAdjust.HasValue Then
                dc.PostAdjust = 0
            End If
            dc.PreBalance = preBalance

            UpdateDynamicValues(gr)
            gr.Update()
        Next
        grdResult.DisplayLayout.Bands(0).Columns("EmpName").SortIndicator = SortIndicator.Ascending
        grdResult.Update()

        IsDirty = False
        IsLocalDirty = False

        CheckIfUpdateAllow()

        UpdateAccumulation()
    End Sub

    Sub CheckIfUpdateAllow()
        Dim currentUserName = CurrentUser.instance.LoginInfo.emp_name
        Dim lastDay As Integer = 20
        Dim dteCurrentMonth = Factory.ServerDateTime
        Dim dtePrvMonth = dteCurrentMonth.AddMonths(-1)


        grdResult.DisplayLayout.Bands(0).Columns("OtherAdd").CellActivation = Activation.NoEdit
        grdResult.DisplayLayout.Bands(0).Columns("OtherSubstract").CellActivation = Activation.NoEdit

        '255, 192, 192
        grdResult.DisplayLayout.Bands(0).Columns("OtherAdd").CellButtonAppearance.BackColor = Color.FromArgb(255, 255, 192, 192)
        grdResult.DisplayLayout.Bands(0).Columns("OtherSubstract").CellButtonAppearance.BackColor = Color.FromArgb(255, 255, 192, 192)

        'If (dteCurrentMonth.Year = ReportYear AndAlso dteCurrentMonth.Month = ReportMonth) = True OrElse
        '    (dtePrvMonth.Year = ReportYear AndAlso dtePrvMonth.Month = ReportMonth AndAlso dteCurrentMonth.Day < lastDay) = True OrElse
        '    frm獎金總表.IsPowerUp = True Then

        '    grdResult.DisplayLayout.Bands(0).Columns("OtherAdd").CellActivation = Activation.NoEdit
        '    grdResult.DisplayLayout.Bands(0).Columns("OtherSubstract").CellActivation = Activation.NoEdit

        '    '255, 192, 192
        '    grdResult.DisplayLayout.Bands(0).Columns("OtherAdd").CellButtonAppearance.BackColor = Color.FromArgb(255, 255, 192, 192)
        '    grdResult.DisplayLayout.Bands(0).Columns("OtherSubstract").CellButtonAppearance.BackColor = Color.FromArgb(255, 255, 192, 192)
        'Else
        '    grdResult.DisplayLayout.Bands(0).Columns("OtherAdd").CellActivation = Activation.Disabled
        '    grdResult.DisplayLayout.Bands(0).Columns("OtherSubstract").CellActivation = Activation.Disabled

        '    grdResult.DisplayLayout.Bands(0).Columns("OtherAdd").CellButtonAppearance.BackColor = Color.Transparent
        '    grdResult.DisplayLayout.Bands(0).Columns("OtherSubstract").CellButtonAppearance.BackColor = Color.Transparent
        'End If
    End Sub

    Public Sub LoadDataBak()
        Dim perm = CurrentUser.instance.LoginInfo.ValidatePermission("OPSUMMBONUS")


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


            '員工
            position = "Emp"
            Dim empList = AllList.Where(Function(p) p.CompanyID = companyID).ToList()
            dr.GetChildRows(position).Clear()
            dr.GetChildRows(position).SetCount(empList.Count)
            For i As Integer = 0 To empList.Count - 1

                Dim grr = gr.ChildBands(position).Rows(i)
                Dim drr As UltraDataRow = grr.ListObject
                Dim dc As sp_GetCompanyGroupAllResult = empList(i)
                grr.Tag = dc
                drr.Tag = dc

                Dim empID = dc.EmpID

                drr.SetCellValue("EmpName", dc.EmpName)

                drr.GetChildRows("Bonus").Clear()
                drr.GetChildRows("Bonus").SetCount(1)

                Dim grB = grr.ChildBands("Bonus").Rows(0)
                Dim drB As UltraDataRow = grB.ListObject
                drB.Tag = dc
                grB.Tag = dc
                drB.SetCellValue("PerformanceBonus", dc.PerformanceBonus)
                drB.SetCellValue("IncentiveBonus", dc.IncentiveBonus)
                drB.SetCellValue("ReferralBonus", dc.ReferralBonus)
                drB.SetCellValue("OperationBonus", dc.OperationBonus)
                drB.SetCellValue("PreBalance", dc.PreBalance)
                grB.Update()
                'grr.Expanded = True

                grr.Update()

                Dim performanceBonus = dc.PerformanceBonus.Value
                Dim incentiveBonus = dc.IncentiveBonus.Value
                Dim referralBonus = dc.ReferralBonus.Value
                Dim preBalance As Integer = dc.PreBalance

                If Not dc.PreAdjust.HasValue Then
                    dc.PreAdjust = 0
                End If
                If Not dc.PostAdjust.HasValue Then
                    dc.PostAdjust = 0
                End If
                dc.PreBalance = preBalance
                drr.SetCellValue("PreBalance", dc.PreBalance)
                UpdateDynamicValues(grr)
                grr.Update()
            Next


            gr.Update()
            gr.Expanded = True
        Next
        IsDirty = False
        IsLocalDirty = False
    End Sub

    Function GetGroupEmployee(empID As String) As CompanyGroupEmployee
        Dim empList = GroupEmployees.Where(Function(p) p.EmpID = empID AndAlso (p.CompanyName & "").Contains(CompName)).ToList()
        Dim emp As CompanyGroupEmployee = Nothing
        If empList.Count > 0 Then
            If empList.Count = 1 Then
                emp = empList(0)
            Else
                Dim emps = empList.Where(Function(p) (p.CompanyName & "").Contains(CompName)).ToList
                If emps.Count > 0 Then
                    If emps.Count = 1 Then
                        emp = emps(0)
                    Else
                        emp = emps.FirstOrDefault(Function(p) p.Salary.HasValue)
                        If emp Is Nothing Then
                            emp = emps(0)
                        End If
                    End If
                Else
                    emp = empList(0)
                End If
            End If
        End If
        Return emp
    End Function
    Sub UpdateDynamicValues(gr As UltraGridRow)
        Dim dr As UltraDataRow = gr.ListObject
        Dim dc As sp_GetCompanyGroupAllResult = dr.Tag

        If Not dc.PreAdjust.HasValue Then
            dc.PreAdjust = 0
        End If
        If Not dc.PostAdjust.HasValue Then
            dc.PostAdjust = 0
        End If
        If Not dc.PreBalance.HasValue Then
            dc.PreBalance = 0
        End If
        If Not dc.Salary.HasValue Then
            dc.Salary = 0
        End If

        If Not dc.IncomeTaxWithheldRatio.HasValue Then
            dc.IncomeTaxWithheldRatio = 0
        End If
        If Not dc.HealthcareAmendmentRatio.HasValue Then
            dc.HealthcareAmendmentRatio = 0
        End If
        If Not dc.Salary.HasValue Then
            dc.Salary = 0
        End If

        Dim preTaxAdjust As Integer = dc.PreAdjust
        Dim postTaxAdjust As Integer = dc.PostAdjust
        Dim preBalance As Integer = dc.PreBalance
        Dim balance As Integer = 0
        Dim companyID = dc.CompanyID
        Dim empID = dc.EmpID
        Dim salary = dc.Salary
        Dim IncomeTaxWithheldRatio = dc.IncomeTaxWithheldRatio
        Dim HealthInsuranceWithheldRatio = dc.HealthcareAmendmentRatio
        Dim performanceBonus = dc.PerformanceBonus
        Dim incentiveBonus = dc.IncentiveBonus
        Dim referralBonus = dc.ReferralBonus
        Dim operationBonus = dc.OperationBonus
        Dim groupBonus = IIf(dc.GroupBonus.HasValue, dc.GroupBonus, 0)
        Dim surgeryBonus As Integer = IIf(dc.SurgeryBonus.HasValue, dc.SurgeryBonus, 0)
        Dim anesthesiaBonus As Integer = IIf(dc.AnesthesiaBonus.HasValue, dc.AnesthesiaBonus, 0)
        Dim saleBonus As Integer = IIf(dc.SaleBonus.HasValue, dc.SaleBonus, 0)

        Dim keep = GroupKeeps.FirstOrDefault(Function(p) _
                                                                    p.CompanyName = CompName AndAlso
                                                                    p.EmpID = empID)

        If keep IsNot Nothing Then
            If Not keep.PreTaxAdjust.HasValue Then
                keep.PreTaxAdjust = 0
            End If
            preTaxAdjust = keep.PreTaxAdjust
            If Not keep.PostTaxAdjust.HasValue Then
                keep.PostTaxAdjust = 0
            End If
            postTaxAdjust = keep.PostTaxAdjust
        End If
        dc.PreAdjust = preTaxAdjust
        dc.PostAdjust = postTaxAdjust

        preBalance = performanceBonus + incentiveBonus + referralBonus + operationBonus + groupBonus + surgeryBonus + saleBonus + anesthesiaBonus

        balance = preBalance + preTaxAdjust

        If balance < 0 Then
            '應發小計為負數
            balance = 0
        End If

        dc.PreBalance = preBalance
        dc.Balance = balance

        Dim emp As CompanyGroupEmployee = GetGroupEmployee(empID)

        '應扣小計
        Dim taxWithheld As Integer = 0
        '實發金額
        Dim bankDeposit As Integer = 0

        '所得稅
        Dim incomeTax As Integer = 0
        '補充保費
        Dim premiumAmendment As Integer = 0
        Dim description As String = ""
        Dim description1 As String = ""
        Dim typeFormula As String = ""
        Dim typeFormula1 As String = ""
        Dim empAccumulation As New List(Of CompanyGroupAccumulation)
        If emp IsNot Nothing Then
            Dim cal As New TaxEngine(ReportYear, ReportMonth, emp)
            cal.GroupAccumulation = GroupAccumulation
            'cal.CalculateTax(balance)
            If Not dc.IncomeTaxWithheldRatio.HasValue Then
                dc.IncomeTaxWithheldRatio = 0
            End If
            cal.IncomeTaxWithheldRatio = dc.IncomeTaxWithheldRatio
            If Not dc.HealthcareAmendmentRatio.HasValue Then
                dc.HealthcareAmendmentRatio = 0
            End If
            cal.PremiumRatio = dc.HealthcareAmendmentRatio
            cal.IncomeTaxTable = IncomeTaxTable

            cal.CalculateTax(balance)

            incomeTax = cal.IncomeTax
            premiumAmendment = cal.PremiumAmendment
            description = cal.所得稅計算說明
            description1 = cal.補充保費計算說明
            typeFormula = cal.所得稅公式說明
            typeFormula1 = cal.補充保費公式說明
            empAccumulation = cal.EmpAccumulation

            dc.IncomeTaxWithheldRatio = cal.IncomeTaxWithheldRatio

            If String.IsNullOrEmpty(dc.IncomeTaxType1) Then
                dc.IncomeTaxType1 = cal.IncomeTaxTypeDescription
            End If

            If String.IsNullOrEmpty(dc.PremiumType1) Then
                dc.PremiumType1 = cal.PremiumTypeDescription
            End If
        End If

        dr.GetChildRows("Tax").Clear()
        dr.GetChildRows("Tax").SetCount(1)
        dr.GetChildRows("PremiumTax").Clear()
        dr.GetChildRows("PremiumTax").SetCount(1)

        Dim grT = gr.ChildBands("Tax").Rows(0)
        Dim drT As UltraDataRow = grT.ListObject
        Dim grP = gr.ChildBands("PremiumTax").Rows(0)
        Dim drP As UltraDataRow = grP.ListObject

        grT.Tag = dc
        drT.Tag = dc
        grP.Tag = dc
        drP.Tag = dc

        drT.SetCellValue("IncomeTaxType", dc.IncomeTaxType1)

        If dc.IncomeTaxWithheldRatio.HasValue Then
            drT.SetCellValue("IncomeTaxWithheldRatio", dc.IncomeTaxWithheldRatio.Value.ToString("0.#%"))
        End If
        drT.SetCellValue("Description", description)
        drT.SetCellValue("Formula", typeFormula)

        drP.SetCellValue("PremiumType", dc.PremiumType1)
        If Not dc.HealthcareAmendmentRatio.HasValue Then
            dc.HealthcareAmendmentRatio = 0
        End If
        drP.SetCellValue("PremiumWithheldRatio", dc.HealthcareAmendmentRatio.Value.ToString("0.##%"))
        drP.SetCellValue("Formula", typeFormula1)
        drP.SetCellValue("Description", description1)


        drP.GetChildRows("Accumulation").Clear()
        drP.GetChildRows("Accumulation").SetCount(empAccumulation.Count)

        For i As Integer = 0 To empAccumulation.Count - 1
            Dim dcA As CompanyGroupAccumulation = empAccumulation(i)
            Dim grA = grP.ChildBands("Accumulation").Rows(i)
            Dim drA As UltraDataRow = grA.ListObject
            grA.Tag = dcA
            drA.Tag = dcA
            drA.SetCellValue("ReportYear", dcA.ReportYear)
            drA.SetCellValue("ReportMonth", dcA.ReportMonth)
            drA.SetCellValue("Balance", dcA.Balance)
            drA.SetCellValue("Salary", dcA.Salary)
            drA.SetCellValue("InsuranceAmount", dcA.InsuranceAmount)
            Dim totalAmount As Integer = dcA.Balance + dcA.Salary - dcA.InsuranceAmount
            If totalAmount < 0 Then
                totalAmount = 0
            End If
            If dcA.PremiumType <> dc.PremiumType Then
                totalAmount = 0

                grA.ToolTipText = String.Format("非 {0}, 不予累計", TaxEngine.GetPremiumTypeDescription(dc.PremiumType))
                grA.Cells("Balance").Appearance.FontData.Strikeout = Infragistics.Win.DefaultableBoolean.True
                grA.Cells("Salary").Appearance.FontData.Strikeout = Infragistics.Win.DefaultableBoolean.True
                grA.Cells("InsuranceAmount").Appearance.FontData.Strikeout = Infragistics.Win.DefaultableBoolean.True
            End If
            drA.SetCellValue("TotalAmount", totalAmount)

            Dim premiumType As String = TaxEngine.GetPremiumTypeDescription(dcA.PremiumType)
            drA.SetCellValue("PremiumType", premiumType)

            grA.Update()
        Next

        taxWithheld = incomeTax + premiumAmendment
        bankDeposit = balance - taxWithheld + postTaxAdjust

        If bankDeposit < 0 Then
            '實發金額為負金額
            bankDeposit = 0
        End If

        dr.SetCellValue("OtherAdd", preTaxAdjust)
        dr.SetCellValue("Balance", balance)
        dr.SetCellValue("IncomeTax", incomeTax)

        dr.SetCellValue("HealthcareAmendment", premiumAmendment)

        dr.SetCellValue("OtherSubstract", postTaxAdjust)
        dr.SetCellValue("TaxWithheld", taxWithheld)
        dr.SetCellValue("BankDeposit", bankDeposit)
        gr.Update()


        dc.IncomeTax = incomeTax
        dc.HealthcareAmendment = premiumAmendment
        dc.TaxWithheld = taxWithheld
        dc.PostAdjust = postTaxAdjust
        dc.BankDeposit = bankDeposit
    End Sub

    Sub UpdateAccumulation()
        Dim currentUserName = CurrentUser.instance.LoginInfo.emp_name
        Dim lastDay As Integer = 20
        'Dim dteCurrentMonth = Factory.ServerDateTime
        'Dim dtePrvMonth = dteCurrentMonth.AddMonths(-1)
        'If (dteCurrentMonth.Year = ReportYear AndAlso dteCurrentMonth.Month = ReportMonth) = True OrElse
        '    (dtePrvMonth.Year = ReportYear AndAlso dtePrvMonth.Month = ReportMonth AndAlso dteCurrentMonth.Day < lastDay) = True OrElse
        '    frm獎金總表.IsPowerUp Then
        '允許當月或者上一個月, 但當月日期必須20日之前


        Dim lst As New List(Of CompanyGroupAccumulation)
            For Each item In grdResult.Rows
                Dim dc As sp_GetCompanyGroupAllResult = item.Tag

                Dim newAccumulation As New CompanyGroupAccumulation
                With newAccumulation
                    .Pkey = Guid.NewGuid
                    .ReportYear = ReportYear
                    .ReportMonth = ReportMonth
                    .EmpID = dc.EmpID
                    .EmpName = dc.EmpName
                    .CompanyName = CompName
                    .PreBalance = 0
                    .PreTaxAdjust = 0
                    .Balance = dc.Balance
                    .Salary = dc.Salary
                    If Not dc.HealthcarePremium.HasValue Then
                        dc.HealthcarePremium = 0
                    End If
                    .InsuranceAmount = dc.HealthcarePremium
                    .IncomeTaxType = dc.IncomeTaxType
                    .PremiumType = dc.PremiumType
                    .CreateDate = DateTime.Now
                    .CreateUser = currentUserName
                End With
                lst.Add(newAccumulation)
            Next


            If Not bwUpdateAccumulation.IsBusy Then
                bwUpdateAccumulation.RunWorkerAsync(lst)
            End If
        'End If
    End Sub

    Sub UpdateDoctorGrid(grr As UltraGridRow)
        Dim drr As UltraDataRow = grr.ListObject
        Dim doctor_name = grr.Cells("EmpName").Value
        Dim doctor_id = grr.Cells("EmpName").Tag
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
                                - adj_prod_cost _
                                - shared_referral)

                    tip_total_adj_shared_payment = String.Format("分攤後收款分配:{0} - 信用卡成本:{1} - 贈品成本:{2} - 消耗成本:{3} - 麻醉成本:{4} - 轉介分配:{5}", adj_sharedpayment _
                                                                         , shared_credit_cost _
                                                                         , shared_free_cost _
                                                                         , adj_prod_cost _
                                                                         , adj_anesthesia_cost _
                                                                         , shared_referral)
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
        If e.Row.Band.Key = "Employee" AndAlso e.Row.Expanded = True Then
            e.Row.ExpandAll()
        End If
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
            Case "Employee"
                Dim dc As sp_GetCompanyGroupAllResult = e.Cell.Row.Tag
                Dim empID = dc.EmpID
                Dim companyID = dc.CompanyID

                Dim keep = GroupKeeps.FirstOrDefault(Function(p) _
                                                                    p.CompanyName = CompName AndAlso
                                                                    p.EmpID = empID)
                If keep Is Nothing Then
                    keep = New CompanyGroupKeep
                    keep.RecordState = BaseBeauty.enuRecordState.Inserted
                    keep.Pkey = Guid.NewGuid
                    GroupKeeps.Add(keep)
                    keep.ReportMonth = ReportYear
                    keep.ReportYear = ReportMonth
                    keep.CompanyName = CompName
                    keep.EmpID = empID
                    keep.EmpName = dc.EmpName
                End If

                If Not keep.PreTaxAdjust.HasValue Then
                    keep.PreTaxAdjust = 0
                End If
                If Not keep.PostTaxAdjust.HasValue Then
                    keep.PostTaxAdjust = 0
                End If
                Dim preTaxAdjust As Integer = keep.PreTaxAdjust
                Dim postTaxAdjust As Integer = keep.PostTaxAdjust

                Select Case e.Cell.Column.Key
                    Case "OtherAdd"
                        preTaxAdjust = e.Cell.Value
                        keep.PreTaxAdjust = preTaxAdjust
                        dc.PreAdjust = preTaxAdjust
                    Case "OtherSubstract"
                        postTaxAdjust = e.Cell.Value
                        keep.PostTaxAdjust = postTaxAdjust
                        dc.PostAdjust = postTaxAdjust
                End Select

                If keep.RecordState <> BaseBeauty.enuRecordState.Inserted Then
                    keep.RecordState = BaseBeauty.enuRecordState.Modified
                End If

                Dim balance As Integer = 0
                '稅前修正
                Dim preBalance = dc.PreBalance

                balance = preBalance + preTaxAdjust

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
        Dim rs = CompGroupFactory.Instance.UpdateGroupKeeps(GroupKeeps, KeepDescriptionList)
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
                            UpdateAccumulation()
                        Else
                            MessageBox.Show(rs.message, "儲存失敗", MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub
    Private Sub grdResult_ClickCellButton(sender As Object, e As CellEventArgs) Handles grdResult.ClickCellButton
        If e.Cell.Row.Band.ParentBand Is Nothing Then
            Dim dc As sp_GetCompanyGroupAllResult = e.Cell.Row.Tag
            Dim empID = dc.EmpID
            Dim empName = dc.EmpName
            Dim companyID = dc.CompanyID
            Dim keep = GroupKeeps.FirstOrDefault(Function(p) p.CompanyName = CompName AndAlso p.EmpID = empID)
            If keep Is Nothing Then
                keep = New CompanyGroupKeep
                GroupKeeps.Add(keep)
                keep.Pkey = Guid.NewGuid()
                keep.ReportYear = ReportYear
                keep.ReportMonth = ReportMonth
                keep.CompanyName = CompName
                keep.EmpID = empID
                keep.EmpName = empName
                keep.RecordState = BaseBeauty.enuRecordState.Inserted
            End If
            Dim keepPkey As Guid = keep.Pkey
            Dim frm As New frmKeepDescription
            Dim propName As String = e.Cell.Column.Key
            frm.ReportYear = ReportYear
            frm.ReportMonth = ReportMonth
            frm.KeepPkey = keepPkey

            Select Case propName
                Case "OtherAdd", "OtherSubstract"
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
                                keep.PreTaxAdjust = totalAmount
                                dc.PreAdjust = totalAmount
                            Case "OtherSubstract"
                                keep.PostTaxAdjust = totalAmount
                                dc.PostAdjust = totalAmount
                        End Select
                        e.Cell.Value = totalAmount

                        IsDirty = True
                        IsLocalDirty = True

                        UpdateData()
                    End If
            End Select
        Else
            If e.Cell.Row.Band.Key = "Tax" Then
                Dim dc As sp_GetCompanyGroupAllResult = e.Cell.Row.Tag
                Select Case e.Cell.Column.Key
                    Case "IncomeTaxType"
                        If dc.IncomeTaxType = "Type2" Then
                            Dim frm As New frm所得稅扣繳表()
                            frm.IncomeTaxTable = IncomeTaxTable
                            frm.DependentCount = 0
                            frm.Income = dc.Balance
                            frm.Show()
                        End If
                End Select
            End If
        End If
    End Sub

    Public Function GetPrintData() As List(Of sp_GetCompanyGroupAllResult)
        Dim retVal As New List(Of sp_GetCompanyGroupAllResult)
        For Each item In grdResult.Rows
            retVal.Add(item.Tag)
        Next

        Return retVal
    End Function

    Private Sub bwUpdateAccumulation_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdateAccumulation.DoWork
        Dim lst As List(Of CompanyGroupAccumulation) = e.Argument
        Dim rs = CompGroupFactory.Instance.UpdateCompanyGroupAccumulation(lst)
    End Sub

    Private Sub dsEmployee_CellDataRequested(sender As Object, e As CellDataRequestedEventArgs) Handles dsEmployee.CellDataRequested

    End Sub
End Class
