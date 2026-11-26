Public Class frmOrdClaimSearch

    Private Sub UltraTextEditor2_EditorButtonClick(sender As Object, e As Infragistics.Win.UltraWinEditors.EditorButtonEventArgs) Handles txtCustName.EditorButtonClick
        Select Case e.Button.Key
            Case "btnCust"
                Dim frm As New Selectors.frmSelectCustomer
                If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                    Dim cust = frm.returnCustomer
                    txtCustName.Text = cust.cust_name
                    txtCustName.Tag = cust.cust_id
                Else
                    txtCustName.Text = ""
                    txtCustName.Tag = ""
                End If
        End Select
    End Sub

    Private Sub txtClaimName_EditorButtonClick(sender As Object, e As Infragistics.Win.UltraWinEditors.EditorButtonEventArgs) Handles txtClaimName.EditorButtonClick
        Select Case e.Button.Key
            Case "btnEmp"
                Dim frm As New Selectors.frmSelectEmp
                If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                    Dim emp = frm.returnEMP
                    txtClaimName.Text = emp.emp_name
                    txtClaimName.Tag = emp.emp_id
                Else
                    txtClaimName.Text = ""
                    txtClaimName.Tag = ""
                End If
        End Select
    End Sub

    Dim pb As New frmLoadingData
    Private Sub btnFind_Click(sender As Object, e As EventArgs) Handles btnFind.Click
        pb.ShowLoadingBar()
        bwLoad.RunWorkerAsync()
    End Sub

    Private Sub frmOrdClaimSearch_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'btnFind.PerformClick()
    End Sub

    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        Dim OrderNum = txtOrderNum.Text
        Dim CustName = txtCustName.Text
        Dim ClaimName = txtClaimName.Text
        Dim ProdNo = txtProdNo.Text
        Dim ProdName = txtProdName.Text
        e.Result = InvFactory.GetInvOrderClaimList(OrderNum, CustName, ClaimName, ProdNo, ProdName)

    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        LoadGrid(e.Result)
                        pb.Hide()
                    End Sub)
    End Sub

    Sub LoadGrid(lst As List(Of sp_get_inv_orderclaimResult))
        dsData.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim gr = grdList.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = lst(i)
            dr.Tag = lst(i)
            gr.Cells("ClaimDate").Value = lst(i).claim_date.ToString("yyyy/MM/dd HH:mm:ss")
            gr.Cells("ClaimUser").Value = lst(i).claim_name
            gr.Cells("ProdNo").Value = lst(i).prod_no
            gr.Cells("ProdName").Value = lst(i).prod_name
            gr.Cells("ProdSpec").Value = lst(i).prod_spec
            gr.Cells("ProdUnit").Value = lst(i).prod_unit
            If Not lst(i).qty_claim.HasValue Then
                lst(i).qty_claim = 0
            End If
            gr.Cells("ClaimQty").Value = lst(i).qty_claim
            gr.Cells("OrderDate").Value = lst(i).ord_date.ToString("yyyy/MM/dd")
            gr.Cells("OrderNum").Value = lst(i).order_num
            gr.Cells("CustName").Value = lst(i).cust_name
            If Not lst(i).qty_sale.HasValue Then
                lst(i).qty_sale = 0
            End If
            gr.Cells("OrderQty").Value = lst(i).qty_sale
            gr.Update()
        Next
    End Sub

    Private Sub grdList_DoubleClickRow(sender As Object, e As DoubleClickRowEventArgs) Handles grdList.DoubleClickRow
        Select Case e.Row.Band.Key
            Case "Band 0"
                Dim OrderNum = e.Row.Cells("OrderNum").Value
                Dim frm As New frmOrdClaimOperation(OrderNum)
                frm.ShowDialog(Me)
        End Select
    End Sub

    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "關閉"
                Me.Close()
        End Select
    End Sub
End Class