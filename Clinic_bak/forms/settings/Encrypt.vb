Public Class Encrypt

    Private Sub btnAction_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAction.Click
        Dim strSource As String = txtSource.Text
        Dim strDestination As String = ""
        If rbnEncode.Checked Then
            strDestination = BeautyBase.Factory.Encrypt(strSource)
        Else
            strDestination = BeautyBase.Factory.Decode(strSource)
        End If
        txtDestination.Text = strDestination
    End Sub

    Private Sub txtSource_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSource.Click
        txtSource.SelectAll()
        txtDestination.Text = String.Empty
    End Sub

    Private Sub rbnEncode_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbnEncode.CheckedChanged
        txtSource.Text = String.Empty
        txtDestination.Text = String.Empty
    End Sub

    Private Sub txtDestination_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtDestination.Click
        txtDestination.SelectAll()
        My.Computer.Clipboard.SetText(txtDestination.Text)
    End Sub

    Private Sub txtSource_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtSource.KeyDown
        If e.KeyCode = Keys.Enter Then
            btnAction.PerformClick()
        End If
    End Sub
End Class