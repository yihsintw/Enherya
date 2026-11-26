Public Class TreatCount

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

    Private _treat_count As Integer
    Public Property treat_count() As Integer
        Get
            Return _treat_count
        End Get
        Set(ByVal value As Integer)
            _treat_count = value
        End Set
    End Property

    Private _amount As Integer
    Public Property amount() As Integer
        Get
            Return _amount
        End Get
        Set(ByVal value As Integer)
            _amount = value
        End Set
    End Property

    Private _perc As Double
    Public Property perc() As Double
        Get
            Return _perc
        End Get
        Set(ByVal value As Double)
            _perc = value
        End Set
    End Property

    Private _total_amount As Integer
    Public Property total_amount() As Integer
        Get
            Return _total_amount
        End Get
        Set(ByVal value As Integer)
            _total_amount = value
        End Set
    End Property
End Class
