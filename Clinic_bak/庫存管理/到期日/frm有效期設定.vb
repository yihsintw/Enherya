Public Class frm有效期設定
    Private prod As sp_get_inv_list_v1Result
    Public Property ProdInst() As sp_get_inv_list_v1Result
        Get
            Return prod
        End Get
        Set(ByVal value As sp_get_inv_list_v1Result)
            prod = value
        End Set
    End Property
    Private _YrMon As String
    Public ReadOnly Property YrMon() As String
        Get
            Return String.Format("{0}{1}", YrProperty, MonProperty.ToString().PadLeft(2, "0"))
        End Get
    End Property
    Private _YrProperty As Integer
    Public Property YrProperty() As Integer
        Get
            Return _YrProperty
        End Get
        Set(ByVal value As Integer)
            _YrProperty = value
        End Set
    End Property
    Private _MonProperty As Integer
    Public Property MonProperty() As Integer
        Get
            Return _MonProperty
        End Get
        Set(ByVal value As Integer)
            _MonProperty = value
        End Set
    End Property
    Private _closed_date As inv_closed_date
    Public Property InvClosedDate() As inv_closed_date
        Get
            Return _closed_date
        End Get
        Set(ByVal value As inv_closed_date)
            _closed_date = value
        End Set
    End Property

    Sub New(yr As Integer, mon As Integer, prod As sp_get_inv_list_v1Result, closed_date As inv_closed_date)
        InitializeComponent()

        YrProperty = yr
        MonProperty = mon
        ProdInst = prod
        Me.InvClosedDate = closed_date
    End Sub

    Dim pb As frmLoadingData = My.Forms.frmLoadingData

    Private Sub frm有效期設定_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        bwLoadExpList = Nothing
        bwLogs = Nothing
        bwUpdate = Nothing
    End Sub
    Private Sub frm有效期設定_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitLoad()

        If Not bwLoadExpList.IsBusy Then
            pb.ShowLoadingBar()
            bwLoadExpList.RunWorkerAsync()
        End If
    End Sub

    Sub LoadLogs()
        If Not bwLogs.IsBusy Then
            bwLogs.RunWorkerAsync()
        End If
    End Sub

    Sub InitLoad()
        LoadLogs()
        With ProdInst
            lblProdNo.Text = ProdInst.prod_no
            lblProdName.Text = .prod_name
            If InvClosedDate IsNot Nothing AndAlso InvClosedDate.audit_date.HasValue Then
                lblEOM.Text = .real_stock.Value
                lblEOM.Tag = .real_stock.Value
            Else
                lblEOM.Text = .qty_instock.Value
                lblEOM.Tag = .qty_instock.Value
            End If
            lblYrMon.Text = String.Format("{0}年{1}月", YrProperty, MonProperty)
            If ProdInst.qty_closed.HasValue Then
                lblBOM.Text = ProdInst.qty_closed.Value
            Else
                lblBOM.Text = 0
            End If
            If Not ProdInst.qty_add.HasValue Then
                ProdInst.qty_add = 0
            End If
            lblQtyAdd.Text = ProdInst.qty_add
            If Not ProdInst.qty_remove.HasValue Then
                ProdInst.qty_remove = 0
            End If
            lblQtyRemove.Text = ProdInst.qty_remove
        End With


    End Sub

    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "儲存"
                grdExp.PerformAction(UltraGridAction.ExitEditMode)

                If Not bwUpdate.IsBusy Then
                    pb.ShowLoadingBar("儲存中 ...")
                    bwUpdate.RunWorkerAsync()
                End If
            Case "關閉"
                Me.DialogResult = Windows.Forms.DialogResult.Cancel
        End Select
    End Sub

    Private Sub bwLoadExpList_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadExpList.DoWork
        ExpList = InvFactory.instance.GetExpList(YrProperty, MonProperty, ProdInst.prod_no)
        e.Result = ExpList
    End Sub

    Private _ExpList As List(Of inv_expired)
    Public Property ExpList() As List(Of inv_expired)
        Get
            Return _ExpList
        End Get
        Set(ByVal value As List(Of inv_expired))
            _ExpList = value
        End Set
    End Property

    Private Sub bwLoadExpList_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadExpList.RunWorkerCompleted
        Me.BeginInvoke(Sub()
                           pb.Hide()
                           LoadCurrentExp()
                       End Sub)
    End Sub

    Sub LoadCurrentExp()
        dsCurrentExp.Rows.Clear()
        dsCurrentExp.Rows.SetCount(ExpList.Count)
        For i As Integer = 0 To ExpList.Count - 1
            Dim gr = grdExp.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = ExpList(i)
            dr.Tag = ExpList(i)
            dr.SetCellValue("exp_month", String.Format("{0}年{1}月", ExpList(i).exp_yr, ExpList(i).exp_mon.ToString().PadLeft(2, "0")))
            dr.SetCellValue("qty", ExpList(i).qty)
            Dim expDate As Date = (New Date(ExpList(i).exp_yr, ExpList(i).exp_mon, 1)).AddMonths(1).AddDays(-1)
            Dim mns As Integer = GetExpiredMonths(ExpList(i).exp_yr, ExpList(i).exp_mon)
            dr.SetCellValue("month", mns)
            gr.Update()

        Next
    End Sub

    Function GetExpiredMonths(yr As Integer, mon As Integer) As Integer
        Dim expDate As Date = New Date(yr, mon, 1).AddMonths(1).AddDays(-1)
        Dim days As Integer = expDate.Subtract(Date.Now).Days
        Return Math.Ceiling(days / 30)
    End Function

    Private Sub grdExp_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdExp.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "qty"
                Dim dc As inv_expired = e.Cell.Row.Tag
                dc.qty = e.Cell.Value
                If dc.record_state <> enuRecordState.Inserted Then
                    dc.record_state = enuRecordState.Modified
                End If
        End Select
    End Sub

    Private Sub grdExp_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles grdExp.BeforeRowsDeleted
        Dim dc As inv_expired = e.Rows(0).Tag
        Dim YrMon As String = String.Format("{01}年{1}月, 數量:{2}", dc.exp_yr, dc.exp_mon.ToString().PadLeft(2, "0"), dc.qty)
        If MessageBox.Show(String.Format("確定移除有效期項目 [{0}]?", YrMon), "移除警告", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes Then
            dc.record_state = enuRecordState.Deleted
        Else
            e.Cancel = True
        End If
    End Sub

    Private Sub grdExp_Paint(sender As Object, e As PaintEventArgs) Handles grdExp.Paint
        If grdExp.ActiveRow IsNot Nothing Then
            btnRemove.Enabled = True
        Else
            btnRemove.Enabled = False
        End If
        If ExpList IsNot Nothing Then
            Dim total_list = ExpList.Where(Function(p) p.record_state <> enuRecordState.Deleted).Sum(Function(p) p.qty)
            lblListedQty.Text = total_list
            Dim eom As Integer = lblEOM.Text
            Dim intBalance As Integer = eom - total_list
            lblUnlistedQty.Text = intBalance
            If intBalance < 0 Then
                lblUnlistedQty.Appearance.ForeColor = Color.Red
            Else
                lblUnlistedQty.Appearance.ForeColor = Color.Black
            End If
        End If
    End Sub

    Function GetQtyBalance() As Integer
        Dim totalQty As Integer = lblEOM.Text
        Dim expired_list = ExpList.Where(Function(p) p.record_state <> enuRecordState.Deleted).ToList
        Dim UsedQty = expired_list.Sum(Function(p) p.qty)
        Return totalQty - UsedQty
    End Function

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Dim dlg As New frm有效日期數量
        Dim intBalance = GetQtyBalance()
        If intBalance < 0 Then
            intBalance = 0
        End If
        If intBalance = 0 Then
            MessageBox.Show("無剩餘[未列數量]可供設定", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        End If
        dlg.QtyBalance = intBalance
        dlg.ExpiredList = ExpList.Where(Function(p) p.record_state <> enuRecordState.Deleted).ToList
        If dlg.ShowDialog = Windows.Forms.DialogResult.OK Then
            Dim ret = dlg.ItemExpired
            ret.yr = YrProperty
            ret.mon = MonProperty
            ret.prod_no = ProdInst.prod_no
            ret.prod_name = ProdInst.prod_name
            ret.record_state = enuRecordState.Inserted
            ExpList.Add(ret)
            Dim gr = grdExp.Rows.Band.AddNew
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = ret
            dr.Tag = ret
            dr.SetCellValue("exp_month", String.Format("{0}年{1}月", ret.exp_yr, ret.exp_mon.ToString().PadLeft(2, "0")))
            Dim mns As Integer = GetExpiredMonths(ret.exp_yr, ret.exp_mon)
            dr.SetCellValue("month", mns)
            dr.SetCellValue("qty", ret.qty)
            gr.Update()
        End If
    End Sub

    Private Sub btnRemove_Click(sender As Object, e As EventArgs) Handles btnRemove.Click
        If grdExp.ActiveRow IsNot Nothing Then
            grdExp.ActiveRow.Delete(False)
        End If
    End Sub

    Private Sub grdExp_BeforeCellUpdate(sender As Object, e As BeforeCellUpdateEventArgs) Handles grdExp.BeforeCellUpdate
        Select Case e.Cell.Column.Key
            Case "qty"
                Dim new_value As Integer = e.NewValue
                Dim dc As inv_expired = e.Cell.Row.Tag
                Dim exp_yr = dc.exp_yr
                Dim exp_mon = dc.exp_mon
                Dim total_qty = ExpList.Where(Function(p) p.record_state <> enuRecordState.Deleted AndAlso p IsNot dc).Sum(Function(p) p.qty)
                Dim eom As Integer = lblEOM.Text
                If total_qty + new_value > eom Then
                    MessageBox.Show("已超過目前庫存數量", "警告", MessageBoxButtons.OK)
                    e.Cancel = True
                End If


        End Select
    End Sub

    Private Sub grdExp_AfterEnterEditMode(sender As Object, e As EventArgs) Handles grdExp.AfterEnterEditMode
        If grdExp.ActiveCell IsNot Nothing Then
            Select Case grdExp.ActiveCell.Column.Key
                Case "qty"
                    grdExp.ActiveCell.SelectAll()
            End Select
        End If
    End Sub

    Private Sub grdExp_KeyDown(sender As Object, e As KeyEventArgs) Handles grdExp.KeyDown
        Select Case e.KeyCode
            Case Keys.Enter
                grdExp.PerformAction(UltraGridAction.ExitEditMode)
        End Select
    End Sub

    Private Sub bwUpdate_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwUpdate.DoWork
        For Each item In ExpList
            item.comment = "調整"
        Next
        Dim rs = InvFactory.instance.UpdateInvExpired(ExpList)
        e.Result = rs
    End Sub

    Private Sub bwUpdate_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwUpdate.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            Factory.ShowBalloonTip("儲存完成")
                            Me.DialogResult = Windows.Forms.DialogResult.OK
                        Else
                            MessageBox.Show(rs.message, "儲存失敗", MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub

    Function GetMinItem() As inv_expired
        Dim ret = ExpList.Where(Function(p) p.record_state <> enuRecordState.Deleted).OrderBy(Function(p) p.exp_mon).OrderBy(Function(p) p.exp_yr).ToList().FirstOrDefault
        Return ret
    End Function

    Private _ExpLogs As List(Of inv_expired_log)
    Public Property ExpLogs() As List(Of inv_expired_log)
        Get
            Return _ExpLogs
        End Get
        Set(ByVal value As List(Of inv_expired_log))
            _ExpLogs = value
        End Set
    End Property

    Private Sub bwLogs_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLogs.DoWork
        ExpLogs = InvFactory.instance.GetInvExpiredLogs(YrProperty, MonProperty, ProdInst.prod_no)
        e.Result = ExpLogs
    End Sub

    Private Sub bwLogs_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLogs.RunWorkerCompleted
        BeginInvoke(Sub()
                        dsLog.Rows.Clear()
                        dsLog.Rows.SetCount(ExpLogs.Count)
                        For i As Integer = 0 To ExpLogs.Count - 1
                            Dim gr = grdLogs.Rows(i)
                            Dim dr As UltraDataRow = gr.ListObject
                            gr.Tag = ExpLogs(i)
                            dr.Tag = ExpLogs(i)

                            With dr
                                Dim exp_month As String = String.Format("{0}年{1}月", ExpLogs(i).exp_yr, ExpLogs(i).exp_mon.ToString().PadLeft(2, "0"))
                                .SetCellValue("exp_month", exp_month)
                                .SetCellValue("qty", ExpLogs(i).qty)
                                Dim status As String = ""
                                Select Case ExpLogs(i).status
                                    Case "A"
                                        status = "新增"
                                    Case "R"
                                        status = "移除"
                                End Select
                                .SetCellValue("status", status)
                                .SetCellValue("comment", ExpLogs(i).comment)
                                .SetCellValue("create_user", ExpLogs(i).create_user)
                                .SetCellValue("create_date", ExpLogs(i).create_date.ToString("yyyy/MM/dd hh:mm:ss tt"))
                            End With
                            gr.Update()
                        Next
                    End Sub)
    End Sub
End Class