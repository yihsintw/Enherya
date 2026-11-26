Imports BeautyBase
Imports BeautyDAL
Imports BeautyBase.Factory
Public Class ReportFactory
    Shared _instance As ReportFactory
    Shared Function instance() As ReportFactory
        If _instance Is Nothing Then
            _instance = New ReportFactory
        End If
        Return _instance
    End Function

    public Function 訂單完成狀況(yr As Integer, mon As Integer, empId As string) As List(Of rssp_VP_MonthlyOrderCompleteStatusResult)
        Using db As New BeautyDCDataContext(ConnStr)
            return db.rssp_VP_MonthlyOrderCompleteStatus(yr, mon, empId).ToList()
        End Using
    End Function

    Function 未付清訂單明細(yyyymm As String, create_id As String) As List(Of rssp_VP_UnPayOrdReportResult)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.rssp_VP_UnPayOrdReport(yyyymm, create_id).ToList()
            Return retVal
        End Using
    End Function
    Class 客戶資訊
        Public Shared Property dt肖像權客戶 As List(Of customer)
        Public Shared Property dt肖像權客戶H As List(Of customer)
    End Class

    Class 業績獎金個表
        Private Shared _dt收現 As DataTable
        Public Shared Property dt收現() As DataTable
            Get
                Return _dt收現
            End Get
            Set(ByVal value As DataTable)
                _dt收現 = value
            End Set
        End Property

        Private Shared _dt轉介 As DataTable
        Public Shared Property dt轉介() As DataTable
            Get
                Return _dt轉介
            End Get
            Set(ByVal value As DataTable)
                _dt轉介 = value
            End Set
        End Property

        Private Shared _dt績效 As DataTable
        Public Shared Property dt績效() As DataTable
            Get
                Return _dt績效
            End Get
            Set(ByVal value As DataTable)
                _dt績效 = value
            End Set
        End Property

        Public Shared Property dt績效_權重() As DataTable

        Private Shared _dt操作 As DataTable
        Public Shared Property dt操作() As DataTable
            Get
                Return _dt操作
            End Get
            Set(ByVal value As DataTable)
                _dt操作 = value
            End Set
        End Property

        Private Shared _dt重要銷售項目_1 As DataTable
        Public Shared Property dt重要銷售項目_1() As DataTable
            Get
                Return _dt重要銷售項目_1
            End Get
            Set(ByVal value As DataTable)
                _dt重要銷售項目_1 = value
            End Set
        End Property

        Private Shared _dt重要銷售項目_2 As DataTable
        Public Shared Property dt重要銷售項目_2() As DataTable
            Get
                Return _dt重要銷售項目_2
            End Get
            Set(ByVal value As DataTable)
                _dt重要銷售項目_2 = value
            End Set
        End Property

    End Class
    Class 獎金總表
        Public Shared Property dt業績獎金 As List(Of CompanyGroupPerformance)
        Public Shared Property dt業績獎金_ov As List(Of CompanyGroupPerformance_ov)
        Public Shared Property dt轉介獎金 As List(Of CompanyGroupReferral)
        Public Shared Property dt工作獎金 As List(Of CompanyGroupOperation)
        Public Shared Property dt醫師獎金 As List(Of CompanyGroupOperation)

        Public Shared Property dt盟鑫 As List(Of sp_GetCompanyGroupAllResult)
        Public Shared Property dt映華 As List(Of sp_GetCompanyGroupAllResult)
        Public Shared Property dt媛緹美 As List(Of sp_GetCompanyGroupAllResult)
        Public Shared Property dt元和雅國際 As List(Of sp_GetCompanyGroupAllResult)

        Public Shared Property dtZhiZhen As List(Of sp_GetCompanyGroupAllResult)
        Public Shared Property dtJueBao As List(Of sp_GetCompanyGroupAllResult)

        Public Shared Property dt台北 As List(Of sp_GetCompanyGroupAllResult)
        Public Shared Property dt高雄 As List(Of sp_GetCompanyGroupAllResult)
        Public Shared Property dt台南 As List(Of sp_GetCompanyGroupAllResult)
    End Class

    Class 業績獎金總表
        Public Shared Property dt業績總表 As DataTable
        Public Shared Property dt業績總表_權重 As DataTable
        Public Shared Property dt業績總表明細 As DataTable
        Public Shared Property dt轉介電腦 As DataTable

        Public Shared Property dt轉介發放清單 As List(Of sp_GetReferralBonusListResult)




        Public Shared Property dt轉介發放客訴清單 As List(Of sp_GetReferralComplaintListResult)

        Private Shared _dt重要銷售項目1 As DataTable
        Public Shared Property dt重要銷售項目1() As DataTable
            Get
                Return _dt重要銷售項目1
            End Get
            Set(ByVal value As DataTable)
                _dt重要銷售項目1 = value
            End Set
        End Property
        Private Shared _dt重要銷售項目2 As DataTable
        Public Shared Property dt重要銷售項目2() As DataTable
            Get
                Return _dt重要銷售項目2
            End Get
            Set(ByVal value As DataTable)
                _dt重要銷售項目2 = value
            End Set
        End Property

        Private Shared _dt轉介修正 As DataTable
        Public Shared Property dt轉介修正() As DataTable
            Get
                Return _dt轉介修正
            End Get
            Set(ByVal value As DataTable)
                _dt轉介修正 = value
            End Set
        End Property

        Private Shared _dt轉介修正個人 As DataTable
        Public Shared Property dt轉介修正個人() As DataTable
            Get
                Return _dt轉介修正個人
            End Get
            Set(ByVal value As DataTable)
                _dt轉介修正個人 = value
            End Set
        End Property
        Public Shared Property dt個人淨業績() As List(Of sp_getComm_SummSaleResult)

        Public Shared Property dt個人淨業績_權重() As List(Of sp_getComm_SummSaleWResult)

        Public Shared Property dt店經理業績() As DataTable

        Public Shared Property dt所有人員績效統計() As List(Of sp_getComm_SummSaleResult)

        Private Shared _dt店績理業績1 As DataTable
        Public Shared Property dt店經理業績1() As DataTable
            Get
                Return _dt店績理業績1
            End Get
            Set(ByVal value As DataTable)
                _dt店績理業績1 = value
            End Set
        End Property


    End Class
End Class
