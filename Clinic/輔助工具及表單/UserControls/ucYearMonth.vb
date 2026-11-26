Public Class ucYearMonth

#Region "Events"
    Public Event CurrentValueChanged(sender As Object)
    Public Event YearValueChanged(sender As Object, e As EventArgs)
#End Region

    Public Property SizeInPoints As Single
        Get
            Return cbxMonth.Appearance.FontData.SizeInPoints
        End Get
        Set(value As Single)
            txtYear.Appearance.FontData.SizeInPoints = value
            cbxMonth.Appearance.FontData.SizeInPoints = value
        End Set
    End Property

    Public Property DataValue As Object
        Get
            If Not String.IsNullOrEmpty(txtYear.Text) AndAlso cbxMonth.Value IsNot Nothing Then
                Dim strDate As String = String.Format("{0}/{1}/01", txtYear.Text, cbxMonth.Value)
                Dim dte As Date
                If Date.TryParse(strDate, dte) Then
                    Return dte
                Else
                    Return Nothing
                End If

            Else
                Return Nothing
            End If
        End Get
        Set(value As Object)
            If value IsNot Nothing Then
                Dim dte As Date
                If Date.TryParse(value, dte) Then
                    Year = dte.Year
                    Month = dte.Month
                Else
                    Year = Nothing
                    Month = Nothing
                End If
            End If
        End Set
    End Property

    'Public Property DataValue As Object
    '    Get
    '        If Not String.IsNullOrEmpty(txtYear.Text) AndAlso cbxMonth.Value IsNot Nothing Then
    '            Dim strDate As String = String.Format("{0}/{1}/01", txtYear.Text, cbxMonth.Value)
    '            Dim dte As Date
    '            If Date.TryParse(strDate, dte) Then
    '                Return dte
    '            Else
    '                Return Nothing
    '            End If

    '        Else
    '            Return Nothing
    '        End If
    '    End Get
    '    Set(value As Object)
    '        If value IsNot Nothing Then
    '            Dim dte As Date
    '            If Date.TryParse(value, dte) Then
    '                txtYear.Text = dte.Year
    '                cbxMonth.Value = dte.Month
    '            End If
    '        End If
    '    End Set
    'End Property


    'Public Property DataValue() As Date?
    '    Get
    '        Try
    '            If Not String.IsNullOrEmpty(txtYear.Value) AndAlso Not String.IsNullOrEmpty(cbxMonth.Value) Then
    '                Dim dte As Date
    '                Dim strDate As String = String.Format("{0}/{1}/01", txtYear.Text, cbxMonth.Value)
    '                If DateTime.TryParse(strDate, dte) Then
    '                    Return dte
    '                Else
    '                    Return Nothing
    '                End If
    '            Else
    '                Return Nothing
    '            End If
    '        Catch ex As Exception
    '            Return Nothing
    '        End Try

    '    End Get
    '    Set(ByVal value As Date?)
    '        If value.HasValue Then
    '            txtYear.Value = value.Value.Year
    '            cbxMonth.Value = value.Value.Month
    '        End If
    '    End Set
    'End Property

    Public Property Year() As Integer?
        Get
            If Not String.IsNullOrEmpty(txtYear.Text) Then
                Dim yr As Integer
                If Integer.TryParse(txtYear.Text, yr) Then
                    Return yr
                Else
                    Return Nothing
                End If
            Else
                Return Nothing
            End If

        End Get
        Set(ByVal value As Integer?)
            If value.HasValue Then
                txtYear.Text = value.Value
            Else
                txtYear.Text = String.Empty
            End If

        End Set
    End Property

    Public Property Month() As Integer?
        Get
            If Not String.IsNullOrEmpty(cbxMonth.Value IsNot Nothing) Then
                Dim mon As Integer
                If Integer.TryParse(cbxMonth.Value, mon) Then
                    Return mon
                Else
                    Return Nothing
                End If
            Else
                Return Nothing
            End If

        End Get
        Set(ByVal value As Integer?)
            If value.HasValue Then
                cbxMonth.Value = value.Value
            Else
                cbxMonth.Value = Nothing
            End If

        End Set
    End Property

    Public ReadOnly Property DateFrom As Date?
        Get
            Dim d As Date
            If Not String.IsNullOrEmpty(txtYear.Text) AndAlso cbxMonth.Value IsNot Nothing Then
                Dim strDate As String = String.Format("{0}/{1}/01", txtYear.Text, cbxMonth.Value)
                If Date.TryParse(strDate, d) Then
                    Return d
                Else
                    Return Nothing
                End If
            End If
        End Get
    End Property
    Public ReadOnly Property dateEnd As Date?
        Get
            Dim d As Date
            If Not String.IsNullOrEmpty(txtYear.Text) AndAlso cbxMonth.Value IsNot Nothing Then
                Dim strDate As String = String.Format("{0}/{1}/01", txtYear.Text, cbxMonth.Value)
                If Date.TryParse(strDate, d) Then
                    Return d.AddMonths(1).AddDays(-1)
                Else
                    Return Nothing
                End If
            End If
        End Get
    End Property

    Public Sub New()
        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

        SetPermissionType(enuPermissionType.Limited)
    End Sub

    Public ReadOnly Property OpenDateRange As Boolean
        Get
            If String.IsNullOrEmpty(GetYyyyMm) Then
                Return True
            Else
                Return False
            End If
        End Get
    End Property
    Public Function GetYyyyMm() As String
        Dim yyyyMM As String = ""
        If Year.HasValue AndAlso Month.HasValue Then
            yyyyMM = String.Format("{0}{1}", Year.ToString(), Month.ToString().PadLeft(2, "0"))
        End If

        Return yyyyMM
    End Function

    Public Function GetFirstDayOfTheMonth() As Date?
        Dim dte As Date
        If Month > 0 Then
            dte = New Date(Year, Month, 1)
        Else
            Select Case PermissionType
                Case ucYearMonth.enuPermissionType.Limited
                    Dim preDate = DateTime.Now.AddMonths(-2)
                    dte = New Date(preDate.Year, preDate.Month, 1)
                Case Else
                    dte = New Date(Year, 1, 1)
            End Select
        End If
        Return dte
    End Function

    Public Function GetLastDayOfTheMonth() As Date
        Dim dte As Date
        If Month > 0 Then
            dte = New Date(Year, Month, 1).AddMonths(1).AddDays(-1)
        Else
            Select Case PermissionType
                Case ucYearMonth.enuPermissionType.Limited
                    Dim nDate = DateTime.Now
                    dte = New Date(nDate.Year, nDate.Month, 1).AddMonths(1).AddDays(-1)
                Case Else
                    dte = New Date(Year, 12, 31)
            End Select
        End If
        Return dte
    End Function

    Public Event MonthSelectChangeCommitted(sender As Object, e As EventArgs)
    Private Sub cbxMonth_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cbxMonth.SelectionChangeCommitted
        If PermissionType = ucYearMonth.enuPermissionType.Limited Then
            Dim y As Integer = DateTime.Today.Year
            Dim m As Integer = DateTime.Today.Month
            If m <= 2 Then
                If Month >= 11 AndAlso Month <= 12 Then
                    txtYear.Value = y - 1
                Else
                    txtYear.Value = y
                End If
            End If
        End If

        RaiseEvent CurrentValueChanged(Me)
        RaiseEvent MonthSelectChangeCommitted(sender, e)
    End Sub

    Private Sub txtYear_ValueChanged(sender As Object, e As EventArgs) Handles txtYear.ValueChanged
        RaiseEvent CurrentValueChanged(Me)
        RaiseEvent YearValueChanged(sender, e)
    End Sub

    Private Sub ucYearMonth_Load(sender As Object, e As EventArgs) Handles Me.Load

    End Sub

    Public Property PermissionType As enuPermissionType = enuPermissionType.Limited

    Public Property AllowNull As Boolean = False

    Public Overrides Sub SetPermissionType(permType As enuPermissionType, Optional allowNull As Boolean = False)
        Me.AllowNull = allowNull
        PermissionType = permType
        Dim ds As New List(Of LookupString)
        If allowNull Then
            ds.Add(New LookupString() With {.code = 0, .descr = "全部"})
        End If
        Select Case PermissionType
            Case enuPermissionType.Full
                txtYear.Enabled = True

                For i As Integer = 12 To 1 Step -1
                    ds.Add(New LookupString() With {.code = i, .descr = i})
                Next
            Case Else
                Year = DateTime.Now.Year
                txtYear.Enabled = False
                Dim d As Date = DateTime.Now
                Dim mon As Integer = d.Month
                If mon > 2 Then
                    For i As Integer = mon To mon - 2 Step -1
                        ds.Add(New LookupString() With {.code = i, .descr = i})
                    Next
                Else
                    ds.Add(New LookupString() With {.code = mon, .descr = mon})
                    Select Case mon
                        Case 2
                            ds.Add(New LookupString() With {.code = 1, .descr = 1})
                            ds.Add(New LookupString() With {.code = 12, .descr = 12})
                        Case 1
                            ds.Add(New LookupString() With {.code = 12, .descr = 12})
                            ds.Add(New LookupString() With {.code = 11, .descr = 11})
                    End Select
                End If

        End Select
        cbxMonth.DataSource = ds
        cbxMonth.DisplayMember = "descr"
        cbxMonth.ValueMember = "code"
        cbxMonth.Update()

        txtYear.Value = DateTime.Now.Year
        cbxMonth.Value = DateTime.Now.Month

    End Sub

    Public Sub Disabled()
        txtYear.ReadOnly = True
        cbxMonth.ReadOnly = True
    End Sub
End Class
