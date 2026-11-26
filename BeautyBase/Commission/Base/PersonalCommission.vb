Imports BeautyBase.Commission
Imports BeautyBase
Imports BeautyDAL

Namespace Commission.Base

    Public Class PersonalCommission
#Region "Properties"

        Private _transferCommissionList As List(Of sp_getComm_TransferBonus_v1Result)
        Public Property transferCommissionList() As List(Of sp_getComm_TransferBonus_v1Result)
            Get
                Return _transferCommissionList
            End Get
            Set(ByVal value As List(Of sp_getComm_TransferBonus_v1Result))
                _transferCommissionList = value
            End Set
        End Property

        Private _SummTransferList As List(Of sp_getComm_SummTransferResult)
        Public Property SummTransferList() As List(Of sp_getComm_SummTransferResult)
            Get
                Return _SummTransferList
            End Get
            Set(ByVal value As List(Of sp_getComm_SummTransferResult))
                _SummTransferList = value
            End Set
        End Property

        Private _saleCommissionList As List(Of sp_getComm_SaleBonus_v1Result)
        Public Property saleCommissionList() As List(Of sp_getComm_SaleBonus_v1Result)
            Get
                Return _saleCommissionList
            End Get
            Set(ByVal value As List(Of sp_getComm_SaleBonus_v1Result))
                _saleCommissionList = value
            End Set
        End Property

        Public Property saleCommissionList_v2 As List(Of sp_getComm_SaleBonus_v2Result)

        Public Property AnesthesiaCostList As List(Of sp_GetCommAnesthesiaCostResult)

        Public Property PractitionerServiceList As List(Of sp_Stat_PractitionerServiceResult)

        Private _OperationAdjustAmounts As List(Of comm_operation_adjust_amount)
        Public Property OperationAdjustAmounts() As List(Of comm_operation_adjust_amount)
            Get
                Return _OperationAdjustAmounts
            End Get
            Set(ByVal value As List(Of comm_operation_adjust_amount))
                _OperationAdjustAmounts = value
            End Set
        End Property

        Private _SaleBonusConfigs As List(Of comm_sale_bonus_config)
        Public Property SaleBonusConfigs() As List(Of comm_sale_bonus_config)
            Get
                Return _SaleBonusConfigs
            End Get
            Set(ByVal value As List(Of comm_sale_bonus_config))
                _SaleBonusConfigs = value
            End Set
        End Property

        Private _cashCommissionList As List(Of sp_getComm_CashBonusResult)
        Private Property cashCommissionList() As List(Of sp_getComm_CashBonusResult)
            Get
                Return _cashCommissionList
            End Get
            Set(ByVal value As List(Of sp_getComm_CashBonusResult))
                _cashCommissionList = value
            End Set
        End Property

        Private _SummCashList As List(Of sp_getComm_SummCashResult)
        Private Property SummCashList() As List(Of sp_getComm_SummCashResult)
            Get
                Return _SummCashList
            End Get
            Set(ByVal value As List(Of sp_getComm_SummCashResult))
                _SummCashList = value
            End Set
        End Property

        Private _criticalItem1List As List(Of sp_getComm_CriticalItemsResult)
        Private Property criticalItem_1List() As List(Of sp_getComm_CriticalItemsResult)
            Get
                Return _criticalItem1List
            End Get
            Set(ByVal value As List(Of sp_getComm_CriticalItemsResult))
                _criticalItem1List = value
            End Set
        End Property

        Private _criticalItem2List As List(Of sp_getComm_CriticalItemsResult)
        Private Property criticalItem_2List() As List(Of sp_getComm_CriticalItemsResult)
            Get
                Return _criticalItem2List
            End Get
            Set(ByVal value As List(Of sp_getComm_CriticalItemsResult))
                _criticalItem2List = value
            End Set
        End Property

        Private _SummcriticalItem1List As List(Of sp_getComm_SummCriticalItemsResult)
        Private Property SummCriticalItem_1List() As List(Of sp_getComm_SummCriticalItemsResult)
            Get
                Return _SummcriticalItem1List
            End Get
            Set(ByVal value As List(Of sp_getComm_SummCriticalItemsResult))
                _SummcriticalItem1List = value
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
        Private _SummTransferOrderList As List(Of comm_transfer_order)
        Public Property SummTransferOrderList() As List(Of comm_transfer_order)
            Get
                Return _SummTransferOrderList
            End Get
            Set(ByVal value As List(Of comm_transfer_order))
                _SummTransferOrderList = value
            End Set
        End Property

        Private _SummTransferMonth As comm_transfer_month
        Public Property SummTransferMonth() As comm_transfer_month
            Get
                Return _SummTransferMonth
            End Get
            Set(ByVal value As comm_transfer_month)
                _SummTransferMonth = value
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

        Public Property ReferralBonusList As List(Of sp_GetReferralBonusListResult)

        Public Property ReferralComplaintList As List(Of sp_GetReferralComplaintListResult)

        Public Property CommSharedBonusList As List(Of comm_SharedBonus)

        Public Property RecordItemList As List(Of sp_GetRecordItemsResult)

        Private _SummSaleList As List(Of sp_getComm_SummSaleResult)
        Public Property SummSaleList() As List(Of sp_getComm_SummSaleResult)
            Get
                Return _SummSaleList
            End Get
            Set(ByVal value As List(Of sp_getComm_SummSaleResult))
                _SummSaleList = value
            End Set
        End Property

        Public Property SummSaleWeightsList() As List(Of sp_getComm_SummSaleWResult)

        Private _ClinicMembers As List(Of comm_group_special_member)
        Public Property ClinicMembers() As List(Of comm_group_special_member)
            Get
                Return _ClinicMembers
            End Get
            Set(ByVal value As List(Of comm_group_special_member))
                _ClinicMembers = value
            End Set
        End Property

        Public Property EventCompletedRates As List(Of comm_EventCompleted)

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

        Private _SummcriticalItem2List As List(Of sp_getComm_SummCriticalItemsResult)
        Private Property SummCriticalItem_2List() As List(Of sp_getComm_SummCriticalItemsResult)
            Get
                Return _SummcriticalItem2List
            End Get
            Set(ByVal value As List(Of sp_getComm_SummCriticalItemsResult))
                _SummcriticalItem2List = value
            End Set
        End Property

        Private _operateCommissionList As OperateBonusFactory
        Public Property operateCommission() As OperateBonusFactory
            Get
                Return _operateCommissionList
            End Get
            Set(ByVal value As OperateBonusFactory)
                _operateCommissionList = value
            End Set
        End Property

        Private _emp_id As String
        Public Property emp_id() As String
            Get
                Return _emp_id
            End Get
            Set(ByVal value As String)
                _emp_id = value
            End Set
        End Property
        Private _emp_name As String
        Public Property emp_name() As String
            Get
                Return _emp_name
            End Get
            Set(ByVal value As String)
                _emp_name = value
            End Set
        End Property

        Private _empInfo As BeautyDAL.empp010
        Public Property EmpInfo() As BeautyDAL.empp010
            Get
                Return _empInfo
            End Get
            Set(ByVal value As BeautyDAL.empp010)
                _empInfo = value
            End Set
        End Property

        Private _calcFactory As Commission.Base.BaseCalcFactory
        Public Property CalcFactory() As Commission.Base.BaseCalcFactory
            Get
                Return _calcFactory
            End Get
            Set(ByVal value As Commission.Base.BaseCalcFactory)
                _calcFactory = value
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

        Public Property ByPass As Boolean = False

        Private _comm_month As Integer
        Public Property comm_month() As Integer
            Get
                Return _comm_month
            End Get
            Set(ByVal value As Integer)
                _comm_month = value
            End Set
        End Property

        Function GetTest() As String
            Return CalcFactory.GetTest
        End Function

        Public Property IsTrial As Boolean
