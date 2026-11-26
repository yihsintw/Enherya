Imports BeautyBase
Public Class home

    Private Sub home_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        SetControlsStatus()
    End Sub

    Sub SetControlsStatus()
        '系統管理者以上等級
        '預約系統
        btnRegister.Enabled = AppPermissions.instance.HasPermission("REG")
        '獎金系統
        btnBonus.Enabled = AppPermissions.instance.HasPermission("BONUS")
        '療程管理系統
        btnTreatManage.Enabled = AppPermissions.instance.HasPermission("PRE")
        '客戶服務系統
        btnCustomerService.Enabled = AppPermissions.instance.HasPermission("CUS")
        '盤點系統
        btnInventory.Enabled = AppPermissions.instance.HasPermission("INV")
        '進階工具
        btnAdvanceTools.Enabled = AppPermissions.instance.HasPermission("ADV")
    End Sub

    Private Sub btnEmpAccMaintain_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim EmpAccount As New EmpAccountMaintain
        EmpAccount.MdiParent = Me.MdiParent
        EmpAccount.Show()
        Me.Close()
    End Sub

    Private Sub btnLogOut_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        My.Forms.main.mnuLogout.PerformClick()
    End Sub

    Private Sub btnAdvanceTools_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdvanceTools.Click
        For Each item In My.Forms.main.MdiChildren
            item.Close()
        Next
        My.Forms.frmAdvanceSetting.MdiParent = My.Forms.main
        My.Forms.frmAdvanceSetting.Show()
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub btnExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Application.Exit()
    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        Dim frm As New SystemSetting
        frm.ShowDialog()
    End Sub

    Private Sub btnCustomerService_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCustomerService.Click
        For Each item In My.Forms.main.MdiChildren
            item.Close()
        Next
        My.Forms.CustomerService.MdiParent = My.Forms.main
        My.Forms.CustomerService.Show()
    End Sub

    Private Sub btnHome_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHome.Click
        NavigateToForm(My.Forms.Root)
    End Sub
End Class