Imports BeautyDAL
Imports BeautyBase

Public Class frmCustCatTransfer
    Private _custObj As customer
    Public Property custObj() As Customer
        Get
            Return _custObj
        End Get
        Set(ByVal value As Customer)
            _custObj = value
        End Set
    End Property

    Private _new_cust_id As String
    Public Property new_cust_id() As String
        Get
            Return _new_cust_id
        End Get
        Set(ByVal value As String)
            _new_cust_id = value
        End Set
    End Property

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuClose"
                Me.DialogResult = Windows.Forms.DialogResult.Cancel
            Case "mnuTransfer"
                If cbxNewCat.SelectedIndex < 0 Then
                    MessageBox.Show("請先選取要變更的客戶類別", "系統提示", MessageBoxButtons.OK)
                    Exit Sub
                End If

                Dim new_cust_cat As String = cbxNewCat.Value
                Dim new_cust_cat_name As String = cbxNewCat.Text
                If MessageBox.Show(String.Format("確定要變更至類別 [{0}]", new_cust_cat_name), "類別資料轉換警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
                    Exit Sub
                End If

                Dim cust_id As String = custObj.cust_id
                new_cust_id = CustFactory.instance.TransferCustomerCategory(cust_id, new_cust_cat)

                If Not String.IsNullOrEmpty(new_cust_id) Then
                    Factory.ShowBalloonTip("客戶類別資料轉換成功" & vbCrLf & vbCrLf & "客戶 [" & custObj.cust_name & "]" & vbCrLf & "新的病歷編號為 [" & new_cust_id & "]" & vbCrLf & "新的類別為 [" & new_cust_cat_name & "]")
                    Me.DialogResult = Windows.Forms.DialogResult.OK
                End If
        End Select
    End Sub

    Private Sub frmCustCatTransfer_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        InitLoad()
    End Sub

    Sub InitLoad()
        lblCustName.Text = String.Format("{0} [{1}]", custObj.cust_name, custObj.cust_id)
        lblCustCat.Text = custObj.cust_cat_name
        lblCustCat.Tag = custObj.cat_code
        Dim cust_code As String = custObj.cat_code
        Dim qry = CustFactory.instance.GetCustCategories()
        Dim newCustList = qry.Where(Function(p) p.cat_code <> cust_code).ToList()
        cbxNewCat.DataSource = newCustList
        cbxNewCat.DisplayMember = "cust_cat_name"
        cbxNewCat.ValueMember = "cat_code"
    End Sub
End Class