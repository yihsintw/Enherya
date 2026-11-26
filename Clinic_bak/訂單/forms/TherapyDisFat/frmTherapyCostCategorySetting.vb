Imports BeautyBase
Imports BeautyDAL
Imports Infragistics.Win.UltraWinGrid

Public Class frmTherapyCostCategorySetting

    Private _prodcatList As List(Of prod_sub_category)
    Public Property prodcatList() As List(Of prod_sub_category)
        Get
            Return _prodcatList
        End Get
        Set(ByVal value As List(Of prod_sub_category))
            _prodcatList = value
        End Set
    End Property

    Private _prodcost_cat As List(Of therapy_prodcost_cat)
    Public Property prodcost_catList() As List(Of therapy_prodcost_cat)
        Get
            Return _prodcost_cat
        End Get
        Set(ByVal value As List(Of therapy_prodcost_cat))
            _prodcost_cat = value
        End Set
    End Property

    Private Sub frmTherapyCostCategorySetting_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        InitLoad()
    End Sub

    Sub InitLoad()
        prodcost_catList = Treatment.instance.GetProdCost_Cat
        prodcatList = SupFactory.GetProdSubCategories()
        LoadProdSubCategory()
        LoadProdCost_Cat()
    End Sub

    Sub LoadProdCost_Cat()
        dsCostList.Rows.SetCount(prodcost_catList.Count)
        For i As Integer = 0 To prodcost_catList.Count - 1
            Dim dr = grdCostCat.Rows(i)
            dr.Tag = prodcost_catList(i)
            dr.Cells("pkey_sub_cat").Value = prodcost_catList(i).pkey_sub_cat
            dr.Cells("prod_sub_cat").Value = prodcost_catList(i).prod_sub_cat
            dr.Cells("root_name").Value = prodcost_catList(i).root_name
            dr.Update()
        Next
    End Sub

    Sub LoadProdSubCategory()
        Dim pkey_sub_cat As Guid, pkey_root As Guid = Guid.Empty
        Dim lst As New List(Of prod_sub_category)
        For Each item In prodcatList
            If item.pkey_root.HasValue Then
                pkey_root = item.pkey_root
            End If

            pkey_sub_cat = item.pkey_sub_cat

            If Not prodcost_catList.Where(Function(p) p.pkey_sub_cat = pkey_sub_cat).Any Then
                lst.Add(item)
            End If
        Next

        dsList.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim dr = grdList.Rows(i)
            dr.Tag = lst(i)
            dr.Cells("pkey_sub_cat").Value = lst(i).pkey_sub_cat
            dr.Cells("prod_sub_cat").Value = lst(i).prod_sub_cat
            If lst(i).pkey_root.HasValue Then
                dr.Cells("pkey_root").Value = lst(i).pkey_root
            End If
            dr.Cells("root_name").Value = lst(i).root_name
            dr.Update()
        Next
    End Sub

    Private Sub grdCostCat_AfterRowsDeleted(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdCostCat.AfterRowsDeleted
        LoadProdSubCategory()
    End Sub

    Private Sub grdCostCat_DragDrop(ByVal sender As Object, ByVal e As System.Windows.Forms.DragEventArgs) Handles grdCostCat.DragDrop
        Dim SelRows As SelectedRowsCollection = TryCast(DirectCast(e.Data.GetData(GetType(SelectedRowsCollection)), SelectedRowsCollection), SelectedRowsCollection)
        For Each item As UltraGridRow In SelRows
            AddItem(item)
        Next

        For Each item In grdList.Selected.Rows
            item.Selected = False
        Next

        LoadProdCost_Cat()
        LoadProdSubCategory()
    End Sub

    Sub AddItem(ByVal item As UltraGridRow)
        Dim selObj As prod_sub_category
        Dim pkey_sub_cat As Guid, prod_sub_cat As String, pkey_root As Guid = Guid.Empty
        selObj = item.Tag
        If selObj.pkey_root.HasValue Then
            pkey_root = selObj.pkey_root
        End If

        pkey_sub_cat = selObj.pkey_sub_cat
        prod_sub_cat = selObj.prod_sub_cat
        If prodcost_catList Is Nothing Then
            prodcost_catList = New List(Of therapy_prodcost_cat)
        End If
        If Not prodcost_catList.Where(Function(p) p.pkey_sub_cat = pkey_sub_cat).Any Then
            Dim newObj As New therapy_prodcost_cat
            newObj.pkey_sub_cat = pkey_sub_cat
            newObj.prod_sub_cat = prod_sub_cat


            newObj.root_name = selObj.root_name

            newObj.create_date = DateTime.Now
            newObj.create_id = CurrentUser.instance.LoginInfo.emp_id
            prodcost_catList.Add(newObj)
            'Dim dr = grdCostCat.Rows.Band.AddNew
            'dr.Tag = newObj
            'dr.Cells("pkey_sub_cat").Value = pkey_sub_cat
            'dr.Cells("prod_sub_cat").Value = prod_sub_cat
            'dr.Update()

        End If
    End Sub

    Private Sub grdCostCat_DragOver(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DragEventArgs) Handles grdCostCat.DragOver
        Dim SelRows As SelectedRowsCollection = TryCast(DirectCast(e.Data.GetData(GetType(SelectedRowsCollection)), SelectedRowsCollection), SelectedRowsCollection)
        If SelRows.Count > 0 AndAlso SelRows(0).Tag.GetType Is GetType(prod_sub_category) Then
            e.Effect = DragDropEffects.Move
        Else
            e.Effect = DragDropEffects.None
        End If
    End Sub

    Private Sub grdList_SelectionDrag(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles grdList.SelectionDrag
        grdList.DoDragDrop(grdList.Selected.Rows, DragDropEffects.Move)
    End Sub

    Private Sub grdList_DoubleClickRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles grdList.DoubleClickRow
        Select Case e.Row.Band.Key
            Case "Band 0"
                AddItem(e.Row)
                LoadProdCost_Cat()
                LoadProdSubCategory()

        End Select
    End Sub

    Private Sub grdCostCat_DoubleClickRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles grdCostCat.DoubleClickRow
        RemoveItem(e.Row)
        LoadProdCost_Cat()
        LoadProdSubCategory()
    End Sub

    Sub RemoveItem(ByVal item As UltraGridRow)
        Dim selObj As therapy_prodcost_cat
        Dim pkey_sub_cat As Guid, prod_sub_cat As String
        selObj = item.Tag
        pkey_sub_cat = selObj.pkey_sub_cat

        prod_sub_cat = selObj.prod_sub_cat
        If prodcost_catList Is Nothing Then
            prodcost_catList = New List(Of therapy_prodcost_cat)
        End If

        Dim dr = grdCostCat.Rows.Where(Function(p) p.Cells("pkey_sub_cat").Value = pkey_sub_cat).FirstOrDefault
        If dr IsNot Nothing Then
            prodcost_catList.Remove(dr.Tag)
            ' grdCostCat.Rows(dr.Index).Delete(False)
        End If
       


        'Dim removeObj = prodcost_catList.Where(Function(p) p.pkey_sub_cat = pkey_sub_cat).FirstOrDefault
        'If removeObj IsNot Nothing Then
        '    prodcost_catList.Remove(removeObj)
        '    Dim dr = grdCostCat.Rows.Where(Function(p) p.Cells("pkey_sub_cat").Value = pkey_sub_cat).FirstOrDefault
        '    If dr IsNot Nothing Then
        '        prodcost_catList.Remove(dr.Tag)
        '        grdCostCat.Rows(dr.Index).Delete(False)
        '    End If
        '    LoadProdSubCategory()
        'End If
    End Sub

    Private Sub grdCostCat_SelectionDrag(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles grdCostCat.SelectionDrag
        grdCostCat.DoDragDrop(grdCostCat.Selected.Rows, DragDropEffects.Move)
    End Sub

    Private Sub grdList_DragOver(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DragEventArgs) Handles grdList.DragOver
        Dim SelRows As SelectedRowsCollection = TryCast(DirectCast(e.Data.GetData(GetType(SelectedRowsCollection)), SelectedRowsCollection), SelectedRowsCollection)
        If SelRows.Count > 0 AndAlso SelRows(0).Tag.GetType Is GetType(therapy_prodcost_cat) Then
            e.Effect = DragDropEffects.Move
        Else
            e.Effect = DragDropEffects.None
        End If
    End Sub

    Private Sub grdList_DragDrop(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DragEventArgs) Handles grdList.DragDrop
        Dim SelRows As SelectedRowsCollection = TryCast(DirectCast(e.Data.GetData(GetType(SelectedRowsCollection)), SelectedRowsCollection), SelectedRowsCollection)
        For Each item As UltraGridRow In SelRows
            RemoveItem(item)
        Next

        For Each item In grdCostCat.Selected.Rows
            item.Selected = False
        Next

        LoadProdCost_Cat()
        LoadProdSubCategory()

    End Sub

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuClose"
                Me.Close()
            Case "mnuSave"
                Dim rs = Treatment.instance.UpdateProdCost_Cat(prodcost_catList)
                If rs.IsSuccess Then
                    Factory.ShowBalloonTip("更新成功")
                    Me.Close()
                Else
                    Factory.ShowBalloonTip(rs.message, "更新失敗")
                End If

        End Select
    End Sub

    Private Sub grdCostCat_BeforeRowsDeleted(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs) Handles grdCostCat.BeforeRowsDeleted
        e.DisplayPromptMsg = False
        If MessageBox.Show("碓定移除所選分類?", "移除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
            e.Cancel = True
            Exit Sub
        End If

        For Each item In e.Rows
            RemoveItem(item)
        Next

    End Sub
End Class