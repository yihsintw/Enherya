Imports BeautyBase
Imports BeautyDAL
Imports Infragistics.Win.UltraWinDataSource
Imports Infragistics.Win.UltraWinTree

Public Class frmSupCategory

    Private _catObj As List(Of company_type)
    Public Property CatObj() As List(Of company_type)
        Get
            Return _catObj
        End Get
        Set(ByVal value As List(Of company_type))
            _catObj = value
        End Set
    End Property

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuClose"
                Me.DialogResult = Windows.Forms.DialogResult.Cancel
            Case "mnuSave"
                UltraGrid1.PerformAction(Infragistics.Win.UltraWinGrid.UltraGridAction.ExitEditMode)

                For Each item As UltraDataRow In UltraDataSource1.Rows
                    If String.IsNullOrEmpty(item.GetCellValue("company_type") & "") Then
                        MessageBox.Show("分類名稱不可空白", "系統警告")
                        Exit Sub
                    End If
                Next
                SupFactory.UpdateSupCategory(CatObj)

                Me.DialogResult = Windows.Forms.DialogResult.OK
            Case "mnuAdd"
                Dim cat As New company_type
                cat.pkey_company_type = Guid.NewGuid
                cat.is_deleted = False
                cat.company_type = String.Empty
                CatObj.Add(cat)
                Dim dr As UltraDataRow = UltraDataSource1.Rows.Add()
                dr.SetCellValue("pkey_company_type", cat.pkey_company_type)
                dr.SetCellValue("company_type", cat.company_type)
                dr.SetCellValue("is_deleted", cat.is_deleted)
                dr.Tag = cat
            Case "mnuDelete"
                If UltraGrid1.Selected.Rows.Count > 0 Then
                    UltraGrid1.Selected.Rows(0).Delete()
                End If
        End Select
    End Sub

    Private Sub frmProdCategory_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        CatObj = SupFactory.GetSupCategory
        UltraDataSource1.Rows.SetCount(CatObj.Count)
        For i As Integer = 0 To CatObj.Count - 1
            UltraDataSource1.Rows(i).Tag = CatObj(i)
            UltraDataSource1.Rows(i).SetCellValue("pkey_company_type", CatObj(i).pkey_company_type)
            UltraDataSource1.Rows(i).SetCellValue("company_type", CatObj(i).company_type)
            UltraDataSource1.Rows(i).SetCellValue("is_deleted", CatObj(i).is_deleted)
        Next
    End Sub


    Private Sub UltraDataSource1_CellDataUpdated(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinDataSource.CellDataUpdatedEventArgs) Handles UltraDataSource1.CellDataUpdated
        CType(e.Row.Tag, company_type).company_type = e.Row.GetCellValue("company_type")
    End Sub

    Private Sub UltraGrid1_BeforeRowsDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs) Handles UltraGrid1.BeforeRowsDeleted
        e.DisplayPromptMsg = False
        If e.Rows.Count > 0 Then
            If MessageBox.Show(String.Format("確定刪除此項目[{0}]", e.Rows(0).GetCellValue("company_type")), "刪除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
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
        e.Row.SetCellValue("is_deleted", True)
        CType(e.Row.Tag, company_type).is_deleted = True
    End Sub
End Class