#End Region

        Sub New(ByVal eid As String, ByVal yr As Integer, ByVal mn As Integer, bolTrial As Boolean)
            emp_id = eid
            comm_year = yr
            comm_month = mn
            IsTrial = bolTrial
            ByPass = bolTrial

            EmpInfo = Emp.GetEmpByEmpID(emp_id)
            emp_name = EmpInfo.emp_name

            Select Case SysInfo.StoreLocation
                Case SysInfo.enuStoreLocation.Taipei
                    CalcFactory = New Taipei.CalcFactory
                Case SysInfo.enuStoreLocation.Tainan
                    CalcFactory = New Tainan.CalcFactory
                Case SysInfo.enuStoreLocation.Kaohsiung
                    CalcFactory = New Kaohsiung.CalcFactory()
                Case Else
                    CalcFactory = New Base.BaseCalcFactory
            End Select
        End Sub

        Sub New(ByVal yr As Integer, ByVal mn As Integer, Optional byPass As Boolean = False)
            comm_year = yr
            comm_month = mn
            Me.ByPass = byPass
            Me.IsTrial = byPass

            EmpInfo = Emp.GetEmpByEmpID(emp_id)
            Select Case SysInfo.StoreLocation
                Case SysInfo.enuStoreLocation.Taipei
                    CalcFactory = New Taipei.CalcFactory
                Case SysInfo.enuStoreLocation.Tainan
                    CalcFactory = New Tainan.CalcFactory
                Case SysInfo.enuStoreLocation.Kaohsiung
                    CalcFactory = New Kaohsiung.CalcFactory()
                Case Else
                    CalcFactory = New Base.BaseCalcFactory
            End Select
        End Sub

