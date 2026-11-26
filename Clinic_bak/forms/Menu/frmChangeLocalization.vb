Public Class frmChangeLocalization

    Private Sub btnLocalized_Click(sender As Object, e As EventArgs) Handles btnLocalized.Click
        Dim msg As String = My.Resources.Language.ConfirmLocalized.Replace("vbcrlf", vbCrLf)
        Dim lang As String = cboLanguage.Value
        If MessageBox.Show(msg, My.Resources.Language.SystemInfo, MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.OK Then
            My.Settings.Language = lang
            My.Settings.Save()
            Dim culTureName As String = lang
            Factory.CI = New Globalization.CultureInfo(culTureName)
            Threading.Thread.CurrentThread.CurrentCulture = Factory.CI
            Threading.Thread.CurrentThread.CurrentUICulture = Factory.CI
            Application.Restart()

        End If
    End Sub

    Private Sub frmChangeLocalization_Load(sender As Object, e As EventArgs) Handles Me.Load
        cboLanguage.Value = Factory.CI.Name.ToLower
    End Sub
End Class