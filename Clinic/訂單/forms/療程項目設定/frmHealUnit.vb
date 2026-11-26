Imports System.ComponentModel
Imports BeautyBase
Imports BeautyDAL
Imports Infragistics.Win.UltraWinDataSource
Imports Infragistics.Win.UltraWinTree

Public Class frmHealUnit

    Private _unitObj As List(Of heal_unit)
    Public Property UnitObj() As List(Of heal_unit)
        Get
            Return _unitObj
        End Get
        Set(ByVal value As List(Of heal_unit))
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
                    pb.ShowLoadingBar("儲存變更中...")
                    bwUpdate.RunWorkerAsync()
                End If

            Case "mnuAdd"
                Dim uobj As New heal_unit
                uobj.pkey_unit = Guid.NewGuid
                uobj.deleted = False
                uobj.is_decimal = False

                UnitObj.Add(uobj)
                Dim dr As UltraDataRow = UltraDataSource1.Rows.Add()
                dr.SetCellValue("pkey_unit", uobj.pkey_unit)
                dr.SetCellValue("deleted", uobj.deleted)
                dr.SetCellValue("is_decimal", uobj.is_decimal)

                dr.Tag = uobj
                'UltraGrid1.Rows(0).Cells("unit").Activation = Infragistics.Win.UltraWinGrid.Activation.AllowEdit
            Case "mnuDelete"
                If UltraGrid1.Selected.Rows.Count > 0 Then
                    UltraGrid1.Selected.Rows(0).Delete()
                End If
        End Select
    End Sub

    Private Sub frmProdCategory_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If Not bwInitLoad.IsBusy Then
            pb.ShowLoadingBar("載入中")
            bwInitLoad.RunWorkerAsync()
        End If
    End Sub


    Private Sub UltraDataSource1_CellDataUpdated(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinDataSource.CellDataUpdatedEventArgs) Handles UltraDataSource1.CellDataUpdated
        Select Case e.Column.Key
            Case "unit"
                CType(e.Row.Tag, heal_unit).unit = e.Row.GetCellValue("unit")
            Case "is_decimal"
                CType(e.Row.Tag, heal_unit).is_decimal = e.Row.GetCellValue("is_decimal")
        End Select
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
        CType(e.Row.Tag, heal_unit).deleted = True
        UltraToolbarsManager1.Tools("mnuSave").SharedProps.Enabled = True
    End Sub

    Private Sub bwUpdate_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdate.DoWork
        Dim rs = OrderFactory.UpdateHealUnit(UnitObj)
        e.Result = rs
    End Sub

    Private Sub bwUpdate_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUpdate.RunWorkerCompleted
        Me.BeginInvoke(Sub()
                           pb.Hide()
                           Dim rs As ReturnStatus = e.Result
                           If rs.IsSuccess Then
                               Me.DialogResult = Windows.Forms.DialogResult.OK
                           Else
                               MessageBox.Show(rs.message)
                           End If
                       End Sub)
    End Sub

    Private Sub frmHealUnit_KeyUp(sender As Object, e As KeyEventArgs) Handles MyBase.KeyUp
        Select Case e.KeyCode
            Case Keys.Escape
                Me.DialogResult = DialogResult.Cancel
                Me.Close()
        End Select
    End Sub

    Private Sub bwInitLoad_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwInitLoad.DoWork
        UnitObj = OrderFactory.GetHealUnit

    End Sub

    Private Sub bwInitLoad_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwInitLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        UltraDataSource1.Rows.Clear()
                        UltraDataSource1.Rows.SetCount(UnitObj.Count)
                        For i As Integer = 0 To UnitObj.Count - 1
                            UltraDataSource1.Rows(i).Tag = UnitObj(i)
                            UltraDataSource1.Rows(i).SetCellValue("pkey_unit", UnitObj(i).pkey_unit)
                            UltraDataSource1.Rows(i).SetCellValue("unit", UnitObj(i).unit)
                            UltraDataSource1.Rows(i).SetCellValue("is_decimal", UnitObj(i).is_decimal)

                            UltraGrid1.Rows(i).Cells("unit").Activation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
                        Next

                        For Each item In UnitObj
                            AddHandler item.PropertyChanged, AddressOf OnPropertyChanged
                        Next
                    End Sub)
        UltraToolbarsManager1.Tools("mnuSave").SharedProps.Enabled = False
    End Sub

    Sub OnPropertyChanged(sender As Object, e As PropertyChangedEventArgs)
        UltraToolbarsManager1.Tools("mnuSave").SharedProps.Enabled = True
    End Sub

    Private Sub UltraGrid1_CellChange(sender As Object, e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles UltraGrid1.CellChange
        Select Case e.Cell.Column.Key
            Case "is_decimal"
                Me.UltraGrid1.PerformAction(UltraGridAction.ExitEditMode)
        End Select
    End Sub

End Class