Imports System.ComponentModel
Imports BeautyBase
Imports DirectX.Capture

Public Class SysMenu

    Private Sub home_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        InitLoad()
        WindowState = FormWindowState.Normal
        Me.StartPosition = FormStartPosition.CenterScreen
        SetControlsStatus()

        Dim lang As String = ""
        Select Case Factory.CI.ToString().ToLower()
            Case "zh-tw"
                lang = "繁體"
            Case "zh-cn"
                lang = "簡體"
        End Select
        If Not String.IsNullOrEmpty(lang) Then
            btnLocalized.Text = LangTo(String.Format("變更語系[{0}]", lang))
        Else
            btnLocalized.Text = LangTo("變更語系")
        End If

        If CurrentUser.instance.LoginInfo.HasPosition("系統管理員") Then
            btnRestoreDbB.Visible = True

            Dim connStr As String = Factory.ConnStr
            If connStr.Contains("clinicB") Then
                btnRestoreDbB.Enabled = False
            End If
        Else
            btnRestoreDbB.Visible = False
        End If
    End Sub

    Sub InitLoad()
        '判斷是否顯示帳務篩選
        Dim app_code As String = "OrderFilter"
        btnOrderFilter.Visible = Emp.Permission(app_code, Emp.enuPermissionType.enable_access, False)
    End Sub

    Sub SetControlsStatus()
        '系統管理者以上等級
        '預約系統
        'btnStart.Enabled = AppPermissions.instance.HasPermission("REG")
        '療程管理系統
        'btnManagement.Enabled = AppPermissions.instance.HasPermission("PRE")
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

    Private Sub btnExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Application.Exit()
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

    Private Sub btnStart_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        My.Forms.F11_ExistingCustomer.currentFormMode = Factory.enuFormMode.Create
        NavigateToForm(My.Forms.F11_ExistingCustomer)
    End Sub

    Private Sub btnManagement_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        NavigateToForm(My.Forms.home)
    End Sub

    Private Sub btnExit_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExit.Click
        Application.Exit()
    End Sub

    Private Sub btnLogout_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLogout.Click
        My.Forms.main.mnuLogout.PerformClick()
    End Sub


    Private Sub btnPrevious_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrevious.Click
        NavigateToForm(My.Forms.Root)
    End Sub

    Private Sub btnAccountMaintain_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAccountMaintain.Click
        Dim appCode As String = "Emp"
        If Not Emp.Permission(appCode, Emp.enuPermissionType.enable_access, True) Then
            Exit Sub
        End If

        For Each item In My.Forms.main.MdiChildren
            item.Close()
        Next
        Dim frm As New EmpAccountMaintain
        AddHandler frm.FormClosed, AddressOf My.Forms.main.OnAccountMaintain_FormClosed
        AddHandler frm.onSendMessage, AddressOf My.Forms.main.onSendMessage
        frm.MdiParent = My.Forms.main
        frm.Show()
    End Sub

    Private Sub btnImageRepository_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnImageRepository.Click
        Dim appCode As String = "Img"
        If Not Emp.Permission(appCode, Emp.enuPermissionType.enable_access, True) Then
            Exit Sub
        End If

        For Each item In My.Forms.main.MdiChildren
            item.Close()
        Next
        Dim frm As New ImageViewer
        AddHandler frm.FormClosed, AddressOf My.Forms.main.OnImageBrowser_FormClosed

        frm.MdiParent = My.Forms.main
        frm.Show()
    End Sub

    Private Sub btnEnc_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnEnc.Click
        Dim appCode As String = "Enc"
        If not Emp.Permission(appCode, Emp.enuPermissionType.enable_access, True) Then
            Exit Sub
        End If

        Dim frm As New Encrypt
        frm.ShowDialog(Me)
    End Sub

    Private Sub btnProgramControl_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnProgramControl.Click
        Dim appCode As String = "PrgCtrl"
        If not Emp.Permission(appCode, Emp.enuPermissionType.enable_access, True) Then
            Exit Sub
        End If
        'My.Forms.main.mnuAppPermissions.PerformClick()
        Dim frm As New frm程式權限控管
        frm.ShowDialog(Me)
        InitLoad()
        'frm.MdiParent = My.Forms.main
        'frm.Show()
    End Sub


    Private Sub btnAutoNumGen_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAutoNumGen.Click
        Dim appCode As String = "NumGen"
        If not Emp.Permission(appCode, Emp.enuPermissionType.enable_access, True) Then
            Exit Sub
        End If

        Dim frm As New NumGenSys
        frm.ShowDialog(Me)
    End Sub

    Private Sub btnMaterialCostSetting_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnTherapyCostSetting.Click
        main.OpenApp("CurePrice")
        'Dim perm = CurrentUser.instance.LoginInfo.ValidatePermission("CurePrice")
        'If Not perm.enable_access Then
        '    Factory.AccessDeny()
        '    Exit Sub
        'End If

        'Dim frm As New HealItemSetting
        'AddHandler frm.OnSendMessage, AddressOf onSendMessage
        'frm.ShowDialog(Me)
    End Sub

    Sub OnSendMessage(ByVal msg As String, ByVal title As String)
        MessageBox.Show(msg, title)
    End Sub

    Private Sub btnCAMSetting_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCAMSetting.Click
        Dim appCode As String = "CamSet"
        If not Emp.Permission(appCode, Emp.enuPermissionType.enable_access, True) Then
            Exit Sub
        End If

        Dim Dispositivos As Filters
        Try
            Dispositivos = New Filters
            Dim selectCam As New ChooseCam
            If selectCam.ShowDialog(My.Forms.main) = Windows.Forms.DialogResult.OK Then

            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "系統警告")
        End Try
    End Sub

    Private Sub btnCustomerCategory_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCustomerCategory.Click
        Dim appCode As String = "CustCat"
        If not Emp.Permission(appCode, Emp.enuPermissionType.enable_access, True) Then
            Exit Sub
        End If

        Dim frm As New frmCustCategory
        If frm.ShowDialog(Me) = DialogResult.OK Then

        End If
    End Sub

    Private Sub btnComapnyProfile_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnComapnyProfile.Click
        Dim appCode As String = "CompSet"
        If not Emp.Permission(appCode, Emp.enuPermissionType.enable_access, True) Then
            Exit Sub
        End If

        Dim frm As New frmCompanyProfile
        frm.ShowDialog(Me)
    End Sub

    Private Sub btnPositionSetting_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPositionSetting.Click
        Dim appCode As String = "PosSet"
        If not Emp.Permission(appCode, Emp.enuPermissionType.enable_access, True) Then
            Exit Sub
        End If

        Dim frm As New frmPosition
        frm.ShowDialog(Me)
    End Sub

    Private Sub btnTreatBasicSetting_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim appCode As String = ""
        If not Emp.Permission(appCode, Emp.enuPermissionType.enable_access, True) Then
            Exit Sub
        End If
    End Sub

    Private Sub btnFacilitySetting_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'Dim appCode As String = ""
        'If Not Emp.Permission(appCode, Emp.enuPermissionType.enable_access, True) Then
        '    Exit Sub 
        'End If
    End Sub

    Private Sub btnBonusCalc_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBonusCalc.Click
        main.OpenApp("CommConfig")
    End Sub

    Private Sub btnPerfCalc_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        main.OpenApp("BonusCalc")
    End Sub

    Private Sub UltraButton20_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UltraButton20.Click
        If Not Emp.Permission("BankInfo", Emp.enuPermissionType.enable_access, True) Then
            Exit Sub
        End If
        Dim frm As New frmBankInfo
        frm.ShowDialog()
    End Sub

    Private Sub UltraButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UltraButton1.Click
        'If Not Emp.Permission("BankInfo", Emp.enuPermissionType.enable_access, True) Then
        '    Exit Sub
        'End If
        Dim frm As New selectors.frmNonOrderCategory
        frm.FormMode = selectors.frmNonOrderCategory.enuFormMode.Modify
        frm.ShowDialog()
    End Sub

    Private Sub btnFacilitySetting_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFacilitySetting.Click
        If Not Emp.Permission("RootSet", Emp.enuPermissionType.enable_access, True) Then
            Exit Sub
        End If

        Dim frm As New frmProdRoot
        frm.SelectType = frmProdRoot.enuSelectType.ProdItem
        frm.FormMode = frmProdRoot.enuFormMode.ModifyMode
        frm.ShowDialog()
    End Sub

    Private Sub btnTreatBasicSetting_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnTreatBasicSetting.Click
        If Not Emp.Permission("SubCatSet", Emp.enuPermissionType.enable_access, True) Then
            Exit Sub
        End If

        Dim frm As New frmProdSubCategory
        frm.ShowDialog()
        'If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
        'Dim qry = frm.CatObj.Where(Function(p) p.deleted = False).ToList
        'qry.Insert(0, New BeautyDAL.prod_sub_category With {.prod_sub_cat = "無", .pkey_sub_cat = Nothing})
        'cbxProdSubCat.DataSource = qry
        'cbxProdSubCat.DisplayMember = "prod_sub_cat"
        'cbxProdSubCat.ValueMember = "pkey_sub_cat"
        'End If
    End Sub

    Private Sub UltraButton2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UltraButton2.Click
        If Not Emp.Permission("PTypeSet", Emp.enuPermissionType.enable_access, True) Then
            Exit Sub
        End If

        Dim frm As New frmProdCategory
        frm.ShowDialog()
    End Sub

    Private Sub UltraButton28_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UltraButton28.Click
        Dim frm As New frmEventColorSetting
        frm.ShowDialog()
    End Sub

    Private Sub UltraButton3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UltraButton3.Click
        Dim frm As New frmFacilities
        frm.ShowDialog()
    End Sub

    Private Sub UltraButton5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UltraButton5.Click
        If Not Emp.Permission("OpCostCat", Emp.enuPermissionType.enable_access, True) Then
            Exit Sub
        End If

        Dim frm As New frmTherapyCostCategorySetting
        frm.ShowDialog(Me)
    End Sub

    Private Sub UltraButton4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UltraButton4.Click
        If Not Emp.Permission("ProcedureTypeSetting", Emp.enuPermissionType.enable_access, False) Then
            Exit Sub
        End If

        'Dim frm As New frmOperateCostSetting
        'frm.ShowDialog(Me)

        'Dim frm As New frmPortraitRightProcedureType(frmPortraitRightProcedureType.enuFormMode.Setting)
        Dim frm As New frmPortraitRightProcedureType(frmPortraitRightProcedureType.enuFormMode.Setting)
        frm.ShowDialog(Me)

    End Sub

    Private Sub UltraButton6_Click(sender As Object, e As EventArgs)
        Dim appCode As String = "BPApproval"
        If Not Emp.Permission(appCode, Emp.enuPermissionType.enable_access, True) Then
            Exit Sub
        End If

        MessageBox.Show("此功能暫時關閉", "系統提示", MessageBoxButtons.OK)
        'Dim frm As New frmPosPermissionInApp
        'frm.ShowDialog(Me)

    End Sub

    Private Sub UltraButton7_Click(sender As Object, e As EventArgs) Handles UltraButton7.Click
        If Not Emp.Permission("CriticalItem", Emp.enuPermissionType.enable_access, False) Then
            MessageBox.Show("目前使用者沒有權限登入此作業", "安全警告", MessageBoxButtons.OK)
            Exit Sub
        End If

        Dim frm As New frm重要銷售項目
        frm.ShowDialog(Me)

    End Sub

    Private Sub UltraButton8_Click(sender As Object, e As EventArgs) Handles UltraButton8.Click
        If Not Emp.Permission("UserLogin", Emp.enuPermissionType.enable_access, False) Then
            Factory.AccessDeny()
            Exit Sub
        End If

        Dim frm As New frm使用者登入查詢
        AddHandler frm.FormClosed, AddressOf My.Forms.main.OnAccountMaintain_FormClosed
        frm.ShowDialog(Me)
    End Sub

    Private Sub UltraButton9_Click(sender As Object, e As EventArgs) Handles UltraButton9.Click
        Dim appCode As String = "PHOTOSETTING"
        If Not Emp.Permission(appCode, Emp.enuPermissionType.enable_access, True) Then
            Exit Sub
        End If

        Dim frm As New frmPhotoSettings
        frm.ShowDialog(Me)
    End Sub

    Private Sub btnLocalized_Click(sender As Object, e As EventArgs) Handles btnLocalized.Click
        If Not Emp.Permission("Localized", Emp.enuPermissionType.enable_access, False) Then
            Dim msg As String = My.Resources.Language.AccessDeniedMessage
            Dim caption As String = My.Resources.Language.SystemWarning
            MessageBox.Show(msg, caption, MessageBoxButtons.OK)
            Exit Sub
        End If
        Dim frm As New frmChangeLocalization
        frm.ShowDialog(Me)
    End Sub

    Private Sub btnOrderFilter_Click(sender As Object, e As EventArgs) Handles btnOrderFilter.Click
        main.OpenApp("OrderFilter")
    End Sub

    Private Sub btnPractitionerServiceItems_Click(sender As Object, e As EventArgs) Handles btnPractitionerServiceItems.Click
        Dim app_code As String = "RecProdConfig" '"RecConfig"
        If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_access, True) Then
            Exit Sub
        End If

        Dim frm1 As New frm使用耗材項目設定
        frm1.ShowDialog(Me)

        'Dim frm As New mnu療程記錄項目清單
        'If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
        '    'Select Case frm.SelectedForm
        '    '    Case mnu療程記錄項目清單.enuFormMode.手術使用耗材清單設定
        '    '        Dim frm1 As New frm使用耗材項目設定
        '    '        frm1.ShowDialog(Me)
        '    '    Case mnu療程記錄項目清單.enuFormMode.醫美師服務項目設定
        '    '        Dim frm1 As New frm醫美師服務項目設定
        '    '        frm1.ShowDialog(Me)
        '    'End Select
        'End If

    End Sub

    Private Sub UltraButton10_Click(sender As Object, e As EventArgs) Handles UltraButton10.Click
        Dim app_code As String = "RecPracSvcConfig"
        If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_access, True) Then
            Exit Sub
        End If

        Dim frm1 As New frm醫美師服務項目設定
        frm1.ShowDialog(Me)
    End Sub

    Private Sub btnConsistantCheckException_Click(sender As Object, e As EventArgs) Handles btnConsistantCheckException.Click
        '一致性檢查例外清單
        Dim app_code As String = "ChkExcList"
        If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_access, True) Then
            Exit Sub
        End If

        Dim frm1 As New frm一致性檢查例外清單
        frm1.ShowDialog(Me)
    End Sub

    Private Sub btnExportAudit_Click(sender As Object, e As EventArgs) Handles btnExportAudit.Click
        If Not Emp.Permission("ExportAudit", Emp.enuPermissionType.enable_access, False) Then
            Factory.AccessDeny()
            Exit Sub
        End If

        Dim frm As New frm匯出稽查
        AddHandler frm.FormClosed, AddressOf My.Forms.main.OnAccountMaintain_FormClosed
        frm.ShowDialog(Me)
    End Sub

    Dim pb As frmLoadingData = My.Forms.frmLoadingData
    Private Sub UltraButton11_Click(sender As Object, e As EventArgs) Handles btnRestoreDbB.Click
        Dim connStr As String = Factory.ConnStr
        If connStr.Contains("clinicB") Then
            MessageBox.Show("你己經在資料庫(B)", "提醒", MessageBoxButtons.OK)
            Exit Sub
        End If
        If Not bwRestoreDB.IsBusy Then
            If pb.IsDisposing Then
                pb = My.Forms.frmLoadingData
            End If
            pb.ShowLoadingBar("資料庫(B) 還原中...")
            Factory.ShowBalloonTip("開始還原資料庫(B)")
            bwRestoreDB.RunWorkerAsync()
        End If
    End Sub

    Private Sub bwRestoreDB_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwRestoreDB.DoWork
        Dim rs = Factory.RestoreDatabaseToAnother()
        e.Result = rs 
    End Sub

    Private Sub bwRestoreDB_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwRestoreDB.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result 
                        If rs.IsSuccess Then
                            Factory.ShowBalloonTip("資料庫(B)還原成功")
                        Else
                            MessageBox.Show(rs.message,"系統錯誤", MessageBoxButtons.OK )
                        End If
                    End Sub)
    End Sub

    Private Sub UltraButton6_Click_1(sender As Object, e As EventArgs) Handles UltraButton6.Click
        If Not CurrentUser.instance.LoginInfo.HasPosition("系統管理員") Then
            MessageBox.Show("僅[系統管理員]可以使用此設定", "警告", MessageBoxButtons.OK)
            Exit Sub
        End If
        Dim frm As New frmIdleTimeoutSetting()
        frm.ShowDialog(Me)
    End Sub

    Private Sub UltraButton11_Click_1(sender As Object, e As EventArgs) Handles UltraButton11.Click
        Dim appCode As String = "OnlineEditor"
        If Not Emp.Permission(appCode, Emp.enuPermissionType.enable_access, True) Then
            Exit Sub
        End If

        Dim frm As New frmOnlineEditorName()
        frm.ShowDialog(Me)
    End Sub

    Private Sub UltraButton12_Click(sender As Object, e As EventArgs) Handles UltraButton12.Click
        'OLDistSetting
        '行銷配客設定
        Dim app_code As String = "OLDistSetting"
        If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_access, True) Then
            Exit Sub
        End If

        Dim frm1 As New frm行銷配客設定()
        frm1.ShowDialog(Me)
    End Sub

    Private Sub UltraButton13_Click(sender As Object, e As EventArgs) Handles UltraButton13.Click
        '開刀房季獎金設定
        Dim app_code As String = "OpRoomBonusConfig"
        If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_access, True) Then
            Exit Sub
        End If

        Dim frm1 As New frm開刀房季獎金設定
        frm1.ShowDialog(Me)
    End Sub

    Private Sub UltraButton14_Click(sender As Object, e As EventArgs) Handles UltraButton14.Click
        'frm獎金發放設定
        Dim app_code As String = "BonusReleaseSetting"
        If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_access) Then
            Exit Sub
        End If

        Dim frm1 As New frm獎金發放設定
        frm1.ShowDialog(Me)
    End Sub

    Private Sub btnElecDoc_Click(sender As Object, e As EventArgs) Handles btnElecDoc.Click
        '電子表單
        Dim app_code As String = "EDOCSETTING"
        If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_access) Then
            Exit Sub
        End If
        Dim frm As New frmElecDocSetting()
        frm.Show(Me)
    End Sub

    Private Sub UltraButton16_Click(sender As Object, e As EventArgs) Handles UltraButton16.Click
        'Dim frm As New BarcodeGen()
        'frm.Show()
    End Sub
End Class