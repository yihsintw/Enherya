Imports Infragistics.Win.UltraWinDataSource
Imports BeautyBase

Public Class frm採購收貨單

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuAdd"
                If Not Emp.Permission("Pos", Emp.enuPermissionType.enable_insert) Then
                    Factory.InsertDeny()
                    Exit Sub
                End If

                Dim frm As New frmPurchaseOrder
                AddHandler frm.FormClosed, AddressOf OnPOSDetailClosed

                frm.formMode = frmSup_Detail.enuFormMode.create
                frm.Show(My.Forms.main)
            Case "mnuModify"
                If Not Emp.Permission("Pos", Emp.enuPermissionType.enable_modify) Then
                    Factory.ModifyDeny()
                    Exit Sub
                End If

                If grdResult.Selected.Rows.Count > 0 AndAlso grdResult.Selected.Rows(0).Band.ParentBand Is Nothing Then
                    Dim pos_no As String = grdResult.Selected.Rows(0).Cells("pos_no").Value
                    Dim posObj As BeautyDAL.pos010 = UltraDataSource1.Rows(grdResult.Selected.Rows(0).Index).Tag

                    'If UltraGrid1.Selected.Rows(0).Cells("is_closed").Value Then
                    '    MessageBox.Show(String.Format("此採購單 [{0}] 已結案, 無法修改", UltraGrid1.Selected.Rows(0).Cells("pos_no").Value), "修改提示")
                    '    Exit Sub
                    'End If

                    If posObj IsNot Nothing Then
                        Dim frm As New frmPurchaseOrder
                        frm.posObj = posObj
                        AddHandler frm.FormClosed, AddressOf OnPOSDetailClosed
                        frm.formMode = frmProdDetail.enuFormMode.modfiy
                        frm.Show(My.Forms.main)
                    End If
                End If
            Case "mnuDelete"
                If Not Emp.Permission("Pos", Emp.enuPermissionType.enable_delete) Then
                    Factory.DeleteDeny()
                    Exit Sub
                End If

                If grdResult.Selected.Rows.Count > 0 AndAlso grdResult.Selected.Rows(0).Band.ParentBand Is Nothing Then
                    Dim pos As pos010 = grdResult.ActiveRow.Tag
                    Dim pos_no As String = pos.pos_no
                    Dim recObj As rec010 = SupFactory.GetRecByPosNo(pos_no)

                    If CType(grdResult.ActiveRow.Tag, pos010).from_timei = True Then
                        MessageBox.Show(String.Format("此採購單[{0}] 由多點庫存管理系統產生, 無法刪除", grdResult.Selected.Rows(0).Cells("pos_no").Value), "刪除警告")
                        Exit Sub
                    ElseIf recObj IsNot Nothing Then
                        MessageBox.Show(String.Format("此採購單已經產生收貨單[{0}], 無法刪除" & vbCrLf & "請先移除收貨單後再刪除採購單", recObj.rec_no), "刪除警告")
                        Exit Sub
                    ElseIf grdResult.Selected.Rows(0).Cells("is_closed").Value Then
                        MessageBox.Show(String.Format("此採購單 [{0}] 已結案, 無法刪除", grdResult.Selected.Rows(0).Cells("pos_no").Value), "刪除警告")
                        Exit Sub
                    End If
                    If MessageBox.Show(String.Format("確定刪除此筆採購單 [{0}] ??", grdResult.Selected.Rows(0).Cells("pos_no").Value), "刪除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.OK Then
                        Dim rs As BeautyBase.ReturnStatus = BeautyBase.SupFactory.DeletePOS(pos_no)
                        If rs.IsSuccess Then
                            btnFilter.PerformClick()
                            BeautyBase.Factory.ShowBalloonTip("刪除成功")
                        Else
                            BeautyBase.Factory.ShowBalloonTip(rs.message, "刪除失敗")
                        End If
                    End If
                End If
            Case "mnuClose"
                Me.Close()
            Case "mnuPrint"
                If grdResult.Selected.Rows.Count > 0 AndAlso grdResult.Selected.Rows(0).Band.ParentBand Is Nothing Then
                    Dim pos_no As String = grdResult.Selected.Rows(0).Cells("pos_no").Value
                    Dim posObj As BeautyDAL.pos010 = UltraDataSource1.Rows(grdResult.Selected.Rows(0).Index).Tag
                    Dim frm As New ReportViewer(pos_no, ReportViewer.enuFormName.PurchaseOrder)
                    frm.ShowDialog()
                End If
        End Select
    End Sub

    Sub OnPOSDetailClosed(ByVal sender As Object, ByVal e As FormClosedEventArgs)
        Dim frm As frmPurchaseOrder = sender
        Select Case frm.formMode
            Case frmSup_Detail.enuFormMode.create
                btnFilter.PerformClick()
            Case frmSup_Detail.enuFormMode.modfiy
                If frm.posObj IsNot Nothing Then
                    Dim posObj As BeautyDAL.pos010 = frm.posObj
                    For i As Integer = 0 To UltraDataSource1.Rows.Count - 1
                        If UltraDataSource1.Rows(i).GetCellValue("pos_no") = frm.posObj.pos_no Then
                            UltraDataSource1.Rows(i).Tag = posObj
                            UltraDataSource1.Rows(i).SetCellValue("sup_no", posObj.sup_no)
                            UltraDataSource1.Rows(i).SetCellValue("sup_name", posObj.sup_name)
                            UltraDataSource1.Rows(i).SetCellValue("req_date", posObj.req_date)
                            UltraDataSource1.Rows(i).SetCellValue("purchase_price", posObj.purchase_price)
                            UltraDataSource1.Rows(i).SetCellValue("is_closed", posObj.is_closed)
                            UltraDataSource1.Rows(i).SetCellValue("closed_date", posObj.closed_date)
                            UltraDataSource1.Rows(i).SetCellValue("create_name", posObj.create_name)
                            UltraDataSource1.Rows(i).SetCellValue("update_date", posObj.update_date)
                            UltraDataSource1.Rows(i).SetCellValue("sup_order_no", posObj.sup_order_no)

                            UltraDataSource1.Rows(i).GetChildRows("pos_contact").SetCount(1)
                            With UltraDataSource1.Rows(i).GetChildRows("pos_contact")(0)
                                .SetCellValue("contact", posObj.contact)
                                .SetCellValue("contact_phone_full", posObj.contact_phone_full)
                                .SetCellValue("contact_phone", posObj.contact_phone)
                                .SetCellValue("contact_phone_ext", posObj.contact_phone_ext)
                                .SetCellValue("contact_email", posObj.contact_email)
                            End With
                            Dim pos_no As String = posObj.pos_no
                            Dim qry = BeautyBase.SupFactory.GetPOS_Items(pos_no)
                            UltraDataSource1.Rows(i).GetChildRows("pos_items").SetCount(qry.Count)
                            For j As Integer = 0 To qry.Count - 1
                                With UltraDataSource1.Rows(i).GetChildRows("pos_items")(j)
                                    .SetCellValue("pkey", qry(j).pkey)
                                    .SetCellValue("pos_no", qry(j).pos_no)
                                    .SetCellValue("prod_no", qry(j).prod_no)
                                    .SetCellValue("sup_prod_no", qry(j).sup_prod_no)
                                    .SetCellValue("prod_name", qry(j).prod_name)
                                    .SetCellValue("prod_spec", qry(j).prod_spec)
                                    .SetCellValue("prod_unit", qry(j).prod_unit)
                                    .SetCellValue("unit_price", qry(j).unit_price)
                                    .SetCellValue("qty", qry(j).qty)
                                    .SetCellValue("sub_total", qry(j).sub_total)

                                    .SetCellValue("discount", qry(j).discount)
                                    .SetCellValue("pos_price", qry(j).pos_price)
                                End With
                            Next


                            Exit For
                        End If
                    Next
                End If

        End Select
    End Sub

    Dim pb As New frmLoadingData

    Private Sub btnFilter_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFilter.Click
        Dim dic As New Dictionary(Of String, Object)

        Dim strPosNo As String = txtPosNo.Text & ""
        Dim strSupName As String = txtSupName.Text & ""
        Dim strProdName As String = txtProdName.Text & ""
        Dim intStatus As Integer = cbxStatus.Value
        Dim FromTimei As Boolean = chkFromTimei.Checked

        dic.Add("pos_no", strPosNo)
        dic.Add("sup_name", strSupName)
        dic.Add("prod_name", strProdName)
        dic.Add("status", intStatus)
        dic.Add("from_timei", FromTimei)

        pb.ShowLoadingBar()
        bwLoad.RunWorkerAsync(dic)
    End Sub

    Private Sub UltraGrid1_DoubleClickRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles grdResult.DoubleClickRow
        If e.Row.Band.ParentBand Is Nothing Then
            If Not Emp.Permission("Pos", Emp.enuPermissionType.enable_modify) Then
                Factory.ModifyDeny()
                Exit Sub
            End If

            Dim pos_no As String = e.Row.Cells("pos_no").Value
            Dim posObj As BeautyDAL.pos010 = UltraDataSource1.Rows(e.Row.Index).Tag
            If posObj IsNot Nothing Then
                Dim frm As New frmPurchaseOrder
                frm.posObj = posObj
                AddHandler frm.FormClosed, AddressOf OnPOSDetailClosed
                frm.formMode = frmProdDetail.enuFormMode.modfiy
                frm.Show(My.Forms.main)
            End If
        End If
    End Sub

    Private Sub frmSupplier_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        cbxStatus.Value = 0
        btnFilter.PerformClick()
    End Sub

    Private Sub UltraGrid1_BeforeRowExpanded(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CancelableRowEventArgs) Handles grdResult.BeforeRowExpanded
        Dim gr As UltraGridRow = e.Row
        Dim dr As UltraDataRow = gr.ListObject
        Dim obj As BeautyDAL.pos010 = gr.Tag
        Dim pos_no As String = obj.pos_no

        dr.GetChildRows("pos_contact").SetCount(1)
        With UltraDataSource1.Rows(e.Row.Index).GetChildRows("pos_contact")(0)
            .SetCellValue("contact", obj.contact)
            .SetCellValue("contact_phone_full", obj.contact_phone_full)
            .SetCellValue("contact_phone", obj.contact_phone)
            .SetCellValue("contact_phone_ext", obj.contact_phone_ext)
            .SetCellValue("contact_email", obj.contact_email)
        End With

        If Emp.Permission("PosUnitPrice", Emp.enuPermissionType.enable_access, False) Then
            gr.ChildBands("pos_items").Rows.Band.Columns("unit_price").Hidden = False
            'gr.ChildBands("pos_items").Rows.Band.Columns("sub_total").Hidden = False

            'gr.ChildBands("pos_items").Rows.Band.Columns("discount").Hidden = False
            gr.ChildBands("pos_items").Rows.Band.Columns("pos_price").Hidden = False
        Else
            gr.ChildBands("pos_items").Rows.Band.Columns("unit_price").Hidden = True
            'gr.ChildBands("pos_items").Rows.Band.Columns("sub_total").Hidden = True

            'gr.ChildBands("pos_items").Rows.Band.Columns("discount").Hidden = True
            gr.ChildBands("pos_items").Rows.Band.Columns("pos_price").Hidden = True
        End If

        Dim qry = BeautyBase.SupFactory.GetPOS_Items(pos_no)
        UltraDataSource1.Rows(e.Row.Index).GetChildRows("pos_items").SetCount(qry.Count)
        For i As Integer = 0 To qry.Count - 1
            Dim grr = gr.ChildBands("pos_items").Rows(i)
            Dim drr As UltraDataRow = grr.ListObject
            grr.Tag = qry(i)
            drr.Tag = qry(i)

            With drr
                .SetCellValue("pkey", qry(i).pkey)
                .SetCellValue("pos_no", qry(i).pos_no)
                .SetCellValue("prod_no", qry(i).prod_no)
                .SetCellValue("sup_prod_no", qry(i).sup_prod_no)
                .SetCellValue("prod_name", qry(i).prod_name)
                .SetCellValue("prod_spec", qry(i).prod_spec)
                .SetCellValue("prod_unit", qry(i).prod_unit)
                .SetCellValue("unit_price", qry(i).unit_price)
                .SetCellValue("qty", qry(i).qty)
                If Not qry(i).unit_price.HasValue Then
                    qry(i).unit_price = 0
                End If
                If Not qry(i).sub_total.HasValue Then
                    qry(i).sub_total = qry(i).qty * qry(i).unit_price
                End If
                .SetCellValue("sub_total", qry(i).sub_total)

                If Not qry(i).discount.HasValue Then
                    qry(i).discount = 0
                End If
                If Not qry(i).pos_price.HasValue Then
                    qry(i).pos_price = 0
                End If

                .SetCellValue("discount", qry(i).discount)
                .SetCellValue("pos_price", qry(i).pos_price)

                grr.Cells("rec_qty").Value = qry(i).rec_qty
            End With

            Dim pos_qty = qry(i).qty
            Dim rec_qty = qry(i).rec_qty
            If pos_qty > rec_qty Then
                grr.Cells("btnRec").Value = "收貨"
                grr.Cells("btnRec").Activation = Activation.NoEdit
                grr.Cells("btnRec").ButtonAppearance.BackColor = Drawing.Color.FromArgb(255, 255, 204, 204)
            Else
                grr.Cells("btnRec").Value = "完成"
                grr.Cells("btnRec").Activation = Activation.Disabled
                grr.Cells("btnRec").ButtonAppearance.BackColor = Drawing.Color.FromArgb(255, 204, 204, 204)
            End If

            grr.Update()
        Next
    End Sub

    Private Sub UltraGrid1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles grdResult.Click

    End Sub

    Private Sub UltraGrid1_ClickCell(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.ClickCellEventArgs) Handles grdResult.ClickCell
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

    Private Sub UltraGrid1_ClickCellButton(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdResult.ClickCellButton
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

    Private Sub UltraGrid1_InitializeRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.InitializeRowEventArgs) Handles grdResult.InitializeRow
        If e.Row.Band.ParentBand Is Nothing Then
            If e.Row.GetCellValue("is_closed") IsNot DBNull.Value AndAlso Not e.Row.GetCellValue("is_closed") Then
                e.Row.Cells("btnClosed").ButtonAppearance.ForeColor = Color.FromArgb(255, 0, 0, 0)
            Else
                e.Row.Cells("btnClosed").ButtonAppearance.ForeColor = Color.FromArgb(255, 128, 128, 128)
            End If
        End If
    End Sub

    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        Dim dic As Dictionary(Of String, Object) = e.Argument
        Dim strPosNo As String = dic("pos_no")
        Dim strSupName As String = dic("sup_name")
        Dim strProdName As String = dic("prod_name")
        Dim intStatus As Integer = dic("status")
        Dim FromTimei As Boolean = dic("from_timei")
        e.Result = BeautyBase.SupFactory.GetPOSList(strPosNo, strSupName, strProdName, intStatus, FromTimei)
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim qry As List(Of pos010) = e.Result
                        UltraDataSource1.Rows.Clear()
                        UltraDataSource1.Rows.SetCount(qry.Count)
                        For i As Integer = 0 To qry.Count - 1
                            Dim gr = grdResult.Rows(i)
                            Dim dr As UltraDataRow = gr.ListObject
                            gr.Tag = qry(i)
                            dr.Tag = qry(i)
                            UltraDataSource1.Rows(i).Tag = qry(i)
                            UltraDataSource1.Rows(i).SetCellValue("pos_no", qry(i).pos_no)
                            UltraDataSource1.Rows(i).SetCellValue("sup_no", qry(i).sup_no)
                            UltraDataSource1.Rows(i).SetCellValue("sup_name", qry(i).sup_name)
                            If qry(i).req_date.HasValue Then
                                UltraDataSource1.Rows(i).SetCellValue("req_date", qry(i).req_date.Value.ToString("yyyy/MM/dd"))
                            End If
                            UltraDataSource1.Rows(i).SetCellValue("purchase_price", qry(i).purchase_price)
                            UltraDataSource1.Rows(i).SetCellValue("is_closed", qry(i).is_closed)
                            If qry(i).closed_date.HasValue Then
                                UltraDataSource1.Rows(i).SetCellValue("closed_date", qry(i).closed_date.Value.ToString("yyyy/MM/dd HH:mm:ss"))
                            End If

                            UltraDataSource1.Rows(i).SetCellValue("create_name", qry(i).create_name)
                            UltraDataSource1.Rows(i).SetCellValue("update_date", qry(i).create_date.ToString("yyyy/MM/dd HH:mm:ss"))
                            UltraDataSource1.Rows(i).SetCellValue("sup_order_no", qry(i).sup_order_no)

                            UltraDataSource1.Rows(i).SetCellValue("from_timei", qry(i).from_timei)
                            gr.Cells("btnClosed").Value = IIf(qry(i).is_closed, "已完成", "")
                            'Dim qry1 = BeautyBase.SupFactory.GetProdSupByProdNo(qry(i).pos010_items.Count)
                            UltraDataSource1.Rows(i).GetChildRows("pos_contact").SetCount(1)
                            With UltraDataSource1.Rows(i).GetChildRows("pos_contact")(0)
                                .SetCellValue("contact", qry(i).contact)
                                .SetCellValue("contact_phone_full", qry(i).contact_phone_full)
                                .SetCellValue("contact_phone", qry(i).contact_phone)
                                .SetCellValue("contact_phone_ext", qry(i).contact_phone_ext)
                                .SetCellValue("contact_email", qry(i).contact_email)
                            End With
                            gr.Update()
                        Next

                        If qry.Count > 0 Then
                            grdResult.Rows(0).Cells(0).Selected = True
                        End If

                        pb.Hide()
                    End Sub)
    End Sub
End Class