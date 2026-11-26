Imports Infragistics.Win.UltraWinEditors
Imports Infragistics.Win.UltraWinMaskedEdit

Public Class ucChineseDate

    Private _font_size As Integer
    Public Property FontSize() As Integer
        Get
            Return _font_size
        End Get
        Set(ByVal value As Integer)
            _font_size = value
            txtYear.Appearance.FontData.SizeInPoints = value
            txtMonth.Appearance.FontData.SizeInPoints = value
            txtDay.Appearance.FontData.SizeInPoints = value
            lblChinese.Appearance.FontData.SizeInPoints = value
            lblYear.Appearance.FontData.SizeInPoints = value
            lblMonth.Appearance.FontData.SizeInPoints = value
            lblDay.Appearance.FontData.SizeInPoints = value
        End Set
    End Property
    Public Event OnValueChanged(sender As ucChineseDate)

    Private _value As Object
    Public Property value() As Object
        Get
            If Not String.IsNullOrEmpty(txtYear.Value & "") AndAlso Not String.IsNullOrEmpty(txtMonth.Value & "") AndAlso Not String.IsNullOrEmpty(txtDay.Value & "") Then
                If Not String.IsNullOrEmpty(txtYear.Text) _
                    AndAlso Not String.IsNullOrEmpty(txtMonth.Text) _
                    AndAlso Not String.IsNullOrEmpty(txtDay.Text) Then
                    Return New DateTime(txtYear.Value + 1911, txtMonth.Value, txtDay.Value)
                Else
                    Return Nothing
                End If
            Else
                Return Nothing
            End If
        End Get
        Set(ByVal value As Object)
            _value = value
            If _value IsNot Nothing AndAlso _value.GetType() Is GetType(Date) Then
                txtYear.Value = value.Year - 1911
                txtMonth.Value = value.Month '.ToString().PadLeft(2, "0")
                txtDay.Value = value.Day '.ToString().PadLeft(2, "0")
            Else
                txtYear.Value = String.Empty
                txtMonth.Value = String.Empty
                txtDay.Value = String.Empty
            End If


        End Set
    End Property

    Private Sub txtYear_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtYear.GotFocus, txtMonth.GotFocus, txtDay.GotFocus
        CType(sender, UltraMaskedEdit).SelectAll()
    End Sub

    Private Sub txtYear_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtYear.Click, txtMonth.Click, txtDay.Click
        CType(sender, UltraMaskedEdit).SelectAll()
    End Sub

    Private Sub lblYear_TextChanged(sender As Object, e As EventArgs) Handles lblYear.TextChanged
        RaiseEvent OnValueChanged(Me)
    End Sub

    Private Sub txtMonth_TextChanged(sender As Object, e As EventArgs) Handles txtMonth.TextChanged
        RaiseEvent OnValueChanged(Me)
    End Sub

    Private Sub txtDay_TextChanged(sender As Object, e As EventArgs) Handles txtDay.TextChanged
        RaiseEvent OnValueChanged(Me)
    End Sub

    Private _agemonth As String
    Public ReadOnly Property AgeMonth() As String
        Get
            Try
                Dim intYr As Integer, intMon As Integer, intDay As Integer
                If Integer.TryParse(txtYear.Text, intYr) _
                    AndAlso Integer.TryParse(txtMonth.Text, intMon) _
                    AndAlso Integer.TryParse(txtDay.Text, intDay) Then
                    Dim dte As Date = New DateTime(intYr + 1911, intMon, intDay)
                    Dim months = DateDiff(DateInterval.Month, dte, DateTime.Today)
                    Dim yrs = Math.Floor(months / 12)
                    Dim mons = months Mod 12
                    Return String.Format("{0}歲{1}月", yrs, mons)
                Else
                    Return ""
                End If
            Catch ex As Exception
                Return ""
            End Try
        End Get
    End Property
End Class
