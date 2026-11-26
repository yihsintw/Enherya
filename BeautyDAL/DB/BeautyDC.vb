Imports System.Drawing
Imports System.ComponentModel
Imports System.Data.Linq.Mapping
Imports System.IO
Imports System.ComponentModel.DataAnnotations.Schema

Partial Class ElecDoc
    Inherits BaseBeauty
    Public Property LinkedCount As Integer = 0
End Class

Partial Public Class rssp_VP_OpExecSearchResult
    <NotMapped>
    Public Property LineItem As Integer
End Class

Partial Public Class comm_AnesthCost
    Inherits BaseBeauty
End Class

Partial Public Class sp_CustInfoRetQryResult

    Private _isModified As Boolean = False
    Public Property IsModified() As Boolean
        Get
            Return _isModified
        End Get
        Set(ByVal value As Boolean)
            _isModified = value
        End Set
    End Property

    Private _lineNum As Integer
    Public Property LineNum() As Integer
        Get
            Return _lineNum
        End Get
        Set(ByVal value As Integer)
            _lineNum = value
        End Set
    End Property
End Class

Partial Public Class CompanyGroupPerformance_ov
End Class

Partial Public Class BeautyDCDataContext
End Class


Partial Public Class record_item_prod_ord_item
    Inherits BaseBeauty
End Class

Partial Public Class comm_ratio_weight
    Inherits BaseBeauty
End Class

Partial Public Class sha_ord010
    Inherits BaseBeauty
    Public Property action_name As String
    Public Property DefinedPrice As Integer = 0
    Public Property SalePrice As Integer = 0

    Private _ord_shared_user As String
    Public Property ord_shared_user() As String
        Get
            Return _ord_shared_user
        End Get
        Set(ByVal value As String)
            _ord_shared_user = value
        End Set
    End Property

    Private _date_range As String
    Public Property date_range() As String
        Get
            Return _date_range
        End Get
        Set(ByVal value As String)
            _date_range = value
        End Set
    End Property

    Private _cust_national_id As String
    Public Property cust_national_id() As String
        Get
            Return _cust_national_id
        End Get
        Set(ByVal value As String)
            _cust_national_id = value
        End Set
    End Property

    Private _cust_gender As String
    Public Property cust_gender() As String
        Get
            Return _cust_gender
        End Get
        Set(ByVal value As String)
            _cust_gender = value
        End Set
    End Property

    Private _cust_dob As Date
    Public Property cust_dob() As Date
        Get
            Return _cust_dob
        End Get
        Set(ByVal value As Date)
            _cust_dob = value
        End Set
    End Property

    Private _total_base_price As Integer
    Public Property total_base_price() As Integer
        Get
            Return _total_base_price
        End Get
        Set(ByVal value As Integer)
            _total_base_price = value
        End Set
    End Property

    Private _cust_name As String
    Public Property cust_name() As String
        Get
            Return _cust_name
        End Get
        Set(ByVal value As String)
            _cust_name = value
        End Set
    End Property

    ''' <summary>
    ''' 客戶是否來自小編
    ''' </summary>
    ''' <returns></returns>
    Public Property FromEditor As Boolean?
    ''' <summary>
    ''' 客戶來自小編姓名
    ''' </summary>
    ''' <returns></returns>
    Public Property FromEditorName As String

    Private _create_name As String
    Public Property create_name() As String
        Get
            Return _create_name
        End Get
        Set(ByVal value As String)
            _create_name = value
        End Set
    End Property

    Private _item_count As Integer
    Public Property item_count() As Integer
        Get
            Return _item_count
        End Get
        Set(ByVal value As Integer)
            _item_count = value
        End Set
    End Property

    Private _max_date As Date?
    Public Property max_date() As Date?
        Get
            Return _max_date
        End Get
        Set(ByVal value As Date?)
            _max_date = value
        End Set
    End Property

    Private _min_date As Date?
    Public Property min_date() As Date?
        Get
            Return _min_date
        End Get
        Set(ByVal value As Date?)
            _min_date = value
        End Set
    End Property


    Private _balance As Integer
    Public Property balance() As Integer
        Get
            Return _balance
        End Get
        Set(ByVal value As Integer)
            _balance = value
        End Set
    End Property

    Private _payment As Integer
    Public Property payment() As Integer
        Get
            Return _payment
        End Get
        Set(ByVal value As Integer)
            _payment = value
        End Set
    End Property

    Private _recCash As Integer
    Public Property cash_amount() As Integer
        Get
            Return _recCash
        End Get
        Set(ByVal value As Integer)
            _recCash = value
        End Set
    End Property

    Private _recCredit As Integer
    Public Property credit_amount() As Integer
        Get
            Return _recCredit
        End Get
        Set(ByVal value As Integer)
            _recCredit = value
        End Set
    End Property

    Private _doctors As List(Of empp010)
    Public Property doctors() As List(Of empp010)
        Get
            Return _doctors
        End Get
        Set(ByVal value As List(Of empp010))
            _doctors = value
        End Set
    End Property

    Private _log_types As List(Of String) = New List(Of String)
    Public Property log_types() As List(Of String)
        Get
            Return _log_types
        End Get
        Set(ByVal value As List(Of String))
            _log_types = value
        End Set
    End Property


    Private _latest_payment_date As Object
    Public Property latest_payment_date() As Object
        Get
            Return _latest_payment_date
        End Get
        Set(ByVal value As Object)
            _latest_payment_date = value
        End Set
    End Property
    Private _therapy_status As String
    Public Property therapy_status() As String
        Get
            Return _therapy_status
        End Get
        Set(ByVal value As String)
            _therapy_status = value
        End Set
    End Property

    Private _record_status As String
    Public Property record_status() As String
        Get
            Return _record_status
        End Get
        Set(ByVal value As String)
            _record_status = value
        End Set
    End Property

    Private _shared_payment As Integer
    Public Property shared_payment() As Integer
        Get
            Return _shared_payment
        End Get
        Set(ByVal value As Integer)
            _shared_payment = value
        End Set
    End Property

    Public Property CustCreateDate As Date?
End Class

Partial Public Class CustomerServicePlan
    Inherits BaseBeauty
    Public ReadOnly Property ServiceDateTimeEnd As Date
        Get
            Return ServiceDateTime.AddMinutes(30)
        End Get
    End Property

End Class

Partial Public Class CompanyGroupOperation_ov
    Inherits BaseBeauty
    Public Property AdjGuaranteeSalary As Integer
    Public Property GuaranteeSalary As Integer?
    Public Property Referral As Integer
    Public Property PreTaxAdjust As Integer
    Public Property PaidClinicFee As Integer
    ''' <summary>
    ''' 應發小計
    ''' </summary>
    ''' <returns></returns>
    Public Property Balance As Integer
    Public Property SalaryFileRatio As Double
    Public Property SalaryFileAmount As Integer
    Public Property IncomeTax As Integer
    Public Property HealthcareInsuranceAmendment As Integer
    Public Property HealthInsuranceWithheldRatio As Double
    Public Property PostTaxAdjust As Integer
    ''' <summary>
    ''' 應扣小計
    ''' </summary>
    ''' <returns></returns>
    Public Property Deductible As Integer
    ''' <summary>
    ''' 銀行匯入金額
    ''' </summary>
    ''' <returns></returns>
    Public Property BankDeposit As Integer
End Class

Partial Public Class CompanyGroupKeepDescription_ov
    Inherits BaseBeauty
End Class

Partial Public Class CompanyGroupKeep_ov
    Inherits BaseBeauty
End Class

Partial Public Class CompanyGroupDoctorBonusKeeps_ov
    Inherits BaseBeauty
End Class



Partial Public Class CompanyGroupSetting
    Inherits BaseBeauty
End Class

Partial Public Class sp_GetRecordItemsResult

End Class
Partial Public Class comm_SharedBonus
    Inherits BaseBeauty
End Class

Partial Public Class comm_EventCompleted
    Inherits BaseBeauty
End Class

Partial Public Class comm_DoctorActualExpense
    Inherits BaseBeauty
End Class

Partial Public Class comm_DoctorBaseCost
    Inherits BaseBeauty
End Class

Partial Public Class CompanyGroupReportLock
    Private Sub OnCreated()
        pkey = Guid.NewGuid
    End Sub
End Class

Partial Public Class CompanySummaryReportLock
    Inherits BaseBeauty

    Private Sub OnCreated()
        pkey = Guid.NewGuid
    End Sub
    Public Property CompanyID As Integer
End Class

Partial Public Class OrderTransferSheet
    Inherits BaseBeauty

    Public Property Status As String

End Class

Partial Public Class CompanyGroupKeep
    Inherits BaseBeauty

End Class

Partial Public Class sp_GetCompanyGroupMengXingResult
    Public Property Balance As Integer
End Class
Partial Public Class CompanyGroupKeepDescription
    Inherits BaseBeauty

End Class

Partial Public Class CompanyGroupOperation
    Inherits BaseBeauty

    Public Property AdjGuaranteeSalary As Integer
    Public Property GuaranteeSalary As Integer?
    Public Property Referral As Integer
    Public Property PreTaxAdjust As Integer
    Public Property PaidClinicFee As Integer
    ''' <summary>
    ''' 應發小計
    ''' </summary>
    ''' <returns></returns>
    Public Property Balance As Integer
    Public Property SalaryFileRatio As Double
    Public Property SalaryFileAmount As Integer
    Public Property IncomeTax As Integer
    Public Property HealthcareInsuranceAmendment As Integer
    Public Property HealthInsuranceWithheldRatio As Double
    Public Property PostTaxAdjust As Integer
    ''' <summary>
    ''' 應扣小計
    ''' </summary>
    ''' <returns></returns>
    Public Property Deductible As Integer
    ''' <summary>
    ''' 銀行匯入金額
    ''' </summary>
    ''' <returns></returns>
    Public Property BankDeposit As Integer
End Class

Partial Public Class CompanyGroupDoctorBonusKeep
    Inherits BaseBeauty
End Class

Partial Public Class EntCompany
    Inherits BaseBusiness

End Class

Partial Public Class comm_NurseBoard
    Inherits BaseBusiness

    Public Property TotalBoardMonths As Integer
End Class

