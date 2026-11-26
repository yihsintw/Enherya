Public Class ucYearMonthOpt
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

    Public Function HasValue() As Boolean
        If Year.HasValue AndAlso Month.HasValue Then
            Return True
        Else
            Return False
        End If
    End Function
    Public Sub New()

        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        'txtYear.Text = DateTime.Today.Year
        'cbxMonth.Value = DateTime.Today.Month
    End Sub

    Public Function GetYyyyMm() As String
        Return String.Format("{0}{1}", Year.ToString(), Month.ToString().PadLeft(2, "0"))
    End Function

    Public Function GetLastDayOfTheMonth() As Date?
        Dim dte = GetFirstDayOfTheMonth()
        If dte.HasValue Then
            Return dte.Value.AddMonths(1).AddDays(-1)
        Else
            Return Nothing
        End If
    End Function

    Public Function GetFirstDayOfTheMonth() As Date?
        If HasValue() Then
            Dim strDate = String.Format("{0}/{1}/01", Year.ToString(), Month.ToString())
            Dim dte As Date = Convert.ToDateTime(strDate)
            Return dte
        Else
            Return Nothing
        End If

    End Function

    Public Sub CleanData()
        Year = Nothing
        Month = Nothing
    End Sub

    Public Event MonthSelectChangeCommented(sender As Object, e As EventArgs)
    Private Sub cbxMonth_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cbxMonth.SelectionChangeCommitted
        RaiseEvent CurrentValueChanged(Me)
        RaiseEvent MonthSelectChangeCommented(sender, e)
    End Sub

    Public Event YearValueChanged(sender As Object, e As EventArgs)
    Private Sub txtYear_ValueChanged(sender As Object, e As EventArgs) Handles txtYear.ValueChanged
        RaiseEvent CurrentValueChanged(Me)
        RaiseEvent YearValueChanged(sender, e)
    End Sub

    Public Event CurrentValueChanged(sender As Object)
End Class
