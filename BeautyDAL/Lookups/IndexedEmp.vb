Public Class IndexedEmp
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
    Private _file_count As Integer
    Public Property file_count() As Integer
        Get
            Return _file_count
        End Get
        Set(ByVal value As Integer)
            _file_count = value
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
