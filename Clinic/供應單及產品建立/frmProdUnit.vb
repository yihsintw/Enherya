Imports BeautyBase
Imports BeautyDAL
Imports Infragistics.Win.UltraWinDataSource
Imports Infragistics.Win.UltraWinTree

Public Class frmProdUnit

    Private _unitObj As List(Of sys_unit)
    Public Property UnitObj() As List(Of sys_unit)
        Get
            Return _unitObj
        End Get
        Set(ByVal value As List(Of sys_unit))
            _unitObj = value
        End Set
    End Property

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
                SupFactory.UpdateProdUnit(UnitObj)
                Me.DialogResult = Windows.Forms.DialogResult.OK
            Case "mnuAdd"
                Dim uobj As New sys_unit
                uobj.pkey_unit = Guid.NewGuid
                uobj.deleted = False
                UnitObj.Add(uobj)
                Dim dr As UltraDataRow = UltraDataSource1.Rows.Add()
                dr.SetCellValue("pkey_unit", uobj.pkey_unit)
                dr.SetCellValue("deleted", uobj.deleted)
                dr.Tag = uobj
                'UltraGrid1.Rows(0).Cells("unit").Activation = Infragistics.Win.UltraWinGrid.Activation.AllowEdit
            Case "mnuDelete"
                If UltraGrid1.Selected.Rows.Count > 0 Then
                    UltraGrid1.Selected.Rows(0).Delete()
                End If
        End Select
    End Sub

    Private Sub frmProdCategory_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        UnitObj = SupFactory.GetProdUnit
        UltraDataSource1.Rows.SetCount(UnitObj.Count)
        For i As Integer = 0 To UnitObj.Count - 1
            UltraDataSource1.Rows(i).Tag = UnitObj(i)
            UltraDataSource1.Rows(i).SetCellValue("pkey_unit", UnitObj(i).pkey_unit)
            UltraDataSource1.Rows(i).SetCellValue("unit", UnitObj(i).unit)
            UltraGrid1.Rows(i).Cells("unit").Activation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Next
    End Sub


    Private Sub UltraDataSource1_CellDataUpdated(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinDataSource.CellDataUpdatedEventArgs) Handles UltraDataSource1.CellDataUpdated
        CType(e.Row.Tag, sys_unit).unit = e.Row.GetCellValue("unit")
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
        CType(e.Row.Tag, sys_unit).deleted = True
    End Sub
End Class