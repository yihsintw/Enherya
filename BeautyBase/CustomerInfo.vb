Imports BeautyDAL
Public Class CustomerInfo

    Private _instance As customer
    Public Property instance() As customer
        Get
            Return _instance
        End Get
        Set(ByVal value As customer)
            _instance = value
        End Set
    End Property
End Class
