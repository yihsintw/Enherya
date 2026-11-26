Imports BeautyDAL

Public Class CurrentCustomer

    Shared _instance As CurrentCustomer = Nothing

    ''' <summary>
    ''' 取得目前使用者物件
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function instance() As CurrentCustomer
        If _instance Is Nothing Then
            _instance = New CurrentCustomer
        End If
        Return _instance
    End Function


    Private _custInfo As CustomerInfo
    Public Property CustInfo() As CustomerInfo
        Get
            Return _custInfo
        End Get
        Set(ByVal value As CustomerInfo)
            _custInfo = value
        End Set
    End Property

    Public Sub ClearCustomerInfo()
        CustInfo = Nothing
    End Sub

    Public Function HasCustomerInfo() As Boolean
        Return Not IsNothing(CustInfo)
    End Function

    Public Function LoadCustomerInfo(ByVal cust_id As String) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            CustInfo = New CustomerInfo
            CustInfo.instance = CustFactory.instance.GetCustomer(cust_id)
            If CustInfo.instance IsNot Nothing Then
                rs.IsSuccess = True
                rs.Tag = CustInfo
            Else
                Throw New Exception("找不到客戶資訊")
            End If
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
            rs.Tag = Nothing
        End Try
        Return rs
    End Function

End Class
