Imports BeautyBase
Imports Infragistics.Win.UltraWinGrid
Imports Infragistics.Win.UltraWinCalcManager
Imports System.ComponentModel
Imports Infragistics.Win.UltraWinTabControl
Imports System.Text
Imports Infragistics.Win.UltraWinToolTip

Public Class frm獎金總表_最佳版本

    Public Property OptimalVersion As CompanyGroupOptimalVersion

    Public Shared Property IsPowerUp As Boolean = False
    ReadOnly LockReportType As String = "獎金總表"
    ReadOnly Property CompanyID As Integer
        Get
            Return SysInfo.CompanyInfo.store_id
        End Get
    End Property

    Function GetLocalCompanyShortName() As String
        Dim comapanyName As String = ""
        Dim companyID = SysInfo.CompanyInfo.store_id
        Select Case companyID
            Case 1
                comapanyName = "台北"
            Case 2
                comapanyName = "高雄"
            Case 3
                comapanyName = "台南"
        End Select
        Return comapanyName
    End Function

    Private _UseDefaultSetting As Boolean
    ''' <summary>
    ''' 是否採用後台設定(預設轉介金額設定)
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property UseDefaultSetting() As Boolean
        Get
            Return _UseDefaultSetting
        End Get
        Set(ByVal value As Boolean)
            _UseDefaultSetting = value
        End Set
    End Property

    Private _comm_perm As List(Of comm_permission)
    Public Property CommPermissions() As List(Of comm_permission)
        Get
            Return _comm_perm
        End Get
        Set(ByVal value As List(Of comm_permission))
            _comm_perm = value
        End Set
    End Property


    Private _pComm As Commission.Base.PersonalCommission
    Public Property pComm() As Commission.Base.PersonalCommission
        Get
            Return _pComm
        End Get
        Set(ByVal value As Commission.Base.PersonalCommission)
            _pComm = value
        End Set
    End Property

    Public Property GroupDoctorBonusKeeps As New List(Of CompanyGroupDoctorBonusKeeps_ov)
    Public Property GroupKeeps As New List(Of CompanyGroupKeep_ov)

    Public Property KeepDescriptionList As New List(Of CompanyGroupKeepDescription_ov)


    Public Property GroupDoctorBonus As New List(Of CompanyGroupDoctorBonus)

    Public Property GroupSetting As New CompanyGroupSetting_ov

    Public Property GroupEmployees As New List(Of CompanyGroupEmployee_ov)
    Public Property MengXingList As List(Of CompanyGroupAll_ov)
    Public Property YingHuaList As List(Of CompanyGroupAll_ov)
    Public Property YuanTiMeiList As List(Of CompanyGroupAll_ov)
    Public Property EnheryaIntlList As List(Of CompanyGroupAll_ov)
    Public Property AllList As List(Of CompanyGroupAll_ov)

    Public Property GroupAccumulation As New List(Of CompanyGroupAccumulation_ov)

    Private Sub frmCommStat_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        InitValues()
    End Sub

    Dim pb As New frmLoadingData
    Sub InitValues()
        Me.Text = String.Format("獎金總表 - {0} 年 {1} 月最佳版本", ReportYear, ReportMonth)
        lblBestVersion.Text = String.Format("最佳版本 - 建立人員: {0}, 建立日期:  {1}", OptimalVersion.UpdateUser, OptimalVersion.UpdateDate.ToString("yyyy年MM月dd日 HH:mm"))

        ucYM.SetPermissionType(BaseUserControl.enuPermissionType.Full)
        ucYM.Year = ReportYear
        ucYM.Month = ReportMonth
        ucYM.Disabled()

        If Not Emp.Permission("CompanySummaryBonus", Emp.enuPermissionType.enable_print, False) Then
            UltraToolbarsManager1.Tools("列印").SharedProps.Visible = False
        End If

        LoadData()
    End Sub

    Sub LoadData()


        'Dim dic As New Dictionary(Of String, Object)
        'dic.Add("emp_id", emp_id)
        'dic.Add("yr", Yr)
        'dic.Add("mn", Mon)

        pb.ShowLoadingBar("資料載入中 ...")
        If Not bwLoadPComm.IsBusy Then
            bwLoadPComm.RunWorkerAsync()
        End If
    End Sub

    Sub CheckIfEnableUpdateReportData()
        Dim currentUserName = CurrentUser.instance.LoginInfo.emp_name
        Dim lastDay As Integer = 20
        Dim dteCurrentMonth = Factory.ServerDateTime
        Dim dtePrvMonth = dteCurrentMonth.AddMonths(-1)
        Dim mmmmYY As String = ucYM.GetYyyyMm

    End Sub

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuSave"
                Select Case bonusTabs.ActiveTab.Key
                    Case "DoctorBonus"
                        UpdatechangeDataDoctorBonus()
                    Case "MengXing", "YingHua", "YuanTiMei", "EnheryaIntl", "Taipei", "Kaohsiung", "Tainan"
                        UpdatechangeDataAll()
                End Select

            Case "mnuClose"
                Me.Close()
            Case "列印"
                Dim frmPrint As frm獎金總表列印 = Nothing
                Select Case bonusTabs.ActiveTab.Key
                    Case "Performance"
                        If TabPerformance.Controls.Count = 0 Then
                            Exit Sub
                        End If


                        Dim uc As uc獎金總表_業績獎金_ov = TabPerformance.Controls(0)
                        Dim dt獎金總表_業績獎金 As New List(Of CompanyGroupPerformance_ov)
                        dt獎金總表_業績獎金.AddRange(uc.GroupPerformances)
                        ReportFactory.獎金總表.dt業績獎金_ov = dt獎金總表_業績獎金

                        frmPrint = New frm獎金總表列印(frm獎金總表列印.enuReportType.業績獎金)

                    Case "Referral"
                        If tabReferral.Controls.Count = 0 Then
                            Exit Sub
                        End If

                        Dim uc As uc獎金總表_轉介獎金 = tabReferral.Controls(0)
                        Dim dt獎金總表_轉介獎金 As New List(Of CompanyGroupReferral)
                        dt獎金總表_轉介獎金.AddRange(uc.GroupReferrals)
                        ReportFactory.獎金總表.dt轉介獎金 = dt獎金總表_轉介獎金


                        frmPrint = New frm獎金總表列印(frm獎金總表列印.enuReportType.轉介獎金)

                    Case "Operation"
                        If tabOperation.Controls.Count = 0 Then
                            Exit Sub
                        End If

                        Dim uc As uc獎金總表_工獎 = tabOperation.Controls(0)
                        Dim dt獎金總表_工作獎金 As New List(Of CompanyGroupOperation)
                        dt獎金總表_工作獎金.AddRange(uc.GroupOperations)
                        ReportFactory.獎金總表.dt工作獎金 = dt獎金總表_工作獎金
                        frmPrint = New frm獎金總表列印(frm獎金總表列印.enuReportType.工作獎金)
                    Case "DoctorBonus"
                        If tabDoctorBonus.Controls.Count = 0 Then
                            Exit Sub
                        End If

                        Dim uc As uc獎金總表_醫師獎金 = tabDoctorBonus.Controls(0)
                        uc.grdResult.PerformAction(UltraGridAction.ExitEditMode)
                        Dim dt獎金總表_醫師獎金 As New List(Of CompanyGroupOperation)
                        dt獎金總表_醫師獎金.AddRange(uc.GroupOperations.Where(Function(p) p.PositionID = 1).ToList())
                        ReportFactory.獎金總表.dt醫師獎金 = dt獎金總表_醫師獎金
                        frmPrint = New frm獎金總表列印(frm獎金總表列印.enuReportType.醫師獎金)
                    Case "MengXing"
                        '盟鑫

                        If tabMengXing.Controls.Count = 0 Then
                            Exit Sub
                        End If

                        Dim uc As uc獎金總表_All_ov = tabMengXing.Controls(0)
                        uc.grdResult.PerformAction(UltraGridAction.ExitEditMode)
                        ReportFactory.獎金總表.dt盟鑫 = uc.GetPrintData()
                        frmPrint = New frm獎金總表列印(frm獎金總表列印.enuReportType.盟鑫)
                    Case "YingHua"
                        '映華
                        If tabYingHua.Controls.Count = 0 Then
                            Exit Sub
                        End If

                        Dim uc As uc獎金總表_All_ov = tabYingHua.Controls(0)
                        uc.grdResult.PerformAction(UltraGridAction.ExitEditMode)
                        ReportFactory.獎金總表.dt映華 = uc.GetPrintData()
                        frmPrint = New frm獎金總表列印(frm獎金總表列印.enuReportType.映華)
                    Case "YuanTimei"
                        '媛緹美
                        If tabYuanTiMei.Controls.Count = 0 Then
                            Exit Sub
                        End If

                        Dim uc As uc獎金總表_All_ov = tabYuanTiMei.Controls(0)
                        uc.grdResult.PerformAction(UltraGridAction.ExitEditMode)
                        ReportFactory.獎金總表.dt媛緹美 = uc.GetPrintData()
                        frmPrint = New frm獎金總表列印(frm獎金總表列印.enuReportType.媛緹美)
                    Case "EnheryaIntl"
                        '元和雅國際
                        If tabEnheryaIntl.Controls.Count = 0 Then
                            Exit Sub
                        End If

                        Dim uc As uc獎金總表_All_ov = tabEnheryaIntl.Controls(0)
                        uc.grdResult.PerformAction(UltraGridAction.ExitEditMode)
                        ReportFactory.獎金總表.dt元和雅國際 = uc.GetPrintData()
                        frmPrint = New frm獎金總表列印(frm獎金總表列印.enuReportType.元和雅國際)
                    Case "Taipei"
                        If tabTaipei.Controls.Count = 0 Then
                            Exit Sub
                        End If

                        Dim uc As uc獎金總表_All_ov = tabTaipei.Controls(0)
                        uc.grdResult.PerformAction(UltraGridAction.ExitEditMode)
                        ReportFactory.獎金總表.dt台北 = uc.GetPrintData()
                        frmPrint = New frm獎金總表列印(frm獎金總表列印.enuReportType.台北)
                    Case "Kaohsiung"
                        If tabKaohsiung.Controls.Count = 0 Then
                            Exit Sub
                        End If

                        Dim uc As uc獎金總表_All_ov = tabKaohsiung.Controls(0)
                        uc.grdResult.PerformAction(UltraGridAction.ExitEditMode)
                        ReportFactory.獎金總表.dt高雄 = uc.GetPrintData()
                        frmPrint = New frm獎金總表列印(frm獎金總表列印.enuReportType.高雄)
                    Case "Tainan"
                        If tabTainan.Controls.Count = 0 Then
                            Exit Sub
                        End If

                        Dim uc As uc獎金總表_All_ov = tabTainan.Controls(0)
                        uc.grdResult.PerformAction(UltraGridAction.ExitEditMode)
                        ReportFactory.獎金總表.dt台南 = uc.GetPrintData()
                        frmPrint = New frm獎金總表列印(frm獎金總表列印.enuReportType.台南)
                End Select
                If frmPrint IsNot Nothing Then
                    frmPrint.comm_year = ReportYear
                    frmPrint.comm_month = ReportMonth

                    frmPrint.ShowDialog(Me)
                End If
        End Select
    End Sub

    Sub UpdatechangeDataDoctorBonus()
        If tabDoctorBonus.Controls.Count > 0 Then
            Dim ucDoctorBonus As uc獎金總表_醫師獎金 = tabDoctorBonus.Controls(0)
            ucDoctorBonus.UpdateData()
        End If
    End Sub
    Sub UpdatechangeDataAll()
        If bonusTabs.ActiveTab.TabPage.Controls.Count > 0 Then
            Dim uc As uc獎金總表_All = bonusTabs.ActiveTab.TabPage.Controls(0)
            uc.UpdateData()
        End If

    End Sub

    Private Sub cboEmp_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Public Property ReportYear() As Integer

    Public Property ReportMonth() As Integer

    Sub LoadCommission()
        Dim emp_id As String = "" 'cboEmp.Value
        Dim selValue As String = ucYM.GetYyyyMm
        ReportYear = selValue.Substring(0, 4)
        ReportMonth = selValue.Substring(4, 2)

        Dim dic As New Dictionary(Of String, Object)
        dic.Add("emp_id", emp_id)
        dic.Add("yr", ReportYear)
        dic.Add("mn", ReportMonth)
        'dic.Add("byPass", chkByPass.Checked)

        pBar.ShowProgressBar()
        pb.ShowLoadingBar("資料載入中 ...")
        If Not bwLoadPComm.IsBusy Then
            bwLoadPComm.RunWorkerAsync(dic)
        End If

    End Sub

    Dim GroupPerformances As New List(Of CompanyGroupPerformance_ov)
    Dim GroupReferrals As New List(Of CompanyGroupReferral_ov)
    Dim GroupOperations As New List(Of CompanyGroupOperation_ov)
    Dim GroupOperationDoctors As New List(Of CompanyGroupOperationDoctor_ov)
    Dim IncomeTaxTable As New List(Of Ent_IncomeTaxTable_ov)
    Private Sub bwLoadPComm_DoWork(ByVal sender As Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadPComm.DoWork
        Dim yr = ReportYear
        Dim mon = ReportMonth
        Dim vKey As Guid = OptimalVersion.Vkey

        'CompanyGroupPerformance
        GroupPerformances = CompGroupFactory.Instance.GetGroupPerformances_ov(vKey)
        'CompanyGroupReferral
        GroupReferrals = CompGroupFactory.Instance.GetGroupReferrals_ov(vKey)

        'CompanyGroupOperation
        GroupOperations = CompGroupFactory.Instance.GetGroupOperations_ov(vKey)
        'CompanyGroupOperationDoctor
        GroupOperationDoctors = CompGroupFactory.Instance.GetGroupOperationDoctors_ov(vKey)
        'CompanyGroupDoctorBonusKeep
        GroupDoctorBonusKeeps = CompGroupFactory.Instance.GetGroupDoctorBonusKeeps_ov(vKey)
        'CompanyGroupKeep
        GroupKeeps = CompGroupFactory.Instance.GetGroupKeeps_ov(vKey)
        'CompanyGroupKeepDescription
        KeepDescriptionList = CompGroupFactory.Instance.GetGroupKeepDescriptions_ov(vKey)
        'CompanyGroupSetting
        GroupSetting = CompGroupFactory.Instance.GetGroupSetting_ov(vKey)
        'CompanyGroupEmployee
        GroupEmployees = CompGroupFactory.Instance.GetGroupEmployees_ov(vKey)
        If GroupSetting IsNot Nothing Then
            Dim healthcareAmendmentRatio = GroupSetting.HealthcareAmendmentRatio
            For Each item In GroupEmployees
                item.HealthInsuranceWithheldRatio = healthcareAmendmentRatio
            Next
        End If

        'stored procedure:sp_GetCompanyGroupAll
        AllList = CompGroupFactory.Instance.GetCompanyGroupAll_ov(vKey)

        Dim nonEmployee = GroupReferrals.Where(Function(f) String.IsNullOrEmpty(f.ReferralID)).ToList()

        Dim nonEmps = nonEmployee.Select(Function(p) p.ReferralName).Distinct().ToList()
        For Each item In nonEmps
            Dim referralName = item
            Dim empInst = nonEmployee.FirstOrDefault(Function(p) p.ReferralName = referralName)

            If Not AllList.Where(Function(p) p.EmpID = referralName).Any Then
                Dim inst As New CompanyGroupAll_ov
                Dim referralBonus = nonEmployee.Where(Function(f) f.ReferralName = referralName).Sum(Function(p) p.TotalAmount)
                With inst
                    .CompanyID = empInst.CompanyID
                    Select Case empInst.CompanyID
                        Case 1
                            .CompanyName = "元和雅整形外科診所"
                            .ClinicLocation = "台北"
                        Case 2
                            .CompanyName = "高雄元和雅診所"
                            .ClinicLocation = "高雄"
                        Case 3
                            .CompanyName = "元和雅醫美診所"
                            .ClinicLocation = "台南"
                    End Select

                    .EmpID = referralName
                    .EmpName = referralName & "**"
                    .ReferralBonus = referralBonus

                    .IncomeTaxType = "Type4"
                    .IncomeTaxType1 = "類型4"
                    .IncomeTaxWithheldRatio = "0.1"
                    .PremiumType = "Type3"
                    .PremiumType1 = "類型3"
                    .HealthcareAmendmentRatio = 0.0211
                End With

                AllList.Add(inst)
            End If
            If Not GroupEmployees.Where(Function(p) p.EmpID = referralName).Any Then
                Dim inst As New CompanyGroupEmployee_ov
                With inst
                    .Pkey = Guid.NewGuid
                    .ReportYear = yr
                    .ReportMonth = mn
                    .EmpID = referralName
                    .EmpName = referralName & "**"
                    .Position = "員工"
                    .CompanyID = empInst.CompanyID
                    Select Case empInst.CompanyID
                        Case 1
                            .CompanyName = "元和雅整形外科診所"
                        Case 2
                            .CompanyName = "高雄元和雅診所"
                        Case 3
                            .CompanyName = "元和雅醫美診所"
                    End Select
                    .IncomeTaxType = "Type4"
                    .PremiumType = "Type3"
                End With

                GroupEmployees.Add(inst)
            End If

        Next


        'CompanyGroupAccumulation
        GroupAccumulation = CompGroupFactory.Instance.GetGroupAccumulation_ov(vKey)
        'Ent_IncomeTaxTable
        IncomeTaxTable = CompGroupFactory.Instance.GetIncomeTaxTable_ov(vKey)
    End Sub


    Private Sub bwLoadPComm_RunWorkerCompleted(ByVal sender As Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadPComm.RunWorkerCompleted
        BeginInvoke(Sub()
                        LoadBonus()
                        UpdateOptimalVersionButtons()
                        pBar.HideProgressBar()
                        pb.Hide()
                        UltraToolbarsManager1.Tools("列印").SharedProps.Enabled = True
                    End Sub)
    End Sub

    Sub LoadOperateBonus(ByVal bonus As Integer)
        'txtOperateTotal.Text = bonus
    End Sub

    Sub LoadBonus()

        TabPerformance.Controls.Clear()
        tabReferral.Controls.Clear()
        tabOperation.Controls.Clear()
        tabDoctorBonus.Controls.Clear()
        tabMengXing.Controls.Clear()
        tabYingHua.Controls.Clear()
        tabYuanTiMei.Controls.Clear()
        tabEnheryaIntl.Controls.Clear()

        tabTaipei.Controls.Clear()
        tabKaohsiung.Controls.Clear()
        tabTainan.Controls.Clear()

        tabZhiZhen.Controls.Clear()
        tabJueBao.Controls.Clear()

        '業績獎金
        Dim ucPerformance As New uc獎金總表_業績獎金_ov() With {.Dock = DockStyle.Fill}
        Dim ucReferral As New uc獎金總表_轉介獎金_ov() With {.Dock = DockStyle.Fill}
        Dim ucOperation As New uc獎金總表_工獎_ov() With {.Dock = DockStyle.Fill}


        ucPerformance.Dock = DockStyle.Fill
        ucPerformance.GroupPerformances = GroupPerformances
        TabPerformance.Controls.Add(ucPerformance)
        ucPerformance.LoadData()

        ucReferral.Dock = DockStyle.Fill
        ucReferral.GroupReferrals = GroupReferrals
        tabReferral.Controls.Add(ucReferral)
        ucReferral.LoadData()

        '工獎
        ucOperation.Dock = DockStyle.Fill
        ucOperation.GroupOperations = GroupOperations
        tabOperation.Controls.Add(ucOperation)
        ucOperation.LoadData()

        Dim ucDoctorBonus As New uc獎金總表_醫師獎金_ov() With {.Dock = DockStyle.Fill}
        'AddHandler ucDoctorBonus.OnUpdateDataSuccess, Sub(msg As String)
        '                                                  'If ucMengXing.IsLocalDirty Then
        '                                                  '    ucMengXing.UpdateData()
        '                                                  'Else
        '                                                  '    Factory.ShowBalloonTip(msg)
        '                                                  '    IsDirty = False
        '                                                  'End If

        '                                              End Sub
        '醫師獎金
        ucDoctorBonus.Dock = DockStyle.Fill
        ucDoctorBonus.GroupOperations = GroupOperations
        ucDoctorBonus.GroupOperationDoctors = GroupOperationDoctors
        ucDoctorBonus.GroupDoctorBonusKeeps = GroupDoctorBonusKeeps
        ucDoctorBonus.KeepDescriptionList = KeepDescriptionList
        ucDoctorBonus.GroupReferrals = GroupReferrals
        ucDoctorBonus.GroupEmployees = GroupEmployees.Where(Function(p) p.Position = "醫師").ToList()
        ucDoctorBonus.GroupSetting = GroupSetting
        'ucDoctorBonus.ParentForm = Me
        ucDoctorBonus.ReportYear = ReportYear
        ucDoctorBonus.ReportMonth = ReportMonth
        AddHandler ucDoctorBonus.OnUpdateSaveButtonStatus, Sub(value As Boolean)
                                                               UltraToolbarsManager1.Tools("mnuSave").SharedProps.Enabled = value
                                                           End Sub

        tabDoctorBonus.Controls.Add(ucDoctorBonus)
        ucDoctorBonus.LoadData()

        '盟鑫國際(股)公司
        Dim ucMengXing As New uc獎金總表_All_ov() With {.Dock = DockStyle.Fill}
        Dim compName As String = "盟鑫"
        Dim formTitle As String = "員工獎金(盟鑫)"
        MengXingList = AllList.Where(Function(p) p.CompanyName.Contains(compName)).ToList()
        ucMengXing.CompName = compName
        ucMengXing.FormTitle = formTitle
        ucMengXing.AllList = MengXingList
        ucMengXing.GroupKeeps = GroupKeeps
        ucMengXing.KeepDescriptionList = KeepDescriptionList
        ucMengXing.ParentForm = Me
        ucMengXing.ReportMonth = ReportMonth
        ucMengXing.ReportYear = ReportYear
        ucMengXing.GroupEmployees = GroupEmployees
        ucMengXing.GroupAccumulation = GroupAccumulation
        ucMengXing.GroupSetting = GroupSetting
        ucMengXing.IncomeTaxTable = IncomeTaxTable
        ucMengXing.GroupReferrals = GroupReferrals
        tabMengXing.Controls.Add(ucMengXing)
        ucMengXing.LoadData()

        '映華國際(股)公司
        compName = "映華"
        formTitle = "員工獎金(映華)"
        Dim ucYingHua As New uc獎金總表_All_ov() With {.Dock = DockStyle.Fill}
        tabYingHua.Controls.Add(ucYingHua)
        With ucYingHua
            .CompName = compName
            .FormTitle = formTitle
            .AllList = AllList.Where(Function(p) p.CompanyName.Contains(compName)).ToList()
            .GroupKeeps = GroupKeeps
            .KeepDescriptionList = KeepDescriptionList
            .ParentForm = Me
            .ReportMonth = ReportMonth
            .ReportYear = ReportYear
            .GroupEmployees = GroupEmployees
            .GroupAccumulation = GroupAccumulation
            .GroupSetting = GroupSetting
            .IncomeTaxTable = IncomeTaxTable
            .GroupReferrals = GroupReferrals
            .LoadData()
        End With


        '媛緹美國際(股)公司
        compName = "媛緹美"
        formTitle = String.Format("員工獎金({0})", compName)
        Dim ucYuanTiMei As New uc獎金總表_All_ov() With {.Dock = DockStyle.Fill}
        tabYuanTiMei.Controls.Add(ucYuanTiMei)
        With ucYuanTiMei
            .AllList = AllList.Where(Function(p) p.CompanyName.Contains(compName)).ToList()
            .CompName = compName
            .FormTitle = formTitle
            .GroupKeeps = GroupKeeps
            .KeepDescriptionList = KeepDescriptionList
            .ParentForm = Me
            .ReportMonth = ReportMonth
            .ReportYear = ReportYear
            .GroupEmployees = GroupEmployees
            .GroupAccumulation = GroupAccumulation
            .GroupSetting = GroupSetting
            .IncomeTaxTable = IncomeTaxTable
            .GroupReferrals = GroupReferrals
            .LoadData()
        End With


        '元和雅國際(股)公司
        compName = "元和雅國際"
        formTitle = String.Format("員工獎金({0})", compName)
        Dim ucEnheryaIntl As New uc獎金總表_All_ov() With {.Dock = DockStyle.Fill}
        tabEnheryaIntl.Controls.Add(ucEnheryaIntl)
        With ucEnheryaIntl
            .AllList = AllList.Where(Function(p) p.CompanyName.Contains(compName)).ToList()
            .CompName = compName
            .FormTitle = formTitle
            .GroupKeeps = GroupKeeps
            .KeepDescriptionList = KeepDescriptionList
            .ParentForm = Me
            .ReportMonth = ReportMonth
            .ReportYear = ReportYear
            .GroupEmployees = GroupEmployees
            .GroupAccumulation = GroupAccumulation
            .GroupSetting = GroupSetting
            .IncomeTaxTable = IncomeTaxTable
            .GroupReferrals = GroupReferrals
            .LoadData()
        End With

        '至真
        compName = "至真"
        formTitle = String.Format("員工獎金({0})", compName)
        Dim ucZhiZhen As New uc獎金總表_All_ov() With {.Dock = DockStyle.Fill}
        tabZhiZhen.Controls.Add(ucZhiZhen)
        With ucZhiZhen
            .AllList = AllList.Where(Function(p) p.CompanyName.Contains(compName)).ToList()
            .CompName = compName
            .FormTitle = formTitle
            .GroupKeeps = GroupKeeps
            .KeepDescriptionList = KeepDescriptionList
            .ParentForm = Me
            .ReportMonth = ReportMonth
            .ReportYear = ReportYear
            .GroupEmployees = GroupEmployees
            .GroupAccumulation = GroupAccumulation
            .GroupSetting = GroupSetting
            .IncomeTaxTable = IncomeTaxTable
            .GroupReferrals = GroupReferrals
            .LoadData()
        End With

        '爵寶
        compName = "爵寶"
        formTitle = String.Format("員工獎金({0})", compName)
        Dim ucJueBao As New uc獎金總表_All_ov() With {.Dock = DockStyle.Fill}
        tabJueBao.Controls.Add(ucJueBao)
        With ucJueBao
            .AllList = AllList.Where(Function(p) p.CompanyName.Contains(compName)).ToList()
            .CompName = compName
            .FormTitle = formTitle
            .GroupKeeps = GroupKeeps
            .KeepDescriptionList = KeepDescriptionList
            .ParentForm = Me
            .ReportMonth = ReportMonth
            .ReportYear = ReportYear
            .GroupEmployees = GroupEmployees
            .GroupAccumulation = GroupAccumulation
            .GroupSetting = GroupSetting
            .IncomeTaxTable = IncomeTaxTable
            .GroupReferrals = GroupReferrals
            .LoadData()
        End With

        '元和雅整形外科診所(台北)
        compName = "元和雅整形"
        formTitle = String.Format("員工獎金({0})", compName)
        Dim ucTaipei As New uc獎金總表_All_ov() With {.Dock = DockStyle.Fill}
        tabTaipei.Controls.Add(ucTaipei)
        With ucTaipei
            .AllList = AllList.Where(Function(p) p.CompanyName.Contains(compName)).ToList()
            .CompName = compName
            .FormTitle = formTitle
            .GroupKeeps = GroupKeeps
            .KeepDescriptionList = KeepDescriptionList
            .ParentForm = Me
            .ReportMonth = ReportMonth
            .ReportYear = ReportYear
            .GroupEmployees = GroupEmployees
            .GroupAccumulation = GroupAccumulation
            .GroupSetting = GroupSetting
            .IncomeTaxTable = IncomeTaxTable
            .GroupReferrals = GroupReferrals
            .LoadData()
        End With

        '高雄元和雅診所
        compName = "高雄元和雅"
        formTitle = String.Format("員工獎金({0})", compName)
        Dim ucKaohsiung As New uc獎金總表_All_ov() With {.Dock = DockStyle.Fill}
        tabKaohsiung.Controls.Add(ucKaohsiung)
        With ucKaohsiung
            .AllList = AllList.Where(Function(p) p.CompanyName.Contains(compName)).ToList()
            .CompName = compName
            .FormTitle = formTitle
            .GroupKeeps = GroupKeeps
            .KeepDescriptionList = KeepDescriptionList
            .ParentForm = Me
            .ReportMonth = ReportMonth
            .ReportYear = ReportYear
            .GroupEmployees = GroupEmployees
            .GroupAccumulation = GroupAccumulation
            .GroupSetting = GroupSetting
            .IncomeTaxTable = IncomeTaxTable
            .GroupReferrals = GroupReferrals
            .LoadData()
        End With

        '元和雅醫美診所
        compName = "元和雅醫美"
        formTitle = String.Format("員工獎金({0})", compName)
        Dim ucTainan As New uc獎金總表_All_ov() With {.Dock = DockStyle.Fill}
        tabTainan.Controls.Add(ucTainan)
        With ucTainan
            .AllList = AllList.Where(Function(p) p.CompanyName.Contains(compName)).ToList()
            .CompName = compName
            .FormTitle = formTitle
            .GroupKeeps = GroupKeeps
            .KeepDescriptionList = KeepDescriptionList
            .ParentForm = Me
            .ReportMonth = ReportMonth
            .ReportYear = ReportYear
            .GroupEmployees = GroupEmployees
            .GroupAccumulation = GroupAccumulation
            .GroupSetting = GroupSetting
            .IncomeTaxTable = IncomeTaxTable
            .GroupReferrals = GroupReferrals
            .LoadData()
        End With
    End Sub

    Public Function GetTotalReferralAmount() As Integer
        Dim retVal As Integer = 0
        'If TabReferralSettings.Controls.Count > 0 Then
        '    Dim uc As uc轉介電腦修正 = TabReferralSettings.Controls(0)
        '    retVal = uc.GetTotalReferralAmount
        'End If
        Return retVal
    End Function


    Sub GetSaleBonusOnLoaded(ByVal bonus As Integer)
        'txtSaleTotal.Text = bonus
    End Sub

    Public ReadOnly Property LocalLockDataInfo As CompanySummaryReportLock
        Get
            If LocalLockDataInfos Is Nothing Then
                LocalLockDataInfos = New List(Of CompanySummaryReportLock)
            End If

            Dim info = LocalLockDataInfos.FirstOrDefault(Function(p) p.CompanyID = CompanyID)
            If info Is Nothing Then
                info = New CompanySummaryReportLock
                info.pkey = Guid.NewGuid
                info.CompanyID = CompanyID
                info.IsLocked = False
                info.ReportYear = ReportYear
                info.ReportMonth = ReportMonth
                info.CreateTime = DateTime.Now
                info.CerateUser = CurrentUser.instance.LoginInfo.emp_name
                LocalLockDataInfos.Add(info)
            End If
            Return info
        End Get
    End Property

    Public ReadOnly Property IsDataLocked As Boolean
        Get
            If LocalLockDataInfos IsNot Nothing Then
                Dim info = LocalLockDataInfos.FirstOrDefault(Function(p) p.CompanyID = CompanyID)
                If info IsNot Nothing Then
                    Return info.IsLocked
                Else
                    Return False
                End If
            Else
                Return False
            End If
        End Get
    End Property


    Public Property LocalLockDataInfos As List(Of CompanySummaryReportLock)
    'Public Property GroupLockDataInfo As List(Of CompanyGroupReportLock)
    Sub LoadLockDataInfo()
        LocalLockDataInfos = CompGroupFactory.Instance.GetClinicReportLocks(LockReportType, ReportYear, ReportMonth)
    End Sub

    Dim LockDataPermission As Boolean = False
    Public Property MonthList As New List(Of LookupString)
    Private Sub bwInitLoad_DoWork(ByVal sender As Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles bwInitLoad.DoWork
        LockDataPermission = Emp.Permission("LockClinicUpdate", Emp.enuPermissionType.enable_access, False, Nothing, True)
        e.Result = Emp.GetAllEmployees()
        Dim emp_id As String = CurrentUser.instance.LoginInfo.emp_id
        CommPermissions = CommFactory.Get獎金檢視權限(emp_id)

        Dim svrDate = Factory.ServerDateTime
        ReportYear = svrDate.Year
        ReportMonth = svrDate.Month

        MonthList.Clear()
        MonthList.Add(New LookupString With {.code = svrDate.ToString("yyyyMM"), .descr = svrDate.ToString("yyyy年MM月")})
        Dim valueMonth As Date
        For i As Integer = 1 To 2
            valueMonth = svrDate.AddMonths(-i)
            MonthList.Add(New LookupString With {.code = valueMonth.ToString("yyyyMM"), .descr = valueMonth.ToString("yyyy年MM月")})
        Next
        Dim allowFullYear = Emp.GetPermissionAllowFullYear()
        If allowFullYear.Contains((CurrentUser.instance.LoginInfo.emp_id & "").ToLower()) Then
            Dim totalMonths = svrDate.Month + 23
            For i As Integer = 3 To totalMonths
                valueMonth = svrDate.AddMonths(-i)
                MonthList.Add(New LookupString With {.code = valueMonth.ToString("yyyyMM"), .descr = valueMonth.ToString("yyyy年MM月")})
            Next
        End If

        'LoadLockDataInfo()
        LoadOptimalVersions()
    End Sub
    Public Property OptimalVersions As List(Of CompanyGroupOptimalVersion)
    Sub LoadOptimalVersions()
        OptimalVersions = CompGroupFactory.Instance.LoadOptimalVersions

    End Sub

    Private Sub bwInitLoad_RunWorkerCompleted(ByVal sender As Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwInitLoad.RunWorkerCompleted
        Dim empList = e.Result
        BeginInvoke(Sub()
                        BackToMain_InitLoad(empList)
                    End Sub)
    End Sub


    Delegate Sub deleInitLoadAsync(ByVal empList As List(Of BeautyDAL.empp010))


    Sub BackToMain_InitLoad(ByVal empList As List(Of BeautyDAL.empp010))
        Dim filterList As List(Of BeautyDAL.empp010)
        Dim posList() As String = {"經理", "系統管理員"}
        Dim emp_id As String = CurrentUser.instance.LoginInfo.emp_id
        filterList = empList.Where(Function(p) CommPermissions.Where(Function(pp) pp.audit_emp_id = p.emp_id).Any OrElse p.emp_id = emp_id).ToList

        pb.Hide()

        CheckIfEnableUpdateReportData()

        LoadGroupLockStatus()
        UpdateLockDataButton()




    End Sub

    Sub UpdateOptimalVersionButtons()
        Dim reportYear As Integer = ucYM.Year
        Dim reportMonth As Integer = ucYM.Month

        If OptimalVersions Is Nothing Then
            OptimalVersions = New List(Of CompanyGroupOptimalVersion)
        End If

        Dim optVer = OptimalVersions.FirstOrDefault(Function(f) f.ReportYear = reportYear AndAlso f.ReportMonth = reportMonth)


    End Sub

    Sub LoadGroupLockStatus()
        pbxTaipeiLock.Image = ImageList1.Images("Accept")
        pbxKaohsiungLock.Image = ImageList1.Images("Accept")
        pbxTainanLock.Image = ImageList1.Images("Accept")
        If LocalLockDataInfos IsNot Nothing Then
            For Each item In LocalLockDataInfos
                Select Case item.CompanyID
                    Case 1
                        If item.IsLocked Then
                            pbxTaipeiLock.Image = ImageList1.Images("Lock")
                            If item.ReportLockedTime.HasValue Then
                                Dim ttip As New UltraToolTipInfo
                                ttip.ToolTipTitle = "資料凍結:"
                                ttip.ToolTipText = String.Format("執行人員:{0}" & vbCrLf & "執行時間:{1}",
                                                                 item.ReportLockedUser,
                                                                 item.ReportLockedTime)
                                UltraToolTipManager1.SetUltraToolTip(pbxTaipeiLock, ttip)
                            End If
                        Else
                            pbxTaipeiLock.Image = ImageList1.Images("Accept")
                            If item.ReportUnlockedTime.HasValue Then
                                Dim ttip As New UltraToolTipInfo
                                ttip.ToolTipTitle = "資料解凍:"
                                ttip.ToolTipText = String.Format("執行人員:{0}" & vbCrLf & "執行時間:{1}",
                                                                 item.ReportUnlockedUser,
                                                                 item.ReportUnlockedTime)
                                UltraToolTipManager1.SetUltraToolTip(pbxTaipeiLock, ttip)
                            End If
                        End If
                    Case 2
                        If item.IsLocked Then
                            pbxKaohsiungLock.Image = ImageList1.Images("Lock")
                            If item.ReportLockedTime.HasValue Then
                                Dim ttip As New UltraToolTipInfo
                                ttip.ToolTipTitle = "資料凍結:"
                                ttip.ToolTipText = String.Format("執行人員:{0}" & vbCrLf & "執行時間:{1}",
                                                                 item.ReportLockedUser,
                                                                 item.ReportLockedTime)
                                UltraToolTipManager1.SetUltraToolTip(pbxKaohsiungLock, ttip)
                            End If
                        Else
                            pbxKaohsiungLock.Image = ImageList1.Images("Accept")
                            If item.ReportUnlockedTime.HasValue Then
                                Dim ttip As New UltraToolTipInfo
                                ttip.ToolTipTitle = "資料解凍:"
                                ttip.ToolTipText = String.Format("執行人員:{0}" & vbCrLf & "執行時間:{1}",
                                                                 item.ReportUnlockedUser,
                                                                 item.ReportUnlockedTime)
                                UltraToolTipManager1.SetUltraToolTip(pbxKaohsiungLock, ttip)
                            End If
                        End If
                    Case 3
                        If item.IsLocked Then
                            pbxTainanLock.Image = ImageList1.Images("Lock")
                            If item.ReportLockedTime.HasValue Then
                                Dim ttip As New UltraToolTipInfo
                                ttip.ToolTipTitle = "資料凍結:"
                                ttip.ToolTipText = String.Format("執行人員:{0}" & vbCrLf & "執行時間:{1}",
                                                                 item.ReportLockedUser,
                                                                 item.ReportLockedTime)
                                UltraToolTipManager1.SetUltraToolTip(pbxTainanLock, ttip)
                            End If
                        Else
                            pbxTainanLock.Image = ImageList1.Images("Accept")
                            If item.ReportUnlockedTime.HasValue Then
                                Dim ttip As New UltraToolTipInfo
                                ttip.ToolTipTitle = "資料解凍:"
                                ttip.ToolTipText = String.Format("執行人員:{0}" & vbCrLf & "執行時間:{1}",
                                                                 item.ReportUnlockedUser,
                                                                 item.ReportUnlockedTime)
                                UltraToolTipManager1.SetUltraToolTip(pbxTainanLock, ttip)
                            End If
                        End If
                End Select
            Next
        End If

    End Sub

    Sub UpdateLockDataButton()
        Dim companyName As String = GetLocalCompanyShortName()

    End Sub

    Private Sub cboMonth_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'LoadCommission()
        LoadLockInfo()
        CheckIfEnableUpdateReportData()
    End Sub

    Sub LoadLockInfo()
        If Not bwLoadLockInfo.IsBusy Then
            Dim selValue As String = ucYM.GetYyyyMm
            ReportYear = selValue.Substring(0, 4)
            ReportMonth = selValue.Substring(4, 2)

            pb.ShowLoadingBar("載入資料 ...")
            bwLoadLockInfo.RunWorkerAsync()

        End If
    End Sub

    Private Sub UltraTabSharedControlsPage1_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles UltraTabSharedControlsPage1.Paint

    End Sub

    Private Sub UltraTabControl1_SelectedTabChanged(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinTabControl.SelectedTabChangedEventArgs) Handles bonusTabs.SelectedTabChanged

        Select Case e.Tab.TabPage.Name
            Case "tabDoctorBonus", "tabMengXing", "tabYingHua", "tabYuanTiMei", "tabEnheryaIntl", "tabTaipei", "tabKaohsiung", "tabTainan"
                UltraToolbarsManager1.Tools("mnuSave").SharedProps.Visible = True
                IsDirty = False
            Case Else
                UltraToolbarsManager1.Tools("mnuSave").SharedProps.Visible = False
        End Select
    End Sub

    Private Sub btnFind_Click(sender As Object, e As EventArgs)
        Dim strEmpName As String = "", strPos As String = ""

        LoadCommission()
    End Sub

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub

    Private Sub frm總表業績檢視_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing
        bwInitLoad = Nothing
        bwLoadPComm = Nothing
        If pb IsNot Nothing Then
            pb.Dispose()
            pb = Nothing
        End If
    End Sub

    Private Sub bwReferralUpdate_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwReferralUpdate.DoWork
        Dim arr As Object() = e.Argument
        Dim enableSummReferral As Boolean = arr(0)
        Dim SummTranserUpdate As List(Of sp_getComm_SummSaleResult) = arr(1)

        Dim SaleList As New List(Of comm_transfer_order)
        Dim orders = SummTranserUpdate.Select(Function(p) New With {p.payment_date, p.order_num, p.emp_id}).Distinct()

        For Each item In orders
            Dim payment_date = item.payment_date
            Dim order_num = item.order_num
            Dim emp_id = item.emp_id
            Dim ord = SummTranserUpdate.Where(Function(p) p.payment_date = payment_date _
                                                              AndAlso p.order_num = order_num _
                                                              AndAlso p.emp_id = emp_id).FirstOrDefault

            Dim payment = SummTranserUpdate.Where(Function(p) p.payment_date = payment_date _
                                                              AndAlso p.order_num = order_num _
                                                              AndAlso p.emp_id = emp_id).ToList().Sum(Function(p) p.payment)

            Dim referral_amount = SummTranserUpdate.Where(Function(p) p.payment_date = payment_date _
                                                              AndAlso p.order_num = order_num _
                                                              AndAlso p.emp_id = emp_id).ToList().Sum(Function(p) p.referral_amount_update)

            Dim paidOff = Not SummTranserUpdate.Where(Function(p) p.payment_date = payment_date _
                                                                      AndAlso p.order_num = order_num _
                                                                      AndAlso p.emp_id = emp_id _
                                                                      AndAlso p.paidoff = False).Any


            Dim emp_name = ord.emp_name
            Dim inst As New comm_transfer_order
            inst.yr = pComm.comm_year
            inst.mon = pComm.comm_month
            inst.order_num = order_num
            inst.emp_id = emp_id
            inst.emp_name = emp_name
            inst.payment_date = payment_date
            inst.payment = payment
            inst.amount = referral_amount
            inst.create_date = DateTime.Now
            inst.create_user = CurrentUser.instance.LoginInfo.emp_name
            inst.paidoff = paidOff
            SaleList.Add(inst)
        Next

        Dim rs = BeautyBase.OrderFactory.UpdateCommTransferOrders(ReportYear, ReportMonth, SaleList)
        rs.Tag = SaleList
        e.Result = rs
    End Sub

    Private Sub bwReferralUpdate_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwReferralUpdate.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result

                        If rs.IsSuccess Then
                            Factory.ShowBalloonTip(LangTo("儲存轉介修正成功"))
                        Else
                            MessageBox.Show(LangTo(rs.message), LangTo("系統錯誤"), MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub

    Private Sub Frm總表業績檢視_KeyPress(sender As Object, e As KeyPressEventArgs) Handles MyBase.KeyPress
        'Select Case e.KeyChar
        '    Case ChrW(20) ' Ctrl + T
        '        UltraToolbarsManager1.Tools("原是舊客的新客清單").SharedProps.Visible = Not UltraToolbarsManager1.Tools("原是舊客的新客清單").SharedProps.Visible
        '        If bonusTabs.SelectedTab.Key = "SummReport" Then
        '            UltraToolbarsManager1.Tools("原是舊客的新客清單").SharedProps.Enabled = True
        '        Else
        '            UltraToolbarsManager1.Tools("原是舊客的新客清單").SharedProps.Enabled = False
        '        End If
        'End Select

    End Sub

    Private Sub bonusTabs_ActiveTabChanged(sender As Object, e As ActiveTabChangedEventArgs) Handles bonusTabs.ActiveTabChanged



    End Sub

    Private Sub btnUpdateReport_Click(sender As Object, e As EventArgs)
        If Not bwUpdateReports.IsBusy Then
            Dim selValue As String = ucYM.GetYyyyMm
            ReportYear = selValue.Substring(0, 4)
            ReportMonth = selValue.Substring(4, 2)
            Dim msg As String = String.Format("後續動將會更新 {0} 年 {1} 月 的統計資料", ReportYear, ReportMonth) & vbCrLf & vbCrLf & "繼續執行?"
            If MessageBox.Show(msg, "系統警告", MessageBoxButtons.YesNo) = DialogResult.Yes Then
                pb.ShowLoadingBar(String.Format("更新各家診所 {0}年 {1}月匯整報表 ...", ReportYear, ReportMonth))
                bwUpdateReports.RunWorkerAsync()
            End If
        End If
    End Sub

    Private Sub bwUpdateReports_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdateReports.DoWork
        Dim rs1 = CompGroupFactory.Instance.UpdateGroupReports(ReportYear, ReportMonth, 1, LockReportType)
        Dim rs2 = CompGroupFactory.Instance.UpdateGroupReports(ReportYear, ReportMonth, 2, LockReportType)
        Dim rs3 = CompGroupFactory.Instance.UpdateGroupReports(ReportYear, ReportMonth, 3, LockReportType)
        e.Result = {rs1, rs2, rs3}
    End Sub

    Private Sub bwUpdateReports_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUpdateReports.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim arr As ReturnStatus() = e.Result
                        Dim rs1 = arr(0)
                        Dim rs2 = arr(1)
                        Dim rs3 = arr(2)
                        Dim sb As New List(Of String)
                        If rs1.IsSuccess Then
                            sb.Add("台北診所 更新成功")
                        Else
                            sb.Add("台北診所 更新失敗。原因:" & rs1.message)
                        End If

                        If rs2.IsSuccess Then
                            sb.Add("高雄診所 更新成功")
                        Else
                            sb.Add("高雄診所 更新失敗。原因:" & rs2.message)
                        End If

                        If rs3.IsSuccess Then
                            sb.Add("台南診所 更新成功")
                        Else
                            sb.Add("台南診所 更新失敗。原因:" & rs3.message)
                        End If

                        MessageBox.Show(String.Join(vbCrLf, sb), "系統提示", MessageBoxButtons.OK)
                    End Sub)
    End Sub

    Private Sub frm獎金總表_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.Modifiers = (Keys.Control Or Keys.Shift) Then
            If e.KeyCode = Keys.P Then
                IsPowerUp = Not IsPowerUp

                UpdateFormTitle()
            End If
        End If

        If e.Control Then
            Select Case e.KeyCode
                Case Keys.T
                    Factory.SetUcYearMonthPermission(ucYM)
            End Select
        End If

        Select Case e.KeyCode
            Case Keys.Escape
                Me.Close()
        End Select
    End Sub

    Sub UpdateFormTitle()
        If IsPowerUp Then
            Me.Text = "獎金總表(Power Up)"
        Else
            Me.Text = "獎金總表"
        End If

        CheckIfEnableUpdateReportData()
    End Sub

    Private Sub frm獎金總表_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        IsPowerUp = False
    End Sub

    Private Sub btnLockData_Click(sender As Object, e As EventArgs)
        Dim selValue As String = ucYM.GetYyyyMm
        ReportYear = selValue.Substring(0, 4)
        ReportMonth = selValue.Substring(4, 2)
        Dim svrDate = Factory.ServerDateTime
        Dim currentUserName As String = CurrentUser.instance.LoginInfo.emp_name
        If LocalLockDataInfo Is Nothing Then
            Dim info = New CompanySummaryReportLock
            info.pkey = Guid.NewGuid
            info.CompanyID = CompanyID
            info.ReportType = LockReportType
            info.ReportYear = ReportYear
            info.ReportMonth = ReportMonth
            info.CreateTime = svrDate
            info.CerateUser = currentUserName
            info.IsLocked = False
            info.RecordState = BaseBeauty.enuRecordState.Inserted
            LocalLockDataInfos.Add(info)
        End If

        Dim periodName As String = String.Format("{0} 年 {1} 月", ReportYear, ReportMonth)
        If IsDataLocked Then
            '解凍資料
            If Not bwUnlockData.IsBusy Then
                If MessageBox.Show(String.Format("確認解凍 {0} 資料?", periodName), "系統警告", MessageBoxButtons.OKCancel) = DialogResult.Cancel Then
                    Exit Sub
                End If

                pb.ShowLoadingBar("解凍資料 (Unlocking)... ")
                bwUnlockData.RunWorkerAsync()

            End If
        Else
            '凍結資料
            If Not bwLockData.IsBusy Then
                If MessageBox.Show("", String.Format("確認凍結 {0} 資料?", periodName), MessageBoxButtons.OKCancel) = DialogResult.Cancel Then
                    Exit Sub
                End If
                pb.ShowLoadingBar("凍結資料 (Locking)... ")
                bwLockData.RunWorkerAsync()

            End If
        End If
    End Sub

    Private Sub bwLockData_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLockData.DoWork
        Dim rs As New ReturnStatus With {.IsSuccess = True}
        Dim svrDate = Factory.ServerDateTime
        Dim prevLockUser = LocalLockDataInfo.ReportLockedUser & ""
        Dim prevLockTime = LocalLockDataInfo.ReportLockedTime
        Dim prevStatus = LocalLockDataInfo.RecordState
        Dim currentUserName As String = CurrentUser.instance.LoginInfo.emp_name
        If String.IsNullOrEmpty(LocalLockDataInfo.CerateUser) Then
            LocalLockDataInfo.CerateUser = currentUserName
            LocalLockDataInfo.CreateTime = DateTime.Now
        End If
        LocalLockDataInfo.IsLocked = True
        LocalLockDataInfo.ReportLockedUser = currentUserName
        LocalLockDataInfo.ReportLockedTime = svrDate
        If LocalLockDataInfo.RecordState <> BaseBeauty.enuRecordState.Inserted Then
            LocalLockDataInfo.RecordState = BaseBeauty.enuRecordState.Modified
        End If
        If String.IsNullOrEmpty(LocalLockDataInfo.CerateUser) Then
            LocalLockDataInfo.CerateUser = currentUserName
            LocalLockDataInfo.CreateTime = DateTime.Now
        End If

        rs = CommFactory.LockSummaryReport(LocalLockDataInfo)
        If Not rs.IsSuccess Then
            LocalLockDataInfo.IsLocked = False
            LocalLockDataInfo.ReportLockedUser = prevLockUser
            LocalLockDataInfo.ReportLockedTime = prevLockTime
            LocalLockDataInfo.ReportType = LockReportType
            LocalLockDataInfo.RecordState = prevStatus
        Else
            LocalLockDataInfo.RecordState = BaseBeauty.enuRecordState.None
        End If
        e.Result = rs
    End Sub

    Private Sub bwUnlockData_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUnlockData.DoWork
        Dim rs As New ReturnStatus With {.IsSuccess = True}
        Dim svrDate = Factory.ServerDateTime
        Dim prevUnlockUser = LocalLockDataInfo.ReportUnlockedUser & ""
        Dim prevUnlockTime = LocalLockDataInfo.ReportUnlockedTime
        Dim prevStatus = LocalLockDataInfo.RecordState

        LocalLockDataInfo.IsLocked = False
        LocalLockDataInfo.ReportUnlockedUser = CurrentUser.instance.LoginInfo.emp_name
        LocalLockDataInfo.ReportUnlockedTime = svrDate
        If LocalLockDataInfo.RecordState <> BaseBeauty.enuRecordState.Inserted Then
            LocalLockDataInfo.RecordState = BaseBeauty.enuRecordState.Modified
        End If

        rs = CommFactory.LockSummaryReport(LocalLockDataInfo)
        If Not rs.IsSuccess Then
            LocalLockDataInfo.IsLocked = True
            LocalLockDataInfo.ReportUnlockedUser = prevUnlockUser
            LocalLockDataInfo.ReportUnlockedTime = prevUnlockTime
            LocalLockDataInfo.RecordState = prevStatus
        Else
            LocalLockDataInfo.RecordState = BaseBeauty.enuRecordState.None
        End If
        e.Result = rs
    End Sub

    Private Sub bwLockData_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLockData.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()

                        Dim rs As ReturnStatus = e.Result
                        Dim currentUserName As String = CurrentUser.instance.LoginInfo.emp_name
                        If rs.IsSuccess Then
                            LocalLockDataInfo.IsLocked = True
                            UpdateLockDataButton()
                            LoadGroupLockStatus()
                        Else
                            MessageBox.Show(rs.message, "error", MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub

    Private Sub bwUnlockData_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUnlockData.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()

                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            LocalLockDataInfo.IsLocked = False
                            UpdateLockDataButton()
                            LoadGroupLockStatus()
                        Else
                            MessageBox.Show(rs.message, "error", MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub

    Private Sub bwLoadLockInfo_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoadLockInfo.DoWork
        LoadLockDataInfo()
    End Sub

    Private Sub bwLoadLockInfo_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadLockInfo.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        LoadGroupLockStatus()
                        UpdateLockDataButton()
                        'btnLockData.Enabled = True
                        CheckIfEnableUpdateReportData()
                    End Sub)
    End Sub

    Private Sub cboMonth_BackgroundImageChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub ucYM_MonthSelectChangeCommitted(sender As Object, e As EventArgs) Handles ucYM.MonthSelectChangeCommitted

    End Sub

    Private Sub ucYM_YearValueChanged(sender As Object, e As EventArgs) Handles ucYM.YearValueChanged

    End Sub

    Private Sub btnSaveOptimalData_Click(sender As Object, e As EventArgs)
        If Not bwSaveOptimalVersion.IsBusy Then
            pb.ShowLoadingBar("儲存最佳版本中...")
            bwSaveOptimalVersion.RunWorkerAsync()
        End If
    End Sub

    Private Sub bwSaveOptimalVersion_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwSaveOptimalVersion.DoWork
        Dim optVer = OptimalVersions.FirstOrDefault(Function(p) p.ReportYear = ReportYear AndAlso p.ReportMonth = ReportMonth)
        Dim svrDate = Factory.ServerDateTime
        If optVer Is Nothing Then
            optVer = New CompanyGroupOptimalVersion
            optVer.Pkey = Guid.NewGuid
            optVer.Vkey = Guid.NewGuid
            optVer.ReportYear = ReportYear
            optVer.ReportMonth = ReportMonth
            optVer.UpdateDate = svrDate
            optVer.UpdateUser = CurrentUser.instance.LoginInfo.emp_name
            OptimalVersions.Add(optVer)
        End If

        Dim rs = CompGroupFactory.Instance.SaveOptimalVersion(optVer)
        e.Result = rs
    End Sub

    Private Sub bwSaveOptimalVersion_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwSaveOptimalVersion.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim rs As ReturnStatus = e.Result
                        pb.Hide()
                        If rs.IsSuccess Then
                            UpdateOptimalVersionButtons()
                            Factory.ShowBalloonTip("最佳版本儲存成功")
                        Else
                            MessageBox.Show(rs.message, "系統錯誤", MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub

    Private Sub btnDeleteOptimalData_Click(sender As Object, e As EventArgs)
        If Not bwDeleteOptimalVersion.IsBusy Then
            If MessageBox.Show("確定刪除此版本?", "系統警告", MessageBoxButtons.YesNo) = DialogResult.Yes Then
                pb.ShowLoadingBar("刪除最佳版本中...")
                bwDeleteOptimalVersion.RunWorkerAsync()
            End If
        End If

    End Sub

    Private Sub bwDeleteOptimalVersion_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwDeleteOptimalVersion.DoWork
        Dim rs As New ReturnStatus
        Try
            Dim optVer = OptimalVersions.FirstOrDefault(Function(p) p.ReportYear = ReportYear AndAlso p.ReportMonth = ReportMonth)
            If optVer Is Nothing Then
                Throw New Exception("找不到最佳版本")
            End If
            rs = CompGroupFactory.Instance.DeleteOptimalVersion(optVer)
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try

        e.Result = rs
    End Sub
End Class