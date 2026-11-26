Public Class frmAddCompName

    Public Property ExecList As List(Of sys_AutoLogoutException)
    Public Property CompName As String
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        CompName = Trim(txtCompName.Text & "").ToUpper()
        If String.IsNullOrEmpty(CompName) Then
            MessageBox.Show("電腦名稱不可空白", "提示", MessageBoxButtons.OK)
            Exit Sub
        ElseIf ExecList.Where(Function(p) trim(p.CompName).ToUpper() = CompName).Any Then
            MessageBox.Show(String.Format("電腦名稱[{0}]己經存在例外清單內", CompName), "提示", MessageBoxButtons.OK)
            txtCompName.Focus()
            txtCompName.SelectAll()
            Exit Sub
        End If

        Dim svrDate = Factory.ServerDateTime
        Dim currentUser = BeautyBase.CurrentUser.instance.LoginInfo.emp_name
        Dim newObj = New sys_AutoLogoutException With {
        .CompName = CompName,
        .CreateUser = currentUser,
        .CreateDate = svrDate
        }

        ExecList.Add(newObj)
        Me.DialogResult = DialogResult.OK
    End Sub

    Private Sub frmAddCompName_KeyUp(sender As Object, e As KeyEventArgs) Handles MyBase.KeyUp
        Select Case e.KeyCode
            Case Keys.Enter
                btnAdd.PerformClick()
            Case Keys.Escape
                Me.DialogResult = DialogResult.Cancel

        End Select
    End Sub

    Private Sub frmAddCompName_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtCompName.Focus()
    End Sub
End Class