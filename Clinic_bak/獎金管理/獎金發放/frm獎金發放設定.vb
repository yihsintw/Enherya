Imports Infragistics.Win.UltraWinGrid
'Imports Infragistics.saleConfigs
Imports BeautyDAL
Imports BeautyBase
Imports Infragistics.Win
Imports System.ComponentModel
Imports Microsoft.Office.Interop.Excel


Public Class frm獎金發放設定
    Public Property ProdRootList As List(Of item_root)

    Public Property IncomeTaxTypeList As New List(Of Ent_IncomeTaxType)
    Public Property PremiumTypeList As New List(Of Ent_PremiumType)

    Public Property IsDataDirty() As Boolean
        Get
            Return UltraToolbarsManager1.Tools("mnuSave").SharedProps.Enabled
        End Get
        Set(ByVal value As Boolean)

            If value Then
                UltraToolbarsManager1.Tools("mnuSave").SharedProps.Enabled = True
            Else
                UltraToolbarsManager1.Tools("mnuSave").SharedProps.Enabled = False
            End If
        End Set
    End Property


    Public Property NonemployeeReferrals As List(Of ord010_ReferralRate)

    Private _ReferralExceptions As New List(Of comm_referral_exception)
    Public Property ReferralExceptions() As List(Of comm_referral_exception)
        Get
            Return _ReferralExceptions
        End Get
        Set(ByVal value As List(Of comm_referral_exception))
            _ReferralExceptions = value
        End Set
    End Property

    Private _AnaesthCostList As List(Of comm_anaesth_cost)
    Public Property AnaesthCostList() As List(Of comm_anaesth_cost)
        Get
            Return _AnaesthCostList
        End Get
        Set(ByVal value As List(Of comm_anaesth_cost))
            _AnaesthCostList = value
        End Set
    End Property

    Private _saleConfigs As List(Of comm_sale_config)
    Public Property saleConfigs() As List(Of comm_sale_config)
        Get
            Return _saleConfigs
        End Get
        Set(ByVal value As List(Of comm_sale_config))
            _saleConfigs = value
        End Set
    End Property

    Private _TransferAmountList As List(Of comm_transfer_amount)
    Public Property TransferAmountList() As List(Of comm_transfer_amount)
        Get
            Return _TransferAmountList
        End Get
        Set(ByVal value As List(Of comm_transfer_amount))
            _TransferAmountList = value
        End Set
    End Property
    Private _TransferMonthList As List(Of comm_transfer_month)
    Public Property TransferMonthList() As List(Of comm_transfer_month)
        Get
            Return _TransferMonthList
        End Get
        Set(ByVal value As List(Of comm_transfer_month))
            _TransferMonthList = value
        End Set
    End Property


    Private _saleBonusConfigs As List(Of comm_sale_bonus_config)
    Public Property saleBonusConfigs() As List(Of comm_sale_bonus_config)
        Get
            Return _saleBonusConfigs
        End Get
        Set(ByVal value As List(Of comm_sale_bonus_config))
            _saleBonusConfigs = value
        End Set
    End Property

    'Private _saleBonusConfigs_P As List(Of comm_sale_bonus_config)
    'Public Property saleBonusConfigs_P() As List(Of comm_sale_bonus_config)
    '    Get
    '        Return _saleBonusConfigs_P
    '    End Get
    '    Set(ByVal value As List(Of comm_sale_bonus_config))
    '        _saleBonusConfigs_P = value
    '    End Set
    'End Property


    Private _cashConfig As comm_config
    Public Property cashConfig() As comm_config
        Get
            Return _cashConfig
        End Get
        Set(ByVal value As comm_config)
            _cashConfig = value
        End Set
    End Property

    Private _creditCostConfig As comm_config
    Public Property creditCostConfig() As comm_config
        Get
            Return _creditCostConfig
        End Get
        Set(ByVal value As comm_config)
            _creditCostConfig = value
        End Set
    End Property

    Private _salePercFromConsultant As comm_config
    Public Property salePercFromConsultant() As comm_config
        Get
            Return _salePercFromConsultant
        End Get
        Set(ByVal value As comm_config)
            _salePercFromConsultant = value
        End Set
    End Property

    Private _salePercFromManager As comm_config
    Public Property salePercFromManager() As comm_config
        Get
            Return _salePercFromManager
        End Get
        Set(ByVal value As comm_config)
            _salePercFromManager = value
        End Set
    End Property

    Private _operateConfigs As List(Of comm_operate_config)
    Public Property operateConfigs() As List(Of comm_operate_config)
        Get
            Return _operateConfigs
        End Get
        Set(ByVal value As List(Of comm_operate_config))
            _operateConfigs = value
        End Set
    End Property

    Private _healItems As List(Of heal_item)
    Public Property healItems() As List(Of heal_item)
        Get
            Return _healItems
        End Get
        Set(ByVal value As List(Of heal_item))
            _healItems = value
        End Set
    End Property

    Private _transferConfig As comm_config
    Public Property transferConfig() As comm_config
        Get
            Return _transferConfig
        End Get
        Set(ByVal value As comm_config)
            _transferConfig = value
        End Set
    End Property

    Private _saleConfig As comm_config
    Public Property saleConfig() As comm_config
        Get
            Return _saleConfig
        End Get
        Set(ByVal value As comm_config)
            _saleConfig = value
        End Set
    End Property

    Private _comm_calc As List(Of BeautyDAL.comm_calc)
    Public Property calcLst() As List(Of BeautyDAL.comm_calc)
        Get
            Return _comm_calc
        End Get
        Set(ByVal value As List(Of BeautyDAL.comm_calc))
            _comm_calc = value
        End Set
    End Property

    Private _managerList As List(Of comm_manager)
    Public Property ManagerList() As List(Of comm_manager)
        Get
            Return _managerList
        End Get
        Set(ByVal value As List(Of comm_manager))
            _managerList = value
        End Set
    End Property
    Private _SummConsultantList As List(Of comm_consultant)
    Public Property SummConsultantList() As List(Of comm_consultant)
        Get
            Return _SummConsultantList
        End Get
        Set(ByVal value As List(Of comm_consultant))
            _SummConsultantList = value
        End Set
    End Property

    Private _vol_units As List(Of sys_volume_unit)
    Public Property vol_units() As List(Of sys_volume_unit)
        Get
            Return _vol_units
        End Get
        Set(ByVal value As List(Of sys_volume_unit))
            _vol_units = value
        End Set
    End Property

    Dim pb As frmLoadingData = My.Forms.frmLoadingData

    Private Sub frmCommConfig_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If pb IsNot Nothing Then
            pb.Hide()
            pb.Dispose()
            pb = Nothing
        End If
    End Sub

    Private Sub frmBonusMaintain_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        InitLoad()
    End Sub

    Sub InitLoad()
        UltraToolbarsManager1.Tools("mnuSave").SharedProps.Enabled = False

        If Not bwInitLoad.IsBusy Then
            pb.ShowLoadingBar()

            bwInitLoad.RunWorkerAsync()
        End If

        pnlRightDescription.Visible = False
    End Sub

    Sub LoadData()
        LoadEnterpriseCompany()
        LoadEmployee()
        LoadDoctor()
        LoadIncomeTaxTableGrid()
        LoadMonthRatio()

        btnSave.Enabled = False
    End Sub

    Sub LoadMonthRatio()
        'CompanyGroupSettings
        dsCompanyGroupSetting.Rows.Clear()
        dsCompanyGroupSetting.Rows.SetCount(CompanyGroupSettings.Count)
        Dim svrDate = Factory.ServerDateTime
        Dim yr = svrDate.Year
        Dim mon = svrDate.Month
        Dim existMonth As Boolean = False
        For i As Integer = 0 To CompanyGroupSettings.Count - 1
            Dim dc As CompanyGroupSetting = CompanyGroupSettings(i)
            Dim gr = grdRatioMonth.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            dr.Tag = dc
            gr.Tag = dc

            Dim reportYear = dc.ReportYear
            Dim reportmonth = dc.ReportMonth

            dr.SetCellValue("ReportYear", dc.ReportYear)
            dr.SetCellValue("ReportMonth", dc.ReportMonth)

            dr.SetCellValue("IncomeTaxWithheldRatio", dc.IncomeTaxWithheldRatio)
            dr.SetCellValue("HealthcareAmendmentRatio", dc.HealthcareAmendmentRatio)

            If reportYear = yr AndAlso reportmonth = mon Then
                existMonth = True
                gr.Cells("IncomeTaxWithheldRatio").Activation = Activation.AllowEdit
                gr.Cells("IncomeTaxWithheldRatio").Appearance.BackColor = Color.FromArgb(255, 204, 255, 204)
                gr.Cells("HealthcareAmendmentRatio").Activation = Activation.AllowEdit
                gr.Cells("HealthcareAmendmentRatio").Appearance.BackColor = Color.FromArgb(255, 204, 255, 204)
            Else
                gr.Cells("IncomeTaxWithheldRatio").Activation = Activation.NoEdit
                gr.Cells("IncomeTaxWithheldRatio").Appearance.BackColor = Color.Transparent
                gr.Cells("HealthcareAmendmentRatio").Activation = Activation.NoEdit
                gr.Cells("HealthcareAmendmentRatio").Appearance.BackColor = Color.Transparent
            End If

            gr.Update()
        Next

        If Not existMonth Then
            btnAddRatioMonth.Enabled = True
        Else
            btnAddRatioMonth.Enabled = False
        End If
        btnSaveRatio.Enabled = False
    End Sub

    Sub LoadDoctor()
        dsDoctor.Rows.Clear()
        dsDoctor.Rows.SetCount(DoctorList.Count)
        For i As Integer = 0 To DoctorList.Count - 1
            Dim dc As empp010 = DoctorList(i)

            Dim gr = grdDoctor.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = dc
            dr.Tag = dc

            dr.SetCellValue("emp_name", dc.emp_name)

            Dim companyName As String = ""
            companyName = dc.CompanyName
            If String.IsNullOrEmpty(companyName) Then
                Dim companyID = SysInfo.CompanyInfo.store_id
                Select Case companyID
                    Case 1
                        companyName = "元和雅整形外科診所"
                    Case 2
                        companyName = "高雄元和雅診所"
                    Case 3
                        companyName = "元和雅醫美診所"
                End Select
                dc.CompanyName = companyName
            End If
            dr.SetCellValue("CompanyName", companyName)

            dr.SetCellValue("emp_code", dc.emp_code)
            dr.SetCellValue("emp_id", dc.emp_id)
            dr.SetCellValue("position", dc.positionList)

            dr.SetCellValue("IncomeFileRatio", dc.IncomeFileRatio)
            dr.SetCellValue("IncomeTaxWithheldRatio", dc.IncomeTaxWithheldRatio)
            dr.SetCellValue("HealthInsuranceWithheldRatio", dc.HealthInsuranceWithheldRatio)
            dr.SetCellValue("GuaranteeSalary", dc.GuaranteeSalary)
            dr.SetCellValue("BonusRatio", dc.BonusRatio)

            dc.IncomeTaxType &= ""
            dc.PremiumType &= ""

            dr.SetCellValue("IncomeTaxType", dc.IncomeTaxType)
            dr.SetCellValue("PremiumType", dc.PremiumType)

            gr.Update()
        Next
        grdDoctor.DisplayLayout.Bands(0).Columns(0).SortIndicator = SortIndicator.Ascending
        grdDoctor.Update()
    End Sub

    Sub LoadEmployee()
        dsEmployee.Rows.Clear()
        dsEmployee.Rows.SetCount(StaffList.Count)
        For i As Integer = 0 To StaffList.Count - 1
            Dim dc As empp010 = StaffList(i)

            Dim gr = grdEmployee.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = dc
            dr.Tag = dc

            dr.SetCellValue("emp_name", dc.emp_name)
            dr.SetCellValue("CompanyName", dc.CompanyName)
            dr.SetCellValue("emp_code", dc.emp_code)
            dr.SetCellValue("emp_id", dc.emp_id)

            dr.SetCellValue("salary", dc.salary)
            dr.SetCellValue("HealthcarePremium", dc.HealthcarePremium)
            dr.SetCellValue("position", dc.positionList)

            dc.IncomeTaxType &= ""
            dc.PremiumType &= ""

            dr.SetCellValue("IncomeTaxType", dc.IncomeTaxType)
            dr.SetCellValue("PremiumType", dc.PremiumType)
            gr.Update()
        Next
        grdEmployee.DisplayLayout.Bands(0).Columns(0).SortIndicator = SortIndicator.Ascending
        grdEmployee.Update()
    End Sub

    Sub LoadEnterpriseCompany()

        dsCompany.Rows.Clear()
        dsCompany.Rows.SetCount(EnterpriseCompanyList.Count)
        For i As Integer = 0 To EnterpriseCompanyList.Count - 1
            Dim dc As EntCompany = EnterpriseCompanyList(i)

            Dim gr = grdCompany.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = dc
            dr.Tag = dc

            dr.SetCellValue("CompanyName", dc.CompanyName)
            dr.SetCellValue("CompanyShortName", dc.CompanyShortName)
            dr.SetCellValue("InvoiceNum", dc.InvoiceNum)
            dr.SetCellValue("SortBy", dc.SortBy)
            dr.SetCellValue("CreateUser", dc.CreateUser)
            dr.SetCellValue("CreateDate", dc.CreateDate.ToString("yyyy年MM月dd日"))

            gr.Update()
        Next

        grdCompany.Update()
    End Sub


    Dim EmpPositionList As List(Of empp010)

    Private _ProdPercList As List(Of prod010)
    Public Property ProdPercList() As List(Of prod010)
        Get
            Return _ProdPercList
        End Get
        Set(ByVal value As List(Of prod010))
            _ProdPercList = value
        End Set
    End Property

    Sub LoadSaleBonusConfigs()
        saleBonusConfigs = CommFactory.GetCommSaleBonusConfigs()
        ProdPercList = CommFactory.Get保養品百分比
    End Sub

    Sub LoadSaleConfigs()
        saleConfigs = CommFactory.GetCommSaleConfigs
    End Sub


    Private _MasterList As List(Of heal_master)
    Public Property MasterList() As List(Of heal_master)
        Get
            Return _MasterList
        End Get
        Set(ByVal value As List(Of heal_master))
            _MasterList = value
        End Set
    End Property


    Sub LoadOperateConfigs()
        operateConfigs = CommFactory.GetOperateConfigs_ex
        AnaesthCostList = CommFactory.Get麻醉成本()
    End Sub

    Sub LoadCommConfig()
        Dim lst = CommFactory.GetCommConfigs
        '療程收現獎金比率
        cashConfig = lst.Where(Function(p) p.comm_type = "C").FirstOrDefault
        '產品收現獎金比率
        'cashProdConfig = lst.Where(Function(p) p.comm_type = "PC").FirstOrDefault

        '刷卡成本比率
        creditCostConfig = lst.Where(Function(p) p.comm_type = "CC").FirstOrDefault
        '療程
        '績效-諮詢師比例
        salePercFromConsultant = lst.Where(Function(p) p.comm_type = "SC").FirstOrDefault
        '績效-醫美師比例
        salePercFromManager = lst.Where(Function(p) p.comm_type = "SM").FirstOrDefault

        '保養品
        '績效-諮詢師比例
        salePercFromConsultant_P = lst.Where(Function(p) p.comm_type = "PSC").FirstOrDefault
        '績效-醫美師比例
        salePercFromBeauty_P = lst.Where(Function(p) p.comm_type = "PSB").FirstOrDefault

        transferConfig = lst.Where(Function(p) p.comm_type = "T").FirstOrDefault
        saleConfig = lst.Where(Function(p) p.comm_type = "S").FirstOrDefault

        If cashConfig Is Nothing Then
            cashConfig = New comm_config
            cashConfig.pkey = Guid.NewGuid
            cashConfig.perc1 = 0.3
            cashConfig.comm_type = "C"
        End If

        If creditCostConfig Is Nothing Then
            creditCostConfig = New comm_config
            creditCostConfig.pkey = Guid.NewGuid
            creditCostConfig.perc1 = 3
            creditCostConfig.comm_type = "CC"
        End If

        If salePercFromManager Is Nothing Then
            salePercFromManager = New comm_config
            salePercFromManager.pkey = Guid.NewGuid
            salePercFromManager.perc1 = 3
            salePercFromManager.comm_type = "SM"
        End If

        If salePercFromConsultant Is Nothing Then
            salePercFromConsultant = New comm_config
            salePercFromConsultant.pkey = Guid.NewGuid
            salePercFromConsultant.perc1 = 3
            salePercFromConsultant.comm_type = "SC"
        End If

        If salePercFromBeauty_P Is Nothing Then
            salePercFromBeauty_P = New comm_config
            salePercFromBeauty_P.pkey = Guid.NewGuid
            salePercFromBeauty_P.perc1 = 3
            salePercFromBeauty_P.comm_type = "PSB"
        End If

        If salePercFromConsultant_P Is Nothing Then
            salePercFromConsultant_P = New comm_config
            salePercFromConsultant_P.pkey = Guid.NewGuid
            salePercFromConsultant_P.perc1 = 3
            salePercFromConsultant_P.comm_type = "PSC"
        End If

        '取得轉介獎金例外
        ReferralExceptions = CommFactory.Get轉介獎金例外

        '外部人員轉介清單
        NonemployeeReferrals = CommFactory.Get外部人員轉介清單()

        '經理獎金參數設定
        managerBonusRate = CommFactory.Get經理獎金參數設定()
    End Sub
    Dim managerBonusRate As comm_config
    Sub LoadCalcList()
        'calcLst = BeautyBase.CommFactory.GetComm_Calcs()
    End Sub

    Private posLst As List(Of sec_Position)

    Sub LoadGroupNumberCombo()

    End Sub


    Private Sub grdCalc_ClickCell(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.ClickCellEventArgs)
        e.Cell.SelectAll()
    End Sub

    Private Sub UltraButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'If grdCalc.Rows.Count = 0 Then
        '    BeautyBase.Factory.ShowBalloonTip("尚未加入試算表")
        'End If
        'Dim lst As New List(Of BeautyDAL.comm_calc)
        'For Each item In grdCalc.Rows
        '    lst.Add(item.Tag)
        'Next

        'Dim intType As Integer = cbxCType.Value
        'Dim saleValue As Integer = txtSale.Text
        'Dim accValue As Integer = 0
        'Dim bonus As Integer = 0
        'Dim prev_min As Integer = 0
        'Dim prev_pct As Integer = 0
        'Select Case intType
        '    Case 1
        '        '累積
        '        For Each item In lst.OrderBy(Function(p) p.min_sale)
        '            If saleValue > item.min_sale Then
        '                bonus += (item.min_sale - prev_min) * item.pct / 100
        '                prev_min = item.min_sale
        '                prev_pct = item.pct
        '            Else
        '                bonus += (saleValue - prev_min) * item.pct / 100
        '                prev_min = item.min_sale
        '                prev_pct = item.pct
        '                Exit For
        '            End If
        '        Next
        '        If saleValue > prev_min Then
        '            bonus += (saleValue - prev_min) * prev_pct / 100
        '        End If
        '        txtResult.Value = bonus
        '    Case 2
        '        '一般
        '        For Each item In lst.OrderBy(Function(p) p.min_sale)
        '            If saleValue <= item.min_sale Then
        '                bonus = saleValue * item.pct / 100
        '                Exit For
        '            End If
        '            prev_min = item.min_sale
        '            prev_pct = item.pct
        '        Next
        '        If lst.Count > 0 AndAlso bonus = 0 Then
        '            bonus = saleValue * prev_pct / 100
        '        End If
        '        txtResult.Value = bonus
        'End Select

    End Sub

    Private Sub grdCalc_AfterCellUpdate(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs)
        Select Case Trim(e.Cell.Column.Key).ToLower()
            Case "min_sale"
                CType(e.Cell.Row.Tag, BeautyDAL.comm_calc).min_sale = e.Cell.Value
            Case "pct"
                CType(e.Cell.Row.Tag, BeautyDAL.comm_calc).pct = e.Cell.Value
        End Select
    End Sub


    Private Sub grdCalc_BeforeRowsDeleted(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs)
        'e.DisplayPromptMsg = False
        'If MessageBox.Show("確定移除此試算規則?", "移除警告", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.No Then
        '    e.Cancel = True
        'Else
        '    CType(e.Rows(0).Tag, BeautyDAL.comm_calc).deleted = True
        'End If
    End Sub

    Private Sub grdOperate_BeforeRowsDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs)
        If MessageBox.Show(String.Format("確定移除此職位 [{0}]?", e.Rows(0).Cells("position").Value), "移除警告", MessageBoxButtons.YesNo) = DialogResult.No Then
            e.Cancel = True
        End If
    End Sub


    Private Sub bwLoadMaster_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs)
        MasterList = Treatment.instance.GetHealMasters()
        healItems = Treatment.instance.GetHealItems()
    End Sub


    Public Class LookupStringComparer
        Implements IEqualityComparer(Of LookupString)


        Public Function Equals1(x As LookupString, y As LookupString) As Boolean Implements IEqualityComparer(Of LookupString).Equals
            Return (x.code = y.code) AndAlso (x.descr = y.descr)
        End Function

        Public Function GetHashCode1(obj As LookupString) As Integer Implements IEqualityComparer(Of LookupString).GetHashCode

        End Function
    End Class


    Private Sub bwLoadSaleBonusConfigs_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs)
        LoadSaleBonusConfigs()
    End Sub


    Private Sub bwLoadOperateConfigs_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs)
        LoadOperateConfigs()
    End Sub


    Public Event OnSendMessage(msg As String)

    Sub SendMessage(msg As String) Handles Me.OnSendMessage
        If InvokeRequired Then
            BeginInvoke(Sub()
                            'pb.Hide()
                            pb.ShowLoadingBar(msg)
                        End Sub)
        Else
            pb.ShowLoadingBar(msg)
        End If
    End Sub

    Sub ShowMessage(msg As String)
        RaiseEvent OnSendMessage(msg)
    End Sub



    Private Sub grdReferral_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs)
        Dim dc As LookupString = e.Rows(0).Tag
        Dim emp_id As String = dc.code
        Dim emp_name As String = dc.descr
        Dim lst = ReferralExceptions.Where(Function(p) p.emp_id = emp_id).ToList
        For i As Integer = lst.Count - 1 To 0 Step -1
            ReferralExceptions.Remove(lst(i))
        Next
    End Sub

    Private Sub grdReferralExceptions_AfterCellUpdate(sender As Object, e As CellEventArgs)
        Select Case e.Cell.Column.Key
            Case "perc"
                CType(e.Cell.Row.Tag, comm_referral_exception).perc = e.Cell.Value
        End Select
    End Sub



    Private Sub grdSummTransfer_AfterCellUpdate(sender As Object, e As CellEventArgs)
        Select Case e.Cell.Column.Key
            Case "amount"
                CType(e.Cell.Row.Tag, comm_transfer_amount).amount = e.Cell.Value
                CType(e.Cell.Row.Tag, comm_transfer_amount).RecordState = BaseBeauty.enuRecordState.Modified
        End Select
    End Sub

    Private Sub grdSummTransfer_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs)
        If MessageBox.Show("確定移除所選項目?", "移除警告", MessageBoxButtons.OKCancel) = DialogResult.OK Then
            For Each item In e.Rows
                CType(item.Tag, comm_transfer_amount).is_deleted = True
                CType(item.Tag, comm_transfer_amount).RecordState = BaseBeauty.enuRecordState.Deleted
            Next
        Else
            e.Cancel = True
        End If
    End Sub


    Private Sub grdSummTransferMonth_AfterCellUpdate(sender As Object, e As CellEventArgs)
        Select Case e.Cell.Column.Key
            Case "enabled"
                CType(e.Cell.Row.Tag, comm_transfer_month).enabled = e.Cell.Value
                CType(e.Cell.Row.Tag, comm_transfer_month).RecordState = BaseBeauty.enuRecordState.Modified
        End Select
    End Sub



    Private Sub grdSummTransferMonth_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs)
        If MessageBox.Show("確定刪除此月份轉介資料", "刪除警告", MessageBoxButtons.OKCancel) = DialogResult.Cancel Then
            e.Cancel = True
        Else
            For Each item In e.Rows
                Dim obj As comm_transfer_month = item.Tag
                Dim yr = obj.yr
                Dim mon = obj.mon
                Dim delItem = TransferMonthList.Where(Function(p) p.yr = obj.yr AndAlso p.mon = obj.mon).FirstOrDefault
                If delItem IsNot Nothing Then
                    delItem.RecordState = BaseBeauty.enuRecordState.Deleted
                    Dim delAmountItems = TransferAmountList.Where(Function(p) p.yr = yr AndAlso p.mon = mon).ToList
                    For Each amt In delAmountItems
                        amt.RecordState = BaseBeauty.enuRecordState.Deleted
                        amt.is_deleted = True
                    Next
                End If
            Next
        End If

    End Sub

    Private Sub grdSummTransferMonth_CellChange(sender As Object, e As CellEventArgs)
        e.Cell.Row.Update()
    End Sub

    Private Sub grdSummConsultants_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs)

    End Sub

    Private Sub grd保養品_AfterCellUpdate(sender As Object, e As CellEventArgs)
        Select Case e.Cell.Column.Key
            Case "perc_tsf_init"
                CType(e.Cell.Row.Tag, prod010).perc_tsf_init = e.Cell.Value
            Case "perc_tsf_next"
                CType(e.Cell.Row.Tag, prod010).perc_tsf_next = e.Cell.Value
            Case "perc_consult"
                CType(e.Cell.Row.Tag, prod010).perc_consult = e.Cell.Value
            Case "perc_medicare"
                CType(e.Cell.Row.Tag, prod010).perc_medicare = e.Cell.Value
        End Select
    End Sub

    Public Property EnterpriseCompanyList As List(Of EntCompany)
    Public Property EmployeeList As List(Of empp010)
    Public Property DoctorList As List(Of empp010)
    Public Property StaffList As List(Of empp010)
    Public Property CompanyGroupSettings As List(Of CompanyGroupSetting)

    Private Sub bwInitLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwInitLoad.DoWork
        EnterpriseCompanyList = CustInqFactory.Instance.GetEnterpriseCompanyList()
        IncomeTaxTypeList = CustInqFactory.Instance.GetIncomeTaxTypeList()
        PremiumTypeList = CustInqFactory.Instance.GetPremiumTypeList()

        EmployeeList = Emp.GetEmpList()
        DoctorList = EmployeeList.Where(Function(p) _
                                            p.positionList.Contains("醫生") OrElse
                                            p.positionList.Contains("麻醉")).ToList()
        StaffList = EmployeeList.Where(Function(p) Not (
                                           p.positionList.Contains("醫生") OrElse
                                           p.positionList.Contains("麻醉"))).ToList()

        ImportList = CompGroupFactory.Instance.GetIncomeTaxTable()

        CompanyGroupSettings = CompGroupFactory.Instance.GetGroupSettings()
    End Sub

    Private Sub grdGroupNumberRatio_Paint(sender As Object, e As PaintEventArgs)

    End Sub

    Private Sub bwUpdateGroupNumberRatio_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs)
        Dim del_item As comm_group_number_ratio = e.Argument
        Dim rs = CommFactory.UpdateGroupNumberRatio(del_item)
        rs.Tag = del_item
        e.Result = rs
    End Sub

    Private Sub grdGroupManager_Paint(sender As Object, e As PaintEventArgs) Handles grdEmployee.Paint

    End Sub


    Private Sub bwUpdateGroupManager_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs)
        Dim del_item As comm_group_manager = e.Argument
        Dim rs = CommFactory.UpdateGroupManager(del_item)
        rs.Tag = del_item
        e.Result = rs
    End Sub



    Private Sub bwUpdateGroupSpecialMember_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs)
        Dim newMember As comm_group_special_member = e.Argument
        Dim rs = CommFactory.UpdateGroupSpecialMember(newMember)
        rs.Tag = newMember
        e.Result = rs
    End Sub

    Private Sub bwUpdateGroupPractitioner_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs)
        Dim del_item As comm_group_practitioner = e.Argument
        Dim rs = CommFactory.UpdateGroupPractitioner(del_item)
        rs.Tag = del_item
        e.Result = rs
    End Sub

    Private Sub frmCommConfig_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing
        bwInitLoad = Nothing
        bwLoadData = Nothing
        bwLoadCommConfig = Nothing
        bwLoadMaster = Nothing
        bwLoadOperateConfigs = Nothing
        bwLoadSaleBonusConfigs = Nothing
        bwUpdateGroupManager = Nothing
        bwInitLoad = Nothing
        bwUpdateGroupNumberRatio = Nothing
        bwUpdateGroupPractitioner = Nothing
        bwUpdateGroupSpecialMember = Nothing
        pb.Hide()
    End Sub

    Private Sub Panel52_Paint(sender As Object, e As PaintEventArgs)

    End Sub


    Private Sub grdNonemployeeReferral_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs)
        If e.Rows.Count > 0 Then
            Dim dc As ord010_ReferralRate = e.Rows(0).Tag
            dc.RecordState = BaseBeauty.enuRecordState.Deleted

        End If
    End Sub

    Private Sub frm獎金發放設定_KeyUp(sender As Object, e As KeyEventArgs) Handles MyBase.KeyUp
        Select Case e.KeyCode
            Case Keys.Escape
                Me.Close()
        End Select
    End Sub

    Private Sub bwInitLoad_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwInitLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        LoadData()
                        pb.Hide()
                    End Sub)
    End Sub

    Private Sub btnAddCompany_Click(sender As Object, e As EventArgs) Handles btnAddCompany.Click
        Dim frm As New frm新增所屬公司(EnterpriseCompanyList)
        If frm.ShowDialog(Me) = DialogResult.OK Then
            LoadEnterpriseCompany()
            IsDataDirty = True
        End If

    End Sub

    Private Sub grdCompany_Paint(sender As Object, e As PaintEventArgs) Handles grdCompany.Paint
        If grdCompany.ActiveRow IsNot Nothing Then
            Dim dc As EntCompany = grdCompany.ActiveRow.Tag
            Dim companyName = dc.CompanyName
            Dim extItems As String() = {"台北診所", "台南診所", "高雄診所"}
            If companyName.Contains("診所") Then
                btnRemoveCompany.Enabled = False
            Else
                btnRemoveCompany.Enabled = True
            End If

        Else
            btnRemoveCompany.Enabled = False
        End If
    End Sub

    Private Sub btnRemoveCompany_Click(sender As Object, e As EventArgs) Handles btnRemoveCompany.Click
        If grdCompany.ActiveRow IsNot Nothing Then
            Dim dc As EntCompany = grdCompany.ActiveRow.Tag
            Dim companyName As String = dc.CompanyName
            Dim extItems As String() = {"台北診所", "台南診所", "高雄診所"}

            If extItems.Contains(companyName) Then
                MessageBox.Show("不可移除", "系統警告", MessageBoxButtons.OK)
                Exit Sub
            End If

            dc.record_state = enuRecordState.Deleted
            grdCompany.ActiveRow.Delete(False)
        End If
    End Sub

    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuClose"
                Me.Close()
            Case "mnuSave"
                grdCompany.PerformAction(UltraGridAction.ExitEditMode)
                grdEmployee.PerformAction(UltraGridAction.ExitEditMode)
                grdDoctor.PerformAction(UltraGridAction.ExitEditMode)

                If Not bwUpdate.IsBusy Then

                    pb.ShowLoadingBar()
                    bwUpdate.RunWorkerAsync()
                End If
        End Select
    End Sub

    Private Sub grdCompany_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdCompany.AfterCellUpdate
        Dim dc As EntCompany = e.Cell.Row.Tag

        Select Case e.Cell.Column.Key
            Case "SortBy"
                If e.Cell.Value Is DBNull.Value Then
                    dc.SortBy = 11
                Else
                    dc.SortBy = e.Cell.Value
                End If
                grdCompany.DisplayLayout.Bands(0).Columns("SortBy").SortIndicator = SortIndicator.Ascending
                grdCompany.Update()
            Case "CompanyShortName"
                If e.Cell.Value Is DBNull.Value Then
                    dc.CompanyShortName = Nothing
                Else
                    dc.CompanyShortName = e.Cell.Value
                End If
            Case "InvoiceNum"
                If e.Cell.Value Is DBNull.Value Then
                    dc.InvoiceNum = Nothing
                Else
                    dc.InvoiceNum = e.Cell.Value
                End If
        End Select
        If dc.record_state <> enuRecordState.Inserted Then
            dc.record_state = enuRecordState.Modified
        End If
        IsDataDirty = True

    End Sub

    Private Sub bwUpdate_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdate.DoWork
        Dim rs = CustInqFactory.Instance.UpdateEnterpriseCompanyList(EnterpriseCompanyList)
        If rs.IsSuccess Then
            rs = Emp.UpdateEnterpriseEmployee(EmployeeList)
        End If
        e.Result = rs
    End Sub

    Private Sub bwUpdate_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUpdate.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            Me.Close()
                        Else
                            MessageBox.Show(rs.message, "錯誤訊息", MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub

    Private Sub grdCompany_AfterRowsDeleted(sender As Object, e As EventArgs) Handles grdCompany.AfterRowsDeleted
        IsDataDirty = True
    End Sub

    Private Sub frm獎金發放設定_Paint(sender As Object, e As PaintEventArgs) Handles MyBase.Paint

    End Sub

    Private Sub grdEmployee_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles grdEmployee.InitializeLayout
        Dim vl As ValueList
        Dim v2 As ValueList
        Dim v3 As ValueList

        If e.Layout.ValueLists.Exists("CompanyName") Then
            vl = e.Layout.ValueLists("CompanyName")
        Else
            vl = e.Layout.ValueLists.Add("CompanyName")
        End If

        If e.Layout.ValueLists.Exists("IncomeTaxType") Then
            v2 = e.Layout.ValueLists("IncomeTaxType")
        Else
            v2 = e.Layout.ValueLists.Add("IncomeTaxType")
        End If

        If e.Layout.ValueLists.Exists("PremiumType") Then
            v3 = e.Layout.ValueLists("PremiumType")
        Else
            v3 = e.Layout.ValueLists.Add("PremiumType")
        End If


        If EnterpriseCompanyList IsNot Nothing Then
            vl.ValueListItems.Clear()
            For Each item In EnterpriseCompanyList
                vl.ValueListItems.Add(item.CompanyName, item.CompanyName)
            Next
            e.Layout.Bands(0).Columns("CompanyName").ValueList = e.Layout.ValueLists("CompanyName")
        End If

        If IncomeTaxTypeList IsNot Nothing Then
            v2.ValueListItems.Clear()
            Dim types2 As String() = {"Type1", "Type2", "Type4"}
            For Each item In IncomeTaxTypeList
                If types2.Contains(item.IncomeTaxType) Then
                    v2.ValueListItems.Add(item.IncomeTaxType, item.Description)
                End If
            Next
            e.Layout.Bands(0).Columns("IncomeTaxType").ValueList = e.Layout.ValueLists("IncomeTaxType")
        End If
        v2.ValueListItems.Insert(0, New ValueListItem("", "== 不扣 =="))

        If PremiumTypeList IsNot Nothing Then
            v3.ValueListItems.Clear()
            Dim types3 As String() = {"Type1", "Type3"}
            For Each item In PremiumTypeList
                If types3.Contains(item.PremiumType) Then
                    v3.ValueListItems.Add(item.PremiumType, item.Description)
                End If
            Next
            e.Layout.Bands(0).Columns("PremiumType").ValueList = e.Layout.ValueLists("PremiumType")
        End If
        v3.ValueListItems.Insert(0, New ValueListItem("", "== 不扣 =="))
    End Sub

    Private Sub tabCtrl_SelectedTabChanging(sender As Object, e As UltraWinTabControl.SelectedTabChangingEventArgs) Handles tabCtrl.SelectedTabChanging
        LoadCompanyValueList()
    End Sub

    Sub LoadCompanyValueList()
        Dim vl As ValueList
        Dim vlD As ValueList
        Dim v2Employee As ValueList
        Dim v2Doctor As ValueList
        Dim v3Employee As ValueList
        Dim v3Doctor As ValueList

        If grdEmployee.DisplayLayout.ValueLists.Exists("CompanyName") Then
            vl = grdEmployee.DisplayLayout.ValueLists("CompanyName")
        Else
            vl = grdEmployee.DisplayLayout.ValueLists.Add("CompanyName")
        End If

        If grdDoctor.DisplayLayout.ValueLists.Exists("CompanyName") Then
            vlD = grdDoctor.DisplayLayout.ValueLists("CompanyName")
        Else
            vlD = grdDoctor.DisplayLayout.ValueLists.Add("CompanyName")
        End If

        If grdEmployee.DisplayLayout.ValueLists.Exists("IncomeTaxType") Then
            v2Employee = grdEmployee.DisplayLayout.ValueLists("IncomeTaxType")
        Else
            v2Employee = grdEmployee.DisplayLayout.ValueLists.Add("IncomeTaxType")
        End If

        If grdDoctor.DisplayLayout.ValueLists.Exists("IncomeTaxType") Then
            v2Doctor = grdDoctor.DisplayLayout.ValueLists("IncomeTaxType")
        Else
            v2Doctor = grdEmployee.DisplayLayout.ValueLists.Add("IncomeTaxType")
        End If

        If grdEmployee.DisplayLayout.ValueLists.Exists("PremiumType") Then
            v3Employee = grdEmployee.DisplayLayout.ValueLists("PremiumType")
        Else
            v3Employee = grdEmployee.DisplayLayout.ValueLists.Add("PremiumType")
        End If
        If grdDoctor.DisplayLayout.ValueLists.Exists("PremiumType") Then
            v3Doctor = grdDoctor.DisplayLayout.ValueLists("PremiumType")
        Else
            v3Doctor = grdDoctor.DisplayLayout.ValueLists.Add("PremiumType")
        End If

        If EnterpriseCompanyList IsNot Nothing Then
            Dim lst = EnterpriseCompanyList.Where(Function(p) p.record_state <> enuRecordState.Deleted).ToList()
            vl.ValueListItems.Clear()
            vl.ValueListItems.Add("", "==移除公司連結==")
            For Each item In lst.OrderBy(Function(p) p.SortBy).ToList()
                vl.ValueListItems.Add(item.CompanyName, item.CompanyName)
            Next
            grdEmployee.DisplayLayout.Bands(0).Columns("CompanyName").ValueList = vl

            vlD.ValueListItems.Clear()
            vlD.ValueListItems.Add("", "==移除公司連結==")
            For Each item In lst.OrderBy(Function(p) p.SortBy).ToList()
                vlD.ValueListItems.Add(item.CompanyName, item.CompanyName)
            Next

            grdDoctor.DisplayLayout.Bands(0).Columns("CompanyName").ValueList = vlD
        End If

        If IncomeTaxTypeList IsNot Nothing Then
            Dim types2 = New String() {"Type1", "Type2", "Type4"}
            Dim types2D = New String() {"Type1", "Type2", "Type3"}

            'Employee
            v2Employee.ValueListItems.Clear()
            'Doctor
            v2Doctor.ValueListItems.Clear()
            For Each item In IncomeTaxTypeList
                If types2.Contains(item.IncomeTaxType) Then
                    v2Employee.ValueListItems.Add(item.IncomeTaxType, item.Description)
                End If

                If types2D.Contains(item.IncomeTaxType) Then
                    v2Doctor.ValueListItems.Add(item.IncomeTaxType, item.Description)
                End If
            Next

            grdEmployee.DisplayLayout.Bands(0).Columns("IncomeTaxType").ValueList = v2Employee
            grdDoctor.DisplayLayout.Bands(0).Columns("IncomeTaxType").ValueList = v2Doctor
        End If
        v2Employee.ValueListItems.Insert(0, New ValueListItem("", "== 不扣 =="))
        v2Doctor.ValueListItems.Insert(0, New ValueListItem("", "== 不扣 =="))

        If PremiumTypeList IsNot Nothing Then
            Dim types3 = New String() {"Type1", "Type3"}
            Dim types3D = New String() {"Type1", "Type2", "Type3"}

            v3Employee.ValueListItems.Clear()
            v3Doctor.ValueListItems.Clear()
            For Each item In PremiumTypeList
                If types3.Contains(item.PremiumType) Then
                    v3Employee.ValueListItems.Add(item.PremiumType, item.Description)
                End If
                If types3D.Contains(item.PremiumType) Then
                    v3Doctor.ValueListItems.Add(item.PremiumType, item.Description)
                End If
            Next
            grdEmployee.DisplayLayout.Bands(0).Columns("PremiumType").ValueList = v3Employee
            grdDoctor.DisplayLayout.Bands(0).Columns("PremiumType").ValueList = v3Doctor
        End If
        v3Employee.ValueListItems.Insert(0, New ValueListItem("", "== 不扣 =="))
        v3Doctor.ValueListItems.Insert(0, New ValueListItem("", "== 不扣 =="))

    End Sub

    Private Sub grdEmployee_KeyDown(sender As Object, e As KeyEventArgs) Handles grdEmployee.KeyDown
        Select Case e.KeyCode
            Case Keys.Enter
                If grdEmployee.ActiveCell IsNot Nothing AndAlso
                    grdEmployee.ActiveCell.IsInEditMode Then
                    grdEmployee.PerformAction(UltraGridAction.ExitEditMode)
                    IsDataDirty = True
                End If
        End Select
    End Sub

    Private Sub grdEmployee_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdEmployee.AfterCellUpdate
        Dim dc = CType(e.Cell.Row.Tag, empp010)
        dc.RecordState = BaseBeauty.enuRecordState.Modified

        Select Case e.Cell.Column.Key
            Case "CompanyName"
                If e.Cell.Value Is DBNull.Value Then
                    dc.CompanyName = Nothing
                Else
                    dc.CompanyName = e.Cell.Value
                End If

            Case "Salary"
                If e.Cell.Value Is DBNull.Value Then
                    dc.salary = Nothing
                Else
                    dc.salary = e.Cell.Value
                End If

            Case "HealthcarePremium"

                If e.Cell.Value Is DBNull.Value Then
                    dc.HealthcarePremium = Nothing
                Else
                    dc.HealthcarePremium = e.Cell.Value
                End If
            Case "IncomeTaxType"
                If e.Cell.Value Is DBNull.Value Then
                    dc.IncomeTaxType = Nothing
                Else
                    dc.IncomeTaxType = e.Cell.Value
                End If
            Case "PremiumType"
                If e.Cell.Value Is DBNull.Value Then
                    dc.PremiumType = Nothing
                Else
                    dc.PremiumType = e.Cell.Value
                End If
        End Select
        IsDataDirty = True

    End Sub

    Private Sub grdCompany_KeyDown(sender As Object, e As KeyEventArgs) Handles grdCompany.KeyDown
        Select Case e.KeyCode
            Case Keys.Enter
                If grdCompany.ActiveCell IsNot Nothing AndAlso
                            grdCompany.ActiveCell.IsInEditMode Then
                    grdCompany.PerformAction(UltraGridAction.ExitEditMode)
                    IsDataDirty = True
                End If
        End Select
    End Sub

    Private Sub grdDoctor_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdDoctor.AfterCellUpdate
        Dim dc = CType(e.Cell.Row.Tag, empp010)
        Dim dr As UltraDataRow = e.Cell.Row.ListObject

        dc.RecordState = BaseBeauty.enuRecordState.Modified

        Select Case e.Cell.Column.Key
            Case "CompanyName"
                If e.Cell.Value Is DBNull.Value Then
                    dc.CompanyName = Nothing
                Else
                    dc.CompanyName = e.Cell.Value
                End If

            Case "IncomeFileRatio"
                If e.Cell.Value Is DBNull.Value Then
                    dc.IncomeFileRatio = Nothing
                Else
                    Dim intVal As Integer = e.Cell.Value
                    dc.IncomeFileRatio = intVal
                    dr.SetCellValue(e.Cell.Column.Key, intVal)
                End If
            Case "BonusRatio"
                If e.Cell.Value Is DBNull.Value Then
                    dc.BonusRatio = Nothing
                Else
                    dc.BonusRatio = e.Cell.Value
                End If
            Case "IncomeTaxWithheldRatio"
                If e.Cell.Value Is DBNull.Value Then
                    dc.IncomeTaxWithheldRatio = Nothing
                Else
                    Dim intVal As Integer = e.Cell.Value
                    dc.IncomeTaxWithheldRatio = intVal
                    dr.SetCellValue(e.Cell.Column.Key, intVal)
                End If
            Case "HealthInsuranceWithheldRatio"
                If e.Cell.Value Is DBNull.Value Then
                    dc.HealthInsuranceWithheldRatio = Nothing
                Else
                    Dim dblVal As Double = e.Cell.Value
                    dblVal = Math.Round(dblVal, 2)
                    dc.HealthInsuranceWithheldRatio = dblVal
                    dr.SetCellValue(e.Cell.Column.Key, dblVal)
                End If
            Case "GuaranteeSalary"
                If e.Cell.Value Is DBNull.Value Then
                    dc.GuaranteeSalary = Nothing
                Else
                    Dim intVal As Integer = e.Cell.Value
                    dc.GuaranteeSalary = intVal
                    dr.SetCellValue(e.Cell.Column.Key, intVal)
                End If

            Case "IncomeTaxType"
                If e.Cell.Value Is DBNull.Value Then
                    dc.IncomeTaxType = Nothing
                Else
                    dc.IncomeTaxType = e.Cell.Value
                End If
            Case "PremiumType"
                If e.Cell.Value Is DBNull.Value Then
                    dc.PremiumType = Nothing
                Else
                    dc.PremiumType = e.Cell.Value
                End If
        End Select
        IsDataDirty = True
    End Sub

    Private Sub grdDoctor_KeyDown(sender As Object, e As KeyEventArgs) Handles grdDoctor.KeyDown
        Select Case e.KeyCode
            Case Keys.Enter
                If grdDoctor.ActiveCell IsNot Nothing AndAlso
                    grdDoctor.ActiveCell.IsInEditMode Then
                    grdDoctor.PerformAction(UltraGridAction.ExitEditMode)
                    IsDataDirty = True
                End If
        End Select
    End Sub

    Private Sub grdDoctor_BeforeCellUpdate(sender As Object, e As BeforeCellUpdateEventArgs) Handles grdDoctor.BeforeCellUpdate

    End Sub

    Private Sub grdDoctor_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles grdDoctor.InitializeLayout
        Dim v2 As ValueList
        Dim v3 As ValueList

        If e.Layout.ValueLists.Exists("IncomeTaxType") Then
            v2 = e.Layout.ValueLists("IncomeTaxType")
        Else
            v2 = e.Layout.ValueLists.Add("IncomeTaxType")
        End If

        If e.Layout.ValueLists.Exists("PremiumType") Then
            v3 = e.Layout.ValueLists("PremiumType")
        Else
            v3 = e.Layout.ValueLists.Add("PremiumType")
        End If

        If IncomeTaxTypeList IsNot Nothing Then
            v2.ValueListItems.Clear()
            Dim types2 As String() = {"Type1", "Type2", "Type3"}
            For Each item In IncomeTaxTypeList
                If types2.Contains(item.IncomeTaxType) Then
                    v2.ValueListItems.Add(item.IncomeTaxType, item.Description)
                End If
            Next
            e.Layout.Bands(0).Columns("IncomeTaxType").ValueList = e.Layout.ValueLists("IncomeTaxType")
        End If
        v2.ValueListItems.Insert(0, New ValueListItem("", "== 不扣 =="))

        If PremiumTypeList IsNot Nothing Then
            v3.ValueListItems.Clear()
            Dim types3 As String() = {"Type1", "Type2", "Type3"}
            For Each item In PremiumTypeList
                If types3.Contains(item.PremiumType) Then
                    v3.ValueListItems.Add(item.PremiumType, item.Description)
                End If
            Next
            e.Layout.Bands(0).Columns("PremiumType").ValueList = e.Layout.ValueLists("PremiumType")
        End If
        v3.ValueListItems.Insert(0, New ValueListItem("", "== 不扣 =="))
    End Sub

    Dim _parsePath As String = ""
    Private Sub btnTaxTablePreview_Click(sender As Object, e As EventArgs) Handles btnTaxTablePreview.Click
        'If Not Emp.Permission("AudTool", Emp.enuPermissionType.enable_insert) Then
        '    MessageBox.Show("目前使用者無[新增資料]權限", "權限控管", MessageBoxButtons.OK)
        '    Exit Sub
        'End If

        If Not bwParsing.IsBusy Then
            Dim dlg As New OpenFileDialog
            dlg.Filter = "Excel(All)|*.xls;*.xlsx|XLS|*.xls|Excel(XLSX)|*.xlsx"
            If dlg.ShowDialog() = System.Windows.Forms.DialogResult.OK Then
                btnSave.Enabled = False
                'dsIncomeTaxTable.Rows.Clear()

                _parsePath = dlg.FileName
                'GetExcelData(_parsePath)

                pb.ShowLoadingBar("讀取檔案中...")
                Dim excel As Application = New Application
                w = excel.Workbooks.Open(_parsePath)

                ' Loop over all sheets.
                If w.Sheets.Count = 0 Then
                    pb.Hide()
                    MessageBox.Show("找不到資料表")
                    Exit Sub
                End If

                If w.Sheets.Count > 1 Then
                    pb.Hide()
                    Dim sheetList As New List(Of LookupString)
                    For i As Integer = 1 To w.Sheets.Count
                        sheetList.Add(New LookupString With {.descr = w.Sheets(i).Name, .code = i})
                    Next
                    Dim frm As New frm選取工作表
                    frm.SheetList = sheetList
                    If frm.ShowDialog(Me) = System.Windows.Forms.DialogResult.Cancel Then
                        Exit Sub
                    End If
                    sheet = w.Sheets(frm.ReturnSheet)
                    hasColumnHeader = frm.hasColumnHeader
                Else
                    sheet = w.Sheets(1)
                End If

                pb.ShowLoadingBar("讀入資料中")
                bwParsing.RunWorkerAsync()
            End If
        End If
    End Sub

    Sub GetExcelData(FilePath As String)
        pb.ShowLoadingBar("讀取檔案中...")
        Try
            Dim excel As Application = New Application
            w = excel.Workbooks.Open(_parsePath)

            ' Loop over all sheets.
            If w.Sheets.Count = 0 Then
                pb.Hide()
                MessageBox.Show("找不到資料表")
                Exit Sub
            End If

            If w.Sheets.Count > 1 Then
                pb.Hide()
                Dim sheetList As New List(Of LookupString)
                For i As Integer = 1 To w.Sheets.Count
                    sheetList.Add(New LookupString With {.descr = w.Sheets(i).Name, .code = i})
                Next
                Dim frm As New frm選取工作表
                frm.SheetList = sheetList
                If frm.ShowDialog(Me) = System.Windows.Forms.DialogResult.Cancel Then
                    Exit Sub
                End If
                sheet = w.Sheets(frm.ReturnSheet)
                hasColumnHeader = frm.hasColumnHeader
            Else
                sheet = w.Sheets(1)
            End If

            pb.ShowLoadingBar("讀入資料中")
            bwParsing.RunWorkerAsync()
        Catch ex As Exception
            pb.Hide()
            MessageBox.Show(ex.Message, "錯誤", MessageBoxButtons.OK)
        End Try

    End Sub

    Private Sub bwParsing_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwParsing.DoWork
        Dim rs As ReturnStatus = ParseData(_parsePath)
        e.Result = rs
    End Sub

    Dim w As Workbook
    Dim sheet As Worksheet


    Private Sub bwParsing_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwParsing.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            LoadIncomeTaxTableGrid()
                            If ImportList.Count > 0 Then
                                btnSave.Enabled = True
                            Else
                                btnSave.Enabled = False
                            End If
                        Else
                            MessageBox.Show(rs.message, "讀檔失敗", MessageBoxButtons.OK)
                            btnSave.Enabled = False
                        End If
                    End Sub)
    End Sub
    Dim ImportList As New List(Of Ent_IncomeTaxTable)
    Sub LoadIncomeTaxTableGrid()
        dsIncomeTaxTable.Rows.Clear()
        dsIncomeTaxTable.Rows.SetCount(ImportList.Count)
        For i As Integer = 0 To ImportList.Count - 1
            Dim gr = grdIncomeTaxTable.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            Dim dc As Ent_IncomeTaxTable = ImportList(i)
            gr.Tag = dc
            dr.Tag = dc

            dr.SetCellValue("IncomeBottom", dc.IncomeBottom)
            dr.SetCellValue("IncomeTop", dc.IncomeTop)
            dr.SetCellValue("Dependent0", dc.Dependent0)
            dr.SetCellValue("Dependent1", dc.Dependent1)
            dr.SetCellValue("Dependent2", dc.Dependent2)
            dr.SetCellValue("Dependent3", dc.Dependent3)
            dr.SetCellValue("Dependent4", dc.Dependent4)
            dr.SetCellValue("Dependent5", dc.Dependent5)
            dr.SetCellValue("Dependent6", dc.Dependent6)
            dr.SetCellValue("Dependent7", dc.Dependent7)
            dr.SetCellValue("Dependent8", dc.Dependent8)
            dr.SetCellValue("Dependent9", dc.Dependent9)
            dr.SetCellValue("Dependent10", dc.Dependent10)
            dr.SetCellValue("Dependent11", dc.Dependent11)

            gr.Update()
        Next

        grdIncomeTaxTable.DisplayLayout.Bands(0).Columns(0).SortIndicator = SortIndicator.Ascending
    End Sub


    Function ParseData(FilePath As String) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Dim svrDate = Factory.ServerDateTime
            Dim taxYear = svrDate.Year
            Dim taxMonth = svrDate.Month
            Dim r As Range = sheet.UsedRange

            ' Load all cells into 2d array.
            Dim array(,) As Object = r.Value(XlRangeValueDataType.xlRangeValueDefault)
            ' Scan the cells.
            If array IsNot Nothing Then
                Dim bound0 As Integer = array.GetUpperBound(0)
                Dim bound1 As Integer = array.GetUpperBound(1)

                Dim reviewFilterImportList = New List(Of ReviewFilterImport)


                Bkey = Guid.NewGuid()
                If ImportList Is Nothing Then
                    ImportList = New List(Of Ent_IncomeTaxTable)
                End If
                ImportList.Clear()
                For j As Integer = 1 To bound0
                    'Col 1-所得範圍
                    Dim s1 As String = array(j, 1) & ""
                    Dim dblVal As Double
                    If String.IsNullOrEmpty(s1) Then
                        Exit For
                    End If

                    If Not s1.Contains("~") Then
                        Continue For
                    End If
                    Dim arrIncomes = s1.Split("~")
                    If arrIncomes.Count <> 2 Then
                        Continue For
                    End If

                    Dim incomeBottom As Integer? = Nothing
                    Dim incomeTop As Integer? = Nothing

                    If Double.TryParse(arrIncomes(0), dblVal) Then
                        incomeBottom = dblVal
                    End If
                    If Double.TryParse(arrIncomes(1), dblVal) Then
                        incomeTop = dblVal
                    End If

                    If Not incomeBottom.HasValue OrElse Not incomeTop.HasValue Then
                        Continue For
                    End If

                    Dim newImport As New Ent_IncomeTaxTable

                    Dim dependent0 As String = ""
                    Dim dependent1 As String = ""
                    Dim dependent2 As String = ""
                    Dim dependent3 As String = ""
                    Dim dependent4 As String = ""
                    Dim dependent5 As String = ""
                    Dim dependent6 As String = ""
                    Dim dependent7 As String = ""
                    Dim dependent8 As String = ""
                    Dim dependent9 As String = ""
                    Dim dependent10 As String = ""
                    Dim dependent11 As String = ""

                    For x As Integer = 1 To bound1
                        s1 = array(j, x) & ""
                        Select Case x
                            Case 2
                                dependent0 = s1
                            Case 3
                                dependent1 = s1
                            Case 4
                                dependent2 = s1
                            Case 5
                                dependent3 = s1
                            Case 6
                                dependent4 = s1
                            Case 7
                                dependent5 = s1
                            Case 8
                                dependent6 = s1
                            Case 9
                                dependent7 = s1
                            Case 10
                                dependent8 = s1
                            Case 11
                                dependent9 = s1
                            Case 12
                                dependent10 = s1
                            Case 13
                                dependent11 = s1
                        End Select
                    Next

                    newImport.Pkey = Guid.NewGuid
                    newImport.TaxYear = taxYear
                    newImport.TaxMonth = taxMonth
                    newImport.UpdateDate = svrDate
                    newImport.UpdateUser = CurrentUser.instance.LoginInfo.emp_name
                    newImport.IncomeBottom = incomeBottom
                    newImport.IncomeTop = incomeTop

                    With newImport
                        If Double.TryParse(dependent0, dblVal) Then
                            .Dependent0 = dblVal
                        End If
                        If Double.TryParse(dependent1, dblVal) Then
                            .Dependent1 = dblVal
                        End If
                        If Double.TryParse(dependent2, dblVal) Then
                            .Dependent2 = dblVal
                        End If
                        If Double.TryParse(dependent3, dblVal) Then
                            .Dependent3 = dblVal
                        End If
                        If Double.TryParse(dependent4, dblVal) Then
                            .Dependent4 = dblVal
                        End If
                        If Double.TryParse(dependent5, dblVal) Then
                            .Dependent5 = dblVal
                        End If
                        If Double.TryParse(dependent6, dblVal) Then
                            .Dependent6 = dblVal
                        End If
                        If Double.TryParse(dependent7, dblVal) Then
                            .Dependent7 = dblVal
                        End If
                        If Double.TryParse(dependent8, dblVal) Then
                            .Dependent8 = dblVal
                        End If
                        If Double.TryParse(dependent9, dblVal) Then
                            .Dependent9 = dblVal
                        End If
                        If Double.TryParse(dependent10, dblVal) Then
                            .Dependent10 = dblVal
                        End If
                        If Double.TryParse(dependent11, dblVal) Then
                            .Dependent11 = dblVal
                        End If
                    End With

                    ImportList.Add(newImport)
                Next

                rs.IsSuccess = True
            End If

            w.Close()
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try

        Return rs
    End Function

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If Not bwUpdateIncomeTaxTable.IsBusy Then
            pb.ShowLoadingBar("儲存所得稅扣繳稅額表...")
            bwUpdateIncomeTaxTable.RunWorkerAsync()
        End If
    End Sub

    Private Sub bwUpdateIncomeTaxTable_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdateIncomeTaxTable.DoWork
        Dim rs = CompGroupFactory.Instance.UpdateIncomeTaxTable(ImportList)
        e.Result = rs
    End Sub

    Private Sub bwUpdateIncomeTaxTable_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUpdateIncomeTaxTable.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            Factory.ShowBalloonTip("所得稅扣繳稅表變更完成")
                        Else
                            MessageBox.Show(rs.message, "變更失敗", MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub

    Private Sub grdIncomeTaxTable_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdIncomeTaxTable.AfterCellUpdate
        Dim dc As Ent_IncomeTaxTable = e.Cell.Row.Tag
        Dim dblVal As Double
        Select Case e.Cell.Column.Key
            Case "IncomeBottom"
                If e.Cell.Value IsNot DBNull.Value Then
                    If Double.TryParse(e.Cell.Value, dblVal) Then
                        dc.IncomeBottom = dblVal
                    Else
                        dc.IncomeBottom = Nothing
                    End If

                Else
                    dc.IncomeBottom = Nothing
                End If
            Case "IncomeTop"
                If e.Cell.Value IsNot DBNull.Value Then
                    If Double.TryParse(e.Cell.Value, dblVal) Then
                        dc.IncomeTop = dblVal
                    Else
                        dc.IncomeTop = Nothing
                    End If
                Else
                    dc.IncomeTop = Nothing
                End If
            Case "Dependent0"
                If e.Cell.Value IsNot DBNull.Value Then
                    If Double.TryParse(e.Cell.Value, dblVal) Then
                        dc.Dependent0 = dblVal
                    Else
                        dc.Dependent0 = Nothing
                    End If
                Else
                    dc.Dependent0 = Nothing
                End If
            Case "Dependent1"
                If e.Cell.Value IsNot DBNull.Value Then
                    If Double.TryParse(e.Cell.Value, dblVal) Then
                        dc.Dependent1 = dblVal
                    Else
                        dc.Dependent1 = Nothing
                    End If
                Else
                    dc.Dependent1 = Nothing
                End If
            Case "Dependent2"
                If e.Cell.Value IsNot DBNull.Value Then
                    If Double.TryParse(e.Cell.Value, dblVal) Then
                        dc.Dependent2 = dblVal
                    Else
                        dc.Dependent2 = Nothing
                    End If
                Else
                    dc.Dependent2 = Nothing
                End If
            Case "Dependent3"
                If e.Cell.Value IsNot DBNull.Value Then
                    If Double.TryParse(e.Cell.Value, dblVal) Then
                        dc.Dependent3 = dblVal
                    Else
                        dc.Dependent3 = Nothing
                    End If
                Else
                    dc.Dependent3 = Nothing
                End If
            Case "Dependent4"
                If e.Cell.Value IsNot DBNull.Value Then
                    If Double.TryParse(e.Cell.Value, dblVal) Then
                        dc.Dependent4 = dblVal
                    Else
                        dc.Dependent4 = Nothing
                    End If
                Else
                    dc.Dependent4 = Nothing
                End If
            Case "Dependent5"
                If e.Cell.Value IsNot DBNull.Value Then
                    If Double.TryParse(e.Cell.Value, dblVal) Then
                        dc.Dependent5 = dblVal
                    Else
                        dc.Dependent5 = Nothing
                    End If
                Else
                    dc.Dependent5 = Nothing
                End If
            Case "Dependent6"
                If e.Cell.Value IsNot DBNull.Value Then
                    If Double.TryParse(e.Cell.Value, dblVal) Then
                        dc.Dependent6 = dblVal
                    Else
                        dc.Dependent6 = Nothing
                    End If
                Else
                    dc.Dependent6 = Nothing
                End If
            Case "Dependent7"
                If e.Cell.Value IsNot DBNull.Value Then
                    If Double.TryParse(e.Cell.Value, dblVal) Then
                        dc.Dependent7 = dblVal
                    Else
                        dc.Dependent7 = Nothing
                    End If
                Else
                    dc.Dependent7 = Nothing
                End If
            Case "Dependent8"
                If e.Cell.Value IsNot DBNull.Value Then
                    If Double.TryParse(e.Cell.Value, dblVal) Then
                        dc.Dependent8 = dblVal
                    Else
                        dc.Dependent8 = Nothing
                    End If
                Else
                    dc.Dependent8 = Nothing
                End If
            Case "Dependent9"
                If e.Cell.Value IsNot DBNull.Value Then
                    If Double.TryParse(e.Cell.Value, dblVal) Then
                        dc.Dependent9 = dblVal
                    Else
                        dc.Dependent9 = Nothing
                    End If
                Else
                    dc.Dependent9 = Nothing
                End If
            Case "Dependent10"
                If e.Cell.Value IsNot DBNull.Value Then
                    If Double.TryParse(e.Cell.Value, dblVal) Then
                        dc.Dependent10 = dblVal
                    Else
                        dc.Dependent10 = Nothing
                    End If
                Else
                    dc.Dependent10 = Nothing
                End If
            Case "Dependent11"
                If e.Cell.Value IsNot DBNull.Value Then
                    If Double.TryParse(e.Cell.Value, dblVal) Then
                        dc.Dependent11 = dblVal
                    Else
                        dc.Dependent11 = Nothing
                    End If
                Else
                    dc.Dependent11 = Nothing
                End If
        End Select
        btnSave.Enabled = True
    End Sub

    Private Sub grdIncomeTaxTable_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles grdIncomeTaxTable.BeforeRowsDeleted
        e.DisplayPromptMsg = False
        If e.Rows.Count > 0 Then
            Dim dc As Ent_IncomeTaxTable = e.Rows(0).Tag
            ImportList.Remove(dc)
        End If
    End Sub

    Private Sub grdIncomeTaxTable_AfterRowsDeleted(sender As Object, e As EventArgs) Handles grdIncomeTaxTable.AfterRowsDeleted
        btnSave.Enabled = True
    End Sub

    Private Sub Splitter1_Click(sender As Object, e As EventArgs) Handles Splitter1.Click
        pnlRightDescription.Visible = Not pnlRightDescription.Visible
    End Sub

    Private Sub btnAddRatioMonth_Click(sender As Object, e As EventArgs) Handles btnAddRatioMonth.Click
        Dim svrDate = Factory.ServerDateTime
        Dim yr = svrDate.Year
        Dim mon = svrDate.Month

        Dim dc = CompanyGroupSettings(0)
        Dim IncomeTaxWithheldRatio = dc.IncomeTaxWithheldRatio
        Dim HealthcareAmendmentRatio = dc.HealthcareAmendmentRatio

        Dim newInst As New CompanyGroupSetting
        newInst.Pkey = Guid.NewGuid
        newInst.ReportYear = yr
        newInst.ReportMonth = mon
        newInst.IncomeTaxWithheldRatio = IncomeTaxWithheldRatio
        newInst.HealthcareAmendmentRatio = HealthcareAmendmentRatio
        newInst.RecordState = BaseBeauty.enuRecordState.Inserted

        CompanyGroupSettings.Insert(0, newInst)

        Dim dr = dsCompanyGroupSetting.Rows.Insert(0, False)

        dr.Tag = newInst
        dr.SetCellValue("ReportYear", newInst.ReportYear)
        dr.SetCellValue("ReportMonth", newInst.ReportMonth)
        dr.SetCellValue("IncomeTaxWithheldRatio", newInst.IncomeTaxWithheldRatio)
        dr.SetCellValue("HealthcareAmendmentRatio", newInst.HealthcareAmendmentRatio)
        grdRatioMonth.Update()

        'grdRatioMonth.Update()
        grdRatioMonth.DisplayLayout.Bands(0).Columns(0).SortIndicator = SortIndicator.Descending
        grdRatioMonth.Rows(0).Tag = newInst
        btnAddRatioMonth.Enabled = False
        btnSaveRatio.Enabled = True
    End Sub

    Private Sub grdRatioMonth_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdRatioMonth.AfterCellUpdate
        Dim dc As CompanyGroupSetting = e.Cell.Row.Tag
        Select Case e.Cell.Column.Key
            Case "HealthcareAmendmentRatio"
                dc.HealthcareAmendmentRatio = e.Cell.Value
                dc.RecordState = BaseBeauty.enuRecordState.Modified
                btnSaveRatio.Enabled = True
            Case "IncomeTaxWithheldRatio"
                dc.IncomeTaxWithheldRatio = e.Cell.Value
                dc.RecordState = BaseBeauty.enuRecordState.Modified
                btnSaveRatio.Enabled = True
        End Select
    End Sub

    Private Sub btnSaveRatio_Click(sender As Object, e As EventArgs) Handles btnSaveRatio.Click
        If Not bwUpdateRatio.IsBusy Then
            bwUpdateRatio.RunWorkerAsync()
            pb.ShowLoadingBar("儲存更新中...")
        End If
    End Sub

    Private Sub bwUpdateRatio_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdateRatio.DoWork
        Dim rs = CompGroupFactory.Instance.UpdateGroupSettings(CompanyGroupSettings)
        e.Result = rs
    End Sub

    Private Sub bwUpdateRatio_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUpdateRatio.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            btnSaveRatio.Enabled = False
                            Factory.ShowBalloonTip("儲存完成")
                        Else
                            MessageBox.Show(rs.message, "Error", MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub
End Class