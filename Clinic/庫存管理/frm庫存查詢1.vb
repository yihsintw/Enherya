Imports BeautyBase
Imports BeautyDAL
Imports Infragistics.Win.UltraWinGrid
Imports Infragistics.Win.UltraWinDataSource

Public Class frm庫存查詢1
    Const app_code As String = "InvAudit"

    Private _InvList As List(Of sp_get_inv_list_newResult)
    Public Property InvList() As List(Of sp_get_inv_list_newResult)
        Get
            Return _InvList
        End Get
        Set(ByVal value As List(Of sp_get_inv_list_newResult))
            _InvList = value
        End Set
    End Property

    Private _InvView As List(Of sp_get_inv_listResult)
    Public Property InvView() As List(Of sp_get_inv_listResult)
        Get
            Return _InvView
        End Get
        Set(ByVal value As List(Of sp_get_inv_listResult))
            _InvView = value
        End Set
    End Property

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "更新分店庫存"
                'Dim yr As Integer = txtYrMon.Year
                'Dim mon As Integer = txtYrMon.Month
                'Dim frm As New frmProcessUpdateBranchInv(yr, mon)
                'If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                '    Factory.ShowBalloonTip("分店庫存更新成功")
                '    If Not String.IsNullOrEmpty(frm.rs.message) Then
                '        MessageBox.Show(frm.rs.message, "連線狀態:", MessageBoxButtons.OK)
                '    End If

                '    LoadData()
                'Else
                '    MessageBox.Show(frm.rs.message, "更新失敗", MessageBoxButtons.OK)
                'End If
            Case "mnuClose"
                Me.Close()
            Case "mnuConfirm"
                UltraGrid1.PerformAction(UltraGridAction.ExitEditMode)

                UltraGrid1.UpdateMode = UpdateMode.OnCellChangeOrLostFocus
                Dim intEmptyRealStock As Integer = 0
                For Each dr As UltraGridRow In UltraGrid1.Rows
                    If dr.GetCellValue("real_stock") Is DBNull.Value Then
                        intEmptyRealStock += 1
                    End If
                Next

                If intEmptyRealStock > 0 Then
                    MessageBox.Show(String.Format("共 {0} 尚未設定實際庫存", intEmptyRealStock.ToString()), "系統提示", MessageBoxButtons.OK)
                    Exit Sub
                End If


                Dim invList As New List(Of inv_closed)
                Dim invObj As inv_closed
                Dim pkey As Guid = Guid.NewGuid

                Dim rs As ReturnStatus = InvFactory.CreateClosedDate(pkey)
                If rs.IsSuccess Then
                    Dim closed_date As String = rs.message
                    For Each item As UltraGridRow In UltraGrid1.Rows
                        invObj = New inv_closed
                        With invObj
                            .pkey = item.GetCellValue("pkey")
                            '.pkey_closed_date = pkey
                            '.prod_no = item.GetCellValue("prod_no") & ""
                            '.prod_name = item.GetCellValue("prod_name") & ""
                            '.prod_spec = item.GetCellValue("prod_spec") & ""
                            '.prod_unit = item.GetCellValue("prod_unit") & ""
                            '.qty_closed = item.GetCellValue("qty_closed")
                            '.qty_add = item.GetCellValue("qty_add")
                            '.qty_remove = item.GetCellValue("qty_remove")
                            'If item.GetCellValue("pkey_cat") IsNot DBNull.Value Then
                            '    .pkey_cat = item.GetCellValue("pkey_cat")
                            'End If
                            '.bias = IIf(item.GetCellValue("bias") Is DBNull.Value, 0, item.GetCellValue("bias"))
                            '.real_stock = item.GetCellValue("real_stock")

                            ''.qty_shared = item.GetCellValue("qty_shared")

                            '.qty_public = item.Cells("qty_public").Value

                            'If item.Cells("avg_price").Value IsNot DBNull.Value Then
                            '    .avg_price = item.Cells("avg_price").Value
                            'End If

                            'If item.Cells("qty_used").Value IsNot DBNull.Value Then
                            '    .qty_used = item.Cells("qty_used").Value
                            'End If

                            'If item.Cells("qty_instock").Value IsNot DBNull.Value Then
                            '    .qty_instock = item.Cells("qty_instock").Value
                            'End If
                        End With
                        invList.Add(invObj)
                    Next

                    rs = InvFactory.InsertInv_Closed(invList)
                    If rs.IsSuccess Then
                        Factory.ShowBalloonTip("盤點結算確認")
                        'Dim lst As List(Of LookupString) = cbxCloseDate.DataSource
                        'lst.Add(New LookupString With {.descr = closed_date, .code = pkey})
                        InitLoad()
                    Else
                        InvFactory.DeleteClosedDate(pkey)
                        Factory.ShowBalloonTip("新增盤點明細失敗", "新增失敗")
                    End If
                Else
                    Factory.ShowBalloonTip("新增盤點日期失敗", "新增失敗")
                End If
        End Select
    End Sub

    Private Sub frmInvAudit_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        InitLoad()
    End Sub

    Sub InitLoad()
        '取得月結日期
        txtYrMon.Year = DateTime.Today.Year
        txtYrMon.Month = DateTime.Today.Month

        LoadData()
    End Sub

    Sub LoadData()
        If txtYrMon.DataValue IsNot Nothing Then
            Dim yr = txtYrMon.Year
            Dim mon = txtYrMon.Month
            Dim qry = InvFactory.GetInvClosedDate(yr, mon)
            If DateTime.Today.Year = yr AndAlso DateTime.Today.Month = mon Then
                pnlClosedInfo.Visible = False
            Else
                pnlClosedInfo.Visible = True
                If qry IsNot Nothing Then
                    If qry.closed_date.HasValue Then
                        lblSystemClosedDate.Text = qry.closed_date.Value.ToString("yyyy/MM/dd HH:mm:ss")
                    End If
                    If qry.audit_date.HasValue Then
                        lblAuditDate.Text = qry.audit_date.Value.ToString("yyyy/MM/dd HH:mm:ss")
                    End If
                End If
            End If
            If qry IsNot Nothing Then
                If qry.update_date.HasValue Then
                    lblUpdateDate.Text = qry.update_date.Value.ToString("yyyy/MM/dd HH:mm:ss")
                End If
            End If
            Dim dic As New Dictionary(Of String, Object)
            dic.Add("yr", yr)
            dic.Add("mon", mon)
            pb.ShowProgressBar()
            bwLoad.RunWorkerAsync(dic)
        End If
    End Sub
    Private Sub btnFind_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFind.Click
        LoadData()
    End Sub

    Private Sub UltraButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        UltraGrid1.Rows(2).Selected = True
    End Sub



    Private Sub UltraGrid1_ClickCellButton(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles UltraGrid1.ClickCellButton
        If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_modify, True) Then
            Exit Sub
        End If


        Select Case e.Cell.Column.Key
            Case "qty_add"
                Dim frm As New frmReceivingDetail
                frm.grow = e.Cell.Row
                frm.ShowDialog(Me)
            Case "qty_remove"
                Dim frm As New frmClaimDetail
                frm.grow = e.Cell.Row
                frm.ShowDialog(Me)
            Case "qty_shared"
                Dim frm As New frmSharedDetail
                frm.grow = e.Cell.Row
                If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                    e.Cell.Row.Cells("qty_shared").Value = frm.newQty
                End If
                frm.Dispose()
        End Select
    End Sub

    Private Sub UltraGrid1_InitializeRow(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.InitializeRowEventArgs) Handles UltraGrid1.InitializeRow

    End Sub

    Private Sub UltraGrid1_BeforeRowExpanded(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CancelableRowEventArgs) Handles UltraGrid1.BeforeRowExpanded
        If e.Row.ParentRow Is Nothing Then
            Dim prod_no As String = e.Row.GetCellValue("prod_no")

        End If

    End Sub

    Private Sub bwLoad_DoWork(ByVal sender As System.Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        Dim dic As Dictionary(Of String, Object) = e.Argument
        Dim yr As Integer = dic("yr")
        Dim mon As Integer = dic("mon")
        e.Result = InvFactory.GetInvList(yr, mon)
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(ByVal sender As Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        BacktoMain_Load(e.Result)
                    End Sub)
    End Sub

    Sub LoadGrid()
        Dim prod_no As String = Trim(txtProdNo.Text & "").ToUpper
        Dim critical_item = chkCriticalItem.Checked
        Dim qryProd As List(Of sp_get_inv_list_newResult) = InvList.Where(Function(p) _
                                                                           (prod_no = "" OrElse p.prod_no.ToUpper().Contains(prod_no)) _
                                                                           AndAlso (critical_item = False _
                                                                                    OrElse (p.critical_item.HasValue AndAlso p.critical_item = True))).ToList
        UltraDataSource1.Rows.SetCount(qryProd.Count)
        For i As Integer = 0 To qryProd.Count - 1
            Dim gr As UltraGridRow = UltraGrid1.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = qryProd(i)
            dr.Tag = qryProd(i)
            With dr
                .SetCellValue("pkey", qryProd(i).pkey)
                .SetCellValue("critical_item", qryProd(i).critical_item)
                .SetCellValue("prod_no", qryProd(i).prod_no)
                .SetCellValue("prod_name", qryProd(i).prod_name)
                .SetCellValue("prod_spec", qryProd(i).prod_spec)
                .SetCellValue("prod_unit", qryProd(i).prod_unit)
                .SetCellValue("root_name", qryProd(i).root_name)
                .SetCellValue("cat_name", qryProd(i).prod_sub_cat)

                .SetCellValue("start_qty", qryProd(i).qty_closed)
                .SetCellValue("add_qty", qryProd(i).qty_add)
                .SetCellValue("claim_qty", qryProd(i).qty_remove)
                .SetCellValue("end_qty", qryProd(i).qty_instock)
            End With
        Next
        UltraGrid1.Update()
    End Sub

    Sub BacktoMain_Load(ByVal sender As List(Of sp_get_inv_list_newResult))
        InvList = sender
        LoadGrid()
        pb.HideProgressBar()
    End Sub

    Private Sub UltraGrid1_AfterCellUpdate(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles UltraGrid1.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "real_stock"
                Dim qty_used As Integer = e.Cell.Row.Cells("qty_closed").Value + e.Cell.Row.Cells("qty_add").Value - e.Cell.Value
                e.Cell.Row.Cells("qty_used").Value = qty_used
        End Select
    End Sub

    Private Sub txtProdNo_TextChanged(sender As Object, e As EventArgs) Handles txtProdNo.TextChanged
        LoadGrid()
    End Sub

    Private Sub chkCriticalItem_CheckedChanged(sender As Object, e As EventArgs) Handles chkCriticalItem.CheckedChanged
        LoadGrid()
    End Sub

    Private Sub txtYrMon_CurrentValueChanged(sender As Object) Handles txtYrMon.CurrentValueChanged
        Dim yr = txtYrMon.Year
        Dim mon = txtYrMon.Month
        If DateTime.Today.Year = yr AndAlso DateTime.Today.Month = mon Then
            UltraToolbarsManager1.Tools("更新分店庫存").SharedProps.Visible = True
        Else
            UltraToolbarsManager1.Tools("更新分店庫存").SharedProps.Visible = False
        End If
    End Sub
End Class