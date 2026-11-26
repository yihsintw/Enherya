Imports BeautyDAL
Imports BeautyBase
Imports Infragistics.Win.UltraWinGrid

Public Class frmEventColorSetting
    Dim lst As List(Of BeautyDAL.sys_color)
    Private Sub frmEventColorSetting_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        lst = ScheduleFactory.GetEventColors()
        UltraDataSource1.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim dr = UltraGrid1.Rows(i)
            dr.Tag = lst(i)
            dr.Cells("function_name").Value = lst(i).function_name
            dr.Cells("event_name").Value = lst(i).item_name
            dr.Cells("event_color").Value = lst(i).event_color
            dr.Update()
        Next
    End Sub

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuClose"
                Me.Close()
            Case "mnuSave"
                UltraGrid1.PerformAction(UltraGridAction.ExitEditMode)
                For Each item As UltraGridRow In UltraGrid1.Rows
                    Dim obj = CType(item.Tag, BeautyDAL.sys_color)
                    'Dim obj As sys_color = lst.Where(Function(p) p.item_name = item.Cells("event_name").Value).FirstOrDefault
                    If obj IsNot Nothing Then
                        obj.event_color = item.Cells("event_color").Value
                        obj.A = obj.event_color.A
                        obj.R = obj.event_color.R
                        obj.G = obj.event_color.G
                        obj.B = obj.event_color.B
                    End If
                Next
                Dim rs = ScheduleFactory.UpdateEventColors(lst)
                If rs.IsSuccess Then
                    Factory.ShowBalloonTip("預約事件顏色設定成功")
                    Me.Close()
                Else
                    Factory.ShowBalloonTip(rs.message, "變更失敗")
                End If
        End Select
    End Sub
End Class