Public Class frm採購單價維護
    Private _poslist As List(Of pos010)
    Public Property poslist() As List(Of pos010)
        Get
            Return _poslist
        End Get
        Set(ByVal value As List(Of pos010))
            _poslist = value
        End Set
    End Property

    Private _UpdatedItems As List(Of pos010_item)
    Public Property UpdatedItems() As List(Of pos010_item)
        Get
            Return _UpdatedItems
        End Get
        Set(ByVal value As List(Of pos010_item))
            _UpdatedItems = value
        End Set
    End Property

    Private _UpdatedPos As List(Of pos010)
    Public Property UpdatedPos() As List(Of pos010)
        Get
            Return _UpdatedPos
        End Get
        Set(ByVal value As List(Of pos010))
            _UpdatedPos = value
        End Set
    End Property

    Dim pb As frmLoadingData = My.Forms.frmLoadingData
    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "關閉"
                Me.Close()
            Case "儲存變更"
                grdResult.PerformAction(UltraGridAction.ExitEditMode)

                Dim rs = SupFactory.instance.Update採購單價維護(UpdatedPos, UpdatedItems)
                If rs.IsSuccess Then
                    btnLoad.PerformClick()
                    Factory.ShowBalloonTip("更新成功")
                Else
                    MessageBox.Show(rs.message, "更新失敗", MessageBoxButtons.OK)
                End If
        End Select
    End Sub

    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        Dim arr() As Object = e.Argument
        Dim yr As Integer = arr(0)
        Dim mon As Integer = arr(1)
        Dim status As String = arr(2)
        poslist = SupFactory.instance.Get採購單價維護清單(yr, mon, status)
    End Sub

    Private Sub btnLoad_Click(sender As Object, e As EventArgs) Handles btnLoad.Click
        If Not bwLoad.IsBusy Then
            Dim yr = ucYrMon.Year
            Dim mon = ucYrMon.Month
            Dim status = cbxStatus.Value
            pb.ShowLoadingBar()
            bwLoad.RunWorkerAsync(New Object() {yr, mon, status})
        End If
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        If InvokeRequired Then
            BeginInvoke(Sub()
                            LoadBackToMain()
                        End Sub)
        Else
            LoadBackToMain()
        End If
    End Sub

    Sub LoadBackToMain()
        Try
            dsPos.Rows.Clear()
            dsPos.Rows.SetCount(poslist.Count)
            For i As Integer = 0 To poslist.Count - 1
                Dim gr = grdResult.Rows(i)
                Dim dr As UltraDataRow = gr.ListObject
                gr.Tag = poslist(i)
                dr.Tag = poslist(i)

                dr.SetCellValue("pos_no", poslist(i).pos_no)
                dr.SetCellValue("sup_no", poslist(i).sup_no)
                dr.SetCellValue("sup_name", poslist(i).sup_name)

                dr.SetCellValue("purchase_price", poslist(i).purchase_price)
                dr.SetCellValue("is_closed", poslist(i).is_closed)
                dr.SetCellValue("create_name", poslist(i).create_name)
                dr.SetCellValue("update_date", poslist(i).create_date.ToString("yyyy/MM/dd HH:mm:ss"))

                dr.SetCellValue("from_timei", poslist(i).from_timei)
                dr.SetCellValue("priced", poslist(i).priced)
                dr.SetCellValue("item_count", poslist(i).item_count)

                gr.Update()
            Next
            grdResult.DisplayLayout.Bands(0).Columns(0).SortIndicator = SortIndicator.Ascending
            UpdatedPos = New List(Of pos010)
            UpdatedItems = New List(Of pos010_item)
            UltraToolbarsManager1.Tools("儲存變更").SharedProps.Enabled = False

            'Dim price = SupFactory.instance.test
            'Dim aa As String = ""
        Catch ex As Exception
        Finally
            pb.Hide()
        End Try
    End Sub

    Private Sub frm採購單價維護_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If pb IsNot Nothing Then
            pb.Hide()
            pb.Dispose()
            pb = Nothing
        End If
    End Sub

    Private Sub frm採購單價維護_Load(sender As Object, e As EventArgs) Handles Me.Load
        cbxStatus.SelectedIndex = 0
        Dim svrDate = Factory.ServerDateTime
        ucYrMon.Year = svrDate.Year
        ucYrMon.Month = svrDate.Month

        btnLoad.PerformClick()
    End Sub

    Private Sub grdResult_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdResult.AfterCellUpdate
        Select Case e.Cell.Row.Band.Key
            Case "pos_items"
                Dim item As pos010_item = e.Cell.Row.Tag
                Select Case e.Cell.Column.Key
                    Case "is_free"
                        item.is_free = e.Cell.Value
                    Case "qty"
                    Case "unit_price"
                        Dim unit_price As Integer = e.Cell.Value
                        'Dim item As pos010_item = e.Cell.Row.Tag
                        item.unit_price = e.Cell.Value

                        'If Not item.qty.HasValue Then
                        '    item.qty = 0
                        'End If
                        'Dim qty As Integer = item.qty
                        'Dim pos_price = unit_price * qty
                        'e.Cell.Row.Cells("pos_price").Value = pos_price
                        'item.pos_price = pos_price

                        'e.Cell.Row.Update()
                    Case "pos_price"
                        Dim pos_price As Integer = e.Cell.Value
                        'Dim item As pos010_item = e.Cell.Row.Tag
                        item.pos_price = e.Cell.Value

                        If Not item.qty.HasValue Then
                            item.qty = 0
                        End If
                        Dim qty As Integer = item.qty
                        Dim unit_price = Math.Round(pos_price / qty, 0)
                        e.Cell.Row.Cells("unit_price").Value = unit_price
                        item.unit_price = unit_price

                        e.Cell.Row.Update()
                End Select
                Dim pkey = item.pkey

                Dim pos As pos010 = e.Cell.Row.ParentRow.Tag
                Dim pos_no As String = pos.pos_no
                If UpdatedPos Is Nothing Then
                    UpdatedPos = New List(Of pos010)
                End If
                If UpdatedItems Is Nothing Then
                    UpdatedItems = New List(Of pos010_item)
                End If

                Dim existPos = UpdatedPos.Where(Function(p) p.pos_no = pos_no).FirstOrDefault
                If existPos IsNot Nothing Then
                    UpdatedPos.Remove(existPos)
                End If
                UpdatedPos.Add(pos)

                Dim existItem = UpdatedItems.Where(Function(p) p.pkey = pkey).FirstOrDefault
                If existItem IsNot Nothing Then
                    UpdatedItems.Remove(existItem)
                End If
                UpdatedItems.Add(item)

                Dim total_price As Integer = 0
                Dim HasEmptyPrice As Boolean = False
                For Each gr As UltraGridRow In e.Cell.Row.ParentRow.ChildBands("pos_items").Rows
                    If Not CType(gr.Tag, pos010_item).pos_price.HasValue Then
                        CType(gr.Tag, pos010_item).pos_price = 0
                    End If
                    total_price += CType(gr.Tag, pos010_item).pos_price.Value
                    If CType(gr.Tag, pos010_item).pos_price.Value = 0 AndAlso CType(gr.Tag, pos010_item).is_free = False Then
                        HasEmptyPrice = True
                    End If
                Next
                pos.purchase_price = total_price
                e.Cell.Row.ParentRow.Cells("purchase_price").Value = total_price
                e.Cell.Row.ParentRow.Cells("priced").Value = Not HasEmptyPrice
                e.Cell.Row.ParentRow.Update()
        End Select
        
        UltraToolbarsManager1.Tools("儲存變更").SharedProps.Enabled = True

    End Sub

    Private Sub grdResult_BeforeCellDeactivate(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles grdResult.BeforeCellDeactivate
        Select Case grdResult.ActiveCell.Column.Key
            Case "unit_price"
                Dim unit_price As Integer = grdResult.ActiveCell.Value
                Dim qty As Integer = grdResult.ActiveCell.Row.Cells("qty").Value
                Dim total_price = unit_price * qty
                Dim pos_item As pos010_item = grdResult.ActiveCell.Row.Tag
                pos_item.pos_price = total_price
                grdResult.ActiveRow.Cells("pos_price").Value = total_price
        End Select
    End Sub

    Private Sub grdResult_BeforeRowExpanded(sender As Object, e As CancelableRowEventArgs) Handles grdResult.BeforeRowExpanded
        Dim obj As BeautyDAL.pos010 = e.Row.Tag
        Dim pos_no As String = obj.pos_no
        Dim dr As UltraDataRow = e.Row.ListObject
        Dim gr = e.Row

        gr.ChildBands("pos_items").Rows.Band.Columns("unit_price").Hidden = False
        gr.ChildBands("pos_items").Rows.Band.Columns("pos_price").Hidden = False

        Dim qry = BeautyBase.SupFactory.GetPOS_Items(pos_no)
        dr.GetChildRows("pos_items").SetCount(qry.Count)
        For i As Integer = 0 To qry.Count - 1
            Dim grr = gr.ChildBands("pos_items").Rows(i)
            Dim drr As UltraDataRow = grr.ListObject
            grr.Tag = qry(i)
            drr.Tag = qry(i)
            With drr
                .SetCellValue("pkey", qry(i).pkey)
                .SetCellValue("pos_no", qry(i).pos_no)
                .SetCellValue("prod_no", qry(i).prod_no)
                '.SetCellValue("sup_pdirod_no", qry(i).sup_prod_no)
                .SetCellValue("prod_name", qry(i).prod_name)
                .SetCellValue("prod_spec", qry(i).prod_spec)
                .SetCellValue("prod_unit", qry(i).prod_unit)
                .SetCellValue("unit_price", qry(i).unit_price)
                .SetCellValue("qty", qry(i).qty)

                If Not qry(i).unit_price.HasValue Then
                    qry(i).unit_price = 0
                End If

                If Not qry(i).pos_price.HasValue Then
                    qry(i).pos_price = 0
                End If

                .SetCellValue("pos_price", qry(i).pos_price)
                .SetCellValue("is_free", qry(i).is_free)

                If obj.from_timei Then
                    grr.Cells("unit_price").Appearance.BackColor = Color.Transparent
                    grr.Cells("unit_price").Activation = Activation.NoEdit

                    grr.Cells("pos_price").Appearance.BackColor = Color.Transparent
                    grr.Cells("pos_price").Activation = Activation.NoEdit

                    grr.Cells("is_free").Appearance.BackColor = Color.Transparent
                    grr.Cells("is_free").Activation = Activation.NoEdit
                End If
            End With

            grr.Update()
        Next
    End Sub

    Private Sub grdResult_DoubleClickRow(sender As Object, e As DoubleClickRowEventArgs) Handles grdResult.DoubleClickRow
        Select Case e.Row.Band.Key
            Case "pos"
                e.Row.Expanded = Not e.Row.Expanded
        End Select
    End Sub

    Private Sub grdResult_KeyDown(sender As Object, e As KeyEventArgs) Handles grdResult.KeyDown
        If e.KeyCode = Keys.Tab Then
            Select Case grdResult.ActiveRow.Band.Key
                Case "pos_items"
                    Dim idx = grdResult.ActiveCell.Row.ListIndex
                    Dim totalrows = grdResult.ActiveRow.ParentRow.ChildBands("pos_items").Rows.Count
                    Dim colidx = grdResult.ActiveCell.Column.Index
                    Dim totalcols = grdResult.ActiveRow.Band.Columns.Count
                    If totalrows - 1 = idx AndAlso colidx = totalcols - 1 Then
                        grdResult.ActiveRow.ParentRow.ChildBands("pos_items").Rows(0).Cells("unit_price").Activated = True
                        grdResult.PerformAction(UltraGridAction.EnterEditMode)
                        e.Handled = True
                    End If
            End Select
        End If
        


    End Sub
End Class