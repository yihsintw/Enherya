Imports BeautyDAL
Imports BeautyBase
Imports Infragistics.Win.UltraWinGrid

Public Class frmCombinedHealItems
    Private _combinedObj As ord010_item
    Public Property combinedItem() As ord010_item
        Get
            Return _combinedObj
        End Get
        Set(ByVal value As ord010_item)
            _combinedObj = value
        End Set
    End Property

    Private _ordItems As List(Of ord010_item)
    Public Property ordItems() As List(Of ord010_item)
        Get
            Return _ordItems
        End Get
        Set(ByVal value As List(Of ord010_item))
            _ordItems = value
        End Set
    End Property

    Private Sub frmCombinedHealItems_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        If Me.DialogResult <> Windows.Forms.DialogResult.OK Then
            'Dim lst = ordItems.Where(Function(p) p.parent_ckey IsNot Nothing AndAlso p.parent_ckey = combinedItem.ckey).ToList
            'For Each item In lst
            '    'item.parent_ckey = Nothing
            'Next
        End If
    End Sub

    Private Sub frmCombinedHealItems_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        InitLoad()
    End Sub

    Sub InitLoad()
        lblLogType.Text = String.Empty
        lblLogType.Tag = Nothing
        txtSaleCount.Text = 0
        txtTotalPrice.Text = 0
        txtTotalPrice.Tag = 0


        LoadItems()
        LoadCombinedItemBinding()
    End Sub

    Sub LoadCombinedItemBinding()
        If combinedItem Is Nothing Then
            combinedItem = New ord010_item
            combinedItem.pkey = Guid.NewGuid
            combinedItem.ckey = Guid.NewGuid
            If ordItems.Count > 0 Then
                combinedItem.ord_pkey = ordItems(0).ord_pkey
            Else
                combinedItem.ord_pkey = orderHeader.pkey
            End If

            combinedItem.method_code = "CP"
            combinedItem.sale_method = "組合"
            combinedItem.sale_type = "S"
            combinedItem.qty = 1
            combinedItem.original_sale_price = 0
            combinedItem.create_date = DateTime.Now
            combinedItem.create_id = CurrentUser.instance.LoginInfo.emp_id
            combinedItem.therapy_status = "TU"
        End If

        txtCombinedName.DataBindings.Add("text", combinedItem, "combined_name", True, DataSourceUpdateMode.OnPropertyChanged, "")
        If grdCItems.Rows.Count > 0 Then
            lblLogType.Tag = CType(grdCItems.Rows(0).Tag, ord010_item).log_type
            lblLogType.Text = Treatment.instance.GetLogTypeDescr(lblLogType.Tag)
            txtSaleCount.Text = CType(grdCItems.Rows(0).Tag, ord010_item).sale_count
        End If
        txtTotalPrice.Text = IIf(combinedItem.original_sale_price.HasValue, combinedItem.original_sale_price, 0)
        txtTotalPrice.Tag = IIf(combinedItem.original_sale_price.HasValue, combinedItem.original_sale_price, 0)
    End Sub

    Sub LoadAvailableItems()
        If ordItems IsNot Nothing Then
            'Available Items
            Dim availList = ordItems.Where(Function(p) p.ckey Is Nothing AndAlso p.parent_ckey Is Nothing).ToList()
            dsHealItems.Rows.Clear()
            dsHealItems.Rows.SetCount(availList.Count)
            For i As Integer = 0 To availList.Count - 1
                Dim dr = grdAvailItems.Rows(i)
                dr.Tag = availList(i)
                dr.Cells("pkey").Value = availList(i).pkey
                dr.Cells("heal_detail_no").Value = availList(i).heal_detail_no
                If String.IsNullOrEmpty(availList(i).detail_full_name) Then
                    availList(i).detail_full_name = availList(i).detail_name
                End If
                dr.Cells("detail_name").Value = availList(i).detail_full_name
                dr.Cells("discount").Value = availList(i).discount
                dr.Cells("sale_count").Value = availList(i).sale_count
                dr.Cells("sale_price").Value = availList(i).sale_price
                dr.Cells("defined_price").Value = availList(i).defined_price
                dr.Cells("log_type").Value = Treatment.instance.GetLogTypeDescr(availList(i).log_type)
                dr.Update()
            Next
        End If
    End Sub

    Sub LoadCItems()
        If ordItems IsNot Nothing Then
            'Available Items
            Dim citemList = ordItems.Where(Function(p) p.parent_ckey IsNot Nothing).ToList()
            dsCombinedItems.Rows.Clear()
            dsCombinedItems.Rows.SetCount(citemList.Count)
            For i As Integer = 0 To citemList.Count - 1
                Dim dr = grdCItems.Rows(i)
                dr.Tag = citemList(i)
                dr.Cells("pkey").Value = citemList(i).pkey
                'dr.Cells("ckey").Value = citemList(i).ckey
                dr.Cells("parent_ckey").Value = citemList(i).parent_ckey
                dr.Cells("heal_detail_no").Value = citemList(i).heal_detail_no
                dr.Cells("detail_name").Value = citemList(i).detail_full_name
                dr.Cells("sale_count").Value = citemList(i).sale_count
                dr.Cells("sale_price").Value = citemList(i).sale_price
                dr.Cells("discount").Value = citemList(i).discount
                dr.Cells("defined_price").Value = citemList(i).defined_price
                dr.Cells("log_type").Value = Treatment.instance.GetLogTypeDescr(citemList(i).log_type)
                dr.Update()
            Next

        End If
    End Sub

    Sub LoadItems()
        LoadAvailableItems()
        LoadCItems()
    End Sub

    Private Sub grdAvailItems_DoubleClickRow(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles grdAvailItems.DoubleClickRow
        AddCItems(grdAvailItems.Selected.Rows)
    End Sub

    Private Sub grdAvailItems_DragDrop(ByVal sender As Object, ByVal e As System.Windows.Forms.DragEventArgs) Handles grdAvailItems.DragDrop
        Dim SelRows As SelectedRowsCollection = TryCast(DirectCast(e.Data.GetData(GetType(SelectedRowsCollection)), SelectedRowsCollection), SelectedRowsCollection)
        For Each item As UltraGridRow In SelRows
            CType(item, UltraGridRow).Delete(False)
        Next
    End Sub

    Private Sub grdAvailItems_DragOver(ByVal sender As Object, ByVal e As System.Windows.Forms.DragEventArgs) Handles grdAvailItems.DragOver
        Dim SelRows As SelectedRowsCollection = TryCast(DirectCast(e.Data.GetData(GetType(SelectedRowsCollection)), SelectedRowsCollection), SelectedRowsCollection)
        If SelRows(0).Tag.GetType Is GetType(ord010_item) Then
            e.Effect = DragDropEffects.Move
        Else
            e.Effect = DragDropEffects.None
        End If
    End Sub

    Private Sub grdAvailItems_SelectionDrag(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles grdAvailItems.SelectionDrag
        grdAvailItems.DoDragDrop(grdAvailItems.Selected.Rows, DragDropEffects.Move)
    End Sub

    Private Sub grdCItems_AfterRowsDeleted(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdCItems.AfterRowsDeleted
        Dim citemTotalPrice As Integer = grdCItems.Rows.Select(Function(p) Convert.ToInt32(p.Cells("sale_price").Value)).ToList().Sum
        txtTotalPrice.Text = citemTotalPrice
        txtTotalPrice.Tag = citemTotalPrice
        combinedItem.original_sale_price = citemTotalPrice
        LoadAvailableItems()

        If grdCItems.Rows.Count = 0 Then
            lblLogType.Text = String.Empty
            lblLogType.Tag = Nothing
            txtSaleCount.Text = 0
            txtTotalPrice.Text = 0
            txtTotalPrice.Tag = 0

            combinedItem.combined_name = Nothing
            txtCombinedName.Tag = String.Empty
        End If
    End Sub

    Private Sub grdCItems_DragOver(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DragEventArgs) Handles grdCItems.DragOver
        Dim SelRows As SelectedRowsCollection = TryCast(DirectCast(e.Data.GetData(GetType(SelectedRowsCollection)), SelectedRowsCollection), SelectedRowsCollection)
        If SelRows(0).Tag.GetType Is GetType(ord010_item) Then
            e.Effect = DragDropEffects.Move
        Else
            e.Effect = DragDropEffects.None
        End If
    End Sub

    Private Sub grdCItems_DragDrop(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DragEventArgs) Handles grdCItems.DragDrop
        Dim SelRows As SelectedRowsCollection = TryCast(DirectCast(e.Data.GetData(GetType(SelectedRowsCollection)), SelectedRowsCollection), SelectedRowsCollection)
        AddCItems(SelRows)
    End Sub

    Private Sub grdCItems_SelectionDrag(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles grdCItems.SelectionDrag
        grdCItems.DoDragDrop(grdCItems.Selected.Rows, DragDropEffects.Move)
    End Sub

    Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        DialogResult = Windows.Forms.DialogResult.Cancel
    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim cItemName As String = txtCombinedName.Text
        If String.IsNullOrEmpty(cItemName) Then
            Factory.ShowBalloonTip("組合療程名稱必須填寫")
            Exit Sub
        End If
        combinedItem.detail_name = cItemName
        combinedItem.full_name = cItemName
        combinedItem.item_name = cItemName
        combinedItem.detail_full_name = cItemName
        combinedItem.master_name = cItemName


        If grdCItems.Rows.Count <= 1 Then
            Factory.ShowBalloonTip("組合療程必須由兩個以上的項目所組成")
            Exit Sub
        End If

        Dim citemLst = grdCItems.Rows.Select(Function(p) CType(p.Tag, ord010_item)).ToList
        Dim shared_payment = citemLst.Where(Function(p) p.shared_payment.HasValue).Select(Function(p) p.shared_payment).ToList().Sum()
        Dim base_price = citemLst.Where(Function(p) p.base_price.HasValue).Select(Function(p) p.base_price).ToList.Sum
        combinedItem.base_price = base_price
        combinedItem.shared_payment = shared_payment

        DialogResult = Windows.Forms.DialogResult.OK
    End Sub

    Private Sub grdAvailItems_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdAvailItems.AfterSelectChange
        If grdAvailItems.ActiveRow IsNot Nothing Then
            btnAdd.Enabled = True
        Else
            btnAdd.Enabled = False
        End If
    End Sub

    Private Sub grdCItems_AfterSelectChange(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdCItems.AfterSelectChange
        If grdCItems.ActiveRow IsNot Nothing Then
            btnRemove.Enabled = True
        Else
            btnRemove.Enabled = False
        End If
    End Sub

    Sub AddCItems(ByVal grs As SelectedRowsCollection)
        Dim log_type As String = ""
        Dim sale_count As Integer = 0
        Dim heal_detail_no As String = ""

        For Each item As UltraGridRow In grs
            If CType(item, UltraGridRow).Tag IsNot Nothing Then
                log_type = CType(CType(item, UltraGridRow).Tag, ord010_item).log_type
            End If
            If item.GetCellValue("sale_count") Is DBNull.Value Then
                sale_count = 0
            Else
                sale_count = item.GetCellValue("sale_count")
            End If

            If String.IsNullOrEmpty(log_type) Then
                Factory.ShowBalloonTip("加入的療程無法辨視記錄單類型")
                Exit Sub
            End If

            Dim ordItem As ord010_item = CType(CType(item, UltraGridRow).Tag, ord010_item)
            heal_detail_no = ordItem.heal_detail_no
            If dsCombinedItems.Rows.Count = 0 Then
                lblLogType.Text = Treatment.instance.GetLogTypeDescr(log_type)
                lblLogType.Tag = log_type
                combinedItem.log_type = log_type

                txtSaleCount.Text = sale_count
                combinedItem.sale_count = sale_count
                combinedItem.detail_full_name = String.Format("{0}", CType(CType(item, UltraGridRow).Tag, ord010_item).master_name)
                combinedItem.heal_detail_no = CType(CType(item, UltraGridRow).Tag, ord010_item).heal_no

                txtCombinedName.Text = combinedItem.detail_full_name
                txtCombinedName.Tag = ordItem.heal_no
            Else
                If lblLogType.Tag IsNot Nothing Then
                    If lblLogType.Tag <> log_type Then
                        Factory.ShowBalloonTip("組合療程的記錄單類型必須保持一致")
                        Exit Sub
                    End If
                End If
                Dim heal_item_no As String = ordItem.heal_item_no
                Dim main_heal_item_no As String = txtCombinedName.Tag
                'If sale_count <> txtSaleCount.Text Then
                '    Factory.ShowBalloonTip("組合療程內的購買次數必須保持一致")
                '    Exit Sub
                'End If
            End If
            Try
                If CType(item.Tag, ord010_item).sale_price Is Nothing Then
                    CType(item.Tag, ord010_item).sale_price = 0
                End If
                'CType(item.Tag, ord010_item).original_sale_price = CType(item.Tag, ord010_item).sale_price
                'CType(item.Tag, ord010_item).sale_price = 0
                'If CType(item.Tag, ord010_item).discount Is Nothing Then
                '    CType(item.Tag, ord010_item).discount = 0
                'End If
                'CType(item.Tag, ord010_item).original_discount = CType(item.Tag, ord010_item).discount
                'CType(item.Tag, ord010_item).discount = 0

                CType(item.Tag, ord010_item).parent_ckey = combinedItem.ckey
                LoadCItems()
                item.Delete(False)

            Catch ex As Exception
                Dim aa As String = ex.Message
            End Try
        Next
        Dim citemTotalSalePrice As Integer = grdCItems.Rows.Select(Function(p) Convert.ToInt32(p.Cells("sale_price").Value)).ToList().Sum
        Dim citemTotalDefinedPrice As Integer = grdCItems.Rows.Where(Function(p) p.Cells("defined_price").Value IsNot Nothing).Select(Function(p) Convert.ToInt32(p.Cells("defined_price").Value)).ToList().Sum
        Dim citemTotalDiscount As Integer = grdCItems.Rows.Select(Function(p) Convert.ToInt32(p.Cells("discount").Value)).ToList().Sum
        txtTotalPrice.Text = citemTotalSalePrice
        txtTotalPrice.Tag = citemTotalSalePrice

        combinedItem.original_sale_price = citemTotalSalePrice
        combinedItem.original_discount = citemTotalDiscount
        combinedItem.defined_price = citemTotalDefinedPrice
    End Sub

    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdd.Click
        AddCItems(grdAvailItems.Selected.Rows)
    End Sub

    Private Sub btnRemove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRemove.Click
        Dim log_type As String = ""
        For Each item As UltraGridRow In grdCItems.Selected.Rows
            CType(item, UltraGridRow).Delete(False)
        Next
    End Sub

    Private Sub grdCItems_BeforeRowsDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs) Handles grdCItems.BeforeRowsDeleted
        e.DisplayPromptMsg = False
        CType(e.Rows(0).Tag, ord010_item).parent_ckey = Nothing
    End Sub
End Class