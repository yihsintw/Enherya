Imports BeautyBase
Public Class CustomerService

    Private Sub home_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        SetControlsStatus()
    End Sub

    Sub SetControlsStatus()
        '客戶查詢系統
        btnCustQuery.Enabled = AppPermissions.instance.HasPermission("CUSQRY")
    End Sub

    Private Sub btnEmpAccMaintain_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim EmpAccount As New EmpAccountMaintain
        EmpAccount.MdiParent = Me.MdiParent
        EmpAccount.Show()
        Me.Close()
    End Sub

    Private Sub btnLogOut_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHome.Click
        My.Forms.main.mnuHome.PerformClick()
    End Sub

    Private Sub btnEmpAccMaintain_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        For Each item In My.Forms.main.MdiChildren
            item.Close()
        Next
        My.Forms.main.mnuHome.PerformClick()
    End Sub

    Private Sub btnImageRepository_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub btnEncodeDecode_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click, Button8.Click, Button7.Click, Button6.Click, Button4.Click

    End Sub

    Private Sub btnSystemMaintain_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        For Each item In My.Forms.main.MdiChildren
            item.Close()
        Next
        My.Forms.mnuSystemMaintain.MdiParent = My.Forms.main
        My.Forms.mnuSystemMaintain.Show()
    End Sub

End Class