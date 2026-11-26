Imports BeautyBase
Imports BeautyDAL
Imports Infragistics.Win.UltraWinDataSource
Imports Infragistics.Win.UltraWinTree

Public Class frmProdCategory

    Private _catObj As List(Of prod_category)
    Public Property CatObj() As List(Of prod_category)
        Get
            Return _catObj
        End Get
        Set(ByVal value As List(Of prod_category))
            _catObj = value
        End Set
    End Property

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Dim svrDate = Factory.ServerDateTime
        Select Case e.Tool.Key
            Case "mnuClose"
                Me.DialogResult = Windows.Forms.DialogResult.Cancel
            Case "mnuSave"
                UltraGrid1.PerformAction(UltraGridAction.ExitEditMode)

                For Each item As UltraDataRow In UltraDataSource1.Rows
                    If String.IsNullOrEmpty(item.GetCellValue("prod_cat") & "") Then
                        MessageBox.Show("分類名稱不可空白", "系統警告")
                        Exit Sub
                    End If
                Next
                SupFactory.UpdateProdCategory(CatObj)

                Me.DialogResult = Windows.Forms.DialogResult.OK
            Case "mnuAdd"
                Dim cat As New prod_category
                cat.pkey_cat = Guid.NewGuid
                cat.deleted = False
                cat.update_date = svrDate
                CatObj.Add(cat)
                Dim dr As UltraDataRow = UltraDataSource1.Rows.Add()
                dr.SetCellValue("pkey_cat", cat.pkey_cat)
                dr.SetCellValue("deleted", cat.deleted)
                dr.Tag = cat
            Case "mnuDelete"
                If UltraGrid1.Selected.Rows.Count > 0 Then
                    UltraGrid1.Selected.Rows(0).Delete()
                End If
        End Select
    End Sub

    Private Sub frmProdCategory_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        CatObj = SupFactory.GetProdCategory
        UltraDataSource1.Rows.SetCount(CatObj.Count)
        For i As Integer = 0 To CatObj.Count - 1
            UltraDataSource1.Rows(i).Tag = CatObj(i)
            UltraDataSource1.Rows(i).SetCellValue("prod_cat", CatObj(i).prod_cat)
            UltraDataSource1.Rows(i).SetCellValue("pkey_cat", CatObj(i).pkey_cat)
            UltraDataSource1.Rows(i).SetCellValue("deleted", CatObj(i).deleted)
        Next
    End Sub


    Private Sub UltraDataSource1_CellDataUpdated(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinDataSource.CellDataUpdatedEventArgs) Handles UltraDataSource1.CellDataUpdated
        CType(e.Row.Tag, prod_category).prod_cat = e.Row.GetCellValue("prod_cat")
    End Sub

    Private Sub UltraGrid1_BeforeRowsDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs) Handles UltraGrid1.BeforeRowsDeleted
        e.DisplayPromptMsg = False
        If e.Rows.Count > 0 Then
            If MessageBox.Show(String.Format("確定刪除此項目[{0}]", e.Rows(0).GetCellValue("prod_cat")), "刪除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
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
        CType(e.Row.Tag, prod_category).deleted = True
    End Sub
End Class