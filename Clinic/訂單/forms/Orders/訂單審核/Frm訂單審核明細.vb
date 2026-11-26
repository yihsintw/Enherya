Imports BeautyBase
Imports BeautyDAL
Public Class Frm訂單審核明細

    Private _ordHeader As ord010
    Public Property ordHeader() As ord010
        Get
            Return _ordHeader
        End Get
        Set(ByVal value As ord010)
            _ordHeader = value
        End Set
    End Property

    Private _orderRealReceiving As Integer
    Public Property orderRealReceiving() As Integer
        Get
            Return _orderRealReceiving
        End Get
        Set(ByVal value As Integer)
            _orderRealReceiving = value
        End Set
    End Property

    Dim pb As frmLoadingData = My.Forms.frmLoadingData

    Private Sub FrmOrderConfirmSheet_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If pb IsNot Nothing Then
            pb.Hide()
            pb.Dispose()
            pb = Nothing
        End If
        If uc IsNot Nothing Then
            uc.FormClosing()
        End If
    End Sub

    Private Sub Frm訂單審核明細_Leave(sender As Object, e As EventArgs) Handles Me.Leave

    End Sub

    WithEvents uc As New uc訂單審核明細
    Private Sub frmConsultSheet_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        LoadInit()
        pnlContent.Controls.Clear()
        uc.ordHeader = ordHeader
        uc.Dock = DockStyle.Top
        pnlContent.Controls.Add(uc)


    End Sub

    Sub LoadPayments()
        
    End Sub

    Sub LoadComm(lst As List(Of ord010_commission))
        
    End Sub

    Sub CalSaleConfig()
        
    End Sub

    Private _commConfigs As List(Of comm_config)
    Public Property commConfigs() As List(Of comm_config)
        Get
            Return _commConfigs
        End Get
        Set(ByVal value As List(Of comm_config))
            _commConfigs = value
        End Set
    End Property

    Sub LoadInit()
        If CurrentUser.instance.LoginInfo.HasPosition("系統管理員") Then
            UltraToolbarsManager1.Tools("重設第一單").SharedProps.Visible = True
        Else
            UltraToolbarsManager1.Tools("重設第一單").SharedProps.Visible = False
        End If
    End Sub

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "重設第一單"
                uc.ResetFirstOrder()
            Case "mnuClose"
                DialogResult = Windows.Forms.DialogResult.Cancel
            Case "mnuSave"
                uc.UpdateData()
        End Select
    End Sub

    Private Sub txtPerc_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub txtPerc_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub txtPerc_Leave(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub cbxCommType_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'Select Case cbxCommType.Value
        '    Case "PERC"
        '        txtPerc.Enabled = True
        '        txtComm.Enabled = False

        '        Dim intPerc As Integer
        '        If Integer.TryParse(txtPerc.Value, intPerc) Then
        '            ordHeader.commission = Math.Round(Convert.ToDouble(ordHeader.payable_amount * intPerc / 100), 0)
        '        End If
        '    Case "FIX"
        '        txtPerc.Enabled = False
        '        txtComm.Enabled = True
        '        If IsNumeric(txtComm.Value) Then
        '            ordHeader.commission = Convert.ToInt32(txtComm.Value)
        '        End If
        'End Select
    End Sub

    Private Sub txtPerc_ValueChanged_1(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'Dim intPerc As Integer
        'If Integer.TryParse(txtPerc.Value, intPerc) Then
        '    If ordHeader IsNot Nothing Then
        '        ordHeader.commission = Math.Round(Convert.ToDouble(ordHeader.payable_amount * intPerc / 100), 0)
        '    End If
        'End If
    End Sub

    'Private Sub txtComm_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
    '    If IsNumeric(txtComm.Value) Then
    '        If ordHeader IsNot Nothing Then
    '            ordHeader.commission = Convert.ToInt32(txtComm.Value)
    '        End If
    '    End If
    'End Sub

    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        
    End Sub

    Private Sub grdResult_AfterCellUpdate(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs)
        
    End Sub

    Private Sub btnRemove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        
    End Sub

    Private Sub grdCash_AfterRowsDeleted(ByVal sender As Object, ByVal e As System.EventArgs)
        
    End Sub


    Private Sub grdResult_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs)
       
    End Sub

    Private Sub grdResult_BeforeRowsDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs)
        e.DisplayPromptMsg = False
        If MessageBox.Show(String.Format("確定移除員工 [{0}]?", e.Rows(0).Cells("emp_name").Value), "移除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
            e.Cancel = True
        End If
    End Sub

    Private Sub txtAfterCalc_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub txtCashBonusPerc_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        
    End Sub

    'Private Sub UltraButton2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
    '    Dim posList() As String = {"醫生", "醫美師", "護士"}
    '    Dim frm As New frmSelectEmp(posList.ToList())
    '    If frm.ShowDialog() = Windows.Forms.DialogResult.OK Then
    '        Dim emp = frm.returnEMP
    '        If grdOperate.Rows.Where(Function(p) p.Cells("emp_id").Value = emp.emp_id).FirstOrDefault IsNot Nothing Then
    '            Factory.ShowBalloonTip(String.Format("員工[{0}]已經存在!!", emp.emp_name), "員工帳號重覆")
    '            Exit Sub
    '        End If
    '        Dim newObj As New ord010_commission
    '        newObj.pkey = Guid.NewGuid
    '        newObj.order_num = ordHeader.order_num
    '        newObj.emp_id = emp.emp_id
    '        newObj.emp_name = emp.emp_name

    '        newObj.create_id = CurrentUser.instance.LoginInfo.emp_id
    '        newObj.create_date = DateTime.Now
    '        newObj.create_name = CurrentUser.instance.LoginInfo.emp_name

    '        newObj.base_bonus = Convert.ToDouble(txtOperateBase.Value)
    '        newObj.bonus_hour = Convert.ToDouble(txtOperateHour.Value)
    '        newObj.bonus_type = "O"

    '        newObj.amount = Convert.ToDouble(lblOperateCalc.Text)

    '        Dim dr = grdOperate.Rows.Band.AddNew
    '        With dr
    '            .Tag = newObj
    '            .Cells("pkey").Value = newObj.pkey
    '            .Cells("order_num").Value = newObj.order_num
    '            .Cells("emp_id").Value = newObj.emp_id
    '            .Cells("emp_name").Value = newObj.emp_name
    '            .Cells("create_id").Value = newObj.create_id
    '            .Cells("create_name").Value = newObj.create_name
    '            .Cells("create_date").Value = newObj.create_date

    '            .Cells("base_bonus").Value = newObj.base_bonus
    '            .Cells("bonus_hour").Value = newObj.bonus_hour
    '            .Cells("amount").Value = newObj.amount
    '        End With
    '        dr.Update()
    '    End If
    'End Sub

    Private Sub grdOperate_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs)
        'If grdOperate.ActiveRow IsNot Nothing Then
        '    btnOperateRemove.Enabled = True
        'Else
        '    btnOperateRemove.Enabled = False
        'End If
    End Sub

    Private Sub btnOperateRemove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'If grdOperate.ActiveRow IsNot Nothing Then
        '    grdOperate.ActiveRow.Delete(False)
        'End If
    End Sub

    Private Sub btnSaleRemove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
      
    End Sub

    Private Sub btnTransferRemove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
       
    End Sub

    Private Sub grdSale_AfterRowsDeleted(ByVal sender As Object, ByVal e As System.EventArgs)
        'Dim emp_count As Integer = grdSale.Rows.Count
        'Dim avgAmount As Integer = 0
        'If emp_count > 0 Then
        '    avgAmount = Math.Round(lblSaleAmount.Tag / emp_count, 0)
        'End If
        'For Each item In grdSale.Rows
        '    Dim obj = CType(item.Tag, ord010_commission)
        '    obj.amount = avgAmount
        '    item.Cells("amount").Value = avgAmount
        '    item.Update()
        'Next

        CalSaleConfig()
    End Sub

    Private Sub grdSale_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs)
        
    End Sub

    Private Sub grdTransfer_AfterRowsDeleted(ByVal sender As Object, ByVal e As System.EventArgs)
        
    End Sub

    Private Sub grdTransfer_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs)
        
    End Sub

    Private Sub btnAddSale_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        
    End Sub

    Private Sub txtTransferPerc1_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim dblPerc1 As Double = 0, dblPerc2 As Double = 0, intTransferCount As Integer = 0, dblTotal As Double = 0
        Dim dblSharedSale As Double = 0

        Select Case intTransferCount
            Case 0
                dblTotal = 0
            Case 1
                dblTotal = Math.Round(dblSharedSale * dblPerc1 / 100, 0)
            Case Else
                dblTotal = Math.Round(dblSharedSale * dblPerc2 / 100, 0)
        End Select
    End Sub

    Private Sub UltraButton6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        
    End Sub

    Private Sub grdTransfer_AfterCellUpdate(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs)
        Select Case e.Cell.Column.Key
            Case "transfer_count"
                'Dim dblPerc1 As Double = 0, dblPerc2 As Double = 0, intTransferCount As Integer = 0, dblTotal As Double = 0
                'Dim dblSharedSale As Double = 0
                ''Double.TryParse(txtTransferPerc1.Value, dblPerc1)
                ''Double.TryParse(txtTransferPerc2.Value, dblPerc2)

                'Integer.TryParse(e.Cell.Value, intTransferCount)

                'Double.TryParse(txtAfterCalc.Value, dblSharedSale)

                'Select Case intTransferCount
                '    Case 0
                '        dblTotal = 0
                '    Case 1
                '        dblTotal = Math.Round(dblSharedSale * dblPerc1 / 100, 0)
                '    Case Else
                '        dblTotal = Math.Round(dblSharedSale * dblPerc2 / 100, 0)
                'End Select
                'e.Cell.Row.Cells("amount").Value = dblTotal
        End Select
    End Sub

    Private Sub grdOperate_BeforeRowsDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs)
        e.DisplayPromptMsg = False
        If MessageBox.Show(String.Format("確定移除員工 [{0}]?", e.Rows(0).Cells("emp_name").Value), "移除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
            e.Cancel = True
        End If
    End Sub

    Private Sub grdTransfer_BeforeRowsDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs)
        e.DisplayPromptMsg = False
        If MessageBox.Show(String.Format("確定移除員工 [{0}]?", e.Rows(0).Cells("emp_name").Value), "移除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
            e.Cancel = True
        End If
    End Sub

    Private Sub grdSale_BeforeRowsDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs)
        e.DisplayPromptMsg = False
        If MessageBox.Show(String.Format("確定移除員工 [{0}]?", e.Rows(0).Cells("emp_name").Value), "移除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
            e.Cancel = True
        End If
    End Sub

    Private Sub UltraCalcManager1_FormatValue(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinCalcManager.FormatValueEventArgs) Handles UltraCalcManager1.FormatValue
       
    End Sub

    Private Sub grdCash_InitializeRow(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.InitializeRowEventArgs)

    End Sub

    Private Sub grdOperate1_InitializeRow(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.InitializeRowEventArgs)
        Select Case e.Row.Band.Key
            Case "ordItems"
                If e.Row.Cells("log_type").Value IsNot DBNull.Value Then
                    Dim log_type As String = e.Row.Cells("log_type").Value
                    Select Case log_type
                        Case "L"
                            e.Row.Cells("slog_type").Value = "電射"
                        Case "N"
                            e.Row.Cells("slog_type").Value = "針理療"
                        Case "M"
                            e.Row.Cells("slog_type").Value = "微整"
                        Case "D"
                            e.Row.Cells("slog_type").Value = "溶脂"
                        Case "O"
                            e.Row.Cells("slog_type").Value = "手術"
                    End Select
                End If

        End Select

    End Sub

    Private Sub grdOperate1_ClickCellButton(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs)
        Select Case e.Cell.Row.Band.Key
            Case "ordItems"
                Select Case e.Cell.Column.Key
                    Case "btnAdd"
                        Dim item_pkey As Guid = e.Cell.Row.Cells("pkey").Value
                        Dim frm As New frmOperateConfig
                        frm.ordHeader = ordHeader
                        Dim ord_pkey As Guid = e.Cell.Row.Cells("ord_pkey").Value
                        frm.item_pkey = item_pkey
                        frm.heal_detail_no = e.Cell.Row.Cells("heal_detail_no").Value
                        If frm.DialogResult = Windows.Forms.DialogResult.OK Then

                        End If
                    Case "btnRemove"
                End Select
        End Select
    End Sub

    Private Sub grdOperate1_DoubleClickRow(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs)
        If e.Row.ParentRow Is Nothing Then
            e.Row.Expanded = Not e.Row.Expanded
        End If
    End Sub

    Private Sub btnForceClosed_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        
    End Sub

    Private Sub grdTsfCalList_BeforeRowsDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs)
        e.DisplayPromptMsg = False
        e.Cancel = True
    End Sub

    Private Sub grdPayments_BeforeRowsDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs)
        e.DisplayPromptMsg = False
        e.Cancel = True
    End Sub

    Private Sub pnlTransferBonus_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs)

    End Sub

    Private Sub grdSale_InitializeLayout(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.InitializeLayoutEventArgs)

    End Sub

    Private Sub grdTransfer_InitializeLayout(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.InitializeLayoutEventArgs)

    End Sub

    Private Sub grdTsfCalList_InitializeLayout(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.InitializeLayoutEventArgs)

    End Sub

    Private Sub Panel13_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs)

    End Sub

    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadPayments.DoWork
        Dim order_num As String = ordHeader.order_num
        orderPayments = OrderFactory.GetPaymentByOrderNum(order_num)


        '

    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadPayments.RunWorkerCompleted
        BeginInvoke(New MethodInvoker(Sub()
                                          LoadPayments()
                                          CheckRunStatus()
                                      End Sub))
    End Sub

    Private Sub bwLoadCommConfig_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadCommConfig.DoWork
        commConfigs = CommFactory.GetCommConfigs()
    End Sub

    Private Sub bwLoadCommConfig_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadCommConfig.RunWorkerCompleted
        BeginInvoke(New MethodInvoker(Sub()
                                          'LoadCommConfig()
                                          CheckRunStatus()
                                      End Sub))
    End Sub

    Private Sub bwLoadComm_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadComm.DoWork
        Dim order_no As String = ordHeader.order_num
        e.Result = OrderFactory.GetOrd010Commission(order_no)
        '訂單實收金額
        orderRealReceiving = OrderFactory.GetPaymentByOrderNum(order_no).Select(Function(p) p.amount).ToList().Sum()
    End Sub

    Private Sub bwLoadComm_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadComm.RunWorkerCompleted
        BeginInvoke(New MethodInvoker(Sub()
                                          LoadComm(e.Result)
                                          CheckRunStatus()
                                      End Sub))
    End Sub

    Sub CheckRunStatus()
        If Not bwLoadPayments.IsBusy _
            AndAlso Not bwLoadCommConfig.IsBusy _
            AndAlso Not bwLoadComm.IsBusy Then
            pb.Hide()
        End If
    End Sub

    Private Sub bwUpdate_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwUpdate.DoWork
        Dim uc As uc訂單審核明細 = e.Argument
        'e.Result = uc.UpdateData()
    End Sub

    Private Sub bwUpdate_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwUpdate.RunWorkerCompleted
        If InvokeRequired Then
            BeginInvoke(Sub()
                            UpdateBackToMain(e.Result)
                        End Sub)
        Else
            UpdateBackToMain(e.Result)
        End If
    End Sub

    Sub UpdateBackToMain(rs As ReturnStatus)
        pb.Hide()
        If rs.IsSuccess Then
            Factory.ShowBalloonTip("更新成成")
            Me.DialogResult = Windows.Forms.DialogResult.OK
            Me.Close()
        Else
            MessageBox.Show(rs.message, "更新失敗", MessageBoxButtons.OK)
        End If
    End Sub

    Private Sub uc_OnUpdateDataCompleted(rs As ReturnStatus) Handles uc.OnUpdateDataCompleted
        If InvokeRequired Then
            BeginInvoke(Sub()
                            UpdateDataBackToMain(rs)
                        End Sub)
        Else
            UpdateDataBackToMain(rs)
        End If
    End Sub

    Sub UpdateDataBackToMain(rs As ReturnStatus)
        If rs.IsSuccess Then
            Factory.ShowBalloonTip("更新成成")
            Me.DialogResult = Windows.Forms.DialogResult.OK
            Me.Close()
        Else
            MessageBox.Show(rs.message, "更新失敗", MessageBoxButtons.OK)
        End If
    End Sub
End Class