Imports BeautyBase
Public Class mnuSystemMaintain

    Private Sub home_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Me.WindowState = FormWindowState.Normal
        SetControlsStatus()
    End Sub

    Sub SetControlsStatus()
        '療程項目代碼維護
        btnProdIDMaintain.Enabled = AppPermissions.instance.HasPermission("PREID")
        '編號產生器
        btnNumGen.Enabled = AppPermissions.instance.HasPermission("NUM")
        '程式權限控管設定
        btnAppAccessPermission.Enabled = AppPermissions.instance.HasPermission("PMS")
        '職位選單維護
        btnPositionsMaintain.Enabled = AppPermissions.instance.HasPermission("POSLST")
    End Sub

    Private Sub btnEmpAccMaintain_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim EmpAccount As New EmpAccountMaintain
        EmpAccount.MdiParent = Me.MdiParent
        EmpAccount.Show()
        Me.Close()
    End Sub


    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        For Each item In My.Forms.main.MdiChildren
            item.Close()
        Next
        My.Forms.main.mnuHome.PerformClick()
    End Sub


    Private Sub btnAdvanceTools_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdvanceTools.Click
        For Each item In My.Forms.main.MdiChildren
            item.Close()
        Next
        My.Forms.frmAdvanceSetting.MdiParent = My.Forms.main
        My.Forms.frmAdvanceSetting.Show()
    End Sub

    Private Sub btnHome_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHome.Click
        My.Forms.main.mnuHome.PerformClick()
    End Sub

End Class