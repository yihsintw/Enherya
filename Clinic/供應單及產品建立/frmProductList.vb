Imports BeautyBase
Imports BeautyDAL

Public Class frmProductList

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuAdd"
                If Not Emp.Permission("Prod", Emp.enuPermissionType.enable_insert) Then
                    Factory.InsertDeny()
                    Exit Sub
                End If

                Dim frm As New frmProdDetail
                AddHandler frm.FormClosed, AddressOf OnProdDetailClosed

                frm.formMode = frmSup_Detail.enuFormMode.create
                frm.ShowDialog(Me)
            Case "mnuModify"
                If Not Emp.Permission("Prod", Emp.enuPermissionType.enable_modify) Then
                    Factory.ModifyDeny()
                    Exit Sub
                End If

                If UltraGrid1.Selected.Rows.Count > 0 AndAlso UltraGrid1.Selected.Rows(0).Band.ParentBand Is Nothing Then
                    Dim prod_no As String = UltraGrid1.Selected.Rows(0).Cells("prod_no").Value
                    Dim prodObj As BeautyDAL.prod010 = UltraDataSource1.Rows(UltraGrid1.Selected.Rows(0).Index).Tag

                    If prodObj IsNot Nothing Then
                        Dim frm As New frmProdDetail(prodObj)
                        AddHandler frm.FormClosed, AddressOf OnProdDetailClosed

                        frm.formMode = frmSup_Detail.enuFormMode.modfiy
                        frm.Show(Me)
                    End If
                End If
            Case "mnuDelete"
                If Not Emp.Permission("Prod", Emp.enuPermissionType.enable_delete) Then
                    Factory.DeleteDeny()
                    Exit Sub
                End If

                If UltraGrid1.ActiveRow IsNot Nothing AndAlso UltraGrid1.ActiveRow.Band.Key = "prod" Then
                    Dim prodObj As prod010 = UltraGrid1.ActiveRow.Tag
                    If prodObj.need_unify = True Then
                        MessageBox.Show(String.Format("此產品項目[{0}] 由多點庫存管理系統建立,不可刪除", prodObj.prod_name), "系統提示", MessageBoxButtons.OK)
                        Exit Sub
                    End If
                    If MessageBox.Show(String.Format("確定刪除此筆保養品 [{0}] 資料 ??", UltraGrid1.ActiveRow.Cells("prod_name").Value), "刪除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.OK Then
                        Dim prod_no As String = UltraGrid1.Selected.Rows(0).Cells("prod_no").Value
                        Dim rs As BeautyBase.ReturnStatus = BeautyBase.SupFactory.DeleteProduct(prod_no)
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
            Case "列印"
                Dim lst As New List(Of prod010)
                For Each item As UltraDataRow In UltraDataSource1.Rows
                    lst.Add(item.Tag)
                Next
                Dim frm As New ReportViewer(lst, ReportViewer.enuFormName.保養消耗品清單)
                frm.ShowDialog()
        End Select
    End Sub

    Sub OnProdDetailClosed(ByVal sender As Object, ByVal e As FormClosedEventArgs)
        Dim frm As frmProdDetail = sender
        Select Case frm.formMode
            Case frmSup_Detail.enuFormMode.create
                btnFilter.PerformClick()
            Case frmSup_Detail.enuFormMode.modfiy
                If frm.prodObj IsNot Nothing Then
                    Dim prodObj As BeautyDAL.prod010 = frm.prodObj
                    For i As Integer = 0 To UltraDataSource1.Rows.Count - 1
                        If UltraDataSource1.Rows(i).GetCellValue("prod_no") = frm.prodObj.prod_no Then
                            UltraDataSource1.Rows(i).SetCellValue("prod_no", prodObj.prod_no)
                            UltraDataSource1.Rows(i).SetCellValue("prod_name", prodObj.prod_name)
                            UltraDataSource1.Rows(i).SetCellValue("prod_spec", prodObj.prod_spec)
                            UltraDataSource1.Rows(i).SetCellValue("prod_unit", prodObj.prod_unit)
                            UltraDataSource1.Rows(i).SetCellValue("sale_price", prodObj.sale_price)
                            UltraDataSource1.Rows(i).SetCellValue("comment", prodObj.comment)
                            UltraDataSource1.Rows(i).SetCellValue("prod_cat", prodObj.prod_cat)
                            UltraDataSource1.Rows(i).SetCellValue("prod_sub_cat", prodObj.prod_sub_cat)
                            UltraDataSource1.Rows(i).SetCellValue("item_root", prodObj.root_name)

                            Dim qry1 = BeautyBase.SupFactory.GetProdSupByProdNo(prodObj.prod_no)

                            UltraDataSource1.Rows(i).GetChildRows("prod_sup").SetCount(qry1.Count)
                            For j As Integer = 0 To qry1.Count - 1
                                UltraDataSource1.Rows(i).GetChildRows("prod_sup")(j).Tag = qry1(j)
                                With UltraDataSource1.Rows(i).GetChildRows("prod_sup")(j)
                                    .SetCellValue("pkey", qry1(j).pkey)
                                    .SetCellValue("prod_no", qry1(j).prod_no)
                                    .SetCellValue("sup_name", qry1(j).sup_name)
                                    .SetCellValue("sup_prod_no", qry1(j).sup_prod_no)
                                    .SetCellValue("sup_price", qry1(j).sup_price)
                                    .SetCellValue("comment", qry1(j).comment)
                                    .SetCellValue("update_name", qry1(j).update_name)
                                    .SetCellValue("update_date", qry1(j).update_date)
                                End With
                            Next
                            Exit For
                        End If
                    Next
                End If

        End Select
    End Sub

    Sub LoadProd()

    End Sub
    Dim pb As New frmLoadingData
    Private Sub btnFilter_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFilter.Click
        Dim strProdNo As String = txtProdNo.Text & ""
        Dim strProdName As String = txtProdName.Text & ""
        Dim strSpec As String = txtSpec.Text & ""
        Dim dic As New Dictionary(Of String, Object)
        dic.Add("p1", strProdNo)
        dic.Add("p2", strProdName)
        dic.Add("p3", strSpec)
        If Not bwload.IsBusy Then
            pb.ShowLoadingBar()
            bwload.RunWorkerAsync(dic)
        Else
            Factory.ShowBalloonTip("資料正在載入中")
        End If

    End Sub

    Private Sub UltraGrid1_DoubleClickRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles UltraGrid1.DoubleClickRow
        If e.Row.Band.ParentBand Is Nothing Then
            If Not Emp.Permission("Prod", Emp.enuPermissionType.enable_modify) Then
                Factory.ModifyDeny()
                Exit Sub
            End If

            Dim prod_no As String = e.Row.Cells("prod_no").Value
            Dim prodObj As BeautyDAL.prod010 = UltraDataSource1.Rows(e.Row.Index).Tag
            If prodObj IsNot Nothing Then
                Dim frm As New frmProdDetail(prod_no)
                'AddHandler frm.FormClosed, AddressOf OnProdDetailClosed
                frm.formMode = frmProdDetail.enuFormMode.modfiy
                If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                    Select Case frm.formMode
                        Case frmSup_Detail.enuFormMode.create
                            btnFilter.PerformClick()
                        Case frmSup_Detail.enuFormMode.modfiy
                            If frm.prodObj IsNot Nothing Then
                                prodObj = frm.prodObj
                                Dim gr = e.Row
                                Dim dr As UltraDataRow = gr.ListObject
                                With dr
                                    .SetCellValue("prod_no", prodObj.prod_no)
                                    .SetCellValue("prod_name", prodObj.prod_name)
                                    .SetCellValue("prod_spec", prodObj.prod_spec)
                                    .SetCellValue("prod_unit", prodObj.prod_unit)
                                    .SetCellValue("sale_price", prodObj.sale_price)
                                    .SetCellValue("comment", prodObj.comment)
                                    .SetCellValue("prod_cat", prodObj.prod_cat)
                                    .SetCellValue("prod_sub_cat", prodObj.prod_sub_cat)
                                    .SetCellValue("img_id", prodObj.img_id)
                                    .SetCellValue("item_root", prodObj.root_name)
                                    .SetCellValue("safe_stock", prodObj.safe_stock)

                                    .SetCellValue("base_price", prodObj.base_sale_price)
                                    .SetCellValue("sale_item", prodObj.sale_item)
                                    .SetCellValue("critical_item", prodObj.critical_item)
                                    .SetCellValue("need_unify", prodObj.need_unify)
                                    .SetCellValue("special_item", prodObj.special_item)

                                    Dim qry1 = BeautyBase.SupFactory.GetProdSupByProdNo(prodObj.prod_no)
                                    .GetChildRows("prod_sup").SetCount(qry1.Count)
                                    For j As Integer = 0 To qry1.Count - 1
                                        dr.GetChildRows("prod_sup")(j).Tag = qry1(j)
                                        With dr.GetChildRows("prod_sup")(j)
                                            .SetCellValue("pkey", qry1(j).pkey)
                                            .SetCellValue("prod_no", qry1(j).prod_no)
                                            .SetCellValue("sup_name", qry1(j).sup_name)
                                            .SetCellValue("sup_prod_no", qry1(j).sup_prod_no)
                                            .SetCellValue("sup_price", qry1(j).sup_price)
                                            .SetCellValue("comment", qry1(j).comment)
                                            .SetCellValue("update_name", qry1(j).update_name)
                                            .SetCellValue("update_date", qry1(j).update_date)
                                        End With
                                    Next

                                End With

                            End If

                    End Select
                    frm.Dispose()
                End If
            End If
        End If
    End Sub

    Private Sub frmSupplier_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        btnFilter.PerformClick()
    End Sub

    Private Sub UltraGrid1_BeforeRowExpanded(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CancelableRowEventArgs) Handles UltraGrid1.BeforeRowExpanded
        Dim obj As BeautyDAL.prod010 = UltraDataSource1.Rows(e.Row.Index).Tag

        Dim prod_no As String = e.Row.Cells("prod_no").Value

        Dim qry = BeautyBase.SupFactory.GetProdSupByProdNo(prod_no)

        UltraDataSource1.Rows(e.Row.Index).GetChildRows("prod_sup").SetCount(qry.Count)
        For i As Integer = 0 To qry.Count - 1
            With UltraDataSource1.Rows(e.Row.Index).GetChildRows("prod_sup")(i)
                .SetCellValue("pkey", qry(i).pkey)
                .SetCellValue("prod_no", qry(i).prod_no)
                .SetCellValue("sup_name", qry(i).sup_name)
                .SetCellValue("sup_prod_no", qry(i).sup_prod_no)
                .SetCellValue("sup_price", qry(i).sup_price)
                .SetCellValue("comment", qry(i).comment)
                .SetCellValue("update_name", qry(i).update_name)
                .SetCellValue("update_date", qry(i).update_date)
            End With
        Next


    End Sub

    Private Sub UltraGrid1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UltraGrid1.Click

    End Sub

    Private Sub UltraGrid1_ClickCell(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.ClickCellEventArgs) Handles UltraGrid1.ClickCell
    End Sub

    Private Sub bwload_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwload.DoWork
        Dim dic As Dictionary(Of String, Object) = e.Argument
        Dim p1 = dic("p1")
        Dim p2 = dic("p2")
        Dim p3 = dic("p3")
        e.Result = BeautyBase.SupFactory.GetProdList(p1, p2, p3)
    End Sub

    Private Sub bwload_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwload.RunWorkerCompleted
        BeginInvoke(Sub()
                        LoadToBack(e.Result)
                    End Sub)
    End Sub

    Sub LoadToBack(qry As List(Of prod010))
        UltraDataSource1.Rows.SetCount(qry.Count)
        For i As Integer = 0 To qry.Count - 1
            Dim gr = UltraGrid1.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = qry(i)
            dr.Tag = qry(i)
            dr.SetCellValue("prod_no", qry(i).prod_no)
            dr.SetCellValue("prod_name", qry(i).prod_name)
            dr.SetCellValue("prod_spec", qry(i).prod_spec)
            dr.SetCellValue("prod_unit", qry(i).prod_unit)
            dr.SetCellValue("prod_cat", qry(i).root_name)
            dr.SetCellValue("prod_sub_cat", qry(i).prod_sub_cat)
            dr.SetCellValue("sale_price", qry(i).sale_price)
            dr.SetCellValue("comment", qry(i).comment)
            dr.SetCellValue("img_id", qry(i).img_id)
            dr.SetCellValue("item_root", qry(i).root_name)
            dr.SetCellValue("safe_stock", qry(i).safe_stock)

            dr.SetCellValue("base_price", qry(i).base_sale_price)
            If Not qry(i).sale_item.HasValue Then
                qry(i).sale_item = False
            End If
            dr.SetCellValue("sale_item", qry(i).sale_item)
            If Not qry(i).critical_item.HasValue Then
                qry(i).critical_item = False
            End If
            dr.SetCellValue("critical_item", qry(i).critical_item)
            dr.SetCellValue("need_unify", qry(i).need_unify)
            dr.SetCellValue("special_item", qry(i).special_item)

            gr.Update()
        Next

        If qry.Count > 0 Then
            UltraGrid1.Rows(0).Cells(0).Selected = True
        End If
        pb.Hide()
    End Sub

    Private Sub UltraGrid1_Paint(sender As Object, e As PaintEventArgs) Handles UltraGrid1.Paint
        If UltraGrid1.ActiveRow IsNot Nothing AndAlso UltraGrid1.ActiveRow.Band.Key = "prod" Then
            UltraToolbarsManager1.Tools("mnuDelete").SharedProps.Enabled = True
            UltraToolbarsManager1.Tools("mnuModify").SharedProps.Enabled = True
        Else
            UltraToolbarsManager1.Tools("mnuDelete").SharedProps.Enabled = False
            UltraToolbarsManager1.Tools("mnuModify").SharedProps.Enabled = False
        End If

        If UltraGrid1.Rows.Count > 0 Then
            UltraToolbarsManager1.Tools("列印").SharedProps.Enabled = True
        Else
            UltraToolbarsManager1.Tools("列印").SharedProps.Enabled = False
        End If
    End Sub
End Class