#Region "現金獎金計算"
        Private Sub LoadCashList()
            cashCommissionList = CalcFactory.GetCashList(emp_id, comm_year, comm_month)
        End Sub

        Public Function GetCashCommissionList() As List(Of sp_getComm_CashBonusResult)
            If cashCommissionList Is Nothing Then
                LoadCashList()
            End If
            Return cashCommissionList
        End Function


        Private Sub LoadSummCashList()
            SummCashList = CalcFactory.GetSummCashList(comm_year, comm_month)
        End Sub

        Public Function GetSummCashCommissionList() As List(Of sp_getComm_SummCashResult)
            If SummCashList Is Nothing Then
                LoadCashList()
            End If
            Return SummCashList
        End Function
#End Region

#Region "操作獎金"

        Private Sub LoadOperateList()
            operateCommission = CalcFactory.GetOperateList(emp_id, comm_year, comm_month)
        End Sub

        Public Function GetOperateCommissionList() As OperateBonusFactory
            If operateCommission Is Nothing Then
                LoadOperateList()
            End If
            Return operateCommission
        End Function

#End Region

#Region "轉介獎金"

        Private Sub LoadTransferList()
            transferCommissionList = CalcFactory.GetTransferList(emp_id, comm_year, comm_month)
        End Sub
        Public Function GetTransferList() As List(Of sp_getComm_TransferBonus_v1Result)
            If transferCommissionList Is Nothing Then
                LoadTransferList()
            End If
            Return transferCommissionList
        End Function

        Private Sub LoadSummTransferList()
            SummTransferList = CalcFactory.GetSummTransferList(comm_year, comm_month)
        End Sub
        Public Function GetSummTransferList() As List(Of sp_getComm_SummTransferResult)
            If transferCommissionList Is Nothing Then
                LoadTransferList()
            End If
            Return SummTransferList
        End Function
#End Region

#Region "績效獎金"
        Private Sub LoadSaleList()
            SaleBonusConfigs = CommFactory.GetCommSaleBonusConfigs
            saleCommissionList = CalcFactory.GetSaleList(emp_id, comm_year, comm_month, IsTrial)
        End Sub

        Private Sub LoadSaleList_v2()
            SaleBonusConfigs = CommFactory.GetCommSaleBonusConfigs
            saleCommissionList_v2 = CalcFactory.GetSaleList_v2(emp_id, comm_year, comm_month, IsTrial)
        End Sub

        Private Sub LoadOperationAdjustAmounts()
            OperationAdjustAmounts = CalcFactory.GetOperationAdjustAmounts(emp_id, comm_year, comm_month)
        End Sub
        Public Function GetSaleCommissionList() As List(Of sp_getComm_SaleBonus_v1Result)
            If saleCommissionList Is Nothing Then
                LoadSaleList()
            End If
            Return saleCommissionList
        End Function

        Public Function GetSaleCommissionList_v2() As List(Of sp_getComm_SaleBonus_v2Result)
            If saleCommissionList_v2 Is Nothing Then
                LoadSaleList_v2()
            End If
            Return saleCommissionList_v2
        End Function

        Public Function GetAnesthesiaCostList() As List(Of sp_GetCommAnesthesiaCostResult)
            If AnesthesiaCostList Is Nothing Then
                LoadAnesthesiaCostList()
            End If
            Return AnesthesiaCostList
        End Function

        Private Sub LoadAnesthesiaCostList()
            AnesthesiaCostList = CalcFactory.GetAnesthesiaCost(comm_year, comm_month)
        End Sub

        Sub LoadPractitionerService()
            PractitionerServiceList = CalcFactory.GetPractitionerServices(comm_year, comm_month)
        End Sub

        Public Function GetOperationAdjustAmounts() As List(Of comm_operation_adjust_amount)
            If OperationAdjustAmounts Is Nothing Then
                LoadOperationAdjustAmounts()
            End If
            Return OperationAdjustAmounts
        End Function
