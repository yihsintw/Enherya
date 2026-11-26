Imports BeautyDAL

Public Class frm調貨單有效日期

    Private _coord_item As inv_coord_sheet_item
    Public Property coord_item() As inv_coord_sheet_item
        Get
            Return _coord_item
        End Get
        Set(ByVal value As inv_coord_sheet_item)
            _coord_item = value
        End Set
    End Property

    Private _expiredlist As List(Of inv_coord_expired)
    Public Property ExpiredList() As List(Of inv_coord_expired)
        Get
            Return _expiredlist
        End Get
        Set(ByVal value As List(Of inv_coord_expired))
            _expiredlist = value
        End Set
    End Property

    Dim pb As frmLoadingData = My.Forms.frmLoadingData
    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "關閉"
                Me.DialogResult = Windows.Forms.DialogResult.Cancel
            Case "確認變更"
                Dim intQty = coord_item.qty
                Dim pkey = coord_item.pkey
                Dim totalQty = ExpiredList.Where(Function(p) p.RecordState <> BaseBeauty.enuRecordState.Deleted).ToList.Sum(Function(p) p.qty)
                If totalQty <> intQty Then
                    MessageBox.Show(String.Format("收貨的數量 [{0}] 尚未全部設定有效期", intQty), "警告", MessageBoxButtons.OK)
                    Exit Sub
                End If
                If Not bwUpdate.IsBusy Then
                    pb.ShowLoadingBar("儲存變更中...")
                    bwUpdate.RunWorkerAsync()
                End If
        End Select
    End Sub

    Private Sub frm收貨到期日_Load(sender As Object, e As EventArgs) Handles Me.Load
        InitLoad()
    End Sub

    Sub InitLoad()
        lblProdNo.Text = coord_item.prod_no
        lblProdName.Text = coord_item.ProdName
        lblRecQty.Text = coord_item.qty
        LoadExpiredList()
    End Sub

    Sub LoadExpiredList()
        Dim pkey_item = coord_item.pkey
        Dim expired_list = ExpiredList.Where(Function(p) p.RecordState <> BaseBeauty.enuRecordState.Deleted).ToList
        dsExpired.Rows.Clear()
        dsExpired.Rows.SetCount(expired_list.Count)
        For i As Integer = 0 To expired_list.Count - 1
            Dim gr = grdExpired.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = expired_list(i)
            dr.Tag = expired_list(i)
            With expired_list(i)
                dr.SetCellValue("yr", .yr)
                dr.SetCellValue("mon", .mon)
                dr.SetCellValue("qty", .qty)
            End With
            gr.Update()
        Next
    End Sub

    Function GetQtyBalance() As Integer
        Dim totalQty As Integer = coord_item.qty
        Dim expired_list = ExpiredList.Where(Function(p) p.RecordState <> BaseBeauty.enuRecordState.Deleted).ToList
        Dim UsedQty = expired_list.Where(Function(p) p.RecordState <> BaseBeauty.enuRecordState.Deleted).ToList().Sum(Function(p) p.qty)
        Return totalQty - UsedQty
    End Function

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Dim dlg As New frm調貨單有效日期數量
        dlg.QtyBalance = GetQtyBalance()
        dlg.ExpiredList = ExpiredList.Where(Function(p) p.RecordState <> BaseBeauty.enuRecordState.Deleted).ToList
        If dlg.ShowDialog = Windows.Forms.DialogResult.OK Then
            Dim ret = dlg.ItemExpired
            ret.pkey_item = coord_item.pkey
            ret.prod_no = coord_item.prod_no
            ret.prod_name = coord_item.ProdName
            ExpiredList.Add(ret)
            Dim gr = grdExpired.Rows.Band.AddNew
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = ret
            dr.Tag = ret
            dr.SetCellValue("yr", ret.yr)
            dr.SetCellValue("mon", ret.mon)
            dr.SetCellValue("qty", ret.qty)
            gr.Update()
        End If

    End Sub

    Private Sub btnRemove_Click(sender As Object, e As EventArgs) Handles btnRemove.Click
        If grdExpired.ActiveRow IsNot Nothing Then
            grdExpired.ActiveRow.Delete(False)
        End If
    End Sub

    Private Sub grdExpired_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles grdExpired.BeforeRowsDeleted
        For Each item In e.Rows
            Dim dc As inv_coord_expired = item.Tag
            Dim qry = ExpiredList.Where(Function(p) p.pkey = dc.pkey).FirstOrDefault
            If qry IsNot Nothing Then
                qry.RecordState = BaseBeauty.enuRecordState.Deleted
            End If
        Next
    End Sub

    Private Sub grdExpired_Paint(sender As Object, e As PaintEventArgs) Handles grdExpired.Paint
        If grdExpired.ActiveRow IsNot Nothing Then
            btnRemove.Enabled = True
        Else
            btnRemove.Enabled = False
        End If
        If ExpiredList IsNot Nothing Then
            Dim expiredqty = ExpiredList.Where(Function(p) p.RecordState <> BaseBeauty.enuRecordState.Deleted).ToList.Sum(Function(p) p.qty)
            lblExpiredQty.Text = expiredqty
        End If
    End Sub

    Private Sub bwUpdate_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwUpdate.DoWork
        e.Result = InvFactory.instance.UpdateCoordExpiredList(ExpiredList)
    End Sub

    Private Sub bwUpdate_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwUpdate.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            Me.DialogResult = Windows.Forms.DialogResult.OK
                        Else
                            MessageBox.Show(rs.message, "更新失敗", MessageBoxButtons.OK)
                        End If

                    End Sub)
    End Sub
End Class