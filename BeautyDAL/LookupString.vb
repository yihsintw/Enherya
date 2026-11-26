Public Class LookupString
    Private _code As Object
    Public Property code() As Object
        Get
            Return _code
        End Get
        Set(ByVal value As Object)
            _code = value
        End Set
    End Property

    Private _descr As String
    Public Property descr() As String
        Get
            Return _descr
        End Get
        Set(ByVal value As String)
            _descr = value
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
