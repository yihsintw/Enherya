Public Class ucYear

#Region "Events"
    Public Event CurrentValueChanged(sender As Object)
    Public Event YearValueChanged(sender As Object, e As EventArgs)
#End Region

    Public Property SizeInPoints As Single
        Get
            Return cbxYear.Appearance.FontData.SizeInPoints
        End Get
        Set(value As Single)
            cbxYear.Appearance.FontData.SizeInPoints = value
        End Set
    End Property

    Private _datavalue As Date

    Public Property Year() As Integer
        Get
            Return cbxYear.Value
        End Get
        Set(ByVal value As Integer)
            cbxYear.Value = value
        End Set
    End Property

    Public ReadOnly Property DateFrom As Date
        Get
            Dim d As New Date(cbxYear.Value, 1, 1)
            Return d
        End Get
    End Property
    Public ReadOnly Property dateEnd As Date
        Get
            Dim d As New Date(cbxYear.Value, 12, 31)
            Return d
        End Get
    End Property

    Public Sub New()
        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

        SetPermissionType(enuPermissionType.Limited)
    End Sub

    Public Function GetFirstDayOfTheMonth() As Date?
        Dim dte As Date = DateFrom
        Return dte
    End Function

    Public Function GetLastDayOfTheMonth() As Date
        Dim dte As Date = dateEnd
    End Function

    Private Sub txtYear_ValueChanged(sender As Object, e As EventArgs)
        RaiseEvent CurrentValueChanged(Me)
        RaiseEvent YearValueChanged(sender, e)
    End Sub

    Private Sub ucYear_Load(sender As Object, e As EventArgs) Handles Me.Load

    End Sub

    Public Property PermissionType As enuPermissionType = enuPermissionType.Limited

    Public Overrides Sub SetPermissionType(permType As enuPermissionType, Optional allowNull As Boolean = False)
        PermissionType = permType
        Dim ds As New List(Of LookupString)
        Dim d As Date = DateTime.Today
        Dim cYear As Integer = d.Year
        Dim minYear As Integer = 2010
        Select Case PermissionType
            Case enuPermissionType.Full


                For i As Integer = cYear To minYear Step -1
                    ds.Add(New LookupString() With {.code = i, .descr = i})
                Next
            Case Else
                For i As Integer = cYear To cYear - 1 Step -1
                    ds.Add(New LookupString() With {.code = i, .descr = i})
                Next
        End Select
        cbxYear.DataSource = ds
        cbxYear.DisplayMember = "descr"
        cbxYear.ValueMember = "code"
        cbxYear.Update()
        cbxYear.Value = cYear
    End Sub
End Class
