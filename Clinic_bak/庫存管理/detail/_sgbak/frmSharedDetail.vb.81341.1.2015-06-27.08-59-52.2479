Imports BeautyBase
Imports BeautyDAL
Imports Infragistics.Win.UltraWinGrid

Public Class frmSharedDetail

    Private _grow As UltraGridRow
    Public Property grow() As UltraGridRow
        Get
            Return _grow
        End Get
        Set(ByVal value As UltraGridRow)
            _grow = value
        End Set
    End Property

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuClose"
                DialogResult = Windows.Forms.DialogResult.Cancel
                Me.Close()
        End Select
    End Sub

    Private Sub frmReceivingDetail_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If grow IsNot Nothing Then
            Dim prod_no As String = grow.GetCellValue("prod_no")
            Me.Text = String.Format("公用產品明細 [{0}]", prod_no)
            txtProdNo.Text = prod_no
            txtProdName.Text = grow.GetCellValue("prod_name")
            txtProdSpec.Text = grow.GetCellValue("prod_spec")
            txtProdUnit.Text = grow.GetCellValue("prod_unit")
            txtQty.Text = grow.GetCellValue("qty_shared")


            Dim qry = InvFactory.GetSharedDetail(prod_no)
            Dim dr As UltraGridRow
            UltraDataSource1.Rows.SetCount(qry.Count)
            Dim item As inv_shared_item
            For i As Integer = 0 To qry.Count - 1
                item = qry(i)
                dr = UltraGrid1.Rows(i)
                dr.Tag = item
                dr.Cells("qty").Value = item.qty
                dr.Cells("create_date").Value = item.create_date
                dr.Cells("create_name").Value = item.create_name
                dr.Cells("comment").Value = item.comment
            Next
        End If
    End Sub


    Private _newQty As Integer
    Public Property newQty() As Integer
        Get
            Return _newQty
        End Get
        Set(ByVal value As Integer)
            _newQty = value
        End Set
    End Property

    Private Sub btnChangeQty_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnChangeQty.Click
        newQty = 0
        Dim prod_no As String = txtProdNo.Text
        If Integer.TryParse(txtQty.Text, newQty) Then
            Dim invObj As New inv_shared_item
            With invObj
                .pkey = Guid.NewGuid
                .prod_no = grow.GetCellValue("prod_no")
                .prod_name = grow.GetCellValue("prod_name")
                .prod_spec = grow.GetCellValue("prod_spec")
                .prod_unit = grow.GetCellValue("prod_unit")
                .is_closed = False
                .create_date = DateTime.Now
                .create_id = CurrentUser.instance.LoginInfo.emp_id
                .qty = newQty
                .comment = "調整"
            End With

            Dim rs = InvFactory.UpdateSharedQty(invObj)
            If rs.IsSuccess Then
                DialogResult = Windows.Forms.DialogResult.OK
            Else
                Factory.ShowBalloonTip(rs.message, "調整數量失敗")
            End If
        End If
    End Sub
End Class