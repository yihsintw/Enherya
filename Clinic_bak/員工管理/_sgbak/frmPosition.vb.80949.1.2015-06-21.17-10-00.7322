Imports BeautyBase
Imports BeautyDAL
Imports Infragistics.Win.UltraWinGrid

Public Class frmPosition
    Const app_code As String = "PosSet"

    Private Sub frmPosition_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        InitValue()
    End Sub

    Sub InitValue()
        Dim qry = Factory.GetPositions
        UltraDataSource1.Rows.SetCount(qry.Count)
        For i As Integer = 0 To qry.Count - 1
            With UltraGrid1.Rows(i)
                .Tag = qry(i)
                .Cells("position_id").Value = qry(i).position_id
                .Cells("position").Value = qry(i).position
                .Cells("is_deleted").Value = qry(i).is_deleted
                If qry(i).position.Contains("系統管理") Then
                    .Activation = Activation.NoEdit
                End If
            End With
        Next

    End Sub

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuClose"
                Me.Close()
            Case "mnuAdd"
                If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_insert, True) Then
                    Exit Sub
                End If

                UltraGrid1.Rows.Band.AddNew()
            Case "mnuUpdate"
                If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_modify, True) Then
                    Exit Sub
                End If

                Dim newObj As sec_Position
                Dim posList As New List(Of sec_Position)
                UltraGrid1.UpdateData()
                For Each item As UltraGridRow In UltraGrid1.Rows
                    newObj = New sec_Position
                    If item.Cells("position").Value IsNot DBNull.Value Then
                        newObj.position = item.Cells("position").Value & ""
                    End If
                    If item.Cells("position_id").Value IsNot DBNull.Value Then
                        newObj.position_id = item.Cells("position_id").Value
                    End If
                    If item.Cells("is_deleted").Value Is DBNull.Value Then
                        newObj.is_deleted = False
                    Else
                        newObj.is_deleted = item.Cells("is_deleted").Value
                    End If

                    posList.Add(newObj)
                Next

                Dim rs = Factory.UpdatePosition(posList)
                If rs.IsSuccess Then
                    Factory.ShowBalloonTip("更新成功 !")
                    DialogResult = Windows.Forms.DialogResult.OK
                Else
                    Factory.ShowBalloonTip(rs.message, "更新失敗")
                End If
            Case "mnuDelete"
                If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_delete, True) Then
                    Exit Sub
                End If

                If UltraGrid1.ActiveRow IsNot Nothing Then
                    If UltraGrid1.ActiveRow.GetCellValue("position").ToString().Contains("系統管理") Then
                        MessageBox.Show("無法移除 [系統管理員]", "系統警告")
                        Exit Sub
                    ElseIf MessageBox.Show(String.Format("確定移除職稱 [{0}]?", UltraGrid1.ActiveRow.GetCellValue("position")), "", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
                        Exit Sub
                    End If

                    UltraGrid1.ActiveRow.Cells("is_deleted").Value = True
                    UltraGrid1.ActiveRow.Hidden = True
                    CType(UltraGrid1.ActiveRow.Tag, sec_Position).is_deleted = True
                End If
        End Select
    End Sub

    Private Sub UltraGrid1_BeforeRowsDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs) Handles UltraGrid1.BeforeRowsDeleted
        e.DisplayPromptMsg = False
        e.Cancel = True
    End Sub

    Private Sub UltraGrid1_BeforeRowUpdate(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CancelableRowEventArgs) Handles UltraGrid1.BeforeRowUpdate
        If String.IsNullOrEmpty(e.Row.Cells("position").Text) Then
            e.Row.CancelUpdate()
        End If
    End Sub
End Class