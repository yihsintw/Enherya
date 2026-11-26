Imports BeautyBase
Imports BeautyDAL
Imports Infragistics.Win.UltraWinDataSource
Imports Infragistics.Win.UltraWinTree

Public Class frmVolumelUnit

    Private _unitObj As List(Of sys_volume_unit)
    Public Property UnitObj() As List(Of sys_volume_unit)
        Get
            Return _unitObj
        End Get
        Set(ByVal value As List(Of sys_volume_unit))
            _unitObj = value
        End Set
    End Property

    Dim pb As frmLoadingData = My.Forms.frmLoadingData
    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuClose"
                Me.DialogResult = Windows.Forms.DialogResult.Cancel
            Case "mnuSave"
                UltraGrid1.PerformAction(UltraGridAction.ExitEditMode)

                For Each item As UltraDataRow In UltraDataSource1.Rows
                    If String.IsNullOrEmpty(item.GetCellValue("unit") & "") Then
                        MessageBox.Show("單位名稱不可空白", "系統警告")
                        Exit Sub
                    End If
                Next
                If Not bwUpdate.IsBusy Then
                    pb.ShowLoadingBar(LangTo("變更儲存中"))
                    bwUpdate.RunWorkerAsync()
                End If
            Case "mnuAdd"
                Dim uobj As New sys_volume_unit
                uobj.pkey_unit = Guid.NewGuid
                uobj.deleted = False
                UnitObj.Add(uobj)
                Dim gr = UltraGrid1.Rows.Band.AddNew()
                Dim dr As UltraDataRow = gr.ListObject ' UltraDataSource1.Rows.Add()
                dr.SetCellValue("pkey_unit", uobj.pkey_unit)
                dr.SetCellValue("deleted", uobj.deleted)
                dr.Tag = uobj
                gr.Tag = uobj
                gr.Cells("unit").Activated = True
                UltraGrid1.PerformAction(UltraGridAction.EnterEditMode)
                'UltraGrid1.Rows(0).Cells("unit").Activation = Infragistics.Win.UltraWinGrid.Activation.AllowEdit
            Case "mnuDelete"
                If UltraGrid1.ActiveRow IsNot Nothing Then
                    UltraGrid1.ActiveRow.Delete()
                End If
        End Select
    End Sub

    Private Sub frmVolumelUnit_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        pb.Hide()
        bwLoad = Nothing
        bwUpdate = Nothing
    End Sub

    Private Sub frmProdCategory_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If Not bwLoad.IsBusy Then
            pb.ShowLoadingBar()
            bwLoad.RunWorkerAsync()
        End If
        
    End Sub


    Private Sub UltraDataSource1_CellDataUpdated(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinDataSource.CellDataUpdatedEventArgs) Handles UltraDataSource1.CellDataUpdated
        CType(e.Row.Tag, sys_volume_unit).unit = e.Row.GetCellValue("unit")
    End Sub

    Private Sub UltraGrid1_BeforeRowsDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs) Handles UltraGrid1.BeforeRowsDeleted
        e.DisplayPromptMsg = False
        If e.Rows.Count > 0 Then
            If MessageBox.Show(String.Format("確定刪除此項目[{0}]", e.Rows(0).GetCellValue("unit")), "刪除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
                e.Cancel = True
            End If
        End If
    End Sub

    Private Sub UltraGrid1_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles UltraGrid1.AfterSelectChange
        If UltraGrid1.Selected.Rows.Count > 0 Then
            UltraToolbarsManager1.Tools("mnuDelete").SharedProps.Enabled = True
        Else
            UltraToolbarsManager1.Tools("mnuDelete").SharedProps.Enabled = False
        End If

    End Sub

    Private Sub UltraDataSource1_RowDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinDataSource.RowDeletedEventArgs) Handles UltraDataSource1.RowDeleted
        e.Row.SetCellValue("deleted", True)
        CType(e.Row.Tag, sys_volume_unit).deleted = True
    End Sub

    Private Sub UltraGrid1_Paint(sender As Object, e As PaintEventArgs) Handles UltraGrid1.Paint
        If UltraGrid1.ActiveRow IsNot Nothing Then
            UltraToolbarsManager1.Tools("mnuDelete").SharedProps.Enabled = True
        Else
            UltraToolbarsManager1.Tools("mnuDelete").SharedProps.Enabled = False
        End If
    End Sub

    Private Sub bwUpdate_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwUpdate.DoWork
        Dim rs = OrderFactory.UpdateVolumeUnit(UnitObj)
        e.Result = rs

    End Sub

    Private Sub bwUpdate_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwUpdate.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            Me.DialogResult = Windows.Forms.DialogResult.OK
                        Else
                            MessageBox.Show(LangTo(rs.message), LangTo("儲存失敗"), MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub

    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        UnitObj = OrderFactory.GetVolumeUnit
        
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        UltraDataSource1.Rows.SetCount(UnitObj.Count)
                        For i As Integer = 0 To UnitObj.Count - 1
                            UltraDataSource1.Rows(i).Tag = UnitObj(i)
                            UltraDataSource1.Rows(i).SetCellValue("pkey_unit", UnitObj(i).pkey_unit)
                            UltraDataSource1.Rows(i).SetCellValue("unit", UnitObj(i).unit)
                            UltraGrid1.Rows(i).Cells("unit").Activation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
                        Next
                    End Sub)
    End Sub
End Class