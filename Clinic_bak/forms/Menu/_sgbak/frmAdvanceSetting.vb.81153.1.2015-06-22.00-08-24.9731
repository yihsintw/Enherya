Imports BeautyBase
Public Class frmAdvanceSetting

    Private Sub home_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        SetControlsStatus()
    End Sub

    Sub SetControlsStatus()
        '員工帳號維護
        btnEmpAccMaintain.Enabled = AppPermissions.instance.HasPermission("EMP")
        '圖庫管理工具
        btnImageRepository.Enabled = AppPermissions.instance.HasPermission("IMG")
        '影像截取設定
        btnCAM.Enabled = AppPermissions.instance.HasPermission("CAM")
        '編解碼工具
        btnEncodeDecode.Enabled = AppPermissions.instance.HasPermission("ENC")
        '系統維護
        btnSystemMaintain.Enabled = AppPermissions.instance.HasPermission("SYS")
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

    Private Sub btnEmpAccMaintain_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnEmpAccMaintain.Click

    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        For Each item In My.Forms.main.MdiChildren
            item.Close()
        Next
        My.Forms.main.mnuHome.PerformClick()
    End Sub

    Private Sub btnImageRepository_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnImageRepository.Click
    End Sub

    Private Sub btnEncodeDecode_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnEncodeDecode.Click
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click

    End Sub

    Private Sub btnSystemMaintain_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSystemMaintain.Click
        For Each item In My.Forms.main.MdiChildren
            item.Close()
        Next
        My.Forms.mnuSystemMaintain.MdiParent = My.Forms.main
        My.Forms.mnuSystemMaintain.Show()
    End Sub
End Class