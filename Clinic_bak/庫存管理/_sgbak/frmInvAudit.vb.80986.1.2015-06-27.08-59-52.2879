Imports BeautyBase
Imports BeautyDAL
Imports Infragistics.Win.UltraWinGrid
Imports Infragistics.Win.UltraWinDataSource

Public Class frmInvAudit
    Const app_code As String = "InvAudit"

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuPrint"
                Dim pkey As Guid = cbxCloseDate.Value
                Dim frm As New ReportViewer(pkey, ReportViewer.enuFormName.InventoryAudit)
                frm.ShowDialog()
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
                            .pkey_closed_date = pkey
                            .prod_no = item.GetCellValue("prod_no") & ""
                            .prod_name = item.GetCellValue("prod_name") & ""
                            .prod_spec = item.GetCellValue("prod_spec") & ""
                            .prod_unit = item.GetCellValue("prod_unit") & ""
                            .qty_closed = item.GetCellValue("qty_closed")
                            .qty_add = item.GetCellValue("qty_add")
                            .qty_remove = item.GetCellValue("qty_remove")
                            If item.GetCellValue("pkey_cat") IsNot DBNull.Value Then
                                .pkey_cat = item.GetCellValue("pkey_cat")
                            End If
                            .bias = IIf(item.GetCellValue("bias") Is DBNull.Value, 0, item.GetCellValue("bias"))
                            .real_stock = item.GetCellValue("real_stock")

                            '.qty_shared = item.GetCellValue("qty_shared")

                            .qty_public = item.Cells("qty_public").Value

                            If item.Cells("avg_price").Value IsNot DBNull.Value Then
                                .avg_price = item.Cells("avg_price").Value
                            End If

                            If item.Cells("qty_used").Value IsNot DBNull.Value Then
                                .qty_used = item.Cells("qty_used").Value
                            End If

                            If item.Cells("qty_instock").Value IsNot DBNull.Value Then
                                .qty_instock = item.Cells("qty_instock").Value
                            End If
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
        Dim qryClose = InvFactory.GetAuditClosedDate()

        Dim lookupObj As New List(Of LookupString)
        For Each item In qryClose
            lookupObj.Add(New LookupString() With {.code = item.pkey_closed_date, .descr = item.closed_date})
        Next
        lookupObj.Insert(0, New LookupString() With {.descr = "--- 目前庫存 ---", .code = Guid.Empty})
        cbxCloseDate.DataSource = lookupObj
        cbxCloseDate.DisplayMember = "descr"
        cbxCloseDate.ValueMember = "code"
        cbxCloseDate.SelectedIndex = 0

        'LoadData(cbxCloseDate.Value)
        pb.ShowProgressBar()
        bwLoad.RunWorkerAsync(cbxCloseDate.Value)
    End Sub

    Sub LoadData(ByVal value As Guid)
        Dim qryProd = InvFactory.GetInvList(value)
        UltraDataSource1.Rows.SetCount(qryProd.Count)
        For i As Integer = 0 To qryProd.Count - 1
            UltraDataSource1.Rows(i).Tag = qryProd(i)
            With UltraDataSource1.Rows(i)
                .SetCellValue("pkey", qryProd(i).pkey)
                .SetCellValue("pkey_closed_date", qryProd(i).pkey_closed_date)
                .SetCellValue("prod_no", qryProd(i).prod_no)
                .SetCellValue("prod_name", qryProd(i).prod_name)
                .SetCellValue("prod_spec", qryProd(i).prod_spec)
                .SetCellValue("prod_unit", qryProd(i).prod_unit)
                .SetCellValue("qty_closed", qryProd(i).qty_closed)
                .SetCellValue("qty_add", qryProd(i).qty_add)
                .SetCellValue("qty_remove", qryProd(i).qty_remove)
                .SetCellValue("bias", qryProd(i).bias)
                .SetCellValue("prod_sub_cat", qryProd(i).prod_sub_cat)
                .SetCellValue("pkey_cat", qryProd(i).pkey_cat)
                .SetCellValue("real_stock", qryProd(i).real_stock)
                '.SetCellValue("qty_shared", qryProd(i).qty_shared)
                .SetCellValue("qty_public", qryProd(i).qty_public)

                .SetCellValue("sale_amount", qryProd(i).sale_amount)
                .SetCellValue("sale_qty", qryProd(i).sale_qty)

                Dim realStock As Integer = .GetCellValue("qty_closed") + .GetCellValue("qty_add") - .GetCellValue("qty_remove")
                .SetCellValue("real_stock", realStock)

                .SetCellValue("avg_price", qryProd(i).avg_price)
            End With
        Next

        Dim intInStock As Integer = 0, intBias As Integer = 0, intRealStock As Int32 = 0
        For Each dr As UltraGridRow In UltraGrid1.Rows
            intInStock = dr.GetCellValue("qty_closed") + dr.GetCellValue("qty_add") - dr.GetCellValue("qty_remove")
            If dr.GetCellValue("bias") Is DBNull.Value Then
                intBias = 0
            Else
                intBias = dr.GetCellValue("bias")
            End If
            intRealStock = intInStock + intBias
            For Each c In dr.Cells
                If c.Column.Key = "real_stock" Then
                    If value = Guid.Empty Then
                        c.TabStop = Infragistics.Win.DefaultableBoolean.True
                        c.SetValue(intRealStock, True)
                        c.Activation = Activation.AllowEdit
                        c.Appearance.BackColor = Color.FromArgb(255, 192, 255, 192)
                    Else
                        c.Appearance.BackColor = Color.FromArgb(255, 255, 255, 255)
                        c.Activation = Activation.NoEdit
                        c.TabStop = Infragistics.Win.DefaultableBoolean.False
                    End If
                Else
                    c.TabStop = Infragistics.Win.DefaultableBoolean.False
                End If
            Next
        Next
    End Sub

    Private Sub cbxCloseDate_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxCloseDate.ValueChanged
        If cbxCloseDate.Items.Count > 0 AndAlso cbxCloseDate.SelectedIndex = 0 Then
            UltraToolbarsManager1.Tools("mnuConfirm").SharedProps.Enabled = True
        Else
            UltraToolbarsManager1.Tools("mnuConfirm").SharedProps.Enabled = False
        End If
    End Sub

    Private Sub btnFind_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFind.Click
        Dim pkey As Guid = cbxCloseDate.Value
        pb.ShowProgressBar()
        bwLoad.RunWorkerAsync(pkey)
    End Sub

    Private Sub UltraButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        UltraGrid1.Rows(2).Selected = True
    End Sub

    Private Sub btnGO_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnGO.Click
        Dim strCriteria As String = Trim(txtCriteria.Text & "")
        If String.IsNullOrEmpty(strCriteria) Then
            Factory.ShowBalloonTip("查詢條件不可空白")
            Exit Sub
        End If
        Dim isFound As Boolean = False
        Dim idx As Integer
        If UltraGrid1.Selected.Rows.Count > 0 Then
            idx = UltraGrid1.Selected.Rows(0).Index + 1
        Else
            idx = 0
        End If
        If rbnProdNo.Checked Then
            For i As Integer = idx To UltraGrid1.Rows.Count - 1
                If (UltraGrid1.Rows(i).GetCellValue("prod_no") & "").ToString().ToLower() = strCriteria.ToLower() Then
                    UltraGrid1.Rows(i).Selected = True
                    isFound = True
                    Exit For
                End If
            Next
        ElseIf rbnProdName.Checked Then
            For i As Integer = idx To UltraGrid1.Rows.Count - 1
                If (UltraGrid1.Rows(i).GetCellValue("prod_name") & "").ToString().ToLower().Contains(strCriteria.ToLower()) Then
                    UltraGrid1.Rows(i).Selected = True
                    isFound = True
                    Exit For
                End If
            Next
        ElseIf rbnProdSpec.Checked Then
            For i As Integer = idx To UltraGrid1.Rows.Count - 1
                If (UltraGrid1.Rows(i).GetCellValue("prod_sub_cat") & "").ToString().ToLower().Contains(strCriteria.ToLower()) Then
                    UltraGrid1.Rows(i).Selected = True
                    isFound = True
                    Exit For
                End If
            Next
        End If
        If isFound = False Then
            Factory.ShowBalloonTip(String.Format("無符合之查詢條件 [{0}]", strCriteria), "查詢提示")
        End If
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
        If e.Row.GetCellValue("qty_add") <= 0 Then
            e.Row.Cells("qty_add").Activation = Activation.Disabled
        End If
        If e.Row.GetCellValue("qty_remove") <= 0 Then
            e.Row.Cells("qty_remove").Activation = Activation.Disabled
        End If
        
        e.Row.Cells("qty_public").Activation = Activation.Disabled


        'e.Row.Cells("real_stock").Value = e.Row.Cells("in_stock").Value
    End Sub

    Private Sub UltraGrid1_BeforeRowExpanded(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CancelableRowEventArgs) Handles UltraGrid1.BeforeRowExpanded
        If e.Row.ParentRow Is Nothing Then
            Dim prod_no As String = e.Row.GetCellValue("prod_no")

        End If

    End Sub

    Private Sub bwLoad_DoWork(ByVal sender As System.Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        Dim pkey As Guid = e.Argument
        'LoadData(pkey)
        e.Result = InvFactory.GetInvList(pkey)
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(ByVal sender As Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        Invoke(New deleLoadBackToMain(AddressOf BacktoMain_Load), e.Result)
    End Sub

    Delegate Sub deleLoadBackToMain(ByVal sender As List(Of sp_get_inv_listResult))

    Sub BacktoMain_Load(ByVal sender As List(Of sp_get_inv_listResult))
        Dim qryProd As List(Of sp_get_inv_listResult) = sender
        Dim obj = qryProd.Where(Function(p) p.prod_no = "1-006").FirstOrDefault
        If obj IsNot Nothing Then
            Dim intRealStock1 = obj.real_stock

        End If
        UltraDataSource1.Rows.SetCount(qryProd.Count)
        For i As Integer = 0 To qryProd.Count - 1
            UltraDataSource1.Rows(i).Tag = qryProd(i)
            With UltraDataSource1.Rows(i)
                .SetCellValue("pkey", qryProd(i).pkey)
                .SetCellValue("pkey_closed_date", qryProd(i).pkey_closed_date)
                .SetCellValue("prod_no", qryProd(i).prod_no)
                .SetCellValue("prod_name", qryProd(i).prod_name)
                .SetCellValue("prod_spec", qryProd(i).prod_spec)
                .SetCellValue("prod_unit", qryProd(i).prod_unit)
                .SetCellValue("qty_closed", qryProd(i).qty_closed)
                .SetCellValue("qty_add", qryProd(i).qty_add)
                .SetCellValue("qty_remove", qryProd(i).qty_remove)
                .SetCellValue("bias", qryProd(i).bias)
                .SetCellValue("prod_sub_cat", qryProd(i).prod_sub_cat)
                .SetCellValue("pkey_cat", qryProd(i).pkey_cat)
                .SetCellValue("real_stock", qryProd(i).real_stock)
                '.SetCellValue("qty_shared", qryProd(i).qty_shared)
                .SetCellValue("qty_public", qryProd(i).qty_public)

                .SetCellValue("sale_amount", qryProd(i).sale_amount)
                .SetCellValue("sale_qty", qryProd(i).sale_qty)

                'Dim realStock As Integer = .GetCellValue("qty_closed") + .GetCellValue("qty_add") - .GetCellValue("qty_remove")
                '.SetCellValue("real_stock", realStock)

                .SetCellValue("avg_price", qryProd(i).avg_price)

                .SetCellValue("qty_used", qryProd(i).qty_used)
                .SetCellValue("qty_instock", qryProd(i).qty_instock)
            End With
        Next

        Dim intInStock As Integer = 0, intBias As Integer = 0, intRealStock As Int32 = 0
        For Each dr As UltraGridRow In UltraGrid1.Rows
            intInStock = dr.GetCellValue("qty_closed") + dr.GetCellValue("qty_add") - dr.GetCellValue("qty_remove")
            If dr.GetCellValue("bias") Is DBNull.Value Then
                intBias = 0
            Else
                intBias = dr.GetCellValue("bias")
            End If
            intRealStock = intInStock + intBias
            For Each c In dr.Cells
                If c.Column.Key = "real_stock" Then
                    If cbxCloseDate.Value = Guid.Empty Then
                        c.TabStop = Infragistics.Win.DefaultableBoolean.True
                        c.SetValue(intRealStock, True)
                        c.Activation = Activation.AllowEdit
                        c.Appearance.BackColor = Color.FromArgb(255, 192, 255, 192)
                    Else
                        c.Appearance.BackColor = Color.FromArgb(255, 255, 255, 255)
                        c.Activation = Activation.NoEdit
                        c.TabStop = Infragistics.Win.DefaultableBoolean.False
                    End If
                Else
                    c.TabStop = Infragistics.Win.DefaultableBoolean.False
                End If
            Next
        Next
        pb.HideProgressBar()
    End Sub

    Private Sub UcProgressBar1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub UltraGrid1_AfterCellUpdate(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles UltraGrid1.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "real_stock"
                Dim qty_used As Integer = e.Cell.Row.Cells("qty_closed").Value + e.Cell.Row.Cells("qty_add").Value - e.Cell.Value
                e.Cell.Row.Cells("qty_used").Value = qty_used
        End Select
    End Sub
End Class