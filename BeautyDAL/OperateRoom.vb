Public Class OperateRoom

    Private _pkey_app As Guid
    Public Property pkey_app() As Guid
        Get
            Return _pkey_app
        End Get
        Set(ByVal value As Guid)
            _pkey_app = value
        End Set
    End Property

    Private _room_num As Integer
    Public Property room_num() As Integer
        Get
            Return _room_num
        End Get
        Set(ByVal value As Integer)
            _room_num = value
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
