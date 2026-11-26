Public Class IndexedCustomer
    Private _cust_id As String
    Public Property cust_id() As String
        Get
            Return _cust_id
        End Get
        Set(ByVal value As String)
            _cust_id = value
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
    Private _file_count As Integer
    Public Property file_count() As Integer
        Get
            Return _file_count
        End Get
        Set(ByVal value As Integer)
            _file_count = value
        End Set
    End Property

    Private _birthday As Date?
    Public Property birthday() As Date?
        Get
            Return _birthday
        End Get
        Set(ByVal value As Date?)
            _birthday = value
        End Set
    End Property
End Class
