Imports System.ComponentModel

Public Class FrmInvBatchItemMoveSlot
    Public Property BatchNo As String
    Public Property BatchItem As InvBatchItem
    Public Property BatchItems As List(Of InvBatchItem)
    Public Property NewQty As Integer
    Dim pb As frmLoadingData = My.Forms.frmLoadingData
    Public NewExpDate As DateTime? = Nothing
    Public NewBatchNo As String = ""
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
        'dtpExpDate.Value = BatchItem.ExpirationDate
        'dtpNewExpDate.Value = BatchItem.ExpirationDate
        txtNewBatchNo.Text = BatchItem.BatchNo
    End Sub

    Private Sub bwUpdate_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdate.DoWork
        Dim rs = InvFactory.instance.UpdateBatchItemBatchNo(BatchItem, NewBatchNo)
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

    Private Sub bwValidate_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwValidate.DoWork
        ' Dim retVal = InvFactory.instance.GetBatchItem(BatchItem.ProdNo, NewBatchNo)
        Dim retVal = InvFactory.instance.GetBatchItem(NewBatchNo)
        e.Result = retVal
    End Sub

    Public MergeBatchNo As Boolean = False
    Private Sub bwValidate_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwValidate.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As InvBatchItem = e.Result
                        If rs IsNot Nothing Then
                            Dim newExpirationDate = rs.ExpirationDate.Date
                            Dim currentExpirationDate = BatchItem.ExpirationDate.Date
                            Dim currentQty = BatchItem.Qty
                            Dim currentProdNo = Trim(BatchItem.ProdNo & "").ToUpper()
                            Dim newProdNo = Trim(rs.ProdNo & "").ToUpper()
                            If newProdNo <> currentProdNo Then
                                MessageBox.Show(String.Format("要變動到的目的地批號 - {0} 己經存在", NewBatchNo) & vbCrLf & vbCrLf &
                                               String.Format("目的地產品編號 - {0}" & vbCrLf &
                                               "不同於目前產品編號 - {1}", newProdNo, currentProdNo) & vbCrLf & vbCrLf &
                                               String.Format("不允許移動到此批號 - {0}", NewBatchNo), "系統警告", MessageBoxButtons.OK)
                                Exit Sub
                            End If
                            If newExpirationDate <> currentExpirationDate Then
                                MessageBox.Show(String.Format("要變動到的目的地批號 - {0} 己經存在", NewBatchNo) & vbCrLf & vbCrLf &
                                                String.Format("目的地到期日 - {0}" & vbCrLf &
                                                "不同於目前批號到期日 - {1}", newExpirationDate.ToString("yyyy年MM月dd日"), currentExpirationDate.ToString("yyyy年MM月dd日")) & vbCrLf & vbCrLf &
                                                String.Format("不允許移動到此批號 - {0}", NewBatchNo), "系統警告", MessageBoxButtons.OK)
                                Exit Sub
                            End If
                            Dim msg As String = String.Format("要變動到的目的地批號 - {0} 己經存在", NewBatchNo) & vbCrLf & vbCrLf &
                            "要繼續執行" & vbCrLf &
                            String.Format("並合併目前數量", currentQty) & vbCrLf &
                            "到目的地批號儲存區?"

                            If MessageBox.Show(msg, "系統警告", MessageBoxButtons.YesNo) = DialogResult.Yes Then
                                BatchItem.RecordState = BaseBeauty.enuRecordState.Modified
                                MergeBatchNo = True
                                If Not bwUpdate.IsBusy Then
                                    pb.ShowLoadingBar("儲存變更中")
                                    bwUpdate.RunWorkerAsync()
                                End If
                            End If
                        Else
                            BatchItem.RecordState = BaseBeauty.enuRecordState.Modified
                            If Not bwUpdate.IsBusy Then
                                pb.ShowLoadingBar("儲存變更中")
                                bwUpdate.RunWorkerAsync()
                            End If
                        End If
                    End Sub)
    End Sub

    Sub SaveUpdate()
        NewBatchNo = (txtNewBatchNo.Text & "").ToUpper()
        Dim currentBatchNo As String = txtBatchNo.Text & ""
        If String.IsNullOrEmpty(NewBatchNo) Then
            MessageBox.Show("新批號不得空白", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        ElseIf currentBatchNo.ToUpper() = NewBatchNo.ToUpper() Then
            MessageBox.Show("批號未變更", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        End If
        If Not bwValidate.IsBusy Then
            MergeBatchNo = False
            pb.ShowLoadingBar("驗證批號")
            bwValidate.RunWorkerAsync()
        End If
    End Sub
    Private Sub FrmInvBatchItemMoveSlot_KeyUp(sender As Object, e As KeyEventArgs) Handles MyBase.KeyUp
        Select Case e.KeyCode
            Case Keys.Enter
                SaveUpdate()
            Case Keys.Escape
                Me.Close()
        End Select
    End Sub
End Class