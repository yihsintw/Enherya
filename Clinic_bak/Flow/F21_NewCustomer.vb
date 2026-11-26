Public Class F21_NewCustomer

    Private Sub F21_NewCustomer_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        InitControls()
        Dim ucCust As New ucCustomer
        AddHandler ucCust.onSendMessage, AddressOf My.Forms.main.onSendMessage
        AddHandler ucCust.onExecuteCompleted, AddressOf onExecuteCompleted
        Me.WindowState = FormWindowState.Maximized
        ucCust.CurrentFormMode = BeautyBase.Factory.enuFormMode.Insert
        pnlContent.Controls.Add(ucCust)
    End Sub

    Sub InitControls()

    End Sub
    Private Sub btnPrevious_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCenter.Click
        NavigateToForm(My.Forms.F11_ExistingCustomer)
    End Sub

    Private Sub btnInsert_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnInsert.Click
        If pnlContent.Controls.Find("ucCustomer", False).Count > 0 Then
            Dim custObj As ucCustomer = pnlContent.Controls.Find("ucCustomer", False)(0)
            custObj.ExecuteAction()
        End If

    End Sub

    Sub onExecuteCompleted(ByVal sender As BeautyDAL.customer, ByVal frmMode As BeautyBase.Factory.enuFormMode, ByVal rs As BeautyBase.ReturnStatus)
        Select Case frmMode
            Case BeautyBase.Factory.enuFormMode.Insert

            Case BeautyBase.Factory.enuFormMode.Edit
                If rs.IsSuccess Then
                    btnInsert.Text = "更新資料"
                    Me.Text = "修改客戶資料"

                Else

                End If
        End Select
        currentFormMode = frmMode
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHome.Click
        NavigateToForm(My.Forms.Root)
    End Sub

    Private Sub btnConsulting_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        NavigateToForm(My.Forms.F22_TreatConsult)
    End Sub
End Class