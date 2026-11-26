Imports BeautyBase
Imports BeautyDAL
Imports Infragistics.Win.UltraWinDataSource
Imports Infragistics.Win.UltraWinTree
Namespace Selectors

    Public Class frmSelectProdItems


        Private _prodItem As prod010
        Public Property prodItem() As prod010
            Get
                Return _prodItem
            End Get
            Set(ByVal value As prod010)
                _prodItem = value
            End Set
        End Property

        Private _item_root As item_root
        Public Property item_root() As item_root
            Get
                Return _item_root
            End Get
            Set(ByVal value As item_root)
                _item_root = value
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
            InitLoad()
        End Sub

        Sub InitLoad()
            Dim lst = SupFactory.GetBodyProd()
            UltraDataSource1.Rows.SetCount(lst.Count)
            For i As Integer = 0 To lst.Count - 1
                With grdResult.Rows(i)
                    .Tag = lst(i)
                    .Cells("prod_no").Value = lst(i).prod_no
                    .Cells("prod_name").Value = lst(i).prod_name
                    .Cells("sub_cat").Value = lst(i).prod_sub_cat
                    .Cells("prod_spec").Value = lst(i).prod_spec
                    .Cells("prod_unit").Value = lst(i).prod_unit

                    .Update()
                End With
            Next
        End Sub

        Private Sub UltraDataSource1_CellDataUpdated(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinDataSource.CellDataUpdatedEventArgs) Handles UltraDataSource1.CellDataUpdated
        End Sub

        Private Sub UltraGrid1_BeforeRowsDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs)
        End Sub

        Private Sub UltraGrid1_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs)

        End Sub


        Private Sub UltraButton2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
            DialogResult = Windows.Forms.DialogResult.Cancel
        End Sub

        Private Sub grdResult_AfterRowActivate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles grdResult.AfterRowActivate

        End Sub

        Private Sub grdResult_AfterSelectChange(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdResult.AfterSelectChange
            If grdResult.ActiveRow IsNot Nothing Then
                btnSelect.Enabled = True
            Else
                btnSelect.Enabled = False
            End If
        End Sub

        Private Sub btnSelect_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSelect.Click
            If grdResult.ActiveRow IsNot Nothing Then
                prodItem = grdResult.ActiveRow.Tag
                DialogResult = Windows.Forms.DialogResult.OK
            End If
        End Sub

        Private Sub grdResult_DoubleClickRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles grdResult.DoubleClickRow
            If grdResult.ActiveRow IsNot Nothing Then
                prodItem = grdResult.ActiveRow.Tag
                DialogResult = Windows.Forms.DialogResult.OK
            End If
        End Sub
    End Class
End Namespace