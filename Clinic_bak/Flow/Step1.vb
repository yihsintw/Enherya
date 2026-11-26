Imports BeautyBase
Public Class Step1

    Private Sub home_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        SetControlsStatus()
    End Sub

    Sub SetControlsStatus()
        '系統管理者以上等級
        '預約系統
        'btnNewCustomer.Enabled = AppPermissions.instance.HasPermission("REG")
        
        '療程管理系統
        'btnExistingCustomer.Enabled = AppPermissions.instance.HasPermission("PRE")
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

    Private Sub btnAdvanceTools_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        For Each item In My.Forms.main.MdiChildren
            item.Close()
        Next
        My.Forms.frmAdvanceSetting.MdiParent = My.Forms.main
        My.Forms.frmAdvanceSetting.Show()
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub btnExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRoot.Click
        My.Forms.main.mnuHome.PerformClick()
    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim frm As New SystemSetting
        frm.ShowDialog()
    End Sub

    Private Sub btnCustomerService_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        For Each item In My.Forms.main.MdiChildren
            item.Close()
        Next
        My.Forms.CustomerService.MdiParent = My.Forms.main
        My.Forms.CustomerService.Show()
    End Sub

    Private Sub btnNewCustomer_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnNewCustomer.Click
        NavigateToForm(My.Forms.F21_NewCustomer)
    End Sub

    Private Sub btnExistingCustomer_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExistingCustomer.Click
        NavigateToForm(My.Forms.F11_ExistingCustomer)
    End Sub

    Function ChineseDate(dte as Object) As String
        Dim dteCreateDate As Date
        Dim svrDate = Factory.ServerDateTime
        If Date.TryParse(dte, dteCreateDate) Then
            Return dteCreateDate.ToString("yyyy 年 MM 月 dd 日 HH 時 mm 分")
        Else
            Return svrDate.ToString("yyyy 年 MM 月 dd 日 HH 時 mm 分")
        End if
    End Function
End Class