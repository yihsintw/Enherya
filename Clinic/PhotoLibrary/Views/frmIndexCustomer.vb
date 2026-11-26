Public Class frmIndexCustomer
    Private Sub UltraButton1_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub
    Private _cust As customer = Nothing
    Public Property cust() As customer
        Get
            Return _cust
        End Get
        Set(ByVal value As customer)
            _cust = value
        End Set
    End Property
    Private Sub btnContinue_Click(sender As Object, e As EventArgs) Handles btnContinue.Click
        If String.IsNullOrEmpty(txtCustName.Text) OrElse cust Is Nothing Then
            MessageBox.Show("必須先選擇要連結的客戶", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        End If
        Me.DialogResult = DialogResult.OK

        'For each item In 
    End Sub

    Private Sub btnFindCustomer_Click(sender As Object, e As EventArgs) Handles btnFindCustomer.Click
        Dim frm As New frm客戶清單
        Dim cust_id As String = ""
        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            If frm.ReturnItem IsNot Nothing Then
                Me.cust = frm.ReturnItem
                cust_id = cust.cust_id
                Dim cust_name As String = cust.cust_name
                txtCustName.Text = cust_name
                txtCustName.Tag = cust_id
            Else
                cust = Nothing
                txtCustName.Text = String.Empty
                txtCustName.Tag = Nothing
            End If
        End If
    End Sub
End Class