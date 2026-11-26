Imports BeautyBase
Imports BeautyDAL


Public Class frmItemSelect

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

    Private _prod_sup As v_prod_sup
    Public Property prodSupObj() As v_prod_sup
        Get
            Return _prod_sup
        End Get
        Set(ByVal value As v_prod_sup)
            _prod_sup = value
        End Set
    End Property

    Private Sub UltraGrid1_DoubleClickRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles UltraGrid1.DoubleClickRow
        If e.Row IsNot Nothing Then
            prodSupObj = UltraDataSource1.Rows(e.Row.Index).Tag
            DialogResult = Windows.Forms.DialogResult.OK
        End If
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        DialogResult = Windows.Forms.DialogResult.Cancel
    End Sub

    Private prod_no As String = "", prod_name As String = ""
    Dim pb As frmLoadingData = My.Forms.frmLoadingData
    Private Sub btnFind_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFind.Click
        prod_no = txtProdNo.Text
        prod_name = txtProdName.Text
        pb.ShowLoadingBar()
        bwLoad.RunWorkerAsync()
    End Sub

    Private Sub frmItemSelect_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If pb IsNot Nothing Then
            pb.Hide()
            pb.Dispose()
        End If
    End Sub

    Private Sub frmItemSelect_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If String.IsNullOrEmpty(sup_no) Then
            Factory.ShowBalloonTip("尚未提供廠商編號")
            Me.DialogResult = Windows.Forms.DialogResult.Cancel
            Exit Sub
        End If

        If Emp.Permission("PosUnitPrice", Emp.enuPermissionType.enable_access, False) Then
            UltraGrid1.Rows.Band.Columns("sup_price").Hidden = False
        Else
            UltraGrid1.Rows.Band.Columns("sup_price").Hidden = True
        End If

        btnFind.PerformClick()
    End Sub

    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        e.Result = SupFactory.GetProdListBySupplier(sup_no, prod_no, prod_name, "")
        
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim qry As List(Of v_prod_sup) = e.Result
                        UltraDataSource1.Rows.SetCount(qry.Count)
                        For i As Integer = 0 To qry.Count - 1
                            UltraDataSource1.Rows(i).Tag = qry(i)
                            With UltraDataSource1.Rows(i)
                                .SetCellValue("prod_no", qry(i).prod_no)
                                .SetCellValue("prod_name", qry(i).prod_name)
                                .SetCellValue("prod_spec", qry(i).prod_spec)
                                .SetCellValue("prod_unit", qry(i).prod_unit)
                                .SetCellValue("comment", qry(i).comment)
                                .SetCellValue("sup_prod_no", qry(i).sup_prod_no)
                                .SetCellValue("sup_price", qry(i).sup_price)
                                .SetCellValue("cat_root", qry(i).cat_root)
                                .SetCellValue("cat_sub", qry(i).cat_sub)
                            End With
                        Next
                        UltraGrid1.DisplayLayout.Bands(0).Columns("prod_no").SortIndicator = SortIndicator.Ascending
                        pb.Hide()
                    End Sub)
    End Sub
End Class