#End Region

#Region "重要銷售項目一"

        Private Sub LoadCriticalItemList(item_no As Integer)
            Select Case item_no
                Case 1
                    criticalItem_1List = CalcFactory.GetCriticalItemList(item_no, emp_id, comm_year, comm_month)
                Case 2
                    criticalItem_2List = CalcFactory.GetCriticalItemList(item_no, emp_id, comm_year, comm_month)
            End Select

        End Sub

        Public Function GetCriticalItem1List(item_no As Integer) As List(Of sp_getComm_CriticalItemsResult)
            Dim retval As List(Of sp_getComm_CriticalItemsResult) = Nothing
            Select Case item_no
                Case 1
                    If criticalItem_1List Is Nothing Then
                        LoadCriticalItemList(item_no)
                    End If
                    retval = criticalItem_1List
                Case 2
                    If criticalItem_2List Is Nothing Then
                        LoadCriticalItemList(item_no)
                    End If
                    retval = criticalItem_2List
            End Select
            Return retval
        End Function
#End Region

#Region "基本設定"
        Private Sub LoadConfigList()
            ConfigList = CommFactory.GetCommConfigs
        End Sub
        Private Sub LoadBonusConfigList()
            BonusConfigList = CommFactory.GetCommBonusConfigs
        End Sub

        Public Function GetConfigList() As List(Of comm_config)
            If ConfigList Is Nothing Then
                LoadConfigList()
            End If
            Return ConfigList
        End Function

        Public Function GetBonusConfigList() As List(Of comm_sale_bonus_config)
            If BonusConfigList Is Nothing Then
                LoadBonusConfigList()
            End If
            Return BonusConfigList
        End Function
#End Region

