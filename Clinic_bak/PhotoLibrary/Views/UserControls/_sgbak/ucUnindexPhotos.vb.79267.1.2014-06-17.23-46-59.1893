Public Class ucUnindexPhotos

    Dim pb As BeautyBase.LoadingData = New BeautyBase.LoadingData
    'Implements pb
    Private Sub btnFindUnindex_Click(sender As Object, e As EventArgs) Handles btnFindUnindex.Click
        If Not bwLoadUnindex.IsBusy Then
            Try
                pb.ShowLoadingBar()
                bwLoadUnindex.RunWorkerAsync()
            Catch ex As Exception

            End Try
            
        End If
    End Sub

    Private Sub bwLoadUnindex_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadUnindex.DoWork
        e.Result = ImageController.instance.SearchUnindexFiles()
    End Sub

    Private Sub bwLoadUnindex_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadUnindex.RunWorkerCompleted
        If InvokeRequired Then
            BeginInvoke(Sub()
                            SearchUnindexBackToMain()
                        End Sub)
        Else
            SearchUnindexBackToMain()
        End If
    End Sub

    Sub SearchUnindexBackToMain()
        pb.Hide()
    End Sub
End Class
