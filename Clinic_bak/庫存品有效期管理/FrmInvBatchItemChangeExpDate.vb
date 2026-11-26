Imports System.ComponentModel

Public Class FrmInvBatchItemChangeExpDate
    Public Property BatchNo As String
    Public Property BatchItem As InvBatchItem
    Public Property BatchItems As List(Of InvBatchItem)
    Public Property NewQty As Integer
    Dim pb As frmLoadingData = My.Forms.frmLoadingData
    Public NewExpDate As DateTime? = Nothing
    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick

        Select Case e.Tool.Key
            Case "儲存變更"
                SaveUpdate
            Case "關閉"
                Me.DialogResult = DialogResult.Cancel

        End Select
    End Sub

    Private Sub FrmInvBatch_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtBatchNo.Text = BatchItem.BatchNo
        dtpExpDate.Value = BatchItem.ExpirationDate
        dtpNewExpDate.Value = BatchItem.ExpirationDate
    End Sub

    Private Sub bwUpdate_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdate.DoWork
        Dim rs = InvFactory.instance.UpdateBatchItemExpirationDate(BatchItem, NewExpDate)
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
        NewExpDate = dtpNewExpDate.Value
        If Not NewExpDate.HasValue Then
            MessageBox.Show("有效期不得空白", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        End If
        BatchItem.RecordState = BaseBeauty.enuRecordState.Modified
        If Not bwUpdate.IsBusy Then
            pb.ShowLoadingBar("儲存變更中")
            bwUpdate.RunWorkerAsync()
        End If
    End Sub

    Private Sub FrmInvBatchItemChangeExpDate_KeyUp(sender As Object, e As KeyEventArgs) Handles MyBase.KeyUp
        Select Case e.KeyCode
            Case Keys.Enter
                SaveUpdate()
            Case Keys.Escape
                Me.Close()
        End Select
    End Sub
End Class