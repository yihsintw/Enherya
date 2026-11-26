Imports BeautyDAL
Imports BeautyBase.Factory
Imports System.Text

Public Class RptFactory
    Class PrintFactory

    End Class
    Shared rptObj As RptFactory
    Shared Function instance() As RptFactory
        If rptObj Is Nothing Then
            rptObj = New RptFactory
        End If
        Return rptObj
    End Function

    Public Function GetNewCustomerStat(ByVal dateFrom As Date, ByVal dateEnd As Date) As List(Of rssp_GetNewCustomerStatResult)
        Using db As New BeautyDCDataContext(Factory.ConnStr)
            Dim qry = db.rssp_GetNewCustomerStat(dateFrom, dateEnd)
            Return qry.ToList()
        End Using
    End Function

    Public Function GetBalanceDailyReport(ByVal dateFrom As Date) As List(Of rssp_BalanceDailyReportResult)
        Using db As New BeautyDCDataContext(Factory.ConnStr)
            Dim qry = db.rssp_BalanceDailyReport(dateFrom)
            Return qry.ToList()
        End Using
    End Function

    Public Function GetCashBonus(ByVal yr As Integer, ByVal mn As Integer) As List(Of rssp_cash_bonusResult)
        Using db As New BeautyDCDataContext(Factory.ConnStr)
            Dim qry = db.rssp_cash_bonus(yr, mn)
            Return qry.ToList()
        End Using
    End Function

    Public Function GetRevenue_State(ByVal yr As Integer, ByVal mn As Integer) As List(Of rssp_Revenue_StatResult)
        Using db As New BeautyDCDataContext(Factory.ConnStr)
            Dim qry = db.rssp_Revenue_Stat(yr, mn)
            Return qry.ToList()
        End Using
    End Function

    Public Function GetProd_Sale_Monthly(ByVal yr As Integer, ByVal mn As Integer, ByVal endyr As Integer, ByVal endmn As Integer) As List(Of rssp_prod_sale_monthlyResult)
        Using db As New BeautyDCDataContext(Factory.ConnStr)
            Dim qry = db.rssp_prod_sale_monthly(yr, mn, endyr, endmn)
            Return qry.ToList()
        End Using
    End Function

    Public Function GetConsumeItemCostMonthly(ByVal yr As Integer, ByVal mn As Integer, ByVal endyr As Integer, ByVal endmn As Integer) As List(Of rssp_ConsumeItemCostMonthlyResult)
        Using db As New BeautyDCDataContext(Factory.ConnStr)
            Dim qry = db.rssp_ConsumeItemCostMonthly(yr, mn, endyr, endmn)
            Return qry.ToList()
        End Using
    End Function

    Public Function GetSelfProdCostMonthly(ByVal yr As Integer, ByVal mn As Integer, ByVal endyr As Integer, ByVal endmn As Integer) As List(Of rssp_SelfProdCostMonthlyResult)
        Using db As New BeautyDCDataContext(Factory.ConnStr)
            Dim qry = db.rssp_SelfProdCostMonthly(yr, mn, endyr, endmn)
            Return qry.ToList()
        End Using
    End Function

    Public Function GetInvoiceList(ByVal yr As Integer, ByVal mn As Integer, ByVal endyr As Integer, ByVal endmn As Integer) As List(Of rssp_invoice_listResult)
        Using db As New BeautyDCDataContext(Factory.ConnStr)
            Dim qry = db.rssp_invoice_list(yr, mn, endyr, endmn)
            Return qry.ToList()
        End Using
    End Function

    Public Function GetRevenue_Stat_Yr(ByVal yr As Integer) As List(Of rssp_Revenue_Stat_YrResult)
        Using db As New BeautyDCDataContext(Factory.ConnStr)
            Dim qry = db.rssp_Revenue_Stat_Yr(yr)
            Return qry.ToList()
        End Using
    End Function

    Public Function GetTotalPayment(ByVal dateFrom As Date) As List(Of rssp_getTotalPaymentResult)
        Using db As New BeautyDCDataContext(Factory.ConnStr)
            Dim qry = db.rssp_getTotalPayment(dateFrom)
            Return qry.ToList()
        End Using
    End Function

    Public Function GetPayableTotal(ByVal dateFrom As Date) As List(Of rssp_getPayableTotalResult)
        Using db As New BeautyDCDataContext(Factory.ConnStr)
            Dim qry = db.rssp_getPayableTotal(dateFrom)
            Return qry.ToList()
        End Using
    End Function

    Public Function GetClassSaleDetailMonthly(ByVal yr As Integer, ByVal mn As Integer, ByVal pt As String) As List(Of rssp_ClassSaleDetailResult)
        Dim ret As List(Of rssp_ClassSaleDetailResult)
        Using db As New BeautyDAL.BeautyDCDataContext(Factory.ConnStr)
            ret = db.rssp_ClassSaleDetail(yr, mn, pt).ToList()
        End Using
        Return ret
    End Function

    Function 未付清訂單明細(dateFrom As Date?, dateEnd As Date?, create_id As String) As List(Of rssp_VP_UnPayOrdReport_DateRangeResult)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.rssp_VP_UnPayOrdReport_DateRange(dateFrom, dateEnd, IIf(String.IsNullOrEmpty(create_id), Nothing, create_id)).ToList
            Return retVal
        End Using
    End Function

    Function 療程銷售清單(DateFrom As Nullable(Of Date), DateEnd As Nullable(Of Date), HealNo As String, HealItemNo As String, HealDetailNo As String) As List(Of rssp_VP_MonthlyHealItemsStatResult)
        Dim retVal As List(Of rssp_VP_MonthlyHealItemsStatResult) = Nothing


        If String.IsNullOrEmpty(HealNo) Then
            HealNo = Nothing
        End If
        If String.IsNullOrEmpty(HealItemNo) Then
            HealItemNo = Nothing
        End If
        If String.IsNullOrEmpty(HealDetailNo) Then
            HealDetailNo = Nothing
        End If
        Using db As New BeautyDCDataContext(ConnStr)
            Dim dteFrom As Object = Nothing
            Dim dteEnd As Object = Nothing
            If DateFrom.HasValue Then
                dteFrom = DateFrom.Value
            End If
            If DateEnd.HasValue Then
                dteEnd = DateEnd.Value
            End If

            retVal = db.rssp_VP_MonthlyHealItemsStat(dteFrom, dteEnd, HealNo, HealItemNo, HealDetailNo).ToList
            Return retVal
        End Using

        Return retVal
    End Function

    Function 療程銷售清單_實收(yr As Integer, mon As Integer, HealNo As String, HealItemNo As String, HealDetailNo As String) As List(Of rssp_VP_MonthlyHealItemsRealRecResult)
        Dim retVal As List(Of rssp_VP_MonthlyHealItemsRealRecResult) = Nothing


        If String.IsNullOrEmpty(HealNo) Then
            HealNo = Nothing
        End If
        If String.IsNullOrEmpty(HealItemNo) Then
            HealItemNo = Nothing
        End If
        If String.IsNullOrEmpty(HealDetailNo) Then
            HealDetailNo = Nothing
        End If
        Using db As New BeautyDCDataContext(ConnStr)
            'Dim dteFrom As Object = Nothing
            'Dim dteEnd As Object = Nothing
            'If DateFrom.HasValue Then
            '    dteFrom = DateFrom.Value
            'End If
            'If DateEnd.HasValue Then
            '    dteEnd = DateEnd.Value
            'End If

            retVal = db.rssp_VP_MonthlyHealItemsRealRec(yr, mon, HealNo, HealItemNo, HealDetailNo).ToList
            Return retVal
        End Using

        Return retVal
    End Function

    Function 療程銷售價格分析(DateFrom As Nullable(Of Date), DateEnd As Nullable(Of Date), HealNo As String, HealItemNo As String, HealDetailNo As String, ExcludePublic As Boolean) As List(Of rssp_VP_MonthlyHealItemsStat_BaseResult)
        Dim retVal As List(Of rssp_VP_MonthlyHealItemsStat_BaseResult) = Nothing


        If String.IsNullOrEmpty(HealNo) Then
            HealNo = Nothing
        End If
        If String.IsNullOrEmpty(HealItemNo) Then
            HealItemNo = Nothing
        End If
        If String.IsNullOrEmpty(HealDetailNo) Then
            HealDetailNo = Nothing
        End If
        Using db As New BeautyDCDataContext(ConnStr)
            Dim dteFrom As Object = Nothing
            Dim dteEnd As Object = Nothing
            If DateFrom.HasValue Then
                dteFrom = DateFrom.Value
            End If
            If DateEnd.HasValue Then
                dteEnd = DateEnd.Value
            End If

            retVal = db.rssp_VP_MonthlyHealItemsStat_Base(dteFrom, dteEnd, HealNo, HealItemNo, HealDetailNo, ExcludePublic).ToList
            Return retVal
        End Using

        Return retVal
    End Function

    Function 保養品銷售清單(DateFrom As Nullable(Of Date), DateEnd As Nullable(Of Date), RootPkey As Guid, CatPkey As Guid, Prod_No As String) As List(Of rssp_VP_MonthlyProdItemsStatResult)
        Dim retVal As List(Of rssp_VP_MonthlyProdItemsStatResult) = Nothing


        Dim RootItem As Object = Nothing
        If RootPkey <> Guid.Empty Then
            RootItem = RootPkey
        End If
        Dim CatItem As Object = Nothing
        If CatPkey <> Guid.Empty Then
            CatItem = CatPkey
        End If
        Dim ProdNo As Object = Nothing
        If Not String.IsNullOrEmpty(Prod_No) Then
            ProdNo = Prod_No
        End If
        Using db As New BeautyDCDataContext(ConnStr)
            Dim dteFrom As Object = Nothing
            Dim dteEnd As Object = Nothing
            If DateFrom.HasValue Then
                dteFrom = DateFrom.Value
            End If
            If DateEnd.HasValue Then
                dteEnd = DateEnd.Value
            End If

            retVal = db.rssp_VP_MonthlyProdItemsStat(dteFrom, dteEnd, RootItem, CatItem, ProdNo).ToList
            Return retVal
        End Using

        Return retVal
    End Function

    Function 保養品銷售清單_實收(yr As Integer, mon As Integer, RootPkey As Guid, CatPkey As Guid, Prod_No As String) As List(Of rssp_VP_MonthlyProdItemsRealRecResult)
        Dim retVal As List(Of rssp_VP_MonthlyProdItemsRealRecResult) = Nothing


        Dim RootItem As Object = Nothing
        If RootPkey <> Guid.Empty Then
            RootItem = RootPkey
        End If
        Dim CatItem As Object = Nothing
        If CatPkey <> Guid.Empty Then
            CatItem = CatPkey
        End If
        Dim ProdNo As Object = Nothing
        If Not String.IsNullOrEmpty(Prod_No) Then
            ProdNo = Prod_No
        End If
        Using db As New BeautyDCDataContext(ConnStr)
            'Dim dteFrom As Object = Nothing
            'Dim dteEnd As Object = Nothing
            'If DateFrom.HasValue Then
            '    dteFrom = DateFrom.Value
            'End If
            'If DateEnd.HasValue Then
            '    dteEnd = DateEnd.Value
            'End If

            retVal = db.rssp_VP_MonthlyProdItemsRealRec(yr, mon, RootItem, CatItem, ProdNo).ToList
            Return retVal
        End Using

        Return retVal
    End Function

    Function 保養品銷售價格分析(DateFrom As Nullable(Of Date), DateEnd As Nullable(Of Date), RootPkey As Guid, CatPkey As Guid, Prod_No As String, ExcludePublic As Boolean) As List(Of rssp_VP_MonthlyProdItemsStat_BaseResult)
        Dim retVal As List(Of rssp_VP_MonthlyProdItemsStat_BaseResult) = Nothing


        Dim RootItem As Object = Nothing
        If RootPkey <> Guid.Empty Then
            RootItem = RootPkey
        End If
        Dim CatItem As Object = Nothing
        If CatPkey <> Guid.Empty Then
            CatItem = CatPkey
        End If
        Dim ProdNo As Object = Nothing
        If Not String.IsNullOrEmpty(Prod_No) Then
            ProdNo = Prod_No
        End If
        Using db As New BeautyDCDataContext(ConnStr)
            Dim dteFrom As Object = Nothing
            Dim dteEnd As Object = Nothing
            If DateFrom.HasValue Then
                dteFrom = DateFrom.Value
            End If
            If DateEnd.HasValue Then
                dteEnd = DateEnd.Value
            End If

            retVal = db.rssp_VP_MonthlyProdItemsStat_Base(dteFrom, dteEnd, RootItem, CatItem, ProdNo, ExcludePublic).ToList
            Return retVal
        End Using

        Return retVal
    End Function


    Function 當日實收明細(DateFrom As Date) As List(Of rssp_VP_DailyIncomeReportResult)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.rssp_VP_DailyIncomeReport(DateFrom).ToList
            Return retVal
        End Using
    End Function

    Function 當月實收明細(YrMon As String, UserId As String) As List(Of rssp_VP_MonthlyIncomeReportResult)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.rssp_VP_MonthlyIncomeReport(YrMon, UserId).ToList
            Return retVal
        End Using
    End Function

    Function 手術療程查詢_依耗材(yr As Integer, mon As Integer, filter As List(Of prod_record)) As List(Of rssp_VP_MonthlyProdSearchResult)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New List(Of String)
            For Each item In filter
                sb.Add(String.Format("{0}{1}", item.prod_name, IIf(String.IsNullOrEmpty(item.prod_spec), "", "_" & item.prod_spec)))
            Next
            Dim strFilters As String = String.Join("|", sb.ToArray())
            Dim retVal = db.rssp_VP_MonthlyProdSearch(yr, mon, strFilters, "|").ToList
            Return retVal
        End Using
    End Function

    Function 手術執行查詢(Optional custId As String = "",
            Optional orderNum As String = "",
            Optional docId As String = "",
            Optional createId As String = "",
            Optional healItemNo As String = "",
            Optional execDateFrom As Date? = Nothing,
            Optional execDateEnd As Date? = Nothing,
            Optional orderDateFrom As Date? = Nothing,
            Optional orderDateEnd As Date? = Nothing,
                    Optional referralName As String = "",
                    Optional isRedo As Boolean = False) As List(Of rssp_VP_OpExecSearchResult)

        Dim retVal As New List(Of rssp_VP_OpExecSearchResult)
        Using db As New BeautyDCDataContext(ConnStr)
            db.CommandTimeout = 180
            Try
                db.Connection.Open()

                retVal = db.rssp_VP_OpExecSearch(custId,
                                                     orderNum,
                                                     docId,
                                                     createId,
                                                     healItemNo,
                                                     execDateFrom,
                                                     execDateEnd,
                                                     orderDateFrom,
                                                     orderDateEnd,
                                                     referralName,
                                                     isRedo).ToList


            Catch ex As Exception
            Finally
                db.Connection.Close()
            End Try

            Return retVal
        End Using
    End Function

    Function 當月實收明細_來自小編(YrMon As String, UserId As String) As List(Of rssp_VP_MonthlyIncomeReportResult)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.rssp_VP_MonthlyIncomeReport(YrMon, UserId).ToList
            Return retVal
        End Using
    End Function

    Function 當月實收明細_收款型態展開(YrMon As String, UserId As String) As List(Of rssp_VP_MonthlyIncomeReportDetailResult)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim yr As Integer = YrMon.Substring(0, 4)
            Dim mon As Integer = YrMon.Substring(4, 2)
            Dim retVal = db.rssp_VP_MonthlyIncomeReportDetail(yr, mon, UserId).ToList
            Return retVal
        End Using
    End Function

    Function 當月實收新舊客(yr As Integer, mon As Integer,
                     UserId As String, orderType As String) As List(Of rssp_VP_MonthlyNewOldCustPaymentResult)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.rssp_VP_MonthlyNewOldCustPayment(yr, mon).ToList()
            If Not String.IsNullOrEmpty(UserId) Then
                retVal = retVal.Where(Function(p) p.CreateId = UserId).ToList()
            End If
            If Not String.IsNullOrEmpty(orderType) Then
                Select Case orderType
                    Case "N"
                        retVal = retVal.Where(Function(p) p.NewCustOrder.HasValue AndAlso p.NewCustOrder.Value = True).ToList()
                    Case "O"
                        retVal = retVal.Where(Function(p) p.NewCustOrder.HasValue AndAlso p.NewCustOrder.Value = False).ToList()
                End Select
            End If
            Return retVal
        End Using
    End Function

    Function 當月認列新舊客(yr As Integer, mon As Integer,
                     Optional byPass As Boolean = False) _
                     As List(Of sp_getComm_SummSaleResult)

        Dim retVal As New List(Of sp_getComm_SummSaleResult)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.sp_getComm_SummSale(yr, mon, byPass).ToList()
        End Using
        Return retVal
    End Function

    Function 美容師工作週報表(empId As String, startDate As Date, endDAte As Date) As List(Of rssp_VP_WeeklyPractitionerReportResult)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.rssp_VP_WeeklyPractitionerReport(empId, startDate, endDAte).ToList
            Return retVal
        End Using
    End Function

    Function 每週手術統計(startDate As Date, endDAte As Date) As List(Of rssp_VP_WeeklyOperationReportResult)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.rssp_VP_WeeklyOperationReport(startDate, endDAte).ToList
            Return retVal
        End Using
    End Function
    Function 贈品統計(YrMon As String, UserId As String) As List(Of rssp_VP_MonthlyPremiumResult)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.rssp_VP_MonthlyPremium(YrMon, UserId).ToList
            Return retVal
        End Using
    End Function

    Function 公關統計(YrMon As String, UserId As String) As List(Of rssp_VP_MonthlyPubRelResult)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.rssp_VP_MonthlyPubRel(YrMon, UserId).ToList
            Return retVal
        End Using
    End Function

    Function 手術記錄(YrMon As String) As List(Of rssp_VP_MonthlyOperateLogsResult)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.rssp_VP_MonthlyOperateLogs(YrMon).ToList
            Return retVal
        End Using
    End Function

    Function 新客諮詢統計表(YrMon As String) As List(Of rssp_VP_MonthlyNewCustStat1Result)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.rssp_VP_MonthlyNewCustStat1(YrMon).ToList
            Return retVal
        End Using
    End Function

    Function 美容師新客成交統計表(YrMon As String) As List(Of rssp_VP_MonthlyPractitionerNewCustDeal1Result)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.rssp_VP_MonthlyPractitionerNewCustDeal1(YrMon).ToList
            Return retVal
        End Using
    End Function

    Function 新客諮詢來源分析表(YrMon As String) As List(Of rssp_VP_MonthlyNewCustSourceStatResult)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.rssp_VP_MonthlyNewCustSourceStat(YrMon).ToList
            Return retVal
        End Using
    End Function

    Function 潛在客戶到店分析表(YrMon As String) As List(Of rssp_VP_MonthlyPotentialCustArrivalStatResult)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.rssp_VP_MonthlyPotentialCustArrivalStat(YrMon).ToList
            Return retVal
        End Using
    End Function

    Function 潛在客戶諮詢統計表(YrMon As String) As List(Of rssp_VP_MonthlyPotentialCustStatResult)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.rssp_VP_MonthlyPotentialCustStat(YrMon).ToList
            Return retVal
        End Using
    End Function

    Function 美容師新客成交分析(YrMon As String) As List(Of rssp_VP_MonthlyPractitionerNewCustDealResult)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.rssp_VP_MonthlyPractitionerNewCustDeal(YrMon).ToList
            Return retVal
        End Using
    End Function

    Function 新客諮詢成交分析(YrMon As String) As List(Of rssp_VP_MonthlyNewCustDealResult)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.rssp_VP_MonthlyNewCustDeal(YrMon).ToList
            Return retVal
        End Using
    End Function

    Function 新客諮詢成交分析(yr As Integer, searchType As String, newCustType As String, onlineEditor As String) As List(Of rssp_VP_YearlyNewCustDealResult)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.rssp_VP_YearlyNewCustDeal(yr, searchType, newCustType, onlineEditor).ToList
            Return retVal
        End Using
    End Function

    Function 新客諮詢成交分析(yr As Integer, mon As Integer, searchType As String, newCustType As String, onlineEditor As String) As List(Of rssp_VP_MonthlyNewCustDeal_1Result)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.rssp_VP_MonthlyNewCustDeal_1(yr, mon, searchType, newCustType, onlineEditor).ToList
            Return retVal
        End Using
    End Function