''' <summary>
''' 配客業績統計
''' </summary>
Public Class CustomerDistSaleStat
    ''' <summary>
    ''' 分析類型
    ''' 1=小編
    ''' 2=療程項目
    ''' </summary>
    ''' <returns></returns>
    Public Property StatType As String
    ''' <summary>
    ''' 分析項目
    ''' 1. 依小編
    ''' 2. 依療型項目
    ''' </summary>
    ''' <returns></returns>
    Public Property ItemName As String
    ''' <summary>
    ''' 詢問數
    ''' </summary>
    ''' <returns></returns>
    Public Property InqueryNumber As Integer
    ''' <summary>
    ''' 配客數
    ''' </summary>
    ''' <returns></returns>
    Public Property DistributeNumber As Integer
    ''' <summary>
    ''' 配客率 = 配客數/詢問數
    ''' </summary>
    ''' <returns></returns>
    Public Property DistributePerc As Double
    ''' <summary>
    ''' 到店人數
    ''' </summary>
    ''' <returns></returns>
    Public Property RegisterNumber As Integer
    ''' <summary>
    ''' 到店率 = 到店數/配客數
    ''' </summary>
    ''' <returns></returns>
    Public Property RegisterPerc As Double
    ''' <summary>
    ''' 成交數(有訂單的客戶)
    ''' </summary>
    ''' <returns></returns>
    Public Property SuccessNumber As Integer
    ''' <summary>
    ''' 成交率 = 成交數 / 到店數
    ''' </summary>
    ''' <returns></returns>
    Public Property SuccessPerc As Double
    ''' <summary>
    ''' 有成交的訂單總金額
    ''' </summary>
    ''' <returns></returns>
    Public Property SaleAmount As Integer

End Class

Public Class CustomerDistributeStat
    ''' <summary>
    ''' 分析類型
    ''' 1=小編
    ''' 2=療程項目
    ''' </summary>
    ''' <returns></returns>
    Public Property StatType As String
    ''' <summary>
    ''' 分析項目
    ''' 1. 依小編
    ''' 2. 依療型項目
    ''' </summary>
    ''' <returns></returns>
    Public Property ItemName As String
    ''' <summary>
    ''' 詢問數
    ''' </summary>
    ''' <returns></returns>
    Public Property InqueryNumber As Integer
    ''' <summary>
    ''' 配客數
    ''' </summary>
    ''' <returns></returns>
    Public Property DistributeNumber As Integer
    ''' <summary>
    ''' 配客率 = 配客數/詢問數
    ''' </summary>
    ''' <returns></returns>
    Public Property DistributePerc As Double
    ''' <summary>
    ''' 到店人數
    ''' </summary>
    ''' <returns></returns>
    Public Property RegisterNumber As Integer
    ''' <summary>
    ''' 到店率 = 到店數/配客數
    ''' </summary>
    ''' <returns></returns>
    Public Property RegisterPerc As Double
    ''' <summary>
    ''' 成交數(有訂單的客戶)
    ''' </summary>
    ''' <returns></returns>
    Public Property SuccessNumber As Integer
    ''' <summary>
    ''' 成交率 = 成交數 / 到店數
    ''' </summary>
    ''' <returns></returns>
    Public Property SuccessPerc As Double
    ''' <summary>
    ''' 有成交的訂單總金額
    ''' </summary>
    ''' <returns></returns>
    Public Property SaleAmount As Integer

End Class
Partial Public Class rssp_VP_NewCustSearchResult
    Public Property EditorName As String
End Class

Partial Public Class CustomerDailyInquerySourceCity
    Inherits BaseBeauty
End Class

Partial Public Class CustomerDailyInquerySourceCountry
    Inherits BaseBeauty
End Class

Partial Public Class CustomerDailyInqueryItem
    Inherits BaseBeauty
End Class

Partial Public Class CustomerDailyInquerySource
    Inherits BaseBeauty
End Class

Partial Public Class CustomerDailyInqueryArea
    Inherits BaseBeauty

End Class

Partial Public Class ord010_ReferralRate
    Inherits BaseBeauty
    Public Property ReferralCount As Integer
End Class

Partial Public Class v_CustomerDistribution
    Public Property CustID As String = ""
    'Public Property EditorName As String = ""
End Class

Partial Public Class CustomerDistribution
    Inherits BaseBeauty
    Public Property CompanyName As String
    Public Property ItemName As String
    Public Property InqueryDate As Date?
    Public Property SourceName As String
    Public Property CustID As String
    Public Property CreateDate As Date?
    Public Property FromEditorName As String
    ''' <summary>
    ''' 是否到店
    ''' </summary>
    ''' <returns></returns>
    Public Property IsRegistered As Boolean = False
    ''' <summary>
    ''' 是否有成交訂單
    ''' </summary>
    ''' <returns></returns>
    Public Property isSuccess As Boolean = False

    Public Property SaleAmount As Integer
End Class

Partial Public Class zzOrd010Payment
    Public Property OrderDate As DateTime
End Class

Partial Public Class sp_DelPaySearchResult
    Public Property IsChecked As Boolean = False
End Class

Partial Public Class ReviewFilter
    Inherits BaseBeauty

    Public Property PayDate As Date?
    Public Property order_num As String
End Class

Partial Public Class AppointmentOnlineEditor
    Inherits BaseBusiness
End Class

Partial Public Class InvBatchItem
    Inherits BaseBeauty
    Public Property ProdName As String
End Class

Partial Public Class sec_devices_app
    Inherits BaseBeauty
End Class

Partial Public Class sec_app
    Inherits BaseBeauty
End Class

Partial Public Class record_exception_item
    Inherits BaseBeauty

    Private _except_descr As String
    Public Property except_descr() As String
        Get
            Return _except_descr
        End Get
        Set(ByVal value As String)
            _except_descr = value
        End Set
    End Property
End Class

Partial Class sp_doctor_Record_OrderItem_TempResult
    Inherits BaseBeauty

    'Public Property record_item_id As Guid

End Class

Partial Class sp_getComm_SummSaleResult
    Private _balance As Integer
    Public Property balance() As Integer
        Get
            Return _balance
        End Get
        Set(ByVal value As Integer)
            _balance = value
        End Set
    End Property

    Private _payment_adj As Integer
    Public Property payment_adj() As Integer
        Get
            Return _payment_adj
        End Get
        Set(ByVal value As Integer)
            _payment_adj = value
        End Set
    End Property
End Class

Partial Class sp_getComm_SummSaleWResult
    Public Property balance() As Integer

    Public Property payment_adj() As Integer

End Class

Partial Class comm_group_practitioner
    Inherits BaseBeauty

    Public ReadOnly Property AmountLevelDisplay() As String
        Get
            Return String.Format("{1} {0}", Me.amount_level.ToString().PadLeft(4, " "), Me.operator)
        End Get

    End Property
    Private _NetPerformance As Integer
    Public Property NetPerformance() As Integer
        Get
            Return _NetPerformance
        End Get
        Set(ByVal value As Integer)
            _NetPerformance = value
        End Set
    End Property

    Private _bonus As Integer
    Public Property bonus() As Integer
        Get
            Return _bonus
        End Get
        Set(ByVal value As Integer)
            _bonus = value
        End Set
    End Property
End Class
Partial Class comm_group_special_member
    Inherits BaseBeauty


End Class

Partial Class comm_group_manager
    Inherits BaseBeauty
    Public ReadOnly Property AmountLevelDisplay() As String
        Get
            Return String.Format("{1} {0}", Me.amount_level.ToString().PadLeft(4, " "), Me.operator)
        End Get
    End Property

    Public ReadOnly Property PresetAmountDisplay() As String
        Get
            Return String.Format("{0} 萬", Me.preset_amount)
        End Get
    End Property

    Private _bonus As Integer
    Public Property bonus() As Integer
        Get
            Return _bonus
        End Get
        Set(ByVal value As Integer)
            _bonus = value
        End Set
    End Property
    Private _amt_aft_ord As Integer
    Public Property amt_aft_ord() As Integer
        Get
            Return _amt_aft_ord
        End Get
        Set(ByVal value As Integer)
            _amt_aft_ord = value
        End Set
    End Property
End Class
Partial Class comm_group_member
    Inherits BaseBeauty
    Private _position As String
    Public Property position() As String
        Get
            Return _position
        End Get
        Set(ByVal value As String)
            _position = value
        End Set
    End Property

End Class

Partial Class comm_group
    Inherits BaseBeauty
End Class

Partial Class comm_group_number_ratio
    Inherits BaseBeauty

    Public ReadOnly Property AmountLevelDisplay() As String
        Get
            Return String.Format("{1} {0}", Me.amount_level.ToString().PadLeft(4, " "), Me.operator)
        End Get

    End Property

    Private _bonus As Integer
    Public Property bonus() As Integer
        Get
            Return _bonus
        End Get
        Set(ByVal value As Integer)
            _bonus = value
        End Set
    End Property

    Private _TotalNetPerf As Integer
    Public Property TotalNetPerf() As Integer
        Get
            Return _TotalNetPerf
        End Get
        Set(ByVal value As Integer)
            _TotalNetPerf = value
        End Set
    End Property
End Class

Partial Class comm_group_number
    Inherits BaseBeauty
    Public ReadOnly Property group_num_display() As String
        Get
            Return String.Format("分 {0} 組", Me.group_num)
        End Get
    End Property
End Class

Partial Class sp_getComm_SummSaleResult
    Private _referral_amount_update As Integer
    Public Property referral_amount_update() As Integer
        Get
            Return _referral_amount_update
        End Get
        Set(ByVal value As Integer)
            _referral_amount_update = value
        End Set
    End Property

End Class

Partial Class sp_getComm_SummSaleWResult
    Private _referral_amount_update As Integer
    Public Property referral_amount_update() As Integer
        Get
            Return _referral_amount_update
        End Get
        Set(ByVal value As Integer)
            _referral_amount_update = value
        End Set
    End Property

End Class

Partial Class sp_doctor_operationResult

    Private _IsModified As Boolean
    Public Property IsModified() As Boolean
        Get
            Return _IsModified
        End Get
        Set(ByVal value As Boolean)
            _IsModified = value
        End Set
    End Property

End Class

Partial Class sys_volume_unit
    Inherits BaseBusiness

    Private _deleted As Boolean
    Public Property deleted() As Boolean
        Get
            Return _deleted
        End Get
        Set(ByVal value As Boolean)
            _deleted = value
        End Set
    End Property
End Class

Partial Class prod_record
    Inherits BaseBeauty
    Private _qty As Integer?
    Public Property qty() As Integer?
        Get
            Return _qty
        End Get
        Set(ByVal value As Integer?)
            _qty = value
        End Set
    End Property
End Class

Partial Class record_item_practitioner_service
    Inherits BaseBeauty

    Private _position As String
    Public Property position() As String
        Get
            Return _position
        End Get
        Set(ByVal value As String)
            _position = value
        End Set
    End Property
End Class

Partial Class record_item_prod
    Inherits BaseBeauty

    Public Property linked_item_count As Integer = 0
End Class

Partial Class record_item_practitioner_service
    Inherits BaseBeauty

End Class

Partial Class practitioner_service
    Inherits BaseBeauty
    Private _qty As Integer?
    Public Property qty() As Integer?
        Get
            Return _qty
        End Get
        Set(ByVal value As Integer?)
            _qty = value
        End Set
    End Property
    Private _position As String
    Public Property position() As String
        Get
            Return _position
        End Get
        Set(ByVal value As String)
            _position = value
        End Set
    End Property
End Class

Partial Class record
    Private _available_use_qty As Double
    Public Property available_use_qty() As Double
        Get
            Return _available_use_qty
        End Get
        Set(ByVal value As Double)
            _available_use_qty = value
        End Set
    End Property
    Private _used_qty As Double
    Public Property used_qty() As Double
        Get
            Return _used_qty
        End Get
        Set(ByVal value As Double)
            _used_qty = value
        End Set
    End Property

End Class

Partial Class record_item_nurse
    Inherits BaseBeauty
End Class

Partial Class record_item_doctor
    Inherits BaseBeauty
End Class
Partial Class record_item_practitioner
    Inherits BaseBeauty

End Class

Partial Class record_item_anesthetist
    Inherits BaseBeauty
End Class

Partial Class record_item
    Inherits BaseBusiness
    Implements INotifyPropertyChanged

End Class

Partial Class heal_unit
    Inherits BaseBusiness

    Private _deleted As Boolean
    Public Property deleted() As Boolean
        Get
            Return _deleted
        End Get
        Set(ByVal value As Boolean)
            _deleted = value
        End Set
    End Property

End Class

Partial Class sys_payment_type
    Private _IsChecked As Boolean
    Public Property IsChecked() As Boolean
        Get
            Return _IsChecked
        End Get
        Set(ByVal value As Boolean)
            _IsChecked = value
        End Set
    End Property
End Class

Partial Class ord_receipt_log
    Inherits BaseBusiness
    Private Sub OnCreated()
        record_state = enuRecordState.None
    End Sub
End Class

Partial Public Class comm_operation_adjust_ratio
    Inherits BaseBusiness
    Private Sub OnCreated()
        Me.record_state = enuRecordState.None
    End Sub

    Private _display_name As String
    Public Property display_name() As String
        Get
            Return _display_name
        End Get
        Set(ByVal value As String)
            _display_name = value
        End Set
    End Property

    Private _last_day As Date?
    Public Property last_day() As Date?
        Get
            If yr.HasValue AndAlso mon.HasValue Then
                Dim first_day As New Date(yr.Value, mon.Value, 1)
                _last_day = first_day.AddMonths(1).AddDays(-1)
            Else
                _last_day = Nothing
            End If
            Return _last_day
        End Get
        Set(ByVal value As Date?)
            _last_day = value
        End Set
    End Property
End Class

Partial Public Class heal_part
    Inherits BaseBeauty

    Private _description As String
    Public Property description() As String
        Get
            Return _description
        End Get
        Set(ByVal value As String)
            _description = value
        End Set
    End Property
    Private _full_name As String
    Public Property full_name() As String
        Get
            Dim part_name As String = Me.item_name
            If String.IsNullOrEmpty(part_name) Then
                part_name = "未設定"
            End If
            If Me.is_deleted Then
                _full_name = String.Format(" - [{0}]{1}", Trim(heal_part_no & ""), Trim(part_name & ""))
            Else
                If Not String.IsNullOrEmpty(heal_part_no) Then
                    _full_name = String.Format("[{0}]{1}", Trim(heal_part_no & ""), Trim(part_name & ""))
                Else
                    _full_name = "全部"
                End If
            End If
            Return _full_name
        End Get
        Set(value As String)
            _full_name = value
        End Set
    End Property

    Private _tag As Object
    Public Property tag() As Object
        Get
            Return _tag
        End Get
        Set(ByVal value As Object)
            _tag = value
        End Set
    End Property

    Private _item_name_wNo As String
    Public Property ItemNamewNo() As String
        Get
            Return _item_name_wNo
        End Get
        Set(ByVal value As String)
            _item_name_wNo = value
        End Set
    End Property
End Class

Partial Class inv_expired
    Inherits BaseBusiness

End Class

Partial Class inv_coord_expired
    Inherits BaseBeauty
End Class

Partial Class rec010_item_expired
    Inherits BaseBeauty

End Class

Partial Class heal_event_combo
    Inherits BaseBusiness

    Private _prevous_qty As Integer?
    Public Property prev_qty() As Integer?
        Get
            Return _prevous_qty
        End Get
        Set(ByVal value As Integer?)
            _prevous_qty = value
        End Set
    End Property

    Private _prev_salecount As Integer?
    Public Property prev_sale_count() As Integer?
        Get
            Return _prev_salecount
        End Get
        Set(ByVal value As Integer?)
            _prev_salecount = value
        End Set
    End Property
End Class

Partial Class comm_consultant
    Inherits BaseBeauty

End Class

Partial Class comm_manager
    Inherits BaseBeauty
End Class

Partial Class comm_transfer_month
    Inherits BaseBeauty

End Class

Partial Class sp_GetUnSharedPaymentResult
    Private _amount_left As Integer
    Public Property amount_left() As Integer
        Get
            Return _amount_left
        End Get
        Set(ByVal value As Integer)
            _amount_left = value
        End Set
    End Property
End Class

Partial Class comm_transfer_amount
    Inherits BaseBeauty

    Private _is_deleted As Boolean = False
    Public Property is_deleted() As Boolean
        Get
            Return _is_deleted
        End Get
        Set(ByVal value As Boolean)
            _is_deleted = value
        End Set
    End Property
End Class

Partial Class sec_users_app
    Private _emp_name As String
    Public Property emp_name() As String
        Get
            Return _emp_name
        End Get
        Set(ByVal value As String)
            _emp_name = value
        End Set
    End Property
    Private _is_deleted As Boolean = False
    Public Property is_deleted() As Boolean
        Get
            Return _is_deleted
        End Get
        Set(ByVal value As Boolean)
            _is_deleted = value
        End Set
    End Property
End Class

Partial Class comm_critical_item_P
    Inherits BaseBeauty

End Class

Partial Class comm_critical_item_H
    Inherits BaseBeauty

End Class

Partial Class comm_permission
    Private _audit_emp_name As String
    Public Property audit_emp_name() As String
        Get
            Return _audit_emp_name
        End Get
        Set(ByVal value As String)
            _audit_emp_name = value
        End Set
    End Property
End Class

Partial Class NewCust_SourceFrom
    Private _deleted As Boolean = False
    Public Property deleted() As Boolean
        Get
            Return _deleted
        End Get
        Set(ByVal value As Boolean)
            _deleted = value
        End Set
    End Property
End Class

Partial Class pos010_item
    Private _rec_qty As Integer?
    Public Property rec_qty() As Integer?
        Get
            Return _rec_qty
        End Get
        Set(ByVal value As Integer?)
            _rec_qty = value
        End Set
    End Property

End Class

Partial Class comm_referral_exception
    Private _emp_name As String
    Public Property emp_name() As String
        Get
            Return _emp_name
        End Get
        Set(ByVal value As String)
            _emp_name = value
        End Set
    End Property
    Private _item_name As String
    Public Property item_name() As String
        Get
            Return _item_name
        End Get
        Set(ByVal value As String)
            _item_name = value
        End Set
    End Property

    Private _create_name As String
    Public Property create_name() As String
        Get
            Return _create_name
        End Get
        Set(ByVal value As String)
            _create_name = value
        End Set
    End Property
End Class

Partial Class comm_anaesth_cost
    Inherits BaseBeauty

End Class

Partial Class rec010_item
    Private _rec_notified As Boolean = False
    Public Property rec_notified() As Boolean
        Get
            Return _rec_notified
        End Get
        Set(ByVal value As Boolean)
            _rec_notified = value
        End Set
    End Property
End Class

Partial Class inv_coord_sheet_item
    Private _ProdName As String
    Public Property ProdName() As String
        Get
            Return _ProdName
        End Get
        Set(ByVal value As String)
            _ProdName = value
        End Set
    End Property
    Private _ProdSpec As String
    Public Property ProdSpec() As String
        Get
            Return _ProdSpec
        End Get
        Set(ByVal value As String)
            _ProdSpec = value
        End Set
    End Property
    Private _ProdUnit As String
    Public Property ProdUnit() As String
        Get
            Return _ProdUnit
        End Get
        Set(ByVal value As String)
            _ProdUnit = value
        End Set
    End Property


End Class

Partial Class inv_coord_sheet
    Private _FromCompanyName As String
    Public Property FromCompanyName() As String
        Get
            Return _FromCompanyName
        End Get
        Set(ByVal value As String)
            _FromCompanyName = value
        End Set
    End Property
    Private _ToCompanyName As String
    Public Property ToCompanyName() As String
        Get
            Return _ToCompanyName
        End Get
        Set(ByVal value As String)
            _ToCompanyName = value
        End Set
    End Property
End Class

Partial Class base_price_config
    Private _prod_sub_cat As String
    Public Property prod_sub_cat() As String
        Get
            Return _prod_sub_cat
        End Get
        Set(ByVal value As String)
            _prod_sub_cat = value
        End Set
    End Property

    Private _pkey_sub_cat As Guid
    Public Property pkey_sub_cat() As Guid
        Get
            Return _pkey_sub_cat
        End Get
        Set(ByVal value As Guid)
            _pkey_sub_cat = value
        End Set
    End Property
    Private _prod_name As String
    Public Property prod_name() As String
        Get
            Return _prod_name
        End Get
        Set(ByVal value As String)
            _prod_name = value
        End Set
    End Property



End Class

Partial Class therapy_body_part
    Implements INotifyPropertyChanged

    Private _IsChecked As Boolean = False
    Public Property IsChecked() As Boolean
        Get
            Return _IsChecked
        End Get
        Set(ByVal value As Boolean)
            _IsChecked = value
        End Set
    End Property

End Class

Partial Class Inv010
    Private _create_name As String
    Public Property create_name() As String
        Get
            Return _create_name
        End Get
        Set(ByVal value As String)
            _create_name = value
        End Set
    End Property

End Class

Partial Class therapy_disfat_cost
    Inherits BaseBusiness

    Private _prod_sub_cat As String
    Public Property prod_sub_cat() As String
        Get
            Return _prod_sub_cat
        End Get
        Set(ByVal value As String)
            _prod_sub_cat = value
        End Set
    End Property

    Private _prod_name As String
    Public Property prod_name() As String
        Get
            Return _prod_name
        End Get
        Set(ByVal value As String)
            _prod_name = value
        End Set
    End Property

End Class

Partial Class prod_sub_category

    Private _root_name As String
    Public Property root_name() As String
        Get
            Return _root_name
        End Get
        Set(ByVal value As String)
            _root_name = value
        End Set
    End Property
End Class

Partial Class therapy_prodcost_cat
    Inherits BaseBusiness

    Private _prod_sub_cat As String
    Public Property prod_sub_cat() As String
        Get
            Return _prod_sub_cat
        End Get
        Set(ByVal value As String)
            _prod_sub_cat = value
        End Set
    End Property

    Private _root_name As String
    Public Property root_name() As String
        Get
            Return _root_name
        End Get
        Set(ByVal value As String)
            _root_name = value
        End Set
    End Property

End Class

Partial Class facility
    Inherits BaseBeauty

    Private _pkey_app As Guid
    Public Property pkey_app() As Guid
        Get
            Return _pkey_app
        End Get
        Set(ByVal value As Guid)
            _pkey_app = value
        End Set
    End Property

    Private _startDateTime As DateTime
    Public Property StartDateTime() As DateTime
        Get
            Return _startDateTime
        End Get
        Set(ByVal value As DateTime)
            _startDateTime = value
        End Set
    End Property

    Private _endDateTime As DateTime
    Public Property EndDateTime() As DateTime
        Get
            Return _endDateTime
        End Get
        Set(ByVal value As DateTime)
            _endDateTime = value
        End Set
    End Property

    Private _create_id As String
    Public Property create_id() As String
        Get
            Return _create_id
        End Get
        Set(ByVal value As String)
            _create_id = value
        End Set
    End Property

    Private _create_name As String
    Public Property create_name() As String
        Get
            Return _create_name
        End Get
        Set(ByVal value As String)
            _create_name = value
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
End Class

Partial Class sys_color

    Private _event_color As Drawing.Color
    Public Property event_color() As Drawing.Color
        Get
            Return _event_color
        End Get
        Set(ByVal value As Drawing.Color)
            _event_color = value
        End Set
    End Property
End Class

Partial Class comm_sale_bonus_config
    Private Sub OnCreated()
        pkey = Guid.NewGuid
    End Sub
End Class

Partial Class customer_nonorder_cat
    Inherits BaseBeauty
    Private Sub OnCreated()
        RecordState = enuRecordState.None
    End Sub

End Class

Partial Class sys_bank
    Inherits BaseBeauty

    Private Sub OnCreated()
        pkey = Guid.NewGuid
        RecordState = enuRecordState.None
    End Sub

    Private _display_name As String
    Public Property display_name() As String
        Get
            Return _display_name
        End Get
        Set(ByVal value As String)
            _display_name = value
        End Set
    End Property
End Class

Partial Class appointment_bb
    Inherits BaseBusiness

    Private _create_name As String
    Public Property create_name() As String
        Get
            Return _create_name
        End Get
        Set(ByVal value As String)
            _create_name = value
        End Set
    End Property

    Private Sub OnCreated()
        pkey = Guid.NewGuid
        record_state = enuRecordState.None
    End Sub
End Class

Partial Class therapy_micro_item
    Inherits BaseBusiness

    Private Sub OnCreated()
        pkey = Guid.NewGuid
        record_state = enuRecordState.None
    End Sub


    Private _doctor_name As String
    Public Property doctor_name() As String
        Get
            Return _doctor_name
        End Get
        Set(ByVal value As String)
            _doctor_name = value
        End Set
    End Property


    Private _operator_name As String
    Public Property operator_name() As String
        Get
            Return _operator_name
        End Get
        Set(ByVal value As String)
            _operator_name = value
        End Set
    End Property

    Private _create_name As String
    Public Property create_name() As String
        Get
            Return _create_name
        End Get
        Set(ByVal value As String)
            _create_name = value
        End Set
    End Property

    Private _log_count As Integer
    Public Property log_count() As Integer
        Get
            Return _log_count
        End Get
        Set(ByVal value As Integer)
            _log_count = value
        End Set
    End Property
End Class

Partial Class customer_image

    Private _cust_name As String
    Public Property cust_name() As String
        Get
            Return _cust_name
        End Get
        Set(ByVal value As String)
            _cust_name = value
        End Set
    End Property

    Private _content_image As Image
    Public Property content_image() As Image
        Get
            Return _content_image
        End Get
        Set(ByVal value As Image)
            _content_image = value
        End Set
    End Property

    Private Sub OnCreated()
        is_model = False
    End Sub
End Class

Partial Class comm_sale_config
    Private Sub OnCreated()
        pkey = Guid.NewGuid
    End Sub
End Class

Partial Class comm_operate_config
    Inherits BaseBusiness

    Private _log_type_name As String
    Public Property log_type_name() As String
        Get
            Return _log_type_name
        End Get
        Set(ByVal value As String)
            _log_type_name = value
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

    Private _position As String
    Public Property position() As String
        Get
            Return _position
        End Get
        Set(ByVal value As String)
            _position = value
        End Set
    End Property

    Private _item_name As String
    Public Property item_name() As String
        Get
            Return _item_name
        End Get
        Set(ByVal value As String)
            _item_name = value
        End Set
    End Property

    Private _heal_no As String
    Public Property heal_no() As String
        Get
            Return _heal_no
        End Get
        Set(ByVal value As String)
            _heal_no = value
        End Set
    End Property
End Class

Partial Class therapy_disfat_meaure

End Class

Partial Class therapy_disfat_assistant

End Class

Partial Class therapy_disfat_log

End Class

Partial Class therapy_disfat
    Private _heal_detail_no As String
    Public Property heal_detail_no() As String
        Get
            Return _heal_detail_no
        End Get
        Set(ByVal value As String)
            _heal_detail_no = value
        End Set
    End Property

    Private _order_num As String
    Public Property order_num() As String
        Get
            Return _order_num
        End Get
        Set(ByVal value As String)
            _order_num = value
        End Set
    End Property


    Private _cust_name As String
    Public Property cust_name() As String
        Get
            Return _cust_name
        End Get
        Set(ByVal value As String)
            _cust_name = value
        End Set
    End Property

    Private _item_full_name As String
    Public Property item_full_name() As String
        Get
            Return _item_full_name
        End Get
        Set(ByVal value As String)
            _item_full_name = value
        End Set
    End Property

    Private _is_closed As Boolean
    Public Property is_closed() As Boolean
        Get
            Return _is_closed
        End Get
        Set(ByVal value As Boolean)
            _is_closed = value
        End Set
    End Property

    Private _closed_emp_id As String
    Public Property closed_emp_id() As String
        Get
            Return _closed_emp_id
        End Get
        Set(ByVal value As String)
            _closed_emp_id = value
        End Set
    End Property

    Private _closed_emp_name As String
    Public Property closed_emp_name() As String
        Get
            Return _closed_emp_name
        End Get
        Set(ByVal value As String)
            _closed_emp_name = value
        End Set
    End Property

    Private _closed_date As Date
    Public Property closed_date() As Date
        Get
            Return _closed_date
        End Get
        Set(ByVal value As Date)
            _closed_date = value
        End Set
    End Property

    Private _log_count As Integer
    Public Property log_count() As Integer
        Get
            Return _log_count
        End Get
        Set(ByVal value As Integer)
            _log_count = value
        End Set
    End Property
End Class

Partial Class therapy_micro_assistant

End Class

Partial Class comm_config

    Private _position As String
    Public Property position() As String
        Get
            Return _position
        End Get
        Set(ByVal value As String)
            _position = value
        End Set
    End Property
End Class

Partial Class therapy_after_comment

    Private _create_name As String
    Public Property create_name() As String
        Get
            Return _create_name
        End Get
        Set(ByVal value As String)
            _create_name = value
        End Set
    End Property
End Class

Partial Class ord010_commission

    Private _emp_name As String
    Public Property emp_name() As String
        Get
            Return _emp_name
        End Get
        Set(ByVal value As String)
            _emp_name = value
        End Set
    End Property

    Private _create_name As String
    Public Property create_name() As String
        Get
            Return _create_name
        End Get
        Set(ByVal value As String)
            _create_name = value
        End Set
    End Property

    Private _position_name As String
    Public Property position_name() As String
        Get
            Return _position_name
        End Get
        Set(ByVal value As String)
            _position_name = value
        End Set
    End Property
End Class

Partial Class therapy_micro_log

End Class

Partial Class therapy_micro_meaure

End Class

Partial Class therapy_micro
    Private _heal_detail_no As String
    Public Property heal_detail_no() As String
        Get
            Return _heal_detail_no
        End Get
        Set(ByVal value As String)
            _heal_detail_no = value
        End Set
    End Property

    Private _order_num As String
    Public Property order_num() As String
        Get
            Return _order_num
        End Get
        Set(ByVal value As String)
            _order_num = value
        End Set
    End Property


    Private _cust_name As String
    Public Property cust_name() As String
        Get
            Return _cust_name
        End Get
        Set(ByVal value As String)
            _cust_name = value
        End Set
    End Property

    Private _item_full_name As String
    Public Property item_full_name() As String
        Get
            Return _item_full_name
        End Get
        Set(ByVal value As String)
            _item_full_name = value
        End Set
    End Property

    Private _is_closed As Boolean
    Public Property is_closed() As Boolean
        Get
            Return _is_closed
        End Get
        Set(ByVal value As Boolean)
            _is_closed = value
        End Set
    End Property

    Private _closed_emp_id As String
    Public Property closed_emp_id() As String
        Get
            Return _closed_emp_id
        End Get
        Set(ByVal value As String)
            _closed_emp_id = value
        End Set
    End Property

    Private _closed_emp_name As String
    Public Property closed_emp_name() As String
        Get
            Return _closed_emp_name
        End Get
        Set(ByVal value As String)
            _closed_emp_name = value
        End Set
    End Property

    Private _closed_date As Date
    Public Property closed_date() As Date
        Get
            Return _closed_date
        End Get
        Set(ByVal value As Date)
            _closed_date = value
        End Set
    End Property

End Class

Partial Class therapy_operate_comment

    Private _create_name As String
    Public Property create_name() As String
        Get
            Return _create_name
        End Get
        Set(ByVal value As String)
            _create_name = value
        End Set
    End Property
End Class

Partial Class therapy_operate
    Private _heal_detail_no As String
    Public Property heal_detail_no() As String
        Get
            Return _heal_detail_no
        End Get
        Set(ByVal value As String)
            _heal_detail_no = value
        End Set
    End Property

    Private _order_num As String
    Public Property order_num() As String
        Get
            Return _order_num
        End Get
        Set(ByVal value As String)
            _order_num = value
        End Set
    End Property


    Private _cust_name As String
    Public Property cust_name() As String
        Get
            Return _cust_name
        End Get
        Set(ByVal value As String)
            _cust_name = value
        End Set
    End Property

    Private _item_full_name As String
    Public Property item_full_name() As String
        Get
            Return _item_full_name
        End Get
        Set(ByVal value As String)
            _item_full_name = value
        End Set
    End Property

    Private _is_closed As Boolean
    Public Property is_closed() As Boolean
        Get
            Return _is_closed
        End Get
        Set(ByVal value As Boolean)
            _is_closed = value
        End Set
    End Property

    Private _closed_emp_id As String
    Public Property closed_emp_id() As String
        Get
            Return _closed_emp_id
        End Get
        Set(ByVal value As String)
            _closed_emp_id = value
        End Set
    End Property

    Private _closed_emp_name As String
    Public Property closed_emp_name() As String
        Get
            Return _closed_emp_name
        End Get
        Set(ByVal value As String)
            _closed_emp_name = value
        End Set
    End Property

    Private _closed_date As Date
    Public Property closed_date() As Date
        Get
            Return _closed_date
        End Get
        Set(ByVal value As Date)
            _closed_date = value
        End Set
    End Property
End Class

Partial Class therapy_operate_log

    Private _doctor_name As String
    Public Property doctor_name() As String
        Get
            Return _doctor_name
        End Get
        Set(ByVal value As String)
            _doctor_name = value
        End Set
    End Property

    Private _nurse_name As String
    Public Property nurse_name() As String
        Get
            Return _nurse_name
        End Get
        Set(ByVal value As String)
            _nurse_name = value
        End Set
    End Property


    Private _operate_class As String
    Public Property operate_class() As String
        Get
            Return _operate_class
        End Get
        Set(ByVal value As String)
            _operate_class = value
        End Set
    End Property

    Private _operate_item_name As String
    Public Property operate_item_name() As String
        Get
            Return _operate_item_name
        End Get
        Set(ByVal value As String)
            _operate_item_name = value
        End Set
    End Property
End Class

Partial Class customer
    Inherits BaseBeauty

    Public Property order_num As String
    Public Property phone As String
    Public Property item_name As String
    Public Property order_count As Integer = 0

    Private _toc_id As Integer?
    Public Property toc_id() As Integer?
        Get
            Return _toc_id
        End Get
        Set(ByVal value As Integer?)
            _toc_id = value
        End Set
    End Property

    Private _sBirthday As String
    Public Property sBirthday() As String
        Get
            Return _sBirthday
        End Get
        Set(ByVal value As String)
            _sBirthday = value
        End Set
    End Property


    Private _last_order As ord010
    Public Property last_order() As ord010
        Get
            Return _last_order
        End Get
        Set(ByVal value As ord010)
            _last_order = value
        End Set
    End Property

    Private _last_order_num As String
    Public Property last_order_num() As String
        Get
            Return _last_order_num
        End Get
        Set(ByVal value As String)
            _last_order_num = value
        End Set
    End Property

    Private _last_order_date As Date?
    Public Property last_order_date() As Date?
        Get
            Return _last_order_date
        End Get
        Set(ByVal value As Date?)
            _last_order_date = value
        End Set
    End Property

    Private _monthlyOrderAmount As Integer
    Public Property monthlyOrderAmount() As Integer
        Get
            Return _monthlyOrderAmount
        End Get
        Set(ByVal value As Integer)
            _monthlyOrderAmount = value
        End Set
    End Property

    Private _monthlyOrderPayment As Integer
    Public Property monthlyOrderPayment() As Integer
        Get
            Return _monthlyOrderPayment
        End Get
        Set(ByVal value As Integer)
            _monthlyOrderPayment = value
        End Set
    End Property

    Private _nonorder_cat As String
    Public Property nonorder_cat() As String
        Get
            Return _nonorder_cat
        End Get
        Set(ByVal value As String)
            _nonorder_cat = value
        End Set
    End Property

    Private _create_name As String
    Public Property create_name() As String
        Get
            Return _create_name
        End Get
        Set(ByVal value As String)
            _create_name = value
        End Set
    End Property

    Public Property OrderList As New List(Of ord010)
    Public Property OrderCount As Integer = 0

    Public Property NewCustomerInqueryDate As Date?
End Class

Partial Class v_prod_sup

    Private _cat_root As String
    Public Property cat_root() As String
        Get
            Return _cat_root
        End Get
        Set(ByVal value As String)
            _cat_root = value
        End Set
    End Property

    Private _cat_sub As String
    Public Property cat_sub() As String
        Get
            Return _cat_sub
        End Get
        Set(ByVal value As String)
            _cat_sub = value
        End Set
    End Property
End Class

Partial Class item_root

    Private _displayName As String
    Public Property displayName() As String
        Get
            Return _displayName
        End Get
        Set(ByVal value As String)
            _displayName = value
        End Set
    End Property


End Class

Partial Class comm_calc
    Private _position As String
    Public Property position() As String
        Get
            Return _position
        End Get
        Set(ByVal value As String)
            _position = value
        End Set
    End Property

    Private _deleted As Boolean = False
    Public Property deleted() As Boolean
        Get
            Return _deleted
        End Get
        Set(ByVal value As Boolean)
            _deleted = value
        End Set
    End Property
End Class

Partial Class ord020_payment

    Private _payment_descr As String
    Public Property payment_descr() As String
        Get
            Return _payment_descr
        End Get
        Set(ByVal value As String)
            _payment_descr = value
        End Set
    End Property

    Private _create_name As String
    Public Property create_name() As String
        Get
            Return _create_name
        End Get
        Set(ByVal value As String)
            _create_name = value
        End Set
    End Property
End Class

Partial Class customer_reason
    Private _deleted As Boolean = False
    Public Property deleted() As Boolean
        Get
            Return _deleted
        End Get
        Set(ByVal value As Boolean)
            _deleted = value
        End Set
    End Property
End Class

Partial Class customer_source
    Private _deleted As Boolean = False
    Public Property deleted() As Boolean
        Get
            Return _deleted
        End Get
        Set(ByVal value As Boolean)
            _deleted = value
        End Set
    End Property
End Class

Partial Class customer_consult
    Private _cust_name As String
    Public Property cust_name() As String
        Get
            Return _cust_name
        End Get
        Set(ByVal value As String)
            _cust_name = value
        End Set
    End Property
End Class

Partial Class company_type

    Private _is_deleted As Boolean = False
    Public Property is_deleted() As Boolean
        Get
            Return _is_deleted
        End Get
        Set(ByVal value As Boolean)
            _is_deleted = value
        End Set
    End Property
End Class

Partial Class sec_positions_app
    Implements INotifyPropertyChanged

    Private _is_deleted As Boolean = False
    Public Property is_deleted() As Boolean
        Get
            Return _is_deleted
        End Get
        Set(ByVal value As Boolean)
            _is_deleted = value
        End Set
    End Property

    Private _pisition As String
    Public Property position() As String
        Get
            Return _pisition
        End Get
        Set(ByVal value As String)
            _pisition = value
        End Set
    End Property
End Class

Partial Class sec_Position

    Private _is_deleted As Boolean = False
    Public Property is_deleted() As Boolean
        Get
            Return _is_deleted
        End Get
        Set(ByVal value As Boolean)
            _is_deleted = value
        End Set
    End Property

    Private _tag As Object
    Public Property tag() As Object
        Get
            Return _tag
        End Get
        Set(ByVal value As Object)
            _tag = value
        End Set
    End Property
End Class

Partial Class customer_category

    Private _next_num As Integer
    Public Property next_num() As Integer
        Get
            Return _next_num
        End Get
        Set(ByVal value As Integer)
            _next_num = value
        End Set
    End Property

    Private _num_length As Integer
    Public Property num_length() As Integer
        Get
            Return _num_length
        End Get
        Set(ByVal value As Integer)
            _num_length = value
        End Set
    End Property

    Private _prefix As String
    Public Property prefix() As String
        Get
            Return _prefix
        End Get
        Set(ByVal value As String)
            _prefix = value
        End Set
    End Property

    Private _num_format As String
    Public Property num_format() As String
        Get
            Return _num_format
        End Get
        Set(ByVal value As String)
            _num_format = value
        End Set
    End Property
End Class

Partial Class ord020
    Public Shared ReadOnly Property ConnStr() As String
        Get
            Return RbdmsConfig.Config.GetItems("clinicConnectionString")
        End Get
    End Property

    Private _update_name As String
    Public Property update_name() As String
        Get
            Return _update_name
        End Get
        Set(ByVal value As String)
            _update_name = value
        End Set
    End Property


    Private _claimStatus As Boolean = False
    Public Property claim_status() As Boolean
        Get
            Return _claimStatus
        End Get
        Set(ByVal value As Boolean)
            _claimStatus = value
        End Set
    End Property

    Private _emp_ocde As String
    Public Property emp_code() As String
        Get
            Return _emp_ocde
        End Get
        Set(ByVal value As String)
            _emp_ocde = value
        End Set
    End Property
End Class

Partial Class ord020_item
    Inherits BaseBeauty

    Private _total_shared_payment As Integer
    Public Property total_shared_payment() As Integer
        Get
            Return _total_shared_payment
        End Get
        Set(ByVal value As Integer)
            _total_shared_payment = value
        End Set
    End Property

    Private _sharing_payment As Integer
    Public Property sharing_payment() As Integer
        Get
            Return _sharing_payment
        End Get
        Set(ByVal value As Integer)
            _sharing_payment = value
        End Set
    End Property

    Private _unit_base_price As Integer
    Public Property unit_base_price() As Integer
        Get
            Return _unit_base_price
        End Get
        Set(ByVal value As Integer)
            _unit_base_price = value
        End Set
    End Property

    Private _img_id As String
    Public Property img_id() As String
        Get
            Return _img_id
        End Get
        Set(ByVal value As String)
            _img_id = value
        End Set
    End Property

    Private _is_deleted As Boolean = False
    Public Property is_deleted() As Boolean
        Get
            Return _is_deleted
        End Get
        Set(ByVal value As Boolean)
            _is_deleted = value
        End Set
    End Property

    Private _cust_name As String
    Public Property cust_name() As String
        Get
            Return _cust_name
        End Get
        Set(ByVal value As String)
            _cust_name = value
        End Set
    End Property

    Private _order_date As Date
    Public Property order_date() As Date
        Get
            Return _order_date
        End Get
        Set(ByVal value As Date)
            _order_date = value
        End Set
    End Property
    Private _sale_type_name As String
    Public Property sale_type_name() As String
        Get
            Return _sale_type_name
        End Get
        Set(ByVal value As String)
            _sale_type_name = value
        End Set
    End Property

    Private _qty_acceptable As Integer
    Public Property qty_acceptable() As Integer
        Get
            Return _qty_acceptable
        End Get
        Set(ByVal value As Integer)
            _qty_acceptable = value
        End Set
    End Property
    Private _qty_claimed As Integer
    Public Property qty_claimed() As Integer
        Get
            Return _qty_claimed
        End Get
        Set(ByVal value As Integer)
            _qty_claimed = value
        End Set
    End Property
    Private _qty_balance As Integer
    Public Property qty_balance() As Integer
        Get
            Return _qty_balance
        End Get
        Set(ByVal value As Integer)
            _qty_balance = value
        End Set
    End Property
    Private _qty_stock As Integer
    Public Property qty_stock() As Integer
        Get
            Return _qty_stock
        End Get
        Set(ByVal value As Integer)
            _qty_stock = value
        End Set
    End Property
    Private _qty_add As Integer
    Public Property qty_add() As Integer
        Get
            Return _qty_add
        End Get
        Set(ByVal value As Integer)
            _qty_add = value
        End Set
    End Property
    Private _qty_remove As Integer
    Public Property qty_remove() As Integer
        Get
            Return _qty_remove
        End Get
        Set(ByVal value As Integer)
            _qty_remove = value
        End Set
    End Property
End Class

Partial Class sha_ord020_item
    Inherits BaseBeauty

    Private _total_shared_payment As Integer
    Public Property total_shared_payment() As Integer
        Get
            Return _total_shared_payment
        End Get
        Set(ByVal value As Integer)
            _total_shared_payment = value
        End Set
    End Property

    Private _sharing_payment As Integer
    Public Property sharing_payment() As Integer
        Get
            Return _sharing_payment
        End Get
        Set(ByVal value As Integer)
            _sharing_payment = value
        End Set
    End Property

    Private _unit_base_price As Integer
    Public Property unit_base_price() As Integer
        Get
            Return _unit_base_price
        End Get
        Set(ByVal value As Integer)
            _unit_base_price = value
        End Set
    End Property

    Private _img_id As String
    Public Property img_id() As String
        Get
            Return _img_id
        End Get
        Set(ByVal value As String)
            _img_id = value
        End Set
    End Property

    Private _is_deleted As Boolean = False
    Public Property is_deleted() As Boolean
        Get
            Return _is_deleted
        End Get
        Set(ByVal value As Boolean)
            _is_deleted = value
        End Set
    End Property

    Private _cust_name As String
    Public Property cust_name() As String
        Get
            Return _cust_name
        End Get
        Set(ByVal value As String)
            _cust_name = value
        End Set
    End Property

    Private _order_date As Date
    Public Property order_date() As Date
        Get
            Return _order_date
        End Get
        Set(ByVal value As Date)
            _order_date = value
        End Set
    End Property
    Private _sale_type_name As String
    Public Property sale_type_name() As String
        Get
            Return _sale_type_name
        End Get
        Set(ByVal value As String)
            _sale_type_name = value
        End Set
    End Property

    Private _qty_acceptable As Integer
    Public Property qty_acceptable() As Integer
        Get
            Return _qty_acceptable
        End Get
        Set(ByVal value As Integer)
            _qty_acceptable = value
        End Set
    End Property
    Private _qty_claimed As Integer
    Public Property qty_claimed() As Integer
        Get
            Return _qty_claimed
        End Get
        Set(ByVal value As Integer)
            _qty_claimed = value
        End Set
    End Property
    Private _qty_balance As Integer
    Public Property qty_balance() As Integer
        Get
            Return _qty_balance
        End Get
        Set(ByVal value As Integer)
            _qty_balance = value
        End Set
    End Property
    Private _qty_stock As Integer
    Public Property qty_stock() As Integer
        Get
            Return _qty_stock
        End Get
        Set(ByVal value As Integer)
            _qty_stock = value
        End Set
    End Property
    Private _qty_add As Integer
    Public Property qty_add() As Integer
        Get
            Return _qty_add
        End Get
        Set(ByVal value As Integer)
            _qty_add = value
        End Set
    End Property
    Private _qty_remove As Integer
    Public Property qty_remove() As Integer
        Get
            Return _qty_remove
        End Get
        Set(ByVal value As Integer)
            _qty_remove = value
        End Set
    End Property
End Class

Partial Class inv_shared_item

    Private _create_name As String
    Public Property create_name() As String
        Get
            Return _create_name
        End Get
        Set(ByVal value As String)
            _create_name = value
        End Set
    End Property

End Class

Partial Class sys_unit
    Private _deleted As Boolean = False
    Public Property deleted() As Boolean
        Get
            Return _deleted
        End Get
        Set(ByVal value As Boolean)
            _deleted = value
        End Set
    End Property
End Class

Partial Class prod010
    Inherits BaseBusiness

    Private _heal_record As Boolean
    Public Property heal_record() As Boolean
        Get
            Return _heal_record
        End Get
        Set(ByVal value As Boolean)
            _heal_record = value
        End Set
    End Property

    Private _prod_cat As String
    Public Property prod_cat() As String
        Get
            Return _prod_cat
        End Get
        Set(ByVal value As String)
            _prod_cat = value
        End Set
    End Property

    Private _prod_sub_cat As String
    Public Property prod_sub_cat() As String
        Get
            Return _prod_sub_cat
        End Get
        Set(ByVal value As String)
            _prod_sub_cat = value
        End Set
    End Property

    Private _root_name As String
    Public Property root_name() As String
        Get
            Return _root_name
        End Get
        Set(ByVal value As String)
            _root_name = value
        End Set
    End Property

    Private _prefix As String
    Public Property prefix() As String
        Get
            Return _prefix
        End Get
        Set(ByVal value As String)
            _prefix = value
        End Set
    End Property
End Class

Partial Class rec010
    Private _receiver_name As String
    Public Property receiver_name() As String
        Get
            Return _receiver_name
        End Get
        Set(ByVal value As String)
            _receiver_name = value
        End Set
    End Property

    Private _create_name As String
    Public Property create_name() As String
        Get
            Return _create_name
        End Get
        Set(ByVal value As String)
            _create_name = value
        End Set
    End Property

    Private _item_count As Integer
    Public Property item_count() As Integer
        Get
            Return _item_count
        End Get
        Set(ByVal value As Integer)
            _item_count = value
        End Set
    End Property

    Private _sup_name As String
    Public Property sup_name() As String
        Get
            Return _sup_name
        End Get
        Set(ByVal value As String)
            _sup_name = value
        End Set
    End Property



End Class

Partial Class company

    Private _reprot_name As String
    Public Property report_name() As String
        Get
            Return _reprot_name
        End Get
        Set(ByVal value As String)
            _reprot_name = value
        End Set
    End Property
End Class

Partial Class pos010
    Private _sup_name As String
    Public Property sup_name() As String
        Get
            Return _sup_name
        End Get
        Set(ByVal value As String)
            _sup_name = value
        End Set
    End Property

    Private _contact_phone_full As String
    Public Property contact_phone_full() As String
        Get
            Return _contact_phone_full
        End Get
        Set(ByVal value As String)
            _contact_phone_full = value
        End Set
    End Property

    Private _item_count As Integer
    Public Property item_count() As Integer
        Get
            Return _item_count
        End Get
        Set(ByVal value As Integer)
            _item_count = value
        End Set
    End Property

    Private _priced As Boolean
    Public Property priced() As Boolean
        Get
            Return _priced
        End Get
        Set(ByVal value As Boolean)
            _priced = value
        End Set
    End Property
End Class

Partial Class prod_sup

    Private _update_name As String
    Public Property update_name() As String
        Get
            Return _update_name
        End Get
        Set(ByVal value As String)
            _update_name = value
        End Set
    End Property


    Private _sup_name As String
    Public Property sup_name() As String
        Get
            Return _sup_name
        End Get
        Set(ByVal value As String)
            _sup_name = value
        End Set
    End Property
End Class

Partial Class sup010

    Private _phone1_full As String
    Public Property phone1Full() As String
        Get
            Return _phone1_full
        End Get
        Set(ByVal value As String)
            _phone1_full = value
        End Set
    End Property

    Private _phone2_full As String
    Public Property phone2Full() As String
        Get
            Return _phone2_full
        End Get
        Set(ByVal value As String)
            _phone2_full = value
        End Set
    End Property


    Private _contact_phone_work_full As String
    Public Property contactPhoneWorkFull() As String
        Get
            Return _contact_phone_work_full
        End Get
        Set(ByVal value As String)
            _contact_phone_work_full = value
        End Set
    End Property
End Class

Partial Class therapy_laser_item

    Private _doctor_name As String
    Public Property doctor_name() As String
        Get
            Return _doctor_name
        End Get
        Set(ByVal value As String)
            _doctor_name = value
        End Set
    End Property

    Private _operator_name As String
    Public Property operator_name() As String
        Get
            Return _operator_name
        End Get
        Set(ByVal value As String)
            _operator_name = value
        End Set
    End Property

    Private _response_name As String
    Public Property response_name() As String
        Get
            Return _response_name
        End Get
        Set(ByVal value As String)
            _response_name = value
        End Set
    End Property

    Private _log_count As Integer
    Public Property log_count() As Integer
        Get
            Return _log_count
        End Get
        Set(ByVal value As Integer)
            _log_count = value
        End Set
    End Property
End Class

Partial Class therapy_niddle_item
    Private _doctor_name As String
    Public Property doctor_name() As String
        Get
            Return _doctor_name
        End Get
        Set(ByVal value As String)
            _doctor_name = value
        End Set
    End Property

    Private _operator_name As String
    Public Property operator_name() As String
        Get
            Return _operator_name
        End Get
        Set(ByVal value As String)
            _operator_name = value
        End Set
    End Property

    Private _response_name As String
    Public Property response_name() As String
        Get
            Return _response_name
        End Get
        Set(ByVal value As String)
            _response_name = value
        End Set
    End Property

    Private _log_count As Integer
    Public Property log_count() As Integer
        Get
            Return _log_count
        End Get
        Set(ByVal value As Integer)
            _log_count = value
        End Set
    End Property
End Class

Partial Class therapy_nursing_item
    Private _doctor_name As String
    Public Property doctor_name() As String
        Get
            Return _doctor_name
        End Get
        Set(ByVal value As String)
            _doctor_name = value
        End Set
    End Property

    Private _operator_name As String
    Public Property operator_name() As String
        Get
            Return _operator_name
        End Get
        Set(ByVal value As String)
            _operator_name = value
        End Set
    End Property

    Private _response_name As String
    Public Property response_name() As String
        Get
            Return _response_name
        End Get
        Set(ByVal value As String)
            _response_name = value
        End Set
    End Property
End Class

Partial Class therapy_laser
    Private _heal_detail_no As String
    Public Property heal_detail_no() As String
        Get
            Return _heal_detail_no
        End Get
        Set(ByVal value As String)
            _heal_detail_no = value
        End Set
    End Property

    Private _order_num As String
    Public Property order_num() As String
        Get
            Return _order_num
        End Get
        Set(ByVal value As String)
            _order_num = value
        End Set
    End Property


    Private _cust_name As String
    Public Property cust_name() As String
        Get
            Return _cust_name
        End Get
        Set(ByVal value As String)
            _cust_name = value
        End Set
    End Property

    Private _item_full_name As String
    Public Property item_full_name() As String
        Get
            Return _item_full_name
        End Get
        Set(ByVal value As String)
            _item_full_name = value
        End Set
    End Property

    Private _is_closed As Boolean
    Public Property is_closed() As Boolean
        Get
            Return _is_closed
        End Get
        Set(ByVal value As Boolean)
            _is_closed = value
        End Set
    End Property

    Private _closed_emp_id As String
    Public Property closed_emp_id() As String
        Get
            Return _closed_emp_id
        End Get
        Set(ByVal value As String)
            _closed_emp_id = value
        End Set
    End Property

    Private _closed_emp_name As String
    Public Property closed_emp_name() As String
        Get
            Return _closed_emp_name
        End Get
        Set(ByVal value As String)
            _closed_emp_name = value
        End Set
    End Property

    Private _closed_date As Date
    Public Property closed_date() As Date
        Get
            Return _closed_date
        End Get
        Set(ByVal value As Date)
            _closed_date = value
        End Set
    End Property
End Class

Partial Class therapy_niddle
    Private _heal_detail_no As String
    Public Property heal_detail_no() As String
        Get
            Return _heal_detail_no
        End Get
        Set(ByVal value As String)
            _heal_detail_no = value
        End Set
    End Property

    Private _order_num As String
    Public Property order_num() As String
        Get
            Return _order_num
        End Get
        Set(ByVal value As String)
            _order_num = value
        End Set
    End Property

    Private _cust_name As String
    Public Property cust_name() As String
        Get
            Return _cust_name
        End Get
        Set(ByVal value As String)
            _cust_name = value
        End Set
    End Property

    Private _item_full_name As String
    Public Property item_full_name() As String
        Get
            Return _item_full_name
        End Get
        Set(ByVal value As String)
            _item_full_name = value
        End Set
    End Property

    Private _is_closed As Boolean
    Public Property is_closed() As Boolean
        Get
            Return _is_closed
        End Get
        Set(ByVal value As Boolean)
            _is_closed = value
        End Set
    End Property

    Private _closed_emp_id As String
    Public Property closed_emp_id() As String
        Get
            Return _closed_emp_id
        End Get
        Set(ByVal value As String)
            _closed_emp_id = value
        End Set
    End Property

    Private _closed_emp_name As String
    Public Property closed_emp_name() As String
        Get
            Return _closed_emp_name
        End Get
        Set(ByVal value As String)
            _closed_emp_name = value
        End Set
    End Property

    Private _closed_date As Date
    Public Property closed_date() As Date
        Get
            Return _closed_date
        End Get
        Set(ByVal value As Date)
            _closed_date = value
        End Set
    End Property
End Class

Partial Class therapy_nursing

    Private _heal_detail_no As String
    Public Property heal_detail_no() As String
        Get
            Return _heal_detail_no
        End Get
        Set(ByVal value As String)
            _heal_detail_no = value
        End Set
    End Property

    Private _order_num As String
    Public Property order_num() As String
        Get
            Return _order_num
        End Get
        Set(ByVal value As String)
            _order_num = value
        End Set
    End Property

    Private _cust_name As String
    Public Property cust_name() As String
        Get
            Return _cust_name
        End Get
        Set(ByVal value As String)
            _cust_name = value
        End Set
    End Property

    Private _item_full_name As String
    Public Property item_full_name() As String
        Get
            Return _item_full_name
        End Get
        Set(ByVal value As String)
            _item_full_name = value
        End Set
    End Property
End Class

Partial Class v_consult_summary

    Private _master_name As String
    Public Property master_name() As String
        Get
            Return _master_name
        End Get
        Set(ByVal value As String)
            _master_name = value
        End Set
    End Property

    Private _item_name As String
    Public Property item_name() As String
        Get
            Return _item_name
        End Get
        Set(ByVal value As String)
            _item_name = value
        End Set
    End Property

    Private _detail_name As String
    Public Property detail_name() As String
        Get
            Return _detail_name
        End Get
        Set(ByVal value As String)
            _detail_name = value
        End Set
    End Property

End Class

Partial Class ord010_consult

    Private _cust_name As String
    Public Property cust_name() As String
        Get
            Return _cust_name
        End Get
        Set(ByVal value As String)
            _cust_name = value
        End Set
    End Property


    Private _create_name As String
    Public Property create_name() As String
        Get
            Return _create_name
        End Get
        Set(ByVal value As String)
            _create_name = value
        End Set
    End Property
End Class

Partial Class ord010
    Inherits BaseBeauty
    ''' <summary>
    ''' 執行狀態
    ''' </summary>
    ''' <returns></returns>
    Public Property ExecStatus As String

    Public Property DefinedPrice As Integer = 0
    Public Property SalePrice As Integer = 0

    Private _ord_shared_user As String
    Public Property ord_shared_user() As String
        Get
            Return _ord_shared_user
        End Get
        Set(ByVal value As String)
            _ord_shared_user = value
        End Set
    End Property

    Private _date_range As String
    Public Property date_range() As String
        Get
            Return _date_range
        End Get
        Set(ByVal value As String)
            _date_range = value
        End Set
    End Property

    Private _cust_national_id As String
    Public Property cust_national_id() As String
        Get
            Return _cust_national_id
        End Get
        Set(ByVal value As String)
            _cust_national_id = value
        End Set
    End Property

    Private _cust_gender As String
    Public Property cust_gender() As String
        Get
            Return _cust_gender
        End Get
        Set(ByVal value As String)
            _cust_gender = value
        End Set
    End Property

    Private _cust_dob As Date
    Public Property cust_dob() As Date
        Get
            Return _cust_dob
        End Get
        Set(ByVal value As Date)
            _cust_dob = value
        End Set
    End Property

    Private _total_base_price As Integer
    Public Property total_base_price() As Integer
        Get
            Return _total_base_price
        End Get
        Set(ByVal value As Integer)
            _total_base_price = value
        End Set
    End Property

    Private _cust_name As String
    Public Property cust_name() As String
        Get
            Return _cust_name
        End Get
        Set(ByVal value As String)
            _cust_name = value
        End Set
    End Property

    ''' <summary>
    ''' 客戶是否來自小編
    ''' </summary>
    ''' <returns></returns>
    Public Property FromEditor As Boolean?
    ''' <summary>
    ''' 客戶來自小編姓名
    ''' </summary>
    ''' <returns></returns>
    Public Property FromEditorName As String

    Private _create_name As String
    Public Property create_name() As String
        Get
            Return _create_name
        End Get
        Set(ByVal value As String)
            _create_name = value
        End Set
    End Property

    Private _item_count As Integer
    Public Property item_count() As Integer
        Get
            Return _item_count
        End Get
        Set(ByVal value As Integer)
            _item_count = value
        End Set
    End Property

    Private _max_date As Date?
    Public Property max_date() As Date?
        Get
            Return _max_date
        End Get
        Set(ByVal value As Date?)
            _max_date = value
        End Set
    End Property

    Private _min_date As Date?
    Public Property min_date() As Date?
        Get
            Return _min_date
        End Get
        Set(ByVal value As Date?)
            _min_date = value
        End Set
    End Property


    Private _balance As Integer
    Public Property balance() As Integer
        Get
            Return _balance
        End Get
        Set(ByVal value As Integer)
            _balance = value
        End Set
    End Property

    Private _payment As Integer
    Public Property payment() As Integer
        Get
            Return _payment
        End Get
        Set(ByVal value As Integer)
            _payment = value
        End Set
    End Property

    Private _recCash As Integer
    Public Property cash_amount() As Integer
        Get
            Return _recCash
        End Get
        Set(ByVal value As Integer)
            _recCash = value
        End Set
    End Property

    Private _recCredit As Integer
    Public Property credit_amount() As Integer
        Get
            Return _recCredit
        End Get
        Set(ByVal value As Integer)
            _recCredit = value
        End Set
    End Property

    Private _doctors As List(Of empp010)
    Public Property doctors() As List(Of empp010)
        Get
            Return _doctors
        End Get
        Set(ByVal value As List(Of empp010))
            _doctors = value
        End Set
    End Property

    Private _log_types As List(Of String) = New List(Of String)
    Public Property log_types() As List(Of String)
        Get
            Return _log_types
        End Get
        Set(ByVal value As List(Of String))
            _log_types = value
        End Set
    End Property


    Private _latest_payment_date As Object
    Public Property latest_payment_date() As Object
        Get
            Return _latest_payment_date
        End Get
        Set(ByVal value As Object)
            _latest_payment_date = value
        End Set
    End Property
    Private _therapy_status As String
    Public Property therapy_status() As String
        Get
            Return _therapy_status
        End Get
        Set(ByVal value As String)
            _therapy_status = value
        End Set
    End Property

    Private _record_status As String
    Public Property record_status() As String
        Get
            Return _record_status
        End Get
        Set(ByVal value As String)
            _record_status = value
        End Set
    End Property

    Private _shared_payment As Integer
    Public Property shared_payment() As Integer
        Get
            Return _shared_payment
        End Get
        Set(ByVal value As Integer)
            _shared_payment = value
        End Set
    End Property

    Public Property CustCreateDate As Date?

    ''' <summary>
    ''' 是否有肖像權合約
    ''' </summary>
    ''' <returns></returns>
    Public Property HasPortraitRight() As Boolean = False

    ''' <summary>
    ''' 肖像權合約電子檔
    ''' </summary>
    ''' <returns></returns>
    'Public Property PortraitRightData As Data.Linq.Binary

    '''' <summary>
    '''' 肖像權合約電子檔名
    '''' </summary>
    '''' <returns></returns>
    'Public Property PortraitRightFileName As String = String.Empty

    '''' <summary>
    '''' 肖像權合約副檔名
    '''' </summary>
    '''' <returns></returns>
    'Public Property PortraitRightFileExtension As String = String.Empty

    ''' <summary>
    ''' 是否有肖像權合約檔上傳
    ''' </summary>
    ''' <returns></returns>
    Public Property HasPortraitRightFileUploaded As Boolean = False
    ''' <summary>
    ''' 肖像權系統編號
    ''' </summary>
    ''' <returns></returns>
    Public Property PortraitRightSystemNumber As String = String.Empty
    ''' <summary>
    ''' 肖像權類型
    ''' </summary>
    ''' <returns></returns>
    Public Property PortraitRightType As String = String.Empty

    Public Property PortraitRightProcedureType As String = String.Empty
    ''' <summary>
    ''' 肖像權編號
    ''' </summary>
    ''' <returns></returns>
    Public Property PortraitRightNumber As String = String.Empty

    Public Property PortraitRightAttachments As New System.Data.Linq.EntitySet(Of PortraitRightAttachment)
End Class

Partial Class ord010_payment
    Inherits BaseBusiness
    Private _item_count As Integer
    Public Property item_count() As Integer
        Get
            Return _item_count
        End Get
        Set(ByVal value As Integer)
            _item_count = value
        End Set
    End Property

    Private _rpt_year As Integer
    Public Property rpt_year() As Integer
        Get
            Return _rpt_year
        End Get
        Set(ByVal value As Integer)
            _rpt_year = value
        End Set
    End Property
    Private _rpt_month As Integer
    Public Property rpt_month() As Integer
        Get
            Return _rpt_month
        End Get
        Set(ByVal value As Integer)
            _rpt_month = value
        End Set
    End Property

    Private _ex_cash As Boolean
    Public Property ex_cash() As Boolean
        Get
            Return _ex_cash
        End Get
        Set(ByVal value As Boolean)
            _ex_cash = value
        End Set
    End Property
    Private _cust_id As String
    Public Property cust_id() As String
        Get
            Return _cust_id
        End Get
        Set(ByVal value As String)
            _cust_id = value
        End Set
    End Property

    Private _is_transferred As Boolean = False
    Public Property is_transferred() As Boolean
        Get
            Return _is_transferred
        End Get
        Set(ByVal value As Boolean)
            _is_transferred = value
        End Set
    End Property

    Private Sub OnCreated()
        record_state = enuRecordState.None
        is_reviewed = False
        is_approved = False
    End Sub

    Private _payment_descr As String
    Public Property payment_descr() As String
        Get
            Return _payment_descr
        End Get
        Set(ByVal value As String)
            _payment_descr = value
        End Set
    End Property

    Private _refund_type_name As String
    Public Property refund_type_name() As String
        Get
            Return _refund_type_name
        End Get
        Set(ByVal value As String)
            _refund_type_name = value
        End Set
    End Property

    Private _create_name As String
    Public Property create_name() As String
        Get
            Return _create_name
        End Get
        Set(ByVal value As String)
            _create_name = value
        End Set
    End Property
    Private _order_create_name As String
    Public Property order_create_name() As String
        Get
            Return _order_create_name
        End Get
        Set(ByVal value As String)
            _order_create_name = value
        End Set
    End Property


    Private _bank_name As String
    Public Property bank_name() As String
        Get
            Return _bank_name
        End Get
        Set(ByVal value As String)
            _bank_name = value
        End Set
    End Property

    Private _cust_name As String
    Public Property cust_name() As String
        Get
            Return _cust_name
        End Get
        Set(ByVal value As String)
            _cust_name = value
        End Set
    End Property

    Private _tax As Integer
    Public Property tax() As Integer
        Get
            Return _tax
        End Get
        Set(ByVal value As Integer)
            _tax = value
        End Set
    End Property

    Private _cust_national_id As String
    Public Property cust_national_id() As String
        Get
            Return _cust_national_id
        End Get
        Set(ByVal value As String)
            _cust_national_id = value
        End Set
    End Property

    Private _cust_dob As Date
    Public Property cust_dob() As Date
        Get
            Return _cust_dob
        End Get
        Set(ByVal value As Date)
            _cust_dob = value
        End Set
    End Property

    Private _cust_gender As String
    Public Property cust_gender() As String
        Get
            Return _cust_gender
        End Get
        Set(ByVal value As String)
            _cust_gender = value
        End Set
    End Property

    Private _order_date As Date
    Public Property order_date() As Date
        Get
            Return _order_date
        End Get
        Set(ByVal value As Date)
            _order_date = value
        End Set
    End Property
End Class

Partial Class sha_ord010_payment
    Inherits BaseBusiness
    Private _item_count As Integer
    Public Property item_count() As Integer
        Get
            Return _item_count
        End Get
        Set(ByVal value As Integer)
            _item_count = value
        End Set
    End Property

    Private _rpt_year As Integer
    Public Property rpt_year() As Integer
        Get
            Return _rpt_year
        End Get
        Set(ByVal value As Integer)
            _rpt_year = value
        End Set
    End Property
    Private _rpt_month As Integer
    Public Property rpt_month() As Integer
        Get
            Return _rpt_month
        End Get
        Set(ByVal value As Integer)
            _rpt_month = value
        End Set
    End Property

    Private _ex_cash As Boolean
    Public Property ex_cash() As Boolean
        Get
            Return _ex_cash
        End Get
        Set(ByVal value As Boolean)
            _ex_cash = value
        End Set
    End Property
    Private _cust_id As String
    Public Property cust_id() As String
        Get
            Return _cust_id
        End Get
        Set(ByVal value As String)
            _cust_id = value
        End Set
    End Property

    Private _is_transferred As Boolean = False
    Public Property is_transferred() As Boolean
        Get
            Return _is_transferred
        End Get
        Set(ByVal value As Boolean)
            _is_transferred = value
        End Set
    End Property

    Private Sub OnCreated()
        record_state = enuRecordState.None
        is_reviewed = False
        is_approved = False
    End Sub

    Private _payment_descr As String
    Public Property payment_descr() As String
        Get
            Return _payment_descr
        End Get
        Set(ByVal value As String)
            _payment_descr = value
        End Set
    End Property

    Private _refund_type_name As String
    Public Property refund_type_name() As String
        Get
            Return _refund_type_name
        End Get
        Set(ByVal value As String)
            _refund_type_name = value
        End Set
    End Property

    Private _create_name As String
    Public Property create_name() As String
        Get
            Return _create_name
        End Get
        Set(ByVal value As String)
            _create_name = value
        End Set
    End Property
    Private _order_create_name As String
    Public Property order_create_name() As String
        Get
            Return _order_create_name
        End Get
        Set(ByVal value As String)
            _order_create_name = value
        End Set
    End Property


    Private _bank_name As String
    Public Property bank_name() As String
        Get
            Return _bank_name
        End Get
        Set(ByVal value As String)
            _bank_name = value
        End Set
    End Property

    Private _cust_name As String
    Public Property cust_name() As String
        Get
            Return _cust_name
        End Get
        Set(ByVal value As String)
            _cust_name = value
        End Set
    End Property

    Private _tax As Integer
    Public Property tax() As Integer
        Get
            Return _tax
        End Get
        Set(ByVal value As Integer)
            _tax = value
        End Set
    End Property

    Private _cust_national_id As String
    Public Property cust_national_id() As String
        Get
            Return _cust_national_id
        End Get
        Set(ByVal value As String)
            _cust_national_id = value
        End Set
    End Property

    Private _cust_dob As Date
    Public Property cust_dob() As Date
        Get
            Return _cust_dob
        End Get
        Set(ByVal value As Date)
            _cust_dob = value
        End Set
    End Property

    Private _cust_gender As String
    Public Property cust_gender() As String
        Get
            Return _cust_gender
        End Get
        Set(ByVal value As String)
            _cust_gender = value
        End Set
    End Property

    Private _order_date As Date
    Public Property order_date() As Date
        Get
            Return _order_date
        End Get
        Set(ByVal value As Date)
            _order_date = value
        End Set
    End Property
End Class

Partial Class ord010_item
    Inherits BaseBeauty


    Public Property record_item_id As Guid
    ''' <summary>
    ''' 未消耗餘額
    ''' </summary>
    ''' <returns></returns>
    Public Property used_balance As Integer

    Public Property used_balance_qty As Double

    Public Property RecordLogNotNeeded As Boolean?

    Public Property BusinessBonus As Boolean = False

    Private _use_unit_unit_decimal As Boolean
    Public Property use_unit_decimal() As Boolean
        Get
            Return _use_unit_unit_decimal
        End Get
        Set(ByVal value As Boolean)
            _use_unit_unit_decimal = value
        End Set
    End Property
    Private _available_use_qty As Double
    Public Property available_use_qty() As Double
        Get
            Return _available_use_qty
        End Get
        Set(ByVal value As Double)
            _available_use_qty = value
        End Set
    End Property

    Private _line_item As Integer?
    Public Property line_item() As Integer?
        Get
            Return _line_item
        End Get
        Set(ByVal value As Integer?)
            _line_item = value
        End Set
    End Property
    Private _parent_line_item As Integer?
    Public Property parent_line_item() As Integer?
        Get
            Return _parent_line_item
        End Get
        Set(ByVal value As Integer?)
            _parent_line_item = value
        End Set
    End Property

    Private _record_reviewed As Boolean
    Public Property record_reviewed() As Boolean
        Get
            Return _record_reviewed
        End Get
        Set(ByVal value As Boolean)
            _record_reviewed = value
        End Set
    End Property


    Private _record_status As String
    Public Property record_status() As String
        Get
            Return _record_status
        End Get
        Set(ByVal value As String)
            _record_status = value
        End Set
    End Property

    Private _update_date As DateTime?
    Public Property update_date() As DateTime?
        Get
            Return _update_date
        End Get
        Set(ByVal value As DateTime?)
            _update_date = value
        End Set
    End Property

    Private _record_count As Integer
    Public Property record_count() As Integer
        Get
            Return _record_count
        End Get
        Set(ByVal value As Integer)
            _record_count = value
        End Set
    End Property

    Private _record_id As Integer?
    Public Property record_id() As Integer?
        Get
            Return _record_id
        End Get
        Set(ByVal value As Integer?)
            _record_id = value
        End Set
    End Property

    Private _RatioA As Double?
    Public Property RatioA() As Double?
        Get
            Return _RatioA
        End Get
        Set(ByVal value As Double?)
            _RatioA = value
        End Set
    End Property

    Private _RatioB As Double?
    Public Property RatioB() As Double?
        Get
            Return _RatioB
        End Get
        Set(ByVal value As Double?)
            _RatioB = value
        End Set
    End Property

    Private _OperationAdjustA As Boolean
    Public Property OperationAdjustA() As Boolean

        Get
            Return _OperationAdjustA
        End Get
        Set(ByVal value As Boolean
)
            _OperationAdjustA = value
        End Set
    End Property
    Private _operator As String
    Public Property operator_name() As String
        Get
            Return _operator
        End Get
        Set(ByVal value As String)
            _operator = value
        End Set
    End Property
    Private _operate_date As Date?
    Public Property operate_date() As Date?
        Get
            Return _operate_date
        End Get
        Set(ByVal value As Date?)
            _operate_date = value
        End Set
    End Property




    Private _total_shared_payment As Integer
    Public Property total_shared_payment() As Integer
        Get
            Return _total_shared_payment
        End Get
        Set(ByVal value As Integer)
            _total_shared_payment = value
        End Set
    End Property

    Private _order_num As String
    Public Property order_num() As String
        Get
            Return Me.orderH_num
        End Get
        Set(ByVal value As String)
            Me.orderH_num = value
        End Set
    End Property

    Private _therapy_count As Double
    Public Property therapy_count() As Double
        Get
            Return _therapy_count
        End Get
        Set(ByVal value As Double)
            _therapy_count = value
        End Set
    End Property

    Private _therapy_volume As Double
    Public Property therapy_volume() As Double
        Get
            Return _therapy_volume
        End Get
        Set(ByVal value As Double)
            _therapy_volume = value
        End Set
    End Property

    Private _therapy_used_qty As Double
    Public Property therapy_used_qty() As Double
        Get
            Return _therapy_used_qty
        End Get
        Set(ByVal value As Double)
            _therapy_used_qty = value
        End Set
    End Property

    Private _therapy_balance As Double
    Public Property therapy_balance() As Double
        Get
            Return _therapy_balance
        End Get
        Set(ByVal value As Double)
            _therapy_balance = value
        End Set
    End Property

    Private _sharing_payment As Integer
    Public Property sharing_payment() As Integer
        Get
            Return _sharing_payment
        End Get
        Set(ByVal value As Integer)
            _sharing_payment = value
        End Set
    End Property

    Private _sale_descr As String
    Public Property sale_descr() As String
        Get
            Return _sale_descr
        End Get
        Set(ByVal value As String)
            _sale_descr = value
        End Set
    End Property

    Private _is_count As Integer = 0
    Public Property is_count() As Integer
        Get
            Return _is_count
        End Get
        Set(ByVal value As Integer)
            _is_count = value
        End Set
    End Property

    Private _grp As Integer
    Public Property grp() As Integer
        Get
            Return _grp
        End Get
        Set(ByVal value As Integer)
            _grp = value
        End Set
    End Property

    Private _sale_method As String
    Public Property sale_method() As String
        Get
            Return _sale_method
        End Get
        Set(ByVal value As String)
            _sale_method = value
        End Set
    End Property

    Private _heal_item_no As String
    Public Property heal_item_no() As String
        Get
            Return _heal_item_no
        End Get
        Set(ByVal value As String)
            _heal_item_no = value
        End Set
    End Property

    Private _heal_part_no As String
    Public Property heal_part_no() As String
        Get
            Return _heal_part_no
        End Get
        Set(ByVal value As String)
            _heal_part_no = value
        End Set
    End Property

    Private _heal_no As String
    Public Property heal_no() As String
        Get
            Return _heal_no
        End Get
        Set(ByVal value As String)
            _heal_no = value
        End Set
    End Property

    Private _laser_count As Integer
    Public Property laser_count() As Integer
        Get
            Return _laser_count
        End Get
        Set(ByVal value As Integer)
            _laser_count = value
        End Set
    End Property

    Private _niddle_count As Integer
    Public Property niddle_count() As Integer
        Get
            Return _niddle_count
        End Get
        Set(ByVal value As Integer)
            _niddle_count = value
        End Set
    End Property

    Private _nursing_count As Integer
    Public Property nursing_count() As Integer
        Get
            Return _nursing_count
        End Get
        Set(ByVal value As Integer)
            _nursing_count = value
        End Set
    End Property

    Private _operate_count As Integer
    Public Property operate_count() As Integer
        Get
            Return _operate_count
        End Get
        Set(ByVal value As Integer)
            _operate_count = value
        End Set
    End Property

    Private _micro_count As Double
    Public Property micro_count() As Double
        Get
            Return _micro_count
        End Get
        Set(ByVal value As Double)
            _micro_count = value
        End Set
    End Property

    Private _disfat_count As Integer
    Public Property disfat_count() As Integer
        Get
            Return _disfat_count
        End Get
        Set(ByVal value As Integer)
            _disfat_count = value
        End Set
    End Property

    Private _comm_cost As Integer
    Public Property comm_cost() As Integer
        Get
            Return _comm_cost
        End Get
        Set(ByVal value As Integer)
            _comm_cost = value
        End Set
    End Property

    Private _photo_track As String
    Public Property photo_track() As String
        Get
            Return _photo_track
        End Get
        Set(ByVal value As String)
            _photo_track = value
        End Set
    End Property

    Private _detail_full_name As String
    Public Property detail_full_name() As String
        Get
            Return _detail_full_name
        End Get
        Set(ByVal value As String)
            _detail_full_name = value
        End Set
    End Property

    Private _real_receiving As Integer
    Public Property real_receiving() As Integer
        Get
            Return _real_receiving
        End Get
        Set(ByVal value As Integer)
            _real_receiving = value
        End Set
    End Property

    Private _comm_tsf_first As Double
    Public Property comm_tsf_first() As Double
        Get
            Return _comm_tsf_first
        End Get
        Set(ByVal value As Double)
            _comm_tsf_first = value
        End Set
    End Property

    Private _comm_tsf_next As Double
    Public Property comm_tsf_next() As Double
        Get
            Return _comm_tsf_next
        End Get
        Set(ByVal value As Double)
            _comm_tsf_next = value
        End Set
    End Property

    Private _comm_sale_perc As Double
    Public Property comm_sale_perc() As Double
        Get
            Return _comm_sale_perc
        End Get
        Set(ByVal value As Double)
            _comm_sale_perc = value
        End Set
    End Property

    Private _therapy_status_descr As String
    Public Property therapy_status_descr() As String
        Get
            Return _therapy_status_descr
        End Get
        Set(ByVal value As String)
            _therapy_status_descr = value
        End Set
    End Property

    Private _app_datetime As DateTime
    Public Property app_datetime() As DateTime
        Get
            Return _app_datetime
        End Get
        Set(ByVal value As DateTime)
            _app_datetime = value
        End Set
    End Property

    Private _sale_type_name As String
    Public Property sale_type_name() As String
        Get
            Return _sale_type_name
        End Get
        Set(ByVal value As String)
            _sale_type_name = value
        End Set
    End Property

End Class

Partial Class sha_ord010_item
    Inherits BaseBeauty

    Public Property RecordLogNotNeeded As Boolean?

    Public Property BusinessBonus As Boolean = False

    Private _use_unit_unit_decimal As Boolean
    Public Property use_unit_decimal() As Boolean
        Get
            Return _use_unit_unit_decimal
        End Get
        Set(ByVal value As Boolean)
            _use_unit_unit_decimal = value
        End Set
    End Property
    Private _available_use_qty As Double
    Public Property available_use_qty() As Double
        Get
            Return _available_use_qty
        End Get
        Set(ByVal value As Double)
            _available_use_qty = value
        End Set
    End Property

    Private _line_item As Integer?
    Public Property line_item() As Integer?
        Get
            Return _line_item
        End Get
        Set(ByVal value As Integer?)
            _line_item = value
        End Set
    End Property
    Private _parent_line_item As Integer?
    Public Property parent_line_item() As Integer?
        Get
            Return _parent_line_item
        End Get
        Set(ByVal value As Integer?)
            _parent_line_item = value
        End Set
    End Property

    Private _record_reviewed As Boolean
    Public Property record_reviewed() As Boolean
        Get
            Return _record_reviewed
        End Get
        Set(ByVal value As Boolean)
            _record_reviewed = value
        End Set
    End Property


    Private _record_status As String
    Public Property record_status() As String
        Get
            Return _record_status
        End Get
        Set(ByVal value As String)
            _record_status = value
        End Set
    End Property

    Private _update_date As DateTime?
    Public Property update_date() As DateTime?
        Get
            Return _update_date
        End Get
        Set(ByVal value As DateTime?)
            _update_date = value
        End Set
    End Property

    Private _record_count As Integer
    Public Property record_count() As Integer
        Get
            Return _record_count
        End Get
        Set(ByVal value As Integer)
            _record_count = value
        End Set
    End Property

    Private _record_id As Integer?
    Public Property record_id() As Integer?
        Get
            Return _record_id
        End Get
        Set(ByVal value As Integer?)
            _record_id = value
        End Set
    End Property

    Private _RatioA As Double?
    Public Property RatioA() As Double?
        Get
            Return _RatioA
        End Get
        Set(ByVal value As Double?)
            _RatioA = value
        End Set
    End Property

    Private _RatioB As Double?
    Public Property RatioB() As Double?
        Get
            Return _RatioB
        End Get
        Set(ByVal value As Double?)
            _RatioB = value
        End Set
    End Property

    Private _OperationAdjustA As Boolean
    Public Property OperationAdjustA() As Boolean

        Get
            Return _OperationAdjustA
        End Get
        Set(ByVal value As Boolean
)
            _OperationAdjustA = value
        End Set
    End Property
    Private _operator As String
    Public Property operator_name() As String
        Get
            Return _operator
        End Get
        Set(ByVal value As String)
            _operator = value
        End Set
    End Property
    Private _operate_date As Date?
    Public Property operate_date() As Date?
        Get
            Return _operate_date
        End Get
        Set(ByVal value As Date?)
            _operate_date = value
        End Set
    End Property




    Private _total_shared_payment As Integer
    Public Property total_shared_payment() As Integer
        Get
            Return _total_shared_payment
        End Get
        Set(ByVal value As Integer)
            _total_shared_payment = value
        End Set
    End Property

    Private _therapy_count As Double
    Public Property therapy_count() As Double
        Get
            Return _therapy_count
        End Get
        Set(ByVal value As Double)
            _therapy_count = value
        End Set
    End Property

    Private _therapy_volume As Double
    Public Property therapy_volume() As Double
        Get
            Return _therapy_volume
        End Get
        Set(ByVal value As Double)
            _therapy_volume = value
        End Set
    End Property

    Private _therapy_used_qty As Double
    Public Property therapy_used_qty() As Double
        Get
            Return _therapy_used_qty
        End Get
        Set(ByVal value As Double)
            _therapy_used_qty = value
        End Set
    End Property

    Private _therapy_balance As Double
    Public Property therapy_balance() As Double
        Get
            Return _therapy_balance
        End Get
        Set(ByVal value As Double)
            _therapy_balance = value
        End Set
    End Property

    Private _sharing_payment As Integer
    Public Property sharing_payment() As Integer
        Get
            Return _sharing_payment
        End Get
        Set(ByVal value As Integer)
            _sharing_payment = value
        End Set
    End Property

    Private _sale_descr As String
    Public Property sale_descr() As String
        Get
            Return _sale_descr
        End Get
        Set(ByVal value As String)
            _sale_descr = value
        End Set
    End Property

    Private _is_count As Integer = 0
    Public Property is_count() As Integer
        Get
            Return _is_count
        End Get
        Set(ByVal value As Integer)
            _is_count = value
        End Set
    End Property

    Private _grp As Integer
    Public Property grp() As Integer
        Get
            Return _grp
        End Get
        Set(ByVal value As Integer)
            _grp = value
        End Set
    End Property

    Private _sale_method As String
    Public Property sale_method() As String
        Get
            Return _sale_method
        End Get
        Set(ByVal value As String)
            _sale_method = value
        End Set
    End Property

    Private _heal_item_no As String
    Public Property heal_item_no() As String
        Get
            Return _heal_item_no
        End Get
        Set(ByVal value As String)
            _heal_item_no = value
        End Set
    End Property

    Private _heal_part_no As String
    Public Property heal_part_no() As String
        Get
            Return _heal_part_no
        End Get
        Set(ByVal value As String)
            _heal_part_no = value
        End Set
    End Property

    Private _heal_no As String
    Public Property heal_no() As String
        Get
            Return _heal_no
        End Get
        Set(ByVal value As String)
            _heal_no = value
        End Set
    End Property

    Private _laser_count As Integer
    Public Property laser_count() As Integer
        Get
            Return _laser_count
        End Get
        Set(ByVal value As Integer)
            _laser_count = value
        End Set
    End Property

    Private _niddle_count As Integer
    Public Property niddle_count() As Integer
        Get
            Return _niddle_count
        End Get
        Set(ByVal value As Integer)
            _niddle_count = value
        End Set
    End Property

    Private _nursing_count As Integer
    Public Property nursing_count() As Integer
        Get
            Return _nursing_count
        End Get
        Set(ByVal value As Integer)
            _nursing_count = value
        End Set
    End Property

    Private _operate_count As Integer
    Public Property operate_count() As Integer
        Get
            Return _operate_count
        End Get
        Set(ByVal value As Integer)
            _operate_count = value
        End Set
    End Property

    Private _micro_count As Double
    Public Property micro_count() As Double
        Get
            Return _micro_count
        End Get
        Set(ByVal value As Double)
            _micro_count = value
        End Set
    End Property

    Private _disfat_count As Integer
    Public Property disfat_count() As Integer
        Get
            Return _disfat_count
        End Get
        Set(ByVal value As Integer)
            _disfat_count = value
        End Set
    End Property

    Private _comm_cost As Integer
    Public Property comm_cost() As Integer
        Get
            Return _comm_cost
        End Get
        Set(ByVal value As Integer)
            _comm_cost = value
        End Set
    End Property

    Private _photo_track As String
    Public Property photo_track() As String
        Get
            Return _photo_track
        End Get
        Set(ByVal value As String)
            _photo_track = value
        End Set
    End Property

    Private _detail_full_name As String
    Public Property detail_full_name() As String
        Get
            Return _detail_full_name
        End Get
        Set(ByVal value As String)
            _detail_full_name = value
        End Set
    End Property

    Private _real_receiving As Integer
    Public Property real_receiving() As Integer
        Get
            Return _real_receiving
        End Get
        Set(ByVal value As Integer)
            _real_receiving = value
        End Set
    End Property

    Private _comm_tsf_first As Double
    Public Property comm_tsf_first() As Double
        Get
            Return _comm_tsf_first
        End Get
        Set(ByVal value As Double)
            _comm_tsf_first = value
        End Set
    End Property

    Private _comm_tsf_next As Double
    Public Property comm_tsf_next() As Double
        Get
            Return _comm_tsf_next
        End Get
        Set(ByVal value As Double)
            _comm_tsf_next = value
        End Set
    End Property

    Private _comm_sale_perc As Double
    Public Property comm_sale_perc() As Double
        Get
            Return _comm_sale_perc
        End Get
        Set(ByVal value As Double)
            _comm_sale_perc = value
        End Set
    End Property

    Private _therapy_status_descr As String
    Public Property therapy_status_descr() As String
        Get
            Return _therapy_status_descr
        End Get
        Set(ByVal value As String)
            _therapy_status_descr = value
        End Set
    End Property

    Private _app_datetime As DateTime
    Public Property app_datetime() As DateTime
        Get
            Return _app_datetime
        End Get
        Set(ByVal value As DateTime)
            _app_datetime = value
        End Set
    End Property

    Private _sale_type_name As String
    Public Property sale_type_name() As String
        Get
            Return _sale_type_name
        End Get
        Set(ByVal value As String)
            _sale_type_name = value
        End Set
    End Property

End Class
Partial Class appointmentB
    Inherits BaseBeauty

    Private _order_status_count As Integer
    Public Property order_status_count() As Integer
        Get
            Return _order_status_count
        End Get
        Set(ByVal value As Integer)
            _order_status_count = value
        End Set
    End Property
    Private _consult_status_count As Integer
    Public Property consult_status_count() As Integer
        Get
            Return _consult_status_count
        End Get
        Set(ByVal value As Integer)
            _consult_status_count = value
        End Set
    End Property

    Private _cust_phone_mobile As String
    Public Property cust_phone_mobile() As String
        Get
            Return _cust_phone_mobile
        End Get
        Set(ByVal value As String)
            _cust_phone_mobile = value
        End Set
    End Property

    Private _cust_phone_work As String
    Public Property cust_phone_work() As String
        Get
            Return _cust_phone_work
        End Get
        Set(ByVal value As String)
            _cust_phone_work = value
        End Set
    End Property
    Private _cust_phone_home As String
    Public Property cust_phone_home() As String
        Get
            Return _cust_phone_home
        End Get
        Set(ByVal value As String)
            _cust_phone_home = value
        End Set
    End Property

    Private _birthday As Object
    Public Property cust_birthday() As Object
        Get
            Return _birthday
        End Get
        Set(ByVal value As Object)
            _birthday = value
        End Set
    End Property

    Private _create_name As String
    Public Property create_name() As String
        Get
            Return _create_name
        End Get
        Set(ByVal value As String)
            _create_name = value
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

    'Private _cust_name As String
    'Public Property cust_name() As String
    '    Get
    '        Return _cust_name
    '    End Get
    '    Set(ByVal value As String)
    '        _cust_name = value
    '    End Set
    'End Property

    Private _CheckOutButton As String
    Public Property CheckOutButton() As String
        Get
            Return _CheckOutButton
        End Get
        Set(ByVal value As String)
            _CheckOutButton = value
        End Set
    End Property


    Private _heal_detail_no As String
    Public Property heal_detail_no() As String
        Get
            Return _heal_detail_no
        End Get
        Set(ByVal value As String)
            _heal_detail_no = value
        End Set
    End Property


    Private _detail_name As String
    Public Property detail_name() As String
        Get
            Return _detail_name
        End Get
        Set(ByVal value As String)
            _detail_name = value
        End Set
    End Property

    Private _sale_price As Integer
    Public Property sale_price() As Integer
        Get
            Return _sale_price
        End Get
        Set(ByVal value As Integer)
            _sale_price = value
        End Set
    End Property

End Class

Partial Class v_Doctor

    Private _visible As Boolean = True
    Public Property Visible() As Boolean
        Get
            Return _visible
        End Get
        Set(ByVal value As Boolean)
            _visible = value
        End Set
    End Property

    Private _all_properties As Byte()
    Public Property AllProperties() As Byte()
        Get
            Return _all_properties
        End Get
        Set(ByVal value As Byte())
            _all_properties = value
        End Set
    End Property
End Class

Partial Class heal_detail
    Inherits BaseBeauty

    Private _detail_name_wNo As String
    Public Property DetailNamewNo() As String
        Get
            Return _detail_name_wNo
        End Get
        Set(ByVal value As String)
            _detail_name_wNo = value
        End Set
    End Property

    Private _tag As Object
    Public Property tag() As Object
        Get
            Return _tag
        End Get
        Set(ByVal value As Object)
            _tag = value
        End Set
    End Property

    Private _tag1 As Object
    Public Property tag1() As Object
        Get
            Return _tag1
        End Get
        Set(ByVal value As Object)
            _tag1 = value
        End Set
    End Property


    Public ReadOnly Property detail_full_name() As String
        Get
            If Me.is_deleted.HasValue AndAlso Me.is_deleted.Value Then
                Return String.Format(" - [{0}]{1}", Trim(heal_detail_no & ""), Trim(detail_name & ""))
            Else
                If String.IsNullOrEmpty(detail_name) AndAlso heal_detail_no.Substring(heal_detail_no.Length - 2, 2) = "00" Then
                    Return String.Format("[{0}]{1}", Trim(heal_detail_no & ""), "未設定")
                Else
                    If Not String.IsNullOrEmpty(heal_detail_no) Then
                        Return String.Format("[{0}]{1}", Trim(heal_detail_no & ""), Trim(detail_name & ""))
                    Else
                        Return "全部"
                    End If
                End If
            End If

        End Get
    End Property
    Private _qualified_full_name As String
    Public Property qualified_full_name() As String
        Get
            Return _qualified_full_name
        End Get
        Set(ByVal value As String)
            _qualified_full_name = value
        End Set
    End Property

    Private _item_no As String
    Public Property item_no() As String
        Get
            Return _item_no
        End Get
        Set(ByVal value As String)
            _item_no = value
        End Set
    End Property

    Private _image_content As Image
    Public Property image_content() As Image
        Get
            Return _image_content
        End Get
        Set(ByVal value As Image)
            _image_content = value
        End Set
    End Property


    Private _qty_str As String
    Public Property qty_str() As String
        Get
            Return _qty_str
        End Get
        Set(ByVal value As String)
            _qty_str = value
        End Set
    End Property

    Private _fee_str As String
    Public Property fee_str() As String
        Get
            Return _fee_str
        End Get
        Set(ByVal value As String)
            _fee_str = value
        End Set
    End Property

    Private _bonus_str As String
    Public Property bonus_str() As String
        Get
            Return _bonus_str
        End Get
        Set(ByVal value As String)
            _bonus_str = value
        End Set
    End Property

    Private _item_name As String
    Public Property item_name() As String
        Get
            Return _item_name
        End Get
        Set(ByVal value As String)
            _item_name = value
        End Set
    End Property

    Private _master_name As String
    Public Property master_name() As String
        Get
            Return _master_name
        End Get
        Set(ByVal value As String)
            _master_name = value
        End Set
    End Property

    'Private _heal_no As String
    'Public Property heal_no() As String
    '    Get
    '        Return _heal_no
    '    End Get
    '    Set(ByVal value As String)
    '        _heal_no = value
    '    End Set
    'End Property
    Private _event_combo As Boolean
    Public Property event_combo() As Boolean
        Get
            Return _event_combo
        End Get
        Set(ByVal value As Boolean)
            _event_combo = value
        End Set
    End Property
    Private _event_combo_count As Integer
    Public Property event_combo_count() As Integer
        Get
            Return _event_combo_count
        End Get
        Set(ByVal value As Integer)
            _event_combo_count = value
        End Set
    End Property

    Private _log_type As String
    Public Property log_type() As String
        Get
            Return _log_type
        End Get
        Set(ByVal value As String)
            _log_type = value
        End Set
    End Property

    Private _revised_unit_price As Integer?
    Public Property revised_unit_price() As Integer?
        Get
            Return _revised_unit_price
        End Get
        Set(ByVal value As Integer?)
            _revised_unit_price = value
        End Set
    End Property
End Class

Partial Class heal_item
    Inherits BaseBeauty

    Private _item_name_wNo As String
    Public Property ItemNamewNo() As String
        Get
            Return _item_name_wNo
        End Get
        Set(ByVal value As String)
            _item_name_wNo = value
        End Set
    End Property

    Private _fullname As String
    Public ReadOnly Property full_name() As String
        Get
            Dim arr = Trim(heal_item_no & "").Split("-")
            Dim itemNo = arr(arr.Count - 1)
            If Me.is_deleted.HasValue AndAlso Me.is_deleted.Value Then
                _fullname = String.Format(" - [{0}]{1}", itemNo, Trim(item_name & ""))
            Else
                If Not String.IsNullOrEmpty(heal_item_no) Then
                    _fullname = String.Format("[{0}]{1}", itemNo, Trim(item_name & ""))
                Else
                    _fullname = "全部"
                End If

            End If
            Return _fullname
        End Get
    End Property
    Private _tag As Object
    Public Property tag() As Object
        Get
            Return _tag
        End Get
        Set(ByVal value As Object)
            _tag = value
        End Set
    End Property
    Private _item_no As String
    Public Property item_no() As String
        Get
            Return _item_no
        End Get
        Set(ByVal value As String)
            _item_no = value
        End Set
    End Property

    Private _image_content As Image
    Public Property image_content() As Image
        Get
            Return _image_content
        End Get
        Set(ByVal value As Image)
            _image_content = value
        End Set
    End Property
End Class

Partial Class heal_master
    Inherits BaseBeauty
    Private _fullname As String
    Public Property full_name() As String
        Get
            If Me.is_deleted.HasValue AndAlso Me.is_deleted.Value Then
                _fullname = String.Format(" - [{0}]{1}", Trim(heal_no & ""), Trim(item_name & ""))
            Else
                If Not String.IsNullOrEmpty(heal_no) Then
                    _fullname = String.Format("[{0}]{1}", Trim(heal_no & ""), Trim(item_name & ""))
                Else
                    _fullname = "全部"
                End If

            End If
            Return _fullname
        End Get
        Set(value As String)
            _fullname = value
        End Set
    End Property

    Private _tag As Object
    Public Property tag() As Object
        Get
            Return _tag
        End Get
        Set(ByVal value As Object)
            _tag = value
        End Set
    End Property
    Private _item_no As Integer
    Public Property item_no() As Integer
        Get
            Return _item_no
        End Get
        Set(ByVal value As Integer)
            _item_no = value
        End Set
    End Property

    Private _image_content As Image
    Public Property image_content() As Image
        Get
            Return _image_content
        End Get
        Set(ByVal value As Image)
            _image_content = value
        End Set
    End Property

    Private _item_name_wNo As String
    Public Property ItemNamewNo() As String
        Get
            Return _item_name_wNo
        End Get
        Set(ByVal value As String)
            _item_name_wNo = value
        End Set
    End Property
End Class

Partial Class num_gen
    Inherits BaseBeauty

    Private _num_len As Integer
    Public Property num_length() As Integer
        Get
            Return _num_len
        End Get
        Set(ByVal value As Integer)
            _num_len = value
        End Set
    End Property

    Shared Function GetNextNum(ByVal num_type As String, Optional ByVal reg_date As Date = Nothing) As String
        Dim retVal As String = String.Empty
        Dim db As New BeautyDCDataContext(ConnStr)
        Try
            db.sp_num_gen(num_type, reg_date, retVal)
        Catch ex As Exception

        End Try
        Return retVal
    End Function

    Shared Function GetNumGenList() As List(Of num_gen)
        Dim ngLst As List(Of num_gen)
        Using db As New BeautyDCDataContext(ConnStr)
            ngLst = db.num_gens.ToList()
            For Each item In ngLst
                item.num_length = item.num_format.Length
            Next
        End Using
        Return ngLst
    End Function

    Public Shared ReadOnly Property ConnStr() As String
        Get
            Return RbdmsConfig.Config.GetItems("AppConn")
        End Get
    End Property

    Shared Sub UpdateNumGenList(ByVal numList As List(Of num_gen))
        Using db As New BeautyDCDataContext(ConnStr)
            Dim strNumType As String = ""
            For Each item In numList
                strNumType = item.num_type
                If item.RecordState = enuRecordState.Modified Then
                    Dim numObj = db.num_gens.Where(Function(p) p.num_type = strNumType)
                    If numObj.Count > 0 Then
                        With numObj.FirstOrDefault
                            .next_num = item.next_num
                            .num_format = item.num_format
                            .prefix = item.prefix
                        End With
                    End If
                End If
            Next
            db.SubmitChanges()
        End Using
    End Sub
End Class

Partial Class sys_app_permission
    Inherits BaseBeauty

End Class

Partial Class image_repository
    Inherits BaseBeauty

    Private _content_bytes As Byte()
    Public Property content_bytes() As Byte()
        Get
            Return _content_bytes
        End Get
        Set(ByVal value As Byte())
            _content_bytes = value
        End Set
    End Property

    Private _content_image As Image
    Public Property content_image() As Image
        Get
            Return _content_image
        End Get
        Set(ByVal value As Image)
            _content_image = value
        End Set
    End Property

    Public Shared ReadOnly Property ConnStr() As String
        Get
            Return RbdmsConfig.Config.GetItems("AppConn")
        End Get
    End Property

    Shared Function GetImage_Repository(ByVal img_id As String) As image_repository
        Dim db As New BeautyDCDataContext(ConnStr)
        Dim imgs = db.image_repositories.Where(Function(p) p.img_id = img_id)
        Dim retVal As image_repository = imgs.FirstOrDefault
        If retVal IsNot Nothing Then
            retVal.content_bytes = retVal.image_content.ToArray()
            retVal.content_image = Image.FromStream(New MemoryStream(retVal.image_content.ToArray()))
        Else
            Return Nothing
        End If
        Return retVal
    End Function
End Class

Partial Class empp010
    Inherits BaseBeauty
    Implements INotifyPropertyChanged

    Function HasPermission(position As String) As Boolean
        Return positionList.Contains(position)
    End Function

    Private _AcoountFullName As String
    Public Property AccountFullName() As String
        Get
            Return _AcoountFullName
        End Get
        Set(ByVal value As String)
            _AcoountFullName = value
        End Set
    End Property


    Private _image_content As Image
    Public Property image_content() As Image
        Get
            Return _image_content
        End Get
        Set(ByVal value As Image)
            _image_content = value
        End Set
    End Property


    Private _retype_pass As String
    Public Property retype_pass() As String
        Get
            Return _retype_pass
        End Get
        Set(ByVal value As String)
            _retype_pass = value
        End Set
    End Property

    Private _positionList As String
    Public Property positionList() As String
        Get
            Return _positionList
        End Get
        Set(ByVal value As String)
            _positionList = value
        End Set
    End Property

    Private _Visible As Boolean
    Public Property Visible() As Boolean
        Get
            Return _Visible
        End Get
        Set(ByVal value As Boolean)
            _Visible = value
        End Set
    End Property

    Private _Tag As Object
    Public Property Tag() As Object
        Get
            Return _Tag
        End Get
        Set(ByVal value As Object)
            _Tag = value
        End Set
    End Property
End Class

