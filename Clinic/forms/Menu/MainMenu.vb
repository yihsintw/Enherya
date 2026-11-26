Imports BeautyBase

Public Class MainMenu

    Private Sub MainMenu_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        StartPosition = FormStartPosition.CenterParent
        WindowState = FormWindowState.Normal
        SetControlsStatus()
    End Sub

    Sub SetControlsStatus()
        '系統管理者以上等級
        '預約系統
        'btnStart.Enabled = AppPermissions.instance.HasPermission("REG")
        '療程管理系統
        'btnManagement.Enabled = AppPermissions.instance.HasPermission("PRE")
    End Sub

    Private Sub BtnEmpAccMaintain_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim EmpAccount As New EmpAccountMaintain With {
            .MdiParent = Me.MdiParent
        }
        'EmpAccount.MdiParent = Me.MdiParent
        EmpAccount.Show()
        Me.Close()
    End Sub

    Private Sub BtnLogOut_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        My.Forms.main.mnuLogout.PerformClick()
    End Sub

    Private Sub BtnAdvanceTools_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        For Each item In My.Forms.main.MdiChildren
            item.Close()
        Next
        My.Forms.frmAdvanceSetting.MdiParent = My.Forms.main
        My.Forms.frmAdvanceSetting.Show()
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub BtnExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Application.Exit()
    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim frm As New SystemSetting
        frm.ShowDialog()
    End Sub

    Private Sub BtnCustomerService_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        For Each item In My.Forms.main.MdiChildren
            item.Close()
        Next
        My.Forms.CustomerService.MdiParent = My.Forms.main
        My.Forms.CustomerService.Show()
    End Sub

    Private Sub BtnStart_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        My.Forms.F11_ExistingCustomer.currentFormMode = Factory.enuFormMode.Create
        NavigateToForm(My.Forms.F11_ExistingCustomer)
    End Sub

    Private Sub BtnManagement_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        NavigateToForm(My.Forms.home)
    End Sub

    Private Sub BtnExit_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExit.Click
        Application.Exit()
    End Sub

    Private Sub BtnLogout_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLogout.Click
        My.Forms.main.mnuLogout.PerformClick()
    End Sub


    Private Sub BtnPrevious_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrevious.Click
        NavigateToForm(My.Forms.Root)
    End Sub

    Private Sub BtnCustomerBasicMaintain_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        NavigateToForm(My.Forms.F11_ExistingCustomer)
    End Sub

    Private Sub BtnSchedule_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSchedule.Click
        main.OpenApp("App", False)

        'Dim perm = CurrentUser.instance.LoginInfo.ValidatePermission("App")
        'If Not perm.enable_access Then
        '    Factory.AccessDeny()
        '    Exit Sub
        'End If

        'Dim frm As New frmAppointment
        'frm.Show(My.Forms.main)
    End Sub


    Private Sub BtnCustomerMaintain_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCustomerMaintain.Click
        main.OpenApp("Cust")

        'Dim perm = CurrentUser.instance.LoginInfo.ValidatePermission("cust")
        'If Not perm.enable_access Then
        '    Factory.AccessDeny()
        '    Exit Sub
        'End If
        'Dim frm As New F11_ExistingCustomer
        'frm.Show(My.Forms.main)
        'NavigateToForm(frm)
        ''GoToNextForm = Nothing
        'Dim frm As New F11_ExistingCustomer
        ''AddHandler frm.FormClosed, AddressOf OnSubFormClosed
        'frm.MdiParent = My.Forms.main
        ''frm.Show(My.Forms.main)

    End Sub

    Private Sub BtnQueryReserve_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnQueryReserve.Click
        main.OpenApp("ModApp")

        'Dim perm = CurrentUser.instance.LoginInfo.ValidatePermission("ModApp")
        'If Not perm.enable_access Then
        '    Factory.AccessDeny()
        '    Exit Sub
        'End If

        'Dim frm As New FrmAppointmentSearch
        'frm.Show(My.Forms.main)
    End Sub


    Private _goToNextForm As String = Nothing
    Public Property GoToNextForm() As String
        Get
            Return _goToNextForm
        End Get
        Set(ByVal value As String)
            _goToNextForm = value
        End Set
    End Property

    Sub OnSubFormClosed(ByVal sender As Object, ByVal e As EventArgs)
        If GoToNextForm IsNot Nothing Then
            Select Case GoToNextForm
                Case "F11_ExistingCustomer"
                    GoToNextForm = Nothing
                    If sender.GetType() Is GetType(F11_ExistingCustomer) Then
                        'CType(sender,F11_ExistingCustomer).cu
                    End If
                    Dim frm As New F11_ExistingCustomer
                    AddHandler frm.FormClosed, AddressOf OnSubFormClosed
                    frm.Show(Me)
                Case "frmAppointmentSearch"
                    GoToNextForm = Nothing
                    Dim frm As New FrmSignInList
                    AddHandler frm.FormClosed, AddressOf OnSubFormClosed
                    frm.Show(Me)
                Case "frmAppointment"
                    GoToNextForm = Nothing
                    Dim frm As New frmAppointment
                    AddHandler frm.FormClosed, AddressOf OnSubFormClosed
                    frm.Show(Me)
            End Select
        End If
    End Sub

    Private Sub BtnRegister_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRegister.Click
        main.OpenApp("OrdCreate")

        'If Not Emp.Permission("Register", Emp.enuPermissionType.enable_access, True) Then
        '    Exit Sub
        'End If


        'Dim frm As New FrmSignInList
        'frm.Show(My.Forms.main)
    End Sub

    Private Sub BtnTreatmentConsulting_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnTreatmentConsulting.Click
        main.OpenApp("CureHist")
    End Sub

    Private Sub BtnHistoryList_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles bnHistoryList.Click
        main.OpenApp("CUSTSRCH")
    End Sub

    Private Sub BtnBirthdayReminder_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'Dim rpt As New ReportViewer
        'rpt.Show()
    End Sub

    Private Sub UltraButton20_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuSuppliers.Click
        main.OpenApp("Sup")

        'Dim perm = CurrentUser.instance.LoginInfo.ValidatePermission("Sup")
        'If Not perm.enable_access Then
        '    Factory.AccessDeny()
        '    Exit Sub
        'End If

        'Dim frm As New frmSupplier
        'frm.Show(My.Forms.main)
    End Sub

    Private Sub BtnHolidayArrange_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHolidayArrange.Click
        main.OpenApp("Hol")

        'Dim perm = CurrentUser.instance.LoginInfo.ValidatePermission("Hol")
        'If Not perm.enable_access Then
        '    Factory.AccessDeny()
        '    Exit Sub
        'End If

        'Dim frm As New frmDutyOff
        'frm.Show(My.Forms.main)
    End Sub

    Private Sub MnuMaterial_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuMaterial.Click
        main.OpenApp("Prod")

        'Dim perm = CurrentUser.instance.LoginInfo.ValidatePermission("Prod")
        'If Not perm.enable_access Then
        '    Factory.AccessDeny()
        '    Exit Sub
        'End If

        'Dim frm As New frmProductList
        'frm.Show(My.Forms.main)
    End Sub

    Private Sub UltraButton19_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UltraButton19.Click
        main.OpenApp("Pos")

        'Dim perm = CurrentUser.instance.LoginInfo.ValidatePermission("Pos")
        'If Not perm.enable_access Then
        '    Factory.AccessDeny()
        '    Exit Sub
        'End If

        'Dim frm As New frmPOSList
        'frm.Show(My.Forms.main)
    End Sub

    Private Sub BtnReceiving_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnReceiving.Click
        main.OpenApp("Rec")

        'Dim perm = CurrentUser.instance.LoginInfo.ValidatePermission("Rec")
        'If Not perm.enable_access Then
        '    Factory.AccessDeny()
        '    Exit Sub
        'End If

        'Dim frm As New frmReceiving
        'frm.Show(Me)
    End Sub

    Private Sub MnuInvAudit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UltraButton9.Click
        main.OpenApp("InvAudit")
        'main.OpenApp("InvAudit")

        'Dim perm = CurrentUser.instance.LoginInfo.ValidatePermission("InvAudit")
        'If Not perm.enable_access Then
        '    Factory.AccessDeny()
        '    Exit Sub
        'End If

        'Dim frm As New frmInvAudit
        'frm.Show(Me)
    End Sub

    Private Sub BtnRetrieving_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRetrieving.Click
        main.OpenApp("InvClaim")

        'Dim perm = CurrentUser.instance.LoginInfo.ValidatePermission("InvClaim")
        'If Not perm.enable_access Then
        '    Factory.AccessDeny()
        '    Exit Sub
        'End If

        'Dim frm As New frmInvRetrieving
        'frm.Show(Me)
    End Sub

    Private Sub BtnProdOrderList_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnProdOrderList.Click
        main.OpenApp("CustSvc")
    End Sub

    Private Sub BtnReportList_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnReportList.Click
        main.OpenApp("RPT")

        'If Not Emp.Permission("RPT", Emp.enuPermissionType.enable_access, True) Then
        '    Exit Sub
        'End If

        'Dim frm As New frmReportList
        'frm.MdiParent = My.Forms.main
        'frm.Show()
    End Sub

    Private Sub UltraButton31_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        main.OpenApp("BonusCalc")
    End Sub

    Private Sub UltraButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UltraButton1.Click
        main.OpenApp("CustTran")
    End Sub

    Private Sub UltraButton2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UltraButton7.Click
        main.OpenApp("SharedPay")
    End Sub

    Private Sub UltraButton12_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UltraButton12.Click
        main.OpenApp("FinRec")
    End Sub

    Private Sub UltraButton32_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        main.OpenApp("CommConfig")
    End Sub

    Private Sub UltraButton28_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UltraButton28.Click
        main.OpenApp("SafeStock")
    End Sub

    Private Sub UltraButton27_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UltraButton27.Click
        main.OpenApp("ProdSale")
    End Sub

    Private Sub UltraButton3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UltraButton3.Click
        main.OpenApp("CommStat")
    End Sub

    Private Sub BtnOrderClosing_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnOrderClosing.Click
        main.OpenApp("OrdClose")
    End Sub

    Private Sub UltraButton5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        main.OpenApp("ImgDemo")
    End Sub

    Private Sub UltraButton2_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UltraButton2.Click
        main.OpenApp("CustAnal")
    End Sub

    Private Sub UltraButton11_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UltraButton11.Click
        main.OpenApp("FinAccSrch")
    End Sub

    Private Sub UltraButton10_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UltraButton10.Click
        main.OpenApp("FinActSrch")
    End Sub

    Private Sub UltraButton4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UltraButton4.Click
        OrderFactory.CurrentFormMode = Factory.enuFormMode.Edit
        main.OpenApp("OrdUpd")
    End Sub

    Private Sub BtnAppConfirm_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        main.OpenApp("AppConfirm")
    End Sub

    Private Sub UltraButton6_Click(sender As Object, e As EventArgs) Handles btnOrderStat.Click
        main.OpenApp("OrdStat")
    End Sub

    Private Sub UltraButton13_Click(sender As Object, e As EventArgs) Handles UltraButton13.Click
        main.OpenApp("InvCrdCfm")
    End Sub

    Private Sub MnuInvAudit_Click_1(sender As Object, e As EventArgs) Handles mnuInvAudit.Click
        main.OpenApp("InvQuery")
    End Sub

    Private Sub BtnOrderAuditing_Click(sender As Object, e As EventArgs) Handles btnOrderAuditing.Click
        main.OpenApp("OrdConf")
    End Sub

    Private Sub UltraButton14_Click(sender As Object, e As EventArgs)
        main.OpenApp("CustDist")
    End Sub

    Private Sub UltraButton15_Click(sender As Object, e As EventArgs) Handles UltraButton15.Click
        main.OpenApp("NewCustImp")
    End Sub

    Private Sub UltraButton16_Click(sender As Object, e As EventArgs) Handles UltraButton16.Click
        'If Deployment.Application.ApplicationDeployment.IsNetworkDeployed Then
        '    MessageBox.Show("目前暫停使用", "(更新中..)", MessageBoxButtons.OK)
        '    Exit Sub
        'End If


        main.OpenApp("SummBonus")
    End Sub

    Private Sub UltraButton8_Click(sender As Object, e As EventArgs)
        main.OpenApp("logsrch")
    End Sub

    Private Sub UltraButton5_Click_1(sender As Object, e As EventArgs)
        main.OpenApp("PHOTOTOOL")
    End Sub

    Private Sub UltraButton18_Click(sender As Object, e As EventArgs) Handles UltraButton18.Click
        main.OpenApp("PHOTOTOOL", True, False)
    End Sub

    Private Sub BtnOrderReceipt_Click(sender As Object, e As EventArgs) Handles btnOrderReceipt.Click
        main.OpenApp("OrdRpt")
    End Sub

    Private Sub UltraButton5_Click_2(sender As Object, e As EventArgs) Handles UltraButton5.Click
        main.OpenApp("DrOpView")
    End Sub

    Private Sub UltraButton20_Click_1(sender As Object, e As EventArgs) Handles UltraButton20.Click
        'If Deployment.Application.ApplicationDeployment.IsNetworkDeployed Then
        '    MessageBox.Show("目前暫停使用", "(更新中..)", MessageBoxButtons.OK)
        '    Exit Sub
        'End If

        main.OpenApp("LogStat")
    End Sub

    Private Sub UltraButton8_Click_1(sender As Object, e As EventArgs) Handles UltraButton8.Click
        main.OpenApp("TreatBalance")
    End Sub

    Private Sub UltraButton21_Click(sender As Object, e As EventArgs) Handles UltraButton21.Click
        'If Deployment.Application.ApplicationDeployment.IsNetworkDeployed Then
        '    MessageBox.Show("目前暫停使用", "(更新中..)", MessageBoxButtons.OK)
        '    Exit Sub
        'End If

        main.OpenApp("OpSummBonus")
    End Sub

    Private Sub UltraButton22_Click(sender As Object, e As EventArgs) Handles UltraButton22.Click
        main.OpenApp("FinActSrchAcc")
    End Sub

    Private Sub UltraButton23_Click(sender As Object, e As EventArgs) Handles UltraButton23.Click
        'If Deployment.Application.ApplicationDeployment.IsNetworkDeployed Then
        '    MessageBox.Show("目前暫停使用", "(更新中..)", MessageBoxButtons.OK)
        '    Exit Sub
        'End If

        main.OpenApp("OpSummBonusP")
    End Sub

    Private Sub UltraButton24_Click(sender As Object, e As EventArgs) Handles UltraButton24.Click
        main.OpenApp("FinActSrchDaily")
    End Sub

    Private Sub UltraButton25_Click(sender As Object, e As EventArgs) Handles UltraButton25.Click
        'If Deployment.Application.ApplicationDeployment.IsNetworkDeployed Then
        '    MessageBox.Show("目前暫停使用", "(更新中..)", MessageBoxButtons.OK)
        '    Exit Sub
        'End If

        main.OpenApp("InvExp")
    End Sub

    Private Sub UltraButton14_Click_1(sender As Object, e As EventArgs)

    End Sub


    Private Sub Btn行銷配客統計_Click(sender As Object, e As EventArgs) Handles btn行銷配客統計.Click
        main.OpenApp("CustDist")
    End Sub

    Private Sub Btn未收術訂單檢視_Click(sender As Object, e As EventArgs) Handles btn未收術訂單檢視.Click
        main.OpenApp("OpNotStart")
    End Sub

    Private Sub UltraButton6_Click_1(sender As Object, e As EventArgs) Handles UltraButton6.Click
        '獎金總表
        'If Deployment.Application.ApplicationDeployment.IsNetworkDeployed Then
        '    MessageBox.Show("目前暫停使用", "(更新中..)", MessageBoxButtons.OK)
        '    Exit Sub
        'End If

        main.OpenApp("CompanySummaryBonus")
    End Sub

    Private Sub UltraButton14_Click_2(sender As Object, e As EventArgs) Handles UltraButton14.Click
        '開刀房季獎金
        'If Deployment.Application.ApplicationDeployment.IsNetworkDeployed Then
        '    MessageBox.Show("目前暫停使用", "(更新中..)", MessageBoxButtons.OK)
        '    Exit Sub
        'End If

        main.OpenApp("OpRoomBonus")
    End Sub

    Private Sub Btn委託手術訂單管理_Click(sender As Object, e As EventArgs) Handles btn委託手術訂單管理.Click
        'If Deployment.Application.ApplicationDeployment.IsNetworkDeployed Then
        '    MessageBox.Show("目前暫停使用", "(更新中..)", MessageBoxButtons.OK)
        '    Exit Sub
        'End If
        'OrderTransfer
        '訂單委託操作管理
        main.OpenApp("OrderTransfer")
    End Sub

    Private Sub BtnElectricForms_Click(sender As Object, e As EventArgs) Handles btnElectricForms.Click

    End Sub

    Private Sub UltraButton17_Click(sender As Object, e As EventArgs) Handles UltraButton17.Click
        '衛教訓練
        main.OpenApp("MedEduTrain")
    End Sub

    Private Sub BtnAnesthCostAdj_Click(sender As Object, e As EventArgs) Handles btnAnesthCostAdj.Click
        '麻醉成本處理
        main.OpenApp("AnesthCostAdj")
    End Sub

    Private Sub UltraButton26_Click(sender As Object, e As EventArgs) Handles UltraButton26.Click
        'If CurrentUser.instance.LoginInfo.HasPosition("系統管理員") Then
        main.OpenApp("PortraitRightBrowse")
        'End If

    End Sub

    Private Sub btnGenSurgicalConfirmation_Click(sender As Object, e As EventArgs) Handles btnGenSurgicalConfirmation.Click
        main.OpenApp("GenOpConfirm")
    End Sub
End Class