#Region "新客諮詢成交率"
    Function 新客諮詢成交率(yr As Integer, mon As Integer, searchType As String, newCustType As String, onlineEditor As String, consultItem As String) As List(Of rssp_VP_MonthlyNewCustTransactionStatResult)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.rssp_VP_MonthlyNewCustTransactionStat(yr, mon, searchType, newCustType, onlineEditor, consultItem).ToList
            Return retVal
        End Using
    End Function
    Function 新客諮詢成交率_諮詢項目(yr As Integer, mon As Integer, searchType As String, newCustType As String, onlineEditor As String, showAll As Boolean) As List(Of rssp_VP_MonthlyNewCustTransactionStatByConsultItemResult)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.rssp_VP_MonthlyNewCustTransactionStatByConsultItem(yr, mon, searchType, newCustType, onlineEditor, showAll).ToList
            Return retVal
        End Using
    End Function
#End Region

    Function 當月新增訂單明細(YrMon As String) As List(Of rssp_VP_MonthlyNewOrderReportResult)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.rssp_VP_MonthlyNewOrderReport(YrMon).ToList
            Return retVal
        End Using
    End Function


    '年新增訂單實收明細
    Function 年新增訂單實收明細(Yr As Integer) As List(Of rssp_VP_YearlyOrderReportResult)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.rssp_VP_YearlyOrderReport(Yr).ToList
            Return retVal
        End Using
    End Function


    Function 年銷售統計依分類(Yr As Integer) As List(Of rssp_VP_YearlySaleStat_v1Result)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.rssp_VP_YearlySaleStat_v1(Yr).ToList
            Return retVal
        End Using
    End Function

    Function 月銷售統計依分類(YrMon As String) As List(Of rssp_VP_MonthlySalesStatResult)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.rssp_VP_MonthlySalesStat(YrMon).ToList
            Return retVal
        End Using
    End Function

    Function 重要銷售項目統計表(item_no As Integer, yr As Integer, mon As Integer) As List(Of rssp_VP_MonthlyCriticalItemsResult)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.rssp_VP_MonthlyCriticalItems(item_no, yr, mon).ToList
            Return retVal
        End Using
    End Function

    Function 當月轉介明細(yr As Integer, mon As Integer) As List(Of rssp_VP_MonthlyTransferResult)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.rssp_VP_MonthlyTransfer(yr, mon).ToList
            Return retVal
        End Using
    End Function

    Function 轉介查詢(dateFrom As Date?, dateEnd As Date?) As List(Of rssp_VP_QueryTransferResult)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.rssp_VP_QueryTransfer(dateFrom, dateEnd).ToList
            Return retVal
        End Using
    End Function

    Function 低於底價訂單查詢(dateFrom As Date?, dateEnd As Date?) As List(Of rssp_VP_OrdersBelowBasePriceResult)
        Dim retVal As New List(Of rssp_VP_OrdersBelowBasePriceResult)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.rssp_VP_OrdersBelowBasePrice(dateFrom, dateEnd).ToList
        End Using
        Return retVal
    End Function

    Function 年銷售統計依療程(Yr As Integer, heal_no As String, emp_id As String) As List(Of rssp_VP_YearlySalesStatByHealResult)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.rssp_VP_YearlySalesStatByHeal(Yr, heal_no, emp_id).ToList
            Return retVal
        End Using
    End Function

    Function 訂單完成分佈統計(Yr As Integer, empId As String) As List(Of rssp_VP_YearlyOrderCompleteStatResult)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.rssp_VP_YearlyOrderCompleteStat(Yr, empId).ToList
            Return retVal
        End Using
    End Function

    Function 新客再下單統計(Yr As Integer, empId As String) As List(Of rssp_VP_YearlyNewCustReorderStatResult)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.rssp_VP_YearlyNewCustReorderStat(Yr, empId).ToList
            Return retVal
        End Using
    End Function

    Function 新客資料查詢(dateFrom As Date, dateEnd As Date, empId As String) As List(Of rssp_VP_NewCustSearchResult)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.rssp_VP_NewCustSearch(dateFrom, dateEnd, empId).ToList
            Return retVal
        End Using
        'GetCustomerDistributions
    End Function

    Function uc客戶資料保留期限查詢(lastDate As Date, birthMonth As Integer?)
        Using db As New BeautyDCDataContext(ConnStr)
            db.CommandTimeout = 120

            Dim retVal = db.sp_CustInfoRetQry(lastDate, birthMonth).ToList
            Return retVal
        End Using
    End Function


    Function 新客資料查詢_小編(dateFrom As Date, dateEnd As Date) As List(Of rssp_VP_NewCustSearch_EditorResult)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.rssp_VP_NewCustSearch_Editor(dateFrom, dateEnd).ToList

            Return retVal
        End Using
        'GetCustomerDistributions
    End Function


    Function 月銷售統計依療程(YrMon As String, emp_id As String) As List(Of rssp_VP_MonthlySalesStatByHealResult)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.rssp_VP_MonthlySalesStatByHeal(YrMon, emp_id).ToList
            Return retVal
        End Using
    End Function

    Function 保養品耗材領貨明細(YrMon As String) As List(Of rssp_VP_MonthlyProdClaimResult)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.rssp_VP_MonthlyProdClaim(YrMon).ToList
            Return retVal
        End Using
    End Function

    Function 手刷單報表(dateFrom As Date, dateEnd As Date, HandSheet As String, Order As String) As List(Of rssp_VP_MonthlyHandSheetResult)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.rssp_VP_MonthlyHandSheet(dateFrom, dateEnd, Order, HandSheet).ToList
            Return retVal
        End Using
    End Function

    Function Get報表檢視權限(Optional emp_id As String = Nothing) As List(Of report_permission)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim lst As List(Of report_permission)
            If Not String.IsNullOrEmpty(emp_id) Then
                lst = db.report_permissions.Where(Function(p) p.emp_id = emp_id).ToList
            Else
                lst = db.report_permissions.ToList
            End If

            Return lst
        End Using
    End Function

    Function Update報表檢試權限設定(lst As List(Of report_permission)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            rs.IsSuccess = True
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qry = db.report_permissions.ToList
                db.report_permissions.DeleteAllOnSubmit(qry)
                db.report_permissions.InsertAllOnSubmit(lst)
                db.SubmitChanges()
            End Using
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Function Print調貨單(sheet_type As String, dateFrom As Date?, dateEnd As Date?) As List(Of v_print_coord)
        Dim retVal As New List(Of v_print_coord)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder
            sb.Append(" SELECT * FROM v_print_coord ")
            sb.Append(" WHERE ISNULL(is_completed, 0) = 1 ")
            sb.Append(String.Format(" AND sheet_type = '{0}' ", sheet_type))
            If dateFrom.HasValue Then
                sb.Append(String.Format(" AND CONVERT(date, update_date) >= '{0}' ", dateFrom.Value.ToString("yyyy/MM/dd")))
            End If
            If dateEnd.HasValue Then
                sb.Append(String.Format(" AND CONVERT(date, update_date) <= '{0}' ", dateEnd.Value.ToString("yyyy/MM/dd")))
            End If
            retVal = SQLtoLinqCollection(Of v_print_coord)(sb.ToString())
        End Using

        Return retVal
    End Function

    Public Function GetVP_TreatBalance(heal_no As String _
                                       , heal_item_no As String _
                                       , heal_part_no As String _
                                       , heal_detail_no As String _
                                       , ord_emp_id As String _
                                       , bal_filter As String _
                                       , OrdDateFrom As Date _
                                       , OrdDateEnd As Date) As List(Of rssp_VP_treat_balanceResult)
        Dim retVal As New List(Of rssp_VP_treat_balanceResult)
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                db.CommandTimeout = 180

                retVal = db.rssp_VP_treat_balance(heal_no,
                                                  heal_item_no,
                                                  heal_part_no,
                                                  heal_detail_no,
                                                  ord_emp_id,
                                                  bal_filter,
                                                  OrdDateFrom,
                                                  OrdDateEnd).ToList()
            End Using
        Catch ex As Exception

        End Try
        Return retVal.OrderBy(Function(p) p.ord_date).ToList()
    End Function

    Public Function GetVP_TreatBalanceDetail(heal_no As String _
                                       , heal_item_no As String _
                                       , heal_part_no As String _
                                       , heal_detail_no As String _
                                       , ord_emp_id As String _
                                       , bal_filter As String _
                                       , OrdDateFrom As Date _
                                       , OrdDateEnd As Date _
                                       , delayMonths As Integer) As List(Of rssp_VP_treat_balance_dtlResult)
        Dim retVal As New List(Of rssp_VP_treat_balance_dtlResult)
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                db.CommandTimeout = 180

                retVal = db.rssp_VP_treat_balance_dtl(OrdDateFrom,
                                                  OrdDateEnd,
                                                  delayMonths,
                                                  heal_no,
                                                  heal_item_no,
                                                  heal_part_no,
                                                  heal_detail_no,
                                                  ord_emp_id,
                                                  bal_filter
                                                 ).ToList()
            End Using
        Catch ex As Exception

        End Try
        Return retVal.OrderBy(Function(p) p.ord_date).ToList()
    End Function

    Public Function GetVP_TreatConsume(heal_no As String _
                                       , heal_item_no As String _
                                       , heal_part_no As String _
                                       , heal_detail_no As String _
                                       , ord_emp_id As String _
                                       , bal_filter As String _
                                       , OrdDateFrom As Date _
                                       , OrdDateEnd As Date _
                                       , doctorId As String _
                                       , hasFacialCopyright As Boolean?) As List(Of rssp_VP_Treat_ConsumeResult)
        Dim retVal As New List(Of rssp_VP_Treat_ConsumeResult)
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                db.CommandTimeout = 180
                retVal = db.rssp_VP_Treat_Consume(heal_no,
                                                  heal_item_no,
                                                  heal_part_no,
                                                  heal_detail_no,
                                                  ord_emp_id,
                                                  bal_filter,
                                                  OrdDateFrom,
                                                  OrdDateEnd, doctorId, hasFacialCopyright).ToList()
            End Using
        Catch ex As Exception

        End Try
        Return retVal.OrderBy(Function(p) p.last_execute_date).ToList()
    End Function

    Public Function GetYearlyTreatPerfStatAna(yr As Integer _
                                            , heal_no As String _
                                       , heal_item_no As String _
                                       , ord_emp_id As String
                                       ) As List(Of rssp_VP_YearlyTreatPerfStatAnalResult)
        Dim retVal As New List(Of rssp_VP_YearlyTreatPerfStatAnalResult)
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                db.CommandTimeout = 180
                retVal = db.rssp_VP_YearlyTreatPerfStatAnal(yr,
                                                            heal_no,
                                                            heal_item_no,
                                                            ord_emp_id).ToList()
            End Using
        Catch ex As Exception

        End Try
        Return retVal.OrderBy(Function(p) p.item_no).ToList()
    End Function

    Public Function Get_VP_MonthlyHealUseStat(startYear as Integer, _
                                              startMonth As Integer, _
                                              endYear As Integer, _
                                              endMonth As Integer) As List(Of rssp_VP_MonthlyHealUseStatResult)

        Dim ret As New List(Of rssp_VP_MonthlyHealUseStatResult)
        Using db As New BeautyDCDataContext(ConnStr)
            ret = db.rssp_VP_MonthlyHealUseStat(startYear,startMonth,endYear,endMonth).ToList()
        End Using
        Return ret
    End Function
End Class
