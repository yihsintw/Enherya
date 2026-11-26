Imports Infragistics.Win.UltraWinDataSource
Imports BeautyBase
Imports BeautyDAL

Public Class frmReceiving

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuAdd"
                If Not Emp.Permission("Rec", Emp.enuPermissionType.enable_insert) Then
                    Factory.InsertDeny()
                    Exit Sub
                End If

                Dim frm As New frmReceivingEditor
                AddHandler frm.FormClosed, AddressOf OnReceivingEditorClosed
                frm.formMode = frmSup_Detail.enuFormMode.create
                frm.Show(My.Forms.main)
            Case "mnuModify"
                If Not Emp.Permission("Rec", Emp.enuPermissionType.enable_modify) Then
                    Factory.ModifyDeny()
                    Exit Sub
                End If

                If UltraGrid1.Selected.Rows.Count > 0 AndAlso UltraGrid1.Selected.Rows(0).Band.ParentBand Is Nothing Then
                    Dim rec_no As String = UltraGrid1.Selected.Rows(0).GetCellValue("rec_no")
                    Dim recObj As BeautyDAL.rec010 = UltraDataSource1.Rows(UltraGrid1.Selected.Rows(0).Index).Tag

                    If UltraGrid1.Selected.Rows(0).Cells("is_closed").Value Then
                        MessageBox.Show(String.Format("此收貨單 [{0}] 已送出, 無法修改", UltraGrid1.Selected.Rows(0).Cells("rec_no").Value), "修改警告")
                        Exit Sub
                    End If

                    If recObj IsNot Nothing Then
                        Dim frm As New frmReceivingEditor
                        frm.receivingObj = recObj
                        AddHandler frm.FormClosed, AddressOf OnReceivingEditorClosed
                        frm.formMode = frmProdDetail.enuFormMode.modfiy
                        frm.Show(My.Forms.main)
                    End If
                End If
            Case "mnuDelete"
                If Not Emp.Permission("Rec", Emp.enuPermissionType.enable_delete) Then
                    Factory.DeleteDeny()
                    Exit Sub
                End If

                If DeleteRec() Then
                    btnFilter.PerformClick()
                End If
            Case "mnuClose"
                Me.Close()
            Case "mnuPrint"
                If UltraGrid1.Selected.Rows.Count > 0 AndAlso UltraGrid1.Selected.Rows(0).Band.ParentBand Is Nothing Then
                    Dim rec_no As String = UltraGrid1.Selected.Rows(0).Cells("rec_no").Value
                    Dim recObj As BeautyDAL.rec010 = UltraDataSource1.Rows(UltraGrid1.Selected.Rows(0).Index).Tag
                    Dim frm As New ReportViewer(rec_no, ReportViewer.enuFormName.Receiving)
                    frm.ShowDialog()
                End If
        End Select
    End Sub

    Function DeleteRec() As Boolean
        If UltraGrid1.Selected.Rows.Count > 0 AndAlso UltraGrid1.Selected.Rows(0).Band.ParentBand Is Nothing Then
            Dim gr = UltraGrid1.ActiveRow
            If gr Is Nothing Then
                Return False
            End If
            Dim dc As rec010 = gr.Tag
            If UltraGrid1.Selected.Rows(0).Cells("is_closed").Value Then
                If dc.rec_date.ToString("yyyyMM") <> DateTime.Today.ToString("yyyyMM") Then
                    MessageBox.Show("此收貨單已過庫存盤點月結, 不得刪除", "系統警告", MessageBoxButtons.OK)
                    Return False
                End If
                If MessageBox.Show(String.Format("此收貨單 [{0}] 已結案, 確定刪除?" & vbCrLf & "刪除收貨單會連同將庫存數量移除", UltraGrid1.Selected.Rows(0).Cells("rec_no").Value), "刪除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
                    Return False
                End If
            Else

                If MessageBox.Show(String.Format("確定刪除此筆收貨單 [{0}]?" & vbCrLf & "刪除收貨單會連同將庫存數量移除", gr.GetCellValue("rec_no")), "刪除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
                    Return False
                End If
            End If
            
            Dim rec_no As String = gr.GetCellValue("rec_no")
            Dim rs As BeautyBase.ReturnStatus = BeautyBase.SupFactory.DeleteRec(rec_no)
            If rs.IsSuccess Then
                BeautyBase.Factory.ShowBalloonTip("刪除成功")
                Return True
            Else
                BeautyBase.Factory.ShowBalloonTip(rs.message, "刪除失敗")
                Return False
            End If
        End If
    End Function

    Sub OnReceivingEditorClosed(ByVal sender As Object, ByVal e As FormClosedEventArgs)
        Dim frm As frmReceivingEditor = sender
        If frm.DialogResult = Windows.Forms.DialogResult.OK AndAlso frm.receivingObj IsNot Nothing Then
            Dim recObj As BeautyDAL.rec010 = frm.receivingObj
            Select Case frm.formMode
                Case frmReceivingEditor.enuFormMode.deleted
                    btnFilter.PerformClick()
                Case frmSup_Detail.enuFormMode.create
                    Dim gr = UltraGrid1.Rows.Band.AddNew
                    Dim dr As UltraDataRow = gr.ListObject
                    With dr
                        gr.Tag = recObj
                        .Tag = recObj
                        .SetCellValue("rec_no", recObj.rec_no)
                        .SetCellValue("sup_no", recObj.sup_no)
                        .SetCellValue("sup_name", recObj.sup_name)
                        .SetCellValue("receiver_id", recObj.receiver_id)
                        .SetCellValue("receiver_name", recObj.receiver_name)
                        .SetCellValue("rec_date", recObj.rec_date)
                        .SetCellValue("comment", recObj.comment)
                        .SetCellValue("create_id", recObj.create_id)
                        .SetCellValue("create_date", recObj.create_date)
                        .SetCellValue("create_name", recObj.create_name)
                        .SetCellValue("is_closed", recObj.is_closed)

                        'Dim qry1 = BeautyBase.SupFactory.GetRec_ItemsByRecNo(recObj.rec_no)
                        '.SetCellValue("item_count", qry1.Count)
                        '.GetChildRows("rec_items").SetCount(qry1.Count)
                        'For j As Integer = 0 To qry1.Count - 1
                        '    .GetChildRows("rec_items")(j).Tag = qry1(j)
                        '    .GetChildRows("rec_items")(j).SetCellValue("pkey", qry1(j).pkey)
                        '    .GetChildRows("rec_items")(j).SetCellValue("rec_no", qry1(j).rec_no)
                        '    .GetChildRows("rec_items")(j).SetCellValue("pos_no", qry1(j).pos_no)
                        '    .GetChildRows("rec_items")(j).SetCellValue("pkey_pos010_items", qry1(j).pkey_pos010_items)
                        '    .GetChildRows("rec_items")(j).SetCellValue("prod_no", qry1(j).prod_no)
                        '    .GetChildRows("rec_items")(j).SetCellValue("prod_name", qry1(j).prod_name)
                        '    .GetChildRows("rec_items")(j).SetCellValue("prod_spec", qry1(j).prod_spec)
                        '    .GetChildRows("rec_items")(j).SetCellValue("prod_unit", qry1(j).prod_unit)
                        '    .GetChildRows("rec_items")(j).SetCellValue("qty", qry1(j).qty)
                        'Next
                        gr.Update()
                    End With
                Case frmSup_Detail.enuFormMode.modfiy
                    For i As Integer = 0 To UltraDataSource1.Rows.Count - 1
                        If UltraDataSource1.Rows(i).GetCellValue("rec_no") = recObj.rec_no Then
                            With UltraDataSource1.Rows(i)
                                .Tag = recObj
                                .SetCellValue("rec_no", recObj.rec_no)
                                .SetCellValue("sup_no", recObj.sup_no)
                                .SetCellValue("sup_name", recObj.sup_name)
                                .SetCellValue("receiver_id", recObj.receiver_id)
                                .SetCellValue("receiver_name", recObj.receiver_name)
                                .SetCellValue("rec_date", recObj.rec_date)
                                .SetCellValue("comment", recObj.comment)
                                .SetCellValue("create_id", recObj.create_id)
                                .SetCellValue("create_date", recObj.create_date)
                                .SetCellValue("create_name", recObj.create_name)
                                .SetCellValue("is_closed", recObj.is_closed)
                            End With

                            Dim qry1 = BeautyBase.SupFactory.GetRec_ItemsByRecNo(recObj.rec_no)
                            UltraDataSource1.Rows(i).SetCellValue("item_count", qry1.Count)
                            UltraDataSource1.Rows(i).GetChildRows("rec_items").SetCount(qry1.Count)
                            For j As Integer = 0 To qry1.Count - 1
                                With UltraDataSource1.Rows(i).GetChildRows("rec_items")(j)
                                    .Tag = qry1(j)
                                    .SetCellValue("pkey", qry1(j).pkey)
                                    .SetCellValue("rec_no", qry1(j).rec_no)
                                    .SetCellValue("pos_no", qry1(j).pos_no)
                                    .SetCellValue("pkey_pos010_items", qry1(j).pkey_pos010_items)
                                    .SetCellValue("prod_no", qry1(j).prod_no)
                                    .SetCellValue("prod_name", qry1(j).prod_name)
                                    .SetCellValue("prod_spec", qry1(j).prod_spec)
                                    .SetCellValue("prod_unit", qry1(j).prod_unit)
                                    .SetCellValue("qty", qry1(j).qty)
                                End With
                            Next
                        End If
                    Next
            End Select
            frm.Dispose()
        End If
    End Sub

    Dim pb As New frmLoadingData
    Private Sub btnFilter_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFilter.Click
        Dim strRecNo As String = txtRecNo.Text
        Dim strSupNo As String = txtSupName.Tag
        Dim strProdName As String = txtProdName.Text
        Dim intStatus As Integer = cbxStatus.Value
        Dim pos_no As String = txtPosNo.Text
        Dim params() As Object = {strRecNo, strSupNo, strProdName, intStatus, pos_no}
        If Not bwLoad.IsBusy Then
            pb.ShowLoadingBar()
            bwLoad.RunWorkerAsync(params)
        End If
        

        'If qry.Count > 0 Then
        '    UltraGrid1.Rows(0).Cells(0).Selected = True
        'End If
    End Sub

    Private Sub UltraGrid1_BeforeRowsDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs) Handles UltraGrid1.BeforeRowsDeleted
        If Not Emp.Permission("Rec", Emp.enuPermissionType.enable_delete) Then
            Factory.DeleteDeny()
            e.Cancel = True
            Exit Sub
        End If
        e.DisplayPromptMsg = False
        e.Cancel = Not DeleteRec()
    End Sub

    Private Sub UltraGrid1_DoubleClickRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles UltraGrid1.DoubleClickRow
        If e.Row.Band.ParentBand Is Nothing Then
            If Not Emp.Permission("Rec", Emp.enuPermissionType.enable_modify) Then
                Factory.ModifyDeny()
                Exit Sub
            End If

            Dim rec_no As String = e.Row.Cells("rec_no").Value
            Dim recObj As BeautyDAL.rec010 = UltraDataSource1.Rows(e.Row.Index).Tag
            If recObj IsNot Nothing Then
                Dim frm As New frmReceivingEditor
                frm.receivingObj = recObj
                AddHandler frm.FormClosed, AddressOf OnReceivingEditorClosed
                If e.Row.GetCellValue("is_closed") Then
                    frm.formMode = frmReceivingEditor.enuFormMode.confirmed
                Else
                    frm.formMode = frmReceivingEditor.enuFormMode.modfiy
                End If

                frm.Show(My.Forms.main)
            End If
        End If
    End Sub

    Private Sub frmSupplier_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        InitLoad()
    End Sub

    Sub InitLoad()
        cbxStatus.Value = 0

        btnFilter.PerformClick()
    End Sub

    Private Sub UltraGrid1_BeforeRowExpanded(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CancelableRowEventArgs) Handles UltraGrid1.BeforeRowExpanded
        If Not bwLoadSubItem.IsBusy Then
            pb.ShowLoadingBar()
            bwLoadSubItem.RunWorkerAsync(e.Row)
        End If
        

        'Dim obj As BeautyDAL.pos010 = UltraDataSource1.Rows(e.Row.Index).Tag
        'Dim pos_no As String = obj.pos_no

        'UltraDataSource1.Rows(e.Row.Index).GetChildRows("pos_contact").SetCount(1)
        'With UltraDataSource1.Rows(e.Row.Index).GetChildRows("pos_contact")(0)
        '    .SetCellValue("contact", obj.contact)
        '    .SetCellValue("contact_phone_full", obj.contact_phone_full)
        '    .SetCellValue("contact_phone", obj.contact_phone)
        '    .SetCellValue("contact_phone_ext", obj.contact_phone_ext)
        '    .SetCellValue("contact_email", obj.contact_email)
        'End With

        'Dim qry = BeautyBase.SupFactory.GetPOS_Items(pos_no)
        'UltraDataSource1.Rows(e.Row.Index).GetChildRows("pos_items").SetCount(qry.Count)
        'For i As Integer = 0 To qry.Count - 1
        '    With UltraDataSource1.Rows(e.Row.Index).GetChildRows("pos_items")(i)
        '        .SetCellValue("pkey", qry(i).pkey)
        '        .SetCellValue("pos_no", qry(i).pos_no)
        '        .SetCellValue("prod_no", qry(i).prod_no)
        '        .SetCellValue("sup_prod_no", qry(i).sup_prod_no)
        '        .SetCellValue("prod_name", qry(i).prod_name)
        '        .SetCellValue("prod_spec", qry(i).prod_spec)
        '        .SetCellValue("prod_unit", qry(i).prod_unit)
        '        .SetCellValue("unit_price", qry(i).unit_price)
        '        .SetCellValue("qty", qry(i).qty)
        '        .SetCellValue("sub_total", qry(i).sub_total)
        '    End With
        'Next
    End Sub

    Private Sub UltraGrid1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UltraGrid1.Click

    End Sub

    Private Sub UltraGrid1_ClickCell(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.ClickCellEventArgs) Handles UltraGrid1.ClickCell
        If e.Cell.Row.Band.ParentBand Is Nothing Then
            UltraToolbarsManager1.Tools("mnuModify").SharedProps.Enabled = True
            UltraToolbarsManager1.Tools("mnuDelete").SharedProps.Enabled = True
            UltraToolbarsManager1.Tools("mnuPrint").SharedProps.Enabled = True
        Else
            UltraToolbarsManager1.Tools("mnuModify").SharedProps.Enabled = False
            UltraToolbarsManager1.Tools("mnuDelete").SharedProps.Enabled = False
            UltraToolbarsManager1.Tools("mnuPrint").SharedProps.Enabled = False
        End If

    End Sub

    Private Sub UltraGrid1_ClickCellButton(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles UltraGrid1.ClickCellButton
        If e.Cell.Column.Key = "btnClosed" Then
            Dim pos_no As String = e.Cell.Row.GetCellValue("pos_no")

            For Each item As UltraDataRow In UltraDataSource1.Rows
                If item.GetCellValue("pos_no") = pos_no Then
                    item.SetCellValue("is_closed", Not item.GetCellValue("is_closed"))
                    item.SetCellValue("closed_date", DateTime.Now)

                    If item.Tag IsNot Nothing Then
                        CType(item.Tag, BeautyDAL.pos010).is_closed = item.GetCellValue("is_closed")
                        CType(item.Tag, BeautyDAL.pos010).closed_date = item.GetCellValue("closed_date")
                        Dim rs As BeautyBase.ReturnStatus = BeautyBase.SupFactory.UpdatePOS(CType(item.Tag, BeautyDAL.pos010))
                        If Not rs.IsSuccess Then
                            BeautyBase.Factory.ShowBalloonTip(rs.message)
                        End If
                    End If
                    Exit For
                End If
            Next
        End If
    End Sub

    Private Sub btnSelectSup_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSelectSup.Click
        Dim frm As New frmSupplierSearch
        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            txtSupName.Text = frm.sup_name
            txtSupName.Tag = frm.sup_no
        Else
            txtSupName.Text = ""
            txtSupName.Tag = Nothing
        End If
        frm.Dispose()
    End Sub

    Private Sub UltraDataSource1_RowDeleting(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinDataSource.RowDeletingEventArgs) Handles UltraDataSource1.RowDeleting

    End Sub

    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        Dim params() As Object = e.Argument
        e.Result = SupFactory.GetReceiving(params(0), params(1), params(2), params(3), params(4))

        
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(New MethodInvoker(Sub()
                                          Dim qry As List(Of rec010) = e.Result
                                          UltraDataSource1.Rows.SetCount(qry.Count)
                                          For i As Integer = 0 To qry.Count - 1
                                              Dim gr = UltraGrid1.Rows(i)
                                              Dim dr As UltraDataRow = gr.ListObject
                                              gr.Tag = qry(i)
                                              dr.Tag = qry(i)
                                              With dr
                                                  .Tag = qry(i)
                                                  .SetCellValue("rec_no", qry(i).rec_no)
                                                  .SetCellValue("sup_no", qry(i).sup_no)
                                                  .SetCellValue("sup_name", qry(i).sup_name)
                                                  .SetCellValue("receiver_id", qry(i).receiver_id)
                                                  .SetCellValue("receiver_name", qry(i).receiver_name)
                                                  .SetCellValue("rec_date", qry(i).rec_date)
                                                  .SetCellValue("comment", qry(i).comment)
                                                  .SetCellValue("create_id", qry(i).create_id)
                                                  .SetCellValue("create_date", qry(i).create_date)
                                                  .SetCellValue("create_name", qry(i).create_name)
                                                  .SetCellValue("is_closed", qry(i).is_closed)
                                                  .SetCellValue("item_count", qry(i).item_count)
                                              End With
                                              gr.Update()
                                          Next
                                          pb.Hide()
                                      End Sub))
    End Sub

    Private Sub bwLoadSubItem_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadSubItem.DoWork
        Dim gr As UltraGridRow = e.Argument
        Dim dc As rec010 = gr.Tag
        Dim qry = BeautyBase.SupFactory.GetRec_ItemsByRecNo(dc.rec_no)
        Dim rt() As Object = {gr, qry}
        e.Result = rt
    End Sub

    Private Sub bwLoadSubItem_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadSubItem.RunWorkerCompleted
        BeginInvoke(New MethodInvoker(Sub()
                                          Dim ret() As Object = e.Result
                                          Dim gr As UltraGridRow = ret(0)
                                          Dim qry1 As List(Of rec010_item) = ret(1)
                                          Dim dr As UltraDataRow = gr.ListObject
                                          'dr.SetCellValue("item_count", qry1.Count)
                                          dr.GetChildRows("rec_items").SetCount(qry1.Count)
                                          For j As Integer = 0 To qry1.Count - 1
                                              Dim grr = gr.ChildBands("rec_items").Rows(j)
                                              Dim drr As UltraDataRow = grr.ListObject
                                              grr.Tag = qry1(j)
                                              With drr
                                                  .Tag = qry1(j)
                                                  .SetCellValue("pkey", qry1(j).pkey)
                                                  .SetCellValue("rec_no", qry1(j).rec_no)
                                                  .SetCellValue("pos_no", qry1(j).pos_no)
                                                  .SetCellValue("pkey_pos010_items", qry1(j).pkey_pos010_items)
                                                  .SetCellValue("prod_no", qry1(j).prod_no)
                                                  .SetCellValue("prod_name", qry1(j).prod_name)
                                                  .SetCellValue("prod_spec", qry1(j).prod_spec)
                                                  .SetCellValue("prod_unit", qry1(j).prod_unit)
                                                  .SetCellValue("qty", qry1(j).qty)
                                              End With
                                              grr.Update()
                                          Next
                                          pb.Hide()
                                      End Sub))
    End Sub
End Class