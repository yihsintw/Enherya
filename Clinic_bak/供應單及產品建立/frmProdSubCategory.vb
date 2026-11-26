Imports BeautyBase
Imports BeautyDAL
Imports Infragistics.Win.UltraWinDataSource
Imports Infragistics.Win.UltraWinTree
Imports Infragistics.Win

Public Class frmProdSubCategory

    Private _catObj As List(Of prod_sub_category)
    Public Property CatObj() As List(Of prod_sub_category)
        Get
            Return _catObj
        End Get
        Set(ByVal value As List(Of prod_sub_category))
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
                    If String.IsNullOrEmpty(item.GetCellValue("prod_sub_cat") & "") Then
                        MessageBox.Show("分類名稱不可空白", "系統警告")
                        Exit Sub
                    End If
                Next
                SupFactory.UpdateProdSubCategory(CatObj)

                Me.DialogResult = Windows.Forms.DialogResult.OK
            Case "mnuAdd"
                Dim pkey_root As Guid = Guid.Empty
                If cbxProdCat.SelectedIndex < 0 Then
                    Factory.ShowBalloonTip("請先選擇產品分類")
                    Exit Sub
                End If
                pkey_root = cbxProdCat.Value
                Dim cat As New prod_sub_category
                cat.pkey_sub_cat = Guid.NewGuid
                cat.deleted = False
                cat.update_date = svrDate
                cat.pkey_root = pkey_root
                CatObj.Add(cat)
                Dim dr As UltraDataRow = UltraDataSource1.Rows.Add()
                dr.SetCellValue("pkey_sub_cat", cat.pkey_sub_cat)
                dr.SetCellValue("deleted", cat.deleted)
                dr.SetCellValue("pkey_root", cat.pkey_root)
                dr.Tag = cat
                UltraGrid1.Rows(UltraDataSource1.Rows.Count - 1).Activated = True
            Case "mnuDelete"
                If UltraGrid1.Selected.Rows.Count > 0 Then
                    UltraGrid1.Selected.Rows(0).Delete()
                End If
        End Select
    End Sub

    Private Sub frmProdCategory_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim lst = Treatment.instance.GetItemRootByType("P")
        If lst.Count = 0 Then
            MessageBox.Show("請先建立產品第一層分類", "系統提示", MessageBoxButtons.OK)
            DialogResult = Windows.Forms.DialogResult.Cancel
        Else
            cbxProdCat.DataSource = lst
            cbxProdCat.DisplayMember = "item_name"
            cbxProdCat.ValueMember = "pkey_root"
        End If

        LoadSubCat()
    End Sub


    Private Sub UltraDataSource1_CellDataUpdated(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinDataSource.CellDataUpdatedEventArgs) Handles UltraDataSource1.CellDataUpdated
        CType(e.Row.Tag, prod_sub_category).prod_sub_cat = e.Row.GetCellValue("prod_sub_cat")
        CType(e.Row.Tag, prod_sub_category).pkey_root = e.Row.GetCellValue("pkey_root")
    End Sub

    Private Sub UltraGrid1_BeforeRowsDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs) Handles UltraGrid1.BeforeRowsDeleted
        e.DisplayPromptMsg = False

        Dim hasRecords As Boolean = False
        Dim itemName As String = ""
        Dim pkey_sub_cat As Guid = e.Rows(0).Cells("pkey_sub_cat").Value
        Dim prodList = SupFactory.GetProdListBySubCat(pkey_sub_cat)
        If prodList.Count > 0 Then
            itemName = "[保養品/耗材]"
            hasRecords = True
        End If
        If hasRecords Then
            Factory.ShowBalloonTip(String.Format("此項目已經被 {0} 所使用, 不可刪除. 如要移除此項目, 請先將項目指定到別的子分類", itemName))
            e.Cancel = True
            Exit Sub
        End If

        If e.Rows.Count > 0 Then
            If MessageBox.Show(String.Format("確定刪除此項目[{0}]", e.Rows(0).GetCellValue("prod_sub_cat")), "刪除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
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
        CType(e.Row.Tag, prod_sub_category).deleted = True
    End Sub

    Private Sub cbxProdCat_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxProdCat.SelectionChangeCommitted
        'If cbxProdCat.SelectedIndex > -1 Then
        '    Dim pkey_root As Guid = cbxProdCat.Value
        '    LoadSubCat()
        'End If
    End Sub

    Sub LoadSubCat()
        CatObj = SupFactory.GetProdSubCategories()
        UltraDataSource1.Rows.SetCount(CatObj.Count)
        For i As Integer = 0 To CatObj.Count - 1
            UltraDataSource1.Rows(i).Tag = CatObj(i)
            UltraDataSource1.Rows(i).SetCellValue("prod_sub_cat", CatObj(i).prod_sub_cat)
            UltraDataSource1.Rows(i).SetCellValue("pkey_sub_cat", CatObj(i).pkey_sub_cat)
            UltraDataSource1.Rows(i).SetCellValue("deleted", CatObj(i).deleted)
            UltraDataSource1.Rows(i).SetCellValue("pkey_root", CatObj(i).pkey_root)
        Next
    End Sub

    Private Sub UltraGrid1_InitializeLayout(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.InitializeLayoutEventArgs) Handles UltraGrid1.InitializeLayout
        Dim vl As ValueList
        If Not e.Layout.ValueLists.Exists("item_root") Then
            vl = e.Layout.ValueLists.Add("item_root")
            Dim qryRoot = SupFactory.GetProdRootCategory("P")
            For Each item In qryRoot.OrderBy(Function(p) p.prefix).ToList
                vl.ValueListItems.Add(item.pkey_root, String.Format("{0}-{1}", item.prefix, item.item_name))
            Next
            e.Layout.Bands(0).Columns("pkey_root").ValueList = vl ' e.Layout.ValueLists("item_root")
        End If
    End Sub
End Class