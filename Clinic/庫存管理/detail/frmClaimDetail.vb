Imports BeautyBase
Imports BeautyDAL
Imports Infragistics.Win.UltraWinGrid

Public Class frmClaimDetail

    Private _grow As UltraGridRow
    Public Property grow() As UltraGridRow
        Get
            Return _grow
        End Get
        Set(ByVal value As UltraGridRow)
            _grow = value
        End Set
    End Property

    Private _closed_year As Integer
    Public Property closed_year() As Integer
        Get
            Return _closed_year
        End Get
        Set(ByVal value As Integer)
            _closed_year = value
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


    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuClose"
                Me.Close()
            Case "刪除"
                If UltraGrid1.ActiveRow IsNot Nothing Then
                    UltraGrid1.ActiveRow.Delete(False)
                End If
        End Select
    End Sub

    Dim pb As New frmLoadingData
    Private Sub frmReceivingDetail_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If grow IsNot Nothing Then
            Dim prod_no As String = grow.GetCellValue("prod_no")
            Me.Text = String.Format("領料明細 [{0}]", prod_no)
            txtProdNo.Text = prod_no
            txtProdName.Text = grow.GetCellValue("prod_name") & ""
            txtProdSpec.Text = grow.GetCellValue("prod_spec") & ""
            txtProdUnit.Text = grow.GetCellValue("prod_unit") & ""
            txtQty.Text = grow.GetCellValue("qty_remove") & ""
            txtClosedDate.Text = InvFactory.GetLastClosedDate

            If Not bwLoad.IsBusy Then
                pb.ShowLoadingBar()
                bwLoad.RunWorkerAsync()
            End If

        End If


    End Sub

    Private IsInventoryDateClosed As Boolean = False
    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        Dim prod_no As String = grow.GetCellValue("prod_no")
        e.Result = InvFactory.GetClaimDetailSinceLastClosed(prod_no, closed_year, closed_month)
        Dim qryClosed = InvFactory.GetInvClosedDate(closed_year, closed_month)
        If qryClosed IsNot Nothing Then
            If qryClosed.closed_date.HasValue Then
                IsInventoryDateClosed = True
            End If
        End If
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(New MethodInvoker(Sub()
                                          Dim qry As List(Of sp_get_inv_claim_detail_082313Result) = e.Result
                                          Dim gr As UltraGridRow
                                          UltraDataSource1.Rows.SetCount(qry.Count)
                                          For i As Integer = 0 To qry.Count - 1
                                              gr = UltraGrid1.Rows(i)
                                              Dim dr As UltraDataRow = gr.ListObject
                                              dr.Tag = qry(i)
                                              gr.Tag = qry(i)
                                              gr.Cells("qty").Value = qry(i).qty
                                              gr.Cells("is_shared").Value = qry(i).is_shared
                                              gr.Cells("create_date").Value = qry(i).create_date.ToString("yyyy/MM/dd HH:mm:ss")
                                              gr.Cells("create_name").Value = qry(i).create_name
                                              gr.Cells("comment").Value = qry(i).comment
                                              gr.Cells("order_num").Value = qry(i).order_num
                                              gr.Update()
                                          Next
                                          UltraGrid1.EndUpdate()

                                          pb.Hide()
                                      End Sub))
    End Sub
    Public Event OnRowsDeleted()
    Private Sub UltraGrid1_AfterRowsDeleted(sender As Object, e As EventArgs) Handles UltraGrid1.AfterRowsDeleted
        RaiseEvent OnRowsDeleted()
    End Sub

    Private Sub UltraGrid1_AfterSelectChange(sender As Object, e As AfterSelectChangeEventArgs) Handles UltraGrid1.AfterSelectChange
    End Sub

    Private Sub UltraGrid1_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles UltraGrid1.BeforeRowsDeleted
        e.DisplayPromptMsg = False
        Dim lst = e.Rows.Where(Function(p) (CType(p.Tag, sp_get_inv_claim_detail_082313Result).comment & "").Contains("領貨:保養品/消耗品")).Select(Function(p) CType(p.Tag, sp_get_inv_claim_detail_082313Result)).ToList
        If lst.Count > 0 Then
            If MessageBox.Show(String.Format("確定移除 [{0}] 個領貨?", lst.Count), "移除警告", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.No Then
                e.Cancel = True
                Exit Sub
            End If

            Dim rs = InvFactory.DeleteInv010s(lst, "領貨刪除")
            If rs.IsSuccess Then
                Factory.ShowBalloonTip("移除成功")
            Else
                MessageBox.Show(rs.message, "移除失敗", MessageBoxButtons.OK)
                e.Cancel = True
            End If
        Else
            MessageBox.Show("非保養品/消耗品領貨 不得由此移除", "系統警告", MessageBoxButtons.OK)
            e.Cancel = True
        End If
    End Sub

    Private Sub UltraGrid1_Paint(sender As Object, e As PaintEventArgs) Handles UltraGrid1.Paint
        If UltraGrid1.ActiveRow IsNot Nothing Then
            UltraToolbarsManager1.Tools("刪除").SharedProps.Enabled = True
            Dim dc As sp_get_inv_claim_detail_082313Result = UltraGrid1.ActiveRow.Tag
            If IsInventoryDateClosed = True Then
                UltraToolbarsManager1.Tools("刪除").SharedProps.Enabled = False
            Else
                Dim selectedList = UltraGrid1.Selected.Rows
                If selectedList.Count > 0 Then
                    Dim HasItem As Boolean = False
                    For Each item As UltraGridRow In selectedList
                        If (CType(item.Tag, sp_get_inv_claim_detail_082313Result).comment & "").Contains("領貨:保養品/消耗品") Then
                            HasItem = True
                            Exit For
                        End If
                    Next
                    If HasItem Then
                        UltraToolbarsManager1.Tools("刪除").SharedProps.Enabled = True
                    Else
                        UltraToolbarsManager1.Tools("刪除").SharedProps.Enabled = False
                    End If
                Else
                    UltraToolbarsManager1.Tools("刪除").SharedProps.Enabled = False
                End If
                
            End If
            
        Else
            UltraToolbarsManager1.Tools("刪除").SharedProps.Enabled = False
        End If
    End Sub
End Class