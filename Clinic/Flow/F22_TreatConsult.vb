Public Class F22_TreatConsult

    Private Sub F21_NewCustomer_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim ucCust As New ucCustomer
        AddHandler ucCust.onSendMessage, AddressOf My.Forms.main.onSendMessage
        Me.WindowState = FormWindowState.Maximized
        ucCust.CurrentFormMode = BeautyBase.Factory.enuFormMode.Insert
        pnlContent.Controls.Add(ucCust)
    End Sub

    Private Sub btnPrevious_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExistingCustomer.Click
        NavigateToForm(My.Forms.Root)
    End Sub

    Private Sub btnInsert_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If pnlContent.Controls.Find("ucCustomer", False).Count > 0 Then
            Dim custObj As ucCustomer = pnlContent.Controls.Find("ucCustomer", False)(0)
            custObj.ExecuteAction()
        End If

    End Sub


    Private Sub btnOrderConfirm_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnOrderConfirm.Click
        NavigateToForm(My.Forms.F11_ExistingCustomer)
    End Sub
End Class