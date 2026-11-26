Namespace Selectors
    Public Class frmSelectYrMonth
        Private _Yr As Integer?
        Public Property Yr() As Integer?
            Get
                Return _Yr
            End Get
            Set(ByVal value As Integer?)
                _Yr = value
            End Set
        End Property
        Private _Mon As Integer?
        Public Property Mon() As Integer?
            Get
                Return _Mon
            End Get
            Set(ByVal value As Integer?)
                _Mon = value
            End Set
        End Property

        Private Sub frmSelectYrMonth_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            Dim svrTime = Factory.ServerDateTime
            UcYearMonth1.Year = svrTime.Year
            UcYearMonth1.Month = svrTime.Month
        End Sub

        Private Sub btnOk_Click(sender As Object, e As EventArgs) Handles btnOk.Click
            Yr = UcYearMonth1.Year
            Mon = UcYearMonth1.Month
            Me.DialogResult = Windows.Forms.DialogResult.OK
        End Sub

        Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
            Yr = Nothing
            Mon = Nothing
            Me.DialogResult = Windows.Forms.DialogResult.Cancel
        End Sub
    End Class
End Namespace