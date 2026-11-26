Imports BeautyBase
Imports BeautyDAL
Imports Infragistics.Win.UltraWinDataSource
Imports Infragistics.Win.UltraWinTree
Namespace Selectors
    Public Class frmSelectEdocTreatment

#Region "Properties"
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

        Public Property TreatDocLinkList As List(Of TreatDocLink)

        Public Property FullName As String

        Public Event OnConfirmed(sender As frmSelectEdocTreatment)
        Public Event OnCanceled()

#End Region

        Private Sub frmProdCategory_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            LoadInit()
            LoadComboItems()
        End Sub

        Sub LoadInit()
            MasterList = Treatment.instance.GetHealMasters()
            ItemList = Treatment.instance.GetHealItems()
            PartList = Treatment.instance.GetHealParts(False)
            DetailList = Treatment.instance.GetHealDetails()
            TreatDocLinkList = eDocFactory.instance.GetTreatDocLinkList()
        End Sub

        Sub LoadComboItems()
            Dim mstList = MasterList
            Dim delMaster As New List(Of heal_master)
            For Each item In MasterList
                Dim heal_no As String = item.heal_no
                Dim cnt = TreatDocLinkList.Where(Function(p) p.heal_detail_no.Substring(0, 2) = heal_no).Select(Function(f) f.heal_detail_no).Distinct().Count


                'DetailList.Where(Function(p) p.heal_item_no.Substring(0, 2) = heal_no).ToList().Count
                item.tag = String.Format("{0} {1}[{2}]", item.item_name, item.heal_no, cnt)
                If cnt = 0 Then
                    delMaster.Add(item)
                End If
            Next
            For Each item In delMaster
                MasterList.Remove(item)
            Next

            Dim delItems As New List(Of heal_item)
            For Each item In ItemList
                Dim heal_item_no As String = item.heal_item_no
                Dim cnt = TreatDocLinkList.Where(Function(p) p.heal_detail_no.Substring(0, 5) = heal_item_no).Select(Function(p) p.heal_detail_no).Distinct().Count

                item.tag = String.Format("{0} {1}[{2}]", item.item_name, heal_item_no, cnt)
                If cnt = 0 Then
                    delItems.Add(item)
                End If
            Next

            For Each item In delItems
                ItemList.Remove(item)
            Next

            Dim delDetails As New List(Of heal_detail)
            For Each item In DetailList
                Dim heal_detail_no As String = item.heal_detail_no
                Dim cnt = TreatDocLinkList.Where(Function(p) p.heal_detail_no = heal_detail_no).Select(Function(p) p.FormNum).ToList().Count
                item.tag = String.Format("{0} {1}[{2}]", item.detail_name, item.heal_detail_no, cnt)
                item.tag1 = cnt

                If cnt = 0 Then
                    delDetails.Add(item)
                End If
            Next

            For Each item In delDetails
                DetailList.Remove(item)
            Next

            cbxMaster.DataSource = mstList
            cbxMaster.DisplayMember = "tag"
            cbxMaster.ValueMember = "heal_no"
        End Sub

        Private Sub UltraDataSource1_CellDataUpdated(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinDataSource.CellDataUpdatedEventArgs) Handles UltraDataSource1.CellDataUpdated
            CType(e.Row.Tag, company_type).company_type = e.Row.GetCellValue("company_type")
        End Sub


        Private Sub UltraButton2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
            RaiseEvent OnCanceled()
            Me.Close()
        End Sub

        Private Sub btnSelect_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSelect.Click
            If cbxDetail.SelectedIndex < 0 Then
                MessageBox.Show("第四層(方式)必須選取", "系統提示", MessageBoxButtons.OK)
                Exit Sub
            ElseIf CType(cbxDetail.SelectedItem.ListObject, heal_detail).tag1 = 0 Then
                MessageBox.Show("選取的療程項目尚未作電子表單設定", "系統提示", MessageBoxButtons.OK)
                Exit Sub
            End If

            If cbxMaster.SelectedIndex >= 0 Then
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

            RaiseEvent OnConfirmed(Me)
            Me.Close()
            'DialogResult = Windows.Forms.DialogResult.OK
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
                    Dim cnt = TreatDocLinkList.Where(Function(p) p.heal_detail_no.Substring(0, 5) = heal_item_no AndAlso p.heal_detail_no.Substring(6, 2) = heal_part_no).Select(Function(p) p.heal_detail_no).Distinct().Count
                    If cnt > 0 Then
                        item.tag = String.Format("{0} {1}[{2}]", item.item_name, item.heal_part_no, cnt)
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

        Private Sub cbxPart_SelectionChangeCommitted(ByVal sender As Object, ByVal e As System.EventArgs) Handles cbxPart.SelectionChangeCommitted
            If cbxPart.SelectedIndex > -1 Then
                Dim heal_part_no As String = cbxPart.Value
                Dim heal_item_no As String = cbxItem.Value
                Dim lst = DetailList.Where(Function(p) p.heal_item_no = heal_item_no AndAlso p.heal_part_no = heal_part_no AndAlso Not (p.is_deleted.HasValue AndAlso p.is_deleted.Value)).ToList
                lblPart.Text = heal_part_no
                cbxDetail.DataSource = lst
                cbxDetail.DisplayMember = "tag"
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