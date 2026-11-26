Imports BeautyDAL

Public Class ReportTables
    Public Shared dt手術使統計表 As New ReportDataSet.dt手術統計表DataTable
    Public Shared dt光療統計表 As New ReportDataSet.dt光療統計表DataTable
    Public Shared dt岩盤浴統計表 As New ReportDataSet.dt岩盤浴統計表DataTable
    Public Shared dt微整統計表 As New ReportDataSet.dt微整統計表DataTable
    Public Shared dt使用耗材統計表 As New ReportDataSet.dt使用耗材統計表DataTable
    Public Shared dt開刀房分紅當月實收 As New ReportDataSet.dt開刀房分紅當月實收DataTable
    Public Shared dt麻醉統計表 As New ReportDataSet.dt麻醉統計表DataTable
    Public Shared dt檢驗費用統計表 As New List(Of sp_Stat_ExamFeeResult)
    Public Shared dt護理師跟診統計 As New ReportDataSet.dt護理師跟診統計DataTable
    Public Shared dt美容師服務統計 As New ReportDataSet.dt美容師服務統計DataTable
    Public Shared dtREDO As New ReportDataSet.dtREDODataTable
    Public Shared dt醫師工獎 As New ReportDataSet.dt醫師工獎DataTable

    Public Shared dt美容師服務工獎 As New ReportDataSet.dt美容師服務工獎DataTable
    Public Shared dt護理師跟診工獎 As New ReportDataSet.dt護理師跟診工獎DataTable
    Public Shared dt護理師服務工獎 As New ReportDataSet.dt護理師服務工獎DataTable
    Public Shared SortedColumnName As String = ""
    Public Shared SortedIndicator As String = ""
    Public Shared SortedColumnName1 As String = ""
    Public Shared SortedIndicator1 As String = ""

    Public Shared dt低於底價訂單 As New List(Of v_SalePriceLowerBase)
    Public Shared dt開刀房季獎金 As New DataTable

    Public Shared dt配客業績統計 As New List(Of BeautyDAL.sp_GetCustomerDistributionSaleStatResult)
    Public Shared dt配客效益分析1 As New List(Of BeautyDAL.CustomerDistributeStat)
    Public Shared dt配客效益分析2 As New List(Of BeautyDAL.CustomerDistributeStat)

    Public Shared dt未手術訂單檢視 As New List(Of BeautyDAL.sp_GetOpNotStartedReviewResult)

    Public Shared dt到店客戶統計 As New List(Of BeautyDAL.sp_GetCustomerDistributionCustomerDateRangeInputResult)
End Class
