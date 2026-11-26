Public Class ucYearMonthOpt

    Private _datavalue As Object
    Public Property DataValue() As Object
        Get
            Return Convert.ToDateTime(String.Format("{0}/{1}/01", txtYear.Value.ToString(), cbxMonth.Value.ToString().PadLeft(2, "0")))
        End Get
        Set(ByVal value As Object)
            If IsDate(value) Then
                txtYear.Value = value.Year
                cbxMonth.Value = value.Month
            End If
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

    Public Property Month() As Integer
        Get
            Return cbxMonth.Value
        End Get
        Set(ByVal value As Integer)
            cbxMonth.Value = value
        End Set
    End Property


    Public Sub New()

        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        txtYear.Value = DateTime.Today.Year
        cbxMonth.Value = DateTime.Today.Month
    End Sub

    Public Function GetYyyyMm() As String
        Return String.Format("{0}{1}", Year.ToString(), Month.ToString().PadLeft(2, "0"))
    End Function

    Public Function GetLastDayOfTheMonth() As Date
        Dim strDate = String.Format("{0}/{1}/01", Year.ToString(), Month.ToString())
        Dim dte As Date = Convert.ToDateTime(strDate)
        Return dte.AddMonths(1).AddDays(-1)
    End Function

    Public Function GetFirstDayOfTheMonth() As Date
        Dim strDate = String.Format("{0}/{1}/01", Year.ToString(), Month.ToString())
        Dim dte As Date = Convert.ToDateTime(strDate)
        Return dte
    End Function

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
