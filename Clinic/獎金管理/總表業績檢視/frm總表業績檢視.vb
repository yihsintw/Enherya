Imports BeautyBase
Imports Infragistics.Win.UltraWinGrid
Imports Infragistics.Win.UltraWinCalcManager
Imports System.ComponentModel
Imports Infragistics.Win.UltraWinTabControl

Public Class frm總表業績檢視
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

    Private Sub frmCommStat_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        InitValues()
    End Sub

    Dim pb As New frmLoadingData
    Sub InitValues()
        'bonusTabs.Tabs(0).Visible = False
        'bonusTabs.Tabs(1).Visible = False
        'bonusTabs.Tabs(2).Visible = False
        '績效權重-開發階段, 系統管理員可看 
        If CurrentUser.instance.LoginInfo.HasPosition("系統管理員") Then
            'bonusTabs.Tabs("SummReportWeights").Visible = True
            'btnRatioWeightsSetting.Visible = True
        Else
            'bonusTabs.Tabs("SummReportWeights").Visible = False
            'btnRatioWeightsSetting.Visible = False
        End If

        pb.ShowLoadingBar("初始化中 ...")
        bwInitLoad.RunWorkerAsync()

        'Dim svrDate = Factory.ServerDateTime
        'Dim MonthList As New List(Of LookupString)
        'MonthList.Add(New LookupString With {.code = svrDate.ToString("yyyyMM"), .descr = svrDate.ToString("yyyy年MM月")})
        'Dim valueMonth = svrDate.AddMonths(-1)
        'MonthList.Add(New LookupString With {.code = valueMonth.ToString("yyyyMM"), .descr = valueMonth.ToString("yyyy年MM月")})
        'valueMonth = svrDate.AddMonths(-2)
        'MonthList.Add(New LookupString With {.code = valueMonth.ToString("yyyyMM"), .descr = valueMonth.ToString("yyyy年MM月")})
        'Dim allowFullYear As String() = {"liny", "rdchung"}
        'If allowFullYear.Contains((CurrentUser.instance.LoginInfo.emp_id & "").ToLower()) Then
        '    For i As Integer = 3 To 12
        '        valueMonth = svrDate.AddMonths(-i)
        '        MonthList.Add(New LookupString With {.code = valueMonth.ToString("yyyyMM"), .descr = valueMonth.ToString("yyyy年MM月")})
        '    Next
        'End If

        'cboMonth.DataSource = MonthList
        'cboMonth.DisplayMember = "descr"
        'cboMonth.ValueMember = "code"
        'cboMonth.SelectedIndex = 0

        If Not Emp.Permission("SummBonus", Emp.enuPermissionType.enable_print, False) Then
            UltraToolbarsManager1.Tools("列印").SharedProps.Visible = False
        End If


        'Dim calcSettings As CalcSettings
        'calcSettings = UltraCalcManager1.GetCalcSettings(txtCashTotal)
        'calcSettings.Alias = "CashTotal"
        'calcSettings.PropertyName = "Text"
        'calcSettings.Formula = "sum( [//grdItems/Band 0/TotalPrice] ) + sum( [//grdProdList/ord020_items/balance] )"

        'calcSettings = UltraCalcManager1.GetCalcSettings(txtOperateTotal)
        'calcSettings.Alias = "OperateTotal"
        'calcSettings.PropertyName = "Text"

        'calcSettings = UltraCalcManager1.GetCalcSettings(txtSaleTotal)
        'calcSettings.Alias = "SaleTotal"
        'calcSettings.PropertyName = "Text"

        'calcSettings = UltraCalcManager1.GetCalcSettings(txtTransferTotal)
        'calcSettings.Alias = "TransferTotal"
        'calcSettings.PropertyName = "Text"

        'calcSettings = UltraCalcManager1.GetCalcSettings(txtBonusTotal)
        'calcSettings.Alias = "BonusTotal"
        'calcSettings.PropertyName = "Text"
        'calcSettings.Formula = " [//CashTotal] + [//OperateTotal] + [//SaleTotal] + [//TransferTotal]"
    End Sub

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "原是舊客的新客清單"
                Yr = ucYM.Year
                Mon = ucYM.Month
                Dim byPass = chkByPass.Checked
                Dim frm As New frm原是舊客的新客清單(Yr, Mon, byPass)
                frm.Show()
            Case "儲存轉介修正"
                If TabReferralSettings.Controls.Count > 0 Then
                    Dim uc As uc轉介電腦修正 = TabReferralSettings.Controls(0)
                    Dim SummTranserList As New List(Of sp_getComm_SummSaleResult)
                    uc.grdResult.PerformAction(UltraGridAction.ExitEditMode)
                    For Each item In uc.grdResult.Rows
                        SummTranserList.Add(item.Tag)
                    Next
                    uc.chkMonthEnabled.Checked = True
                    Dim enableSummReferral = uc.chkMonthEnabled.Checked
                    'If Not enableSummReferral Then
                    '    If MessageBox.Show(String.Format("目前 {0}年{1}月轉介修正 尚未啟動" _
                    '                                     & vbCrLf & "(轉介修正 將不影響 {0}年{1}月總表業績)" _
                    '                                     & vbCrLf & vbCrLf & "是否確定繼續儲存動作?", Yr, Mon), LanguageTo("系統提示"), MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.No Then
                    '        'enableSummReferral = True
                    '        uc.chkMonthEnabled.Checked = enableSummReferral
                    '        Exit Sub
                    '    End If
                    'End If
                    If Not bwReferralUpdate.IsBusy Then
                        pb.ShowLoadingBar("儲存轉介修正中...")
                        bwReferralUpdate.RunWorkerAsync(New Object() {enableSummReferral, SummTranserList})
                    End If
                End If

            Case "mnuClose"
                Me.Close()
            Case "列印"
                Dim frmPrint As frm總表列印 = Nothing
                Select Case bonusTabs.ActiveTab.Key
                    Case "SummReport"
                        frmPrint = New frm總表列印(frm總表列印.enuReportType.業績總表)
                    Case "SummReportWeights"
                        frmPrint = New frm總表列印(frm總表列印.enuReportType.業績總表_權重)
                    Case "Referral_System"
                        frmPrint = New frm總表列印(frm總表列印.enuReportType.轉介_電腦)
                    Case "Referral_Setting"
                        frmPrint = New frm總表列印(frm總表列印.enuReportType.轉介_修正)
                    Case "CriticalItem1"
                        frmPrint = New frm總表列印(frm總表列印.enuReportType.重要銷售項目_1)
                    Case "CriticalItem2"
                        frmPrint = New frm總表列印(frm總表列印.enuReportType.重要銷售項目_2)
                    Case "AllPerformance"
                        frmPrint = New frm總表列印(frm總表列印.enuReportType.所有人員績效統計)
                    Case "ReferralIssued"
                        If tabReferralIssued.Controls.Count = 0 Then
                            Exit Sub
                        End If

                        Dim dt轉介發放清單 As New List(Of sp_GetReferralBonusListResult)
                        Dim uc As uc當月轉介發放 = tabReferralIssued.Controls(0)
                        For Each item In uc.grdResult.Rows
                            dt轉介發放清單.Add(item.Tag)
                        Next
                        ReportFactory.業績獎金總表.dt轉介發放清單 = dt轉介發放清單

                        frmPrint = New frm總表列印(frm總表列印.enuReportType.當月轉介發放)

                    Case "ReferralComplaint"
                        If tabReferralComplaint.Controls.Count = 0 Then
                            Exit Sub
                        End If

                        Dim dt轉介發放客訴清單 As New List(Of sp_GetReferralComplaintListResult)
                        Dim uc As uc當月轉介客訴 = tabReferralComplaint.Controls(0)
                        For Each item In uc.grdResult.Rows
                            dt轉介發放客訴清單.Add(item.Tag)
                        Next
                        ReportFactory.業績獎金總表.dt轉介發放客訴清單 = dt轉介發放客訴清單

                        frmPrint = New frm總表列印(frm總表列印.enuReportType.當月轉介客訴)

                    Case "ReferralNotIssued"
                        If tabReferralNotIssued.Controls.Count = 0 Then
                            Exit Sub
                        End If

                        Dim dt轉介發放清單 As New List(Of sp_GetReferralBonusListResult)
                        Dim uc As uc當月轉介待發放 = tabReferralNotIssued.Controls(0)
                        For Each item In uc.grdResult.Rows
                            dt轉介發放清單.Add(item.Tag)
                        Next
                        ReportFactory.業績獎金總表.dt轉介發放清單 = dt轉介發放清單

                        frmPrint = New frm總表列印(frm總表列印.enuReportType.當月轉介待發放)

                End Select
                If frmPrint IsNot Nothing Then
                    frmPrint.comm_year = Yr
                    frmPrint.comm_month = Mon

                    frmPrint.ShowDialog(Me)
                End If
        End Select
    End Sub

    Private Sub cboEmp_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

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

    Sub LoadCommission()
        Dim emp_id As String = "" 'cboEmp.Value
        Yr = ucYM.Year
        Mon = ucYM.Month

        Dim dic As New Dictionary(Of String, Object)
        dic.Add("emp_id", emp_id)
        dic.Add("yr", Yr)
        dic.Add("mn", Mon)
        dic.Add("byPass", chkByPass.Checked)

        pBar.ShowProgressBar()
        pb.ShowLoadingBar("資料載入中 ...")
        If Not bwLoadPComm.IsBusy Then
            bwLoadPComm.RunWorkerAsync(dic)
        End If

        Dim lastDay As Integer = 20
        Dim dteCurrentMonth = Factory.ServerDateTime
        Dim dtePrvMonth = dteCurrentMonth.AddMonths(-1)
        If (dteCurrentMonth.Year = Yr AndAlso dteCurrentMonth.Month = Mon) = True OrElse
            (dtePrvMonth.Year = Yr AndAlso dtePrvMonth.Month = Mon AndAlso dteCurrentMonth.Day < lastDay) = True OrElse
            main.IsPowerUp Then
            If Not bwCollectCompanySummary.IsBusy Then
                bwCollectCompanySummary.RunWorkerAsync()
            End If
        End If
    End Sub

    Sub CollectCompanySummary()
        '更新麻醉成本
        OrderFactory.UpdateCompanySummaryAnesthesia(Yr, Mon)

        '更新開刀房獎金
        OrderFactory.UpdateeCommpanySummarySurgery(Yr, Mon)
    End Sub

    Private Sub bwLoadPComm_DoWork(ByVal sender As Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadPComm.DoWork


        Dim dic As Dictionary(Of String, Object) = e.Argument
        Dim emp_id As String = dic("emp_id")
        Dim yr As Integer = dic("yr")
        Dim mn As Integer = dic("mn")
        Dim byPass As Boolean = dic("byPass")

        'anesthesiaCostList = CommFactory.GetAnesthesiaCost(yr, Mon)
        pComm = Commission.Base.CalcTool.LoadComm(yr, mn, byPass)
        pComm.LoadSummReport()

        DocTorActualExpenseList = CommFactory.GetMonthlyDoctorActualExpense(yr, Mon)
    End Sub

    Public Property DocTorActualExpenseList As List(Of sp_GetDoctorActualExpenseResult)
    Private Sub bwLoadPComm_RunWorkerCompleted(ByVal sender As Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadPComm.RunWorkerCompleted
        BeginInvoke(Sub()
                        LoadBonus()
                        pBar.HideProgressBar()
                        pb.Hide()
                        UltraToolbarsManager1.Tools("列印").SharedProps.Enabled = True
                    End Sub)
    End Sub

    Sub LoadOperateBonus(ByVal bonus As Integer)
        'txtOperateTotal.Text = bonus
    End Sub

    'Public Property anesthesiaCostList As List(Of sp_GetCommAnesthesiaCostResult)
    Sub LoadBonus()
        TabSummReport.Controls.Clear()
        TabReferralSystem.Controls.Clear()
        TabReferralSettings.Controls.Clear()
        TabCriticalItem1.Controls.Clear()
        TabCriticalItem2.Controls.Clear()
        TabSummReport.Controls.Clear()
        TabSummReportW.Controls.Clear()
        tabAllPerformance.Controls.Clear()
        tabReferralIssued.Controls.Clear()
        tabReferralNotIssued.Controls.Clear()
        tabReferralComplaint.Controls.Clear()

        Dim SaleList = pComm.GetSummSaleList
        'Dim SaleListW = pComm.GetSummSaleWeightsList

        Dim anesthesiaCostList = pComm.GetAnesthesiaCostList
        Dim ConfigList = pComm.GetConfigList
        Dim BonusConfigList = pComm.GetBonusConfigList
        Dim CashList = pComm.GetSummCashCommissionList
        Dim TransferList = pComm.GetSummTransferList
        Dim ManagerList = pComm.GetManagerList
        Dim ConsultantList = pComm.GetConsultantList
        Dim managerBonusRate = pComm.GetManagerBonusRate
        Dim referralBonusList = pComm.GetReferralBonusList()
        Dim referralComplaintList = pComm.GetReferralComplaintList()
        Dim practitionerServiceList = pComm.GetPractitionerServiceList()

        Dim RecordItemList As List(Of sp_GetRecordItemsResult) = pComm.GetRecordItemList

        If managerBonusRate Is Nothing Then
            managerBonusRate = New comm_config With {
            .comm_type = "MgrWR",
            .perc1 = 1.8,
            .perc2 = 0.55,
            .amount = 10
            }
        End If
        'CriticalItem1
        Dim criticalItemList1 = pComm.GetSummCriticalItem1List(1)
        Dim ucCriticalItem1 As New ucSummCriticalItem_1
        ucCriticalItem1.Yr = Yr
        ucCriticalItem1.Mon = Mon
        ucCriticalItem1.CriticalItemList = criticalItemList1
        ucCriticalItem1.Dock = DockStyle.Fill

        TabCriticalItem1.Controls.Add(ucCriticalItem1)
        ucCriticalItem1.LoadData()

        'CriticalItem2
        Dim criticalItemList2 = pComm.GetSummCriticalItem1List(2)
        Dim ucCriticalItem2 As New ucSummCriticalItem_2
        ucCriticalItem2.Yr = Yr
        ucCriticalItem2.Mon = Mon
        ucCriticalItem2.CriticalItemList = criticalItemList2
        ucCriticalItem2.Dock = DockStyle.Fill

        TabCriticalItem2.Controls.Add(ucCriticalItem2)
        ucCriticalItem2.LoadData()


        Dim SummTransferUpdate As List(Of sp_getComm_SummSaleResult) = SaleList.Where(Function(p) p.has_tsf.HasValue AndAlso p.has_tsf = True).ToList

        'Dim SummTransferUpdateW As List(Of sp_getComm_SummSaleWResult) = SaleListW.Where(Function(p) p.has_tsf.HasValue AndAlso p.has_tsf = True).ToList

        Dim SummTransferOrderList As List(Of comm_transfer_order) = pComm.GetSummTransferOrderList()
        Dim SummTransferMonth = pComm.GetSummTransferMonth
        If SummTransferMonth Is Nothing Then
            SummTransferMonth = New comm_transfer_month
            With SummTransferMonth
                .yr = pComm.comm_year
                .mon = pComm.comm_month
                .enabled = False
            End With
        End If

        For Each item In SummTransferUpdate
            Dim referral_id = item.referral_id
            Dim order_num = item.order_num
            Dim payment_date = item.payment_date
            Dim payment = item.payment

            item.referral_amount_update = item.amt_aft_tsf
        Next

        Dim SummTransferAmountList As New List(Of comm_transfer_amount)
        Dim referrals = SummTransferUpdate.Where(Function(p) Not String.IsNullOrEmpty(p.referral_id)).Select(Function(p) p.referral_id).Distinct()
        For Each referral_id In referrals
            Dim referral_amount = SummTransferUpdate.Where(Function(p) p.referral_id = referral_id).ToList().Sum(Function(p) p.referral_amount_update)
            Dim inst As New comm_transfer_amount
            inst.pkey = Guid.NewGuid
            inst.comm_type = "個人獎金"
            inst.yr = pComm.comm_year
            inst.mon = pComm.comm_month
            inst.emp_id = referral_id
            Dim emp_name = SummTransferUpdate.Where(Function(p) p.referral_id = referral_id).FirstOrDefault.referral_name
            inst.emp_name = emp_name
            inst.amount = referral_amount
            inst.create_date = DateTime.Now
            inst.create_name = CurrentUser.instance.LoginInfo.emp_name
            SummTransferAmountList.Add(inst)
        Next

        Dim instS As New comm_transfer_amount
        instS.pkey = Guid.NewGuid
        instS.comm_type = "總獎金"
        instS.yr = pComm.comm_year
        instS.mon = pComm.comm_month
        instS.amount = SummTransferUpdate.Where(Function(p) p.amt_aft_tsf.HasValue).Sum(Function(p) p.amt_aft_tsf.Value)
        instS.create_date = DateTime.Now
        instS.create_name = CurrentUser.instance.LoginInfo.emp_name
        SummTransferAmountList.Add(instS)


        Dim ucTransfer As New uc轉介電腦修正
        ucTransfer.Yr = Yr
        ucTransfer.Mon = Mon
        ucTransfer.SummTranserList = SummTransferUpdate
        ucTransfer.SummTransferOrderList = SummTransferOrderList
        ucTransfer.chkMonthEnabled.Checked = SummTransferMonth.enabled
        ucTransfer.Dock = DockStyle.Fill
        TabReferralSettings.Controls.Add(ucTransfer)
        ucTransfer.LoadData()
        UltraToolbarsManager1.Tools("儲存轉介修正").SharedProps.Enabled = True

        '轉介修正總額
        Dim totalReferralAmount As Integer = ucTransfer.GetTotalReferralAmount 'amt_aft = ucTransfer.getTo 'SaleList.Sum(Function(p) p.amt_aft_tsf)

        '轉介電腦
        Dim SummTranserList = SaleList.Where(Function(p) p.has_tsf.HasValue AndAlso p.has_tsf = True).ToList
        Dim ucTransfer1 As New uc轉介電腦
        ucTransfer1.Yr = Yr
        ucTransfer1.Mon = Mon
        ucTransfer1.SummTranserList = SummTranserList
        ucTransfer1.Dock = DockStyle.Fill
        TabReferralSystem.Controls.Add(ucTransfer1)
        ucTransfer1.LoadData()

        Dim eventCompletedRates As List(Of comm_EventCompleted) = pComm.GetEventCompletedRates
        Dim clinicMembers As List(Of comm_group_special_member) = pComm.GetClinicMembers
        Dim transferOrders As List(Of comm_transfer_order) = pComm.GetTransferOrders
        Dim OperationAdjustAmount As List(Of comm_operation_adjust_amount) = pComm.GetOperationAdjustAmount
        Dim ManagerBonusList As List(Of comm_group_manager) = pComm.GetManagerBonusList
        Dim GroupMembers As List(Of comm_group_member) = pComm.GetGroupMembers
        Dim GroupRatios As List(Of comm_group_number_ratio) = pComm.GetGroupRatios
        Dim PractitionerRatios As List(Of comm_group_practitioner) = pComm.GetPractitionerRatios
        Dim groups As List(Of comm_group) = pComm.GetGroups

        Dim ucAllPerformance As New uc所有人員績效統計
        ucAllPerformance.comm_year = Yr
        ucAllPerformance.comm_month = Mon
        ucAllPerformance.SaleList = SaleList
        ucAllPerformance.OperationAdjustAmount = OperationAdjustAmount
        ucAllPerformance.transferOrders = transferOrders
        ucAllPerformance.SummTranserUpdate = SummTransferUpdate
        ucAllPerformance.SummTransferList = SummTransferUpdate
        ucAllPerformance.clinicMembers = clinicMembers
        ucAllPerformance.EventCompletedRates = EventCompletedRates

        ucAllPerformance.Dock = DockStyle.Fill

        tabAllPerformance.Controls.Add(ucAllPerformance)
        ucAllPerformance.LoadData()

        '轉介獎金當月發放
        Dim ucReferralIssued As New uc當月轉介發放()
        ucReferralIssued.Dock = DockStyle.Fill
        ucReferralIssued.ReferralBonusList = referralBonusList.Where(Function(p) p.IsIssued).ToList()
        ucReferralIssued.CommYear = pComm.comm_year
        ucReferralIssued.CommMonth = pComm.comm_month

        tabReferralIssued.Controls.Add(ucReferralIssued)
        ucReferralIssued.LoadData()

        '轉介獎金當月客訴
        Dim ucReferralComplaint As New uc當月轉介客訴()
        ucReferralComplaint.Dock = DockStyle.Fill
        ucReferralComplaint.ReferralComplaintList = referralComplaintList
        ucReferralComplaint.Yr = pComm.comm_year
        ucReferralComplaint.Mon = pComm.comm_month

        tabReferralComplaint.Controls.Add(ucReferralComplaint)
        ucReferralComplaint.LoadData()

        '轉介獎金待發放
        Dim ucReferralNotIssued As New uc當月轉介待發放
        ucReferralNotIssued.Dock = DockStyle.Fill
        ucReferralNotIssued.ReferralBonusList = referralBonusList.Where(Function(p) Not p.IsIssued).ToList()
        ucReferralNotIssued.Yr = pComm.comm_year
        ucReferralNotIssued.Mon = pComm.comm_month
        tabReferralNotIssued.Controls.Add(ucReferralNotIssued)
        ucReferralNotIssued.LoadData()

        '總表
        Dim SummSaleList = SaleList.ToList
        Dim ucSale As New uc業績獎金總表_v2

        ucSale.comm_year = Yr
        ucSale.comm_month = Mon
        ucSale.ParentControl = Me
        ucSale.SaleList = SummSaleList
        ucSale.ClinicMembers = clinicMembers
        ucSale.OperationAdjustAmount = OperationAdjustAmount
        ucSale.ConfigList = ConfigList
        ucSale.BonusConfigList = BonusConfigList
        ucSale.CriticalItemList1 = criticalItemList1
        ucSale.CriticalItemList2 = criticalItemList2
        ucSale.CashList = CashList
        ucSale.ManagerList = ManagerList
        ucSale.ManagerBonusList = ManagerBonusList
        ucSale.ConsultantList = ConsultantList
        ucSale.GroupMembers = GroupMembers
        ucSale.GroupRatios = GroupRatios
        ucSale.TransferList = TransferList
        ucSale.TransferMonth = SummTransferMonth
        ucSale.SummTransferAmountList = SummTransferAmountList
        ucSale.PractitionerRatios = PractitionerRatios
        ucSale.SummTransferOrderList = SummTransferOrderList
        ucSale.TransferOrders = transferOrders
        ucSale.SummTransferList = SummTransferUpdate
        'ucSale.TotalReferralAmount = totalReferralAmount
        ucSale.ManagerFrequenterWeigh = managerBonusRate.perc1
        ucSale.ManagerReferralRate = managerBonusRate.perc2
        ucSale.AnesthesiaCostList = anesthesiaCostList
        ucSale.ReferralBonusList = referralBonusList.Where(Function(p) p.IsIssued).ToList()
        ucSale.PractitionerServiceList = practitionerServiceList

        ucSale.EventCompletedRates = eventCompletedRates
        'ucSale.CommSharedBonusList = commsharedbonusList
        ucSale.RecordItemList = RecordItemList


        ucSale.Groups = groups
        ucSale.DocTorActualExpenseList = DocTorActualExpenseList
        ucSale.Dock = DockStyle.Fill

        TabSummReport.Controls.Add(ucSale)
        ucSale.LoadData()

        AddHandler ucAllPerformance.OnUpdateEventCompletedRateCompleted, Sub()
                                                                             ucSale.LoadData()
                                                                         End Sub

#Region "業績權重"
        '總表
        'Dim SummSaleListW = SaleListW.ToList
        'Dim ucSaleW As New uc業績獎金總表_v2w

        'With ucSaleW
        '    .comm_year = Yr
        '    .comm_month = Mon
        '    .ParentControl = Me
        '    .SaleList = SummSaleListW
        '    .ClinicMembers = clinicMembers
        '    .OperationAdjustAmount = OperationAdjustAmount
        '    .ConfigList = ConfigList
        '    .BonusConfigList = BonusConfigList
        '    .CriticalItemList1 = criticalItemList1
        '    .CriticalItemList2 = criticalItemList2
        '    .CashList = CashList
        '    .ManagerList = ManagerList
        '    .ManagerBonusList = ManagerBonusList
        '    .ConsultantList = ConsultantList
        '    .GroupMembers = GroupMembers
        '    .GroupRatios = GroupRatios
        '    .TransferList = TransferList
        '    .TransferMonth = SummTransferMonth
        '    .SummTransferAmountList = SummTransferAmountList
        '    .PractitionerRatios = PractitionerRatios
        '    .SummTransferOrderList = SummTransferOrderList
        '    .TransferOrders = transferOrders
        '    .SummTransferList = SummTransferUpdateW

        '    .ManagerFrequenterWeigh = managerBonusRate.perc1
        '    .ManagerReferralRate = managerBonusRate.perc2
        '    .AnesthesiaCostList = anesthesiaCostList
        '    .ReferralBonusList = referralBonusList.Where(Function(p) p.IsIssued).ToList()
        '    .PractitionerServiceList = practitionerServiceList

        '    .EventCompletedRates = eventCompletedRates

        '    .RecordItemList = RecordItemList


        '    .Groups = groups
        '    .DocTorActualExpenseList = DocTorActualExpenseList
        '    .Dock = DockStyle.Fill

        '    tabSummReportW.Controls.Add(ucSaleW)
        '    .LoadData()
        'End With


        'AddHandler ucAllPerformance.OnUpdateEventCompletedRateCompleted, Sub()
        '                                                                     ucSaleW.LoadData()
        '                                                                 End Sub
#End Region
    End Sub

    Public Function GetTotalReferralAmount() As Integer
        Dim retVal As Integer = 0
        If TabReferralSettings.Controls.Count > 0 Then
            Dim uc As uc轉介電腦修正 = TabReferralSettings.Controls(0)
            retVal = uc.GetTotalReferralAmount
        End If
        Return retVal
    End Function


    Sub GetSaleBonusOnLoaded(ByVal bonus As Integer)
        'txtSaleTotal.Text = bonus
    End Sub

    Public Property MonthList As New List(Of LookupString)
    Private Sub bwInitLoad_DoWork(ByVal sender As Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles bwInitLoad.DoWork
        e.Result = Emp.GetAllEmployees()
        Dim emp_id As String = CurrentUser.instance.LoginInfo.emp_id
        CommPermissions = CommFactory.Get獎金檢視權限(emp_id)


        Dim svrDate = Factory.ServerDateTime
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

        bonusTabs.Tabs("ReferralNotIssued").Visible = True

        pb.Hide()
    End Sub

    Private Sub cboMonth_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'LoadCommission()

    End Sub

    Private Sub UltraTabSharedControlsPage1_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles UltraTabSharedControlsPage1.Paint

    End Sub

    Private Sub UltraTabControl1_SelectedTabChanged(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinTabControl.SelectedTabChangedEventArgs) Handles bonusTabs.SelectedTabChanged
        If Emp.Permission("SummBonus", Emp.enuPermissionType.enable_modify, False) Then
            Select Case e.Tab.TabPage.Name
                Case TabReferralSettings.Name
                    UltraToolbarsManager1.Tools("儲存轉介修正").SharedProps.Visible = True
                Case Else
                    UltraToolbarsManager1.Tools("儲存轉介修正").SharedProps.Visible = False
            End Select
        Else
            UltraToolbarsManager1.Tools("儲存轉介修正").SharedProps.Visible = False
        End If

        'Select Case e.Tab.Key
        '    Case "SummReportWeights"
        '        UltraToolbarsManager1.Tools("列印").SharedProps.Visible = False
        '    Case Else
        '        UltraToolbarsManager1.Tools("列印").SharedProps.Visible = True
        'End Select

    End Sub

    Private Sub btnFind_Click(sender As Object, e As EventArgs) Handles btnFind.Click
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

        Dim rs = BeautyBase.OrderFactory.UpdateCommTransferOrders(Yr, Mon, SaleList)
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
        Select Case e.KeyChar
            Case ChrW(20) ' Ctrl + T
                UltraToolbarsManager1.Tools("原是舊客的新客清單").SharedProps.Visible = Not UltraToolbarsManager1.Tools("原是舊客的新客清單").SharedProps.Visible
                If bonusTabs.SelectedTab.Key = "SummReport" Then
                    UltraToolbarsManager1.Tools("原是舊客的新客清單").SharedProps.Enabled = True
                Else
                    UltraToolbarsManager1.Tools("原是舊客的新客清單").SharedProps.Enabled = False
                End If
        End Select
    End Sub

    Private Sub bonusTabs_ActiveTabChanged(sender As Object, e As ActiveTabChangedEventArgs) Handles bonusTabs.ActiveTabChanged
        Select Case e.Tab.Key
            Case "SummReport"
                UltraToolbarsManager1.Tools("原是舊客的新客清單").SharedProps.Enabled = True
            Case Else
                UltraToolbarsManager1.Tools("原是舊客的新客清單").SharedProps.Enabled = False
        End Select


    End Sub

    Private Sub bwCollectCompanySummary_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwCollectCompanySummary.DoWork
        CollectCompanySummary()
    End Sub

    Private Sub frm總表業績檢視_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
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

    Private Sub ucYM_MonthSelectChangeCommitted(sender As Object, e As EventArgs) Handles ucYM.MonthSelectChangeCommitted
        Dim yr = DateTime.Now.Year
        Dim mon = DateTime.Now.Month
        If ucYM.Year = yr AndAlso ucYM.Month = mon Then
            bonusTabs.Tabs("ReferralNotIssued").Visible = True
        Else
            bonusTabs.Tabs("ReferralNotIssued").Visible = False
        End If
    End Sub

    Private Sub btnRatioWeightsSetting_Click(sender As Object, e As EventArgs) Handles btnRatioWeightsSetting.Click
        Dim frm As New frm業績權重設定
        frm.ShowDialog()
    End Sub
End Class