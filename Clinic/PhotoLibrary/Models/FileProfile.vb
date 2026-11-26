Public Class FileProfile
    Private _toc_id As Integer
    Public Property toc_id() As Integer
        Get
            Return _toc_id
        End Get
        Set(ByVal value As Integer)
            _toc_id = value
        End Set
    End Property

    Private _directory_path As String
    Public Property directory_path() As String
        Get
            Return _directory_path
        End Get
        Set(ByVal value As String)
            _directory_path = value
        End Set
    End Property

    Private _file_name As String
    Public Property file_name() As String
        Get
            Return _file_name
        End Get
        Set(ByVal value As String)
            _file_name = value
        End Set
    End Property








End Class
