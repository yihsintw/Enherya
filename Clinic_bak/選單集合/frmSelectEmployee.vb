Imports BeautyBase
Imports BeautyDAL
Imports Infragistics.Win.UltraWinGrid

Public Class frmSelectEmployee
    Const app_code As String = "PosSet"


    Private _returnEmployee As empp010
    Public Property returnEmployee() As empp010
        Get
            Return _returnEmployee
        End Get
        Set(ByVal value As empp010)
            _returnEmployee = value
        End Set
    End Property

    Private Sub frmPosition_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        InitValue()
    End Sub

    Sub InitValue()
        Dim qry = Emp.GetAllEmployees()
        cbxEmpID.DataSource = qry
        cbxEmpID.DisplayMember = "emp_id"
        cbxEmpID.ValueMember = "emp_id"

        cbxEmpName.DataSource = qry
        cbxEmpName.DisplayMember = "emp_name"
        cbxEmpName.ValueMember = "emp_id"

    End Sub

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuClose"
                Me.Close()
            Case "mnuAdd"
                If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_insert, True) Then
                    Exit Sub
                End If

                grdEmp.Rows.Band.AddNew()
            Case "mnuUpdate"
                If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_modify, True) Then
                    Exit Sub
                End If

                Dim newObj As sec_Position
                Dim posList As New List(Of sec_Position)
                grdEmp.UpdateData()
                For Each item As UltraGridRow In grdEmp.Rows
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

                If grdEmp.ActiveRow IsNot Nothing Then
                    If grdEmp.ActiveRow.GetCellValue("position").ToString().Contains("系統管理") Then
                        MessageBox.Show("無法移除 [系統管理員]", "系統警告")
                        Exit Sub
                    ElseIf MessageBox.Show(String.Format("確定移除職稱 [{0}]?", grdEmp.ActiveRow.GetCellValue("position")), "", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
                        Exit Sub
                    End If

                    grdEmp.ActiveRow.Cells("is_deleted").Value = True
                    grdEmp.ActiveRow.Hidden = True
                    CType(grdEmp.ActiveRow.Tag, sec_Position).is_deleted = True
                End If
        End Select
    End Sub

    Private Sub UltraGrid1_BeforeRowsDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs) Handles grdEmp.BeforeRowsDeleted
        e.DisplayPromptMsg = False
        e.Cancel = True
    End Sub

    Private Sub UltraGrid1_BeforeRowUpdate(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CancelableRowEventArgs) Handles grdEmp.BeforeRowUpdate
        If String.IsNullOrEmpty(e.Row.Cells("position").Text) Then
            e.Row.CancelUpdate()
        End If
    End Sub

    Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click

    End Sub

    Private Sub cbxEmpID_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxEmpID.SelectionChangeCommitted
        Dim emp_id = cbxEmpID.Value
        cbxEmpName.Value = emp_id
    End Sub

    Private Sub cbxEmpName_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxEmpName.SelectionChangeCommitted
        Dim emp_id = cbxEmpID.Value
        cbxEmpID.Value = emp_id
    End Sub
End Class