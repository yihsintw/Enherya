Imports BeautyBase
Imports BeautyDAL
Imports Infragistics.Win.UltraWinGrid

Public Class frmReceivingDetail
    Private _ClosedYear As Integer
    Public Property closed_year() As Integer
        Get
            Return _ClosedYear
        End Get
        Set(ByVal value As Integer)
            _ClosedYear = value
        End Set
    End Property
    Private _closed_month As Integer
    Public Property closed_month() As Integer
        Get
            Return _closed_month
        End Get
        Set(ByVal value As Integer)
            _closed_month = value
        End Set
    End Property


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
                Me.Close()
        End Select
    End Sub
    Dim pb As New frmLoadingData
    Private Sub frmReceivingDetail_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If grow IsNot Nothing Then
            Dim prod_no As String = grow.GetCellValue("prod_no")
            Me.Text = String.Format("收貨明細 [{0}]", prod_no)
            txtProdNo.Text = prod_no
            txtProdName.Text = grow.GetCellValue("prod_name") & ""
            txtProdSpec.Text = grow.GetCellValue("prod_spec") & ""
            txtProdUnit.Text = grow.GetCellValue("prod_unit") & ""
            txtQty.Text = grow.GetCellValue("qty_add") & ""
            txtClosedDate.Text = InvFactory.GetLastClosedDate

            If Not bwLoad.IsBusy Then
                pb.ShowLoadingBar()
                bwLoad.RunWorkerAsync()
            End If
            

        End If


    End Sub

    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        Dim prod_no As String = grow.GetCellValue("prod_no")
        e.Result = InvFactory.GetReceivingDetailSinceLastClosed(prod_no, closed_year, closed_month)
        
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(New MethodInvoker(Sub()
                                          Dim qry As List(Of sp_get_inv_receiving_detail_082313Result) = e.Result
                                          Dim gr As UltraGridRow
                                          UltraDataSource1.Rows.SetCount(qry.Count)
                                          Dim item As sp_get_inv_receiving_detail_082313Result
                                          For i As Integer = 0 To qry.Count - 1
                                              item = qry(i)
                                              gr = UltraGrid1.Rows(i)
                                              gr.Tag = item
                                              Dim dr As UltraDataRow = gr.ListObject
                                              dr.Tag = gr.Tag

                                              gr.Cells("rec_no").Value = item.rec_no
                                              gr.Cells("rec_date").Value = item.rec_date.ToString("yyyy/MM/dd HH:mm:ss")
                                              gr.Cells("pos_no").Value = item.pos_no
                                              gr.Cells("company_name").Value = item.company_name
                                              gr.Cells("qty").Value = item.qty
                                              gr.Cells("create_id").Value = item.create_id
                                              gr.Cells("comment").Value = item.comment
                                          Next

                                          pb.Hide()
                                      End Sub))
    End Sub
End Class