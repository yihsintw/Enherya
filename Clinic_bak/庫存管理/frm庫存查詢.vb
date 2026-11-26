Imports BeautyBase
Imports BeautyDAL
Imports Infragistics.Win.UltraWinGrid
Imports Infragistics.Win.UltraWinDataSource

Public Class frm庫存查詢
    Const app_code As String = "InvQuery"

    Private _YrProperty As Integer
    Public Property YrProperty() As Integer
        Get
            Return _YrProperty
        End Get
        Set(ByVal value As Integer)
            _YrProperty = value
        End Set
    End Property
    Private _MonProperty As Integer
    Public Property MonProperty() As Integer
        Get
            Return _MonProperty
        End Get
        Set(ByVal value As Integer)
            _MonProperty = value
        End Set
    End Property

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuPrint"
                Dim pkey As String = cbxCloseDate.Value
                Dim frm As New ReportViewer(pkey, ReportViewer.enuFormName.InventoryAudit)
                frm.ShowDialog()
            Case "mnuClose"
                Me.Close()
            Case "mnuConfirm"
                grdResult.PerformAction(UltraGridAction.ExitEditMode)

                grdResult.UpdateMode = UpdateMode.OnCellChangeOrLostFocus
                Dim intEmptyRealStock As Integer = 0
                For Each dr As UltraGridRow In grdResult.Rows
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
                    For Each item As UltraGridRow In grdResult.Rows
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

    Private Sub frm庫存查詢_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        loadingbar.Hide()
        bwLoad = Nothing
        bwLoadInit = Nothing
    End Sub

    Private Sub frmInvAudit_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        InitLoad()
    End Sub

    Sub InitLoad()

        Dim lookupObj = InvFactory.Get月結月份()

        cbxCloseDate.DataSource = lookupObj
        cbxCloseDate.DisplayMember = "descr"
        cbxCloseDate.ValueMember = "code"
        cbxCloseDate.SelectedIndex = 0

        btnFind.PerformClick()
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
        For Each dr As UltraGridRow In grdResult.Rows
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
        Dim YrMon As String = cbxCloseDate.Value
        Dim obj As LookupString = cbxCloseDate.SelectedItem.ListObject
        Dim InvClosedDate = CType(obj.Tag, inv_closed_date)
        Dim svrDate = Factory.ServerDateTime
        If YrMon = svrDate.ToString("yyyyMM") Then
            YrProperty = svrDate.Year
            MonProperty = svrDate.Month
        Else
            If InvClosedDate IsNot Nothing Then
                YrProperty = InvClosedDate.closed_date.Value.Year
                MonProperty = InvClosedDate.closed_date.Value.Month
            End If
        End If

        loadingbar.ShowLoadingBar()
        bwLoad.RunWorkerAsync(YrMon)
    End Sub

    Private Sub UltraButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        grdResult.Rows(2).Selected = True
    End Sub

    Private Sub btnGO_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnGO.Click
        Dim strCriteria As String = Trim(txtCriteria.Text & "")
        If String.IsNullOrEmpty(strCriteria) Then
            Factory.ShowBalloonTip("查詢條件不可空白")
            Exit Sub
        End If
        Dim isFound As Boolean = False
        Dim idx As Integer
        If grdResult.Selected.Rows.Count > 0 Then
            idx = grdResult.Selected.Rows(0).Index + 1
        Else
            idx = 0
        End If
        If rbnProdNo.Checked Then
            For i As Integer = idx To grdResult.Rows.Count - 1
                If (grdResult.Rows(i).GetCellValue("prod_no") & "").ToString().ToLower() = strCriteria.ToLower() Then
                    grdResult.Rows(i).Selected = True
                    grdResult.Rows(i).Activated = True
                    isFound = True
                    Exit For
                End If
            Next
        ElseIf rbnProdName.Checked Then
            For i As Integer = idx To grdResult.Rows.Count - 1
                If (grdResult.Rows(i).GetCellValue("prod_name") & "").ToString().ToLower().Contains(strCriteria.ToLower()) Then
                    grdResult.Rows(i).Selected = True
                    grdResult.Rows(i).Activated = True
                    isFound = True
                    Exit For
                End If
            Next
        ElseIf rbnProdSpec.Checked Then
            For i As Integer = idx To grdResult.Rows.Count - 1
                If (grdResult.Rows(i).GetCellValue("prod_sub_cat") & "").ToString().ToLower().Contains(strCriteria.ToLower()) Then
                    grdResult.Rows(i).Selected = True
                    grdResult.Rows(i).Activated = True
                    isFound = True
                    Exit For
                End If
            Next
        End If
        If isFound = False Then
            Factory.ShowBalloonTip(String.Format("無符合之查詢條件 [{0}]", strCriteria), "查詢提示")
        End If
    End Sub

    Private Sub UltraGrid1_ClickCellButton(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdResult.ClickCellButton
        Select Case e.Cell.Row.Band.Key
            Case "Band 0"
                Select Case e.Cell.Column.Key
                    Case "exp_month"
                        If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_modify, True) Then
                            Exit Sub
                        End If

                        Dim frm As New frm有效期設定(YrProperty, MonProperty, e.Cell.Row.Tag, InvClosedDate)
                        If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
                            Dim min_item = frm.GetMinItem
                            If min_item IsNot Nothing Then
                                e.Cell.Value = String.Format("{0}年{1}月", min_item.exp_yr, min_item.exp_mon.ToString().PadLeft(2, "0"))
                                e.Cell.Row.Cells("exp_qty").Value = min_item.qty
                            Else
                                e.Cell.Value = ""
                                e.Cell.Row.Cells("exp_qty").Value = DBNull.Value
                            End If
                            e.Cell.Row.Update()
                        End If
                    Case "qty_add"
                        Dim frm As New frmReceivingDetail
                        frm.closed_year = YrProperty
                        frm.closed_month = MonProperty
                        frm.grow = e.Cell.Row
                        frm.ShowDialog(Me)
                    Case "qty_remove"
                        Dim frm As New frmClaimDetail
                        frm.closed_year = YrProperty
                        frm.closed_month = MonProperty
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
        End Select
        
    End Sub

    Private Sub UltraGrid1_InitializeRow(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.InitializeRowEventArgs) Handles grdResult.InitializeRow

        If e.Row.Cells("qty_add").Value IsNot DBNull.Value AndAlso e.Row.Cells("qty_add").Value > 0 Then
            e.Row.Cells("qty_add").Activation = Activation.NoEdit
        Else
            e.Row.Cells("qty_add").Activation = Activation.Disabled
        End If



        If e.Row.Cells("qty_remove").Value IsNot DBNull.Value AndAlso e.Row.Cells("qty_remove").Value > 0 Then
            e.Row.Cells("qty_remove").Activation = Activation.NoEdit
        Else
            e.Row.Cells("qty_remove").Activation = Activation.Disabled
        End If


    End Sub

    Private Sub UltraGrid1_BeforeRowExpanded(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CancelableRowEventArgs) Handles grdResult.BeforeRowExpanded
        If e.Row.ParentRow Is Nothing Then
            Dim prod_no As String = e.Row.GetCellValue("prod_no")

        End If

    End Sub

    Private InvClosedDate As inv_closed_date
    Private Sub bwLoad_DoWork(ByVal sender As System.Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        Dim YrMon As String = e.Argument
        Dim intYr As Integer = YrMon.Substring(0, 4)
        Dim intMon As Integer = YrMon.Substring(4, 2)
        e.Result = InvFactory.GetInvList_v1(intYr, intMon)
        InvClosedDate = InvFactory.GetInvClosedDate(intYr, intMon)
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(ByVal sender As Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        BacktoMain_Load(e.Result)

                    End Sub)
    End Sub

    Sub BacktoMain_Load(ByVal sender As List(Of sp_get_inv_list_v1Result))
        Dim qryProd As List(Of sp_get_inv_list_v1Result) = sender
        Dim obj = qryProd.Where(Function(p) p.prod_no = "1-006").FirstOrDefault
        If obj IsNot Nothing Then
            Dim intRealStock1 = obj.real_stock

        End If
        grdResult.DisplayLayout.Bands(0).Columns("real_stock").Hidden = True
        If InvClosedDate IsNot Nothing Then
            If InvClosedDate.audit_date.HasValue Then
                lblAuditDate.Text = InvClosedDate.audit_date.Value.ToString("yyyy/MM/dd")
                grdResult.DisplayLayout.Bands(0).Columns("real_stock").Hidden = False
            End If
        End If
        UltraDataSource1.Rows.SetCount(qryProd.Count)
        For i As Integer = 0 To qryProd.Count - 1
            Dim gr = grdResult.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = qryProd(i)
            dr.Tag = qryProd(i)
            With dr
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
                .SetCellValue("root_name", qryProd(i).root_name)
                .SetCellValue("pkey_cat", qryProd(i).pkey_cat)
                .SetCellValue("real_stock", qryProd(i).real_stock)
                '.SetCellValue("qty_shared", qryProd(i).qty_shared)
                .SetCellValue("qty_public", qryProd(i).qty_public)

                .SetCellValue("sale_amount", qryProd(i).sale_amount)
                .SetCellValue("sale_qty", qryProd(i).sale_qty)

                .SetCellValue("avg_price", qryProd(i).avg_price)

                .SetCellValue("qty_used", qryProd(i).qty_used)
                .SetCellValue("qty_instock", qryProd(i).qty_instock)
                If Not String.IsNullOrEmpty(qryProd(i).expired_date) Then
                    Dim exp_date As String = ""
                    Dim exp_yr = qryProd(i).expired_date.Substring(0, 4)
                    Dim exp_mon = qryProd(i).expired_date.Substring(4, 2)
                    exp_date = String.Format("{0}年{1}月", exp_yr, exp_mon)
                    .SetCellValue("exp_month", exp_date)
                    Dim expDate As Date = (New Date(exp_yr, exp_mon, 1)).AddMonths(1).AddDays(-1)
                    Dim svrDate As Date = Factory.ServerDateTime

                    If svrDate.AddMonths(12) >= expDate Then
                        gr.Cells("exp_month").Appearance.BackColor = Color.FromArgb(255, 255, 92, 92)
                        gr.Cells("exp_month").ButtonAppearance.BackColor = Color.FromArgb(255, 255, 92, 92)
                        gr.Cells("exp_month").ToolTipText = "一年內到期"
                    Else
                        gr.Cells("exp_month").Appearance.BackColor = Color.FromArgb(255, 192, 255, 192)
                        gr.Cells("exp_month").ButtonAppearance.BackColor = Color.FromArgb(255, 192, 255, 192)
                    End If

                    'If svrDate > expDate Then
                    '    gr.Cells("exp_month").Appearance.BackColor = Color.FromArgb(255, 255, 92, 92)
                    '    gr.Cells("exp_month").ButtonAppearance.BackColor = Color.FromArgb(255, 255, 92, 92)
                    '    gr.Cells("exp_month").ToolTipText = "己超過到期日"
                    'ElseIf svrDate.AddMonths(6) >= expDate Then
                    '    gr.Cells("exp_month").Appearance.BackColor = Color.Pink
                    '    gr.Cells("exp_month").ButtonAppearance.BackColor = Color.Pink
                    '    gr.Cells("exp_month").ToolTipText = "6個月內到期"
                    'Else
                    '    gr.Cells("exp_month").Appearance.BackColor = Color.FromArgb(255, 192, 255, 192)
                    '    gr.Cells("exp_month").ButtonAppearance.BackColor = Color.FromArgb(255, 192, 255, 192)
                    'End If
                    'gr.Cells("exp_month").Activation = Activation.NoEdit
                Else
                    'gr.Cells("exp_month").Activation = Activation.Disabled
                    .SetCellValue("exp_month", "")
                End If

                If qryProd(i).expired_qty.HasValue Then
                    .SetCellValue("exp_qty", qryProd(i).expired_qty)
                Else
                    .SetCellValue("exp_qty", DBNull.Value)
                End If

            End With
            gr.Update()
        Next

        Dim intInStock As Integer = 0, intBias As Integer = 0, intRealStock As Int32 = 0
        For Each dr As UltraGridRow In grdResult.Rows
            intInStock = dr.GetCellValue("qty_closed") + dr.GetCellValue("qty_add") - dr.GetCellValue("qty_remove")
            If dr.GetCellValue("bias") Is DBNull.Value Then
                intBias = 0
            Else
                intBias = dr.GetCellValue("bias")
            End If
            intRealStock = intInStock + intBias
            For Each c In dr.Cells
                'If c.Column.Key = "real_stock" Then
                '    If cbxCloseDate.Value = Guid.Empty Then
                '        c.TabStop = Infragistics.Win.DefaultableBoolean.True
                '        c.SetValue(intRealStock, True)
                '        c.Activation = Activation.AllowEdit
                '        c.Appearance.BackColor = Color.FromArgb(255, 192, 255, 192)
                '    Else
                '        c.Appearance.BackColor = Color.FromArgb(255, 255, 255, 255)
                '        c.Activation = Activation.NoEdit
                '        c.TabStop = Infragistics.Win.DefaultableBoolean.False
                '    End If
                'Else
                '    c.TabStop = Infragistics.Win.DefaultableBoolean.False
                'End If
                c.TabStop = Infragistics.Win.DefaultableBoolean.False
            Next
        Next
        loadingbar.Hide()
    End Sub
    Dim loadingbar As New frmLoadingData

    Private Sub UcProgressBar1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub UltraGrid1_AfterCellUpdate(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdResult.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "real_stock"
                Dim qty_used As Integer = e.Cell.Row.Cells("qty_closed").Value + e.Cell.Row.Cells("qty_add").Value - e.Cell.Value
                e.Cell.Row.Cells("qty_used").Value = qty_used
        End Select
    End Sub
End Class