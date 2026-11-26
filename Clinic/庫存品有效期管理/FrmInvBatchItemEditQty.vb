Imports System.ComponentModel

Public Class FrmInvBatchItemEditQty
    Public Property BatchNo As String
    Public Property BatchItem As InvBatchItem
    Public Property BatchItems As List(Of InvBatchItem)
    Public Property NewQty As Integer
    Dim pb As frmLoadingData = My.Forms.frmLoadingData
    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "儲存變更"
                SaveUpdate
            Case "關閉"
                Me.DialogResult = DialogResult.Cancel

        End Select
    End Sub

    Private Sub FrmInvBatch_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtQty.Text = BatchItem.Qty
        txtNewQty.Text = BatchItem.Qty
    End Sub

    Private Sub bwUpdate_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdate.DoWork
        Dim rs = InvFactory.instance.UpdateBatchItemQty(BatchItem, NewQty)
        If rs.IsSuccess Then
            BatchItem.RecordState = BaseBeauty.enuRecordState.None
        End If
        e.Result = rs
    End Sub

    Private Sub bwUpdate_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUpdate.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            Me.DialogResult = DialogResult.OK
                        Else
                            MessageBox.Show(rs.message, "變更失敗", MessageBoxButtons.OK)
                        End If

                    End Sub)
    End Sub

    Sub SaveUpdate()
        If Not Integer.TryParse(txtNewQty.Text, NewQty) Then
            MessageBox.Show("庫存量必須為整數", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        End If
        If BatchItem.Qty = NewQty Then
            MessageBox.Show("庫存量沒有變更", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        End If
        BatchItem.RecordState = BaseBeauty.enuRecordState.Modified
        If Not bwUpdate.IsBusy Then
            pb.ShowLoadingBar("儲存變更中")
            bwUpdate.RunWorkerAsync()
        End If
    End Sub

    Private Sub FrmInvBatchItemEditQty_KeyUp(sender As Object, e As KeyEventArgs) Handles MyBase.KeyUp
        Select Case e.KeyCode
            Case Keys.Enter
                SaveUpdate()
            Case Keys.Escape
                Me.Close()
        End Select
    End Sub
End Class