Public Class frmBrowser
    Private _NavigationUri As Uri
    Public Property NavigationUri() As Uri
        Get
            Return _NavigationUri
        End Get
        Set(ByVal value As Uri)
            _NavigationUri = value
        End Set
    End Property


    Public Sub New(NavUrl As Uri)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        NavigationUri = NavUrl
        wb.Navigate(NavUrl)
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "關閉"
                Me.Close()
        End Select
    End Sub
End Class