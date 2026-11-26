Public Class frmLoadingData

    Shared _instance As frmLoadingData
    Shared Function instance() As frmLoadingData
        If _instance Is Nothing Then
            _instance = New frmLoadingData()
        ElseIf _instance.IsDisposing Then
            _instance = New frmLoadingData
        End If
        Return _instance
    End Function

    Public Function IsDisposing() As Boolean
        Return Me.IsDisposed
    End Function

    Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

        pb.ShowProgressBar()
    End Sub
    Private Sub frmLoadingData_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub



    Public Sub ShowLoadingBar(Optional msg As String = "資料載入中 ...")
        If InvokeRequired Then
            BeginInvoke(Sub()
                            If Not Me.IsDisposed Then
                                Me.Text = msg
                                Me.Show()
                            End If
                        End Sub)
        Else
            If Not Me.IsDisposed Then
                Me.Text = msg
                Me.Show()
            End If
        End If
    End Sub

End Class