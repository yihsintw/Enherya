Imports System.ComponentModel
Imports BeautyBase
Imports BeautyDAL
Imports Infragistics.Win.UltraWinDataSource
Imports Infragistics.Win.UltraWinTree

Public Class frmOnlineEditorName

    Public Property OnlineEditorNameList As List(Of AppointmentOnlineEditor)

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "連結員工帳號"
                Dim frm As New Selectors.EmployeeSelectWithPosition()
                If frm.ShowDialog() = DialogResult.OK Then
                    Dim sels = frm.returnRows
                    If sels.Count > 0 Then
                        Dim dc As AppointmentOnlineEditor = grdEditor.ActiveRow.Tag
                        Dim dr As UltraDataRow = grdEditor.ActiveRow.ListObject()
                        dc.EmpId = sels(0).emp_id
                        dc.EmpName = sels(0).emp_name
                        If dc.record_state = enuRecordState.None Then
                            dc.record_state = enuRecordState.Modified
                        End If
                        dr.SetCellValue("EmpId", dc.EmpId)
                        dr.SetCellValue("EmpName", dc.EmpName)
                        grdEditor.ActiveRow.Update()
                        UltraToolbarsManager1.Tools("mnuSave").SharedProps.Enabled = True
                    End If
                End If
            Case "移除連結員工帳號"
                Dim dc As AppointmentOnlineEditor = grdEditor.ActiveRow.Tag
                Dim dr As UltraDataRow = grdEditor.ActiveRow.ListObject()
                dc.EmpId = Nothing
                dc.EmpName = Nothing
                dc.record_state = enuRecordState.Modified
                dr.SetCellValue("EmpId", Nothing)
                dr.SetCellValue("EmpName", Nothing)
                grdEditor.ActiveRow.Update()
                UltraToolbarsManager1.Tools("mnuSave").SharedProps.Enabled = True
            Case "mnuClose"
                Me.DialogResult = Windows.Forms.DialogResult.Cancel
            Case "mnuSave"
                grdEditor.PerformAction(UltraGridAction.ExitEditMode)

                For Each item As UltraDataRow In dsEditor.Rows
                    If String.IsNullOrEmpty(item.GetCellValue("EditorName") & "") Then
                        MessageBox.Show("小編姓名不可空白", "系統警告")
                        Exit Sub
                    End If

                    If String.IsNullOrEmpty(item.GetCellValue("EmpID") & "") Then
                        MessageBox.Show("連結員工帳號不可空白", "系統警告")
                        Exit Sub
                    End If
                Next
                If Not bwUpdate.IsBusy Then
                    pb.ShowLoadingBar("儲存中...")
                    bwUpdate.RunWorkerAsync()
                End If
            Case "mnuAdd"
                Dim newEditor As New AppointmentOnlineEditor
                newEditor.Pkey = Guid.NewGuid
                newEditor.IsDeleted = False
                newEditor.record_state = enuRecordState.Inserted
                OnlineEditorNameList.Add(newEditor)

                Dim dr As UltraDataRow = dsEditor.Rows.Insert(0)
                dr.Tag = newEditor
                'Dim gr = grdEditor.Rows.Band.AddNew()
                'Dim dr As UltraDataRow = gr.ListObject
                'dr.Tag = newEditor
                Dim gr = grdEditor.Rows.FirstOrDefault(Function(r) r.ListObject Is dr)
                gr.Tag = newEditor

                dr.SetCellValue("EditorName", newEditor.EditorName)
                dr.SetCellValue("IsDeleted", newEditor.IsDeleted)
                gr.Update()
                grdEditor.ActiveRowScrollRegion.FirstRow = gr

                gr.Cells("EditorName").Activated = True
                grdEditor.PerformAction(UltraGridAction.EnterEditMode)
            Case "刪除"
                If grdEditor.Selected.Rows.Count > 0 Then
                    grdEditor.Selected.Rows(0).Delete(False)
                End If
        End Select
    End Sub
    Dim pb As frmLoadingData = My.Forms.frmLoadingData
    Private Sub frmProdCategory_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        UltraToolbarsManager1.Tools("mnuSave").SharedProps.Enabled = False
        If Not bwInitLoad.IsBusy Then
            pb.ShowLoadingBar()
            bwInitLoad.RunWorkerAsync()
        End If
    End Sub


    Private Sub UltraDataSource1_CellDataUpdated(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinDataSource.CellDataUpdatedEventArgs) Handles dsEditor.CellDataUpdated

    End Sub

    Private Sub UltraGrid1_BeforeRowsDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs) Handles grdEditor.BeforeRowsDeleted
        If e.Rows.Count > 0 Then
            Dim dc As AppointmentOnlineEditor = e.Rows(0).Tag
            If MessageBox.Show(String.Format("確定刪除小編[{0}]", dc.EditorName), "刪除警告", MessageBoxButtons.YesNo) = DialogResult.No Then
                e.Cancel = True
            Else
                dc.record_state = enuRecordState.Deleted
            End If
        End If

    End Sub

    Private Sub UltraGrid1_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdEditor.AfterSelectChange
        If grdEditor.Selected.Rows.Count > 0 Then
            UltraToolbarsManager1.Tools("mnuDelete").SharedProps.Enabled = True
        Else
            UltraToolbarsManager1.Tools("mnuDelete").SharedProps.Enabled = False
        End If

    End Sub

    Private Sub UltraDataSource1_RowDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinDataSource.RowDeletedEventArgs) Handles dsEditor.RowDeleted

    End Sub

    Private Sub bwInitLoad_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwInitLoad.DoWork
        OnlineEditorNameList = ScheduleFactory.GetOnlineEditors()
        For Each item In OnlineEditorNameList
            item.record_state = enuRecordState.None
        Next
    End Sub

    Private Sub bwInitLoad_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwInitLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        dsEditor.Rows.Clear()
                        dsEditor.Rows.SetCount(OnlineEditorNameList.Count)
                        For i As Integer = 0 To OnlineEditorNameList.Count - 1
                            Dim gr = grdEditor.Rows(i)
                            Dim dr As UltraDataRow = gr.ListObject
                            Dim dc As AppointmentOnlineEditor = OnlineEditorNameList(i)
                            gr.Tag = dc
                            dr.Tag = dc
                            dr.SetCellValue("EditorName", dc.EditorName)
                            dr.SetCellValue("IsDeleted", dc.IsDeleted)

                            dr.SetCellValue("EmpId", dc.EmpId)
                            dr.SetCellValue("EmpName", dc.EmpName)
                            gr.Update()
                        Next
                    End Sub)
    End Sub

    Private Sub grdEditor_AfterCellUpdate(sender As Object, e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdEditor.AfterCellUpdate
        Dim dc As AppointmentOnlineEditor = e.Cell.Row.Tag
        Select Case e.Cell.Column.Key
            Case "EditorName"
                dc.EditorName = e.Cell.Value
            Case "IsDeleted"
                dc.IsDeleted = e.Cell.Value
        End Select

        If dc.record_state = enuRecordState.None Then
            dc.record_state = enuRecordState.Modified
        End If

        UltraToolbarsManager1.Tools("mnuSave").SharedProps.Enabled = True
    End Sub

    Private Sub grdEditor_ClickCell(sender As Object, e As ClickCellEventArgs) Handles grdEditor.ClickCell

    End Sub

    Private Sub grdEditor_CellChange(sender As Object, e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdEditor.CellChange
        Select Case e.Cell.Column.Key
            Case "IsDeleted"
                grdEditor.PerformAction(UltraGridAction.ExitEditMode)
        End Select
    End Sub

    Private Sub bwUpdate_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdate.DoWork
        Dim rs = ScheduleFactory.UpdateOnlineEditors(OnlineEditorNameList)
        e.Result = rs
    End Sub

    Private Sub bwUpdate_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUpdate.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            Factory.ShowBalloonTip("成功儲存變更")
                            Me.DialogResult = DialogResult.OK
                        Else
                            MessageBox.Show(rs.message, "儲存失敗", MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub

    Private Sub grdEditor_Paint(sender As Object, e As PaintEventArgs) Handles grdEditor.Paint
        If grdEditor.Selected.Rows.Count > 0 Then
            UltraToolbarsManager1.Tools("刪除").SharedProps.Enabled = True
        Else
            UltraToolbarsManager1.Tools("刪除").SharedProps.Enabled = False
        End If

        If grdEditor.ActiveRow IsNot Nothing Then
            Dim dc As AppointmentOnlineEditor = grdEditor.ActiveRow.Tag
            If Not String.IsNullOrEmpty(dc.EmpId) Then
                UltraToolbarsManager1.Tools("連結員工帳號").SharedProps.Enabled = False
                UltraToolbarsManager1.Tools("移除連結員工帳號").SharedProps.Enabled = True
            Else
                UltraToolbarsManager1.Tools("連結員工帳號").SharedProps.Enabled = True
                UltraToolbarsManager1.Tools("移除連結員工帳號").SharedProps.Enabled = False
            End If

        Else
            UltraToolbarsManager1.Tools("連結員工帳號").SharedProps.Enabled = False
            UltraToolbarsManager1.Tools("移除連結員工帳號").SharedProps.Enabled = False

            UltraToolbarsManager1.Tools("連結小編帳號").SharedProps.Enabled = False
            UltraToolbarsManager1.Tools("移除小編帳號").SharedProps.Enabled = False
        End If
    End Sub

    Private Sub grdEditor_AfterRowsDeleted(sender As Object, e As EventArgs) Handles grdEditor.AfterRowsDeleted
        UltraToolbarsManager1.Tools("mnuSave").SharedProps.Enabled = True
    End Sub

    Private Sub grdEditor_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles grdEditor.InitializeLayout

    End Sub
End Class