Public Class ucYearSeason
#Region "Events"
    Public Event CurrentValueChanged(sender As Object)
    Public Event YearValueChanged(sender As Object, e As EventArgs)
#End Region

    Public Enum enuPermissionType
        Full
        Limited
    End Enum

    Public Property OpenFullPermission As Boolean = False

    Public Property SizeInPoints As Single
        Get
            Return cbxSeason.Appearance.FontData.SizeInPoints
        End Get
        Set(value As Single)
            txtYear.Appearance.FontData.SizeInPoints = value
            cbxSeason.Appearance.FontData.SizeInPoints = value
        End Set
    End Property

    Public Property Year() As Integer
        Get
            Return txtYear.Value
        End Get
        Set(ByVal value As Integer)
            txtYear.Value = value
        End Set
    End Property

    Public Property Season() As Integer
        Get
            Return cbxSeason.Value
        End Get
        Set(ByVal value As Integer)
            cbxSeason.Value = value
        End Set
    End Property

    Public ReadOnly Property DateFrom As Date
        Get
            Dim d As Date
            Select Case Season
                Case 1
                    d = New Date(txtYear.Value, 1, 1)
                Case 2
                    d = New Date(txtYear.Value, 4, 1)
                Case 3
                    d = New Date(txtYear.Value, 7, 1)
                Case 4
                    d = New Date(txtYear.Value, 9, 1)
            End Select

            Return d
        End Get
    End Property
    Public ReadOnly Property dateEnd As Date
        Get
            Dim d As Date
            Select Case Season
                Case 1
                    d = New Date(txtYear.Value, 3, 1).AddMonths(1).AddDays(-1)
                Case 2
                    d = New Date(txtYear.Value, 6, 1).AddMonths(1).AddDays(-1)
                Case 3
                    d = New Date(txtYear.Value, 9, 1).AddMonths(1).AddDays(-1)
                Case 4
                    d = New Date(txtYear.Value, 12, 1).AddMonths(1).AddDays(-1)
            End Select

            Return d
        End Get
    End Property

    Public Sub New()
        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

        SetPermissionType(enuPermissionType.Limited)
    End Sub

    Public Function GetFirstDayOfTheSeason() As Date?
        Dim dte As Date = DateFrom
        Return dte
    End Function

    Public Function GetLastDayOfTheSeason() As Date
        Dim dte As Date = dateEnd
        Return dte
    End Function

    Public Event SeasonSelectChangeCommitted(sender As Object, e As EventArgs)
    Private Sub cbxSeason_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cbxSeason.SelectionChangeCommitted
        If PermissionType = ucYearMonth.enuPermissionType.Limited Then
            Dim y As Integer = DateTime.Today.Year
            Dim mon As Integer = DateTime.Today.Month
            Dim currentSeason As Integer = 1
            If mon <= 3 Then
                currentSeason = 1
            ElseIf mon >= 4 AndAlso mon <= 6 Then
                currentSeason = 2
            ElseIf mon >= 7 AndAlso mon <= 9 Then
                currentSeason = 3
            ElseIf mon >= 10 AndAlso mon <= 12 Then
                currentSeason = 4
            End If

            If currentSeason <= 2 Then
                If Season >= 3 AndAlso Season() <= 4 Then
                    txtYear.Value = y - 1
                Else
                    txtYear.Value = y
                End If
            End If
        End If

        RaiseEvent CurrentValueChanged(Me)
        RaiseEvent SeasonSelectChangeCommitted(sender, e)
    End Sub

    Private Sub txtYear_ValueChanged(sender As Object, e As EventArgs) Handles txtYear.ValueChanged
        RaiseEvent CurrentValueChanged(Me)
        RaiseEvent YearValueChanged(sender, e)
    End Sub

    Private Sub ucYearSeason_Load(sender As Object, e As EventArgs) Handles Me.Load
        PermissionType = enuPermissionType.Limited
    End Sub

    Public Property PermissionType As enuPermissionType = enuPermissionType.Limited

    Public Property AllowNull As Boolean = False

    Public Sub SetPermissionType(permType As enuPermissionType)
        Dim d As Date = DateTime.Now
        Year = d.Year
        Dim mon As Integer = d.Month
        Dim currentSeason As Integer = 1
        If mon <= 3 Then
            currentSeason = 1
        ElseIf mon >= 4 AndAlso mon <= 6 Then
            currentSeason = 2
        ElseIf mon >= 7 AndAlso mon <= 9 Then
            currentSeason = 3
        ElseIf mon >= 10 AndAlso mon <= 12 Then
            currentSeason = 4
        End If


        PermissionType = permType
        Dim ds As New List(Of LookupString)

        Select Case PermissionType
            Case enuPermissionType.Full
                txtYear.Enabled = True

                For i As Integer = 4 To 1 Step -1
                    ds.Add(New LookupString() With {.code = i, .descr = i})
                Next
            Case Else
                txtYear.Enabled = False

                Select Case currentSeason
                    Case 1
                        ds.Add(New LookupString() With {.code = 1, .descr = 1})
                        ds.Add(New LookupString() With {.code = 4, .descr = 4})
                        ds.Add(New LookupString() With {.code = 3, .descr = 3})
                    Case 2
                        ds.Add(New LookupString() With {.code = 2, .descr = 2})
                        ds.Add(New LookupString() With {.code = 1, .descr = 1})
                        ds.Add(New LookupString() With {.code = 4, .descr = 4})
                    Case 3
                        ds.Add(New LookupString() With {.code = 3, .descr = 3})
                        ds.Add(New LookupString() With {.code = 2, .descr = 2})
                        ds.Add(New LookupString() With {.code = 1, .descr = 1})
                    Case 4
                        ds.Add(New LookupString() With {.code = 4, .descr = 4})
                        ds.Add(New LookupString() With {.code = 3, .descr = 3})
                        ds.Add(New LookupString() With {.code = 2, .descr = 2})
                End Select
        End Select
        cbxSeason.DataSource = ds
        cbxSeason.DisplayMember = "descr"
        cbxSeason.ValueMember = "code"

        cbxSeason.Update()

        txtYear.Value = d.Year
        cbxSeason.Value = currentSeason
    End Sub

End Class
