Imports Infragistics.Win.UltraWinGrid
'Imports Infragistics.saleConfigs
Imports BeautyDAL
Imports BeautyBase
Imports Infragistics.Win

Public Class frmBonusConfig

    Private _saleConfigs As List(Of comm_sale_config)
    Public Property saleConfigs() As List(Of comm_sale_config)
        Get
            Return _saleConfigs
        End Get
        Set(ByVal value As List(Of comm_sale_config))
            _saleConfigs = value
        End Set
    End Property

    Private _cashConfig As comm_config
    Public Property cashConfig() As comm_config
        Get
            Return _cashConfig
        End Get
        Set(ByVal value As comm_config)
            _cashConfig = value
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

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuClose"
                Me.Close() 'Me.DialogResult = Windows.Forms.DialogResult.OK
            Case "mnuSave"
                'operateConfigs 
                grdLog.PerformAction(UltraGridAction.ExitEditMode)
                grdHealItem.PerformAction(UltraGridAction.ExitEditMode)
                grdTSF_HealItem.PerformAction(UltraGridAction.ExitEditMode)
                grdSaleConfig.PerformAction(UltraGridAction.ExitEditMode)
                Dim rs = CommFactory.UpdateCommConfig(cashConfig)
                If rs.IsSuccess Then
                    rs = CommFactory.UpdateOperateConfigs(operateConfigs)
                    If rs.IsSuccess Then
                        rs = CommFactory.UpdateHealItems(healItems)
                        If rs.IsSuccess Then
                            rs = CommFactory.UpdateSaleConfigs(saleConfigs)
                            If rs.IsSuccess Then
                                BeautyBase.Factory.ShowBalloonTip("儲存成功")
                                Me.Close() 'Me.DialogResult = Windows.Forms.DialogResult.OK
                            Else
                                Factory.ShowBalloonTip(rs.message, "更新失敗")
                            End If
                        Else
                            Factory.ShowBalloonTip(rs.message, "更新失敗")
                        End If
                    Else
                        Factory.ShowBalloonTip(rs.message, "更新失敗")
                    End If
                Else
                    Factory.ShowBalloonTip(rs.message, "更新失敗")
                End If

        End Select
    End Sub

    Function UpdateConfigs() As ReturnStatus
        Dim rs As ReturnStatus
        rs = CommFactory.UpdateCommConfig(cashConfig)
        If rs.IsSuccess Then
            rs = CommFactory.UpdateCommConfig(saleConfig)
            If rs.IsSuccess Then
                rs = CommFactory.UpdateCommConfig(transferConfig)
                If rs.IsSuccess Then
                    operateConfigs.Clear()
                    'Dim newObj As comm_operate_config
                    'For Each dr In grdOperate.Rows
                    '    newObj = New comm_operate_config
                    '    operateConfigs.Add(newObj)
                    '    newObj.pkey = dr.Cells("pkey").Value
                    '    newObj.position_id = dr.Cells("position_id").Value
                    '    newObj.position = dr.Cells("position").Value
                    '    newObj.amount = dr.Cells("amount").Value
                    'Next

                    'rs = CommFactory.UpdateCommOperateConfig(operateConfigs)
                End If
            End If
        End If
        Return rs
    End Function

    Private Sub frmBonusMaintain_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        InitLoad()
        LoadCalcList()
        LoadCommConfig()
        LoadHealInfo()
        LoadOperateConfigs()
        LoadSaleConfigs()
    End Sub

    Sub LoadSaleConfigs()
        saleConfigs = CommFactory.GetCommSaleConfigs
    End Sub

    Sub LoadHealInfo()
        Dim MasterList = Treatment.instance.GetHealMasters()
        dsHealMaster.Rows.SetCount(MasterList.Count)
        For i As Integer = 0 To MasterList.Count - 1
            With grdHealMaster.Rows(i)
                .Tag = MasterList(i)
                .Cells("heal_no").Value = MasterList(i).heal_no
                .Cells("item_name").Value = MasterList(i).full_name
                .Update()
            End With


        Next
    End Sub

    Sub LoadOperateConfigs()
        operateConfigs = CommFactory.GetOperateConfigs
        healItems = Treatment.instance.GetHealItems()
    End Sub

    Sub LoadCommConfig()
        Dim lst = CommFactory.GetCommConfigs
        cashConfig = lst.Where(Function(p) p.comm_type = "C").FirstOrDefault
        If cashConfig Is Nothing Then
            cashConfig = New comm_config
            cashConfig.pkey = Guid.NewGuid
            cashConfig.perc1 = 0.3
            cashConfig.comm_type = "C"
        End If
        txtCashPerc.DataBindings.Add("text", cashConfig, "perc1", True, DataSourceUpdateMode.OnPropertyChanged, 0.3)

        transferConfig = lst.Where(Function(p) p.comm_type = "T").FirstOrDefault
        If transferConfig Is Nothing Then
            transferConfig = New comm_config
            transferConfig.pkey = Guid.NewGuid
            transferConfig.perc1 = 0.2
            transferConfig.perc2 = 0.1
            transferConfig.comm_type = "T"
        End If
        'txtTransferPerc1.DataBindings.Add("text", transferConfig, "perc1", True, DataSourceUpdateMode.OnPropertyChanged, 0.2)
        'txtTransferPerc2.DataBindings.Add("text", transferConfig, "perc2", True, DataSourceUpdateMode.OnPropertyChanged, 0.1)

        saleConfig = lst.Where(Function(p) p.comm_type = "S").FirstOrDefault
        If saleConfig Is Nothing Then
            saleConfig = New comm_config
            saleConfig.pkey = Guid.NewGuid
            saleConfig.perc1 = 0.5
            saleConfig.comm_type = "S"
        End If

        'txtSalePerc.DataBindings.Add("text", saleConfig, "perc1", True, DataSourceUpdateMode.OnPropertyChanged, 0.5)

        'Dim operateList = CommFactory.GetCommOperateConfig()
        'operateConfigs = operateList.ToList()
        'dsOperate.Rows.SetCount(operateConfigs.Count)
        'For i As Integer = 0 To operateConfigs.Count - 1
        '    With grdOperate.Rows(i)
        '        .Tag = operateConfigs(i)
        '        .Cells("pkey").Value = operateConfigs(i).pkey
        '        .Cells("position").Value = operateConfigs(i).position
        '        .Cells("position_id").Value = operateConfigs(i).position_id
        '        .Cells("amount").Value = operateConfigs(i).amount
        '        .Cells("perc").Value = operateConfigs(i).perc
        '        .Cells("emp_id").Value = operateConfigs(i).emp_id
        '        .Cells("emp_name").Value = operateConfigs(i).emp_name

        '        .Update()
        '    End With
        'Next
    End Sub

    Sub LoadCalcList()
        calcLst = BeautyBase.CommFactory.GetComm_Calcs()
    End Sub

    Sub InitLoad()
        calcLst = New List(Of BeautyDAL.comm_calc)
        Dim plst() As String = {"經理", "諮詢師", "醫美師"}
        Dim posLst = BeautyBase.Emp.GetAllPositions(plst.ToList())
        dsPosition.Rows.SetCount(posLst.Count)
        'For i As Integer = 0 To posLst.Count - 1
        '    grdPosition.Rows(i).Tag = posLst(i)
        '    With grdPosition.Rows(i)
        '        .Cells("position_id").Value = posLst(i).position_id
        '        .Cells("position").Value = posLst(i).position
        '        .Update()
        '    End With
        'Next

        plst = New String() {"護士", "醫生", "醫美師"}
        posLst = BeautyBase.Emp.GetAllPositions(plst.ToList())
        dsPosList.Rows.SetCount(posLst.Count)
        For i As Integer = 0 To posLst.Count - 1
            Dim dr = grdOperatePosition.Rows(i)
            With posLst(i)
                dr.Tag = posLst(i)
                dr.Cells("position").Value = .position
                dr.Cells("position_id").Value = .position_id
                dr.Update()
            End With
        Next

        Dim lst As New List(Of BeautyDAL.LookupString)
        lst.Add(New BeautyDAL.LookupString() With {.code = 1, .descr = "類型 1(累進)"})
        lst.Add(New BeautyDAL.LookupString() With {.code = 2, .descr = "類型 2(一般)"})
        'cbxCType.DataSource = lst
        'cbxCType.DisplayMember = "descr"
        'cbxCType.ValueMember = "code"
        'cbxCType.Value = 1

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
                Dim qry = (From emp In operateConfigs Where emp.position_id = pos_id Select emp.emp_id, emp.emp_name).Distinct().ToList()
                dsEmpList.Rows.SetCount(qry.Count)
                For i As Integer = 0 To qry.Count - 1
                    Dim dr = grdEmp.Rows(i)
                    dr.Tag = qry(i)
                    dr.Cells("emp_id").Value = qry(i).emp_id
                    dr.Cells("emp_name").Value = qry(i).emp_name
                    dr.Update()
                Next
            End If

            If pos_name = "醫生" Then
                pnlEmp.Visible = True
                dsLog.Rows.SetCount(0)
                If grdLog.Rows.Band.Columns.Count > 0 Then
                    grdLog.Rows.Band.Columns("perc").Hidden = False
                    grdLog.Rows.Band.Columns("amount").Hidden = True
                End If
            Else
                pnlEmp.Visible = False

                If grdLog.Rows.Band.Columns.Count > 0 Then
                    grdLog.Rows.Band.Columns("perc").Hidden = True
                    grdLog.Rows.Band.Columns("amount").Hidden = False
                End If

                If operateConfigs IsNot Nothing Then
                    Dim qryLog = operateConfigs.Where(Function(p) p.position_id = pos_id).ToList()
                    If grdLog.DataSource IsNot Nothing Then
                        dsLog.Rows.SetCount(qryLog.Count)
                        For i As Integer = 0 To qryLog.Count - 1
                            Dim dr = grdLog.Rows(i)
                            dr.Tag = qryLog(i)
                            With qryLog(i)
                                dr.Cells("pkey").Value = .pkey
                                dr.Cells("position_id").Value = .position_id
                                dr.Cells("log_type").Value = .log_type
                                dr.Cells("log_type_name").Value = .log_type_name
                                dr.Cells("emp_id").Value = .emp_id
                                dr.Cells("amount").Value = .amount
                                dr.Cells("perc").Value = .perc
                            End With
                            dr.Update()
                        Next
                    End If
                End If
            End If
        End If
    End Sub

    Private Sub grdEmp_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdEmp.AfterSelectChange
        Dim pos_id As Integer
        Dim strEmp_id As String = ""
        If grdEmp.ActiveRow IsNot Nothing Then
            strEmp_id = grdEmp.ActiveRow.Cells("emp_id").Value
        End If
        If grdOperatePosition.ActiveRow IsNot Nothing Then
            pos_id = grdOperatePosition.ActiveRow.Cells("position_id").Value
        End If
        If Not String.IsNullOrEmpty(strEmp_id) Then
            Dim lst = operateConfigs.Where(Function(p) p.position_id = pos_id AndAlso p.emp_id = strEmp_id).ToList()
            dsLog.Rows.SetCount(lst.Count)
            For i As Integer = 0 To lst.Count - 1
                Dim dr = grdLog.Rows(i)
                dr.Tag = lst(i)
                With dr
                    .Cells("pkey").Value = lst(i).pkey
                    dr.Cells("position_id").Value = lst(i).position_id
                    dr.Cells("log_type").Value = lst(i).log_type
                    dr.Cells("log_type_name").Value = lst(i).log_type_name
                    dr.Cells("emp_id").Value = lst(i).emp_id
                    dr.Cells("amount").Value = lst(i).amount
                    dr.Cells("perc").Value = lst(i).perc
                    .Update()
                End With
            Next

        End If

    End Sub

    Private Sub grdLog_AfterCellUpdate(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdLog.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "perc"
                CType(e.Cell.Row.Tag, comm_operate_config).perc = e.Cell.Value
            Case "amount"
                CType(e.Cell.Row.Tag, comm_operate_config).amount = e.Cell.Value
        End Select
    End Sub

    Private Sub grdHealMaster_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdHealMaster.AfterSelectChange
        If grdHealMaster.ActiveRow IsNot Nothing Then
            If healItems Is Nothing Then
                Exit Sub
            End If

            Dim heal_no As String = grdHealMaster.ActiveRow.Cells("heal_no").Value
            Dim lst = healItems.Where(Function(p) p.heal_no = heal_no).ToList() ' Treatment.instance.GetHealItems(heal_no)
            dsHealItem.Rows.SetCount(lst.Count)
            If grdHealItem.DataSource Is Nothing Then
                Exit Sub
            End If

            For i As Integer = 0 To lst.Count - 1
                With grdHealItem.Rows(i)
                    .Tag = lst(i)
                    .Cells("heal_item_no").Value = lst(i).heal_item_no
                    .Cells("item_name").Value = lst(i).full_name
                    .Cells("comm_cost").Value = lst(i).comm_cost
                    .Update()
                End With
            Next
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

            Dim heal_no As String = grdSaleMaster.ActiveRow.Cells("heal_no").Value
            Dim lst = healItems.Where(Function(p) p.heal_no = heal_no).ToList() ' Treatment.instance.GetHealItems(heal_no)
            If grdSaleItems.DataSource Is Nothing Then
                Exit Sub
            End If

            dsSaleHealItem.Rows.Clear()
            dsSaleHealItem.Rows.SetCount(lst.Count)
            For i As Integer = 0 To lst.Count - 1
                With grdSaleItems.Rows(i)
                    .Tag = lst(i)
                    .Cells("heal_item_no").Value = lst(i).heal_item_no
                    .Cells("item_name").Value = lst(i).full_name
                    .Update()
                End With
            Next
            btnAddSale.Enabled = False
            btnRemoveSale.Enabled = False

            dsSaleConfig.Rows.SetCount(0)
        End If
    End Sub

    Private Sub grdSaleItems_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdSaleItems.AfterSelectChange
        If grdSaleItems.ActiveRow IsNot Nothing Then
            Dim strHealItemNo As String = grdSaleItems.ActiveRow.Cells("heal_item_no").Value
            btnAddSale.Enabled = True
            Dim lst = saleConfigs.Where(Function(p) p.heal_item_no = strHealItemNo).ToList
            If grdSaleConfig.DataSource Is Nothing Then
                Exit Sub
            End If
            dsSaleConfig.Rows.Clear()
            dsSaleConfig.Rows.SetCount(lst.Count)
            For i As Integer = 0 To lst.Count - 1
                With grdSaleConfig.Rows(i)
                    .Tag = lst(i)
                    .Cells("pkey").Value = lst(i).pkey
                    .Cells("heal_item_no").Value = lst(i).heal_item_no
                    .Cells("floor_amount").Value = lst(i).floor_amount
                    .Cells("ceil_amount").Value = lst(i).ceil_amount
                    .Cells("perc").Value = lst(i).perc

                    .Update()
                End With
            Next
            btnRemoveSale.Enabled = False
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
        Dim obj As New comm_sale_config
        Dim heal_item_no As String = ""
        If grdSaleItems.ActiveRow Is Nothing Then
            Factory.ShowBalloonTip("請先選取療程細項代碼")
            Exit Sub
        End If
        heal_item_no = grdSaleItems.ActiveRow.Cells("heal_item_no").Value
        obj.heal_item_no = heal_item_no
        obj.floor_amount = 0
        obj.ceil_amount = 0
        obj.perc = 0
        saleConfigs.Add(obj)
        Dim dr = grdSaleConfig.Rows.Band.AddNew
        dr.Tag = obj
        dr.Cells("pkey").Value = obj.pkey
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

    Private Sub grdHealItem_AfterCellUpdate(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdHealItem.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "comm_cost"
                CType(e.Cell.Row.Tag, heal_item).comm_cost = e.Cell.Value
        End Select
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
End Class