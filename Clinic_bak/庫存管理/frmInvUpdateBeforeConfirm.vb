Imports BeautyBase
Imports BeautyDAL

Public Class frmInvUpdateBeforeConfirm
    Private _audit_date As Date
    Public Property AuditDate() As Date
        Get
            Return _audit_date
        End Get
        Set(ByVal value As Date)
            _audit_date = value
        End Set
    End Property
    Private _Yr As Integer
    Public Property Yr() As Integer
        Get
            Return _Yr
        End Get
        Set(ByVal value As Integer)
            _Yr = value
        End Set
    End Property
    Private _Mon As Integer
    Public Property Mon() As Integer
        Get
            Return _Mon
        End Get
        Set(ByVal value As Integer)
            _Mon = value
        End Set
    End Property


    Private _InvList As List(Of BeautyDAL.sp_get_inv_updatelistResult)
    Public Property InvList() As List(Of BeautyDAL.sp_get_inv_updatelistResult)
        Get
            Return _InvList
        End Get
        Set(ByVal value As List(Of BeautyDAL.sp_get_inv_updatelistResult))
            _InvList = value
        End Set
    End Property

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        AuditDate = Nothing
        Me.DialogResult = Windows.Forms.DialogResult.Cancel
    End Sub

    Private Sub btnContinue_Click(sender As Object, e As EventArgs) Handles btnContinue.Click
        AuditDate = dtpAuditDate.Value
        MessageBox.Show("確認後, 將無法再修改庫存數據", "系統提示", MessageBoxButtons.OK)
        pb.ShowProgressBar()
        bwUpdate.RunWorkerAsync()
    End Sub

    Private Sub frmInvUpdateBeforeConfirm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dtpAuditDate.Value = DateTime.Today
    End Sub

    Private Sub bwUpdate_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwUpdate.DoWork
        e.Result = InvFactory.UpdateInvClosedRealQty(yr, mon, InvList, AuditDate)
    End Sub

    Private Sub bwUpdate_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwUpdate.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.HideProgressBar()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            Factory.ShowBalloonTip("盤點更新成功")
                            Me.DialogResult = Windows.Forms.DialogResult.OK
                        Else
                            Factory.ShowBalloonTip(rs.message, "盤點更新失敗")
                        End If
                    End Sub)
    End Sub
End Class