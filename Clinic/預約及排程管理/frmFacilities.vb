Imports BeautyBase
Imports BeautyDAL

Public Class frmFacilities
    Dim lst As List(Of facility)
    Private Sub frmFacilities_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        LoadInit()
    End Sub

    Sub LoadInit()
        lst = ScheduleFactory.GetFacilities()

        UltraDataSource1.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim dr = UltraGrid1.Rows(i)
            dr.Tag = lst(i)
            dr.Cells("facility_id").Value = lst(i).facility_id
            dr.Cells("facility_name").Value = lst(i).facility_name
            dr.Cells("description").Value = lst(i).description
            dr.Update()
        Next
    End Sub

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuClose"
                Me.Close()
            Case "mnuSave"
                UltraGrid1.PerformAction(Infragistics.Win.UltraWinGrid.UltraGridAction.ExitEditMode)
                For Each item In UltraGrid1.Rows
                    If String.IsNullOrEmpty(Trim(item.Cells("facility_name").Value & "")) Then
                        MessageBox.Show("設備名稱不可空白", "系統警告", MessageBoxButtons.OK)
                        Exit Sub
                    End If
                    CType(item.Tag, facility).facility_name = item.Cells("facility_name").Value & ""
                    CType(item.Tag, facility).description = item.Cells("description").Value & ""
                Next
                Dim rs = ScheduleFactory.UpdateFacilities(lst)
                If rs.IsSuccess Then
                    Factory.ShowBalloonTip("設備更新成功")
                    Me.Close()
                Else
                    Factory.ShowBalloonTip(rs.message, "設備更新失敗")
                End If
            Case "mnuAdd"
                Dim newObj = New facility
                newObj.RecordState = BaseBeauty.enuRecordState.Inserted
                lst.Add(newObj)
                Dim dr = UltraGrid1.Rows.Band.AddNew()
                dr.Tag = newObj
                dr.Cells("facility_id").Value = newObj.facility_id
                dr.Cells("facility_name").Activated = True
                UltraGrid1.PerformAction(Infragistics.Win.UltraWinGrid.UltraGridAction.EnterEditMode)
            Case "mnuDelete"
                If UltraGrid1.ActiveRow IsNot Nothing Then
                    If MessageBox.Show(String.Format("確定移除此設備[{0}]", UltraGrid1.ActiveRow.Cells("facility_name").Value), "移除確認", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
                        Exit Sub
                    End If
                    CType(UltraGrid1.ActiveRow.Tag, facility).RecordState = BaseBeauty.enuRecordState.Deleted
                    UltraGrid1.ActiveRow.Delete(False)
                End If
        End Select
    End Sub
End Class