Imports BeautyDAL

Public Class frm收貨到期日

    Private _rec_item As rec010_item
    Public Property rec_item() As rec010_item
        Get
            Return _rec_item
        End Get
        Set(ByVal value As rec010_item)
            _rec_item = value
        End Set
    End Property

    Private _expiredlist As List(Of rec010_item_expired)
    Public Property ExpiredList() As List(Of rec010_item_expired)
        Get
            Return _expiredlist
        End Get
        Set(ByVal value As List(Of rec010_item_expired))
            _expiredlist = value
        End Set
    End Property

    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "關閉"
                Me.DialogResult = Windows.Forms.DialogResult.Cancel
            Case "確認變更"
                Dim intQty = rec_item.qty
                Dim pkey = rec_item.pkey
                Dim totalQty = ExpiredList.Where(Function(p) p.RecordState <> BaseBeauty.enuRecordState.Deleted AndAlso p.pkey_rec_item = pkey).ToList.Sum(Function(p) p.qty)
                If totalQty <> intQty Then
                    MessageBox.Show(String.Format("收貨的數量 [{0}] 尚未全部設定有效期", intQty), "警告", MessageBoxButtons.OK)
                    Exit Sub
                End If
                Me.DialogResult = Windows.Forms.DialogResult.OK
        End Select
    End Sub

    Private Sub frm收貨到期日_Load(sender As Object, e As EventArgs) Handles Me.Load
        InitLoad()
    End Sub

    Sub InitLoad()
        lblRecNo.Text = rec_item.rec_no
        lblProdNo.Text = rec_item.prod_no
        lblProdName.Text = rec_item.prod_name
        lblRecQty.Text = rec_item.qty
        LoadExpiredList()
    End Sub

    Sub LoadExpiredList()
        Dim pkey_rec_item = rec_item.pkey
        Dim expired_list = ExpiredList.Where(Function(p) p.RecordState <> BaseBeauty.enuRecordState.Deleted AndAlso p.pkey_rec_item = pkey_rec_item).ToList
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
        Dim totalQty As Integer = rec_item.qty
        Dim expired_list = ExpiredList.Where(Function(p) p.RecordState <> BaseBeauty.enuRecordState.Deleted AndAlso p.pkey_rec_item = rec_item.pkey).ToList
        Dim UsedQty = expired_list.Where(Function(p) p.RecordState <> BaseBeauty.enuRecordState.Deleted).ToList().Sum(Function(p) p.qty)
        Return totalQty - UsedQty
    End Function

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Dim dlg As New frm到期日數量
        dlg.QtyBalance = GetQtyBalance()
        dlg.ExpiredList = ExpiredList.Where(Function(p) p.RecordState <> BaseBeauty.enuRecordState.Deleted AndAlso p.pkey_rec_item = rec_item.pkey).ToList
        If dlg.ShowDialog = Windows.Forms.DialogResult.OK Then
            Dim ret = dlg.RecItemExpired
            ret.pkey_rec_item = rec_item.pkey
            ret.prod_no = rec_item.prod_no
            ret.prod_name = rec_item.prod_name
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
            Dim dc As rec010_item_expired = item.Tag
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
            Dim expiredqty = ExpiredList.Where(Function(p) p.RecordState <> BaseBeauty.enuRecordState.Deleted AndAlso p.pkey_rec_item = rec_item.pkey).ToList.Sum(Function(p) p.qty)
            lblExpiredQty.Text = expiredqty
        End If
    End Sub
End Class