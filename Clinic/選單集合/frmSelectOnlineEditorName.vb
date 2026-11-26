Imports System.ComponentModel
Imports BeautyBase
Imports BeautyDAL
Imports Infragistics.Win.UltraWinDataSource
Imports Infragistics.Win.UltraWinTree
Namespace Selectors

    Public Class frmSelectOnlineEditorName

        Public Property OnlineEditorNameList As List(Of AppointmentOnlineEditor)

        Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
            Select Case e.Tool.Key

                Case "mnuClose"
                    Me.DialogResult = Windows.Forms.DialogResult.Cancel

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


        Private Sub bwInitLoad_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwInitLoad.DoWork
            OnlineEditorNameList = ScheduleFactory.GetOnlineEditors().Where(Function(p) p.IsDeleted = False).ToList()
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

                                dr.SetCellValue("EmpId", dc.EmpId)
                                dr.SetCellValue("EmpName", dc.EmpName)
                                gr.Update()
                            Next
                        End Sub)
        End Sub



        Public Property ReturnRow As AppointmentOnlineEditor = Nothing
        Private Sub grdEditor_DoubleClickRow(sender As Object, e As DoubleClickRowEventArgs) Handles grdEditor.DoubleClickRow
            If grdEditor.Selected.Rows.Count > 0 Then
                ReturnRow = grdEditor.Selected.Rows(0).Tag
                DialogResult = DialogResult.OK
                Me.Close()
            End If
        End Sub

        Private Sub frmSelectOnlineEditorName_KeyUp(sender As Object, e As KeyEventArgs) Handles Me.KeyUp
            Select Case e.KeyCode
                Case Keys.Escape
                    Me.DialogResult = Windows.Forms.DialogResult.Cancel
            End Select
        End Sub
    End Class
End Namespace