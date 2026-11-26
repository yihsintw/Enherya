Imports Infragistics.Win.UltraWinListView
Imports Infragistics.Win

Public Class frmSupplierSearch

    Private _sup_no As String
    Public Property sup_no() As String
        Get
            Return _sup_no
        End Get
        Set(ByVal value As String)
            _sup_no = value
        End Set
    End Property


    Private _sup_name As String
    Public Property sup_name() As String
        Get
            Return _sup_name
        End Get
        Set(ByVal value As String)
            _sup_name = value
        End Set
    End Property


    Private Sub lvSupplier_DoubleClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lvSupplier.DoubleClick
        If lvSupplier.SelectedItems.Count > 0 Then
            sup_no = lvSupplier.SelectedItems(0).SubItems("colSupNo").Value 'lvSupplier.SelectedItems(0).Value
            sup_name = lvSupplier.SelectedItems(0).SubItems("colSupName").Value
            DialogResult = Windows.Forms.DialogResult.OK
        End If
    End Sub

    Dim strSupNo As String = ""
    Dim strSupName As String = ""
    Dim strProdNo As String = ""
    Dim strProdName As String = ""
    Dim guidPkeyRoot As Guid = Guid.Empty
    Dim guidCompType As Guid = Guid.Empty
    Private Sub btnFilter_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFilter.Click
        strSupNo = txtSupNo.Text
        strSupName = txtSupName.Text
        strProdNo = txtProdNo.Text
        strProdName = txtProdName.Text
        guidPkeyRoot = cbxCatRoot.Value
        guidCompType = cbxCompanyType.Value
        bwLoad.RunWorkerAsync()
        

    End Sub

    Dim pb As New frmLoadingData
    Sub InitLoad()
        
    End Sub
    Private Sub frmSupplierSearch_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'InitLoad()
        bwInitLoad.RunWorkerAsync()
        'btnFilter.PerformClick()
    End Sub

    Private Sub cbxCatRoot_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxCatRoot.SelectionChangeCommitted
        btnFilter.PerformClick()
    End Sub

    Private Sub cbxCompanyType_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxCompanyType.SelectionChangeCommitted
        btnFilter.PerformClick()
    End Sub

    Private CompanyTypes As New List(Of LookupString)
    Private ProdCategories As New List(Of item_root)
    Private Sub bwInitLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwInitLoad.DoWork
        CompanyTypes = BeautyBase.LookupFactory.GetCompanyType
        CompanyTypes.Insert(0, New BeautyDAL.LookupString() With {.code = Guid.Empty, .descr = "全部"})

        ProdCategories = BeautyBase.SupFactory.GetProdRootCategory()
        ProdCategories.Insert(0, New BeautyDAL.item_root() With {.pkey_root = Guid.Empty, .item_name = "全部"})
    End Sub

    Private Sub bwInitLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwInitLoad.RunWorkerCompleted
        BeginInvoke(Sub()

                        cbxCompanyType.DataSource = CompanyTypes
                        cbxCompanyType.DisplayMember = "descr"
                        cbxCompanyType.ValueMember = "code"
                        cbxCompanyType.Value = Guid.Empty

                        cbxCatRoot.DataSource = ProdCategories
                        cbxCatRoot.DisplayMember = "item_name"
                        cbxCatRoot.ValueMember = "pkey_root"
                        cbxCatRoot.Value = Guid.Empty
                        pb.Hide()

                        pb.ShowLoadingBar()
                        bwLoad.RunWorkerAsync()
                    End Sub)
    End Sub

    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        e.Result = BeautyBase.SupFactory.GetSuppliersByProdInfo(guidCompType, strSupName, strSupNo, guidPkeyRoot, strProdNo, strProdName)
        
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim subItem As UltraListViewItem
                        Dim lvSubItem As UltraListViewSubItem
                        lvSupplier.Items.Clear()
                        For Each item In e.Result
                            lvSubItem = New UltraListViewSubItem() With {.Value = item.sup_no}
                            Dim subItems As New List(Of UltraListViewSubItem)
                            subItems.Add(lvSubItem)
                            lvSubItem = New UltraListViewSubItem() With {.Value = item.company_name}
                            subItems.Add(lvSubItem)

                            subItem = New UltraListViewItem(item.company_type, subItems.ToArray())

                            lvSupplier.Items.Add(subItem)
                        Next
                        pb.Hide()
                    End Sub)
    End Sub
End Class