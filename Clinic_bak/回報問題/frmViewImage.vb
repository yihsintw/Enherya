Public Class frmViewImage

    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "關閉"
                Me.Close()
        End Select
    End Sub

    Private _data As Image
    Public Property data() As Image
        Get
            Return _data
        End Get
        Set(ByVal value As Image)
            _data = value
        End Set
    End Property

    Private Sub frmViewImage_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        pbxData.Image = data
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub
End Class