Public Class LoadingData
    Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

        pb.ShowProgressBar()
    End Sub
    Private Sub frmLoadingData_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub



    Public Sub ShowLoadingBar(Optional msg As String = "資料載入中 ...")
        Me.Text = msg
        Me.Refresh()
        Me.Show()
    End Sub

End Class