#Region "業績總表"
        Private Sub LoadSummSaleList()
            SummSaleList = CalcFactory.GetSummSaleList(comm_year, comm_month, ByPass)
        End Sub

        Private Sub LoadSummSaleWeightsList()
            SummSaleWeightsList = CalcFactory.GetSummSaleWeightsList(comm_year, comm_month, ByPass)
        End Sub

        Private Sub LoadSummAnesthesiaCost()
            AnesthesiaCostList = CalcFactory.GetAnesthesiaCost(comm_year, comm_month)
        End Sub

        Private Sub LoadClinicMembers()
            ClinicMembers = CommFactory.GetClinicMembers()
        End Sub

        Private Sub LoadEventCompletedRates()
            EventCompletedRates = CommFactory.GetEventCompletedRates(comm_year, comm_month)
        End Sub

        Private Sub LoadTransferOrders()
            TransferOrders = CommFactory.GetTransferOrders(comm_year, comm_month)
        End Sub

        Private Sub LoadOperationAdjustAmount()
            OperationAdjustAmount = CommFactory.GetOperationAdjustAmount(comm_year, comm_month)
        End Sub

        Private _ManagerBonusList As List(Of comm_group_manager)
        Public Property ManagerBonusList() As List(Of comm_group_manager)
            Get
                Return _ManagerBonusList
            End Get
            Set(ByVal value As List(Of comm_group_manager))
                _ManagerBonusList = value
            End Set
        End Property
        Private Sub LoadManagerBonusList()
            ManagerBonusList = CommFactory.GetManagerBonusList()
        End Sub
        Private _GroupMembers As List(Of comm_group_member)
        Public Property GroupMembers() As List(Of comm_group_member)
            Get
                Return _GroupMembers
            End Get
            Set(ByVal value As List(Of comm_group_member))
                _GroupMembers = value
            End Set
        End Property
        Private Sub LoadGroupMembers()
            GroupMembers = CommFactory.GetCommGroupMembers
        End Sub

        Private _GroupRatios As List(Of comm_group_number_ratio)
        Public Property GroupRatios() As List(Of comm_group_number_ratio)
            Get
                Return _GroupRatios
            End Get
            Set(ByVal value As List(Of comm_group_number_ratio))
                _GroupRatios = value
            End Set
        End Property
        Private Sub LoadGroupRatios()
            GroupRatios = CommFactory.GetGroupRatios()
        End Sub

        Private _PractitionerRatios As List(Of comm_group_practitioner)
        Public Property PractitionerRatios() As List(Of comm_group_practitioner)
            Get
                Return _PractitionerRatios
            End Get
            Set(ByVal value As List(Of comm_group_practitioner))
                _PractitionerRatios = value
            End Set
        End Property
        Sub LoadPractitionerRatios()
            PractitionerRatios = CommFactory.GetPractitionerRatios
        End Sub

        Private _Groups As List(Of comm_group)
        Public Property Groups() As List(Of comm_group)
            Get
                Return _Groups
            End Get
            Set(ByVal value As List(Of comm_group))
                _Groups = value
            End Set
        End Property
        Sub LoadGroups()
            Groups = CommFactory.GetGroups
        End Sub

        Public Function GetSummSaleList() As List(Of sp_getComm_SummSaleResult)
            If SummSaleList Is Nothing Then
                LoadSummSaleList()
            End If
            Return SummSaleList
        End Function

        Public Function GetSummSaleWeightsList() As List(Of sp_getComm_SummSaleWResult)
            If SummSaleWeightsList Is Nothing Then
                LoadSummSaleWeightsList()
            End If
            Return SummSaleWeightsList
        End Function

        Public Function GetClinicMembers() As List(Of comm_group_special_member)
            If ClinicMembers Is Nothing Then
                LoadClinicMembers()
            End If
            Return ClinicMembers
        End Function

        Public Function GetEventCompletedRates() As List(Of comm_EventCompleted)
            If EventCompletedRates Is Nothing Then
                LoadEventCompletedRates()
            End If
            Return EventCompletedRates
        End Function

        Public Function GetTransferOrders() As List(Of comm_transfer_order)
            If TransferOrders Is Nothing Then
                LoadTransferOrders()
            End If
            Return TransferOrders
        End Function

        Public Function GetOperationAdjustAmount() As List(Of comm_operation_adjust_amount)
            If OperationAdjustAmount Is Nothing Then
                LoadOperationAdjustAmount()
            End If
            Return OperationAdjustAmount
        End Function

        Public Function GetManagerBonusList() As List(Of comm_group_manager)
            If ManagerBonusList Is Nothing Then
                LoadManagerBonusList()
            End If
            Return ManagerBonusList
        End Function
        Public Function GetGroupMembers() As List(Of comm_group_member)
            If GroupMembers Is Nothing Then
                LoadGroupMembers()
            End If
            Return GroupMembers
        End Function

        Public Function GetGroupRatios() As List(Of comm_group_number_ratio)
            If GroupRatios Is Nothing Then
                LoadGroupRatios()
            End If
            Return GroupRatios
        End Function

        Public Function GetPractitionerRatios() As List(Of comm_group_practitioner)
            If PractitionerRatios Is Nothing Then
                LoadPractitionerRatios()
            End If
            Return PractitionerRatios
        End Function

        Public Function GetPractitionerServiceList() As List(Of sp_Stat_PractitionerServiceResult)
            If PractitionerServiceList Is Nothing Then
                LoadPractitionerService()
            End If
            Return PractitionerServiceList
        End Function

        Public Function GetGroups() As List(Of comm_group)
            If Groups Is Nothing Then
                LoadGroups()
            End If
            Return Groups
        End Function
#End Region

