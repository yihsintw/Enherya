Imports Infragistics.Win.UltraWinGrid
'Imports Infragistics.saleConfigs
Imports BeautyDAL
Imports BeautyBase
Imports Infragistics.Win
Imports System.ComponentModel

Public Class frmCommConfig
    ''' <summary>
    ''' 麻醉成本計算啟動狀態
    ''' </summary>
    ''' <returns></returns>
    Public Property AnesthCalStatus As sys_config = New sys_config With {.intVal = 0, .name = "ANESTH_CAL", .description = "麻醉師成本計算20241025"}

    Public Property NonemployeeReferrals As List(Of ord010_ReferralRate)

    Private _ReferralExceptions As New List(Of comm_referral_exception)
    Public Property ReferralExceptions() As List(Of comm_referral_exception)
        Get
            Return _ReferralExceptions
        End Get
        Set(ByVal value As List(Of comm_referral_exception))
            _ReferralExceptions = value
        End Set
    End Property

    Public Property AnesthCostList As List(Of comm_AnesthCost)

    Private _AnaesthCostList As List(Of comm_anaesth_cost)
    Public Property AnaesthCostList() As List(Of comm_anaesth_cost)
        Get
            Return _AnaesthCostList
        End Get
        Set(ByVal value As List(Of comm_anaesth_cost))
            _AnaesthCostList = value
        End Set
    End Property

    Private _saleConfigs As List(Of comm_sale_config)
    Public Property saleConfigs() As List(Of comm_sale_config)
        Get
            Return _saleConfigs
        End Get
        Set(ByVal value As List(Of comm_sale_config))
            _saleConfigs = value
        End Set
    End Property

    Private _TransferAmountList As List(Of comm_transfer_amount)
    Public Property TransferAmountList() As List(Of comm_transfer_amount)
        Get
            Return _TransferAmountList
        End Get
        Set(ByVal value As List(Of comm_transfer_amount))
            _TransferAmountList = value
        End Set
    End Property
    Private _TransferMonthList As List(Of comm_transfer_month)
    Public Property TransferMonthList() As List(Of comm_transfer_month)
        Get
            Return _TransferMonthList
        End Get
        Set(ByVal value As List(Of comm_transfer_month))
            _TransferMonthList = value
        End Set
    End Property


    Private _saleBonusConfigs As List(Of comm_sale_bonus_config)
    Public Property saleBonusConfigs() As List(Of comm_sale_bonus_config)
        Get
            Return _saleBonusConfigs
        End Get
        Set(ByVal value As List(Of comm_sale_bonus_config))
            _saleBonusConfigs = value
        End Set
    End Property

    'Private _saleBonusConfigs_P As List(Of comm_sale_bonus_config)
    'Public Property saleBonusConfigs_P() As List(Of comm_sale_bonus_config)
    '    Get
    '        Return _saleBonusConfigs_P
    '    End Get
    '    Set(ByVal value As List(Of comm_sale_bonus_config))
    '        _saleBonusConfigs_P = value
    '    End Set
    'End Property


    Private _cashConfig As comm_config
    Public Property cashConfig() As comm_config
        Get
            Return _cashConfig
        End Get
        Set(ByVal value As comm_config)
            _cashConfig = value
        End Set
    End Property

    Private _creditCostConfig As comm_config
    Public Property creditCostConfig() As comm_config
        Get
            Return _creditCostConfig
        End Get
        Set(ByVal value As comm_config)
            _creditCostConfig = value
        End Set
    End Property

    Private _salePercFromConsultant As comm_config
    Public Property salePercFromConsultant() As comm_config
        Get
            Return _salePercFromConsultant
        End Get
        Set(ByVal value As comm_config)
            _salePercFromConsultant = value
        End Set
    End Property

    Private _salePercFromManager As comm_config
    Public Property salePercFromManager() As comm_config
        Get
            Return _salePercFromManager
        End Get
        Set(ByVal value As comm_config)
            _salePercFromManager = value
        End Set
    End Property

    Private _operateConfigs As List(Of comm_operate_config)
    Public Property operateConfigs() As List(Of comm_operate_config)
        Get
            Return _operateConfigs
        End Get
        Set(ByVal value As List(Of comm_operate_config))
            _operateConfigs = value
        End Set
    End Property

    Private _healItems As List(Of heal_item)
    Public Property healItems() As List(Of heal_item)
        Get
            Return _healItems
        End Get
        Set(ByVal value As List(Of heal_item))
            _healItems = value
        End Set
    End Property

    Private _transferConfig As comm_config
    Public Property transferConfig() As comm_config
        Get
            Return _transferConfig
        End Get
        Set(ByVal value As comm_config)
            _transferConfig = value
        End Set
    End Property

    Private _saleConfig As comm_config
    Public Property saleConfig() As comm_config
        Get
            Return _saleConfig
        End Get
        Set(ByVal value As comm_config)
            _saleConfig = value
        End Set
    End Property

    Private _comm_calc As List(Of BeautyDAL.comm_calc)
    Public Property calcLst() As List(Of BeautyDAL.comm_calc)
        Get
            Return _comm_calc
        End Get
        Set(ByVal value As List(Of BeautyDAL.comm_calc))
            _comm_calc = value
        End Set
    End Property

    Private _managerList As List(Of comm_manager)
    Public Property ManagerList() As List(Of comm_manager)
        Get
            Return _managerList
        End Get
        Set(ByVal value As List(Of comm_manager))
            _managerList = value
        End Set
    End Property
    Private _SummConsultantList As List(Of comm_consultant)
    Public Property SummConsultantList() As List(Of comm_consultant)
        Get
            Return _SummConsultantList
        End Get
        Set(ByVal value As List(Of comm_consultant))
            _SummConsultantList = value
        End Set
    End Property

    Private _vol_units As List(Of sys_volume_unit)
    Public Property vol_units() As List(Of sys_volume_unit)
        Get
            Return _vol_units
        End Get
        Set(ByVal value As List(Of sys_volume_unit))
            _vol_units = value
        End Set
    End Property

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "計量單位設定"
                Dim frm As New frmVolumelUnit
                If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                    vol_units = frm.UnitObj.Where(Function(p) p.deleted = False).ToList

                    Dim vl As ValueList

                    If grdCommItems.DisplayLayout.ValueLists.Exists("med_unit") Then
                        vl = grdCommItems.DisplayLayout.ValueLists("med_unit")
                        vl.ValueListItems.Clear()
                    Else
                        vl = grdCommItems.DisplayLayout.ValueLists.Add("med_unit")
                    End If
                    For Each item In vol_units
                        vl.ValueListItems.Add(item.unit, item.unit)
                    Next
                    grdCommItems.Rows.Band.Columns("med_unit").ValueList = vl
                End If
            Case "手術調整比率設定"
                Dim frm As New frm手術調整比率設定()
                frm.ShowDialog(Me)

            Case "總表檢視權限設定"
                Dim frm As New frm程式權限控管(frm程式權限控管.enuPermType.個人權限, "SummBonus")
                frm.ShowDialog(Me)
            Case "獎金檢視權限設定"
                Dim frm As New frm獎金檢視權限設定
                frm.ShowDialog(Me)

            Case "醫美師操作部位數獎金設定"

            Case "mnuClose"
                Me.Close() 'Me.DialogResult = Windows.Forms.DialogResult.OK
            Case "mnuSave"
                Try
                    'operateConfigs 
                    grdCommItems.PerformAction(UltraGridAction.ExitEditMode)
                    grdAnaesthCost.PerformAction(UltraGridAction.ExitEditMode)
                    grdTSF_HealItem.PerformAction(UltraGridAction.ExitEditMode)
                    grdSaleConfig.PerformAction(UltraGridAction.ExitEditMode)
                    grdSaleBonusConfig.PerformAction(UltraGridAction.ExitEditMode)
                    grdSaleConfig.PerformAction(UltraGridAction.ExitEditMode)
                    grdItemConfigs_S.PerformAction(UltraGridAction.ExitEditMode)
                    grdSaleBonusConfig.PerformAction(UltraGridAction.ExitEditMode)
                    grdSaleBonusConfig_P.PerformAction(UltraGridAction.ExitEditMode)
                    grdReferralExceptions.PerformAction(UltraGridAction.ExitEditMode)
                    grdNonemployeeReferral.PerformAction(UltraGridAction.ExitEditMode)

                    grdSaleItems.PerformAction(UltraGridAction.ExitEditMode)
                    grdSubCat_S.PerformAction(UltraGridAction.ExitEditMode)
                    grdSummTransfer.PerformAction(UltraGridAction.ExitEditMode)
                    grdSummTransferMonth.PerformAction(UltraGridAction.ExitEditMode)
                    grdSummConsultants.PerformAction(UltraGridAction.ExitEditMode)
                    grd保養品.PerformAction(UltraGridAction.ExitEditMode)
                    grdDoctorBaseCost.PerformAction(UltraGridAction.ExitEditMode)

                    If Not bwUpdate.IsBusy Then
                        pb.ShowLoadingBar("更新貟料中 ...")
                        bwUpdate.RunWorkerAsync()
                    End If
                Catch ex As Exception
                    Factory.ShowBalloonTip(ex.Message, "更新失敗")
                End Try
        End Select
    End Sub

    Function UpdateConfigs() As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            rs = CommFactory.UpdateCommConfig(cashConfig)
            'rs = CommFactory.UpdateCommConfig(cashProdConfig)
            If rs.IsSuccess Then
                rs = CommFactory.UpdateCommConfig(creditCostConfig)
                rs = CommFactory.UpdateCommConfig(salePercFromManager)
                rs = CommFactory.UpdateCommConfig(salePercFromConsultant)
                rs = CommFactory.UpdateCommConfig(salePercFromBeauty_P)
                rs = CommFactory.UpdateCommConfig(salePercFromConsultant_P)
                If Not rs.IsSuccess Then
                    Throw New Exception(rs.message)
                End If
                rs = CommFactory.UpdateCommConfig(saleConfig)
                If rs.IsSuccess Then
                    rs = CommFactory.UpdateCommConfig(transferConfig)
                    If rs.IsSuccess Then
                        operateConfigs.Clear()
                    End If
                End If
            End If
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Dim pb As frmLoadingData = My.Forms.frmLoadingData

    Private Sub frmCommConfig_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If pb IsNot Nothing Then
            pb.Hide()
            pb.Dispose()
            pb = Nothing
        End If
    End Sub

    Private Sub frmBonusMaintain_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        pb.ShowLoadingBar()
        pnlAnaesthCost.Visible = False
        grdCommItems.Visible = False
        grdSaleBonusConfig.Enabled = False

        bwLoadSaleBonusConfigs.RunWorkerAsync()

        grdOperatePosition.Enabled = False
        bwLoadOperateConfigs.RunWorkerAsync()

        bwLoadCommConfig.RunWorkerAsync()

        grdHealMaster.Enabled = False
        bwLoadMaster.RunWorkerAsync()

        bwInitLoad.RunWorkerAsync()

        grdSalePosition.Enabled = False
        bwLoadData.RunWorkerAsync()
    End Sub

    Sub LoadData()
        'LoadCommConfig()
        'LoadOperateConfigs()
        LoadSaleConfigs()
        'LoadSaleBonusConfigs()
        TransferAmountList = CommFactory.GetTransferAmountList
        TransferMonthList = CommFactory.GetTransferMonthList
        ManagerList = CommFactory.GetManagers
        SummConsultantList = CommFactory.GetSummConsultants
        EmpPositionList = Emp.GetAllEmployees()
    End Sub
    Dim EmpPositionList As List(Of empp010)

    Private _ProdPercList As List(Of prod010)
    Public Property ProdPercList() As List(Of prod010)
        Get
            Return _ProdPercList
        End Get
        Set(ByVal value As List(Of prod010))
            _ProdPercList = value
        End Set
    End Property

    Sub LoadSaleBonusConfigs()
        saleBonusConfigs = CommFactory.GetCommSaleBonusConfigs()
        ProdPercList = CommFactory.Get保養品百分比
    End Sub

    Sub LoadSaleConfigs()
        saleConfigs = CommFactory.GetCommSaleConfigs
    End Sub


    Private _MasterList As List(Of heal_master)
    Public Property MasterList() As List(Of heal_master)
        Get
            Return _MasterList
        End Get
        Set(ByVal value As List(Of heal_master))
            _MasterList = value
        End Set
    End Property

    Sub LoadHealInfo()

        '產品
        'txtProdCashPerc.DataBindings.Add("text", cashProdConfig, "perc1", True, DataSourceUpdateMode.OnPropertyChanged, 0.3)
        dsItemRoot.Rows.SetCount(ProdRootList.Count)
        For i As Integer = 0 To ProdRootList.Count - 1
            Dim dr = grdItemRoot_T.Rows(i)
            With dr
                .Tag = ProdRootList(i)
                .Cells("pkey_root").Value = ProdRootList(i).pkey_root
                .Cells("item_name").Value = ProdRootList(i).item_name
                .Update()
            End With
        Next

        dsItemRoot_S.Rows.SetCount(ProdRootList.Count)
        For i As Integer = 0 To ProdRootList.Count - 1
            Dim dr = grdItemRoot_S.Rows(i)
            With dr
                .Tag = ProdRootList(i)
                .Cells("pkey_root").Value = ProdRootList(i).pkey_root
                .Cells("item_name").Value = ProdRootList(i).item_name
                .Update()
            End With
        Next
    End Sub

    Sub LoadOperateConfigs()
        operateConfigs = CommFactory.GetOperateConfigs_ex
        AnaesthCostList = CommFactory.Get麻醉成本()
        AnesthCostList = CommFactory.Get麻醉費率表()
        AnesthCalStatus = CommFactory.Get麻醉成本計算啟動狀態()
    End Sub

    Sub LoadCommConfig()
        Dim lst = CommFactory.GetCommConfigs
        '療程收現獎金比率
        cashConfig = lst.Where(Function(p) p.comm_type = "C").FirstOrDefault
        '產品收現獎金比率
        'cashProdConfig = lst.Where(Function(p) p.comm_type = "PC").FirstOrDefault

        '刷卡成本比率
        creditCostConfig = lst.Where(Function(p) p.comm_type = "CC").FirstOrDefault
        '療程
        '績效-諮詢師比例
        salePercFromConsultant = lst.Where(Function(p) p.comm_type = "SC").FirstOrDefault
        '績效-醫美師比例
        salePercFromManager = lst.Where(Function(p) p.comm_type = "SM").FirstOrDefault

        '保養品
        '績效-諮詢師比例
        salePercFromConsultant_P = lst.Where(Function(p) p.comm_type = "PSC").FirstOrDefault
        '績效-醫美師比例
        salePercFromBeauty_P = lst.Where(Function(p) p.comm_type = "PSB").FirstOrDefault

        transferConfig = lst.Where(Function(p) p.comm_type = "T").FirstOrDefault
        saleConfig = lst.Where(Function(p) p.comm_type = "S").FirstOrDefault

        If cashConfig Is Nothing Then
            cashConfig = New comm_config
            cashConfig.pkey = Guid.NewGuid
            cashConfig.perc1 = 0.3
            cashConfig.comm_type = "C"
        End If

        If creditCostConfig Is Nothing Then
            creditCostConfig = New comm_config
            creditCostConfig.pkey = Guid.NewGuid
            creditCostConfig.perc1 = 3
            creditCostConfig.comm_type = "CC"
        End If

        If salePercFromManager Is Nothing Then
            salePercFromManager = New comm_config
            salePercFromManager.pkey = Guid.NewGuid
            salePercFromManager.perc1 = 3
            salePercFromManager.comm_type = "SM"
        End If

        If salePercFromConsultant Is Nothing Then
            salePercFromConsultant = New comm_config
            salePercFromConsultant.pkey = Guid.NewGuid
            salePercFromConsultant.perc1 = 3
            salePercFromConsultant.comm_type = "SC"
        End If

        If salePercFromBeauty_P Is Nothing Then
            salePercFromBeauty_P = New comm_config
            salePercFromBeauty_P.pkey = Guid.NewGuid
            salePercFromBeauty_P.perc1 = 3
            salePercFromBeauty_P.comm_type = "PSB"
        End If

        If salePercFromConsultant_P Is Nothing Then
            salePercFromConsultant_P = New comm_config
            salePercFromConsultant_P.pkey = Guid.NewGuid
            salePercFromConsultant_P.perc1 = 3
            salePercFromConsultant_P.comm_type = "PSC"
        End If

        '取得轉介獎金例外
        ReferralExceptions = CommFactory.Get轉介獎金例外

        '外部人員轉介清單
        NonemployeeReferrals = CommFactory.Get外部人員轉介清單()

        '經理獎金參數設定
        managerBonusRate = CommFactory.Get經理獎金參數設定()
    End Sub
    Dim managerBonusRate As comm_config
    Sub LoadCalcList()
        'calcLst = BeautyBase.CommFactory.GetComm_Calcs()
    End Sub

    Private posLst As List(Of sec_Position)
    Sub InitLoad()
        Dim operateEmps() As String = {"護士", "醫生"} '{"護士", "醫生", "醫美師"}
        Dim operateEmpList = posLst.Where(Function(p) operateEmps.Contains(p.position)).ToList()
        dsPosList.Rows.SetCount(operateEmpList.Count)
        For i As Integer = 0 To operateEmpList.Count - 1
            Dim dr = grdOperatePosition.Rows(i)
            With operateEmpList(i)
                dr.Tag = operateEmpList(i)
                dr.Cells("position").Value = .position
                dr.Cells("position_id").Value = .position_id
                dr.Update()
            End With
        Next

        Dim saleEmps() As String = {"諮詢師", "醫美師"} '{"經理", "醫美師", "諮詢師"}
        Dim saleEmpList = posLst.Where(Function(p) saleEmps.Contains(p.position)).ToList()
        dsSalePosition.Rows.SetCount(saleEmpList.Count)
        For i As Integer = 0 To saleEmpList.Count - 1
            Dim dr = grdSalePosition.Rows(i)
            With saleEmpList(i)
                dr.Tag = saleEmpList(i)
                dr.Cells("position").Value = .position
                dr.Cells("position_id").Value = .position_id
                dr.Update()
            End With
        Next
        'pnlSaleFrame.Visible = False
        If grdSalePosition.Rows.Count > 0 Then
            grdSalePosition.Rows(0).Activated = True
            LoadHealMaster()
        End If

        dsSalePosition_P.Rows.SetCount(saleEmpList.Count)
        For i As Integer = 0 To saleEmpList.Count - 1
            Dim dr = grdSalePosition_P.Rows(i)
            With saleEmpList(i)
                dr.Tag = saleEmpList(i)
                dr.Cells("position").Value = .position
                dr.Cells("position_id").Value = .position_id
                dr.Update()
            End With
        Next

        LoadGroupNumberCombo()
        LoadGroupCombo()
        LoadGroupManagerGrid()
        LoadGroupSpecialMemberGrid()
        LoadGroupPractitionerGrid()
    End Sub

    Sub LoadGroupPractitionerGrid()
        dsGroupPractitioner.Rows.Clear()
        dsGroupPractitioner.Rows.SetCount(group_practitioners.Count)
        For i As Integer = 0 To group_practitioners.Count - 1
            Dim gr = grdGroupPractitioner.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = group_practitioners(i)
            dr.Tag = gr.Tag
            dr.SetCellValue("amount_level", group_practitioners(i).AmountLevelDisplay)
            dr.SetCellValue("ratio", group_practitioners(i).ratio)
            gr.Update()
        Next
    End Sub

    Sub LoadGroupSpecialMemberGrid()
        dsGroupSpecialMember.Rows.Clear()
        dsGroupSpecialMember.Rows.SetCount(group_special_members.Count)
        For i As Integer = 0 To group_special_members.Count - 1
            Dim gr = grdGroupSpecialMember.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = group_special_members(i)
            dr.Tag = gr.Tag
            dr.SetCellValue("emp_name", group_special_members(i).emp_name)
            dr.SetCellValue("position", group_special_members(i).position)
            gr.Update()
        Next
    End Sub

    Sub LoadGroupManagerGrid()
        dsGroupManager.Rows.Clear()
        dsGroupManager.Rows.SetCount(group_managers.Count)
        For i As Integer = 0 To group_managers.Count - 1
            Dim gr = grdGroupManager.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = group_managers(i)
            dr.Tag = gr.Tag
            dr.SetCellValue("amount_level", group_managers(i).AmountLevelDisplay)
            dr.SetCellValue("ratio", group_managers(i).ratio)
            dr.SetCellValue("preset_amount", group_managers(i).PresetAmountDisplay)
            gr.Update()
        Next
    End Sub

    Sub LoadGroupCombo()
        cboGroup.DataSource = groups
        cboGroup.DisplayMember = "group_name"
        cboGroup.Value = "pkgy_group"
        btnAddGroup.Enabled = True
    End Sub

    Sub LoadGroupNumberCombo()
        cboGroupNumber.DataSource = group_numbers
        cboGroupNumber.DisplayMember = "group_num_display"
        cboGroupNumber.Value = "group_num"
        btnAddGroupNumber.Enabled = True
    End Sub
    Sub LoadHealMaster()
        Dim pos_id As Integer = grdSalePosition.ActiveRow.Cells("position_id").Value
        Dim pos_name As String = grdSalePosition.ActiveRow.Cells("position").Value
        lblSalePosition.Text = pos_name

        pnlSaleHealList.Visible = True
        'pnlItemBonusConfigs.Visible = True
        pnlSaleManagerPerc.Visible = False


        SetSaleBonusConfigs(pos_id)

        grdSaleMaster.ActiveRow = Nothing
        If grdSaleMaster.Selected.Rows.Count > 0 Then
            grdSaleMaster.Selected.Rows(0).Selected = False
        End If
        grdSaleMaster.Visible = True
        'dsCommItems.Rows.Clear()
        grdSaleItems.Visible = False
        pnlItemConfigs.Visible = False

        If grdSaleMaster.Selected.Rows.Count > 0 Then
            grdSaleMaster.Selected.Rows(0).Selected = False
        End If

        btnSaleBonusAdd.Enabled = True
        btnSaleBonusRemove.Enabled = False
    End Sub
    Private Sub grdPosition_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs)
        'Dim strPosition As String = ""
        'If grdPosition.Selected().Rows.Count > 0 Then
        '    strPosition = grdPosition.Selected.Rows(0).Cells("position").Value
        '    lblPosition.Text = String.Format("職等: {0}", strPosition)
        '    lblPosition.Tag = grdPosition.Selected.Rows(0).Cells("position_id").Value

        '    Dim lst = calcLst.Where(Function(p) p.position_id = grdPosition.Selected.Rows(0).Cells("position_id").Value).OrderBy(Function(p) p.min_sale)

        '    dsCalc.Rows.SetCount(lst.Count)
        '    For i As Integer = 0 To lst.Count - 1
        '        grdCalc.Rows(i).Tag = lst(i)
        '        With grdCalc.Rows(i)
        '            .Cells("pkey").Value = lst(i).pkey
        '            .Cells("position").Value = lst(i).position
        '            .Cells("position_id").Value = lst(i).position_id
        '            .Cells("ctype").Value = lst(i).ctype
        '            .Cells("min_sale").Value = lst(i).min_sale
        '            .Cells("pct").Value = lst(i).pct
        '            .Update()
        '        End With
        '    Next
        'End If
    End Sub

    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'If grdPosition.Selected.Rows.Count = 0 Then
        '    BeautyBase.Factory.ShowBalloonTip("請先選擇職等")
        '    Exit Sub
        'End If
        'Dim dr = grdCalc.Rows.Band.AddNew()
        'Dim calcObj = New BeautyDAL.comm_calc
        'calcLst.Add(calcObj)
        'calcObj.pkey = Guid.NewGuid()
        'calcObj.position_id = Convert.ToInt32(lblPosition.Tag)
        'calcObj.ctype = 1
        'calcObj.deleted = False

        'dr.Tag = calcObj
        'With calcObj
        '    dr.Cells("pkey").Value = .pkey
        '    dr.Cells("position_id").Value = .position_id
        '    dr.Cells("ctype").Value = .ctype
        'End With
    End Sub

    Private Sub grdCalc_AfterRowFilterDropDownPopulate(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterRowFilterDropDownPopulateEventArgs)

    End Sub

    Private Sub grdCalc_AfterRowUpdate(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.RowEventArgs)
        'grdCalc.Rows.OrderBy(Function(p) p.Cells("min_sale"))
    End Sub

    Private Sub grdCalc_InitializeLayout(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.InitializeLayoutEventArgs)
        Dim vl As ValueList

        If (Not e.Layout.ValueLists.Exists("ctype")) Then
            vl = e.Layout.ValueLists.Add("ctype")
            vl.ValueListItems.Add(1, "類型 1(累進)")
            vl.ValueListItems.Add(2, "類型 2(一般)")
        End If

        e.Layout.Bands(0).Columns("ctype").ValueList = e.Layout.ValueLists("ctype")


    End Sub

    Private Sub txtSale_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub txtSale_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'txtSale.SelectAll()
    End Sub


    Private Sub grdCalc_ClickCell(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.ClickCellEventArgs)
        e.Cell.SelectAll()
    End Sub

    Private Sub UltraButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'If grdCalc.Rows.Count = 0 Then
        '    BeautyBase.Factory.ShowBalloonTip("尚未加入試算表")
        'End If
        'Dim lst As New List(Of BeautyDAL.comm_calc)
        'For Each item In grdCalc.Rows
        '    lst.Add(item.Tag)
        'Next

        'Dim intType As Integer = cbxCType.Value
        'Dim saleValue As Integer = txtSale.Text
        'Dim accValue As Integer = 0
        'Dim bonus As Integer = 0
        'Dim prev_min As Integer = 0
        'Dim prev_pct As Integer = 0
        'Select Case intType
        '    Case 1
        '        '累積
        '        For Each item In lst.OrderBy(Function(p) p.min_sale)
        '            If saleValue > item.min_sale Then
        '                bonus += (item.min_sale - prev_min) * item.pct / 100
        '                prev_min = item.min_sale
        '                prev_pct = item.pct
        '            Else
        '                bonus += (saleValue - prev_min) * item.pct / 100
        '                prev_min = item.min_sale
        '                prev_pct = item.pct
        '                Exit For
        '            End If
        '        Next
        '        If saleValue > prev_min Then
        '            bonus += (saleValue - prev_min) * prev_pct / 100
        '        End If
        '        txtResult.Value = bonus
        '    Case 2
        '        '一般
        '        For Each item In lst.OrderBy(Function(p) p.min_sale)
        '            If saleValue <= item.min_sale Then
        '                bonus = saleValue * item.pct / 100
        '                Exit For
        '            End If
        '            prev_min = item.min_sale
        '            prev_pct = item.pct
        '        Next
        '        If lst.Count > 0 AndAlso bonus = 0 Then
        '            bonus = saleValue * prev_pct / 100
        '        End If
        '        txtResult.Value = bonus
        'End Select

    End Sub

    Private Sub grdCalc_AfterCellUpdate(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs)
        Select Case Trim(e.Cell.Column.Key).ToLower()
            Case "min_sale"
                CType(e.Cell.Row.Tag, BeautyDAL.comm_calc).min_sale = e.Cell.Value
            Case "pct"
                CType(e.Cell.Row.Tag, BeautyDAL.comm_calc).pct = e.Cell.Value
        End Select
    End Sub


    Private Sub grdCalc_BeforeRowsDeleted(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs)
        e.DisplayPromptMsg = False
        If MessageBox.Show("確定移除此試算規則?", "移除警告", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.No Then
            e.Cancel = True
        Else
            CType(e.Rows(0).Tag, BeautyDAL.comm_calc).deleted = True
        End If
    End Sub

    Private Sub grdCalc_AfterRowsDeleted(ByVal sender As Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub btnRemove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'If grdCalc.ActiveRow IsNot Nothing Then
        '    grdCalc.ActiveRow.Delete()
        'End If
    End Sub

    Private Sub grdOperate_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs)
        'If grdOperate.ActiveRow IsNot Nothing Then
        '    btnRemovePos.Enabled = True
        'Else
        '    btnRemovePos.Enabled = False
        'End If
    End Sub

    Private Sub btnRemovePos_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'If grdOperate.ActiveRow IsNot Nothing Then
        '    grdOperate.ActiveRow.Delete(False)
        'End If
    End Sub

    Private Sub grdOperate_BeforeRowsDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs)
        If MessageBox.Show(String.Format("確定移除此職位 [{0}]?", e.Rows(0).Cells("position").Value), "移除警告", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.No Then
            e.Cancel = True
        End If
    End Sub

    Private Sub btnAddPos_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'Dim lst() As String = {"經理", "諮詢師", "醫美師"}
        'Dim frm As New frmSelectPositions(lst.ToList())
        'If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
        '    Dim obj = frm.returnPosition
        '    Dim qry = grdOperate.Rows.Where(Function(p) p.Cells("position_id").Value = obj.position_id).FirstOrDefault
        '    If qry IsNot Nothing Then
        '        Factory.ShowBalloonTip("指定人員已經存在")
        '        Exit Sub
        '    End If
        '    Dim dr = grdOperate.Rows.Band.AddNew
        '    dr.Cells("pkey").Value = Guid.NewGuid
        '    dr.Cells("position").Value = obj.position
        '    dr.Cells("position_id").Value = obj.position_id
        '    dr.Cells("amount").Value = 40
        '    dr.Update()
        'End If
    End Sub

    Private Sub grdOperatePosition_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdOperatePosition.AfterSelectChange
        If grdOperatePosition.ActiveRow IsNot Nothing Then
            Dim pos_id As Integer = grdOperatePosition.ActiveRow.Cells("position_id").Value
            Dim pos_name As String = grdOperatePosition.ActiveRow.Cells("position").Value

            If operateConfigs IsNot Nothing Then
                Dim empList = EmpPositionList.Where(Function(p) p.positionList.Contains(pos_name)).ToList()
                Dim qry = (From emp In operateConfigs Where emp.position_id = pos_id Select emp.emp_id, emp.emp_name).Distinct().ToList()
                dsEmpList.Rows.SetCount(empList.Count)
                For i As Integer = 0 To empList.Count - 1
                    Dim gr = grdEmp.Rows(i)
                    Dim dr As UltraDataRow = gr.ListObject
                    gr.Tag = empList(i)
                    dr.Tag = empList(i)

                    gr.Cells("emp_id").Value = empList(i).emp_id
                    gr.Cells("emp_name").Value = empList(i).emp_name
                    gr.Update()
                Next
            End If

            Select Case pos_name
                Case "醫生"
                    grdCommItems.Rows.Band.Columns("item_name").Header.Caption = "療程細項代碼"
                    If grdEmp.Selected.Rows.Count > 0 Then
                        grdEmp.Selected.Rows(0).Selected = False
                    End If

                    dsCommItems.Rows.Clear()
                    If grdCommItems.Rows.Band.Columns.Count > 0 Then
                        grdCommItems.Rows.Band.Columns("perc").Hidden = False
                        grdCommItems.Rows.Band.Columns("med_unit").Hidden = False
                        grdCommItems.Rows.Band.Columns("unit_bonus").Hidden = False
                        grdCommItems.Rows.Band.Columns("amount").Hidden = True
                        grdCommItems.Rows.Band.Columns("parts_bonus").Hidden = False
                        grdCommItems.Rows.Band.Columns("single_bonus").Hidden = False
                    End If

                    grdCommItems.Visible = False
                    grdEmp.Visible = False
                    grdHealMaster.Visible = True
                    pnlAnaesthCost.Visible = False
                Case Else
                    pnlAnaesthCost.Visible = False
                    grdEmp.Visible = False
                    If pos_name = "護士" Then
                        grdCommItems.Rows.Band.Columns("item_name").Header.Caption = "人員群組"
                        grdCommItems.Rows.Band.Columns("amount").Header.Caption = "獎金(時)"
                        Dim obj = operateConfigs.Where(Function(p) p.log_type = "F").FirstOrDefault()
                        If obj Is Nothing Then
                            obj = New comm_operate_config
                            obj.pkey = Guid.NewGuid
                            obj.position_id = pos_id
                            obj.log_type = "F"
                            obj.amount = 50
                            obj.perc = 0
                            obj.emp_id = CurrentUser.instance.LoginInfo.emp_id
                            obj.emp_name = CurrentUser.instance.LoginInfo.emp_name
                            operateConfigs.Add(obj)
                        End If
                        dsCommItems.Rows.Clear()
                        dsCommItems.Rows.SetCount(1)
                        Dim gr = grdCommItems.Rows(0) '.Band.AddNew()
                        With gr
                            .Tag = obj
                            .Cells("pkey").Value = obj.pkey
                            .Cells("position_id").Value = obj.position_id
                            .Cells("heal_item_no").Value = obj.heal_item_no
                            .Cells("item_name").Value = "跟診人員"
                            .Cells("amount").Value = obj.amount
                            .Cells("perc").Value = obj.perc
                            .Cells("emp_id").Value = obj.emp_id
                            .Update()
                        End With

                        grdHealMaster.Visible = False
                        grdCommItems.Visible = True
                    Else
                        grdCommItems.Rows.Band.Columns("amount").Header.Caption = "操作獎金"
                        grdCommItems.Rows.Band.Columns("item_name").Header.Caption = "療程細項代碼"
                        grdHealMaster.Visible = True
                        grdCommItems.Visible = False
                        dsCommItems.Rows.Clear()
                    End If


                    If grdCommItems.Rows.Band.Columns.Count > 0 Then
                        grdCommItems.Rows.Band.Columns("perc").Hidden = True
                        grdCommItems.Rows.Band.Columns("amount").Hidden = False
                        grdCommItems.Rows.Band.Columns("med_unit").Hidden = True
                        grdCommItems.Rows.Band.Columns("unit_bonus").Hidden = True
                        grdCommItems.Rows.Band.Columns("parts_bonus").Hidden = True
                        grdCommItems.Rows.Band.Columns("single_bonus").Hidden = True
                    End If

            End Select

            If grdHealMaster.Selected.Rows.Count > 0 Then
                grdHealMaster.Selected.Rows(0).Selected = False
            End If
            grdHealMaster.ActiveRow = Nothing
        End If
    End Sub

    Private Sub grdEmp_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdEmp.AfterSelectChange
        Dim pos_id As Integer
        If grdOperatePosition.ActiveRow IsNot Nothing Then
            pos_id = grdOperatePosition.ActiveRow.Cells("position_id").Value
        End If
        Dim heal_no As String = ""
        If grdHealMaster.ActiveRow IsNot Nothing Then
            heal_no = grdHealMaster.ActiveRow.Cells("heal_no").Value
        End If

        If grdEmp.ActiveRow IsNot Nothing Then
            Dim strEmp_ID As String = ""
            strEmp_ID = grdEmp.ActiveRow.Cells("emp_id").Value
            Dim lstDr = operateConfigs.Where(Function(p) p.position_id = pos_id AndAlso p.emp_id = strEmp_ID AndAlso p.heal_no = heal_no).OrderBy(Function(p) p.heal_item_no).ToList()

            dsCommItems.Rows.Clear()
            dsCommItems.Rows.SetCount(lstDr.Count)
            For i As Integer = 0 To lstDr.Count - 1
                Dim gr = grdCommItems.Rows(i)
                Dim dr As UltraDataRow = gr.ListObject
                gr.Tag = lstDr(i)
                dr.Tag = lstDr(i)

                With gr
                    .Cells("pkey").Value = lstDr(i).pkey
                    .Cells("position_id").Value = lstDr(i).position_id
                    .Cells("heal_item_no").Value = lstDr(i).heal_item_no
                    .Cells("item_name").Value = lstDr(i).item_name
                    .Cells("emp_id").Value = lstDr(i).emp_id
                    .Cells("amount").Value = lstDr(i).amount
                    .Cells("perc").Value = lstDr(i).perc
                    .Cells("med_unit").Value = lstDr(i).med_unit
                    If lstDr(i).unit_bonus Is Nothing Then
                        lstDr(i).unit_bonus = 0
                    End If
                    .Cells("unit_bonus").Value = lstDr(i).unit_bonus

                    .Cells("parts_bonus").Value = lstDr(i).parts_bonus
                    .Cells("single_bonus").Value = lstDr(i).single_bonus
                    .Update()
                End With
            Next


            If Not String.IsNullOrEmpty(strEmp_ID) Then
                grdCommItems.Tag = strEmp_ID
            End If
            grdCommItems.BringToFront()
            grdCommItems.Visible = True

        End If
    End Sub

    Private Sub grdLog_AfterCellUpdate(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdCommItems.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "perc"
                If e.Cell.Value Is DBNull.Value Then
                    e.Cell.Value = 0
                End If
                CType(e.Cell.Row.Tag, comm_operate_config).perc = e.Cell.Value
            Case "amount"
                CType(e.Cell.Row.Tag, comm_operate_config).amount = e.Cell.Value
            Case "med_unit"
                CType(e.Cell.Row.Tag, comm_operate_config).med_unit = e.Cell.Value & ""
            Case "unit_bonus"
                CType(e.Cell.Row.Tag, comm_operate_config).unit_bonus = e.Cell.Value
            Case "parts_bonus"
                CType(e.Cell.Row.Tag, comm_operate_config).parts_bonus = e.Cell.Value
            Case "single_bonus"
                CType(e.Cell.Row.Tag, comm_operate_config).single_bonus = e.Cell.Value
        End Select
    End Sub

    Private Sub grdHealMaster_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdHealMaster.AfterSelectChange
        Dim pos_name As String = "", pos_id As Integer
        If grdOperatePosition.ActiveRow IsNot Nothing Then
            pos_name = grdOperatePosition.ActiveRow.Cells("position").Value
            pos_id = grdOperatePosition.ActiveRow.Cells("position_id").Value
        End If

        If grdHealMaster.Selected.Rows.Count = 0 Then
            If pos_name <> "護士" Then
                dsCommItems.Rows.Clear()
                dsHealItem.Rows.Clear()
                Exit Sub
            End If
        End If
        If grdHealMaster.ActiveRow IsNot Nothing Then
            If healItems Is Nothing Then
                Exit Sub
            End If

            Dim heal_no As String = grdHealMaster.ActiveRow.Cells("heal_no").Value

            If pos_name = "醫生" Then
                If grdEmp.Selected.Rows.Count > 0 Then
                    grdEmp.Selected.Rows(0).Selected = False
                End If
                grdEmp.BringToFront()
                grdEmp.Visible = True

                'If grdEmp.ActiveRow IsNot Nothing Then
                '    Dim strEmp_ID As String = ""
                '    strEmp_ID = grdEmp.ActiveRow.Cells("emp_id").Value
                '    Dim lstDr = operateConfigs.Where(Function(p) p.position_id = pos_id AndAlso p.emp_id = strEmp_ID AndAlso p.heal_no = heal_no).ToList()

                '    dsCommItems.Rows.Clear()
                '    dsCommItems.Rows.SetCount(lstDr.Count)
                '    For i As Integer = 0 To lstDr.Count - 1
                '        Dim dr = grdCommItems.Rows(i)
                '        dr.Tag = lstDr(i)
                '        With dr
                '            .Cells("pkey").Value = lstDr(i).pkey
                '            .Cells("position_id").Value = lstDr(i).position_id
                '            .Cells("heal_item_no").Value = lstDr(i).heal_item_no
                '            .Cells("item_name").Value = lstDr(i).item_name
                '            .Cells("emp_id").Value = lstDr(i).emp_id
                '            .Cells("amount").Value = lstDr(i).amount
                '            .Cells("perc").Value = lstDr(i).perc
                '            .Update()
                '        End With
                '    Next

                'End If

                Dim lst = healItems.Where(Function(p) p.heal_no = heal_no).ToList() ' Treatment.instance.GetHealItems(heal_no)
                dsHealItem.Rows.SetCount(lst.Count)
                If grdAnaesthCost.DataSource Is Nothing Then
                    Exit Sub
                End If

                'For i As Integer = 0 To lst.Count - 1
                '    With grdAnaesthCost.Rows(i)
                '        .Tag = lst(i)
                '        .Cells("heal_item_no").Value = lst(i).heal_item_no
                '        .Cells("item_name").Value = lst(i).full_name
                '        .Cells("comm_cost").Value = lst(i).comm_cost
                '        .Cells("anesthesia_cost").Value = lst(i).anesthesia_cost
                '        .Update()
                '    End With
                'Next
                'grdAnaesthCost.Visible = True
                grdCommItems.Visible = False
            ElseIf pos_name <> "護士" Then
                pnlAnaesthCost.Visible = False

                Dim lstDr = operateConfigs.Where(Function(p) p.position_id = pos_id AndAlso p.heal_no = heal_no).ToList()
                dsCommItems.Rows.Clear()
                dsCommItems.Rows.SetCount(lstDr.Count)

                For i As Integer = 0 To lstDr.Count - 1
                    Dim dr = grdCommItems.Rows(i)
                    dr.Tag = lstDr(i)
                    With dr
                        .Cells("pkey").Value = lstDr(i).pkey
                        .Cells("position_id").Value = lstDr(i).position_id
                        .Cells("heal_item_no").Value = lstDr(i).heal_item_no
                        .Cells("item_name").Value = lstDr(i).item_name
                        .Cells("emp_id").Value = lstDr(i).emp_id
                        .Cells("amount").Value = lstDr(i).amount
                        .Cells("perc").Value = lstDr(i).perc
                        .Update()
                    End With
                Next
                grdCommItems.Visible = True
            End If


        End If
    End Sub

    Private Sub grdTSF_HealMaster_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdTSF_HealMaster.AfterSelectChange
        If grdTSF_HealMaster.ActiveRow IsNot Nothing Then
            If healItems Is Nothing Then
                Exit Sub
            End If

            Dim heal_no As String = grdTSF_HealMaster.ActiveRow.Cells("heal_no").Value
            Dim lst = healItems.Where(Function(p) p.heal_no = heal_no).ToList() 'Treatment.instance.GetHealItems(heal_no)
            dsTsfHealItem.Rows.SetCount(lst.Count)
            If grdTSF_HealMaster.DataSource Is Nothing Then
                Exit Sub
            End If

            For i As Integer = 0 To lst.Count - 1
                With grdTSF_HealItem.Rows(i)
                    .Tag = lst(i)
                    .Cells("heal_item_no").Value = lst(i).heal_item_no
                    .Cells("item_name").Value = lst(i).full_name
                    .Cells("comm_tsf_first").Value = lst(i).comm_tsf_first
                    .Cells("comm_tsf_next").Value = lst(i).comm_tsf_next
                    .Update()
                End With
            Next
        End If
    End Sub

    Private Sub grdSaleMaster_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdSaleMaster.AfterSelectChange
        If grdSaleMaster.ActiveRow IsNot Nothing Then
            If healItems Is Nothing Then
                Exit Sub
            End If
            If grdSalePosition.ActiveRow Is Nothing Then
                Exit Sub
            End If
            Dim pos_id = grdSalePosition.ActiveRow.Cells("position_id").Value

            Dim heal_no As String = grdSaleMaster.ActiveRow.Cells("heal_no").Value
            Dim lst = healItems.Where(Function(p) p.heal_no = heal_no).ToList() ' Treatment.instance.GetHealItems(heal_no)

            dsSaleHealItem.Rows.Clear()
            dsSaleHealItem.Rows.SetCount(lst.Count)
            For i As Integer = 0 To lst.Count - 1
                Dim heal_item_no As String = lst(i).heal_item_no
                With grdSaleItems.Rows(i)
                    .Tag = lst(i)
                    .Cells("heal_item_no").Value = lst(i).heal_item_no
                    .Cells("item_name").Value = lst(i).full_name

                    Dim obj As comm_sale_config = saleConfigs.Where(Function(p) p.position_id = pos_id AndAlso p.heal_item_no = heal_item_no).FirstOrDefault
                    If obj Is Nothing Then
                        obj = New comm_sale_config
                        obj.pkey = Guid.NewGuid
                        obj.heal_item_no = heal_item_no
                        obj.position_id = pos_id
                        obj.perc = 0
                        saleConfigs.Add(obj)
                    End If
                    .Cells("perc").Tag = obj
                    .Cells("perc").Value = obj.perc
                    .Update()
                End With
            Next
            'btnAddSale.Enabled = False
            'btnRemoveSale.Enabled = False

            'dsSaleConfig.Rows.SetCount(0)

            grdSaleItems.Visible = True
            pnlItemConfigs.Visible = False
        End If
    End Sub

    Private Sub grdSaleItems_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdSaleItems.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "perc"
                If e.Cell.Tag IsNot Nothing Then
                    CType(e.Cell.Tag, comm_sale_config).perc = e.Cell.Value
                End If
        End Select
    End Sub

    Private Sub grdSaleItems_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdSaleItems.AfterSelectChange
        If grdSaleItems.ActiveRow IsNot Nothing Then
            If grdSaleItems.DataSource IsNot Nothing Then
                Dim strHealItemNo As String = grdSaleItems.ActiveRow.Cells("heal_item_no").Value
                Dim position_id As Integer = grdSalePosition.ActiveRow.Cells("position_id").Value
                btnAddSale.Enabled = True

                'Dim lst = saleConfigs.Where(Function(p) p.heal_item_no = strHealItemNo AndAlso p.position_id.HasValue AndAlso p.position_id = position_id).OrderBy(Function(p) p.floor_amount).ToList
                'If grdSaleConfig.DataSource Is Nothing Then
                '    Exit Sub
                'End If
                'dsSaleConfig.Rows.Clear()
                'dsSaleConfig.Rows.SetCount(lst.Count)
                'For i As Integer = 0 To lst.Count - 1
                '    With grdSaleConfig.Rows(i)
                '        .Tag = lst(i)
                '        .Cells("pkey").Value = lst(i).pkey
                '        .Cells("heal_item_no").Value = lst(i).heal_item_no
                '        .Cells("floor_amount").Value = lst(i).floor_amount
                '        .Cells("ceil_amount").Value = lst(i).ceil_amount
                '        .Cells("perc").Value = lst(i).perc
                '        .Cells("position_id").Value = lst(i).position_id
                '        .Update()
                '    End With
                'Next
                'btnRemoveSale.Enabled = False
                'pnlItemConfigs.Visible = True
                'pnlItemConfigs.BringToFront()
            End If
        Else
            btnAddSale.Enabled = False
        End If
    End Sub

    Private Sub UltraGrid1_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs)

    End Sub

    Private Sub grdSaleConfig_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdSaleConfig.AfterSelectChange
        If grdSaleConfig.ActiveRow IsNot Nothing Then
            btnRemoveSale.Enabled = True
        Else
            btnRemoveSale.Enabled = False
        End If
    End Sub

    Private Sub btnAddSale_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAddSale.Click
        Dim heal_item_no As String = ""
        Dim position_id As Integer

        If grdSalePosition.ActiveRow Is Nothing Then
            Factory.ShowBalloonTip("請先選取職稱")
            Exit Sub
        End If

        If grdSaleItems.ActiveRow Is Nothing Then
            Factory.ShowBalloonTip("請先選取療程細項代碼")
            Exit Sub
        End If
        position_id = grdSalePosition.ActiveRow.Cells("position_id").Value
        heal_item_no = grdSaleItems.ActiveRow.Cells("heal_item_no").Value

        Dim obj As New comm_sale_config
        obj.position_id = position_id
        obj.heal_item_no = heal_item_no
        obj.floor_amount = 0
        obj.ceil_amount = 0
        obj.perc = 0
        saleConfigs.Add(obj)
        Dim dr = grdSaleConfig.Rows.Band.AddNew
        dr.Tag = obj
        dr.Cells("pkey").Value = obj.pkey
        dr.Cells("position_id").Value = obj.position_id
        dr.Cells("heal_item_no").Value = obj.heal_item_no
        dr.Cells("floor_amount").Value = obj.floor_amount
        dr.Cells("ceil_amount").Value = obj.ceil_amount
        dr.Cells("perc").Value = obj.perc
        dr.Update()
    End Sub

    Private Sub grdSaleConfig_AfterCellUpdate(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdSaleConfig.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "floor_amount"
                CType(e.Cell.Row.Tag, comm_sale_config).floor_amount = e.Cell.Value
            Case "ceil_amount"
                CType(e.Cell.Row.Tag, comm_sale_config).ceil_amount = e.Cell.Value
            Case "perc"
                CType(e.Cell.Row.Tag, comm_sale_config).perc = e.Cell.Value
        End Select
    End Sub

    Private Sub grdTSF_HealItem_AfterCellUpdate(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdTSF_HealItem.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "comm_tsf_first"
                CType(e.Cell.Row.Tag, heal_item).comm_tsf_first = e.Cell.Value
            Case "comm_tsf_next"
                CType(e.Cell.Row.Tag, heal_item).comm_tsf_next = e.Cell.Value
        End Select
    End Sub

    Private Sub grdHealItem_AfterCellUpdate(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdAnaesthCost.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "hours"
                CType(e.Cell.Row.Tag, comm_anaesth_cost).hour = e.Cell.Value
            Case "AnaesthCost"
                CType(e.Cell.Row.Tag, comm_anaesth_cost).anaesth_cost = e.Cell.Value
        End Select
        If CType(e.Cell.Row.Tag, comm_anaesth_cost).RecordState <> BaseBeauty.enuRecordState.Inserted Then
            CType(e.Cell.Row.Tag, comm_anaesth_cost).RecordState = BaseBeauty.enuRecordState.Modified
        End If
    End Sub

    Private Sub btnRemoveSale_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRemoveSale.Click
        If grdSaleConfig.ActiveRow IsNot Nothing Then
            grdSaleConfig.ActiveRow.Delete(False)
        End If
    End Sub

    Private Sub grdSaleConfig_BeforeRowsDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs) Handles grdSaleConfig.BeforeRowsDeleted
        If MessageBox.Show("確定移除此筆資料?", "移除警告", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.No Then
            e.Cancel = True
        Else
            saleConfigs.Remove(grdSaleConfig.ActiveRow.Tag)
        End If
    End Sub

    Private Sub grdHealItem_BeforeRowsDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs) Handles grdAnaesthCost.BeforeRowsDeleted
        e.DisplayPromptMsg = False
        CType(e.Rows(0).Tag, comm_anaesth_cost).RecordState = BaseBeauty.enuRecordState.Deleted
    End Sub

    Private Sub grdCommItems_BeforeRowsDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs) Handles grdCommItems.BeforeRowsDeleted
        e.DisplayPromptMsg = False
        e.Cancel = True
    End Sub

    Private Sub grdCommItems_CellChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdCommItems.CellChange
        If CType(e.Cell.Row.Tag, comm_operate_config).record_state = enuRecordState.None Then
            CType(e.Cell.Row.Tag, comm_operate_config).record_state = enuRecordState.Modified
        End If
        Select Case e.Cell.Column.Key
            Case "amount"
                CType(e.Cell.Row.Tag, comm_operate_config).amount = e.Cell.Text
            Case "perc"
                CType(e.Cell.Row.Tag, comm_operate_config).perc = e.Cell.Text
            Case "med_unit"
                CType(e.Cell.Row.Tag, comm_operate_config).med_unit = e.Cell.Text
            Case "unit_bonus"
                CType(e.Cell.Row.Tag, comm_operate_config).unit_bonus = e.Cell.Text
        End Select
    End Sub

    Private Sub bwLoadData_DoWork(ByVal sender As System.Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadData.DoWork
        LoadData()
    End Sub

    Private Sub bwLoadData_RunWorkerCompleted(ByVal sender As Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadData.RunWorkerCompleted
        If InvokeRequired Then
            BeginInvoke(Sub()
                            BackToMain()
                        End Sub)
        Else
            BackToMain()
        End If
    End Sub

    Sub BackToMain()
        HidePB()
        grdSalePosition.Enabled = True

        dsSummTransferMonth.Rows.Clear()
        dsSummTransferMonth.Rows.SetCount(TransferMonthList.Count)
        For Each gr In grdSummTransferMonth.Rows
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = TransferMonthList(gr.Index)
            dr.Tag = gr.Tag
            Dim strYrMon As String = String.Format("{0} 年 {1} 月", TransferMonthList(gr.Index).yr, TransferMonthList(gr.Index).mon)
            dr.SetCellValue("yrmon", strYrMon)
            dr.SetCellValue("enabled", TransferMonthList(gr.Index).enabled)

            gr.Update()
        Next
        If TransferAmountList.Count > 0 Then
            If grdSummTransferMonth.Rows.Count > 0 Then
                grdSummTransferMonth.Rows(0).Activated = True
                grdSummTransferMonth.Rows(0).Selected = True
            End If
        End If
        dsManagers.Rows.Clear()
        dsManagers.Rows.SetCount(ManagerList.Count)
        For Each gr In grdManagers.Rows
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = ManagerList(gr.Index)
            dr.Tag = gr.Tag
            dr.SetCellValue("emp_name", ManagerList(gr.Index).emp_name)

            gr.Update()
        Next

        dsSummConsultants.Rows.Clear()
        dsSummConsultants.Rows.SetCount(SummConsultantList.Count)
        For Each gr In grdSummConsultants.Rows
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = SummConsultantList(gr.Index)
            dr.Tag = gr.Tag
            dr.SetCellValue("emp_name", SummConsultantList(gr.Index).emp_name)
            dr.SetCellValue("perc", SummConsultantList(gr.Index).perc)

            gr.Update()
        Next

    End Sub

    Sub SetSaleBonusConfigs(ByVal position_id As Integer)
        Dim lst = saleBonusConfigs.Where(Function(p) p.position_id.HasValue AndAlso p.position_id = position_id AndAlso p.btype = "H").ToList
        dsSaleBonusConfig.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim dr = grdSaleBonusConfig.Rows(i)
            dr.Tag = lst(i)
            dr.Cells("pkey").Value = lst(i).pkey
            dr.Cells("position_id").Value = lst(i).position_id
            dr.Cells("floor_amount").Value = lst(i).floor_amount
            dr.Cells("ceil_amount").Value = lst(i).ceil_amount
            dr.Cells("perc").Value = lst(i).perc
            dr.Update()
        Next
    End Sub

    Sub SetSaleManagerPercConfigs(ByVal position_id As Integer)
        'Dim obj = saleBonusConfigs.Where(Function(p) p.position_id.HasValue AndAlso p.position_id = position_id).FirstOrDefault
        'If obj Is Nothing Then
        '    obj = New comm_sale_bonus_config
        '    saleBonusConfigs.Add(obj)
        '    obj.position_id = position_id
        '    obj.pkey = Guid.NewGuid
        '    obj.perc = 0
        'End If
        'txtSaleManagerFromConsultantPerc.DataBindings.Clear()
        'txtSaleManagerFromConsultantPerc.DataBindings.Add("text", obj, "perc", True, DataSourceUpdateMode.OnPropertyChanged)
    End Sub

    Private Sub grdSalePosition_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdSalePosition.AfterSelectChange
        If grdSalePosition.ActiveRow IsNot Nothing Then
            Dim pos_id As Integer = grdSalePosition.ActiveRow.Cells("position_id").Value
            Dim pos_name As String = grdSalePosition.ActiveRow.Cells("position").Value
            lblSalePosition.Text = pos_name

            Select Case pos_name
                Case "經理"
                    'SetSaleManagerPercConfigs(pos_id)
                    pnlSaleHealList.Visible = False
                    grdSaleMaster.Visible = False
                    grdSaleMaster.Visible = False
                    grdSaleItems.Visible = False
                    pnlItemConfigs.Visible = False
                    pnlItemBonusConfigs.Visible = False
                    'pnlSaleManagerPerc.Visible = True

                    pnlManager獎金百分比.Visible = True
                    pnlConsultant獎金百分比.Visible = False
                Case Else
                    Select Case pos_name
                        Case "諮詢師"
                            'pnlSaleManagerPerc.Visible = True
                            pnlItemBonusConfigs.Visible = False
                            pnlSaleHealList.Visible = True
                            pnlSaleHealList.BringToFront()

                            pnlManager獎金百分比.Visible = False
                            pnlConsultant獎金百分比.Visible = True
                        Case "醫美師"
                            pnlSaleHealList.Visible = True

                            'pnlItemBonusConfigs.Visible = True
                            'pnlSaleManagerPerc.Visible = False
                    End Select


                    SetSaleBonusConfigs(pos_id)

                    grdSaleMaster.ActiveRow = Nothing
                    If grdSaleMaster.Selected.Rows.Count > 0 Then
                        grdSaleMaster.Selected.Rows(0).Selected = False
                    End If
                    grdSaleMaster.Visible = True
                    'dsCommItems.Rows.Clear()
                    grdSaleItems.Visible = False
                    pnlItemConfigs.Visible = False

                    If grdSaleMaster.Selected.Rows.Count > 0 Then
                        grdSaleMaster.Selected.Rows(0).Selected = False
                    End If


            End Select
            btnSaleBonusAdd.Enabled = True
            btnSaleBonusRemove.Enabled = False
        Else
            btnSaleBonusAdd.Enabled = False
            btnSaleBonusRemove.Enabled = False
        End If
    End Sub

    Private Sub UltraButton4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSaleBonusAdd.Click
        Dim obj As New comm_sale_bonus_config
        Dim position_id As Integer
        position_id = grdSalePosition.ActiveRow.Cells("position_id").Value
        obj.pkey = Guid.NewGuid
        obj.position_id = position_id
        obj.floor_amount = 0
        obj.ceil_amount = 0
        obj.perc = 0
        obj.btype = "H"
        saleBonusConfigs.Add(obj)
        Dim dr = grdSaleBonusConfig.Rows.Band.AddNew
        dr.Tag = obj
        dr.Cells("pkey").Value = obj.pkey
        dr.Cells("position_id").Value = obj.position_id
        dr.Cells("floor_amount").Value = obj.floor_amount
        dr.Cells("ceil_amount").Value = obj.ceil_amount
        dr.Cells("perc").Value = obj.perc
        dr.Update()
    End Sub

    Private Sub UltraButton3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSaleBonusRemove.Click
        If grdSaleBonusConfig.ActiveRow IsNot Nothing Then
            grdSaleBonusConfig.ActiveRow.Delete(False)
        End If
    End Sub

    Private Sub grdSaleBonusConfig_AfterCellUpdate(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdSaleBonusConfig.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "floor_amount"
                CType(e.Cell.Row.Tag, comm_sale_bonus_config).floor_amount = e.Cell.Value
            Case "ceil_amount"
                CType(e.Cell.Row.Tag, comm_sale_bonus_config).ceil_amount = e.Cell.Value
            Case "perc"
                CType(e.Cell.Row.Tag, comm_sale_bonus_config).perc = e.Cell.Value
        End Select
    End Sub

    Private Sub grdSaleBonusConfig_BeforeRowsDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs) Handles grdSaleBonusConfig.BeforeRowsDeleted
        If MessageBox.Show("確定移除此筆資料?", "移除警告", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.No Then
            e.Cancel = True
        Else
            saleBonusConfigs.Remove(e.Rows(0).Tag)
        End If
    End Sub

    Private Sub grdSaleBonusConfig_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdSaleBonusConfig.AfterSelectChange
        If grdSaleBonusConfig.ActiveRow IsNot Nothing Then
            btnSaleBonusRemove.Enabled = True
        Else
            btnSaleBonusRemove.Enabled = False
        End If
    End Sub

    Private Sub btnSaleBonusPercAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSaleBonusAdd_P.Click
        Dim obj As New comm_sale_bonus_config
        Dim position_id As Integer
        position_id = grdSalePosition_P.ActiveRow.Cells("position_id").Value
        obj.pkey = Guid.NewGuid
        obj.position_id = position_id
        obj.floor_amount = 0
        obj.ceil_amount = 0
        obj.perc = 0
        obj.btype = "P"
        saleBonusConfigs.Add(obj)
        Dim dr = grdSaleBonusConfig_P.Rows.Band.AddNew
        dr.Tag = obj
        dr.Cells("pkey").Value = obj.pkey
        dr.Cells("position_id").Value = obj.position_id
        dr.Cells("floor_amount").Value = obj.floor_amount
        dr.Cells("ceil_amount").Value = obj.ceil_amount
        dr.Cells("perc").Value = obj.perc
        dr.Update()
    End Sub


    Private Sub btnSaleBonusRemove_P_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSaleBonusRemove_P.Click
        If grdSaleBonusConfig_P.ActiveRow IsNot Nothing Then
            grdSaleBonusConfig_P.ActiveRow.Delete(False)
        End If
    End Sub

    Private Sub grdSaleBonusConfig_P_AfterSelectChange(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdSaleBonusConfig_P.AfterSelectChange
        If grdSaleBonusConfig.ActiveRow IsNot Nothing Then
            btnSaleBonusRemove_P.Enabled = True
        Else
            btnSaleBonusRemove_P.Enabled = False
        End If
    End Sub

    Private Sub grdSaleBonusConfig_P_BeforeRowsDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs) Handles grdSaleBonusConfig_P.BeforeRowsDeleted
        If MessageBox.Show("確定移除此筆資料?", "移除警告", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.No Then
            e.Cancel = True
        Else
            saleBonusConfigs.Remove(e.Rows(0).Tag)
        End If
    End Sub

    Private Sub grdItemRoot_S_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdItemRoot_S.AfterSelectChange
        If grdItemRoot_S.ActiveRow IsNot Nothing Then
            If ProdSubCat Is Nothing Then
                Exit Sub
            End If
            Dim pos_id = grdSalePosition_P.ActiveRow.Cells("position_id").Value
            Dim pkey As Guid = grdItemRoot_S.ActiveRow.Cells("pkey_root").Value
            Dim lst = ProdSubCat.Where(Function(p) p.pkey_root.HasValue AndAlso p.pkey_root = pkey).ToList()
            dsProdSubCat_P.Rows.SetCount(lst.Count)
            If grdSubCat_S.DataSource Is Nothing Then
                Exit Sub
            End If

            For i As Integer = 0 To lst.Count - 1
                With grdSubCat_S.Rows(i)
                    .Tag = lst(i)
                    .Cells("pkey_sub_cat").Value = lst(i).pkey_sub_cat
                    .Cells("prod_sub_cat").Value = lst(i).prod_sub_cat
                    If Not lst(i).comm_tsf_first.HasValue Then
                        lst(i).comm_tsf_first = 0
                    End If
                    If Not lst(i).comm_tsf_next.HasValue Then
                        lst(i).comm_tsf_next = 0
                    End If
                    Dim pkey_sub_cat As Guid = lst(i).pkey_sub_cat
                    Dim obj As comm_sale_config = saleConfigs.Where(Function(p) p.position_id = pos_id AndAlso p.pkey_sub_cat = pkey_sub_cat).FirstOrDefault
                    If obj Is Nothing Then
                        obj = New comm_sale_config
                        obj.pkey = Guid.NewGuid
                        obj.pkey_sub_cat = pkey_sub_cat
                        obj.position_id = pos_id
                        obj.perc = 0
                        saleConfigs.Add(obj)
                    End If
                    .Cells("perc").Tag = obj
                    .Cells("perc").Value = obj.perc

                    .Update()
                End With
            Next
            grdSubCat_S.Visible = True

            pnlItemConfigs_P.Visible = False
        End If
    End Sub

    Private Sub grdSubCat_S_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdSubCat_S.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "perc"
                If e.Cell.Tag IsNot Nothing Then
                    CType(e.Cell.Tag, comm_sale_config).perc = e.Cell.Value
                End If
        End Select
    End Sub

    Private Sub grdSubCat_S_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdSubCat_S.AfterSelectChange
        If grdSubCat_S.ActiveRow IsNot Nothing Then
            If grdSubCat_S.DataSource IsNot Nothing Then
                Dim pkey_sub_cat As Guid = grdSubCat_S.ActiveRow.Cells("pkey_sub_cat").Value
                Dim position_id As Integer = grdSalePosition_P.ActiveRow.Cells("position_id").Value
                btnAddSale_P.Enabled = True

                Dim lst = saleConfigs.Where(Function(p) p.pkey_sub_cat.HasValue AndAlso p.pkey_sub_cat = pkey_sub_cat AndAlso p.position_id.HasValue AndAlso p.position_id = position_id).OrderBy(Function(p) p.floor_amount).ToList
                If grdItemConfigs_S.DataSource Is Nothing Then
                    Exit Sub
                End If
                'dsSaleConfig_P.Rows.Clear()
                'dsSaleConfig_P.Rows.SetCount(lst.Count)
                'For i As Integer = 0 To lst.Count - 1
                '    With grdItemConfigs_S.Rows(i)
                '        .Tag = lst(i)
                '        .Cells("pkey").Value = lst(i).pkey
                '        .Cells("pkey_sub_cat").Value = lst(i).pkey_sub_cat
                '        .Cells("floor_amount").Value = lst(i).floor_amount
                '        .Cells("ceil_amount").Value = lst(i).ceil_amount
                '        .Cells("perc").Value = lst(i).perc
                '        .Cells("position_id").Value = lst(i).position_id
                '        .Update()
                '    End With
                'Next
                'btnRemoveSale_P.Enabled = False
                'pnlItemConfigs_P.Visible = True
                'pnlItemConfigs_P.BringToFront()
                'grdItemConfigs_S.Visible = True
            End If
        Else
            btnAddSale_P.Enabled = False
        End If
    End Sub

    Private Sub btnAddSale_P_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAddSale_P.Click
        Dim pkey_sub_cat As Guid = Guid.Empty
        Dim position_id As Integer

        If grdSalePosition_P.ActiveRow Is Nothing Then
            Factory.ShowBalloonTip("請先選取職稱")
            Exit Sub
        End If

        If grdSubCat_S.ActiveRow Is Nothing Then
            Factory.ShowBalloonTip("請先選取產品子分類")
            Exit Sub
        End If
        position_id = grdSalePosition_P.ActiveRow.Cells("position_id").Value
        pkey_sub_cat = grdSubCat_S.ActiveRow.Cells("pkey_sub_cat").Value

        Dim obj As New comm_sale_config
        obj.pkey = Guid.NewGuid
        obj.position_id = position_id
        obj.pkey_sub_cat = pkey_sub_cat
        obj.floor_amount = 0
        obj.ceil_amount = 0
        obj.perc = 0
        saleConfigs.Add(obj)
        Dim dr = grdItemConfigs_S.Rows.Band.AddNew
        dr.Tag = obj
        dr.Cells("pkey").Value = obj.pkey
        dr.Cells("position_id").Value = obj.position_id
        dr.Cells("pkey_sub_cat").Value = obj.pkey_sub_cat
        dr.Cells("floor_amount").Value = obj.floor_amount
        dr.Cells("ceil_amount").Value = obj.ceil_amount
        dr.Cells("perc").Value = obj.perc
        dr.Update()
    End Sub

    Private Sub btnRemoveSale_P_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRemoveSale_P.Click
        If grdItemConfigs_S.ActiveRow IsNot Nothing Then
            grdItemConfigs_S.ActiveRow.Delete(False)
        End If
    End Sub

    Private Sub grdItemConfigs_S_BeforeRowsDeleted(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs) Handles grdItemConfigs_S.BeforeRowsDeleted
        If MessageBox.Show("確定移除此筆資料?", "移除警告", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.No Then
            e.Cancel = True
        Else
            saleConfigs.Remove(grdItemConfigs_S.ActiveRow.Tag)
        End If
    End Sub

    Private Sub grdItemConfigs_S_AfterCellUpdate(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdItemConfigs_S.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "floor_amount"
                CType(e.Cell.Row.Tag, comm_sale_config).floor_amount = e.Cell.Value
            Case "ceil_amount"
                CType(e.Cell.Row.Tag, comm_sale_config).ceil_amount = e.Cell.Value
            Case "perc"
                CType(e.Cell.Row.Tag, comm_sale_config).perc = e.Cell.Value
        End Select
    End Sub

    Private Sub grdItemConfigs_S_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdItemConfigs_S.AfterSelectChange
        If grdItemConfigs_S.ActiveRow IsNot Nothing Then
            btnRemoveSale_P.Enabled = True
        Else
            btnRemoveSale_P.Enabled = False
        End If
    End Sub

    Private Sub tabCtrl_SelectedTabChanged(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinTabControl.SelectedTabChangedEventArgs) Handles tabCtrl.SelectedTabChanged

    End Sub

    Private Sub grdCommItems_InitializeLayout(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.InitializeLayoutEventArgs) Handles grdCommItems.InitializeLayout
        Dim vl As ValueList
        If Not e.Layout.ValueLists.Contains("med_unit") Then
            vl = e.Layout.ValueLists.Add("med_unit")
            For Each item In LookupFactory.GetVolumeUnits
                vl.ValueListItems.Add(item.code, item.descr)
            Next
        Else
            vl = e.Layout.ValueLists("med_unit")
        End If

        grdCommItems.Rows.Band.Columns("med_unit").ValueList = vl
    End Sub

    Public Property DoctorBaseCostList As New List(Of comm_DoctorBaseCost)
    Private Sub bwInitLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwInitLoad.DoWork
        calcLst = BeautyBase.CommFactory.GetComm_Calcs()
        ProdRootList = Treatment.instance.GetItemRootByType("P")
        ProdSubCat = SupFactory.GetProdSubCategories
        Dim plst() As String = {"護士", "醫生", "醫美師", "經理", "醫美師", "諮詢師"}
        posLst = BeautyBase.Emp.GetAllPositions(plst.ToList())
        vol_units = OrderFactory.GetVolumeUnit
        group_numbers = CommFactory.GetCommGroupNumbers()
        group_number_ratios = CommFactory.GetCommGroupNumberRatios()

        groups = CommFactory.GetCommGroups()
        group_members = CommFactory.GetCommGroupMembers()
        group_managers = CommFactory.GetCommGroupManagers()
        group_special_members = CommFactory.GetCommGroupSpecialMembers()
        group_practitioners = CommFactory.GetCommGroupPractitioners()

        DoctorBaseCostList = CommFactory.GetDoctorBaseCost()
    End Sub

    Dim group_numbers As List(Of comm_group_number)
    Dim group_number_ratios As List(Of comm_group_number_ratio)
    Dim groups As List(Of comm_group)
    Dim group_members As List(Of comm_group_member)
    Dim group_managers As List(Of comm_group_manager)
    Dim group_special_members As List(Of comm_group_special_member)
    Dim group_practitioners As List(Of comm_group_practitioner)

    Private Sub bwInitLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwInitLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        InitLoad()
                        LoadHealInfo()
                        LoadDoctorBaseCostGrid()
                        HidePB()
                    End Sub)
    End Sub

    Sub LoadDoctorBaseCostGrid()
        dsDoctorBaseCost.Rows.Clear()
        dsDoctorBaseCost.Rows.SetCount(DoctorBaseCostList.Count)

        For i As Integer = 0 To DoctorBaseCostList.Count - 1
            Dim dc As comm_DoctorBaseCost = DoctorBaseCostList(i)
            Dim gr = grdDoctorBaseCost.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject

            gr.Tag = dc
            dr.Tag = dc
            With dr
                .SetCellValue("EmpName", dc.emp_name)
                .SetCellValue("ClinicCost", dc.ClinicCost)
                .SetCellValue("TravelExpense", dc.TravelExpense)
                .SetCellValue("ExpenseShare", dc.ExpenseShare)
                .SetCellValue("OtherExpense", dc.OtherExpense)
                If Not dc.IsSurgeryDoctor.HasValue Then
                    dc.IsSurgeryDoctor = False
                End If
                .SetCellValue("IsSurgeryDoctor", dc.IsSurgeryDoctor)
            End With
            gr.Update()
        Next
    End Sub

    Sub HidePB()
        If bwInitLoad.IsBusy OrElse bwLoadCommConfig.IsBusy OrElse bwLoadData.IsBusy OrElse bwLoadMaster.IsBusy OrElse bwLoadOperateConfigs.IsBusy Then
            Exit Sub
        End If
        pb.Hide()
    End Sub

    Private Sub bwLoadMaster_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadMaster.DoWork
        MasterList = Treatment.instance.GetHealMasters()
        healItems = Treatment.instance.GetHealItems()
    End Sub

    Private Sub bwLoadMaster_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadMaster.RunWorkerCompleted
        BeginInvoke(Sub()

                        dsHealMaster.Rows.SetCount(MasterList.Count)
                        For i As Integer = 0 To MasterList.Count - 1
                            With grdHealMaster.Rows(i)
                                .Tag = MasterList(i)
                                .Cells("heal_no").Value = MasterList(i).heal_no
                                .Cells("item_name").Value = MasterList(i).full_name
                                .Update()
                            End With
                        Next
                        grdHealMaster.Enabled = True


                        'grdSalePosition.Rows(0).Selected = True
                        HidePB()
                    End Sub)
    End Sub

    Private Sub bwLoadCommConfig_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadCommConfig.DoWork
        LoadCommConfig()
    End Sub

    Private Sub bwLoadCommConfig_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadCommConfig.RunWorkerCompleted
        BeginInvoke(Sub()

                        '療程
                        txtCashPerc.DataBindings.Add("text", cashConfig, "perc1", True, DataSourceUpdateMode.OnPropertyChanged, 0.3)
                        txtCreditCostPerc.DataBindings.Add("text", creditCostConfig, "perc1", True, DataSourceUpdateMode.OnPropertyChanged, 3)

                        'txtSaleManagerFromConsultantPerc.DataBindings.Add("text", salePercFromConsultant, "perc1", True, DataSourceUpdateMode.OnPropertyChanged, 3)
                        txtSaleManagerFromConsultantPerc_P.DataBindings.Add("text", salePercFromConsultant_P, "perc1", True, DataSourceUpdateMode.OnPropertyChanged, 3)

                        txtSaleManagerPerc.DataBindings.Add("text", salePercFromManager, "perc1", True, DataSourceUpdateMode.OnPropertyChanged, 3)
                        txtSaleManagerFromBeautyPerc_P.DataBindings.Add("text", salePercFromBeauty_P, "perc1", True, DataSourceUpdateMode.OnPropertyChanged, 3)

                        Dim cmp As New LookupStringComparer()
                        Dim ReferralList = ReferralExceptions.Select(Function(p) New LookupString With {.code = p.emp_id, .descr = p.emp_name}).ToList.Distinct(cmp)

                        dsReferral.Rows.Clear()
                        dsReferral.Rows.SetCount(ReferralList.Count)
                        For i As Integer = 0 To ReferralList.Count - 1
                            Dim gr = grdReferral.Rows(i)
                            Dim dr As UltraDataRow = gr.ListObject
                            gr.Tag = ReferralList(i)
                            dr.Tag = ReferralList(i)
                            gr.Cells("emp_name").Value = ReferralList(i).descr
                            gr.Update()
                        Next
                        If grdReferral.Rows.Count > 0 Then
                            grdReferral.Rows(0).Selected = True
                        End If

                        '經理獎金參數設定
                        txtManagerFrequenterWeighRate.Text = managerBonusRate.perc1
                        txtManagerReferralRate.Text = managerBonusRate.perc2
                        txtNewCustomerDays.Text = managerBonusRate.amount

                        '載入外部人員轉介清單
                        LoadNonemployeeReferral()

                        HidePB()
                    End Sub)
    End Sub


    Sub ButtonUpdate_AnesthCalStatus()
        If AnesthCalStatus IsNot Nothing Then
            Dim bolAnesthCal As Boolean = Convert.ToBoolean(AnesthCalStatus.intVal)
            If bolAnesthCal Then
                btnAnesthCalStatus.Text = "已開啟"
                btnAnesthCalStatus.Appearance.BackColor = Drawing.Color.FromArgb(255, 133, 255, 133)
            Else
                btnAnesthCalStatus.Text = "關閉"
                btnAnesthCalStatus.Appearance.BackColor = Drawing.Color.FromArgb(255, 255, 133, 133)
            End If

        End If
    End Sub
    Sub LoadNonemployeeReferral()
        Dim lst = NonemployeeReferrals.Where(Function(p) p.RecordState <> BaseBeauty.enuRecordState.Deleted).ToList()
        dsNonemployeeReferral.Rows.Clear()
        dsNonemployeeReferral.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim dc As ord010_ReferralRate = lst(i)
            Dim gr = grdNonemployeeReferral.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = dc
            dr.Tag = dc
            gr.Cells("ReferralUserName").Value = dc.ReferralUserName
            gr.Cells("ReferralRate").Value = dc.ReferralRate
            gr.Cells("CreateUser").Value = dc.CreateUser
            gr.Cells("CreateDate").Value = dc.CreateDate.Value.ToString("yyyy年MM月dd日")
            gr.Update()
        Next
        grdNonemployeeReferral.DisplayLayout.Bands(0).Columns("ReferralUserName").SortIndicator = SortIndicator.Ascending
        grdNonemployeeReferral.Update()
    End Sub

    Public Class LookupStringComparer
        Implements IEqualityComparer(Of LookupString)


        Public Function Equals1(x As LookupString, y As LookupString) As Boolean Implements IEqualityComparer(Of LookupString).Equals
            Return (x.code = y.code) AndAlso (x.descr = y.descr)
        End Function

        Public Function GetHashCode1(obj As LookupString) As Integer Implements IEqualityComparer(Of LookupString).GetHashCode

        End Function
    End Class


    Private Sub bwLoadSaleBonusConfigs_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadSaleBonusConfigs.DoWork
        LoadSaleBonusConfigs()
    End Sub

    Private Sub bwLoadSaleBonusConfigs_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadSaleBonusConfigs.RunWorkerCompleted
        BeginInvoke(Sub()

                        grdSaleBonusConfig.Enabled = True
                        Load保養品百分比()
                        HidePB()
                    End Sub)
    End Sub

    Sub Load保養品百分比()
        ds保養品.Rows.Clear()
        ds保養品.Rows.SetCount(ProdPercList.Count)
        For Each gr In grd保養品.Rows
            Dim dr As UltraDataRow = gr.ListObject
            Dim dc = ProdPercList(gr.Index)
            gr.Tag = dc
            dr.Tag = dc

            dr.SetCellValue("root_name", dc.root_name)
            dr.SetCellValue("prod_sub_cat", dc.prod_sub_cat)
            dr.SetCellValue("prod_no", dc.prod_no)
            dr.SetCellValue("prod_name", dc.prod_name)
            dr.SetCellValue("prod_spec", dc.prod_spec)
            dr.SetCellValue("prod_unit", dc.prod_unit)

            dr.SetCellValue("perc_tsf_init", dc.perc_tsf_init)
            dr.SetCellValue("perc_tsf_next", dc.perc_tsf_next)
            dr.SetCellValue("perc_consult", dc.perc_consult)
            dr.SetCellValue("perc_medicare", dc.perc_medicare)
            gr.Update()
        Next
        'ProdPercList
    End Sub
    Private Sub bwLoadOperateConfigs_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadOperateConfigs.DoWork
        LoadOperateConfigs()
    End Sub

    Private Sub bwLoadOperateConfigs_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadOperateConfigs.RunWorkerCompleted
        If InvokeRequired Then
            BeginInvoke(Sub()
                            LoadOperateConfigsBackToMain()
                        End Sub)
        Else
            LoadOperateConfigsBackToMain()
        End If



    End Sub

    Sub LoadOperateConfigsBackToMain()

        ButtonUpdate_AnesthCalStatus()

        dsAnaesthCost.Rows.Clear()
        dsAnaesthCost.Rows.SetCount(AnaesthCostList.Count)
        For i As Integer = 0 To AnaesthCostList.Count - 1
            Dim gr = grdAnaesthCost.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = AnaesthCostList(i)
            dr.Tag = AnaesthCostList(i)

            gr.Cells("hours").Value = AnaesthCostList(i).hour
            gr.Cells("AnaesthCost").Value = AnaesthCostList(i).anaesth_cost
            gr.Update()
        Next
        grdOperatePosition.Enabled = True
        LoadAnesthCostGrid()
        HidePB()
    End Sub

    Sub LoadAnesthCostGrid()
        dsAnesthCost.Rows.Clear()
        dsAnesthCost.Rows.SetCount(AnesthCostList.Count)
        For i As Integer = 0 To AnesthCostList.Count - 1
            Dim gr = grdAnesthCost.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            Dim dc As comm_AnesthCost = AnesthCostList(i)
            gr.Tag = dc
            dr.Tag = dc

            dr.SetCellValue("Hour", dc.Hour)
            dr.SetCellValue("DoctorCost", dc.DoctorCost)
            dr.SetCellValue("NurseCost", dc.NurseCost)

            gr.Update()
        Next
        grdAnesthCost.Enabled = True
    End Sub

    Private Sub btnAddAnaesthCost_Click(sender As Object, e As EventArgs) Handles btnAddAnaesthCost.Click
        Dim cur_hour As Integer = AnaesthCostList.Select(Function(p) p.hour).ToList().Max()
        Dim next_hour As Integer = cur_hour + 1
        Dim newObj As New comm_anaesth_cost
        newObj.pkey = Guid.NewGuid
        newObj.anaesth_cost = 0
        newObj.create_id = CurrentUser.instance.LoginInfo.emp_id
        newObj.create_date = DateTime.Now
        newObj.hour = next_hour
        newObj.RecordState = BaseBeauty.enuRecordState.Inserted

        AnaesthCostList.Add(newObj)
        Dim gr = grdAnaesthCost.Rows.Band.AddNew
        Dim dr As UltraDataRow = gr.ListObject
        gr.Tag = newObj
        dr.Tag = newObj
        gr.Cells("hours").Value = newObj.hour
        gr.Cells("AnaesthCost").Value = newObj.anaesth_cost
        gr.Update()
        gr.Cells("AnaesthCost").Activated = True
        grdAnaesthCost.PerformAction(UltraGridAction.EnterEditMode)
        gr.Cells("AnaesthCost").SelectAll()
    End Sub

    Private Sub grdAnaesthCost_Paint(sender As Object, e As PaintEventArgs) Handles grdAnaesthCost.Paint
        If grdAnaesthCost.ActiveRow IsNot Nothing Then
            btnRemoveAnaesthCost.Enabled = True
        Else
            btnRemoveAnaesthCost.Enabled = False
        End If
    End Sub

    Private Sub btnRemoveAnaesthCost_Click(sender As Object, e As EventArgs) Handles btnRemoveAnaesthCost.Click
        If grdAnaesthCost.ActiveRow IsNot Nothing Then
            grdAnaesthCost.ActiveRow.Delete(False)
        End If
    End Sub

    Public Event OnSendMessage(msg As String)

    Sub SendMessage(msg As String) Handles Me.OnSendMessage
        If InvokeRequired Then
            BeginInvoke(Sub()
                            'pb.Hide()
                            pb.ShowLoadingBar(msg)
                        End Sub)
        Else
            pb.ShowLoadingBar(msg)
        End If
    End Sub

    Sub ShowMessage(msg As String)
        RaiseEvent OnSendMessage(msg)
    End Sub
    Private Sub bwUpdate_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwUpdate.DoWork
        Dim rs As New ReturnStatus
        Try
            ShowMessage("更新收現獎金設定")
            rs = CommFactory.UpdateCommConfig(cashConfig)
            'rs = CommFactory.UpdateCommConfig(cashProdConfig)
            If rs.IsSuccess Then
                ShowMessage("更新信用卡成本設定")
                rs = CommFactory.UpdateCommConfig(creditCostConfig)
                ShowMessage("更新績效獎金設定[療程]-諮詢師")
                rs = CommFactory.UpdateCommConfig(salePercFromConsultant)
                ShowMessage("更新績效獎金設定[療程]-醫美師")
                rs = CommFactory.UpdateCommConfig(salePercFromManager)
                ShowMessage("更新績效獎金設定[保養品]-諮詢師")
                rs = CommFactory.UpdateCommConfig(salePercFromConsultant_P)
                ShowMessage("更新績效獎金設定[保養品]-醫美師")
                rs = CommFactory.UpdateCommConfig(salePercFromBeauty_P)

                ShowMessage("更新轉介獎金例外設定")
                '移除, 不再更新 11/24/2019
                'rs = CommFactory.Update轉介獎金例外設定(ReferralExceptions)

                '加入, 外部人員轉介 11/24/2019
                rs = CommFactory.Update外部人員轉介清單(NonemployeeReferrals)

                If rs.IsSuccess Then
                    ShowMessage("更新轉介獎金-總表設定")
                    rs = CommFactory.Update總表轉介轉金設定(TransferMonthList, TransferAmountList)
                End If
                If Not rs.IsSuccess Then
                    e.Result = rs
                    Exit Sub
                End If

                ShowMessage("更新經理人員")
                rs = CommFactory.Update經理人員(ManagerList)
                If Not rs.IsSuccess Then
                    e.Result = rs
                    Exit Sub
                End If

                ShowMessage("更新保養品百分比")
                rs = CommFactory.Update保養品百分比(ProdPercList)
                If Not rs.IsSuccess Then
                    e.Result = rs
                    Exit Sub
                End If
                ShowMessage("更新諮詢師")
                rs = CommFactory.Update諮詢師(SummConsultantList)
                If Not rs.IsSuccess Then
                    e.Result = rs
                    Exit Sub
                End If

                ShowMessage("更新醫生基本費用設定")
                rs = CommFactory.UpdateDoctorBaseCost(DoctorBaseCostList)

                ShowMessage("更新操作獎金設定")
                rs = CommFactory.UpdateOperateConfigs(operateConfigs)
                If rs.IsSuccess Then
                    ShowMessage("更新麻醉成本設定")
                    rs = CommFactory.Update麻醉成本(AnaesthCostList)
                    For Each item In operateConfigs
                        item.record_state = enuRecordState.None
                    Next
                    ShowMessage("更新療程項目")
                    rs = CommFactory.UpdateHealItems(healItems)
                    ShowMessage("更新保養品分類")
                    rs = CommFactory.UpdateProdSubCat(ProdSubCat)
                    If rs.IsSuccess Then
                        ShowMessage("更新績效設定")
                        rs = CommFactory.UpdateSaleConfigs(saleConfigs)
                        If rs.IsSuccess Then
                            ShowMessage("更新績效獎金設定")
                            rs = CommFactory.UpdateSaleBonusConfigs(saleBonusConfigs)
                        End If
                    End If
                End If
            End If
        Catch ex As Exception

        End Try
        e.Result = rs
    End Sub

    Private Sub bwUpdate_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwUpdate.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()

                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            BeautyBase.Factory.ShowBalloonTip("儲存成功")
                            Me.Close() 'Me.DialogResult = Windows.Forms.DialogResult.OK
                        Else
                            Factory.ShowBalloonTip(rs.message, "更新失敗")
                        End If

                    End Sub)
    End Sub

    Sub LoadReferralExceptionGrid(emp_id As String)
        Dim lst = ReferralExceptions.Where(Function(p) p.emp_id = emp_id).OrderBy(Function(p) p.heal_no).ToList
        dsReferralException.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            If String.IsNullOrEmpty(lst(i).create_id) Then
                lst(i).create_id = CurrentUser.instance.LoginInfo.emp_id
                lst(i).create_name = CurrentUser.instance.LoginInfo.emp_name
            End If
            Dim gr = grdReferralExceptions.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = lst(i)
            dr.Tag = lst(i)
            gr.Cells("item_name").Value = lst(i).item_name
            gr.Cells("perc").Value = lst(i).perc
            gr.Cells("create_name").Value = lst(i).create_name
            gr.Cells("create_date").Value = lst(i).create_date.Value.ToString("yyyy/MM/dd")
            gr.Update()
        Next
    End Sub
    Private Sub grdReferral_AfterRowActivate(sender As Object, e As EventArgs) Handles grdReferral.AfterRowActivate
        Dim obj = grdReferral.ActiveRow
        Dim dc As LookupString = obj.Tag
        If dc IsNot Nothing Then
            Dim emp_id As String = dc.code
            LoadReferralExceptionGrid(emp_id)
        End If
    End Sub

    Private Sub grdReferral_AfterRowsDeleted(sender As Object, e As EventArgs) Handles grdReferral.AfterRowsDeleted
        If grdReferral.Rows.Count > 0 Then
            grdReferral.Rows(0).Activated = True
        Else
            dsReferralException.Rows.Clear()
        End If
    End Sub

    Private Sub grdReferral_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles grdReferral.BeforeRowsDeleted
        Dim dc As LookupString = e.Rows(0).Tag
        Dim emp_id As String = dc.code
        Dim emp_name As String = dc.descr
        Dim lst = ReferralExceptions.Where(Function(p) p.emp_id = emp_id).ToList
        For i As Integer = lst.Count - 1 To 0 Step -1
            ReferralExceptions.Remove(lst(i))
        Next
    End Sub

    Private Sub grdReferral_Paint(sender As Object, e As PaintEventArgs) Handles grdReferral.Paint
        If grdReferral.ActiveRow IsNot Nothing Then
            btnRemoveReferral.Enabled = True
        Else
            btnRemoveReferral.Enabled = False
        End If
    End Sub

    Private Sub btnAddReferral_Click(sender As Object, e As EventArgs) Handles btnAddReferral.Click
        Dim frm As New Selectors.EmployeeSelectWithPosition()
        Dim posList As New List(Of String)
        posList.Add("醫生")
        frm.positionList = posList
        If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
            Dim emp = frm.returnRows(0)
            Dim emp_id As String = emp.emp_id
            Dim emp_name As String = emp.emp_name
            If grdReferral.Rows.Where(Function(p) CType(p.Tag, LookupString).code = emp_id).Any Then
                MessageBox.Show(String.Format("要新增的醫生[{0}] 已經存在", emp_name), "系統提示", MessageBoxButtons.OK)
                Exit Sub
            End If
            Dim newObj As New LookupString With {.code = emp.emp_id, .descr = emp.emp_name}
            Dim gr = grdReferral.Rows.Band.AddNew
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = newObj
            dr.Tag = newObj
            gr.Cells("emp_name").Value = newObj.descr
            gr.Update()
            Dim masterList = Treatment.instance.GetHealMasters()
            For Each item In masterList
                ReferralExceptions.Add(New comm_referral_exception With {.emp_id = emp_id, .emp_name = emp.emp_name, .heal_no = item.heal_no, .item_name = item.item_name, .perc = 0, .stype = "H", .create_date = DateTime.Now, .create_id = CurrentUser.instance.LoginInfo.emp_id, .create_name = CurrentUser.instance.LoginInfo.emp_name})
            Next
            LoadReferralExceptionGrid(emp_id)
        End If
    End Sub

    Private Sub grdReferralExceptions_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdReferralExceptions.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "perc"
                CType(e.Cell.Row.Tag, comm_referral_exception).perc = e.Cell.Value
        End Select
    End Sub

    Private Sub btnRemoveReferral_Click(sender As Object, e As EventArgs) Handles btnRemoveReferral.Click
        If grdReferral.ActiveRow IsNot Nothing Then
            Dim obj As LookupString = grdReferral.ActiveRow.Tag
            Dim emp_name As String = obj.descr
            If MessageBox.Show(String.Format("確定要移除此醫生[{0}] 嗎?", emp_name), "系統警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
                Exit Sub
            End If
            grdReferral.ActiveRow.Delete(False)
        End If

    End Sub


    Private Sub btnAddSummTransfer_Click(sender As Object, e As EventArgs) Handles btnAddSummTransfer.Click
        Dim empSelect As New Selectors.frmSelectEmp
        'empSelect.positionList = (New String() {"醫美師", "諮詢師"}).ToList()
        If grdSummTransferMonth.ActiveRow IsNot Nothing Then
            Dim MonthObj As comm_transfer_month = grdSummTransferMonth.ActiveRow.Tag
            Dim yr = MonthObj.yr
            Dim mon = MonthObj.mon
            If empSelect.ShowDialog() = Windows.Forms.DialogResult.OK Then
                Dim emp_id = empSelect.returnEMP.emp_id
                Dim emp_name = empSelect.returnEMP.emp_name
                If grdSummTransfer.Rows.Where(Function(p) CType(p.Tag, comm_transfer_amount).emp_id = emp_id).Any Then
                    MessageBox.Show("指定的人員已經存在", "提示", MessageBoxButtons.OK)
                    Exit Sub
                End If

                Dim svrDate = Factory.ServerDateTime
                Dim newObj As New comm_transfer_amount
                newObj.pkey = Guid.NewGuid
                newObj.emp_id = emp_id
                newObj.emp_name = emp_name
                newObj.comm_type = "個人獎金"
                newObj.amount = 0
                newObj.create_name = CurrentUser.instance.LoginInfo.emp_name
                newObj.create_date = svrDate
                newObj.yr = yr
                newObj.mon = mon
                newObj.is_deleted = False
                newObj.RecordState = BaseBeauty.enuRecordState.Inserted
                TransferAmountList.Add(newObj)

                Dim gr = grdSummTransfer.Rows.Band.AddNew
                Dim dr As UltraDataRow = gr.ListObject
                gr.Tag = newObj
                dr.Tag = newObj

                dr.SetCellValue("emp_name", newObj.emp_name)
                dr.SetCellValue("amount", newObj.amount)
                gr.Update()
                gr.Cells("amount").Activated = True
                grdSummTransfer.PerformAction(UltraGridAction.EnterEditMode)
                gr.Cells("amount").SelectAll()
            End If
        End If

    End Sub

    Private Sub grdSummTransfer_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdSummTransfer.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "amount"
                CType(e.Cell.Row.Tag, comm_transfer_amount).amount = e.Cell.Value
                CType(e.Cell.Row.Tag, comm_transfer_amount).RecordState = BaseBeauty.enuRecordState.Modified
        End Select
    End Sub

    Private Sub grdSummTransfer_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles grdSummTransfer.BeforeRowsDeleted
        If MessageBox.Show("確定移除所選項目?", "移除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.OK Then
            For Each item In e.Rows
                CType(item.Tag, comm_transfer_amount).is_deleted = True
                CType(item.Tag, comm_transfer_amount).RecordState = BaseBeauty.enuRecordState.Deleted
            Next
        Else
            e.Cancel = True
        End If
    End Sub

    Private Sub grdSummTransfer_Paint(sender As Object, e As PaintEventArgs) Handles grdSummTransfer.Paint
        If grdSummTransfer.ActiveRow IsNot Nothing Then
            btnRemoveSummTransfer.Enabled = True
        Else
            btnRemoveSummTransfer.Enabled = False
        End If
    End Sub

    Private Sub btnRemoveSummTransfer_Click(sender As Object, e As EventArgs) Handles btnRemoveSummTransfer.Click
        If grdSummTransfer.ActiveRow IsNot Nothing Then
            grdSummTransfer.ActiveRow.Delete(False)
        End If
    End Sub

    Private Sub txtSummTotalTransfer_ValueChanged(sender As Object, e As EventArgs) Handles txtSummTotalTransfer.ValueChanged
        If txtSummTotalTransfer.Tag IsNot Nothing Then
            CType(txtSummTotalTransfer.Tag, comm_transfer_amount).RecordState = BaseBeauty.enuRecordState.Modified
        End If
    End Sub

    Private Sub grdSummTransferMonth_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdSummTransferMonth.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "enabled"
                CType(e.Cell.Row.Tag, comm_transfer_month).enabled = e.Cell.Value
                CType(e.Cell.Row.Tag, comm_transfer_month).RecordState = BaseBeauty.enuRecordState.Modified
        End Select
    End Sub

    Private Sub grdSummTransferMonth_AfterSelectChange(sender As Object, e As AfterSelectChangeEventArgs) Handles grdSummTransferMonth.AfterSelectChange
        If grdSummTransferMonth.ActiveRow IsNot Nothing Then
            Dim obj As comm_transfer_month = grdSummTransferMonth.ActiveRow.Tag
            Dim yr = obj.yr
            Dim mon = obj.mon


            Dim Svrtime = DateTime.Now

            Dim SummTransferAmount = TransferAmountList.Where(Function(p) p.yr = yr AndAlso p.mon = mon AndAlso p.comm_type = "總獎金").FirstOrDefault
            If SummTransferAmount Is Nothing Then
                SummTransferAmount = New comm_transfer_amount
                SummTransferAmount.pkey = Guid.NewGuid
                SummTransferAmount.comm_type = "總獎金"
                SummTransferAmount.yr = yr
                SummTransferAmount.mon = mon
                SummTransferAmount.amount = 0
                SummTransferAmount.create_name = CurrentUser.instance.LoginInfo.emp_name
                SummTransferAmount.create_date = Svrtime
                TransferAmountList.Add(SummTransferAmount)
            End If
            txtSummTotalTransfer.DataBindings.Clear()
            txtSummTotalTransfer.DataBindings.Add("text", SummTransferAmount, "amount", True, DataSourceUpdateMode.OnPropertyChanged, 0)
            txtSummTotalTransfer.Tag = SummTransferAmount
            Dim Transfers = TransferAmountList.Where(Function(p) p.yr = yr AndAlso p.mon = mon AndAlso p.comm_type = "個人獎金").ToList
            dsSummTransfer.Rows.Clear()
            dsSummTransfer.Rows.SetCount(Transfers.Count)
            For i As Integer = 0 To Transfers.Count - 1
                Dim gr = grdSummTransfer.Rows(i)
                Dim dr As UltraDataRow = gr.ListObject
                gr.Tag = Transfers(i)
                dr.Tag = Transfers(i)
                dr.SetCellValue("emp_name", Transfers(i).emp_name)
                dr.SetCellValue("amount", Transfers(i).amount)
                gr.Update()
            Next
        End If
    End Sub

    Private Sub grdSummTransferMonth_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles grdSummTransferMonth.BeforeRowsDeleted
        If MessageBox.Show("確定刪除此月份轉介資料", "刪除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
            e.Cancel = True
        Else
            For Each item In e.Rows
                Dim obj As comm_transfer_month = item.Tag
                Dim yr = obj.yr
                Dim mon = obj.mon
                Dim delItem = TransferMonthList.Where(Function(p) p.yr = obj.yr AndAlso p.mon = obj.mon).FirstOrDefault
                If delItem IsNot Nothing Then
                    delItem.RecordState = BaseBeauty.enuRecordState.Deleted
                    Dim delAmountItems = TransferAmountList.Where(Function(p) p.yr = yr AndAlso p.mon = mon).ToList
                    For Each amt In delAmountItems
                        amt.RecordState = BaseBeauty.enuRecordState.Deleted
                        amt.is_deleted = True
                    Next
                End If
            Next
        End If



    End Sub

    Private Sub grdSummTransferMonth_CellChange(sender As Object, e As CellEventArgs) Handles grdSummTransferMonth.CellChange
        e.Cell.Row.Update()
    End Sub


    Private Sub grdSummTransferMonth_Paint(sender As Object, e As PaintEventArgs) Handles grdSummTransferMonth.Paint
        If grdSummTransferMonth.ActiveRow IsNot Nothing Then
            btnRemoveTransferMonth.Enabled = True
            btnAddSummTransfer.Enabled = True
        Else
            btnRemoveTransferMonth.Enabled = False
            btnAddSummTransfer.Enabled = False
        End If

        If grdSummTransferMonth.Selected.Rows.Count > 0 Then

        Else

        End If
    End Sub

    Private Sub btnAddTransferMonth_Click(sender As Object, e As EventArgs) Handles btnAddTransferMonth.Click
        Dim frm As New Selectors.frmSelectYrMonth
        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            Dim yr = frm.Yr
            Dim mon = frm.Mon

            Dim Obj = TransferMonthList.Where(Function(p) p.yr = yr AndAlso p.mon = mon).FirstOrDefault
            If Obj IsNot Nothing Then
                MessageBox.Show("指定的月份已經存在!!", "警告", MessageBoxButtons.OK)
                Exit Sub
            End If

            Obj = New comm_transfer_month
            Obj.yr = yr
            Obj.mon = mon
            Obj.create_name = CurrentUser.instance.LoginInfo.emp_name
            Obj.create_date = DateTime.Now
            Obj.RecordState = BaseBeauty.enuRecordState.Inserted
            Obj.enabled = True
            TransferMonthList.Add(Obj)

            Dim gr = grdSummTransferMonth.Rows.Band.AddNew
            gr.Tag = Obj
            Dim dr As UltraDataRow = gr.ListObject
            dr.Tag = Obj
            Dim strYrMon = String.Format("{0} 年 {1} 月", Obj.yr, Obj.mon)
            dr.SetCellValue("YrMon", strYrMon)
            dr.SetCellValue("enabled", Obj.enabled)
            gr.Update()
            gr.Activated = True
            gr.Selected = True

        End If
    End Sub

    Private Sub btnRemoveTransferMonth_Click(sender As Object, e As EventArgs) Handles btnRemoveTransferMonth.Click
        If grdSummTransferMonth.ActiveRow IsNot Nothing Then
            grdSummTransferMonth.ActiveRow.Delete(False)
        End If
    End Sub

    Private Sub UltraButton1_Click_1(sender As Object, e As EventArgs) Handles UltraButton1.Click
        Dim frm As New frm未分配收款
        frm.ShowDialog(Me)
    End Sub

    Private Sub grdManagers_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles grdManagers.BeforeRowsDeleted
        If MessageBox.Show("確定移除指定經理人員?", "移除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
            e.Cancel = True
        Else
            For Each item In e.Rows
                CType(item.Tag, comm_manager).RecordState = BaseBeauty.enuRecordState.Deleted
            Next
        End If
    End Sub

    Private Sub grdManagers_Paint(sender As Object, e As PaintEventArgs) Handles grdManagers.Paint
        If grdManagers.ActiveRow IsNot Nothing Then
            btnRemoveManager.Enabled = True
        Else
            btnRemoveManager.Enabled = False
        End If
    End Sub

    Private Sub btnRemoveManager_Click(sender As Object, e As EventArgs) Handles btnRemoveManager.Click
        If grdManagers.ActiveRow IsNot Nothing Then
            grdManagers.ActiveRow.Delete(False)
        End If
    End Sub

    Private Sub btnAddManager_Click(sender As Object, e As EventArgs) Handles btnAddManager.Click
        Dim empSelect As New Selectors.frmSelectEmp
        If empSelect.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            Dim emp = empSelect.returnEMP
            Dim emp_id As String = emp.emp_id
            Dim emp_name As String = emp.emp_name

            If ManagerList.Where(Function(p) p.emp_id = emp_id).Any Then
                MessageBox.Show("指定人員已經存在", "系統提示", MessageBoxButtons.OK)
                Exit Sub
            End If

            Dim newObj = New comm_manager
            newObj.pkey = Guid.NewGuid
            newObj.RecordState = BaseBeauty.enuRecordState.Inserted
            newObj.emp_id = emp_id
            newObj.emp_name = emp_name
            newObj.create_user = CurrentUser.instance.LoginInfo.emp_name
            newObj.create_date = DateTime.Now

            ManagerList.Add(newObj)

            Dim gr = grdManagers.Rows.Band.AddNew
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = newObj
            dr.Tag = newObj

            dr.SetCellValue("emp_name", newObj.emp_name)

            gr.Update()
        End If
    End Sub

    Private Sub grdSummConsultants_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdSummConsultants.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "perc"
                CType(e.Cell.Row.Tag, comm_consultant).perc = e.Cell.Value
                If CType(e.Cell.Row.Tag, comm_consultant).RecordState = BaseBeauty.enuRecordState.None Then
                    CType(e.Cell.Row.Tag, comm_consultant).RecordState = BaseBeauty.enuRecordState.Modified
                End If
        End Select
    End Sub

    Private Sub grdSummConsultants_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles grdSummConsultants.BeforeRowsDeleted
        If MessageBox.Show("確定移除指定諮詢師?", "移除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
            e.Cancel = True
        Else
            For Each item In e.Rows
                CType(item.Tag, comm_consultant).RecordState = BaseBeauty.enuRecordState.Deleted
            Next
        End If
    End Sub

    Private Sub grdSummConsultants_Paint(sender As Object, e As PaintEventArgs) Handles grdSummConsultants.Paint
        If grdSummConsultants.ActiveRow IsNot Nothing Then
            btnRemoveSummConsultant.Enabled = True
        Else
            btnRemoveSummConsultant.Enabled = False
        End If
    End Sub

    Private Sub btnRemoveSummConsultant_Click(sender As Object, e As EventArgs) Handles btnRemoveSummConsultant.Click
        If grdSummConsultants.ActiveRow IsNot Nothing Then
            grdSummConsultants.ActiveRow.Delete(False)
        End If
    End Sub

    Private Sub btnAddSummConsultants_Click(sender As Object, e As EventArgs) Handles btnAddSummConsultants.Click
        Dim empSelect As New Selectors.EmployeeSelectWithPosition
        empSelect.positionList = New List(Of String)
        empSelect.positionList.Add("諮詢師")
        If empSelect.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            Dim emp = empSelect.returnRows(0)
            Dim emp_id As String = emp.emp_id
            Dim emp_name As String = emp.emp_name

            If SummConsultantList.Where(Function(p) p.emp_id = emp_id).Any Then
                MessageBox.Show("指定人員已經存在", "系統提示", MessageBoxButtons.OK)
                Exit Sub
            End If

            Dim newObj = New comm_consultant
            newObj.pkey = Guid.NewGuid
            newObj.RecordState = BaseBeauty.enuRecordState.Inserted
            newObj.emp_id = emp_id
            newObj.emp_name = emp_name
            newObj.perc = 0
            newObj.create_user = CurrentUser.instance.LoginInfo.emp_name
            newObj.create_date = DateTime.Now

            SummConsultantList.Add(newObj)

            Dim gr = grdSummConsultants.Rows.Band.AddNew
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = newObj
            dr.Tag = newObj

            dr.SetCellValue("emp_name", newObj.emp_name)
            dr.SetCellValue("perc", newObj.perc)
            gr.Update()
            gr.Cells("perc").Activated = True
            grdSummConsultants.PerformAction(UltraGridAction.EnterEditMode)
            gr.Cells("perc").SelectAll()
        End If
    End Sub

    Private Sub grdSummConsultants_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles grdSummConsultants.InitializeLayout

    End Sub

    Private Sub grd保養品_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grd保養品.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "perc_tsf_init"
                CType(e.Cell.Row.Tag, prod010).perc_tsf_init = e.Cell.Value
            Case "perc_tsf_next"
                CType(e.Cell.Row.Tag, prod010).perc_tsf_next = e.Cell.Value
            Case "perc_consult"
                CType(e.Cell.Row.Tag, prod010).perc_consult = e.Cell.Value
            Case "perc_medicare"
                CType(e.Cell.Row.Tag, prod010).perc_medicare = e.Cell.Value
        End Select
    End Sub


    Private Sub btnAddGroup_Click(sender As Object, e As EventArgs) Handles btnAddGroupNumber.Click
        Dim frm As New frm共幾組
        frm.group_numbers = group_numbers
        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            cboGroupNumber.DataSource = group_numbers.ToList()
            cboGroupNumber.Update()
        End If
    End Sub

    Private Sub cboGroupNumber_Paint(sender As Object, e As PaintEventArgs) Handles cboGroupNumber.Paint
        If cboGroupNumber.SelectedIndex >= 0 Then
            cboRemoveGroupNumber.Enabled = True
            btnAddRatio.Enabled = True
        Else
            cboRemoveGroupNumber.Enabled = False
            btnAddRatio.Enabled = False
        End If
    End Sub

    Private Sub cboRemoveGroupNumber_Click(sender As Object, e As EventArgs) Handles cboRemoveGroupNumber.Click
        Dim sel_item As comm_group_number = cboGroupNumber.SelectedItem.ListObject
        If MessageBox.Show(String.Format("確定移除[{0}]?" & vbCrLf & "(所設定的比例將一併刪除)", sel_item.group_num_display), "刪除警告", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.No Then
            Exit Sub
        End If

        If Not bwUpdateGroupNumber.IsBusy Then
            pb.ShowLoadingBar("刪除組別中...")
            sel_item.RecordState = BaseBeauty.enuRecordState.Deleted
            bwUpdateGroupNumber.RunWorkerAsync(sel_item)
        End If
    End Sub

    Private Sub bwUpdateGroupNumber_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwUpdateGroupNumber.DoWork
        Dim del_item As comm_group_number = e.Argument
        Dim rs = CommFactory.UpdateGroupNumber(del_item)
        rs.Tag = del_item
        e.Result = rs
    End Sub

    Private Sub bwUpdateGroupNumber_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwUpdateGroupNumber.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        Dim obj As comm_group_number = rs.Tag
                        If rs.IsSuccess Then
                            Select Case obj.RecordState
                                Case BaseBeauty.enuRecordState.Deleted
                                    Factory.ShowBalloonTip(String.Format("[{0}]刪除成功", obj.group_num_display))
                                    group_numbers.Remove(obj)
                                    cboGroupNumber.DataSource = group_numbers.ToList()
                            End Select
                        Else
                            Select Case obj.RecordState
                                Case BaseBeauty.enuRecordState.Deleted
                                    MessageBox.Show(rs.message, "刪除失敗", MessageBoxButtons.OK)
                            End Select

                        End If
                    End Sub)
    End Sub


    Private Sub btnAddRatio_Click(sender As Object, e As EventArgs) Handles btnAddRatio.Click
        Dim group_num As Integer
        If cboGroupNumber.SelectedIndex < 0 Then
            MessageBox.Show("必須先選取分組數", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        Else
            group_num = cboGroupNumber.Value
        End If
        Dim frm As New frm設定分組團績比例
        frm.group_number_ratios = group_number_ratios
        frm.group_num = group_num
        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            LoadGroupNumberRatioGrid(group_num)
        End If

    End Sub

    Sub LoadGroupNumberRatioGrid(group_num As Integer?)
        Dim lst As New List(Of comm_group_number_ratio)
        If group_num.HasValue Then
            lst = group_number_ratios.Where(Function(p) p.group_num = group_num).OrderBy(Function(p) p.amount_level).ToList()
        End If

        dsGroupNumberRatio.Rows.Clear()
        dsGroupNumberRatio.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim gr = grdGroupNumberRatio.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = lst(i)
            dr.Tag = gr.Tag
            dr.SetCellValue("amount_level", lst(i).AmountLevelDisplay)
            dr.SetCellValue("ratio", lst(i).ratio)
            gr.Update()
        Next
    End Sub

    Sub LoadGroupMemberGrid(pkey_group As Guid?)
        Dim lst As New List(Of comm_group_member)
        If pkey_group.HasValue Then
            lst = group_members.Where(Function(p) p.pkey_group = pkey_group).OrderBy(Function(p) p.emp_name).ToList()
        End If
        dsGroupMember.Rows.Clear()
        dsGroupMember.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim gr = grdGroupMember.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = lst(i)
            dr.Tag = gr.Tag
            dr.SetCellValue("emp_name", lst(i).emp_name)
            dr.SetCellValue("position", lst(i).position)
            gr.Update()
        Next
    End Sub

    Private Sub cboGroupNumber_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cboGroupNumber.SelectionChangeCommitted
        Dim group_num As Integer? = Nothing
        If cboGroupNumber.SelectedIndex >= 0 Then
            group_num = cboGroupNumber.Value
        End If
        LoadGroupNumberRatioGrid(group_num)
    End Sub

    Private Sub grdGroupNumberRatio_Paint(sender As Object, e As PaintEventArgs) Handles grdGroupNumberRatio.Paint
        If grdGroupNumberRatio.ActiveRow IsNot Nothing Then
            btnRemoveRatio.Enabled = True
        Else
            btnRemoveRatio.Enabled = False
        End If
    End Sub

    Private Sub btnRemoveRatio_Click(sender As Object, e As EventArgs) Handles btnRemoveRatio.Click
        If grdGroupNumberRatio.ActiveRow IsNot Nothing Then
            Dim sel_item As comm_group_number_ratio = grdGroupNumberRatio.ActiveRow.Tag
            If MessageBox.Show(String.Format("確定移除 {0} 認列比例設定?", sel_item.AmountLevelDisplay), "刪除警告", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.No Then
                Exit Sub
            End If

            If Not bwUpdateGroupNumberRatio.IsBusy Then
                pb.ShowLoadingBar("刪除認列比例中...")
                sel_item.RecordState = BaseBeauty.enuRecordState.Deleted
                bwUpdateGroupNumberRatio.RunWorkerAsync(sel_item)
            End If
        End If

    End Sub

    Private Sub bwUpdateGroupNumberRatio_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwUpdateGroupNumberRatio.DoWork
        Dim del_item As comm_group_number_ratio = e.Argument
        Dim rs = CommFactory.UpdateGroupNumberRatio(del_item)
        rs.Tag = del_item
        e.Result = rs
    End Sub

    Private Sub bwUpdateGroupNumberRatio_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwUpdateGroupNumberRatio.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()

                        Dim rs As ReturnStatus = e.Result
                        Dim obj As comm_group_number_ratio = rs.Tag
                        If rs.IsSuccess Then
                            Select Case obj.RecordState
                                Case BaseBeauty.enuRecordState.Deleted
                                    Dim pkey_ratio = obj.pkey_ratio
                                    Dim gr = grdGroupNumberRatio.Rows.Where(Function(p) CType(p.Tag, comm_group_number_ratio).pkey_ratio = pkey_ratio).FirstOrDefault
                                    If gr IsNot Nothing Then
                                        gr.Delete(False)
                                    End If
                                    Factory.ShowBalloonTip(String.Format("[{0}]刪除成功", obj.AmountLevelDisplay))
                                    group_number_ratios.Remove(obj)
                            End Select
                        Else
                            Select Case obj.RecordState
                                Case BaseBeauty.enuRecordState.Deleted
                                    MessageBox.Show(rs.message, "刪除失敗", MessageBoxButtons.OK)
                            End Select

                        End If
                    End Sub)
    End Sub

    Private Sub cboGroup_Paint(sender As Object, e As PaintEventArgs) Handles cboGroup.Paint
        If cboGroup.SelectedIndex >= 0 Then
            btnRemoveGroup.Enabled = True
            btnAddGroupMember.Enabled = True
        Else
            btnRemoveGroup.Enabled = False
            btnAddGroupMember.Enabled = False
        End If
        lblGroupCount.Text = String.Format("共 {0} 組", cboGroup.Items.Count)
    End Sub

    Private Sub grdGroupMember_Paint(sender As Object, e As PaintEventArgs) Handles grdGroupMember.Paint
        If grdGroupMember.ActiveRow IsNot Nothing Then
            btnRemoveGroupMember.Enabled = True
        Else
            btnRemoveGroupMember.Enabled = False
        End If
    End Sub

    Private Sub btnAddGroup_Click_1(sender As Object, e As EventArgs) Handles btnAddGroup.Click
        Dim frm As New frm新增組別
        frm.groups = groups
        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            cboGroup.DataSource = groups.ToList()
            cboGroup.Update()
        End If
    End Sub

    Private Sub btnRemoveGroup_Click(sender As Object, e As EventArgs) Handles btnRemoveGroup.Click
        Dim sel_item As comm_group = cboGroup.SelectedItem.ListObject
        If MessageBox.Show(String.Format("確定移除[{0}]?" & vbCrLf & "(該分組成員清單將一併刪除)", sel_item.group_name), "刪除警告", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.No Then
            Exit Sub
        End If

        If Not bwUpdateGroup.IsBusy Then
            pb.ShowLoadingBar("刪除分組中...")
            sel_item.RecordState = BaseBeauty.enuRecordState.Deleted
            bwUpdateGroup.RunWorkerAsync(sel_item)
        End If
    End Sub

    Private Sub bwUpdateGroup_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwUpdateGroup.DoWork
        Dim del_item As comm_group = e.Argument
        Dim rs = CommFactory.UpdateGroup(del_item)
        rs.Tag = del_item
        e.Result = rs
    End Sub

    Private Sub bwUpdateGroup_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwUpdateGroup.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        Dim obj As comm_group = rs.Tag
                        If rs.IsSuccess Then
                            Select Case obj.RecordState
                                Case BaseBeauty.enuRecordState.Deleted
                                    Factory.ShowBalloonTip(String.Format("[{0}]刪除成功", obj.group_name))
                                    groups.Remove(obj)
                                    cboGroup.DataSource = groups.ToList()

                            End Select
                        Else
                            Select Case obj.RecordState
                                Case BaseBeauty.enuRecordState.Deleted
                                    MessageBox.Show(rs.message, "刪除失敗", MessageBoxButtons.OK)
                            End Select

                        End If
                    End Sub)
    End Sub

    Private Sub btnAddGroupMember_Click(sender As Object, e As EventArgs) Handles btnAddGroupMember.Click
        Dim frm As New Selectors.EmployeeSelectWithPosition()
        Dim criteria As String() = {"諮詢師", "醫美師"}
        Dim pkey_group As Guid = cboGroup.Value

        frm.positionList = criteria.ToList()
        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            Dim retVal = frm.returnRows(0)
            Dim emp_id As String = retVal.emp_id
            If group_members.Where(Function(p) p.pkey_group = pkey_group AndAlso p.emp_id = emp_id).Any Then
                MessageBox.Show("此員工已烴存在此分組中", "系統提示", MessageBoxButtons.OK)
                Exit Sub
            End If
            Dim newMember As New comm_group_member
            newMember.pkey_member = Guid.NewGuid
            newMember.pkey_group = pkey_group
            newMember.emp_id = retVal.emp_id
            newMember.emp_name = retVal.emp_name
            newMember.position = CType(retVal.Tag, sec_Position).position
            newMember.create_date = DateTime.Now
            newMember.create_user = CurrentUser.instance.LoginInfo.emp_name
            newMember.RecordState = BaseBeauty.enuRecordState.Inserted

            If Not bwUpdateGroupMember.IsBusy Then
                pb.ShowLoadingBar("新增員工中...")
                bwUpdateGroupMember.RunWorkerAsync(newMember)
            End If
        End If
    End Sub

    Private Sub bwUpdateGroupMember_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwUpdateGroupMember.DoWork
        Dim newMember As comm_group_member = e.Argument
        Dim rs = CommFactory.UpdateGroupMember(newMember)
        rs.Tag = newMember
        e.Result = rs
    End Sub

    Private Sub bwUpdateGroupMember_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwUpdateGroupMember.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        Dim obj As comm_group_member = rs.Tag
                        If rs.IsSuccess Then
                            Select Case obj.RecordState
                                Case BaseBeauty.enuRecordState.Inserted
                                    obj.RecordState = BaseBeauty.enuRecordState.None
                                    group_members.Add(obj)
                                    LoadGroupMemberGrid(obj.pkey_group)
                                Case BaseBeauty.enuRecordState.Deleted
                                    Dim pkey_member = obj.pkey_member
                                    Dim gr = grdGroupMember.Rows.Where(Function(p) CType(p.Tag, comm_group_member).pkey_member = pkey_member).FirstOrDefault
                                    If gr IsNot Nothing Then
                                        gr.Delete(False)
                                    End If
                                    Factory.ShowBalloonTip(String.Format("[{0}]刪除成功", obj.emp_name))
                                    group_members.Remove(obj)
                            End Select
                        Else
                            Select Case obj.RecordState
                                Case BaseBeauty.enuRecordState.Deleted
                                    MessageBox.Show(rs.message, "刪除失敗", MessageBoxButtons.OK)
                            End Select

                        End If
                    End Sub)
    End Sub


    Private Sub cboGroup_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cboGroup.SelectionChangeCommitted
        Dim pkey_group As Guid? = Nothing
        If cboGroup.SelectedIndex >= 0 Then
            pkey_group = cboGroup.Value
        End If
        LoadGroupMemberGrid(pkey_group)
    End Sub

    Private Sub btnRemoveGroupMember_Click(sender As Object, e As EventArgs) Handles btnRemoveGroupMember.Click
        If grdGroupMember.ActiveRow IsNot Nothing Then
            Dim sel_item As comm_group_member = grdGroupMember.ActiveRow.Tag
            If MessageBox.Show(String.Format("確定移除 {0} 此成員?", sel_item.emp_name), "刪除警告", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.No Then
                Exit Sub
            End If

            If Not bwUpdateGroupMember.IsBusy Then
                pb.ShowLoadingBar("刪除此成員中...")
                sel_item.RecordState = BaseBeauty.enuRecordState.Deleted
                bwUpdateGroupMember.RunWorkerAsync(sel_item)
            End If
        End If
    End Sub


    Private Sub UltraButton3_Click_1(sender As Object, e As EventArgs) Handles btnAddManagerRatio.Click
        Dim frm As New frm設定店經理診所業績認列
        frm.group_managers = group_managers
        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            LoadGroupManagerGrid()
        End If
    End Sub

    Private Sub grdGroupManager_Paint(sender As Object, e As PaintEventArgs) Handles grdGroupManager.Paint
        If grdGroupManager.ActiveRow IsNot Nothing Then
            btnRemoveManagerRatio.Enabled = True
        Else
            btnRemoveManagerRatio.Enabled = False
        End If
    End Sub

    Private Sub btnRemoveManagerRatio_Click(sender As Object, e As EventArgs) Handles btnRemoveManagerRatio.Click
        If grdGroupManager.ActiveRow IsNot Nothing Then
            Dim sel_item As comm_group_manager = grdGroupManager.ActiveRow.Tag
            If MessageBox.Show(String.Format("確定移除 {0} 比例設定?", sel_item.AmountLevelDisplay), "刪除警告", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.No Then
                Exit Sub
            End If

            If Not bwUpdateGroupManager.IsBusy Then
                pb.ShowLoadingBar("刪除認列比例中...")
                sel_item.RecordState = BaseBeauty.enuRecordState.Deleted
                bwUpdateGroupManager.RunWorkerAsync(sel_item)
            End If
        End If
    End Sub

    Private Sub bwUpdateGroupManager_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwUpdateGroupManager.DoWork
        Dim del_item As comm_group_manager = e.Argument
        Dim rs = CommFactory.UpdateGroupManager(del_item)
        rs.Tag = del_item
        e.Result = rs
    End Sub

    Private Sub bwUpdateGroupManager_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwUpdateGroupManager.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()

                        Dim rs As ReturnStatus = e.Result
                        Dim obj As comm_group_manager = rs.Tag
                        If rs.IsSuccess Then
                            Select Case obj.RecordState
                                Case BaseBeauty.enuRecordState.Deleted
                                    Dim pkey_manager = obj.pkey_manager
                                    Dim gr = grdGroupManager.Rows.Where(Function(p) CType(p.Tag, comm_group_manager).pkey_manager = pkey_manager).FirstOrDefault
                                    If gr IsNot Nothing Then
                                        gr.Delete(False)
                                    End If
                                    Factory.ShowBalloonTip(String.Format("[{0}]刪除成功", obj.AmountLevelDisplay))
                                    group_managers.Remove(obj)
                            End Select
                        Else
                            Select Case obj.RecordState
                                Case BaseBeauty.enuRecordState.Deleted
                                    MessageBox.Show(rs.message, "刪除失敗", MessageBoxButtons.OK)
                            End Select

                        End If
                    End Sub)
    End Sub

    Private Sub grdGroupSpecialMember_Paint(sender As Object, e As PaintEventArgs) Handles grdGroupSpecialMember.Paint
        If grdGroupSpecialMember.ActiveRow IsNot Nothing Then
            btnRemoveGroupSpecialMember.Enabled = True
        Else
            btnRemoveGroupSpecialMember.Enabled = False
        End If
    End Sub

    Private Sub btnAddGroupSpecialMember_Click(sender As Object, e As EventArgs) Handles btnAddGroupSpecialMember.Click
        Dim frm As New Selectors.EmployeeSelectWithPosition()
        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            Dim retVal = frm.returnRows(0)
            Dim emp_id As String = retVal.emp_id
            If group_special_members.Where(Function(p) p.emp_id = emp_id).Any Then
                MessageBox.Show("此員工已烴存在此組合人員清單中", "系統提示", MessageBoxButtons.OK)
                Exit Sub
            End If
            Dim newMember As New comm_group_special_member
            newMember.pkey_special_member = Guid.NewGuid
            newMember.emp_id = retVal.emp_id
            newMember.emp_name = retVal.emp_name
            newMember.position = CType(retVal.Tag, sec_Position).position
            newMember.RecordState = BaseBeauty.enuRecordState.Inserted

            If Not bwUpdateGroupSpecialMember.IsBusy Then
                pb.ShowLoadingBar("新增員工中...")
                bwUpdateGroupSpecialMember.RunWorkerAsync(newMember)
            End If
        End If
    End Sub

    Private Sub bwUpdateGroupSpecialMember_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwUpdateGroupSpecialMember.DoWork
        Dim newMember As comm_group_special_member = e.Argument
        Dim rs = CommFactory.UpdateGroupSpecialMember(newMember)
        rs.Tag = newMember
        e.Result = rs
    End Sub

    Private Sub bwUpdateGroupSpecialMember_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwUpdateGroupSpecialMember.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        Dim obj As comm_group_special_member = rs.Tag
                        If rs.IsSuccess Then
                            Select Case obj.RecordState
                                Case BaseBeauty.enuRecordState.Inserted
                                    obj.RecordState = BaseBeauty.enuRecordState.None
                                    group_special_members.Add(obj)
                                    LoadGroupSpecialMemberGrid()
                                Case BaseBeauty.enuRecordState.Deleted
                                    Dim pkey_special_member = obj.pkey_special_member
                                    Dim gr = grdGroupSpecialMember.Rows.Where(Function(p) CType(p.Tag, comm_group_special_member).pkey_special_member = pkey_special_member).FirstOrDefault
                                    If gr IsNot Nothing Then
                                        gr.Delete(False)
                                    End If
                                    Factory.ShowBalloonTip(String.Format("[{0}]刪除成功", obj.emp_name))
                                    group_special_members.Remove(obj)
                            End Select
                        Else
                            Select Case obj.RecordState
                                Case BaseBeauty.enuRecordState.Deleted
                                    MessageBox.Show(rs.message, "刪除失敗", MessageBoxButtons.OK)
                            End Select

                        End If
                    End Sub)
    End Sub

    Private Sub btnRemoveGroupSpecialMember_Click(sender As Object, e As EventArgs) Handles btnRemoveGroupSpecialMember.Click
        If grdGroupSpecialMember.ActiveRow IsNot Nothing Then
            Dim sel_item As comm_group_special_member = grdGroupSpecialMember.ActiveRow.Tag
            If MessageBox.Show(String.Format("確定移除 {0} 此成員?", sel_item.emp_name), "刪除警告", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.No Then
                Exit Sub
            End If

            If Not bwUpdateGroupSpecialMember.IsBusy Then
                pb.ShowLoadingBar("刪除此成員中...")
                sel_item.RecordState = BaseBeauty.enuRecordState.Deleted
                bwUpdateGroupSpecialMember.RunWorkerAsync(sel_item)
            End If
        End If
    End Sub



    Private Sub btnAddPractitioner_Click(sender As Object, e As EventArgs) Handles btnAddPractitioner.Click
        Dim frm As New frm醫美師設定比例
        frm.group_practitioners = group_practitioners
        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            LoadGroupPractitionerGrid()
        End If
    End Sub

    Private Sub grdGroupPractitioner_Paint(sender As Object, e As PaintEventArgs) Handles grdGroupPractitioner.Paint
        If grdGroupPractitioner.ActiveRow IsNot Nothing Then
            btnRemovePractitioner.Enabled = True
        Else
            btnRemovePractitioner.Enabled = False
        End If
    End Sub

    Private Sub btnRemovePractitioner_Click(sender As Object, e As EventArgs) Handles btnRemovePractitioner.Click
        If grdGroupPractitioner.ActiveRow IsNot Nothing Then
            Dim sel_item As comm_group_practitioner = grdGroupPractitioner.ActiveRow.Tag
            If MessageBox.Show(String.Format("確定移除 {0} 認列比例設定?", sel_item.AmountLevelDisplay), "刪除警告", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.No Then
                Exit Sub
            End If

            If Not bwUpdateGroupPractitioner.IsBusy Then
                pb.ShowLoadingBar("刪除認列比例中...")
                sel_item.RecordState = BaseBeauty.enuRecordState.Deleted
                bwUpdateGroupPractitioner.RunWorkerAsync(sel_item)
            End If
        End If
    End Sub

    Private Sub bwUpdateGroupPractitioner_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwUpdateGroupPractitioner.DoWork
        Dim del_item As comm_group_practitioner = e.Argument
        Dim rs = CommFactory.UpdateGroupPractitioner(del_item)
        rs.Tag = del_item
        e.Result = rs
    End Sub

    Private Sub bwUpdateGroupPractitioner_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwUpdateGroupPractitioner.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        Dim obj As comm_group_practitioner = rs.Tag
                        If rs.IsSuccess Then
                            Select Case obj.RecordState
                                Case BaseBeauty.enuRecordState.Inserted
                                    obj.RecordState = BaseBeauty.enuRecordState.None
                                    group_practitioners.Add(obj)
                                    LoadGroupPractitionerGrid()
                                Case BaseBeauty.enuRecordState.Deleted
                                    Dim pkey_practitioner = obj.pkey_practitioner
                                    Dim gr = grdGroupPractitioner.Rows.Where(Function(p) CType(p.Tag, comm_group_practitioner).pkey_practitioner = pkey_practitioner).FirstOrDefault
                                    If gr IsNot Nothing Then
                                        gr.Delete(False)
                                    End If
                                    Factory.ShowBalloonTip(String.Format("[{0}]刪除成功", obj.AmountLevelDisplay))
                                    group_practitioners.Remove(obj)
                            End Select
                        Else
                            Select Case obj.RecordState
                                Case BaseBeauty.enuRecordState.Deleted
                                    MessageBox.Show(rs.message, "刪除失敗", MessageBoxButtons.OK)
                            End Select

                        End If
                    End Sub)
    End Sub

    Private Sub frmCommConfig_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing
        bwInitLoad = Nothing
        bwLoadData = Nothing
        bwLoadCommConfig = Nothing
        bwLoadMaster = Nothing
        bwLoadOperateConfigs = Nothing
        bwLoadSaleBonusConfigs = Nothing
        bwUpdateGroupManager = Nothing
        bwUpdateGroupNumber = Nothing
        bwUpdateGroupNumberRatio = Nothing
        bwUpdateGroupPractitioner = Nothing
        bwUpdateGroupSpecialMember = Nothing
        pb.Hide()
    End Sub

    Private Sub Panel52_Paint(sender As Object, e As PaintEventArgs) Handles Panel52.Paint

    End Sub

    Private Sub txtReferralRate_TextChanged(sender As Object, e As EventArgs) Handles txtManagerReferralRate.TextChanged
        btnSaveManagerParam.Enabled = True
    End Sub

    Private Sub txtFrequenterWeighRate_TextChanged(sender As Object, e As EventArgs) Handles txtManagerFrequenterWeighRate.TextChanged
        btnSaveManagerParam.Enabled = True
    End Sub

    Private Sub btnSaveManagerParam_Click(sender As Object, e As EventArgs) Handles btnSaveManagerParam.Click
        Dim frequenterWeighRate As Double, referralRate As Double
        Dim newCustomerDays As Integer = 10
        If Not Double.TryParse(txtManagerFrequenterWeighRate.Text, frequenterWeighRate) Then
            MessageBox.Show("舊客業績權重必須為數值")
            Exit Sub
        End If
        If Not Double.TryParse(txtManagerReferralRate.Text, referralRate) Then
            MessageBox.Show("轉介認列業績比率必須為數值")
            Exit Sub
        End If
        If Not Integer.TryParse(txtNewCustomerDays.Text, newCustomerDays) Then
            MessageBox.Show("新客維持天數必須為數值")
            Exit Sub
        End If
        managerBonusRate.perc1 = frequenterWeighRate
        managerBonusRate.perc2 = referralRate
        managerBonusRate.amount = newCustomerDays

        Dim rs = CommFactory.Save經理獎金參數設定(frequenterWeighRate, referralRate, newCustomerDays)
        If rs.IsSuccess Then
            Factory.ShowBalloonTip("儲存變更設定成功")
            btnSaveManagerParam.Enabled = False
        Else
            MessageBox.Show(rs.message, "儲存失敗", MessageBoxButtons.OK)
        End If
    End Sub

    Private Sub txtNewCustomerDays_TextChanged(sender As Object, e As EventArgs) Handles txtNewCustomerDays.TextChanged
        btnSaveManagerParam.Enabled = True
    End Sub

    Private Sub btnRemove外部人員轉介清單_Click(sender As Object, e As EventArgs) Handles btnRemove外部人員轉介清單.Click
        If grdNonemployeeReferral.ActiveRow IsNot Nothing Then
            grdNonemployeeReferral.ActiveRow.Selected = True
            grdNonemployeeReferral.DeleteSelectedRows(False)
        End If
    End Sub

    Private Sub grdNonemployeeReferral_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles grdNonemployeeReferral.BeforeRowsDeleted
        If e.Rows.Count > 0 Then
            Dim dc As ord010_ReferralRate = e.Rows(0).Tag
            dc.RecordState = BaseBeauty.enuRecordState.Deleted

        End If
    End Sub

    Private Sub grdNonemployeeReferral_AfterRowsDeleted(sender As Object, e As EventArgs) Handles grdNonemployeeReferral.AfterRowsDeleted
        LoadNonemployeeReferral()
    End Sub

    Private Sub grdNonemployeeReferral_Paint(sender As Object, e As PaintEventArgs) Handles grdNonemployeeReferral.Paint
        If grdNonemployeeReferral.ActiveRow IsNot Nothing Then
            btnRemove外部人員轉介清單.Enabled = True
        Else
            btnRemove外部人員轉介清單.Enabled = False
        End If
    End Sub

    Private Sub btnAdd外部人員轉介清單_Click(sender As Object, e As EventArgs) Handles btnAdd外部人員轉介清單.Click
        Dim frm As New frm外部人員轉介比率設定()
        frm.ReferralDataSource = NonemployeeReferrals
        If frm.ShowDialog(Me) = DialogResult.OK Then
            LoadNonemployeeReferral()
        End If
    End Sub

    Private Sub grdDoctorBaseCost_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdDoctorBaseCost.AfterCellUpdate
        Dim dc As comm_DoctorBaseCost = e.Cell.Row.Tag
        Select Case e.Cell.Column.Key
            Case "ClinicCost"
                If e.Cell.Value IsNot DBNull.Value Then
                    dc.ClinicCost = e.Cell.Value
                Else
                    dc.ClinicCost = Nothing
                End If

            Case "TravelExpense"
                If e.Cell.Value IsNot DBNull.Value Then
                    dc.TravelExpense = e.Cell.Value
                Else
                    dc.TravelExpense = Nothing
                End If
            Case "OtherExpense"
                If e.Cell.Value IsNot DBNull.Value Then
                    dc.OtherExpense = e.Cell.Value
                Else
                    dc.OtherExpense = Nothing
                End If
            Case "ExpenseShare"
                If e.Cell.Value Is DBNull.Value Then
                    e.Cell.Value = 1
                End If
                dc.ExpenseShare = e.Cell.Value
            Case "IsSurgeryDoctor"
                dc.IsSurgeryDoctor = e.Cell.Value
        End Select
        dc.RecordState = BaseBeauty.enuRecordState.Modified
    End Sub

    Private Sub grdDoctorBaseCost_AfterEnterEditMode(sender As Object, e As EventArgs) Handles grdDoctorBaseCost.AfterEnterEditMode
        If grdDoctorBaseCost.ActiveCell IsNot Nothing Then
            Dim keyName = grdDoctorBaseCost.ActiveCell.Column.Key
            Select Case keyName
                Case "ClinicCost", "TravelExpense", "OtherExpense", "ExpenseShare"
                    grdDoctorBaseCost.ActiveCell.SelectAll()
            End Select
        End If
    End Sub

    Private Sub grdAnesthCost_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdAnesthCost.AfterCellUpdate
        Dim dc As comm_AnesthCost = e.Cell.Row.Tag
        Select Case e.Cell.Column.Key
            Case "DoctorCost"
                dc.DoctorCost = e.Cell.Value
                dc.RecordState = BaseBeauty.enuRecordState.Modified

            Case "NurseCost"
                dc.NurseCost = e.Cell.Value
                dc.RecordState = BaseBeauty.enuRecordState.Modified
        End Select

        If dc.RecordState = BaseBeauty.enuRecordState.Modified Then
            If Not bwUpdateAnesthCost.IsBusy Then
                bwUpdateAnesthCost.RunWorkerAsync(dc)
            End If
        End If
    End Sub

    Private Sub bwUpdateAnesthCost_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdateAnesthCost.DoWork
        Dim dc As comm_AnesthCost = e.Argument
        Dim rs = CommFactory.UpdateAnesthCost(dc)
        e.Result = rs
    End Sub

    Private Sub bwUpdateAnesthCost_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUpdateAnesthCost.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim rs As ReturnStatus = e.Result
                        If Not rs.IsSuccess Then
                            MessageBox.Show(rs.message, "更新錯誤", MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub

    Private Sub btnAnesthCalStatus_Click(sender As Object, e As EventArgs) Handles btnAnesthCalStatus.Click
        If AnesthCalStatus IsNot Nothing Then
            Dim bolStatus = Convert.ToBoolean(AnesthCalStatus.intVal)
            AnesthCalStatus.intVal = Convert.ToInt32(Not bolStatus)

            If Not bwUpdateAnesthCalStatus.IsBusy Then
                bwUpdateAnesthCalStatus.RunWorkerAsync()
            End If
        End If
    End Sub

    Private Sub bwUpdateAnesthCalStatus_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdateAnesthCalStatus.DoWork
        Dim rs = CommFactory.Update麻醉成本計算啟動狀態(AnesthCalStatus)
        e.Result = rs
    End Sub

    Private Sub bwUpdateAnesthCalStatus_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUpdateAnesthCalStatus.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            Dim msg As String = ""
                            If AnesthCalStatus.intVal = 1 Then
                                msg = "麻醉成本計算 [已開啟]"
                            Else
                                msg = "麻醉成本計算 [關閉]"
                            End If
                            ButtonUpdate_AnesthCalStatus()
                            Factory.ShowBalloonTip(msg)
                        End If
                    End Sub)
    End Sub
End Class