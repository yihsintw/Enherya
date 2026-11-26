Imports System.ComponentModel

Public Class FrmInvBatch
    Public Property BatchNo As String
    Public Property NewBatch As InvBatchItem
    Public Property BatchItems As List(Of InvBatchItem)

    Dim pb As frmLoadingData = My.Forms.frmLoadingData
    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "關閉"
                Me.DialogResult = DialogResult.Cancel
            Case "新增"
                SaveUpdate

        End Select
    End Sub

    Private Sub FrmInvBatch_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim svrDate = Factory.ServerDateTime
        BatchNo = NewBatch.BatchNo
        txtBatchNo.Text = BatchNo
        dtpExpDate.Value = svrDate
    End Sub

    Private Sub bwUpdate_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdate.DoWork
        Dim rs = InvFactory.instance.UpdateBatchItem(NewBatch, "新增批號儲存區")
        If rs.IsSuccess Then
            NewBatch.RecordState = BaseBeauty.enuRecordState.None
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
                            MessageBox.Show(rs.message, "儲存失敗", MessageBoxButtons.OK)
                        End If

                    End Sub)
    End Sub

    Sub SaveUpdate()
        BatchNo = Trim(txtBatchNo.Text & "").ToUpper
        If String.IsNullOrEmpty(BatchNo) Then
            MessageBox.Show("批號不得空白", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        ElseIf BatchItems.Where(Function(p) Trim(p.BatchNo & "").ToUpper() = BatchNo).Any Then
            MessageBox.Show("批號己經存在", "系統警告", MessageBoxButtons.OK)
            Exit Sub
        End If

        If dtpExpDate.Value Is Nothing Then
            MessageBox.Show("必須填入有效期", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        ElseIf dtpExpDate.Value < DateTime.Today Then
            MessageBox.Show("有效期不得早於今天", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        End If

        Dim intQty As Integer
        If Not Integer.TryParse(txtQty.Text, intQty) Then
            MessageBox.Show("庫存量必須為整數", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        End If
        NewBatch.BatchNo = BatchNo
        NewBatch.ExpirationDate = dtpExpDate.Value
        Dim srvDate = Factory.ServerDateTime
        NewBatch.CreateDate = srvDate
        NewBatch.Qty = intQty
        NewBatch.RecordState = BaseBeauty.enuRecordState.Inserted

        If Not bwUpdate.IsBusy Then
            pb.ShowLoadingBar("新增批號儲存中")
            bwUpdate.RunWorkerAsync()
        End If
    End Sub

    Private Sub FrmInvBatch_KeyUp(sender As Object, e As KeyEventArgs) Handles MyBase.KeyUp
        Select Case e.KeyCode
            Case Keys.Enter
                SaveUpdate()
            Case Keys.Escape
                Me.Close()
        End Select
    End Sub
End Class