#Region "轉介修正"
        Private Sub LoadSummTransferAmountList()
            SummTransferAmountList = CalcFactory.GetSummTransferAmountList(comm_year, comm_month)
        End Sub

        Private Sub LoadSummTransferOrderList()
            SummTransferOrderList = CalcFactory.GetSummTransferOrderList(comm_year, comm_month)
        End Sub

        Public Function GetSummTransferAmountList() As List(Of comm_transfer_amount)
            Dim retval As List(Of comm_transfer_amount) = Nothing
            If SummTransferAmountList Is Nothing Then
                LoadSummTransferAmountList()
            End If
            Return SummTransferAmountList
        End Function

        Public Function GetSummTransferOrderList() As List(Of comm_transfer_order)
            Dim retval As List(Of comm_transfer_order) = Nothing
            If SummTransferOrderList Is Nothing Then
                LoadSummTransferOrderList()
            End If
            Return SummTransferOrderList
        End Function


        Private Sub LoadSummTransferMonth()
            SummTransferMonth = CalcFactory.GetSummTransferMonth(comm_year, comm_month)
        End Sub

        Public Function GetSummTransferMonth() As comm_transfer_month
            If SummTransferMonth Is Nothing Then
                LoadSummTransferMonth()
            End If
            Return SummTransferMonth
        End Function


        Private Sub LoadManagerList()
            ManagerList = CommFactory.GetManagerList
        End Sub

        Public Function GetManagerList() As List(Of comm_manager)
            If ManagerList Is Nothing Then
                LoadManagerList()
            End If
            Return ManagerList
        End Function

        Private Sub LoadConsultantList()
            ConsultantList = CommFactory.GetConsultantList
        End Sub

        Private Sub LoadReferralBonusList()
            ReferralBonusList = CommFactory.GetReferralBonusList(comm_year, comm_month)
        End Sub

        Private Sub LoadReferralComplaintList()
            ReferralComplaintList = CommFactory.GetReferralComplaintList(comm_year, comm_month)
        End Sub

        Private Sub LoadCommSharedBonus()
            CommSharedBonusList = CommFactory.GetCommSharedBonusList()
        End Sub

        Private Sub LoadRecordItemList()
            RecordItemList = CommFactory.GetRecordItemList(comm_year, comm_month)
        End Sub

        Public Function GetConsultantList() As List(Of comm_consultant)
            If ConsultantList Is Nothing Then
                LoadConsultantList()
            End If
            Return ConsultantList
        End Function

        Private Sub LoadManagerBonusRate()
            ManagerBonusRate = CommFactory.GetManagerBonusRate
        End Sub
        Dim ManagerBonusRate As comm_config
        Public Function GetManagerBonusRate() As comm_config
            If ManagerBonusRate Is Nothing Then
                LoadManagerBonusRate()
            End If
            Return ManagerBonusRate
        End Function

        Public Function GetReferralBonusList() As List(Of sp_GetReferralBonusListResult)
            If ReferralBonusList Is Nothing Then
                LoadReferralBonusList()
            End If
            Return ReferralBonusList
        End Function

        Public Function GetReferralComplaintList() As List(Of sp_GetReferralComplaintListResult)
            If ReferralComplaintList Is Nothing Then
                LoadReferralComplaintList()
            End If
            Return ReferralComplaintList()
        End Function

        'GetCommSharedBonusList
        Public Function GetCommSharedBonusList() As List(Of comm_SharedBonus)
            If CommSharedBonusList Is Nothing Then
                LoadCommSharedBonus()
            End If
            Return CommSharedBonusList()
        End Function

        Public Function GetRecordItemList() As List(Of sp_GetRecordItemsResult)
            If RecordItemList Is Nothing Then
                LoadRecordItemList()
            End If
            Return RecordItemList()
        End Function
#End Region

#Region "總表重要銷售項目一"

        Private Sub LoadSummCriticalItemList(item_no As Integer)
            Select Case item_no
                Case 1
                    SummCriticalItem_1List = CalcFactory.GetSummCriticalItemList(item_no, comm_year, comm_month)
                Case 2
                    _SummcriticalItem2List = CalcFactory.GetSummCriticalItemList(item_no, comm_year, comm_month)
            End Select

        End Sub

        Public Function GetSummCriticalItem1List(item_no As Integer) As List(Of sp_getComm_SummCriticalItemsResult)
            Dim retval As List(Of sp_getComm_SummCriticalItemsResult) = Nothing
            Select Case item_no
                Case 1
                    If SummCriticalItem_1List Is Nothing Then
                        LoadSummCriticalItemList(item_no)
                    End If
                    retval = SummCriticalItem_1List
                Case 2
                    If SummCriticalItem_2List Is Nothing Then
                        LoadSummCriticalItemList(item_no)
                    End If
                    retval = SummCriticalItem_2List
            End Select
            Return retval
        End Function
#End Region
        Sub LoadCmmission()
            LoadCashList()
            LoadOperateList()
            LoadTransferList()
            LoadSaleList()
            LoadOperationAdjustAmounts()
            LoadCriticalItemList(1)
            LoadCriticalItemList(2)
            LoadAnesthesiaCostList()
        End Sub

        Sub LoadSummReport()
            LoadAnesthesiaCostList()

            LoadSummCriticalItemList(1)
            LoadSummCriticalItemList(2)
            LoadSummTransferMonth()
            LoadSummTransferAmountList()
            LoadSummSaleList()
            LoadClinicMembers()
            LoadTransferOrders()
            LoadOperationAdjustAmount()
            LoadManagerBonusList()
            LoadGroupMembers()
            LoadGroupRatios()
            LoadPractitionerRatios()
            LoadGroups()
            LoadConfigList()
            LoadSummCashList()
            LoadSummTransferList()
            LoadManagerList()
            LoadConsultantList()
            LoadReferralBonusList()

            LoadPractitionerService()
            'sp_Stat_PractitionerService

        End Sub
    End Class


End Namespace