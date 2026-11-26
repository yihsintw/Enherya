Imports BeautyBase
Imports BeautyDAL
Imports Infragistics.Win.UltraWinDataSource
Imports Infragistics.Win.UltraWinTree
Namespace Selectors
    Public Class frmSelectTreatment



        Private _master_no As heal_master
        Public Property master_no() As heal_master
            Get
                Return _master_no
            End Get
            Set(ByVal value As heal_master)
                _master_no = value
            End Set
        End Property

        Private _item_no As heal_item
        Public Property item_no() As heal_item
            Get
                Return _item_no
            End Get
            Set(ByVal value As heal_item)
                _item_no = value
            End Set
        End Property

        Private _part_no As heal_part
        Public Property part_no() As heal_part
            Get
                Return _part_no
            End Get
            Set(ByVal value As heal_part)
                _part_no = value
            End Set
        End Property


        Private _detail_no As heal_detail
        Public Property detail_no() As heal_detail
            Get
                Return _detail_no
            End Get
            Set(ByVal value As heal_detail)
                _detail_no = value
            End Set
        End Property



        Private _catObj As List(Of company_type)
        Public Property CatObj() As List(Of company_type)
            Get
                Return _catObj
            End Get
            Set(ByVal value As List(Of company_type))
                _catObj = value
            End Set
        End Property

        Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs)

        End Sub

        Private Sub frmProdCategory_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            LoadInit()
            LoadComboItems()
        End Sub

        Private _MasterList As List(Of heal_master)
        Public Property MasterList() As List(Of heal_master)
            Get
                Return _MasterList
            End Get
            Set(ByVal value As List(Of heal_master))
                _MasterList = value
            End Set
        End Property
        Private _ItemList As List(Of heal_item)
        Public Property ItemList() As List(Of heal_item)
            Get
                Return _ItemList
            End Get
            Set(ByVal value As List(Of heal_item))
                _ItemList = value
            End Set
        End Property

        Sub LoadInit()
            MasterList = Treatment.instance.GetHealMasters()
            ItemList = Treatment.instance.GetHealItems()
            PartList = Treatment.instance.GetHealParts(False)
            DetailList = Treatment.instance.GetHealDetails()
        End Sub

        Sub LoadComboItems()
            Dim mstList = MasterList
            For Each item In MasterList
                Dim heal_no As String = item.heal_no
                Dim cnt = DetailList.Where(Function(p) p.heal_item_no.Substring(0, 2) = heal_no).ToList().Count
                item.tag = String.Format("{0} [{1}]", item.item_name, cnt)
            Next
            For Each item In ItemList
                Dim heal_item_no As String = item.heal_item_no
                Dim cnt = DetailList.Where(Function(p) p.heal_item_no = heal_item_no).ToList.Count
                item.tag = String.Format("{0}[{1}]", item.item_name, cnt)
            Next

            cbxMaster.DataSource = mstList
            cbxMaster.DisplayMember = "tag"
            cbxMaster.ValueMember = "heal_no"
        End Sub

        Private Sub UltraDataSource1_CellDataUpdated(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinDataSource.CellDataUpdatedEventArgs) Handles UltraDataSource1.CellDataUpdated
            CType(e.Row.Tag, company_type).company_type = e.Row.GetCellValue("company_type")
        End Sub

        Private Sub UltraGrid1_BeforeRowsDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs)
            e.DisplayPromptMsg = False
            If e.Rows.Count > 0 Then
                If MessageBox.Show(String.Format("確定刪除此項目[{0}]", e.Rows(0).GetCellValue("company_type")), "刪除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
                    e.Cancel = True
                End If
            End If
        End Sub

        Private Sub UltraGrid1_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs)

        End Sub

        Public Property FullName As String
        Private Sub UltraButton2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
            DialogResult = Windows.Forms.DialogResult.Cancel
        End Sub

        Private Sub btnSelect_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSelect.Click
            If cbxMaster.SelectedIndex >= 0 Then
                'Dim pkey_root As Guid = cbxRoot.Value
                'Dim lst = Treatment.instance.GetItemRoot(pkey_root)
                'If lst.Count > 0 Then
                '    item_root = lst(0)
                'End If
                master_no = cbxMaster.SelectedItem.ListObject
            Else
                master_no = Nothing
            End If

            If cbxItem.SelectedIndex >= 0 Then
                item_no = cbxItem.SelectedItem.ListObject
            Else
                item_no = Nothing
            End If

            If cbxPart.SelectedIndex >= 0 Then
                part_no = cbxPart.SelectedItem.ListObject
            Else
                part_no = Nothing
            End If

            If cbxDetail.SelectedIndex >= 0 Then
                detail_no = cbxDetail.SelectedItem.ListObject
            Else
                detail_no = Nothing
            End If
            DialogResult = Windows.Forms.DialogResult.OK
        End Sub

        Private Sub cbxMaster_SelectionChangeCommitted(ByVal sender As Object, ByVal e As System.EventArgs) Handles cbxMaster.SelectionChangeCommitted
            If cbxMaster.SelectedIndex > -1 Then
                Dim heal_no As String = cbxMaster.Value
                Dim lst = ItemList.Where(Function(p) p.heal_no = heal_no AndAlso Not (p.is_deleted.HasValue AndAlso p.is_deleted.Value)).ToList
                cbxItem.DataSource = lst
                cbxItem.DisplayMember = "tag"
                cbxItem.ValueMember = "heal_item_no"
                master_no = cbxMaster.SelectedItem.ListObject
                lblMaster.Text = heal_no
                lblItem.Text = String.Empty
                lblPart.Text = String.Empty
                lblDetail.Text = String.Empty
            Else
                lblMaster.Text = String.Empty
            End If

        End Sub

        Private Sub cbxItem_SelectionChangeCommitted(ByVal sender As Object, ByVal e As System.EventArgs) Handles cbxItem.SelectionChangeCommitted
            If cbxItem.SelectedIndex > -1 Then
                Dim heal_item_no As String = cbxItem.Value
                lblItem.Text = heal_item_no
                Dim lst = PartList.ToList()
                Dim removeList As New List(Of heal_part)
                For Each item In lst
                    Dim heal_part_no As String = item.heal_part_no
                    Dim cnt = DetailList.Where(Function(p) p.heal_item_no = heal_item_no AndAlso p.heal_part_no = heal_part_no).ToList.Count
                    If cnt > 0 Then
                        item.tag = String.Format("{0} [{1}]", item.item_name, cnt)
                    Else
                        removeList.Add(item)
                    End If
                Next
                For Each item In removeList
                    lst.Remove(item)
                Next
                cbxPart.DataSource = lst
                cbxPart.DisplayMember = "tag"
                cbxPart.ValueMember = "heal_part_no"
                item_no = cbxItem.SelectedItem.ListObject
            End If
        End Sub

        Private _detailList As List(Of heal_detail)
        Public Property DetailList() As List(Of heal_detail)
            Get
                Return _detailList
            End Get
            Set(ByVal value As List(Of heal_detail))
                _detailList = value
            End Set
        End Property

        Private _PartList As List(Of heal_part)
        Public Property PartList() As List(Of heal_part)
            Get
                Return _PartList
            End Get
            Set(ByVal value As List(Of heal_part))
                _PartList = value
            End Set
        End Property

        Private Sub cbxPart_SelectionChangeCommitted(ByVal sender As Object, ByVal e As System.EventArgs) Handles cbxPart.SelectionChangeCommitted
            If cbxPart.SelectedIndex > -1 Then
                Dim heal_part_no As String = cbxPart.Value
                Dim heal_item_no As String = cbxItem.Value
                Dim lst = DetailList.Where(Function(p) p.heal_item_no = heal_item_no AndAlso p.heal_part_no = heal_part_no AndAlso Not (p.is_deleted.HasValue AndAlso p.is_deleted.Value)).ToList
                lblPart.Text = heal_part_no
                cbxDetail.DataSource = lst
                cbxDetail.DisplayMember = "detail_name"
                cbxDetail.ValueMember = "heal_detail_no"
                part_no = cbxPart.SelectedItem.ListObject
            End If
        End Sub

        Private Sub cbxDetail_SelectionChangeCommitted(ByVal sender As Object, ByVal e As System.EventArgs) Handles cbxDetail.SelectionChangeCommitted
            If cbxDetail.SelectedIndex > -1 Then
                detail_no = cbxDetail.SelectedItem.ListObject
                lblDetail.Text = cbxDetail.Value
            End If
        End Sub
    End Class
End Namespace