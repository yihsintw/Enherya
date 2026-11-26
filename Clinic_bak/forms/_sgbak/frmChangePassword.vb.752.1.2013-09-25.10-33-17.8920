Imports BeautyBase

Public Class frmChangePassword

    Private Sub UltraButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UltraButton1.Click
        Me.Close()
    End Sub

    Private Sub btnChange_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnChange.Click
        Dim currPass As String, newPass As String, confirmPass As String
        currPass = txtCurrentPass.Value
        newPass = txtNewPass.Value
        confirmPass = txtConfirmPass.Value
        If String.IsNullOrEmpty(currPass) Then
            Factory.ShowBalloonTip("請輸入目前密碼")
            txtCurrentPass.Focus()
            Exit Sub
        ElseIf String.IsNullOrEmpty(newPass) Then
            Factory.ShowBalloonTip("請輸入新密碼")
            txtNewPass.Focus()
            Exit Sub
        ElseIf String.IsNullOrEmpty(confirmPass) Then
            Factory.ShowBalloonTip("請輸入確認密碼")
            txtConfirmPass.Focus()
            Exit Sub
        End If

        If Not currPass.Equals(CurrentUser.instance.LoginInfo.current_password) Then
            Factory.ShowBalloonTip("目前密碼與使用者登入的密碼不符")
            txtCurrentPass.SelectAll()
            Exit Sub
        ElseIf Not newPass.Equals(confirmPass) Then
            Factory.ShowBalloonTip("新密碼與確認的密碼不符")
            txtNewPass.SelectAll()
            Exit Sub
        End If

        Dim rs = CurrentUser.instance.LoginInfo.ChangePassword(newPass)
        If rs.IsSuccess Then
            Factory.ShowBalloonTip("密更密碼成功" & vbCrLf & "下次登入時, 請使用新密碼登入")
            Me.Close()
        Else
            Factory.ShowBalloonTip(rs.message, "變更密碼失敗")
        End If
    End Sub
End Class